using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Audio
{
    public sealed partial class AudioDirector
    {
        sealed class Mouth { public AudioSource S; public AudioLowPassFilter L; public AudioHighPassFilter H; public VoiceCrackleFilter K; public Transform T, From; public string Line, Who; public float End, Began; public bool Busy, Tracked, Clip, Follows3D; public Vector3 Pos; public int Room = -1; public float NextRoom; }
        readonly List<Mouth> mouths = new(); readonly float[] pcm = new float[256]; float level, tape = 1f;
        public bool Speaking { get { foreach (var m in mouths) if (m.Busy) return true; return false; } }
        /// <summary>0..1, follows the loudest voice; drives jaws and the video call meter.</summary>
        public float VoiceLevel => level;

        public float Say(string lineId, Transform from = null)
        {
            if (G.Lines == null || !G.Lines.Has(lineId)) { WarnOnce("line:" + lineId, $"Audio: line '{lineId}' does not exist"); return 1f; }
            var line = G.Lines.Get(lineId); string who = (line.Who ?? "").ToLowerInvariant(); var clip = AssetCatalog.Get<AudioClip>(line.ClipId); if (!clip && line.HasAudio) WarnOnce("vo", $"Audio: voice files are missing (first: '{lineId}'); using reading time");
            foreach (var m in mouths) if (m.Busy && m.Who == who) Hush(m); // nobody talks over himself
            Mouth v = null; foreach (var m in mouths) if (!m.Busy) { v = m; break; } if (v == null) { v = NewMouth(); mouths.Add(v); }
            float len = clip ? clip.length : line.ReadSeconds; v.Busy = true; v.Line = lineId; v.Who = who; v.From = from; v.Tracked = from; v.Began = Time.time; v.End = Time.time + len; v.Clip = clip; v.NextRoom = 0; v.Room = -1;
            bool pa = who == "pa", phone = !from && who == "mom"; var body = G.Player?.Transform; bool danny = who == "danny" && (!from || from == body);
            if (danny) { v.From = G.Player != null && G.Player.View != ViewMode.First ? body : null; v.Tracked = v.From; } // in first person his voice is inside your own head
            v.Follows3D = v.From || pa && speakers.Count > 0; if (pa && !v.From && speakers.Count > 0) v.Pos = NearestSpeaker();
            var s = v.S; s.Stop(); s.clip = clip; s.spatialBlend = v.Follows3D ? (danny ? .65f : 1f) : 0f; s.maxDistance = pa ? 70 : 60; /* with 30 metres and the steep curve the officers at the shop window, twelve metres off, spoke under the floor of what an ear can hear */ s.bypassReverbZones = !v.Follows3D; s.reverbZoneMix = pa ? 1.1f : .8f; s.panStereo = phone ? .12f : 0; s.pitch = Mathf.Min(3f, tape); s.priority = 4;
            v.H.enabled = pa || phone; v.H.cutoffFrequency = pa ? 380 : 300; v.L.enabled = pa || phone; v.L.cutoffFrequency = pa ? 3600 : 3900; v.K.Core.Begin(lineId); v.K.Core.Strength = Fray(v); PlaceMouth(v); if (clip) s.Play();
            string shown = !string.IsNullOrEmpty(line.Speaker) ? line.Speaker : Text("who_" + who); G.UI?.Subtitle(shown, GameInput.Expand(line.Text), len + .25f); Ev.LineStarted?.Invoke(lineId, len); return len;
        }
        public void StopVoice() { bool any = false; foreach (var m in mouths) if (m.Busy) { Hush(m); any = true; } if (any) G.UI?.ClearSubtitles(); }
        void Hush(Mouth m) { m.Busy = false; m.S.Stop(); m.S.clip = null; m.From = null; var id = m.Line; m.Line = null; Ev.LineFinished?.Invoke(id); }
        Mouth NewMouth()
        {
            var go = new GameObject("Voice line"); go.transform.SetParent(transform, false); var s = go.AddComponent<AudioSource>(); s.playOnAwake = false; s.dopplerLevel = 0; s.rolloffMode = AudioRolloffMode.Custom; s.SetCustomCurve(AudioSourceCurveType.CustomRolloff, carries);
            var l = go.AddComponent<AudioLowPassFilter>(); var h = go.AddComponent<AudioHighPassFilter>(); return new Mouth { S = s, L = l, H = h, K = go.AddComponent<VoiceCrackleFilter>(), T = go.transform };
        }
        /// <summary>The line itself is broken already; what is added lives with the night. Danger must be there: by day, or with nobody near, this is nothing.</summary>
        float Fray(Mouth m) { var e = G.Enemies; return VoiceCrackle.Amount(subtraction, G.Game?.Sanity ?? 100f, e != null && e.AnyoneHunting, m.Who == "mom"); }
        Vector3 NearestSpeaker() { int b = 0; float bd = float.MaxValue; for (int i = 0; i < speakers.Count; i++) { float d = graph.Evaluate(speakerRooms[i], speakers[i]).Distance; if (d < bd) { bd = d; b = i; } } return speakers[b]; }
        void PlaceMouth(Mouth m)
        {
            float g = 1; if (m.Follows3D)
            {
                if (m.From) m.Pos = m.From.position + (m.From.GetComponent<Camera>() ? Vector3.zero : Vector3.up * .1f);
                if (graph != null) { if (Time.unscaledTime >= m.NextRoom) { m.Room = graph.Room(G.Layout.RoomAt(m.Pos)); m.NextRoom = Time.unscaledTime + .3f; } var p = graph.Evaluate(m.Room, m.Pos); m.T.position = p.Apparent; g = Mathf.Max(p.Gain, .25f); if (m.Who != "pa") { bool f = p.Cutoff < 17000; m.L.enabled = f; if (f) m.L.cutoffFrequency = Mathf.Max(700, p.Cutoff); } }
                else m.T.position = m.Pos;
            }
            if (m.From && G.Net != null && G.Net.Active && m.From == G.Net.Partner) g *= settings?.Get(Cfg.VolPartner, 1f) ?? 1f;
            m.S.volume = Mathf.Clamp01(g * bus[(int)Bus.Voice]);
        }
        void TickSpeech()
        {
            float loud = 0, speed = G.Game?.FastForward ?? 1f; bool moved = speed != tape; tape = speed; // the tape runs forward: voices chirp along, and fall back into step when it stops
            for (int i = 0; i < mouths.Count; i++)
            {
                var m = mouths[i]; if (!m.Busy) continue; if (Time.time >= m.End) { Hush(m); continue; }
                if (moved && m.Clip) { m.S.pitch = Mathf.Min(3f, speed); if (speed <= 1f) { float at = Time.time - m.Began; if (at < m.S.clip.length - .05f) m.S.time = at; } }
                PlaceMouth(m); m.K.Core.Strength = speed > 1f ? 0f : Fray(m); if (speed > 1f) m.S.volume *= .55f; // game time, so the autoplay bot never waits for real speech
                if (m.Clip && m.S.isPlaying) { m.S.GetOutputData(pcm, 0); float sum = 0; for (int k = 0; k < pcm.Length; k++) sum += pcm[k] * pcm[k]; loud = Mathf.Max(loud, Mathf.Clamp01(Mathf.Sqrt(sum / pcm.Length) * 5.5f / Mathf.Max(.15f, m.S.volume))); }
                else if (!m.Clip) { float t = Time.time - m.Began; loud = Mathf.Max(loud, .25f + .35f * Mathf.Abs(Mathf.Sin(t * 11f)) * Mathf.Abs(Mathf.Sin(t * 2.3f + 1f))); }
            }
            level = Mathf.MoveTowards(level, loud, dt * (loud > level ? 14f : 6f));
        }
    }
}
