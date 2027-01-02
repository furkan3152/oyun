using System;
using System.Text;
using UnityEngine;
namespace OneWatching.Coop
{
    /// <summary>Growing little-endian writer. Kept and reused, so sending does not allocate.</summary>
    public sealed class WireWriter
    {
        public byte[] Buf = new byte[1200]; public int Len;
        public WireWriter Begin(Msg m) { Len = 0; return U8((byte)m); }
        void Need(int n) { if (Len + n > Buf.Length) Array.Resize(ref Buf, Math.Max(Buf.Length * 2, Len + n)); }
        public WireWriter U8(byte v) { Need(1); Buf[Len++] = v; return this; }
        public WireWriter Bool(bool v) => U8(v ? (byte)1 : (byte)0);
        public WireWriter U16(ushort v) { Need(2); Buf[Len++] = (byte)v; Buf[Len++] = (byte)(v >> 8); return this; }
        public WireWriter U32(uint v) { U16((ushort)v); return U16((ushort)(v >> 16)); }
        public WireWriter F32(float v) => U32(unchecked((uint)BitConverter.SingleToInt32Bits(v)));
        public WireWriter F64(double v) { long b = BitConverter.DoubleToInt64Bits(v); U32((uint)b); return U32((uint)(b >> 32)); }
        public WireWriter V3(Vector3 v) { F32(v.x); F32(v.y); return F32(v.z); }
        /// <summary>Any angle in degrees, 0.0055 degree steps.</summary>
        public WireWriter Angle(float deg) => U16((ushort)(int)Math.Round(Repeat(deg) / 360f * 65536f));
        /// <summary>Range 0..1 in a byte.</summary>
        public WireWriter Unit(float v) => U8((byte)Mathf.Clamp(Mathf.RoundToInt(v * 255f), 0, 255));
        public WireWriter Str(string s)
        {
            s ??= ""; int n = Encoding.UTF8.GetByteCount(s); if (n > ushort.MaxValue) throw new ArgumentException("string too long for the wire");
            U16((ushort)n); Need(n); Encoding.UTF8.GetBytes(s, 0, s.Length, Buf, Len); Len += n; return this;
        }
        static float Repeat(float d) { d %= 360f; if (d < 0) d += 360f; return d; }
    }

    /// <summary>Reader that never throws and never reads past the end: after a bad read Ok is false and every value is zero.</summary>
    public struct WireReader
    {
        readonly byte[] b; readonly int end; int p; public bool Ok { get; private set; }
        public WireReader(byte[] buf, int len) { b = buf; end = len; p = 0; Ok = buf != null && len <= buf.Length && len >= 0; }
        public int Left => end - p; public bool AtEnd => Ok && p == end;
        bool Take(int n) { if (!Ok || n < 0 || p + n > end) { Ok = false; return false; } p += n; return true; }
        public void Fail() => Ok = false;
        public byte U8() => Take(1) ? b[p - 1] : (byte)0;
        public bool Bool() => U8() != 0;
        public ushort U16() => Take(2) ? (ushort)(b[p - 2] | b[p - 1] << 8) : (ushort)0;
        public uint U32() { uint a = U16(); return a | (uint)U16() << 16; }
        public float F32() { float f = BitConverter.Int32BitsToSingle(unchecked((int)U32())); if (float.IsNaN(f) || float.IsInfinity(f)) { Ok = false; return 0; } return f; }
        public double F64() { ulong a = U32(); a |= (ulong)U32() << 32; double d = BitConverter.Int64BitsToDouble(unchecked((long)a)); if (double.IsNaN(d) || double.IsInfinity(d)) { Ok = false; return 0; } return d; }
        public Vector3 V3() { float x = F32(), y = F32(), z = F32(); return new Vector3(x, y, z); }
        public float Angle() => U16() * (360f / 65536f);
        public float Unit() => U8() / 255f;
        public string Str(int maxBytes) { int n = U16(); if (n > maxBytes) { Ok = false; return ""; } return Take(n) ? Encoding.UTF8.GetString(b, p - n, n) : ""; }
    }

    public enum Msg : byte
    {
        Clock = 1, ClockReply, Avatar, Seen, Names, Horde, Door, DoorAsk, Power, Prop, PropDrop, PropClaim, PropClaimReply, Begin, Beat, Restart,
        User, Post, Arrive, ArriveBoth, Secret, SecretBoth, Caught, CaughtBoth, Rescue, Rescued, Ping, Noise, Welcome, Joined, Checkpoint, Despawn, Bye, /** things only one of them saw; nobody sends it any more, the number stays taken */ Vision, Panel, Switch, Thing, Book, Dial,
        /** the night in 400 bytes */ State, /** somebody is put somewhere and made ready, and what happens to him there */ Tuck, /** he has it on his disk */ SaveAck, /** a guest who kept playing alone hands the night back */ Further
    }

    public static class Angles
    {
        public static float Delta(float from, float to) { float d = (to - from) % 360f; if (d > 180f) d -= 360f; if (d < -180f) d += 360f; return d; }
        public static float Lerp(float a, float b, float t) => a + Delta(a, b) * t;
        /// <summary>Unity look direction. Pitch is positive when looking down, like transform.eulerAngles.x.</summary>
        public static Vector3 Dir(float yaw, float pitch) { float y = yaw * Mathf.Deg2Rad, p = pitch * Mathf.Deg2Rad, c = Mathf.Cos(p); return new Vector3(Mathf.Sin(y) * c, -Mathf.Sin(p), Mathf.Cos(y) * c); }
        public static void FromDir(Vector3 d, out float yaw, out float pitch) { yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; pitch = -Mathf.Atan2(d.y, Mathf.Sqrt(d.x * d.x + d.z * d.z)) * Mathf.Rad2Deg; }
        /// <summary>Degrees between a look direction and a point, 0 for the eye position itself.</summary>
        public static float Between(Vector3 eye, Vector3 dir, Vector3 point)
        {
            var to = point - eye; float m = Mathf.Sqrt(to.sqrMagnitude * dir.sqrMagnitude); if (m < 1e-5f) return 0;
            return Mathf.Acos(Mathf.Clamp(Vector3.Dot(to, dir) / m, -1f, 1f)) * Mathf.Rad2Deg;
        }
    }
}
