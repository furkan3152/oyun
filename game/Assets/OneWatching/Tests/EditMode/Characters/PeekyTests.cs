using System.Collections.Generic;
using NUnit.Framework;
using OneWatching.Chars;
using UnityEngine;
namespace OneWatching.Tests.Characters
{
    using Rng = OneWatching.Chars.Rng; // the dice of a figure, not the dice of the night
    public class AttentionTests
    {
        const float Dt = 1f / 60f;
        static AttentionEvent Run(Attention a, float seconds, bool centred, float dwell = .6f) { var e = AttentionEvent.None; for (float t = 0; t < seconds; t += Dt) e |= a.Tick(Dt, centred, dwell); return e; }
        [Test] public void GlanceUnderTheDwellTimeIsSafe() { var a = new Attention(); for (int i = 0; i < 6; i++) { Run(a, .5f, true); Run(a, .4f, false); } Assert.AreEqual(0, a.Value); Assert.IsFalse(a.Feeding); }
        [Test] public void BlinkDoesNotEndAStare() { var a = new Attention(); Run(a, .5f, true); Run(a, .08f, false); var e = Run(a, .1f, true); Assert.IsTrue((e & AttentionEvent.FocusGained) != 0); }
        [Test] public void StareFeedsAndLookingAwayStarves() { var a = new Attention(); Run(a, 4f, true); Assert.Greater(a.Value, .95f); float v = a.Value; Run(a, 3f, false); Assert.Less(a.Value, v - .25f); }
        [Test] public void IgnoredHeStepsBackEveryTwoSecondsThenPerformsOnce()
        {
            var a = new Attention(); int back = 0, due = 0; for (int i = 0; i < 60 * 30; i++) { var e = a.Tick(Dt, false, .6f); if ((e & AttentionEvent.StepBack) != 0) back++; if ((e & AttentionEvent.PerformDue) != 0) { due++; Assert.AreEqual(20f, i * Dt, .1f); } }
            Assert.AreEqual(1, due); Assert.AreEqual(14, back, 1);
        }
        [Test] public void LookedSecondsIsTheTrueTime() { var a = new Attention(); Run(a, 4.2f, true); Assert.AreEqual(4.2f, a.LookedSeconds, .05f); Assert.AreEqual(4.2f, a.LongestStare, .05f); }
        [Test] public void SettingALowerValueDoesNotCountAsALook() { var a = new Attention(); a.Set(.8f); Run(a, 1f, false); a.Set(.2f); Run(a, .1f, false); Assert.Greater(a.IgnoredFor, .4f); }
    }

    public class PeekyBrainTests
    {
        const float Dt = 1f / 30f;
        static PeekySenses S(float dist, bool centred = false, bool sees = true) => new() { Self = Vector3.zero, Player = new Vector3(0, 0, dist), Centred = centred, CanSee = sees };
        static PeekyCue Run(PeekyBrain b, float seconds, PeekySenses s) { var c = PeekyCue.None; for (float t = 0; t < seconds; t += Dt) c |= b.Tick(Dt, s).Cue; return c; }

        [Test] public void ComesWhileWatchedAndStopsAtArmsLength()
        {
            var b = new PeekyBrain { Lethal = false }; b.Reset(PeekyState.Approach); var s = S(12f, true); for (float t = 0; t < 40; t += Dt) { var o = b.Tick(Dt, s); if (o.Move == PeekyMove.Walk) s.Self = Vector3.MoveTowards(s.Self, s.Player, o.Speed * Dt); }
            Assert.AreEqual(PeekyBrain.ArmsLength, Vector3.Distance(s.Self, s.Player), .12f);
        }
        [Test] public void NeverCatchesWhenHeMayNot([Values] PeekyState st) { var b = new PeekyBrain { Lethal = false }; b.Reset(st); Assert.IsTrue((Run(b, 30f, S(.8f, true)) & PeekyCue.Catch) == 0); }
        [Test] public void IgnoredInDisplayHePerformsAndNeverKills() { var b = new PeekyBrain(); b.Reset(PeekyState.Display); Run(b, 21f, S(1f)); Assert.AreEqual(PeekyState.Perform, b.State); Assert.IsTrue((Run(b, 60f, S(1f)) & PeekyCue.Catch) == 0); }
        [Test] public void LookingEndsThePerformance() { var b = new PeekyBrain(); b.Reset(PeekyState.Lurk); Run(b, 21f, S(6f)); Assert.AreEqual(PeekyState.Perform, b.State); Run(b, 1f, S(6f, true)); Assert.AreEqual(PeekyState.Lurk, b.State); }
        [Test] public void PerformancesFollowTheOrderTheFirstTime() { var p = new PerformScript(); p.Begin(3); var l = new List<PerformAct>(); for (int i = 0; i < 60 * 60; i++) { var a = p.Tick(1 / 60f); if (a != PerformAct.None) l.Add(a); } CollectionAssert.AreEqual(new[] { PerformAct.Tap, PerformAct.Buzz, PerformAct.Clap, PerformAct.Mimic }, l.GetRange(0, 4)); for (int i = 1; i < l.Count; i++) Assert.AreNotEqual(l[i - 1], l[i]); }
        [Test] public void GraceMeansNoCatchAndNoAdvance() { var b = new PeekyBrain(); b.Reset(PeekyState.Approach); var s = S(1f, true); s.Grace = true; Assert.IsTrue((Run(b, 6f, s) & PeekyCue.Catch) == 0); }
        [Test] public void LosesAPlayerHeCannotSee() { var b = new PeekyBrain(); b.Reset(PeekyState.Chase); b.Know(new Vector3(0, 0, 9), Vector3.forward); Run(b, 6f, S(30f, false, false)); Assert.AreEqual(PeekyState.Search, b.State); }
        [Test] public void PermanentChaseNeverSearchesWhileYouAreInTheOpen() { var b = new PeekyBrain { Permanent = true }; b.Reset(PeekyState.Chase); Run(b, 40f, S(30f, false, false)); Assert.AreEqual(PeekyState.Chase, b.State); }
        [Test] public void WitnessedHidingIsNotHiding()
        {
            var b = new PeekyBrain(); b.Reset(PeekyState.Chase); Run(b, .5f, S(5f)); var s = S(5f, false, false); s.PlayerHidden = true; s.HideId = "h"; s.HidePos = s.Player; var c = PeekyCue.None; for (float t = 0; t < 8; t += Dt) { var o = b.Tick(Dt, s); c |= o.Cue; if (o.Move == PeekyMove.Run) s.Self = Vector3.MoveTowards(s.Self, o.Target, o.Speed * Dt); }
            Assert.IsTrue((c & PeekyCue.Catch) != 0);
        }
        [Test] public void WhereHeLearnsNobodyKillsHim()
        {
            foreach (bool learns in new[] { true, false })
            {
                var b = new PeekyBrain { Learns = learns }; b.Reset(PeekyState.Chase); var c = PeekyCue.None; for (float t = 0; t < 4; t += Dt) c |= b.Tick(Dt, S(.8f)).Cue; Assert.AreEqual(!learns, (c & PeekyCue.Catch) != 0);
                var m = new MannequinBrain(1) { State = MannequinState.Hunting, Learns = learns }; bool grabs = false; for (float t = 0; t < 4; t += Dt) grabs |= (m.Tick(new MannequinSenses { GazeAngle = 170f, Light = 1f, Token = true, PathDistance = .8f, Dt = Dt }) & MannequinCue.Grab) != 0; Assert.AreEqual(!learns, grabs);
            }
        }
        [Test] public void NobodyIsCaughtThroughAWall()
        {
            // behind a grille he cannot pass: he searches, no way leads there, and whoever breathes in there is not found from outside
            var spots = new List<SearchSpot> { new() { Id = "h", Pos = new(0, 0, 9), IsHide = true } }; var b = new PeekyBrain { Spots = spots }; b.Reset(PeekyState.Chase); b.Know(new Vector3(0, 0, 2), Vector3.forward); var s = S(9f, false, false); s.PlayerHidden = true; s.HideId = "h"; s.HidePos = s.Player; var c = PeekyCue.None; Run(b, 1.5f, S(9f, false, false));
            for (float t = 0; t < 60; t += Dt) { var o = b.Tick(Dt, s); c |= o.Cue; if (o.Move is PeekyMove.Run or PeekyMove.Walk) { if (o.Target.z > 5f) b.Unreachable(); else s.Self = Vector3.MoveTowards(s.Self, o.Target, o.Speed * Dt); } } Assert.IsFalse((c & PeekyCue.Catch) != 0); Assert.IsTrue((c & PeekyCue.GaveUp) != 0);
            // he saw him climb in, and still there is no way: after a while he lets it be
            b = new PeekyBrain(); b.Reset(PeekyState.Chase); s = S(7f); Run(b, .5f, s); s.CanSee = false; s.PlayerHidden = true; s.HideId = "h"; s.HidePos = s.Player; c = PeekyCue.None; for (float t = 0; t < 6; t += Dt) { var o = b.Tick(Dt, s); c |= o.Cue; if (o.Move == PeekyMove.Run) b.Unreachable(); } Assert.IsFalse((c & PeekyCue.Catch) != 0); Assert.IsTrue((c & PeekyCue.GaveUp) != 0); Assert.AreEqual(PeekyState.Lurk, b.State);
        }
        [Test] public void HidingOutOfSightWithHeldBreathWorks()
        {
            var spots = new List<SearchSpot> { new() { Id = "h", Pos = new(0, 0, 6), IsHide = true } }; var b = new PeekyBrain { Spots = spots }; b.Reset(PeekyState.Search); b.Know(new Vector3(0, 0, 4), Vector3.forward); b.Reset(PeekyState.Chase); b.Know(new Vector3(0, 0, 4), Vector3.forward);
            var s = S(6f, false, false); s.PlayerHidden = true; s.HideId = "h"; s.HidePos = s.Player; var c = PeekyCue.None; for (float t = 0; t < 60; t += Dt) { s.HoldingBreath = b.State == PeekyState.Search && b.Search.Phase == SearchPhase.Peek; var o = b.Tick(Dt, s); c |= o.Cue; if (o.Move is PeekyMove.Run or PeekyMove.Walk) s.Self = Vector3.MoveTowards(s.Self, o.Target, o.Speed * Dt); }
            Assert.IsTrue((c & PeekyCue.SearchStart) != 0); Assert.IsTrue((c & PeekyCue.Catch) == 0); Assert.IsTrue((c & PeekyCue.GaveUp) != 0);
        }
        [Test] public void LedHandIsDroppedByLooking() { var b = new PeekyBrain(); b.Reset(PeekyState.Led); b.LeadTarget = new Vector3(20, 0, 0); Assert.IsTrue((Run(b, 5f, S(1f)) & PeekyCue.LetGo) == 0); Assert.IsTrue((Run(b, 1f, S(1f, true)) & PeekyCue.LetGo) != 0); }
        [Test] public void WhisperCountsDistanceChangesOnce() { var b = new PeekyBrain { Lethal = false }; b.Reset(PeekyState.Lurk); int n = 0; for (float d = 20f; d > 2f; d -= .02f) if ((b.Tick(Dt, S(d)).Cue & PeekyCue.CloserBand) != 0) n++; Assert.AreEqual(5, n); }
        [Test] public void JitterOnABandEdgeIsSilent() { var b = new PeekyBrain { Lethal = false }; b.Reset(PeekyState.Lurk); b.Tick(Dt, S(8f)); int n = 0; for (int i = 0; i < 200; i++) if ((b.Tick(Dt, S(8f + (i % 2 == 0 ? .2f : -.2f))).Cue & (PeekyCue.CloserBand | PeekyCue.FartherBand)) != 0) n++; Assert.LessOrEqual(n, 1); }
        [Test] public void ThirdSlamHeOpensTheDoorSlowly() { var d = new DoorRule(); var a = d.Hit(); var b = d.Hit(); var c = d.Hit(); Assert.IsTrue(a.Knock && b.Knock && !a.Slowly && !b.Slowly); Assert.IsTrue(c.Slowly && !c.Knock); Assert.Greater(c.OpenSeconds, 2f); }
    }

    public class InspectTests
    {
        static InspectEvent Run(InspectLogic i, float seconds, bool posing = true, float back = 0) { var e = InspectEvent.None; for (float t = 0; t < seconds && i.Active; t += .02f) e |= i.Tick(.02f, posing, back); return e; }
        [Test] public void ThreeTellsAreCaughtTwoOnLost([Values] Difficulty d) { var i = new InspectLogic(); i.Begin(d); Run(i, 2f); int n = 0; while (i.Active) { i.Tell(); Run(i, 1.2f); n++; } Assert.AreEqual(d == Difficulty.Lost ? 2 : 3, n); }
        [Test] public void OneSlipIsOneTell() { var i = new InspectLogic(); i.Begin(Difficulty.Creator); Run(i, 2f); for (int k = 0; k < 20; k++) { i.Tell(); i.Tick(.02f, true, 0); } Assert.AreEqual(1, i.Tells); }
        [Test] public void StandingStillIsDoneAfterTheCap() { var i = new InspectLogic(); i.Begin(Difficulty.Lost); Assert.IsTrue((Run(i, 21f) & InspectEvent.Done) != 0); }
        [Test] public void SteppingDownIsCaught() { var i = new InspectLogic(); i.Begin(Difficulty.Viewer); Assert.IsTrue((Run(i, 3f, false) & InspectEvent.Caught) != 0); }
        [Test] public void TurningTheChinBackIsATell() { var i = new InspectLogic(); i.Begin(Difficulty.Creator); Run(i, 2f); i.HoldChin(); Run(i, 1f, true, 3f); Assert.AreEqual(0, i.Tells); Run(i, 1f, true, 9f); Assert.AreEqual(1, i.Tells); }
        [Test] public void JingleLeavesNoPauseLongerThanTheLungs() { Assert.Less(InspectLogic.JingleEvery, 9.5f); }
    }

    public class SearchTests
    {
        static readonly List<SearchSpot> spots = new() { new() { Id = "near", Pos = new(3, 0, 0), IsHide = true }, new() { Id = "mid", Pos = new(8, 0, 1), IsHide = true }, new() { Id = "room", Pos = new(5, 0, 3) }, new() { Id = "far", Pos = new(40, 0, 0), IsHide = true }, new() { Id = "above", Pos = new(3, 5, 0), IsHide = true } };
        [Test] public void VisitsPlausiblePlacesOnly() { for (int seed = 0; seed < 60; seed++) { var r = new Rng(seed); var p = new SearchPlanner(); p.Begin(spots, Vector3.zero, Vector3.right, Difficulty.Lost, ref r); for (int i = 0; i < 4000 && p.Phase != SearchPhase.GaveUp; i++) { Assert.AreNotEqual("far", p.Current.Id); Assert.AreNotEqual("above", p.Current.Id); p.Arrived(); p.Tick(.05f, false, false, Difficulty.Lost); } Assert.AreEqual(SearchPhase.GaveUp, p.Phase); } }
        /// <summary>Against the clock: the same night, the same search, to the last place.</summary>
        [Test] public void TheSameSeedSearchesTheSameWay()
        {
            static List<string> Way(int night) { var r = new Rng(OneWatching.Rng.For(night, "c2.04", "peeky").Seed); var p = new SearchPlanner(); p.Begin(spots, Vector3.zero, Vector3.right, Difficulty.Lost, ref r); var l = new List<string>(); for (int i = 0; i < 4000 && p.Phase != SearchPhase.GaveUp; i++) { string at = p.Current.Id; if (l.Count == 0 || l[l.Count - 1] != at) l.Add(at); p.Arrived(); p.Tick(.02f, false, false, Difficulty.Lost); } l.Add(p.Phase.ToString()); return l; }
            for (int night = 1; night <= 60; night++) CollectionAssert.AreEqual(Way(night), Way(night)); CollectionAssert.AreEqual(Way(OneWatching.Rng.TheNight), Way(OneWatching.Rng.TheNight));
        }
        [Test] public void NoiseMovesTheSearch() { var r = new Rng(1); var p = new SearchPlanner(); p.Begin(spots, Vector3.zero, Vector3.right, Difficulty.Creator, ref r); p.Heard(new Vector3(9, 0, 9)); Assert.AreEqual(new Vector3(9, 0, 9), p.Current.Pos); }
        [Test] public void HeldBreathIsNeverFound() { var r = new Rng(1); var p = new SearchPlanner(); p.Begin(spots, new Vector3(3, 0, 0), Vector3.zero, Difficulty.Lost, ref r); for (int i = 0; i < 4000 && p.Phase != SearchPhase.GaveUp; i++) { p.Arrived(); p.Tick(.05f, true, true, Difficulty.Lost); Assert.AreNotEqual(SearchPhase.Found, p.Phase); } }
        [Test] public void BreathingIsFound() { var r = new Rng(1); var p = new SearchPlanner(); p.Begin(spots, new Vector3(3, 0, 0), Vector3.zero, Difficulty.Viewer, ref r); for (int i = 0; i < 4000 && p.Phase != SearchPhase.Found && p.Phase != SearchPhase.GaveUp; i++) { p.Arrived(); p.Tick(.05f, true, false, Difficulty.Viewer); } Assert.AreEqual(SearchPhase.Found, p.Phase); }
        [Test] public void AFavouriteHideGetsMoreLikely() { var p = new SearchPlanner(); float a = p.Score(spots[1]); p.Remember("mid"); p.Remember("mid"); Assert.Greater(p.Score(spots[1]), a * 1.8f); }
    }

    /// <summary>The number the whole finale stands on: a clean run keeps about a second, a sloppy one without doors does not.</summary>
    public class ChaseTests
    {
        [Test] public void CleanRunWithDoorsEscapes([Values] Difficulty d) { var s = new ChaseSim(); s.Run(d, 1f, true, false); System.Console.WriteLine($"{d} clean+doors min {s.MinLead:0.00} end {s.Lead:0.00}"); Assert.IsFalse(s.Caught); Assert.That(s.MinLead, Is.InRange(.35f, 2.2f)); }
        [Test] public void CreatorForgivesSmallMistakes() { for (int seed = 0; seed < 12; seed++) { var s = new ChaseSim(); s.Run(Difficulty.Creator, .97f, true, false, seed: seed); Assert.IsFalse(s.Caught, "seed " + seed); } }
        [Test] public void ViewerForgivesSloppyRuns() { for (int seed = 0; seed < 12; seed++) { var s = new ChaseSim(); s.Run(Difficulty.Viewer, .93f, true, false, seed: seed); Assert.IsFalse(s.Caught, "seed " + seed); } }
        [Test] public void LookingBackCostsLead() { var a = new ChaseSim(); a.Run(Difficulty.Creator, 1f, true, false); var b = new ChaseSim(); b.Run(Difficulty.Creator, 1f, true, true); System.Console.WriteLine($"look back: {a.MinLead:0.00} -> {b.MinLead:0.00} caught {b.Caught}"); Assert.Less(b.MinLead, a.MinLead); }
        [Test] public void WalkingIsCaught() { var s = new ChaseSim(); s.Run(Difficulty.Viewer, .6f, false, false); Assert.IsTrue(s.Caught); }
        [Test, Explicit] public void Table() { foreach (Difficulty d in System.Enum.GetValues(typeof(Difficulty))) foreach (float k in new[] { 1f, .97f, .93f, .88f }) foreach (bool doors in new[] { true, false }) { int c = 0; float m = 0, t = 0; for (int i = 0; i < 40; i++) { var s = new ChaseSim(); s.Run(d, k, doors, false, seed: i); if (s.Caught) c++; m += s.MinLead; t += s.Time; } System.Console.WriteLine($"{d,-8} skill {k:0.00} doors {doors,-5} caught {c}/40 min lead {m / 40:0.00} s, {t / 40:0} s"); } }
        [Test] public void EaseHelps() { var a = new ChaseSim(); a.Run(Difficulty.Creator, .95f, false, false); var b = new ChaseSim(); b.Run(Difficulty.Creator, .95f, false, false, ease: .85f); Assert.IsFalse(b.Caught); System.Console.WriteLine($"no doors .95: caught {a.Caught} {a.MinLead:0.00}; eased {b.MinLead:0.00}"); }
    }
    public class PathRunnerTests
    {
        [Test] public void ReachesTheEndAndStops() { var r = new PathRunner(); r.Place(Vector3.zero, 0); r.SetPath(new List<Vector3> { new(0, 0, 4), new(4, 0, 4) }); bool done = false; for (int i = 0; i < 2000 && !done; i++) done = r.Tick(.016f, 5f, .5f); Assert.IsTrue(done); Assert.AreEqual(3.5f, r.Pos.x, .1f); }
        [Test] public void BrakesForCorners() { var r = new PathRunner(); r.Place(Vector3.zero, 0); r.SetPath(new List<Vector3> { new(0, 0, 20), new(20, 0, 20) }); float at = 9; for (int i = 0; i < 4000 && r.Pos.x < 1; i++) { r.Tick(.016f, 5f); if (r.Pos.z > 19.7f && r.Pos.x < .3f) at = Mathf.Min(at, r.Speed); } Assert.Less(at, 2.6f); }
        [Test] public void EightTimesSpeedLandsInTheSamePlace() { Vector3 Go(float dt) { var r = new PathRunner(); r.Place(Vector3.zero, 0); r.SetPath(new List<Vector3> { new(0, 0, 8), new(8, 0, 8) }); for (int i = 0; i < 3000; i++) if (r.Tick(dt, 3f)) break; return r.Pos; } Assert.Less(Vector3.Distance(Go(.016f), Go(.13f)), .05f); }
    }
}
