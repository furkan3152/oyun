using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using OneWatching.World;
namespace OneWatching.Tests
{
    /// <summary>What the lighter lists for the distance may do to a surface, and what not.</summary>
    public class FewerTests
    {
        static (Vector3[] p, Vector3[] n, Vector2[] u, Color32[] c, int[] t) Sheet(int nx, int ny, float w, float h, System.Func<int, int, Color32> paint, System.Func<float, float, float> z)
        {
            var p = new List<Vector3>(); var n = new List<Vector3>(); var u = new List<Vector2>(); var c = new List<Color32>(); var t = new List<int>();
            for (int y = 0; y < ny; y++) for (int x = 0; x < nx; x++) { int a = p.Count; for (int k = 0; k < 4; k++) { float fx = (x + (k & 1)) / (float)nx, fy = (y + (k >> 1)) / (float)ny; p.Add(new Vector3(fx * w, fy * h, z(fx, fy))); n.Add(Vector3.back); u.Add(new Vector2(fx, fy)); c.Add(paint(x, y)); } t.AddRange(new[] { a, a + 2, a + 1, a + 1, a + 2, a + 3 }); }
            return (p.ToArray(), n.ToArray(), u.ToArray(), c.ToArray(), t.ToArray());
        }
        static readonly Color32 Green = new(11, 20, 17, 255), Red = new(33, 13, 11, 255);
        [Test] public void AFlatSheetNeedsTwoTriangles()
        {
            var (p, n, u, c, t) = Sheet(12, 8, 3, 2, (_, _) => Green, (_, _) => 0); var less = Fewer.Of(p, n, u, u, c, t, .02f, 0, 0, .1f, .004f); Assert.LessOrEqual(less.Length, 4 * 3); Assert.AreEqual(6, Coarse.Area(p, less), .01f);
        }
        [Test] public void DarkPaintsStayWhereTheyAre()
        {
            var (p, n, u, c, t) = Sheet(12, 10, 6, 1.3f, (_, y) => y == 9 ? Red : Green, (_, _) => 0); var less = Fewer.Of(p, n, u, u, c, t, .1f, .1f, .02f, .8f, .004f); float green = 0;
            for (int i = 0; i < less.Length; i += 3) { Assert.IsTrue(c[less[i]].r == c[less[i + 1]].r && c[less[i]].r == c[less[i + 2]].r, "a triangle of two paints"); if (c[less[i]].r == Green.r) green += Vector3.Cross(p[less[i + 1]] - p[less[i]], p[less[i + 2]] - p[less[i]]).magnitude / 2; }
            Assert.Greater(green, 6 * 1.17f * .85f); Assert.Less(less.Length, t.Length / 4);
        }
        [Test] public void NoFaceTurnsOver()
        {
            var (p, n, u, c, t) = Sheet(30, 30, 2, 2, (_, _) => Green, (x, y) => .05f * Mathf.Sin(x * 9) * Mathf.Cos(y * 7)); var less = Fewer.Of(p, n, u, u, c, t, .02f, 0, 0, .1f, .004f); Assert.Less(less.Length, t.Length / 2); for (int i = 0; i < less.Length; i += 3) Assert.Less(Vector3.Cross(p[less[i + 1]] - p[less[i]], p[less[i + 2]] - p[less[i]]).z, 0);
        }
        [Test] public void WhatIsSmallGoesOnlyWhereAsked()
        {
            var (p, n, u, c, t) = Sheet(1, 1, .1f, .1f, (_, _) => Green, (_, _) => 0); Assert.AreEqual(0, Fewer.Of(p, n, u, u, c, t, .05f, .2f, .02f, .2f, .004f).Length); Assert.AreEqual(6, Fewer.Of(p, n, u, u, c, t, .05f, 0, 0, .2f, .004f).Length);
        }
    }
}
