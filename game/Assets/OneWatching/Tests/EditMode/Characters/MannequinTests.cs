using System.Collections.Generic;
using NUnit.Framework;
using OneWatching.Chars;
using UnityEngine;
namespace OneWatching.Tests.Characters
{
    using Rng = OneWatching.Chars.Rng; // the dice of a figure, not the dice of the night
    public class MannequinBrainTests
    {
        static MannequinSenses S(float angle = 180, float dist = 8, float light = 1) => new() { GazeAngle = angle, PathDistance = dist, Light = light, Token = true, Dt = 1 / 60f };
        static int Steps(MannequinBrain b, MannequinSenses s, float seconds) { int n = b.Steps; for (float t = 0; t < seconds; t += s.Dt) b.Tick(s); return b.Steps - n; }
        [Test] public void NeverStepsWhileSeen() { var b = new MannequinBrain(1) { State = MannequinState.Hunting }; Assert.AreEqual(0, Steps(b, S(38), 60)); }
        [Test] public void StepsWhenUnseen() { var b = new MannequinBrain(1) { State = MannequinState.Hunting }; Assert.Greater(Steps(b, S(), 10), 5); }
        /** a hand on his shoulder while both of his are in a box: how long he has to look round */
        [Test] public void APatientOneWaitsAtHisBack() { float Grabs(float patience) { var b = new MannequinBrain(1) { State = MannequinState.Hunting, Patience = patience }; for (float t = 0; t < 9f; t += .02f) if ((b.Tick(new MannequinSenses { GazeAngle = 170f, Light = 1f, Token = true, PathDistance = .8f, Dt = .02f }) & MannequinCue.Grab) != 0) return t; return 99f; } float quick = Grabs(.7f), slow = Grabs(3f); Assert.Less(quick, 3f); Assert.AreEqual(2.3f, slow - quick, .2f); }
        [Test] public void PropsNeverMove() { var b = new MannequinBrain(1); Assert.AreEqual(0, Steps(b, S(), 30)); }
        [Test] public void AFlickOfTheEyesIsNotEnough() { var b = new MannequinBrain(1) { State = MannequinState.Hunting }; Steps(b, S(10), 2); int n = 0; for (int i = 0; i < 60; i++) { n += Steps(b, S(), .3f); n += Steps(b, S(10), .1f); } Assert.AreEqual(0, n); }
        [Test] public void EdgeJitterCannotBeUsedToMove() { var b = new MannequinBrain(1) { State = MannequinState.Hunting }; Steps(b, S(30), 1); int n = 0; for (int i = 0; i < 3000; i++) { b.Tick(S(i % 2 == 0 ? 39f : 45f)); n = b.Steps; } Assert.AreEqual(0, n); }
        [Test] public void DarkIsUnseenOnlyFromChapterThree() { var a = new MannequinBrain(1) { State = MannequinState.Hunting }; Assert.AreEqual(0, Steps(a, S(5, 8, 0), 10)); var b = new MannequinBrain(1) { State = MannequinState.Hunting }; var s = S(5, 8, 0); s.NeedsLight = true; Assert.Greater(Steps(b, s, 10), 3); }
        [Test] public void AShortFlickerIsNotDarkness() { var b = new MannequinBrain(1) { State = MannequinState.Hunting }; var on = S(5); on.NeedsLight = true; var off = on; off.Light = 0; int n = 0; for (int i = 0; i < 100; i++) { n += Steps(b, on, .2f); n += Steps(b, off, .2f); } Assert.AreEqual(0, n); }
        [Test] public void GrabNeedsTimeInReachAndNoEyes() { var b = new MannequinBrain(1) { State = MannequinState.Hunting }; var s = S(180, .9f); var c = MannequinCue.None; for (int i = 0; i < 40; i++) c |= b.Tick(s); Assert.IsTrue((c & MannequinCue.Grab) == 0); for (int i = 0; i < 60; i++) c |= b.Tick(s); Assert.IsTrue((c & MannequinCue.Grab) != 0); }
        [Test] public void NonLethalAndIdleNeverGrab() { foreach (bool idle in new[] { true, false }) { var b = new MannequinBrain(1) { State = MannequinState.Hunting, Lethal = idle }; var s = S(180, .9f); s.PlayerIdle = idle; for (int i = 0; i < 600; i++) Assert.IsTrue((b.Tick(s) & MannequinCue.Grab) == 0); } }
        [Test] public void StalkersKeepTheirDistance() { var b = new MannequinBrain(4) { State = MannequinState.Stalker }; float d = 12; for (int i = 0; i < 60 * 90; i++) if ((b.Tick(S(180, d)) & MannequinCue.Step) != 0) d -= b.StepSize(d); Assert.That(d, Is.InRange(MannequinBrain.StalkDistance - .01f, MannequinBrain.StalkDistance + .5f)); }
        [Test] public void EveryApproachLeavesAudibleWarning() { for (int seed = 0; seed < 30; seed++) { var b = new MannequinBrain(seed) { State = MannequinState.Hunting, Speed = 2f }; float d = 9, t = 0, last3 = 0; int near = 0; for (int i = 0; i < 60 * 60; i++) { t += 1 / 60f; var c = b.Tick(S(180, d)); if ((c & MannequinCue.Step) != 0) { d -= b.StepSize(d); if (d < 3f && near++ == 0) last3 = t; } if ((c & MannequinCue.Grab) != 0) break; } Assert.GreaterOrEqual(near, 2); Assert.Greater(t - last3, 1.8f); } }
        [Test] public void OnlyTheNearestHunt()
        {
            var d = new[] { 9f, 3f, 5f, 7f, 20f }; var w = new[] { true, true, true, true, true }; var t = new bool[5]; HuntTokens.Assign(d, w, t, 5, 2); CollectionAssert.AreEqual(new[] { false, true, true, false, false }, t);
            d[0] = 4f; HuntTokens.Assign(d, w, t, 5, 2); Assert.IsTrue(t[2]); d[0] = 1f; HuntTokens.Assign(d, w, t, 5, 2); Assert.IsTrue(t[0]); int n = 0; foreach (var x in t) if (x) n++; Assert.AreEqual(2, n);
        }
        [Test] public void WhoeverOnlyFollowsDoesNotStopInANarrowDoor()
        {
            var door = new Vector3(0, 0, 5); bool In(float d) => Spacing.InFrame(door, 1.2f, true, new Vector3(0, 0, d)); Assert.IsTrue(In(5f)); Assert.IsFalse(In(3.9f)); Assert.IsFalse(Spacing.InFrame(door, 2.4f, true, door), "an arch has room beside him"); Assert.IsFalse(Spacing.InFrame(door, 1.2f, true, door + Vector3.up * 5f), "another storey");
            float through = Spacing.PastTheSill(5f, 9f, In); Assert.Greater(through, 5.7f); Assert.IsFalse(In(through)); float before = Spacing.PastTheSill(5f, 5.2f, In); Assert.Less(before, 4.3f); Assert.IsFalse(In(before)); Assert.AreEqual(2f, Spacing.PastTheSill(2f, 9f, In)); Assert.AreEqual(0f, Spacing.PastTheSill(.5f, .6f, d => true));
            // whoever has stood in it for five seconds leaves it, to a place beside the frame, on the far side first; every one of these places leaves the opening free
            foreach (bool x in new[] { true, false }) for (int k = 0; k < 8; k++) { var me = door + (x ? Vector3.forward : Vector3.right) * 2f; var at = Spacing.BesideFrame(k, door, 1.2f, x, me); Assert.IsFalse(Spacing.InFrame(door, 1.2f, x, at), k + " " + at); float across = Mathf.Abs(x ? at.x - door.x : at.z - door.z); Assert.GreaterOrEqual(across, 1.1f, "a shoulder fits past it"); float side = x ? at.z - door.z : at.x - door.x; Assert.AreEqual(k < 4, side < 0f); } Assert.Less(Spacing.Blocks, 8f);
        }
        [Test] public void TheyDoNotStandInsideEachOther() { var o = new[] { new Vector3(0, 0, 2) }; var to = new Vector3(0, 0, 2); if (Spacing.Fit(Vector3.zero, ref to, o, 1)) Assert.GreaterOrEqual(Vector3.Distance(to, o[0]), Spacing.Min); }
    }

    public class PoseSentenceTests
    {
        [Test] public void ReadsAsNoticeGreetCopyCoverReach()
        {
            for (int seed = 0; seed < 40; seed++)
            {
                var s = new PoseSentence("idle", seed); int beat = -1; string prev = null; for (float d = 14; d > .9f; d -= .9f) { var p = s.Next(new PoseContext { Distance = d, Running = true, Lethal = true }); Assert.IsTrue(Poses.Has(p), p); Assert.GreaterOrEqual(s.Beat, beat); Assert.LessOrEqual(s.Beat - beat, beat < 0 ? 1 : 2); Assert.AreNotEqual(prev, p); beat = s.Beat; prev = p; }
                Assert.AreEqual(PoseSentence.Reach, beat);
            }
        }
        /// <summary>A phone between these hands lies on its side: one hand at each end, level, nearly as far apart as it is long.</summary>
        [Test] public void WhoeverHoldsAPhoneHoldsItSideways([Values("copy_film", "phone_look")] string pose) { var p = Poses.Get(pose); Assert.Less(Mathf.Abs(p.HandL.y - p.HandR.y), .02f); Assert.That(p.HandR.x - p.HandL.x, Is.InRange(.14f, .28f)); Assert.Less(Mathf.Abs(p.HandL.z - p.HandR.z), .02f); Assert.AreEqual(-p.FingersL.x, p.FingersR.x, .01f); }
        [Test] public void CopiesWhatDannyDoes() { Assert.AreEqual("copy_crouch", PoseSentence.Mirror(new PoseContext { Working = true })); Assert.AreEqual("copy_film", PoseSentence.Mirror(new PoseContext { Filming = true })); Assert.AreEqual("knock", PoseSentence.Mirror(new PoseContext { Hiding = true })); }
        [Test] public void NeighboursDoNotRepeatEachOther() { var s = new PoseSentence("idle", 3); var near = new HashSet<string> { "wave", "wave_low" }; for (int i = 0; i < 20; i++) { s.Reset(); s.Next(new PoseContext { Distance = 12 }); Assert.IsFalse(near.Contains(s.Next(new PoseContext { Distance = 8 }, near))); } }
    }

    public class DirectorTests
    {
        static void Run(Director d, float s, float threat, float panic = 0) { for (float t = 0; t < s; t += .1f) d.Tick(.1f, threat, panic, false, false, false); }
        [Test] public void ThreatBuildsPeaksAndRelieves() { var d = new Director(); Run(d, 20, 1, 1); Assert.AreEqual(TensionPhase.Peak, d.Phase); Run(d, 24, 1, 1); Assert.AreEqual(TensionPhase.Relief, d.Phase); Assert.Less(d.Pace, .7f); Run(d, 60, 0); Assert.AreEqual(TensionPhase.Build, d.Phase); }
        [Test] public void ThirdDeathEasesButNotOnLost() { var d = new Director(); d.Checkpoint("a"); d.Died(); d.Died(); Assert.AreEqual(1, d.Ease(Difficulty.Creator)); d.Died(); Assert.AreEqual(.85f, d.Ease(Difficulty.Creator)); Assert.AreEqual(1, d.Ease(Difficulty.Lost)); d.Checkpoint("b"); Assert.AreEqual(1, d.Ease(Difficulty.Creator)); }
        [Test] public void NothingFairWithinEightSecondsOfACheckpoint() { var d = new Director(); d.Checkpoint("a"); Assert.IsFalse(d.FairSpawn(false, 20)); Run(d, 8.2f, 0); Assert.IsTrue(d.FairSpawn(false, 20)); Assert.IsFalse(d.FairSpawn(true, 20)); Assert.IsFalse(d.FairSpawn(false, 3)); }
        [Test] public void FourMinutesOfPeekyThenOnlyAbsence() { var d = new Director(); Run(d, 1, 0); Assert.IsTrue(d.MayAppear(true)); d.Tick(.1f, 0, 0, true, true, false); Assert.IsFalse(d.MayAppear(true)); Run(d, 361, 0); Assert.IsTrue(d.MayAppear(true)); d.PeekyVisible = 241; Assert.IsFalse(d.MayAppear(true)); Assert.IsTrue(d.MayAppear(false)); }
        [Test] public void FiveScaresEachEarnedByQuiet() { var d = new Director(); int n = 0; Assert.IsFalse(d.TryScare()); for (int i = 0; i < 12; i++) { Run(d, 41, 0); if (d.TryScare()) n++; Assert.IsFalse(d.TryScare()); } Assert.AreEqual(5, n); }
    }

    public class RigMathTests
    {
        static float Angle(Quaternion a, Quaternion b) => 2 * Mathf.Acos(Mathf.Clamp01(Mathf.Abs(a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w))) * Mathf.Rad2Deg;
        [Test] public void LookAxes() { var r = new Rng(5); for (int i = 0; i < 200; i++) { var f = new Vector3(r.Range(-1, 1), r.Range(-.8f, .8f), r.Range(-1, 1)).normalized; var q = Qx.Look(f, Vector3.up); Assert.Less(Vector3.Distance(q * Vector3.forward, f), .001f); Assert.Greater((q * Vector3.up).y, 0); Assert.Less(Mathf.Abs((q * Vector3.right).y), .001f); } }
        [Test] public void InverseAndFromTo() { var q = Qx.Euler(20, 130, -15); Assert.Less(Angle(q * Qx.Inv(q), new Quaternion(0, 0, 0, 1)), .1f); Assert.Less(Vector3.Distance(Qx.FromTo(Vector3.right, new Vector3(.3f, .5f, -.2f)) * Vector3.right, new Vector3(.3f, .5f, -.2f).normalized), .001f); Assert.Less(Vector3.Distance(Qx.FromTo(Vector3.up, Vector3.down) * Vector3.up, Vector3.down), .001f); }
        [Test] public void TwoBoneKeepsLengths() { TwoBone.Solve(Vector3.zero, new(.3f, -.5f, .2f), new(0, 0, 5), .4f, .4f, out var j, out var e); Assert.AreEqual(.4f, j.magnitude, .001f); Assert.AreEqual(.4f, Vector3.Distance(j, e), .001f); Assert.Less(Vector3.Distance(e, new(.3f, -.5f, .2f)), .001f); Assert.Greater(j.z, 0); }
        [Test] public void ThreeSegmentArmReachesWithoutStretching()
        {
            var len = new[] { .42f, .36f, .32f }; var p = new Vector3[4]; var r = new Rng(2); for (int i = 0; i < 300; i++) { var dir = new Vector3(r.Range(-1, 1), r.Range(-1, 1), r.Range(-1, 1)).normalized; float d = r.Range(.2f, 1.05f); var t = dir * d; Chain.Solve(p, len, t, new Vector3(1, 0, -1)); for (int k = 0; k < 3; k++) Assert.AreEqual(len[k], Vector3.Distance(p[k], p[k + 1]), .002f); Assert.Less(Vector3.Distance(p[3], t), .03f, $"{t} {d}"); }
        }
        [Test] public void PlantedFeetNeverSlide([Values(1.2f, 2.4f, 5.4f)] float speed)
        {
            var style = speed > 3 ? GaitStyle.Gallop : GaitStyle.Knuckle; var g = new Gait(new Vector3[] { new(-.2f, 0, 0), new(.2f, 0, 0), new(-.45f, 0, .4f), new(.45f, 0, .4f) }) { Style = style }; g.Snap(Vector3.zero, 0, null); var pos = Vector3.zero; var last = new Vector3[4]; bool[] was = new bool[4]; float worst = 0; int swings = 0;
            for (int i = 0; i < 900; i++) { pos += Vector3.forward * speed / 60; g.Tick(1 / 60f, pos, 0, Vector3.forward * speed, null); for (int k = 0; k < 4; k++) { ref var l = ref g.Limbs[k]; if (!l.Swing && !was[k] && i > 0) Assert.Less(Vector3.Distance(l.Pos, last[k]), 1e-4f); if (l.Swing && !was[k]) swings++; was[k] = l.Swing; last[k] = l.Pos; if (i > 120) worst = Mathf.Max(worst, Mathf.Abs(l.Pos.z - pos.z - l.Home.z)); } }
            System.Console.WriteLine($"speed {speed}: worst reach {worst:0.00} m, {swings} swings"); Assert.Less(worst, speed > 3 ? 1.35f : .9f); Assert.Greater(swings, 20);
        }
        [Test] public void EveryPoseKeepsHandsAndFeetInReach()
        {
            // shoulder and hip of the shared skeleton, arm .545 m, leg .80 m
            foreach (var n in Poses.Names) { var p = Poses.Get(n); bool lies = Mathf.Abs(p.HipRot.x) > 60; /* lying down, the shoulder is beside the hip and not above it, whatever the pose is called */ foreach (var (h, sx) in new[] { (p.HandL, -1), (p.HandR, 1) }) { var up = new Vector3(sx * .17f, .495f, 0); if (lies) up = Qx.Axis(Vector3.right, p.HipRot.x) * up; Assert.Less(Vector3.Distance(h, p.Hip + new Vector3(0, .89f, 0) + up), .80f, n); } foreach (var f in new[] { p.FootL, p.FootR }) Assert.Less(Vector3.Distance(f, p.Hip + new Vector3(0, .89f, 0)), 1.05f, n); }
        }
        [Test] public void SpringIsStableAtEightTimesSpeed() { var s = new Spring3(3f, .2f); for (int i = 0; i < 400; i++) { s.Tick(new Vector3(i % 40 < 20 ? 1 : -1, 0, 0), .133f); Assert.Less(s.X.magnitude, 4f); } }
    }
}
