using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    /// <summary>Settings without Unity services: defaults, limits and graphics presets.</summary>
    public sealed class SettingsStore
    {
        readonly Dictionary<string, float> v = new(); public event Action<string> Changed;
        static readonly (string key, float low, float mid, float high)[] presets =
        {
            (Cfg.RenderScale, .75f, 1f, 1f), (Cfg.Shadows, 0, 1, 2), (Cfg.Ao, 0, 1, 1), (Cfg.Dust, .25f, .6f, 1f), (Cfg.Aa, 1, 1, 2), (Cfg.Bloom, 1, 1, 1),
            (Cfg.Textures, 1, 2, 2), (Cfg.Reflections, 0, 1, 2), (Cfg.DynamicLights, 3, 4, 6),
        };
        public float Get(string key, float fallback) => v.TryGetValue(key, out var x) ? x : Cfg.TryGet(key, out var d) ? d.Value : fallback;
        public bool On(string key, bool fallback) => Get(key, fallback ? 1 : 0) > 0.5f;
        /// <summary>Clamps, stores and reports. Choosing a preset writes its values; changing one of them makes the preset "custom".</summary>
        public void Set(string key, float x)
        {
            if (float.IsNaN(x) || float.IsInfinity(x)) return;
            if (key == Cfg.GfxPreset) { Preset(Mathf.RoundToInt(x)); return; }
            if (!Put(key, x)) return; Changed?.Invoke(key);
            foreach (var p in presets) if (p.key == key) { if (Put(Cfg.GfxPreset, Matching())) Changed?.Invoke(Cfg.GfxPreset); break; }
        }
        bool Put(string key, float x) { if (Cfg.TryGet(key, out var d)) x = Mathf.Clamp(x, d.Min, d.Max); bool same = Get(key, float.NaN) == x; v[key] = x; return !same; }
        void Preset(int n)
        {
            n = Mathf.Clamp(n, -1, 2); bool changed = Put(Cfg.GfxPreset, n);
            if (n >= 0) foreach (var p in presets) if (Put(p.key, n == 0 ? p.low : n == 1 ? p.mid : p.high)) Changed?.Invoke(p.key);
            if (changed) Changed?.Invoke(Cfg.GfxPreset);
        }
        int Matching() { for (int n = 0; n < 3; n++) { bool all = true; foreach (var p in presets) if (Mathf.Abs(Get(p.key, -99) - (n == 0 ? p.low : n == 1 ? p.mid : p.high)) > .001f) { all = false; break; } if (all) return n; } return -1; }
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
