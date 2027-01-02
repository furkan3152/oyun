using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.World
{
    /// <summary>Rooms and the openings between them. Used for culling (what can this camera see) and as a simple route map.</summary>
    public sealed class RoomPortals
    {
        public sealed class Portal { public int A, B; public Vector3 P0, P1, P2, P3; /** null for windows and open borders */ public string Door; /** a ladder or a ride with the lift: a way, never a view */ public string Link; /** nothing can be seen through it now */ public bool Blocked; public bool Walkable; public Vector3 WalkA, WalkB; public float Cost; public Plane Plane; public Vector3 Mid => (P0 + P2) * .5f; public float Reach => (P2 - P0).magnitude * .5f; }
        readonly List<Layout.Room> rooms = new(); readonly Dictionary<string, int> index = new(); public readonly List<Portal> Portals = new(); List<int>[] byRoom;
        public int Count => rooms.Count; public Layout.Room this[int i] => rooms[i]; public int Index(string id) => id != null && index.TryGetValue(id, out int i) ? i : -1; public RoomMask All => RoomMask.First(rooms.Count);
        readonly Vector4[] clipA = new Vector4[12], clipB = new Vector4[12]; int budget; RoomMask visible; Vector3 eye; Matrix4x4 vp; Vector4[] holes; static readonly Vector4 whole = new(-1, -1, 1, 1);

        public RoomPortals(Layout l)
        {
            foreach (var r in l.Rooms.Values) { index[r.Id] = rooms.Count; rooms.Add(r); }
            foreach (var d in l.Doors.Values)
            {
                var n = d.AlongX ? Vector3.forward : Vector3.right; var at = d.Pos + Vector3.up; int a = Index(l.RoomAt(at + n * .6f)), b = Index(l.RoomAt(at - n * .6f)); if (a < 0 || b < 0 || a == b) continue;
                Wall(a, b, d.Pos, d.AlongX, d.W, 0, d.H, d.Id, true, d.Pos, d.Pos);
            }
            foreach (var g in l.Glass)
            {
                bool x = g.Size.x > g.Size.z; var n = x ? Vector3.forward : Vector3.right; int a = Index(l.RoomAt(g.Center + n * .6f)), b = Index(l.RoomAt(g.Center - n * .6f)); if (a < 0 || b < 0 || a == b) continue;
                Wall(a, b, new Vector3(g.Center.x, g.Center.y - g.Size.y / 2, g.Center.z), x, x ? g.Size.x : g.Size.z, 0, g.Size.y, null, false, default, default);
            }
            for (int i = 0; i < rooms.Count; i++) for (int k = i + 1; k < rooms.Count; k++) if (rooms[i].Storey == rooms[k].Storey && rooms[k].Inside != rooms[i].Id && rooms[i].Inside != rooms[k].Id) Border(l, i, k);
            foreach (var h in l.Holes) Hole(l, h);
            foreach (var k in l.Links) if (k.Kind is "ladder" or "lift") { int a = Index(l.RoomAt(k.A + Vector3.up * .5f)), b = Index(l.RoomAt(k.B + Vector3.up * .5f)); if (a >= 0 && b >= 0 && a != b) Portals.Add(new Portal { A = a, B = b, Link = k.Id, Walkable = true, WalkA = k.A, WalkB = k.B, Cost = k.Seconds * 2.5f }); }
            Rebuild();
        }
        void Rebuild() { byRoom = new List<int>[rooms.Count]; for (int i = 0; i < rooms.Count; i++) byRoom[i] = new(); for (int i = 0; i < Portals.Count; i++) { byRoom[Portals[i].A].Add(i); byRoom[Portals[i].B].Add(i); } }
        void Wall(int a, int b, Vector3 bottom, bool alongX, float w, float y0, float y1, string door, bool walk, Vector3 wa, Vector3 wb)
        {
            var u = (alongX ? Vector3.right : Vector3.forward) * (w / 2); Quad(a, b, bottom - u + Vector3.up * y0, bottom + u + Vector3.up * y0, bottom + u + Vector3.up * y1, bottom - u + Vector3.up * y1, door, walk, wa, wb, 0);
        }
        void Quad(int a, int b, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, string door, bool walk, Vector3 wa, Vector3 wb, float cost) => Portals.Add(new Portal { A = a, B = b, P0 = p0, P1 = p1, P2 = p2, P3 = p3, Door = door, Walkable = walk, WalkA = wa, WalkB = wb, Cost = cost, Plane = new Plane(p0, p1, p2) });
        // Rooms that meet without a wall.
        void Border(Layout l, int i, int k)
        {
            var a = rooms[i].XZ; var b = rooms[k].XZ; bool x = Mathf.Abs(a.xMax - b.xMin) < .05f || Mathf.Abs(a.xMin - b.xMax) < .05f, z = Mathf.Abs(a.yMax - b.yMin) < .05f || Mathf.Abs(a.yMin - b.yMax) < .05f; if (!x && !z) return;
            float at = x ? (Mathf.Abs(a.xMax - b.xMin) < .05f ? a.xMax : a.xMin) : (Mathf.Abs(a.yMax - b.yMin) < .05f ? a.yMax : a.yMin), lo = x ? Mathf.Max(a.yMin, b.yMin) : Mathf.Max(a.xMin, b.xMin), hi = x ? Mathf.Min(a.yMax, b.yMax) : Mathf.Min(a.xMax, b.xMax); if (hi - lo < 1) return;
            float y = rooms[i].Y, first = float.NaN, last = 0;
            for (float t = lo + .25f; t < hi; t += .5f)
            {
                var p = x ? new Vector3(at, y + 1.2f, t) : new Vector3(t, y + 1.2f, at); if (Inside(l.Walls, p, .03f) || Inside(l.Glass, p, .1f)) continue; bool door = false;
                foreach (var d in l.Doors.Values) if (Mathf.Abs(d.Pos.y - y) < 1 && (d.AlongX ? Mathf.Abs(d.Pos.z - p.z) < .2f && Mathf.Abs(d.Pos.x - p.x) <= d.W / 2 + .1f : Mathf.Abs(d.Pos.x - p.x) < .2f && Mathf.Abs(d.Pos.z - p.z) <= d.W / 2 + .1f)) { door = true; break; }
                if (door) continue; if (float.IsNaN(first)) first = t; last = t;
            }
            if (float.IsNaN(first) || last - first < .9f) return; float m = (first + last) / 2, w = last - first + .5f; var c = x ? new Vector3(at, y, m) : new Vector3(m, y, at); Wall(i, k, c, !x, w, 0, Mathf.Min(rooms[i].H, rooms[k].H), null, true, c, c);
        }
        static bool Inside(List<Layout.Box> l, Vector3 p, float e) { foreach (var b in l) if (Mathf.Abs(p.x - b.Center.x) <= b.Size.x / 2 + e && Mathf.Abs(p.z - b.Center.z) <= b.Size.z / 2 + e && Mathf.Abs(p.y - b.Center.y) <= b.Size.y / 2 + e) return true; return false; }
        // One opening for every pair of rooms that meet in the hole: the open ceiling of the furniture shop lies over two rooms.
        void Hole(Layout l, Layout.Box h)
        {
            string below = l.Below(h.Id)?.Id; for (int u = 0; u < rooms.Count; u++) if (rooms[u].Storey == h.Id && Solids.Common(rooms[u].XZ, Solids.RectOf(h), out var part))
                for (int d = 0; d < rooms.Count; d++) if (rooms[d].Storey == below && Solids.Common(rooms[d].XZ, part, out var r)) { var c = new Vector3(r.center.x, l.FloorY(h.Id), r.center.y); if (l.RoomAt(c + Vector3.up * .5f) == rooms[u].Id && l.RoomAt(c + Vector3.down * 1.2f) == rooms[d].Id) Hole(l, r, c.y, u, d); }
        }
        void Hole(Layout l, Rect r, float y, int up, int down)
        {
            Vector3 lo = default, hi = default; bool walk = false; foreach (var q in l.Ramps.Values) { var m = new Vector3(q.XZ.center.x, 0, q.XZ.center.y); if (!r.Contains(new Vector2(m.x, m.z)) && !r.Overlaps(q.XZ) || Mathf.Abs(Mathf.Max(q.YMin, q.YMax) - y) > .3f) continue; walk = true; Vector3 End(bool max) => q.AlongX ? new Vector3(max ? q.XZ.xMax + .6f : q.XZ.xMin - .6f, max ? q.YMax : q.YMin, q.XZ.center.y) : new Vector3(q.XZ.center.x, max ? q.YMax : q.YMin, max ? q.XZ.yMax + .6f : q.XZ.yMin - .6f); hi = End(q.YMax > q.YMin); lo = End(q.YMax <= q.YMin); break; }
            Quad(up, down, new Vector3(r.xMin, y, r.yMin), new Vector3(r.xMax, y, r.yMin), new Vector3(r.xMax, y, r.yMax), new Vector3(r.xMin, y, r.yMax), null, walk, hi, lo, 10);
        }

        /// <summary>The rooms a camera can see. room below 0 or a hopeless case returns everything.</summary>
        /// <param name="through">gets for every room the part of the picture it can appear in, around all openings one sees it through: left, bottom, right, top from -1 to 1</param>
        public RoomMask Visible(int room, Vector3 eyePos, Matrix4x4 viewProjection, Vector4[] through = null)
        {
            holes = through; if (holes != null) for (int i = 0; i < holes.Length; i++) holes[i] = room < 0 || i == room || i >= rooms.Count ? whole : new Vector4(9, 9, -9, -9); if (room < 0) return All; eye = eyePos; vp = viewProjection; budget = 1500; visible = RoomMask.Bit(room); Walk(room, visible, -1, -1, 1, 1, 0); if (budget > 0) return visible; if (holes != null) Array.Fill(holes, whole); return All;
        }
        void Walk(int room, RoomMask path, float x0, float y0, float x1, float y1, int depth)
        {
            if (depth > 9) return; var l = byRoom[room];
            for (int i = 0; i < l.Count; i++)
            {
                if (--budget <= 0) return; var p = Portals[l[i]]; if (p.Blocked || p.Link != null) continue; int to = p.A == room ? p.B : p.A; if (path.Has(to)) continue; float a = x0, b = y0, c = x1, d = y1;
                bool near = Mathf.Abs(p.Plane.GetDistanceToPoint(eye)) < .6f && (eye - p.Mid).magnitude < p.Reach + .8f; // standing in the doorway
                if (!near && !Clip(p, ref a, ref b, ref c, ref d)) continue; visible |= RoomMask.Bit(to); if (holes != null && to < holes.Length) { var h = holes[to]; holes[to] = new Vector4(Mathf.Min(h.x, a), Mathf.Min(h.y, b), Mathf.Max(h.z, c), Mathf.Max(h.w, d)); } Walk(to, path | RoomMask.Bit(to), a, b, c, d, depth + 1);
            }
        }
        bool Clip(Portal p, ref float x0, ref float y0, ref float x1, ref float y1)
        {
            const float near = .02f; clipA[0] = vp * new Vector4(p.P0.x, p.P0.y, p.P0.z, 1); clipA[1] = vp * new Vector4(p.P1.x, p.P1.y, p.P1.z, 1); clipA[2] = vp * new Vector4(p.P2.x, p.P2.y, p.P2.z, 1); clipA[3] = vp * new Vector4(p.P3.x, p.P3.y, p.P3.z, 1);
            int n = 0; for (int i = 0; i < 4; i++) { var a = clipA[i]; var b = clipA[(i + 1) & 3]; if (a.w >= near) clipB[n++] = a; if (a.w >= near != b.w >= near) clipB[n++] = Vector4.Lerp(a, b, (near - a.w) / (b.w - a.w)); }
            if (n == 0) return false; float mx = 9, my = 9, Mx = -9, My = -9; for (int i = 0; i < n; i++) { float x = clipB[i].x / clipB[i].w, y = clipB[i].y / clipB[i].w; mx = Mathf.Min(mx, x); my = Mathf.Min(my, y); Mx = Mathf.Max(Mx, x); My = Mathf.Max(My, y); }
            x0 = Mathf.Max(x0, mx - .02f); y0 = Mathf.Max(y0, my - .02f); x1 = Mathf.Min(x1, Mx + .02f); y1 = Mathf.Min(y1, My + .02f); return x1 > x0 && y1 > y0;
        }
        /// <summary>false when a box certainly lies outside a part of the picture. It is taken 30 cm larger: a frame stands out of its wall.</summary>
        public static bool Overlaps(Bounds b, Vector4 part, in Matrix4x4 vp)
        {
            var e = b.extents + Vector3.one * .3f; float x0 = 9, y0 = 9, x1 = -9, y1 = -9; for (int i = 0; i < 8; i++) { var q = vp * new Vector4(b.center.x + ((i & 1) == 0 ? -e.x : e.x), b.center.y + ((i & 2) == 0 ? -e.y : e.y), b.center.z + ((i & 4) == 0 ? -e.z : e.z), 1); if (q.w < .05f) return true; float x = q.x / q.w, y = q.y / q.w; x0 = Mathf.Min(x0, x); x1 = Mathf.Max(x1, x); y0 = Mathf.Min(y0, y); y1 = Mathf.Max(y1, y); } return x1 >= part.x && x0 <= part.z && y1 >= part.y && y0 <= part.w;
        }
        /// <summary>The rooms the light of a lamp can reach: what one would see from where it hangs. angle 0: it shines all round.</summary>
        public RoomMask Lit(int room, Vector3 at, Vector3 dir, float angle)
        {
            if (room < 0) return All; if (angle > 0 && angle < 120) return Visible(room, at, View(at, dir, angle + 2)); var m = RoomMask.None; foreach (var d in around) if (angle <= 0 || Vector3.Angle(d, dir) < angle * .5f + 55) m |= Visible(room, at, View(at, d, 91)); return m;
        }
        static readonly Vector3[] around = { Vector3.up, Vector3.down, Vector3.left, Vector3.right, Vector3.forward, Vector3.back };
        static Matrix4x4 View(Vector3 at, Vector3 dir, float angle) => Matrix4x4.Perspective(angle, 1, .05f, 100) * Matrix4x4.Scale(new Vector3(1, 1, -1)) * Matrix4x4.TRS(at, Quaternion.LookRotation(dir, Mathf.Abs(dir.y) > .95f ? Vector3.forward : Vector3.up), Vector3.one).inverse;
        /// <summary>Rooms next to a room, itself included.</summary>
        public RoomMask Neighbours(int room) { if (room < 0) return All; var m = RoomMask.Bit(room); foreach (int i in byRoom[room]) if (Portals[i].Link == null) m |= RoomMask.Bit(Portals[i].A == room ? Portals[i].B : Portals[i].A); return m; }

        /// <summary>Route through doorways, for the time before the NavMesh exists. canPass gets the id of a door, a ladder or a ride.</summary>
        public bool Route(int from, int to, Vector3 a, Vector3 b, Func<string, bool> canPass, List<Vector3> corners)
        {
            corners.Clear(); corners.Add(a); if (from < 0 || to < 0) return false; if (from == to) { corners.Add(b); return true; }
            int n = Portals.Count * 2; var cost = new float[n]; var prev = new int[n]; var done = new bool[n]; Array.Fill(cost, float.MaxValue); Array.Fill(prev, -1); // node = portal * 2 + (0: stands in A, 1: stands in B)
            Vector3 P(int node) => (node & 1) == 0 ? Portals[node >> 1].WalkA : Portals[node >> 1].WalkB; int Room(int node) => (node & 1) == 0 ? Portals[node >> 1].A : Portals[node >> 1].B;
            bool Ok(int i) => Portals[i].Walkable && (canPass == null || (Portals[i].Door ?? Portals[i].Link) is not { } way || canPass(way));
            foreach (int i in byRoom[from]) if (Ok(i)) cost[i * 2 + (Portals[i].A == from ? 0 : 1)] = (P(i * 2 + (Portals[i].A == from ? 0 : 1)) - a).magnitude;
            while (true)
            {
                int u = -1; for (int i = 0; i < n; i++) if (!done[i] && cost[i] < float.MaxValue && (u < 0 || cost[i] < cost[u])) u = i; if (u < 0) return false; done[u] = true;
                if (Room(u) == to) { var back = new List<Vector3>(); for (int v = u; v >= 0; v = prev[v]) if (back.Count == 0 || (back[^1] - P(v)).sqrMagnitude > .01f) back.Add(P(v)); for (int i = back.Count - 1; i >= 0; i--) corners.Add(back[i]); corners.Add(b); return true; }
                int w = u ^ 1; float c = cost[u] + (P(u) - P(w)).magnitude + Portals[u >> 1].Cost; if (c < cost[w]) { cost[w] = c; prev[w] = u; }
                foreach (int i in byRoom[Room(u)]) if (Ok(i) && i != u >> 1) { int x = i * 2 + (Portals[i].A == Room(u) ? 0 : 1); c = cost[u] + (P(u) - P(x)).magnitude; if (c < cost[x]) { cost[x] = c; prev[x] = u; } }
            }
        }
    }
}
