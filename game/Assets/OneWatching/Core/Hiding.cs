using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;
namespace OneWatching
{
    /// <summary>What he does about a hiding place he comes near. Each stage has a sign before it costs anything.</summary>
    public enum HideHabit { /** looks somewhere else */ Elsewhere, /** touches it from outside, one small thing is different, three hummed notes */ Touches, /** looks into this kind first, slowly: there is time to leave */ LooksFirst }

    public static class HideKinds
    {
        public const string Cover = "cover", Pose = "pose";
        /// <summary>What he remembers a place as. layout.json says it; this is for a layout from before the families.</summary>
        public static string Family(string kind) => kind switch { "castle" or "crate" => "box", "fridge" => "deaf", "wardrobe" => "rail", _ => kind };
        /// <summary>Places with a door or a lid of their own: sitting in one for minutes can end the story.</summary>
        public static bool Closed(string family) => family is "booth" or "curtain" or "box" or "stall" or "locker" or "deaf";
    }

    /// <summary>He learns kinds, not places. Only hiding with a hunter near counts. Saved with the checkpoint, so a death takes back what he learned since.</summary>
    [JsonObject(MemberSerialization.OptIn)]
    public sealed class HideMemory
    {
        [JsonProperty] readonly Dictionary<string, int> step = new(), uses = new(); [JsonProperty] string last; [JsonProperty] readonly List<string> places = new();
        /// <summary>The very places, the latest first. He does not learn from them; the televisions of c4.02 show them.</summary>
        public IReadOnlyList<string> Places => places;
        /// <summary>The player hid with a hunter near. Returns what he does about it this time. Every other kind goes one step back.</summary>
        public HideHabit Used(string family, string place = null)
        {
            if (place != null) { places.Remove(place); places.Insert(0, place); if (places.Count > 8) places.RemoveAt(8); }
            foreach (var k in new List<string>(step.Keys)) if (k != family) step[k] = Math.Max(0, step[k] - 1);
            step.TryGetValue(family, out int n); step[family] = Math.Min(3, n + 1); uses[family] = Uses(family) + 1; last = family; return Habit(family);
        }
        /// <summary>What he does now about this kind.</summary>
        public HideHabit Habit(string family) => family == null || !step.TryGetValue(family, out int n) || n < 2 ? HideHabit.Elsewhere : n == 2 ? HideHabit.Touches : HideHabit.LooksFirst;
        /// <summary>The kind he opens first wherever he searches, or null.</summary>
        public string First { get { foreach (var (k, n) in step) if (n >= 3) return k; return null; } }
        public int Uses(string family) => family != null && uses.TryGetValue(family, out int n) ? n : 0;
        /// <summary>The kind used most tonight, when it was used often enough: this one is taken in c4.21. Among equals the latest.</summary>
        public string Favourite(int atLeast = 2) { string best = null; int m = Math.Max(1, atLeast) - 1; foreach (var (k, n) in uses) if (n > m || (n == m && best != null && k == last)) { m = n; best = k; } return best; }
    }

    /// <summary>His favourite hiding place stands in the furniture shop as well, and somebody is in it (c4.21). One place there for every kind. A place the layout does not have is no twin: then nobody sits anywhere.</summary>
    public static class HideTwins
    {
        /// <summary>Never this one: it is a way.</summary>
        public const string Way = "hide_closet_14";
        /** for a layout that does not name them (key "twins": what he remembers -> place) */ static readonly Dictionary<string, string> at = new() { ["rack"] = "hide_coats_19", ["rail"] = "hide_wardrobe_3", ["curtain"] = "hide_shower", ["under"] = "hide_bed_14", ["box"] = "hide_garden", ["locker"] = "hide_wardrobe_3", ["ballpit"] = "hide_kids_tent", ["booth"] = "hide_home_seats", ["row"] = "hide_home_seats", ["sheet"] = "hide_flatpack", ["deaf"] = "hide_home_hamper", [HideKinds.Cover] = "hide_isle", [HideKinds.Pose] = "pose_home" };
        /// <summary>The place, or null when he had no favourite (used at least twice with a hunter near). The stall has none: there the bathroom door says OCCUPIED (Favourite == "stall").</summary>
        public static string Of(HideMemory memory, Layout layout) => At(memory, layout)?.Id;
        /// <summary>The same with its position. Some twins are cover (behind the seats, behind flat boxes); those are in Layout.Cover, not in Layout.Hide.</summary>
        public static Layout.Anchor At(HideMemory memory, Layout layout) => memory != null && layout != null && memory.Favourite() is { } f ? For(f, layout) : null;
        /// <summary>The twin of a kind in this mall, or null.</summary>
        public static Layout.Anchor For(string family, Layout layout) => family != null && (layout.Twins.TryGetValue(family, out var id) || at.TryGetValue(family, out id)) && id != Way && (layout.TryGet(id, out var a) || layout.Cover.TryGetValue(id, out a)) ? a : null;
        public static IEnumerable<string> Families => at.Keys;
    }

    /// <summary>What is in and on the hiding places right now. Not saved: the Setup of a beat puts it there again.</summary>
    public static class HidePlaces
    {
        static readonly Dictionary<string, string> taken = new(); static readonly HashSet<string> marked = new(); static readonly Dictionary<string, Vector3> moved = new();
        /// <summary>He has shifted it with himself inside: so far from where the plan has it. It stays there until everything goes back to the start.</summary>
        public static void Move(string id, Vector3 by) { if (id == null || MovedBy(id) == by) return; moved[id] = by; Version++; } /** goes up whenever one of them moves or all of them go back */ public static int Version { get; private set; } public static Vector3 MovedBy(string id) => id != null && moved.TryGetValue(id, out var v) ? v : Vector3.zero; /** where it stands now */ public static Vector3 At(Layout.Anchor a) => a.Pos + MovedBy(a.Id);
        /// <summary>Somebody sits in there: no prompt, nobody opens it. who: a figure id, "peeky", "danny", "zoe".</summary>
        public static void Occupy(string id, string who) { if (id == null || By(id) == who) return; taken[id] = who; Ev.HidePlaceChanged?.Invoke(id); }
        public static void Free(string id) { if (id != null && taken.Remove(id)) Ev.HidePlaceChanged?.Invoke(id); }
        public static string By(string id) => id != null && taken.TryGetValue(id, out var w) ? w : null;
        /// <summary>The card OCCUPIED hangs outside. Such a place is outside all rules: he never looks into it, and it never counts.</summary>
        public static void Mark(string id, bool on = true) { if (id != null && (on ? marked.Add(id) : marked.Remove(id))) Ev.HidePlaceChanged?.Invoke(id); }
        public static bool Marked(string id) => id != null && marked.Contains(id); public static bool IsFree(string id) => By(id) == null;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] public static void Clear() { taken.Clear(); marked.Clear(); moved.Clear(); Version++; }
    }
}
