using System.Linq;
using NUnit.Framework;
using OneWatching.World;
using UnityEngine;
namespace OneWatching.Tests
{
    public class SignTests
    {
        static readonly string[] Arrows = { "ahead", "left", "right", "back" };
        [Test] public void EverySignSaysExitOnBothSidesAndStaysOnItsPlate()
        {
            foreach (var a in Arrows) foreach (bool back in new[] { false, true })
            {
                var l = Shell.SignStrokes(a, back); Assert.GreaterOrEqual(l.Count, 12, a); foreach (var (f, t, w) in l) foreach (var p in new[] { f, t }) { Assert.Less(Mathf.Abs(p.x) + w / 2, .52f / .22f / 2, $"{a} {back}"); Assert.Less(Mathf.Abs(p.y) + w / 2, .45f, $"{a} {back}"); }
                Assert.Less(l.Sum(s => (s.to - s.from).magnitude * s.wide), .3f * .52f / .22f, "the letters glow, not the plate");
            }
        }
        [Test] public void TheBackPointsTheSameWayInTheHall()
        {
            float Side(string a, bool back) => Shell.SignStrokes(a, back).Skip(9).Average(s => (s.from.x + s.to.x) / 2); Assert.Less(Side("left", false), -.6f); Assert.Greater(Side("left", true), .6f); Assert.Greater(Side("right", false), .6f); Assert.Less(Side("right", true), -.6f);
            Assert.AreEqual(Shell.SignStrokes("back", false), Shell.SignStrokes("ahead", true)); Assert.AreNotEqual(Shell.SignStrokes("ahead", false), Shell.SignStrokes("ahead", true));
        }
        [Test] public void NoWholePlateGlows()
        {
            var b = new Shell.Builder(); Shell.Sign(b, new Layout.SignDef { Id = "s", Kind = "hanging", Arrow = "ahead", Pos = new Vector3(1, 2, 3), Yaw = 0 }); var glow = b.Parts.First(p => p.mat == Shell.SignGlow).points; var plate = b.Parts.First(p => p.mat == Shell.SignPlate).points; Assert.AreEqual(24, plate.Count);
            Assert.IsTrue(glow.All(p => Mathf.Abs(Mathf.Abs(p.z - 3) - .029f) < 1e-3f), "in front of both faces"); Assert.Greater(glow.Count(p => p.z > 3), 40); Assert.Greater(glow.Count(p => p.z < 3), 40);
        }
    }
}
