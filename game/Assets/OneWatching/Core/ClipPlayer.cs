using System;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
namespace OneWatching
{
    /// <summary>
    /// Plays AnimationClips on an Animator without a controller. Cross-fades between a few slots, and has one optional
    /// masked layer on top (talking hands over a walk). Shared by Danny, Zoe, Peeky and the crowd.
    /// Call Tick(dt) once per frame. Clip time follows Time.timeScale by itself.
    /// </summary>
    public sealed class ClipPlayer : IDisposable
    {
        const int Slots = 4;
        struct Slot { public AnimationClip Clip; public AnimationClipPlayable P; public float Weight, From, To, T, Fade; public bool Loop; }
        sealed class Track
        {
            public AnimationMixerPlayable Mixer; public readonly Slot[] S = new Slot[Slots]; public int Cur = -1; public Action OnEnd; public float Speed = 1f;
        }

        readonly PlayableGraph graph; readonly AnimationLayerMixerPlayable layers; readonly Track body = new(), top = new();
        float topWeight, topTarget, topFade = 0.2f; bool disposed;

        public Animator Animator { get; }
        /// <summary>Clip being played or faded in on the body track.</summary>
        public AnimationClip Current => body.Cur < 0 ? null : body.S[body.Cur].Clip;
        public string CurrentName => Current ? Current.name : null;

        public ClipPlayer(Animator animator, string name = "ClipPlayer")
        {
            Animator = animator; animator.applyRootMotion = false;
            graph = PlayableGraph.Create(name); graph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
            layers = AnimationLayerMixerPlayable.Create(graph, 2);
            body.Mixer = AnimationMixerPlayable.Create(graph, Slots); top.Mixer = AnimationMixerPlayable.Create(graph, Slots);
            graph.Connect(body.Mixer, 0, layers, 0); graph.Connect(top.Mixer, 0, layers, 1); layers.SetInputWeight(0, 1f); layers.SetInputWeight(1, 0f);
            AnimationPlayableOutput.Create(graph, "out", animator).SetSourcePlayable(layers);
            graph.Play();
        }

        /// <summary>Bones the top layer may move (upper body). Without a mask the top layer moves everything.</summary>
        public void SetTopMask(AvatarMask mask) { if (mask) layers.SetLayerMaskFromAvatarMask(1, mask); }

        /// <summary>Cross-fades to a clip. Asking for the clip that already plays only changes its speed, unless restart is set.</summary>
        /// <param name="loop">null = use the clip's import setting</param>
        /// <param name="matchPhase">Start at the same point of the cycle as the current clip (walk to run without a foot skip).</param>
        public void Play(AnimationClip clip, float fade = 0.25f, float speed = 1f, bool? loop = null, bool matchPhase = false, bool restart = false, Action onEnd = null)
            => Start(body, clip, fade, speed, loop, matchPhase, restart, onEnd);

        /// <summary>Plays over the body, then fades out by itself if the clip does not loop.</summary>
        public void PlayTop(AnimationClip clip, float fade = 0.2f, float speed = 1f, bool? loop = null, Action onEnd = null)
        { if (!clip) return; Start(top, clip, topWeight < 0.05f ? 0f : fade, speed, loop, false, true, onEnd); topTarget = 1f; topFade = Mathf.Max(0.01f, fade); }
        public void StopTop(float fade = 0.2f) { topTarget = 0f; topFade = Mathf.Max(0.01f, fade); }

        /// <summary>Holds one frame of a clip. Used for mannequin pose snaps and photo poses.</summary>
        public void Hold(AnimationClip clip, float normalizedTime, float fade = 0f)
        {
            if (!clip) return;
            Start(body, clip, fade, 0f, false, false, true, null);
            body.S[body.Cur].P.SetTime(Mathf.Clamp01(normalizedTime) * clip.length); body.S[body.Cur].P.SetTime(Mathf.Clamp01(normalizedTime) * clip.length);
        }

        public float Speed { get => body.Speed; set { body.Speed = value; if (body.Cur >= 0) body.S[body.Cur].P.SetSpeed(value); } }
        /// <summary>0..1 position in the current clip (wrapped for loops).</summary>
        public float Phase { get { if (body.Cur < 0) return 0f; ref var s = ref body.S[body.Cur]; float n = (float)s.P.GetTime() / Mathf.Max(0.001f, s.Clip.length); return s.Loop ? Mathf.Repeat(n, 1f) : Mathf.Clamp01(n); } }

        void Start(Track t, AnimationClip clip, float fade, float speed, bool? loop, bool matchPhase, bool restart, Action onEnd)
        {
            if (disposed || !clip) return;
            if (!restart && t.Cur >= 0 && t.S[t.Cur].Clip == clip) { t.Speed = speed; t.S[t.Cur].P.SetSpeed(speed); t.OnEnd = onEnd; return; }
            double phase = matchPhase && t.Cur >= 0 ? Phase : 0;
            int k = -1; float low = float.MaxValue;
            for (int i = 0; i < Slots; i++) { if (i == t.Cur) continue; float w = t.S[i].Clip ? t.S[i].Weight : -1f; if (w < low) { low = w; k = i; } }
            Clear(t, k);
            for (int i = 0; i < Slots; i++) { ref var o = ref t.S[i]; o.From = o.Weight; o.To = 0f; o.T = 0f; o.Fade = fade; }
            ref var s = ref t.S[k];
            s.Clip = clip; s.Loop = loop ?? clip.isLooping; s.P = AnimationClipPlayable.Create(graph, clip); s.P.SetApplyFootIK(false); s.P.SetSpeed(speed);
            s.P.SetTime(phase * clip.length); s.P.SetTime(phase * clip.length); // twice, so the first frame does not see a time jump
            graph.Connect(s.P, 0, t.Mixer, k); s.From = 0f; s.To = 1f; s.T = 0f; s.Fade = t.Cur < 0 ? 0f : fade; s.Weight = 0f; t.Cur = k; t.Speed = speed; t.OnEnd = onEnd;
            Blend(t, 0f);
        }

        static void Clear(Track t, int i)
        { ref var s = ref t.S[i]; if (s.P.IsValid()) { t.Mixer.DisconnectInput(i); s.P.Destroy(); } s = default; }

        static void Blend(Track t, float dt)
        {
            float sum = 0f;
            for (int i = 0; i < Slots; i++)
            {
                ref var s = ref t.S[i]; if (!s.Clip) continue;
                s.T += dt; float k = s.Fade <= 0f ? 1f : Mathf.Clamp01(s.T / s.Fade); k = k * k * (3f - 2f * k);
                s.Weight = Mathf.Lerp(s.From, s.To, k); if (i != t.Cur && k >= 1f) { Clear(t, i); continue; }
                sum += s.Weight;
            }
            for (int i = 0; i < Slots; i++) if (t.S[i].Clip) t.Mixer.SetInputWeight(i, sum > 0.0001f ? t.S[i].Weight / sum : i == t.Cur ? 1f : 0f);
        }

        static void Advance(Track t)
        {
            if (t.Cur < 0) return; ref var s = ref t.S[t.Cur]; double time = s.P.GetTime(), len = s.Clip.length; if (len <= 0) return;
            if (s.Loop) { if (!s.Clip.isLooping && time >= len) s.P.SetTime(time % len); return; }
            if (time >= len) { if (!s.Clip.isLooping) s.P.SetTime(len); s.P.SetSpeed(0); var end = t.OnEnd; t.OnEnd = null; end?.Invoke(); }
        }

        public void Tick(float dt)
        {
            if (disposed || dt <= 0f) return;
            Blend(body, dt); Advance(body);
            if (top.Cur < 0) return;
            Blend(top, dt); Advance(top);
            ref var s = ref top.S[top.Cur];
            if (!s.Loop && topTarget > 0f && s.P.GetTime() >= s.Clip.length - topFade) topTarget = 0f;
            topWeight = Mathf.MoveTowards(topWeight, topTarget, dt / topFade); layers.SetInputWeight(1, topWeight);
            if (topWeight <= 0f && topTarget <= 0f) { for (int i = 0; i < Slots; i++) Clear(top, i); top.Cur = -1; }
        }

        public void Dispose() { if (disposed) return; disposed = true; if (graph.IsValid()) graph.Destroy(); }
    }
}
