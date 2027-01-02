using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
namespace OneWatching.Modes
{
    /// <summary>Decides what a stranger may put on the screen. A bad name becomes "viewer", a bad message is not shown at all: stars would only invite guessing.</summary>
    public sealed class NameFilter
    {
        public const int MaxName = 25, MaxText = 120;
        static readonly HashSet<ulong> whole = new(BlockedWords.Whole), inside = new(BlockedWords.Inside);
        static readonly string[] innocent = { "snigger", "therapist" };
        readonly HashSet<ulong> own = new(); readonly HashSet<string> reserved = new(StringComparer.Ordinal);

        /// <summary>The streamer's own list, one word per line. Lines with # are notes.</summary>
        public void SetOwnWords(IEnumerable<string> words) { own.Clear(); if (words == null) return; foreach (var l in words) { if (l == null || l.TrimStart().StartsWith("#")) continue; var f = Fold(l, false); if (f.Length > 1) own.Add(Hash(f, 0, f.Length)); } }
        /// <summary>Names of the story. Nobody in chat may pretend to be Mom.</summary>
        public void Reserve(IEnumerable<string> names) { foreach (var n in names) { var f = NameKey(n); if (f.Length > 0) reserved.Add(f); } }

        /// <summary>The name to show, or null when it must not be shown.</summary>
        public string Name(string display, string login, bool strict)
        {
            var n = Visible(display); if (n.Length == 0 || n.Length > MaxName) n = Visible(login); if (n.Length == 0) return null; if (n.Length > MaxName) n = n.Substring(0, MaxName);
            if (reserved.Contains(NameKey(n)) || reserved.Contains(NameKey(login))) return null; return strict && (Bad(n) || Bad(login)) ? null : n;
        }
        /// <summary>The message to show, or null when it must not be shown. Links, addresses and long numbers never pass, also with the word filter off.</summary>
        public string Text(string text, bool strict)
        {
            var t = Visible(text); if (t.Length == 0 || HasLink(t) || HasPrivate(t) || (strict && Bad(t))) return null; if (t.Length <= MaxText) return t;
            int cut = t.LastIndexOf(' ', MaxText - 1); if (cut < MaxText / 2) cut = MaxText - 1; if (char.IsHighSurrogate(t[cut - 1])) cut--; return t.Substring(0, cut).TrimEnd() + "\u2026";
        }

        public bool Bad(string text)
        {
            if (string.IsNullOrEmpty(text)) return false; var words = Fold(Split(text), true).Split(' ', StringSplitOptions.RemoveEmptyEntries); var run = new StringBuilder();
            foreach (var w in words)
            {
                if (w.Length == 1) { run.Append(w); continue; } // l e t t e r s   w i t h   g a p s
                if (run.Length > 1 && Word(run.ToString())) return true; run.Clear(); if (Word(w)) return true;
            }
            if (run.Length > 1 && Word(run.ToString())) return true;
            return text.IndexOf(' ') < 0 && Word(Fold(text, false)); // names glue words together
        }
        bool Word(string w)
        {
            foreach (var i in innocent) w = w.Replace(i, ""); if (w.Length < 2) return false; if (Hit(w)) return true;
            string twice = Squeeze(w, 2), once = Squeeze(w, 1); return (twice != w && Hit(twice)) || (once != twice && w.Length > once.Length + 1 && Hit(once)); // fuuuuck
        }
        bool Hit(string w)
        {
            for (int cut = 0; cut <= 3 && w.Length - cut > 1; cut++) { if (cut > 0 && !Ending(w, cut)) continue; ulong h = Hash(w, 0, w.Length - cut); if (whole.Contains(h) || inside.Contains(h) || own.Contains(h)) return true; }
            for (int i = 0; i + 5 <= w.Length; i++) { ulong h = Seed; for (int n = 0; n < BlockedWords.Longest && i + n < w.Length; n++) { h = (h ^ w[i + n]) * Prime; if (n >= 4 && inside.Contains(h)) return true; } }
            return false;
        }
        static bool Ending(string w, int n) => n == 1 ? w.EndsWith("s") || w.EndsWith("z") || w.EndsWith("y") : n == 2 ? w.EndsWith("es") || w.EndsWith("ed") || w.EndsWith("er") : w.EndsWith("ing") || w.EndsWith("ers");
        const ulong Seed = 14695981039346656037, Prime = 1099511628211; static ulong Hash(string s, int at, int n) { ulong h = Seed; for (int i = 0; i < n; i++) h = (h ^ s[at + i]) * Prime; return h; }
        static string Squeeze(string s, int max) { var b = new StringBuilder(s.Length); int run = 0; for (int i = 0; i < s.Length; i++) { run = i > 0 && s[i] == s[i - 1] ? run + 1 : 1; if (run <= max) b.Append(s[i]); } return b.ToString(); }
        static string NameKey(string s) => (s ?? "").Trim().ToLowerInvariant().Replace("_", "").Replace(" ", "");
        /// <summary>CamelCase and snake_case names into words.</summary>
        static string Split(string s) { var b = new StringBuilder(s.Length + 8); for (int i = 0; i < s.Length; i++) { if (i > 0 && char.IsUpper(s[i]) && char.IsLower(s[i - 1])) b.Append(' '); b.Append(s[i]); } return b.ToString(); }

        /// <summary>Plain a-z: no accents, no look-alike letters, no 1337. Everything else becomes a gap, or nothing.</summary>
        public static string Fold(string s, bool gaps)
        {
            if (string.IsNullOrEmpty(s)) return ""; string d; try { d = s.Normalize(NormalizationForm.FormKD); } catch (ArgumentException) { d = s; } var b = new StringBuilder(d.Length);
            for (int i = 0; i < d.Length; i++)
            {
                char c = char.ToLowerInvariant(d[i]); if (c >= 'a' && c <= 'z') { b.Append(c); continue; } var u = CharUnicodeInfo.GetUnicodeCategory(c); if (u is UnicodeCategory.NonSpacingMark or UnicodeCategory.Format or UnicodeCategory.EnclosingMark) continue;
                int k = Like.IndexOf(c); if (k >= 0) { bool sign = c is '!' or '$' or '@' or '|'; if (!sign || (i + 1 < d.Length && char.IsLetterOrDigit(d[i + 1]))) { b.Append(Plain[k]); continue; } }
                if (gaps && b.Length > 0 && b[b.Length - 1] != ' ' && c != '\'' && c != '*') b.Append(' ');
            }
            return b.ToString().Trim();
        }
        //                 leet            Cyrillic                                  Greek                       Turkish and others
        const string Like = "01345789@$!|" + "\u0430\u0435\u043e\u0440\u0441\u0445\u0443\u0456\u043a\u043c\u0442\u043d\u0432\u0455" + "\u03b1\u03b5\u03bf\u03c1\u03b9\u03ba\u03bd\u03c4\u03c5" + "\u0131\u00f8\u0142\u00df\u0111",
                     Plain = "oieastbgasii" + "aeopcxyikmthbs" + "aeopikvtu" + "iolsd";

        /// <summary>Without markup, control characters, direction tricks and stacked accents; one space at most.</summary>
        static string Visible(string s)
        {
            if (string.IsNullOrEmpty(s)) return ""; var b = new StringBuilder(s.Length); int marks = 0;
            foreach (char c0 in s)
            {
                char c = c0; if (c == '<') c = '\u2039'; else if (c == '>') c = '\u203a'; if (char.IsWhiteSpace(c)) { if (b.Length > 0 && b[b.Length - 1] != ' ') b.Append(' '); continue; }
                var u = char.GetUnicodeCategory(c); if (u is UnicodeCategory.Control or UnicodeCategory.Format or UnicodeCategory.PrivateUse or UnicodeCategory.OtherNotAssigned) continue;
                if (u is UnicodeCategory.NonSpacingMark or UnicodeCategory.EnclosingMark) { if (++marks > 1) continue; } else marks = 0; b.Append(c);
            }
            return b.ToString().Trim();
        }
        static readonly string[] ends = { "com", "net", "org", "tv", "gg", "io", "co", "me", "ru", "xyz", "link", "live", "info", "shop", "top", "site", "online", "app", "ly", "be", "de", "uk", "tr" };
        static bool HasLink(string t)
        {
            var l = t.ToLowerInvariant(); if (l.Contains("://") || l.Contains("www.") || l.Contains("(dot)") || l.Contains("[dot]")) return true;
            for (int i = l.IndexOf('.'); i >= 0; i = l.IndexOf('.', i + 1))
            { if (i == 0 || !char.IsLetterOrDigit(l[i - 1])) continue; int e = i + 1; while (e < l.Length && l[e] >= 'a' && l[e] <= 'z') e++; if (e < l.Length && char.IsLetterOrDigit(l[e])) continue; if (Array.IndexOf(ends, l.Substring(i + 1, e - i - 1)) >= 0) return true; }
            return false;
        }
        /// <summary>Phone numbers, mail and network addresses.</summary>
        static bool HasPrivate(string t)
        {
            int digits = 0, gap = 0, dots = 0, group = 0;
            for (int i = 0; i < t.Length; i++)
            {
                char c = t[i]; if (c >= '0' && c <= '9') { digits++; gap = 0; group++; if (digits >= 7) return true; } else if (c is ' ' or '-' or '(' or ')' or '.' or '/' or '+' && ++gap <= 2) { if (c == '.' && group > 0) dots++; else dots = 0; group = 0; } else { digits = gap = dots = group = 0; }
                if (dots == 3 && i + 1 < t.Length && char.IsDigit(t[i + 1])) return true;
                if (c == '@' && i > 0 && char.IsLetterOrDigit(t[i - 1]) && t.IndexOf('.', i) > 0) return true;
            }
            return false;
        }
    }
}
