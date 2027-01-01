using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Audio
{
    public sealed partial class AudioDirector
    {
        sealed class Vx
        {
            public AudioSource S; public AudioLowPassFilter L; public Transform T, Follow; public Vector3 Pos; public string Name; public SoundInfo Info = SoundTable.Of(""); public float Vol, Fade = 1, FadeTo = 1, FadeRate, Gain = 1, Cut = 21000, NextRoom, Born;
            public int Handle, Room = -1, Layer = -1; public bool Busy, Loop, Tracked, Spatial, Fresh, Loud, Far; public double At;
        }
        const int Normal = 44, Reserved = 10; readonly List<Vx> voices = new(Normal + Reserved); int nextHandle = 1; static AnimationCurve rolloff, carries;
        /// <summary>What a wall leaves of a hunter: at seven metres behind a shut door he is still over the hum of the building, at fifteen he is a guess.</summary>
        public const float ThroughWall = .5f, WallCutoff = 2400f;

        void BuildVoices()
        {
            // Close to inverse distance, but honest silence at the edge.
            rolloff = new AnimationCurve(new Keyframe(0, 1, 0, -2), new Keyframe(.05f, .82f, -5, -5), new Keyframe(.12f, .5f, -3.2f, -3.2f), new Keyframe(.25f, .26f, -1.1f, -1.1f), new Keyframe(.5f, .1f, -.35f, -.35f), new Keyframe(1, 0, -.08f, 0)); carries = Carries();
            for (int i = 0; i < Normal + Reserved; i++) voices.Add(NewVoice("Voice " + i, i >= Normal));
        }
        /// <summary>Hunters: half as steep. With the curve of the small sounds a scrape at ten metres lay under the air of the corridor: the words said "scrape" and the ears heard nothing.</summary>
        public static AnimationCurve Carries() => new(new Keyframe(0, 1, 0, -2), new Keyframe(.05f, .86f, -4, -4), new Keyframe(.12f, .64f, -2.4f, -2.4f), new Keyframe(.25f, .42f, -1.2f, -1.2f), new Keyframe(.5f, .21f, -.6f, -.6f), new Keyframe(.8f, .06f, -.4f, -.4f), new Keyframe(1, 0, -.2f, 0));
        Vx NewVoice(string n, bool reserved)
        {
            var go = new GameObject(n); go.transform.SetParent(transform, false); var s = go.AddComponent<AudioSource>(); var l = go.AddComponent<AudioLowPassFilter>(); l.enabled = false; l.lowpassResonanceQ = 1f;
            s.playOnAwake = false; s.dopplerLevel = 0; s.rolloffMode = AudioRolloffMode.Custom; s.SetCustomCurve(AudioSourceCurveType.CustomRolloff, rolloff); s.priority = reserved ? 0 : 128; return new Vx { S = s, L = l, T = go.transform };
        }

        // ---- clip lookup: exact name, or numbered variants name_1.. / name_01.., or the synthesiser
        readonly Dictionary<string, AudioClip[]> clipCache = new(StringComparer.OrdinalIgnoreCase); readonly Dictionary<string, int> lastVariant = new(StringComparer.OrdinalIgnoreCase);
        AudioClip Clip(string name, bool warn = true)
        {
            if (string.IsNullOrEmpty(name)) return null;
            if (!clipCache.TryGetValue(name, out var c))
            {
                c = Recorded(name); if (c.Length == 0 && SoundTable.Alias(name) is { } other) c = Recorded(other);
                if (c.Length == 0) { var s = Synth.Clip(name); if (s) c = new[] { s }; else if (warn) WarnOnce("clip:" + name, $"Audio: no clip '{name}'"); }
                clipCache[name] = c;
            }
            if (c.Length == 0) return null; if (c.Length == 1) return c[0];
            lastVariant.TryGetValue(name, out int last); int k = (last + UnityEngine.Random.Range(1, c.Length)) % c.Length; lastVariant[name] = k; return c[k]; // never the same take twice in a row
        }
        static AudioClip[] Recorded(string name)
        {
            var one = AssetCatalog.Get<AudioClip>(name); if (one) return new[] { one };
            var l = new List<AudioClip>(); foreach (var a in AssetCatalog.All<AudioClip>(name + "_")) if (Numbered(a.name, name.Length)) l.Add(a); return l.ToArray();
        }
        static bool Numbered(string n, int prefix) { if (n.Length <= prefix + 1) return false; for (int i = prefix + 1; i < n.Length; i++) if (n[i] < '0' || n[i] > '9') return false; return true; }

        Vx Acquire(SoundInfo info, string name, Vector3? pos)
        {
            bool crit = info.Critical; float now = Time.unscaledTime; int same = 0; Vx oldest = null, free = null, weak = null; float worst = float.MaxValue;
            for (int i = 0; i < voices.Count; i++)
            {
                var v = voices[i]; if (!v.Busy) { if (free == null && (i < Normal || crit)) free = v; continue; }
                if (v.Name == name && !v.Loop) { same++; if (oldest == null || v.Born < oldest.Born) oldest = v; if (!crit && now - v.Born < .028f && (!pos.HasValue || (v.Pos - pos.Value).sqrMagnitude < 1f)) return null; }
                if (v.Info.Critical || v.Loop || (i >= Normal && !crit)) continue; float score = v.S.volume * (256 - v.Info.Priority) - (now - v.Born) * 3f; if (score < worst) { worst = score; weak = v; }
            }
            if (crit) for (int i = voices.Count - 1; i >= Normal; i--) if (!voices[i].Busy) return voices[i];
            if (same >= 7 && !crit) { Free(oldest); return oldest; }
            if (free != null) return free; if (weak != null && (crit || info.Priority <= weak.Info.Priority)) { Free(weak); return weak; }
            return crit ? Extra() : null;
        }
        Vx Extra() { var v = NewVoice("Voice critical", true); voices.Add(v); return v; } // a scrape is never dropped

        Vx Voice(string name, AudioClip clip, SoundInfo info, Vector3? pos, Transform follow, float vol, float pitch, bool loop, float maxDistance, double at = 0)
        {
            var v = Acquire(info, name, pos); if (v == null) return null; var s = v.S; bool spatial = pos.HasValue || follow;
            v.Busy = true; v.Loop = loop; v.Name = name; v.Info = info; v.Follow = follow; v.Tracked = follow; v.Spatial = spatial; v.Pos = follow ? follow.position : pos ?? earPos; v.Vol = vol; v.Fade = v.FadeTo = 1; v.FadeRate = 0; v.Handle = 0; v.Born = Time.unscaledTime; v.At = at; v.NextRoom = 0; v.Fresh = true; v.Layer = loop && info.Bus is Bus.Sfx or Bus.Ambience && !name.StartsWith("mg_", StringComparison.Ordinal) && !info.Around ? 2 : -1; v.Loud = loop && (name.StartsWith("arcade", StringComparison.OrdinalIgnoreCase) || name.StartsWith("cabinet", StringComparison.OrdinalIgnoreCase));
            if (v.Far != info.Far) { v.Far = info.Far; s.SetCustomCurve(AudioSourceCurveType.CustomRolloff, v.Far ? carries : rolloff); } s.clip = clip; s.loop = loop; s.pitch = Mathf.Clamp(pitch, .05f, 3f); s.spatialBlend = spatial ? 1 : 0; s.maxDistance = Mathf.Max(2, maxDistance); s.priority = info.Critical ? 0 : info.Priority; s.bypassReverbZones = !spatial; s.reverbZoneMix = info.Critical ? .8f : 1f; s.spread = info.Around ? 150 : 12; s.ignoreListenerPause = info.Bus == Bus.Ui; s.panStereo = 0;
            Place(v); if (at > 0) s.PlayScheduled(at); else s.Play(); return v;
        }

        bool afterClosing; /// <summary>By day a task comes with three bright notes and goes with a resolved fifth. At night that is a reward in the ear of somebody who is being hunted: then it is a pencil, chalk, and one low note.</summary>
        public static string Task(string name, bool night) => night && name is ("ui_objective" or "ui_objective_done") ? name + "_night" : name;
        public void Sfx(string name, Vector3? pos = null, float volume = 1f, float pitch = 1f)
        {
            if (afterClosing && Task(name, true) is var low && low != name && Clip(low, false)) name = low;
            var clip = Clip(name); var info = SoundTable.Of(name); if (info.Critical) critWant = Mathf.Max(critWant, Nearness(pos.HasValue ? (pos.Value - earPos).magnitude / info.Distance : 0)); Caption(info, pos); if (!clip) return;
            if (pos.HasValue && (pos.Value - earPos).sqrMagnitude > (info.Distance + 4f) * (info.Distance + 4f)) return; // thirty lamps of a wing seventy metres off took thirty voices for nothing
            Voice(name, clip, info, pos, null, volume, pitch * (1f + UnityEngine.Random.Range(-info.Vary, info.Vary)), false, info.Distance);
        }
        public int Loop(string name, Transform follow, float volume = 1f, float maxDistance = 25f)
        {
            var clip = Clip(name); if (!clip) return 0; var info = SoundTable.Of(name); var v = Voice(name, clip, info, null, follow, volume, 1f, true, maxDistance); if (v == null) return 0;
            v.S.timeSamples = UnityEngine.Random.Range(0, Mathf.Max(1, clip.samples - 1)); v.Handle = nextHandle++; v.Fade = 0; v.FadeRate = 5f; Caption(info, follow ? follow.position : null); return v.Handle; // two loops of the same clip never run in step
        }
        public void StopLoop(int handle, float fade = .5f)
        {
            if (handle <= 0) return; foreach (var j in jingles) if (j.Handle == handle) { jingles.Remove(j); return; }
            foreach (var v in voices) if (v.Busy && v.Handle == handle) { FadeOut(v, fade); return; }
        }
        /// <summary>Changes a running loop; the minigames use it for hum, hiss and ratchet load.</summary>
        public void LoopParam(int handle, float volume, float pitch) { if (handle <= 0) return; foreach (var v in voices) if (v.Busy && v.Handle == handle) { v.Vol = volume; v.S.pitch = Mathf.Clamp(pitch, .05f, 3f); return; } }
        static void FadeOut(Vx v, float fade) { if (fade <= .01f) { Free(v); return; } v.FadeTo = 0; v.FadeRate = 1f / fade; v.Handle = 0; }
        static void Free(Vx v) { v.S.Stop(); v.S.clip = null; v.Busy = false; v.Follow = null; v.Handle = 0; v.L.enabled = false; }
        void StopAllLoops(float fade) { jingles.Clear(); foreach (var v in voices) if (v.Busy && v.Loop) FadeOut(v, fade); }

        void Place(Vx v)
        {
            if (!v.Spatial) { v.Gain = 1; v.Cut = 21000; Apply(v); return; }
            if (v.Follow) v.Pos = v.Follow.position;
            if (graph != null)
            {
                if (Time.unscaledTime >= v.NextRoom) { v.Room = graph.Room(G.Layout.RoomAt(v.Pos)); v.NextRoom = Time.unscaledTime + .25f; }
                var p = graph.Evaluate(v.Room, v.Pos); float g = p.Gain, c = p.Cutoff; var at = p.Apparent;
                if (v.Info.Far && !p.SameRoom) { g = Mathf.Max(g, ThroughWall); c = Mathf.Max(c, WallCutoff); at = Vector3.Lerp(p.Apparent, v.Pos, .35f); } // it must stay readable through a wall
                if (v.Info.Around && !v.Loop && !v.Fresh && v.S.clip && v.S.clip.length < 6f) { g = Mathf.Max(g, v.Gain); c = Mathf.Max(c, v.Cut); } // he falls with it: the floor that is gone does not muffle its own glass
                v.T.position = at; if (v.Fresh) { v.Gain = g; v.Cut = c; } else { float k = 1 - Mathf.Exp(-dt * 9f); v.Gain = Mathf.Lerp(v.Gain, g, k); v.Cut = Mathf.Exp(Mathf.Lerp(Mathf.Log(v.Cut), Mathf.Log(c), k)); }
            }
            else { v.T.position = v.Pos; v.Gain = 1; v.Cut = 21000; }
            if (v.Info.Around) v.S.spatialBlend = AllRound((v.Pos - earPos).magnitude / v.S.maxDistance); v.Fresh = false; Apply(v);
        }
        /// <summary>A full house is not a loudspeaker. Among the seats it is all round, from the next room it has a direction.</summary>
        public static float AllRound(float part) => Mathf.Lerp(.4f, 1f, Mathf.InverseLerp(.22f, .6f, part));
        void Apply(Vx v)
        {
            float sub = v.Layer >= 0 ? Subtraction.LayerGain(subtraction, v.Layer, 5) : v.Spatial && v.Info.Bus == Bus.Sfx && !v.Info.Around ? 1f - .45f * subtraction : 1f;
            v.S.volume = Mathf.Clamp01(v.Vol * v.Info.Gain * v.Gain * v.Fade * sub * bus[(int)v.Info.Bus]); bool f = v.Cut < 17000f; if (v.L.enabled != f) v.L.enabled = f; if (f) v.L.cutoffFrequency = v.Cut;
        }
        void TickVoices()
        {
            double now = AudioSettings.dspTime;
            for (int i = 0; i < voices.Count; i++)
            {
                var v = voices[i]; if (!v.Busy) continue;
                if (v.Tracked && !v.Follow) { v.Tracked = false; if (v.Loop) FadeOut(v, .25f); if (!v.Busy) continue; } // whatever made the sound is gone
                if (v.Fade != v.FadeTo) { v.Fade = Mathf.MoveTowards(v.Fade, v.FadeTo, v.FadeRate * dt); if (v.Fade <= 0 && v.FadeTo <= 0) { Free(v); continue; } }
                if (!v.Loop && !v.S.isPlaying && now > v.At + .1) { Free(v); continue; }
                Place(v);
            }
            TickJingles(now);
        }

        // ---- the four notes, played by any toy, chime or phone in the building
        sealed class JingleRun { public int Handle, Left; public string Timbre; public Transform At; public bool Tracked; public float Gap; public double Next, CoverTo; /** as it was asked for, and as it is now: in danger it sinks */ public float Own, Detune; }
        readonly List<JingleRun> jingles = new(); double coverFrom, coverTo; JingleRun lastRun; const float JBeat = 60f / 112.5f;
        public bool JingleCovers { get { double n = AudioSettings.dspTime; return n >= coverFrom && n < coverTo; } }
        public int Jingle(string timbre, Transform at = null, int repeats = 1, float gap = 4f, float detune = 0f)
        {
            var j = new JingleRun { Handle = nextHandle++, Timbre = timbre, At = at, Tracked = at, Left = repeats < 0 ? int.MaxValue : Mathf.Max(1, repeats), Gap = Mathf.Max(.4f, gap), Next = AudioSettings.dspTime + .12, Own = Mathf.Clamp(detune, -12f, 12f), Detune = Mathf.Clamp(detune, -12f, 12f) }; jingles.Add(j); lastRun = j; return j.Handle;
        }
        void TickJingles(double now)
        {
            for (int i = jingles.Count - 1; i >= 0; i--)
            {
                var j = jingles[i]; if (j.Tracked && !j.At) { jingles.RemoveAt(i); continue; } if (now + .25 < j.Next) continue;
                double t = System.Math.Max(j.Next, now + .05), last = t; bool danger = notes.Withheld; float rate = j.Timbre == "box" ? 1.25f : 1f;
                for (int n = 0; n < 4; n++) { double when = t + FourNotes.Beat[n] * JBeat * rate; if (notes.Allow(n)) { Note(j, n, when); last = when + .75; } }
                coverFrom = t; coverTo = last; j.Next = t + 4 * JBeat * rate + j.Gap; lastRun = j; if (--j.Left <= 0) jingles.RemoveAt(i); if (danger) j.Detune = Mathf.Max(j.Own - 1.2f, j.Detune - .15f);
            }
        }
        void Note(JingleRun j, int n, double when)
        {
            string id = NoteName(j.Timbre, n); var c = Clip(id); if (!c) return; var info = SoundTable.Of("jingle_"); Vector3? at = j.At ? j.At.position : null;
            if (n == 0) { captionJingle ??= new SoundInfo("jingle", Bus.Sfx, caption: "cap_jingle", every: 9, range: 30); Caption(captionJingle, at); }
            Voice(id, c, info, null, j.At, .9f, Mathf.Pow(2, j.Detune / 12f), false, info.Distance, when);
        }
        SoundInfo captionJingle; readonly Dictionary<string, string[]> noteNames = new();
        string NoteName(string t, int n) { if (!noteNames.TryGetValue(t, out var a)) { a = new string[4]; for (int i = 0; i < 4; i++) a[i] = "jingle_" + t + "_" + (i + 1); noteNames[t] = a; } return a[n]; }
        void ResolveFourth()
        {
            var j = lastRun ?? new JingleRun { Timbre = "chime" }; j.Detune = j.Own; if (j.Tracked && !j.At) j = new JingleRun { Timbre = j.Timbre, Own = j.Own, Detune = j.Own };
            Note(j, 3, NextBeat(.2));
        }
    }
}
