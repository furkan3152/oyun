using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    public class ScreenShapeTests
    {
        [TestCase(1920, 1080)] [TestCase(2560, 1440)] [TestCase(3840, 2160)] [TestCase(1280, 720)] [TestCase(1366, 768)] [TestCase(1920, 1200)] [TestCase(1280, 800)] [TestCase(1680, 1050)] [TestCase(3440, 1440)] [TestCase(2560, 1080)] [TestCase(5120, 1440)]
        public void WideScreensAreFilled(int w, int h) { Assert.AreEqual(0, ScreenShape.Bar(w, h)); Assert.AreEqual(new Rect(0, 0, 1, 1), ScreenShape.View(w, h)); Assert.AreEqual(0, ScreenShape.BarInReference(w, h)); Assert.AreEqual(1080f * w / h, ScreenShape.WidthInReference(w, h), .01f); }

        [TestCase(1024, 768)] [TestCase(1280, 1024)] [TestCase(1080, 1920)] [TestCase(900, 900)] [TestCase(1600, 1003)]
        public void NarrowWindowsGetBarsAboveAndBelow(int w, int h)
        {
            int bar = ScreenShape.Bar(w, h); var v = ScreenShape.View(w, h); Assert.Greater(bar, 0); Assert.AreEqual(1f, v.width); Assert.AreEqual(0f, v.x); Assert.AreEqual(.5f, v.center.y, 1e-4f, "the bars are equal");
            Assert.AreEqual(ScreenShape.Narrowest, w / (v.height * h), .01f, "the picture between them is 16:10"); Assert.AreEqual(1728f, ScreenShape.WidthInReference(w, h), 6f); Assert.AreEqual(h / (float)w, (1080f + 2f * ScreenShape.BarInReference(w, h)) / ScreenShape.WidthInReference(w, h), 1e-3f, "panel and window have the same shape");
        }
        [Test] public void NothingBreaksWithoutAWindow() { Assert.AreEqual(0, ScreenShape.Bar(0, 0)); Assert.AreEqual(1920f, ScreenShape.WidthInReference(0, 0)); Assert.AreEqual(new Rect(0, 0, 1, 1), ScreenShape.View(0, 0)); }

        [Test] public void ThePhoneIsWideAndStaysLow()
        {
            Assert.AreEqual(19.5f / 9f, PhoneFrame.GlassW / PhoneFrame.GlassH, .01f); float most = PhoneFrame.MaxShare * 1080f; Assert.LessOrEqual(PhoneFrame.Top(), most); Assert.LessOrEqual(PhoneFrame.Top(-PhoneFrame.Lift), most, "also when the spring overshoots"); Assert.Less(most, 540f, "the middle of the view stays free");
            Assert.Greater((PhoneFrame.CaseH - PhoneFrame.GlassH) / 2f, PhoneFrame.Under, "the glass is never cut off"); Assert.Less(PhoneFrame.Top(PhoneFrame.Away, 3f), 0f, "put away means gone"); Assert.Greater(PhoneFrame.Top(PhoneFrame.Peeking, 0f), 120f, "one line can be read"); Assert.Greater(PhoneFrame.Top(PhoneFrame.Ringing, 0f), 300f, "who rings can be read");
        }
        [TestCase(1280, 720)] [TestCase(1920, 1200)] [TestCase(1024, 768)] [TestCase(3440, 1440)] [TestCase(5120, 1440)]
        public void ThereIsRoomBesideThePhone(int w, int h) { float width = ScreenShape.WidthInReference(w, h); Assert.Greater(PhoneFrame.Left(width), 40f); Assert.Greater(width - PhoneFrame.Right(width), 560f, "speech stands to the right of it"); }

        [Test] public void TheStyleSheetHasTheSameNumbers()
        {
            string uss = File.ReadAllText("Assets/Art/UI/ow_ui.uss"); Same(".phone", PhoneFrame.CaseW, PhoneFrame.CaseH); Same(".phone-screen", PhoneFrame.LitW, PhoneFrame.LitH); Same(".ph-stage", PhoneFrame.LitW, PhoneFrame.LitH); StringAssert.Contains($"bottom: -{PhoneFrame.Under}px", Rule(".phone")); StringAssert.Contains($"left: {PhoneFrame.Left(1920f)}px", Rule(".phone"));
            string Rule(string name) { var m = Regex.Match(uss, @"(?m)^" + Regex.Escape(name) + @" \{([^}]*)\}"); Assert.IsTrue(m.Success, name); return m.Groups[1].Value; }
            void Same(string name, float w, float h) { StringAssert.Contains($" width: {w}px; height: {h}px;", Rule(name)); }
        }

        [Test] public void TheHandFindsThePhone()
        {
            const float fov = 46.7f, aspect = 16f / 9f; float z = PhoneFrame.Depth(fov); Vector3 a = PhoneFrame.InCamera(fov, aspect, z, 0, 0), b = PhoneFrame.InCamera(fov, aspect, z, 1, 1); Assert.AreEqual(PhoneFrame.Metres, b.x - a.x, 1e-4f); Assert.AreEqual(z, a.z);
            var cam = new GameObject("cam").AddComponent<Camera>(); try { cam.fieldOfView = fov; cam.aspect = aspect; var v = cam.WorldToViewportPoint(cam.transform.TransformPoint(PhoneFrame.InCamera(fov, aspect, z, 0, 1))); Assert.AreEqual(PhoneFrame.Left(1920f) / 1920f, v.x, 1e-3f); Assert.AreEqual((PhoneFrame.CaseH - PhoneFrame.Under) / 1080f, v.y, 1e-3f); } finally { Object.DestroyImmediate(cam.gameObject); }
        }
    }
}
