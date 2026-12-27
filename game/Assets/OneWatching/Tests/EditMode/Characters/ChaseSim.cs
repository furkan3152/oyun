using System.Collections.Generic;
using OneWatching.Chars;
using UnityEngine;
namespace OneWatching.Tests.Characters
{
    using Rng = OneWatching.Chars.Rng; // the dice of a figure, not the dice of the night
    /// <summary>A runner with stamina and door-slamming against the real brain and runner of Peeky, on the c5.02 loop.</summary>
    sealed class ChaseSim
    {
        // Gallery loop of chapter 5 (upper floor), out and back, with the corners a real path has.
        public static readonly Vector3[] Loop = { new(12, 5, 4.2f), new(13, 5, 0), new(13, 5, -8), new(0, 5, -8.5f), new(-14, 5, -10), new(-17, 5, -17), new(-26, 5, -15), new(-28, 5, -6), new(-28, 5, 0), new(-27, 5, 8), new(-14, 5, 9), new(0, 5, 8.5f), new(1, 5, 12), new(1, 5, 17), new(6, 5, 20), new(3, 5, 13), new(8, 5, 9), new(12, 5, 7) };
        public float MinLead = 99f, Lead, Time; public bool Caught; public int DoorsUsed;

        /// <param name="skill">1 = never wastes a step; .8 = clips corners, hesitates</param>
        public void Run(Difficulty d, float skill, bool doors, bool lookBack, float headStart = 5f, float ease = 1f, int seed = 1)
        {
            var brain = new PeekyBrain { Difficulty = d, Permanent = true, Ease = ease }; brain.Seed(seed); brain.Reset(PeekyState.Chase);
            var him = new PathRunner(); him.Place(Loop[0] + new Vector3(0, 0, headStart), 180); var trail = new List<Vector3> { him.Pos }; int seg = 0; var p = Loop[0]; const float dt = 1f / 60f; float wait = 0; float air = 1, rest = 0; bool winded = false; int door1 = 5, door2 = 12; float block = 0; var rng = new Rng(seed); float slip = 0;
            var path = new List<Vector3>(); float repath = 0; Lead = headStart;
            while (seg < Loop.Length - 1 && Time < 90f)
            {
                Time += dt; // the player's own lungs: 7 s of running, then a walk until a third is back
                if (!winded) { rest = 0; air -= dt / 6.6f; if (air <= 0) { air = 0; winded = true; } } else { rest += dt; if (rest > .9f) air += dt / 9f; if (air >= .35f) winded = false; } float v = (winded ? 2.29f : 4.6f) * skill; if (slip > 0) { slip -= dt; v *= .45f; }
                if (doors && (seg == door1 || seg == door2) && Vector3.Distance(p, Loop[seg]) < .15f && block <= 0 && wait <= 0) { block = 1; DoorsUsed++; }
                var to = Loop[seg + 1] - p; float m = v * dt; if (to.magnitude <= m) { p = Loop[++seg]; if (rng.Value > skill) slip = .35f; trail.Add(p); } else p += to.normalized * m;
                // path metres between them, along the player's own trail
                path.Clear(); path.AddRange(trail); path.Add(p); float gap = 0; var q = him.Pos; foreach (var c in path) { gap += Vector3.Distance(q, c); q = c; } if (block > 0 && gap < 4.5f && wait <= 0) { wait = brain.Doors.Hit().Wait; block = 0; }
                bool look = lookBack && Mathf.Repeat(Time, 4f) < 1.1f; var s = new PeekySenses { Self = him.Pos, Player = p, PlayerVel = to.normalized * v, CanSee = gap < 14f, Centred = look, Gap = gap }; var o = brain.Tick(dt, s);
                if ((o.Cue & PeekyCue.Catch) != 0) { Caught = true; return; }
                if (wait > 0) { wait -= dt; him.Speed = 0; }
                else if (o.Move == PeekyMove.Run) { repath -= dt; if (repath <= 0) { repath = .25f; him.SetPath(path); } him.Tick(dt, o.Speed); while (trail.Count > 0 && Qx.FlatDist(trail[0], him.Pos) < .6f) trail.RemoveAt(0); }
                Lead = gap / 4.6f; if (Time > 2f) MinLead = Mathf.Min(MinLead, Lead);
            }
        }
    }
}
