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
        [Test] public void NothingThere() { Assert.IsNull(disk.Read(GameMode.Story)); Assert.IsFalse(disk.Recovered); }
        [Test] public void DamagedFileFallsBackToThePreviousCheckpoint()
        {
            disk.Write(Make("c2.01_first_person")); disk.Write(Make("c2.04_good_luck_doll")); disk.Flush(); var t = File.ReadAllText(File1); File.WriteAllText(File1, t.Substring(0, t.Length / 2));
            Assert.AreEqual("c2.01_first_person", disk.Read(GameMode.Story).Beat); Assert.IsTrue(disk.Recovered); Assert.IsTrue(File.Exists(File1 + ".corrupt"));
        }
        [Test] public void OneChangedCharacterIsNoticed() { disk.Write(Make("c2.01_first_person")); disk.Flush(); File.WriteAllText(File1, File.ReadAllText(File1).Replace("\"n\":7", "\"n\":8")); Assert.IsNull(disk.Read(GameMode.Story)); Assert.IsTrue(disk.Recovered); }
        [Test] public void CrashBetweenDeleteAndMoveUsesTheNewestFile() { disk.Write(Make("c2.01_first_person")); disk.Write(Make("c2.04_good_luck_doll")); disk.Flush(); File.Move(File1, File1 + ".tmp"); Assert.AreEqual("c2.04_good_luck_doll", disk.Read(GameMode.Story).Beat); }
        [Test] public void LastWriteWins() { for (int i = 0; i < 50; i++) disk.Write(Make("c2.01_first_person", i)); Assert.AreEqual(49, disk.Read(GameMode.Story).Views); }
        [Test] public void ModesAreSeparateAndSpeedrunsAreNotSaved() { var d = Make("co1.01_who_goes_first"); d.Mode = GameMode.Coop; disk.Write(d); Assert.IsNull(disk.Read(GameMode.Story)); Assert.IsNotNull(disk.Read(GameMode.Coop)); d.Mode = GameMode.Speedrun; disk.Write(d); Assert.IsNull(disk.Read(GameMode.Speedrun)); disk.Delete(GameMode.Coop); Assert.IsNull(disk.Read(GameMode.Coop)); }
        [Test] public void Meta() { var m = new FlagBag(); m.Set("endings", new List<int> { 1, 6 }); m.Set("best_story", 812.5f); disk.WriteMeta(m); var r = disk.ReadMeta(); CollectionAssert.AreEqual(new[] { 1, 6 }, r.Get<List<int>>("endings")); Assert.AreEqual(812.5f, r.Get("best_story", 0f)); }
        [Test] public void WriteErrorsAreReportedOnce() { Directory.CreateDirectory(dir); File.WriteAllText(Path.Combine(dir, "saves"), "a file where the folder should be"); disk.Write(Make("c2.01_first_person")); disk.Flush(); Assert.IsNotNull(disk.TakeError()); Assert.IsNull(disk.TakeError()); }
        [Test] public void NewerVersionIsNotOpened() { var t = Make("c2.01_first_person").ToText(); Assert.IsNotNull(SaveData.FromText(t)); Assert.IsNull(SaveData.FromText(t.Replace("ONEWATCHING-SAVE 1 ", "ONEWATCHING-SAVE 99 "))); }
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
