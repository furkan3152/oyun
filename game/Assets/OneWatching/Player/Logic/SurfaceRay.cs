using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.PlayerLogic
{
    /// <summary>Where a ray meets a cloth that has no collider: the triangles as they hang at this moment.</summary>
    public static class SurfaceRay
    {
        /// <summary>The first triangle in the way. at: the point, normal: towards where the ray comes from.</summary>
        public static bool Nearest(IReadOnlyList<Vector3> v, IReadOnlyList<int> tris, Vector3 from, Vector3 dir, ref float best, ref Vector3 normal)
        {
            dir = dir.normalized; bool hit = false;
            for (int i = 0; i + 2 < tris.Count; i += 3)
            {
                Vector3 a = v[tris[i]], e1 = v[tris[i + 1]] - a, e2 = v[tris[i + 2]] - a, p = Vector3.Cross(dir, e2); float det = Vector3.Dot(e1, p); if (det > -1e-12f && det < 1e-12f) continue; float inv = 1f / det; var s = from - a; float u = Vector3.Dot(s, p) * inv; if (u < 0f || u > 1f) continue;
                var q = Vector3.Cross(s, e1); float w = Vector3.Dot(dir, q) * inv; if (w < 0f || u + w > 1f) continue; float t = Vector3.Dot(e2, q) * inv; if (t <= 0f || t >= best) continue; best = t; var n = Vector3.Cross(e1, e2).normalized; normal = Vector3.Dot(n, dir) > 0f ? -n : n; hit = true;
            }
            return hit;
        }
        /// <summary>A tick as a hand draws it: down to the right, then up, thinner where it lifts. x to the right and y up, in metres, w half the width of the stroke there.</summary>
        public static readonly Vector3[] Tick = { new(-.1013f, .0297f, .0088f), new(-.0756f, .0014f, .0121f), new(-.05f, -.0351f, .0142f), new(-.0243f, -.0702f, .0142f), new(.0081f, -.0243f, .0142f), new(.0432f, .0324f, .0128f), new(.0837f, .0918f, .0108f), new(.1418f, .1593f, .0054f) };
    }
}
