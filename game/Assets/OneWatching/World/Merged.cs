using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;
namespace OneWatching.World
{
    /// <summary>What never moves is drawn together: per room, material and part of the room there is one mesh, and for the lamps a second one of everything that throws a shadow, whatever it is made of.
    /// The things themselves stay where they are, only not drawn. As soon as anybody moves, hides or paints one of them it leaves the mesh and is drawn by itself again, in the same frame.</summary>
    sealed partial class Merged : IDisposable
    {
        /** edge of the parts a large room is cut into, for the picture and for the shadows; tools/dev/sight.py cuts the same way */ const float Cell = 9, ShadowCellFull = 3.5f, ShadowCellLean = 5; static float ShadowCell => Tiers.Now.Lean ? ShadowCellLean : ShadowCellFull; /** larger meshes are drawn alone: a copy of each would cost more memory than its draws cost time. Room models are always cut */ const int MostVertices = 30000; /** a part of a room with fewer triangles of one material than this goes with the three parts beside it: every mesh is a draw, but what is joined over a whole hall is always in the picture and always near */ const int BlockFull = 400, BlockLean = 500; /** and if these four have fewer than this, with the rest of the room */ const int FewFull = 200, FewLean = 300;
        /** a shadow mesh has fewer triangles: what is closer together than this (in metres) becomes one point */ const float ShadowStep = .03f; /** the same on phones, whose shadow map has a quarter of the points; there what is smaller than the second number in every direction throws none */ const float LeanShadowStep = .1f, LeanShadowDrop = .5f; /** of the step for what has a face; of that nothing larger than the step is left out */ const float FaceShadow = .4f;
        /** The lighter lists of triangles a mesh of the picture has besides the full one, over the same points: how far a corner may move, and what is left out. Each is taken from the distance at which LightModels would take a far version that lies as far off */ static readonly float[] LevelSteps = { .025f, .05f, .1f, .2f, .4f }, LevelDrops = { .05f, .2f, .35f, .6f, 1f }; /** the same on computers, where nothing may be seen of it on 1080 lines */ static readonly float[] LevelStepsFull = { .01f, .02f, .04f }, LevelDropsFull = { .015f, .03f, .06f }; /** of a step: a wire that is thinner is left out of the picture, it would be less than a point wide */ const float Thin = .2f; /** of these steps for what has a face, and nothing larger is left out of it */ const float FaceStep = .25f; /** and of these steps for what glows: a letter keeps its shape, a bulb stays, however far away */ const float GlowStep = .1f; /** of a step: so far may the surface move on phones, and so large may a triangle be that takes a point from another piece of the pictures */ const float Move = .5f, Patch = 4; static float[] Steps => Tiers.Now.Lean ? LevelSteps : LevelStepsFull; static float[] Drops => Tiers.Now.Lean ? LevelDrops : LevelDropsFull;
        /// <summary>Layers of the shadow meshes: from FirstSlot one for every lamp that knows which rooms it reaches, and bit 7 for all other lights. Bit 0 belongs to everything that is not merged. A light with a shadow has to ask for both, or the building throws none in its light.</summary>
        public const int Slots = 6, FirstSlot = 8; /** the torch in his hand, on phones */ public const int HandSlot = 6; public const uint Everything = 1u | 1u << 7; public static uint Slot(int i) => 1u | 1u << (FirstSlot + i);

        // A point of a mesh: its place in steps of a quarter of a millimetre (half a millimetre when the mesh is longer than 16 metres), everything else as short as nobody sees. The steps are the same everywhere, so meshes that touch stay closed.
        // place 8 bytes, normal 4 (computers: 8), tangent 4, colour 4, picture 8, light map 4 (8 when it lies outside 0 to 1). For a shadow place, normal, and the picture where it has holes.
        const float FineStep = 1f / 4096; [StructLayout(LayoutKind.Sequential, Size = 12)] struct W3 { } [StructLayout(LayoutKind.Sequential, Size = 20)] struct W5 { } [StructLayout(LayoutKind.Sequential, Size = 32)] struct W8 { } [StructLayout(LayoutKind.Sequential, Size = 36)] struct W9 { } [StructLayout(LayoutKind.Sequential, Size = 40)] struct W10 { }
        static readonly Dictionary<int, VertexAttributeDescriptor[]> layouts = new();
        static VertexAttributeDescriptor[] Layout(bool shadow, bool holes, bool fine, bool wide)
        {
            int k = (shadow ? 1 : 0) | (holes ? 2 : 0) | (fine ? 4 : 0) | (wide ? 8 : 0); if (layouts.TryGetValue(k, out var l)) return l; var a = new List<VertexAttributeDescriptor> { new(VertexAttribute.Position, VertexAttributeFormat.UNorm16, 4), new(VertexAttribute.Normal, fine ? VertexAttributeFormat.SNorm16 : VertexAttributeFormat.SNorm8, 4) };
            if (!shadow) { a.Add(new(VertexAttribute.Tangent, VertexAttributeFormat.SNorm8, 4)); a.Add(new(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4)); } if (!shadow || holes) a.Add(new(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2)); if (!shadow) a.Add(new(VertexAttribute.TexCoord1, wide ? VertexAttributeFormat.Float32 : VertexAttributeFormat.UNorm16, 2)); return layouts[k] = a.ToArray();
        }
        static uint S8(float x, float y, float z, float w) => B(x) | B(y) << 8 | B(z) << 16 | B(w) << 24; static uint B(float v) => (byte)(sbyte)Mathf.RoundToInt(Mathf.Clamp(v, -1, 1) * 127); static uint S16(float x, float y) => (ushort)(short)Mathf.RoundToInt(Mathf.Clamp(x, -1, 1) * 32767) | (uint)(ushort)(short)Mathf.RoundToInt(Mathf.Clamp(y, -1, 1) * 32767) << 16; static uint U16(float x, float y) => (uint)Mathf.RoundToInt(Mathf.Clamp01(x) * 65535) | (uint)Mathf.RoundToInt(Mathf.Clamp01(y) * 65535) << 16; static uint F(float v) => (uint)BitConverter.SingleToInt32Bits(v);

        sealed class Chunk { public MeshRenderer R; public Mesh M; public int Zone; public Bounds Box; /** size of the largest of its small things; 0: never left out */ public float Small; public bool Shadow; /** numbers of what is in it for the map of what is seen from where; null: always seen */ public int[] Keys; /** of a shadow mesh the part of the room model in it, -1: none */ public int Cut; public bool Unseen; public int Levels, Level; /** how many levels leave anything of it; behind that it is not drawn at all */ public int Last = 99; public bool Long; public long Bytes; /** what changes to its far version together, near and far of it */ public Band Band; public bool Far; /** left out just now because it would be only a few lines high */ public bool Tiny; }
        /// <summary>Things of one part of a room that change to their far versions at once, whatever they are made of: never both, never neither.</summary>
        sealed class Band { public Bounds Box; public float Off; /** the far versions are drawn now */ public bool Away; }
        /** the far version and the shadow of a thing instead of one of its materials */ const int FarOne = -1, ShadeOne = -2; /** kinds of groups: 0 to 3 the picture, 4 to 7 shadows, 8 to 11 what has a far version, 12 to 15 the far versions */ static bool Shady(int kind) => kind is >= 4 and < 8;
        /** further off than this no version changes */ const float FarMost = 30f; readonly Dictionary<(int zone, int cell, int small), Band> bands = new(); Material farLook;
        /** An entry of a group is a part and the number of its material; a room model is cut, there the cell + 1 stands above the number. */ static int LookOf(int sub) => sub < 0 ? 0 : sub & 255; static int CutOf(int sub) => sub < 0 ? -1 : (sub >> 8) - 1;
        static Mesh MeshOf(Part p, int sub) => sub == FarOne ? p.Far : sub == ShadeOne ? p.Shade : p.Mesh;
        struct Place { public Chunk C; public int Sub, Base; /** for each level where its triangles start in the mesh and how many numbers they are */ public int[] At; }
        sealed class Part { public MeshRenderer R; public MeshFilter F; public Mesh Mesh; public Material[] Looks; public Matrix4x4 At; public int Zone; public float Small; public ShadowCastingMode Cast; public Mesh Far, Shade; public float Off; public Bounds Box; /** a room model, or the number of the thing on the map of what is seen from where */ public bool Shell; public int Key; /** somebody could be taken for alive: he keeps his face, however far away */ public bool Face; public readonly List<Place> In = new(); public bool Out; /** a room model with a pane in it: the pane is drawn by itself while the rest is joined */ public bool Clear; public MeshRenderer Pane; }
        sealed class Thing { public readonly List<Part> Parts = new(); }
        sealed class Source { public Vector3[] P, N; public Vector4[] T; public Color32[] C; public Vector2[] U, V; public int[][] I; public bool Wide; }
        readonly MallScene mall; readonly Transform root; readonly List<Chunk> chunks = new(); readonly Dictionary<Transform, Thing> things = new(); readonly List<Thing> all = new(), asked = new(); readonly HashSet<Thing> isAsked = new(); readonly List<Material> seenLooks = new(); readonly Dictionary<Mesh, Source> sources = new(); readonly Dictionary<int, Material> dark = new(); readonly uint[] lit = new uint[RoomMask.Size]; int round;
        public int Parts { get; private set; } public int Meshes => chunks.Count; public long Vertices { get; private set; } public long Bytes { get; private set; } /** thousands of triangles: of the picture, and of the shadows before and after */ public string Triangles => $"{sum[0] / 3000}k / {sum[1] / 3000}k / {sum[2] / 3000}k"; readonly long[] sum = new long[3]; /** still by itself: glass, screens, what somebody paints */ public int Alone { get; private set; } /** taken out by the story */ public int Released { get; private set; }

        /// <param name="alone">what somebody paints or lights: it is never merged</param>
        public Merged(MallScene m, HashSet<Renderer> alone)
        {
            mall = m; root = new GameObject("Merged").transform; root.SetParent(m.Root, false); foreach (var s in m.Screens.Values) alone.Add(s.Renderer); foreach (var r in m.DaySigns) alone.Add(r); foreach (var p in m.Panes) alone.Add(p.Renderer); foreach (var s in m.Shared) alone.Add(s.r);
            sight = SightMap.Parse(Shipped.Text("sight.json")); if (sight != null && !Mathf.Approximately(sight.Cell, Cell)) { Sh.Once("sight.json was made for other parts of rooms (run tools/dev/sight.py)"); sight = null; }
            var groups = new Dictionary<(int zone, Material look, int cell, int kind), List<(Part p, int sub)>>(); void Into(int zone, Material look, int cell, int kind, Part p, int sub) { var k = (zone, look, cell, kind); if (!groups.TryGetValue(k, out var l)) groups[k] = l = new(); l.Add((p, sub)); }
            for (int zone = 0; zone < m.Renderers.Length; zone++)
            {
                if (zone == m.BedZone) continue; var list = m.Renderers[zone]; var rest = new List<Renderer>(list.Count);
                foreach (var r in list)
                {
                    if (!(r is MeshRenderer mr) || Take(mr, zone, alone) is not { } p) { rest.Add(r); Lonely(r, zone); continue; } int cell = CellOf(zone, r.bounds, Cell), far = CellOf(zone, r.bounds, ShadowCell), small = p.Small <= 0 ? 0 : 1; if (p.Shell) { for (int s = 0; s < p.Looks.Length; s++) if (!Late(p.Looks[s])) Cut(p, s, Into); continue; }
                    if (p.Far) { if (!bands.TryGetValue((zone, cell, small), out var band)) bands[(zone, cell, small)] = band = new Band { Box = r.bounds }; band.Box.Encapsulate(r.bounds); band.Off = Mathf.Max(band.Off, p.Off); Into(zone, farLook ??= m.Bank.Shared(LightModels.FarLook), cell, 12 + small, p, FarOne); }
                    for (int s = 0; s < p.Looks.Length; s++) { Into(zone, p.Looks[s], cell, p.Far ? 8 + small : small, p, s); if (p.Cast != ShadowCastingMode.Off && !p.Shade) Into(zone, DarkLook(p.Looks[s], p.Cast), far, 4 + small, p, s); }
                    if (p.Shade) Into(zone, Side(p.Cast == ShadowCastingMode.TwoSided ? 0 : 2), far, 4 + small, p, ShadeOne);
                }
                sources.Clear(); cuts.Clear(); lesser.Clear(); m.Renderers[zone].Clear(); m.Renderers[zone].AddRange(rest); Alone += rest.Count;
            }
            // In a large hall most materials lie about in crumbs: those are drawn together with their neighbours, or as one for the whole room.
            bool lean = Tiers.Now.Lean; var whole = Crumbs(Crumbs(groups, lean ? BlockLean : BlockFull, k => k.cell >= 0 ? BlockOf(k.zone, k.cell) : k.cell), lean ? FewLean : FewFull, _ => -2);
            // A handful of small things goes along with the large ones of the same room and material, if there are any; it is then drawn from any distance.
            foreach (var k in new List<(int zone, Material look, int cell, int kind)>(whole.Keys)) { if (k.kind != 1 || k.cell > -1) continue; long n = 0; foreach (var (p, sub) in whole[k]) n += CountOf(p, sub); if (n < 1800 && (whole.TryGetValue((k.zone, k.look, -2, 0), out var large) || whole.TryGetValue((k.zone, k.look, -1, 0), out large))) { large.AddRange(whole[k]); whole.Remove(k); } } groups = whole;
            Later(groups);
        }
        Dictionary<(int zone, Material look, int cell, int kind), List<(Part p, int sub)>> Crumbs(Dictionary<(int zone, Material look, int cell, int kind), List<(Part p, int sub)>> from, int few, Func<(int zone, Material look, int cell, int kind), int> to)
        {
            var all = new Dictionary<(int zone, Material look, int cell, int kind), List<(Part p, int sub)>>(); foreach (var (k, l) in from) { long n = 0; if (k.kind < 4) foreach (var (p, sub) in l) n += CountOf(p, sub); var at = k.kind < 4 && n < few * 3 ? (k.zone, k.look, to(k), k.kind) : k; if (all.TryGetValue(at, out var have)) have.AddRange(l); else all[at] = l; } return all;
        }
        int BlockOf(int zone, int cell) { SightMap.Grid(Floor(zone), Cell, out int nx, out _); return 1000 + cell / nx / 2 * 100 + cell % nx / 2; }
        /// <summary>Makes the meshes of one group, one with every step.</summary>
        /// <returns>-1: nothing to do before the next frame, others are at work on it</returns>
        IEnumerable<int> Join(int zone, Material look, int kind, List<(Part p, int sub)> l, int most)
        {
            // The lighter versions are worked out beside the picture: a whole room at once would be a jerk on a weak phone.
            List<Lighter> work = Tiers.Now.Lean && !Shady(kind) ? new() : null; foreach (var (p, sub) in l)
            {
                bool had = sources.Count > 0; var s = Of(MeshOf(p, sub)); int look_ = LookOf(sub); if (work != null) { Ask(p, s, sub, Levels(kind), work); if (!had) yield return 0; continue; } for (int k = Shady(kind) ? 0 : 1; k <= (Shady(kind) ? 0 : Levels(kind)); k++)
                {
                    if (sub < 0 || !Plan(p, look_, Shady(kind), k, out var key, out float step, out float drop, out float plane) || lesser.ContainsKey(key)) continue; var full = s.I[look_]; if (full.Length < 900) continue; var t = System.Threading.Tasks.Task.Run(() => Coarse.Less(s.P, s.N, full, step, drop, plane, Shady(kind) ? 0 : step * Thin)); while (!t.IsCompleted) yield return -1; if (t.Status == System.Threading.Tasks.TaskStatus.RanToCompletion) lesser[key] = t.Result;
                }
                if (!had) yield return 0;
            }
            if (work is { Count: > 0 }) { var t = System.Threading.Tasks.Task.Run(() => { foreach (var w in work) w.Do(); }); while (!t.IsCompleted) yield return -1; if (t.Status == System.Threading.Tasks.TaskStatus.RanToCompletion) foreach (var w in work) lesser[w.Key] = w.Less; }
            int from = 0; while (from < l.Count) { int n = 0, i = 0, to = from; while (to < l.Count) { var (p, sub) = l[to]; var part = Of(MeshOf(p, sub)); int used = Rank(p, part, sub, Shady(kind), Levels(kind)); if (to > from && n + used > most) break; n += used; i += part.I[LookOf(sub)].Length; to++; } if (i > 0) Fill(l, from, to, n, zone, look, kind); from = to; yield return n; } }
        /// <summary>One list of triangles that is being made lighter; each step starts from the one before it.</summary>
        sealed class Lighter { public (Mesh, int, float) Key; public Source S; public Lighter Before; public int[] From, Less; public float Step, Drop, Plane; public void Do() => Less = Fewer(S, Before?.Less ?? From, Step, Drop, Plane); }
        void Ask(Part p, Source s, int sub, int levels, List<Lighter> work)
        {
            if (sub < 0) return; int look = LookOf(sub); Lighter last = null; int cut = CutOf(sub); var from = cut >= 0 ? Cells(p, s, look, false, 0)[cut] : s.I[look]; for (int k = 1; k <= levels; k++) { if (!Plan(p, look, false, k, out var key, out float step, out float drop, out float plane)) return; key.Item2 = sub; if (lesser.TryGetValue(key, out var done)) { from = done; last = null; continue; } if (work.Find(w => w.Key.Equals(key)) is { } same) { last = same; continue; } work.Add(last = new Lighter { Key = key, S = s, Before = last, From = from, Step = step, Drop = drop, Plane = plane }); }
        }
        static int[] Fewer(Source s, int[] from, float step, float drop, float plane) => World.Fewer.Of(s.P, s.N, s.U, s.V, s.C, from, step * Move, drop > 0 ? Mathf.Max(step, drop) : 0, drop > 0 ? step * Thin : 0, step * Patch, plane);
        static int Levels(int kind) => kind < 4 || kind is >= 8 and < 12 ? Steps.Length : 0;
        long CountOf(Part p, int sub) => CutOf(sub) >= 0 ? sizes[(p.Mesh, sub)] : MeshOf(p, sub).GetIndexCount(LookOf(sub)); readonly Dictionary<(Mesh, int), int> sizes = new();
        // A room model is one large thing: where each triangle lies decides with which part of the room it is drawn.
        void Cut(Part p, int look, Action<int, Material, int, int, Part, int> into)
        {
            var l = Cells(p, Of(p.Mesh), look, false, 0); for (int c = 0; c < l.Length; c++) if (l[c].Length > 0) { int sub = look | (c + 1) << 8; sizes[(p.Mesh, sub)] = l[c].Length; into(p.Zone, p.Looks[look], c, 0, p, sub); }
            if (p.Cast == ShadowCastingMode.Off) return; SightMap.Grid(Floor(p.Zone), ShadowCell, out int nx, out int nz); var d = DarkLook(p.Looks[look], p.Cast); for (int c = 0; c < nx * nz; c++) into(p.Zone, d, c, 4, p, look | (c + 1) << 8);
        }
        Rect Floor(int zone) => zone < mall.Rooms.Count ? mall.Rooms[zone].XZ : new Rect(-40, -60, 80, 36);
        int[][] Cells(Part p, Source s, int look, bool shadow, int level)
        {
            var key = (p.Mesh, look, shadow ? 99 : level); if (cuts.TryGetValue(key, out var l)) return l; var r = Floor(p.Zone); SightMap.Grid(r, shadow ? ShadowCell : Cell, out int nx, out int nz); var lists = new List<int>[nx * nz]; var t = Tris(p, s, look, shadow, level);
            for (int i = 0; i < t.Length; i += 3) { var m = p.At.MultiplyPoint3x4((s.P[t[i]] + s.P[t[i + 1]] + s.P[t[i + 2]]) / 3); int c = SightMap.CellAt(r, nx, nz, m.x, m.z); var o = lists[c] ??= new(); o.Add(t[i]); o.Add(t[i + 1]); o.Add(t[i + 2]); }
            l = new int[lists.Length][]; for (int i = 0; i < l.Length; i++) l[i] = lists[i]?.ToArray() ?? Array.Empty<int>(); return cuts[key] = l;
        }
        readonly Dictionary<(Mesh, int, int), int[][]> cuts = new();
        // For a shadow it only matters which side of a face counts, and where there are holes in it.
        Material DarkLook(Material m, ShadowCastingMode cast)
        {
            if (m.IsKeywordEnabled("_ALPHATEST_ON")) return m; int side = cast == ShadowCastingMode.TwoSided ? 0 : m.HasProperty(Sh.Cull) ? Mathf.RoundToInt(m.GetFloat(Sh.Cull)) : 2; return Side(side);
        }
        Material Side(int side)
        {
            if (!dark.TryGetValue(side, out var d)) { dark[side] = d = new Material(Sh.Get("OneWatching/World", "OneWatchingWorld")) { name = "shadow " + side }; d.SetFloat(Sh.Cull, side); } return d;
        }
        int CellOf(int zone, Bounds b, float cell)
        {
            var r = Floor(zone); SightMap.Grid(r, cell, out int nx, out int nz); if (nx * nz == 1 || b.size.x > cell * 1.4f || b.size.z > cell * 1.4f) return -1;
            return SightMap.CellAt(r, nx, nz, b.center.x, b.center.z);
        }
        Part Take(MeshRenderer r, int zone, HashSet<Renderer> alone)
        {
            if (!r || alone.Contains(r) || !r.enabled || !r.gameObject.activeInHierarchy || r.shadowCastingMode == ShadowCastingMode.ShadowsOnly || r.HasPropertyBlock() || !r.TryGetComponent<MeshFilter>(out var f)) return null; var mesh = f.sharedMesh; if (!mesh || !mesh.isReadable) return null;
            var top = r.transform; while (top.parent && top.parent != mall.Static) top = top.parent; if (!top.parent) return null; bool shell = !mall.Kinds.ContainsKey(top) && top.name == (zone < mall.Rooms.Count ? mall.Rooms[zone].Id : "exterior"); if (!shell && mesh.vertexCount > MostVertices) return null; var ms = r.sharedMaterials; if (ms.Length != mesh.subMeshCount) return null; int late = 0; for (int i = 0; i < ms.Length; i++) { if (!ms[i] || mesh.GetTopology(i) != MeshTopology.Triangles) return null; if (Late(ms[i])) late++; } if (late > 0 && (!shell || late == ms.Length)) return null;
            if (!things.TryGetValue(top, out var t)) { things[top] = t = new Thing(); all.Add(t); } var p = new Part { R = r, F = f, Mesh = mesh, Looks = ms, At = r.transform.localToWorldMatrix, Zone = zone, Cast = r.shadowCastingMode, Box = r.bounds, Shell = shell, Clear = late > 0, Key = shell || sight == null ? -1 : sight.Thing(top.name, top.position) };
            if (mall.Kinds.TryGetValue(top, out var type))
            {
                p.Face = LightModels.Face(type);
                var light = mall.Manifest.Light; if (light.FarFrom(type, Tiers.Now, 2.3f) <= FarMost && light.Find(type, LightModels.Far, out var v)) { p.Far = Usable(WorldBuilder.Piece(v.File, f)); p.Off = v.Off; }
                if (p.Cast != ShadowCastingMode.Off && light.ShadowOf(type, Tiers.Now) is { } file) p.Shade = Usable(WorldBuilder.Piece(file, f));
            }
            if (top.TryGetComponent<LODGroup>(out var lod)) { var s = top.lossyScale; p.Small = lod.size * Mathf.Max(Mathf.Abs(s.x), Mathf.Abs(s.y), Mathf.Abs(s.z)); } t.Parts.Add(p); Parts++; return p;
        }
        static bool Late(Material m) => m.renderQueue > 2450;
        /// <summary>One wired pane in the ceiling must not keep the whole room out of the joined meshes: the clear parts of a room model get a mesh of their own.</summary>
        void Clear(Part p, bool on)
        {
            if (!p.Clear || !p.R || !on && !p.Pane) return; if (!p.Pane)
            {
                var s = Of(p.Mesh); var looks = new List<Material>(); var tris = new List<int>(); var starts = new List<int>(); for (int i = 0; i < p.Looks.Length; i++) if (Late(p.Looks[i])) { looks.Add(p.Looks[i]); starts.Add(tris.Count); tris.AddRange(s.I[i]); } var ix = tris.ToArray(); Order(ix, s.P.Length); for (int i = 0; i < ix.Length; i++) ix[i] = rank[ix[i]]; T[] Few<T>(T[] a) { if (a.Length == 0) return null; var b = new T[order.Count]; for (int i = 0; i < b.Length; i++) b[i] = a[order[i]]; return b; }
                var m = new Mesh { name = "panes", indexFormat = order.Count > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16, vertices = Few(s.P), normals = Few(s.N), tangents = Few(s.T), colors32 = Few(s.C), uv = Few(s.U), uv2 = Few(s.V), subMeshCount = looks.Count }; for (int i = 0; i < looks.Count; i++) m.SetTriangles(ix, starts[i], (i + 1 < looks.Count ? starts[i + 1] : ix.Length) - starts[i], i); panes.Add(m);
                var g = new GameObject(p.R.name + " panes") { layer = p.R.gameObject.layer }; var t = g.transform; t.SetParent(root, false); t.SetPositionAndRotation(p.R.transform.position, p.R.transform.rotation); t.localScale = p.R.transform.lossyScale; g.AddComponent<MeshFilter>().sharedMesh = m; var r = p.Pane = g.AddComponent<MeshRenderer>(); r.sharedMaterials = looks.ToArray(); r.shadowCastingMode = p.Cast; r.receiveShadows = p.R.receiveShadows; r.lightProbeUsage = p.R.lightProbeUsage; r.reflectionProbeUsage = p.R.reflectionProbeUsage; r.motionVectorGenerationMode = p.R.motionVectorGenerationMode; r.renderingLayerMask = p.R.renderingLayerMask; MaterialBank.SetZone(r, p.Zone); r.enabled = false;
            }
            if (p.Pane.enabled == on) return; p.Pane.enabled = on; p.Pane.forceRenderingOff = !mall.Seen.Has(p.Zone); if (on) mall.Renderers[p.Zone].Add(p.Pane); else mall.Renderers[p.Zone].Remove(p.Pane);
        }
        readonly List<Mesh> panes = new();
        static Mesh Usable(Mesh m) => m && m.isReadable && m.subMeshCount == 1 ? m : null;
        Source Of(Mesh m) { if (sources.TryGetValue(m, out var s)) return s; if (rooms != null && sources.Count == 0) { lesser.Clear(); cuts.Clear(); } s = new Source { P = m.vertices, N = m.normals, T = m.tangents, C = m.colors32, U = m.uv, V = m.uv2, I = new int[m.subMeshCount][] }; for (int i = 0; i < s.I.Length; i++) s.I[i] = m.GetTriangles(i); foreach (var v in s.V) if (v.x < 0 || v.y < 0 || v.x > 1 || v.y > 1) { s.Wide = true; break; } return sources[m] = s; }
        // The vertices a part of a mesh uses, in the order it uses them. It is the same every time, so what was taken out can be put back.
        static int[] rank = new int[4096]; static readonly List<int> order = new();
        static int Order(int[] tris, int count, bool more = false) { if (!more) { if (rank.Length < count) rank = new int[count * 2]; for (int i = 0; i < count; i++) rank[i] = -1; order.Clear(); } foreach (int i in tris) if (rank[i] < 0) { rank[i] = order.Count; order.Add(i); } return order.Count; }
        int Rank(Part p, Source s, int sub, bool shadow, int levels) { int n = Order(Tris(p, s, sub, shadow), s.P.Length); for (int k = 1; k <= levels; k++) n = Order(Tris(p, s, sub, shadow, k), s.P.Length, true); return n; }
        /// <summary>The triangles a thing has in the picture, and the fewer ones it has far away and throws its shadow with.</summary>
        int[] Tris(Part p, Source s, int sub, bool shadow, int level = 0)
        {
            /* on phones a part of a room is cut out first and then made lighter by itself: cut the other way round, a large triangle can lie in one part at one level and in the next part at another, and where the two meet at different levels the floor is open */ int cut = CutOf(sub), look = LookOf(sub); bool alone = cut >= 0 && level > 0 && !shadow && Tiers.Now.Lean; if (cut >= 0 && !alone) return Cells(p, s, look, shadow, level)[cut]; var full = alone ? Cells(p, s, look, false, 0)[cut] : s.I[look]; if (sub < 0 || !Plan(p, look, shadow, level, out var key, out float step, out float drop, out float plane)) return full; if (alone) key.Item2 = sub; if (!lesser.TryGetValue(key, out var less)) lesser[key] = less = shadow || !Tiers.Now.Lean ? Coarse.Less(s.P, s.N, full, step, drop, plane, shadow ? 0 : step * Thin) : Fewer(s, level > 1 ? Tris(p, s, sub, false, level - 1) : full, step, drop, plane); return less;
        }
        /// <summary>How a mesh is made lighter for this use; false: it stays as it is.</summary>
        static bool Plan(Part p, int look, bool shadow, int level, out (Mesh, int, float) key, out float step, out float drop, out float plane)
        {
            key = default; step = drop = plane = 0; bool lean = Tiers.Now.Lean, glows = !shadow && p.Looks[look].name.StartsWith("emi_", StringComparison.Ordinal); if (!shadow && (level == 0 || (glows && !lean || p.Shell && p.Looks[look].name == Ink)) || p.Looks[look].IsKeywordEnabled("_ALPHATEST_ON")) return false; /* what glows is seen however small it is, and so is what is drawn on it */ var at = p.At; float scale = Mathf.Sqrt(Mathf.Max(((Vector3)at.GetColumn(0)).sqrMagnitude, ((Vector3)at.GetColumn(1)).sqrMagnitude, ((Vector3)at.GetColumn(2)).sqrMagnitude)); if (scale < 1e-5f) return false;
            float part = (!p.Face ? 1 : shadow ? FaceShadow : FaceStep) * (glows ? GlowStep : 1); step = Mathf.Round(part * (shadow ? lean ? LeanShadowStep : ShadowStep : Steps[level - 1]) / scale * 1e5f) / 1e5f; drop = shadow && !lean || glows ? 0 : p.Face ? step : shadow ? LeanShadowDrop / scale : Drops[level - 1] / scale; plane = shadow && !lean ? 0 : CoarsePlane / scale; key = (p.Mesh, look, shadow ? step : -step); return step > 0;
        }
        /** of the signs over the shops: the eyes and the mouth of the smile are pieces of this, a smile without eyes would be somebody else */ const string Ink = "mat_plastic_black";
        /** in the picture, and on phones everywhere, no large face may leave its plane by more than this: what is printed on a sheet in front of a board stays in front of it */ const float CoarsePlane = .004f; /** kept while the building is put together: the same chair stands in many rooms */ readonly Dictionary<(Mesh, int, float), int[]> lesser = new();
        /** two numbers of 16 bits are copied at once: the list of each thing is even, with a triangle of nothing at the end where needed */ static int Even(int n) => n + (n & 1) * 3;
        static void Indices(int[] tris, int at, bool turned, NativeArray<uint> to, int start) { for (int i = 0; i < tris.Length; i += 3) { to[start + i] = (uint)(at + rank[tris[i]]); to[start + i + 1] = (uint)(at + rank[tris[turned ? i + 2 : i + 1]]); to[start + i + 2] = (uint)(at + rank[tris[turned ? i + 1 : i + 2]]); } }
        static readonly List<Vector3> spots = new(); static readonly List<int> keys = new();
        void Fill(List<(Part p, int sub)> l, int from, int to, int vertices, int zone, Material look, int kind)
        {
            bool shadow = Shady(kind), distant = kind >= 12, fine = !Tiers.Now.Phone && !shadow, holes = shadow && look.IsKeywordEnabled("_ALPHATEST_ON"), wide = false; int levels = Levels(kind); var start = new int[levels + 2];
            for (int k = 0; k <= levels; k++) { start[k + 1] = start[k]; for (int q = from; q < to; q++) { var (p, sub) = l[q]; var s = Of(MeshOf(p, sub)); wide |= s.Wide; int n = Tris(p, s, sub, shadow, k).Length; start[k + 1] += Even(n); if (k > 0) continue; if (!distant) sum[shadow ? 2 : 0] += n; if (shadow && CutOf(sub) <= 0) sum[1] += s.I[LookOf(sub)].Length; } } int indices = start[levels + 1]; if (start[1] == 0) return;
            // where everything is, and the box around it
            spots.Clear(); keys.Clear(); bool known = sight != null; int cut = -1; Vector3 lo = Vector3.one * 1e9f, hi = -lo; for (int q = from; q < to; q++) { var (p, sub) = l[q]; var s = Of(MeshOf(p, sub)); int used = Rank(p, s, sub, shadow, levels); for (int i = 0; i < used; i++) { var at = p.At.MultiplyPoint3x4(s.P[order[i]]); lo = Vector3.Min(lo, at); hi = Vector3.Max(hi, at); spots.Add(at); } if (!known) continue; if (shadow && p.Shell) { cut = CutOf(sub); continue; } int key = p.Shell ? sight.Shell(zone < mall.Rooms.Count ? mall.Rooms[zone].Id : "exterior", look.name, CutOf(sub)) : p.Key; if (key < 0) known = false; else if (!keys.Contains(key)) keys.Add(key); }
            float longest = Mathf.Max(hi.x - lo.x, hi.y - lo.y, hi.z - lo.z), step = FineStep; while (longest > step * 65500) step *= 2; var origin = new Vector3(Mathf.Floor(lo.x / step), Mathf.Floor(lo.y / step), Mathf.Floor(lo.z / step)) * step; float size = step * 65535;
            int words = shadow ? holes ? 5 : 3 : 8 + (fine ? 1 : 0) + (wide ? 1 : 0); var c = new Chunk { Zone = zone, Shadow = shadow, Far = distant, Levels = levels, Long = vertices > 65535, Cut = cut, Keys = known ? keys.ToArray() : null, Bytes = (long)vertices * words * 4 + indices * (vertices > 65535 ? 4L : 2L) }; if (kind >= 8) bands.TryGetValue((zone, CellOf(zone, l[from].p.Box, Cell), kind & 3), out c.Band);
            while (levels > 0 && c.Last > 0 && Empty(start, Mathf.Min(c.Last, levels))) c.Last = Mathf.Min(c.Last, levels) - 1;
            var mesh = c.M = new Mesh { name = (shadow ? "shadows " : "") + look.name }; mesh.indexBufferTarget |= GraphicsBuffer.Target.CopyDestination; mesh.SetVertexBufferParams(vertices, Layout(shadow, holes, fine, wide)); mesh.SetIndexBufferParams(indices, c.Long ? IndexFormat.UInt32 : IndexFormat.UInt16);
            var vs = new NativeArray<uint>(vertices * words, Allocator.Temp, NativeArrayOptions.UninitializedMemory); var ix = new NativeArray<uint>(indices, Allocator.Temp); int v = 0, w = 0; var next = new int[levels + 1]; Array.Copy(start, next, levels + 1);
            for (int q = from; q < to; q++)
            {
                var (p, sub) = l[q]; var s = Of(MeshOf(p, sub)); int used = Rank(p, s, sub, shadow, levels); var at = p.At; var turn = at.inverse.transpose; bool turned = at.determinant < 0; if (kind % 4 > 0) c.Small = Mathf.Max(c.Small, p.Small); bool hn = s.N.Length > 0, ht = s.T.Length > 0, hc = s.C.Length > 0, hu = s.U.Length > 0, hv = s.V.Length > 0;
                for (int i = 0; i < used; i++)
                {
                    int o = order[i]; var pos = (spots[v + i] - origin) / step; vs[w++] = (uint)Mathf.RoundToInt(pos.x) | (uint)Mathf.RoundToInt(pos.y) << 16; vs[w++] = (uint)Mathf.RoundToInt(pos.z) | 65535u << 16; var nr = hn ? turn.MultiplyVector(s.N[o]).normalized : Vector3.up; if (fine) { vs[w++] = S16(nr.x, nr.y); vs[w++] = S16(nr.z, 0); } else vs[w++] = S8(nr.x, nr.y, nr.z, 0); var u = hu ? s.U[o] : default; if (shadow) { if (holes) { vs[w++] = F(u.x); vs[w++] = F(u.y); } continue; }
                    var tn = ht ? s.T[o] : new Vector4(1, 0, 0, 1); var td = at.MultiplyVector(tn).normalized; vs[w++] = S8(td.x, td.y, td.z, turned ? -tn.w : tn.w); var col = hc ? s.C[o] : new Color32(255, 255, 255, 255); vs[w++] = col.r | (uint)col.g << 8 | (uint)col.b << 16 | (uint)col.a << 24; vs[w++] = F(u.x); vs[w++] = F(u.y); var m = hv ? s.V[o] : default; if (wide) { vs[w++] = F(m.x); vs[w++] = F(m.y); } else vs[w++] = U16(m.x, m.y);
                }
                var where = new int[levels * 2 + 2]; for (int k = 0; k <= levels; k++) { var tris = Tris(p, s, sub, shadow, k); Indices(tris, v, turned, ix, next[k]); int n = Even(tris.Length); where[k * 2] = next[k]; where[k * 2 + 1] = n; next[k] += n; } p.In.Add(new Place { C = c, Sub = sub, Base = v, At = where }); v += used;
            }
            const MeshUpdateFlags quiet = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers; switch (words) { case 3: Put<W3>(mesh, vs, vertices, quiet); break; case 5: Put<W5>(mesh, vs, vertices, quiet); break; case 8: Put<W8>(mesh, vs, vertices, quiet); break; case 9: Put<W9>(mesh, vs, vertices, quiet); break; default: Put<W10>(mesh, vs, vertices, quiet); break; }
            if (c.Long) mesh.SetIndexBufferData(ix, 0, 0, indices, quiet); else { var narrow = Narrow(ix); mesh.SetIndexBufferData(narrow, 0, 0, indices, quiet); narrow.Dispose(); } c.Box = new Bounds((lo + hi) / 2, hi - lo); var box = mesh.bounds = new Bounds((c.Box.center - origin) / size, c.Box.size / size); mesh.subMeshCount = 1; mesh.SetSubMesh(0, new SubMeshDescriptor(0, indices) { bounds = box, vertexCount = vertices }, quiet); if (levels > 0) { mesh.lodCount = levels + 1; for (int k = 0; k <= levels; k++) mesh.SetLod(0, k, new MeshLodRange((uint)start[k], (uint)(start[k + 1] - start[k])), quiet); } mesh.UploadMeshData(true); vs.Dispose(); ix.Dispose();
            var body = new GameObject(mesh.name) { layer = Lay.World }; body.transform.SetParent(root, false); body.transform.localPosition = origin; body.transform.localScale = Vector3.one * size; body.AddComponent<MeshFilter>().sharedMesh = mesh; var r = c.R = body.AddComponent<MeshRenderer>(); if (levels > 0) r.forceMeshLod = 0; r.sharedMaterial = look; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = l[from].p.R.reflectionProbeUsage; r.motionVectorGenerationMode = MotionVectorGenerationMode.Camera; r.shadowCastingMode = shadow ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.Off; if (shadow) r.renderingLayerMask = 1u << 7; MaterialBank.SetZone(r, zone);
            chunks.Add(c); Vertices += vertices; Bytes += c.Bytes; place = -2;
        }
        static bool Empty(int[] start, int level) => start[level + 1] == start[level];
        static void Put<T>(Mesh m, NativeArray<uint> words, int vertices, MeshUpdateFlags f) where T : struct => m.SetVertexBufferData(words.Reinterpret<T>(4), 0, 0, vertices, 0, f);
        static NativeArray<ushort> Narrow(NativeArray<uint> a) { var b = new NativeArray<ushort>(a.Length, Allocator.Temp, NativeArrayOptions.UninitializedMemory); for (int i = 0; i < a.Length; i++) b[i] = (ushort)a[i]; return b; }

        // ------------------------------------------------------------------ what is seen
        /** What is not joined is asked for, too. It goes on throwing its shadow: that can be seen where the thing itself cannot. */
        sealed class Single { public Renderer R; public int Zone, Key; public Vector3 At; public ShadowCastingMode Cast; public bool Gone; } readonly List<Single> singles = new(); byte[] bits;
        void Lonely(Renderer r, int zone)
        {
            if (sight == null || !(r is MeshRenderer) || r.shadowCastingMode == ShadowCastingMode.ShadowsOnly) return; var top = r.transform; while (top.parent && top.parent != mall.Static) top = top.parent; if (!top.parent || !mall.Kinds.ContainsKey(top)) return; int key = sight.Thing(top.name, top.position); if (key >= 0) singles.Add(new Single { R = r, Zone = zone, Key = key, At = r.transform.position, Cast = r.shadowCastingMode });
        }
        void Singles(RoomMask seen)
        {
            foreach (var x in singles)
            {
                bool gone = bits != null && seen.Has(x.Zone) && !SightMap.Has(bits, x.Key) && x.R && x.R.transform.position == x.At; if (gone == x.Gone || !x.R) continue; if (x.Cast == ShadowCastingMode.Off) { if (gone && x.R.forceRenderingOff) continue; x.R.forceRenderingOff = gone || !seen.Has(x.Zone); } else { if (gone && x.R.shadowCastingMode != x.Cast) continue; x.R.shadowCastingMode = gone ? ShadowCastingMode.ShadowsOnly : x.Cast; } x.Gone = gone;
            }
        }
        public SightMap Sight => sight; readonly SightMap sight; int place = -2; Layout.Room stand;
        /// <summary>Where the look starts that Show is called for next: what cannot be seen from there, whatever way he turns, is not drawn. Null: nobody knows, everything may be seen.</summary>
        public void From(Layout.Room room, Vector3 eye)
        {
            if (sight == null) return; int now = sight.Part(room, eye); if (now == place && ReferenceEquals(room, stand)) return; place = now; stand = room; bits = sight.From(room, now); foreach (var x in chunks) { if (x.Shadow) continue; bool any = bits == null || x.Keys == null; if (!any) foreach (int k in x.Keys) if (SightMap.Has(bits, k)) { any = true; break; } x.Unseen = !any; }
        }
        /// <summary>The rooms that are seen, and of each only what lies behind the openings one sees it through. Small things that would be a few pixels high are left out, as they were one by one.</summary>
        /// <param name="holes">for each room the part of the picture it can appear in: left, bottom, right, top from -1 to 1. Null: all of it.</param>
        public void Show(RoomMask seen, Vector4[] holes, Camera c)
        {
            Matrix4x4 vp = default; Vector3 eye = default; float far = 0, m11 = 0; if (c) { vp = c.projectionMatrix * c.worldToCameraMatrix; eye = c.transform.position; m11 = Mathf.Abs(c.projectionMatrix.m11); far = Mathf.Abs(c.projectionMatrix.m11) / (2 * .03f) * Mathf.Max(Tiers.Now.Sight, QualitySettings.lodBias); }
            for (int i = 0; i < nearer.Length; i++) nearer[i] = Square(LightModels.From(Steps[i], Tiers.Now, m11));
            foreach (var x in chunks)
            {
                bool off = !seen.Has(x.Zone) || !c && x.Far; if (!off && c) { if (x.Small > 0) { float d = x.Small * far; off = x.Tiny = x.Box.SqrDistance(eye) > d * d * (x.Tiny ? Stay : 1); } if (!off && !x.Shadow) off = x.Unseen; if (!off && !x.Shadow && holes != null && x.Zone < holes.Length && holes[x.Zone] is var h && (h.x > -1 || h.y > -1 || h.z < 1 || h.w < 1)) off = !RoomPortals.Overlaps(x.Box, h, vp); if (!off && x.Band is { } b) { b.Away = b.Box.SqrDistance(eye) >= Square(LightModels.FarFrom(b.Off, Tiers.Now, m11)) * (b.Away ? Stay : 1); off = x.Far != b.Away; } if (!off && x.Levels > 0) { float d = x.Box.SqrDistance(eye); int level = 0; while (level < x.Levels && d > nearer[level] * (level < x.Level ? Stay : 1)) level++; if (level > x.Last) off = true; else if (level != x.Level) x.R.forceMeshLod = (short)(x.Level = level); } }
                if (x.R.forceRenderingOff != off) x.R.forceRenderingOff = off;
            }
            if (singles.Count > 0) Singles(seen); if (sight != null) foreach (var d in mall.Doors.Values) d.Met(sight, apart ? null : bits);
        }
        /** what has changed for the distance changes back only a twentieth of the way nearer: his breath moves the camera, and at a border it would flicker */ const float Stay = .9f; readonly float[] nearer = new float[Steps.Length]; static float Square(float v) => v * v;
        /// <summary>A part of the mall goes to sleep or wakes.</summary>
        public int Wake(int zone, bool on) { if (rooms != null) return on || apart ? 0 : Drop(zone); int n = 0; foreach (var x in chunks) if (x.Zone == zone) { x.R.enabled = on; n++; } return n; }
        /// <summary>What stands in the light of a lamp: the rooms it can reach through the openings that are free now, and of those only what is inside its range.</summary>
        /// <param name="shown">how far from the eye a shadow is drawn at all; 0: everywhere. Then only that throws one which lies between the lamp and the ball of this size around him</param>
        /// <param name="map">what it lights first, if that is known</param>
        public void Reaches(int slot, RoomMask rooms, Vector3 lamp, float range, Vector3 eye, float shown, SightMap.Lamp map = null)
        {
            int size = sight?.Size(ShadowCell) ?? -1; uint bit = 1u << (FirstSlot + slot); foreach (var x in chunks) if (x.Shadow) { bool on = rooms.Has(x.Zone) && x.Box.SqrDistance(lamp) < range * range && (shown <= 0 || SightMap.Falls(x.Box, lamp, eye, shown)) && (map == null || map.Meets(x.Keys, x.Zone < mall.Rooms.Count ? mall.Rooms[x.Zone].Id : "exterior", x.Cut, size)); uint was = x.R.renderingLayerMask, now = on ? was | bit : was & ~bit; if (now != was) x.R.renderingLayerMask = now; }
        }

        // ------------------------------------------------------------------ what is touched
        /// <summary>Somebody has asked for this thing: from now on it is looked at in every frame.</summary>
        public void Ask(GameObject g) { if (g && things.TryGetValue(g.transform, out var t) && isAsked.Add(t)) asked.Add(t); }
        /// <summary>Whoever has been touched is drawn by himself. Things that nobody asked for by name have their turn too, a few in every frame.</summary>
        public void Look() { if (apart) return; if (rooms != null) Step(); for (int i = 0; i < asked.Count; i++) Check(asked[i], false); for (int i = 0; i < 24 && all.Count > 0; i++) { round = (round + 1) % all.Count; Check(all[round], false); } }
        /// <param name="back">what stands where it stood on the first evening goes back into the mesh</param>
        public void LookAll(bool back) { if (apart) return; foreach (var t in all) Check(t, back); if (back) { asked.Clear(); isAsked.Clear(); sources.Clear(); if (rooms == null) { lesser.Clear(); cuts.Clear(); } } }
        void Check(Thing t, bool back)
        {
            foreach (var p in t.Parts)
            {
                if (p.Out && !back) continue; if (Loose(p.Zone)) { Note(p); continue; } bool same = Same(p); if (same != p.Out) continue; p.Out = !same; Released += same ? -1 : 1; foreach (var q in p.In) Write(p, q, same); if (p.Pane) Clear(p, same); if (!p.R) continue;
                if (same) { p.R.enabled = p.R.forceRenderingOff = true; mall.Renderers[p.Zone].Remove(p.R); } else { p.R.forceRenderingOff = !mall.Seen.Has(p.Zone); if (p.R.enabled) p.R.enabled = mall.Awake.Has(p.Zone); mall.Renderers[p.Zone].Add(p.R); }
            }
        }
        bool Same(Part p)
        {
            if (!p.R || !(p.R.enabled || p.Out && !mall.Awake.Has(p.Zone)) || !p.R.gameObject.activeInHierarchy || p.F.sharedMesh != p.Mesh || p.R.HasPropertyBlock() || p.R.transform.localToWorldMatrix != p.At) return false; p.R.GetSharedMaterials(seenLooks); if (seenLooks.Count != p.Looks.Length) return false; for (int i = 0; i < p.Looks.Length; i++) if (!ReferenceEquals(seenLooks[i], p.Looks[i])) return false; return true;
        }
        void Write(Part p, Place q, bool there)
        {
            for (int k = 0; k < q.At.Length / 2; k++)
            {
                int count = q.At[k * 2 + 1]; if (count == 0) continue; var ix = new NativeArray<uint>(count, Allocator.Temp); if (there) { var s = Of(MeshOf(p, q.Sub)); Rank(p, s, q.Sub, q.C.Shadow, q.C.Levels); Indices(Tris(p, s, q.Sub, q.C.Shadow, k), q.Base, p.At.determinant < 0, ix, 0); }
                using (var b = q.C.M.GetIndexBuffer()) if (q.C.Long) b.SetData(ix, 0, q.At[k * 2], count); else { var narrow = Narrow(ix); b.SetData(narrow, 0, q.At[k * 2], count); narrow.Dispose(); } ix.Dispose();
            }
        }
        /// <summary>For comparing pictures: everything drawn by itself, as if nothing had been merged, and back.</summary>
        public void Apart(bool on)
        {
            if (on == apart) return; root.gameObject.SetActive(!on); foreach (var t in all) foreach (var p in t.Parts) if (!p.Out && p.R && !Loose(p.Zone)) { Clear(p, !on); if (on) { p.R.forceRenderingOff = !mall.Seen.Has(p.Zone); p.R.enabled = mall.Awake.Has(p.Zone); mall.Renderers[p.Zone].Add(p.R); } else { p.R.enabled = p.R.forceRenderingOff = true; mall.Renderers[p.Zone].Remove(p.R); } } apart = on;
        }
        bool apart;
        public void Dispose() { foreach (var m in panes) Object.Destroy(m); foreach (var c in chunks) if (c.M) Object.Destroy(c.M); foreach (var d in dark.Values) Object.Destroy(d); if (root) Object.Destroy(root.gameObject); }
    }
}
