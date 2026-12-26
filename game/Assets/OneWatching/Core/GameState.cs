using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace OneWatching
{
    /// <summary>The run: flags, sanity, panic, saves, death, endings, scene changes. The deciding parts are in RunState, SanityLedger, DeathLog and Endings.</summary>
    [ServiceProvider(-1000), DefaultExecutionOrder(-1000)]
    public sealed class GameState : MonoBehaviour, IGame
    {
        public const string BootScene = "Boot", MallScene = "Mall";
        static CommandLine cmd; static string root;
        /// <summary>Command line of this process. Available before the services exist.</summary>
        public static CommandLine Args => cmd ??= new CommandLine(Environment.GetCommandLineArgs());
        /// <summary>Where saves and settings live. The bot and "-profile name" use their own folder, so they never touch the player's saves.</summary>
        public static string DataRoot => root ??= Args.Str("profile") is string p ? Path.Combine(Application.persistentDataPath, "profile_" + p) : Args.Autoplay ? Path.Combine(Application.persistentDataPath, "bot") : Application.persistentDataPath;
        /// <summary>PlayMode tests start the game with their own arguments. Call it before Bootstrap.Run.</summary>
        public static void UseArgs(params string[] args) { cmd = new CommandLine(args); root = null; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { cmd = null; root = null; }

        RunState run = new(); FlagBag meta = new(); SaveSystem disk; readonly StareMeter stare = new(); CancellationTokenSource seq; bool booted;
        float panic, envLight = 1f, envAt, idleShown; bool paused, inMenu = true, dying, leaving; float baseScale = 1f, forward = 1f; bool audioWasPaused;
        public GameMode Mode => run.Mode; public Difficulty Difficulty => run.Difficulty; public CommandLine Cmd => Args;
        public float Sanity => run.Sanity.Value; public float Panic => panic; public int Views => run.Views; public float RunTime => run.RunTime; public bool InMenu => inMenu;
        public string LastCheckpoint => run.Checkpoint?.Beat; public int DeathsHere => run.Deaths.At(LastCheckpoint); public float EnemyEase => run.Deaths.Ease(LastCheckpoint, Difficulty, Mode);
        public int FinishedRuns => meta.Get("playthroughs", 0); public bool NewGamePlus => FinishedRuns > 0; public bool Busy { get; private set; } public bool HoldBlack { get; set; }
        /// <summary>Speed of game time while playing; the bot raises it. Pausing goes back to this value.</summary>
        public float BaseTimeScale { get => baseScale; set { baseScale = Mathf.Clamp(value, 0.1f, 8f); ApplyTime(); } }
        public float FastForward { get => forward; set { value = Mathf.Clamp(value, 1f, 8f); if (forward == value) return; forward = value; ApplyTime(); } }
        public NightRun Run => run.Night; public DeathLog Deaths => run.Deaths; public SanityLedger Ledger => run.Sanity;

        void Awake()
        {
            G.Game = this; disk = new SaveSystem(DataRoot); if (Args.Has("wipe")) { disk.Delete(GameMode.Story); disk.Delete(GameMode.Coop); } else meta = disk.ReadMeta();
            Ev.PlayerDied += OnPlayerDied; Application.quitting += OnQuit;
            if (Args.Autoplay || Args.Has("speed")) baseScale = Mathf.Clamp(Args.Num("speed", 1f), 0.1f, 8f);
            ApplyTime();
        }
        void OnDestroy() { Ev.PlayerDied -= OnPlayerDied; Application.quitting -= OnQuit; seq?.Cancel(); disk.Flush(); Time.timeScale = 1f; AudioListener.pause = false; if (ReferenceEquals(G.Game, this)) G.Game = null; }
        void OnQuit() => disk.Flush();

        /// <summary>Called by Bootstrap when every service exists: straight into a beat from the command line, or the menu.</summary>
        public void Boot()
        {
            if (booted) return; booted = true;
            string at = Args.Str("checkpoint"); bool go = Args.Autoplay || at != null || Args.Has("mode");
            if (go)
            {
                var mode = Args.Str("mode", "story").ToLowerInvariant() switch { "coop" => GameMode.Coop, "speedrun" => GameMode.Speedrun, _ => GameMode.Story };
                NewRun(mode, Enum.TryParse(Args.Str("difficulty", "Creator"), true, out Difficulty d) ? d : Difficulty.Creator, at); return;
            }
            if (G.UI == null) { Debug.LogWarning("GameState: no UI service, starting the story directly."); NewRun(GameMode.Story, Difficulty.Creator); return; }
            if (G.Settings != null && !G.Settings.On(Cfg.WarningSeen)) G.UI.ContentWarning(() => { G.Settings.Set(Cfg.WarningSeen, 1); ShowMenu(); });
            else ShowMenu();
        }
        void ShowMenu() { inMenu = true; Ev.MenuEntered?.Invoke(); G.UI?.ShowMenu(); _ = HasSave; if (disk.Recovered && !toldRecovered) { toldRecovered = true; Say("core_save_recovered", 6f); } } bool toldRecovered;
        static void Say(string id, float seconds) { if (G.UI == null) return; if (G.Lines != null && G.Lines.Has(id)) G.UI.Toast(G.Lines.Get(id).Text, seconds); else Debug.LogWarning("GameState: missing line " + id); }

        // ---- sanity, panic, views
        public void AddSanity(float delta, string reason) { float d = run.Sanity.Apply(reason, delta, Beats.Chapter(G.Story?.CurrentBeat ?? run.Beat)); if (d != 0) Ev.SanityChanged?.Invoke(Sanity); }
        public void AddPanic(float delta) => panic = Mathf.Clamp(panic + delta, 0, 100);
        public void AddViews(int delta) { if (delta == 0) return; int old = run.Views; run.Views = (int)Mathf.Clamp((long)old + delta, 0, int.MaxValue); Ev.ViewsChanged?.Invoke(run.Views, run.Views - old); }

        // ---- flags and items
        public T Get<T>(string key, T fallback = default) => run.Flags.Get(key, fallback); public void Set<T>(string key, T value) => run.Flags.Set(key, value); public bool HasFlag(string key) => run.Flags.Has(key); public void Keep(string key) => run.Keep(key);
        public T Meta<T>(string key, T fallback = default) => meta.Get(key, fallback); public void SetMeta<T>(string key, T value) { meta.Set(key, value); metaDirty = true; } bool metaDirty;
        /// <summary>Forgets every playthrough, ending and saved run. Settings stay.</summary>
        public void WipeMeta() { int n = meta.Get("wipes", 0); meta.Clear(); meta.Set("wipes", n + 1); metaDirty = true; disk.Delete(GameMode.Story); disk.Delete(GameMode.Coop); saves.Clear(); saves[GameMode.Story] = saves[GameMode.Coop] = null; }
        public int ItemCount(string id) => run.Items.TryGetValue(id, out var n) ? n : 0;
        public void AddItem(string id, int n = 1) { if (n == 0) return; int c = Mathf.Max(0, ItemCount(id) + n); if (c == 0) run.Items.Remove(id); else run.Items[id] = c; Ev.ItemChanged?.Invoke(id, c); }
        public bool UseItem(string id, int n = 1) { if (n <= 0 || ItemCount(id) < n) return false; AddItem(id, -n); return true; }
        public bool EndingSeen(string id) { int i = Endings.Index(id); return i > 0 && meta.Get("endings", new List<int>()).Contains(i); }

        // ---- saves
        readonly Dictionary<GameMode, SaveData> saves = new();
        SaveData Saved(GameMode m) { if (!saves.TryGetValue(m, out var d)) saves[m] = d = disk.Read(m); return d; }
        public bool HasSave => HasSaveFor(GameMode.Story); public bool HasSaveFor(GameMode m) => Saved(m) != null;
        /// <summary>For the menu: beat, date, run time, difficulty of the saved run. Null when there is none.</summary>
        public SaveData SaveInfo(GameMode m) => Saved(m);
        public void SaveCheckpoint(string beatId)
        {
            if (string.IsNullOrEmpty(beatId)) return;
            if (!run.Save(beatId)) return; stare.Reset(); Commit(run.Checkpoint); Ev.Checkpoint?.Invoke(beatId);
        }
        void Commit(SaveData d) { if (d == null || d.Mode == GameMode.Speedrun) return; saves[d.Mode] = d; disk.Write(d); }

        // ---- runs
        /// <summary>"-habits LOOK=.6,HIDE=-.5" for tests; "-habits" alone sets all of them to 0.</summary>
        void ForceHabits() { if (Args.Has("habits")) run.Night.Mind.Force(Args.Str("habits")); }
        public void NewRun(GameMode mode, Difficulty difficulty, string startBeat = null)
        {
            run = new RunState { Mode = mode, Difficulty = difficulty }; int seed = (int)Args.Num("seed", -1); if (seed < 0) seed = (int)(DateTime.UtcNow.Ticks & 0x3fffffff);
            run.Flags.Set("seed", seed); run.Flags.Set("playthrough", FinishedRuns + 1); run.Night.Read(run.Flags); ForceHabits(); UnityEngine.Random.InitState(seed); SetMeta("zero_watching", false);
            string beat = startBeat ?? (mode == GameMode.Coop ? Beats.CoopStart : Beats.StoryStart); run.Save(beat); Commit(run.Checkpoint);
            Begin(ct => EnterRun(beat, true, ct));
        }
        public void Continue() => Continue(GameMode.Story);
        public void Continue(GameMode mode)
        {
            var d = Saved(mode); if (d == null) { Debug.LogWarning("GameState: nothing to continue"); return; }
            run = new RunState(); run.Load(d); ForceHabits(); SetMeta("zero_watching", false); Begin(ct => EnterRun(d.Beat, true, ct));
        }
        public void RestartFromCheckpoint() { if (run.Checkpoint == null || inMenu) return; Begin(ct => Respawn(null, ct)); }
        public void QuitToMenu() => Begin(ToMenu);
        public void FinishEnding(string endingId)
        {
            int i = Endings.Index(endingId); string id = i > 0 ? Endings.All[i - 1] : endingId;
            if (i > 0)
            {
                var seen = new List<int>(meta.Get("endings", new List<int>())); if (!seen.Contains(i)) seen.Add(i); SetMeta("endings", seen);
                SetMeta("ending_last", i); SetMeta("ending_count_" + i, meta.Get("ending_count_" + i, 0) + 1); SetMeta("playthroughs", FinishedRuns + 1); SetMeta("zero_watching", i == 8);
                SetMeta("run_last_seconds", RunTime); string best = "best_" + Mode.ToString().ToLowerInvariant(); if (i > 2 && (meta.Get(best, 0f) <= 0 || RunTime < meta.Get(best, 0f))) SetMeta(best, RunTime);
                // what the player did, for "Did we already do the burger?"
                foreach (var k in new List<string>(run.Flags.Keys)) if (k.StartsWith("did_", StringComparison.Ordinal)) SetMeta("last_" + k, run.Flags.Get<object>(k)?.ToString());
            }
            Commit(run.AfterEnding(id)); FlushMeta(); Ev.EndingReached?.Invoke(id);
        }

        /// <summary>Runs one scene change or death at a time. A new one replaces the old one.</summary>
        async void Begin(Func<CancellationToken, Awaitable> step)
        {
            seq?.Cancel(); var mine = seq = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken); Busy = true;
            try { await step(mine.Token); }
            catch (OperationCanceledException) { }
            catch (Exception x) { Debug.LogException(x); }
            finally { if (seq == mine) { seq = null; Busy = dying = leaving = false; } mine.Dispose(); }
        }
        /// <summary>The interface returns quietly when a fade is replaced. The step that was replaced must not go on and load a scene over the new one.</summary>
        static async Awaitable Fade(float to, float s, CancellationToken ct) { if (G.UI != null) await G.UI.Fade(to, s, ct); ct.ThrowIfCancellationRequested(); }

        async Awaitable EnterRun(string beat, bool loadScene, CancellationToken ct)
        {
            leaving = true; Halt(); await Fade(1, inMenu ? 1.2f : 0.5f, ct); await FadeBlack(ct); StopEverything(); leaving = false;
            if (loadScene) await LoadScene(MallScene, ct);
            inMenu = false; panic = 0; stare.Reset(); GameInput.ResetIdle(); RaiseAll(); Ev.RunStarted?.Invoke(); await StartBeat(beat, 0.9f, ct);
        }
        async Awaitable Respawn(string ending, CancellationToken ct)
        {
            Halt(); await FadeBlack(ct); StopEverything(); await Awaitable.NextFrameAsync(ct); // what waited on the old scene ends now, before the new one begins
            var d = run.Rewind(); Commit(d); panic = 0; stare.Reset(); GameInput.ResetIdle(); RaiseAll(); if (G.Player != null && G.Player.Dead) G.Player.Revive(); else Ev.PlayerRevived?.Invoke(); // Revive raises the event itself
            await StartBeat(ending ?? d.Beat, 0.45f, ct);
        }
        async Awaitable StartBeat(string beat, float fadeIn, CancellationToken ct)
        {
            HoldBlack = false; if (G.Story == null) { Debug.LogWarning("GameState: no story service, cannot start " + beat); await Fade(0, fadeIn, ct); return; }
            G.Story.Start(beat);
            await Awaitable.NextFrameAsync(ct); await Awaitable.NextFrameAsync(ct); await Awaitable.EndOfFrameAsync(ct); // the first lit frame compiles shaders behind the black
            if (!HoldBlack) await Fade(0, fadeIn, ct);
        }
        async Awaitable ToMenu(CancellationToken ct)
        {
            leaving = true; Halt(); await Fade(1, 0.6f, ct); await FadeBlack(ct); StopEverything(); if (G.Net != null && G.Net.Active) G.Net.Leave();
            inMenu = true; panic = 0; FlushMeta(); await LoadScene(BootScene, ct); ShowMenu(); await Fade(0, 0.8f, ct);
        }
        static Awaitable FadeBlack(CancellationToken ct) => Fade(1, 0f, ct);
        /// <summary>The story stops and an open pause menu closes, whatever comes next.</summary>
        void Halt() { G.Story?.Stop(); FastForward = 1f; if (paused) { Paused = false; G.UI?.ShowPause(false); } }
        static void StopEverything()
        {
            // one service that fails to clean up must not keep the player from getting back into the game
            void Try(Action a) { try { a(); } catch (Exception x) { Debug.LogException(x); } }
            Try(() => G.Minigames?.Cancel()); Try(() => G.Audio?.StopVoice()); Try(() => G.Audio?.WorldMute(0, 0.3f)); Try(() => G.Enemies?.DespawnAll()); Try(() => G.Enemies?.SetCrowd("none"));
            Try(() => { if (G.UI == null) return; G.UI.ClosePhone(); G.UI.ClearSubtitles(); G.UI.Letterbox(false); G.UI.Prompt(null); });
            Try(() => { if (G.Player == null) return; G.Player.LeaveHiding(); G.Player.LeavePose(); G.Player.Release(); G.Player.EndSoftLook(0); G.Player.ReleaseCamera(0); if (G.Player.Carried) G.Player.Drop(); });
            Try(() => { G.World?.Hazards?.Vacuums(false); G.World?.Hazards?.Toys(false); }); Try(FilmSpots.Clear); Try(HidePlaces.Clear);
        }
        void RaiseAll() { Ev.SanityChanged?.Invoke(Sanity); Ev.ViewsChanged?.Invoke(Views, 0); }

        static async Awaitable LoadScene(string name, CancellationToken ct)
        {
            if (!Application.CanStreamedLevelBeLoaded(name)) { Debug.LogWarning($"GameState: scene '{name}' is not in the build; staying in '{SceneManager.GetActiveScene().name}'."); return; }
            Application.backgroundLoadingPriority = UnityEngine.ThreadPriority.High; var op = SceneManager.LoadSceneAsync(name, LoadSceneMode.Single);
            while (!op.isDone) await Awaitable.NextFrameAsync(ct);
            await Resources.UnloadUnusedAssets(); GC.Collect(); await Awaitable.NextFrameAsync(ct);
        }

        // ---- death
        /// <summary>A death while the picture is already going dark for a new run or the menu does not count.</summary>
        void OnPlayerDied(string cause) { if (dying || inMenu || leaving) return; dying = true; Begin(ct => Die(cause ?? "", ct)); }
        async Awaitable Die(string cause, CancellationToken ct)
        {
            dying = true; string beat = G.Story?.CurrentBeat ?? run.Beat; int chapter = Beats.Chapter(beat); var p = G.Player; string room = p != null ? G.World?.RoomAt(p.Transform.position) : null;
            bool peeky = DeathLog.IsPeeky(cause), mannequin = DeathLog.IsMannequin(cause); float looked = stare.Total; Halt(); G.Minigames?.Cancel(); G.UI?.ClosePhone();
            run.Deaths.Add(cause, LastCheckpoint, room); int here = run.Deaths.At(LastCheckpoint);
            bool last = false;
            if (chapter == 5 && (peeky || mannequin)) { AddSanity(-3, SanityReason.Catch); int c = Get("catches", 0) + 1; Set("catches", c); last = c >= Gaze.FinalCatches(Difficulty); }
            else if (peeky) AddSanity(-2, SanityReason.KilledByPeeky); else if (mannequin) AddSanity(-1, SanityReason.KilledByMannequin);

            var frame = p?.DeathFrame;
            float len = DeathLog.KillSeconds(peeky ? run.Deaths.ByPeeky : mannequin ? run.Deaths.ByMannequin : 3);
            if (len >= 0 && G.Enemies != null)
            {
                bool done = false; G.Enemies.KillCam(peeky ? "peeky" : "mannequin", () => done = true);
                float limit = len > 0 ? len : 9f; for (float t = 0; t < limit && !done; t += Time.unscaledDeltaTime * Mathf.Max(1f, Time.timeScale)) await Awaitable.NextFrameAsync(ct);
            }
            await FadeBlack(ct);
            if (last) { FinishCatch(); await Respawn(Endings.NumberEight, ct); return; } // the story goes on somewhere else: no joke thumbnail here
            if (G.UI != null) await G.UI.ShowDeath(new DeathInfo { Cause = cause, Room = room, Frame = frame, LookedSeconds = peeky ? looked : 0f, DeathsHere = here }, ct);
            bool dontLook = run.Deaths.SendDontLook(room), transcript = run.Deaths.SendTranscript(cause); if (transcript) run.Deaths.TranscriptSent = true;
            await Respawn(null, ct); dying = Busy = false; await Hints(dontLook, transcript, ct); // the game runs again while the messages wait for their moment
        }
        void FinishCatch() => Set("ended_by_catches", true);
        float momVoiceAt = -999f;
        async Awaitable Hints(bool dontLook, bool transcript, CancellationToken ct)
        {
            if (!dontLook && !transcript || G.UI == null || G.Lines == null) return;
            await Awaitable.WaitForSecondsAsync(3f, ct);
            if (transcript && G.Lines.Has("core_closet_transcript")) G.UI.AddMessage(G.Lines.Has("core_sender_mom") ? G.Lines.Get("core_sender_mom").Text : "Mom", "core_closet_transcript");
            if (!dontLook) return;
            while (Time.time - momVoiceAt < 60f || (G.Audio != null && G.Audio.Speaking)) await Awaitable.NextFrameAsync(ct); // never close to Mom's voice
            var l = G.Lines.Has("core_dont_look") ? G.Lines.Get("core_dont_look") : null; if (l != null) { G.UI.Chat(l.User, l.Text); Ev.ChatMessage?.Invoke(l.User, l.Text); }
        }

        // ---- time
        /// <summary>In co-op the world goes on; only the menu opens.</summary>
        public bool Paused { get => paused; set { if (paused == value) return; paused = value; ApplyTime(); } }
        bool Frozen => paused && !(G.Net != null && G.Net.Active);
        void ApplyTime() { Time.timeScale = Frozen ? 0f : Mathf.Min(8f, baseScale * forward); if (audioWasPaused != Frozen) { audioWasPaused = Frozen; AudioListener.pause = Frozen; } }
        void OnApplicationFocus(bool focus)
        {
            if (focus || Args.Autoplay || Application.isEditor || inMenu || Busy || paused || (G.Net != null && G.Net.Active)) return;
            Paused = true; G.UI?.ShowPause(true);
        }

        void OnEnable() { Ev.LineStarted += OnLine; }
        void OnDisable() { Ev.LineStarted -= OnLine; }
        void OnLine(string id, float seconds) { if (G.Lines != null && G.Lines.Has(id) && G.Lines.Get(id).Who == "mom") momVoiceAt = Time.time + seconds; }

        void Update()
        {
            GameInput.Tick();
            FlushMeta();
            var err = disk.TakeError(); if (err != null) { Debug.LogWarning("GameState: save failed: " + err); Say("core_save_failed", 6f); }
            if (inMenu || Busy || Time.timeScale <= 0) return;
            float dt = Time.deltaTime; run.RunTime += dt; var p = G.Player; if (p == null) return;
            if (Time.time >= envAt) { envAt = Time.time + 0.25f; envLight = G.World != null ? G.World.LightAt(p.EyePos) : 1f; }
            bool hunted = G.Enemies != null && G.Enemies.AnyoneHunting; panic = Mathf.Max(0, panic - GameRules.PanicDecay(envLight, G.Enemies?.Threat ?? 0f, hunted) * dt);
            var peeky = G.Enemies?.Peeky; bool on = peeky != null && peeky.Visible && peeky.State != PeekyState.Dormant && peeky.Transform != null;
            bool look = on && p.InGaze(peeky.Transform.position + Vector3.up * 2.2f, Gaze.PeekyHalfAngle); int ch = Beats.Chapter(G.Story?.CurrentBeat);
            if (stare.Tick(look, dt) && !p.Dead && ch >= 2 && peeky != null && !(G.Story?.InCutscene ?? false)) AddSanity(-1, SanityReason.Stare);
        }
        void FlushMeta() { if (!metaDirty) return; metaDirty = false; disk.WriteMeta(meta); }
    }
}
