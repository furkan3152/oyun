using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using OneWatching.World;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>The sky over the lot and the roof: what it gives, and that it is seen only where there is an opening.</summary>
    public class SkyTests
    {
        static LightPlan plan; static LightPlan Plan => plan ??= LightPlan.Parse(File.ReadAllText(Path.Combine(Application.streamingAssetsPath, "lighting.json"))); static float Sum(Color c) => c.r + c.g + c.b;
        static string Shader(string file) => File.ReadAllText(Path.Combine(Application.dataPath, "Art", "Shaders", file)); static float Number(string text, string name) => float.Parse(Regex.Match(text, name + @"\s*=\s*(-?[\d.]+)").Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);

        [Test] public void AStateSaysOnlyWhatIsDifferent()
        {
            var night = Skies.Of(LightPreset.Blackout); Assert.IsNull(Skies.Parse(null, night)); var s = Skies.Parse(Newtonsoft.Json.Linq.JObject.Parse("{\"top\":\"#ffffff\",\"level\":0.5,\"cloud\":3}"), night).Value; Assert.AreEqual(.5f, s.Top.g, .001f); Assert.AreEqual(night.Edge, s.Edge); Assert.AreEqual(1, s.Cloud); Assert.AreEqual(night.Lamp, s.Lamp);
            var half = Skies.Lerp(night, s, .5f); Assert.That(half.Top.r, Is.InRange(night.Top.r, s.Top.r)); Assert.AreEqual(s.Top, Skies.Lerp(night, s, 1).Top);
        }
        [Test] public void WhatTheStoryWaitsForGetsLighter()
        {
            foreach (var id in new[] { "roof_night", "dawn" }) { var s = Plan.States[id]; Assert.IsTrue(s.Dome.HasValue && s.Later.HasValue, id); Assert.Greater(Sum(s.Later.Value.Light), Sum(s.Dome.Value.Light) * 1.5f, id + ": nobody would see that an hour has gone"); Assert.Less(s.Later.Value.Lamp, s.Dome.Value.Lamp, id); }
            var morning = Plan.States["dawn"].Later.Value.Rise; Assert.Greater(morning.r, morning.b * 2, "the first yellow of the night"); Assert.Less(Sum(Plan.States["roof_night"].Later.Value.Light), Sum(Plan.States["dawn"].Dome.Value.Light), "the roof comes before the doors");
        }
        [Test] public void AtNightTheFrontOfTheMallIsDead()
        {
            foreach (var p in new[] { LightPreset.Blackout, LightPreset.Generator }) { var z = LightPresets.Look(p, LightPresets.Kind.Street); Assert.AreEqual(0, z.Main); Assert.Less(z.Emer, .1f); } Assert.Greater(LightPresets.Look(LightPreset.Open, LightPresets.Kind.Street).Main, .1f);
            foreach (var e in new[] { "end.3", "end.4", "end.5", "end.6" }) { var b = Plan.Beats[e]; Assert.AreEqual(.15f, b.Lamps["lot_lamp"], .001f, e); if (e != "end.3") Assert.IsTrue(b.Lamps.ContainsKey("doors_rim"), e + ": nobody in the doorway has an edge"); } Assert.AreEqual("entrance", Plan.Lamps["doors_rim"].Room);
        }
        /// <summary>The shader lets the sky in through two openings. They have to be where the plan has them, and not a hand wider than their frames.</summary>
        [Test] public void TheSkyComesInOnlyThroughDoorsAndGlassRoof()
        {
            var l = Layout.Load(); string t = Shader("OneWatchingSky.shader"); var door = l.Doors["d_main"]; Assert.AreEqual(door.Pos.z, Number(t, "DOOR_Z"), .05f); Assert.That(Number(t, "DOOR_TOP"), Is.InRange(door.H, door.H + .2f)); float side = Number(t, "DOOR_X"); Assert.That(side, Is.InRange(door.W / 2, 6.8f));
            var hole = l.Holes.Where(h => h.Kind == "skylight").Select(Solids.RectOf).First(); Assert.That(Number(t, "GLASS_X"), Is.InRange(hole.width / 2, hole.width / 2 + .1f)); Assert.That(Number(t, "GLASS_Z"), Is.InRange(hole.height / 2, hole.height / 2 + .1f)); Assert.AreEqual(Vector2.zero, hole.center);
            var roof = l.Rooms["roof"]; Assert.AreEqual(roof.Y, Number(t, "ROOF_Y"), .01f); Assert.Less(Number(t, "GLASS_Y"), roof.Y); StringAssert.Contains("return false;", t);
        }
        [Test] public void AWindowFarAwayHasItsOwnCurrent()
        {
            var m = new WorldManifest(); m.ReadEnv("{\"materials\":{\"emi_window_far\":{\"set\":\"smooth\",\"col\":\"#ffffff\",\"emi\":\"#e8b878\",\"estr\":0.5,\"layer\":\"own\"}},\"zones\":{}}"); Assert.AreEqual(2, m.Find("emi_window_far").Layer);
            string file = Path.Combine(Application.dataPath, "Art", "Env", "manifest.json"); if (!File.Exists(file)) Assert.Ignore("no rooms yet"); m = new WorldManifest(); m.ReadEnv(File.ReadAllText(file)); Assert.AreEqual(2, m.Find("emi_window_far").Layer); Assert.AreEqual(0, m.Find("emi_sodium").Layer, "it glows while its lamp burns"); foreach (var w in new[] { "mat_paver_wet", "mat_joint_wet", "mat_puddle_paver", "mat_tar_seam" }) Assert.IsNotNull(m.Find(w), w);
        }
    }
}
