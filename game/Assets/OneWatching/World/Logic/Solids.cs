using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.World
{
    /// <summary>One box of the building: collision, line of sight and navigation are all made from this list, so they always agree with layout.json.</summary>
    public struct Solid { public string Id, Kind; public Vector3 Center, Size; public Quaternion Rot; /** blocks sight */ public bool Opaque; public bool Walkable; }
    public static class Solids
    {
        public const float Slab = .3f, Grating = .06f, RailHeight = 1.08f;
        public static void Subtract(List<Rect> list, Rect hole)
        {
            for (int i = list.Count - 1; i >= 0; i--)
            {
                var r = list[i]; float x0 = Mathf.Max(r.xMin, hole.xMin), x1 = Mathf.Min(r.xMax, hole.xMax), z0 = Mathf.Max(r.yMin, hole.yMin), z1 = Mathf.Min(r.yMax, hole.yMax);
                if (x1 - x0 < 1e-3f || z1 - z0 < 1e-3f) continue; list.RemoveAt(i);
                if (z0 - r.yMin > 1e-3f) list.Add(Rect.MinMaxRect(r.xMin, r.yMin, r.xMax, z0)); if (r.yMax - z1 > 1e-3f) list.Add(Rect.MinMaxRect(r.xMin, z1, r.xMax, r.yMax));
                if (x0 - r.xMin > 1e-3f) list.Add(Rect.MinMaxRect(r.xMin, z0, x0, z1)); if (r.xMax - x1 > 1e-3f) list.Add(Rect.MinMaxRect(x1, z0, r.xMax, z1));
            }
        }
        public static Rect RectOf(Layout.Box b) => new(b.Center.x - b.Size.x / 2, b.Center.z - b.Size.z / 2, b.Size.x, b.Size.z);
        /// <summary>The part of b that lies in a; nothing when they only touch.</summary>
        public static bool Common(Rect a, Rect b, out Rect c) { c = Rect.MinMaxRect(Mathf.Max(a.xMin, b.xMin), Mathf.Max(a.yMin, b.yMin), Mathf.Min(a.xMax, b.xMax), Mathf.Min(a.yMax, b.yMax)); return c.width > .05f && c.height > .05f; }
        /// <summary>Floor of a room without the holes in it and without the rooms that stand inside it. Above the ceilings only the walkways.</summary>
        public static List<Rect> Floor(Layout l, Layout.Room r)
        {
            if (l.OnWalkways(r.Storey)) return Gratings(l, r.XZ); var list = new List<Rect> { r.XZ }; foreach (var h in l.Holes) if (h.Id == r.Storey) Subtract(list, RectOf(h)); foreach (var o in l.Rooms.Values) if (o.Inside == r.Id) Subtract(list, o.XZ); return list;
        }
        /// <summary>The walkways inside a rectangle, cut so that no piece lies on another one.</summary>
        public static List<Rect> Gratings(Layout l, Rect area)
        {
            var list = new List<Rect>(); for (int i = 0; i < l.Walkways.Count; i++) { if (!Common(area, l.Walkways[i], out var c)) continue; var part = new List<Rect> { c }; for (int k = 0; k < i; k++) Subtract(part, l.Walkways[k]); list.AddRange(part); } return list;
        }
        /// <summary>Ceiling of a room: open where the storey above has a hole, and under the sky.</summary>
        public static List<Rect> Ceiling(Layout l, Layout.Room r)
        {
            var list = new List<Rect>(); if (r.Outdoor) return list; list.Add(r.XZ); string up = l.Above(r.Storey)?.Id; foreach (var h in l.Holes) if (h.Id == up) Subtract(list, RectOf(h)); foreach (var o in l.Rooms.Values) if (o.Inside == r.Id) Subtract(list, o.XZ); return list;
        }
        /// <summary>The part of the ceiling that no slab of the storey above covers. Nobody walks on it, but it stops rain, light and whatever climbs on ceilings.</summary>
        public static List<Rect> Roof(Layout l, Layout.Room r)
        {
            var list = Ceiling(l, r); string up = l.Above(r.Storey)?.Id; if (up != null && !l.OnWalkways(up)) foreach (var o in l.Rooms.Values) if (o.Storey == up) Subtract(list, o.XZ); return list;
        }

        public static List<Solid> Build(Layout l)
        {
            var s = new List<Solid>(); void Box(string id, string kind, Vector3 c, Vector3 size, bool opaque = true, bool walk = false, Quaternion? rot = null) => s.Add(new Solid { Id = id, Kind = kind, Center = c, Size = size, Rot = rot ?? Quaternion.identity, Opaque = opaque, Walkable = walk });
            foreach (var w in l.Walls) Box(null, "wall", w.Center, w.Size); foreach (var g in l.Glass) Box(g.Id, "glass", g.Center, new Vector3(Mathf.Max(g.Size.x, .06f), g.Size.y, Mathf.Max(g.Size.z, .06f)), false);
            foreach (var b in l.Blocks) if (b.Kind != "lift") Box(b.Id, "block", b.Center, b.Size); else LiftShaft(l, b, Box);
            foreach (var c in l.Pillars) Box(null, "column", c.Foot + Vector3.up * (c.H / 2), new Vector3(c.Radius * 16 / 9, c.H, c.Radius * 16 / 9));
            foreach (var r in l.Rooms.Values)
            {
                bool grating = l.OnWalkways(r.Storey); float slab = grating ? Grating : Slab; foreach (var f in Floor(l, r)) Box(r.Id, grating ? "walkway" : "floor", new Vector3(f.center.x, r.Y - slab / 2, f.center.y), new Vector3(f.width, slab, f.height), !grating, true);
                foreach (var f in Roof(l, r)) Box(r.Id, "roof", new Vector3(f.center.x, r.Y + r.H + .1f, f.center.y), new Vector3(f.width, .2f, f.height));
            }
            foreach (var h in l.Holes)
            {
                float y = l.FloorY(h.Id); var hr = RectOf(h); if (l.OnWalkways(h.Id)) continue; // the walkways have rails of their own
                if (h.Kind == "glass_floor") Box("glass_floor", "glass_floor", new Vector3(hr.center.x, y - .05f, hr.center.y), new Vector3(hr.width, .1f, hr.height), false, true); else Rails(l, h, hr, y, Box);
                if (h.Kind == "skylight") Box("skylight", "skylight", new Vector3(hr.center.x, y - .05f, hr.center.y), new Vector3(hr.width, .1f, hr.height), false);
            }
            foreach (var w in l.Walkways) WalkwayRails(l, w, Box);
            foreach (var r in l.Ramps.Values)
            {
                float dy = r.YMax - r.YMin, run = r.AlongX ? r.XZ.width : r.XZ.height, w = r.AlongX ? r.XZ.height : r.XZ.width, len = Mathf.Sqrt(run * run + dy * dy), a = Mathf.Atan2(dy, run) * Mathf.Rad2Deg;
                var rot = r.AlongX ? Quaternion.Euler(0, 0, a) : Quaternion.Euler(-a, 0, 0); var up = rot * Vector3.up; var top = new Vector3(r.XZ.center.x, (r.YMin + r.YMax) / 2, r.XZ.center.y);
                Vector3 Size(float along, float t, float across) => r.AlongX ? new Vector3(along, t, across) : new Vector3(across, t, along);
                Box(r.Id, "ramp", top - up * .11f, Size(len, .22f, w), true, true, rot);
                var side = r.AlongX ? Vector3.forward : Vector3.right; for (int k = -1; k <= 1; k += 2) Box(r.Id, r.Style == "escalator" ? "escalator_side" : "stair_rail", top + side * (k * (w / 2 - .04f)) + Vector3.up * .5f, Size(len, .95f, .06f), false, false, rot);
            }
            return s;
        }
        /// <summary>The doors of a lift on the storey of this block: one on B, G and F, on B a second one to the east.</summary>
        public static List<Layout.DoorDef> LiftDoors(Layout l, Layout.Box b)
        {
            var list = new List<Layout.DoorDef>(); foreach (var d in l.Doors.Values) if (d.Kind == "lift" && Mathf.Abs(d.Pos.y - (b.Center.y - b.Size.y / 2)) < .5f && Mathf.Abs(d.Pos.x - b.Center.x) < b.Size.x / 2 + .3f && Mathf.Abs(d.Pos.z - b.Center.z) < b.Size.z / 2 + .3f) list.Add(d); return list;
        }
        /// <summary>The solids of one lift on one storey.</summary>
        public static List<Solid> Lift(Layout l, Layout.Box b) { var list = new List<Solid>(); LiftShaft(l, b, (id, kind, c, size, opaque, walk, rot) => list.Add(new Solid { Id = id, Kind = kind, Center = c, Size = size, Rot = rot ?? Quaternion.identity, Opaque = opaque, Walkable = walk })); return list; }
        /// <summary>Half the inner width of a cabin. It is narrower than its shaft: whoever stands in it can reach every button.</summary>
        public const float CabinHalf = 1f;
        // The cabin is a real space behind its doors: the walls belong to the block, floor and ceiling to the storey, or to the block where no room of the storey reaches into the shaft.
        static void LiftShaft(Layout l, Layout.Box b, System.Action<string, string, Vector3, Vector3, bool, bool, Quaternion?> box)
        {
            const float t = .15f; var c = b.Center; var s = b.Size; var doors = LiftDoors(l, b); if (doors.Count == 0) { box(b.Id, "block", c, s, true, false, null); return; }
            for (int side = 0; side < 4; side++)
            {
                bool x = side < 2; float sign = side % 2 == 0 ? -1 : 1, at = (x ? c.x : c.z) + sign * ((x ? s.x : s.z) - t) / 2, across = x ? s.z : s.x, mid = x ? c.z : c.x; Vector3 P(float along, float y) => x ? new Vector3(at, y, along) : new Vector3(along, y, at); Vector3 S(float len, float h) => x ? new Vector3(t, h, len) : new Vector3(len, h, t);
                var door = doors.Find(d => d.AlongX != x && Mathf.Abs((x ? d.Pos.x : d.Pos.z) - at) < .4f); if (door == null) { box(b.Id, "lift", P(mid, c.y), S(across, s.y), true, false, null); continue; }
                float m = x ? door.Pos.z : door.Pos.x, lo = m - door.W / 2 - (mid - across / 2), hi = mid + across / 2 - (m + door.W / 2), over = s.y - door.H;
                if (lo > .01f) box(b.Id, "lift", P(mid - across / 2 + lo / 2, c.y), S(lo, s.y), true, false, null); if (hi > .01f) box(b.Id, "lift", P(mid + across / 2 - hi / 2, c.y), S(hi, s.y), true, false, null); if (over > .01f) box(b.Id, "lift", P(m, c.y + s.y / 2 - over / 2), S(door.W, over), true, false, null);
            }
            bool alongX = doors[0].AlongX; float across0 = (alongX ? s.x : s.z) / 2, gap = across0 - CabinHalf - t; if (gap > .02f) for (int sign = -1; sign <= 1; sign += 2) { float at = CabinHalf + gap / 2; box(b.Id, "lift", c + (alongX ? new Vector3(sign * at, 0, 0) : new Vector3(0, 0, sign * at)), alongX ? new Vector3(gap, s.y, s.z - 2 * t) : new Vector3(s.x - 2 * t, s.y, gap), true, false, null); }
            float y = doors[0].Pos.y; string storey = null; foreach (var r in l.Rooms.Values) if (Mathf.Abs(r.Y - y) < .3f) { storey = r.Storey; break; }
            if (storey != null && !FloorAt(l, c, storey)) { box(b.Id, "floor", new Vector3(c.x, y - Slab / 2, c.z), new Vector3(s.x, Slab, s.z), true, true, null); box(b.Id, "roof", new Vector3(c.x, c.y + s.y / 2 + .1f, c.z), new Vector3(s.x, .2f, s.z), true, false, null); }
        }
        // Rails along the edges of a hole where there is floor beyond it, open where a ramp arrives.
        static void Rails(Layout l, Layout.Box h, Rect r, float y, System.Action<string, string, Vector3, Vector3, bool, bool, Quaternion?> box)
        {
            Edges(r, y, h.Kind == "stairs" ? "stair_rail" : "rail", box, (p, n) => FloorAt(l, p + n * .15f, h.Id) && !RampAt(l, p - n * .1f, y));
        }
        // Along a walkway wherever the grating ends in the open: not at the next walkway, not at a wall.
        static void WalkwayRails(Layout l, Rect r, System.Action<string, string, Vector3, Vector3, bool, bool, Quaternion?> box)
        {
            float y = l.FloorY("C"); bool On(Vector3 p) { var v = new Vector2(p.x, p.z); foreach (var w in l.Walkways) if (w.Contains(v)) return true; return false; }
            Edges(r, y, "walk_rail", box, (p, n) => { if (On(p + n * .12f)) return false; for (float d = .05f; d < .4f; d += .1f) if (WallAt(l, p + n * d + Vector3.up)) return false; return true; }, -.04f);
        }
        /// <summary>Which way somebody on a ladder looks: he has to have floor before him when he steps off at the top, and a ladder likes a wall behind it.</summary>
        public static Vector3 LadderSide(Layout l, Vector3 foot, Vector3 top)
        {
            var best = Vector3.back; float score = -1; string storey = l.Rooms.TryGetValue(l.RoomAt(top + Vector3.up * .5f) ?? "", out var r) ? r.Storey : null;
            foreach (var d in new[] { Vector3.back, Vector3.forward, Vector3.left, Vector3.right })
            {
                float s = 0; var step = top + d * .75f; bool Floor(Vector3 p) { if (storey == null) return false; if (!l.OnWalkways(storey)) return FloorAt(l, p, storey); foreach (var w in l.Walkways) if (w.Contains(new Vector2(p.x, p.z))) return true; return false; }
                if (Floor(step) && Floor(top + d * .4f) && !WallAt(l, step + Vector3.up)) s += 2; if (Floor(top + d * 1.2f)) s += .5f; for (float t = .15f; t < .95f; t += .1f) if (WallAt(l, foot + d * t + Vector3.up * 1.2f)) { s += 1; break; } if (s > score) { score = s; best = d; }
            }
            return best;
        }
        /** a leaf up to this wide leaves less than a metre between the frames */ public const float Narrow = 1.15f;
        /// <summary>The same boxes for the walkable surface: beside a narrow door the frame stands back a little. Between its real frames the surface would come out in two pieces, and nobody who looks for a way would ever go through a toilet door.</summary>
        public static List<Solid> ForFeet(Layout l, List<Solid> all)
        {
            var list = new List<Solid>(all); foreach (var d in l.Doors.Values)
            {
                if (d.W > Narrow || d.W < .7f) continue; Vector3 along = d.AlongX ? Vector3.right : Vector3.forward, through = d.AlongX ? Vector3.forward : Vector3.right; float open = d.W / 2 + .04f;
                for (int i = 0; i < list.Count; i++)
                {
                    var s = list[i]; if (s.Walkable || s.Rot != Quaternion.identity) continue; var at = s.Center - d.Pos; float a = Vector3.Dot(at, along), half = Mathf.Abs(Vector3.Dot(s.Size, along)) / 2;
                    if (at.y + s.Size.y / 2 < .1f || at.y - s.Size.y / 2 > 1.8f || Mathf.Abs(Vector3.Dot(at, through)) - Mathf.Abs(Vector3.Dot(s.Size, through)) / 2 > .25f) continue; float low = a - half, high = a + half;
                    if (low >= open || high <= -open || low < 0 && high > 0) continue; if (low >= 0) low = open; else high = -open; if (high - low < .02f) { s.Size = Vector3.zero; list[i] = s; continue; }
                    s.Center += along * ((low + high) / 2 - a); s.Size += along * (high - low - 2 * half); list[i] = s;
                }
            }
            list.RemoveAll(s => s.Size == Vector3.zero); return list;
        }
        /// <summary>Where somebody has both feet on the floor who comes off a ladder there: the point itself, or the nearest one beside whatever is built over it (the little house over the hatch of the roof).</summary>
        public static Vector3 Clear(List<Solid> all, Vector3 p)
        {
            bool Free(Vector3 at)
            {
                bool floor = false; foreach (var b in all)
                {
                    var q = Quaternion.Inverse(b.Rot) * (at - b.Center); float x = Mathf.Abs(q.x) - b.Size.x / 2, z = Mathf.Abs(q.z) - b.Size.z / 2, top = b.Center.y + b.Size.y / 2, low = b.Center.y - b.Size.y / 2;
                    if (b.Walkable) { if (x < 0 && z < 0 && Mathf.Abs(top - at.y) < .1f) floor = true; } else if (x < .38f && z < .38f && low < at.y + 1.6f && top > at.y + .3f) return false;
                }
                return floor;
            }
            if (Free(p)) return p; for (float r = .5f; r < 2f; r += .25f) for (int i = 0; i < 8; i++) { var at = p + Quaternion.Euler(0, i * 45, 0) * Vector3.forward * r; if (Free(at)) return at; } return p;
        }
        static bool WallAt(Layout l, Vector3 p) { foreach (var b in l.Walls) if (Mathf.Abs(p.x - b.Center.x) <= b.Size.x / 2 && Mathf.Abs(p.z - b.Center.z) <= b.Size.z / 2 && Mathf.Abs(p.y - b.Center.y) <= b.Size.y / 2) return true; return false; }
        // Rail pieces along the four edges of a rectangle, wherever "need" (a point on the edge, the direction outwards) asks for one.
        static void Edges(Rect r, float y, string kind, System.Action<string, string, Vector3, Vector3, bool, bool, Quaternion?> box, System.Func<Vector3, Vector3, bool> need, float beyond = .04f)
        {
            void Edge(bool alongX, float at, float a, float b, float outward)
            {
                float start = a; const float step = .1f; bool on = false; var n = (alongX ? Vector3.forward : Vector3.right) * outward;
                for (float t = a; ; t += step)
                {
                    bool end = t >= b - 1e-3f, want = false; if (!end) { float m = t + step / 2; want = need(alongX ? new Vector3(m, y, at) : new Vector3(at, y, m), n); }
                    if (want && !on) { start = t; on = true; }
                    if (on && !want) { float len = Mathf.Min(t, b) - start; if (len > .25f) { float mid = start + len / 2; box(null, kind, alongX ? new Vector3(mid, y + RailHeight / 2, at + outward * beyond) : new Vector3(at + outward * beyond, y + RailHeight / 2, mid), alongX ? new Vector3(len, RailHeight, .06f) : new Vector3(.06f, RailHeight, len), false, false, null); } on = false; }
                    if (end) break;
                }
            }
            Edge(true, r.yMin, r.xMin, r.xMax, -1); Edge(true, r.yMax, r.xMin, r.xMax, 1); Edge(false, r.xMin, r.yMin, r.yMax, -1); Edge(false, r.xMax, r.yMin, r.yMax, 1);
        }
        static bool FloorAt(Layout l, Vector3 p, string storey) { bool room = false; var v = new Vector2(p.x, p.z); foreach (var r in l.Rooms.Values) if (r.Storey == storey && r.XZ.Contains(v)) room = true; if (!room) return false; foreach (var h in l.Holes) if (h.Id == storey && RectOf(h).Contains(v)) return false; return true; }
        // A ramp that reaches this level at this spot.
        /// <summary>A box of a room model that is one step of the stairs of the plan: short along the slope, and its top lies on it.</summary>
        public static bool IsStep(Layout l, Bounds b)
        {
            foreach (var r in l.Ramps.Values) { float along = r.AlongX ? b.center.x : b.center.z, across = r.AlongX ? b.center.z : b.center.x, a0 = r.AlongX ? r.XZ.xMin : r.XZ.yMin, a1 = r.AlongX ? r.XZ.xMax : r.XZ.yMax, c0 = r.AlongX ? r.XZ.yMin : r.XZ.xMin, c1 = r.AlongX ? r.XZ.yMax : r.XZ.xMax; if ((r.AlongX ? b.size.x : b.size.z) < .6f && along > a0 - .1f && along < a1 + .1f && across > c0 && across < c1 && Mathf.Abs(Mathf.Lerp(r.YMin, r.YMax, Mathf.InverseLerp(a0, a1, along)) - b.max.y) < .3f) return true; }
            return false;
        }
        static bool RampAt(Layout l, Vector3 p, float y) { foreach (var r in l.Ramps.Values) { if (!r.XZ.Contains(new Vector2(p.x, p.z))) continue; float k = r.AlongX ? Mathf.InverseLerp(r.XZ.xMin, r.XZ.xMax, p.x) : Mathf.InverseLerp(r.XZ.yMin, r.XZ.yMax, p.z); if (Mathf.Abs(Mathf.Lerp(r.YMin, r.YMax, k) - y) < .3f) return true; } return false; }
    }
}
