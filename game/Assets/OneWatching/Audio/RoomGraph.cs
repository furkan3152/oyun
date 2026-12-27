using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Audio
{
    /// <summary>How a sound reaches the ear: through doorways, around corners, or as a dull thump through a wall. Pure geometry from layout.json; no physics.</summary>
    public sealed class RoomGraph
    {
        public sealed class Portal { public int A, B; public Vector3 Pos; public string Door, /** a hatch: open while its ladder hangs down */ Ladder; public float ClosedLoss, ClosedCut, Open = 1f; }
        public struct Path { /** Gain on top of distance roll-off. */ public float Gain; /** Low-pass in Hz. */ public float Cutoff; /** Where the sound seems to come from, at the travelled distance. */ public Vector3 Apparent; public float Distance; public bool SameRoom; }

        public readonly List<Portal> Portals = new(); readonly List<Layout.Room> rooms = new(); readonly Dictionary<string, int> index = new(); readonly List<int>[] byRoom;
        readonly float[] cost, dist, loss, cut; readonly int[] first; readonly bool[] done; Vector3 ear; int earRoom = -1;
        public const float OpenCut = 21000f; const float WallLoss = 23f, SlabLoss = 30f, WallCut = 420f, LossToMetres = 1.4f;

        public RoomGraph(Layout l)
        {
            foreach (var r in l.Rooms.Values) { index[r.Id] = rooms.Count; rooms.Add(r); }
            foreach (var d in l.Doors.Values)
            {
                var n = d.AlongX ? Vector3.forward : Vector3.right; var p = d.Pos + Vector3.up * 1f;
                int a = Room(l.RoomAt(p + n * .7f)), b = Room(l.RoomAt(p - n * .7f)); if (a < 0 || b < 0 || a == b) continue;
                (float loss, float cut) = d.Kind switch { "open" => (0f, OpenCut), "shutter" => (13f, 1500f), "glass" => (9f, 2600f), "wood" => (13f, 1100f), "lift" => (19f, 700f), "exit" => (20f, 600f), _ => (17f, 850f) };
                Portals.Add(new Portal { A = a, B = b, Pos = d.Pos + Vector3.up * Mathf.Min(1.6f, d.H * .6f), Door = d.Kind == "open" ? null : d.Id, ClosedLoss = loss, ClosedCut = cut });
            }
            for (int i = 0; i < rooms.Count; i++) for (int k = i + 1; k < rooms.Count; k++) { OpenBorder(l, i, k); Vertical(l, i, k); }
            foreach (var k in l.Links) if (k.Kind == "ladder") { var top = k.A.y > k.B.y ? k.A : k.B; var foot = k.A.y > k.B.y ? k.B : k.A; int a = Room(l.RoomAt(foot + Vector3.up * .5f)), b = Room(l.RoomAt(top + Vector3.up * .5f)); if (a >= 0 && b >= 0 && a != b) Portals.Add(new Portal { A = a, B = b, Pos = top + Vector3.down * .3f, Ladder = k.Id, ClosedLoss = 18f, ClosedCut = 700f, Open = l.Ladders.TryGetValue(k.Id, out bool up) && up ? 0f : 1f }); }
            byRoom = new List<int>[rooms.Count]; for (int i = 0; i < byRoom.Length; i++) byRoom[i] = new List<int>();
            for (int i = 0; i < Portals.Count; i++) { byRoom[Portals[i].A].Add(i); byRoom[Portals[i].B].Add(i); }
            int c = Portals.Count; cost = new float[c]; dist = new float[c]; loss = new float[c]; cut = new float[c]; first = new int[c]; done = new bool[c];
        }
        public int Room(string id) => id != null && index.TryGetValue(id, out var i) ? i : -1;
        public Layout.Room this[int i] => i < 0 ? null : rooms[i];
        public int RoomCount => rooms.Count;

        // Two service corridors that meet without a wall: probe the shared edge.
        void OpenBorder(Layout l, int i, int k)
        {
            var a = rooms[i]; var b = rooms[k]; if (Mathf.Abs(a.Y - b.Y) > .5f) return;
            bool x = Mathf.Abs(a.XZ.xMax - b.XZ.xMin) < .05f || Mathf.Abs(a.XZ.xMin - b.XZ.xMax) < .05f, z = Mathf.Abs(a.XZ.yMax - b.XZ.yMin) < .05f || Mathf.Abs(a.XZ.yMin - b.XZ.yMax) < .05f;
            if (!x && !z) return;
            float at = x ? (Mathf.Abs(a.XZ.xMax - b.XZ.xMin) < .05f ? a.XZ.xMax : a.XZ.xMin) : (Mathf.Abs(a.XZ.yMax - b.XZ.yMin) < .05f ? a.XZ.yMax : a.XZ.yMin);
            float lo = x ? Mathf.Max(a.XZ.yMin, b.XZ.yMin) : Mathf.Max(a.XZ.xMin, b.XZ.xMin), hi = x ? Mathf.Min(a.XZ.yMax, b.XZ.yMax) : Mathf.Min(a.XZ.xMax, b.XZ.xMax);
            if (hi - lo < 1f) return; float sum = 0; int n = 0;
            for (float t = lo + .5f; t < hi - .3f; t += .5f)
            {
                var p = x ? new Vector3(at, a.Y + 1.5f, t) : new Vector3(t, a.Y + 1.5f, at); bool wall = false;
                foreach (var w in l.Walls) if (Mathf.Abs(p.x - w.Center.x) <= w.Size.x / 2 + .02f && Mathf.Abs(p.y - w.Center.y) <= w.Size.y / 2 && Mathf.Abs(p.z - w.Center.z) <= w.Size.z / 2 + .02f) { wall = true; break; }
                if (!wall) foreach (var d in l.Doors.Values) if ((d.Pos - p).sqrMagnitude < d.W * d.W * .3f + 2.5f) { wall = true; break; }
                if (!wall) foreach (var g in l.Glass) if (Mathf.Abs(p.x - g.Center.x) <= g.Size.x / 2 + .1f && Mathf.Abs(p.z - g.Center.z) <= g.Size.z / 2 + .1f && Mathf.Abs(p.y - g.Center.y) <= g.Size.y / 2 + .5f) { wall = true; break; }
                if (!wall) { sum += t; n++; }
            }
            if (n < 2) return; float m = sum / n;
            Portals.Add(new Portal { A = i, B = k, Pos = x ? new Vector3(at, a.Y + 1.5f, m) : new Vector3(m, a.Y + 1.5f, at) });
        }
        // Stairs, escalators, the atrium opening, a shop without a ceiling, the pane of the roof.
        void Vertical(Layout l, int i, int k)
        {
            var lo = rooms[i]; var hi = rooms[k]; if (lo.Y > hi.Y) (lo, hi) = (hi, lo); if (hi.Y - lo.Y < 3f || hi.Y - lo.Y > 6f || !lo.XZ.Overlaps(hi.XZ)) return;
            bool stairs = lo.Style == "stairs" && hi.Style == "stairs"; Vector3 at = default; bool open = false, glass = false;
            if (stairs) { at = new Vector3(lo.XZ.center.x, hi.Y + .4f, lo.XZ.center.y); open = true; }
            foreach (var h in l.Holes)
            {
                if (Mathf.Abs(h.Center.y - hi.Y) > .5f) continue; var r = new Rect(h.Center.x - h.Size.x / 2, h.Center.z - h.Size.z / 2, h.Size.x, h.Size.z); float x0 = Mathf.Max(r.xMin, lo.XZ.xMin, hi.XZ.xMin), x1 = Mathf.Min(r.xMax, lo.XZ.xMax, hi.XZ.xMax), z0 = Mathf.Max(r.yMin, lo.XZ.yMin, hi.XZ.yMin), z1 = Mathf.Min(r.yMax, lo.XZ.yMax, hi.XZ.yMax); if (x1 - x0 < .5f || z1 - z0 < .5f) continue; var c = new Vector3((x0 + x1) / 2, h.Center.y, (z0 + z1) / 2);
                if (l.RoomAt(c + Vector3.up * .5f) != hi.Id || l.RoomAt(c + Vector3.down * 1.2f) != lo.Id) continue; if (h.Kind == "skylight" && l.OnWalkways(lo.Storey)) { Portals.Add(new Portal { A = i, B = k, Pos = c, ClosedLoss = 14f, ClosedCut = 1200f, Open = 0f }); continue; }
                bool g = h.Kind != null && h.Kind.Contains("glass"); if (open && g) continue; at = c; open = true; glass = g;
            }
            if (open) Portals.Add(new Portal { A = i, B = k, Pos = at, Door = glass ? "atrium_glass" : null, ClosedLoss = 12f, ClosedCut = 1300f, Open = glass ? 0f : 1f });
        }

        /// <summary>Shortest acoustic paths from the ear to every doorway. Call a few times per second.</summary>
        public void Solve(string room, Vector3 earPos)
        {
            ear = earPos; earRoom = Room(room); int n = Portals.Count;
            for (int i = 0; i < n; i++) { cost[i] = float.MaxValue; done[i] = false; }
            if (earRoom < 0) return;
            foreach (int i in byRoom[earRoom]) { float d = Vector3.Distance(ear, Portals[i].Pos); Through(i, d, 0f, OpenCut, i); }
            for (int step = 0; step < n; step++)
            {
                int b = -1; for (int i = 0; i < n; i++) if (!done[i] && cost[i] < float.MaxValue && (b < 0 || cost[i] < cost[b])) b = i;
                if (b < 0) break; done[b] = true; var p = Portals[b];
                for (int side = 0; side < 2; side++) foreach (int i in byRoom[side == 0 ? p.A : p.B]) if (!done[i]) Through(i, dist[b] + Vector3.Distance(p.Pos, Portals[i].Pos), loss[b], cut[b], first[b]);
            }
        }
        void Through(int i, float d, float l, float c, int f)
        {
            var p = Portals[i]; float shut = 1f - Mathf.Clamp01(p.Open); shut *= shut; // a gap lets most of the sound out
            l += 1.5f + p.ClosedLoss * shut; c = Mathf.Min(c, shut <= 0 ? c * .72f : Mathf.Lerp(c * .72f, p.ClosedCut, Mathf.Sqrt(shut)));
            float k = d + l * LossToMetres; if (k >= cost[i]) return; cost[i] = k; dist[i] = d; loss[i] = l; cut[i] = c; first[i] = f;
        }

        public Path Evaluate(int room, Vector3 p)
        {
            float straight = Vector3.Distance(ear, p);
            if (room < 0 || earRoom < 0 || room == earRoom) return new Path { Gain = 1, Cutoff = OpenCut, Apparent = p, Distance = straight, SameRoom = true };
            int best = -1; float bc = float.MaxValue; foreach (int i in byRoom[room]) if (cost[i] < float.MaxValue) { float c = cost[i] + Vector3.Distance(p, Portals[i].Pos); if (c < bc) { bc = c; best = i; } }
            float storeys = Mathf.Abs(rooms[room].Y - rooms[earRoom].Y) / 5f, wl = storeys > .5f ? SlabLoss * storeys : WallLoss + Mathf.Max(0, straight - 14f) * .8f;
            var wall = new Path { Gain = Db(-wl), Cutoff = WallCut, Apparent = p, Distance = straight };
            if (best < 0) return wall;
            float d = dist[best] + Vector3.Distance(p, Portals[best].Pos); if (straight + wl * LossToMetres < d + loss[best] * LossToMetres) return wall;
            var dir = Portals[first[best]].Pos - ear; float m = dir.magnitude; dir = m > .4f ? dir / m : (p - ear).normalized;
            return new Path { Gain = Db(-loss[best]), Cutoff = Mathf.Clamp(cut[best], 260f, OpenCut), Apparent = ear + dir * d, Distance = d };
        }
        public static float Db(float db) => Mathf.Pow(10f, db / 20f);
    }
}
