// What is on screen and for how long: subtitles, captions, chat, the menu number, credits that move. No scene access.
using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.UI
{
    /// <summary>What is being said. Nobody in this game can be understood by ear, so no line may leave before it can be read: a new line stands under the old one until the old one has had its time, and he reads one after the other, not both at once.</summary>
    public sealed class SubtitleFlow
    {
        public sealed class Row { public string Speaker, Text; public float Left; /** seconds it still needs to be read */ public float Read; internal readonly Queue<(string text, float seconds)> Next = new(); internal float Needs { get { float n = Mathf.Max(0f, Read); foreach (var x in Next) n += SubtitleSplit.ReadTime(x.text); return n; } } }
        public const int MaxRows = 3; const float AfterCut = 1.8f; readonly List<Row> rows = new(); readonly List<Row> waiting = new(); public IReadOnlyList<Row> Rows => rows; public int Waiting => waiting.Count; public int Version { get; private set; }
        /// <summary>Seconds he still needs for all that has been said.</summary>
        public float Behind { get { float n = Above; foreach (var x in waiting) n += x.Needs; return n; } } float Above { get { float n = 0f; foreach (var x in rows) n = Mathf.Max(n, x.Needs); return n; } }
        void Put(Row r) { r.Read += Above; r.Left = Mathf.Max(r.Left, r.Read); rows.Add(r); }
        public void Say(string speaker, string text, float seconds, int maxChars)
        {
            var parts = SubtitleSplit.Split(text, Mathf.Max(0.5f, seconds), maxChars); if (parts.Count == 0) return; speaker ??= ""; string whole = parts[0].text;
            rows.RemoveAll(x => x.Text == whole && x.Next.Count == parts.Count - 1); // the same words again (a ping, or two modules announcing one line) are one line
            foreach (var x in rows) if (x.Speaker == speaker) Hurry(x); rows.RemoveAll(x => x.Speaker == speaker && x.Left <= 0f); // he has begun a new sentence: the old one goes as soon as it has been read
            var r = new Row { Speaker = speaker, Text = whole, Left = parts[0].seconds, Read = SubtitleSplit.ReadTime(whole) }; for (int i = 1; i < parts.Count; i++) r.Next.Enqueue(parts[i]);
            if (rows.Count >= MaxRows) { int i = rows.FindIndex(x => x.Needs <= 0f); if (i >= 0) rows.RemoveAt(i); else foreach (var x in rows) Hurry(x); }
            if (rows.Count < MaxRows && waiting.Count == 0) Put(r); else waiting.Add(r); Version++;
        }
        static void Hurry(Row r) { r.Left = Mathf.Min(r.Left, Mathf.Max(0f, r.Read)); if (r.Next.Count == 0) return; var a = r.Next.ToArray(); r.Next.Clear(); foreach (var (t, s) in a) r.Next.Enqueue((t, Mathf.Min(s, SubtitleSplit.ReadTime(t)))); }
        /// <summary>The scene is over, he is dead, the menu: gone at once.</summary>
        public void Clear() { waiting.Clear(); if (rows.Count == 0) return; rows.Clear(); Version++; }
        /// <summary>The voice was cut off in the middle. What was on screen may still be read, and a line that began while there was no room for it comes after; what was not said yet is not shown.</summary>
        public void Release() { foreach (var r in waiting) { r.Next.Clear(); r.Left = r.Read; } foreach (var r in rows) { r.Next.Clear(); r.Read = Mathf.Min(r.Read, AfterCut * Reader.Time); r.Left = Mathf.Min(r.Left, Mathf.Max(0f, r.Read)); } Drop(); }
        void Drop() { if (rows.RemoveAll(x => x.Left <= 0f && x.Next.Count == 0) > 0) Version++; }
        public void Tick(float dt)
        {
            for (int i = rows.Count - 1; i >= 0; i--)
            {
                var r = rows[i]; r.Left -= dt; r.Read -= dt; if (r.Left > 0) continue; Version++;
                if (r.Next.Count > 0) { var n = r.Next.Dequeue(); r.Text = n.text; r.Left += n.seconds; r.Read = SubtitleSplit.ReadTime(n.text); } else rows.RemoveAt(i);
            }
            while (waiting.Count > 0 && rows.Count < MaxRows) { var w = waiting[0]; waiting.RemoveAt(0); Put(w); Version++; }
        }
    }

    /// <summary>Sound captions. The same sound again refreshes its row and counts up: three scrapes are three steps, and a deaf player must be able to count them.</summary>
    public sealed class CaptionFlow
    {
        public sealed class Row { public string Id, Text; public bool Placed; public Vector3 Pos; public float Left; public int Count; }
        public const int MaxRows = 4; readonly List<Row> rows = new(); public IReadOnlyList<Row> Rows => rows; public int Version { get; private set; }
        public void Add(string id, string text, Vector3? pos, float seconds)
        {
            var r = rows.Find(x => x.Id == id) ?? rows.Find(x => x.Text == text); /* the scene and the ear may both tell of the same sound, each with its own line */ if (r == null) { if (rows.Count >= MaxRows) { int old = 0; for (int i = 1; i < rows.Count; i++) if (rows[i].Left < rows[old].Left) old = i; rows.RemoveAt(old); } rows.Add(r = new Row { Id = id }); } // the one that is nearly over goes, not the scrape that was heard first and is still coming
            r.Text = text; r.Placed = pos.HasValue; r.Pos = pos ?? default; r.Left = Mathf.Max(seconds, Line.Reading(text)); r.Count++; Version++;
        }
        public void Tick(float dt) { for (int i = rows.Count - 1; i >= 0; i--) if ((rows[i].Left -= dt) <= 0) { rows.RemoveAt(i); Version++; } }
        public void Clear() { if (rows.Count > 0) { rows.Clear(); Version++; } }
    }

    /// <summary>The visible part of the chat. Lines that matter (story, the numbers account) are never pushed out by the crowd before they can be read.</summary>
    public sealed class ChatWindow
    {
        public sealed class Row { public string User, Text; public Color? Color; public float Age, Hold; public bool Quiet; public float Alpha { get { float left = Hold - Age; return left >= 1.5f ? 1f : Mathf.Max(0, left / 1.5f); } } }
        readonly List<Row> rows = new(), all = new(); public IReadOnlyList<Row> Rows => rows; /** everything said, for the phone; newest last */ public IReadOnlyList<Row> History => all; public int Version { get; private set; }
        public int MaxRows = 6; public const int MaxHistory = 120;
        /// <summary>People read about 15 characters a second; nothing leaves before that, however fast the room is.</summary>
        public static float ReadTime(string text) => (2.2f + (text?.Length ?? 0) / 15f) * Reader.Time;
        /// <param name="quiet">almost nobody is watching: every message is an event and stays longer</param>
        public void Add(string user, string text, Color? color, bool quiet)
        {
            var r = new Row { User = user, Text = text, Color = color, Quiet = quiet, Hold = quiet ? Mathf.Max(9f, ReadTime(text) + 5f) : Mathf.Max(6.5f, ReadTime(text) + 2f) };
            rows.Add(r); all.Add(r); if (all.Count > MaxHistory) all.RemoveAt(0); Version++;
            while (rows.Count > MaxRows)
            {
                int i = rows.FindIndex(x => x != asked && (!x.Quiet || x.Age > ReadTime(x.Text))); if (i < 0 || i == rows.Count - 1) i = 0; rows.RemoveAt(i);
            }
        }
        public void Tick(float dt) { for (int i = rows.Count - 1; i >= 0; i--) { rows[i].Age += dt; if (rows[i].Age >= rows[i].Hold) { rows.RemoveAt(i); Version++; } } }
        Row asked; /// <summary>A question that waits for an answer stays to be read: the last message does not fade as long as the key stands under it.</summary>
        public void Keep(bool waits) { if (!waits) { asked = null; return; } if (asked == null || !rows.Contains(asked)) asked = rows.Count > 0 ? rows[rows.Count - 1] : null; if (asked != null) asked.Hold = Mathf.Max(asked.Hold, asked.Age + 2f); }
        public void ClearScreen() { if (rows.Count > 0) { rows.Clear(); Version++; } }
        public void Forget() { rows.Clear(); all.Clear(); Version++; }
    }

    /// <summary>The number on the main menu. 1 is the player. It is 0 while the player looks at another window, 0 after The Viewer until a new run starts,
    /// 2 while a partner waits, and after Viral millions of people leave one by one until only the player is left. It never explains itself.</summary>
    public sealed class MenuNumber
    {
        public const int Viral = 40118002; double crowd; public int Value { get; private set; } = 1; public bool Draining => crowd > 1;
        public void StartViral() { crowd = Viral; }
        public bool Tick(float dt, bool focused, bool stoppedWatching, bool partner)
        {
            int old = Value;
            if (crowd > 1) { crowd -= Math.Max(crowd * (1 - Math.Exp(-dt * 0.42)), dt * 1.6); if (crowd < 1) crowd = 1; }
            Value = !focused ? 0 : crowd > 1 ? (int)Math.Ceiling(crowd) : partner ? 2 : stoppedWatching ? 0 : 1;
            return Value != old;
        }
    }

    /// <summary>The credits screen that moves with the mouse. It gives way, then swings back like a picture on glass, and remembers how much the player has moved it.</summary>
    public sealed class ScreenNudge
    {
        public const float MaxOffset = 150f, NoticeTravel = 420f; public Vector2 Offset { get; private set; } Vector2 vel; public float Travel { get; private set; } float active; public bool Noticed => Travel >= NoticeTravel && active >= 0.7f;
        /// <param name="input">mouse or stick movement this frame in reference pixels</param>
        public void Tick(Vector2 input, float dt)
        {
            if (dt <= 0) return; float m = input.magnitude; if (m > 0.4f) { Travel += Mathf.Min(m, 60f); active += dt; }
            var o = Offset + input * 0.32f; vel += (-o * 26f - vel * 7.5f) * Mathf.Min(dt, 0.05f); o += vel * Mathf.Min(dt, 0.05f); Offset = Vector2.ClampMagnitude(o, MaxOffset);
        }
        public void Reset() { Offset = vel = default; Travel = active = 0; }
    }

    /// <summary>Splits of the current run against the best one.</summary>
    public sealed class SplitBook
    {
        public struct Row { public string Id; public double Time; public double? Delta; public bool Gold; }
        readonly List<Row> rows = new(); readonly Dictionary<string, double> best; public IReadOnlyList<Row> Rows => rows; public SplitBook(Dictionary<string, double> best = null) { this.best = best ?? new(); }
        public bool Add(string id, double time)
        {
            if (string.IsNullOrEmpty(id) || rows.Exists(r => r.Id == id)) return false;
            bool has = best.TryGetValue(id, out var b); rows.Add(new Row { Id = id, Time = time, Delta = has ? time - b : null, Gold = has && time < b }); return true;
        }
        /// <summary>From the times the speedrun mode keeps.</summary>
        public static SplitBook From(IReadOnlyList<SplitInfo> l) { var b = new SplitBook(); if (l != null) foreach (var s in l) b.rows.Add(new Row { Id = s.BeatId, Time = s.Time, Delta = s.HasDelta ? s.Delta : (double?)null, Gold = s.Best }); return b; }
        public Dictionary<string, double> Times() { var d = new Dictionary<string, double>(); foreach (var r in rows) d[r.Id] = r.Time; return d; }
    }

    /// <summary>Clock on Danny's phone. It moves with the story, not with the player's patience.</summary>
    public static class PhoneClock
    {
        // minute of the evening of June 14, counted from noon. The clock runs in real time from each scene on, but never past the next one. The plan of the night (layout.json, steps) knows better when it has the scene
        static readonly (string beat, int minute)[] evening =
        {
            ("c0.01", 245), ("c0.02", 250), ("c0.03", 265), ("c1.01", 340), ("c1.02", 360), ("c1.21", 390), ("c1.03", 420), ("c1.07", 505), ("c1.08", 530), ("c1.09", 585), ("c1.10", 640), ("c1.11", 680), ("c1.12", 701),
            ("c2.01", 702), ("c2.21", 705), ("c2.02", 710), ("c2.03", 715), ("c2.04", 720), ("c2.05", 727), ("c2.06", 735), ("c2.22", 739), ("c2.07", 744), ("c2.23", 749), ("c2.08", 751), ("c2.09", 755), ("c2.10", 764),
            ("c3.01", 770), ("c3.02", 776), ("c3.03", 784), ("c3.21", 792), ("c3.04", 800), ("c3.05", 808), ("c3.06", 813), ("c3.07", 818), ("c3.08", 827), ("c3.09", 830), ("c3.10", 836), ("c3.11", 842),
            ("c4.01", 844), ("c4.02", 848), ("c4.03", 854), ("c4.04", 858), ("c4.05", 864), ("c4.06", 869), ("c4.21", 873), ("c4.07", 880), ("c4.08", 890), ("c4.22", 893), ("c4.23", 895), ("c4.24", 902), ("c4.25", 907), ("c4.09", 912), ("c4.10", 912),
            ("c5.21", 1000), ("c5.01", 1003), ("c5.02", 1005), ("c5.03", 1008), ("c5.04", 1010), ("c5.05", 1016), ("c5.06", 1021), ("c5.07", 1024),
        };
        static readonly Dictionary<string, int> at = new(); static readonly List<int> all = new(); static int last; static string before;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() => Use(null); static PhoneClock() => Use(null);
        /// <summary>Scenes with their time as the plan writes it: "c2.05", "00:07"; "c1.03-06" begins at c1.03. What is no time of this night is left out.</summary>
        public static void Use(IEnumerable<(string id, string clock)> plan)
        {
            at.Clear(); foreach (var (b, m) in evening) at[b] = m; if (plan != null) foreach (var (id, clock) in plan) if (id != null && id.StartsWith("c", StringComparison.Ordinal) && Parse(clock) is { } m) at[id.Split('-')[0]] = m;
            all.Clear(); all.AddRange(at.Values); all.Sort(); last = at["c0.01"]; before = null;
        }
        static int? Parse(string clock)
        {
            var p = clock?.Split(':'); if (p == null || p.Length != 2 || !int.TryParse(p[0], out int h) || !int.TryParse(p[1], out int m) || h is < 0 or > 23 || m is < 0 or > 59) return null; return (h + 12) % 24 * 60 + m;
        }
        /// <summary>A scene without a time of its own does not move the clock. One that goes on from an earlier scene (c1.04 from c1.03) begins at what the clock showed when that one ended, never at the beginning of it again.</summary>
        public static int Minute(string beat, float secondsInBeat)
        {
            string s = Beats.Short(beat); bool goesOn = false; if (!at.TryGetValue(s, out int from)) { string k = Early(s); if (k == null) return last; from = at[k]; goesOn = before != null && string.CompareOrdinal(before, k) >= 0 && string.CompareOrdinal(before, s) <= 0; } before = s;
            int next = from + 21, same = 0; foreach (int m in all) if (m == from) same++; else if (m > from) { next = Math.Min(next, m); break; } if (same > 1) next = from + 1; // two scenes at one time: it stands
            int now = Mathf.Min(from + (int)(Mathf.Max(0, secondsInBeat) / 60f), next - 1); return last = goesOn && last >= from && last < next ? Mathf.Max(now, last) : now;
        }
        /// <summary>In the day the scenes are numbered as they come: c1.05 goes on from c1.03.</summary>
        static string Early(string s)
        {
            if (string.CompareOrdinal(s, "c0") < 0 || string.CompareOrdinal(s, "c1.2") >= 0) return null; string best = null; foreach (var k in at.Keys) if (string.CompareOrdinal(k, s) <= 0 && (best == null || string.CompareOrdinal(k, best) > 0)) best = k; return best;
        }
        public static string Text(int minute) { int h = (12 + minute / 60) % 24; int h12 = h % 12 == 0 ? 12 : h % 12; return $"{h12}:{minute % 60:00}"; }
        public static bool Morning(int minute) => minute >= 720;
        /// <summary>Camera battery in chapter 1: 97 % at the start, 84 % when it dies. The number is right; the camera dies anyway.</summary>
        public static int CameraBattery(int minute) => Mathf.RoundToInt(Mathf.Lerp(97, 84, Mathf.InverseLerp(at["c1.01"], at["c1.12"], minute)));
    }

    /// <summary>"note_4", "4", "n04", "note_04_stock_count" -> 4. The code note of c4.01 is 11.</summary>
    public static class NoteIds
    {
        public const int Count = 11;
        public static int Parse(string id)
        {
            if (string.IsNullOrEmpty(id) || id.Length > 2 && id[0] == 'c' && char.IsDigit(id[1]) && id[2] == '_') return 0; /* "c1_07_note_02" is a paper of a chapter, not number one */ int i = 0; while (i < id.Length && !char.IsDigit(id[i])) i++;
            if (i == id.Length) return id.IndexOf("code", StringComparison.OrdinalIgnoreCase) >= 0 || id.IndexOf("security", StringComparison.OrdinalIgnoreCase) >= 0 ? 11 : 0;
            int n = 0; while (i < id.Length && char.IsDigit(id[i]) && n < 1000) n = n * 10 + (id[i++] - '0'); return n >= 1 && n <= Count ? n : 0;
        }
    }

    /// <summary>Arrow keys and d-pad: the nearest item in that direction. Items straight ahead win over closer ones off to the side; at the edge the row wraps.</summary>
    public static class NavMap
    {
        public static int Next(IReadOnlyList<Rect> r, int from, Vector2Int dir, bool wrap = true)
        {
            if (r.Count == 0) return -1; if (from < 0 || from >= r.Count) return 0; if (dir == Vector2Int.zero) return from;
            int best = -1; float bestCost = float.MaxValue; var a = r[from]; bool h = dir.x != 0;
            for (int i = 0; i < r.Count; i++)
            {
                if (i == from) continue; var b = r[i]; float along = h ? (b.center.x - a.center.x) * dir.x : (b.center.y - a.center.y) * dir.y; if (along < 2f) continue;
                float off = h ? Gap(a.yMin, a.yMax, b.yMin, b.yMax) : Gap(a.xMin, a.xMax, b.xMin, b.xMax), side = Mathf.Abs(h ? b.center.y - a.center.y : b.center.x - a.center.x);
                if (h && off > a.height * 1.5f) continue; // left/right never jumps to another line far away
                float c = along + off * 4f + side * 0.35f; if (c < bestCost) { bestCost = c; best = i; }
            }
            if (best >= 0 || !wrap) return best < 0 ? from : best;
            float far = 0; int w = from;
            for (int i = 0; i < r.Count; i++)
            {
                if (i == from) continue; var b = r[i]; float off = h ? Gap(a.yMin, a.yMax, b.yMin, b.yMax) : Gap(a.xMin, a.xMax, b.xMin, b.xMax); if (off > 0) continue;
                float back = h ? (a.center.x - b.center.x) * dir.x : (a.center.y - b.center.y) * dir.y; if (back > far) { far = back; w = i; }
            }
            return w;
        }
        static float Gap(float a0, float a1, float b0, float b1) => Mathf.Max(0, Mathf.Max(a0, b0) - Mathf.Min(a1, b1));
    }
}
