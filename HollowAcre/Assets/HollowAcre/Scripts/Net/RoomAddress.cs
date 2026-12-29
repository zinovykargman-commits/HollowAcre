using System;
using System.Globalization;

namespace HollowAcre.Net
{
    // Parse invites without putting the room secret in a request URL, a DNS name or a log.
    // Use a plain host:port for a LAN or a routed TCP room. Explicit wss:// URLs always
    // use the dedicated game route, even when the caller omits the path.
    internal sealed class RoomAddress
    {
        private const string CloudSuffix=".trycloudflare.com";
        internal string Host, Code;
        internal int Port;
        internal bool WebSocket, Tls;

        private static bool Domain(string name)
        {
            if (name.Length<1 || name.Length>253) return false;
            foreach (string component in name.Split('.'))
            {
                if (component.Length<1 || component.Length>63 || component[0]=='-' || component[component.Length-1]=='-') return false;
                foreach (char c in component) if (c!='-' && (c<'a' || c>'z') && (c<'0' || c>'9')) return false;
            }
            return true;
        }

        internal string Parse(string input,string pin,int defaultPort)
        {
            string host=(input??"").Trim().ToLowerInvariant();
            Code=(pin??"").Trim();
            int token=host.IndexOf('#');
            if (token>=0)
            {
                string suffix=host.Substring(token+1).Trim();
                if (suffix.Length==0) return "Add the room code after #.";
                if (Code.Length!=0 && Code!=suffix) return "Enter only one room code.";
                Code=suffix;
                host=host.Substring(0,token).Trim();
            }
            if (!Wire.ValidCode(Code)) return "Use a 4 to 8 digit room code.";
            Port=defaultPort;
            if (host.Length==0) { Host=""; return null; }

            bool loopback=host.StartsWith("ws://",StringComparison.Ordinal);
            bool explicitTls=host.StartsWith("wss://",StringComparison.Ordinal) || host.StartsWith("https://",StringComparison.Ordinal);
            if (loopback || explicitTls) host=host.Substring(host.IndexOf("://",StringComparison.Ordinal)+3);
            int slash=host.IndexOf('/');
            if (slash>=0)
            {
                string path=host.Substring(slash);
                if (path!="/" && path!=WsChannel.Route) return "Use the room invite or PC address.";
                host=host.Substring(0,slash);
            }
            int colon=host.IndexOf(':');
            if (colon>=0)
            {
                if (!Int32.TryParse(host.Substring(colon+1),NumberStyles.None,CultureInfo.InvariantCulture,out Port) || Port<1 || Port>65535)
                    return "Invalid server port.";
                host=host.Substring(0,colon).Trim();
            }
            if (!Domain(host)) return "Enter a PC address or room invite.";
            bool shortened=colon<0 && !loopback && !explicitTls && host.IndexOf('.')<0 && host.IndexOf('-')!=host.LastIndexOf('-');
            if (shortened) host+=CloudSuffix;
            bool quick=host.EndsWith(CloudSuffix,StringComparison.Ordinal);
            if (loopback && host!="127.0.0.1") return "Use wss:// for Internet rooms.";
            WebSocket=quick || explicitTls || loopback;
            Tls=WebSocket && !loopback;
            if (WebSocket)
            {
                if (Code.Length!=8) return "Enter the 8-digit Internet code.";
                if (colon<0) Port=Tls ? 443 : 80;
            }
            else if (slash>=0) return "Enter a PC address or room invite.";
            Host=host;
            return null;
        }
    }
}
