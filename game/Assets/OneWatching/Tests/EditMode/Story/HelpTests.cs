using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using OneWatching.Minigames;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>What the night does for somebody who does not know what to do, who does nothing, or who stopped in the middle.</summary>
    public class HelpTests
    {
        const float Dt = 1 / 30f; static MgLogic Make(MinigameKind k, int seed = 5) => MgLogic.Create(k, new MinigameArgs { Level = 1, Anchor = "x", Code = "0614", To = 1f }, Difficulty.Creator, seed);

        [Test] public void WhoeverDoesNothingIsToldAndThenShown()
        {
            var s = new StuckHand(); for (float t = 0f; t < StuckHand.Line - 1f; t += Dt) s.Tick(.2f, false, false, Dt); Assert.IsFalse(s.Tells); for (float t = 0f; t < 2f; t += Dt) s.Tick(.2f, false, false, Dt); Assert.IsTrue(s.Tells); Assert.IsFalse(s.Points);
            for (float t = 0f; t < 10f; t += Dt) s.Tick(.2f, false, false, Dt); Assert.IsTrue(s.Points); s.Tick(.4f, true, false, Dt); Assert.IsFalse(s.Tells, "something got done"); Assert.AreEqual(0f, s.Idle);
        }
        [Test] public void LookingBehindIsNotBeingStuck() { var s = new StuckHand(); s.Tick(0f, false, false, Dt); for (float t = 0f; t < 60f; t += Dt) s.Tick(0f, false, true, Dt); Assert.IsFalse(s.Tells); }
        [Test] public void LettingGoTooEarlyIsNoticedOnce()
        {
            var s = new StuckHand(); float p = 0f; int early = 0; for (int i = 0; i < 20; i++) { p += .01f; if (s.Tick(p, true, false, Dt)) early++; } Assert.AreEqual(0, early); for (int i = 0; i < 20; i++) { p = Mathf.Max(0f, p - .03f); if (s.Tick(p, false, false, Dt)) early++; } Assert.AreEqual(1, early);
            for (int i = 0; i < 20; i++) if (s.Tick(p, i % 2 == 0, false, Dt)) early++; Assert.AreEqual(1, early, "pressing without losing anything is no mistake");
        }
        [Test] public void TheLightShowsAPlaceThatIsReallyNext([Values(MinigameKind.Wires, MinigameKind.Fuses, MinigameKind.Projector)] MinigameKind k)
        {
            for (int seed = 0; seed < 8; seed++)
            {
                var g = Make(k, seed); var p = g.NextPart(); Assert.IsNotNull(p, $"seed {seed}"); float had = g.Progress; Vector2 hand = g.Ptr; g.NextPart(); Assert.AreEqual(had, g.Progress, "asking changes nothing"); Assert.AreEqual(hand, g.Ptr); Assert.AreEqual(0, g.Mistakes);
                int shown = 0; for (float t = 0f; t < 90f && !g.Done; t += Dt) { g.Tick(Dt, new MgInput { Digit = -1 }, true); if (g.NextPart() != null) shown++; } Assert.IsTrue(g.Done && g.Mistakes == 0, $"seed {seed}: asking in between must not disturb the work"); Assert.Greater(shown, 5); Assert.IsNull(g.NextPart());
            }
        }
        [Test] public void ACodeIsNeverGivenAway() { foreach (var k in new[] { MinigameKind.Keypad, MinigameKind.Breakers }) Assert.IsNull(Make(k).NextPart(), k.ToString()); }

        [Test] public void HeSpeaksSeldomAndNeverIntoSpeech()
        {
            var r = new BarkRule(); Assert.IsTrue(r.May("near", 10f)); r.Speech(10f); Assert.IsFalse(r.May("near", 12f)); Assert.IsTrue(r.May("near", 17f)); r.Said("near", 17f); Assert.IsFalse(r.May("hide", 60f), "between two of them"); Assert.IsTrue(r.May("hide", 118f)); Assert.IsFalse(r.May("near", 200f), "the same one again"); Assert.IsTrue(r.May("near", 260f));
            r.Said("near", 260f); r.Said("near", 510f); Assert.IsFalse(r.May("near", 5000f), "three in a night"); r.Clear(); Assert.IsTrue(r.May("near", 5000f));
        }
        [Test] public void AStepIsOnlyAStepWhenOneSeesIt() { Assert.IsTrue(BarkRule.Moved(8f, 5f)); Assert.IsFalse(BarkRule.Moved(8f, 7.5f)); Assert.IsFalse(BarkRule.Moved(20f, 12f), "too far to be sure"); Assert.IsNull(BarkRule.Looks(0f)); Assert.AreNotEqual(BarkRule.Looks(1f), BarkRule.Looks(-1f)); }

        // ---- the loop after death or quitting
        static readonly List<Vector3> way = new() { new(0, 5, 0), new(20, 5, 0), new(20, 5, 15), new(20, 0, 24), new(0, 0, 24), new(0, 0, 0), new(0, 5, -9) };
        [Test] public void HeGoesOnWhereHeWasAndTheHunterIsNotOnHim()
        {
            for (int i = 1; i < way.Count - 1; i++)
            {
                var at = way[i] + new Vector3(.6f, 0f, .4f); int near = LapWalk.Nearest(way, at); Assert.AreEqual(i, near); var to = LapWalk.Corner(way, near, at, 1, 3f); var behind = LapWalk.Corner(way, near, at, -1, 9f); Assert.Contains(to, way); Assert.Contains(behind, way); Assert.Greater((behind - at).magnitude, 8.9f, i.ToString()); Assert.Greater(way.IndexOf(to), way.IndexOf(behind));
            }
        }
        [Test] public void WhatIsBehindHimIsNotAskedAgain() { Assert.AreEqual(0f, LapWalk.Share(0, 6)); Assert.AreEqual(.5f, LapWalk.Share(0b000111, 6)); Assert.AreEqual(1f, LapWalk.Share(0b111111, 6)); Assert.AreEqual(1f, LapWalk.Share(-1, 6)); Assert.AreEqual(0f, LapWalk.Share(3, 0)); }
    }
}
