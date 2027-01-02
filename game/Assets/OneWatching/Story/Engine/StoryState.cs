using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace OneWatching
{
    /// <summary>What all scenes share: the stream, voices, objectives, goals for the bot, things that must be cleaned up. Ticked by the runner once per frame.</summary>
    public sealed class StoryState
    {
        public readonly LiveCount Count = new(7); public readonly ChatFeed Feed = new(11); public readonly MomClock Mom = new(); public readonly BarkBook Barks = new(5); public readonly NightDesk Desk; public readonly Transform Root;
        /// <summary>Game seconds since the story module started. Stops while paused.</summary>
        public float Now { get; private set; } public float Dt { get; private set; } public float BeatTime { get; private set; }
        public Beat Beat { get; private set; } public bool Loading { get; internal set; } public bool Early { get; internal set; } /** something looks at him in secret at this moment: whoever wants to say a word about nothing waits for it */ public bool Watched { get; internal set; } public string Next; public int FilmPresses { get; private set; } public int BreathSets { get; private set; } public bool Live { get; private set; } public bool Rec { get; private set; } public int CutDepth, Breaks, Frozen, Steady;
        /// <summary>The story moves the camera. Shared by all parallel parts of a scene, so that whoever ends the shot really ends it.</summary>
        internal bool CameraTaken;
        /// <summary>The story has the controls and waits for nothing from the player: an answer, a press or a repair in the middle of such a part is play.</summary>
        public bool InCutscene => CutDepth > 0 || Frozen > 0 && (goals.Count == 0 || goals[goals.Count - 1].Kind == "wait");
        /// <summary>The scene has ended the run itself: the runner stops after it.</summary>
        public bool EndRun; /** how long he has been at home in a hiding place, see ClosetClock */ public float ClosetSeconds; /** decided, or already playing */ public EndingBook.Ending Ending { get; internal set; } /** what the credits run over */ internal Texture CreditsPicture;
        public StoryState(Transform root) { Root = root; Desk = new NightDesk(this); }

        // ---- text
        static readonly HashSet<string> missing = new();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() => missing.Clear();
        public static bool Has(string id) => id != null && G.Lines != null && G.Lines.Has(id);
        /// <summary>Text of a line. A missing id is reported once and shows nothing.</summary>
        public static string T(string id)
        {
            if (string.IsNullOrEmpty(id)) return ""; if (Has(id)) return GameInput.Expand(G.Lines.Get(id).Text);
            if (missing.Add(id)) Debug.LogWarning($"Story: line '{id}' is missing"); return "";
        }

        // ---- life of a scene
        readonly List<Action> scope = new(); /** the tape he is watching: what has to be undone when it is over. Null: none */ internal List<Action> Reel;
        /// <summary>Runs when the current scene is left, however it is left.</summary>
        public void OnLeave(Action a) => scope.Add(a);
        /** what he may look into without being asked: PROBE */ internal readonly List<SideChance> Sides = new(); float sideT;
        void TickSides(float dt) { if (Sides.Count == 0 || (sideT += dt) < .25f) return; float d = sideT; sideT = 0f; foreach (var s in Sides) if (s.Tick(d)) G.Run?.Mind.Note(Habit.PROBE, true, s.Id); }
        /// <summary>The scene has been played to its end: what he saw and left alone counts too. Not after a death, not after going to the menu.</summary>
        internal void PassedSides() { foreach (var s in Sides) { if (s.Tick(0f)) G.Run?.Mind.Note(Habit.PROBE, true, s.Id); else if (s.Passed()) G.Run?.Mind.Note(Habit.PROBE, false, s.Id); } }
        /// <summary>The beat whose doing it is: the running one, or the one the runner makes up for after a jump.</summary>
        public string Acting => Assumed ?? Beat?.Id; internal string Assumed;
        internal void Enter(Beat b, bool loading) { Beat = b; Assumed = null; Loading = loading; BeatTime = 0; Next = null; if (idleStage > 0) G.Audio?.Mute("idle", 0f, 2f); /* nobody else lifts it once the count begins again */ idleStage = 0; draws.Clear(); if (loading) { later.Clear(); foreign = null; aside.Clear(); mail.Clear(); mailOver = null; after.Clear(); } } readonly Dictionary<string, int> draws = new(); /** the how-manieth draw of this topic in this scene, see Rng */ internal int Draw(string topic) { draws.TryGetValue(topic, out int n); draws[topic] = n + 1; return n; }
        internal void Leave()
        {
            for (int i = scope.Count - 1; i >= 0; i--) { try { scope[i](); } catch (Exception e) { Debug.LogException(e); } }
            scope.Clear(); Reel = null; Sides.Clear(); goals.Clear(); CutDepth = Frozen = Steady = 0; CameraTaken = false;
        }

        // ---- goals (autoplay bot, stall watch)
        readonly List<BotGoal> goals = new(); public BotGoal Goal => goals.Count > 0 ? goals[goals.Count - 1] : new BotGoal { Kind = "wait", Id = Beat?.Id };
        internal void Retell() => Ev.BotGoal?.Invoke(Goal);
        internal void Push(BotGoal g) { goals.Add(g); Ev.BotGoal?.Invoke(g); }
        internal void Pop(BotGoal g) { int i = goals.FindLastIndex(x => x.Kind == g.Kind && x.Id == g.Id); if (i < 0) return; bool top = i == goals.Count - 1; goals.RemoveAt(i); if (top) Ev.BotGoal?.Invoke(Goal); }

        // ---- voices
        float voiceEnd; string lineNow, raisedLine; ICharacter talking; readonly Dictionary<string, Transform> places = new();
        public bool Talking => Now < voiceEnd; /** scenes wait for it. Against the clock nothing waits for a voice: what is said is said while he walks */ public bool Speaking => Talking && !Timed; public static bool Timed => G.Game?.Mode == GameMode.Speedrun && !(G.Modes?.Watching ?? false); public float SpeechLeft => Mathf.Max(0f, voiceEnd - Now);
        /// <summary>Where a speaker is heard from. Null = in the ear (phone, narrator).</summary>
        public void Place(string who, Transform t) { places[who] = t; }
        public float StartLine(string id, Transform from = null)
        {
            if (!Has(id)) { T(id); return 0f; }
            var l = G.Lines.Get(id); FinishLine();
            if (!from && !places.TryGetValue(l.Who ?? "", out from)) from = l.Who == "danny" ? G.Player?.Transform : null;
            raisedLine = null; starting = true; float len = G.Audio != null ? G.Audio.Say(id, from) : 0f; if (len <= 0.05f) len = l.ReadSeconds;
            voiceEnd = Now + len; lineNow = id;
            if (raisedLine != id) { G.UI?.Subtitle(Speaker(l), GameInput.Expand(l.Text), len); Ev.LineStarted?.Invoke(id, len); } starting = false; // the audio module subtitles and announces its own lines
            if (l.Who == "mom") Mom.Voice(Now + len);
            talking = G.Enemies?.Character(l.Speaker == null ? l.Who : l.Speaker.ToLowerInvariant().Replace(' ', '_')); talking?.Talk(true);
            return len;
        }
        public static string Speaker(Line l) => !string.IsNullOrEmpty(l.Speaker) ? l.Speaker : Has("who_" + l.Who) ? G.Lines.Get("who_" + l.Who).Text : null;
        void FinishLine() { if (lineNow == null) return; var id = lineNow; lineNow = null; talking?.Talk(false); talking = null; if (finishedLine != id) Ev.LineFinished?.Invoke(id); finishedLine = null; }
        string finishedLine; readonly List<string> aside = new(); readonly List<(string line, string mail)> mail = new(); string mailOver; const int Aside = 3;
        /// <summary>Against the clock: said as soon as nobody else speaks. Who is too far ahead for the oldest of four never hears it, but he can still read it.</summary>
        internal void SayAside(string id) { if (!Has(id)) { T(id); return; } if (id == lineNow || aside.Contains(id)) return; if (aside.Count >= Aside) { var old = G.Lines?.Get(aside[0]); aside.RemoveAt(0); if (old != null) G.UI?.Subtitle(Speaker(old), GameInput.Expand(old.Text), old.ReadSeconds); } aside.Add(id); }
        /// <summary>Against the clock: a voicemail plays in his ear while he walks, also into the next scene. It counts when it is over.</summary>
        internal void PlayAside(string id, IReadOnlyList<string> lines) { for (int i = 0; i < lines.Count; i++) mail.Add((lines[i], i == lines.Count - 1 ? id : null)); }
        internal void StopAside() { mail.Clear(); mailOver = null; Quiet(); } readonly List<(float at, Action what)> after = new();
        /// <summary>Some seconds from now, also when the next scene has begun by then; not after a death or a jump.</summary>
        internal void After(float seconds, Action what) => after.Add((Now + seconds, what));
        void TickAside()
        {
            for (int i = after.Count - 1; i >= 0; i--) if (Now >= after[i].at) { var w = after[i].what; after.RemoveAt(i); w(); }
            if (Talking) return; if (mailOver != null) { var m = mailOver; mailOver = null; Ev.VoicemailStopped?.Invoke(m, 1f); }
            if (mail.Count > 0) { var (line, last) = mail[0]; mail.RemoveAt(0); StartLine(line); mailOver = last; } else if (aside.Count > 0) { var line = aside[0]; aside.RemoveAt(0); StartLine(line); }
        }
        public void Hush() { aside.Clear(); Quiet(); } void Quiet() { if (lineNow == null) return; voiceEnd = Now; G.Audio?.StopVoice(); G.UI?.ClearSubtitles(); FinishLine(); }
        /** somebody else speaks: a voicemail on his phone */ string foreign; bool starting;
        internal void OnLineStarted(string id, float len) { raisedLine = id; if (starting) return; foreign = id; voiceEnd = Mathf.Max(voiceEnd, Now + len); if (Has(id) && G.Lines.Get(id).Who == "mom") Mom.Voice(Now + len); }
        internal void OnLineFinished(string id) { if (id == lineNow) finishedLine = id; else if (id != null && id == foreign) { foreign = null; if (lineNow == null) voiceEnd = Mathf.Min(voiceEnd, Now); } }
        internal void OnFilm(bool _) => FilmPresses++; internal void OnBreathSet() => BreathSets++;

        // ---- stream
        public const string MomUser = "user_4471829";
        public void SetLive(bool on) { if (Live != on) G.UI?.SetLiveHud(on); Live = on; if (on) G.UI?.SetViewers(Count.Shown); }
        public void SetRec(bool on) { Rec = on; G.UI?.SetRecFrame(on); if (G.Player != null) G.Player.Recording = on; }
        /// <summary>Posts a chat line. Mom's account waits until her voice is 60 s away and no question of hers stands open; after "patience" seconds of waiting it says nothing instead.</summary>
        public void Post(string id, float patience = 12f)
        {
            if (!Has(id)) { T(id); return; }
            var l = G.Lines.Get(id);
            if (l.User == MomUser) { if (Mom.UntilChat(Now) > 0f || Desk.Queue.Count > 0 || Desk.Book.Stands != null) { if (Mom.UntilChat(Now) <= patience) Desk.Write(id, MomQueue.Kind.Story, 0f, patience); return; } Mom.Chat(Now); }
            G.UI?.Chat(l.User, l.Text); Ev.ChatMessage?.Invoke(l.User, l.Text);
        }
        internal void FromHer(string id) { var l = G.Lines.Get(id); Mom.Chat(Now); G.UI?.Chat(l.User ?? MomUser, l.Text); Ev.ChatMessage?.Invoke(l.User ?? MomUser, l.Text); }
        readonly List<(float at, string id)> later = new();
        /// <summary>Posts a line some seconds from now, also when the next scene has begun by then.</summary>
        public void PostLater(string id, float seconds) => later.Add((Now + seconds, id));
        /// <summary>Ambient chat: all chat lines of these pools (id prefixes, separated by spaces), without Mom's account.</summary>
        public void UseFeed(string pools, float rate = 1f)
        {
            Feed.On = !string.IsNullOrEmpty(pools); Feed.Rate = rate; if (!Feed.On || G.Lines == null) { Feed.Use(Array.Empty<ChatFeed.Entry>()); return; }
            var l = new List<ChatFeed.Entry>(); foreach (var p in pools.Split(' ', StringSplitOptions.RemoveEmptyEntries)) foreach (var x in G.Lines.Pool(p)) if (x.Who == "chat" && x.User != MomUser) l.Add(new ChatFeed.Entry { Id = x.Id, User = x.User }); Feed.Use(l);
        }

        // ---- objective
        public string ObjectiveId { get; private set; } string objText, objHint; Vector3? objAt; float objSince; readonly List<(string id, string text, bool done)> tasks = new();
        static Difficulty Diff => G.Game?.Difficulty ?? Difficulty.Creator;
        public void Objective(string id, string text, Vector3? at, string hint)
        {
            ObjectiveId = id; objText = text; objHint = hint; objAt = at; objSince = Now; tasks.Clear(); tasks.Add((id, T(text), false)); Show(text);
        }
        void Show(string text) { if (HelpPolicy.TaskList(Diff)) { G.UI?.Objective(ObjectiveId, T(text), HelpPolicy.Marker(Diff) ? objAt : null); G.UI?.TaskList(tasks); } Ev.ObjectiveChanged?.Invoke(ObjectiveId, T(text), objAt); }
        /// <summary>Small steps under the current objective.</summary>
        public void Tasks(IEnumerable<(string id, string text, bool done)> list) { tasks.RemoveAll(t => t.id != ObjectiveId); foreach (var (id, text, done) in list) tasks.Add((id, T(text), done)); if (HelpPolicy.TaskList(Diff)) G.UI?.TaskList(tasks); }
        public void ObjectiveDone(string id = null) { id ??= ObjectiveId; if (id == null) return; if (HelpPolicy.TaskList(Diff)) G.UI?.ObjectiveDone(id); Ev.ObjectiveDone?.Invoke(id); if (id == ObjectiveId) { ObjectiveId = null; objHint = null; } }
        public void Progress() => objSince = Now; /** when something last went forward */ public float Moved => objSince;
        internal void ForgetObjective() { ObjectiveId = null; objHint = null; tasks.Clear(); }

        // ---- every frame
        int idleStage;
        internal void Tick(float dt)
        {
            Dt = dt; if (dt <= 0f) return; Now += dt; BeatTime += dt;
            if (lineNow != null && Now >= voiceEnd) FinishLine(); TickAside();
            if (Count.Tick(dt) && Live) G.UI?.SetViewers(Count.Shown);
            if (Live && CutDepth == 0) { var m = Feed.Tick(dt, Count.Shown); if (m != null) Post(m, 0f); }
            Desk.Tick(dt); if (Reel == null) TickSides(dt);
            for (int i = later.Count - 1; i >= 0; i--) if (Now >= later[i].at && CutDepth == 0 && Reel == null) { var q = later[i].id; later.RemoveAt(i); if (Live) Post(q, 30f); }
            if (G.Player != null && (G.Player.Locked || G.Player.CameraTaken) && GameInput.Down(GameAction.Film)) FilmPresses++; // the player module only reports [Film] while he has control
            if (ObjectiveId != null && objHint != null && Now - objSince > 240f) { var h = objHint; objHint = null; Show(h); }
            Idle();
        }
        /// <summary>Default idle behaviour (0.7): after a minute the room goes thin, after three somebody asks if it froze. Nothing ever attacks an idle player.</summary>
        void Idle()
        {
            if (Beat == null || CutDepth > 0) return; float idle = GameInput.IdleSeconds;
            if (idle < 2f) { if (idleStage > 0) G.Audio?.Mute("idle", 0f, 2f); idleStage = 0; return; }
            if (idleStage == 0 && idle > 60f) { idleStage = 1; G.Audio?.Mute("idle", 0.35f, 8f); }
            else if (idleStage == 1 && idle > 180f) { idleStage = 2; if (Live) Post("bark_chat_idle_01", 60f); }
        }
        // ---- helpers in the scene
        /// <summary>An empty transform for cameras, sounds and looks. Goes away with the scene.</summary>
        public Transform Point(string name, Vector3 pos, Quaternion rot) { var t = new GameObject("story_" + name).transform; t.SetParent(Root, false); t.SetPositionAndRotation(pos, rot); OnLeave(() => { if (t) UnityEngine.Object.Destroy(t.gameObject); }); return t; }
    }
}
