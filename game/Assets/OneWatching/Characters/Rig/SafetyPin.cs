using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Chars
{
    /// <summary>What holds his head together in the end. The model "safety_pin" when there is one, else a bent wire with a cap.</summary>
    static class SafetyPin
    {
        /// <summary>Turns a line of points into a wire. No engine calls beyond vectors.</summary>
        public static void Wire(IReadOnlyList<Vector3> line, float radius, int sides, List<Vector3> v, List<Vector3> n, List<int> t)
        {
            int first = v.Count; for (int i = 0; i < line.Count; i++)
            {
                var d = (line[Mathf.Min(i + 1, line.Count - 1)] - line[Mathf.Max(i - 1, 0)]).normalized; var x = Vector3.Cross(d, Mathf.Abs(d.z) < .9f ? Vector3.forward : Vector3.right).normalized; var y = Vector3.Cross(d, x);
                for (int k = 0; k < sides; k++) { float a = k * 2 * Mathf.PI / sides; var o = x * Mathf.Cos(a) + y * Mathf.Sin(a); v.Add(line[i] + o * radius); n.Add(o); }
            }
            for (int i = 0; i + 1 < line.Count; i++) for (int k = 0; k < sides; k++) { int a = first + i * sides + k, b = first + i * sides + (k + 1) % sides; t.Add(a); t.Add(a + sides); t.Add(b); t.Add(b); t.Add(a + sides); t.Add(b + sides); }
        }
        static Mesh mesh; static Mesh Shape()
        {
            if (mesh) return mesh; var v = new List<Vector3>(); var n = new List<Vector3>(); var t = new List<int>(); const float L = .034f, W = .008f;
            var line = new List<Vector3> { new(L, W, 0), new(-L * .8f, W, .002f) }; for (int i = 0; i <= 10; i++) { float a = Mathf.PI * (.5f + i / 10f * 1f); line.Add(new Vector3(-L + Mathf.Cos(a) * W, Mathf.Sin(a) * W, .002f)); } line.Add(new Vector3(L * .9f, -W * .7f, .003f)); Wire(line, .0013f, 8, v, n, t); Wire(new[] { new Vector3(L, W * 1.4f, 0), new Vector3(L * 1.12f, W * .6f, 0), new Vector3(L * 1.12f, -W * .8f, 0), new Vector3(L, -W * 1.4f, 0) }, .0034f, 10, v, n, t);
            mesh = new Mesh { name = "safety_pin", hideFlags = HideFlags.DontSave }; mesh.SetVertices(v); mesh.SetNormals(n); mesh.SetUVs(0, new List<Vector2>(new Vector2[v.Count])); mesh.SetTriangles(t, 0); mesh.RecalculateTangents(); mesh.RecalculateBounds(); return mesh;
        }
        public static GameObject Make(PeekyRig rig, int layer)
        {
            GameObject g; if (AssetCatalog.Has<GameObject>("safety_pin")) g = Object.Instantiate(AssetCatalog.Get<GameObject>("safety_pin")); else { g = new GameObject("Safety Pin"); g.AddComponent<MeshFilter>().sharedMesh = Shape(); var m = new Material(Dress.Find("Actor")) { name = "pin", hideFlags = HideFlags.DontSave }; m.SetColor("_BaseColor", new Color(.72f, .70f, .66f)); m.SetFloat("_Metallic", 1f); m.SetFloat("_Smoothness", .7f); g.AddComponent<MeshRenderer>().sharedMaterial = m; g.AddComponent<Owned>().Material = m; }
            // across the seam, on top of the fur
            rig.SeamAt(out var at, out var outward, out var along); foreach (var x in g.GetComponentsInChildren<Transform>(true)) x.gameObject.layer = layer; g.transform.SetPositionAndRotation(at + outward * .012f, Quaternion.LookRotation(-outward, along)); g.transform.localScale = Vector3.one * 1.6f; g.transform.SetParent(rig.Map.Has(Bone.Head) ? rig.Map[Bone.Head] : rig.Map.Model, true); return g;
        }
        /// <summary>Takes its material along when it goes.</summary>
        sealed class Owned : MonoBehaviour { public Material Material; void OnDestroy() { if (Material) Destroy(Material); } }
    }
}
