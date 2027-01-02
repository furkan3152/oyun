using System;
using UnityEngine;
namespace OneWatching
{
    /// <summary>She comes. Two high beams, much too fast, wipers although it is not raining, a coat over a nightgown. The same car, the same fists, the same words in Morning and in Viral: what is different is he.</summary>
    sealed class MotherComes
    {
        readonly StoryContext c; readonly FrontDoor d; public ICharacter Mom { get; private set; } public RoadCar Car { get; private set; } GameObject jack, handle; int wipers = -1;
        public MotherComes(StoryContext c, FrontDoor d) { this.c = c; this.d = d; }
        Vector3 Hers => Mom?.Transform ? Mom.Transform.position : d.P(0.2f, 0.7f); public Vector3 Head { get { var h = Kit.Bone(Mom?.Transform, HumanBodyBones.Head); return h ? h.position + Vector3.up * 0.07f : Hers + Vector3.up * 1.55f; } }

        // from the road round the lamp post, and then straight at the doors
        Vector3 Road => d.P(26f, 46f); Vector3[] Swing => new[] { d.P(-2f, 44f), d.P(-4.4f, 30.5f) } /* over the gap in the kerb, clear of the lamp post in the middle of the lot */; Vector3 Nose => d.P(0.6f, -4.5f) - d.Car;
        void Stands(Vector3 at, float yaw) { Mom ??= c.Person("mother", "mom", at, yaw); if (Mom?.Transform) { c.S.Place("mom", Mom.Transform); c.OnLeave(() => c.S.Place("mom", null)); } }
        /// <summary>From the road to the glass. 6 s.</summary>
        public async Awaitable Arrive(StoryContext b)
        {
            Car = new RoadCar(c, "car_mom", Road, Swing[0] - Road, FrontDoor.High); Car.Run("small_car_idle", 0.04f, 0.95f); Car.Wipe(true); if (Car.Real) { Stands(Road, d.Yaw(180f)); Car.Sit(Mom); } b.Caption("cap_car_fast", d.Car, 3.5f); b.Beside(x => Car.Drive(x, d.Car, 3.6f, 0.42f, 1.5f, Swing)); await b.Wait(1.1f); b.Beside(x => FrontDoor.Lamps(x, FrontDoor.High, 0f, 1f, 2.1f)); await b.Wait(1.9f); Kit.Sfx(b, "tires_stop", null, d.Car, 0.8f); await b.Wait(0.7f);
            if (AssetCatalog.Has<AudioClip>("wipers_loop")) { wipers = c.LoopAt("wipers_loop", d.Car + Vector3.up, 0.5f, 26f); b.Caption("cap_wipers", d.Car, 3.5f); } Kit.Sfx(b, "car_door_open", "door_open_metal", Car.Beside(0) + Vector3.up, 0.6f, 1.2f); b.Beside(x => Car.Door(x, true, 0.45f)); // and it is not closed
            Stands(d.P(-0.75f, 7.4f), d.Yaw(180f)); await b.Wait(0.35f); if (Car.Real && Mom?.Transform) { Car.Out(Mom.Transform); Mom.Transform.SetPositionAndRotation(Car.Beside(0), Quaternion.LookRotation(Car.PastDoor - Car.Beside(0))); } using (Steps(b, 0.3f, 0.7f)) await Kit.Walk(b, Mom, 3.4f, "run_panic", null, Car.Real ? new[] { Car.PastDoor, d.P(0.42f, 0.52f) } : new[] { d.P(0.42f, 0.52f) }); /* beside the edge of the leaf, not behind it */
        }
        IDisposable Steps(StoryContext b, float every, float loud) => b.BesideUntil(async x => { while (true) { Kit.Sfx(x, "slippers_asphalt", "foot_shuffle", Hers, loud, 1.15f); await x.Wait(every); } });
        /// <summary>Both fists, and she does not care who hears.</summary>
        public async Awaitable Fists(StoryContext b, string line, int blows, bool tired = false)
        {
            Kit.Act(Mom, "pound_glass", "push_door_locked", 0.15f); float side = Vector3.Dot(Hers - d.P(0f, 0f), d.Right); var say = b.BesideUntil(async x => { await x.Wait(0.35f); await x.Say(line); }); for (int i = 0; i < blows; i++) { Vector3 at = d.P(side + (i % 2 == 0 ? 0.17f : -0.17f), 0.04f, 1.5f); Kit.Sfx(b, "fist_glass", "glass_knuckles", at, tired ? 0.65f : 1f, 0.62f); if (i % 3 == 1) b.Sfx("door_locked_glass", d.Handle, tired ? 0.4f : 0.7f); if (!tired) G.Player?.Shake(0.02f, 0.1f); await b.Wait(i % 4 == 3 ? 0.5f : 0.24f); }
            await b.Until(() => !b.S.Speaking, 6f); say.Dispose(); Mom?.Play("idle_scared", 0.4f);
        }
        /// <summary>She fetches something out of the boot, and on the third blow the handle comes off, chain and all.</summary>
        public async Awaitable Break(StoryContext b, bool warns)
        {
            if (warns) await b.Say("e6_mom_04"); Vector3 tail = Car.Behind, side = Car.Place(-1.45f, -1.4f); if (Mom?.Transform) await Kit.Turn(b, Mom.Transform, Car.Real ? Car.PastDoor : d.Car, 320f); using (Steps(b, 0.28f, 0.6f)) await Kit.Walk(b, Mom, 3.9f, "run_panic", "idle", Car.Real ? new[] { Car.PastDoor, side, tail } : new[] { d.P(-0.9f, 6.9f) }); b.Beside(x => Kit.Turn(x, Mom?.Transform, Car.At.position, 320f));
            Kit.Sfx(b, "car_boot", "locker_open", tail + Vector3.up, 0.6f, 0.8f); b.Beside(x => Car.Back(x, true, 0.6f)); await b.Wait(0.6f); Kit.Act(Mom, "pick_up_low", "idle_scared", 0.2f); await b.Wait(0.5f); Kit.Sfx(b, "jack_out", "prop_drop", tail + Vector3.up * 0.7f, 0.6f, 1.2f); await b.Wait(0.5f);
            var hand = Kit.Bone(Mom?.Transform, HumanBodyBones.RightHand); if (hand) { jack = Kit.Thing(c, "jack_handle", hand.position, 0f, "jack_handle"); Kit.Hang(jack, hand, Vector3.zero, hand.rotation); }
            if (Mom?.Transform) await Kit.Turn(b, Mom.Transform, Car.Real ? side : d.Handle, 320f); using (Steps(b, 0.28f, 0.6f)) await Kit.Walk(b, Mom, 3.6f, "run_panic", null, Car.Real ? new[] { side, Car.PastDoor, d.P(0.16f, 0.72f) } : new[] { d.P(0.16f, 0.72f) }); Mom?.Play("idle", 0.2f); await b.Wait(0.45f);
            for (int i = 1; i <= 3; i++) { Kit.Act(Mom, "swing_down", "push_door_locked", 0.12f); await b.Wait(0.36f); Kit.Sfx(b, "jack_blow_" + i, i == 3 ? "door_slam_metal" : "locker_bump", d.Handle, 1f, i == 3 ? 0.9f : 0.78f + i * 0.05f); b.Sfx("door_locked_glass", d.Handle, 0.8f); G.Player?.Shake(0.05f + 0.02f * i, 0.2f); if (i < 3) await b.Wait(i == 1 ? 0.75f : 1.15f); }
            Off(true); b.Caption("cap_handle", d.Handle, 3f); b.Beside(x => d.ChainFalls(x)); if (jack) { b.Beside(x => Kit.Falls(x, jack, d.P(0f, 0f).y, "prop_drop", 0.7f)); } Mom?.Play("idle", 0.3f); await b.Wait(1f);
        }
        /// <summary>The handle is off the door. In her hand first, later on the ground.</summary>
        public void Off(bool inHand)
        {
            var hand = inHand ? Kit.Bone(Mom?.Transform, HumanBodyBones.LeftHand) : null; if (!handle) handle = Kit.Thing(c, "door_handle_torn", d.Handle, d.Yaw(0f), "handle_torn"); if (!handle) return; if (hand) Kit.Hang(handle, hand, Vector3.zero, hand.rotation); else { handle.transform.SetParent(null, true); handle.transform.SetPositionAndRotation(d.P(-0.75f, 0.62f, 0.03f), Quaternion.Euler(90f, 40f, 0f)); }
        }
        /// <summary>She lets go of it, because she needs both hands.</summary>
        public void Drop(StoryContext b) { if (!handle) { Kit.Sfx(b, "handle_ground", "prop_drop", d.P(-0.4f, 0.6f), 0.8f); return; } b.Beside(async x => { await Kit.Falls(x, handle, d.P(0f, 0f).y, Kit.Sound("handle_ground", "prop_drop"), 0.8f); }); }
        /// <summary>The threshold. One breath long neither of them knows how this goes. Then she has him.</summary>
        public async Awaitable Hug(StoryContext b, Vector3 him, float breath) { await b.Wait(breath); Vector3 to = him - Vector3.ProjectOnPlane(him - Hers, Vector3.up).normalized * 0.34f; using (Steps(b, 0.34f, 0.4f)) await Kit.Walk(b, Mom, to, 2.2f, "walk", null); Mom?.SetPose("hug", 0.35f); b.Anim("hugged", 0.35f); b.Sfx("cloth_move", Hers + Vector3.up * 1.2f, 0.8f); }
        /// <summary>The car goes, with both of them in it.</summary>
        public async Awaitable Leave(StoryContext b) { if (wipers >= 0) G.Audio?.StopLoop(wipers, 0.3f); wipers = -1; if (Car == null) return; Car.Wipe(false); Car.Stands(false, false); Car.Run("small_car_idle", 0.42f, 1.05f); await b.Wait(0.6f); // the doors are in front of her: back first, round, and then the road
            await Car.Drive(b, d.P(-5f, 16f), 2.2f, 0.34f, 1.25f, new[] { d.P(-2.2f, 14f), d.P(-2f, 16.2f) }, backwards: true); await Car.Drive(b, d.P(34f, 52f), 5f, 0.02f, 1.35f, new[] { d.P(8f, 16f), d.P(22f, 28f) }, leaves: true); }
        /// <summary>For a scene that is entered in the middle: she is here, the car stands there.</summary>
        public void Here(Vector3 at, float yaw) { if (Car == null) { Car = new RoadCar(c, "car_mom", d.Car, Nose, FrontDoor.High); Car.Stands(true, true); Car.Wipe(true); Car.Run("small_car_idle", 0.42f, 0.95f); PlanLamps.Set(FrontDoor.High, 1f); } Stands(at, yaw); Mom?.Teleport(at, yaw); }
    }
}
