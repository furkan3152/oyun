using System;
using UnityEngine;
using OneWatching.PlayerLogic;
namespace OneWatching
{
    // ways that are no floor: ladders, a grille that hangs a metre up, and a hand that leads
    public sealed partial class PlayerController
    {
        readonly ClimbModel climb = new(); readonly DuckModel duck = new(); LadderSpot ladder; float ladderYaw, climbShow, ladderFirst = .3f, ladderOut = .12f; Vector3 ladderFoot; bool ladderDown;
        void BuildWays()
        {
            foreach (var l in G.Layout.Links) if (l.Kind == "ladder") { Offer(new LadderSpot(l, true, this)); Offer(new LadderSpot(l, false, this)); }
            Offer(new HandSpot(this));
        }
        internal bool OnFoot => stance == Stance.Free && !Dead && !Grabbed; internal bool MayClimb => OnFoot && !TwoHands;

        internal void Climb(LadderSpot l)
        {
            if (!MayClimb) return; film.Stop(); rhythm.Stop(); if (carried != null && held == null) Drop(); else if (held != null) Stow(); Vector3 to = l.Foot - body.position; to.y = 0f; ladderYaw = to.sqrMagnitude > .02f ? Ease.YawPitch(l.Top ? -to : to).x : yaw; ladderYaw = FaceWall(l, ladderYaw);
            ladder = l; ladderFoot = l.Foot; l.Rungs(out ladderFirst, out ladderOut); ladderDown = l.Top; stance = Stance.Climbing; cc.enabled = false; duck.Reset(); planar = vel = Vector3.zero; running = false; crouch01 = 0f; climb.Begin(l.Head.y - l.Foot.y, l.Link.Seconds, l.Top); Blend(.4f); lookTween = new LookTween { Active = true, Target = l.Foot + Vector3.up * (climb.Height + StandEye + (l.Top ? -.8f : .5f)) + Quaternion.Euler(0f, ladderYaw, 0f) * Vector3.forward, Len = .5f, Yaw0 = yaw, Pitch0 = pitch }; OnRungs();
        }
        /// <summary>He faces the rungs; a ladder that is only painted on the plan leans on the nearest wall.</summary>
        static float FaceWall(LadderSpot l, float otherwise)
        {
            float best = .9f, y = otherwise; for (int i = 0; i < 8; i++) { var d = Quaternion.Euler(0f, i * 90f, 0f) * Vector3.forward; if (Physics.Raycast(l.Foot + Vector3.up * (i < 4 ? 1.2f : 1.35f) - d * .05f, d, out var h, .95f, Phys.Solid, QueryTriggerInteraction.Ignore) && h.distance < best - .02f) { best = h.distance; y = i * 90f; } } return y;
        }
        void OnRungs() { body.position = ladder.Foot + Vector3.up * climb.Height - Quaternion.Euler(0f, ladderYaw, 0f) * Vector3.forward * Mathf.Max(.24f, .31f - ladderOut); body.rotation = Quaternion.Euler(0f, ladderYaw, 0f); bodyYaw = ladderYaw; }
        void TickClimb(float dt)
        {
            eyeHeight = StandEye; stamina.Tick(false, Panic01, dt); bool can = InControl && !(G.UI != null && G.UI.PhoneOpen); float move = !can ? 0f : BotMoves ? ladderDown ? -1f : 1f : GameInput.Move.y; bool fast = GameInput.Held(GameAction.Run); float y = body.position.y; var end = climb.Tick(move, fast, dt, out int rungs); OnRungs(); vel = new Vector3(0f, (body.position.y - y) / dt, 0f);
            if (rungs > 0) { G.Audio?.Sfx("ladder_step", body.position, fast ? .8f : .45f, 1f + .05f * Ease.Drift(now * 5f, 3f)); Noise(fast ? .34f : .13f); fx.Rumble(.05f, .04f); } string r = Room(body.position); if (r != room && r != null) { room = r; Ev.RoomEntered?.Invoke(r); }
            if (end != ClimbModel.End.None) StepOff(end == ClimbModel.End.Top ? 1f : -1f, true);
        }
        /// <param name="to">1 up, -1 down, 0 wherever is nearer</param>
        void StepOff(float to, bool blend)
        {
            if (stance != Stance.Climbing) return; bool up = to > 0f || to == 0f && climb.Height > climb.Length * .5f; Vector3 end = up ? ladder.Head : ladder.Foot, f = Quaternion.Euler(0f, ladderYaw, 0f) * Vector3.forward; stance = Stance.Free;
            Vector3? p = Standable(end + f * (up ? .75f : -.6f), end.y, end); for (int ring = 0; ring < 3 && p == null; ring++) for (int i = 0; i < 12 && p == null; i++) p = Standable(end + Quaternion.Euler(0f, ladderYaw + i * 30f, 0f) * Vector3.forward * (.7f + ring * .35f), end.y, end);
            body.position = p ?? end; Physics.SyncTransforms(); cc.enabled = true; fallSpeed = airT = 0f; lastSafe = body.position; bodyWas = body.position; if (!Fits(body.position, StandHeight)) { crouch01 = 1f; eyeHeight = CrouchEye; } if (blend) { Blend(.35f); Footstep(); } ladder = null;
        }

        // ---- room for a body
        static bool Fits(Vector3 feet, float height) => !Physics.CheckCapsule(feet + Vector3.up * (BodyRadius + .08f), feet + Vector3.up * (height - BodyRadius + .03f), BodyRadius * .92f, Phys.Solid, QueryTriggerInteraction.Ignore);
        /// <summary>The point on the floor there, when he can at least crouch on it and gets there without a wall in between.</summary>
        static Vector3? Standable(Vector3 at, float floor, Vector3 from)
        {
            if (!Physics.Raycast(new Vector3(at.x, floor + .7f, at.z), Vector3.down, out var h, 1.2f, Phys.Solid, QueryTriggerInteraction.Ignore)) return null; Vector3 p = h.point; if (!Fits(p, CrouchHeight + .1f)) return null; Vector3 a = new(from.x, p.y + .55f, from.z), b = p + Vector3.up * .55f; return Physics.Linecast(a, b, Phys.Walls, QueryTriggerInteraction.Ignore) ? null : p;
        }
        /// <summary>Something at head height right ahead and room below it: a grille that hangs a metre up.</summary>
        bool LowAhead(Vector3 dir)
        {
            Vector3 p = body.position + dir * (BodyRadius + .22f); if (!Physics.CheckCapsule(p + Vector3.up * (CrouchHeight + BodyRadius + .02f), p + Vector3.up * (StandHeight - BodyRadius), BodyRadius * .8f, Phys.Solid, QueryTriggerInteraction.Ignore)) return false;
            return !Physics.CheckCapsule(p + Vector3.up * (BodyRadius + .1f), p + Vector3.up * (CrouchHeight - BodyRadius + .02f), BodyRadius * .95f, Phys.Solid, QueryTriggerInteraction.Ignore);
        }
    }
}
