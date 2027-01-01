using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;
namespace OneWatching.Audio
{
    public sealed partial class AudioDirector
    {
        /// <summary>A cue is one file named after the MusicState ("Menu") or a set of stems of the same length ("Stalked_1", "Dread_strings", see MusicStems). Tempo comes from music.json next to the score.</summary>
        sealed class Cue { public MusicState State; public AudioClip[] Clips; public string[] Roles; public int[] Steps; public double Opening; public float Bpm = 100; public int Beats = 4; public bool Loop = true, Pa; }
        sealed class Src { public AudioSource S; public AudioLowPassFilter L; public AudioHighPassFilter H; }
        sealed class Rig { public Src[] Stems = Array.Empty<Src>(); public Transform T; public int Speaker = -1; public float Gain; }
        sealed class Deck { public Cue Cue; public bool On; public double Start, FadeInAt, FadeOutAt = double.MaxValue; public float In, Out; public readonly List<Rig> Rigs = new(); public float[] Role = Array.Empty<float>(); }
        sealed class JCue { public string file = null; public float? bpm = null; public int? bars = null; public int beatsPerBar = 4; public bool loop = true; }

        const double Lead = .15; const int PaRigs = 3; const float DropSeconds = 1.55f; MusicState music = MusicState.None; readonly List<Deck> decks = new(); readonly Dictionary<MusicState, Cue> cues = new(); Dictionary<string, JCue> tempo;
        float tension, detune, muffle, drag, wow, thin, pa, beat, dropIn, house = 1, musicGain = 1, tensionNow, detuneNow, muffleNow, dragNow, wowPhase, rigIn, lift = 1; readonly float[] bestCost = new float[PaRigs]; readonly int[] bestSpk = new int[PaRigs];

        static (float bpm, int beats) Tempo(MusicState s) => s switch { MusicState.MallDay or MusicState.Menu => (112.5f, 4), MusicState.MallClosing => (90, 4), MusicState.NightFun => (96, 4), MusicState.Chase => (160, 4), MusicState.Stalked => (120, 4), MusicState.Flashback => (144, 4), _ => (60, 4) };
        /// <summary>The day must not be the loudest hour: whoever plays or watches sets the volume by it, and the night then has to go on with what is left. Measured at .78 for the day alone: day -21 LUFS, chapter 2 -24 to -31.</summary>
        public static float ByDay(MusicState s, bool open) => s switch { MusicState.MallDay when open => .48f, MusicState.MallClosing => .6f, MusicState.NightFun => .55f, _ => 1f };
        static bool IsPa(MusicState s) => s is MusicState.MallDay or MusicState.MallClosing;
        static bool KeepsUnderPeeky(MusicState s) => s is MusicState.Chase or MusicState.Menu or MusicState.MenuMorning or MusicState.EndingWarm or MusicState.EndingCold or MusicState.Credits or MusicState.Flashback;

        Cue Load(MusicState s)
        {
            if (cues.TryGetValue(s, out var c)) return c; string n = s.ToString(); var found = new List<(AudioClip clip, string role, int step)>(); ReadTempo();
            foreach (var a in AssetCatalog.All<AudioClip>(n)) if (string.Equals(a.name, n, StringComparison.OrdinalIgnoreCase)) found.Add((a, MusicStems.Main, 0)); else if (a.name.Length > n.Length + 1 && a.name[n.Length] == '_' && MusicStems.Parse(a.name.Substring(n.Length + 1), out var role, out int step)) found.Add((a, role, step));
            if (found.Count == 0) { WarnOnce("music:" + n, $"Audio: no music for '{n}'"); return cues[s] = null; }
            found.Sort((x, y) => MusicStems.Order(x.role, x.step).CompareTo(MusicStems.Order(y.role, y.step))); if (found.Count > 1 && found[0].role == MusicStems.Main && found.Exists(x => x.step == 1 || x.role is "base" or "bed" or "loop")) found.RemoveAt(0); // a full mix next to its own stems would double them
            var (bpm, beats) = Tempo(s); c = new Cue { State = s, Clips = found.ConvertAll(x => x.clip).ToArray(), Roles = found.ConvertAll(x => x.role).ToArray(), Steps = found.ConvertAll(x => x.step).ToArray(), Bpm = bpm, Beats = beats, Pa = IsPa(s), Loop = s is not (MusicState.EndingWarm or MusicState.Credits) };
            if (tempo.TryGetValue(found[0].clip.name, out var j)) { if (j.bpm > 0) c.Bpm = j.bpm.Value; c.Beats = Mathf.Max(1, j.beatsPerBar); c.Loop = j.loop; }
            int open = Array.IndexOf(c.Roles, MusicStems.Intro); if (open > 0) { tempo.TryGetValue(c.Clips[open].name, out var o); c.Opening = MusicStems.IntroLength(o?.bpm ?? c.Bpm, o?.beatsPerBar ?? c.Beats, o?.bars ?? 0, c.Clips[open].length); }
            return cues[s] = c;
        }
        void ReadTempo()
        {
            if (tempo != null) return; tempo = new Dictionary<string, JCue>(StringComparer.OrdinalIgnoreCase); string text = Shipped.Text("music.json") ?? (AssetCatalog.Get<TextAsset>("music_manifest") ?? AssetCatalog.Get<TextAsset>("music"))?.text; if (string.IsNullOrEmpty(text)) return;
            try { var t = Newtonsoft.Json.Linq.JToken.Parse(text); if (t is Newtonsoft.Json.Linq.JObject o && (o["cues"] ?? o["tracks"] ?? o["files"]) is { } inner) t = inner; if (t is Newtonsoft.Json.Linq.JArray a) { foreach (var e in a) { var j = e.ToObject<JCue>(); if (j?.file != null) tempo[Path.GetFileNameWithoutExtension(j.file)] = j; } } else foreach (var p in ((Newtonsoft.Json.Linq.JObject)t).Properties()) if (p.Value is Newtonsoft.Json.Linq.JObject v) { var j = v.ToObject<JCue>(); tempo[Path.GetFileNameWithoutExtension(p.Name)] = j; } }
            catch (JsonException e) { Debug.LogWarning("Audio: music manifest cannot be read: " + e.Message); }
        }

        public void Music(MusicState s, float fade = 2f)
        {
            if (s == music && (s == MusicState.None || Playing() != null)) return; var from = Playing(); music = s; double t = AudioSettings.dspTime + Lead;
            if (from != null && fade > .05f && s != MusicState.None) t = AudioSettings.dspTime + Boundary(from, s == MusicState.Chase ? 1 : from.Cue.Beats); // danger does not wait for the bar, only for the beat
            foreach (var d in decks) if (d.On && d.FadeOutAt == double.MaxValue) { d.FadeOutAt = t; d.Out = s == MusicState.Chase ? Mathf.Min(fade, .25f) : Mathf.Max(.02f, fade); }
            if (s == MusicState.None) return; var cue = Load(s); if (cue == null) return; Begin(cue, t, from == null ? fade : Mathf.Min(fade, 60f / cue.Bpm * cue.Beats));
        }
        Deck Playing() { Deck r = null; foreach (var d in decks) if (d.On && d.FadeOutAt == double.MaxValue) r = d; return r; }
        double Boundary(Deck d, int beats)
        {
            double now = AudioSettings.dspTime; if (now < d.Start) return System.Math.Max(Lead, d.Start - now); var s = d.Rigs[0].Stems[0].S; if (!s.clip) return Lead;
            return BarClock.UntilBoundary(s.timeSamples, s.clip.frequency, s.pitch, d.Cue.Bpm, beats, Lead, s.clip.samples);
        }
        double NextBeat(double lead) { double now = AudioSettings.dspTime; foreach (var d in decks) if (d.On && now >= d.Start && d.FadeOutAt == double.MaxValue && !KeepsUnderPeeky(d.Cue.State)) return now + System.Math.Max(lead, Boundary(d, 1)); return now + lead; }

        void Begin(Cue cue, double at, float fade)
        {
            Deck d = null; foreach (var x in decks) if (!x.On) { d = x; break; } if (d == null) { d = new Deck(); decks.Add(d); }
            d.Cue = cue; d.On = true; d.Start = d.FadeInAt = at; d.In = Mathf.Max(.02f, fade); d.FadeOutAt = double.MaxValue; int rigs = cue.Pa && speakers.Count > 0 ? PaRigs : 1; if (d.Role.Length < cue.Clips.Length) d.Role = new float[cue.Clips.Length];
            for (int i = 0; i < cue.Clips.Length; i++) d.Role[i] = RoleGain(cue, i);
            while (d.Rigs.Count < rigs) { var go = new GameObject("Music rig"); go.transform.SetParent(transform, false); d.Rigs.Add(new Rig { T = go.transform }); }
            for (int r = 0; r < d.Rigs.Count; r++)
            {
                var g = d.Rigs[r]; g.Speaker = -1; g.Gain = 0; if (r >= rigs) { foreach (var x in g.Stems) x.S.Stop(); continue; }
                if (g.Stems.Length < cue.Clips.Length) { var a = new Src[cue.Clips.Length]; Array.Copy(g.Stems, a, g.Stems.Length); for (int i = g.Stems.Length; i < a.Length; i++) a[i] = NewSrc(g.T); g.Stems = a; }
                for (int i = 0; i < g.Stems.Length; i++) { var x = g.Stems[i]; x.S.Stop(); if (i >= cue.Clips.Length) { x.S.clip = null; continue; } x.S.clip = cue.Clips[i]; bool open = cue.Roles[i] == MusicStems.Intro; x.S.loop = cue.Loop && !open; x.S.volume = 0; x.S.pitch = PitchNow(); x.S.timeSamples = 0; x.S.PlayScheduled(open ? at : at + cue.Opening); } // every stem starts on the same sample; an opening goes before the others
            }
            rigIn = 0;
        }
        static Src NewSrc(Transform t)
        {
            var go = new GameObject("Stem"); go.transform.SetParent(t, false); var s = go.AddComponent<AudioSource>(); s.playOnAwake = false; s.priority = 12; s.dopplerLevel = 0; s.rolloffMode = AudioRolloffMode.Custom; s.SetCustomCurve(AudioSourceCurveType.CustomRolloff, rolloff); s.maxDistance = 46; s.spread = 70;
            var l = go.AddComponent<AudioLowPassFilter>(); l.enabled = false; var h = go.AddComponent<AudioHighPassFilter>(); h.enabled = false; return new Src { S = s, L = l, H = h };
        }
        void RestartMusic() { var s = music; foreach (var d in decks) StopDeck(d); music = MusicState.None; if (s != MusicState.None) Music(s, .3f); foreach (var l in ambience) l.S.Stop(); }
        static void StopDeck(Deck d) { d.On = false; foreach (var r in d.Rigs) foreach (var x in r.Stems) x.S.Stop(); }

        /// <summary>tension 0..1, detune in semitones, muffle 0..1, drag 0..1 (a tape being slowed by hand), wow 0..1, thin 0..1 (stems leave one by one), pa 0/1 (play from the ceiling speakers), gain 0..1, beat 1 (the music draws in, drops and stays bigger until 0), house 0..1 (what the building says by itself).</summary>
        public void MusicParam(string name, float v)
        {
            switch (name) { case "tension": tension = Mathf.Clamp01(v); break; case "detune": detune = Mathf.Clamp(v, -24, 12); break; case "muffle": muffle = Mathf.Clamp01(v); break; case "drag": drag = Mathf.Clamp01(v); break; case "wow": wow = Mathf.Clamp01(v); break; case "thin": thin = Mathf.Clamp01(v); break; case "pa": pa = v; break; case "gain": musicGain = Mathf.Clamp01(v); break; case "beat": if (v > .5f && beat <= .5f) dropIn = DropSeconds; beat = v; break; case "house": house = Mathf.Clamp01(v); break; case "glass_gone": glassGone = v > .5f; break; default: WarnOnce("param:" + name, $"Audio: unknown music parameter '{name}'"); break; }
        }
        void ResetParams() { tension = detune = muffle = drag = wow = thin = pa = beat = dropIn = 0; musicGain = house = 1; glassGone = false; }
        float PitchNow() => BarClock.Pitch(detuneNow, dragNow, wowPhase, .0015f + wow * .02f + dragNow * .012f);
        float RoleGain(Cue c, int i) => c.Roles[i] is "fourth" or "resolve" ? notes.Withheld ? 0 : 1 : MusicStems.Gain(c.Roles[i], c.Steps[i], tensionNow);

        void TickMusic()
        {
            double t = AudioSettings.dspTime; float threat = G.Enemies?.Threat ?? 0; tensionNow = Mathf.MoveTowards(tensionNow, Mathf.Max(tension, threat), dt * .5f); detuneNow = Mathf.MoveTowards(detuneNow, detune, dt * 2.5f); dragNow = Mathf.MoveTowards(dragNow, drag, dt * .25f); muffleNow = Mathf.MoveTowards(muffleNow, muffle, dt); wowPhase += dt * 4.1f; if (wowPhase > 6283f) wowPhase = 0;
            float pitch = PitchNow(); rigIn -= dt; bool move = rigIn <= 0; if (move) rigIn = .2f; if (dropIn > 0) dropIn -= dt; float held = dropIn > 0 ? 1 - dropIn / DropSeconds : 0; lift = Mathf.MoveTowards(lift, dropIn > 0 ? 1 - .45f * held : beat > .5f ? 1.2f : 1, dt * (dropIn > 0 ? 1.2f : 6)); // the scooter leaves: everything draws in, then the floor comes back
            foreach (var d in decks)
            {
                if (!d.On) continue; float g = Mathf.Sin(Mathf.Clamp01((float)((t - d.FadeInAt) / d.In)) * 1.5708f); if (t >= d.FadeOutAt) { float o = (float)((t - d.FadeOutAt) / d.Out); if (o >= 1) { StopDeck(d); continue; } g *= Mathf.Cos(o * 1.5708f); }
                if (!d.Cue.Loop && t > d.Start + d.Cue.Opening + .5 && !d.Rigs[0].Stems[0].S.isPlaying) { StopDeck(d); continue; }
                g *= musicGain * lift * bus[(int)Bus.Music] * ByDay(d.Cue.State, G.World?.Preset == LightPreset.Open); if (!KeepsUnderPeeky(d.Cue.State)) g *= Subtraction.LayerGain(subtraction, 1, 5); bool diegetic = d.Cue.Pa || pa > .5f; bool rigged = d.Rigs.Count > 1 && d.Rigs[1].Stems.Length > 0 && d.Rigs[1].Stems[0].S.isPlaying; if (diegetic && move && speakers.Count > 0) ChooseSpeakers(d, rigged ? PaRigs : 1);
                int n = d.Cue.Clips.Length; for (int i = 0; i < n; i++) { float role = RoleGain(d.Cue, i); if (thin > 0 && n > 1) role *= Subtraction.LayerGain(thin, n - 1 - i, n); d.Role[i] = Mathf.MoveTowards(d.Role[i], role, dt * (role > d.Role[i] ? .8f : 1.6f)); }
                for (int r = 0; r < d.Rigs.Count; r++)
                {
                    var rig = d.Rigs[r]; if (r > 0 && !rigged) break; float place = 1, cut = 21000;
                    if (diegetic && rig.Speaker >= 0) { var p = graph.Evaluate(speakerRooms[rig.Speaker], speakers[rig.Speaker]); rig.T.position = p.Apparent; float power = SpeakerPower(rig.Speaker); rig.Gain = Mathf.MoveTowards(rig.Gain, Wanted(rig.Speaker) ? p.Gain * power : 0, dt * 2.5f); place = rig.Gain; cut = Mathf.Min(5200, p.Cutoff); }
                    cut = Mathf.Min(cut, Mathf.Lerp(21000, 420, Mathf.Sqrt(Mathf.Max(muffleNow, held * .8f))));
                    for (int i = 0; i < n; i++) { var x = rig.Stems[i]; x.S.pitch = pitch; x.S.volume = Mathf.Clamp01(g * place * d.Role[i]); x.S.spatialBlend = diegetic && rig.Speaker >= 0 ? 1 : 0; x.S.bypassReverbZones = !diegetic; x.S.reverbZoneMix = 1.05f; bool lp = cut < 18000; if (x.L.enabled != lp) x.L.enabled = lp; if (lp) x.L.cutoffFrequency = cut; if (x.H.enabled != diegetic) { x.H.enabled = diegetic; x.H.cutoffFrequency = 290; } }
                }
            }
        }
        /// <summary>A speaker in a shop without power is dead: when the lights go out in rows, so does the music.</summary>
        float SpeakerPower(int s) { var w = G.World; var r = graph?[speakerRooms[s]]; if (w == null || r == null) return 1; return Mathf.Clamp01(Mathf.Max(w.GetPower(r.Id, LightLayer.Main), w.GetPower(r.Id, LightLayer.Emergency) * .6f) * 5f); }
        bool Wanted(int s) { for (int i = 0; i < PaRigs; i++) if (bestSpk[i] == s) return true; return false; }
        void ChooseSpeakers(Deck d, int rigs)
        {
            if (graph == null) return; for (int i = 0; i < PaRigs; i++) { bestCost[i] = float.MaxValue; bestSpk[i] = -1; }
            for (int s = 0; s < speakers.Count; s++) { var p = graph.Evaluate(speakerRooms[s], speakers[s]); float c = p.Distance / Mathf.Max(.02f, p.Gain); for (int i = 0; i < rigs; i++) if (c < bestCost[i]) { for (int k = rigs - 1; k > i; k--) { bestCost[k] = bestCost[k - 1]; bestSpk[k] = bestSpk[k - 1]; } bestCost[i] = c; bestSpk[i] = s; break; } }
            for (int i = 0; i < rigs; i++) { int s = bestSpk[i]; if (s < 0) continue; bool have = false; for (int r = 0; r < rigs; r++) have |= d.Rigs[r].Speaker == s; if (have) continue; for (int r = 0; r < rigs; r++) if (d.Rigs[r].Speaker < 0 || (!Wanted(d.Rigs[r].Speaker) && d.Rigs[r].Gain <= .01f)) { d.Rigs[r].Speaker = s; d.Rigs[r].Gain = 0; break; } } // a rig only moves while it is silent
        }
    }
}
