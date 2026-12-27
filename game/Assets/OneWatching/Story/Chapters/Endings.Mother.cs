using System;
using UnityEngine;
namespace OneWatching
{
    /// <summary>She comes. Two high beams, much too fast, wipers although it is not raining, a coat over a nightgown. The same car, the same fists, the same words in Morning and in Viral: what is different is he.</summary>
    sealed class MotherComes
    {
        readonly StoryContext c; readonly FrontDoor d; public ICharacter Mom { get; private set; } public FrontDoor.Engine Car { get; private set; } GameObject jack, handle; int wipers = -1;
        public MotherComes(StoryContext c, FrontDoor d) { this.c = c; this.d = d; }
        Vector3 Hers => Mom?.Transform ? Mom.Transform.position : d.P(0.2f, 0.7f); public Vector3 Head { get { var h = Kit.Bone(Mom?.Transform, HumanBodyBones.Head); return h ? h.position + Vector3.up * 0.07f : Hers + Vector3.up * 1.55f; } }

        /// <summary>From the road to the glass. 6 s.</summary>
        public async Awaitable Arrive(StoryContext b)
        {
            Car = new FrontDoor.Engine(c, d.P(26f, 46f)); Car.Run("small_car_idle", 0.04f, 0.95f); b.Caption("cap_car_fast", d.Car, 3.5f); b.Beside(x => Car.Drive(x, d.Car, 3.6f, 0.42f, 1.5f)); await b.Wait(1.1f); b.Beside(x => FrontDoor.Lamps(x, FrontDoor.High, 0f, 1f, 2.1f)); await b.Wait(1.9f); Kit.Sfx(b, "tires_stop", null, d.Car, 0.8f); await b.Wait(0.7f);
            if (AssetCatalog.Has<AudioClip>("wipers_loop")) { wipers = c.LoopAt("wipers_loop", d.Car + Vector3.up, 0.5f, 26f); b.Caption("cap_wipers", d.Car, 3.5f); } Kit.Sfx(b, "car_door_open", "door_open_metal", d.Car + Vector3.up, 0.6f, 1.2f); // and it is not closed
            Mom = c.Person("mother", "mom", d.P(-0.75f, 7.4f), d.Yaw(180f)); if (Mom?.Transform) { c.S.Place("mom", Mom.Transform); c.OnLeave(() => c.S.Place("mom", null)); } await b.Wait(0.35f); using (Steps(b, 0.3f, 0.7f)) await Kit.Walk(b, Mom, d.P(0.3f, 0.52f), 3.4f, "run_panic", null);
        }
        IDisposable Steps(StoryContext b, float every, float loud) => b.BesideUntil(async x => { while (true) { Kit.Sfx(x, "slippers_asphalt", "foot_shuffle", Hers, loud, 1.15f); await x.Wait(every); } });
        /// <summary>Both fists, and she does not care who hears.</summary>
        public async Awaitable Fists(StoryContext b, string line, int blows, bool tired = false)
        {
            Kit.Act(Mom, "pound_glass", "push_door_locked", 0.15f); var say = b.BesideUntil(async x => { await x.Wait(0.35f); await x.Say(line); }); for (int i = 0; i < blows; i++) { Vector3 at = d.P(0.3f + (i % 2 == 0 ? 0.17f : -0.17f), 0.04f, 1.5f); Kit.Sfx(b, "fist_glass", "glass_knuckles", at, tired ? 0.65f : 1f, 0.62f); if (i % 3 == 1) b.Sfx("door_locked_glass", d.Handle, tired ? 0.4f : 0.7f); if (!tired) G.Player?.Shake(0.02f, 0.1f); await b.Wait(i % 4 == 3 ? 0.5f : 0.24f); }
            await b.Until(() => !b.S.Speaking, 6f); say.Dispose(); Mom?.Play("idle_scared", 0.4f);
        }
        /// <summary>She fetches something out of the boot, and on the third blow the handle comes off, chain and all.</summary>
        public async Awaitable Break(StoryContext b, bool warns)
        {
            if (warns) await b.Say("e6_mom_04"); if (Mom?.Transform) await Kit.Turn(b, Mom.Transform, d.Car, 320f); using (Steps(b, 0.28f, 0.6f)) await Kit.Walk(b, Mom, d.P(-0.9f, 6.9f), 3.3f, "run_panic"); Kit.Sfx(b, "car_boot", "locker_open", d.P(-1.2f, 11f, 1f), 0.6f, 0.8f); await b.Wait(1.1f); Kit.Sfx(b, "jack_out", "prop_drop", d.P(-1.2f, 11f, 0.7f), 0.6f, 1.2f); await b.Wait(0.5f);
            var hand = Kit.Bone(Mom?.Transform, HumanBodyBones.RightHand); if (hand) { jack = Kit.Thing(c, "jack_handle", hand.position, 0f, "jack_handle"); Kit.Hang(jack, hand, Vector3.zero, hand.rotation); }
            if (Mom?.Transform) await Kit.Turn(b, Mom.Transform, d.Handle, 320f); using (Steps(b, 0.28f, 0.6f)) await Kit.Walk(b, Mom, d.P(0.16f, 0.72f), 3.1f, "run_panic", null); Mom?.Play("idle", 0.2f); await b.Wait(0.45f);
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
        public async Awaitable Leave(StoryContext b) { if (wipers >= 0) G.Audio?.StopLoop(wipers, 0.3f); wipers = -1; Car?.Run("small_car_idle", 0.42f, 1.05f); await b.Wait(0.6f); if (Car != null) await Car.Drive(b, d.P(34f, 52f), 7f, 0.02f, 1.35f); }
        /// <summary>For a scene that is entered in the middle: she is here, the car stands there.</summary>
        public void Here(Vector3 at, float yaw) { if (Car == null) { Car = new FrontDoor.Engine(c, d.Car); Car.Run("small_car_idle", 0.42f, 0.95f); PlanLamps.Set(FrontDoor.High, 1f); } Mom ??= c.Person("mother", "mom", at, yaw); Mom?.Teleport(at, yaw); if (Mom?.Transform) c.S.Place("mom", Mom.Transform); }
    }
}
