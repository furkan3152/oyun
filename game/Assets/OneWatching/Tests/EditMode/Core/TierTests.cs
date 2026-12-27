using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    public class TierTests
    {
        static IEnumerable<TierSpec> Every => Tiers.All;
        [Test] public void TheTableIsInOrder() { for (int i = 0; i < Tiers.All.Length; i++) { var t = Tiers.All[i]; Assert.AreEqual(i, (int)t.Tier); Assert.AreEqual(Tiers.Keys.Length, t.Values.Length); Assert.AreSame(t, Tiers.Of(t.Phone, t.Preset)); for (int k = 0; k < Tiers.Keys.Length; k++) { Assert.IsTrue(Cfg.TryGet(Tiers.Keys[k], out var d)); Assert.That(t.Values[k], Is.InRange(d.Min, d.Max), t.Tier + " " + d.Key); } } Assert.AreEqual(5, Tiers.All.Length); }

        /// <summary>The computer version as it was before there were phones. Whoever changes a number here changes the leading version.</summary>
        [TestCase(Tier.PcLow, .75f, 0, 0, .25f, 1, 1, 1, 0, 3)] [TestCase(Tier.PcMiddle, 1f, 1, 1, .6f, 1, 1, 2, 1, 4)] [TestCase(Tier.PcHigh, 1f, 2, 1, 1f, 2, 1, 2, 2, 6)]
        public void TheComputerLosesNothing(Tier tier, float scale, float shadows, float ao, float dust, float aa, float bloom, float textures, float reflections, float lights)
        {
            var t = Tiers.Of(tier); CollectionAssert.AreEqual(new[] { scale, shadows, ao, dust, aa, bloom, textures, reflections, lights }, t.Values); Assert.IsFalse(t.Phone || t.Lean); Assert.AreEqual(0, t.Lines); Assert.AreEqual(1f, t.Sight); Assert.AreEqual(48, t.Lit); Assert.AreEqual(14, t.Back); Assert.AreEqual(t.Preset, t.Crowd); Assert.GreaterOrEqual(t.Lamps, 24); Assert.GreaterOrEqual(t.ShadowLamps, 4); Assert.AreEqual(4096, t.TextureMax); Assert.AreEqual(60, t.Fps); Assert.AreEqual("amd.fsr1", t.Upscaler);
            foreach (int lines in new[] { 720, 1080, 2160 }) Assert.AreEqual(scale, Tiers.Scale(t, scale, lines), 1e-5f);
        }

        // ---- what frightens is the same everywhere
        [Test] public void NoLevelTouchesWhatFrightens()
        {
            CollectionAssert.IsEmpty(Tiers.Keys.Intersect(Tiers.Untouchable)); foreach (var k in Tiers.Untouchable) Assert.IsTrue(Cfg.TryGet(k, out _), k);
            foreach (bool phone in new[] { false, true }) { var s = new SettingsStore { Phone = phone }; var was = new Dictionary<string, float>(); foreach (var d in Cfg.All) if (Array.IndexOf(Tiers.Keys, d.Key) < 0 && d.Key != Cfg.GfxPreset) { s.Set(d.Key, d.Min + d.Step); was[d.Key] = s.Get(d.Key, -9); } for (int p = 0; p < 3; p++) { s.Set(Cfg.GfxPreset, p); foreach (var (k, v) in was) Assert.AreEqual(v, s.Get(k, -9), $"{k}, preset {p}"); } }
        }
        [Test] public void EveryLevelHasTheKeyLightAndItsShadow() { foreach (var t in Every) { Assert.GreaterOrEqual(t.ShadowLamps, 1, "somebody stands in front of the one light of a scene, and his shadow falls to the player"); Assert.GreaterOrEqual(t.Lamps, 10); Assert.GreaterOrEqual(t.Lit, 10); Assert.GreaterOrEqual(t.Back, 8); if (t.Phone) { Assert.GreaterOrEqual(t.ShadowMap, 1024); Assert.GreaterOrEqual(t.ShadowDistance, 12f); } } }
        [Test] public void AFigureInTheDistanceIsStillAFigure() { foreach (var t in Every) if (t.Phone) foreach (int lines in new[] { 720, 1080, 1440, 1600 }) { Tiers.Ease = .7f; float worst = lines * Tiers.Scale(t, t.Value(Cfg.RenderScale), lines); Tiers.Ease = 1f; Assert.GreaterOrEqual(1.8f / (2 * 25f * Mathf.Tan(30f * Mathf.Deg2Rad)) * worst, 24f, $"{t.Tier} on {lines} lines: a man 25 metres away, in lines"); } }
        /// <summary>The key lamp of every beat burns on the weakest phone, and the scene has room for all but the furthest of its lamps. The two scenes with more are bright shops and have the same limit on a weak computer.</summary>
        [Test] public void TheKeyOfEveryBeatFitsTheWeakestPhone()
        {
            var j = Newtonsoft.Json.Linq.JObject.Parse(File.ReadAllText(Path.Combine(Application.streamingAssetsPath, "lighting.json"))); int n = 0, more = 0; var low = Tiers.Of(Tier.PhoneLow); Assert.GreaterOrEqual(low.Lamps, (int)j["budget"]["realtime_low"]); Assert.GreaterOrEqual(low.ShadowLamps, (int)j["budget"]["shadow_low"]);
            foreach (var (id, b) in (Newtonsoft.Json.Linq.JObject)j["beats"]) { n++; Assert.IsFalse(string.IsNullOrEmpty((string)b["key"]), id); if (b["lamps"] is Newtonsoft.Json.Linq.JObject l && l.Count > low.Lamps) more++; } Assert.Greater(n, 20); Assert.LessOrEqual(more, 3);
        }

        /// <summary>The numbers of the weakest phone follow from its graphics unit: whoever changes one has to find the time for it.</summary>
        [Test] public void AFrameOfTheWeakestPhoneFitsItsGraphicsUnit()
        {
            var t = Tiers.Of(Tier.PhoneLow); var l = t.Most; int wide = Mathf.RoundToInt(t.Lines * 2460f / 1080f); Assert.AreEqual(wide * t.Lines, l.Pixels, l.Pixels * .01f, "the points are those of the render scale"); FrameLimits At(float lines) => new() { Pixels = Mathf.RoundToInt(lines * lines * 2460f / 1080f), Layers = l.Layers, Triangles = l.Triangles, ShadowTriangles = l.ShadowTriangles }; float Left(float lines, float warm) => WeakestGpu.PerFragment(At(lines), t.Fps, 2460 * 1080, warm);
            Assert.Greater(Left(t.Lines, 1f), WeakestGpu.Need, "a cool phone keeps all its lines"); Assert.Greater(Left(t.Lines * .8f, WeakestGpu.Warm), WeakestGpu.Need, "a warm one gives two steps of them away"); Assert.LessOrEqual(t.LeastScale, .7f, "and one step is left for the heaviest places"); Assert.LessOrEqual(l.Triangles, WeakestGpu.TrianglesFor(l.Pixels) * 1.05f); Assert.Less(l.Draws, 1000);
            Assert.AreEqual(t.Lamps, l.Lamps); Assert.AreEqual(t.ShadowLamps, l.ShadowLamps); Assert.Less(l.TextureMB, t.Memory / 8); foreach (var x in Every) if (!x.Phone) { Assert.IsNull(x.Most); Assert.IsFalse(x.Plain); }
            Assert.Less(Left(702, 1f), WeakestGpu.Need, "65 percent of the lines would not fit, not even on a cool phone");
        }

        // ---- which machine gets what
        [TestCase("Adreno (TM) 610", 3700, 8, 0)] [TestCase("Adreno (TM) 740", 7400, 8, 1)] [TestCase("Adreno (TM) 740", 3700, 8, 0)] [TestCase("Adreno (TM) 710", 7400, 8, 0)] [TestCase("Adreno (TM) 830", 11300, 8, 1)] [TestCase("Mali-G57 MC2", 5600, 8, 0)] [TestCase("Mali-G78", 7500, 8, 1)] [TestCase("Mali-G610 MC6", 7500, 8, 1)] [TestCase("Mali-G310", 5600, 8, 0)] [TestCase("Immortalis-G720", 11500, 8, 1)] [TestCase("Samsung Xclipse 940", 7500, 10, 1)] [TestCase("Samsung Xclipse 530", 7500, 8, 0)] [TestCase("PowerVR B-Series", 5600, 8, 0)] [TestCase(null, 0, 0, 0)]
        public void Phones(string gpu, int ram, int cores, int preset) => Assert.AreEqual(preset, Tiers.Guess(true, gpu, ram / 2, ram, cores));
        [TestCase("NVIDIA GeForce RTX 4070", 12282, 32000, 16, 2)] [TestCase("NVIDIA GeForce GTX 1060", 6144, 16000, 8, 1)] [TestCase("Intel(R) UHD Graphics 620", 4096, 8000, 8, 0)] [TestCase("NVIDIA GeForce GTX 1060", 6144, 4000, 8, 0)] [TestCase("NVIDIA GeForce GTX 1060", 6144, 0, 8, 1)]
        public void Computers(string gpu, int vram, int ram, int cores, int preset) => Assert.AreEqual(preset, Tiers.Guess(false, gpu, vram, ram, cores));
        [Test] public void WhoCannotPlay() { Assert.IsNull(Tiers.Unfit(true, true, 3650)); Assert.IsNotNull(Tiers.Unfit(true, true, 2800)); Assert.IsNotNull(Tiers.Unfit(true, false, 7500)); Assert.IsNull(Tiers.Unfit(false, false, 2000)); }
        [Test] public void APhoneHasTwoLevelsAndTheMenuGoesRound() { var s = new SettingsStore { Phone = true }; s.Set(Cfg.GfxPreset, 1); Assert.AreEqual(1f, s.Get(Cfg.GfxPreset, 9)); Assert.AreEqual(0f, s.Get(Cfg.Reflections, 9)); s.Set(Cfg.GfxPreset, 2); Assert.AreEqual(0f, s.Get(Cfg.GfxPreset, 9)); s.Set(Cfg.Dust, .9f); Assert.AreEqual(-1f, s.Get(Cfg.GfxPreset, 9)); Assert.AreEqual(Tier.PhoneHigh, Tiers.Of(true, -1).Tier); }
        [Test] public void LinesOfAPhone() { var t = Tiers.Of(Tier.PhoneHigh); Assert.AreEqual(756f, 1440 * Tiers.Scale(t, 1f, 1440), .5f); Assert.AreEqual(720f, 720 * Tiers.Scale(t, 1f, 720), .5f); Tiers.Ease = .5f; Assert.AreEqual(756f * t.LeastScale, 1440 * Tiers.Scale(t, 1f, 1440), .5f); Tiers.Ease = 1f; }
    }

    public class GovernorTests
    {
        const float T = 1f / 30;
        static int Run(Governor g, float seconds, float dt, bool calm = true, int heat = 0, float work = 0) { int n = 0; for (float t = 0; t < seconds; t += dt) if (g.Tick(dt, T, work, calm, heat)) n++; return n; }
        [Test] public void AGoodMachineIsLeftAlone() { var g = new Governor(); Assert.AreEqual(0, Run(g, 300, T)); Assert.AreEqual(1f, g.Scale); }
        [Test] public void OneBadMomentIsNothing() { var g = new Governor(); for (int i = 0; i < 20; i++) { Run(g, 2, T * 2); Run(g, 6, T); } Assert.AreEqual(0, g.Level); }
        [Test] public void LongTroubleHelpsStepByStep() { var g = new Governor(); Run(g, 10, T * 1.6f); Assert.AreEqual(1, g.Level); Run(g, 200, T * 1.6f); Assert.AreEqual(Governor.Steps, g.Level); Assert.AreEqual(.7f, g.Scale, 1e-5f); }
        [Test] public void NothingChangesWhileHeIsHunted() { var g = new Governor(); Assert.AreEqual(0, Run(g, 120, T * 2, calm: false, heat: 3)); Assert.AreEqual(0, Run(g, 2, T * 2)); Run(g, 3, T * 2); Assert.AreEqual(1, g.Level, "after a few quiet seconds it helps"); }
        [Test] public void ItGivesBack() { var g = new Governor(); Run(g, 10, T * 1.6f); Run(g, 60, T, work: T * .5f); Assert.AreEqual(0, g.Level); Run(g, 10, T * 1.6f); Assert.AreEqual(1, g.Level); Run(g, 60, T, work: T * .5f); Assert.AreEqual(1, g.Level, "it does not go to and fro"); Run(g, 60, T, work: T * .5f); Assert.AreEqual(0, g.Level); }
        [Test] public void AFullFrameGivesNothingBack() { var g = new Governor(); Run(g, 10, T * 1.6f); Run(g, 600, T, work: T * .95f); Assert.AreEqual(1, g.Level); }
        [Test] public void Heat() { var g = new Governor(); Run(g, 30, T, heat: 2); Assert.AreEqual(2, g.Level); Run(g, 400, T, heat: 1); Assert.AreEqual(1, g.Level); }
        [TestCase(0, .8f, false, 0)] [TestCase(1, .8f, false, 1)] [TestCase(2, .8f, true, 2)] [TestCase(3, .8f, true, 3)] [TestCase(6, .8f, true, 3)] [TestCase(0, .1f, false, 1)] [TestCase(0, .1f, true, 0)] [TestCase(0, -1f, false, 0)] public void HeatAndBattery(int status, float battery, bool charging, int level) => Assert.AreEqual(level, Governor.Heat(status, battery, charging));
        [Test] public void Loading() { var g = new Governor(); for (int i = 0; i < 60; i++) Assert.IsFalse(g.Tick(2f, T, 0, true, 0)); }

        static int? Measure(float dt, float work, bool calm = true) { var m = new Trial(); for (int i = 0; i < 3000; i++) if (m.Tick(dt, T, work, calm) is { } v) return v; return null; }
        [Test] public void TheFirstMeasurement() { Assert.AreEqual(-1, Measure(T * 1.5f, 0)); Assert.AreEqual(0, Measure(T, 0)); Assert.AreEqual(0, Measure(T, T * .8f)); Assert.AreEqual(1, Measure(T, T * .3f)); Assert.IsNull(Measure(T, T * .3f, false)); }
    }

    public class SweepTests
    {
        const float Dt = .1f; static float When(Sweep s, bool calm, bool hidden, int free, float most = 300f) { for (float t = 0; t < most; t += Dt) if (s.Tick(Dt, calm, hidden, free)) return t; return -1; }
        [Test] public void NeverInAChase() { var s = new Sweep(); s.Ask(true); Assert.AreEqual(-1, When(s, false, false, 100)); Assert.IsTrue(s.Waiting); Assert.That(When(s, true, false, 100), Is.InRange(Sweep.Quiet - .2f, Sweep.Quiet + .2f), "and it is not forgotten"); }
        [Test] public void ABlackPictureIsTheBestMoment() { var s = new Sweep(); s.Ask(); Assert.Less(When(s, false, true, 0), .3f); Assert.AreEqual(-1, When(s, true, true, 2000), "once is enough"); }
        [Test] public void ANewChapterWaitsAWhileForIt() { var s = new Sweep(); s.Ask(); Assert.That(When(s, true, false, 2000), Is.InRange(Sweep.Hope - .3f, Sweep.Hope + .3f)); }
        [Test] public void ShortOfMemoryItIsDoneBefore() { var s = new Sweep(); Assert.That(When(s, true, false, Sweep.Short - 1), Is.InRange(0f, Sweep.Quiet + .3f)); Assert.Greater(When(s, true, false, Sweep.Short - 1), Sweep.Pause - 1f, "and then not again and again"); Assert.AreEqual(-1, When(new Sweep(), true, false, Sweep.Short + 1)); }
        [Test] public void WhatTheSystemSays()
        {
            var b = System.Text.Encoding.ASCII.GetBytes("MemTotal:        3870000 kB\nMemFree:          100000 kB\nMemAvailable:    1048576 kB\n"); Assert.AreEqual(1024, MemoryFacts.Of(b, b.Length, "MemAvailable")); Assert.AreEqual(0, MemoryFacts.Of(b, b.Length, "Available")); Assert.AreEqual(0, MemoryFacts.Of(b, b.Length, "VmRSS"));
        }
    }

    public class CatalogPartTests
    {
        [Test] public void EveryKindOfTheCatalogCanBeAPart() { foreach (var n in new[] { "GameObject", "Texture2D", "AudioClip", "AnimationClip", "TextAsset", "Material" }) Assert.IsNotNull(AssetCatalog.KindOf(n), n); Assert.IsNull(AssetCatalog.KindOf("Nonsense")); }
        [Test] public void NamesOfShippedFiles() { Assert.AreEqual("Shipped/lighting", Shipped.Resource("lighting.json")); Assert.AreEqual("Shipped/lines/ui", Shipped.Resource("lines/ui.json")); }
    }
}
