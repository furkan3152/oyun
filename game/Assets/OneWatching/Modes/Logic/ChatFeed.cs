using System;
using System.Collections.Generic;
namespace OneWatching.Modes
{
    /// <summary>People in chat, for the length of a stream. Only numbers made from the login are kept, never the name.</summary>
    public sealed class Audience
    {
        readonly Dictionary<ulong, double> last = new(); readonly List<ulong> old = new(); double swept; public const double Window = 600; const int Max = 20000;
        public static ulong Key(string login) { ulong h = 14695981039346656037; if (login != null) foreach (char c in login) { h ^= c; h *= 1099511628211; } return h; }
        public void Seen(ulong key, double now) { if (last.Count < Max || last.ContainsKey(key)) last[key] = now; if (now - swept > 20) Sweep(now); }
        void Sweep(double now) { swept = now; old.Clear(); foreach (var kv in last) if (now - kv.Value > Window) old.Add(kv.Key); foreach (var k in old) last.Remove(k); }
        /// <summary>People who wrote in the last ten minutes.</summary>
        public int Chatters(double now) { Sweep(now); return last.Count; }
        /// <summary>Reading chat without a login gives no viewer number. The streamer can type it in; otherwise it is guessed from the people who write (about one in five).</summary>
        public int Viewers(double now, float typed) => typed > 0 ? (int)typed : Math.Max(1, Chatters(now) * 5);
        public void Clear() => last.Clear();
    }

    /// <summary>
    /// Attention is food, also from chat. While Peeky is on screen, every person who writes "look" or his name feeds him.
    /// It counts people, not messages, so spam does nothing, and it is measured against the size of the audience, so ten viewers matter as much as ten thousand.
    /// Chat alone can never finish the job: it stops below the level where he comes for you, and two chats together stop at the same level.
    /// </summary>
    public sealed class ChatHunger
    {
        public const float MaxPerSecond = 0.16f, ChatCeiling = 0.8f; public const double Memory = 5, KillWindow = 25; const double History = 90; const int Max = 20000;
        struct Span { public double From, To; } readonly List<Span> visible = new(); bool on; readonly Dictionary<ulong, double> feeders = new(); readonly List<ulong> old = new();
        /// <summary>Call every frame. delay = seconds between the game and what viewers see.</summary>
        public void Visible(bool now, double t)
        {
            if (now) { if (!on) visible.Add(new Span { From = t, To = t }); else { var s = visible[visible.Count - 1]; s.To = t; visible[visible.Count - 1] = s; } } on = now; while (visible.Count > 0 && t - visible[0].To > History) visible.RemoveAt(0);
        }
        /// <summary>Was he on the stream when this viewer started typing?</summary>
        public bool WasVisible(double t, double delay, double typing = 3) { double b = t - delay, a = b - typing; foreach (var s in visible) if (s.From <= b && s.To >= a) return true; return false; }
        public static bool Feeds(string text)
        {
            if (string.IsNullOrEmpty(text)) return false; var s = NameFilter.Fold(text, true);
            return HasWord(s, "look") || s.Contains("peeky") || s.Contains("peek");
        }
        static bool HasWord(string s, string w) { int i = -1; while ((i = s.IndexOf(w, i + 1, StringComparison.Ordinal)) >= 0) if (i == 0 || s[i - 1] == ' ') return true; return false; } // look, looks, lookie, "dont look" too: saying it is enough
        public bool Message(ulong who, string text, double t, double delay) { if (!Feeds(text) || !WasVisible(t, delay) || (feeders.Count >= Max && !feeders.ContainsKey(who))) return false; feeders[who] = t; return true; }
        /// <summary>Attention to add per second, 0..MaxPerSecond.</summary>
        public float Rate(double t, int chatters, float strength)
        {
            old.Clear(); int n = 0; foreach (var kv in feeders) { if (t - kv.Value <= Memory) n++; else if (t - kv.Value > KillWindow) old.Add(kv.Key); } foreach (var k in old) feeders.Remove(k);
            if (n == 0 || strength <= 0) return 0; float need = Math.Max(2f, chatters * 0.25f); return MaxPerSecond * Math.Min(1f, strength) * Math.Min(1f, n / need);
        }
        /// <summary>One raise of the counter is worth this much of his attention, and nobody's chat may take the last of them: two chats at once are asked the same question.</summary>
        public const float Bite = .21f; public static bool MayBite(float attention) => attention <= ChatCeiling - Bite;
        /// <summary>Two players: what a chat makes of the time its own player has to be stared at. Half of it at the very most, and only for the one whose chat it is.</summary>
        public static float Dwell(float rate) => 1f - .5f * Math.Min(1f, Math.Max(0f, rate / MaxPerSecond));
        /// <summary>Scenes in which chat stays outside: it does not feed him, and nobody reads it there.</summary>
        public static bool Quiet(string beat)
        {
            if (string.IsNullOrEmpty(beat)) return true; string b = Beats.Short(beat); foreach (var q in quiet) if (q == b) return true;
            return b.StartsWith("c5.", StringComparison.Ordinal) ? string.CompareOrdinal(b, "c5.04") >= 0 && b != "c5.21" : b.StartsWith("end.", StringComparison.Ordinal) || b.StartsWith("ep.", StringComparison.Ordinal);
        }
        static readonly string[] quiet = { "c0.01", "c1.07", "c2.03", "c3.05", "c3.10", "c4.07", "c4.08", "c4.09", "c4.10", "c4.22", "co1.08", "co2.08", "co3.02", "co3.04", "co3.06", "co3.07", "co3.08" };
        /// <summary>People whose words fed him shortly before the end.</summary>
        public int Recent(double t) { int n = 0; foreach (var v in feeders.Values) if (t - v <= KillWindow) n++; return n; }
        public void Clear() { visible.Clear(); feeders.Clear(); on = false; }
    }

    /// <summary>How much of a fast chat reaches the screen. A small chat is shown whole; a big one is sampled, newest first.</summary>
    public sealed class ChatPace<T>
    {
        readonly Random rng; readonly List<T> bucket = new(); double next; int offered; public ChatPace(int seed) => rng = new Random(seed);
        /// <summary>Lines per second for a number of viewers: 1.2 at ten, about 3 at a thousand, never more than 4.</summary>
        public static double PerSecond(int viewers) => Math.Min(4.0, 0.6 + 0.8 * Math.Log10(Math.Max(1, viewers) + 1) * (viewers < 100 ? 0.75 : 1.0));
        public void Offer(T item) { const int size = 6; offered++; if (bucket.Count < size) bucket.Add(item); else { int i = rng.Next(offered); if (i < size) bucket[i] = item; } }
        public bool Take(double now, int viewers, out T item) { item = default; if (bucket.Count == 0 || now < next) return false; item = bucket[0]; bucket.RemoveAt(0); if (bucket.Count == 0) offered = 0; next = Math.Max(next + 1 / PerSecond(viewers), now); return true; }
        public void Remove(Predicate<T> match) => bucket.RemoveAll(match); public void Clear() { bucket.Clear(); offered = 0; }
    }

    /// <summary>One person, one vote; the last one counts. The window is moved by the stream delay, so late viewers are not cut off.</summary>
    public sealed class VoteTally
    {
        public string Prompt { get; private set; } public string[] Options { get; private set; } public int[] Counts { get; private set; } double from, to, shownEnd; readonly Dictionary<ulong, int> by = new(); const int Max = 20000; double[] reached; public bool Open { get; private set; }
        public void Start(string prompt, string[] options, float seconds, double now, double delay) { if (options == null || options.Length < 2 || options.Length > 9) throw new ArgumentException("a vote needs 2 to 9 options"); Prompt = prompt; Options = options; Counts = new int[options.Length]; reached = new double[options.Length]; by.Clear(); from = now; shownEnd = now + seconds; to = shownEnd + delay; Open = true; }
        /// <summary>Accepts "2", "#2", "!2", "2!", "2 2 2", or the option written out.</summary>
        public static int Parse(string text, string[] options)
        {
            if (string.IsNullOrWhiteSpace(text) || text.Length > 60) return -1; var s = text.Trim().ToLowerInvariant();
            for (int i = 0; i < options.Length; i++) if (s == options[i].ToLowerInvariant()) return i;
            s = s.TrimStart('#', '!'); int v = -1; foreach (var p in s.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)) { var q = p.TrimEnd('!', '.', '?'); if (q.Length != 1 || q[0] < '1' || q[0] > '9') return -1; int k = q[0] - '1'; if (v >= 0 && v != k) return -1; v = k; }
            return v >= 0 && v < options.Length ? v : -1;
        }
        public bool Vote(ulong who, string text, double now)
        { if (!Open || now < from || now > to) return false; int v = Parse(text, Options); if (v < 0) return false; if (by.TryGetValue(who, out int o)) { if (o == v) return true; Counts[o]--; } else if (by.Count >= Max) return true; by[who] = v; Counts[v]++; reached[v] = now; return true; }
        /// <summary>Closes when time is up. Winner is -1 when nobody voted. In a tie, whoever got there first wins.</summary>
        public bool Tick(double now, out int winner) { winner = -1; if (!Open || now < to) return false; Open = false; winner = Leader(); return true; }
        int Leader() { int b = -1; for (int i = 0; i < Counts.Length; i++) if (Counts[i] > 0 && (b < 0 || Counts[i] > Counts[b] || (Counts[i] == Counts[b] && reached[i] < reached[b]))) b = i; return b; }
        public float SecondsLeft(double now) => Open ? (float)Math.Max(0, shownEnd - now) : 0; public void Cancel() => Open = false;
        /// <summary>The few harmless places where the audience may decide something. Everywhere else the evening belongs to the player.</summary>
        public static bool Allowed(string beat) { if (string.IsNullOrEmpty(beat)) return false; foreach (var b in places) if (Beats.Short(beat) == b) return true; return false; } static readonly string[] places = { "c1.03", "c1.04", "c1.05", "c1.06", "c1.09", "c1.10", "c2.07", "c3.11", "co1.03", "co1.04" };
    }
}
