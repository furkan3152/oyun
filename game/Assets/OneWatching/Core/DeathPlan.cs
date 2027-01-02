using System;
using System.Collections.Generic;
namespace OneWatching
{
    /// <summary>Which of the eight deaths belongs where (layout.json, "deaths"), and the beats in which nobody can kill him because he learns there ("no_kill"). The room decides, not who catches him.</summary>
    public static class DeathPlan
    {
        /// <summary>The scene of a room. In the open it is the one that names the beat, or the first that has no rooms. Null in a mall without the list: then the hug and the grab of the enemies are all there is.</summary>
        public static string Of(Layout l, string room, string beat)
        {
            if (l == null || l.Deaths.Count == 0) return null; string at = Beats.Short(beat); string named = null, open = null;
            foreach (var d in l.Deaths) if (d.Anywhere && Has(d.Beats, at)) return d.Id;
            foreach (var d in l.Deaths) { if (Has(d.Rooms, room)) return d.Id; if (d.Rooms.Length > 0 || d.Anywhere) continue; if (Has(d.Beats, at)) named ??= d.Id; open ??= d.Id; }
            return named ?? open;
        }
        public static bool Learns(Layout l, string beat) => l != null && beat != null && l.NoKill.Count > 0 && l.NoKill.Contains(Beats.Short(beat));
        /// <summary>The two scenes in which a mistake is put right twice before it kills. After that there is no picture and no joke, only black and one breath.</summary>
        public static bool Plain(string beat) => Beats.Short(beat) is "c3.09" or "c4.07";
        static bool Has(string[] all, string one) => one != null && Array.IndexOf(all, one) >= 0;
    }
}
