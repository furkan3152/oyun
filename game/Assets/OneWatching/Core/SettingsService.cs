using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
namespace OneWatching
{
    /// <summary>Loads, stores and applies the player's settings: window, quality level and URP values, the base post-processing volume, camera anti-aliasing, volumes.</summary>
    [ServiceProvider(-900), DefaultExecutionOrder(-900)]
    public sealed class SettingsService : MonoBehaviour, ISettings
    {
        readonly SettingsStore store = new(); string path; bool dirty, applyGfx, applyWindow, applyRate; float saveAt; bool ready;
        UniversalRenderPipelineAsset live; RenderPipelineAsset liveSource; int liveLevel = -1; Camera lastCam; int appliedAa = -1; string upscaler; int upscalerIn; float eased = 1f; int lines;
        VolumeProfile look; Bloom bloom; FilmGrain grain; MotionBlur blur; LiftGammaGain lift; ScreenSpaceAmbientOcclusionVolumeOverride ao;
        public event Action<string> Changed;

        void Awake()
        {
            G.Settings = this; store.Phone = Tiers.Phone; path = Path.Combine(GameState.DataRoot, "settings.json");
            store.Load(AtomicFile.Read(path, t => SaveJson.Parse<Dictionary<string, float>>(t), out _));
            if (store.Empty) { store.Set(Cfg.GfxPreset, Tiers.Guess(Tiers.Phone, SystemInfo.graphicsDeviceName, SystemInfo.graphicsMemorySize, SystemInfo.systemMemorySize, SystemInfo.processorCount)); store.Set(Cfg.GfxMeasured, 1); if (Application.isMobilePlatform) { var (ui, said) = TouchText.Sizes(TouchGlass.Now.UnitsPerMm); store.Set(Cfg.UiScale, ui); store.Set(Cfg.SubtitleSize, said); } dirty = true; }
            Tiers.Now = Tiers.Of(Tiers.Phone, Mathf.RoundToInt(store.Get(Cfg.GfxPreset, 1)));
            store.Changed += OnChanged; BuildLook(); applyGfx = applyWindow = true;
        }
        void Start() { ready = true; ApplyAll(); }
        void OnDestroy() { if (dirty) Save(); Restore(); if (look) Destroy(look); if (ReferenceEquals(G.Settings, this)) G.Settings = null; }

        public float Get(string key, float fallback) => store.Get(key, fallback);
        public bool On(string key, bool fallback = false) => store.On(key, fallback);
        public void Set(string key, float v) => store.Set(key, v);
        public void ResetGroup(string group) => store.ResetGroup(group);
        void OnChanged(string key)
        {
            dirty = true; saveAt = Time.unscaledTime + 1.5f; // sliders fire often: write once they rest
            if (key.StartsWith("gfx_", StringComparison.Ordinal) || key == Cfg.Brightness) applyGfx = true;
            else if (key == Cfg.VSync || key == Cfg.FpsCap) applyRate = true;
            else if (key == Cfg.Fullscreen || key == Cfg.ResWidth || key == Cfg.ResHeight) applyWindow = true;
            else if (key.StartsWith("vol_", StringComparison.Ordinal)) G.Audio?.SetVolume(key.Substring(4), store.Get(key, 1f));
            Changed?.Invoke(key);
        }
        public void Save() { dirty = false; if (GameState.Second) return; try { AtomicFile.Write(path, store.ToText()); } catch (Exception x) { Debug.LogWarning("Settings: cannot save: " + x.Message); } }
        public void ApplyAll() { applyGfx = applyWindow = applyRate = true; foreach (var d in Cfg.All) if (d.Key.StartsWith("vol_", StringComparison.Ordinal)) G.Audio?.SetVolume(d.Key.Substring(4), store.Get(d.Key, d.Value)); Apply(); }

        void LateUpdate()
        {
            if (dirty && Time.unscaledTime >= saveAt) Save();
            if (applyGfx || applyWindow || applyRate) Apply(); Follow();
            if (upscalerIn > 0 && --upscalerIn == 0) (RenderPipelineManager.currentPipeline as UniversalRenderPipeline)?.SetUpscaler(upscaler);
            if (live && (Tiers.Ease != eased || Screen.height != lines)) Scale();
            var cam = G.Player?.Cam; if (cam != null && (cam != lastCam || appliedAa < 0)) Camera(cam);
        }
        void OnApplicationQuit() { if (dirty) Save(); }

        void Apply()
        {
            if (!ready) return;
            if (applyRate) { applyRate = false; Rate(); }
            if (applyWindow) { applyWindow = false; Window(); }
            if (applyGfx) { applyGfx = false; Graphics(); }
        }
        static bool Bot => G.Game?.Cmd != null && G.Game.Cmd.Autoplay; static bool Windowless => Application.isMobilePlatform || Application.isEditor || Application.isBatchMode || Bot;
        void Rate()
        {
            bool bot = Bot; int cap = Mathf.RoundToInt(store.Get(Cfg.FpsCap, 0));
            QualitySettings.vSyncCount = !bot && store.On(Cfg.VSync, true) ? 1 : 0; Application.targetFrameRate = bot || cap < 30 ? -1 : cap;
            if (Application.isMobilePlatform) { QualitySettings.vSyncCount = 0; Application.targetFrameRate = cap < 30 ? Tiers.Now.Fps : Mathf.Min(cap, 60); } // the battery decides the rate
        }
        /// <summary>Only when he has chosen something about the window here: one that he has dragged to his own size keeps it.</summary>
        void Window()
        {
            if (Windowless) return; windowAt = Time.unscaledTime;
            var mode = store.On(Cfg.Fullscreen, true) ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed; int w = Mathf.RoundToInt(store.Get(Cfg.ResWidth, 0)), h = Mathf.RoundToInt(store.Get(Cfg.ResHeight, 0));
            var desk = Screen.currentResolution; if (w < 640 || h < 360) { bool full = mode != FullScreenMode.Windowed; w = full ? desk.width : Mathf.Min(1600, desk.width * 4 / 5); h = full ? desk.height : w * 9 / 16; }
            if (Screen.width != w || Screen.height != h || Screen.fullScreenMode != mode) Screen.SetResolution(w, h, mode);
        }

        /// <summary>Alt and Enter, or the button of the system: what stands in the settings is what he sees, and the next start is like this one.</summary>
        void Follow()
        {
            bool full = Screen.fullScreen; if (Windowless || full == store.On(Cfg.Fullscreen, true) || Time.unscaledTime - windowAt < 3f) { otherFor = 0f; return; } if ((otherFor += Time.unscaledDeltaTime) < 1f) return;
            otherFor = 0f; store.Set(Cfg.Fullscreen, full ? 1f : 0f); applyWindow = false;
        }
        float windowAt, otherFor;

        static int Level(int shadows, bool aoOn) => shadows <= 0 && !aoOn ? 0 : shadows >= 2 ? 2 : 1;
        void Graphics()
        {
            int shadows = Mathf.RoundToInt(store.Get(Cfg.Shadows, 1)), aa = Mathf.RoundToInt(store.Get(Cfg.Aa, 1)); bool aoOn = store.On(Cfg.Ao, true);
            var tier = Tiers.Now = Tiers.Of(Tiers.Phone, Mathf.RoundToInt(store.Get(Cfg.GfxPreset, 1))); int level = Mathf.Min(tier.Phone ? 0 : Level(shadows, aoOn), QualitySettings.count - 1);
            if (level != liveLevel)
            {
                Restore(); int vs = QualitySettings.vSyncCount; QualitySettings.SetQualityLevel(level, true); QualitySettings.vSyncCount = vs; liveLevel = level;
                liveSource = QualitySettings.renderPipeline;
                // work on a copy, so that playing in the Editor never changes the project's pipeline assets
                if (liveSource is UniversalRenderPipelineAsset src) { live = Instantiate(src); live.name = src.name + " (live)"; live.hideFlags = HideFlags.DontSave; QualitySettings.renderPipeline = live; }
                else Debug.LogWarning("Settings: quality level has no URP asset; run OneWatching/Set Up Project.");
            }
            if (tier.Plain) Shader.EnableKeyword("_OW_LEAN"); else Shader.DisableKeyword("_OW_LEAN");
            QualitySettings.globalTextureMipmapLimit = 2 - Mathf.RoundToInt(store.Get(Cfg.Textures, 2));
            if (live)
            {
                Scale();
                live.shadowDistance = shadows <= 0 ? 14f : shadows == 1 ? 24f : 36f; live.additionalLightsShadowmapResolution = shadows <= 0 ? 1024 : shadows == 1 ? 2048 : 4096;
                if (tier.Phone) { live.shadowDistance = tier.ShadowDistance; live.additionalLightsShadowmapResolution = tier.ShadowMap; QualitySettings.lodBias = tier.Sight; }
                live.msaaSampleCount = aa == 2 ? 4 : 1;
            }
            appliedAa = -1;
            bool low = shadows <= 0;
            bloom.active = store.On(Cfg.Bloom, true); bloom.maxIterations.value = low ? 4 : 6; bloom.downscale.value = low ? BloomDownscaleMode.Quarter : BloomDownscaleMode.Half;
            float g = store.Get(Cfg.Grain, 1f); grain.active = g > 0.01f; grain.intensity.value = .22f * g; blur.active = store.On(Cfg.MotionBlur, false);
            float b = store.Get(Cfg.Brightness, 1f) - 1f; lift.gamma.value = new Vector4(1, 1, 1, b * .5f);
            ao.intensity = aoOn ? .55f : 0f; ao.quality = shadows >= 2 ? ScreenSpaceAmbientOcclusionQuality.High : ScreenSpaceAmbientOcclusionQuality.Medium;
        }
        /// <summary>How many lines the world is drawn with: the setting, what the level of a phone allows, and what trouble has taken away for now.</summary>
        void Scale()
        {
            eased = Tiers.Ease; lines = Screen.height; float scale = Tiers.Scale(Tiers.Now, store.Get(Cfg.RenderScale, 1f), lines); if (!Mathf.Approximately(live.renderScale, scale)) live.renderScale = scale;
            upscaler = scale < .96f ? Tiers.Now.Upscaler : "unity.auto"; upscalerIn = 3; // the pipeline is rebuilt on the next frame
        }
        void Camera(Camera cam)
        {
            lastCam = cam; int aa = appliedAa = Mathf.RoundToInt(store.Get(Cfg.Aa, 1)); var d = cam.GetUniversalAdditionalCameraData();
            d.renderPostProcessing = true; cam.allowMSAA = aa == 2; d.dithering = true;
            d.antialiasing = aa switch { 1 => Tiers.Now.Phone ? AntialiasingMode.FastApproximateAntialiasing : AntialiasingMode.SubpixelMorphologicalAntiAliasing, 3 => AntialiasingMode.TemporalAntiAliasing, _ => AntialiasingMode.None };
            d.antialiasingQuality = AntialiasingQuality.High;
        }
        void Restore() { if (liveSource) QualitySettings.renderPipeline = liveSource; if (live) Destroy(live); live = null; liveSource = null; liveLevel = -1; }

        /// <summary>The camera's constant look, at the lowest priority. Panic, eras and the camcorder add their own volumes on top.</summary>
        void BuildLook()
        {
            look = ScriptableObject.CreateInstance<VolumeProfile>(); look.name = "BaseLook"; look.hideFlags = HideFlags.DontSave;
            var tone = look.Add<Tonemapping>(true); tone.mode.value = TonemappingMode.Neutral; // keeps yellow yellow; ACES turns it orange
            bloom = look.Add<Bloom>(true); bloom.threshold.value = 1.05f; bloom.intensity.value = .35f; bloom.scatter.value = .62f; bloom.clamp.value = 5f; /* a screw that mirrors a lamp is no lamp: above this nothing glows wider */ bloom.tint.value = Color.white; bloom.highQualityFiltering.value = false; bloom.dirtIntensity.value = 0;
            grain = look.Add<FilmGrain>(true); grain.type.value = FilmGrainLookup.Medium2; grain.response.value = .75f;
            blur = look.Add<MotionBlur>(true); blur.intensity.value = .35f; blur.clamp.value = .03f; blur.quality.value = MotionBlurQuality.Medium;
            lift = look.Add<LiftGammaGain>(false); lift.gamma.overrideState = true;
            ao = look.Add<ScreenSpaceAmbientOcclusionVolumeOverride>(true); ao.mode = ScreenSpaceAmbientOcclusionMode.SSAO; ao.radius = .35f; ao.directLightingStrength = .2f; ao.falloffDistance = 40f;
            var go = new GameObject("Base Look"); go.transform.SetParent(transform, false); var vol = go.AddComponent<Volume>(); vol.isGlobal = true; vol.priority = -100; vol.sharedProfile = look;
        }
    }
}
