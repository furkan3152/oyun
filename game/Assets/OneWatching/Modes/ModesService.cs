using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using UnityEngine;
namespace OneWatching.Modes
{
    /// <summary>Speedrun and Streamer Mode. Both are off until the player asks for them.</summary>
    [ServiceProvider(50)]
    public sealed class ModesService : MonoBehaviour, IModes
    {
        /// <summary>Meta key: the streamer's own channel. The only thing about chat that is ever saved.</summary>
        public const string ChannelKey = "stream_channel"; public const string BlocklistFile = "streamer_blocklist.txt"; const string Mom = "user_4471829", FeedMessage = "chatfeed";

        void Awake()
        {
            G.Modes = this; client = new TwitchClient(Environment.TickCount); client.Session.OnChat = Chat; client.Session.OnCleared = Cleared; client.Session.OnDeleted = Deleted; filter.Reserve(new[] { Mom, "Peeky", "Danny", "MallTok", "1WATCHING" });
            Ev.RunStarted += OnRun; Ev.MenuEntered += OnMenu; Ev.BeatStarted += OnBeat; Ev.EndingDecided += OnEnding; Ev.PlayerDied += OnDied; Ev.PlayerRevived += OnRevived; Ev.LineStarted += OnLine; Ev.ObjectiveChanged += OnObjective; Ev.MinigameStep += OnStep; Ev.Interacted += OnTouched;
        }
        void Start() { net = G.Net; if (net != null) net.Message += OnNet; if (G.Lines != null) filter.Reserve(G.Lines.All.Where(l => !string.IsNullOrEmpty(l.User)).Select(l => l.User).Distinct()); LoadOwnWords(); }
        void OnDestroy()
        {
            Ev.RunStarted -= OnRun; Ev.MenuEntered -= OnMenu; Ev.BeatStarted -= OnBeat; Ev.EndingDecided -= OnEnding; Ev.PlayerDied -= OnDied; Ev.PlayerRevived -= OnRevived; Ev.LineStarted -= OnLine; Ev.ObjectiveChanged -= OnObjective; Ev.MinigameStep -= OnStep; Ev.Interacted -= OnTouched;
            if (net != null) net.Message -= OnNet; client.Dispose(); if (ReferenceEquals(G.Modes, this)) G.Modes = null;
        }
        INet net; static double Now => Time.realtimeSinceStartupAsDouble; static float Set(string key, float fallback) => G.Settings?.Get(key, fallback) ?? fallback; static bool On(string key, bool fallback) => G.Settings?.On(key, fallback) ?? fallback;
        static string T(string id, params (string k, string v)[] args) { if (G.Lines == null || !G.Lines.Has(id)) return null; var t = G.Lines.Get(id).Text; foreach (var (k, v) in args) t = t.Replace("{" + k + "}", v); return t; }
        static void Toast(string text, float s = 3f) { if (text != null) G.UI?.Toast(text, s); }

        void Update() { double now = Now; client.Pump(now); TickSpeedrun(); TickWatch(); TickChat(now); TickVote(now); }

        // ---- speedrun
        readonly SpeedrunClock clock = new(); bool dead, normal, posted; int deaths; double wall; SpeedPlan plan; SpeedCard card;
        public bool SpeedrunActive => clock.Running || clock.Finished; public float SpeedrunTime => clock.Time; public IReadOnlyList<SplitInfo> Splits => clock.Splits; public int Seed => G.Game?.Get("seed", 0) ?? 0;
        public SpeedPlan Plan { get => plan; set => plan = value; } public int? SeedOf(GameMode mode) => mode == GameMode.Speedrun ? SpeedRules.Seed(plan, DateTime.UtcNow.Ticks) : null;
        public bool ShouldSkipBeat(string beat) => (clock.Running || clock.Finished) && SpeedrunClock.Cuts(beat); public bool Watching { get; private set; } public SpeedCard Card => card; public float SpeedBest(string goal, Difficulty d, bool any) => G.Game?.Meta(SpeedRules.Key(goal, d, any, "time"), 0f) ?? 0f; /** nobody helps, nobody hinders: a run that counts has no audience */ bool Alone => clock.Running && clock.Counts;
        void OnRun()
        {
            dead = normal = posted = Watching = false; deaths = 0; card = null; watch.Reset(); hunger.Clear(); clock.Stop(); var g = G.Game; if (g == null || g.Mode != GameMode.Speedrun) { clock.Start("", false, null, null); clock.Stop(); return; }
            string goal = SpeedRules.Goal(plan), why = SpeedRules.Practice(plan, g.LastCheckpoint == (plan.Chapter > 0 ? Beats.ChapterStart(plan.Chapter) : Beats.SpeedStart), g.Cmd != null && (g.Cmd.Autoplay || g.Cmd.Has("seed")), Debug.isDebugBuild);
            clock.Start(goal, why == null, g.Meta(SpeedRules.Key(goal, g.Difficulty, plan.Any, "best"), ""), g.Meta(SpeedRules.Key(goal, g.Difficulty, plan.Any, "gold"), ""), true); wall = Now; if (why != null) Toast(T("sr_practice"), 5f); if (Alone) CancelVote();
        }
        void OnMenu() { clock.Stop(); Watching = false; CancelVote(); hunger.Clear(); } void OnTouched(string id) { if (id == "album_normal_open") normal = true; else if (id == "album_posted") posted = true; }
        void OnBeat(string beat) { watch.Alive(); if (clock.Running && beat != null && beat.StartsWith("c", StringComparison.Ordinal) && !SpeedrunClock.Cuts(beat)) Split(beat); if (vote.Open && !VoteTally.Allowed(beat)) CancelVote(); }
        public void Split(string beat)
        {
            if (!clock.Split(beat, out var s)) return; int ch = Beats.Chapter(beat); if (ch > 0 && clock.Enter(ch, out var done)) RankToast(done);
            Ev.SplitDone?.Invoke(s);
        }
        static string ChapterName(int ch) => T("sr_chapter_" + ch) ?? "";
        static void RankToast(SpeedrunClock.Chapter c) { if (!On(Cfg.SpeedrunTimer, true)) return; var t = T("sr_rank", ("chapter", ChapterName(c.Number)), ("rank", c.Rank.ToString()), ("time", SpeedrunClock.Format(c.Seconds))); Toast(t != null && c.HasDelta ? t + "  " + SpeedrunClock.FormatDelta(c.Delta) : t); }

        /// <summary>The bot, and whoever has closed the pages, goes straight on to the ending.</summary>
        void OnEnding(string id) { if (clock.Running && Endings.Index(id) != 0) Close(id); }
        public bool EndsBefore(string beat) => clock.Running && plan.Chapter > 0 && Beats.Chapter(beat) > plan.Chapter;
        public async Awaitable Decided(string ending, CancellationToken ct)
        {
            await Awaitable.NextFrameAsync(ct); var g = G.Game; if (g == null || !clock.Running) return; Close(ending); if (G.UI == null || (g.Cmd?.Autoplay ?? false) && !g.Cmd.Has("walk")) { Watching = ending != null; return; }
            string answer; g.Paused = true; try { answer = await G.UI.Page("speedcard", null, ct); } finally { g.Paused = false; } // the night stands still behind the card
            if (ending == null && answer != "again") answer = "menu"; // the chapter he practised is over: what comes after it has no clock and no card
            if (answer is "again" or "menu")
            {
                if (ending != null) g.FinishEnding(ending); if (answer == "again") g.NewRun(GameMode.Speedrun, g.Difficulty, plan.Chapter > 0 ? Beats.ChapterStart(plan.Chapter) : null); else g.QuitToMenu(); while (true) await Awaitable.NextFrameAsync(ct); // the scene ends with the run it belongs to
            }
            Watching = ending != null;
        }
        static int NightClips() { int n = 0; for (int i = 1; i <= 10; i++) if (G.Game.Get("film_N" + i.ToString("00"), false)) n++; return n; }
        /// <summary>Stops the clock, writes the tables this night stands in, fills the card.</summary>
        void Close(string ending)
        {
            var g = G.Game; if (clock.Enter(99, out var done)) RankToast(done); clock.Finish(out var last); Ev.SplitDone?.Invoke(last); string goal = clock.Category; bool chapter = plan.Chapter > 0;
            card = new SpeedCard { Goal = goal, Ending = ending, Build = Application.version, Difficulty = g.Difficulty, Any = plan.Any, Typed = plan.Seed > 0, Counts = clock.Counts, Seed = Seed, Deaths = deaths, Chapter = plan.Chapter, Time = last.Time, Real = clock.Real, HasDelta = last.HasDelta, Delta = last.Delta };
            foreach (var c in clock.Chapters) card.Rows.Add(new SpeedCard.Row { Chapter = c.Number, Seconds = c.Seconds, Delta = c.Delta, HasDelta = c.HasDelta, Gold = c.Gold, Rank = c.Rank });
            card.Tables = chapter ? new List<string> { goal } : SpeedRules.Tables(ending, SpeedRules.All7(g.Get("tapes", 0), NightClips(), normal, posted)); if (!clock.Counts) return;
            foreach (var t in card.Tables)
            {
                string Key(string what) => SpeedRules.Key(t, g.Difficulty, plan.Any, what); g.SetMeta(Key("gold"), clock.GoldTimes(g.Meta(Key("gold"), ""))); float old = SpeedrunClock.EndOf(g.Meta(Key("best"), "")); if (old > 0 && old <= last.Time) continue;
                if (t == goal || !card.Tables.Contains(goal)) card.Best = true; g.SetMeta(Key("best"), clock.BestTimes()); g.SetMeta(Key("time"), last.Time); g.SetMeta(Key("seed"), Seed); g.SetMeta(Key("build"), Application.version);
            }
        }
        void TickSpeedrun()
        {
            double now = Now; float real = (float)(now - wall); wall = now; if (!clock.Running || G.Game == null) return; var g = G.Game; float ahead = Mathf.Max(1f, g.FastForward); // what is run forward counts as long as it lasted
            clock.Tick(Time.deltaTime / ahead, g.InMenu || g.Paused || g.Busy || dead, real, G.Player == null || !G.Player.Locked);
            if (clock.Counts && Time.timeScale > 0 && !Mathf.Approximately(Time.timeScale, g.FastForward)) { clock.Practice(); Toast(T("sr_practice"), 5f); }
        }

        // ---- never stuck
        readonly SoftlockWatch watch = new(); float floor = float.NegativeInfinity; bool floorKnown;
        void OnDied(string cause) { dead = true; deaths++; credit = null; if (StreamerActive && G.Coop is not { Active: true } && cause != null && cause.IndexOf("peeky", StringComparison.OrdinalIgnoreCase) >= 0) { int n = hunger.Recent(Now); if (n > 0) credit = T("death_streamer", ("count", n.ToString())); } }
        void OnRevived() { dead = false; watch.Reset(); } void OnLine(string id, float s) => watch.Alive(); void OnObjective(string id, string text, Vector3? at) => watch.Alive(); void OnStep(MinigameKind k, int a, int b) => watch.Alive();
        void TickWatch()
        {
            var p = G.Player; if (G.Game == null || G.Game.InMenu || G.Game.Paused || dead || G.Layout == null || p == null || !p.Transform || G.Story?.CurrentBeat == null) return;
            if (!floorKnown) { floorKnown = true; floor = float.MaxValue; foreach (var r in G.Layout.Rooms.Values) floor = Mathf.Min(floor, r.Y); floor = floor == float.MaxValue ? float.NegativeInfinity : floor - 6f; }
            var feet = p.Transform.position; bool busy = G.Story.InCutscene || p.CameraTaken || (G.UI != null && G.UI.PhoneOpen) || (G.Minigames != null && G.Minigames.Active) || (G.Coop != null && G.Coop.Caught) || p.HidingIn != null;
            switch (watch.Tick(Time.deltaTime, feet, G.Layout.RoomAt(feet + Vector3.up * .3f) != null, floor, clock.Running && p.Locked && !busy))
            {
                case SoftlockWatch.Do.PutBack: Debug.LogWarning($"Fell out of the mall at {feet}, put back to {watch.Safe}"); p.Teleport(watch.Safe + Vector3.up * .05f, p.Transform.eulerAngles.y); break;
                case SoftlockWatch.Do.Restart: Debug.LogWarning($"Stuck in {G.Story.CurrentBeat} at {feet}, back to the checkpoint"); clock.Refund(watch.Lost); watch.Reset(); if (clock.Running) Toast(T("sr_unstuck"), 5f); G.Game.RestartFromCheckpoint(); break;
            }
        }

        // ---- streamer
        TwitchClient client; readonly NameFilter filter = new(); readonly Audience audience = new(); readonly ChatHunger hunger = new(); readonly ChatPace<Shown> pace = new(Environment.TickCount); float meal; string credit;
        struct Shown { public string Id, Login, Name, Text; public Color? Color; }
        public bool StreamerActive => client.Session.State != TwitchState.Off; public bool LiveChat => client.Session.State == TwitchState.Live; public string DeathCredit => credit; public float ChatDwell { get; private set; } = 1f; /** the name of a channel is shown only on its own page, and there only when asked for */ static string Channel(string c) => On(Cfg.StreamSafe, true) ? "\u2022\u2022\u2022\u2022\u2022\u2022" : c;
        /// <summary>One sentence for the settings page.</summary>
        public string StreamStatus
        {
            get
            {
                var s = client.Session; string ch = Channel(s.Channel ?? "");
                return s.State switch { TwitchState.Off => T("tw_status_off"), TwitchState.Connecting => T("tw_status_connecting", ("channel", ch)), TwitchState.Live => T("tw_status_live", ("channel", ch)), TwitchState.NoChannel => T("tw_status_nochannel", ("channel", ch)), TwitchState.BadName => T("tw_status_badname"), TwitchState.Suspended => T("tw_status_suspended", ("channel", ch)), _ => T("tw_status_retry", ("seconds", Math.Max(1, (int)Math.Ceiling(s.RetryAt - Now)).ToString())) };
            }
        }
        public void ConnectTwitch(string channel) { ForgetChat(); LoadOwnWords(); client.Connect(channel, Now); if (client.Session.Channel != null) G.Game?.SetMeta(ChannelKey, client.Session.Channel); }
        public void Disconnect() { client.Disconnect(); ForgetChat(); CancelVote(); }
        /// <summary>The one thing about a stream that is kept is not kept any more.</summary>
        public void ForgetChannel() { Disconnect(); G.Game?.SetMeta(ChannelKey, ""); } void ForgetChat() { audience.Clear(); hunger.Clear(); pace.Clear(); meal = 0; credit = null; ChatDwell = 1f; G.UI?.StreamChat(null, null); }
        /// <summary>Optional file next to the saves with words this streamer never wants to see.</summary>
        void LoadOwnWords() { try { var f = Path.Combine(Application.persistentDataPath, BlocklistFile); filter.SetOwnWords(File.Exists(f) ? File.ReadAllLines(f) : null); } catch (Exception x) when (x is IOException or UnauthorizedAccessException) { Debug.LogWarning("Streamer word list could not be read: " + x.GetType().Name); } }

        void Chat(RawChat m)
        {
            double now = Now; ulong who = Audience.Key(m.Login); audience.Seen(who, now); if (vote.Open && vote.Vote(who, m.Text, now)) return; // a vote is a number, not a line to read. Where nobody reads along and nobody can feed him, the words are not looked at at all
            if (outside) return; hunger.Message(who, m.Text, now, Set(Cfg.StreamDelay, 0)); if (!On(Cfg.StreamShow, false)) return; bool names = On(Cfg.StreamNames, false), strict = names || On(Cfg.StreamFilter, true); var text = filter.Text(m.Text, strict); if (text == null) return;
            var name = names ? filter.Name(m.Name, m.Login, strict) : null; Color? c = m.Color != null && m.Color.Length == 7 && ColorUtility.TryParseHtmlString(m.Color, out var col) ? col : null; pace.Offer(new Shown { Id = m.Id, Login = m.Login, Name = name ?? T("tw_name_hidden") ?? "", Text = text, Color = c });
        }
        void Cleared(string login) { if (login == null) pace.Clear(); else pace.Remove(x => x.Login == login); } void Deleted(string id) { if (id != null) pace.Remove(x => x.Id == id); }

        bool outside = true;
        void TickChat(double now)
        {
            if (!StreamerActive) return; string beat = G.Story?.CurrentBeat; var pk = G.Enemies?.Peeky; bool play = G.Game != null && !G.Game.InMenu && !G.Game.Paused && !dead, was = outside; outside = !play || Alone || ChatHunger.Quiet(beat); if (outside && !was) { pace.Clear(); G.UI?.StreamChat(null, null); }
            bool there = !outside && pk != null && pk.Transform && pk.Visible && pk.State is not (PeekyState.Dormant or PeekyState.Sleep); hunger.Visible(there && G.Player != null && G.Player.Sees(pk.Transform.position + Vector3.up * 2f, .02f), now);
            // his own lane: what real people write never stands beside what the night writes
            if (!outside && On(Cfg.StreamShow, false) && pace.Take(now, audience.Viewers(now, Set(Cfg.StreamViewers, 0)), out var m)) G.UI?.StreamChat(m.Name, m.Text, m.Color);
            float rate = there && !G.Story.InCutscene ? hunger.Rate(now, audience.Chatters(now), Set(Cfg.StreamFeed, .5f)) : 0f; ChatDwell = ChatHunger.Dwell(rate); if (rate <= 0) { meal = 0; return; }
            // every raise counts as somebody looking for half a second, so chat feeds him in bites
            meal = Mathf.Min(meal + rate * Time.deltaTime, ChatHunger.Bite * 2); if (meal < ChatHunger.Bite || !ChatHunger.MayBite(pk.Attention)) return; meal -= ChatHunger.Bite;
            if (G.Authority) pk.Attention = Mathf.Min(1f, pk.Attention + .01f); else net?.Send(FeedMessage, "{}");
        }
        double lastBite;
        /// <summary>The guest's viewers feed the host's Peeky, at most one bite a second, and under the same ceiling.</summary>
        void OnNet(string type, string json) { if (type != FeedMessage || !G.Authority || Now - lastBite < 1) return; lastBite = Now; var pk = G.Enemies?.Peeky; if (pk != null && pk.Transform && pk.Visible && ChatHunger.MayBite(pk.Attention) && Set(Cfg.StreamFeed, .5f) > 0) pk.Attention += .01f; }

        // ---- votes
        readonly VoteTally vote = new(); Action<int> voteDone; int shownTotal = -1, shownSecond = -1;
        public VoteInfo Vote => vote.Open ? new VoteInfo { Open = true, Prompt = vote.Prompt, Options = vote.Options, Counts = vote.Counts, SecondsLeft = vote.SecondsLeft(Now) } : default;
        /// <summary>The result is the index, or -1 when there was no vote: no chat, votes switched off, a scene where chat has no say, or nobody answered. The caller always gets an answer.</summary>
        public void StartVote(string prompt, string[] options, float seconds, Action<int> result)
        {
            if (!LiveChat || Alone || options == null || options.Length < 2 || options.Length > 9 || !On(Cfg.StreamVotes, false) || vote.Open || !VoteTally.Allowed(G.Story?.CurrentBeat)) { result?.Invoke(-1); return; }
            vote.Start(prompt, options, seconds, Now, Set(Cfg.StreamDelay, 0)); voteDone = result; shownTotal = shownSecond = -1;
        }
        void TickVote(double now)
        {
            if (!vote.Open) return; int total = 0; foreach (int c in vote.Counts) total += c; int sec = Mathf.CeilToInt(vote.SecondsLeft(now)); if (total != shownTotal || sec != shownSecond) { shownTotal = total; shownSecond = sec; Ev.VoteChanged?.Invoke(Vote); G.UI?.Vote(vote.Prompt, vote.Options, vote.Counts, vote.SecondsLeft(now)); }
            if (!vote.Tick(now, out int w)) return; Toast(w < 0 ? T("tw_vote_none") : T("tw_vote_done", ("option", vote.Options[w]))); EndVote(w);
        }
        void CancelVote() { if (!vote.Open) return; vote.Cancel(); EndVote(-1); }
        void EndVote(int w) { G.UI?.Vote(null, null, null, 0); Ev.VoteChanged?.Invoke(default); var d = voteDone; voteDone = null; d?.Invoke(w); }
    }
}
