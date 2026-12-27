// The shop window menu, the death thumbnail, endings, credits and the two pages the player works with.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
namespace OneWatching.UI
{
    /// <summary>The number in the corner. It is there from the first second to the last menu and never moves, blinks or explains itself.</summary>
    public sealed class Counter : VisualElement
    {
        readonly Label n, w; int shown = int.MinValue; float size = 1, want = 1;
        public Counter() { this.Cls("counter"); pickingMode = PickingMode.Ignore; Add(n = El.Txt("", "sign counter-n")); Add(w = El.Txt(T.S("ui_watching", "").Trim(), "sign counter-w")); }
        public void Set(int v) { if (v == shown) return; shown = v; n.Set(Num.Group(v)); }
        public int Value => shown;
        /// <summary>In the menu the counter is the title of the game: the same words, larger.</summary>
        public void Big(bool on, bool now) { want = on ? 2.35f : 1f; if (now) { size = want; Apply(); } }
        public void Tick(float dt) { if (size == want) return; size = Mathf.Abs(want - size) < .004f ? want : Mathf.Lerp(size, want, 1 - Mathf.Exp(-dt * 5f)); Apply(); }
        void Apply() { n.Font(40 * size); w.Font(40 * size); this.At(Mathf.Lerp(48, 72, (size - 1) / 1.35f), Mathf.Lerp(30, 40, (size - 1) / 1.35f)); }
    }

    public sealed class MainMenu : Page
    {
        // measured in the render: plinth centres in reference pixels from the middle of the picture, and the width of one cut-out column
        public static readonly float[] X = { -688.9f, -506.7f, -302.2f, -111.1f, 93.3f, 282.2f, 488.9f, 684.4f }; public const float ColumnW = 240, PictureW = 2520, CardY = 792; static readonly float[] cardTurn = { -1.2f, .7f, 1.6f, -.6f, .4f, -1.5f, .9f, -.4f };
        public static readonly string[] Ids = { "continue", "new", "coop", "modes", "settings", "wipe", "quit", "eight" };
        readonly VisualElement stage, ghost, dark; readonly VisualElement[] emptyOn = new VisualElement[8], figureOff = new VisualElement[8], figureOn = new VisualElement[8], cards = new VisualElement[8]; readonly VisualElement back, face; readonly float[] lamp = new float[8], lampAge = new float[8]; readonly Action<string> act; public bool Calm; float idle; readonly bool canContinue;
        /// <param name="starts">how often the game has been started since there is tape on the red light</param>
        public MainMenu(MenuTraces traces, int starts, bool canContinue, string continueNote, Action<string> act, Texture2D photo = null) : base("menu")
        {
            this.act = act; this.canContinue = canContinue; Add(stage = El.Div("menu-stage")); stage.Add(El.Div("menu-picture").Pic("menu_window"));
            VisualElement Col(int i, string kind) => El.Div("menu-col").Pic($"menu_col_{i + 1}_{kind}").At(PictureW / 2 + X[i] - ColumnW / 2, 0).Op(0).In(stage);
            for (int i = 0; i < 8; i++) { emptyOn[i] = Col(i, "empty_on"); string how = i == 7 ? null : traces.Figure(i + 1) switch { 1 => "stand", 2 => "sit", _ => null }; if (how == null || !AssetCatalog.Has<Texture2D>($"menu_col_{i + 1}_{how}_off")) continue; figureOff[i] = Col(i, how + "_off").Op(1); figureOn[i] = Col(i, how + "_on"); }
            back = Col(7, "danny_back"); face = Col(7, "danny_front"); stage.Add(ghost = El.Div("menu-ghost").Pic("ui_reflection").Op(0));
            if (traces.Has(MenuTraces.RaisedHand)) { for (int k = 0; AssetCatalog.Has<Texture2D>($"menu_col_8_hand_{k}"); k++) hands.Add(Col(7, "hand_" + k)); if (hands.Count < 2) { hands.Clear(); hands.Add(face); hands.Add(back); } hand = 0; }
            Add(marks = El.Div("fill")); marks.Add(light = new RecLight(traces.Has(MenuTraces.BlackTape) ? MenuTraces.Peel(starts) : null)); if (traces.Has(MenuTraces.DoorHandle)) { var h = TraceArt.Handle(null); h.style.position = Position.Absolute; h.style.right = 0; h.style.top = 330; marks.Add(h.Size(168, 430)); marks.Add(unsent = new UnsentBox()); }
            if (traces.Has(MenuTraces.RedCircle)) { var ring = TraceArt.Ring(null); ring.style.position = Position.Absolute; stage.Add(ring.At(PictureW / 2 + 30 - 195, 90).Size(390, 440)); circle = ring; } // around the face in the reflection
            for (int i = 0; i < 8; i++)
            {
                int n = i; string id = Ids[i]; bool can = id != "continue" || canContinue; var card = cards[i] = El.Div(id == "eight" ? "card blank" : can ? "card" : "card spent", El.Div("card-face", id == "eight" ? null : El.Txt(T.S(id == "wipe" ? "menu_wipe" : "ui_menu_" + id), "sign card-t"), id == "continue" && can && continueNote != null ? El.Txt(continueNote, "card-s") : null)).At(PictureW / 2 + X[i] - 86, CardY).Turn(cardTurn[i]).In(stage);
                var it = Button(card, () => Pick(n)); it.Enabled = can; it.Muted = id == "eight"; var hot = El.Div("menu-hot").At(PictureW / 2 + X[i] - 84, 330).In(stage); hot.pickingMode = PickingMode.Position; hot.RegisterCallback<PointerEnterEvent>(_ => { if (it.Enabled) Focus(n); }); hot.RegisterCallback<PointerUpEvent>(e => { if (e.button == 0 && it.Enabled) { Focus(n); Submit(); } });
            }
            if (photo) { var print = El.Div("card-photo"); print.style.backgroundImage = photo; cards[0].Add(print); RegisterCallback<DetachFromPanelEvent>(_ => UnityEngine.Object.Destroy(photo)); } // the last picture somebody took of him
            darkA = (Dark = traces.Has(MenuTraces.DoorHandle)) ? 1 : 0; Add(dark = El.Div("fill menu-dark").Op(Dark ? 1 : 0)); dark.Show(Dark); RegisterCallback<GeometryChangedEvent>(_ => Fit()); RegisterCallback<PointerMoveEvent>(_ => idle = 0);
        }
        void Fit() { float w = contentRect.width, k = Mathf.Min(1, w / 1600f); stage.Zoom(k); stage.At((w - PictureW) / 2, 0); }
        public override void Shown() => Focus(canContinue ? 0 : 1, true);
        // ---- what is left of other nights
        readonly VisualElement marks, circle; readonly RecLight light; readonly UnsentBox unsent; readonly List<VisualElement> hands = new(); int hand = -1; float darkA; /** still too dark to choose anything: the first click only wakes the picture */ bool Asleep => Dark || darkA > .4f;
        /// <summary>Black until somebody touches something.</summary>
        public bool Dark { get; private set; } public void Wake() => Dark = false;
        /// <summary>Nobody is looking: the figure on eight is not quite the same afterwards.</summary>
        public void LookedAway() { if (hand >= 0 && wipe < 0) hand = MenuTraces.Elsewhere(hand, hands.Count, UnityEngine.Random.Range(0, 1 << 20)); }

        void Pick(int i) { idle = 0; if (wipe >= 0 || Asleep) return; if (Ids[i] == "eight") { lampAge[7] = 0; Sound?.Invoke("menu_clap"); return; } act(Ids[i]); }
        protected override void FocusChanged(Item it, bool pointer) { idle = 0; lampAge[Index] = 0; }
        public override bool Cancel() => false;

        // ---- "Wipe My Memory": the lamps go one by one, the objects are gone, and somebody is standing on eight
        float wipe = -1; bool wiped; int said; Action onWipe, onDone; Action<string> say; public bool Wiping => wipe >= 0;
        public void Wipe(Action erase, Action<string> sayLine, Action done) { wipe = 0; wiped = false; said = 0; onWipe = erase; say = sayLine; onDone = done; foreach (var c in cards) c.Op(0); }
        const float Row = .42f;
        void TickWipe(float dt)
        {
            float was = wipe; wipe += dt; for (int i = 0; i < 8; i++) { float at = .5f + i * Row; if (was < at && wipe >= at) Sound?.Invoke("lamp_off"); lamp[i] = wipe < at ? 1 : 0; } float t = wipe - (.5f + 8 * Row);
            if (t >= .5f && !wiped) { wiped = true; hand = -1; marks.Show(false); circle?.Show(false); onWipe?.Invoke(); }
            float show = t < 2f ? 0 : 1; bool turned = t > 4.9f, blink = !Calm && (t > 4.55f && t < 4.62f || t > 4.7f && t < 4.9f) || Calm && t > 4.4f && t < 5.2f; if (was - (.5f + 8 * Row) < 2f && t >= 2f) Sound?.Invoke("lamp_on");
            lamp[7] = 0; back.Op(show * (turned || blink ? 0 : 1)); face.Op(show * (turned && !blink && t < 9.4f ? 1 : 0)); if (t > 5.9f && said == 0) { said = 1; say?.Invoke("menu_danny_01"); } if (t > 9.4f && said == 1) { said = 2; Sound?.Invoke("lamp_off"); }
            if (t > 11f) { wipe = -1; face.Op(0); foreach (var c in cards) c.Op(1); var d = onDone; onDone = null; d?.Invoke(); }
        }
        public override void Tick(float dt)
        {
            idle += dt; if (wipe >= 0) TickWipe(dt); light.Tick(dt, Calm); unsent?.Tick(dt); if (!Dark && darkA > 0) { darkA = Mathf.MoveTowards(darkA, 0, dt / 1.4f); dark.Op(darkA); if (darkA <= 0) dark.Show(false); }
            for (int i = 0; i < hands.Count && wipe < 0; i++) hands[i].Op(i == hand ? 1 : 0);
            for (int i = 0; i < 8; i++)
            {
                if (wipe < 0) { bool on = i == Index; lampAge[i] += dt; float want = on ? 1 : 0; lamp[i] = Mathf.MoveTowards(lamp[i], want, dt * (on ? 9f : 3.2f)); }
                float a = lamp[i]; if (!Calm && wipe < 0 && i == Index && lampAge[i] is > .07f and < .12f or > .2f and < .23f) a *= .25f; emptyOn[i].Op(figureOn[i] != null ? 0 : a); figureOn[i]?.Op(a);
            }
            // leave the menu alone long enough and somebody tall looks at the window from behind you
            float g = idle < 45 ? 0 : Mathf.Clamp01((idle - 45) / 14f); ghost.Op(wipe >= 0 ? 0 : g * .16f); ghost.Zoom(1 + .05f * g);
        }
        public override void Nav(Vector2Int d) { idle = 0; if (wipe >= 0 || Asleep) return; int i = Index, s = d.x != 0 ? d.x : d.y; if (s == 0) return; for (int k = 0; k < 8; k++) { i = (i + s + 8) % 8; if (Items[i].Enabled) { Focus(i); return; } } }
        public override void Submit() { if (wipe < 0 && !Asleep) base.Submit(); }
    }

    /// <summary>The picture itself, 1280 x 720. Drawn into its own texture so that it can be saved.</summary>
    public sealed class ThumbView : VisualElement
    {
        static readonly Color[] loud = { Pal.C(0xffe600), Pal.C(0xff2f2f), Pal.C(0x35e0ff) };
        public ThumbView(ThumbLayout L, Texture photo, string streamer)
        {
            this.Cls("thumb"); if (L.Border) this.Cls("bordered"); var p = El.Div("thumb-photo").At(L.PhotoOffset.x, L.PhotoOffset.y).Size(ThumbLayout.W * L.Zoom, ThumbLayout.H * L.Zoom).In(this); if (photo != null) p.Pic(photo); Add(Shapes.ThumbMarks("fill", L)); var box = El.Div("thumb-title").In(this).Turn(L.TitleAngle); box.style.transformOrigin = new TransformOrigin(L.TitleRect.center.x, L.TitleRect.center.y, 0);
            foreach (var l in L.Lines)
            {
                string s = El.Safe(l.Text); if (l.Accent >= 0) s = El.Safe(l.Text.Substring(0, l.Accent)) + $"<color={El.Hex(loud[L.AccentColor])}>" + El.Safe(l.Text.Substring(l.Accent, l.AccentLength)) + "</color>" + El.Safe(l.Text.Substring(l.Accent + l.AccentLength));
                // two copies: the dark one is thick and a little lower, which is how the outline of a real editor looks
                foreach (var under in new[] { true, false }) { var t = El.Txt(under ? El.Safe(l.Text) : s, (L.Wide ? "thumb-wide" : "thumb-tall") + (under ? " under" : "")).Font(L.FontSize); t.At(l.Box.x - 60, l.Box.y - 60 + (under ? L.FontSize * .035f : 0)).Size(l.Box.width + 120, l.Box.height + 120); if (under) t.style.unityTextOutlineWidth = L.FontSize * .085f; box.Add(t); }
            }
            if (streamer != null) Add(El.Div(L.TitleRect.xMin < 340 && L.TitleRect.yMax > 590 ? "thumb-credit high" : "thumb-credit", El.Txt(El.Safe(streamer), "thumb-credit-t"))); Add(El.Div("thumb-time", El.Txt(L.Duration, "thumb-time-t")));
        }
    }

    public sealed class DeathPage : Page
    {
        public Action Save; float t; readonly float auto; bool done; readonly Label saveLabel;
        public DeathPage(Texture picture, string title, string looked, float autoAfter) : base("death")
        {
            auto = autoAfter; var c = El.Div("death-col").In(this); c.Add(El.Div("death-pic").Pic(picture)); c.Add(El.Div("row death-meta", El.Div("death-face", El.Txt("D", "death-face-n")), El.Div("grow", El.Txt(El.Safe(title), "death-title"), El.Txt(T.S("ui_death_meta"), "death-sub")))); if (looked != null) c.Add(El.Txt(looked, "death-looked"));
            var row = El.Div("row death-buttons").In(c); Button(El.Div("death-b", El.Txt(T.S("ui_death_again"), "death-b-t")).In(row), End); Button(El.Div("death-b", saveLabel = El.Txt(T.S("death_save"), "death-b-t")).In(row), () => Save?.Invoke());
        }
        public void Saved(string text) => saveLabel.Set(text);
        void End() { if (done) return; done = true; Close(); }
        public override bool Cancel() { End(); return true; } public override void Typed(char c) { if (Index == 0) End(); }
        public override void Tick(float dt) { t += dt; if (Index == 0 && t > auto) End(); }
    }

    /// <summary>Rolling credits. Text comes in blocks: first line small, the rest large.</summary>
    public sealed class CreditsRoll : VisualElement
    {
        readonly VisualElement body; float y; readonly float speed; public bool Loop, Finished; float h = 1080, hold = 2f; VisualElement stands; public CreditsRoll(IEnumerable<string> blocks, float speed, string cls = null) { this.speed = speed; this.Cls("roll"); this.Cls(cls); Add(body = El.Div("roll-body")); Fill(blocks); }
        public void Fill(IEnumerable<string> blocks) { body.Clear(); foreach (var b in blocks) { var l = b.Split('\n'); var e = El.Div("roll-block").In(body); if (l.Length == 1) { e.Add(El.Txt(l[0], "sign roll-head")); continue; } e.Add(El.Txt(l[0], "roll-role")); for (int i = 1; i < l.Length; i++) e.Add(El.Txt(l[i], "sign roll-name")); } }
        /// <summary>The roll stops for two seconds when this block is in the middle, whether anything stands there or not.</summary>
        public CreditsRoll StandAt(int block) { stands = block >= 0 && block < body.childCount ? body[block] : null; return this; }
        public void Tick(float dt) { h = contentRect.height > 1 ? contentRect.height : h; if (stands != null && hold > 0 && stands.layout.height > 1 && h - y + stands.layout.center.y <= h / 2) { hold -= dt; return; } y += dt * speed; float max = body.layout.height + h; if (y > max && body.layout.height > 1) { if (Loop) y = 0; else Finished = true; } body.Move(0, h - y); }
    }

    /// <summary>After an ending, and from the menu: the names on black, or over the last picture.</summary>
    public sealed class CreditsPage : Page
    {
        readonly CreditsRoll roll; float t; readonly bool ending; public override bool Pointer => false; public bool OfEnding => ending;
        public CreditsPage(IEnumerable<string> blocks, int stands = -1, bool ending = false, Texture behind = null) : base("credits") { this.ending = ending; if (behind != null) Add(El.Div("fill").Pic(behind).Op(.4f)); Add(roll = new CreditsRoll(blocks, ending ? 62 : 74).StandAt(stands)); if (ending) Add(El.Txt(T.S("ui_ending_skip"), "osd ending-skip")); }
        public override void Submit() { if (!ending || t > 2f) Close(); } public override void Nav(Vector2Int d) { if (!ending) roll.Tick(d.y * .5f); } public override void Tick(float dt) { t += dt; roll.Tick(dt); if (roll.Finished) Close(); }
    }

    /// <summary>The very last thing: black, one click, and the number is one higher. Nothing ends it early.</summary>
    public sealed class ViewsPage : Page
    {
        readonly Label n; readonly int views; float t; int step; public override bool Pointer => false; public override bool Cancel() => true; public override void Submit() { }
        public ViewsPage(int views) : base("credits") { this.views = views; Add(n = El.Txt("", "ch-an-v").Font(40).Ink(Color.white)); n.style.position = Position.Absolute; n.style.left = n.style.right = 0; n.style.top = Length.Percent(47); n.style.unityTextAlign = TextAnchor.MiddleCenter; }
        public override void Tick(float dt) { t += dt; if (step == 0 && t > .8f) { step = 1; n.Set(Text(views - 1)); } if (step == 1 && t > 2.2f) { step = 2; Sound?.Invoke("mouse_click"); n.Set(Text(views)); } if (t > 5.2f) Close(); }
        static string Text(int v) => T.S("c0_02_ui_04").Replace("11", Num.Group(v));
    }

    /// <summary>The false ending. The roll is a television picture; pushing it shows the edge of the glass.</summary>
    public sealed class FakeEnding : VisualElement
    {
        readonly VisualElement tube; public FakeEnding(Texture picture) { this.Cls("fill fake"); pickingMode = PickingMode.Ignore; Add(tube = El.Div("fake-tube", El.Div("fake-pic").Pic(picture), El.Div("fill fake-lines").Pic("ui_scanlines"), El.Div("fill fake-bezel").Pic("ui_crt_bezel"))); }
        public void Move(Vector2 o) { tube.Move(o.x, o.y); tube.Turn(o.x * .006f); }
    }

    /// <summary>Danny's channel, refreshed for the eleventh view. The upload on the left, what people did with it on the right. One card is cut off at the bottom; he never scrolls there.</summary>
    public sealed class ChannelPage : Page
    {
        readonly ChannelFlow flow; readonly VisualElement bar, comments; readonly Label count; readonly Scroller scroll; float load; readonly Line comment; VisualElement landed; public override bool Pointer => true;
        public ChannelPage(ChannelFlow flow, int views) : base("channel")
        {
            this.flow = flow; comment = T.Has("c0_02_chat_01") ? G.Lines.Get("c0_02_chat_01") : null; var w = El.Div("ch-window").In(this); w.pickingMode = PickingMode.Position; w.Add(El.Div("ch-top", El.Div("ch-tab", El.Txt(T.S("c0_02_ui_01"), "ch-tab-t")), El.Div("grow"))); w.Add(bar = El.Div("ch-load")); Label subs;
            var refresh = El.Div("ch-refresh", El.Txt(T.S("c0_02_ui_07"), "ch-refresh-t")); w.Add(El.Div("ch-head", El.Div("ch-face", El.Txt("D", "ch-face-n")), El.Div("grow", El.Txt(T.S("c0_02_ui_01"), "ch-name"), subs = El.Txt(T.S("c0_02_ui_02"), "ch-subs")), refresh)); subs.pickingMode = PickingMode.Position; subs.RegisterCallback<PointerEnterEvent>(_ => flow.Subs()); Button(refresh, () => { if (flow.Refresh()) load = 0; }).Muted = true;
            w.Add(El.Div("ch-body", El.Div("ch-left", El.Div("ch-video").Pic("ui_gallery_soup_above"), El.Txt(T.S("c0_02_ui_03"), "ch-title")), scroll = new Scroller("ch-right"))); var b = scroll.Body; b.Add(count = El.Txt("", "ch-count")); b.Add(comments = El.Div("ch-comments")); b.Add(El.Div("ch-an", El.Txt(T.S("ui_an_title"), "ch-an-h"), El.Txt(T.S("c0_02_ui_04").Replace("11", Num.Group(views)), "ch-an-v"), El.Div("ch-cut", El.Txt(T.S("ui_an_unique"), "ch-an-v"))));
            if (views > 11 && T.Has("c0_02_ui_06")) { var an = b[b.childCount - 1]; an.style.height = 212; var cut = an[an.childCount - 1]; cut.style.height = 62; cut.Clear(); cut.Add(El.Txt(T.S("c0_02_ui_06"), "ch-an-v")); } // the second time the page is not cut off there
            foreach (var id in new[] { "c0_02_chat_02", "c0_02_chat_03" }) if (T.Has(id)) { var l = G.Lines.Get(id); b.Add(El.Div("ch-comment", El.Div("ch-cface"), El.Div("grow", El.Txt(l.User, "ch-cname"), El.Txt(El.Safe(l.Text), "ch-ctext")))); } // under older films. The same one, every time
            Draw();
        }
        void Draw() { count.Set(T.S(flow.Landed ? "ui_ch_comment1" : "ui_ch_comment0")); if (!flow.Landed || landed != null || comment == null) return; landed = El.Div("ch-comment", El.Div("ch-cface"), El.Div("grow", El.Txt(comment.User, "ch-cname"), El.Txt(El.Safe(comment.Text), "ch-ctext"))).In(comments); var it = Button(landed, () => { landed.Is("open", true); flow.Open(); }); }
        public override void Nav(Vector2Int d) { flow.Touch(); base.Nav(d); if (Current != null) scroll.Reveal(Current.El, 90); } public override bool Cancel() => false; public void Scroll(float d) { flow.Touch(); scroll.By(d); }
        public override void Tick(float dt) { bool was = flow.Busy; if (flow.Tick(dt)) Draw(); if (flow.Busy && !was) load = 0; load += dt; bar.PctW(flow.Busy ? Mathf.Clamp01(load / ChannelFlow.Loading) * 92 : 100); bar.Op(flow.Busy ? 1 : Mathf.Clamp01(1 - (load - ChannelFlow.Loading) * 5)); scroll.Tick(dt); }
    }

    /// <summary>Evidence player: a plain grey program nobody enjoys using.</summary>
    public sealed class EvidencePage : Page
    {
        readonly EvidenceFlow flow; readonly PageArgs args; readonly VisualElement fill, knob, ruler, track; readonly Label time, play; float sent = -1; bool drag; public override bool Pointer => true;
        public EvidencePage(PageArgs a, EvidenceFlow f) : base("evidence")
        {
            args = a; flow = f; Add(El.Div("ev-head", El.Txt(T.S(a.Item == 2 ? "ep_01_ui_03" : "ep_01_ui_01"), "osd ev-t"), El.Div("grow"), El.Txt(T.S("ep_01_ui_02"), "osd ev-t dim"))); var pic = El.Div("ev-pic").Pic(a.Frame).In(this); pic.Add(ruler = El.Div("ev-ruler")); var r = a.RulerArea; ruler.style.left = Length.Percent(r.x * 100); ruler.style.top = Length.Percent(r.y * 100); ruler.PctW(r.width * 100); ruler.PctH(r.height * 100); int feet = Mathf.Max(1, Mathf.RoundToInt(a.RulerFeet));
            ruler.Add(new Art("fill", (p, w, h) => { for (int i = 0; i <= feet * 2; i++) { float y = h - h * i / (feet * 2f); Shapes.Box(p, 0, y - 1.5f, i % 2 == 0 ? w * .5f : w * .25f, 3, Pal.C(0xf4f1ea)); } Shapes.Box(p, 0, 0, 3, h, Pal.C(0xf4f1ea)); })); for (int i = 1; i <= feet; i++) { var l = El.Txt(i + " ft", "osd ev-ft").In(ruler); l.style.top = Length.Percent(100 - i * 100f / feet); } ruler.Show(false);
            var row = El.Div("row ev-bar").In(this); var b = El.Div("ev-play", play = El.Txt("", "osd ev-t")).In(row); Button(b, flow.Toggle); track = El.Div("ev-track", fill = El.Div("ev-fill"), knob = El.Div("ev-knob")).In(row); row.Add(time = El.Txt("", "osd ev-t ev-time")); track.pickingMode = PickingMode.Position;
            void To(Vector2 p) { if (track.contentRect.width > 1) flow.Seek(p.x / track.contentRect.width); } track.RegisterCallback<PointerDownEvent>(e => { drag = true; track.CapturePointer(e.pointerId); To(e.localPosition); }); track.RegisterCallback<PointerMoveEvent>(e => { if (drag) To(e.localPosition); }); track.RegisterCallback<PointerUpEvent>(e => { drag = false; track.ReleasePointer(e.pointerId); });
        }
        public override void Nav(Vector2Int d) { if (d.x != 0) flow.Step(d.x * 2.5f); } public override bool Cancel() => false;
        public override void Tick(float dt) { if (!drag) flow.Tick(dt); if (flow.Share != sent) { sent = flow.Share; args.Seek?.Invoke(sent); fill.PctW(sent * 100); knob.style.left = Length.Percent(sent * 100); time.Set(Num.Clip(flow.T) + " / " + Num.Clip(flow.Seconds)); } play.Set(T.S(flow.Playing ? "ui_ev_pause" : "ui_ev_play")); ruler.Show(flow.Ruler); }
    }
}
