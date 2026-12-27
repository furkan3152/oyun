using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
namespace OneWatching.World
{
    /// <summary>The atrium glass over the chapel. It cracks in jumps, holds longer than it should, and falls as pieces that were cut before anyone stepped on it.</summary>
    sealed class GlassFloor
    {
        readonly MallScene mall; readonly Transform root; readonly Rect rect; readonly float y, ground; readonly List<Transform> pieces = new(); readonly List<Vector2> centres = new(); Falling[] fall; Vector3 origin; float shown, target, wait; bool falling; Material shardMat; NavMeshObstacle gap; float nextTinkle, creak; Vector3 lastStep; int landed;
        public float Amount => shown; public bool Broken { get; private set; }
        public GlassFloor(MallScene m, Transform parent)
        {
            mall = m; root = new GameObject("Glass pieces").transform; root.SetParent(parent, false); if (m.AtriumGlass == null) return; var b = m.AtriumGlass.Bounds; rect = new Rect(b.min.x, b.min.z, b.size.x, b.size.z); y = b.center.y; origin = b.center; ground = y - 5; string below = m.Layout.RoomAt(b.center + Vector3.down * 1.5f); if (below != null) ground = m.Layout.Rooms[below].Y;
            shardMat = m.Bank.Glass("glass_shard", new Color(.62f, .82f, .80f, .2f), .5f, -1); var o = new GameObject("gap"); o.transform.SetParent(parent, false); o.transform.position = b.center; gap = o.AddComponent<NavMeshObstacle>(); gap.shape = NavMeshObstacleShape.Box; gap.size = new Vector3(b.size.x + .3f, 1.2f, b.size.z + .3f); gap.carving = true; gap.carveOnlyStationary = false; gap.enabled = false; Fracture();
        }
        void Fracture()
        {
            foreach (var p in pieces) { Object.Destroy(p.GetComponent<MeshFilter>().sharedMesh); Object.Destroy(p.gameObject); } pieces.Clear(); centres.Clear(); var cells = Shards.Cut(rect, new Vector2(origin.x, origin.z), 6, 1996); const float t = .018f;
            foreach (var c in cells)
            {
                var mid = Shards.Centre(c); int n = c.Count; if (Signed(c) < 0) c.Reverse(); var P = new List<Vector3>(); var N = new List<Vector3>(); var T = new List<int>(); Vector3 V(int i, float h) => new(c[i].x - mid.x, h, c[i].y - mid.y);
                for (int side = 1; side >= -1; side -= 2) { int at = P.Count; for (int i = 0; i < n; i++) { P.Add(V(i, t * side)); N.Add(Vector3.up * side); } for (int i = 1; i + 1 < n; i++) { T.Add(at); T.Add(at + (side > 0 ? i + 1 : i)); T.Add(at + (side > 0 ? i : i + 1)); } }
                for (int i = 0; i < n; i++) { int k = (i + 1) % n, at = P.Count; var a = V(i, -t); var e = V(k, -t); var nn = Vector3.Cross(Vector3.up, e - a).normalized; P.Add(a); P.Add(e); P.Add(V(k, t)); P.Add(V(i, t)); for (int q = 0; q < 4; q++) N.Add(nn); T.AddRange(new[] { at, at + 1, at + 2, at, at + 2, at + 3 }); }
                var mesh = new Mesh { name = "shard" }; mesh.SetVertices(P); mesh.SetNormals(N); mesh.SetTriangles(T, 0); mesh.RecalculateBounds(); var g = new GameObject("shard") { layer = Lay.Prop }; g.transform.SetParent(root, false); g.AddComponent<MeshFilter>().sharedMesh = mesh; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = shardMat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off; MaterialBank.SetZone(r, mall.Zone(new Vector3(mid.x, y + .5f, mid.y))); pieces.Add(g.transform); centres.Add(mid);
            }
            fall = new Falling[pieces.Count]; root.gameObject.SetActive(false);
        }
        static float Signed(List<Vector2> p) { float a = 0; for (int i = 0; i < p.Count; i++) { var q = p[(i + 1) % p.Count]; a += p[i].x * q.y - q.x * p[i].y; } return a; }
        public void Crack(float amount, Vector3? from)
        {
            if (Broken || mall.AtriumGlass == null) return; if (from is { } f && target < .02f) { origin = new Vector3(Mathf.Clamp(f.x, rect.xMin + .3f, rect.xMax - .3f), y, Mathf.Clamp(f.z, rect.yMin + .3f, rect.yMax - .3f)); Fracture(); } target = Mathf.Max(target, Mathf.Clamp01(amount));
        }
        /// <param name="silent">it has been gone for a while: the pieces already lie below, and nobody hears anything</param>
        public void Shatter(bool silent = false)
        {
            if (Broken || mall.AtriumGlass == null) return; Broken = true; falling = true; shown = target = 1; landed = 0; mall.AtriumGlass.Renderer.enabled = false; if (mall.AtriumCollider) mall.AtriumCollider.enabled = false; if (gap) gap.enabled = true; root.gameObject.SetActive(true); var rng = new System.Random(7); float R(float a, float b) => a + (b - a) * (float)rng.NextDouble();
            for (int i = 0; i < pieces.Count; i++)
            {
                var c = centres[i]; float d = (c - new Vector2(origin.x, origin.z)).magnitude; var away = new Vector3(c.x - origin.x, 0, c.y - origin.z) / Mathf.Max(.3f, d);
                fall[i] = new Falling { Pos = new Vector3(c.x, y, c.y), Rot = Quaternion.identity, Delay = d * .06f + R(0, .05f), Vel = away * R(-.5f, .25f) + Vector3.down * R(.2f, 1f), Spin = new Vector3(R(-3, 3), R(-1, 1), R(-3, 3)) * (1 / Mathf.Max(.5f, d * .4f)), Floor = ground + .02f + R(0, .02f) }; pieces[i].SetPositionAndRotation(fall[i].Pos, Quaternion.identity);
            }
            if (silent)
            {
                for (int i = 0; i < fall.Length; i++) { for (int n = 0; n < 400 && !fall[i].Rest; n++) fall[i].Tick(.05f); pieces[i].SetPositionAndRotation(fall[i].Pos, fall[i].Rot); MaterialBank.SetZone(pieces[i].GetComponent<Renderer>(), mall.Zone(new Vector3(fall[i].Pos.x, ground + .5f, fall[i].Pos.z))); } falling = false; landed = fall.Length; return;
            }
            G.Audio?.Sfx("glass_shatter", origin, 1); G.Enemies?.MakeNoise(origin, 1, "glass"); G.Player?.Shake(.35f, .6f); Ev.GlassShattered?.Invoke();
        }
        public void Tick(float dt)
        {
            if (mall.AtriumGlass == null) return;
            if (!Broken && shown < target)
            {
                // Glass does not grow a crack, it jumps to the next one.
                wait -= dt; if (wait <= 0) { float step = Mathf.Max(.02f, (target - shown) * Random.Range(.3f, .75f)); shown = Mathf.Min(target, shown + step); if (target - shown < .012f) shown = target; wait = Random.Range(.12f, .7f); var m = mall.AtriumGlass.Material; m.SetVector(Sh.CrackOrigin, new Vector4(origin.x, origin.y, origin.z, Mathf.Lerp(.4f, 6f, shown))); m.SetFloat(Sh.CrackAmount, shown); G.Audio?.Sfx("glass_crack", origin, Mathf.Lerp(.35f, 1, shown), Random.Range(.94f, 1.06f)); G.Enemies?.MakeNoise(origin, Mathf.Lerp(.1f, .5f, shown), "glass"); Ev.GlassCracked?.Invoke(shown); }
            }
            if (!Broken && shown > .01f && (creak -= dt) <= 0 && G.Player?.Transform) { var q = G.Player.Transform.position; if (Mathf.Abs(q.y - y) < .5f && rect.Contains(new Vector2(q.x, q.z)) && (q - lastStep).sqrMagnitude > .16f) { lastStep = q; creak = Random.Range(.9f, 2.2f) * Mathf.Lerp(1.4f, .7f, shown); G.Audio?.Sfx("glass_stress", q, Mathf.Lerp(.35f, .8f, shown)); } }
            if (!falling) return; bool any = false; nextTinkle -= dt; float step2 = Mathf.Min(dt, .1f);
            for (int i = 0; i < fall.Length; i++) { if (fall[i].Rest) continue; any = true; float v = fall[i].Tick(step2); pieces[i].SetPositionAndRotation(fall[i].Pos, fall[i].Rot); if (v <= 0) continue; if (landed++ == 0) for (int k = 0; k < pieces.Count; k++) MaterialBank.SetZone(pieces[k].GetComponent<Renderer>(), mall.Zone(new Vector3(fall[k].Pos.x, ground + .5f, fall[k].Pos.z))); if (nextTinkle <= 0) { nextTinkle = .07f; G.Audio?.Sfx("glass_debris", fall[i].Pos, Mathf.Clamp(v / 10f, .15f, .8f), Random.Range(.9f, 1.15f)); } }
            falling = any;
        }
        public void Reset() { shown = target = 0; Broken = falling = false; root.gameObject.SetActive(false); if (gap) gap.enabled = false; if (mall.AtriumGlass == null) return; mall.AtriumGlass.Renderer.enabled = true; mall.AtriumGlass.Material.SetFloat(Sh.CrackAmount, 0); if (mall.AtriumCollider) mall.AtriumCollider.enabled = true; }
    }
}
