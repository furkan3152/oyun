using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using OneWatching.World;
using UnityEngine;
namespace OneWatching.Tests
{
    public class SightMapTests
    {
        const string Small = @"{ 'view': 6, 'cell': 9, 'keys': ['#cup', '#moved', 'hall/wall/0', 'hall/wall/1'], 'at': { 'cup': [10, 0, 20], 'moved': [0, 0, 0] }, 'seen': { 'hall/0': 'BQ==', 'hall/1': 'Ag==' } }";
        static Layout.Room Hall => new() { Id = "hall", XZ = new Rect(0, 0, 12, 6), Y = 0, H = 4 };
        [Test] public void ItKnowsWhatEachPartOfARoomSees()
        {
            var m = SightMap.Parse(Small.Replace('\'', '"')); var hall = Hall; Assert.AreEqual(9f, m.Cell); Assert.AreEqual(6f, m.View); Assert.AreEqual(4, m.Keys); Assert.AreEqual(2, m.Views); int left = m.Part(hall, new Vector3(1, 1.6f, 3)), right = m.Part(hall, new Vector3(11, 1.6f, 3)); Assert.AreEqual(0, left); Assert.AreEqual(1, right);
            int cup = m.Thing("cup", new Vector3(1, 0, 2)), near = m.Shell("hall", "wall", 0), far = m.Shell("hall", "wall", 1); var a = m.From(hall, left); var b = m.From(hall, right);
            Assert.IsTrue(SightMap.Has(a, cup) && SightMap.Has(a, near)); Assert.IsFalse(SightMap.Has(a, far)); Assert.IsFalse(SightMap.Has(b, cup)); Assert.IsTrue(SightMap.Has(b, 1));
        }
        [Test] public void WhatItDoesNotKnowIsSeen()
        {
            var m = SightMap.Parse(Small.Replace('\'', '"')); var hall = Hall; Assert.AreEqual(-1, m.Thing("new", Vector3.zero)); Assert.AreEqual(-1, m.Thing("moved", new Vector3(1, 0, 0)), "it stands somewhere else now"); Assert.AreEqual(-1, m.Shell("hall", "tiles", 0)); Assert.AreEqual(-1, m.Part(null, Vector3.zero));
            Assert.IsTrue(SightMap.Has(m.From(hall, 1), -1)); Assert.IsNull(m.From(null, 0)); Assert.IsNull(m.From(new Layout.Room { Id = "other", XZ = hall.XZ }, 0)); Assert.IsTrue(SightMap.Has(null, 3)); Assert.IsTrue(SightMap.Has(m.From(hall, 0), 500)); Assert.IsNull(SightMap.Parse(null)); Assert.IsNull(SightMap.Parse("{}"));
        }
        [Test] public void OfALampItKnowsWhatItLightsFirst()
        {
            var m = SightMap.Parse(Small.Replace("'seen'", "'shade': [3.5, 5], 'lamps': { 'bulb': { 'at': [10, 30, 20], 'things': 'AQ==', 'cells': [ { 'hall': [1, 4] }, { 'hall': [0] } ] } }, 'seen'").Replace('\'', '"')); var at = new Vector3(1, 3, 2); var b = m.Of("bulb", at); Assert.IsNotNull(b); Assert.IsNull(m.Of("bulb", at + Vector3.up), "somebody swings it"); Assert.IsNull(m.Of("torch", at)); int full = m.Size(3.5f), lean = m.Size(5); Assert.AreEqual(-1, m.Size(9)); int[] none = { };
            Assert.IsTrue(b.Meets(new[] { 1, 0 }, "hall", -1, full), "the cup stands in its light"); Assert.IsFalse(b.Meets(new[] { 1 }, "hall", -1, full)); Assert.IsTrue(b.Meets(none, "hall", 4, full)); Assert.IsFalse(b.Meets(none, "hall", 0, full)); Assert.IsTrue(b.Meets(none, "hall", 0, lean)); Assert.IsFalse(b.Meets(none, "other", 4, full)); Assert.IsTrue(b.Meets(null, "hall", -1, full), "nobody knows this one"); Assert.IsTrue(b.Meets(none, "hall", 0, -1), "made for other parts");
            Assert.IsNull(SightMap.Parse(Small.Replace('\'', '"')).Of("bulb", at));
        }
        // A map that is out of date hides nothing wrongly, it only stops helping. This says when tools/dev/sight.py has to run again.
        [Test] public void TheMapOfTheMallIsUpToDate()
        {
            string path = "Assets/StreamingAssets/sight.json"; if (!File.Exists(path)) Assert.Ignore("not made yet: tools/dev/sight.py"); var m = SightMap.Parse(File.ReadAllText(path)); Assert.IsNotNull(m); var l = Layout.Load(); int bad = 0, n = 0;
            foreach (var p in l.Props) { if (p.Id == null || l.RoomAt(p.Pos + Vector3.up * .2f) == "bedroom") continue; n++; if (m.Thing(p.Id, p.Pos) < 0) bad++; } Assert.Less(bad, n / 10, $"{bad} of {n} things are new or stand somewhere else");
            foreach (var (id, r) in l.Rooms) if (id != "bedroom") { SightMap.Grid(r.XZ, m.View, out int nx, out int nz); for (int i = 0; i < nx * nz; i++) Assert.IsNotNull(m.From(r, i), id + "/" + i); }
        }
        [Test] public void WhatThrowsAShadowInFrontOfHimIsNeverLeftOut()
        {
            var r = new System.Random(4); float F(float a) => (float)(r.NextDouble() * 2 - 1) * a; Vector3 V(float a) => new(F(a), F(a), F(a)); int kept = 0; for (int i = 0; i < 20000; i++)
            {
                Vector3 lamp = V(10), eye = V(10), size = V(1) + Vector3.one * 1.1f; var on = eye + V(1).normalized * (float)r.NextDouble() * 6; var between = Vector3.Lerp(lamp, on, (float)r.NextDouble()); var box = new Bounds(between + Vector3.Scale(V(.5f), size), size); var off = between - box.center; if (Mathf.Abs(off.x) > size.x / 2 || Mathf.Abs(off.y) > size.y / 2 || Mathf.Abs(off.z) > size.z / 2) continue; kept++; Assert.IsTrue(SightMap.Falls(box, lamp, eye, 6), $"{lamp} {eye} {box}");
            }
            Assert.Greater(kept, 10000); Assert.IsFalse(SightMap.Falls(new Bounds(new Vector3(0, 0, -5), Vector3.one), Vector3.zero, new Vector3(0, 0, 20), 6), "behind the lamp"); Assert.IsFalse(SightMap.Falls(new Bounds(new Vector3(9, 0, 10), Vector3.one), Vector3.zero, new Vector3(0, 0, 20), 6), "beside its light");
        }
        // Both of them need the whole picture drawn once before the picture. A weak phone has neither, so it is drawn once.
        [Test] public void AWeakPhoneDrawsTheBuildingOnce() { foreach (var t in new[] { Tier.PhoneLow, Tier.PhoneHigh }) { Assert.AreEqual(0f, Tiers.Of(t).Value(Cfg.Ao)); Assert.AreEqual(0f, Tiers.Of(t).Value(Cfg.Reflections)); } }
        [Test] public void NobodyWithAFaceLosesAnythingFarAway() { foreach (var t in new[] { "peeky", "doll_porcelain", "mannequin_f" }) Assert.IsTrue(LightModels.Face(t), t); foreach (var t in new[] { "shelf", "chair_cafe", null }) Assert.IsFalse(LightModels.Face(t), t); }
    }
}
