// Danny's phone. Small, scuffed, in a cheap case. It is the warmest thing in the building, so it moves like something with weight and never opens over the middle of the picture.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
namespace OneWatching.UI
{
    /// <summary>What the phone needs to know about the game. Filled by the service; plain data so the phone can be drawn without one.</summary>
    public sealed class PhoneState
    {
        public PhoneModel Model = new(); public ChatWindow Chat = new(); public IReadOnlyList<(string id, string text, bool done)> Tasks; public int Viewers = 1, Minute = 372, Views = 11, Unique = 1; public bool Live, Cracked, Full, Plain; public PhoneSignal Signal; /** in his own hand; null = the task list */ public IReadOnlyList<ListLine> List; public Answers Answers = new(); /** the line over the clock while the phone looks out of the pocket */ public string Banner;
        /// <summary>Real pictures of tonight's clips, newest first.</summary>
        public readonly List<(Texture picture, int views)> Clips = new();
        public Action<string> PlayVoicemail, OpenNote, OpenAlbum; public Action StopVoicemail; public Action<string> CallOut; public Func<string, IReadOnlyList<string>> VoicemailLines; public Action<int> Video;
        /// <summary>5 % at 3:12, which is also what the emergency light gives you.</summary>
        public int Battery => Mathf.RoundToInt(Mathf.Lerp(88, 5, Mathf.InverseLerp(372, 912, Minute)));
    }

    public sealed class PhoneView : Page
    {
        public readonly PhoneState S; public PhonePage At { get; private set; } readonly VisualElement body, screen, content, foot, glow; readonly Label clock, net, batt, head; readonly Scroller scroll; readonly Stack<Action> back = new(); string sub; int modelVersion = -1, chatVersion = -1; int minute = -1, viewers = -1, answersVersion = -1; object tasksRef, listRef; CodeLock code;
        public override bool Modal => false; public override bool Wraps => false;
        public PhoneView(PhoneState s) : base("phone-page")
        {
            S = s; pickingMode = PickingMode.Ignore;
            Add(glow = El.Div("phone-glow")); Add(body = El.Div("phone")); body.pickingMode = PickingMode.Position; body.Pic("ui_phone_body");
            body.Add(screen = El.Div("phone-screen", El.Div("phone-status", clock = El.Txt("", "ph-clock"), El.Div("grow"), net = El.Txt("", "ph-net"), batt = El.Txt("", "ph-batt")), head = El.Txt("", "ph-head"), scroll = new Scroller("ph-scroll"), foot = El.Div("ph-foot"), El.Div("ph-bar")));
            content = scroll.Body; if (s.Cracked) screen.Add(Shapes.Crack("phone-crack")); screen.Add(El.Div("phone-smudge").Pic("ui_phone_smudge")); body.Move(0, 1100);
        }

        // ---- weight: a damped spring; the phone lags behind the hand and settles
        Vector2 pos = new(0, 1100), vel; float tilt, tiltVel, peek; bool open; public bool Settled => open && Mathf.Abs(pos.y) < 6; public bool Gone => !open && pos.y > 960;
        public void Raise(bool up) { open = up; if (up) vel.y -= 300; }
        /// <summary>A message arrives: the phone looks out of the pocket for a moment.</summary>
        public void Peek(float seconds) { peek = Mathf.Max(peek, seconds); }
        public void Carry(float dt, Vector2 look, float walk, float time, bool calm)
        {
            dt = Mathf.Min(dt, .05f); peek = Mathf.Max(0, peek - dt); Vector2 want = open ? Vector2.zero : new Vector2(26, call != null ? 380 : peek > 0 ? 775 : 1100);
            if (open && !calm) want += new Vector2(Mathf.Sin(time * .9f) * 2.5f - Mathf.Clamp(look.x, -40, 40) * .5f, Mathf.Sin(time * 1.35f + 1) * 3f + Mathf.Abs(Mathf.Sin(time * 5.2f)) * walk * 9f);
            vel += ((want - pos) * 118f - vel * 17.5f) * dt; pos += vel * dt; float tw = (open ? 1.6f : 7f) + Mathf.Clamp(vel.y * -.004f + vel.x * .01f, -5, 5); tiltVel += ((tw - tilt) * 90f - tiltVel * 14f) * dt; tilt += tiltVel * dt; body.Move(pos.x, pos.y); body.Turn(tilt); glow.Op(Mathf.Clamp01(1 - pos.y / 500f) * .8f);
        }

        // ---- pages
        public void Go(PhonePage p, bool root = false) { if (root) back.Clear(); else { var was = At; var w = sub; back.Push(() => { At = was; sub = w; Build(); }); } At = p; sub = null; Build(); }
        void Into(string s) { var was = At; var w = sub; back.Push(() => { At = was; sub = w; Build(); }); sub = s; Build(); }
        public override bool Cancel() { if (writer != null) return true; if (playing >= 0) StopVideo(); if (draft != null) return true; if (back.Count > 0) { Sound?.Invoke("ui_back"); back.Pop()(); return true; } if (At != PhonePage.Home) { Sound?.Invoke("ui_back"); At = PhonePage.Home; sub = null; Build(); return true; } return false; }
        protected override void FocusChanged(Item it, bool pointer) { if (!pointer) scroll.Reveal(it.El, 70); }
        Item Row(VisualElement e, Action a) { content.Add(e); return Button(e, a); }

        public void Build()
        {
            int keep = Index; ClearItems(); content.Clear(); foot.Clear(); screen.Is("ph-home", At == PhonePage.Home); screen.Is("ph-dark", At == PhonePage.Live && sub == null || sub == "code" || sub == "normal"); code = null; modelVersion = S.Model.Version; chatVersion = S.Chat.Version; tasksRef = S.Tasks; listRef = S.List; answersVersion = S.Answers.Version; viewers = S.Viewers; scroll.Reset(); bool end = false; draftBox = null; holders.Clear(); composer = null;
            string title = At == PhonePage.Home ? null : T.S("ui_phone_" + At.ToString().ToLowerInvariant());
            switch (At)
            {
                case PhonePage.Home: Home(); break;
                case PhonePage.Live: end = true; Live(); break;
                case PhonePage.Messages: if (sub == null) Threads(); else if (sub == "write") { title = Who("mom"); end = true; Writing(); } else { title = Who(sub); end = true; Thread(sub); } break;
                case PhonePage.Voicemail: Voicemail(); break;
                case PhonePage.Gallery: if (sub == null) Albums(); else title = Album(sub); break;
                case PhonePage.Tasks: Tasks(); break; case PhonePage.Notes: Notes(); break; case PhonePage.Analytics: Analytics(); break;
            }
            head.Show(title != null); head.Set(title ?? ""); if (keep >= 0) Focus(Mathf.Min(keep, Items.Count - 1), true); if (Index < 0) FocusFirst(); if (end) endIn = 2;
        }
        int endIn;

        static readonly PhonePage[] apps = { PhonePage.Live, PhonePage.Messages, PhonePage.Voicemail, PhonePage.Gallery, PhonePage.Tasks, PhonePage.Notes, PhonePage.Analytics };
        Label bigClock;
        void Home()
        {
            content.Add(bigClock = El.Txt(PhoneClock.Text(S.Minute), "ph-bigclock")); content.Add(El.Txt(T.S(PhoneClock.Morning(S.Minute) ? "ui_phone_date2" : "ui_phone_date"), "ph-date")); if (S.Banner != null) content.Insert(0, PhoneParts.Banner(S.Banner)); var (caller, calls) = S.Model.Unseen(); if (caller != null) content.Add(PhoneParts.Missed(T.S("ui_phone_missed", Who(caller), calls))); var grid = El.Div("ph-grid").In(content);
            foreach (var p in apps)
            {
                int n = p == PhonePage.Messages ? S.Model.UnreadMessages : p == PhonePage.Voicemail ? S.Model.NewVoicemails : 0; var page = p;
                var app = El.Div("ph-app app-" + p.ToString().ToLowerInvariant(), El.Div("ph-icon", Shapes.App("fill", p), n > 0 ? El.Div("ph-badge", El.Txt(n.ToString(), "ph-badge-n")) : null), El.Txt(T.S("ui_phone_" + p.ToString().ToLowerInvariant()), "ph-appname")).In(grid); Button(app, () => Go(page));
            }
        }

        Label liveCount;
        void Live()
        {
            foot.Add(El.Div("ph-live", El.Div(S.Live ? "ph-live-dot on" : "ph-live-dot"), liveCount = El.Txt(S.Live ? T.S("ui_watching", Num.Group(S.Viewers)) : T.S("ui_phone_offline"), "sign ph-live-n")));
            if (S.Chat.History.Count == 0) content.Add(El.Txt(T.S("ui_phone_nochat"), "ph-empty")); foreach (var m in S.Chat.History) content.Add(El.Txt(HudView.Line(m), "ph-chat"));
        }

        static string Who(string from) => T.Or("ui_from_" + from.ToLowerInvariant().Replace(' ', '_'), from);
        static string Key(PhoneModel.Message m) => m.Mine ? "mom" : m.From.ToLowerInvariant();
        /// <summary>What was on the phone before tonight. The older half of Mom's thread only loads with a signal.</summary>
        IEnumerable<PhoneModel.Message> Of(string who)
        {
            if (who == "mom")
            {
                if (S.Full) foreach (var (id, mine) in new[] { ("c4_10_mom_01", false), ("c4_10_danny_02", true), ("c4_10_mom_02", false), ("c4_10_danny_03", true), ("c4_10_mom_03", false) }) if (T.Has(id)) yield return new PhoneModel.Message { From = who, Text = T.S(id), Mine = mine, Minute = -1 };
                if (T.Has("c4_10_mom_04")) yield return new PhoneModel.Message { From = who, Text = T.S("c4_10_mom_04"), Minute = 251 };
            }
            else if (who == "parcel") for (int i = 1; i <= 4; i++) yield return new PhoneModel.Message { From = who, Text = T.S("ui_parcel_" + i), Mine = i % 2 == 0, Minute = -1 };
            foreach (var m in S.Model.Messages) if (Key(m) == who) yield return m;
        }
        void Threads()
        {
            var names = new List<string>(); for (int i = S.Model.Messages.Count - 1; i >= 0; i--) { var k = Key(S.Model.Messages[i]); if (!names.Contains(k)) names.Add(k); } if (!names.Contains("mom")) names.Add("mom"); names.Add("parcel");
            foreach (var n in names) { PhoneModel.Message last = null; foreach (var m in Of(n)) last = m; string who = n; Row(El.Div("ph-row", El.Div(n == "mom" ? "ph-face mom" : "ph-face", El.Txt(Who(n).Substring(0, 1), "ph-face-n")), El.Div("grow", El.Txt(El.Safe(Who(n)), "ph-row-t"), El.Txt(El.Safe(last?.Text ?? ""), "ph-row-s"))), () => Into(who)); }
        }
        void Thread(string who)
        {
            S.Model.UnreadMessages = 0; S.Model.SeeCalls(); if (who == "mom" && S.Signal != PhoneSignal.Full) { var ring = El.Div("ph-row", El.Txt(calling ?? T.S("ui_phone_call"), "ph-row-t grow")); ring.style.whiteSpace = WhiteSpace.Normal; Row(ring, () => S.CallOut?.Invoke(who)); }
            if (who == "mom" && !S.Full) content.Add(El.Txt(T.S("ui_phone_older"), "ph-time")); int last = -999;
            foreach (var m in Of(who))
            {
                if (m.Minute >= 0 && m.Minute - last > 12) { content.Add(El.Txt(PhoneClock.Text(m.Minute) + (PhoneClock.Morning(m.Minute) ? " AM" : " PM"), "ph-time")); last = m.Minute; }
                var b = El.Div(m.Mine ? "bubble mine" : who == "mom" ? "bubble mom" : "bubble", El.Txt(El.Safe(m.Text), "bubble-t")); content.Add(b);
                if (S.Answers.Under(m.Line) != null) { var h = El.Div(); h.style.minHeight = 58; content.Add(h); holders[m.Line] = h; Button(b, null).Muted = true; Items[Items.Count - 1].Hint = m.Line; } // resting on it is enough
                if (m.Mine && m.Minute >= 0) content.Add(State(m));
            }
            if (draft != null) Draft();
        }
        static Label State(PhoneModel.Message m) => El.Txt(PhoneModel.StateOf(m) switch { PhoneModel.Sent.Failed => T.S("ui_phone_failed"), PhoneModel.Sent.Sending => T.S("ui_phone_sending"), _ => m.At >= 0 ? T.S("ui_phone_deliveredat", Clock(m.At)) : T.S("ui_phone_delivered") }, PhoneModel.StateOf(m) == PhoneModel.Sent.Failed ? "ph-sent failed" : "ph-sent");
        public static string Clock(int minute) => PhoneClock.Text(minute) + (PhoneClock.Morning(minute) ? " AM" : " PM");
        /// <summary>He rings her himself. The line says how that goes; empty takes it away.</summary>
        public void Calling(string say) { calling = string.IsNullOrEmpty(say) ? null : say; if (At == PhonePage.Messages && sub != null && writer == null && draft == null) Build(); } string calling;

        // ---- [E] Answer, under the message he rests on, else at the lower edge
        readonly Dictionary<string, VisualElement> holders = new();
        /// <summary>The message his eyes are on, when a prompt can stand under it.</summary>
        public string Resting => At == PhonePage.Messages && sub != null && Current?.Hint != null && holders.ContainsKey(Current.Hint) ? Current.Hint : null;
        public VisualElement PlaceFor(string message) => message != null && holders.TryGetValue(message, out var h) ? h : foot;

        // ---- a text that writes itself
        SelfWriting writer; IReadOnlyList<string> above; VisualElement composer; Label typed; bool cursorOn; string shownText; public bool Writes => writer != null;
        public void Write(SelfWriting w, IReadOnlyList<string> thread) { writer = w; above = thread; back.Clear(); At = PhonePage.Messages; sub = "write"; Build(); }
        public void WriteDone() { writer = null; above = null; if (sub == "write") { sub = "mom"; Build(); } }
        void Writing()
        {
            if (above != null) foreach (var raw in above)
                {
                    if (string.IsNullOrEmpty(raw)) { var gap = El.Div(); gap.style.height = 34; content.Add(gap); continue; } bool mine = raw.StartsWith("me:", StringComparison.Ordinal); string id = mine ? raw.Substring(3) : raw;
                    content.Add(El.Div(mine ? "bubble mine" : "bubble mom", El.Txt(El.Safe(T.Has(id) ? T.S(id) : id), "bubble-t")));
                }
            foreach (var t in writer.Sent) { content.Add(El.Div("bubble mine", El.Txt(El.Safe(t), "bubble-t"))); content.Add(El.Txt(T.S(S.Signal == PhoneSignal.Full ? "ui_phone_delivered" : "ui_phone_sending"), "ph-sent")); }
            foot.Add(composer = PhoneParts.Composer(out typed)); shownText = null; ShowTyped();
        }
        /// <summary>Same text in the box, with the cursor behind it. It does not blink for people who asked for a calm picture.</summary>
        void ShowTyped() { if (typed == null || writer == null) return; string t = El.Safe(writer.Text) + (cursorOn ? "|" : "<alpha=#00>|"); if (t != shownText) typed.text = shownText = t; }
        float blink; public bool Calm;
        /// <summary>A message went out: it stands in the thread now.</summary>
        public void WriteSent() { if (sub == "write") Build(); }

        // ---- somebody rings. The phone comes half out of the pocket, by itself
        VisualElement call; Label callTime; int callSecond; Incoming ringing; public VisualElement CallFoot { get; private set; }
        public void ShowCall(Incoming c, string kind) { call?.RemoveFromHierarchy(); call = null; ringing = c; if (c == null) return; screen.Add(call = PhoneParts.Call(Who(c.From), T.S(kind), out callTime, out var f)); CallFoot = f; callSecond = -1; }

        // ---- a choice as text drafts
        string[] draft; Action<int> onDraft; VisualElement draftBox;
        /// <summary>The options of a story choice appear as drafts in Mom's thread.</summary>
        public void Drafts(string[] options, Action<int> done) { draft = options; onDraft = done; At = PhonePage.Messages; sub = "mom"; Build(); }
        public void DraftsDone() { draft = null; onDraft = null; Build(); }
        void Draft() { foot.Add(draftBox = El.Div("drafts")); for (int i = 0; i < draft.Length; i++) { int n = i; var b = El.Div(i == draft.Length - 1 && draft.Length > 2 ? "draft away" : "draft", El.Txt(El.Safe(draft[i]), "draft-t")).In(draftBox); Button(b, () => onDraft?.Invoke(n)); } }
        public override void Digit(int n) { if (draft != null) { if (n >= 1 && n <= draft.Length) onDraft?.Invoke(n - 1); } else if (code != null) Press(n); }

        // ---- voicemail
        string vm; int vmLine = -1; readonly List<Label> vmLabels = new();
        void Voicemail()
        {
            if (S.Model.Voicemails.Count == 0) { content.Add(El.Txt(T.S("ui_phone_novm"), "ph-empty")); return; }
            for (int i = S.Model.Voicemails.Count - 1; i >= 0; i--)
            {
                var v = S.Model.Voicemails[i]; bool on = vm == v.Id; string[] h = T.Or(v.Id + "_ui_01", T.S("ui_from_mom")).Split('\n'); string id = v.Id; int dot = h.Length > 1 ? h[1].LastIndexOf('\u00b7') : -1;
                var row = El.Div(on ? "ph-vm on" : v.Heard ? "ph-vm" : "ph-vm new", El.Div("row", El.Txt(h[0], "ph-row-t grow"), El.Txt(dot > 0 ? h[1].Substring(dot + 1).Trim() : "", "ph-vm-len")), El.Txt(PhoneClock.Text(v.Minute) + (PhoneClock.Morning(v.Minute) ? " AM" : " PM") + (v.File ? "  \u00b7  " + T.S("ui_phone_file") : ""), "ph-row-s"));
                if (on) { vmLabels.Clear(); var box = El.Div("ph-script").In(row); foreach (var l in S.VoicemailLines?.Invoke(id) ?? Array.Empty<string>()) { var t = El.Txt(El.Safe(l), "ph-script-t"); vmLabels.Add(t); box.Add(t); } MarkLine(); }
                Row(row, () => { if (vm == id) { vm = null; S.StopVoicemail?.Invoke(); } else { S.StopVoicemail?.Invoke(); vm = id; vmLine = -1; S.PlayVoicemail?.Invoke(id); } Build(); });
            }
        }
        void MarkLine() { for (int i = 0; i < vmLabels.Count; i++) vmLabels[i].Is("on", i <= vmLine || vmLine < 0); }
        /// <summary>The service reports which line is being spoken. -1 = finished.</summary>
        public void VoicemailLine(string id, int line) { if (id != vm) return; vmLine = line; if (line < 0) vm = null; if (At != PhonePage.Voicemail) return; if (line < 0) Build(); else MarkLine(); }
        public void ShowVoicemail(string id) { vm = id; vmLine = 0; if (At == PhonePage.Voicemail) Build(); }
        public string PlayingVoicemail => vm;

        // ---- gallery
        void Albums()
        {
            var g = El.Div("ph-albums").In(content);
            void A(string id, string name, string cover, int n, bool locked) { var t = El.Div("album-pic"); if (!locked) t.Pic(cover); if (id == "clips" && S.Clips.Count > 0) t.Pic(S.Clips[0].picture); if (locked) { t.Is("locked", true); t.Add(Shapes.Lock("album-lock")); } var e = El.Div("album", t, El.Txt(name, "album-t"), El.Txt(locked ? "" : n.ToString(), "ph-row-s")).In(g); Button(e, () => { S.OpenAlbum?.Invoke(id); Into(locked ? "code" : id); }); }
            A("thumbnails", T.S("c0_03_ui_05"), "ui_gallery_shocked_left", 3, false); A("posted", T.S("ui_phone_posted"), "ui_gallery_posted_1", PhoneParts.Posted * 2, false); if (AssetCatalog.Get<Texture2D>("ui_gallery_posted_1") == null) g[g.childCount - 1][0].Insert(0, PhoneParts.Photo(1, false)); A("food", T.S("c0_03_ui_06"), "ui_gallery_soup", 3, false); if (S.Clips.Count > 0) A("clips", T.S("ui_phone_clips"), null, S.Clips.Count, false); A("normal", T.S("c0_03_ui_07"), "ui_gallery_normal_1", 4, !S.Model.Unlocked("normal"));
        }
        int playing = -1; float videoT; Label dots;
        string Album(string id)
        {
            void Picture(string pic, string caption) { var e = El.Div("ph-photo", El.Div("ph-photo-pic").Pic(pic), El.Txt(caption, "ph-photo-t")); Row(e, null).Muted = true; }
            switch (id)
            {
                case "thumbnails": Picture("ui_gallery_shocked_left", T.S("c0_03_ui_08")); Picture("ui_gallery_shocked_right", T.S("c0_03_ui_09")); Picture("ui_gallery_pointing", T.S("c0_03_ui_10")); return T.S("c0_03_ui_05");
                case "posted": for (int i = 1; i <= PhoneParts.Posted; i++) { Row(PhoneParts.Pair(i, false, T.S("ui_posted_" + i)), null).Muted = true; Row(PhoneParts.Pair(i, true, T.S("ui_posted_" + i + "_file")), null).Muted = true; } return T.S("ui_phone_posted");
                case "food": Picture("ui_gallery_soup", T.S("c0_03_ui_11")); Picture("ui_gallery_soup_above", T.S("c0_03_ui_12")); Picture("ui_gallery_lasagna", T.S("c0_03_ui_13")); return T.S("c0_03_ui_06");
                case "clips": foreach (var (p, v) in S.Clips) Row(El.Div("ph-photo", El.Div("ph-photo-pic").Pic(p), El.Txt(T.S("ui_views", Num.Short(v)), "ph-photo-t")), null).Muted = true; return T.S("ui_phone_clips");
                case "normal":
                    for (int i = 1; i <= 4; i++) { int n = i; var pic = El.Div("ph-photo-pic wide").Pic("ui_gallery_normal_" + i); pic.Add(Shapes.PlayMark("play-mark", new Color(1, 1, 1, .9f))); Row(El.Div("ph-photo", pic), () => { playing = n; S.Video?.Invoke(n); }); } return T.S("c0_03_ui_07");
                default:
                    code = new CodeLock(PhoneModel.Code); content.Add(El.Txt(T.S("c0_03_ui_14"), "code-t")); content.Add(dots = El.Txt("", "code-dots")); Dots(null); var pad = El.Div("code-pad").In(content);
                    for (int i = 1; i <= 12; i++) { if (i == 10) { pad.Add(El.Div("code-key none")); continue; } int d = i == 11 ? 0 : i; bool del = i == 12; Button(El.Div(del ? "code-key del" : "code-key", El.Txt(del ? T.S("ui_phone_delete") : d.ToString(), "code-n")).In(pad), () => { if (del) { code.Back(); Dots(null); } else Press(d); }); }
                    return T.S("c0_03_ui_07");
            }
        }
        void StopVideo() { playing = -1; S.Video?.Invoke(0); }
        float shake = -1;
        void Press(int d)
        {
            if (code == null || shake >= 0) return; Sound?.Invoke("phone_key"); int r = code.Press(d); Dots(null); if (r > 0) { S.Model.Unlock("normal"); S.OpenAlbum?.Invoke("normal_open"); Sound?.Invoke("phone_unlock"); sub = "normal"; Build(); } else if (r < 0) { Dots(T.S("c0_03_ui_15")); Sound?.Invoke("phone_nope"); shake = 0; }
        }
        void Dots(string say) { dots.Set(say ?? new string('\u25cf', code.Entered.Length) + new string('\u25cb', 4 - code.Entered.Length)); dots.Is("nope", say != null); }
        public override void Typed(char c) { if (code != null && c == '\b') { code.Back(); Dots(null); } }

        void Tasks() { if (S.List != null) { if (S.List.Count > 0) content.Add(PhoneParts.Hand(S.List, S.Plain)); return; } int n = 0; if (S.Tasks != null) foreach (var t in S.Tasks) if (!string.IsNullOrEmpty(t.text)) { content.Add(HudView.TaskRow(t.text, t.done)); n++; } if (n == 0) content.Add(El.Txt(T.S("ui_phone_notasks"), "ph-empty")); }
        void Notes()
        {
            if (S.Model.Notes.Count == 0) content.Add(El.Txt(T.S("ui_phone_nonotes"), "ph-empty"));
            foreach (var id in S.Model.Notes) { string n = id; Row(El.Div("ph-row", El.Div("ph-scrap"), El.Txt(NotesView.TitleOf(id), "ph-row-t grow")), () => S.OpenNote?.Invoke(n)); }
        }
        /// <summary>Cut off right below "Views" until there is a signal. The rest of the page is the point of the whole game.</summary>
        void Analytics()
        {
            content.Add(El.Div("an-video", El.Div("an-thumb").Pic("ui_gallery_soup_above"), El.Txt(T.S("c0_02_ui_03"), "an-title"))); Stat(T.S("ui_an_views"), Num.Group(S.Views), true);
            if (!S.Full) { content.Add(El.Txt(T.S("ui_an_saved"), "ph-empty")); return; }
            content.Add(El.Div("an-gap")); foreach (var id in new[] { "c4_10_ui_06", "c4_10_ui_07", "c4_10_ui_08" }) if (T.Has(id)) { var p = T.S(id).Split('\n'); Stat(p[0], p.Length > 1 ? p[1] : "", false); }
            content.Add(El.Div("an-gap")); Stat(T.S("ui_an_unique"), Num.Group(S.Unique), true); content.Add(El.Div("an-end"));
            void Stat(string name, string value, bool big) => content.Add(El.Div(big ? "an-stat big" : "an-stat", El.Txt(name, "an-name"), El.Txt(value, "an-value")));
        }
        public float ScrollShare => scroll.Max < 1 ? 1 : scroll.Position / scroll.Max;

        // ---- keys: up and down also scroll pages without a list
        public override void Nav(Vector2Int d) { int was = Index; bool list = Items.Count > 0; if (list) base.Nav(d); if (d.y != 0 && (!list || Index == was)) scroll.By(d.y * 150); }
        public void Scroll(float d) => scroll.By(d);
        public override void Tick(float dt)
        {
            if (S.Minute != minute) { minute = S.Minute; clock.Set(PhoneClock.Text(minute)); batt.Set(S.Battery + "%"); batt.Is("low", S.Battery <= 10); if (At == PhonePage.Home) bigClock?.Set(PhoneClock.Text(minute)); }
            net.Set(T.S(PhoneLine.Word(S.Signal))); if (writer != null) { blink = (blink + dt) % 1.06f; cursorOn = Calm || blink < .53f; ShowTyped(); }
            if (ringing != null && callTime != null && ringing.Talking && (int)ringing.Talks != callSecond) { callSecond = (int)ringing.Talks; callTime.Set($"{callSecond / 60}:{callSecond % 60:00}"); }
            if (At == PhonePage.Live) { if (S.Viewers != viewers) { viewers = S.Viewers; liveCount?.Set(S.Live ? T.S("ui_watching", Num.Group(viewers)) : T.S("ui_phone_offline")); } if (S.Chat.Version != chatVersion && S.Chat.History.Count > 0) { chatVersion = S.Chat.Version; bool end = scroll.AtEnd; var m = S.Chat.History[S.Chat.History.Count - 1]; if (lastChat != m) { lastChat = m; if (content.childCount > 0 && content[0].ClassListContains("ph-empty")) content.Clear(); content.Add(El.Txt(HudView.Line(m), "ph-chat")); if (content.childCount > ChatWindow.MaxHistory) content.RemoveAt(0); if (end) endIn = 2; } } }
            else if (S.Model.Version != modelVersion && writer == null || At == PhonePage.Messages && S.Answers.Version != answersVersion && draft == null && writer == null || (At == PhonePage.Tasks && !(ReferenceEquals(tasksRef, S.Tasks) && ReferenceEquals(listRef, S.List)))) Build();
            if (endIn > 0 && --endIn == 0) scroll.ToEnd(); if (shake >= 0) { shake += dt; dots.Move(Mathf.Sin(shake * 50) * 12 * Mathf.Max(0, 1 - shake * 2.6f), 0); if (shake > .75f) { shake = -1; Dots(null); } } scroll.Tick(dt);
        }
        ChatWindow.Row lastChat;
    }

    /// <summary>A found piece of paper, read at full size. Every note was written by a different person with a different pen.</summary>
    public sealed class NotesView : Page
    {
        public static int Number(string id) => NoteIds.Parse(id is "c4_01_note_01" ? "note_11" : id);
        static string LineOf(string id) { int n = Number(id); if (T.Has(id)) return id; string s = n == 11 ? "c4_01_note_01" : $"note_{n:00}"; return T.Has(s) ? s : id; }
        public static string TitleOf(string id) { int n = Number(id); return n > 0 && T.Has($"note_{n:00}_title") ? T.S($"note_{n:00}_title") : T.S("ui_note_paper"); }
        public NotesView(string id) : base("reader")
        {
            int n = Number(id); string kind = n switch { 1 => "walt", 2 => "echo", 3 => "scrap", 4 => "stock", 5 => "rules", 6 => "signin", 7 => "audience", 8 => "memo", 9 => "staff", 10 => "letter", _ => "scrap" }; string[] lines = T.S(LineOf(id)).Replace("\r", "").Split('\n');
            Add(El.Div("fill reader-dim")); var paper = El.Div("paper paper-" + kind).In(this); paper.Add(El.Div("fill paper-tex").Pic("ui_paper")); paper.Turn(n % 2 == 0 ? .8f : -1.1f); if (n is 1 or 3 or 11) paper.Add(El.Div("tape")); bool heading = n is 1 or 2 or 4 or 5 or 6 or 7 or 9;
            for (int i = 0; i < lines.Length; i++)
            {
                string s = lines[i]; bool head = heading && (i == 0 || n == 5 && i == 1); int aside = n == 5 ? s.IndexOf("</s>", StringComparison.Ordinal) : -1;
                if (aside > 0) { paper.Add(El.Div("row note-aside", El.Txt(s.Substring(0, aside + 4), "note-l"), El.Txt(s.Substring(aside + 4).Trim(), "note-hand"))); continue; }
                // line 8: "De", in the hand that wrote the Post-it at home, and then the paper is torn
                if (n == 6 && i == lines.Length - 1) { int sp = s.IndexOf(' '); paper.Add(El.Div("row note-aside", El.Txt(s.Substring(0, sp + 1), "note-l"), El.Txt(s.Substring(sp + 1), "note-mom"))); paper.Add(El.Div("tear").Pic("ui_paper_tear")); continue; }
                bool sign = s.StartsWith("\u2014", StringComparison.Ordinal); paper.Add(El.Txt(s, head ? "note-h" : sign ? "note-l note-sign" : "note-l"));
            }
            Button(El.Div("reader-close", El.Txt(T.S("ui_close"), "reader-close-t")).In(this), () => { Sound?.Invoke("paper_down"); Close(); });
        }
        public override void Submit() { Sound?.Invoke("paper_down"); Close(); }
        public override bool Cancel() { Submit(); return true; }
    }
}
