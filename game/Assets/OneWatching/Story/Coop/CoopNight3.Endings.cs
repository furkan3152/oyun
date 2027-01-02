using System;
using UnityEngine;
namespace OneWatching
{
    // co3.07. None, One, Two. Only what hands have done has decided it. Each machine plays it for itself; where the friend would answer and there is nobody, nobody answers.
    public sealed partial class CoopNight3
    {
        static Beat EndNone() => new() { Id = "end.co_none", Step = "c5.07", Setup = EndSetup, Run = None7, End = EndOver }; static Beat EndOne() => new() { Id = "end.co_one", Step = "c5.07", Setup = EndSetup, Run = One7, End = EndOver }; static Beat EndTwo() => new() { Id = "end.co_two", Step = "c5.07", Setup = EndSetup, Run = Two7, End = EndOver };
        static void EndSetup(StoryContext c)
        {
            c.Stage(new Stage { At = "main_doors", View = ViewMode.First, Light = LightPreset.Blackout, Music = MusicState.None, Rec = false, Live = true, Flashlight = false, Hud = true, Fade = .4f }); c.Allow(false, false, false, false, false, false); c.Viewers(0); Shown(false); c.OnLeave(() => Shown(true)); if (c.Decides && He is { } he) { he.Lethal = false; he.LookAt(null); }
        }
        static void EndOver(StoryContext c) { HeGoes(); Gone("third_figure"); var door = StoryContext.At("home_entry"); G.Player?.Teleport(door.Pos, door.Yaw); } // the ground outside goes with the scene: nobody falls while the names go by

        /// <summary>Somebody of the two as he sits or stands there. Whoever plays alone has the figure in the clothes of the other one.</summary>
        sealed class Body7
        {
            readonly ICharacter real; readonly IMannequin figure; public Transform At => real?.Transform ? real.Transform : figure?.Transform; public bool Lives => real != null;
            public Body7(StoryContext c, int who, Vector3 at, float yaw) { if (who == I || !Alone) { real = c.Person(who == 0 ? "danny" : "zoe", "third_end_" + who, at, yaw); PairWear.Dress(real?.Transform, who); } else { G.Enemies?.Despawn("third_figure"); figure = G.Enemies?.SpawnMannequin("third_figure", at, yaw, "sit"); if (figure != null) { figure.State = MannequinState.Prop; figure.Lethal = false; } } }
            public void Does(string clip, string pose = null) { if (real != null) real.Play(clip, .3f); else if (pose != null) figure?.SetPose(pose, .4f); } public void Feels(string face) => real?.Expression(face);
            public void Put(Vector3 at, float yaw) { if (figure != null) figure.Teleport(at, yaw); else if (At) At.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f)); } public void Looks(Vector3 at) { if (figure != null) figure.TurnHeadTo(at); }
        }
        /** one's own words. The other one's only where he is there to say them */ static async Awaitable Says(StoryContext c, string id, float after = .4f) { bool mine = id.Contains(I == 0 ? "_danny_" : "_zoe_"); if (mine || !Alone) await c.Say(id, 0f, after); else await c.Wait(3f + after); }
        static Transform Glow(StoryContext c, string name, Vector3 at, Vector3 size, Color colour, Transform parent = null) { var t = Block(c, name, at, size, colour, parent); if (t.TryGetComponent<Renderer>(out var r) && Shader.Find("Universal Render Pipeline/Unlit") is { } plain) { r.material.shader = plain; r.material.SetColor("_BaseColor", colour); } return t; }
        static void Phones(StoryContext c, Vector3 a, Vector3 b, Vector3 eye) { foreach (var p in new[] { a, b }) { var g = Thing(c, "smartphone", p, 0f, "end_phone" + p.x.ToString("0.00")); var q = Quaternion.LookRotation(p - eye); if (g) g.transform.rotation = q; Glow(c, "end_screen", p - (p - eye).normalized * .012f, new Vector3(.06f, .11f, .002f), new Color(.55f, .62f, .66f)).rotation = q; } }
        static int Left7(StoryContext c) { int n = c.Two.Num(LastHour.Left); if (n == 0) n = c.Get(LastHour.Left, 0); return n == 0 ? 1 - Outer(c) : n - 1; }

        // ---- Two
        static async Awaitable Two7(StoryContext c)
        {
            using var hold = c.Freeze("ending"); Kit.Loose(c); Kit.Unseen(c); G.Player?.Teleport(OutThere, 180f); Outside(c, 40); front05.ChainDown(); front05.Open(FrontDoor.Gap, 0f); var steel = G.World?.Shutter("d_main"); float gap = .49f; steel?.Set(DialAt(gap), false, ShutterDial.Full); int friend = 1 - I;
            if (c.Decides && He is { } he) { he.Appear(new Vector3(LiesIn.x, 0f, -22.8f), 180f, PeekyState.Perform); he.Lethal = false; } int air = c.LoopAt("amb_outside", OutThere + Vector3.up, .5f, 60f); Vector3 mine = OutThere + new Vector3(-.45f, 0f, 0f), his = OutThere + new Vector3(.45f, 0f, 0f); var other = new Body7(c, friend, his, 180f); other.Does("lie_front", "prone"); other.Feels("tears");
            // both on their backs in the rain. He lets the steel down, slowly, so that it does not bang
            var eye = new Eye(c).Cut(mine + Vector3.up * .22f, new Vector3(LiesIn.x, .2f, -23.7f), .5f); if (c.Speedrun) { await c.Wait(3f); await c.Fade(1f, 0f); return; } c.Sfx("steel_down_soft", ChainAt + Vector3.up * .3f); for (float t = 0f; t < 5f; t += c.Dt) { steel?.Set(DialAt(Mathf.Lerp(gap, 0f, Mathf.SmoothStep(0f, 1f, t / 5f))), false, ShutterDial.Full); await c.Frame(); } steel?.Set(ShutterDial.Slack, false, ShutterDial.Full); HeGoes(); c.Sfx("breath_out", his + Vector3.up * .2f, .6f); await c.Wait(1.5f);
            c.Beside(b => eye.Glide(b, mine + Vector3.up * .25f, his + Vector3.up * .3f, 2.6f)); await Kit.Press(c, "co3_04_ui_08", Auto ? 4f : 600f); // it is over when somebody gets up
            await c.Fade(1f, 1.2f); await c.Wait(.6f);

            // in the car, grey light, both windows fogged. She drives
            c.Light(LightPreset.FakeMorning, 0f); car05.At.position = CarAt; car05.Stands(false, false); G.Player?.Teleport(car05.Beside(I == 1 ? 0 : 1), 180f); if (other.At) car05.Sit(other.At, friend == 1 ? 0 : 1); other.Does("sit_idle", "sit"); float seat = I == 1 ? -.335f : .335f; Vector3 Head(float up = 1.12f) => car05.Place(seat, -.12f, up); Vector3 FriendsHead() => car05.Place(-seat, -.02f, 1.08f); eye.Cut(Head(), car05.Place(0f, 4f, .9f), 0f, 0f, false); int rain = c.Loop("car_rain_inside_loop", car05.At, .3f, 8f);
            foreach (float x in new[] { -.8f, .8f }) Glow(c, "fog", car05.Place(x, -.1f, 1.12f), new Vector3(.004f, .36f, .8f), new Color(.52f, .55f, .57f)); await c.Fade(0f, 1.6f); await c.Wait(1.2f); if (other.Lives) { if (PairWear.Gloved(I)) { c.Sfx("glove_pull", Head(.7f), .8f); await c.Wait(1.1f); PairWear.GlovesOff(I); await c.Wait(.8f); } if (PairWear.Gloved(1 - I)) { c.Sfx("glove_pull", FriendsHead() + Vector3.down * .4f, .7f); await c.Wait(1.1f); PairWear.GlovesOff(1 - I); await c.Wait(.5f); } foreach (float x in new[] { -.12f, .1f, .24f }) Thing(c, "glove", car05.Place(x, .62f, .86f), x * 300f, "end_glove" + x.ToString("0.00")); } else { c.Sfx("belt_click", FriendsHead() + Vector3.down * .3f, .8f); await c.Wait(2f); }
            // once, on three, for the sound
            await eye.Glide(c, Head(), FriendsHead(), 1.1f); other.Looks(Head()); await Kit.Press(c, "co3_07_ui_01", 14f); if (other.Lives) other.Does("clap"); await c.Wait(.3f); c.Sfx("clap_one", car05.Place(0f, .2f, .95f)); c.Caption("cap_clap_one", car05.Place(0f, .2f, .95f), 2.2f); await c.Wait(3.4f); // no second clap
            Phones(c, car05.Place(-.14f, .6f, .93f), car05.Place(.14f, .6f, .93f), Head()); c.Viewers(Alone ? 0 : 1); c.Sfx("phone_notify", car05.Place(0f, .6f, .9f), .5f); await eye.Glide(c, Head(), car05.Place(0f, .62f, .92f), 1f); await c.Wait(2.6f); c.Sfx("phone_lock", car05.Place(-.14f, .6f, .93f), .7f); c.Viewers(0); await c.Wait(1.8f);
            await eye.Glide(c, Head(), I == 1 ? car05.Place(0f, 4f, 1f) : FriendsHead(), 1f); other.Feels("sad"); if (Alone && I == 0) await Says(c, "co3_07_danny_03", 2.6f); else { await Says(c, "co3_07_zoe_01", .7f); await eye.Glide(c, Head(), FriendsHead(), .8f); other.Feels("smile"); if (Alone) await c.Wait(2f); else await Says(c, "co3_07_danny_01", 1f); }
            c.Sfx("car_start", car05.Place(0f, 1.4f, .7f)); int engine = c.Loop("car_idle_loop", car05.At, .5f, 30f); await c.Wait(1.2f); if (!Alone) await Says(c, "co3_07_zoe_02", .4f); PlanLamps.Set(FrontDoor.High, 1f); car05.Wipe(true); await c.Wait(.8f);
            // in the mirror the front of the mall, and one lit window
            Glow(c, "lit_window", R(-4f, 23.9f) + Vector3.down * 5.6f, new Vector3(1.5f, 1.7f, .05f), new Color(1f, .78f, .42f)); G.Audio?.LoopParam(engine, .8f, 1.2f); eye.Cut(car05.Place(0f, -2.4f, 1.35f), ChainAt + Vector3.up * 4f, 0f, 0f, false); var from = car05.At.position; for (float t = 0f; t < 9f; t += c.Dt) { car05.At.position = from + car05.At.forward * (t * t * .32f); if (eye.T) eye.T.position = car05.Place(0f, -2.4f, 1.35f); await c.Frame(); } G.Audio?.StopLoop(engine, 2f); G.Audio?.StopLoop(rain, 1f); G.Audio?.StopLoop(air, 2f); await c.Fade(1f, 1.6f);
        }

        // ---- One
        static async Awaitable One7(StoryContext c)
        {
            using var hold = c.Freeze("ending"); Kit.Loose(c); Kit.Unseen(c); int left = Left7(c); bool inside = I == left, hand = LastHour.Is(c.Two, LastFacts.Stayed); Outside(c, 40); front05.ChainDown(); front05.Open(FrontDoor.Gap, 0f); var steel = G.World?.Shutter("d_main"); steel?.Set(ShutterDial.Slack, false, ShutterDial.Full); car05.At.position = hand ? CarAt : LotLine; PlanLamps.Set(FrontDoor.High, 1f); foreach (var z in new[] { "entrance" }) c.Power(z, .8f, 1f);
            if (c.Decides) c.Beside(HisEvening); c.Beside(b => Opens7(b, steel, hand)); var place = Thing(c, "cafe_chair", InWindow, 180f, "end_chair"); if (inside) await Stays7(c, hand); else await Drives7(c, left, hand);
        }
        /// <summary>He is glad. He winds it up all alone, without effort, so that there is light. Then he comes and sees to it that the picture is right.</summary>
        static async Awaitable HisEvening(StoryContext c)
        {
            if (He is not { } he) return; he.Appear(Shaft + new Vector3(0f, 0f, .5f), 180f, PeekyState.Perform); he.Lethal = false; he.EyesOn = false; he.SetPose("reach", .4f); await c.Wait(15f); he.SetPose("idle", .5f); await Glides(c, he.Transform, .9f, () => true, new Vector3(1.6f, 0f, -21f), HeInWindow); he.Teleport(HeInWindow, 200f); he.SetPose("reach", .6f); await c.Wait(3f); while (true) { he.SetPose("wave", .5f); await c.Wait(4.6f); he.SetPose("wave_low", .5f); await c.Wait(4.6f); }
        }
        static async Awaitable Opens7(StoryContext c, IShutter steel, bool hand) { float n = 0f; for (float t = 0f; t < 14f; t += c.Dt) { steel?.Set(Mathf.Lerp(ShutterDial.Slack, ShutterDial.Full, t / 14f), false, ShutterDial.Full); if ((n += c.Dt) > .5f) { n = 0f; c.Sfx("mg_ratchet", Shaft + Vector3.up, .5f); } await c.Frame(); } steel?.Set(ShutterDial.Full, false, ShutterDial.Full); if (!hand) return; await c.Wait(46f); c.Sfx("steel_down_soft", ChainAt + Vector3.up * 2f); for (float t = 0f; t < 6f; t += c.Dt) { steel?.Set(Mathf.Lerp(ShutterDial.Full, ShutterDial.Slack, Mathf.SmoothStep(0f, 1f, t / 6f)), false, ShutterDial.Full); await c.Frame(); } }
        static async Awaitable Stays7(StoryContext c, bool hand)
        {
            G.Player?.Teleport(InWindow, 180f); Vector3 head = InWindow + new Vector3(0f, 1.18f, .05f), out7 = car05.Place(0f, 0f, 1f); var eye = new Eye(c).Cut(head, Shaft + Vector3.up * 1.2f, .4f, 0f, false); if (c.Speedrun) { await c.Wait(3f); await c.Fade(1f, 0f); return; } await c.Wait(12f); await eye.Glide(c, head, HeInWindow + Vector3.up * 1.6f, 2.2f); await c.Wait(5f);
            // two fingers under the chin: a little to the left. Like that
            c.Sfx("cloth_move", head, .5f); await eye.Glide(c, head, Vector3.Lerp(out7, HeInWindow + Vector3.up * 1.4f, .3f), .9f); await c.Wait(.5f); await eye.Glide(c, head, out7, 1.6f); c.Sfx("hum_three_notes", HeInWindow + Vector3.up * 1.7f, .7f); c.Caption("cap_hum_three", HeInWindow + Vector3.up * 1.7f, 2.4f); c.Viewers(1); if (!hand) { c.Beside(async b => { var from = car05.At.position; for (float t = 0f; t < 14f; t += b.Dt) { car05.At.position = from + car05.At.forward * (t * t * .12f); await b.Frame(); } }); c.Beside(b => eye.Follow(b, () => car05.Place(0f, 0f, 1f))); } await c.Wait(5f); await Says(c, I == 0 ? "co3_07_danny_03" : "co3_07_zoe_01", 2f); // said once, to nobody
            await c.Wait(hand ? 36f : 9f); await c.Fade(1f, 2.4f);
        }
        static async Awaitable Drives7(StoryContext c, int left, bool hand)
        {
            G.Player?.Teleport(car05.Beside(0), 0f); var friend = new Body7(c, left, InWindow, 180f); friend.Does("sit_idle", "sit"); Vector3 Head() => car05.Place(-.335f, -.12f, 1.14f); Vector3 window = InWindow + new Vector3(0f, 1.2f, 0f); int rain = c.Loop("car_rain_inside_loop", car05.At, .4f, 8f), engine = c.Loop("car_idle_loop", car05.At, .5f, 30f); var eye = new Eye(c).Cut(Head(), window, .4f, 0f, false); car05.Wipe(true); if (c.Speedrun) { await c.Wait(3f); await c.Fade(1f, 0f); return; }
            c.Beside(async b => { await b.Wait(24f); while (true) { friend.Does("wave", "wave"); await b.Wait(5f); } }); await c.Wait(6f);
            if (hand) { for (float t = 0f; t < 60f;) { float was = c.Now; if (await Kit.Press(c, "co3_05_ui_03", Auto ? 6f : 60f - t)) { int horn = c.LoopAt("car_horn_out_loop", car05.Place(0f, 1.4f, .8f), .9f, 60f); await c.Wait(.9f); G.Audio?.StopLoop(horn, .1f); } t += c.Now - was; } await c.Wait(5f); } // he may sound the horn as long as he likes
            else { var from = car05.At.position; c.Beside(async b => { for (float t = 0f; t < 40f; t += b.Dt) { car05.At.position = from + car05.At.forward * Mathf.Min(24f, t * .8f); if (eye.T) { eye.T.position = Head(); eye.T.rotation = Quaternion.Slerp(eye.T.rotation, Quaternion.LookRotation(window - Head()), 1f - Mathf.Exp(-2f * b.Dt)); } await b.Frame(); } }); await c.Wait(24f); }
            // the upload. The first take is true, the second is louder and happier
            c.Sfx("phone_record_on", Head(), .6f); await Says(c, I == 0 ? "co3_07_danny_02" : "co3_07_zoe_03", 1.2f); c.Sfx("phone_record_off", Head(), .6f); await c.Wait(.8f); c.Sfx("phone_message_out", Head(), .7f); c.Caption("co4_03_ui_06", Head() + car05.At.forward, 6f); await c.Wait(4f); await Says(c, I == 0 ? "co4_03_danny_03" : "co4_03_zoe_03", 1.4f); c.Viewers(1); c.Sfx("phone_notify", Head(), .5f); await c.Wait(5.5f); /* it does not go to nought */ G.Audio?.StopLoop(engine, 2f); G.Audio?.StopLoop(rain, 2f); await c.Fade(1f, 2f);
        }

        // ---- None
        static async Awaitable None7(StoryContext c)
        {
            using var hold = c.Freeze("ending"); Kit.Loose(c); Kit.Unseen(c); Outside(c, 0); Deck(c, true, true); SeatTo(0f); c.LoopAt("wind_13m_loop", R(10f, 22f) + Vector3.up, .5f, 40f); G.Player?.Teleport(DeckTop, 180f); Vector3 a = LettersA + new Vector3(-.05f, 0f, .1f), b_ = LettersB + new Vector3(-.35f, 0f, .1f); var danny = new Body7(c, 0, a, 0f); var zoe = new Body7(c, 1, b_, 0f); danny.Does("sit_idle", "sit"); zoe.Does("sit_idle", "sit"); foreach (var (body, at) in new[] { (danny, a), (zoe, b_) }) Seats(body, at);
            var blanket = Block(c, "blanket", (a + b_) * .5f + new Vector3(0f, .52f, .3f), new Vector3(1.05f, .12f, .75f), new Color(.24f, .2f, .3f), shape: PrimitiveType.Cube, turn: Quaternion.Euler(12f, 0f, 0f)); var mid = (a + b_) * .5f + Vector3.up * .75f; var eye = new Eye(c).Cut(mid + new Vector3(-1.2f, .35f, 1.5f), ChairUp + Vector3.up * 1.1f, .5f, 0f, false); if (c.Speedrun) { await c.Wait(3f); await c.Fade(1f, 0f); return; }
            // he looks over once, and lets himself down, hand under hand. The picture stays inside the rail
            if (c.Decides && He is { } he) { he.Appear(ChairUp, 180f, PeekyState.Perform); he.Lethal = false; he.EyesOn = false; he.SetPose("sit", 0f); he.LookAt(G.Player?.Transform); } await c.Wait(3.4f); if (c.Decides) He?.LookAt(null); for (float t = 0f; t < 9f; t += c.Dt) { SeatTo(t / 9f * 7f); if (c.Decides && He is { } h) h.Teleport(SeatAt(t / 9f * 7f), 180f); await c.Frame(); }
            // down there he folds the rope, goes to the car, looks at the key and puts it back
            SeatTo(Winch.Turns); eye.Cut(CarAt + new Vector3(-4.2f, 1.5f, -3.2f), CarAt + new Vector3(2f, 1f, 1.5f), 0f, 0f, false); if (c.Decides && He is { } q) { q.Teleport(ChairDown + new Vector3(-1f, 0f, -.6f), 200f); q.SetPose("idle", .2f); c.Beside(b => Glides(b, q.Transform, 1.5f, () => true, new Vector3(-1f, 0f, -34f), car05.Place(-1.3f, 1.5f))); } c.Beside(b => eye.Follow(b, () => (He?.Transform ? He.Transform.position : CarAt) + Vector3.up * 1.2f)); await c.Wait(12.5f); Vector3 tire = car05.Place(-.85f, 1.45f, .62f); c.Sfx("keys_jingle", tire, .7f); await c.Wait(2.6f); c.Sfx("keys_jingle", tire, .5f);
            await c.Wait(1.4f); if (c.Decides && He is { } w) { await Glides(c, w.Transform, 1.5f, () => true, car05.Place(-1.4f, 2.7f), car05.Place(1.4f, 2.7f), car05.Beside(1)); } else await c.Wait(5f); c.Sfx("car_door_open", car05.Beside(1) + Vector3.up, .8f); await c.Wait(.8f); if (c.Decides && He?.Transform) { He.SetPose("sit", .2f); car05.Sit(He.Transform, 1); } c.Sfx("car_door", car05.Beside(1) + Vector3.up, .8f); await c.Wait(1.6f); c.Sfx("belt_click", car05.Place(.4f, 0f, .8f)); c.Caption("c4_24_cap_02", car05.Place(.4f, 0f, .8f), 2.4f); await c.Wait(2.6f); await c.Fade(1f, 1.4f);
            // there was one place up here. Now there are two
            c.Light(LightPreset.FakeMorning, 0f); foreach (float x in new[] { -.8f, .8f }) Glow(c, "fog", car05.Place(x, -.1f, 1.12f), new Vector3(.004f, .36f, .8f), new Color(.52f, .55f, .57f)); eye = new Eye(c).Cut(mid + new Vector3(-.15f, .5f, 3.1f), mid + new Vector3(0f, .15f, -3f), 0f, 0f, false); await c.Fade(0f, 3f); c.Sfx("bird_first", R(20f, 16f) + Vector3.up * 4f, .7f); c.Caption("cap_birds", R(20f, 16f) + Vector3.up * 4f, 2f); c.Viewers(Alone ? 0 : 1); await c.Wait(3.4f); danny.Feels("sad"); if (Alone) await Says(c, I == 0 ? "co3_07_danny_03" : "co3_07_zoe_01", 3f); else { await Says(c, "co3_07_danny_03", 1f); await Says(c, "co3_07_zoe_04", 2.6f); } c.Beside(b => eye.Glide(b, mid + new Vector3(-.05f, .55f, 2.5f), mid + new Vector3(0f, .15f, -3f), 9f)); await Says(c, "co3_07_danny_04", 5f); await c.Fade(1f, 3f);
        }
        /** they sit on the boards, not on a chair: the hips come down to the floor */ static void Seats(Body7 who, Vector3 at) { if (!who.At) return; if (!who.Lives) { who.Put(at, 0f); return; } who.At.position = at + Vector3.down * .4f; }
    }
}
