using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using OneWatching.World;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>What a scene asks of the plan of light, and whether the plan has it.</summary>
    public class NightLightTests
    {
        static LightPlan plan; static LightPlan Plan => plan ??= LightPlan.Parse(File.ReadAllText(Path.Combine(Application.streamingAssetsPath, "lighting.json")));
        static IEnumerable<string> Sources => Directory.GetFiles(Malls.Asset("OneWatching/Story"), "*.cs", SearchOption.AllDirectories);

        [Test] public void EveryLampAScenePutsItsHandOnIsInThePlan()
        {
            var own = new HashSet<string>(Malls.Night.SelectMany(m => m.l.Lights.Keys)); var ask = new Regex("(?:PlanLamps\\.(?:Set|Sink)\\((?:[a-z]\\w*, )?|World\\?\\.Lamp\\(|const string High = |, Far = )\"([a-z0-9_ ]+)\""); int n = 0;
            foreach (var f in Sources) foreach (Match m in ask.Matches(File.ReadAllText(f))) foreach (var id in m.Groups[1].Value.Split(' ', StringSplitOptions.RemoveEmptyEntries)) { n++; Assert.IsTrue(id.StartsWith("bedroom_", StringComparison.Ordinal) || /* not a lamp but the clock of the sky: 0 as the state has it, 1 what the state calls "later" */ id == "sky" && Plan.States.Values.Count(x => x.Later.HasValue) >= 2 || Plan.Lamps.ContainsKey(id) || Plan.Heads.Any(h => h.Id == id) || own.Contains(id), $"{Path.GetFileName(f)}: no lamp '{id}'"); }
            Assert.Greater(n, 40);
        }
        [Test] public void EveryEndingHasALightOfItsOwn()
        {
            foreach (var e in new[] { Endings.RedLight, Endings.Morning, Endings.Viral, Endings.NumberEight, Endings.TakeHisHand })
            {
                var b = Plan.BeatOf(e); Assert.IsNotNull(b, e); bool studio = e == Endings.TakeHisHand; Assert.AreEqual(studio ? LightPreset.Flashback1996 : LightPreset.Blackout, Plan.States[b.State].Preset, e + " stands in another light than its scene");
                Assert.IsTrue(b.Lamps.Keys.Any(l => Plan.Lamps[l].Room == (studio ? "studio_1996" : "entrance")), e + " is dark where it happens");
            }
            Assert.AreEqual("bedroom", Plan.BeatOf("end.4_home").State); Assert.AreEqual("bedroom", Plan.BeatOf(Beats.Supper).State);
        }
        [Test] public void WhatHeCarriesShinesWhereHeIs()
        {
            foreach (var id in new[] { "candle_hand", "danny_phone", "phone_mom", "phone_screen" }) Assert.AreEqual("player", Plan.Lamps[id].Follow, id); Assert.AreEqual("taped_flashlight", Plan.Lamps["taped_beam"].Follow); Assert.IsTrue(Plan.BeatOf("c4.04_the_warm_chair").Lamps.ContainsKey("taped_beam"));
        }
    }
}
