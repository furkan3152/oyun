using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    public class SaveTests
    {
        string dir; SaveSystem disk;
        [SetUp] public void Up() { dir = Path.Combine(Path.GetTempPath(), "ow_save_" + System.Guid.NewGuid().ToString("N")); disk = new SaveSystem(dir); }
        [TearDown] public void Down() { disk.Flush(); if (Directory.Exists(dir)) Directory.Delete(dir, true); }
        string File1 => Path.Combine(dir, "saves", "story.sav");
        static SaveData Make(string beat, int views = 0) { var r = new RunState { Difficulty = Difficulty.Lost, Views = views, RunTime = 12.5f }; r.Flags.Set("pos", new Vector3(1, 2, 3)); r.Flags.Set("mode", LightPreset.Blackout); r.Flags.Set("name", "D\u00e9\u2014\"x\""); r.Flags.Set("n", 7); r.Items["fuse"] = 2; r.Save(beat); return r.Checkpoint; }

        [Test] public void RoundTrip()
        {
            disk.Write(Make("c3.05_chapel", 9)); var d = disk.Read(GameMode.Story); var r = new RunState(); r.Load(d);
            Assert.AreEqual("c3.05_chapel", r.Beat); Assert.AreEqual(Difficulty.Lost, r.Difficulty); Assert.AreEqual(9, r.Views); Assert.AreEqual(12.5f, r.RunTime); Assert.AreEqual(new Vector3(1, 2, 3), r.Flags.Get<Vector3>("pos")); Assert.AreEqual(LightPreset.Blackout, r.Flags.Get<LightPreset>("mode"));
            Assert.AreEqual("D\u00e9\u2014\"x\"", r.Flags.Get<string>("name")); Assert.AreEqual(7, r.Flags.Get<int>("n")); Assert.AreEqual(7f, r.Flags.Get<float>("n")); Assert.AreEqual(2, r.Items["fuse"]); Assert.IsFalse(disk.Recovered);
        }
        /// <summary>The game was started twice: the second one leaves everything as the first one wants it.</summary>
        [Test] public void WhoeverIsShutWritesNothing()
        {
            disk.Write(Make("c2.01_first_person", 5)); disk.Flush(); var second = new SaveSystem(dir) { Shut = true }; second.Write(Make("c0.01_cold_open")); second.WriteMeta(new FlagBag()); second.Delete(GameMode.Story); second.Flush();
            Assert.AreEqual(5, second.Read(GameMode.Story).Views); Assert.IsFalse(File.Exists(Path.Combine(dir, "meta.sav"))); Assert.IsNull(second.TakeError()); second.Shut = false; second.Write(Make("c2.04_good_luck_doll")); second.Flush(); Assert.AreEqual("c2.04_good_luck_doll", disk.Read(GameMode.Story).Beat);
        }
        /// <summary>Escape and Start lead out of everything, so nobody can give them away.</summary>
        [Test] public void TheWayOutStaysWhereItIs() { foreach (bool pad in new[] { false, true }) Assert.IsTrue(GameInput.Fixed(GameAction.Pause, pad)); Assert.IsFalse(GameInput.Fixed(GameAction.Interact, true)); Assert.IsFalse(GameInput.Fixed(GameAction.Move, false)); }
        [Test] public void NothingThere() { Assert.IsNull(disk.Read(GameMode.Story)); Assert.IsFalse(disk.Recovered || disk.Lost); }
        [Test] public void DamagedFileFallsBackToThePreviousCheckpoint()
        {
            disk.Write(Make("c2.01_first_person")); disk.Write(Make("c2.04_good_luck_doll")); disk.Flush(); var t = File.ReadAllText(File1); File.WriteAllText(File1, t.Substring(0, t.Length / 2));
            Assert.AreEqual("c2.01_first_person", disk.Read(GameMode.Story).Beat); Assert.IsTrue(disk.Recovered); Assert.IsFalse(disk.Lost); Assert.IsTrue(File.Exists(File1 + ".corrupt"));
        }
        [Test] public void OneChangedCharacterIsNoticed() { disk.Write(Make("c2.01_first_person")); disk.Flush(); File.WriteAllText(File1, File.ReadAllText(File1).Replace("\"n\":7", "\"n\":8")); Assert.IsNull(disk.Read(GameMode.Story)); Assert.IsTrue(disk.Recovered); Assert.IsTrue(disk.Lost); }
        [Test] public void CrashBetweenDeleteAndMoveUsesTheNewestFile() { disk.Write(Make("c2.01_first_person")); disk.Write(Make("c2.04_good_luck_doll")); disk.Flush(); File.Move(File1, File1 + ".tmp"); Assert.AreEqual("c2.04_good_luck_doll", disk.Read(GameMode.Story).Beat); }
        [Test] public void LastWriteWins() { for (int i = 0; i < 50; i++) disk.Write(Make("c2.01_first_person", i)); Assert.AreEqual(49, disk.Read(GameMode.Story).Views); }
        [Test] public void ModesAreSeparateAndSpeedrunsAreNotSaved() { var d = Make("co1.01_in_the_car"); d.Mode = GameMode.Coop; disk.Write(d); Assert.IsNull(disk.Read(GameMode.Story)); Assert.IsNotNull(disk.Read(GameMode.Coop)); d.Mode = GameMode.Speedrun; disk.Write(d); Assert.IsNull(disk.Read(GameMode.Speedrun)); disk.Delete(GameMode.Coop); Assert.IsNull(disk.Read(GameMode.Coop)); }
        [Test] public void Meta() { var m = new FlagBag(); m.Set("numbers", new List<int> { 1, 6 }); m.Set("best_story", 812.5f); disk.WriteMeta(m); var r = disk.ReadMeta(); CollectionAssert.AreEqual(new[] { 1, 6 }, r.Get<List<int>>("numbers")); Assert.AreEqual(812.5f, r.Get("best_story", 0f)); }
        [Test] public void WriteErrorsAreReportedOnce() { Directory.CreateDirectory(dir); File.WriteAllText(Path.Combine(dir, "saves"), "a file where the folder should be"); disk.Write(Make("c2.01_first_person")); disk.Flush(); Assert.IsNotNull(disk.TakeError()); Assert.IsNull(disk.TakeError()); }
        [Test] public void NewerVersionIsNotOpened() { var t = Make("c2.01_first_person").ToText(); Assert.IsNotNull(SaveData.FromText(t)); Assert.IsNull(SaveData.FromText(t.Replace($"ONEWATCHING-SAVE {SaveData.Current} ", "ONEWATCHING-SAVE 99 "))); }
        /// <summary>A save of version 1 as the game wrote it: no chapters to go back to but the two old places, habits with single precision.</summary>
        [Test] public void VersionOneStillOpens()
        {
            const string At = @"""Views"":3,""Mode"":0,""Difficulty"":1,""RunTime"":61.5,""SavedUtc"":""2026-12-25T10:00:00Z"",""Items"":{""camera"":1},""Sanity"":{""Value"":97.0,""spent"":{},""once"":[""clip:n01""],""Clips"":1},""Deaths"":{""Total"":1,""ByPeeky"":1,""ByMannequin"":0,""atCheckpoint"":{},""inRoom"":{},""TranscriptSent"":false}";
            string flags = @"""Flags"":{""seed"":7,""playthrough"":1,""tapes"":[""T3""],""mind_book"":""{\""pro\"":[0.0,2.0,0.0,0.0,0.0,0.0,0.0],\""con\"":[0.0,0.0,0.0,0.0,0.0,0.0,0.0],\""turnAt\"":[-1000000.0,-1000000.0,-1000000.0,-1000000.0,-1000000.0,-1000000.0,-1000000.0],\""on\"":[0,1,0,0,0,0,0],\""times\"":[0,0,2,0,0,0,0,0,0,0,0,0,0,0],\""entries\"":[\""HIDE:c1.08.1\"",\""HIDE:c1.08.2\""],\""shown\"":[],\""border\"":2,\""strain\"":0.35}""}";
            string body = "{\"Version\":1,\"Beat\":\"c1.09_mall_is_yours\"," + At + "," + flags + ",\"Branches\":{\"c1.07_dinners_ready\":{\"Version\":1,\"Beat\":\"c1.07_dinners_ready\"," + At + ",\"Flags\":{}}}}";
            var d = SaveData.FromText($"ONEWATCHING-SAVE 1 {SaveData.Crc32(body):x8}\n{body}"); Assert.IsNotNull(d); Assert.AreEqual(SaveData.Current, d.Version); Assert.IsNull(d.Branches); Assert.AreEqual(0, d.ChapterStarts().Count); Assert.IsNull(d.Ended);
            var r = new RunState(); r.Load(d); Assert.AreEqual("c1.09_mall_is_yours", r.Beat); Assert.AreEqual(.4f, r.Night.Mind.Lean(Habit.HIDE), 1e-5f); Assert.AreEqual(1, r.Night.Mind.On(Habit.HIDE)); Assert.AreEqual(.35f, r.Night.Mind.Strain, 1e-5f); Assert.AreEqual(1, r.Items["camera"]); CollectionAssert.AreEqual(new[] { "T3" }, r.Flags.Get<List<string>>("tapes"));
            Assert.IsTrue(r.Save("c2.01_first_person")); CollectionAssert.AreEqual(new[] { "c2.01_first_person" }, r.Checkpoint.ChapterStarts()); Assert.IsNotNull(SaveData.FromText(r.Checkpoint.ToText()));
        }
    }

    public class SettingsStoreTests
    {
        [Test] public void DefaultsBeatTheCallersFallback() { var s = new SettingsStore(); Assert.AreEqual(75f, s.Get(Cfg.Fov, 10)); Assert.AreEqual(3f, s.Get("unknown", 3)); Assert.IsTrue(s.On(Cfg.Subtitles, false)); }
        [Test] public void ValuesAreClamped() { var s = new SettingsStore(); s.Set(Cfg.Fov, 500); Assert.AreEqual(105f, s.Get(Cfg.Fov, 0)); s.Set(Cfg.Fov, float.NaN); Assert.AreEqual(105f, s.Get(Cfg.Fov, 0)); }
        [Test] public void PresetsWriteTheirValuesAndSingleChangesMakeItCustom()
        {
            var s = new SettingsStore(); var seen = new List<string>(); s.Changed += seen.Add; s.Set(Cfg.GfxPreset, 0); Assert.AreEqual(0f, s.Get(Cfg.Ao, 1)); Assert.AreEqual(.75f, s.Get(Cfg.RenderScale, 1)); CollectionAssert.Contains(seen, Cfg.Ao); CollectionAssert.Contains(seen, Cfg.GfxPreset);
            s.Set(Cfg.Ao, 1); Assert.AreEqual(-1f, s.Get(Cfg.GfxPreset, 0)); s.Set(Cfg.Ao, 0); Assert.AreEqual(0f, s.Get(Cfg.GfxPreset, -1)); seen.Clear(); s.Set(Cfg.Ao, 0); Assert.IsEmpty(seen);
        }
        [Test] public void ResetGroupRestoresDefaults() { var s = new SettingsStore(); s.Set(Cfg.GfxPreset, 2); s.Set(Cfg.VolMusic, .1f); s.ResetGroup("graphics"); foreach (var d in Cfg.All) if (d.Group == "graphics") Assert.AreEqual(d.Value, s.Get(d.Key, -9), d.Key); Assert.AreEqual(.1f, s.Get(Cfg.VolMusic, 0), .001f); }
        [Test] public void FileRoundTrip() { var s = new SettingsStore(); s.Set(Cfg.Fov, 90); var c = new SettingsStore(); c.Load(SaveJson.Parse<Dictionary<string, float>>(s.ToText())); Assert.AreEqual(90f, c.Get(Cfg.Fov, 0)); }
        [TestCase("Intel(R) UHD Graphics 620", 4096, 8, 0)] [TestCase("NVIDIA GeForce GTX 1060", 6144, 8, 1)] [TestCase("NVIDIA GeForce RTX 4070", 12282, 16, 2)] [TestCase("llvmpipe (LLVM 19)", 8000, 4, 0)] [TestCase("Intel(R) Arc A770", 16384, 12, 2)] public void Guess(string gpu, int mb, int cores, int preset) => Assert.AreEqual(preset, SettingsStore.Guess(gpu, mb, cores));
        [Test] public void EveryDefaultIsInsideItsLimits() { var keys = new HashSet<string>(); foreach (var d in Cfg.All) { Assert.IsTrue(d.Value >= d.Min && d.Value <= d.Max, d.Key); Assert.IsTrue(keys.Add(d.Key), "twice: " + d.Key); } }
    }
}
