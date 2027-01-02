using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.PlayerLogic
{
    /// <summary>Hides or runs: reads one chance each time something comes near while a hiding place and a free way are both there. Where only one way is open nothing is read.</summary>
    public sealed class HideChance
    {
        public const float Threat = 18f, Place = 8f, Within = 6f, Runs = 3f, TooLong = 15f, AfterCheckpoint = 8f, Gone = 5f; public enum Read { None, /** went in */ For, /** ran */ Against, /** stayed in there much longer than he had to: half an entry */ Stayed }
        float since, ran, calm = Gone, safe; bool open, read, stayed;
        /// <param name="place">a free hiding place within reach</param><param name="way">a way out that is not past the hunter</param><param name="sinceStart">seconds since the checkpoint</param>
        public Read Tick(bool threat, bool place, bool way, bool hidden, bool running, float sinceStart, float dt)
        {
            calm = threat ? 0f : calm + dt; if (calm >= Gone) open = read = false;
            if (!hidden) { safe = 0f; stayed = false; } else if (threat) safe = 0f; else if (!stayed && (safe += dt) >= TooLong) { stayed = true; return Read.Stayed; }
            if (!open) { if (threat && place && way && !hidden && !read && sinceStart >= AfterCheckpoint) { open = true; since = ran = 0f; } return Read.None; }
            since += dt; if (hidden) return Close(since <= Within ? Read.For : Read.None); if (running) ran += dt; if (ran >= Runs) return Close(Read.Against); return since > Within + Runs ? Close(Read.None) : Read.None;
        }
        Read Close(Read r) { open = false; read = true; return r; }
        public void Reset() { open = read = stayed = false; since = ran = safe = 0f; calm = Gone; }
    }

    /// <summary>Shows or keeps to himself: something worth filming was in view for a while. Filmed, or passed.</summary>
    public sealed class FilmChance
    {
        public const float InView = 1.2f, Away = 12f; sealed class Rec { public string Beat; public float Seen, Gone; public bool Done; } readonly Dictionary<string, Rec> all = new();
        /// <summary>For every spot, every frame. Returns the beat in which it was offered when it is passed for good, else null.</summary>
        public string Tick(string id, bool inView, string beat, float dt)
        {
            if (!all.TryGetValue(id, out var r)) { if (!inView) return null; all[id] = r = new Rec(); } if (r.Done) return null;
            if (inView) { r.Gone = 0f; if (r.Beat == null && (r.Seen += dt) >= InView) r.Beat = beat; return null; }
            if (r.Beat == null || (r.Gone += dt) < Away) return null; r.Done = true; return r.Beat;
        }
        /// <summary>He filmed it. Returns the beat it counts for, null when it was read before.</summary>
        public string Filmed(string id, string beat) { if (!all.TryGetValue(id, out var r)) all[id] = r = new Rec(); if (r.Done) return null; r.Done = true; return r.Beat ?? beat; }
        public void Clear() => all.Clear();
    }

    /// <summary>Which counter, shelf or pillar he crouches behind.</summary>
    public static class CoverFinder
    {
        public const float Reach = 1.35f, Keep = 1.7f, PillarReach = 1.1f; public const string Pillar = "pillar";
        /// <summary>The nearest piece within reach on this floor. The one he already has is kept a little longer, so that moving round it does not lose it.</summary>
        public static string Near(Vector3 feet, string now, IEnumerable<Layout.Anchor> cover, IReadOnlyList<Vector3> pillars)
        {
            string best = null; float d = float.MaxValue; void Try(string id, Vector3 at, float reach) { if (Mathf.Abs(at.y - feet.y) > 1.2f) return; float m = Mathf.Sqrt((at.x - feet.x) * (at.x - feet.x) + (at.z - feet.z) * (at.z - feet.z)); if (m > reach) return; if (id == now) m -= .4f; if (m < d) { d = m; best = id; } }
            foreach (var a in cover) Try(a.Id, a.Pos, a.Id == now ? Keep : Reach); if (best == null && pillars != null) for (int i = 0; i < pillars.Count; i++) Try(Pillar, pillars[i], now == Pillar ? Keep : PillarReach); return best;
        }
    }
}
