using System;
using System.Collections.Generic;
using System.Linq;
namespace OneWatching
{
    /// <summary>How the unattended player behaves tonight (-plan morning|redlight|hand|viral|eight). A plan never sets a flag or a counter: it answers or does not, films or does not, bends down for things or walks past them, and the night draws its own conclusion.</summary>
    public sealed class BotPlan
    {
        public string Name { get; private set; } /** the ending it must lead to */ public string Ending { get; private set; }
        /** he answers his mother */ public bool Answers { get; private set; } /** he films what can be filmed */ public bool Films { get; private set; }
        /// <summary>What he does on number eight when the light is out: "" stands and waits, "stays" stands and breathes, "leaves" steps down.</summary>
        public string OnEight { get; private set; } = "";
        /** inside the yellow head he stops dancing */ public bool StandsStill { get; private set; }
        /// <summary>Ids of what he uses when he comes by, whatever the story wants of him at the moment.</summary>
        public IReadOnlyList<string> Takes { get; private set; } = Array.Empty<string>();
        /** for two, each on his own machine: what he does where the night asks who sits. "sit", "wind", "letters" */ public string OnRoof { get; private set; } = ""; /** he takes the hand up there, and keeps it as far as the doors */ public bool HoldsOn { get; private set; } /** whoever is outside gets into the car and drives */ public bool Drives { get; private set; } /** an ending of the night for two, "" for the five */ public bool ForTwo => OnRoof != "";
        BotPlan() { }

        static readonly string[] care = { "cap", "lost_found", "squeeze_doll", "take_doll", "echo_waits", "echo_waits_2", "light_candle_n", "light_candle_2", "no_3", "daffodil_take", "daffodil_lay", "peeky_hand" }, stubborn = { "tape_tap", "tape_ask" };
        static readonly BotPlan[] all =
        {
            new() { Name = "morning", Ending = Endings.Morning, Answers = true },
            new() { Name = "redlight", Ending = Endings.RedLight },
            new() { Name = "hand", Ending = Endings.TakeHisHand, Takes = care, StandsStill = true },
            new() { Name = "viral", Ending = Endings.Viral, Films = true, OnEight = "leaves", Takes = stubborn },
            new() { Name = "eight", Ending = Endings.NumberEight, OnEight = "stays" },
        };
        /// <summary>The night for two. Both machines run a plan of the same ending; without one Danny sits and Zoe winds. "-plan two" on both, or "two" and "two_winds" when they shall change places.</summary>
        static readonly BotPlan[] pair =
        {
            new() { Name = "two", Ending = "end.co_two", OnRoof = "role" }, new() { Name = "two_sits", Ending = "end.co_two", OnRoof = "sit" }, new() { Name = "two_winds", Ending = "end.co_two", OnRoof = "wind" },
            new() { Name = "one_car", Ending = "end.co_one", OnRoof = "role", Drives = true }, new() { Name = "one_hand", Ending = "end.co_one", OnRoof = "role", HoldsOn = true }, new() { Name = "none", Ending = "end.co_none", OnRoof = "letters" },
        };
        public static IEnumerable<BotPlan> All => all; public static IEnumerable<BotPlan> ForPair => pair; /** the one of this program, or null */ public static BotPlan Tonight { get { if (G.Game?.Cmd is not { Autoplay: true } a) return null; if (tonight == null || tonight.Name != (a.Str("plan") ?? "")) tonight = Of(a.Str("plan")); return tonight; } } static BotPlan tonight;
        /// <summary>Null for no name; a name nobody knows is an error, not a night without a plan.</summary>
        public static BotPlan Of(string name) => string.IsNullOrEmpty(name) ? null : all.Concat(pair).FirstOrDefault(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase)) ?? throw new ArgumentException($"-plan '{name}': there is only {string.Join(", ", all.Concat(pair).Select(p => p.Name))}");
        public bool Wants(string id) => id != null && Takes.Contains(id);
    }

    /// <summary>-die, or -die "3,7": he gets caught once in every way that is still missing, in the scenes the list of the building names for it, and afterwards plays on properly. First by behaving badly; when nobody comes for that, the bot falls by itself and says so in the log.</summary>
    public sealed class BotDeaths
    {
        /** seconds of the scene before he gets careless, and how long somebody has to catch him */ public const float After = 10f, Patience = 50f;
        readonly List<string> missing = new(); public IReadOnlyList<string> Missing => missing; public bool Open => missing.Count > 0;
        public BotDeaths(string list, IEnumerable<string> known) { var want = (list ?? "").Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries); foreach (var id in known) if (want.Length == 0 || want.Contains(id)) missing.Add(id); foreach (var w in want) if (!missing.Contains(w)) throw new ArgumentException($"-die '{w}': the building knows no such death"); }
        /// <summary>The death he owes here, or null. Only where the building names this scene: a death in a room he merely crosses would be a different one.</summary>
        public string Due(Layout l, string room, string beat)
        {
            if (!Open || l == null || DeathPlan.Learns(l, beat) || DeathPlan.Of(l, room, beat) is not { } id || !missing.Contains(id)) return null; string at = Beats.Short(beat);
            foreach (var d in l.Deaths) if (d.Id == id) return Array.IndexOf(d.Beats, at) >= 0 ? id : null; return null;
        }
        /** it has been seen */ public void Seen(string id) => missing.Remove(id);
        /// <summary>Who does it when nobody has: the figures in their store, him everywhere else.</summary>
        public static string Cause(string id) => id == "4" ? "mannequin" : "peeky";
    }
}
