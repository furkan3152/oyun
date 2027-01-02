using System;
using UnityEngine;
namespace OneWatching.Coop
{
    /// <summary>Token bucket. Allows short bursts, stops floods.</summary>
    public sealed class RateLimit
    {
        readonly double perSecond, burst; double tokens, last = double.NaN; public int Dropped { get; private set; }
        public RateLimit(double perSecond, double burst) { this.perSecond = perSecond; this.burst = tokens = burst; }
        public bool Take(double now) { if (!double.IsNaN(last)) tokens = Math.Min(burst, tokens + Math.Max(0, now - last) * perSecond); last = now; if (tokens < 1) { Dropped++; return false; } tokens -= 1; return true; }
    }

    /// <summary>Checks what the other machine claims before it touches our game. The partner is a friend, but the port is open to anyone.</summary>
    public sealed class RemoteGuard
    {
        /// <summary>Metres per second at time scale 1. The scooter is the fastest honest thing in the mall.</summary>
        public const float MaxSpeed = 12f, MaxReach = 4.5f, MaxX = 420f, MinY = -30f, MaxY = 40f; public const int MaxJumps = 4;
        bool has; AvatarFrame last; double lastAt, firstDrop = -1; readonly RateLimit jumps = new(MaxJumps / 10.0, MaxJumps), strikes = new(1, 120);
        public bool Abusive { get; private set; } public AvatarFrame Last => last;
        public void Reset() { has = false; firstDrop = -1; Abusive = false; }
        void Strike(double now) { if (!strikes.Take(now)) Abusive = true; }
        public static bool InWorld(Vector3 p) => Mathf.Abs(p.x) <= MaxX && Mathf.Abs(p.z) <= MaxX && p.y >= MinY && p.y <= MaxY;

        /// <summary>False: ignore the frame. A sudden honest correction (lag spike) is accepted after a second.</summary>
        public bool Accept(ref AvatarFrame f, double now, float timeScale)
        {
            if (!InWorld(f.Pos)) { Strike(now); return false; }
            if (has && !AvatarFrame.Newer(f.Seq, last.Seq)) return false;
            if (Math.Abs(f.Pitch) > 90.5f) f.Pitch = Mathf.Clamp(f.Pitch, -90f, 90f);
            f.EyeHeight = Mathf.Clamp(f.EyeHeight, 0.3f, 2.2f);
            if (f.Time > now + 0.5 || f.Time < now - 5) f.Time = now;
            if (has)
            {
                if (f.Time <= last.Time) f.Time = last.Time + 0.001;
                bool jump = f.Jumps != last.Jumps;
                if (jump) { if (!jumps.Take(now)) { Strike(now); return Late(ref f, now); } }
                else
                {
                    float dt = Mathf.Max(0.02f, (float)Math.Max(f.Time - last.Time, now - lastAt)); float allowed = MaxSpeed * Mathf.Max(1f, timeScale) * dt * 1.25f + 0.6f;
                    float dx = f.Pos.x - last.Pos.x, dz = f.Pos.z - last.Pos.z; // falling and stairs are not cheating
                    if (dx * dx + dz * dz > allowed * allowed) { Strike(now); return Late(ref f, now); }
                }
            }
            Keep(f, now); return true;
        }
        bool Late(ref AvatarFrame f, double now)
        {
            if (firstDrop < 0) { firstDrop = now; return false; }
            if (now - firstDrop < 1.0) return false;
            f.Jumps = (byte)(last.Jumps + 1); Keep(f, now); return true;
        }
        void Keep(AvatarFrame f, double now) { last = f; lastAt = now; has = true; firstDrop = -1; }
        /// <summary>He says that he looks at that thing. The host believes him unless it cannot be: his own picture of it may be a quarter of a second older, not somewhere else.</summary>
        public bool MayLookAt(Vector3 p, float half, float far) => has && (last.Eye - p).magnitude <= far + 4f && Angles.Between(last.Eye, Angles.Dir(last.Yaw, last.Pitch), p) <= half + 25f;
        /// <summary>The remote player is close enough to use this thing.</summary>
        public bool CanReach(Vector3 p, float extra = 0f) => has && (last.Pos + Vector3.up - p).sqrMagnitude <= (MaxReach + extra) * (MaxReach + extra);

        public const int MaxType = 48, MaxJson = 8 * 1024, MaxKey = 64, MaxPosts = 128;
        public static bool GoodName(string s, int max = MaxType)
        {
            if (string.IsNullOrEmpty(s) || s.Length > max) return false;
            foreach (char c in s) if (!(c < 128 && (char.IsLetterOrDigit(c) || c == '_' || c == '.' || c == '-' || c == ':'))) return false;
            return true;
        }
    }

    public struct Hello { public ushort Protocol; public string Build; public uint Content; public byte WantedRole; public ulong Token; }
    public enum GateResult { Accept, Rejoin, NotOurs, Version, Content, Full, Busy }

    /// <summary>Connection handshake. The reason sent back is a line id, so each player reads it in their own language.</summary>
    public static class Handshake
    {
        public const uint Magic = 0x48435731; public const ushort Protocol = 5; public const int MaxBytes = 128;
        public static byte[] Write(Hello h) { var w = new WireWriter(); w.U32(Magic).U16(h.Protocol).Str(h.Build).U32(h.Content).U8(h.WantedRole).U32((uint)h.Token).U32((uint)(h.Token >> 32)); var b = new byte[w.Len]; Array.Copy(w.Buf, b, w.Len); return b; }
        public static bool Read(byte[] data, out Hello h)
        {
            h = default; if (data == null || data.Length > MaxBytes) return false; var r = new WireReader(data, data.Length);
            if (r.U32() != Magic) return false; h.Protocol = r.U16(); h.Build = r.Str(32); h.Content = r.U32(); h.WantedRole = r.U8(); ulong lo = r.U32(); h.Token = lo | (ulong)r.U32() << 32; return r.AtEnd;
        }
        public static GateResult Decide(byte[] payload, Hello host, bool partnerPresent, ulong seatToken, out Hello guest)
        {
            if (!Read(payload, out guest)) return GateResult.NotOurs;
            if (guest.Protocol != host.Protocol || guest.Build != host.Build) return GateResult.Version;
            if (guest.Content != host.Content) return GateResult.Content;
            bool seat = guest.Token != 0 && guest.Token == seatToken;
            if (partnerPresent) return seat ? GateResult.Rejoin : GateResult.Full; // the seat owner replaces its own dead connection
            return seat ? GateResult.Rejoin : GateResult.Accept;
        }
        public static string LineId(GateResult r) => r switch { GateResult.NotOurs => "co_err_not_ours", GateResult.Version => "co_err_version", GateResult.Content => "co_err_content", GateResult.Full => "co_err_full", GateResult.Busy => "co_err_busy", _ => null };
        public static uint Fnv(string s, uint h = 2166136261) { if (s != null) foreach (char c in s) { h ^= c; h *= 16777619; } return h; }
        /// <summary>One number for what both have to have alike: the mall, every line of the story, and what he makes of their habits. The same mall with another story in it is another game.</summary>
        public static uint ContentOf(byte[] mall, System.Collections.Generic.IEnumerable<(string file, string text)> lines, string mind) { uint h = Fnv(mall); foreach (var (file, text) in lines) h = Fnv(text, Fnv(file, h)); return Fnv(mind, h); }
        public static uint Fnv(byte[] d, uint h = 2166136261) { foreach (byte c in d) { h ^= c; h *= 16777619; } return h; }
    }
}
