using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    public class StoryOrderTests
    {
        static BeatOrder Order() => new(new[] { "c0.01_a", "c0.02_b", "c1.01_c", "c1.90_extra", "end.1_dinner", "ep.1_after" });
        [Test] public void TheTwoNightsDoNotMeet()
        {
            var o = new BeatOrder(new[] { "c5.07_the_door", "co1.01_in_the_car", "co1.01b_side", "co1.02_x", "end.3_number_eight" }); Assert.IsNull(o.After("c5.07_the_door"), "the night for one does not run on into the night for two"); Assert.AreEqual("co1.02_x", o.After("co1.01_in_the_car"), "a scene with a letter is only reached by name"); Assert.IsFalse(BeatOrder.SameNight("c1.01", "co1.01")); Assert.IsTrue(BeatOrder.SameNight("co3.08", "co1.01")); Assert.IsFalse(BeatOrder.MainLine("c1.07b_supper")); Assert.IsTrue(BeatOrder.MainLine("c1.07_dinners_ready"));
        }
        [Test] public void FollowsTheMainLineOnly() { var o = Order(); Assert.AreEqual("c1.01_c", o.After("c0.02_b")); Assert.IsNull(o.After("c1.01_c")); Assert.IsNull(o.After("nope")); }
        [Test] public void AcceptsShortIds() { var o = Order(); Assert.AreEqual("c0.02_b", o.Resolve("c0.02")); Assert.AreEqual("end.1_dinner", o.Resolve("end.1")); Assert.IsNull(o.Resolve("c0.0")); Assert.IsNull(o.Resolve(null)); }
        [Test] public void RefusesTheSameIdTwice() => Assert.Throws<ArgumentException>(() => new BeatOrder(new[] { "c0.01_a", "c0.01_a" }));
        [Test] public void EveryChapterHasItsBeatsOnce()
        {
            var beats = new Chapter[] { new Ch0(), new Ch1() }.OrderBy(c => c.Order).SelectMany(c => c.Beats()).ToList(); var o = new BeatOrder(beats.Select(b => b.Id)); Assert.AreEqual(3 + 13, o.Ids.Count(BeatOrder.MainLine)); Assert.AreEqual("c1.21_ready_or_not", o.After("c1.02_mascot_selfie"), "02-beat-sheet, 18:30"); Assert.AreEqual("c1.03_giant_burger", o.After("c1.21_ready_or_not")); Assert.AreEqual("c1.01_intro_takes", o.After("c0.03_go_live"));
            foreach (var b in beats) Assert.IsNotNull(b.Run, b.Id); Assert.IsTrue(beats.Any(b => b.Id == "c1.07_dinners_ready" && b.Checkpoint)); Assert.IsTrue(o.Has(Beats.Supper)); Assert.AreEqual("c1.08_closing_time", o.After("c1.07_dinners_ready"), "supper lies beside the way");
        }
        [Test] public void HelpFollowsTheDifficulty() { Assert.IsTrue(HelpPolicy.Marker(Difficulty.Viewer)); Assert.IsFalse(HelpPolicy.Marker(Difficulty.Creator)); Assert.IsTrue(HelpPolicy.TaskList(Difficulty.Creator)); Assert.IsFalse(HelpPolicy.TaskList(Difficulty.Lost)); }
    }

    public class DoorAndClosetTests
    {
        [Test] public void TheDoorNeedsTwoDeliberatePushes() { var p = new PushTwice(); Assert.AreEqual(1, p.Push(10f)); Assert.AreEqual(0, p.Push(10.5f)); Assert.AreEqual(2, p.Push(12f)); Assert.AreEqual(2, new PushTwice(1).Push(0f)); }
        static bool Run(ClosetClock c, float seconds, string spot = "a", bool threat = false, float idle = 0f) { bool hit = false; for (float t = 0; t < seconds; t += 0.1f) hit |= c.Tick(spot, true, threat, idle, 0.1f); return hit; }
        [Test] public void AfterSeventyFiveSecondsItIsHis() { var c = new ClosetClock(); Assert.IsFalse(Run(c, 70f)); Assert.IsTrue(Run(c, 10f)); Assert.IsFalse(Run(c, 200f), "once"); }
        [Test] public void NumberThreeGoesHisRoundOnlyWhileHeIsOnHisFeet()
        {
            var o = new BeatOrder(typeof(StoryRunner).Assembly.GetTypes().Where(t => !t.IsAbstract && typeof(Chapter).IsAssignableFrom(t)).Select(t => (Chapter)Activator.CreateInstance(t)).OrderBy(c => c.Order).SelectMany(c => c.Beats()).Select(b => b.Id)); bool At(string id, bool stood = false) => ClosetClock.Open(o, o.Resolve(id), stood);
            Assert.IsFalse(At("c2.04")); Assert.IsTrue(At("c2.06")); Assert.IsFalse(At("c2.22"), "never on the run through the boxes"); Assert.IsTrue(At("c3.02")); Assert.IsFalse(At("c4.02")); Assert.IsTrue(At("c4.02", true)); Assert.IsFalse(At("c4.21", true)); Assert.IsFalse(At("c5.02", true)); Assert.IsFalse(At("c1.09"));
        }
        [Test] public void AnotherClosetStartsAgain() { var c = new ClosetClock(); Run(c, 60f); Assert.IsFalse(Run(c, 60f, "b")); }
        [Test] public void AHunterClearsItAndAnAbsentPlayerPausesIt() { var c = new ClosetClock(); Run(c, 60f); Run(c, 100f, idle: 31f); Assert.AreEqual(60f, c.Seconds, 1f); c.Tick("a", true, true, 0, 0.1f); Assert.AreEqual(0f, c.Seconds); }
        [Test] public void OnlyClosedPlacesCount() { Assert.IsTrue(ClosetClock.Qualifies("booth")); Assert.IsFalse(ClosetClock.Qualifies("under_table")); Assert.IsFalse(ClosetClock.Qualifies(null)); }
    }

    public class StreamTests
    {
        [TestCase(0)] [TestCase(1)] [TestCase(7)] public void SmallNumbersNeverWobble(int n) { var c = new LiveCount(3); c.Snap(n); for (int i = 0; i < 2000; i++) { c.Tick(0.05f); Assert.AreEqual(n, c.Shown); } }
        [Test] public void ClimbsInsideItsRangeAndLands() { var c = new LiveCount(5); c.Snap(3); c.To(306, 10f); for (int i = 0; i < 210; i++) { c.Tick(0.05f); Assert.That(c.Shown, Is.InRange(3, 312)); if (i == 200) Assert.AreEqual(306, c.Shown); } }
        [Test] public void MomIsNeverInTwoPlaces() { var m = new MomClock(); m.Voice(100f); Assert.AreEqual(50f, m.UntilChat(110f), 0.01f); Assert.AreEqual(0f, m.UntilChat(161f)); m.Chat(170f); Assert.AreEqual(60f, m.UntilVoice(170f), 0.01f); }
        static ChatFeed Feed(int people) { var f = new ChatFeed(4) { On = true }; f.Use(Enumerable.Range(0, 12).Select(i => new ChatFeed.Entry { Id = "l" + i, User = "u" + i % people })); return f; }
        [Test] public void OneViewerIsSilent() { var f = Feed(4); for (int i = 0; i < 5000; i++) Assert.IsNull(f.Tick(0.1f, 1)); }
        [Test] public void ChatDoesNotRepeatSoonAndGrowsWithTheCrowd()
        {
            int Count(int viewers) { var f = Feed(4); var last = new Queue<string>(); int n = 0; for (int i = 0; i < 6000; i++) { var id = f.Tick(0.1f, viewers); if (id == null) continue; n++; Assert.IsFalse(last.Contains(id)); last.Enqueue(id); if (last.Count > 7) last.Dequeue(); } return n; }
            Assert.Greater(Count(900), Count(9)); Assert.LessOrEqual(ChatFeed.PerMinute(1000000), 48f);
        }
        [Test] public void BarksUseEveryLineBeforeRepeating() { var b = new BarkBook(2); var ids = new[] { "a", "b", "c" }; float t = 0; for (int round = 0; round < 5; round++) { var got = new HashSet<string>(); for (int i = 0; i < 3; i++) { got.Add(b.Pick("p", ids, t, 10f)); Assert.IsNull(b.Pick("p", ids, t + 5f, 10f)); t += 11f; } Assert.AreEqual(3, got.Count); } }
    }

    public class SceneMeterTests
    {
        [Test] public void AHoldForgivesASlip() { var m = new HoldMeter(2f); for (int i = 0; i < 15; i++) m.Tick(true, 0.1f); m.Tick(false, 0.1f); Assert.AreEqual(1.3f, m.Value, 0.01f); for (int i = 0; i < 8; i++) m.Tick(true, 0.1f); Assert.IsTrue(m.Full); }
        [Test] public void StillnessIgnoresJitterButNoticesALook()
        {
            var s = StillMeter.For(Difficulty.Creator); var look = Vector3.forward; for (int i = 0; i < 100; i++) Assert.IsFalse(s.Tick(Vector3.zero, Quaternion.Euler(0, i % 2 * 0.05f, 0) * look, 1 / 60f)); Assert.Greater(s.StillSeconds, 1.5f);
            bool noticed = false; for (int i = 0; i < 20; i++) noticed |= s.Tick(Vector3.zero, Quaternion.Euler(0, i * 2f, 0) * look, 1 / 60f); Assert.IsTrue(noticed); Assert.AreEqual(1, s.Flinches);
        }
        [Test] public void AStepIsNoticedAtOnce() { var s = new StillMeter(); for (int i = 0; i < 60; i++) s.Tick(Vector3.zero, Vector3.forward, 1 / 60f); Assert.IsTrue(s.Tick(new Vector3(0.1f, 0, 0), Vector3.forward, 1 / 60f)); }
        [Test] public void TheMascotComesOnlyWhenLookedAt() { var m = new MascotBrain(6f, 1.2f, 8f); for (int i = 0; i < 100; i++) m.Tick(false, 0.1f); Assert.Greater(m.Distance, 6f); Assert.IsTrue(m.Sulking); for (int i = 0; i < 300; i++) m.Tick(true, 0.1f); Assert.IsTrue(m.Arrived); }
        [Test] public void TheGuardIsFair()
        {
            Vector3 g = Vector3.zero, f = Vector3.forward; bool N(Vector3 p, bool hidden = false, bool breath = false, bool crouch = false, bool line = true, float noise = 0f) => GuardSense.Notices(g, f, p, hidden, breath, crouch, line, noise);
            Assert.IsTrue(N(new Vector3(0, 0, 8))); Assert.IsFalse(N(new Vector3(0, 0, 8), crouch: true)); Assert.IsFalse(N(new Vector3(0, 0, -8))); Assert.IsFalse(N(new Vector3(0, 0, 8), line: false)); Assert.IsTrue(N(new Vector3(0, 0, -1)));
            Assert.IsFalse(N(new Vector3(0, 0, 1), hidden: true)); Assert.IsTrue(N(new Vector3(0, 0, 1), hidden: true, noise: 0.8f)); Assert.IsFalse(N(new Vector3(0, 0, 1), hidden: true, breath: true, noise: 0.8f));
        }
        [Test] public void LapsNeedEveryGateInOrder()
        {
            var gates = new List<Vector3> { new(0, 0, 0), new(20, 0, 0), new(20, 0, 20), new(0, 0, 20) }; var l = new LapTracker(gates, 3f); Assert.IsFalse(l.Tick(gates[3], 1f)); Assert.IsFalse(l.Tick(gates[0], 1f)); Assert.AreEqual(0, l.Laps);
            for (int lap = 0; lap < 2; lap++) { for (int i = 1; i < 4; i++) Assert.IsFalse(l.Tick(gates[i], 2f)); Assert.IsTrue(l.Tick(gates[0], 2f)); } Assert.AreEqual(2, l.Laps); Assert.AreEqual(8f, l.Best, 0.01f);
        }
        [Test] public void TheScooterReachesItsTopSpeedAndStops() { var b = new ScooterBody(); for (int i = 0; i < 300; i++) b.Step(Vector2.up, 1 / 60f); Assert.AreEqual(ScooterBody.Top, b.Speed, 0.01f); for (int i = 0; i < 120; i++) b.Step(Vector2.down, 1 / 60f); Assert.LessOrEqual(b.Speed, 0f); }
        [Test] public void ASockSlideEndsBeforeTheRailing() { var s = SockSlide.Start(Vector3.forward, 4.4f); float way = 0, t = 0; while (s.Moving && t < 10f) { way += s.Step(1 / 60f).magnitude; t += 1 / 60f; } Assert.Less(t, 4f); Assert.That(way, Is.InRange(3f, 9f)); }
    }

    public class SkipTests
    {
        [Test] public void AShortTouchSkipsNothing() { var s = new SkipHold(); for (int i = 0; i < 20; i++) Assert.AreEqual(1f, s.Tick(true, true, 1 / 60f)); for (int i = 0; i < 38; i++) { s.Tick(true, false, 1 / 60f); if (i < 20) Assert.IsFalse(s.Jumped); } }
        [Test] public void AHoldJumpsOnceAndMustBeHeldAgain() { var s = new SkipHold(); int jumps = 0; for (int i = 0; i < 60; i++) { s.Tick(true, false, 1 / 60f); if (s.Jumped) jumps++; } Assert.AreEqual(1, jumps); s.Tick(false, false, 1 / 60f); for (int i = 0; i < 30; i++) { s.Tick(true, false, 1 / 60f); Assert.IsFalse(s.Jumped); } }
        [Test] public void APartThatCannotBeLeftOutRunsForward() { var s = new SkipHold(); float top = 0; for (int i = 0; i < 240; i++) { float v = s.Tick(true, true, 1 / 60f); Assert.GreaterOrEqual(v, top); top = v; Assert.IsFalse(s.Jumped); } Assert.AreEqual(SkipHold.Fast, top); Assert.AreEqual(1f, s.Tick(false, true, 1 / 60f)); }
        [Test] public void TheSpeedrunModeCanAskForIt() { var s = new SkipHold(); s.Push(); Assert.Greater(s.Tick(false, true, 1 / 60f), 1f); for (int i = 0; i < 60; i++) s.Tick(false, true, 1 / 60f); Assert.AreEqual(1f, s.Tick(false, true, 1 / 60f)); }
        [Test] public void ACutsceneIsKnownFromOutside() { var s = new StoryState(null); Assert.IsFalse(s.InCutscene); s.CutDepth = 1; Assert.IsTrue(s.InCutscene); s.CutDepth = 0; s.Frozen = 1; Assert.IsTrue(s.InCutscene); }
    }

    public class SideChanceTests
    {
        [Test] public void TakenPassedOrNeverSeen()
        {
            bool near = false, used = false; var s = new SideChance("c2.04.shelf", () => near, () => used); for (int i = 0; i < 40; i++) Assert.IsFalse(s.Tick(.25f)); Assert.IsFalse(s.Passed(), "he never came by");
            near = true; Assert.IsFalse(s.Tick(.25f)); Assert.IsFalse(s.Passed(), "one glance is no chance"); for (int i = 0; i < 8; i++) s.Tick(.25f); Assert.IsTrue(s.Passed()); Assert.IsFalse(s.Passed(), "once"); used = true; Assert.IsFalse(s.Tick(.25f), "it has been decided");
            near = false; used = false; s = new SideChance("c2.04.shelf", () => near, () => used); used = true; Assert.IsTrue(s.Tick(.25f)); Assert.IsFalse(s.Tick(.25f)); Assert.IsFalse(s.Passed());
        }
    }

    public class HoldStillTests
    {
        static HoldStillGame Play(Func<HoldStillGame, float> move, float seconds) { var g = new HoldStillGame(4, false); g.Insert(); for (float t = 0; t < seconds && g.State != HoldStillGame.Phase.Won; t += 1 / 30f) g.Tick(move(g), 1 / 30f); return g; }
        [Test] public void StoppingInTimeWins() => Assert.AreEqual(HoldStillGame.Phase.Won, Play(g => g.Watching || g.Warning ? 0f : 1f, 90f).State);
        [Test] public void WalkingOnIsSeen() => Assert.Greater(Play(g => 1f, 12f).Falls, 0);
        [Test] public void StandingStillIsSafeForever() => Assert.AreEqual(0, Play(g => 0f, 60f).Falls);
    }
}
