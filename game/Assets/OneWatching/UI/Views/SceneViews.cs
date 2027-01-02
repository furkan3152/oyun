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
        readonly Label n, w, rec; readonly Shade shade; int two = -1, shown = int.MinValue; float size = 1, want = 1;
        public Counter() { this.Cls("counter"); pickingMode = PickingMode.Ignore; Add(shade = new Shade()); Add(n = El.Txt("", "sign counter-n")); Add(w = El.Txt(T.S("ui_watching", "").Trim(), "sign counter-w")); Add(rec = El.Txt(T.S("co_sys_ui_08", "REC"), "sign counter-w")); rec.Show(false); }
        public void Set(int v) { if (v == shown) return; shown = v; if (two < 0) n.Set(Num.Group(v)); }
        /// <summary>The lights are out and the stream is gone: the same corner now counts eyes. -1: the audience again.</summary>
        public void You(int eyes, bool filmed) { rec.Show(eyes >= 0 && filmed); if (eyes == two) return; two = eyes; n.Set(Num.Group(eyes >= 0 ? eyes : Mathf.Max(0, shown))); w.Set((eyes >= 0 ? T.S("co_sys_ui_07", "") : T.S("ui_watching", "")).Trim()); }
        public int Value => shown;
        /// <summary>In the menu the counter is the title of the game: the same words, larger.</summary>
        public void Big(bool on, bool now) { want = on ? 2.35f : 1f; if (now) { size = want; Apply(); } }
        public void Tick(float dt) { if (size == want) return; size = Mathf.Abs(want - size) < .004f ? want : Mathf.Lerp(size, want, 1 - Mathf.Exp(-dt * 5f)); Apply(); }
        void Apply() { /* as a title it stands on a finished picture */ shade.Op(Mathf.Clamp01((1.3f - size) * 4f)); n.Font(40 * size); w.Font(40 * size); rec.Font(40 * size); this.At(Mathf.Lerp(48, 72, (size - 1) / 1.35f), Mathf.Lerp(30, 40, (size - 1) / 1.35f)); }
    }

    /// <summary>
    /// Bellamy's window at night, and in front of it the board with the plan of the mall. One lamp burns in the window: over the figure whose number stands before the line one is on.
    /// Everything is a finished picture; this class only decides which of them one sees. Nothing here moves in a circle one could count.
    /// </summary>
    public sealed class MainMenu : Page
    {
        // measured in the render: pixels of a picture of 2520 x 1080, of which a screen of 16:9 shows 300 .. 2220
        public static readonly float[] X = { 1248, 1335, 1445, 1518, 1633, 1706, 1830, 1919 }; public const float PictureW = 2520, PictureH = 1080, Margin = 36;
        public static readonly Rect Board = new(344, 188, 579, 834), Window = new(1161, 0, 1068, 1080), Seats = new(1182, 150, 957, 930), Eighth = new(1845, 150, 255, 930), Way = new(924, 120, 222, 660), Glass = new(1240, 170, 830, 515); public const float HeadW = 120;
        public static readonly string[] Ids = { "continue", "new", "coop", "modes", "settings", "wipe", "quit", "eight" };
        /// <summary>In which order they turn their heads.</summary>
        static readonly int[] order = { 3, 6, 1, 5, 2, 7, 4 }; public static bool Turned(int figure, int count) { for (int i = 0; i < count && i < order.Length; i++) if (order[i] == figure) return true; return false; }
        readonly VisualElement stage, near, cone, dark, print, plan, wayDark; readonly VisualElement[] lamps = new VisualElement[8], far = new VisualElement[4], rows = new VisualElement[8]; readonly Label[] names = new Label[8], numbers = new Label[8]; readonly Label note, seen, you; readonly VisualElement[,] heads = new VisualElement[7, 4]; readonly List<VisualElement[]> eighth = new(); readonly VisualElement[] back, face, haze = new VisualElement[3], dust = new VisualElement[18]; readonly Vector4[] motes = new Vector4[18];
        readonly float[] lamp = new float[8], lampAge = new float[8]; readonly Action<string> act; readonly bool canContinue, sit; public bool Calm; float idle, clock; int turned;
        /// <param name="starts">how often the game has been started since there is tape on the red light</param>
        /// <param name="visits">how often somebody has stood here before: so many of the seven have turned to him</param>
        public MainMenu(MenuTraces traces, int starts, bool canContinue, string continueNote, Action<string> act, Texture2D photo = null, int visits = 0) : base("menu")
        {
            this.act = act; this.canContinue = canContinue; turned = Mathf.Clamp(visits, 0, order.Length); Add(stage = El.Div("menu-stage")); stage.Add(El.Div("menu-picture").Pic("menu_window"));
            VisualElement Part(string id, Rect r) => El.Div("menu-part").Pic(id).At(r.x, r.y).Size(r.width, r.height).Op(0).In(stage);
            sit = traces.Figure(1) == 2 && AssetCatalog.Has<Texture2D>("menu_sit_0"); if (sit) Part("menu_sit_0", Seats).Op(1); for (int i = 0; i < 8; i++) lamps[i] = Part(sit ? $"menu_sit_{i + 1}" : $"menu_lamp_{i + 1}", sit ? Seats : Window);
            if (!sit) for (int i = 0; i < 7; i++) for (int k = 0; k < 4; k++) { int l = k == 0 ? 0 : i + k - 1; string id = $"menu_head_{i + 1}_{l}"; if (k == 0 || l > 0) heads[i, k] = Part(id, new Rect(X[i] - HeadW / 2 + HeadDx(i), 285, HeadW, 135)); }
            VisualElement[] Eight(string kind) => new[] { Part($"menu_eight_{kind}_0", Eighth), Part($"menu_eight_{kind}_7", Eighth), Part($"menu_eight_{kind}_8", Eighth) };
            if (traces.Has(MenuTraces.RaisedHand)) { for (int k = 0; AssetCatalog.Has<Texture2D>($"menu_eight_hand{k}_0"); k++) eighth.Add(Eight("hand" + k)); if (eighth.Count > 0) hand = 0; } back = Eight("back"); face = Eight("front");
            for (int k = 1; k < 4; k++) far[k] = Part($"menu_way_{k}", Way); wayDark = Part("menu_way_0", Way);
            var pane = El.Div("menu-part").At(Glass.x, Glass.y).Size(Glass.width, Glass.height).In(stage); pane.style.overflow = Overflow.Hidden; /* the air of the window ends at its frame */ for (int k = 0; k < haze.Length; k++) haze[k] = El.Div("menu-part").Pic($"menu_haze_{k}").Size(420, 820).Op(0).In(pane); cone = El.Div("menu-part").In(pane); for (int i = 0; i < dust.Length; i++) { motes[i] = new Vector4(Roll, Roll, Roll, Roll); dust[i] = El.Div("menu-mote").In(cone); }
            if (traces.Has(MenuTraces.RedCircle)) { var ring = TraceArt.Ring(null); ring.style.position = Position.Absolute; stage.Add(ring.At(X[7] - 120, 262).Size(250, 270)); circle = ring; } // somebody has marked the place where your head would be
            if (traces.ByTwo is { Count: > 0 } two)
            { // what a night for two has left: on the ledge under the glass, and in it
                void Lies(Art a, float x, float y, float w, float h) { a.style.position = Position.Absolute; a.pickingMode = PickingMode.Ignore; stage.Add(a.At(x, y).Size(w, h)); }
                bool one = two.Has(MenuTraces.OnePhone); if (two.Has(MenuTraces.TwoLetters)) Lies(TraceArt.Letters(null), 1684, 392, 330, 130); if (two.Has(MenuTraces.TwoPhones)) Lies(TraceArt.PhoneLies(null, false), 1392, 676, 74, 26); if (one || two.Has(MenuTraces.TwoPhones)) Lies(TraceArt.PhoneLies(null, one), 1478, 678, 74, 26);
            }
            for (int i = 0; i < 8; i++) { int n = i; var hot = El.Div("menu-hot").At(X[i] - 45, 230).Size(90, 500).In(stage); hot.pickingMode = PickingMode.Position; hot.RegisterCallback<PointerEnterEvent>(_ => { if (n < Items.Count && Items[n].Enabled) Focus(n); }); hot.RegisterCallback<PointerUpEvent>(e => { if (e.button == 0 && Items[n].Enabled) { e.StopPropagation(); Focus(n); Submit(); } }); }

            stage.Add(near = El.Div("menu-board").Pic("menu_board").At(Board.x, Board.y).Size(Board.width, Board.height)); // stands four metres nearer than the window
            for (int i = 0; i < 8; i++)
            {
                int n = i; string id = Ids[i]; bool can = id != "continue" || canContinue; var row = rows[i] = El.Div(can ? "dir" : "dir spent", El.Div("dir-here"), numbers[i] = El.Txt((i + 1).ToString(), "dir-n"), names[i] = El.Txt(id == "eight" ? "" : T.S(id == "wipe" ? "menu_wipe" : "ui_menu_" + id), "dir-t")).In(near); var it = Button(row, () => Pick(n)); it.Enabled = can; it.Muted = id == "eight";
                if (id == "continue" && can && continueNote != null) near.Add(note = El.Txt(continueNote, "dir-s"));
            }
            if (photo) { near.Add(print = El.Div("dir-print")); var p = El.Div("dir-photo").In(print); p.style.backgroundImage = photo; print.Add(seen = El.Txt(T.S("menu_last_seen"), "dir-seen")); RegisterCallback<DetachFromPanelEvent>(_ => UnityEngine.Object.Destroy(photo)); } // the last picture somebody took of him
            else if (AssetCatalog.Has<Texture2D>("menu_plan")) { near.Add(plan = El.Div("dir-plan").Pic("menu_plan")); if (Other(visits) is Vector2 o) Pin("dir-pin other", o); Pin("dir-pin", Here); plan.Add(you = El.Txt(T.S("menu_here"), "dir-you")); }

            Add(marks = El.Div("fill")); marks.Add(light = new RecLight(traces.Has(MenuTraces.BlackTape) ? MenuTraces.Peel(starts) : null)); if (traces.Has(MenuTraces.DoorHandle)) { var h = TraceArt.Handle(null); h.style.position = Position.Absolute; h.style.right = 0; h.style.top = 330; marks.Add(h.Size(168, 430)); marks.Add(unsent = new UnsentBox()); unsent.style.left = 680; }
            darkA = (Dark = traces.Has(MenuTraces.DoorHandle)) ? 1 : 0; Add(dark = El.Div("fill menu-dark").Op(Dark ? 1 : 0)); dark.Show(Dark); farAt = 40 + Roll * 50; RegisterCallback<GeometryChangedEvent>(_ => Fit()); RegisterCallback<PointerMoveEvent>(_ => idle = 0); Lay();
        }
        static float HeadDx(int i) => i == 5 ? 14 : 0; /* her hair reaches further to the right */ static float Roll => UnityEngine.Random.value;
        /// <summary>The plan on the board: metres of the mall, x and z of its layout. He stands before the window. Whoever the other pin is, it is nearer every time.</summary>
        public static readonly Rect PlanAt = new(-38, -26, 121, 52); static readonly Vector2 Here = new(-20, -7); static readonly Vector2[] other = { new(68, 0), new(54, 0), new(40, 1), new(26, 6), new(12, 7), new(-2, 6), new(-12, 0), new(-17.4f, -5.6f) };
        /// <summary>Where it is after so many visits; the first time there is none.</summary>
        public static Vector2? Other(int visits) => visits < 1 ? null : other[Mathf.Min(visits, other.Length) - 1];
        void Pin(string cls, Vector2 at) { var p = El.Div(cls).In(plan); p.style.left = Length.Percent((at.x - PlanAt.x) / PlanAt.width * 100); p.style.top = Length.Percent((at.y - PlanAt.y) / PlanAt.height * 100); }
        /// <summary>Narrow screens lose the right edge first: the board has to be there, the shutter behind the eighth has not.</summary>
        public static float Left(float width) => width >= PictureW ? (width - PictureW) / 2 : -Mathf.Min((PictureW - width) / 2, Board.x - Margin);
        void Fit() { float w = contentRect.width; if (w > 1) stageX = Left(w); }

        // ---- the board. It holds eight lines from 80 to 200 percent; the picture of last night takes what is left
        float size = 1, stageX = -300; /** text size, 1 = 100 percent */ public float TextSize { get => size; set { value = Mathf.Clamp(value, .8f, 2f); if (value == size) return; size = value; Lay(); } }
        public const float RowH = 49, RowT = 31, HeadH = 78, NoteH = 26; /** where line i begins, how high it is */ public static Vector2 Row(int i, float size, bool note) { float free = Board.height - HeadH - 26, h = Mathf.Min(RowH * size, (free - (note ? NoteH * size : 0)) / 8); return new Vector2(HeadH + i * h + (note && i > 0 ? NoteH * size : 0), h); }
        void Lay()
        {
            bool n = note != null; float inner = Board.width - 52, num = size < 1.5f ? 44 * size : 0; for (int i = 0; i < 8; i++) { var r = Row(i, size, n); rows[i].At(26, r.x).Size(inner, r.y); names[i].Font(RowT * size); numbers[i].Font(RowT * size * .8f).Show(num > 0 || i == 7); numbers[i].style.width = num > 0 ? num : StyleKeyword.Auto; names[i].Font(Mathf.Min(RowT * size, (inner - 28 - num) / (0.6f * Mathf.Max(names[i].text.Length, 1)))); }
            if (n) note.At(26 + num + 22, Row(0, size, true).x + Row(0, size, true).y - 5 * size).Font(20 * size);
            float top = Row(7, size, n).x + Row(7, size, n).y + 14, room = Board.height - 26 - top - 34, h = Mathf.Min(room, 196); if (plan != null) { float high = Mathf.Min(room + 20, (Board.width - 76) * PlanAt.height / PlanAt.width), wide = high * PlanAt.width / PlanAt.height; plan.Show(high > 120); plan.At((Board.width - wide) / 2, top + Mathf.Max(0, (room + 34 - high) / 2)).Size(wide, high); you.At(wide * (Here.x - PlanAt.x) / PlanAt.width + 14, high * (Here.y - PlanAt.y) / PlanAt.height - 13).Font(Mathf.Min(19 * size, 22)); } if (print == null) return; print.Show(h > 84); print.At(Board.width / 2 - h * 8 / 9, top + (room - h) / 2).Size(h * 16 / 9, h + 34); seen.Font(Mathf.Min(20 * size, 24));
        }
        public override void Shown() => Focus(canContinue ? 0 : 1, true);

        // ---- what is left of other nights
        readonly VisualElement marks, circle; readonly RecLight light; readonly UnsentBox unsent; int hand = -1; float darkA; /** still too dark to choose anything: the first click only wakes the picture */ public bool Asleep => Dark || darkA > .4f;
        /// <summary>Black until somebody touches something.</summary>
        public bool Dark { get; private set; } public void Wake() => Dark = false;
        /// <summary>Nobody is looking: the figure on eight is not quite the same afterwards, and one more head has turned.</summary>
        public void LookedAway() { if (wipe >= 0) return; if (hand >= 0) hand = MenuTraces.Elsewhere(hand, eighth.Count, UnityEngine.Random.Range(0, 1 << 20)); turned = Mathf.Min(turned + 1, order.Length); }

        void Pick(int i) { idle = 0; if (wipe >= 0 || Asleep) return; if (Ids[i] == "eight") { lampAge[7] = 0; Sound?.Invoke("menu_clap"); return; } act(Ids[i]); }
        protected override void FocusChanged(Item it, bool pointer) { idle = 0; lampAge[Index] = 0; }
        /// <summary>Esc looks for the way out: first the light goes to the last line, then that line is chosen.</summary>
        public override bool Cancel() { if (wipe >= 0 || Asleep) return false; int quit = Array.IndexOf(Ids, "quit"); if (Index == quit) Submit(); else Focus(quit); return true; }

        // ---- "Wipe My Memory": the light goes from one to the next and leaves each of them in the dark. Then somebody is standing on eight
        float wipe = -1; bool wiped; int said; Action onWipe, onDone; Action<string> say; public bool Wiping => wipe >= 0;
        public void Wipe(Action erase, Action<string> sayLine, Action done) { wipe = 0; wiped = false; said = 0; onWipe = erase; say = sayLine; onDone = done; foreach (var r in rows) r.Op(0); note?.Op(0); print?.Op(0); }
        const float Step = .42f; const float Out = .5f + 8 * Step;
        void TickWipe(float dt)
        {
            float was = wipe; wipe += dt; for (int i = 0; i < 8; i++) { float at = .5f + i * Step; if (was < at + Step * .82f && wipe >= at + Step * .82f) Sound?.Invoke("lamp_off"); lamp[i] = wipe >= at && wipe < at + Step * .82f ? 1 : 0; } float t = wipe - Out;
            if (t >= .5f && !wiped) { wiped = true; hand = -1; turned = 0; marks.Show(false); circle?.Show(false); onWipe?.Invoke(); }
            bool there = t >= 2f && t < 9.4f, round = t > 4.9f, blink = !Calm && (t > 4.55f && t < 4.62f || t > 4.7f && t < 4.9f) || Calm && t > 4.4f && t < 5.2f; if (was - Out < 2f && t >= 2f) Sound?.Invoke("lamp_on");
            lamp[7] = Mathf.Max(lamp[7], there && !blink ? 1 : 0); stands = t < 2f ? null : round ? face : back; if (t > 5.9f && said == 0) { said = 1; say?.Invoke("menu_danny_01"); } if (t > 9.4f && said == 1) { said = 2; Sound?.Invoke("lamp_off"); }
            if (t > 11f) { wipe = -1; stands = null; foreach (var r in rows) r.Op(1); note?.Op(1); print?.Op(1); var d = onDone; onDone = null; d?.Invoke(); }
        }
        VisualElement[] stands;

        // ---- the lamp at the end of the passage. It fails now and then; whoever leaves the menu alone sees that somebody stands there afterwards, and the next time nearer
        float farAt, farOff; int farStep; static readonly float[] lonely = { 45, 100, 170 };
        void TickWay(float dt)
        {
            if (idle < 1 && farStep > 0 && farOff <= 0) { farStep = 0; farOff = Calm ? 0 : .16f; } // touched: he has gone in the dark
            int want = 0; for (int i = 0; i < lonely.Length; i++) if (idle > lonely[i]) want = i + 1; farAt -= dt; if (farOff <= 0 && (farAt <= 0 || want > farStep) && wipe < 0) { farOff = .34f; farAt = 50 + Roll * 90; }
            if (farOff > 0) { farOff -= dt; if (farOff <= .1f) farStep = want; } float a = farOff > 0 && !Calm ? 1 : 0; wayDark.Op(Mathf.MoveTowards(wayDark.resolvedStyle.opacity, a, dt * 22)); for (int k = 1; k < far.Length; k++) far[k].Op(Mathf.MoveTowards(far[k].resolvedStyle.opacity, k == farStep ? 1 : 0, dt * (Calm ? .4f : 30)));
        }

        /// <summary>Slow and never the same twice: periods that have no common one.</summary>
        static float Drift(float t, float a) => .5f * Mathf.Sin(t * .173f + a) + .3f * Mathf.Sin(t * .1093f + a * 2.7f) + .2f * Mathf.Sin(t * .0611f + a * 4.1f);
        public override void Tick(float dt)
        {
            idle += dt; clock += dt; if (wipe >= 0) TickWipe(dt); light.Tick(dt, Calm); unsent?.Tick(dt); if (!Dark && darkA > 0) { darkA = Mathf.MoveTowards(darkA, 0, dt / 1.4f); dark.Op(darkA); if (darkA <= 0) dark.Show(false); }
            float sway = Calm ? 0 : 1, sx = Drift(clock, 0) * sway, sy = Drift(clock, 1.9f) * sway; stage.At(stageX, 0); stage.Move(sx * 5, sy * 2.5f); near.Move(sx * 7, sy * 3.5f); // the board is nearer: it moves more
            var on8 = stands ?? (hand >= 0 && hand < eighth.Count && wipe < 0 ? eighth[hand] : null);
            for (int i = 0; i < 8; i++)
            {
                if (wipe < 0) { bool on = i == Index; lampAge[i] += dt; lamp[i] = Mathf.MoveTowards(lamp[i], on ? 1 : 0, dt * (on ? 9f : 3.2f)); }
                float a = lamp[i]; if (!Calm && wipe < 0 && i == Index && lampAge[i] is > .07f and < .12f or > .2f and < .23f) a *= .25f; if (!Calm) a *= .965f + .035f * Mathf.PerlinNoise(clock * 1.7f, i * 7.3f); lit[i] = a; lamps[i].Op(a);
            }
            if (!sit) for (int i = 0; i < 7; i++) { bool t = Turned(i + 1, turned); for (int k = 0; k < 4; k++) if (heads[i, k] != null) heads[i, k].Op(!t ? 0 : k == 0 ? 1 : lit[i + k - 2]); }
            void Eight(VisualElement[] e, bool show) { e[0].Op(show ? 1 : 0); e[1].Op(show ? lit[6] : 0); e[2].Op(show ? lit[7] : 0); } foreach (var e in eighth) Eight(e, e == on8); Eight(back, back == on8); Eight(face, face == on8);
            TickWay(dt); Air();
        }
        readonly float[] lit = new float[8];
        /// <summary>What hangs in the light: three clouds that fade into each other, and dust that sinks.</summary>
        void Air()
        {
            int i = 0; for (int k = 1; k < 8; k++) if (lit[k] > lit[i]) i = k; float a = lit[i], x = X[i] - Glass.x; for (int k = 0; k < haze.Length; k++) haze[k].At(x - 210 + Drift(clock * 1.3f, k * 2.1f) * 16, 0).Op(a * Mathf.Clamp01(.42f + .58f * Drift(clock * 2.3f, k * 2.09f + 1)));
            for (int k = 0; k < dust.Length; k++) { var m = motes[k]; float t = clock * (.010f + .014f * m.z) + m.x, y = t - Mathf.Floor(t), w = 26 + 62 * y; float px = x + (m.y * 2 - 1) * w + Drift(clock * 2 + k * 13, m.w * 6) * 14; dust[k].At(px, 50 + y * 400).Op(a * (.16f + .5f * m.w) * Mathf.Sin(y * Mathf.PI)); }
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
        public DeathPage(Texture picture, string title, string looked, float autoAfter, int views = 0) : base("death")
        {
            auto = autoAfter; var c = El.Div("death-col").In(this); c.Add(El.Div("death-pic").Pic(picture)); c.Add(El.Div("row death-meta", El.Div("death-face", El.Txt("D", "death-face-n")), El.Div("grow", El.Txt(El.Safe(title), "death-title"), El.Txt(views > 0 ? T.S("ui_death_meta").Replace("3", views.ToString()) : T.S("ui_death_meta"), "death-sub")))); if (looked != null) c.Add(El.Txt(looked, "death-looked"));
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
        public CreditsPage(IEnumerable<string> blocks, int stands = -1, bool ending = false, Texture behind = null) : base("credits") { this.ending = ending; if (behind != null) Add(El.Div("fill").Pic(behind).Op(.4f)); Add(roll = new CreditsRoll(blocks, ending ? 62 : 74).StandAt(stands)); if (ending) Add(El.Txt(GameInput.UsingTouch ? T.S("ui_touch_skip") : T.S("ui_ending_skip"), "osd ending-skip")); }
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
