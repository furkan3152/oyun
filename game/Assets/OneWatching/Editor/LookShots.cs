using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Profiling;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;
namespace OneWatching.EditorTools
{
    /// <summary>Pictures of the mall as the player gets it: the services of the game build the building, the player's own camera stands at eye height, and the frame goes through the real post effects.
    /// Every decision about light is taken on these pictures.
    /// Unity -batchmode -force-vulkan -projectPath game -executeMethod OneWatching.EditorTools.LookShots.Run [-shots job.json] [-only street_night,arcade] [-shotsOut dir] [-watch dir]
    /// Without a job the twelve views below are taken. With -watch the Editor stays open, takes every job.json that appears in the folder and answers with done.txt; "again" as a job compiles changed scripts and starts over, "quit" ends it. Lamps of lighting.json and shaders are read again before each job.</summary>
    public static class LookShots
    {
        /// <summary>Places are layout.json places: x to the east, z to the south, heights over the floor of the room.</summary>
        [Serializable] public class View { public string name, room, preset = "Open", beat, prop; public float x, z, tx, th = 1.5f, tz, propX, propZ, propYaw, fov, seconds = 1.5f; public bool torch, crouch, sweep; public string[] off, on; /** things of the building that are hidden, lifted by a metre and painted, for name_touched.png, and put back for name_back.png */ public string[] hide, lift, paint; /** a set beside the mall ("bedroom"): places are then metres in that room, z away from the webcam; mode: "Webcam", "Third" or nothing for his own eyes; y: height of a free webcam; act: what his body does */ public string set, mode, act; public float y; /** who else is there, and the visitors ("mall_day") */ public Someone[] cast; public string crowd; /** doors that stand open, id, id=metres or shutter:id */ public string[] open; /** the phone is up and films */ public bool film; /** a camera of its own at cx, cy over the floor, cz; without cy the player's */ public float cx, cy, cz; }
        /// <summary>kind: "peeky", "mannequin", a prop with "prop:" before it, or whoever SpawnCharacter knows. He looks to lx, lz.</summary>
        [Serializable] public class Someone { public string kind, pose, clip, face; public int number; public float x, y, z, lx, lz; public bool looks; }
        [Serializable] public class Job { public string dir; public int width = 960, height = 540, frames = 4, quality = 2; public string[] only; public List<View> views; public bool stats = true; /** also the light itself, before grading, as .half (rgba, 16 bit, bottom row first): to try a grade without rendering again */ public bool raw; /** also what the frame is spent on: draws by room, and what is left without shadows */ public bool cost; /** also the same picture with nothing merged, as name_apart.png */ public bool apart; }

        public static readonly View[] Views =
        {
            new() { name = "entrance_day", room = "entrance", x = -1.6f, z = 21.2f, tx = 1.5f, tz = 2, beat = "c1.01" },
            new() { name = "street_day", room = "concourse_g", x = -21.5f, z = -8.3f, tx = -5, tz = -2.2f, th = 1.3f, beat = "c1.02" },
            new() { name = "street_closed", room = "concourse_g", x = -21.5f, z = -8.3f, tx = -5, tz = -2.2f, th = 1.3f, preset = "ClosedNight", beat = "c1.09" },
            new() { name = "street_cut", room = "concourse_g", x = -21.5f, z = -8.3f, tx = -9, tz = -4.6f, th = .5f, preset = "Blackout", beat = "c2.01", torch = true },
            new() { name = "toys_night", room = "toy_kingdom", x = -2.5f, z = -19, tx = 6.5f, tz = -14.7f, th = 1.2f, preset = "Blackout", beat = "c2.04" },
            new() { name = "coats_night", room = "bellamys", x = -19.3f, z = -20.4f, tx = -17.6f, tz = -12, th = 1.2f, preset = "Blackout", beat = "c2.05" },
            new() { name = "gallery_night", room = "concourse_f", x = -13.5f, z = 7.4f, tx = 6, tz = -3, th = .8f, preset = "Blackout", beat = "c2.23" },
            new() { name = "arcade", room = "arcade", x = 17.6f, z = -14.2f, tx = 24.5f, tz = -21.5f, th = 1.1f, preset = "Blackout", beat = "c2.07" },
            new() { name = "service", room = "svc_west", x = -29.6f, z = .35f, tx = -17, tz = -.05f, preset = "Blackout", beat = "c3.01" },
            new() { name = "store", room = "mannequin_storage", x = -19.6f, z = -4.1f, tx = -18.6f, tz = -13.5f, th = 1.25f, preset = "Blackout", beat = "c3.02" },
            new() { name = "chapel", room = "chapel", x = 1.3f, z = 6.1f, tx = -.7f, tz = -6, preset = "Blackout", beat = "c3.05" },
            new() { name = "generator", room = "generator", x = 17.9f, z = -3.6f, tx = 21.4f, tz = -14, preset = "Generator", beat = "c3.08" }
        };

        const string Busy = "OneWatching.LookShots", ArgKey = "OneWatching.LookShots.Args", Again = "OneWatching.LookShots.Again", Asked = "OneWatching.LookShots.Asked";
        static IEnumerator work; static int lastFrame = -1, drawn; static readonly Dictionary<string, string> args = new();

        [MenuItem("OneWatching/Take Look Shots", priority = 60)]
        public static void Run()
        {
            SessionState.SetBool(Busy, true); SessionState.SetString(ArgKey, string.Join("\n", Environment.GetCommandLineArgs())); Bootstrap.Manual = true; RenderSetup.Run(); CatalogBuilder.Rebuild(false); // a fresh copy of the project has no pipeline yet
            EditorSceneManager.OpenScene("Assets/Scenes/" + GameState.MallScene + ".unity"); Hook(); EditorApplication.EnterPlaymode();
        }
        [InitializeOnLoadMethod]
        static void Hook()
        {
            if (!SessionState.GetBool(Busy, false)) return; Bootstrap.Manual = true; var a = SessionState.GetString(ArgKey, "").Split('\n'); args.Clear(); for (int i = 0; i < a.Length; i++) if (a[i].StartsWith("-")) args[a[i].TrimStart('-')] = i + 1 < a.Length && !a[i + 1].StartsWith("-") ? a[i + 1] : "";
            EditorApplication.update -= Tick; EditorApplication.update += Tick; RenderPipelineManager.endCameraRendering -= Drawn; RenderPipelineManager.endCameraRendering += Drawn;
        }
        static void Drawn(ScriptableRenderContext c, Camera cam) { if (cam == G.Player?.Cam) drawn++; }
        static void Tick()
        {
            if (!EditorApplication.isPlaying) { Resting(); return; } if (Time.frameCount == lastFrame) return; lastFrame = Time.frameCount; work ??= All();
            try { if (work.MoveNext()) return; End(0); } catch (Exception x) { Debug.LogException(x); End(1); }
        }
        // Between two games: scripts are compiled here, and a mistake in them is told instead of ending the session.
        static void Resting()
        {
            if (!SessionState.GetBool(Again, false) || EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating) return; string dir = args["watch"], ask = Path.Combine(dir, "job.json"); work = null; lastFrame = -1;
            if (!SessionState.GetBool(Asked, false)) { SessionState.SetBool(Asked, true); AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport); return; }
            if (!EditorUtility.scriptCompilationFailed) { SessionState.SetBool(Again, false); RenderSetup.Run(); CatalogBuilder.Rebuild(false); Bootstrap.Manual = true; EditorApplication.EnterPlaymode(); return; }
            if (!File.Exists(ask)) { if (!File.Exists(Path.Combine(dir, "done.txt"))) File.WriteAllText(Path.Combine(dir, "done.txt"), "scripts do not compile, see the log"); System.Threading.Thread.Sleep(200); return; } string text = File.ReadAllText(ask).Trim(); File.Delete(ask); if (text == "quit") { SessionState.SetBool(Again, false); SessionState.SetBool(Busy, false); EditorApplication.Exit(1); } else SessionState.SetBool(Asked, false);
        }
        static void End(int code)
        {
            SessionState.SetBool(Busy, false); EditorApplication.update -= Tick; RenderPipelineManager.endCameraRendering -= Drawn; work = null; Bootstrap.Manual = false; Time.captureDeltaTime = 0;
            if (Application.isBatchMode) EditorApplication.Exit(code); else EditorApplication.ExitPlaymode();
        }

        static IEnumerator All()
        {
            Time.captureDeltaTime = 1 / 30f; Application.runInBackground = true; ShaderUtil.allowAsyncCompilation = false; // no picture with half the shaders
            Bootstrap.Run(t => t.Name is "SettingsService" or "WorldService" or "PlayerController" or "EnemyService"); var cam = G.Player.Cam; if (args.ContainsKey("lean")) G.Settings.Set(Cfg.Textures, 1); /* half as sharp, a quarter of the memory: for a machine that others need too */ for (int i = 0; i < 6; i++) yield return null; Debug.Log("LOOK ready");
            string watch = args.TryGetValue("watch", out var w) && w != "" ? w : null;
            if (watch == null) { var job = args.TryGetValue("shots", out var f) && f != "" ? JsonUtility.FromJson<Job>(File.ReadAllText(f)) : new Job(); if (args.TryGetValue("only", out var o) && o != "") job.only = o.Split(','); if (args.TryGetValue("shotsOut", out var d) && d != "") job.dir = d; for (var j = Take(job, cam); j.MoveNext();) yield return null; yield break; }
            Directory.CreateDirectory(watch); string ask = Path.Combine(watch, "job.json"), done = Path.Combine(watch, "done.txt"); File.WriteAllText(done, "ready");
            while (true)
            {
                if (!File.Exists(ask)) { System.Threading.Thread.Sleep(150); yield return null; continue; }
                System.Threading.Thread.Sleep(80); string text = File.ReadAllText(ask); File.Delete(ask); if (text.Trim() == "quit") yield break; if (text.Trim() == "again") { SessionState.SetBool(Again, true); SessionState.SetBool(Asked, false); EditorApplication.ExitPlaymode(); while (true) yield return null; } string answer = "ok"; IEnumerator j = null;
                try { AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport); Bootstrap.Root.BroadcastMessage("ReadAgain", SendMessageOptions.DontRequireReceiver); j = Take(JsonUtility.FromJson<Job>(text), cam); } catch (Exception x) { answer = x.ToString(); }
                while (j != null) { bool more = false; try { more = j.MoveNext(); } catch (Exception x) { answer = x.ToString(); Debug.LogException(x); } if (!more) break; yield return null; }
                File.WriteAllText(done, answer);
            }
        }

        static IEnumerator Take(Job job, Camera cam)
        {
            string dir = string.IsNullOrEmpty(job.dir) ? "Logs/LookShots" : job.dir; Directory.CreateDirectory(dir); var p = G.Player; var l = G.Layout; G.Settings.Set(Cfg.Shadows, job.quality); G.Settings.Set(Cfg.Ao, job.quality > 0 ? 1 : 0); G.Settings.Set(Cfg.Reflections, job.quality > 0 ? 1 : 0); G.Settings.Set(Cfg.DynamicLights, job.quality > 0 ? 4 : 2);
            var small = new RenderTexture(96, 54, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { name = "waiting" }; var big = new RenderTexture(job.width, job.height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { name = "picture" }; var copy = new Texture2D(job.width, job.height, TextureFormat.RGB24, false, false); string lastBeat = null, lastPreset = null; var eye = new GameObject("look_eye").transform; ProfilerRecorder R(string n) => ProfilerRecorder.StartNew(ProfilerCategory.Render, n); using var calls = R("Draw Calls Count"); using var tris = R("Triangles Count"); using var passes = R("SetPass Calls Count"); using var casters = R("Shadow Casters Count");
            foreach (var v in job.views is { Count: > 0 } ? job.views : Views.ToList())
            {
                if (job.only is { Length: > 0 } && !job.only.Contains(v.name)) continue; Layout.Room room = null; if (string.IsNullOrEmpty(v.set) && !l.Rooms.TryGetValue(v.room, out room)) { Debug.LogWarning($"LOOK {v.name}: this mall has no room {v.room}"); continue; }
                bool inSet = !string.IsNullOrEmpty(v.set), web = v.mode == "Webcam"; float y = inSet ? 0 : room.Y; Vector3 at = inSet ? new(200 + v.x, 0, v.z) : new(v.x, y, -v.z), to = inSet ? new(200 + v.tx, v.th, v.tz) : new(v.tx, y + v.th, -v.tz); cam.targetTexture = small; GameObject figure = null; G.World.ShowSet(inSet ? v.set : null); if (!web && p.View != (v.mode == "Third" ? ViewMode.Third : ViewMode.First)) p.SetView(v.mode == "Third" ? ViewMode.Third : ViewMode.First);
                if (web) { var chair = G.World.Prop("bedroom_chair"); p.Teleport(inSet && chair ? chair.transform.position : at, 180); eye.SetPositionAndRotation(new Vector3(at.x, v.y > 0 ? v.y : 1.18f, at.z), Quaternion.LookRotation(to - new Vector3(at.x, v.y > 0 ? v.y : 1.18f, at.z))); p.SetWebcam(eye); } else p.Teleport(at, Mathf.Atan2(to.x - at.x, to.z - at.z) * Mathf.Rad2Deg); p.PlayAnim(string.IsNullOrEmpty(v.act) ? "idle" : v.act, 0); p.FlashlightAvailable = true; p.Flashlight = v.torch; p.Battery = 100; p.ForceCrouch = v.crouch;
                var preset = (LightPreset)Enum.Parse(typeof(LightPreset), v.preset, true); if (v.preset != lastPreset || v.beat != lastBeat) { G.World.SetPreset(preset, 0); if (v.beat != null) { G.World.SetStep(v.beat); Ev.BeatStarted?.Invoke(v.beat); } lastPreset = v.preset; lastBeat = v.beat; }
                foreach (var id in v.off ?? Array.Empty<string>()) G.World.SetLamps(id, false); foreach (var id in v.on ?? Array.Empty<string>()) { if (G.World.Lamp(id) is { } lamp) { lamp.On = true; lamp.Intensity = 1; } else G.World.SetLamps(id, true); }
                if (!string.IsNullOrEmpty(v.prop)) figure = G.World.SpawnProp(v.prop, new Vector3(v.propX, y, -v.propZ), v.propYaw, "look_figure");
                foreach (var d in v.open ?? Array.Empty<string>()) { if (d.StartsWith("shutter:")) { G.World.Shutter(d.Substring(8))?.Set(ShutterDial.Full, false); continue; } var q = d.Split('='); var door = G.World.Door(q[0]); if (door == null) Debug.LogWarning("LOOK no door " + q[0]); else if (q.Length > 1) door.OpenBy(float.Parse(q[1], System.Globalization.CultureInfo.InvariantCulture), 0); else door.Open(0); }
                if (G.Enemies != null) { G.Enemies.DespawnAll(); G.Enemies.SetCrowd(string.IsNullOrEmpty(v.crowd) ? "none" : v.crowd); G.Enemies.Still = v.cast is { Length: > 0 }; } p.BotPress("Film", v.film); if (v.cy > 0) { eye.SetPositionAndRotation((inSet ? new Vector3(200 + v.cx, 0, v.cz) : new Vector3(v.cx, y, -v.cz)) + Vector3.up * v.cy, Quaternion.identity); eye.LookAt(to); p.TakeCamera(eye, 0, v.fov, false); } else if (p.CameraTaken) p.ReleaseCamera(0);
                for (int i = 0; i < (v.cast?.Length ?? 0); i++) Place(v.cast[i], "look_" + i, inSet, y, cam.transform);
                if (!web && v.cy <= 0) p.LookAt(to, 0); Time.captureDeltaTime = v.seconds / 6; /* time runs in long steps until the picture is taken */ for (int i = 0; i < 7; i++) { if (i == 3 && !web && v.cy <= 0) p.LookAt(to, 0); yield return null; } Time.captureDeltaTime = 1 / 30f; Bootstrap.Root.BroadcastMessage("JoinNow", SendMessageOptions.DontRequireReceiver); /* the rooms are joined bit by bit in the game, a picture does not wait for it */
                if (v.fov > 0) cam.fieldOfView = v.fov; cam.targetTexture = big;
                for (int i = 0; i < job.frames; i++) { int before = drawn; yield return null; if (drawn == before) cam.Render(); }
                var was = RenderTexture.active; RenderTexture.active = big; copy.ReadPixels(new Rect(0, 0, job.width, job.height), 0, 0); copy.Apply(); RenderTexture.active = was; string file = Path.Combine(dir, v.name + ".png"); File.WriteAllBytes(file, copy.EncodeToPNG());
                if (job.raw)
                {
                    var data = cam.GetUniversalAdditionalCameraData(); data.renderPostProcessing = false; var hdr = new RenderTexture(job.width, job.height, 24, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear); cam.targetTexture = hdr; int seen = drawn; yield return null; if (drawn == seen) cam.Render();
                    was = RenderTexture.active; RenderTexture.active = hdr; var light = new Texture2D(job.width, job.height, TextureFormat.RGBAHalf, false, true); light.ReadPixels(new Rect(0, 0, job.width, job.height), 0, 0); light.Apply(); RenderTexture.active = was; File.WriteAllBytes(Path.ChangeExtension(file, ".half"), light.GetRawTextureData()); cam.targetTexture = small; Object.Destroy(light); Object.Destroy(hdr); data.renderPostProcessing = true;
                } cam.targetTexture = small;
                if (inSet) foreach (var skin in Object.FindObjectsByType<SkinnedMeshRenderer>(FindObjectsInactive.Exclude)) Debug.Log($"SKIN {v.name} {skin.name} root {(skin.rootBone ? skin.rootBone.name : "none")} bounds {skin.bounds.center - at} {skin.bounds.size} seen {skin.isVisible} on {skin.enabled} layer {skin.gameObject.layer}"); if (job.stats) Debug.Log($"LOOK {v.name}: {Stats(copy)} {Lamps(cam)} draws {calls.LastValue} passes {passes.LastValue} triangles {tris.LastValue / 1000}k casters {casters.LastValue} eye {cam.transform.position} fov {cam.fieldOfView:0}\n{Names(cam)}\n{Heavy()}"); if (v.hide != null && v.hide.Length + v.lift.Length + v.paint.Length > 0)
                {
                    var red = new MaterialPropertyBlock(); red.SetColor("_BaseColor", Color.red); red.SetColor("_Color", Color.red); cam.targetTexture = big;
                    foreach (bool back in new[] { false, true })
                    {
                        foreach (var id in v.hide) G.World.Prop(id).SetActive(back); foreach (var id in v.lift) G.World.Prop(id).transform.position += Vector3.up * (back ? -1 : 1); foreach (var id in v.paint) foreach (var x in G.World.Prop(id).GetComponentsInChildren<Renderer>()) x.SetPropertyBlock(back ? null : red);
                        for (int i = 0; i < job.frames; i++) { int before = drawn; yield return null; if (drawn == before) cam.Render(); } if (back) { Bootstrap.Root.BroadcastMessage("Rejoin", SendMessageOptions.DontRequireReceiver); for (int i = 0; i < job.frames; i++) yield return null; }
                        was = RenderTexture.active; RenderTexture.active = big; copy.ReadPixels(new Rect(0, 0, job.width, job.height), 0, 0); copy.Apply(); RenderTexture.active = was; File.WriteAllBytes(Path.Combine(dir, v.name + (back ? "_back.png" : "_touched.png")), copy.EncodeToPNG()); Debug.Log($"TOUCH {v.name} {(back ? "back" : "touched")}: draws {calls.LastValue}");
                    }
                    cam.targetTexture = small;
                }
                if (job.apart)
                {
                    long d0 = calls.LastValue, t0 = tris.LastValue; Bootstrap.Root.BroadcastMessage("Apart", true, SendMessageOptions.DontRequireReceiver); cam.targetTexture = big; for (int i = 0; i < job.frames; i++) { int before = drawn; yield return null; if (drawn == before) cam.Render(); }
                    was = RenderTexture.active; RenderTexture.active = big; copy.ReadPixels(new Rect(0, 0, job.width, job.height), 0, 0); copy.Apply(); RenderTexture.active = was; File.WriteAllBytes(Path.Combine(dir, v.name + "_apart.png"), copy.EncodeToPNG()); /* and once more: what differs between these two is grain and breath, not the merging */ for (int i = 0; i < job.frames; i++) { int before = drawn; yield return null; if (drawn == before) cam.Render(); } was = RenderTexture.active; RenderTexture.active = big; copy.ReadPixels(new Rect(0, 0, job.width, job.height), 0, 0); copy.Apply(); RenderTexture.active = was; File.WriteAllBytes(Path.Combine(dir, v.name + "_control.png"), copy.EncodeToPNG()); Debug.Log($"APART {v.name}: draws {d0} merged, {calls.LastValue} apart; triangles {t0 / 1000}k merged, {tris.LastValue / 1000}k apart; casters {casters.LastValue} apart"); Bootstrap.Root.BroadcastMessage("Apart", false, SendMessageOptions.DontRequireReceiver); cam.targetTexture = small; for (int i = 0; i < 2; i++) yield return null;
                }
                if (job.cost)
                {
                    cam.targetTexture = big; for (int i = 0; i < 2; i++) yield return null; long d0 = calls.LastValue, t0 = tris.LastValue; string cost = FrameCost.Report(cam); var data = cam.GetUniversalAdditionalCameraData(); bool cast = data.renderShadows; data.renderShadows = false; for (int i = 0; i < 3; i++) yield return null; Debug.Log($"COST {v.name}: draws {d0} without shadows {calls.LastValue}, triangles {t0 / 1000}k without shadows {tris.LastValue / 1000}k; {cost}"); data.renderShadows = cast; cam.targetTexture = small;
                } if (figure) G.World.Despawn("look_figure"); for (int i = 0; i < (v.cast?.Length ?? 0); i++) if (v.cast[i].kind.StartsWith("prop:")) G.World.Despawn("look_" + i);
            }
            cam.targetTexture = small; Object.Destroy(eye.gameObject); Object.Destroy(big); Object.Destroy(copy);
        }
        static void Place(Someone s, string id, bool inSet, float floor, Transform cam)
        {
            Vector3 At(float x, float z) => inSet ? new Vector3(200 + x, floor + s.y, z) : new Vector3(x, floor + s.y, -z); var at = At(s.x, s.z); var way = At(s.lx, s.lz) - at; float yaw = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;
            if (s.kind.StartsWith("prop:")) { G.World.SpawnProp(s.kind.Substring(5), at, yaw, id); return; } if (s.kind == "peeky") { var he = G.Enemies.Peeky; he.Appear(at, yaw, PeekyState.Display); if (s.looks) he.LookAt(cam); if (!string.IsNullOrEmpty(s.pose)) he.SetPose(s.pose); return; }
            if (s.kind == "mannequin") { G.Enemies.SpawnMannequin(id, at, yaw, string.IsNullOrEmpty(s.pose) ? "idle" : s.pose, s.number); return; } var c = G.Enemies.SpawnCharacter(s.kind, id, at, yaw); if (!string.IsNullOrEmpty(s.pose)) c.SetPose(s.pose); if (!string.IsNullOrEmpty(s.clip)) c.Play(s.clip, 0); if (!string.IsNullOrEmpty(s.face)) c.Expression(s.face); if (s.looks) c.LookAt(cam);
        }
        /// <summary>What the eye should confirm: how much of the frame is black, how much is bright, and how far the brightest stands above the middle.</summary>
        static string Stats(Texture2D t)
        {
            var px = t.GetPixels32(); int black = 0, bright = 0; var h = new int[256]; double r = 0, g = 0, b = 0; foreach (var c in px) { int y = (c.r * 54 + c.g * 183 + c.b * 19) >> 8; h[y]++; if (y < 6) black++; if (y > 235) bright++; r += c.r; g += c.g; b += c.b; }
            int At(float f) { int n = 0; for (int i = 0; i < 256; i++) if ((n += h[i]) >= f * px.Length) return i; return 255; } double m = Math.Max(1, (r + g + b) / 3); return $"black {100f * black / px.Length:0}% bright {100f * bright / px.Length:0.0}% middle {At(.5f)} p90 {At(.9f)} p99 {At(.99f)} rgb {r / m:0.00} {g / m:0.00} {b / m:0.00}";
        }
        /// <summary>What the frame is spent on: the kinds of mesh with the most triangles, counted once each, shadows not included.</summary>
        static string Heavy() => "HEAVY " + string.Join(", ", Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).Where(r => r.isVisible && !r.forceRenderingOff).Select(r => (r, m: r is SkinnedMeshRenderer s ? s.sharedMesh : r.TryGetComponent<MeshFilter>(out var f) ? f.sharedMesh : null)).Where(q => q.m).GroupBy(q => q.r.isPartOfStaticBatch ? q.r.transform.parent ? q.r.transform.parent.name : q.r.name : q.m.name).Select(g => (g.Key, n: g.Count(), t: g.Sum(q => { long t = 0; int a = q.r is MeshRenderer mr && q.r.isPartOfStaticBatch ? mr.subMeshStartIndex : 0; for (int i = 0; i < q.r.sharedMaterials.Length && a + i < q.m.subMeshCount; i++) t += q.m.GetIndexCount(a + i) / 3; return t; }))).OrderByDescending(q => q.t).Take(14).Select(q => $"{q.Key} x{q.n} {q.t / 1000f:0.0}k"));
        static string Names(Camera cam)
        {
            var f = GeometryUtility.CalculateFrustumPlanes(cam); return "LAMPS " + string.Join(", ", Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude).Where(l => l.enabled && l.intensity > 0).OrderByDescending(l => l.intensity).Take(40).Select(l => $"{l.name}{(l.shadows != LightShadows.None ? "*" : "")} {l.intensity:0.0} at {l.transform.position.x:0},{l.transform.position.y:0},{l.transform.position.z:0}"));
        }
        static string Lamps(Camera cam)
        {
            var f = GeometryUtility.CalculateFrustumPlanes(cam); int n = 0, s = 0; foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude)) { if (!l.enabled || l.intensity <= 0 || !GeometryUtility.TestPlanesAABB(f, new Bounds(l.transform.position, Vector3.one * l.range * 2))) continue; n++; if (l.shadows != LightShadows.None) s++; } return $"lamps {n} with shadows {s}";
        }
    }
}
