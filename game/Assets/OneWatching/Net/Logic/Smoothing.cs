using System;
using UnityEngine;
namespace OneWatching.Coop
{
    /// <summary>Keeps two machines on one clock. The sample with the shortest round trip wins; corrections are blended in, so time never jumps back.</summary>
    public sealed class ClockSync
    {
        const int N = 16; readonly double[] offs = new double[N]; readonly double[] rtts = new double[N]; int n, next; double shown; bool has; double last;
        public bool Ready => has; public float Rtt { get; private set; }
        public void Reset() { n = next = 0; has = false; shown = 0; Rtt = 0; last = double.MinValue; }
        public ClockSync() => Reset();
        /// <param name="sentLocal">our clock when we asked</param> <param name="remote">their clock when they answered</param> <param name="nowLocal">our clock when the answer came</param>
        public void Add(double sentLocal, double remote, double nowLocal)
        {
            double rtt = nowLocal - sentLocal; if (rtt < 0 || rtt > 5) return;
            offs[next] = remote - (sentLocal + rtt / 2); rtts[next] = rtt; next = (next + 1) % N; if (n < N) n++;
            Rtt = Rtt <= 0 ? (float)rtt : Mathf.Lerp(Rtt, (float)rtt, 0.2f);
            if (!has) { shown = Best(); has = true; }
        }
        double Best() { int b = 0; for (int i = 1; i < n; i++) if (rtts[i] < rtts[b]) b = i; return offs[b]; }
        /// <summary>Call once per frame with real seconds. Slews at most 20 ms per second; larger errors than half a second are taken at once.</summary>
        public void Tick(float dt) { if (!has) return; double e = Best() - shown; if (Math.Abs(e) > 0.5) { shown = Best(); return; } double step = 0.02 * dt; shown += Math.Max(-step, Math.Min(step, e)); }
        public double Now(double local) { double t = local + shown; if (t < last && last - t < 0.5) return last; last = t; return t; }
    }

    public struct Pose4 { public Vector3 Pos; public float Yaw, Pitch, Speed; public bool Jumped, Stale; }

    /// <summary>Snapshot interpolation for a moving body: shows the past by a small delay that adapts to jitter, bridges short gaps, never slides through a teleport.</summary>
    public sealed class SnapshotTrack
    {
        struct S { public double T; public Vector3 P; public float Yaw, Pitch; public byte Jump; }
        const int N = 32; readonly S[] buf = new S[N]; int count; double lastArrival, lastStamp; float jitter; byte shownJump; bool any;
        public const float MaxExtrapolate = 0.12f, MinDelay = 0.066f, MaxDelay = 0.25f;
        readonly float interval; float delay; Vector3 rawPos, error; float rawYaw, rawPitch, rawSpeed, yawError, pitchError;
        public SnapshotTrack(float sendInterval) { interval = sendInterval; Reset(); }
        public float Delay => delay; public bool HasData => count > 0; public double Newest => count == 0 ? 0 : buf[count - 1].T;
        public void Reset() { count = 0; jitter = 0; any = false; delay = Mathf.Clamp(interval * 2f + 0.02f, MinDelay, MaxDelay); lastArrival = lastStamp = 0; }

        /// <param name="arrival">shared time now; only used to measure jitter</param>
        public void Add(double t, Vector3 p, float yaw, float pitch, byte jump, double arrival)
        {
            if (count > 0 && t <= buf[0].T && count == N) return;
            int i = count; while (i > 0 && buf[i - 1].T > t) i--;
            if (i > 0 && buf[i - 1].T == t) return; // a duplicate
            if (count == N) { Array.Copy(buf, 1, buf, 0, N - 1); count--; i--; }
            Array.Copy(buf, i, buf, i + 1, count - i); buf[i] = new S { T = t, P = p, Yaw = yaw, Pitch = pitch, Jump = jump }; count++;
            if (i == count - 1)
            {
                if (lastArrival > 0) { float d = Mathf.Abs((float)(arrival - lastArrival - (t - lastStamp))); if (d < 1f) jitter += (d - jitter) * (d > jitter ? 0.25f : 0.03f); }
                lastArrival = arrival; lastStamp = t;
            }
        }

        /// <summary>Position at shared time "now" minus the delay. dt in real seconds.</summary>
        public bool Sample(double now, float dt, out Pose4 o)
        {
            o = default; if (count == 0) return false;
            float want = Mathf.Clamp(interval * 2f + jitter * 2.5f, MinDelay, MaxDelay); delay = Mathf.MoveTowards(delay, want, dt * 0.05f); // slow: a changing delay looks like a changing speed
            double t = now - delay; byte jump;
            if (t <= buf[0].T) { Set(ref o, buf[0]); jump = buf[0].Jump; }
            else if (t >= buf[count - 1].T)
            {
                var b = buf[count - 1]; Set(ref o, b); jump = b.Jump; float over = (float)(t - b.T); o.Stale = over > 0.5f;
                if (count > 1 && buf[count - 2].Jump == b.Jump)
                {
                    var a = buf[count - 2]; float span = (float)(b.T - a.T);
                    if (span > 0.001f && span < 0.5f)
                    {   // keep going, slowing down to a stop, instead of freezing on a lost packet
                        var v = (b.P - a.P) / span; float e = Mathf.Min(over, MaxExtrapolate); float dist = e - e * e / (2f * MaxExtrapolate);
                        o.Pos = b.P + v * dist; o.Speed = over < MaxExtrapolate ? new Vector2(v.x, v.z).magnitude * (1f - e / MaxExtrapolate) : 0f;
                    }
                }
            }
            else
            {
                int i = count - 1; while (buf[i - 1].T > t) i--;
                var a = buf[i - 1]; var b = buf[i]; jump = a.Jump;
                if (a.Jump != b.Jump) Set(ref o, a);
                else
                {
                    float span = (float)(b.T - a.T), k = span > 0 ? (float)((t - a.T) / span) : 1f;
                    o.Pos = a.P + (b.P - a.P) * k; o.Yaw = Angles.Lerp(a.Yaw, b.Yaw, k); o.Pitch = Angles.Lerp(a.Pitch, b.Pitch, k); o.Speed = span > 0 ? new Vector2(b.P.x - a.P.x, b.P.z - a.P.z).magnitude / span : 0f;
                }
            }
            o.Jumped = !any || jump != shownJump; shownJump = jump; any = true; Soften(ref o, dt); return true;
        }
        /// <summary>After a gap the truth may be some steps away. The difference is kept and melts within a fifth of a second, so nobody sees a jerk.</summary>
        void Soften(ref Pose4 o, float dt)
        {
            var p = o.Pos; float y = o.Yaw, x = o.Pitch; if (o.Jumped) { error = Vector3.zero; yawError = pitchError = 0; }
            else
            {
                var step = p - rawPos; float len = step.magnitude, most = Mathf.Max(rawSpeed, o.Speed) * dt * 1.5f + 0.01f, turn = 400f * dt; if (len > most) error -= step * (1f - most / len);
                float dy = Angles.Delta(rawYaw, y), dx = x - rawPitch; if (Mathf.Abs(dy) > turn) yawError -= dy - Mathf.Sign(dy) * turn; if (Mathf.Abs(dx) > turn) pitchError -= dx - Mathf.Sign(dx) * turn;
                float melt = Mathf.Exp(-9f * dt); error *= melt; yawError *= melt; pitchError *= melt; if (error.sqrMagnitude > 4f) error = Vector3.zero; o.Pos += error; o.Yaw = Mathf.Repeat(o.Yaw + yawError, 360f); o.Pitch += pitchError;
            }
            rawPos = p; rawYaw = y; rawPitch = x; rawSpeed = o.Speed;
        }
        static void Set(ref Pose4 o, S s) { o.Pos = s.P; o.Yaw = s.Yaw; o.Pitch = s.Pitch; }
    }
}
