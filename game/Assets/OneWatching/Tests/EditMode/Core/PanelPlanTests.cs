using System.Linq;
using NUnit.Framework;
namespace OneWatching.Tests
{
    /// <summary>The panels and the plan of the night: which circuits burn, whatever he does in whichever order.</summary>
    public class PanelPlanTests
    {
        [Test] public void WhatTheFriendRepairsWorksHereAsWell()
        {
            var p = new NightPanels(); int told = 0; string by = null; void On(string id, bool on, string who) { told++; by = who; } Ev.PanelChanged += On; try
            {
                p.Theirs(NightPanels.B, true, "c3.05", "partner"); Assert.IsTrue(p.On(NightPanels.B), "he saw the lamp of A, we did not"); Assert.AreEqual("partner", by); p.Theirs(NightPanels.B, true, "c3.05", "partner"); Assert.AreEqual(1, told, "twice is once");
                p.Theirs(NightPanels.ConsoleFuse, false, "c4.02", "partner"); Assert.IsFalse(p.On(NightPanels.ConsoleFuse)); Assert.AreEqual("partner", p.OffBy(NightPanels.ConsoleFuse)); Assert.IsTrue(NightPanels.Known("engine")); Assert.IsFalse(NightPanels.Known("nonsense"));
            }
            finally { Ev.PanelChanged -= On; }
        }
        const string Mall = @"{ ""version"": 2, ""rooms"": { ""hall"": { ""rect"": [0, 0, 20, 10], ""h"": 4 } }, ""walls"": [], ""windows"": {}, ""blocks"": {}, ""holes"": [], ""columns"": [], ""ramps"": {}, ""anchors"": {}, ""hide"": {}, ""pose"": {}, ""props"": [],
            ""doors"": { ""d_main"": { ""pos"": [5, 0, 10], ""axis"": ""x"", ""w"": 5, ""h"": 3, ""kind"": ""glass"", ""exterior"": true, ""shutter"": true, ""night"": { ""gap"": 0, ""why"": ""steel"", ""until"": null } } },
            ""circuits"": { ""shop_a"": { ""fed_by"": ""panel_bellamys (A)"", ""back"": ""c2.05"" }, ""shop_a_late"": { ""fed_by"": ""panel_bellamys (A)"", ""back"": ""c3.07"" }, ""shop_b"": { ""fed_by"": ""panel_arcade (B)"", ""back"": ""c2.07"" }, ""generator"": { ""fed_by"": ""engine, B"", ""back"": ""c3.07"" }, ""main"": { ""fed_by"": ""panel C (upstairs), engine (rest)"", ""back"": ""c3.08"" }, ""own"": { ""fed_by"": ""battery"", ""back"": null } },
            ""steps"": [ { ""id"": ""c1.09"", ""closed"": [""d_main""] }, { ""id"": ""c2.05"", ""closed"": [""d_main""] }, { ""id"": ""c2.07"", ""closed"": [""d_main""] }, { ""id"": ""c3.07"", ""closed"": [""d_main""] }, { ""id"": ""c3.08"", ""closed"": [""d_main""] }, { ""id"": ""c4.05"", ""closed"": [""d_main""] }, { ""id"": ""c5.07"", ""opens"": [""d_main""] } ] }";
        static (NightPanels p, NightPlan plan, Layout l) Night() { var l = Layout.Parse(Mall); var p = new NightPanels(); p.UseOrder(l); return (p, new NightPlan(l), l); }
        [Test] public void TheFirstWordSaysWhoFeedsACircuit()
        {
            var l = Layout.Parse(Mall); Assert.AreEqual(NightPanels.A, NightPanels.Feeder(l.Circuits["shop_a"])); Assert.AreEqual(NightPanels.Engine, NightPanels.Feeder(l.Circuits["generator"])); Assert.IsNull(NightPanels.Feeder(l.Circuits["main"]), "two of them: the plan knows"); Assert.IsNull(NightPanels.Feeder(l.Circuits["own"])); Assert.IsNull(NightPanels.Feeder(null));
        }
        [Test] public void AJumpFindsTheCurrentThePlanBroughtBack()
        {
            var (p, plan, _) = Night(); p.Fill(plan, "c2.05"); Assert.IsFalse(p.On(NightPanels.A), "this is the beat in which he repairs it"); p.Fill(plan, "c2.07"); Assert.IsTrue(p.On(NightPanels.A)); Assert.IsFalse(p.On(NightPanels.B)); p.Fill(plan, "c4.05_flaschback"); Assert.IsTrue(p.On(NightPanels.B)); Assert.IsTrue(p.On(NightPanels.Engine)); p.Fill(plan, "nowhere"); p.Fill(null, "c4.05");
        }
        [Test] public void WhatAHandSwitchedOffStaysOff() { var (p, plan, _) = Night(); p.Fill(plan, "c3.08"); p.Undo(NightPanels.A, "c3.08", "peeky"); p.Fill(plan, "c4.05"); Assert.IsFalse(p.On(NightPanels.A)); Assert.IsTrue(p.On(NightPanels.B)); }
        [Test] public void ACircuitFollowsItsPanelAndNotTheClock()
        {
            var (p, plan, l) = Night(); bool? F(string c, string beat, bool after = false) => p.Feeds(l.Circuits[c], plan, beat, after); Assert.IsFalse(F("shop_a", "c4.05"), "nobody repaired it"); Assert.IsTrue(p.Work(NightPanels.A, "c1.09")); Assert.IsTrue(F("shop_a", "c1.09"), "early is early"); Assert.IsFalse(F("shop_a_late", "c2.05"), "this one waits for its beat"); Assert.IsTrue(F("shop_a_late", "c3.08")); Assert.IsTrue(F("shop_a_late", "c3.07", true));
            p.Undo(NightPanels.A, "c4.05", "peeky"); Assert.IsFalse(F("shop_a", "c4.05")); Assert.IsNull(F("main", "c4.05")); Assert.IsNull(F("own", "c4.05")); Assert.IsNull(F("shop_a", "c1.04"), "by day everything burns");
        }
        [Test] public void InEveryMallAFullNightIsLitAsThePlanSays()
        {
            foreach (var (n, l) in Malls.Night)
            {
                var plan = new NightPlan(l); foreach (var s in l.Steps) { if (!plan.IsNight(s.Id)) continue; var p = new NightPanels(); p.UseOrder(l); p.Fill(plan, s.Id); foreach (var c in l.Circuits.Values) if (p.Feeds(c, plan, s.Id) is { } on) Assert.AreEqual(plan.Live(c.Id, s.Id), on, $"{n} {s.Id} {c.Id}"); }
                Assert.Greater(l.Circuits.Values.Count(c => NightPanels.Feeder(c) != null), 3, n);
            }
        }
    }
}
