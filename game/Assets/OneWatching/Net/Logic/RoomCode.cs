using System;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
namespace OneWatching.Coop
{
    /// <summary>
    /// Room codes for direct play are the host's address in a form people can read aloud: "7K2M-9QXA". No server is involved.
    /// 8 characters for the usual port, 12 for another one. Letters that sound or look alike are not used, and a checksum catches typos.
    /// </summary>
    public static class RoomCode
    {
        public const ushort DefaultPort = 7777; const string Abc = "0123456789ABCDEFGHJKMNPQRSTVWXYZ";
        public static string Encode(IPAddress ip, ushort port = DefaultPort)
        {
            var b = ip.GetAddressBytes(); if (b.Length != 4) throw new ArgumentException("room codes carry IPv4 addresses");
            ulong v = (ulong)b[0] << 24 | (ulong)b[1] << 16 | (ulong)b[2] << 8 | b[3];
            return port == DefaultPort ? Text(Mix(v, 32) << 8 | Check(v, 8), 8) : Text(Mix(v << 16 | port, 48) << 12 | Check(v << 16 | port, 12), 12);
        }
        /// <summary>Accepts a code (any case, spaces and dashes ignored), "1.2.3.4", "1.2.3.4:7777", "[::1]:7777" or "localhost".</summary>
        public static bool TryParse(string text, out string address, out ushort port)
        {
            address = null; port = DefaultPort; text = text?.Trim(); if (string.IsNullOrEmpty(text) || text.Length > 64) return false;
            if (text.Equals("localhost", StringComparison.OrdinalIgnoreCase)) { address = "127.0.0.1"; return true; }
            if (text[0] == '[') { int e = text.IndexOf(']'); if (e < 0) return false; if (e + 1 < text.Length && !(text[e + 1] == ':' && Port(text.Substring(e + 2), out port))) return false; return Ip(text.Substring(1, e - 1), AddressFamily.InterNetworkV6, out address); }
            if (text.IndexOf('.') >= 0) { int c = text.IndexOf(':'); if (c >= 0) { if (!Port(text.Substring(c + 1), out port)) return false; text = text.Substring(0, c); } return text.Split('.').Length == 4 && Ip(text, AddressFamily.InterNetwork, out address); }
            if (text.IndexOf(':') != text.LastIndexOf(':')) return Ip(text, AddressFamily.InterNetworkV6, out address);
            return Decode(text, out address, out port);
        }
        static bool Ip(string s, AddressFamily f, out string a) { a = null; if (!IPAddress.TryParse(s, out var ip) || ip.AddressFamily != f) return false; a = ip.ToString(); return true; }
        static bool Port(string s, out ushort p) => ushort.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out p) && p > 0;
        static bool Decode(string text, out string address, out ushort port)
        {
            address = null; port = DefaultPort; ulong v = 0; int n = 0;
            foreach (char raw in text)
            {
                char c = char.ToUpperInvariant(raw); if (c == '-' || c == ' ') continue; if (c == 'O') c = '0'; else if (c == 'I' || c == 'L') c = '1'; else if (c == 'U') c = 'V';
                int d = Abc.IndexOf(c); if (d < 0 || ++n > 12) return false; v = v << 5 | (uint)d;
            }
            ulong ip; if (n == 8) { ip = Mix(v >> 8, 32); if (Check(ip, 8) != (v & 0xFF)) return false; }
            else if (n == 12) { ulong all = Mix(v >> 12, 48); if (Check(all, 12) != (v & 0xFFF)) return false; port = (ushort)all; ip = all >> 16; if (port == 0) return false; }
            else return false;
            address = $"{ip >> 24 & 255}.{ip >> 16 & 255}.{ip >> 8 & 255}.{ip & 255}"; return true;
        }
        // Neighbouring addresses should not give codes that differ in one letter. Self-inverse.
        static ulong Mix(ulong v, int bits) { ulong half = (1ul << bits / 2) - 1, lo = v & half, hi = v >> bits / 2; hi ^= (lo * 40503 + 0x5A17 ^ lo >> 3) & half; return hi << bits / 2 | lo; }
        static ulong Check(ulong v, int bits) { uint h = 2166136261; for (int i = 0; i < 8; i++) { h ^= (byte)(v >> i * 8); h *= 16777619; } h ^= h >> 15; return h & ((1u << bits) - 1); }
        static string Text(ulong v, int n) { var sb = new StringBuilder(n + 2); for (int i = n - 1; i >= 0; i--) { sb.Append(Abc[(int)(v >> i * 5 & 31)]); if (i > 0 && i % 4 == 0) sb.Append('-'); } return sb.ToString(); }

        /// <summary>The address other machines in the same network most likely reach us on.</summary>
        public static IPAddress LocalAddress()
        {
            try { using var s = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp); s.Connect("192.0.2.1", 9); if (s.LocalEndPoint is IPEndPoint e && !IPAddress.IsLoopback(e.Address)) return e.Address; } catch (SocketException) { } // no packet is sent; the system only picks the interface
            try { foreach (var a in Dns.GetHostEntry(Dns.GetHostName()).AddressList) if (a.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(a)) return a; } catch (SocketException) { }
            return IPAddress.Loopback;
        }
    }

    /// <summary>The small packet a waiting host sends into the local network.</summary>
    public static class Beacon
    {
        public const int Port = 47771; const uint Magic = 0x42435731;
        public static int Write(WireWriter w, Hello host, ushort gamePort, bool full) { w.Len = 0; w.U32(Magic).U16(host.Protocol).Str(host.Build).U32(host.Content).U16(gamePort).U8(host.WantedRole).Bool(full); return w.Len; }
        public static bool Read(byte[] data, int len, out Hello host, out ushort gamePort, out bool full)
        { var r = new WireReader(data, len); host = default; gamePort = 0; full = false; if (r.U32() != Magic) return false; host.Protocol = r.U16(); host.Build = r.Str(32); host.Content = r.U32(); gamePort = r.U16(); host.WantedRole = r.U8(); full = r.Bool(); return r.AtEnd && gamePort > 0; }
    }
}
