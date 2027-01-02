using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Chars
{
    /// <summary>A string mop, for as long as he works with it. The model "mop" (its foot at the origin, the pole along +y) when there is one; until then one is made here, because the mop of the bucket cannot leave the bucket.</summary>
    sealed class MopTool
    {
        public const float Length = 1.42f; readonly GameObject go; readonly Mesh mesh; readonly Material wood, cotton; readonly Renderer[] parts; int zone = -2;
        public MopTool(Transform parent)
        {
            if (AssetCatalog.Has<GameObject>("mop")) { go = Object.Instantiate(AssetCatalog.Get<GameObject>("mop"), parent, false); foreach (var c in go.GetComponentsInChildren<Collider>(true)) Object.Destroy(c); }
            else
            {
                go = new GameObject("mop"); go.transform.SetParent(parent, false); go.AddComponent<MeshFilter>().sharedMesh = mesh = Make(); var shader = Dress.Find("Actor"); wood = new Material(shader) { name = "mop pole", hideFlags = HideFlags.DontSave }; wood.SetColor("_BaseColor", new Color(.52f, .39f, .24f)); wood.SetFloat("_Smoothness", .35f); cotton = new Material(shader) { name = "mop strings", hideFlags = HideFlags.DontSave }; cotton.SetColor("_BaseColor", new Color(.47f, .46f, .42f)); cotton.SetFloat("_Smoothness", .6f); /* wet */ go.AddComponent<MeshRenderer>().sharedMaterials = new[] { wood, cotton };
            }
            parts = go.GetComponentsInChildren<Renderer>(true); foreach (var t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = Env.LEnemy; go.SetActive(false);
        }
        public bool Shown { get => go && go.activeSelf; set { if (go && go.activeSelf != value) go.SetActive(value); } }
        /// <param name="foot">where the strings touch the floor</param> <param name="along">up the pole</param>
        public void Place(Vector3 foot, Vector3 along, Vector3 front, int inZone)
        {
            if (!go) return; go.transform.SetPositionAndRotation(foot, Quaternion.LookRotation(Vector3.ProjectOnPlane(front, along).sqrMagnitude < 1e-4f ? Vector3.Cross(along, Vector3.right) : Vector3.ProjectOnPlane(front, along), along)); if (zone == inZone) return; zone = inZone; foreach (var r in parts) if (r) Env.SetZone(r, zone);
        }
        public void Destroy() { if (go) Object.Destroy(go); if (mesh) Object.Destroy(mesh); if (wood) Object.Destroy(wood); if (cotton) Object.Destroy(cotton); }

        static Mesh Make()
        {
            var v = new List<Vector3>(); var n = new List<Vector3>(); var pole = new List<int>(); var strings = new List<int>();
            void Tube(List<int> into, int sides, params (Vector3 at, float r)[] rings)
            {
                int first = v.Count; for (int i = 0; i < rings.Length; i++)
                {
                    var d = (rings[Mathf.Min(i + 1, rings.Length - 1)].at - rings[Mathf.Max(i - 1, 0)].at).normalized; var side = Vector3.Cross(d, Mathf.Abs(d.y) > .9f ? Vector3.right : Vector3.up).normalized; var other = Vector3.Cross(d, side);
                    for (int k = 0; k < sides; k++) { float a = k * Mathf.PI * 2f / sides; var o = side * Mathf.Cos(a) + other * Mathf.Sin(a); v.Add(rings[i].at + o * rings[i].r); n.Add(o); }
                }
                for (int i = 0; i < rings.Length - 1; i++) for (int k = 0; k < sides; k++) { int a = first + i * sides + k, b = first + i * sides + (k + 1) % sides, c = a + sides, d = b + sides; into.Add(a); into.Add(b); into.Add(c); into.Add(b); into.Add(d); into.Add(c); }
            }
            Tube(pole, 10, (new Vector3(0f, .13f, 0f), .014f), (new Vector3(0f, Length - .02f, 0f), .0125f), (new Vector3(0f, Length, 0f), .004f)); Tube(pole, 8, (new Vector3(-.075f, .135f, 0f), .004f), (new Vector3(-.07f, .135f, 0f), .021f), (new Vector3(.07f, .135f, 0f), .021f), (new Vector3(.075f, .135f, 0f), .004f));
            for (int i = 0; i < 34; i++)
            {
                // each string its own length and its own way down, always the same ones
                float a = i * 2.39996f, k = (i % 7) / 7f, out0 = .09f + .11f * ((i * 5 % 11) / 11f), x = -.066f + .132f * (i / 33f); var d = new Vector3(Mathf.Cos(a) * .9f + x * 4f, 0f, Mathf.Sin(a)).normalized; var top = new Vector3(x, .128f, 0f); Tube(strings, 5, (top, .006f), (top + d * out0 * .28f + Vector3.down * .035f, .0065f), (top + d * out0 * .62f + Vector3.down * .092f, .007f), (new Vector3(x + d.x * out0, .008f, d.z * out0), .0075f), (new Vector3(x + d.x * (out0 + .05f + .03f * k), .006f, d.z * (out0 + .05f + .03f * k) + .012f * Mathf.Sin(i * 1.7f)), .004f));
            }
            var m = new Mesh { name = "mop", hideFlags = HideFlags.DontSave, subMeshCount = 2 }; m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, new Vector2[v.Count]); m.SetTriangles(pole, 0); m.SetTriangles(strings, 1); m.RecalculateBounds(); return m;
        }
    }
}
