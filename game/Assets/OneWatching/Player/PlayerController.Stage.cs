using UnityEngine;
using OneWatching.PlayerLogic;
namespace OneWatching
{
    /// <summary>Hands and light: what the frame's decisions look like.</summary>
    public sealed partial class PlayerController
    {
        float mouth, chest, peekShow, filmShow, poseShow, struggleShow, runShow, phoneShow, wall = 9f;
        void TickHands(float dt)
        {
            if (view != ViewMode.First) return; bool phone = G.UI != null && G.UI.PhoneOpen;
            climbShow = Ease.To(climbShow, stance == Stance.Climbing ? 1f : 0f, 0.08f, dt); mouth = Ease.To(mouth, HoldingBreath && stance != Stance.Posing ? 1f : 0f, 0.08f, dt); chest = Ease.To(chest, rhythm.Active ? 1f : 0f, 0.14f, dt); peekShow = Ease.To(peekShow, peekHeld > 0f || stance == Stance.Hiding && inside.Peek > 0.2f && inside.Style.View != HideView.Ankles ? 1f : 0f, 0.09f, dt); poseShow = Ease.To(poseShow, stance == Stance.Posing ? 1f : 0f, 0.12f, dt); struggleShow = Ease.To(struggleShow, Grabbed ? 1f : 0f, 0.05f, dt); runShow = Ease.To(runShow, running ? 1f : 0f, 0.1f, dt); phoneShow = Ease.To(phoneShow, phone || (torch.On && battery.Reserve) ? 1f : 0f, 0.09f, dt); filmShow = film.Raised;
            var c = cam.transform; float ahead = Physics.SphereCast(c.position, 0.08f, c.forward, out var h, 0.7f, Phys.Walls, QueryTriggerInteraction.Ignore) ? h.distance : 9f; wall = Ease.To(wall, Mathf.Min(ahead, 0.7f), 0.05f, dt);
            arms.Tick(new HandsInput { Run = runShow, Crouch = crouch01, Film = filmShow, Phone = phoneShow, Peek = peekShow, PeekSide = stance == Stance.Hiding ? 1f : peekSide, Mouth = mouth, Chest = chest, Reach = reach, ReachAt = reachAt, Pose = poseShow, Struggle = struggleShow, GaitPhase = gait.Phase, GaitAmount = gait.Amount, Breath = breath.Volume, Panic = Panic01, Torch = !HandsFull && (torch.On && !battery.Reserve || LampHeld && FlashlightAvailable), Lit = torch.On && !battery.Reserve, CarryOne = carried != null && !carryTwoHands, CarryTwo = TwoHands, Low = held != null && heldKind.Grip == Grip.Low ? 1f : 0f, Seat = held != null ? heldKind.Seat : Seat.Palm, High = carried != null ? Home(carried)?.High ?? 0f : 0f, Climb = climbShow, RungL = Rung(false), RungR = Rung(true), Ladder = Quaternion.Inverse(c.rotation) * Quaternion.Euler(0f, ladderYaw, 0f), Dead = Dead, LookRate = dt > 0f ? lastDelta / dt : Vector2.zero, LocalVel = Quaternion.Inverse(Quaternion.Euler(0f, yaw, 0f)) * vel, WallAhead = wall }, dt);
            arms.SetPhoneScreen(phoneCam.Picture);
        }
        /// <summary>A hand on the ladder he is on, or was on a moment ago, as his eye sees it. Written for a right hand, like every pose.</summary>
        HandPose Rung(bool right)
        {
            if (climbShow <= 0f) return HandPose.Rest; Quaternion on = Quaternion.Euler(0f, ladderYaw, 0f), to = Quaternion.Inverse(cam.transform.rotation) * on; var p = LadderHands.Pose(Quaternion.Inverse(on) * (cam.transform.position - ladderFoot), right, ladderFirst, climb.Length, ladderOut); return right ? p.Turned(to) : p.Mirror().Turned(to).Mirror();
        }
        float low, lowT; public void LowerLight(float seconds) => lowT = Mathf.Max(lowT, seconds);
        void TickTorch(float dt)
        {
            bool first = view == ViewMode.First; Vector3 dir = cam.transform.forward, at;
            if (first) at = arms.TorchTip != null && arms.Ready && !battery.Reserve ? arms.TorchTip.position : cam.transform.TransformPoint(new Vector3(battery.Reserve ? -0.14f : 0.16f, -0.18f, 0.36f));
            else { at = danny.HandR != null ? danny.HandR.position : body.position + body.rotation * new Vector3(0.25f, 1.05f, 0.35f); dir = Quaternion.Euler(Mathf.Clamp(pitch + 8f, -30f, 40f), Mathf.MoveTowardsAngle(bodyYaw, yaw, 70f), 0f) * Vector3.forward; }
            // aim at what the eyes are on, not parallel to them: the beam and the centre of the view meet out there
            if (first && Physics.Raycast(cam.transform.position, dir, out var h, 14f, Phys.Walls | 1 << Phys.Enemy, QueryTriggerInteraction.Ignore) && h.distance > 1.2f) dir = (h.point - at).normalized; else if (first) dir = (cam.transform.position + dir * 14f - at).normalized;
            float jolt = gait.Amount * Mathf.Cos(gait.Phase * 4f * Mathf.PI) * (running ? 2.2f : 0.7f); if (film.Raised > 0.3f && first) jolt *= 0.5f;
            lowT -= dt; low = Ease.To(low, lowT > 0f ? 1f : 0f, .32f, dt); if (low > .01f) dir = Vector3.Slerp(dir, (Vector3.down + body.forward * .6f).normalized, low * .92f);
            if (first) at += dir * .09f; /* the beam begins clear of the rim: in a raised hand the head stands across it, and the lamp burnt itself to a white ball */ torch.Tick(at, dir, battery, now, jolt, G.Settings != null && G.Settings.On(Cfg.ReduceFlicker), HasLamp, dt);
        }
    }
}
