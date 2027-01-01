// Pages of lists: pause, settings, controls, difficulty, modes, two players. All of them are the menu of Danny's camcorder: dot letters, no boxes, the picture still running behind.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
namespace OneWatching.UI
{
    /// <summary>A titled list with a line of help at the bottom.</summary>
    public abstract class ListPage : Page
    {
        protected readonly VisualElement column, side; protected readonly Scroller list; protected readonly Label title, help;
        protected ListPage(string titleText, string cls = null) : base("cam-menu " + (cls ?? ""))
        {
            Add(El.Div("fill cam-dim")); column = El.Div("cam-column"); Add(column); column.Add(title = El.Txt(titleText, "osd cam-title")); column.Add(El.Div("cam-main", side = El.Div("cam-side"), list = new Scroller("cam-list"))); column.Add(help = El.Txt("", "cam-help")); column.Add(El.Div("cam-foot", foot[0], foot[1], foot[2])); Foot(); Sized(); side.Show(false);
        }
        protected Item Line(string text, Action a, string hint = null, string value = null, string cls = null) { var row = El.Div("cam-row " + (cls ?? ""), El.Div("cam-mark"), El.Txt(text, "osd cam-name"), value != null ? El.Txt(value, "osd cam-value") : null); list.Body.Add(row); return Button(row, a, hint); }
        protected void Note(string text, string cls = "cam-note") => list.Body.Add(El.Txt(text, cls));
        protected override void FocusChanged(Item it, bool pointer) { help.Set(it.Hint ?? ""); if (!pointer) list.Reveal(it.El); }
        readonly Label[] foot = { El.Txt("", "osd cam-foot-t"), El.Txt("", "osd cam-foot-t"), El.Txt("", "osd cam-foot-t") }; bool pad; float size;
        /// <summary>The size he has chosen for texts, for the two small ones of a menu: the help and the keys. The lines themselves are large already.</summary>
        static float TextSize => Mathf.Clamp(G.Settings?.Get(Cfg.UiScale, 1f) ?? 1f, .9f, 1.6f);
        void Sized() { size = TextSize; help.Font(Mathf.RoundToInt(25 * size)); help.style.height = Mathf.Round(84 * size); help.style.maxWidth = Mathf.Min(1500f, 1180 * size); foreach (var f in foot) f.Font(Mathf.RoundToInt(24 * size)); }
        /// <summary>How one moves here, for whatever is in his hands. The menu buttons are the same four whatever he has put on them for the game.</summary>
        void Foot() { pad = GameInput.UsingGamepad; string k = pad ? "ui_foot_pad_" : "ui_foot_"; foot[0].Set(T.S(k + "move")); foot[1].Set(T.S(k + "ok")); foot[2].Set(T.S(k + "back")); }
        public override void Tick(float dt) { list.Tick(dt); if (pad != GameInput.UsingGamepad) Foot(); if (size != TextSize) Sized(); }
    }

    public sealed class PausePage : ListPage
    {
        /// <param name="act">"resume","checkpoint","again","settings","menu"</param> <param name="timed">against the clock: whoever has lost a run wants the next one, not the menu, and nobody plans his way on a picture that stands still</param>
        public PausePage(bool online, bool timed, Action<string> act) : base("", timed ? "pause covers" : "pause")
        {
            title.Show(false); column.Insert(0, El.Div("row pause-head", Shapes.PauseBars("pause-bars"), El.Txt(T.S("ui_pause"), "osd pause-t")));
            Line(T.S("ui_pause_resume"), () => act("resume")); if (!online) Line(T.S("ui_pause_checkpoint"), () => act("checkpoint"), T.S("ui_pause_checkpoint_help")); if (timed) Line(T.S("sr_card_again"), () => act("again")); Line(T.S("ui_menu_settings"), () => act("settings")); Line(T.S("ui_pause_menu"), () => act("menu"), T.S(online ? "ui_pause_menu_help2" : "ui_pause_menu_help"));
            if (online) Note(T.S("ui_pause_online"));
        }
    }

    /// <summary>One question, two answers. The safe one has the focus.</summary>
    public sealed class AskPage : ListPage
    {
        public AskPage(string question, string yes, string no, Action onYes, string note = null) : base(question, "ask") { if (note != null) Note(note); Line(no, () => Close()); Line(yes, () => { Close(); onYes(); }); }
    }

    /// <summary>One thing he has to know, and nothing to decide.</summary>
    public sealed class TellPage : ListPage { public TellPage(string text) : base(text, "ask") { Line(T.S("ui_tell_ok"), () => Close()); } }

    /// <summary>Continue, after an ending: the chapters of this run by name, and nothing about what waits there.</summary>
    public sealed class AgainPage : ListPage
    {
        readonly VisualElement photo = El.Div("cam-photo"); readonly Dictionary<int, Texture2D> pictures = new(); readonly List<int> chapters = new();
        /// <param name="picture">what the night has taken of him in that chapter, or null</param>
        public AgainPage(IReadOnlyList<string> beats, Action<string> go, Func<int, Texture2D> picture = null) : base(T.S("ui_again_title"), "ask") { column.Add(photo); photo.Show(false); RegisterCallback<DetachFromPanelEvent>(_ => { foreach (var t in pictures.Values) if (t) UnityEngine.Object.Destroy(t); pictures.Clear(); }); foreach (var b in beats) { int n = Beats.Chapter(b); chapters.Add(n); if (picture != null && !pictures.ContainsKey(n)) pictures[n] = picture(n); } Note(T.S("ui_again_note")); foreach (var b in beats) { string id = b; int n = Beats.Chapter(b); Line(T.Or("story_ui_ch" + n, T.Or("sr_chapter_" + n, "")), () => go(id)); } Focus(Items.Count - 1, true); }
        protected override void FocusChanged(Item it, bool pointer) { base.FocusChanged(it, pointer); int i = Items.IndexOf(it); var t = i >= 0 && i < chapters.Count && pictures.TryGetValue(chapters[i], out var p) ? p : null; photo.Show(t); if (t) photo.style.backgroundImage = t; }
    }

    public sealed class DifficultyPage : ListPage
    {
        /// <param name="again">he has been through a whole night: the next one knows it, and he should</param>
        public DifficultyPage(bool overwrites, Difficulty last, Action<Difficulty> go, bool again = false) : base(T.S("ui_diff_title"), "diff")
        {
            if (again) Note(T.S("ui_diff_again"));
            for (int i = 0; i < 3; i++) { var d = (Difficulty)i; Line(T.S("diff_" + d.ToString().ToLowerInvariant()), () => go(d), T.S("diff_" + d.ToString().ToLowerInvariant() + "_desc") + (overwrites ? "\n" + T.S("ui_diff_overwrite") : "")); } Focus((int)last, true);
        }
    }

    public sealed class SettingsPage : ListPage
    {
        readonly Func<string, float> get; readonly Action<string, float> set; readonly Action<string> reset; readonly List<(Item item, Label tab)> tabs = new(); string group; readonly Func<IReadOnlyList<Vector2Int>> sizes; readonly bool canPreview; VisualElement preview;
        public static readonly string[] Tabs = { "access", "touch", "controls", "keys", "audio", "graphics", "display", "stream" }; readonly string[] own = Array.FindAll(Tabs, Useful);
        public SettingsPage(Func<string, float> get, Action<string, float> set, Action<string> reset, Func<IReadOnlyList<Vector2Int>> sizes, string first = "access") : base(T.S("ui_settings"), "settings")
        {
            this.get = get; this.set = set; this.reset = reset; this.sizes = sizes; side.Show(true); canPreview = true; Open(first);
        }
        public string Group => group;
        void Open(string g)
        {
            CancelBind(); group = g; ClearItems(); tabs.Clear(); side.Clear(); list.Body.Clear(); list.Reset(); preview = null; int mine = 0;
            foreach (var t in own) { string id = t; var l = El.Txt(T.S("ui_tab_" + t), t == g ? "osd cam-tab on" : "osd cam-tab"); var row = El.Div("cam-tabrow", l).In(side); var it = Button(row, () => { if (group != id) Open(id); }, T.S("ui_tab_" + t + "_help")); it.Group = "tab"; it.Muted = true; tabs.Add((it, l)); if (t == g) mine = Items.Count - 1; }
            if (g == "keys") Keys(); else Rows(g); Focus(mine, true);
        }
        /// <summary>Nobody reads about what his machine has not got.</summary>
        public static bool Useful(string tab) => tab switch { "touch" => UnityEngine.InputSystem.Touchscreen.current != null || Application.isMobilePlatform, "keys" => !Application.isMobilePlatform || UnityEngine.InputSystem.Gamepad.current != null, _ => true };
        void Rows(string g)
        {
            if (g == "access" && canPreview) { preview = El.Div("cam-preview").In(list.Body); Preview(); }
            foreach (var d in SettingText.Rows(g)) Row(d);
            if (g == "controls") { Note(T.S("ui_set_toggles"), "osd cam-sub"); foreach (var d in Cfg.All) if (SettingText.IsToggle(d.Key)) Row(d); }
            if (g == "access") Note(T.S("ui_set_local_note")); Line(T.S("ui_set_reset"), () => { reset(g); Open(g); }, T.S("ui_set_reset_help"), null, "cam-reset");
        }
        void Row(Cfg.Def d)
        {
            var value = El.Txt("", "osd cam-value"); var kind = SettingText.Of(d); var bar = kind == SettingText.Kind.Bar ? El.Div("cam-bar", El.Div("cam-bar-fill")) : null; bool tog = SettingText.IsToggle(d.Key);
            var row = El.Div("cam-row", El.Div("cam-mark"), El.Txt(T.S(tog ? "ui_" + d.Key : "ui_set_" + d.Key), "osd cam-name"), bar, value).In(list.Body);
            void Show() { float v = get(d.Key); value.Set(Text(d, v)); if (bar != null) bar[0].PctW(SettingText.Fill(d, v) * 100); }
            bool Change(int dir)
            {
                float v = get(d.Key); if (kind == SettingText.Kind.Resolution) { var s = SettingText.NextSize(sizes?.Invoke() ?? Array.Empty<Vector2Int>(), new Vector2Int((int)v, (int)get(Cfg.ResHeight)), dir); set(Cfg.ResWidth, s.x); set(Cfg.ResHeight, s.y); }
                else { float n = kind is SettingText.Kind.Switch or SettingText.Kind.Named ? SettingText.Cycle(d, v, dir) : SettingText.Step(d, v, dir); if (n == v) return true; if (d.Key == Cfg.StreamFilter && n < .5f && get(Cfg.StreamNames) > .5f) { Sound?.Invoke("ui_no"); base.help.Set(T.S("ui_stream_filter_locked")); return true; } set(d.Key, n); if (d.Key == Cfg.StreamNames && n > .5f) { set(Cfg.StreamFilter, 1f); Refresh?.Invoke(); } }
                Show(); if (d.Group == "access") Preview(); if (d.Key == Cfg.GfxPreset || d.Group == "graphics") Refresh?.Invoke(); return true;
            }
            Show(); Refresh += Show; string help = T.Or((tog ? "ui_" : "ui_set_") + d.Key + "_help", tog ? T.S("ui_toggle_help") : ""); var it = Add(new Item { El = row, Submit = () => Change(1), Adjust = Change, Hint = help });
            if (bar != null) { bar.pickingMode = PickingMode.Position; bool drag = false; void To(Vector2 local) { float w = bar.contentRect.width; if (w < 1) return; float v = SettingText.Step(d, Mathf.Lerp(d.Min, d.Max, Mathf.Clamp01(local.x / w)), 0); if (v != get(d.Key)) { set(d.Key, v); Show(); if (d.Group == "access") Preview(); } }
                bar.RegisterCallback<PointerDownEvent>(e => { drag = true; bar.CapturePointer(e.pointerId); To(e.localPosition); e.StopPropagation(); }); bar.RegisterCallback<PointerMoveEvent>(e => { if (drag) To(e.localPosition); }); bar.RegisterCallback<PointerUpEvent>(e => { drag = false; bar.ReleasePointer(e.pointerId); e.StopPropagation(); }); }
        }
        event Action Refresh;
        string Text(in Cfg.Def d, float v) => SettingText.Of(d) switch
        {
            SettingText.Kind.Switch => SettingText.IsToggle(d.Key) ? T.S(v > .5f ? "ui_toggle_toggle" : "ui_toggle_hold") : T.S(v > .5f ? "ui_on" : "ui_off"), SettingText.Kind.Named => T.S($"ui_opt_{d.Key}_{(v < 0 ? "custom" : Mathf.RoundToInt(v).ToString())}"),
            SettingText.Kind.Resolution => v <= 0 ? T.S("ui_opt_res_native") : $"{(int)v} x {(int)get(Cfg.ResHeight)}", _ => SettingText.Value(d, v, d.Key == Cfg.FpsCap ? T.S("ui_opt_nolimit") : d.Key == Cfg.StreamViewers ? T.S("ui_opt_auto") : d.Group is "access" or "graphics" or "stream" && d.Min == 0 ? T.S("ui_off") : null)
        };
        /// <summary>Subtitle and caption settings are shown on a real line, not described.</summary>
        void Preview() { if (preview == null) return; preview.Clear(); if (get(Cfg.Subtitles) > .5f) preview.Add(HudView.SubRow(T.S("who_mom"), T.S("ui_set_preview"), get(Cfg.SubtitleSpeakers) > .5f, get(Cfg.SubtitleSize), get(Cfg.SubtitleBack))); if (get(Cfg.Captions) > .5f) preview.Add(HudView.SubRow("", T.S("ui_set_preview_cap"), false, get(Cfg.SubtitleSize), get(Cfg.SubtitleBack))); }

        // ---- keys
        VisualElement waiting; void CancelBind() { if (waiting != null) { GameInput.CancelRebind(); waiting = null; } }
        void Keys()
        {
            var all = GameInput.Bindings(); var rows = new Dictionary<string, VisualElement>();
            list.Body.Add(El.Div("cam-row head", El.Div("cam-mark"), El.Txt("", "osd cam-name"), El.Txt(T.S("ui_keys_keyboard"), "osd cam-bindhead"), El.Txt(T.S("ui_keys_pad"), "osd cam-bindhead")));
            foreach (var b in all)
            {
                bool second = b.Slot.EndsWith("2", StringComparison.Ordinal); string part = b.Action == GameAction.Move && !b.Pad ? "_" + b.Slot.TrimEnd('2') : ""; string key = b.Action + part; if (second) continue; // the second key stays as a silent alternative
                if (!rows.TryGetValue(key, out var row)) { rows[key] = row = El.Div("cam-row", El.Div("cam-mark"), El.Txt(T.S("ui_act_" + b.Action.ToString().ToLowerInvariant() + part), "osd cam-name"), El.Div("cam-bind none"), El.Div("cam-bind none")); list.Body.Add(row); }
                var label = El.Txt(b.Label, "osd cam-bind-t"); var cell = El.Div(b.Changed ? "cam-bind changed" : "cam-bind", label); int at = b.Pad ? 3 : 2; row.RemoveAt(at); row.Insert(at, cell); if (b.Pad && (b.Action == GameAction.Move || b.Action == GameAction.Look) || b.Action == GameAction.Look) { cell.Is("fixed", true); continue; }
                var bind = b; Button(cell, () => { if (GameInput.Rebinding) return; waiting = cell; cell.Is("wait", true); label.Set("..."); help.Set(T.S(bind.Pad ? "ui_keys_press_pad" : "ui_keys_press")); GameInput.Rebind(bind.Action, bind.Slot, _ => { waiting = null; if (IsOpen && group == "keys") { int i = Index; float y = list.Position; Open("keys"); Focus(i, true); list.By(y); } }); }, T.S("ui_keys_help"));
            }
            Line(T.S("ui_set_reset"), () => { GameInput.ResetBindings(); Open("keys"); }, T.S("ui_keys_reset_help"), null, "cam-reset");
        }
        public bool Busy => waiting != null;
        public override void Nav(Vector2Int d)
        {
            if (Busy) return; if (Current?.Group == "tab") { int t = tabs.FindIndex(x => x.item == Current); if (d.y != 0) { Open(own[(t + d.y + own.Length) % own.Length]); Sound?.Invoke("ui_move"); } else if (d.x > 0) Focus(tabs.Count); return; }
            if (group == "keys" && d.x < 0) { int was = Index; base.Nav(d); if (Index == was || Current.Group == "tab") Focus(Array.IndexOf(own, group)); return; }
            int at = Index; base.Nav(d); if (Current?.Group == "tab" && Index != at) Focus(d.y > 0 ? tabs.Count : Items.Count - 1);
        }
        public override void Submit() { if (Busy) return; if (Current?.Group == "tab") { Sound?.Invoke("ui_ok"); Focus(tabs.Count); return; } base.Submit(); }
        public override bool Cancel() { if (Busy) { CancelBind(); return true; } if (Current != null && Current.Group != "tab" && !GameInput.UsingTouch) { Sound?.Invoke("ui_back"); Focus(Array.IndexOf(own, group), true); return true; } return base.Cancel(); }
        /// <summary>Shoulder buttons.</summary>
        public void Turn(int dir) { if (Busy) return; int t = Array.IndexOf(own, group); Open(own[(t + dir + own.Length) % own.Length]); Sound?.Invoke("ui_move"); }
    }

    /// <summary>Types text with a keyboard or, on a gamepad, picks letters from a grid.</summary>
    public sealed class EntryPage : ListPage
    {
        string text; readonly string allowed; readonly int max; readonly bool upper; readonly Label shown; readonly Action<string> done; readonly int min; float t; readonly Curtain curtain; readonly bool secret;
        public EntryPage(string titleText, string note, string allowed, int min, int max, bool upper, string start, Action<string> done, bool secret = false) : base(titleText, "entry")
        {
            this.secret = secret; curtain = new Curtain(() => this.secret);
            this.allowed = allowed; this.max = max; this.min = min; this.upper = upper; this.done = done; text = start ?? ""; list.Body.Add(shown = El.Txt("", "osd entry-text")); Note(note); var grid = El.Div("entry-grid").In(list.Body);
            foreach (char c in allowed) { char k = c; Button(El.Div("entry-key", El.Txt(c.ToString(), "osd entry-key-t")).In(grid), () => Typed(k)); }
            Button(El.Div("entry-key wide", El.Txt(T.S("ui_phone_delete"), "osd entry-key-t")).In(grid), () => Typed('\b')); Line(T.S("ui_entry_ok"), Ok); if (secret) Line(T.S("ui_coop_show"), () => { curtain.Open(); Draw(); }); Draw();
        }
        void Ok() { if (text.Length < min) { Sound?.Invoke("ui_no"); return; } var v = text; Close(); done(v); }
        public void Fill(string s) { text = ""; if (s != null) foreach (char c in s.Trim()) text = TextEntry.Type(text, c, allowed, max, upper); Draw(); }
        public override void Typed(char c) { if (c == '\n') { Ok(); return; } var n = TextEntry.Type(text, c, allowed, max, upper); if (n == text) return; text = n; Sound?.Invoke("ui_key"); Draw(); }
        bool caret; void Draw() => shown.Set((curtain.Drawn ? new string('\u2022', text.Length) : text) + (caret && text.Length < max ? "_" : " "));
        public override void Tick(float dt) { base.Tick(dt); if (curtain.Tick(dt)) Draw(); t += dt; bool c = t % 1f < .55f; if (c != caret) { caret = c; Draw(); } }
    }

    public sealed class ModesPage : ListPage
    {
        public ModesPage(Func<string, string> best, Action<string> act) : base(T.S("ui_menu_modes"), "modes")
        {
            foreach (var id in new[] { "story", "coop", "speedrun", "streamer", "credits" }) { string k = id; Line(T.S("ui_mode_" + id), () => act(k), T.S("ui_mode_" + id + "_help"), best(id)); }
        }
    }

    /// <summary>What is private stands behind dots, and comes out for ten seconds when somebody asks for it: the safe way is the one that needs no thought.</summary>
    public sealed class Curtain
    {
        public const float Seconds = 10f; public const string Dots = "\u2022\u2022\u2022\u2022 \u2022\u2022\u2022\u2022"; readonly Func<bool> safe; float open; public Curtain(Func<bool> safe) { this.safe = safe; } public bool Drawn => safe() && open <= 0f; public void Open() => open = Seconds;
        public string Of(string secret) => string.IsNullOrEmpty(secret) ? secret : Drawn ? Dots : secret;
        /// <summary>True in the frame in which it falls shut again.</summary>
        public bool Tick(float dt) { if (open <= 0f) return false; open -= dt; return open <= 0f; }
    }

    public sealed class StreamerPage : ListPage
    {
        Label status; readonly Func<string> read, channel, pictures; readonly Func<bool> connected; readonly Action<string> act; readonly Func<string, float> get; readonly Action<string, float> set; readonly Curtain own, folder; bool was;
        /// <param name="act">"channel", "on", "off", "forget", "settings"</param>
        public StreamerPage(Func<string> channel, Func<bool> connected, Func<string> statusText, Func<string> pictures, Func<string, float> get, Action<string, float> set, Action<string> act) : base(T.S("ui_mode_streamer"), "streamer")
        {
            this.channel = channel; this.connected = connected; read = statusText; this.pictures = pictures; this.get = get; this.set = set; this.act = act; own = new Curtain(() => get(Cfg.StreamSafe) > .5f); folder = new Curtain(() => true); Build();
        }
        void Switch(string key, string text, string help, string on = "ui_on", string off = "ui_off")
        {
            void Flip() { bool now = get(key) <= .5f; set(key, now ? 1f : 0f); if (key == Cfg.StreamNames && now) set(Cfg.StreamFilter, 1f); Build(); } // names never come without the filter
            var it = Line(T.S(text), Flip, help == null ? null : T.S(help), T.S(get(key) > .5f ? on : off)); it.Adjust = _ => { Flip(); return true; };
        }
        public void Build()
        {
            int keep = Mathf.Max(0, Index); ClearItems(); list.Body.Clear(); was = connected(); string c = channel(); bool has = !string.IsNullOrEmpty(c);
            Line(T.S("ui_stream_channel"), () => act("channel"), T.S("ui_stream_channel_help"), has ? own.Of(c) : T.S("ui_stream_nochannel")); if (has && own.Drawn) Line(T.S("ui_coop_show"), () => { own.Open(); Build(); });
            if (was) Line(T.S("ui_stream_off"), () => act("off")); else if (has) Line(T.S("ui_stream_on"), () => act("on"), T.S("ui_stream_on_help")); if (has) Line(T.S("ui_stream_forget"), () => act("forget"), T.S("ui_stream_forget_help")); list.Body.Add(status = El.Txt(read() ?? "", "cam-note"));
            Switch(Cfg.StreamShow, "ui_stream_show", "ui_stream_show_help"); float fed = get(Cfg.StreamFeed); void Feed(int d) { set(Cfg.StreamFeed, Mathf.Clamp01(Mathf.Round(fed * 4f + d) / 4f)); Build(); }
            var feed = Line(T.S("ui_set_stream_feed"), () => { if (fed >= 1f) set(Cfg.StreamFeed, 0f); else Feed(1); Build(); }, T.S("ui_set_stream_feed_help"), Mathf.RoundToInt(fed * 100f) + "%"); feed.Adjust = d => { Feed(d); return true; };
            Switch(Cfg.StreamVotes, "ui_set_stream_votes", "ui_set_stream_votes_help"); Switch(Cfg.StreamNames, "ui_set_stream_names", "ui_set_stream_names_help"); Switch(Cfg.BloodReduced, "ui_stream_blood", "ui_set_blood_reduced_help", "ui_stream_blood_reduced", "ui_stream_blood_full"); Line(T.S("ui_stream_settings"), () => act("settings"), T.S("ui_tab_stream_help"));
            Line(T.S("ui_stream_pictures"), () => { folder.Open(); Build(); }, T.S("ui_stream_pictures_help"), folder.Drawn ? T.S("ui_coop_show") : null); if (!folder.Drawn) Note(pictures());
            foreach (var n in new[] { "1", "4", "2", "3" }) Note(T.S("ui_stream_note_" + n)); Note(T.S("ui_stream_quiet")); Note(T.S("tw_privacy")); Focus(Mathf.Clamp(keep, 0, Items.Count - 1), true);
        }
        public override void Tick(float dt) { base.Tick(dt); bool shut = own.Tick(dt) | folder.Tick(dt); if (shut || connected() != was) Build(); status.Set(read() ?? ""); }
    }

    /// <summary>Two players: who are you, open a room, or type a code. The code stands behind dots until it is asked for: it is the way to this computer.</summary>
    public sealed class LobbyPage : ListPage
    {
        public struct Info { public string Code, Error, Address; /** the honest sentence about this line, or null */ public string Line; public bool Hosting, Joining, Partner, CanContinue, Available, Safe, AsksRouter, Talking, TwoNights; public CoopRole Role; public IReadOnlyList<LanGame> Found; }
        readonly Func<Info> info; readonly Action<string> act; string key = ""; readonly Curtain code;
        public LobbyPage(Func<Info> info, Action<string> act) : base(T.S("ui_mode_coop"), "lobby") { this.info = info; this.act = act; code = new Curtain(() => info().Safe); Build(info()); }
        string KeyOf(in Info i) { string s = code.Drawn + i.Code + "|" + i.Error + "|" + i.Hosting + i.Joining + i.Partner + i.Role + i.CanContinue + i.Line + i.AsksRouter + i.Talking + i.TwoNights; if (i.Found != null) foreach (var g in i.Found) s += g.Code + g.Address + g.Full; return s; }
        void Build(in Info i)
        {
            key = KeyOf(i); int keep = Index; ClearItems(); list.Body.Clear();
            if (!i.Available) { Note(T.S("ui_coop_missing")); Line(T.S("ui_back"), () => Close()); FocusFirst(); return; }
            if (i.Joining) { Note(T.S("ui_coop_joining")); Line(T.S("ui_cancel"), () => act("leave")); }
            else if (i.Hosting)
            {
                list.Body.Add(El.Div("lobby-code", El.Txt(string.IsNullOrEmpty(i.Code) ? T.S("ui_coop_opening") : code.Of(i.Code), "osd lobby-code-t"))); Note(T.S(i.Partner ? "ui_coop_here" : "ui_coop_waiting")); if (!string.IsNullOrEmpty(i.Address) && !code.Drawn) Note(T.S("ui_coop_lan", i.Address));
                if (!i.Partner && i.Line != null) Note(i.Line);
                if (i.Partner) { if (i.TwoNights) { Note(T.S("co_two_nights")); Line(T.S("co_go_on"), () => act("continue")); } if (i.CanContinue) Line(T.S("ui_menu_continue"), () => act("own")); Line(T.S("ui_coop_start"), () => act("start"), T.S("ui_coop_start_help")); } else if (!string.IsNullOrEmpty(i.Code)) { Line(T.S("ui_coop_copy"), () => act("copy"), T.S("ui_coop_copy_help")); if (code.Drawn) Line(T.S("ui_coop_show"), () => { code.Open(); Build(this.info()); }, T.S("ui_coop_show_help")); }
                if (!i.Partner) Line(T.S("ui_coop_line_port"), () => act("port"), T.S("ui_coop_line_port_help"), T.S(i.AsksRouter ? "ui_on" : "ui_off"));
                Line(T.S("ui_coop_voice"), () => act("voice"), T.S("ui_coop_voice_help"), T.S(i.Talking ? "ui_on" : "ui_off"));
                Line(T.S("ui_coop_role"), () => act("role"), T.S("ui_coop_role_help"), T.S(i.Role == CoopRole.Danny ? "who_danny" : "who_zoe")); Line(T.S("ui_coop_close"), () => act("leave"));
            }
            else if (i.Partner) { Note(T.S("ui_coop_guest")); Line(T.S("ui_coop_voice"), () => act("voice"), T.S("ui_coop_voice_help"), T.S(i.Talking ? "ui_on" : "ui_off")); Line(T.S("ui_coop_leave"), () => act("leave")); }
            else
            {
                Line(T.S("ui_coop_host"), () => act("host"), T.S("ui_coop_host_help")); Line(T.S("ui_coop_join"), () => act("join"), T.S("ui_coop_join_help")); Line(T.S("ui_coop_address"), () => act("address"), T.S("ui_coop_address_help"));
                Line(T.S("ui_coop_role"), () => act("role"), T.S("ui_coop_role_help"), T.S(i.Role == CoopRole.Danny ? "who_danny" : "who_zoe"));
                if (i.Found != null && i.Found.Count > 0) { Note(T.S("ui_coop_near"), "osd cam-sub"); foreach (var g in i.Found) { string a = g.Address; var it = Line(T.S("ui_coop_found"), () => act("lan:" + a), T.S(g.SameVersion ? "ui_coop_near_help" : "ui_coop_version"), g.Full ? T.S("ui_coop_full") : T.S(g.HostRole == CoopRole.Danny ? "who_danny" : "who_zoe")); it.Enabled = g.SameVersion && !g.Full; it.El.Is("disabled", !it.Enabled); } }
            }
            if (!string.IsNullOrEmpty(i.Error)) Note(i.Error, "cam-note bad"); Focus(Mathf.Clamp(keep, 0, Items.Count - 1), true);
        }
        public override void Tick(float dt) { base.Tick(dt); code.Tick(dt); var i = info(); if (KeyOf(i) != key) Build(i); }
    }

    /// <summary>Before the first start: what is in the game, that nobody can be understood by ear, and the switches one may want right away.</summary>
    public sealed class WarningPage : Page
    {
        public override bool Pointer => true;
        public WarningPage(Func<string, bool> on, Action<string, bool> set) : base("warning")
        {
            var c = El.Div("warning-col").In(this); c.Add(El.Txt(T.S("ui_warn_title"), "sign warning-h")); foreach (var i in new[] { "ui_warn_1", "content_notice", "ui_warn_3", "ui_warn_voices" }) c.Add(El.Txt(T.S(i), "warning-t"));
            foreach (var (key, line) in new[] { (Cfg.ReduceFlicker, "ui_set_reduce_flicker"), (Cfg.BloodReduced, "ui_set_blood_reduced"), (Cfg.ReduceSensitive, "ui_set_reduce_sensitive"), (Cfg.SubtitleTime, "ui_warn_longer"), (Cfg.Captions, "ui_set_captions") }) { string k = key; var v = El.Txt("", "warning-v"); void Show() => v.Set(T.S(on(k) ? "ui_on" : "ui_off")); Show(); bool Flip(int _) { set(k, !on(k)); Show(); return true; } Add(new Item { El = El.Div("warning-row", El.Txt(T.S(line), "warning-n"), v).In(c), Submit = () => Flip(1), Adjust = Flip }); }
            Button(El.Div("warning-row go", El.Txt(T.S("ui_warn_go"), "warning-n")).In(c), () => Close()); c.Add(El.Txt(T.S("ui_warn_later"), "warning-s"));
        }
        public override void Shown() => Focus(Items.Count - 1, true);
        public override bool Cancel() => false;
    }
}
