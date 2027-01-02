using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Chars
{
    public enum CrowdAct : byte { Stand, Walk, Phone, Film, Look, Point, Clap, Cheer, Laugh, Sit, SitClap, SitCheer, SitLaugh, Count }

    /// <summary>Walkable cells of one floor, with one distance field per destination. Built once per building.</summary>
    public sealed class CrowdFloor
    {
        public const float Cell = .5f; public readonly int W, H; public readonly float X0, Z0, Y; readonly bool[] free; readonly List<ushort[]> fields = new(); public readonly List<Vector3> Goals = new();
        public CrowdFloor(Rect area, float y) { X0 = area.xMin; Z0 = area.yMin; Y = y; W = Mathf.CeilToInt(area.width / Cell); H = Mathf.CeilToInt(area.height / Cell); free = new bool[W * H]; }
        Vector2 Center(int i) => new(X0 + (i % W + .5f) * Cell, Z0 + (i / W + .5f) * Cell);
        public void Open(Rect r, float margin = 0) { for (int i = 0; i < free.Length; i++) { var c = Center(i); if (c.x > r.xMin + margin && c.x < r.xMax - margin && c.y > r.yMin + margin && c.y < r.yMax - margin) free[i] = true; } }
        public void Block(Rect r, float margin) { for (int i = 0; i < free.Length; i++) { var c = Center(i); if (c.x > r.xMin - margin && c.x < r.xMax + margin && c.y > r.yMin - margin && c.y < r.yMax + margin) free[i] = false; } }
        public void Block(Vector3 p, float radius) { for (int i = 0; i < free.Length; i++) { var c = Center(i); float dx = c.x - p.x, dz = c.y - p.z; if (dx * dx + dz * dz < radius * radius) free[i] = false; } }
        int Index(Vector3 p) { int x = Mathf.FloorToInt((p.x - X0) / Cell), z = Mathf.FloorToInt((p.z - Z0) / Cell); return x < 0 || z < 0 || x >= W || z >= H ? -1 : z * W + x; }
        public bool Free(Vector3 p) { int i = Index(p); return i >= 0 && free[i]; }
        /// <summary>Adds a destination; false when nobody can stand there.</summary>
        public bool AddGoal(Vector3 p)
        {
            int start = -1; float best = 9f; for (int i = 0; i < free.Length; i++) if (free[i]) { var c = Center(i); float d = (c.x - p.x) * (c.x - p.x) + (c.y - p.z) * (c.y - p.z); if (d < best) { best = d; start = i; } } if (start < 0) return false;
            var f = new ushort[free.Length]; Array.Fill(f, ushort.MaxValue); var q = new Queue<int>(); f[start] = 0; q.Enqueue(start); while (q.Count > 0) { int i = q.Dequeue(); int x = i % W, z = i / W; for (int k = 0; k < 8; k++) { int nx = x + (k is 0 or 4 or 5 ? 1 : k is 1 or 6 or 7 ? -1 : 0), nz = z + (k is 2 or 4 or 6 ? 1 : k is 3 or 5 or 7 ? -1 : 0); if (nx < 0 || nz < 0 || nx >= W || nz >= H) continue; int n = nz * W + nx; if (!free[n] || k > 3 && (!free[z * W + nx] || !free[nz * W + x])) continue; int c = f[i] + (k > 3 ? 7 : 5); if (c < f[n]) { f[n] = (ushort)Math.Min(c, 65534); q.Enqueue(n); } } }
            var g = Center(start); Goals.Add(new Vector3(g.x, Y, g.y)); fields.Add(f); return true;
        }
        public bool Reaches(Vector3 p, int goal) { int i = Index(p); return i >= 0 && fields[goal][i] != ushort.MaxValue; }
        /// <summary>Direction to walk: down the field, averaged over the neighbours so nobody walks on a grid.</summary>
        public Vector3 Flow(Vector3 p, int goal)
        {
            var f = fields[goal]; int i = Index(p); if (i < 0 || f[i] == ushort.MaxValue) { int near = Nearest(p); if (near < 0) return Vector3.zero; var c = Center(near); return new Vector3(c.x - p.x, 0, c.y - p.z).normalized; }
            int x = i % W, z = i / W; Vector3 d = default; for (int dz = -2; dz <= 2; dz++) for (int dx = -2; dx <= 2; dx++) { int nx = x + dx, nz = z + dz; if (dx == 0 && dz == 0 || nx < 0 || nz < 0 || nx >= W || nz >= H) continue; int v = f[nz * W + nx]; if (v == ushort.MaxValue) { d -= new Vector3(dx, 0, dz) * (1.2f / (dx * dx + dz * dz)); continue; } d += new Vector3(dx, 0, dz) * ((f[i] - v) / (5f * (dx * dx + dz * dz))); } return d.sqrMagnitude < 1e-4f ? Vector3.zero : d.normalized;
        }
        int Nearest(Vector3 p) { int b = -1; float best = 1e9f; for (int i = 0; i < free.Length; i++) if (free[i]) { var c = Center(i); float d = (c.x - p.x) * (c.x - p.x) + (c.y - p.z) * (c.y - p.z); if (d < best) { best = d; b = i; } } return b; }
        public Vector3 Random(ref Rng r) { for (int k = 0; k < 400; k++) { int i = (int)(r.Value * free.Length); if (i < free.Length && free[i] && (fields.Count == 0 || fields[0][i] != ushort.MaxValue)) { var c = Center(i); return new Vector3(c.x, Y, c.y); } } return Goals.Count > 0 ? Goals[0] : default; }
    }

    /// <summary>Where the audience of 1996 sits: three risers in two blocks, facing the studio window.</summary>
    public static class Seats
    {
        public static List<Vector3> Studio(float floor = -5f)
        {
            var l = new List<Vector3>(); foreach (var (a, b) in new[] { (-10f, -2f), (2f, 7.4f) }) for (int i = 0; i < 3; i++) { float z0 = -15 + i * 1.05f, h = .22f * (i + 1) - .1f; int n = (int)((b - a - .6f) / .56f); for (int k = 0; k < n; k++) l.Add(new Vector3(a + .3f + (b - a - .6f) * (k + .5f) / n, floor + h + .07f, -(z0 + .64f))); } return l;
        }
    }

    public struct CrowdBody
    {
        public Vector3 Pos, Want; public float Yaw, Speed, Pace, Dwell, HeadYaw, HeadPitch, Clock, PrevClock, Blend, Seed, Hold, Late; public int Model, Goal; public CrowdAct Act, Prev, Next, Home; public bool Seated, Leaving, Gone, Still, Stares; public Vector3 LookAt; public float LookFor; /** who he came with: 1 + his place in the list, 0 = nobody */ public int Mate;
    }

    /// <summary>
    /// Everybody else. Shoppers walk between shops, stop, look at their phones; an audience sits and answers the show. Reactions run
    /// through the crowd as they do in life: from the near ones to the far ones, and nobody claps in time.
    /// </summary>
    public sealed class CrowdSim
    {
        public readonly CrowdBody[] Bodies; public int Count { get; private set; } readonly CrowdFloor floor; Rng rng; int kinds; float twinIn; public int Exit = -1; /** 0..1: how many of a seated audience keep clapping by themselves */ public float Applause; public Func<Vector3, bool> Hidden; float hush; int starer = -1;
        public static float RateOf(CrowdAct a) => a switch { CrowdAct.Clap or CrowdAct.SitClap => 2.3f, _ => 1f };
        public CrowdSim(int max, CrowdFloor floor, int seed) { Bodies = new CrowdBody[max]; this.floor = floor; rng = new Rng(seed); }

        public void Shoppers(int n, int models, int kids, bool leaving)
        {
            Count = Math.Min(n, Bodies.Length); for (int i = 0; i < Count; i++)
            {
                bool kid = kids > 0 && rng.Value < .10f; var b = new CrowdBody { Model = kid ? models + (int)(rng.Value * kids) % kids : (int)(rng.Value * models) % models, Pos = floor.Random(ref rng), Yaw = rng.Range(0, 360f), Pace = (kid ? 1.35f : rng.Range(.85f, 1.35f)) * (leaving ? .92f : 1f), Seed = rng.Value, Clock = rng.Range(0, 20f), Blend = 1, Leaving = leaving };
                b.Goal = leaving && Exit >= 0 ? Exit : (int)(rng.Value * floor.Goals.Count) % floor.Goals.Count; if (!leaving && rng.Value < .35f) { b.Dwell = rng.Range(1f, 14f); b.Act = b.Home = Idle(); } else b.Act = CrowdAct.Walk; Bodies[i] = b;
            }
            Mix(models, Apart);
        }
        /** metres: closer than this nobody stands beside somebody with the same face and the same pullover */ public const float Apart = 6f;
        /// <summary>Six grown-ups play everybody. Whoever has his double near him becomes the one whose own double is farthest away.</summary>
        void Mix(int models, float apart) { kinds = models; for (int round = 0; round < 6; round++) for (int i = 0; i < Count; i++) if (Bodies[i].Model < models && Twin(i, Bodies[i].Model) < apart) Bodies[i].Model = Rare(i); }
        float Twin(int self, int model) { float d = 1e9f; for (int k = 0; k < Count; k++) if (k != self && !Bodies[k].Gone && Bodies[k].Model == model) d = Mathf.Min(d, Qx.FlatDist(Bodies[k].Pos, Bodies[self].Pos)); return d; }
        int Rare(int self) { int best = Bodies[self].Model; float far = Twin(self, best); for (int m = 0; m < kinds; m++) { float d = Twin(self, m); if (d > far + .01f) { far = d; best = m; } } return best; }
        /// <summary>The last years of a mall: a few people who are in no hurry, half of them in twos, no child without a grown-up, and some who only sit. The seats come after the walkers.</summary>
        /// <param name="rest">places on benches: the feet, and where he faces</param><param name="sitting">how many of them are taken</param>
        public void Regulars(int n, int models, int kids, bool leaving, IReadOnlyList<(Vector3 pos, float yaw)> rest = null, int sitting = 0)
        {
            Shoppers(n, models, kids, leaving); Slow = leaving ? 1f : 1.7f; if (Count > 0 && Bodies[0].Model >= models) Bodies[0].Model %= models; int lead = 0, party = 1; /* two grown-ups and their children: more would need the same face twice */
            for (int i = 0; i < Count; i++)
            {
                ref var b = ref Bodies[i]; bool kid = b.Model >= models; b.Pace *= kid ? .85f : .78f; if (i == 0 || !kid && (rng.Value > .5f || party >= 2)) { if (!kid) { lead = i; party = 1; } continue; } if (!kid) party++; ref var m = ref Bodies[lead]; if (!kid && b.Model == m.Model) b.Model = (b.Model + 1) % models;
                float turn = rng.Range(0, 6.28f); var near = m.Pos + new Vector3(Mathf.Sin(turn), 0, Mathf.Cos(turn)) * .95f; b.Mate = lead + 1; b.Goal = m.Goal; b.Pace = m.Pace; b.Dwell = m.Dwell; b.Act = m.Act == CrowdAct.Walk ? CrowdAct.Walk : b.Home = CrowdAct.Stand; b.Pos = floor.Free(near) ? near : m.Pos; b.Yaw = m.Yaw;
            }
            for (int k = 0, left = rest?.Count ?? 0; k < sitting && left > 0 && Count < Bodies.Length; k++)
            {
                int at = -1; for (int t = 0; t < 12 && at < 0; t++) { int j = (int)(rng.Value * left) % left; bool taken = false; for (int i = n; i < Count; i++) taken |= Qx.FlatDist(Bodies[i].Pos, rest[j].pos) < .3f; if (!taken) at = j; } if (at < 0) break;
                Bodies[Count++] = new CrowdBody { Model = (int)(rng.Value * models) % models, Pos = rest[at].pos, Yaw = rest[at].yaw + rng.Range(-6f, 6f), Seated = true, Act = CrowdAct.Sit, Home = CrowdAct.Sit, Seed = rng.Value, Clock = rng.Range(0, 20f), Blend = 1 };
            }
            Mix(models, Apart);
        }
        /** how long they stand about, 1 = as in a busy mall */ public float Slow = 1f;
        public void Audience(IReadOnlyList<Vector3> seats, int models, float yaw, float full = .94f)
        {
            Count = 0; for (int i = 0; i < seats.Count && Count < Bodies.Length; i++) if (rng.Value < full) Bodies[Count++] = new CrowdBody { Model = (int)(rng.Value * models) % models, Pos = seats[i], Yaw = yaw + rng.Range(-4f, 4f), Seated = true, Act = CrowdAct.Sit, Home = CrowdAct.Sit, Seed = rng.Value, Clock = rng.Range(0, 20f), Blend = 1 };
            Mix(models, 1.5f);
        }
        CrowdAct Idle() { float v = rng.Value; return v < .42f ? CrowdAct.Phone : v < .55f ? CrowdAct.Film : CrowdAct.Stand; }

        static CrowdAct Seat(CrowdAct a) => a switch { CrowdAct.Clap => CrowdAct.SitClap, CrowdAct.Cheer => CrowdAct.SitCheer, CrowdAct.Laugh => CrowdAct.SitLaugh, _ => CrowdAct.Sit };
        void Do(ref CrowdBody b, CrowdAct act, float late, float hold) { if (b.Stares) return; b.Next = b.Seated ? Seat(act) : act; b.Late = Mathf.Max(.01f, late); b.Hold = hold; }
        public void React(string kind, Vector3? at, float strength)
        {
            strength = Mathf.Clamp01(strength); if (kind == "stare_one") { Stare(at ?? default); return; } if (kind == "hush") hush = 6f; if (kind == "freeze") starer = -1;
            for (int i = 0; i < Count; i++)
            {
                ref var b = ref Bodies[i]; if (b.Gone) continue; float d = at.HasValue ? Qx.FlatDist(b.Pos, at.Value) : 0, late = d * .055f + rng.Value * rng.Value * .9f; if (kind == "freeze") { b.Still = strength > 0 && (strength >= 1 || rng.Value < strength); continue; } if (rng.Value > strength || at.HasValue && d > 26f && !b.Seated) continue; b.Still = false;
                if (at.HasValue) { b.LookAt = at.Value + Vector3.up * 1.6f; b.LookFor = rng.Range(3f, 7f) + late; }
                switch (kind)
                {
                    case "clap": Do(ref b, CrowdAct.Clap, late, rng.Range(3.2f, 6.5f)); break; case "cheer": Do(ref b, rng.Value < .7f ? CrowdAct.Cheer : CrowdAct.Clap, late, rng.Range(2.4f, 5f)); break; case "laugh": Do(ref b, CrowdAct.Laugh, late, rng.Range(1.6f, 3.4f)); break; case "awe": Do(ref b, rng.Value < .45f ? CrowdAct.Film : CrowdAct.Look, late, rng.Range(4f, 8f)); break;
                    case "film": Do(ref b, CrowdAct.Film, late, rng.Range(6f, 12f)); break; case "point": Do(ref b, rng.Value < .4f ? CrowdAct.Point : CrowdAct.Look, late, rng.Range(2f, 4f)); break; case "look": if (!at.HasValue) b.LookFor = 0; break; case "hush": Do(ref b, b.Home, late * .4f, .1f); break;
                    case "leave": if (!b.Seated && Exit >= 0) { b.Leaving = true; b.Goal = Exit; b.Dwell = 0; } break;
                }
            }
        }
        /// <summary>One person in the front row looks at you. She does not stop clapping.</summary>
        void Stare(Vector3 who)
        {
            if (starer < 0) { float best = 1e9f; for (int i = 0; i < Count; i++) { if (Bodies[i].Gone) continue; float d = Qx.FlatDist(Bodies[i].Pos, who) + (Bodies[i].Seated ? Bodies[i].Pos.y * 8f : 0) + (Bodies[i].Seed < .25f ? 0 : 1.5f); if (d < best) { best = d; starer = i; } } } if (starer < 0) return;
            ref var b = ref Bodies[starer]; b.Stares = false; Do(ref b, CrowdAct.Clap, .01f, 1e6f); b.Stares = true; b.LookAt = who; b.LookFor = 1e6f;
        }
        public int Starer => starer; public void Unstare() { if (starer < 0) return; Bodies[starer].Stares = false; Bodies[starer].Hold = .1f; Bodies[starer].LookFor = 0; starer = -1; }

        void Set(ref CrowdBody b, CrowdAct a) { if (b.Act == a) return; b.Prev = b.Act; b.PrevClock = b.Clock; b.Act = a; b.Blend = 0; if (a != CrowdAct.Walk) b.Clock = b.Seed * 20f; }

        public void Tick(float dt, Vector3 player, bool hasPlayer)
        {
            if (dt <= 0) return; hush = Mathf.Max(0, hush - dt);
            // they walk, so doubles meet again; one of the two becomes somebody else as soon as nobody looks
            if (floor != null && Hidden != null && (twinIn -= dt) <= 0) { twinIn = .5f; for (int i = 0; i < Count; i++) if (!Bodies[i].Gone && i != starer && Bodies[i].Model < kinds && Twin(i, Bodies[i].Model) < Apart) { int m = Rare(i); if (Twin(i, m) > Twin(i, Bodies[i].Model) + 1.5f && Hidden(Bodies[i].Pos)) Bodies[i].Model = m; } }
            for (int i = 0; i < Count; i++)
            {
                ref var b = ref Bodies[i]; if (b.Gone || b.Still) continue; b.Blend = Mathf.Min(1, b.Blend + dt / .32f); float rate = RateOf(b.Act) * Mathf.Lerp(.86f, 1.16f, b.Seed); b.PrevClock += dt; if (b.Late > 0) { b.Late -= dt; if (b.Late <= 0) Set(ref b, b.Next); } else if (b.Hold > 0) { b.Hold -= dt; if (b.Hold <= 0 && !b.Stares) Set(ref b, b.Seated || b.Dwell > 0 ? b.Home : CrowdAct.Walk); }
                if (b.Seated && Applause > 0 && hush <= 0 && b.Hold <= 0 && b.Late <= 0 && !b.Stares && rng.Value < Applause * dt * 1.4f) Do(ref b, CrowdAct.Clap, .01f, rng.Range(4f, 11f));
                bool busy = b.Hold > 0 && b.Late <= 0 && !b.Seated; if (!b.Seated) Walk(ref b, i, dt, player, hasPlayer, busy); b.Clock += b.Act == CrowdAct.Walk ? b.Speed * dt : dt * rate;
                Head(ref b, dt, player, hasPlayer);
            }
        }
        void Walk(ref CrowdBody b, int self, float dt, Vector3 player, bool hasPlayer, bool busy)
        {
            Vector3 push = default; for (int k = 0; k < Count; k++) { if (k == self || Bodies[k].Gone) continue; var d = b.Pos - Bodies[k].Pos; d.y = 0; float m = d.sqrMagnitude; if (m < 1e-6f) continue; if (m < 9f && b.Dwell <= 0 && Bodies[k].Model == b.Model) { float r = Mathf.Sqrt(m); push += d / r * (3f - r) * .3f; /* round his double in a wide arc */ } if (m > 1.1f) continue; m = Mathf.Sqrt(m); push += d / m * (1.05f - m); }
            if (hasPlayer) { var d = b.Pos - player; d.y = 0; float m = d.magnitude; if (m < 1.5f && m > 1e-4f && Mathf.Abs(player.y - b.Pos.y) < 2f) { push += d / m * (1.5f - m) * 2.2f + new Vector3(d.z, 0, -d.x) / m * (b.Seed < .5f ? .5f : -.5f); if (m < 1.1f && b.LookFor <= 0) { b.LookAt = player + Vector3.up * 1.6f; b.LookFor = 1.6f; } } }
            if (b.Mate > 0)
            {
                ref var m = ref Bodies[b.Mate - 1]; var d = m.Pos - b.Pos; d.y = 0; float far = d.magnitude; if (m.Gone) b.Mate = 0; else { b.Goal = m.Goal; if (m.Dwell > 0) { if (b.Dwell <= 0 && far < 1.7f) { b.Dwell = m.Dwell; b.Home = CrowdAct.Stand; Set(ref b, b.Home); } } else if (b.Dwell > 0 && far > 2.2f) b.Dwell = Mathf.Min(b.Dwell, .01f); if (far > 1.4f && b.Dwell <= 0) push += d / far * Mathf.Min(.8f, (far - 1.4f) * .6f); }
            }
            Vector3 want = default; if (b.Dwell > 0) { b.Dwell -= dt; if (b.Dwell <= 0) { b.Goal = Other(b.Goal, self); Set(ref b, CrowdAct.Walk); } want = push.magnitude > .35f ? push * .5f : default; }
            else if (!busy) { want = floor.Flow(b.Pos, b.Goal) * b.Pace + push * 1.1f; if (Qx.FlatDist(b.Pos, floor.Goals[b.Goal]) < 1.1f + b.Seed * 1.3f) Arrive(ref b); }
            want = Vector3.ClampMagnitude(want, 1.6f); b.Want = Vector3.Lerp(b.Want, want, Qx.K(4f, dt)); var to = b.Pos + b.Want * dt; if (!floor.Free(to)) { var x = new Vector3(to.x, to.y, b.Pos.z); var z = new Vector3(b.Pos.x, to.y, to.z); to = floor.Free(x) ? x : floor.Free(z) ? z : floor.Free(b.Pos) ? b.Pos : b.Pos + floor.Flow(b.Pos, b.Goal) * (.8f * dt); }
            float sp = Qx.FlatDist(to, b.Pos) / dt; b.Pos = to; b.Speed = Mathf.Lerp(b.Speed, sp, Qx.K(8f, dt)); if (b.Speed > .25f) b.Yaw = Qx.Turn(b.Yaw, Qx.YawOf(b.Want), 220f * dt); else if (b.LookFor > 0 && busy) b.Yaw = Qx.Turn(b.Yaw, Qx.YawOf(b.LookAt - b.Pos), 120f * dt);
            if (b.Dwell <= 0 && !busy) { if (b.Speed < .12f && b.Act == CrowdAct.Walk) Set(ref b, CrowdAct.Stand); else if (b.Speed > .3f && b.Act != CrowdAct.Walk && b.Late <= 0) Set(ref b, CrowdAct.Walk); }
        }
        int Other(int g, int self) { if (floor.Goals.Count < 2) return g; int n; for (int t = 0; ; t++) { do n = (int)(rng.Value * floor.Goals.Count) % floor.Goals.Count; while (n == g || n == Exit && floor.Goals.Count > 2); bool twin = false; int there = 0; if (t < 8) for (int k = 0; k < Count; k++) { if (k == self || Bodies[k].Gone || Bodies[k].Seated || Bodies[k].Goal != n) continue; there++; twin |= Bodies[k].Model == Bodies[self].Model; } if (!twin && there < 5) return n; /* no double there, and no cluster: six faces do not go round */ } }
        void Arrive(ref CrowdBody b)
        {
            if (b.Leaving) { if (Hidden == null || Hidden(b.Pos)) b.Gone = true; else { b.Dwell = 1.5f; b.Home = CrowdAct.Phone; Set(ref b, b.Home); b.Goal = Exit; } return; } b.Dwell = rng.Range(3f, 16f) * Slow; b.Home = Idle(); Set(ref b, b.Home);
        }
        void Head(ref CrowdBody b, float dt, Vector3 player, bool hasPlayer)
        {
            float yaw = 0, pitch = 0; if (b.LookFor > 0) { b.LookFor -= dt; if (b.Stares && hasPlayer) b.LookAt = player + Vector3.up * 1.6f; var d = b.LookAt - (b.Pos + Vector3.up * (b.Seated ? 1.15f : 1.6f)); yaw = Qx.Delta(b.Yaw, Qx.YawOf(d)); if (Mathf.Abs(yaw) > 118f && !b.Stares) yaw = 0; else pitch = Mathf.Clamp(-Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg, -30, 30); yaw = Mathf.Clamp(yaw, b.Stares ? -88 : -72, b.Stares ? 88 : 72); } else if (b.Act is CrowdAct.Walk or CrowdAct.Stand or CrowdAct.Sit) yaw = Mathf.Sin(b.Clock * .5f + b.Seed * 40f) * (b.Seated ? 7f : 16f);
            float k = Qx.K(b.Stares ? 1.4f : 5f, dt); b.HeadYaw = Mathf.Lerp(b.HeadYaw, yaw, k); b.HeadPitch = Mathf.Lerp(b.HeadPitch, pitch, k);
        }
    }

    /// <summary>One recorded loop inside the skeleton texture.</summary>
    public struct CrowdClip
    {
        public int Start, Count; /** seconds of the loop, or metres for a walk */ public float Length; public bool PingPong;
        /// <summary>Two neighbouring rows and the blend between them.</summary>
        public void At(float clock, out int a, out int b, out float t)
        {
            float f; if (PingPong) { int n = Math.Max(1, Count - 1); f = Mathf.PingPong(clock / Length * n, n); a = Math.Min((int)f, Count - 1); b = Math.Min(a + 1, Count - 1); } else { f = Mathf.Repeat(clock / Length, 1f) * Count; a = Math.Min((int)f, Count - 1); b = (a + 1) % Count; } t = f - (int)f; a += Start; b += Start;
        }
    }

    /// <summary>Cheap distant versions of a mesh: vertices that share a small cube, a patch of texture and a bone become one.</summary>
    public static class Decimate
    {
        public static void Cluster(IReadOnlyList<Vector3> v, IReadOnlyList<Vector2> uv, IReadOnlyList<int> bone, IReadOnlyList<int> tris, float cell, List<int> outVerts, List<int> outTris)
        {
            var map = new Dictionary<(int, int, int, int, int, int), int>(); var to = new int[v.Count]; Array.Fill(to, -1); outVerts.Clear(); outTris.Clear();
            int Of(int i) { if (to[i] >= 0) return to[i]; var p = v[i]; var k = (Mathf.FloorToInt(p.x / cell), Mathf.FloorToInt(p.y / cell), Mathf.FloorToInt(p.z / cell), Mathf.FloorToInt(uv[i].x * 10f), Mathf.FloorToInt(uv[i].y * 10f), bone[i]); if (!map.TryGetValue(k, out int n)) { map[k] = n = outVerts.Count; outVerts.Add(i); } return to[i] = n; }
            for (int t = 0; t + 2 < tris.Count; t += 3) { int a = Of(tris[t]), b = Of(tris[t + 1]), c = Of(tris[t + 2]); if (a == b || b == c || a == c) continue; outTris.Add(a); outTris.Add(b); outTris.Add(c); }
        }
    }
}
