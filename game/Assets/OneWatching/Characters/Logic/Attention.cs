using System;
using UnityEngine;
namespace OneWatching.Chars
{
    [Flags] public enum AttentionEvent { None = 0, FocusGained = 1, FocusLost = 2, StepBack = 4, PerformDue = 8 }

    /// <summary>The Peeky gaze rule: a stare feeds him, a glance does not, and being ignored makes him step back, then perform.</summary>
    public sealed class Attention
    {
        /// <summary>A stare survives gaps this short (blinks, a passing pillar edge).</summary>
        public const float Bridge = .12f;
        public float RisePerSecond = .42f, FallPerSecond = .11f;
        public float Value { get; private set; } public bool Feeding { get; private set; }
        /// <summary>Seconds since he was last fed.</summary>
        public float IgnoredFor { get; private set; } public float LookedSeconds { get; private set; } public float Stare { get; private set; } public float LongestStare { get; private set; }
        float gap, hold; int backs; bool performRaised;

        public void Reset(float value = 0) { Value = value; Feeding = false; IgnoredFor = 0; LookedSeconds = Stare = LongestStare = gap = hold = 0; backs = 0; performRaised = false; }
        /// <summary>Sets the level from outside. A raise counts as somebody looking (chat in Streamer Mode, a screen in chapter 4).</summary>
        public void Set(float v) { v = Mathf.Clamp01(v); if (v > Value + .0001f) { hold = .5f; Fed(); } Value = v; }
        void Fed() { IgnoredFor = 0; backs = 0; performRaised = false; }

        /// <summary>He is busy: a look gives him nothing, and nobody is ignoring him either.</summary>
        public AttentionEvent Rest(float dt, bool centred) { bool was = Feeding; Feeding = false; Stare = hold = 0; if (centred) LookedSeconds += dt; Value = Mathf.Max(0, Value - FallPerSecond * dt); return was ? AttentionEvent.FocusLost : AttentionEvent.None; }

        public AttentionEvent Tick(float dt, bool centred, float dwell)
        {
            var ev = AttentionEvent.None; if (dt <= 0) return ev;
            if (centred) { Stare += dt + (gap <= Bridge ? gap : 0); LookedSeconds += dt; gap = 0; if (Stare > LongestStare) LongestStare = Stare; }
            else { gap += dt; if (gap > Bridge) Stare = 0; }
            hold = Mathf.Max(0, hold - dt);
            bool feed = Stare >= dwell || hold > 0;
            if (feed != Feeding) { Feeding = feed; ev |= feed ? AttentionEvent.FocusGained : AttentionEvent.FocusLost; }
            if (feed) { Fed(); Value = Mathf.Min(1, Value + RisePerSecond * dt); return ev; }
            Value = Mathf.Max(0, Value - FallPerSecond * dt); IgnoredFor += dt;
            int due = (int)(IgnoredFor / Gaze.StepBackEvery);
            if (due > backs) { backs = due; ev |= AttentionEvent.StepBack; }
            if (!performRaised && IgnoredFor >= Gaze.IgnoredSecondsUntilPerform) { performRaised = true; ev |= AttentionEvent.PerformDue; }
            return ev;
        }
    }
}
