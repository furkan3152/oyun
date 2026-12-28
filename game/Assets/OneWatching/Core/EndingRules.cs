using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;
namespace OneWatching
{
    /// <summary>Conditions of endings.json. Values are double, bool or string; an unknown name is an error, never "false".</summary>
    public sealed class Condition
    {
        readonly List<string> t = new(); readonly string src; int i; Func<string, object> get;
        public Condition(string text)
        {
            src = text ?? ""; int p = 0;
            while (p < src.Length)
            {
                char c = src[p]; int s = p;
                if (char.IsWhiteSpace(c)) { p++; continue; }
                if (char.IsLetter(c) || c == '_') while (p < src.Length && (char.IsLetterOrDigit(src[p]) || src[p] == '_')) p++;
                else if (char.IsDigit(c)) while (p < src.Length && (char.IsDigit(src[p]) || src[p] == '.')) p++;
                else if (c == '\'') { p = src.IndexOf('\'', p + 1) + 1; if (p == 0) throw Bad("open quote"); }
                else if ("<>=!".IndexOf(c) >= 0) { p++; if (p < src.Length && src[p] == '=') p++; }
                else if (c is '(' or ')') p++;
                else throw Bad("'" + c + "'");
                t.Add(src[s..p]);
            }
        }
        public bool Eval(Func<string, object> names) { get = names; i = 0; bool r = Or(); if (i < t.Count) throw Bad("'" + t[i] + "'"); return r; }
        bool Take(string w) { if (i < t.Count && t[i] == w) { i++; return true; } return false; }
        // both sides are always read, so a wrong name is found even when the result is already clear
        bool Or() { bool a = And(); while (Take("or")) a |= And(); return a; }
        bool And() { bool a = Not(); while (Take("and")) a &= Not(); return a; }
        bool Not()
        {
            if (Take("not")) return !Not();
            if (Take("(")) { bool r = Or(); if (!Take(")")) throw Bad("missing )"); return r; }
            object a = Value(); string op = i < t.Count && "<>=!".IndexOf(t[i][0]) >= 0 ? t[i++] : null;
            if (op == null) return a is bool b ? b : throw Bad("yes or no expected");
            object c = Value(); if (a.GetType() != c.GetType()) throw Bad("different kinds compared");
            if (op == "==") return a.Equals(c); if (op == "!=") return !a.Equals(c);
            if (a is not double x) throw Bad("only numbers have an order"); double y = (double)c;
            return op switch { "<=" => x <= y, ">=" => x >= y, "<" => x < y, ">" => x > y, _ => throw Bad("'" + op + "'") };
        }
        object Value()
        {
            string w = i < t.Count ? t[i++] : throw Bad("something is missing");
            if (w == "true") return true; if (w == "false") return false; if (w[0] == '\'') return w[1..^1];
            if (char.IsDigit(w[0])) return double.Parse(w, CultureInfo.InvariantCulture);
            if (!char.IsLetter(w[0]) && w[0] != '_') throw Bad("'" + w + "'");
            object v = get(w) ?? throw Bad("unknown name " + w); return v is int n ? (double)n : v is float f ? (double)f : v;
        }
        FormatException Bad(string what) => new("condition \"" + src + "\": " + what);
    }

    /// <summary>endings.json: what is counted, what the text on the roof says, which ending plays. The file decides, the code only asks.</summary>
    public sealed class EndingBook
    {
        public sealed class Variable { public string Type; public object Default; public double? Min, Max; public string[] Values; }
        public sealed class Text { public string Id, Window, When; public int Order; }
        public sealed class Ending { public string Id, Window, Offer, When, Scene, Title, Menu; public int Order; /** where the officers are heard: "middle","after","coda" */ public string Epilogue; [JsonProperty("filmed_by")] public string FilmedBy; }
        public int Schema; public Dictionary<string, Variable> Variables = new(); public Dictionary<string, string[]> Counts = new(); public List<Text> Texts = new(); public List<Ending> Endings = new();

        /// <summary>The night for two has a block of its own: other facts, other endings, the same grammar. None of them is always possible: until somebody holds something down, the night goes on.</summary>
        public sealed class ForTwo { public Dictionary<string, Variable> Variables = new(); public List<Ending> Endings = new(); } public ForTwo Coop = new();

        static EndingBook current; /** the file of the game, read once */ public static EndingBook Current => current ??= Parse(Shipped.Text("endings.json"));
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Forget() => current = null;
        /// <summary>Reads and checks the file. A condition that is wrong stops here, with the condition in the message.</summary>
        public static EndingBook Parse(string json)
        {
            var b = JsonConvert.DeserializeObject<EndingBook>(json, SaveJson.Settings); b.Texts.Sort((x, y) => x.Order.CompareTo(y.Order)); b.Endings.Sort((x, y) => x.Order.CompareTo(y.Order));
            foreach (var t in b.Texts) b.Is(t.When, null); foreach (var e in b.Endings) { b.Is(e.When, null); if (e.Offer != null) b.Is(e.Offer, null); }
            b.Coop ??= new ForTwo(); b.Coop.Endings.Sort((x, y) => x.Order.CompareTo(y.Order)); foreach (var e in b.Coop.Endings) { b.IsForTwo(e.When, null); if (e.When == "true") throw new FormatException("endings.json: " + e.Id + " would begin by itself"); }
            if (b.Endings.Count == 0 || b.Endings[^1].When != "true") throw new FormatException("endings.json: the last ending must always be possible"); if (b.Texts.Count == 0 || b.Texts[^1].When != "true") throw new FormatException("endings.json: the last text must always be possible");
            return b;
        }
        /// <summary>Value of a declared name: what the night says, inside its limits, or the default. Null for a name the file does not declare.</summary>
        public object Value(string name, Func<string, object> night) => Value(Variables, name, night);
        static object Value(Dictionary<string, Variable> of, string name, Func<string, object> night)
        {
            if (!of.TryGetValue(name, out var v)) return null; object o = night?.Invoke(name) ?? v.Default;
            switch (v.Type)
            {
                case "int": { double d = Convert.ToDouble(o, CultureInfo.InvariantCulture); return Math.Min(v.Max ?? double.MaxValue, Math.Max(v.Min ?? double.MinValue, Math.Floor(d))); }
                case "bool": return Convert.ToBoolean(o, CultureInfo.InvariantCulture);
                default: { var s = o as string ?? o?.ToString() ?? ""; return v.Values == null || Array.IndexOf(v.Values, s) >= 0 ? s : throw new FormatException($"endings.json: '{s}' is no value of {name}"); }
            }
        }
        public bool Is(string condition, Func<string, object> night) => new Condition(condition).Eval(n => Value(n, night));
        bool IsForTwo(string condition, Func<string, object> night) => new Condition(condition).Eval(n => Value(Coop.Variables, n, night));
        /// <summary>The ending the two of them have come to, or null. Asked on every step: an ending can be reached from its first scene on, the first one that is true counts.</summary>
        public Ending ResolveForTwo(string beat, Func<string, object> night) { if (beat == null || !beat.StartsWith("co", StringComparison.Ordinal)) return null; foreach (var e in Coop.Endings) if (string.CompareOrdinal(Beats.Short(beat), Beats.Short(e.Window)) >= 0 && IsForTwo(e.When, night)) return e; return null; }
        public bool IsOfTwo(string id) { foreach (var e in Coop.Endings) if (Same(e.Id, id)) return true; return false; }
        /// <summary>What his thumbs write in that window ("stage","come","fine"), or null when nothing is written there.</summary>
        public string NightText(string window, Func<string, object> night) { foreach (var t in Texts) if (Same(t.Window, window) && Is(t.When, night)) return t.Id; return null; }
        /// <summary>The ending that begins in that window, or null: the night goes on.</summary>
        public Ending Resolve(string window, Func<string, object> night) { foreach (var e in Endings) if (Same(e.Window, window) && Is(e.When, night)) return e; return null; }
        /// <summary>Whether the moment of an ending exists at all tonight (the plinth holds him, the hand can be taken).</summary>
        public bool Offered(string ending, Func<string, object> night) => Of(ending) is { } e && (e.Offer == null || Is(e.Offer, night));
        public Ending Of(string id) { foreach (var e in Endings) if (Same(e.Id, id)) return e; foreach (var e in Coop.Endings) if (Same(e.Id, id)) return e; return null; }
        static bool Same(string a, string b) => a == b || (a != null && b != null && Beats.Short(a) == Beats.Short(b));
    }

    /// <summary>What the player did for or against somebody tonight. Every chance counts once in a run, in the beat it belongs to. Survives death.</summary>
    [JsonObject(MemberSerialization.OptIn)]
    public sealed class NightCounters
    {
        public const string Clips = "clips_night", Answers = "night_answers", Refusals = "night_refusals", Returns = "night_returns", AnyPose = "pose";
        [JsonProperty] readonly Dictionary<string, List<string>> done = new(); readonly EndingBook book; public NightCounters(EndingBook b = null) => book = b;
        EndingBook Book => book ?? EndingBook.Current;
        /// <summary>True when it counted. False for a beat that has already counted and for one that endings.json does not list. "pose" stands for any pose from chapter 2 on.</summary>
        public bool Once(string counter, string beat)
        {
            string s = Beats.Short(beat); if (!Book.Counts.TryGetValue(counter, out var may) || Array.IndexOf(may, s) < 0) return false;
            if (!done.TryGetValue(counter, out var l)) done[counter] = l = new List<string>(); if (l.Contains(s)) return false; l.Add(s); Ev.NightCounted?.Invoke(counter, s, l.Count); return true;
        }
        public int Count(string counter) => done.TryGetValue(counter, out var l) ? l.Count : 0; public bool Has(string counter, string beat) => done.TryGetValue(counter, out var l) && l.Contains(Beats.Short(beat));
        /// <summary>For a start in the middle of the night (-checkpoint c5.05 -night "night_answers=8,doll_in_bag=true"): the first so many chances of a counter are taken, everything else is a run flag. A name endings.json does not know is an error.</summary>
        public void Give(string night, Action<string, object> flag)
        {
            foreach (var part in (night ?? "").Split(',', ' ')) { if (part == "") continue; var p = part.Split('='); if (p.Length != 2 || !Book.Variables.TryGetValue(p[0], out var v)) throw new FormatException($"-night: '{part}'"); if (Book.Counts.TryGetValue(p[0], out var may)) { for (int i = 0; i < int.Parse(p[1]) && i < may.Length; i++) Once(p[0], may[i]); } else flag(p[0], v.Type switch { "bool" => p[1] is "true" or "1", "int" => int.Parse(p[1]), _ => p[1] }); }
        }
        /// <summary>The names of endings.json: counters from here, everything else from the run flags.</summary>
        public object Value(string name) => Book.Counts.ContainsKey(name) ? Count(name) : G.Game != null && G.Game.HasFlag(name) ? G.Game.Get<object>(name) : null;
    }
}
