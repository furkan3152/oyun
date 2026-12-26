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
        [TestCase(@"TonemappingMode\.(ACES|AGX|AgX)")]
        [TestCase(@"highQualityFiltering(\.value\s*=\s*true|\.Override\(\s*true)")]
        [TestCase(@"\bdirtTexture\b|\bdirtIntensity(\.value\s*=|\.Override\()(?!\s*0\s*[;)])")]
        [TestCase(@"useFastSRGBLinearConversion\s*=\s*true")]
        [TestCase(@"allowPostProcessAlphaOutput\s*=\s*true")]
        public void NoCodeSwitchesOnWhatTheBuildLeavesOut(string pattern)
        {
            var hits = Directory.GetFiles(Path.Combine(Application.dataPath, "OneWatching"), "*.cs", SearchOption.AllDirectories).Where(f => !f.Contains("Tests") && !f.EndsWith("ShaderDiet.cs")).Where(f => Regex.IsMatch(File.ReadAllText(f), pattern)).Select(Path.GetFileName).ToArray();
            CollectionAssert.IsEmpty(hits, "take the matching word out of ShaderDiet.Never");
        }
    }
}
