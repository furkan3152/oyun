using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Chars
{
    public enum Bone { Root, Hips, Spine, Chest, UpperChest, Neck, Head, Jaw, EyeL, EyeR, ClavL, ClavR, Arm1L, Arm1R, Arm2L, Arm2R, Arm3L, Arm3R, HandL, HandR, Leg1L, Leg1R, Leg2L, Leg2R, FootL, FootR, ToeL, ToeR, PropL, PropR, PropHead, PropBack, Bow, Zip, Count }

    /// <summary>
    /// Finds bones by the names both character generators use and poses them in character axes (x right, y up, z forward),
    /// so poses do not depend on how a rig was built or which rest pose it has.
    /// </summary>
    public sealed class RigMap
    {
        static readonly string[][] names =
        {
            new[] { "root" }, new[] { "hips", "pelvis" }, new[] { "spine_01", "spine" }, new[] { "spine_02", "chest" }, new[] { "upperchest", "chest", "spine_03" }, new[] { "neck" }, new[] { "head" }, new[] { "jaw" }, new[] { "lefteye", "eye_l" }, new[] { "righteye", "eye_r" },
            new[] { "leftshoulder", "clavicle_l" }, new[] { "rightshoulder", "clavicle_r" }, new[] { "leftupperarm", "arm_1_l", "upperarm_l" }, new[] { "rightupperarm", "arm_1_r", "upperarm_r" }, new[] { "leftlowerarm", "arm_2_l", "lowerarm_l", "forearm_l" }, new[] { "rightlowerarm", "arm_2_r", "lowerarm_r", "forearm_r" },
            new[] { "arm_3_l" }, new[] { "arm_3_r" }, new[] { "lefthand", "hand_l" }, new[] { "righthand", "hand_r" }, new[] { "leftupperleg", "leg_1_l", "thigh_l", "upperleg_l" }, new[] { "rightupperleg", "leg_1_r", "thigh_r", "upperleg_r" }, new[] { "leftlowerleg", "leg_2_l", "calf_l", "shin_l", "lowerleg_l" }, new[] { "rightlowerleg", "leg_2_r", "calf_r", "shin_r", "lowerleg_r" },
            new[] { "leftfoot", "foot_l" }, new[] { "rightfoot", "foot_r" }, new[] { "lefttoes", "toe_l", "toes_l" }, new[] { "righttoes", "toe_r", "toes_r" }, new[] { "propl", "sock_hand_l" }, new[] { "propr", "sock_hand_r" }, new[] { "prophead", "sock_camera" }, new[] { "propback" }, new[] { "bow" }, new[] { "zip_pull" },
        };
        static readonly string[] fingers = { "index", "middle", "ring", "pinky" };

        public readonly Transform Model; readonly Transform[] t = new Transform[(int)Bone.Count]; readonly Quaternion[] restLocal = new Quaternion[(int)Bone.Count], restRoot = new Quaternion[(int)Bone.Count]; readonly Vector3[] restPos = new Vector3[(int)Bone.Count];
        struct Finger { public Transform T; public Quaternion Local, Root; public Vector3 Axis; public int Joint; } readonly Finger[][] hand = new Finger[2][];
        public readonly Vector3[] HandForward = { Vector3.left, Vector3.right }, HandBack = { Vector3.up, Vector3.up };
        /// <summary>Size against the shared 1.75 m skeleton (neck base height).</summary>
        public float Scale { get; private set; } = 1f; public readonly float[] ArmLen = new float[2], LegLen = new float[2]; public float AnkleHeight { get; private set; } = .095f;
        public bool Complete { get; }
        public Transform this[Bone b] => t[(int)b]; public bool Has(Bone b) => t[(int)b]; public Vector3 Rest(Bone b) => restPos[(int)b];

        /// <param name="model">the object that faces +Z with its feet at the origin</param>
        public RigMap(Transform model)
        {
            Model = model; var all = model.GetComponentsInChildren<Transform>(true); var map = new Dictionary<string, Transform>(all.Length * 2);
            foreach (var x in all) { string k = x.name.ToLowerInvariant(); int c = k.LastIndexOf(':'); if (c >= 0) k = k.Substring(c + 1); if (!map.ContainsKey(k)) map[k] = x; }
            for (int b = 0; b < names.Length; b++) foreach (var n in names[b]) if (map.TryGetValue(n, out var x) && Array.IndexOf(t, x) < 0) { t[b] = x; break; }
            // The monster rig stops at "chest"; there it is the upper chest and spine_02 is the chest.
            var inv = Qx.Inv(model.rotation);
            for (int b = 0; b < t.Length; b++) if (t[b]) { restLocal[b] = t[b].localRotation; restRoot[b] = inv * t[b].rotation; restPos[b] = model.InverseTransformPoint(t[b].position); }
            for (int s = 0; s < 2; s++)
            {
                Bone a1 = Bone.Arm1L + s, a2 = Bone.Arm2L + s, a3 = Bone.Arm3L + s, h = Bone.HandL + s, l1 = Bone.Leg1L + s, l2 = Bone.Leg2L + s, f = Bone.FootL + s;
                if (Has(a1) && Has(a2) && Has(h)) ArmLen[s] = Vector3.Distance(Rest(a1), Rest(a2)) + (Has(a3) ? Vector3.Distance(Rest(a2), Rest(a3)) + Vector3.Distance(Rest(a3), Rest(h)) : Vector3.Distance(Rest(a2), Rest(h)));
                if (Has(l1) && Has(l2) && Has(f)) LegLen[s] = Vector3.Distance(Rest(l1), Rest(l2)) + Vector3.Distance(Rest(l2), Rest(f));
                Hand(s, map, inv);
            }
            if (Has(Bone.FootL)) AnkleHeight = Rest(Bone.FootL).y;
            if (Has(Bone.Head)) Scale = Mathf.Clamp(Rest(Bone.Head).y / 1.445f, .2f, 2f);
            Complete = Has(Bone.Hips) && Has(Bone.Head) && ArmLen[0] > 0 && ArmLen[1] > 0 && LegLen[0] > 0 && LegLen[1] > 0;
        }

        void Hand(int s, Dictionary<string, Transform> map, Quaternion inv)
        {
            var list = new List<Finger>(16); string side = s == 0 ? "left" : "right", sfx = s == 0 ? "_l" : "_r"; Bone h = Bone.HandL + s; if (!Has(h)) { hand[s] = Array.Empty<Finger>(); return; }
            Transform F(string f, int j) => map.TryGetValue(side + f + (j == 1 ? "proximal" : j == 2 ? "intermediate" : "distal"), out var x) || map.TryGetValue($"{f}_{j}{sfx}", out x) ? x : null;
            Vector3 P(Transform x) => Model.InverseTransformPoint(x.position);
            var mid = F("middle", 1); var idx = F("index", 1); var rng = F("ring", 1); var fwd = mid ? P(mid) - Rest(h) : Rest(h) - Rest(Has(Bone.Arm3L + s) ? Bone.Arm3L + s : Bone.Arm2L + s); if (fwd.sqrMagnitude > 1e-8f) HandForward[s] = fwd.normalized;
            if (idx && rng) { var b = Vector3.Cross(P(idx) - P(rng), HandForward[s]).normalized; if (b.y < 0 || Mathf.Abs(b.y) < .05f && b.x * (s == 0 ? -1 : 1) < 0) b = -b; if (b.sqrMagnitude > .5f) HandBack[s] = b; }
            else { var up = Vector3.up - HandForward[s] * HandForward[s].y; if (up.sqrMagnitude > .01f) HandBack[s] = up.normalized; }
            var axis = Vector3.Cross(HandForward[s], -HandBack[s]).normalized;
            foreach (var f in fingers) for (int j = 1; j <= 3; j++) { var x = F(f, j); if (x) list.Add(new Finger { T = x, Local = x.localRotation, Root = inv * x.rotation, Axis = axis, Joint = j }); }
            hand[s] = list.ToArray();
        }

        /// <summary>Back to the rest pose, limbs included.</summary>
        public void ResetPose() { for (int b = 0; b < t.Length; b++) if (t[b]) t[b].localRotation = restLocal[b]; }
        public void Restore(Bone b) { if (t[(int)b]) t[(int)b].localRotation = restLocal[(int)b]; }
        /// <summary>Rotation relative to the parent, given in character axes.</summary>
        public void Rotate(Bone b, Quaternion a) { int i = (int)b; if (t[i]) t[i].localRotation = restLocal[i] * (Qx.Inv(restRoot[i]) * a * restRoot[i]); }
        /// <summary>World orientation: the bone turns as if the whole character had this rotation in its rest pose.</summary>
        public void Orient(Bone b, Quaternion world) { int i = (int)b; if (t[i]) t[i].rotation = world * restRoot[i]; }
        public Quaternion Orientation(Bone b) { int i = (int)b; return t[i] ? t[i].rotation * Qx.Inv(restRoot[i]) : Model.rotation; }
        public void Place(Bone b, Vector3 modelSpace) { if (t[(int)b]) t[(int)b].position = Model.TransformPoint(modelSpace); }
        static void Aim(Transform bone, Vector3 child, Vector3 want) { var a = child - bone.position; var b = want - bone.position; if (a.sqrMagnitude > 1e-8f && b.sqrMagnitude > 1e-8f) bone.rotation = Qx.FromTo(a, b) * bone.rotation; }

        readonly Vector3[] chain = new Vector3[4]; readonly float[] seg = new float[3];
        /// <summary>Wrist to a world point. Works for two and for three segment arms.</summary>
        public void ReachHand(int s, Vector3 target, Vector3 pole)
        {
            Transform a = t[(int)Bone.Arm1L + s], b = t[(int)Bone.Arm2L + s], c = t[(int)Bone.Arm3L + s], h = t[(int)Bone.HandL + s]; if (!a || !b || !h) return;
            Restore(Bone.Arm1L + s); Restore(Bone.Arm2L + s); Restore(Bone.Arm3L + s); Restore(Bone.HandL + s);
            if (!c) { TwoBone.Solve(a.position, target, pole, Vector3.Distance(a.position, b.position), Vector3.Distance(b.position, h.position), out var j, out var e); Aim(a, b.position, j); Aim(b, h.position, e); return; }
            chain[0] = a.position; seg[0] = Vector3.Distance(a.position, b.position); seg[1] = Vector3.Distance(b.position, c.position); seg[2] = Vector3.Distance(c.position, h.position);
            Chain.Solve(chain, seg, target, pole); Aim(a, b.position, chain[1]); Aim(b, c.position, chain[2]); Aim(c, h.position, chain[3]);
        }
        public void ReachFoot(int s, Vector3 ankle, Vector3 pole)
        {
            Transform a = t[(int)Bone.Leg1L + s], b = t[(int)Bone.Leg2L + s], f = t[(int)Bone.FootL + s]; if (!a || !b || !f) return; Restore(Bone.Leg1L + s); Restore(Bone.Leg2L + s);
            TwoBone.Solve(a.position, ankle, pole, Vector3.Distance(a.position, b.position), Vector3.Distance(b.position, f.position), out var j, out var e); Aim(a, b.position, j); Aim(b, f.position, e);
        }
        /// <summary>Points the hand: where the fingers go and where its back faces, in world space.</summary>
        public void OrientHand(int s, Vector3 forward, Vector3 back) => Orient(Bone.HandL + s, Qx.Look(forward, back) * Qx.Inv(Qx.Look(HandForward[s], HandBack[s])));
        public void Curl(int s, float curl, float spread = 0f)
        {
            var hs = hand[s]; for (int i = 0; i < hs.Length; i++) { ref var f = ref hs[i]; float deg = curl * (f.Joint == 1 ? 62f : f.Joint == 2 ? 84f : 52f) + spread * (i / 3 - 1.5f) * 3f; f.T.localRotation = f.Local * (Qx.Inv(f.Root) * Qx.Axis(f.Axis, deg) * f.Root); }
        }
        /// <summary>Points one finger and folds the others.</summary>
        public void Point(int s) { Curl(s, .85f); var hs = hand[s]; for (int i = 0; i < 3 && i < hs.Length; i++) hs[i].T.localRotation = hs[i].Local; }
    }

    /// <summary>One named blend shape on every mesh of a model.</summary>
    public sealed class Shape
    {
        readonly List<(SkinnedMeshRenderer r, int i)> hits = new(); float last = -1f; public bool Any => hits.Count > 0;
        public Shape(GameObject model, string name) { foreach (var r in model.GetComponentsInChildren<SkinnedMeshRenderer>(true)) { var m = r.sharedMesh; if (!m) continue; for (int i = 0; i < m.blendShapeCount; i++) { var n = m.GetBlendShapeName(i); int d = n.LastIndexOf('.'); if (string.Equals(d >= 0 ? n.Substring(d + 1) : n, name, StringComparison.OrdinalIgnoreCase)) hits.Add((r, i)); } } }
        public void Set(float v01) { v01 = Mathf.Clamp01(v01); if (Mathf.Abs(v01 - last) < .002f) return; last = v01; for (int k = 0; k < hits.Count; k++) hits[k].r.SetBlendShapeWeight(hits[k].i, v01 * 100f); }
    }
}
