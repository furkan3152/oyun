using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // c4.08 and c4.22: he is out, he is home, and it has all been on television. Afterwards he lies on the floor of a shop and hears a table being laid.
    public sealed partial class Ch4b
    {
        /// <summary>The set in the middle of the wall that goes on. The others have been dead since two o'clock.</summary>
        const int Lit = 5; static readonly string[] sets = { "tv_1", "tv_2", "tv_3", "tv_4", "tv_5", "tv_6", "tv_7", "tv_8", "tv_9", "tv_10", "tv_11", "tv_12" };
        static Vector3 Tv(int i) => Off("volt_tvwall", (i % 4 - 1.5f) * 1.585f, 1.1f, 2.47f - i / 4 * .845f); static Vector3 BeforeTheSet => Off("volt_tvwall", (Lit % 4 - 1.5f) * 1.585f, -1.25f);
        static void DeadWall(int but = -1) { for (int i = 0; i < sets.Length; i++) if (i != but) { G.World?.ShowCamera(sets[i], null); G.World?.SetScreen(sets[i], null); } }
        static Awaitable White(StoryContext c, float alpha, float seconds) => G.UI != null ? G.UI.Fade(alpha, seconds, c.Token, Color.white) : c.Wait(seconds);

        // ---- c4.08
        static void CreditsSetup(StoryContext c) { Night(c, "shutter_panel", 41000, MusicState.Dread); c.PanelsAre(NightPanels.A); c.ConsoleFuseIsOut(); c.Dial(0f, true); G.Enemies?.CalmAll(); }
        static void CreditsEnd(StoryContext c) { G.UI?.Fake("ending", 0f); DeadWall(); c.StripMotor(); }

        static async Awaitable Credits(StoryContext c)
        {
            Vector3 steel = StoryContext.Up("main_doors", 1.35f) - StoryContext.At("main_doors").Forward * .5f; c.Objective("c4_08_ui_01", "shutter_panel");
            c.Beside(async b => { await b.Until(() => b.Near("main_doors", 3.6f) || b.Near("shutter_panel", 2.4f)); await Quiet(b); b.Timeline((.2f, () => b.Sfx("shutter_rattle", steel, .9f)), (.75f, () => b.Sfx("shutter_rattle", steel, 1f, .92f)), (1.5f, () => b.Sfx("shutter_rattle", steel, .7f, .85f))); b.Anim("cry_on"); await b.Say("c4_08_danny_01"); });
            await c.MotorUp(c.Speedrun ? 60f : 104f); c.Done(); c.Hush();

            using (c.Freeze("home"))
            {
                // The steel goes on by itself. What comes in under it is not a street lamp.
                var up = G.World?.Shutter(NightWork.FrontDoor); float from = up?.Dial.Turns ?? ShutterDial.Slack; c.Sfx("shutter_up", steel, .6f); c.Beside(async b => { for (float t = 0f; t < 3f; t += b.Dt) { b.Dial(Mathf.Lerp(from, ShutterDial.Full, t / 3f), false); await b.Frame(); } b.Dial(ShutterDial.Full, false); });
                if (!c.Speedrun) { c.Music(MusicState.EndingWarm, 3f); c.Light(LightPreset.FakeMorning, 2.6f); await c.Wait(1.8f); await c.MomMaySpeak(); } await White(c, 1f, .9f);
                // Behind the picture he is somewhere else already. Whoever touches the mouse sees the edge of it.
                await c.Cutscene(async b => { await Morning(b); await AtHome(b); await b.Fade(1f, .8f); }, () => { c.StripMotor(); InFrontOfIt(c); G.UI?.Fake("ending", c.Speedrun ? 6f : 90f); }, letterbox: false);
                c.Shot(Tv(Lit) - StoryContext.At("volt_tvwall").Forward * .86f, Tv(Lit), 0f, 50f, false); c.Music(MusicState.Credits, .8f); await c.Fade(0f, .5f); float t0 = c.Now; bool Key() => GameInput.Down(GameAction.Skip) || GameInput.Down(GameAction.Pause) || c.Speedrun && (GameInput.Down(GameAction.Interact) || GameInput.Down(GameAction.Run) || GameInput.Move.magnitude > .4f);
                using (c.Goal("wait", "credits")) await c.Until(() => G.UI == null || G.UI.FakeNoticed || c.Now - t0 > .5f && Key() || c.Now - t0 > (c.Speedrun ? 2f : 89f));
                await NeverLeft(c);
            }
            await OneScreen(c);
        }

        /// <summary>The camera of the first evening, a little too high: whoever holds it is taller than he is.</summary>
        static async Awaitable Morning(StoryContext c)
        {
            var sill = StoryContext.At("main_doors"); if (G.Player == null) return; Vector3 inside = Off("main_doors", 0f, -1.4f); c.Stage(new Stage { View = ViewMode.Third, Light = LightPreset.FakeMorning, Music = MusicState.EndingWarm, Live = false, Flashlight = false, Hud = false, Fade = 0f }); G.Player.Teleport(inside, sill.Yaw);
            c.Shot(Off("main_doors", .7f, -4.9f, 3.35f), Off("main_doors", 0f, 3.2f, 1.1f)); c.LoopAt("amb_outside", sill.Pos + sill.Forward * 6f, .7f, 40f); await White(c, 0f, 1.8f); c.Beside(b => b.Stroll(Off("main_doors", 0f, 3.4f), 1.05f)); await c.Wait(3.6f); await White(c, 1f, 1.1f);
        }
        /// <summary>His room, and sun in it. The closet is shut. It never shuts.</summary>
        static async Awaitable AtHome(StoryContext c)
        {
            c.EndShot(0f); c.Stage(new Stage { Set = "bedroom", Pos = Bedroom.Chair, Yaw = 180f, View = ViewMode.Webcam, Light = LightPreset.FakeMorning, Music = MusicState.EndingWarm, Live = false, Flashlight = false, Hud = false, Fade = 0f }); Bedroom.Enter(c); if (AssetCatalog.Has<GameObject>("bedroom_closet") && G.World?.Prop("bedroom_closet") is { } leaf && leaf) { var was = leaf.transform.localRotation; leaf.transform.localRotation = Quaternion.identity; c.OnLeave(() => { if (leaf) leaf.transform.localRotation = was; }); }
            c.LoopAt("amb_kitchen_far", Bedroom.Hall, .6f, 14f); await White(c, 0f, 1.6f); c.Anim("look_at_camera", .4f); await c.Wait(1.5f); await c.Say("c4_08_mom_01"); await c.Wait(.7f); c.Anim("smile_on", .4f); await c.Say("c4_08_danny_02"); await c.Wait(.5f); await c.Say("c4_08_mom_01"); await c.Wait(2.2f); // the same words, the same breath in front of them
        }

        /// <summary>He stands in front of a television. Nothing else has changed while he was away, except one thing.</summary>
        static void InFrontOfIt(StoryContext c)
        {
            var wall = StoryContext.At("volt_tvwall"); c.EndShot(0f); c.Stage(new Stage { Pos = BeforeTheSet, Yaw = wall.Yaw, View = ViewMode.First, Light = LightPreset.Blackout, Music = MusicState.None, Live = true, Rec = true, Viewers = 1, Fade = 0f }); c.Allow(); c.Viewers(1); if (G.Player != null) { G.Player.Teleport(BeforeTheSet, wall.Yaw); G.Player.Flashlight = false; }
            DeadWall(Lit); if (G.UI?.ScreenTexture("credits") is { } roll) G.World?.SetScreen(sets[Lit], roll);
        }
        static async Awaitable NeverLeft(StoryContext c)
        {
            G.UI?.Fake("ending", 0f); var set = c.S.Point("tv_voice", Tv(Lit), Quaternion.identity); c.Music(MusicState.None, .25f); int hum = c.LoopAt("crt_whine_loop", Tv(Lit), .35f, 7f); if (!c.Speedrun) await c.Wait(.6f); c.EndShot(c.Speedrun ? .8f : 2.8f); await c.Wait(c.Speedrun ? .4f : 1.4f);
            float said = c.S.StartLine("c4_08_ui_11", set); await c.Wait(Mathf.Max(said, 1.6f)); G.World?.SetScreen(sets[Lit], null); c.Sfx("crt_off", Tv(Lit), .7f); G.Audio?.StopLoop(hum, .2f); await c.Wait(c.Speedrun ? .3f : 1.7f); await c.Say("c4_08_danny_03");
        }
        /// <summary>Live. Somebody has been at the panel, has drawn out what he does not like, rolled it up and tied it with yellow thread. And he has tidied up.</summary>
        static async Awaitable OneScreen(StoryContext c)
        {
            var w = G.World; Vector3 at = Tv(Lit); w?.AddCamera("cam_panel", Off("shutter_panel", .55f, -1.05f, 1.95f), StoryContext.Up("shutter_panel", .85f) + StoryContext.At("shutter_panel").Forward * .5f, 58f); w?.AddCamera("cam_hook", Off("info_hook", .35f, -.95f, 1.85f), G.Things?.Def("winding_handle")?.Pos ?? StoryContext.Up("info_hook", 1.1f) + StoryContext.At("info_hook").Forward * .6f, 40f);
            if (w != null && !w.Prop("motor_coil")) c.Spawn(AssetCatalog.Has<GameObject>("wire_coil") ? "wire_coil" : "cable_coil", Off("shutter_panel", .1f, .2f, .02f), StoryContext.At("shutter_panel").Yaw, "motor_coil", true); await c.Wait(c.Speedrun ? .2f : 1.6f); c.Sfx("crt_on", at, .7f); w?.ShowCamera(sets[Lit], "cam_panel");
            using (c.Goal("look", null, at, 12f)) { var m = new HoldMeter(c.Speedrun ? .5f : 2.2f, 1f); await c.Until(() => m.Tick(c.Looking(at, 18f) && In(c, "volthouse"), c.Dt), 9f); } if (!In(c, "volthouse")) { c.Question("c4_08_chat_01", 6f); return; }
            c.Sfx("vhs_button", at, .4f); w?.ShowCamera(sets[Lit], "cam_hook"); await c.Wait(c.Speedrun ? .3f : 1.5f); await c.Say("c4_08_danny_04"); c.Question("c4_08_chat_01", 6f); await c.Wait(c.Speedrun ? .2f : 3.5f); // it comes when her voice has faded: she never writes over herself
        }

        // ---- c4.22
        static void PlatesSetup(StoryContext c) { Night(c, "volt_center", 1, MusicState.None, LightPreset.Blackout); c.HasWith("walkie"); if (c.Loading) { c.Dial(0f, true); DeadWall(); } }
        static void PlatesEnd(StoryContext c) { if (G.Player != null) G.Player.ForceCrouch = false; G.World?.Despawn("walkie_floor"); }

        /// <summary>He stays where he is. In the other room somebody lays a table, one plate after the other, and has time.</summary>
        static async Awaitable Plates(StoryContext c)
        {
            var me = G.Player; bool Left() => !In(c, "volthouse"); bool Site() => c.Near("ew_site", 3.2f) || In(c, "ew_street ew_court ew_salon ew_portrait ew_pets ew_travel ew_end ew_rear"); bool floor = me != null && !Left() && !c.Speedrun; Vector3 lies = c.Me, beside = c.Me;
            if (floor) { var side = Quaternion.Euler(0f, me.Transform.eulerAngles.y, 0f); beside = c.Me + side * new Vector3(.24f, .03f, .86f); me.ForceCrouch = true; me.Flashlight = false; c.OnLeave(() => { if (G.Player != null) G.Player.ForceCrouch = false; }); c.Sfx("cloth_move", c.Me + Vector3.up * .4f, .5f); string model = G.Things?.Def("walkie")?.Type ?? "walkie"; if (AssetCatalog.Has<GameObject>(model)) c.Spawn(model, beside, side.eulerAngles.y + 35f, "walkie_floor");
                // what there is to see is a thing that listens, with one small lamp, on the floor before him
                const string led = "walkie_led"; G.World?.AddLamp(led, beside + Vector3.up * .13f + side * new Vector3(-.03f, 0f, -.05f), Vector3.down, new Color(1f, .42f, .16f), .018f, 1.3f); c.OnLeave(() => G.World?.RemoveLamp(led)); c.Beside(async b => { await b.Wait(5f); if (floor) G.Player?.LookAt(beside, 1.6f); await b.Until(() => !floor); G.World?.RemoveLamp(led); }); }
            var radio = c.S.Point("radio", beside, Quaternion.identity); c.Loop("walkie_bubbles", radio, .3f, 7f);
            c.Beside(async b => { if (floor) { await b.Until(() => Flat(b.Me, lies) > .8f); floor = false; me.ForceCrouch = false; b.Sfx("item_pick", beside, .5f); G.World?.Despawn("walkie_floor"); } while (true) { radio.position = b.Me + Vector3.up * 1.05f; await b.Frame(); } }); // he does not leave it lying there

            bool asked = false, talked = false; using var hello = c.Spot("walkie_hello", beside + Vector3.up * .1f, "c4_22_danny_04", _ => c.Beside(async b => { b.Sfx("switch_click", radio.position, .6f); await Quiet(b, 4f); asked = true; await b.Say("c4_22_danny_04"); b.Sfx("switch_click", radio.position, .4f); }), 0f, 2.4f); hello.Point = () => floor ? beside + Vector3.up * .1f : c.InFront(); hello.When = () => floor || !Left() && c.Near(beside, 3f);
            c.Beside(async b => { await b.Wait(16f); if (Left()) return; await Quiet(b, 20f); await b.Say("c4_22_danny_01"); await b.Wait(2.4f); await b.Say("c4_22_danny_02"); talked = true; });
            using (c.Goal("wait", "plates")) { if (!c.Speedrun) { await c.Until(() => talked || Left(), 60f); await c.Wait(3f); } await Laid(c, radio, Left, Site, () => asked); }
            if (c.Diff != Difficulty.Lost) HowDoesHe(c); await c.Wait(c.Speedrun ? .3f : 2.6f);
        }
        static async Awaitable Laid(StoryContext c, Transform radio, System.Func<bool> left, System.Func<bool> site, System.Func<bool> asked)
        {
            float every = c.Speedrun ? .9f : 3.1f, counts = 0f; bool answered = false;
            for (int i = 1; i <= 8; i++)
            {
                if (i == 8 && left()) await c.Until(site, 50f); c.Sfx("plate_set", radio.position, .5f, .97f + i % 3 * .02f); if (i == 1) { c.Caption("c4_22_cap_01", radio.position, 4f); if (G.Player is { IsCrouching: true }) G.Player.LookAt(radio.position, .9f); }
                if (i == 6 && !c.S.Speaking) counts = c.SayOver("c4_22_danny_03"); float pause = counts > 0f && i is 6 or 7 ? Mathf.Clamp(counts * (i == 6 ? .3f : .5f), .8f, 2.6f) : every; if (site()) pause = Mathf.Min(pause, .7f); await c.Wait(pause);
                if (asked() && !answered) { answered = true; await c.Wait(3.4f); } // somebody listens, with a plate in his hand. Then he goes on
            }
            // for whoever is here again: one too many, and he takes it back
            if (c.NG) { c.Sfx("plate_set", radio.position, .5f); await c.Wait(2.6f); c.Sfx("porcelain_set", radio.position, .4f, 1.06f); await c.Wait(1.2f); }
            await c.Wait(c.Speedrun ? .3f : 1.9f); bool before = asked(); Sound(c, "chair_pull", "mannequin_scrape", radio.position, .4f, .8f); c.Caption("c4_22_cap_02", radio.position, 3f); if (await c.Until(() => asked() && !before, c.Speedrun ? .3f : 1.5f)) { await c.Wait(5f); return; } // the chair stops, half way
            Sound(c, "chair_pull", "mannequin_scrape", radio.position, .3f, .72f); await c.Until(() => asked() && !before, c.Speedrun ? .5f : 5f); if (asked() && !before) await c.Wait(3f);
        }
        /// <summary>Light, phone, front door, home: done, or of no use. He puts a line through all of it and writes one under it.</summary>
        static void HowDoesHe(StoryContext c)
        {
            var l = new List<ListLine>(); var words = StoryContext.T("c2_02_ui_01").Split('\n'); for (int i = 0; i < words.Length; i++) { if (i == 2 && c.Get("list_engine", false)) l.Add(new ListLine(StoryContext.T("c2_04_ui_02"), true, true)); l.Add(new ListLine(words[i], true)); } l.Add(new ListLine(StoryContext.T("c4_22_ui_01"))); G.UI?.PhoneList(l); c.Sfx("phone_type", null, .5f);
        }
    }
}
