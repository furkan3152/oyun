using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using OneWatching.PlayerLogic;
using UnityEngine;
namespace OneWatching.Tests.Player
{
    public class ThingTests
    {
        [Test] public void EveryThingOfTheLayoutIsKnown()
        {
            foreach (var i in new[] { "backpack", "winding_handle", "flashlight", "walkie", "walt_map", "echo_doll", "windup_mouse", "fuse_card", "coin_tin", "chalk", "note_4", "fuel_can", "porcelain_hand", "clipboard", "repair_kit", "car_key", "gauze", "appointment_book", "crackers", "fuse" }) Assert.IsTrue(ThingKind.Known(i), i);
            Assert.IsFalse(ThingKind.Known("something")); Assert.IsFalse(ThingKind.Of("something").TwoHands);
        }
        [Test] public void OnlyTheCanTakesBothHandsAndDoesNotFitIntoTheBag() { var can = ThingKind.Of("fuel_can"); Assert.IsTrue(can.TwoHands); Assert.IsFalse(can.Bag); Assert.IsFalse(can.Throwable); Assert.Greater(can.Leaks, 0f); Assert.IsFalse(ThingKind.Of("winding_handle").TwoHands); Assert.IsTrue(ThingKind.Of("coin_tin").Rattle > 0f); }
        [Test] public void OneKeyGoesThroughTheBagAndEndsWithAnEmptyHand()
        {
            var bag = new[] { "handle", "map", "coins" }; string held = null; var seen = new List<string>(); for (int i = 0; i < 4; i++) seen.Add(held = Bag.Next(held, bag)); CollectionAssert.AreEqual(new[] { "handle", "map", "coins", null }, seen); Assert.IsNull(Bag.Next(null, new string[0])); Assert.IsNull(Bag.Next("gone", bag));
        }
        [Test] public void ThePowerBankIsForOnceAndForWhenItIsNeeded()
        {
            const float dt = .1f; PowerBank p; bool Hold(float s, bool has, bool used, float level) { p = new PowerBank(); bool r = false; for (float t = 0f; t < s; t += dt) r |= p.Tick(true, has, used, level, dt); return r; }
            Assert.IsFalse(Hold(.5f, true, false, .1f), "a tap is the switch"); Assert.IsTrue(Hold(1.2f, true, false, .1f)); Assert.IsFalse(Hold(3f, true, true, .1f)); Assert.IsFalse(Hold(3f, false, false, .1f)); Assert.IsFalse(Hold(3f, true, false, .95f), "not wasted on a full lamp");
            p = new PowerBank(); int n = 0; for (int i = 0; i < 60; i++) if (p.Tick(true, true, false, .1f, dt)) n++; Assert.AreEqual(1, n); Assert.IsTrue(PowerBank.Offers(true, false, .1f)); Assert.IsFalse(PowerBank.Offers(true, true, .1f));
        }
        [Test] public void FuelDripsByTheMetre() { var t = new TrailModel(); int n = 0; for (float x = 0f; x < 9f; x += .05f) if (t.Tick(new Vector3(x, 0f, 0f), .9f, true)) n++; Assert.AreEqual(10, n, 1); int before = t.Drops.Count; for (float x = 9f; x > 0f; x -= .05f) t.Tick(new Vector3(x, 0f, 0f), .9f, true); Assert.Less(t.Drops.Count, before * 2 + 1); for (int i = 0; i < 900; i++) t.Tick(new Vector3(i, 0f, 50f), .9f, true); Assert.AreEqual(TrailModel.Most, t.Drops.Count); }
        [Test] public void AThrownCoinLandsSomewhereElse()
        {
            Vector3? Floor(Vector3 a, Vector3 b) => b.y <= 0f && a.y > 0f ? Vector3.Lerp(a, b, a.y / (a.y - b.y)) : null; var (at, s) = Toss.Fly(new Vector3(0f, 1.5f, 0f), Vector3.forward, Floor); Assert.That(at.z, Is.InRange(5f, 14f)); Assert.AreEqual(0f, at.y, .05f); Assert.That(s, Is.InRange(.6f, 3f)); Assert.AreEqual(0f, at.x, 1e-3f);
            Vector3? Room(Vector3 a, Vector3 b) => b.z > 3f && a.z <= 3f ? new Vector3(b.x, b.y, 3f) : Floor(a, b); var (w, _) = Toss.Fly(new Vector3(0f, 1.5f, 0f), Vector3.forward, Room); Assert.Less(w.z, 3.01f, "not through a wall");
        }
        [Test] public void TwoPosesAreFree() { Assert.IsFalse(PoseUses.Dusted(0)); Assert.IsFalse(PoseUses.Dusted(1)); Assert.IsTrue(PoseUses.Dusted(2)); }
        [Test] public void HeldBreathLastsLongerInTheLocker() { float Last(float rate) { var l = new Lungs(); float t = 0f; do { l.Tick(true, 0f, .05f, rate); t += .05f; } while (l.Holding && t < 60f); return t; } Assert.Greater(Last(HideStyle.Of("locker").Air), Last(1f) * 1.3f); }
        [Test] public void EveryRoomOfTheNightHasAFloor() { foreach (var s in new[] { "attic", "carpark", "costume", "home", "lobby", "office", "plant", "roof", "salon", "staff", "stock", "trailer", "travel", "workshop" }) { string f = Surfaces.Of(s); Assert.IsNotNull(Surfaces.Clip(f, false)); Assert.Greater(Surfaces.Loudness(f), 0f); } Assert.AreEqual("metal", Surfaces.Of("attic")); Assert.AreEqual("carpet", Surfaces.OfArea("carpet")); Assert.IsNull(Surfaces.OfArea(null)); }
        [Test] public void EveryPromptOfThePlayerHasItsLine()
        {
            var j = JObject.Parse(File.ReadAllText(Path.Combine(Application.streamingAssetsPath, "lines", "ui_player.json"))); var missing = new List<string>(); void Need(string id) { if (string.IsNullOrEmpty((string)j[id]?["text"])) missing.Add(id); }
            foreach (var s in HideStyle.All) { Need("ui_player_hide_" + s.Family); Need("ui_player_in_" + s.Family); if (s.FeetUp) Need("ui_player_in_" + s.Family + "_good"); } foreach (var t in ThingKind.All) Need("ui_player_take_" + t.Type);
            foreach (var id in new[] { "leave", "pose", "film", "hold_breath", "hide_any", "ladder_up", "ladder_down", "hand_take", "hand_let_go", "take", "hang", "put_down", "hand_throw", "hand_keep", "wind_mouse", "power_bank", "read_map", "chalk_mark", "whisper_doll", "listen_walkie", "in_box_still", "in_sheet_still" }) Need("ui_player_" + id); CollectionAssert.IsEmpty(missing);
            // a key that does not exist would stay on the screen in braces
            foreach (var p in j.Properties()) foreach (Match m in Regex.Matches((string)p.Value["text"], @"\{(\w+)\}")) Assert.IsTrue(System.Enum.TryParse<GameAction>(m.Groups[1].Value, out _), p.Name + ": " + m.Value);
        }
        [Test] public void OneThingCanHaveAUseOfItsOwn()
        {
            HandUses.Clear(); try { int n = 0; bool may = false; HandUses.Set("chalk", () => n++); HandUses.Set("chalk_2", () => n += 10, () => may, "line"); HandUses.Of("chalk_2", "chalk").Do(); Assert.AreEqual(1, n, "not possible now: the use of its kind"); may = true; HandUses.Of("chalk_2", "chalk").Do(); Assert.AreEqual(11, n); Assert.IsNull(HandUses.Of("map", "walt_map")); Assert.IsNull(HandUses.Of(null, null)); HandUses.Remove("chalk"); Assert.IsNull(HandUses.Of("chalk", "chalk")); } finally { HandUses.Clear(); }
        }
        [Test] public void ChalkIsRememberedUntilTheRunEnds() { ChalkMarks.Clear(); try { ChalkMarks.Add(new Vector3(1f, 1f, 0f), Vector3.back); Assert.IsNotNull(ChalkMarks.Near(new Vector3(1.4f, 1f, 0f), 1f)); Assert.IsNull(ChalkMarks.Near(new Vector3(3f, 1f, 0f), 1f)); for (int i = 0; i < ChalkMarks.Most; i++) ChalkMarks.Add(new Vector3(100f + i, 0f, 0f), Vector3.back); Assert.AreEqual(ChalkMarks.Most, ChalkMarks.All.Count); Assert.IsNull(ChalkMarks.Near(new Vector3(1f, 1f, 0f), 1f), "the oldest goes"); } finally { ChalkMarks.Clear(); } }
        [Test] public void EverySoundOfHandsAndHidingIsHeard()
        {
            var files = new HashSet<string>(); foreach (var f in Directory.GetFiles(Path.Combine(Application.dataPath, "Audio", "SFX"))) if (f.EndsWith(".ogg") || f.EndsWith(".wav")) files.Add(Regex.Replace(Path.GetFileNameWithoutExtension(f), @"_\d+$", "")); var mute = new List<string>(); void Need(string n) { if (string.IsNullOrEmpty(n)) return; bool There(string x) => x != null && files.Contains(Regex.Replace(x, @"_\d+$", "")); if (!There(n) && !There(OneWatching.Audio.SoundTable.Alias(n))) mute.Add(n); }
            foreach (var s in HideStyle.All) { Need(s.InSound); Need(s.OutSound); Need(s.StirSound); } foreach (var t in ThingKind.All) { Need(t.TakeSound); Need(t.DownSound); Need(t.HitSound); } foreach (var n in new[] { "seat_flip", "coins_rattle", "fuel_drip", "dust_cloth", "chalk_tick", "walkie_bubbles", "doll_whisper", "doll_hello", "peeky_hum", "pa_feedback", "paper_slide" }) Need(n); CollectionAssert.IsEmpty(mute);
        }
        [Test] public void TheTrailLeadsBack() { FuelTrail.Clear(); try { FuelTrail.Show(new[] { Vector3.zero, new Vector3(1f, 0f, 0f), new Vector3(2f, 0f, 0f) }); Assert.AreEqual(new Vector3(1f, 0f, 0f), FuelTrail.Near(new Vector3(1.2f, 0f, .1f), 2f)); Assert.IsNull(FuelTrail.Near(new Vector3(9f, 0f, 0f), 2f)); } finally { FuelTrail.Clear(); } }
        [Test] public void HandsOnALadderTakeTurns([Values(.15f, .3f)] float first)
        {
            const float length = 5f; float eyeAt = 1.62f; float[] was = { float.NaN, float.NaN }; int grips = 0;
            for (float h = 0f; h <= length; h += .01f)
            {
                int still = 0; for (int s = 0; s < 2; s++)
                {
                    float y = LadderHands.At(h + eyeAt, s == 0, first, length, out float off); if (!float.IsNaN(was[s])) Assert.Less(Mathf.Abs(y - was[s]), .06f, $"no jump at {h}"); if (off < .001f) { still++; float n = (y - first) / ClimbModel.Rung; Assert.AreEqual(Mathf.Round(n), n, .01f, $"it holds a rung, not the air, at {h}"); } else grips++; was[s] = y;
                    Assert.Less(y, h + eyeAt + LadderHands.Above + .01f, "never over his head"); Assert.LessOrEqual(y, length - .09f, "the ladder ends at the floor above");
                }
                Assert.Greater(still, 0, $"one hand always holds on, at {h}");
            }
            Assert.Greater(grips, 50);
        }
        /// <summary>The ladder pose ends with the ladder: on the last rungs and when he steps off nothing of his hands stands before his eyes.</summary>
        [Test] public void AboveTheLadderNoHandIsInThePicture([Values(75f, 90f, 105f)] float fov, [Values(true, false)] bool right)
        {
            float v = Mathf.Tan(GazeMath.VerticalFov(fov) * .5f * Mathf.Deg2Rad); foreach (float h in new[] { 4.3f, 4.7f, 5f }) { var p = LadderHands.Pose(new Vector3(0f, h + 1.62f, -.24f), right, .3f, 5f, .12f); Vector3 w = p.Pos; ArmIk.Solve(new Vector3(.165f, -.245f, -.045f), ref w, .2615f, .2662f, Vector3.down, out _); for (int i = 0; i <= 6; i++) { var t = w + p.Fingers * (.12f * i / 6f); Assert.Less(t.y, -Mathf.Max(0f, t.z) * v, $"at {h}"); } }
        }
        [Test] public void OnTheLadderBothHandsReachTheirRungs([Values(true, false)] bool right)
        {
            for (float h = 0f; h < 2.5f; h += .05f) { var p = LadderHands.Pose(new Vector3(0f, h + 1.62f, -.24f), right, .3f, 5f, .12f); Assert.Less(Vector3.Distance(new Vector3(.165f, -.245f, -.045f), p.Pos), (.2615f + .2662f) * .985f, $"at {h}"); Assert.Greater(p.Hold, .35f); Assert.AreSame(Grasp.Bar, p.With); }
        }
        /// <summary>Fingers go round a thing: no open hand with something floating on it. Only a box stands on the palm.</summary>
        [Test] public void WhatHeCarriesIsInHisHand()
        {
            var boxes = new HashSet<string> { "echo_doll", "coin_tin", "repair_kit" }; foreach (var k in ThingKind.All)
            {
                if (k.Worn || k.Lamp || k.TwoHands) continue; var s = k.Seat; var p = s.Pose(.3f); if (s.How == Seat.Way.Palm) { Assert.IsTrue(boxes.Contains(k.Type), k.Type); Assert.Less(p.Pos.y + .3f, -.1f, "it does not stand before his eyes"); continue; }
                Assert.AreEqual(1f, p.Hold, k.Type); Assert.AreSame(s.With, p.With, k.Type); if (s.How == Seat.Way.Flat) continue;
                s.Put(p.Pos, p.Fingers, p.Back, new Quaternion(0f, 0f, 0f, 1f), new Bounds(Vector3.zero, Vector3.one * .1f), 1f, out var at, out var turn); Vector3 thumb = Vector3.Cross(p.Fingers, p.Back), held = at + turn * s.Grab - p.Pos;
                Assert.Less(Vector3.Distance(held, p.Fingers * s.With.At.x + p.Back * s.With.At.y + thumb * s.With.At.z), .002f, k.Type); Assert.AreEqual(s.With.At.x, Vector3.Dot(held, p.Fingers), .005f, k.Type); Assert.Greater(Vector3.Dot(turn * s.Thumb, thumb.normalized), .98f, k.Type);
            }
        }
        /// <summary>A hand on its way from the torch to a page goes through numbers in between.</summary>
        [Test] public void TheGraspDoesNotJump()
        {
            var g = Grasp.Loose(Grasp.Torch); g.Toward(Grasp.Paper, .5f); Assert.AreEqual((Grasp.Torch.Bend[1].y + Grasp.Paper.Bend[1].y) * .5f, g.Bend[1].y, .01f); Assert.AreEqual(66f, Grasp.Torch.Bend[1].y, "the pattern itself stays"); var m = HandPose.Mix(HandPose.Rest, HandPose.Read, .1f); Assert.AreSame(Grasp.Paper, m.With); m = HandPose.Mix(HandPose.Torch, HandPose.Read, .1f); Assert.IsNull(m.With);
        }
    }
    public class ChalkOnHisBackTests
    {
        static readonly Vector3[] cloth = { new(-1f, 0f, 0f), new(1f, 0f, 0f), new(1f, 2f, 0f), new(-1f, 2f, 0f), new(-1f, 0f, .4f), new(1f, 0f, .4f), new(1f, 2f, .4f) }; static readonly int[] front = { 0, 2, 1, 0, 3, 2, 4, 6, 5 };
        [Test] public void TheHandMeetsTheNearestCloth()
        {
            float best = 3f; Vector3 n = default; Assert.IsTrue(SurfaceRay.Nearest(cloth, front, new Vector3(.2f, 1f, -1f), Vector3.forward, ref best, ref n)); Assert.AreEqual(1f, best, 1e-4f, "the back, not the chest behind it"); Assert.AreEqual(-1f, n.z, 1e-4f, "towards the hand, whichever way the triangle is turned");
            best = 3f; Assert.IsTrue(SurfaceRay.Nearest(cloth, front, new Vector3(.2f, .5f, 2f), Vector3.back, ref best, ref n)); Assert.AreEqual(1.6f, best, 1e-4f); Assert.AreEqual(1f, n.z, 1e-4f); best = .5f; Assert.IsFalse(SurfaceRay.Nearest(cloth, front, new Vector3(.2f, 1f, -1f), Vector3.forward, ref best, ref n), "out of reach"); best = 3f; Assert.IsFalse(SurfaceRay.Nearest(cloth, front, new Vector3(4f, 1f, -1f), Vector3.forward, ref best, ref n));
        }
        [Test] public void ItIsATick() { var t = SurfaceRay.Tick; int low = 0; for (int i = 1; i < t.Length; i++) { Assert.Greater(t[i].x, t[i - 1].x, "drawn from left to right"); if (t[i].y < t[low].y) low = i; } Assert.That(low, Is.InRange(1, t.Length - 3)); Assert.Greater(t[^1].y, t[0].y + .08f, "the long stroke goes up on the right"); foreach (var p in t) Assert.That(p.z, Is.InRange(.004f, .02f)); }
    }
}
