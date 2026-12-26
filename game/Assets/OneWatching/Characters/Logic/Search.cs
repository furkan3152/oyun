using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Chars
{
    public struct SearchSpot { public string Id; public Vector3 Pos; public bool IsHide; }
    public enum SearchPhase { Off, Travel, Peek, GaveUp, Found }

    /// <summary>
    /// Looks where a person would look: near the last place he saw you, in the direction you ran, hiding places first.
    /// It never receives the real player position; the only leak is what he could see or hear.
    /// </summary>
    public sealed class SearchPlanner
    {
        public const float PeekSeconds = 3.2f, LeanIn = .8f;
        public SearchPhase Phase { get; private set; } public SearchSpot Current { get; private set; } public int Visited => visited.Count; public float PeekTime { get; private set; } public float Elapsed { get; private set; }
        readonly HashSet<string> visited = new(); readonly Dictionary<string, float> habit = new(); IReadOnlyList<SearchSpot> spots; Vector3 last, heading; int budget; float breathless, cap; Rng rng; bool heard;
        readonly float[] w = new float[3]; readonly int[] ix = new int[3];

        public void Begin(IReadOnlyList<SearchSpot> all, Vector3 lastSeen, Vector3 dir, Difficulty d, ref Rng r)
        {
            spots = all; last = lastSeen; heading = Qx.Flat(dir).normalized; visited.Clear(); rng = new Rng((int)r.Next()); budget = d == Difficulty.Viewer ? 2 : d == Difficulty.Creator ? 3 : 4; Elapsed = 0; cap = 38f; heard = false;
            Next(true);
        }
        /// <summary>He remembers where he has found you before.</summary>
        public void Remember(string hideId) { if (hideId != null) habit[hideId] = (habit.TryGetValue(hideId, out var v) ? v : 0) + .6f; }
        public void Heard(Vector3 pos) { if (Phase is not (SearchPhase.Travel or SearchPhase.Peek)) return; last = pos; heard = true; Current = new SearchSpot { Id = "noise", Pos = pos }; Phase = SearchPhase.Travel; budget = Mathf.Max(budget, 1); }
        public float Score(in SearchSpot s)
        {
            var to = s.Pos - last; if (Mathf.Abs(to.y) > 2f) return 0; to.y = 0; float dist = to.magnitude;
            float align = heading.sqrMagnitude < .1f || dist < .5f ? .8f : .62f + .38f * Vector3.Dot(heading, to / dist);
            return Mathf.Exp(-dist / 8f) * align * (s.IsHide ? 1f : .5f) * (1f + (habit.TryGetValue(s.Id, out var h) ? Mathf.Min(h, 1.8f) : 0));
        }
        void Next(bool first)
        {
            if (first && !heard) { Current = new SearchSpot { Id = "last_seen", Pos = last }; Phase = SearchPhase.Travel; return; }
            if (budget-- <= 0 || spots == null) { Phase = SearchPhase.GaveUp; return; }
            w[0] = w[1] = w[2] = 0; ix[0] = ix[1] = ix[2] = -1;
            for (int i = 0; i < spots.Count; i++)
            {
                if (visited.Contains(spots[i].Id)) continue; float s = Score(spots[i]); if (s < .02f) continue;
                for (int k = 0; k < 3; k++) if (s > w[k]) { for (int m = 2; m > k; m--) { w[m] = w[m - 1]; ix[m] = ix[m - 1]; } w[k] = s; ix[k] = i; break; }
            }
            float sum = w[0] + w[1] + w[2]; if (sum <= 0) { Phase = SearchPhase.GaveUp; return; }
            float r = rng.Value * sum; int c = r < w[0] ? 0 : r < w[0] + w[1] ? 1 : 2; if (ix[c] < 0) c = 0;
            Current = spots[ix[c]]; visited.Add(Current.Id); Phase = SearchPhase.Travel;
        }
        public void Arrived() { if (Phase != SearchPhase.Travel) return; if (Current.IsHide) { Phase = SearchPhase.Peek; PeekTime = 0; breathless = 0; } else { heard = false; Next(false); } }
        /// <param name="playerHere">the player really is inside the spot he is leaning into (he cannot know; only breath gives it away)</param>
        public void Tick(float dt, bool playerHere, bool holdingBreath, Difficulty d)
        {
            if (Phase is SearchPhase.Off or SearchPhase.GaveUp or SearchPhase.Found) return;
            Elapsed += dt; if (Elapsed > cap && Phase == SearchPhase.Travel) { Phase = SearchPhase.GaveUp; return; }
            if (Phase != SearchPhase.Peek) return;
            PeekTime += dt;
            if (playerHere && PeekTime > LeanIn) { breathless = holdingBreath ? Mathf.Max(0, breathless - dt) : breathless + dt; if (breathless > (d == Difficulty.Viewer ? 1.1f : d == Difficulty.Creator ? .7f : .45f)) { Phase = SearchPhase.Found; return; } }
            if (PeekTime >= PeekSeconds) Next(false);
        }
        public void Stop() => Phase = SearchPhase.Off;
    }
}
