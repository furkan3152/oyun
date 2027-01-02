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
        public string Speaker; public bool Vo; /** how long a sentence without a recording takes; a caption never stands shorter than this */ public float ReadSeconds => Mathf.Max(Text.Length * .062f, Reading(Text));
        /// <summary>The time a caption needs. Nobody can be understood by ear, so the eye has to get every word: about three words a second and a moment to find the line.</summary>
        public static float Reading(string text) => Mathf.Max(1.25f, .65f + .325f * Words(text)) * Reader.Time;
        public static int Words(string text) { int n = 0; bool inside = false; foreach (char c in text ?? "") { bool w = char.IsLetterOrDigit(c); if (w && !inside) n++; inside = w || inside && (c == '\'' || c == '\u2019' || c == '-'); } return n; } }
    /// <summary>The one who reads. The interface writes both numbers in every frame; scenes ask Behind before the next sentence.</summary>
    public static class Reader
    {
        /** how much longer than usual words stand, 1 to 2: his own setting */ public static float Time = 1f; /** seconds that what is on screen still needs */ public static float Behind;
        /** so far a scene may run ahead of him: about one short line */ public const float Allowed = 1.5f; /** and so long it waits for him at most */ public const float Patience = 6f; /** what the first page offers: about two words a second */ public const float Longer = 1.5f;
        public static bool Late => Behind > Allowed;
    }
    /// <summary>All player-facing text, loaded from StreamingAssets/lines/*.json. Pools: ids that share a prefix, e.g. "bark_seen_01..".</summary>
    public class LineDb
    {
        readonly Dictionary<string, Line> lines = new();
        class J { public string who, text, tts, dir, beat, user, speaker, voice, when, kind, spot, audio_ref; public bool vo; }
        public int Count => lines.Count; public IEnumerable<Line> All => lines.Values;
        public static LineDb Load(string dir = null)
        {
            var db = new LineDb(); var files = dir == null ? Shipped.All("lines") : Shipped.In(dir).OrderBy(x => x.file, System.StringComparer.Ordinal).ToList();
            foreach (var (f, json) in files)
                foreach (var (id, l) in JsonConvert.DeserializeObject<Dictionary<string, J>>(json))
                { if (db.lines.ContainsKey(id)) throw new InvalidDataException($"duplicate line id {id} in {f}"); db.lines[id] = new Line { Id = id, Who = l.who, Text = l.text, Tts = l.tts, Dir = l.dir, Beat = l.beat, User = l.user, Speaker = l.speaker, Vo = l.vo, Voice = l.voice ?? l.who, When = l.when, Kind = l.kind, Spot = l.spot, AudioRef = l.audio_ref }; }
            return db;
        }
        public Line Get(string id) => lines.TryGetValue(id, out var l) ? l : throw new KeyNotFoundException($"line '{id}' does not exist in StreamingAssets/lines");
#if UNITY_EDITOR || DEVELOPMENT_BUILD || OW_TEST
        /** words that only a package for tests has */ public void Add(Line l) => lines[l.Id] = l;
#endif
        public bool Has(string id) => lines.ContainsKey(id);
        public List<Line> Pool(string prefix) => lines.Values.Where(l => l.Id.StartsWith(prefix, System.StringComparison.Ordinal)).ToList();
        public List<Line> OfBeat(string beat) => lines.Values.Where(l => l.Beat == beat).ToList();
    }
}
