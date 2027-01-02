using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    /// <summary>Settings without Unity services: defaults, limits and graphics presets.</summary>
    public sealed class SettingsStore
    {
        readonly Dictionary<string, float> v = new(); public event Action<string> Changed;
        /// <summary>The presets are those of a phone. The numbers of all presets are in Tiers.</summary>
        public bool Phone;
        public float Get(string key, float fallback) => v.TryGetValue(key, out var x) ? x : Cfg.TryGet(key, out var d) ? d.Value : fallback;
        public bool On(string key, bool fallback) => Get(key, fallback ? 1 : 0) > 0.5f;
        /// <summary>Clamps, stores and reports. Choosing a preset writes its values; changing one of them makes the preset "custom".</summary>
        public void Set(string key, float x)
        {
            if (float.IsNaN(x) || float.IsInfinity(x)) return;
            if (key == Cfg.GfxPreset) { Preset(Mathf.RoundToInt(x)); return; }
            if (!Put(key, x)) return; Changed?.Invoke(key);
            if (Array.IndexOf(Tiers.Keys, key) >= 0 && Put(Cfg.GfxPreset, Matching())) Changed?.Invoke(Cfg.GfxPreset);
        }
        bool Put(string key, float x) { if (Cfg.TryGet(key, out var d)) x = Mathf.Clamp(x, d.Min, d.Max); bool same = Get(key, float.NaN) == x; v[key] = x; return !same; }
        void Preset(int n)
        {
            n = Mathf.Clamp(n, -1, 2); if (n >= Tiers.Presets(Phone)) n = 0; /* a phone has two: after the better one the menu goes round */ bool changed = Put(Cfg.GfxPreset, n);
            if (n >= 0) { var t = Tiers.Of(Phone, n); for (int i = 0; i < Tiers.Keys.Length; i++) if (Put(Tiers.Keys[i], t.Values[i])) Changed?.Invoke(Tiers.Keys[i]); }
            if (changed) Changed?.Invoke(Cfg.GfxPreset);
        }
        int Matching() { for (int n = 0; n < Tiers.Presets(Phone); n++) { var t = Tiers.Of(Phone, n); bool all = true; for (int i = 0; i < Tiers.Keys.Length && all; i++) all = Mathf.Abs(Get(Tiers.Keys[i], -99) - t.Values[i]) <= .001f; if (all) return n; } return -1; }
        public void ResetGroup(string group) { foreach (var d in Cfg.All) if (d.Group == group) { if (d.Key == Cfg.GfxPreset) Preset((int)d.Value); else Set(d.Key, d.Value); } }
        public string ToText() => SaveJson.Text(v, true);
        public void Load(Dictionary<string, float> d) { v.Clear(); if (d != null) foreach (var (k, x) in d) if (!float.IsNaN(x) && !float.IsInfinity(x)) v[k] = Cfg.TryGet(k, out var c) ? Mathf.Clamp(x, c.Min, c.Max) : x; }
        public bool Empty => v.Count == 0;

        /// <summary>First start: which preset fits this machine.</summary>
        public static int Guess(string gpu, int vramMb, int cores)
        {
            gpu = (gpu ?? "").ToLowerInvariant();
            if (gpu.Contains("llvmpipe") || gpu.Contains("swiftshader") || gpu.Contains("basic render") || gpu.Contains("intel") && !gpu.Contains("arc a") && !gpu.Contains("arc b") || vramMb < 2600 || cores < 4) return 0;
            return vramMb >= 7600 ? 2 : 1;
        }
    }
}
