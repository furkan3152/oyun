using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using OneWatching.PlayerLogic;
namespace OneWatching
{
    /// <summary>A tick of chalk on his back, on whatever he wears there. He cannot see it and nobody tells him: only a second mirror does, and everybody who stands behind him.</summary>
    sealed class BackMark : IDisposable
    {
        GameObject go; Mesh mesh; Material mat; int drawn; bool failed;
        /// <param name="bag">with the bag on it is on the bag</param> <param name="upright">it is only put on while he stands: lying down there is no back to reach</param>
        public void Tick(bool on, bool bag, bool upright, Transform owner, Transform model, IReadOnlyList<SkinnedMeshRenderer> cloth, int layer)
        {
            if (!on) { if (go) go.SetActive(false); drawn = 0; return; } int want = bag ? 2 : 1; if (drawn != want && upright && !failed && model) { if (Draw(owner, model, cloth)) drawn = want; else if (!go) failed = true; } if (go) { go.SetActive(true); if (go.layer != layer) go.layer = layer; }
        }
        bool Draw(Transform owner, Transform model, IReadOnlyList<SkinnedMeshRenderer> cloth)
        {
            var chest = Rig.Find(model, "UpperChest") ?? Rig.Find(model, "Chest") ?? Rig.Find(model, "Spine"); if (!chest) return false; Vector3 fwd = Vector3.ProjectOnPlane(owner.forward, Vector3.up).normalized, right = Vector3.Cross(Vector3.up, fwd), middle = chest.position + right * .045f + Vector3.up * .02f; var from = middle - fwd * 1.2f;
            // Only what hangs behind him in a square as large as a hand: the rest of him is not asked nine times.
            var points = new List<Vector3>(); var tris = new List<int>(); var v = new List<Vector3>(); var t = new List<int>(); var bake = new Mesh { hideFlags = HideFlags.DontSave };
            foreach (var s in cloth)
            {
                if (!s || !s.gameObject.activeInHierarchy || s.sharedMesh == null || !s.sharedMesh.isReadable) continue; s.BakeMesh(bake, true); bake.GetVertices(v); var place = Matrix4x4.TRS(s.transform.position, s.transform.rotation, Vector3.one); int first = points.Count; for (int i = 0; i < v.Count; i++) points.Add(place.MultiplyPoint3x4(v[i]));
                bool Near(int i) { var d = points[first + i] - from; return Mathf.Abs(Vector3.Dot(d, right)) < .2f && Mathf.Abs(d.y) < .2f && Vector3.Dot(d, fwd) is > 0f and < 1.25f; } for (int sub = 0; sub < bake.subMeshCount; sub++) { bake.GetTriangles(t, sub); for (int i = 0; i + 2 < t.Count; i += 3) if (Near(t[i]) || Near(t[i + 1]) || Near(t[i + 2])) { tris.Add(first + t[i]); tris.Add(first + t[i + 1]); tris.Add(first + t[i + 2]); } }
            }
            UnityEngine.Object.Destroy(bake); var line = SurfaceRay.Tick; var at = new Vector3[line.Length]; var normals = new Vector3[line.Length]; float last = 0f; int met = 0;
            for (int i = 0; i < line.Length; i++) { float far = 1.4f; Vector3 n = -fwd, o = from + right * line[i].x + Vector3.up * line[i].y; if (SurfaceRay.Nearest(points, tris, o, fwd, ref far, ref n)) { met++; last = far; } else far = last > 0f ? last : 1.05f; at[i] = o + fwd * far + n * .0025f; normals[i] = n; }
            if (met < line.Length / 2) return false; if (!Ready()) return false;
            if (!go) { go = new GameObject("tick on his back"); mesh = new Mesh { name = "tick on his back", hideFlags = HideFlags.DontSave }; go.AddComponent<MeshFilter>().sharedMesh = mesh; var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off; }
            go.transform.SetParent(chest, false); var vs = new List<Vector3>(); var ns = new List<Vector3>(); var idx = new List<int>();
            for (int i = 0; i < line.Length; i++) { var along = (at[Mathf.Min(i + 1, at.Length - 1)] - at[Mathf.Max(i - 1, 0)]).normalized; var side = Vector3.Cross(normals[i], along).normalized * line[i].z; foreach (float k in new[] { -1f, 1f }) { vs.Add(go.transform.InverseTransformPoint(at[i] + side * k)); ns.Add(go.transform.InverseTransformDirection(normals[i])); } if (i == 0) continue; int a = i * 2 - 2; idx.AddRange(new[] { a, a + 2, a + 1, a + 1, a + 2, a + 3 }); }
            mesh.Clear(); mesh.SetVertices(vs); mesh.SetNormals(ns); mesh.SetUVs(0, new Vector2[vs.Count]); mesh.SetTriangles(idx, 0); mesh.RecalculateBounds(); return true;
        }
        bool Ready()
        {
            if (mat) return true; var sh = Shader.Find("Universal Render Pipeline/Lit"); if (!sh) { var rp = GraphicsSettings.currentRenderPipeline; sh = rp ? rp.defaultShader : null; } if (!sh) { failed = true; return false; } mat = new Material(sh) { name = "chalk on cloth", hideFlags = HideFlags.DontSave }; mat.SetColor("_BaseColor", new Color(.84f, .83f, .78f)); mat.SetFloat("_Smoothness", .04f); mat.SetFloat("_Cull", 0f); return true;
        }
        public void Dispose() { if (go) UnityEngine.Object.Destroy(go); if (mesh) UnityEngine.Object.Destroy(mesh); if (mat) UnityEngine.Object.Destroy(mat); }
    }
}
