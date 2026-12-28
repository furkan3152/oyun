using System;
using UnityEngine;
namespace OneWatching
{
    // co2.07. He goes to whoever looked at him last. The base of the four eyes does the changing over (PairGaze); here is only the way there: a head start, a voice, two figures, a machine, and the end.
    public sealed partial class CoopNight2
    {
        const string BoothId = "hide_photo_booth", Rise1 = "two_rise_1", Rise2 = "two_rise_2"; const int /** said */ HeyDanny = 1, HeyZoe = 2, CloseDanny = 4, CloseZoe = 8; const float HeadStart = 8f;
        static Beat Relay() => new PairBeat
        {
            Id = "co2.07_pass_him_on", Checkpoint = true, Building = Plan, Setup = RelaySetup, Steps = new[] { new PairStep { Goal = "co2_07_ui_01", Danny = Runs, Zoe = Runs, Over = RelayOver, Done = Over } },
            End = c => { if (c.Decides) { Gone(Rise1, Rise2); c.Two.Set(Who, 0); } }
        };
        static RelayEnd relay = new(); static bool gave;
        static void RelaySetup(StoryContext c, int step)
        {
            int him = Mathf.Clamp(c.Two.Num(Who) - 1, 0, 1); bool mine = him == I || !Two; Begin(c, mine ? "gallery_w" : "corridor_g_w", MusicState.Chase); if (c.Loading && G.Player != null) G.Player.Teleport(mine ? AcrossUp : AcrossDown, mine ? 180f : 270f); relay = new RelayEnd(); gave = false;
            Voices(c, (HeyDanny, L("co2_07_danny_01")), (HeyZoe, L("co2_07_zoe_01")), (CloseDanny, L("co4_01_danny_01", "co4_01_zoe_01")), (CloseZoe, L("co4_01_zoe_01"))); Hears(c, null); if (step > 0) return;
            c.Beside(async b => // where it is decided: he straightens up, eight seconds, and then he goes
            {
                await b.Until(() => b.Decides); if (He is { State: PeekyState.Dormant } or { Visible: false }) HeStands(b, Comes(), 180f, PeekyState.Display, false, true); await b.Wait(HeadStart); if (He == null) return; He.State = PeekyState.Chase; He.SpeedScale = Two ? 1f : .8f; He.Lethal = Two; b.OnLeave(() => { if (He != null) He.SpeedScale = 1f; });
                bool? his = null; int changes = 0; float lost = 0f; Vector3 Comes() => At(Mathf.Clamp(b.Two.Num(Who) - 1, 0, 1)) is { y: < -3f } ? HeReturns : GetsOffAbove;
                while (true)
                {
                    bool now = G.Coop is { PeekyWantsPartner: true }; if (his is { } w && w != now && Two) { changes++; int taker = now ? 1 - I : I; Say(b, taker == 0 ? HeyDanny : HeyZoe); Rises(b, changes); } his = now; if (!gave) { bool gone = He.State == PeekyState.Dormant || !He.Visible; lost = gone || He.State is PeekyState.Search or PeekyState.Lurk ? lost + b.Dt : 0f; if (gone && lost > 6f) { if (HeStands(b, Comes(), 180f, PeekyState.Chase, Two)) lost = 0f; } else if (He.State == PeekyState.Display || lost > 12f) { lost = 0f; He.State = PeekyState.Chase; } } // a hiding place shakes him off for a while, not for good
                    if (Two) He.Lethal = At(now ? 1 - I : I) is not { } p || G.World?.RoomAt(p) != "food_court"; // one opening: in there he lets him pass
                    await b.Frame();
                }
            });
            c.Beside(async b => { await b.Wait(25f); if (b.Decides && Two) G.World?.Hazards?.SpawnVacuum("corridor_g_w"); b.Caption("cap_vacuum", StoryContext.Pos("corridor_g_w"), 2.5f); });
        }
        /// <summary>He lifts his own arm, and in a window an arm goes up. One on the street, one above it, never two on the same side.</summary>
        static void Rises(StoryContext c, int n)
        {
            if (n > 2) return; var at = n == 1 ? Riser1 : Riser2; string id = n == 1 ? Rise1 : Rise2; if (Seen(at)) return; var m = Figure(c, id, at, Yaw(at, AcrossDown), "point", MannequinState.Stalker); if (m != null) Sound(c, "mannequin_scrape", at, .8f, "cap_scrape");
        }
        static bool Sees(int who) { if (He?.Transform is not { } h || !He.Visible || At(who) is not { } p) return false; return G.World != null && G.World.CanSee(h.position + Vector3.up * 1.9f, p + Vector3.up * 1.2f); }
        static bool RelayOver(StoryContext c)
        {
            bool a = Hides(0) == BoothId, b = Hides(1) == BoothId; if (c.S.BeatTime < HeadStart) { return a && b; } bool over = relay.Tick(c.Dt, a, b, Sees(0), Sees(1), Plays(0), Plays(1)); if (relay.Gave && !gave) { gave = true; if (He != null) { He.State = PeekyState.Perform; He.Lethal = false; He.Care("tap", Poster, 3f); } } return over;
        }
        static async Awaitable Runs(StoryContext c)
        {
            c.ObjectiveAt("co2_07_ui_01", StoryContext.Pos(BoothId), "co2_07_ui_01_hint"); if (Auto) c.Beside(RelayBot); float bark = 14f;
            while (true) { if ((bark -= c.Dt) <= 0f && Two && !Told(c, CloseDanny | CloseZoe) && He?.Transform is { } h && Flat(h.position, c.Me) < 9f && Hides(I) == null) Say(c, I == 0 ? CloseDanny : CloseZoe); await c.Frame(); }
        }
        /// <summary>Runs for the booth. When he is close behind the friend and far from himself, it turns round and looks, as a friend would.</summary>
        static async Awaitable RelayBot(StoryContext c)
        {
            bool Helps() => Two && He?.Transform is { } h && He.State == PeekyState.Chase && At(1 - I) is { } o && Flat(h.position, o) < 6f && Flat(h.position, c.Me) > 9f && Hides(1 - I) == null && G.World?.CanSee(c.Me + Vector3.up * 1.6f, h.position + Vector3.up * 1.8f) == true;
            var at = StoryContext.Pos(BoothId); while (true) { if (Helps()) { float t = 0f; while (t < 1.6f && He?.Transform is { } h) { t += c.Dt; G.Player?.AimAt(h.position + Vector3.up * 1.8f); await c.Frame(); } } using (c.Goal("hide", BoothId, at, 1.2f)) { float t = 0f; await c.Until(() => (t += c.Dt) > 3f && Helps()); } }
        }

        // ------------------------------------------------------------------ co2.08
        const int /** said */ Three = 1, Title = 2, Alpha = 4, /** facts */ Coin = 1, Open_ = 2, Taken = 4; /** where one wakes who is made ready after this: the floor before the booth */ const string Sat = "corridor_g_w"; const float Clean = 25f, CleanAlone = 8f;
        static Beat OneBreath() => new PairBeat
        {
            Id = "co2.08_one_breath", Building = Plan, Setup = BreathSetup,
            Steps = new[]
            {
                new PairStep { Goal = "co2_08_ui_01", Danny = Breathes, Zoe = Breathes, Over = BreathOver, Done = (c, night) => night.Set(N, 0) },
                new PairStep { Danny = Flashes, Zoe = Flashes, Over = c => flashed > 9f && G.Coop is not { Link: CoopLink.Reconnecting } },
                new PairStep { Danny = Rests, Zoe = Rests, Over = RestOver, Done = Over }
            },
            End = c => HeGoes(), Assume = c => { if (c.Decides) c.Two.Rest = Sat; }
        };
        static readonly PairBreath[] breath = new PairBreath[1]; static float clean, flashed, left; static bool Holding(int who) => who == I ? G.Player is { HoldingBreath: true } : Two && Him.HoldingBreath;
        static void BreathSetup(StoryContext c, int step)
        {
            Begin(c, "photo_booth_inside", step == 2 ? MusicState.None : MusicState.Dread, false); if (c.Loading) G.Player?.HideIn(BoothId); breath[0] = new PairBreath(); clean = c.Two.Num(N); flashed = left = 0f;
            Voices(c, (Three, L("co1_03_danny_02", "co1_03_zoe_02")), (Title, L("co4_03_danny_01")), (Alpha, L("co2_08_zoe_01"))); Hears(c, null); if (step == 0 && c.Decides) HeStands(c, Booth, 180f, PeekyState.Display, false, true); if (step == 2) HeGoes();
        }
        static bool BreathOver(StoryContext c)
        {
            bool a = Hides(0) == BoothId, b = Hides(1) == BoothId; bool looksIn = breath[0].Tick(c.Dt, !a || Holding(0), !b || Holding(1)); /* whoever is not in there does not move the curtain */ if (Alone) looksIn = looksIn && clean < 4f;
            if (looksIn) { clean = 0f; Set(c, Open_); c.Timeline((2.2f, () => Set(c, Open_, false))); } else if (breath[0].Moves <= 0f || Alone) clean += c.Dt; Num(c, N, Mathf.FloorToInt(clean)); return clean >= (Alone ? CleanAlone : Clean) || c.S.BeatTime > 150f;
        }
        static async Awaitable Breathes(StoryContext c)
        {
            c.ObjectiveAt("co2_08_ui_01", StoryContext.Pos(BoothId), "co2_08_ui_01_hint"); if (Auto) c.Beside(BreathBot); var curtain = StoryContext.Pos("photo_booth_inside") + new Vector3(0f, 1.3f, .7f); float hum = 3f, moves = 0f; bool open = false; var mine = new PairBreath();
            while (true)
            {
                mine.Tick(c.Dt, Holding(0), !Two || Holding(1)); if (Hides(I) == BoothId && mine.Moves > .05f && (moves -= c.Dt) <= 0f) { moves = .6f; c.Sfx("curtain_soft", curtain, .3f + mine.Moves * .6f); }
                if ((hum -= c.Dt) <= 0f) { hum = 9f; c.Sfx("peeky_hum", Booth + Vector3.up * 1.7f, .5f); c.Caption("cap_hum_three", Booth + Vector3.up * 1.7f, 2.4f); }
                if (Is(c, Open_) != open) { open = !open; c.Sfx("curtain_soft", curtain, 1f); if (open) { c.Sfx("breath_in_close", curtain, .9f); G.Player?.Shake(.05f, .4f); } } await c.Frame(); // he looks in and closes it again, neatly: occupied
            }
        }
        /** they take turns by the clock both machines have */ static async Awaitable BreathBot(StoryContext c)
        {
            using (c.Goal("hide", BoothId, StoryContext.Pos(BoothId), 1.2f)) await c.Until(() => Hides(I) == BoothId); try { while (true) { double t = (G.Coop is { Active: true } o ? o.SharedTime : c.Now) % 10d; bool mine = t < 5d == (I == 0); G.Player?.BotPress("HoldBreath", Alone ? t % 5d < 3.5d : mine || t % 5d < .4d); await c.Frame(); } } finally { G.Player?.BotPress("HoldBreath", false); }
        }
        /// <summary>He puts in a coin. The booth does what it is for: four flashes, or one long one for eyes that do not bear them. In the last picture the curtain is a little open.</summary>
        static async Awaitable Flashes(StoryContext c)
        {
            flashed = 0f; var face = StoryContext.Up("photo_booth_inside", 1.3f); c.Sfx("arcade_coin", Booth + Vector3.up, 1f); c.Beside(async b => { while (true) { if (G.Coop is not { Link: CoopLink.Reconnecting }) flashed += b.Dt; await b.Frame(); } }); await c.Until(() => flashed > 1.6f); bool soft = G.Settings?.On(Cfg.ReduceFlicker) == true; int n = soft ? 1 : 4;
            for (int i = 0; i < n; i++) { c.Sfx("booth_flash", face, .9f); if (Hides(I) == BoothId) { const string id = "vision_flash"; var l = G.World?.AddLamp(id, face + new Vector3(0f, .2f, -.5f), Vector3.forward, Color.white, soft ? .8f : 2.2f, 4f); await c.Wait(soft ? 1.4f : .12f); G.World?.RemoveLamp(id); } await c.Wait(soft ? .4f : 1.05f); }
            c.OnLeave(() => G.World?.RemoveLamp("vision_flash")); if (c.Decides) HeGoes(); await c.Wait(.4f); for (int i = 0; i < 4; i++) { c.Sfx("peeky_step", Booth + new Vector3(i * 1.4f, 0f, i * .9f), .8f - i * .17f); if (i == 0) c.Caption("cap_peeky_back", Booth, 2.4f); await c.Wait(.55f); } await c.Until(() => flashed > 7.6f); c.Sfx("booth_print", Booth + Vector3.up, .8f);
        }
        static bool RestOver(StoryContext c) { rested2 += c.Dt; bool any = Hides(0) == BoothId || Hides(1) == BoothId; left = any ? 0f : left + c.Dt; return left > 20f || rested2 > (Auto ? 30f : 120f); } static float rested2;
        /// <summary>Two minutes nothing. In the tray lies half a strip: he has taken his half. The fourth note, once. When both machines have it, they are told that they may stop.</summary>
        static async Awaitable Rests(StoryContext c)
        {
            rested2 = 0f; if (c.Decides) c.Two.Rest = Sat; c.Done(); c.Music(MusicState.None, 2f); var tray = Booth + new Vector3(-.6f, 1f, -.6f); var strip = Thing(c, "photo_strip", tray, 0f, "strip"); if (strip) { var s = strip.transform.localScale; strip.transform.localScale = new Vector3(s.x * .5f, s.y, s.z); }
            c.Spot("two_strip", tray, "ui_note_paper", _ => { c.Sfx("paper_slide", tray, .8f); Say(c, Three); }, 0f, 2.4f, once: true); if (Auto) c.Beside(async b => { await b.Wait(12f); await BotTo(b, Booth + new Vector3(1.5f, 0f, 1.4f), 1f); });
            await c.Wait(3f); await c.Wait(3f); if (c.Decides) Say(c, Three); await c.Wait(9f); await c.Until(() => G.Coop is not { PartnerConnected: true } || G.Coop.BothSaved, 6f); bool all = G.Coop is not { PartnerConnected: true } || G.Coop.BothSaved; G.UI?.Toast(all ? StoryContext.T("co_stop_here") : StoryContext.T("co_stop_not_saved").Replace("{partner}", StoryContext.T(I == 0 ? "who_zoe" : "who_danny")), 5f);
            await c.Wait(9f); if (c.Decides) Say(c, Title); await c.Wait(8f); c.Sfx("doll_note_04", c.Me + Vector3.up, .6f); await c.Wait(14f); if (c.Decides) Say(c, Alpha); await Stay(c);
        }
    }
}
