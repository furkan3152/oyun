using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.World
{
    /// <summary>One box of the building: collision, line of sight and navigation are all made from this list, so they always agree with layout.json.</summary>
    public struct Solid { public string Id, Kind; public Vector3 Center, Size; public Quaternion Rot; /** blocks sight */ public bool Opaque; public bool Walkable; }
    public static class Solids
    {
        public const float Slab = .3f, RailHeight = 1.08f;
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
        public static float FloorY(string storey) => storey == "F" ? 5 : storey == "B" ? -5 : 0;
        /// <summary>Floor of a room without the holes in it and without the rooms that stand inside it.</summary>
        public static List<Rect> Floor(Layout l, Layout.Room r) { var list = new List<Rect> { r.XZ }; foreach (var h in l.Holes) if (h.Id == r.Storey) Subtract(list, RectOf(h)); foreach (var o in l.Rooms.Values) if (o.Inside == r.Id) Subtract(list, o.XZ); return list; }
        /// <summary>Ceiling of a room: open where the storey above has a hole.</summary>
        public static List<Rect> Ceiling(Layout l, Layout.Room r) { var list = new List<Rect> { r.XZ }; string up = r.Storey == "B" ? "G" : r.Storey == "G" ? "F" : null; foreach (var h in l.Holes) if (h.Id == up) Subtract(list, RectOf(h)); foreach (var o in l.Rooms.Values) if (o.Inside == r.Id) Subtract(list, o.XZ); return list; }

        public static List<Solid> Build(Layout l)
        {
            var s = new List<Solid>(); void Box(string id, string kind, Vector3 c, Vector3 size, bool opaque = true, bool walk = false, Quaternion? rot = null) => s.Add(new Solid { Id = id, Kind = kind, Center = c, Size = size, Rot = rot ?? Quaternion.identity, Opaque = opaque, Walkable = walk });
            foreach (var w in l.Walls) Box(null, "wall", w.Center, w.Size); foreach (var g in l.Glass) Box(g.Id, "glass", g.Center, new Vector3(Mathf.Max(g.Size.x, .06f), g.Size.y, Mathf.Max(g.Size.z, .06f)), false);
            foreach (var b in l.Blocks) if (b.Kind != "lift") Box(b.Id, "block", b.Center, b.Size); else LiftShaft(l, b, Box);
            foreach (var c in l.Columns) Box(null, "column", c + Vector3.up * 2.2f, new Vector3(.8f, 4.4f, .8f));
            foreach (var r in l.Rooms.Values) foreach (var f in Floor(l, r)) Box(r.Id, "floor", new Vector3(f.center.x, r.Y - Slab / 2, f.center.y), new Vector3(f.width, Slab, f.height), true, true);
            foreach (var r in l.Rooms.Values) if (r.Storey == "F") foreach (var f in Ceiling(l, r)) Box(r.Id, "roof", new Vector3(f.center.x, r.Y + r.H + .1f, f.center.y), new Vector3(f.width, .2f, f.height));
            foreach (var h in l.Holes)
            {
                float y = FloorY(h.Id); var hr = RectOf(h);
                if (h.Kind == "glass_floor") Box("glass_floor", "glass_floor", new Vector3(hr.center.x, y - .05f, hr.center.y), new Vector3(hr.width, .1f, hr.height), false, true); else Rails(l, h, hr, y, Box);
            }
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
        // The cabin is a real space behind its door: three walls, floor and ceiling belong to the storey.
        static void LiftShaft(Layout l, Layout.Box b, System.Action<string, string, Vector3, Vector3, bool, bool, Quaternion?> box)
        {
            const float t = .15f; Layout.DoorDef door = null; float best = 9; foreach (var d in l.Doors.Values) if (d.Kind == "lift") { float m = Mathf.Abs(d.Pos.y - (b.Center.y - b.Size.y / 2)) * 10 + new Vector2(d.Pos.x - b.Center.x, d.Pos.z - b.Center.z).magnitude; if (m < best) { best = m; door = d; } }
            var c = b.Center; var s = b.Size; if (door == null) { box(b.Id, "block", c, s, true, false, null); return; }
            bool west = door.Pos.x < c.x; float back = west ? c.x + s.x / 2 - t / 2 : c.x - s.x / 2 + t / 2, front = west ? c.x - s.x / 2 + t / 2 : c.x + s.x / 2 - t / 2, side = (s.z - door.W) / 2;
            box(b.Id, "lift", new Vector3(back, c.y, c.z), new Vector3(t, s.y, s.z), true, false, null);
            for (int k = -1; k <= 1; k += 2) { box(b.Id, "lift", new Vector3(c.x, c.y, c.z + k * (s.z - t) / 2), new Vector3(s.x, s.y, t), true, false, null); if (side > .01f) box(b.Id, "lift", new Vector3(front, c.y, c.z + k * (door.W + side) / 2), new Vector3(t, s.y, side), true, false, null); }
            float over = s.y - door.H; if (over > .01f) box(b.Id, "lift", new Vector3(front, c.y + s.y / 2 - over / 2, c.z), new Vector3(t, over, door.W), true, false, null);
        }
        // Rails along the edges of a hole where there is floor beyond it, open where a ramp arrives.
        static void Rails(Layout l, Layout.Box h, Rect r, float y, System.Action<string, string, Vector3, Vector3, bool, bool, Quaternion?> box)
        {
            string kind = h.Kind == "stairs" ? "stair_rail" : "rail";
            void Edge(bool alongX, float at, float a, float b, float outward)
            {
                float start = a; const float step = .1f; bool on = false;
                for (float t = a; ; t += step)
                {
                    bool end = t >= b - 1e-3f, need = false;
                    if (!end) { float m = t + step / 2; var p = alongX ? new Vector3(m, y, at + outward * .15f) : new Vector3(at + outward * .15f, y, m); need = FloorAt(l, p, h.Id) && !RampAt(l, alongX ? new Vector3(m, y, at - outward * .1f) : new Vector3(at - outward * .1f, y, m), y); }
                    if (need && !on) { start = t; on = true; }
                    if (on && !need) { float len = Mathf.Min(t, b) - start; if (len > .25f) { float mid = start + len / 2; box(null, kind, alongX ? new Vector3(mid, y + RailHeight / 2, at + outward * .04f) : new Vector3(at + outward * .04f, y + RailHeight / 2, mid), alongX ? new Vector3(len, RailHeight, .06f) : new Vector3(.06f, RailHeight, len), false, false, null); } on = false; }
                    if (end) break;
                }
            }
            Edge(true, r.yMin, r.xMin, r.xMax, -1); Edge(true, r.yMax, r.xMin, r.xMax, 1); Edge(false, r.xMin, r.yMin, r.yMax, -1); Edge(false, r.xMax, r.yMin, r.yMax, 1);
        }
        static bool FloorAt(Layout l, Vector3 p, string storey) { bool room = false; var v = new Vector2(p.x, p.z); foreach (var r in l.Rooms.Values) if (r.Storey == storey && r.XZ.Contains(v)) room = true; if (!room) return false; foreach (var h in l.Holes) if (h.Id == storey && RectOf(h).Contains(v)) return false; return true; }
        // A ramp that reaches this level at this spot.
        static bool RampAt(Layout l, Vector3 p, float y) { foreach (var r in l.Ramps.Values) { if (!r.XZ.Contains(new Vector2(p.x, p.z))) continue; float k = r.AlongX ? Mathf.InverseLerp(r.XZ.xMin, r.XZ.xMax, p.x) : Mathf.InverseLerp(r.XZ.yMin, r.XZ.yMax, p.z); if (Mathf.Abs(Mathf.Lerp(r.YMin, r.YMax, k) - y) < .3f) return true; } return false; }
    }
}
