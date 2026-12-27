// Decisions of the story that can be tested without Unity: what each difficulty shows, the closet, the order of scenes, the main doors.
using System;
using System.Collections.Generic;
namespace OneWatching
{
    /// <summary>What each difficulty shows (beat sheet 0.8).</summary>
    public static class HelpPolicy
    {
        public static bool TaskList(Difficulty d) => d != Difficulty.Lost;
        public static bool Marker(Difficulty d) => d == Difficulty.Viewer;
    }

    /// <summary>Somebody makes himself at home in a hiding place while nothing hunts him, and shows a sign of life now and then. After a while it is his (c2.95_occupied).</summary>
    public sealed class ClosetClock
    {
        /** the scene begins */ public const float Settles = 20f, /** the door opens */ Needed = 75f, AliveWindow = 30f; public const string Beat = "c2.95_occupied";
        public float Seconds { get; private set; } string spot;
        /// <param name="family">Layout.Anchor.Family: a place with a door, a lid or a curtain</param>
        public static bool Qualifies(string family) => HideKinds.Closed(family);
        /// <summary>Whether he goes his round in this scene: after the first hiding place of the night and before the engine. From then on he lies on his face in a doorway, and only if somebody has stood him up he goes on, until the house is put to bed. Never on the run through the boxes.</summary>
        public static bool Open(BeatOrder order, string beat, bool stoodUp)
        {
            int now = order.IndexOf(beat); int Nr(string id) => order.IndexOf(order.Resolve(id)); if (now < 0 || Nr("c2.05") < 0 || now == Nr("c2.22")) return false; return now > Nr("c2.05") && now < Nr("c3.07") || stoodUp && now >= Nr("c3.08") && now <= Nr("c4.06");
        }
        /// <summary>True once, on the frame the time is complete.</summary>
        public bool Tick(string hidingIn, bool qualifies, bool threat, float inputIdle, float dt)
        {
            if (hidingIn == null || !qualifies || threat || hidingIn != spot) { spot = hidingIn; Seconds = 0; return false; }
            if (inputIdle > AliveWindow) return false;
            float before = Seconds; Seconds += dt; return before < Needed && Seconds >= Needed;
        }
    }

    /// <summary>Which beats exist, in story order, and what comes next.</summary>
    public sealed class BeatOrder
    {
        readonly List<string> ids = new(); readonly Dictionary<string, int> index = new();
        public BeatOrder(IEnumerable<string> order) { foreach (var id in order) { if (index.ContainsKey(id)) throw new ArgumentException("beat id used twice: " + id); index[id] = ids.Count; ids.Add(id); } }
        public IReadOnlyList<string> Ids => ids; public int IndexOf(string id) => id != null && index.TryGetValue(id, out var i) ? i : -1;
        public bool Has(string id) => IndexOf(id) >= 0;
        /// <summary>Next main-line beat of the same night. Endings (end.*, ep.*) and optional beats (x.9y, and those with a letter behind the number) are only reached by name.</summary>
        public string After(string id) { for (int i = IndexOf(id) + 1; i > 0 && i < ids.Count; i++) if (MainLine(ids[i]) && SameNight(id, ids[i])) return ids[i]; return null; }
        /// <summary>The night for one and the night for two know nothing of each other.</summary>
        public static bool SameNight(string a, string b) => ForTwo(a) == ForTwo(b); static bool ForTwo(string id) => id.StartsWith("co", StringComparison.Ordinal);
        public bool IsBefore(string a, string b) { int x = IndexOf(a), y = IndexOf(b); return x >= 0 && y >= 0 && x < y; }
        public static bool MainLine(string id) => !id.StartsWith("end.", StringComparison.Ordinal) && !id.StartsWith("ep.", StringComparison.Ordinal) && !(id.Length > 3 && id.IndexOf('.') is var d && d > 0 && d + 1 < id.Length && id[d + 1] == '9') && !(Beats.Short(id) is { Length: > 5 } s && char.IsDigit(s[s.Length - 2]) && char.IsLetter(s[s.Length - 1]));
        /// <summary>Accepts "c1.07" for "c1.07_dinners_ready".</summary>
        public string Resolve(string idOrPrefix) { if (string.IsNullOrEmpty(idOrPrefix)) return null; if (Has(idOrPrefix)) return idOrPrefix; if (found.TryGetValue(idOrPrefix, out var known)) return known; string full = null; foreach (var i in ids) if (i.StartsWith(idOrPrefix + "_", StringComparison.Ordinal)) { full = i; break; } return found[idOrPrefix] = full; } /** asked every frame by some: each question costs once */ readonly Dictionary<string, string> found = new();
    }

    /// <summary>A side room, or two things nobody asked for: used, or seen for a while and passed. Only whoever had it in reach has passed it.</summary>
    public sealed class SideChance
    {
        /** seconds in reach before leaving it counts as passing it */ public const float Seen = 2f; public readonly string Id; readonly Func<bool> near, used; float seen; bool told;
        public SideChance(string id, Func<bool> near, Func<bool> used) { Id = id; this.near = near; this.used = used; }
        /// <summary>True once, when he takes it.</summary>
        public bool Tick(float dt) { if (told) return false; if (used()) return told = true; if (near()) seen += dt; return false; }
        /// <summary>The scene is over: true when he saw it and left it.</summary>
        public bool Passed() { if (told || seen < Seen) return false; return told = true; }
    }

    /// <summary>A second, deliberate push: the first one only gets a remark. Leaning on the door does not count twice.</summary>
    public sealed class PushTwice
    {
        public const float MinGap = 1.5f; public int Count { get; private set; } float last = -999f;
        public PushTwice(int already = 0) { Count = already; }
        /// <returns>0 ignored, 1 first push, 2 final push</returns>
        public int Push(float now) { if (now - last < MinGap) return 0; last = now; Count++; return Count >= 2 ? 2 : 1; }
    }
}
