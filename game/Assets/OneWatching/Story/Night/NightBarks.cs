using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    /// <summary>When he says something under his breath that no scene has written: after a silence, rarely, and never twice the same way in a night. No Unity objects.</summary>
    public sealed class BarkRule
    {
        public const float Silence = 6f, Between = 100f, Again = 240f; public const int Each = 3; readonly Dictionary<string, (int n, float at)> said = new(); float last = float.NegativeInfinity, spoke = float.NegativeInfinity;
        /// <summary>Somebody is speaking now.</summary>
        public void Speech(float now) => spoke = now;
        public bool May(string pool, float now) { if (now < spoke) Clear(); return now - spoke >= Silence && now - last >= Between && (!said.TryGetValue(pool, out var s) || s.n < Each && now - s.at >= Again); }
        public void Said(string pool, float now) { said[pool] = (said.TryGetValue(pool, out var s) ? s.n + 1 : 1, now); last = now; }
        public void Clear() { said.Clear(); last = spoke = float.NegativeInfinity; }
        /// <summary>A figure he sees stands so much nearer than when he saw it last that nobody can take it for an error.</summary>
        public static bool Moved(float was, float now) => now < 9f && was - now > 1.2f;
        /// <summary>What a night teaches: whoever looks a lot is told so by himself, and whoever never does as well. Null in between.</summary>
        public static string Looks(float lean) => lean > .35f ? "bark_look_01" : lean < -.35f ? "bark_look_02" : null;
    }
    /// <summary>The remarks between the scenes. One player, story mode, chapters two to five, never in a scene that has the camera and never against the clock.</summary>
    public sealed class NightBarks
    {
        readonly BarkRule rule = new(); readonly Dictionary<string, float> seen = new(); string beat; float look, hidden, near, alone; bool moved;
        public void New() { rule.Clear(); seen.Clear(); beat = null; hidden = near = alone = 0f; moved = false; }
        public void Tick(StoryState s, float dt)
        {
            if (dt <= 0f || G.Player is not { Dead: false } p || !p.Transform || G.Game is not { Mode: GameMode.Story } g || g.InMenu || g.Paused || g.Busy || G.Net is { Active: true } || StoryState.Timed) return;
            string b = s.Beat?.Id; if (b != beat) { beat = b; seen.Clear(); moved = false; } if (Beats.Chapter(b) is < 2 or > 5) return; if (s.Speaking || (G.Audio?.Speaking ?? false)) rule.Speech(s.Now);
            if ((look -= dt) > 0f) return; look = .25f; const float every = .25f; if (s.InCutscene || s.Reel != null || p.CameraTaken || G.Minigames is { Active: true } || G.Enemies is not { } e) { hidden = near = 0f; return; }
            Vector3 me = p.Transform.position; foreach (var m in e.Mannequins) if (m is { Visible: true, SeenNow: true } && m.Transform) { float d = Vector3.Distance(m.Transform.position, me); if (seen.TryGetValue(m.Id, out float was) && m.State is MannequinState.Hunting or MannequinState.Stalker && BarkRule.Moved(was, d)) moved = true; seen[m.Id] = d; }
            var he = e.Peeky; float to = he is { Visible: true } && he.Transform ? Vector3.Distance(he.Transform.position, me) : 999f; bool hunter = to < 14f && he.State != PeekyState.Display;
            hidden = p.HidingIn != null && hunter ? hidden + every : 0f; near = p.HidingIn == null && to < 8f && hunter && he.State != PeekyState.Chase ? near + every : 0f; alone = to > 25f && !e.AnyoneHunting ? alone + every : 0f;
            // in a hiding place he speaks only while the steps are not at his door
            if (hidden > 5f && to > 3.5f && Say(s, "bark_hide")) return; if (near > 2f && Say(s, "bark_near")) return; if (moved) { if (Say(s, "bark_moved")) moved = false; else if (!rule.May("bark_moved", s.Now)) moved = false; return; }
            if (alone > 40f && !g.Get("once.bark_look", false) && G.Run != null && BarkRule.Looks(G.Run.Mind.Lean(Habit.LOOK)) is { } line && rule.May("bark_look", s.Now) && !s.Talking) { g.Set("once.bark_look", true); g.Keep("once.bark_look"); rule.Said("bark_look", s.Now); s.StartLine(line); }
        }
        bool Say(StoryState s, string pool)
        {
            if (s.Talking || G.Lines == null || !rule.May(pool, s.Now)) return false; var ids = new List<string>(); foreach (var l in G.Lines.Pool(pool)) if (l.Who == "danny") ids.Add(l.Id); var id = s.Barks.Pick(pool, ids, s.Now, BarkRule.Again); if (id == null) return false; rule.Said(pool, s.Now); s.StartLine(id); return true;
        }
    }
}
