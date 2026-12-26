// Small measuring devices used by scenes. No Unity objects inside.
using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    /// <summary>Counts how long something stays true. Losing it drains the count instead of clearing it, so a tiny slip is forgiven.</summary>
    public sealed class HoldMeter
    {
        public readonly float Needed, Drain; public float Value { get; private set; } public float K => Needed <= 0 ? 1f : Mathf.Clamp01(Value / Needed); public bool Full => Value >= Needed;
        public HoldMeter(float needed, float drain = 2f) { Needed = needed; Drain = drain; }
        public bool Tick(bool on, float dt) { Value = on ? Value + dt : Mathf.Max(0f, Value - dt * Drain); return Full; } public void Clear() => Value = 0f;
    }

    /// <summary>The skip key. A part that can be left out is jumped after a firm hold; a part that has to be seen runs forward like a tape for as long as the key is down: first slow enough to hear, then fast.</summary>
    public sealed class SkipHold
    {
        public const float Grip = 0.35f, Jump = 0.7f, CueFor = 1.2f, Cue = 3f, Fast = 8f, PushFor = 0.5f; float held, run, push;
        /// <summary>True on the frame a hold has jumped over the part.</summary>
        public bool Jumped { get; private set; }
        /// <summary>Somebody else asks (the speedrun mode, several times a second).</summary>
        public void Push() => push = PushFor;
        /// <param name="tape">the running part cannot be left out, only run forward</param>
        /// <returns>speed of time</returns>
        public float Tick(bool pressed, bool tape, float dt)
        {
            Jumped = false; push = Mathf.Max(0f, push - dt); held = pressed ? held + dt : 0f;
            if (tape) { if (held < Grip && push <= 0f) { run = 0f; return 1f; } run += dt; return run < CueFor ? Cue : Fast; }
            run = 0f; if (held >= Jump) { held = 0f; Jumped = true; } return 1f;
        }
        public void Reset() { held = run = push = 0f; Jumped = false; }
    }

    /// <summary>Notices that the player moved: the body by centimetres, the view by degrees per second. Sensor jitter below the dead zone is ignored.</summary>
    public sealed class StillMeter
    {
        readonly float degPerSec, metres; Vector3 pos, dir; bool started; float heat; public float StillSeconds { get; private set; } public int Flinches { get; private set; }
        public StillMeter(float degPerSec = 14f, float metres = 0.05f) { this.degPerSec = degPerSec; this.metres = metres; }
        public static StillMeter For(Difficulty d) => new(d == Difficulty.Viewer ? 26f : 14f, d == Difficulty.Viewer ? 0.09f : 0.05f);
        /// <returns>true on the frame a flinch is noticed</returns>
        public bool Tick(Vector3 p, Vector3 look, float dt)
        {
            if (!started) { started = true; pos = p; dir = look; return false; }
            if (dt <= 0f) return false;
            float speed = Vector3.Angle(dir, look) / dt; dir = look; bool stepped = (p - pos).sqrMagnitude > metres * metres; if (stepped) pos = p;
            heat = speed > degPerSec ? heat + dt : Mathf.Max(0f, heat - dt * 2f); // about four frames of real movement
            if (stepped || heat > 0.06f) { heat = 0f; bool was = StillSeconds > 0.35f; StillSeconds = 0f; if (was) Flinches++; return was; }
            StillSeconds += dt; return false;
        }
    }

    /// <summary>The daytime mascot (c1.02). Looked at he waddles closer, ignored he sulks away. The whole rule of the game, in a costume.</summary>
    public sealed class MascotBrain
    {
        public const float Dwell = 0.6f, StepIn = 0.55f, StepBack = 0.4f, StepEvery = 0.7f, SulkEvery = 2f;
        public float Distance { get; private set; } public readonly float Near, Far; float look, away, step; public bool Sulking { get; private set; }
        public MascotBrain(float distance, float near, float far) { Distance = distance; Near = near; Far = far; }
        public bool Arrived => Distance <= Near + 0.01f;
        /// <returns>metres moved this frame, positive towards Danny</returns>
        public float Tick(bool centred, float dt)
        {
            if (centred) { away = 0f; look += dt; Sulking = false; } else { look = 0f; away += dt; }
            float before = Distance;
            if (look >= Dwell) { if ((step -= dt) <= 0f) { step = StepEvery; Distance = Mathf.Max(Near, Distance - StepIn); } }
            else if (away >= SulkEvery) { away -= SulkEvery; Distance = Mathf.Min(Far, Distance + StepBack); Sulking = true; }
            return before - Distance;
        }
    }

    /// <summary>The kind guard (c1.08). He only finds what he can see or hear.</summary>
    public static class GuardSense
    {
        public const float Sight = 11f, HalfAngle = 42f, HearBreath = 2.6f;
        public static bool Notices(Vector3 guard, Vector3 facing, Vector3 player, bool hidden, bool holdingBreath, bool crouching, bool lineOfSight, float noise)
        {
            var to = player - guard; to.y = 0; facing.y = 0; float d = to.magnitude;
            if (hidden) return d < HearBreath && !holdingBreath && noise > 0.5f; // inside the booth only real noise gives you away
            if (d < 1.4f) return true;
            return lineOfSight && d < (crouching ? Sight * 0.6f : Sight) && Vector3.Angle(facing, to) < HalfAngle;
        }
    }

    /// <summary>Counts laps through gates in order. Driving the wrong way or cutting a corner does not count.</summary>
    public sealed class LapTracker
    {
        readonly Vector3[] gates; readonly float radius; public int Next { get; private set; } public int Laps { get; private set; } public float LapTime { get; private set; } public float Best { get; private set; } = float.MaxValue; public Vector3 NextGate => gates[Next];
        public LapTracker(IReadOnlyList<Vector3> gates, float radius) { this.gates = new Vector3[gates.Count]; for (int i = 0; i < gates.Count; i++) this.gates[i] = gates[i]; this.radius = radius; Next = 1 % gates.Count; }
        /// <returns>true on the frame a lap ends</returns>
        public bool Tick(Vector3 p, float dt)
        {
            LapTime += dt; var g = gates[Next]; g.y = p.y; if ((p - g).sqrMagnitude > radius * radius) return false;
            bool lap = Next == 0; Next = (Next + 1) % gates.Length; if (!lap) return false;
            Laps++; Best = Mathf.Min(Best, LapTime); LapTime = 0f; return true;
        }
    }

    /// <summary>A mall scooter: slow to start, wide to turn, leans into corners.</summary>
    public struct ScooterBody
    {
        /** faster than he can run (4.6), or nobody would ride it; still turns inside one corridor */ public const float Top = 6.2f, Accel = 3.6f, Coast = 1.6f, Brake = 7f, TurnRate = 115f; public Vector3 Pos; public float Yaw, Speed, Lean;
        public Vector3 Forward => new(Mathf.Sin(Yaw * Mathf.Deg2Rad), 0, Mathf.Cos(Yaw * Mathf.Deg2Rad));
        public Vector3 Step(Vector2 input, float dt)
        {
            float gas = input.y; Speed = gas > 0.05f ? Mathf.MoveTowards(Speed, Top * gas, Accel * dt) : gas < -0.05f ? Mathf.MoveTowards(Speed, Speed > 0.1f ? 0f : -1.4f, Brake * dt) : Mathf.MoveTowards(Speed, 0f, Coast * dt);
            float grip = Mathf.Clamp01(Mathf.Abs(Speed) / 1.2f) * Mathf.Lerp(1f, 0.7f, Mathf.Abs(Speed) / Top); Yaw += input.x * TurnRate * grip * Mathf.Sign(Speed == 0 ? 1 : Speed) * dt;
            Lean = Mathf.Lerp(Lean, -input.x * 11f * Mathf.Clamp01(Mathf.Abs(Speed) / Top), 1f - Mathf.Exp(-6f * dt)); return Forward * (Speed * dt);
        }
    }

    /// <summary>Sliding across the glass in socks.</summary>
    public struct SockSlide
    {
        public Vector3 Velocity; public bool Moving => Velocity.sqrMagnitude > 0.04f;
        public static SockSlide Start(Vector3 direction, float speed) { direction.y = 0; return new SockSlide { Velocity = direction.normalized * Mathf.Clamp(speed * 1.25f, 3f, 6.5f) }; }
        public Vector3 Step(float dt) { var d = Velocity * dt; Velocity = Vector3.MoveTowards(Velocity, Vector3.zero, 1.9f * dt); return d; }
    }
}
