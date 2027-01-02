using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;
namespace OneWatching.Chars
{
    /// <summary>
    /// One kind of shopper, ready for instancing: a single mesh in two resolutions, and a texture that holds every frame of every
    /// loop as bone matrices. Recorded once from the same rig the named characters use.
    /// </summary>
    sealed class CrowdModel
    {
        public Mesh Near, Far; public Material[] Materials; public Texture2D Bones; public readonly CrowdClip[] Clips = new CrowdClip[(int)CrowdAct.Count];
        /// <summary>A material that lies in the project and has instancing switched on. Without one the build leaves the instanced version of the shader out, and nobody walks through the mall although everything asks for them.</summary>
        public const string PeopleId = "OneWatchingCrowdPeople"; static Material People { get { var m = AssetCatalog.Has<Material>(PeopleId) ? AssetCatalog.Get<Material>(PeopleId) : null; if (m && m.shader && m.shader.isSupported) return m; Env.Warn($"material '{PeopleId}' is missing; a built game shows no crowd"); return new Material(Dress.Find("Crowd")) { hideFlags = HideFlags.DontSave }; } }
        static readonly int BoneTex = Shader.PropertyToID("_BoneTex"), BoneTexSize = Shader.PropertyToID("_BoneTexSize"), HeadPivot = Shader.PropertyToID("_HeadPivot");
        public void Destroy() { Object.Destroy(Near); Object.Destroy(Far); Object.Destroy(Bones); foreach (var m in Materials) Object.Destroy(m); }

        public static CrowdModel Make(string id, FigureKind kind, int seed, Transform workshop)
        {
            return Make(AssetCatalog.Has<GameObject>(id) ? AssetCatalog.Get<GameObject>(id) : null, id, kind, seed, workshop, false);
        }
        /// <param name="still">a mannequin: it sits or stands, and never breathes</param>
        public static CrowdModel Make(GameObject p, string id, FigureKind kind, int seed, Transform workshop, bool still)
        {
            GameObject g = null; if (p) { var rs = p.GetComponentsInChildren<SkinnedMeshRenderer>(true); bool ok = rs.Length > 0; foreach (var r in rs) ok &= r.sharedMesh && r.sharedMesh.isReadable; if (ok) { g = Object.Instantiate(p, workshop, false); if (!new RigMap(g.transform).Complete) { Object.Destroy(g); g = null; } } else if (rs.Length > 0) Env.Warn($"model '{id}' is not readable; turn on Read/Write to use it in the crowd"); }
            if (!g) { Env.Warn(still ? "no readable mannequin for a full house; turned figures sit there" : "crowd models are missing; turned figures fill the mall"); g = Bodies.Turn(kind, seed, workshop); } g.SetActive(true); g.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity); foreach (var a in g.GetComponentsInChildren<Animator>(true)) a.enabled = false;
            var m = new CrowdModel(); var hand = still ? null : Phone(g.transform); m.Merge(g, still ? Skin.Mannequin : Skin.Person, seed, hand, out var bones, out var binds, out var head); m.Record(g, bones, binds, seed, still, hand); foreach (var x in m.Materials) { x.SetTexture(BoneTex, m.Bones); x.SetVector(BoneTexSize, new Vector4(1f / m.Bones.width, 1f / m.Bones.height, m.Bones.width, m.Bones.height)); x.SetVector(HeadPivot, new Vector4(head.x, head.y, head.z, m.Near.bounds.max.y)); } foreach (var r in g.GetComponentsInChildren<Renderer>(true)) r.enabled = false; Object.Destroy(g); return m;
        }

        /// <summary>Whoever films or looks at a phone has one: one more bone of the skeleton, no larger than nothing in every other movement. Only the near mesh has it.</summary>
        static Transform Phone(Transform body)
        {
            var src = AssetCatalog.Has<GameObject>("phone") ? AssetCatalog.Get<GameObject>("phone") : null; if (!src) return null; foreach (var f in src.GetComponentsInChildren<MeshFilter>(true)) { var r = f.GetComponent<MeshRenderer>(); if (!r || !r.sharedMaterial || !f.sharedMesh || !f.sharedMesh.isReadable || f.name.Contains("screen")) continue; var o = Object.Instantiate(f.gameObject, body, false); o.name = "Phone"; o.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity); o.transform.localScale = Vector3.one; return o.transform; } return null;
        }

        // All renderers of a model become one mesh in the space of its feet.
        void Merge(GameObject g, Skin skin, int seed, Transform phone, out List<Transform> bones, out List<Matrix4x4> binds, out Vector3 headPivot)
        {
            var map = new RigMap(g.transform); bones = new List<Transform>(); binds = new List<Matrix4x4>(); var index = new Dictionary<Transform, int>(); var v = new List<Vector3>(); var n = new List<Vector3>(); var tan = new List<Vector4>(); var uv = new List<Vector2>(); var col = new List<Color>(); var bi = new List<Vector4>(); var bw = new List<Vector4>(); var main = new List<int>(); var tris = new List<List<int>>(); var mats = new List<Material>(); var root = g.transform.worldToLocalMatrix; var head = map.Has(Bone.Head) ? map[Bone.Head] : null; headPivot = head ? root.MultiplyPoint3x4(head.position) : Vector3.up * 1.5f;
            foreach (var r in g.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var mesh = r.sharedMesh; var rb = r.bones; var bp = mesh.bindposes; var ids = new int[rb.Length]; var onHead = new bool[rb.Length]; for (int i = 0; i < rb.Length; i++) { var t = rb[i]; if (!t) continue; if (!index.TryGetValue(t, out int k)) { index[t] = k = bones.Count; bones.Add(t); binds.Add(t.worldToLocalMatrix * g.transform.localToWorldMatrix); } ids[i] = k; onHead[i] = head && t.IsChildOf(head); }
                var mv = mesh.vertices; var mn = mesh.normals; var mt = mesh.tangents; var mu = mesh.uv; var mc = mesh.colors; var mw = mesh.boneWeights; int start = v.Count; bool plain = mc.Length == 0;
                for (int i = 0; i < mv.Length; i++)
                {
                    var w = mw.Length > i ? mw[i] : new BoneWeight { weight0 = 1 }; int b0 = w.boneIndex0; var to = rb.Length > b0 && rb[b0] ? root * rb[b0].localToWorldMatrix * bp[b0] : Matrix4x4.identity; v.Add(to.MultiplyPoint3x4(mv[i])); n.Add(to.MultiplyVector(mn.Length > i ? mn[i] : Vector3.up).normalized); var tn = mt.Length > i ? mt[i] : new Vector4(1, 0, 0, 1); var td = to.MultiplyVector(tn).normalized; tan.Add(new Vector4(td.x, td.y, td.z, tn.w)); uv.Add(mu.Length > i ? mu[i] : default); col.Add(plain ? Color.white : mc[i]);
                    float s = w.weight0 + w.weight1 + w.weight2; if (s < 1e-4f) { s = 1; w.weight0 = 1; } float hw = (onHead.Length > 0 ? (onHead[w.boneIndex0] ? w.weight0 : 0) + (onHead[w.boneIndex1] ? w.weight1 : 0) + (onHead[w.boneIndex2] ? w.weight2 : 0) : 0) / s; bi.Add(ids.Length == 0 ? default : new Vector4(ids[w.boneIndex0], ids[w.boneIndex1], ids[w.boneIndex2], hw)); bw.Add(new Vector4(w.weight0 / s, w.weight1 / s, w.weight2 / s, 0)); main.Add(ids.Length == 0 ? 0 : ids[b0]);
                }
                var sm = r.sharedMaterials; for (int k = 0; k < mesh.subMeshCount; k++) { var src = k < sm.Length ? sm[k] : null; if (!src) continue; int at = mats.IndexOf(src); if (at < 0) { at = mats.Count; mats.Add(src); tris.Add(new List<int>()); } var t = mesh.GetTriangles(k); foreach (int i in t) tris[at].Add(start + i); }
            }
            int body = v.Count, parts = tris.Count; if (phone)
            {
                var pm = phone.GetComponent<MeshFilter>().sharedMesh; var pv = pm.vertices; var pn = pm.normals; var pu = pm.uv; int k = bones.Count; bones.Add(phone); binds.Add(Matrix4x4.identity); var own = new List<int>();
                for (int i = 0; i < pv.Length; i++) { v.Add(pv[i]); n.Add(pn.Length > i ? pn[i] : Vector3.forward); tan.Add(new Vector4(1, 0, 0, 1)); uv.Add(pu.Length > i ? pu[i] : default); col.Add(Color.white); bi.Add(new Vector4(k, k, k, 0)); bw.Add(new Vector4(1, 0, 0, 0)); main.Add(k); } for (int j = 0; j < pm.subMeshCount; j++) foreach (int i in pm.GetTriangles(j)) own.Add(body + i); mats.Add(phone.GetComponent<MeshRenderer>().sharedMaterial); tris.Add(own);
            }
            Mesh Build(string name, List<int> keep, List<List<int>> t)
            {
                var m = new Mesh { name = name, hideFlags = HideFlags.DontSave, indexFormat = keep.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 }; List<T> Take<T>(List<T> l) { var o = new List<T>(keep.Count); foreach (int i in keep) o.Add(l[i]); return o; }
                m.SetVertices(Take(v)); m.SetNormals(Take(n)); m.SetTangents(Take(tan)); m.SetUVs(0, Take(uv)); m.SetColors(Take(col)); m.SetUVs(2, Take(bi)); m.SetUVs(3, Take(bw)); m.subMeshCount = t.Count; for (int k = 0; k < t.Count; k++) m.SetTriangles(t[k], k); m.RecalculateBounds(); m.UploadMeshData(true); return m;
            }
            var all = new List<int>(v.Count); for (int i = 0; i < v.Count; i++) all.Add(i); Near = Build("crowd", all, tris); var far = new List<int>(); var ft = new List<List<int>>(); foreach (var t in tris.GetRange(0, parts)) { var ov = new List<int>(); var ot = new List<int>(); Decimate.Cluster(v, uv, main, t, .028f, ov, ot); int o = far.Count; far.AddRange(ov); for (int i = 0; i < ot.Count; i++) ot[i] += o; ft.Add(ot); } Far = Build("crowd_far", far, ft);
            Materials = new Material[mats.Count]; for (int i = 0; i < mats.Count; i++) { var d = Dress.Get(mats[i], skin, seed); var c = new Material(People) { name = "crowd_" + d.name, hideFlags = HideFlags.DontSave, enableInstancing = true }; foreach (var t in new[] { "_BaseMap", "_BumpMap", "_MaskMap" }) if (d.HasProperty(t) && c.HasProperty(t) && d.GetTexture(t)) c.SetTexture(t, d.GetTexture(t)); foreach (var t in new[] { "_BaseColor", "_SheenColor", "_WrapColor" }) if (d.HasProperty(t) && c.HasProperty(t)) c.SetColor(t, d.GetColor(t)); foreach (var t in new[] { "_Smoothness", "_Metallic", "_VertexAO", "_Cull" }) if (d.HasProperty(t) && c.HasProperty(t)) c.SetFloat(t, d.GetFloat(t)); Dress.Clip(d, c); Materials[i] = c; }
        }

        void Record(GameObject g, List<Transform> bones, List<Matrix4x4> binds, int seed, bool still, Transform phone)
        {
            var rows = new List<Color>(bones.Count * 3 * 240); var rig = new HumanRig(g.transform, seed, p => new Vector3(p.x, 0, p.z)); var inv = g.transform.worldToLocalMatrix; var origin = g.transform.position; int frames = 0; var held = PhoneInHand.Hold.None; void Row() { if (phone) Hold(rig, phone, held); for (int i = 0; i < bones.Count; i++) { var m = inv * bones[i].localToWorldMatrix * binds[i]; rows.Add(new Color(m.m00, m.m01, m.m02, m.m03)); rows.Add(new Color(m.m10, m.m11, m.m12, m.m13)); rows.Add(new Color(m.m20, m.m21, m.m22, m.m23)); } frames++; }
            void Keep() { Bones = new Texture2D(bones.Count * 3, frames, TextureFormat.RGBAHalf, false, true) { name = "crowd_bones", hideFlags = HideFlags.DontSave, filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp }; Bones.SetPixels(rows.ToArray()); Bones.Apply(false, true); }
            if (still) { void Freeze(CrowdAct a, in BodyPose p) { Clips[(int)a] = new CrowdClip { Start = frames, Count = 1, Length = 1 }; rig.Snap(p, "sit"); Row(); } for (int i = 0; i < SeatedLogic.Sits.Length; i++) Freeze(SeatedLogic.Sits[i], SeatedLogic.Sitting(i)); Freeze(CrowdAct.Stand, Poses.Get("stand")); Keep(); return; }
            void Run(float seconds, Vector3 v = default) { for (float t = 0; t < seconds; t += .05f) rig.Tick(.05f, v); }
            void Clip(CrowdAct a, int n, float length, bool pp) { var c = new CrowdClip { Start = frames, Count = n, Length = length, PingPong = pp }; float step = length / Mathf.Max(1, pp ? n - 1 : n); for (int i = 0; i < n; i++) { Row(); rig.Tick(step, default); } Clips[(int)a] = c; }
            void Pose(CrowdAct a, string pose, int n, float length) { rig.EndGesture(); rig.SetPose(pose, 0); Run(1.6f); held = PhoneInHand.Of(pose, false); Clip(a, n, length, true); held = PhoneInHand.Hold.None; }
            void Gest(CrowdAct a, string pose, string p1, string p2, int n) { rig.SetPose(pose, 0); rig.Gesture(p1, p2, 999f, 1f); Run(1.2f); Clip(a, n, .5f, true); }
            Pose(CrowdAct.Stand, "stand", 18, 5f); Pose(CrowdAct.Phone, "phone_look", 14, 5f); Pose(CrowdAct.Film, "copy_film", 14, 5f); Pose(CrowdAct.Look, "look_up", 12, 4f); Pose(CrowdAct.Point, "point", 10, 3f); Pose(CrowdAct.Sit, "sit", 16, 5f); Pose(CrowdAct.Laugh, "laugh", 12, 1.1f); Gest(CrowdAct.SitLaugh, "sit", "laugh", null, 12); Gest(CrowdAct.Clap, "stand", "clap_open", "clap_shut", 10); Gest(CrowdAct.SitClap, "sit", "clap_open", "clap_shut", 10); Gest(CrowdAct.Cheer, "stand", "cheer", "clap_open", 12); Gest(CrowdAct.SitCheer, "sit", "cheer", "clap_open", 12);
            // A walk is recorded in place over exactly one cycle, and played back by distance, so no foot ever slides.
            rig.EndGesture(); rig.SetPose("stand", 0); var vel = g.transform.forward * 1.25f; for (float t = 0; t < 3f; t += .02f) { g.transform.position += vel * .02f; rig.Tick(.02f, vel); } float cycle = GaitStyle.Human.Cycle(1.25f), until = 0; while (rig.Gait.Clock < .5f && until < 3f) { g.transform.position += vel * .01f; rig.Tick(.01f, vel); until += .01f; } while (rig.Gait.Clock > .5f && until < 6f) { g.transform.position += vel * .01f; rig.Tick(.01f, vel); until += .01f; }
            var w = new CrowdClip { Start = frames, Count = 24, Length = cycle * 1.25f }; for (int i = 0; i < 24; i++) { inv = g.transform.worldToLocalMatrix; Row(); for (int k = 0; k < 4; k++) { g.transform.position += vel * (cycle / 96f); rig.Tick(cycle / 96f, vel); } } Clips[(int)CrowdAct.Walk] = w; g.transform.position = origin;
            Keep();
        }
        static void Hold(HumanRig rig, Transform phone, PhoneInHand.Hold how)
        {
            if (how == PhoneInHand.Hold.None || !rig.Map.Has(Bone.HandR)) { phone.localScale = Vector3.zero; return; } var h = rig.Map[Bone.HandR]; var q = rig.Map.Orientation(Bone.HandR); PhoneInHand.Place(how, h.position, q * rig.Map.HandForward[1], q * rig.Map.HandBack[1], h.position, out var at, out var turn); phone.SetPositionAndRotation(at, turn); phone.localScale = Vector3.one;
        }
    }

    /// <summary>The crowd of a preset: simulation, instance data, draw calls. No GameObject per person.</summary>
    sealed class CrowdStage
    {
        const int MaxPerDraw = 128; static readonly (string id, FigureKind kind, int seed)[] cast = { ("Crowd_A", FigureKind.Man, 0), ("Crowd_B", FigureKind.Woman, 1), ("Crowd_C", FigureKind.Man, 2), ("Crowd_D", FigureKind.Woman, 3), ("Crowd_E", FigureKind.Man, 4), ("Crowd_F", FigureKind.Woman, 5), ("Kid_a", FigureKind.Kid, 6), ("Kid_b", FigureKind.Kid, 7) };
        readonly List<CrowdModel> models = new(); CrowdSim sim; readonly EnemyService svc; string preset = "none"; CrowdFloor floor; Layout floorOf; int exit = -1; float zoneIn; int[] zones; readonly Matrix4x4[] mats = new Matrix4x4[MaxPerDraw]; readonly Vector4[] a = new Vector4[MaxPerDraw], b = new Vector4[MaxPerDraw], c = new Vector4[MaxPerDraw]; MaterialPropertyBlock[] blocks; float voiceIn;
        static readonly int A = Shader.PropertyToID("_CrowdA"), B = Shader.PropertyToID("_CrowdB"), C = Shader.PropertyToID("_CrowdC");
        public string Preset => preset; public CrowdSim Sim => sim; public CrowdStage(EnemyService s) => svc = s;
        public void Destroy() { foreach (var m in models) m.Destroy(); models.Clear(); sim = null; }

        public void Set(string name)
        {
            name = string.IsNullOrEmpty(name) ? "none" : name; if (name == preset && sim != null) return; preset = name; sim = null; if (name == "none") return; if (G.Layout == null) { Env.Warn("no layout; there is no crowd"); return; } Models(); int seed = MannequinActor.Hash(name), q = Env.Quality;
            switch (name)
            {
                case "mall_day": { var f = Floor(); if (f == null) return; sim = new CrowdSim(96, f, seed) { Exit = exit, Hidden = Hidden }; if (G.World != null && G.World.Era == Era.Y1996) sim.Shoppers(q == 0 ? 42 : q == 1 ? 64 : 84, 6, 2, false); else sim.Regulars(q == 0 ? 16 : q == 1 ? 22 : 26, 6, 2, false, Benches(G.Layout), q == 0 ? 3 : 5); break; }
                case "mall_closing": { var f = Floor(); if (f == null) return; sim = new CrowdSim(32, f, seed) { Exit = exit, Hidden = Hidden }; sim.Regulars(9, 6, 2, true); break; }
                case "audience_1996": sim = new CrowdSim(128, null, seed); sim.Audience(Seats.Studio(G.Layout.Rooms.TryGetValue("studio_1996", out var r) ? r.Y : -5f), 6, 0f); sim.Applause = 1f; break;
                default: Env.Warn($"unknown crowd preset '{name}'"); preset = "none"; return;
            }
            zones = new int[sim.Bodies.Length]; zoneIn = 0;
        }
        /// <summary>The rows go dark, and the love goes with them.</summary>
        public void Row(float left) { if (sim == null || preset != "audience_1996") return; sim.Applause = Mathf.Min(sim.Applause, left); if (left < .2f && sim.Applause > 0) sim.Applause = 0; sim.React("hush", null, 1f - left); }
        bool Hidden(Vector3 p) { var me = G.Player; return me == null || Vector3.Distance(me.EyePos, p) > 6f && !me.Sees(p + Vector3.up * 1.2f, .05f) || Vector3.Distance(me.EyePos, p) > 32f; }
        void Models() { if (models.Count > 0) return; var shop = new GameObject("Crowd Workshop"); shop.transform.SetParent(svc.Root, false); foreach (var (id, kind, seed) in cast) models.Add(CrowdModel.Make(id, kind, seed, shop.transform)); Object.Destroy(shop); blocks = new MaterialPropertyBlock[models.Count * 2]; for (int i = 0; i < blocks.Length; i++) blocks[i] = new MaterialPropertyBlock(); }
        CrowdFloor Floor()
        {
            var l = G.Layout; if (floor != null && floorOf == l) return floor; if (!l.Rooms.TryGetValue("concourse_g", out var hall)) { Env.Warn("room 'concourse_g' is missing; there is no crowd"); return null; } l.Rooms.TryGetValue("entrance", out var lobby); var area = hall.XZ; if (lobby != null) area = Rect.MinMaxRect(Mathf.Min(area.xMin, lobby.XZ.xMin), Mathf.Min(area.yMin, lobby.XZ.yMin), Mathf.Max(area.xMax, lobby.XZ.xMax), Mathf.Max(area.yMax, lobby.XZ.yMax));
            var f = new CrowdFloor(area, hall.Y); f.Open(hall.XZ, .55f); if (lobby != null) { f.Open(lobby.XZ, .7f); if (l.Doors.TryGetValue("d_entrance", out var d)) f.Open(new Rect(d.Pos.x - d.W * .5f + .5f, d.Pos.z - 1.2f, d.W - 1f, 2.4f)); }
            foreach (var x in l.Blocks) if (Mathf.Abs(x.Center.y - x.Size.y * .5f - hall.Y) < 1f) f.Block(Flat(x.Center, x.Size), .45f); foreach (var h in l.Holes) if (h.Id == "G") f.Block(Flat(h.Center, h.Size), .5f); foreach (var r in l.Ramps.Values) if (Mathf.Min(r.YMin, r.YMax) < hall.Y + 1f && Mathf.Max(r.YMin, r.YMax) > hall.Y - .5f) f.Block(r.XZ, .5f); foreach (var p in l.Columns) if (Mathf.Abs(p.y - hall.Y) < 1f) f.Block(p, .95f);
            foreach (var p in l.Props) if (p.Solid && Mathf.Abs(p.Pos.y - hall.Y) < 1f && p.Size.sqrMagnitude > .01f) f.Block(p.Pos, Mathf.Max(p.Size.x, p.Size.z) * .5f + .4f); foreach (var id in new[] { "peeky_statue", "info_desk", "bench_w", "bench_e" }) if (l.Has(id)) f.Block(l.Get(id).Pos, id == "peeky_statue" ? 2f : 1.3f);
            foreach (var x in l.Anchors.Values) if (x.Room == "concourse_g" && (x.Id.EndsWith("_door") || x.Id.StartsWith("corridor") || x.Id is "info_desk" or "peeky_selfie" or "photo_booth" or "bench_w" or "bench_e")) f.AddGoal(x.Pos); exit = -1; if (l.Has("spawn_main") && f.AddGoal(l.Has("main_doors") ? l.Get("main_doors").Pos : l.Get("spawn_main").Pos)) exit = f.Goals.Count - 1; if (f.Goals.Count < 2) { Env.Warn("the concourse has no places to go; there is no crowd"); return null; } floor = f; floorOf = l; return f;
        }
        /// <summary>Two places on every bench of the street, but not on the two in the middle: those belong to the story.</summary>
        static List<(Vector3, float)> Benches(Layout l)
        {
            var r = new List<(Vector3, float)>(); foreach (var p in l.Props) { if (p.Type != "bench" || l.RoomAt(p.Pos + Vector3.up * .5f) != "concourse_g" || Story("bench_w") || Story("bench_e")) continue; var turn = Quaternion.Euler(0, p.Yaw, 0); foreach (float side in new[] { -.42f, .42f }) r.Add((p.Pos + turn * new Vector3(side, 0, .08f), p.Yaw)); bool Story(string id) => l.Has(id) && Qx.FlatDist(l.Get(id).Pos, p.Pos) < 1f; } return r;
        }
        static Rect Flat(Vector3 c, Vector3 s) => new(c.x - s.x * .5f, c.z - s.z * .5f, s.x, s.z);
        public void React(string kind, Vector3? at, float strength) { if (sim == null) return; var p = kind == "stare_one" && at == null && G.Player != null ? G.Player.Transform.position : at; if (kind == "look" && at == null && G.Player != null) p = G.Player.Transform.position; sim.React(kind, p, strength); }

        public void Tick(float dt)
        {
            if (sim == null) return; var me = G.Player; bool has = me != null && me.Transform; sim.Tick(dt, has ? me.Transform.position : default, has); zoneIn -= dt; if (zoneIn <= 0) { zoneIn = .7f; for (int i = 0; i < sim.Count; i++) { int z = Env.Zone(sim.Bodies[i].Pos); if (z >= 0) zones[i] = z; } }
            // Steps of the few who are close. The rest is the murmur the audio module plays.
            voiceIn -= dt; if (voiceIn <= 0 && has && preset != "audience_1996") { voiceIn = .47f; int best = -1; float bd = 5.5f; for (int i = 0; i < sim.Count; i++) { ref var x = ref sim.Bodies[i]; if (x.Gone || x.Speed < .5f) continue; float d = Qx.FlatDist(x.Pos, me.Transform.position); if (d < bd) { bd = d; best = i; } } if (best >= 0) Env.Sfx(Env.Step(sim.Bodies[best].Pos), sim.Bodies[best].Pos, .22f, .92f + sim.Bodies[best].Seed * .16f); }
        }
        public void Draw()
        {
            if (sim == null || models.Count == 0 || !SystemInfo.supportsInstancing) return; var cam = G.Player?.Cam; if (!cam) cam = Camera.main; var eye = cam ? cam.transform.position : Vector3.zero; bool shadows = Env.Quality > 0; var bounds = new Bounds(sim.Count > 0 ? sim.Bodies[0].Pos : eye, Vector3.one * 90f);
            for (int m = 0; m < models.Count; m++) for (int lod = 0; lod < 2; lod++)
            {
                int n = 0; for (int i = 0; i < sim.Count && n < MaxPerDraw; i++)
                {
                    ref var x = ref sim.Bodies[i]; if (x.Gone || x.Model != m) continue; float d = (x.Pos - eye).sqrMagnitude; if ((d < 64f ? 0 : 1) != lod) continue; var clip = models[m].Clips[(int)x.Act]; clip.At(x.Clock, out int fa, out int fb, out float t); a[n] = new Vector4(fa, fb, t, zones[i]); b[n] = new Vector4(x.HeadYaw * Mathf.Deg2Rad, x.HeadPitch * Mathf.Deg2Rad, x.Seed, 1 - Qx.Smooth(x.Blend)); if (x.Blend < 1) { models[m].Clips[(int)x.Prev].At(x.PrevClock, out fa, out fb, out t); c[n] = new Vector4(fa, fb, t, 0); } else c[n] = default;
                    mats[n++] = Matrix4x4.TRS(x.Pos, Quaternion.Euler(0, x.Yaw, 0), Vector3.one * Mathf.Lerp(.95f, 1.05f, x.Seed));
                }
                if (n == 0) continue; var block = blocks[m * 2 + lod]; block.SetVectorArray(A, a); block.SetVectorArray(B, b); block.SetVectorArray(C, c); var mesh = lod == 0 ? models[m].Near : models[m].Far; for (int k = 0; k < models[m].Materials.Length && k < mesh.subMeshCount; k++) { var rp = new RenderParams(models[m].Materials[k]) { matProps = block, worldBounds = bounds, layer = Env.LEnemy, receiveShadows = true, shadowCastingMode = shadows || lod == 0 ? ShadowCastingMode.On : ShadowCastingMode.Off }; Graphics.RenderMeshInstanced(rp, mesh, k, mats, n); }
            }
        }
    }
}
