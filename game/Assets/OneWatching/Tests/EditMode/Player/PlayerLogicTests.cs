using System.Collections.Generic;
using NUnit.Framework;
using OneWatching.PlayerLogic;
using UnityEngine;
namespace OneWatching.Tests.Player
{
    public class SpringTests
    {
        [Test] public void SameAnswerAtAnyFrameRate([Values(0.35f, 0.7f, 1f)] float damping)
        {
            var a = new Spring(0f); var b = new Spring(0f); for (int i = 0; i < 240; i++) a.Step(1f, 1.7f, damping, 1f / 240f); for (int i = 0; i < 8; i++) b.Step(1f, 1.7f, damping, 1f / 8f);
            Assert.AreEqual(a.X, b.X, 0.002f); Assert.AreEqual(a.V, b.V, 0.02f);
        }
        [Test] public void NeverExplodesOnAHugeStep() { var s = new Spring(5f); s.Kick(40f); s.Step(0f, 3f, 0.4f, 4f); Assert.Less(Mathf.Abs(s.X), 0.01f); }
        [Test] public void RotMatchesYawPitch([Values(-170f, -20f, 0f, 95f)] float yaw, [Values(-60f, 0f, 45f)] float pitch) { var d = Ease.Rot(pitch, yaw, 13f) * Vector3.forward; var a = Ease.YawPitch(d); Assert.AreEqual(yaw, a.x, 0.02f); Assert.AreEqual(pitch, a.y, 0.02f); }
        [Test] public void GazeAngleIsInDegreesAndIgnoresDistance() { Assert.AreEqual(12f, GazeMath.Angle(Vector3.zero, Vector3.forward, Ease.Rot(0f, 12f, 0f) * Vector3.forward * 3f), 0.01f); Assert.AreEqual(12f, GazeMath.Angle(Vector3.zero, Vector3.forward, Ease.Rot(12f, 0f, 0f) * Vector3.forward * 40f), 0.01f); }
        [Test] public void FovSettingIsHorizontalAtSixteenNine() => Assert.AreEqual(58.7f, GazeMath.VerticalFov(90f), 0.1f);
    }

    public class BodyTests
    {
        [Test] public void RunsForAboutSevenSecondsThenMustRecover([Values(20, 60, 240)] int fps)
        {
            var s = new Stamina(); float t = 0f; while (s.Tick(true, 0f, 1f / fps) && t < 30f) t += 1f / fps; Assert.AreEqual(Stamina.RunSeconds * 1.15f, t, 0.2f); Assert.IsTrue(s.Winded);
            float rest = 0f; while (!s.Tick(true, 0f, 1f / fps) && rest < 30f) rest += 1f / fps; Assert.AreEqual(Stamina.RecoverDelay + Stamina.RecoverSeconds * Stamina.SecondWind, rest, 0.2f);
        }
        [Test] public void StepCountFollowsDistanceNotFrames([Values(15, 60, 240)] int fps) { var g = new Gait(); g.Reset(); int n = 0; for (int i = 0; i < fps * 10; i++) n += g.Tick(2.6f / fps, 2.6f, 4.6f, true, 1f / fps); Assert.AreEqual(26f / Gait.StepLength(2.6f), n, 1.1f); }
        [Test] public void NoStepsInTheAirOrStanding() { var g = new Gait(); g.Reset(); int n = 0; for (int i = 0; i < 100; i++) n += g.Tick(0.05f, 3f, 4.6f, false, 0.02f) + g.Tick(0f, 0f, 4.6f, true, 0.02f); Assert.AreEqual(0, n); }
        [Test] public void HeadIsLowestWhenAFootLands() { var g = new Gait(); g.Reset(); float landed = 0f, best = 1f; for (int i = 0; i < 600; i++) { int s = g.Tick(0.02f, 2.4f, 2.6f, true, 1f / 120f); if (i < 300) continue; float y = g.Head(0f).y; best = Mathf.Min(best, y); if (s > 0) landed = y; } Assert.AreEqual(best, landed, 0.004f); }
        [Test] public void PanicQuickensTheBreath() { Assert.AreEqual(4, Breaths(0f), 1); Assert.Greater(Breaths(1f), 12); }
        static int Breaths(float panic) { var b = new BreathCycle(); int n = 0; for (int i = 0; i < 60 * 20; i++) if (b.Tick(panic, 0f, false, 1f / 60f) == 1) n++; return n; }
        [Test] public void BatteryLastsItsFifteenMinutesAndThenGlows() { var b = new Battery(); for (int i = 0; i < 899 * 10; i++) b.Tick(true, 1f, 0.1f); Assert.IsFalse(b.Reserve); for (int i = 0; i < 40; i++) b.Tick(true, 1f, 0.1f); Assert.IsTrue(b.Reserve); Assert.Greater(b.Glow(0f, false), 0f); Assert.Greater(Battery.BeamAt(2.9f, 10f, 27f, 17f, true), 0f); Assert.AreEqual(0f, Battery.BeamAt(3.1f, 0f, 27f, 17f, true)); }
        [Test] public void ReducedFlickerNeverStutters() { var b = new Battery { Level = 0.05f }; float g = b.Glow(0f, true); for (int i = 0; i < 400; i++) Assert.AreEqual(g, b.Glow(i * 0.03f, true)); }
    }

    public class BreathRhythmTests
    {
        static List<BreathRhythm.Result> Play(BreathRhythm r, float hold, float rest, int times, bool assist, float dt = 1f / 60f)
        {
            var o = new List<BreathRhythm.Result>(); void Go(bool h, float s) { for (float t = 0f; t < s; t += dt) { var x = r.Tick(h, assist, dt); if (x != BreathRhythm.Result.None) o.Add(x); } }
            for (int i = 0; i < times; i++) { Go(true, hold); Go(false, rest); } return o;
        }
        [Test] public void FourGoodBreathsAreASet() { var o = Play(new BreathRhythm(), 2.4f, 2f, 4, false); Assert.AreEqual(4, o.Count); Assert.AreEqual(BreathRhythm.Result.Good, o[0]); Assert.AreEqual(BreathRhythm.Result.SetDone, o[3]); }
        [Test] public void HammeringTheKeyHelpsNobody() { var o = Play(new BreathRhythm(), 0.4f, 0.4f, 20, false); Assert.IsFalse(o.Contains(BreathRhythm.Result.Good)); Assert.IsFalse(o.Contains(BreathRhythm.Result.SetDone)); }
        [Test] public void AssistAcceptsSimplyHolding() { var o = Play(new BreathRhythm(), 30f, 0f, 1, true); Assert.IsTrue(o.Contains(BreathRhythm.Result.SetDone)); }
        [Test] public void WorksAtEightTimesSpeedAndLowFrameRate() { var o = Play(new BreathRhythm(), 2.4f, 2f, 4, false, 8f / 40f); Assert.IsTrue(o.Contains(BreathRhythm.Result.SetDone)); }
    }

    public class PoseTests
    {
        static int Tells(PoseModel p, Difficulty d, float pixelsPerSecond, float stick, bool hold, bool covered, float seconds, float fps) { p.Begin(); for (float t = 0f; t < seconds; t += 1f / fps) p.Tick(pixelsPerSecond / fps, stick, 0f, hold, covered, d, 1f / fps); return p.Tells; }
        [Test] public void AHandRestingOnTheMouseIsStill([Values(30f, 60f, 240f)] float fps) { var p = new PoseModel(); Assert.AreEqual(0, Tells(p, Difficulty.Creator, 8f, 0f, true, false, 8f, fps)); Assert.Greater(p.Stillness, 0.95f); }
        [Test] public void LookingAroundIsSeen([Values(30f, 60f, 240f)] float fps) => Assert.Greater(Tells(new PoseModel(), Difficulty.Creator, 500f, 0f, true, false, 3f, fps), 0);
        [Test] public void ViewerForgivesMoreThanCreator() { Assert.AreEqual(0, Tells(new PoseModel(), Difficulty.Viewer, 32f, 0.2f, true, false, 6f, 60f)); Assert.Greater(Tells(new PoseModel(), Difficulty.Creator, 32f, 0.2f, true, false, 6f, 60f), 0); }
        [Test] public void BreathFogsTheGlassUnlessASoundCoversIt() { var a = new PoseModel(); Assert.Greater(Tells(a, Difficulty.Creator, 0f, 0f, false, false, 8f, 60f), 0); Assert.Greater(a.Fog, 0f); var b = new PoseModel(); Assert.AreEqual(0, Tells(b, Difficulty.Creator, 0f, 0f, false, true, 8f, 60f)); Assert.AreEqual(0f, b.Fog); }
        [Test] public void HoldingTooLongEndsInAGasp() { var p = new PoseModel(); p.Begin(); bool gasp = false; float at = 0f; for (float t = 0f; t < 12f && !gasp; t += 1f / 60f) { p.Tick(0f, 0f, 0f, true, true, Difficulty.Creator, 1f / 60f); gasp = p.Gasping; at = t; } Assert.IsTrue(gasp); Assert.AreEqual(PoseModel.LungSeconds, at, 0.1f); Assert.AreEqual(1, p.Tells); }
        [Test] public void OnePhraseOfTheJingleRefillsTheLungs() { var p = new PoseModel(); p.Begin(); for (int i = 0; i < 60 * 8; i++) p.Tick(0f, 0f, 0f, true, false, Difficulty.Creator, 1f / 60f); for (int i = 0; i < 90; i++) p.Tick(0f, 0f, 0f, false, true, Difficulty.Creator, 1f / 60f); for (int i = 0; i < 60 * 8; i++) p.Tick(0f, 0f, 0f, true, false, Difficulty.Creator, 1f / 60f); Assert.AreEqual(0, p.Tells); }
    }

    public class AttentionTests
    {
        const float Dt = 1f / 60f; readonly object door = new(), tape = new();
        [Test] public void InstantUseFiresOncePerPress() { var h = new HoldToUse(); h.Tick(door, 0f, false, false, Dt); Assert.IsTrue(h.Tick(door, 0f, true, true, Dt)); for (int i = 0; i < 30; i++) Assert.IsFalse(h.Tick(door, 0f, false, true, Dt)); }
        [Test] public void AKeyStillHeldDoesNotUseTheNextThing() { var h = new HoldToUse(); h.Tick(door, 0f, true, true, Dt); for (int i = 0; i < 200; i++) Assert.IsFalse(h.Tick(tape, 1f, false, true, Dt)); }
        [Test] public void HoldTakesItsTime() { var h = new HoldToUse(); h.Tick(tape, 1.5f, false, false, Dt); float t = 0f; bool first = true; while (!h.Tick(tape, 1.5f, first, true, Dt) && t < 5f) { t += Dt; first = false; } Assert.AreEqual(1.5f, t, 0.05f); }
        /// <summary>In the tapes he can clap wherever he looks. The shoulder of the man beside him, which he looks at, comes first; and whoever looks at the stage claps.</summary>
        [Test] public void ClappingGivesWayToWhatHeLooksAt()
        {
            foreach (bool clapped in new[] { false, true }) { float clap = FocusPicker.Score(0f, .9f, 60f, clapped, true); Assert.Less(FocusPicker.Score(10f, .9f, 2f, false), clap); Assert.Less(FocusPicker.Score(3f, 1.6f, 2f, false), clap); Assert.Less(clap, FocusPicker.Score(55f, .9f, 2f, false)); Assert.Less(clap, float.PositiveInfinity); }
        }
        [Test] public void FocusPrefersTheCentreAndDoesNotFlicker() { Assert.Less(FocusPicker.Score(3f, 1.5f, 2f, false), FocusPicker.Score(20f, 1.2f, 2f, false)); Assert.Less(FocusPicker.Score(10f, 1.5f, 2f, true), FocusPicker.Score(8f, 1.5f, 2f, false)); Assert.IsTrue(float.IsPositiveInfinity(FocusPicker.Score(0f, 2.3f, 2f, true))); }
        static float Settle(SoftLookModel m, float strength, float playerDegPerSec, float seconds, out float resist) { m.Begin(strength, 0f); float gap = 60f; resist = 0f; for (float t = 0f; t < seconds; t += Dt) { var pl = new Vector2(-playerDegPerSec * Dt, 0f); var add = m.Step(new Vector2(gap, 0f), pl, Dt, out float through); gap -= add.x + pl.x * through; resist = m.Resistance; } return gap; }
        [Test] public void SoftLookArrivesWhenNobodyResists() => Assert.Less(Mathf.Abs(Settle(new SoftLookModel(), 0.6f, 0f, 3f, out _)), 1.5f);
        [Test] public void AStubbornPlayerWinsAgainstAWeakPull() { Assert.Greater(Settle(new SoftLookModel(), 0.25f, 220f, 1.5f, out float r), 60f); Assert.Greater(r, 0.8f); }
        [Test] public void AStrongPullBarelyLetsGo() => Assert.Less(Settle(new SoftLookModel(), 1f, 60f, 3f, out _), 25f);
        [Test] public void TheShelfItSitsOnDoesNotHideItFromTheCamera()
        {
            var shelf = new GameObject("shelf") { layer = 14 }; var wall = new GameObject("wall") { layer = 14 }; try
            {
                shelf.AddComponent<BoxCollider>().size = new Vector3(1.6f, 2f, .44f); shelf.transform.position = new Vector3(500f, 1f, 500f); wall.AddComponent<BoxCollider>().size = new Vector3(3f, 3f, .2f); wall.transform.position = new Vector3(500f, 1.5f, 504f); Physics.SyncTransforms();
                var doll = new Vector3(500f, 1.16f, 500f); Assert.IsTrue(FilmSpots.Shows(new Vector3(500.4f, 1.6f, 498f), doll)); Assert.IsFalse(FilmSpots.Shows(new Vector3(500f, 1.6f, 498f), new Vector3(500f, 1.16f, 501f)), "behind the shelf"); Assert.IsFalse(FilmSpots.Shows(new Vector3(500f, 1.6f, 506f), doll), "from behind a wall");
            }
            finally { Object.DestroyImmediate(shelf); Object.DestroyImmediate(wall); }
        }
        [Test] public void AClipTakesFiveSecondsAndPaysOnce() { var f = new FilmModel(); f.Start(); int done = 0; float at = 0f; for (float t = 0f; t < 12f; t += Dt) if (f.Tick("N01", 5f, 900f, 1f, Dt)) { done++; at = t; } Assert.AreEqual(1, done); Assert.AreEqual(5f + FilmModel.Raise, at, 0.1f); Assert.Greater(f.Live, 500f); }
        [Test] public void WhenTheFilmStopsOnlyOneIsLeft() { var f = new FilmModel(); f.Start(); for (int i = 0; i < 600; i++) f.Tick("N01", 5f, 9000f, 1f, Dt); f.Stop(); for (int i = 0; i < 60 * 9; i++) f.Tick(null, 5f, 0f, 1f, Dt); Assert.AreEqual(1f, f.Live); Assert.AreEqual(0f, f.Raised); }
        [Test] public void InTheChapelThePhoneComesDownAgain() { var f = new FilmModel(); f.Refuse(); float top = 0f; for (int i = 0; i < 120; i++) { f.Tick(null, 5f, 0f, 1f, Dt); top = Mathf.Max(top, f.Raised); Assert.IsFalse(f.Rolling); } Assert.Greater(top, 0.4f); Assert.AreEqual(0f, f.Raised); Assert.AreEqual(FilmModel.Phase.Down, f.State); }
        [Test] public void CrouchingIsQuietAndRunningIsLoud() { foreach (var s in new[] { "tile", "carpet", "metal", "glass", "wood" }) { Assert.Less(Surfaces.Step(s, true, false), 0.1f); Assert.Greater(Surfaces.Step(s, false, true), Surfaces.Step(s, false, false) * 2f); } }
    }

    public class ArmTests
    {
        [Test] public void ElbowKeepsBothBoneLengths([Values(0.1f, 0.3f, 0.44f, 0.8f)] float reach)
        {
            Vector3 s = new(0.16f, -0.24f, 0f), w = s + new Vector3(-0.2f, 0.3f, 1f).normalized * reach; ArmIk.Solve(s, ref w, 0.235f, 0.215f, new Vector3(0.5f, -1f, 0f), out var e);
            Assert.AreEqual(0.235f, Vector3.Distance(s, e), 0.001f); Assert.AreEqual(0.215f, Vector3.Distance(e, w), 0.001f);
        }
    }

    public class HandPoseTests
    {
        /// <summary>Fingertips (18 cm from the wrist, less when curled) must be inside a 16:9 picture after the arm has reached as far as it can.</summary>
        static bool InPicture(HandPose h, float fov) { Vector3 s = new(0.165f, -0.245f, -0.045f), w = h.Pos; ArmIk.Solve(s, ref w, 0.2615f, 0.2662f, Vector3.down, out _); Vector3 tip = w + h.Fingers * Mathf.Lerp(0.18f, 0.09f, h.Curl / 80f); float v = Mathf.Tan(GazeMath.VerticalFov(fov) * 0.5f * Mathf.Deg2Rad); return tip.z > 0.05f && Mathf.Abs(tip.y) < tip.z * v && Mathf.Abs(tip.x) < tip.z * v * 16f / 9f; }
        [Test] public void HandsWithSomethingToDoAreInThePicture([Values(75f, 90f, 105f)] float fov)
        {
            var all = new Dictionary<string, HandPose> { ["torch"] = HandPose.Torch, ["phone"] = Filming(fov), ["phone low"] = Reading(fov), ["run"] = HandPose.RunFront, ["corner"] = HandPose.Corner, ["mouth"] = HandPose.Mouth, ["reach"] = HandPose.Reach, ["carry"] = HandPose.CarryOne, ["carry two"] = HandPose.CarryTwo, ["window"] = HandPose.Window, ["push"] = HandPose.Push };
            string bad = ""; foreach (var p in all) if (!InPicture(p.Value, fov)) bad += p.Key + " "; Assert.AreEqual("", bad);
        }
        /// <summary>Blended with the running arm the hand opened and the torch stood beside it.</summary>
        [Test] public void ARunnerDoesNotLetGoOfTheTorch([Values(0f, .5f, 1f)] float run)
        {
            foreach (var arm in new[] { HandPose.RunFront, HandPose.RunBack }) { var h = HandPose.TorchRun(arm, run); Assert.AreEqual(1f, h.Hold); Assert.AreEqual(0f, h.Fist); Assert.AreEqual(0f, Vector3.Distance(HandPose.Torch.Fingers, h.Fingers), 1e-5f); Assert.AreEqual(0f, Vector3.Distance(HandPose.Torch.Back, h.Back), 1e-5f); if (run > 0f) Assert.Less(h.Pos.y, HandPose.Torch.Pos.y); }
        }
        /// <summary>Empty hands in front of a camera look like claws. From the wrist to the tips nothing of them may show, not even when a quick look lifts them by five centimetres.</summary>
        [Test] public void EmptyHandsHangBelowThePicture([Values(75f, 90f, 105f)] float fov)
        {
            float v = Mathf.Tan(GazeMath.VerticalFov(fov) * .5f * Mathf.Deg2Rad); foreach (var h in new[] { HandPose.Rest, HandPose.Crouch }) { Vector3 w = h.Pos; ArmIk.Solve(new Vector3(.165f, -.245f, -.045f), ref w, .2615f, .2662f, Vector3.down, out _); for (int i = 0; i <= 6; i++) { var p = w + h.Fingers * (.19f * i / 6f) + Vector3.up * .05f; Assert.Less(p.y + .025f, -p.z * v, $"{i}/6 of the hand at {fov}"); } }
        }
        static HandPose Filming(float fov) { PhoneHold.Out(PhoneHold.Film, 0f, GazeMath.VerticalFov(fov), out var c, out var t); return PhoneHold.Hand(c, t); }
        static HandPose Reading(float fov) { PhoneHold.Read(GazeMath.VerticalFov(fov), 16f / 9f, Vector2.zero, PhoneFrame.Tilt, out var c, out var t); return PhoneHold.Hand(c, t); }
    }

    /// <summary>The phone is held sideways, low, and where the interface draws it.</summary>
    public class PhoneHoldTests
    {
        /// <summary>A point in front of the camera in reference pixels: x from the left edge of the picture, y from its lower edge.</summary>
        static Vector2 Pixel(Vector3 p, float vertical, float aspect) { float k = ScreenShape.Reference / (2f * Mathf.Tan(vertical * .5f * Mathf.Deg2Rad)); return new Vector2(p.x / p.z * k + ScreenShape.Reference * aspect / 2f, p.y / p.z * k + ScreenShape.Reference / 2f); }
        static Vector3 Corner(Vector3 centre, Quaternion turn, int i) => centre + turn * new Vector3(((i & 1) - .5f) * PhoneFrame.Metres, ((i >> 1) - .5f) * PhoneFrame.Metres * PhoneFrame.CaseH / PhoneFrame.CaseW, 0f);
        [Test] public void TheHeldPhoneIsWhereTheDrawnOneIs([Values(75f, 90f, 105f)] float fov, [Values(1.6f, 16f / 9f, 21f / 9f)] float aspect, [Values(0f, 150f, 560f)] float down, [Values(0f, -20f)] float side, [Values(.5f, 2.2f, -2f)] float turned)
        {
            // the interface turns it about a point 45 % along its lower edge (ow_ui.uss), then moves it
            float v = GazeMath.VerticalFov(fov), a = -turned * Mathf.Deg2Rad; PhoneHold.Read(v, aspect, new Vector2(side, down), turned, out var c, out var t); var pin = new Vector2(PhoneFrame.Left(ScreenShape.Reference * aspect) + PhoneFrame.CaseW * .45f, -PhoneFrame.Under);
            for (int i = 0; i < 4; i++) { Vector2 d = new(((i & 1) - .45f) * PhoneFrame.CaseW, (i >> 1) * PhoneFrame.CaseH), drawn = pin + new Vector2(side, -down) + new Vector2(d.x * Mathf.Cos(a) - d.y * Mathf.Sin(a), d.x * Mathf.Sin(a) + d.y * Mathf.Cos(a)); Assert.Less(Vector2.Distance(drawn, Pixel(Corner(c, t, i), v, aspect)), 1f, "corner " + i); }
        }
        [Test] public void OneHandForThePhoneThatShows()
        {
            Assert.AreEqual(0f, PhoneHold.Belongs(false, 0f)); Assert.AreEqual(0f, PhoneHold.Belongs(true, PhoneFrame.Away)); 
            foreach (float down in new[] { 0f, PhoneFrame.Ringing, PhoneFrame.Peeking, PhoneFrame.CaseH + 25f }) Assert.AreEqual(1f, PhoneHold.Belongs(true, down), "a phone without a hand");
        }
        [Test] public void AMessageWaitsForTheHandAndACallDoesNot()
        {
            bool was = OnePhone.Held; try { OnePhone.Held = true; Assert.IsFalse(OnePhone.Wanted(false, false, 3f), "two phones"); Assert.IsTrue(OnePhone.Wanted(false, true, 0f)); Assert.IsTrue(OnePhone.Wanted(true, false, 0f)); OnePhone.Held = false; Assert.IsTrue(OnePhone.Wanted(false, false, 3f)); Assert.IsFalse(OnePhone.Wanted(false, false, 0f)); } finally { OnePhone.Held = was; }
        }
        [Test] public void HeldOutItLiesSidewaysLowAndInThePicture([Values(75f, 90f, 105f)] float fov, [Values(0f, 7f)] float zoom, [Values(1.6f, 16f / 9f, 21f / 9f)] float aspect)
        {
            float v = GazeMath.VerticalFov(fov) - zoom; foreach (var at in new[] { PhoneHold.Film, PhoneHold.Lamp })
            {
                PhoneHold.Out(at, 0f, v, out var c, out var t); Assert.Less(Mathf.Abs((t * Vector3.right).y), .05f, "it does not lie"); Vector2 lo = Vector2.one * 9999f, hi = -lo; for (int i = 0; i < 4; i++) { var p = Pixel(Corner(c, t, i), v, aspect); lo = Vector2.Min(lo, p); hi = Vector2.Max(hi, p); }
                /* what one sees of it: the light hangs half below the picture */ Assert.Greater(hi.x - lo.x, (hi.y - Mathf.Max(0f, lo.y)) * 1.7f, "it is not wide"); Assert.Less(hi.y, ScreenShape.Reference * PhoneFrame.MaxShare, "it covers what he films"); Assert.Greater(lo.x, 0f); Assert.Less(hi.x, ScreenShape.Reference * aspect); if (at == PhoneHold.Film) Assert.Greater(lo.y, 0f, "the live picture is cut off");
            }
        }
        [Test] public void TheArmReachesIt([Values(75f, 90f, 105f)] float fov)
        {
            float v = GazeMath.VerticalFov(fov); void Check(string what, Vector3 c, Quaternion t) { var h = PhoneHold.Hand(c, t); Vector3 w = h.Pos; ArmIk.Solve(new Vector3(.165f, -.245f, -.045f), ref w, .235f, .215f, Vector3.down, out _); Assert.Less(Vector3.Distance(w, h.Pos), .005f, what); }
            PhoneHold.Read(v, 16f / 9f, Vector2.zero, PhoneFrame.Tilt, out var a, out var b); Check("reading", a, b); PhoneHold.Out(PhoneHold.Film, 0f, v, out a, out b); Check("filming", a, b); PhoneHold.Out(PhoneHold.Lamp, 0f, v, out a, out b); Check("light", a, b);
        }
        [Test] public void BelowThePictureNothingOfItShows([Values(75f, 90f, 105f)] float fov) { float v = GazeMath.VerticalFov(fov); PhoneHold.Out(PhoneHold.Pocket, 0f, v, out var c, out var t); for (int i = 0; i < 4; i++) Assert.Less(Pixel(Corner(c, t, i), v, 16f / 9f).y, 0f); }
        [Test] public void HandAndPhoneAgreeBothWays()
        {
            PhoneHold.Out(PhoneHold.Film, 4f, 46.7f, out var c, out var t); var h = PhoneHold.Hand(c, t).Mirror(); PhoneHold.Phone(h.Pos, Q.Look(h.Fingers, h.Back), out var c2, out var t2); Assert.Less(Vector3.Distance(c, c2), .001f); Assert.Less(Vector3.Distance(t * Vector3.right, t2 * Vector3.right), .01f);
            PhoneHold.AtTheEnd(c, t, out var w, out var f, out var b); PhoneHold.PhoneAtTheEnd(w, Q.Look(f, b), out c2, out t2); Assert.Less(Vector3.Distance(c, c2), .001f); Assert.Less(Vector3.Distance(t * Vector3.up, t2 * Vector3.up), .01f);
        }
        [Test] public void OthersSeeItSidewaysToo()
        {
            var m = new DannyMotion(); m.Play("check_phone", 0f); BodyFrame f = default; for (int i = 0; i < 90; i++) f = m.Tick(new BodyInput { Dir = Vector3.forward }, 1f / 60f); Assert.IsTrue(m.Phone); Assert.IsFalse(m.Upright);
            PhoneHold.PhoneAtTheEnd(f.HandR, Q.Look(f.FingersR, f.BackR), out var c, out var t); Assert.Less(Mathf.Abs((t * Vector3.right).y), .1f, "it does not lie"); Assert.Less(Mathf.Abs(c.x), .03f, "it is not between his hands"); Assert.Less(Mathf.Abs(f.HandL.y - f.HandR.y), .02f); Assert.Greater((t * Vector3.back).y, .3f, "the glass does not look up at him");
            m = new DannyMotion(); m.Play("phone_ear", 0f); m.Tick(new BodyInput { Dir = Vector3.forward }, 1f / 60f); Assert.IsTrue(m.Phone); Assert.IsTrue(m.Upright);
        }
    }

    public class DannyBodyTests
    {
        const float Dt = 1f / 60f;
        static BodySolver Solver()
        {
            var j = new Vector3[BodySolver.Count]; void S(int i, float x, float y, float z) => j[i] = new Vector3(x, y, z); S(0, 0f, .9f, -.005f); S(1, 0f, .985f, -.005f); S(2, 0f, 1.085f, -.008f); S(3, 0f, 1.195f, -.012f); S(4, 0f, 1.365f, -.02f); S(5, 0f, 1.445f, -.01f);
            for (int s = 0; s < 2; s++) { float m = s == 0 ? -1f : 1f; int a = 6 + s * 4, l = 14 + s * 4; S(a, .028f * m, 1.315f, -.01f); S(a + 1, .15f * m, 1.305f, -.014f); S(a + 2, .385f * m, 1.305f, -.014f); S(a + 3, .6f * m, 1.305f, -.014f); S(l, .082f * m, .855f, -.005f); S(l + 1, .084f * m, .47f, 0f); S(l + 2, .086f * m, .095f, -.018f); S(l + 3, .092f * m, .03f, .105f); }
            var b = new BodySolver(); b.SetRest(j); return b;
        }
        static void Whole(BodySolver b, string what)
        {
            for (int i = 0; i < BodySolver.Count; i++) { var q = b.Rot[i]; float n = q.x * q.x + q.y * q.y + q.z * q.z + q.w * q.w; Assert.AreEqual(1f, n, .01f, what + " " + BodySolver.Names[i]); Assert.IsFalse(float.IsNaN(b.Pos[i].x + b.Pos[i].y + b.Pos[i].z), what); }
            foreach (int a in new[] { 7, 11, 14, 18 }) for (int k = 0; k < 2; k++) Assert.AreEqual(Vector3.Distance(b.Rest[a + k], b.Rest[a + k + 1]), Vector3.Distance(b.Pos[a + k], b.Pos[a + k + 1]), .004f, $"{what}: {BodySolver.Names[a + k]} is stretched");
        }
        [Test] public void EveryActTheStoryAsksForExistsAndIsAnatomicallyPossible([Values("cannonball", "check_phone", "close_laptop", "eat_popcorn", "hugged", "lie_front", "look_at_camera", "look_at_photo", "phone_ear", "ride_scooter", "shrug", "sit_eat", "smile_on", "smile_soft", "sock_slide", "talk_big", "tap_camera", "tap_glass", "desk_reach", "push_door", "sit_desk", "foot_push", "pose_finger_guns", "pose_shocked", "pose_stand", "pain_on", "cry_on")] string act)
        {
            var m = new DannyMotion(); var b = Solver(); for (int i = 0; i < 30; i++) m.Tick(new BodyInput { Dir = Vector3.forward }, Dt); Assert.IsTrue(m.Play(act, .2f)); for (int i = 0; i < 600; i++) { b.Solve(m.Tick(new BodyInput { Dir = Vector3.forward, Voice = .5f }, Dt)); Whole(b, act); }
        }
        [Test] public void FeetDoNotSlide([Values(1.2f, 2.6f, 4.6f)] float speed)
        {
            float stride = 2f * Gait.StepLength(speed), at = 0f, worst = 0f; Vector3 last = Vector3.zero; bool had = false;
            for (int i = 0; i < 400; i++) { float ph = Mathf.Repeat(at / stride, 1f); var f = DannyActs.Walk(ph, speed, 0f, Vector3.forward); Vector3 w = f.FootL + Vector3.forward * at; bool down = ph < .30f && ph > .01f; if (down && had) worst = Mathf.Max(worst, Vector3.Distance(w, last)); last = w; had = down; at += speed / 120f; } Assert.Less(worst, .001f);
        }
        [Test] public void WalkingIsSmoothAndTheKneesBendForward([Values(1.2f, 2.6f, 4.6f)] float speed, [Values(0f, 1f)] float crouch)
        {
            var b = Solver(); Vector3 hip = Vector3.zero; float jump = 0f; for (int i = 0; i <= 200; i++) { b.Solve(DannyActs.Walk(Mathf.Repeat(i / 100f, 1f), speed, crouch, Vector3.forward)); Whole(b, "walk"); if (i > 0) jump = Mathf.Max(jump, Vector3.Distance(hip, b.Pos[0])); hip = b.Pos[0]; foreach (int l in new[] { 14, 18 }) { Vector3 mid = (b.Pos[l] + b.Pos[l + 2]) * .5f; Assert.Greater((b.Pos[l + 1] - mid).z, -.01f, "knee bends backwards"); Assert.Greater(b.Pos[l + 2].y, .05f, "ankle under the floor"); } }
            Assert.Less(jump, .012f, "the hips jump");
        }
        [Test] public void ATimedActEndsByItself() { var m = new DannyMotion(); m.Play("push_door", .1f); Assert.IsTrue(m.Scripted); for (int i = 0; i < 120; i++) m.Tick(new BodyInput { Dir = Vector3.forward }, Dt); Assert.IsFalse(m.Scripted); m.Play("shrug", .1f); for (int i = 0; i < 200; i++) m.Tick(new BodyInput { Dir = Vector3.forward }, Dt); Assert.IsNull(m.Act); }
        [Test] public void AGrimaceGoesOverEverythingAndByItself()
        {
            var m = new DannyMotion(); void Run(int n) { for (int i = 0; i < n; i++) m.Tick(new BodyInput { Dir = Vector3.forward }, Dt); }
            m.Play("sit_desk", 0f); m.Play("pain_on", .1f); Run(60); Assert.IsTrue(m.Scripted); Assert.AreEqual("sit_desk", m.Act); Assert.Greater(m.Face.x, .8f); Run(480); Assert.Less(m.Face.x, .05f); Assert.IsTrue(m.Scripted, "he still sits");
            m.Play("cry_on", .1f); Run(240); Assert.Greater(m.Face.y, .8f); m.Stop(0f); Run(30); Assert.Greater(m.Face.y, .8f, "he weeps on when he gets up"); m.Play("face_off", 0f); Run(480); Assert.Less(m.Face.y, .05f);
        }
        [Test] public void ARecordedMovementKeepsTheFaceOfItsAct() { var m = new DannyMotion(); m.Wear("pose_shocked"); for (int i = 0; i < 90; i++) m.Tick(new BodyInput { Dir = Vector3.forward }, Dt); Assert.IsTrue(m.WantsCamera); Assert.Greater(m.Face.w, .5f); m.Wear(null); Assert.IsFalse(m.WantsCamera); }
        [Test] public void AnUnknownActIsRefused() => Assert.IsFalse(new DannyMotion().Play("moonwalk", .2f));
    }

    public class OperatorTests
    {
        /// <summary>Boxes grown by the ball's radius: slightly stricter than a real sphere cast.</summary>
        sealed class Room : IOperatorEyes
        {
            public readonly List<(Vector3 lo, Vector3 hi)> Boxes = new();
            public float Clear(Vector3 from, Vector3 dir, float distance, float radius)
            {
                float best = distance;
                foreach (var (lo, hi) in Boxes) { float a = 0f, b = distance; bool hit = true; for (int i = 0; i < 3 && hit; i++) { float l = lo[i] - radius, h = hi[i] + radius; if (Mathf.Abs(dir[i]) < 1e-6f) { if (from[i] < l || from[i] > h) hit = false; continue; } float t0 = (l - from[i]) / dir[i], t1 = (h - from[i]) / dir[i]; if (t0 > t1) (t0, t1) = (t1, t0); a = Mathf.Max(a, t0); b = Mathf.Min(b, t1); if (a > b) hit = false; } if (hit) best = Mathf.Min(best, a); }
                return best;
            }
            public bool Inside(Vector3 p, float skin) { foreach (var (lo, hi) in Boxes) if (p.x > lo.x - skin && p.x < hi.x + skin && p.y > lo.y - skin && p.y < hi.y + skin && p.z > lo.z - skin && p.z < hi.z + skin) return true; return false; }
        }
        static Room Corridor(float half, float ceiling) { var r = new Room(); r.Boxes.Add((new Vector3(-9f, -1f, -40f), new Vector3(-half, 6f, 40f))); r.Boxes.Add((new Vector3(half, -1f, -40f), new Vector3(9f, 6f, 40f))); r.Boxes.Add((new Vector3(-9f, ceiling, -40f), new Vector3(9f, 6f, 40f))); r.Boxes.Add((new Vector3(-9f, -1f, -40f), new Vector3(9f, 0f, 40f))); r.Boxes.Add((new Vector3(-9f, 0f, 20f), new Vector3(9f, 6f, 21f))); r.Boxes.Add((new Vector3(-9f, 0f, -21f), new Vector3(9f, 6f, -20f))); r.Boxes.Add((new Vector3(-0.2f, 0f, 4f), new Vector3(0.2f, 6f, 4.4f))); return r; }

        [Test] public void NeverInsideAWall([Values(1.2f, 2f, 5f)] float half, [Values(2.4f, 3f, 5f)] float ceiling, [Values(12f, 60f, 144f)] float fps)
        {
            var room = Corridor(half, ceiling); var op = new OperatorBrain(); var feet = new Vector3(0.6f, 0f, 0f); float yaw = 0f, pitch = 0f, walk = 0f; op.Cut(feet, 0f, 0f); int seed = 7;
            for (int i = 0; i < 90 * (int)fps; i++)
            {
                if (i % (int)(fps * 0.9f) == 0) walk = Ease.Hash(seed++) * 360f; if (i % (int)(fps * 1.7f) == 0) { yaw += (Ease.Hash(seed++) - 0.5f) * 300f; pitch = (Ease.Hash(seed++) - 0.5f) * 90f; }
                Vector3 v = Ease.Rot(0f, walk, 0f) * Vector3.forward * (Ease.Hash(seed + 99) > 0.3f ? 4.6f : 0f), next = feet + v / fps; if (room.Inside(new Vector3(next.x, 1f, next.z), 0.3f)) v = Vector3.zero; else feet = next;
                op.Tick(feet, v, yaw, pitch, 24f, 1f, room, 1f / fps); Assert.IsFalse(room.Inside(op.Position, 0.05f), $"frame {i}: {op.Position}, Danny at {feet}"); Assert.IsFalse(float.IsNaN(op.Position.x + op.Rotation.x));
            }
        }
        [Test] public void AimAnswersAtOnceButTheBodyIsLate()
        {
            var open = new Room(); var op = new OperatorBrain(); op.Cut(Vector3.zero, 0f, 0f); for (int i = 0; i < 180; i++) op.Tick(Vector3.zero, Vector3.zero, 0f, 0f, 24f, 0f, open, 1f / 60f); float z0 = op.Position.z;
            var feet = Vector3.zero; for (int i = 0; i < 18; i++) { feet += Vector3.forward * (2.6f / 60f); op.Tick(feet, Vector3.forward * 2.6f, 40f, 0f, 24f, 0f, open, 1f / 60f); }
            Assert.Greater(Ease.YawPitch(op.Rotation * Vector3.forward).x, 36f, "aim lags"); op = new OperatorBrain(); op.Cut(Vector3.zero, 0f, 0f); for (int i = 0; i < 180; i++) op.Tick(Vector3.zero, Vector3.zero, 0f, 0f, 24f, 0f, open, 1f / 60f);
            feet = Vector3.zero; for (int i = 0; i < 18; i++) { feet += Vector3.forward * (2.6f / 60f); op.Tick(feet, Vector3.forward * 2.6f, 0f, 0f, 24f, 0f, open, 1f / 60f); } Assert.Less(op.Position.z - z0, feet.z * 0.7f, "the operator does not wait half a beat");
        }
        [Test] public void DannyStaysInThePictureAndNotInTheMiddle()
        {
            var open = new Room(); var op = new OperatorBrain(); var feet = Vector3.zero; op.Cut(feet, 0f, 0f); float side = 0f;
            for (int i = 0; i < 60 * 40; i++) { float dir = i / 240 * 90f; Vector3 v = i % 240 < 170 ? Ease.Rot(0f, dir, 0f) * Vector3.forward * 4.6f : Vector3.zero; feet += v / 60f; op.Tick(feet, v, dir * 0.5f, 0f, 24f, 1f, open, 1f / 60f); var to = feet + Vector3.up * 1.3f - op.Position; float a = GazeMath.Angle(op.Position, op.Rotation * Vector3.forward, feet + Vector3.up * 1.3f); Assert.Less(a, 40f, $"lost him at frame {i}, {to.magnitude} m"); side += Mathf.DeltaAngle(Ease.YawPitch(op.Rotation * Vector3.forward).x, Ease.YawPitch(to).x); }
            Assert.Less(side / (60 * 40), -5f, "no free place beside him");
        }
        [Test] public void StandsAtTwoMetresSeventy() { var op = new OperatorBrain(); op.Cut(Vector3.zero, 0f, 0f); for (int i = 0; i < 300; i++) op.Tick(Vector3.zero, Vector3.zero, 0f, 0f, 24f, 0f, new Room(), 1f / 60f); Assert.AreEqual(OperatorBrain.Height, op.Position.y, 0.06f); }
        [Test] public void RealBuildingSizesKeepDannyVisible() { var room = Corridor(2f, 3f); var op = new OperatorBrain(); var feet = new Vector3(0f, 0f, -10f); op.Cut(feet, 0f, 0f); float min = 9f; for (int i = 0; i < 600; i++) { feet += Vector3.forward * (2.6f / 60f); op.Tick(feet, Vector3.forward * 2.6f, 0f, 0f, 24f, 1f, room, 1f / 60f); if (i > 120 && feet.z < 1.5f) min = Mathf.Min(min, op.Reach); } Assert.Greater(min, 2f); }
    }
}
