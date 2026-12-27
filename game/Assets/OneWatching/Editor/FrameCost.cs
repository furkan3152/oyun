using System.Collections.Generic;
using System.Linq;
using System.Text;
using OneWatching.World;
using UnityEngine;
namespace OneWatching.EditorTools
{
    /// <summary>What a picture is made of: draws and triangles of everything the player's camera takes, by room and by kind, each counted once (the depth pass draws them a second time, every lamp with a shadow once more).</summary>
    public static class FrameCost
    {
        static Mesh MeshOf(Renderer r) => r is SkinnedMeshRenderer s ? s.sharedMesh : r.TryGetComponent<MeshFilter>(out var f) ? f.sharedMesh : null;
        static (int draws, long tris) Of(Renderer r)
        {
            var m = MeshOf(r); if (!m) return (0, 0); int n = r.sharedMaterials.Length, a = r is MeshRenderer q && r.isPartOfStaticBatch ? q.subMeshStartIndex : 0, d = 0; long t = 0; for (int i = 0; i < n && a + i < m.subMeshCount; i++) { d++; t += m.GetIndexCount(a + i) / 3; } return (d, t);
        }
        public static string Report(Camera cam)
        {
            var planes = GeometryUtility.CalculateFrustumPlanes(cam); var mall = (G.World as WorldService)?.Mall; var rooms = new Dictionary<string, (int r, int d, long t)>(); var kinds = new Dictionary<string, (int r, int d, long t)>(); var mats = new Dictionary<string, (int r, int d, long t)>(); var casts = new Dictionary<string, (int r, int d, long t)>();
            var zone = new Dictionary<Renderer, string>(); if (mall != null) for (int i = 0; i < mall.Renderers.Length; i++) foreach (var r in mall.Renderers[i]) if (r) zone[r] = i < mall.Rooms.Count ? mall.Rooms[i].Id : i == mall.BedZone ? "bedroom" : "outside"; int all = 0, on = 0;
            void Add(Dictionary<string, (int r, int d, long t)> to, string k, (int d, long t) c) { to.TryGetValue(k, out var v); to[k] = (v.r + 1, v.d + c.d, v.t + c.t); }
            foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude))
            {
                all++; if (!r.enabled || r.forceRenderingOff) continue; on++; if (r.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.Off) Add(casts, "all", Of(r)); if (r.shadowCastingMode == UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly || (cam.cullingMask >> r.gameObject.layer & 1) == 0 || !r.isVisible || !GeometryUtility.TestPlanesAABB(planes, r.bounds)) continue; var c = Of(r); string where = zone.TryGetValue(r, out var z) ? z : null; var t = r.transform; while (where == null && t) { where = t.TryGetComponent<WorldDoor>(out _) ? "doors" : t.TryGetComponent<LooseProp>(out _) ? "loose" : null; t = t.parent; }
                Add(rooms, where ?? "other", c); if (where == null) Add(kinds, r.transform.root.name + "/" + (r.transform.parent ? r.transform.parent.name : "") + "/" + r.name, c); foreach (var m in r.sharedMaterials) if (m) Add(mats, m.name, (1, 0));
            }
            string Top(Dictionary<string, (int r, int d, long t)> d, int n) => string.Join(", ", d.OrderByDescending(q => q.Value.d).Take(n).Select(q => $"{q.Key} r{q.Value.r} d{q.Value.d} t{q.Value.t / 1000f:0.0}k")); var b = new StringBuilder();
            b.Append($"objects {all} on {on} in view {rooms.Values.Sum(q => q.r)} draws {rooms.Values.Sum(q => q.d)} triangles {rooms.Values.Sum(q => q.t) / 1000}k materials {mats.Count}, may cast {Top(casts, 1)}\n ROOMS {Top(rooms, 40)}\n OTHER {Top(kinds, 12)}\n MATERIALS {Top(mats, 16)}"); return b.ToString();
        }
    }
}
