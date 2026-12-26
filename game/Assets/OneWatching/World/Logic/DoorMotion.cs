using System;
using UnityEngine;
namespace OneWatching.World
{
    public enum DoorKind { Open, Glass, Wood, Metal, Shutter, Exit, Lift, Curtain, Vent }
    /// <summary>How a door moves: it has a latch, a weight, and it does not stop dead. 0 closed .. 1 open.</summary>
    public sealed class DoorMotion
    {
        enum Phase { Rest, Latch, Move, Slam, Settle }
        public readonly DoorKind Kind; public float Pos { get; private set; } public float Target { get; private set; } public bool Moving => phase != Phase.Rest;
        /// <summary>"latch" before it gives, "stop" when it lands, with the speed it landed at.</summary>
        public event Action<string, float> Event; Phase phase; float from, t, dur, latch, amp, freq, speed;
        public DoorMotion(DoorKind kind, float pos = 0) { Kind = kind; Pos = Target = pos; }
        public static float Weight(DoorKind k) => k switch { DoorKind.Metal => 1.35f, DoorKind.Exit => 1.7f, DoorKind.Shutter => 2.2f, DoorKind.Wood => 1f, DoorKind.Curtain => .5f, DoorKind.Vent => .6f, _ => .9f };
        static float LatchTime(DoorKind k) => k switch { DoorKind.Wood => .09f, DoorKind.Metal => .12f, DoorKind.Exit => .2f, DoorKind.Shutter => .16f, _ => 0 };
        public void Snap(float pos) { Pos = Target = Mathf.Clamp01(pos); phase = Phase.Rest; }
        public void Go(float target, float seconds)
        {
            target = Mathf.Clamp01(target); if (Mathf.Abs(target - Pos) < .001f && !Moving) { Target = target; return; }
            if (seconds <= 0) { Snap(target); return; }
            from = Pos; Target = target; t = 0; dur = Mathf.Max(.08f, seconds * Mathf.Lerp(.45f, 1f, Mathf.Abs(target - Pos))); latch = Pos < .01f && target > 0 ? Mathf.Min(LatchTime(Kind), dur * .25f) : 0;
            phase = latch > 0 ? Phase.Latch : Phase.Move; if (latch > 0) Event?.Invoke("latch", 0);
        }
        public void Slam() { from = Pos; Target = 0; t = 0; dur = Mathf.Max(.06f, .16f * Mathf.Sqrt(Weight(Kind)) * Mathf.Sqrt(Mathf.Max(Pos, .05f))); phase = Phase.Slam; if (Pos <= .001f) { Land(3f); } }
        void Land(float v) { speed = v; Event?.Invoke("stop", v); Pos = Target; amp = Kind == DoorKind.Glass || Kind == DoorKind.Lift || Kind == DoorKind.Curtain ? 0 : Mathf.Clamp(v * .006f / Weight(Kind), 0, .03f); freq = 26f / Mathf.Sqrt(Weight(Kind)); t = 0; phase = amp > .002f ? Phase.Settle : Phase.Rest; }
        public void Tick(float dt)
        {
            switch (phase)
            {
                case Phase.Rest: return;
                case Phase.Latch: latch -= dt; Pos = from + .006f; if (latch <= 0) { phase = Phase.Move; from = Pos; } return;
                case Phase.Move:
                {
                    t += dt; float k = Mathf.Clamp01(t / dur), old = Pos; Pos = Mathf.LerpUnclamped(from, Target, Curve(k)); speed = dt > 0 ? Mathf.Abs(Pos - old) / dt : speed;
                    if (k >= 1) Land(Mathf.Min(speed, 1.2f)); return;
                }
                case Phase.Slam: { t += dt; float k = Mathf.Clamp01(t / dur); Pos = Mathf.Lerp(from, 0, k * k); if (k >= 1) Land(6f); return; }
                case Phase.Settle: { t += dt; float a = amp * Mathf.Exp(-t * 9f); Pos = Mathf.Clamp(Target + (Target < .5f ? 1 : -1) * a * Mathf.Abs(Mathf.Sin(t * freq)), 0, 1); if (a < .001f) { Pos = Target; phase = Phase.Rest; } return; }
            }
        }
        float Curve(float k)
        {
            if (Kind == DoorKind.Shutter) { float s = k * k * (3 - 2 * k), n = 14f; return Mathf.Clamp01(s + Mathf.Sin(s * n * Mathf.PI * 2) * .35f / n * (1 - k)); } // slat by slat
            float a = Kind == DoorKind.Glass || Kind == DoorKind.Lift ? 2f : 1.5f + .5f * Weight(Kind); float u = Mathf.Pow(k, a); return u / (u + Mathf.Pow(1 - k, a * 1.15f)); // heavy doors start late
        }
    }
}
