using System;
using UnityEngine;
namespace OneWatching
{
    // co2.02. Through the store without a light, hand in hand. Then there are two lanes, one for each, and at the end of each a hand is held out. "I'm holding your hand." Neither of them lies.
    public sealed partial class CoopNight2
    {
        const int /** said */ HandZoe = 1, HandDanny = 2, SplitZoe = 4, SplitDanny = 8, ThoughtYou = 16, Squeezed4 = 32, StitchDanny = 64, StitchZoe = 128,
            /** facts */ TorchOnce = 1, HeCame = 2, HoldsD = 4, HoldsZ = 8, SqueezedD = 16, LookedD = 32, LookedZ = 64, LampOn = 128;
        static readonly string[] rowIds = { "two_row_1", "two_row_2", "two_row_3", "two_row_4", "two_row_5", "two_row_6", "two_row_7", "two_row_8" }; const string HandL = "two_hand_l", HandR = "two_hand_r"; /** how far one has to draw a hand back until the joint gives */ const float PullAt = .3f; const float NobodyPulls = 20f;

        static Beat Store() => new PairBeat
        {
            Id = "co2.02_hold_my_hand", Checkpoint = true, Building = Plan, Setup = StoreSetup,
            Steps = new[]
            {
                new PairStep { Danny = ToTheRow, Zoe = ToTheRow, Over = c => (!Plays(0) || Past(0, -10.5f)) && (!Plays(1) || Past(1, -10.5f)) && (Plays(0) || Plays(1)) || c.S.BeatTime > 40f && (Past(0, -14f) || Past(1, -14f)) },
                new PairStep { Danny = HandAtTheEnd, Zoe = HandAtTheEnd, Over = StoreHands, Done = (c, night) => night.Set(Facts, night.Num(Facts) | LampOn) },
                new PairStep { Danny = TheLamp, Zoe = TheLamp, Over = c => c.Two.Num(N) >= 14 && Out(0) && Out(1) || c.Two.Num(N) >= 45 && (Gone_(0) || Gone_(1)), Done = Over }
            },
            End = c => { Gone(rowIds); Gone(HandL, HandR); HeGoes(); }
        };
        static bool InStore(int who) => At(who) is { } p && p.y < -3f && South(p) < -2f && South(p) > -24.2f && p.x < -10.8f; static bool Past(int who, float z) => At(who) is { } p && p.y < -3f && South(p) < z; static bool Gone_(int who) => At(who) is { } p && p.y < -3f && South(p) < -24.3f; static bool Out(int who) => !Plays(who) || Gone_(who);

        static void StoreSetup(StoryContext c, int step)
        {
            Begin(c, "storage_door", MusicState.Dread); if (step == 0) Here(c, StoreDoor, 0f); else if (step == 1) Here(c, B(-21f, -11f), 310f); else if (c.Loading && G.Player != null) G.Player.Teleport(I == 0 ? LaneLeft : LaneRight, 0f);
            foreach (var d in new[] { "d_storage", "d_stor_n" }) G.World?.Door(d)?.Open(.1f); // the spring that held it is tied back
            Voices(c, (HandZoe, L("co2_02_zoe_02")), (HandDanny, L("co2_02_danny_02")), (SplitZoe, L("co2_02_zoe_03")), (SplitDanny, L("co2_02_danny_03")), (ThoughtYou, L("co2_02_zoe_04")), (Squeezed4, L("co2_02_danny_04")), (StitchDanny, L("co2_02_danny_05")), (StitchZoe, L("co2_02_zoe_05")));
            // a figure every seventy centimetres across the aisle: left of them is room for one, and right of them is room for one
            for (int i = 0; i < rowIds.Length; i++) { var at = Vector3.Lerp(RowFrom, RowTo, i / (rowIds.Length - 1f)); Figure(c, rowIds[i], at, 180f - (i * 53 % 21 - 10f), i % 3 == 0 ? "arms_crossed" : i % 3 == 1 ? "stand" : "look_over_shoulder"); }
            Figure(c, HandL, HandLeft, 180f, "offer_hand"); Figure(c, HandR, HandRight, 180f, "offer_hand"); Hears(c, (who, act) => StoreHeard(c, who, act)); InTheDark(c); if (step >= 2) Lamp(c, true);
        }
        static void StoreHeard(StoryContext c, int who, string act)
        {
            switch (act) { case "holds": Set(c, who == 0 ? HoldsD : HoldsZ); break; case "lets": Set(c, who == 0 ? HoldsD : HoldsZ, false); break; case "pull": pulled = true; break; case "squeeze": if (who == 0) Set(c, SqueezedD); break; case "stitch": Set(c, who == 0 ? LookedD : LookedZ); break; case "torch": torch = who; break; }
        }
        static bool pulled; static int torch = -1; static float heldFor, laneFor;
        /// <summary>Somebody pulls. Or twenty seconds nobody does, each politely. Or a light goes on. Whoever never comes to his lane is not waited for longer than that.</summary>
        static bool StoreHands(StoryContext c)
        {
            if (pulled) return true; bool any = Is(c, HoldsD | HoldsZ); heldFor = any ? heldFor + c.Dt : 0f; if (heldFor > 0f && (Torch(0) && Plays(0) && Past(0, -13f) || Torch(1) && Plays(1) && Past(1, -13f))) return true; laneFor += Past(0, -19f) || Past(1, -19f) ? c.Dt : 0f; return heldFor > NobodyPulls || laneFor > 60f;
        }

        /// <summary>He goes round in there, folds plastic and hums three notes. One never sees him: the place is reckoned from the clock both machines share, so it is the same on both.</summary>
        static void InTheDark(StoryContext c)
        {
            pulled = false; torch = -1; heldFor = laneFor = 0f; var hum = c.S.Point("he_hums", Round[0], Quaternion.identity); int loop = c.Loop("peeky_hum", hum, .55f, 13f);
            c.Beside(async b =>
            {
                float next = 4f, plastic = 9f; bool quiet = false; var len = new float[Round.Length]; float all = 0f; for (int i = 0; i < Round.Length; i++) all += len[i] = Flat(Round[i], Round[(i + 1) % Round.Length]);
                while (true)
                {
                    double now = G.Coop is { Active: true } o ? o.SharedTime : b.Now; float d = (float)(now * .75 % all); int k = 0; while (k < len.Length - 1 && d > len[k]) d -= len[k++]; var at = Vector3.Lerp(Round[k], Round[(k + 1) % Round.Length], d / len[k]) + Vector3.up * 1.7f; if (hum) hum.position = at;
                    bool hush = Is(b, LampOn) || torchHush > b.Now || Is(b, HeCame); if (hush != quiet) { quiet = hush; G.Audio?.LoopParam(loop, hush ? 0f : .55f, 1f); if (hush) b.Caption("co_cap_hum_stops", at, 2f); }
                    if (!quiet) { if ((next -= b.Dt) <= 0f) { next = 11f; b.Caption("cap_hum_three", at, 2.4f); } if ((plastic -= b.Dt) <= 0f) { plastic = 13f; Sound(b, "shrink_wrap", at - Vector3.up * .6f, .8f, "co_cap_plastic"); } }
                    if (b.Decides) await Torches(b); await b.Frame();
                }
            });
        }
        static float torchHush;
        /// <summary>The first light of the night in here: the humming stops, he is there, and puts it out with one finger. The second one is a look.</summary>
        static async Awaitable Torches(StoryContext c)
        {
            if (Is(c, LampOn)) return;
            if (torch >= 0) { int who = torch; torch = -1; if (Is(c, TorchOnce) || At(who) is not { } p) return; Set(c, TorchOnce); var look = who == I ? G.Player.LookDir : Him.Look; look.y = 0f; var at = p + (look.sqrMagnitude > .01f ? look.normalized : Vector3.forward) * 1.35f; HeStands(c, at, Yaw(at, p), PeekyState.Display, false, true); He?.SetPose("reach", .1f); await c.Wait(1.3f); HeGoes(); return; }
            if (!Is(c, TorchOnce) || Is(c, HeCame)) return; for (int who = 0; who < 2; who++) if (Plays(who) && InStore(who) && Torch(who)) { lit2 += c.Dt; if (lit2 < .7f) return; lit2 = 0f; if (HeStands(c, HeComes, 270f, PeekyState.Approach, true)) Set(c, HeCame); return; }
            lit2 = 0f;
        }
        static float lit2;
        /// <summary>His own torch, on his own machine: it goes on, and .9 s later it is off, and something is laid back into his hand.</summary>
        static void MyTorch(StoryContext c) => c.Beside(async b =>
        {
            await b.Until(() => InStore(I) && G.Player is { Flashlight: true } && !Is(b, LampOn)); if (Is(b, TorchOnce)) return; Do(b, "torch"); torchHush = b.Now + 6f; await b.Wait(.9f); if (G.Player == null) return; var hand = G.Player.EyePos + G.Player.LookDir * .5f + Vector3.down * .3f;
            G.Player.Flashlight = false; Sound(b, "flash_off", hand, 1f, "co_cap_finger"); await b.Wait(1.5f); b.Sfx("peeky_fur", hand, .8f); G.Player.Shake(.04f, .15f); await b.Wait(.6f); b.Sfx("item_pick", hand, .5f); await b.Wait(.5f); b.Sfx("peeky_step_soft", b.Me - (G.Player?.Transform.forward ?? Vector3.forward) * 1.5f, .6f);
        });

        static async Awaitable ToTheRow(StoryContext c)
        {
            c.ObjectiveAt("co2_02_ui_02", StoreOut, "co2_02_ui_02_hint"); MyTorch(c); if (Auto) c.Beside(async b => { var row = I == 0 ? B(-22.5f, -11.4f) : B(-21f, -11.4f); while (true) { await BotTo(b, row, .7f); await b.Until(() => !b.Near(row, 2f)); } }); // whoever is carried away comes again
            // who walks in front has something to say: hand first, then the lanes
            await c.Until(() => InStore(I)); await c.Wait(1.5f); bool front = !Two || At(1 - I) is not { } o || South(c.Me) < South(o); if (front && !Told(c, HandDanny | HandZoe)) Say(c, I == 0 ? HandDanny : HandZoe);
            bool shown = false; float hum = 0f; void Felt() { hum = .12f; } if (G.Coop is { } co) { co.Squeezed += Felt; c.OnLeave(() => co.Squeezed -= Felt); }
            while (true) { if (!shown && G.Coop is { HandInHand: true }) { shown = true; G.UI?.Toast(StoryContext.T("co2_02_ui_04"), 3f); } if (hum > 0f) { hum = 0f; G.Player?.Shake(.03f, .12f); c.Sfx("cloth_move", c.Me + Vector3.up, .4f); } if (South(c.Me) < -9.8f && !Told(c, SplitDanny | SplitZoe) && (!Two || At(1 - I) is not { } o2 || South(c.Me) < South(o2))) Say(c, I == 0 ? SplitDanny : SplitZoe); await c.Frame(); }
        }

        /// <summary>A hand, palm up, where the friend has to be. The prompt says "Hand". It is cold, it does not squeeze, and across the palm runs a row of tiny stitches. All of it is true, and nobody was told whose it is.</summary>
        static async Awaitable HandAtTheEnd(StoryContext c)
        {
            c.ObjectiveAt("co2_02_ui_02", StoreOut, "co2_02_ui_02_hint"); MyTorch(c); if (Auto) c.Beside(HandBot); if (G.Coop != null) c.OnLeave(() => G.Coop.HandOut = false);
            Vector3 Palm(string id, Vector3 stands) { var m = G.Enemies?.Mannequin(id); var t = m != null && m.Transform ? m.Transform : null; return (t ? t.position + t.forward * .42f : stands + Vector3.back * .42f) + Vector3.up * 1.02f; }
            StorySpot Hand(int i, string id, Vector3 stands) { var s = new StorySpot("two_hand_" + (i == 0 ? "left" : "right"), () => Palm(id, stands), () => StoryContext.T("co2_02_ui_03")) { Range = 1.5f, Once = false, When = () => !Is(c, LampOn) && South(c.Me) < South(stands) + 2.2f }.Add(); c.OnLeave(s.Dispose); return s; }
            var hands = new[] { Hand(0, HandL, HandLeft), Hand(1, HandR, HandRight) };
            while (true)
            {
                StorySpot now = null; foreach (var h in hands) if (h.Gripped) now = h; if (now == null || Is(c, LampOn)) { now?.LetGo(); await c.Frame(); continue; } // the friend has pulled: his hand is empty as well
                Do(c, "holds"); c.Sfx("mannequin_hand", now.Focus, .5f); c.Sfx("cloth_move", now.Focus, .5f); var from = c.Me; float looked = 0f, back = 0f; int squeezes = 0; bool seen = false; var stitch = Thing(c, "blood_stitches", now.Focus + Vector3.up * .03f, 0f, "stitch_" + now.Id); if (stitch) stitch.transform.localScale *= .45f;
                while (now.Gripped && !Is(c, LampOn))
                {
                    if (GameInput.Down(GameAction.Talk)) { squeezes++; c.Sfx("cloth_move", now.Focus, .35f); if (squeezes == 1) Do(c, "squeeze"); } // nothing comes back
                    looked = c.Looking(now.Focus, 13f) ? looked + c.Dt : 0f; if (!seen && looked > .8f) { seen = true; Do(c, "stitch"); c.Sfx("thumb_on_plastic", now.Focus, .8f); G.Player?.Shake(.02f, .3f); }
                    var away = c.Me - now.Focus; away.y = 0f; float drawn = Flat(c.Me, now.Focus) - Flat(from, now.Focus); bool pulls = drawn > .08f && G.Coop?.MyWish is { } w && Vector3.Dot(w, away.normalized) > .35f || drawn > PullAt || Auto && botPulls; back = pulls ? back + c.Dt : 0f; if (back > .15f) break; await c.Frame();
                }
                if (!Is(c, LampOn)) { Tock(c, now.Focus); Do(c, "pull"); Lamp(c, false); } if (stitch) stitch.SetActive(false); await c.Until(() => Is(c, LampOn), 4f); // his own clock: the joint and the light come in the moment of the pull, whatever the line does
            }
        }
        static bool botPulls;
        static async Awaitable HandBot(StoryContext c)
        {
            botPulls = false; bool left = I == 0; await BotTo(c, left ? LaneLeftIn : LaneRightIn, .8f); await BotTo(c, left ? LaneLeft : LaneRight, .6f); string id = left ? "two_hand_left" : "two_hand_right"; var at = (left ? HandLeft : HandRight) + Vector3.back * .42f + Vector3.up * 1.02f; using (c.Goal("hold", id, at, 1.4f)) { await c.Wait(left ? 7f : 9f); botPulls = true; await c.Wait(60f); }
        }
        static void Tock(StoryContext c, Vector3 at) { Sound(c, "tock", at + Vector3.up * .5f, 1f, "co_cap_joint"); G.Player?.Shake(.06f, .2f); }

        /** this scene hangs it up and takes it down; the plan of light does not know it */ const string CordLamp = "vision_cord";
        /// <summary>Somebody pulls the cord for them, because one should not have to stand in the dark. The bulb swings.</summary>
        static void Lamp(StoryContext c, bool quiet)
        {
            const string id = CordLamp; if (G.World == null || G.World.Lamp(id) != null) return; var top = Cord + Vector3.up * 3.2f; var l = G.World.AddLamp(id, Cord + Vector3.up * 2.35f, Vector3.down, new Color(1f, .82f, .56f), 1f, 11f); c.OnLeave(() => G.World?.RemoveLamp(id)); if (l == null) return; if (!quiet) c.Sfx("lamp_on", Cord + Vector3.up * 2.4f, .9f); var bulb = Thing(c, "lamp_pendant", Cord + Vector3.up * 2.35f, 0f, "cord");
            c.Beside(async b => { float t = 0f; while (true) { t += b.Dt; float a = (quiet ? .06f : .34f * Mathf.Exp(-t * .05f)) * Mathf.Sin(t * 2.6f); var at = top + new Vector3(Mathf.Sin(a) * .85f, -Mathf.Cos(a) * .85f, Mathf.Sin(a * .7f) * .3f); l.Position = at; if (bulb) bulb.transform.position = at; await b.Frame(); } });
        }

        /// <summary>Seven metres apart, each hand in hand with a mannequin. The two mannequins look at each other. Nothing follows.</summary>
        static async Awaitable TheLamp(StoryContext c)
        {
            var left = G.Enemies?.Mannequin(HandL); var right = G.Enemies?.Mannequin(HandR); if (G.World?.Lamp(CordLamp) == null) { Tock(c, c.Me + Vector3.up * 1.2f); Lamp(c, c.Loading); } c.ObjectiveAt("co2_02_ui_02", StoreOut); if (Auto) c.Beside(async b => { await b.Wait(9f); await BotTo(b, StoreOut, .9f); });
            if (c.Decides) { left?.TurnHeadTo(HandRight + Vector3.up * 1.6f); right?.TurnHeadTo(HandLeft + Vector3.up * 1.6f); if (Is(c, HeCame)) { HeGoes(); if (!Seen(PairLeft)) { left?.Teleport(PairLeft, 120f); right?.Teleport(PairRight, 120f); left?.SetPose("hold_hand_walk"); right?.SetPose("hold_hand_walk"); } } } // the scene was lost to the lights; the thought is not
            c.Glance((c.Me.x < Cord.x ? HandRight : HandLeft) + Vector3.up * 1.4f, .3f, 1.8f); c.Music(MusicState.Unease, 4f); float t = 0f; bool a = false, d = false;
            while (true)
            {
                t += c.Dt; if (c.Decides) Num(c, N, Mathf.Min(60, Mathf.FloorToInt(t))); if (!a && t > 8f) { a = true; if (c.Decides && Is(c, HoldsD | HoldsZ)) Say(c, ThoughtYou | (Is(c, SqueezedD) ? Squeezed4 : 0)); } if (!d && t > 9.5f) { d = true; if (c.Decides) { if (Is(c, LookedD)) Say(c, StitchDanny); else if (Is(c, LookedZ)) Say(c, StitchZoe); } } await c.Frame();
            }
        }
    }
}
