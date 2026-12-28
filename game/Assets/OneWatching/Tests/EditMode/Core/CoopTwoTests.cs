using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>The rules of the second stretch of the night for two, played without a scene.</summary>
    public sealed class CoopTwoTests
    {
        const float Dt = 1f / 30f;
        [Test] public void NothingIsHeardTwiceAndNothingIsLost()
        {
            var log = new ActLog("aa"); string heard = null, post = log.Add("one"); Assert.AreEqual(new[] { "one" }, ActLog.Fresh(post, ref heard).ToArray()); Assert.IsEmpty(ActLog.Fresh(post, ref heard));
            log.Add("two"); post = log.Add("three"); Assert.AreEqual(new[] { "two", "three" }, ActLog.Fresh(post, ref heard).ToArray(), "a post that was overwritten is still in the next one");
            Assert.AreEqual(new[] { "again" }, ActLog.Fresh(new ActLog("bb").Add("again"), ref heard).ToArray(), "his program was started again: it counts from one"); Assert.IsEmpty(ActLog.Fresh(null, ref heard)); Assert.IsEmpty(ActLog.Fresh("aa;x;=;q=1", ref heard));
        }
        [Test] public void AButtonLightsTheOtherCorridor()
        {
            var l = new CrossLight(); l.Press(0); Assert.IsFalse(l.Lit(0)); Assert.IsTrue(l.Lit(1)); for (float t = 0f; t < CrossLight.Seconds - .5f; t += Dt) l.Tick(Dt); Assert.IsTrue(l.Lit(1)); for (int i = 0; i < 40; i++) l.Tick(Dt); Assert.IsFalse(l.Lit(1));
            Assert.IsTrue(CrossLight.ThirdHand(39f)); Assert.IsFalse(CrossLight.ThirdHand(41f)); Assert.IsTrue(CrossLight.ThirdHand(43f)); Assert.IsFalse(CrossLight.ThirdHand(90f));
        }
        [Test] public void WaitingEndsAndEveryRefusalMakesItShorter()
        {
            float Waits(bool alone, int refusals) { var w = new OnePatience(); float t = 0f; while (!w.Tick(Dt, true, alone, refusals) && t < 200f) t += Dt; return t; } Assert.AreEqual(90f, Waits(false, 0), .2f); Assert.AreEqual(50f, Waits(false, 1), .2f); Assert.AreEqual(20f, Waits(false, 9), .2f); Assert.Less(Waits(true, 0), 4f);
        }
        [Test] public void TheDrumGetsThereAndIsFasterWhereItIsLighter()
        {
            var way = new DrumWay(new[] { Vector3.zero, new Vector3(20f, 0f, 0f), new Vector3(20f, 0f, 20f) }, 30f, 15f); Assert.AreEqual(40f, way.Length, .01f); Assert.AreEqual(30f / PairCarry.Pace + 10f / DrumWay.Light, way.Seconds, .01f); float last = -1f;
            for (float w = 0f; w <= way.Steps; w += .1f) { float m = way.Metres(w); Assert.GreaterOrEqual(m, last); last = m; Assert.AreEqual(w, way.Work(m), .02f); } Assert.AreEqual(40f, way.Metres(way.Steps), .05f); Assert.AreEqual(new Vector3(20f, 0f, 20f), way.At(way.Steps).pos);
            Assert.AreEqual(15f, way.Metres(way.LegBack(way.Work(25f))), .05f); Assert.AreEqual(0f, way.LegBack(way.Work(10f)), .01f); var c = way.Corners(); Assert.AreEqual(1, c.Count); Assert.AreEqual(20f, c[0].metres, .01f); Assert.IsFalse(c[0].right, "from east to north is a turn to the left");
        }

        static HoistCue Play(HandHoist h, float seconds, int wind, bool brake, bool half = false) { var all = HoistCue.None; for (float t = 0f; t < seconds && !h.Done; t += Dt) all |= h.Tick(Dt, wind, brake, half); return all; }
        [Test] public void WoundOnHeArrivesAbove() { var h = new HandHoist(); var q = Play(h, 16f, 1, true); Assert.AreEqual(HoistCue.None, q); q = Play(h, 60f, 1, true); Assert.IsTrue(q.HasFlag(HoistCue.Boards) && q.HasFlag(HoistCue.Above) && q.HasFlag(HoistCue.Done)); Assert.IsFalse(q.HasFlag(HoistCue.Below)); }
        [Test] public void WoundBackHeGetsOutBelowAndDoesNotRideTwice() { var h = new HandHoist(); Play(h, 20f, 1, true); Assert.IsTrue(h.Him); var q = Play(h, 45f, -1, true); Assert.IsTrue(q.HasFlag(HoistCue.Below)); Assert.IsFalse(h.Done); q = Play(h, 40f, 1, true); Assert.IsFalse(q.HasFlag(HoistCue.Boards)); Assert.IsTrue(h.Done); }
        [Test] public void LeftHangingHeLooksUpAndThenClimbs() { var h = new HandHoist(); Play(h, 18f, 1, true); var q = Play(h, 8f, 0, false); Assert.AreEqual(HoistCue.LooksUp, q); q = Play(h, 60f, 0, false); Assert.IsTrue(q.HasFlag(HoistCue.Climbs) && q.HasFlag(HoistCue.Above)); Assert.IsFalse(h.Done, "the drum still hangs there"); Play(h, 60f, 1, true); Assert.IsTrue(h.Done); }
        [Test] public void WithoutTheBrakeNothingMovesAndNobodyRidesForEver() { var h = new HandHoist(); Play(h, 10f, 1, false); Assert.AreEqual(0f, h.Turn); Play(h, 18f, 1, true); var q = HoistCue.None; for (int i = 0; i < 80; i++) q |= Play(h, 2f, i % 2 == 0 ? 1 : -1, true); Assert.IsTrue(q.HasFlag(HoistCue.Above) || q.HasFlag(HoistCue.Below)); }
        [Test] public void ANewRideKnowsNothingOfTheLastOne() { var h = new HandHoist(); Play(h, 18f, 1, true); Play(h, 45f, 0, false); Assert.IsTrue(h.Climbing); h.Set(16f, true, true); Assert.IsFalse(h.Climbing); Assert.IsTrue(h.Him); Assert.AreEqual(HoistCue.None, Play(h, 1f, 0, false)); }

        [Test] public void TheRelayEndsWhenBothAreInOrOneIsLost()
        {
            var r = new RelayEnd(); Assert.IsFalse(r.Tick(Dt, false, false, true, false)); r = new RelayEnd(); for (int i = 0; i < 60; i++) r.Tick(Dt, false, false, false, false); Assert.IsTrue(r.Tick(Dt, true, true, false, false)); r = new RelayEnd(); float t = 0f; while (!r.Tick(Dt, true, false, false, false) && t < 30f) t += Dt; Assert.AreEqual(RelayEnd.Lost, t, .2f);
            r = new RelayEnd(); t = 0f; while (!r.Tick(Dt, true, false, false, true) && t < 200f) t += Dt; Assert.IsTrue(r.Gave); Assert.AreEqual(RelayEnd.Tired, t, .5f);
        }
        [Test] public void WhoeverIsSeenGoingInIsTakenOut() { var r = new RelayEnd(); r.Tick(Dt, false, false, true, false); Assert.IsFalse(r.Tick(Dt, true, false, false, false)); Assert.AreEqual(0, r.TakesOut); }
        [Test] public void OneAloneNeedsOnlyHimself() { var r = new RelayEnd(); for (int i = 0; i < 60; i++) r.Tick(Dt, false, false, false, false, true, false); Assert.IsTrue(r.Tick(Dt, true, false, false, false, true, false)); }
        /// <summary>Two who take turns, five seconds each, keep the curtain still for the whole count.</summary>
        [Test] public void TakingTurnsIsEnoughForOneBreath() { var b = new PairBreath(); for (float t = 0f; t < 40f; t += Dt) { bool first = t % 10f < 5f, early = t % 5f < .4f; Assert.IsFalse(b.Tick(Dt, first || early, !first || early), $"at {t}"); } Assert.AreEqual(0f, b.Moves); }
    }
}
