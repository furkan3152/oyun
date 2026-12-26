using System;
namespace OneWatching
{
    /// <summary>A set of zones (rooms, the street, the bedroom). Two words, so the mall may have 128 of them.</summary>
    public readonly struct RoomMask : IEquatable<RoomMask>
    {
        /// <summary>Most zones there can be. The shaders have the same number in OW_MAX_ZONES.</summary>
        public const int Size = 128;
        readonly ulong lo, hi; public RoomMask(ulong low, ulong high = 0) { lo = low; hi = high; }
        public static RoomMask None => default; public static RoomMask All => new(ulong.MaxValue, ulong.MaxValue);
        /// <summary>One zone. Outside 0..127 the set is empty: "no room" is -1 everywhere.</summary>
        public static RoomMask Bit(int zone) => (uint)zone >= Size ? default : zone < 64 ? new(1ul << zone) : new(0, 1ul << (zone - 64));
        /// <summary>Zones 0 to count - 1.</summary>
        public static RoomMask First(int count) => count <= 0 ? default : count >= Size ? All : count < 64 ? new((1ul << count) - 1) : new(ulong.MaxValue, count == 64 ? 0 : (1ul << (count - 64)) - 1);
        public bool Has(int zone) => (uint)zone < Size && ((zone < 64 ? lo >> zone : hi >> (zone - 64)) & 1) != 0;
        public bool Any => (lo | hi) != 0; public bool Overlaps(RoomMask o) => ((lo & o.lo) | (hi & o.hi)) != 0;
        public int Count { get { int n = 0; for (ulong v = lo; v != 0; v &= v - 1) n++; for (ulong v = hi; v != 0; v &= v - 1) n++; return n; } }
        public static RoomMask operator |(RoomMask a, RoomMask b) => new(a.lo | b.lo, a.hi | b.hi); public static RoomMask operator &(RoomMask a, RoomMask b) => new(a.lo & b.lo, a.hi & b.hi);
        public static RoomMask operator ^(RoomMask a, RoomMask b) => new(a.lo ^ b.lo, a.hi ^ b.hi); public static RoomMask operator ~(RoomMask a) => new(~a.lo, ~a.hi);
        public static bool operator ==(RoomMask a, RoomMask b) => a.lo == b.lo && a.hi == b.hi; public static bool operator !=(RoomMask a, RoomMask b) => !(a == b);
        public bool Equals(RoomMask o) => this == o; public override bool Equals(object o) => o is RoomMask m && this == m; public override int GetHashCode() => (lo ^ (hi * 31)).GetHashCode(); public override string ToString() => hi.ToString("x16") + lo.ToString("x16");
    }
}
