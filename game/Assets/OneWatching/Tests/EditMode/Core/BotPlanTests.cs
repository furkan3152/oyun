using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>The five ways the unattended player behaves, held against the file that decides the ending.</summary>
    public class BotPlanTests
    {
        static EndingBook Book() => EndingBook.Parse(File.ReadAllText(Path.Combine(Application.streamingAssetsPath, "endings.json")));
        /// <summary>What a night in which everything works counts for this behaviour. lost: so many of his clips, or of the people he went back for, do not come off.</summary>
        static string End(EndingBook b, BotPlan p, int lost)
        {
            var n = new NightCounters(b); void Take(string counter, IEnumerable<string> beats) { foreach (var x in beats) Assert.IsTrue(n.Once(counter, x), counter + " " + x); }
            Take(NightCounters.Answers, p.Answers ? b.Counts[NightCounters.Answers].Take(11 - lost) : new[] { "c1.07", "c3.01", "c4.01" }); /* the call he picks up, and two messages that play by themselves */ if (p.Films) Take(NightCounters.Clips, b.Counts[NightCounters.Clips].Where(x => x != "c3.06").Skip(lost));
            Take(NightCounters.Refusals, p.Wants("tape_tap") ? new[] { "c3.04", "c3.10" } : new[] { "c3.10" }); if (p.Wants("cap")) Take(NightCounters.Returns, new[] { "c1.02", "c3.05", "c3.08", "c3.10" }.Skip(lost));
            bool doll = p.Wants("take_doll"), stands = false, breathes = false, hand = false; string text = ""; object V(string name) => b.Counts.ContainsKey(name) ? n.Count(name) : name switch { "doll_in_bag" => doll, "night_text" => text, "plinth_seconds" => stands ? 30 : 0, "plinth_input" => breathes, "hand_taken" => hand, _ => null };
            text = b.NightText("c4.10", V); if (b.Offered(Endings.NumberEight, V)) { stands = p.OnEight != "leaves"; breathes = p.OnEight == "stays"; } if (b.Resolve("c5.05", V) is { } a) return a.Id; hand = p.Wants("peeky_hand"); return (b.Resolve("c5.06", V) ?? b.Resolve("c5.07", V)).Id;
        }
        [Test] public void EveryEndingHasAPlanAndThePlanLeadsThere()
        {
            var b = Book(); CollectionAssert.AreEquivalent(b.Endings.Select(e => e.Id), BotPlan.All.Select(p => p.Ending)); foreach (var p in BotPlan.All) for (int lost = 0; lost <= 1; lost++) Assert.AreEqual(p.Ending, End(b, p, lost), $"{p.Name}, {lost} lost");
        }
        [Test] public void AWrongNameIsAnError() { Assert.IsNull(BotPlan.Of(null)); Assert.AreEqual("eight", BotPlan.Of("Eight").Name); Assert.Throws<ArgumentException>(() => BotPlan.Of("dinner")); }
        [Test] public void EveryDeathIsOwedInItsOwnScenesOnly()
        {
            var l = Malls.All.Select(m => m.l).LastOrDefault(x => x.Deaths.Count > 0); if (l == null) Assert.Ignore("a mall without the list of deaths; name the other one in OW_LAYOUT_NEXT"); var ids = l.Deaths.ConvertAll(d => d.Id); Assert.AreEqual(8, ids.Count); var all = new BotDeaths("", ids); Assert.AreEqual(8, all.Missing.Count);
            foreach (var d in l.Deaths) foreach (var beat in d.Beats) { string room = d.Rooms.Length > 0 ? d.Rooms[0] : "atrium"; Assert.AreEqual(d.Id, all.Due(l, room, beat), beat); } Assert.IsNull(all.Due(l, "atrium", "c2.05_x"), "he learns there"); Assert.IsNull(all.Due(l, "cinema", "c2.09"), "the front row belongs to another night");
            all.Seen("6"); Assert.IsNull(all.Due(l, "home_floor", "c4.21_bed")); var two = new BotDeaths("3,7", ids); CollectionAssert.AreEquivalent(new[] { "3", "7" }, two.Missing); two.Seen("3"); two.Seen("7"); Assert.IsFalse(two.Open); Assert.Throws<ArgumentException>(() => new BotDeaths("9", ids));
        }
    }
}
