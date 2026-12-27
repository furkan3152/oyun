using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Chars
{
    public struct SearchSpot { public string Id; public Vector3 Pos; public bool IsHide; /** what he remembers the place as, null for a corner or a bench */ public string Family; }
    public enum SearchPhase { Off, Travel, Peek, GaveUp, Found }
    public enum PeekKind { /** a look inside; only breath gives anybody away */ Look, /** the kind he has learned: listens, leans in, opens. Five seconds to be gone */ Slow, /** a hand on it from outside, and on he goes */ Outside }
    [Flags] public enum SearchCue { None = 0, Listens = 1, Leans = 2, Opens = 4, Touches = 8, Tidies = 16 }

    /// <summary>
    /// Looks where a person would look: near the last place he saw you, in the direction you ran, hiding places first.
    /// It never receives the real player position; the only leak is what he could see or hear, and what he has learned (HideHabit).
    /// </summary>
    public sealed class SearchPlanner
    {
        public const float PeekSeconds = 3.2f, LeanIn = .8f, CoverSeconds = 1.7f, OutsideSeconds = 3.4f, ListenSeconds = 1.6f, SlowLean = 1.4f, SlowOpen = 2f, SlowSeconds = ListenSeconds + SlowLean + SlowOpen;
        public SearchPhase Phase { get; private set; } public SearchSpot Current { get; private set; } public PeekKind Kind { get; private set; } public int Visited => visited.Count; public float PeekTime { get; private set; } public float Elapsed { get; private set; }
        /// <summary>Places nobody opens: OCCUPIED hangs outside, or somebody else sits in there.</summary>
        public Func<string, bool> Closed;
        readonly HashSet<string> visited = new(); readonly Dictionary<string, float> habit = new(); IReadOnlyList<SearchSpot> spots; Vector3 last, heading; int budget, wantLeft; float breathless, cap; Rng rng; bool heard, loud, told; string place, want; HideHabit? rule;
        readonly float[] w = new float[3]; readonly int[] ix = new int[3];

        /// <param name="first">the kind of place he looks into first, slowly (HideMemory.First)</param>
        public void Begin(IReadOnlyList<SearchSpot> all, Vector3 lastSeen, Vector3 dir, Difficulty d, ref Rng r, string first = null)
        {
            spots = all; last = lastSeen; heading = Qx.Flat(dir).normalized; visited.Clear(); rng = new Rng((int)r.Next()); budget = d == Difficulty.Viewer ? 2 : d == Difficulty.Creator ? 3 : 4; Elapsed = 0; heard = loud = false; place = null; rule = null; want = null; cap = 38f; Want(first);
            Next(true);
        }
        void Want(string family) { if (family == null || family == want || family == HideKinds.Pose) return; want = family; wantLeft = 2; cap = 56f; }
        /// <summary>He remembers where he has found you before.</summary>
        public void Remember(string hideId) { if (hideId != null) habit[hideId] = (habit.TryGetValue(hideId, out var v) ? v : 0) + .6f; }
        public void Heard(Vector3 pos) { if (Phase is not (SearchPhase.Travel or SearchPhase.Peek)) return; last = pos; heard = true; Current = new SearchSpot { Id = "noise", Pos = pos }; Kind = PeekKind.Look; Phase = SearchPhase.Travel; budget = Mathf.Max(budget, 1); }
        /// <summary>Where the player hides and what he does about it this time. Null: nothing learned yet, every place is as good as any other.</summary>
        public void Rule(string id, string family, HideHabit? h)
        {
            if (id == place && h == rule) return; place = id; rule = id == null ? null : h; loud = false; if (rule == null) return; if (rule == HideHabit.LooksFirst) Want(family); if (Phase != SearchPhase.Travel || Current.Id != id) return;
            if (rule == HideHabit.Elsewhere) { visited.Add(id); budget++; Next(false); } else Kind = rule == HideHabit.Touches ? PeekKind.Outside : PeekKind.Slow;
        }
        /// <summary>Somebody is loud in there. Now he looks, whatever he has learned.</summary>
        public void HeardInside(string id, Vector3 pos) { if (loud || id == null || Phase is not (SearchPhase.Travel or SearchPhase.Peek) || Phase == SearchPhase.Peek && Current.Id == id) return; loud = true; visited.Add(id); Current = new SearchSpot { Id = id, Pos = pos, IsHide = true }; Kind = PeekKind.Look; Phase = SearchPhase.Travel; }
        public float Score(in SearchSpot s)
        {
            var to = s.Pos - last; if (Mathf.Abs(to.y) > 2f) return 0; to.y = 0; float dist = to.magnitude;
            float align = heading.sqrMagnitude < .1f || dist < .5f ? .8f : .62f + .38f * Vector3.Dot(heading, to / dist);
            return Mathf.Exp(-dist / 8f) * align * (s.IsHide ? 1f : .5f) * (1f + (habit.TryGetValue(s.Id, out var h) ? Mathf.Min(h, 1.8f) : 0));
        }
        bool Skip(in SearchSpot s) => visited.Contains(s.Id) || s.IsHide && Closed != null && Closed(s.Id) || s.Id == place && rule is HideHabit.Elsewhere or HideHabit.Touches;
        void Go(in SearchSpot s, PeekKind k) { Current = s; Kind = k; visited.Add(s.Id); Phase = SearchPhase.Travel; }
        void Next(bool first)
        {
            if (first && !heard) { Current = new SearchSpot { Id = "last_seen", Pos = last }; Kind = PeekKind.Look; Phase = SearchPhase.Travel; return; }
            if (budget-- <= 0 || spots == null) { End(); return; }
            if (want != null && wantLeft-- > 0) { int near = -1; float best = 22f; for (int i = 0; i < spots.Count; i++) if (spots[i].Family == want && !Skip(spots[i]) && Mathf.Abs(spots[i].Pos.y - last.y) < 2f) { float d = Qx.FlatDist(spots[i].Pos, last); if (d < best) { best = d; near = i; } } if (near >= 0) { Go(spots[near], PeekKind.Slow); return; } }
            w[0] = w[1] = w[2] = 0; ix[0] = ix[1] = ix[2] = -1;
            for (int i = 0; i < spots.Count; i++)
            {
                if (Skip(spots[i])) continue; float s = Score(spots[i]); if (s < .02f) continue;
                for (int k = 0; k < 3; k++) if (s > w[k]) { for (int m = 2; m > k; m--) { w[m] = w[m - 1]; ix[m] = ix[m - 1]; } w[k] = s; ix[k] = i; break; }
            }
            float sum = w[0] + w[1] + w[2]; if (sum <= 0) { End(); return; }
            float r = rng.Value * sum; int c = r < w[0] ? 0 : r < w[0] + w[1] ? 1 : 2; if (ix[c] < 0) c = 0;
            Go(spots[ix[c]], want != null && spots[ix[c]].Family == want ? PeekKind.Slow : PeekKind.Look);
        }
        // The last thing he does, when he has begun to know this kind: he goes past and lays a hand on it.
        void End()
        {
            if (rule == HideHabit.Touches && !visited.Contains(place) && spots != null) for (int i = 0; i < spots.Count; i++) if (spots[i].Id == place && Mathf.Abs(spots[i].Pos.y - last.y) < 2f && Qx.FlatDist(spots[i].Pos, last) < 22f && !(Closed != null && Closed(place))) { cap = Mathf.Max(cap, Elapsed + 20f); Go(spots[i], PeekKind.Outside); return; }
            Phase = SearchPhase.GaveUp;
        }
        /// <summary>There is no way to it: whoever sits in there is not looked at from thirty metres away.</summary>
        public void NoWay() { if (Phase != SearchPhase.Travel) return; heard = false; Next(false); }
        public void Arrived() { if (Phase != SearchPhase.Travel) return; if (Current.IsHide) { Phase = SearchPhase.Peek; PeekTime = 0; breathless = 0; told = false; } else { heard = false; Next(false); } }
        /// <param name="playerHere">the player really is inside the spot he is leaning into (he cannot know; only breath gives it away)</param>
        public SearchCue Tick(float dt, bool playerHere, bool holdingBreath, Difficulty d)
        {
            if (Phase is SearchPhase.Off or SearchPhase.GaveUp or SearchPhase.Found) return SearchCue.None;
            Elapsed += dt; if (Elapsed > cap && Phase == SearchPhase.Travel) { Phase = SearchPhase.GaveUp; return SearchCue.None; }
            if (Phase != SearchPhase.Peek) return SearchCue.None;
            float t = PeekTime; PeekTime += dt; bool At(float x) => t < x && PeekTime >= x || x <= 0 && t <= 0; var cue = SearchCue.None;
            switch (Kind)
            {
                case PeekKind.Slow:
                    if (At(0)) cue |= SearchCue.Listens; if (At(ListenSeconds)) cue |= SearchCue.Leans; if (At(ListenSeconds + SlowLean)) cue |= SearchCue.Opens;
                    if (PeekTime < SlowSeconds) return cue; if (playerHere) Phase = SearchPhase.Found; else Next(false); return cue;
                case PeekKind.Outside: if (At(.9f)) cue |= SearchCue.Touches; if (PeekTime >= OutsideSeconds) Next(false); return cue;
                default:
                    if (At(LeanIn)) cue |= SearchCue.Leans; if (!playerHere && !told && PeekTime > 2.1f) { told = true; cue |= SearchCue.Tidies; }
                    if (playerHere && PeekTime > LeanIn && (rule == null || loud)) { breathless = holdingBreath ? Mathf.Max(0, breathless - dt) : breathless + dt; if (breathless > (d == Difficulty.Viewer ? 1.1f : d == Difficulty.Creator ? .7f : .45f)) { Phase = SearchPhase.Found; return cue; } }
                    if (PeekTime >= (Current.Family == HideKinds.Cover ? CoverSeconds : PeekSeconds)) Next(false); return cue;
            }
        }
        public void Stop() => Phase = SearchPhase.Off;
    }
}
