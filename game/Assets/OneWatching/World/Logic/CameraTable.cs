using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.World
{
    /// <summary>The security cameras of the mall. Numbers are part of the story: 2 sees the breaker at Bellamy's, 4 sees under the security desk, 6 sees the security office from behind.</summary>
    public static class CameraTable
    {
        public struct Eye { public string Id; public Vector3 Pos, Look; public float Fov; /** the picture is grey, only its clock runs */ public bool Dead; /** somebody has turned it to the wall */ public bool Away; }
        /// <summary>The cameras the plan of the mall names, or the fourteen of the smaller one. What the story needs to see on a picture stays in the middle of it.</summary>
        public static List<Eye> Build(Layout l)
        {
            var known = Known(l); if (l.Cameras.Count == 0) return known; var list = new List<Eye>();
            foreach (var c in l.Cameras.Values)
            {
                string s = c.State ?? ""; var e = new Eye { Id = c.Id, Pos = c.Pos, Look = c.Look, Fov = 74, Dead = s.StartsWith("dead"), Away = s.StartsWith("turned") }; int i = known.FindIndex(x => x.Id == c.Id && (x.Pos - c.Pos).sqrMagnitude < .1f); if (i >= 0) { e.Fov = known[i].Fov; e.Look = known[i].Look; }
                if (e.Away) { var d = e.Look - e.Pos; d.y = 0; e.Look = e.Pos - d.normalized * .4f + Vector3.down * .1f; } list.Add(e);
            }
            return list;
        }
        static List<Eye> Known(Layout l)
        {
            var list = new List<Eye>(); void Add(string id, float x, float y, float z, Vector3 look, float fov = 74) => list.Add(new Eye { Id = id, Pos = new Vector3(x, y, z), Look = look, Fov = fov });
            Vector3 At(string a, float up, float ahead = 0) { if (!l.Has(a)) return Vector3.zero; var p = l.Get(a); return p.Pos + Vector3.up * up + p.Forward * ahead; }
            Add("cam_1", 6.3f, 3.5f, -23.2f, new Vector3(-2, 1, -14)); Add("cam_2", -24.7f, 3.4f, 18.8f, At("panel_bellamys", 1.2f), 62); Add("cam_3", -12.4f, 3.9f, -10.9f, new Vector3(0, .6f, 1));
            Add("cam_4", -2.6f, 7.6f, -12.6f, At("security_desk", .5f, .3f), 56); Add("cam_5", 12, 3.6f, 13, At("volt_tvwall", 1.1f)); Add("cam_6", 6.5f, 7.6f, -12.7f, At("security_monitors", 1.2f)); Add("cam_7", 9.6f, 3.6f, 13, At("toys_center", .8f));
            Add("cam_8", 12.6f, 8.8f, 11, new Vector3(-7, 5.8f, 8.4f)); Add("cam_9", 12, 8.6f, 13, At("arcade_center", 1, 2)); Add("cam_10", -4, 8.4f, -13, At("food_center", .9f)); Add("cam_11", 27.4f, 7.9f, -14.4f, At("exit_corridor_mid", 1)); Add("cam_12", -11.8f, -1.6f, 1.5f, new Vector3(-25, -4, -.3f));
            Add("cam_13", 11.7f, -1.4f, 3.2f, At("generator_main", 1)); Add("cam_14", 7.5f, -1.5f, 6.4f, new Vector3(9.4f, -4.2f, -4)); return list;
        }
        /// <summary>Nothing opaque between the lens and what it watches, up to the last step.</summary>
        public static bool Clear(List<Solid> solids, Vector3 a, Vector3 b, float keep = .6f)
        {
            var d = b - a; float len = d.magnitude - keep; d = d.normalized; for (float t = .12f; t < len; t += .05f) { var p = a + d * t; foreach (var s in solids) { if (!s.Opaque) continue; var q = Quaternion.Inverse(s.Rot) * (p - s.Center); if (Mathf.Abs(q.x) < s.Size.x / 2 && Mathf.Abs(q.y) < s.Size.y / 2 && Mathf.Abs(q.z) < s.Size.z / 2) return false; } } return true;
        }
    }
    /// <summary>Things strewn on a floor: never touching, never in a doorway, the same every run.</summary>
    public static class Scatter
    {
        public static List<Vector3> Floor(Rect area, float y, int count, float apart, System.Func<Vector3, bool> free, int seed)
        {
            var rng = new System.Random(seed); var list = new List<Vector3>(); for (int tries = 0; tries < count * 60 && list.Count < count; tries++)
            {
                var p = new Vector3(area.xMin + (float)rng.NextDouble() * area.width, y, area.yMin + (float)rng.NextDouble() * area.height); bool ok = true; foreach (var q in list) if ((q - p).sqrMagnitude < apart * apart) { ok = false; break; } if (ok && (free == null || free(p))) list.Add(p);
            }
            return list;
        }
    }
}
