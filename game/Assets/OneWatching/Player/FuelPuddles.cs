using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using OneWatching.PlayerLogic;
namespace OneWatching
{
    /// <summary>Drops of diesel on the floor: flat, black, and as smooth as glass, so they are nearly invisible until a light runs over them.</summary>
    sealed class FuelPuddles : IDisposable
    {
        const int Sides = 9; readonly GameObject go; readonly Mesh mesh; Material mat; readonly List<Vector3> v = new(); readonly List<Vector3> n = new(); readonly List<int> t = new();
        public FuelPuddles(Transform parent) { go = new GameObject("FuelTrail") { layer = Phys.World }; go.transform.SetParent(parent, false); mesh = new Mesh { name = "fuel" }; go.AddComponent<MeshFilter>().sharedMesh = mesh; go.SetActive(false); FuelTrail.Changed += Redraw; }
        void Redraw()
        {
            var all = FuelTrail.Drops; if (go) go.SetActive(all.Count > 0); if (all.Count == 0 || !go || !Ready()) return; v.Clear(); n.Clear(); t.Clear();
            for (int k = 0; k < all.Count; k++) { float r = .05f + .07f * Ease.Hash(k * 3), turn = Ease.Hash(k * 7) * 6.28f, longer = 1f + .8f * Ease.Hash(k * 11); int c = v.Count; v.Add(all[k] + Vector3.up * .006f); n.Add(Vector3.up); for (int i = 0; i < Sides; i++) { float a = i * 6.2832f / Sides, w = r * (.8f + .4f * Ease.Hash(k * 31 + i)); float x = Mathf.Cos(a) * w * longer, z = Mathf.Sin(a) * w; v.Add(v[c] + new Vector3(x * Mathf.Cos(turn) - z * Mathf.Sin(turn), 0f, x * Mathf.Sin(turn) + z * Mathf.Cos(turn))); n.Add(Vector3.up); t.Add(c); t.Add(c + 1 + (i + 1) % Sides); t.Add(c + 1 + i); } }
            mesh.Clear(); mesh.SetVertices(v); mesh.SetNormals(n); mesh.SetTriangles(t, 0); mesh.RecalculateBounds();
        }
        bool Ready()
        {
            if (mat) return true; var sh = Shader.Find("Universal Render Pipeline/Lit"); if (!sh) { var rp = GraphicsSettings.currentRenderPipeline; sh = rp ? rp.defaultShader : null; } if (!sh) return false;
            mat = new Material(sh) { name = "fuel", hideFlags = HideFlags.DontSave }; mat.SetColor("_BaseColor", new Color(.012f, .011f, .008f)); mat.SetFloat("_Metallic", 0f); mat.SetFloat("_Smoothness", .96f); mat.SetFloat("_Cull", 0f); var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off; return true;
        }
        public void Dispose() { FuelTrail.Changed -= Redraw; if (mesh) UnityEngine.Object.Destroy(mesh); if (mat) UnityEngine.Object.Destroy(mat); }
    }
}
