using System;
using UnityEngine;
namespace OneWatching
{
    /// <summary>The front of the mall at eight minutes past five, for the four endings that happen on one side of it or the other. All places are given as he sees them who stands inside and looks out: side (right is plus), out (outside is plus), up.</summary>
    sealed class FrontDoor
    {
        /** the leaves slide apart; the hands of two people fit between them */ public const float Gap = 1.9f; const string ChainId = "door_chain", TagId = "chain_tag", /** where he may choose to stand in c5.05; not every layout has it */ Pose = "pose_doors";
        readonly StoryContext c; readonly IDoor door; readonly Vector3 zero; public readonly Vector3 Out, Right; public Vector3 In => -Out; bool down;
        FrontDoor(StoryContext c) { this.c = c; var sill = StoryContext.At("main_doors"); door = G.World?.Door("d_main"); Out = Vector3.ProjectOnPlane(sill.Forward, Vector3.up).normalized; if (Out == Vector3.zero) Out = Vector3.back; Right = Vector3.Cross(Vector3.up, Out); zero = sill.Pos + Out * (door != null ? Mathf.Clamp(Vector3.Dot(door.Position - sill.Pos, Out), 0f, 3f) : 1f); }
        public Vector3 P(float side, float outside, float up = 0f) => zero + Right * side + Out * outside + Vector3.up * up;
        /// <summary>Yaw of somebody who looks that way. 0 = out, 180 = in, 90 = to the right along the glass.</summary>
        public float Yaw(float turn) => Quaternion.LookRotation(Out).eulerAngles.y + turn; public Vector3 Handle => P(0.12f, 0.12f, 1.05f);

        // where things are. Danny sits a little to the right of the handles: there the leaf slides past his back
        public Vector3 Seat => P(1.42f, -0.34f); public Vector3 Stand => P(0.25f, -1.15f); /** the eye of whoever has been filming all night */ public Vector3 Lens => P(-0.35f, -4.6f, 2.7f); public Vector3 Car => P(-1.4f, 9.5f);

        /// <summary>As c5.07 leaves it. While playing nothing is touched that is there already.</summary>
        /// <param name="broken">the handle, the chain and the tag are gone: somebody has been here with a jack handle</param>
        public static FrontDoor Set(StoryContext c, bool chain = true, bool plinth = true, bool broken = false)
        {
            var d = new FrontDoor(c); Kit.Floor(c, d.P(0f, 9.2f), new Vector3(26f, 0.4f, 18.2f)); if (G.World?.Shutter("d_main") is { } s) s.Set(ShutterDial.Full, false);
            if (c.Loading) d.door?.Close(0f); c.OnLeave(() => { G.World?.Despawn("handle_torn"); }); d.down = broken || !chain; if (d.down) { G.World?.Despawn(ChainId); G.World?.Despawn(TagId); }
            else { if (AssetCatalog.Has<GameObject>(ChainId)) c.Spawn(ChainId, d.Handle, d.Yaw(0f), ChainId, keep: true); if (AssetCatalog.Has<GameObject>("tag_hold")) c.Spawn("tag_hold", d.Handle + Vector3.down * 0.22f, d.Yaw(180f), TagId, keep: true); }
            if (!c.Loading) return d;
            // loaded straight into the ending: the marks of the last hour have to be here as well
            Ch1.Stars(c);
            if (plinth) { bool named = G.Layout != null && G.Layout.Has(Pose); Vector3 at = named ? StoryContext.Pos(Pose) : d.P(3.1f, -0.75f), front = named ? StoryContext.At(Pose).Forward : d.In; float yaw = Quaternion.LookRotation(front).eulerAngles.y; Kit.Thing(c, "plinth_pose", at, yaw, "plinth_doors", "pedestal_8"); Kit.Thing(c, "name_tag_8", at + front * 0.56f + Vector3.up * 0.3f, yaw, "door_tag_8"); }
            if (!broken) Kit.Thing(c, "blood_hand_on_glass", d.P(0.5f, -0.03f, 1.3f), d.Yaw(180f), "door_red_hand");
            return d;
        }
        public void Push(float metres, float seconds = 0.5f) => door?.OpenBy(metres, seconds);
        public void Open(float metres = Gap, float seconds = 1.7f) { if (door == null) return; door.OpenBy(metres, seconds); } public void Shut(float seconds = 1.2f) => door?.Close(seconds);
        /// <summary>The chain runs through the handles and lies on the ground.</summary>
        public async Awaitable ChainFalls(StoryContext b)
        {
            if (down) return; down = true; b.Sfx(Kit.Sound("chain_run", "keys_jingle"), Handle, 0.9f, 0.62f); await b.Wait(0.35f); ChainDown(); b.Sfx(Kit.Sound("chain_ground", "prop_drop"), P(0.2f, 0.35f), 0.9f, 0.7f); b.Caption("cap_bolt", P(0.2f, 0.35f), 3f);
        }
        /// <summary>At once, for whoever has skipped it.</summary>
        public void ChainDown() { down = true; Lay(ChainId, P(0.25f, 0.38f, 0.02f), new Vector3(90f, 34f, 0f)); Lay(TagId, P(0.62f, 0.5f, 0.01f), new Vector3(90f, 118f, 0f)); static void Lay(string id, Vector3 at, Vector3 turn) { var g = G.World?.Prop(id); if (g) g.transform.SetPositionAndRotation(at, Quaternion.Euler(turn)); } }

        // ---- light. Every one of these lamps belongs to lighting.json; where it does not hand one out nothing is lit here
        public const string High = "car_l car_r", Far = "car_far_l car_far_r";
        /// <summary>From one share of the plan to another. "from" keeps two hands on one switch from jumping.</summary>
        public static async Awaitable Lamps(StoryContext b, string ids, float from, float to, float seconds) { for (float t = 0f; t < seconds; t += b.Dt) { PlanLamps.Set(ids, Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t / seconds))); await b.Frame(); } PlanLamps.Set(ids, to); }

        /// <summary>A car that is only a sound and two lights. It comes too fast or without hurry, stands with its engine on, and goes.</summary>
        public sealed class Engine
        {
            readonly StoryContext c; readonly Transform at; int loop = -1; float volume, pitch; public Transform At => at; public Engine(StoryContext c, Vector3 where) { this.c = c; at = c.S.Point("car", where, Quaternion.identity); }
            public void Run(string want, float volume, float pitch) { this.volume = volume; this.pitch = pitch; if (loop < 0) loop = c.Loop(Kit.Sound(want, "generator_loop"), at, volume, 46f); G.Audio?.LoopParam(loop, volume, pitch); }
            /// <summary>Drives to a point while the engine gets nearer.</summary>
            public async Awaitable Drive(StoryContext b, Vector3 to, float seconds, float loud, float high) { Vector3 from = at.position; float v = volume, p = pitch; for (float t = 0f; t < seconds; t += b.Dt) { float k = t / seconds, e = 1f - (1f - k) * (1f - k); at.position = Vector3.Lerp(from, to, e); G.Audio?.LoopParam(loop, Mathf.Lerp(v, loud, k), Mathf.Lerp(p, high, Mathf.Sin(k * Mathf.PI))); await b.Frame(); } at.position = to; volume = loud; G.Audio?.LoopParam(loop, loud, pitch); }
            public async Awaitable Off(StoryContext b, float seconds) { for (float t = 0f; t < seconds; t += b.Dt) { float k = 1f - t / seconds; G.Audio?.LoopParam(loop, volume * k, pitch * Mathf.Lerp(0.7f, 1f, k)); await b.Frame(); } G.Audio?.StopLoop(loop, 0.05f); loop = -1; }
        }
    }
}
