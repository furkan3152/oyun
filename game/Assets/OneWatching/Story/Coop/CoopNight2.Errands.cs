using System;
using UnityEngine;
namespace OneWatching
{
    // co2.01. Two errands on two storeys. The button of the one lights the way of the other, because two of them came; and at the end somebody goes on buying light for them.
    public sealed partial class CoopNight2
    {
        const string SwUp = "btn_svc_f", SwDown = "btn_svc_g", RoomUp = "svc_f_n", RoomDown = "svc_g_n";
        const int /** said */ DannyFirst = 1, ZoeFirst = 2, Behind = 4, /** facts */ UpPressed = 1, DownPressed = 2;
        /* when first asked for, see the drum */ static (string id, Vector3 at, int corridor)[] windowsAt; static (string id, Vector3 at, int corridor)[] windows => windowsAt ??= new[] { ("two_win_1", FigureUp1, 0), ("two_win_2", FigureUp2, 0), ("two_win_3", FigureDown1, 1), ("two_win_4", FigureDown2, 1) };

        static Beat Errands() => new PairBeat
        {
            Id = "co2.01_one_for_the_other", Checkpoint = true, Building = Plan, Setup = ErrandSetup,
            Steps = new[]
            {
                new PairStep { Danny = Errand, Zoe = Errand, Enter = c => { Num(c, N, 0); Num(c, M, 0); }, Over = c => Carried(c, Straps) && Carried(c, Pin) && AtStairs(c, Straps) && AtStairs(c, Pin), Done = (c, night) => { night.Set(N, 0); night.Set(M, 0); } },
                new PairStep { Goal = "co2_01_ui_10", Danny = ThirdHand, Zoe = ThirdHand, Over = c => c.S.BeatTime > 0f && c.Two.Num(M) >= 1, Done = Over }
            },
            End = c => { if (!c.Decides) return; Gone("two_win_1", "two_win_2", "two_win_3", "two_win_4"); Belt(c); }, Assume = Belt
        };
        /** later scenes: both things are in their belts */ static void Belt(StoryContext c) { if (!c.Decides) return; if (c.Two.Num(Straps) is 0 or 3) c.Two.Set(Straps, 2); if (c.Two.Num(Pin) is 0 or 3) c.Two.Set(Pin, 1); c.Two.Forget(Straps); c.Two.Forget(Pin); }
        static bool Carried(StoryContext c, string thing) => c.Two.Num(thing) is 1 or 2; static bool Mine(StoryContext c, string thing) => c.Two.Num(thing) == I + 1;
        static bool AtStairs(StoryContext c, string thing) { int who = c.Two.Num(thing) - 1; if (who is < 0 or > 1) return false; if (!Plays(who) && Two) return true; /* he is made ready somewhere, or away: nobody waits for him */ return Is(who, MeetUp, 4f) || Is(who, MeetDown, 4f) || At(who) is not null && At(who).Value.y < -1.5f || At(who) == null; }

        static void ErrandSetup(StoryContext c, int step)
        {
            Begin(c, step == 0 ? "exit_corridor_start" : I == 1 ? "stairs_f_door" : "stairs_g_door", MusicState.Unease); if (step == 0) Here(c, StoryContext.Pos("exit_corridor_start"), StoryContext.At("exit_corridor_start").Yaw);
            Voices(c, (DannyFirst, L("co2_01_danny_02", "co2_01_zoe_02")), (ZoeFirst, L("co2_01_zoe_03", "co2_01_danny_03")), (Behind, L("co2_01_danny_04", "co2_01_zoe_04")));
            foreach (var w in windows) Figure(c, w.id, w.at, 90f, w.corridor == 0 ? "stand" : "hand_on_hip", MannequinState.Stalker);
            Cards(c); Things(c); Hears(c, (who, act) => Heard(c, who, act)); if (step < 2) Corridors(c);
        }
        /// <summary>Over the plate of every button hangs a card, in neat hand lettering.</summary>
        static void Cards(StoryContext c)
        {
            if (G.Layout == null) return; int n = 0; foreach (var id in new[] { SwUp, SwDown }) if (G.Layout.Switches.TryGetValue(id, out var d)) foreach (var a in d.At)
            {
                var out_ = a.Rot * Vector3.forward; var at = a.Pos + Vector3.up * .34f + out_ * .03f; Block(c, "card", at, a.Yaw is > 45f and < 135f or > 225f and < 315f ? new Vector3(.008f, .11f, .3f) : new Vector3(.3f, .11f, .008f), Chalk);
                c.Spot("two_card_" + ++n, at, "ui_note_paper", _ => G.UI?.Toast(StoryContext.T("co2_01_sign_01"), 3f), 0f, 1.7f, once: false);
            }
        }
        static void Heard(StoryContext c, int who, string act)
        {
            var night = c.Two; switch (act)
            {
                case "take_straps": if (night.Num(Straps) is 0 or 3) { night.Set(Straps, who + 1); night.Forget(Straps); } break;
                case "take_pin": if (night.Num(Pin) is 0 or 3) { night.Set(Pin, who + 1); night.Forget(Pin); } break;
                case "put": if (At(who) is { } p) foreach (var t in new[] { Straps, Pin }) if (night.Num(t) == who + 1) { night.Set(t, 3); night.Put(t, new ThingPlace(p, 0f)); } break;
                case "press_up": case "press_down":
                    int b = act == "press_up" ? 0 : 1; light.Press(b); if (!Is(c, UpPressed | DownPressed) && Two) Say(c, who == 0 ? DannyFirst : ZoeFirst); Set(c, b == 0 ? UpPressed : DownPressed); break;
            }
        }
        /// <summary>The straps and the pin: where the plan has them, in a hand, or where somebody put them down to run. Left alone for ninety seconds they are back where they came from.</summary>
        static void Things(StoryContext c)
        {
            One(Straps, "cargo_strap", AtStraps + Vector3.up * .02f, "co2_01_ui_04", -.12f); One(Pin, "jack_handle", AtPin + Vector3.up * .02f, "co2_01_ui_05", .12f);
            c.Verb("two_put", "co2_01_ui_07", _ => { Do(c, "put"); c.Sfx("handle_ground", c.Me, .7f); }, false, () => (Mine(c, Straps) || Mine(c, Pin)) && G.Player is { IsCrouching: true });
            c.Beside(async b => { float lies = 0f, lies2 = 0f; while (true) { if (b.Decides) { lies = Back(Straps, lies); lies2 = Back(Pin, lies2); } await b.Frame(); } float Back(string t, float s) { if (Alone && b.Two.Num(t) == 2 - I) b.Two.Set(t, I + 1); /* his friend is gone: it goes on in the belt of whoever is left */ if (b.Two.Num(t) != 3) return 0f; if ((s += b.Dt) < PairJob.Lapse) return s; b.Two.Set(t, 0); b.Two.Forget(t); return 0f; } });
            void One(string id, string type, Vector3 home, string prompt, float side)
            {
                var g = Thing(c, type, home, 20f, id); Vector3 Lies() => c.Two.Thing(id) is { } t ? t.Pos + Vector3.up * .02f : home;
                c.Spot("take_" + id, home, prompt, _ => { Do(c, "take_" + id); c.Sfx(id == Pin ? "handle_ground" : "cloth_move", c.Me, .6f); }, .6f, 2.2f, once: false, when: () => c.Two.Num(id) is 0 or 3).Point = () => Lies() + Vector3.up * .3f;
                c.Beside(async b => { while (g) { int by = b.Two.Num(id); if (by is 1 or 2 && Body(by - 1)) Held(g.transform, by - 1, .42f, .98f, side); else g.transform.position = Lies(); await b.Frame(); } });
            }
        }

        static CrossLight light = new();
        /// <summary>Two corridors. Where it is decided the seconds run; both machines switch their own lamps by the numbers, and tell each other about every press.</summary>
        static void Corridors(StoryContext c)
        {
            light = new CrossLight(); c.OnLeave(() => { foreach (var id in new[] { SwUp, SwDown }) G.World?.Switch(id)?.Off(); });
            c.Beside(async b =>
            {
                var left = new float[2]; bool theirs = false, my = false; void Changed(string id, bool on, string who) { if (id is SwUp or SwDown && who == "partner") theirs = true; } Ev.SwitchChanged += Changed; c.OnLeave(() => Ev.SwitchChanged -= Changed);
                var wait = new OnePatience(); var steps = new float[windows.Length];
                while (true)
                {
                    for (int i = 0; i < 2; i++)
                    {
                        if (G.World?.Switch(i == 0 ? SwUp : SwDown) is not { } s) continue; bool pressed = s.SecondsLeft > left[i] + .5f; bool lit = b.Two.Num(i == 0 ? N : M) > 0 && b.Two.Step == 0 || b.Two.Step == 1 && CrossLight.ThirdHand(b.S.BeatTime - third) && third > 0f;
                        if (pressed && !theirs) { Do(b, i == 0 ? "press_up" : "press_down"); b.Sfx("light_switch_far", b.Me + Vector3.up * 2f, .7f); } // it clicks, and nothing here gets brighter
                        if (lit != s.On) { my = true; if (lit) s.Press("co2"); else s.Off(); my = false; } left[i] = s.SecondsLeft;
                    }
                    theirs = my; if (b.Decides && b.Two.Step == 0) { light.Tick(b.Dt); Help(b, wait); Num(b, N, light.Left(0)); Num(b, M, light.Left(1)); Walkers(b, steps); } await b.Frame();
                }
            });
        }
        /// <summary>He carries, it is dark, and nobody presses: after the patience of this night it gets light by itself, from the other end.</summary>
        static void Help(StoryContext c, OnePatience wait)
        {
            int dark = -1; for (int who = 0; who < 2; who++) { int i = InCorridor(who); if (i >= 0 && !light.Lit(i) && (c.Two.Num(Straps) == who + 1 || c.Two.Num(Pin) == who + 1)) dark = i; }
            if (wait.Tick(c.Dt, dark >= 0, !Two, c.Two.Refusals)) { light.Set(dark, CrossLight.Seconds); if (Two) c.Two.Refusals++; wait.Clear(); }
        }
        static int InCorridor(int who) { if (At(who) is not { } p) return -1; string r = G.World?.RoomAt(p); return r == RoomUp ? 0 : r == RoomDown ? 1 : -1; }
        /// <summary>On the way back a figure stands only for an eye and a light. The torch hangs down over what he carries and helps nobody. A step every .9 s, half a metre, and one scrape for every step, never a false one.</summary>
        static void Walkers(StoryContext c, float[] next)
        {
            for (int k = 0; k < windows.Length; k++)
            {
                var w = windows[k]; var m = G.Enemies?.Mannequin(w.id); if (m == null || !m.Transform) continue; int who = -1; for (int j = 0; j < 2; j++) if (InCorridor(j) == w.corridor && Plays(j) && (c.Two.Num(Straps) == j + 1 || c.Two.Num(Pin) == j + 1)) who = j;
                if (who < 0) { if (m.State == MannequinState.Prop) m.State = MannequinState.Stalker; continue; } m.State = MannequinState.Prop; var at = m.Transform.position; if (light.Lit(w.corridor) && Seen(at)) { next[k] = .9f; continue; }
                if ((next[k] -= c.Dt) > 0f) continue; next[k] = c.ByDiff(1.2f, .9f, .7f); var to = At(who).Value; float d = Flat(at, to); if (d > 22f) continue; if (d < 1.5f) { m.Lethal = true; m.State = MannequinState.Hunting; continue; } // from here on it is a figure like any other: it takes him by the sleeve
                var step = Vector3.MoveTowards(at, new Vector3(to.x, at.y, to.z), .5f); m.Teleport(step, Yaw(step, to)); m.SetPose(d < 5f ? "reach_low" : "stand"); Sound(c, "mannequin_scrape", step, .8f, "cap_scrape");
            }
        }

        /// <summary>One of them. Whoever is in the upper corridor first fetches the straps; whoever is alone fetches both.</summary>
        static async Awaitable Errand(StoryContext c)
        {
            string goal = null; bool full = false; if (Auto) c.Beside(ErrandBot); c.OnLeave(() => { if (G.Player != null) G.Player.FlashlightAvailable = true; });
            while (true)
            {
                bool s = Mine(c, Straps), p = Mine(c, Pin), sFree = c.Two.Num(Straps) is 0 or 3, pFree = c.Two.Num(Pin) is 0 or 3; string now;
                if ((s || p) && !(Alone && (sFree || pFree))) now = "co2_01_ui_09"; else if (sFree && (!pFree || I == 1)) now = "co2_01_ui_02"; else if (pFree) now = "co2_01_ui_03"; else now = "co2_01_ui_09";
                if (now != goal) { goal = now; if (now == "co2_01_ui_09") c.ObjectiveAt(now, c.Me.y > 2.5f ? MeetUp : MeetDown); else c.ObjectiveAt(now, now == "co2_01_ui_02" ? AtStraps : AtPin, now + "_hint"); }
                if (full != (s || p)) { full = s || p; if (G.Player != null) { if (full) G.Player.Flashlight = false; G.Player.FlashlightAvailable = !full; } Knees(c, full); } await c.Frame();
            }
        }
        /** this scene makes it and takes it away; the plan of light does not know it */ static ILamp knees;
        /** the clipped torch: his knees, the load, and nothing else */ static void Knees(StoryContext c, bool on)
        {
            if (!on) { knees = null; G.World?.RemoveLamp("vision_knees"); return; } var l = knees = G.World?.AddLamp("vision_knees", c.Me + Vector3.up * 1f, Vector3.down, new Color(1f, .93f, .8f), .35f, 1.6f, 70f); c.OnLeave(() => { knees = null; G.World?.RemoveLamp("vision_knees"); }); if (l == null) return; c.Beside(async b => { while (knees == l) { l.Position = b.Me + (G.Player?.Transform ? G.Player.Transform.forward : Vector3.forward) * .25f + Vector3.up * 1.15f; await b.Frame(); } });
        }
        static async Awaitable ErrandBot(StoryContext c)
        {
            async Awaitable Press(StoryContext b) { int i = InCorridor(I); if (i < 0 || G.Layout == null || !G.Layout.Switches.TryGetValue(i == 0 ? SwUp : SwDown, out var d)) return; Vector3 best = d.At[0].Pos; foreach (var a in d.At) if (Flat(a.Pos, b.Me) < Flat(best, b.Me)) best = a.Pos; int before = b.Two.Num(i == 0 ? M : N); using (b.Goal("interact", d.Id, best, 1.8f)) await b.Until(() => b.Two.Num(i == 0 ? M : N) > before, 14f); }
            async Awaitable Fetch(StoryContext b, string id, Vector3 at) { while (b.Two.Num(id) is 0 or 3) using (b.Goal("interact", "take_" + id, at + Vector3.up * .3f, 2.2f)) await b.Until(() => b.Two.Num(id) is not (0 or 3), 20f); }
            Again: string first = I == 1 ? Straps : Pin; if (c.Two.Num(first) == 2 - I) first = first == Straps ? Pin : Straps; /* his friend has taken that one */ await Fetch(c, first, first == Straps ? AtStraps : AtPin); if (Alone) { string other = first == Straps ? Pin : Straps; await Fetch(c, other, other == Straps ? AtStraps : AtPin); }
            bool up = c.Me.y > 2.5f; using (c.Goal("goto", "two_corridor", up ? F(4f, -25.5f) : G0(12f, -25.5f), 1.2f)) await c.Until(() => InCorridor(I) >= 0, 60f); await Press(c); await BotTo(c, up ? EndUp : EndDown, 1.4f); await Press(c); await BotTo(c, up ? MeetUp : MeetDown, 1.5f);
            // at the stairs, and he stays there; what he has put down on the way he goes and fetches again
            while (Mine(c, Straps) || Mine(c, Pin)) { var meet = c.Me.y > 2.5f ? MeetUp : MeetDown; if (!c.Near(meet, 3f) && c.Me.y > -1.5f) await BotTo(c, meet, 1.5f); await c.Frame(); } goto Again;
        }

        static float third = -1f;
        /// <summary>Both stand at the stairs, four hands full. In the corridor behind them the light goes on. Forty seconds. Off. On again.</summary>
        static async Awaitable ThirdHand(StoryContext c)
        {
            // the forty seconds began when the first of them stood here: he had something to look at while he waited
            third = Mathf.Max(.01f, c.S.BeatTime - (c.Loading || c.S.BeatTime < 20f ? 0f : 24f)); bool up = c.Me.y > 2.5f; float t0 = c.S.BeatTime; c.OnLeave(() => third = -1f); if (Auto) c.Beside(b => BotTo(b, B(-29.4f, .4f), 2f)); var way = up ? EndUp : EndDown; bool said = false, off = false, on = false;
            while (true)
            {
                float t = c.S.BeatTime - third; if (!off && t > CrossLight.Seconds) { off = true; Sound(c, "light_switch_far", way + Vector3.up, .7f); } if (!on && t > CrossLight.Again) { on = true; Sound(c, "light_switch_far", way + Vector3.up, .7f); c.Glance(way + Vector3.up * 1.4f, .3f, 1.4f); } if (!said && t > CrossLight.Again + 6f) { said = true; Say(c, Behind); }
                if (c.Decides && (t > CrossLight.Again + 11f || c.S.BeatTime - t0 > 6f && Below(0) && Below(1))) Num(c, M, 1); await c.Frame();
            }
            bool Below(int who) => !Plays(who) || At(who) is { } p && p.y < -3f;
        }
    }
}
