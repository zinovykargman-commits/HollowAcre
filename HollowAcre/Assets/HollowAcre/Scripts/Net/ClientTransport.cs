using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Text;
using System.Threading;

namespace HollowAcre.Net
{
    // Socket work never touches Unity objects, calls into game logic or waits on the render thread.
    internal sealed class ClientTransport
    {
        internal readonly FrameQueue Incoming = new FrameQueue();
        private readonly FrameQueue outgoing = new FrameQueue();
        private readonly object gate = new object();
        private TcpClient socket;
        private volatile string reason;
        private volatile string endpoint;
        private volatile string progress;
        private volatile int latency = -1;
        internal string Reason { get { return reason; } }
        internal string Endpoint { get { return endpoint ?? ""; } }
        internal string Progress { get { return progress; } }
        internal int Latency { get { return latency; } }

        internal ClientTransport(RoomAddress destination, string callsign)
        {
            progress = String.IsNullOrEmpty(destination.Host) ? "Searching local network..." :
                destination.WebSocket ? "Contacting Internet room..." : "Contacting PC...";
            StartWorker("Hollow Acre receive", delegate { Receive(destination,callsign); });
        }

        private static void StartWorker(string name, ThreadStart action)
        {
            Thread thread = new Thread(action) { IsBackground=true, Name=name };
            thread.Start();
        }

        internal void Close(string message)
        {
            TcpClient old;
            lock (gate)
            {
                if (reason != null) return;
                reason = message ?? "Disconnected.";
                old = socket; socket = null;
            }
            outgoing.Close();
            Incoming.Close();
            if (old != null) { try { old.Close(); } catch (Exception) { } }
        }

        // A sentinel local to this outgoing queue. It is never sent over the
        // wire. The writer closes its socket only after writing the final
        // ordered snapshot. No join, I/O or timeout on the rendering thread.
        private static readonly byte[] EndSend = new byte[5];
        internal void CloseAfterDrain()
        {
            if(reason==null && !outgoing.Enqueue(EndSend))Close("Disconnected.");
        }

        internal void Send(byte[] frame)
        {
            if (reason==null && !outgoing.Enqueue(frame)) Close("Network busy. Rejoin the room.");
        }

        private void Receive(RoomAddress destination,string callsign)
        {
            bool joined=false;
            string host=destination.Host, code=destination.Code;
            int port=destination.Port;
            Stream stream=null;
            try
            {
                if (String.IsNullOrEmpty(host))
                {
                    string failure;
                    var found=Discover(port,code,out failure);
                    if (found==null) { Close(failure); return; }
                    host=found.Address.ToString(); port=found.Port;
                }
                progress=destination.WebSocket ? "Contacting Internet room..." : "Contacting PC...";
                TcpClient client;
                lock (gate)
                {
                    if (reason!=null) return;
                    client=socket=new TcpClient(AddressFamily.InterNetwork);
                }
                var pending=client.BeginConnect(host,port,null,null);
                using (var handle=pending.AsyncWaitHandle)
                {
                    if (!handle.WaitOne(destination.WebSocket ? 10500 : 5500))
                    { Close(destination.WebSocket ? "Room unavailable. Check the invite." : "PC did not answer. Check the address."); return; }
                    client.EndConnect(pending);
                }
                client.NoDelay=true;
                client.SendTimeout=5500;
                client.ReceiveTimeout=destination.WebSocket ? 12000 : 8000;
                endpoint=destination.WebSocket ? host : client.Client.RemoteEndPoint.ToString();
                stream=client.GetStream();
                if (destination.Tls)
                {
                    progress="Verifying Internet room...";
                    // The platform's normal TLS trust store and hostname checks are mandatory.
                    var secure=new SslStream(stream,false);
                    stream=secure;
                    secure.AuthenticateAsClient(host,null,SslProtocols.Tls12,false);
                }
                if (destination.WebSocket) stream=WsChannel.Connect(stream,host,port);
                progress="Joining room...";
                byte[] hello=Wire.Packet(Wire.Hello,delegate(BinaryWriter w) {
                    w.Write(Wire.Magic); w.Write((ushort)Wire.Version);
                    Wire.Text(w,callsign,64); Wire.Text(w,code,8);
                });
                stream.Write(hello,0,hello.Length);
                byte[] header=new byte[4];
                while (reason==null)
                {
                    byte[] frame=Wire.Read(stream,header);
                    byte op=frame[4];
                    if (op==Wire.Reject)
                    {
                        using (var r=Wire.Reader(frame))
                        {
                            var reject=Wire.Text(r,160);
                            Close(reject.Replace("<","").Replace(">",""));
                        }
                        return;
                    }
                    if (!joined)
                    {
                        Wire.Check(op==Wire.Welcome);
                        joined=true;
                        client.ReceiveTimeout=Wire.TimeoutMs;
                        StartWorker("Hollow Acre send",delegate { WriteLoop(stream); });
                    }
                    if (op==Wire.Ping)
                    {
                        Wire.Check(frame.Length==9);
                        int ms=unchecked(Wire.Tick-BitConverter.ToInt32(frame,5));
                        if (ms>=0 && ms<=Wire.TimeoutMs) latency=ms;
                    }
                    else if (!Incoming.Enqueue(frame)) { Close("Game paused too long. Rejoin the room."); return; }
                }
            }
            catch (AuthenticationException) { Close("Cannot verify secure connection."); }
            catch (InvalidDataException) { Close("Incompatible server. Check game versions."); }
            catch (SocketException e)
            {
                Close(joined ? "Connection lost. Rejoin the room." :
                    destination.WebSocket ? "Room unavailable. Check the invite." :
                    e.SocketErrorCode==SocketError.ConnectionRefused ? "Server not running at this address." :
                    "PC unreachable. Check Wi-Fi and address.");
            }
            catch (IOException) { Close(joined ? "Disconnected from PC." :
                destination.WebSocket ? "Room unavailable. Check the invite." : "Server did not finish joining."); }
            catch (Exception) { Close("Could not connect. Check the network."); }
            finally { if (stream!=null) try { stream.Dispose(); } catch (Exception) { } }
        }

        private void WriteLoop(Stream stream)
        {
            try
            {
                double next=0;
                while (reason==null)
                {
                    double now=Wire.Now;
                    if (now>=next)
                    {
                        byte[] ping=Wire.Packet(Wire.Ping, delegate(BinaryWriter w){w.Write(Wire.Tick);},9);
                        stream.Write(ping,0,ping.Length);
                        next=now+1.5;
                    }
                    byte[] frame=outgoing.Take(500);
                    if (Object.ReferenceEquals(frame,EndSend))
                    {
                        stream.Flush();
                        Close("Disconnected.");
                        return;
                    }
                    if (frame!=null) stream.Write(frame,0,frame.Length);
                }
            }
            catch (Exception) { Close("Connection lost. Rejoin the room."); }
        }

        private static List<IPAddress> BroadcastAddresses()
        {
            var addresses=new List<IPAddress> { IPAddress.Broadcast, IPAddress.Loopback };
            try
            {
                foreach (var adapter in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (adapter.OperationalStatus!=OperationalStatus.Up ||
                        adapter.NetworkInterfaceType==NetworkInterfaceType.Loopback) continue;
                    foreach (var local in adapter.GetIPProperties().UnicastAddresses)
                    {
                        if (local.Address.AddressFamily!=AddressFamily.InterNetwork ||
                            local.IPv4Mask==null || !Wire.LocalAddress(local.Address)) continue;
                        byte[] ip=local.Address.GetAddressBytes(), mask=local.IPv4Mask.GetAddressBytes();
                        if (mask[3]==255) continue;
                        for (int i=0; i<4; ++i) ip[i]=(byte)(ip[i] | (255-mask[i]));
                        var address=new IPAddress(ip);
                        if (!addresses.Contains(address)) addresses.Add(address);
                    }
                }
            }
            catch (Exception) { /* Limited Android adapter metadata. General broadcast still works. */ }
            return addresses;
        }

        private IPEndPoint Discover(int port, string code, out string failure)
        {
            failure="No PC found. Enter its address.";
            var destinations=BroadcastAddresses();
            using (var udp=new UdpClient(AddressFamily.InterNetwork))
            {
                udp.EnableBroadcast=true;
                udp.Client.Bind(new IPEndPoint(IPAddress.Any,0));
                for (int attempt=0; attempt<4 && reason==null; ++attempt)
                {
                    foreach (var address in destinations)
                    {
                        try {udp.Send(Wire.Discovery,Wire.Discovery.Length,new IPEndPoint(address,port));}
                        catch (SocketException) { }
                    }
                    double until=Wire.Now+0.7;
                    while (Wire.Now<until && reason==null)
                    {
                        try
                        {
                            if (!udp.Client.Poll(100000,SelectMode.SelectRead)) continue;
                            var source=new IPEndPoint(IPAddress.Any,0);
                            byte[] reply=udp.Receive(ref source);
                            if (reply.Length>96 || !Wire.LocalAddress(source.Address) || source.Port!=port) continue;
                            string message=Encoding.ASCII.GetString(reply);
                            if (!message.StartsWith(Wire.Answer,StringComparison.Ordinal)) continue;
                            string[] fields=message.Substring(Wire.Answer.Length).Split('|');
                            int tcp,count;
                            if (fields.Length!=3 || !Int32.TryParse(fields[0],out tcp) || tcp<1 || tcp>65535 ||
                                !Int32.TryParse(fields[2],out count) || count<0) continue;
                            if (count>=Wire.Slots) { failure="Room full (4/4)."; continue; }
                            if (fields[1]=="1" && code.Length==0) { failure="Enter the PC room code."; continue; }
                            if (fields[1]=="0" && code.Length!=0) { failure="No code-protected room found."; continue; }
                            return new IPEndPoint(source.Address,tcp);
                        }
                        catch (SocketException) { Thread.Sleep(20); }
                    }
                }
            }
            return null;
        }
    }
}
