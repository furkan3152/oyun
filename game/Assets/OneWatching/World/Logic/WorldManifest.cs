using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json.Linq;
using UnityEngine;
namespace OneWatching.World
{
    /// <summary>How a named material of the art looks. The art files carry only names.</summary>
    public sealed class MatSpec
    {
        public string Name, Base, Normal, Mask, EmissionTex; public Color Color = Color.white, Emission = Color.black; public float Tiling = 1, Metallic, Smooth = .5f, NormalScale = 1, Alpha = 1, Detail, VertexAO, /** paper and cloth: share of a lamp behind it that comes out in front */ Through; public int Layer; public bool Transparent, Cutout, DoubleSided, MaskHasAO = true;
        public bool Emits => Emission.maxColorComponent > .001f;
        public MatSpec Copy() => (MatSpec)MemberwiseClone();
    }
    /// <summary>
    /// Art/Env/manifest.json. Every field is optional; what is missing falls back to a convention.
    /// { "materials": { name: {set, col "#rrggbb", tile, metal, smooth, nstr, nset, mset, etex, emi, estr, layer "main|emer"} },
    ///   "zones": { roomId: { "mesh": model id (default roomId), "main": texture id (default roomId_main), "emer": (roomId_emer), "main_scale", "emer_scale", "exponent", "rgbm",
    ///     "fixtures": [{pos, color, intensity (watts of the lamp), layer, range}], "cols": [{kind "box|cyl", min, max}], "rail_glass": [[[x,z],[x,z],y0,y1]], "sky_glass": [[p,p,p,p]], "glass": [["esc", profile[[x,y]], z]], "extra": {"mirror": {x, rect_z, y, normal}} } },
    ///   "doors": { doorId or kind: model id }, "props": [{id,type,pos,yaw,dynamic,solid,size,era "now|1996"}] }
    /// All positions are layout space (z south).
    /// </summary>
    public sealed class WorldManifest
    {
        public sealed class Fix { public Vector3 Pos; public Color Color; public float Intensity, Range; public LightLayer Layer; }
        public sealed class Zone { public string Mesh, Main, Emer, /** the same room with a third of the triangles, for the weakest phones; null = it has few anyway */ Low; public float MainScale = 1, EmerScale = 1, Exponent = 1; public bool Rgbm; /** a real mirror on a wall: centre, normal, width and height */ public (Vector3 at, Vector3 normal, float w, float h)? Mirror; public readonly List<Fix> Fixtures = new(); public readonly List<(Bounds box, bool round)> Cols = new(); public readonly List<Vector3[]> Rails = new(), Sky = new(); public readonly List<(Vector2[] profile, float z)> Sides = new(); }
        public readonly Dictionary<string, Zone> Zones = new(); public readonly Dictionary<string, MatSpec> Materials = new(); public readonly Dictionary<string, string> Doors = new(); public readonly List<Layout.PropDef> Props = new(); public readonly Dictionary<string, List<Bounds>> PropColliders = new(); public readonly Dictionary<string, Vector3> PropSizes = new();

        static float F(JToken t, float d) => t == null || t.Type == JTokenType.Null ? d : t.Type == JTokenType.Boolean ? ((bool)t ? 1 : 0) : (float)t; static string S(JToken t) => t == null || t.Type == JTokenType.Null ? null : (string)t;
        static Vector3 P(JToken t) => new((float)t[0], (float)t[1], -(float)t[2]);
        public static Color Hex(string h) { h = (h ?? "ffffff").TrimStart('#'); if (h.Length < 6 || !int.TryParse(h.Substring(0, 6), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int v)) return Color.white; return new Color((v >> 16 & 255) / 255f, (v >> 8 & 255) / 255f, (v & 255) / 255f); }
        static Color Col(JToken t) => t is JArray a ? new Color((float)a[0], (float)a[1], (float)a[2]) : Hex(S(t));
        /// <summary>sRGB to linear.</summary>
        public static Color Linear(Color c) { static float L(float v) => v <= .04045f ? v / 12.92f : Mathf.Pow((v + .055f) / 1.055f, 2.4f); return new Color(L(c.r), L(c.g), L(c.b), c.a); }
        /// <summary>Lamp watts of the light baker to fixture strength: a 60 W spot is about 0.8, a big panel 1.3.</summary>
        public static float Strength(float watts) => watts <= 0 ? 0 : watts <= 3 ? watts : Mathf.Clamp(Mathf.Sqrt(watts / 100f) * 1.1f, .25f, 1.7f);

        public void ReadEnv(string json)
        {
            var j = JObject.Parse(json); if (j["materials"] is JObject m) foreach (var (n, v) in m) Materials[n] = Env(n, v);
            if (j["zones"] is JObject zs) foreach (var (id, v) in zs)
            {
                var z = new Zone { Mesh = S(v["mesh"]) ?? S(v["model"]), Main = S(v["main"]), Emer = S(v["emer"]), Low = S(v["low"]), MainScale = F(v["main_scale"] ?? v["mainScale"], 1), EmerScale = F(v["emer_scale"] ?? v["emerScale"], 1), Exponent = F(v["exponent"] ?? v["gamma"], 1), Rgbm = F(v["rgbm"], 0) > 0 }; Zones[id] = z;
                if (v["extra"]?["mirror"] is JObject mi && mi["rect_z"] is JArray mz && mi["y"] is JArray my) z.Mirror = (new Vector3(F(mi["x"], 0), ((float)my[0] + (float)my[1]) / 2, -((float)mz[0] + (float)mz[1]) / 2), P(mi["normal"]), Mathf.Abs((float)mz[1] - (float)mz[0]), (float)my[1] - (float)my[0]);
                foreach (var f in v["fixtures"] as JArray ?? new JArray()) z.Fixtures.Add(new Fix { Pos = P(f["pos"]), Color = Col(f["color"]), Intensity = Strength(F(f["intensity"] ?? f["power"], 1)), Range = F(f["range"], 8), Layer = S(f["layer"]) is "emer" or "emergency" ? LightLayer.Emergency : LightLayer.Main });
                foreach (var c in v["cols"] as JArray ?? new JArray()) { var a = P(c["min"]); var b = P(c["max"]); var box = new Bounds((a + b) * .5f, Vector3.zero); box.Encapsulate(a); box.Encapsulate(b); z.Cols.Add((box, S(c["kind"]) == "cyl")); }
                foreach (var r in v["rail_glass"] as JArray ?? new JArray()) { Vector3 a = new((float)r[0][0], (float)r[2], -(float)r[0][1]), b = new((float)r[1][0], (float)r[2], -(float)r[1][1]); var up = Vector3.up * ((float)r[3] - (float)r[2]); z.Rails.Add(new[] { a, b, b + up, a + up }); }
                foreach (var q in v["sky_glass"] as JArray ?? new JArray()) if (((JArray)q).Count >= 4) z.Sky.Add(new[] { P(q[0]), P(q[1]), P(q[2]), P(q[3]) });
                foreach (var g in v["glass"] as JArray ?? new JArray()) if (g is JArray { Count: >= 3 } ga && ga[1] is JArray pr && pr.Count > 2) { var p = new Vector2[pr.Count]; for (int i = 0; i < p.Length; i++) p[i] = new Vector2((float)pr[i][0], (float)pr[i][1]); z.Sides.Add((p, -(float)ga[2])); }
            }
            if (j["doors"] is JObject ds) foreach (var (id, v) in ds) Doors[id] = v is JObject ? S(v["mesh"]) : S(v);
            foreach (var p in j["props"] as JArray ?? new JArray()) Props.Add(new Layout.PropDef { Id = S(p["id"]), Type = S(p["type"]), Pos = P(p["pos"]), Yaw = -F(p["yaw"], 0), Dynamic = F(p["dynamic"], 0) > 0, Solid = p["solid"] == null || (bool)p["solid"], Size = p["size"] is JArray s ? new Vector3((float)s[0], (float)s[1], (float)s[2]) : Vector3.zero, Extra = p["era"] == null ? null : new Dictionary<string, object> { ["era"] = S(p["era"]) } });
        }
        static MatSpec Env(string n, JToken v)
        {
            string set = S(v["set"]) ?? "smooth", nset = S(v["nset"]) ?? set, mset = S(v["mset"]) ?? S(v["nset"]) ?? set; var m = new MatSpec { Name = n, Base = set + "_a", Normal = nset + "_n", Mask = mset + "_m", Color = Col(v["col"]), Metallic = F(v["metal"], 0), Smooth = F(v["smooth"], 1), NormalScale = F(v["nstr"], 1), Alpha = F(v["alpha"], 1), Through = F(v["through"], 0), VertexAO = F(v["vao"], 0) };
            if (v["emi"] != null && v["emi"].Type != JTokenType.Null) { m.Emission = Linear(Col(v["emi"])) * F(v["estr"], 5); m.Layer = S(v["layer"]) switch { "emer" => 1, /* a window of somebody else: no switch of the mall reaches it */ "own" => 2, _ => 0 }; m.EmissionTex = S(v["etex"]) is { } e ? e + "_a" : null; }
            m.Transparent = m.Alpha < .99f; return m;
        }
        /// <summary>Art/Props/materials.json</summary>
        public void ReadPropMaterials(string json)
        {
            var j = JObject.Parse(json); if (!(j["materials"] is JObject ms)) return;
            foreach (var (n, v) in ms)
            {
                var m = new MatSpec { Name = n, Base = S(v["baseMap"]), Normal = S(v["normalMap"]), Mask = S(v["metallicSmoothnessMap"]), MaskHasAO = false, Color = Hex(S(v["baseColor"])), Metallic = F(v["metallic"], 0), Smooth = F(v["smoothness"], .5f), NormalScale = F(v["normalScale"], 1), Tiling = F(v["tiling"], 1), Alpha = F(v["alpha"], 1), Detail = F(v["detail"], 0), DoubleSided = F(v["doubleSided"], 0) > 0, VertexAO = 1 };
                string s = S(v["surface"]); m.Transparent = s == "transparent"; m.Cutout = s == "cutout"; if (v["emission"] is JArray e) { m.Emission = new Color((float)e[0], (float)e[1], (float)e[2]); m.EmissionTex = m.Base; } Materials[n] = m;
            }
        }
        /// <summary>What a prop is made of for hands, feet and eyes, in its own space.</summary>
        public List<Bounds> Boxes(Layout.PropDef p, Vector3 size) => p.Parts ?? (PropColliders.TryGetValue(p.Type ?? p.Id, out var l) && l.Count > 0 ? l : new List<Bounds> { new(Vector3.up * size.y / 2, size) });
        /// <summary>The same as the building has it: every solid prop of the plan as boxes that stand still.</summary>
        public void AddProps(Layout l, List<Solid> to) { foreach (var p in l.Props) { if (!p.Solid || p.Dynamic) continue; var size = p.Size.sqrMagnitude > .0001f ? p.Size : PropSizes.TryGetValue(p.Type ?? p.Id, out var s) ? s : l.PropTypes.TryGetValue(p.Type ?? "", out var t) ? t.Size : Vector3.one * .4f; var q = Quaternion.Euler(0, p.Yaw, 0); foreach (var b in Boxes(p, size)) to.Add(new Solid { Id = p.Id, Kind = "furniture", Center = p.Pos + q * b.center, Size = b.size, Rot = q }); } }
        /// <summary>The lighter versions of the props, and which level draws them.</summary>
        public readonly LightModels Light = new();
        /// <summary>Art/Props/catalog.json: sizes, colliders in prop space and the lighter versions.</summary>
        public void ReadPropCatalog(string json)
        {
            var j = JObject.Parse(json); if (!(j["types"] is JObject ts)) return;
            foreach (var (n, v) in ts)
            {
                if (v["size"] is JArray s) PropSizes[n] = new Vector3((float)s[0], (float)s[1], (float)s[2]); var l = new List<Bounds>();
                if (v["colliders"] is JArray cs) foreach (var c in cs) l.Add(new Bounds(new Vector3((float)c[0], (float)c[1], (float)c[2]), new Vector3((float)c[3], (float)c[4], (float)c[5]))); else if (PropSizes.TryGetValue(n, out var z)) l.Add(new Bounds(new Vector3(0, z.y / 2, 0), z)); PropColliders[n] = l;
                if (v["light"] is JObject lighter) foreach (var (kind, w) in lighter) Light.Add(n, "_" + kind, (int)w["tris"], (float)w["err"]);
            }
        }
        /// <summary>The few looks the building needs when no material list has been delivered.</summary>
        public MatSpec Find(string name)
        {
            if (name != null && Materials.TryGetValue(name, out var m)) return m; if (name == null) return null;
            foreach (var (n, set, col, metal, smooth, nstr) in Basic) if (n == name) return Materials[name] = new MatSpec { Name = n, Base = set + "_a", Normal = set + "_n", Mask = set + "_m", Color = Hex(col), Metallic = metal, Smooth = smooth, NormalScale = nstr };
            foreach (var (n, col, e, layer) in Glow) if (n == name) return Materials[name] = new MatSpec { Name = n, Base = "smooth_a", Normal = "smooth_n", Mask = "smooth_m", Smooth = .8f, NormalScale = .3f, Emission = Linear(Hex(col)) * e, Layer = layer }; return null;
        }
        static readonly (string, string, string, float, float, float)[] Basic =
        {
            ("mat_wall_cream", "plaster", "f1e3c4", 0, .9f, .7f), ("mat_wall_teal", "plaster", "2f8a88", 0, .9f, .7f), ("mat_wall_coral", "plaster", "dc5f48", 0, .9f, .7f), ("mat_wall_mustard", "plaster", "e6a624", 0, .9f, .7f), ("mat_wall_navy", "plaster", "26365e", 0, .9f, .7f), ("mat_wall_purple", "plaster", "4b2f7a", 0, .9f, .7f), ("mat_wall_service", "plaster", "a9ad97", 0, .9f, .7f), ("mat_wall_burgundy", "plaster", "6d1a2b", 0, .9f, .7f), ("mat_wall_mauve", "plaster", "a9789a", 0, .9f, .7f), ("mat_wall_black", "plaster", "17171b", 0, .9f, .7f),
            ("mat_ceil_white", "plaster", "f6f0e2", 0, .7f, .5f), ("mat_ceil_tile", "ceiltile", "fbf6ea", 0, .5f, 1), ("mat_ceil_black", "plaster", "0e0e12", 0, .5f, .8f), ("mat_ceil_concrete", "concrete", "8b877c", 0, .5f, 1), ("mat_terrazzo_cream", "terrazzo", "fff3dd", 0, 1.05f, .5f), ("mat_parquet", "parquet", "ffffff", 0, 1, 1), ("mat_checker", "checker", "ffffff", 0, 1, 1), ("mat_lino", "lino", "ffffff", 0, 1, 1),
            ("mat_carpet_cinema", "carpet_cinema", "ffffff", 0, .3f, 1), ("mat_carpet_arcade", "carpet_arcade", "ffffff", 0, .3f, 1), ("mat_carpet_taupe", "carpet", "b59b84", 0, .3f, 1), ("mat_carpet_navy", "carpet", "33446e", 0, .3f, 1), ("mat_playmat", "mats_play", "ffffff", 0, .9f, 1), ("mat_planks_old", "oldplanks", "cfc0ae", 0, .8f, 1), ("mat_concrete", "concrete", "a8a498", 0, .6f, 1), ("mat_concrete_floor", "concretefloor", "d8d2c4", 0, .8f, 1), ("mat_stone", "stone", "e6d8c2", 0, .7f, 1.2f), ("mat_brick_paint", "brick", "c9c3ae", 0, .8f, 1), ("mat_tile_mint", "tile", "b5d6c8", 0, 1, 1),
            ("mat_wood_oak", "veneer", "d9a066", 0, 1.1f, .8f), ("mat_wood_walnut", "veneer", "6a4028", 0, 1.1f, .8f), ("mat_wood_white", "veneer", "ece6da", 0, 1.1f, .8f), ("mat_steel", "brushed", "c9cbcc", .92f, .95f, .5f), ("mat_brass", "brushed", "e8b04a", .92f, 1, .5f), ("mat_darkmetal", "brushed", "4d4f55", .85f, .85f, .6f), ("mat_corrugated", "corrugated", "aeb0ab", .7f, .9f, 1), ("mat_diamond", "diamond", "6f7276", .8f, .9f, 1),
            ("mat_metalpaint_green", "smooth", "5f8f70", .15f, .8f, 1), ("mat_metalpaint_grey", "smooth", "8e9490", .15f, .8f, 1), ("mat_metalpaint_red", "smooth", "a92f26", .15f, .8f, 1), ("mat_metalpaint_cream", "smooth", "d8cfb4", .15f, .8f, 1), ("mat_plastic_black", "smooth", "1b1b1f", 0, 1, .5f), ("mat_plastic_white", "smooth", "f3f0e8", 0, 1, .5f), ("mat_plastic_grey", "smooth", "8b8d90", 0, 1, .5f), ("mat_velvet_red", "velvet", "8e1424", 0, .4f, 1), ("mat_velvet_teal", "velvet", "1f6a6c", 0, .4f, 1), ("mat_wallpaint_blue", "wallpaint", "6b6b61", 0, .7f, 1), ("mat_cardboard", "cardboard", "ffffff", 0, .6f, 1),
        };
        static readonly (string, string, float, int)[] Glow = { ("emi_panel_warm", "ffe3b3", 5, 0), ("emi_tube_cool", "dff0e6", 6, 0), ("emi_cove", "ffd08a", 4.5f, 0), ("emi_bulb", "ffcf7d", 9, 2), ("emi_em_exit", "22ff77", 3.5f, 1), ("emi_em_sign", "22ff77", 1.1f, 1), ("emi_em_lamp", "e9f2ff", 12, 1), ("emi_sky", "6f8fd8", .7f, 1), ("emi_door_gap", "ffb468", 6, 2) };
    }
}
