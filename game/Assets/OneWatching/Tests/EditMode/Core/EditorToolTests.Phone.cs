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
            Assert.IsTrue(PhoneContent.LaterOnly("Assets/Art/Chars/Humans/Officer/Officer.fbx", 1)); Assert.IsFalse(PhoneContent.LaterOnly("Assets/Art/Chars/Humans/Mom/Mom.fbx", 1)); Assert.IsFalse(PhoneContent.LaterOnly("Assets/Art/Lightmaps/roof_main.exr", 1)); Assert.IsTrue(PhoneContent.LaterOnly("Assets/Art/UI/menu_sit_3.jpg", 1)); Assert.IsFalse(PhoneContent.LaterOnly("Assets/Art/UI/menu_sit_3.jpg", 0)); Assert.IsFalse(PhoneContent.LaterOnly("Assets/Art/Chars/Humans/Danny_FP/Danny_FP.fbx", 1));
            Assert.IsFalse(TestPart.Beyond("c1.12_eighty_four_percent", 1)); Assert.IsTrue(TestPart.Beyond("c2.01_first_person", 1)); Assert.IsTrue(TestPart.Beyond("co1.01_in_the_car", 1)); Assert.IsFalse(TestPart.Beyond("c5.07_the_door", 0));
        }
        const string Made = "<?xml version=\"1.0\" encoding=\"utf-8\"?><manifest xmlns:android=\"http://schemas.android.com/apk/res/android\"><uses-feature android:name=\"android.hardware.vulkan.version\" android:required=\"false\" /><application android:extractNativeLibs=\"true\"><activity android:name=\"com.unity3d.player.UnityPlayerGameActivity\" android:exported=\"true\"><intent-filter><category android:name=\"android.intent.category.LAUNCHER\" /><action android:name=\"android.intent.action.MAIN\" /></intent-filter><meta-data android:name=\"unityplayer.UnityActivity\" android:value=\"true\" /></activity></application></manifest>";
        [Test] public void ThePageInFrontOfTheGameStandsInTheManifest()
        {
            string one = GateText.Manifest(Made); Assert.AreEqual(one, GateText.Manifest(one), "again changes nothing"); Assert.AreEqual("com.unity3d.player.UnityPlayerGameActivity", GateText.Game(one)); Assert.AreEqual(1, Regex.Matches(one, "android.hardware.vulkan.version").Count); StringAssert.Contains("android:version=\"" + GateText.Vulkan + "\" android:required=\"true\"", one); Assert.AreEqual(1, Regex.Matches(one, "category.LAUNCHER").Count); Assert.Greater(one.IndexOf("category.LAUNCHER", System.StringComparison.Ordinal), one.IndexOf(GateText.Package + "." + GateText.Name, System.StringComparison.Ordinal), "and the way in is the page");
            Assert.Throws<UnityEditor.Build.BuildFailedException>(() => GateText.Manifest(Made.Replace("LAUNCHER", "INFO"))); StringAssert.Contains("package " + GateText.Package, GateText.Java);
        }
        [TestCase(TextureKind.Color, 4096, 2048)] [TestCase(TextureKind.Color, 2048, 1024)] [TestCase(TextureKind.Normal, 1024, 1024)] [TestCase(TextureKind.Lightmap, 2048, 1024)] [TestCase(TextureKind.Lightmap, 1024, 512)] [TestCase(TextureKind.Lightmap, 512, 256)] [TestCase(TextureKind.UI, 3360, 2048)] public void Sizes(TextureKind k, int side, int most) => Assert.AreEqual(most, PhoneRules.TextureSize(k, side));
        [TestCase("Assets/Art/Textures/plaster_a.jpg", 8)] [TestCase("Assets/Art/Textures/carpet_n.jpg", 8)] [TestCase("Assets/Art/Props/Textures/T_poster_missing_sam.jpg", 6)] [TestCase("Assets/Art/Props/Textures/T_w2_papers_A.jpg", 6)] [TestCase("Assets/Art/UI/ui_phone_body.png", 5)] [TestCase("Assets/Art/UI/menu_lamp_1.jpg", 6)]
        [TestCase("Assets/Art/Chars/Humans/Mom/T_Mom_Head_BC.png", 6)] [TestCase("Assets/Art/Chars/Humans/Mom/T_Mom_Head_N.png", 5)] [TestCase("Assets/Art/Chars/Humans/Mom/T_Mom_Body_BC.png", 8)] [TestCase("Assets/Art/Chars/Humans/Danny_FP/T_Danny_FP_Hands_BC.png", 6)] [TestCase("Assets/Art/Chars/Humans/Crowd_A/T_Crowd_A_Head_BC.png", 6)] [TestCase("Assets/Art/Chars/Monsters/Mannequins/mannequin_number_4_albedo.png", 6)] [TestCase("Assets/Art/Chars/Monsters/Mannequins/cloth_nell_albedo.png", 8)] [TestCase("Assets/Art/Chars/Monsters/Mannequins/contestant_1_head_albedo.png", 6)] [TestCase("Assets/Art/Chars/Monsters/Peeky/peeky_fur_mask.png", 6)]
        public void SharpWhatIsReadOrLooksBack(string path, int block) => Assert.AreEqual($"ASTC_{block}x{block}", PhoneRules.Format(ArtNames.Texture(path), path).ToString());
        [Test] public void AComputerKeepsItsPictures() => Assert.IsFalse(PhoneRules.Square(BuildTarget.StandaloneWindows64, null, TextureKind.Color));
        [Test] public void NoFullModelBesideItsNearOne()
        {
            var small = new[] { "echo_doll" }; const string P = "Assets/Art/Props/Models/"; Assert.AreEqual(P + "ballpit_near.fbx", PhoneContent.Lighter(P + "ballpit.fbx", false, small)); Assert.IsNull(PhoneContent.Lighter(P + "ballpit_near.fbx", false, small)); Assert.IsNull(PhoneContent.Lighter(P + "echo_doll.fbx", false, small)); Assert.IsNull(PhoneContent.Lighter(P + "phone.fbx", false, small));
            Assert.IsNull(PhoneContent.Lighter("Assets/Art/Env/concourse_g.fbx", false, small)); Assert.AreEqual("Assets/Art/Env/concourse_g_low.fbx", PhoneContent.Lighter("Assets/Art/Env/concourse_g.fbx", true, small));
        }
        /// <summary>What stays out as unasked for is named by no code and no style sheet.</summary>
        [Test] public void NobodyAsksForTheOldMenuColumns()
        {
            Assert.IsTrue(PhoneContent.Unasked("Assets/Art/UI/menu_col_1_full_on.png")); Assert.IsFalse(PhoneContent.Unasked("Assets/Art/UI/menu_lamp_1.jpg")); string root = Path.Combine(UnityEngine.Application.dataPath, "OneWatching");
            foreach (var f in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories)) if (!f.Contains("Tests") && !f.EndsWith("PhoneContent.cs")) StringAssert.DoesNotContain("menu_col", File.ReadAllText(f), f); StringAssert.DoesNotContain("menu_col", File.ReadAllText(Path.Combine(UnityEngine.Application.dataPath, "Art", "UI", "ow_ui.uss")));
        }
        [Test] public void TheKeyLeavesTheEnvironment() { System.Environment.SetEnvironmentVariable(PhoneRules.KeyPass, "x"); PhoneRules.Forget(); Assert.IsNull(System.Environment.GetEnvironmentVariable(PhoneRules.KeyPass)); }
        [Test] public void TheDarkKeepsItsRange() { Assert.AreEqual(TextureImporterFormat.ASTC_HDR_4x4, PhoneRules.Format(TextureKind.Lightmap, "Assets/Art/Lightmaps/arcade_main.exr")); Assert.AreEqual(TextureImporterFormat.ASTC_6x6, PhoneRules.Format(TextureKind.Color, "a.png")); }
        [Test] public void AReleaseNeedsAKeyFromOutside()
        {
            string here = Path.GetFullPath("."), away = Path.Combine(Path.GetPathRoot(here), "somewhere", "game.keystore"); bool Yes(string _) => true;
            Assert.IsNull(PhoneRules.Problem(away, here, "p", "a", Yes)); Assert.IsNotNull(PhoneRules.Problem(null, here, "p", "a", Yes)); Assert.IsNotNull(PhoneRules.Problem(away, here, "", "a", Yes)); Assert.IsNotNull(PhoneRules.Problem(away, here, "p", "a", _ => false)); StringAssert.Contains("inside", PhoneRules.Problem(Path.Combine(here, "k.keystore"), here, "p", "a", Yes));
        }
    }
}
