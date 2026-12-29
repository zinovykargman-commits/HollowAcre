// RFC 6455 transport for the exact same game packets used on LAN. The public side of
// the connection always uses SslStream. The PC accepts HTTP only on its loopback port.
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace HollowAcre.Net
{
    internal sealed class WsChannel : Stream
    {
        internal const string Route="/hollow-acre/v1";
        private const string ProtocolGuid="258EAFA5-E914-47DA-95CA-C5AB0DC85B11";
        private readonly Stream tcp;
        private readonly bool client;
        private readonly RandomNumberGenerator random;
        private readonly object writing=new object();
        private readonly byte[] sendMask=new byte[4], readMask=new byte[4], head=new byte[8];
        private byte[] outgoing=new byte[256];
        private int left, maskOffset, fragmentBytes, fragments;
        private bool continuing, closed;
        private int incomingLimit;
        private double lastControl=Wire.Now, controlCredit=16;

        private WsChannel(Stream network,bool isClient)
        {
            tcp=network; client=isClient;
            if (client) random=RandomNumberGenerator.Create();
            incomingLimit=client ? Wire.MaxPacket+4 : 132;
        }
        internal void Admitted() { incomingLimit=Wire.MaxPacket+4; }

        private static string ResponseKey(string key)
        {
            // RFC 6455 section 4.2.2 requires SHA-1 for this protocol identifier.
            using (var hash=SHA1.Create())
                return Convert.ToBase64String(hash.ComputeHash(Encoding.ASCII.GetBytes(key+ProtocolGuid)));
        }
        private static void SendHeader(Stream stream,string header)
        {
            byte[] bytes=Encoding.ASCII.GetBytes(header+"\r\n\r\n");
            stream.Write(bytes,0,bytes.Length);
        }
        private static string ReadHeader(Stream stream,out Dictionary<string,string> fields)
        {
            fields=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
            byte[] data=new byte[8192]; int n=0;
            double deadline=Wire.Now+7;
            while (true)
            {
                Wire.Check(n<data.Length && Wire.Now<deadline);
                int value=stream.ReadByte();
                if (value<0) throw new EndOfStreamException();
                Wire.Check(value==9 || value==10 || value==13 || (value>=32 && value<127));
                data[n++]=(byte)value;
                if (n>=4 && data[n-4]==13 && data[n-3]==10 && data[n-2]==13 && data[n-1]==10) break;
            }
            string[] lines=Encoding.ASCII.GetString(data,0,n-4).Split(new[]{"\r\n"},StringSplitOptions.None);
            Wire.Check(lines.Length>=2 && lines.Length<=80);
            for (int i=1;i<lines.Length;i++)
            {
                int end=lines[i].IndexOf(':');
                Wire.Check(end>0 && lines[i].IndexOfAny(new[]{'\r','\n'})<0);
                string name=lines[i].Substring(0,end);
                Wire.Check(name.IndexOfAny(new[]{' ','\t'})<0);
                string value=lines[i].Substring(end+1).Trim();
                if (fields.ContainsKey(name))
                {
                    // A proxy may send multiple unrelated headers such as Set-Cookie.
                    Wire.Check(!name.StartsWith("Sec-WebSocket-",StringComparison.OrdinalIgnoreCase) &&
                        !name.Equals("Host",StringComparison.OrdinalIgnoreCase) &&
                        !name.Equals("Content-Length",StringComparison.OrdinalIgnoreCase));
                    fields[name]+=","+value;
                }
                else fields.Add(name,value);
            }
            return lines[0];
        }
        private static string Get(Dictionary<string,string> fields,string name)
        {
            string value;
            return fields.TryGetValue(name,out value) ? value : "";
        }
        private static bool IsUpgrade(Dictionary<string,string> fields)
        {
            if (!Get(fields,"Upgrade").Equals("websocket",StringComparison.OrdinalIgnoreCase)) return false;
            foreach (string token in Get(fields,"Connection").Split(','))
                if (token.Trim().Equals("Upgrade",StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        internal static WsChannel Connect(Stream network,string host,int port)
        {
            string authority=port==443 ? host : host+":"+port;
            byte[] bytes=new byte[16];
            using (var rng=RandomNumberGenerator.Create()) rng.GetBytes(bytes);
            string key=Convert.ToBase64String(bytes);
            SendHeader(network,"GET "+Route+" HTTP/1.1\r\nHost: "+authority+
                "\r\nConnection: Upgrade\r\nUpgrade: websocket\r\nSec-WebSocket-Version: 13\r\nSec-WebSocket-Key: "+key);
            Dictionary<string,string> headers;
            string response=ReadHeader(network,out headers);
            if (!response.StartsWith("HTTP/1.1 101 ",StringComparison.Ordinal) || !IsUpgrade(headers) ||
                Get(headers,"Sec-WebSocket-Accept")!=ResponseKey(key) ||
                headers.ContainsKey("Sec-WebSocket-Extensions") || headers.ContainsKey("Sec-WebSocket-Protocol"))
                throw new IOException("The room is unavailable.");
            return new WsChannel(network,true);
        }

        internal static WsChannel Accept(Stream network,out IPAddress address)
        {
            address=IPAddress.Loopback;
            Dictionary<string,string> h;
            string request=ReadHeader(network,out h);
            string key=Get(h,"Sec-WebSocket-Key");
            bool valid=request=="GET "+Route+" HTTP/1.1" && Get(h,"Host").Length>0 &&
                IsUpgrade(h) && Get(h,"Sec-WebSocket-Version")=="13" &&
                !h.ContainsKey("Origin") && !h.ContainsKey("Transfer-Encoding") &&
                (!h.ContainsKey("Content-Length") || h["Content-Length"]=="0") && key.Length==24;
            if (valid)
            {
                try { valid=Convert.FromBase64String(key).Length==16; }
                catch (FormatException) { valid=false; }
            }
            if (!valid)
            {
                SendHeader(network,"HTTP/1.1 404 Not Found\r\nContent-Length: 0\r\nConnection: close");
                throw new InvalidDataException("Unknown game route.");
            }
            // Used for throttling only. A forwarder header never grants a player access.
            IPAddress source;
            if (IPAddress.TryParse(Get(h,"CF-Connecting-IP"),out source)) address=source;
            SendHeader(network,"HTTP/1.1 101 Switching Protocols\r\nUpgrade: websocket\r\nConnection: Upgrade\r\nSec-WebSocket-Accept: "+ResponseKey(key));
            return new WsChannel(network,false);
        }

        // One writer thread per socket. Pong and close responses also take this lock.
        private void Send(int op,byte[] buffer,int offset,int count)
        {
            lock (writing)
            {
                if (closed) throw new EndOfStreamException();
                Wire.Check(count>=0 && count<=Wire.MaxPacket+4);
                int hdr=count<126 ? 2 : count<=65535 ? 4 : 10;
                int mask=client ? 128 : 0, pos=hdr+(client ? 4 : 0);
                if (outgoing.Length<pos+count) outgoing=new byte[pos+count];
                outgoing[0]=(byte)(128|op);
                outgoing[1]=(byte)(mask|(hdr==2 ? count : hdr==4 ? 126 : 127));
                if (hdr>2)
                {
                    for (int i=2;i<hdr;i++) outgoing[i]=(byte)((long)count>>((hdr-1-i)*8));
                }
                if (client)
                {
                    random.GetBytes(sendMask);
                    Buffer.BlockCopy(sendMask,0,outgoing,hdr,4);
                    for (int i=0;i<count;i++) outgoing[pos+i]=(byte)(buffer[offset+i]^sendMask[i&3]);
                }
                else Buffer.BlockCopy(buffer,offset,outgoing,pos,count);
                tcp.Write(outgoing,0,pos+count);
                if (op==8) closed=true;
            }
        }
        private void Payload(byte[] buffer,int offset,int count)
        {
            Wire.ReadExact(tcp,buffer,offset,count);
            if (!client)
            {
                for (int i=0;i<count;i++) buffer[offset+i]^=readMask[(maskOffset+i)&3];
                maskOffset=(maskOffset+count)&3;
            }
        }

        private void NextBlock()
        {
            while (left==0)
            {
                Wire.ReadExact(tcp,head,0,2);
                int op=head[0]&15, length=head[1]&127;
                bool final=(head[0]&128)!=0;
                Wire.Check((head[0]&112)==0 && ((head[1]&128)!=0)==!client);
                if (length==126)
                {
                    Wire.ReadExact(tcp,head,0,2);length=(head[0]<<8)|head[1]; Wire.Check(length>=126);
                }
                else if (length==127)
                {
                    Wire.ReadExact(tcp,head,0,8);
                    Wire.Check((head[0]|head[1]|head[2]|head[3]|head[4])==0);
                    length=(head[5]<<16)|(head[6]<<8)|head[7]; Wire.Check(length>=65536);
                }
                if (op>=8)
                {
                    double now=Wire.Now;
                    controlCredit=Math.Min(16,controlCredit+(now-lastControl)*4)-1;lastControl=now;
                    Wire.Check(final && length<=125 && (op==8 || op==9 || op==10) && controlCredit>=0);
                }
                else
                {
                    Wire.Check(op==(continuing ? 0 : 2) && length>0 && ++fragments<=128);
                    fragmentBytes+=length;
                    Wire.Check(fragmentBytes<=incomingLimit);
                    continuing=!final;
                    if (final) { fragments=0;fragmentBytes=0; }
                }
                if (!client) Wire.ReadExact(tcp,readMask,0,4);
                maskOffset=0;
                if (op<8) { left=length; return; }
                byte[] control=new byte[length];
                Payload(control,0,length);
                if (op==8)
                {
                    if (length!=1) Send(8,control,0,length);
                    throw new EndOfStreamException();
                }
                if (op==9) Send(10,control,0,length);
            }
        }
        public override int Read(byte[] buffer,int offset,int count)
        {
            if (count==0) return 0;
            NextBlock();
            int n=Math.Min(count,left);
            Payload(buffer,offset,n);left-=n;
            return n;
        }
        public override void Write(byte[] buffer,int offset,int count) { Send(2,buffer,offset,count); }
        public override bool CanRead { get { return true; } }
        public override bool CanWrite { get { return true; } }
        public override bool CanSeek { get { return false; } }
        public override long Length { get { throw new NotSupportedException(); } }
        public override long Position { get { throw new NotSupportedException(); } set { throw new NotSupportedException(); } }
        public override void Flush() { tcp.Flush(); }
        public override long Seek(long offset,SeekOrigin origin) { throw new NotSupportedException(); }
        public override void SetLength(long value) { throw new NotSupportedException(); }
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                lock (writing)
                {
                    closed=true;
                    if (random!=null) random.Dispose();
                }
                tcp.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
