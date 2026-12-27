using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
namespace OneWatching.Modes
{
    /// <summary>Speedrun and Streamer Mode. Both are off until the player asks for them.</summary>
    [ServiceProvider(50)]
    public sealed class ModesService : MonoBehaviour, IModes
    {
        /// <summary>Meta key: the streamer's own channel. The only thing about chat that is ever saved.</summary>
        public const string ChannelKey = "stream_channel"; public const string BlocklistFile = "streamer_blocklist.txt"; const string Mom = "user_4471829", FeedMessage = "chatfeed", Practice = "sr_practice";

        void Awake()
        {
            G.Modes = this; client = new TwitchClient(Environment.TickCount); client.Session.OnChat = Chat; client.Session.OnCleared = Cleared; client.Session.OnDeleted = Deleted; filter.Reserve(new[] { Mom, "Peeky", "Danny", "MallTok", "1WATCHING" });
            Ev.RunStarted += OnRun; Ev.MenuEntered += OnMenu; Ev.BeatStarted += OnBeat; Ev.EndingDecided += OnEnding; Ev.PlayerDied += OnDied; Ev.PlayerRevived += OnRevived; Ev.LineStarted += OnLine; Ev.ObjectiveChanged += OnObjective; Ev.MinigameStep += OnStep;
        }
        void Start() { net = G.Net; if (net != null) net.Message += OnNet; if (G.Lines != null) filter.Reserve(G.Lines.All.Where(l => !string.IsNullOrEmpty(l.User)).Select(l => l.User).Distinct()); LoadOwnWords(); }
        void OnDestroy()
        {
            Ev.RunStarted -= OnRun; Ev.MenuEntered -= OnMenu; Ev.BeatStarted -= OnBeat; Ev.EndingDecided -= OnEnding; Ev.PlayerDied -= OnDied; Ev.PlayerRevived -= OnRevived; Ev.LineStarted -= OnLine; Ev.ObjectiveChanged -= OnObjective; Ev.MinigameStep -= OnStep;
            if (net != null) net.Message -= OnNet; client.Dispose(); if (ReferenceEquals(G.Modes, this)) G.Modes = null;
        }
        INet net; static double Now => Time.realtimeSinceStartupAsDouble; static float Set(string key, float fallback) => G.Settings?.Get(key, fallback) ?? fallback; static bool On(string key, bool fallback) => G.Settings?.On(key, fallback) ?? fallback;
        static string T(string id, params (string k, string v)[] args) { if (G.Lines == null || !G.Lines.Has(id)) return null; var t = G.Lines.Get(id).Text; foreach (var (k, v) in args) t = t.Replace("{" + k + "}", v); return t; }
        static void Toast(string text, float s = 3f) { if (text != null) G.UI?.Toast(text, s); }

        void Update() { double now = Now; client.Pump(now); TickSpeedrun(); TickWatch(); TickChat(now); TickVote(now); }

        // ---- speedrun
        readonly SpeedrunClock clock = new(); bool dead; float skipIn;
        public bool SpeedrunActive => clock.Running || clock.Finished; public float SpeedrunTime => clock.Time; public IReadOnlyList<SplitInfo> Splits => clock.Splits; public int Seed => G.Game?.Get("seed", 0) ?? 0;
        public bool ShouldSkipBeat(string beat) => clock.Running && SpeedrunClock.Cuts(beat);
        void OnRun()
        {
            dead = false; watch.Reset(); hunger.Clear(); clock.Stop(); var g = G.Game; if (g == null || g.Mode != GameMode.Speedrun) { clock.Start("", false, null, null); clock.Stop(); return; }
            string cat = g.Difficulty.ToString().ToLowerInvariant(); bool counts = g.LastCheckpoint == Beats.StoryStart && !(g.Cmd?.Autoplay ?? false); clock.Start(cat, counts, g.Meta("sr_best_" + cat, ""), g.Meta("sr_gold_" + cat, "")); if (!counts) Toast(T(Practice), 5f);
        }
        void OnMenu() { clock.Stop(); CancelVote(); hunger.Clear(); }
        void OnBeat(string beat) { watch.Alive(); if (clock.Running && Beats.Order(beat) != int.MaxValue && !SpeedrunClock.Cuts(beat)) Split(beat); if (vote.Open && !VoteTally.Allowed(beat)) CancelVote(); }
        public void Split(string beat)
        {
            if (!clock.Split(beat, out var s)) return; int ch = Beats.Chapter(beat); if (ch > 0 && clock.Enter(ch, out var done)) RankToast(done); else if (On(Cfg.SpeedrunTimer, true)) Toast(T("sr_split", ("chapter", ChapterName(ch)), ("time", SpeedrunClock.Format(s.Time)), ("delta", s.HasDelta ? SpeedrunClock.FormatDelta(s.Delta) : "")));
            Ev.SplitDone?.Invoke(s);
        }
        static string ChapterName(int ch) => T("sr_chapter_" + ch) ?? ""; static void RankToast(SpeedrunClock.Chapter c) => Toast(T("sr_rank", ("chapter", ChapterName(c.Number)), ("rank", c.Rank.ToString()), ("time", SpeedrunClock.Format(c.Seconds))), 5f);
        void OnEnding(string id)
        {
            if (!clock.Running || Endings.Index(id) == 0) return; // the clock stops when the night is decided; nothing after it is a scene one has to sit through
            if (clock.Enter(99, out var done)) RankToast(done); bool best = clock.Finish(out var last); Ev.SplitDone?.Invoke(last); Toast(T(best ? "sr_best" : "sr_final", ("time", SpeedrunClock.Format(last.Time))), 8f); if (!clock.Counts) return;
            G.Game.SetMeta("sr_gold_" + clock.Category, clock.GoldTimes()); if (best) { G.Game.SetMeta("sr_best_" + clock.Category, clock.BestTimes()); G.Game.SetMeta("sr_time_" + clock.Category, last.Time); G.Game.SetMeta("sr_seed_" + clock.Category, Seed); }
        }
        void TickSpeedrun()
        {
            if (!clock.Running || G.Game == null) return; bool cut = G.Story != null && G.Story.InCutscene; clock.Tick(Time.deltaTime, G.Game.InMenu || G.Game.Paused || cut || dead);
            if (clock.Counts && Time.timeScale > 0 && !Mathf.Approximately(Time.timeScale, G.Game.FastForward)) { clock.Practice(); Toast(T(Practice), 5f); }
            if (cut && (skipIn -= Time.unscaledDeltaTime) <= 0) { skipIn = .25f; G.Story.SkipCutscene(); }
        }

        // ---- never stuck
        readonly SoftlockWatch watch = new(); float floor = float.NegativeInfinity; bool floorKnown;
        void OnDied(string cause) { dead = true; credit = null; if (StreamerActive && cause != null && cause.IndexOf("peeky", StringComparison.OrdinalIgnoreCase) >= 0) { int n = hunger.Recent(Now); if (n > 0) credit = T("death_streamer", ("count", n.ToString())); } }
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
        public bool StreamerActive => client.Session.State != TwitchState.Off; public bool LiveChat => client.Session.State == TwitchState.Live; public string DeathCredit => credit;
        /// <summary>One sentence for the settings page.</summary>
        public string StreamStatus
        {
            get
            {
                var s = client.Session; string ch = s.Channel ?? "";
                return s.State switch { TwitchState.Off => T("tw_status_off"), TwitchState.Connecting => T("tw_status_connecting", ("channel", ch)), TwitchState.Live => T("tw_status_live", ("channel", ch)), TwitchState.NoChannel => T("tw_status_nochannel", ("channel", ch)), TwitchState.BadName => T("tw_status_badname"), TwitchState.Suspended => T("tw_status_suspended", ("channel", ch)), _ => T("tw_status_retry", ("seconds", Math.Max(1, (int)Math.Ceiling(s.RetryAt - Now)).ToString())) };
            }
        }
        public void ConnectTwitch(string channel) { ForgetChat(); LoadOwnWords(); client.Connect(channel, Now); if (client.Session.Channel != null) G.Game?.SetMeta(ChannelKey, client.Session.Channel); }
        public void Disconnect() { client.Disconnect(); ForgetChat(); CancelVote(); }
        void ForgetChat() { audience.Clear(); hunger.Clear(); pace.Clear(); meal = 0; credit = null; }
        /// <summary>Optional file next to the saves with words this streamer never wants to see.</summary>
        void LoadOwnWords() { try { var f = Path.Combine(Application.persistentDataPath, BlocklistFile); filter.SetOwnWords(File.Exists(f) ? File.ReadAllLines(f) : null); } catch (Exception x) when (x is IOException or UnauthorizedAccessException) { Debug.LogWarning("Streamer word list could not be read: " + x.Message); } }

        void Chat(RawChat m)
        {
            double now = Now; ulong who = Audience.Key(m.Login); audience.Seen(who, now); if (vote.Open && vote.Vote(who, m.Text, now)) return; // a vote is a number, not a line to read
            hunger.Message(who, m.Text, now, Set(Cfg.StreamDelay, 0)); bool strict = On(Cfg.StreamFilter, true); var text = filter.Text(m.Text, strict); if (text == null) return;
            var name = On(Cfg.StreamNames, true) ? filter.Name(m.Name, m.Login, strict) : null; Color? c = m.Color != null && m.Color.Length == 7 && ColorUtility.TryParseHtmlString(m.Color, out var col) ? col : null; pace.Offer(new Shown { Id = m.Id, Login = m.Login, Name = name ?? T("tw_name_hidden") ?? "", Text = text, Color = c });
        }
        void Cleared(string login) { if (login == null) pace.Clear(); else pace.Remove(x => x.Login == login); } void Deleted(string id) { if (id != null) pace.Remove(x => x.Id == id); }

        void TickChat(double now)
        {
            if (!StreamerActive) return; var pk = G.Enemies?.Peeky; bool play = G.Game != null && !G.Game.InMenu && !G.Game.Paused && !dead; bool there = play && pk != null && pk.Transform && pk.Visible && pk.State is not (PeekyState.Dormant or PeekyState.Sleep);
            hunger.Visible(there && G.Player != null && G.Player.Sees(pk.Transform.position + Vector3.up * 2f, .02f), now); int viewers = audience.Viewers(now, Set(Cfg.StreamViewers, 0));
            if (play && pace.Take(now, viewers, out var m)) { G.UI?.Chat(m.Name, m.Text, m.Color); Ev.ChatMessage?.Invoke(m.Name, m.Text); }
            if (!there || G.Story == null || G.Story.InCutscene) { meal = 0; return; }
            // every raise counts as somebody looking for half a second, so chat feeds him in bites
            meal = Mathf.Min(meal + hunger.Rate(now, audience.Chatters(now), Set(Cfg.StreamFeed, .5f)) * Time.deltaTime, Bite * 2); if (meal < Bite || pk.Attention > ChatHunger.ChatCeiling - Bite) return; meal -= Bite;
            if (G.Authority) pk.Attention = Mathf.Min(1f, pk.Attention + .01f); else net?.Send(FeedMessage, "{}");
        }
        const float Bite = .21f; double lastBite;
        /// <summary>The guest's viewers feed the host's Peeky, at most one bite a second.</summary>
        void OnNet(string type, string json) { if (type != FeedMessage || !G.Authority || Now - lastBite < 1) return; lastBite = Now; var pk = G.Enemies?.Peeky; if (pk != null && pk.Transform && pk.Visible && pk.Attention <= ChatHunger.ChatCeiling - Bite && Set(Cfg.StreamFeed, .5f) > 0) pk.Attention += .01f; }

        // ---- votes
        readonly VoteTally vote = new(); Action<int> voteDone; int shownTotal = -1, shownSecond = -1;
        public VoteInfo Vote => vote.Open ? new VoteInfo { Open = true, Prompt = vote.Prompt, Options = vote.Options, Counts = vote.Counts, SecondsLeft = vote.SecondsLeft(Now) } : default;
        /// <summary>The result is the index, or -1 when there was no vote: no chat, votes switched off, a scene where chat has no say, or nobody answered. The caller always gets an answer.</summary>
        public void StartVote(string prompt, string[] options, float seconds, Action<int> result)
        {
            if (!LiveChat || !On(Cfg.StreamVotes, false) || vote.Open || !VoteTally.Allowed(G.Story?.CurrentBeat)) { result?.Invoke(-1); return; }
            vote.Start(prompt, options, seconds, Now, Set(Cfg.StreamDelay, 0)); voteDone = result; shownTotal = shownSecond = -1; Toast(T("tw_vote_open", ("prompt", prompt))); for (int i = 0; i < options.Length; i++) { var t = T("tw_vote_option", ("number", (i + 1).ToString()), ("option", options[i])); if (t != null) G.UI?.Chat("", t); }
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
