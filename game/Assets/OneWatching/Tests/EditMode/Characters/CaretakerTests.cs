using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using OneWatching.Chars;
using UnityEngine;
namespace OneWatching.Tests.Characters
{
    public class CareTests
    {
        const float Dt = 1f / 30f;
        static PeekyCue Walk(PeekyBrain b, ref PeekySenses s, float seconds, System.Action<PeekyCue> on = null)
        {
            var c = PeekyCue.None; for (float t = 0; t < seconds; t += Dt) { var o = b.Tick(Dt, s); c |= o.Cue; on?.Invoke(o.Cue); if ((o.Cue & PeekyCue.CareDone) != 0) b.CareOver(); if (o.Move is PeekyMove.Walk or PeekyMove.Run or PeekyMove.Follow && Vector3.Distance(s.Self, o.Target) > o.StopAt) s.Self = Vector3.MoveTowards(s.Self, o.Target, o.Speed * Dt); } return c;
        }
        [Test] public void HeGoesThereDoesItAndIsWhatHeWas()
        {
            var b = new PeekyBrain(); b.Reset(PeekyState.Lurk); b.DoCare("tap", new Vector3(5, 1, 0), 3f); Assert.AreEqual(PeekyState.Caring, b.State); var s = new PeekySenses { Player = new Vector3(0, 0, 20) }; int done = 0; var c = Walk(b, ref s, 10f, x => { if ((x & PeekyCue.CareDone) != 0) done++; });
            Assert.IsTrue((c & PeekyCue.CareTakes) != 0); Assert.AreEqual(1, done); Assert.AreEqual(PeekyState.Lurk, b.State); Assert.AreEqual(Cares.Of("tap").Stand, Qx.FlatDist(s.Self, new Vector3(5, 0, 0)), .4f);
        }
        [Test] public void SeveralDeedsAreARoundInOrder()
        {
            var b = new PeekyBrain(); b.Reset(PeekyState.Display); foreach (var d in new[] { "bed", "lamp", "curtain" }) b.DoCare(d, new Vector3(3, 0, 0), 1f); var s = new PeekySenses { Player = new Vector3(0, 0, 20) }; var l = new List<string>(); Walk(b, ref s, 12f, x => { if ((x & PeekyCue.CareTakes) != 0) l.Add(b.Care.Deed.Id); }); CollectionAssert.AreEqual(new[] { "bed", "lamp", "curtain" }, l); Assert.AreEqual(PeekyState.Display, b.State);
        }
        [Test] public void EverySoundOfADeedIsHeardOnceAndInItsTime() { foreach (var n in Cares.Names) { var c = new CareScript(); c.Add(n, Vector3.zero, 4f); c.Tick(Dt, true); int k = 0; float at = -1; while (c.Stage == CareStage.Do && c.Time < 4.1f) { bool end = (c.Tick(Dt, true) & CareCue.Done) != 0; while (c.Sound(out var name, out float v)) { k++; Assert.GreaterOrEqual(c.Share, at); at = c.Share; Assert.IsNotEmpty(name); Assert.That(v, Is.InRange(.1f, 1f)); } if (end) break; } Assert.AreEqual(Cares.Of(n).Sounds.Length, k, n); } }
        [Test] public void TheContractKnowsAllItsDeeds() { foreach (var n in new[] { "tap", "towel", "sleeve", "tuck", "curtain", "lamp", "cone", "button", "sit" }) Assert.IsTrue(Cares.Has(n), n); Assert.IsFalse(Cares.Has("dig")); Assert.AreEqual("quiet", Cares.Of("dig").Id); }
        [Test] public void BusyHeDoesNotHuntAndLetsYouPass() { var b = new PeekyBrain(); b.Reset(PeekyState.Approach); b.DoCare("tuck", new Vector3(1, 0, 0), 6f); var s = new PeekySenses { Player = new Vector3(0, 0, 1), CanSee = true, Centred = true, PlayerVel = new Vector3(0, 0, 5) }; var c = Walk(b, ref s, 5f); Assert.AreEqual(PeekyState.Caring, b.State); Assert.IsTrue((c & (PeekyCue.Catch | PeekyCue.ChaseStart | PeekyCue.Focus)) == 0); Walk(b, ref s, 4f); Assert.AreEqual(PeekyState.Approach, b.State, "then he is what he was"); }
        [Test] public void LookingAtAKindnessNeitherFeedsNorDrivesHim() { var b = new PeekyBrain(); b.Reset(PeekyState.Lurk); b.Attention.Set(.4f); b.DoCare("tuck", new Vector3(1, 0, 0), 30f); var s = new PeekySenses { Player = new Vector3(0, 0, 6), CanSee = true, Centred = true }; Walk(b, ref s, 2f); Assert.Less(b.Attention.Value, .4f); Assert.AreEqual(2f, b.Attention.LookedSeconds, .1f, "but it is known that somebody looked"); s.Centred = false; Walk(b, ref s, 24f); Assert.Less(b.Attention.IgnoredFor, 1f, "and nobody ignores him"); }
        [Test] public void AfterAHuntHeDoesNotGoBackToIt() { var b = new PeekyBrain(); b.Reset(PeekyState.Chase); b.DoCare("cone", new Vector3(1, 0, 0), 1f); var s = new PeekySenses { Player = new Vector3(0, 0, 30) }; Walk(b, ref s, 4f); Assert.AreEqual(PeekyState.Lurk, b.State); }
        [Test] public void NoWayThereAndHeDoesItFromWhereHeStands() { var b = new PeekyBrain(); b.Reset(PeekyState.Lurk); b.DoCare("lamp", new Vector3(50, 0, 0), 1f); var s = new PeekySenses { Player = new Vector3(0, 0, 20) }; b.Tick(Dt, s); b.Unreachable(); Assert.IsTrue((Walk(b, ref s, 2f) & PeekyCue.CareDone) != 0); }
    }

    /// <summary>He learns kinds of places, and every stage has its sign.</summary>
    public class LearnedSearchTests
    {
        const float Dt = 1f / 30f;
        static List<SearchSpot> Spots() => new() { new() { Id = "locker_a", Pos = new(0, 0, 6), IsHide = true, Family = "locker" }, new() { Id = "booth_a", Pos = new(5, 0, 4), IsHide = true, Family = "booth" }, new() { Id = "rack_a", Pos = new(-5, 0, 4), IsHide = true, Family = "rack" }, new() { Id = "locker_b", Pos = new(-3, 0, 9), IsHide = true, Family = "locker" }, new() { Id = "corridor", Pos = new(0, 0, 12) } };
        sealed class Night { public PeekyCue All; public readonly List<string> Peeked = new(); public readonly List<(float t, PeekyCue c, string at)> Log = new(); public float End; public PeekyBrain Brain; }
        static Night Hunt(HideHabit? habit, int seed, string place = "locker_a", string first = null, System.Func<float, PeekyBrain, bool> leaves = null, System.Func<string, bool> closed = null, float loud = 0, bool breath = false, Difficulty d = Difficulty.Creator)
        {
            var n = new Night(); var b = n.Brain = new PeekyBrain { Spots = Spots(), Difficulty = d }; b.Search.Closed = closed; b.Seed(seed); b.Reset(PeekyState.Chase); b.Know(new Vector3(0, 0, 3), Vector3.forward); var spot = Spots().First(x => x.Id == place); var s = new PeekySenses { Self = new Vector3(0, 0, -9), Player = spot.Pos, HidePos = spot.Pos, HideId = place, Family = spot.Family, Habit = habit, PlayerHidden = true, First = first, HoldingBreath = breath }; float t = 0;
            for (; t < 90; t += Dt)
            {
                s.HiddenFor = t + 5f; s.Noise = t > 6f ? loud : 0; if (leaves != null && s.PlayerHidden && leaves(t, b)) { s.PlayerHidden = false; s.HideId = null; s.Habit = null; s.Family = null; s.Player = new Vector3(0, 0, 60); } var o = b.Tick(Dt, s); n.All |= o.Cue; if (o.Cue != 0) n.Log.Add((t, o.Cue, b.Search.Current.Id)); if (b.Search.Phase == SearchPhase.Peek && (n.Peeked.Count == 0 || n.Peeked[^1] != b.Search.Current.Id)) n.Peeked.Add(b.Search.Current.Id);
                if ((o.Cue & (PeekyCue.Catch | PeekyCue.GaveUp)) != 0) break; if (o.Move is PeekyMove.Run or PeekyMove.Walk && Vector3.Distance(s.Self, o.Target) > o.StopAt) s.Self = Vector3.MoveTowards(s.Self, o.Target, o.Speed * Dt);
            }
            n.End = t; return n;
        }
        [Test] public void TheFirstTimeHeLooksSomewhereElse([Values(1, 2, 3, 4, 5, 6, 7, 8)] int seed) { var n = Hunt(HideHabit.Elsewhere, seed); Assert.IsTrue((n.All & PeekyCue.GaveUp) != 0); Assert.IsFalse(n.Peeked.Contains("locker_a")); Assert.IsTrue((n.All & PeekyCue.Touches) == 0); }
        [Test] public void TheSecondTimeAHandFromOutsideAndNeverMore([Values(1, 2, 3, 4, 5, 6, 7, 8)] int seed) { var n = Hunt(HideHabit.Touches, seed); Assert.IsTrue((n.All & PeekyCue.Catch) == 0); var x = n.Log.Where(l => (l.c & PeekyCue.Touches) != 0).ToList(); Assert.AreEqual(1, x.Count); Assert.AreEqual("locker_a", x[0].at); Assert.AreEqual("locker_a", n.Peeked[^1], "it is the last thing he does"); }
        [Test] public void TheThirdTimeThisKindFirstWithFiveSecondsOfWarning([Values(1, 2, 3, 4, 5, 6, 7, 8)] int seed)
        {
            var n = Hunt(HideHabit.LooksFirst, seed, first: "locker", breath: true); Assert.IsTrue(n.Peeked[0].StartsWith("locker")); Assert.IsTrue((n.All & PeekyCue.Catch) != 0, "a held breath does not help any more");
            float listens = n.Log.Last(l => (l.c & PeekyCue.Listens) != 0 && l.at == "locker_a").t, opens = n.Log.Last(l => (l.c & PeekyCue.Opens) != 0).t, caught = n.Log.Last(l => (l.c & PeekyCue.Catch) != 0).t; Assert.GreaterOrEqual(caught - listens, 4.9f); Assert.GreaterOrEqual(caught - opens, 1.9f); Assert.Greater(listens, 5f, "and he came slowly");
        }
        [Test] public void WhoeverLeavesWhileHeListensIsNotCaught() { var n = Hunt(HideHabit.LooksFirst, 3, first: "locker", leaves: (t, b) => b.Search.Phase == SearchPhase.Peek && b.Search.Current.Id == "locker_a" && b.Search.PeekTime > 1.8f); Assert.IsTrue((n.All & PeekyCue.Catch) == 0); }
        [Test] public void WhatHeHasLearnedReachesEveryRoom() { var n = Hunt(HideHabit.Elsewhere, 2, "booth_a", "locker"); Assert.IsTrue(n.Peeked[0].StartsWith("locker")); Assert.IsFalse(n.Peeked.Contains("booth_a")); Assert.IsTrue((n.All & PeekyCue.Listens) != 0); }
        [Test] public void NobodyOpensAnOccupiedPlace([Values(1, 2, 3, 4)] int seed) { var n = Hunt(null, seed, first: "locker", closed: id => id == "locker_a"); Assert.IsFalse(n.Peeked.Contains("locker_a")); Assert.IsTrue((n.All & PeekyCue.Catch) == 0); }
        [Test] public void NoiseInsideBringsHimAndOnlyBreathGivesAway() { var n = Hunt(HideHabit.Elsewhere, 5, loud: .8f, breath: true); Assert.IsTrue(n.Peeked.Contains("locker_a")); Assert.IsTrue((n.All & PeekyCue.Catch) == 0); n = Hunt(HideHabit.Elsewhere, 5, loud: .8f); Assert.IsTrue((n.All & PeekyCue.Catch) != 0); }
        [Test] public void EvenSeenThereIsMoreThanASecond()
        {
            var b = new PeekyBrain(); b.Reset(PeekyState.Chase); var s = new PeekySenses { Player = new Vector3(0, 0, 4), CanSee = true }; b.Tick(Dt, s); s.CanSee = false; s.PlayerHidden = true; s.HideId = "x"; s.HidePos = s.Player; float opens = -1, caught = -1; for (float t = 0; t < 8 && caught < 0; t += Dt) { var o = b.Tick(Dt, s); if ((o.Cue & PeekyCue.Opens) != 0) opens = t; if ((o.Cue & PeekyCue.Catch) != 0) caught = t; if (o.Move == PeekyMove.Run) s.Self = Vector3.MoveTowards(s.Self, o.Target, o.Speed * Dt); }
            Assert.IsTrue(b.SawHiding || caught > 0); Assert.Greater(opens, 0); Assert.Greater(caught - opens, 1f);
        }
        [Test] public void NearTheEndHeSitsDownOutsideAndWaitsForEver()
        {
            var b = new PeekyBrain { Permanent = true }; b.Reset(PeekyState.Chase); var s = new PeekySenses { Player = new Vector3(0, 0, 8), CanSee = true, Waits = true }; b.Tick(Dt, s); s.CanSee = false; s.PlayerHidden = true; s.HideId = "x"; s.HidePos = s.Player; var c = PeekyCue.None; void Go(float seconds) { for (float t = 0; t < seconds; t += Dt) { var o = b.Tick(Dt, s); c |= o.Cue; if (o.Move is PeekyMove.Run or PeekyMove.Walk && Vector3.Distance(s.Self, o.Target) > o.StopAt) s.Self = Vector3.MoveTowards(s.Self, o.Target, o.Speed * Dt); } }
            Go(300); Assert.IsTrue(b.Waiting); Assert.IsTrue((c & PeekyCue.Waits) != 0); Assert.IsTrue((c & (PeekyCue.Catch | PeekyCue.Opens)) == 0); s.PlayerHidden = false; s.HideId = null; s.CanSee = true; c = 0; Go(2.2f); Assert.IsTrue((c & PeekyCue.GetsUp) != 0); Assert.IsTrue((c & PeekyCue.Catch) == 0, "he has to get up first"); s.Player = new Vector3(0, 0, 9); Go(3f); Assert.IsTrue((c & PeekyCue.Catch) != 0);
        }
        [Test] public void HeWalksOffAndALookBringsHimBack()
        {
            var b = new PeekyBrain(); b.Reset(PeekyState.Search); b.Leave(new Vector3(0, 0, -20)); var s = new PeekySenses { Player = new Vector3(0, 0, 9) }; var c = PeekyCue.None; void Go(float seconds) { for (float t = 0; t < seconds; t += Dt) { var o = b.Tick(Dt, s); c |= o.Cue; if (o.Move == PeekyMove.Walk) s.Self = Vector3.MoveTowards(s.Self, o.Target, o.Speed * Dt); } } Go(3f); Assert.Less(s.Self.z, -4f); s.Centred = true; Go(2f); Assert.IsFalse(b.Leaving);
            b.Leave(new Vector3(0, 0, -20), true); Go(15f); Assert.IsTrue((c & PeekyCue.Left) != 0, "in a relief nothing holds him");
        }
    }

    public class HideWatchTests
    {
        static bool Run(HideWatch w, HideMemory m, float s, string place, string family, bool near = true, bool seen = false, bool marked = false) { bool n = false; for (float t = 0; t < s; t += .1f) n |= w.Tick(.1f, place, family, seen, marked, near, m); return n; }
        [Test] public void ThreeTimesTheSameKindAndHeKnowsIt()
        {
            var w = new HideWatch(); var m = new HideMemory(); var l = new List<HideHabit>(); foreach (var p in new[] { "locker_a", "locker_b", "locker_a" }) { Assert.IsTrue(Run(w, m, 20, p, "locker")); l.Add(w.Habit); Run(w, m, 3, null, null); } CollectionAssert.AreEqual(new[] { HideHabit.Elsewhere, HideHabit.Touches, HideHabit.LooksFirst }, l); Assert.AreEqual(3, m.Uses("locker"));
        }
        [Test] public void WithoutAHunterItIsOnlySitting() { var w = new HideWatch(); var m = new HideMemory(); Run(w, m, 60, "a", "booth", near: false); Assert.AreEqual(0, m.Uses("booth")); Assert.IsFalse(w.Counted); Run(w, m, 1, "a", "booth"); Assert.AreEqual(1, m.Uses("booth"), "he came while the player was in there"); }
        [Test] public void SeenOrOccupiedNeverCounts() { var w = new HideWatch(); var m = new HideMemory(); Run(w, m, 9, "a", "booth", seen: true); Run(w, m, 9, "a", "booth"); Run(w, m, 1, null, null); Run(w, m, 9, "b", "stall", marked: true); Assert.AreEqual(0, m.Uses("booth") + m.Uses("stall")); }
        [Test] public void CrouchingAlongCountersIsOneHiding() { var w = new HideWatch(); var m = new HideMemory(); for (int i = 0; i < 6; i++) { Run(w, m, 4, "hide_info", HideKinds.Cover); Run(w, m, 5, null, null); } Assert.AreEqual(1, m.Uses(HideKinds.Cover)); Run(w, m, 25, null, null); Run(w, m, 1, "x", HideKinds.Cover); Assert.AreEqual(1, m.Uses(HideKinds.Cover), "a second behind a counter is walking"); Run(w, m, 2, "x", HideKinds.Cover); Assert.AreEqual(2, m.Uses(HideKinds.Cover)); }
        [Test] public void AFigureStandsWhereItSawYouLast()
        {
            var l = new LastSight(); var self = new Vector3(9, 0, 9); Assert.AreEqual(self, l.Goal(false, Vector3.one, self), "it never saw anybody"); Assert.AreEqual(new Vector3(1, 0, 0), l.Goal(true, new Vector3(1, 0, 0), self)); Assert.AreEqual(new Vector3(1, 0, 0), l.Goal(false, new Vector3(5, 0, 0), self)); Assert.IsTrue(l.Hidden); Assert.AreEqual(new Vector3(6, 0, 0), l.Goal(true, new Vector3(6, 0, 0), self)); l.Forget(); Assert.AreEqual(self, l.Goal(false, Vector3.zero, self));
        }
        [Test] public void TheFigureInYourPlaceSitsLikeYou() { foreach (var f in new[] { "ballpit", "booth", "box", "curtain", "deaf", "locker", "rack", "rail", "row", "sheet", "stall", "under", "cover", "pose" }) foreach (float e in new[] { 0f, .3f, .7f, 1.1f, 1.6f }) Assert.IsTrue(Poses.Has(PoseSentence.Inside(f, e)), f); Assert.AreEqual("stand", PoseSentence.Inside("locker", 1.5f)); Assert.AreEqual("lie_front", PoseSentence.Inside("under", 2f)); Assert.AreEqual("copy_crouch", PoseSentence.Inside("box", .7f)); }
    }

    public class HandAndGazeTests
    {
        const float Dt = 1f / 30f; static HandCue Run(LedHand h, float s, bool looked, bool goal = true) { var c = HandCue.None; for (float t = 0; t < s; t += Dt) c |= h.Tick(Dt, looked, goal); return c; }
        [Test] public void LookingDrawsItBackAndLookingAwayBringsIt() { var h = new LedHand(); Assert.IsFalse(h.Take()); h.Offer(true); Run(h, 1, true); Assert.IsFalse(h.Take()); Run(h, .5f, false); Assert.IsFalse(h.Offered); Run(h, .5f, false); Assert.IsTrue(h.Take()); Assert.AreEqual(HandCue.Taken, Run(h, 30, false)); Assert.IsTrue(h.Held, "with somewhere to go it holds on"); Assert.IsTrue((Run(h, .2f, true) & HandCue.LetGo) != 0); Assert.IsFalse(h.Held); }
        [Test] public void WithoutAGoalItPullsThreeWaysAndOpens() { var h = new LedHand(); h.Offer(true); h.Take(); var ways = new HashSet<float>(); HandCue c = 0; for (float t = 0; t < 10.2f; t += Dt) { c |= h.Tick(Dt, false, false); if (h.Pull is { } p) ways.Add(p); } Assert.AreEqual(3, ways.Count); Assert.IsTrue((c & HandCue.LetGo) != 0); Assert.IsTrue(h.Offered, "and it is held out again"); Assert.IsTrue(h.Take()); }
        [Test] public void DannyLeadsAndHeFollowsHalfABeatLate()
        {
            var b = new PeekyBrain(); b.Set(PeekyState.Led); b.Hand.Offer(true); b.Lead(new Vector3(0, 0, 11)); var s = new PeekySenses { Player = new Vector3(0, 0, .9f) }; Assert.AreEqual(PeekyMove.Hold, b.Tick(Dt, s).Move); b.Hand.Take(); var c = PeekyCue.None; float started = -1; for (float t = 0; t < 40; t += Dt) { if (s.Player.z < 12f) s.Player.z += .7f * Dt; var o = b.Tick(Dt, s); c |= o.Cue; if (o.Move == PeekyMove.Follow) { if (started < 0) started = t; if (Vector3.Distance(s.Self, o.Target) > o.StopAt) s.Self = Vector3.MoveTowards(s.Self, o.Target, o.Speed * Dt); } Assert.Less(Vector3.Distance(s.Self, s.Player), 2.2f); }
            Assert.Greater(started, .6f); Assert.IsTrue((c & PeekyCue.HandTaken) != 0); Assert.IsTrue((c & PeekyCue.LedArrived) != 0); Assert.AreEqual(PeekyState.Led, b.State);
        }
        [Test] public void LettingGoIsNotTheEndOfIt() { var b = new PeekyBrain(); b.Set(PeekyState.Led); b.Hand.Offer(true); b.Hand.Take(); var s = new PeekySenses { Player = new Vector3(0, 0, 1), Centred = true }; var c = PeekyCue.None; for (int i = 0; i < 60; i++) c |= b.Tick(Dt, s).Cue; Assert.IsTrue((c & PeekyCue.LetGo) != 0); Assert.AreEqual(PeekyState.Led, b.State); s.Centred = false; for (int i = 0; i < 60; i++) b.Tick(Dt, s); Assert.IsTrue(b.Hand.Offered); }
        static int Meet(LookTally l, string beat, float on, float centred, float distance, List<string> to) { int r = 0; for (float t = 0; t < 8; t += .05f) { int x = l.Tick(.05f, beat, false, false, 9, out _); Assert.AreEqual(0, x); } for (float t = 0; t < on; t += .05f) { int x = l.Tick(.05f, beat, true, t < centred, distance, out var e); if (x != 0) { r = x; to.Add(e); } } return r; }
        [Test] public void EveryMeetingAsksOnce() { var l = new LookTally(); var e = new List<string>(); Assert.AreEqual(1, Meet(l, "c2.06", 5, 2, 9, e)); Assert.AreEqual(-1, Meet(l, "c2.06", 5, .2f, 9, e)); Assert.AreEqual(0, Meet(l, "c2.06", 5, 2, 9, e), "two chances, not three"); CollectionAssert.AreEqual(new[] { "c2.06.look_1", "c2.06.look_2" }, e); Assert.AreEqual(0, Meet(l, "c2.07", 5, 2, 9, e)); Assert.AreEqual(0, Meet(l, "c3.06", 5, 2, 30, e), "too far"); Assert.AreEqual(0, Meet(l, "c4.02", 5, .8f, 9, e), "in between is nothing"); }
    }

    public class SeamAndShopTests
    {
        [Test] public void LessThanASecondThenThePalm()
        {
            var s = new SeamLogic(); s.Set(Seam.Tears); float face = 0, both = 0, order = 0; for (float t = 0; t < 5; t += .01f) { if (s.Tick(.01f)) order = t; if (s.Face) { face += .01f; if (s.Palm > .99f) both += .01f; } } Assert.That(face, Is.InRange(.4f, .99f)); Assert.Less(both, .1f, "the palm covers it"); Assert.AreEqual(3f, order, .05f); Assert.AreEqual(Seam.Held, s.State); Assert.AreEqual(1f, s.Palm);
            s.Set(Seam.Pinned); Assert.AreEqual(0, s.Palm); Assert.That(s.Open, Is.InRange(.02f, .2f)); s.Set(Seam.Whole); Assert.AreEqual(0, s.Open);
        }
        [Test] public void AWhirThenOneScrapeAndNeverInSight()
        {
            var m = new ShopMove("a", "b"); var l = new List<int>(); for (float t = 0; t < 5; t += .05f) { int x = m.Tick(.05f, false); if (x != 0) l.Add(x); } CollectionAssert.AreEqual(new[] { 1, 2 }, l); Assert.IsTrue(m.Over);
            m = new ShopMove("a", "b"); l.Clear(); for (float t = 0; t < 8; t += .05f) { int x = m.Tick(.05f, t > .5f && t < 6f); if (x == 2) Assert.Greater(t, 5.9f); if (x != 0) l.Add(x); } CollectionAssert.AreEqual(new[] { 1, 2 }, l); m = new ShopMove("a", "b"); for (float t = 0; t < 60; t += .05f) Assert.AreEqual(0, m.Tick(.05f, true)); Assert.IsTrue(m.Over, "at some point he leaves it");
        }
    }

    public class SeatedTests
    {
        static SeatedLogic House() { var l = new List<(Vector3, float)>(); for (int r = 0; r < 6; r++) for (int i = 0; i < 10; i++) l.Add((new Vector3(r * 1.35f, 0, i * .6f), -90f)); return new SeatedLogic(l, 5); }
        static float Away(SeatedLogic h) => h.All.Max(s => Mathf.Abs(s.HeadYaw)); static int Run(SeatedLogic h, float s, bool dark, Vector3? watch, Vector3? player, float loud, System.Func<Vector3, bool> seen = null) { int n = 0; for (float t = 0; t < s; t += .05f) if (h.Tick(.05f, dark, watch, player, loud, seen) >= 0) n++; return n; }
        [Test] public void HeadsTurnInDarkFramesOnly() { var h = House(); Assert.AreEqual(60, h.Count); Assert.AreEqual(6, h.Rows); var p = new Vector3(3, 0, -3); Run(h, 20, false, p, p, .3f); Assert.Less(Away(h), 6f, "in the light nobody moves"); Run(h, 1, true, p, p, 0); Assert.Greater(Away(h), 40f); var yaw = h.All.Select(s => s.HeadYaw).ToArray(); Run(h, 20, false, null, p, .3f); CollectionAssert.AreEqual(yaw, h.All.Select(s => s.HeadYaw).ToArray(), "they stay as they are"); Run(h, 1, true, null, p, 0); Assert.Less(Away(h), 6f, "back to the film"); }
        [Test] public void TheyLookAtWhomTheyWatchAsFarAsANeckGoes() { var h = House(); var p = new Vector3(-4, 0, 2.7f); Run(h, 1, true, p, null, 0); foreach (var s in h.All) Assert.Less(Mathf.Abs(Qx.Delta(s.Yaw + s.HeadYaw, Qx.YawOf(p - s.Pos))), 4f); Run(h, 1, true, new Vector3(30, 0, 2.7f), null, 0); Assert.LessOrEqual(Away(h), SeatedLogic.HeadLimit + 3f); }
        [Test] public void WhoeverMovesInTheDarkIsHeard() { var h = House(); var p = new Vector3(3, 0, -3); Run(h, 2, true, null, p, 0); Assert.IsFalse(h.Heard); Assert.Less(Away(h), 6f); Run(h, 1, false, null, p, .3f); Run(h, .25f, true, null, p, .3f); Assert.IsFalse(h.Heard, "a moment to stop"); Run(h, 1f, true, null, p, .3f); Assert.IsTrue(h.Heard); Assert.Greater(Away(h), 40f); }
        [Test] public void WhoeverRunsMakesThemStandRowByRow() { var h = House(); var p = new Vector3(7.5f, 0, -1); Assert.AreEqual(0, Run(h, 20, false, null, p, .3f)); int n = Run(h, 2.2f, false, null, p, 1f, _ => false); Assert.That(n, Is.InRange(2, 4)); Assert.IsTrue(h.All.Where(s => s.Row == h.Rows - 1).All(s => s.Up), "the nearest first"); Run(h, 20, false, null, p, 1f, _ => false); Assert.AreEqual(h.Rows, h.RowsUp); }
        [Test] public void NobodyStandsUpInFrontOfOnesEyes() { var h = House(); var p = new Vector3(7.5f, 0, -1); Assert.AreEqual(0, Run(h, 5, false, null, p, 1f, _ => true)); Assert.Greater(Run(h, 3, true, null, p, 0, _ => true), 0, "but in the dark frame they do"); }
        [Test] public void TheHallHasItsSeats() { var l = Layout.Load(); var s = SeatedLogic.SeatsOf(l, "cinema"); if (s.Count == 0) Assert.Ignore("no cinema seats in this layout"); Assert.GreaterOrEqual(s.Count, 60); var r = l.Rooms["cinema"]; foreach (var (p, yaw) in s) Assert.IsTrue(r.XZ.Contains(new Vector2(p.x, p.z))); Assert.AreEqual(60, new SeatedLogic(s, 1).Count); var screen = l.Get("cinema_screen").Pos; foreach (var (p, yaw) in s) Assert.Less(Mathf.Abs(Qx.Delta(yaw, Qx.YawOf(screen - p))), 75f, "they face the screen"); }
    }

    /// <summary>Section 7 of the player mind: a breath is a breath.</summary>
    public class ReliefTests
    {
        static void Run(Director d, float s, float threat, float panic = 0) { for (float t = 0; t < s; t += .1f) d.Tick(.1f, threat, panic, false, false, false); }
        static Director Relieved() { var d = new Director(); Run(d, 20, 1, 1); for (int i = 0; i < 400 && !d.Relieving; i++) Run(d, .1f, 1, 1); Assert.IsTrue(d.Relieving); return d; }
        [Test] public void OnlyQuietSecondsCount() { var d = Relieved(); Run(d, 100, .3f); Assert.IsTrue(d.Relieving); Assert.Less(d.PhaseTime, 1f); Run(d, 27, .1f); Assert.IsTrue(d.Relieving); Run(d, 24, .1f); Assert.IsFalse(d.Relieving); }
        [Test] public void AStrainedPlayerGetsSeventySeconds() { var d = Relieved(); d.Strain = .8f; Run(d, 66, 0); Assert.IsTrue(d.Relieving); Run(d, 6, 0); Assert.IsFalse(d.Relieving); }
        [Test] public void FourMinutesOfBuildingUpEndWithoutAPeak() { var d = new Director(); Run(d, 235, .5f); Assert.AreEqual(TensionPhase.Build, d.Phase); Run(d, 12, .5f); Assert.AreEqual(TensionPhase.Relief, d.Phase); }
        [Test] public void AShortBreathInBetweenStartsTheFourMinutesAnew() { var d = new Director(); Run(d, 200, .5f); Run(d, 12, 0); Assert.Less(d.Tension, .3f); Run(d, 200, .5f); Assert.AreEqual(TensionPhase.Build, d.Phase); }
        [Test] public void TheGreatChaseHasNoneAndThreeMinutesFollow()
        {
            var d = new Director(); d.Beat("c5.01", false); Run(d, 600, 1, 1); Assert.IsFalse(d.Relieving); d.Beat("c5.02", true); Run(d, 400, .5f); Assert.IsFalse(d.Relieving); d.Beat("c5.03", false); Assert.IsFalse(d.Relieving); d.Beat("c5.04", false); Assert.IsTrue(d.Relieving); Run(d, 100, .4f); Run(d, 175, 0); Assert.IsTrue(d.Relieving); Run(d, 6, 0); Assert.IsFalse(d.Relieving);
        }
        [Test] public void NothingNewBeginsAndAPlannedHuntDoes() { var d = Relieved(); Run(d, 9, 0); Assert.IsFalse(d.MayAppear(false)); d.Beat("c4.05", false); Assert.IsTrue(d.Relieving); d.Beat("c4.06", true); Assert.IsFalse(d.Relieving); Assert.IsTrue(d.MayAppear(false)); }
        [Test] public void WhoeverHuntsLetsGoWithinTenSeconds() { var r = new LetGoRule(); float t = 0; while (!r.Tick(.1f, true, true, true)) t += .1f; Assert.Less(t, Director.LetGoWithin); t = 0; while (!r.Tick(.1f, true, true, false)) t += .1f; Assert.Less(t, 3f); for (int i = 0; i < 600; i++) { Assert.IsFalse(r.Tick(.1f, false, true, false)); Assert.IsFalse(r.Tick(.1f, true, false, false)); } }
        [Test] public void WhoIsSentInABreathStaysForThisOneOnly() { var s = new SentAnyway(); s.Sent(false); Assert.IsFalse(s.On, "sent before it, the relief holds for him"); s.Sent(true); s.Tick(true); Assert.IsTrue(s.On); s.Tick(false); s.Tick(true); Assert.IsFalse(s.On, "and so does the next one"); }
        [Test] public void EveryThirtyQuietSecondsSomethingLetsGo() { var d = Relieved(); d.Strain = .9f; int n = 0; for (int i = 0; i < 690; i++) { d.Tick(.1f, 0, 0, false, false, false); if (d.Eased()) n++; } Assert.AreEqual(2, n); }
        [Test] public void AfterADeathTheBeatIsThereButSlow() { var d = new Director(); d.Revived(); Assert.IsFalse(d.Relieving); Assert.Less(d.Pace, .7f); Run(d, 40, 0); Assert.Greater(d.Pace, .8f); }
    }
}
