using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using OneWatching.PlayerLogic;
namespace OneWatching
{
    /// <summary>What fear does to the picture, the ears and the hands. Narrower, not redder. Never hides something the player must see.</summary>
    sealed class PanicFx : IDisposable
    {
        readonly Volume volume; readonly VolumeProfile profile; readonly Vignette vignette; readonly LensDistortion lens; readonly ChromaticAberration fringe; float p, beat, pulse, rumble, rumbleT; bool motors;
        public PanicFx(Transform parent)
        {
            var g = new GameObject("PanicVolume"); g.transform.SetParent(parent, false); volume = g.AddComponent<Volume>(); volume.isGlobal = true; volume.priority = 30f; volume.weight = 0f; profile = ScriptableObject.CreateInstance<VolumeProfile>(); profile.name = "Panic"; volume.sharedProfile = profile;
            vignette = profile.Add<Vignette>(); vignette.intensity.Override(0.4f); vignette.smoothness.Override(0.55f); vignette.color.Override(new Color(0.01f, 0.012f, 0.02f)); lens = profile.Add<LensDistortion>(); lens.intensity.Override(0f); lens.scale.Override(1f); fringe = profile.Add<ChromaticAberration>(); fringe.intensity.Override(0f);
        }
        public void Tick(float panic, bool torch, bool grabbed, BreathCycle breath, float dt)
        {
            p = Ease.To(p, grabbed ? 1f : panic, panic > p ? 0.25f : 0.9f, dt); bool calm = G.Settings != null && G.Settings.On(Cfg.ReduceFlicker); float k = Mathf.InverseLerp(0.28f, 1f, p);
            // heart: felt in the picture and the hands. The audio director plays the sound of it.
            beat += dt * Mathf.Lerp(1.05f, 2.35f, k); if (beat >= 1f) { beat -= Mathf.Floor(beat); if (k > 0.3f) { pulse = 1f; Rumble(k * 0.16f, 0.07f); } } pulse = Ease.To(pulse, 0f, 0.09f, dt);
            volume.weight = k > 0.001f ? 1f : 0f; vignette.intensity.value = Mathf.Lerp(0.16f, 0.43f, k) + (calm ? 0f : pulse * 0.035f * k); lens.intensity.value = -0.13f * k * k + breath.Volume * 0.012f * k; lens.scale.value = 1f + 0.03f * k * k; fringe.intensity.value = 0.28f * k * k;
            if (rumbleT > 0f && (rumbleT -= dt) <= 0f) StopRumble();
        }
        public void Rumble(float amount, float seconds)
        {
            Buzz.Do(amount, seconds); // a phone in the hand
            float s = G.Settings != null ? G.Settings.Get(Cfg.Rumble, 1f) : 1f; amount *= s; if (amount <= 0.01f || !GameInput.UsingGamepad || Gamepad.current == null || (rumbleT > 0f && amount < rumble)) return; rumble = amount; rumbleT = seconds; motors = true; Gamepad.current.SetMotorSpeeds(amount, amount * 0.6f);
        }
        public void StopRumble() { rumbleT = 0f; rumble = 0f; if (!motors) return; motors = false; Gamepad.current?.SetMotorSpeeds(0f, 0f); }
        public void Dispose() { StopRumble(); if (profile) { foreach (var c in profile.components) if (c) UnityEngine.Object.Destroy(c); UnityEngine.Object.Destroy(profile); } }
    }
}
