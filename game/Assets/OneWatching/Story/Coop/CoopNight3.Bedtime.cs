using System;
using UnityEngine;
namespace OneWatching
{
    // co3.02. One is above with the rope and a lamp and sees into twenty rooms without lids. The other one is down there with the drum, and with somebody who puts the house to bed.
    public sealed partial class CoopNight3
    {
        const int Hooked = 1, HookedByHim = 2, HeCame = 4, Pillow = 8, Sky = 16, Hung3 = 32; const int Three = 1, WaitZ = 2, WaitD = 4, HeldD = 8, HeldZ = 16, Moved = 32; /** who is above: 1 Danny, 2 Zoe */ const string Up = "third_up"; static readonly int[] rooms = { 12, 6, 16, 11, 20, 15, 17, 2, 9, 13, 18, 19, 10, 7, 8, 14 }; static readonly string[] crowd = { "third_face_0", "third_face_1", "third_face_2", "third_face_3", "third_face_4", "third_face_5" };
        static BedRound round; static RopeHaul haul; static float hauled, atFoot; static OnePatience hookWait;
        /** whoever is left alone has to go up himself, even if it was the other one who held the rope */ static int Above(StoryContext c) { int n = c.Two.Num(Up) - 1; return Alone ? I : n >= 0 ? n : 0; } static bool haulAlone; static bool High(int who) => At(who) is { } p && p.y > 9.2f; static bool OnRoof(int who) => At(who) is { } p && p.y > 12.6f;
        static Beat Bedtime() => new PairBeat
        {
            Id = "co3.02_bedtime", Checkpoint = true, Building = "c4.09", Setup = BedSetup, End = c => { Gone(crowd); G.Enemies?.Peeky?.LookAt(null); }, Assume = c => { if (c.Decides) c.Two.Forget(TheDrum); },
            Steps = new[]
            {
                // 0: somebody goes up. Whoever is up first has the rope
                new PairStep { Enter = c => c.ObjectiveAt("co3_02_ui_04", RopeFoot), Danny = GoesUp, Zoe = GoesUp, Over = c => { bool a = High(0) && Plays(0), b = High(1) && Plays(1); return a != b || Alone && High(I); }, Done = (c, n) => n.Set(Up, (High(0) && Plays(0) || Alone && I == 0 ? 0 : 1) + 1) },
                // 1: three pulls. N: how far it is, in hundredths; M: the room he is in
                new PairStep { Enter = c => { hookWait = new OnePatience(); haul = new RopeHaul(haulAlone = Alone); haul.Set(c.Two.Num(N) / 100f); hauled = c.Two.Num(N) / 100f; round = new BedRound(rooms, c.Two.Num(M)); }, Danny = Pulls, Zoe = Pulls, Over = Rounds, Done = (c, n) => { n.Set(Bits, 0); } },
                // 2: the other one climbs. Somebody holds the ladder for him
                new PairStep { Enter = c => { atFoot = 0f; c.ObjectiveAt("co3_02_ui_04", High(I) ? AtRope : RopeFoot); }, Danny = Climbs3, Zoe = Climbs3, Over = Holding },
                // 3: over the gallery all of them look up
                new PairStep { Enter = c => c.ObjectiveAt("co3_02_ui_04", Hoist), Danny = Walks3, Zoe = Walks3, Over = c => AllAt(Hoist, 3.4f) },
                // 4: the last three metres
                new PairStep { Enter = c => c.ObjectiveAt("co3_02_ui_04", HoistTop), Danny = Hoists3, Zoe = Hoists3, Over = c => Is(c, Hung3) && (OnRoof(0) || !Plays(0)) && (OnRoof(1) || !Plays(1)) && (OnRoof(0) || OnRoof(1)), Done = (c, n) => { Free(c, n); n.Set(Up, 0); n.Forget(TheDrum); n.Rest = "roof_hatch"; } }
            }
        };
        static Vector3 LampOf(int n) => G.Layout != null && G.Layout.Lights.TryGetValue("lamp_home_" + n, out var l) && l.At.Count > 0 ? l.At[0] : HeStarts + Vector3.up; /** the floor of the shop under a point */ static Vector3 Low3(Vector3 at) { at.y = 5f; return at; }

        static void BedSetup(StoryContext c, int step)
        {
            Begin(c, step == 0 ? "home_entry" : step < 3 ? "cat_ladder_home" : "plant_ladder", step < 3 ? MusicState.Stalked : MusicState.Dread, step < 3); G.World?.PullLadder("ladder_home"); G.World?.Door("d_home_f")?.Open(c.Loading ? 0f : .2f); G.Things?.Take(Crank);
            G.World?.OwnPower("lamp_home_", step < 2); /* as in the night for one: they burn whatever the switchboard says */ for (int i = 1; i <= 20; i++) G.World?.SetLamps("home_" + i, step < 2 && i != 14, "peeky"); int up = Above(c); if (c.Loading) { if (step == 0) Here(c, RopeFoot + new Vector3(1.2f, 0f, -1.4f), 0f); else if (step < 3) { if (up == I) G.Player?.Teleport(AtRope, 0f); else G.Player?.Teleport(RopeFoot + new Vector3(1.4f, 0f, -.6f), 270f); } else if (step == 3) { G.Player?.Teleport(WayCat[0] + new Vector3(0f, 0f, I == up ? 1.6f : .2f), 0f); } else Here(c, Hoist, 90f, .3f); }
            Hears(c, (who, act) => { if (act == "hook") { Set(c, Hooked); if (hookWait != null) hookWait.Clear(); } else if (act == "chain") Set(c, Hung3); });
            Voices(c, (Three, L("co3_02_zoe_01", "co3_02_danny_01")), (WaitZ, L("co3_02_zoe_02")), (WaitD, L("co3_02_danny_02")), (HeldD, L("co3_02_danny_04", "co3_02_zoe_04")), (HeldZ, L("co3_02_zoe_05", "co3_02_danny_05")), (Moved, L("co3_03_zoe_01", "co3_03_danny_01")));
            Drum3(c, step); if (step <= 1) HeStands(c, Low3(LampOf(rooms[c.Two.Num(M) % rooms.Length])), 0f, PeekyState.Caring); else if (step > 2) HeGoes(); if (step < 3) RoomTwo(c);
        }
        /// <summary>The drum on its rope, on the grating between the two, on the chain: wherever the step has it.</summary>
        static void Drum3(StoryContext c, int step)
        {
            var hold = Holder(c, "drum_up", RopeFoot); var g = Thing(c, "drum_winch", RopeFoot, 0f, "drum_up"); if (g) { g.transform.SetParent(hold, true); } var rope = Block(c, "rope_up", RopeFoot, Vector3.one * .02f, Chalk, shape: PrimitiveType.Cylinder); var at = step < 2 ? RopeFoot : step == 2 ? RopeTop : Hoist; float along = 0f;
            c.Beside(async b =>
            {
                while (hold)
                {
                    int s = b.Two.Beat == b.S.Beat.Id ? b.Two.Step : step; Vector3 to; if (s <= 1) { hauled = b.Decides && haul != null ? haul.Work : follow.Tick(b.Dt, b.Two.Num(N) / 100f); to = Vector3.Lerp(RopeFoot, RopeTop, hauled / (Alone ? 2f : 3f)); } else if (s == 2) to = RopeTop; else if (s == 3) { along = Mathf.Max(along, Between3(b)); to = AlongCat(along); } else to = Is(b, Hung3) ? HoistTop + new Vector3(1.6f, 0f, 0f) : Hoist + new Vector3(1.2f, 0f, 0f);
                    at = (at - to).sqrMagnitude > 36f ? to : Vector3.MoveTowards(at, to, 2.6f * b.Dt); hold.position = at; if (rope) { bool hangs = s <= 1 && Is(b, Hooked); rope.gameObject.SetActive(hangs || s == 4); Vector3 low = at + Vector3.up * .8f, top = s == 4 ? HoistTop + new Vector3(1.6f, 2.2f, 0f) : RopeTop + Vector3.up * 1.8f; rope.position = (low + top) * .5f; rope.rotation = Quaternion.FromToRotation(Vector3.up, top - low); rope.localScale = new Vector3(.025f, (top - low).magnitude * .5f, .025f); } await b.Frame();
                }
            });
        }
        static readonly Follows follow = new(1f / RopeHaul.Seconds);
        /// <summary>Metres along the walkway at which a body stands.</summary>
        static float OnCat(Vector3 p) { float best = float.MaxValue, at = 0f, sum = 0f; for (int i = 1; i < WayCat.Length; i++) { Vector3 a = WayCat[i - 1], d = WayCat[i] - a; float len = d.magnitude, k = Mathf.Clamp(Vector3.Dot(p - a, d / len), 0f, len), off = Flat(p, a + d / len * k); if (off < best) { best = off; at = sum + k; } sum += len; } return at; }
        static Vector3 AlongCat(float m) { for (int i = 1; i < WayCat.Length; i++) { float len = (WayCat[i] - WayCat[i - 1]).magnitude; if (m <= len || i == WayCat.Length - 1) return Vector3.Lerp(WayCat[i - 1], WayCat[i], m / len); m -= len; } return Hoist; }
        /** it lies on the grating between the first and the second */ static float Between3(StoryContext c) { float a = At(0) is { } p && p.y > 9f ? OnCat(p) : -1f, b = At(1) is { } q && q.y > 9f ? OnCat(q) : -1f; if (a < 0f) return Mathf.Max(0f, b - 1f); if (b < 0f) return Mathf.Max(0f, a - 1f); return Mathf.Max(0f, Mathf.Min((a + b) * .5f, Mathf.Min(a, b) + 1.6f)); }

        static async Awaitable GoesUp(StoryContext c)
        {
            c.ObjectiveAt("co3_02_ui_04", RopeFoot); bool first = I == 0 || Alone; if (Auto && first) await BotTo(c, AtRope, 1.2f); else if (Auto) await BotTo(c, StoryContext.Pos("hide_home_hamper") + Vector3.right, 1.6f); await c.Until(() => false);
        }
        /// <summary>The rope, the lamp, the hook. Everything the one below hears of it is heard by somebody else as well.</summary>
        static async Awaitable Pulls(StoryContext c)
        {
            c.Beside(b => Bedside(b)); while (true) { await PullsAs(c, Above(c) == I); await c.Frame(); } // the one above can drop out, and then the one below is the one above
        }
        static async Awaitable PullsAs(StoryContext c, bool above)
        {
            bool Mine() => Above(c) == I == above; float clicks = 0f; int pulls = haul?.Done ?? 0; c.ObjectiveAt(above ? "co3_02_ui_03" : "co3_02_ui_02", above ? AtRope : RopeFoot, above ? "co3_02_ui_03_hint" : null);
            if (above)
            {
                using var rope = Place("third_rope", () => RopeTop + Vector3.up * 1.1f, "co3_02_ui_05", () => Is(c, Hooked)); if (Auto) c.Beside(b => HaulBot(b, rope)); float said = 0f; if (c.Two.Num(N) == 0) Say(c, Three);
                while (Mine())
                {
                    bool on = rope.Gripped; Haul(on); clicks += on ? c.Dt : 0f; if (on && clicks > 1.6f) { clicks = 0f; c.Sfx("rope_haul", RopeTop + Vector3.up, .9f); G.Player?.Shake(.02f, .3f); } int now = Pulled(c); if (now > pulls) { pulls = now; c.Sfx("crank_catch", RopeTop, .8f); rope.LetGo(); c.S.Progress(); }
                    // his lamp on the floor below: a spot the other one can read
                    said += c.Dt; if (said > 25f && Spot3(I) is { } p && Two && !Holds(1 - I) && Flat(p, Him.Position) < 6f) { said = -60f; Say(c, I == 0 ? WaitD : WaitZ); } await c.Frame();
                }
                Haul(false); return;
            }
            using var hook = Place("third_hook", () => RopeFoot + Vector3.up * .9f, "co3_02_ui_06", () => !Is(c, Hooked) && hauled < .02f, once: false, used: _ => { c.Sfx("crank_catch", RopeFoot + Vector3.up, .9f); c.Anim("hand_reach", .2f); Do(c, "hook"); }); if (Auto) c.Beside(b => HideBot(b, hook)); await c.Until(() => !Mine());
        }
        /** whole pulls. Not a hair before the pawl has caught: whoever lets go then loses half of it */ static int Pulled(StoryContext c) => c.Decides && haul != null ? haul.Done : c.Two.Num(N) / 100;
        static async Awaitable HaulBot(StoryContext c, StorySpot rope) { while (Above(c) == I) { if (!High(I)) await BotTo(c, AtRope, 1.2f); await c.Until(() => Is(c, Hooked) || Above(c) != I || !High(I)); if (!High(I)) continue; using (c.Goal("wait", "third_hums")) await c.Until(() => c.Two.Num(T) == 1, 20f); int at = Pulled(c); using (c.Goal("hold", rope.Id, rope.Focus, 1.4f)) await c.Until(() => Pulled(c) > at || Above(c) != I, 14f); await c.Wait(1f); } }
        static async Awaitable HideBot(StoryContext c, StorySpot hook) { while (Above(c) != I) { if (!Is(c, Hooked)) await BotUses(c, hook, () => Is(c, Hooked) || Above(c) == I); using (c.Goal("hide", "hide_home_hamper", StoryContext.Pos("hide_home_hamper"), 1.2f)) await c.Until(() => !Is(c, Hooked) || Above(c) == I, 60f); } }
        /** where the light of his lamp meets the floor of the shop, or null */ static Vector3? Spot3(int who) { if (!Torch(who) || !High(who)) return null; var eye = EyeOf(who); var way = LookOf(who); if (way.y > -.2f) return null; var p = eye + way * ((eye.y - 5f) / -way.y); return Flat(p, eye) < 26f ? p : null; }

        /// <summary>Where it is decided: his round, the pull that is heard, the lamp that stands still for too long, the bed somebody lies in.</summary>
        static readonly LampSpot spot3 = new(); static TuckedIn tucked; static float near3, breath3;
        static float swapped;
        static bool Rounds(StoryContext c)
        {
            int up = Above(c), low = 1 - up; swapped = !Alone && !High(up) && High(low) && Plays(low) ? swapped + c.Dt : 0f; if (swapped > 3f) { swapped = 0f; c.Two.Set(Up, low + 1); return false; } // they have changed places: the rope belongs to whoever stands at it
            if (round == null || haul == null || Waits3) return false; if (Alone != haulAlone) { haul = new RopeHaul(haulAlone = Alone); haul.Set(c.Two.Num(N) / 100f); round = new BedRound(rooms, c.Two.Num(M)); } if (Alone && c.Two.Num(Up) != I + 1) c.Two.Set(Up, I + 1); bool hooked = Is(c, Hooked), pulls = Holds(up) && High(up);
            if (hookWait.Tick(c.Dt, !hooked && High(up), Alone, c.Two.Refusals) && !Seen(RopeFoot)) { Set(c, Hooked); Set(c, HookedByHim); c.Sfx("crank_catch", RopeFoot + Vector3.up, .7f); }
            var cue = haul.Tick(c.Dt, hooked, pulls); int n = Mathf.RoundToInt(haul.Work * 100f); if (n / 5 != c.Two.Num(N) / 5 || haul.Up) Num(c, N, n); if (cue != HaulCue.None && (cue & HaulCue.Click) != 0) round.Hears(RopeFoot, RopeHaul.Noise); if ((cue & HaulCue.Slips) != 0) { c.Sfx("mg_crank_slip", RopeTop, .8f); round.Hears(RopeFoot, .9f); }
            if (spot3.Tick(c.Dt, Spot3(up)) && spot3.Time < 60f && Spot3(up) is { } lamp) round.Hears(lamp, 1f, true); if (Plays(low) && Noise(low) > .5f && At(low) is { } l && l.y < 9f) round.Hears(l, Noise(low));
            int was = round.Now; bool off = round.Tick(c.Dt); if (off) { G.World?.SetLamps("home_" + was, false, "peeky"); } Num(c, M, round.Index); Num(c, T, round.Hums ? 1 : 0); var he = He; if (he == null || !he.Transform) { HeStands(c, HeStarts, 0f, PeekyState.Caring); return haul.Up; }
            Vector3 to = round.Called ? round.CalledTo : LampOf(round.Now); to = Low3(to); if (Plays(low) && Hides(low) is { } bed && bed.StartsWith("hide_bed", StringComparison.Ordinal) && !Is(c, Pillow)) { tucked ??= new TuckedIn(); if (round.In > 4f || Is(c, HeCame)) { to = StoryContext.Pos(bed); if (Flat(he.Transform.position, to) < 1.7f) { if (!Is(c, HeCame)) { Set(c, HeCame); he.Care("tuck", to + Vector3.up * .6f, 6f); } bool still = Noise(low) < .06f; if (!tucked.Tick(c.Dt, still)) { Set(c, HeCame, false); Catches(c, low, "peeky_bed"); } else if (tucked.Done) { Set(c, Pillow); c.Sfx("pillow_beat", to, .7f); } } } } else tucked = null;
            near3 -= c.Dt; if (near3 <= 0f) { near3 = .8f; if (Flat(he.Transform.position, to) > 1.3f) { he.SpeedScale = round.Called ? 1.2f : .85f; he.LeadTo(to); } else if (!round.Called && he.State != PeekyState.Caring) he.Care(round.Hums ? "bed" : "lamp", to + Vector3.up * .6f, 3f); }
            // whoever stands in the open where he comes to look is found. Without haste: at arm's length, after a breath
            bool open = Plays(low) && Hides(low) == null && At(low) is { } q && q.y < 9f && Flat(q, he.Transform.position) < 1.5f; breath3 = open ? breath3 + c.Dt : 0f; if (breath3 > .7f) { breath3 = 0f; Catches(c, low, "peeky_bedtime"); } return haul.Up;
        }
        /// <summary>What both hear of it: he hums, and then he does not. The lamp goes out.</summary>
        static async Awaitable Bedside(StoryContext c)
        {
            bool hums = false; int room = -1, loop = -1; try { while (true) { int r = rooms[Mathf.Clamp(c.Two.Num(M), 0, rooms.Length - 1)]; bool now = c.Two.Num(T) == 1; var at = He?.Transform ? He.Transform.position + Vector3.up * 1.6f : LampOf(r); if (r != room) { room = r; if (room > 0) c.Sfx("bed_tuck", LampOf(r), .6f); } if (now != hums) { hums = now; if (hums) { loop = c.LoopAt("tuck_hum", at, .7f, 22f); c.Caption("cap_hum_three", at, 2f); } else { G.Audio?.StopLoop(loop, .4f); loop = -1; c.Sfx("lamp_cord", at, .7f); c.Caption("co_cap_hum_stops", at, 1.8f); } } await c.Wait(.1f); } } finally { if (loop >= 0) G.Audio?.StopLoop(loop, .3f); }
        }
        /// <summary>Only from above, and only on the machine of whoever is above: two in the double bed of room two, tucked in to the chin, facing each other. From below the bed is empty, and warm.</summary>
        static void RoomTwo(StoryContext c)
        {
            var bed = LampOf(2); G.Layout.Hide.TryGetValue("hide_bed_2", out var place); if (place != null) bed = place.Pos; bed.y = 5f; Transform a = null, b_ = null; Transform Head(Vector3 at, Color cloth, Color hair) { var h = Holder(c, "sleeper", at); Block(c, "head", Vector3.zero, Vector3.one * .23f, Chalk, h, PrimitiveType.Sphere); Block(c, "hair", new Vector3(0f, .03f, -.05f), new Vector3(.27f, .24f, .24f), hair, h, PrimitiveType.Sphere); Block(c, "body", new Vector3(0f, -.03f, -.75f), new Vector3(.42f, .2f, 1.15f), cloth, h, PrimitiveType.Capsule, Quaternion.Euler(90f, 0f, 0f)); return h; }
            a = Head(bed + new Vector3(-.3f, .72f, .45f), new Color(.45f, .06f, .06f), new Color(.45f, .06f, .06f)); b_ = Head(bed + new Vector3(.3f, .72f, .45f), new Color(.5f, .5f, .48f), new Color(.05f, .42f, .42f)); a.rotation = Quaternion.Euler(0f, 24f, 0f); b_.rotation = Quaternion.Euler(0f, -24f, 0f); bool warm = false;
            c.Beside(async b => { while (a && b_) { bool see = b.Me.y > 9.2f; if (a.gameObject.activeSelf != see) { a.gameObject.SetActive(see); b_.gameObject.SetActive(see); } if (!see && !warm && Flat(b.Me, bed) < 1.6f && b.Me.y < 9f) { warm = true; b.Sfx("cloth_move", bed + Vector3.up * .6f, .5f); G.Player?.Shake(.03f, .3f); } await b.Wait(.05f); } });
        }

        static bool Holding(StoryContext c)
        {
            int low = 1 - Above(c); if (Alone || !Plays(low)) { atFoot += c.Dt; return atFoot > 5f; } bool climbs = At(low) is { } p && p.y > 6.2f && p.y < 9.4f && Flat(p, RopeFoot) < 2.5f; if (climbs && He is { } he) { if (!Is(c, Sky)) { Set(c, Sky); if (He.State == PeekyState.Dormant || !He.Visible) he.Appear(HeHolds, 0f, PeekyState.Display); else { he.Teleport(HeHolds, 0f); he.State = PeekyState.Display; } he.Lethal = false; he.SetPose("reach", .4f); } } // he does not come after them
            if (High(low) && Is(c, Sky)) { Say(c, low == 0 ? HeldD : HeldZ); atFoot += c.Dt; if (atFoot > 1.5f && He is { } q) { q.SetPose("wave_low", .5f); } return atFoot > 7f; } return High(low) && (atFoot += c.Dt) > 6f;
        }
        static async Awaitable Climbs3(StoryContext c) { bool heard = false; if (Auto) c.Beside(b => BotStays(b, AtRope, 2f)); while (true) { if (Is(c, Sky) && !heard) { heard = true; c.Sfx("ladder_hold", HeHolds + Vector3.up * 1.2f, .9f); G.Player?.Shake(.03f, .5f); } await c.Frame(); } }

        /// <summary>One behind the other, eighty metres. For twenty seconds the street lies open below, and nobody follows.</summary>
        static async Awaitable Walks3(StoryContext c)
        {
            if (c.Decides) { HeGoes(); for (int i = 0; i < crowd.Length; i++) Figure(c, crowd[i], Faces[i], 0f, "stand"); } if (Auto) c.Beside(b => BotStays(b, Hoist, 2f)); float still = 0f, scrape = 0f; Vector3 was = c.Me;
            while (true)
            {
                if (c.Decides) { for (int i = 0; i < crowd.Length; i++) if (G.Enemies?.Mannequin(crowd[i]) is { } m && m.Transform) { int w = At(0) is { } p && At(1) is { } q ? (Flat(p, m.Transform.position) < Flat(q, m.Transform.position) ? 0 : 1) : Plays(0) ? 0 : 1; if (At(w) is { } eye) m.TurnHeadTo(eye + Vector3.up * 1.5f); } bool both = Two && Him.Speed < .15f && Flat(c.Me, was) < .02f && c.Me.y > 9f && South(c.Me) > -9f; still = both ? still + c.Dt : 0f; if (still > 1.8f) Say(c, Moved); }
                float speed = Flat(c.Me, was) / Mathf.Max(.001f, c.Dt); was = c.Me; scrape += speed > .5f ? c.Dt : 0f; if (scrape > 1.7f) { scrape = 0f; c.Sfx("drum_knock", AlongCat(Between3(c)), .3f); } await c.Frame();
            }
        }
        static async Awaitable Hoists3(StoryContext c)
        {
            Thing(c, "folded_stack", HoistTop + new Vector3(.7f, .02f, .5f), 0f, "rag"); Block(c, "rag_yellow", StoryContext.Pos("roof_hatch") + new Vector3(-.5f, .06f, 0f), new Vector3(.3f, .02f, .22f), Yellow); using var chain = Place("third_chain", () => Hoist + new Vector3(1.2f, 1.2f, 0f), "co3_02_ui_05", () => !Is(c, Hung3)); float t = 0f, click = 0f; if (Auto) c.Beside(async b => { if (I == Above(b) || Alone) await BotHolds(b, chain, () => Is(b, Hung3)); await b.Until(() => Is(b, Hung3)); while (true) { await b.Until(() => !OnRoof(I)); await BotTo(b, HoistTop, 1.6f); await b.Wait(.5f); } });
            while (true) { bool on = chain.Gripped; Haul(on); if (on) { t += c.Dt; click -= c.Dt; if (click <= 0f) { click = .7f; c.Sfx("chain_run", Hoist + Vector3.up * 1.5f, .6f); } if (t > 5f && !Is(c, Hung3)) { chain.LetGo(); Do(c, "chain"); t = 0f; c.Sfx("drum_set", HoistTop, .8f); } } await c.Frame(); }
        }
    }
}
