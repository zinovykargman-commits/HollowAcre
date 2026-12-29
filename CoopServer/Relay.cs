using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using HollowAcre.Net;

namespace HollowAcre.Server
{
    internal sealed class Settings
    {
        internal int Port=Wire.Port;
        internal string Code="";
        internal bool Remote=false, Loopback=false;
        internal void Validate()
        {
            if (Port<1 || Port>65535) throw new ArgumentException("Port must be between 1 and 65535.");
            if (!Wire.ValidCode(Code)) throw new ArgumentException("Use 4 to 8 digits or leave the code empty.");
            if (Remote && Code.Length<6) throw new ArgumentException("Use at least 6 digits for a routed room.");
            if (Remote && Loopback) throw new ArgumentException("Loopback and routed rooms cannot be combined.");
        }
        internal Settings Copy() { return (Settings)MemberwiseClone(); }
    }

    internal sealed class ServerLog
    {
        private readonly string path;
        private readonly List<string> recent=new List<string>();
        internal ServerLog(string name) { path=name; }
        internal string FileName { get { return path; } }
        internal string Last
        {
            get { lock(recent) return recent.Count==0 ? "" : recent[recent.Count-1]; }
        }
        internal void Add(string message)
        {
            lock (recent)
            {
                string entry=DateTime.Now.ToString("HH:mm:ss",CultureInfo.InvariantCulture)+"  "+message;
                recent.Add(entry);
                if (recent.Count>16) recent.RemoveAt(0);
                if (String.IsNullOrEmpty(path)) return;
                try
                {
                    string folder=Path.GetDirectoryName(path);
                    if (!String.IsNullOrEmpty(folder)) Directory.CreateDirectory(folder);
                    if (File.Exists(path) && new FileInfo(path).Length>512*1024)
                    {
                        string archived=path+".previous";
                        if (File.Exists(archived)) File.Delete(archived);
                        File.Move(path,archived);
                    }
                    File.AppendAllText(path,DateTime.Now.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture)+" "+entry+Environment.NewLine,Encoding.UTF8);
                }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }
    }

    internal sealed class MemberStatus
    {
        internal string Name;
        internal bool Leader, Ready, HasPose;
        internal double PoseAge;
        internal float Health;
    }
    internal sealed class RoomStatus
    {
        internal readonly MemberStatus[] Members=new MemberStatus[Wire.Slots];
        internal int Count, Ready;
        internal long Received, Sent;
        internal double Uptime;
        internal bool HasWorld, Discovery, Online;
    }

    internal sealed class Relay : IDisposable
    {
        private readonly object gate=new object();
        private readonly Connection[] members=new Connection[Wire.Slots];
        private readonly List<Connection> open=new List<Connection>();
        private readonly Dictionary<IPAddress,Attempts> failures=new Dictionary<IPAddress,Attempts>();
        private readonly ServerLog log;
        private readonly Settings options;
        private TcpListener listener;
        private UdpClient discovery;
        private Timer watchdog;
        private volatile bool running;
        private volatile bool discoveryActive;
        private int count, leader=-1;
        private readonly Attempts internetFailures=new Attempts();
        private long order, received, sent;
        private double start;
        private string world="";

        private sealed class Attempts { internal int Count; internal double Since; }

        internal Relay(Settings config,ServerLog output)
        {
            options=config.Copy(); options.Validate(); log=output;
        }
        internal bool Running { get { return running; } }
        internal bool DiscoveryActive { get { return discoveryActive; } }
        internal Settings Configuration { get { return options.Copy(); } }

        internal static string[] Addresses(bool loopback)
        {
            if (loopback) return new[]{"127.0.0.1"};
            var preferred=new List<string>(); var others=new List<string>();
            try
            {
                foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus!=OperationalStatus.Up || ni.NetworkInterfaceType==NetworkInterfaceType.Loopback) continue;
                    var ip=ni.GetIPProperties();
                    bool gateway=false;
                    foreach (var item in ip.GatewayAddresses)
                        if (item.Address.AddressFamily==AddressFamily.InterNetwork && !item.Address.Equals(IPAddress.Any)) gateway=true;
                    foreach (var item in ip.UnicastAddresses)
                    {
                        if (item.Address.AddressFamily!=AddressFamily.InterNetwork ||
                            item.Address.ToString().StartsWith("169.254.",StringComparison.Ordinal)) continue;
                        string address=item.Address.ToString();
                        if (!preferred.Contains(address) && !others.Contains(address)) (gateway ? preferred : others).Add(address);
                    }
                }
            }
            catch (NetworkInformationException) { }
            preferred.AddRange(others);
            if (preferred.Count==0) preferred.Add("127.0.0.1");
            return preferred.ToArray();
        }

        internal void Start()
        {
            if (listener!=null) throw new InvalidOperationException("Create a fresh relay for a new room.");
            var bind=options.Loopback ? IPAddress.Loopback : IPAddress.Any;
            listener=new TcpListener(bind,options.Port);
            try
            {
                listener.ExclusiveAddressUse=true;
                listener.Start(16);
            }
            catch { listener.Stop(); throw; }
            try
            {
                discovery=new UdpClient(AddressFamily.InterNetwork);
                discovery.ExclusiveAddressUse=true;
                discovery.Client.Bind(new IPEndPoint(bind,options.Port));
                discoveryActive=true;
            }
            catch (SocketException)
            {
                if (discovery!=null) discovery.Close();
                discovery=null; discoveryActive=false;
                log.Add("LAN discovery unavailable. Join by address.");
            }
            running=true; start=Wire.Now;
            StartWorker("Hollow Acre listener",Accept);
            if (discoveryActive) StartWorker("Hollow Acre LAN",DiscoveryLoop);
            watchdog=new Timer(CheckConnections,null,1000,1000);
            log.Add("Room online on TCP "+options.Port+(discoveryActive ? " with LAN discovery." : ". Enter the address manually."));
        }

        private static void StartWorker(string name,ThreadStart action)
        {
            new Thread(action) { IsBackground=true, Name=name }.Start();
        }

        private void Accept()
        {
            while (running)
            {
                TcpClient tcp=null;
                try
                {
                    tcp=listener.AcceptTcpClient();
                    tcp.NoDelay=true; tcp.SendTimeout=5000; tcp.ReceiveTimeout=8000;
                    var address=((IPEndPoint)tcp.Client.RemoteEndPoint).Address;
                    if (!options.Remote && !Wire.LocalAddress(address)) { tcp.Close(); continue; }
                    Connection conn;
                    lock(gate)
                    {
                        if (!running || open.Count>=20) { tcp.Close(); continue; }
                        conn=new Connection(this,tcp,address);
                        open.Add(conn);
                    }
                    StartWorker("Hollow Acre peer",conn.Receive);
                }
                catch (Exception e)
                {
                    if (tcp!=null) tcp.Close();
                    if (!running) break;
                    log.Add("Connection not accepted. "+e.GetType().Name);
                    Thread.Sleep(150);
                }
            }
        }

        private void CheckConnections(object state)
        {
            lock(gate)
            {
                if (!running) return;
                double now=Wire.Now;
                foreach (var conn in open)
                {
                    double deadline=conn.Id<0 ? 8.0 : Wire.TimeoutMs/1000.0;
                    if (now-conn.LastRead>deadline) conn.Close();
                }
                if (failures.Count>0)
                {
                    var expired=new List<IPAddress>();
                    foreach (var kv in failures) if (now-kv.Value.Since>30) expired.Add(kv.Key);
                    foreach (var address in expired) failures.Remove(address);
                }
            }
        }

        // The bridge owns this socket. It is never a trusted LAN client, even though the
        // local tunnel process connected via 127.0.0.1. Every join requires the current PIN.
        internal void ServeInternet(TcpClient tcp,WsChannel channel,IPAddress source,string pin)
        {
            Wire.Check(pin!=null && pin.Length==8 && Wire.ValidCode(pin));
            Connection conn;
            lock (gate)
            {
                if (!running || open.Count>=20) return;
                conn=new Connection(this,tcp,source,channel,pin);
                open.Add(conn);
            }
            conn.Receive();
        }

        private void DiscoveryLoop()
        {
            var source=new IPEndPoint(IPAddress.Any,0);
            while (running)
            {
                try
                {
                    byte[] request=discovery.Receive(ref source);
                    if (!Wire.LocalAddress(source.Address) || request.Length!=Wire.Discovery.Length ||
                        Encoding.ASCII.GetString(request)!=Wire.Query) continue;
                    int online;
                    lock (gate) online=count;
                    string response=Wire.Answer+options.Port+"|"+(options.Code.Length>0?"1":"0")+"|"+online;
                    byte[] answer=Encoding.ASCII.GetBytes(response);
                    discovery.Send(answer,answer.Length,source);
                }
                catch (ObjectDisposedException) { break; }
                catch (SocketException) { if (!running) break; Thread.Sleep(50); }
            }
        }

        private byte[] Welcome(int recipient)
        {
            return Wire.Packet(Wire.Welcome,delegate(BinaryWriter w) {
                w.Write(Wire.Magic); w.Write((ushort)Wire.Version);
                w.Write((byte)recipient); w.Write((byte)leader); w.Write((byte)count);
                foreach (var member in members)
                {
                    if (member==null) continue;
                    w.Write((byte)member.Id); Wire.Text(w,member.Name,64); w.Write(member.Ready);
                    w.Write(member.LastPose!=null);
                    if (member.LastPose!=null) w.Write(member.LastPose,6,Wire.PoseBytes);
                }
                Wire.Text(w,world,Wire.MaxWorld);
            },1024+world.Length);
        }

        private bool HasName(string name)
        {
            foreach (var m in members) if (m!=null && String.Equals(m.Name,name,StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        private string Join(Connection conn,string requested,string key)
        {
            lock (gate)
            {
                if (!running || conn.Closed) return "Room closed.";
                Attempts attempt;
                failures.TryGetValue(conn.Address,out attempt);
                if (attempt!=null && Wire.Now-attempt.Since<=30 && attempt.Count>=8) return "Wait 30 seconds before retrying.";
                string required=conn.InternetCode??options.Code;
                if (conn.InternetCode!=null)
                {
                    if (Wire.Now-internetFailures.Since>30)
                    {
                        internetFailures.Since=Wire.Now; internetFailures.Count=0;
                    }
                    if (internetFailures.Count>=32) return "Internet room busy. Retry in 30 seconds.";
                }
                if (key!=required)
                {
                    if (conn.InternetCode!=null) internetFailures.Count++;
                    if (attempt==null || Wire.Now-attempt.Since>30)
                    {
                        attempt=new Attempts { Since=Wire.Now };
                        if (failures.Count<256) failures[conn.Address]=attempt;
                    }
                    attempt.Count++;
                    return conn.InternetCode!=null ? "Check the 8-digit Internet code." :
                        required.Length==0 ? "This room has no code." : "Check the PC room code.";
                }
                if (count>=Wire.Slots) return "Room full (4/4).";
                int slot=Array.IndexOf(members,null);
                if (slot<0) return "Room full (4/4).";
                string name=Wire.Callsign(requested);
                if (name.Length==0) name="Operator 0"+(slot+1);
                if (HasName(name))
                {
                    string stem=name.Substring(0,Math.Min(name.Length,13));
                    for (int i=2; i<=Wire.Slots+1; ++i) if (!HasName(stem+" "+i)) { name=stem+" "+i; break; }
                }
                conn.Id=slot; conn.Name=name; conn.Order=++order;
                if (count==0) leader=slot;
                members[slot]=conn; count++;
                conn.Send(Welcome(slot));
                var join=Wire.Packet(Wire.Join,delegate(BinaryWriter w) {
                    w.Write((byte)slot); Wire.Text(w,name,64);
                });
                RelayExcept(conn,join);
                log.Add(name+" joined"+(leader==slot ? " as squad lead." : "."));
                return null;
            }
        }

        private void Leave(Connection conn)
        {
            lock (gate)
            {
                open.Remove(conn);
                int id=conn.Id;
                if (id<0 || members[id]!=conn) return;
                members[id]=null; count--;
                bool newLeader=leader==id;
                if (count==0)
                {
                    world=""; leader=-1;
                    if (running) log.Add("Room empty. Mission reset.");
                    return;
                }
                if (newLeader)
                {
                    long oldest=long.MaxValue;
                    foreach (var candidate in members)
                    {
                        if (candidate==null || candidate.Order>=oldest) continue;
                        oldest=candidate.Order; leader=candidate.Id;
                    }
                }
                if (!running) return;
                byte[] leave=Wire.Packet(Wire.Leave,delegate(BinaryWriter w) {
                    w.Write((byte)id); w.Write((byte)leader);
                },7);
                RelayExcept(null,leave);
                log.Add(conn.Name+" left."+(newLeader ? " "+members[leader].Name+" is squad lead." : ""));
            }
        }

        // A single room lock orders membership, authority and cached snapshots. No socket
        // writes occur in this section. Each recipient drains its own bounded queue.
        private void RelayExcept(Connection exclude,byte[] frame)
        {
            foreach (var member in members) if (member!=null && member!=exclude) member.Send(frame);
        }

        private void Process(Connection source,byte[] frame)
        {
            byte op=frame[4];
            if (op==Wire.Ping) { Wire.Check(frame.Length==9); source.Send(frame); return; }
            Wire.Check(frame.Length>5 && frame[5]==source.Id);
            string snapshot=null;
            switch (op)
            {
                case Wire.Pose:
                    Wire.Check(frame.Length==Wire.PoseBytes+6);
                    for (int i=0;i<35;++i)
                    {
                        float n=BitConverter.ToSingle(frame,6+i*4);
                        Wire.Check(!Single.IsNaN(n) && !Single.IsInfinity(n) && Math.Abs(n)<=10000000f);
                    }
                    break;
                case Wire.Ready:
                    Wire.Check(frame.Length==7 && frame[6]<=1); break;
                case Wire.World:
                    using (var r=Wire.Reader(frame))
                    {
                        r.ReadByte(); snapshot=Wire.Text(r,Wire.MaxWorld); Wire.End(r);
                        Wire.Check(snapshot.Length>0);
                    }
                    break;
                case Wire.Action:
                    using (var r=Wire.Reader(frame))
                    {
                        r.ReadByte();
                        Wire.Check(Wire.ValidKind(Wire.Text(r,192)));
                        Wire.Text(r,Wire.MaxAction); Wire.End(r);
                    }
                    break;
                default: throw new InvalidDataException("Unexpected operation.");
            }
            lock (gate)
            {
                if (!running || members[source.Id]!=source || source.Closed) return;
                if (op==Wire.Pose)
                {
                    source.LastPose=frame; source.LastPoseTime=Wire.Now;
                    source.Health=BitConverter.ToSingle(frame,6+32*4);
                }
                else if (op==Wire.Ready) source.Ready=frame[6]!=0;
                else if (op==Wire.World)
                {
                    if (source.Id!=leader) return;
                    world=snapshot;
                }
                RelayExcept(source,frame);
            }
        }

        internal RoomStatus Status()
        {
            lock (gate)
            {
                var s=new RoomStatus { Count=count, HasWorld=world.Length>0, Uptime=running ? Wire.Now-start : 0,
                    Received=Interlocked.Read(ref received), Sent=Interlocked.Read(ref sent),
                    Online=running, Discovery=discoveryActive };
                for (int i=0;i<Wire.Slots;i++)
                {
                    var m=members[i];
                    if (m==null) continue;
                    if (m.Ready) s.Ready++;
                    s.Members[i]=new MemberStatus { Name=m.Name, Leader=leader==i, Ready=m.Ready, Health=m.Health,
                        HasPose=m.LastPose!=null, PoseAge=Wire.Now-m.LastPoseTime };
                }
                return s;
            }
        }

        public void Dispose()
        {
            lock(gate)
            {
                if (!running) return;
                running=false; discoveryActive=false;
                if (watchdog!=null) watchdog.Dispose();
                listener.Stop();
                if (discovery!=null) discovery.Close();
                foreach (var conn in open) conn.Close();
                log.Add("Room closed.");
            }
        }

        private sealed class Connection
        {
            private readonly Relay room;
            private readonly TcpClient client;
            private readonly Stream stream;
            internal readonly string InternetCode;
            private readonly FrameQueue sendQueue=new FrameQueue();
            internal readonly IPAddress Address;
            internal int Id=-1;
            internal long Order;
            internal string Name="";
            internal bool Ready;
            internal byte[] LastPose;
            internal double LastPoseTime;
            internal float Health;
            private int closed;
            private long lastRead;
            private double lastCheck=Wire.Now, packetCredit=300, byteCredit=4194304;
            internal bool Closed { get { return Volatile.Read(ref closed)!=0; } }
            internal double LastRead { get { return Interlocked.Read(ref lastRead)*Wire.TickSeconds; } }

            internal Connection(Relay relay,TcpClient tcp,IPAddress address,Stream target=null,string internetCode=null)
            {
                room=relay; client=tcp; stream=target??tcp.GetStream(); Address=address; InternetCode=internetCode;
                lastRead=System.Diagnostics.Stopwatch.GetTimestamp();
            }

            internal void Close()
            {
                if (Interlocked.Exchange(ref closed,1)!=0) return;
                sendQueue.Close();
                try { client.Close(); } catch (Exception) { }
            }
            internal void Send(byte[] frame)
            {
                if (!Closed && !sendQueue.Enqueue(frame)) Close();
            }
            private void Writer()
            {
                try
                {
                    while (!Closed)
                    {
                        byte[] frame=sendQueue.Take(1000);
                        if (frame==null) continue;
                        stream.Write(frame,0,frame.Length);
                        Interlocked.Add(ref room.sent,frame.Length);
                    }
                }
                catch (Exception) { Close(); }
            }

            private void Reject(string reason)
            {
                var frame=Wire.Packet(Wire.Reject,delegate(BinaryWriter writer){ Wire.Text(writer,reason,160); });
                stream.Write(frame,0,frame.Length);
            }

            private bool Admit(byte[] header)
            {
                var greeting=Wire.Read(stream,header,128);
                if (greeting[4]!=Wire.Hello) return false;
                using (var r=Wire.Reader(greeting))
                {
                    if (r.ReadUInt32()!=Wire.Magic || r.ReadUInt16()!=Wire.Version)
                    { Reject("Update the game and PC server together."); return false; }
                    string requested=Wire.Text(r,64), key=Wire.Text(r,8);
                    Wire.End(r);
                    string problem=room.Join(this,requested,key);
                    if (problem!=null) { Reject(problem); return false; }
                }
                return true;
            }
            internal void Receive()
            {
                try
                {
                    byte[] header=new byte[4];
                    if (!Admit(header)) return;
                    var ws=stream as WsChannel;
                    if (ws!=null) ws.Admitted();
                    client.ReceiveTimeout=Wire.TimeoutMs;
                    StartWorker("Hollow Acre writer",Writer);
                    while (!Closed)
                    {
                        byte[] frame=Wire.Read(stream,header);
                        Interlocked.Exchange(ref lastRead,System.Diagnostics.Stopwatch.GetTimestamp());
                        Interlocked.Add(ref room.received,frame.Length);
                        double now=Wire.Now, elapsed=now-lastCheck;
                        packetCredit=Math.Min(300,packetCredit+elapsed*150)-1;
                        byteCredit=Math.Min(4194304,byteCredit+elapsed*2097152)-frame.Length;
                        lastCheck=now;
                        if (packetCredit<0 || byteCredit<0) break;
                        room.Process(this,frame);
                    }
                }
                catch (IOException) { }
                catch (SocketException) { }
                catch (ObjectDisposedException) { }
                catch (InvalidDataException) { }
                catch (DecoderFallbackException) { }
                catch (Exception e) { if (room.running) room.log.Add("Session closed. "+e.GetType().Name); }
                finally { Close(); room.Leave(this); }
            }
        }
    }
}
