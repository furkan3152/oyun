using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using OneWatching.PlayerLogic;
using UnityEngine;
namespace OneWatching.Tests.Player
{
    public class HideModelTests
    {
        const float Dt = 1f / 60f;
        static HideModel Sit(string family, bool good = true, float after = 3f) { var m = new HideModel(); m.Begin(HideStyle.Of(family), good, 7); Run(m, HideStyle.Of(family).Enter + after, default); return m; }
        static HideCue Run(HideModel m, float seconds, HideInput i, Func<Vector2, float> free = null, float dt = Dt) { var all = HideCue.None; for (float t = 0f; t < seconds; t += dt) all |= m.Tick(i, dt, free); return all; }
        static IEnumerable<string> Families => HideStyle.All.Select(s => s.Family);

        [Test] public void EveryFamilyOfTheDesignHasAStyle() => CollectionAssert.AreEquivalent(new[] { "rack", "rail", "curtain", "stall", "under", "box", "locker", "booth", "row", "ballpit", "sheet", "deaf" }, Families);
        [Test] public void NothingEverEndsByItself() { foreach (var f in Families) { var m = Sit(f); Assert.AreEqual(HideCue.None, Run(m, 600f, default, null, .1f) & (HideCue.Out | HideCue.Settled), f); Assert.AreEqual(HideModel.Phase.Inside, m.State, f); } }
        [Test] public void OneMayLeaveAtAnyTimeAndIsSeenWhileClimbing()
        {
            foreach (var f in Families)
            {
                var m = new HideModel(); var s = HideStyle.Of(f); m.Begin(s, true, 1); m.Tick(default, Dt); Assert.Greater(m.SeenFrom, 20f, "climbing in"); Run(m, s.Enter + 3f, default); m.Leave(); Assert.IsTrue(m.Leaves); Assert.Greater(m.SeenFrom, 20f, "climbing out");
                Assert.IsTrue(Run(m, s.Leave + .1f, default).HasFlag(HideCue.Out)); Assert.AreEqual(HideModel.Phase.None, m.State);
            }
        }
        [Test] public void LeavingWhileStillClimbingInTurnsRound() { var m = new HideModel(); m.Begin(HideStyle.Of("under"), true, 1); Run(m, 1f, default); m.Leave(); Assert.IsTrue(Run(m, 1.2f, default).HasFlag(HideCue.Out), "half way in is half way out"); }
        [Test] public void SittingStillHidesFromFiveMetres() { foreach (var f in Families) { var m = Sit(f, true, 12f); Run(m, 1f, new HideInput { Breath = true }); Assert.Less(m.SeenFrom, 5f, f); Assert.IsFalse(m.SeenBy(5f, 1f), f); } }
        [Test] public void AThumbOpensTheGapAsFarAsItLikes() { var m = Sit("under"); Run(m, 1f, new HideInput { Peek = true, Gap = .3f }); Assert.AreEqual(.3f, m.Peek, .02f); Run(m, 1f, new HideInput { Peek = true }); Assert.AreEqual(1f, m.Peek, .02f, "a key opens it all the way"); Run(m, 1f, default); Assert.AreEqual(0f, m.Peek, .02f); }
        [Test] public void TheHangersRingForTwoSeconds() { var m = new HideModel(); var s = HideStyle.Of("rack"); m.Begin(s, false, 1); var cue = HideCue.None; float rang = 0f; for (float t = 0f; t < 5f; t += Dt) { cue |= m.Tick(default, Dt); if (m.State == HideModel.Phase.Inside && m.Noise > 0f) rang += Dt; } Assert.IsTrue(cue.HasFlag(HideCue.Rings)); Assert.AreEqual(2f, rang, .1f); }
        [Test] public void FeetShowUntilTheyArePulledUp()
        {
            var poor = Sit("curtain", false); Assert.IsFalse(poor.CanLift); Assert.IsTrue(poor.SeenBy(3.5f, 1f)); Run(poor, 1f, new HideInput { Feet = true }); Assert.IsTrue(poor.SeenBy(3.5f, 1f), "there is no stool");
            var good = Sit("curtain"); Assert.AreEqual(1f, good.FeetUp, "they go up by themselves"); Assert.IsFalse(good.SeenBy(1.5f, 1f)); good.Tick(new HideInput { Feet = true }, Dt); Assert.IsTrue(Run(good, 1f, default).HasFlag(HideCue.FeetDown)); Assert.IsTrue(good.SeenBy(3.5f, 1f));
        }
        [Test] public void NobodySeesFeetFromBehind() { var m = Sit("curtain", false); Assert.IsFalse(m.SeenBy(1f, -1f)); Assert.IsTrue(m.SeenBy(1f, .5f)); }
        [Test] public void BalanceCostsBreathAndAGaspPutsTheFeetDown() { var m = Sit("stall"); Assert.Greater(m.AirRate, 1.4f); m.Tick(new HideInput { Gasp = true }, Dt); Run(m, .6f, default); Assert.AreEqual(0f, m.FeetUp); Assert.AreEqual(1f, m.AirRate, 1e-4f); }
        [Test] public void LookingUnderTheDoorPutsTheFeetDownForAsLong() { var m = Sit("stall"); Run(m, 1f, new HideInput { Peek = true }); Assert.AreEqual(0f, m.FeetUp); Assert.AreEqual(1f, m.Peek); Assert.Greater(m.SeenFrom, 2.5f); Run(m, 1.5f, default); Assert.AreEqual(1f, m.FeetUp); Assert.AreEqual(0f, m.Peek); }
        [Test] public void TheLockerIsBestForTheBreath() { foreach (var s in HideStyle.All) if (s.Family != "locker") Assert.Greater(s.Air, HideStyle.Of("locker").Air); }
        [Test] public void MetalTalksWhenHeTurnsFastAndOnlyThen() { var m = Sit("locker"); Assert.IsFalse(Run(m, 2f, new HideInput { Turn = 40f }).HasFlag(HideCue.Stir)); Run(m, 1f, default); m.Tick(new HideInput { Turn = 900f }, 1f / 240f); Assert.AreEqual(0f, m.Noise, "one jerk of the mouse is nothing"); Assert.IsTrue(Run(m, .5f, new HideInput { Turn = 200f }).HasFlag(HideCue.Stir)); }
        [Test] public void BreathFogsTheSlatsAndHoldingItClearsThem() { var m = Sit("locker"); Run(m, 10f, new HideInput { Effort = .8f, Peek = true }); Assert.Greater(m.Fog, .8f); Run(m, 5f, new HideInput { Breath = true }); Assert.AreEqual(0f, m.Fog, 1e-4f); }
        [Test] public void ARailGivesHimAwayByTheHeadAlone() { var m = Sit("rail"); Assert.IsFalse(m.SeenBy(2f, 1f)); Run(m, .4f, new HideInput { Turn = 40f }); Assert.IsTrue(m.SeenBy(2f, 1f)); Run(m, 3f, default); Assert.IsFalse(m.SeenBy(2f, 1f)); }
        [Test] public void LightBehindTheCurtainDrawsHim() { var m = Sit("curtain"); m.Tick(new HideInput { Backlit = true }, Dt); Assert.IsTrue(m.SeenBy(5.5f, 1f)); }
        [Test] public void HisOwnLampShowsEverywhereButBehindACompartmentDoor() { foreach (var s in HideStyle.All) { var m = Sit(s.Family); m.Tick(new HideInput { Light = true }, Dt); Assert.AreEqual(s.Family != "deaf", m.SeenBy(5.5f, 1f), s.Family); } }
        [Test] public void TheClothMovesWithEveryBreathHeDoesNotHold() { var m = Sit("sheet"); m.Tick(new HideInput { Effort = 1f }, Dt); Assert.IsTrue(m.SeenBy(2.5f, 1f)); m.Tick(new HideInput { Effort = 1f, Breath = true }, Dt); Assert.IsFalse(m.SeenBy(1f, 1f)); }
        [Test] public void TheDentStaysTenSeconds() { var m = new HideModel(); var s = HideStyle.Of("ballpit"); m.Begin(s, true, 1); Run(m, s.Enter + 5f, default); Assert.IsTrue(m.SeenBy(2f, 1f)); Run(m, 5.2f, default); Assert.AreEqual(0f, m.DentLeft); Assert.IsFalse(m.SeenBy(2f, 1f)); Run(m, .5f, new HideInput { MoveX = 1f }); Assert.Greater(m.DentLeft, 9f, "wading makes a new one"); }
        [Test] public void DeafUntilTheLidIsHeldAjar() { var m = Sit("deaf"); Assert.Greater(m.Deaf, .9f); Run(m, 1f, new HideInput { Peek = true }); Assert.Less(m.Deaf, .5f); Assert.Greater(m.SeenFrom, 2f); }
        [Test] public void ASheetMovesOneStepAtATime()
        {
            var m = Sit("sheet"); int steps = 0; for (float t = 0f; t < 3f; t += Dt) if (m.Tick(new HideInput { MoveX = 1f }, Dt).HasFlag(HideCue.Step)) steps++;
            var s = m.Style; Assert.AreEqual(3f / (s.StepSeconds + .22f), steps, 1f); Assert.AreEqual(steps * s.Step, m.Moved.x, s.Step); Assert.AreEqual(0f, m.Moved.y, 1e-4f);
        }
        [Test] public void AStepIsTheSameLengthAtAnyFrameRate([Values(12, 60, 240)] int fps) { var m = Sit("sheet"); float dt = 1f / fps; m.Tick(new HideInput { MoveX = 1f }, dt); Run(m, 1.5f, default, null, dt); Assert.AreEqual(m.Style.Step, m.Moved.x, .002f); }
        [Test] public void CrawlingStopsAtWallsAndAtTheEndOfTheRow() { var m = Sit("row"); Run(m, 4f, new HideInput { MoveX = 1f }, d => d.x > 0f ? 1f - m.Moved.x : 9f); Assert.AreEqual(1f, m.Moved.x, .01f); Run(m, 60f, new HideInput { MoveX = -1f }); Assert.AreEqual(-m.Style.Reach, m.Moved.x, .01f); Assert.AreEqual(0f, m.Moved.y); }
        [Test] public void PopcornLiesAtTheSameSpotsAndSeatsOnlyFlipForTheHasty()
        {
            List<float> Hear() { var m = Sit("row"); var l = new List<float>(); for (float t = 0f; t < 8f; t += Dt) if (m.Tick(new HideInput { MoveX = 1f }, Dt).HasFlag(HideCue.Step)) l.Add(m.Moved.x); return l; } var a = Hear(); CollectionAssert.AreEqual(a, Hear()); Assert.Greater(a.Count, 2);
            var slow = Sit("row"); Assert.IsFalse(Run(slow, 5f, new HideInput { MoveX = 1f }).HasFlag(HideCue.Seat)); var fast = Sit("row"); Assert.IsTrue(Run(fast, 3f, new HideInput { MoveX = 1f, Run = true }).HasFlag(HideCue.Seat));
        }
        [Test] public void WalkingForwardLeavesButNotTheRunThatBroughtHimIn()
        {
            var m = new HideModel(); var s = HideStyle.Of("curtain"); m.Begin(s, true, 1); Run(m, 5f, new HideInput { MoveY = 1f }); Assert.AreEqual(HideModel.Phase.Inside, m.State, "the key was never let go"); Run(m, .1f, default); Run(m, 1f, new HideInput { MoveY = -1f }); Assert.AreEqual(HideModel.Phase.Inside, m.State); Run(m, .4f, new HideInput { MoveY = 1f }); Assert.AreNotEqual(HideModel.Phase.Inside, m.State);
            var r = Sit("rack"); Run(r, .2f, new HideInput { MoveX = -1f }); Assert.AreNotEqual(HideModel.Phase.Inside, r.State, "out between the coats to any side"); var b = Sit("box"); Run(b, 3f, new HideInput { MoveY = 1f }); Assert.AreEqual(HideModel.Phase.Inside, b.State, "there walking moves the box");
        }
        [Test] public void SomethingToDoInEveryKind() { foreach (var s in HideStyle.All) { Assert.Greater(s.Peek, 0f, s.Family); Assert.IsTrue(s.Turn > 0f || s.Way != HideWay.Out || s.FeetUp || s.Fogs > 0f || s.Deaf > 0f || s.Family == "booth", s.Family); } }
        [Test] public void GoingInIsNeverSilentAndNeverLouderThanRunning() { foreach (var s in HideStyle.All) { Assert.Greater(s.InNoise, .05f); Assert.Less(s.InNoise, .5f); Assert.IsNotEmpty(s.InSound); Assert.IsNotEmpty(s.OutSound); } }
    }

    public class HideViewTests
    {
        static float Open(HideView v, bool peek = false) { int open = 0, all = 0; for (float y = -45f; y <= 45f; y += 1.5f) for (float p = -25f; p <= 25f; p += 1f) { all++; if (HideShapes.Paint(v, peek, y, p, 5).a < .5f) open++; } return open / (float)all; }
        [Test] public void EveryKindShowsAnotherShareOfTheRoom()
        {
            Assert.AreEqual(0f, Open(HideView.Dark)); Assert.Less(Open(HideView.Hole), .1f); Assert.Less(Open(HideView.Gap), .15f); Assert.That(Open(HideView.Slits), Is.InRange(.1f, .45f)); Assert.That(Open(HideView.Slats), Is.InRange(.15f, .5f)); Assert.Greater(Open(HideView.Window), .75f, "the best view"); Assert.That(Open(HideView.Floor), Is.InRange(.3f, .75f)); Assert.Less(Open(HideView.Balls), .03f); Assert.That(Open(HideView.Cloth), Is.InRange(.02f, .12f), "the edges do not quite close: a slit, no window");
        }
        [Test] public void LeaningOpensSomethingWhereSittingShowsNothing() { foreach (HideView v in Enum.GetValues(typeof(HideView))) if (HideShapes.OwnPeek(v)) Assert.Greater(Open(v, true), v == HideView.Dark ? .04f : .2f, v.ToString()); }
        [Test] public void TheMiddleIsOpenWhereOneLooksOut() { foreach (var v in new[] { HideView.Slits, HideView.Gap, HideView.Hole, HideView.Window }) for (int seed = 0; seed < 20; seed++) Assert.Less(HideShapes.Paint(v, false, 0f, 0f, seed).a, .5f, $"{v} {seed}"); }
        [Test] public void ColoursStayInRange() { foreach (HideView v in Enum.GetValues(typeof(HideView))) for (float y = -180f; y <= 180f; y += 7f) for (float p = -70f; p <= 80f; p += 7f) { var c = HideShapes.Paint(v, p > 0f, y, p, 3); Assert.That(c.a, Is.InRange(0f, 1f)); Assert.That(c.r, Is.InRange(0f, 1f)); Assert.That(c.b, Is.InRange(0f, 1f)); } }
        [Test] public void LeaningEndsAtTheGapUnderTheDoor() => Assert.AreEqual(.36f, 1.55f + HideShapes.Lean(HideView.UnderDoor, 1.55f).y, 1e-4f);
    }

    public class HideChanceTests
    {
        const float Dt = .1f; static HideChance.Read Run(HideChance c, float s, bool threat, bool hidden = false, bool running = false, bool place = true, bool way = true, float start = 99f) { var r = HideChance.Read.None; for (float t = 0f; t < s; t += Dt) { var x = c.Tick(threat, place, way, hidden, running, start, Dt); if (x != HideChance.Read.None) { Assert.AreEqual(HideChance.Read.None, r, "read once"); r = x; } } return r; }
        [Test] public void GoingInWithinSixSecondsIsFor() { var c = new HideChance(); Run(c, 4f, true); Assert.AreEqual(HideChance.Read.For, Run(c, 5f, true, true)); }
        [Test] public void RunningThreeSecondsIsAgainst() { var c = new HideChance(); Assert.AreEqual(HideChance.Read.Against, Run(c, 4f, true, false, true)); Assert.AreEqual(HideChance.Read.None, Run(c, 9f, true, true), "it was read already"); }
        [Test] public void ALateHideAndAShortRunSayNothing() { var c = new HideChance(); Run(c, 7f, true); Assert.AreEqual(HideChance.Read.None, Run(c, 3f, true, true)); c = new HideChance(); Assert.AreEqual(HideChance.Read.None, Run(c, 2f, true, false, true)); }
        [Test] public void OneWayIsNoChoice() { var c = new HideChance(); Assert.AreEqual(HideChance.Read.None, Run(c, 5f, true, false, true, true, false)); c = new HideChance(); Assert.AreEqual(HideChance.Read.None, Run(c, 5f, true, false, true, false)); c = new HideChance(); Assert.AreEqual(HideChance.Read.None, Run(c, 5f, true, false, true, true, true, 3f), "just after a checkpoint"); }
        [Test] public void TheNextChanceComesWhenItIsQuietAgain() { var c = new HideChance(); Run(c, 1f, true); Run(c, 1f, true, true); Run(c, 6f, false); Run(c, .5f, true); Assert.AreEqual(HideChance.Read.For, Run(c, 1f, true, true)); }
        [Test] public void StayingMuchLongerThanNeededCountsOnce() { var c = new HideChance(); Run(c, 1f, true); Run(c, 1f, true, true); Assert.AreEqual(HideChance.Read.Stayed, Run(c, 60f, false, true)); }
        [Test] public void AFilmSpotIsOfferedByBeingInView()
        {
            var f = new FilmChance(); string Look(float s, bool see) { string r = null; for (float t = 0f; t < s; t += Dt) r = f.Tick("n1", see, "c2.04", Dt) ?? r; return r; }
            Assert.IsNull(Look(1f, true)); Assert.IsNull(Look(30f, false), "a glance is no offer"); Look(1f, true); Look(5f, false); Look(1f, true); Assert.AreEqual("c2.04", Look(13f, false)); Assert.IsNull(f.Filmed("n1", "c2.05")); f.Clear(); Look(2f, true); Assert.AreEqual("c2.04", f.Filmed("n1", "c2.05")); Assert.IsNull(Look(30f, false));
        }
        [Test] public void CoverIsTheNearestOnThisFloorAndIsKept()
        {
            var cover = new[] { new Layout.Anchor { Id = "a", Pos = new Vector3(0f, 0f, 0f) }, new Layout.Anchor { Id = "b", Pos = new Vector3(2f, 0f, 0f) }, new Layout.Anchor { Id = "up", Pos = new Vector3(0f, 5f, 0f) } }; var pillars = new[] { new Vector3(5f, 0f, 0f) };
            Assert.AreEqual("a", CoverFinder.Near(new Vector3(.9f, 0f, 0f), null, cover, pillars)); Assert.AreEqual("a", CoverFinder.Near(new Vector3(1.1f, 0f, 0f), "a", cover, pillars), "moving round it does not lose it"); Assert.AreEqual("b", CoverFinder.Near(new Vector3(1.5f, 0f, 0f), "a", cover, pillars)); Assert.AreEqual(CoverFinder.Pillar, CoverFinder.Near(new Vector3(5.8f, 0f, 0f), null, cover, pillars)); Assert.IsNull(CoverFinder.Near(new Vector3(0f, 0f, 3f), null, cover, pillars)); Assert.AreEqual("up", CoverFinder.Near(new Vector3(0f, 5f, 0f), null, cover, null));
        }
    }

    public class WayTests
    {
        [Test] public void ALadderTakesItsTime([Values(15, 60)] int fps) { var c = new ClimbModel(); c.Begin(5f, 12f, false); float t = 0f; int rungs = 0; while (c.Tick(1f, false, 1f / fps, out int n) != ClimbModel.End.Top && t < 40f) { t += 1f / fps; rungs += n; } Assert.AreEqual(12f, t, .5f); Assert.AreEqual(5f / ClimbModel.Rung, rungs, 1.1f); }
        [Test] public void OneMayStopAndGoBack() { var c = new ClimbModel(); c.Begin(3f, 10f, true); for (int i = 0; i < 60; i++) c.Tick(-1f, false, .05f, out _); float h = c.Height; Assert.Less(h, 2.5f); for (int i = 0; i < 60; i++) Assert.AreEqual(ClimbModel.End.None, c.Tick(0f, false, .05f, out _)); Assert.AreEqual(h, c.Height, .1f); var e = ClimbModel.End.None; for (int i = 0; i < 100 && e == ClimbModel.End.None; i++) e = c.Tick(1f, true, .05f, out _); Assert.AreEqual(ClimbModel.End.Top, e); }
        [Test] public void HeDucksUnderAGrilleAndComesUpBehindIt()
        {
            var d = new DuckModel(); const float dt = 1f / 60f; void Go(float s, bool wants, bool low, bool roof) { for (float t = 0f; t < s; t += dt) d.Tick(wants, low, roof, dt); }
            Go(.1f, true, true, false); Assert.IsFalse(d.On); Go(.1f, true, true, false); Assert.IsTrue(d.On); Go(1f, true, false, true); Assert.IsTrue(d.On, "still under it"); Go(.4f, true, false, false); Assert.IsFalse(d.On); Go(2f, false, true, false); Assert.IsFalse(d.On, "standing in front of it is not walking");
        }
    }
}
