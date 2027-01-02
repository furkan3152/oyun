using System;
using UnityEngine;
namespace OneWatching.Audio
{
    /// <summary>The living part of the crackle. Every recorded voice is already broken by the thing it is heard through; this breaks it further while he is afraid or the yellow one is near.
    /// It only ever eats and cracks the voice that is there: no voice, no sound. Runs on the audio thread, makes no garbage, and with Strength 0 it changes nothing.</summary>
    public sealed class VoiceCrackle
    {
        /// <summary>0..1, set from the game.</summary>
        public volatile float Strength;
        float rate = 48000, now, env, hold, gate = 1, gateTo = 1, ring1, ring2, a1, a2; int off, wait = 1; uint seed = 1;
        public void Setup(int sampleRate) { rate = Mathf.Max(8000, sampleRate); Tune(1900f); }
        /// <summary>The same line breaks in the same places when he is as afraid as last time.</summary>
        public void Begin(string line) { uint h = 2166136261; foreach (char c in line ?? "") h = (h ^ c) * 16777619; seed = h | 1; now = env = ring1 = ring2 = hold = 0; gate = gateTo = 1; off = 0; wait = Next(.18f, .5f); }
        float Roll() { seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5; return (seed & 0xffffff) / 16777216f; }
        int Next(float from, float to) => (int)(rate * Mathf.Lerp(from, to, Roll())) + 1;
        void Tune(float hz) { float r = Mathf.Exp(-1f / (.0011f * rate)); a1 = 2f * r * Mathf.Cos(2f * Mathf.PI * hz / rate); a2 = -r * r; }
        public void Process(float[] data, int channels)
        {
            float want = Mathf.Clamp01(Strength); if (want <= .001f && now <= .001f || channels < 1) { now = 0; gate = gateTo = 1; return; }
            float up = 1f / (.25f * rate), attack = 1f - Mathf.Exp(-1f / (.003f * rate)), release = 1f - Mathf.Exp(-1f / (.05f * rate)), edge = 1f / (.0035f * rate);
            for (int i = 0; i + channels <= data.Length; i += channels)
            {
                now = Mathf.MoveTowards(now, want, up); float peak = 0; for (int c = 0; c < channels; c++) peak = Mathf.Max(peak, Math.Abs(data[i + c]));
                env += (peak - env) * (peak > env ? attack : release); float hit = 0;
                if (off > 0) { if (--off == 0) { gateTo = 1; hit = .5f; } }
                else if (--wait <= 0)
                {
                    float r = Roll(); // short bites are common, a real hole in the line is rare and needs real fear
                    if (r < .22f * now) { off = Next(.035f, .05f + .09f * now); gateTo = .04f; hit = .6f; } else if (r < .5f) { off = Next(.004f, .013f); gateTo = 1f - .8f * now; }
                    Tune(Mathf.Lerp(900f, 3300f, Roll())); hit = Mathf.Max(hit, .35f + .65f * Roll()); wait = Next(.012f, Mathf.Lerp(.30f, .075f, now));
                }
                gate = Mathf.MoveTowards(gate, gateTo, edge); hold = hit > 0 ? hit * env * now * (Roll() < .5f ? 1f : -1f) : hold * .6f; // the crack is as loud as the voice is at that moment
                float y = hold * .55f + a1 * ring1 + a2 * ring2; if (Math.Abs(y) < 1e-9f) y = 0; ring2 = ring1; ring1 = y; float crack = Mathf.Clamp(y, -.9f * env, .9f * env);
                for (int c = 0; c < channels; c++) data[i + c] = data[i + c] * gate + crack;
            }
        }
        /// <summary>How far a voice breaks. sanity: 0 to 100. Danger near him counts more than an empty head; his mother holds longest.</summary>
        public static float Amount(float near, float sanity, bool hunted, bool mom) { float s = Mathf.Max(Mathf.Clamp01(near), hunted ? .55f : 0f, .5f * Mathf.InverseLerp(65f, 15f, sanity)); s = s * s * (3f - 2f * s) * .85f; return mom ? s * .4f : s; }
    }

    /// <summary>Sits beside the source of a voice.</summary>
    public sealed class VoiceCrackleFilter : MonoBehaviour
    {
        public readonly VoiceCrackle Core = new();
        void Awake() => Core.Setup(AudioSettings.outputSampleRate);
        void OnAudioFilterRead(float[] data, int channels) => Core.Process(data, channels);
    }
}
