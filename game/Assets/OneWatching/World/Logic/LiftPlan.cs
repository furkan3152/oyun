using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.World
{
    /// <summary>One lift, read from the plan of the building: where it stops, which doors it has there, how long it takes. Every ride costs time; the cabin is wherever the last ride ended.</summary>
    public sealed class LiftPlan
    {
        public sealed class Halt { public string Label, Storey; public float Y; public string[] Doors; }
        public readonly string Id; public readonly Rect Shaft; public readonly List<Halt> Halts = new(); /** index of the halt where the cabin stands */ public int At; readonly Layout l; readonly int home;
        public LiftPlan(Layout layout, Layout.LiftDef d) { l = layout; Id = d.Id; Shaft = d.Shaft; foreach (var s in d.Stops) Halts.Add(new Halt { Label = s.Label, Storey = s.Storey, Y = l.FloorY(s.Storey), Doors = s.Doors }); home = Mathf.Max(0, Halts.FindIndex(h => h.Storey == "G")); At = home; }
        public int HaltOf(string door) => Halts.FindIndex(h => Array.IndexOf(h.Doors, door) >= 0);
        /// <summary>Is a point inside the cabin of a halt?</summary>
        public int CabinAt(Vector3 p) { if (!Shaft.Contains(new Vector2(p.x, p.z))) return -1; for (int i = 0; i < Halts.Count; i++) if (p.y > Halts[i].Y - .5f && p.y < Halts[i].Y + 2.5f) return i; return -1; }
        /// <summary>Seconds of a ride: as the plan says, otherwise by height.</summary>
        public float Seconds(int from, int to)
        {
            if (from == to) return 0; foreach (var k in l.Links) if (k.Kind == "lift" && k.Doors != null && k.Doors.Length == 2) { int a = HaltOf(k.Doors[0]), b = HaltOf(k.Doors[1]); if (a == from && b == to || a == to && b == from) return k.Seconds; } return 6 + Mathf.Abs(Halts[from].Y - Halts[to].Y) * 1.6f;
        }
        /// <summary>The first beat in which it runs; null when it always does.</summary>
        public string From { get { foreach (var k in l.Links) if (k.Kind == "lift" && k.From != null) return k.From; return null; } }
        public void Reset() => At = home;
    }
    /// <summary>What the lift does between two buttons. No scene: doors, sound and the man in the cabin follow its events.</summary>
    public sealed class LiftRide
    {
        public enum Phase { Stands, Coming, Open, Closing, Riding }
        /// <summary>Seconds the doors stay open for nobody.</summary>
        public const float Patience = 7f; /** the longest anybody waits for it */ public const float Wait = 14f; /** seconds it stays where it is before it goes home */ public const float Idle = 20f;
        /// <summary>The halt it goes back to when nobody calls, behind shut doors and without a sound; -1: it stays where it was left.</summary>
        public int Rest = -1;
        readonly LiftPlan plan; float t, all, idle, trip; bool carried; int next = -1, via = -1, on = -1; public Phase Now { get; private set; } public int Target { get; private set; } = -1;
        /** doors of a halt */ public event Action<int> Opens, Closes; /** from, to: half way, when nobody can tell */ public event Action<int, int> Carries; public event Action<int> Starts, Arrives;
        public LiftRide(LiftPlan p) { plan = p; }
        /// <summary>The button beside the doors. While it is on its way somewhere the call waits.</summary>
        public void Call(int halt) { if (halt < 0) return; if (Now is Phase.Closing or Phase.Riding or Phase.Coming) { if (halt != Target) next = halt; return; } if (plan.At == halt) { Open(); return; } if (Now == Phase.Open) { next = halt; t = 0; return; } Come(halt); }
        void Come(int halt) { Target = halt; Now = Phase.Coming; t = Mathf.Clamp(plan.Seconds(plan.At, halt), 3, Wait); }
        /// <summary>The next ride only: so many seconds in all, and the doors open once on the way at a halt nobody chose. below 0: as usual.</summary>
        public void Trip(float seconds, int stop = -1) { trip = seconds; via = stop; }
        /// <summary>A button inside the cabin.</summary>
        public void Press(int halt) { if (halt < 0 || Now is Phase.Closing or Phase.Riding or Phase.Coming) return; if (halt == plan.At) { Open(); return; } Target = halt; if (via >= 0 && via != halt && via != plan.At) { on = halt; Target = via; if (trip > 0) trip = Mathf.Max(6, trip - 8) / 2; } via = -1; Now = Phase.Closing; Closes?.Invoke(plan.At); }
        void Open() { bool open = Now == Phase.Open; Now = Phase.Open; Target = -1; t = Patience; idle = 0; if (!open) Opens?.Invoke(plan.At); }
        /// <param name="held">somebody stands in the cabin or in the doors</param><param name="shut">the doors of this halt are closed</param>
        public void Tick(float dt, bool held, bool shut)
        {
            switch (Now)
            {
                case Phase.Open:
                    if (on >= 0) { if ((t -= dt) > Patience - 5) return; int h = on; on = -1; Press(h); return; } // it only looked
                    if (held) { t = Mathf.Max(t, 2); return; } if ((t -= dt) > 0) return; Closes?.Invoke(plan.At); Now = Phase.Stands; Next(); return;
                case Phase.Stands: if (!shut) return; if (next >= 0) { Next(); return; } idle = held || Rest < 0 || plan.At == Rest ? 0 : idle + dt; if (idle > Idle) { plan.At = Rest; idle = 0; } return;
                case Phase.Coming: if ((t -= dt) > 0) return; plan.At = Target; Arrives?.Invoke(plan.At); Open(); return;
                case Phase.Closing: if (!shut) return; Now = Phase.Riding; t = all = trip > 0 ? trip : plan.Seconds(plan.At, Target); if (on < 0) trip = 0; carried = false; Starts?.Invoke(plan.At); return;
                case Phase.Riding: { t -= dt; if (!carried && t < all * .5f) { carried = true; Carries?.Invoke(plan.At, Target); } if (t > 0) return; plan.At = Target; Arrives?.Invoke(plan.At); Open(); return; }
            }
        }
        void Next() { if (next < 0) return; int h = next; next = -1; if (h == plan.At) Open(); else Come(h); }
        public void Reset() { Now = Phase.Stands; Target = next = via = on = -1; trip = idle = 0; plan.Reset(); }
    }
    /// <summary>The clock over the street. It stops with the power and starts again with the engine, so from then on it is late by exactly the time it stood.</summary>
    public sealed class StreetClock
    {
        readonly NightPlan plan; readonly int stops, starts; public float Stood { get; }
        /// <param name="stop">the beat in which the light goes</param><param name="engine">the beat at whose end the engine runs</param>
        public StreetClock(NightPlan p, string stop, string engine) { plan = p; stops = p.Index(stop); int e = p.Index(engine); starts = e < 0 || p.At(e + 1) == null ? -1 : e + 1; Stood = stops >= 0 && starts > stops && Minutes(p.At(starts).Clock) is { } b && Minutes(p.At(stops).Clock) is { } a ? Span(a, b) : 0; }
        static float Span(float a, float b) => b >= a ? b - a : b + 1440 - a;
        /// <summary>"23:41" in minutes of the day.</summary>
        public static float? Minutes(string clock) { var w = clock?.Split(':'); return w is { Length: 2 } && int.TryParse(w[0], out int h) && int.TryParse(w[1], out int m) ? h * 60 + m : null; }
        /// <summary>What the clock shows in a beat, in minutes of the day; null when the plan has no time. since: minutes played in this beat.</summary>
        public float? Shows(string beat, float since, out bool runs)
        {
            int i = plan.Index(beat); runs = true; if (i < 0 || Minutes(plan.Step(beat).Clock) is not { } now) return null; if (stops < 0 || i < stops) return (now + since) % 1440;
            if (starts < 0 || i < starts) { runs = false; return Minutes(plan.At(stops).Clock); } return (now + since - Stood + 1440) % 1440;
        }
    }
}
