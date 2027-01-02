using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;
namespace OneWatching
{
    // What all endings share: the camera that is somebody, people out where no floor is, paper and screens with words on them, and names of things that are still being made.

    /// <summary>The picture of an ending. It stands somewhere, glides, sinks and walks. Everything it does is half a beat late.</summary>
    sealed class Eye
    {
        readonly StoryContext c; Transform t; public Transform T => t; public Vector3 At => t ? t.position : Vector3.zero; public Eye(StoryContext c) { this.c = c; }
        public Eye Cut(Vector3 from, Vector3 look, float blend = 0f, float fov = 0f, bool hand = true) { t = c.Shot(from, look, blend, fov, hand); return this; }
        static Quaternion To(Vector3 from, Vector3 look) => Quaternion.LookRotation((look - from).sqrMagnitude > 1e-4f ? look - from : Vector3.forward);
        /// <summary>To another place in so many seconds, looking from one point to another. The end is always reached.</summary>
        public async Awaitable Glide(StoryContext b, Vector3 to, Vector3 look, float seconds)
        {
            if (!t) return; Vector3 p0 = t.position, a0 = t.eulerAngles, a1 = To(to, look).eulerAngles; for (float s = 0f; s < seconds; s += b.Dt) { float k = Mathf.SmoothStep(0f, 1f, s / seconds); t.SetPositionAndRotation(Vector3.Lerp(p0, to, k), Quaternion.Euler(Mathf.LerpAngle(a0.x, a1.x, k), Mathf.LerpAngle(a0.y, a1.y, k), 0f)); await b.Frame(); } t.SetPositionAndRotation(to, Quaternion.Euler(a1.x, a1.y, 0f)); // a head turns, it does not roll
        }
        /// <summary>It comes down by itself, a little late, and stays there.</summary>
        public async Awaitable Sink(StoryContext b, float height, Func<Vector3> look, float seconds, float forward = 0f)
        {
            if (!t) return; Vector3 p0 = t.position; float to = height; Vector3 ahead = Vector3.ProjectOnPlane(t.forward, Vector3.up).normalized * forward; float end = PictureSinks.Late + seconds;
            for (float s = 0f; s < end + 1.8f; s += b.Dt) { float y = PictureSinks.At(s, p0.y, to, seconds), k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((s - PictureSinks.Late) / seconds)); var p = new Vector3(p0.x, y + PictureSinks.Sway(s, seconds), p0.z) + ahead * k; t.SetPositionAndRotation(p, Quaternion.Slerp(t.rotation, To(p, look()), 1f - Mathf.Exp(-b.Dt * 5f))); await b.Frame(); }
        }
        /// <summary>Follows a point with its eyes until somebody else takes over.</summary>
        public async Awaitable Follow(StoryContext b, Func<Vector3> look, float slack = 2.2f) { while (t) { t.rotation = Quaternion.Slerp(t.rotation, To(t.position, look()), 1f - Mathf.Exp(-b.Dt * slack)); await b.Frame(); } }
    }

    /// <summary>A picture that only turns, inside a small angle, because it is a place: behind slats, inside a figure.</summary>
    sealed class FixedEye
    {
        readonly Transform t; readonly Quaternion rest; readonly float side, up, down; float yaw, pitch; public Transform T => t; /** -1..1 of what is allowed */ public Vector2 Share => new(yaw / side, pitch < 0f ? pitch / up : pitch / down); public Vector3 Dir => t.forward; public Vector3 At => t.position; /** what somebody who plays by himself looks at */ public Vector3? Bot;
        public FixedEye(Transform t, float side, float up, float down) { this.t = t; rest = t.rotation; this.side = side; this.up = up; this.down = down; }
        public void Tick(float dt, float slow = 1f)
        {
            Vector2 d = GameInput.LookDelta(Mathf.Min(Time.unscaledDeltaTime, 0.05f)) * slow; if (Bot is { } p && Kit.Bot) { var q = Quaternion.Inverse(rest) * Quaternion.LookRotation(p - t.position); var e = q.eulerAngles; d = new Vector2(Mathf.DeltaAngle(yaw, e.y), -Mathf.DeltaAngle(pitch, e.x)) * Mathf.Min(1f, dt * 4f); }
            yaw = Mathf.Clamp(yaw + d.x, -side, side); pitch = Mathf.Clamp(pitch - d.y, -up, down); t.rotation = rest * Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(pitch, 0f, 0f);
        }
    }

    /// <summary>Small words for the endings.</summary>
    static class Kit
    {
        public static bool Bot => G.Game?.Cmd != null && G.Game.Cmd.Autoplay; public static bool Reduced => Blood.Reduced;
        /// <summary>There is a recording of that name: one file, or numbered takes of it.</summary>
        public static bool Recorded(string name) => AssetCatalog.Has<AudioClip>(name) || AssetCatalog.Has<AudioClip>(name + "_1") || AssetCatalog.Has<AudioClip>(name + "_01");
        /// <summary>The sound with this name, or the nearest there is as long as it has not been made.</summary>
        public static string Sound(string want, string standIn) => Recorded(want) ? want : standIn;
        public static void Sfx(StoryContext c, string want, string standIn, Vector3 at, float volume = 1f, float pitch = 1f) { string s = Sound(want, standIn); if (s != null) c.Sfx(s, at, volume, s == want ? pitch : pitch * 1f); }
        /// <summary>A movement with this name, or the nearest there is as long as nobody has made it.</summary>
        public static void Act(StoryContext c, string want, string standIn, float fade = 0.3f) => c.Anim(AssetCatalog.Has<AnimationClip>("Danny@" + want) || AssetCatalog.Has<AnimationClip>("danny_" + want) || AssetCatalog.Has<AnimationClip>(want) ? want : standIn, fade);
        public static void Act(ICharacter who, string want, string standIn, float fade = 0.3f) => who?.Play(AssetCatalog.Has<AnimationClip>(want) ? want : standIn, fade);
        /// <summary>[Film] in the hands of the player while the story goes on: black, his breath, and after four seconds the picture comes back by itself. Nothing is decided by it.</summary>
        /// <param name="records">false: what we see is nobody's camera, only eyes</param>
        public static IDisposable Blinks(StoryContext c, Action told = null, bool records = true) => new Blink(c, told, records);
        /// <summary>Whoever is told to stop in the middle of the dark opens his eyes first.</summary>
        sealed class Blink : IDisposable
        {
            readonly StoryContext c; readonly IDisposable runs; readonly bool records; bool dark;
            public Blink(StoryContext c, Action told, bool records)
            {
                this.c = c; this.records = records; runs = c.BesideUntil(async b =>
                {
                    while (true) { await b.FilmPressed(); told?.Invoke(); dark = true; if (records) { b.Rec(false); b.Sfx("cam_rec_off"); } await b.Fade(1f, 0.04f); await b.Wait(1f); b.Sfx("breath_in_close", null, 0.6f); await b.Wait(1.5f); b.Sfx("breath_out_slow", null, 0.6f); await b.Wait(1.5f); dark = false; if (records) { b.Sfx("cam_rec_on"); b.Rec(true); } await b.Fade(0f, 0.04f); }
                });
            }
            public void Dispose() { runs.Dispose(); if (!dark) return; dark = false; if (records) c.Rec(true); c.Beside(b => b.Fade(0f, 0.04f)); }
        }
        static readonly GameAction[] keys = { GameAction.Interact, GameAction.Run, GameAction.Crouch, GameAction.Flashlight, GameAction.Pose, GameAction.HoldBreath, GameAction.Breathe, GameAction.Phone, GameAction.Talk, GameAction.Peek, GameAction.LookBack, GameAction.Throw };
        static bool stick;
        /// <summary>Whatever he presses. Only [Film], [Pause] and [Skip] keep their meaning.</summary>
        public static bool AnyKey() { bool now = GameInput.Move.sqrMagnitude > 0.12f, fresh = now && !stick; stick = now; foreach (var k in keys) if (GameInput.Down(k)) fresh = true; return fresh; }
        /// <summary>Single arms put exactly where the scene wants them, after everybody has been posed for the frame.</summary>
        public static DeathHands Rack(StoryContext c) { var g = new GameObject("ending hands"); c.OnLeave(() => { if (g) UnityEngine.Object.Destroy(g); }); return g.AddComponent<DeathHands>(); }
        /// <summary>He is not in this picture.</summary>
        public static Action Unseen(StoryContext c) { var t = G.Player?.Transform; if (!t) return () => { }; var all = t.GetComponentsInChildren<Renderer>(true); foreach (var r in all) r.forceRenderingOff = true; void Back() { foreach (var r in all) if (r) r.forceRenderingOff = false; } c.OnLeave(Back); return Back; }
        /// <summary>A second lens with a picture of its own: what a phone in the scene sees.</summary>
        public static (Camera eye, RenderTexture picture) Lens(StoryContext c, string name, int w, int h, float fov)
        {
            var main = G.Player?.Cam; if (!main || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return default; var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32) { name = "Ending " + name, antiAliasing = 2 }; rt.Create(); var g = new GameObject("Ending " + name); g.transform.SetParent(c.S.Root, false); var eye = g.AddComponent<Camera>(); eye.CopyFrom(main); eye.targetTexture = rt; eye.depth = main.depth - 2f; eye.rect = new Rect(0f, 0f, 1f, 1f); eye.fieldOfView = fov; eye.nearClipPlane = 0.05f; eye.cullingMask &= ~(1 << 16 | 1 << 9); ExtraView.NoFloorMirror(eye);
            c.OnLeave(() => { if (g) UnityEngine.Object.Destroy(g); rt.Release(); UnityEngine.Object.Destroy(rt); }); return (eye, rt);
        }
        /// <summary>What hangs in a pane of glass: only its light is added, and the night shines through it.</summary>
        public static GameObject Ghost(StoryContext c, string name, Texture picture, float w, float h, Color colour)
        {
            var g = Flat(c, name, picture, w, h, true, colour); if (!g) return null; var m = g.GetComponent<MeshRenderer>().sharedMaterial; m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", 2f); m.SetFloat("_SrcBlend", (float)BlendMode.One); m.SetFloat("_DstBlend", (float)BlendMode.One); m.SetFloat("_ZWrite", 0f); m.SetOverrideTag("RenderType", "Transparent"); m.renderQueue = (int)RenderQueue.Transparent + 40; return g;
        }
        /// <summary>[Film] was pressed. Unlike FilmPress it is no wish: whoever plays by himself does not do it.</summary>
        static async Awaitable FilmPressed(this StoryContext c) { int n = c.S.FilmPresses; using var thumb = TouchOffers.Also(GameAction.Film); await c.Until(() => c.S.FilmPresses > n); }
        /// <summary>A thing that has a model. Without one there is nothing: a cardboard box in the hand of a mother is worse.</summary>
        public static GameObject Thing(StoryContext c, string type, Vector3 at, float yaw, string id, string standIn = null, bool keep = false)
        {
            if (!AssetCatalog.Has<GameObject>(type)) type = standIn; if (type == null || !AssetCatalog.Has<GameObject>(type)) return null; var g = c.Spawn(type, at, yaw, id, keep); if (!g) return null;
            foreach (var x in g.GetComponentsInChildren<Collider>(true)) x.enabled = false; if (g.TryGetComponent<Rigidbody>(out var body)) body.isKinematic = true; return g;
        }
        /// <summary>Takes a part out of a model: every face whose middle lies where "gone" says so, in the axes of the thing. It is whole again when the scene is left.</summary>
        public static void Cut(StoryContext c, GameObject g, Func<Vector3, bool> gone)
        {
            if (!g) return; foreach (var f in g.GetComponentsInChildren<MeshFilter>(true))
            {
                var was = f.sharedMesh; if (!was || !was.isReadable) continue; var m = UnityEngine.Object.Instantiate(was); var to = g.transform.worldToLocalMatrix * f.transform.localToWorldMatrix; var v = m.vertices; for (int i = 0; i < v.Length; i++) v[i] = to.MultiplyPoint3x4(v[i]);
                for (int s = 0; s < m.subMeshCount; s++) { var t = m.GetTriangles(s); int n = 0; for (int i = 0; i + 2 < t.Length; i += 3) { if (gone((v[t[i]] + v[t[i + 1]] + v[t[i + 2]]) / 3f)) continue; t[n] = t[i]; t[n + 1] = t[i + 1]; t[n + 2] = t[i + 2]; n += 3; } m.SetTriangles(t, 0, n, s); }
                var filter = f; f.sharedMesh = m; c.OnLeave(() => { if (filter) filter.sharedMesh = was; UnityEngine.Object.Destroy(m); });
            }
        }
        /// <summary>Hangs a thing on a bone, where it is now.</summary>
        public static void Hang(GameObject g, Transform bone, Vector3 offset, Quaternion turn) { if (!g || !bone) return; g.transform.SetParent(bone, true); g.transform.SetPositionAndRotation(bone.position + offset, turn); }
        public static Transform Bone(Transform body, HumanBodyBones b) { var a = body ? body.GetComponentInChildren<Animator>() : null; return a && a.isHuman ? a.GetBoneTransform(b) : null; }
        const float Beat = 0.533f; static readonly float[] four = { 0f, 1.5f, 2f, 3f };
        /// <summary>The four notes, as many of them as this ending has earned. The fourth is heard in three endings, once.</summary>
        /// <param name="last">another instrument for the fourth, when there is one of that name</param>
        public static async Awaitable Notes(StoryContext c, Vector3 at, int count = 4, string timbre = "box", string last = null, float loud = 0.8f)
        {
            float was = 0f; for (int i = 0; i < count; i++) { await c.Wait((four[i] - was) * Beat); was = four[i]; string own = i == 3 && last != null ? "jingle_" + last + "_4" : null; c.Sfx(own != null && AssetCatalog.Has<AudioClip>(own) ? own : "jingle_" + timbre + "_" + (i + 1), at, loud); }
        }
        static int under = -1, names;
        /// <summary>A sound that goes on under the credits. The menu ends it, or the two officers.</summary>
        public static void Under(string loop, float volume) { Hush(0.1f); under = G.Audio?.Loop(loop, G.Player?.Cam ? G.Player.Cam.transform : null, volume, 60f) ?? -1; }
        public static void Hush(float fade) { if (under >= 0) G.Audio?.StopLoop(under, fade); under = -1; }
        /// <summary>The names are over: nothing of what was meant to be heard under them comes any more.</summary>
        public static void NamesOver() { names++; Hush(1.2f); }
        /// <summary>Something that happens when the scene is long over and the names go by. Whoever is back in the menu before that does not hear it any more.</summary>
        public static async void Later(float seconds, Action what)
        {
            int mine = names; bool gone = false; void Off() => gone = true; Ev.MenuEntered += Off; try { for (float t = 0f; t < seconds && !gone && mine == names; t += Time.unscaledDeltaTime) await Awaitable.NextFrameAsync(Application.exitCancellationToken); if (!gone && mine == names) what(); } catch (Exception e) { if (!Application.exitCancellationToken.IsCancellationRequested) Debug.LogException(e); } finally { Ev.MenuEntered -= Off; }
        }
        /// <summary>A thing falls out of a hand and lies there.</summary>
        public static async Awaitable Falls(StoryContext c, GameObject g, float floor, string sound, float loud = 0.8f)
        {
            if (!g) { return; } var t = g.transform; t.SetParent(null, true); float v = 0f; while (t && t.position.y > floor + 0.02f) { v += 9.8f * c.Dt; var p = t.position; p.y = Mathf.Max(floor + 0.015f, p.y - v * c.Dt); t.position = p; t.Rotate(190f * c.Dt, 40f * c.Dt, 0f, Space.Self); await c.Frame(); } if (t) c.Sfx(sound, t.position, loud);
        }
        /// <summary>Waits for a key while the story has the camera: the prompt stands at the foot of the picture. False when the time ran out.</summary>
        public static async Awaitable<bool> Press(StoryContext c, string line, float timeout, GameAction key = GameAction.Interact)
        {
            string text = StoryContext.T(line); if (text != "" && !text.Contains("[")) text = "[" + GameInput.Label(key) + "] " + text; using var g = c.Goal("press", key.ToString()); GameInput.ClearToggle(key);
            try { G.UI?.Prompt(text); return await c.Until(() => GameInput.Down(key), timeout); } finally { G.UI?.Prompt(null); }
        }
        /// <summary>The body goes there by hand: outside the doors nobody has laid a floor for feet that look for one.</summary>
        public static async Awaitable Walk(StoryContext c, Transform body, Vector3 to, float speed, Action<bool> legs, bool face = true)
        {
            if (!body) return; legs?.Invoke(true); Vector3 from = body.position; float way = Vector3.ProjectOnPlane(to - from, Vector3.up).magnitude, v = 0f, gone = 0f; var turn = face && way > 0.05f ? Quaternion.LookRotation(Vector3.ProjectOnPlane(to - from, Vector3.up)) : body.rotation;
            while (body && gone < way - 0.01f) { float left = way - gone; v = Mathf.MoveTowards(v, Mathf.Min(speed, Mathf.Sqrt(2f * 2.4f * left) + 0.12f), c.Dt * 3.2f); gone = Mathf.Min(way, gone + v * c.Dt); body.SetPositionAndRotation(Vector3.Lerp(from, to, gone / way), Quaternion.RotateTowards(body.rotation, turn, 240f * c.Dt)); await c.Frame(); }
            legs?.Invoke(false);
        }
        public static Awaitable Walk(StoryContext c, ICharacter who, Vector3 to, float speed, string clip = "walk", string then = "idle") => Walk(c, who?.Transform, to, speed, on => { if (on) who.Play(clip, 0.25f); else if (then != null) who.Play(then, 0.3f); });
        /// <summary>Over several points, without stopping at any of them.</summary>
        public static async Awaitable Walk(StoryContext c, ICharacter who, float speed, string clip, string then, params Vector3[] way)
        {
            var body = who?.Transform; if (!body || way.Length == 0) return; who.Play(clip, 0.25f); var from = body.position; float left = Vector3.Distance(from, way[0]), v = 0f; int next = 0; for (int i = 1; i < way.Length; i++) left += Vector3.Distance(way[i - 1], way[i]);
            while (body && next < way.Length)
            {
                v = Mathf.MoveTowards(v, Mathf.Min(speed, Mathf.Sqrt(2f * 2.4f * left) + 0.12f), c.Dt * 3.2f); float step = v * c.Dt; left = Mathf.Max(0f, left - step); var at = body.position; while (next < way.Length && Vector3.Distance(at, way[next]) <= step) { step -= Vector3.Distance(at, way[next]); at = way[next++]; } if (next < way.Length) at = Vector3.MoveTowards(at, way[next], step);
                var d = Vector3.ProjectOnPlane((next < way.Length ? way[next] : way[^1]) - at, Vector3.up); body.SetPositionAndRotation(at, d.sqrMagnitude > 1e-3f ? Quaternion.RotateTowards(body.rotation, Quaternion.LookRotation(d), 300f * c.Dt) : body.rotation); await c.Frame();
            }
            if (then != null) who.Play(then, 0.3f);
        }
        public static Awaitable Danny(StoryContext c, Vector3 to, float speed) => Walk(c, G.Player?.Transform, to, speed, on => c.Anim(on ? "walk" : "idle", 0.3f));
        public static async Awaitable Turn(StoryContext c, Transform body, Vector3 at, float speed = 160f, float limit = 2.5f) { if (!body) return; var d = Vector3.ProjectOnPlane(at - body.position, Vector3.up); if (d.sqrMagnitude < 1e-4f) return; var q = Quaternion.LookRotation(d); for (float s = 0f; body && s < limit && Quaternion.Angle(body.rotation, q) > 1f; s += c.Dt) { body.rotation = Quaternion.RotateTowards(body.rotation, q, speed * c.Dt); await c.Frame(); } }
        /// <summary>From here on the story carries his body: nothing pulls it down where no floor is, and no bed pushes it away. The scene gives it back.</summary>
        public static void Loose(StoryContext c) { var t = G.Player?.Transform; if (!t || !t.TryGetComponent<CharacterController>(out var feet) || !feet.enabled) return; feet.enabled = false; c.OnLeave(() => { if (feet) feet.enabled = true; }); }
        /// <summary>Moves a body to a mark while one movement passes into the next.</summary>
        public static async Awaitable Slide(StoryContext c, Transform body, Vector3 to, float? yaw, float seconds)
        {
            if (!body) return; Vector3 from = body.position; var r0 = body.rotation; var r1 = yaw is { } y ? Quaternion.Euler(0f, y, 0f) : r0; for (float t = 0f; t < seconds && body; t += c.Dt) { float k = Mathf.SmoothStep(0f, 1f, t / seconds); body.SetPositionAndRotation(Vector3.Lerp(from, to, k), Quaternion.Slerp(r0, r1, k)); await c.Frame(); } if (body) body.SetPositionAndRotation(to, r1);
        }
        /// <summary>An invisible floor where feet stand for a scene.</summary>
        public static void Floor(StoryContext c, Vector3 centre, Vector3 size) { var g = new GameObject("ending_floor") { layer = 8 }; g.transform.SetParent(c.S.Root, false); g.transform.position = centre + Vector3.down * (size.y * 0.5f); g.AddComponent<BoxCollider>().size = size; Physics.SyncTransforms(); float stays = c.Two != null ? 4f : 0f; /* two play: the next scene stands on the same ground, and a few frames lie between the two */ c.OnLeave(() => { if (g) UnityEngine.Object.Destroy(g, stays); }); }
        static Shader lit, unlit;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() { lit = unlit = null; under = -1; names = 0; request = null; stick = false; }
        /// <summary>A flat piece of something: paper that takes the light, or glass that gives it.</summary>
        public static GameObject Flat(StoryContext c, string name, Texture picture, float w, float h, bool glows, Color? colour = null)
        {
            if (!lit) lit = Shader.Find("Universal Render Pipeline/Lit"); if (!unlit) unlit = Shader.Find("Universal Render Pipeline/Unlit"); var sh = glows ? unlit : lit; if (!sh) { var rp = GraphicsSettings.currentRenderPipeline; sh = rp ? rp.defaultShader : null; } if (!sh) return null;
            var g = new GameObject(name) { layer = 12 }; g.transform.SetParent(c.S.Root, false); var m = new Mesh { name = name, vertices = new[] { new Vector3(-w / 2, -h / 2), new Vector3(w / 2, -h / 2), new Vector3(w / 2, h / 2), new Vector3(-w / 2, h / 2) }, uv = new[] { Vector2.zero, Vector2.right, Vector2.one, Vector2.up }, normals = new[] { Vector3.back, Vector3.back, Vector3.back, Vector3.back }, triangles = new[] { 0, 3, 2, 0, 2, 1 } }; m.RecalculateTangents();
            var mat = new Material(sh) { name = name }; if (picture) mat.SetTexture("_BaseMap", picture); mat.SetColor("_BaseColor", colour ?? Color.white); if (!glows) mat.SetFloat("_Smoothness", 0.08f); mat.SetFloat("_Cull", 0f); g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off;
            c.OnLeave(() => { if (g) UnityEngine.Object.Destroy(g); UnityEngine.Object.Destroy(m); UnityEngine.Object.Destroy(mat); }); return g;
        }
        /// <summary>A box of one colour, without collision: a slat, a strip of tape.</summary>
        public static Transform Plank(StoryContext c, string name, Vector3 at, Vector3 size, Color colour, float smooth = 0.2f)
        {
            if (!lit) lit = Shader.Find("Universal Render Pipeline/Lit"); var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.name = name; g.layer = 12; if (g.TryGetComponent<Collider>(out var col)) { col.enabled = false; UnityEngine.Object.Destroy(col); } g.transform.SetParent(c.S.Root, false); g.transform.position = at; g.transform.localScale = size; var r = g.GetComponent<MeshRenderer>(); Material mat = null; if (lit) { mat = new Material(lit) { name = name }; mat.SetColor("_BaseColor", colour); mat.SetFloat("_Smoothness", smooth); r.sharedMaterial = mat; } r.shadowCastingMode = ShadowCastingMode.Off;
            c.OnLeave(() => { if (g) UnityEngine.Object.Destroy(g); if (mat) UnityEngine.Object.Destroy(mat); }); return g.transform;
        }
        /// <summary>A round spot of light on something: it is only the picture of a light, and lights nothing.</summary>
        public static (Transform at, Material look) Dot(StoryContext c, string name, float radius, Color colour)
        {
            const int n = 28; if (!unlit) unlit = Shader.Find("Universal Render Pipeline/Unlit"); if (!unlit) return (c.S.Point(name, Vector3.zero, Quaternion.identity), null); var v = new Vector3[n + 1]; var t = new int[n * 3]; for (int i = 0; i < n; i++) { float a = i / (float)n * Mathf.PI * 2f; v[i + 1] = new Vector3(Mathf.Cos(a), Mathf.Sin(a)) * radius; t[i * 3] = 0; t[i * 3 + 1] = i + 1 == n ? 1 : i + 2; t[i * 3 + 2] = i + 1; }
            var g = new GameObject(name) { layer = 12 }; g.transform.SetParent(c.S.Root, false); var m = new Mesh { name = name, vertices = v, triangles = t }; m.RecalculateBounds(); var mat = new Material(unlit) { name = name }; mat.SetColor("_BaseColor", colour); mat.SetFloat("_Cull", 0f); g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off;
            c.OnLeave(() => { if (g) UnityEngine.Object.Destroy(g); UnityEngine.Object.Destroy(m); UnityEngine.Object.Destroy(mat); }); return (g.transform, mat);
        }
        static RenderPipeline.StandardRequest request;
        /// <summary>What the player sees now, as a picture. False where the machine cannot do it.</summary>
        public static bool Grab(RenderTexture into)
        {
            var cam = G.Player?.Cam; if (!cam || !into || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return false; request ??= new RenderPipeline.StandardRequest(); request.destination = into; if (!RenderPipeline.SupportsRenderRequest(cam, request)) return false; RenderPipeline.SubmitRenderRequest(cam, request); return true;
        }
    }

    /// <summary>A sheet of the interface that belongs to one scene: over the picture (under the black, the subtitles and the number), or the picture on something in the world.</summary>
    sealed class Slate : IDisposable
    {
        public VisualElement Root { get; private set; } public readonly RenderTexture Picture; GameObject go; PanelSettings panel;
        /// <param name="w">0: over the picture, in the 1920 by 1080 of the interface. Else the size of its own picture</param>
        public Slate(StoryContext c, string name, int w = 0, int h = 0, Color? back = null)
        {
            var theme = AssetCatalog.Get<ThemeStyleSheet>("ow_theme"); var made = AssetCatalog.Get<PanelSettings>("ow_panel"); panel = made ? UnityEngine.Object.Instantiate(made) : ScriptableObject.CreateInstance<PanelSettings>(); panel.name = "Ending " + name; if (theme) panel.themeStyleSheet = theme; panel.sortingOrder = -1f;
            if (w == 0) { panel.scaleMode = PanelScaleMode.ScaleWithScreenSize; panel.referenceResolution = new Vector2Int(1920, 1080); panel.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight; panel.match = 1f; }
            else { Picture = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32) { name = "Ending " + name }; Picture.Create(); panel.scaleMode = PanelScaleMode.ConstantPixelSize; panel.scale = 1f; if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null) panel.targetTexture = Picture; /* see UIService.Blind */ panel.clearColor = true; panel.colorClearValue = back ?? Color.black; }
            go = new GameObject("Ending " + name); go.SetActive(false); go.transform.SetParent(c.S.Root, false); var d = go.AddComponent<UIDocument>(); d.panelSettings = panel; go.SetActive(true); Root = d.rootVisualElement ?? new VisualElement(); Root.AddToClassList("ow"); Root.pickingMode = PickingMode.Ignore; Root.style.flexGrow = 1f; c.OnLeave(Dispose);
        }
        public void Dispose() { if (go) UnityEngine.Object.Destroy(go); go = null; if (panel) UnityEngine.Object.Destroy(panel); panel = null; if (Picture) { Picture.Release(); UnityEngine.Object.Destroy(Picture); } }
        // ---- pieces
        public static VisualElement Box(VisualElement at, float x, float y, float w, float h, Color? fill = null) { var e = new VisualElement { pickingMode = PickingMode.Ignore }; Lay(e, x, y, w, h); if (fill is { } f) e.style.backgroundColor = f; at.Add(e); return e; }
        static void Lay(VisualElement e, float x, float y, float w, float h) { e.style.position = Position.Absolute; e.style.left = x; e.style.top = y; if (w > 0f) e.style.width = w; if (h > 0f) e.style.height = h; }
        /// <param name="face">class of ow_ui.uss that names a typeface: "sign", "osd", "note-h", or null for the plain one</param>
        public static Label Words(VisualElement at, string text, float x, float y, float w, float size, Color ink, string face = null, TextAnchor align = TextAnchor.UpperLeft)
        {
            var l = new Label(text) { pickingMode = PickingMode.Ignore }; if (face != null) l.AddToClassList(face); Lay(l, x, y, w, 0f); l.style.fontSize = size; l.style.color = ink; l.style.unityTextAlign = align; l.style.whiteSpace = WhiteSpace.Normal; l.style.marginLeft = l.style.marginTop = l.style.paddingLeft = l.style.paddingTop = 0f; at.Add(l); return l;
        }
        public static Image Show(VisualElement at, Texture t, float x, float y, float w, float h) { var i = new Image { image = t, scaleMode = ScaleMode.ScaleAndCrop, pickingMode = PickingMode.Ignore }; Lay(i, x, y, w, h); at.Add(i); return i; }
        /// <summary>Something drawn by hand over the whole of its place.</summary>
        public static VisualElement Drawn(VisualElement at, float x, float y, float w, float h, Action<Painter2D, float, float> draw) { var e = Box(at, x, y, w, h); if (w <= 0f) { e.style.right = 0f; e.style.bottom = 0f; } e.generateVisualContent += m => { var r = e.contentRect; if (r.width > 1f && r.height > 1f) draw(m.painter2D, r.width, r.height); }; return e; }
        public static void Oval(Painter2D p, float x, float y, float rx, float ry, float turn = 0f) { const int n = 40; float ca = Mathf.Cos(turn), sa = Mathf.Sin(turn); for (int i = 0; i <= n; i++) { float a = i / (float)n * Mathf.PI * 2f, u = Mathf.Cos(a) * rx, v = Mathf.Sin(a) * ry; var q = new Vector2(x + u * ca - v * sa, y + u * sa + v * ca); if (i == 0) p.MoveTo(q); else p.LineTo(q); } p.ClosePath(); }
        /// <summary>The red circle: drawn with a mouse, it overshoots a little and does not quite close.</summary>
        public static void Ring(Painter2D p, float x, float y, float r, float k)
        {
            void Line(float width, Color c) { p.strokeColor = c; p.lineWidth = width; p.lineCap = LineCap.Round; p.lineJoin = LineJoin.Round; p.BeginPath(); int n = Mathf.Max(2, Mathf.RoundToInt(56 * Mathf.Clamp01(k))); for (int i = 0; i <= n; i++) { float a = -1.9f + i / 52f * Mathf.PI * 2f, q = r * (1f + 0.05f * i / 56f + 0.012f * Mathf.Sin(a * 3f)); var v = new Vector2(x + Mathf.Cos(a) * q * 1.1f, y + Mathf.Sin(a) * q); if (i == 0) p.MoveTo(v); else p.LineTo(v); } p.Stroke(); }
            if (k <= 0.01f) return; Line(20f, Color.white); Line(12f, new Color(0.9f, 0.12f, 0.1f));
        }
    }
}
