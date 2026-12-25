using UnityEngine;
namespace OneWatching.PlayerLogic
{
    /// <summary>Run stamina. Empty lungs force a walk until a third is back, so tapping run does not cheat it.</summary>
    public sealed class Stamina
    {
        public const float RunSeconds = 7f, RecoverSeconds = 9f, RecoverDelay = 0.9f, SecondWind = 0.35f;
        public float Value { get; private set; } = 1f; public bool Winded { get; private set; } float rest;
        /// <summary>Returns whether the player may run this frame.</summary>
        public bool Tick(bool wantsRun, float panic01, float dt)
        {
            bool run = wantsRun && !Winded && Value > 0f;
            if (run) { rest = 0f; Value -= dt / (RunSeconds * Mathf.Lerp(1.15f, 0.9f, panic01)); if (Value <= 0f) { Value = 0f; Winded = true; run = false; } }
            else { rest += dt; if (rest > RecoverDelay) Value = Mathf.Min(1f, Value + dt / RecoverSeconds); if (Winded && Value >= SecondWind) Winded = false; }
            return run;
        }
        public void Reset() { Value = 1f; Winded = false; rest = 0f; }
    }

    /// <summary>Turns distance walked into footfalls and a head path. Phase 0..1 is one stride (left foot at 0, right at 0.5).</summary>
    public sealed class Gait
    {
        public float Phase { get; private set; } public float Amount { get; private set; } public int Steps { get; private set; }
        /// <summary>Metres per step for a body of this height at this speed.</summary>
        public static float StepLength(float speed, float bodyHeight = 1.75f) => bodyHeight * Mathf.Lerp(0.30f, 0.62f, Mathf.Clamp01(speed / 5f));
        /// <summary>Returns the number of footfalls this frame (0..2 at normal rates).</summary>
        public int Tick(float distance, float speed, float topSpeed, bool grounded, float dt, float bodyHeight = 1.75f)
        {
            float target = grounded && speed > 0.15f ? Mathf.Clamp01(speed / Mathf.Max(0.1f, topSpeed)) : 0f;
            Amount = Ease.To(Amount, target, target > Amount ? 0.07f : 0.13f, dt);
            if (!grounded || speed <= 0.15f) { if (Amount < 0.02f) Phase = Phase < 0.5f ? 0.25f : 0.75f; return 0; } // stop mid stance, start with a full step
            float before = Phase * 2f, after = before + distance / StepLength(speed, bodyHeight); int n = Mathf.FloorToInt(after) - Mathf.FloorToInt(before);
            Phase = Mathf.Repeat(after * 0.5f, 1f); Steps += n; return n;
        }
        /// <summary>x sideways, y up (metres at amount 1), z roll in degrees. Lowest at each footfall: the weight lands.</summary>
        public Vector3 Head(float run01)
        {
            float two = Phase * 4f * Mathf.PI, one = Phase * 2f * Mathf.PI;
            float dip = Mathf.Lerp(0.021f, 0.044f, run01), side = Mathf.Lerp(0.016f, 0.024f, run01), roll = Mathf.Lerp(0.35f, 0.75f, run01);
            float y = -dip * (0.5f + 0.5f * Mathf.Cos(two)) - dip * 0.18f * Mathf.Cos(two * 2f);
            return new Vector3(side * Mathf.Cos(one), y, -roll * Mathf.Cos(one)) * Amount;
        }
        public void Reset() { Phase = 0.25f; Amount = 0f; }
    }

    /// <summary>Danny's breath as a body rhythm: drives sway, sound and the fog. Phase 0..1, in on the first 45%.</summary>
    public sealed class BreathCycle
    {
        public float Phase { get; private set; } public float Effort { get; private set; } public bool Inhaling => Phase < 0.45f;
        public static float Period(float effort) => Mathf.Lerp(4.4f, 1.25f, Mathf.Clamp01(effort));
        /// <summary>-1 empty .. 1 full.</summary>
        public float Volume => Inhaling ? -Mathf.Cos(Phase / 0.45f * Mathf.PI) : Mathf.Cos((Phase - 0.45f) / 0.55f * Mathf.PI);
        /// <summary>Returns 1 when a breath in starts, -1 when a breath out starts, else 0.</summary>
        public int Tick(float panic01, float exertion01, bool held, float dt)
        {
            Effort = Ease.To(Effort, Mathf.Clamp01(Mathf.Max(panic01, exertion01) + 0.25f * Mathf.Min(panic01, exertion01)), 0.8f, dt);
            if (held) return 0;
            float p = Phase + dt / Period(Effort); int e = Phase < 0.45f && p >= 0.45f ? -1 : p >= 1f ? 1 : 0; Phase = Mathf.Repeat(p, 1f); return e;
        }
        public void ExhaleNow() => Phase = 0.45f; public void InhaleNow() => Phase = 0f;
        /// <summary>Follow the player's own rhythm while [Breathe] is used.</summary>
        public void Drive(bool inhale, float t01) => Phase = inhale ? 0.45f * Mathf.Clamp01(t01) : 0.45f + 0.549f * Mathf.Clamp01(t01);
    }

    /// <summary>[Breathe]: hold to breathe in, let go to breathe out. Four good breaths are one set.</summary>
    public sealed class BreathRhythm
    {
        public const float In = 2.4f, Out = 2.0f, Window = 0.75f, AssistWindow = 1.4f; public const int SetSize = 4;
        public enum Result { None, Good, Rushed, SetDone }
        public bool Active { get; private set; } public bool Inhaling { get; private set; } public int Good { get; private set; } public float T { get; private set; } float idle;
        /// <summary>0..1 through the current half; at 1 it is time to change.</summary>
        public float Progress => Mathf.Clamp01(T / (Inhaling ? In : Out));
        /// <param name="assist">rhythm assist: wide window, and a full breath lets go by itself</param>
        public Result Tick(bool held, bool assist, float dt)
        {
            if (!Active) { if (!held) return Result.None; Active = Inhaling = true; T = 0f; Good = 0; }
            T += dt; float w = assist ? AssistWindow : Window;
            if (Inhaling)
            {
                if (assist && T >= In) return Finish(true);
                if (!held) return Finish(T >= In - w);
                if (T > In + w * 1.6f) return Finish(false); // held too long: it bursts out
                return Result.None;
            }
            if (held && T >= Out - w) { Inhaling = true; T = 0f; idle = 0f; return Result.None; }
            if (held && T > 0.35f && T < Out - w && !assist) { Good = Mathf.Max(0, Good - 1); Inhaling = true; T = 0f; return Result.Rushed; }
            if (!held && T > Out) { idle += dt; if (idle > 1.6f) Stop(); }
            return Result.None;
        }
        Result Finish(bool ok) { Inhaling = false; T = 0f; idle = 0f; if (!ok) return Result.Rushed; Good++; if (Good < SetSize) return Result.Good; Good = 0; return Result.SetDone; }
        public void Stop() { Active = Inhaling = false; T = idle = 0f; Good = 0; }
    }

    /// <summary>Flashlight charge. Never fully dead: at zero the phone's 5% glow takes over (beat sheet 0.7).</summary>
    public sealed class Battery
    {
        public const float FullSeconds = 15f * 60f, ReserveRange = 3f, ReserveGlow = 0.12f, OfferBelow = 0.25f;
        float level = 1f; public float Level { get => level; set => level = Mathf.Clamp01(value); } public bool Reserve => level <= 0f;
        public void Tick(bool on, float drain, float dt) { if (on && level > 0f) level = Mathf.Max(0f, level - dt * drain / FullSeconds); }
        /// <summary>Brightness 0..1. The last fifth sags; the very last bit stutters unless flicker is reduced.</summary>
        public float Glow(float time, bool reduceFlicker)
        {
            if (Reserve) return ReserveGlow;
            float g = level > 0.2f ? 1f : Mathf.Lerp(0.42f, 1f, level / 0.2f); if (reduceFlicker || level > 0.08f) return g;
            float n = Mathf.Sin(time * 23f) * Mathf.Sin(time * 7.3f + 1f) * Mathf.Sin(time * 2.1f); return g * (n > 0.32f ? 0.35f : 1f);
        }
        /// <summary>0..1 how well the beam shows a point; 0.12 and up counts as lit.</summary>
        public static float BeamAt(float distance, float angle, float halfAngle, float range, bool reserve)
        {
            if (reserve) return distance <= ReserveRange && angle <= 40f ? Mathf.Lerp(0.45f, 0.2f, distance / ReserveRange) : 0f;
            if (distance > range || angle > halfAngle) return 0f;
            float edge = Mathf.InverseLerp(halfAngle, halfAngle * 0.62f, angle); return edge * Mathf.Clamp01(1.25f - distance / range);
        }
    }
}
