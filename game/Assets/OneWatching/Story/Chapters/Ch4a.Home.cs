using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // Twenty rooms without ceilings, a warm lamp in each, and somebody who puts the house to bed.
    public sealed partial class Ch4a
    {
        /// <summary>It begins with the room that is his: he is the one who will not sleep. Then the other children, the kitchen, the parlour, and last the table.</summary>
        static readonly int[] bedtime = { 14, 12, 6, 16, 11, 20, 15, 17, 2, 9, 13, 18, 19, 10, 7, 8 };
        static readonly (string id, int lamp, string anchor, float right, float ahead, string pose)[] sitters = { ("home_1", 10, "home_cross", 1.15f, -3.2f, "look_over_shoulder"), ("home_2", 5, "home_aisle_w", -2f, 1.4f, "reach_low"), ("home_3", 20, "home_room_20", 0f, 1.7f, "hand_on_hip") };
        const string Sitter = "home_sitter", DeskChair = "home_floor_gaming_chair_1", Bag = "sitter_bag", Dining = "dining";
        static bool Downstairs(StoryContext c) => In(c, "home_stairs bellamys fitting") || c.Me.y < StoryContext.Pos("home_entry").y - 1.6f;
        static Vector3 LampPos(int n) => G.Layout != null && G.Layout.Lights.TryGetValue("lamp_home_" + n, out var l) && l.At.Count > 0 ? l.At[0] : StoryContext.Up("home_cross", 1f);
        /** asked every frame: makes no garbage */ static int LampOf(string id) { int i = id == null ? -1 : id.IndexOf("home_", StringComparison.Ordinal); if (i < 0) return 0; int n = 0; for (i += 5; i < id.Length; i++) { if (id[i] is < '0' or > '9') return 0; n = n * 10 + id[i] - '0'; } return n; }
        static int RoomOf(Vector3 p) => LampOf(G.Layout?.AreaAt(p + Vector3.up * .3f)?.Id);

        static void BedtimeSetup(StoryContext c)
        {
            Night(c, "home_entry", 38000, MusicState.Dread); HouseLit(true); ShortWayIsFull(c); if (G.Enemies?.Mannequin("hold") is { State: MannequinState.Hunting } kept) kept.State = MannequinState.Stalker; /* whoever pushed past it has it at his back */ if (Unseen(StoryContext.Pos("cinema_seat")) && c.Room != "cinema") G.Enemies?.SeatFigures("cinema", null); if (G.Layout == null) return;
            // six at the table, turned to the table
            var seats = new List<Layout.Anchor>(); var middle = Vector3.zero; foreach (var p in G.Layout.Props) if (p.Type == "cafe_chair" && RoomOf(p.Pos) == 8) { seats.Add(new Layout.Anchor { Id = "dine_" + seats.Count, Room = "home_floor", Storey = "F", Pos = p.Pos }); middle += p.Pos; } if (seats.Count > 0) { middle /= seats.Count; foreach (var s in seats) { var d = middle - s.Pos; s.Yaw = Mathf.Abs(d.x) > Mathf.Abs(d.z) * 2.5f ? YawTo(s.Pos, middle) : d.z > 0f ? 0f : 180f; } G.Enemies?.SeatFigures(Dining, seats); }
            G.World?.Despawn(Lump); // whoever begins the evening again finds the bed flat, and the bag where it was
            // one in the room that is his, with something of his round its shoulders
            var chair = Seat(); float yaw = YawTo(chair, DeskPos()); if (Figure(Sitter, chair, yaw, "sit") != null && G.World != null && !G.World.Prop(Bag)) c.Spawn("clothes_heap", chair + Vector3.up * .92f - Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * .16f, yaw, Bag, true);
            if (c.NG && G.World != null && !G.World.Prop("second_bed") && G.Layout.Areas.TryGetValue("home_14", out var room)) c.Spawn("bed_single", new Vector3(room.XZ.xMax - 2.6f, StoryContext.Pos("home_14").y, room.XZ.yMin + 1f), 90f, "second_bed", true); // for whoever is here again. Before the bookcase: in the corner it stood in the only doorway
            foreach (var s in sitters) { var at = Off(s.anchor, s.right, s.ahead); if (c.Loading || Unseen(at)) Figure(s.id, at, YawTo(at, StoryContext.Pos("home_cross")), s.pose); }
        }
        static Vector3 Seat() => PropAt(DeskChair, Off("home_14", -1f, -.6f)); static Vector3 DeskPos() => PropAt("home_floor_desk_home_2", Seat() + Vector3.back);
        static void BedtimeEnd(StoryContext c)
        {
            HouseLit(false); ShortWayIsFree(); G.Enemies?.SeatFigures(Dining, null); foreach (var s in sitters) if (G.Enemies?.Mannequin(s.id) is { } m) m.State = MannequinState.Prop; if (G.Enemies?.Peeky is { } p && p.State is not (PeekyState.Chase or PeekyState.Search or PeekyState.Approach) && (p.Transform == null || Unseen(p.Transform.position, 1.7f))) p.Vanish();
        }

        // ---- c4.21
        static async Awaitable GoodNight(StoryContext c)
        {
            c.Objective("c4_06_ui_01", "home_stairs_top", "c4_21_ui_01_hint"); var house = new House(c); c.OnLeave(house.Leave);
            for (int i = 1; i <= 20; i++) { int n = i; if (G.Layout != null && G.Layout.Lights.ContainsKey("lamp_home_" + n)) c.Spot("lamp_" + n, LampPos(n), "ui_world_light_button", s => { string id = "home_" + n; G.World?.SetLamps(id, !(G.World?.LampsOn(id) ?? true)); }, 0f, 1.7f, false); }
            if (!c.Speedrun) c.Beside(AtTheShortWay); c.Beside(house.PutToBed); c.Beside(house.BehindHim); c.Beside(house.Notice); c.Beside(b => MyRoom(b)); c.Beside(b => UnderTheBed(b, house)); c.Beside(Twin); c.Beside(Closet); house.Bedding(c);
            while (!Downstairs(c))
            {
                var now = house.Next(c); using var g = now switch { Move.Back => !In(c, "svc_f_n cinema cinema_foyer") ? c.Goal("goto", "cinema_box", StoryContext.Pos("cinema_box"), 2f) : c.Goal("goto", "home_entry", StoryContext.Pos("home_entry"), 1.6f), Move.Lamp => c.Goal("interact", "lamp_14", LampPos(14)), Move.Lies => c.Goal("wait", "bed"), Move.Bag => c.Goal("interact", TakeBag, Seat() + Vector3.up * .92f), Move.Bed => c.Goal("interact", MakeBed, InBed), Move.Watch => c.Goal("hide", HideTwins.Way, StoryContext.Pos(HideTwins.Way), 1.2f), Move.Closet => c.Goal("goto", HideTwins.Way, StoryContext.Pos("home_landing") + Vector3.right * 2.2f, .5f), Move.Down => c.Goal("goto", "home_stairs_foot", StoryContext.Pos("home_stairs_foot"), 1.6f), _ => c.Goal("goto", "home_stairs_top", StoryContext.Pos("home_stairs_top"), 1f) };
                await c.Until(() => Downstairs(c) || house.Next(c) != now, 20f);
            }
            await c.Until(() => Downstairs(c)); c.Done(); await c.Wait(1f);
        }

        /** what somebody does next who only wants to get down */ enum Move { Stairs, Lies, /** the bag off its shoulders, and into the bed */ Bag, Bed, Lamp, /** from behind the slats */ Watch, Closet, Down, /** he has gone back to the gallery, where every way down is full */ Back }
        const string TakeBag = "take_bag", MakeBed = "make_bed", Lump = "bed_lump"; static Vector3 InBed => StoryContext.Up("hide_bed_14", .62f);
        /// <summary>His round. One lamp after another, never the room the player is in until it is the last; a lamp that burns again is on the list again, because somebody is still up.</summary>
        sealed class House
        {
            readonly StoryContext c; readonly List<int> todo = new(bedtime); readonly Action<string, bool, string> switched; int now, back; public bool Busy; /** he sits on the top step until everybody sleeps */ public bool Sits { get; private set; } /** he has brought him back to bed, once */ public bool Tucked { get; private set; } bool brings, /** and it is dark meanwhile */ asleep; /** somebody has lit a lamp, or walked too loudly: he comes to see */ bool alarmed; /** he has sat in the dark: for so long after he got up he sees the lamp and nothing beside it */ const float Dazzled = 2.6f; float rose = -99f; /** his own sleeping bag: round its shoulders, over his arm, or under the blanket */ bool carries; public bool Full { get; private set; } StorySpot bag;
            static IPeeky P => G.Enemies?.Peeky; static bool Hunting => P?.State is PeekyState.Chase or PeekyState.Search or PeekyState.Approach or PeekyState.Inspect;
            public House(StoryContext c) { this.c = c; switched = Switched; Ev.SwitchChanged += switched; } public void Leave() => Ev.SwitchChanged -= switched;
            void Switched(string id, bool on, string who)
            {
                int n = LampOf(id); if (n == 0 || id.StartsWith("lamp_", StringComparison.Ordinal) && G.World != null && G.World.LampsOn("home_" + n) != on) return; foreach (var s in sitters) if (s.lamp == n && G.Enemies?.Mannequin(s.id) is { } m) m.State = on ? MannequinState.Prop : MannequinState.Stalker; // what sits in the dark can move
                if (!on) { if (who != "player") c.Caption("c4_21_cap_01", LampPos(n), 2.2f); if (n == 8) c.Beside(Table); return; } if (who != "player") return; todo.Remove(n); todo.Insert(0, n); alarmed = true;
            }
            /// <summary>The light over the table goes out, and six heads turn. Then nothing else happens.</summary>
            async Awaitable Table(StoryContext b) { if (G.Enemies == null || !b.Near("home_dining", 9f)) return; G.Enemies.SeatedWatch(Dining, G.Player?.Transform); G.Enemies.DarkFrame = true; await b.Wait(.9f); G.Enemies.DarkFrame = false; }

            /// <summary>He wants somebody in that bed, and he does not look very closely: a parent in the dark never does. What one needs for it sits at the desk and has it on.</summary>
            public void Bedding(StoryContext b)
            {
                bag = new StorySpot(TakeBag, () => (G.World?.Prop(Bag) is { } g && g ? g.transform.position : Seat() + Vector3.up * .92f), () => StoryContext.T("c4_21_ui_03")) { HoldSeconds = 1.3f, Range = 2f, When = () => !carries && !Full && !asleep && G.World?.Prop(Bag), Used = _ => { carries = true; b.Sfx("cloth_move", Seat() + Vector3.up, .9f, .8f); G.World?.Despawn(Bag); b.S.Progress(); b.Beside(TurnsToTheBed); } }.Add(); b.OnLeave(bag.Dispose);
                b.Spot(MakeBed, InBed, "c4_21_ui_06", _ => { carries = false; Full = true; b.Sfx("cloth_move", InBed, .9f, .7f); b.Sfx("mattress_dip", InBed, .4f, 1.2f); if (AssetCatalog.Has<GameObject>("clothes_heap")) b.Spawn("clothes_heap", InBed - Vector3.up * .12f, StoryContext.At("hide_bed_14").Yaw + 90f, Lump, true); b.S.Progress(); b.Objective("c4_21_ui_05", "home_14", "c4_21_ui_05_hint"); }, 1.6f, 2f, true, () => carries && !asleep);
            }
            /// <summary>It lets him have it. As soon as he looks elsewhere it sits with its face to the bed, as if it had been promised a story.</summary>
            async Awaitable TurnsToTheBed(StoryContext b) { await b.Until(() => !b.S.Speaking, 5f); await b.Say("c4_21_danny_06"); await b.Until(() => Unseen(Seat(), 1.1f)); if (G.Enemies?.Mannequin(Sitter) is not { } m) return; float yaw = YawTo(Seat(), InBed); m.Teleport(Seat(), yaw); b.Sfx("mannequin_scrape", Seat(), .6f); }

            public async Awaitable PutToBed(StoryContext b)
            {
                float pause = b.ByDiff(20f, 14f, 10f); await SitsUp(b); await b.Wait(.6f);
                while (todo.Count > 0)
                {
                    while (Hunting || Busy) await b.Frame(); int at = 0, mine = RoomOf(b.Me); while (at < todo.Count - 1 && todo[at] == mine && !alarmed) at++; now = todo[at]; string id = "home_" + now; if (G.World == null || !G.World.LampsOn(id)) { todo.RemoveAt(at); await b.Frame(); continue; }
                    bool last = now == mine; var lamp = LampPos(now); var p = P; float t0 = b.Now; if (p != null) { if (p.State == PeekyState.Dormant && b.Near(lamp, 6f)) Far(p); p.SpeedScale = alarmed ? 1.15f : .9f; if (now == 14) { if (p.Transform && Flat(p.Transform.position, Top) < 3f) { p.Care("quiet", Corner, .6f); p.Care("quiet", Cross, .6f); } p.Care("bed", StoryContext.Pos("hide_bed_14"), 2f); } /* never through the closet: he goes round */ if (now is 11 or 12 or 16) p.Care("bed", lamp, 2f); p.Care("lamp", lamp, last ? 3.4f : 2f); alarmed = false; }
                    await b.Until(() => !G.World.LampsOn(id) || Hunting || Busy || alarmed && now != todo[0], 26f); if (Hunting || Busy || alarmed) continue;
                    if (G.World.LampsOn(id)) { if (!Unseen(lamp, 0f)) { await b.Wait(4f); continue; } G.World.SetLamps(id, false, "peeky"); } todo.Remove(now); if (b.Diff == Difficulty.Lost && back == 0 && todo.Count == bedtime.Length / 2) { back = RoomOf(b.Me); if (back > 0 && !todo.Contains(back) && G.World.LampsOn("home_" + back)) todo.Insert(0, back); }
                    await b.Wait(Mathf.Max(2f, pause - (b.Now - t0)));
                }
                // The house is asleep. He goes, and the last lamp is the one over the stairs.
                if (P is { } q && !Hunting && !Busy) { q.LeadTo(StoryContext.Pos("home_stock_center")); await b.Until(() => q.Transform == null || Unseen(q.Transform.position, 1.6f) && Flat(q.Transform.position, b.Me) > 7f, 40f); if (!Hunting) q.Vanish(); } if (G.World != null) foreach (int n in new[] { 1, 3, 4, 5 }) { if (RoomOf(b.Me) != n) G.World.SetLamps("home_" + n, false, "peeky"); await b.Wait(1.2f); }
            }
            /// <summary>Whoever goes straight through the house has the dark at his heels: the lamp of the room he has just left goes out, a few times, and nobody is to be seen at the switch.</summary>
            public async Awaitable BehindHim(StoryContext b)
            {
                int was = RoomOf(b.Me), outs = 0; float since = b.Now; while (outs < 4 && b.Now - since < 45f && !Downstairs(b))
                {
                    await b.Wait(.2f); int now = RoomOf(b.Me); if (now == was) continue; int left = was; was = now; if (Sits || left <= 0 || G.World == null || !G.World.LampsOn("home_" + left) || Hunting) continue;
                    await b.Wait(.7f); if (RoomOf(b.Me) == left || !G.World.LampsOn("home_" + left)) continue; outs++; b.Sfx("light_switch_far", LampPos(left), .8f, .9f); G.World.SetLamps("home_" + left, false, "peeky"); if (outs == 2) b.Sfx("peeky_step_soft", LampPos(left) + Vector3.down * 1.6f, .7f);
                }
            }
            static Vector3 Top => StoryContext.Pos("home_landing") + new Vector3(-1.1f, 0f, -.4f); static Vector3 Corner => StoryContext.Pos("home_landing") + new Vector3(.8f, 0f, 4.4f); static Vector3 Cross => StoryContext.Pos("home_cross") + new Vector3(-.3f, 0f, -.4f);
            public Move Next(StoryContext b) => asleep ? Move.Lies : !In(b, "home_floor home_beds home_stock home_stairs bellamys fitting") ? Move.Back : Sits ? !Tucked ? Move.Stairs : G.World != null && G.World.LampsOn("home_14") ? Move.Lies : Full || b.Diff == Difficulty.Viewer ? Move.Lamp : carries ? Move.Bed : bag is { Enabled: true } ? Move.Bag : Move.Lamp : Full && b.Diff == Difficulty.Creator && now == 14 && !Hunting && G.World != null && G.World.LampsOn("home_14") && (G.Player?.HidingIn == HideTwins.Way || RoomOf(b.Me) == 14 && HidePlaces.IsFree(HideTwins.Way)) ? Move.Watch : P is { State: PeekyState.Caring } p && p.Transform && Flat(p.Transform.position, Top) < 6f && (RoomOf(b.Me) == 14 || b.Near(HideTwins.Way, 2f)) ? Move.Closet : Move.Down;
            /// <summary>The way down is twelve metres off, and somebody sits on the top step as one does outside a child's door: not to keep anybody in, only until it is quiet. He will not get up for somebody who waits. He gets up for a lamp.</summary>
            async Awaitable SitsUp(StoryContext b)
            {
                if (Downstairs(b)) return; if (P is not { State: PeekyState.Dormant } p || Flat(Top, b.Me) < 7f || !Unseen(Top, 1.2f)) { await ComesUp(b); return; }
                p.Appear(Top, StoryContext.At("home_stairs_top").Yaw + 180f, PeekyState.Lurk); bool told = false; const string below = "stair_below"; b.OnLeave(() => G.World?.RemoveLamp(below));
                for (int times = 0; ; times++)
                {
                    p.Lethal = false; p.Care("sit", Top, 600f); Sits = true;
                    // the light of the floor below comes up the stairs: the way down is the one thing to be seen, and he sits in it, a black shape with an edge
                    var deep = Vector3.Lerp(Top, StoryContext.Pos("home_stairs_foot"), .36f) + Vector3.up * .9f; G.World?.AddLamp(below, deep, Top + new Vector3(-.5f, 1.3f, .6f) - deep, new Color(1f, .74f, .46f), .5f, 8f, 76f); float since = b.Now; bool was = Tucked; if (times == 0) await b.Wait(1f);
                    if (times == 0 && RoomOf(b.Me) != 14 && G.World != null && G.World.LampsOn("home_14")) { b.Sfx("light_switch_far", LampPos(14), 1f, .9f); G.World.SetLamps("home_14", false, "peeky"); todo.Remove(14); }
                    while (!(alarmed && !brings) && !Downstairs(b) && !(Busy && !brings) && !Hunting && p.State != PeekyState.Dormant && b.Now - since < 110f) { if (!was && Tucked) { was = true; since = b.Now; } if (!told && !Tucked && b.Now - since > 32f) { told = true; b.Objective("c4_21_ui_02", "home_14", "c4_21_ui_01_hint"); } await b.Wait(.1f); }
                    bool lamp = alarmed; if (lamp) rose = b.Now; Sits = false; G.World?.RemoveLamp(below); if (p.State == PeekyState.Caring && !Busy) { p.State = PeekyState.Lurk; b.Sfx("peeky_fur", Top + Vector3.up, .9f); b.Caption("cap_peeky_step", Top); }
                    // He comes for the lamp. Is somebody in that bed, he is content and sees to the others; is it empty, he is back on his step before one has thought about it. Two times. Then he does his round all the same.
                    if (!lamp || times >= 2 || Downstairs(b) || await Comes(b, p) || Hunting || Downstairs(b) || p.State == PeekyState.Dormant) break; p.SpeedScale = 1.1f; p.LeadTo(Top); await b.Until(() => Hunting || Busy || Downstairs(b) || p.Transform == null || Flat(p.Transform.position, Top) < .5f, 24f); while (Busy) await b.Frame(); if (Hunting || Downstairs(b) || p.Transform == null || !Full && Flat(p.Transform.position, Top) > 3f) break;
                }
                p.Lethal = true;
            }
            /// <summary>Round the house to the lamp that burns. True: the bed was full.</summary>
            async Awaitable<bool> Comes(StoryContext b, IPeeky p)
            {
                int n = todo.Count > 0 ? todo[0] : 14; now = n; alarmed = false; var lamp = LampPos(n); string id = "home_" + n; bool full = false; p.SpeedScale = 1.15f; p.Lethal = Tucked; string did = null; void Did(string what) { if (what.StartsWith("care_", StringComparison.Ordinal)) did = what; } Ev.PeekyDid += Did;
                try
                {
                    if (n == 14)
                    {
                        p.Care("quiet", Corner, .6f); p.Care("quiet", Cross, .6f); p.Care("bed", InBed, 1.6f); await b.Until(() => did == "care_bed" || Hunting || Busy, 30f); if (Hunting || Busy) return Full; full = Full;
                        if (full) { p.Lethal = false; p.Care("tuck", InBed, 3.2f); await b.Until(() => did == "care_tuck" || Hunting || Busy, 9f); b.Caption("c4_21_cap_03", InBed, 3f); Hum(b, InBed + Vector3.up, .7f); await b.Wait(1.4f); b.Sfx("cloth_move", InBed, .5f, .6f); }
                        else { b.Sfx("cloth_move", InBed, .8f); b.Sfx("peeky_breath", p.Transform ? p.Transform.position + Vector3.up * 1.6f : InBed, .8f); b.Caption("c4_21_cap_04", InBed, 3f); }
                    }
                    p.Care("lamp", lamp, full ? 2.4f : 1f); await b.Until(() => G.World == null || !G.World.LampsOn(id) || Hunting || Busy, 26f); if (Hunting || Busy) return Full; G.World?.SetLamps(id, false, "peeky"); todo.Remove(n); await b.Wait(full ? 1.2f : .4f);
                    if (full) { b.S.Progress(); b.Objective("c4_06_ui_01", "home_stairs_top", "c4_21_ui_01_hint"); b.Beside(async q => { await q.Until(() => P?.Transform == null || Flat(P.Transform.position, q.Me) > 8f, 20f); await q.Until(() => !q.S.Speaking, 6f); if (!Hunting && !Downstairs(q)) await q.Say("c4_21_danny_08"); }); } if (p.State == PeekyState.Caring) p.State = PeekyState.Lurk; return Full;
                }
                finally { Ev.PeekyDid -= Did; }
            }
            /// <summary>The first time nobody is angry. One who is up gets carried back to bed, and the lamp is put out; then there are steps, going away, and somebody sits down again.</summary>
            async Awaitable Brings(StoryContext b, IPeeky p)
            {
                bool sat = Sits; Tucked = Busy = brings = asleep = true; var bed = StoryContext.Pos("hide_bed_14"); var beside = bed + new Vector3(-1.5f, 0f, -.5f); var door = StoryContext.Pos("home_14") + new Vector3(2f, 0f, -.9f); G.Player?.Lock("bedtime");
                try
                {
                    b.Sfx("peeky_fur", p.Transform.position + Vector3.up, 1f); G.Player?.LookAt(p.Transform.position + Vector3.up * 1.5f, .5f); await b.Wait(.5f); b.Sfx("cloth_move", b.Me + Vector3.up, .9f, .7f); await b.Fade(1f, .3f); G.Player?.LeaveHiding(); G.Player?.Teleport(beside, YawTo(beside, door)); p.Appear(door, YawTo(beside, door), PeekyState.Lurk); p.Lethal = false; p.SpeedScale = .9f; p.LookAt(null); G.World?.SetLamps("home_14", false, "peeky"); G.World?.Door("d_closet_14")?.Close(.4f); /* as one does for a child; and an open closet would show him to the one on the stairs as soon as the lamp burns */ todo.Remove(14); alarmed = false;
                    await b.Wait(.7f); b.Sfx("mattress_dip", bed + Vector3.up * .5f, .9f); b.Caption("c4_21_cap_02", bed, 2.2f); await b.Wait(.9f); b.Sfx("cloth_move", bed + Vector3.up * .6f, .8f, .6f); Hum(b, bed + Vector3.up * 1.4f, .5f); await b.Wait(1.6f); for (int i = 0; i < 3; i++) { b.Sfx("peeky_step_soft", Vector3.Lerp(door, Cross, i * .5f), .8f - i * .15f); await b.Wait(.5f); } /* and when he can see again, that one is back at the stairs: nobody slips out through the closet while he walks round the house */ var back = Vector3.Lerp(Top, Corner, .5f); p.Appear(back, YawTo(back, Top), PeekyState.Lurk); p.Lethal = false; p.LeadTo(Top); b.Caption("cap_peeky_step", Top); await b.Fade(0f, .9f);
                }
                finally { G.Player?.Unlock("bedtime"); asleep = false; }
                b.Beside(async q => { await q.Until(() => !q.S.Speaking, 8f); await q.Wait(.4f); await q.Until(() => !q.S.Speaking, 6f); await q.Say("c4_21_danny_04"); await q.Wait(1f); if (Full || !Sits) return; await q.Until(() => !q.S.Speaking, 6f); await q.Say("c4_21_danny_07"); if (!Full && !carries) q.Objective("c4_21_ui_04", "home_14", "c4_21_ui_04_hint"); });
                if (!sat) { rose = b.Now; p.Lethal = true; Busy = brings = false; return; } // he was on his round: he goes on with it
                bool Free() => p.State == PeekyState.Lurk; /* a lamp behind his back he hears when he sits: nobody who has just been put to bed is caught at the switch */ await b.Until(() => !Free() || p.Transform && Flat(p.Transform.position, Top) < .4f, 9f);
                if (Free()) { p.Care("sit", Top, 600f); p.Lethal = false; if (alarmed) await b.Wait(1.4f); } Busy = brings = false;
            }
            /// <summary>He comes up the stairs the player wants to go down: without him there it is seven seconds from one door to the other, and whoever walks straight on has never seen the house put to bed. Heard first, then seen, and he turns away at once, to the children's rooms at the far end.</summary>
            async Awaitable ComesUp(StoryContext b)
            {
                Vector3 top = StoryContext.Pos("home_stairs_top"); if (P is not { State: PeekyState.Dormant } p || Flat(top, b.Me) < 7f || !Unseen(top, 1.7f)) return; for (int i = 0; i < 3; i++) { b.Sfx("peeky_step_soft", top + Vector3.down * (2f - i * .6f), .8f); if (i == 0) b.Caption("cap_peeky_step", top); await b.Wait(.55f); }
                if (p.State == PeekyState.Dormant && Flat(top, b.Me) > 5f && Unseen(top, 1.7f)) p.Appear(top, YawTo(top, StoryContext.Pos("home_aisle_e")), PeekyState.Lurk);
            }
            /// <summary>He begins on the far side of the house, where the player has just not been.</summary>
            void Far(IPeeky p) { string best = null; float d = 0f; foreach (var a in new[] { "home_aisle_e", "home_aisle_w", "home_entry", "home_room_20" }) { var at = StoryContext.Pos(a); float q = Flat(at, c.Me); if (q > d && Unseen(at, 1.7f)) { d = q; best = a; } } if (best != null) p.Appear(StoryContext.Pos(best), StoryContext.At(best).Yaw, PeekyState.Lurk); }
            /// <summary>He is busy, not blind. Who stands in his way in the light, or is loud on the hard floor, is up too late.</summary>
            public async Awaitable Notice(StoryContext b)
            {
                float seen = 0f, need = b.ByDiff(1.6f, 1f, .6f) * (b.Get(Rude, false) ? .7f : 1f), last = b.Now; while (true)
                {
                    await b.Wait(.12f); float dt = b.Now - last; last = b.Now; var p = P; if (p == null || p.Transform == null || p.State != PeekyState.Caring || Busy || G.Player == null) { seen = 0f; continue; } var eye = p.Transform.position + Vector3.up * 2f; float d = Flat(eye, b.Me); if (d > 9f || d > 2f && b.Now - rose < Dazzled) { seen = 0f; continue; } var to = G.Player.EyePos - eye; to.y = 0f; bool sits = Sits; if (sits) eye.y -= .7f; bool front = Vector3.Angle(p.Transform.forward, to) < 65f, lit = (G.World?.LightAt(b.Me) ?? 1f) > .15f;
                    bool sees = d < (sits ? 4.9f : lit ? 6.5f : 2.6f) && front && G.Player.VisibleFrom(eye) && (G.World?.CanSee(eye, G.Player.EyePos) ?? true), hears = sits ? d < 3.4f && G.Player.NoiseLevel > .2f : d < 7f && G.Player.NoiseLevel > .45f; seen = sees || hears ? seen + (sits && G.Player.IsRunning ? 2f * dt : dt) : Mathf.Max(0f, seen - dt); if (seen < need) continue; seen = 0f; if (!Tucked && !asleep) { await Brings(b, p); last = b.Now; continue; } Sits = false; p.SpeedScale = .8f; p.Lethal = true; b.Sfx("lens", eye, .9f); p.State = PeekyState.Search; G.Enemies.MakeNoise(b.Me, .45f);
                }
            }
        }

        /// <summary>A ninety-nine-dollar version of his room, and somebody is doing his homework in it.</summary>
        static async Awaitable MyRoom(StoryContext c)
        {
            await c.Until(() => RoomOf(c.Me) == 14); await c.Until(() => !c.S.Speaking, 5f); await c.Say("c4_21_danny_01"); var seat = Seat() + Vector3.up * 1.1f; var look = new HoldMeter(.5f, 1f); await c.Until(() => look.Tick(RoomOf(c.Me) == 14 && c.Looking(seat, 18f), c.Dt) || !(G.World?.Prop(Bag) ?? false)); if (!(G.World?.Prop(Bag) ?? false)) return; /* only in the room itself; whoever has walked on is not held by it */ await c.Say("c4_21_danny_02");
            // he films it; the phone sinks; the chair stands the other way round
            var held = new HoldMeter(.8f, 1f); await c.Until(() => held.Tick(G.Player != null && G.Player.IsFilming && c.Looking(seat, 16f), c.Dt)); await c.Until(() => G.Player == null || !G.Player.IsFilming); await c.Until(() => Unseen(Seat(), 1.1f)); if (G.Enemies?.Mannequin(Sitter) is not { } m) return;
            float yaw = YawTo(Seat(), c.Me); m.Teleport(Seat(), yaw); if (G.World?.Prop(DeskChair) is { } chair) chair.transform.rotation = Quaternion.Euler(0f, yaw + 180f, 0f); if (G.World?.Prop(Bag) is { } bag) bag.transform.position = Seat() + Vector3.up * .92f - Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * .16f; c.Sfx("mannequin_scrape", Seat(), .7f);
        }

        static async Awaitable Closet(StoryContext c)
        {
            if (G.Layout == null || !G.Layout.Has(HideTwins.Way)) return; var door = StoryContext.Up(HideTwins.Way, 1.3f); bool inside = false; void In_(string id) { if (id == HideTwins.Way) inside = true; } Ev.HideChanged += In_; c.OnLeave(() => Ev.HideChanged -= In_);
            c.Beside(async b => { await b.Until(() => inside || b.Near(HideTwins.Way, .9f)); await b.Wait(1.2f); b.Sfx("cloth_move", door, .5f); await b.Wait(2.2f); b.Sfx("cloth_move", door, .2f); }); // one hanger turns once, and hangs still
            await c.Until(() => c.Near(HideTwins.Way, 2.4f) && c.Looking(door, 26f)); await c.Until(() => !c.S.Speaking, 6f); if (!c.NG || !c.Bark("bark_ngp_closet", 0f)) await c.Say("c4_21_danny_03"); if (!c.Get(SawCloset, false) || !c.First("closet_goes_down")) return; await c.Wait(.9f); await c.Until(() => !c.S.Speaking, 6f); await c.Say("c4_21_danny_05");
        }

        /// <summary>The kind of place he used most tonight is taken. Somebody sits there as he sits. It does nothing. It was there first.</summary>
        static async Awaitable Twin(StoryContext c)
        {
            bool his = c.Version("13") == "hide+";
            while (true)
            {
                await c.Wait(.5f); var a = his ? Taken() : HideTwins.At(G.Run?.Hides, G.Layout); if (a == null || G.Layout == null || !G.Layout.Has(a.Id)) continue; if (G.Player?.HidingIn == a.Id || !HidePlaces.IsFree(a.Id) || !Unseen(a.Pos, .9f) || Flat(a.Pos, c.Me) < 5f) continue; G.Enemies?.FillHide(a.Id); if (his) await Warm(c, a); return;
            }
        }
        /// <summary>The place in here that is like his. Whoever has hidden all night without ever being hunted there has one as well.</summary>
        static Layout.Anchor Taken() => HideTwins.At(G.Run?.Hides, G.Layout) ?? (G.Layout == null ? null : HideTwins.For(G.Run?.Hides?.Favourite(1), G.Layout) ?? HideTwins.For("rail", G.Layout));
        /// <summary>One hears it from some way off: somebody in there breathes as he breathes, and holds it when he comes too near. If he tries it all the same, his hand finds a sleeve with an arm in it, and it is closed again from inside. Every other place in these rooms is his.</summary>
        static async Awaitable Warm(StoryContext c, Layout.Anchor a)
        {
            var mouth = a.Pos + Vector3.up * Mathf.Max(.5f, a.Eye); bool touched = false; var try_ = c.Spot("taken_" + a.Id, mouth, "ui_player_hide_" + (a.Family == "cover" ? "any" : a.Family ?? "any"), _ => touched = true, 0f, 1.9f, true, () => !touched && G.Player is { HidingIn: null }); try_.NeedsHands = true;
            c.Beside(async b =>
            {
                await b.Until(() => touched); b.Sfx("cloth_move", mouth, .9f); G.Player?.Shake(.35f, .3f); G.World?.Stir(a.Pos, "figure"); await b.Wait(1.1f); b.Sfx("breath_in_close", mouth, .5f); await b.Wait(.7f); b.Sfx("curtain_close", mouth, .7f); b.Caption("cap_rings", mouth); G.World?.Stir(a.Pos, "figure");
            });
            bool told = false; while (true)
            {
                await c.Until(() => Flat(a.Pos, c.Me) < 9f && (touched ? Flat(a.Pos, c.Me) > 5f : Flat(a.Pos, c.Me) > 1.5f)); c.Sfx("breath_in_slow", mouth, .55f); if (!told) { told = true; c.Caption("cap_breath_close", mouth, 2.5f); } if (Flat(a.Pos, c.Me) < 5f) G.World?.Stir(a.Pos, "figure"); await c.Wait(1.7f); if (Flat(a.Pos, c.Me) < 1.5f) { await c.Wait(2.5f); continue; } c.Sfx("breath_out_slow", mouth, .6f); await c.Wait(2.1f);
            }
        }

        /// <summary>He lies under a bed, and the bed above him is being made. Then a hand comes down, finds a sleeve, and puts it back.</summary>
        static async Awaitable UnderTheBed(StoryContext c, House house)
        {
            string Bed() => G.Player?.HidingIn is { } id && G.Player.HideFamily == "under" && RoomOf(StoryContext.Pos(id)) is 2 or 6 or 14 or 15 ? G.Player.HidingIn : null;
            while (true)
            {
                await c.Until(() => Bed() != null && G.Player.HideSeconds > 4f); var p = G.Enemies?.Peeky; if (p == null) return; if (p.State is PeekyState.Chase or PeekyState.Search or PeekyState.Approach) { await c.Wait(1f); continue; } string bed = Bed(); var top = StoryContext.Up(bed, .55f); house.Busy = true;
                try
                {
                    p.Lethal = false; if (p.State == PeekyState.Dormant || p.Transform == null || Flat(p.Transform.position, top) > 8f && Unseen(p.Transform.position, .3f)) { var from = StoryContext.Pos(RoomOf(top) == 14 ? "home_landing" : "home_cross"); if (Flat(from, top) < 2f) from = StoryContext.Pos("home_entry"); p.Appear(from, YawTo(from, top), PeekyState.Lurk); p.Lethal = false; }
                    string did = null; void Did(string what) => did = what; Ev.PeekyDid += Did;
                    try
                    {
                        if (p.State == PeekyState.Caring) p.State = PeekyState.Lurk; /* the lamp can wait */ p.SpeedScale = .8f; p.Care("bed", top, 4f); await c.Until(() => did == "care_bed" || Bed() == null, 22f); if (did != "care_bed" || Bed() == null) { await c.Wait(2f); continue; } c.Sfx("mattress_dip", top, .9f); c.Sfx("cloth_move", top, .8f, .6f); c.Caption("c4_21_cap_02", top, 2.4f); Hum(c, top + Vector3.up, .5f); await c.Wait(4.2f); if (Bed() == null) continue;
                        p.Care("sleeve", c.Me + Vector3.up * .15f, 2.6f); await c.Until(() => did == "care_sleeve" || Bed() == null, 6f); if (Bed() == null) continue; c.Sfx("cloth_move", c.Me, .8f); G.Player?.Shake(.06f, .4f); await c.Until(() => did == "cared", 5f);
                    }
                    finally { Ev.PeekyDid -= Did; }
                    house.Busy = false; await c.Until(() => p.Transform == null || p.State == PeekyState.Dormant || Flat(p.Transform.position, c.Me) > 6f, 14f); await c.Until(() => !c.S.Speaking, 5f); if (!house.Tucked) await c.Say("c4_21_danny_04"); return; // once
                }
                finally { house.Busy = false; p.Lethal = true; }
            }
        }
    }
}
