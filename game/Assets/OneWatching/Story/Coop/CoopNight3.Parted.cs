using System;
using UnityEngine;
namespace OneWatching
{
    // co3.05. One is out there with a car and a horn, one is in here with the dark way. Up on the roof a hand is held out; it may be taken, and let go of at every step.
    public sealed partial class CoopNight3
    {
        const int HandGone = 1, HandOn = 2, HornOn = 4, LampsLit = 8, DoorSheet1 = 16, DoorSheet2 = 32, Ran = 64, InCar = 128, Away3 = 256, HasCrank = 512; const int Landed = 1, StairsZ = 2, StairsD = 4; /** the leg he leads on, 0 to 2 */ const string Leg = "third_leg", Turned = "third_turn"; static readonly string[] sheets = { "third_sheet_1", "third_sheet_2" };
        static Beat OutAndIn() => new PairBeat
        {
            Id = "co3.05_out_there_in_there", Checkpoint = true, Building = "c5.01", Setup = PartedSetup, End = c => { Gone(sheets); }, Assume = c => { if (!c.Decides) return; if (c.Two.Num(Out) == 0) c.Two.Set(Out, 1); c.Two.Set(Leg, 0); },
            Steps = new[]
            {
                // N: what is done at the front, as bits. M: blows on the chain. A: how far the car has rolled, in thousandths
                new PairStep { Enter = c => { KeepWay(c); came = false; offered = waits05 = alone05 = hornAt = lost = 0f; passes[0] = passes[1] = 0; inside[0] = inside[1] = false; stop05 = 0; vacuum = monkeys = false; }, Danny = Parted, Zoe = Parted, Over = Both05, Done = (c, n) => { Free(c, n); n.Set(Leg, 0); n.Rest = "main_doors"; } }
            }
        };
        static float calls, offered, waits05, alone05, hornAt, lost; static readonly int[] passes = new int[2]; static readonly bool[] inside = new bool[2]; static int stop05; static bool vacuum, monkeys, leading; /** he has stood before the hand: until then his machine loads, or he is on his way, and that is no refusal */ static bool came;
        static FrontWork Front(StoryContext c) => (FrontWork)c.Two.Num(N); static bool Did(StoryContext c, FrontWork f) => (Front(c) & f) == f; static FrontDoor front05; static RoadCar car05; static Vector3[] LegOf(int leg) => leg <= 0 ? HandRoof : leg == 1 ? HandPlant : HandStreet;
        static Vector3 CarNow(float way) => Vector3.Lerp(CarAt, LotLine, way);

        static void PartedSetup(StoryContext c, int step)
        {
            int outer = Outer(c); Begin(c, outer == I ? "spawn_main" : "roof_hatch", MusicState.None, false); Deck(c, true, true); SeatTo(Winch.Turns); G.World?.PullLadder("ladder_exit"); G.World?.LightAs("c5.01"); c.LoopAt("wind_13m_loop", R(10f, 24f) + Vector3.up, .5f, 40f);
            Outside(c, c.Two.Num(Turned)); if ((c.Loading || outer == I && Mathf.Abs(c.Me.y) > .3f) && G.Player != null) { if (outer == I) G.Player.Teleport(ChairDown + new Vector3(0f, 0f, -.8f), 180f); else G.Player.Teleport(WindA + new Vector3(-.3f, 0f, .4f), 90f); }
            if (Did(c, FrontWork.Chain)) front05.ChainDown(); if (Did(c, FrontWork.Leaves)) front05.Open(FrontDoor.Gap, 0f); G.Things?.Place(Crank); G.Things?.Need(Crank, "shutter_shaft"); // it hangs at the information desk again: he puts things back
            foreach (var (at, i) in new[] { (Sheet1, 0), (Sheet2, 1) }) { var g = Thing(c, "tall_sheeted", at, i * 90f, "sheet_" + i, "chair_sheeted"); int k = i; if (g) c.Beside(async b => { await b.Until(() => Is(b, k == 0 ? DoorSheet1 : DoorSheet2)); if (g) g.SetActive(false); }); }
            for (int i = 0; i < 30; i++) Thing(c, i % 3 == 0 ? "windup_robot" : "windup_duck", Monkeys + new Vector3(i % 6 * .3f - .7f, 0f, i / 6 * .3f - .6f), 90f + i * 7 % 30, "monkey_" + i);
            Apart3(c, outer); WatchTheEnd(c); Hears(c, (who, act) => Told05(c, who, act));
            Voices(c, (Landed, L(outer == 0 ? "co3_05_danny_01" : "co3_05_zoe_01")), (StairsZ, L("co3_05_zoe_02", "co3_05_danny_02")), (StairsD, L("co3_05_danny_03", "co3_05_zoe_03"))); if (c.Decides) { leading = false; if (!Is(c, HandGone)) { HeStands(c, HandRoof[0], Yaw(HandRoof[0], WindA), PeekyState.Perform, false, true); He?.SetPose("offer_hand", .6f); } }
        }
        /// <summary>The front as both sides have it: the forecourt, the steel, the chain, the car.</summary>
        static void Outside(StoryContext c, int turns) { front05 = FrontDoor.Set(c, true, false); G.World?.Despawn("door_red_hand"); Kit.Floor(c, G0(0f, 51f), new Vector3(26f, .4f, 20f)); /* the lot has no floor of its own as far out as the car gets */ G.World?.Shutter("d_main")?.Set(turns, false, ShutterDial.Full); car05 = new RoadCar(c, "car_mom", CarNow(c.Two.Num(A) / 1000f), Vector3.back, "car_l car_r"); PlanLamps.Set(FrontDoor.High, Is(c, LampsLit) ? 1f : 0f); }

        /// <summary>One side each. Whoever wakes up, or comes back over the line, on the wrong side of the steel is put where he belongs; and through the steel nobody is touched.</summary>
        static void Apart3(StoryContext c, int outer)
        {
            if (G.Coop is { } o) { o.BehindSteel = (CoopRole)outer; c.OnLeave(() => { if (G.Coop != null) G.Coop.BehindSteel = null; }); }
            c.Beside(async b => { while (true) { if (G.Player is { Dead: false } p && Plays(I)) { float s = South(b.Me); /* the place to rest is still up at the hatch: from there nobody comes out to the car again */ if (outer == I && (s < 23.2f || b.Me.y > 3f)) p.Teleport(OutThere, 0f); else if (outer != I && b.Me.y < 3f && s > 25f && through6 <= 0f) p.Teleport(Shaft + new Vector3(0f, 0f, .7f), 180f); } await b.Frame(); } });
        }

        static void Told05(StoryContext c, int who, string act)
        {
            var s = c.Two; void F(FrontWork f) => s.Set(N, s.Num(N) | (int)f); void B(int bit, bool on) => s.Set(Bits, on ? s.Num(Bits) | bit : s.Num(Bits) & ~bit);
            switch (act)
            {
                case "key": F(FrontWork.Key); break; case "trunk": F(FrontWork.Trunk); break; case "bar": F(FrontWork.Bar); break; case "jack": F(FrontWork.Jack); break; case "leaves": F(FrontWork.Leaves); break; case "wedge": F(FrontWork.Wedged); break;
                case "blow": s.Set(M, Mathf.Min(ChainBlows.Blows, s.Num(M) + 1)); G.Enemies?.MakeNoise(Shaft, 1f, who == I ? "player" : "partner"); hornAt = 6f; if (s.Num(M) >= ChainBlows.Blows) F(FrontWork.Chain); break;
                case "horn1": B(HornOn, true); break; case "horn0": B(HornOn, false); break; case "lamps1": B(LampsLit, true); break; case "lamps0": B(LampsLit, false); break; case "in": B(InCar, true); break; case "out": B(InCar, false); break;
                case "take": if ((s.Num(Bits) & HandGone) == 0) B(HandOn, true); break; case "let": B(HandOn, false); B(HandGone, true); break; case "crank": B(HasCrank, true); break;
                default: if (act.StartsWith("way", StringComparison.Ordinal) && int.TryParse(act.Substring(3), out int w)) { s.Set(A, Mathf.Clamp(w, 0, 1000)); if (w >= 1000) { s.Set(LastHour.Left, 1 - who + 1); LastHour.Set(s, LastFacts.CarPastLine); } } else if (act.StartsWith("turn", StringComparison.Ordinal) && int.TryParse(act.Substring(4), out int t)) s.Set(Turned, Mathf.Clamp(t, 0, 39)); break;
            }
        }

        // ---- where it is decided
        static bool Both05(StoryContext c)
        {
            if (Waits3) return false; int outer = Outer(c), inner = 1 - outer; bool here = Plays(inner), gone = !here && Alone; // gone: only the one outside is left, and somebody else is on the stairs
            bool sits = inner == I ? G.Coop is { Caught: true } : G.Coop is { PartnerCaught: true }; calls = sits && hornAt > 0f ? calls + c.Dt : 0f; if (calls > 1.2f) { calls = 0f; G.Coop.LetsGo(); } if (Is(c, HornOn)) { hornAt = 8f; if ((waits05 += c.Dt) > .8f) { waits05 = 0f; Loud(c, Shaft, 1f, outer); } }
            if (Alone && outer != I) { if (Is(c, InCar | HornOn)) Set(c, InCar | HornOn, false); /* he has gone out of the night with his hand on the horn */ alone05 += c.Dt; if (alone05 > 11f && !Seen(AtChain)) { alone05 = 0f; var f = Front(c); if (!Did(c, FrontWork.Jack)) c.Two.Set(N, (int)(f | FrontWork.Key | FrontWork.Trunk | FrontWork.Bar | FrontWork.Jack)); else if (!Did(c, FrontWork.Chain)) Told05(c, outer, "blow"); else Told05(c, outer, Did(c, FrontWork.Leaves) ? "wedge" : "leaves"); } }
            if (!Is(c, HandGone)) { Offers(c, inner, gone); return false; } Hunts(c, inner, gone); Passing(c, inner);
            bool ready = Did(c, FrontWork.All & ~FrontWork.Bar); bool stands = gone || IsAt(inner, Shaft, 1.9f) && (Is(c, HasCrank) || inner == I && G.Things?.Has(Crank) == true || inner != I && G.Things?.Where(Crank) == ThingAt.Other); return ready && stands && !Is(c, InCar);
        }
        /** he never draws: when the other one is further behind than this he stands still */ const float HandWaits = 1.9f; /** and only so far away has a hand been let go of without a finger opening */ const float HandTears = 4.2f;
        /// <summary>His hand, politely. He waits ten seconds before he comes after anybody.</summary>
        static void Offers(StoryContext c, int inner, bool gone)
        {
            var he = He; int leg = c.Two.Num(Leg); if (he == null || gone) { Set(c, HandGone); HeGoes(); return; } if (he.State is PeekyState.Lurk or PeekyState.Chase or PeekyState.Search or PeekyState.Approach) { he.State = PeekyState.Perform; he.Lethal = false; he.SetPose(leading ? "hold_hand_walk" : "offer_hand", .3f); } /* eyes that meet do not call him off: he holds it out */ if (leading) return; var way = LegOf(leg);
            if (Is(c, HandOn)) { offered = 0f; leading = true; c.Beside(b => Leads(b, inner, leg)); return; }
            if (he.State == PeekyState.Dormant || !he.Transform) { HeStands(c, way[0], 0f, PeekyState.Perform, false, true); he.SetPose("offer_hand", .5f); } if (At(inner) is not { } p || p.sqrMagnitude < .01f) return; /* his machine still loads */ offered += c.Dt; float off = Flat(p, he.Transform.position); if (!came && off < 9f && Mathf.Abs(p.y - he.Transform.position.y) < 3f) { came = true; offered = 0f; } if (offered > 45f || came && (offered > 10f && off > 5.5f || offered > 2f && off > 12f)) { Set(c, HandGone); offered = 0f; if (leg == 0) HeGoes(); }
        }
        static async Awaitable Leads(StoryContext c, int inner, int leg)
        {
            var he = He; var way = LegOf(leg); try
            {
                he.SetPose("hold_hand_walk", .4f); he.Lethal = false; bool Held3() => Is(c, HandOn) && Plays(inner) && At(inner) is { } p && Flat(p, he.Transform.position) < HandWaits; float waited = 0f; await c.Race(b => Glides(b, he.Transform, 1.25f, Held3, way), async b => { while (Is(b, HandOn)) await b.Frame(); });
                if (!Is(c, HandOn)) { while (waited < 10f) { waited += c.Dt; await c.Frame(); } if (leg < 2) HeGoes(); else { he.State = PeekyState.Search; } Set(c, HandGone); return; }
                if (leg == 2) { Fact(c, LastFacts.Stayed, inner); await c.Wait(5f); return; } Set(c, HandOn, false); c.Two.Set(Leg, leg + 1); he.Teleport(LegOf(leg + 1)[0], Yaw(LegOf(leg + 1)[0], LegOf(leg + 1)[1])); he.SetPose("offer_hand", .4f);
            }
            finally { leading = false; }
        }
        /// <summary>He undoes the way. One lamp after another, always toward Home; a horn, a blow on a chain, and he stops and goes to the front.</summary>
        static void Hunts(StoryContext c, int inner, bool gone)
        {
            var he = He; if (he == null || gone) return; if (!(At(inner) is { } p)) return; if (he.State == PeekyState.Dormant) { if (p.y < 9f && Plays(inner)) { var from = HisRound[0]; if (Flat(from, p) < 14f) from = HisRound[3]; HeStands(c, from, 0f, PeekyState.Lurk, true); stop05 = 0; } return; }
            hornAt = Mathf.Max(0f, hornAt - c.Dt); var at = he.Transform.position; bool floor = Mathf.Abs(p.y - at.y) < 2f, sees = floor && Plays(inner) && Hides(inner) == null && Flat(p, at) < (Torch(inner) ? 13f : Noise(inner) > .4f ? 9f : 4.5f) && G.World.CanSee(at + Vector3.up * 1.7f, p + Vector3.up * 1.1f); near3 -= c.Dt;
            if (hornAt > 0f) { if (near3 <= 0f) { near3 = 1f; he.Lethal = false; he.SpeedScale = 1.1f; if (he.State == PeekyState.Chase) he.State = PeekyState.Lurk; if (Flat(at, HeFront) > 1.4f) he.LeadTo(HeFront); } return; }
            if (sees) { lost = 0f; he.Lethal = true; /* eyes that meet have put him into the chase already, and harmless as his hand had left him he would only stand in the way */ if (he.State != PeekyState.Chase) he.State = PeekyState.Chase; return; } if (he.State == PeekyState.Chase && (lost += c.Dt) < 5f) return; if (he.State == PeekyState.Chase) { he.State = PeekyState.Lurk; G.Coop?.PeekyLost(); }
            if (near3 > 0f) return; near3 = 1f; var to = HisRound[stop05 % HisRound.Length]; if (Flat(at, to) > 1.5f) { he.SpeedScale = .9f; if (he.State != PeekyState.Caring) he.LeadTo(to); } else { he.Care("lamp", to + Vector3.up * 1.4f, 2.4f); Num(c, T, stop05 % HisRound.Length + 1); stop05++; near3 = 3.4f; }
        }
        /// <summary>What stands on the way: two sheets, and the second time somebody has got up from under them; a vacuum once; thirty monkeys for whoever runs.</summary>
        static void Passing(StoryContext c, int inner)
        {
            if (At(inner) is not { } p) return; for (int i = 0; i < 2; i++) { var s = i == 0 ? Sheet1 : Sheet2; bool now = Close(p, s, 3.2f); if (now && !inside[i]) passes[i]++; inside[i] = now; int bit = i == 0 ? DoorSheet1 : DoorSheet2; if (passes[i] >= 2 && !now && !Is(c, bit) && !Seen(s)) { Set(c, bit); Figure(c, sheets[i], s, Yaw(s, p), "stand", MannequinState.Stalker, true); } }
            if (!vacuum && p.y > 4f && p.y < 6f && South(p) < 9f) { vacuum = true; G.World?.Hazards?.SpawnVacuum("gallery_s"); } if (!monkeys && Close(p, Monkeys, 2.6f) && Noise(inner) > .35f) { monkeys = true; Set(c, Ran); Loud(c, Monkeys, .8f, inner); }
        }

        // ---- both machines
        static async Awaitable Parted(StoryContext c) { bool outer = Outer(c) == I; c.Beside(Hears05); if (outer) await OutThere05(c); else await InHere05(c); }
        /// <summary>The horn, the chain, the monkeys, the lamps: heard on either side of the steel, each from his own.</summary>
        static async Awaitable Hears05(StoryContext c)
        {
            int horn = -1, blows = c.Two.Num(M), round = 0; bool lamps = Is(c, LampsLit), ran = Is(c, Ran), chain = Did(c, FrontWork.Chain), leaves = Did(c, FrontWork.Leaves), walks = false; bool outer = Outer(c) == I; if (!outer) foreach (var z in new[] { "exit_corridor", "concourse_f", "concourse_g" }) c.Power(z, 0f, .5f);
            try
            {
                while (true)
                {
                    bool h = Is(c, HornOn); if (h && horn < 0) { horn = c.LoopAt(outer ? "car_horn_out_loop" : "car_horn_in_loop", outer ? car05.Place(0f, 1.4f, .8f) : ChainAt + Vector3.up, 1f, 70f); } else if (!h && horn >= 0) { G.Audio?.StopLoop(horn, .08f); horn = -1; }
                    if (c.Two.Num(M) > blows) { blows = c.Two.Num(M); c.Sfx("chain_blow", ChainAt + Vector3.up, 1f); c.S.Progress(); } if (!chain && Did(c, FrontWork.Chain)) { chain = true; c.Beside(b => front05.ChainFalls(b)); } if (!leaves && Did(c, FrontWork.Leaves)) { leaves = true; c.Sfx("door_leaf_pull", ChainAt + Vector3.up); front05.Open(); }
                    if (lamps != Is(c, LampsLit)) { lamps = !lamps; PlanLamps.Set(FrontDoor.High, lamps ? 1f : 0f); if (outer) c.Sfx("switch_click", car05.Place(-.4f, .4f, .9f), .7f); } if (!ran && Is(c, Ran)) { ran = true; c.LoopAt("monkey_loop", Monkeys + Vector3.up * .2f, .8f, 26f); }
                    int r = c.Two.Num(T); if (r != round) { round = r; if (r > 0) { c.Sfx("lamp_cord", HisRound[r - 1] + Vector3.up * 1.5f, .6f); c.Power("concourse_g", .12f + r * .05f, 1f); } } bool w = Is(c, HandOn); if (w != walks && !Is(c, HandGone)) { walks = w; if (w) { c.Music(MusicState.Flashback, 2.5f); foreach (var z in new[] { "exit_corridor", "concourse_f", "concourse_g", "entrance", "plant" }) c.Power(z, .75f, 1.6f); } }
                    if (walks && Is(c, HandGone)) { walks = false; c.Music(MusicState.Dread, .6f); foreach (var z in new[] { "exit_corridor", "concourse_f", "concourse_g", "entrance", "plant" }) c.Power(z, 0f, .5f); c.Sfx("light_row_off", c.Me + Vector3.up * 3f, .7f); } // the lamps go out behind him
                    float way = c.Two.Num(A) / 1000f; if (!outer) car05.At.position = Vector3.MoveTowards(car05.At.position, CarNow(way), 3f * c.Dt); await c.Frame();
                }
            }
            finally { if (horn >= 0) G.Audio?.StopLoop(horn, .1f); }
        }

        // ---- outside
        static async Awaitable OutThere05(StoryContext c)
        {
            if (Is(c, InCar)) Do(c, "out"); if (Is(c, HornOn)) Do(c, "horn0"); /* whoever drops out at the wheel comes back beside the car, and nobody sits in it until he gets in again */ c.Music(MusicState.None, 3f); Say(c, Landed); var head = HeadOver(c); void Goal05() => c.ObjectiveAt("co3_05_ui_01", Did(c, FrontWork.Jack) ? AtChain : CarAt, "co3_05_ui_01_hint"); Goal05(); bool drives = false, honks = false, looked = false; float up = 0f, sent = 0f; Pinned seat = null; var drive = new DriveOut(); drive.Set(c.Two.Num(A) / 1000f); var blows = new ChainBlows(); blows.Set(c.Two.Num(M)); int engine = -1; Thing(c, "car_key", car05.Place(-.85f, 1.45f, .62f), 0f, "key_on_tire"); bool key = Did(c, FrontWork.Key); Vector3 eyeIn() => car05.Place(-.36f, -.1f, 1.12f);
            void Once(string id, Func<Vector3> at, string text, FrontWork gives, FrontWork needs, string act, string sfx) => Place(c, id, at, text, () => !drives && !Did(c, gives) && Did(c, needs), once: false, used: _ => { c.Sfx(sfx, at(), .9f); c.Anim("hand_reach", .2f); Do(c, act); c.S.Progress(); c.Beside(async b => { await b.Wait(.6f); Goal05(); }); /* goes with the scene: caught within that half second, there is no scene left to set a task in */ });
            Once("third_key", () => car05.Place(-.85f, 1.45f, .62f), "ui_player_take_car_key", FrontWork.Key, FrontWork.None, "key", "keys_jingle"); Once("third_trunk", () => car05.Place(0f, -2.3f, .95f), "co3_05_ui_06", FrontWork.Trunk, FrontWork.Key, "trunk", "car_door_open"); Once("third_bar", () => car05.Place(.25f, -2.1f, .8f), "co3_05_ui_07", FrontWork.Bar, FrontWork.Trunk, "bar", "handle_ground"); Once("third_jack", () => car05.Place(-.3f, -2.1f, .8f), "co3_05_ui_08", FrontWork.Jack, FrontWork.Bar, "jack", "handle_ground");
            Once("third_leaves", () => ChainAt + Vector3.up * 1.1f, "co3_05_ui_10", FrontWork.Leaves, FrontWork.Chain, "leaves", "handle_ground"); Once("third_wedge", () => ChainAt + new Vector3(.8f, .4f, 0f), "co3_05_ui_11", FrontWork.Wedged, FrontWork.Leaves, "wedge", "door_wedge");
            using var chain = Place("third_chain_hit", () => ChainAt + Vector3.up * 1.05f, "co3_05_ui_09", () => !drives && Did(c, FrontWork.Bar) && !Did(c, FrontWork.Chain)); using var horn = Place("third_horn", () => drives ? car05.Place(-.36f, .55f, .85f) : car05.Place(-.8f, .3f, 1f), "co3_05_ui_03", () => Did(c, FrontWork.Key)); using var lamps = Place("third_lamps", () => drives ? car05.Place(-.1f, .6f, .75f) : car05.Place(-.8f, .75f, .85f), "co3_05_ui_04", () => Did(c, FrontWork.Key), used: _ => Do(c, Is(c, LampsLit) ? "lamps0" : "lamps1"));
            using var getIn = Place("third_get_in", () => car05.Place(-.85f, -.25f, .95f), "co3_05_ui_12", () => !drives && Did(c, FrontWork.Key), used: _ => { drives = true; Do(c, "in"); c.Sfx("car_door", car05.Place(-.8f, 0f, 1f)); seat = new Pinned(c, () => car05.Beside(0)); engine = c.Loop("car_idle_loop", car05.At, .6f, 30f); c.Sfx("car_start", car05.Place(0f, 1.4f, .7f)); c.Loop("belt_chime_loop", car05.At, .35f, 4f); car05.Wipe(true); });
            using var go = Place("third_drive", () => (G.Player?.EyePos ?? eyeIn()) + car05.At.forward * 1.2f + Vector3.up * .05f, "co3_05_ui_05", () => drives); go.Anywhere = true; using var getOut = Place("third_get_out", () => (G.Player?.EyePos ?? eyeIn()) - car05.At.right * .8f, "ui_player_leave", () => drives && !drive.Rolls, used: _ => { drives = false; Do(c, "out"); seat?.Let(car05.Beside(0)); seat = null; G.Audio?.StopLoop(engine, .5f); car05.Wipe(false); c.Sfx("car_door", car05.Beside(0) + Vector3.up); }); getOut.Anywhere = true;
            if (Auto) c.Beside(b => OutBot(b, chain, getIn, getOut, go, horn, () => drives));
            while (true)
            {
                bool hits = chain.Gripped; if (blows.Tick(c.Dt, hits)) { c.Anim("push", .1f); G.Player?.Shake(.09f, .2f); Do(c, "blow"); if (blows.Off) { chain.LetGo(); Goal05(); } } bool on = horn.Gripped; if (on != honks) { honks = on; Do(c, on ? "horn1" : "horn0"); } if ((drives || Close(c.Me, car05.Place(-.8f, .3f), 2.2f)) && Did(c, FrontWork.Key) && GameInput.Down(GameAction.Flashlight)) Do(c, Is(c, LampsLit) ? "lamps0" : "lamps1");
                if (drives) { drive.Tick(c.Dt, go.Gripped); car05.At.position = CarNow(drive.Way); G.Audio?.LoopParam(engine, .6f + (drive.Rolls ? .3f : 0f), 1f + (drive.Rolls ? .25f : 0f)); seat?.Eye(eyeIn()); if ((sent += c.Dt) > .25f && (drive.Rolls || drive.Past)) { sent = 0f; Do(c, "way" + Mathf.FloorToInt(drive.Way * 1000f)); if (drive.Past) { await c.Until(() => false); } } }
                if (!key && Did(c, FrontWork.Key)) { key = true; G.World?.Despawn("vision_key_on_tire"); } if (head && head.gameObject.activeSelf) { head.rotation = Quaternion.LookRotation(c.Me - head.position); if (!looked && G.Player != null && G.Player.GazeAngle(head.position) < 11f) { up += c.Dt; if (up > .7f && Is(c, HandGone) && At(1 - I) is { } h && h.y < 11f) { looked = true; Say(c, I == 0 ? StairsZ : StairsD); } } else if (looked && G.Player != null && G.Player.GazeAngle(head.position) > 60f && (up += c.Dt) > 6f) head.gameObject.SetActive(false); }
                await c.Frame();
            }
        }
        static async Awaitable OutBot(StoryContext c, StorySpot chain, StorySpot getIn, StorySpot getOut, StorySpot go, StorySpot horn, Func<bool> sits)
        {
            async Awaitable Outs() { while (sits()) using (c.Goal("interact", getOut.Id, getOut.Focus, 2f)) await c.Until(() => !sits(), 8f); } async Awaitable Use3(string id, Vector3 at, FrontWork f) { while (!Did(c, f)) { await Outs(); using (c.Goal("interact", id, at, 1.3f)) await c.Until(() => Did(c, f) || sits(), 25f); } }
            await Use3("third_key", car05.Place(-.85f, 1.45f, .62f), FrontWork.Key); if (BotPlan.Tonight is { Drives: true }) { while (!sits()) using (c.Goal("interact", getIn.Id, getIn.Focus, 1.3f)) await c.Until(sits, 25f); using (c.Goal("look", "third_road", LotLine + Vector3.up)) await c.Wait(1f); while (true) using (c.Goal("hold", go.Id, default, 9f)) await c.Wait(13.5f); }
            await Use3("third_trunk", car05.Place(0f, -2.3f, .95f), FrontWork.Trunk); await Use3("third_bar", car05.Place(.25f, -2.1f, .8f), FrontWork.Bar); await Use3("third_jack", car05.Place(-.3f, -2.1f, .8f), FrontWork.Jack);
            while (!Did(c, FrontWork.Chain)) { await Outs(); await BotHolds(c, chain, () => Did(c, FrontWork.Chain) || sits()); } await Use3("third_leaves", ChainAt + Vector3.up * 1.1f, FrontWork.Leaves); await Use3("third_wedge", ChainAt + new Vector3(.8f, .4f, 0f), FrontWork.Wedged); while (true)
            {
                bool sat() => G.Coop is { PartnerCaught: true }; int led = c.Two.Num(Leg); using (c.Goal("wait", "third_friend_" + led)) await c.Until(() => sat() || sits() || c.Two.Num(Leg) != led); if (!sat()) { await Outs(); continue; } // he can hear the horn
                await c.Wait(3f); while (sat()) using (c.Goal("hold", horn.Id, horn.Focus, 1.3f)) await c.Until(() => !sat(), 12f);
                while (sits()) using (c.Goal("interact", getOut.Id, getOut.Focus, 2f)) await c.Until(() => !sits(), 8f); // the horn can be reached from the seat as well
            }
        }

        // ---- inside
        static async Awaitable InHere05(StoryContext c)
        {
            c.ObjectiveAt("co3_05_ui_02", AtHatch, "co3_05_ui_02_hint"); int leg = c.Two.Num(Leg); var hold = new FreshHold(2f); bool led = false, crank = false; float ahead = 0f, turns = c.Two.Num(Turned), sent = turns; Thing(c, "rag_yellow", R(23.4f, 6f), 0f, "rag_hatch");
            using var hand = Place("third_hand", () => He?.Transform ? He.Transform.position + He.Transform.forward * .4f + Vector3.up : Vector3.down * 99f, "co3_06_ui_04", () => !Is(c, HandGone) && He is { Visible: true }, 2.3f); using var shaft = Place("third_shaft", () => StoryContext.Pos("shutter_shaft") + Vector3.up * 1.1f, "co3_04_ui_06", () => G.Things?.Has(Crank) == true); if (Auto) c.Beside(b => InBot(b, hand, shaft));
            while (true)
            {
                int now = c.Two.Num(Leg); if (now != leg) { leg = now; led = false; hold.Clear(); hand.LetGo(); await Passage(c, leg); hand.LetGo(); /* a press in the dark does not count: it would be one that is never fresh */ }
                if (led && He?.Transform && Mathf.Abs(He.Transform.position.y - c.Me.y) > 2.2f && (ahead += c.Dt) < 12f) { await c.Frame(); continue; } ahead = 0f; // he is at the next place already, and the word of it is still on the line
                hand.Range = led ? HandTears : 2.3f; bool offers = !Is(c, HandGone) && He?.Transform && Flat(He.Transform.position, c.Me) < (led ? HandTears : 2.6f); /* a step of the stairs or a word that comes late over the line is not letting go */ var cue = hold.Tick(c.Dt, offers, hand.Gripped, false); if ((cue & HoldCue.Closes) != 0) { c.Sfx("hand_take", He.Transform.position + Vector3.up, .8f); G.Player?.Shake(.03f, .3f); } if ((cue & HoldCue.Goes) != 0) { led = true; Do(c, "take"); } if ((cue & HoldCue.Let) != 0 && led) { led = false; Do(c, "let"); }
                if (led && He?.Transform) { var to = He.Transform.position - c.Me; to.y = 0f; if (to.magnitude > 1.1f) G.Player?.Pull(to.normalized * Mathf.Min(1.7f, (to.magnitude - 1f) * 3f)); }
                if (!crank && G.Things?.Has(Crank) == true) { crank = true; Do(c, "crank"); c.ObjectiveAt("co3_05_ui_02", Shaft, "co3_05_ui_02_hint"); } else if (!crank && c.Me.y < 9f) { crank = false; if (hinted != 1) { hinted = 1; c.ObjectiveAt("co3_05_ui_02", CrankHook, "co3_05_ui_02_hint"); } } if (c.Me.y > 9f) hinted = 0;
                if (shaft.Gripped && turns < 39f) { turns = Mathf.Min(39f, turns + 1.4f * c.Dt); if (Mathf.FloorToInt(turns) > Mathf.FloorToInt(sent)) { sent = turns; c.Sfx("mg_ratchet", Shaft + Vector3.up, .7f); Do(c, "turn" + Mathf.FloorToInt(turns)); G.World?.Shutter("d_main")?.Set(turns, false, ShutterDial.Full); } } await c.Frame();
            }
        }
        static int hinted;
        /// <summary>Down the ladder he goes first and holds it; the dead lift stands open and lit. Nobody has to climb with one hand.</summary>
        static async Awaitable Passage(StoryContext c, int leg) { var at = LegOf(leg)[0] + new Vector3(.9f, 0f, .5f); await c.Fade(1f, .4f); c.Sfx(leg == 1 ? "ladder_hold" : "lift_ding", c.Me + Vector3.up, .8f); G.Player?.Teleport(at, Yaw(at, LegOf(leg)[1])); await c.Wait(leg == 1 ? .8f : 1.6f); await c.Fade(0f, .7f); }
        static async Awaitable InBot(StoryContext c, StorySpot hand, StorySpot shaft)
        {
            if (BotPlan.Tonight is { HoldsOn: true }) while (!Is(c, HandGone)) { int leg = c.Two.Num(Leg); if (He?.Transform && Flat(He.Transform.position, c.Me) > 1.7f) using (c.Goal("goto", "third_way", He.Transform.position, 1.6f)) await c.Until(() => !He?.Transform || Flat(He.Transform.position, c.Me) < 1.7f, 12f); using (c.Goal("wait", "third_lets_go")) await c.Wait(1.2f); while (c.Two.Num(Leg) == leg && !Is(c, HandGone)) { float t = 0f, press = -.3f; GameInput.ClearToggle(GameAction.Interact); using (new StoryContext.GoalScope(c.S, new BotGoal { Kind = "hold", Id = hand.Id, Target = hand.Focus, Radius = 2f, Travels = true, Keeps = true })) while (c.Two.Num(Leg) == leg && !Is(c, HandGone) && (t < 70f || hand.Gripped)) { t += c.Dt; if (He?.Transform) G.Player?.AimAt(hand.Focus); press = hand.Gripped ? 0f : press > 1.5f ? -.3f : press + c.Dt; G.Player?.BotPress("Interact", press >= 0f && (hand.Gripped || G.Player.InFocus?.Id == hand.Id)); await c.Frame(); } G.Player?.BotPress("Interact", false); } }
            async Awaitable Roof(Vector3 at, float r) { if (c.Me.y > 9f) using (c.Goal("goto", "third_way", at, r)) await c.Until(() => c.Near(at, r) || c.Me.y < 9f); } /* caught up there he wakes down in the house, and no way leads up again */ if (c.Me.y > 12f) { if (South(c.Me) > 15f) { await Roof(DeckTop, 1.2f); await Roof(R(10f, 12f), 1.2f); } await Roof(AtHatch, 1.6f); } while (G.Things?.Has(Crank) != true) using (c.Goal("interact", Crank, (G.Things?.HookPos(Crank) ?? CrankHook) + Vector3.up * .2f, 1.4f)) await c.Until(() => G.Things?.Has(Crank) == true, 60f); await BotTo(c, Shaft, 1.2f); while (true) using (c.Goal("hold", shaft.Id, shaft.Focus, 1.3f)) await c.Wait(20f);
        }
    }
}
