using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using OneWatching.PlayerLogic;
namespace OneWatching
{
    /// <summary>What the hands are asked to do this frame.</summary>
    struct HandsInput { public float Run, Crouch, Film, Peek, PeekSide, Mouth, Chest, Reach, Pose, Struggle, GaitPhase, GaitAmount, Breath, Panic, Phone, Low, Climb; /** both hands on the ladder as this eye sees them, and how the ladder stands to it */ public HandPose RungL, RungR; public Quaternion Ladder; /** how what he carries sits in his hand, and how high it is */ public Seat Seat; public float High; public bool Torch, Lit, CarryOne, CarryTwo, Dead; public Vector3 ReachAt; public Vector2 LookRate; public Vector3 LocalVel; public float WallAhead; }

    /// <summary>Danny's own arms, reached into view. They lag the head and swing with his steps. Empty, they hang below the picture.</summary>
    sealed class FpArms : IDisposable
    {
        sealed class Arm
        {
            public Transform Upper, Lower, Hand, Prop; public readonly Transform[] F = new Transform[9]; public Quaternion UpperRest, LowerRest, HandRest; public readonly Quaternion[] FRest = new Quaternion[9]; public readonly Transform[] T = new Transform[3]; public readonly Quaternion[] TRest = new Quaternion[3]; public Grasp Grasp; public Vector3 HandFwd, HandUp, ThumbTip; public float L1, L2, Twist; public float Side; public Spring3 Pos; public HandPose Now; public bool Ok; public Vector3 ShoulderCam;
        }
        readonly Transform cam; readonly Camera eye; GameObject model; readonly Arm left = new() { Side = -1f }, right = new() { Side = 1f }; readonly List<Mesh> made = new(); readonly List<SkinnedMeshRenderer> skins = new(); GameObject phone, flash; bool tried, visible; Spring swayX, swayY, tilt; float t; HeldPhone held; MaterialPropertyBlock mpb; bool phoneOut; float reads;
        public bool Visible { get => visible; set { visible = value; if (model) model.SetActive(value); if (!value) OnePhone.Held = false; } }
        public Transform PropR => right.Prop; public Transform PropL => left.Prop; public bool Ready => right.Ok && left.Ok; public Transform TorchTip { get; private set; }
        /// <summary>Both hands meet here when something large is carried.</summary>
        public Transform Between { get; private set; }
        public FpArms(Transform cam) { this.cam = cam; eye = cam.GetComponent<Camera>(); Between = new GameObject("CarryPoint").transform; Between.SetParent(cam, false); Between.localPosition = new Vector3(0f, -0.23f, 0.46f); }

        public void TryLoad(DannyBody body)
        {
            if (tried || body.Model == null) return; tried = true;
            string her = Side.Pick<string>(null, "Zoe_FP"), who = her != null && AssetCatalog.Has<GameObject>(her) ? her : "Danny_FP"; bool own = AssetCatalog.Has<GameObject>(who); // sleeves and hands made for this view, origin at the eye; without them the arms are cut from the body
            var src = AssetCatalog.Get<GameObject>(own ? who : "Danny"); if (src == null) return;
            model = UnityEngine.Object.Instantiate(src, cam, false); model.name = "Arms"; model.transform.SetLocalPositionAndRotation(own ? Vector3.zero : new Vector3(0f, -1.55f, -0.05f), Quaternion.identity); foreach (var c in model.GetComponentsInChildren<Collider>()) UnityEngine.Object.Destroy(c); foreach (var a in model.GetComponentsInChildren<Animator>()) UnityEngine.Object.Destroy(a); Rig.Straighten(model);
            // The eye stands before the open end of the sleeve: where only the outer side is drawn, the wall behind shines through the cloth as a white splinter.
            foreach (var r in model.GetComponentsInChildren<Renderer>(true)) { var ms = r.sharedMaterials; for (int i = 0; i < ms.Length; i++) if (ms[i] && ms[i].HasProperty("_Cull") && ms[i].GetFloat("_Cull") > 0f) ms[i] = new Material(ms[i]) { name = ms[i].name, hideFlags = HideFlags.DontSave, }; foreach (var m in ms) if (m && m.HasProperty("_Cull")) m.SetFloat("_Cull", 0f); r.sharedMaterials = ms; }
            foreach (var r in model.GetComponentsInChildren<Renderer>(true))
            {
                if (!(r is SkinnedMeshRenderer s) || s.sharedMesh == null) { r.enabled = false; continue; }
                if (own) { if (r.name.IndexOf("phone", StringComparison.OrdinalIgnoreCase) >= 0) { r.enabled = false; continue; } } // the phone prop has the live screen
                else { var m = Rig.Cut(s, Rig.IsArm, "arms"); if (m == null) { s.enabled = false; continue; } made.Add(m); s.sharedMesh = m; }
                s.updateWhenOffscreen = true; s.shadowCastingMode = ShadowCastingMode.Off; s.receiveShadows = true; skins.Add(s);
            }
            Setup(left, "Left", "PropL"); Setup(right, "Right", "PropR"); if (skins.Count == 0 || !Ready) { Debug.LogWarning("Player: Danny's arm bones or meshes were not found; first person has no hands."); left.Ok = right.Ok = false; }
            phone = Prop("phone", left); held = new HeldPhone(phone); flash = Prop("flashlight", right); TorchTip = new GameObject("TorchTip").transform; TorchTip.SetParent(right.Prop != null ? right.Prop : cam, false);
            Phys.SetLayer(model.transform, Phys.FirstPerson); model.SetActive(visible);
        }
        void Setup(Arm a, string side, string prop)
        {
            var root = model.transform; a.Upper = Rig.Find(root, side + "UpperArm"); a.Lower = Rig.Find(root, side + "LowerArm"); a.Hand = Rig.Find(root, side + "Hand"); a.Prop = Rig.Find(root, prop) ?? a.Hand; if (a.Upper == null || a.Lower == null || a.Hand == null) return;
            a.UpperRest = a.Upper.localRotation; a.LowerRest = a.Lower.localRotation; a.HandRest = a.Hand.localRotation; a.L1 = Vector3.Distance(a.Upper.position, a.Lower.position); a.L2 = Vector3.Distance(a.Lower.position, a.Hand.position); string[] f = { "Index", "Middle", "Ring" }, j = { "Proximal", "Intermediate", "Distal" };
            for (int i = 0; i < 3; i++) for (int k = 0; k < 3; k++) { var b = Rig.Find(root, side + f[i] + j[k]); a.F[i * 3 + k] = b; if (b != null) a.FRest[i * 3 + k] = b.localRotation; }
            for (int k = 0; k < 3; k++) { a.T[k] = Rig.Find(root, side + "Thumb" + j[k]); if (a.T[k] != null) a.TRest[k] = a.T[k].localRotation; } if (a.T[1] != null && a.T[2] != null) a.ThumbTip = Quaternion.Inverse(a.T[2].rotation) * (a.T[2].position - a.T[1].position).normalized;
            // T-pose, palms down: fingers point outwards, the back of the hand is up.
            Vector3 fw = a.F[3] != null ? a.F[3].position - a.Hand.position : a.Hand.position - a.Lower.position; Quaternion inv = Quaternion.Inverse(a.Hand.rotation); a.HandFwd = inv * fw.normalized; a.HandUp = inv * root.up; a.ShoulderCam = new Vector3(a.Side * 0.165f, -0.245f, -0.045f); a.Now = HandPose.Rest; if (a.Side < 0f) a.Now = a.Now.Mirror(); a.Pos.Set(a.Now.Pos); a.Grasp = Grasp.Loose(Grasp.Of(a.Side)); a.Ok = true;
        }
        GameObject Prop(string id, Arm a)
        {
            var src = AssetCatalog.Get<GameObject>(id); if (src == null || a.Prop == null) return null; var g = UnityEngine.Object.Instantiate(src, cam, false); g.name = id; foreach (var c in g.GetComponentsInChildren<Collider>()) UnityEngine.Object.Destroy(c); foreach (var r in g.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.Off; Phys.SetLayer(g.transform, Phys.FirstPerson); g.SetActive(false); return g;
        }
        /// <summary>The live picture on the phone while it films.</summary>
        public void SetPhoneScreen(Texture tex)
        {
            var glass = held?.Glass; if (glass == null) return; mpb ??= new MaterialPropertyBlock(); bool live = tex != null; if (!live) tex = Texture2D.whiteTexture; /* never its own material: that is the one sheet of all signs of the house. Without a picture it is a screen that has gone dim */ mpb.SetTexture("_BaseMap", tex); mpb.SetTexture("_EmissionMap", tex); mpb.SetColor("_BaseColor", live ? Color.white : new Color(.02f, .022f, .026f)); mpb.SetColor("_EmissionColor", live ? Color.white * 1.4f : new Color(.035f, .045f, .06f)); glass.SetPropertyBlock(mpb);
        }

        static HandPose Blend(HandPose a, in HandPose b, float k) => k <= 0f ? a : HandPose.Mix(a, b, Ease.S(k));
        public void Tick(in HandsInput i, float dt)
        {
            if (!visible || !Ready) return; t += dt;
            // one hand at a time from quiet to urgent; later lines win
            float swing = Mathf.Sin(i.GaitPhase * 2f * Mathf.PI); HandPose r = HandPose.Rest, l = HandPose.Rest;
            r = Blend(r, HandPose.Crouch, i.Crouch); l = Blend(l, HandPose.Crouch, i.Crouch);
            r = Blend(r, HandPose.Mix(HandPose.RunFront, HandPose.RunBack, 0.5f + 0.5f * swing), i.Run); l = Blend(l, HandPose.Mix(HandPose.RunFront, HandPose.RunBack, 0.5f - 0.5f * swing), i.Run);
            if (i.Torch) r = HandPose.TorchRun(r, i.Run); if (i.CarryOne) r = (i.Seat ?? Seat.Palm).Pose(i.High); if (i.CarryTwo) { r = HandPose.CarryTwo; l = HandPose.CarryTwo; } if (i.Low > 0f) { r = HandPose.CarryLow; l = HandPose.CarryLow; }
            r = Blend(r, HandPose.Window, i.Pose); l = Blend(l, HandPose.Window, i.Pose * 0.9f); l = Blend(l, HandPose.Chest, i.Chest);
            if (i.Peek > 0f) { if (i.PeekSide > 0f && !i.Torch) r = Blend(r, HandPose.Corner, i.Peek); else if (i.PeekSide < 0f) l = Blend(l, HandPose.Corner, i.Peek); }
            float reading = Phone(i, ref l, dt); bool holds = phoneOut || i.Film > .05f || reading > .05f; if (!holds) l = Blend(l, HandPose.Mouth, i.Mouth);
            float rungR = Ease.S(i.Climb), rungL = rungR * (1f - reading); if (rungR > 0f) { r = HandPose.Mix(r, i.RungR, rungR); l = HandPose.Mix(l, i.RungL, rungL); } // bound to the ladder, not to the picture
            if (i.Reach > 0f)
            {
                Vector3 at = cam.InverseTransformPoint(i.ReachAt); at = Vector3.ClampMagnitude(at, 0.52f); bool leftReach = i.Torch || i.CarryOne || at.x < -0.12f; if (holds) leftReach = false; var g = HandPose.Reach; if (leftReach) at.x = -at.x; g.Pos = new Vector3(Mathf.Clamp(at.x, -0.08f, 0.26f), Mathf.Clamp(at.y, -0.26f, 0.05f), Mathf.Clamp(at.z - 0.09f, 0.3f, 0.45f)); if (leftReach) l = Blend(l, g, i.Reach); else r = Blend(r, g, i.Reach);
            }
            if (i.Struggle > 0f) { var p = HandPose.Push; p.Pos += new Vector3(Ease.Drift(t * 11f, 1f), Ease.Drift(t * 13f, 2f), Ease.Drift(t * 9f, 3f)) * 0.05f; r = Blend(r, p, i.Struggle); p = HandPose.Push; p.Pos += new Vector3(Ease.Drift(t * 12f, 4f), Ease.Drift(t * 10f, 5f), Ease.Drift(t * 14f, 6f)) * 0.05f; l = Blend(l, p, i.Struggle); }
            if (i.Dead) { r = Blend(r, HandPose.Down, 1f); l = Blend(l, HandPose.Down, 1f); }

            // sway: heavy sleeves follow the head late, breath lifts them, steps shake them
            float sx = swayX.Step(Mathf.Clamp(-i.LookRate.x * 0.00022f - i.LocalVel.x * 0.006f, -0.05f, 0.05f), 2.1f, 0.6f, dt), sy = swayY.Step(Mathf.Clamp(i.LookRate.y * 0.0002f, -0.04f, 0.04f), 2.1f, 0.6f, dt), roll = tilt.Step(Mathf.Clamp(-i.LookRate.x * 0.02f, -7f, 7f), 2f, 0.6f, dt);
            float step = Mathf.Cos(i.GaitPhase * 4f * Mathf.PI) * i.GaitAmount, half = swing * i.GaitAmount; Vector3 off = new(sx + half * 0.007f, sy - step * 0.008f + i.Breath * 0.0035f, -Mathf.Max(0f, 0.55f - i.WallAhead) * 0.42f);
            float shiver = i.Panic * i.Panic * 0.0045f; ladder = i.Ladder; Place(right, r, rungR, rungR, off + new Vector3(Ease.Drift(t * 23f, 7f), Ease.Drift(t * 26f, 8f), 0f) * shiver, roll, dt); Place(left, l, Mathf.Max(reading, rungL), rungL, off + new Vector3(Ease.Drift(t * 24f, 9f), Ease.Drift(t * 22f, 10f), 0f) * shiver, roll, dt);

            if (flash) { bool on = i.Torch && !i.CarryOne && !i.CarryTwo && i.Climb < .5f; if (flash.activeSelf != on) flash.SetActive(on); if (on) { var g = Grasp.Torch; Quaternion h = right.Hand.rotation; Vector3 fw = h * right.HandFwd, up = h * right.HandUp, side = Vector3.Cross(fw, up), at = right.Hand.position + fw * g.At.x + up * g.At.y + side * g.At.z; var q = Quaternion.LookRotation(fw * g.Along.x + up * g.Along.y + side * g.Along.z, -up); flash.transform.SetPositionAndRotation(at, q); TorchTip.position = at + q * Vector3.forward * 0.14f; /* it lies in his palm and goes where the hand goes */ } }
            else TorchTip.position = right.Prop.position;
            if (phone)
            {
                bool on = phoneOut && reads < .05f; if (phone.activeSelf != on) phone.SetActive(on);
                if (on) { PhoneHold.Phone(left.Hand.position, left.Hand.rotation * Quaternion.LookRotation(left.HandFwd, left.HandUp), out var c, out var q); held.Lay(c, q); }
            }
        }
        /// <summary>The left hand and the phone. While the interface draws the phone (he reads, it rings, it looks out of the pocket) the hand is behind that one and nothing else is drawn. Held out, it is the thing itself.</summary>
        /// <returns>how much the hand belongs to the drawn phone</returns>
        float Phone(in HandsInput i, ref HandPose l, float dt)
        {
            float fov = eye != null ? eye.fieldOfView : 47f, aspect = eye != null ? eye.aspect : 16f / 9f, reading = reads = PhoneHold.Belongs(OnePhone.Drawn, OnePhone.Moved.y); bool open = G.UI != null && G.UI.PhoneOpen, calls = OnePhone.Calls, climbs = i.Struggle > .3f || i.Climb > .3f; // on a ladder or in somebody's grip this hand has other work: the phone would wave across the picture
            float lamp = open || calls || climbs ? 0f : i.Phone * (1f - reading), film = calls || climbs ? 0f : i.Film, up = Ease.S(Mathf.InverseLerp(.3f, 1f, film)), hold = Mathf.Max(Mathf.Clamp01(film / .3f), lamp > .02f ? 1f : 0f);
            // it comes out of the pocket below the picture and goes back there; until it is gone the hand stays with it
            bool below = PhoneTop() < -ScreenShape.Reference * .5f; if (open || reading > .5f) phoneOut = false; else if (film > .3f || lamp > .02f) phoneOut |= below || film > .6f || lamp > .6f; else if (below || climbs) phoneOut = false; if (phoneOut) hold = 1f;
            OnePhone.Held = phoneOut || film > .05f || i.CarryTwo || i.Dead || Mathf.Max(Mathf.Max(i.Climb, i.Struggle), Mathf.Max(i.Mouth, i.Chest)) > .3f; // a message waits until this hand is free
            if (hold > 0f)
            {
                Vector2 at = Vector2.Lerp(Vector2.Lerp(PhoneHold.Pocket, PhoneHold.Lamp, Ease.S(lamp)), PhoneHold.Film, up); PhoneHold.Out(at, Mathf.Lerp(-6f, -1.5f, up), fov, out var c, out var q); l = Blend(l, PhoneHold.Hand(c, q), hold);
            }
            if (reading > 0f) { PhoneHold.Read(fov, aspect, OnePhone.Moved, OnePhone.Turned, out var c, out var q); l = HandPose.Mix(l, PhoneHold.Hand(c, q), reading); } return reading;
            // the highest corner of the held phone, in pixels from the middle of the picture
            float PhoneTop()
            {
                PhoneHold.Phone(cam.InverseTransformPoint(left.Hand.position), Quaternion.Inverse(cam.rotation) * left.Hand.rotation * Quaternion.LookRotation(left.HandFwd, left.HandUp), out var c, out var q); float t = -9f, k = ScreenShape.Reference * .5f / Mathf.Tan(fov * .5f * Mathf.Deg2Rad);
                for (int n = 0; n < 4; n++) { var p = c + q * new Vector3((n & 1) == 0 ? -.079f : .079f, (n & 2) == 0 ? -.038f : .038f, 0f); t = Mathf.Max(t, p.y / Mathf.Max(.05f, p.z)); } return t * k;
            }
        }
        /// <param name="fixedTo">1: no delay and no sway, the hand is bound to something the interface draws</param>
        /// <param name="rung">1: the shoulder belongs to a body that faces the ladder, wherever he looks</param>
        Quaternion ladder = Quaternion.identity;
        void Place(Arm a, HandPose want, float fixedTo, float rung, Vector3 off, float roll, float dt)
        {
            if (a.Side < 0f) want = want.Mirror(); float k = Mathf.Lerp(Ease.K(0.055f, dt), 1f, fixedTo); off *= 1f - fixedTo; roll *= 1f - fixedTo; Vector3 p = Vector3.Lerp(a.Pos.Step(want.Pos + off, 3.4f, 0.78f, dt), want.Pos, fixedTo); if (fixedTo > .99f) a.Pos.Set(want.Pos); a.Now = HandPose.Mix(a.Now, want, k); a.Grasp.Toward(want.With ?? Grasp.Of(a.Side), k); // let go, it moves on from where it is
            a.Upper.localRotation = a.UpperRest; a.Lower.localRotation = a.LowerRest; a.Hand.localRotation = a.HandRest;
            Vector3 S = cam.TransformPoint(rung > 0f ? Vector3.Lerp(a.ShoulderCam, ladder * a.ShoulderCam, rung) : a.ShoulderCam), W = cam.TransformPoint(p); a.Upper.position = S; ArmIk.Solve(S, ref W, a.L1, a.L2, cam.TransformDirection(new Vector3(a.Side * (a.Side > 0f ? Mathf.Lerp(0.55f, 1.4f, a.Now.Hold) : 0.55f), -1f, -0.25f)) /* a torch is held with the elbow out */, out Vector3 E);
            a.Upper.rotation = Quaternion.FromToRotation(a.Lower.position - S, E - S) * a.Upper.rotation; a.Lower.rotation = Quaternion.FromToRotation(a.Hand.position - a.Lower.position, W - a.Lower.position) * a.Lower.rotation;
            Quaternion r = Quaternion.AngleAxis(roll, Vector3.forward), turn = cam.rotation * r * Quaternion.LookRotation(a.Now.Fingers, a.Now.Back) * Quaternion.Inverse(Quaternion.LookRotation(a.HandFwd, a.HandUp));
            // the forearm goes half the way with the hand: turned at the wrist alone, skin and cuff would wring
            Vector3 arm = (a.Hand.position - a.Lower.position).normalized; var rel = turn * Quaternion.Inverse(a.Hand.rotation); float twist = 2f * Mathf.Atan2(rel.x * arm.x + rel.y * arm.y + rel.z * arm.z, rel.w) * Mathf.Rad2Deg; a.Twist = a.Twist + Mathf.DeltaAngle(a.Twist, twist); if (Mathf.Abs(a.Twist) > 270f) a.Twist = Mathf.DeltaAngle(0f, a.Twist);
            a.Lower.rotation = Quaternion.AngleAxis(a.Twist * .5f, arm) * a.Lower.rotation; a.Hand.rotation = turn;
            Vector3 fw = a.Hand.rotation * a.HandFwd, up = a.Hand.rotation * a.HandUp, axis = Vector3.Cross(up, fw).normalized;
            float held = a.Now.Hold, fist = held < 1f ? Mathf.Clamp01(a.Now.Fist / (1f - held)) : 0f; var grasp = a.Grasp; Vector3 side = axis * -a.Side; // to the thumb
            for (int i = 0; i < 9; i++)
            {
                var b = a.F[i]; if (b == null) continue; b.localRotation = a.FRest[i]; float loose = 1f + (i / 3 - 1) * 0.12f, bend = Mathf.Lerp(Mathf.Lerp(a.Now.Curl * loose * (i % 3 == 0 ? 0.8f : 1.05f), Grasp.Fist.Bend[i / 3][i % 3], fist), grasp.Bend[i / 3][i % 3], held), fan = Mathf.Lerp(Grasp.Fist.Fan[i / 3] * fist, grasp.Fan[i / 3], held);
                b.rotation = Quaternion.AngleAxis(bend, axis) * b.rotation; if (i % 3 == 0 && fan != 0f) b.rotation = Quaternion.AngleAxis(fan * -a.Side, up) * b.rotation;
            }
            // the thumb folds across the palm, turning about the hand's own length
            for (int i = 0; i < 3; i++)
            {
                var b = a.T[i]; if (b == null) continue; b.localRotation = a.TRest[i]; Quaternion loose = Quaternion.AngleAxis(a.Now.Thumb * (i == 0 ? 0.9f : 0.7f), (axis * 0.45f - fw * a.Side * 0.9f).normalized) * b.rotation;
                loose = Laid(Laid(loose, Grasp.Fist, fist), grasp, held); b.rotation = loose;
                Quaternion Laid(Quaternion was, Grasp g, float much)
                {
                    if (much <= 0f || a.T[1] == null || a.T[2] == null) return was; var t = g.Thumb[i]; Vector3 along = i < 2 ? a.T[i + 1].position - b.position : b.rotation * a.ThumbTip; Vector3 to = fw * t.x + up * t.y + side * t.z; return Quaternion.Slerp(was, Quaternion.AngleAxis(g.Roll * (i == 0 ? .4f : i == 1 ? .6f : 0f), to) * Quaternion.FromToRotation(along, to) * b.rotation, much);
                }
            }
        }
        /// <summary>Where something carried in his right hand is now.</summary>
        public void Put(Seat seat, Bounds box, float scale, out Vector3 at, out Quaternion turn) { Quaternion h = right.Hand.rotation; seat.Put(right.Hand.position, h * right.HandFwd, h * right.HandUp, cam.rotation, box, scale, out at, out turn); }
        /// <summary>Between coats or behind slats they hang closer to his eyes than his hands reach. He holds the phone out through the gap: hand and phone are drawn after what hangs there, or it would lie on top of them.</summary>
        /// <param name="thing">what he carries in his hand; it comes and goes while he is in there</param>
        public void Before(bool hung, GameObject thing)
        {
            if (!hung) thing = null; if (!ReferenceEquals(thing, inHand)) { Late(inHand, false); inHand = thing; Late(thing, true); }
            if (hung == inFront || model == null) return; inFront = hung; foreach (var g in new[] { model, phone, flash }) Late(g, hung);
        }
        void Late(GameObject g, bool hung) { if (g) foreach (var r in g.GetComponentsInChildren<Renderer>(true)) { var ms = r.sharedMaterials; for (int i = 0; i < ms.Length; i++) ms[i] = Swap(ms[i], hung); r.sharedMaterials = ms; } }
        GameObject inHand; bool inFront; readonly Dictionary<Material, Material> late = new(), plain = new();
        Material Swap(Material m, bool hung)
        {
            if (m == null) return null; if (!hung) return plain.TryGetValue(m, out var p) ? p : m; if (plain.ContainsKey(m)) return m;
            if (!late.TryGetValue(m, out var l)) { late[m] = l = new Material(m) { name = m.name, renderQueue = InsideView.InHand, hideFlags = HideFlags.DontSave }; plain[l] = m; } return l;
        }
        public void Dispose() { OnePhone.Held = false; Late(inHand, false); inHand = null; foreach (var m in late.Values) if (m) UnityEngine.Object.Destroy(m); foreach (var m in made) if (m) UnityEngine.Object.Destroy(m); held?.Dispose(); }
    }

    /// <summary>The model of his phone, measured, with a glass for a wide picture: the one of the model is laid out for an upright one.</summary>
    sealed class HeldPhone : IDisposable
    {
        readonly Transform root; readonly Vector3 mid; readonly float size = 1f; Mesh mesh; public Renderer Glass { get; }
        public HeldPhone(GameObject phone)
        {
            if (phone == null) return; root = phone.transform; Renderer old = null; Bounds body = default; bool any = false;
            foreach (var r in phone.GetComponentsInChildren<MeshRenderer>(true)) { bool lit = r.name.IndexOf("screen", StringComparison.OrdinalIgnoreCase) >= 0; var f = r.GetComponent<MeshFilter>(); if (f == null || f.sharedMesh == null) continue; if (lit) { old = r; continue; } var b = Box(r.transform, f.sharedMesh.bounds); if (any) body.Encapsulate(b); else body = b; any = true; }
            if (!any || body.size.y < .05f) return; size = PhoneFrame.Metres / body.size.y; mid = new Vector3(body.center.x, body.center.y, body.max.z); if (old == null) { root.localScale = Vector3.one * size; return; }
            var g = Box(old.transform, old.GetComponent<MeshFilter>().sharedMesh.bounds); root.localScale = Vector3.one * size; float x0 = g.min.x, x1 = g.max.x, y0 = g.min.y, y1 = g.max.y, z = g.max.z + .0002f; mid.z = Mathf.Max(mid.z, z);
            // seen lying: the top of the model is the left end, its -x side the upper edge
            mesh = new Mesh { name = "phone_glass", vertices = new[] { new Vector3(x1, y1, z), new Vector3(x0, y1, z), new Vector3(x0, y0, z), new Vector3(x1, y0, z) }, normals = new[] { Vector3.forward, Vector3.forward, Vector3.forward, Vector3.forward }, uv = new[] { new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(1f, 0f) }, triangles = new[] { 0, 1, 2, 0, 2, 3 } }; mesh.RecalculateBounds();
            var o = new GameObject("glass"); o.transform.SetParent(root, false); o.layer = phone.layer; o.AddComponent<MeshFilter>().sharedMesh = mesh; var m = o.AddComponent<MeshRenderer>(); m.sharedMaterial = old.sharedMaterial; m.shadowCastingMode = ShadowCastingMode.Off; Glass = m; old.enabled = false;
        }
        Bounds Box(Transform t, Bounds b) { Bounds r = default; for (int i = 0; i < 8; i++) { var p = root.InverseTransformPoint(t.TransformPoint(b.center + Vector3.Scale(b.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) / 2 - 1)))); if (i == 0) r = new Bounds(p, Vector3.zero); else r.Encapsulate(p); } return r; }
        /// <summary>Sideways: the middle of the glass here, turned so (x along the phone to the right of who reads it, y its upper edge, z away from him).</summary>
        public void Lay(Vector3 centre, Quaternion turn) { if (root == null) return; var q = turn * PhoneHold.Lying; root.SetPositionAndRotation(centre - q * (mid * size), q); }
        public void Dispose() { if (mesh) UnityEngine.Object.Destroy(mesh); }
    }
}
