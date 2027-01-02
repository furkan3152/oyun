using System;
using UnityEngine;
namespace OneWatching
{
    // c4.07: the police are standing in front of him, and he is a mannequin.
    public sealed partial class Ch4b
    {
        static readonly string[] shown = { "look_over_shoulder", "arms_crossed", "head_turn", "present", "look_up", "stand" };
        static void HelpSetup(StoryContext c)
        {
            Night(c, "panel_bellamys", 41000); Ch4a.ShortWayIsFree(); c.Dial(0f, true); G.Enemies?.CalmAll(); float yaw = StoryContext.At("bellamys_window_r").Yaw;
            for (int n = 1; n <= 6; n++) if (G.World?.Prop("pedestal_" + n) is { } block && block) { var at = block.transform.position + Vector3.up * .35f; if (c.Loading || G.Enemies?.Mannequin("window_" + n) != null || Unseen(at)) Figure("window_" + n, at, yaw + (n % 3 - 1) * 14f, shown[n - 1], n); }
            var last = Off("bellamys_window_r", .35f, -.25f); if (c.Loading || G.Enemies?.Mannequin("window_7") != null || Unseen(last)) Figure("window_7", last, yaw, "hand_on_hip", 7);
        }
        static void HelpEnd(StoryContext c)
        {
            c.Dial(0f, true); G.Enemies?.Despawn("officer_1"); G.Enemies?.Despawn("officer_2"); GoesUnseen(); if (G.World != null && !G.World.Prop("door_chain") && AssetCatalog.Has<GameObject>("door_chain")) c.Spawn("door_chain", Off("main_doors", .12f, 1.12f, 1.05f), StoryContext.At("main_doors").Yaw, "door_chain", true); // on the outside, where it belongs
        }

        static async Awaitable Help(StoryContext c)
        {
            Vector3 steel = StoryContext.Up("main_doors", 1.6f), pane = StoryContext.Pos("pose_bell_r"); c.Objective("c4_07_ui_01", NightPanels.A, "c4_07_ui_01_hint"); bool done = G.Run != null && G.Run.Panels.On(NightPanels.A);
            await c.Panel(NightPanels.A); c.Done(); if (!done && !c.Speedrun) { await c.Wait(.5f); await Quiet(c, 4f); await c.Say("c4_07_danny_01"); await c.Wait(.8f); }

            // Outside somebody moves a chain out of the way. He has a key, and he is in no hurry.
            var cops = new Officers(c); c.OnLeave(cops.Leave); c.Beside(cops.Come); using (c.Goal("goto", "bellamys_window_r", StoryContext.Pos("bellamys_window_r"), 1.4f)) await c.Until(() => cops.Voices); c.Music(MusicState.None, 1.5f); float heard = c.Now;
            bool Hid() => G.Player?.HidingIn != null; bool Glass() => c.Near("bellamys_door", 4f) || c.Near("bellamys_window_r", 4f) || c.Near("bellamys_window_l", 4f) || !In(c, "bellamys fitting"); float patience = c.ByDiff(20f, 16f, 14f);
            using (c.Goal("goto", "bellamys_window_r", StoryContext.Pos("bellamys_window_r"), 1.2f)) await c.Until(() => cops.Gone || !Hid() && !cops.AtPane && (Glass() || c.Now - heard > patience) || !Hid() && cops.AtPane);
            if (!cops.Gone) { if (cops.AtPane) await HeldBack(c, cops); else await AsOneOfThem(c, cops); }

            // Ten seconds in which nobody speaks. Whoever listens hears that there is a chain now, and on which side.
            c.Done(); if (c.Speedrun) { Sound(c, "padlock_shut", "door_lock", steel, .7f, .8f); c.Music(MusicState.Dread, 5f); return; }
            using (c.Goal("wait", "chain")) { c.Mute(.75f, 1.2f); await c.Wait(1.6f); for (int i = 0; i < 7; i++) { Sound(c, "chain_link", "keys_jingle", steel, .5f - i * .02f, .58f + i % 3 * .05f); await c.Wait(i == 3 ? 1.5f : .85f); } await c.Wait(.7f); Sound(c, "padlock_shut", "door_lock", steel, .7f, .8f); c.Mute(0f, 4f); c.Music(MusicState.Dread, 5f); await c.Wait(1.8f); }
        }

        /// <summary>He runs to the glass, and gets as far as a hand on his shoulder. When it is light again he stands where the wires are, between the others, and somebody large stands behind him.</summary>
        static async Awaitable AsOneOfThem(StoryContext c, Officers cops)
        {
            var me = G.Player; var he = He; float yaw = StoryContext.At("pose_bell_r").Yaw; if (me == null) { await c.Until(() => cops.Gone); return; }
            await Quiet(c, 2.5f); await c.Say("c4_07_danny_02", .1f); c.Hush(); c.Sfx("peeky_fur", me.EyePos, 1f); c.Sfx("breath_in_close", me.EyePos, .5f); me.Shake(.12f, .25f); await c.Fade(1f, .12f); if (me.HidingIn != null) me.LeaveHiding(); me.Flashlight = false; me.EnterPose("pose_bell_r", true); me.BreathCovered = true;
            void Free() { me.BreathCovered = false; me.LeavePose(); } c.OnLeave(Free);
            if (he != null) { he.Appear(Off("pose_bell_r", -.12f, -.72f), yaw, PeekyState.Display); he.Lethal = false; he.EyesOn = false; he.SetPose("stand_statue"); he.Touch("shoulder", 5f); } await c.Wait(.45f); await c.Fade(0f, .5f); c.Objective("c4_07_ui_02"); c.Music(MusicState.Stalked, 3f);

            // Idling is right. A tremble is put right, as one straightens a tie. What somebody means is something else.
            int slips = 0, seen = 0, most = GameRules.PoseTells(c.Diff); float push = 0f; bool meant = false; void Told(string how) => slips++; Ev.PoseTell += Told; c.OnLeave(() => Ev.PoseTell -= Told);
            using (c.Goal("wait", "window"))
                while (!cops.Gone)
                {
                    await c.Frame(); if (me.Dead) return; if (me.PoseSeconds > 1f && GameInput.Down(GameAction.Interact)) meant = true; push = GameInput.Move.magnitude > .5f ? push + c.Dt : Mathf.Max(0f, push - c.Dt * 2f); if (push > .7f || !me.IsPosing) meant = true;
                    if (meant) break; if (slips <= seen) continue; seen = slips; if (seen >= most) break;
                    float side = seen % 2 == 0 ? 1f : -1f; he?.Touch("shoulder", 1.7f); c.Sfx("peeky_fur", me.EyePos + Vector3.down * .3f, .7f); me.NudgeView(4.5f * side, -1.5f, .9f); await c.Wait(.5f); c.Sfx("cloth_move", me.EyePos + Vector3.down * .4f, .45f);
                }
            Ev.PoseTell -= Told; if (!cops.Gone) { await Heard(c, cops, he, meant); return; }
            G.Run?.Mind.Note(Habit.OBEY, true, "c4.07.still"); he?.Touch("none"); c.Sfx("peeky_fur", me.EyePos + Vector3.down * .3f, .4f); await c.Wait(1.1f); he?.Vanish(); if (he != null) he.EyesOn = true; Free(); c.Music(MusicState.None, 1f);
        }

        /// <summary>It is allowed and it is heard, as a noise in an old building. The hand is faster, and very careful. A beam stays on four still figures for a moment, and moves on.</summary>
        static async Awaitable Heard(StoryContext c, Officers cops, IPeeky he, bool meant)
        {
            var me = G.Player; if (me == null) return; Vector3 mouth = me.EyePos + Vector3.down * .12f; c.Freeze("window"); if (meant) { c.Refuse(); await Quiet(c, .4f); c.Hush(); float word = c.SayOver("c4_07_danny_03"); await c.Wait(Mathf.Min(word * .8f, 1.1f)); c.Hush(); }
            c.Sfx("peeky_fur", mouth, 1f); he?.Touch("chin", 5f); c.Mute(.75f, .3f); cops.Back = true; await c.Wait(cops.AtPane ? 2.8f : 3.6f); await c.Fade(1f, .5f); await c.Wait(.4f); if (he != null) { he.Lethal = true; he.EyesOn = true; } me.BreathCovered = false; me.LeavePose(); me.Die("peeky"); await c.Wait(.4f); if (me.Dead) await c.Until(() => false); // or somebody has pulled him out of it, with two of them: then it goes on without him
            c.Mute(0f, 1f); he?.Vanish(); await c.Fade(0f, .8f); await c.Until(() => cops.Gone);
        }

        /// <summary>He sat in the cupboard until they stood at the window, and then came out. Four metres, and somebody who has always been behind him.</summary>
        static async Awaitable HeldBack(StoryContext c, Officers cops)
        {
            var me = G.Player; var he = He; if (me == null || he == null) { await c.Until(() => cops.Gone); return; } bool Out() => cops.Gone || Glass4(c); using (c.Goal("goto", "bellamys_window_r", StoryContext.Pos("bellamys_window_r"), 2f)) await c.Until(Out, 25f); if (cops.Gone) return;
            await Quiet(c, 1.5f); c.Beside(b => b.Say("c4_07_danny_02", .1f)); await c.Wait(1.1f); var back = c.Me - Flatten(me.LookDir) * .8f; he.Appear(back, YawTo(back, c.Me), PeekyState.Display); he.Lethal = false; he.EyesOn = false; c.Hush(); c.Sfx("peeky_fur", me.EyePos, 1f); he.Touch("chin", 4f); me.Flashlight = false; me.Grab(he.Transform, 60f); c.OnLeave(() => { if (G.Player is { Grabbed: true } p) p.Release(); }); c.Mute(.4f, .6f);
            using (c.Goal("wait", "held")) await c.Until(() => cops.Gone); me.Release(); c.Mute(0f, 2f); c.Sfx("peeky_fur", me.EyePos, .4f); await c.Until(() => Unseen(he.Transform ? he.Transform.position : c.Me, 1.6f), 1.2f); he.EyesOn = true; he.Vanish();
        }
        static bool Glass4(StoryContext c) => c.Near("bellamys_door", 5f) || c.Near("bellamys_window_r", 5f) || c.Near("bellamys_window_l", 5f);

        /// <summary>Two men, two lamps, a key. They are good at their work and their work is not this.</summary>
        sealed class Officers
        {
            readonly StoryContext c; readonly Vector3 steel, doors; readonly Transform beamA, beamB; ICharacter a, b; public bool Voices { get; private set; } public bool AtPane { get; private set; } public bool Gone { get; private set; } /** somebody has made a noise in the window */ public bool Back;
            public Officers(StoryContext c) { this.c = c; steel = StoryContext.Up("main_doors", 1.6f); doors = Off("main_doors", 0f, -1.5f); beamA = c.S.Point("beam_a", Off("info_hook", 0f, 0f, 1.4f), Quaternion.identity); beamB = c.S.Point("beam_b", StoryContext.Up("bench_w", .8f), Quaternion.identity); }
            public void Leave() { c.S.Place("detective", null); a?.Talk(false); b?.Talk(false); }
            static Vector3 Face => G.Player is { IsPosing: true } p ? p.EyePos : StoryContext.Up("pose_bell_r", 1.75f); static Vector3 Row(float along, float up = 1.45f) => Off("bellamys_window_r", along, -.3f, up);
            async Awaitable Line(StoryContext x, string id, ICharacter who) { await Quiet(x, 3f); if (who?.Transform) x.S.Place("detective", who.Transform); who?.Talk(true); await x.Say(id, 0f, .35f); who?.Talk(false); }
            static async Awaitable Sweep(StoryContext x, Transform beam, Vector3 to, float seconds) { Vector3 from = beam.position; for (float t = 0f; t < seconds; t += x.Dt) { beam.position = Vector3.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t / seconds)); await x.Frame(); } beam.position = to; }

            public async Awaitable Come(StoryContext x)
            {
                bool brief = x.Speedrun; x.S.Place("detective", x.S.Point("at_doors", steel, Quaternion.identity)); await x.Wait(brief ? .2f : 1.6f); Sound(x, "chain_drag", "keys_jingle", steel, .45f, .55f); await x.Wait(brief ? .2f : 1.3f); x.Sfx("key_unlock", steel, .5f); await x.Wait(brief ? .2f : .9f); x.Sfx("shutter_up", steel, .85f);
                for (float t = 0f; t < 6f; t += x.Dt * (brief ? 2f : 1f)) { x.Dial(Mathf.Lerp(ShutterDial.Slack, ShutterDial.Full, t / 6f), false); if (a == null && t > 3.6f) Enter(); if (!Voices && t > 4.2f) { Voices = true; x.Beside(y => Line(y, "c4_07_detective_01", a)); } await x.Frame(); } x.Dial(ShutterDial.Full, false); x.Sfx("shutter_stop", steel, .7f);

                // eighteen seconds of a street that gets darker behind them
                Vector3 toA = Off("bellamys_window_r", 1.1f, 3.5f), toB = Off("bellamys_window_r", -.9f, 3.1f); a?.MoveTo(toA, brief ? 3.2f : 1.9f); b?.MoveTo(toB, brief ? 3.1f : 1.85f); x.Beside(y => Sweep(y, beamA, Off("coffee_counter", 0f, 0f, 1.3f), brief ? 2f : 6f)); if (!brief) { await x.Wait(3.2f); x.Sfx("radio_chatter", steel, .35f); x.Beside(y => Line(y, "c4_07_detective_02", b)); x.Beside(y => Sweep(y, beamB, Row(-1f, 2.2f), 8f)); await x.Wait(5f); await Sweep(x, beamA, Row(3f), 3f); }
                await x.Until(() => There(a, toA) && There(b, toB), 26f); a?.LookAt(beamA); b?.LookAt(beamB); AtPane = true;

                await Show(async y =>
                {
                    y.Beside(z => Sweep(z, beamA, Row(-3f), 4.2f)); y.Beside(z => Sweep(z, beamB, Row(2.5f, .4f), 3f)); await Line(y, "c4_07_detective_03", a); await y.Wait(.7f);
                    // two seconds of light in his face. He could say anything now
                    await Sweep(y, beamB, Face, .9f); await y.Wait(y.NG ? 2.6f : 1.2f); if (!brief) { await Line(y, "c4_07_detective_06", b); await Line(y, "c4_07_detective_07", a); } y.Beside(z => Sweep(z, beamB, Row(-2f, .3f), 2f)); await y.Wait(.6f);
                    if (G.Player is { IsFilming: true, IsPosing: true }) { y.Beside(z => Sweep(z, beamB, Face + Vector3.down * .35f, .7f)); b?.Play("wave"); await Line(y, "c4_07_detective_10", b); y.Beside(z => Sweep(z, beamB, Row(-1.6f, .3f), 1.4f)); }
                    await Line(y, "c4_07_detective_04", b); if (brief) return; y.Beside(z => Sweep(z, beamA, Row(1.8f, .15f), 2.4f)); await Line(y, "c4_07_detective_05", a); await y.Wait(.3f); await Line(y, "c4_07_detective_11", b); y.Beside(z => Sweep(z, beamA, Face, .8f)); await y.Wait(1f); await Line(y, "c4_07_detective_12", a); y.Beside(z => Sweep(z, beamA, Row(-3.5f, .6f), 1.5f)); await y.Wait(.5f);
                }, x);
                a?.LookAt(null); b?.LookAt(null); a?.MoveTo(doors + Vector3.right * .6f, brief ? 3.2f : 1.75f); b?.MoveTo(doors, brief ? 3.2f : 1.75f); if (brief) { await x.Until(() => There(a, doors, 2f) && There(b, doors, 1.6f), 12f); G.Enemies?.Despawn("officer_1"); G.Enemies?.Despawn("officer_2"); a = b = null; x.Dial(0f, true); x.Sfx("shutter_slam", steel, .8f); Gone = true; return; }
                x.Beside(y => Line(y, "c4_07_detective_08", b)); await x.Wait(6f); await Line(x, "c4_07_detective_09", a); await x.Until(() => There(a, doors, 2f) && There(b, doors, 1.6f), 22f); G.Enemies?.Despawn("officer_1"); G.Enemies?.Despawn("officer_2"); a = b = null;
                x.Sfx("shutter_down", steel, .85f); for (float t = 0f; t < 5f; t += x.Dt) { x.Dial(Mathf.Lerp(ShutterDial.Full, ShutterDial.Slack, t / 5f), false); await x.Frame(); } x.Dial(0f, true); x.Sfx("shutter_slam", steel, .8f); await x.Wait(.6f); Gone = true;
            }
            /// <summary>Their talk at the window. A noise breaks it off: both lamps come back, stay on four still figures, and that was all.</summary>
            async Awaitable Show(Func<StoryContext, Awaitable> talk, StoryContext x)
            {
                if (await x.Race(talk, async y => await y.Until(() => Back)) == 0) return; x.Beside(y => Sweep(y, beamA, Face, .5f)); await Sweep(x, beamB, Row(.6f), .7f); await x.Wait(1.5f); x.Beside(y => Sweep(y, beamA, Row(-2f, .4f), 1.2f)); await x.Wait(2f);
            }
            void Enter() { a = c.Person("officer", "officer_1", doors + Vector3.right * .6f, StoryContext.At("main_doors").Yaw + 180f); b = c.Person("officer_b", "officer_2", doors, StoryContext.At("main_doors").Yaw + 180f); a?.LookAt(beamA); b?.LookAt(beamB); }
            static bool There(ICharacter who, Vector3 at, float near = .7f) => who?.Transform == null || Flat(who.Transform.position, at) < near || !who.Moving;
        }
    }
}
