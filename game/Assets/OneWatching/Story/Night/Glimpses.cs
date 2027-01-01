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
        public string Id, Slot; /** short id */ public string Beat; public GlimpseKind Kind; /** seconds of the beat in which it may begin */ public float From = 1.5f, Until = 90f;
        /** where he stands, and the rooms from which it is meant to be seen */ public string Room, Seen; public string Storey = "G";
        /** the middle of the edge he holds (the walls of the plan reach half their thickness into an opening), the way he faces, how far behind the edge he stands */ public Vector2 Edge, Face; public float Back = .66f; /** the edge is at his left hand: what hides him is on his right */ public bool Left; /** under a door of 2.1 m */ public bool Low;
        /** a door that has to stand like this, in metres */ public string Door; public float Gap; /** the leaf swings away from him, because the player has pushed it open from this side; then he holds the frame, not the leaf */ public bool Pushed; /** how it stands when he was not noticed: shut, or a hand further open */ public float Leaves;
        /** metres between the player and him */ public float Near = 7f, Far = 28f; /** he is not in front of the player when it begins */ public bool Behind; /** he stands there before the player can see the place: whoever comes round the corner is being looked at already. When the player sees it all the time he comes as everywhere */ public bool There; /** he is behind a shop window */ public bool Glass; /** the door gives him away: it creaks once when he has come */ public bool Creak;
        /** the habit it is made for */ public Habit? For; public int Sign = 1; /** made for the second night */ public bool Second; /** it lies on a way from which the best place cannot be seen at all: whoever takes that way need not wait for the other */ public bool Aside; /** seconds since he was last seen. Shorter only where the way itself is short and what comes next needs him to have been there */ public float Rest = GlimpseBook.Rest;
        /** the thing of which there is suddenly a second one, or the pose of the figure */ public string Thing, Pose; /** what he leaves there, once in a night */ public string Gift; /** what she writes when he has not seen it after three seconds */ public string Line;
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
        public IEnumerable<Vector3> Hidden(float floor) => Body(floor, Hide);
        /// <summary>The whole of him, lat metres behind the edge.</summary>
        public IEnumerable<Vector3> Body(float floor, float lat)
        {
            if (Kind != GlimpseKind.He) { yield return Eyes(floor); yield break; }
            float top = Low ? 1.95f : 2.45f; for (int i = 0; i < 4; i++) for (int a = 0; a < 4; a++) { float h = Mathf.Lerp(.4f, top, i / 3f), r = i == 3 ? .24f : .34f; yield return P(floor, lat + (a == 0 ? -r : a == 1 ? r : 0f), a == 2 ? -r : a == 3 ? r : 0f, h); }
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
            // 1. The first can be denied: far, in half light, a door that stands ajar. It is the way he walks, and he is looked at before he knows it.
            // At first the corner of the closed stand at the west end: it lies before him for the whole way along the shops, the stairs door behind it only for the last two steps.
            new GlimpsePlace { Id = "stand_corner", Slot = "first", Beat = "c2.05", Until = 60f, Room = "concourse_g", Seen = "concourse_g", Edge = V(-25f, 2.5f), Face = V(.957f, .29f), Back = .75f, Left = true, Near = 9f },
            new GlimpsePlace { Id = "stand_low", Slot = "first", Beat = "c2.05", Until = 60f, Room = "concourse_g", Seen = "concourse_g", Edge = V(-25f, 2.5f), Face = V(.957f, .29f), Back = .75f, Left = true, Low = true, Near = 9f, Second = true },
            // Most go from the toys straight through the wall into Bellamy's and never see the street. Then it is the opening of the fitting rooms, at the end of that way: where they have to go in next. He stands there before they push the door open.
            new GlimpsePlace { Id = "fitting_edge", Slot = "first", Beat = "c2.05", Until = 60f, Room = "fitting", Seen = "toy_kingdom bellamys", Edge = V(-24f, 21.68f), Face = V(1, 0), Back = .75f, Near = 9f, There = true, Aside = true },
            new GlimpsePlace { Id = "fitting_low", Slot = "first", Beat = "c2.05", Until = 60f, Room = "fitting", Seen = "toy_kingdom bellamys", Edge = V(-24f, 21.68f), Face = V(1, 0), Back = .75f, Low = true, Near = 9f, There = true, Aside = true, Second = true },
            new GlimpsePlace { Id = "stairs_ground", Slot = "first", Beat = "c2.05", Until = 60f, Room = "stairs_g", Seen = "concourse_g", Door = "d_stairs_g", Gap = .55f, Edge = V(-31.604f, 4.725f), Face = V(1, 0), Back = .62f, Near = 9f, There = true },
            new GlimpsePlace { Id = "stairs_wide", Slot = "first", Beat = "c2.05", Until = 60f, Room = "stairs_g", Seen = "concourse_g", Door = "d_stairs_g", Gap = .85f, Edge = V(-31.707f, 4.575f), Face = V(1, 0), Back = .62f, Left = true, Near = 9f, There = true, Second = true },
            // 2. The window he lit himself, seen from the toilets, straight ahead. One of them stands in it and looks this way. When he has looked away it does not.
            new GlimpsePlace { Id = "coats", Slot = "coats", Beat = "c2.07", From = 0f, Until = 40f, Kind = GlimpseKind.Figure, Room = "bellamys", Seen = "concourse_g restrooms", Edge = V(-15.5f, 14f), Face = V(.75f, -.66f), Pose = "head_turn", Near = 14f, Far = 42f },
            new GlimpsePlace { Id = "coats_film", Slot = "coats", Beat = "c2.07", From = 0f, Until = 40f, Kind = GlimpseKind.Figure, Room = "bellamys", Seen = "concourse_g restrooms", Edge = V(-14.3f, 14.1f), Face = V(.75f, -.66f), Pose = "copy_film", Near = 14f, Far = 42f, Second = true },
            // 3. The corridor under the mall runs round the chapel. The corner he walks towards; for somebody who looks at everything, the one he has just turned.
            new GlimpsePlace { Id = "ring_ahead", Smear = .12f, Slot = "ring", Beat = "c3.21", Until = 120f, Storey = "B", Room = "svc_w", Seen = "svc_e svc_s", Edge = V(-7f, -7.12f), Face = V(1, 0), Near = 9f, There = true, For = Habit.HIDE, Sign = -1, Gift = "coffee_cup" },
            new GlimpsePlace { Id = "ring_behind", Smear = .12f, Slot = "ring", Beat = "c3.21", Until = 150f, Storey = "B", Room = "svc_e", Seen = "svc_s", Edge = V(7f, -7.12f), Face = V(-1, 0), Left = true, Behind = true, For = Habit.LOOK, Gift = "coffee_cup", Line = "glimpse_chat_02" },
            // 4. Behind the glass of the TV shop, across the whole hall, behind his back. When the shutter comes down again he is upstairs and holds the button: this is before. Next he goes into that shop.
            // From the lift to the front doors it is ten seconds, and whoever walks them does not turn round. So first the corner by the toilets, straight ahead when the lift opens; the window for whoever stays longer. Two minutes ago he was behind the screens: here one minute has to do.
            new GlimpsePlace { Id = "wc_corner", Slot = "glass", Beat = "c4.01", From = .3f, Until = 40f, Rest = 60f, Room = "restrooms", Seen = "concourse_g", Edge = V(11.32f, -11.88f), Face = V(-.19f, .98f), Back = .6f, Near = 7.5f, Far = 26f, There = true },
            new GlimpsePlace { Id = "wc_low", Slot = "glass", Beat = "c4.01", From = .3f, Until = 40f, Rest = 60f, Room = "restrooms", Seen = "concourse_g", Edge = V(11.32f, -11.88f), Face = V(-.19f, .98f), Back = .6f, Low = true, Near = 7.5f, Far = 26f, There = true, Second = true },
            new GlimpsePlace { Id = "volt_glass", Slot = "glass", Beat = "c4.01", Until = 40f, Rest = 60f, Room = "volthouse", Seen = "concourse_g entrance", Edge = V(17.88f, 12f), Face = V(0, -1), Far = 26f, Behind = true, Glass = true, Gift = "pretzel", Line = "glimpse_chat_01" },
            new GlimpsePlace { Id = "volt_low", Slot = "glass", Beat = "c4.01", Until = 40f, Rest = 60f, Room = "volthouse", Seen = "concourse_g entrance", Edge = V(17.88f, 12f), Face = V(0, -1), Low = true, Far = 26f, Behind = true, Glass = true, Second = true, Gift = "pretzel", Line = "glimpse_chat_01" },
            // 5. The big plush of the left window. There was never a second one.
            new GlimpsePlace { Id = "plush", Slot = "plush", Beat = "c4.02", From = 0f, Until = 60f, Kind = GlimpseKind.Toy, Room = "toy_kingdom", Seen = "concourse_g entrance", Edge = V(8.7f, 13.35f), Face = V(0, -1), Thing = "toy_kingdom_peeky_plush_big_1", Near = 5f, Far = 42f },
            new GlimpsePlace { Id = "plush_outside", Slot = "plush", Beat = "c4.02", From = 0f, Until = 60f, Kind = GlimpseKind.Toy, Room = "concourse_g", Seen = "concourse_g entrance", Edge = V(9f, 11.3f), Face = V(0, -1), Thing = "toy_kingdom_peeky_plush_big_1", Near = 5f, Far = 42f, Second = true },
            // 6. (Over before 80 s: then a scene of this beat asks whether he is free.) His own door, behind the player, while the player looks at how he lives. The leaf swings the way the player pushed it. In a second night he is at home already.
            new GlimpsePlace { Id = "own_frame", Slot = "own_door", Beat = "c4.23", Until = 50f, Room = "concourse_g", Seen = "ew_street", Door = "d_ew_site", Gap = 1f, Pushed = true, Leaves = 1.14f, Edge = V(31f, -.38f), Face = V(1, 0), Left = true, Low = true, Far = 20f, Behind = true, Creak = true },
            new GlimpsePlace { Id = "own_door", Slot = "own_door", Beat = "c4.23", Until = 50f, Room = "concourse_g", Seen = "ew_street", Door = "d_ew_site", Gap = 1f, Leaves = 1.14f, Edge = V(30.134f, 0f), Face = V(1, 0), Back = .62f, Low = true, Far = 20f, Behind = true, Creak = true },
            new GlimpsePlace { Id = "court_corner", Smear = .12f, Slot = "own_door", Beat = "c4.23", Until = 50f, Room = "ew_court", Seen = "concourse_g ew_street", Edge = V(47f, -3.88f), Face = V(-1, 0), Near = 9f, Far = 27f, There = true, Second = true },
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
            var l = For(beat, second, on); if (there != null) l.RemoveAll(p => !there(p)); if (l.Count < 2) return l; float alone = Mathf.Lerp(l[0].From, l[0].Until, 2f / 3f); if (seconds < alone) { var top = l[0]; l.RemoveAll(p => p != top && !(p.Aside && p.Second == top.Second)); } return l;
        }

        /// <summary>Is there really such a place in this mall: his rooms, his door, a free floor, a wall to hide behind and air in front of the edge. False in a mall that is built differently, and then nothing happens there.</summary>
        public static bool Fits(Layout l, GlimpsePlace p, out string why)
        {
            why = null; bool No(string w, out string y) { y = w; return false; } if (l == null || !l.Storeys.ContainsKey(p.Storey)) return No("no storey " + p.Storey, out why); float y0 = l.FloorY(p.Storey);
            if (!l.Rooms.ContainsKey(p.Room)) return No("no room " + p.Room, out why); bool any = false; foreach (var r in p.Seen.Split(' ')) any |= l.Rooms.ContainsKey(r); if (!any) return No("no room " + p.Seen, out why);
            Vector3 At(Vector2 q, float h) => new(q.x, y0 + h, q.y); foreach (float lat in p.Kind == GlimpseKind.He ? new[] { GlimpsePlace.Show, GlimpsePlace.Hide } : new[] { 0f }) { if (l.RoomAt(At(p.Beside(lat), .5f)) != p.Room) return No("stands in " + l.RoomAt(At(p.Beside(lat), .5f)), out why); if ((p.Kind == GlimpseKind.Toy ? Stands(l, At(p.Edge, 0f), .4f, .2f, .5f, .8f) : Stands(l, At(p.Beside(lat), 0f), .26f, .7f, 1.3f, 1.8f)) is { } thing) return No("stands in " + thing, out why); }
            if (p.Kind == GlimpseKind.Toy) { foreach (var t in l.Props) if (t.Id == p.Thing) return true; return No("no " + p.Thing, out why); }
            if (p.Kind == GlimpseKind.Figure) return true;
            if (p.Door != null)
            {
                if (!l.Doors.TryGetValue(l.Real(p.Door), out var d)) return No("no door " + p.Door, out why); if (d.Kind is not ("wood" or "metal")) return No($"{p.Door} is no door with a leaf", out why);
                if (Mathf.Abs(d.Pos.y - y0) > .1f || (V(d.Pos.x, d.Pos.z) - p.Edge).magnitude > 1.6f) return No(p.Door + " is somewhere else", out why); if (!p.Pushed) { foreach (var e in LeafEdges(d, p.Gap, false)) if ((e - p.Edge).magnitude < .06f) return true; return No($"the leaf of {p.Door} is not at the edge", out why); }
            }
            foreach (float h in p.Low ? new[] { .5f, 1.4f, 1.9f } : new[] { .5f, 1.6f, 2.3f }) { if (Solid(l, At(p.Edge + p.Right * (p.Side * .12f), h), 0f, p.Glass) == null) return No("nothing to hide behind", out why); if (Solid(l, At(p.Edge - p.Right * (p.Side * .14f), h), 0f, p.Glass) is { } wall) return No("the edge is inside " + wall, out why); }
            return true;
        }
        /// <summary>The free edges of the leaves of a door that stands gap metres open, as World/WorldDoor.cs hangs them: the leaves swing south, or west. pushed: somebody has opened it from that side, then they swing the other way.</summary>
        public static IEnumerable<Vector2> LeafEdges(Layout.DoorDef d, float gap, bool pushed)
        {
            bool two = d.W > 1.5f; float w = d.W, lw = two ? w / 2 : w, a = two ? Mathf.Acos(1f - gap / w) : 2f * Mathf.Asin(gap / (2f * w)); Vector2 along = d.AlongX ? V(1, 0) : V(0, -1), swing = (d.AlongX ? V(0, -1) : V(-1, 0)) * (pushed ? -1f : 1f), c = V(d.Pos.x, d.Pos.z);
            for (int i = 0; i < (two ? 2 : 1); i++) { float s = i == 0 ? 1f : -1f; yield return c + along * (s * (-w / 2 + lw * Mathf.Cos(a))) + swing * (lw * Mathf.Sin(a)); }
        }
        /// <summary>What is within r metres of where he stands, at these heights.</summary>
        static string Stands(Layout l, Vector3 feet, float r, params float[] at) { foreach (float h in at) if (Solid(l, feet + Vector3.up * h, r) is { } s) return s; return null; }
        /// <summary>The wall, block, pillar or thing at a point, or null. A poster is not a thing.</summary>
        public static string Solid(Layout l, Vector3 p, float r, bool throughGlass = false)
        {
            foreach (var b in l.Walls) if (In(b.Center, b.Size, 0f, p, r)) return "a wall"; foreach (var b in l.Blocks) if (In(b.Center, b.Size, 0f, p, r)) return b.Id; if (!throughGlass) foreach (var g in l.Glass) if (In(g.Center, g.Size, 0f, p, r)) return g.Id;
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
        /** story, one player, no speedrun */ public bool Plays; /** seconds of the night, of the beat, and since a save or a death has put him here */ public float Now, Beat, Since; /** somebody speaks, on the phone too */ public bool Speech; /** a tape, a scene without control, a held camera */ public bool Scene; /** a task needs his hands: a minigame, something heavy, something he holds on to, a pose, a film */ public bool Hands;
        public bool Reads, Hides, Hunt; /** somebody else has him: he is anywhere but nowhere */ public bool Taken;
        public bool Free => Plays && !Speech && !Scene && !Hands && !Reads && !Hides && !Hunt;
    }

    /// <summary>What the night remembers of them: which were used, when he was last seen anywhere, when the last hunt ended. It lives in the flags of the run, so a checkpoint brings it back; that one was used stays true even after a death.</summary>
    public sealed class GlimpseBook
    {
        /** never within three minutes after a scene showed him */ public const float Rest = 180f; /** between two of them */ public const float Apart = 120f; /** quiet after a hunt */ public const float AfterHunt = 90f; /** no surprise right after a save or a death */ public const float Start = 8f; /** in a whole night */ public const int Most = 8;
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
            if ((he || hunts) && (now - told >= 1f || told > now)) { told = now; if (he) Write("seen", now); if (hunts) Write("hunt", now); } // kept over a death: who was caught by him has seen him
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
            bool he = p.Kind == GlimpseKind.He; // a figure and a toy are put there while nobody sees it, and never move: a voice, a task or a scene that showed him do not matter to them
            why = !m.Plays ? "not in this mode" : Used(p.Slot) ? "used" : Count >= Most ? "enough" : m.Beat < p.From || m.Beat > p.Until ? "not now in the beat" : m.Scene ? "scene" : m.Hunt ? "hunt" : !he ? null : m.Since < Start ? "just put here" : m.Speech ? "speech" : m.Hands ? "hands" : m.Reads ? "reads" : m.Hides ? "hides" : null; if (why != null) return false;
            float last = Read("last", m.Now), s = Mathf.Max(Read("seen", m.Now), Mathf.Min(seen, m.Now)), h = Mathf.Max(Read("hunt", m.Now), Mathf.Min(hunt, m.Now));
            why = last > 0f && m.Now - last < Apart ? "too soon after the last" : m.Taken ? "he is somewhere" : h > 0f && m.Now - h < AfterHunt ? "hunted too lately" : he && s > 0f && m.Now - s < p.Rest ? "seen too lately" : null; return why == null;
        }
    }

    /// <summary>One glimpse of him while it lasts. He comes, he stays, he draws back, and it is the player's eye that decides when.</summary>
    public sealed class GlimpseAct
    {
        public enum Phase { Comes, Stays, Draws, Gone }
        /** fingers, half a face */ public const float ComesFor = 2.4f; /** the face first, the fingers last */ public const float DrawsFor = 2.8f; /** the same when somebody runs towards him */ public const float QuickFor = 1.5f; /** faster than this is running, m/s */ public const float Runs = 3.2f;
        /** looked at straight for this long, he goes */ public const float Straight = .5f; public const float CornerAngle = 36f; /** nobody comes closer than this while he is there */ public const float Near = 6.5f; /** and he is behind the wall before somebody is this near */ public const float Reach = 4.5f;
        public Phase Now { get; private set; } public float Seconds { get; private set; } /** in this phase */ public float T { get; private set; } public float Looked { get; private set; } public float Corner { get; private set; } /** he draws back faster */ public bool Quick { get; private set; } readonly float stay; float straight;
        public float DrawFor => Quick ? QuickFor : DrawsFor;
        /// <summary>The only thing the difficulty changes.</summary>
        public static float Stay(Difficulty d) => d switch { Difficulty.Viewer => 8f, Difficulty.Lost => 5f, _ => 6.5f };
        /// <summary>What counts as straight at him. Far away he is small, and walking towards a door is not looking into it.</summary>
        public static float StraightAngle(float metres) => Mathf.Lerp(9f, 6f, Mathf.InverseLerp(7f, 14f, metres));
        /// <summary>So far away the player has to be when he begins, or he would be found: he comes, shows himself for a second and is away again before anybody is near. closing: metres a second towards him.</summary>
        public static float Room(float near, float closing) => Mathf.Max(near, Reach + Mathf.Max(0f, closing) * (ComesFor + 1f + (closing > Runs ? QuickFor : DrawsFor)));
        /// <param name="there">he stood there before the player could see the place</param>
        public GlimpseAct(float stay, bool there = false) { this.stay = stay; if (there) Now = Phase.Stays; }
        public GlimpseEnd End => broken ? GlimpseEnd.Broken : Looked >= Straight ? GlimpseEnd.Looked : Corner > .4f ? GlimpseEnd.Corner : GlimpseEnd.Unseen; bool broken; void Go(Phase p) { Now = p; T = 0f; }
        /// <param name="angle">between his gaze and the face</param> <param name="sees">the face is in the picture and nothing stands before it</param> <param name="closing">metres a second towards him</param> <param name="bare">what hides him does not hide him from where the player is now</param> <param name="stop">somebody speaks, a hunt begins, he reads: go, but as quietly as always</param>
        public Phase Tick(float dt, float angle, bool sees, float metres, float closing, bool bare, bool stop)
        {
            if (Now == Phase.Gone || dt <= 0f) return Now; Seconds += dt; T += dt; closing = Mathf.Max(0f, closing); bool fast = closing > Runs, on = sees && angle <= StraightAngle(metres); straight = on ? straight + dt : Mathf.Max(0f, straight - dt * 2f);
            if (Now == Phase.Draws) { if (fast && !Quick && metres < Reach + closing * DrawsFor) { Quick = true; T = 0f; } if (T >= DrawFor) Go(Phase.Gone); return Now; }
            if (on) Looked = Mathf.Max(Looked, straight); else if (sees && angle <= CornerAngle) Corner += dt; if (Now == Phase.Comes && T >= ComesFor) Go(Phase.Stays);
            bool near = metres < Mathf.Max(Near, Reach + closing * (fast ? QuickFor : DrawsFor)); if (stop) broken = Looked < Straight && Corner <= .4f; else if (straight < Straight && !near && !bare && !(Now == Phase.Stays && T >= stay * (Corner > .4f ? 1.6f : 1f))) return Now;
            Quick = fast; Go(Phase.Draws); return Now;
        }
    }

    /// <summary>A figure or a toy does it the other way round: it never moves while he looks. It is there, and when he has looked away it is not.</summary>
    public sealed class GlimpseStill
    {
        public float Looked { get; private set; } public float Seconds { get; private set; } float away; public const float Away = .7f, Longest = 90f; public GlimpseEnd End => Looked >= GlimpseAct.Straight ? GlimpseEnd.Looked : glanced ? GlimpseEnd.Corner : GlimpseEnd.Unseen; bool glanced;
        /// <summary>True when it may be put away now: nobody sees it.</summary>
        public bool Tick(float dt, float angle, bool sees, bool stop)
        {
            if (dt <= 0f) return false; Seconds += dt; if (sees) { away = 0f; if (angle <= 14f) Looked += dt; else if (angle <= GlimpseAct.CornerAngle) glanced = true; return false; }
            away += dt; return away >= Away && (stop || Looked >= GlimpseAct.Straight || Seconds >= Longest);
        }
    }
}
