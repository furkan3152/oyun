using UnityEngine;
namespace OneWatching
{
    // co1.06: he follows four eyes. A crank that belongs to somebody else. And one of the two is taken along.
    public sealed partial class CoopNight1
    {
        const int Turns = 40; static readonly Vector3 Opening = P(0f, 0f, 11.4f); /** beside the figure of the day, looking down the street */ static Vector3 Post { get { var a = StoryContext.At("peeky_statue"); return a.Pos + Quaternion.Euler(0f, a.Yaw, 0f) * new Vector3(2.6f, 0f, .7f); } }
        static Vector3 Shaft => StoryContext.Pos("shutter_shaft") + StoryContext.At("shutter_shaft").Forward * .75f + StoryContext.At("shutter_shaft").Rot * Vector3.right * .35f; static Vector3 Ratchet => StoryContext.Pos("shutter_panel") + StoryContext.At("shutter_panel").Forward * .75f - StoryContext.At("shutter_panel").Rot * Vector3.right * .35f;
        static bool Refused(StoryContext c) => c.Two.Num(M) == 9;
        static Beat Seventy()
        {
            float began = 0f, calm = 0f, look = 0f; bool taken = false, back = false; var grip = new float[2];
            return new PairBeat
            {
                Id = "co1.06_seventy_each", Building = "c2.01", Setup = SeventySetup, End = c => { if (c.Decides) { He?.Vanish(); G.Enemies?.Despawn(Twin); } G.Things?.Place(Handle); G.World?.Shutter("d_main")?.Set(0f, true); Num(c, N, 0); Num(c, M, 0); },
                Steps = new[]
                {
                    // 0: the rule, in peace. M: 1 he has put a collar straight
                    new PairStep { Enter = c => { began = c.Now; c.Objective("co1_06_ui_01", "info_desk", "co1_06_ui_01_hint"); }, Danny = ThatsTheMascot, Zoe = ThatsTheMascot, Over = c => G.Things?.Def(Handle) == null ? Any(StoryContext.Pos("info_hook"), 2f) && c.Now - began > 4f : G.Things.Where(Handle) is ThingAt.With or ThingAt.Other || c.Now - began > 240f },
                    // 1: forty turns. One winds, one has the ratchet and the lamp on the dial
                    new PairStep
                    {
                        Enter = c => c.Objective("co1_06_ui_01", "shutter_panel", "co1_06_ui_01_hint"), Job = night => new PairJob("co1.06_crank", Turns, 1f / 1.4f, refusals: night.Refusals), First = () => Shaft, Second = () => Ratchet, FirstDoes = "co1_06_ui_02", SecondDoes = "co1_06_ui_03", Danny = Wind, Zoe = Wind,
                        Cue = (c, cue) => { if ((cue & JobCue.Step) != 0) { c.Sfx("mg_crank_turn", Shaft + Vector3.up, .7f); if (c.Two.Job is { Step: var n } && n % 4 == 0) c.Sfx("mg_ratchet", Ratchet + Vector3.up, .6f); } }, Done = (c, night) => { if (night.Num(M) != 9) night.Set(M, 0); }
                    },
                    // 2: and back. Whoever holds on is cut
                    new PairStep
                    {
                        Enter = c => { began = c.Now; grip[0] = grip[1] = 0f; }, First = () => Shaft, Second = () => Ratchet, FirstDoes = "co1_06_ui_04", SecondDoes = "co1_06_ui_04", Danny = Back, Zoe = Back, Done = (c, night) => G.World?.Shutter("d_main")?.Set(0f, true),
                        Over = c =>
                        {
                            if (Refused(c)) return true; float t = c.Now - began; G.World?.Shutter("d_main")?.Set(WoundBack.At(t), false); for (int i = 0; i < 2; i++) { grip[i] = Holds(i) && (Is(i, Shaft, 2f) || Is(i, Ratchet, 2f)) ? grip[i] + c.Dt : 0f; if (grip[i] > WoundBack.Opens && !c.Two.Cut[i]) c.Two.Cut[i] = true; }
                            if (t > 2f && He is { } p && !p.Visible && Pair && !Seen(Opening)) { p.Appear(Opening, Yaw(Opening, Shaft), PeekyState.Display); p.Lethal = false; } if (!Pair && t > 2f && G.Enemies?.Mannequin(Twin) == null && !Seen(Opening)) Figure(Opening, Yaw(Opening, Shaft), "stand"); return t > WoundBack.Seconds + 1f;
                        }
                    },
                    // 3: behind them. The second one he reaches he takes along; nobody has to be reached
                    new PairStep
                    {
                        Enter = c => { began = c.Now; calm = look = 0f; taken = back = false; if (!Refused(c)) c.Objective("co1_06_ui_05"); }, Danny = BehindThem, Zoe = BehindThem,
                        Over = c =>
                        {
                            if (Refused(c)) return true; float t = c.Now - began; if (!Pair) { look = Sees(Mine, Opening + Vector3.up * 1.4f, 20f) ? look + c.Dt : look; return look > 1.5f && t > 6f || t > 40f; } var p = He; if (p == null) return true;
                            if (!p.Visible && !taken && t < 4f && !Seen(Opening)) { p.Appear(Opening, Yaw(Opening, Shaft), PeekyState.Display); p.Lethal = false; } if (p.State == PeekyState.Display && p.Visible && !back && !taken && ((look += Sees(0, p.Transform.position + Vector3.up * 1.5f, 20f) || Sees(1, p.Transform.position + Vector3.up * 1.5f, 20f) ? c.Dt : 0f) > 1.2f || t > 14f)) { p.Lethal = true; p.State = PeekyState.Lurk; }
                            bool held = G.Coop.Caught || G.Coop.PartnerCaught; taken |= held; if (held) { calm = 0f; return t > 300f; } if (taken) back = true; bool far = !p.Visible || !p.Transform || Flat(Feet(0), p.Transform.position) > 12f && Flat(Feet(1), p.Transform.position) > 12f; calm = back || far ? calm + c.Dt : 0f; return calm > (back ? 5f : 12f) || t > 75f && !held;
                        }
                    },
                    // 4: behind the glass of the desk
                    Scene(null, ItSaysOne, c => { if (c.Decides && He is { } p) { p.Lethal = false; if (p.Visible && p.State != PeekyState.Display) p.State = PeekyState.Display; } c.ObjectiveAt("co1_06_ui_05", StoryContext.Pos("info_desk")); }, (c, night) => c.Done())
                }
            };
        }
        static void SeventySetup(StoryContext c, int step)
        {
            c.Stage(new Stage { At = step < 1 ? "bellamys_door" : "main_doors", Light = LightPreset.Blackout, Music = MusicState.Unease, Viewers = 58 }); c.Allow(); Lay(c); Num(c, Number, 1); G.World?.Shutter("d_main")?.Set(0f, true); if (step == 0) { G.Things?.Place(Handle); Num(c, M, 0); Num(c, N, 0); }
            Prints.Put(c, ("co1_06_note_01", StoryContext.Up("shutter_panel", 1.7f) + StoryContext.At("shutter_panel").Forward * .1f, 2.6f)); if (c.Decides && step == 0 && He is { } p && Pair) { p.Appear(Post, Yaw(Post, StoryContext.Pos("atrium_center")), PeekyState.Lurk); p.Lethal = false; p.SpeedScale = 1f; }
        }

        static async Awaitable ThatsTheMascot(StoryContext c)
        {
            if (c.Decides && Pair) c.Beside(Collar); c.Beside(async b => { using var get = b.Goal("interact", Handle, G.Things?.HookPos(Handle) is Vector3 hangs ? hangs : StoryContext.Up("info_hook", 1.1f), 1.5f); await b.Until(() => b.Two.Step != 0 || G.Things != null && G.Things.Where(Handle) is ThingAt.With or ThingAt.Other); });
            if (!Pair) { await c.Until(() => false); return; } bool Him_(int who) => He is { Visible: true } p && p.Transform && Sees(who, p.Transform.position + Vector3.up * 1.6f, 18f);
            c.Beside(async b => { await b.Until(() => b.Two.Num(M) == 1 || b.Two.Step != 0); if (b.Two.Num(M) != 1) return; await b.Wait(3f); await Bark(b, "co1_06_zoe_02"); });
            await c.Until(() => Him_(0) || Him_(1)); await c.Wait(.8f); await Bark(c, "co1_06_zoe_01", "co1_06_danny_01");
            // the answer to the first question of this night is heard once, whoever talks to whom
            await c.Until(() => G.Coop.PeekyPhase == PairPhase.To && Him_(0) != Him_(1)); await c.Wait(1.2f); if (Him_(1)) await c.Talk("co1_06_zoe_07", "co1_06_danny_06"); else await c.Talk("co2_01_danny_01", "co2_01_zoe_01"); await c.Until(() => false);
        }
        /// <summary>The first time he reaches somebody there is a collar that is not straight. He bows, and goes back to where he stands.</summary>
        static async Awaitable Collar(StoryContext c)
        {
            bool reached = false, done = false; void Did(string what) { if (what == "arms_length") reached = true; else if (what == "cared") done = true; } Ev.PeekyDid += Did; c.OnLeave(() => Ev.PeekyDid -= Did); if (c.Two.Num(M) != 0) return;
            await c.Until(() => reached || c.Two.Step != 0 || He is { Visible: true } h && h.Transform && (Flat(Feet(0), h.Transform.position) < 1.5f || Flat(Feet(1), h.Transform.position) < 1.5f) && (reached = true)); var p = He; if (p?.Transform == null) return;
            if (reached) { int who = Flat(Feet(0), p.Transform.position) < Flat(Feet(1), p.Transform.position) ? 0 : 1; done = false; G.Coop?.PeekyHold(true); c.OnLeave(() => G.Coop?.PeekyHold(false)); p.Care("sleeve", Feet(who) + Vector3.up * 1.35f, 2.4f); await c.Until(() => done, 6f); Num(c, M, 1); p.State = PeekyState.Display; p.SetPose("lean", .5f); await c.Wait(1.1f); p.SetPose(null, .5f); p.LeadTo(Post); await c.Until(() => Flat(p.Transform.position, Post) < .5f || c.Two.Step != 0, 25f); if (c.Two.Step == 0) p.State = PeekyState.Display; G.Coop?.PeekyHold(false); }
            await c.Until(() => c.Two.Step != 0 && !Seen(p.Transform.position)); if (c.Two.Step == 1) p.Vanish(); // while they wind there is nobody. That is worse
        }
        static async Awaitable Wind(StoryContext c)
        {
            float none = 0f; bool said = false; var dial = G.World?.Shutter("d_main");
            while (true)
            {
                if (c.Two.Job is { Finished: false } job)
                {
                    if (c.Decides) dial?.Set(job.Work, false); bool any = Holds(0) || Holds(1); none = any ? 0f : none + c.Dt; if (c.Decides && none > PairJob.Patience[0]) { c.Two.Set(M, 9); job.Set(Turns); } // nobody wants to. Then nobody has to
                    if (!said && job.Step >= 30) { said = true; c.Sfx("far_creak", StoryContext.Up("main_doors", 2.4f), .5f, .7f); } if (any && Mine == 1 - Winder() && Holds(Mine)) G.Player?.Shake(.02f + .05f * job.Work / Turns, .12f);
                }
                await c.Frame();
            }
        }
        /** who is nearer to the shaft */ static int Winder() => Flat(Feet(0), Shaft) < Flat(Feet(1), Shaft) ? 0 : 1;

        static async Awaitable Back(StoryContext c)
        {
            if (Refused(c)) return; c.Sfx("mg_crank_slip", Shaft + Vector3.up, .7f, .7f); c.Caption("co1_06_cap_01", Shaft + Vector3.up, 3f); var cut = new bool[2]; for (int i = 0; i < 2; i++) cut[i] = c.Two.Cut[i]; c.Beside(async b => { await b.Wait(2.6f); await Bark(b, "co1_06_danny_02", "co1_06_zoe_03"); }); float click = 0f;
            while (true)
            {
                if ((click -= c.Dt) < 0f) { click = .55f; c.Sfx("mg_ratchet", Shaft + Vector3.up, .5f, .75f); } if (Holds(Mine)) G.Player?.Shake(.06f, .12f);
                for (int i = 0; i < 2; i++) if (c.Two.Cut[i] && !cut[i]) { cut[i] = true; int who = i; c.Sfx("mg_drop", Shaft + Vector3.up, .5f); if (who == Mine) { G.Player?.Shake(.35f, .4f); if (!Kit.Reduced) Kit.Thing(c, "blood_palm", Shaft + Vector3.up * .95f - StoryContext.At("shutter_shaft").Forward * .7f, StoryContext.At("shutter_shaft").Yaw, "first_palm"); } c.Beside(async b => { await b.Wait(1.5f); await b.Until(() => !b.S.Speaking, 8f); await b.Say(who == 0 ? "co1_06_danny_09" : "co1_06_zoe_10"); }); }
                await c.Frame();
            }
        }

        static async Awaitable BehindThem(StoryContext c)
        {
            if (Refused(c)) return; c.Hush(); void Taken(bool me, string cause) { int who = me ? Mine : 1 - Mine; c.Beside(async b => { b.Hush(); await b.Say(who == 0 ? "co1_06_zoe_08" : "co1_06_danny_07"); await b.Wait(9f); if (G.Coop != null && (who == Mine ? G.Coop.Caught : G.Coop.PartnerCaught)) await b.Say(who == 0 ? "co1_06_danny_08" : "co1_06_zoe_09"); }); }
            Ev.CoopCaught += Taken; c.OnLeave(() => Ev.CoopCaught -= Taken); if (!Pair) { using var see = c.Goal("look", "first_opening", Opening + Vector3.up * 1.4f, 1f); await c.Until(() => Sees(Mine, Opening + Vector3.up * 1.4f, 20f)); c.Sfx("lens_focus", Opening + Vector3.up * 1.6f, .4f); await c.Until(() => false); return; }
            // the automatic players look at him together for a while, and then get out of his way behind the desk
            using (c.Goal("look", "first_opening", Opening + Vector3.up * 1.5f, 1f)) await c.Wait(14f); using var away = c.Goal("goto", "info_desk", StoryContext.Pos("info_desk"), 2f); await c.Until(() => false);
        }
        static async Awaitable ItSaysOne(StoryContext c)
        {
            if (c.Two.Cut[0] || c.Two.Cut[1]) { Kit.Thing(c, "plaster", StoryContext.Up("info_desk", 1.1f), 20f, "first_plaster"); } using var goal = c.Goal("goto", "info_desk", StoryContext.Pos("info_desk"), 2f); if (!Pair) { await c.Wait(4f); return; } if (Refused(c)) { await Bark(c, "co1_06_zoe_04"); return; }
            await c.Until(() => All(StoryContext.Pos("info_desk"), 5f), 30f); await c.Wait(3f); c.Anim("check_phone", .3f); await c.Talk("co1_06_danny_03", "co1_06_zoe_05"); await c.Wait(1.2f); await c.Say("co1_06_danny_04"); await c.Wait(1.4f); await c.Say("co1_06_danny_05"); await c.Wait(1f); await c.Say("co1_06_zoe_06"); c.Anim("idle", .4f); await c.Wait(1.6f); await c.Say("co1_06_zoe_04");
        }
    }
}
