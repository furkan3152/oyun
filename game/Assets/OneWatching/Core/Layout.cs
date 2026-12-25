using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;
namespace OneWatching
{
    /// <summary>layout.json in Unity space (z flipped, yaw negated). The only place that converts.</summary>
    public class Layout
    {
        public class Room { public string Id, Storey, Style, Inside; public Rect XZ; public float Y, H; public Vector3 Center => new(XZ.center.x, Y, XZ.center.y); public Bounds Bounds => new(new Vector3(XZ.center.x, Y + H / 2, XZ.center.y), new Vector3(XZ.width, H, XZ.height)); }
        public class Box { public string Id, Kind; public Vector3 Center, Size; }
        public class DoorDef { public string Id, Kind; public Vector3 Pos; public bool AlongX; public float W, H; public bool Exterior, HasShutter, Hidden; }
        public class Anchor { public string Id, Room, Storey, Kind; public Vector3 Pos; public float Yaw; public Quaternion Rot => Quaternion.Euler(0, Yaw, 0); public Vector3 Forward => Rot * Vector3.forward; }
        public class Ramp { public string Id, Style; public Rect XZ; public bool AlongX; /** y at min and max of the slope axis in Unity space */ public float YMin, YMax; }
        public class PropDef { public string Id, Type; public Vector3 Pos, Size; public float Yaw; public bool Dynamic, Solid; public Dictionary<string, object> Extra; }

        public readonly Dictionary<string, Room> Rooms = new(); public readonly List<Box> Walls = new(), Glass = new(), Blocks = new(); public readonly Dictionary<string, DoorDef> Doors = new();
        public readonly Dictionary<string, Anchor> Anchors = new(), Hide = new(), Pose = new(); public readonly Dictionary<string, Ramp> Ramps = new(); public readonly List<Box> Holes = new(); public readonly List<Vector3> Columns = new(); public readonly List<PropDef> Props = new();
        public float WallThickness;

        public Anchor Get(string id) => Anchors.TryGetValue(id, out var a) || Hide.TryGetValue(id, out a) || Pose.TryGetValue(id, out a) ? a : throw new KeyNotFoundException($"layout anchor '{id}' does not exist (add it in tools/world/layout.py)");
        public bool Has(string id) => Anchors.ContainsKey(id) || Hide.ContainsKey(id) || Pose.ContainsKey(id);
        public string RoomAt(Vector3 p)
        {
            string best = null; float area = float.MaxValue;
            // above its ceiling a room only counts when nothing else is there: feet on the glass floor are not in the chapel
            foreach (var r in Rooms.Values) if (p.y > r.Y - 0.6f && p.y < r.Y + r.H + 0.2f && r.XZ.Contains(new Vector2(p.x, p.z)) && r.XZ.width * r.XZ.height + (p.y > r.Y + r.H ? 1e6f : 0f) < area) { best = r.Id; area = r.XZ.width * r.XZ.height + (p.y > r.Y + r.H ? 1e6f : 0f); }
            return best;
        }

        class J { public float wall_thickness; public Dictionary<string, JRoom> rooms; public List<JWall> walls; public Dictionary<string, JDoor> doors; public Dictionary<string, JWin> windows; public Dictionary<string, JBlock> blocks; public List<JHole> holes; public Dictionary<string, JRamp> ramps; public List<JCol> columns; public Dictionary<string, JAnchor> anchors, hide, pose; public List<JProp> props; }
        class JRoom { public string storey, style, inside; public float[] rect; public float y, h; } class JWall { public string axis; public float c, a, b, y0, y1; } class JDoor { public string axis, kind; public float[] pos; public float w, h; public bool exterior, shutter, hidden; }
        class JWin { public float[] rect; public float y0, y1; } class JBlock { public string style; public float[] rect; public float y, h; } class JHole { public string storey, kind; public float[] rect; } class JRamp { public string axis, style; public float[] rect; public float y0, y1; }
        class JCol { public float[] pos; } class JAnchor { public string storey, room, kind; public float[] pos; public float yaw; } class JProp { public string id, type; public float[] pos, size; public float yaw; public bool dynamic; public bool solid = true; public Dictionary<string, object> extra; }

        public static string DefaultPath => Path.Combine(Application.streamingAssetsPath, "layout.json");
        public static Layout Load(string path = null) => Parse(File.ReadAllText(path ?? DefaultPath));
        static Vector3 V(float[] p) => new(p[0], p[1], -p[2]);
        static Rect R(float[] r) => Rect.MinMaxRect(r[0], -r[3], r[2], -r[1]);
        public static Layout Parse(string json)
        {
            var j = JsonConvert.DeserializeObject<J>(json); var L = new Layout { WallThickness = j.wall_thickness }; float t = j.wall_thickness;
            foreach (var (id, r) in j.rooms) L.Rooms[id] = new Room { Id = id, Storey = r.storey, Style = r.style, Inside = r.inside, XZ = R(r.rect), Y = r.y, H = r.h };
            foreach (var w in j.walls) { float m = (w.a + w.b) / 2, len = w.b - w.a, y = (w.y0 + w.y1) / 2, h = w.y1 - w.y0; L.Walls.Add(w.axis == "x" ? new Box { Center = new(m, y, -w.c), Size = new(len + t, h, t) } : new Box { Center = new(w.c, y, -m), Size = new(t, h, len + t) }); }
            foreach (var (id, w) in j.windows) { var r = R(w.rect); L.Glass.Add(new Box { Id = id, Kind = "window", Center = new(r.center.x, (w.y0 + w.y1) / 2, r.center.y), Size = new(Mathf.Max(r.width, .04f), w.y1 - w.y0, Mathf.Max(r.height, .04f)) }); }
            foreach (var (id, b) in j.blocks) { var r = R(b.rect); L.Blocks.Add(new Box { Id = id, Kind = b.style, Center = new(r.center.x, b.y + b.h / 2, r.center.y), Size = new(r.width, b.h, r.height) }); }
            foreach (var h in j.holes) { var r = R(h.rect); L.Holes.Add(new Box { Id = h.storey, Kind = h.kind, Center = new(r.center.x, h.storey == "F" ? 5 : h.storey == "G" ? 0 : -5, r.center.y), Size = new(r.width, 0, r.height) }); }
            foreach (var (id, d) in j.doors) L.Doors[id] = new DoorDef { Id = id, Kind = d.kind, Pos = V(d.pos), AlongX = d.axis == "x", W = d.w, H = d.h, Exterior = d.exterior, HasShutter = d.shutter || d.kind == "shutter", Hidden = d.hidden };
            foreach (var (id, r) in j.ramps) L.Ramps[id] = new Ramp { Id = id, Style = r.style, XZ = R(r.rect), AlongX = r.axis == "x", YMin = r.axis == "x" ? r.y0 : r.y1, YMax = r.axis == "x" ? r.y1 : r.y0 };
            foreach (var c in j.columns) L.Columns.Add(V(c.pos));
            void A(Dictionary<string, JAnchor> s, Dictionary<string, Anchor> d) { foreach (var (id, a) in s) d[id] = new Anchor { Id = id, Room = a.room, Storey = a.storey, Kind = a.kind, Pos = V(a.pos), Yaw = -a.yaw }; }
            A(j.anchors, L.Anchors); A(j.hide, L.Hide); A(j.pose, L.Pose);
            foreach (var p in j.props) L.Props.Add(new PropDef { Id = p.id, Type = p.type, Pos = V(p.pos), Size = p.size == null ? Vector3.zero : new(p.size[0], p.size[1], p.size[2]), Yaw = -p.yaw, Dynamic = p.dynamic, Solid = p.solid, Extra = p.extra });
            return L;
        }
    }
}
