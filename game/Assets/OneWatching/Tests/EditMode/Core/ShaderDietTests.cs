using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>ShaderDiet leaves versions of the post effects out of the build. If the game starts to use one of them, the player would silently get another picture than the Editor.</summary>
    public class ShaderDietTests
    {
        [TestCase(@"highQualityFiltering(\.value\s*=\s*true|\.Override\(\s*true)")]
        [TestCase(@"\bdirtTexture\b|\bdirtIntensity(\.value\s*=|\.Override\()(?!\s*0\s*[;)])")]
        [TestCase(@"useFastSRGBLinearConversion\s*=\s*true")]
        [TestCase(@"allowPostProcessAlphaOutput\s*=\s*true")]
        public void NoCodeSwitchesOnWhatTheBuildLeavesOut(string pattern)
        {
            var hits = Directory.GetFiles(Path.Combine(Application.dataPath, "OneWatching"), "*.cs", SearchOption.AllDirectories).Where(f => !f.Contains("Tests") && !f.EndsWith("ShaderDiet.cs")).Where(f => Regex.IsMatch(File.ReadAllText(f), pattern)).Select(Path.GetFileName).ToArray();
            CollectionAssert.IsEmpty(hits, "take the matching word out of ShaderDiet.Never");
        }
        /// <summary>The plain version of the building's shaders exists for the weakest phone only.</summary>
        [Test] public void OnlyThePhoneIsPlain()
        {
            string art = Path.Combine(Application.dataPath, "Art", "Shaders"); foreach (var f in new[] { "OneWatchingWorld.shader", "OneWatchingTerrazzo.shader", "Fur/OneWatchingPorcelain.shader" }) StringAssert.Contains("multi_compile_fragment _ " + OneWatching.EditorTools.ShaderDiet.Lean, File.ReadAllText(Path.Combine(art, f))); StringAssert.Contains(OneWatching.EditorTools.ShaderDiet.Lean, File.ReadAllText(Path.Combine(Application.dataPath, "OneWatching", "Core", "SettingsService.cs")));
            foreach (var t in Tiers.All) Assert.AreEqual(t.Tier == Tier.PhoneLow, t.Plain);
        }
        /// <summary>The curve of a state stands in lighting.json, where no search through the code finds it. It may only be missing from the picture shaders where the table of colours holds it.</summary>
        [Test] public void NoCurveOfTheLightPlanIsLeftOutForGood()
        {
            var used = Regex.Matches(File.ReadAllText(Path.Combine(Application.streamingAssetsPath, "lighting.json")), "\"tonemapping\"\\s*:\\s*\"(\\w+)\"").Cast<Match>().Select(m => "_TONEMAP_" + m.Groups[1].Value.ToUpperInvariant()).Distinct().ToArray(); Assert.IsNotEmpty(used); foreach (var w in used) { CollectionAssert.DoesNotContain(OneWatching.EditorTools.ShaderDiet.Never, w); CollectionAssert.Contains(OneWatching.EditorTools.ShaderDiet.Curves, w); }
        }
    }
}
