// How a setting is shown and changed. No scene access.
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
namespace OneWatching.UI
{
    public static class SettingText
    {
        public static readonly string[] Groups = { "access", "touch", "controls", "audio", "graphics", "display", "stream" };
        public enum Kind { Switch, Bar, Named, Number, Resolution }
        // settings whose steps have names in the lines: ui_opt_<key>_<value>
        static readonly HashSet<string> named = new() { Cfg.GfxPreset, Cfg.Shadows, Cfg.Aa, Cfg.Textures, Cfg.Reflections };
        public static Kind Of(in Cfg.Def d)
        {
            if (d.Key == Cfg.ResWidth) return Kind.Resolution; if (named.Contains(d.Key)) return Kind.Named; if (d.Min == 0 && d.Max == 1 && d.Step == 1) return Kind.Switch;
            return d.Key is Cfg.Fov or Cfg.FpsCap or Cfg.StreamDelay or Cfg.StreamViewers or Cfg.DynamicLights ? Kind.Number : Kind.Bar;
        }
        /// <summary>Rows of a group in menu order. The height follows the width, and hold-or-toggle rows have their own page.</summary>
        public static IEnumerable<Cfg.Def> Rows(string group) { foreach (var d in Cfg.All) if (d.Group == group && d.Key != Cfg.ResHeight && !IsToggle(d.Key)) yield return d; }
        public static bool IsToggle(string key) => key.StartsWith("toggle_", StringComparison.Ordinal);
        static readonly int[] crowd = { 0, 10, 25, 50, 100, 250, 500, 1000, 2500, 5000, 10000, 25000, 50000, 100000 }; // the only range too wide for even steps
        public const float FpsLeast = 30f;
        public static float Step(in Cfg.Def d, float value, int dir) { if (d.Key == Cfg.StreamViewers) { if (dir > 0) { foreach (int c in crowd) if (c > value) return Mathf.Min(c, d.Max); return d.Max; } for (int i = crowd.Length - 1; i >= 0; i--) if (crowd[i] < value) return Mathf.Max(crowd[i], d.Min); return d.Min; } if (d.Key == Cfg.FpsCap && (dir > 0 ? value < FpsLeast : value <= FpsLeast)) return dir > 0 ? FpsLeast : 0f; /* less than thirty is no limit for the engine, so nobody is offered it */ float s = d.Step <= 0 ? .05f : d.Step; float v = Mathf.Round((value - d.Min) / s) * s + d.Min + dir * s; return Mathf.Clamp((float)Math.Round(v, 3), d.Min, d.Max); }
        /// <summary>Named choices and switches go round; bars stop at the end.</summary>
        public static float Cycle(in Cfg.Def d, float value, int dir) { float v = Step(d, value, dir); return Mathf.Abs(v - value) < 1e-4f ? dir > 0 ? d.Min : d.Max : v; }
        public static float Fill(in Cfg.Def d, float v) => Mathf.InverseLerp(d.Min, d.Max, v);
        public static string Percent(float v) => Mathf.RoundToInt(v * 100) + "%";
        /// <summary>Text for bars and numbers. zero = what 0 means ("Off", "No limit"), or null.</summary>
        public static string Value(in Cfg.Def d, float v, string zero)
        {
            if (v == 0 && zero != null) return zero;
            return d.Key switch { Cfg.Fov => Mathf.RoundToInt(v) + "\u00b0", Cfg.FpsCap or Cfg.StreamViewers or Cfg.DynamicLights => Mathf.RoundToInt(v).ToString(CultureInfo.InvariantCulture), Cfg.StreamDelay => Mathf.RoundToInt(v) + " s", _ => d.Key is Cfg.SensMouse or Cfg.SensPad or Cfg.SensTouch or Cfg.TouchGyroSens ? v.ToString("0.00", CultureInfo.InvariantCulture) : Percent(v) };
        }
        /// <summary>The next window size. sizes are sorted by width; 0 = the size of the screen.</summary>
        public static Vector2Int NextSize(IReadOnlyList<Vector2Int> sizes, Vector2Int now, int dir)
        {
            if (sizes.Count == 0) return Vector2Int.zero; int i = -1; for (int k = 0; k < sizes.Count; k++) if (sizes[k] == now) i = k; if (now == Vector2Int.zero) i = -1;
            int n = i + dir; return n < -1 ? sizes[sizes.Count - 1] : n == -1 || n >= sizes.Count ? Vector2Int.zero : sizes[n];
        }
    }

    /// <summary>Letters for a player without a keyboard, and the rules of a room code.</summary>
    public static class TextEntry
    {
        public const string CodeKeys = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789", AddressKeys = "0123456789.:", NameKeys = "abcdefghijklmnopqrstuvwxyz0123456789_";
        public static string Type(string now, char c, string allowed, int max, bool upper)
        {
            now ??= ""; if (c == '\b') return now.Length > 0 ? now.Substring(0, now.Length - 1) : now; if (upper) c = char.ToUpperInvariant(c); else c = char.ToLowerInvariant(c);
            return now.Length < max && allowed.IndexOf(c) >= 0 ? now + c : now;
        }
    }
}
