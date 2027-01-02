#if UNITY_EDITOR || DEVELOPMENT_BUILD || OW_TEST
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    public class PhoneCounterTests
    {
        [Test] public void FramesAndTheLongest()
        {
            var w = new FrameWindow(); Assert.AreEqual(0f, w.PerSecond); for (int i = 0; i < 300; i++) w.Add(1f / 30); Assert.AreEqual(30f, w.PerSecond, .5f); Assert.AreEqual(33.3f, w.Worst, .2f); w.Add(.4f); for (int i = 0; i < 100; i++) w.Add(1f / 30); Assert.AreEqual(400f, w.Worst, 1f, "still in the last five seconds"); for (int i = 0; i < 80; i++) w.Add(1f / 30); Assert.AreEqual(33.3f, w.Worst, .2f, "and then gone");
        }
        static bool Tap(params int[] down) { var t = new ThreeFingers(); bool any = false; foreach (int n in down) any |= t.Tick(n, .05f); return any; }
        [Test] public void ThreeFingersAtOnce() { Assert.IsTrue(Tap(0, 1, 3, 3, 0)); Assert.IsTrue(Tap(3, 2, 1, 0)); Assert.IsFalse(Tap(2, 2, 0)); Assert.IsFalse(Tap(4, 0)); Assert.IsFalse(Tap(2, 2, 2, 2, 2, 2, 2, 3, 0), "two thumbs that play and one finger more"); Assert.IsFalse(Tap(Enumerable.Repeat(3, 20).Append(0).ToArray()), "a hand that rests"); }
        [Test] public void ALineHasWhatItsHeadSays() { var r = new CounterReading { At = 12, Fps = 29.6f, Worst = 41, Level = "PhoneLow", Scale = .533f, Lines = 576, Draws = 412, Tris = 188000, Room = "arcade, back", Beat = null }; Assert.AreEqual(CounterReading.Head.Split(',').Length, r.Line().Split(',').Length); StringAssert.Contains("29.6", r.Line()); StringAssert.EndsWith(",arcade  back,-", r.Line()); StringAssert.Contains("188k", r.Page("a", "b")); }
        [Test] public void NothingPersonalAndNotInARelease()
        {
            string s = File.ReadAllText(Path.Combine(Application.dataPath, "OneWatching", "Core", "PhoneCounter.cs")); foreach (var w in new[] { "deviceUniqueIdentifier", "deviceName", "userName", "DateTime", "ANDROID_ID", "getAccounts" }) StringAssert.DoesNotContain(w, s); Assert.IsTrue(s.Split('\n').First(l => !l.StartsWith("//")).StartsWith("#if ")); Assert.IsTrue(s.TrimEnd().EndsWith("#endif")); foreach (var f in Directory.GetFiles(Path.Combine(Application.streamingAssetsPath, "lines"), "*.json")) StringAssert.DoesNotContain("test_counter", File.ReadAllText(f), f);
        }
    }
}
#endif
