using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    /// <summary>
    /// The one who works with his hands has to put them somewhere exactly. This runs after everybody has been posed for the frame (Danny at -100, Peeky and the figures at 100)
    /// and takes single arms the rest of the way: wrist to a point, fingers in a direction, back of the hand to a side. What is held in a hand goes along with it.
    /// </summary>
    [DefaultExecutionOrder(150)]
    sealed class DeathHands : MonoBehaviour
    {
        readonly List<Limb> all = new(8); /** once a frame, when every hand is where it will be drawn: threads and tapes */ public Action After;
        public Limb Add(Transform model, bool right, Transform rest, bool stands = false) { var l = new Limb(model, right, rest, stands); if (l.Ok) all.Add(l); return l; }
        void LateUpdate() { float dt = Time.deltaTime; for (int i = 0; i < all.Count; i++) all[i].Solve(dt); After?.Invoke(); }
    }

    /// <summary>One arm, two bones or three, of him, of Danny or of a figure.</summary>
    sealed class Limb
    {
        struct Finger { public Transform T; public Quaternion Local, Root; public float Degrees; public bool Outer; }
        static readonly string[] Names = { "index", "middle", "ring", "pinky", "little" }, Parts = { "proximal", "intermediate", "distal" }; static readonly float[] Bend = { 62f, 84f, 52f };
        readonly Transform[] j; readonly float[] seg; readonly Vector3[] p; readonly Quaternion[] own; readonly Finger[] fingers; readonly Quaternion grip; readonly Vector3 axis; readonly bool stands; readonly Transform shoulderOf, nib, knuckle; readonly float side; readonly int last;
        readonly bool found; /** the body can be taken away while the scene runs: then it has no hands any more, and the scene goes on */ public bool Ok => found && j[0] && j[last - 1] && j[last]; /** wrist to the tips of the straight fingers */ public float Length { get; } public Transform Hand => j[last]; public Transform Fore => j[last - 1];
        // what the scene wants, in the world
        public Vector3 Pos, Fwd = Vector3.forward, Back = Vector3.up; /** the elbow goes this way; zero = where it goes by itself */ public Vector3 Pole; public float Curl = .15f, /** the ring finger and the small one at least this much: two fingers under a chin */ Folded, Weight; /** seconds he is behind */ public float Lag = .08f, /** centimetres of life */ Tremor = .15f;
        Vector3 pos, fwd, back; float curl, w, t; readonly float seed; struct Carried { public Transform T; public Vector3 At; public Quaternion Turn; } readonly List<Carried> holds = new(2);

        /// <param name="rest">the same model as it lies in the project. Only for bones the skin does not know, see RestPose</param>
        /// <param name="stands">nobody else poses it, so it remembers its own pose</param>
        public Limb(Transform model, bool right, Transform rest, bool stands)
        {
            this.stands = stands; shoulderOf = model; side = right ? 1f : -1f; seed = right ? 3.7f : 11.3f; j = Array.Empty<Transform>(); if (!model) return; var live = Map(model); string s = right ? "right" : "left", x = right ? "_r" : "_l";
            Transform B(Dictionary<string, Transform> m, params string[] names) { foreach (var n in names) if (m.TryGetValue(n, out var b)) return b; return null; }
            var chain = new List<Transform>(4); foreach (var b in new[] { B(live, s + "upperarm", "arm_1" + x), B(live, s + "lowerarm", "arm_2" + x), B(live, "arm_3" + x), B(live, s + "hand", "hand" + x) }) if (b) chain.Add(b); if (chain.Count < 3) return;
            j = chain.ToArray(); last = j.Length - 1; seg = new float[last]; for (int i = 0; i < last; i++) seg[i] = Mathf.Max(.01f, Vector3.Distance(j[i].position, j[i + 1].position)); p = new Vector3[j.Length]; own = new Quaternion[j.Length]; for (int i = 0; i < j.Length; i++) own[i] = j[i].localRotation;
            // the hand as it was made: which way the fingers go, where its back is. Read from the rest pose, so it does not matter how the bones lie
            var pose = new RestPose(model, rest); Vector3 P(Transform b) => pose.At(b, out var q, out _) ? q : Vector3.zero; Quaternion R(Transform b) => pose.At(b, out _, out var q) ? q : Quaternion.identity; Transform F(string f, int k) => B(live, s + f + Parts[k], $"{f}_{k + 1}{x}");
            var hand = j[last]; var mid = F("middle", 0); var idx = F("index", 0); var rng = F("ring", 0); Vector3 f0 = mid ? P(mid) - P(hand) : P(hand) - P(j[last - 1]); f0 = f0.sqrMagnitude > 1e-9f ? f0.normalized : new Vector3(side, 0f, 0f); var b0 = Vector3.up - f0 * f0.y;
            if (idx && rng) { var c = Vector3.Cross(P(idx) - P(rng), f0).normalized; if (c.y < 0f || Mathf.Abs(c.y) < .05f && c.x * side < 0f) c = -c; if (c.sqrMagnitude > .5f) b0 = c; } if (b0.sqrMagnitude < .01f) b0 = Vector3.up; b0 = Vector3.ProjectOnPlane(b0, f0).normalized;
            grip = Quaternion.Inverse(Quaternion.LookRotation(f0, b0)) * R(hand); axis = Vector3.Cross(f0, -b0).normalized; var l = new List<Finger>(12); foreach (var f in Names) for (int k = 0; k < 3; k++) { var b = F(f, k); if (b) l.Add(new Finger { T = b, Local = pose.Local(b), Root = R(b), Degrees = Bend[k], Outer = f is not ("index" or "middle") }); } fingers = l.ToArray();
            foreach (var f in Names) { var m2 = F(f, 1); var e2 = F(f, 2); if (m2 && e2) pads.Add((m2, e2)); } nib = F("index", 2); knuckle = F("index", 1); var tip = F("middle", 2); Length = mid && tip ? Vector3.Distance(hand.position, mid.position) + Vector3.Distance(mid.position, tip.position) * 1.45f : .19f; found = true;
        }
        static Dictionary<string, Transform> Map(Transform root) { var m = new Dictionary<string, Transform>(StringComparer.Ordinal); foreach (var t in root.GetComponentsInChildren<Transform>(true)) { string k = t.name.ToLowerInvariant(); int c = k.LastIndexOf(':'); if (c >= 0) k = k.Substring(c + 1); if (!m.ContainsKey(k)) m[k] = t; } return m; }

        /// <summary>The wrist here.</summary>
        public Limb At(Vector3 wrist, Vector3 fingersTo, Vector3 backTo, float bent = .15f) { Pos = wrist; Fwd = fingersTo; Back = backTo; Curl = bent; Weight = 1f; return this; }
        /// <summary>The finger tips here.</summary>
        public Limb Tip(Vector3 tips, Vector3 fingersTo, Vector3 backTo, float bent = .15f) { var f = fingersTo.normalized; return At(tips - f * (Length * Mathf.Lerp(1f, .45f, bent)) + backTo.normalized * (Length * .35f * bent), f, backTo, bent); }
        public void Let() => Weight = 0f; /** a figure has struck another pose: this one is its own now */ public void Learn() { for (int i = 0; i < j.Length; i++) if (j[i]) own[i] = j[i].localRotation; }
        /// <summary>Something on this hand that stays there: along the fingers from the wrist (metres), on the palm or on its back. Placed in the world, it is only the fitting that is measured.</summary>
        public (Vector3 at, Quaternion turn) On(float along, bool palm, float lift = .032f) { var q = Frame; return ((Ok ? j[last].position : Pos) + q * new Vector3(0f, palm ? -lift : lift, along), q * Quaternion.LookRotation(palm ? Vector3.down : Vector3.up, Vector3.forward)); }
        /// <summary>Something in this hand. at: from the wrist, x to the thumb side of a right hand laid flat, y out of its back, z along the fingers.</summary>
        public void Hold(Transform thing, Vector3 at, Quaternion turn) { if (thing) holds.Add(new Carried { T = thing, At = at, Turn = turn }); } public void Drop(Transform thing) => holds.RemoveAll(h => h.T == thing);
        /** the hand as it is drawn: a point in it, see Hold */ public Vector3 Point(Vector3 at) => Ok ? j[last].position + Frame * at : at; public Quaternion Frame => Ok ? j[last].rotation * Quaternion.Inverse(grip) : Quaternion.identity;

        readonly List<(Transform mid, Transform end)> pads = new(4);
        /// <summary>The soft side of the four finger tips, each on its own bone: up runs to the tip, forward looks out of the palm.</summary>
        public IEnumerable<(Transform bone, Vector3 at, Quaternion turn)> Pads(float thick)
        {
            foreach (var (mid, end) in pads) { if (!mid || !end) continue; Vector3 way = end.position - mid.position; float long1 = way.magnitude; if (long1 < 1e-4f) continue; way /= long1; var palm = Vector3.ProjectOnPlane(Frame * Vector3.down, way); if (palm.sqrMagnitude < 1e-4f) continue; palm.Normalize(); yield return (end, end.position + way * (long1 * .12f) + palm * thick, Quaternion.LookRotation(palm, way)); }
        }

        /// <summary>The end of the forefinger, bent as it is: where a needle is held, or a tape.</summary>
        public Vector3 Nib => nib && knuckle ? nib.position + (nib.position - knuckle.position) * .9f : Ok ? j[last].position + Frame * new Vector3(0f, 0f, Length * .9f) : Vector3.zero; public Vector3 NibWay => nib && knuckle ? (nib.position - knuckle.position).normalized : Frame * Vector3.forward; /** from the wrist to there, as of the last frame */ public Vector3 Reach => Ok ? Nib - j[last].position : Vector3.zero;

        static void Aim(Transform bone, Vector3 child, Vector3 want) { Vector3 a = child - bone.position, b = want - bone.position; if (a.sqrMagnitude > 1e-9f && b.sqrMagnitude > 1e-9f) bone.rotation = Quaternion.FromToRotation(a, b) * bone.rotation; }
        public void Solve(float dt)
        {
            if (!Ok || !j[0] || !j[last]) return; if (stands) for (int i = 0; i < j.Length; i++) j[i].localRotation = own[i]; t += dt;
            if (w <= 0f && Weight > 0f) { pos = Pos; fwd = Fwd; back = Back; curl = Curl; } float k = Lag <= 0f ? 1f : 1f - Mathf.Exp(-dt / Lag); pos = Vector3.Lerp(pos, Pos, k); fwd = Vector3.Slerp(fwd, Fwd, k); back = Vector3.Slerp(back, Back, k); curl = Mathf.Lerp(curl, Curl, k); w = Lag <= 0f ? Weight : Mathf.MoveTowards(w, Weight, dt / .32f); // without a lag it is not a movement, it is another picture
            if (w > 0f)
            {
                float e = w * w * (3f - 2f * w), n = Tremor * .01f; Vector3 live = new(Mathf.PerlinNoise(t * .9f, seed) - .5f, Mathf.PerlinNoise(t * .8f, seed + 5f) - .5f, Mathf.PerlinNoise(t * .7f, seed + 9f) - .5f); Vector3 to = Vector3.Lerp(j[last].position, pos + live * n * 2f, e); Quaternion was = j[last].rotation;
                Chain(to); for (int i = 0; i < last; i++) Aim(j[i], j[i + 1].position, p[i + 1]);
                var f = fwd.sqrMagnitude > 1e-6f ? fwd.normalized : Vector3.forward; var b = Vector3.ProjectOnPlane(back, f); if (b.sqrMagnitude < 1e-5f) b = Vector3.ProjectOnPlane(Mathf.Abs(f.y) < .9f ? Vector3.up : Vector3.forward, f); j[last].rotation = Quaternion.Slerp(was, Quaternion.LookRotation(f, b) * grip, e);
                for (int i = 0; i < fingers.Length; i++) { ref var g = ref fingers[i]; g.T.localRotation = Quaternion.Slerp(g.T.localRotation, g.Local * (Quaternion.Inverse(g.Root) * Quaternion.AngleAxis(g.Degrees * (g.Outer ? Mathf.Max(curl, Folded) : curl), axis) * g.Root), e); }
            }
            if (holds.Count > 0) { var q = Frame; var at = j[last].position; for (int i = 0; i < holds.Count; i++) if (holds[i].T) holds[i].T.SetPositionAndRotation(at + q * holds[i].At, q * holds[i].Turn); }
        }
        // Forwards and back a few times (FABRIK). It starts from a bow on the side of the elbow, so it always folds the same way.
        void Chain(Vector3 to)
        {
            Vector3 root = j[0].position, line = to - root; float total = 0f; for (int i = 0; i < last; i++) total += seg[i]; float d = line.magnitude; if (d > total * .998f) { to = root + line / d * (total * .998f); line = to - root; d = line.magnitude; }
            Vector3 elbow = Pole.sqrMagnitude > .01f ? Pole.normalized : shoulderOf.rotation * new Vector3(side * .75f, .1f, -.6f).normalized, dir = d > 1e-4f ? line / d : Vector3.forward; elbow = Vector3.ProjectOnPlane(elbow, dir); if (elbow.sqrMagnitude < 1e-4f) elbow = Vector3.ProjectOnPlane(Vector3.down, dir); elbow.Normalize(); float bow = Mathf.Sqrt(Mathf.Max(0f, total * total - d * d)) * .5f, run = 0f;
            p[0] = root; for (int i = 1; i < last; i++) { run += seg[i - 1]; float a = run / total; p[i] = root + line * a + elbow * (bow * Mathf.Sin(a * Mathf.PI)); } p[last] = to;
            for (int pass = 0; pass < 12; pass++) { p[last] = to; for (int i = last - 1; i >= 0; i--) p[i] = p[i + 1] + (p[i] - p[i + 1]).normalized * seg[i]; p[0] = root; for (int i = 1; i <= last; i++) p[i] = p[i - 1] + (p[i] - p[i - 1]).normalized * seg[i - 1]; if ((p[last] - to).sqrMagnitude < 1e-6f) break; }
        }
    }

    /// <summary>
    /// Where the bones of a model lie when nobody has touched it, in the axes of its root (x right, y up, z where it looks). That is the pose the skin was bound in: arms away from the body, fingers straight, backs of the hands up.
    /// The model as it lies in the project is not that pose: one with clips stands in the first frame of the first of them (Danny's own hands, bent fingers), and the figures of the contest strike the pose of their shop.
    /// Measured there, fingers bend twice, and the left hand of numbers 2, 3, 6 and 7 comes out palm for back.
    /// </summary>
    sealed class RestPose
    {
        readonly Dictionary<string, (Vector3 at, Quaternion turn, Quaternion local)> all = new(StringComparer.Ordinal); readonly Transform root;
        public RestPose(Transform model, Transform asset)
        {
            root = model; foreach (var s in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var m = s.sharedMesh; if (!m) continue; var bind = m.bindposes; var bones = s.bones; var here = model.worldToLocalMatrix * s.transform.localToWorldMatrix; for (int i = 0; i < bones.Length && i < bind.Length; i++) { if (!bones[i] || all.ContainsKey(bones[i].name)) continue; var q = here * bind[i].inverse; all[bones[i].name] = (q.GetColumn(3), q.rotation, bones[i].localRotation); }
                for (int i = 0; i < bones.Length; i++) if (bones[i] && bones[i].parent && all.TryGetValue(bones[i].name, out var a) && all.TryGetValue(bones[i].parent.name, out var b)) all[bones[i].name] = (a.at, a.turn, Quaternion.Inverse(b.turn) * a.turn);
            }
            if (!asset) return; var inv = Quaternion.Inverse(asset.rotation); foreach (var t in asset.GetComponentsInChildren<Transform>(true)) if (!all.ContainsKey(t.name)) all[t.name] = (asset.InverseTransformPoint(t.position), inv * t.rotation, t.localRotation);
        }
        public bool At(Transform b, out Vector3 at, out Quaternion turn) { if (b && all.TryGetValue(b.name, out var x)) { at = x.at; turn = x.turn; return true; } at = b ? root.InverseTransformPoint(b.position) : Vector3.zero; turn = b ? Quaternion.Inverse(root.rotation) * b.rotation : Quaternion.identity; return false; }
        public Quaternion Local(Transform b) => b && all.TryGetValue(b.name, out var x) ? x.local : b ? b.localRotation : Quaternion.identity;
    }
}
