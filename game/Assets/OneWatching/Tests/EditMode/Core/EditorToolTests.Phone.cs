using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using OneWatching.EditorTools;
using UnityEditor;
namespace OneWatching.Tests
{
    public class PhoneBuildTests
    {
        [Test] public void Paths() { Assert.AreEqual(Path.Combine("Builds", "Android", "1watching.apk"), PlayerBuild.PathFor(BuildTarget.Android, false, "Builds")); Assert.AreEqual(Path.Combine("o", "AndroidDev", "1watching.apk"), PlayerBuild.PathFor(BuildTarget.Android, true, "o")); Assert.AreEqual(Path.Combine("Builds", "Linux", "1watching.x86_64"), PlayerBuild.PathFor(BuildTarget.StandaloneLinux64, false, "Builds")); }
        [Test] public void ATestPackageHasAFolderOfItsOwn() { Assert.AreEqual(Path.Combine("o", "AndroidTest", "1watching.apk"), PlayerBuild.PathFor(BuildTarget.Android, false, "o", true)); }
        /// <summary>Every Android package goes through Build, and Build asks for the values of a phone before the player is made.</summary>
        [Test] public void EveryAndroidBuildGetsThePhoneValues()
        {
            string s = Regex.Replace(File.ReadAllText(Path.Combine(UnityEngine.Application.dataPath, "OneWatching", "Editor", "PlayerBuild.cs")), @"//[^\n]*", ""); int entry = 0; foreach (Match m in Regex.Matches(s, @"static void (Android\w*)\(\)\s*(=>|\{)\s*([^;]*);")) { entry++; StringAssert.StartsWith("Build(BuildTarget.Android,", m.Groups[3].Value, m.Groups[1].Value); } Assert.AreEqual(3, entry);
            int values = s.IndexOf("PhoneRules.PlayerValues()", System.StringComparison.Ordinal), make = s.IndexOf("BuildPipeline.BuildPlayer(", System.StringComparison.Ordinal); Assert.Greater(values, 0); Assert.Greater(make, values); StringAssert.Contains("VulkanFilter()", File.ReadAllText(Path.Combine(UnityEngine.Application.dataPath, "OneWatching", "Editor", "PhoneRules.cs")));
        }
        [Test] public void APartOfTheStory()
        {
            Assert.IsFalse(PhoneContent.LaterOnly("Assets/Audio/VO/c5_01_danny_01.ogg", 0)); Assert.IsTrue(PhoneContent.LaterOnly("Assets/Audio/VO/c2_01_danny_01.ogg", 1)); Assert.IsTrue(PhoneContent.LaterOnly("Assets/Audio/VO/co1_01_a.ogg", 1)); Assert.IsFalse(PhoneContent.LaterOnly("Assets/Audio/VO/c1_12_danny_01.ogg", 1)); Assert.IsFalse(PhoneContent.LaterOnly("Assets/Audio/VO/bark_battery_01.ogg", 1));
            Assert.IsTrue(PhoneContent.LaterOnly("Assets/Art/Chars/Humans/Officer/Officer.fbx", 1)); Assert.IsFalse(PhoneContent.LaterOnly("Assets/Art/Chars/Humans/Mom/Mom.fbx", 1)); Assert.IsFalse(PhoneContent.LaterOnly("Assets/Art/Lightmaps/roof_main.exr", 1));
            Assert.IsFalse(TestPart.Beyond("c1.12_eighty_four_percent", 1)); Assert.IsTrue(TestPart.Beyond("c2.01_first_person", 1)); Assert.IsTrue(TestPart.Beyond("co1.01_in_the_car", 1)); Assert.IsFalse(TestPart.Beyond("c5.07_the_door", 0));
        }
        const string Made = "<?xml version=\"1.0\" encoding=\"utf-8\"?><manifest xmlns:android=\"http://schemas.android.com/apk/res/android\"><uses-feature android:name=\"android.hardware.vulkan.version\" android:required=\"false\" /><application android:extractNativeLibs=\"true\"><activity android:name=\"com.unity3d.player.UnityPlayerGameActivity\" android:exported=\"true\"><intent-filter><category android:name=\"android.intent.category.LAUNCHER\" /><action android:name=\"android.intent.action.MAIN\" /></intent-filter><meta-data android:name=\"unityplayer.UnityActivity\" android:value=\"true\" /></activity></application></manifest>";
        [Test] public void ThePageInFrontOfTheGameStandsInTheManifest()
        {
            string one = GateText.Manifest(Made); Assert.AreEqual(one, GateText.Manifest(one), "again changes nothing"); Assert.AreEqual("com.unity3d.player.UnityPlayerGameActivity", GateText.Game(one)); Assert.AreEqual(1, Regex.Matches(one, "android.hardware.vulkan.version").Count); StringAssert.Contains("android:version=\"" + GateText.Vulkan + "\" android:required=\"true\"", one); Assert.AreEqual(1, Regex.Matches(one, "category.LAUNCHER").Count); Assert.Greater(one.IndexOf("category.LAUNCHER", System.StringComparison.Ordinal), one.IndexOf(GateText.Package + "." + GateText.Name, System.StringComparison.Ordinal), "and the way in is the page");
            Assert.Throws<UnityEditor.Build.BuildFailedException>(() => GateText.Manifest(Made.Replace("LAUNCHER", "INFO"))); StringAssert.Contains("package " + GateText.Package, GateText.Java);
        }
        [TestCase(TextureKind.Color, 4096, 2048)] [TestCase(TextureKind.Color, 2048, 1024)] [TestCase(TextureKind.Normal, 1024, 1024)] [TestCase(TextureKind.Lightmap, 2048, 1024)] [TestCase(TextureKind.Lightmap, 1024, 512)] [TestCase(TextureKind.Lightmap, 512, 256)] [TestCase(TextureKind.UI, 3360, 2048)] public void Sizes(TextureKind k, int side, int most) => Assert.AreEqual(most, PhoneRules.TextureSize(k, side));
        [Test] public void TheDarkKeepsItsRange() { Assert.AreEqual(TextureImporterFormat.RGB9E5, PhoneRules.Format(TextureKind.Lightmap, "Assets/Art/Lightmaps/arcade_main.exr")); Assert.AreEqual(TextureImporterFormat.ASTC_6x6, PhoneRules.Format(TextureKind.Color, "a.png")); }
        [Test] public void AReleaseNeedsAKeyFromOutside()
        {
            string here = Path.GetFullPath("."), away = Path.Combine(Path.GetPathRoot(here), "somewhere", "game.keystore"); bool Yes(string _) => true;
            Assert.IsNull(PhoneRules.Problem(away, here, "p", "a", Yes)); Assert.IsNotNull(PhoneRules.Problem(null, here, "p", "a", Yes)); Assert.IsNotNull(PhoneRules.Problem(away, here, "", "a", Yes)); Assert.IsNotNull(PhoneRules.Problem(away, here, "p", "a", _ => false)); StringAssert.Contains("inside", PhoneRules.Problem(Path.Combine(here, "k.keystore"), here, "p", "a", Yes));
        }
    }
}
