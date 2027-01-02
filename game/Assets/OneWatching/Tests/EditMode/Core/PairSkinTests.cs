using System;
using System.IO;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>What the two wear and see on each other (16, 1.2.5 and 1.6).</summary>
    public sealed class PairSkinTests
    {
        static readonly Marks[] All = { Marks.None, Marks.Band, Marks.Gloves, Marks.Band | Marks.Gloves, Marks.Band | Marks.Gloves | Marks.Stitch }; static readonly string[] Nights = { null, "co1.01_ready", "co1.06_plaster", "co1.08_x", "co2.04_the_drum", "co3.06_forty_two", "end.co2_two" };
        [Test] public void GlovesHideThePlasterAndTheRedComesThrough()
        {
            Assert.AreEqual("", PairSkin.Hands(Marks.Band, false, "co2.04_the_drum")); Assert.AreEqual("gloves", PairSkin.Hands(Marks.Gloves, false, "co2.04_the_drum")); Assert.AreEqual("gloves_spot", PairSkin.Hands(Marks.Gloves, true, "co2.04_the_drum"));
            Assert.AreEqual("cut", PairSkin.Hands(0, true, "co1.06_x")); Assert.AreEqual("plaster", PairSkin.Hands(0, true, "co2.01_x")); Assert.AreEqual("plaster_dirty", PairSkin.Hands(0, true, "co3.01_x"));
            var all = Marks.Band | Marks.Gloves | Marks.Stitch; Assert.AreEqual("plaster_dirty", PairSkin.Hands(all, true, "end.co2_two", true), "pulled off in the car: a hand and a plaster"); Assert.AreEqual("plaster_dirty", PairSkin.Body(all, true, "end.co2_two", true));
        }
        [Test] public void OnlyTheBodyShowsTheStitch() { var all = Marks.Band | Marks.Gloves | Marks.Stitch; foreach (bool cut in new[] { false, true }) { StringAssert.DoesNotContain("stitch", PairSkin.Hands(all, cut, "co3.01_x")); StringAssert.EndsWith("_stitch", PairSkin.Body(all, cut, "co3.01_x")); } }
        [Test] public void TheBandChangesTheWristOnceSomebodyHasStraightenedIt()
        {
            Assert.IsTrue(PairSkin.OnTheRight(0, 0, 0)); Assert.IsFalse(PairSkin.OnTheRight(1, 0, 0), "nobody has asked: he right, she left");
            foreach (int who in new[] { 0, 1 }) foreach (int wrist in new[] { 0, 1, 2 }) Assert.AreNotEqual(PairSkin.OnTheRight(who, wrist, 0), PairSkin.OnTheRight(who, wrist, Marks.Band)); Assert.IsFalse(PairSkin.Banded("co1.01_ready", 0)); Assert.IsTrue(PairSkin.Banded("co1.01_ready", 2)); Assert.IsTrue(PairSkin.Banded("co2.01_x", 0));
        }
        [Test] public void OnlyCleanSkinIsExchanged()
        {
            Assert.AreEqual("T_Zoe_FP_Hands_gloves_BC", PairSkin.Picture("T_Zoe_FP_Hands_BC", "gloves")); Assert.AreEqual("T_Danny_Head_plaster_BC", PairSkin.Picture("T_Danny_Head_BC", "plaster"));
            foreach (var n in new[] { null, "", "T_Danny_FP_Sleeves_BC", "T_Mom_Head_BC", "T_Zoe_FP_Hands_gloves_BC", "x" }) Assert.IsNull(PairSkin.Picture(n, "gloves"), n); Assert.IsNull(PairSkin.Picture("T_Danny_Head_BC", ""));
        }
        /// <summary>Whatever the night can make of them has been painted, for both, with its import settings beside it.</summary>
        [Test] public void EveryStateHasItsPicture()
        {
            string dir = Path.Combine(Directory.GetCurrentDirectory(), "Assets/Art/Chars/Humans"); if (!Directory.Exists(dir)) dir = "/home/user/oyun/game/Assets/Art/Chars/Humans"; if (!Directory.Exists(dir)) Assert.Ignore("the pictures are not here"); int n = 0;
            foreach (var who in new[] { "Danny", "Zoe" }) foreach (var m in All) foreach (bool cut in new[] { false, true }) foreach (var beat in Nights)
            {
                string h = PairSkin.Picture($"T_{who}_FP_Hands_BC", PairSkin.Hands(m, cut, beat)), b = PairSkin.Picture($"T_{who}_Head_BC", PairSkin.Body(m, cut, beat));
                if (h != null) { n++; string f = Path.Combine(dir, who + "_FP", h + ".jpg"); Assert.IsTrue(File.Exists(f), f); Assert.IsTrue(File.Exists(f + ".meta"), f + ".meta"); } if (b != null) { n++; string f = Path.Combine(dir, who, b + ".jpg"); Assert.IsTrue(File.Exists(f), f); Assert.IsTrue(File.Exists(f + ".meta"), f + ".meta"); }
            }
            Assert.Greater(n, 50);
        }
        /// <summary>Both machines draw from the same bytes, so what one wears the other one sees.</summary>
        [Test] public void TheFriendSeesWhatHeWears()
        {
            foreach (var d in All) foreach (var z in All) foreach (int cuts in new[] { 0, 1, 2, 3 })
            {
                var a = new CoopState { RunId = 7 }; a.Beat = "co2.04_the_drum"; a.Marked[0] = d; a.Marked[1] = z; a.Cut[0] = (cuts & 1) != 0; a.Cut[1] = (cuts & 2) != 0; a.Set(PairSkin.WristD, 2); a.Set(PairSkin.WristZ, 1);
                var b = CoopState.FromBytes(a.ToBytes()); Assert.IsNotNull(b); for (int i = 0; i < 2; i++) { Assert.AreEqual(PairSkin.Body(a.Marked[i], a.Cut[i], a.Beat), PairSkin.Body(b.Marked[i], b.Cut[i], b.Beat)); string w = i == 0 ? PairSkin.WristD : PairSkin.WristZ; Assert.AreEqual(PairSkin.OnTheRight(i, a.Num(w), a.Marked[i]), PairSkin.OnTheRight(i, b.Num(w), b.Marked[i])); }
            }
        }
    }
}
