using System.Collections.Generic;
using System.Linq;
using System.Text;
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
            var planes = GeometryUtility.CalculateFrustumPlanes(cam); var rooms = new Dictionary<string, (int r, int d, long t)>(); var kinds = new Dictionary<string, (int r, int d, long t)>(); var mats = new Dictionary<string, (int r, int d, long t)>(); var casts = new Dictionary<string, (int r, int d, long t)>();
            string Where(Renderer r) => r.transform.root.name == "OneWatching" ? r.GetComponentInParent<Rigidbody>() ? "loose" : G.Layout.RoomAt(r.bounds.center) ?? "outside" : null; int all = 0, on = 0;
            void Add(Dictionary<string, (int r, int d, long t)> to, string k, (int d, long t) c) { to.TryGetValue(k, out var v); to[k] = (v.r + 1, v.d + c.d, v.t + c.t); }
            foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude))
            {
                all++; if (!r.enabled || r.forceRenderingOff) continue; on++; if (r.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.Off) Add(casts, "all", Of(r)); if (r.shadowCastingMode == UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly || (cam.cullingMask >> r.gameObject.layer & 1) == 0 || !r.isVisible || !GeometryUtility.TestPlanesAABB(planes, r.bounds)) continue; var c = Of(r); string where = Where(r); Add(rooms, where ?? "other", c); if (where == null) Add(kinds, r.transform.root.name + "/" + (r.transform.parent ? r.transform.parent.name : "") + "/" + r.name, c); foreach (var m in r.sharedMaterials) if (m) Add(mats, m.name, (1, 0));
            }
            // what stands in the merged meshes: the things themselves are switched off, but they still say how heavy they are
            var things = new Dictionary<string, (int r, int d, long t)>(); foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude)) if (r.enabled && r.forceRenderingOff && GeometryUtility.TestPlanesAABB(planes, r.bounds) && (r.bounds.center - cam.transform.position).sqrMagnitude < 1600) { var t = r.transform; while (t.parent && t.parent.name != "Building") t = t.parent; var c = Of(r); Add(things, System.Text.RegularExpressions.Regex.Replace(t.name, "[_0-9]+$", ""), c); }
            string Heavy() => string.Join(", ", things.OrderByDescending(q => q.Value.t).Take(45).Select(q => $"{q.Key} r{q.Value.r} t{q.Value.t / 1000f:0.0}k"));
            string Top(Dictionary<string, (int r, int d, long t)> d, int n) => string.Join(", ", d.OrderByDescending(q => q.Value.d).Take(n).Select(q => $"{q.Key} r{q.Value.r} d{q.Value.d} t{q.Value.t / 1000f:0.0}k")); var b = new StringBuilder();
            b.Append($"objects {all} on {on} in view {rooms.Values.Sum(q => q.r)} draws {rooms.Values.Sum(q => q.d)} triangles {rooms.Values.Sum(q => q.t) / 1000}k materials {mats.Count}, may cast {Top(casts, 1)}\n ROOMS {Top(rooms, 40)}\n OTHER {Top(kinds, 12)}\n MATERIALS {Top(mats, 16)}\n THINGS {Heavy()}"); return b.ToString();
        }
    }
}
