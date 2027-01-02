using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using UnityEngine;
namespace OneWatching
{
    /// <summary>JSON for saves. Unity structs are stored by their fields only (their properties loop).</summary>
    public static class SaveJson
    {
        sealed class Resolver : DefaultContractResolver
        {
            protected override IList<JsonProperty> CreateProperties(Type type, MemberSerialization m)
            {
                var all = base.CreateProperties(type, m); if (!type.IsValueType || type.Namespace == null || !type.Namespace.StartsWith("UnityEngine")) return all;
                var r = new List<JsonProperty>(); foreach (var p in all) if (type.GetField(p.UnderlyingName) != null) r.Add(p); return r;
            }
        }
        public static readonly JsonSerializerSettings Settings = new() { ContractResolver = new Resolver(), Culture = System.Globalization.CultureInfo.InvariantCulture, ObjectCreationHandling = ObjectCreationHandling.Replace, DateParseHandling = DateParseHandling.None };
        public static readonly JsonSerializer Serializer = JsonSerializer.Create(Settings);
        public static string Text(object o, bool pretty = false) => JsonConvert.SerializeObject(o, pretty ? Formatting.Indented : Formatting.None, Settings);
        public static T Parse<T>(string s) => JsonConvert.DeserializeObject<T>(s, Settings);
        /// <summary>For what is only part of a save or came over the line: null when it is damaged, and the night goes on without it.</summary>
        public static T Safe<T>(string s) where T : class { try { return string.IsNullOrEmpty(s) ? null : Parse<T>(s); } catch (JsonException e) { Debug.LogWarning($"{typeof(T).Name} could not be read and starts empty: {e.Message}"); return null; } }
    }

    /// <summary>Typed key/value store used for run flags and meta flags.</summary>
    public sealed class FlagBag
    {
        readonly Dictionary<string, object> v = new(StringComparer.Ordinal);
        public T Get<T>(string key, T fallback = default)
        {
            if (!v.TryGetValue(key, out var o) || o == null) return fallback; if (o is T t) return t;
            try
            {
                // numbers and enums written as another type, or raw JSON from a save file
                T r = (o is JToken j ? j : JToken.FromObject(o, SaveJson.Serializer)).ToObject<T>(SaveJson.Serializer);
                if (o is JToken) v[key] = r; return r;
            }
            catch (Exception x) when (x is JsonException || x is FormatException || x is InvalidCastException || x is OverflowException || x is ArgumentException) { Debug.LogWarning($"flag '{key}' is not a {typeof(T).Name}: {x.Message}"); return fallback; }
        }
        public void Set<T>(string key, T value) { if (value == null) v.Remove(key); else v[key] = value; }
        public bool Has(string key) => v.ContainsKey(key); public void Remove(string key) => v.Remove(key); public void Clear() => v.Clear(); public IEnumerable<string> Keys => v.Keys;
        /// <summary>A deep copy: later changes to lists in the bag do not touch it.</summary>
        public JObject ToJson() { var o = new JObject(); foreach (var (k, x) in v) o[k] = x is JToken t ? t.DeepClone() : JToken.FromObject(x, SaveJson.Serializer); return o; }
        public void Load(JObject o) { v.Clear(); if (o != null) foreach (var (k, x) in o) if (x != null && x.Type != JTokenType.Null) v[k] = x.DeepClone(); }
    }

    /// <summary>One saved run. Version changes only when old files need conversion in Migrate.</summary>
    public sealed class SaveData
    {
        public const int Current = 2;
        public int Version = Current, Views; public GameMode Mode; public Difficulty Difficulty; public string Beat; public float RunTime; public string SavedUtc;
        public JObject Flags = new(); public Dictionary<string, int> Items = new(); public SanityLedger Sanity = new(); public DeathLog Deaths = new();
        /// <summary>The run as it was at the first checkpoint of every chapter it has reached.</summary>
        public Dictionary<string, SaveData> Branches;
        /// <summary>The ending this run has come to. Null while it is still open.</summary>
        public string Ended;
        /// <summary>What of the evening after the last picture he has not seen yet: 1 from the credits on, 2 from the two officers on. 0: all of it, or there is none.</summary>
        public int After;
        /// <summary>Which night for two this is, eight digits, the same on both machines. Null for the solo night and for old files.</summary>
        [JsonIgnore] public string NightId => Mode == GameMode.Coop && Flags != null && Flags.TryGetValue(NightKey, out var t) && t.Type == JTokenType.String && IsNight((string)t) ? (string)t : null; public const string NightKey = "night_id", StateKey = "night_state";
        /** it becomes part of a file name, so nothing but these digits */ public static bool IsNight(string s) { if (s == null || s.Length != 8) return false; foreach (char c in s) if (!(c is >= '0' and <= '9' or >= 'a' and <= 'f')) return false; return true; }
        /// <summary>The first checkpoint of every chapter this run has reached, in order.</summary>
        public List<string> ChapterStarts() { var l = Branches != null ? new List<string>(Branches.Keys) : new(); l.Sort((a, b) => Beats.Chapter(a).CompareTo(Beats.Chapter(b))); return l; }
        /// <summary>The run as it was at the start of a chapter: nothing of what came later is left, and the chapters after it begin anew. Null when it was never there.</summary>
        public SaveData From(string beat)
        {
            int c = Beats.Chapter(beat); string at = c < 0 ? null : ChapterStarts().Find(b => Beats.Chapter(b) == c); if (at == null) return null;
            var d = SaveJson.Parse<SaveData>(SaveJson.Text(Branches[at])); d.Branches = new(); foreach (var (k, v) in Branches) if (Beats.Chapter(k) <= c) d.Branches[k] = v; return d;
        }
        /// <summary>Version 1 knew two places to go back to, for endings that are gone. The one that begins no chapter is dropped.</summary>
        static SaveData Migrate(SaveData d, int from)
        {
            if (from < 2 && d.Branches != null) { d.Branches.Remove("c1.07_dinners_ready"); if (d.Branches.Count == 0) d.Branches = null; } d.Version = Current; return d;
        }

        // header line: magic, version, checksum of the body; a half-written or edited-by-accident file is refused as a whole
        const string Magic = "ONEWATCHING-SAVE";
        public static string Pack(string body) => $"{Magic} {Current} {Crc32(body):x8}\n{body}";
        public static string Unpack(string file, out int version)
        {
            version = 0; int n = file.IndexOf('\n'); if (n < 0) return null; var h = file.Substring(0, n).Trim().Split(' '); string body = file.Substring(n + 1);
            return h.Length == 3 && h[0] == Magic && int.TryParse(h[1], out version) && h[2] == Crc32(body).ToString("x8") ? body : null;
        }
        public string ToText() => Pack(SaveJson.Text(this));
        public static SaveData FromText(string file)
        {
            var body = Unpack(file, out int v); if (body == null || v > Current) return null;
            var d = SaveJson.Parse<SaveData>(body); return d == null || string.IsNullOrEmpty(d.Beat) || d.Sanity == null || d.Deaths == null ? null : Migrate(d, v);
        }
        static uint[] table;
        public static uint Crc32(string s)
        {
            if (table == null) { var t = new uint[256]; for (uint i = 0; i < 256; i++) { uint c = i; for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1; t[i] = c; } table = t; }
            uint r = 0xFFFFFFFF; foreach (byte b in Encoding.UTF8.GetBytes(s)) r = table[(r ^ b) & 255] ^ (r >> 8); return r ^ 0xFFFFFFFF;
        }
    }

    /// <summary>Files: saves/story.sav, one saves/coop_(night).sav for each of the last nights for two, meta.sav. Written on a worker thread, one after another, so a checkpoint never hitches.</summary>
    public sealed class SaveSystem
    {
        public readonly string Root; Task queue = Task.CompletedTask; volatile string error; readonly object gate = new(); /** somebody else writes here: this one only reads */ public bool Shut;
        public bool Recovered { get; private set; } /** something could not be read, and there was nothing older */ public bool Lost { get; private set; }
        T Got<T>(T d, bool hurt) where T : class { Recovered |= hurt; Lost |= hurt && d == null; return d; }
        public SaveSystem(string root) { Root = root; }
        string RunPath(GameMode m) => Path.Combine(Root, "saves", m == GameMode.Coop ? "coop.sav" : "story.sav"); string MetaPath => Path.Combine(Root, "meta.sav");
        /// <summary>The last write error, once.</summary>
        public string TakeError() { var e = error; if (e != null) error = null; return e; }
        void Write(string path, string text) => Enqueue(() => AtomicFile.Write(path, text));
        void Enqueue(Action a) { if (Shut) return; lock (gate) queue = queue.ContinueWith(_ => { try { a(); } catch (Exception x) { error = x.Message; } }, TaskScheduler.Default); }
        /// <summary>Waits for pending writes. Called before reading and when the game quits.</summary>
        public void Flush() { Task t; lock (gate) t = queue; t.Wait(5000); }
        public void Write(SaveData d) { if (d.Mode == GameMode.Speedrun) return; if (d.NightId is { } id) { Write(NightPath(id), d.ToText()); Enqueue(OldNights); } else Write(RunPath(d.Mode), d.ToText()); }
        // ---- one file for each night for two: the night with one friend does not write over the night with another
        public const int NightsKept = 5; string NightPath(string id) => Path.Combine(Root, "saves", "coop_" + id + ".sav");
        List<string> NightFiles()
        {
            var l = new List<string>(); var dir = Path.Combine(Root, "saves"); if (!Directory.Exists(dir)) return l;
            foreach (var f in Directory.GetFiles(dir, "coop*")) { var n = Path.GetFileName(f); foreach (var end in new[] { AtomicFile.Tmp, AtomicFile.Bak }) if (n.EndsWith(end, StringComparison.Ordinal)) n = n.Substring(0, n.Length - end.Length); if (n != "coop.sav" && !(n.Length == 17 && n.EndsWith(".sav", StringComparison.Ordinal) && n[4] == '_' && SaveData.IsNight(n.Substring(5, 8)))) continue; var p = Path.Combine(dir, n); if (!l.Contains(p)) l.Add(p); } return l;
        }
        void OldNights() { var l = NightFiles(); if (l.Count <= NightsKept) return; l.Sort((a, b) => File.GetLastWriteTimeUtc(b).CompareTo(File.GetLastWriteTimeUtc(a))); for (int i = NightsKept; i < l.Count; i++) AtomicFile.Delete(l[i]); }
        public SaveData ReadNight(string id) { if (!SaveData.IsNight(id)) return null; Flush(); var d = AtomicFile.Read(NightPath(id), SaveData.FromText, out bool r); return Got(d, r); }
        /// <summary>The night that was played last.</summary>
        SaveData LastNight() { SaveData best = null; foreach (var p in NightFiles()) { var d = Got(AtomicFile.Read(p, SaveData.FromText, out bool r), r); if (d != null && (best == null || string.CompareOrdinal(d.SavedUtc, best.SavedUtc) > 0)) best = d; } return best; }
        public SaveData Read(GameMode m) { if (m == GameMode.Speedrun) return null; Flush(); if (m == GameMode.Coop) return LastNight(); var d = AtomicFile.Read(RunPath(m), SaveData.FromText, out bool r); return Got(d, r); }
        public void Delete(GameMode m) { if (m == GameMode.Coop) { Enqueue(() => { foreach (var f in NightFiles()) AtomicFile.Delete(f); }); return; } var p = RunPath(m); Enqueue(() => AtomicFile.Delete(p)); }
        public void WriteMeta(FlagBag meta) => Write(MetaPath, SaveData.Pack(SaveJson.Text(meta.ToJson())));
        public FlagBag ReadMeta() { Flush(); var b = new FlagBag(); var o = AtomicFile.Read(MetaPath, t => { var body = SaveData.Unpack(t, out _); return body == null ? null : JObject.Parse(body); }, out bool r); Got(o, r); if (o != null) b.Load(o); return b; }
    }
}
