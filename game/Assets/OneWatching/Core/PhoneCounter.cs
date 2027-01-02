// Only in packages for tests and in the Editor. A release is built without the word below, and then nothing of this file is in it: see PlayerBuild.AndroidTest.
#if UNITY_EDITOR || DEVELOPMENT_BUILD || OW_TEST
using System;
using System.Globalization;
using System.IO;
using System.Text;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
namespace OneWatching
{
    /// <summary>The frames of the last seconds: how many there were, and the longest of them.</summary>
    public sealed class FrameWindow
    {
        public const float Long = 5f, Short = 1f; readonly float[] at = new float[1024], took = new float[1024]; int head, count; float now;
        public void Add(float dt) { if (!(dt > 0f)) return; now += dt; at[head] = now; took[head] = dt; head = (head + 1) % at.Length; count = Math.Min(count + 1, at.Length); }
        /** of the last second */ public float PerSecond { get { int n = 0; float t = 0f; for (int i = 1; i <= count; i++) { int k = (head - i + at.Length) % at.Length; if (now - at[k] >= Short) break; n++; t += took[k]; } return t > 0f ? n / t : 0f; } }
        /** of the last five seconds, in milliseconds */ public float Worst { get { float w = 0f; for (int i = 1; i <= count; i++) { int k = (head - i + at.Length) % at.Length; if (now - at[k] >= Long) break; w = Math.Max(w, took[k]); } return w * 1000f; } }
    }

    /// <summary>Three fingers that come down together and leave together, at once. Two thumbs that play and a third finger never do that.</summary>
    public sealed class ThreeFingers
    {
        const float Together = .25f, Whole = .6f; float t; int most, was; bool spoilt;
        public bool Tick(int down, float dt)
        {
            if (was == 0 && down > 0) { t = 0f; most = 0; spoilt = false; } else if (was > 0) t += dt; if (down > most) { if (t > Together) spoilt = true; most = down; } bool done = was > 0 && down == 0 && !spoilt && most == 3 && t <= Whole; was = down; return done;
        }
    }

    /// <summary>What is known at one moment, and how it is written: a line of the file and the page on the screen. Nothing about the player: no name, no date, no number of the device.</summary>
    public struct CounterReading
    {
        public float At, Fps, Worst, Main, Render, Gpu, Scale; public int Used, Free, Lines, Lamps, Heat, Sweeps; public long Draws, Tris, Passes, Shadows; public string Level, Room, Beat;
        public const string Head = "seconds,fps,worst_ms_5s,main_ms,render_ms,gpu_ms,used_mb,free_mb,level,scale,lines,draws,passes,triangles,casters,heat,sweeps,room,beat";
        static string N(float v, string f = "0.0") => v.ToString(f, CultureInfo.InvariantCulture); static string Plain(string s) => string.IsNullOrEmpty(s) ? "-" : s.Replace(',', ' ').Replace('\n', ' ');
        public string Line() => string.Join(",", N(At, "0"), N(Fps), N(Worst, "0"), N(Main), N(Render), N(Gpu), Used, Free, Plain(Level), N(Scale, "0.000"), Lines, Draws, Passes, Tris, Shadows, Heat, Sweeps, Plain(Room), Plain(Beat));
        static readonly string[] warm = { "cool", "light", "moderate", "severe", "critical", "emergency", "shutdown" };
        public string Page(string device, string graphics) => $"{N(Fps)} fps   longest {N(Worst, "0")} ms\nmain {N(Main)}   render {N(Render)}   gpu {N(Gpu)} ms\nmemory {Used} MB, free {Free} MB\n{Level}   scale {N(Scale, "0.00")} = {Lines} lines\ndraws {Draws}   passes {Passes}   triangles {N(Tris / 1000f, "0")}k\nheat {Heat} {(Heat >= 0 && Heat < warm.Length ? warm[Heat] : "")}   cleaned {Sweeps}\n{Plain(Room)}   {Plain(Beat)}\n{device}\n{graphics}";
    }

    [ServiceProvider(-880), DefaultExecutionOrder(900)]
    public sealed class PhoneCounter : MonoBehaviour
    {
        public const string Show = "test_counter", Write = "test_file"; const float Every = 10f; const int Keep = 5;
        readonly FrameWindow frames = new(); readonly ThreeFingers tap = new(); readonly FrameTiming[] timing = new FrameTiming[1]; ProfilerRecorder draws, tris, passes, casters; CounterReading now; string page = "", device, graphics, file, copied; float next, write, began; bool shown; GUIStyle style; Texture2D dark;
        static string Folder => Path.Combine(GameState.DataRoot, "counter");

        void Awake()
        {
            began = Time.realtimeSinceStartup; device = $"{SystemInfo.deviceModel}, {SystemInfo.operatingSystem}, {SystemInfo.systemMemorySize} MB"; /* light maps come in ASTC with a wide range; a unit that cannot read it gets them unpacked while they load, which takes four times the memory and longer doors */ graphics = $"{SystemInfo.graphicsDeviceName}, {SystemInfo.graphicsDeviceType}, {SystemInfo.graphicsDeviceVersion}, light maps {(SystemInfo.SupportsTextureFormat(TextureFormat.ASTC_HDR_4x4) ? "packed" : "unpacked")}"; shown = GameState.Args.Has("counter");
#if DEVELOPMENT_BUILD || OW_TEST
            void Word(string id, string text) { if (G.Lines != null && !G.Lines.Has(id)) G.Lines.Add(new Line { Id = id, Who = "ui", Text = text, Beat = "sys" }); }
            Word("ui_set_" + Show, "Test: counter on the picture"); Word("ui_set_" + Show + "_help", "Frames, memory, draws and heat. A short tap with three fingers does the same."); Word("ui_set_" + Write, "Test: write a file"); Word("ui_set_" + Write + "_help", "The same numbers every ten seconds, as 1watching_counter in Downloads. Nothing personal is in it. Switch it off, or leave the game, and the file is complete.");
#endif
        }
        /// <summary>What costs something runs only while somebody looks at it or the file is written: the engine calls a page once in every frame, even an empty one.</summary>
        void Run(bool on)
        {
            if (shown && view == null) { view = gameObject.AddComponent<CounterPage>(); view.Of = this; view.useGUILayout = false; } if (view != null && view.enabled != shown) view.enabled = shown; if (on == runs) return; runs = on;
            if (on) { draws = Of("Draw Calls Count"); tris = Of("Triangles Count"); passes = Of("SetPass Calls Count"); casters = Of("Shadow Casters Count"); } else { draws.Dispose(); tris.Dispose(); passes.Dispose(); casters.Dispose(); draws = tris = passes = casters = default; }
        }
        bool runs; CounterPage view;
        static ProfilerRecorder Of(string name) => ProfilerRecorder.StartNew(ProfilerCategory.Render, name); static long Last(ProfilerRecorder r) => r.Valid ? r.LastValue : 0;
        void Start() { if (G.Settings is { } s) { shown |= s.On(Show, false); s.Changed += Changed; } }
        void OnDestroy() { if (G.Settings != null) G.Settings.Changed -= Changed; Copy(); shown = false; Run(false); if (dark) Destroy(dark); }
        void Changed(string key) { if (key == Show) shown = G.Settings.On(Show, false); if (key == Write && !Writes) { Copy(); file = null; } }
        bool Writes => G.Settings != null && G.Settings.On(Write, false);
        void OnApplicationPause(bool away) { if (away) Copy(); }

        void Update()
        {
            float dt = Time.unscaledDeltaTime; frames.Add(dt); if (tap.Tick(Fingers(), dt)) { if (Cfg.TryGet(Show, out _) && G.Settings != null) G.Settings.Set(Show, shown ? 0 : 1); else shown = !shown; } bool writes = Writes; Run(shown || writes); if (!shown && !writes) return;
            if (Time.unscaledTime < next) return; next = Time.unscaledTime + .5f; Read(); if (shown) page = now.Page(device, graphics); if (writes && Time.unscaledTime >= write) { write = Time.unscaledTime + Every; Append(); }
        }
        static int Fingers() { var g = Touchscreen.current; if (g == null) return 0; int n = 0; for (int i = 0; i < g.touches.Count; i++) if (g.touches[i].press.isPressed) n++; return n; }
        void Read()
        {
            float scale = GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset a ? a.renderScale : 1f; var p = G.Player; now = new CounterReading { At = Time.realtimeSinceStartup - began, Fps = frames.PerSecond, Worst = frames.Worst, Used = MemoryFacts.Used, Free = MemoryFacts.Free, Level = Tiers.Now.Tier.ToString(), Scale = scale, Lines = Mathf.RoundToInt(Screen.height * scale), Draws = Last(draws), Tris = Last(tris), Passes = Last(passes), Shadows = Last(casters), Heat = MachineService.Warmth, Sweeps = MachineService.Sweeps, Beat = G.Story?.CurrentBeat, Room = p != null && p.Transform && G.Layout != null ? G.Layout.RoomAt(p.Transform.position) : null };
            if (Application.isEditor || !Tiers.Phone) FrameTimingManager.CaptureFrameTimings(); /* on a phone MachineService does it */ if (FrameTimingManager.GetLatestTimings(1, timing) > 0) { now.Main = (float)timing[0].cpuMainThreadFrameTime; now.Render = (float)timing[0].cpuRenderThreadFrameTime; now.Gpu = (float)timing[0].gpuFrameTime; }
        }

        internal void Page()
        {
            if (Event.current.type != EventType.Repaint) return; float h = Screen.height, unit = h / 34f; if (style == null) { style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.UpperLeft, wordWrap = false, richText = false }; style.normal.textColor = new Color(1f, .93f, .7f); dark = new Texture2D(1, 1) { hideFlags = HideFlags.DontSave }; dark.SetPixel(0, 0, new Color(0, 0, 0, .72f)); dark.Apply(); }
            style.fontSize = Mathf.RoundToInt(unit * .82f); var safe = Screen.safeArea; var size = style.CalcSize(Content()); var at = new Rect(safe.xMin + unit, h * .17f, size.x + unit, size.y + unit * .5f); GUI.DrawTexture(at, dark); style.Draw(new Rect(at.x + unit * .5f, at.y + unit * .25f, size.x, size.y), Content(), false, false, false, false);
        }
        readonly GUIContent content = new(); GUIContent Content() { content.text = page; return content; }

        // ---- the file
        void Append()
        {
            try
            {
                if (file == null)
                {
                    Directory.CreateDirectory(Folder); var old = Directory.GetFiles(Folder, "counter_*.csv"); Array.Sort(old, StringComparer.Ordinal); int n = 1; if (old.Length > 0 && int.TryParse(Path.GetFileNameWithoutExtension(old[old.Length - 1]).Substring(8), out int last)) n = last + 1; for (int i = 0; i <= old.Length - Keep; i++) File.Delete(old[i]);
                    file = Path.Combine(Folder, $"counter_{n:0000}.csv"); File.WriteAllText(file, $"# {device}\n# {graphics}\n# screen {Screen.width} x {Screen.height}, game {Application.version}\n{CounterReading.Head}\n"); copied = null;
                }
                File.AppendAllText(file, now.Line() + "\n");
            }
            catch (Exception x) { Debug.LogWarning("PhoneCounter: no file: " + x.Message); if (G.Settings != null && Cfg.TryGet(Write, out _)) G.Settings.Set(Write, 0); }
        }
        /// <summary>The folder of the game is closed to other programs on newer systems. In Downloads everybody finds the file, and putting it there needs no permission from Android 10 on.</summary>
        void Copy()
        {
            if (file == null || !File.Exists(file)) return;
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"); using var activity = player.GetStatic<AndroidJavaObject>("currentActivity"); using var solver = activity.Call<AndroidJavaObject>("getContentResolver"); using var uris = new AndroidJavaClass("android.net.Uri");
                if (copied == null) { using var store = new AndroidJavaClass("android.provider.MediaStore$Downloads"); using var into = store.GetStatic<AndroidJavaObject>("EXTERNAL_CONTENT_URI"); using var v = new AndroidJavaObject("android.content.ContentValues"); v.Call("put", "_display_name", "1watching_" + Path.GetFileName(file)); v.Call("put", "mime_type", "text/csv"); v.Call("put", "relative_path", "Download/"); using var made = solver.Call<AndroidJavaObject>("insert", into, v); copied = made?.Call<string>("toString"); }
                if (copied == null) return; using var uri = uris.CallStatic<AndroidJavaObject>("parse", copied); using var o = solver.Call<AndroidJavaObject>("openOutputStream", uri, "wt"); o.Call("write", (object)Array.ConvertAll(File.ReadAllBytes(file), b => (sbyte)b)); o.Call("close");
            }
            catch (Exception x) { Debug.LogWarning("PhoneCounter: the file stays in the folder of the game: " + x.Message); }
#else
            if (copied == null) { copied = file; Debug.Log("PhoneCounter: " + file); }
#endif
        }
    }

    /// <summary>Draws the page of the counter while it is on.</summary>
    [AddComponentMenu("")]
    public sealed class CounterPage : MonoBehaviour { internal PhoneCounter Of; void OnGUI() { if (Of) Of.Page(); } }
}
#endif
