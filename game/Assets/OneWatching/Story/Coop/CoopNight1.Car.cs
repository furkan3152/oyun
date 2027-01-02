using UnityEngine;
namespace OneWatching
{
    // co1.01: seventy-five seconds in a small car.
    public sealed partial class CoopNight1
    {
        static readonly Vector3 CarAt = P(-6f, 0f, 40f), BehindCar = P(-6f, 0f, 47f);
        static Beat Car() => new PairBeat { Id = "co1.01_in_the_car", Checkpoint = true, Building = "c1.08", Setup = CarSetup, Steps = new[] { Scene("co1_01_ui_01", InTheCar, done: Wrists) }, End = c => { G.Enemies?.Despawn("car_friend"); } };
        static void CarSetup(StoryContext c, int step)
        {
            Kit.Floor(c, P(0f, 0f, 51f), new Vector3(26f, .4f, 20f)); // the lot has no floor of its own as far out as this
            c.Stage(new Stage { Pos = BehindCar + Vector3.right * (Mine == 0 ? .6f : -.6f), Yaw = 0f, Light = LightPreset.Open, Flashlight = false, Music = MusicState.None, Rec = true, Viewers = 11 }); Wipe(c, "band", "clap"); c.Allow(false, false, false, false, false, false);
        }
        static void Wrists(StoryContext c, CoopState night) { night.Set(WristD, Told(c, 0, "band") == "2" ? 2 : 1); night.Set(WristZ, Told(c, 1, "band") == "1" ? 1 : 2); }

        static async Awaitable InTheCar(StoryContext c)
        {
            // the bodies wait behind the car, where only a mirror could see them; the friend in the next seat is a figure of this scene
            var car = new RoadCar(c, "car_mom", CarAt, Vector3.forward); car.Wipe(true); c.LoopAt("amb_outside", car.Place(0f, 0f, 1.6f), .5f, 50f); if (Kit.Recorded("wipers_loop")) c.LoopAt("wipers_loop", car.Place(0f, .8f, 1f), .35f, 12f);
            bool wheel = Mine == 1; var friend = c.Person(wheel ? "danny" : "zoe", "car_friend", car.Beside(wheel ? 1 : 0), 180f); if (car.Real) car.Sit(friend, wheel ? 1 : 0);
            using var still = c.Freeze("first_car", true); var eye = c.S.Point("first_car_eye", car.Place(wheel ? -.34f : .34f, .1f, 1.12f), car.At.rotation); G.Player?.TakeCamera(eye, 0f); c.OnLeave(() => G.Player?.ReleaseCamera(0f)); using var look = c.BesideUntil(b => Turn(b, eye, car.At.eulerAngles.y));
            using var wait = c.Goal("wait"); c.Beside(async b => { await b.Wait(6f); b.Chat("co1_01_chat_01"); await b.Wait(5f); b.Chat("co1_01_chat_02"); }); await c.Wait(c.Loading ? 1.6f : .8f);
            friend?.Play("wave", .3f); await c.Talk("co1_01_danny_01", "co1_01_zoe_01", "co1_01_zoe_02", "co1_01_zoe_03", "co1_01_danny_02"); await c.Wait(.5f);
            c.Glance(StoryContext.Up("main_doors", 14f), .35f, 3f); await c.Talk("co1_01_zoe_05", "co1_01_danny_04"); await c.Wait(.4f); await c.Talk("co1_01_danny_05", "co1_01_zoe_07", "co1_01_zoe_06");
            await c.Say("co1_01_zoe_08"); await Band(c); await c.Say("co1_01_zoe_09"); await c.Talk("co1_01_danny_06"); await c.Wait(.5f); await c.Say("co1_01_zoe_10");
            c.Sfx("phone_unlock", eye.position, .5f); await c.Talk("co1_01_mom_01", "co1_01_danny_07", "co1_01_mom_02"); c.Sfx("phone_hangup", eye.position, .4f); await c.Wait(.5f); await c.Say("co1_01_danny_03"); await Clap(c, car, friend); await c.Say("co1_01_zoe_04"); await c.Fade(1f, .8f);
        }
        /// <summary>The camera sits in the seat; the head is his own.</summary>
        static async Awaitable Turn(StoryContext c, Transform eye, float ahead) { float yaw = 0f, pitch = 4f; while (eye) { var d = GameInput.LookDelta(Time.unscaledDeltaTime); yaw = Mathf.Clamp(yaw + d.x, -115f, 115f); pitch = Mathf.Clamp(pitch - d.y, -40f, 45f); eye.rotation = Quaternion.Euler(pitch, ahead + yaw, 0f); await c.Frame(); } }
        static async Awaitable Band(StoryContext c)
        {
            int hand = 0; using var thumb = TouchOffers.Also(GameAction.Talk); using (c.Verb("first_band", "co1_01_ui_02", _ => hand = 1, true)) await c.Until(() => hand != 0 || GameInput.Down(GameAction.Talk) && (hand = 2) != 0, 6f);
            if (hand == 0) hand = Mine == 0 ? 1 : 2; Tell(c, "band", hand.ToString()); c.Sfx("switch_click", null, .5f, 1.4f); await c.Wait(.5f);
        }
        /// <summary>Everybody claps when he claps. A moment later somebody in the dark building does it as well, once, and nobody says a word about it.</summary>
        static async Awaitable Clap(StoryContext c, RoadCar car, ICharacter friend)
        {
            bool did = false, his = !Pair; string clap = Kit.Sound("clap_single", "clap_one"); Vector3 lap = car.Place(0f, .5f, 1f); void Mark(float loud) { c.Sfx(clap, lap, loud); }
            using (c.Verb("first_clap", "co1_01_ui_03", _ => { did = true; Tell(c, "clap", "1"); Mark(.9f); }, true)) await c.Until(() => { if (!his && Told(c, 1 - Mine, "clap") != "") { his = true; friend?.Play("clap", .1f); Mark(.8f); } return did && his; }, 3f);
            if (!did) { Tell(c, "clap", "1"); Mark(.9f); } c.Caption("co1_01_cap_01", lap, 1.2f); await c.Wait(1.4f); Vector3 doors = StoryContext.Up("main_doors", 1.4f); if (Kit.Recorded("clap_second")) c.Sfx("clap_second", doors, 1f); else c.Sfx(clap, doors, .28f, .82f); c.Caption("co1_01_cap_01", doors, 1.4f); await c.Wait(1.6f);
        }
    }
}
