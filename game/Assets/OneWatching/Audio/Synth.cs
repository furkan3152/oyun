using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Audio
{
    /// <summary>Small physical-model synthesiser. It voices the repair hardware and the jingle, and stands in for any essential sound whose recording is missing,
    /// so that a scrape or a heartbeat is never silent. Clips are made once, on first use.</summary>
    public static class Synth
    {
        public const int Rate = 48000; const float Tau = 6.2831853f;
        sealed class Buf
        {
            public readonly float[] D; readonly System.Random r; public Buf(float sec, string seed) { D = new float[Mathf.Max(64, (int)(sec * Rate))]; int h = 17; foreach (char c in seed) h = h * 31 + c; r = new System.Random(h); }
            public float N => (float)(r.NextDouble() * 2 - 1); public float U(float a, float b) => a + (float)r.NextDouble() * (b - a);
            /// <summary>Struck body: decaying partials.</summary>
            public Buf Hit(float t, float amp, float f0, float decay, params float[] ratios)
            {
                int s = (int)(t * Rate); for (int k = 0; k < ratios.Length; k++)
                { float f = f0 * ratios[k] * U(.994f, 1.006f), a = amp / (1 + k * .7f), tau = decay / (1 + k * .55f), ph = U(0, Tau); if (f > 20000) continue; for (int i = s; i < D.Length; i++) { float x = (i - s) / (float)Rate; float e = Mathf.Exp(-x / tau); if (e < .0008f) break; D[i] += a * e * Mathf.Sin(ph + Tau * f * x) * Mathf.Min(1, x * 2500); } }
                return this;
            }
            /// <summary>Band-passed noise with an attack and a decay.</summary>
            public Buf Noise(float t, float len, float amp, float centre, float q, float attack = .001f, float tremHz = 0, float slide = 1f)
            {
                int s = (int)(t * Rate), e = Mathf.Min(D.Length, s + (int)(len * Rate)); float lo = 0, bp = 0; float damp = 1f / Mathf.Max(.5f, q);
                for (int i = Mathf.Max(0, s); i < e; i++)
                { float x = (i - s) / (float)Rate, u = x / len, f = 2 * Mathf.Sin(Mathf.PI * Mathf.Min(centre * Mathf.Pow(slide, u), 11000) / Rate); lo += f * bp; float hp = N - lo - damp * bp; bp += f * hp; float g = Mathf.Min(1, x / attack) * (1 - u) * (1 - u); if (tremHz > 0) g *= .55f + .45f * Mathf.Sin(Tau * tremHz * x); D[i] += bp * g * amp * damp * 1.6f; }
                return this;
            }
            /// <summary>Tone with vibrato and a pitch slide.</summary>
            public Buf Tone(float t, float len, float amp, float f0, float f1, float odd = 0, float attack = .01f, float release = .04f)
            {
                int s = (int)(t * Rate), n = (int)(len * Rate); double ph = 0; for (int i = 0; i < n && s + i < D.Length; i++)
                { float u = i / (float)n; ph += Mathf.Lerp(f0, f1, u) / Rate; float w = Tau * (float)(ph % 1.0); float g = Mathf.Min(1, i / (attack * Rate)) * Mathf.Min(1, (n - i) / (release * Rate)); D[s + i] += amp * g * (Mathf.Sin(w) + odd * (Mathf.Sin(3 * w) / 3 + Mathf.Sin(5 * w) / 5)); }
                return this;
            }
            public Buf LowPass(float hz) { float k = 1 - Mathf.Exp(-Tau * hz / Rate), y = 0; for (int i = 0; i < D.Length; i++) D[i] = y += (D[i] - y) * k; return this; }
            /// <summary>Folds the tail onto the head so the loop has no seam.</summary>
            public float[] Seamless(float fade) { int f = (int)(fade * Rate), n = D.Length - f; var o = new float[n]; Array.Copy(D, o, n); for (int i = 0; i < f; i++) { float a = i / (float)f; o[i] = D[i] * Mathf.Sqrt(a) + D[n + i] * Mathf.Sqrt(1 - a); } return o; }
            public float[] Peak(float p) => Scale(D, p);
        }
        static float[] Scale(float[] d, float p) { float m = 1e-5f, dc = 0; foreach (var x in d) dc += x; dc /= d.Length; for (int i = 0; i < d.Length; i++) { d[i] -= dc; m = Mathf.Max(m, Mathf.Abs(d[i])); } for (int i = 0; i < d.Length; i++) d[i] *= p / m; int f = Mathf.Min(240, d.Length / 4); for (int i = 0; i < f; i++) d[d.Length - 1 - i] *= i / (float)f; return d; }
        static float[] Loop(Buf b, float p, float fade = .4f) { var d = b.Seamless(fade); float m = 1e-5f; foreach (var x in d) m = Mathf.Max(m, Mathf.Abs(x)); for (int i = 0; i < d.Length; i++) d[i] *= p / m; return d; }
        static float Hz(int midi) => 440f * Mathf.Pow(2, (midi - 69) / 12f);

        static readonly float[] Steel = { 1, 2.76f, 5.4f, 8.93f }, Plate = { 1, 1.59f, 2.14f, 2.65f, 3.5f, 4.1f }, Porcelain = { 1, 1.47f, 2.09f, 2.56f, 3.63f, 5.1f }, Plastic = { 1, 1.8f, 3.1f }, Bell = { 1, 2.0f, 3.01f, 4.2f };

        /// <summary>PCM for a name, or null when this name is not one the synthesiser knows. Pure: also used by the tests.</summary>
        public static float[] Render(string n)
        {
            if (n.StartsWith("jingle_", StringComparison.Ordinal)) return Jingle(n);
            Buf B(float s) => new(s, n);
            switch (n)
            {
                // ---- hands on hardware
                case "mg_grab": return B(.09f).Noise(0, .05f, .5f, 900, 1.2f).Hit(0, .3f, 240, .02f, Plastic).Peak(.35f);
                case "mg_drop": return B(.2f).Noise(0, .07f, .4f, 700, 1).Hit(.004f, .5f, 180, .03f, Plastic).Hit(.075f, .2f, 210, .02f, Plastic).Peak(.4f);
                case "mg_wire_seat": return B(.16f).Hit(0, .6f, 1900, .02f, Steel).Hit(.018f, .5f, 980, .03f, Steel).Noise(0, .03f, .4f, 4200, 1).Peak(.5f);
                case "mg_screw": return B(.07f).Hit(0, .5f, 2600, .009f, Steel).Noise(0, .05f, .5f, 3300, 3, .004f, 140).Peak(.32f);
                case "mg_tight": return B(.22f).Noise(0, .09f, .5f, 2100, 5, .01f, 95, 1.4f).Hit(.09f, .9f, 1240, .05f, Steel).Hit(.09f, .5f, 310, .05f, Plastic).Peak(.6f);
                case "mg_spark": { var b = B(.55f).Tone(0, .16f, .5f, 120, 118, 1).Noise(0, .3f, 1, 5200, .7f, .0005f, 60); for (int i = 0; i < 9; i++) b.Noise(b.U(.02f, .4f), .02f, .8f, b.U(3000, 9000), 1); return b.Hit(0, .7f, 420, .05f, Plate).Peak(.85f); }
                case "mg_fuse_pull": return B(.16f).Noise(0, .06f, .6f, 1500, 2, .02f).Hit(.055f, .9f, 1450, .022f, Steel).Hit(.055f, .4f, 520, .03f, Plastic).Peak(.55f);
                case "mg_fuse_in": return B(.2f).Hit(0, .5f, 1100, .02f, Steel).Hit(.045f, 1, 760, .035f, Steel).Noise(.045f, .03f, .6f, 2600, 1).Peak(.65f);
                case "mg_fuse_blow": return B(.7f).Noise(0, .12f, 1.2f, 2400, .6f, .0003f).Hit(0, 1, 95, .09f, Plate).Hit(.002f, .6f, 2900, .12f, Bell).Noise(.08f, .5f, .2f, 5000, 1).Peak(.9f);
                case "mg_breaker": return B(.24f).Hit(0, .4f, 700, .02f, Plastic).Hit(.022f, 1, 190, .05f, Plate).Noise(.022f, .05f, .8f, 1300, .8f).Hit(.03f, .4f, 1650, .03f, Steel).Peak(.7f);
                case "mg_main": return B(.9f).Hit(0, .4f, 520, .04f, Steel).Hit(.07f, 1.2f, 74, .2f, Plate).Noise(.07f, .16f, 1, 700, .7f).Hit(.075f, .5f, 390, .22f, Plate).Hit(.16f, .3f, 880, .06f, Steel).Peak(.92f);
                case "mg_trip": return B(1.1f).Hit(0, 1.2f, 88, .16f, Plate).Noise(0, .2f, 1, 1100, .6f).Hit(.01f, .7f, 610, .16f, Plate).Hit(.12f, .5f, 160, .1f, Plate).Noise(.1f, .7f, .18f, 3500, 1, .01f, 50).Peak(.95f);
                case "mg_valve": return B(.26f).Noise(0, .24f, .8f, 1150, 9, .05f, 38, 1.12f).Noise(0, .2f, .25f, 420, 5, .04f, 21).Peak(.42f);
                case "mg_relief": { var b = B(2.1f).Noise(0, 2f, 1, 4200, 1.1f, .02f).Tone(0, 1.7f, .35f, 2350, 2180, .3f, .05f, .5f).Tone(0, 1.7f, .22f, 2810, 2590, .2f, .05f, .5f); return b.Peak(.9f); }
                case "mg_key": case "mg_key_soft": case "keypad_key": return B(.1f).Hit(0, .7f, 340, .016f, Plastic).Noise(0, .02f, .5f, 2200, 1).Tone(.004f, .05f, .16f, 1240, 1240, .3f, .002f, .01f).Peak(.45f);
                case "mg_key_wrong": return B(.62f).Tone(0, .2f, .6f, 196, 194, 1, .003f, .02f).Tone(.28f, .28f, .6f, 185, 182, 1, .003f, .03f).LowPass(2600).Peak(.6f);
                case "mg_key_ok": return B(.7f).Tone(0, .09f, .4f, 988, 988, .25f, .003f, .02f).Hit(.16f, 1, 120, .07f, Plate).Hit(.165f, .6f, 940, .06f, Steel).Noise(.16f, .06f, .5f, 1800, 1).Peak(.7f);
                case "mg_lockout": return B(.34f).Tone(0, .15f, .5f, 2050, 2050, .4f, .002f, .01f).Tone(.18f, .15f, .5f, 1630, 1630, .4f, .002f, .01f).Peak(.7f);
                case "mg_knob": return B(.05f).Hit(0, .6f, 1500, .007f, Plastic).Noise(0, .02f, .3f, 3000, 2).Peak(.26f);
                case "mg_howl": return B(1.0f).Tone(0, .95f, .6f, 640, 2900, .35f, .12f, .12f).Tone(.05f, .85f, .3f, 655, 2990, .35f, .12f, .12f).Noise(0, .9f, .2f, 3000, 2, .1f).Peak(.8f);
                case "mg_lock": return B(.5f).Tone(0, .4f, .25f, 60, 60, 1, .02f, .2f).Hit(0, .9f, 260, .04f, Plate).Hit(.05f, .5f, 1330, .04f, Steel).Peak(.55f);
                case "mg_ratchet": return B(.12f).Hit(0, 1, 880, .024f, Steel).Hit(.012f, .6f, 240, .03f, Plate).Noise(0, .03f, .7f, 2500, 1).Peak(.7f);
                case "mg_crank_turn": return B(.42f).Noise(0, .38f, .8f, 520, 6, .08f, 19, 1.3f).Noise(0, .36f, .3f, 1700, 8, .1f, 27).Hit(.3f, .25f, 130, .08f, Plate).Peak(.55f);
                case "mg_crank_slip": { var b = B(1.0f); for (int i = 0; i < 7; i++) b.Hit(i * .055f, 1 - i * .1f, 700 - i * 25, .03f, Steel); return b.Hit(.4f, 1.3f, 92, .2f, Plate).Hit(.402f, .8f, 540, .18f, Plate).Peak(.95f); }
                case "mg_film_snap": return B(.14f).Hit(0, .5f, 2100, .012f, Plastic).Hit(.02f, .7f, 1350, .02f, Steel).Noise(0, .05f, .4f, 5200, 1).Peak(.45f);
                case "mg_film_slip": { var b = B(.8f); for (int i = 0; i < 12; i++) b.Noise(i * .052f + b.U(0, .01f), .04f, 1 - i * .05f, 1900, 1.1f); return b.Peak(.7f); }
                case "mg_gate": return B(.3f).Hit(0, .5f, 640, .03f, Steel).Hit(.09f, 1, 410, .04f, Plate).Noise(.09f, .03f, .6f, 2000, 1).Peak(.6f);
                case "mg_bite": { var b = B(.55f).Noise(0, .12f, .8f, 1500, .7f, .004f); for (int i = 0; i < 16; i++) b.Noise(b.U(.02f, .4f), .03f, b.U(.2f, .7f), b.U(900, 3800), 1.2f); return b.LowPass(4200).Peak(.6f); }
                case "mg_choke": return B(.6f).Noise(0, .16f, 1, 760, 2.5f, .01f, 32).Noise(.24f, .2f, .8f, 640, 2.5f, .01f, 28).LowPass(2500).Peak(.7f);
                case "mg_done": return B(.5f).Hit(0, .8f, 150, .07f, Plate).Hit(.02f, .5f, 620, .1f, Steel).Tone(.06f, .4f, .12f, 120, 120, .6f, .1f, .2f).Peak(.6f);
                case "mg_paper": { var b = B(.42f); for (int i = 0; i < 10; i++) b.Noise(b.U(0, .32f), .06f, b.U(.3f, .9f), b.U(2500, 7000), .9f, .008f); return b.Peak(.35f); }
                case "mg_hum": { var b = B(4.4f).Tone(0, 4.4f, .5f, 120, 120, .5f, .001f, .001f).Tone(0, 4.4f, .2f, 60, 60, 0, .001f, .001f); b.Noise(0, 4.4f, .05f, 3500, 1, .001f); return Loop(b, .25f); }
                case "mg_hiss": { var b = B(4.4f); for (int i = 0; i < b.D.Length; i++) b.D[i] = b.N; b.LowPass(7000); return Loop(b, .3f); }
                case "mg_reel": { var b = B(2.4f); for (int i = 0; i < 57; i++) b.Hit(i / 24f, .8f, 1150 + 90 * (i % 2), .008f, Steel).Noise(i / 24f, .02f, .5f, 2600, 1); return Loop(b.Tone(0, 2.4f, .06f, 96, 96, 1, .001f, .001f), .4f, 1f / 6f); }
                // ---- stand-ins for essential sounds
                case "scrape": case "mannequin_step": case "mannequin_scrape": { var b = B(.62f); b.Noise(0, .46f, 1, 2350, 7, .03f, 71, .82f).Noise(.02f, .42f, .6f, 3900, 9, .04f, 113, .86f); return b.Hit(.43f, .9f, 1480, .06f, Porcelain).Hit(.43f, .5f, 300, .04f, Plastic).Peak(.8f); }
                case "lens": case "lens_focus": return B(.62f).Tone(0, .42f, .3f, 410, 655, .8f, .03f, .05f).Noise(0, .42f, .3f, 2600, 5, .03f, 88, 1.4f).Hit(.47f, 1, 2300, .01f, Steel).Hit(.485f, .6f, 1500, .012f, Plastic).Peak(.6f);
                case "body_lub": return B(.24f).Tone(0, .2f, 1, 62, 41, 0, .008f, .14f).Noise(0, .05f, .2f, 160, 1).LowPass(180).Peak(.85f);
                case "body_dub": return B(.2f).Tone(0, .15f, 1, 74, 50, 0, .006f, .1f).LowPass(210).Peak(.55f);
                case "body_in": case "breath_in_slow": case "breath_in_close": return B(.95f).Noise(0, .55f, .6f, 1500, 1.6f, .28f, 0, 1.5f).Noise(.28f, .5f, .5f, 2600, 2f, .2f).LowPass(5200).Peak(.4f);
                case "body_out": case "breath_out_slow": case "breath_out": return B(1.2f).Noise(0, 1.1f, .8f, 950, 1.4f, .09f, 0, .6f).LowPass(3200).Peak(.42f);
                case "body_gasp": return B(1.1f).Noise(0, .3f, 1, 1500, 1.8f, .02f, 0, 1.5f).Noise(.38f, .7f, .7f, 900, 1.4f, .06f, 0, .6f).LowPass(4800).Peak(.6f);
                case "amb_tone": { var b = B(9f); for (int i = 0; i < b.D.Length; i++) b.D[i] = b.N; b.LowPass(260).LowPass(420); return Loop(b, .22f, 1.5f); }
                case "amb_air": { var b = B(9f); for (int i = 0; i < b.D.Length; i++) b.D[i] = b.N * (1 + .3f * Mathf.Sin(Tau * i / Rate / 7.5f)); b.LowPass(900).LowPass(1400); return Loop(b, .2f, 1.5f); }
                case "amb_hum": { var b = B(4.4f).Tone(0, 4.4f, .4f, 120, 120, .7f, .001f, .001f).Tone(0, 4.4f, .12f, 240, 240, .6f, .001f, .001f); return Loop(b, .16f); }
                case "ui_click": return B(.06f).Hit(0, .7f, 900, .01f, Plastic).Peak(.4f);
            }
            return null;
        }

        // jingle_<timbre>_<note 1..4>; timbres: toy, chime, box, phone
        static float[] Jingle(string n)
        {
            int cut = n.LastIndexOf('_'); if (cut < 7 || !int.TryParse(n.Substring(cut + 1), out int k) || k < 1 || k > 4) return null; string t = n.Substring(7, cut - 7); int m = FourNotes.Midi[k - 1]; float f = Hz(m);
            return t switch
            {
                "chime" => new Buf(2.6f, n).Hit(0, 1, f / 2, .9f, 1, 2, 3.01f, 5.2f).Noise(0, .02f, .2f, 1800, 1).LowPass(3800).Peak(.6f),
                "box" => new Buf(1.9f, n).Hit(0, 1, f * 2, .5f, 1, 3.0f, 6.1f).Noise(0, .012f, .5f, 5200, 1).Hit(0, .15f, 420, .02f, Plastic).Peak(.5f),
                "phone" => new Buf(.42f, n).Tone(0, .34f, .6f, f * 2, f * 2, .5f, .004f, .05f).LowPass(5200).Peak(.4f),
                _ => new Buf(.7f, n).Tone(0, .42f, .5f, f * 2 * 1.004f, f * 2 * .997f, .9f, .012f, .12f).Noise(0, .03f, .2f, 1500, 1).LowPass(4600).Peak(.5f), // a tired toy with a tiny speaker
            };
        }

        static readonly Dictionary<string, AudioClip> clips = new(); static readonly HashSet<string> none = new();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() { clips.Clear(); none.Clear(); }
        public static AudioClip Clip(string name)
        {
            if (clips.TryGetValue(name, out var c) && c) return c; if (none.Contains(name)) return null;
            var d = Render(name); if (d == null) { none.Add(name); return null; }
            c = AudioClip.Create("syn_" + name, d.Length, 1, Rate, false); c.SetData(d, 0); clips[name] = c; return c;
        }
    }
}
