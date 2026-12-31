using System;
using System.IO;
using System.Text;

namespace HollowAcre.Net
{
    /// <summary>One instance per player. All public calls and events run on the game's main thread.</summary>
    public sealed class CoopClient : IDisposable
    {
        public const int DefaultPort=Wire.Port, MaxPlayers=Wire.Slots;
        public readonly Peer[] Peers=new Peer[MaxPlayers];
        public bool Connected { get; private set; }
        public bool Connecting { get { return transport!=null && !Connected; } }
        public int LocalId { get; private set; }
        public int HostId { get; private set; }
        public bool IsHost { get { return Connected && LocalId==HostId; } }
        public int PlayerCount { get; private set; }
        public string LatestWorld { get; private set; }
        public string Endpoint { get { return transport==null ? "" : transport.Endpoint; } }
        public string Status { get { return Connecting ? transport.Progress : status; } }
        public int PingMs { get { return transport==null ? -1 : transport.Latency; } }
        public bool AllReady
        {
            get
            {
                if (!Connected || PlayerCount==0) return false;
                for (int i=0;i<MaxPlayers;i++) if (Peers[i]!=null && !Peers[i].Ready) return false;
                return true;
            }
        }

        public event Action<int> PlayerJoined;
        public event Action<int> PlayerLeft;
        public event Action<bool> AuthorityChanged;
        public event Action<string> WorldReceived;
        public event Action<int,string,string> ActionReceived;

        private ClientTransport transport;
        private readonly int discoveryPort;
        private string status="Offline";
        private double nextPose, nextWorld;
        private string pendingWorld;

        public CoopClient() : this(DefaultPort) { }
        public CoopClient(int port)
        {
            discoveryPort=port>0 && port<=65535 ? port : DefaultPort;
            LocalId=HostId=-1; LatestWorld="";
        }

        // Empty discovers LAN rooms. Accepts PC hostname[:port], IPv4[:port], wss://host,
        // or the short Cloudflare invite. The optional #code can also be entered separately.
        public void Connect(string hostPort="", string code="", string name="")
        {
            Disconnect();
            var endpoint=new RoomAddress();
            string failure=endpoint.Parse(hostPort,code,discoveryPort);
            if (failure!=null) { status=failure;return; }
            transport=new ClientTransport(endpoint,Wire.Callsign(name));
        }

        // Detach immediately, but give an intentional leader departure the
        // same send ordering as a normal mission update. Connection errors
        // use Disconnect directly and never try to drain the failed socket.
        public void LeaveWithWorld(string snapshot)
        {
            if(IsHost && PlayerCount>1 && !String.IsNullOrEmpty(snapshot))
            {
                PublishWorld(snapshot);
                var old=transport;
                transport=null;
                old.CloseAfterDrain();
            }
            Disconnect();
        }

        public void Disconnect()
        {
            var old=transport; transport=null;
            if (old!=null) old.Close("Disconnected.");
            Connected=false; LocalId=HostId=-1; PlayerCount=0; LatestWorld="";
            nextPose=nextWorld=0; pendingWorld=null;
            Array.Clear(Peers,0,Peers.Length);
            status="Offline";
        }

        public void Dispose() { Disconnect(); }

        private void Fail(string reason)
        {
            Disconnect();
            status=String.IsNullOrEmpty(reason) ? "Disconnected." : reason;
        }

        public void Pump()
        {
            ClientTransport active=transport;
            if (active==null) return;
            int processed=0;
            while (active==transport && processed++<256)
            {
                byte[] packet=active.Incoming.Take();
                if (packet==null) break;
                try { Dispatch(active,packet); }
                catch (InvalidDataException) { Fail("Server sent an invalid update."); return; }
                catch (EndOfStreamException) { Fail("Server sent an incomplete update."); return; }
                catch (DecoderFallbackException) { Fail("Server sent invalid text."); return; }
            }
            if (active!=transport) return;
            if (active.Reason!=null) { Fail(active.Reason); return; }
            if (IsHost && pendingWorld!=null && Wire.Now>=nextWorld) PublishWorld(pendingWorld);
        }

        public void SetReady(bool ready)
        {
            if (!Connected || Peers[LocalId].Ready==ready) return;
            Peers[LocalId].Ready=ready;
            transport.Send(Wire.Packet(Wire.Ready,delegate(BinaryWriter w) {
                w.Write((byte)LocalId); w.Write(ready);
            },7));
        }

        public void SendPose(PlayerPose p)
        {
            if (!Connected) return;
            double now=Wire.Now;
            if (now<nextPose) return;
            nextPose=now+0.039;
            Peers[LocalId].Record(p);
            transport.Send(Wire.Packet(Wire.Pose,delegate(BinaryWriter w) {
                w.Write((byte)LocalId); p.Write(w);
            },Wire.PoseBytes+6));
        }

        public void SendWorld(string json) { SendWorld(json,false); }
        public void SendWorld(string json, bool force)
        {
            if (!IsHost || String.IsNullOrEmpty(json)) return;
            if (!force && Wire.Now<nextWorld) { pendingWorld=json; return; }
            PublishWorld(json);
        }

        private void PublishWorld(string json)
        {
            pendingWorld=null;
            if (Wire.Utf8.GetByteCount(json)>Wire.MaxWorld) { status="Mission update exceeds 96 KiB."; return; }
            LatestWorld=json;
            nextWorld=Wire.Now+(1d/12d);
            transport.Send(Wire.Packet(Wire.World,delegate(BinaryWriter w) {
                w.Write((byte)LocalId); Wire.Text(w,json,Wire.MaxWorld);
            },json.Length+10));
        }

        public void SendAction(CoopAction kind, string json="") { SendAction(kind.ToString(),json); }
        public void SendAction(string kind, string json="")
        {
            if (!Connected || !Wire.ValidKind(kind)) return;
            json=json??"";
            if (Wire.Utf8.GetByteCount(json)>Wire.MaxAction) { status="Action exceeds 8 KiB."; return; }
            transport.Send(Wire.Packet(Wire.Action,delegate(BinaryWriter w) {
                w.Write((byte)LocalId); Wire.Text(w,kind,192); Wire.Text(w,json,Wire.MaxAction);
            },json.Length+kind.Length+14));
        }

        private static int Slot(BinaryReader reader)
        {
            int slot=reader.ReadByte(); Wire.Check(slot<MaxPlayers); return slot;
        }
        private Peer Existing(BinaryReader reader)
        {
            var peer=Peers[Slot(reader)]; Wire.Check(peer!=null); return peer;
        }

        private void Welcome(ClientTransport active, BinaryReader reader)
        {
            Wire.Check(!Connected && reader.ReadUInt32()==Wire.Magic && reader.ReadUInt16()==Wire.Version);
            LocalId=Slot(reader); HostId=Slot(reader); PlayerCount=reader.ReadByte();
            Wire.Check(PlayerCount>=1 && PlayerCount<=MaxPlayers);
            for (int i=0;i<PlayerCount;++i)
            {
                int id=Slot(reader);
                Wire.Check(Peers[id]==null);
                var peer=new Peer(id,Wire.Callsign(Wire.Text(reader,64)));
                peer.Ready=reader.ReadBoolean();
                if (reader.ReadBoolean()) peer.Record(PlayerPose.Read(reader));
                Peers[id]=peer;
            }
            Wire.Check(Peers[LocalId]!=null && Peers[HostId]!=null);
            LatestWorld=Wire.Text(reader,Wire.MaxWorld);
            Wire.End(reader);
            Connected=true; status="Connected";
            if (AuthorityChanged!=null) AuthorityChanged(IsHost);
            for (int i=0;i<MaxPlayers && active==transport;++i)
                if (i!=LocalId && Peers[i]!=null && PlayerJoined!=null) PlayerJoined(i);
            if (active==transport && !IsHost && LatestWorld.Length>0 && WorldReceived!=null)
                WorldReceived(LatestWorld);
        }

        private void Dispatch(ClientTransport active, byte[] packet)
        {
            byte op=packet[4];
            using (var r=Wire.Reader(packet))
            {
                if (op==Wire.Welcome) { Welcome(active,r); return; }
                Wire.Check(Connected);
                switch (op)
                {
                    case Wire.Join:
                    {
                        int id=Slot(r);
                        Wire.Check(Peers[id]==null);
                        string name=Wire.Callsign(Wire.Text(r,64)); Wire.End(r);
                        Peers[id]=new Peer(id,name);
                        PlayerCount++;
                        if (PlayerJoined!=null) PlayerJoined(id);
                        break;
                    }
                    case Wire.Leave:
                    {
                        int id=Existing(r).Id, leader=Existing(r).Id; Wire.End(r);
                        Wire.Check(id!=LocalId && leader!=id);
                        bool wasHost=IsHost;
                        Peers[id]=null; PlayerCount--; HostId=leader;
                        if (PlayerLeft!=null) PlayerLeft(id);
                        if (active==transport && wasHost!=IsHost && AuthorityChanged!=null) AuthorityChanged(IsHost);
                        break;
                    }
                    case Wire.Ready:
                    {
                        var peer=Existing(r); peer.Ready=r.ReadBoolean(); Wire.End(r); break;
                    }
                    case Wire.Pose:
                    {
                        var peer=Existing(r); peer.Record(PlayerPose.Read(r)); Wire.End(r); break;
                    }
                    case Wire.World:
                    {
                        int source=Existing(r).Id; Wire.Check(source==HostId);
                        LatestWorld=Wire.Text(r,Wire.MaxWorld); Wire.End(r);
                        if (!IsHost && WorldReceived!=null) WorldReceived(LatestWorld);
                        break;
                    }
                    case Wire.Action:
                    {
                        int source=Existing(r).Id;
                        string kind=Wire.Text(r,192); Wire.Check(Wire.ValidKind(kind));
                        string json=Wire.Text(r,Wire.MaxAction); Wire.End(r);
                        if (ActionReceived!=null) ActionReceived(source,kind,json);
                        break;
                    }
                    default: throw new InvalidDataException();
                }
            }
        }
    }
}
