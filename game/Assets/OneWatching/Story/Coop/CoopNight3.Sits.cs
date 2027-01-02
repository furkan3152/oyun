using System;
using UnityEngine;
namespace OneWatching
{
    // co3.04. One sits, one winds. Nobody is asked, nothing counts down. Whoever sits can get up until the first half turn; whoever winds is soon not alone with it.
    public sealed partial class CoopNight3
    {
        const int GravelSteps = 1, HeWindsToo = 2, Shut3 = 4, HeCrosses = 8, SitterIsFigure = 16; const int YouGo = 1, AskD = 2, AskZ = 4; const string Sitter = "third_sitter";
        static Winch winch; static TwoSeats seats; static float nobody, dawn, turned3; static readonly Follows turns3 = new(Winch.Turns / Winch.Seconds);
        static Beat WhoSits() => new PairBeat
        {
            Id = "co3.04_who_sits", Checkpoint = true, Building = "c4.10", Setup = SitsSetup, End = c => { Gone(Sitter); }, Assume = c => { if (!c.Decides) return; c.Two.Set(Out, 1); },
            Steps = new[]
            {
                // 0: the last time face to face with a drum between them
                new PairStep { Goal = "co3_04_ui_04", Job = night => new PairJob("third_hang", 1, 4f, refusals: night.Refusals), First = () => WindA, Second = () => WindB, FirstDoes = "co2_04_ui_02", SecondDoes = "co2_04_ui_02", Reach = 1.5f, Cue = (c, cue) => { if ((cue & JobCue.Done) != 0) { c.Sfx("drum_set", WinchAt + Vector3.up * .8f); c.Sfx("hoist_knock", WinchAt, .8f); } }, Danny = Bot04, Zoe = Bot04 },
                // 1: N: turns in hundredths. M: who sits beside the letters, 1 Danny, 2 Zoe
                new PairStep { Enter = c => { c.ObjectiveAt("co3_04_ui_04", ChairUp); if (c.Loading && c.Decides) LastHour.Undo(c.Two); KeepWay(c); winch = new Winch(); winch.Set(c.Two.Num(N) / 100f, Is(c, HeWindsToo)); seats = new TwoSeats(); nobody = dawn = 0f; }, Danny = OnDeck, Zoe = OnDeck, Over = Turning, Done = (c, n) => { n.Set(Out, Mathf.Max(0, n.Sits) + 1); n.Sits = -1; Free(c, n); n.Rest = "roof_hatch"; } }
            }
        };
        static async Awaitable BotToDeck(StoryContext c) { if (South(c.Me) > 16.6f) return; if (OwnDeck && (South(c.Me) < 12.4f || c.Me.y < 13.2f)) await BotTo(c, HandRoof[2], .9f); await BotTo(c, DeckTop, 1.6f); } // to the foot of the boards, and over them
        static async Awaitable Bot04(StoryContext c) { if (Auto) { await BotToDeck(c); c.Beside(BotBack); } await c.Until(() => false); } /** caught, and made ready again at the hatch: over the boards once more */ static async Awaitable BotBack(StoryContext c) { while (true) { await c.Until(() => Plays(I) && c.Me.y > 12.5f && South(c.Me) < 15f && G.Coop is not { Caught: true } && G.Coop is not { PartnerCaught: true }); await BotToDeck(c); } } // over the boards first: no map of the building knows them

        static void SitsSetup(StoryContext c, int step)
        {
            Begin(c, "roof_hatch", MusicState.None, false); Deck(c, step > 0, true); c.LoopAt("wind_13m_loop", R(10f, 24f) + Vector3.up, .7f, 60f); if (c.Decides && step == 0) c.Two.Sits = -1; if (!Is(c, HeWindsToo)) HeGoes(); if (c.Loading) Here(c, step == 0 ? HoistTop : DeckTop, 180f); G.World?.LightAs("c4.10");
            if (step == 0) { var g = Thing(c, "drum_winch", HoistTop + new Vector3(1.6f, 0f, 0f), 0f, "drum_deck"); if (g) { c.Beside(async b => { await b.Until(() => b.Two.Step > 0); if (g) g.SetActive(false); if (rig is { } r && !r.Drum) { var k = Deck3Drum(b); r.Drum = k; } }); var here = WinchAt + new Vector3(0f, 0f, 1.1f); if (g) g.transform.position = here; } } // he has carried it out here for them, and the winch, and has laid the boards
            WatchTheEnd(c); Hears(c, (who, act) =>
            {
                switch (act)
                {
                    case "sit": if (c.Two.Sits < 0 && Letters(c, who) == false) c.Two.Sits = who; break;
                    case "up": if (c.Two.Sits == who && winch is { Open: true }) c.Two.Sits = -1; Num(c, M, c.Two.Num(M) & ~(1 << who)); break;
                    case "letters": if (c.Two.Sits != who && !Is(c, HeCrosses)) Num(c, M, c.Two.Num(M) | 1 << who); break;
                }
            });
            Voices(c, (YouGo, L("co3_04_danny_03", "co3_04_zoe_03")), (AskD, L("co3_04_danny_04", "co3_04_zoe_04")), (AskZ, L("co3_04_zoe_05", "co3_04_danny_05"))); Prints.Put(c, null, ("co1_08_sign_01", ChairUp + new Vector3(.8f, 1.1f, .2f), 2.2f));
            if (c.Decides && Is(c, HeWindsToo)) HeStands(c, WindB, Yaw(WindB, WindA), PeekyState.Perform, false, true);
        }
        static Transform Deck3Drum(StoryContext c) { var h = Holder(c, "winch_drum", WinchAt + Vector3.up * .72f); var g = Thing(c, "drum_winch", h.position, 0f, "winch_spool"); if (!g) { Block(c, "spool", Vector3.zero, new Vector3(.6f, .35f, .6f), Wood, h, PrimitiveType.Cylinder, Quaternion.Euler(0f, 0f, 90f)); return h; } var b = Bounds_(g); g.transform.localScale *= .72f / Mathf.Max(.2f, Mathf.Max(b.size.x, b.size.y, b.size.z)); g.transform.rotation = Quaternion.Euler(0f, 0f, 90f); g.transform.position += h.position - Bounds_(g).center; g.transform.SetParent(h, true); return h; }
        static bool Letters(StoryContext c, int who) => (c.Two.Num(M) >> who & 1) != 0;

        /// <summary>Where it is decided.</summary>
        static bool Turning(StoryContext c)
        {
            if (winch == null || seats == null || Waits3) return false; int s = c.Two.Sits, w = s < 0 ? -1 : 1 - s; dawn += c.Dt;
            if (Is(c, HeCrosses)) return false; bool a = Letters(c, 0) || Alone && I == 1 && Letters(c, 1), b = Letters(c, 1) || Alone && I == 0 && Letters(c, 0); if (seats.Tick(c.Dt, a && s < 0, b && s < 0)) { Set(c, HeCrosses); c.Beside(HeSitsDown); return false; }
            bool mine = Holds(I) && IsAt(I, WindA, 2.2f); if (Alone && s < 0 && mine && Letters(c, I) == false) { c.Two.Sits = s = 1 - I; w = I; Set(c, SitterIsFigure); } // nobody is left to sit: the figure in his clothes straps itself in, looking straight ahead
            nobody = s < 0 && !a && !b ? nobody + c.Dt : 0f; if (nobody > 40f) Say(c, YouGo);
            bool winds = w >= 0 && Holds(w) && IsAt(w, WindA, 2.4f), round = w >= 0 && Plays(w) && Angle(w, WinchAt + Vector3.up * .8f) > 105f; bool sat = s >= 0 && (Plays(s) || Is(c, SitterIsFigure) || !Two); var cue = winch.Tick(c.Dt, sat, winds, round && !winch.Him); int n = Mathf.RoundToInt(winch.Turn * 100f); if (Mathf.Abs(n - c.Two.Num(N)) >= 6 || winch.Down) Num(c, N, n);
            if ((cue & WinchCue.Shut) != 0) Set(c, Shut3); if ((cue & WinchCue.Steps) != 0) Set(c, GravelSteps); if ((cue & (WinchCue.HeSits | WinchCue.HeWinds)) != 0) { Set(c, HeWindsToo); } if (Is(c, HeWindsToo) && He is { State: PeekyState.Dormant }) { turned3 += c.Dt; HeStands(c, WindB, Yaw(WindB, WindA), PeekyState.Perform, false, turned3 > 2.5f); He?.SetPose("sit", 0f); Num(c, Number, 0); } if (He is { State: PeekyState.Perform } he && w >= 0 && At(w) is { } p && Angle(w, he.Transform.position + Vector3.up * 1.1f) < 14f) he.SetPose("wave_low", .8f);
            if ((cue & WinchCue.Asks) != 0) Say(c, s == 0 ? AskD : AskZ); return winch.Down;
        }
        /// <summary>He comes across the gravel, asks with a bow, and sits down in the chair himself.</summary>
        static async Awaitable HeSitsDown(StoryContext c)
        {
            var he = He; if (he == null) { Fact(c, LastFacts.HeSat); return; } he.Appear(HandRoof[2], 180f, PeekyState.Perform); he.Lethal = false; await Glides(c, he.Transform, 1.15f, () => true, HandRoof[1], R(11.4f, 20.8f)); he.SetPose("wave_low", .5f); await c.Wait(2.6f); await Glides(c, he.Transform, .9f, () => true, R(10.6f, 22.9f), ChairUp); he.Teleport(ChairUp, 180f); he.SetPose("sit", .4f); await c.Wait(2.4f); Fact(c, LastFacts.HeSat);
        }
        /// <summary>He goes where no map of the building helps him: over boards, up to a hatch. Slowly, with a step to every half metre.</summary>
        static async Awaitable Glides(StoryContext c, Transform body, float speed, Func<bool> on, params Vector3[] way)
        {
            float step = 0f; foreach (var to in way) while (body && (body.position - to).sqrMagnitude > .01f) { if (!on()) { await c.Frame(); continue; } var was = body.position; var p = Vector3.MoveTowards(was, to, speed * c.Dt); p.y = Boards(p, to.y); float y = Yaw(was, to); if (He?.Transform == body) He.Teleport(p, Mathf.MoveTowardsAngle(body.eulerAngles.y, y, 220f * c.Dt)); else body.SetPositionAndRotation(p, Quaternion.Euler(0f, y, 0f)); step += speed * c.Dt; if (step > .62f) { step = 0f; c.Sfx("gravel_step", p, .6f); } if (Flat(p, to) < .05f) break; await c.Frame(); }
        }
        /** how high the boards are there */ static float Boards(Vector3 p, float flat) { if (flat < 12f || !OwnDeck || Mathf.Abs(p.x - 10f) > 1.2f) return flat; float z = South(p); return z < 12.6f || z > 17.45f ? flat : z < 14.75f ? Mathf.Lerp(13f, 14.15f, (z - 12.6f) / 2.15f) : z < 15.35f ? 14.15f : Mathf.Lerp(14.15f, 13f, (z - 15.35f) / 2.1f); }

        /// <summary>Both machines, the whole step: the chair, the crank, the letters; and what only the one in the chair sees, or only the one at the crank.</summary>
        static async Awaitable OnDeck(StoryContext c)
        {
            float turn = c.Two.Num(N) / 100f, click = turn, gravel = 0f; Pinned pinned = null; bool sits = false, rests = false, bird = false; Transform head = null, pair = null; string plan = BotPlan.Tonight is { ForTwo: true } tonight ? tonight.OnRoof : "role"; int ratchet = -1; bool saw = false;
            using var seat = Place("third_seat", () => ChairUp + Vector3.up * .6f, "co3_04_ui_05", () => c.Two.Sits < 0 && !sits && !rests && !Is(c, HeCrosses), once: false, used: _ => Do(c, "sit")); using var crank = Place("third_crank", () => WindA + new Vector3(.35f, .75f, 0f), "co3_04_ui_06", () => !sits && !rests && (c.Two.Sits >= 0 || Alone) && !Is(c, HeCrosses), 2.1f);
            using var la = Place("third_letters", () => (I == 0 ? LettersA : LettersB) + Vector3.up * .5f, "co3_04_ui_07", () => !sits && !rests && c.Two.Sits != I && !Is(c, HeCrosses), used: _ => Do(c, "letters")); using var up = new StorySpot("third_get_up", () => (G.Player?.EyePos ?? c.Me) + (G.Player?.LookDir ?? Vector3.forward), () => StoryContext.T("co3_04_ui_08")) { Once = false, Anywhere = true, When = () => rests && !Is(c, HeCrosses) || sits && turn < Winch.HalfTurn, Used = _ => Do(c, "up") }.Add();
            if (Auto) c.Beside(b => DeckBot(b, plan, seat, crank, la));
            while (true)
            {
                turn = c.Decides && winch != null ? winch.Turn : turns3.Tick(c.Dt, c.Two.Num(N) / 100f); SeatTo(turn); bool nowSits = c.Two.Sits == I, nowRests = Letters(c, I);
                if (nowSits != sits) { sits = nowSits; if (sits) { pinned = new Pinned(c, () => turn > 15f || c.Two.Num(Out) == I + 1 ? ChairDown : ChairUp + new Vector3(-1f, 0f, 1f)); c.Sfx("strap_creak", ChairUp + Vector3.up * .6f, .8f); c.Anim("sit_idle", .3f); } else { pinned?.Let(turn > 15f || c.Two.Num(Out) == I + 1 ? ChairDown : ChairUp + new Vector3(-1f, 0f, 1f)); /* the scene empties the chair as well, when it is down: then he gets off on the ground */ pinned = null; c.Anim("idle", .3f); } }
                if (nowRests != rests) { rests = nowRests; if (rests) { var at = I == 0 ? LettersA : LettersB; pinned = new Pinned(c, () => at + Vector3.forward * .5f); pinned.Eye(at + Vector3.up * .82f); c.Sfx("gravel_step", at, .7f); c.Anim("sit_idle", .3f); } else { pinned?.Let((I == 0 ? LettersA : LettersB) + Vector3.forward * .5f); pinned = null; c.Anim("idle", .3f); } }
                if (sits) { pinned.Eye(SeatAt(turn) + Vector3.up * 1.28f); if (head == null && turn > Winch.HeAt) head = HeadOver(c); if (head) { head.gameObject.SetActive(turn < 12.5f || saw); if (turn >= 12.5f && !saw && G.Player != null && !G.Player.InGaze(head.position, 40f)) { saw = true; pair = TwoWind(c); } head.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(c.Me - head.position, Vector3.right).normalized + Vector3.down * .2f); } }
                if (pair) pair.localRotation = Quaternion.Euler(Mathf.Sin(turn * Mathf.PI * 2f) * 9f, 0f, 0f);
                Haul(crank.Gripped); if (rig?.CrankB && rig.CrankB.gameObject.activeSelf != Is(c, HeWindsToo)) { rig.CrankB.gameObject.SetActive(!rig.CrankB.gameObject.activeSelf); if (!sits) { c.Sfx("weight_back", WinchAt + Vector3.up * .7f, .7f); c.Caption("co_cap_lighter", WinchAt + Vector3.up, 2.4f); } }
                if (Mathf.FloorToInt(turn * 2f) > Mathf.FloorToInt(click * 2f)) c.Sfx("mg_ratchet", sits ? c.Me + Vector3.up * 3f : WinchAt + Vector3.up * .7f, sits ? .35f : .7f); click = turn; if (sits && ratchet < 0 && turn > .6f) ratchet = c.LoopAt("strap_creak", c.Me + Vector3.up, .25f, 8f);
                if (!sits && Is(c, GravelSteps) && !Is(c, HeWindsToo)) { gravel -= c.Dt; if (gravel <= 0f) { gravel = .75f; c.Sfx("gravel_step", c.Me - (G.Player?.LookDir ?? Vector3.forward) * 3f, .6f); } }
                if (!bird && (c.Decides ? dawn : 0f) > 95f) { bird = true; c.Sfx("bird_first", R(20f, 20f) + Vector3.up * 3f, .5f); } if (Is(c, SitterIsFigure) && c.Decides) { var m = Figure(c, Sitter, SeatAt(turn), 180f, "sit"); m?.Teleport(SeatAt(turn), 180f); }
                await c.Frame();
            }
        }
        static async Awaitable DeckBot(StoryContext c, string plan, StorySpot seat, StorySpot crank, StorySpot letters)
        {
            await BotToDeck(c); c.Beside(BotBack); bool sit = plan == "sit" || plan == "role" && I == 0 && !Alone; if (plan == "letters") { await BotUses(c, letters, () => Letters(c, I)); using (c.Goal("wait", "third_letters_rest")) await c.Until(() => false); }
            if (sit) while (true) { if (c.Two.Sits != I) { await BotTo(c, ChairUp + new Vector3(-1f, 0f, 1f), .9f); await BotUses(c, seat, () => c.Two.Sits == I); } using (c.Goal("look", "third_edge", ChairUp + Vector3.up * 2f)) await c.Until(() => c.Two.Sits != I); await c.Wait(1f); } /* who has got up sits down again */
            await BotTo(c, WindA, 1f); await c.Until(() => c.Two.Sits >= 0 || Alone); await BotHolds(c, crank, () => winch is { Down: true } || c.Two.Num(N) >= 1590);
        }
        /// <summary>For the one in the chair, and only for him: over the edge the head of his friend, very still.</summary>
        static Transform HeadOver(StoryContext c)
        {
            var h = Holder(c, "head_over", R(10.75f, 24.05f) + Vector3.up * 1.25f); bool zoe = I == 0; Color hair = zoe ? new Color(.05f, .42f, .42f) : new Color(.45f, .06f, .06f), cloth = zoe ? new Color(.5f, .5f, .48f) : new Color(.45f, .06f, .06f); Block(c, "face", Vector3.zero, new Vector3(.2f, .25f, .22f), Chalk, h, PrimitiveType.Sphere); Block(c, "hair", new Vector3(0f, .03f, -.04f), new Vector3(.27f, .27f, .25f), hair, h, PrimitiveType.Sphere); Block(c, "shoulder", new Vector3(0f, -.28f, -.16f), new Vector3(.42f, .2f, .22f), cloth, h, PrimitiveType.Capsule, Quaternion.Euler(0f, 0f, 90f)); Block(c, "arm", new Vector3(.3f, -.2f, .02f), new Vector3(.09f, .28f, .09f), cloth, h, PrimitiveType.Capsule, Quaternion.Euler(0f, 0f, 60f)); return h;
        }
        /** and then two outlines against the sky, winding in time */ static Transform TwoWind(StoryContext c) { var h = Holder(c, "two_wind", R(10f, 23.2f) + Vector3.up * 1.2f); foreach (float x in new[] { -1f, 1f }) { Block(c, "outline", new Vector3(x, 0f, 0f), new Vector3(.4f, .5f, .3f), Dark, h, PrimitiveType.Capsule); Block(c, "outline_head", new Vector3(x, .62f, 0f), Vector3.one * .26f, Dark, h, PrimitiveType.Sphere); } return h; }
    }
}
