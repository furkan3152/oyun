using System;
using UnityEngine;
namespace OneWatching.Chars
{
    public enum GaitKind { Stand, Walk, Gallop }
    /// <summary>Timing and shape of a gait. Phases are fractions of the cycle: left foot, right foot, left hand, right hand.</summary>
    public sealed class GaitStyle
    {
        public float[] Phase; public float Duty, MinCycle, MaxCycle, StrideAtTop, TopSpeed, FootLift, HandLift; public int Limbs = 4;
        /// <summary>Peeky walking: feet alternate, each knuckle is dragged a little after the opposite foot, never exactly in time.</summary>
        public static readonly GaitStyle Knuckle = new() { Phase = new[] { 0f, .5f, .58f, .07f }, Duty = .60f, MinCycle = .40f, MaxCycle = 1.5f, StrideAtTop = 1.05f, TopSpeed = 2.4f, FootLift = .13f, HandLift = .045f };
        /// <summary>All four limbs: hands land one after the other, feet swing through together. Lopsided, like something that taught itself.</summary>
        public static readonly GaitStyle Gallop = new() { Phase = new[] { .50f, .61f, 0f, .16f }, Duty = .34f, MinCycle = .36f, MaxCycle = .72f, StrideAtTop = 2.2f, TopSpeed = 5.6f, FootLift = .26f, HandLift = .32f };
        public static readonly GaitStyle Human = new() { Phase = new[] { 0f, .5f }, Duty = .58f, MinCycle = .52f, MaxCycle = 1.25f, StrideAtTop = 1.45f, TopSpeed = 2.6f, FootLift = .09f, HandLift = 0, Limbs = 2 };
        public float Cycle(float speed) { float stride = Mathf.Lerp(StrideAtTop * .55f, StrideAtTop, Mathf.Clamp01(speed / TopSpeed)); return Mathf.Clamp(stride / Mathf.Max(speed, .05f), MinCycle, MaxCycle); }
    }

    /// <summary>Plants feet and hands in the world. A planted limb never slides; a moving one always lands where the body is going to be.</summary>
    public sealed class Gait
    {
        public struct Limb { public Vector3 Home, Pos, From, To; public bool Swing; public float T; public bool Landed; public float Load; }
        public readonly Limb[] Limbs; public float Clock { get; private set; } public GaitStyle Style = GaitStyle.Knuckle; public float SwingT(int i) => Limbs[i].T;
        public Gait(Vector3[] homes) { Limbs = new Limb[homes.Length]; for (int i = 0; i < homes.Length; i++) Limbs[i].Home = homes[i]; }
        public void Snap(Vector3 pos, float yaw, Func<Vector3, Vector3> ground)
        {
            var q = Qx.Yaw(yaw); for (int i = 0; i < Limbs.Length; i++) { ref var l = ref Limbs[i]; l.Pos = l.From = l.To = Ground(pos + q * l.Home, ground); l.Swing = false; l.T = 1; l.Landed = false; l.Load = 1; }
        }
        static Vector3 Ground(Vector3 p, Func<Vector3, Vector3> g) => g == null ? p : g(p);

        public void Tick(float dt, Vector3 pos, float yaw, Vector3 vel, Func<Vector3, Vector3> ground)
        {
            if (dt <= 0) return; var q = Qx.Yaw(yaw); float speed = Qx.Flat(vel).magnitude; bool moving = speed > .12f; float cycle = Style.Cycle(speed), stance = cycle * Style.Duty, swing = Mathf.Max(.12f, cycle - stance);
            int n = Mathf.Min(Limbs.Length, Style.Limbs); if (moving) Clock = Mathf.Repeat(Clock + dt / cycle, 1f);
            int inAir = 0; for (int i = 0; i < n; i++) if (Limbs[i].Swing) inAir++;
            for (int i = 0; i < n; i++)
            {
                ref var l = ref Limbs[i]; l.Landed = false; var home = pos + q * l.Home;
                if (!l.Swing)
                {
                    float ph = Mathf.Repeat(Clock + Style.Phase[i], 1f), err = Qx.FlatDist(l.Pos, home);
                    bool go = moving ? ph >= Style.Duty && err > .04f : err > .22f && inAir == 0;
                    if (moving && err > Style.StrideAtTop * .95f) go = true;                    // teleported, pushed or turned hard
                    if (go) { l.Swing = true; l.T = 0; l.From = l.Pos; inAir++; }
                }
                if (l.Swing)
                {
                    float remain = (1 - l.T) * swing; l.To = Ground(home + vel * (remain + (moving ? stance * .5f : 0)), ground); l.T += dt / swing;
                    if (l.T >= 1) { l.T = 1; l.Swing = false; l.Pos = l.To; l.Landed = true; }
                    else
                    {
                        float e = Qx.Smooth(l.T), lift = (i < 2 ? Style.FootLift : Style.HandLift) * (moving ? 1 : .5f); l.Pos = Vector3.Lerp(l.From, l.To, e);
                        // Peel off fast, hang, then come down hard: the arc peaks early.
                        l.Pos.y += lift * Mathf.Sin(Mathf.PI * Mathf.Pow(l.T, .72f)) + Mathf.Max(0, l.To.y - l.From.y) * .25f * Mathf.Sin(Mathf.PI * l.T);
                    }
                }
                l.Load = Mathf.MoveTowards(l.Load, l.Swing ? 0 : 1, dt * 7f);
            }
        }
        /// <summary>Where the weight is: -1 left foot, +1 right foot.</summary>
        public float WeightShift => Limbs.Length < 2 ? 0 : Limbs[1].Load - Limbs[0].Load;
    }

    public static class TwoBone
    {
        /// <summary>Classic two-segment reach. Returns the joint and the end actually reached; never overstretches.</summary>
        public static void Solve(Vector3 root, Vector3 target, Vector3 pole, float a, float b, out Vector3 joint, out Vector3 end)
        {
            var d = target - root; float len = d.magnitude, max = (a + b) * .9995f, min = Mathf.Abs(a - b) * 1.0005f + 1e-4f; var dir = len < 1e-5f ? Vector3.down : d / len; len = Mathf.Clamp(len, min, max); end = root + dir * len;
            float x = (a * a - b * b + len * len) / (2 * len), h = Mathf.Sqrt(Mathf.Max(0, a * a - x * x)); var bend = pole - root; bend -= dir * Vector3.Dot(bend, dir);
            if (bend.sqrMagnitude < 1e-8f) { bend = Vector3.Cross(dir, Vector3.right); if (bend.sqrMagnitude < 1e-8f) bend = Vector3.Cross(dir, Vector3.forward); }
            joint = root + dir * x + bend.normalized * h;
        }
    }

    /// <summary>Reach with any number of segments (Peeky has one joint too many in each arm). Starts bowed towards the pole every time, so it never flips.</summary>
    public static class Chain
    {
        public static void Solve(Vector3[] p, float[] len, Vector3 target, Vector3 pole, int iterations = 6)
        {
            int n = len.Length; float total = 0; for (int i = 0; i < n; i++) total += len[i]; var root = p[0]; var d = target - root; float dist = d.magnitude; var dir = dist < 1e-5f ? Vector3.down : d / dist;
            if (dist >= total * .9995f) { for (int i = 0; i < n; i++) p[i + 1] = p[i] + dir * len[i]; return; }
            var bend = pole - root; bend -= dir * Vector3.Dot(bend, dir); bend = bend.sqrMagnitude < 1e-8f ? Vector3.Cross(dir, Vector3.right) : bend.normalized; float sag = Mathf.Sqrt(Mathf.Max(0, total * total - dist * dist)) * .5f, run = 0;
            for (int i = 0; i < n; i++) { run += len[i]; float t = run / total; p[i + 1] = root + dir * (dist * t) + bend * (Mathf.Sin(Mathf.PI * t) * sag); }
            for (int k = 0; k < iterations; k++)
            {
                p[n] = target; for (int i = n - 1; i > 0; i--) p[i] = p[i + 1] + (p[i] - p[i + 1]).normalized * len[i];
                p[0] = root; for (int i = 0; i < n; i++) p[i + 1] = p[i] + (p[i + 1] - p[i]).normalized * len[i];
            }
        }
    }

    /// <summary>Damped spring for heavy cloth, belly and head lag. Substeps so an 8x bot run stays stable.</summary>
    public struct Spring3
    {
        public Vector3 X, V; public float Frequency, Damping;
        public Spring3(float hz, float damping) { X = V = Vector3.zero; Frequency = hz; Damping = damping; }
        public Vector3 Tick(Vector3 target, float dt)
        {
            float w = Frequency * 2f * Mathf.PI; dt = Mathf.Min(dt, .4f); int n = Mathf.Max(1, Mathf.CeilToInt(dt * w / .35f)); float h = dt / n;
            for (int i = 0; i < n; i++) { V += ((target - X) * (w * w) - V * (2f * Damping * w)) * h; X += V * h; }
            return X;
        }
        public void Snap(Vector3 x) { X = x; V = Vector3.zero; }
    }
}
