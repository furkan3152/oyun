using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.World
{
    /// <summary>The bare building from layout.json: floors, walls, ceilings, lamps, steps. It stands in for a room whose model has not been made, so every room can always be walked, lit and played.</summary>
    public static class Shell
    {
        sealed class Part { public readonly List<Vector3> P = new(), N = new(); public readonly List<Vector2> U = new(); public readonly List<int> T = new(); }
        public struct Style { public string Floor, Wall, Low, Ceiling, Lamp; public float Tile; }
        public static Style Of(string style) => style switch
        {
            "concourse" or "entrance" => S("mat_terrazzo_cream", "mat_wall_cream", "mat_wall_teal", "mat_ceil_white"), "fashion" => S("mat_parquet", "mat_wall_mauve", "mat_wood_oak", "mat_ceil_white"), "fitting" => S("mat_carpet_taupe", "mat_wall_mauve", null, "mat_ceil_white"), "toys" => S("mat_checker", "mat_wall_mustard", "mat_wall_coral", "mat_ceil_white"),
            "electronics" => S("mat_carpet_navy", "mat_wall_navy", null, "mat_ceil_black"), "coffee" => S("mat_wood_walnut", "mat_wall_coral", "mat_wood_walnut", "mat_ceil_white"), "food" => S("mat_terrazzo_cream", "mat_wall_coral", "mat_tile_mint", "mat_ceil_white"), "cinema" => S("mat_carpet_cinema", "mat_wall_burgundy", "mat_wood_walnut", "mat_ceil_black"), "cinema_hall" => S("mat_carpet_cinema", "mat_velvet_red", null, "mat_ceil_black"),
            "playhouse" => S("mat_playmat", "mat_wall_teal", "mat_wall_mustard", "mat_ceil_white"), "arcade" => S("mat_carpet_arcade", "mat_wall_purple", null, "mat_ceil_black"), "restroom" => S("mat_tile_mint", "mat_wall_cream", "mat_tile_mint", "mat_ceil_tile"), "security" => S("mat_lino", "mat_wall_service", null, "mat_ceil_tile"), "chapel" => S("mat_stone", "mat_stone", null, "mat_stone"),
            "studio" => S("mat_planks_old", "mat_wall_black", null, "mat_ceil_black"), "closed" => S("mat_concrete_floor", "mat_wall_service", null, "mat_ceil_concrete"), "archive" => S("mat_lino", "mat_wall_service", null, "mat_ceil_concrete", "emi_tube_cool"),
            "home" => S("mat_carpet_taupe", "mat_wall_mauve", "mat_wood_oak", "mat_ceil_black"), "home_stairs" => S("mat_carpet_taupe", "mat_wall_mauve", "mat_wood_oak", "mat_ceil_white"), "concourse_old" => S("mat_terrazzo_cream", "mat_wall_cream", "mat_wall_coral", "mat_ceil_tile"), "salon" => S("mat_checker", "mat_wall_mauve", "mat_tile_mint", "mat_ceil_white"), "portrait" => S("mat_carpet_navy", "mat_wall_burgundy", "mat_wood_walnut", "mat_ceil_black"),
            "pets" => S("mat_lino", "mat_wall_teal", "mat_tile_mint", "mat_ceil_tile", "emi_tube_cool"), "travel" => S("mat_carpet_navy", "mat_wall_mustard", null, "mat_ceil_tile"), "firstaid" => S("mat_lino", "mat_wall_cream", "mat_tile_mint", "mat_ceil_tile", "emi_tube_cool"), "staff" or "office" => S("mat_lino", "mat_wall_cream", null, "mat_ceil_tile"), "lobby" => S("mat_lino", "mat_wall_cream", "mat_wall_teal", "mat_ceil_tile"),
            "stock" or "workshop" or "costume" => S("mat_concrete_floor", "mat_wall_service", null, "mat_ceil_concrete", "emi_tube_cool"), "carpark" => S("mat_concrete_floor", "mat_concrete", "mat_wall_mustard", "mat_ceil_concrete", "emi_tube_cool"), "trailer" => S("mat_planks_old", "mat_corrugated", null, "mat_corrugated", "emi_tube_cool"), "plant" => S("mat_diamond", "mat_concrete", null, "mat_ceil_concrete", "emi_tube_cool"),
            "attic" => S("mat_diamond", "mat_concrete", null, "mat_ceil_black"), "roof" => S("mat_concrete_floor", "mat_concrete", null, "mat_ceil_black"), "bedroom" => S("mat_carpet_taupe", "mat_wallpaint_blue", null, "mat_ceil_white"), _ => S("mat_concrete_floor", "mat_brick_paint", "mat_concrete", "mat_ceil_concrete", "emi_tube_cool"),
        };
        static Style S(string f, string w, string low, string c, string lamp = "emi_panel_warm") => new() { Floor = f, Wall = w, Low = low, Ceiling = c, Lamp = lamp, Tile = 2 };

        public sealed class Builder
        {
            readonly Dictionary<string, Part> parts = new(); public IEnumerable<(string mat, IReadOnlyList<Vector3> points)> Parts { get { foreach (var (n, p) in parts) yield return (n, p.P); } } Part Get(string mat) { if (!parts.TryGetValue(mat, out var p)) parts[mat] = p = new Part(); return p; }
            /// <summary>Corners counter-clockwise seen from the front; uv in metres.</summary>
            public void Quad(string mat, Vector3 a, Vector3 b, Vector3 c, Vector3 d, float tile = 2f)
            {
                var p = Get(mat); var n = Vector3.Cross(b - a, d - a).normalized * -1f; int i = p.P.Count; p.P.Add(a); p.P.Add(b); p.P.Add(c); p.P.Add(d); var an = new Vector3(Mathf.Abs(n.x), Mathf.Abs(n.y), Mathf.Abs(n.z));
                foreach (var v in new[] { a, b, c, d }) { p.N.Add(n); p.U.Add((an.y > .6f ? new Vector2(v.x, v.z) : an.x > an.z ? new Vector2(v.z, v.y) : new Vector2(v.x, v.y)) / tile); }
                p.T.Add(i); p.T.Add(i + 2); p.T.Add(i + 1); p.T.Add(i); p.T.Add(i + 3); p.T.Add(i + 2);
            }
            /// <summary>Rectangle facing along n; centre, half size along its two axes.</summary>
            public void Face(string mat, Vector3 c, Vector3 n, float w, float h, float tile = 2f) { var up = Mathf.Abs(n.y) > .9f ? Vector3.forward : Vector3.up; var r = Vector3.Cross(n, up) * (w / 2); var u = up * (h / 2); Quad(mat, c - r - u, c + r - u, c + r + u, c - r + u, tile); }
            public void Box(string mat, Vector3 c, Vector3 s, Quaternion? rot = null, float tile = 1f)
            {
                var q = rot ?? Quaternion.identity; var h = s / 2;
                void F(Vector3 n, Vector3 u, Vector3 v) { var o = c + q * n; Quad(mat, o + q * (-u - v), o + q * (u - v), o + q * (u + v), o + q * (v - u), tile); }
                var x = Vector3.right * h.x; var y = Vector3.up * h.y; var z = Vector3.forward * h.z; F(z, -x, y); F(-z, x, y); F(x, z, y); F(-x, -z, y); F(y, x, z); F(-y, -x, z);
            }
            public GameObject Build(string name, Transform parent, System.Func<string, Material> mat, bool shadows = true)
            {
                if (parts.Count == 0) return null; var g = new GameObject(name) { layer = Lay.World }; g.transform.SetParent(parent, false); var mesh = new Mesh { name = name, subMeshCount = parts.Count }; var P = new List<Vector3>(); var N = new List<Vector3>(); var U = new List<Vector2>(); int k = 0; var ms = new Material[parts.Count]; var starts = new List<int>();
                foreach (var p in parts.Values) { starts.Add(P.Count); P.AddRange(p.P); N.AddRange(p.N); U.AddRange(p.U); } if (P.Count > 65000) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                mesh.SetVertices(P); mesh.SetNormals(N); mesh.SetUVs(0, U); foreach (var (n, p) in parts) { mesh.SetTriangles(p.T, k, false, starts[k]); ms[k++] = mat(n); }
                mesh.RecalculateTangents(); mesh.RecalculateBounds(); g.AddComponent<MeshFilter>().sharedMesh = mesh; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterials = ms; r.shadowCastingMode = shadows ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off; r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off; r.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off; return g;
            }
        }

        public static Builder Room(Layout l, Layout.Room r, LightField field, int zone)
        {
            var b = new Builder(); var st = Of(r.Style); float top = r.Y + r.H;
            if (l.OnWalkways(r.Storey)) Attic(b, l, r, st); else foreach (var f in Solids.Floor(l, r)) b.Face(st.Floor, new Vector3(f.center.x, r.Y, f.center.y), Vector3.up, f.width, f.height);
            foreach (var f in Solids.Ceiling(l, r)) b.Face(st.Ceiling, new Vector3(f.center.x, top, f.center.y), Vector3.down, f.width, f.height, st.Ceiling == "mat_ceil_tile" ? 2.4f : 2f);
            foreach (var w in l.Walls) Sides(l, r, b, st, w.Center, w.Size);
            foreach (var k in l.Blocks) if (k.Center.y - k.Size.y / 2 > r.Y - .5f && k.Center.y < top && r.XZ.Contains(new Vector2(k.Center.x, k.Center.z)) && k.Kind != "lift") b.Box("mat_wall_teal", k.Center, k.Size, null, 2);
            foreach (var k in l.Blocks) if (k.Kind == "lift" && Mathf.Abs(k.Center.y - k.Size.y / 2 - r.Y) < .5f && r.XZ.Contains(new Vector2(k.Center.x, k.Center.z))) foreach (var s in Solids.Lift(l, k)) if (s.Kind == "lift") b.Box("mat_steel", s.Center, s.Size, null, 2);
            foreach (var c in l.Pillars) if (Mathf.Abs(c.Foot.y - r.Y) < .5f && r.XZ.Contains(new Vector2(c.Foot.x, c.Foot.z))) Column(b, c.Foot, r.H, c.Radius);
            for (int i = 0; i < field.CountIn(zone); i++) { var f = field.At(zone, i); if (f.Layer == LightLayer.Main && Mathf.Abs(f.Pos.y - top) < .3f) { b.Box(st.Lamp, f.Pos + Vector3.up * .035f, new Vector3(1.2f, .05f, .3f)); } }
            foreach (var h in l.Holes) if (h.Kind != "glass_floor") Fascia(b, l, h, r);
            foreach (var q in l.Ramps.Values) { float lo = Mathf.Min(q.YMin, q.YMax); if (Mathf.Abs(lo - r.Y) < .5f && r.XZ.Overlaps(q.XZ)) Steps(b, q); }
            foreach (var d in l.Doors.Values) Frame(b, l, d, r); foreach (var f in l.Fronts.Values) if (l.RoomAt(f.Pos + Quaternion.Euler(0, f.Yaw, 0) * Vector3.forward * .3f + Vector3.up) == r.Id) Front(b, l, f); return b;
        }
        /// <summary>The pieces of a front in its own plane (x to the right of the front, y up): it leaves the doors free that lead through it.</summary>
        public static List<Rect> FrontPieces(Layout l, Layout.FrontDef f)
        {
            var list = new List<Rect> { new(-f.W / 2, 0, f.W, f.H) }; var inv = Quaternion.Inverse(Quaternion.Euler(0, f.Yaw, 0)); foreach (var d in l.Doors.Values) { var p = inv * (d.Pos - f.Pos); if (!d.Hidden && Mathf.Abs(p.z) < .3f && Mathf.Abs(p.y) < .5f && Mathf.Abs(p.x) < f.W / 2) Solids.Subtract(list, new Rect(p.x - d.W / 2, 0, d.W, d.H)); } return list;
        }
        static void Front(Builder b, Layout l, Layout.FrontDef f)
        {
            var q = Quaternion.Euler(0, f.Yaw, 0); string look = f.Look ?? "", mat = f.Sealed || look.Contains("steel") ? "mat_steel" : look.Contains("shutter") || look.Contains("hatch") ? "mat_corrugated" : look.Contains("boards") ? "mat_planks_old" : look.Contains("wooden") ? "mat_wood_oak" : look.Contains("stone") ? "mat_stone" : "mat_cardboard";
            foreach (var r in FrontPieces(l, f)) b.Box(mat, f.Pos + q * new Vector3(r.center.x, r.center.y, l.WallThickness / 2 + .015f), new Vector3(r.width, r.height, .03f), q);
        }
        public const string SignPlate = "mat_plastic_white", SignGlow = "emi_em_sign";
        /// <summary>
        /// A sign that says EXIT and where: a white case, only the letters and the arrow glow, so it can be read and is no lamp of its own. Seen from the front the
        /// arrow is the one of the plan. Who sees the back walks away from the way out: he gets the same direction from his side, and an arrow that turns round where the front says straight on.
        /// </summary>
        public static void Sign(Builder b, Layout.SignDef s, string plate = SignPlate, string glow = SignGlow)
        {
            var q = Quaternion.Euler(0, s.Yaw, 0); bool hangs = s.Kind == "hanging"; var size = hangs ? new Vector3(.52f, .22f, .05f) : new Vector3(.40f, .17f, .03f); b.Box(plate, s.Pos, size, q); if (hangs) for (int k = -1; k <= 1; k += 2) b.Box("mat_darkmetal", s.Pos + q * new Vector3(k * .2f, .24f, 0), new Vector3(.012f, .28f, .012f), q);
            for (int side = 1; side >= (hangs ? -1 : 1); side -= 2) foreach (var (from, to, wide) in SignStrokes(s.Arrow, side < 0))
            {
                // Whoever reads it looks at its face, so his right is its left.
                Vector3 At(Vector2 p) => s.Pos + q * new Vector3(-p.x * size.y * side, p.y * size.y, (size.z / 2 + .004f) * side); var u = (to - from).normalized * (wide / 2); var v = new Vector2(-u.y, u.x); b.Quad(glow, At(from - v), At(to - v), At(to + v), At(from + v));
            }
        }
        /// <summary>The strokes of the letters and of the arrow as the reader sees them: x to his right, y up, in heights of the plate. The plate is 2.36 wide.</summary>
        public static List<(Vector2 from, Vector2 to, float wide)> SignStrokes(string arrow, bool back)
        {
            var l = new List<(Vector2, Vector2, float)>(); void L(float x0, float y0, float x1, float y1, float w = .11f) => l.Add((new Vector2(x0, y0), new Vector2(x1, y1), w));
            string a = !back ? arrow : arrow switch { "left" => "right", "right" => "left", "ahead" => "back", "back" => "ahead", _ => arrow }; float x = a == "left" ? -.50f : -.94f, h = .27f;
            L(x + .055f, -h, x + .055f, h); foreach (float y in new[] { -h + .055f, 0, h - .055f }) L(x + .11f, y, x + (y == 0 ? .30f : .34f), y);
            L(x + .45f, -h + .03f, x + .75f, h - .03f, .12f); L(x + .45f, h - .03f, x + .75f, -h + .03f, .12f); L(x + .90f, -h, x + .90f, h); L(x + 1.20f, -h, x + 1.20f, h - .11f); L(x + 1.02f, h - .055f, x + 1.38f, h - .055f);
            float c = a == "left" ? -.88f : .80f; const float t = .085f; void Head(Vector2 tip, Vector2 d) { var n = new Vector2(-d.y, d.x); foreach (int k in new[] { -1, 1 }) { var e = tip - d * .19f + n * (k * .19f); l.Add((e, tip, t)); } }
            switch (a)
            {
                case "left": L(c - .16f, 0, c + .20f, 0, t); Head(new Vector2(c - .20f, 0), Vector2.left); break; case "right": L(c - .20f, 0, c + .16f, 0, t); Head(new Vector2(c + .20f, 0), Vector2.right); break;
                case "back": L(c + .22f, -.27f, c + .22f, .20f, t); L(c + .2625f, .2425f, c - .1225f, .2425f, t); L(c - .08f, .20f, c - .08f, -.20f, t); Head(new Vector2(c - .08f, -.26f), Vector2.down); break;
                default: L(c, -.27f, c, .20f, t); Head(new Vector2(c, .27f), Vector2.up); break;
            }
            return l;
        }
        /// <summary>In the cabin of a lift, which belongs to this room and lies outside it: it has a lining of its own.</summary>
        static bool Shaft(Layout l, Layout.Room r, Vector3 p) { var q = new Vector2(p.x, p.z); if (r.XZ.Contains(q)) return false; foreach (var d in l.Lifts.Values) if (d.Shaft.Contains(q)) return true; return false; }
        // A wall belongs to the room its face looks into, cut where the rooms behind it change.
        static void Sides(Layout l, Layout.Room r, Builder b, Style st, Vector3 c, Vector3 s)
        {
            if (c.y - s.y / 2 > r.Y + r.H - .05f || c.y + s.y / 2 < r.Y + .05f) return; bool x = s.x >= s.z; float len = x ? s.x : s.z, half = (x ? s.z : s.x) / 2, a0 = (x ? c.x : c.z) - len / 2; var cuts = new List<float> { a0, a0 + len };
            foreach (var o in l.Rooms.Values) if (o.Storey == r.Storey) foreach (float e in x ? new[] { o.XZ.xMin, o.XZ.xMax } : new[] { o.XZ.yMin, o.XZ.yMax }) if (e > a0 + .01f && e < a0 + len - .01f) cuts.Add(e); cuts.Sort();
            for (int side = -1; side <= 1; side += 2) for (int i = 0; i + 1 < cuts.Count; i++)
            {
                float w = cuts[i + 1] - cuts[i], m = (cuts[i] + cuts[i + 1]) / 2; if (w < .02f) continue; var n = (x ? Vector3.forward : Vector3.right) * side; var f = x ? new Vector3(m, c.y, c.z) : new Vector3(c.x, c.y, m); if (l.RoomAt(new Vector3(f.x, r.Y + 1, f.z) + n * (half + .15f)) != r.Id || Shaft(l, r, f + n * (half + .15f))) continue; f += n * half;
                float y0 = c.y - s.y / 2, y1 = c.y + s.y / 2, split = r.Y + 1.05f; if (st.Low != null && y0 < split && y1 > split) { b.Face(st.Low, new Vector3(f.x, (y0 + split) / 2, f.z), n, w, split - y0); b.Face(st.Wall, new Vector3(f.x, (split + y1) / 2, f.z), n, w, y1 - split); } else b.Face(st.Low != null && y1 <= split ? st.Low : st.Wall, f, n, w, s.y);
                if (y0 < r.Y + .02f) b.Box("mat_wood_walnut", new Vector3(f.x, r.Y + .06f, f.z) + n * .01f, x ? new Vector3(w, .12f, .02f) : new Vector3(.02f, .12f, w));
            }
            for (int e = -1; e <= 1; e += 2) { var n = (x ? Vector3.right : Vector3.forward) * e; var f = c + n * (len / 2); if (l.RoomAt(new Vector3(f.x, r.Y + 1, f.z) + n * .1f) == r.Id && !Shaft(l, r, f + n * .1f)) b.Face(st.Wall, f, n, half * 2, s.y); }
            if (c.y - s.y / 2 > r.Y + 1.5f && l.RoomAt(new Vector3(c.x, r.Y + 1, c.z)) == r.Id) b.Face(st.Wall, c + Vector3.down * (s.y / 2), Vector3.down, s.x, s.z); if (s.y < 1.3f && c.y < r.Y + 1.2f && l.RoomAt(new Vector3(c.x, r.Y + 1, c.z)) == r.Id) b.Face("mat_wood_walnut", c + Vector3.up * (s.y / 2), Vector3.up, s.x, s.z);
        }
        // Grating to walk on, and beside it the back of the ceilings one storey down.
        static void Attic(Builder b, Layout l, Layout.Room r, Style st)
        {
            foreach (var f in Solids.Floor(l, r)) b.Box(st.Floor, new Vector3(f.center.x, r.Y - Solids.Grating / 2, f.center.y), new Vector3(f.width, Solids.Grating, f.height));
            var tiles = new List<Rect> { r.XZ }; foreach (var h in l.Holes) if (h.Id == r.Storey) Solids.Subtract(tiles, Solids.RectOf(h)); var under = l.Below(r.Storey); float y = under == null ? r.Y - .5f : under.Y + under.H + .12f; foreach (var f in tiles) b.Face("mat_ceil_concrete", new Vector3(f.center.x, y, f.center.y), Vector3.up, f.width, f.height);
        }
        static void Column(Builder b, Vector3 c, float h, float r) { const int n = 20; for (int i = 0; i < n; i++) { Vector3 A(int k) => new(Mathf.Cos(k * 2 * Mathf.PI / n) * r, 0, Mathf.Sin(k * 2 * Mathf.PI / n) * r); var a = c + A(i); var d = c + A(i + 1); b.Quad("mat_wall_coral", a, d, d + Vector3.up * 1.05f, a + Vector3.up * 1.05f); b.Quad("mat_wall_cream", a + Vector3.up * 1.05f, d + Vector3.up * 1.05f, d + Vector3.up * h, a + Vector3.up * h); } }
        // The edge of a hole shows the thickness of the storey.
        static void Fascia(Builder b, Layout l, Layout.Box h, Layout.Room r)
        {
            float y = l.FloorY(h.Id); var hr = Solids.RectOf(h); if (Mathf.Abs(r.Y + r.H - y) > .9f || !r.XZ.Overlaps(hr)) return; float t = y - (r.Y + r.H), m = y - t / 2; if (t < .02f) return;
            if (!Solids.Common(r.XZ, hr, out var q)) return; string mat = l.OnWalkways(h.Id) ? "mat_ceil_white" : "mat_brass"; // a hole over two rooms: each has the edges on its side
            if (q.yMin == hr.yMin) b.Face(mat, new Vector3(q.center.x, m, hr.yMin), Vector3.forward, q.width, t); if (q.yMax == hr.yMax) b.Face(mat, new Vector3(q.center.x, m, hr.yMax), Vector3.back, q.width, t); if (q.xMin == hr.xMin) b.Face(mat, new Vector3(hr.xMin, m, q.center.y), Vector3.right, q.height, t); if (q.xMax == hr.xMax) b.Face(mat, new Vector3(hr.xMax, m, q.center.y), Vector3.left, q.height, t);
        }
        static void Steps(Builder b, Layout.Ramp q)
        {
            float run = q.AlongX ? q.XZ.width : q.XZ.height, rise = q.YMax - q.YMin; int n = Mathf.Max(1, Mathf.RoundToInt(Mathf.Abs(rise) / .19f)); string mat = q.Style == "escalator" ? "mat_corrugated" : "mat_diamond"; float d = run / n, h = Mathf.Abs(rise) / n;
            for (int i = 0; i < n; i++) { float k = (i + .5f) / n, top = Mathf.Lerp(q.YMin, q.YMax, k) + h * .5f - .06f; var c = q.AlongX ? new Vector3(q.XZ.xMin + k * run, top - h * .75f, q.XZ.center.y) : new Vector3(q.XZ.center.x, top - h * .75f, q.XZ.yMin + k * run); b.Box(mat, c, q.AlongX ? new Vector3(d, h * 1.5f, q.XZ.height - .1f) : new Vector3(q.XZ.width - .1f, h * 1.5f, d)); }
        }
        static void Frame(Builder b, Layout l, Layout.DoorDef d, Layout.Room r)
        {
            if (d.Hidden) return; var n = d.AlongX ? Vector3.forward : Vector3.right; var u = d.AlongX ? Vector3.right : Vector3.forward; string near = l.RoomAt(d.Pos + n * .5f + Vector3.up) ?? l.RoomAt(d.Pos - n * .5f + Vector3.up); if (near != r.Id) return;
            string mat = d.Kind == "glass" || d.Kind == "lift" || d.Kind == "shutter" ? "mat_steel" : d.Kind == "wood" ? "mat_wood_walnut" : "mat_metalpaint_grey"; float t = l.WallThickness + .05f; Vector3 Size(float w, float h, float th) => d.AlongX ? new Vector3(w, h, th) : new Vector3(th, h, w);
            for (int k = -1; k <= 1; k += 2) b.Box(mat, d.Pos + u * (k * (d.W / 2 + .03f)) + Vector3.up * d.H / 2, Size(.06f, d.H, t)); b.Box(mat, d.Pos + Vector3.up * (d.H + .03f), Size(d.W + .12f, .06f, t));
            if (l.Signs.Count == 0 && (d.Kind == "metal" || d.Kind == "exit")) for (int k = -1; k <= 1; k += 2) if (l.RoomAt(d.Pos + n * (k * .5f) + Vector3.up) != null) b.Box("emi_em_exit", d.Pos + n * (k * (t / 2 + .02f)) + Vector3.up * (d.H + .2f), Size(.34f, .16f, .03f));
        }
    }
}
