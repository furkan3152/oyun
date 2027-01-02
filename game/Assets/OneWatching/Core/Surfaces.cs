using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    /// <summary>What a room's floor sounds like, and how far a step carries.</summary>
    public static class Surfaces
    {
        static readonly Dictionary<string, string> byStyle = new() {
            ["concourse"] = "tile", ["entrance"] = "tile", ["fashion"] = "wood", ["fitting"] = "carpet", ["toys"] = "vinyl", ["electronics"] = "vinyl", ["coffee"] = "wood", ["closed"] = "concrete", ["restroom"] = "tile", ["stairs"] = "concrete", ["cinema"] = "carpet",
            ["cinema_hall"] = "carpet", ["playhouse"] = "foam", ["arcade"] = "carpet", ["food"] = "tile", ["security"] = "vinyl", ["service"] = "concrete", ["chapel"] = "stone", ["storage"] = "concrete", ["archive"] = "concrete", ["studio"] = "wood", ["generator"] = "metal", ["boiler"] = "metal", ["loading"] = "concrete",
            // the night mall: more shops, the store under the building, the walkways, the parking deck
            ["attic"] = "metal", ["carpark"] = "concrete", ["concourse_old"] = "terrazzo", ["costume"] = "concrete", ["firstaid"] = "vinyl", ["home"] = "wood", ["home_stairs"] = "wood", ["lobby"] = "carpet", ["office"] = "carpet", ["pets"] = "vinyl", ["plant"] = "concrete", ["portrait"] = "carpet", ["roof"] = "gravel", ["salon"] = "vinyl", ["staff"] = "vinyl", ["stock"] = "concrete", ["trailer"] = "metal", ["travel"] = "carpet", ["workshop"] = "wood" };
        /// <summary>The surface under a point: the furnished room first, then the style of the room.</summary>
        public static string At(Vector3 p) { var l = G.Layout; if (l == null) return "tile"; return (l.Areas.Count > 0 ? OfArea(l.AreaAt(p)?.Floor) : null) ?? Of(l.RoomAt(p) is string id && l.Rooms.TryGetValue(id, out var r) ? r.Style : null); }
        public static string Of(string style) => style != null && byStyle.TryGetValue(style, out var s) ? s : "tile";
        /// <summary>The floor of one of the furnished rooms (Layout.Area.Floor).</summary>
        public static string OfArea(string floor) => floor switch { "carpet" => "carpet", "turf" => "foam", "hard" => "tile", _ => null };
        public static float Loudness(string s) => s switch { "carpet" => 0.45f, "foam" => 0.35f, "wood" => 0.9f, "vinyl" => 0.85f, "metal" => 1.35f, "glass" => 1.15f, "gravel" => 1.2f, "stone" => 1f, _ => 1f };
        /// <summary>Which recorded floor a surface borrows.</summary>
        public static string Clip(string s, bool run) => s switch { "carpet" or "foam" => "foot_carpet", "wood" => "foot_wood", "metal" => "foot_metal", "glass" => "foot_glass", "stone" or "concrete" or "gravel" => "foot_stone", _ => run ? "foot_terrazzo_run" : "foot_terrazzo" };
        /// <summary>0..1 for IEnemies.MakeNoise. Crouching is nearly silent; running is heard two rooms away.</summary>
        public static float Step(string surface, bool crouch, bool run) => Mathf.Clamp01((crouch ? 0.06f : run ? 0.62f : 0.24f) * Loudness(surface));
    }
}
