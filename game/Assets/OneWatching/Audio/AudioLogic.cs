using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Audio
{
    /// <summary>The four notes (signature bible 1.2). The fourth is held back while the player is in danger and is owed until they are safe.</summary>
    public sealed class FourNotes
    {
        public const float SafeSeconds = 2.4f;
        /// <summary>E5 C5 A4 G4, beats 0, 1.5, 2, 3: the opening of "Smile at Merryfield".</summary>
        public static readonly int[] Midi = { 76, 72, 69, 67 }; public static readonly float[] Beat = { 0f, 1.5f, 2f, 3f };
        float safe; public bool Owed { get; private set; } public bool Danger { get; private set; } public bool Withheld => Danger || safe < SafeSeconds;
        /// <summary>True when this note may sound. Asking for a withheld fourth note leaves it owed.</summary>
        public bool Allow(int note) { if (note != 3 || !Withheld) return true; Owed = true; return false; }
        /// <summary>Returns true once, at the moment the owed note resolves.</summary>
        public bool Tick(float dt, bool danger) { Danger = danger; safe = danger ? 0f : safe + dt; if (!Owed || Withheld) return false; Owed = false; return true; }
        public void Reset() { safe = SafeSeconds; Owed = false; Danger = false; }
        public FourNotes() => Reset();
    }

    /// <summary>Who makes the world quieter: the story, he with his gaze, a hiding place, the idle player. Each has his own hand on it; the quietest counts, and whoever lets go takes only his own away.</summary>
    public sealed class MuteBook
    {
        public const string Story = "story"; readonly Dictionary<string, float> by = new(StringComparer.Ordinal);
        /// <summary>How much of the world is gone now, 0..1.</summary>
        public float Amount { get; private set; }
        /// <summary>The story has asked for less than nothing: he is here and takes no sound away, neither with his gaze nor by standing there.</summary>
        public bool Spared { get; private set; } public const string Peeky = "peeky";
        /// <summary>True when that changes something.</summary>
        public bool Set(string who, float amount) { if (who == Story) Spared = amount < 0f; amount = Mathf.Clamp01(amount); if (amount > 0f) by[who] = amount; else by.Remove(who); float was = Amount; Amount = 0f; foreach (var v in by) if (!Spared || v.Key != Peeky) Amount = Mathf.Max(Amount, v.Value); return Mathf.Abs(was - Amount) > 1e-4f; }
        public void Clear() { by.Clear(); Amount = 0f; Spared = false; }
    }

    /// <summary>How much of a doorway is there for the ear. A hand's width is a lot already; from half way on there is no door.</summary>
    public static class DoorSound { public static float Open(IDoor d) => d == null ? 1f : Open(d.Openness); public static float Open(float openness) => openness > .5f ? 1f : Mathf.Sqrt(Mathf.Clamp01(openness * 2f)); }

    /// <summary>Peeky does not add a sound; he takes them away. Layers leave one by one, the most alive first.</summary>
    public static class Subtraction
    {
        /// <param name="amount">0 = the room as it is, 1 = nothing left but you</param><param name="order">0 leaves first</param>
        public static float LayerGain(float amount, int order, int count) { float w = 1f / Mathf.Max(1, count), t = Mathf.Clamp01((amount - order * w) / (w * .85f)); return 1f - t * t * (3f - 2f * t); }
        /// <summary>The same for the air of a room. The last of it, the bare tone, never goes out altogether: measured in end.7 the whole of "nobody minds" was digital zero for twelve seconds on end, and on a stream that is a broken connection and no silence.</summary>
        public static float AirGain(float amount, int order, int count) { float g = LayerGain(amount, order, count); return order == count - 1 ? Mathf.Max(Bare, g) : g; }
        public const float Bare = .3f;
        /// <summary>From where he is and what he does. Distance is the walking path of the sound, not the straight line.</summary>
        public static float FromPeeky(PeekyState s, float distance, float attention)
        {
            if (s is PeekyState.Dormant or PeekyState.Led or PeekyState.Sleep) return 0f;
            float reach = s is PeekyState.Approach or PeekyState.Chase or PeekyState.Inspect ? 17f : 12f, near = Mathf.InverseLerp(reach, 2.2f, distance), look = distance < 32f ? attention * .85f : 0f;
            if (s == PeekyState.Chase) near = Mathf.Min(near, .7f); // his steps need a floor to land on
            return Mathf.Clamp01(Mathf.Max(near, look));
        }
    }

    /// <summary>Bar arithmetic on the sample clock.</summary>
    public static class BarClock
    {
        /// <summary>Seconds from the current position to the next boundary that is at least 'lead' away.</summary>
        public static double UntilBoundary(int sample, int frequency, float pitch, float bpm, int beats, double lead, int loopSamples)
        {
            if (bpm <= 0 || frequency <= 0) return lead; double unit = 60.0 / bpm * beats, pos = sample / (double)frequency, len = loopSamples / (double)frequency, rate = Math.Max(.05, pitch);
            double next = Math.Ceiling((pos + lead * rate) / unit - 1e-6) * unit; if (len > 0 && next > len && pos <= len) next = len; // a loop end is always a boundary
            return Math.Max(lead, (next - pos) / rate);
        }
        public static float Pitch(float semitones, float drag, float wowPhase, float wowDepth) => Mathf.Max(.08f, Mathf.Pow(2f, semitones / 12f) * (1f - Mathf.Clamp01(drag) * .82f) * (1f + wowDepth * (Mathf.Sin(wowPhase) * .7f + Mathf.Sin(wowPhase * 6.3f) * .3f)));
    }

    /// <summary>The layers of a cue. The score is delivered as "Chase_1_low", "Chase_2_rhythm", "Stalked_3", "Dread_strings", "Flashback_Loop"; what follows the name of the cue says when the layer plays.</summary>
    public static class MusicStems
    {
        public const string Main = "main", Intro = "jingle", House = "applause";
        /// <summary>Only these endings are layers; "mom_vm1_03" is a voice line, not a layer of the cue "Mom".</summary>
        static readonly string[] Roles = { "base", "pad", "bed", "loop", "tension", "high", "danger", "strings", "pulse", "drums", "perc", "low", "calm", "melody", "theme", "fourth", "resolve", "bass", "keys", "choir", "fx", Intro, House };
        /// <summary>"1_low" -> step 1; "strings" -> step 0, by its role.</summary>
        public static bool Parse(string suffix, out string role, out int step)
        {
            step = 0; role = suffix.ToLowerInvariant(); int i = 0; while (i < role.Length && role[i] is >= '0' and <= '9') i++;
            if (i == 0) return Array.IndexOf(Roles, role) >= 0; if (i > 1 || i < role.Length && role[i] != '_') return false;
            step = role[0] - '0'; role = i == role.Length ? "step" : role.Substring(i + 1); return step > 0;
        }
        /// <summary>How loud a layer is at this tension. Numbered layers add up: 1 always, 2 from a third, 3 from two thirds.</summary>
        public static float Gain(string role, int step, float tension) => step > 0 ? step == 1 ? 1f : Ramp(tension, (step - 1) * .33f) : role switch
        {
            "pulse" or "drums" or "perc" => Ramp(tension, .33f), "low" => Ramp(tension, .22f), "tension" or "high" or "danger" or "strings" => Ramp(tension, .52f), "calm" or "melody" or "theme" => 1f - Ramp(tension, .2f), House => .4f, _ => 1f
        };
        static float Ramp(float t, float from) { float k = Mathf.Clamp01((t - from) / .18f); return k * k * (3f - 2f * k); }
        /// <summary>Order in a cue: the layer that always plays first (the clock of the cue), an opening last.</summary>
        public static int Order(string role, int step) => role == Main ? 0 : step > 0 ? step : role is "base" or "bed" or "pad" or "loop" ? 1 : role == Intro ? 90 : role == House ? 80 : 20;
        /// <summary>Seconds after the opening starts at which the loop comes in: its last bar is only its echo.</summary>
        public static double IntroLength(float bpm, int beatsPerBar, int bars, double clipSeconds) => bpm > 0 && bars > 1 ? System.Math.Min(clipSeconds, 60.0 / bpm * beatsPerBar * (bars - 1)) : clipSeconds * .62;
    }

    /// <summary>A closed building is never silent, and never busy. Decides when it says something of its own, and what. It holds its breath as soon as there is a reason to listen.</summary>
    public sealed class HouseVoice
    {
        public static readonly string[] Words = { "roof_tick", "far_creak", "far_bang" }; static readonly float[] weight = { 6, 3, 1 };
        readonly System.Random rng; float wait; int last = -1; public HouseVoice(int seed) { rng = new System.Random(seed); wait = 25f; }
        float R(float a, float b) => a + (b - a) * (float)rng.NextDouble();
        /// <summary>Index into Words, or -1. quiet = nobody hunts, nobody speaks, no cutscene.</summary>
        public int Tick(float dt, bool quiet)
        {
            if (!quiet) { wait = Mathf.Max(wait, 18f); return -1; } wait -= dt; if (wait > 0) return -1; wait = R(38f, 95f);
            float sum = 0; for (int i = 0; i < weight.Length; i++) if (i != last || i == 0) sum += weight[i]; float k = R(0, sum); for (int i = 0; i < weight.Length; i++) { if (i == last && i != 0) continue; if ((k -= weight[i]) <= 0) return last = i; } return last = 0;
        }
    }

    /// <summary>Heart and lungs. Emits beats and breaths; the director turns them into sound.</summary>
    public sealed class BodyClock
    {
        public enum Out { None, Lub, Dub, In, Exhale, Gasp }
        float heart, dub = -1, breath; bool inhaled, held; public float Bpm { get; private set; } = 64f; public float HeartLevel { get; private set; } public float BreathLevel { get; private set; }
        /// <param name="quiet">0..1, how much of the world is gone. In real silence you hear yourself.</param>
        public Out Tick(float dt, float panic01, float effort01, float quiet, bool holding, float air)
        {
            float want = 62f + 74f * Mathf.Max(panic01, effort01 * .75f) + (holding ? (1f - air) * 26f : 0f); Bpm = Mathf.MoveTowards(Bpm, want, dt * (want > Bpm ? 22f : 7f));
            HeartLevel = Mathf.MoveTowards(HeartLevel, Mathf.Clamp01(Mathf.InverseLerp(.28f, .9f, panic01) + Mathf.InverseLerp(.55f, 1f, quiet) * .55f + (holding ? .25f + (1f - air) * .5f : 0f)), dt * .6f);
            BreathLevel = Mathf.MoveTowards(BreathLevel, Mathf.Clamp01(Mathf.Max(Mathf.InverseLerp(.15f, .8f, panic01), effort01 * .9f, Mathf.InverseLerp(.5f, 1f, quiet) * .35f)), dt * .5f);
            Out o = Out.None;
            if (holding != held) { held = holding; if (holding) { inhaled = true; breath = 0; o = Out.In; } else { inhaled = false; breath = 0; return air < .35f ? Out.Gasp : Out.Exhale; } }
            heart += dt * Bpm / 60f; if (heart >= 1f) { heart -= Mathf.Floor(heart); dub = .34f; if (o == Out.None) return Out.Lub; }
            if (dub > 0 && (dub -= dt * Bpm / 60f) <= 0 && o == Out.None) return Out.Dub;
            if (!holding && o == Out.None)
            {
                float rate = Mathf.Lerp(.24f, .85f, Mathf.Max(panic01, effort01)); breath += dt * rate;
                if (!inhaled && breath >= .55f) { inhaled = true; return Out.In; } if (breath >= 1f) { breath = 0; inhaled = false; return Out.Exhale; }
            }
            return o;
        }
    }

    /// <summary>Last thing before the headphones: a look-ahead peak limiter, and a slow governor that keeps loud passages from staying loud. No allocation; safe on the audio thread.</summary>
    public sealed class SafetyLimiter
    {
        const int Max = 512; readonly float[] ring = new float[Max * 8]; int write, look, ch, rate; readonly float[] near = new float[6 * 8]; float gain = 1f, power, slow = 1f; /** the same in both ears: for whoever hears with one, or has one loudspeaker. Where a sound comes from stands in the sound captions */ public volatile bool Mono; public float Ceiling = .775f, Loudest = .20f; public float Reduction => gain * slow;
        public void Setup(int sampleRate, int channels) { rate = Mathf.Max(8000, sampleRate); ch = Mathf.Clamp(channels, 1, 8); look = Mathf.Clamp(rate * 2 / 1000, 16, Max); Array.Clear(ring, 0, ring.Length); Array.Clear(near, 0, near.Length); write = 0; gain = slow = target = 1f; hold = 0; power = 0; }
        public void Process(float[] d, int channels)
        {
            if (rate == 0 || channels != ch) Setup(rate == 0 ? 48000 : rate, channels); if (channels > 8) return;
            float release = 1f - Mathf.Exp(-1f / (.14f * rate)), attack = 1f - Mathf.Exp(-4.6f / look), avg = 1f - Mathf.Exp(-1f / (.4f * rate)), slew = 1f - Mathf.Exp(-1f / (.25f * rate));
            for (int i = 0; i + ch <= d.Length; i += ch)
            {
                if (Mono && ch > 1) { float all = 0; for (int c = 0; c < ch; c++) { float x = d[i + c]; if (!float.IsNaN(x) && !float.IsInfinity(x)) all += x; } all /= ch; for (int c = 0; c < ch; c++) d[i + c] = all; }
                float pk = 0, sq = 0; for (int c = 0; c < ch; c++) { float x = d[i + c]; if (float.IsNaN(x) || float.IsInfinity(x)) x = 0; float a = x < 0 ? -x : x; if (a > pk) pk = a; sq += x * x; d[i + c] = x; float m = Between(c * 6, x); if (m > pk) pk = m; }
                power += (sq / ch - power) * avg; float rms = Mathf.Sqrt(power), want = rms > Loudest ? Mathf.Pow(Loudest / rms, .6f) : 1f; slow += (want - slow) * slew;
                float need = pk * slow > Ceiling ? Ceiling / (pk * slow) : 1f; if (need < target) { target = need; hold = look; } else if (hold > 0) hold--; else target += (1f - target) * release;
                gain += (target - gain) * (target < gain ? attack : release); int r = write * ch;
                for (int c = 0; c < ch; c++) { float y = ring[r + c] * gain * slow; ring[r + c] = d[i + c]; d[i + c] = y > .96f ? .96f : y < -.96f ? -.96f : y; }
                if (++write >= look) write = 0;
            }
        }
        float target = 1f; int hold;
        /// <summary>The curve between two samples is higher than both: a slam that stood at -1.5 came out of a converter, or out of the packing of a stream, at +0.1. So the middle between them is looked at too.</summary>
        float Between(int o, float x) { var n = near; n[o] = n[o + 1]; n[o + 1] = n[o + 2]; n[o + 2] = n[o + 3]; n[o + 3] = n[o + 4]; n[o + 4] = n[o + 5]; n[o + 5] = x; float m = (n[o + 2] + n[o + 3]) * .5859375f - (n[o + 1] + n[o + 4]) * .09765625f + (n[o] + n[o + 5]) * .01171875f; return m < 0 ? -m : m; }
    }
}
