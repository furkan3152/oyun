using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // At midnight these shelves were bare. They still are.
    public sealed partial class Ch4a
    {
        static readonly string[] listeners = { "listener_1", "listener_2", "listener_3" };
        static void ToysSetup(StoryContext c)
        {
            Night(c, "toys_back", 27500, MusicState.Dread); foreach (var r in riders) if (G.Enemies?.Mannequin(r) is { } m && Unseen(m.Transform.position)) G.Enemies.Despawn(r); if (!In(c, "toy_kingdom") || c.Loading) Strew(c);
            // whoever left her behind at midnight meets her once more, at the door he comes through: turned the way he went
            if (!c.SheIsWithHim) { Sit("echo_waits", Off("toys_back", -.55f, -.7f)); Sit("echo_waits_2", Off("svc_g_mid", .9f, -1.3f)); }
            void Sit(string id, Vector3 at) { if (G.World != null && !G.World.Prop(id)) c.Spawn("echo_doll_loose", at, YawTo(at, StoryContext.Pos("toys_door")), id, true); }
        }
        static void ToysEnd(StoryContext c) { foreach (var id in listeners) if (G.Enemies?.Mannequin(id) is { } m) m.State = MannequinState.Prop; G.World?.Despawn("echo_waits"); G.World?.Despawn("echo_waits_2"); if (c.Loading) Window(); }

        // ---- slot 12: what he does about noise decides where they have been put down
        const string Tent = "hide_toy_tent", ShelfOff = "toys_shelf_off"; static readonly string[] aisles = { "aisle_1", "aisle_2", "aisle_3" };
        /// <summary>The way on the floor from stop to stop, round everything that stands there.</summary>
        static List<Vector3> Way(params Vector3[] stops) { var all = new List<Vector3> { stops[0] }; var part = new List<Vector3>(); for (int i = 1; i < stops.Length; i++) { part.Clear(); if (G.World != null && G.World.TryPath(stops[i - 1], stops[i], part)) all.AddRange(part); all.Add(stops[i]); } return all; }
        /// <summary>Metres from that way, on the floor.</summary>
        internal static float Beside(List<Vector3> way, Vector3 p)
        {
            float best = float.MaxValue; for (int i = 1; i < way.Count; i++) { Vector3 a = way[i - 1], d = way[i] - a, q = p - a; d.y = q.y = 0f; float k = d.sqrMagnitude < 1e-6f ? 0f : Mathf.Clamp01(Vector3.Dot(q, d) / d.sqrMagnitude); best = Mathf.Min(best, (q - d * k).sqrMagnitude); } return Mathf.Sqrt(best);
        }
        static void Strew(StoryContext c)
        {
            var h = G.World?.Hazards; if (h == null) return; Vector3 back = StoryContext.Pos("toys_back"), door = StoryContext.Pos("toys_door"); switch (c.Version("12"))
            {
                case "hide+" when G.Layout != null && G.Layout.Has(Tent): { var way = Way(Off(Tent, 0f, 1.1f), door); h.Toys(true, p => Beside(way, p) > .8f); break; } // from the tent to the door somebody has left a path
                case "look-": { var way = Way(back, Off("toys_castle", .6f, -1.4f), Off("toys_counter", -.4f, -3.1f), door); h.Toys(true, p => Beside(way, p) > .85f); Eyes(c, way); break; }
                case "hide-": { var way = Way(back, door); h.Toys(true, p => Beside(way, p) < 1.8f); break; } // all of them where one runs, shoulder to shoulder. Along the walls lies nothing
                default: h.Toys(true); break;
            }
        }
        /// <summary>For somebody who keeps his eyes on the floor: down there it shines back. Old bears with glass eyes, left and right of a way that is clear, in pairs, turned to whoever comes.</summary>
        static void Eyes(StoryContext c, List<Vector3> way)
        {
            float next = 1.4f, gone = 0f; int n = 0; for (int i = 1; i < way.Count; i++)
            {
                Vector3 a = way[i - 1], d = way[i] - a; float len = d.magnitude; if (len < .01f) continue; d /= len; var side = Vector3.Cross(Vector3.up, d); for (; next < gone + len; next += .8f, n++)
                {
                    var on = a + d * (next - gone); var at = on + side * (n % 2 == 0 ? .68f : -.68f); if (G.World == null || !In(at) || !G.World.CanSee(on + Vector3.up * .2f, at + Vector3.up * .2f)) continue; float yaw = YawTo(at, on - d * 1.6f); var turn = Quaternion.Euler(0f, yaw, 0f); c.Spawn(n % 3 == 1 ? "plush_bunny" : "plush_bear", at, yaw, "watches_" + n, true);
                    foreach (float s in new[] { -.033f, .033f }) { var (eye, _) = Kit.Dot(c, "glass eye", .0115f, new Color(.95f, .66f, .3f)); eye.SetPositionAndRotation(at + turn * new Vector3(s, .261f, .058f), turn * Quaternion.Euler(0f, 180f, 0f)); }
                }
                gone += len;
            }
            static bool In(Vector3 p) => G.Layout?.RoomAt(p + Vector3.up * .3f) == "toy_kingdom";
        }
        /// <summary>The clocks in the ceiling still go: aisle 1, 2, 3, for eight seconds each, and for one second two of them burn. Whoever sits in the tent sees it go round, and sees what lies under each of them; and while he sits, one row after another runs down under its lamp.</summary>
        static async Awaitable Aisles(StoryContext c, bool tent)
        {
            var lamps = new ILamp[3]; bool all = true; for (int i = 0; i < 3; i++) all &= (lamps[i] = G.World?.Lamp(aisles[i])) != null; Vector3 floor = StoryContext.Pos("toys_center"); Vector3 Under(int i) { var p = lamps[i]?.Position ?? floor + Vector3.right * (i - 1) * 6f; p.y = floor.y; return p; }
            bool Works(int i) => all && !(i == 0 && c.Get(ShelfOff, false)); int at = 1; if (all) for (int i = 0; i < 3; i++) lamps[i].On = i == at;
            while (true)
            {
                await c.Wait(7f); int next = (at + 1) % 3; if (Works(next)) { lamps[next].On = true; c.Sfx("light_switch_far", lamps[next].Position, .3f); } if (tent && G.Player?.HidingIn == Tent && G.World?.Hazards is { } h) { h.TireToys(Under(next), 6); c.S.Progress(); } await c.Wait(1f); if (all) lamps[at].On = false; at = next;
            }
        }
        /// <summary>For somebody who opens every drawer: behind the counter, on the side of whoever works here, a button for the display. It takes the current from the shelves on the left, and everything on that side of the floor lies down.</summary>
        static void Display(StoryContext c)
        {
            var at = Off("toys_counter", -.5f, 1.125f, .84f); c.Spawn("timer_light", at, StoryContext.At("toys_counter").Yaw, "toys_display", true); if (c.Get(ShelfOff, false)) { Off_(); return; }
            c.Spot("toys_display", at + Vector3.up * .06f, "ui_world_light_button", _ => { c.Set(ShelfOff, true); c.S.Progress(); c.Sfx("switch_click", at, .8f); if (G.World?.Lamp(aisles[0]) is { } l) l.On = false; c.Beside(async b => { await b.Wait(.4f); b.Sfx("power_down", Off("toys_castle", 0f, -2f, 1.5f), .4f); await b.Wait(.5f); Off_(); }); }, 0f, 1.7f);
            void Off_() => G.World?.Hazards?.TireToys(Off("toys_castle", .4f, -3f), c.ByDiff(12, 16, 22));
        }

        /// <summary>The four of the escalator, side by side behind the glass, looking out at whoever has just come through.</summary>
        static readonly float[] windowAt = { -7.3f, -4.3f, 4.2f, 7.7f }; static Vector3 Pane(int i) => Off("toys_door", windowAt[i], 3.6f);
        static void Window() { float yaw = StoryContext.At("toys_door").Yaw + 180f; for (int i = 0; i < riders.Length; i++) { G.Enemies?.Despawn(riders[i]); Figure(riders[i], Pane(i), yaw, i == 2 ? "hand_on_hip" : "stand"); } }

        // ---- c4.03
        static async Awaitable ToyAlarm(StoryContext c)
        {
            c.Objective("c4_03_ui_01", "toys_door", "c4_03_ui_01_hint"); c.SideRoom("svc_g_n"); bool rang = false, inside = false; float rangAt = -99f; int triggered = 0;
            bool Through() => c.Near("esc_bottom", 3.2f) || c.Me.y > StoryContext.Pos("esc_bottom").y + 2f;
            foreach (var id in new[] { "echo_waits", "echo_waits_2" }) { string d = id; var p = G.World?.Prop(d); if (!p) continue; var at = p.transform.position + Vector3.up * .35f; c.Spot(d, at, "c2_04_ui_take", s => c.Beside(TakeHer), 0f, 2f, true, () => !c.SheIsWithHim); }

            // Whoever stands still for the applause is not looked for: they come to where it claps, and there is nobody but him in a coat.
            void Alarm(Vector3 at) { if (c.Now - rangAt > 9f) { rangAt = c.Now; triggered++; Come(c); } if (rang) return; rang = true; c.Beside(async b => { await b.Wait(.7f); await b.Interrupt("c4_03_danny_02"); b.FromHer("c4_03_chat_01", 7f); }); } Ev.ToyAlarm += Alarm; c.OnLeave(() => Ev.ToyAlarm -= Alarm);
            c.Beside(async b => { while (true) { await b.Until(() => rang && b.Now - rangAt > 16f); foreach (var id in listeners) if (G.Enemies?.Mannequin(id) is { State: not MannequinState.Prop } m && !m.SeenNow) m.State = MannequinState.Prop; await b.Wait(1f); } });
            c.Beside(async b => { await b.Until(() => In(b, "toy_kingdom")); inside = true; b.Aside("mind_mom_21"); await Wound(b); });
            c.Beside(async b => { await b.Until(() => inside && b.Room == "concourse_g"); await b.Until(() => { for (int i = 0; i < 4; i++) if (!Unseen(Pane(i))) return false; return true; }, 20f); if (!Unseen(Pane(1)) || !Unseen(Pane(2))) return; Window(); await b.Wait(.5f); b.Sfx("mannequin_scrape", Pane(1), .8f); });

            string version = c.Version("12"); c.Beside(b => Aisles(b, version == "hide+")); if (version == "probe+") Display(c);
            // whoever does not dare simply waits: these are old batteries. And the second time she is in the bag and has seen this floor before
            c.Beside(async b => { var h = G.World?.Hazards; if (h == null) return; await b.Until(() => inside); float quiet = 0f; Vector3 stood = b.Me; while (true) { await b.Wait(.5f); quiet = Flat(b.Me, stood) < 1.2f ? quiet + .5f : 0f; if (quiet == 0f) stood = b.Me; if (quiet < b.ByDiff(18f, 24f, 32f)) continue; if (h.TireToys(b.Me) == 0) return; b.S.Progress(); await b.Wait(4.5f, 7f); } });
            if (c.NG && c.SheIsWithHim) c.Beside(async b => { var h = G.World?.Hazards; while (h != null) { await b.Wait(.12f); if (!In(b, "toy_kingdom") || h.NextToy(b.Me) > .34f + .75f) continue; var bag = b.Me - Vector3.ProjectOnPlane(G.Player?.LookDir ?? Vector3.forward, Vector3.up).normalized * .35f + Vector3.up * 1.1f; b.Sfx("doll_whisper", bag, .5f); b.Caption("cap_toy_whisper", bag, 2f); await b.Wait(2.2f); } });

            foreach (var stop in new[] { "toys_center", "toys_door", "esc_bottom" }) { if (Through()) break; using var g = c.Goal("goto", stop, StoryContext.Pos(stop), 1.8f); string s = stop; await c.Until(() => Through() || c.Near(s, 2.4f) || s != "esc_bottom" && c.Room == "concourse_g"); }
            c.Done(); if (rang) await c.Say("c4_03_danny_03"); await c.Wait(.8f);
        }

        static async Awaitable TakeHer(StoryContext c)
        {
            foreach (var id in new[] { "echo_waits", "echo_waits_2" }) G.World?.Despawn(id); c.Sfx("cloth_move", c.InFront(), .7f); c.TakeHerAlong(); if (G.Things?.Def("echo_doll") != null) G.Things.Give("echo_doll"); await c.Until(() => !c.S.Speaking, 5f); await c.Say("c4_03_danny_04");
        }

        /// <summary>Somebody has just wound up the last one. It runs down in front of his feet, looks up, and claps once.</summary>
        static async Awaitable Wound(StoryContext c)
        {
            c.Beside(async b => { await b.Until(() => b.Looking(Off("toys_center", 0f, 0f, .6f), 40f), 5f); await b.Say("c4_03_danny_01"); });
            var street = StoryContext.Up("toys_door", 2.1f); c.Sfx("toy_wind", Off("toys_center", 1.2f, 2f, .3f), .8f); await c.Wait(1.5f); c.Sfx("lens", street, .9f); await c.Wait(1.2f); var near = c.Me + (StoryContext.Pos("toys_center") - c.Me).normalized * 1.9f + Vector3.up * .15f; c.Sfx("toy_rundown", near, .8f); await c.Wait(1.7f); c.Sfx("clap_one", near, .8f);
        }

        /// <summary>They come for the applause. How many, and how fast, is a question of difficulty; that they come is not.</summary>
        static void Come(StoryContext c)
        {
            int n = c.ByDiff(1, 2, 3); for (int i = 0; i < n; i++)
            {
                var m = G.Enemies?.Mannequin(listeners[i]); if (m == null) { var at = i == 0 ? Off("toys_counter", 1.6f, -1.2f) : i == 1 ? Off("toys_center", 6.6f, 1.8f) : Off("toys_castle", -1.9f, 2.4f); if (!Unseen(at) || Flat(at, c.Me) < 5f) at = StoryContext.Pos("toys_door"); if (!Unseen(at)) continue; m = Figure(listeners[i], at, YawTo(at, c.Me), "reach_low"); } if (m != null) m.State = MannequinState.Stalker;
            }
        }
    }
}
