using UnityEngine;
namespace OneWatching.Chars
{
    /// <summary>Small managed math kit. No engine calls, so every solver that uses it can run in plain unit tests.</summary>
    public static class Qx
    {
        public static Quaternion Axis(Vector3 axis, float deg)
        {
            float m = axis.magnitude; if (m < 1e-8f) return new Quaternion(0, 0, 0, 1);
            float h = deg * Mathf.Deg2Rad * .5f, s = Mathf.Sin(h) / m; return new Quaternion(axis.x * s, axis.y * s, axis.z * s, Mathf.Cos(h));
        }
        public static Quaternion Yaw(float deg) => Axis(Vector3.up, deg);
        /// <summary>Pitch (nod forward), yaw (turn right), roll, in character axes.</summary>
        public static Quaternion Euler(float pitch, float yaw, float roll) => Axis(Vector3.up, yaw) * Axis(Vector3.right, pitch) * Axis(Vector3.forward, roll);
        public static Quaternion Inv(Quaternion q) => new(-q.x, -q.y, -q.z, q.w);
        public static Quaternion Norm(Quaternion q) { float m = Mathf.Sqrt(q.x * q.x + q.y * q.y + q.z * q.z + q.w * q.w); return m < 1e-8f ? new Quaternion(0, 0, 0, 1) : new Quaternion(q.x / m, q.y / m, q.z / m, q.w / m); }
        public static Quaternion FromTo(Vector3 a, Vector3 b)
        {
            a = a.normalized; b = b.normalized; float d = Vector3.Dot(a, b);
            if (d < -.99999f) { var ax = Vector3.Cross(Mathf.Abs(a.x) < .9f ? Vector3.right : Vector3.up, a); return Axis(ax, 180f); }
            var c = Vector3.Cross(a, b); return Norm(new Quaternion(c.x, c.y, c.z, 1f + d));
        }
        public static Quaternion Look(Vector3 fwd, Vector3 up)
        {
            var z = fwd.normalized; if (z.sqrMagnitude < .5f) return new Quaternion(0, 0, 0, 1);
            var x = Vector3.Cross(up, z); if (x.sqrMagnitude < 1e-8f) x = Vector3.Cross(Vector3.forward, z); if (x.sqrMagnitude < 1e-8f) x = Vector3.right; x = x.normalized; var y = Vector3.Cross(z, x);
            float t = x.x + y.y + z.z; Quaternion q;
            if (t > 0) { float s = Mathf.Sqrt(t + 1f) * 2f; q = new((y.z - z.y) / s, (z.x - x.z) / s, (x.y - y.x) / s, .25f * s); }
            else if (x.x > y.y && x.x > z.z) { float s = Mathf.Sqrt(1f + x.x - y.y - z.z) * 2f; q = new(.25f * s, (y.x + x.y) / s, (z.x + x.z) / s, (y.z - z.y) / s); }
            else if (y.y > z.z) { float s = Mathf.Sqrt(1f + y.y - x.x - z.z) * 2f; q = new((y.x + x.y) / s, .25f * s, (z.y + y.z) / s, (z.x - x.z) / s); }
            else { float s = Mathf.Sqrt(1f + z.z - x.x - y.y) * 2f; q = new((z.x + x.z) / s, (z.y + y.z) / s, .25f * s, (x.y - y.x) / s); }
            return Norm(q);
        }
        public static Quaternion Nlerp(Quaternion a, Quaternion b, float t)
        {
            if (a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w < 0) b = new Quaternion(-b.x, -b.y, -b.z, -b.w);
            return Norm(new Quaternion(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t, a.z + (b.z - a.z) * t, a.w + (b.w - a.w) * t));
        }
        /// <summary>Turns one direction into another along the arc.</summary>
        public static Vector3 Arc(Vector3 a, Vector3 b, float t) { float m = a.magnitude + (b.magnitude - a.magnitude) * t; if (a.sqrMagnitude < 1e-8f || b.sqrMagnitude < 1e-8f) return Vector3.Lerp(a, b, t); return (Nlerp(new Quaternion(0, 0, 0, 1), FromTo(a, b), t) * a.normalized) * m; }
        /// <summary>Frame-rate independent smoothing factor.</summary>
        public static float K(float lambda, float dt) => 1f - Mathf.Exp(-lambda * dt);
        public static float YawOf(Vector3 d) => Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
        public static float Delta(float a, float b) { float d = Mathf.Repeat(b - a, 360f); return d > 180f ? d - 360f : d; }
        public static float Turn(float a, float b, float maxStep) { float d = Delta(a, b); return a + Mathf.Clamp(d, -maxStep, maxStep); }
        public static Vector3 Flat(Vector3 v) { v.y = 0; return v; }
        public static float FlatDist(Vector3 a, Vector3 b) { a.y = b.y = 0; return Vector3.Distance(a, b); }
        public static float Smooth(float t) { t = Mathf.Clamp01(t); return t * t * (3f - 2f * t); }
    }

    /// <summary>Small deterministic generator; the seed comes from the run so co-op and the bot repeat.</summary>
    public struct Rng
    {
        uint s; public Rng(int seed) { s = (uint)seed * 2654435761u ^ 0x9E3779B9u; if (s == 0) s = 1; }
        public uint Next() { if (s == 0) s = 0x9E3779B9u; s ^= s << 13; s ^= s >> 17; s ^= s << 5; return s; }
        public float Value => (Next() >> 8) / 16777216f;
        public float Range(float a, float b) => a + (b - a) * Value;
        public int Int(int n) => n <= 1 ? 0 : (int)(Next() % (uint)n);
    }
}
