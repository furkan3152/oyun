using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using OneWatching.PlayerLogic;
namespace OneWatching
{
    /// <summary>
    /// Danny's visible body. His stance, steps and acts are computed (DannyMotion) and put on the shared skeleton; an animation clip of the same name,
    /// when the catalog has one, is played instead. In first person only what he could see of himself is left; the whole of him is there for the mirrors and for the cameras of the house (Phys.OtherEyes).
    /// </summary>
    sealed class DannyBody : IDisposable
    {
        readonly Transform owner; GameObject model; ClipPlayer clips; bool first, above, hidden, tried, drawn = true, clipOn; float voice;
        struct Skin { public SkinnedMeshRenderer R, /** all of him, for everybody else's eyes */ Whole; public Mesh Full, Torso; } readonly List<Skin> skins = new(); readonly List<Renderer> headParts = new(); Renderer[] all = Array.Empty<Renderer>();
        readonly DannyMotion motion = new(); readonly BodySolver solver = new(); readonly Transform[] bones = new Transform[BodySolver.Count]; readonly Quaternion[] rest = new Quaternion[BodySolver.Count]; bool rigged;
        struct Finger { public Transform T; public Quaternion Rest; public float Bend; public Vector3 Along; } readonly Finger[][] fingers = { Array.Empty<Finger>(), Array.Empty<Finger>() }, thumbs = { Array.Empty<Finger>(), Array.Empty<Finger>() }; float thumbW;
        struct Shape { public SkinnedMeshRenderer R; public int I; } readonly List<Shape>[] face = { new(), new(), new(), new(), new(), new() }; readonly float[] faceNow = { -1f, -1f, -1f, -1f, -1f, -1f }; static readonly string[] faceNames = { "blink", "smile", "mouth_open", "fear", "pain", "cry" };
        GameObject phone; HeldPhone held; bool phoneTried; readonly Transform[] eyes = new Transform[2]; readonly Quaternion[] eyeRest = new Quaternion[2]; Quaternion gaze = Quaternion.identity;
        /** the camera he is looking into, if he is */ public Vector3? Lens;
        public Transform HandR { get; private set; } public Transform HandL { get; private set; } public GameObject Model => model; /** Between both hands when something large is carried. */ public Transform Between { get; }
        /// <summary>The legs belong to the story: no footsteps, and walking does not cancel it.</summary>
        public bool Scripted => motion.Scripted || clipOn; public bool WantsCamera => motion.WantsCamera; /** Danny is the one speaking. */ public bool Speaking;
        /** he must stand out from a street that is lit by its walls only: so many times the light of the room on his edge */ const float Edge = 5f; readonly Dictionary<Material, Material> mine = new();
        public DannyBody(Transform owner) { this.owner = owner; Between = new GameObject("CarryPoint").transform; Between.SetParent(owner, false); Between.localPosition = new Vector3(0f, 1.0f, 0.42f); }

        public void TryLoad()
        {
            if (tried) return; tried = true;
            /* the same bones and the same faces: whoever plays Zoe is Zoe in a mirror */ var src = AssetCatalog.Get<GameObject>(Side.Pick("Danny", AssetCatalog.Has<GameObject>("Zoe") ? "Zoe" : "Danny")); if (src == null) { Debug.LogWarning("Player: model 'Danny' is missing; he has no visible body or hands."); return; }
            model = UnityEngine.Object.Instantiate(src, owner, false); model.name = "Body"; model.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity); Phys.SetLayer(model.transform, Phys.Player);
            foreach (var c in model.GetComponentsInChildren<Collider>()) UnityEngine.Object.Destroy(c); foreach (var a in model.GetComponentsInChildren<Animator>()) a.enabled = false; Rig.Straighten(model);
            var root = model.transform; HandR = Rig.Find(root, "PropR") ?? Rig.Find(root, "RightHand"); HandL = Rig.Find(root, "PropL") ?? Rig.Find(root, "LeftHand"); all = model.GetComponentsInChildren<Renderer>(true);
            foreach (var r in all) { var ms = r.sharedMaterials; for (int i = 0; i < ms.Length; i++) if (ms[i] && ms[i].HasProperty("_RimOnly")) { if (!mine.TryGetValue(ms[i], out var m)) { mine[ms[i]] = m = new Material(ms[i]); m.SetFloat("_RimOnly", -Edge); m.SetFloat("_Cull", 0f); /* his open jacket is seen from inside when he looks down */ } ms[i] = m; } r.sharedMaterials = ms; }
            foreach (var r in all)
            {
                if (r is SkinnedMeshRenderer s && s.sharedMesh != null) { s.updateWhenOffscreen = false; /* the box a body is left out by was measured standing: sitting before the camera or lying down he would lose his body and his shadow */ var box = s.localBounds; box.Expand(3.2f); s.localBounds = box; /* round his neck they hang right before his eyes when he looks up or lies: for him they are not there, for everybody else they are */ bool neck = s.name.IndexOf("headphones", StringComparison.OrdinalIgnoreCase) >= 0; var torso = neck ? null : Rig.Cut(s, n => !Rig.IsArm(n) && !Rig.IsHead(n), "torso"); var whole = torso ? Twin(s) : null; skins.Add(new Skin { R = s, Whole = whole, Full = s.sharedMesh, Torso = torso }); Face(s); if (whole) Face(whole); }
                else if (Rig.Under(r.transform, "Head")) headParts.Add(r);
            }
            var joints = new Vector3[BodySolver.Count]; rigged = true; Quaternion inv = Quaternion.Inverse(root.rotation);
            for (int b = 0; b < bones.Length; b++) { var t = bones[b] = Rig.Find(root, BodySolver.Names[b]); if (t == null) { rigged = false; Debug.LogWarning($"Player: Danny has no bone '{BodySolver.Names[b]}'; his body will not move."); break; } joints[b] = root.InverseTransformPoint(t.position); rest[b] = inv * t.rotation; }
            for (int e = 0; e < 2; e++) { eyes[e] = Rig.Find(root, e == 0 ? "LeftEye" : "RightEye"); if (eyes[e]) eyeRest[e] = eyes[e].localRotation; }
            if (rigged) { solver.SetRest(joints); fingers[0] = Fingers("Left", bones[BodySolver.HandL]); fingers[1] = Fingers("Right", bones[BodySolver.HandR]); thumbs[0] = Thumbs("Left", bones[BodySolver.HandL]); thumbs[1] = Thumbs("Right", bones[BodySolver.HandR]); }
            Apply();
        }
        /// <summary>Same name, same bones, all of the mesh. It hangs on the first one: whoever takes the bag off him takes both.</summary>
        static SkinnedMeshRenderer Twin(SkinnedMeshRenderer s)
        {
            var g = new GameObject(s.name) { layer = Phys.OtherEyes }; var t = g.transform; t.SetParent(s.transform, false);
            var r = g.AddComponent<SkinnedMeshRenderer>(); r.bones = s.bones; r.rootBone = s.rootBone; r.localBounds = s.localBounds; r.sharedMesh = s.sharedMesh; r.sharedMaterials = s.sharedMaterials; r.quality = s.quality; r.updateWhenOffscreen = false; r.shadowCastingMode = ShadowCastingMode.Off; r.enabled = false; return r;
        }
        void Face(SkinnedMeshRenderer s)
        {
            var m = s.sharedMesh; for (int i = 0; i < m.blendShapeCount; i++) { string n = m.GetBlendShapeName(i); n = n.Substring(n.LastIndexOf('.') + 1); int k = Array.IndexOf(faceNames, n); if (k >= 0) face[k].Add(new Shape { R = s, I = i }); }
        }
        static Finger[] Fingers(string side, Transform hand)
        {
            var l = new List<Finger>(); string[] f = { "Index", "Middle", "Ring" }, j = { "Proximal", "Intermediate", "Distal" }; float[] bend = { 62f, 84f, 52f };
            for (int a = 0; a < 3; a++) for (int k = 0; k < 3; k++) { var t = Rig.Find(hand, side + f[a] + j[k]); if (t != null) l.Add(new Finger { T = t, Rest = t.localRotation, Bend = bend[k] * (1f + (a - 1) * 0.1f) }); }
            return l.ToArray();
        }
        /// <summary>The three bones of a thumb, each with the direction it points in its own axes.</summary>
        static Finger[] Thumbs(string side, Transform hand)
        {
            var a = Rig.Find(hand, side + "ThumbProximal"); var b = Rig.Find(hand, side + "ThumbIntermediate"); var c = Rig.Find(hand, side + "ThumbDistal"); if (a == null || b == null || c == null) return Array.Empty<Finger>();
            Finger F(Transform t, Vector3 along) => new() { T = t, Rest = t.localRotation, Along = Quaternion.Inverse(t.rotation) * along.normalized }; return new[] { F(a, b.position - a.position), F(b, c.position - b.position), F(c, c.position - b.position) };
        }

        public void SetFirstPerson(bool on) { first = on; Apply(); }
        GameObject pack; bool packKnown; /** the bag of the model */ public void Pack(bool on) { if (model == null) return; if (!packKnown) { packKnown = true; foreach (var s in skins) if (s.R.name.IndexOf("backpack", StringComparison.OrdinalIgnoreCase) >= 0) pack = s.R.gameObject; } if (pack && pack.activeSelf != on) pack.SetActive(on); }
        // whole twins where there are some: in first person the mesh he wears himself has no sleeves
        readonly BackMark back = new(); readonly List<SkinnedMeshRenderer> cloth = new(); public void Marked(bool on, bool bag, bool upright) { if (model == null) return; if (cloth.Count == 0) foreach (var s in skins) cloth.Add(s.Whole ? s.Whole : s.R); back.Tick(on, bag, upright, owner, model.transform, cloth, first ? Phys.OtherEyes : Phys.Player); }
        /** he is in the picture */ public bool Drawn => drawn;
        public void SetHidden(bool on) { if (hidden == on) return; hidden = on; Apply(); }
        void Apply()
        {
            if (model == null) return; bool show = !hidden; if (show != drawn) { drawn = show; foreach (var r in all) if (r) r.enabled = show; }
            foreach (var s in skins) { var m = first && s.Torso != null ? s.Torso : s.Full; if (s.R.sharedMesh != m) s.R.sharedMesh = m; s.R.shadowCastingMode = first ? ShadowCastingMode.Off : ShadowCastingMode.On; s.R.enabled = show && !(first && above && s.Torso); /* one sees oneself when one looks down, and crouching only far down. Else collar, straps and a bent chest hang before the eyes as great brown arches */ s.R.gameObject.layer = !first ? Phys.Player : s.Torso ? Phys.FirstPerson : Phys.OtherEyes; if (s.Whole) s.Whole.enabled = show && first; }
            foreach (var r in headParts) if (r) { r.enabled = show; r.gameObject.layer = first ? Phys.OtherEyes : Phys.Player; r.shadowCastingMode = first ? ShadowCastingMode.Off : ShadowCastingMode.On; } for (int i = 0; i < faceNow.Length; i++) faceNow[i] = -1f;
            // In first person the body stands a little behind the eyes, or looking down would show the inside of a collar.
            model.transform.localPosition = first ? new Vector3(0f, 0f, -0.16f) : Vector3.zero;
        }

        public void Play(string clip, float fade)
        {
            if (string.IsNullOrEmpty(clip) || clip == "idle" || clip == "walk") { Stop(fade); return; }
            var c = AssetCatalog.Get<AnimationClip>("Danny@" + clip) ?? AssetCatalog.Get<AnimationClip>("danny_" + clip);
            var act = DannyActs.Get(clip); if (c == null && act is { StandIn: true }) c = AssetCatalog.Get<AnimationClip>(clip); if (c == null && act is { FaceOnly: true }) { motion.Play(clip, fade); return; } // a grimace leaves the hands where they are
            if (c == null) { EndClip(); if (motion.Play(clip, fade)) return; c = AssetCatalog.Get<AnimationClip>(clip); } // last, the clips everybody shares
            if (c != null && model != null) { motion.Stop(fade); motion.Wear(clip); clips ??= NewClips(); clips.Animator.enabled = true; clipOn = true; films = clip == "film_with_phone"; bool loops = c.isLooping; clips.Play(c, clips.Current == null ? 0f : fade, 1f, null, false, true, loops ? null : EndClip); return; }
            if (unknown.Add(clip)) Debug.LogWarning($"Player: Danny has no act or clip '{clip}'.");
        }
        readonly HashSet<string> unknown = new();
        ClipPlayer NewClips() { var an = model.GetComponentInChildren<Animator>(true); if (an == null) an = model.AddComponent<Animator>(); return new ClipPlayer(an, "Danny"); }
        void EndClip() { if (!clipOn) return; clipOn = false; motion.Wear(null); clips.Animator.enabled = false; }
        public void Stop(float fade = 0.25f) { EndClip(); motion.Stop(fade); }

        public void Tick(BodyInput i, float dt)
        {
            if (model == null) return; if (first) { float y = G.Player?.Cam ? G.Player.Cam.transform.forward.y : 0f; float from = Mathf.Lerp(-.16f, -.74f, i.Crouch); float off = 0f; if (G.Player?.Cam) off = Vector3.Angle(Vector3.ProjectOnPlane(G.Player.Cam.transform.forward, Vector3.up), Vector3.ProjectOnPlane(model.transform.forward, Vector3.up)); bool turned = off > (above ? 34f : 42f); /* over his shoulder he would look into his own collar and sleeve */ if (above ? y < from - .05f && !turned : y > from + .03f || turned) { above = !above; Apply(); } } if (clipOn) clips.Tick(dt); bool clip = clipOn; // a clip moves the bones; eyes, mouth and what he feels go on
            voice = Ease.To(voice, Speaking && G.Audio != null ? Mathf.Clamp01(G.Audio.VoiceLevel) : 0f, 0.03f, dt); i.Voice = voice; var f = motion.Tick(i, dt); if (!rigged) return;
            Set(0, Mathf.Max(motion.Blink, Lids * (1f - i.Panic))); Set(1, motion.Smile); Set(2, Mathf.Max(voice * 0.8f, motion.Face.w)); Set(3, Mathf.Max(Mathf.InverseLerp(0.45f, 0.95f, i.Panic), motion.Face.z)); Set(4, motion.Face.x); Set(5, motion.Face.y); if (clip) { InHand(films, false); return; }
            solver.Solve(f); var root = model.transform; Quaternion q = root.rotation; bones[0].position = root.TransformPoint(solver.Pos[0]);
            for (int b = 0; b < bones.Length; b++) bones[b].rotation = q * solver.Rot[b] * rest[b];
            Eyes(dt);
            Curl(0, bones[BodySolver.HandL].rotation * Quaternion.Inverse(rest[BodySolver.HandL]), f.CurlL); Curl(1, bones[BodySolver.HandR].rotation * Quaternion.Inverse(rest[BodySolver.HandR]), f.CurlR); Thumbs(dt);
            InHand(motion.Phone, motion.Upright);
        }
        bool films; /// <summary>The phone as long as a movement needs one, drawn or recorded.</summary>
        void InHand(bool want, bool upright)
        {
            if (want && !phoneTried) { phoneTried = true; var src = AssetCatalog.Get<GameObject>("phone"); if (src != null) { phone = UnityEngine.Object.Instantiate(src, HandR, false); phone.name = "Phone"; foreach (var c in phone.GetComponentsInChildren<Collider>()) UnityEngine.Object.Destroy(c); Phys.SetLayer(phone.transform, Phys.Player); held = new HeldPhone(phone); } }
            if (phone) { bool on = want && drawn && !first; if (phone.activeSelf != on) phone.SetActive(on); if (on) { Quaternion h = bones[BodySolver.HandR].rotation * Quaternion.Inverse(rest[BodySolver.HandR]); if (upright) phone.transform.SetPositionAndRotation(HandR.position, Quaternion.LookRotation(h * Vector3.down, h * Vector3.right)); else { PhoneHold.PhoneAtTheEnd(bones[BodySolver.HandR].position, h * Quaternion.LookRotation(Vector3.right, Vector3.up), out var c, out var t); held.Lay(c, t); } } }
        }
        /// <summary>A tired man's lids: open all the way he would stare.</summary>
        const float Lids = .16f;
        // The head never points at the lens exactly; the eyes do the rest, and only as far as eyes go.
        void Eyes(float dt)
        {
            if (!eyes[0] || !eyes[1]) return; Quaternion head = bones[BodySolver.Head].rotation * Quaternion.Inverse(rest[BodySolver.Head]), want = Quaternion.identity;
            if (Lens is { } at && !motion.Phone) { var to = Quaternion.Inverse(head) * (at - (eyes[0].position + eyes[1].position) * .5f); if (Vector3.Angle(Vector3.forward, to) < 40f) want = Quaternion.RotateTowards(Quaternion.identity, Quaternion.LookRotation(to), 20f); }
            gaze = Quaternion.Slerp(gaze, want, 1f - Mathf.Exp(-dt * 18f)); for (int e = 0; e < 2; e++) { eyes[e].localRotation = eyeRest[e]; eyes[e].rotation = head * gaze * Quaternion.Inverse(head) * eyes[e].rotation; }
        }
        // T-pose, palms down: a finger bends from pointing outwards towards the floor.
        void Curl(int side, Quaternion hand, float curl) { Vector3 axis = hand * new Vector3(0f, 0f, side == 0 ? 1f : -1f); var l = fingers[side]; for (int i = 0; i < l.Length; i++) { l[i].T.localRotation = l[i].Rest; l[i].T.rotation = Quaternion.AngleAxis(curl * l[i].Bend, axis) * l[i].T.rotation; } }
        // holding the phone by its ends the thumbs come round to the glass; otherwise they rest as modelled
        void Thumbs(float dt)
        {
            float was = thumbW; thumbW = Mathf.MoveTowards(thumbW, motion.Phone && !motion.Upright ? 1f : 0f, dt * 4f); if (thumbW <= 0f && was <= 0f) return; Quaternion h = bones[BodySolver.HandR].rotation * Quaternion.Inverse(rest[BodySolver.HandR]); PhoneHold.PhoneAtTheEnd(Vector3.zero, h * Quaternion.LookRotation(Vector3.right, Vector3.up), out _, out var turn);
            for (int s = 0; s < 2; s++) { var l = thumbs[s]; for (int i = 0; i < l.Length; i++) { var t = l[i].T; t.localRotation = l[i].Rest; var q = t.rotation; t.rotation = Quaternion.Slerp(q, Quaternion.FromToRotation(q * l[i].Along, PhoneHold.ThumbAtTheEnd(i, s == 0, turn)) * q, thumbW); } }
        }
        void Set(int k, float v) { v = Mathf.Clamp01(v); if (Mathf.Abs(v - faceNow[k]) < 0.004f) return; faceNow[k] = v; foreach (var s in face[k]) s.R.SetBlendShapeWeight(s.I, v * 100f); }
        public void Dispose() { back.Dispose(); held?.Dispose(); clips?.Dispose(); foreach (var s in skins) if (s.Torso) UnityEngine.Object.Destroy(s.Torso); if (model) UnityEngine.Object.Destroy(model); foreach (var m in mine.Values) UnityEngine.Object.Destroy(m); mine.Clear(); }
    }

    /// <summary>Small helpers for the shared humanoid skeleton (Hips, LeftUpperArm, LeftHand, LeftIndexProximal, PropL ...).</summary>
    static class Rig
    {
        /// <summary>Puts a fresh copy into the pose its mesh was bound in: arms out, palms down, every finger straight. A model comes out of the import standing in the first frame of one of its clips, with bent fingers, and whatever measures its rest there bends them twice.</summary>
        public static void Straighten(GameObject model)
        {
            var at = new Dictionary<Transform, Matrix4x4>(); foreach (var s in model.GetComponentsInChildren<SkinnedMeshRenderer>(true)) { if (s.sharedMesh == null) continue; var b = s.bones; var bind = s.sharedMesh.bindposes; var m = s.transform.localToWorldMatrix; for (int i = 0; i < b.Length && i < bind.Length; i++) if (b[i] && !at.ContainsKey(b[i])) at[b[i]] = m * bind[i].inverse; }
            Down(model.transform); void Down(Transform t) { if (at.TryGetValue(t, out var m)) t.SetPositionAndRotation(m.GetColumn(3), m.rotation); for (int i = 0; i < t.childCount; i++) Down(t.GetChild(i)); }
        }
        public static Transform Find(Transform t, string name) { if (t.name == name) return t; for (int i = 0; i < t.childCount; i++) { var f = Find(t.GetChild(i), name); if (f != null) return f; } return null; }
        public static bool Under(Transform t, string name) { for (; t != null; t = t.parent) if (t.name == name) return true; return false; }
        public static bool IsArm(string n) => n.EndsWith("Arm", StringComparison.Ordinal) || n.EndsWith("Hand", StringComparison.Ordinal) || n.Contains("Thumb") || n.Contains("Index") || n.Contains("Middle") || n.Contains("Ring") || n.Contains("Little");
        public static bool IsHead(string n) => n == "Head" || n == "Neck" || n == "Jaw" || n == "LeftEye" || n == "RightEye" || n == "PropHead";
        /// <summary>A copy of the mesh with only the triangles whose bones pass the test. Null when the mesh cannot be read or nothing is left.</summary>
        public static Mesh Cut(SkinnedMeshRenderer s, Func<string, bool> keep, string tag)
        {
            var src = s.sharedMesh; if (!src.isReadable) { Debug.LogWarning($"Player: mesh '{src.name}' needs Read/Write enabled to show Danny's own hands."); return null; }
            var bones = s.bones; var ok = new bool[bones.Length]; for (int i = 0; i < ok.Length; i++) ok[i] = bones[i] != null && keep(bones[i].name);
            var per = src.GetBonesPerVertex(); var w = src.GetAllBoneWeights(); if (per.Length == 0) return null; var good = new bool[per.Length]; int at = 0;
            for (int v = 0; v < per.Length; v++) { float sum = 0f; for (int k = 0; k < per[v]; k++) { var b = w[at + k]; if (b.boneIndex < ok.Length && ok[b.boneIndex]) sum += b.weight; } at += per[v]; good[v] = sum > 0.5f; }
            var m = UnityEngine.Object.Instantiate(src); m.name = src.name + "_" + tag; var tri = new List<int>(); var cut = new List<int>(); bool any = false;
            for (int sub = 0; sub < src.subMeshCount; sub++) { src.GetTriangles(tri, sub); cut.Clear(); for (int i = 0; i + 2 < tri.Count; i += 3) if (good[tri[i]] && good[tri[i + 1]] && good[tri[i + 2]]) { cut.Add(tri[i]); cut.Add(tri[i + 1]); cut.Add(tri[i + 2]); } any |= cut.Count > 0; m.SetTriangles(cut, sub, false); }
            if (!any) { UnityEngine.Object.Destroy(m); return null; } return m;
        }
    }
}
