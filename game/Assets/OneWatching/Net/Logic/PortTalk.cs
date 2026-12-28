// What is said to a router to get one port (16, 7.0), as text and bytes. No sockets here.
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
namespace OneWatching.Coop
{
    /// <summary>What the line of this home is worth, for one honest sentence in the lobby.</summary>
    public enum LineKind { /** not asked, or not known yet */ Unknown, /** the port is open: a friend anywhere can join */ Open, /** only machines in the same house */ House, /** the provider shares one address between many homes */ Shared }

    public static class PortTalk
    {
        public const string Multicast = "239.255.255.250"; public const int SearchPort = 1900, PmpPort = 5351, MostText = 64 * 1024; public const uint Lease = 7200; public const string Label = "1 WATCHING";
        public static readonly string[] Targets = { "urn:schemas-upnp-org:device:InternetGatewayDevice:1", "urn:schemas-upnp-org:service:WANIPConnection:1", "urn:schemas-upnp-org:service:WANPPPConnection:1" };
        public static string Search(string target) => $"M-SEARCH * HTTP/1.1\r\nHOST: {Multicast}:{SearchPort}\r\nMAN: \"ssdp:discover\"\r\nMX: 1\r\nST: {target}\r\n\r\n";

        /// <summary>A number of the public net: not a house, not a provider's shared range, not a machine itself.</summary>
        public static bool IsPublic(IPAddress ip)
        {
            if (ip == null || ip.AddressFamily != AddressFamily.InterNetwork) return false; var b = ip.GetAddressBytes();
            return !(b[0] is 0 or 10 or 127 || b[0] == 100 && b[1] >= 64 && b[1] < 128 || b[0] == 169 && b[1] == 254 || b[0] == 172 && b[1] >= 16 && b[1] < 32 || b[0] == 192 && b[1] == 168 || b[0] == 192 && b[1] == 0 && b[2] is 0 or 2 || b[0] == 198 && b[1] is 18 or 19 || b[0] >= 224);
        }
        public static LineKind Judge(bool opened, IPAddress outer) => outer != null && !IsPublic(outer) ? LineKind.Shared : opened && outer != null ? LineKind.Open : LineKind.House;

        /// <summary>Where the router describes itself. Only a plain address of the very machine that answered is followed: nobody in the house gets to send us anywhere else.</summary>
        public static bool Location(string reply, IPAddress from, out Uri at)
        {
            at = null; if (reply == null || reply.Length > MostText || from == null || IsPublic(from) || !reply.StartsWith("HTTP/1.1 200", StringComparison.OrdinalIgnoreCase)) return false;
            foreach (var line in reply.Split('\n')) { int c = line.IndexOf(':'); if (c <= 0 || !line.Substring(0, c).Trim().Equals("location", StringComparison.OrdinalIgnoreCase)) continue; return Uri.TryCreate(line.Substring(c + 1).Trim(), UriKind.Absolute, out at) && Same(at, from); } return false;
        }
        static bool Same(Uri u, IPAddress ip) => u.Scheme == "http" && u.Port > 0 && IPAddress.TryParse(u.Host, out var h) && h.Equals(ip);
        /// <summary>The place for orders in the description of the router, and the exact name of the service.</summary>
        public static bool Control(string xml, Uri described, out Uri at, out string service)
        {
            at = null; service = null; if (xml == null || xml.Length > MostText || described == null) return false; int p = 0;
            while ((p = xml.IndexOf("<service>", p, StringComparison.OrdinalIgnoreCase)) >= 0)
            {
                int e = xml.IndexOf("</service>", p, StringComparison.OrdinalIgnoreCase); if (e < 0) return false; string s = xml.Substring(p, e - p), type = Tag(s, "serviceType"), url = Tag(s, "controlURL"); p = e;
                if (type == null || url == null || type.Length > 80 || !(type.StartsWith("urn:schemas-upnp-org:service:WANIPConnection:", StringComparison.Ordinal) || type.StartsWith("urn:schemas-upnp-org:service:WANPPPConnection:", StringComparison.Ordinal))) continue; if (type.IndexOfAny(new[] { '"', '<', '>', '\r', '\n' }) >= 0) continue;
                if (!Uri.TryCreate(described, url, out at) || at.Scheme != "http" || at.Host != described.Host) { at = null; continue; } service = type; return true;
            }
            return false;
        }
        /// <summary>The text of an element, whatever stands before its name.</summary>
        public static string Tag(string xml, string name)
        {
            for (int p = 0; xml != null && (p = xml.IndexOf(name, p, StringComparison.OrdinalIgnoreCase)) > 0; p += name.Length)
            {
                int o = p - 1; if (xml[o] == ':') while (o > 0 && xml[o] != '<' && xml[o] != '/') o--; if (xml[o] != '<') continue; int a = p + name.Length; if (a >= xml.Length || xml[a] != '>' && xml[a] != ' ') continue; a = xml.IndexOf('>', a) + 1; if (a <= 0) return null; int e = xml.IndexOf('<', a); return e < 0 ? null : xml.Substring(a, e - a).Trim();
            }
            return null;
        }
        public static string Order(string service, string action, params (string name, string value)[] args) { var b = new StringBuilder("<?xml version=\"1.0\"?>\r\n<s:Envelope xmlns:s=\"http://schemas.xmlsoap.org/soap/envelope/\" s:encodingStyle=\"http://schemas.xmlsoap.org/soap/encoding/\"><s:Body><u:").Append(action).Append(" xmlns:u=\"").Append(service).Append("\">"); foreach (var (n, v) in args) b.Append('<').Append(n).Append('>').Append(v).Append("</").Append(n).Append('>'); return b.Append("</u:").Append(action).Append("></s:Body></s:Envelope>\r\n").ToString(); }
        public static string Open(string service, IPAddress me, ushort port, uint lease) => Order(service, "AddPortMapping", ("NewRemoteHost", ""), ("NewExternalPort", port.ToString()), ("NewProtocol", "UDP"), ("NewInternalPort", port.ToString()), ("NewInternalClient", me.ToString()), ("NewEnabled", "1"), ("NewPortMappingDescription", Label), ("NewLeaseDuration", lease.ToString()));
        public static string Close(string service, ushort port) => Order(service, "DeletePortMapping", ("NewRemoteHost", ""), ("NewExternalPort", port.ToString()), ("NewProtocol", "UDP"));
        public static string Outer(string service) => Order(service, "GetExternalIPAddress");
        public static byte[] Post(Uri at, string service, string action, string body) { var b = Encoding.UTF8.GetBytes(body); var h = Encoding.ASCII.GetBytes($"POST {at.PathAndQuery} HTTP/1.1\r\nHOST: {at.Host}:{at.Port}\r\nCONTENT-TYPE: text/xml; charset=\"utf-8\"\r\nSOAPACTION: \"{service}#{action}\"\r\nCONTENT-LENGTH: {b.Length}\r\nCONNECTION: close\r\n\r\n"); var r = new byte[h.Length + b.Length]; Buffer.BlockCopy(h, 0, r, 0, h.Length); Buffer.BlockCopy(b, 0, r, h.Length, b.Length); return r; }
        public static byte[] Get(Uri at) => Encoding.ASCII.GetBytes($"GET {at.PathAndQuery} HTTP/1.1\r\nHOST: {at.Host}:{at.Port}\r\nCONNECTION: close\r\n\r\n");
        public static bool Ok(string reply) => reply != null && reply.Length > 12 && reply.StartsWith("HTTP/1.", StringComparison.Ordinal) && reply.Substring(8, 4) == " 200";

        // the second way: a few bytes to the router itself
        public static byte[] PmpOuter() => new byte[] { 0, 0 };
        /** seconds 0 closes it again */ public static byte[] PmpMap(ushort port, uint seconds) => new[] { (byte)0, (byte)1, (byte)0, (byte)0, (byte)(port >> 8), (byte)port, (byte)(seconds > 0 ? port >> 8 : 0), (byte)(seconds > 0 ? port : 0), (byte)(seconds >> 24), (byte)(seconds >> 16), (byte)(seconds >> 8), (byte)seconds };
        public static bool PmpOuter(byte[] r, out IPAddress ip) { ip = null; if (r == null || r.Length < 12 || r[0] != 0 || r[1] != 128 || r[2] != 0 || r[3] != 0) return false; ip = new IPAddress(new[] { r[8], r[9], r[10], r[11] }); return true; }
        public static bool PmpMapped(byte[] r, ushort inside, out ushort outside) { outside = 0; if (r == null || r.Length < 16 || r[0] != 0 || r[1] != 129 || r[2] != 0 || r[3] != 0 || (r[8] << 8 | r[9]) != inside) return false; outside = (ushort)(r[10] << 8 | r[11]); return outside != 0; }
    }
}
