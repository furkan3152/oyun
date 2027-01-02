using UnityEngine;
namespace OneWatching.PlayerLogic
{
    /// <summary>Exact damped spring: the same result at 20 or 240 frames per second, and at any time scale.</summary>
    public struct Spring
    {
        public float X, V;
        public Spring(float x) { X = x; V = 0f; }
        /// <param name="hz">oscillations per second</param><param name="damping">1 = no overshoot, 0.5 = two visible swings</param>
        public float Step(float target, float hz, float damping, float dt)
        {
            if (dt <= 0f) return X;
            float w = hz * 2f * Mathf.PI, x = X - target;
            if (damping >= 0.999f)
            {
                float e = Mathf.Exp(-w * dt), c = V + w * x; X = target + (x + c * dt) * e; V = (V - w * c * dt) * e; return X;
            }
            float z = damping * w, wd = w * Mathf.Sqrt(1f - damping * damping), ex = Mathf.Exp(-z * dt), cos = Mathf.Cos(wd * dt), sin = Mathf.Sin(wd * dt), b = (V + z * x) / wd;
            float nx = ex * (x * cos + b * sin); V = -z * nx + ex * wd * (b * cos - x * sin); X = target + nx; return X;
        }
        public void Kick(float v) => V += v;
        public void Set(float x) { X = x; V = 0f; }
    }

    public struct Spring3
    {
        public Spring A, B, C;
        public Vector3 Value => new(A.X, B.X, C.X); public Vector3 Velocity => new(A.V, B.V, C.V);
        public Vector3 Step(Vector3 t, float hz, float damping, float dt) => new(A.Step(t.x, hz, damping, dt), B.Step(t.y, hz, damping, dt), C.Step(t.z, hz, damping, dt));
        public void Set(Vector3 v) { A.Set(v.x); B.Set(v.y); C.Set(v.z); }
        public void Shift(Vector3 d) { A.X += d.x; B.X += d.y; C.X += d.z; }
        public void Kick(Vector3 v) { A.V += v.x; B.V += v.y; C.V += v.z; }
    }

    public static class Ease
    {
        /// <summary>How much of the gap to close this frame when half of it should close every halfLife seconds.</summary>
        public static float K(float halfLife, float dt) => halfLife <= 0f ? 1f : 1f - Mathf.Exp(-0.6931472f * dt / halfLife);
        public static float To(float a, float b, float halfLife, float dt) => a + (b - a) * K(halfLife, dt);
        public static Vector3 To(Vector3 a, Vector3 b, float halfLife, float dt) => a + (b - a) * K(halfLife, dt);
        public static float Angle(float a, float b, float halfLife, float dt) => a + Mathf.DeltaAngle(a, b) * K(halfLife, dt);
        public static float S(float t) { t = Mathf.Clamp01(t); return t * t * (3f - 2f * t); }
        /// <summary>Slow organic drift in -1..1 from incommensurate sines; no allocation, no texture lookups.</summary>
        public static float Drift(float t, float seed) => 0.5f * Mathf.Sin(t * 1.00f + seed * 7.13f) + 0.3f * Mathf.Sin(t * 1.93f + seed * 3.71f) + 0.2f * Mathf.Sin(t * 3.17f + seed * 11.9f);
        /// <summary>Repeatable 0..1 from an integer.</summary>
        public static float Hash(int n) { unchecked { uint x = (uint)n * 747796405u + 2891336453u; x = ((x >> (int)((x >> 28) + 4u)) ^ x) * 277803737u; x = (x >> 22) ^ x; return (x & 0xFFFFFF) / 16777216f; } }
        /// <summary>Quaternion.Euler(x, y, z) in plain C#, so that the logic runs without the engine.</summary>
        public static Quaternion Rot(float x, float y, float z)
        {
            const float h = Mathf.Deg2Rad * 0.5f; float sx = Mathf.Sin(x * h), cx = Mathf.Cos(x * h), sy = Mathf.Sin(y * h), cy = Mathf.Cos(y * h), sz = Mathf.Sin(z * h), cz = Mathf.Cos(z * h);
            return new Quaternion(cy * sx * cz + sy * cx * sz, sy * cx * cz - cy * sx * sz, cy * cx * sz - sy * sx * cz, cy * cx * cz + sy * sx * sz);
        }
        public static Vector2 YawPitch(Vector3 dir) => new(Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg, -Mathf.Atan2(dir.y, Mathf.Sqrt(dir.x * dir.x + dir.z * dir.z)) * Mathf.Rad2Deg);
    }

    /// <summary>The few quaternion helpers the body needs, without engine calls.</summary>
    public static class Q
    {
        public static Quaternion Axis(Vector3 axis, float deg) { float m = axis.magnitude; if (m < 1e-6f) return new Quaternion(0f, 0f, 0f, 1f); float h = deg * Mathf.Deg2Rad * 0.5f, k = Mathf.Sin(h) / m; return new Quaternion(axis.x * k, axis.y * k, axis.z * k, Mathf.Cos(h)); }
        public static Quaternion Inv(Quaternion q) => new(-q.x, -q.y, -q.z, q.w);
        public static Quaternion Norm(Quaternion q) { float m = Mathf.Sqrt(q.x * q.x + q.y * q.y + q.z * q.z + q.w * q.w); return m < 1e-9f ? new Quaternion(0f, 0f, 0f, 1f) : new Quaternion(q.x / m, q.y / m, q.z / m, q.w / m); }
        /// <summary>Shortest turn from one direction to another.</summary>
        public static Quaternion FromTo(Vector3 a, Vector3 b)
        {
            a = a.normalized; b = b.normalized; float d = Vector3.Dot(a, b); if (d < -0.9999f) return Axis(Vector3.Cross(a, Mathf.Abs(a.y) < 0.9f ? Vector3.up : Vector3.right), 180f);
            Vector3 c = Vector3.Cross(a, b); return Norm(new Quaternion(c.x, c.y, c.z, 1f + d));
        }
        /// <summary>Forward exactly, up as near as possible.</summary>
        public static Quaternion Look(Vector3 forward, Vector3 up)
        {
            Vector3 f = forward.normalized, r = Vector3.Cross(up, f); if (r.sqrMagnitude < 1e-8f) r = Vector3.Cross(Mathf.Abs(f.y) < 0.9f ? Vector3.up : Vector3.forward, f); r = r.normalized; Vector3 u = Vector3.Cross(f, r); float t = r.x + u.y + f.z;
            if (t > 0f) { float s = Mathf.Sqrt(t + 1f) * 2f; return new Quaternion((u.z - f.y) / s, (f.x - r.z) / s, (r.y - u.x) / s, 0.25f * s); }
            if (r.x > u.y && r.x > f.z) { float s = Mathf.Sqrt(1f + r.x - u.y - f.z) * 2f; return new Quaternion(0.25f * s, (u.x + r.y) / s, (f.x + r.z) / s, (u.z - f.y) / s); }
            if (u.y > f.z) { float s = Mathf.Sqrt(1f + u.y - r.x - f.z) * 2f; return new Quaternion((u.x + r.y) / s, 0.25f * s, (f.y + u.z) / s, (f.x - r.z) / s); }
            { float s = Mathf.Sqrt(1f + f.z - r.x - u.y) * 2f; return new Quaternion((f.x + r.z) / s, (f.y + u.z) / s, 0.25f * s, (r.y - u.x) / s); }
        }
        /// <summary>The part of a turn that spins about an axis, in degrees.</summary>
        public static float Twist(Quaternion q, Vector3 axis) { axis = axis.normalized; float d = q.x * axis.x + q.y * axis.y + q.z * axis.z; return Mathf.DeltaAngle(0f, 2f * Mathf.Atan2(d, q.w) * Mathf.Rad2Deg); }
    }

    /// <summary>View angles, independent of FOV and aspect ratio (beat sheet 0.2).</summary>
    public static class GazeMath
    {
        public static float Angle(Vector3 eye, Vector3 forward, Vector3 point)
        {
            Vector3 d = point - eye; float m = d.magnitude; if (m < 0.0001f) return 0f;
            // atan2 instead of acos: accurate near the centre, where the Peeky cone lives
            return Mathf.Atan2(Vector3.Cross(forward, d).magnitude, Vector3.Dot(forward, d)) * Mathf.Rad2Deg;
        }
        public static bool InCone(Vector3 eye, Vector3 forward, Vector3 point, float halfAngle) => Angle(eye, forward, point) <= halfAngle;
        /// <summary>The setting is horizontal degrees on a 16:9 screen; wider screens see more to the sides, never less in height.</summary>
        public static float VerticalFov(float horizontal169) => 2f * Mathf.Atan(Mathf.Tan(horizontal169 * 0.5f * Mathf.Deg2Rad) * 9f / 16f) * Mathf.Rad2Deg;
    }
}
