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
        readonly Dictionary<string, Beat> beats = new(); BeatOrder order; StoryState state; CancellationTokenSource cts; int generation; string redirect; bool running; ClosetClock closet = new(); CancellationTokenSource home; readonly SkipHold skip = new(); StoryContext scene; public const string Epilogue = "ep.01_no_footage";
        public string CurrentBeat => state?.Beat?.Id; public string CurrentChapter => state?.Beat?.Chapter.Id; public IReadOnlyList<string> BeatIds => order.Ids; public bool InCutscene => state != null && state.InCutscene; public StoryState State => state;
        /// <summary>Set when a scene threw something that is not a cancellation. The autoplay bot reports it.</summary>
        public Exception LastError { get; private set; }

        void Awake() { if (order == null) Build(); G.Story = this; }
        public void Build(IEnumerable<Chapter> chapters = null)
        {
            state = new StoryState(transform); state.Desk.Replay = n => { if (running) scene?.Beside(async c => { await c.Voicemail(n); }); }; chapters ??= typeof(StoryRunner).Assembly.GetTypes().Where(t => !t.IsAbstract && typeof(Chapter).IsAssignableFrom(t)).Select(t => (Chapter)Activator.CreateInstance(t));
            var ids = new List<string>(); beats.Clear();
            foreach (var ch in chapters.OrderBy(c => c.Order)) { int cp = 0; foreach (var b in ch.Beats()) { b.Chapter = ch; b.CheckpointIndex = b.Checkpoint ? cp++ : -1; beats.Add(b.Id, b); ids.Add(b.Id); } }
            order = new BeatOrder(ids); deaths.Clear(); foreach (var t in typeof(StoryRunner).Assembly.GetTypes()) if (!t.IsAbstract && typeof(DeathScene).IsAssignableFrom(t)) { var d = (DeathScene)Activator.CreateInstance(t); deaths[d.Id] = d; }
        }
        void OnEnable() { stills.On(); Ev.PlayerDied += OnDied; Ev.RunStarted += OnRun; Ev.FilmPressed += state.OnFilm; Ev.BreathSetDone += state.OnBreathSet; Ev.LineStarted += state.OnLineStarted; Ev.LineFinished += state.OnLineFinished; Ev.Answered += state.Desk.OnAnswered; Ev.VoicemailStopped += state.Desk.OnVoicemail; Ev.ObjectiveDone += OnTask; Ev.FilmSpotDone += OnClip; }
        void OnDisable() { stills.Off(); Ev.PlayerDied -= OnDied; Ev.RunStarted -= OnRun; Ev.FilmPressed -= state.OnFilm; Ev.BreathSetDone -= state.OnBreathSet; Ev.LineStarted -= state.OnLineStarted; Ev.LineFinished -= state.OnLineFinished; Ev.Answered -= state.Desk.OnAnswered; Ev.VoicemailStopped -= state.Desk.OnVoicemail; Ev.ObjectiveDone -= OnTask; Ev.FilmSpotDone -= OnClip; Halt(); }
        static void OnClip(string id) { foreach (var c in StoryTables.Clips) if (c.Id == id) G.Run?.Night.Once(NightCounters.Clips, c.Beat); }
        static void OnTask(string _) => G.Run?.Mind.AddStrain(Mind.By.Task);
        void OnRun() { state.Mom.Reset(); barks.New(); } void OnDied(string _) { G.Game?.SetMeta("last_death", LastPose(G.Player)); Halt(); }
        /// <summary>What he was doing when it ended. On the second playthrough a mannequin at the mall stands like that.</summary>
        static string LastPose(IPlayer p) => p == null ? "reach" : p.HidingIn != null ? "cover_eyes" : p.IsFilming ? "copy_film" : p.IsRunning ? "copy_run" : p.IsCrouching ? "copy_crouch" : p.Flashlight ? "copy_flashlight" : "reach";

        /** something looks at him in secret, a few times in a night (18-glimpses.md) */ readonly Glimpses glimpses = new(); /** and somebody takes pictures of him */ readonly NightStills stills = new(); /** what he says under his breath */ readonly NightBarks barks = new(); /** for two: what the friend did while one was not there */ readonly PairTape tape = new();
        void Update() => Tick(Time.deltaTime);
        public void Tick(float dt)
        {
            if (!running) return; state.Tick(dt); glimpses.Tick(state, dt); stills.Tick(state, dt); barks.Tick(state, dt); tape.Tick(state, dt);
            TickSkip(dt); if (dt > 0f && state.CutDepth == 0 && state.Reel == null) TickCloset(dt);
        }
        /// <summary>He settles down in a hiding place, nothing hunts him: c2.95 plays inside the running scene. Once in a run; whoever leaves before the door opens gets another chance.</summary>
        void TickCloset(float dt)
        {
            string id = order.Resolve(ClosetClock.Beat), hide = G.Player?.HidingIn; if (id == null || G.Game == null) return;
            bool open = (hide != null || home != null) && !G.Game.Get("done." + id, false) && ClosetClock.Open(order, state.Beat?.Id, G.Game.Get("no3_up", false)); if (!open && home == null) { if (closet.Seconds > 0f) closet = new ClosetClock(); state.ClosetSeconds = 0f; return; }
            bool full = closet.Tick(hide, open && ClosetClock.Qualifies(G.Player?.HideFamily), G.Enemies != null && G.Enemies.AnyoneHunting, GameInput.IdleSeconds, dt); state.ClosetSeconds = closet.Seconds;
            if (full) { MarkDone(id); G.Game.Keep("done." + id); G.Game.Set("occupied_at", hide); G.Game.Keep("occupied_at"); HidePlaces.Mark(hide); }
            if (home != null && open && closet.Seconds <= 0f) { home.Cancel(); home = null; } else if (home == null && open && closet.Seconds >= ClosetClock.Settles) { var t = CancellationTokenSource.CreateLinkedTokenSource(cts.Token); home = t; Settle(id, t); }
        }
        async void Settle(string id, CancellationTokenSource t) { try { await Play(beats[id], new StoryContext(this, state, t.Token)); } catch (OperationCanceledException) { } catch (Exception e) { LastError = e; Debug.LogException(e); } finally { if (home == t) home = null; } }
        static async Awaitable Play(Beat b, StoryContext c) { b.Setup?.Invoke(c); if (b.Run != null) await b.Run(c); b.End?.Invoke(c); }
        /// <summary>Plays a beat as a part of the running one. False when it does not exist or is left out.</summary>
        internal async Awaitable<bool> Inside(string id, StoryContext c)
        {
            string full = order.Resolve(id); if (full == null) { Debug.LogWarning($"Story: beat '{id}' does not exist"); return false; } var b = beats[full]; if (G.Modes != null && G.Modes.ShouldSkipBeat(full) || b.When != null && !b.When(c)) return false; Ev.BeatStarted?.Invoke(full); await Play(b, c); MarkDone(full); return true;
        }

        // ---- IStory
        void IStory.Start(string beatId) => Begin(beatId);
        public void Stop() { Halt(); state.Leave(); state.Enter(null, false); state.SetLive(false); state.ForgetObjective(); StoryContext.ForgetStage(); }
        /// <summary>Jumps over a part that can be left out. A part that must be seen runs forward instead.</summary>
        public void GoalAgain() => state?.Retell();
        public void SkipCutscene() { state.Breaks++; skip.Push(); }
        float stood; const float Moment = 1f, Brisk = 4f;
        void TickSkip(float dt)
        {
            bool open = dt > 0f && !(G.Game?.Paused ?? false), tape = open && state.CutDepth == 0 && state.InCutscene && !(G.Net != null && G.Net.Active), can = open && (tape || state.CutDepth > 0 || state.Speaking);
            if (!can) GameInput.ClearToggle(GameAction.Skip); // a tap that had nothing to skip must not wait for the next scene
            // against the clock a part he only has to stand through takes a quarter of its time, but never less than a moment
            bool stands = tape && state.Reel == null && state.Steady == 0 && StoryState.Timed; stood = stands ? stood + Time.unscaledDeltaTime : 0f;
            float f = Mathf.Max(stood > Moment ? Brisk : 1f, skip.Tick(can && GameInput.Held(GameAction.Skip), tape, Time.unscaledDeltaTime)); if (skip.Jumped) { GameInput.ClearToggle(GameAction.Skip); state.Breaks++; }
            if (G.Game != null) G.Game.FastForward = f;
        }

        void Halt() { generation++; running = false; scene = null; home = null; skip.Reset(); if (G.Game != null) G.Game.FastForward = 1f; var c = cts; cts = null; c?.Cancel(); }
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
                    var b = beats[id]; cts = new CancellationTokenSource(); redirect = null; var c = scene = new StoryContext(this, state, cts.Token); home = null;
                    if (loading) Clean(); state.Enter(b, loading); bool ok = false; Supply(b); if (loading) { state.Ending = null; state.Desk.Reload(x => order.IsBefore(order.Resolve(x), id)); } if (EndingBook.Current.Of(id) is { } last) { state.Ending = last; state.ForgetObjective(); G.UI?.TaskList(null); } // the door is open: no task stands over an ending, and none over its black
                    if (loading) Assume(id, c);
                    if (!loading && (b.When != null && !b.When(c) || G.Modes != null && G.Modes.ShouldSkipBeat(id))) { b.End?.Invoke(c); MarkDone(id); id = order.After(id); continue; }
                    if (loading && G.Game is { After: > 0 } left && state.Ending is { } seen) { left.HoldBlack = true; G.World?.SetStep(b.Step ?? id); await NightEnds(seen, gen, left.After); return; } // he stopped behind the last picture
                    if (G.Run is { } night) { night.Mind.Border(Beats.Chapter(id)); night.Mind.ReadAtBeat(); }
                    if ((b.Checkpoint || state.Ending != null && G.Game is { Mode: GameMode.Story }) && !loading) /* an ending is a place to go on from: whoever stops in it does not open the door again */ { NightWork.Now?.Save(); G.Game?.SaveCheckpoint(id); }
                    G.World?.SetStep(b.Step ?? id); Ev.BeatStarted?.Invoke(id); // whoever hears of the beat finds the building as it wants it
                    try { c.Early = b.Already?.Invoke(c) ?? false; b.Setup?.Invoke(c); if (G.Layout != null) c.PutOutDolls(order); if (b.Run != null) await b.Run(c); ok = true; }
                    catch (OperationCanceledException) { if (gen != generation) return; ok = redirect != null; } // stopped: whoever stopped it has already cleaned up, the table belongs to the next scene
                    catch (Exception e) { if (gen != generation) return; LastError = e; Debug.LogException(e); }
                    if (gen != generation) return; // stopped or started again while the scene was ending
                    if (ok) state.PassedSides(); if (ok || ++failures > 1) { try { b.End?.Invoke(c); } catch (Exception e) { LastError = e; Debug.LogException(e); } MarkDone(id); failures = 0; }
                    string next = redirect ?? (ok || failures == 0 ? order.Resolve(state.Next) ?? order.After(id) : id); loading = !ok && failures > 0; // a broken scene is tried once more from the start, then left behind
                    bool over = !loading && redirect == null && state.Ending != null && id == order.Resolve(state.Ending.Scene); if (!loading && redirect == null && !over && Decide(id)) { next = order.Resolve(state.Ending.Scene); over = next == null; }
                    cts?.Cancel(); state.Leave(); if (state.EndRun) { state.EndRun = false; running = false; return; }
                    if (over) { await NightEnds(state.Ending, gen); return; }
                    await Awaitable.NextFrameAsync(); if (gen != generation) return;
                    if (next == null) { Debug.LogWarning($"Story: nothing comes after '{id}'"); running = false; G.Game?.QuitToMenu(); return; }
                    if (G.Modes != null && G.Modes.EndsBefore(next)) { cts = new CancellationTokenSource(); try { await G.Modes.Decided(null, cts.Token); } catch (OperationCanceledException) { return; } if (gen != generation) return; }
                    id = next;
                }
            }
            catch (Exception e) { LastError = e; Debug.LogException(e); running = false; }
        }

        /// <summary>At the end of c5.05, c5.06 and c5.07 the night is asked. True: one of the five begins now.</summary>
        bool Decide(string window)
        {
            if (G.Run is not { } run || state.EndRun || EndingBook.Current.Resolve(window, run.Night.Value) is not { } e) return false; if (order.Resolve(e.Scene) == null) { Debug.LogError($"Story: ending '{e.Scene}' has no scene"); var last = EndingBook.Current.Endings[^1]; if (Beats.Short(last.Window) != Beats.Short(window) || order.Resolve(last.Scene) == null) return false; e = last; } // the last one is always possible
            state.Ending = e; G.Game?.Set("ending", e.Id); Ev.EndingDecided?.Invoke(e.Id); return true;
        }
        const string OtherTape = "co3.08_the_other_tape"; /** the name of the one who is still in there */ static string StayedBehind() { int who = (G.Coop?.State?.Num(LastHour.Left) ?? 0) - 1; if (who < 0) who = G.Game?.Get(LastHour.Left, 0) - 1 ?? 0; return who == 1 ? "ZOE" : "DANNY"; }
        /// <summary>After the last picture: counted and saved, the credits, the two officers, and one more view. Then the menu.</summary>
        /// <param name="from">0: the ending has just been reached; else what SaveData.After says</param>
        async Awaitable NightEnds(EndingBook.Ending e, int gen, int from = 0)
        {
            cts = new CancellationTokenSource(); var t = cts.Token; var c = scene = new StoryContext(this, state, t); state.SetLive(false); state.SetRec(false); if (from == 0) G.Game?.FinishEnding(e.Id); _ = G.UI?.Fade(1f, 0f, t); var behind = state.CreditsPicture; state.CreditsPicture = null; bool two = EndingBook.Current.IsOfTwo(e.Id);
            async Awaitable Part(Func<Awaitable> what) { try { await what(); } catch (OperationCanceledException) { } catch (Exception x) { LastError = x; Debug.LogException(x); } }
            if (G.UI != null && from < 2) await Part(async () => await G.UI.Page("credits", new PageArgs { Thread = two ? new[] { e.Id, StayedBehind() } : new[] { e.Id }, Frame = behind }, t)); if (gen != generation) return; G.Game?.AfterCame(2);
            if (two) await Part(async () => { if (order.Resolve(OtherTape) is { } tape) await Play(beats[tape], c); }); /* not told to anybody: the net would take it for a new place to go on from, and each of them watches alone */ else if (e.Epilogue is "after" or "coda") await Part(async () => await Inside(Epilogue, c)); if (gen != generation) return;
            G.Game?.AfterCame(0); if (G.UI != null) await Part(async () => await G.UI.Page("views", new PageArgs(), t)); if (gen != generation) return;
            state.Leave(); running = false; state.Ending = null; G.Game?.QuitToMenu();
        }

        // ---- death
        readonly Dictionary<string, DeathScene> deaths = new(StringComparer.Ordinal); const float DeathLongest = 12f, DeathBrief = 1.5f, DeathSkip = 2f;
        /// <summary>The running scene has been stopped by OnDied. What the death puts up stays standing until the next scene begins, so that the last picture is still there while it goes black.</summary>
        public async Awaitable<bool> Death(string id, string cause, bool brief, CancellationToken ct)
        {
            if (id == null || !deaths.TryGetValue(id, out var d)) return false;
            if (G.Enemies != null) G.Enemies.Still = true; await Awaitable.NextFrameAsync(ct); // everybody has heard of the death by now; OnDied would stop what begins here
            Halt(); state.Leave(); int gen = generation, breaks = state.Breaks; var stop = cts = CancellationTokenSource.CreateLinkedTokenSource(ct); var c = scene = new StoryContext(this, state, stop.Token); bool over = false, failed = false; brief |= c.Speedrun; Layout.Anchor at = null; foreach (var x in G.Layout.Deaths) if (x.Id == id && x.At != null && !G.Layout.TryGet(x.At, out at)) G.Layout.Hide.TryGetValue(x.At, out at);
            async void Act() { try { await d.Play(c, new DeathShot(cause, brief, at)); } catch (OperationCanceledException) { } catch (Exception e) { LastError = e; Debug.LogException(e); failed = true; } over = true; }
            running = true; state.CutDepth = 1; float s = 0f, limit = brief ? DeathBrief : Mathf.Min(d.Seconds, DeathLongest);
            try { Act(); while (!over && s < limit && !(s > DeathSkip && state.Breaks != breaks)) { await Awaitable.NextFrameAsync(ct); if (gen != generation) return true; s += Mathf.Max(0f, state.Dt); } }
            finally { if (gen == generation) { running = false; stop.Cancel(); if (G.Game != null) G.Game.FastForward = 1f; } }
            if (!failed || s > .5f) return true; state.Leave(); if (G.Enemies != null) G.Enemies.Still = false; return false;
        }

        /// <summary>A clean table before a scene is loaded from a save or after death.</summary>
        void Clean()
        {
            var p = G.Player; G.Enemies?.DespawnAll(); G.Enemies?.CalmAll(); if (G.Enemies != null) G.Enemies.DarkFrame = false; G.World?.ResetState(); NightThings.Forget(); NightWork.Now?.Forget(); G.Audio?.StopVoice(); G.Audio?.WorldMute(0f, 0.2f); FilmSpots.Clear(); HidePlaces.Clear(); StoryContext.ForgetStage(); state.ForgetObjective(); state.SetLive(false); state.SetRec(false); closet = new ClosetClock(); if (G.Game?.Get("occupied_at", "") is { Length: > 0 } his) HidePlaces.Mark(his);
            if (p != null) { if (p.Dead) p.Revive(); p.Unlock("cutscene"); if (p.HidingIn != null) p.LeaveHiding(); p.LeavePose(); p.Release(); p.ReleaseCamera(0f); p.EndSoftLook(0f); p.RefuseFilm = false; p.Drop(); if (p.Held != null && !(G.Things?.Has(p.Held) ?? false)) p.Hold(null); }
            if (G.UI != null) { G.UI.Letterbox(false); G.UI.ClearSubtitles(); if (G.UI.PhoneOpen) G.UI.ClosePhone(); } if (G.Minigames != null && G.Minigames.Active) G.Minigames.Cancel();
        }
        /// <summary>Scenes that were never played in this run leave the flags they would have left.</summary>
        void Assume(string id, StoryContext c) { foreach (var i in order.Ids) { if (i == id) break; if (!BeatOrder.MainLine(i) || !BeatOrder.SameNight(i, id) || beats[i].Assume == null || c.Get("done." + i, false)) continue; state.Assumed = i; beats[i].Assume(c); } state.Assumed = null; }
        /// <summary>Current that the plan has brought back before this beat is there, also when nobody ever stood at the panel.</summary>
        void Supply(Beat b) { if (G.Run == null || G.Layout == null) return; if (planOf != G.Layout) plan = new NightPlan(planOf = G.Layout); G.Run.Panels.Fill(plan, b.Step ?? b.Id); } NightPlan plan; Layout planOf;
        static void MarkDone(string id) => G.Game?.Set("done." + id, true);
        void OnDestroy() { Halt(); if (ReferenceEquals(G.Story, this)) G.Story = null; }
    }
}
