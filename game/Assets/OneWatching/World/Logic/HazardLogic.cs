using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.World
{
    /// <summary>A robot vacuum: goes straight, bumps, thinks, turns. It does not hunt; that is what makes it unfair and funny.</summary>
    public sealed class VacuumBrain
    {
        public enum Mode { Drive, Back, Turn, Stuck } public Mode State { get; private set; } = Mode.Drive;
        public const float Radius = .17f, Speed = .55f, TripRadius = .44f;
        public Vector3 Pos; public float Heading; float t, turnTo, sinceTrip = 99, wander, driven = 1; uint seed; /** it hit something and was on its way: one that is penned in turns round and round without a sound */ public bool Bumped { get; private set; }
        public VacuumBrain(Vector3 p, float heading, int seed) { Pos = p; Heading = heading; this.seed = (uint)seed * 2654435761u + 1u; }
        float Rnd() { seed = seed * 1664525u + 1013904223u; return (seed >> 8) / 16777216f; }
        public Vector3 Forward => new(Mathf.Sin(Heading * Mathf.Deg2Rad), 0, Mathf.Cos(Heading * Mathf.Deg2Rad));
        /// <param name="clear">free distance from a point in a direction, up to the given length</param>
        public void Tick(float dt, Func<Vector3, Vector3, float, float> clear)
        {
            Bumped = false; sinceTrip += dt; t += dt;
            switch (State)
            {
                case Mode.Drive:
                    wander += (Rnd() - .5f) * dt * 40; wander *= Mathf.Exp(-dt * .5f); Heading += wander * dt; float step = Speed * dt;
                    if (clear(Pos, Forward, Radius + step) < Radius + step) { Bumped = driven > .3f; driven = 0; State = Mode.Back; t = 0; } else { Pos += Forward * step; driven += step; }
                    break;
                case Mode.Back: { float b = Speed * .5f * dt; if (clear(Pos, -Forward, Radius + b) >= Radius + b) Pos -= Forward * b; if (t > .35f) { State = Mode.Turn; t = 0; turnTo = Free(clear); } break; }
                case Mode.Turn: Heading = Mathf.MoveTowards(Heading, turnTo, 110 * dt); if (Mathf.Approximately(Heading, turnTo)) { State = Mode.Drive; wander = 0; t = 0; Heading = Mathf.Repeat(Heading, 360); } break;
                case Mode.Stuck: if (t > 2.2f) { State = Mode.Turn; t = 0; turnTo = Heading + 180; } break;
            }
        }
        // Of three ways it might turn it takes the one that goes on longest: it finds the gap between two shelves, sooner or later.
        float Free(Func<Vector3, Vector3, float, float> clear)
        {
            float best = Heading + 180, far = -1; for (int i = 0; i < 3; i++) { float h = Heading + (Rnd() < .5f ? -1 : 1) * Mathf.Lerp(70, 190, Rnd()), r = h * Mathf.Deg2Rad, d = clear(Pos, new Vector3(Mathf.Sin(r), 0, Mathf.Cos(r)), 1.6f); if (d > far + .01f) { far = d; best = h; } } return best;
        }
        /// <summary>True once when somebody walks into it. Standing still, crouching or on another floor is safe.</summary>
        public bool Trips(Vector3 feet, float speed, bool crouching) { var d = feet - Pos; if (sinceTrip < 4 || crouching || speed < 1.2f || Mathf.Abs(d.y) > .5f || d.x * d.x + d.z * d.z > TripRadius * TripRadius) return false; sinceTrip = 0; State = Mode.Stuck; t = 0; return true; }
    }

    /// <summary>Wind-up toys on the floor. One is a mistake; all of them are an alarm. They wake each other at the speed of applause.</summary>
    public sealed class ToyChain
    {
        public const float StepRadius = .34f, WaveSpeed = 5f, Seconds = 6.5f, Reach = 9f;
        public struct Toy { public Vector3 Pos; public float Wake, Left; public bool Dead; public bool Running => Wake <= 0 && Left > 0; public bool Armed => Left <= 0 && !Dead; }
        readonly List<Toy> toys = new(); public int Count => toys.Count; public Toy this[int i] => toys[i]; public int Running { get; private set; } float quiet = 99;
        /// <summary>index of a toy that starts now</summary>
        public event Action<int> Started; /** The first toy of a chain, once per alarm. */ public event Action<Vector3> Alarm;
        public int Add(Vector3 p) { toys.Add(new Toy { Pos = p }); return toys.Count - 1; } public void Move(int i, Vector3 p) { var t = toys[i]; t.Pos = p; toys[i] = t; } public void Clear() { toys.Clear(); Running = 0; }
        /// <summary>Its battery is empty. It neither runs nor hears the others.</summary>
        public void Kill(int i) { var t = toys[i]; t.Dead = true; if (!t.Running) t.Left = t.Wake = 0; toys[i] = t; }
        /// <summary>The nearest one that would still go off, or -1.</summary>
        public int Nearest(Vector3 p) { int best = -1; float d = float.MaxValue; for (int i = 0; i < toys.Count; i++) { if (!toys[i].Armed) continue; float e = (toys[i].Pos - p).sqrMagnitude; if (e < d) { d = e; best = i; } } return best; }
        public float Next(Vector3 p) { int i = Nearest(p); return i < 0 ? float.MaxValue : Vector3.Distance(toys[i].Pos, p); }
        public int Awake { get { int n = 0; for (int i = 0; i < toys.Count; i++) if (toys[i].Armed) n++; return n; } }
        /// <param name="care">below 1 = feet placed with care (crouched)</param>
        public void StepOn(Vector3 feet, float speed, float care = 1) { if (speed < .15f) return; float r = StepRadius * care; for (int i = 0; i < toys.Count; i++) { var d = toys[i].Pos - feet; if (toys[i].Armed && Mathf.Abs(d.y) < .5f && d.x * d.x + d.z * d.z < r * r) { Trigger(i, true); return; } } }
        public void Trigger(int i, bool chain)
        {
            var t = toys[i]; t.Wake = 0; t.Left = Seconds; toys[i] = t; Started?.Invoke(i); if (!chain) return;
            for (int k = 0; k < toys.Count; k++) { if (k == i || !toys[k].Armed) continue; float d = (toys[k].Pos - toys[i].Pos).magnitude; if (d > Reach) continue; var o = toys[k]; o.Wake = .25f + d / WaveSpeed; o.Left = Seconds - Mathf.Min(2.5f, d * .3f); toys[k] = o; }
            if (quiet > 3) { Alarm?.Invoke(t.Pos); } quiet = 0;
        }
        public void Tick(float dt)
        {
            int n = 0; for (int i = 0; i < toys.Count; i++) { var t = toys[i]; if (t.Left <= 0) continue; if (t.Wake > 0) { t.Wake -= dt; toys[i] = t; if (t.Wake <= 0) { Started?.Invoke(i); n++; } continue; } t.Left -= dt; toys[i] = t; if (t.Left > 0) n++; }
            Running = n; if (n == 0) quiet += dt;
        }
    }
}
