using System;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;
namespace OneWatching
{
    /// <summary>A piece of cloth that hangs from an edge: a bed sheet, a towel, a strip of gauze. It is small and near, so its folds are computed, not simulated.</summary>
    public sealed class Linen : IDisposable
    {
        public static readonly Color Sheet = new(.60f, .575f, .52f), Gauze = new(.66f, .63f, .55f);
        readonly int cols, rows; readonly Mesh mesh; readonly Vector3[] v; readonly Material mat; public readonly GameObject Go; readonly float folds, seed;
        /** the upper edge, in the world */ public Vector3 A, B; /** from the edge to the hem */ public Vector3 Drop; /** the side it swells to */ public Vector3 Out; /** 0..1 along the edge: here something lifts it */ public float LiftAt = .5f, /** 0..1 of the drop */ Lift, LiftWide = .22f, /** metres */ Depth = .03f, Stir = .3f; float t;
        public Linen(string name, Color colour, int columns = 25, int rows = 9, float folds = 5f, int layer = 0)
        {
            cols = columns; this.rows = rows; this.folds = folds; seed = name.Length * 1.7f; v = new Vector3[cols * rows]; var uv = new Vector2[v.Length]; for (int y = 0; y < rows; y++) for (int x = 0; x < cols; x++) uv[y * cols + x] = new Vector2(x / (cols - 1f), 1f - y / (rows - 1f)); var tri = new int[(cols - 1) * (rows - 1) * 6];
            for (int y = 0, k = 0; y < rows - 1; y++) for (int x = 0; x < cols - 1; x++) { int a = y * cols + x; tri[k++] = a; tri[k++] = a + cols; tri[k++] = a + 1; tri[k++] = a + 1; tri[k++] = a + cols; tri[k++] = a + cols + 1; }
            mesh = new Mesh { name = name }; mesh.MarkDynamic(); mesh.SetVertices(v); mesh.SetUVs(0, uv); mesh.SetTriangles(tri, 0); mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 4000f); mat = Blood.Plain(name, colour, .08f); Go = new GameObject(name) { layer = layer }; Go.AddComponent<MeshFilter>().sharedMesh = mesh; Go.AddComponent<MeshRenderer>().sharedMaterial = mat;
        }
        public void Draw(float dt)
        {
            if (!mesh || !Go.activeSelf) return; t += dt; for (int y = 0; y < rows; y++) for (int x = 0; x < cols; x++)
            {
                float u = x / (cols - 1f), w = y / (rows - 1f), q = (u - LiftAt) / LiftWide, up = Lift * Mathf.Exp(-q * q) * w * w, wave = Mathf.Sin(u * folds * Mathf.PI * 2f + seed + .7f * Mathf.Sin(u * 11f)) + .45f * Mathf.Sin(u * folds * 4.3f + w * 1.6f + seed * 2f);
                v[y * cols + x] = Vector3.Lerp(A, B, u) + Drop * (w - up) + Out * (Depth * (wave * (.25f + .75f * w) + Stir * w * Mathf.Sin(t * 1.7f + u * 4f)) + up * Drop.magnitude * .45f);
            }
            mesh.SetVertices(v); mesh.RecalculateNormals();
        }
        public void Dispose() { if (Go) Object.Destroy(Go); if (mesh) Object.Destroy(mesh); if (mat) Object.Destroy(mat); }
    }

    /// <summary>Danny's eyelids from inside. 1 open, 0 shut. They are the only curtain in this game that he may close himself.</summary>
    sealed class Lids : IDisposable
    {
        const int N = 21; readonly Mesh[] mesh = new Mesh[2]; readonly GameObject[] go = new GameObject[2]; readonly Vector3[] v = new Vector3[N * 2]; readonly Material mat; float shown = -1f; public float Upper = 1f, Lower = 1f; const float Z = .052f, Wide = .19f;
        public Lids(Transform cam)
        {
            mat = Blood.Plain("lids", new Color(.075f, .022f, .016f), .25f); var tri = new int[(N - 1) * 6]; for (int i = 0, k = 0; i < N - 1; i++) { int a = i * 2; tri[k++] = a; tri[k++] = a + 1; tri[k++] = a + 2; tri[k++] = a + 2; tri[k++] = a + 1; tri[k++] = a + 3; }
            for (int s = 0; s < 2; s++) { Shape(s, 1f); mesh[s] = new Mesh { name = "lid" }; mesh[s].MarkDynamic(); mesh[s].SetVertices(v); var n = new Vector3[N * 2]; for (int i = 0; i < n.Length; i++) n[i] = Vector3.back; mesh[s].SetNormals(n); mesh[s].SetTriangles(tri, 0); mesh[s].bounds = new Bounds(Vector3.zero, Vector3.one); go[s] = new GameObject("lid"); go[s].transform.SetParent(cam, false); go[s].AddComponent<MeshFilter>().sharedMesh = mesh[s]; var r = go[s].AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; }
        }
        void Shape(int s, float open)
        {
            float d = s == 0 ? 1f : -1f; for (int i = 0; i < N; i++) { float x = (i / (N - 1f) - .5f) * Wide, k = x / (Wide * .5f), arch = 1f - k * k, edge = Mathf.Lerp(-.0045f * arch * (s == 0 ? 1f : -1f) - .0008f, .052f * arch - .004f, open); v[i * 2] = new Vector3(x, d * .12f, Z + .004f); v[i * 2 + 1] = new Vector3(x, d * edge, Z); }
        }
        public void Draw() { float now = Upper * 7f + Lower; if (Mathf.Abs(now - shown) < .0005f) return; shown = now; for (int s = 0; s < 2; s++) { Shape(s, Mathf.Clamp01(s == 0 ? Upper : Lower)); if (mesh[s]) mesh[s].SetVertices(v); } }
        public void Dispose() { for (int s = 0; s < 2; s++) { if (go[s]) Object.Destroy(go[s]); if (mesh[s]) Object.Destroy(mesh[s]); } if (mat) Object.Destroy(mat); }
    }
}
