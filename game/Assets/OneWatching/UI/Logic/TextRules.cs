// Pure text rules of the interface: numbers, time, prompts, subtitle splitting. No scene access.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;
namespace OneWatching.UI
{
    public static class Num
    {
        /// <summary>12345 -> "12,345". Always English grouping, whatever the system language is.</summary>
        public static string Group(int n) => n.ToString("#,0", CultureInfo.InvariantCulture);
        /// <summary>"3 views", "1 view", "40K views", "2.1M views" the way a video site rounds.</summary>
        public static string Short(long n)
        {
            if (n < 1000) return n.ToString(CultureInfo.InvariantCulture);
            double v = n >= 1000000 ? n / 1e6 : n / 1e3; string u = n >= 1000000 ? "M" : "K"; v = Math.Floor(v * 10) / 10;
            return (v >= 100 ? Math.Floor(v).ToString("0", CultureInfo.InvariantCulture) : v.ToString("0.#", CultureInfo.InvariantCulture)) + u;
        }
        /// <summary>Camcorder counter: 0:02:13.</summary>
        public static string Timecode(float s) { int t = Mathf.Max(0, (int)s); return $"{t / 3600}:{t / 60 % 60:00}:{t % 60:00}"; }
        /// <summary>0:42, 12:03, 1:02:03 as on a player bar.</summary>
        public static string Clip(float s) { int t = Mathf.Max(0, (int)s); return t >= 3600 ? $"{t / 3600}:{t / 60 % 60:00}:{t % 60:00}" : $"{t / 60}:{t % 60:00}"; }
        /// <summary>Speedrun: 1:02:03.45, 2:03.45, 3.45.</summary>
        public static string Run(double s)
        {
            if (s < 0) s = 0; long c = (long)Math.Floor(s * 100 + 1e-6); long h = c / 360000, m = c / 6000 % 60, sec = c / 100 % 60, f = c % 100;
            return h > 0 ? $"{h}:{m:00}:{sec:00}.{f:00}" : m > 0 ? $"{m}:{sec:00}.{f:00}" : $"{sec}.{f:00}";
        }
        /// <summary>Split difference: "-1.2", "+1:03.4", "+0.0".</summary>
        public static string Delta(double d)
        {
            double a = Math.Abs(d); long t = (long)Math.Round(a * 10); string b = t >= 600 ? $"{t / 600}:{t % 600 / 10:00}.{t % 10}" : $"{t / 10}.{t % 10}";
            return (d < 0 && t > 0 ? "-" : "+") + b;
        }
        /// <summary>"4.2": how long he looked. Never rounds a real look down to 0.0.</summary>
        public static string Looked(float s) => Mathf.Max(0.1f, Mathf.Floor(s * 10f + 0.001f) / 10f).ToString("0.0", CultureInfo.InvariantCulture);
        /// <summary>Fills the {names} of a line in the order they appear. Never throws on a bad translation.</summary>
        public static string Fill(string format, params object[] a)
        {
            if (string.IsNullOrEmpty(format)) return "";
            var sb = new StringBuilder(); var names = new List<string>();
            for (int i = 0; i < format.Length; i++)
            {
                int e = format[i] == '{' ? format.IndexOf('}', i) : -1; if (e < 0) { sb.Append(format[i]); continue; }
                string n = format.Substring(i + 1, e - i - 1); int k = names.IndexOf(n); if (k < 0) { k = names.Count; names.Add(n); } if (k < a.Length) sb.Append(Convert.ToString(a[k], CultureInfo.InvariantCulture)); i = e;
            }
            return sb.ToString();
        }
    }

    /// <summary>Prompt text with keys in it: "[E] Take his hand", "[Hold breath]", "{Film} Stop recording". A text without any key gets the interact key in front.</summary>
    public static class PromptText
    {
        public struct Part { public bool Key; public string Text; }
        static readonly Dictionary<string, GameAction> alias = new(StringComparer.OrdinalIgnoreCase)
        {
            ["e"] = GameAction.Interact, ["interact"] = GameAction.Interact, ["use"] = GameAction.Interact, ["film"] = GameAction.Film, ["rec"] = GameAction.Film, ["pose"] = GameAction.Pose, ["hold breath"] = GameAction.HoldBreath, ["holdbreath"] = GameAction.HoldBreath,
            ["breathe"] = GameAction.Breathe, ["space"] = GameAction.HoldBreath, ["phone"] = GameAction.Phone, ["tab"] = GameAction.Phone, ["flashlight"] = GameAction.Flashlight, ["f"] = GameAction.Flashlight, ["run"] = GameAction.Run, ["crouch"] = GameAction.Crouch,
            ["peek"] = GameAction.Peek, ["look back"] = GameAction.LookBack, ["lookback"] = GameAction.LookBack, ["throw"] = GameAction.Throw, ["skip"] = GameAction.Skip, ["move"] = GameAction.Move, ["look"] = GameAction.Look, ["pause"] = GameAction.Pause, ["esc"] = GameAction.Pause, ["talk"] = GameAction.Talk,
        };
        public static bool TryAction(string token, out GameAction a) => alias.TryGetValue(token.Trim(' ', '{', '}'), out a);
        public static List<Part> Parse(string text, Func<GameAction, string> label)
        {
            var r = new List<Part>(); if (string.IsNullOrWhiteSpace(text)) return r;
            var sb = new StringBuilder(); bool anyKey = false;
            void Flush() { var t = sb.ToString().Trim(); sb.Clear(); if (t.Length > 0) r.Add(new Part { Text = t }); }
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i]; char close = c == '[' ? ']' : c == '{' ? '}' : '\0'; int end = close == '\0' ? -1 : text.IndexOf(close, i + 1);
                if (end > i + 1) { string tok = text.Substring(i + 1, end - i - 1); Flush(); r.Add(new Part { Key = true, Text = TryAction(tok, out var a) ? label(a) : tok }); anyKey = true; i = end; }
                else sb.Append(c);
            }
            Flush(); if (!anyKey) r.Insert(0, new Part { Key = true, Text = label(GameAction.Interact) });
            return r;
        }
    }

    /// <summary>Cuts a long spoken line into readable pieces: at a sentence end if possible, else at a comma, else at a space. Every piece stays as long as its words need, and longer when the voice takes longer.</summary>
    public static class SubtitleSplit
    {
        /// <summary>About 185 words a minute, and a moment to find the line and see whose it is. The words are only written: this is the time the player gets, whatever the voice does.</summary>
        public static float ReadTime(string text) { int n = Words(text); return n == 0 ? 0f : Mathf.Max(1.25f, 0.65f + 0.325f * n); }
        public static int Words(string text) { int n = 0; bool on = false; foreach (char c in text ?? "") { bool w = !char.IsWhiteSpace(c); if (w && !on) n++; on = w; } return n; }
        public static List<(string text, float seconds)> Split(string text, float seconds, int maxChars = 84)
        {
            var r = new List<(string, float)>(); text = (text ?? "").Trim(); if (text.Length == 0) return r;
            var p = new List<string>(); string rest = text;
            while (rest.Length > maxChars)
            {
                int cut = Best(rest, maxChars); p.Add(rest.Substring(0, cut).Trim()); rest = rest.Substring(cut).Trim();
            }
            if (rest.Length > 0) p.Add(rest);
            float need = 0; foreach (var x in p) need += ReadTime(x);
            float stretch = Mathf.Max(1f, seconds / need); foreach (var x in p) r.Add((x, ReadTime(x) * stretch));
            return r;
        }
        static int Best(string s, int max)
        {
            int lo = max / 3, comma = -1, space = -1;
            for (int i = Mathf.Min(max, s.Length - 1); i > 0; i--)
            {
                if (s[i] != ' ') continue; char b = s[i - 1];
                if (i >= lo && (b == '.' || b == '?' || b == '!' || b == '\u201d' || (b == '"' && i > 1 && ".?!".IndexOf(s[i - 2]) >= 0))) return i;
                if (comma < 0 && i >= lo && (b == ',' || b == ';' || b == ':' || b == '\u2014')) comma = i;
                if (space < 0) space = i;
            }
            return comma > 0 ? comma : space > 0 ? space : max;
        }
    }

    /// <summary>Where a sound comes from, in words and as an angle for the small pointer.</summary>
    public static class SoundDirection
    {
        public enum Side { Here, Ahead, Right, Behind, Left, Above, Below }
        /// <summary>Signed angle in degrees on the floor: 0 ahead, 90 right, 180 behind, -90 left.</summary>
        public static float Angle(Vector3 eye, Vector3 forward, Vector3 sound)
        {
            Vector3 d = sound - eye; float a = Mathf.Atan2(d.x, d.z) - Mathf.Atan2(forward.x, forward.z); a *= Mathf.Rad2Deg;
            while (a > 180f) a -= 360f; while (a <= -180f) a += 360f; return a;
        }
        public static Side Of(Vector3 eye, Vector3 forward, Vector3 sound)
        {
            Vector3 d = sound - eye; float flat = Mathf.Sqrt(d.x * d.x + d.z * d.z);
            if (d.y > 2.2f && d.y > flat * 0.45f) return Side.Above; if (d.y < -3.4f && -d.y > flat * 0.45f) return Side.Below; // a sound on the floor beside you is not "below"
            if (flat < 0.6f) return Side.Here;
            float a = Angle(eye, forward, sound), m = Mathf.Abs(a);
            return m <= 35f ? Side.Ahead : m >= 135f ? Side.Behind : a > 0 ? Side.Right : Side.Left;
        }
        public static bool Close(Vector3 eye, Vector3 sound) => (sound - eye).sqrMagnitude < 25f;
    }
}
