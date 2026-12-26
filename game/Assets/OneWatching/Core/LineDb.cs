using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;
namespace OneWatching
{
    public class Line { public string Id, Who, Text, Tts, Dir, Beat, User, Voice, When, Kind, Spot; /// <summary>Do not look for a clip of this id: play the clip of AudioRef instead. Null for normal lines.</summary>
        public string AudioRef; /// <summary>Id of the clip to play for this line.</summary>
        public string ClipId => AudioRef ?? Id; public bool HasAudio => Vo || AudioRef != null; /// <summary>Name shown in subtitles when it differs from Who ("KID", "GUARD"); null otherwise.</summary>
        public string Speaker; public bool Vo; public float ReadSeconds => Mathf.Max(1.2f, Text.Length * 0.062f); }
    /// <summary>All player-facing text, loaded from StreamingAssets/lines/*.json. Pools: ids that share a prefix, e.g. "bark_seen_01..".</summary>
    public class LineDb
    {
        readonly Dictionary<string, Line> lines = new();
        class J { public string who, text, tts, dir, beat, user, speaker, voice, when, kind, spot, audio_ref; public bool vo; }
        public int Count => lines.Count; public IEnumerable<Line> All => lines.Values;
        public static LineDb Load(string dir = null)
        {
            var db = new LineDb(); dir ??= Path.Combine(Application.streamingAssetsPath, "lines");
            if (!Directory.Exists(dir)) return db;
            foreach (var f in Directory.GetFiles(dir, "*.json").OrderBy(x => x, System.StringComparer.Ordinal))
                foreach (var (id, l) in JsonConvert.DeserializeObject<Dictionary<string, J>>(File.ReadAllText(f)))
                { if (db.lines.ContainsKey(id)) throw new InvalidDataException($"duplicate line id {id} in {f}"); db.lines[id] = new Line { Id = id, Who = l.who, Text = l.text, Tts = l.tts, Dir = l.dir, Beat = l.beat, User = l.user, Speaker = l.speaker, Vo = l.vo, Voice = l.voice ?? l.who, When = l.when, Kind = l.kind, Spot = l.spot, AudioRef = l.audio_ref }; }
            return db;
        }
        public Line Get(string id) => lines.TryGetValue(id, out var l) ? l : throw new KeyNotFoundException($"line '{id}' does not exist in StreamingAssets/lines");
        public bool Has(string id) => lines.ContainsKey(id);
        public List<Line> Pool(string prefix) => lines.Values.Where(l => l.Id.StartsWith(prefix, System.StringComparison.Ordinal)).ToList();
        public List<Line> OfBeat(string beat) => lines.Values.Where(l => l.Beat == beat).ToList();
    }
}
