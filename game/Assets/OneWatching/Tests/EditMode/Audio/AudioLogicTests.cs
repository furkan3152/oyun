using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using OneWatching.Audio;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>Files under Assets, found from this source file so that the tests also run outside the Editor.</summary>
    static class TestFiles { public static string Path(string inAssets, [CallerFilePath] string here = "") { var d = System.IO.Path.GetDirectoryName(here); while (d != null && System.IO.Path.GetFileName(d) != "Assets") d = System.IO.Path.GetDirectoryName(d); return System.IO.Path.Combine(d ?? "Assets", inAssets); } }
    public class AudioLogicTests
    {
        [Test] public void TheFourthNoteWaitsUntilHeIsSafe()
        {
            var n = new FourNotes(); Assert.IsTrue(n.Allow(3)); n.Tick(.1f, true); for (int i = 0; i < 3; i++) Assert.IsTrue(n.Allow(i)); Assert.IsFalse(n.Allow(3)); Assert.IsTrue(n.Owed);
            float t = 0; while (!n.Tick(.1f, false)) { t += .1f; Assert.Less(t, 5); } Assert.GreaterOrEqual(t, FourNotes.SafeSeconds - .2f); Assert.IsFalse(n.Owed); Assert.IsFalse(n.Tick(.1f, false), "resolves once");
        }
        [Test] public void ALittleDangerRestartsTheWait() { var n = new FourNotes(); n.Tick(.1f, true); n.Allow(3); for (int i = 0; i < 20; i++) Assert.IsFalse(n.Tick(.1f, false)); n.Tick(.1f, true); for (int i = 0; i < 20; i++) Assert.IsFalse(n.Tick(.1f, false)); }
        [Test] public void TheWorldLeavesLayerByLayer() { for (float a = 0; a <= 1; a += .01f) for (int i = 1; i < 5; i++) Assert.GreaterOrEqual(Subtraction.LayerGain(a, i, 5) + 1e-5f, Subtraction.LayerGain(a, i - 1, 5)); for (int i = 0; i < 5; i++) { Assert.AreEqual(1, Subtraction.LayerGain(0, i, 5), 1e-5f); Assert.AreEqual(0, Subtraction.LayerGain(1, i, 5), 1e-4f); } }
        [TestCase(1f, 120f, 4, .15, 1.0)] [TestCase(.5f, 120f, 4, .15, 2.0)] public void CuesChangeOnTheBar(float pitch, float bpm, int beats, double lead, double want) => Assert.AreEqual(want, BarClock.UntilBoundary(48000 * 3, 48000, pitch, bpm, beats, lead, 48000 * 16), 1e-6);
        [Test] public void ACueNeverStartsInThePast() { for (int s = 0; s < 48000 * 4; s += 777) Assert.GreaterOrEqual(BarClock.UntilBoundary(s, 48000, 1, 97, 4, .15, 48000 * 40), .15 - 1e-9); }
        [Test] public void TheHeartFollowsFear() { var calm = new BodyClock(); var scared = new BodyClock(); int a = 0, b = 0; for (int i = 0; i < 60 * 20; i++) { if (calm.Tick(1 / 60f, 0, 0, 0, false, 1) == BodyClock.Out.Lub) a++; if (scared.Tick(1 / 60f, 1, 1, 0, false, 1) == BodyClock.Out.Lub) b++; } Assert.Greater(b, a * 1.4f); Assert.Greater(scared.HeartLevel, calm.HeartLevel); }
        [Test] public void NothingIsEverLouderThanTheCeiling()
        {
            var l = new SafetyLimiter(); l.Setup(48000, 2); var r = new System.Random(3); var d = new float[1024]; float peak = 0; for (int k = 0; k < 300; k++) { float g = k % 40 < 4 ? 12 : 1; for (int i = 0; i < d.Length; i++) d[i] = (float)(r.NextDouble() * 2 - 1) * g; l.Process(d, 2); if (k > 0) peak = Mathf.Max(peak, d.Max(Mathf.Abs)); } Assert.LessOrEqual(peak, .9f); Assert.Greater(peak, .2f);
        }
        /// <summary>A tone at a quarter of the rate whose samples all miss its top by 3 dB: what comes out of the converter must stay under the limit of the streaming sites, -1 dB.</summary>
        [Test] public void NothingBetweenTheSamplesIsLouderThanTheLimit()
        {
            var l = new SafetyLimiter(); l.Setup(48000, 2); var d = new float[9600]; for (int i = 0; i < d.Length / 2; i++) d[i * 2] = d[i * 2 + 1] = Mathf.Sin(i * Mathf.PI / 2 + Mathf.PI / 4) * 1.5f; l.Process(d, 2);
            for (int i = 400; i < 4800; i++) Assert.LessOrEqual(Mathf.Abs(d[i * 2]) * 1.4142f, .9f, "sample " + i);
        }
        [Test] public void OneEarHearsEverything()
        {
            var l = new SafetyLimiter { Mono = true }; l.Setup(48000, 2); var d = new float[4800]; for (int i = 0; i < 2400; i++) d[i * 2] = Mathf.Sin(i * .05f) * .2f; var c = (float[])d.Clone(); l.Process(d, 2);
            for (int i = 0; i < 2400; i++) { Assert.AreEqual(d[i * 2], d[i * 2 + 1], 1e-6f); if (i >= 96) Assert.AreEqual(c[(i - 96) * 2] * .5f, d[i * 2], 1e-4f); } Assert.AreEqual(0f, Cfg.TryGet(Cfg.Mono, out var m) ? m.Value : 1f, "off from the start");
        }
        [Test] public void QuietSoundIsNotTouched() { var l = new SafetyLimiter(); l.Setup(48000, 1); var d = new float[4800]; for (int i = 0; i < d.Length; i++) d[i] = Mathf.Sin(i * .05f) * .1f; var c = (float[])d.Clone(); l.Process(d, 1); for (int i = 0; i + 96 < d.Length; i++) Assert.AreEqual(c[i], d[i + 96], 1e-4f); }
        [Test] public void StandInsAreAudibleAndClean() { foreach (var n in new[] { "scrape", "lens", "body_lub", "body_in", "mg_spark", "mg_main", "mg_crank_slip", "mg_done", "mg_hiss", "jingle_box_4" }) { var d = Synth.Render(n); Assert.IsNotNull(d, n); float p = d.Max(Mathf.Abs); Assert.That(p, Is.InRange(.08f, 1f), n); Assert.IsFalse(d.Any(float.IsNaN), n); Assert.Less(Mathf.Abs(d[d.Length - 1]), n.EndsWith("hiss") ? 1 : .05f, n + " ends with a click"); } }
        [Test] public void DangerSoundsAreCriticalAndCaptioned() { foreach (var n in new[] { "mannequin_scrape", "scrape", "peeky_step", "peeky_step_back", "lens" }) { var i = SoundTable.Of(n); Assert.IsTrue(i.Critical, n); Assert.AreEqual(0, i.Priority, n); Assert.IsNotNull(i.Caption, n); } }
        /// <summary>"You can play the whole game without hearing it": what tells where somebody is, or hides him, is written down. These were only heard.</summary>
        [Test] public void WhatOnlyTheEarWasToldIsWrittenDown() { foreach (var n in new[] { "peeky_hum", "peeky_stitch", "peeky_servo_loop", "peeky_breath_3", "steps_above", "whispers_name_loop", "cabinets_scream_loop", "keys_jingle", "phone_buzz_loop", "mannequin_turn", "mannequin_turn_many", "doll_jingle_full" }) Assert.IsNotNull(SoundTable.Of(n).Caption, n); Assert.AreEqual(14f, SoundTable.Of("phone_type").Distance); Assert.IsTrue(SoundTable.Of("doll_jingle_full").Far); }
        [Test] public void TheQuietIsNeverABrokenConnection() { Assert.AreEqual(Subtraction.Bare, Subtraction.AirGain(1f, 4, 5), 1e-4f); for (int i = 0; i < 4; i++) Assert.AreEqual(0f, Subtraction.AirGain(1f, i, 5), 1e-4f, "everything else may go"); Assert.AreEqual(1f, Subtraction.AirGain(0f, 4, 5), 1e-4f); }
        [Test] public void TheDayLeavesRoomForTheNight() { Assert.Less(AudioDirector.ByDay(MusicState.MallDay, true), .55f); Assert.AreEqual(1f, AudioDirector.ByDay(MusicState.Chase, false)); Assert.AreEqual(1f, AudioDirector.ByDay(MusicState.MallDay, false), "the same tune in the false morning and in the horns at night is as loud as it was"); }
        [Test] public void AHunterIsHeardBeforeHeIsSeen()
        {
            foreach (var n in new[] { "mannequin_scrape", "peeky_step", "peeky_breath", "peeky_stitch", "lens", "glass_tap" }) Assert.IsTrue(SoundTable.Of(n).Hunter, n); foreach (var n in new[] { "foot_terrazzo", "door_open_wood", "drip", "chair_pull", "vacuum_bump" }) Assert.IsFalse(SoundTable.Of(n).Hunter, n);
            var c = AudioDirector.Carries(); float last = 2; for (float d = 0; d <= 1.001f; d += .05f) { float v = c.Evaluate(Mathf.Min(1, d)); Assert.LessOrEqual(v, last + 1e-3f, "never louder further off"); last = v; } Assert.AreEqual(0, c.Evaluate(1), 1e-3f);
            // recorded at -21 LUFS for a moment; the air of a corridor is -35, and it ducks for him
            float Through(float metres) => -21 + 20 * Mathf.Log10(c.Evaluate(metres / SoundTable.Of("mannequin_scrape").Distance) * AudioDirector.ThroughWall); Assert.Greater(Through(7f), -37, "seven metres off behind a shut door"); Assert.Less(Through(27f), -37, "half way down the hall it is under the air of the room"); Assert.Less(Through(37f), -42, "and the far end of the hall is a guess");
        }
        [Test] public void WhatHappensAtTheOtherEndOfTheHallIsHeardThere()
        {
            foreach (var n in new[] { "chain_link", "chain_drag", "padlock_shut", "key_unlock", "shutter_down", "shutter_slam", "radio_chatter", "doll_jingle_full" }) { var i = SoundTable.Of(n); Assert.IsTrue(i.Far, n); Assert.GreaterOrEqual(i.Distance, 60, n); Assert.IsFalse(i.Hunter, n + " is a place, not somebody who hunts"); }
            Assert.IsFalse(SoundTable.Of("shutter_rattle").Far); Assert.AreEqual(14, SoundTable.Of("doll_squeak").Distance); Assert.AreEqual(14, SoundTable.Of("mg_grab").Distance); Assert.Greater(SoundTable.Of("mg_crank_turn").Distance, 30, "the other one at the crank");
        }
        [Test] public void TheApplauseIsHisAndHeDoesNotTakeItAway()
        {
            foreach (var n in new[] { "applause_loop", "applause_to_one", "applause_cut", "glass_shatter" }) Assert.IsTrue(SoundTable.Of(n).Around, n); foreach (var n in new[] { "clap_one", "crowd_laugh", "tv_wall_loop", "glass_crack" }) Assert.IsFalse(SoundTable.Of(n).Around, n);
            Assert.IsTrue(SoundTable.Of("clap_one").Kept); Assert.IsFalse(SoundTable.Of("foot_wood").Kept); Assert.AreEqual(.4f, AudioDirector.AllRound(.1f), 1e-3f); Assert.AreEqual(1f, AudioDirector.AllRound(.7f), 1e-3f, "from another room it comes from there");
        }
        [Test] public void WhatIsPutSomewhereIsHeardFromThere() { foreach (var n in new[] { "cam_rec_off", "cam_rec_on", "ui_click", "ui_chat", "body_fall" }) Assert.Greater(SoundTable.Of(n).Distance, 10, n); }
        [Test] public void ATaskIsNoRewardAfterClosing() { Assert.AreEqual("ui_objective_night", AudioDirector.Task("ui_objective", true)); Assert.AreEqual("ui_objective_done_night", AudioDirector.Task("ui_objective_done", true)); Assert.AreEqual("ui_objective", AudioDirector.Task("ui_objective", false)); Assert.AreEqual("drip", AudioDirector.Task("drip", true)); }
        [Test] public void TheBuildingHoldsItsBreathOnlyForWhatIsNear() { Assert.AreEqual(1, AudioDirector.Nearness(0)); Assert.AreEqual(1, AudioDirector.Nearness(.1f)); Assert.That(AudioDirector.Nearness(.4f), Is.InRange(.4f, .7f)); Assert.AreEqual(0, AudioDirector.Nearness(.85f)); }
        [Test] public void TheVoiceBreaksOnlyWhereThereIsFearAndAVoice()
        {
            float[] Voice(float loud) { var d = new float[48000]; for (int i = 0; i < d.Length; i++) d[i] = loud * Mathf.Sin(i * .02f); return d; } float[] Run(float strength, float loud, string line) { var k = new VoiceCrackle(); k.Setup(48000); k.Begin(line); k.Strength = strength; var d = Voice(loud); k.Process(d, 1); return d; }
            float Off(float[] a, float[] b) { float s = 0; for (int i = 0; i < a.Length; i++) s += Mathf.Abs(a[i] - b[i]); return s / a.Length; } var clean = Voice(.5f);
            Assert.AreEqual(0f, Off(Run(0, .5f, "a"), clean), 1e-7f, "calm: the recording as it is"); Assert.AreEqual(0f, Off(Run(1, 0, "a"), Voice(0)), 1e-7f, "no voice, no crackle"); float little = Off(Run(.3f, .5f, "a"), clean), much = Off(Run(1, .5f, "a"), clean); Assert.Greater(little, 0f); Assert.Greater(much, little * 1.5f);
            Assert.AreEqual(0f, Off(Run(.7f, .5f, "a"), Run(.7f, .5f, "a")), 1e-7f, "the same line breaks in the same places"); Assert.Greater(Off(Run(.7f, .5f, "a"), Run(.7f, .5f, "b")), 1e-4f); foreach (var v in Run(1, .5f, "c")) Assert.Less(Mathf.Abs(v), .96f, "no peak above the voice");
            Assert.AreEqual(0f, VoiceCrackle.Amount(0, 100, false, false)); Assert.Greater(VoiceCrackle.Amount(.8f, 100, true, false), .6f); Assert.Less(VoiceCrackle.Amount(1, 0, true, true), .4f, "his mother holds longest");
        }
        [Test] public void EveryCaptionHasItsLine() { var j = JObject.Parse(File.ReadAllText(TestFiles.Path("StreamingAssets/lines/ui_audio.json"))); foreach (var s in SoundTable.All) if (s.Caption != null) StringAssert.StartsWith("[", (string)j[s.Caption]?["text"] ?? "", s.Caption); }
        [TestCase("1_low", true, 1, "low")] [TestCase("3", true, 3, "step")] [TestCase("Strings", true, 0, "strings")] [TestCase("Jingle", true, 0, "jingle")] [TestCase("vm1_03", false, 0, "")] [TestCase("12", false, 0, "")] [TestCase("0_low", false, 0, "")] [TestCase("wide", false, 0, "")]
        public void LayersAreReadFromTheFileName(string suffix, bool ok, int step, string role) { Assert.AreEqual(ok, MusicStems.Parse(suffix, out var r, out int s)); if (ok) { Assert.AreEqual(step, s); Assert.AreEqual(role, r); } }
        [Test] public void LayersComeInOneAfterAnother() { for (int s = 1; s <= 3; s++) { float was = 0; for (float t = 0; t <= 1; t += .02f) { float g = MusicStems.Gain("step", s, t); Assert.GreaterOrEqual(g + 1e-5f, was); was = g; if (s < 3) Assert.GreaterOrEqual(g + 1e-5f, MusicStems.Gain("step", s + 1, t)); } Assert.AreEqual(1, was, 1e-4f); } Assert.AreEqual(1, MusicStems.Gain("bed", 0, 0)); Assert.AreEqual(0, MusicStems.Gain("strings", 0, 0)); }
        [Test] public void TheLayerThatNeverStopsIsTheClock() { Assert.Less(MusicStems.Order("bed", 0), MusicStems.Order("strings", 0)); Assert.Less(MusicStems.Order("step", 1), MusicStems.Order("step", 2)); Assert.Less(MusicStems.Order("loop", 0), MusicStems.Order("applause", 0)); Assert.Less(MusicStems.Order("applause", 0), MusicStems.Order(MusicStems.Intro, 0)); }
        /// <summary>The score is delivered as files; a renamed file would be silence in the game and nothing else.</summary>
        [Test] public void EveryMusicStateHasItsScore()
        {
            string dir = TestFiles.Path("Audio/Music"); if (!Directory.Exists(dir)) Assert.Ignore("no music in this checkout"); var files = Directory.GetFiles(dir, "*.ogg").Select(Path.GetFileNameWithoutExtension).ToList(); var missing = new System.Collections.Generic.List<string>();
            foreach (MusicState m in Enum.GetValues(typeof(MusicState))) { if (m == MusicState.None) continue; string n = m.ToString(); if (!files.Any(f => string.Equals(f, n, StringComparison.OrdinalIgnoreCase) || f.StartsWith(n + "_", StringComparison.OrdinalIgnoreCase) && MusicStems.Parse(f.Substring(n.Length + 1), out var r, out int step) && MusicStems.Gain(r, step, 0) > .99f && r != MusicStems.Intro)) missing.Add(n); } CollectionAssert.IsEmpty(missing);
        }
        [Test] public void TheOpeningHandsOverOnTheBar() { Assert.AreEqual(6.6667, MusicStems.IntroLength(144, 4, 5, 9), .001); Assert.AreEqual(4, MusicStems.IntroLength(144, 4, 5, 4), .001); Assert.Greater(MusicStems.IntroLength(0, 4, 0, 10), 5); }
        [Test] public void TheHouseSpeaksRarelyAndOnlyIntoSilence()
        {
            var h = new HouseVoice(4); int said = 0; var heard = new int[HouseVoice.Words.Length]; for (float t = 0; t < 3600; t += .1f) { int w = h.Tick(.1f, true); if (w >= 0) { said++; heard[w]++; } } Assert.That(said, Is.InRange(38, 95)); Assert.Greater(heard[0], heard[2]); Assert.Greater(heard[2], 0);
            for (float t = 0; t < 600; t += .1f) Assert.AreEqual(-1, h.Tick(.1f, false)); float wait = 0; while (h.Tick(.1f, true) < 0) wait += .1f; Assert.Greater(wait, 17);
        }
        [TestCase("door_open_metal", "door_open_exit")] [TestCase("keypad_key_7", "keypad_key")] [TestCase("peeky_breath_2", "peeky_breath")] [TestCase("ladder_down", "shutter_down")] [TestCase("ladder_step", "foot_metal")] [TestCase("mg_key_soft", "switch_click")] [TestCase("footstep_tile", "foot_tile")] public void AMissingRecordingHasANeighbour(string name, string other) => Assert.AreEqual(other, SoundTable.Alias(name));
        [Test] public void TheBuildingIsOnTheAmbienceSlider() { foreach (var n in new[] { "vending_loop", "clock_loop", "drip", "far_creak", "roof_tick", "tv_wall_loop", "elec_hum_loop", "popcorn_loop" }) { var i = SoundTable.Of(n); Assert.AreEqual(Bus.Ambience, i.Bus, n); Assert.IsFalse(i.Critical, n); } }
    }

    public class MuteTests
    {
        [Test] public void TheQuietestCountsAndNobodyTakesTheHandOfAnother()
        {
            var m = new Audio.MuteBook(); Assert.IsTrue(m.Set(Audio.MuteBook.Story, .4f)); Assert.IsFalse(m.Set("hiding", .2f)); Assert.AreEqual(.4f, m.Amount); Assert.IsTrue(m.Set("peeky", 1f)); Assert.IsFalse(m.Set("hiding", 0f)); Assert.AreEqual(1f, m.Amount, "he still holds it");
            Assert.IsTrue(m.Set("peeky", 0f)); Assert.AreEqual(.4f, m.Amount); m.Set("nobody", 0f); Assert.IsTrue(m.Set(Audio.MuteBook.Story, 0f)); Assert.AreEqual(0f, m.Amount); m.Set("idle", 3f); Assert.AreEqual(1f, m.Amount); m.Clear(); Assert.AreEqual(0f, m.Amount);
            Assert.IsTrue(m.Set("peeky", .8f)); m.Set(Audio.MuteBook.Story, -1f); Assert.IsTrue(m.Spared); Assert.AreEqual(0f, m.Amount, "where nobody minds he takes nothing away"); m.Set("hiding", .3f); Assert.AreEqual(.3f, m.Amount); m.Set("hiding", 0f); m.Set(Audio.MuteBook.Story, 0f); Assert.IsFalse(m.Spared); Assert.AreEqual(.8f, m.Amount); m.Set(Audio.MuteBook.Story, -1f); m.Clear(); Assert.IsFalse(m.Spared);
        }
    }
    public class RoomGraphTests
    {
        static Layout L => Layout.Parse(File.ReadAllText(TestFiles.Path("StreamingAssets/layout.json")));
        [Test] public void SoundFindsAWayBetweenAllOpenRooms() { var l = L; var g = new RoomGraph(l); var a = l.Get("atrium_center"); g.Solve(a.Room, a.Pos + Vector3.up * 1.6f); foreach (var id in new[] { "panel_bellamys", "security_desk", "food_center", "generator_main", "chapel_center", "cinema_screen" }) { var x = l.Get(id); Assert.Less(g.Evaluate(g.Room(x.Room), x.Pos).Distance, 150, id); } }
        [Test] public void AClosedDoorMufflesAndAnOpenOneDoesNot()
        {
            var l = L; var g = new RoomGraph(l); var ear = l.Get("bellamys_center"); var src = l.Get("atrium_center"); var p = g.Portals.Find(x => x.Door == "d_bellamys"); Assert.IsNotNull(p); foreach (var q in g.Portals) if (q.Door != null) q.Open = 0; g.Solve(ear.Room, ear.Pos + Vector3.up * 1.6f); var shut = g.Evaluate(g.Room(src.Room), src.Pos); p.Open = 1; g.Solve(ear.Room, ear.Pos + Vector3.up * 1.6f); var open = g.Evaluate(g.Room(src.Room), src.Pos); Assert.Greater(open.Gain, shut.Gain * 2); Assert.Greater(open.Cutoff, shut.Cutoff * 2); Assert.IsFalse(open.SameRoom);
        }
        [Test] public void ACrackLetsMostOfTheSoundThrough() { Assert.AreEqual(1f, DoorSound.Open(null)); Assert.AreEqual(0f, DoorSound.Open(0f)); Assert.AreEqual(1f, DoorSound.Open(.6f)); Assert.Greater(DoorSound.Open(.37f), .8f, "a grille a metre up"); Assert.Less(DoorSound.Open(.03f), .3f, "a hand above the floor"); }
        [Test] public void InTheSameRoomNothingIsLost() { var l = L; var g = new RoomGraph(l); var a = l.Get("bellamys_center"); g.Solve(a.Room, a.Pos); var p = g.Evaluate(g.Room(a.Room), a.Pos + Vector3.right * 3); Assert.IsTrue(p.SameRoom); Assert.AreEqual(1, p.Gain, 1e-4f); Assert.AreEqual(3, p.Distance, .01f); }
    }
}
