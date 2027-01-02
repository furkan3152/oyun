using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    public class NightJobsTests
    {
        static EngineJob Ready() { var e = new EngineJob(); e.Pour(99f); e.Valve(); return e; }
        static EngineJob.Tell Hold(EngineJob e, float seconds, Difficulty d, bool again = false) { var last = EngineJob.Tell.None; for (float t = 0; t < seconds; t += .05f) { var x = e.Tick(true, d, again, .05f); if (x is EngineJob.Tell.Runs or EngineJob.Tell.Coughs) return x; if (x != EngineJob.Tell.None) last = x; } return last; }

        [Test] public void FuelThenPressureThenStarter()
        {
            var e = new EngineJob(); Assert.AreEqual(EngineJob.Lacks.Fuel, e.Wants); Assert.IsFalse(e.Valve(), "an empty pipe has no pressure"); Assert.IsFalse(e.Pour(2f)); Assert.AreEqual(.4f, e.Fuel, 1e-4f, "what is in stays in"); Assert.IsTrue(e.Pour(4f)); Assert.AreEqual(EngineJob.Lacks.Pressure, e.Wants);
            Assert.AreEqual(EngineJob.Tell.None, Hold(e, 10f, Difficulty.Creator)); Assert.IsFalse(e.Running); e.Valve(); Assert.AreEqual(EngineJob.Lacks.Nothing, e.Wants); Assert.AreEqual(EngineJob.Tell.Runs, Hold(e, 7f, Difficulty.Creator)); Assert.IsTrue(e.Running);
        }
        [TestCase(Difficulty.Viewer, 4f)] [TestCase(Difficulty.Creator, 6f)] [TestCase(Difficulty.Lost, 8f)] public void HowLongHeHolds(Difficulty d, float seconds) { var e = Ready(); Assert.AreEqual(EngineJob.Tell.Cranks, Hold(e, seconds - .2f, d)); Assert.IsFalse(e.Running); Assert.AreEqual(EngineJob.Tell.Runs, Hold(e, .5f, d)); }
        [Test] public void LettingGoCostsOnlyTheStarter()
        {
            var e = Ready(); Hold(e, 3f, Difficulty.Creator); Assert.Greater(e.Share(Difficulty.Creator), .4f); Assert.AreEqual(EngineJob.Tell.LetGo, e.Tick(false, Difficulty.Creator, false, .05f)); Assert.AreEqual(0f, e.Share(Difficulty.Creator)); Assert.AreEqual(1f, e.Fuel); Assert.AreEqual(1f, e.Pressure, 1e-3f); Assert.AreEqual(EngineJob.Tell.None, e.Tick(false, Difficulty.Creator, false, .05f), "said once");
            for (int i = 0; i < 80; i++) e.Tick(false, Difficulty.Creator, false, 1f); Assert.AreEqual(EngineJob.Lacks.Nothing, e.Wants); for (int i = 0; i < 20; i++) e.Tick(false, Difficulty.Creator, false, 1f); Assert.AreEqual(EngineJob.Lacks.Pressure, e.Wants, "it bleeds slowly"); Assert.AreEqual(1f, e.Fuel);
        }
        [Test] public void OnLostSomebodyTurnsTheValveOnce()
        {
            var e = Ready(); Hold(e, 1f, Difficulty.Lost); e.Tick(false, Difficulty.Lost, false, .05f); Assert.AreEqual(.75f, e.Pressure, .01f); Assert.AreEqual(EngineJob.Lacks.Pressure, e.Wants); e.Valve(); Hold(e, 1f, Difficulty.Lost); e.Tick(false, Difficulty.Lost, false, .05f); Assert.AreEqual(EngineJob.Lacks.Nothing, e.Wants, "only after the first try");
        }
        [Test] public void TheSecondNightWantsTwoTries() { var e = Ready(); Assert.AreEqual(EngineJob.Tell.Coughs, Hold(e, 7f, Difficulty.Creator, true)); Assert.IsFalse(e.Running); Assert.AreEqual(EngineJob.Tell.Runs, Hold(e, 7f, Difficulty.Creator, true)); }
        [Test] public void OnLostEightSecondsAreEnoughInEveryNight() { var e = Ready(); Assert.AreEqual(EngineJob.Tell.Runs, Hold(e, 9f, Difficulty.Lost, true)); }
        [Test] public void ThePorcelainHandHoldsIt() { var e = Ready(); e.Wedged = true; var t = EngineJob.Tell.None; for (int i = 0; i < 140 && t != EngineJob.Tell.Runs; i++) t = e.Tick(false, Difficulty.Creator, false, .05f); Assert.AreEqual(EngineJob.Tell.Runs, t); Assert.IsFalse(e.Wedged); var back = SaveJson.Parse<EngineJob>(SaveJson.Text(e)); Assert.IsTrue(back.Running); Assert.AreEqual(1f, back.Fuel); }

        [Test] public void WhatRanDryIsBledFirst()
        {
            var e = new EngineJob(); e.RanDry(); Assert.AreEqual(EngineJob.Lacks.Fuel, e.Wants); Assert.IsFalse(e.Pump(1f), "nothing to pump"); e.Pour(99f); Assert.AreEqual(EngineJob.Lacks.Bleeding, e.Wants); Assert.IsFalse(e.Valve()); Assert.AreEqual(EngineJob.Tell.None, Hold(e, 10f, Difficulty.Creator));
            Assert.IsFalse(e.Pump(EngineJob.Strokes * EngineJob.Stroke * .5f)); float half = e.Air; Hold(e, 2f, Difficulty.Creator); Assert.AreEqual(half, e.Air, "in halves"); var back = SaveJson.Parse<EngineJob>(SaveJson.Text(e)); Assert.AreEqual(half, back.Air, 1e-4f);
            bool clear = false; for (int i = 0; i < 400 && !clear; i++) clear = e.Pump(.02f); Assert.IsTrue(clear); Assert.AreEqual(EngineJob.Lacks.Pressure, e.Wants); Assert.IsTrue(e.Valve()); e.RanDry(); Assert.AreEqual(0f, e.Air, "never again under pressure"); Assert.AreEqual(EngineJob.Tell.Runs, Hold(e, 7f, Difficulty.Creator));
            var two = new EngineJob(); two.RanDry(); var other = new EngineJob(); other.Pour(99f); two.Join(other); Assert.AreEqual(0f, two.Air, "done by either is done"); Assert.AreEqual(0f, SaveJson.Parse<EngineJob>("{\"Fuel\":1.0,\"Pressure\":0.0}").Air, "an older save has no air in it");
        }

        static ConsoleSections Four() => ConsoleSections.Of(new[] { "WEST", "EAST", "UPPER", "BELOW", "WEST", null }, "UPPER");
        [Test] public void TheConsoleCarriesTwo()
        {
            var s = Four(); Assert.AreEqual(4, s.All.Count); Assert.AreEqual(ConsoleSections.Tell.On, s.Press("WEST")); Assert.AreEqual(ConsoleSections.Tell.On, s.Press("UPPER")); Assert.AreEqual(ConsoleSections.Tell.TooMuch, s.Press("EAST")); CollectionAssert.AreEqual(new[] { "WEST", "UPPER" }, s.Chosen);
            var up = new List<string>(); for (int i = 0; i < 20; i++) up.AddRange(s.Tick(1f)); CollectionAssert.AreEqual(new[] { "WEST" }, up, "upstairs takes a while"); Assert.IsTrue(s.Lit("WEST")); Assert.IsFalse(s.Lit("UPPER")); Assert.That(s.Percent, Is.InRange(50, 60)); for (int i = 0; i < 240; i++) up.AddRange(s.Tick(1f)); Assert.AreEqual(2, up.Count); Assert.AreEqual(100, s.Percent);
            Assert.AreEqual(ConsoleSections.Tell.Off, s.Press("WEST")); Assert.AreEqual(ConsoleSections.Tell.On, s.Press("EAST")); Assert.IsFalse(s.Lit("EAST")); Assert.AreEqual(ConsoleSections.Tell.Dead, s.Press("NORTH"));
        }
        [Test] public void OneOfHisTwoGoesDarkAndComesBackElsewhere()
        {
            var s = Four(); Assert.IsNull(s.Fault()); s.Press("WEST"); s.Press("BELOW"); s.Finish(); Assert.AreEqual("BELOW", s.Fault("WEST")); Assert.IsTrue(s.Dead("BELOW")); Assert.AreEqual(ConsoleSections.Tell.Dead, s.Press("BELOW"), "not from up here"); s = SaveJson.Parse<ConsoleSections>(SaveJson.Text(s)); Assert.AreEqual(4, s.All.Count); Assert.IsTrue(s.Lit("WEST")); Assert.IsFalse(s.Lit("BELOW")); Assert.IsFalse(s.Mend("EAST")); Assert.IsTrue(s.Mend("BELOW")); Assert.IsTrue(s.Lit("BELOW"));
        }
        [Test] public void TheNamesComeFromTheCameras() { var l = new Layout(); foreach (var (id, c) in new[] { ("a", "BELOW"), ("b", "WEST"), ("c", null), ("d", "WEST"), ("e", "UPPER") }) l.Cameras[id] = new Layout.CameraDef { Id = id, Console = c }; CollectionAssert.AreEqual(new[] { "WEST", "UPPER", "BELOW" }, ConsoleSections.Names(l)); }

        [Test] public void BetweenTheReelsItIsDark()
        {
            foreach (var d in new[] { Difficulty.Viewer, Difficulty.Creator, Difficulty.Lost }) { var r = new ReelClock(d); float bright = 0, dark = 0; while (r.Reels < 2) { r.Tick(.05f); if (r.Dark) dark += .05f; else bright += .05f; } Assert.AreEqual(ReelClock.DarkFor(d), dark, .15f); Assert.Greater(bright, 20f); }
            Assert.Less(ReelClock.DarkFor(Difficulty.Viewer), ReelClock.DarkFor(Difficulty.Lost)); var late = new ReelClock(Difficulty.Creator); while (late.Reels < 20) late.Tick(.05f); while (late.Dark) late.Tick(.05f); Assert.AreEqual(ReelClock.Least, late.Left, .06f, "it never goes dark for good");
        }
        [Test] public void TheCartWaitsOneDoorFurther()
        {
            var c = new CartWaits(3); Assert.IsFalse(c.Tick(30f, false), "he has not met it yet"); c.Tick(5f, true); Assert.IsFalse(c.Tick(20f, true), "not before his eyes"); Assert.IsTrue(c.Tick(20f, false)); Assert.AreEqual(1, c.At); Assert.IsFalse(c.Tick(20f, false)); c.Tick(5f, true); c.Tick(20f, false); Assert.AreEqual(2, c.At); c.Tick(5f, true); Assert.IsFalse(c.Tick(20f, false), "the last place"); var u = new CartWaits(2) { Used = true }; u.Tick(1f, true); Assert.IsFalse(u.Tick(30f, false));
        }
        [Test] public void TheChainGoesInHalves() { Assert.AreEqual(.4f, HoistRule.Next(0f, 2.6f)); Assert.AreEqual(.4f, HoistRule.Next(.2f, 2.6f)); Assert.AreEqual(1.1f, HoistRule.Next(.4f, 2.6f)); Assert.IsNull(HoistRule.Next(1.1f, 2.6f)); Assert.IsNull(HoistRule.Next(.98f, 1f)); }

        static Layout Mall()
        {
            var l = new Layout(); void Door(string id, string kind, string until = null, bool ext = false, bool chain = false) => l.Doors[id] = new Layout.DoorDef { Id = id, Kind = kind, H = 3f, Exterior = ext, HasShutter = ext, ChainHoist = chain, Night = new Layout.NightDoor { Gap = 0f, Until = until } }; Door("d_main", "shutter", null, true); Door("d_toys", "shutter", "c2.04"); Door("d_volt", "shutter", "c4.02"); Door("d_dock", "shutter", "c3.21", false, true); Door("d_wc", "metal"); Door("d_low", "shutter"); Door("d_play", "shutter"); l.Doors["d_play"].Night.Why = "stuck, DON'T FORCE IT";
            foreach (var id in new[] { "c1.09", "c1.12", "c2.04", "c2.05", "c4.02", "c5.01" }) l.Steps.Add(new Layout.Step { Id = id, Closed = id == "c1.09" ? new string[0] : new[] { "d_main" }, Lowered = id == "c5.01" ? new[] { "d_low" } : new string[0], Opens = new string[0], Folded = new string[0] }); return l;
        }
        [Test] public void WhichGrillesTheHandleTurns()
        {
            var l = Mall(); var p = new NightPlan(l); Assert.IsTrue(p.IsNight("c1.12")); Assert.IsFalse(HandleRule.WorkBegins(p, "c1.12")); Assert.IsTrue(HandleRule.WorkBegins(p, "c2.04")); Assert.IsTrue(HandleRule.WorkBegins(p, "co2.05_take_turns")); Assert.IsFalse(HandleRule.WorkBegins(p, "co1.01_in_the_car")); Assert.IsFalse(HandleRule.WorkBegins(new NightPlan(new Layout()), "c2.04"), "a mall without steps has no such work"); bool May(string d, string beat) => HandleRule.Turns(l.Doors[d], p, beat); Assert.IsFalse(May("d_toys", "c1.09"), "by day they belong to the shops"); Assert.IsTrue(May("d_toys", "c2.04")); Assert.IsFalse(May("d_volt", "c2.05"), "a timer holds it"); Assert.IsTrue(May("d_volt", "c4.02"));
            Assert.IsFalse(May("d_main", "c2.04")); Assert.IsFalse(May("d_dock", "c5.01")); Assert.IsFalse(May("d_play", "c2.05")); Assert.IsFalse(May("d_wc", "c5.01")); Assert.IsFalse(May("d_low", "c5.01"), "that one is lifted"); Assert.IsTrue(May("d_low", "c2.05")); Assert.IsFalse(HandleRule.Turns(null, p, "c2.05")); Assert.IsTrue(HandleRule.Up(.1f)); Assert.IsFalse(HandleRule.Up(.9f), "what winds up winds down as well");
        }

        [Test] public void EachSeesHisOwnPrompt() { Assert.IsTrue(StorySpot.For(null, true, CoopRole.Zoe)); Assert.IsTrue(StorySpot.For(CoopRole.Zoe, true, CoopRole.Zoe)); Assert.IsFalse(StorySpot.For(CoopRole.Zoe, true, CoopRole.Danny)); Assert.IsTrue(StorySpot.For(CoopRole.Zoe, false, CoopRole.Danny), "alone he does both"); }
        /// <summary>"Tell her" has no place. In third person its point is two and a half metres before the camera, in a cabin that is behind the partition.</summary>
        [Test] public void NothingStandsBetweenHimAndAWordHeCanSay()
        {
            var wall = new GameObject("partition"); try { var c = wall.AddComponent<BoxCollider>(); Assert.IsTrue(new StorySpot("tell", () => Vector3.zero, null) { Anywhere = true }.Owns(c)); Assert.IsFalse(new StorySpot("mug", () => Vector3.zero, null).Owns(c), "a thing behind a wall stays behind it"); } finally { UnityEngine.Object.DestroyImmediate(wall); }
        }
        [Test] public void HeMayTurnHisHeadButNotWalkOff() { Assert.IsTrue(StorySpot.Reach(new Vector3(0, 1.6f, 0), new Vector3(0, 1.2f, 2.3f), 2.2f)); Assert.IsFalse(StorySpot.Reach(new Vector3(0, 1.6f, 0), new Vector3(0, 1.2f, 3.2f), 2.2f)); }

        /// <summary>A line that is missing shows its id on the screen.</summary>
        [Test] public void EveryPlateHasItsLine()
        {
            string root = Path.Combine(Application.dataPath, "OneWatching"), lines = Path.Combine(Application.streamingAssetsPath, "lines"); var have = new HashSet<string>(); foreach (var f in Directory.GetFiles(lines, "*.json")) foreach (var p in JObject.Parse(File.ReadAllText(f)).Properties()) have.Add(p.Name); var missing = new List<string>();
            foreach (var f in Directory.GetFiles(Path.Combine(root, "Story/Night"), "*.cs").Concat(Directory.GetFiles(Path.Combine(root, "Minigames"), "*.cs", SearchOption.AllDirectories)).Concat(Directory.GetFiles(Path.Combine(root, "UI"), "*.cs", SearchOption.AllDirectories).Where(x => x.Contains("Phone"))))
                foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(File.ReadAllText(f), "\"((?:th|ui_phone|ui_posted|mg_hint)_[a-z0-9_]*[a-z0-9])\"")) if (!have.Contains(m.Groups[1].Value) && !Directory.EnumerateFiles(Path.Combine(Application.dataPath, "Art/UI"), m.Groups[1].Value + ".*").Any()) missing.Add(m.Groups[1].Value);
            CollectionAssert.IsEmpty(missing.Distinct());
        }
    }
}
