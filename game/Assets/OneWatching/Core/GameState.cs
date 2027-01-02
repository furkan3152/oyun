using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Newtonsoft.Json.Linq;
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
        public static string DataRoot => root ??= Args.Str("profile") is string p ? Path.Combine(Application.persistentDataPath, "profile_" + p) : Args.Duo is string d ? Path.Combine(Application.persistentDataPath, "duo_" + (d == "join" ? "join" : "host")) : Args.Autoplay ? Path.Combine(Application.persistentDataPath, "bot") : Application.persistentDataPath;
        /// <summary>Pictures the night takes of itself. Beside the saves; "Wipe My Memory" deletes it.</summary>
        public static string NightFolder => Path.Combine(DataRoot, "night");
        /// <summary>PlayMode tests start the game with their own arguments. Call it before Bootstrap.Run.</summary>
        public static void UseArgs(params string[] args) { cmd = new CommandLine(args); root = null; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { cmd = null; root = null; restedOnce = false; }

        RunState run = new(); FlagBag meta = new(); SaveSystem disk; readonly StareMeter stare = new(); CancellationTokenSource seq; bool booted;
        float panic, envLight = 1f, envAt, idleShown; bool paused, inMenu = true, dying, leaving; float baseScale = 1f, forward = 1f; bool audioWasPaused;
        public GameMode Mode => run.Mode; public Difficulty Difficulty => run.Difficulty; public CommandLine Cmd => Args;
        public float Sanity => run.Sanity.Value; public float Panic => panic; public int Views => run.Views; public float RunTime => run.RunTime; public bool InMenu => inMenu;
        public string LastCheckpoint => run.Checkpoint?.Beat; public int DeathsHere => run.Deaths.At(LastCheckpoint); public float EnemyEase => run.Deaths.Ease(LastCheckpoint, Difficulty, Mode);
        public int FinishedRuns => meta.Get("playthroughs", 0); /** of this run, not of this player: who goes on after an ending is still in the same night */ public int NightsBefore => inMenu ? FinishedRuns : Mathf.Max(0, run.Flags.Get("playthrough", FinishedRuns + 1) - 1); public bool NewGamePlus => NightsBefore > 0; public bool Busy { get; private set; } public bool HoldBlack { get; set; }
        /// <summary>Speed of game time while playing; the bot raises it. Pausing goes back to this value.</summary>
        public float BaseTimeScale { get => baseScale; set { baseScale = Mathf.Clamp(value, 0.1f, 8f); ApplyTime(); } }
        public float FastForward { get => forward; set { value = Mathf.Clamp(value, 1f, 8f); if (forward == value) return; forward = value; ApplyTime(); } }
        public NightRun Run => run.Night; public DeathLog Deaths => run.Deaths; public SanityLedger Ledger => run.Sanity;

        /// <summary>The same game is open already and writes into the same folder. This one says so and goes; it writes nothing.</summary>
        public static bool Second { get; private set; } FileStream mine;
        /// <summary>One byte of a file that the system gives back by itself, also after a crash.</summary>
        bool Alone()
        {
            if (Application.isMobilePlatform || Args.Autoplay && !Args.Has("walk")) return true; FileStream f = null;
            try { Directory.CreateDirectory(DataRoot); f = new FileStream(Path.Combine(DataRoot, "open.lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite); f.Lock(0, 1); mine = f; return true; }
            catch (IOException) { f?.Dispose(); return f == null; } // the file is there and the byte is taken. A folder nobody can write to says so with the first save
            catch (Exception x) when (x is UnauthorizedAccessException or NotSupportedException or PlatformNotSupportedException) { f?.Dispose(); return true; }
        }
        /// <summary>Whoever closes the game and starts it again at once meets the old one still putting away its things: wait a moment before anybody is told.</summary>
        async void WaitAlone()
        {
            try { for (float t = 0f; t < 5f; t += Time.unscaledDeltaTime) { await Awaitable.NextFrameAsync(destroyCancellationToken); if (!Alone()) continue; Second = disk.Shut = false; meta = disk.ReadMeta(); EndingLog.Upgrade(meta); Boot(); return; } } catch (OperationCanceledException) { return; }
            void Go() { Debug.Log("GameState: open already, this one goes"); Application.Quit(); } if (G.UI == null || G.Lines == null) Go(); else G.UI.Tell(G.Lines.Get("core_open_already").Text, Go);
        }

        void Awake()
        {
            G.Game = this; disk = new SaveSystem(DataRoot); disk.Shut = Second = !Alone(); if (Args.Has("wipe")) { disk.Delete(GameMode.Story); disk.Delete(GameMode.Coop); } else meta = disk.ReadMeta(); EndingLog.Upgrade(meta);
            Ev.PlayerDied += OnPlayerDied; Application.quitting += OnQuit;
            if (Args.Autoplay || Args.Has("speed")) baseScale = Mathf.Clamp(Args.Num("speed", 1f), 0.1f, 8f);
            ApplyTime();
        }
        void OnDestroy() { Ev.PlayerDied -= OnPlayerDied; Application.quitting -= OnQuit; seq?.Cancel(); disk.Flush(); mine?.Dispose(); mine = null; Time.timeScale = 1f; AudioListener.pause = false; if (ReferenceEquals(G.Game, this)) G.Game = null; }
        void OnQuit() { FlushMeta(); disk.Flush(); }

        /// <summary>Called by Bootstrap when every service exists: straight into a beat from the command line, or the menu.</summary>
        public void Boot()
        {
            if (booted) return; if (Second) { Debug.Log("GameState: open already, waits for the other one"); WaitAlone(); return; } booted = true; _ = EndingBook.Current; _ = MindBook.Current; // a broken file stops the first minute, not the fourth hour
            string at = Args.Str("checkpoint"); bool two = Args.Duo != null, go = !two && !(Args.Autoplay && Args.Has("walk")) && (Args.Autoplay || at != null || Args.Has("mode")); // two copies meet in the menu, and the host begins
            if (go)
            {
                var mode = Args.Str("mode", "story").ToLowerInvariant() switch { "coop" => GameMode.Coop, "speedrun" => GameMode.Speedrun, _ => GameMode.Story };
                NewRun(mode, Enum.TryParse(Args.Str("difficulty", "Creator"), true, out Difficulty d) ? d : Difficulty.Creator, at); return;
            }
            if (G.UI == null) { Debug.LogWarning("GameState: no UI service, starting the story directly."); NewRun(GameMode.Story, Difficulty.Creator); return; }
            if (Args.Autoplay && Args.Str("walk") is { } way && way.StartsWith("first", StringComparison.Ordinal)) G.Settings?.Set(Cfg.WarningSeen, 0); // -wipe leaves the settings
            if (G.Settings != null && !G.Settings.On(Cfg.WarningSeen) && !two) G.UI.ContentWarning(() => { G.Settings.Set(Cfg.WarningSeen, 1); ShowMenu(); });
            else ShowMenu();
        }
        void ShowMenu() { inMenu = true; Ev.MenuEntered?.Invoke(); G.UI?.ShowMenu(); _ = HasSave; if (disk.Recovered && !toldRecovered) { toldRecovered = true; if (G.Lines != null) G.UI?.Tell(G.Lines.Get(disk.Lost ? "core_save_lost" : "core_save_recovered").Text); } } bool toldRecovered;
        static void Say(string id, float seconds) { if (G.UI == null) return; if (G.Lines != null && G.Lines.Has(id)) G.UI.Toast(G.Lines.Get(id).Text, seconds); else Debug.LogWarning("GameState: missing line " + id); }

        // ---- sanity, panic, views
        public void AddSanity(float delta, string reason) { float d = run.Sanity.Apply(reason, delta, Beats.Chapter(G.Story?.CurrentBeat ?? run.Beat)); if (d != 0) Ev.SanityChanged?.Invoke(Sanity); }
        public void AddPanic(float delta) => panic = Mathf.Clamp(panic + delta, 0, 100);
        public void AddViews(int delta) { if (delta == 0) return; int old = run.Views; run.Views = (int)Mathf.Clamp((long)old + delta, 0, int.MaxValue); Ev.ViewsChanged?.Invoke(run.Views, run.Views - old); }

        // ---- flags and items
        public T Get<T>(string key, T fallback = default) => run.Flags.Get(key, fallback); public void Set<T>(string key, T value) => run.Flags.Set(key, value); public bool HasFlag(string key) => run.Flags.Has(key); public void Keep(string key) => run.Keep(key);
        public T Meta<T>(string key, T fallback = default) => meta.Get(key, fallback); public void SetMeta<T>(string key, T value) { meta.Set(key, value); metaDirty = true; } bool metaDirty;
        /// <summary>Endings, traces, habits, numbers and pictures go. The saved run and the settings stay.</summary>
        public void WipeMeta() { int n = meta.Get("wipes", 0); meta.Clear(); meta.Set("wipes", n + 1); metaDirty = true; try { if (Directory.Exists(NightFolder)) Directory.Delete(NightFolder, true); } catch (Exception x) when (x is IOException || x is UnauthorizedAccessException) { Debug.LogWarning("GameState: " + x.GetType().Name); } }
        public int ItemCount(string id) => run.Items.TryGetValue(id, out var n) ? n : 0;
        public void AddItem(string id, int n = 1) { if (n == 0) return; int c = Mathf.Max(0, ItemCount(id) + n); if (c == 0) run.Items.Remove(id); else run.Items[id] = c; Ev.ItemChanged?.Invoke(id, c); }
        public bool UseItem(string id, int n = 1) { if (n <= 0 || ItemCount(id) < n) return false; AddItem(id, -n); return true; }
        public bool EndingSeen(string id) => EndingLog.Has(meta, id); /** in the order they were first seen: what the menu shows adds up */ public IReadOnlyList<string> EndingsSeen => EndingLog.Seen(meta);

        // ---- saves
        readonly Dictionary<GameMode, SaveData> saves = new();
        /// <summary>As if the program had been started again: what is on the disk counts.</summary>
        internal void ForgetSaves() { disk.Flush(); saves.Clear(); }
        SaveData Saved(GameMode m) { if (!saves.TryGetValue(m, out var d)) saves[m] = d = disk.Read(m); return d; }
        public bool HasSave => HasSaveFor(GameMode.Story); public bool HasSaveFor(GameMode m) => Saved(m) != null;
        /// <summary>For the menu: beat, date, run time, difficulty of the saved run. Null when there is none.</summary>
        public SaveData SaveInfo(GameMode m) => Saved(m);
        public void SaveCheckpoint(string beatId)
        {
            if (string.IsNullOrEmpty(beatId)) return;
            // a scene that saves another place than its own sends him back there
            if (!run.Save(beatId, G.Story?.CurrentBeat is { } now && now != beatId)) return; checkpointAt = Time.unscaledTime; stare.Reset(); Commit(run.Checkpoint); Ev.Checkpoint?.Invoke(beatId);
        }
        /// <summary>How far he has come in a long scene. On Lost only the checkpoints count.</summary>
        public void Remember() { if (Difficulty == Difficulty.Lost || Mode == GameMode.Coop || inMenu || dying || leaving || Busy) return; if (run.Remember()) Commit(run.Checkpoint); }
        void Commit(SaveData d) { if (d == null || d.Mode == GameMode.Speedrun) return; saves[d.Mode] = d; disk.Write(d); }

        // ---- runs
        /// <summary>"-habits LOOK=.6,HIDE=-.5" for tests; "-habits" alone sets all of them to 0.</summary>
        void ForceHabits() { if (Args.Has("habits")) run.Night.Mind.Force(Args.Str("habits")); }
        public void NewRun(GameMode mode, Difficulty difficulty, string startBeat = null)
        {
            endedForTwo = false; EmptyHands(); var last = mode == GameMode.Story ? Saved(mode) : null; run = new RunState { Mode = mode, Difficulty = difficulty }; int seed = (int)Args.Num("seed", -1); if (seed < 0) seed = G.Modes?.SeedOf(mode) ?? (int)(DateTime.UtcNow.Ticks & 0x3fffffff); if (mode == GameMode.Coop) GiveNight(nextNight ?? new CoopState { RunId = NewNight() }); nextNight = null;
            run.Flags.Set("seed", seed); run.Flags.Set("playthrough", mode == GameMode.Speedrun ? 1 : FinishedRuns + 1); /* against the clock it is the first night for everybody */ run.Night.Read(run.Flags); UnityEngine.Random.InitState(seed); SetMeta("zero_watching", false); takenUpAt = -999f;
            if (mode == GameMode.Story) { Mind old = null; if (last != null) { var o = new RunState(); o.Load(last); old = o.Night.Mind; } MindMemory.Begin(meta, run.Night.Mind, old); }
            SetUpMind(); if (Args.Has("night")) run.Night.Night.Give(Args.Str("night"), (k, v) => { run.Flags.Set(k, v); run.Keep(k); }); string beat = startBeat ?? (mode == GameMode.Coop && G.Story?.BeatIds is { } ids && Has(ids, Beats.CoopStart) ? Beats.CoopStart : mode == GameMode.Speedrun ? Beats.SpeedStart : Beats.StoryStart); run.Save(beat); Commit(run.Checkpoint);
            Begin(ct => EnterRun(beat, true, ct));
        }

        // ---- the night for two: one state, on two machines, each with a file of its own
        /** the place both go back to after an ending: written before they part, a flag of the run */ public const string BackKey = "third_back"; bool endedForTwo;
        /// <summary>The night has come to an end for two. What is saved is not the end of it but the last place before they parted, on both machines: they can go back the same evening.</summary>
        void KeepBack() { CoopState s = null; try { s = CoopState.FromBytes(Convert.FromBase64String(run.Flags.Get(BackKey, ""))); } catch (FormatException) { } s ??= Night; if (s == null || string.IsNullOrEmpty(s.Beat)) return; LastHour.Undo(s); GiveNight(s); run.Save(s.Beat, true); endedForTwo = true; }
        CoopState nextNight; static uint NewNight() { uint id; do id = BitConverter.ToUInt32(Guid.NewGuid().ToByteArray(), 0); while (id == 0); return id; }
        void GiveNight(CoopState s) { run.Flags.Set(SaveData.NightKey, s.RunId.ToString("x8")); run.Flags.Set(SaveData.StateKey, Convert.ToBase64String(s.ToBytes())); }
        static CoopState NightOf(JObject flags) { if (flags == null || !flags.TryGetValue(SaveData.StateKey, out var t) || t.Type != JTokenType.String) return null; try { return CoopState.FromBytes(Convert.FromBase64String((string)t)); } catch (FormatException) { return null; } }
        public CoopState Night { get { if (Mode != GameMode.Coop) return null; try { return CoopState.FromBytes(Convert.FromBase64String(run.Flags.Get(SaveData.StateKey, ""))); } catch (FormatException) { return null; } } }
        public CoopState SavedNight(uint runId = 0) { if (runId == 0) return NightOf(Saved(GameMode.Coop)?.Flags); string id = runId.ToString("x8"); var d = Saved(GameMode.Coop); return NightOf((d?.NightId == id ? d : disk.ReadNight(id))?.Flags); }
        /// <summary>Every step of the work is a place to go on from. Lost keeps only its checkpoints.</summary>
        public void SaveNight(CoopState s) { if (Mode != GameMode.Coop || inMenu || endedForTwo || s == null || string.IsNullOrEmpty(s.Beat)) return; GiveNight(s); if (Difficulty == Difficulty.Lost) return; run.Save(s.Beat, true); checkpointAt = Time.unscaledTime; Commit(run.Checkpoint); }
        /// <summary>This night at exactly this step. What else this machine has saved of it stays; a machine that has never seen it takes what lies before as done.</summary>
        public void StartNight(Difficulty difficulty, CoopState s)
        {
            string id = s.RunId.ToString("x8"); var d = Saved(GameMode.Coop); if (d?.NightId != id) d = disk.ReadNight(id); if (d == null) { nextNight = s; NewRun(GameMode.Coop, difficulty, string.IsNullOrEmpty(s.Beat) ? null : s.Beat); return; }
            d = SaveJson.Parse<SaveData>(SaveJson.Text(d)); d.Difficulty = difficulty; if (!string.IsNullOrEmpty(s.Beat)) d.Beat = s.Beat; d.Flags[SaveData.StateKey] = Convert.ToBase64String(s.ToBytes()); GoOn(d);
        }
        static bool Has(IReadOnlyList<string> ids, string beat) { foreach (var i in ids) if (Beats.Short(i) == Beats.Short(beat)) return true; return false; }
        /// <summary>What he still carries belongs to the run that ends here, not to the next one (a host who starts again in the middle of a night).</summary>
        void EmptyHands() { if (!inMenu && G.Player != null && G.Player.Carried) G.Player.Drop(); }
        /// <summary>What the habits need to know beyond the save: earlier nights, and whether this night is the same for everybody (speedrun, two players).</summary>
        void SetUpMind()
        {
            var m = run.Night.Mind; m.AlwaysNeutral = run.Mode != GameMode.Story; m.Seen = run.Mode == GameMode.Story ? MindMemory.Seen(meta) : null; ForceHabits();
        }
        public void Continue() => Continue(GameMode.Story);
        /// <summary>A run that was left during the credits or the officers goes on there: an ending that has been reached is not played a second time. One that is over goes on at the start of its last chapter; the menu asks for another one with ChapterStarts and ContinueFrom.</summary>
        public void Continue(GameMode mode)
        {
            var d = Saved(mode); if (mode == GameMode.Coop && G.Coop?.FriendsNight is { } theirs) { StartNight(d?.Difficulty ?? Difficulty.Creator, theirs); return; } // the friend got further
            if (d == null) { Debug.LogWarning("GameState: nothing to continue"); return; }
            if (d.Ended != null && d.After == 0 && d.ChapterStarts() is { Count: > 0 } l) d = d.From(l[^1]); GoOn(d);
        }
        public IReadOnlyList<string> ChapterStarts => Saved(GameMode.Story) is { Ended: not null, After: 0 } d ? d.ChapterStarts() : Array.Empty<string>();
        public void ContinueFrom(string beatId) { var d = Saved(GameMode.Story)?.From(beatId); if (d == null) { Debug.LogWarning("GameState: this run has not been in " + beatId); return; } GoOn(d); }
        void GoOn(SaveData d)
        {
            endedForTwo = false; EmptyHands(); if (d.Ended == null || d.Mode != GameMode.Story) d.After = 0; if (d.After == 0) d.Ended = null; run = new RunState(); run.Load(d); SetUpMind(); if (!restedOnce) { restedOnce = true; run.Night.Mind.Rest(); takenUpAt = Time.unscaledTime; } Commit(d); SetMeta("zero_watching", false); Begin(ct => EnterRun(d.Beat, true, ct));
        }
        static bool restedOnce; float checkpointAt = -999f, takenUpAt = -999f;
        public void RestartFromCheckpoint() { if (run.Checkpoint == null || inMenu) return; Begin(ct => Respawn(null, ct)); }
        public void QuitToMenu() => Begin(ToMenu);
        public int After => Mode == GameMode.Story && run.Checkpoint is { Ended: not null } d ? d.After : 0;
        public void AfterCame(int part) { if (Mode != GameMode.Story || Saved(Mode) is not { Ended: not null } d || d.After == part) return; d.After = part; Commit(d); }
        /// <summary>The night is over. An id that is no ending of endings.json (going home for dinner) counts nothing.</summary>
        public void FinishEnding(string endingId)
        {
            if (EndingLog.Add(meta, endingId, RunTime, Mode, NightNote()))
            {
                metaDirty = true; if (Mode == GameMode.Story) MindMemory.Ended(meta, run.Night.Mind);
                // what the player did, for "Did we already do the burger?"
                if (Mode == GameMode.Story) foreach (var k in new List<string>(run.Flags.Keys)) if (k.StartsWith("did_", StringComparison.Ordinal)) SetMeta("last_" + k, run.Flags.Get<object>(k)?.ToString());
            }
            if (Mode == GameMode.Coop && EndingBook.Current.IsOfTwo(endingId)) { EndingLog.AddForTwo(meta, EndingBook.Current.Of(endingId).Id); metaDirty = true; KeepBack(); }
            Commit(run.AfterEnding(endingId)); FlushMeta(); Ev.EndingReached?.Invoke(endingId);
        }
        /// <summary>The night in one line, for the log and the menu file. The player never sees it.</summary>
        public string NightNote()
        {
            var b = new System.Text.StringBuilder(); foreach (var (name, v) in EndingBook.Current.Variables) { if (b.Length > 0) b.Append(' '); b.Append(name).Append('=').Append(EndingBook.Current.Value(name, run.Night.Night.Value)); }
            return b.Append($" deaths={run.Deaths.Total} difficulty={Difficulty} mode={Mode} run={Get("playthrough", 1)} seconds={(int)RunTime}").ToString();
        }
        void LogNight(string beat)
        {
            if (Args.Autoplay) Debug.Log($"NIGHT {beat} {NightNote()} | {run.Night.Mind}"); if (!Debug.isDebugBuild || !Args.Has("mindlog")) return;
            try { File.AppendAllText(Path.Combine(DataRoot, "mind.log"), $"{RunTime:0} {beat} {run.Night.Mind} | {string.Join(" ", run.Night.Mind.ShownVersions())}\n"); } catch (IOException x) { Debug.LogWarning("GameState: " + x.Message); }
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
        /// <param name="wake">he comes to somewhere else than at the checkpoint, and that place is the checkpoint from now on</param>
        async Awaitable Respawn(string wake, CancellationToken ct)
        {
            Halt(); await FadeBlack(ct); StopEverything(); await Awaitable.NextFrameAsync(ct); // what waited on the old scene ends now, before the new one begins
            var d = run.Rewind(); if (wake != null) { run.Save(wake, true); d = run.Checkpoint; } Commit(d); checkpointAt = Time.unscaledTime; panic = 0; stare.Reset(); GameInput.ResetIdle(); RaiseAll(); if (G.Player != null && G.Player.Dead) G.Player.Revive(); else Ev.PlayerRevived?.Invoke(); // Revive raises the event itself
            await StartBeat(d.Beat, 0.45f, ct);
        }
        async Awaitable StartBeat(string beat, float fadeIn, CancellationToken ct)
        {
            HoldBlack = false; if (G.Story == null) { Debug.LogWarning("GameState: no story service, cannot start " + beat); await Fade(0, fadeIn, ct); return; }
            G.Story.Start(beat); if (Tiers.Now.Lean) G.Enemies?.Rehearse();
            for (int i = 0; i < 3; i++) await Awaitable.NextFrameAsync(ct); // the first lit frame compiles shaders behind the black. Not the end of a frame: where nothing is shown on a screen that never comes, and the game stays black and Busy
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
            Try(() => { G.World?.Hazards?.Vacuums(false); G.World?.Hazards?.Toys(false); }); Try(FilmSpots.Clear); Try(HidePlaces.Clear); Try(GameInput.ClearToggles);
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
            if (chapter == 5 && (peeky || mannequin)) { AddSanity(-3, SanityReason.Catch); int c = Get("catches", 0) + 1; Set("catches", c); last = c == Gaze.FinalCatches(Difficulty); run.Night.Mind.AddStrain(Mind.By.Catch); }
            else if (peeky) AddSanity(-2, SanityReason.KilledByPeeky); else if (mannequin) AddSanity(-1, SanityReason.KilledByMannequin); if (chapter != 5) run.Night.Mind.AddStrain(Mind.By.Death);

            var frame = p?.DeathFrame;
            float len = DeathLog.KillSeconds(peeky ? run.Deaths.ByPeeky : mannequin ? run.Deaths.ByMannequin : 3);
            // each of the eight is told once in a run; after that it is a second and a half
            string scene = peeky || mannequin ? DeathPlan.Of(G.Layout, room, beat) : null, told = "told_death_" + scene; bool played = scene != null && G.Story != null && await G.Story.Death(scene, cause, Get(told, 0) > 0, ct); if (played) { Set(told, Get(told, 0) + 1); Keep(told); }
            if (!played && len >= 0 && G.Enemies != null)
            {
                bool done = false; G.Enemies.KillCam(peeky ? "peeky" : "mannequin", () => done = true);
                float limit = len > 0 ? len : 9f; for (float t = 0; t < limit && !done; t += Time.unscaledDeltaTime * Mathf.Max(1f, Time.timeScale)) await Awaitable.NextFrameAsync(ct);
            }
            await FadeBlack(ct);
            // the last catch the difficulty allows reloads nothing: he wakes on the plinth, and nobody laughs about it
            if (last && G.Story != null && EndingBook.Current.Of(Endings.NumberEight)?.Window is { } plinth && Has(G.Story.BeatIds, plinth)) { Set("woke_on_plinth", true); Keep("woke_on_plinth"); await Respawn(plinth, ct); return; }
            if ((peeky || mannequin) && DeathPlan.Plain(beat)) { await Awaitable.WaitForSecondsAsync(1.1f, ct); G.Audio?.Sfx("breath_in_close", null, .7f); await Awaitable.WaitForSecondsAsync(1.9f, ct); }
            else if (G.UI != null) await G.UI.ShowDeath(new DeathInfo { Cause = cause, Room = room, Frame = frame, LookedSeconds = peeky ? looked : 0f, DeathsHere = here }, ct);
            bool dontLook = run.Deaths.SendDontLook(room), transcript = run.Deaths.SendTranscript(cause); if (transcript) run.Deaths.TranscriptSent = true;
            await Respawn(null, ct); dying = Busy = false; await Hints(dontLook, transcript, ct); // the game runs again while the messages wait for their moment
        }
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
        void ApplyTime() { float ts = Frozen ? 0f : Mathf.Min(8f, baseScale * forward); if (Time.timeScale != ts || Time.maximumDeltaTime > .1001f) { Time.timeScale = ts; Time.maximumDeltaTime = FrameStep.Most(ts); } if (audioWasPaused != Frozen) { audioWasPaused = Frozen; AudioListener.pause = Frozen; } }
        void OnApplicationFocus(bool focus) { if (!Application.isEditor) InFront(focus); }
        /// <summary>A call, the home button, the screen goes dark: a phone may end the program without another word. What is won is written down first.</summary>
        void OnApplicationPause(bool gone) { if (Application.isEditor) return; InFront(!gone); if (!gone) return; FlushMeta(); disk.Flush(); G.Settings?.Save(); }
        /// <summary>Another window is in front: the game rests. When it cannot rest yet (black picture, a death, loading), it does so as soon as he could play; the program runs on in the background.</summary>
        public void InFront(bool front) { away = !front; Rest(); } bool away;
        void Rest() { if (!away || Args.Autoplay || inMenu || Busy || paused || (G.Net != null && G.Net.Active)) return; Paused = true; G.UI?.ShowPause(true); }

        void OnEnable() { Ev.LineStarted += OnLine; Ev.BeatStarted += LogNight; }
        void OnDisable() { Ev.LineStarted -= OnLine; Ev.BeatStarted -= LogNight; }
        void OnLine(string id, float seconds) { if (G.Lines != null && G.Lines.Has(id) && G.Lines.Get(id).Who == "mom") momVoiceAt = Time.time + seconds; }

        void Update()
        {
            GameInput.Tick(); Rest();
            FlushMeta();
            var err = disk.TakeError(); if (err != null) { Debug.LogWarning("GameState: save failed: " + err); Say("core_save_failed", 6f); }
            bool still = inMenu || Busy || Time.timeScale <= 0; var mind = run.Night.Mind; mind.Reading = Args.Autoplay || MindGate.Open(Time.unscaledTime - checkpointAt, Time.unscaledTime - takenUpAt, still || !Application.isFocused); mind.Away = !Args.Autoplay && GameInput.IdleSeconds >= MindGate.NoInput;
            if (still) return;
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
