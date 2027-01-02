// Everything that lies over the picture while playing. The number is not here: it belongs to the root, because it never leaves its corner.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
namespace OneWatching.UI
{
    /// <summary>Camcorder display of the third-person chapters.</summary>
    public sealed class RecView : VisualElement
    {
        readonly Label state, time, date, battery, card; readonly Art dot, cells, meter; readonly VisualElement focus; public readonly VisualElement DateBox; float blink, hunt = 7f, huntT = -1f, level, levelL, levelR; int lastSecond = -1, lastMinute = -1, lastPct = -1; float charge = .97f; int cellShown = -1; bool rec = true;
        public RecView()
        {
            this.Cls("rec fill"); pickingMode = PickingMode.Ignore; Add(Shapes.Corners("rec-corners", 74, 4)); Add(focus = Shapes.Corners("rec-focus", 22, 3));
            Add(El.Div("rec-top", new Shade(), El.Div("row", dot = Shapes.Dot("rec-dot", Pal.Red), state = El.Txt("", "osd rec-state")), time = El.Txt("0:00:00", "osd rec-time"), El.Div("row rec-bat", battery = El.Txt("", "osd rec-pct"), cells = Shapes.Battery("rec-cells", () => charge))));
            Add(DateBox = El.Div("rec-date", new Shade(), date = El.Txt("", "osd"))); Add(El.Div("rec-foot", new Shade(), card = El.Txt("", "osd rec-card"), meter = Shapes.Meter("rec-meter", () => levelL, () => levelR))); State(true);
        }
        public void State(bool recording) { rec = recording; state.Set(T.S(recording ? "ui_osd_rec" : "ui_osd_stby")); dot.style.visibility = recording ? Visibility.Visible : Visibility.Hidden; }
        public void Tick(float dt, float runTime, int minute, int percent, float voice, float bright, bool calm)
        {
            int s = (int)runTime; if (s != lastSecond) { lastSecond = s; time.Set(Num.Timecode(s)); card.Set(T.S("ui_osd_card", Num.Clip(Mathf.Max(0, 7440 - s) / 60 * 60))); }
            if (minute != lastMinute) { lastMinute = minute; bool next = PhoneClock.Morning(minute); date.Set((next ? T.S("ui_osd_date2") : T.S("ui_osd_date")) + "  " + (next ? "AM " : "PM ") + PhoneClock.Text(minute)); }
            if (percent != lastPct) { lastPct = percent; charge = percent / 100f; battery.Set(percent + "%"); int c = Mathf.CeilToInt(charge * 4); if (c != cellShown) { cellShown = c; cells.MarkDirtyRepaint(); } }
            // the red dot beats once a second like the real one; it burns steady and brighter when he is being looked at
            blink = (blink + dt) % 1.0f; dot.Op(!rec ? 0 : calm || bright > .05f ? 1f : blink < .62f ? 1f : .25f); dot.Zoom(1f + .35f * bright);
            level += ((voice > .01f ? voice : .06f + .03f * Mathf.PerlinNoise(runTime * 5f, 1f)) - level) * Mathf.Min(1, dt * 14f); float l = Mathf.Clamp01(level * 1.15f), r = Mathf.Clamp01(level * (.85f + .3f * Mathf.PerlinNoise(runTime * 3f, 9f)));
            if ((int)(l * 14) != (int)(levelL * 14) || (int)(r * 14) != (int)(levelR * 14)) { levelL = l; levelR = r; meter.MarkDirtyRepaint(); }
            // autofocus hunts now and then: small brackets settle in the middle
            hunt -= dt; if (hunt <= 0) { hunt = 9f + 8f * Mathf.PerlinNoise(runTime, 3f); huntT = 0; }
            if (huntT >= 0) { huntT += dt; float k = Mathf.Clamp01(huntT / .35f); focus.Zoom(1.5f - .5f * k * (2 - k) + (huntT > .35f && huntT < .5f ? .08f : 0)); focus.Op(huntT > 1.5f ? Mathf.Max(0, 1 - (huntT - 1.5f) * 4) : .85f * k); if (huntT > 1.8f) huntT = -1; }
            else if (huntT == -1f) { huntT = -2f; focus.Op(0); }
        }
    }

    public sealed class HudView : VisualElement
    {
        public readonly RecView Rec = new(); /** the part that stays readable over a black screen */ public readonly VisualElement Over = El.Div("fill over"); readonly VisualElement parts; readonly VisualElement chat, tasks, prompt, promptKeys, promptBar, promptFill, subs, caps, toast, title, titleLine, barTop, barBottom, marker, run, vote, order, dot, noise; readonly Label toastText, titleSmall, markerText, runTime, voteTitle, voteLeft, orderText, titlePlain;
        readonly List<ChatRow> chatRows = new(); readonly List<Label> letters = new(); readonly List<float> letterAt = new(); readonly VisualElement voteRows, runSplits, taskRows, skip, skipKeys, skipMarks;
        sealed class ChatRow : VisualElement { public readonly Label Text; public ChatWindow.Row Of; public ChatRow() { this.Cls("chat-row"); pickingMode = PickingMode.Ignore; Add(Text = El.Txt("", "chat-text")); } }

        public HudView()
        {
            this.Cls("fill"); pickingMode = PickingMode.Ignore; var o = Over; Add(parts = El.Div("fill safe"));
            Insert(0, noise = El.Div("fill rec-noise")); noise.Pic("ui_sensor_noise"); Insert(1, barTop = El.Div("letterbox top")); Insert(2, barBottom = El.Div("letterbox bottom")); parts.Add(Rec);
            Add(marker = El.Div("marker", Shapes.Brackets("marker-art"), El.Div("marker-line", new Shade("under-line"), markerText = El.Txt("", "osd marker-text")))); Add(dot = El.Div("center-dot"));
            parts.Add(chat = El.Div("chat", new Shade("under-chat"))); parts.Add(crowd); parts.Add(tasks = El.Div("tasks", new Shade(), taskRows = El.Div())); parts.Add(run = El.Div("run", El.Div(null, new Shade("under-line"), runTime = El.Txt("", "osd run-time")), runSplits = El.Div("run-splits")));
            parts.Add(vote = El.Div("vote", voteTitle = El.Txt("", "vote-title"), voteRows = El.Div(), voteLeft = El.Txt("", "vote-left")));
            parts.Add(prompt = El.Div("prompt", El.Div(null, new Shade(), promptKeys = El.Div("row prompt-keys")), promptBar = El.Div("prompt-bar", promptFill = El.Div("prompt-fill"))));
            parts.Add(skip = El.Div("skip row", new Shade(), skipKeys = El.Div("row"), skipMarks = El.Div("row", Shapes.PlayMark("skip-mark", Pal.Cream), Shapes.PlayMark("skip-mark", Pal.Cream))));
            o.Add(order = El.Div("order", El.Div(null, new Shade(), orderText = El.Txt("", "sign order-text")))); o.Add(caps = El.Div("fill")); o.Add(subs = El.Div("subs")); o.Add(toast = El.Div("toast", toastText = El.Txt("", "toast-text")));
            o.Add(title = El.Div("title", titleSmall = El.Txt("", "sign title-small"), titleLine = El.Div("title-line"), titlePlain = El.Txt("", "sign title-big plain")));
            foreach (var e in new[] { noise, Rec, marker, dot, tasks, run, vote, prompt, order, toast, title, skip }) e.Show(false);
        }

        /// <summary>Everything except speech and orders.</summary>
        public void Parts(bool on) { if (parts.visible != on) parts.visible = on; parts.Show(on); marker.Op(on ? 1 : 0); if (!on) { marker.Show(false); dot.Show(false); } }
        float zoomed = 1f; public void Scale(float s) { zoomed = s; crowd.style.marginTop = Mathf.Max(0f, s - 1f) * 58f; /* the count above them grows as well */ foreach (var e in new[] { chat, crowd, tasks, prompt, run, vote, toast, skip, marker }) e.Zoom(s); vote.style.marginTop = crowd.style.marginTop; }

        // ---- camcorder
        int noiseStep;
        public void RecOn(bool on) { Rec.Show(on); noise.Show(on); }
        /// <summary>Sensor noise: one tile, moved to a new place twelve times a second.</summary>
        public void TickNoise(float time, float amount, bool still) { noise.Op(amount); int s = still ? 0 : (int)(time * 12f); if (s == noiseStep) return; noiseStep = s; uint h = (uint)s * 2654435761u; noise.Move(-(h >> 8 & 255), -(h >> 16 & 255)); }

        // ---- chat
        int chatVersion = -1, crowdVersion = -1; readonly VisualElement crowd = El.Div("crowd", new Shade("under-chat")); readonly List<ChatRow> crowdRows = new(); bool asks;
        public void Chat(ChatWindow w) => Rows(chat, chatRows, w, ref chatVersion);
        /// <summary>The real audience: a narrow column at the edge, fainter than everything that belongs to the night. A vote stands in the same place, and then the column waits.</summary>
        public void Crowd(ChatWindow w, bool on) { on &= w.Rows.Count > 0 && !asks; crowd.Show(on); if (!on) return; Rows(crowd, crowdRows, w, ref crowdVersion); }
        static void Rows(VisualElement chat, List<ChatRow> chatRows, ChatWindow w, ref int version)
        {
            if (w.Version != version)
            {
                version = w.Version; while (chatRows.Count < w.Rows.Count) { var r = new ChatRow(); chat.Add(r); chatRows.Add(r); }
                for (int i = 0; i < chatRows.Count; i++)
                {
                    var r = chatRows[i]; bool on = i < w.Rows.Count; r.Show(on); if (!on) { r.Of = null; continue; } var m = w.Rows[i]; if (r.Of == m) continue; r.Of = m;
                    r.Text.text = Line(m); r.Is("quiet", m.Quiet);
                }
            }
            float most = 0f; for (int i = 0; i < w.Rows.Count && i < chatRows.Count; i++) { var m = w.Rows[i]; float a = m.Alpha * Mathf.Clamp01(m.Age * 6f + .2f); most = Mathf.Max(most, a); chatRows[i].Op(a); chatRows[i].Move(0, m.Age < .16f ? (1 - m.Age / .16f) * 14f : 0); } chat[0].Op(most); // the shade goes with the last of them
        }
        public static string Line(ChatWindow.Row m) => string.IsNullOrEmpty(m.User) ? El.Safe(m.Text) : $"<color={El.Hex(Pal.Legible(m.Color ?? Pal.Name(m.User)))}><b>{El.Safe(m.User)}</b></color>  {El.Safe(m.Text)}";
        public void ChatAt(bool rec, bool letterbox) { chat.Is("in-rec", rec); chat.Is("in-bars", letterbox); subs.Is("in-rec", rec); subs.Is("in-bars", letterbox); }

        // ---- nothing is written over something else. Subtitles stay where they are; prompt and chat stand above them, a notice beside the tasks
        readonly List<Rect> below = new(); float lift, promptUp, toastBy, toastWide, column; bool crowdWaits, chatWaits;
        /** options he chooses from, set by the service: they stand above the subtitles, the chat above them */ public Rect Options;
        /// <summary>Where the subtitles begin, from the top of the picture; its lower edge when nobody speaks.</summary>
        public float SubsTop { get; private set; } = 1080f;
        bool Seen(VisualElement e) { if (!(e.worldBound.width > 0f) || !(e.worldBound.height > 0f)) return false; for (; e != null && e != this; e = e.parent) if (e.resolvedStyle.display == DisplayStyle.None) return false; return true; } // what is switched off keeps its old place
        /// <summary>Its place in the picture as it is drawn, without what it was moved up or down.</summary>
        Rect Place(VisualElement e, float moved = 0f) { if (!Seen(e)) return default; var r = e.worldBound; r.position -= worldBound.position + new Vector2(0f, moved); return r; }
        /** so much on both sides belongs to the hands on the glass */ public float Thumbs; public float SafeWidth => parts.layout.width > 0f ? parts.layout.width : layout.width;
        /** his phone, set by the service: it comes up over the lower left, also by itself when somebody writes or calls */ public VisualElement PhoneBox; readonly List<Rect> held = new(); float subsUp; bool dateWaits;
        /// <summary>What is said stands above the phone; the date of the camera waits until it is gone, the phone has a clock of its own.</summary>
        void OverThePhone()
        {
            var ph = PhoneBox != null ? Place(PhoneBox) : default; if (ph.yMin >= layout.height - 1f) ph = default; Rect all = default; for (int i = 0; i < subs.childCount; i++) { var r = Place(subs[i], -subsUp); if (r.width > 0f) all = all.width > 0f ? Rect.MinMaxRect(Mathf.Min(all.xMin, r.xMin), Mathf.Min(all.yMin, r.yMin), Mathf.Max(all.xMax, r.xMax), Mathf.Max(all.yMax, r.yMax)) : r; }
            held.Clear(); if (ph.width > 0f) held.Add(ph); float up = WordRoom.Up(all, held); if (up > layout.height * .4f) up = 0f; /* held up before him it leaves room at its side */ if (up != subsUp) { subsUp = up; subs.Move(0, -up); }
            bool waits = WordRoom.Over(Place(Rec.DateBox), ph); if (waits != dateWaits) { dateWaits = waits; Rec.DateBox.style.visibility = waits ? Visibility.Hidden : Visibility.Visible; }
        }
        void MakeRoom()
        {
            OverThePhone();
            float wide = parts.layout.width; if (!(wide > 0f)) return; float col = WordRoom.Column(wide, zoomed); if (Mathf.Abs(col - column) > .5f) { column = col; chat.style.width = col; tasks.style.width = col; } promptKeys.style.maxWidth = (Thumbs > 0f ? Mathf.Clamp(layout.width - 2f * Thumbs, wide * .3f, wide * .94f) : wide * .94f) / zoomed;
            below.Clear(); SubsTop = layout.height; for (int i = 0; i < subs.childCount; i++) { var r = Place(subs[i]); if (r.width <= 0f) continue; below.Add(r); SubsTop = Mathf.Min(SubsTop, r.yMin); }
            var p = Place(prompt, -promptUp); if (p.width > 0f) { var k = Place(promptKeys.parent); p.x = k.x; p.width = k.width; } float up = WordRoom.Up(p, below); if (up != promptUp) { promptUp = up; prompt.Move(0, -up); }
            if (p.width > 0f) { p.y -= up; below.Add(p); } if (Options.width > 0f) below.Add(Options);
            var c = Place(chat); if (c.width > 0f) { c.y = chat.layout.yMax - c.height; up = WordRoom.Up(c, below); if (up != lift) { lift = up; chat.Move(0, -up); } c.y -= up; }
            // a notice stays beside the tasks, narrower and further left if it has to; the chat waits while it covers it
            var t = parts.visible ? Place(taskRows) : default; float all = layout.width, end = t.width > 0f ? t.xMin - 2f * WordRoom.Gap : all - 60f, most = Mathf.Min(900f, (end - 60f) / zoomed); if (Mathf.Abs(most - toastWide) > .5f) { toastWide = most; toastText.style.maxWidth = most; }
            var n = Place(toastText); if (n.width > 0f) { n.x = Mathf.Min((all - n.width) / 2f, end - n.width); float by = Mathf.Round(n.x - (all - n.width) / 2f); if (by != toastBy) { toastBy = by; toast.Move(by, 0f); } } bool quiet = WordRoom.Over(c, n); if (quiet != chatWaits) { chatWaits = quiet; chat.style.visibility = quiet ? Visibility.Hidden : Visibility.Visible; }
            bool waits = WordRoom.Over(c, Place(crowd)); if (waits != crowdWaits) { crowdWaits = waits; crowd.style.visibility = waits ? Visibility.Hidden : Visibility.Visible; }
        }

        // ---- tasks and orders
        float taskAge = 99f; string taskKey = "";
        public void Tasks(IReadOnlyList<(string id, string text, bool done)> list)
        {
            var sb = new System.Text.StringBuilder(); if (list != null) foreach (var t in list) sb.Append(t.text).Append(t.done ? '1' : '0'); var key = sb.ToString(); if (key == taskKey) return; taskKey = key; taskAge = 0;
            taskRows.Clear(); if (list != null) foreach (var t in list) if (!string.IsNullOrEmpty(t.text) && !IsOrder(t.text)) taskRows.Add(TaskRow(t.text, t.done));
            tasks.Show(taskRows.childCount > 0);
        }
        public static VisualElement TaskRow(string text, bool done) => El.Div(done ? "task done" : "task", El.Div("task-box", done ? El.Div("task-tick") : null), El.Txt(done ? "<s>" + El.Safe(text) + "</s>" : El.Safe(text), "task-text"));
        public void TaskPing() => taskAge = 0;
        /// <summary>"DON'T MOVE." is an order, not a task. It is shown big, once, and on every difficulty.</summary>
        public static bool IsOrder(string s) { if (string.IsNullOrEmpty(s) || !s.EndsWith(".", System.StringComparison.Ordinal)) return s == "RUN" || s == "DRIVE"; int letters = 0; foreach (char c in s) { if (char.IsLower(c)) return false; if (char.IsLetter(c)) letters++; } return letters >= 3; }
        float orderT = -1f; public void Order(string s) { if (string.IsNullOrEmpty(s)) { orderT = -1; order.Show(false); return; } orderText.Set(s); orderT = 0; order.Show(true); order.Op(0); }

        // ---- prompt
        string promptText; float promptHold = -1f; bool promptOld; public void PromptDirty() => promptOld = true;
        public void Prompt(string text, float hold, System.Func<GameAction, string> label)
        {
            if (text != promptText || promptOld)
            {
                promptText = text; promptOld = false; promptKeys.Clear(); VisualElement one = null; foreach (var p in PromptText.Parse(text, label)) { if (one == null || p.Key) promptKeys.Add(one = El.Div("row prompt-one")); one.Add(p.Key ? KeySign.Box(p.Text) : El.Txt(El.Safe(p.Text), "prompt-text")); } // a key and what it does stay on one line
                prompt.Show(promptKeys.childCount > 0);
            }
            if (hold != promptHold) { promptHold = hold; promptBar.style.visibility = hold > 0.001f ? Visibility.Visible : Visibility.Hidden; promptFill.PctW(Mathf.Clamp01(hold) * 100f); }
        }

        // ---- the way through a part without control: shown when he reaches for something, and while the tape runs forward
        float skipFor; string skipKey; bool skipOn, touch; /** it could be run forward now, and he has reached for something */ public bool SkipOn => skipOn; /** two thumbs: the button on the glass says it */ public void Touch(bool on) { touch = on; skip.Show(skipOn && !on); }
        public void Skip(bool possible, bool wake, bool running, float udt, System.Func<GameAction, string> label)
        {
            skipFor = !possible ? 0f : wake ? 2.8f : Mathf.Max(0f, skipFor - udt); bool on = possible && (running || skipFor > 0f); if (on != skipOn) { skipOn = on; skip.Show(on && !touch); } if (!on || touch) return;
            string k = label(GameAction.Skip); if (k != skipKey) { skipKey = k; skipKeys.Clear(); foreach (var p in PromptText.Parse(T.S("ui_skip_hint"), label)) skipKeys.Add(p.Key ? El.Div(p.Text.Length > 1 ? "key wide" : "key", El.Txt(p.Text, "key-text")) : El.Txt(El.Safe(p.Text), "prompt-text")); }
            skip.Op(running ? 1f : Mathf.Clamp01(skipFor * 2.5f)); skipKeys.Show(!running); skipMarks.Op(running ? 1f : .75f);
        }

        // ---- subtitles
        int subVersion = -1; float subSize = -1, subBack = -1; bool subNames;
        public void Subtitles(SubtitleFlow f, bool names, float size, float back)
        {
            if (f.Version == subVersion && size == subSize && back == subBack && names == subNames) return; subVersion = f.Version; subSize = size; subBack = back; subNames = names; subs.Clear(); if (size <= 0) return;
            foreach (var r in f.Rows) subs.Add(SubRow(r.Speaker, r.Text, names, size, back));
        }
        public static VisualElement SubRow(string who, string text, bool names, float size, float back)
        {
            bool cap = string.IsNullOrEmpty(who); var c = Pal.Speaker(who); string body = El.Safe(text); if (!cap && names) body = $"<color={El.Hex(c)}><b>{El.Safe(who)}</b></color>  " + body; else if (!cap && c != Color.white) body = $"<color={El.Hex(Color.Lerp(c, Color.white, .55f))}>{body}</color>";
            return El.Div("sub", El.Txt(body, cap ? "sub-text nobody" : "sub-text").Font(36f * size)).Fill(Pal.Under(back));
        }

        // ---- sound captions, placed around the picture where the sound comes from
        int capVersion = -1; readonly List<(VisualElement box, VisualElement arrow, CaptionFlow.Row row)> capRows = new(); readonly List<Rect> taken = new(); static readonly Vector2 CapRadius = new(690, 290);
        public void Captions(CaptionFlow f, Vector3 eye, Vector3 forward, float size, float back, Vector2 screen)
        {
            if (f.Version != capVersion)
            {
                capVersion = f.Version; caps.Clear(); capRows.Clear();
                foreach (var r in f.Rows)
                {
                    var arrow = r.Placed ? Shapes.Chevron("cap-arrow") : null; var box = El.Div("cap", El.Div("cap-box", arrow, El.Txt(El.Safe(r.Text) + (r.Count is > 1 and < 6 ? $"  <b>x{r.Count}</b>" : ""), "cap-text").Font(26f * size)).Fill(Pal.Under(Mathf.Max(.5f, back)))); caps.Add(box); capRows.Add((box, arrow, r));
                }
            }
            if (capRows.Count == 0) return; taken.Clear(); for (int i = 0; i < subs.childCount; i++) taken.Add(Place(subs[i])); if (parts.visible) { taken.Add(Place(taskRows)); taken.Add(Place(promptKeys.parent)); } taken.Add(Place(toastText)); taken.Add(Options); if (orderT >= 0) taken.Add(Place(orderText));
            for (int i = 0; i < capRows.Count; i++)
            {
                var (box, arrow, r) = capRows[i]; var big = box[0].worldBound.size; if (!(big.x > 0f)) big = Vector2.zero; var at = WordRoom.Caption(CaptionPoint(r.Placed ? SoundDirection.Angle(eye, forward, r.Pos) : (float?)null, screen, Thumbs), big, screen, taken); taken.Add(new Rect(at - big / 2f, big));
                box.Move(at.x, at.y); if (r.Placed) { var side = SoundDirection.Of(eye, forward, r.Pos); arrow.Turn(side == SoundDirection.Side.Above ? 0 : side == SoundDirection.Side.Below ? 180 : SoundDirection.Angle(eye, forward, r.Pos)); }
                box.Op(big == Vector2.zero ? 0f : Mathf.Clamp01(r.Left * 3f));
            }
        }
        public static Vector2 CaptionPoint(float? angle, Vector2 screen, float hands = 0f)
        {
            var c = new Vector2(screen.x / 2, screen.y * .47f); if (angle == null) return new Vector2(c.x, screen.y * .72f);
            float a = angle.Value * Mathf.Deg2Rad, rx = Mathf.Max(60f, Mathf.Min(CapRadius.x, screen.x / 2 - 210 - hands)); return new Vector2(c.x + Mathf.Sin(a) * rx, c.y - Mathf.Cos(a) * CapRadius.y);
        }

        // ---- toast
        float toastLeft; public void Toast(string s, float seconds) { if (string.IsNullOrEmpty(s)) { toastLeft = 0; toast.Show(false); return; } toastText.Set(El.Safe(s)); toastLeft = Mathf.Max(seconds * Reader.Time, OneWatching.Line.Reading(s)); toast.Show(true); toast.Op(1); }

        // ---- title card: letters of a mall sign that come on one after the other; one of them is always late
        float titleT = -1, titleLen; bool titleCalm;
        public void Title(string small, string big, float seconds, bool calm)
        {
            titleT = 0; titleLen = seconds; titleCalm = calm; titleSmall.Set(small ?? ""); titleSmall.Show(!string.IsNullOrEmpty(small)); titleLine.Clear(); letters.Clear(); letterAt.Clear(); titlePlain.Show(false); big ??= "";
            var g = new System.Random(big.Length * 31 + (small?.Length ?? 0)); int late = -1, n = 0; foreach (char c in big) if (c != ' ') n++; if (n > 3) late = 1 + g.Next(n - 2); int k = 0;
            foreach (var word in big.Split(' '))
            {
                var w = El.Div("title-word"); foreach (char c in word) { var l = El.Txt(c.ToString(), "sign title-big off"); w.Add(l); letters.Add(l); letterAt.Add(calm ? 0 : k == late ? Mathf.Min(1.7f, seconds * .45f) : .15f + (float)g.NextDouble() * .5f + k * .018f); k++; } titleLine.Add(w);
            }
            title.Show(true); title.Op(1); TickTitle(0);
        }
        public bool TitleBusy => titleT >= 0;
        public void EndTitle() { titleT = -1; title.Show(false); }
        void TickTitle(float dt)
        {
            if (titleT < 0) return; titleT += dt; if (titleT >= titleLen) { EndTitle(); return; }
            for (int i = 0; i < letters.Count; i++) { float t = titleT - letterAt[i]; bool lit = t > 0 && (titleCalm || !(t > .05f && t < .11f || t > .17f && t < .20f)); letters[i].Is("off", !lit); }
            title.Op(Mathf.Clamp01((titleLen - titleT) / .45f) * (titleCalm ? Mathf.Clamp01(titleT / .5f) : 1f));
        }

        // ---- bars
        float bars; bool barsOn; public void Letterbox(bool on) => barsOn = on; public bool BarsOn => barsOn;

        // ---- marker of the easiest difficulty
        public void Marker(bool on, Vector2 pos, float metres, bool edge) { marker.Show(on); if (!on) return; marker.Move(pos.x, pos.y); markerText.Set(Mathf.RoundToInt(metres) + " m"); marker.Op(metres < 2.5f ? .25f : edge ? .6f : .9f); }
        public void CenterDot(bool on) => dot.Show(on);

        // ---- speedrun
        public void Run(bool on, double t, SplitBook book, System.Func<string, string> name)
        {
            run.Show(on); tasks.Is("timed", on); tasks.Is("rows", on && book is { Rows: { Count: > 0 } }); tasks.style.marginTop = on ? Mathf.Max(0f, zoomed - 1f) * (book is { Rows: { Count: > 0 } } ? 206f : 58f) : 0f; /* the clock above them grows as well */ if (!on) return; runTime.Set(Num.Run(t)); int n = book?.Rows.Count ?? 0; if (runSplits.childCount == Mathf.Min(4, n) && (string)runSplits.userData == n.ToString()) return; runSplits.userData = n.ToString(); runSplits.Clear();
            for (int i = Mathf.Max(0, n - 4); i < n; i++) { var r = book.Rows[i]; runSplits.Add(El.Div("split", El.Txt(name(r.Id), "split-name"), El.Txt(r.Delta.HasValue ? Num.Delta(r.Delta.Value) : "", r.Delta.HasValue && r.Delta < 0 ? "split-delta ahead" : "split-delta"), El.Txt(Num.Run(r.Time), "split-time"))); }
        }

        // ---- audience vote
        public void Vote(string q, string[] options, int[] counts, float left)
        {
            bool on = !string.IsNullOrEmpty(q) && options != null; asks = on; vote.Show(on); if (!on) return; voteTitle.Set(q); voteLeft.Set(T.S("ui_vote_left", Mathf.CeilToInt(left))); int total = 0; if (counts != null) foreach (var c in counts) total += c;
            while (voteRows.childCount > options.Length) voteRows[voteRows.childCount - 1].RemoveFromHierarchy(); while (voteRows.childCount < options.Length) voteRows.Add(El.Div("vote-row", El.Div("vote-fill"), El.Txt("", "vote-name"), El.Txt("", "vote-count")));
            for (int i = 0; i < options.Length; i++) { int c = counts != null && i < counts.Length ? counts[i] : 0; var r = voteRows[i]; r[0].PctW(total > 0 ? c * 100f / total : 0); ((Label)r[1]).Set($"{i + 1}  {El.Safe(options[i])}"); ((Label)r[2]).Set(Num.Group(c)); }
        }

        /// <param name="dt">game time: subtitles and tasks wait while the game is paused</param>
        public void Tick(float dt, bool live)
        {
            if (taskRows.childCount > 0) { taskAge += dt; float a = taskAge < .3f ? taskAge / .3f : Mathf.Lerp(1f, .9f, Mathf.Clamp01((taskAge - 9f) / 1.5f)); taskRows.Op(a); }
            if (orderT >= 0) { orderT += dt; order.Op(orderT < .1f ? orderT * 10 : orderT < 3.6f ? 1 : Mathf.Clamp01(1 - (orderT - 3.6f) / .8f)); if (orderT > 4.4f) Order(null); }
            if (toastLeft > 0) { toastLeft -= dt; if (toastLeft <= 0) toast.Show(false); else if (toastLeft < .3f) toast.Op(toastLeft / .3f); }
            float want = barsOn ? 1 : 0; if (bars != want) { bars = Mathf.MoveTowards(bars, want, dt * 1.8f); float k = bars * bars * (3 - 2 * bars); barTop.PctH(k * 11f); barBottom.PctH(k * 11f); } chat.Show(live); MakeRoom();
        }
        /// <summary>Title cards also run while the rest is hidden.</summary>
        public void Letters(float dt) => TickTitle(dt);
        public void ResetPlay() { Order(null); Toast(null, 0); EndTitle(); Marker(false, default, 0, false); Prompt(null, 0, null); Tasks(null); Letterbox(false); }
    }

    /// <summary>Options. Number keys, arrows, mouse. The line above the list is the time that is left.</summary>
    public sealed class ChoiceView : Page
    {
        readonly VisualElement left, list, all; float time, total, stands = -1f; public int Result = -1; public bool Done; public override bool Wraps => true;
        public ChoiceView(string[] options, float timeout) : base("choice")
        {
            time = total = timeout; Add(all = El.Div("choice-all")); all.Add(left = El.Div("choice-left", El.Div("choice-left-fill"))); left.style.visibility = timeout > 0 ? Visibility.Visible : Visibility.Hidden; all.Add(list = El.Div("choice-list"));
            for (int i = 0; i < options.Length; i++) { int n = i; var row = El.Div("choice-row", El.Txt((i + 1).ToString(), "choice-key"), El.Txt(El.Safe(options[i]), "choice-text")).In(list); Button(row, () => End(n)); }
        }
        /// <summary>The size of the texts, and above what is being said.</summary>
        public void Stand(float size, float subsTop, float high) { all.Zoom(size); float foot = Mathf.Max(218f, high - subsTop + 2f * WordRoom.Gap); if (foot == stands) return; stands = foot; style.paddingBottom = foot; }
        public Rect Place { get { var r = all.worldBound; r.position -= worldBound.position; return r.width > 0f ? r : default; } }
        void End(int i) { if (Done) return; Done = true; Result = i; }
        public override bool Cancel() => false;
        float open; public override void Tick(float dt) => open += dt; /** the key that opened a door a moment ago must not answer a question */ public override void Submit() { if (open > .3f) base.Submit(); }
        public override void Digit(int n) { if (n >= 1 && n <= Items.Count) End(n - 1); }
        /// <param name="gameDt">choices run on game time: the pause menu stops them</param>
        public void TickGame(float gameDt) { if (total <= 0 || Done) return; time -= gameDt; left[0].PctW(Mathf.Clamp01(time / total) * 100f); if (time <= 0) End(-1); }
        public void Pick(int i) => End(Mathf.Clamp(i, 0, Items.Count - 1));
    }
}
