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
    sealed class Merged : IDisposable
    {
        /** edge of the parts a large room is cut into, for the picture and for the shadows */ const float Cell = 13, ShadowCell = 18; /** larger meshes are drawn alone: a copy of each would cost more memory than its draws cost time */ const int MostVertices = 30000; /** no mesh gets larger than this */ const int FullVertices = 300000;
        /// <summary>From far away the same vertices are joined by fewer triangles: whatever is closer together than this (in metres) becomes one point. A level is taken where that is about one line of a picture of 1080 lines.</summary>
        static readonly float[] Steps = { 0, .006f, .012f, .026f }; /** the same for the shadow meshes: finer than what a lamp can draw in its map */ const float ShadowStep = .02f;
        /// <summary>Layers of the shadow meshes: from FirstSlot one for every lamp that knows which rooms it reaches, and bit 7 for all other lights. Bit 0 belongs to everything that is not merged. A light with a shadow has to ask for both, or the building throws none in its light.</summary>
        public const int Slots = 6, FirstSlot = 8; public const uint Everything = 1u | 1u << 7; public static uint Slot(int i) => 1u | 1u << (FirstSlot + i);

        struct Four { public short X, Y, Z, W; public Four(float x, float y, float z, float w) { X = S(x); Y = S(y); Z = S(z); W = S(w); } static short S(float v) => (short)(Mathf.Clamp(v, -1, 1) * 32767f); }
        [StructLayout(LayoutKind.Sequential)] struct Vert { public Vector3 P; public Four N, T; public Color32 C; public Vector2 U, V; } [StructLayout(LayoutKind.Sequential)] struct Dark { public Vector3 P; public Four N; public Vector2 U; }
        static readonly VertexAttributeDescriptor[] vertLayout = { new(VertexAttribute.Position), new(VertexAttribute.Normal, VertexAttributeFormat.SNorm16, 4), new(VertexAttribute.Tangent, VertexAttributeFormat.SNorm16, 4), new(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2), new(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 2) }, darkLayout = { new(VertexAttribute.Position), new(VertexAttribute.Normal, VertexAttributeFormat.SNorm16, 4), new(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2) };

        sealed class Chunk { public MeshRenderer R; public Mesh M; public int Zone; public Bounds Box; /** size of the largest of its small things; 0: never left out */ public float Small; public bool Shadow; public int Level; }
        struct Place { public Chunk C; public int Sub, Base; /** where its triangles start in the mesh and how many numbers they are, for every level */ public int[] Start, Count; }
        sealed class Part { public MeshRenderer R; public MeshFilter F; public Mesh Mesh; public Material[] Looks; public Matrix4x4 At; public int Zone; public float Small; public ShadowCastingMode Cast; public readonly List<Place> In = new(); public bool Out; }
        sealed class Thing { public readonly List<Part> Parts = new(); }
        sealed class Source { public Vector3[] P, N; public Vector4[] T; public Color32[] C; public Vector2[] U, V; public int[][] I; public readonly Dictionary<(int sub, float step, bool dark), int[]> Less = new(); }
        readonly MallScene mall; readonly Transform root; readonly List<Chunk> chunks = new(); readonly Dictionary<Transform, Thing> things = new(); readonly List<Thing> all = new(), asked = new(); readonly HashSet<Thing> isAsked = new(); readonly List<Material> seenLooks = new(); readonly Dictionary<Mesh, Source> sources = new(); readonly Dictionary<int, Material> dark = new(); readonly uint[] lit = new uint[RoomMask.Size]; int round;
        public int Parts { get; private set; } public int Meshes => chunks.Count; public long Vertices { get; private set; } public long Bytes { get; private set; } /** thousands of triangles of the picture by level, and those of the shadows before and after */ public string Triangles => string.Join(" / ", Array.ConvertAll(sum, n => $"{n / 3000}k")); readonly long[] sum = new long[6]; /** still by itself: glass, screens, what somebody paints */ public int Alone { get; private set; } /** taken out by the story */ public int Released { get; private set; }

        /// <param name="alone">what somebody paints or lights: it is never merged</param>
        public Merged(MallScene m, HashSet<Renderer> alone)
        {
            mall = m; root = new GameObject("Merged").transform; root.SetParent(m.Root, false); foreach (var s in m.Screens.Values) alone.Add(s.Renderer); foreach (var r in m.DaySigns) alone.Add(r); foreach (var p in m.Panes) alone.Add(p.Renderer); foreach (var s in m.Shared) alone.Add(s.r);
            var groups = new Dictionary<(int zone, Material look, int cell, int kind), List<(Part p, int sub)>>(); void Into(int zone, Material look, int cell, int kind, Part p, int sub) { var k = (zone, look, cell, kind); if (!groups.TryGetValue(k, out var l)) groups[k] = l = new(); l.Add((p, sub)); }
            for (int zone = 0; zone < m.Renderers.Length; zone++)
            {
                if (zone == m.BedZone) continue; var list = m.Renderers[zone]; var rest = new List<Renderer>(list.Count);
                foreach (var r in list)
                {
                    if (!(r is MeshRenderer mr) || Take(mr, zone, alone) is not { } p) { rest.Add(r); continue; } int cell = CellOf(zone, r.bounds, Cell), far = CellOf(zone, r.bounds, ShadowCell), small = p.Small <= 0 ? 0 : p.Small <= .35f ? 1 : p.Small <= .7f ? 2 : 3;
                    for (int s = 0; s < p.Looks.Length; s++) { Into(zone, p.Looks[s], cell, small, p, s); if (p.Cast != ShadowCastingMode.Off) Into(zone, DarkLook(p.Looks[s], p.Cast), far, 4 + small, p, s); }
                }
                m.Renderers[zone].Clear(); m.Renderers[zone].AddRange(rest); Alone += rest.Count;
            }
            foreach (var (k, l) in groups) { int from = 0; while (from < l.Count) { int n = 0, i = 0, to = from; while (to < l.Count) { var (p, sub) = l[to]; var part = Of(p.Mesh); int used = Order(k.kind >= 4 ? Tris(p, part, sub, 0, true) : part.I[sub], part.P.Length); if (to > from && n + used > FullVertices) break; n += used; i += part.I[sub].Length; to++; } if (i > 0) Fill(l, from, to, n, k.zone, k.look, k.kind); from = to; } }
            sources.Clear(); foreach (var t in all) foreach (var p in t.Parts) p.R.forceRenderingOff = true;
        }
        // For a shadow it only matters which side of a face counts, and where there are holes in it.
        Material DarkLook(Material m, ShadowCastingMode cast)
        {
            if (m.IsKeywordEnabled("_ALPHATEST_ON")) return m; int side = cast == ShadowCastingMode.TwoSided ? 0 : m.HasProperty(Sh.Cull) ? Mathf.RoundToInt(m.GetFloat(Sh.Cull)) : 2; if (!dark.TryGetValue(side, out var d)) { dark[side] = d = new Material(Sh.Get("OneWatching/World", "OneWatchingWorld")) { name = "shadow " + side }; d.SetFloat(Sh.Cull, side); } return d;
        }
        int CellOf(int zone, Bounds b, float cell)
        {
            var r = zone < mall.Rooms.Count ? mall.Rooms[zone].XZ : new Rect(-40, -60, 80, 36); int nx = Mathf.Max(1, Mathf.RoundToInt(r.width / cell)), nz = Mathf.Max(1, Mathf.RoundToInt(r.height / cell)); if (nx * nz == 1 || b.size.x > cell * 1.4f || b.size.z > cell * 1.4f) return -1;
            int x = Mathf.Clamp((int)((b.center.x - r.xMin) / r.width * nx), 0, nx - 1), z = Mathf.Clamp((int)((b.center.z - r.yMin) / r.height * nz), 0, nz - 1); return z * nx + x;
        }
        Part Take(MeshRenderer r, int zone, HashSet<Renderer> alone)
        {
            if (!r || alone.Contains(r) || !r.enabled || !r.gameObject.activeInHierarchy || r.shadowCastingMode == ShadowCastingMode.ShadowsOnly || r.HasPropertyBlock() || !r.TryGetComponent<MeshFilter>(out var f)) return null; var mesh = f.sharedMesh; if (!mesh || !mesh.isReadable || mesh.vertexCount > MostVertices) return null;
            var top = r.transform; while (top.parent && top.parent != mall.Static) top = top.parent; if (!top.parent) return null; var ms = r.sharedMaterials; if (ms.Length != mesh.subMeshCount) return null; for (int i = 0; i < ms.Length; i++) if (!ms[i] || ms[i].renderQueue > 2450 || mesh.GetTopology(i) != MeshTopology.Triangles) return null;
            if (!things.TryGetValue(top, out var t)) { things[top] = t = new Thing(); all.Add(t); } var p = new Part { R = r, F = f, Mesh = mesh, Looks = ms, At = r.transform.localToWorldMatrix, Zone = zone, Cast = r.shadowCastingMode };
            if (top.TryGetComponent<LODGroup>(out var lod)) { var s = top.lossyScale; p.Small = lod.size * Mathf.Max(Mathf.Abs(s.x), Mathf.Abs(s.y), Mathf.Abs(s.z)); } t.Parts.Add(p); Parts++; return p;
        }
        Source Of(Mesh m) { if (sources.TryGetValue(m, out var s)) return s; s = new Source { P = m.vertices, N = m.normals, T = m.tangents, C = m.colors32, U = m.uv, V = m.uv2, I = new int[m.subMeshCount][] }; for (int i = 0; i < s.I.Length; i++) s.I[i] = m.GetTriangles(i); return sources[m] = s; }
        // The vertices a part of a mesh uses, in the order it uses them. It is the same every time, so what was taken out can be put back.
        static int[] rank = new int[4096]; static readonly List<int> order = new();
        static int Order(int[] tris, int count) { if (rank.Length < count) rank = new int[count * 2]; for (int i = 0; i < count; i++) rank[i] = -1; order.Clear(); foreach (int i in tris) if (rank[i] < 0) { rank[i] = order.Count; order.Add(i); } return order.Count; }
        /// <summary>The triangles of one level. The points stay those of the mesh, only their number falls: of everything in one small cube the outermost corner is kept, and of each side, colour and piece of the picture on it the point nearest to that corner. So edges stay closed and nothing gets a foreign colour.</summary>
        static int[] Tris(Part p, Source s, int sub, int level, bool shadow)
        {
            float step = shadow ? ShadowStep : Steps[level]; var full = s.I[sub]; if (step <= 0 || shadow && p.Looks[sub].IsKeywordEnabled("_ALPHATEST_ON")) return full; var at = p.At; float scale = Mathf.Sqrt(Mathf.Max(((Vector3)at.GetColumn(0)).sqrMagnitude, ((Vector3)at.GetColumn(1)).sqrMagnitude, ((Vector3)at.GetColumn(2)).sqrMagnitude)); if (scale < 1e-5f) return full;
            step = Mathf.Round(step / scale * 1e5f) / 1e5f; if (step <= 0) return full; if (s.Less.TryGetValue((sub, step, shadow), out var known)) return known; int used = Order(full, s.P.Length); var mid = Vector3.zero; for (int i = 0; i < used; i++) mid += s.P[order[i]]; mid /= Mathf.Max(1, used); bool hn = s.N.Length > 0, hu = s.U.Length > 0, hc = s.C.Length > 0;
            corner.Clear(); near.Clear(); if (cube.Length < used) { cube = new Vector3Int[used * 2]; side = new (int, int, int, int)[used * 2]; } 
            for (int i = 0; i < used; i++)
            {
                int o = order[i]; var c = cube[i] = Vector3Int.FloorToInt(s.P[o] / step); if (!corner.TryGetValue(c, out int k) || (s.P[o] - mid).sqrMagnitude > (s.P[k] - mid).sqrMagnitude + 1e-9f) corner[c] = o;
                var n = hn ? s.N[o] : Vector3.up; int look = Mathf.RoundToInt(n.x) * 9 + Mathf.RoundToInt(n.y) * 3 + Mathf.RoundToInt(n.z); var u = hu && !shadow ? s.U[o] : default; var tint = hc && !shadow ? s.C[o] : default; side[i] = (look, Mathf.FloorToInt(u.x * 32), Mathf.FloorToInt(u.y * 32), tint.r | tint.g << 8 | tint.b << 16 | tint.a << 24);
            }
            for (int i = 0; i < used; i++) { int o = order[i]; var to = s.P[corner[cube[i]]]; var k = (cube[i], side[i]); if (!near.TryGetValue(k, out int was) || (s.P[o] - to).sqrMagnitude < (s.P[was] - to).sqrMagnitude) near[k] = o; }
            var less = new List<int>(full.Length / 2); once.Clear(); for (int i = 0; i < full.Length; i += 3) { int a = rank[full[i]], b = rank[full[i + 1]], c = rank[full[i + 2]]; if (cube[a] == cube[b] || cube[b] == cube[c] || cube[c] == cube[a]) continue; int x = near[(cube[a], side[a])], y = near[(cube[b], side[b])], z = near[(cube[c], side[c])]; if (!once.Add(x < y && x < z ? (x, y, z) : y < z ? (y, z, x) : (z, x, y))) continue; less.Add(x); less.Add(y); less.Add(z); }
            return s.Less[(sub, step, shadow)] = less.ToArray();
        }
        static Vector3Int[] cube = new Vector3Int[0]; static (int, int, int, int)[] side = new (int, int, int, int)[0]; static readonly Dictionary<Vector3Int, int> corner = new(); static readonly Dictionary<(Vector3Int, (int, int, int, int)), int> near = new(); static readonly HashSet<(int, int, int)> once = new();
        static void Indices(int[] tris, int at, bool turned, NativeArray<uint> to, int start) { for (int i = 0; i < tris.Length; i += 3) { to[start + i] = (uint)(at + rank[tris[i]]); to[start + i + 1] = (uint)(at + rank[tris[turned ? i + 2 : i + 1]]); to[start + i + 2] = (uint)(at + rank[tris[turned ? i + 1 : i + 2]]); } }
        void Fill(List<(Part p, int sub)> l, int from, int to, int vertices, int zone, Material look, int kind)
        {
            bool shadow = kind >= 4; int levels = shadow ? 1 : Steps.Length, indices = 0; var starts = new int[levels]; var counts = new int[levels]; for (int g = 0; g < levels; g++) { starts[g] = indices; for (int q = from; q < to; q++) { var (p, sub) = l[q]; counts[g] += Tris(p, Of(p.Mesh), sub, g, shadow).Length; if (shadow) sum[4] += Of(p.Mesh).I[sub].Length; } indices += counts[g]; sum[shadow ? 5 : g] += counts[g]; } if (indices == 0) return; var next = (int[])starts.Clone();
            var c = new Chunk { Zone = zone, Shadow = shadow }; var mesh = c.M = new Mesh { name = (shadow ? "shadows " : "") + look.name }; mesh.indexBufferTarget |= GraphicsBuffer.Target.CopyDestination; mesh.SetVertexBufferParams(vertices, shadow ? darkLayout : vertLayout); mesh.SetIndexBufferParams(indices, IndexFormat.UInt32);
            var vs = new NativeArray<Vert>(shadow ? 0 : vertices, Allocator.Temp, NativeArrayOptions.UninitializedMemory); var ds = new NativeArray<Dark>(shadow ? vertices : 0, Allocator.Temp, NativeArrayOptions.UninitializedMemory); var ix = new NativeArray<uint>(indices, Allocator.Temp, NativeArrayOptions.UninitializedMemory); int v = 0; Vector3 lo = Vector3.one * 1e9f, hi = -lo;
            for (int q = from; q < to; q++)
            {
                var (p, sub) = l[q]; var s = Of(p.Mesh); int used = Order(shadow ? Tris(p, s, sub, 0, true) : s.I[sub], s.P.Length); var at = p.At; var turn = at.inverse.transpose; bool turned = at.determinant < 0; c.Small = Mathf.Max(c.Small, p.Small); bool hn = s.N.Length > 0, ht = s.T.Length > 0, hc = s.C.Length > 0, hu = s.U.Length > 0, hv = s.V.Length > 0;
                for (int i = 0; i < used; i++)
                {
                    int o = order[i]; var pos = at.MultiplyPoint3x4(s.P[o]); lo = Vector3.Min(lo, pos); hi = Vector3.Max(hi, pos); var nr = hn ? turn.MultiplyVector(s.N[o]).normalized : Vector3.up; var fn = new Four(nr.x, nr.y, nr.z, 0); var u = hu ? s.U[o] : default; if (shadow) { ds[v + i] = new Dark { P = pos, N = fn, U = u }; continue; }
                    var tn = ht ? s.T[o] : new Vector4(1, 0, 0, 1); var td = at.MultiplyVector(tn).normalized; vs[v + i] = new Vert { P = pos, N = fn, T = new Four(td.x, td.y, td.z, turned ? -tn.w : tn.w), C = hc ? s.C[o] : new Color32(255, 255, 255, 255), U = u, V = hv ? s.V[o] : default };
                }
                var place = new Place { C = c, Sub = sub, Base = v, Start = new int[levels], Count = new int[levels] }; for (int g = 0; g < levels; g++) { var tris = Tris(p, s, sub, g, shadow); if (g > 0) Order(s.I[sub], s.P.Length); place.Start[g] = next[g]; place.Count[g] = tris.Length; Indices(tris, v, turned, ix, next[g]); next[g] += tris.Length; } p.In.Add(place); v += used;
            }
            const MeshUpdateFlags quiet = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers; if (shadow) mesh.SetVertexBufferData(ds, 0, 0, vertices, 0, quiet); else mesh.SetVertexBufferData(vs, 0, 0, vertices, 0, quiet); mesh.SetIndexBufferData(ix, 0, 0, indices, quiet); var box = c.Box = mesh.bounds = new Bounds((lo + hi) / 2, hi - lo); mesh.subMeshCount = 1; mesh.SetSubMesh(0, new SubMeshDescriptor(0, indices) { bounds = box, vertexCount = vertices }, quiet); if (levels > 1) { mesh.lodCount = levels; for (int g = 0; g < levels; g++) mesh.SetLod(0, g, new MeshLodRange { indexStart = (uint)starts[g], indexCount = (uint)counts[g] }, quiet); } mesh.UploadMeshData(true); vs.Dispose(); ds.Dispose(); ix.Dispose();
            var body = new GameObject(mesh.name) { layer = Lay.World }; body.transform.SetParent(root, false); body.AddComponent<MeshFilter>().sharedMesh = mesh; var r = c.R = body.AddComponent<MeshRenderer>(); r.sharedMaterial = look; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = l[from].p.R.reflectionProbeUsage; r.motionVectorGenerationMode = MotionVectorGenerationMode.Camera; r.shadowCastingMode = shadow ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.Off; if (levels > 1) r.forceMeshLod = 0; if (shadow) r.renderingLayerMask = 1u << 7; MaterialBank.SetZone(r, zone);
            chunks.Add(c); Vertices += vertices; Bytes += (long)vertices * (shadow ? 28 : 48) + indices * 4L;
        }

        // ------------------------------------------------------------------ what is seen
        /// <summary>The rooms that are seen, and of each only what lies behind the openings one sees it through. Small things that would be a few pixels high are left out, as they were one by one.</summary>
        /// <param name="holes">for each room the part of the picture it can appear in: left, bottom, right, top from -1 to 1. Null: all of it.</param>
        public void Show(RoomMask seen, Vector4[] holes, Camera c)
        {
            Matrix4x4 vp = default; Vector3 eye = default; float far = 0, fine = 0; if (c) { vp = c.projectionMatrix * c.worldToCameraMatrix; eye = c.transform.position; far = Mathf.Abs(c.projectionMatrix.m11) / (2 * .03f) * Mathf.Max(1, QualitySettings.lodBias); fine = Mathf.Abs(c.projectionMatrix.m11) * 430 * Mathf.Max(1, QualitySettings.lodBias); }
            foreach (var x in chunks)
            {
                bool off = !seen.Has(x.Zone); if (!off && c) { if (x.Small > 0) { float d = x.Small * far; off = x.Box.SqrDistance(eye) > d * d; } if (!off && !x.Shadow && holes != null && x.Zone < holes.Length && holes[x.Zone] is var h && (h.x > -1 || h.y > -1 || h.z < 1 || h.w < 1)) off = !RoomPortals.Overlaps(x.Box, h, vp); }
                if (x.R.forceRenderingOff != off) x.R.forceRenderingOff = off; if (off || x.Shadow || !c) continue;
                float away = x.Box.SqrDistance(eye); int level = 0; while (level + 1 < Steps.Length && Steps[level + 1] * fine is var d2 && away > d2 * d2) level++; if (level != x.Level) { x.Level = level; x.R.forceMeshLod = (short)level; }
            }
        }
        /// <summary>A part of the mall goes to sleep or wakes.</summary>
        public int Wake(int zone, bool on) { int n = 0; foreach (var x in chunks) if (x.Zone == zone) { x.R.enabled = on; n++; } return n; }
        /// <summary>The rooms the light of a lamp can reach through the openings that are free now.</summary>
        public void Reaches(int slot, RoomMask rooms) { uint bit = 1u << (FirstSlot + slot); foreach (var x in chunks) if (x.Shadow) { uint was = x.R.renderingLayerMask, now = rooms.Has(x.Zone) ? was | bit : was & ~bit; if (now != was) x.R.renderingLayerMask = now; } }

        // ------------------------------------------------------------------ what is touched
        /// <summary>Somebody has asked for this thing: from now on it is looked at in every frame.</summary>
        public void Ask(GameObject g) { if (g && things.TryGetValue(g.transform, out var t) && isAsked.Add(t)) asked.Add(t); }
        /// <summary>Whoever has been touched is drawn by himself. Things that nobody asked for by name have their turn too, a few in every frame.</summary>
        public void Look() { if (apart) return; for (int i = 0; i < asked.Count; i++) Check(asked[i], false); for (int i = 0; i < 24 && all.Count > 0; i++) { round = (round + 1) % all.Count; Check(all[round], false); } }
        /// <param name="back">what stands where it stood on the first evening goes back into the mesh</param>
        public void LookAll(bool back) { if (apart) return; foreach (var t in all) Check(t, back); if (back) { asked.Clear(); isAsked.Clear(); sources.Clear(); } }
        void Check(Thing t, bool back)
        {
            foreach (var p in t.Parts)
            {
                if (p.Out && !back) continue; bool same = Same(p); if (same != p.Out) continue; p.Out = !same; Released += same ? -1 : 1; foreach (var q in p.In) Write(p, q, same); if (!p.R) continue;
                if (same) { p.R.enabled = p.R.forceRenderingOff = true; mall.Renderers[p.Zone].Remove(p.R); } else { p.R.forceRenderingOff = !mall.Seen.Has(p.Zone); if (p.R.enabled) p.R.enabled = mall.Awake.Has(p.Zone); mall.Renderers[p.Zone].Add(p.R); }
            }
        }
        bool Same(Part p)
        {
            if (!p.R || !(p.R.enabled || p.Out && !mall.Awake.Has(p.Zone)) || !p.R.gameObject.activeInHierarchy || p.F.sharedMesh != p.Mesh || p.R.HasPropertyBlock() || p.R.transform.localToWorldMatrix != p.At) return false; p.R.GetSharedMaterials(seenLooks); if (seenLooks.Count != p.Looks.Length) return false; for (int i = 0; i < p.Looks.Length; i++) if (!ReferenceEquals(seenLooks[i], p.Looks[i])) return false; return true;
        }
        void Write(Part p, Place q, bool there)
        {
            var s = there ? Of(p.Mesh) : null; using var b = q.C.M.GetIndexBuffer();
            for (int g = 0; g < q.Count.Length; g++) { int n = q.Count[g]; if (n == 0) continue; var ix = new NativeArray<uint>(n, Allocator.Temp); if (there) { var tris = Tris(p, s, q.Sub, g, q.C.Shadow); Order(q.C.Shadow ? tris : s.I[q.Sub], s.P.Length); Indices(tris, q.Base, p.At.determinant < 0, ix, 0); } b.SetData(ix, 0, q.Start[g], n); ix.Dispose(); }
        }
        /// <summary>For comparing pictures: everything drawn by itself, as if nothing had been merged, and back.</summary>
        public void Apart(bool on)
        {
            root.gameObject.SetActive(!on); foreach (var t in all) foreach (var p in t.Parts) if (!p.Out && p.R) { if (on) { p.R.forceRenderingOff = !mall.Seen.Has(p.Zone); p.R.enabled = mall.Awake.Has(p.Zone); mall.Renderers[p.Zone].Add(p.R); } else { p.R.enabled = p.R.forceRenderingOff = true; mall.Renderers[p.Zone].Remove(p.R); } } apart = on;
        }
        bool apart;
        public void Dispose() { foreach (var c in chunks) if (c.M) Object.Destroy(c.M); foreach (var d in dark.Values) Object.Destroy(d); if (root) Object.Destroy(root.gameObject); }
    }
}
