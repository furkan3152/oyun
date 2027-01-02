using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace OneWatching
{
    /// <summary>Knows the machine the game runs on: measures it once, watches whether it keeps up and how warm it is, and gives memory back between chapters. What it may change is only the render scale and, once, the preset. See Tiers and Governor.</summary>
    [ServiceProvider(-890), DefaultExecutionOrder(-890)]
    public sealed class MachineService : MonoBehaviour
    {
        /// <summary>Models that must be in the memory before anybody is frightened by them: they are read ahead, one after the other.</summary>
        public static readonly string[] Ready = { "Peeky", "LittleEcho", "Mannequin_F_A", "Mannequin_M_A", "Mannequin_F_B", "Mannequin_M_B", "DamagedMannequin", "Mannequin_Child", "Danny_FP", "Danny" };
        readonly Governor governor = new(); readonly Sweep sweep = new(); Trial trial; readonly FrameTiming[] timing = new FrameTiming[1]; int guessed, status, heat; float ask, ease = 1f, step; int free; bool software, bot; string chapter; Coroutine reading;

        /// <summary>"-phone" plays the levels of a phone on a computer, to look at them.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void First() { Tiers.Phone = Application.isMobilePlatform || Array.IndexOf(Environment.GetCommandLineArgs(), "-phone") >= 0; Tiers.Now = null; Tiers.Ease = 1f; }

        void Awake()
        {
            string gpu = (SystemInfo.graphicsDeviceName ?? "").ToLowerInvariant(); software = SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null || gpu.Contains("llvmpipe") || gpu.Contains("swiftshader") || gpu.Contains("basic render");
            guessed = Tiers.Guess(Tiers.Phone, SystemInfo.graphicsDeviceName, SystemInfo.graphicsMemorySize, SystemInfo.systemMemorySize, SystemInfo.processorCount); if (Mathf.RoundToInt(G.Settings?.Get(Cfg.GfxMeasured, 0) ?? 0) == 1) trial = new Trial();
            Debug.Log($"Machine: {SystemInfo.graphicsDeviceName} ({SystemInfo.graphicsDeviceType}), {SystemInfo.systemMemorySize} MB, {SystemInfo.processorCount} cores, {Tiers.Now.Tier}"); if (Tiers.Unfit(Tiers.Phone, !Application.isMobilePlatform || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Vulkan, SystemInfo.systemMemorySize) is { } why) Debug.LogWarning("Machine: the game is not made for this device: " + why);
            Application.lowMemory += OnLowMemory; Ev.BeatStarted += OnBeat;
        }
        void Start() { bot = G.Game?.Cmd != null && G.Game.Cmd.Autoplay; if (Tiers.Now.Lean) reading = StartCoroutine(ReadAhead()); }
        void OnDestroy() { Application.lowMemory -= OnLowMemory; Ev.BeatStarted -= OnBeat; }

        /// <summary>Nobody is hunted, frightened, dying or watching a scene.</summary>
        static bool Calm() => !(G.Enemies?.AnyoneHunting ?? false) && (G.Enemies?.Threat ?? 0f) < .35f && !(G.Story?.InCutscene ?? false) && !(G.Player?.Dead ?? false);
        /// <summary>How warm the device says it is: 0 not at all to 6.</summary>
        public static int Warmth { get; private set; } /** how often the memory was cleaned */ public static int Sweeps { get; private set; }
        void Update()
        {
            if (!drawn && Time.frameCount > 3) { drawn = true; Reached(); } Clean();
            if (Tiers.Phone && Time.unscaledTime >= ask) { ask = Time.unscaledTime + 5f; free = MemoryFacts.Free; Warmth = status = Thermal(); heat = Governor.Heat(status, SystemInfo.batteryLevel, SystemInfo.batteryStatus is BatteryStatus.Charging or BatteryStatus.Full or BatteryStatus.NotCharging); }
            // Pictures and tests must not depend on how fast the machine is that makes them.
            if (software || bot || Application.isBatchMode || Application.isEditor) return;
            float dt = Time.unscaledDeltaTime, cap = Application.targetFrameRate, target = 1f / (cap >= 30 ? Mathf.Min(cap, Tiers.Now.Fps) : Tiers.Now.Fps), work = 0; bool calm = Calm(); FrameTimingManager.CaptureFrameTimings(); if (FrameTimingManager.GetLatestTimings(1, timing) > 0 && timing[0].gpuFrameTime > 0) work = (float)Math.Max(timing[0].gpuFrameTime, Math.Max(timing[0].cpuMainThreadFrameTime, timing[0].cpuRenderThreadFrameTime)) / 1000f;
            if (trial != null && G.Player != null && !string.IsNullOrEmpty(G.Story?.CurrentBeat)) { if (trial.Tick(dt, target, work, calm && heat == 0 && ease >= 1f) is { } verdict) Judge(verdict); return; }
            if (governor.Tick(dt, target, work, calm, heat)) Debug.Log($"Machine: ease {governor.Level}, heat {status}");
            // One small step a second, so that nobody sees it happen. In a chase it stays where it is.
            if (calm && ease != governor.Scale && Time.unscaledTime >= step) { step = Time.unscaledTime + 1f; ease = Mathf.MoveTowards(ease, governor.Scale, .05f); Tiers.Ease = ease; }
        }
        void Judge(int verdict)
        {
            trial = null; var s = G.Settings; if (s == null) return; int now = Mathf.RoundToInt(s.Get(Cfg.GfxPreset, 1)); s.Set(Cfg.GfxMeasured, 2); if (now != guessed) return; // he has chosen himself in the meantime
            if (verdict < 0 && now > 0) s.Set(Cfg.GfxPreset, now - 1); else if (verdict > 0 && Tiers.MayRise(Tiers.Phone, now, SystemInfo.graphicsMemorySize, SystemInfo.systemMemorySize)) s.Set(Cfg.GfxPreset, now + 1); Debug.Log($"Machine: measured {verdict}, preset {s.Get(Cfg.GfxPreset, 1)}");
        }

        // ---- memory
        // Cleaning stops the game for a moment. Nothing here does it at once: Sweep finds the moment, and never in a chase.
        void OnLowMemory() { if (!Tiers.Now.Lean) return; Debug.LogWarning("Machine: the device is short of memory"); sweep.Ask(true); if (reading != null) { StopCoroutine(reading); reading = null; } /* and nothing more is read ahead until then */ }
        void OnBeat(string beat) { int dot = beat?.IndexOf('.') ?? -1; string c = dot > 0 ? beat.Substring(0, dot) : beat; if (c == chapter) return; bool first = chapter == null; chapter = c; if (!first && Tiers.Now.Lean) sweep.Ask(); }
        void Clean()
        {
            if (!Tiers.Now.Lean) return; var g = G.Game; bool hidden = g != null && (g.Busy || g.Paused || g.InMenu); if (hidden != fast) { fast = hidden; Application.backgroundLoadingPriority = hidden ? ThreadPriority.Normal : ThreadPriority.Low; } // in the open game what is read ahead may take two milliseconds of a frame
            if (!sweep.Tick(Mathf.Min(Time.unscaledDeltaTime, .25f), Calm(), hidden, free)) return; Sweeps++; if (reading != null) StopCoroutine(reading); reading = StartCoroutine(Between());
        }
        bool fast; IEnumerator Between() { yield return AssetCatalog.Trim(); free = MemoryFacts.Free; if (free <= 0 || free > Sweep.Short / 2) yield return ReadAhead(); reading = null; }
        static IEnumerator ReadAhead() { foreach (var id in Ready) if (AssetCatalog.Ahead(id) is { } r) yield return r; }

        // ---- the page in front of the game
        bool drawn;
        /// <summary>The first picture is there: the page in front of the game (Editor/PhoneGate) need not say at the next start that it was not reached.</summary>
        static void Reached()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try { using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"); using var activity = player.GetStatic<AndroidJavaObject>("currentActivity"); using var notes = activity.Call<AndroidJavaObject>("getSharedPreferences", "gate", 0); using var pen = notes.Call<AndroidJavaObject>("edit"); using var same = pen.Call<AndroidJavaObject>("putBoolean", "waiting", false); pen.Call("apply"); }
            catch (Exception x) { Debug.LogWarning("Machine: the note of the start stays: " + x.Message); }
#endif
        }

        // ---- heat
        /// <summary>0 none, 1 light, 2 moderate, 3 severe, 4 to 6 worse. Needs no permission. Android 10 and later.</summary>
        static int Thermal()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                if (power == null) { using var version = new AndroidJavaClass("android.os.Build$VERSION"); if (version.GetStatic<int>("SDK_INT") < 29) return 0; using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"); using var activity = player.GetStatic<AndroidJavaObject>("currentActivity"); power = activity.Call<AndroidJavaObject>("getSystemService", "power"); }
                return power?.Call<int>("getCurrentThermalStatus") ?? 0;
            }
            catch (Exception x) { if (!failed) { failed = true; Debug.LogWarning("Machine: no temperature: " + x.Message); } return 0; }
        }
        static AndroidJavaObject power; static bool failed;
#else
            return 0;
        }
#endif
    }
}
