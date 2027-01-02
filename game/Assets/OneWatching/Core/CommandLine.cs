using System;
using System.Collections.Generic;
using System.Globalization;
namespace OneWatching
{
    /// <summary>Parses "-autoplay -speed 8 -checkpoint c2.03 -mode story -seed 7 -shotdir /x -mute".</summary>
    public class CommandLine
    {
        readonly Dictionary<string, string> v = new(StringComparer.OrdinalIgnoreCase);
        public CommandLine(string[] args) { for (int i = 0; i < args.Length; i++) if (args[i].StartsWith("-") && args[i].Length > 1) { var k = args[i].TrimStart('-'); bool has = i + 1 < args.Length && !(args[i + 1].StartsWith("-") && !float.TryParse(args[i + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out _)); v[k] = has ? args[++i] : ""; } }
        public bool Has(string k) => v.ContainsKey(k);
        public string Str(string k, string fallback = null) => v.TryGetValue(k, out var s) && s != "" ? s : fallback;
        public float Num(string k, float fallback) => v.TryGetValue(k, out var s) && float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var f) ? f : fallback;
        /** one of two copies on one machine: "host" or "join". Each is played by its own automatic player, unless -byhand is given as well */ public string Duo => Str("duo"); public bool Autoplay => Has("autoplay") || Duo != null && !Has("byhand");
    }
}
