using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;
namespace OneWatching
{
    /// <summary>
    /// The table a death is laid out on: where he stands, which way is free, the picture, his hands, the things in them, and the last picture for the thumbnail.
    /// Everything it puts up leaves with the scene, that is behind the death page.
    /// </summary>
    sealed class DeathStage
    {
        public const float Tall = 1.62f; const int Solid = 1 << 8 | 1 << 12 | 1 << 14;
        public readonly StoryContext C; public readonly DeathShot D; public readonly IPeeky He; public readonly DeathHands Hands; public readonly Transform Cam;
        public Vector3 Floor, Front; public Vector3 Right => Vector3.Cross(Vector3.up, Front); /** where the eye is meant to be, what it is on, how far the head is tipped */ public Vector3 Eye, On; public float Roll, /** vertical degrees, 0 = his own */ Fov, /** seconds the head is behind */ Lag = .22f;
        /** his face stays this far in front of the eye (Free = leave him alone), so much higher, so far to the right */ public float Near = Away, Above, Side; public const float Away = -10f; readonly float usual; float fov; readonly Transform eyeL, eyeR; bool pictured; Limb hisR, hisL; readonly GameObject rack;

        /// <param name="turned">0 he faces what is in front of the place, 180 the other way</param>
        public DeathStage(StoryContext c, DeathShot d, bool he = true, float height = Tall, float turned = 0f)
        {
            C = c; D = d; He = he ? G.Enemies?.Peeky : null; var p = G.Player; Vector3 at = d.At != null ? d.At.Pos : c.Me, front = d.At != null ? Quaternion.Euler(0f, turned, 0f) * d.At.Forward : Flat(p.LookDir);
            if (d.At == null)
            {
                // whoever has him stands in front of him; if there is a wall, he is turned to where there is room
                var by = d.ByPeeky ? G.Enemies?.Peeky?.Transform : null; if (by && Flat(by.position - at, true).magnitude is > .2f and < 5f) front = Flat(by.position - at); front = Free(at, front, height); if (p.HidingIn != null) at += front * Mathf.Min(1f, Room(at, front, height) - .5f);
            }
            Floor = height < .6f ? Ground(at - Vector3.up * .65f) : Ground(at); /* whoever lies under a bed is not on it */ Front = front; Eye = Floor + Vector3.up * height; On = Eye + front; p.SetView(ViewMode.First); p.Teleport(Floor, Yaw(front)); Physics.SyncTransforms();
            Cam = c.Shot(Eye, On); usual = p.Cam ? p.Cam.fieldOfView : 47f; fov = usual; Hide("Body", true);
            rack = new GameObject("death hands"); Hands = rack.AddComponent<DeathHands>(); c.OnLeave(() => { if (rack) Object.Destroy(rack); }); if (He == null) return;
            He.Appear(Floor + front * 1.6f, Yaw(-front)); He.LookAt(Cam); He.Attention = 1f; He.Smile = .3f; if (He.Transform) { eyeL = Find(He.Transform, "eye_l"); eyeR = Find(He.Transform, "eye_r"); }
        }
        /** metres from his feet: to his right, up, ahead */ public Vector3 P(float x, float y, float z) => Floor + Right * x + Vector3.up * y + Front * z; public Vector3 V(float x, float y, float z) => Right * x + Vector3.up * y + Front * z; /** the same from the eye, as it looks now */ public Vector3 E(float x, float y, float z) => Cam.position + Cam.rotation * new Vector3(x, y, z); public Vector3 W(float x, float y, float z) => Cam.rotation * new Vector3(x, y, z);
        public static bool Ready => G.Player != null && G.Player.Transform && G.Enemies != null;
        public static Vector3 Flat(Vector3 v, bool keep = false) { v.y = 0f; return keep ? v : v.sqrMagnitude > 1e-6f ? v.normalized : Vector3.forward; } public static float Yaw(Vector3 v) => Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg; public static float S(float a, float b, float t) { t = Mathf.Clamp01((t - a) / (b - a)); return t * t * (3f - 2f * t); }
        public static Vector3 Ground(Vector3 p) => Physics.Raycast(p + Vector3.up * .9f, Vector3.down, out var h, 2.2f, 1 << 8, QueryTriggerInteraction.Ignore) ? h.point : p;
        static float Room(Vector3 at, Vector3 way, float height) => Physics.SphereCast(at + Vector3.up * Mathf.Max(.3f, height * .7f), .22f, way, out var h, 3f, Solid, QueryTriggerInteraction.Ignore) ? h.distance : 3f;
        public static Vector3 Free(Vector3 at, Vector3 front, float height, float need = 1.7f)
        {
            float best = -1f; Vector3 way = front; for (int i = 0; i < 9; i++) { float a = (i + 1) / 2 * 40f * ((i & 1) == 0 ? 1f : -1f); var v = Quaternion.Euler(0f, a, 0f) * front; float d = Room(at, v, height); if (d >= need) return v; if (d > best) { best = d; way = v; } } return way;
        }
        public static Transform Find(Transform root, string name) { if (!root) return null; foreach (var t in root.GetComponentsInChildren<Transform>(true)) if (string.Equals(t.name, name, StringComparison.OrdinalIgnoreCase)) return t; return null; }

        // ---- who is there
        /// <summary>His body in first person ends at the collar and lies down when he is dead. The scene shows its own.</summary>
        void Hide(string part, bool off)
        {
            var under = part == "Body" ? G.Player.Transform : G.Player.Cam ? G.Player.Cam.transform : null; var t = under ? under.Find(part) : null; if (!t) return; var all = t.GetComponentsInChildren<Renderer>(true); foreach (var r in all) r.forceRenderingOff = off; if (off) C.OnLeave(() => { foreach (var r in all) if (r) r.forceRenderingOff = false; });
        }
        public void NoArms() => Hide("Arms", true); Renderer[] arms; /** without a new undo each time: NoArms has one */ public void ShowArms(bool on) { arms ??= Arms ? Arms.GetComponentsInChildren<Renderer>(true) : Array.Empty<Renderer>(); foreach (var r in arms) if (r) r.forceRenderingOff = !on; } public Transform Arms => G.Player.Cam ? G.Player.Cam.transform.Find("Arms") : null;
        /// <summary>One of Danny's own arms, as he sees it.</summary>
        public Limb Mine(bool right) { var a = Arms; return a ? Hands.Add(a, right, Asset("Danny_FP")) : new Limb(null, right, null, false); }
        public static Transform Asset(string id) { var a = AssetCatalog.Get<GameObject>(id); return a ? a.transform : null; }
        public Limb R => hisR ??= His(true); public Limb L => hisL ??= His(false);
        Limb His(bool right)
        {
            var t = He?.Transform; if (!t) return new Limb(null, right, null, false); var l = Hands.Add(t, right, Asset("Peeky")); l.Lag = .11f; if (!right || !l.Ok) return l;
            // the sleeve he wipes with is brown already, from the others
            Vector3 a = l.Fore.position, b = l.Hand.position, along = (b - a).normalized, face = Vector3.ProjectOnPlane(l.Frame * Vector3.up, along); if (along.sqrMagnitude > .5f && face.sqrMagnitude > 1e-4f) { var stain = new Trickle("sleeve_wipe", l.Fore, a + (b - a) * .36f + face.normalized * .088f, Quaternion.LookRotation(face.normalized, -along), true, .088f, .8f, false); C.OnLeave(stain.Dispose); }
            return l;
        }
        public void Stand(Vector3 at, float yaw, string pose = "stand") { if (He == null) return; He.Teleport(at, yaw); He.SetPose(pose); }

        // ---- things
        /// <summary>Red on a hand of his, where it touched.</summary>
        public Trickle Red(Limb l, string trace, float along, float size, bool palm = true) { if (!l.Ok) return null; var (at, turn) = l.On(along, palm); return Bleed(trace, l.Hand, at, turn, 0f, size, false); }
        /// <summary>Red on the tips of his fingers, on each its own: they are bent and spread as they please.</summary>
        public Smeared RedTips(Limb l, float size = .62f) { var s = new Smeared(); if (!l.Ok) return s; int i = 0; foreach (var (bone, at, turn) in l.Pads(.0115f)) { var b = Bleed("thumb_glass", bone, at, turn, .0125f, size * (i == 1 ? 1.12f : i == 3 ? .8f : 1f), false); s.All.Add(b); i++; } return s; }
        public sealed class Smeared { public readonly List<Trickle> All = new(4); public float Down { set { foreach (var t in All) t.Down = value; } } public bool On { set { foreach (var t in All) if (t.Go) t.Go.SetActive(value); } } }
        const string Key = "kill_lamp"; static readonly Color Cold = new(.80f, .88f, 1f), Warm = new(1f, .80f, .54f);
        /// <summary>A death has one lamp, and it stands behind or beside him: an edge on a head and on two hands, the rest is left to the dark. The building sinks, the torch is out: a light beside the eye makes a plate of every face.</summary>
        /// <param name="k">what arrives at the place it is turned to: .3 is a grey face, 1 is a white glove</param><param name="rest">the share of their light the lamps of the building keep</param>
        public void OneLamp(Vector3 from, Vector3 at, float k, bool warm, float rest, float angle = 62f)
        {
            G.Player.Flashlight = false; if (G.World == null) return; var way = at - from; float d = Mathf.Max(.4f, way.magnitude); G.World.Hush = rest; G.World.AddLamp(Key, from, way, warm ? Warm : Cold, k * d * d / 26f, d + 3.2f, angle); if (lit) return; lit = true; C.OnLeave(() => { if (G.World == null) return; G.World.Hush = 1f; G.World.RemoveLamp(Key); });
        }
        /// <summary>And out with it.</summary>
        public void LampOut() => G.World?.RemoveLamp(Key);
        bool lit;
        int things; /// <summary>A thing for a hand: no weight, no walls.</summary>
        public GameObject Thing(string type, Vector3 at, float yaw = 0f) { var g = C.Spawn(type, at, yaw, "kill_" + type + ++things); if (g) foreach (var k in g.GetComponentsInChildren<Collider>(true)) k.enabled = false; return g; }
        public Trickle Bleed(string trace, Transform on, Vector3 at, Quaternion turn, float radius = 0f, float size = 1f, bool local = true, bool dry = false) { var b = new Trickle(trace, on, at, turn, dry || Blood.Reduced, radius, size, local) { Down = 0f }; C.OnLeave(b.Dispose); return b; }

        // ---- time
        /// <summary>Runs one stretch of the scene: every frame the hands and the eye, at their moment the sounds. Nothing is made while it runs.</summary>
        public async Awaitable Run(float seconds, Action<float> each, params (float at, Action what)[] cues)
        {
            int next = 0; for (float t = 0f; ; t += C.Dt) { while (next < cues.Length && cues[next].at <= t) cues[next++].what(); each?.Invoke(Mathf.Min(t, seconds)); Drive(C.Dt); if (t >= seconds) return; await C.Frame(); }
        }
        public void Drive(float dt)
        {
            float k = Lag <= 0f || dt <= 0f ? 1f : 1f - Mathf.Exp(-dt / Lag); Cam.position = Vector3.Lerp(Cam.position, Eye, k); var to = On - Eye; if (to.sqrMagnitude > 1e-6f) Cam.rotation = Quaternion.Slerp(Cam.rotation, Quaternion.LookRotation(to, Mathf.Abs(to.normalized.y) > .97f ? Front : Vector3.up) * Quaternion.Euler(0f, 0f, Roll), k);
            float want = Fov > 0f ? Fov : usual, was = fov; fov = Mathf.Lerp(fov, want, k); if (Mathf.Abs(fov - was) > .005f) G.Player.TakeCamera(Cam, 0f, fov, true);
            if (Near <= -9f || He == null || !He.Transform || !eyeL || !eyeR) return; var face = Eye + Front * Near + Vector3.up * Above + Right * Side; var off = face - (eyeL.position + eyeR.position) * .5f; float g = He.Transform.position.y - Floor.y; off.y = Mathf.Clamp(g + off.y, -.32f, .04f) - g; He.Transform.position += Vector3.ClampMagnitude(off, .6f) * (1f - Mathf.Exp(-dt / .16f));
        }
        public void Jump() { Cam.position = Eye; Cam.rotation = Quaternion.LookRotation(On - Eye) * Quaternion.Euler(0f, 0f, Roll); }
        /// <summary>Somewhere else than where he was caught: the picture is gone for a moment, and he has been carried.</summary>
        public async Awaitable Open(float dark = .45f, float up = .35f) { if (D.Brief || D.At == null) return; if (G.UI != null) await C.Fade(1f, 0f); Heard.Play("kill_drag", Eye, .5f); await C.Wait(dark); Jump(); C.Beside(async c => await c.Fade(0f, up)); }

        // ---- the thumbnail
        /// <summary>The last picture is the title picture of the death page. The page holds the same texture, so it is written over. Once early, in case he skips, and once at the end.</summary>
        public void Photo()
        {
            var cam = G.Player?.Cam; var tex = G.Player?.DeathFrame; if (!cam || !tex || !tex.isReadable || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return; var req = new RenderPipeline.StandardRequest(); if (!RenderPipeline.SupportsRenderRequest(cam, req)) return;
            var rt = RenderTexture.GetTemporary(tex.width, tex.height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); var old = RenderTexture.active; var part = cam.rect;
            try { cam.rect = new Rect(0f, 0f, 1f, 1f); cam.aspect = (float)tex.width / tex.height; req.destination = rt; RenderPipeline.SubmitRenderRequest(cam, req); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, tex.width, tex.height), 0, 0); tex.Apply(false); pictured = true; }
            finally { cam.rect = part; cam.ResetAspect(); RenderTexture.active = old; RenderTexture.ReleaseTemporary(rt); }
        }
        public bool Pictured => pictured;
        /// <summary>Known already: it starts in the middle and is over in a second and a half.</summary>
        public async Awaitable Short(Action<float> each, params (float at, Action what)[] cues) { Lag = .08f; Jump(); await Run(1.12f, each, cues); Photo(); await C.Frame(); }
    }

    /// <summary>Danny as others see him, for a mirror or for his own shoes. Taken from the model, standing at rest; the arms are laid down.</summary>
    sealed class Stunt
    {
        public readonly Transform T; readonly List<(SkinnedMeshRenderer r, int i, string n)> shapes = new(); public readonly Transform Head; readonly Limb armR, armL; public bool Ok => T;
        public Stunt(DeathStage s, Vector3 at, Quaternion turn, int layer, bool hangs = true)
        {
            var src = AssetCatalog.Get<GameObject>("Danny"); if (!src) return; var g = Object.Instantiate(src, at, turn); g.name = "death danny"; T = g.transform; s.C.OnLeave(() => { if (g) Object.Destroy(g); }); foreach (var c in g.GetComponentsInChildren<Collider>(true)) c.enabled = false; foreach (var a in g.GetComponentsInChildren<Animator>(true)) a.enabled = false;
            var live = G.Player.Transform.Find("Body"); foreach (var r in g.GetComponentsInChildren<Renderer>(true)) { r.gameObject.layer = layer; r.forceRenderingOff = false; Blood.Room(r, at); var same = live ? DeathStage.Find(live, r.name) : null; if (same && r.name.IndexOf("pack", StringComparison.OrdinalIgnoreCase) >= 0) r.gameObject.SetActive(same.gameObject.activeSelf); if (r is SkinnedMeshRenderer k && k.sharedMesh) { k.updateWhenOffscreen = true; for (int i = 0; i < k.sharedMesh.blendShapeCount; i++) { string n = k.sharedMesh.GetBlendShapeName(i); shapes.Add((k, i, n.Substring(n.LastIndexOf('.') + 1))); } } }
            DannyHand.Dress(T); Head = DeathStage.Find(T, "Head"); if (!hangs) return; armR = s.Hands.Add(T, true, src.transform, true); armL = s.Hands.Add(T, false, src.transform, true); Hang(0f);
        }
        /// <summary>Seen from inside: what sits on the neck is not drawn, the picture is there.</summary>
        public void Headless() { if (!T) return; foreach (var r in T.GetComponentsInChildren<Renderer>(true)) if (r.name.IndexOf("head", StringComparison.OrdinalIgnoreCase) >= 0 || r.name.IndexOf("hair", StringComparison.OrdinalIgnoreCase) >= 0) r.enabled = false; }
        /// <summary>Both arms at his sides, or drawn up a little when it hurts.</summary>
        public void Hang(float drawn) { if (!T) return; One(armR, 1f, drawn); One(armL, -1f, drawn); }
        void One(Limb l, float x, float drawn) { if (l is { Ok: true }) { l.At(T.TransformPoint(new Vector3(x * (.27f + .05f * drawn), Mathf.Lerp(.80f, .98f, drawn), .03f + .1f * drawn)), T.TransformDirection(new Vector3(-x * .05f, -1f, .12f + .5f * drawn)), T.TransformDirection(new Vector3(x, 0f, .25f)), Mathf.Lerp(.25f, .8f, drawn)); l.Lag = .12f; } }
        public void Face(string shape, float k) { for (int i = 0; i < shapes.Count; i++) if (shapes[i].n == shape) shapes[i].r.SetBlendShapeWeight(shapes[i].i, Mathf.Clamp01(k) * 100f); }
        /// <summary>The place on the head that a shape moves most, on one side: the corner of a mouth. In the axes of the head bone.</summary>
        public bool Corner(string shape, float side, out Vector3 at)
        {
            at = default; if (!Head) return false; float best = 0f; foreach (var (r, i, n) in shapes)
            {
                if (n != shape || !r.sharedMesh.isReadable) continue; var m = r.sharedMesh; int b = Array.IndexOf(r.bones, Head); if (b < 0) continue; var v = m.vertices; var d = new Vector3[v.Length]; m.GetBlendShapeFrameVertices(i, m.GetBlendShapeFrameCount(i) - 1, d, null, null); var bind = m.bindposes[b]; var root = T.worldToLocalMatrix * Head.localToWorldMatrix;
                for (int k = 0; k < v.Length; k++) { float q = d[k].sqrMagnitude; if (q <= best) continue; var p = bind.MultiplyPoint3x4(v[k]); if (root.MultiplyPoint3x4(p).x * side < .008f) continue; best = q; at = p; }
            }
            return best > 0f;
        }
    }

    /// <summary>A ribbon or a thread through a few points, drawn after the hands are where they are.</summary>
    sealed class Ribbon : IDisposable
    {
        readonly int count; readonly Mesh mesh; readonly Vector3[] v, n; readonly Vector2[] uv; public readonly Vector3[] P, /** which way its face looks */ F; readonly GameObject go; readonly Material mat; readonly float width, repeat; /** metres of it that lie before the first point */ public float From; /** made for it alone */ public Texture Own;
        public Ribbon(string name, int points, float width, Material mat, float repeat = 1f, bool tie = true)
        {
            count = points; this.width = width; this.repeat = repeat; this.mat = mat; P = new Vector3[points]; F = new Vector3[points]; for (int i = 0; i < points; i++) F[i] = Vector3.up; v = new Vector3[points * 2]; n = new Vector3[points * 2]; uv = new Vector2[points * 2]; var t = new int[(points - 1) * 6]; for (int i = 0, k = 0; i < points - 1; i++) { int a = i * 2; t[k++] = a; t[k++] = a + 1; t[k++] = a + 2; t[k++] = a + 2; t[k++] = a + 1; t[k++] = a + 3; }
            mesh = new Mesh { name = name }; mesh.MarkDynamic(); mesh.SetVertices(v); mesh.SetNormals(n); mesh.SetUVs(0, uv); mesh.SetTriangles(t, 0); mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 4000f); go = new GameObject(name); go.AddComponent<MeshFilter>().sharedMesh = mesh; var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off; if (G.Player != null) Blood.Room(r, G.Player.Transform.position);
        }
        public bool Shown { set { if (go && go.activeSelf != value) go.SetActive(value); } }
        public void Draw()
        {
            if (!mesh || !go.activeSelf) return; float run = From; for (int i = 0; i < count; i++)
            {
                if (i > 0) run += Vector3.Distance(P[i], P[i - 1]); var along = P[Mathf.Min(i + 1, count - 1)] - P[Mathf.Max(i - 1, 0)]; var side = Vector3.Cross(along, F[i]); side = side.sqrMagnitude > 1e-10f ? side.normalized * (width * .5f) : Vector3.right * (width * .5f);
                v[i * 2] = P[i] + side; v[i * 2 + 1] = P[i] - side; n[i * 2] = n[i * 2 + 1] = F[i]; uv[i * 2] = new Vector2(run / repeat, 1f); uv[i * 2 + 1] = new Vector2(run / repeat, 0f); // whoever it faces can read it
            }
            mesh.SetVertices(v); mesh.SetNormals(n); mesh.SetUVs(0, uv);
        }
        public void Dispose() { if (go) Object.Destroy(go); if (mesh) Object.Destroy(mesh); if (mat) Object.Destroy(mat); if (Own) Object.Destroy(Own); }
    }
}
