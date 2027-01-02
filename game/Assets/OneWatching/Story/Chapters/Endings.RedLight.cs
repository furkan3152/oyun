using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    /// <summary>The Red Light. He told everybody that he was fine. One man did not believe it, eight hours late. Then he is home and safe, and we are still here. It needs nothing and is always possible.</summary>
    public sealed class EndRedLight : Chapter
    {
        public override string Id => "end4"; public override int Order => 11;
        public override IEnumerable<Beat> Beats() { yield return new Beat { Id = Endings.RedLight, Setup = Setup, Run = Run }; }

        static void Setup(StoryContext c)
        {
            c.Stage(new Stage { At = "main_doors", Yaw = 0f, View = ViewMode.Third, Light = LightPreset.Blackout, Music = MusicState.None, Live = true, Rec = true, Flashlight = false, Viewers = 1, Fade = 0.6f }); c.Viewers(1); c.Allow(false, false, false, false, false, false);
        }
        static async Awaitable Run(StoryContext c)
        {
            var d = FrontDoor.Set(c); if (c.Speedrun) { using var brief = c.Freeze("ending"); new Eye(c).Cut(d.Lens, d.P(0.9f, -0.3f, 0.75f)); if (c.Loading) G.Player?.Teleport(d.Stand, d.Yaw(180f)); await c.Wait(3f); await c.Fade(1f, 0f); return; }
            RoadCar truck; using (c.Freeze("ending")) { truck = await TheShoes(c, d); }
            await WeWalk(c, d); truck.Out(G.Player?.Transform); c.Live(false); c.Rec(false); G.UI?.Hud(false); await c.Officers(); await Closet(c);
        }

        // ---- A : the shoes. 1:50
        static async Awaitable<RoadCar> TheShoes(StoryContext c, FrontDoor d)
        {
            var p = G.Player; Kit.Loose(c); if (c.Loading || !c.Near(d.Stand, 6f)) p?.Teleport(d.Stand, d.Yaw(180f)); var eye = new Eye(c).Cut(d.Lens, d.P(0.9f, -0.3f, 0.85f), c.Loading ? 0f : 1.6f); Vector3 shoes = d.Seat + d.In * 0.62f + Vector3.up * 0.06f; var outside = c.LoopAt("amb_outside", d.P(0f, 1.2f, 1.6f), 0.06f, 22f);
            var gary = c.Person("guard", "guard", d.P(-10.5f, 2.3f), d.Yaw(90f)); if (gary != null) gary.Visible = false; var beam = c.S.Point("beam", d.P(-9f, -1.4f, 1.1f), Quaternion.identity); gary?.LookAt(beam); if (gary?.Transform) { c.S.Place("crowd", gary.Transform); c.OnLeave(() => c.S.Place("crowd", null)); }
            var film = Kit.Blinks(c);

            // his phone says one. He sits down as somebody sits down who has nowhere to go
            await c.Wait(1.2f); c.Anim("check_phone", 0.4f); await c.Wait(2.2f); await c.Stroll(d.Seat + d.In * 0.12f, 0.8f); await Kit.Turn(c, p?.Transform, d.Lens, 200f); c.Beside(b => Kit.Slide(b, p?.Transform, d.Seat, d.Yaw(180f), 1.1f)); Kit.Sfx(c, "back_down_glass", "slide_body", d.Seat + Vector3.up, 0.5f); if (Kit.Thing(c, "backpack", d.Seat + d.Right * 0.62f + d.In * 0.12f, d.Yaw(165f), "his_bag")) c.Sfx("backpack", d.Seat + Vector3.up * 0.3f, 0.4f); /* nobody slides down a pane with a bag on his back */ Kit.Act(c, "slide_down_wall", "hide_curl", 1.1f); await c.Wait(1.5f);
            var watch = c.BesideUntil(b => eye.Follow(b, () => d.P(0.8f, -0.25f, 0.8f), 0.8f)); await c.Say("e4_danny_07"); await c.Wait(0.9f); c.Typing(2.6f); await c.Wait(4.1f);
            Vector3 stop = d.P(-5.2f, 12.5f); var way = new[] { d.P(8f, 34f), d.P(-10.4f, 25.5f) }; var truck = new RoadCar(c, "truck", d.P(13f, 36f), way[0] - d.P(13f, 36f), FrontDoor.High); truck.Run("truck_idle", 0.05f, 0.62f); if (truck.Real && gary != null) { gary.Visible = true; gary.LookAt(null); truck.Sit(gary); } var cutter = new Cutter(c, gary); truck.Flash(true); c.Beside(b => truck.Drive(b, stop, 5.4f, 0.34f, 0.74f, way)); c.Caption("cap_truck", stop, 4f); c.Beside(b => FrontDoor.Lamps(b, FrontDoor.High, 0f, 0.55f, 5f)); c.Typing(1.9f); await c.Wait(6.6f);
            await truck.Off(c, 0.7f); PlanLamps.Set(FrontDoor.High, 0f); truck.Flash(false); await c.Wait(0.7f); await truck.Door(c, true, 0.7f); if (truck.Real && gary?.Transform) { truck.Out(gary.Transform); gary.Transform.SetPositionAndRotation(truck.Beside(0), Quaternion.LookRotation(d.In)); gary.Play("idle", 0f); if (cutter.Real) { await c.Wait(0.1f); await cutter.Carry(c, 0f); } await c.Wait(0.4f); } await truck.Door(c, false, 0.35f); Kit.Sfx(c, "truck_door", "door_close_metal", truck.Beside(0) + Vector3.up, 0.55f, 0.8f); await c.Wait(1.4f);

            // boots, and a whistle that knocks against a zipper: the sound of closing time
            if (gary != null) gary.Visible = true; if (!truck.Real && cutter.Real) await cutter.Carry(c, 0f); float Side(Vector3 at) => Vector3.Dot(at - d.P(0f, 0f), d.Right);
            async Awaitable Along(float to, float rest)
            {
                float from = Side(beam.position), len = Mathf.Abs(to - from) / 1.15f; using (Boots(c, gary, d)) { c.Beside(b => Kit.Walk(b, gary, d.P(to - 1.1f, 2.1f), 1.15f, "walk_formal")); for (float t = 0f; t < len; t += c.Dt) { beam.position = d.P(Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t / len)), -1.5f, 1.15f + 0.12f * Mathf.Sin(t * 1.7f)); await c.Frame(); } } await c.Wait(rest);
            }
            if (truck.Real && gary?.Transform)
            {
                // from the truck across the wet lot, and his light is at the glass long before he is
                Vector3 lot = d.P(-2.2f, 6.5f, 0.1f), pane = d.P(-4.6f, -1.5f, 1.15f), front = truck.Place(-1.7f, 3f), by = d.P(-5.7f, 2.1f); beam.position = lot; gary.LookAt(beam); float len = (Vector3.Distance(gary.Transform.position, front) + Vector3.Distance(front, by)) / 1.4f + 0.7f;
                using (Boots(c, gary, d)) { c.Beside(b => Kit.Walk(b, gary, 1.4f, "walk_formal", "idle", front, by)); for (float t = 0f; t < len; t += c.Dt) { beam.position = Vector3.Lerp(lot, pane, Mathf.SmoothStep(0f, 1f, t / len * 1.25f)) + Vector3.up * (0.1f * Mathf.Sin(t * 1.7f)); await c.Frame(); } } await c.Wait(1.1f);
            }
            else await Along(-4.6f, 1.1f);
            await Along(-0.4f, 0.8f);
            // it passes over him, and he holds perfectly still without wanting to
            c.Sfx("danny_breath_hold", d.Seat + Vector3.up * 0.8f, 0.5f); await Along(4.4f, 1.5f); Vector3 b0 = beam.position; for (float t = 0f; t < 2.1f; t += c.Dt) { beam.position = Vector3.Lerp(b0, shoes, Mathf.SmoothStep(0f, 1f, t / 2.1f)); await c.Frame(); } beam.position = shoes; await c.Wait(1.7f); await c.Say("e4_gary_01"); c.Sfx("danny_breath_release", d.Seat + Vector3.up * 0.8f, 0.5f);

            // the chain is not his either
            using (Boots(c, gary, d)) await Kit.Walk(c, gary, d.P(0.05f, 0.95f), 1.05f, "walk_formal"); await Kit.Turn(c, gary?.Transform, d.P(0.1f, -1f)); beam.position = d.Handle; await c.Wait(0.7f); await c.Say("e4_gary_02"); await c.Wait(0.5f); Kit.Act(gary, "cut_chain", cutter.Real ? "idle" : "repair_kneel", 0.4f); if (cutter.Real) c.Beside(b => cutter.Bite(b, d)); await c.Wait(Cutter.Shut); Kit.Sfx(c, "bolt_cutter", "mg_lock", d.Handle, 1f, 0.6f); await c.Wait(0.35f); await d.ChainFalls(c); await c.Wait(0.8f);
            gary?.Play("idle", 0.4f); d.Open(); c.Beside(async b => { for (float t = 0f; t < 3f; t += b.Dt) { G.Audio?.LoopParam(outside, Mathf.Lerp(0.06f, 0.6f, t / 3f), 1f); await b.Frame(); } }); await c.Wait(1.7f); if (AssetCatalog.Has<AudioClip>("birds_first")) c.LoopAt("birds_first", d.P(5f, 14f, 5f), 0.5f, 60f); c.Caption("cap_birds", d.P(5f, 14f, 5f), 3.5f);
            /* the hall behind the lens has its morning too: enough of it comes this far to give the two of them a face */ c.Beside(b => FrontDoor.Lamps(b, "doors_back", 0f, 0.5f, 4f)); await Kit.Walk(c, gary, d.P(0.42f, 0.02f), 0.8f, "walk_formal"); await Kit.Turn(c, gary?.Transform, d.Seat); beam.position = shoes + d.In * 0.5f; await c.Wait(1.1f);

            // two men
            await c.Say("e4_danny_08"); await c.Say("e4_gary_03", 0f, 0.9f); bool met = c.Get("gary_saw_him", false); await c.Say(met ? "e4_gary_17" : "e4_gary_04"); await c.Say("e4_danny_09"); await c.Say("e4_gary_05", 0f, 1.1f); await c.Say("e4_gary_06", 0f, 1.3f); await c.Say("e4_danny_10", 0f, 0.9f);
            gary?.SetPose("offer_hand", 0.7f); await c.Wait(0.9f); await c.Say("e4_gary_18"); await c.Wait(2.6f); Kit.Act(c, "give_left_hand", "crouch_idle", 0.7f); c.Sfx("cloth_move", d.Seat + Vector3.up * 0.8f, 0.6f); await c.Wait(0.8f); Kit.Act(c, "pulled_up", "idle_casual", 0.9f); c.Beside(async b => { await b.Wait(1.2f); if (G.World?.Prop("his_bag")) { G.World.Despawn("his_bag"); b.Sfx("backpack", d.Seat + Vector3.up, 0.5f); } }); c.Beside(b => Kit.Slide(b, p?.Transform, d.Seat + d.In * 0.3f, null, 0.9f)); await c.Wait(1.3f); gary?.Play("idle", 0.6f); await Kit.Turn(c, p?.Transform, gary?.Transform ? gary.Transform.position : d.P(0f, 0f));
            await c.Say("e4_gary_07"); await c.Say("e4_danny_11"); await c.Say("e4_gary_08", 0f, 0.8f); await c.Say("e4_gary_09", 0f, 0.7f);
            string yogurt = c.Get("yogurt", ""); if (yogurt == "eaten") { await c.Say("e4_gary_10", 0f, 0.5f); await c.Say("e4_danny_12"); await c.Say("e4_gary_11"); } else if (yogurt == "seen") { await c.Say("e4_gary_12", 0f, 0.4f); await c.Say("e4_danny_13"); }

            // his light goes over the shops once more. While they talk the picture has come nearer: nobody has seen it do that
            await c.Wait(0.8f); if (gary?.Transform) c.Beside(b => Kit.Turn(b, gary.Transform, d.P(-2f, -12f), 70f)); watch.Dispose(); c.Beside(b => eye.Glide(b, d.P(-0.15f, -2.05f, 2.66f), d.P(0.35f, 0.2f, 1.15f), 11f)); Vector3 far = d.P(-5f, -11f, 1.5f), low = d.P(-0.5f, -4.5f, 0f); beam.position = far;
            c.Beside(async b => { for (float t = 0f; t < 5f; t += b.Dt) { beam.position = Vector3.Lerp(far, d.P(5f, -11f, 1.5f), Mathf.SmoothStep(0f, 1f, t / 5f)); await b.Frame(); } Vector3 a = beam.position; for (float t = 0f; t < 2.4f; t += b.Dt) { beam.position = Vector3.Lerp(a, low, Mathf.SmoothStep(0f, 1f, t / 2.4f)); await b.Frame(); } });
            await c.Wait(2.2f); await c.Say("e4_gary_13", 0f, 0.6f); await c.Say("e4_danny_14", 0f, 1.2f); await c.Say("e4_gary_14", 0f, 1.6f);

            // nobody locks it
            Vector3 sill = d.P(-0.35f, 1.6f), seat = truck.Real ? truck.Beside(0) : d.P(-6.4f, 11.5f); beam.position = d.P(-3f, 7f); c.Beside(b => Kit.Walk(b, gary, sill, 0.95f, "walk_formal")); await c.Wait(1.2f); await c.Stroll(d.P(0.12f, -0.55f), 0.9f); await c.Say("e4_danny_15", 0f, 0.7f); await c.Say("e4_gary_15", 0f, 0.6f); await Kit.Turn(c, gary?.Transform, d.P(0f, -12f), 120f); await c.Say("e4_gary_16"); await c.Wait(0.3f);
            c.Beside(async b => { using (Boots(b, gary, d)) await Kit.Walk(b, gary, 1.35f, "walk_formal", "idle", truck.Real ? new[] { truck.Place(-1.7f, 3f), seat } : new[] { seat }); await truck.Door(b, true, 0.6f); if (truck.Real) { await b.Wait(0.3f); cutter.Away(); truck.Sit(gary); await b.Wait(0.25f); } else if (gary != null) { cutter.Away(); gary.Visible = false; } await truck.Door(b, false, 0.35f); Kit.Sfx(b, "truck_door", "door_close_metal", seat + Vector3.up, 0.4f, 0.8f); await b.Wait(1.2f); truck.Run("truck_idle", 0.22f, 0.62f); PlanLamps.Set(FrontDoor.High, 0.55f); });
            await c.Stroll(d.P(-0.1f, 0.34f), 0.85f); await c.Wait(0.5f); await Kit.Turn(c, p?.Transform, eye.At, 130f); c.Anim("look_at_camera", 0.5f); c.Beside(b => FrontDoor.Lamps(b, "doors_back", 0.5f, 0.9f, 1f)); await c.Wait(1.1f); await c.Say("c5_07_danny_04"); await c.Wait(1f); 
            // in front of its lamps to the other side, and he gets in
            if (truck.Real) { await c.Stroll(truck.Place(0.2f, 3.7f), 1.3f); await c.Stroll(truck.Place(1.7f, 2.7f), 1.3f); await c.Stroll(truck.Beside(1), 1.2f); await c.Wait(0.5f); if (truck.Sit(p?.Transform, 1)) c.Anim("sit_idle", 0f); await c.Wait(0.4f); } else await c.Stroll(seat + d.Right * 1.4f, 1.3f);
            Kit.Sfx(c, "truck_door", "door_close_metal", truck.Beside(1) + Vector3.up, 0.4f, 0.84f); film.Dispose(); await c.Wait(1.6f); return truck;
        }
        /// <summary>His boots, for as long as he walks.</summary>
        static IDisposable Boots(StoryContext c, ICharacter who, FrontDoor d) => c.BesideUntil(async b => { b.Caption("cap_zipper", who?.Transform ? who.Transform.position : d.P(0f, 2f), 3.5f); while (true) { await b.Wait(0.3f); var at = who?.Transform ? who.Transform.position : d.P(0f, 2f); Kit.Sfx(b, "boot_wet_asphalt", "foot_concrete", at, 0.5f, 0.86f); await b.Wait(0.3f); Kit.Sfx(b, "whistle_zipper", "keys_jingle", at + Vector3.up * 1.3f, 0.14f, 1.25f); } });

        /// <summary>The long cutter. He carries it in his left hand, the blades ahead and low; for one bite he takes it in both.</summary>
        sealed class Cutter
        {
            /** seconds from the first movement until it is through */ public const float Shut = 0.9f; const float Wide = 14f; static readonly Vector3 jaw = new(0f, 0.017f, 0.31f), grip = new(0.052f, 0.017f, -0.25f);
            readonly Transform t, man, home; readonly Limb left, right; readonly Hinge[] arm = new Hinge[2]; readonly Transform[] part = new Transform[2]; readonly Vector3[] hold = new Vector3[2]; readonly float[] way = { -1f, 1f };
            public bool Real => t && left.Ok && right.Ok && part[0] && part[1];
            public Cutter(StoryContext c, ICharacter who)
            {
                man = who?.Transform; var g = man ? Kit.Thing(c, "bolt_cutter", man.position, 0f, "gary_cutter") : null; if (!g) { left = right = new Limb(null, false, null, false); return; }
                t = g.transform; home = t.parent; var rack = Kit.Rack(c); var asset = DeathStage.Asset("Guard"); left = rack.Add(man, false, asset); right = rack.Add(man, true, asset); left.Lag = right.Lag = 0.03f;
                foreach (var name in new[] { "arm_l", "arm_r" })
                {
                    var x = Hinge.Part(t, name); var r = x ? x.GetComponentInChildren<Renderer>() : null; if (!r) continue; int k = t.InverseTransformPoint(r.bounds.center).x > 0f ? 1 : 0; // the side it lies on, whatever its name says
                    part[k] = x; arm[k] = new Hinge(t, name, Vector3.up); hold[k] = x.InverseTransformPoint(t.TransformPoint(new Vector3(way[k] * grip.x, grip.y, grip.z)));
                }
                g.SetActive(false);
            }
            public void Away() { if (t) t.gameObject.SetActive(false); }
            (Vector3 at, Quaternion turn) InHand() { var f = left.Frame; Vector3 fingers = f * Vector3.forward, back = f * Vector3.up, ahead = Vector3.ProjectOnPlane(man.forward, fingers); var q = Quaternion.LookRotation((ahead.sqrMagnitude > 0.01f ? ahead.normalized : Vector3.down) * 0.82f + fingers * 0.57f, back); return (left.Hand.position + fingers * 0.085f - back * 0.032f - q * grip, q); }
            /// <summary>Into the left hand, wherever that is just now, and it stays there.</summary>
            public async Awaitable Carry(StoryContext c, float seconds)
            {
                if (!Real || !man) return; t.gameObject.SetActive(true); left.Let(); right.Let(); t.SetParent(home, true); Vector3 a = t.position; var q = t.rotation;
                for (float s = 0f; s < seconds; s += c.Dt) { if (!t || !man) return; var (at, turn) = InHand(); float k = Mathf.SmoothStep(0f, 1f, s / seconds); t.SetPositionAndRotation(Vector3.Lerp(a, at, k), Quaternion.Slerp(q, turn, k)); await c.Frame(); }
                if (!t || !man) return; var (to, last) = InHand(); t.SetPositionAndRotation(to, last); t.SetParent(left.Hand, true);
            }
            /// <summary>He sets it on the chain, leans in, and it is through.</summary>
            public async Awaitable Bite(StoryContext c, FrontDoor d)
            {
                t.SetParent(home, true); Vector3 a = t.position, side = Vector3.Cross(Vector3.up, d.In); var q = t.rotation; var set = Quaternion.LookRotation(d.In, Vector3.up); Vector3 fingers = (d.In * 0.75f + Vector3.down * 0.65f).normalized;
                for (float s = 0f; s < 1.4f; s += c.Dt)
                {
                    if (!t || !man) return; float k = Mathf.SmoothStep(0f, 1f, s / 0.5f), shut = Mathf.InverseLerp(Shut - 0.16f, Shut, s), wide = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.15f, 0.5f, s)) * (1f - shut * shut);
                    t.SetPositionAndRotation(Vector3.Lerp(a, d.Handle - set * jaw + Vector3.down * (0.03f * shut), k), Quaternion.Slerp(q, set, k));
                    for (int i = 0; i < 2; i++) { arm[i].To(-way[i] * Wide * wide); if (i == 1 && s < 0.12f) continue; Vector3 at = part[i].TransformPoint(hold[i]), side1 = side * way[i]; (i == 0 ? left : right).At(at - fingers * 0.085f + side1 * 0.03f, fingers, side1 + Vector3.up * 0.3f, 0.8f); }
                    await c.Frame();
                }
                arm[0].To(0f); arm[1].To(0f); await Carry(c, 0.6f);
            }
        }

        /// <summary>The player has control, and nobody says so. A heavy, hollow step, half a beat late, from us. It works because Gary was kind and left it open.</summary>
        static async Awaitable WeWalk(StoryContext c, FrontDoor d)
        {
            using var hold = c.Freeze("ending"); Vector3 from = d.P(-0.15f, -2.05f, 2.66f), to = d.P(-0.5f, 4f, 2.4f); var t = c.Shot(from, d.P(-2.4f, 10f, 1.2f), 0.9f); var eye = new FixedEye(t, 48f, 22f, 34f); var step = new HeavySteps(); using var g = c.Goal("wait", "forward"); int trod = 0; bool leans = false, told = false; Vector3 dir = Vector3.ProjectOnPlane(to - from, Vector3.up).normalized; c.OnLeave(() => { if (told) G.UI?.Prompt(null); });
            while (trod < 3)
            {
                await c.Frame(); eye.Tick(c.Dt, 0.7f); Vector2 way = GameInput.Move; bool forward = way.y > 0.25f || Kit.Bot && step.Waited > 2.5f, aside = !forward && way.sqrMagnitude > 0.12f && step.Waited > 0.8f; /* he pushes, only the wrong way: he is told at once that it is his weight */ if (step.Tick(forward, c.Dt)) { trod++; c.Sfx("peeky_step", t.position + Vector3.down * 2.5f, 0.95f, 0.8f); G.Player?.Shake(0.05f, 0.18f); }
                // Whoever only waits feels that there are legs under him: the weight shifts, once. Then the picture says it.
                if (trod == 0 && !step.Moving && !leans && (aside || step.Waited > 4f)) { leans = true; c.Sfx("peeky_breath", t.position + Vector3.down * 2f, 0.6f, 0.8f); G.Player?.Shake(0.09f, 0.5f); } if (trod == 0 && !step.Moving && !told && (aside && leans && step.Waited > 2.5f || step.Waited > 8f) && !Kit.Bot) { told = true; G.UI?.Prompt(StoryContext.T("e4_ui_03")); } if (told && step.Moving) { told = false; G.UI?.Prompt(null); }
                float bow = Mathf.Sin(Mathf.Clamp01(step.Way % HeavySteps.Length / HeavySteps.Length) * Mathf.PI); t.position = from + dir * step.Way + Vector3.down * (0.06f * bow + 0.12f * Mathf.InverseLerp(0.8f, 2f, step.Way)); // the top of the door is not much higher than we are
            }
            await c.Fade(1f, 0f);
        }

        // ---- C : the closet. 2:20, some nights later. Nobody bleeds any more
        static readonly Vector3 o = new(200f, 0f, 0f); static readonly Vector3 roomMin = o + new Vector3(-2.05f, 0f, -0.42f), roomMax = o + new Vector3(2.1f, 2.5f, 3.72f);
        static async Awaitable Closet(StoryContext c)
        {
            var p = G.Player; var ui = G.UI; await c.Fade(1f, 0f); using var hold = c.Freeze("ending");
            G.World?.LightAs("end.4_home"); c.Stage(new Stage { Set = "bedroom", Pos = Bedroom.Hall + Vector3.back * 0.4f, Yaw = 180f, View = ViewMode.Webcam, Light = LightPreset.Open, Music = MusicState.None, Live = false, Flashlight = false, Hud = false }); c.S.SetLive(false); ui?.Hud(false); Bedroom.Enter(c, sit: false, camera: false); p?.Teleport(Bedroom.Hall + Vector3.back * 0.4f, 180f); foreach (var l in new[] { "bedroom_string", "bedroom_lamp" }) if (G.World?.Lamp(l) is { } lamp) { lamp.On = l == "bedroom_lamp"; c.OnLeave(() => lamp.On = true); }
            /* his bag stands on the floor, not on his back while he lies there, and not on the bed */ var home = G.World?.Prop("bedroom_backpack"); if (!home) home = Kit.Thing(c, "backpack", o, 0f, "bedroom_backpack"); if (home) { home.SetActive(true); home.transform.SetPositionAndRotation(o + new Vector3(-0.6f, 0f, 1.2f), Quaternion.Euler(0f, 200f, 0f)); }
            Taped(c); Boxes(c); using var page = Analytics(c); Kit.Loose(c);

            // where we stand: between hangers, behind a louvre door
            Vector3 at = o + new Vector3(2.03f, 1.46f, 2.98f), clock = o + new Vector3(0f, 0.93f, 0f), bed = o + new Vector3(-1.02f, 0f, 2.3f); var t = c.Shot(at, o + new Vector3(-1.25f, 1.12f, 2.42f), 0f, 62f, false); var eye = new FixedEye(t, 47f, 16f, 20f) { Bot = clock }; var door = new Slats(c, at, clock); foreach (var id in new[] { "bedroom_closet", "bedroom_closet_frame", "bedroom_hanger" }) if (G.World?.Prop(id) is { } near && near) { near.SetActive(false); c.OnLeave(() => { if (near) near.SetActive(true); }); } // we stand in it: what it looks like from inside is Slats and Hanger
            Hanger(c, at); var dot = Kit.Dot(c, "red_dot", 0.02f, new Color(1f, 0.07f, 0.05f)); dot.at.gameObject.SetActive(false); bool dots = false, onHim = false; float bright = 1f; Vector3 lag = t.forward; int film = c.S.FilmPresses;
            int fan = c.LoopAt("amb_pc_fan", Bedroom.Lens, 0.3f, 7f), pipe = c.LoopAt(Kit.Sound("water_pipe_loop", "amb_home_kitchen"), o + new Vector3(2.6f, 1.6f, 4.4f), 0.32f, 12f), house = c.LoopAt("amb_house_night", Bedroom.Hall + Vector3.up, 0.45f, 16f); float quiet = 0f, away = 9f; Vector3 Face() => p?.Transform ? HeadOf(p) : bed + Vector3.up * 1.2f;

            // the eye, the red dot half a second behind it, and the room that holds its breath. Runs until the door is shut
            c.Beside(async b =>
            {
                while (true)
                {
                    eye.Tick(b.Dt, 0.75f); lag = Vector3.Slerp(lag, t.forward, 1f - Mathf.Exp(-b.Dt * 3.4f)).normalized;
                    if (dots && dot.at)
                    {
                        float far = RoomBox.Reach(t.position, lag, roomMin, roomMax); Vector3 face = Face(), chest = face + Vector3.down * 0.34f; if (RoomBox.Ball(t.position, lag, face, 0.12f) is { } h) far = Mathf.Min(far, h); else if (RoomBox.Ball(t.position, lag, chest, 0.2f) is { } h2) far = Mathf.Min(far, h2);
                        onHim = Vector3.Angle(t.forward, face - t.position) < LettingGo.HalfAngle; bright = Mathf.MoveTowards(bright, onHim ? 3.2f : 1.1f, b.Dt * 2.4f); dot.at.SetPositionAndRotation(t.position + lag * Mathf.Max(0.3f, far - 0.015f), Quaternion.LookRotation(lag)); dot.at.localScale = Vector3.one * (0.55f + far * 0.17f); if (dot.look) dot.look.SetColor("_BaseColor", new Color(1f, 0.07f, 0.05f) * bright);
                    }
                    // the house comes back one sound after another
                    away = onHim ? 0f : away + b.Dt; quiet = Mathf.MoveTowards(quiet, onHim ? 1f : 0f, b.Dt * (onHim ? 2.2f : 0.7f)); float Back(float after) => onHim ? 1f - quiet : Mathf.Clamp01((away - after) * 1.3f);
                    G.Audio?.LoopParam(fan, 0.3f * Back(0.4f), 1f); G.Audio?.LoopParam(pipe, 0.32f * Back(1.5f), 1f); G.Audio?.LoopParam(house, 0.45f * Back(2.6f), 1f); await b.Frame();
                }
            });
            bool Film() => c.S.FilmPresses != film; using var button = TouchOffers.Also(GameAction.Film); c.Beside(async b => { bool was = false; while (true) { if (onHim && dots && !was) { b.Sfx("lens_focus", t.position + t.forward * 0.1f, 0.55f); b.Sfx("danny_breath_hold", Face(), 0.35f); } else if (!onHim && was) b.Sfx("danny_breath_release", Face(), 0.3f); was = onHim && dots; await b.Wait(0.2f); } });

            // brushing his teeth, for nobody
            await c.Wait(1.1f); await c.Fade(0f, 1.6f); await c.Wait(1.8f); c.S.Place("danny", c.S.Point("bathroom", Bedroom.Hall + new Vector3(1.6f, 1.5f, 0.8f), Quaternion.identity)); await c.Say("e4_danny_01"); c.S.Place("danny", null); await c.Wait(2f);
            p?.Teleport(Bedroom.Door + Vector3.forward * 0.3f, 180f); var leaf = Leaf(c); await leaf(c, 82f, 0.9f); await Barefoot(c, Bedroom.Door + new Vector3(-0.1f, 0f, -0.75f)); c.Beside(b => leaf(b, 0f, 1f)); await Barefoot(c, o + new Vector3(-0.72f, 0f, 2.3f)); await Kit.Turn(c, p?.Transform, at, 220f); c.Anim("sit_idle", 0.7f); c.Beside(b => Kit.Slide(b, p?.Transform, bed, 90f, 0.7f)); Kit.Sfx(c, "sit_bed", "cloth_move", bed + Vector3.up * 0.5f, 0.6f, 0.8f); await c.Wait(1.6f);
            await c.Say("e4_mom_07", 0f, 0.35f); await c.Say("e4_danny_22", 0f, 0.8f); Vector3 mat = Bedroom.Door + Vector3.forward * 0.5f; c.Caption("cap_steps_back", mat, 6f); await Slippers(c, mat, mat + new Vector3(1.7f, 0f, 0.7f), 3); await c.Wait(2.7f); await Slippers(c, mat + new Vector3(1.7f, 0f, 0.7f), mat, 3); Bedroom.DoorLight(0.5f); await c.Wait(2.4f);

            // the red light is where we look
            dots = true; if (dot.at) dot.at.gameObject.SetActive(true); lag = t.forward; c.Sfx("cam_beep", t.position + t.forward * 0.1f, 0.12f, 0.8f); await c.Wait(2.1f); await c.Say(c.NG ? "e4_danny_06" : "e4_danny_02", 0f, 0.5f); await c.Say("e4_mom_01", 0f, 0.7f);
            var rule = new LettingGo(); bool late = false, down = false; var talk = c.BesideUntil(async b =>
            {
                // the first time it lies on his face he knows where it comes from. Whoever never looks at him is not found
                await b.Until(() => onHim, 6f); if (onHim) { await b.Wait(0.7f); await b.Say("e4_danny_03", 0f, 0.5f); b.Sfx("lens", t.position + t.forward * 0.1f, 0.6f, 0.9f); await b.Wait(1.2f); }
                await b.Say("e4_mom_02", 0f, 0.4f); await b.Say("e4_danny_16", 0f, 0.3f); await b.Say("e4_mom_03", 0f, 1.6f); await b.Say("e4_mom_04", 0f, 0.8f); Kit.Sfx(b, "lie_down", "cloth_move", bed + Vector3.up * 0.6f, 0.6f); Kit.Act(b, "lie_side_wall", "lie_front", 0.9f); await Kit.Slide(b, p?.Transform, o + new Vector3(-1.42f, 0.5f, 2.42f), 0f, 1.2f); down = true;
                await b.Wait(3.2f); await b.Say("e4_danny_18", 0f, 1f); await b.Say("e4_mom_05", 0f, 0.8f); await b.Say("e4_danny_19", 0f, 5f); await b.Say("e4_danny_20", 0f, 0.5f); await b.Say("e4_mom_06", 0f, 1.2f); Kit.Sfx(b, "nightgown_down_wall", "slide_body", mat + Vector3.up * 0.5f, 0.35f, 1.2f); Bedroom.DoorLight(0.35f);
            });
            using (c.Goal("look", "clock", clock, 10f)) while (!rule.Done && !Film()) { if (down || Kit.Bot) rule.Tick(onHim, c.Dt); if (rule.TooLong) { late = true; break; } await c.Frame(); }
            // it does not cut anybody short who is just saying something
            if (!Film()) await c.Until(() => !c.S.Speaking || Film(), 6f);

            if (late) { talk.Dispose(); await SheCloses(c, t, door, mat, leaf); return; }
            // our side. Slowly, politely, the way No. 3 does it. There is no hand in the picture, and nobody in the room has got up
            Kit.Sfx(c, "slat_door_move", "door_creak_slow", at + Vector3.left * 0.2f, 0.4f); c.Caption("cap_door_from_inside", at + Vector3.left * 0.2f, 3.6f); for (float s = 0f; s < 3.2f; s += c.Dt) { door.Close(s / 3.2f); await c.Frame(); } door.Close(1f); await c.Wait(0.12f); Kit.Sfx(c, "slat_door_click", "door_latch_wood", at + Vector3.left * 0.2f, 0.8f); dots = false; onHim = false; if (dot.at) dot.at.gameObject.SetActive(false); await c.Fade(1f, 0.1f); talk.Dispose();
            await c.Wait(1.2f); c.Sfx("danny_breath_release", at + Vector3.left * 0.6f, 0.9f); await c.Wait(2.3f); await Kit.Notes(c, at + new Vector3(-0.9f, 0f, -0.3f)); await c.Wait(2.8f); await c.Say("e4_danny_04", 0f, 2.6f);
        }
        /// <summary>For whoever cannot stop: the warm line gets wide, slippers cross the carpet, and she stands in front of the slats, looks right at us and sees a closet.</summary>
        static async Awaitable SheCloses(StoryContext c, Transform t, Slats door, Vector3 mat, Func<StoryContext, float, float, Awaitable> leaf)
        {
            Bedroom.DoorLight(1f); var mom = c.Person("mother", "mom", mat, 180f); mom?.Play("idle", 0f); await leaf(c, 84f, 1.4f); Bedroom.DoorLight(1.6f); Vector3 before = t.position + Vector3.left * 0.62f; before.y = 0f; await Slippers(c, mat, before + Vector3.left * 0.5f, 5, mom); if (mom?.Transform) { await Kit.Turn(c, mom.Transform, t.position, 160f); mom.LookAt(t); c.S.Place("mom", mom.Transform); } await c.Wait(1.7f); mom?.Expression("tired");
            await c.Say("e4_slats_mom_01", 0f, 0.6f); await c.Say("e4_danny_21", 0f, 0.7f); mom?.SetPose("close_door", 0.6f); Kit.Sfx(c, "slat_door_move", "door_creak_slow", t.position, 0.35f); c.Caption("cap_closet", t.position, 3f); for (float s = 0f; s < 1.7f; s += c.Dt) { door.Close(s / 1.7f); await c.Frame(); } door.Close(1f); Kit.Sfx(c, "slat_door_click", "door_latch_wood", t.position, 0.8f); await c.Fade(1f, 0.08f);
            // three notes, not four
            await c.Wait(1.6f); Vector3 tune = t.position + new Vector3(-0.9f, 0f, -0.3f); await Kit.Notes(c, tune, 3, loud: 0.6f);
            await c.Wait(1.4f); for (int i = 0; i < 3; i++) { c.Sfx("danny_breath", t.position + Vector3.left * 2.8f, 0.5f); await c.Wait(0.62f); c.Sfx("peeky_breath", t.position + Vector3.back * 0.1f, 0.42f, 0.9f); await c.Wait(2.5f); }
        }

        // ---- the room as it is now
        static Vector3 HeadOf(IPlayer p) { var h = Kit.Bone(p.Transform, HumanBodyBones.Head); return h ? h.position + Vector3.up * 0.06f : p.Transform.position + Vector3.up * 1.2f; }
        /// <summary>Black tape over the webcam, over the power strip, over every small light in the room.</summary>
        static void Taped(StoryContext c)
        {
            var black = new Color(0.012f, 0.012f, 0.014f); void Strip(float x, float y, float z, float w, float h, float d, Vector3 turn) => Kit.Plank(c, "black_tape", o + new Vector3(x, y, z), new Vector3(w, h, d), black, 0.35f).rotation = Quaternion.Euler(turn);
            Strip(0f, 1.18f, 0.03f, 0.062f, 0.024f, 0.002f, new Vector3(0f, 0f, 4f)); Strip(0.006f, 1.176f, 0.032f, 0.05f, 0.024f, 0.002f, new Vector3(0f, 0f, -9f)); Strip(0.7f, 0.775f, -0.06f, 0.05f, 0.002f, 0.024f, new Vector3(0f, 12f, 0f)); Strip(0.58f, 0.774f, 0.5f, 0.06f, 0.002f, 0.024f, new Vector3(0f, 26f, 0f)); Strip(0.27f, 0.83f, -0.012f, 0.034f, 0.022f, 0.002f, new Vector3(0f, 0f, 2f)); Strip(-0.55f, 0.55f, 3.24f, 0.07f, 0.024f, 0.002f, new Vector3(0f, -20f, 3f)); PlanLamps.Set("desk_monitor", 0.25f); PlanLamps.Set("desk_lamp", 0f);
        }
        /// <summary>Two of the nine stand open, and a mug has made it as far as the desk.</summary>
        static void Boxes(StoryContext c)
        {
            Kit.Thing(c, "mug", o + new Vector3(-0.42f, 0.748f, 0.42f), 30f, "closet_mug");
            if (G.World?.Prop("bedroom_boxes") is { } pile && pile && AssetCatalog.Has<GameObject>("box_open"))
            {
                // of the nine of the first evening four stand where they stood, and the cup on them is gone. Three have been carried across, or they would stand between us and the line under his door
                Kit.Cut(c, pile, p => p.x > -0.9f || p.y > -0.03f); var over = Kit.Thing(c, "bedroom_boxes", o + new Vector3(1.38f, 0.72f, 0.625f), 90f, "closet_boxes"); Kit.Cut(c, over, p => p.x < -0.9f);
                Kit.Thing(c, "box_open", o + new Vector3(0.36f, 0.69f, 3.35f), 180f, "closet_box_1"); Kit.Thing(c, "box_open", o + new Vector3(1.25f, 0f, 1.25f), 205f, "closet_box_2"); return;
            }
            for (int i = 0; i < 9; i++)
            {
                int col = i / 3, up = i % 3; Vector3 at = o + (col < 2 ? new Vector3(-0.2f + col * 0.53f + up * 0.015f, up * 0.342f, 3.5f) : new Vector3(1.32f - up * 0.02f, up * 0.342f, 0.55f)); bool open = i is 2 or 5; string id = "bedroom_box_" + i; if (open && AssetCatalog.Has<GameObject>("box_open")) { G.World?.Despawn(id); Kit.Thing(c, "box_open", at, 180f + i * 5f, "closet_box_" + i); }
                else { var g = G.World?.Prop(id); if (!g) g = Kit.Thing(c, "box_carton", at, 180f + (i * 37 % 7 - 3), id); if (g && col == 2) g.transform.position = at; }
            }
        }
        /// <summary>The analytics page. The clock on it is the time of this very run, still counting.</summary>
        static Slate Analytics(StoryContext c)
        {
            var s = new Slate(c, "analytics", 768, 432, new Color(0.055f, 0.06f, 0.075f)); var r = s.Root; Color ink = new(0.9f, 0.92f, 0.96f), dim = new(0.5f, 0.54f, 0.62f); Slate.Box(r, 0, 0, 768, 44, new Color(0.09f, 0.1f, 0.125f)); Slate.Box(r, 20, 14, 16, 16, new Color(0.35f, 0.38f, 0.45f)); for (int i = 0; i < 4; i++) Slate.Box(r, 20, 76 + i * 34, 92 - i * 14, 10, new Color(0.16f, 0.175f, 0.21f));
            var now = StoryContext.T("e4_ui_01").Split('\n'); Slate.Words(r, now[0], 170, 66, 560, 30, dim); Slate.Words(r, now.Length > 1 ? now[1] : "1", 168, 98, 200, 128, ink); var clock = Slate.Words(r, "", 170, 256, 560, 74, ink); Slate.Drawn(r, 170, 352, 560, 60, (p, w, h) => { p.strokeColor = new Color(0.4f, 0.62f, 0.95f); p.lineWidth = 3f; p.BeginPath(); p.MoveTo(new Vector2(0, h - 6)); p.LineTo(new Vector2(w, h - 6)); p.Stroke(); }); // one viewer, for days: the curve is a line
            string line = StoryContext.T("e4_ui_02"); int shown = -1; c.Beside(async b => { while (true) { int sec = Mathf.FloorToInt(G.Game?.RunTime ?? 0f); if (sec != shown) { shown = sec; clock.text = line.Contains("{run_time}") ? line.Replace("{run_time}", $"{sec / 3600}:{sec / 60 % 60:00}:{sec % 60:00}") : $"{sec / 3600}:{sec / 60 % 60:00}:{sec % 60:00}"; } await b.Wait(0.2f); } });
            var g = Kit.Flat(c, "monitor_page", s.Picture, 0.594f, 0.332f, true, Color.white * 0.8f); if (g) g.transform.SetPositionAndRotation(o + new Vector3(0f, 0.981f, -0.0135f), Quaternion.LookRotation(Vector3.back)); return s;
        }
        /// <summary>A wire near our face.</summary>
        static void Hanger(StoryContext c, Vector3 at) { for (int i = 0; i < 2; i++) { var a = at + new Vector3(-0.1f - i * 0.02f, 0.17f, -0.12f + i * 0.3f); Kit.Plank(c, "hanger_wire", a + Vector3.down * 0.035f, new Vector3(0.003f, 0.003f, 0.2f), new Color(0.2f, 0.2f, 0.21f), 0.6f).rotation = Quaternion.Euler(24f + i * 9f, 0f, 0f); Kit.Plank(c, "hanger_wire", a + new Vector3(0f, 0.05f, 0.08f), new Vector3(0.003f, 0.09f, 0.003f), new Color(0.2f, 0.2f, 0.21f), 0.6f); } }
        /// <summary>His door. Returns: to so many degrees in so many seconds.</summary>
        static Func<StoryContext, float, float, Awaitable> Leaf(StoryContext c)
        {
            var g = G.World?.Prop("bedroom_door"); var t = g ? g.transform : null; var shut = t ? t.localRotation : Quaternion.identity; float at = 0f; c.OnLeave(() => { if (t) t.localRotation = shut; });
            return async (b, to, seconds) => { float from = at; b.Sfx(to > from ? "door_creak_slow" : "door_close_wood", Bedroom.Door + Vector3.up, 0.35f); for (float s = 0f; s < seconds; s += b.Dt) { at = Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, s / seconds)); if (t) t.localRotation = shut * Quaternion.Euler(0f, at, 0f); Bedroom.DoorLight(Mathf.Lerp(1f, 1.5f, at / 84f)); await b.Frame(); } at = to; if (t) t.localRotation = shut * Quaternion.Euler(0f, at, 0f); };
        }
        static async Awaitable Barefoot(StoryContext c, Vector3 to) { bool goes = true; c.Beside(async b => { while (goes) { b.Sfx("foot_carpet", b.Me, 0.3f, 1.1f); await b.Wait(0.55f); } }); await c.Stroll(to, 1f); goes = false; }
        static async Awaitable Slippers(StoryContext c, Vector3 from, Vector3 to, int steps, ICharacter who = null)
        {
            var body = who?.Transform; if (body) who.Play("walk", 0.3f); for (int i = 1; i <= steps; i++) { Vector3 at = Vector3.Lerp(from, to, i / (float)steps), was = Vector3.Lerp(from, to, (i - 1) / (float)steps); Kit.Sfx(c, "slippers", "foot_shuffle", at + Vector3.up * 0.05f, 0.5f, 1.05f); for (float s = 0f; s < 0.62f; s += c.Dt) { if (body) body.SetPositionAndRotation(Vector3.Lerp(was, at, s / 0.62f), Quaternion.RotateTowards(body.rotation, Quaternion.LookRotation(Vector3.ProjectOnPlane(to - from, Vector3.up)), 200f * c.Dt)); await c.Frame(); } } if (body) who.Play("idle", 0.3f);
        }

        /// <summary>The louvre door before our eyes.</summary>
        sealed class Slats
        {
            const int Count = 17; const float Ahead = 0.17f; readonly Transform[] slat = new Transform[Count]; readonly int last;
            public Slats(StoryContext c, Vector3 eye, Vector3 clock)
            {
                float x = eye.x - Ahead, middle = eye.y - 0.02f, y = Mathf.LerpUnclamped(eye.y, clock.y, Ahead / Mathf.Max(0.3f, eye.x - clock.x)), wide = 1.9f, z = o.z + 2.77f; var wood = new Color(0.17f, 0.15f, 0.125f); float low = middle - Count / 2f * Louvre.Pitch; last = Mathf.Clamp(Mathf.FloorToInt((y - low) / Louvre.Pitch), 0, Count - 1);
                for (int i = 0; i < Count; i++) { slat[i] = Kit.Plank(c, "slat", new Vector3(x, low + (i + 0.5f) * Louvre.Pitch, z), new Vector3(Louvre.Depth, 0.007f, wide), wood); } Close(0f);
                foreach (float s in new[] { -1f, 1f }) Kit.Plank(c, "slat_frame", new Vector3(x, middle, z + s * wide * 0.5f), new Vector3(0.035f, Count * Louvre.Pitch + 0.1f, 0.07f), wood);
            }
            /// <param name="k">0 as it stands, 1 shut</param>
            public void Close(float k) { for (int i = 0; i < Count; i++) if (slat[i]) slat[i].rotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(Louvre.Open, Louvre.Shut, Louvre.Slat(i, Count, last, k))); }
        }
    }
}
