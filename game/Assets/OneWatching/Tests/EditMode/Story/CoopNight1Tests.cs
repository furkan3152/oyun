using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>The small rules of the first stretch of the night for two, played without a scene.</summary>
    public sealed class CoopNight1Tests
    {
        const float Dt = 1f / 50f;
        [Test] public void EightScenesInOrderAndTheThreeSavesOfTheList()
        {
            var beats = new CoopNight1().Beats().ToList(); Assert.AreEqual(new[] { "co1.01_in_the_car", "co1.02_which_bed", "co1.03_make_camp", "co1.04_best_of_three", "co1.05_thirty", "co1.06_seventy_each", "co1.07_hold_it_still", "co1.08_one_person" }, beats.Select(b => b.Id).ToArray());
            Assert.AreEqual(new[] { "co1.01_in_the_car", "co1.03_make_camp", "co1.05_thirty" }, beats.Where(b => b.Checkpoint).Select(b => b.Id).ToArray());
        }

        [Test] public void NobodyIsConvictedByAShortStutter()
        {
            var g = new StatueGame(); for (float t = 0f; t < .15f; t += Dt) Assert.IsFalse(g.Judge(Dt, true, 1.2f)); for (float t = 0f; t < .2f; t += Dt) Assert.IsFalse(g.Judge(Dt, true, 0f)); for (float t = 0f; t < .15f; t += Dt) Assert.IsFalse(g.Judge(Dt, true, 1.2f)); Assert.AreEqual(0, g.Caught);
        }
        [Test] public void WhoeverMovesUnderHisEyesIsCaughtOnceNotTenTimes()
        {
            var g = new StatueGame(); int n = 0; for (float t = 0f; t < 1.5f; t += Dt) if (g.Judge(Dt, true, 1.2f)) n++; Assert.AreEqual(1, n); var h = new StatueGame(); for (float t = 0f; t < 20f; t += Dt) Assert.IsFalse(h.Judge(Dt, false, 2f)); // nobody looks: he may run
        }
        [Test] public void TheLoserSeeksAndADrawIsHers()
        {
            Assert.AreEqual(1, StatueGame.Seeker(StatueGame.Winner(4f, 2f))); Assert.AreEqual(0, StatueGame.Seeker(StatueGame.Winner(2f, 4f))); Assert.AreEqual(0, StatueGame.Winner(3f, 3.1f)); Assert.AreEqual(1, StatueGame.Seeker(0));
            Assert.AreEqual(2.5f, StatueGame.Along(new Vector3(9f, 7f, 2.5f), Vector3.zero, new Vector3(0f, 0f, 5f)), 1e-3f); Assert.AreEqual(5f, StatueGame.Along(new Vector3(0f, 0f, 40f), Vector3.zero, new Vector3(0f, 0f, 5f)), 1e-3f);
        }

        [Test] public void TheManWithTheLampsNeverRuns() { Assert.AreEqual(5f, LampRound.Leg(3f)); foreach (float way in new[] { 1f, 9.5f, 20f, 31f }) Assert.LessOrEqual(way / LampRound.Leg(way), LampRound.Pace + 1e-3f); }
        [Test] public void HeLooksIntoAPoorPlaceHePassesAndNotIntoAGoodOne()
        {
            bool F(float d, bool good, bool breath, float noise, bool hidden = true, bool sight = false) => LampRound.Finds(Vector3.zero, Vector3.forward, new Vector3(0f, 0f, d), hidden, good, breath, false, sight, noise);
            Assert.IsTrue(F(2f, false, false, 0f)); Assert.IsFalse(F(2f, false, true, 0f), "he holds his breath"); Assert.IsFalse(F(2f, true, false, 0f)); Assert.IsFalse(F(4f, false, false, 0f)); Assert.IsTrue(F(5f, true, false, .6f), "somebody laughs in the wardrobe"); Assert.IsTrue(F(6f, true, false, 0f, false, true), "he stands in the open"); Assert.IsFalse(F(6f, true, false, 0f, false, false), "behind a wall");
        }

        static readonly Vector3[] rails = { new(-15.3f, 0f, 16.9f), new(-21.6f, 0f, 16.6f), new(-12.6f, 0f, 16.4f), new(-24.6f, 0f, 15.8f) };
        /// <summary>Somebody walks through the shop for ten minutes and turns round whenever he likes. In no frame he is out of the coats in front of those eyes for longer than one step takes.</summary>
        [Test] public void TheOneWhoSeeksNeverSeesHimOutOfTheCoats()
        {
            var rng = new System.Random(7); var w = new CoatWalker(); Vector3 at = new(-18f, 0f, 20f), goal = at, look = Vector3.forward, him = rails[0]; float turn = 0f, yaw = 0f, bad = 0f; int outs = 0; w.StandAt(0);
            for (float t = 0f; t < 600f; t += Dt)
            {
                if ((goal - at).magnitude < .3f) goal = new Vector3(-28f + 17f * (float)rng.NextDouble(), 0f, 13f + 10f * (float)rng.NextDouble()); var step = (goal - at).normalized * 1.6f; at += step * Dt; if (rng.NextDouble() < Dt / 6f) turn = (float)rng.NextDouble() * 360f - 180f; float want = Mathf.Atan2(step.x, step.z) * Mathf.Rad2Deg + turn; if (rng.NextDouble() < Dt / 2f) turn = 0f; yaw = Mathf.MoveTowardsAngle(yaw, want, 240f * Dt); look = new Vector3(Mathf.Sin(yaw * Mathf.Deg2Rad), 0f, Mathf.Cos(yaw * Mathf.Deg2Rad));
                int r = CoatWalker.Wants(at, look, rails); if (r >= 0 && r != w.Rail && !w.Out && CoatWalker.Angle(at, look, him) > 60f) { w.StandAt(r); him = rails[r]; }
                var to = w.Tick(Dt, at, look, 1.6f, rails); him = Vector3.MoveTowards(him, to, (w.Out ? 1.35f : 3.5f) * Dt); if (w.Out) outs++; Assert.LessOrEqual((him - rails[w.Rail]).magnitude, 1.2f, "never further from the rail than he can step"); bad = CoatWalker.Angle(at, look, him) < 40f && (him - rails[w.Rail]).magnitude > .3f ? bad + Dt : 0f; Assert.LessOrEqual(bad, CoatWalker.StepIn, "t=" + t);
            }
            Assert.Greater(outs, 500, "he does walk behind him");
        }

        [Test] public void AJerkSlidesItAndArmsHoldIt()
        {
            var a = new WasherHold(); for (float t = 0f; t < 3f; t += Dt) Assert.AreEqual(WasherHold.Is.Still, a.Tick(Dt, 60f, true, false)); Assert.AreEqual(WasherHold.Is.Slides, a.Tick(Dt, 140f, true, false)); Assert.AreEqual(WasherHold.Is.Steady, a.Tick(Dt, 0f, true, true)); Assert.IsFalse(a.Sliding);
            var b = new WasherHold(); b.Tick(Dt, 140f, true, false); float s = 0f; WasherHold.Is now; do { now = b.Tick(Dt, 0f, true, false); s += Dt; } while (now == WasherHold.Is.Slides && s < 5f); Assert.AreEqual(WasherHold.Is.Falls, now); Assert.AreEqual(WasherHold.ToLean, s, .05f);
        }
        [Test] public void FortyTurnsComeBackInTwelveSeconds() { Assert.AreEqual(40f, WoundBack.At(0f), 1e-3f); Assert.AreEqual(0f, WoundBack.At(12f), 1e-3f); float was = 41f; for (float t = 0f; t <= 12f; t += .1f) { float n = WoundBack.At(t); Assert.LessOrEqual(n, was); Assert.Less(was - n, 1.2f, "slowly, politely"); was = n; } }
    }
}
