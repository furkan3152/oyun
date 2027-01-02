using System;
using UnityEngine;
namespace OneWatching
{
    // co3.06. A hand's width of light, and in it the shoes of the other one. What one wins, the other holds. The last chase of the night, and neither of them takes a step.
    public sealed partial class CoopNight3
    {
        const int JackIn = 1, HisHand = 2, ArmsOut = 4, ArmsHeld = 8, ArmsDone = 16, Lies = 32, TrueLeft = 64, Opens = 128, Lifts3 = 256; const int GotHands = 1, TwoOfYou = 2, Which = 4, GotYou = 8; /** between him and whoever lies there, in hundredths */ const string Near6 = "third_near", /** the hand that is held: 1 on the left, 2 on the right */ Hand6 = "third_hand";
        const float Side6 = .35f, SteelAt = 23.75f, DoorHigh = 3f; static JackWork jack; static UnderSteel under; static float turned, arms6, wrong6, offers6, given6;
        static Beat FortyTwo() => new PairBeat
        {
            Id = "co3.06_forty_two", Building = "c5.01", Setup = SteelSetup, End = c => Shown(true), Assume = c => { },
            Steps = new[]
            {
                // N: strokes. M: how far he is through, in hundredths. A: turns given for the next stroke, in tenths
                new PairStep { Enter = c => { jack = new JackWork(); jack.Set(c.Two.Num(N)); under = new UnderSteel(); under.Set(c.Two.Num(M) / 100f, Is(c, Lies) ? c.Two.Num(Near6) / 100f : UnderSteel.Far); turned = Is(c, JackIn) ? 42f : c.Two.Num(Turned); arms6 = wrong6 = offers6 = given6 = 0f; }, Danny = Steel6, Zoe = Steel6, Over = Under6 }
            }
        };
        static Vector3 ArmsAt(bool left, float through = 0f) => new(LiesIn.x + (left ? -Side6 : Side6), .07f, -(24.45f + Mathf.Min(through, 1f))); static Vector3 HeadAt(float through) => new(LiesIn.x, .2f, -(23.3f + through)); static float DialAt(float gap) => ShutterDial.Slack + gap / DoorHigh * (ShutterDial.Full - ShutterDial.Slack);

        static void SteelSetup(StoryContext c, int step)
        {
            int outer = Outer(c); Begin(c, outer == I ? "spawn_main" : "main_doors", MusicState.Dread, false); Outside(c, c.Two.Num(Turned)); front05.ChainDown(); front05.Open(FrontDoor.Gap, c.Loading ? 0f : .4f); Deck(c, true, true); SeatTo(Winch.Turns); foreach (var z in new[] { "entrance", "concourse_g" }) c.Power(z, .16f, 1f);
            if (c.Loading && G.Player != null) { if (outer == I) G.Player.Teleport(OutThere, 0f); else { G.Player.Teleport(Shaft + new Vector3(0f, 0f, .7f), 180f); G.Things?.Take(Crank); } } if (c.Decides) { He?.LookAt(null); if (He is { } he) he.Lethal = false; if (c.Loading) HeGoes(); }
            Apart3(c, outer); WatchTheEnd(c); Hears(c, (who, act) => Told06(c, who, act)); bool danny = outer == 0;
            Voices(c, (GotHands, danny ? L("co3_06_danny_06", "co3_06_zoe_06") : L("co3_06_zoe_07", "co3_06_danny_07")), (TwoOfYou, L(danny ? "co3_06_danny_01" : "co3_06_zoe_01")), (Which, danny ? L("co3_06_danny_02", "co3_06_zoe_04", "co3_06_danny_03") : L("co3_06_zoe_02", "co3_06_danny_04", "co3_06_zoe_03")), (GotYou, L(danny ? "co3_06_danny_05" : "co3_06_zoe_05")));
        }
        static void Told06(StoryContext c, int who, string act)
        {
            if (jack == null) return; var s = c.Two; void B(int bit, bool on) => s.Set(Bits, on ? s.Num(Bits) | bit : s.Num(Bits) & ~bit); bool Has(int bit) => (s.Num(Bits) & bit) != 0;
            switch (act)
            {
                case "jack": if (turned >= 41.9f) B(JackIn, true); break; case "arm1": if (Has(ArmsOut) && !Has(ArmsDone)) B(ArmsHeld, true); break; case "arm0": B(ArmsHeld, false); break;
                case "lie": if (jack.Stroke >= JackWork.Strokes / 2) { B(ArmsHeld | ArmsOut, false); B(ArmsDone | Lies, true); } break; case "up": if (under.Through < .35f) { B(Lies, false); under.Set(0f, under.Away); } break;
                case "hand0": case "hand1": case "hand2": B(Opens, false); s.Set(Hand6, act[4] - '0'); break;
                case "stay": s.Set(LastHour.Left, who + 1); LastHour.Set(s, LastFacts.Stayed); break;
            }
        }

        /// <summary>Where it is decided: the turns, the strokes, his steps, the four hands.</summary>
        static bool Under6(StoryContext c)
        {
            int outer = Outer(c), inner = 1 - outer; bool soloIn = Alone && inner == I, soloOut = Alone && outer == I; if (jack == null || G.Player == null || Waits3) return false; float dt = c.Dt; bool jackIn = Is(c, JackIn), lies = Is(c, Lies);
            // ---- the crank. Nobody is over there: it is turned all the same, and never in a hurry
            bool winds = soloOut || Plays(inner) && Holds(inner) && IsAt(inner, Shaft, 2.2f) && !lies; float pace = soloOut ? .7f : 1f;
            if (!jackIn) { turned = winds ? Mathf.Min(42f, turned + JackWork.TurnsPerSecond * pace * dt) : turned > 40f ? Mathf.Max(40f, turned - .4f * dt) : turned; Num(c, Turned, Mathf.FloorToInt(turned + .01f)); if (soloIn && turned >= 41.9f && !Seen(JackAt)) { Set(c, JackIn); } return false; }
            int hand = c.Two.Num(Hand6); bool jacks = soloIn ? G.Player.GazeAngle(JackAt + Vector3.up * .1f) > 40f : Plays(outer) && Holds(outer) && IsAt(outer, AtJack, 2.6f) && hand == 0 && !Is(c, ArmsHeld);
            if (!winds) jack.TakenBack(.3f * dt); if (jack.Tick(dt, jacks && !lies, winds, soloIn ? .7f : 1f)) { Num(c, N, jack.Stroke); c.S.Progress(); } int g = Mathf.RoundToInt(jack.Given * 10f); if (Mathf.Abs(g - c.Two.Num(A)) >= 3 || g == 0) Num(c, A, g);
            // ---- the first pair of arms
            if (jack.Stroke >= 6 && !soloIn && !Is(c, ArmsOut | ArmsDone)) Set(c, ArmsOut); if (Is(c, ArmsHeld)) { Say(c, GotHands); arms6 += dt; if (arms6 > 6f || arms6 > 1.2f && Watches(outer, HisPlace(c))) { Set(c, ArmsHeld | ArmsOut, false); Set(c, ArmsDone); under.Set(0f, UnderSteel.Far - .6f); } } else if (jack.Stroke >= 9 && Is(c, ArmsOut)) { Set(c, ArmsOut, false); Set(c, ArmsDone); }
            if (jack.Done) Say(c, TwoOfYou); if (soloOut && jack.Done && !lies) { Set(c, Lies); lies = true; }
            Stands6(c, inner, lies, soloOut); if (!lies) { given6 = 0f; return false; }
            // ---- two pairs, side by side
            if (given6 <= 0f) { Set(c, TrueLeft, c.Roll("third_hands", 0f, 1f) < .5f); Say(c, Which); } given6 += dt; bool left = Is(c, TrueLeft), right = soloIn || hand != 0 && (hand == 1) == left, wrong = !soloIn && hand != 0 && !right;
            var him = HisPlace(c); int eyes = (soloIn ? 0 : Watches(outer, him) ? 1 : 0) + (soloOut ? 0 : Watches(inner, him) ? 1 : 0); if (wrong) { wrong6 += dt; if (wrong6 > 6f || wrong6 > 1f && Watches(outer, him)) { wrong6 = 0f; Num(c, Hand6, 0); Set(c, Opens); under.Set(under.Through, Mathf.Max(UnderSteel.At + .3f, under.Away - .9f)); } } else wrong6 = 0f; if (right && !soloIn) Say(c, GotYou);
            var cue = under.Tick(dt, eyes, right, true, soloIn || soloOut); if (under.Through > 1.3f) Set(c, Lifts3); int m = Mathf.RoundToInt(under.Through * 100f), near = Mathf.RoundToInt(under.Away * 100f); if (Mathf.Abs(m - c.Two.Num(M)) >= 5 || under.Out) Num(c, M, m); if (Mathf.Abs(near - c.Two.Num(Near6)) >= 10) Num(c, Near6, near);
            if ((cue & SteelCue.Kneels) != 0) He?.SetPose("reach_low", .6f); if ((cue & SteelCue.Stands) != 0) He?.SetPose("idle", .3f);
            if ((cue & SteelCue.Reached) != 0) { under.Again(); Set(c, Lies | Lifts3, false); Num(c, Hand6, 0); Set(c, Opens); Num(c, M, 0); Num(c, Near6, 300); if (!soloOut) Catches(c, inner, "peeky_steel"); return false; }
            if ((cue & SteelCue.Out) != 0) { Num(c, M, 170); Fact(c, LastFacts.BothOutside); } return false;
        }
        static Vector3 HisPlace(StoryContext c) => He?.Transform ? He.Transform.position : HeStandsIn; /** any part of him counts. From outside: only for an eye that lies on the ground, and only the strip */
        static bool Watches(int who, Vector3 him) { var eye = EyeOf(who); if (He is not { Visible: true } || eye == Vector3.zero || eye.y > .7f && South(eye) > SteelAt) return false; float limit = South(eye) > SteelAt ? 15f : 24f; return Angle(who, him + Vector3.up * .1f) < limit || Angle(who, him + Vector3.up * .9f) < limit; }
        /// <summary>Three metres behind him, his hands folded. Once more he holds one out: whoever lies outside sees it first.</summary>
        static void Stands6(StoryContext c, int inner, bool lies, bool soloOut)
        {
            var he = He; if (he == null || jack.Stroke < 1) return; if (he.State == PeekyState.Dormant || !he.Visible) { if (!HeStands(c, HeStandsIn, 180f, PeekyState.Perform)) return; he = He; } he.Lethal = false; if (he.State is PeekyState.Chase or PeekyState.Lurk) he.State = PeekyState.Perform;
            bool offers = !soloOut && !lies && jack.Stroke is >= 4 and < 9 && offers6 < 40f; if (offers) offers6 += c.Dt; if (offers != Is(c, HisHand)) { Set(c, HisHand, offers); he.SetPose(offers ? "offer_hand" : "idle", .5f); }
            Vector3 want = offers ? HeHoldsOut : new Vector3(LiesIn.x, 0f, -(South(HeStandsIn) + UnderSteel.Far - under.Away)), at = he.Transform.position; float yaw = offers && At(inner) is { } p ? Yaw(at, p) : 180f; he.Teleport(Vector3.MoveTowards(at, want, .9f * c.Dt), Mathf.MoveTowardsAngle(he.Transform.eulerAngles.y, yaw, 120f * c.Dt));
        }

        // ---- both machines
        static async Awaitable Steel6(StoryContext c)
        {
            bool outer = Outer(c) == I; c.Beside(Sees6); if (outer) await FromOutside(c); else await FromInside(c);
        }
        static float gap6, through6;
        /// <summary>The steel, and what is heard of it on either side.</summary>
        static async Awaitable Sees6(StoryContext c)
        {
            var winds = new Follows(JackWork.TurnsPerSecond); int stroke = c.Two.Num(N), near = c.Two.Num(Near6); bool lift = false, inn = Is(c, JackIn), light = false; float set = -1f, click = 0f; gap6 = inn ? JackWork.From + JackWork.Lift * stroke : 0f; through6 = c.Two.Num(M) / 100f; var slide = new Follows(UnderSteel.Slides); var tool = Tool(c); tool.gameObject.SetActive(inn);
            while (true)
            {
                int n = c.Two.Num(N); if (!inn && Is(c, JackIn)) { inn = true; tool.gameObject.SetActive(true); c.Sfx("jack_stroke", JackAt, .9f); c.S.Progress(); } if (n > stroke) { stroke = n; c.Sfx("jack_stroke", JackAt); if (n % 3 == 0) c.Sfx("steel_creak", JackAt + Vector3.up, .8f); }
                bool l = Is(c, Lifts3); if (l && !lift) c.Sfx("steel_lift_hand", ChainAt + Vector3.up * .4f, .9f); lift = l; float turns = c.Decides ? turned : winds.Tick(c.Dt, c.Two.Num(Turned)), work = c.Decides && jack != null ? jack.Work : n; float goal = !inn ? 0f : JackWork.From + JackWork.Lift * work + (lift ? .09f : 0f); gap6 = Mathf.MoveTowards(gap6, goal, .05f * c.Dt);
                float dial = inn ? Mathf.Max(DialAt(gap6), 40f) : turns; if (Mathf.Abs(dial - set) > .03f) { set = dial; G.World?.Shutter("d_main")?.Set(dial, false, ShutterDial.Full); } if (!light && dial >= 41.9f) { light = true; c.Sfx("shutter_stop", ChainAt + Vector3.up * .5f, .7f); } click += c.Dt; int gave = c.Two.Num(A); if (click > .5f && (gave > 0 || !inn && turns > 0f && turns < 42f && Holds(1 - Outer(c)))) { click = 0f; c.Sfx("mg_ratchet", Shaft + Vector3.up, .5f); }
                through6 = c.Decides && under != null ? under.Through : slide.Tick(c.Dt, c.Two.Num(M) / 100f); int m = c.Two.Num(Near6); if (near - m >= 40) { near = m; c.Sfx("joint_tock", HisPlace(c) + Vector3.up * .5f, .9f); c.Caption("co_cap_joint", HisPlace(c), 1.4f); } else if (m > near) near = m; await c.Frame();
            }
        }
        static Transform Tool(StoryContext c) { var h = Holder(c, "jack_tool", JackAt); if (Thing(c, "scissor_jack", JackAt, 90f, "jack") is { } g) { g.transform.SetParent(h, true); return h; } Block(c, "jack_foot", new Vector3(0f, .015f, 0f), new Vector3(.12f, .03f, .24f), Rust, h); foreach (float a in new[] { 28f, -28f }) Block(c, "jack_arm", new Vector3(0f, .07f, 0f), new Vector3(.03f, .025f, .26f), Steel, h, turn: Quaternion.Euler(a, 0f, 0f)); Block(c, "jack_screw", new Vector3(0f, .07f, -.2f), new Vector3(.018f, .16f, .018f), Steel, h, PrimitiveType.Cylinder, Quaternion.Euler(90f, 0f, 0f)); return h; }
        /// <summary>Two arms, palms up, in the sleeves of the friend. All pairs are made alike; only what they do is different.</summary>
        static Transform ArmsOf(StoryContext c, int whose, Vector3 at)
        {
            var h = Holder(c, "arms", at); Color sleeve = whose == 0 ? new Color(.45f, .06f, .06f) : new Color(.5f, .5f, .48f); foreach (float x in new[] { -.13f, .13f }) { Block(c, "sleeve", new Vector3(x, 0f, .26f), new Vector3(.095f, .2f, .095f), sleeve, h, PrimitiveType.Capsule, Quaternion.Euler(90f, 0f, 0f)); var hand = Thing(c, "mannequin_hand", at + new Vector3(x, 0f, -.02f), 180f, "arm_hand" + whose + x); if (hand) { hand.name = "arm_hand"; hand.transform.rotation = Quaternion.Euler(90f, 180f, 0f); hand.transform.SetParent(h, true); } else { Block(c, "palm", new Vector3(x, 0f, 0f), new Vector3(.085f, .03f, .1f), Chalk, h); for (int i = 0; i < 4; i++) Block(c, "finger", new Vector3(x - .03f + i * .02f, .012f, -.085f), new Vector3(.016f, .018f, .075f), Chalk, h, turn: Quaternion.Euler(-14f, 0f, 0f)); } }
            // flat on his back: his right is where x grows. Both pairs wear it on the same wrist, so it tells nothing
            if (Thing(c, "band_collab", at, 0f, "arm_band" + whose) is { } band) { bool right = PairSkin.OnTheRight(whose, c.Two.Num(whose == 0 ? PairSkin.WristD : PairSkin.WristZ), c.Two.Marked[whose]); band.name = "arm_band"; band.transform.SetParent(h, true); band.transform.localPosition = new Vector3(right ? .13f : -.13f, 0f, 0f); band.transform.localRotation = Quaternion.LookRotation(right ? Vector3.left : Vector3.right, Vector3.back); band.transform.localScale = Vector3.one * 1.25f; } return h;
        }

        // ---- outside, a cheek on the wet ground
        static async Awaitable FromOutside(StoryContext c)
        {
            c.ObjectiveAt("co3_06_ui_02", JackAt, "co3_06_ui_02_hint"); if (Is(c, ArmsHeld)) Do(c, "arm0"); if (c.Two.Num(Hand6) != 0) Do(c, "hand0"); /* he came back: his hands are empty */ int friend = 1 - I, was = 0; bool down = false, first = false; Pinned ground = null; float ping = 0f, told = 0f; var one = ArmsOf(c, friend, new Vector3(LiesIn.x, .07f, -24.45f)); var left = ArmsOf(c, friend, ArmsAt(true)); var right = ArmsOf(c, friend, ArmsAt(false)); var breath = Block(c, "breath_on_steel", new Vector3(0f, .5f, -23.86f), new Vector3(.2f, .12f, .002f), new Color(.6f, .63f, .65f), shape: PrimitiveType.Sphere); var body = Holder(c, "friend_comes", HeadAt(0f)); Block(c, "hair", Vector3.zero, new Vector3(.24f, .22f, .26f), friend == 0 ? new Color(.45f, .06f, .06f) : new Color(.05f, .42f, .42f), body, PrimitiveType.Sphere); Block(c, "back", new Vector3(0f, -.02f, .5f), new Vector3(.42f, .4f, .26f), friend == 0 ? new Color(.45f, .06f, .06f) : new Color(.5f, .5f, .48f), body, PrimitiveType.Capsule, Quaternion.Euler(90f, 0f, 0f));
            bool pushes() => !Is(c, JackIn) && gap6 <= .001f && (c.Decides ? turned : c.Two.Num(Turned)) >= 41.9f; bool Two6() => Is(c, Lies); using var push = Place("third_jack_in", () => JackAt + Vector3.up * .1f, "co3_06_ui_05", pushes, 2.4f, used: _ => Do(c, "jack")); using var work = Place("third_jack_work", () => JackAt + new Vector3(0f, .12f, -.3f), "co3_06_ui_06", () => Is(c, JackIn) && c.Two.Num(N) < JackWork.Strokes && !Two6(), 2.4f);
            using var arm = Place("third_arm", () => one.position, "co2_02_ui_03", () => Is(c, ArmsOut) && !Is(c, ArmsDone), 1.9f); using var l = Place("third_arm_l", () => ArmsAt(true, through6), "co2_02_ui_03", () => Two6() && (!Alone || Is(c, TrueLeft)), 1.9f); using var r = Place("third_arm_r", () => ArmsAt(false, through6), "co2_02_ui_03", () => Two6() && (!Alone || !Is(c, TrueLeft)), 1.9f); using var up = new StorySpot("third_rise", () => (G.Player?.EyePos ?? c.Me) + (G.Player?.LookDir ?? Vector3.forward), () => StoryContext.T("co3_04_ui_08")) { Once = false, Anywhere = true, When = () => down && G.Player != null && G.Player.LookDir.y > .45f, Used = _ => { down = false; ground?.Let(OutThere); ground = null; } }.Add(); // who looks up at the sky may get up
            if (Auto) c.Beside(b => OutsideBot(b, push, work, l, r));
            while (true)
            {
                if (!down && (work.Gripped || arm.Gripped || l.Gripped || r.Gripped)) { down = true; ground = new Pinned(c, () => OutThere); c.Sfx("asphalt_slide", AtJack, .7f); } ground?.Eye(AtJack + Vector3.up * .13f);
                bool lies = Two6(), tl = Is(c, TrueLeft), armsOut = Is(c, ArmsOut) && !Is(c, ArmsDone); one.gameObject.SetActive(armsOut); left.gameObject.SetActive(lies && (!Alone || tl)); right.gameObject.SetActive(lies && (!Alone || !tl)); body.gameObject.SetActive(lies && through6 > .25f); breath.gameObject.SetActive(lies && !Alone && Mathf.Sin(Time.time * 2.1f) > -.2f); Shown(!lies);
                if (lies) { var mine = tl ? left : right; var other = tl ? right : left; var shake = Alone ? Vector3.zero : new Vector3(Mathf.Sin(Time.time * 31f), Mathf.Sin(Time.time * 27f), 0f) * .003f; mine.position = ArmsAt(tl, through6) + shake; other.position = ArmsAt(!tl); breath.position = new Vector3(mine.position.x, .46f + gap6 * .5f, -23.9f); body.position = new Vector3(Mathf.Lerp(mine.position.x, LiesIn.x, .5f), .14f, -(23.3f + through6)); }
                bool a = arm.Gripped; if (a != first) { first = a; Do(c, a ? "arm1" : "arm0"); if (a) { c.Sfx("hand_take", one.position, .8f); c.Sfx("hand_cold", one.position, .7f); } } if (first && Is(c, ArmsDone)) { arm.LetGo(); c.Sfx("cloth_move", one.position, .6f); }
                int now = l.Gripped ? 1 : r.Gripped ? 2 : 0; if (Is(c, Opens) && now != 0) { l.LetGo(); r.LetGo(); now = 0; c.Sfx("cloth_move", ArmsAt(!tl), .6f); } if (Is(c, Opens) && now == 0 && was == 0 && (told -= c.Dt) <= 0f) { told = 1.2f; Do(c, "hand0"); } if (now != was) { was = now; Do(c, "hand" + now); if (now != 0) { bool warm = (now == 1) == tl && !Alone; var at = ArmsAt(now == 1, through6); c.Sfx("hand_take", at, .8f); c.Sfx(warm ? "hand_squeeze" : "hand_cold", at, .9f); if (warm) G.Player?.Shake(.02f, .5f); } }
                if (lies && !Alone && now == 0 && (ping -= c.Dt) <= 0f) { ping = 1.7f; c.Sfx("hand_squeeze", ArmsAt(tl, through6), .55f); c.Sfx("breath_out", ArmsAt(tl, through6) + Vector3.up * .3f, .35f); } Haul(work.Gripped || first || now != 0); await c.Frame();
            }
        }
        static async Awaitable OutsideBot(StoryContext c, StorySpot push, StorySpot work, StorySpot l, StorySpot r)
        {
            await BotTo(c, AtJack, 1.2f); while (!Is(c, JackIn)) { using (c.Goal("look", "third_edge_low", JackAt)) await c.Until(() => push.Enabled || Is(c, JackIn), 60f); if (!Is(c, JackIn)) await BotUses(c, push, () => Is(c, JackIn)); }
            await BotHolds(c, work, () => c.Two.Num(N) >= JackWork.Strokes); while (true)
            {
                using (c.Goal("wait", "third_two_pairs", AtJack + Vector3.up * .2f + Vector3.forward * 4f)) await c.Until(() => Is(c, Lies)); await c.Wait(.8f); /* which pair is his is only settled when he lies there */ var hand = Is(c, TrueLeft) ? l : r;
                using (c.Goal("hold", hand.Id, hand.Focus, 1.6f)) { await c.Until(() => hand.Gripped || !Is(c, Lies), 6f); while (hand.Gripped && Is(c, Lies)) { G.Player?.AimAt(HisPlace(c) + Vector3.up * .1f); await c.Frame(); } } // his hand stays where it is, and his eyes go to the one behind
                await c.Wait(.3f);
            }
        }

        // ---- inside
        static async Awaitable FromInside(StoryContext c)
        {
            c.ObjectiveAt("co3_06_ui_01", Shaft); bool lies = false; Pinned back = null; var hold = new FreshHold(4f); Transform shoes = null, reach = null;
            using var shaft = Place("third_wind", () => StoryContext.Pos("shutter_shaft") + Vector3.up * 1.1f, "co3_04_ui_06", () => !lies && c.Two.Num(N) < JackWork.Strokes); using var lie = Place("third_lie", () => LiesIn + new Vector3(0f, .4f, -.4f), "co3_06_ui_03", () => !lies && c.Two.Num(N) >= JackWork.Strokes / 2, 2.4f, used: _ => { Do(c, "lie"); });
            using var hand = Place("third_his_hand", () => HisPlace(c) + (He?.Transform ? He.Transform.forward * .45f : Vector3.zero) + Vector3.up, "co3_06_ui_04", () => !lies && Is(c, HisHand), 2.3f); using var up = new StorySpot("third_up_again", () => (G.Player?.EyePos ?? c.Me) + (G.Player?.LookDir ?? Vector3.forward), () => StoryContext.T("co3_04_ui_08")) { Once = false, Anywhere = true, When = () => lies && through6 < .3f, Used = _ => Do(c, "up") }.Add();
            if (Auto) c.Beside(b => InsideBot(b, shaft, lie, hand));
            while (true)
            {
                bool now = Is(c, Lies); if (now != lies) { lies = now; if (lies) { G.Player?.Teleport(LiesIn, 0f); back = new Pinned(c, () => through6 > 1f ? OutThere : LiesIn); c.Sfx("asphalt_slide", LiesIn, .6f); shoes = Holder(c, "own_shoes", LiesIn); foreach (float x in new[] { -.1f, .1f }) Block(c, "shoe", new Vector3(x, .13f, 0f), new Vector3(.09f, .25f, .1f), Dark, shoes); if (Alone) reach = ArmsOf(c, 1 - I, new Vector3(LiesIn.x, .3f, -23.6f)); } else { back?.Let(LiesIn); back = null; if (shoes) shoes.gameObject.SetActive(false); if (reach) reach.gameObject.SetActive(false); } }
                if (lies) { back?.Eye(HeadAt(through6)); if (shoes) shoes.position = new Vector3(LiesIn.x, 0f, -(21.75f + through6)); if (through6 > .02f && Mathf.Repeat(through6, .45f) < .01f) c.Sfx("asphalt_slide", c.Me + Vector3.up * 1.6f, .35f); }
                var cue = hold.Tick(c.Dt, !lies && Is(c, HisHand) && Flat(HisPlace(c), c.Me) < 2.8f, hand.Gripped, shaft.Gripped); if ((cue & HoldCue.Closes) != 0) { c.Sfx("hand_take", HisPlace(c) + Vector3.up, .9f); G.Player?.Shake(.03f, .4f); } if ((cue & HoldCue.Goes) != 0) Do(c, "stay");
                Haul(shaft.Gripped); await c.Frame();
            }
        }
        static async Awaitable InsideBot(StoryContext c, StorySpot shaft, StorySpot lie, StorySpot hand)
        {
            if (!lie.Enabled || c.Two.Num(N) < JackWork.Strokes) await BotHolds(c, shaft, () => c.Two.Num(N) >= JackWork.Strokes); while (true) { if (!Is(c, Lies)) await BotUses(c, lie, () => Is(c, Lies)); using (c.Goal("look", "third_him", default)) while (Is(c, Lies)) { G.Player?.AimAt(HisPlace(c) + Vector3.up * .8f); await c.Frame(); } }
        }
    }
}
