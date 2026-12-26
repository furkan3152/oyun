using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
namespace OneWatching
{
    /// <summary>Plays the story: finds all chapters, runs one scene after the other, saves, survives death, jumps and errors.</summary>
    [ServiceProvider(60)]
    public sealed class StoryRunner : MonoBehaviour, IStory
    {
        readonly Dictionary<string, Beat> beats = new(); BeatOrder order; StoryState state; CancellationTokenSource cts; int generation; string redirect; bool running; ClosetClock closet = new(); readonly SkipHold skip = new();
        public string CurrentBeat => state?.Beat?.Id; public string CurrentChapter => state?.Beat?.Chapter.Id; public IReadOnlyList<string> BeatIds => order.Ids; public bool InCutscene => state != null && state.InCutscene; public StoryState State => state;
        /// <summary>Set when a scene threw something that is not a cancellation. The autoplay bot reports it.</summary>
        public Exception LastError { get; private set; }

        void Awake() { if (order == null) Build(); G.Story = this; }
        public void Build(IEnumerable<Chapter> chapters = null)
        {
            state = new StoryState(transform); chapters ??= typeof(StoryRunner).Assembly.GetTypes().Where(t => !t.IsAbstract && typeof(Chapter).IsAssignableFrom(t)).Select(t => (Chapter)Activator.CreateInstance(t));
            var ids = new List<string>(); beats.Clear();
            foreach (var ch in chapters.OrderBy(c => c.Order)) { int cp = 0; foreach (var b in ch.Beats()) { b.Chapter = ch; b.CheckpointIndex = b.Checkpoint ? cp++ : -1; beats.Add(b.Id, b); ids.Add(b.Id); } }
            order = new BeatOrder(ids);
        }
        void OnEnable() { Ev.PlayerDied += OnDied; Ev.RunStarted += OnRun; Ev.FilmPressed += state.OnFilm; Ev.BreathSetDone += state.OnBreathSet; Ev.LineStarted += state.OnLineStarted; Ev.LineFinished += state.OnLineFinished; }
        void OnDisable() { Ev.PlayerDied -= OnDied; Ev.RunStarted -= OnRun; Ev.FilmPressed -= state.OnFilm; Ev.BreathSetDone -= state.OnBreathSet; Ev.LineStarted -= state.OnLineStarted; Ev.LineFinished -= state.OnLineFinished; Halt(); }
        void OnRun() => state.Mom.Reset(); void OnDied(string _) { G.Game?.SetMeta("last_death", LastPose(G.Player)); Halt(); }
        /// <summary>What he was doing when it ended. On the second playthrough a mannequin at the mall stands like that.</summary>
        static string LastPose(IPlayer p) => p == null ? "reach" : p.HidingIn != null ? "cover_eyes" : p.IsFilming ? "copy_film" : p.IsRunning ? "copy_run" : p.IsCrouching ? "copy_crouch" : p.Flashlight ? "copy_flashlight" : "reach";

        void Update() => Tick(Time.deltaTime);
        public void Tick(float dt)
        {
            if (!running) return; state.Tick(dt);
            TickSkip(dt);
            var b = state.Beat; if (b == null || !b.Chapter.ClosetOpen || dt <= 0f || state.CutDepth > 0) return;
            var hide = G.Player?.HidingIn; string kind = hide != null && G.Layout != null && G.Layout.Hide.TryGetValue(hide, out var a) ? a.Kind : null;
            if (closet.Tick(hide, ClosetClock.Qualifies(kind), G.Enemies != null && G.Enemies.AnyoneHunting, GameInput.IdleSeconds, dt) && beats.ContainsKey("end.2_closet")) Redirect("end.2_closet");
            state.ClosetSeconds = closet.Seconds;
        }

        // ---- IStory
        void IStory.Start(string beatId) => Begin(beatId);
        public void Stop() { Halt(); state.Leave(); state.Enter(null, false); state.SetLive(false); state.ForgetObjective(); StoryContext.ForgetStage(); }
        /// <summary>Jumps over a part that can be left out. A part that must be seen runs forward instead.</summary>
        public void SkipCutscene() { state.Breaks++; skip.Push(); }
        void TickSkip(float dt)
        {
            bool open = dt > 0f && !(G.Game?.Paused ?? false), tape = open && state.CutDepth == 0 && state.InCutscene && !(G.Net != null && G.Net.Active), can = open && (tape || state.CutDepth > 0 || state.Speaking);
            if (!can) GameInput.ClearToggle(GameAction.Skip); // a tap that had nothing to skip must not wait for the next scene
            float f = skip.Tick(can && GameInput.Held(GameAction.Skip), tape, Time.unscaledDeltaTime); if (skip.Jumped) { GameInput.ClearToggle(GameAction.Skip); state.Breaks++; }
            if (G.Game != null) G.Game.FastForward = f;
        }

        void Halt() { generation++; running = false; skip.Reset(); if (G.Game != null) G.Game.FastForward = 1f; var c = cts; cts = null; c?.Cancel(); }
        public void Begin(string beatId)
        {
            Halt(); state.Leave(); string id = order.Resolve(beatId) ?? order.Ids.FirstOrDefault(); if (beatId != null && id != null && order.Resolve(beatId) == null) Debug.LogWarning($"Story: beat '{beatId}' does not exist, starting with '{id}'");
            if (id == null) { Debug.LogError("Story: there are no chapters"); return; }
            running = true; Loop(id, ++generation);
        }
        /// <summary>Ends the running scene as if it was finished and goes on with another one.</summary>
        internal void Redirect(string id) { id = order.Resolve(id); if (id == null || !running) return; redirect = id; cts?.Cancel(); }

        async void Loop(string id, int gen)
        {
            bool loading = true; int failures = 0;
            try
            {
                while (id != null && gen == generation)
                {
                    var b = beats[id]; cts = new CancellationTokenSource(); redirect = null; var c = new StoryContext(this, state, cts.Token);
                    if (loading) Clean(); state.Enter(b, loading); bool ok = false;
                    if (loading) Assume(id, c);
                    if (!loading && (b.When != null && !b.When(c) || G.Modes != null && G.Modes.ShouldSkipBeat(id))) { b.End?.Invoke(c); MarkDone(id); id = order.After(id); continue; }
                    if (G.Run is { } night) { night.Mind.Border(Beats.Chapter(id)); night.Mind.ReadAtBeat(); }
                    if (b.Checkpoint && !loading) G.Game?.SaveCheckpoint(id);
                    Ev.BeatStarted?.Invoke(id);
                    try { G.World?.SetStep(id); c.Early = b.Already?.Invoke(c) ?? false; b.Setup?.Invoke(c); if (G.Layout != null) c.PutOutDolls(order); if (b.Run != null) await b.Run(c); ok = true; }
                    catch (OperationCanceledException) { if (gen != generation) return; ok = redirect != null; } // stopped: whoever stopped it has already cleaned up, the table belongs to the next scene
                    catch (Exception e) { if (gen != generation) return; LastError = e; Debug.LogException(e); }
                    if (gen != generation) return; // stopped or started again while the scene was ending
                    if (ok || ++failures > 1) { try { b.End?.Invoke(c); } catch (Exception e) { LastError = e; Debug.LogException(e); } MarkDone(id); failures = 0; }
                    string next = redirect ?? (ok || failures == 0 ? order.Resolve(state.Next) ?? order.After(id) : id); loading = !ok && failures > 0; // a broken scene is tried once more from the start, then left behind
                    cts?.Cancel(); state.Leave(); if (state.EndRun) { state.EndRun = false; running = false; return; }
                    await Awaitable.NextFrameAsync(); if (gen != generation) return;
                    if (next == null) { Debug.LogWarning($"Story: nothing comes after '{id}'"); running = false; G.Game?.QuitToMenu(); return; }
                    id = next;
                }
            }
            catch (Exception e) { LastError = e; Debug.LogException(e); running = false; }
        }

        /// <summary>A clean table before a scene is loaded from a save or after death.</summary>
        void Clean()
        {
            var p = G.Player; G.Enemies?.DespawnAll(); G.Enemies?.CalmAll(); G.Audio?.StopVoice(); G.Audio?.WorldMute(0f, 0.2f); FilmSpots.Clear(); HidePlaces.Clear(); StoryContext.ForgetStage(); state.ForgetObjective(); state.SetLive(false); state.SetRec(false); closet = new ClosetClock();
            if (p != null) { if (p.Dead) p.Revive(); p.Unlock("cutscene"); if (p.HidingIn != null) p.LeaveHiding(); p.LeavePose(); p.Release(); p.ReleaseCamera(0f); p.EndSoftLook(0f); p.RefuseFilm = false; p.Drop(); }
            if (G.UI != null) { G.UI.Letterbox(false); G.UI.ClearSubtitles(); if (G.UI.PhoneOpen) G.UI.ClosePhone(); } if (G.Minigames != null && G.Minigames.Active) G.Minigames.Cancel();
        }
        /// <summary>Scenes that were never played in this run leave the flags they would have left.</summary>
        void Assume(string id, StoryContext c) { foreach (var i in order.Ids) { if (i == id) break; if (BeatOrder.MainLine(i) && beats[i].Assume != null && !c.Get("done." + i, false)) beats[i].Assume(c); } }
        static void MarkDone(string id) => G.Game?.Set("done." + id, true);
        void OnDestroy() { Halt(); if (ReferenceEquals(G.Story, this)) G.Story = null; }
    }
}
