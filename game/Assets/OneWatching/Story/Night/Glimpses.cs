using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    /// <summary>He at an edge; a figure of the clothes shop; a toy that has turned.</summary>
    public enum GlimpseKind { He, Figure, Toy }
    /// <summary>How one ended. Looked: straight at it. Corner: only from the corner of the eye. Unseen: not at all. Broken: a scene, a voice or a hunt came first.</summary>
    public enum GlimpseEnd { None, Looked, Corner, Unseen, Broken }

    /// <summary>One place where something may look at him in secret (docs/tasarim/18-glimpses.md). World coordinates: x east, y up, z north.</summary>
    public sealed class GlimpsePlace
    {
        public string Id, Slot; /** short id */ public string Beat; public GlimpseKind Kind; /** seconds of the beat in which it may begin */ public float From = GlimpseBook.Start, Until = 90f;
        /** where he stands, and the rooms from which it is meant to be seen */ public string Room, Seen; public string Storey = "G";
        /** the middle of the edge he holds (the walls of the plan reach half their thickness into an opening), the way he faces, how far behind the edge he stands */ public Vector2 Edge, Face; public float Back = .66f; /** the edge is at his left hand: what hides him is on his right */ public bool Left; /** under a door of 2.1 m */ public bool Low;
        /** a door that has to stand like this, in metres */ public string Door; public float Gap; /** the leaf swings away from him, because the player has pushed it open from this side; then he holds the frame, not the leaf */ public bool Pushed; /** how it stands when he was not noticed: shut, or a hand further open */ public float Leaves;
        /** metres between the player and him */ public float Near = 7f, Far = 28f; /** he is not in front of the player when it begins */ public bool Behind;
        /** the habit it is made for */ public Habit? For; public int Sign = 1; /** made for the second night */ public bool Second;
        /** the thing that turns, or the pose of the figure */ public string Thing, Pose; /** what he leaves there, once in a night */ public string Gift; /** what she writes when he has not seen it after three seconds */ public string Line;
        /** how far before the edge the front of the wall is, where a glove leaves its mark; below 0: none */ public float Smear = -1f;
        public float Side => Left ? 1f : -1f; public Vector2 Right => new(Face.y, -Face.x); /** unity yaw */ public float Yaw => Mathf.Atan2(Face.x, Face.y) * Mathf.Rad2Deg;
        /// <summary>Where his feet are. The edge is three centimetres beside his middle.</summary>
        public Vector2 Root => Kind == GlimpseKind.He ? Edge + Right * (Side * .03f) - Face * Back : Edge;
        /// <summary>A point beside him: lat metres behind what hides him, fwd metres towards the edge.</summary>
        public Vector2 Beside(float lat, float fwd = 0f) => Root + Right * (Side * lat) + Face * fwd;
        Vector3 P(float floor, float lat, float fwd, float h) { var q = Beside(lat, fwd); return new Vector3(q.x, floor + h, q.y); }
        /// <summary>His face as it looks round the edge. Low: he bends his knees.</summary>
        public Vector3 Eyes(float floor) => Kind == GlimpseKind.He ? P(floor, -.12f, .10f, Low ? 1.84f : 2.33f) : new Vector3(Edge.x, floor + (Kind == GlimpseKind.Figure ? 1.66f : .8f), Edge.y);
        /// <summary>What of him is seen when he shows himself: eye, cheek, fingers.</summary>
        public IEnumerable<Vector3> Shown(float floor) { yield return Eyes(floor); if (Kind != GlimpseKind.He) yield break; yield return P(floor, -.10f, .12f, Low ? 1.72f : 2.18f); yield return P(floor, -.09f, Back + .02f, Low ? 1.6f : 2.0f); }
        /// <summary>The whole of him while he is behind the wall. Nobody may see any of these when it begins and when it ends.</summary>
        public IEnumerable<Vector3> Hidden(float floor)
        {
            if (Kind != GlimpseKind.He) { yield return Eyes(floor); yield break; }
            float top = Low ? 1.95f : 2.45f; for (int i = 0; i < 4; i++) for (int a = 0; a < 4; a++) { float h = Mathf.Lerp(.4f, top, i / 3f), r = i == 3 ? .24f : .34f; yield return P(floor, Hide + (a == 0 ? -r : a == 1 ? r : 0f), a == 2 ? -r : a == 3 ? r : 0f, h); }
        }
        /// <summary>How far behind the wall he waits. The same as in the body (PeekyActor).</summary>
        public const float Hide = .75f, Show = .12f;
    }

    /// <summary>The places, in the order of the night. A slot is one glimpse; which of its places it takes is the business of his habits and of the number of the night.</summary>
    public static class GlimpsePlaces
    {
        static Vector2 V(float x, float z) => new(x, z);
        public static readonly IReadOnlyList<GlimpsePlace> All = new[]
        {
            // 1. The first can be denied: far, in half light, and a cardboard one of him stands right beside it.
            new GlimpsePlace { Id = "hall_east", Smear = .12f, Slot = "first", Beat = "c2.05", Until = 45f, Room = "entrance", Seen = "concourse_g", Edge = V(3.88f, -12f), Face = V(0, 1), Left = true, Near = 14f, Line = "glimpse_chat_01" },
            new GlimpsePlace { Id = "hall_west", Smear = .12f, Slot = "first", Beat = "c2.05", Until = 45f, Room = "entrance", Seen = "concourse_g", Edge = V(-3.88f, -12f), Face = V(0, 1), Near = 14f },
            new GlimpsePlace { Id = "stairs_ground", Slot = "first", Beat = "c2.05", Until = 60f, Room = "stairs_g", Seen = "concourse_g", Door = "d_stairs_g", Gap = .55f, Edge = V(-31.604f, 4.725f), Face = V(1, 0), Back = .62f, Near = 9f, Second = true },
            // 2. It has gone back to its coats, as the scene says. It looks over them.
            new GlimpsePlace { Id = "coats", Slot = "coats", Beat = "c2.06", Until = 70f, Kind = GlimpseKind.Figure, Room = "bellamys", Seen = "concourse_g", Edge = V(-13.4f, 16.4f), Face = V(0, -1), Pose = "head_turn", Near = 5f, Far = 12f },
            new GlimpsePlace { Id = "coats_phone", Slot = "coats", Beat = "c2.06", Until = 70f, Kind = GlimpseKind.Figure, Room = "bellamys", Seen = "concourse_g", Edge = V(-12.6f, 16.4f), Face = V(0, -1), Pose = "copy_film", Near = 5f, Far = 12f, Second = true },
            // 3. The way down. For somebody who looks at every door: where he has just come from. For the others: above him, from the landing.
            new GlimpsePlace { Id = "starlite", Smear = .12f, Slot = "stairs", Beat = "c2.10", Storey = "F", Room = "cinema_foyer", Seen = "concourse_f", Edge = V(-22.88f, 12f), Face = V(0, -1), Left = true, Behind = true, For = Habit.LOOK },
            new GlimpsePlace { Id = "landing", Slot = "stairs", Beat = "c2.10", Until = 150f, Storey = "F", Room = "stairs_f", Seen = "stairs_g stairs_b", Door = "d_stairs_f", Gap = 1.59f, Edge = V(-31.8f, -7.705f), Face = V(0, 1), Back = .62f, Left = true, Low = true },
            // 4. The corridor under the mall runs round the chapel. For somebody who runs: the corner he runs towards. For somebody who looks: the one he has just turned.
            new GlimpsePlace { Id = "ring_ahead", Smear = .12f, Slot = "ring", Beat = "c3.21", Until = 120f, Storey = "B", Room = "svc_w", Seen = "svc_s", Edge = V(-7f, -7.12f), Face = V(1, 0), For = Habit.HIDE, Sign = -1, Gift = "coffee_cup" },
            new GlimpsePlace { Id = "ring_behind", Smear = .12f, Slot = "ring", Beat = "c3.21", Until = 150f, Storey = "B", Room = "svc_e", Seen = "svc_s", Edge = V(7f, -7.12f), Face = V(-1, 0), Left = true, Behind = true, For = Habit.LOOK, Gift = "coffee_cup", Line = "glimpse_chat_02" },
            // 5. Between the shelves, after the tape.
            new GlimpsePlace { Id = "shelf_end", Slot = "shelves", Beat = "c3.04", Until = 240f, Storey = "B", Room = "archive", Seen = "archive", Edge = V(-12.73f, -13.81f), Face = V(-.933f, -.361f), Back = .6f, Left = true, Low = true, Gift = "folded_stack" },
            new GlimpsePlace { Id = "shelf_gap", Slot = "shelves", Beat = "c3.04", Until = 240f, Storey = "B", Room = "archive", Seen = "archive", Edge = V(-29.5f, -7.71f), Face = V(.99f, -.14f), Back = .6f, Low = true, Second = true, Gift = "folded_stack" },
            // 6. The only bright door of the street. When the shutter comes down again he is upstairs and holds the button: this is before.
            new GlimpsePlace { Id = "washrooms_west", Smear = 0f, Slot = "washrooms", Beat = "c4.01", Until = 40f, Room = "restrooms", Seen = "concourse_g", Edge = V(11.32f, -11.88f), Face = V(0, 1), Back = .62f, Gift = "pretzel" },
            new GlimpsePlace { Id = "washrooms_east", Smear = 0f, Slot = "washrooms", Beat = "c4.01", Until = 40f, Room = "restrooms", Seen = "concourse_g", Edge = V(12.68f, -11.88f), Face = V(0, 1), Back = .62f, Left = true, Second = true, Gift = "pretzel" },
            // 7. A plush in the window that follows him with its whole body.
            new GlimpsePlace { Id = "plush", Slot = "window", Beat = "c4.08", Until = 90f, Kind = GlimpseKind.Toy, Room = "toy_kingdom", Seen = "concourse_g", Edge = V(-3.5f, 12.95f), Face = V(0, -1), Thing = "toy_kingdom_peeky_plush_big_1", Near = 4f, Far = 15f },
            // 8. His own door, behind the player, while the player looks at how he lives. The leaf swings the way the player pushed it.
            new GlimpsePlace { Id = "own_frame", Slot = "own_door", Beat = "c4.23", Until = 60f, Room = "concourse_g", Seen = "ew_street", Door = "d_ew_site", Gap = 1f, Pushed = true, Leaves = 1.14f, Edge = V(31f, -.38f), Face = V(1, 0), Left = true, Low = true, Far = 20f, Behind = true },
            new GlimpsePlace { Id = "own_door", Slot = "own_door", Beat = "c4.23", Until = 60f, Room = "concourse_g", Seen = "ew_street", Door = "d_ew_site", Gap = 1f, Leaves = 1.14f, Edge = V(30.134f, 0f), Face = V(1, 0), Back = .62f, Low = true, Far = 20f, Behind = true },
            new GlimpsePlace { Id = "portraits", Slot = "own_door", Beat = "c4.23", Until = 60f, Room = "ew_portrait", Seen = "ew_street ew_court", Edge = V(50.88f, 13.9f), Face = V(-.459f, -.888f), Back = .6f, Left = true, Low = true, Far = 21f, Second = true },
        };
        /// <summary>The places of a beat, the best one first: one for a habit he has, then those for everybody, then those for other habits; better there than nowhere. In the second night the ones that were made for it, then the others, and last the one the first night would have taken.</summary>
        public static List<GlimpsePlace> For(string beat, bool second, Func<Habit, int> on)
        {
            var l = new List<GlimpsePlace>(); foreach (var p in All) if (p.Beat == beat) l.Add(p); if (l.Count < 2) return l;
            int Rank(GlimpsePlace p) => (p.Second ? 4 : 0) + (p.For is not { } h ? 1 : on != null && on(h) == p.Sign ? 0 : 2); var at = new Dictionary<GlimpsePlace, int>(); for (int i = 0; i < l.Count; i++) at[l[i]] = i + 10 * Rank(l[i]);
            l.Sort((a, b) => at[a].CompareTo(at[b])); if (!second) return l; var made = l.FindAll(p => p.Second); var top = l[0]; l.RemoveAll(p => p.Second || p == top); made.AddRange(l); made.Add(top); return made;
        }

        /// <summary>The places that may be tried at this second of the beat. The best one has the first two thirds of its time for itself: without that, the one he passes first would always win and his habits would choose nothing. A place that is not there (or whose door would not stand right) keeps nobody waiting.</summary>
        public static List<GlimpsePlace> Open(string beat, bool second, Func<Habit, int> on, float seconds, Func<GlimpsePlace, bool> there)
        {
            var l = For(beat, second, on); if (there != null) l.RemoveAll(p => !there(p)); if (l.Count < 2) return l; float alone = Mathf.Lerp(GlimpseBook.Start, l[0].Until, 2f / 3f); if (seconds < alone) l.RemoveRange(1, l.Count - 1); return l;
        }

        /// <summary>Is there really such a place in this mall: his rooms, his door, a free floor, a wall to hide behind and air in front of the edge. False in a mall that is built differently, and then nothing happens there.</summary>
        public static bool Fits(Layout l, GlimpsePlace p, out string why)
        {
            why = null; bool No(string w, out string y) { y = w; return false; } if (l == null || !l.Storeys.ContainsKey(p.Storey)) return No("no storey " + p.Storey, out why); float y0 = l.FloorY(p.Storey);
            if (!l.Rooms.ContainsKey(p.Room)) return No("no room " + p.Room, out why); bool any = false; foreach (var r in p.Seen.Split(' ')) any |= l.Rooms.ContainsKey(r); if (!any) return No("no room " + p.Seen, out why);
            Vector3 At(Vector2 q, float h) => new(q.x, y0 + h, q.y); foreach (float lat in p.Kind == GlimpseKind.He ? new[] { GlimpsePlace.Show, GlimpsePlace.Hide } : new[] { 0f }) { if (l.RoomAt(At(p.Beside(lat), .5f)) != p.Room) return No("stands in " + l.RoomAt(At(p.Beside(lat), .5f)), out why); if (p.Kind != GlimpseKind.Toy && Stands(l, At(p.Beside(lat), 0f), .26f) is { } thing) return No("stands in " + thing, out why); }
            if (p.Kind == GlimpseKind.Toy) { foreach (var t in l.Props) if (t.Id == p.Thing && Mathf.Abs(t.Pos.x - p.Edge.x) < .5f && Mathf.Abs(t.Pos.z - p.Edge.y) < .5f) return true; return No("no " + p.Thing, out why); }
            if (p.Kind == GlimpseKind.Figure) return true;
            if (p.Door != null)
            {
                if (!l.Doors.TryGetValue(l.Real(p.Door), out var d)) return No("no door " + p.Door, out why); if (d.Kind is not ("wood" or "metal")) return No($"{p.Door} is no door with a leaf", out why);
                if (Mathf.Abs(d.Pos.y - y0) > .1f || (V(d.Pos.x, d.Pos.z) - p.Edge).magnitude > 1.6f) return No(p.Door + " is somewhere else", out why); if (!p.Pushed) { foreach (var e in LeafEdges(d, p.Gap, false)) if ((e - p.Edge).magnitude < .06f) return true; return No($"the leaf of {p.Door} is not at the edge", out why); }
            }
            foreach (float h in p.Low ? new[] { .5f, 1.4f, 1.9f } : new[] { .5f, 1.6f, 2.3f }) { if (Solid(l, At(p.Edge + p.Right * (p.Side * .12f), h), 0f) == null) return No("nothing to hide behind", out why); if (Solid(l, At(p.Edge - p.Right * (p.Side * .14f), h), 0f) is { } wall) return No("the edge is inside " + wall, out why); }
            return true;
        }
        /// <summary>The free edges of the leaves of a door that stands gap metres open, as World/WorldDoor.cs hangs them: the leaves swing south, or west. pushed: somebody has opened it from that side, then they swing the other way.</summary>
        public static IEnumerable<Vector2> LeafEdges(Layout.DoorDef d, float gap, bool pushed)
        {
            bool two = d.W > 1.5f; float w = d.W, lw = two ? w / 2 : w, a = two ? Mathf.Acos(1f - gap / w) : 2f * Mathf.Asin(gap / (2f * w)); Vector2 along = d.AlongX ? V(1, 0) : V(0, -1), swing = (d.AlongX ? V(0, -1) : V(-1, 0)) * (pushed ? -1f : 1f), c = V(d.Pos.x, d.Pos.z);
            for (int i = 0; i < (two ? 2 : 1); i++) { float s = i == 0 ? 1f : -1f; yield return c + along * (s * (-w / 2 + lw * Mathf.Cos(a))) + swing * (lw * Mathf.Sin(a)); }
        }
        /// <summary>What is higher than a knee within r metres of where he stands.</summary>
        static string Stands(Layout l, Vector3 feet, float r) { foreach (float h in new[] { .7f, 1.3f, 1.8f }) if (Solid(l, feet + Vector3.up * h, r) is { } s) return s; return null; }
        /// <summary>The wall, block, pillar or thing at a point, or null. A poster is not a thing.</summary>
        public static string Solid(Layout l, Vector3 p, float r)
        {
            foreach (var b in l.Walls) if (In(b.Center, b.Size, 0f, p, r)) return "a wall"; foreach (var b in l.Blocks) if (In(b.Center, b.Size, 0f, p, r)) return b.Id; foreach (var g in l.Glass) if (In(g.Center, g.Size, 0f, p, r)) return g.Id;
            foreach (var c in l.Pillars) if (p.y > c.Foot.y && p.y < c.Foot.y + c.H && new Vector2(p.x - c.Foot.x, p.z - c.Foot.z).magnitude < c.Radius + r) return "a pillar";
            foreach (var t in l.Props) if (Mathf.Abs(t.Pos.x - p.x) < 4f && Mathf.Abs(t.Pos.z - p.z) < 4f && (Mathf.Min(t.Size.x, t.Size.z) > .08f || t.Size.y > 1.4f) && Mathf.Max(t.Size.x, t.Size.y, t.Size.z) > .25f && In(t.Pos + Vector3.up * (t.Size.y / 2), t.Size, t.Yaw, p, r)) return t.Id; return null;
        }
        static bool In(Vector3 c, Vector3 size, float yaw, Vector3 p, float r)
        {
            var d = p - c; if (Mathf.Abs(d.y) > size.y / 2) return false; if (yaw != 0f) { float a = yaw * Mathf.Deg2Rad, s = Mathf.Sin(a), k = Mathf.Cos(a); d = new Vector3(d.x * k - d.z * s, d.y, d.x * s + d.z * k); }
            float x = Mathf.Max(0f, Mathf.Abs(d.x) - size.x / 2), z = Mathf.Max(0f, Mathf.Abs(d.z) - size.z / 2); return x * x + z * z <= r * r;
        }
    }

    /// <summary>Everything that decides whether one may begin now. Filled from the game by GlimpseShow, by hand in the tests.</summary>
    public struct GlimpseMoment
    {
        /** story, one player, no speedrun */ public bool Plays; /** seconds of the night and of the beat */ public float Now, Beat; /** somebody speaks, on the phone too */ public bool Speech; /** a tape, a scene without control, a held camera */ public bool Scene; /** a task needs his hands: a minigame, something he carries or holds on to, a pose, a film */ public bool Hands;
        public bool Reads, Hides, Hunt; /** somebody else has him: he is anywhere but nowhere */ public bool Taken;
        public bool Free => Plays && !Speech && !Scene && !Hands && !Reads && !Hides && !Hunt;
    }

    /// <summary>What the night remembers of them: which were used, when he was last seen anywhere, when the last hunt ended. It lives in the flags of the run, so a checkpoint brings it back; that one was used stays true even after a death.</summary>
    public sealed class GlimpseBook
    {
        /** never within three minutes after a scene showed him */ public const float Rest = 180f; /** between two of them */ public const float Apart = 150f; /** quiet after a hunt */ public const float AfterHunt = 90f; /** no surprise right after a checkpoint */ public const float Start = 8f; /** in a whole night */ public const int Most = 8;
        const string Key = "glimpse."; readonly Func<string, float> get; readonly Action<string, float> set; readonly Action<string> keep; float seen = -1f, hunt = -1f, told = -1f;
        /// <param name="get">a number of the run, 0 when it was never written</param> <param name="keep">this flag survives a death</param>
        public GlimpseBook(Func<string, float> get, Action<string, float> set, Action<string> keep = null) { this.get = get; this.set = set; this.keep = keep; }
        /// <summary>A save was read, or a new night began.</summary>
        public void Reload() { seen = hunt = told = -1f; }
        float Read(string k, float now) { float v = get(Key + k); return v > now ? now : v; }
        /// <summary>Every frame: he is about, or somebody hunts.</summary>
        public void Note(float now, bool he, bool hunts)
        {
            if (seen < 0f || seen > now) seen = Read("seen", now); if (hunt < 0f || hunt > now) hunt = Read("hunt", now); if (he) seen = now; if (hunts) hunt = now;
            if ((he || hunts) && (now - told >= 1f || told > now)) { told = now; if (he) set(Key + "seen", now); if (hunts) set(Key + "hunt", now); }
        }
        public GlimpseEnd Of(string slot) => (GlimpseEnd)(int)get(Key + slot); public bool Used(string slot) => get(Key + slot) > 0f;
        public int Count { get { int n = 0; var seen = new HashSet<string>(StringComparer.Ordinal); foreach (var p in GlimpsePlaces.All) if (seen.Add(p.Slot) && Used(p.Slot)) n++; return n; } }
        /// <summary>It has begun: whatever comes now, this slot is used.</summary>
        public void Begin(string slot, float now) { Write(slot, (float)GlimpseEnd.Broken); Write("last", now); }
        public void End(string slot, GlimpseEnd how, float now) { Write(slot, (float)how); Write("last", now); }
        public bool Given => get(Key + "gift") > 0f; public void Give() => Write("gift", 1f);
        void Write(string k, float v) { set(Key + k, v); keep?.Invoke(Key + k); }
        /// <summary>May this one begin now? why: what forbids it.</summary>
        public bool May(GlimpsePlace p, in GlimpseMoment m, out string why)
        {
            why = !m.Plays ? "not in this mode" : Used(p.Slot) ? "used" : Count >= Most ? "enough" : m.Beat < Mathf.Max(p.From, Start) || m.Beat > p.Until ? "not now in the beat" : m.Speech ? "speech" : m.Scene ? "scene" : m.Hands ? "hands" : m.Reads ? "reads" : m.Hides ? "hides" : m.Hunt ? "hunt" : null; if (why != null) return false;
            float last = Read("last", m.Now); if (last > 0f && m.Now - last < Apart) why = "too soon after the last"; if (p.Kind != GlimpseKind.He || why != null) return why == null; // a figure and a plush are nobody
            float s = Mathf.Max(Read("seen", m.Now), Mathf.Min(seen, m.Now)), h = Mathf.Max(Read("hunt", m.Now), Mathf.Min(hunt, m.Now)); if (m.Taken) why = "he is somewhere"; else if (s > 0f && m.Now - s < Rest) why = "seen too lately"; else if (h > 0f && m.Now - h < AfterHunt) why = "hunted too lately"; return why == null;
        }
    }

    /// <summary>One glimpse of him while it lasts. He comes, he stays, he draws back, and it is the player's eye that decides when.</summary>
    public sealed class GlimpseAct
    {
        public enum Phase { Comes, Stays, Draws, Gone }
        /** fingers, half a face */ public const float ComesFor = 2.4f; /** the face first, the fingers last */ public const float DrawsFor = 2.8f; /** looked at straight for this long, he goes */ public const float Straight = .5f; public const float StraightAngle = 9f, CornerAngle = 36f; /** nobody comes closer than this */ public const float Near = 6.5f, NearRunning = 11f;
        public Phase Now { get; private set; } public float Seconds { get; private set; } /** in this phase */ public float T { get; private set; } public float Looked { get; private set; } public float Corner { get; private set; } readonly float stay; float straight;
        /// <summary>The only thing the difficulty changes.</summary>
        public static float Stay(Difficulty d) => d switch { Difficulty.Viewer => 8f, Difficulty.Lost => 5f, _ => 6.5f };
        public GlimpseAct(float stay) => this.stay = stay;
        public GlimpseEnd End => broken ? GlimpseEnd.Broken : Looked >= Straight ? GlimpseEnd.Looked : Corner > .4f ? GlimpseEnd.Corner : GlimpseEnd.Unseen; bool broken; void Go(Phase p) { Now = p; T = 0f; }
        /// <param name="angle">between his gaze and the face</param> <param name="sees">the face is in the picture and nothing stands before it</param> <param name="stop">somebody speaks, a hunt begins, he reads: go, but as quietly as always</param>
        public Phase Tick(float dt, float angle, bool sees, float metres, bool running, bool stop)
        {
            if (Now == Phase.Gone || dt <= 0f) return Now; Seconds += dt; T += dt; bool on = sees && angle <= StraightAngle; straight = on ? straight + dt : Mathf.Max(0f, straight - dt * 2f);
            if (Now != Phase.Draws) { if (on) Looked = Mathf.Max(Looked, straight); else if (sees && angle <= CornerAngle) Corner += dt; }
            if (Now == Phase.Comes && T >= ComesFor) Go(Phase.Stays); if (Now == Phase.Draws) { if (T >= DrawsFor) Go(Phase.Gone); return Now; }
            if (stop) { broken = Looked < Straight && Corner <= .4f; Go(Phase.Draws); } else if (straight >= Straight || metres < (running ? NearRunning : Near) || Now == Phase.Stays && T >= stay * (Corner > .4f ? 1.6f : 1f)) Go(Phase.Draws); return Now;
        }
    }

    /// <summary>A figure or a toy does it the other way round: it never moves while he looks. It is there, and when he has looked away it is not.</summary>
    public sealed class GlimpseStill
    {
        public float Looked { get; private set; } public float Seconds { get; private set; } float away; public const float Away = .7f, Longest = 40f; public GlimpseEnd End => Looked >= GlimpseAct.Straight ? GlimpseEnd.Looked : glanced ? GlimpseEnd.Corner : GlimpseEnd.Unseen; bool glanced;
        /// <summary>True when it may be put away now: nobody sees it.</summary>
        public bool Tick(float dt, float angle, bool sees, bool stop)
        {
            if (dt <= 0f) return false; Seconds += dt; if (sees) { away = 0f; if (angle <= 14f) Looked += dt; else if (angle <= GlimpseAct.CornerAngle) glanced = true; return false; }
            away += dt; return away >= Away && (stop || Looked >= GlimpseAct.Straight || Seconds >= Longest);
        }
    }
}
