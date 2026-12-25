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

    /// <summary>Ending 2: four minutes in one closed hiding place, no threat, and a sign of life every minute.</summary>
    public sealed class ClosetClock
    {
        public const float Needed = 240f, AliveWindow = 60f;
        public float Seconds { get; private set; } string spot;
        public static bool Qualifies(string hideKind) => hideKind is "curtain" or "stall" or "locker" or "wardrobe" or "booth" or "fridge";
        /// <summary>True once, on the frame the four minutes are complete.</summary>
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
        /// <summary>Next main-line beat. Endings (end.*, ep.*) and optional beats (x.9y) are only reached by name.</summary>
        public string After(string id) { for (int i = IndexOf(id) + 1; i > 0 && i < ids.Count; i++) if (MainLine(ids[i])) return ids[i]; return null; }
        public bool IsBefore(string a, string b) { int x = IndexOf(a), y = IndexOf(b); return x >= 0 && y >= 0 && x < y; }
        public static bool MainLine(string id) => !id.StartsWith("end.", StringComparison.Ordinal) && !id.StartsWith("ep.", StringComparison.Ordinal) && !(id.Length > 3 && id.IndexOf('.') is var d && d > 0 && d + 1 < id.Length && id[d + 1] == '9');
        /// <summary>Accepts "c1.07" for "c1.07_dinners_ready".</summary>
        public string Resolve(string idOrPrefix) { if (string.IsNullOrEmpty(idOrPrefix)) return null; if (Has(idOrPrefix)) return idOrPrefix; foreach (var i in ids) if (i.StartsWith(idOrPrefix + "_", StringComparison.Ordinal)) return i; return null; }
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
