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
        public class Room { public string Id, Storey, Style, Inside, Name, Circuit; public int District; public bool Outdoor; public Rect XZ; public float Y, H; public Vector3 Center => new(XZ.center.x, Y, XZ.center.y); public Bounds Bounds => new(new Vector3(XZ.center.x, Y + H / 2, XZ.center.y), new Vector3(XZ.width, H, XZ.height)); }
        public class Box { public string Id, Kind; public Vector3 Center, Size; }
        public class Column { public Vector3 Foot; public float Radius, H; }
        public class DoorDef { public string Id, Kind; public Vector3 Pos; public bool AlongX; public float W, H; public bool Exterior, HasShutter, Hidden, SiteDoor, Closer, ChainHoist; public string Storey, Sign, Secret; /** null: the night leaves it as the day does */ public NightDoor Night; }
        /// <summary>How the night finds a door. Gap in metres: 0 shut, 1.1 crouch under. Until: the beat (short id) that opens it, or null.</summary>
        public class NightDoor { public float Gap; public string Why, Until; }
        public class Anchor { public string Id, Room, Storey, Kind; public Vector3 Pos; public float Yaw; /** hiding: what he remembers ("rack","box","deaf"...), height of the eyes above the floor (0 = by kind), a place that lasts */ public string Family; public float Eye; public bool Good; /** a counter or pillar to crouch behind: no prompt, no hold */ public bool Cover; public int Wave = 1; public Quaternion Rot => Quaternion.Euler(0, Yaw, 0); public Vector3 Forward => Rot * Vector3.forward; }
        public class Ramp { public string Id, Style; public Rect XZ; public bool AlongX; /** y at min and max of the slope axis in Unity space */ public float YMin, YMax; }
        public class PropDef { public string Id, Type; public Vector3 Pos, Size; public float Yaw; public bool Dynamic, Solid; /** solid pieces of a thing one can get into, in its own space as in the catalogue of the props (front is +z); null: one box */ public List<Bounds> Parts; public Dictionary<string, object> Extra; }

        // ---- the larger mall. Everything below is empty when the file does not have it.
        public class StoreyDef { public string Id; public float Y, H; }
        public class Step { /** short id ("c2.22"), or a range ("c1.03-06") */ public string Id, Title, Storey, Room, Clock; public Vector3? Pos; public float Minute, Minutes; public int Tension; public string[] Hide, Items, Closed, /** grilles a hand above the floor: he can lift them */ Lowered, Folded, Opens, Hunt; public List<Stop> Route = new(); public List<Vector3> Chase = new(); }
        public class Stop { public string At, Room, What; public Vector3 Pos; public float Seconds; }
        /// <summary>A lamp that lights for somebody. kind: "button","timer","motion". At is empty for sensors: they see their whole room, or one bay group of it.</summary>
        public class SwitchDef { public string Id, Kind, Room; public float Seconds; public bool PerBayGroup; public List<Anchor> At = new(); }
        /// <summary>Where a thing hangs, lies or stands when nobody has it. Beat: when it is first needed.</summary>
        public class ItemDef { public string Id, Type, Storey, Beat, Where; public Vector3 Pos; }
        public class CameraDef { public string Id, Storey, Room, Console, State; public Vector3 Pos, Look; }
        public class Link { public string Id, Kind, From; public Vector3 A, B; public float Seconds; public string[] Doors; }
        public class LiftStop { public string Label, Storey; public string[] Doors; } public class LiftDef { public string Id; public Rect Shaft; public List<LiftStop> Stops = new(); }
        /// <summary>A part of a room with a floor of its own (the twenty rooms of the furniture shop).</summary>
        public class Area { public string Id, Room, Name, Floor; public Rect XZ; }
        public class CircuitDef { public string Id, FedBy, Back; }
        /// <summary>The lamps of a room on one layer. Baked ones are part of the lightmap of the room; the others are single lamps that somebody switches.</summary>
        public class LightDef { public string Id, Room, Area, Circuit, Fitting, SwitchedBy; public LightLayer Layer; public bool Baked = true; public float Kelvin; public List<Vector3> At = new(); }
        /// <summary>A green sign. It faces along its yaw; Arrow is what the reader sees ("ahead","left","right"). Day: it belongs to a shop and goes dark with it, all others run on their own battery.</summary>
        public class SignDef { public string Id, Kind, Arrow, Door; public Vector3 Pos; public float Yaw; public bool Day; }
        /// <summary>Size of a kind of prop, for things without a model.</summary>
        /// <summary>One of the eight deaths: the rooms and beats it belongs to, and the anchor it is played at (null: on the spot). Anywhere: in its beats it is always this one, whatever the room.</summary>
        public class DeathDef { public string Id, Name, At; public string[] Rooms, Beats; public bool Anywhere; }
        public readonly List<DeathDef> Deaths = new(); /** short ids of the beats in which nobody can kill him */ public readonly HashSet<string> NoKill = new();
        public class PropType { public Vector3 Size; public bool Wall, Solid; }
        public class SpeakerDef { public string Id, Room; public Vector3 Pos; }
        /// <summary>A front one only looks at: hoarding, papered glass, a steel sheet over an old exit. It faces along its yaw.</summary>
        public class FrontDef { public string Id, Room, Look; public Vector3 Pos; public float Yaw, W, H; public bool Sealed; }

        public readonly Dictionary<string, LightDef> Lights = new(); public readonly List<SignDef> Signs = new(); public readonly Dictionary<string, PropType> PropTypes = new(); public readonly List<SpeakerDef> Speakers = new(); public readonly Dictionary<string, FrontDef> Fronts = new();
        public int Version = 1; public readonly Dictionary<string, StoreyDef> Storeys = new(); public readonly List<Step> Steps = new(); public readonly Dictionary<string, SwitchDef> Switches = new(); public readonly Dictionary<string, ItemDef> Items = new(); /** optional: which place of the furniture shop is the twin of a kind of hiding place (HideTwins) */ public readonly Dictionary<string, string> Twins = new(); public readonly Dictionary<string, CameraDef> Cameras = new();
        public readonly List<Link> Links = new(); public readonly Dictionary<string, LiftDef> Lifts = new(); /** ladder id -> starts folded */ public readonly Dictionary<string, bool> Ladders = new(); public readonly Dictionary<string, Area> Areas = new(); public readonly Dictionary<string, CircuitDef> Circuits = new();
        /** the only floor there is on storey C */ public readonly List<Rect> Walkways = new(); public readonly Dictionary<string, Anchor> Camps = new(); public readonly List<(string a, string b)> Open = new(); readonly Dictionary<string, string> alias = new(); readonly Dictionary<string, string[]> groups = new();
        /// <summary>Anchors that are cover. They are in Anchors as well.</summary>
        public readonly Dictionary<string, Anchor> Cover = new();

        /// <summary>The present name of a room or door that was renamed.</summary>
        public string Real(string id) => id != null && alias.TryGetValue(id, out var r) ? r : id;
        /// <summary>The rooms a name stands for: a group, or the room itself.</summary>
        public IReadOnlyList<string> Group(string id) => id != null && groups.TryGetValue(id, out var g) ? g : new[] { Real(id) };
        public float FloorY(string storey) => storey != null && Storeys.TryGetValue(storey, out var s) ? s.Y : 0f;
        /// <summary>The next storey up, or null under the sky.</summary>
        public StoreyDef Above(string storey) { float y = FloorY(storey); StoreyDef best = null; foreach (var s in Storeys.Values) if (s.Y > y + .1f && (best == null || s.Y < best.Y)) best = s; return best; }
        public StoreyDef Below(string storey) { float y = FloorY(storey); StoreyDef best = null; foreach (var s in Storeys.Values) if (s.Y < y - .1f && (best == null || s.Y > best.Y)) best = s; return best; }
        public float StoreyH(string storey) => storey != null && Storeys.TryGetValue(storey, out var s) ? s.H : 4.4f;
        /// <summary>Above the ceilings: the only floor is the grating of the walkways.</summary>
        public bool OnWalkways(string storey) => storey == "C" && Walkways.Count > 0;
        public Area AreaAt(Vector3 p) { string r = null; foreach (var a in Areas.Values) if (a.XZ.Contains(new Vector2(p.x, p.z)) && a.Room == (r ??= RoomAt(p) ?? "")) return a; return null; }

        public readonly Dictionary<string, Room> Rooms = new(); public readonly List<Box> Walls = new(), Glass = new(), Blocks = new(); public readonly Dictionary<string, DoorDef> Doors = new();
        public readonly Dictionary<string, Anchor> Anchors = new(), Hide = new(), Pose = new(); public readonly Dictionary<string, Ramp> Ramps = new(); public readonly List<Box> Holes = new(); public readonly List<Vector3> Columns = new(); public readonly List<Column> Pillars = new(); public readonly List<PropDef> Props = new();
        public float WallThickness;

        public Anchor Get(string id) => Anchors.TryGetValue(id, out var a) || Hide.TryGetValue(id, out a) || Pose.TryGetValue(id, out a) ? a : throw new KeyNotFoundException($"layout anchor '{id}' does not exist (add it in tools/world/layout.py)");
        public bool TryGet(string id, out Anchor a) { if (id != null && Has(id)) { a = Get(id); return true; } a = null; return false; }
        public bool Has(string id) => Anchors.ContainsKey(id) || Hide.ContainsKey(id) || Pose.ContainsKey(id);
        public string RoomAt(Vector3 p)
        {
            string best = null; float area = float.MaxValue;
            // above its ceiling a room only counts when nothing else is there: feet on the glass floor are not in the chapel
            foreach (var r in Rooms.Values) if (p.y > r.Y - 0.6f && p.y < r.Y + r.H + 0.2f && r.XZ.Contains(new Vector2(p.x, p.z)) && r.XZ.width * r.XZ.height + (p.y > r.Y + r.H ? 1e6f : 0f) < area) { best = r.Id; area = r.XZ.width * r.XZ.height + (p.y > r.Y + r.H ? 1e6f : 0f); }
            if (best == null) foreach (var c in cabins) if (p.y > c.y - .6f && p.y < c.y + 2.7f && c.at.Contains(new Vector2(p.x, p.z))) return c.lobby;
            return best;
        }
        /** cabins of a lift that no room of their storey reaches into: they belong to the lobby before their first door */ readonly List<(Rect at, float y, string lobby)> cabins = new();
        void Cabins() { foreach (var d in Lifts.Values) foreach (var s in d.Stops) { if (s.Doors == null || s.Doors.Length == 0 || !Doors.TryGetValue(s.Doors[0], out var door)) continue; var c = d.Shaft.center; if (RoomAt(new Vector3(c.x, door.Pos.y + 1f, c.y)) != null) continue; var n = door.AlongX ? Vector3.forward : Vector3.right; if (Vector3.Dot(n, door.Pos - new Vector3(c.x, door.Pos.y, c.y)) < 0f) n = -n; if (RoomAt(door.Pos + n * .6f + Vector3.up) is { } lobby) cabins.Add((d.Shaft, door.Pos.y, lobby)); } }

        class J { public float wall_thickness; public Dictionary<string, JRoom> rooms; public List<JWall> walls; public Dictionary<string, JDoor> doors; public Dictionary<string, JWin> windows; public Dictionary<string, JBlock> blocks; public List<JHole> holes; public Dictionary<string, JRamp> ramps; public List<JCol> columns; public Dictionary<string, JAnchor> anchors, hide, pose; public List<JProp> props;
            public int version = 1; public Dictionary<string, JStorey> storeys; public List<JStep> steps; public List<JSwitch> switches; public Dictionary<string, JItem> items; public Dictionary<string, JCam> cameras; public Dictionary<string, JLink> links; public Dictionary<string, JLift> lifts; public Dictionary<string, JLadder> ladders; public Dictionary<string, JArea> areas; public Dictionary<string, JCircuit> circuits; public List<JRect> walkways; public Dictionary<string, JCamp> camps; public Dictionary<string, JDeath> deaths; public string[] no_kill; public Dictionary<string, string> twins; public List<string[]> open; public Dictionary<string, string> alias; public Dictionary<string, string[]> groups; public Dictionary<string, JLight> lights; public Dictionary<string, JType> new_types; public List<JSpeaker> speakers; public Dictionary<string, JFront> fronts, sealed_exits; public JSafety safety; }
        class JLight { public string room, area, circuit, layer, fitting, switched_by; public bool baked = true; public float? kelvin; public List<float[]> fittings; } class JType { public float[] size; public bool wall, solid; } class JSpeaker { public string id, room; public float[] pos; } class JFront { public string room, look; public float[] pos; public float yaw, w, h; } class JSafety { public List<JSign> exit_signs; } class JSign { public string id, kind, arrow, door; public float[] pos; public float yaw; public bool day; }
        class JDeath { public string name, at; public string[] rooms, beats; public bool anywhere; }
        class JStorey { public float y, h; } class JAt { public string storey, room, at, what; public float[] pos; public float yaw, seconds; } class JStep { public string id, title, storey, room, clock; public float[] pos; public float minute, minutes; public int tension; public string[] hide, items, closed, lowered, folded, opens, hunt; public List<JAt> route; public List<Newtonsoft.Json.Linq.JToken> chase; }
        class JSwitch { public string id, kind, room, per; public float seconds; public List<JAt> at; } class JItem { public string type, storey, beat, where; public float[] pos; } class JCam { public string storey, room, console, state; public float[] pos, look; } class JLink { public string kind, from; public JAt a, b; public float seconds; public string[] doors; }
        class JStop { public string label, storey; public string[] doors; } class JLift { public float[] shaft; public List<JStop> stops; } class JLadder { public bool folded; } class JArea { public string room, name, floor; public float[] rect; } class JCircuit { public string fed_by, back; } class JRect { public float[] rect; } class JCamp { public string storey, anchor; public float[] pos; } class JNight { public float gap; public string why, until; }
        class JRoom { public string storey, style, inside, name, circuit; public int? district; public bool outdoor; public float[] rect; public float y, h; } class JWall { public string axis, what; public float c, a, b, y0, y1; public float? t; } class JDoor { public string axis, kind; public float[] pos; public float w, h; public bool exterior, shutter, hidden, site_door, closer, chain_hoist; public string storey, sign, secret; public JNight night; }
        class JWin { public float[] rect; public float y0, y1; } class JBlock { public string style; public float[] rect; public float y, h; } class JHole { public string storey, kind; public float[] rect; } class JRamp { public string axis, style; public float[] rect; public float y0, y1; }
        class JCol { public string storey; public float[] pos; public float r = .45f; } class JAnchor { public string storey, room, kind, family, quality; public float[] pos; public float yaw, eye; public bool cover; public int wave = 1; } class JProp { public string id, type; public float[] pos, size; public float yaw; public bool dynamic; public bool solid = true; public List<float[]> parts; public Dictionary<string, object> extra; }

        public static string DefaultPath => Path.Combine(Application.streamingAssetsPath, "layout.json");
        public static Layout Load(string path = null) => Parse(path != null ? File.ReadAllText(path) : Shipped.Text("layout.json") ?? throw new FileNotFoundException("layout.json"));
        static Vector3 V(float[] p) => new(p[0], p[1], -p[2]);
        static Rect R(float[] r) => Rect.MinMaxRect(r[0], -r[3], r[2], -r[1]);
        public static Layout Parse(string json)
        {
            var j = JsonConvert.DeserializeObject<J>(json); var L = new Layout { WallThickness = j.wall_thickness }; float t = j.wall_thickness;
            L.Version = j.version; foreach (var (id, s) in j.storeys ?? new() { ["B"] = new() { y = -5, h = 4.2f }, ["G"] = new() { y = 0, h = 4.4f }, ["F"] = new() { y = 5, h = 4.4f } }) L.Storeys[id] = new StoreyDef { Id = id, Y = s.y, H = s.h };
            foreach (var (id, r) in j.rooms) L.Rooms[id] = new Room { Id = id, Storey = r.storey, Style = r.style, Inside = r.inside, XZ = R(r.rect), Y = r.y, H = r.h, Name = r.name, Circuit = r.circuit, District = r.district ?? 0, Outdoor = r.outdoor };
            foreach (var w in j.walls) { float m = (w.a + w.b) / 2, thick = w.t ?? t, len = w.b - w.a + thick, y = (w.y0 + w.y1) / 2, h = w.y1 - w.y0; L.Walls.Add(w.axis == "x" ? new Box { Kind = w.what, Center = new(m, y, -w.c), Size = new(len, h, thick) } : new Box { Kind = w.what, Center = new(w.c, y, -m), Size = new(thick, h, len) }); }
            foreach (var (id, w) in j.windows) { var r = R(w.rect); L.Glass.Add(new Box { Id = id, Kind = "window", Center = new(r.center.x, (w.y0 + w.y1) / 2, r.center.y), Size = new(Mathf.Max(r.width, .04f), w.y1 - w.y0, Mathf.Max(r.height, .04f)) }); }
            foreach (var (id, b) in j.blocks) { var r = R(b.rect); L.Blocks.Add(new Box { Id = id, Kind = b.style, Center = new(r.center.x, b.y + b.h / 2, r.center.y), Size = new(r.width, b.h, r.height) }); }
            foreach (var h in j.holes) { var r = R(h.rect); L.Holes.Add(new Box { Id = h.storey, Kind = h.kind, Center = new(r.center.x, L.FloorY(h.storey), r.center.y), Size = new(r.width, 0, r.height) }); }
            foreach (var (id, d) in j.doors) L.Doors[id] = new DoorDef { Id = id, Kind = d.kind, Pos = V(d.pos), AlongX = d.axis == "x", W = d.w, H = d.h, Exterior = d.exterior, HasShutter = d.shutter || d.kind == "shutter", Hidden = d.hidden, Storey = d.storey, SiteDoor = d.site_door, Closer = d.closer, ChainHoist = d.chain_hoist, Sign = d.sign, Secret = d.secret, Night = d.night == null ? null : new NightDoor { Gap = d.night.gap, Why = d.night.why, Until = d.night.until } };
            foreach (var (id, r) in j.ramps) L.Ramps[id] = new Ramp { Id = id, Style = r.style, XZ = R(r.rect), AlongX = r.axis == "x", YMin = r.axis == "x" ? r.y0 : r.y1, YMax = r.axis == "x" ? r.y1 : r.y0 };
            foreach (var c in j.columns) { L.Columns.Add(V(c.pos)); L.Pillars.Add(new Column { Foot = V(c.pos), Radius = c.r, H = L.StoreyH(c.storey) }); }
            void A(Dictionary<string, JAnchor> s, Dictionary<string, Anchor> d) { foreach (var (id, a) in s) d[id] = new Anchor { Id = id, Room = a.room, Storey = a.storey, Kind = a.kind, Pos = V(a.pos), Yaw = -a.yaw, Family = a.cover ? "cover" : a.kind == null ? null : a.family ?? HideKinds.Family(a.kind), Eye = a.eye, Good = a.quality == null || a.quality == "good", Cover = a.cover, Wave = a.wave }; }
            A(j.anchors, L.Anchors); A(j.hide, L.Hide); A(j.pose, L.Pose);
            foreach (var p in j.props) L.Props.Add(new PropDef { Id = p.id, Type = p.type, Pos = V(p.pos), Size = p.size == null ? Vector3.zero : new(p.size[0], p.size[1], p.size[2]), Yaw = -p.yaw, Dynamic = p.dynamic, Solid = p.solid, Parts = p.parts?.ConvertAll(b => new Bounds(new Vector3(b[0], b[1], b[2]), new Vector3(b[3], b[4], b[5]))), Extra = p.extra });
            foreach (var (id, a) in L.Anchors) if (a.Cover) L.Cover[id] = a;
            string[] S(string[] x) => x ?? Array.Empty<string>();
            foreach (var (id, l) in j.links ?? new()) L.Links.Add(new Link { Id = id, Kind = l.kind, From = l.from, A = V(l.a.pos), B = V(l.b.pos), Seconds = l.seconds, Doors = S(l.doors) });
            foreach (var s in j.steps ?? new())
            {
                var d = new Step { Id = s.id, Title = s.title, Storey = s.storey, Room = s.room, Clock = s.clock, Pos = s.pos == null ? null : V(s.pos), Minute = s.minute, Minutes = s.minutes, Tension = s.tension, Hide = S(s.hide), Items = S(s.items), Closed = S(s.closed), Lowered = S(s.lowered), Folded = S(s.folded), Opens = S(s.opens), Hunt = S(s.hunt) };
                foreach (var a in s.route ?? new()) d.Route.Add(new Stop { At = a.at, Room = a.room, What = a.what, Pos = V(a.pos), Seconds = a.seconds }); 
                // a way of a chase names the stairs it takes: both ends, the nearer one first
                foreach (var a in s.chase ?? new()) if (a.Type != Newtonsoft.Json.Linq.JTokenType.String) d.Chase.Add(V(a["pos"].ToObject<float[]>())); else if (L.Links.Find(x => x.Id == (string)a) is { } k) { bool up = d.Chase.Count == 0 || (d.Chase[^1] - k.A).sqrMagnitude <= (d.Chase[^1] - k.B).sqrMagnitude; d.Chase.Add(up ? k.A : k.B); d.Chase.Add(up ? k.B : k.A); } else throw new KeyNotFoundException($"layout step {s.id}: link '{a}' does not exist");
                L.Steps.Add(d);
            }
            foreach (var s in j.switches ?? new()) { var d = new SwitchDef { Id = s.id, Kind = s.kind, Room = s.room, Seconds = s.seconds, PerBayGroup = s.per != null }; foreach (var a in s.at ?? new()) d.At.Add(new Anchor { Id = s.id + "_" + d.At.Count, Room = s.room, Storey = a.storey, Kind = s.kind, Pos = V(a.pos), Yaw = -a.yaw }); L.Switches[s.id] = d; }
            foreach (var (id, i) in j.items ?? new()) L.Items[id] = new ItemDef { Id = id, Type = i.type, Storey = i.storey, Beat = i.beat, Where = i.where, Pos = V(i.pos) };
            foreach (var (id, c) in j.cameras ?? new()) L.Cameras[id] = new CameraDef { Id = id, Storey = c.storey, Room = c.room, Console = c.console, State = c.state, Pos = V(c.pos), Look = V(c.look) };
            foreach (var (id, l) in j.lifts ?? new()) { var d = new LiftDef { Id = id, Shaft = R(l.shaft) }; foreach (var s in l.stops) d.Stops.Add(new LiftStop { Label = s.label, Storey = s.storey, Doors = S(s.doors) }); L.Lifts[id] = d; } L.Cabins();
            foreach (var (id, l) in j.ladders ?? new()) L.Ladders[id] = l.folded; foreach (var (id, a) in j.areas ?? new()) L.Areas[id] = new Area { Id = id, Room = a.room, Name = a.name, Floor = a.floor, XZ = R(a.rect) };
            foreach (var (id, c) in j.circuits ?? new()) L.Circuits[id] = new CircuitDef { Id = id, FedBy = c.fed_by, Back = c.back }; foreach (var w in j.walkways ?? new()) L.Walkways.Add(R(w.rect)); foreach (var o in j.open ?? new()) L.Open.Add((o[0], o[1]));
            foreach (var (id, a) in j.alias ?? new()) L.alias[id] = a; foreach (var (kind, id) in j.twins ?? new()) L.Twins[kind] = id; foreach (var (id, g) in j.groups ?? new()) L.groups[id] = g;
            foreach (var (id, i) in j.lights ?? new()) { var d = new LightDef { Id = id, Room = i.room, Area = i.area, Circuit = i.circuit, Fitting = i.fitting, SwitchedBy = i.switched_by, Layer = i.layer == "emer" ? LightLayer.Emergency : LightLayer.Main, Baked = i.baked, Kelvin = i.kelvin ?? 4000 }; foreach (var p in i.fittings ?? new()) { var q = V(p); if (L.Rooms.TryGetValue(i.room ?? "", out var r)) { q.x = Mathf.Clamp(q.x, r.XZ.xMin + .2f, r.XZ.xMax - .2f); q.z = Mathf.Clamp(q.z, r.XZ.yMin + .2f, r.XZ.yMax - .2f); } d.At.Add(q); } L.Lights[id] = d; } // a lamp hangs in its room, not in the wall
            foreach (var s in j.safety?.exit_signs ?? new()) L.Signs.Add(new SignDef { Id = s.id, Kind = s.kind, Arrow = s.arrow, Door = s.door, Pos = V(s.pos), Yaw = -s.yaw, Day = s.day }); foreach (var (id, p) in j.new_types ?? new()) L.PropTypes[id] = new PropType { Size = new(p.size[0], p.size[1], p.size[2]), Wall = p.wall, Solid = p.solid };
            foreach (var (id, d) in j.deaths ?? new()) L.Deaths.Add(new DeathDef { Id = id, Name = d.name, At = d.at, Rooms = S(d.rooms), Beats = S(d.beats), Anywhere = d.anywhere }); foreach (var b in j.no_kill ?? Array.Empty<string>()) L.NoKill.Add(b);
            foreach (var s in j.speakers ?? new()) L.Speakers.Add(new SpeakerDef { Id = s.id, Room = s.room, Pos = V(s.pos) });
            foreach (var (from, closed) in new[] { (j.fronts, false), (j.sealed_exits, true) }) foreach (var (id, f) in from ?? new()) L.Fronts[id] = new FrontDef { Id = id, Room = f.room, Look = f.look, Pos = V(f.pos), Yaw = -f.yaw, W = f.w, H = f.h, Sealed = closed };
            foreach (var (id, c) in j.camps ?? new()) L.Camps[id] = L.TryGet(c.anchor, out var at) ? at : new Anchor { Id = c.anchor, Storey = c.storey, Pos = V(c.pos), Room = L.RoomAt(V(c.pos)) };
            Alcoves(L); foreach (var h in L.Hide.Values) if (h.Family == "booth" && Walled(L, h, 1f) && !Walled(L, h, -1f)) h.Yaw = Mathf.DeltaAngle(0f, h.Yaw + 180f);
            return L;
        }
        /// <summary>In a booth he sits with his face to the way in. The plan has the photo booth the other way round: there one looks into the camera.</summary>
        static bool Walled(Layout l, Anchor a, float side) { for (float d = .3f; d < 1.3f; d += .1f) { var p = a.Pos + Vector3.up + a.Forward * (side * d); foreach (var set in new[] { l.Blocks, l.Walls }) foreach (var b in set) if (Mathf.Abs(p.x - b.Center.x) < b.Size.x / 2 && Mathf.Abs(p.y - b.Center.y) < b.Size.y / 2 && Mathf.Abs(p.z - b.Center.z) < b.Size.z / 2) return true; } return false; }
        /// <summary>The furniture a place is in, under or behind: every solid thing whose ground it lies on, half a foot more or less. Hands reach through it, and so does a look out of it.</summary>
        public HashSet<string> FurnitureAt(Vector3 at)
        {
            var s = new HashSet<string>(StringComparer.Ordinal); foreach (var p in Props) { if (!p.Solid || p.Id == null || Mathf.Abs(p.Pos.y - at.y) > 1f) continue; Vector3 d = at - p.Pos; if (d.x * d.x + d.z * d.z > 9f) continue; d = Quaternion.Euler(0f, -p.Yaw, 0f) * d; if (Mathf.Abs(d.x) < p.Size.x / 2 + .15f && Mathf.Abs(d.z) < p.Size.z / 2 + .15f) s.Add(p.Id); } return s;
        }
        /// <summary>The one thing somebody at this hiding place is in, under or, if it is a paper backdrop, behind: of those whose floor he stands on, the nearest. Null in a corner, behind a wall, in a thing that is built into the room.</summary>
        public PropDef InsideOf(Anchor a) => InsideOf(a.Pos) ?? (InsideOf(a.Pos + a.Forward * .8f) is { Type: "photo_backdrop" } p ? p : null);
        PropDef InsideOf(Vector3 at)
        {
            PropDef best = null; float near = 1e9f; foreach (var p in Props) { if (!p.Solid || p.Id == null || Mathf.Abs(p.Pos.y - at.y) > 1f) continue; Vector3 d = at - p.Pos; float q = d.x * d.x + d.z * d.z; if (q > 9f || q >= near) continue; d = Quaternion.Euler(0f, -p.Yaw, 0f) * d; if (Mathf.Abs(d.x) < p.Size.x / 2 + .15f && Mathf.Abs(d.z) < p.Size.z / 2 + .15f) { near = q; best = p; } } return best;
        }
        /// <summary>A thing that stands inside a block (the photo booth in the west kiosk) has an alcove there: the block is cut around it, open to the side it is flush with. Otherwise nobody could get at it, and nothing could look in.</summary>
        static void Alcoves(Layout l)
        {
            const float play = .03f, head = .11f; for (int i = l.Blocks.Count - 1; i >= 0; i--)
            {
                var b = l.Blocks[i]; if (b.Kind == "lift") continue; float y0 = b.Center.y - b.Size.y / 2, y1 = y0 + b.Size.y; var all = Rect.MinMaxRect(b.Center.x - b.Size.x / 2, b.Center.z - b.Size.z / 2, b.Center.x + b.Size.x / 2, b.Center.z + b.Size.z / 2);
                foreach (var p in l.Props)
                {
                    if (p.Size.x <= 0f || p.Size.y < 1.5f || p.Pos.y < y0 - .1f || p.Pos.y > y0 + .3f || !all.Contains(new Vector2(p.Pos.x, p.Pos.z))) continue; bool turned = Mathf.Abs(Mathf.Sin(p.Yaw * Mathf.Deg2Rad)) > .7f; float hx = (turned ? p.Size.z : p.Size.x) / 2 + play, hz = (turned ? p.Size.x : p.Size.z) / 2 + play;
                    var f = Rect.MinMaxRect(p.Pos.x - hx, p.Pos.z - hz, p.Pos.x + hx, p.Pos.z + hz); float top = Mathf.Min(y1, y0 + p.Size.y + head); const float near = .12f;
                    if (all.xMax - f.xMax < near) f.xMax = all.xMax; if (f.xMin - all.xMin < near) f.xMin = all.xMin; if (all.yMax - f.yMax < near) f.yMax = all.yMax; if (f.yMin - all.yMin < near) f.yMin = all.yMin;
                    void Part(float xa, float za, float xb, float zb, float from, float to) { if (xb - xa > .01f && zb - za > .01f && to - from > .01f) l.Blocks.Add(new Box { Id = b.Id, Kind = b.Kind, Center = new((xa + xb) / 2, (from + to) / 2, (za + zb) / 2), Size = new(xb - xa, to - from, zb - za) }); }
                    l.Blocks.RemoveAt(i); Part(all.xMin, all.yMin, f.xMin, all.yMax, y0, top); Part(f.xMax, all.yMin, all.xMax, all.yMax, y0, top); Part(f.xMin, all.yMin, f.xMax, f.yMin, y0, top); Part(f.xMin, f.yMax, f.xMax, all.yMax, y0, top); Part(all.xMin, all.yMin, all.xMax, all.yMax, top, y1); break;
                }
            }
        }
    }
}
