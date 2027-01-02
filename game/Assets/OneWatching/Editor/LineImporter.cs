using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;
namespace OneWatching.EditorTools
{
    /// <summary>Checks StreamingAssets/lines against docs/tasarim/04-line-format.md. Errors stop a build. Missing recordings are only counted, unless a release asks for all of them.</summary>
    public static class LineImporter
    {
        public const string Folder = "Assets/StreamingAssets/lines", Voice = "Assets/Audio/VO", Mom = "user_4471829"; public const int MaxWords = 22;
        public sealed class Report { public readonly List<string> Errors = new(), Notes = new(), MissingVoice = new(); public int Lines, Voiced; }
        static readonly HashSet<string> fields = new() { "who", "text", "tts", "dir", "beat", "user", "speaker", "voice", "when", "kind", "spot", "audio_ref", "audio_note", "vo", "group", "note", "tone", "where", "caption", "order", "choice" };
        static readonly Regex beat = new(@"^(sys|(c[0-9]|co[0-9]|end|ep|coop|epilogue)(\.[A-Za-z0-9_]+)*)$"), hole = new(@"\{([^{}]*)\}");

        [MenuItem("OneWatching/Check Lines", priority = 23)] static void Menu() => Run(false);
        public static Report Run(bool needVoice)
        {
            var r = Check(Directory.Exists(Folder) ? Directory.GetFiles(Folder, "*.json").OrderBy(f => f, StringComparer.Ordinal).Select(f => (Path.GetFileName(f), File.ReadAllText(f))) : Enumerable.Empty<(string, string)>(),
                Directory.Exists(Voice) ? new HashSet<string>(Directory.GetFiles(Voice, "*.*", SearchOption.AllDirectories).Where(f => !f.EndsWith(".meta")).Select(Path.GetFileNameWithoutExtension)) : new HashSet<string>());
            if (needVoice) foreach (var m in r.MissingVoice) r.Errors.Add("no recording for " + m);
            foreach (var e in r.Errors) Debug.LogError("Lines: " + e); foreach (var n in r.Notes) Debug.LogWarning("Lines: " + n);
            Debug.Log($"Lines: {r.Lines} lines, {r.Voiced} spoken, {r.MissingVoice.Count} without a recording{(r.MissingVoice.Count > 0 ? " (first: " + r.MissingVoice[0] + ")" : "")}, {r.Errors.Count} errors"); return r;
        }

        /// <summary>The check itself; no files, so it can be tested.</summary>
        public static Report Check(IEnumerable<(string file, string text)> files, ICollection<string> recordings)
        {
            var r = new Report(); var all = new Dictionary<string, (string file, JObject o)>();
            foreach (var (file, text) in files)
            {
                JObject root;
                try { using var rd = new JsonTextReader(new StringReader(text)); root = JObject.Load(rd, new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error }); }
                catch (JsonException x) { r.Errors.Add($"{file}: {x.Message}"); continue; }
                foreach (var (id, v) in root) { if (v is not JObject o) { r.Errors.Add($"{file}: '{id}' is not an object"); continue; } if (all.TryGetValue(id, out var other)) { r.Errors.Add($"'{id}' is in {other.file} and in {file}"); continue; } all[id] = (file, o); }
            }
            foreach (var (id, (file, o)) in all)
            {
                r.Lines++; string at = $"{file} {id}"; void Bad(string m) => r.Errors.Add($"{at}: {m}"); string text = S("text"), tts = S("tts"); bool vo = o["vo"] is { Type: JTokenType.Boolean } b && (bool)b;
                if (!Regex.IsMatch(id, "^[a-z0-9_.]+$")) Bad("ids are lower case letters, digits and _"); if (string.IsNullOrWhiteSpace(text)) Bad("has no text"); if (string.IsNullOrEmpty(S("who")) && !file.StartsWith("ui_", StringComparison.Ordinal)) Bad("has no 'who'"); if (o["vo"] == null && !file.StartsWith("ui_", StringComparison.Ordinal)) r.Notes.Add($"{at}: 'vo' is not set");
                foreach (var p in o.Properties()) if (!fields.Contains(p.Name)) r.Notes.Add($"{at}: unknown field '{p.Name}'");
                // interface texts belong to no beat
                bool ui = file.StartsWith("ui_", StringComparison.Ordinal) && !vo; if (!(ui && o["beat"] == null) && (S("beat") is not { } bt || !beat.IsMatch(bt))) Bad($"beat '{S("beat")}' is not a beat id"); if (S("spot") is { } sp && !Regex.IsMatch(sp, "^N(0[1-9]|10)$")) Bad($"spot '{sp}'");
                if (vo) { r.Voiced++; if (string.IsNullOrEmpty(S("dir"))) Bad("is spoken but has no acting direction"); int w = Words(tts ?? text); if (w > MaxWords) Bad($"has {w} words, the limit for one take is {MaxWords}"); if (!recordings.Contains(id)) r.MissingVoice.Add(id); }
                if (S("audio_ref") is { } rf) { if (vo) Bad("has audio_ref and vo"); if (!all.TryGetValue(rf, out var src)) Bad($"audio_ref '{rf}' does not exist"); else if (src.o["vo"] is not { Type: JTokenType.Boolean } sv || !(bool)sv) Bad($"audio_ref '{rf}' has no recording"); }
                if (S("user") == Mom && text != null && Regex.IsMatch(text, "[A-Z]")) Bad("this viewer never uses capitals");
                foreach (Match m in hole.Matches(text ?? "")) { string h = m.Groups[1].Value; if (h.Length == 0 || char.IsDigit(h[0])) Bad($"'{{{h}}}' is not a name"); else if (char.IsUpper(h[0]) && !GameInput.TryParse(h, out _)) Bad($"'{{{h}}}' is not an action"); }
                string S(string k) => o[k] is { Type: JTokenType.String } t ? (string)t : null;
            }
            foreach (var f in recordings.OrderBy(x => x, StringComparer.Ordinal)) if (!all.TryGetValue(f, out var l)) r.Notes.Add($"recording '{f}' belongs to no line"); else if (l.o["vo"] is not { Type: JTokenType.Boolean } b || !(bool)b) r.Notes.Add($"recording '{f}' belongs to a line that is not spoken");
            r.MissingVoice.Sort(StringComparer.Ordinal); return r;
        }
        static int Words(string s) => (s ?? "").Split(new[] { ' ', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries).Count(w => w.Any(char.IsLetterOrDigit));
    }
}
