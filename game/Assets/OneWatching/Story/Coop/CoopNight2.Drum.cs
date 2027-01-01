using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // co2.03 and co2.04. A crate with room for one, a drum for two, and in the third corner it becomes lighter.
    public sealed partial class CoopNight2
    {
        // ------------------------------------------------------------------ the crate
        const int /** said */ Jacket = 1, OnlyOne = 2, /** facts */ StrapD = 1, StrapZ = 2;
        static Beat Hollow() => new PairBeat
        {
            Id = "co2.03_one_hollow", Building = Plan, Setup = HollowSetup,
            Steps = new[]
            {
                new PairStep { Goal = "co2_03_ui_02", Danny = LooksAtIt, Zoe = LooksAtIt, Over = c => { bool a = Is(c, StrapD) || !Plays(0), b = Is(c, StrapZ) || !Plays(1); if (a && b && Is(c, StrapD | StrapZ)) return true; if (!strapWait.Tick(c.Dt, Is(c, StrapD | StrapZ), !Two, c.Two.Refusals)) return false; c.Two.Refusals++; return true; } },
                new PairStep { Goal = "co2_03_ui_02", Job = night => new PairJob("two_lift", 1, 1.6f, refusals: night.Refusals), First = () => TableA, Second = () => TableB, FirstDoes = "co2_03_ui_05", SecondDoes = "co2_03_ui_05", Danny = Lifting, Zoe = Lifting,
                    Cue = (c, cue) => { if ((cue & JobCue.Done) == 0) return; Sound(c, "handle_ground", Table + Vector3.up, .9f); G.UI?.Toast(StoryContext.T("co2_03_sign_01"), 3.5f); /* it hangs between them, and both see the tag on its underside */ }, Done = (c, night) => { Over(c, night); night.Put(TheDrum, new ThingPlace(WayA[0], 0f, 2)); } }
            },
            Assume = c => { if (c.Decides) c.Two.Put(TheDrum, new ThingPlace(WayA[0])); }
        };
        static readonly OnePatience strapWait = new();
        static void HollowSetup(StoryContext c, int step)
        {
            Begin(c, "workshop_center", MusicState.Unease); Here(c, B(-14.5f, -29.8f), 30f); strapWait.Clear(); Voices(c, (Jacket, L("co2_03_zoe_02", "co2_03_danny_02")), (OnlyOne, L("co2_03_danny_03", "co2_03_zoe_03"))); Hears(c, (who, act) => { if (act == "strap") Set(c, who == 0 ? StrapD : StrapZ); });
            Thing(c, "staff_table", Table, 0f, "drum_table"); Thing(c, "drum_winch", Table + Vector3.up * .76f, 0f, "drum"); Thing(c, "crate_hollow", Crate, 90f, "crate_hollow"); Lid(c, Crate + new Vector3(1.25f, 0f, -.1f)); G.World?.Door("d_stage")?.Close(.1f);
        }
        /// <summary>The lid stands on its end beside the crate. It is ribbed, and somebody has chalked round two people on it: one on the left side of the ribs, one on the right. Which of them is whole depends on where the eye is, and on nothing else.</summary>
        static void Lid(StoryContext c, Vector3 at)
        {
            var ribs = new List<(Vector3, Vector3)> { (new(0f, 1.05f, -.02f), new(.74f, 2.1f, .02f)) }; var chalk = new List<(Vector3, Vector3)>(); const int n = 15; const float wide = .7f, deep = .05f;
            for (int i = 0; i < n; i++)
            {
                float x = (i + .5f) / n * wide - wide / 2f; ribs.Add((new(x, 1.05f, deep / 2f - .01f), new(.012f, 2.1f, deep))); Line(x - .0068f, -1f); Line(x + .0068f, 1f);
                void Line(float face, float side) { float u = Mathf.Abs(x), step = wide / n; if (Top(u, side > 0f) is not { } top) return; float next = Top(u + step, side > 0f) ?? Low(u, side > 0f), low = Low(u, side > 0f); Bit(Mathf.Min(top, next) - .02f, top + .02f); Bit(low - .02f, low + .02f); void Bit(float a, float b) => chalk.Add((new(face, (a + b) / 2f, deep / 2f), new(.0015f, Mathf.Max(.03f, b - a), deep * .8f))); }
            }
            var root = c.S.Point("lid", at, Quaternion.Euler(0f, 340f, 0f)); Boxes(c, "lid", ribs, Wood, root); Boxes(c, "lid_chalk", chalk, Chalk, root);
            // half a person, mirrored: a head, shoulders, and what hangs on them: a backpack that stands out at the shoulders, or a short jacket that stands out at the hips
            static float? Top(float u, bool jacket) => u < .1f ? jacket ? 1.66f : 1.8f : u < .22f ? jacket ? 1.38f : 1.5f : u < .3f ? jacket ? 1.02f : 1.44f : null; static float Low(float u, bool jacket) => u < .03f ? .82f : u < .16f ? .06f : u < .22f ? .78f : jacket ? .84f : .98f;
        }
        /// <summary>Many boxes in one mesh: one thing to draw.</summary>
        static Transform Boxes(StoryContext c, string name, List<(Vector3 at, Vector3 size)> all, Color colour, Transform parent)
        {
            var t = Block(c, name, Vector3.zero, Vector3.one, colour, parent); var v = new List<Vector3>(); var no = new List<Vector3>(); var f = new List<int>(); var sides = new[] { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
            foreach (var (at, size) in all) foreach (var s in sides) { var u = Mathf.Abs(s.y) > .5f ? Vector3.right : Vector3.up; var w = Vector3.Cross(s, u); int k = v.Count; for (int i = 0; i < 4; i++) { var q = s + (i is 0 or 3 ? -u : u) + (i < 2 ? -w : w); v.Add(at + Vector3.Scale(q, size) * .5f); no.Add(s); } f.AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 3 }); }
            var mesh = new Mesh { name = name }; mesh.SetVertices(v); mesh.SetNormals(no); mesh.SetTriangles(f, 0); mesh.RecalculateBounds(); t.GetComponent<MeshFilter>().sharedMesh = mesh; c.OnLeave(() => { if (mesh) UnityEngine.Object.Destroy(mesh); }); return t;
        }
        static async Awaitable LooksAtIt(StoryContext c)
        {
            c.ObjectiveAt("co2_03_ui_02", Table, "co2_03_ui_02_hint"); int mine = I == 0 ? StrapD : StrapZ; var on = c.Spot("two_strap", Table + new Vector3(0f, 1.15f, -.3f), "co2_03_ui_04", _ => { Do(c, "strap"); c.Sfx("cloth_move", c.Me + Vector3.up * 1.3f, .8f); }, .7f, 2.2f, once: false, when: () => !Is(c, mine));
            if (Auto) c.Beside(async b => { await b.Wait(I == 0 ? 3f : 4.5f); using (b.Goal("interact", "two_strap", on.Focus, 2.2f)) await b.Until(() => Is(b, mine)); }); var lid = Crate + new Vector3(1.25f, 1.1f, -.1f); float a = 0f, d = 0f;
            while (true) { if (I == 1 && c.Near(lid + Vector3.down * 1.1f, 3.4f) && c.Looking(lid, 16f)) { if ((a += c.Dt) > 1.1f) { a = -999f; Say(c, Jacket); } } if (I == 0 && c.Near(Crate, 2.8f) && c.Looking(Crate + Vector3.up * .5f, 18f)) { if ((d += c.Dt) > 1.2f) { d = -999f; Say(c, OnlyOne); } } await c.Frame(); }
        }
        static async Awaitable Lifting(StoryContext c) { await c.Wait(.5f); if (G.World?.Prop("vision_drum") is { } g && c.Decides && !Told(c, OnlyOne)) Say(c, OnlyOne); }

        // ------------------------------------------------------------------ the way
        const int /** said */ Moving = 1, LighterD = 2, LighterZ = 4, HandsD = 8, HandsZ = 16; /* made when they are first asked for: the places of another file are still empty while this one is set up */ static DrumWay chapelWay, dockWay; static DrumWay toChapel => chapelWay ??= new(WayA, ThirdCorner, AtStorageDoor); static DrumWay toDock => dockWay ??= new(WayB); static Vector3[] watchAt; static Vector3[] watch => watchAt ??= new[] { Watch1, Watch2, Watch3, Watch4, Watch5 }; static readonly string[] watchIds = { "two_watch_1", "two_watch_2", "two_watch_3", "two_watch_4", "two_watch_5" }; const float Hung = .52f, Corner1 = 9f, Corner2 = 20.5f;
        static Beat Drum() => new PairBeat
        {
            Id = "co2.04_the_drum", Checkpoint = true, Building = Plan, Setup = DrumSetup,
            Steps = new[]
            {
                Leg(toChapel, "two_drum_a", c => HaulOn(c, toChapel, true)),
                new PairStep { Goal = "co2_04_ui_01", Enter = c => { rested = 0f; if (c.Decides) c.Two.Rest = "chapel_center"; }, Danny = InChapel, Zoe = InChapel, Over = c => { rested += c.Dt; bool a = !Plays(0) || InRoom(0), b = !Plays(1) || InRoom(1); return a && b && rested > 14f || rested > 60f; } },
                Leg(toDock, "two_drum_b", c => HaulOn(c, toDock, false), Over)
            },
            End = c => Gone(watchIds), Assume = c => { if (c.Decides) c.Two.Put(TheDrum, new ThingPlace(WayB[WayB.Length - 1])); }
        };
        static float rested; static bool InRoom(int who) => At(who) is { } p && G.World?.RoomAt(p) == "chapel";
        static PairStep Leg(DrumWay way, string id, Func<StoryContext, Awaitable> haul, Action<StoryContext, CoopState> after = null) => new()
        {
            Goal = "co2_04_ui_01", Job = night => new PairJob(id, way.Steps, way.StepSeconds, JobKind.Carry, refusals: night.Refusals), First = () => End_(1f), Second = () => End_(-1f), FirstDoes = "co2_04_ui_02", SecondDoes = "co2_04_ui_02", Reach = 1.5f, Way = () => drumWay, Near = _ => He is { State: PeekyState.Chase or PeekyState.Approach },
            Enter = c => { Place(way.At(c.Two.Job?.Work ?? 0f)); }, Danny = haul, Zoe = haul, Done = (c, night) => { night.Put(TheDrum, new ThingPlace(way.At(way.Steps).pos)); after?.Invoke(c, night); }
        };
        // Where this machine shows it. The rims are before and behind, in the way it goes.
        static Vector3 drumAt, drumWay = Vector3.forward; static Vector3 End_(float side) => drumAt + drumWay * (side * PairCarry.Drum * .5f); static void Place((Vector3 pos, Vector3 way) p) { drumAt = p.pos; drumWay = p.way; }

        static void DrumSetup(StoryContext c, int step)
        {
            Begin(c, step == 0 ? "workshop_center" : "chapel_door", step == 1 ? MusicState.Chapel : MusicState.Dread); var way = step == 0 ? toChapel : toDock; Place(step == 1 ? toChapel.At(toChapel.Steps) : way.At(c.Two.Job?.Work ?? 0f)); if (step != 1) Here(c, drumAt - drumWay * 1.3f, Yaw(Vector3.zero, drumWay)); else Here(c, Sit, 0f);
            foreach (var d in new[] { "d_work2", "d_stor_n", "d_storage", "d_chapel", "d_loading" }) G.World?.Door(d)?.Open(.1f); if (G.World?.Door("d_stage") is { } stage) { stage.Close(.1f); stage.Lock(); c.OnLeave(stage.Unlock); }
            Voices(c, (Moving, L("co2_03_danny_01", "co2_03_zoe_01")), (LighterD, L("co2_04_danny_03")), (LighterZ, L("co2_04_zoe_03")), (HandsD, L("co2_04_danny_04")), (HandsZ, L("co2_04_zoe_04")), (SteerLD, L("co2_04_danny_01")), (SteerRD, L("co2_04_danny_02")), (SteerLZ, L("co2_04_zoe_01")), (SteerRZ, L("co2_04_zoe_02"))); Hears(c, null);
            if (step == 0) for (int i = 0; i < watch.Length; i++) Figure(c, watchIds[i], watch[i], Yaw(watch[i], drumAt), i % 2 == 0 ? "stand" : "arms_crossed", MannequinState.Stalker); else Gone(watchIds); // nothing enters the chapel
            var g = Thing(c, "drum_winch", drumAt, 0f, "drum"); if (step == 0) Lamp(c, true); // the bulb in the store still swings
            c.Beside(async b => { float up = 0f; var yaw = Quaternion.LookRotation(drumWay); while (g) { var j = b.Two.Job; if (j != null && b.Two.Step != 1) { var p = (b.Two.Step == 0 ? toChapel : toDock).At(j.Work); drumAt = Flat(p.pos, drumAt) > 3f ? p.pos : Vector3.MoveTowards(drumAt, p.pos, 2.4f * b.Dt); drumWay = Vector3.Slerp(drumWay, p.way, 1f - Mathf.Exp(-4f * b.Dt)).normalized; } bool a = Hands(0), z = Hands(1); up = Mathf.MoveTowards(up, a && z ? Hung : 0f, b.Dt * 1.2f); yaw = Quaternion.Slerp(yaw, Quaternion.LookRotation(drumWay) * (a != z ? Quaternion.Euler(18f, 0f, 0f) : Quaternion.identity), 1f - Mathf.Exp(-6f * b.Dt)); g.transform.SetPositionAndRotation(drumAt + Vector3.up * (up + (a != z ? .1f : 0f)), yaw); await b.Frame(); } });
        }
        /** he has hold of it, or the figure that does his half has */ static bool Hands(int who) => who == I ? G.Coop is { Hauling: true } : Two ? Him.Haul && !Him.Absent : G.Coop?.Standing && Close(G.Coop.Standing.position, drumAt, 1.8f);

        /// <summary>Both machines, both ends. The job moves it; here is what the arms feel, what the corners do, and what comes with it.</summary>
        static async Awaitable HaulOn(StoryContext c, DrumWay way, bool store)
        {
            c.ObjectiveAt("co2_04_ui_01", store ? StoryContext.Pos("chapel_door") : WayB[WayB.Length - 1], "co2_04_ui_01_hint"); var carry = new PairCarry(PairCarry.Drum); var corners = way.Corners(); float before = way.Metres(c.Two.Job?.Work ?? 0f); int undone = c.Two.Job?.CatchUndos ?? 0; float alone = 0f, roll = 0f, talk = 0f, held = -1f, still = 0f; bool lifted = false; var hands = new GameObject[2]; if (Auto) c.Beside(DrumBot);
            while (true)
            {
                var job = c.Two.Job; if (job == null) { await c.Frame(); continue; } float m = way.Metres(job.Work); bool a = Hands(0), b = Hands(1), mine = Hands(I); Vector3 wishMe = G.Coop?.MyWish ?? Vector3.zero, wishHim = Two ? Him.Wish : wishMe; int front = Front(); bool light = store && m >= way.LightFrom && m < way.Length - .3f; carry.Ease = light ? DrumWay.Light / PairCarry.Pace : 1f;
                carry.Tick(c.Dt, a, b, I == 0 ? wishMe : wishHim, I == 0 ? wishHim : wishMe, way.At(job.Work).way, out var cue);
                if (mine && G.Player != null) { int end = Flat(c.Me, End_(1f)) <= Flat(c.Me, End_(-1f)) ? 1 : -1; var to = drumAt + drumWay * (end * (PairCarry.Drum * .5f + .32f)) - c.Me; to.y = 0f; float off = to.magnitude; if (off > PairCarry.Slack) G.Player.Pull(to / off * Mathf.Min(PairCarry.PullMax, (off - PairCarry.Slack) * 6f)); } // the arms draw him along, never the other one
                if ((cue & CarryCue.Lifted) != 0) { c.Sfx("cloth_move", drumAt, .8f); if (!lifted) { lifted = true; c.Sfx("handle_ground", drumAt, .5f); } } if ((cue & CarryCue.SetDown) != 0) Sound(c, "put_down", drumAt, .8f);
                if ((cue & CarryCue.Knock) != 0) { Sound(c, "handle_ground", drumAt, .9f); G.Player?.Shake(.05f, .15f); } if ((cue & CarryCue.Dropped) != 0) { Sound(c, "handle_drop", drumAt, 1f, "cap_handle"); if (mine) G.Player?.Shake(.12f, .3f); Stirs(c); } if (carry.Noise > .15f) Loud(c, drumAt, carry.Noise, front < 0 ? 0 : front);
                if (a != b && (roll -= c.Dt) <= 0f && (I == 0 == a ? wishMe : wishHim).sqrMagnitude > .04f) { roll = .8f; c.Sfx("trolley_roll", drumAt, .5f); }
                // whoever walks forwards steers the other one
                talk -= c.Dt; if (mine && front == 1 - I && talk <= 0f && !CoopTalk.On) foreach (var (at, right) in corners) if (at - m is > 0f and < 1.6f) { talk = 7f; Steer(c, right); break; }
                if (store && m > before) Passed(c, before, m, front); before = m;
                Third(c, hands, light); if (c.Decides) { if (Mathf.Abs(job.Work - held) > .05f) { held = job.Work; still = 0f; } else if ((still += c.Dt) > 8f && Aside(still > 25f)) still = 5f; if (job.CatchUndos > undone) { undone = job.CatchUndos; job.Set(way.LegBack(job.Work)); } alone = a || b || Seen(drumAt) || c.Room == "chapel" ? 0f : alone + c.Dt; if (store && alone > 60f) { alone = 0f; if (job.UndoByHim(c.Two, false)) job.Set(way.LegBack(job.Work)); } } await c.Frame();
            }
        }
        /// <summary>Nothing moves any more, because one of them stands in the narrow place between the shelves. When nobody looks it is not there any longer.</summary>
        static bool Aside(bool now)
        {
            foreach (var id in watchIds) if (G.Enemies?.Mannequin(id) is { } m && m.Transform) { var at = m.Transform.position; bool near = Flat(at, drumAt) < 2.6f; for (int i = 0; i < 2; i++) near |= At(i) is { } p && Flat(at, p) < 2.2f; if (!near || (now ? Angle(0, at + Vector3.up) < 35f || Angle(1, at + Vector3.up) < 35f : Seen(at))) continue; Gone(id); return true; }
            return false;
        }
        /** who walks backwards, his face to the other one: 0, 1 or -1 */ static int Front() { if (At(0) is not { } a || At(1) is not { } b) return -1; return Vector3.Dot(a - b, drumWay) > 0f ? 0 : 1; }
        /// <summary>Said by himself, on both machines, when his picture is the one that shows the corner.</summary>
        static void Steer(StoryContext c, bool right) => Do(c, "say:" + (right ? I == 0 ? SteerRD : SteerRZ : I == 0 ? SteerLD : SteerLZ)); const int SteerLD = 256, SteerRD = 512, SteerLZ = 1024, SteerRZ = 2048;
        /// <summary>Three corners. In the first something scrapes; in the second it scrapes twice; in the third nothing scrapes at all.</summary>
        static void Passed(StoryContext c, float from, float to, int front)
        {
            bool At_(float m) => from < m && to >= m;
            if (At_(Corner1)) { Sound(c, "mannequin_scrape", Scrape1, .9f, "cap_scrape"); if (c.Two.Cut[0] || c.Two.Cut[1]) { var g = G.World?.Prop("vision_drum"); var p = Thing(c, "print_hand", drumAt, 0f, "print"); if (g && p) { p.transform.SetParent(g.transform, true); p.transform.position = drumAt + Vector3.up * (Hung + .38f) - drumWay * .47f; p.transform.rotation = Quaternion.LookRotation(-drumWay); } } if (c.Decides) { Say(c, Moving); Steps(c, 0, 1); } }
            if (At_(Corner2)) { Sound(c, "mannequin_scrape", Scrape2, .9f, "cap_scrape"); c.Timeline((.7f, () => c.Sfx("mannequin_scrape", Scrape2 + Vector3.right * .4f, .9f))); if (c.Decides && G.Enemies?.Mannequin(watchIds[2]) is { } m) { m.State = MannequinState.Prop; m.SetPose("reach_low"); if (front >= 0 && At(front) is { } back) m.TurnHeadTo(back + Vector3.up * 1.5f); } } // as if it were carrying something
            if (At_(toChapel.LightFrom)) { c.Caption("co_cap_lighter", drumAt + Vector3.up, 2.6f); G.Player?.Shake(.02f, .4f); if (c.Decides && front >= 0) c.Timeline((1.6f, () => Say(c, front == 0 ? LighterD : LighterZ)), (5f, () => Say(c, front == 0 ? HandsZ : HandsD))); }
            if (At_(toChapel.Length - .3f)) { Sound(c, "handle_ground", drumAt, 1f, "co_cap_heavier"); G.Player?.Shake(.14f, .35f); } // all of it, in one jolt
        }
        /// <summary>Beside the gloves of whoever walks backwards lie two hands of porcelain. They ride with the drum: nobody walks there, and nothing scrapes.</summary>
        static void Third(StoryContext c, GameObject[] hands, bool on)
        {
            for (int i = 0; i < 2; i++) { if (!hands[i]) { if (!on) return; hands[i] = Thing(c, "mannequin_hand_sewn", drumAt, 0f, "third_" + i); if (i == 1 && hands[i]) hands[i].transform.localScale = Vector3.Scale(hands[i].transform.localScale, new Vector3(-1f, 1f, 1f)); } if (!hands[i]) return; hands[i].SetActive(on); if (!on) continue; var side = Vector3.Cross(Vector3.up, drumWay); hands[i].transform.SetPositionAndRotation(drumAt + drumWay * .36f + side * (i == 0 ? .3f : -.3f) + Vector3.up * (Hung + .3f), Quaternion.LookRotation(-drumWay, Vector3.up)); }
        }
        /// <summary>It fell. Every head turns, and the nearest one nobody looks at takes two steps.</summary>
        static void Stirs(StoryContext c) { if (!c.Decides) return; int best = -1; float d = 14f; for (int i = 0; i < watchIds.Length; i++) if (G.Enemies?.Mannequin(watchIds[i]) is { } m && m.Transform) { m.TurnHeadTo(drumAt + Vector3.up); float x = Flat(m.Transform.position, drumAt); if (x < d && x > 2.5f && !Seen(m.Transform.position)) { d = x; best = i; } } if (best >= 0) Steps(c, best, 2); }
        static void Steps(StoryContext c, int i, int n) { if (G.Enemies?.Mannequin(watchIds[i]) is not { } m || !m.Transform) return; c.Beside(async b => { for (int k = 0; k < n; k++) { if (!m.Transform || Seen(m.Transform.position)) return; var p = m.Transform.position; if (Flat(p, drumAt) < 2.4f) return; var to = Vector3.MoveTowards(p, new Vector3(drumAt.x, p.y, drumAt.z), .5f); m.Teleport(to, Yaw(to, drumAt)); b.Sfx("mannequin_scrape", to, .8f); await b.Wait(.7f); } }); }
        static async Awaitable DrumBot(StoryContext c)
        {
            StoryContext.GoalScope g = default; bool any = false; try { while (true) { string id = c.S.Beat.Id + (I == 0 ? "_first" : "_second"); if (any) g.Dispose(); g = c.Goal("hold", id, End_(I == 0 ? 1f : -1f) + Vector3.up * 1.1f, 1.4f); any = true; await c.Wait(.4f); } } finally { if (any) g.Dispose(); }
        }
        /// <summary>Set it down, sit, breathe. No number, no clock, and nobody bleeds on anything here.</summary>
        static async Awaitable InChapel(StoryContext c) { c.ObjectiveAt("co2_04_ui_01", Sit, "co2_04_ui_01_hint"); c.Music(MusicState.Chapel, 2f); if (Auto) c.Beside(b => BotTo(b, Sit, 1.6f)); await c.Until(() => c.Room == "chapel"); c.Sfx("cloth_move", c.Me, .5f); }
    }
}
