using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;
namespace OneWatching.Chars
{
    /// <summary>
    /// A person: shopper, kid, guard, Zoe. Recorded clips play where they exist, the pose rig carries everything else, and a short blend hides the seam.
    /// Guards and officers are only ever outlines with a torch.
    /// </summary>
    sealed class PersonActor : IPuppet
    {
        readonly EnemyService svc; readonly string kind; readonly GameObject root, model; readonly HumanRig rig; readonly Animator animator; readonly ClipPlayer clips; readonly Walker walk = new(); readonly Renderer[] renderers; readonly CapsuleCollider body; readonly Transform[] bones; readonly Quaternion[] saved; Vector3 savedHip; readonly int seed;
        readonly Shape mouth, wide, blink, smile, sad, fear, pain, cry, up, down; readonly List<Material> own = new(); Light torch; Transform torchAt; Rng rng;
        Transform look; string action, pose, face = "neutral"; float actionLeft, seam = 1f, zoneIn, blinkIn = 2f, blinkT = 1f, talkNow, lookW, stride, speed, fSmile, fSad, fFear, fPain, fCry, pauseLeft, faceYaw, torchClock, stirIn; bool visible = true, moving, talking, clipMode, external, turning; Vector3 goal, last, velocity, lookNow; Vector2 headNow; List<Vector3> route; int leg; float routeSpeed, routePause;
        public string Id { get; } public Transform Transform => root ? root.transform : null; public string PoseName => pose ?? action; public bool Moving => moving; public bool Guarding { get; }
        public bool Visible { get => visible; set { if (visible == value) return; visible = value; model.SetActive(value); body.enabled = value; if (torch) torch.enabled = value; } }

        public PersonActor(EnemyService s, string kind, string id, Vector3 pos, float yaw)
        {
            svc = s; Id = id; this.kind = (kind ?? "").ToLowerInvariant(); seed = MannequinActor.Hash(id + kind); rng = new Rng(seed); Guarding = this.kind is "guard" or "security" or "police" || this.kind.StartsWith("officer"); root = new GameObject("Person " + id) { layer = Env.LEnemy }; root.transform.SetParent(s.Root, false);
            body = root.AddComponent<CapsuleCollider>(); bool kid = Bodies.IsKid(kind); body.radius = .22f; body.height = kid ? 1.25f : 1.72f; body.center = Vector3.up * body.height * .5f; body.isTrigger = this.kind is "zoe" or "danny"; model = Bodies.Person(root.transform, kind, seed); pos = Env.GroundAt(pos); root.transform.SetPositionAndRotation(pos, Quaternion.Euler(0, yaw, 0));
            rig = new HumanRig(model.transform, seed, Env.Ground); animator = model.GetComponentInChildren<Animator>(true); if (animator) { animator.applyRootMotion = false; animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms; animator.enabled = false; if (animator.avatar && animator.avatar.isHuman && AssetCatalog.Has<AnimationClip>("idle_casual")) clips = new ClipPlayer(animator, "Person " + id); }
            renderers = model.GetComponentsInChildren<Renderer>(true); foreach (var r in renderers) { r.gameObject.layer = Env.LEnemy; if (r is SkinnedMeshRenderer k) { var b = k.localBounds; b.Expand(.8f); k.localBounds = b; } } var l = new List<Transform>(); foreach (var t in model.GetComponentsInChildren<Transform>(true)) if (t != model.transform && t.GetComponent<Renderer>() == null) l.Add(t); bones = l.ToArray(); saved = new Quaternion[bones.Length];
            mouth = new Shape(model, "mouth_open"); wide = new Shape(model, "mouth_wide"); blink = new Shape(model, "blink"); smile = new Shape(model, "smile"); sad = new Shape(model, "sad"); fear = new Shape(model, "fear"); pain = new Shape(model, "pain"); cry = new Shape(model, "cry"); up = new Shape(model, "brow_up"); down = new Shape(model, "brow_down"); if (Guarding) Uniform(); walk.Place(pos, yaw); faceYaw = yaw; last = pos; Loco();
        }
        public void Destroy() { clips?.Dispose(); foreach (var m in own) Object.Destroy(m); if (root) Object.Destroy(root); }

        // ------------------------------------------------------------------ the man with the torch
        void Uniform()
        {
            foreach (var r in renderers) { var ms = r.sharedMaterials; for (int i = 0; i < ms.Length; i++) if (ms[i]) { ms[i] = new Material(ms[i]); if (ms[i].HasProperty("_RimOnly")) ms[i].SetFloat("_RimOnly", 1); own.Add(ms[i]); } r.sharedMaterials = ms; }
            var head = rig.Map.Has(Bone.Head) ? rig.Map[Bone.Head] : model.transform; var cap = new GameObject("Cap") { layer = Env.LEnemy }; cap.AddComponent<MeshFilter>().sharedMesh = CapMesh(); var cr = cap.AddComponent<MeshRenderer>(); var m = new Material(Dress.Find("Actor")) { name = "cap" }; m.SetColor("_BaseColor", new Color(.03f, .035f, .05f)); if (m.HasProperty("_RimOnly")) m.SetFloat("_RimOnly", 1); own.Add(m); cr.sharedMaterial = m; float k = rig.Map.Scale;
            cap.transform.SetPositionAndRotation(head.position + model.transform.rotation * new Vector3(0, .176f, .005f) * k, model.transform.rotation); cap.transform.localScale = Vector3.one * k; cap.transform.SetParent(head, true);
            torchAt = new GameObject("Torch").transform; torchAt.SetParent(root.transform, false); torch = torchAt.gameObject.AddComponent<Light>(); torch.type = LightType.Spot; torch.color = new Color(1f, .93f, .80f); torch.range = 16f; torch.spotAngle = 38f; torch.innerSpotAngle = 14f; torch.intensity = 26f; torch.shadows = LightShadows.Soft; torch.shadowStrength = 1f; torch.renderingLayerMask = 1 | 1 << 7; /* the building throws its shadows on a layer of its own */
        }
        static Mesh cap; static Mesh CapMesh()
        {
            if (cap) return cap; var v = new List<Vector3>(); var t = new List<int>(); const int S = 20; float[] y = { 0f, .030f, .044f, .064f, .074f, .076f }, r = { .094f, .096f, .124f, .128f, .07f, .001f }; for (int i = 0; i < y.Length; i++) for (int s = 0; s <= S; s++) { float a = s * 2 * Mathf.PI / S; v.Add(new Vector3(Mathf.Cos(a) * r[i], y[i] + (i >= 2 ? Mathf.Sin(a) * .012f : 0), Mathf.Sin(a) * r[i] * 1.12f)); } for (int i = 0; i + 1 < y.Length; i++) for (int s = 0; s < S; s++) { int a = i * (S + 1) + s, b = a + S + 1; t.AddRange(new[] { a, b, a + 1, a + 1, b, b + 1 }); }
            int o = v.Count; for (int s = 0; s <= 10; s++) { float a = Mathf.Lerp(.35f, Mathf.PI - .35f, s / 10f); var d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); v.Add(new Vector3(d.x * .098f, .008f, d.z * .108f)); v.Add(new Vector3(d.x * .112f, -.014f, d.z * .172f)); } for (int s = 0; s < 10; s++) { int a = o + s * 2; t.AddRange(new[] { a, a + 1, a + 2, a + 1, a + 3, a + 2, a, a + 2, a + 1, a + 1, a + 2, a + 3 }); }
            const int P = 14; for (int side = 0; side < 2; side++) { int n0 = v.Count; for (int s = 0; s <= P; s++) { float a = Mathf.Lerp(-62f, 62f, s / (float)P) * Mathf.Deg2Rad, o = .094f + .058f * Mathf.Cos(a * 1.3f); v.Add(new Vector3(Mathf.Sin(a) * .094f, .004f, Mathf.Cos(a) * .094f * 1.12f)); v.Add(new Vector3(Mathf.Sin(a) * o, -.020f, Mathf.Cos(a) * o * 1.12f)); } for (int s = 0; s < P; s++) { int a = n0 + s * 2; t.AddRange(side == 0 ? new[] { a, a + 1, a + 2, a + 2, a + 1, a + 3 } : new[] { a, a + 2, a + 1, a + 2, a + 3, a + 1 }); } } // the peak, seen from above and from below
            cap = new Mesh { name = "cap", hideFlags = HideFlags.DontSave }; cap.SetVertices(v); cap.SetTriangles(t, 0); cap.SetUVs(0, new List<Vector2>(new Vector2[v.Count])); cap.RecalculateNormals(); cap.RecalculateTangents(); cap.RecalculateBounds(); return cap;
        }
        /// <summary>In the beam, or close in front of his face; never in a hiding place, never when he takes you for a mannequin.</summary>
        public bool CanSeePlayer
        {
            get
            {
                var p = G.Player; if (p == null || !visible || p.Dead || p.IsPosing) return false; var eye = root.transform.position + Vector3.up * 1.62f; if (!p.VisibleFrom(eye)) return false; var from = torchAt ? torchAt.position : eye; var f = torchAt ? torchAt.forward : root.transform.forward;
                var to = p.EyePos - from; float d = to.magnitude; bool beam = d < 13f && Vector3.Angle(f, to) < 21f, near = d < 2.4f && Vector3.Angle(Qx.Flat(root.transform.forward), Qx.Flat(to)) < 70f; if (!Guarding) beam = d < 18f && Vector3.Angle(Qx.Flat(root.transform.forward), Qx.Flat(to)) < 55f; if (p.IsCrouching && d > 8f) beam = false; return (beam || near) && Env.Sight(eye, p.EyePos);
            }
        }

        // ------------------------------------------------------------------ orders
        public void MoveTo(Vector3 p, float speed) { route = null; Go(p, speed); }
        void Go(Vector3 p, float speed) { if (Qx.FlatDist(p, root.transform.position) < .15f) { Stop(); return; } goal = p; this.speed = Mathf.Max(.2f, speed); moving = true; external = false; pose = null; if (action != null) { action = null; actionLeft = 0; } Loco(); }
        void Stop() { moving = false; walk.Halt(); walk.Run.Speed = 0; }
        public void Patrol(IReadOnlyList<Vector3> points, float speed, float pause = 2f) { if (points == null || points.Count == 0) { route = null; Stop(); return; } route = new List<Vector3>(points); routeSpeed = speed; routePause = pause; leg = 0; pauseLeft = 0; Go(route[0], speed); }
        public void Teleport(Vector3 pos, float yaw) { pos = Env.GroundAt(pos); root.transform.SetPositionAndRotation(pos, Quaternion.Euler(0, yaw, 0)); walk.Place(pos, yaw); faceYaw = yaw; last = pos; velocity = Vector3.zero; moving = false; route = null; }
        public void LookAt(Transform t) => look = t; public void Talk(bool on) => talking = on; public void Expression(string name) => face = string.IsNullOrEmpty(name) ? "neutral" : name.ToLowerInvariant();

        // name asked for -> clip that shows it, pose that stands in
        static (string clip, string pose) Known(string n) => n switch
        {
            "idle" => ("idle_casual", "stand"), "crouch" => ("crouch_idle", "copy_crouch"), "crouch_walk" => ("crouch_walk", "copy_crouch"), "film" => ("film_with_phone", "copy_film"), "phone" => ("phone_look", "phone_look"), "repair" => ("repair_kneel", "copy_crouch"), "carry" => (null, "hug"), "fix_curtain" => (null, "close_door"), "lie_front" => (null, "lie_front"), "lie" => (null, "lie"),
            "clap" or "clap_loop" => ("clap_loop", "clap_shut"), "sit" or "sit_idle" => ("sit_idle", "sit"), "window" => ("pose_mannequin_a", "hand_on_hip"), "scared" => ("idle_scared", "stand"), "talk" => ("talk_camera_1", "stand"), "look" => ("look_around", "head_turn"), "hide" => ("hide_curl", "copy_crouch"), "point" => (null, "point"), "cry" => ("crying_sit", "sit"), "laugh" => (null, "laugh"), "hug" => (null, "hug"), _ => (n, n)
        };
        public void Play(string clip, float fade = .25f)
        {
            if (string.IsNullOrEmpty(clip)) return; pose = null; bool was = external; external = !moving; if (clip is "idle" or "walk" or "run" && !was && !moving && clip == "idle") { action = null; Loco(fade); return; }
            var (c, p) = Known(clip); action = clip; actionLeft = float.PositiveInfinity; if (moving && clip is not ("walk" or "run")) Stop();
            if (clips != null && c != null && AssetCatalog.Has<AnimationClip>(c)) { var a = AssetCatalog.Get<AnimationClip>(c); if (!a.isLooping || clip == "wave") actionLeft = Mathf.Max(.1f, a.length * (a.isLooping ? 2f : 1f) - .2f); Mode(true); clips.Play(a, fade, 1f, null, clip is "walk" or "run"); return; }
            Mode(false); switch (clip)
            {
                case "wave": rig.SetPose("stand", fade); rig.Gesture("wave", "wave_low", 3.2f, 1.6f); actionLeft = 3.4f; break; case "clap": case "clap_loop": rig.SetPose("stand", fade); rig.Gesture("clap_open", "clap_shut", 999f, 2.6f); break; case "cheer": case "jump_joy": rig.SetPose("stand", fade); rig.Gesture("cheer", null, 2.6f, 1f); actionLeft = 2.8f; break;
                case "walk": case "run": case "idle": rig.SetPose("stand", fade); break; case "fix_curtain": rig.SetPose(p, .5f); actionLeft = 2.1f; break; default: if (!Poses.Has(p)) Env.Warn($"people have neither a clip nor a pose '{clip}'"); rig.SetPose(p, Mathf.Max(.15f, fade)); break;
            }
        }
        public void SetPose(string name, float blend = 0f)
        {
            if (string.IsNullOrEmpty(name) || name == "idle") { pose = action = null; Loco(blend); return; } pose = name; action = null; external = !moving; var (c, p) = Known(name); if (!Poses.Has(p) && clips != null && c != null && AssetCatalog.Has<AnimationClip>(c)) { Mode(true); clips.Hold(AssetCatalog.Get<AnimationClip>(c), .5f, blend); return; } if (!Poses.Has(p)) Env.Warn($"people have no pose '{name}'"); Mode(false); rig.EndGesture(); rig.SetPose(p, blend);
        }
        void Mode(bool clip) { if (clipMode == clip) return; clipMode = clip; for (int i = 0; i < bones.Length; i++) saved[i] = bones[i].localRotation; if (rig.Map.Has(Bone.Hips)) savedHip = rig.Map[Bone.Hips].localPosition; seam = 0; if (animator) animator.enabled = clip; }
        void Loco(float fade = .25f)
        {
            float v = Qx.Flat(velocity).magnitude; if (action != null || pose != null) return; if (clips == null) { Mode(false); if (rig.Pose != "stand") rig.SetPose("stand", fade); rig.EndGesture(); return; }
            string c = moving ? speed > 3f && AssetCatalog.Has<AnimationClip>("run") ? "run" : "walk" : face is "fear" or "scared" && AssetCatalog.Has<AnimationClip>("idle_scared") ? "idle_scared" : "idle_casual"; Mode(true); clips.Play(AssetCatalog.Get<AnimationClip>(c), fade, moving ? Mathf.Clamp(Mathf.Max(v, .4f) / (c == "run" ? 4.3f : 1.55f), .5f, 1.6f) : 1f, true);
        }

        // ------------------------------------------------------------------ tick
        public void Tick(float dt)
        {
            if (!visible) return; var t = root.transform; if ((t.position - last).sqrMagnitude > .0001f && !moving) { external = true; walk.Place(t.position, t.eulerAngles.y); }
            if (moving)
            {
                walk.Run.Accel = 2.6f; walk.Run.TurnRate = 220f; bool there = walk.Tick(dt, goal, speed, .05f, svc.Doors) || Qx.FlatDist(walk.Run.Pos, goal) < .1f; if (walk.Unreachable) { Env.Warn($"'{Id}' cannot reach {goal}"); there = true; } var p = walk.Run.Pos; var g = Env.GroundAt(p); if (Mathf.Abs(g.y - p.y) < .5f) p.y = Mathf.Lerp(t.position.y, g.y, Qx.K(18f, dt)); t.SetPositionAndRotation(p, Quaternion.Euler(0, walk.Run.Yaw, 0)); faceYaw = walk.Run.Yaw; if ((stirIn -= dt) <= 0) { stirIn = .6f; G.World?.Stir(p, Id); } if (there) { Stop(); pauseLeft = routePause; Loco(.3f); }
            }
            else if (route != null) { pauseLeft -= dt; if (pauseLeft <= 0) { leg = (leg + 1) % route.Count; Go(route[leg], routeSpeed); } }
            else if (look && !external && pose == null) { float y = Qx.YawOf(look.position - t.position), d = Mathf.Abs(Qx.Delta(t.eulerAngles.y, y)); if (d > 50f || turning) { turning = d > 6f; faceYaw = Qx.Turn(t.eulerAngles.y, y, 110f * dt); t.rotation = Quaternion.Euler(0, faceYaw, 0); walk.Run.Yaw = faceYaw; } }
            var v = (t.position - last) / Mathf.Max(dt, 1e-4f); if ((t.position - last).sqrMagnitude > 2f) v = Vector3.zero; velocity = Vector3.Lerp(velocity, v, Qx.K(12f, dt)); last = t.position; float s = Qx.Flat(velocity).magnitude;
            if (action != null && !float.IsPositiveInfinity(actionLeft)) { actionLeft -= dt; if (actionLeft <= 0) { action = null; Loco(.3f); } } if (clipMode && clips != null) { if (moving || action is "walk" or "run" or "crouch_walk") clips.Speed = Mathf.Clamp(s / (action == "run" || moving && speed > 3f ? 4.3f : action == "crouch_walk" ? .95f : 1.55f), .35f, 1.7f); clips.Tick(dt); }
            if (!external && clipMode && moving) { stride += s * dt; if (stride > (s > 3f ? 1.3f : .76f)) { stride = 0; Env.Sfx(Env.Step(t.position), t.position, s > 3f ? .8f : .42f); } }
            zoneIn -= dt; if (zoneIn <= 0) { zoneIn = .5f; int z = Env.Zone(t.position); foreach (var r in renderers) if (r) Env.SetZone(r, z); if (phone) foreach (var r in glass) if (r) Env.SetZone(r, z); }
        }
        public void Animate(float dt)
        {
            if (!visible || dt <= 0) return; var target = look ? look.position : (Vector3?)null; if (target.HasValue && look == G.Player?.Transform) target = G.Player.EyePos;
            if (clipMode) Head(dt, target); else { rig.LookAt = target; rig.Tick(dt, velocity); if (rig.Landed && !external) Env.Sfx(Env.Step(rig.LandedAt), rig.LandedAt, Qx.Flat(velocity).magnitude > 3f ? .8f : .42f); }
            if (seam < 1) { seam = Mathf.Min(1, seam + dt / .28f); float k = Qx.Smooth(seam); for (int i = 0; i < bones.Length; i++) bones[i].localRotation = Quaternion.Slerp(saved[i], bones[i].localRotation, k); if (rig.Map.Has(Bone.Hips)) { var h = rig.Map[Bone.Hips]; h.localPosition = Vector3.Lerp(savedHip, h.localPosition, k); } }
            Face(dt); if (torch) Beam(dt); Phone();
        }
        GameObject phone; bool phoneTried; Renderer[] glass;
        /// <summary>Nobody films with empty hands. The partner in co-op is one of these people as well.</summary>
        void Phone()
        {
            var hold = PhoneInHand.Of(pose ?? action, clipMode); if (!rig.Map.Has(Bone.HandR)) hold = PhoneInHand.Hold.None; if (hold == PhoneInHand.Hold.None) { if (phone && phone.activeSelf) phone.SetActive(false); return; } var hand = rig.Map[Bone.HandR]; var palm = rig.Map.Has(Bone.PropR) ? rig.Map[Bone.PropR] : hand;
            if (!phoneTried) { phoneTried = true; var src = AssetCatalog.Get<GameObject>("phone"); if (!src) { Env.Warn("model 'phone' is missing; people film with empty hands"); return; } phone = Object.Instantiate(src, palm, false); phone.name = "Phone"; foreach (var c in phone.GetComponentsInChildren<Collider>()) Object.Destroy(c); foreach (var t in phone.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = Env.LEnemy; glass = phone.GetComponentsInChildren<Renderer>(true); zoneIn = 0; }
            if (!phone) return; if (!phone.activeSelf) phone.SetActive(true); var q = rig.Map.Orientation(Bone.HandR); PhoneInHand.Place(hold, hand.position, q * rig.Map.HandForward[1], q * rig.Map.HandBack[1], palm.position, out var at, out var turn); phone.transform.SetPositionAndRotation(at, turn);
        }
        void Head(float dt, Vector3? at)
        {
            if (!rig.Map.Has(Bone.Head)) return; var h = rig.Map[Bone.Head]; var m = model.transform; Vector2 w = default; bool can = false; if (at.HasValue) { var d = Quaternion.Inverse(m.rotation) * (at.Value - h.position); w = new Vector2(Mathf.Clamp(-Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg, -32f, 34f), Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg); can = Mathf.Abs(w.y) < 105f; w.y = Mathf.Clamp(w.y, -68f, 68f); }
            lookW = Mathf.MoveTowards(lookW, can ? 1 : 0, dt * 2.2f); if (can) headNow = Vector2.Lerp(headNow, w, Qx.K(6f, dt)); if (lookW <= 0) return; float k = Qx.Smooth(lookW); var q = m.rotation * Qx.Euler(headNow.x * .4f * k, headNow.y * .4f * k, 0) * Quaternion.Inverse(m.rotation); if (rig.Map.Has(Bone.Neck)) { var n = rig.Map[Bone.Neck]; n.rotation = q * n.rotation; } q = m.rotation * Qx.Euler(headNow.x * .6f * k, headNow.y * .6f * k, 0) * Quaternion.Inverse(m.rotation); h.rotation = q * h.rotation;
        }
        void Face(float dt)
        {
            float v = talking ? G.Audio?.VoiceLevel ?? 0 : 0; talkNow = Mathf.Lerp(talkNow, Mathf.Clamp01(v * 2.2f), Qx.K(18f, dt)); if (mouth.Any) { mouth.Set(talkNow * .8f); wide.Set(talkNow * (.25f + .25f * Mathf.Sin(Time.time * 11f))); } else if (rig.Map.Has(Bone.Jaw)) rig.Map.Rotate(Bone.Jaw, Qx.Euler(talkNow * 14f, 0, 0));
            blinkIn -= dt; if (blinkIn <= 0) { blinkIn = rng.Range(1.8f, 5.5f); blinkT = 0; } if (blinkT < 1) { blinkT = Mathf.Min(1, blinkT + dt / .16f); blink.Set(Mathf.Sin(blinkT * Mathf.PI)); }
            float k = Qx.K(5f, dt); fSmile = Mathf.Lerp(fSmile, face is "smile" or "happy" or "laugh" or "joy" ? .85f : face is "tears" ? .45f : 0, k); fSad = Mathf.Lerp(fSad, face is "sad" or "tired" ? .9f : face is "cry" ? cry.Any ? .35f : .9f : face is "tears" ? cry.Any ? .15f : .55f : face is "pain" or "hurt" && !pain.Any ? .8f : 0, k); fPain = Mathf.Lerp(fPain, face is "pain" or "hurt" ? 1f : 0, Qx.K(12f, dt)); fCry = Mathf.Lerp(fCry, face is "cry" ? .95f : face is "tears" ? .7f : 0, Qx.K(2.5f, dt)); pain.Set(fPain); cry.Set(fCry); fFear = Mathf.Lerp(fFear, face is "fear" or "scared" or "panic" ? 1f : face is "surprise" or "awe" ? .5f : 0, k); smile.Set(fSmile); sad.Set(fSad); fear.Set(fFear); up.Set(Mathf.Max(fFear * .6f, fPain * .25f)); down.Set(Mathf.Lerp(0, .8f, face is "angry" ? 1 : 0));
        }
        void Beam(float dt)
        {
            torchClock += dt; var t = root.transform; var aim = look ? (look == G.Player?.Transform ? G.Player.EyePos - Vector3.up * .35f : look.position) - (t.position + Vector3.up * 1.15f) : t.rotation * new Vector3(Mathf.Sin(torchClock * .62f) * .42f, -.16f + Mathf.Sin(torchClock * .41f) * .08f, 1f); lookNow = Vector3.Slerp(lookNow.sqrMagnitude < .01f ? t.forward : lookNow, aim.normalized, Qx.K(4.5f, dt)); torchAt.SetPositionAndRotation(t.position + t.rotation * new Vector3(.24f, 1.16f, .30f), Quaternion.LookRotation(lookNow));
        }
    }

    /// <summary>Little Echo. The doll never moves by itself; it only gets squeezed, and then it says what it heard.</summary>
    sealed class DollActor : IPuppet
    {
        readonly GameObject root; readonly bool worlds; readonly Vector3 size; float squeeze = 1f, talk; bool talking; Transform look; readonly Renderer[] renderers; float zoneIn;
        public string Id { get; } public Transform Transform => root ? root.transform : null; public string PoseName { get; private set; } public bool Moving => false; bool visible = true; public bool Visible { get => visible; set { visible = value; foreach (var r in renderers) if (r) r.enabled = value; } }
        /// <summary>A moving part of the sculpted doll, turned and moved in the doll's own axes.</summary>
        struct Part
        {
            readonly Transform t, model; readonly Quaternion rest, axes; readonly Vector3 at;
            public Part(Transform model, string name) { this.model = model; t = null; foreach (var x in model.GetComponentsInChildren<Transform>(true)) if (x.name == name) { t = x; break; } rest = t ? t.localRotation : Quaternion.identity; axes = t ? Qx.Inv(model.rotation) * t.rotation : Quaternion.identity; at = t ? t.localPosition : Vector3.zero; }
            public void Nod(float deg) { if (t) t.localRotation = rest * (Qx.Inv(axes) * Qx.Axis(Vector3.right, deg) * axes); }
            public void Move(Vector3 v) { if (t) t.localPosition = at + t.parent.InverseTransformVector(model.TransformVector(v)); }
        }
        readonly bool sculpted; readonly Part mouth, lidL, lidR, ring; float lids = 9f, pull = 9f;
        public DollActor(EnemyService s, string kind, string id, Vector3 pos, float yaw)
        {
            Id = id; string type = kind.Contains("loose") ? "echo_doll_loose" : "echo_doll"; GameObject Own() { var o = new GameObject("Doll " + id); o.transform.SetParent(s.Root, false); o.transform.SetPositionAndRotation(pos, Quaternion.Euler(0, yaw, 0)); return o; }
            if (!kind.Contains("box") && AssetCatalog.Has<GameObject>("LittleEcho"))
            {
                root = Own(); var g = Object.Instantiate(AssetCatalog.Get<GameObject>("LittleEcho"), root.transform, false); foreach (var a in g.GetComponentsInChildren<Animator>(true)) a.enabled = false; Dress.Apply(g, Skin.Person, 1);
                var m = root.transform; mouth = new Part(m, "Mouth"); lidL = new Part(m, "EyelidL"); lidR = new Part(m, "EyelidR"); ring = new Part(m, "PullRing"); sculpted = true;
            }
            else
            {
                root = G.World?.SpawnProp(type, pos, yaw, id); worlds = root;
                if (!root) { root = Own(); if (AssetCatalog.Has<GameObject>(type)) { var g = Object.Instantiate(AssetCatalog.Get<GameObject>(type), root.transform, false); Dress.Apply(g, Skin.Person, 1); } else { var g = Bodies.Turn(FigureKind.Kid, 7, root.transform); g.transform.localScale = Vector3.one * .26f; Dress.Apply(g, Skin.Person, 7); Env.Warn("model 'echo_doll' is missing; a small turned figure is used"); } }
            }
            size = root.transform.localScale; renderers = root.GetComponentsInChildren<Renderer>(true);
        }
        public void Play(string clip, float fade = .25f) { if (clip is "squeeze" or "say" or "repeat") { squeeze = lids = pull = 0; Env.Sfx("toy_squeak", root.transform.position); } }
        public void SetPose(string pose, float blend = 0f) => PoseName = pose; public void MoveTo(Vector3 p, float speed) => Teleport(p, root.transform.eulerAngles.y); public void Teleport(Vector3 pos, float yaw) => root.transform.SetPositionAndRotation(pos, Quaternion.Euler(0, yaw, 0)); public void Talk(bool on) { if (on && !talking) lids = 0; talking = on; } /** it has one face */ public void Expression(string name) { }
        /// <summary>It is a doll: it turns to somebody only while nobody looks.</summary>
        public void LookAt(Transform t) => look = t;
        public void Tick(float dt)
        {
            if (!root || !visible) return; squeeze = Mathf.Min(1, squeeze + dt / .7f); talk = Mathf.Lerp(talk, talking ? G.Audio?.VoiceLevel ?? 0 : 0, Qx.K(16f, dt)); if (sculpted) Works(dt); float k = Mathf.Sin(squeeze * Mathf.PI) * Mathf.Exp(-squeeze * 2.2f) * .5f + (sculpted ? 0 : talk * .06f); root.transform.localScale = new Vector3(size.x * (1 + k * .30f), size.y * (1 - k * .34f), size.z * (1 - k * .10f));
            if (look && G.Player != null && G.Player.GazeAngle(root.transform.position) > 75f) root.transform.rotation = Quaternion.Euler(0, Qx.YawOf(look.position - root.transform.position), 0); zoneIn -= dt; if (!worlds && zoneIn <= 0) { zoneIn = .5f; int z = Env.Zone(root.transform.position); foreach (var r in renderers) if (r) Env.SetZone(r, z); }
        }
        /// <summary>What is left of the mechanism: a string that winds back, a jaw on a voice coil, and weighted eyelids. The left one sticks half way.</summary>
        void Works(float dt)
        {
            mouth.Nod(Mathf.Clamp01(talk * 2.2f) * 10f);
            if (pull < 2f) { pull += dt; float o = pull < .28f ? Qx.Smooth(pull / .28f) : 1 - Mathf.Clamp01((pull - .48f) / 1.4f); ring.Move(new Vector3(0, -.012f, -.115f) * o); }
            if (lids < 1.3f) { lids += dt; lidR.Nod(62f * Lid(lids, .10f, .13f, 0, 0)); lidL.Nod(62f * Lid(lids, .16f, .45f, .4f, .25f)); }
        }
        static float Lid(float t, float shut, float open, float stick, float hold) { if (t < shut) return Qx.Smooth(t / shut); t -= shut; if (t < open) return Mathf.Lerp(1, stick, Qx.Smooth(t / open)); t -= open + hold; return stick <= 0 ? 0 : t <= 0 ? stick : stick * (1 - Qx.Smooth(Mathf.Clamp01(t / .2f))); }
        public void Animate(float dt) { }
        public void Destroy() { if (worlds) G.World?.Despawn(Id); else if (root) Object.Destroy(root); }
    }
}
