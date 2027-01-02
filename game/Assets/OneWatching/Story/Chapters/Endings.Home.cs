using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    /// <summary>Supper (c1.07b). After the call the main doors work: whoever pushes twice really goes home, gets as far as his desk, and comes back for something he forgot. It counts for nothing, and he has eaten nothing.</summary>
    static class SupperScene
    {
        /// <summary>He is back at the doors when c1.07 begins again.</summary>
        public const string Back = "supper_back"; const string Doors = "c1.07_dinners_ready";
        public static Beat Beat => new() { Id = Beats.Supper, Setup = Home, Run = Run };

        static void Home(StoryContext c)
        {
            if (!c.Loading) G.UI?.Fade(1f, 0f, c.Token); else if (G.Game != null) G.Game.HoldBlack = true; c.S.ForgetObjective(); c.Set("mom_called", true); G.Game?.SaveCheckpoint(Doors); // whoever stops here goes on at the doors, behind the call
            c.Stage(new Stage { Set = "bedroom", Pos = Bedroom.Door, Yaw = 180f, View = ViewMode.Webcam, Light = LightPreset.Open, Music = MusicState.None, Live = false, Flashlight = false, Hud = false }); c.Allow(false, false, false, false, false, false); Bedroom.Enter(c, sit: false); Bedroom.Closet(Bedroom.Pushed); G.Player?.Teleport(Bedroom.Door, 180f); c.LoopAt("amb_kitchen_far", Bedroom.Hall, 0.7f, 14f); Bedroom.DoorLight(1f); c.OnLeave(() => Bedroom.DoorLight(0f));
        }
        static async Awaitable Run(StoryContext c)
        {
            Vector3 table = Bedroom.Hall + Vector3.up * 0.8f, desk = Bedroom.Chair + Vector3.forward * -0.2f; async Awaitable If(string line) { if (StoryContext.Has(line)) await c.Say(line); }
            // whoever has seen enough of it walks to the door, and he is a man who has something to do: what has not been said by then is not said
            bool goes = false; async Awaitable Talk(string line) { if (!goes) await c.Say(line); } async Awaitable Plate(float pause) { if (goes) return; await c.Until(() => goes, pause); if (!goes) c.Sfx("plate_set", table); }
            using (c.Freeze("home"))
            {
                await c.Fade(1f, 0f); c.Sfx("bus_door"); await c.Wait(2.2f); c.Sfx("door_house"); await c.Fade(0f, 1.5f); await c.Wait(0.5f); await c.Say("e1_danny_01"); await c.MomMaySpeak(); await c.Say("e1_mom_01"); await Walk(c, Bedroom.Door, desk, 2.4f); c.Anim("look_at_camera");
                using var goal = c.Goal("wait", "supper"); var asks = c.BesideUntil(async b => { for (float held = 0f; held < 0.7f; held = GameInput.Move.sqrMagnitude > 0.1f ? held + b.Dt : 0f) await b.Frame(); goes = true; }); await Talk("e1_danny_02");
                // one hears her lay the table. He does not take the bag off
                if (!goes) c.Caption("cap_plates", table, 4f); await Plate(0.1f); await Talk("e1_mom_03"); await Talk("e1_danny_03"); await Plate(0.6f); await Talk("e1_mom_04"); await Talk("e1_danny_04"); await Plate(0.5f); await Talk("e1_mom_05");
                if (c.NG) { await Plate(0.9f); await Talk("e1_danny_07"); await Talk("e1_mom_07"); }
                await c.Until(() => goes, 2f); asks.Dispose(); await c.Say("e1_danny_06"); await c.Say("e1_mom_06"); c.Beside(b => Walk(b, desk, Bedroom.Hall, 3.2f)); await c.Wait(1.4f); await If("c1_07_danny_10"); await c.Wait(1.4f); G.Player?.Teleport(Bedroom.Hall + Vector3.forward * 3f, 0f); c.Sfx("door_house");
                // the picture stays on the empty room. One plate is taken up, and put down again
                await c.Wait(3.6f); c.Sfx("plate_set", table, 0.6f); await c.Wait(1.8f); c.Sfx("plate_set", table, 0.7f); await c.Wait(1.6f); await c.Fade(1f, 0.05f);
            }
            c.Set(Back, true); c.Set("door_pushes", 0); c.Next = Doors;
        }
        static async Awaitable Walk(StoryContext c, Vector3 from, Vector3 to, float seconds)
        {
            var body = G.Player?.Transform; if (!body) return; c.Anim("walk"); Vector3 d = to - from; d.y = 0f; Quaternion was = body.rotation, face = Quaternion.LookRotation(d); float step = 0.2f; for (float t = 0; t < seconds; t += c.Dt) { if (!body) return; if ((step -= c.Dt) < 0f) { step = 0.52f; c.Sfx("foot_carpet", body.position, 0.25f); } body.SetPositionAndRotation(Vector3.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t / seconds)), Quaternion.Slerp(was, face, t * 3f)); await c.Frame(); } c.Anim("idle", 0.3f);
        }
        /// <summary>The way home. Never mentioned, always there. Before the call he stands in the evening sun for a second and turns round; after it the first push gets a sentence and the second one goes home.</summary>
        public static void MainDoors(StoryContext c)
        {
            var push = new PushTwice(c.Get("door_pushes", 0)); var door = G.World?.Door("d_main"); var sill = StoryContext.At("main_doors"); Vector3 at = StoryContext.Up("main_doors", 1.1f) + sill.Forward * 0.6f; bool near = false, sun = false; bool propped = c.NG && door != null; if (propped) door.MoveTo(0.55f, 0f); // somebody propped them open for you
            bool Called() => c.S.Beat.Prefix == "c1.07" && c.Get("mom_called", false); void Leave() => c.Jump(Beats.Supper);
            void Give(float seconds) { if (door == null || propped) return; door.MoveTo(0.14f, 0.35f); c.Timeline((seconds, () => door.MoveTo(0f, 0.8f))); }
            c.Spot("main_doors", at, "c1_07_ui_05", _ =>
            {
                if (!Called()) { c.Sfx("door_push_bar", at); G.Player?.PlayAnim("push_door"); Give(2.2f); return; }
                int n = push.Push(c.Now); if (n == 0) return; c.Set("door_pushes", push.Count); c.Sfx("door_push_bar", at); G.Player?.PlayAnim("push_door"); if (n >= 2) { Leave(); return; }
                near = true; Give(0.9f); if (!c.S.Speaking) c.SayOver("c1_07_danny_06");
            }, 0.35f, once: false);
            // propped open doors are doors: whoever walks out after the call has gone home
            bool Out(StoryContext b) { var d = b.Me - sill.Pos; return Vector3.Dot(d, sill.Forward) > 1.4f && Mathf.Abs(Vector3.Dot(d, Vector3.Cross(Vector3.up, sill.Forward))) < 3f; }
            c.Beside(async b => { while (true) { await b.Until(() => !sun && Out(b)); if (Called()) { Leave(); return; } sun = true; using (b.Freeze("sun", play: true)) { await b.Wait(1.1f); await b.Stroll(sill.Pos - sill.Forward * 1.2f); } sun = false; } });
            c.Beside(async b => { while (true) { await b.Until(() => near && !b.Near(at, 7f)); near = false; if (Called() && b.First("doors_left")) b.TrySay("c1_07_danny_07"); } });
        }
        /// <summary>Eight minutes to nine, half the shops dark, somebody holds a grille up with one arm.</summary>
        public static async Awaitable ForgetSomething(StoryContext c)
        {
            c.Set(Back, false); await c.Fade(1f, 0f); foreach (var shop in new[] { "volthouse", "toy_kingdom", "bellamys" }) if (G.Layout != null && G.Layout.Rooms.ContainsKey(shop)) { string s = shop; G.World?.SetPower(s, LightLayer.Main, 0.12f, 0f); c.OnLeave(() => G.World?.SetPower(s, LightLayer.Main, 1f, 0f)); }
            var a = StoryContext.At("spawn_main"); Vector3 side = Vector3.Cross(Vector3.up, a.Forward); var guard = c.Person("guard", "guard_door", a.Pos + a.Forward * 3.4f + side * 1.6f, a.Yaw + 180f); guard?.LookAt(G.Player?.Transform); await c.Fade(0f, 1.6f); await c.Wait(0.5f);
            if (StoryContext.Has("c1_07_crowd_01")) { guard?.Talk(true); await c.Say("c1_07_crowd_01"); guard?.Talk(false); if (StoryContext.Has("c1_07_danny_09")) await c.Say("c1_07_danny_09"); }
            guard?.LookAt(null); guard?.MoveTo(a.Pos + a.Forward * 11f + side * 3f, 1.3f); c.Beside(async b => { await b.Until(() => guard?.Transform == null || !guard.Moving || !b.Near(guard.Transform.position, 14f), 14f); G.Enemies?.Despawn("guard_door"); });
        }
    }
}
