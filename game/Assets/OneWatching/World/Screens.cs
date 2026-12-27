using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
namespace OneWatching.World
{
    public enum ScreenKind { Crt, Lcd, Projection, Mirror }
    /// <summary>One surface that shows a picture. A screen that belongs to a prop keeps the prop's own look until the story uses it.</summary>
    public sealed class ScreenSurface
    {
        public readonly string Id, Group; public readonly Renderer Renderer; public readonly int Zone; public readonly ScreenKind Kind; public Material Material { get; private set; } public Texture Picture, Fixed; public string Camera; /** a mirror: the middle of its glass and where it looks */ public Vector3 Glass, Normal; readonly Material[] own; Material[] mine; readonly bool borrowed; float on, onTo; bool used;
        public ScreenSurface(string id, string group, Renderer r, int zone, ScreenKind kind, bool borrowed = false) { Id = id; Group = group; Renderer = r; Zone = zone; Kind = kind; this.borrowed = borrowed; own = r.sharedMaterials; if (!borrowed) Use(); }
        void Use()
        {
            if (used) return; used = true; if (!Material)
            {
                Material = new Material(Sh.Get("OneWatching/Screen", "OneWatchingScreen")) { name = "screen " + Id }; Material.SetFloat(Sh.Kind, (int)Kind); Material.SetFloat(Sh.On, 0); Material.SetFloat(Sh.ZoneId, Zone); Material.SetFloat(Sh.Uv1, borrowed ? 1 : 0); Material.SetTexture(Sh.MainTex, Texture2D.blackTexture);
                if (Kind == ScreenKind.Projection) Material.SetColor(Sh.Gain, new Color(1.1f, 1.05f, .98f)); else if (Kind == ScreenKind.Mirror) Material.SetColor(Sh.Gain, Color.white); else if (Kind == ScreenKind.Lcd) Material.SetColor(Sh.Gain, new Color(1.25f, 1.25f, 1.3f));
            }
            if (borrowed) { if (mine == null) { mine = new Material[own.Length]; for (int i = 0; i < mine.Length; i++) mine[i] = Material; } Renderer.sharedMaterials = mine; } else Renderer.sharedMaterial = Material;
        }
        public bool Lit => onTo > .5f;
        public void Show(Texture t, string cam)
        {
            Use(); bool swap = t && Lit && Picture != t && Kind == ScreenKind.Crt; Picture = t; Camera = cam; bool lit = t; if (lit) Material.SetTexture(Sh.MainTex, t); Material.SetFloat(Sh.Rec, cam != null ? 1 : 0); Material.SetFloat(Sh.Signal, 1);
            if (Kind == ScreenKind.Mirror) { on = onTo = lit ? 1 : 0; Material.SetFloat(Sh.On, on); return; } var at = Renderer.bounds.center; if (lit && !Lit) G.Audio?.Sfx("crt_on", at, .4f); else if (!lit && Lit) G.Audio?.Sfx("crt_off", at, .6f); else if (swap) G.Audio?.Sfx("tv_channel", at, .3f); onTo = lit ? 1 : 0;
        }
        public void Tick(float dt) { if (on == onTo) return; on = Mathf.MoveTowards(on, onTo, dt * (onTo > on ? 2.2f : 3.4f)); Material.SetFloat(Sh.On, on); }
        /// <summary>As if nobody had touched it.</summary>
        public void Reset() { on = onTo = 0; Picture = Fixed = null; Camera = null; if (!used) return; Material.SetFloat(Sh.On, 0); if (borrowed && Renderer) { Renderer.sharedMaterials = own; used = false; } }
        /// <summary>A mirror too far away to draw: the dull sheen its model has.</summary>
        public void Blind() { if (Picture == null) return; if (borrowed) Reset(); else Show(null, null); }
        public void Dispose() { if (Material) Object.Destroy(Material); }
    }

    /// <summary>Security cameras and the mirrors. All of it together is never more than one extra camera render in a frame.</summary>
    sealed class Cctv
    {
        sealed class Feed { public string Id; public Vector3 Pos; public Quaternion Rot; public float Fov; public RenderTexture Rt; public int Index; public bool Dead, Dark, Want; public string Console; }
        readonly Dictionary<string, Feed> feeds = new(); readonly List<Feed> list = new(); readonly FeedSchedule plan = new(); readonly Camera cam; readonly MallScene mall; readonly System.Action<Camera, int> cull; readonly System.Action restore; RenderTexture mirrorRt; ScreenSurface mirror; readonly List<ScreenSurface> mirrors = new(); readonly Plane[] planes = new Plane[6]; readonly UniversalRenderPipeline.SingleCameraRequest request = new(); bool supported = SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null; public int RenderedThisFrame { get; private set; } int frame = -1;
        public Cctv(Transform root, MallScene m, System.Action<Camera, int> cull, System.Action restore) { mall = m; this.cull = cull; this.restore = restore; var g = new GameObject("Second camera"); g.transform.SetParent(root, false); cam = g.AddComponent<Camera>(); cam.enabled = false; cam.nearClipPlane = .08f; cam.farClipPlane = 70; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.black; cam.allowHDR = false; cam.allowMSAA = false; var d = cam.GetUniversalAdditionalCameraData(); d.renderPostProcessing = false; d.renderShadows = false; d.requiresDepthTexture = false; d.requiresColorTexture = false; d.antialiasing = AntialiasingMode.None; }
        public void Add(string id, Vector3 pos, Vector3 look, float fov, bool dead = false, string console = null) { if (!feeds.TryGetValue(id, out var f)) { f = new Feed { Id = id, Index = plan.Add() }; feeds[id] = f; list.Add(f); } f.Console = console; f.Dead = dead; f.Pos = pos; f.Fov = Mathf.Clamp(fov, 20, 110); var d = look - pos; f.Rot = d.sqrMagnitude < 1e-4f ? Quaternion.identity : Quaternion.LookRotation(d); }
        public bool Has(string id) => id != null && feeds.ContainsKey(id);
        public Texture Texture(string id) { if (!feeds.TryGetValue(id, out var f)) return null; if (f.Dead) return Texture2D.grayTexture; if (!f.Rt) { f.Rt = new RenderTexture(384, 288, 16, RenderTextureFormat.ARGB32) { name = "feed " + id, filterMode = FilterMode.Bilinear }; plan.Fresh(f.Index); if (f.Dark) Black(f); } return f.Rt; }
        /// <summary>A section of the console and its cameras. Without current the picture is black; only the clock of the monitor goes on. Null: all of them.</summary>
        public void Section(string console, bool on) { foreach (var f in list) if ((console == null || f.Console == console) && f.Dark == on) { f.Dark = !on; if (on) plan.Fresh(f.Index); else if (f.Rt) Black(f); } }
        static void Black(Feed f) => Graphics.Blit(Texture2D.blackTexture, f.Rt);
        public void AddMirror(ScreenSurface s) => mirrors.Add(s); public void RemoveMirror(ScreenSurface s) { mirrors.Remove(s); if (mirror == s) mirror = null; if (ahead == s || rear == s) Facing(null, null); }
        /** the glass he looks into, the one behind his back, and what that one shows in the first */ ScreenSurface ahead, rear; RenderTexture rearRt; bool turn;
        public void Facing(ScreenSurface front, ScreenSurface behind) { rear?.Blind(); ahead = front; rear = behind; if (behind == null && rearRt) { rearRt.Release(); Object.Destroy(rearRt); rearRt = null; } }
        /** two glasses over one row of basins show one picture */ static bool OnePlane(ScreenSurface a, ScreenSurface b) => Vector3.Dot(a.Normal, b.Normal) > .9995f && Mathf.Abs(Vector3.Dot(a.Glass - b.Glass, a.Normal)) < .02f;
        /** from how far away a mirror is drawn */ const float MirrorRange = 12f;
        public void Tick(Camera main, float dt)
        {
            RenderedThisFrame = 0; if (!main || Time.frameCount == frame) return; frame = Time.frameCount; GeometryUtility.CalculateFrustumPlanes(main, planes); var eye = main.transform.position; bool Seen(ScreenSurface s, float range) => s.Renderer && !s.Renderer.forceRenderingOff && s.Renderer.gameObject.activeInHierarchy && (s.Renderer.bounds.center - eye).sqrMagnitude < range * range && GeometryUtility.TestPlanesAABB(planes, s.Renderer.bounds);
            int quality = Mathf.RoundToInt(G.Settings?.Get(Cfg.Reflections, 1) ?? 1); ScreenSurface best = null; float near = MirrorRange * MirrorRange; foreach (var s in mirrors) { var to = eye - s.Glass; float d = to.sqrMagnitude; if (d < near && Vector3.Dot(to, s.Normal) > .05f && Seen(s, MirrorRange)) { near = d; best = s; } }
            bool twice = best != null && ahead != null && rear is { Renderer: not null } && OnePlane(best, ahead) && near < 25f; foreach (var s in mirrors) if (s.Picture != null && !(twice && s == rear) && (best != null ? !OnePlane(s, best) : (eye - s.Glass).sqrMagnitude > MirrorRange * MirrorRange)) s.Blind(); mirror = best; bool look = best != null;
            foreach (var f in list) f.Want = f.Rt && held.Count > 0 && Watched(f); foreach (var s in mall.Screens.Values) if (s.Camera != null && s.Lit && feeds.TryGetValue(s.Camera, out var f) && !f.Want && Seen(s, 26)) f.Want = true; foreach (var f in list) plan.Want(f.Index, f.Want && !f.Dead && !f.Dark);
            int next = plan.Next(dt, look, quality == 0 ? 6 : 12, quality == 0 ? 3 : 1); if (look) { turn = !turn; if (twice && (turn || !rearRt)) Behind(main); else Mirror(main, quality); return; } if (once != null) { Shoot(); return; } if (next < 0) return; Feed feed = null; foreach (var f in list) if (f.Index == next) feed = f; if (feed == null) return; Texture(feed.Id); cam.transform.SetPositionAndRotation(feed.Pos, feed.Rot); cam.ResetProjectionMatrix(); cam.aspect = 4f / 3; cam.fieldOfView = feed.Fov; cam.cullingMask = ~(1 << Lay.CameraHolder | 1 << Lay.FirstPerson | 1 << 5); Render(feed.Rt, -1);
        }
        // ---- one picture for the album of the night
        RenderTexture onceRt; System.Action<Texture> once; Vector3 onceAt, onceLook; float onceFov;
        public void Once(Vector3 at, Vector3 look, float fov, System.Action<Texture> done) { once?.Invoke(null); once = done; onceAt = at; onceLook = look; onceFov = fov; }
        void Shoot()
        {
            var done = once; once = null; if (!onceRt) onceRt = new RenderTexture(NightAlbum.Width, NightAlbum.Height, 16, RenderTextureFormat.ARGB32) { name = "still" }; var d = onceLook - onceAt; if (!supported || d.sqrMagnitude < 1e-4f) { done(null); return; }
            cam.transform.SetPositionAndRotation(onceAt, Quaternion.LookRotation(d)); cam.ResetProjectionMatrix(); cam.aspect = (float)NightAlbum.Width / NightAlbum.Height; cam.fieldOfView = Mathf.Clamp(onceFov, 20f, 110f); cam.cullingMask = ~(1 << Lay.CameraHolder | 1 << Lay.FirstPerson | 1 << 5); Render(onceRt, -1); done(supported ? onceRt : null);
        }
        // Somebody outside asked for this feed (the user interface, the evidence player).
        readonly HashSet<string> held = new(); public void Hold(string id) => held.Add(id); public void Release() => held.Clear(); bool Watched(Feed f) => held.Contains(f.Id);
        void Mirror(Camera main, int quality)
        {
            int h = quality == 0 ? 270 : quality == 1 ? 432 : 720; if (rear != null) h = Mathf.Max(h, 648); /* what there is to see in it is a hand wide and four metres away */ int w = Mathf.RoundToInt(h * main.aspect); if (!mirrorRt || mirrorRt.height != h || Mathf.Abs(mirrorRt.width - w) > 2) { if (mirrorRt) mirrorRt.Release(); mirrorRt = new RenderTexture(w, h, 16, RenderTextureFormat.ARGB32) { name = "mirror" }; }
            // The reflected eye looks along the reflected direction; the picture comes out the right way round for a camera and is flipped by the shader.
            var (at, look) = MirrorMath.Across(main.transform.position, main.transform.rotation, mirror.Glass, mirror.Normal); Through(main, mirror, at, look); Render(mirrorRt, mirror.Zone); cam.ResetProjectionMatrix(); foreach (var s in mirrors) if (s.Picture != mirrorRt && s.Renderer && OnePlane(s, mirror)) s.Show(mirrorRt, null);
        }
        /// <summary>From behind the glass, and nothing that is behind it.</summary>
        void Through(Camera main, ScreenSurface s, Vector3 at, Quaternion look)
        {
            cam.transform.SetPositionAndRotation(at, look); cam.aspect = main.aspect; cam.fieldOfView = main.fieldOfView; cam.ResetProjectionMatrix(); var view = cam.worldToCameraMatrix; var cp = view.MultiplyPoint(s.Glass + s.Normal * .01f); var cn = view.MultiplyVector(s.Normal).normalized; cam.projectionMatrix = cam.CalculateObliqueMatrix(new Vector4(cn.x, cn.y, cn.z, -Vector3.Dot(cp, cn))); cam.cullingMask = ~(1 << Lay.FirstPerson | 1 << 5);
        }
        /// <summary>The second mirror, as the first one sees it: the eye goes through both. Its glass reads the picture by the place on the screen, so the first picture, drawn in the next frame, takes it as it is.</summary>
        void Behind(Camera main)
        {
            int h = 648, w = Mathf.RoundToInt(h * main.aspect); if (!rearRt || Mathf.Abs(rearRt.width - w) > 2) { if (rearRt) { rearRt.Release(); Object.Destroy(rearRt); } rearRt = new RenderTexture(w, h, 16, RenderTextureFormat.ARGB32) { name = "second mirror" }; }
            var (one, a) = MirrorMath.Across(main.transform.position, main.transform.rotation, ahead.Glass, ahead.Normal); if (Vector3.Dot(one - rear.Glass, rear.Normal) < .05f) { rear.Blind(); return; } var (two, b) = MirrorMath.Across(one, a, rear.Glass, rear.Normal); Through(main, rear, two, b); rear.Blind(); Render(rearRt, rear.Zone); cam.ResetProjectionMatrix(); rear.Show(rearRt, null);
        }
        void Render(RenderTexture rt, int room)
        {
            if (!supported) return; request.destination = rt; if (!RenderPipeline.SupportsRenderRequest(cam, request)) { supported = false; Sh.Once("this render pipeline cannot draw security cameras"); return; } bool fog = RenderSettings.fog; RenderedThisFrame = 1; cull(cam, room); try { RenderPipeline.SubmitRenderRequest(cam, request); } finally { restore(); RenderSettings.fog = fog; }
        }
        public void Dispose() { once?.Invoke(null); once = null; foreach (var f in list) if (f.Rt) { f.Rt.Release(); Object.Destroy(f.Rt); } if (mirrorRt) { mirrorRt.Release(); Object.Destroy(mirrorRt); } if (rearRt) { rearRt.Release(); Object.Destroy(rearRt); } if (onceRt) { onceRt.Release(); Object.Destroy(onceRt); } }
    }

    static class ScreenKit
    {
        /// <summary>The glass of a prop that has been put there by a scene: its part "mirror", or for the one on two feet, whose glass is no part of its own, a pane laid over it.</summary>
        public static ScreenSurface Glass(MallScene m, GameObject holder, string type)
        {
            if (!holder) return null; if (m.Screens.TryGetValue(holder.name, out var s)) return s.Kind == ScreenKind.Mirror ? s : null; int zone = m.Zone(holder.transform.position + Vector3.up * .2f); Renderer r = null; var n = holder.transform.forward; foreach (var t in holder.GetComponentsInChildren<MeshRenderer>(true)) if (t.name == "mirror") r = t; bool own = r;
            if (!own) { if (type != "mirror_stand") return null; var tilt = holder.transform.rotation * Quaternion.Euler(-6f, 0f, 0f); n = tilt * Vector3.forward; r = Quad("mirror", holder.transform, holder.transform.TransformPoint(new Vector3(0f, .918f, -.021f)) + n * .003f, tilt, .5f, 1.56f); }
            return m.Screens[holder.name] = new ScreenSurface(holder.name, "mirrors", r, zone, ScreenKind.Mirror, own) { Glass = r.bounds.center, Normal = n.normalized };
        }
        /// <summary>A quad that faces along its own +z.</summary>
        public static Renderer Quad(string name, Transform parent, Vector3 pos, Quaternion rot, float w, float h)
        {
            var g = new GameObject(name) { layer = Lay.World }; g.transform.SetParent(parent, false); g.transform.SetPositionAndRotation(pos, rot); var m = new Mesh { name = "screen", vertices = new[] { new Vector3(w / 2, -h / 2), new Vector3(-w / 2, -h / 2), new Vector3(-w / 2, h / 2), new Vector3(w / 2, h / 2) }, normals = new[] { Vector3.forward, Vector3.forward, Vector3.forward, Vector3.forward }, uv = new[] { Vector2.zero, Vector2.right, Vector2.one, Vector2.up }, triangles = new[] { 0, 2, 1, 0, 3, 2 } }; m.RecalculateBounds(); g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>(); r.shadowCastingMode = ShadowCastingMode.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; return r;
        }
        /// <summary>Screens and cameras every chapter can count on. A prop with modelled screens of the same id or group replaces the plain ones.</summary>
        public static void Standard(MallScene m, Cctv cctv, Transform root)
        {
            var l = m.Layout; var modelled = new HashSet<string>(); foreach (var s in m.Screens.Values) modelled.Add(s.Group);
            // ahead > 0: metres in front of the viewer; below 0: that far off the wall he looks at
            void Set(string id, string group, string anchor, float side, float up, float ahead, float w, float h, ScreenKind kind, bool box)
            {
                if (m.Screens.ContainsKey(id) || !l.Has(anchor) || modelled.Contains(group)) return; var a = l.Get(anchor); var f = a.Forward; if (ahead <= 0) ahead = Wall(m, a.Pos + Vector3.up * 1.7f, f) + ahead; var pos = a.Pos + f * ahead + Vector3.Cross(Vector3.up, f) * side + Vector3.up * up; var rot = Quaternion.LookRotation(-f); int zone = m.Rooms.Index(l.RoomAt(a.Pos + Vector3.up) ?? a.Room); if (zone < 0) return; var r = Quad(id, root, pos, rot, w, h);
                if (box) { var b = new Shell.Builder(); float d = kind == ScreenKind.Crt ? Mathf.Min(h * .8f, .38f) : .05f; b.Box("mat_plastic_black", new Vector3(0, 0, -d / 2 - .012f), new Vector3(w + .06f, h + .07f, d)); if (group != "tv_wall" && group != "monitors") b.Box("mat_metalpaint_grey", new Vector3(0, (-up - h / 2) / 2, -.2f), new Vector3(w + .1f, up - h / 2 - .04f, .5f)); var g = b.Build(id + " case", root, m.Bank.Shared); g.transform.SetPositionAndRotation(pos, rot); WorldBuilder.Add(m, g, zone); }
                m.Screens[id] = new ScreenSurface(id, group, r, zone, kind); m.Renderers[zone].Add(r);
            }
            // Anchors look at the thing: the viewer stands on the mark and the screen looks back at him.
            for (int i = 0; i < 12; i++) Set("tv_" + (i + 1), "tv_wall", "volt_tvwall", (i % 4 - 1.5f) * 1.585f, 2.47f - i / 4 * .845f, -.42f, 1.0f, .74f, ScreenKind.Crt, true);
            for (int i = 0; i < 8; i++) Set("monitor_" + (i + 1), "monitors", "security_monitors", (i % 4 - 1.5f) * 1.24f, 2.2f - i / 4 * .88f, -.42f, 1.0f, .75f, ScreenKind.Crt, true);
            Set("cinema_screen", "cinema_screen", "cinema_screen", 0, 2.3f, -.065f, 6.06f, 2.66f, ScreenKind.Projection, false); Set("studio_tv", "studio_tv", "studio_control", 0, 1.12f, .85f, .56f, .42f, ScreenKind.Crt, true); Set("archive_tv", "archive_tv", "archive_vcr", 0, 1.12f, .85f, .56f, .42f, ScreenKind.Crt, true); Set("arcade_cabinet", "arcade_cabinet", "arcade_cabinet", 0, 1.34f, .72f, .52f, .4f, ScreenKind.Crt, true);
            // Glass that hangs there as a thing of its own (a prop with a part "mirror") shows the room; only where there is none one is hung up.
            bool hangs = false; foreach (var s in m.Screens.Values) if (s.Kind == ScreenKind.Mirror) { cctv.AddMirror(s); hangs |= l.Has("restroom_mirror") && (s.Glass - l.Get("restroom_mirror").Pos).sqrMagnitude < 9f; }
            if (!hangs && l.Has("restroom_mirror"))
            {
                var a = l.Get("restroom_mirror"); int zone = m.Rooms.Index(l.RoomAt(a.Pos + Vector3.up) ?? a.Room); Vector3 at, n; float w = 4.06f, h = 1.11f; if (m.Manifest.Zones.TryGetValue(a.Room, out var z) && z.Mirror is { } q) { at = q.at + q.normal * .006f; n = q.normal; w = q.w; h = q.h; } else { n = -a.Forward; at = a.Pos + Vector3.up * 1.725f + a.Forward * (Wall(m, a.Pos + Vector3.up * 1.7f, a.Forward) - .02f); }
                var r = Quad("restroom_mirror", root, at, Quaternion.LookRotation(n), w, h); var s = m.Screens["restroom_mirror"] = new ScreenSurface("restroom_mirror", "restroom_mirror", r, zone, ScreenKind.Mirror) { Glass = at, Normal = n.normalized }; m.Renderers[zone].Add(r); cctv.AddMirror(s);
            }
            foreach (var e in CameraTable.Build(l)) cctv.Add(e.Id, e.Pos, e.Look, e.Fov, e.Dead, l.Cameras.TryGetValue(e.Id, out var c) ? c.Console : null);
        }
        internal static float Wall(MallScene m, Vector3 p, Vector3 d) { float best = 6; for (float t = 0; t < 6; t += .02f) { var q = p + d * t; foreach (var w in m.Layout.Walls) if (Mathf.Abs(q.x - w.Center.x) <= w.Size.x / 2 && Mathf.Abs(q.y - w.Center.y) <= w.Size.y / 2 && Mathf.Abs(q.z - w.Center.z) <= w.Size.z / 2) return t; } return best; }
    }
}
