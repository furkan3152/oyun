using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;
namespace OneWatching
{
    /// <summary>
    /// His right hand (17, section 3): opened by a chain in c2.02, bandaged by what somebody has laid out for him in c2.22, dirtier every hour, pulled loose by the starter, wet again at the crank,
    /// new and white at home. It reads the night and dresses every Danny there is, the arms he sees himself and the body others see. Nobody has to call anything. A scene that needs another hand says so with Show.
    /// </summary>
    [DefaultExecutionOrder(160)]
    public sealed class DannyHand : MonoBehaviour
    {
        public enum State { /** nothing has happened to it */ Whole, Open, /** the cut, rinsed */ Washed, Bandaged, /** turns round the wrist, the rest hangs */ Loose, /** it has come through */ Wet, /** new, and done by somebody who knows how */ White }
        /** the flag of c2.02: "", "open", "bandaged" */ public const string Flag = "hand"; const string Pulled = "starter_print", Rinsed = "washed";

        static State? told; /// <summary>For a scene with a hand of its own: the double in Number 8 has a whole one. null: as the night has left it.</summary>
        public static void Show(State? s) { told = s; if (me) me.next = 0f; }
        public static State Now { get; private set; }

        /// <summary>What the night says. Pure, so that it can be asked for any night.</summary>
        public static State Of(string beat, string flag, bool rinsed, bool pulled, bool shaft, out float dirt, out float soak)
        {
            dirt = 0f; soak = .25f; int ch = Beats.Chapter(beat); bool end = beat != null && beat.StartsWith("end.", StringComparison.Ordinal); if (string.IsNullOrEmpty(flag) || ch is 0 or 1) return State.Whole; if (end && beat.StartsWith("end.3", StringComparison.Ordinal)) return State.Whole; if (end && beat.StartsWith("end.4", StringComparison.Ordinal)) { soak = 0f; return State.White; }
            if (flag == "open") return rinsed ? State.Washed : State.Open; if (ch <= 2 && !end) { dirt = .06f; return State.Bandaged; } if (ch == 3) { dirt = pulled ? .5f : .35f; soak = pulled ? .6f : .35f; return pulled ? State.Loose : State.Bandaged; } if (ch == 4) { dirt = .7f; soak = .6f; return State.Bandaged; } dirt = 1f; soak = shaft || end ? 1f : .7f; return shaft || end ? State.Wet : State.Bandaged;
        }

        // ---- cloth
        struct Look : IEquatable<Look> { public bool Gauze, Wet, Dark; public float Dirt, Soak; public bool Equals(Look o) => Gauze == o.Gauze && Wet == o.Wet && Dark == o.Dark && Mathf.Abs(Dirt - o.Dirt) < .01f && Mathf.Abs(Soak - o.Soak) < .01f; }
        sealed class Cloth
        {
            public readonly Look Look; HandPaint paint; Texture2D colour, normal, mask; public Material Mat; public bool Ready => Mat; public float Used; public Cloth(Look l) { Look = l; paint = l.Gauze ? new HandPaint(true, .143f, l.Dirt, l.Soak, l.Wet, l.Dark) : new HandPaint(false, 0f, 0f, l.Soak, true, l.Dark, 512, 512); }
            /// <summary>A few rows of it. Nobody waits for a bandage.</summary>
            public void Work(int rows)
            {
                if (paint == null) return; paint.Rows(rows); if (!paint.Done) return; string n = Look.Gauze ? "gauze" : "palm"; colour = Tex(n, paint.Colour, false); normal = Tex(n + "_n", paint.Normal, true); byte s = (byte)(Look.Gauze ? Look.Wet ? 40 : 22 : Look.Dark ? 90 : 205); mask = new Texture2D(4, 4, TextureFormat.RGBA32, false, true) { name = n + "_m" }; var m = new Color32[16]; for (int i = 0; i < 16; i++) m[i] = new Color32(0, 255, 0, s); mask.SetPixels32(m); mask.Apply(false, true); paint = null;
                Mat = Skin(!Look.Gauze); if (!Mat) return; Mat.name = n; Mat.SetTexture("_BaseMap", colour); Mat.SetColor("_BaseColor", Color.white); Mat.SetTexture("_BumpMap", normal); Mat.SetTexture("_MetallicGlossMap", mask); Mat.SetTexture("_OcclusionMap", mask); Mat.SetFloat("_Smoothness", 1f); Mat.SetFloat("_BumpScale", 1f);
            }
            Texture2D Tex(string n, Color32[] c, bool linear) { var t = new Texture2D(paint.Wide, paint.High, TextureFormat.RGBA32, true, linear) { name = n, wrapModeU = Look.Gauze ? TextureWrapMode.Repeat : TextureWrapMode.Clamp, wrapModeV = TextureWrapMode.Clamp, anisoLevel = 4 }; t.SetPixels32(c); t.Apply(true, true); return t; }
            /// <summary>His own skin, or his hair when it has to have holes: the same shader in a kind the build has for certain.</summary>
            static Material Skin(bool holes)
            {
                var g = AssetCatalog.Get<GameObject>("Danny"); if (!g) return null; Material any = null; foreach (var r in g.GetComponentsInChildren<Renderer>(true)) foreach (var m in r.sharedMaterials) if (m && m.name.IndexOf(holes ? "hair" : "skin", StringComparison.OrdinalIgnoreCase) >= 0) any ??= m; if (!any) return null; var n = new Material(any); if (holes) { n.SetFloat("_Cutoff", .4f); n.SetFloat("_Cull", 2f); } return n;
            }
            public void Drop() { paint = null; foreach (var o in new Object[] { colour, normal, mask, Mat }) if (o) Object.Destroy(o); Mat = null; }
        }
        readonly List<Cloth> cloths = new(4);
        Cloth Get(Look l) { foreach (var c in cloths) if (c.Look.Equals(l)) { c.Used = Time.unscaledTime; return c; } var n = new Cloth(l) { Used = Time.unscaledTime }; cloths.Add(n); return n; }

        // ---- the shapes, once for each model
        sealed class Shapes { public Mesh Full, Short, Palm; public Vector3 TailAt, TailWay, Out; public int Bone; public float Unit = 1f; public void Drop() { foreach (var m in new[] { Full, Short, Palm }) if (m) Object.Destroy(m); } }
        static readonly Dictionary<Mesh, Shapes> shapes = new();
        static Shapes Of(SkinnedMeshRenderer src, Mesh mesh)
        {
            if (shapes.TryGetValue(mesh, out var s)) return s; shapes[mesh] = null; if (!mesh.isReadable) { Debug.LogWarning($"DannyHand: mesh '{mesh.name}' cannot be read; his hand stays as it is."); return null; }
            var bones = src.bones; var bind = mesh.bindposes; int Bone(string n) { for (int i = 0; i < bones.Length; i++) if (bones[i] && bones[i].name == n) return i; return -1; } int h = Bone("RightHand"), mid = Bone("RightMiddleProximal"), idx = Bone("RightIndexProximal"), rng = Bone("RightRingProximal"); if (h < 0 || mid < 0 || idx < 0 || rng < 0 || Mathf.Max(h, Mathf.Max(mid, Mathf.Max(idx, rng))) >= bind.Length) return null;
            Vector3 At(int b) => bind[b].inverse.MultiplyPoint3x4(Vector3.zero); var a = HandWrap.Axes.Of(At(h), At(mid), At(idx), At(rng), 1f); a.Unit = a.Knuckle / .1213f; // life size, whatever the file was made in
            Vector3[] v = mesh.vertices, n = mesh.normals; var w = mesh.boneWeights; if (w.Length != v.Length || n.Length != v.Length) return null; var part = new int[bones.Length]; for (int i = 0; i < part.Length; i++) { string x = bones[i] ? bones[i].name : ""; part[i] = x is "RightHand" or "RightLowerArm" || x.StartsWith("Right", StringComparison.Ordinal) && x.EndsWith("Proximal", StringComparison.Ordinal) && !x.Contains("Thumb") ? 1 : x.StartsWith("RightThumb", StringComparison.Ordinal) ? 2 : 0; }
            var hand = new float[v.Length]; var thumb = new float[v.Length]; for (int i = 0; i < v.Length; i++) { void Add(int b, float k) { if (k <= 0f || b >= part.Length) return; if (part[b] == 1) hand[i] += k; else if (part[b] == 2) thumb[i] += k; } var q = w[i]; Add(q.boneIndex0, q.weight0); Add(q.boneIndex1, q.weight1); Add(q.boneIndex2, q.weight2); Add(q.boneIndex3, q.weight3); }
            var mats = src.sharedMaterials; var t = new List<int>(); for (int i = 0; i < mesh.subMeshCount; i++) if (i < mats.Length && mats[i] && mats[i].name.IndexOf("skin", StringComparison.OrdinalIgnoreCase) >= 0) t.AddRange(mesh.GetTriangles(i)); if (t.Count == 0) return null; var tris = t.ToArray();
            Mesh M(HandWrap.Sheet x, string name) { if (x == null) return null; var m = new Mesh { name = name }; m.SetVertices(x.V); m.SetNormals(x.N); m.SetUVs(0, x.Uv); m.SetTriangles(x.T, 0); m.boneWeights = x.W; m.bindposes = bind; m.RecalculateTangents(); m.RecalculateBounds(); m.UploadMeshData(true); return m; }
            s = new Shapes { Full = M(HandWrap.Bandage(a, v, n, w, hand, thumb, tris, HandWrap.To(a)), "bandage"), Short = M(HandWrap.Bandage(a, v, n, w, hand, thumb, tris, .034f), "bandage_loose"), Palm = M(HandWrap.Palm(a, v, n, w, hand, thumb, tris), "palm"), Bone = h, Unit = a.Unit }; if (!s.Full || !s.Palm) { s.Drop(); return null; } // a head has the same bones and no hand; the loose end leaves on the side of the small finger
            var local = bind[h]; s.TailAt = local.MultiplyPoint3x4(a.Wrist + (a.Along * .024f - a.Thumb * .031f) * a.Unit); s.TailWay = local.MultiplyVector(a.Along).normalized; s.Out = local.MultiplyVector(-a.Thumb).normalized; return shapes[mesh] = s;
        }

        // ---- on somebody
        /** Player/Phys.cs */ const int OtherEyes = 17;
        sealed class Worn
        {
            readonly SkinnedMeshRenderer src; readonly Mesh whole; readonly Shapes s; readonly SkinnedMeshRenderer cloth, palm; readonly Tail tail; readonly bool copy; public bool Alive => src; public Worn(SkinnedMeshRenderer src, Mesh whole, Shapes s, bool copy)
            {
                this.src = src; this.whole = whole; this.s = s; this.copy = copy; cloth = Make("bandage"); palm = Make("palm"); tail = new Tail(src.bones[s.Bone], s, src.gameObject.layer);
                SkinnedMeshRenderer Make(string n) { var g = new GameObject("hand_" + n) { layer = src.gameObject.layer }; g.transform.SetParent(src.transform.parent, false); g.transform.SetLocalPositionAndRotation(src.transform.localPosition, src.transform.localRotation); g.transform.localScale = src.transform.localScale; var r = g.AddComponent<SkinnedMeshRenderer>(); r.bones = src.bones; r.rootBone = src.rootBone; r.localBounds = src.localBounds; r.updateWhenOffscreen = src.updateWhenOffscreen; r.shadowCastingMode = ShadowCastingMode.Off; r.quality = src.quality; r.enabled = false; return r; }
            }
            public void Wear(State st, Material gauze, Material open)
            {
                var m = st switch { State.Bandaged or State.Wet or State.White => s.Full, State.Loose => s.Short, _ => null }; if (cloth.sharedMesh != m) cloth.sharedMesh = m; cloth.sharedMaterial = gauze; bool bare = st is State.Open or State.Washed or State.Loose; if (palm.sharedMesh != (bare ? s.Palm : null)) palm.sharedMesh = bare ? s.Palm : null; palm.sharedMaterial = open; on = m && gauze; skin = bare && open; tail.Mat = st == State.Loose ? gauze : null;
            }
            bool on, skin;
            /// <summary>The body changes its mesh with the camera: in first person it has no arms, so it has no bandage either.</summary>
            public void Follow(float dt)
            {
                if (!src) return; bool seen = src.enabled && src.gameObject.activeInHierarchy && !src.forceRenderingOff && (copy || src.sharedMesh == whole); Set(cloth, seen && on); Set(palm, seen && skin); tail.Move(seen && on, dt); static void Set(Renderer r, bool v) { if (r && r.enabled != v) r.enabled = v; }
            }
            public void Drop() { if (cloth) Object.Destroy(cloth.gameObject); if (palm) Object.Destroy(palm.gameObject); tail.Drop(); }
        }
        /// <summary>The end of the gauze that has come off: a hand's length of it, and it is never quite still.</summary>
        sealed class Tail
        {
            const int N = 8; const float Step = .021f, Half = .017f; readonly Transform bone; readonly Shapes s; readonly GameObject go; readonly MeshRenderer skin; readonly Mesh mesh; readonly Vector3[] p = new Vector3[N], old = new Vector3[N], v = new Vector3[N * 4]; bool lies; public Material Mat;
            public Tail(Transform bone, Shapes s, int layer)
            {
                this.bone = bone; this.s = s; go = new GameObject("hand_loose_end") { layer = layer }; mesh = new Mesh { name = "loose end" }; mesh.MarkDynamic(); var uv = new Vector2[N * 4]; var t = new int[(N - 1) * 12]; for (int i = 0; i < N; i++) { float u = .05f + i * Step / HandWrap.Round; uv[i * 2] = uv[(i + N) * 2] = new Vector2(u, .30f); uv[i * 2 + 1] = uv[(i + N) * 2 + 1] = new Vector2(u, .54f); } for (int i = 0, k = 0; i < N - 1; i++) { int a = i * 2, b = (i + N) * 2; foreach (int x in new[] { a, a + 1, a + 2, a + 2, a + 1, a + 3, b, b + 2, b + 1, b + 2, b + 3, b + 1 }) t[k++] = x; } mesh.SetVertices(v); mesh.SetUVs(0, uv); mesh.SetTriangles(t, 0); go.AddComponent<MeshFilter>().sharedMesh = mesh; skin = go.AddComponent<MeshRenderer>(); skin.shadowCastingMode = ShadowCastingMode.Off; go.SetActive(false);
            }
            public void Move(bool seen, float dt)
            {
                bool on = seen && Mat && bone; if (!go) return; if (go.activeSelf != on) { go.SetActive(on); lies = false; } if (!on) return; if (skin.sharedMaterial != Mat) skin.sharedMaterial = Mat; Vector3 root = bone.TransformPoint(s.TailAt), outward = bone.TransformDirection(s.Out), wide = bone.TransformDirection(s.TailWay); if (!lies || (p[0] - root).sqrMagnitude > .25f) { lies = true; for (int i = 0; i < N; i++) p[i] = old[i] = root + (outward * .3f + Vector3.down).normalized * (Step * i); }
                dt = Mathf.Min(dt, .033f); if (dt > 0f) for (int i = 1; i < N; i++) { var was = p[i]; p[i] += (p[i] - old[i]) * .90f + (Vector3.down * 9.8f + outward * (.5f * Mathf.Sin(Time.time * 2.3f + i * .6f))) * (dt * dt); old[i] = was; } p[0] = root; old[0] = root; if (dt > 0f) p[1] = Vector3.Lerp(p[1], root + (outward + Vector3.down * .5f).normalized * Step, .5f);
                for (int k = 0; k < 6; k++) { p[0] = root; for (int i = 1; i < N; i++) { var d = p[i] - p[i - 1]; float m = d.magnitude; if (m < 1e-5f) continue; d *= (m - Step) / m; if (i == 1) p[i] -= d; else { p[i - 1] += d * .5f; p[i] -= d * .5f; } } } p[0] = root;
                for (int i = 0; i < N; i++) { var along = p[Mathf.Min(N - 1, i + 1)] - p[Mathf.Max(0, i - 1)]; var side = Vector3.ProjectOnPlane(wide, along).normalized * (Half * (1f - .25f * i / N)); v[i * 2] = v[(i + N) * 2] = p[i] - side - root; v[i * 2 + 1] = v[(i + N) * 2 + 1] = p[i] + side - root; } go.transform.SetPositionAndRotation(root, Quaternion.identity); mesh.SetVertices(v); mesh.RecalculateNormals(); mesh.RecalculateBounds();
            }
            public void Drop() { if (go) Object.Destroy(go); if (mesh) Object.Destroy(mesh); }
        }

        // ---- the night
        static DannyHand me; readonly List<Worn> worn = new(4); Transform arms, body; float next; State now; Look gauzeLook, palmLook; bool dressed; Trickle thumb; Transform glass;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() { told = null; me = null; Now = State.Whole; shapes.Clear(); }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Begin() { if (me) return; var g = new GameObject("DannyHand"); DontDestroyOnLoad(g); me = g.AddComponent<DannyHand>(); }
        void OnEnable() => Ev.MenuEntered += Forget; void OnDisable() => Ev.MenuEntered -= Forget; void Forget() => told = null;
        void OnDestroy() { foreach (var w in worn) w.Drop(); foreach (var c in cloths) c.Drop(); foreach (var s in shapes.Values) s?.Drop(); shapes.Clear(); thumb?.Dispose(); if (me == this) me = null; }

        /// <summary>A copy of him that a scene has made: for a mirror, for his own shoes.</summary>
        public static void Dress(Transform danny) { if (!me || !danny) return; me.On(danny, "Danny", true); me.dressed = false; me.next = 0f; }
        /// <param name="others">the one that mirrors and the cameras of the house see</param>
        void On(Transform root, string model, bool copy, bool others = false)
        {
            var asset = AssetCatalog.Get<GameObject>(model); if (!asset) return; foreach (var r in root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (r.name.StartsWith("hand_", StringComparison.Ordinal) || r.gameObject.layer == OtherEyes != others || Array.FindIndex(r.bones, b => b && b.name == "RightHand") < 0) continue; Mesh whole = null; foreach (var a in asset.GetComponentsInChildren<SkinnedMeshRenderer>(true)) if (a.name == r.name) whole = a.sharedMesh; if (!whole) continue; var s = Of(r, whole); if (s != null) { worn.Add(new Worn(r, whole, s, copy)); return; }
            }
        }
        void Update()
        {
            foreach (var c in cloths) if (!c.Ready) { c.Work(12); if (c.Ready) dressed = false; break; }
            if (Time.unscaledTime < next) return; next = Time.unscaledTime + .3f; var p = G.Player; if (p == null || !p.Transform || G.Game == null) return;
            var a = p.Cam ? p.Cam.transform.Find("Arms") : null; var b = p.Transform.Find("Body"); if (a != arms || b != body || !a && arms != null) { for (int i = worn.Count - 1; i >= 0; i--) { worn[i].Drop(); worn.RemoveAt(i); } arms = a; body = b; if (a) On(a, AssetCatalog.Has<GameObject>("Danny_FP") ? "Danny_FP" : "Danny", !AssetCatalog.Has<GameObject>("Danny_FP")); if (b) { On(b, "Danny", false); On(b, "Danny", false, true); } dressed = false; } for (int i = worn.Count - 1; i >= 0; i--) if (!worn[i].Alive) { worn[i].Drop(); worn.RemoveAt(i); }
            string beat = G.Story?.CurrentBeat, flag = G.Game.InMenu ? "" : G.Game.Get(Flag, ""); if (G.World is { Era: Era.Y1996 }) flag = ""; // on a tape he is somebody else
            var st = Of(beat, flag, G.Game.Get(Rinsed, false), G.Game.Get(Pulled, false), G.World != null && G.World.Prop("blood_on_handle") || G.Game.Get("done.c5.01_the_crank", false), out float dirt, out float soak); if (told is { } said) { st = said; if (said == State.White) (dirt, soak) = (0f, 0f); } bool dark = Blood.Reduced;
            var cloth = new Look { Gauze = true, Dirt = dirt, Soak = soak, Wet = st == State.Wet, Dark = dark }; var bare = new Look { Soak = st switch { State.Washed => .35f, State.Loose => .55f, _ => 1f }, Dark = dark }; if (!cloth.Equals(gauzeLook) || !bare.Equals(palmLook) || st != now) dressed = false; gauzeLook = cloth; palmLook = bare; now = Now = st;
            // what comes next is painted before it is needed
            int ch = Beats.Chapter(beat); if (st == State.Whole && ch is 1 or 2) Get(bare); if (st is State.Open or State.Washed) Get(new Look { Gauze = true, Dirt = .06f, Soak = .25f, Dark = dark }); if (ch == 3 && st == State.Bandaged) { Get(new Look { Gauze = true, Dirt = .5f, Soak = .6f, Dark = dark }); Get(new Look { Soak = .55f, Dark = dark }); } if (ch == 5 && st == State.Bandaged) Get(new Look { Gauze = true, Dirt = 1f, Soak = 1f, Wet = true, Dark = dark });
            if (!dressed && worn.Count > 0) { bool needsCloth = st is State.Bandaged or State.Loose or State.Wet or State.White, needsPalm = st is State.Open or State.Washed or State.Loose; var g = needsCloth ? Get(cloth) : null; var o = needsPalm ? Get(bare) : null; if ((g == null || g.Ready) && (o == null || o.Ready)) { dressed = true; foreach (var w in worn) w.Wear(st, g?.Mat, o?.Mat); } } else if (dressed) { if (st is not (State.Whole or State.Open or State.Washed)) Get(cloth); if (st is State.Open or State.Washed or State.Loose) Get(bare); }
            if (dressed) for (int i = cloths.Count - 1; i >= 0 && cloths.Count > 4; i--) if (Time.unscaledTime - cloths[i].Used > 5f) { cloths[i].Drop(); cloths.RemoveAt(i); }
            Thumb(p, st);
        }
        /// <summary>While it is open he has his thumb on the glass of the phone, and it stays there until he has washed.</summary>
        void Thumb(IPlayer p, State st)
        {
            var g = p.Cam ? p.Cam.transform.Find("phone/glass") : null; if (glass != g || st != State.Open) { thumb?.Dispose(); thumb = null; glass = g; } if (st != State.Open || !g || thumb != null || !g.TryGetComponent<MeshFilter>(out var f) || !f.sharedMesh) return; var b = f.sharedMesh.bounds; float k = 1f / Mathf.Max(.001f, g.lossyScale.x);
            // lying, the top of the model is the left end: his thumb comes in from the right, low
            thumb = new Trickle("thumb_glass", g, new Vector3(b.min.x + b.size.x * .74f, b.min.y + b.size.y * .16f, b.max.z + .0006f * k), Quaternion.Euler(0f, 0f, 62f), false, 0f, .62f * k); thumb.Go.layer = g.gameObject.layer;
        }
        void LateUpdate() { float dt = Time.deltaTime; for (int i = 0; i < worn.Count; i++) worn[i].Follow(dt); }
    }
}
