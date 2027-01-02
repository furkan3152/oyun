using System;
using Newtonsoft.Json.Linq;
using UnityEngine;
namespace OneWatching.World
{
    /// <summary>How the sky looks in a state of the night: amounts of light, not colours of a screen. In lighting.json under "sky": "dome", and under "later" what the same sky has become when the scene lets time pass.</summary>
    public struct Skies
    {
        /// <summary>over his head; over the roofs; the light of a town that is somewhere else; where the morning comes from</summary>
        public Color Top, Edge, Town, Rise;
        /// <summary>share covered by thin cloud; how fast it gets dark upwards; the red lamp on the mast; how much air stands in front of far roofs (0 = black outline)</summary>
        public float Cloud, Fall, Lamp, Haze;
        public static Skies Lerp(in Skies a, in Skies b, float t) => new() { Top = Color.Lerp(a.Top, b.Top, t), Edge = Color.Lerp(a.Edge, b.Edge, t), Town = Color.Lerp(a.Town, b.Town, t), Rise = Color.Lerp(a.Rise, b.Rise, t), Cloud = Mathf.Lerp(a.Cloud, b.Cloud, t), Fall = Mathf.Lerp(a.Fall, b.Fall, t), Lamp = Mathf.Lerp(a.Lamp, b.Lamp, t), Haze = Mathf.Lerp(a.Haze, b.Haze, t) };
        static Color Hex(JToken t, Color d, float k) { string s = t != null ? (string)t : null; return s is { Length: 7 } && s[0] == '#' && int.TryParse(s.Substring(1), System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out int v) ? WorldManifest.Linear(new Color((v >> 16 & 255) / 255f, (v >> 8 & 255) / 255f, (v & 255) / 255f)) * k : d; }
        static float F(JToken t, float d) => t == null || t.Type == JTokenType.Null ? d : (float)t;
        /// <summary>What is not named stays as in d. null: no such sky.</summary>
        public static Skies? Parse(JToken t, in Skies d)
        {
            if (t is not JObject o) return null; float k = F(o["level"], 1); return new Skies { Top = Hex(o["top"], d.Top, k), Edge = Hex(o["edge"], d.Edge, k), Town = Hex(o["town"], d.Town, k), Rise = Hex(o["rise"], d.Rise, k), Cloud = Mathf.Clamp01(F(o["cloud"], d.Cloud)), Fall = Mathf.Clamp(F(o["fall"], d.Fall), .5f, 20), Lamp = Mathf.Max(0, F(o["lamp"], d.Lamp)), Haze = Mathf.Clamp01(F(o["haze"], d.Haze)) };
        }
        static Color L(float r, float g, float b) => new(r, g, b, 1);
        /// <summary>For a state that says nothing about it: the evening of the last opening hour, a false morning without a sun, and for the rest the same covered night.</summary>
        public static Skies Of(LightPreset p) => p switch
        {
            LightPreset.Open => new Skies { Top = L(.10f, .15f, .23f), Edge = L(.52f, .36f, .24f), Town = L(.10f, .05f, .02f), Rise = L(.02f, .02f, .03f), Cloud = .6f, Fall = 4, Lamp = .5f, Haze = .12f },
            LightPreset.FakeMorning => new Skies { Top = L(.80f, .68f, .52f), Edge = L(.95f, .80f, .60f), Town = Color.black, Rise = Color.black, Cloud = 0, Fall = 3, Lamp = 0, Haze = .6f },
            _ => new Skies { Top = L(.0024f, .0028f, .0042f), Edge = L(.0080f, .0073f, .0066f), Town = L(.0190f, .0112f, .0058f), Rise = Color.black, Cloud = .55f, Fall = 7, Lamp = .5f, Haze = .035f },
        };
        /// <summary>What falls from it on open ground, and what comes back from wet ground.</summary>
        public Color Light { get { var c = Top * .55f + Edge * .30f + Town * .05f + Rise * .14f; c.a = 1; return c; } } public Color Back { get { var c = Light * .35f; c.a = 1; return c; } }
    }
}
