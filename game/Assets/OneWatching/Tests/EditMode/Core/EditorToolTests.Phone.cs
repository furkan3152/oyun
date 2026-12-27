using System.IO;
using NUnit.Framework;
using OneWatching.EditorTools;
using UnityEditor;
namespace OneWatching.Tests
{
    public class PhoneBuildTests
    {
        [Test] public void Paths() { Assert.AreEqual(Path.Combine("Builds", "Android", "1watching.apk"), PlayerBuild.PathFor(BuildTarget.Android, false, "Builds")); Assert.AreEqual(Path.Combine("o", "AndroidDev", "1watching.apk"), PlayerBuild.PathFor(BuildTarget.Android, true, "o")); Assert.AreEqual(Path.Combine("Builds", "Linux", "1watching.x86_64"), PlayerBuild.PathFor(BuildTarget.StandaloneLinux64, false, "Builds")); }
        [TestCase(TextureKind.Color, 4096, 2048)] [TestCase(TextureKind.Color, 2048, 1024)] [TestCase(TextureKind.Normal, 1024, 1024)] [TestCase(TextureKind.Lightmap, 2048, 1024)] [TestCase(TextureKind.Lightmap, 1024, 512)] [TestCase(TextureKind.Lightmap, 512, 256)] [TestCase(TextureKind.UI, 3360, 2048)] public void Sizes(TextureKind k, int side, int most) => Assert.AreEqual(most, PhoneRules.TextureSize(k, side));
        [Test] public void TheDarkKeepsItsRange() { Assert.AreEqual(TextureImporterFormat.RGB9E5, PhoneRules.Format(TextureKind.Lightmap, "Assets/Art/Lightmaps/arcade_main.exr")); Assert.AreEqual(TextureImporterFormat.ASTC_6x6, PhoneRules.Format(TextureKind.Color, "a.png")); }
        [Test] public void AReleaseNeedsAKeyFromOutside()
        {
            string here = Path.GetFullPath("."), away = Path.Combine(Path.GetPathRoot(here), "somewhere", "game.keystore"); bool Yes(string _) => true;
            Assert.IsNull(PhoneRules.Problem(away, here, "p", "a", Yes)); Assert.IsNotNull(PhoneRules.Problem(null, here, "p", "a", Yes)); Assert.IsNotNull(PhoneRules.Problem(away, here, "", "a", Yes)); Assert.IsNotNull(PhoneRules.Problem(away, here, "p", "a", _ => false)); StringAssert.Contains("inside", PhoneRules.Problem(Path.Combine(here, "k.keystore"), here, "p", "a", Yes));
        }
    }
}
