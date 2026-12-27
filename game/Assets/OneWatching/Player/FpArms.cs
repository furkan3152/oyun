using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using OneWatching.PlayerLogic;
namespace OneWatching
{
    /// <summary>What the hands are asked to do this frame.</summary>
    struct HandsInput { public float Run, Crouch, Film, Peek, PeekSide, Mouth, Chest, Reach, Pose, Struggle, GaitPhase, GaitAmount, Breath, Panic, Phone, Low, Read, Climb, ClimbAt; public bool Torch, Lit, CarryOne, CarryTwo, Dead; public Vector3 ReachAt; public Vector2 LookRate; public Vector3 LocalVel; public float WallAhead; }

    /// <summary>Danny's own arms, reached into view. They lag the head, swing with his steps, and are never not there.</summary>
    sealed class FpArms : IDisposable
    {
        sealed class Arm
        {
            public Transform Upper, Lower, Hand, Prop; public readonly Transform[] F = new Transform[9]; public Quaternion UpperRest, LowerRest, HandRest; public readonly Quaternion[] FRest = new Quaternion[9]; public readonly Transform[] T = new Transform[3]; public readonly Quaternion[] TRest = new Quaternion[3]; public Vector3 HandFwd, HandUp; public float L1, L2; public float Side; public Spring3 Pos; public HandPose Now; public bool Ok; public Vector3 ShoulderCam;
        }
        readonly Transform cam; GameObject model; readonly Arm left = new() { Side = -1f }, right = new() { Side = 1f }; readonly List<Mesh> made = new(); readonly List<SkinnedMeshRenderer> skins = new(); GameObject phone, flash; bool tried, visible; Spring swayX, swayY, tilt; float t; Renderer screen; MaterialPropertyBlock mpb;
        public bool Visible { get => visible; set { visible = value; if (model) model.SetActive(value); } }
        public Transform PropR => right.Prop; public Transform PropL => left.Prop; public bool Ready => right.Ok && left.Ok; public Transform TorchTip { get; private set; }
        /// <summary>Both hands meet here when something large is carried.</summary>
        public Transform Between { get; private set; }
        public FpArms(Transform cam) { this.cam = cam; Between = new GameObject("CarryPoint").transform; Between.SetParent(cam, false); Between.localPosition = new Vector3(0f, -0.23f, 0.46f); }

        public void TryLoad(DannyBody body)
        {
            if (tried || body.Model == null) return; tried = true;
            bool own = AssetCatalog.Has<GameObject>("Danny_FP"); // sleeves and hands made for this view, origin at the eye; without them the arms are cut from the body
            var src = AssetCatalog.Get<GameObject>(own ? "Danny_FP" : "Danny"); if (src == null) return;
            model = UnityEngine.Object.Instantiate(src, cam, false); model.name = "Arms"; model.transform.SetLocalPositionAndRotation(own ? Vector3.zero : new Vector3(0f, -1.55f, -0.05f), Quaternion.identity); foreach (var c in model.GetComponentsInChildren<Collider>()) UnityEngine.Object.Destroy(c); foreach (var a in model.GetComponentsInChildren<Animator>()) UnityEngine.Object.Destroy(a);
            foreach (var r in model.GetComponentsInChildren<Renderer>(true))
            {
                if (!(r is SkinnedMeshRenderer s) || s.sharedMesh == null) { r.enabled = false; continue; }
                if (own) { if (r.name.IndexOf("phone", StringComparison.OrdinalIgnoreCase) >= 0) { r.enabled = false; continue; } } // the phone prop has the live screen
                else { var m = Rig.Cut(s, Rig.IsArm, "arms"); if (m == null) { s.enabled = false; continue; } made.Add(m); s.sharedMesh = m; }
                s.updateWhenOffscreen = true; s.shadowCastingMode = ShadowCastingMode.Off; s.receiveShadows = true; skins.Add(s);
            }
            Setup(left, "Left", "PropL"); Setup(right, "Right", "PropR"); if (skins.Count == 0 || !Ready) { Debug.LogWarning("Player: Danny's arm bones or meshes were not found; first person has no hands."); left.Ok = right.Ok = false; }
            phone = Prop("phone", left); flash = Prop("flashlight", right); TorchTip = new GameObject("TorchTip").transform; TorchTip.SetParent(right.Prop != null ? right.Prop : cam, false);
            Phys.SetLayer(model.transform, Phys.FirstPerson); model.SetActive(visible);
        }
        void Setup(Arm a, string side, string prop)
        {
            var root = model.transform; a.Upper = Rig.Find(root, side + "UpperArm"); a.Lower = Rig.Find(root, side + "LowerArm"); a.Hand = Rig.Find(root, side + "Hand"); a.Prop = Rig.Find(root, prop) ?? a.Hand; if (a.Upper == null || a.Lower == null || a.Hand == null) return;
            a.UpperRest = a.Upper.localRotation; a.LowerRest = a.Lower.localRotation; a.HandRest = a.Hand.localRotation; a.L1 = Vector3.Distance(a.Upper.position, a.Lower.position); a.L2 = Vector3.Distance(a.Lower.position, a.Hand.position); string[] f = { "Index", "Middle", "Ring" }, j = { "Proximal", "Intermediate", "Distal" };
            for (int i = 0; i < 3; i++) for (int k = 0; k < 3; k++) { var b = Rig.Find(root, side + f[i] + j[k]); a.F[i * 3 + k] = b; if (b != null) a.FRest[i * 3 + k] = b.localRotation; }
            for (int k = 0; k < 3; k++) { a.T[k] = Rig.Find(root, side + "Thumb" + j[k]); if (a.T[k] != null) a.TRest[k] = a.T[k].localRotation; }
            // T-pose, palms down: fingers point outwards, the back of the hand is up.
            Vector3 fw = a.F[3] != null ? a.F[3].position - a.Hand.position : a.Hand.position - a.Lower.position; Quaternion inv = Quaternion.Inverse(a.Hand.rotation); a.HandFwd = inv * fw.normalized; a.HandUp = inv * root.up; a.ShoulderCam = new Vector3(a.Side * 0.165f, -0.245f, -0.045f); a.Now = HandPose.Rest; if (a.Side < 0f) a.Now = a.Now.Mirror(); a.Pos.Set(a.Now.Pos); a.Ok = true;
        }
        GameObject Prop(string id, Arm a)
        {
            var src = AssetCatalog.Get<GameObject>(id); if (src == null || a.Prop == null) return null; var g = UnityEngine.Object.Instantiate(src, cam, false); g.name = id; foreach (var c in g.GetComponentsInChildren<Collider>()) UnityEngine.Object.Destroy(c); foreach (var r in g.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.Off; Phys.SetLayer(g.transform, Phys.FirstPerson); g.SetActive(false); return g;
        }
        /// <summary>The live picture on the phone while it films.</summary>
        public void SetPhoneScreen(Texture tex)
        {
            if (phone == null) return; if (screen == null) { foreach (var r in phone.GetComponentsInChildren<Renderer>(true)) if (r.name.IndexOf("screen", StringComparison.OrdinalIgnoreCase) >= 0) screen = r; if (screen == null) return; mpb = new MaterialPropertyBlock(); }
            if (tex == null) { screen.SetPropertyBlock(null); return; } mpb.SetTexture("_BaseMap", tex); mpb.SetTexture("_EmissionMap", tex); mpb.SetColor("_EmissionColor", Color.white * 1.4f); screen.SetPropertyBlock(mpb);
        }

        static HandPose Blend(HandPose a, in HandPose b, float k) => k <= 0f ? a : HandPose.Mix(a, b, Ease.S(k));
        public void Tick(in HandsInput i, float dt)
        {
            if (!visible || !Ready) return; t += dt;
            // one hand at a time from quiet to urgent; later lines win
            float swing = Mathf.Sin(i.GaitPhase * 2f * Mathf.PI); HandPose r = HandPose.Rest, l = HandPose.Rest;
            r = Blend(r, HandPose.Crouch, i.Crouch); l = Blend(l, HandPose.Crouch, i.Crouch);
            r = Blend(r, HandPose.Mix(HandPose.RunFront, HandPose.RunBack, 0.5f + 0.5f * swing), i.Run); l = Blend(l, HandPose.Mix(HandPose.RunFront, HandPose.RunBack, 0.5f - 0.5f * swing), i.Run);
            if (i.Torch) r = Blend(r, HandPose.Torch, 1f - 0.45f * i.Run); if (i.CarryOne) r = HandPose.CarryOne; if (i.CarryTwo) { r = HandPose.CarryTwo; l = HandPose.CarryTwo; } if (i.Low > 0f) { r = HandPose.CarryLow; l = HandPose.CarryLow; } else if (i.Read > 0f && i.CarryOne) r = HandPose.Read;
            r = Blend(r, HandPose.Window, i.Pose); l = Blend(l, HandPose.Window, i.Pose * 0.9f); l = Blend(l, HandPose.Chest, i.Chest);
            if (i.Peek > 0f) { if (i.PeekSide > 0f && !i.Torch) r = Blend(r, HandPose.Corner, i.Peek); else if (i.PeekSide < 0f) l = Blend(l, HandPose.Corner, i.Peek); }
            l = Blend(l, HandPose.PhoneLow, Mathf.Clamp01(Mathf.Max(i.Film, i.Phone) * 2f)); l = Blend(l, HandPose.PhoneUp, i.Film * 2f - 1f); if (i.Film < 0.05f) l = Blend(l, HandPose.Mouth, i.Mouth);
            if (i.Climb > 0f) { float at = Mathf.Repeat(i.ClimbAt * .5f, 1f); r = Blend(r, HandPose.Rung(at), i.Climb); l = Blend(l, HandPose.Rung(at + .5f), i.Climb); }
            if (i.Reach > 0f)
            {
                Vector3 at = cam.InverseTransformPoint(i.ReachAt); at = Vector3.ClampMagnitude(at, 0.52f); bool leftReach = i.Torch || i.CarryOne || at.x < -0.12f; if (i.Film > 0.05f) leftReach = false; var g = HandPose.Reach; if (leftReach) at.x = -at.x; g.Pos = new Vector3(Mathf.Clamp(at.x, -0.08f, 0.26f), Mathf.Clamp(at.y, -0.26f, 0.05f), Mathf.Clamp(at.z - 0.09f, 0.3f, 0.45f)); if (leftReach) l = Blend(l, g, i.Reach); else r = Blend(r, g, i.Reach);
            }
            if (i.Struggle > 0f) { var p = HandPose.Push; p.Pos += new Vector3(Ease.Drift(t * 11f, 1f), Ease.Drift(t * 13f, 2f), Ease.Drift(t * 9f, 3f)) * 0.05f; r = Blend(r, p, i.Struggle); p = HandPose.Push; p.Pos += new Vector3(Ease.Drift(t * 12f, 4f), Ease.Drift(t * 10f, 5f), Ease.Drift(t * 14f, 6f)) * 0.05f; l = Blend(l, p, i.Struggle); }
            if (i.Dead) { r = Blend(r, HandPose.Down, 1f); l = Blend(l, HandPose.Down, 1f); }

            // sway: heavy sleeves follow the head late, breath lifts them, steps shake them
            float sx = swayX.Step(Mathf.Clamp(-i.LookRate.x * 0.00022f - i.LocalVel.x * 0.006f, -0.05f, 0.05f), 2.1f, 0.6f, dt), sy = swayY.Step(Mathf.Clamp(i.LookRate.y * 0.0002f, -0.04f, 0.04f), 2.1f, 0.6f, dt), roll = tilt.Step(Mathf.Clamp(-i.LookRate.x * 0.02f, -7f, 7f), 2f, 0.6f, dt);
            float step = Mathf.Cos(i.GaitPhase * 4f * Mathf.PI) * i.GaitAmount, half = swing * i.GaitAmount; Vector3 off = new(sx + half * 0.007f, sy - step * 0.008f + i.Breath * 0.0035f, -Mathf.Max(0f, 0.55f - i.WallAhead) * 0.42f);
            float shiver = i.Panic * i.Panic * 0.0045f; Place(right, r, off + new Vector3(Ease.Drift(t * 23f, 7f), Ease.Drift(t * 26f, 8f), 0f) * shiver, roll, dt); Place(left, l, off + new Vector3(Ease.Drift(t * 24f, 9f), Ease.Drift(t * 22f, 10f), 0f) * shiver, roll, dt);

            if (flash) { bool on = i.Torch && !i.CarryOne && !i.CarryTwo && i.Climb < .5f; if (flash.activeSelf != on) flash.SetActive(on); if (on) { Vector3 fw = right.Hand.rotation * right.HandFwd; var q = Quaternion.LookRotation(Vector3.Slerp(fw, cam.forward, 0.85f), cam.up); flash.transform.SetPositionAndRotation(right.Prop.position, q); TorchTip.position = right.Prop.position + q * Vector3.forward * 0.14f; } }
            else TorchTip.position = right.Prop.position;
            if (phone) { bool on = i.Film > 0.02f || i.Phone > 0.02f; if (phone.activeSelf != on) phone.SetActive(on); if (on) { Vector3 fingers = left.Hand.rotation * left.HandFwd, back = left.Hand.rotation * left.HandUp; Vector3 face = Vector3.Slerp(-back, (cam.position - left.Prop.position).normalized, 0.75f); phone.transform.SetPositionAndRotation(left.Prop.position + cam.up * -0.01f, Quaternion.LookRotation(face, Vector3.Slerp(fingers, cam.up, 0.8f))); } }
        }
        void Place(Arm a, HandPose want, Vector3 off, float roll, float dt)
        {
            if (a.Side < 0f) want = want.Mirror(); float k = Ease.K(0.055f, dt); Vector3 p = a.Pos.Step(want.Pos + off, 3.4f, 0.78f, dt); a.Now = HandPose.Mix(a.Now, want, k);
            a.Upper.localRotation = a.UpperRest; a.Lower.localRotation = a.LowerRest; a.Hand.localRotation = a.HandRest;
            Vector3 S = cam.TransformPoint(a.ShoulderCam), W = cam.TransformPoint(p); a.Upper.position = S; ArmIk.Solve(S, ref W, a.L1, a.L2, cam.TransformDirection(new Vector3(a.Side * 0.55f, -1f, -0.25f)), out Vector3 E);
            a.Upper.rotation = Quaternion.FromToRotation(a.Lower.position - S, E - S) * a.Upper.rotation; a.Lower.rotation = Quaternion.FromToRotation(a.Hand.position - a.Lower.position, W - a.Lower.position) * a.Lower.rotation;
            Quaternion r = Quaternion.AngleAxis(roll, Vector3.forward); a.Hand.rotation = cam.rotation * r * Quaternion.LookRotation(a.Now.Fingers, a.Now.Back) * Quaternion.Inverse(Quaternion.LookRotation(a.HandFwd, a.HandUp));
            Vector3 fw = a.Hand.rotation * a.HandFwd, up = a.Hand.rotation * a.HandUp, axis = Vector3.Cross(up, fw).normalized;
            for (int i = 0; i < 9; i++) { var b = a.F[i]; if (b == null) continue; b.localRotation = a.FRest[i]; float loose = 1f + (i / 3 - 1) * 0.12f; b.rotation = Quaternion.AngleAxis(a.Now.Curl * loose * (i % 3 == 0 ? 0.8f : 1.05f), axis) * b.rotation; }
            // the thumb folds across the palm, turning about the hand's own length
            for (int i = 0; i < 3; i++) { var b = a.T[i]; if (b == null) continue; b.localRotation = a.TRest[i]; b.rotation = Quaternion.AngleAxis(a.Now.Thumb * (i == 0 ? 0.9f : 0.7f), (axis * 0.45f - fw * a.Side * 0.9f).normalized) * b.rotation; }
        }
        public void Dispose() { foreach (var m in made) if (m) UnityEngine.Object.Destroy(m); }
    }
}
