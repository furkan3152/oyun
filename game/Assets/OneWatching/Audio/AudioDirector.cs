using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Audio
{
    /// <summary>The ear of the game. Mixes in code: buses, ducking, doorway occlusion, one reverb that follows the room, bar-synced music, and the two rules that make it this game:
    /// the fourth note is withheld in danger, and Peeky arrives by subtraction.</summary>
    [ServiceProvider(-20), DefaultExecutionOrder(600), DisallowMultipleComponent]
    public sealed partial class AudioDirector : MonoBehaviour, IAudio
    {
        readonly float[] bus = { 1, .8f, 1, 1, .8f, 1, 1 }, busUser = { 1, .8f, 1, 1, .8f, 1, 1 }; float master = .9f; bool mute;
        Transform ear; AudioListener listener; EarLimiter limiter; Camera lastCam; ISettings settings; float dt, critDuck, critWant, speechDuck, worldMute, worldMuteTo, worldMuteRate, subtraction, solveIn, slowIn; bool paused; string earRoom; Vector3 earPos;
        readonly FourNotes notes = new(); readonly HashSet<string> warned = new();
        /// <summary>0..1: how much of the world Peeky (or the story) has taken away right now.</summary>
        public float Quiet => subtraction;

        void Awake()
        {
            if (G.Audio is AudioDirector other && other && other != this) { Destroy(gameObject); return; }
            G.Audio = this; mute = Array.IndexOf(Environment.GetCommandLineArgs(), "-mute") >= 0;
            var go = new GameObject("Ear"); go.transform.SetParent(transform, false); ear = go.transform; listener = go.AddComponent<AudioListener>(); limiter = go.AddComponent<EarLimiter>();
            BuildVoices(); BuildSpace(); UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnScene; AudioSettings.OnAudioConfigurationChanged += OnDevice;
        }
        void OnEnable() { Ev.BeatStarted += OnBeat; Ev.PlayerDied += OnDied; Ev.MenuEntered += OnMenu; Ev.RunStarted += OnRun; }
        void OnDisable() { Ev.BeatStarted -= OnBeat; Ev.PlayerDied -= OnDied; Ev.MenuEntered -= OnMenu; Ev.RunStarted -= OnRun; }
        void OnDestroy()
        {
            UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnScene; AudioSettings.OnAudioConfigurationChanged -= OnDevice; if (settings != null) settings.Changed -= OnSetting;
            AudioListener.pause = false; if (ReferenceEquals(G.Audio, this)) G.Audio = null;
        }
        void OnScene(UnityEngine.SceneManagement.Scene s, UnityEngine.SceneManagement.LoadSceneMode m) { ClaimEar(); graph = null; }
        void OnDevice(bool changed) { if (changed) RestartMusic(); }
        void OnBeat(string id) { ClaimEar(); }
        void OnDied(string cause) { StopVoice(); foreach (var v in voices) if (v.Busy && v.Loop && v.Info.Bus == Bus.Sfx && v.Follow == null && v.Tracked) Free(v); }
        void OnMenu() { StopAllLoops(.3f); StopVoice(); quiet.Clear(); WorldMute(0, .5f); ResetParams(); notes.Reset(); ResetHouse(); }
        void OnRun() { StopAllLoops(.2f); StopVoice(); quiet.Clear(); WorldMute(0, .2f); ResetParams(); notes.Reset(); ResetHouse(); }

        /// <summary>Exactly one listener may exist; cameras made by other modules sometimes bring their own.</summary>
        void ClaimEar() { foreach (var l in FindObjectsByType<AudioListener>(FindObjectsInactive.Include)) if (l != listener && l.enabled) l.enabled = false; listener.enabled = true; }

        // ---- settings
        public void SetVolume(string name, float v01)
        {
            v01 = Mathf.Clamp01(v01); string k = name.ToLowerInvariant(); if (k.StartsWith("vol_", StringComparison.Ordinal)) k = k.Substring(4); float g = v01 * v01 * (3 - v01) / 2f; // close to an audio taper
            switch (k)
            {
                case "master": master = g; break;
                case "music": busUser[(int)Bus.Music] = g; break;
                case "sfx": busUser[(int)Bus.Sfx] = busUser[(int)Bus.Critical] = busUser[(int)Bus.Body] = g; break;
                case "ambience": busUser[(int)Bus.Ambience] = g; break;
                case "voice": busUser[(int)Bus.Voice] = g; break;
                case "ui": busUser[(int)Bus.Ui] = g; break;
                case "partner": break; // the voice chat of the co-op module reads its own key
                default: WarnOnce("bus:" + k, $"Audio: unknown bus '{name}'"); break;
            }
        }
        static readonly string[] volumeKeys = { Cfg.VolMaster, Cfg.VolMusic, Cfg.VolSfx, Cfg.VolVoice, Cfg.VolAmbience, Cfg.VolUi };
        void OnSetting(string key) { if (limiter && (string.IsNullOrEmpty(key) || key == Cfg.Mono)) limiter.Mono = settings.On(Cfg.Mono); foreach (var k in volumeKeys) if (string.IsNullOrEmpty(key) || key == k) SetVolume(k, settings.Get(k, 1f)); }
        void BindSettings() { if (settings == G.Settings) return; if (settings != null) settings.Changed -= OnSetting; settings = G.Settings; if (settings == null) return; settings.Changed += OnSetting; OnSetting(null); }

        void Update()
        {
            BindSettings(); paused = G.Game != null && G.Game.Paused && !(G.Net != null && G.Net.Active); if (AudioListener.pause != paused) AudioListener.pause = paused; AudioListener.volume = mute ? 0f : master;
            dt = paused ? 0f : Mathf.Min(.1f, Time.unscaledDeltaTime); if (notes.Tick(dt, InDanger())) ResolveFourth();
        }

        void LateUpdate()
        {
            var p = G.Player; var cam = p?.Cam; if (!cam) { if (!lastCam || !lastCam.isActiveAndEnabled) lastCam = Camera.main; cam = lastCam; }
            if (cam) { ear.SetPositionAndRotation(cam.transform.position, cam.transform.rotation); earPos = ear.position; }
            if (paused) { bus[(int)Bus.Ui] = busUser[(int)Bus.Ui]; return; } // the slider for the sounds of the menu is heard in the menu of the pause
            worldMute = Mathf.MoveTowards(worldMute, worldMuteTo, worldMuteRate * dt); critDuck = Mathf.MoveTowards(critDuck, critWant, dt * (critWant > critDuck ? 18f : 1.1f)); critWant = Mathf.MoveTowards(critWant, 0, dt * 1.1f); speechDuck = Mathf.MoveTowards(speechDuck, Speaking ? 1 : 0, dt * (Speaking ? 6f : 1.6f));
            float crit = critDuck * (1f - Burial()) * .55f; // at .42 a scrape fourteen metres off stood no higher than the air of the hall
            for (int i = 0; i < bus.Length; i++) bus[i] = busUser[i];
            bus[(int)Bus.Music] *= (1 - crit) * (1 - .5f * speechDuck); bus[(int)Bus.Ambience] *= (1 - crit) * (1 - .35f * speechDuck); bus[(int)Bus.Sfx] *= 1 - crit * .8f; bus[(int)Bus.Body] *= 1 - crit * .7f;
            TickSpace(); TickHouse(); TickVoices(); TickMusic(); TickBody(); TickSpeech();
        }

        /// <summary>How far the building holds its breath for a hunter: wholly when he is close, not at all when he is at the edge of hearing. It used to dip for every scrape, also for those nobody heard, and the air of the corridor pumped without a reason.</summary>
        public static float Nearness(float part) => 1f - Mathf.Clamp01((part - .1f) / .7f);
        static bool InDanger()
        {
            if (G.Player != null && G.Player.Dead) return true; var e = G.Enemies; if (e == null) return false; if (e.AnyoneHunting || e.Threat > .2f) return true;
            var k = e.Peeky; return k != null && (k.PermanentChase || k.State is PeekyState.Approach or PeekyState.Chase or PeekyState.Search or PeekyState.Inspect);
        }
        /// <summary>Eight screaming cabinets bury a scrape (c2.07). The caption still comes.</summary>
        float Burial() { int n = 0; foreach (var v in voices) if (v.Busy && v.Loud) n++; return Mathf.Clamp01(n / 5f); }

        readonly MuteBook quiet = new(); public void WorldMute(float amount, float fade = 1f) => Mute(MuteBook.Story, amount, fade);
        public void Mute(string who, float amount, float fade = 1f) { if (!quiet.Set(who, amount) && Mathf.Abs(worldMuteTo - quiet.Amount) < 1e-4f) return; worldMuteTo = quiet.Amount; worldMuteRate = fade <= .01f ? 1000f : Mathf.Abs(worldMuteTo - worldMute) / fade; if (worldMuteRate < .001f) worldMuteRate = 1000f; }

        void WarnOnce(string key, string text) { if (warned.Add(key)) Debug.LogWarning(text); }

        // ---- captions: "[porcelain scrape]" with the place it came from
        readonly Dictionary<string, float> captionAt = new();
        void Caption(SoundInfo info, Vector3? at)
        {
            if (info.Caption == null || G.Lines == null || G.Settings == null || !G.Settings.On(Cfg.Captions)) return;
            if (at.HasValue && (at.Value - earPos).sqrMagnitude > info.CaptionRange * info.CaptionRange) return;
            if (captionAt.TryGetValue(info.Caption, out var t) && Time.unscaledTime < t) return; captionAt[info.Caption] = Time.unscaledTime + info.CaptionEvery;
            if (!G.Lines.Has(info.Caption)) return; float sec = Mathf.Max(1.4f, Mathf.Min(2.6f, info.CaptionEvery + 1.2f)); G.UI?.Caption(info.Caption, at, sec); Ev.Caption?.Invoke(info.Caption, at, sec); // the UI adds the direction
        }
        static string Text(string id) => G.Lines != null && G.Lines.Has(id) ? G.Lines.Get(id).Text : null;
    }

    /// <summary>Sits on the AudioListener and guards the final mix.</summary>
    [RequireComponent(typeof(AudioListener))]
    public sealed class EarLimiter : MonoBehaviour
    {
        readonly SafetyLimiter core = new(); public float Reduction => core.Reduction; public bool Mono { get => core.Mono; set => core.Mono = value; }
        void Awake() => core.Setup(AudioSettings.outputSampleRate, 2);
        void OnAudioFilterRead(float[] data, int channels) => core.Process(data, channels);
    }
}
