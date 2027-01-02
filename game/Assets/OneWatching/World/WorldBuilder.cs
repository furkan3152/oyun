using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;
namespace OneWatching.World
{
    /// <summary>Everything the service needs to know about the built mall.</summary>
    public sealed class MallScene
    {
        public Transform Root, Static, Moving; internal Merged Merged; public Layout Layout; public WorldManifest Manifest; internal MaterialBank Bank; public RoomPortals Rooms; public LightField Field; public List<Solid> Solids; internal MaterialBank.Zone[] Looks;
        /// <summary>Renderers by zone index, for culling: the rooms, then the bedroom set, then the street in front of the main doors.</summary>
        public List<Renderer>[] Renderers; public readonly Dictionary<string, WorldDoor> Doors = new(StringComparer.Ordinal); public readonly Dictionary<string, GameObject> Props = new(StringComparer.Ordinal); /** what kind of thing stands on such a place of the building: its other versions are looked up by it */ public readonly Dictionary<Transform, string> Kinds = new(); public readonly List<GlassPane> Panes = new(); public readonly Dictionary<string, ScreenSurface> Screens = new(StringComparer.Ordinal); public readonly List<string> Missing = new(); public GlassPane AtriumGlass; public BoxCollider AtriumCollider;
        /** degrees the importer turned every room model by */ public float Turn; public readonly List<LooseProp> Loose = new(); public RoomMask Seen = RoomMask.All, Awake = RoomMask.All; /** seen when any of these rooms is */ public readonly List<(Renderer r, RoomMask rooms)> Shared = new(); public RoomMask GlassRooms; /** ladders that nobody can climb: folded up, or a ride with the lift */ public readonly HashSet<string> Folded = new(StringComparer.Ordinal); /** signs of a shop: dark when the shop is */ public readonly List<Renderer> DaySigns = new(); public int BedZone => Rooms.Count; public int StreetZone => Rooms.Count + 1;
        public int Zone(Vector3 p) => p.x > 150 ? BedZone : Rooms.Index(Layout.RoomAt(p));
    }
    /// <summary>A pane that can be fogged and cracked.</summary>
    public sealed class GlassPane { public string Id; public Bounds Bounds; public Renderer Renderer; public Material Material; public float Breath, BreathTo, Smile, SmileTo; }

    /// <summary>layout.json + Art/Env + Art/Props = the mall. Works at load time in the player and from an Editor script for a preview; art that is missing is replaced by the bare building.</summary>
    public static class WorldBuilder
    {
        public static MallScene Build(Layout l, Transform parent)
        {
            var m = new MallScene { Layout = l, Manifest = new WorldManifest(), Rooms = new RoomPortals(l), Solids = Solids.Build(l) }; Read(m.Manifest); m.Bank = new MaterialBank(m.Manifest);
            m.Root = Node("Mall", parent); m.Static = Node("Building", m.Root); m.Moving = Node("Loose", m.Root); int n = m.Rooms.Count; m.Field = new LightField(n + 2); m.Renderers = new List<Renderer>[n + 2]; m.Looks = new MaterialBank.Zone[n + 2]; for (int i = 0; i <= n + 1; i++) m.Renderers[i] = new();
            for (int i = 0; i < n; i++) Fixtures(m, i); Colliders(m); float turn = m.Turn = Facing(m);
            for (int i = 0; i < n; i++) Zone(m, i, turn); Signs(m); Exterior(m, n + 1, turn); Glass(m); foreach (var d in l.Doors.Values) Door(m, d); foreach (var h in l.Hide.Values) if (h.Kind is "curtain" or "stall" or "locker" or "wardrobe" or "fridge") HideDoor(m, h);
            foreach (var p in l.Props) Prop(m, p); foreach (var p in m.Manifest.Props) Prop(m, p);
            if (m.Missing.Count > 0) Debug.LogWarning($"World: {m.Missing.Count} of {n} rooms have no model yet and use the bare building: {string.Join(", ", m.Missing)}"); return m;
        }
        static Transform Node(string name, Transform parent) { var g = new GameObject(name); g.transform.SetParent(parent, false); return g.transform; }
        static void Read(WorldManifest m)
        {
            void File(string id, Action<string> read) { var t = AssetCatalog.Get<TextAsset>(id); if (!t) return; try { read(t.text); } catch (Exception e) { Debug.LogWarning($"World: {id}.json could not be read: {e.Message}"); } }
            File("materials", m.ReadPropMaterials); File("catalog", m.ReadPropCatalog); File("manifest", m.ReadEnv);
        }
        /// <summary>Lamps of a room that the art does not describe, from the plan of the building. False when the plan has none either.</summary>
        static bool Planned(MallScene m, int i)
        {
            bool any = false; foreach (var d in m.Layout.Lights.Values) if (d.Baked && d.Room == m.Rooms[i].Id) foreach (var p in d.At) { bool main = d.Layer == LightLayer.Main; any |= main; m.Field.Add(new LightField.Fixture { Pos = p, Color = LightField.Kelvin(d.Kelvin), Intensity = main ? 1.25f : .45f, Range = 7.5f, Layer = d.Layer, Zone = i }); } return any;
        }
        static void Fixtures(MallScene m, int i)
        {
            var r = m.Rooms[i]; if (m.Manifest.Zones.TryGetValue(r.Id, out var z) && z.Fixtures.Count > 0) { foreach (var f in z.Fixtures) m.Field.Add(new LightField.Fixture { Pos = f.Pos, Color = f.Color, Intensity = f.Intensity, Range = f.Range, Layer = f.Layer, Zone = i }); }
            else if (!Planned(m, i) && !r.Outdoor && !m.Layout.OnWalkways(r.Storey)) m.Field.Grid(i, r.XZ, r.Y + r.H, c => m.Layout.RoomAt(new Vector3(c.x, r.Y + 1, c.y)) == r.Id && Solids.Ceiling(m.Layout, r).Exists(q => q.Contains(c)));
            // Exit signs are the last thing that stays on.
            var green = new Color(.13f, 1, .47f); if (z == null) foreach (var s in m.Layout.Signs) if (!s.Day && m.Layout.RoomAt(s.Pos) == r.Id) m.Field.Add(new LightField.Fixture { Pos = s.Pos, Color = green, Intensity = .16f, Range = 4, Layer = LightLayer.Emergency, Zone = i });
            if (m.Layout.Signs.Count == 0) foreach (var d in m.Layout.Doors.Values) if (d.Kind is "metal" or "exit" && !d.Hidden && z == null) { var n = d.AlongX ? Vector3.forward : Vector3.right; for (int k = -1; k <= 1; k += 2) { var p = d.Pos + n * (k * .35f) + Vector3.up * (d.H + .2f); if (m.Layout.RoomAt(d.Pos + n * (k * .5f) + Vector3.up) == r.Id) m.Field.Add(new LightField.Fixture { Pos = p, Color = green, Intensity = .16f, Range = 4, Layer = LightLayer.Emergency, Zone = i }); } }
            var look = new MaterialBank.Zone { Index = i, Rect = new Vector4(r.XZ.xMin, r.XZ.yMin, r.XZ.xMax, r.XZ.yMax), Decode = new Vector4(1, 1, 1, 0), PanelGrid = new Vector4(4, 4, .6f, .3f), PanelOrigin = new Vector4(r.XZ.xMin + 2, r.XZ.yMin + 2, r.Y + r.H, 1.3f) };
            if (m.Field.CountIn(i) > 0) { var f = m.Field.At(i, 0); look.PanelOrigin = new Vector4(f.Pos.x, f.Pos.z, r.Y + r.H, 1.1f); }
            string up = m.Layout.Above(r.Storey)?.Id; foreach (var h in m.Layout.Holes) if (h.Id == up && r.XZ.Overlaps(Solids.RectOf(h))) { var q = Solids.RectOf(h); look.Hole = new Vector4(q.xMin, q.yMin, q.xMax, q.yMax); }
            string main = z?.Main ?? r.Id + "_main", emer = z?.Emer ?? r.Id + "_emer"; look.Main = AssetCatalog.Get<Texture2D>(main); look.Emer = AssetCatalog.Get<Texture2D>(emer); if (z != null) look.Decode = new Vector4(z.MainScale, z.EmerScale, z.Exponent, z.Rgbm ? 1 : 0); m.Looks[i] = look;
        }
        static void Colliders(MallScene m)
        {
            var solid = Node("Collision", m.Static).gameObject; var sight = Node("Sight", m.Static).gameObject; solid.layer = Lay.World; sight.layer = Lay.Sight; GameObject Child(GameObject p, Quaternion q, Vector3 c) { var g = new GameObject("tilted") { layer = p.layer }; g.transform.SetParent(p.transform, false); g.transform.SetPositionAndRotation(c, q); return g; }
            foreach (var s in m.Solids)
            {
                bool tilted = s.Rot != Quaternion.identity; var a = (tilted ? Child(solid, s.Rot, s.Center) : solid).AddComponent<BoxCollider>(); a.size = s.Size; if (!tilted) a.center = s.Center; if (s.Kind == "glass_floor") m.AtriumCollider = a;
                if (s.Opaque) { var b = (tilted ? Child(sight, s.Rot, s.Center) : sight).AddComponent<BoxCollider>(); b.size = s.Size; if (!tilted) b.center = s.Center; }
            }
            // Furniture that is part of a room model. It stops feet; it hides you only when it is taller than a person.
            foreach (var (room, z) in m.Manifest.Zones) foreach (var (box, round) in z.Cols)
            {
                if (room == "bedroom") continue; // stands somewhere else, see BedroomSet
                if (m.Layout.Pillars.Exists(c => Mathf.Abs(c.Foot.x - box.center.x) < .3f && Mathf.Abs(c.Foot.z - box.center.z) < .3f && Mathf.Abs(c.Foot.y + c.H / 2 - box.center.y) < c.H / 2)) continue; var size = round ? new Vector3(box.size.x * .88f, box.size.y, box.size.z * .88f) : box.size; var a = solid.AddComponent<BoxCollider>(); a.center = box.center; a.size = size; /* a step stops nobody: the ramp under it is the way */ if (!Solids.IsStep(m.Layout, box)) m.Solids.Add(new Solid { Kind = "furniture", Center = box.center, Size = size, Rot = Quaternion.identity, Opaque = size.y > 1.7f });
                if (size.y > 1.7f) { var b = sight.AddComponent<BoxCollider>(); b.center = box.center; b.size = size; }
            }
        }
        static GameObject Model(string id) { if (id == null) return null; var g = AssetCatalog.Get<GameObject>(id); return g; }
        /// <summary>The same piece of a thing in another version of it. Null: that version does without it. A file with only one piece loses the name of its object to that of the file, so the name of the mesh decides.</summary>
        internal static Mesh Piece(string file, MeshFilter of)
        {
            var g = Model(file); if (!g || !of || !of.sharedMesh) return null; var all = g.GetComponentsInChildren<MeshFilter>(true); string name = of.sharedMesh.name; foreach (var f in all) if (f.sharedMesh && (f.sharedMesh.name == name || f.name == of.name)) return f.sharedMesh;
            return all.Length == 1 && of.transform.parent && of.transform.parent.GetComponentsInChildren<MeshFilter>(true).Length == 1 ? all[0].sharedMesh : null;
        }
        /// <summary>The model of a prop in the version this machine draws.</summary>
        static GameObject Thing(MallScene m, string type) { string file = m.Manifest.Light.Beside(type, Tiers.Now); return file == type ? Model(type) : Model(file) ?? Model(type); }
        /// <summary>The model of a room. Rooms have names of their own in the catalog: there is a room "generator" and a thing "generator".</summary>
        internal static GameObject RoomModel(MallScene m, string room) { string id = ModelId(m, room); return (Tiers.Now.Tier == Tier.PhoneLow && m.Manifest.Zones.TryGetValue(room, out var z) && z.Low != null ? Model(AssetCatalog.RoomPrefix + z.Low) : null) ?? Model(AssetCatalog.RoomPrefix + id) ?? Model(id); }
        static string ModelId(MallScene m, string room) => m.Manifest.Zones.TryGetValue(room, out var z) && z.Mesh != null ? z.Mesh : room;
        /// <summary>Room models are in world position. If an importer turned them round, all of them are turned the same way: find out from the rooms that are off centre.</summary>
        static float Facing(MallScene m)
        {
            float same = 0, turned = 0; int n = 0;
            for (int i = 0; i < m.Rooms.Count; i++)
            {
                var g = RoomModel(m, m.Rooms[i].Id); if (!g) continue; bool any = false; var b = default(Bounds); foreach (var f in g.GetComponentsInChildren<MeshFilter>(true)) { if (!f.sharedMesh) continue; var mb = f.sharedMesh.bounds; for (int k = 0; k < 8; k++) { var p = f.transform.TransformPoint(mb.center + Vector3.Scale(mb.extents, new Vector3((k & 1) * 2 - 1, (k >> 1 & 1) * 2 - 1, (k >> 2 & 1) * 2 - 1))); if (!any) { b = new Bounds(p, Vector3.zero); any = true; } else b.Encapsulate(p); } }
                if (!any) continue; var c = m.Rooms[i].Bounds.center; same += new Vector2(b.center.x - c.x, b.center.z - c.z).magnitude; turned += new Vector2(-b.center.x - c.x, -b.center.z - c.z).magnitude; n++;
            }
            if (n == 0 || same <= turned + .5f * n) { if (n > 0 && same / n > 4) Debug.LogWarning($"World: room models are {same / n:F1} m away from their rooms on average. Check the axis settings of the exporter."); return 0; } Debug.LogWarning("World: room models face the wrong way (180 degrees); turned at load."); return 180;
        }
        static void Zone(MallScene m, int i, float turn)
        {
            var r = m.Rooms[i]; var prefab = RoomModel(m, r.Id); GameObject g;
            if (prefab)
            {
                g = Object.Instantiate(prefab, m.Static); g.name = r.Id; if (turn != 0) g.transform.rotation = Quaternion.Euler(0, turn, 0) * g.transform.rotation; foreach (var c in g.GetComponentsInChildren<Collider>(true)) Object.Destroy(c); m.Bank.Dress(g, i, m.Looks[i], true); foreach (var t in g.GetComponentsInChildren<Transform>(true)) { t.gameObject.layer = Lay.World; }
            }
            else { m.Missing.Add(r.Id); g = Shell.Room(m.Layout, r, m.Field, i).Build(r.Id, m.Static, n => m.Bank.Get(n, m.Looks[i], false)); if (g) MaterialBank.SetZone(g.GetComponent<Renderer>(), i); }
            if (!g) return; foreach (var q in g.GetComponentsInChildren<Renderer>(true)) { q.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off; q.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off; q.motionVectorGenerationMode = MotionVectorGenerationMode.Camera; m.Renderers[i].Add(q); }
        }
        // Signs hang from the ceiling everywhere; the ones over a door are part of a room model.
        static void Signs(MallScene m)
        {
            var bs = new Dictionary<int, Shell.Builder>(); foreach (var s in m.Layout.Signs)
            {
                int zone = m.Rooms.Index(m.Layout.RoomAt(s.Pos)); if (zone < 0 || s.Kind != "hanging" && !m.Missing.Contains(m.Rooms[zone].Id)) continue; if (!s.Day) { if (!bs.TryGetValue(zone, out var b)) bs[zone] = b = new Shell.Builder(); Shell.Sign(b, s); continue; }
                var one = new Shell.Builder(); Shell.Sign(one, s); var g = one.Build(s.Id, m.Static, m.Bank.Shared, false); Add(m, g, zone); m.DaySigns.Add(g.GetComponent<Renderer>());
            }
            foreach (var (zone, b) in bs) Add(m, b.Build("signs", m.Static, n => m.Bank.Get(n, m.Looks[zone], false), false), zone);
        }
        // The street behind the main doors is only ever seen from the entrance.
        static void Exterior(MallScene m, int zone, float turn)
        {
            var prefab = RoomModel(m, "exterior"); m.Manifest.Zones.TryGetValue("exterior", out var z); var look = new MaterialBank.Zone { Index = zone, Decode = z == null ? new Vector4(1, 1, 1, 0) : new Vector4(z.MainScale, z.EmerScale, z.Exponent, z.Rgbm ? 1 : 0), Main = AssetCatalog.Get<Texture2D>(z?.Main ?? "exterior_main"), Emer = AssetCatalog.Get<Texture2D>(z?.Emer ?? "exterior_emer"), Rect = new Vector4(-40, -60, 40, -24), PanelGrid = new Vector4(4, 4, 0, 0) }; m.Looks[zone] = look; if (!prefab) return;
            var g = Object.Instantiate(prefab, m.Static); g.name = "exterior"; if (turn != 0) g.transform.rotation = Quaternion.Euler(0, turn, 0) * g.transform.rotation; m.Bank.Dress(g, zone, look, true); foreach (var r in g.GetComponentsInChildren<Renderer>(true)) { r.gameObject.layer = Lay.World; r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off; r.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off; m.Renderers[zone].Add(r); }
        }
        /// <summary>The look of a prop without collision or name, for things that a system moves itself.</summary>
        internal static GameObject Figure(MallScene m, string type, Vector3 pos, float yaw)
        {
            var prefab = Thing(m, type); GameObject g; if (prefab) { g = Object.Instantiate(prefab, m.Moving); foreach (var c in g.GetComponentsInChildren<Collider>(true)) Kill(c); }
            else { Sh.Once($"no model for '{type}'; a cardboard box stands in"); var size = SizeOf(m, type); if (size == Vector3.zero) size = Vector3.one * .2f; var b = new Shell.Builder(); b.Box("mat_cardboard", Vector3.up * size.y / 2, size); g = b.Build(type, m.Moving, m.Bank.Shared); }
            g.name = type; g.transform.SetPositionAndRotation(pos, Quaternion.Euler(0, yaw, 0)); int zone = m.Zone(pos + Vector3.up * .2f); m.Bank.Dress(g, zone, default, false); foreach (var t in g.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = Lay.Prop; g.AddComponent<LooseProp>().Init(m, zone); return g;
        }
        /// <summary>Size of a kind of thing; zero when nobody knows it.</summary>
        internal static Vector3 SizeOf(MallScene m, string type) => m.Manifest.PropSizes.TryGetValue(type, out var s) ? s : m.Layout.PropTypes.TryGetValue(type, out var t) ? t.Size : Vector3.zero;
        internal static Mesh PaneMesh(Vector3 size) { var b = new Shell.Builder(); b.Box("x", Vector3.zero, size); var g = b.Build("pane", null, _ => null); var mesh = g.GetComponent<MeshFilter>().sharedMesh; Kill(g); return mesh; }
        static void Kill(Object o) { if (Application.isPlaying) Object.Destroy(o); else Object.DestroyImmediate(o); }
        static void Glass(MallScene m)
        {
            var root = Node("Glass", m.Static);
            GlassPane Pane(string id, Vector3 c, Vector3 size, float dirt, int zone, int other, Color tint)
            {
                var g = new GameObject(id) { layer = Lay.World }; g.transform.SetParent(root, false); g.transform.position = c; g.AddComponent<MeshFilter>().sharedMesh = PaneMesh(size); var r = g.AddComponent<MeshRenderer>(); var mat = m.Bank.Glass(id, tint, dirt, zone); mat.SetFloat(Sh.Cull, 2); /* a box: only the side he looks at, or everything on it lies there twice */ r.sharedMaterial = mat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
                if (zone >= 0) m.Renderers[zone].Add(r); else if (other >= 0) m.Renderers[other].Add(r); var p = new GlassPane { Id = id, Bounds = new Bounds(c, size), Renderer = r, Material = mat }; m.Panes.Add(p); return p;
            }
            foreach (var w in m.Layout.Glass) { bool x = w.Size.x > w.Size.z; var n = x ? Vector3.forward : Vector3.right; int a = m.Zone(w.Center + n * .5f), b = m.Zone(w.Center - n * .5f); int pub = a >= 0 && m.Rooms[a].Style == "concourse" ? a : b >= 0 ? b : a; Pane(w.Id, w.Center, x ? new Vector3(w.Size.x, w.Size.y, .02f) : new Vector3(.02f, w.Size.y, w.Size.z), .35f, pub, a, new Color(.74f, .88f, .85f, .035f)); }
            foreach (var s in m.Solids) if (s.Kind == "glass_floor") { m.AtriumGlass = Pane("glass_floor", s.Center + Vector3.up * .01f, new Vector3(s.Size.x, .06f, s.Size.z), .8f, -1, -1, new Color(.66f, .84f, .82f, .12f)); int up = m.Zone(s.Center + Vector3.up * .5f), down = m.Zone(s.Center + Vector3.down * 1.2f); m.GlassRooms = RoomMask.Bit(up) | RoomMask.Bit(down); }
            foreach (var s in m.Solids) if (s.Kind == "skylight") { int zone = m.Zone(s.Center + Vector3.up * .5f); if (zone >= 0 && !(m.Manifest.Zones.TryGetValue(m.Rooms[zone].Id, out var sz) && sz.Sky.Count > 0)) Pane("skylight", s.Center, new Vector3(s.Size.x, .04f, s.Size.z), .6f, zone, zone, new Color(.7f, .84f, .9f, .1f)); }
            var bs = new Dictionary<int, Shell.Builder>(); Shell.Builder B(int zone) { if (!bs.TryGetValue(zone, out var b)) bs[zone] = b = new Shell.Builder(); return b; } void Two(int zone, Vector3 a, Vector3 b, Vector3 c, Vector3 d) => B(zone).Quad("glass", a, b, c, d);
            foreach (var (id, z) in m.Manifest.Zones)
            {
                int zone = m.Rooms.Index(id); if (zone < 0) continue; foreach (var q in z.Rails) Two(zone, q[0], q[1], q[2], q[3]); foreach (var q in z.Sky) Two(zone, q[0], q[1], q[2], q[3]);
                foreach (var (p, at) in z.Sides) for (int k = 0, n = p.Length; k + 1 < n / 2; k++) { Vector3 V(int q) => new(p[q].x, p[q].y, at); Two(zone, V(k), V(k + 1), V(n - 2 - k), V(n - 1 - k)); } // a band: the first half runs along the top, the rest back along the bottom
            }
            foreach (var s in m.Solids)
            {
                if (s.Kind == "walk_rail") { int at = m.Zone(s.Center); if (at >= 0) { var w = new Shell.Builder(); Pipes(w, s); Add(m, w.Build("rail", root, n => m.Bank.Get(n, m.Looks[at], false)), at); } continue; }
                if (s.Kind is not ("rail" or "stair_rail" or "escalator_side")) continue; int zone = m.Zone(s.Center + Vector3.up * .3f); if (zone < 0) zone = m.Zone(s.Center + Vector3.down); if (zone < 0) continue; if (m.Manifest.Zones.TryGetValue(m.Rooms[zone].Id, out var mz) && (mz.Rails.Count > 0 && s.Kind == "rail" || mz.Sides.Count > 0 && s.Kind == "escalator_side") || RoomModel(m, m.Rooms[zone].Id) && s.Kind == "stair_rail") continue;
                var b = new Shell.Builder(); if (s.Kind != "stair_rail") b.Box("glass", s.Center, new Vector3(Mathf.Max(.015f, s.Size.x - .02f), s.Size.y - .04f, s.Size.z > .1f ? s.Size.z - .02f : .015f), s.Rot); b.Box("mat_brass", s.Center + s.Rot * Vector3.up * (s.Size.y / 2), new Vector3(s.Size.x, .05f, s.Size.z), s.Rot); if (s.Kind == "stair_rail") { bool x = s.Size.x > s.Size.z; float len = x ? s.Size.x : s.Size.z; for (float t = -len / 2 + .1f; t < len / 2; t += .14f) b.Box("mat_brass", s.Center + s.Rot * (x ? new Vector3(t, 0, 0) : new Vector3(0, 0, t)), new Vector3(.02f, s.Size.y, .02f)); }
                Add(m, b.Build("rail", root, n => n == "glass" ? RailGlass(m, zone) : m.Bank.Get(n, m.Looks[zone], false)), zone);
            }
            foreach (var (zone, b) in bs) Add(m, b.Build("panes", root, _ => RailGlass(m, zone), false), zone);
        }
        // Two pipes and a post every metre and a half.
        static void Pipes(Shell.Builder b, Solid s) { bool x = s.Size.x > s.Size.z; float len = x ? s.Size.x : s.Size.z, h = s.Size.y; Vector3 along = x ? Vector3.right : Vector3.forward; foreach (float y in new[] { h / 2, 0f }) b.Box("mat_steel", s.Center + Vector3.up * y, along * len + (Vector3.one - along) * .04f); int n = Mathf.Max(1, Mathf.CeilToInt(len / 1.5f)); for (int i = 0; i <= n; i++) b.Box("mat_steel", s.Center + along * ((len - .04f) * ((float)i / n - .5f)), new Vector3(.04f, h, .04f)); }
        static readonly Dictionary<int, Material> rail = new(); [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() => rail.Clear();
        static Material RailGlass(MallScene m, int zone) => rail.TryGetValue(zone, out var x) && x ? x : rail[zone] = m.Bank.Glass("rail_glass", new Color(.70f, .88f, .84f, .08f), .25f, zone);
        internal static void Add(MallScene m, GameObject g, int zone) { if (!g || zone < 0) return; foreach (var r in g.GetComponentsInChildren<Renderer>(true)) { MaterialBank.SetZone(r, zone); m.Renderers[zone].Add(r); } }

        // ------------------------------------------------------------------ doors
        static void Door(MallScene m, Layout.DoorDef d)
        {
            var kind = d.Kind switch { "glass" => DoorKind.Glass, "wood" => DoorKind.Wood, "metal" => DoorKind.Metal, "shutter" => DoorKind.Shutter, "exit" => DoorKind.Exit, "lift" => DoorKind.Lift, "vent" => DoorKind.Vent, "curtain" => DoorKind.Curtain, _ => DoorKind.Open }; if (kind == DoorKind.Open && d.Hidden) { Blocked(m, d); return; }
            var door = Make(m, d.Id, kind, d.Pos, d.AlongX, d.W, d.H); if (d.HasShutter && kind != DoorKind.Shutter) { var n = d.AlongX ? Vector3.forward : Vector3.right; bool inside = m.Layout.RoomAt(d.Pos + n * .6f + Vector3.up) != null; door.Front = Make(m, d.Id + "_shutter", DoorKind.Shutter, d.Pos + n * (inside ? .2f : -.2f), d.AlongX, d.W, d.H); }
        }
        static WorldDoor Make(MallScene m, string id, DoorKind kind, Vector3 pos, bool alongX, float w, float h)
        {
            var g = new GameObject(id); g.transform.SetParent(m.Moving, false); g.transform.SetPositionAndRotation(pos, Quaternion.Euler(0, alongX ? 0 : 90, 0)); var door = g.AddComponent<WorldDoor>(); var n = g.transform.forward; int a = m.Rooms.Index(m.Layout.RoomAt(pos + n * .6f + Vector3.up)), b = m.Rooms.Index(m.Layout.RoomAt(pos - n * .6f + Vector3.up)); door.Init(m, id, kind, w, h, a, b); m.Doors[id] = door; return door;
        }
        // A doorway that is walled up with rubble until the story opens it: a door that nobody can use.
        static void Blocked(MallScene m, Layout.DoorDef d) { var w = Make(m, d.Id, DoorKind.Vent, d.Pos, d.AlongX, d.W, d.H); w.MakeRubble(); }
        static void HideDoor(MallScene m, Layout.Anchor h)
        {
            // Hide spots get a leaf only in front of the person: curtains and cabinet doors that can be drawn and peeked through.
            var kind = h.Kind == "curtain" ? DoorKind.Curtain : h.Kind == "stall" ? DoorKind.Wood : DoorKind.Metal; float w = h.Kind == "curtain" ? 1.2f : .72f, height = h.Kind == "curtain" ? 2.15f : 1.95f; var head = h.Pos + Vector3.up * 1.7f; var open = h.Forward; float ahead = ScreenKit.Wall(m, head, open); if (ahead < 1.6f && ScreenKit.Wall(m, head, -open) > ahead) open = -open; /* he looks at the wall, the leaf is behind him */ var p = h.Pos + open * .5f; bool x = Mathf.Abs(h.Forward.z) > .5f; var door = Make(m, h.Id, kind, p, x, w, height); door.MakeHide(h.Kind);
        }

        // ------------------------------------------------------------------ props
        public static GameObject Prop(MallScene m, Layout.PropDef p, bool spawned = false)
        {
            string type = p.Type ?? p.Id; var prefab = Thing(m, type); GameObject g; var size = SizeOf(m, type); if (p.Size.sqrMagnitude > .0001f) size = p.Size; if (size.sqrMagnitude < 1e-4f) size = Vector3.one * .4f;
            if (prefab) { g = Object.Instantiate(prefab, m.Moving); foreach (var c in g.GetComponentsInChildren<Collider>(true)) Kill(c); }
            else { Sh.Once($"no model for prop '{type}'; a cardboard box stands in"); var b = new Shell.Builder(); b.Box("mat_cardboard", Vector3.up * size.y / 2, size); g = b.Build(type, m.Moving, m.Bank.Shared); }
            var holder = new GameObject(p.Id ?? type); holder.transform.SetParent(p.Dynamic || spawned || HideThings.Moves(type) ? m.Moving : m.Static, false); g.transform.SetParent(holder.transform, false); holder.transform.SetPositionAndRotation(p.Pos, Quaternion.Euler(0, p.Yaw, 0)); int zone = m.Zone(p.Pos + Vector3.up * .2f); m.Bank.Dress(g, zone, default, false);
            int layer = p.Dynamic ? Lay.Prop : Lay.World; foreach (var t in holder.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = layer;
            if (p.Solid || p.Dynamic)
            {
                var boxes = m.Manifest.Boxes(p, size); foreach (var b in boxes) { var c = holder.AddComponent<BoxCollider>(); c.center = b.center; c.size = b.size; if (!p.Dynamic && !spawned) m.Solids.Add(new Solid { Id = p.Id, Kind = "furniture", Center = holder.transform.TransformPoint(b.center), Size = b.size, Rot = holder.transform.rotation, Opaque = false }); }
                // One can stand in it: it hides from the sides that are there.
                if (p.Parts != null && !p.Dynamic) foreach (var b in p.Parts) { if (b.max.y < 1.2f) continue; var s = new GameObject("sight") { layer = Lay.Sight }; s.transform.SetParent(holder.transform, false); var c = s.AddComponent<BoxCollider>(); c.center = b.center; c.size = b.size; }
                else if (!p.Dynamic && size.x > .5f)
                {
                    // As high as the body that was measured, not as high as the sign on two posts above it: over a counter one looks, and reaches.
                    float high = 0; foreach (var b in boxes) high = Mathf.Max(high, b.max.y); if (high > 1.68f) { var s = new GameObject("sight") { layer = Lay.Sight }; s.transform.SetParent(holder.transform, false); var c = s.AddComponent<BoxCollider>(); c.center = Vector3.up * high / 2; c.size = new Vector3(size.x, high, size.z); }
                }
            }
            if (p.Dynamic) { var body = holder.AddComponent<Rigidbody>(); body.mass = Mathf.Clamp(size.x * size.y * size.z * 120, .2f, 40); body.isKinematic = true; body.interpolation = RigidbodyInterpolation.Interpolate; holder.AddComponent<LooseProp>().Init(m, zone); }
            else if (spawned) holder.AddComponent<LooseProp>().Init(m, zone); // may be carried off
            else if (zone >= 0) foreach (var r in holder.GetComponentsInChildren<Renderer>(true)) m.Renderers[zone].Add(r);
            if (zone >= 0 || spawned) foreach (var t in g.GetComponentsInChildren<Transform>(true))
            {
                if (t.name == "mirror" && !p.Dynamic && !spawned && zone >= 0 && t.TryGetComponent<MeshRenderer>(out var glass)) { m.Screens[holder.name] = new ScreenSurface(holder.name, "mirrors", glass, zone, ScreenKind.Mirror, true) { Glass = glass.bounds.center, Normal = holder.transform.forward }; continue; }
                int cut = t.name.StartsWith("emi_screen_", StringComparison.OrdinalIgnoreCase) ? 11 : t.name.StartsWith("screen_", StringComparison.OrdinalIgnoreCase) ? 7 : 0; if (cut == 0 || !t.TryGetComponent<MeshRenderer>(out var sr)) continue; string n = t.name.Substring(cut), sid = type == "tv_wall" ? "tv_" + n : type == "monitors" ? "monitor_" + n : n == "1" ? holder.name : holder.name + "_" + n;
                if (!m.Screens.ContainsKey(sid)) m.Screens[sid] = new ScreenSurface(sid, type is "tv_wall" or "monitors" ? type : holder.name, sr, zone, type is "crt_tv" or "atm" or "tv_wall" or "monitors" or "control_desk" or "av_cart" or "tv_camera_1996" or "dance_machine" || type.StartsWith("arcade_", StringComparison.Ordinal) ? ScreenKind.Crt : ScreenKind.Lcd, true);
            }
            if (prefab && holder.transform.parent == m.Static) m.Kinds[holder.transform] = type; if (p.Id != null) m.Props[p.Id] = holder; return holder;
        }
    }
    /// <summary>A prop that can move: takes the light of the room it is in, hides with it.</summary>
    public sealed class LooseProp : MonoBehaviour
    {
        MallScene mall; Renderer[] rs; int zone; Vector3 last, homePos; Quaternion homeRot; Transform homeParent; bool hidden, asleep; public int Zone => zone;
        internal void Init(MallScene m, int z) { mall = m; zone = z; rs = GetComponentsInChildren<Renderer>(true); last = homePos = transform.position; homeRot = transform.rotation; homeParent = transform.parent; m.Loose.Add(this); if (z >= 0) Sleep(!m.Awake.Has(z)); Show(); }
        void OnDestroy() => mall?.Loose.Remove(this);
        /// <summary>Back to where the day began.</summary>
        internal void Home() { transform.SetParent(homeParent, true); transform.SetPositionAndRotation(homePos, homeRot); if (TryGetComponent<Rigidbody>(out var b)) { if (!b.isKinematic) { b.linearVelocity = Vector3.zero; b.angularVelocity = Vector3.zero; } b.isKinematic = true; } }
        /// <summary>In a room far away it is not even offered to the camera.</summary>
        internal void Sleep(bool on) { if (on == asleep) return; asleep = on; foreach (var r in rs) if (r) r.enabled = !on; }
        internal void Show() { bool hide = zone >= 0 && !mall.Seen.Has(zone); if (hide == hidden) return; hidden = hide; foreach (var r in rs) if (r) r.forceRenderingOff = hide; }
        /// <summary>Called a few times a second by the world, not by the engine: there are far more loose things than ever move.</summary>
        internal void Look() { if ((transform.position - last).sqrMagnitude < .04f) return; last = transform.position; int z = mall.Zone(last + Vector3.up * .2f); if (z < 0 || z == zone) return; zone = z; foreach (var r in rs) if (r) MaterialBank.SetZone(r, z); Sleep(!mall.Awake.Has(z)); Show(); }
    }
}
