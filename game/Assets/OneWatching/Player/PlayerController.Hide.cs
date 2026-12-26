using System;
using System.Collections.Generic;
using UnityEngine;
using OneWatching.PlayerLogic;
namespace OneWatching
{
    // stance: in a hiding place or on a plinth
    public sealed partial class PlayerController
    {
        readonly PoseModel pose = new(); readonly List<Layout.Anchor> plinths = new(); readonly List<HideSpot> hides = new(); string hidingIn, poseId; Vector3 spotPos, enterFrom, returnPos; float spotYaw, spotEye, enterEye, enterT = 1f, returnYaw; bool poseHeld;
        void BuildSpots()
        {
            hidesBuilt = true; foreach (var a in G.Layout.Hide.Values) hides.Add(new HideSpot(a, this)); plinths.AddRange(G.Layout.Pose.Values);
            foreach (var a in G.Layout.Anchors.Values) if (a.Id.IndexOf("plinth", StringComparison.Ordinal) >= 0 || a.Id.IndexOf("pedestal", StringComparison.Ordinal) >= 0) plinths.Add(a);
            foreach (var h in hides) Interactables.Add(h);
        }
        public string HideFamily => stance == Stance.Hiding ? G.Layout != null && G.Layout.Hide.TryGetValue(hidingIn, out var a) ? a.Family : null : stance == Stance.Posing && !poseHeld ? HideKinds.Pose : null;
        public float HideSeconds => stance == Stance.Hiding ? now - hideSince : 0f;
        /// <summary>Hiding is offered to somebody on foot with free hands who may hide.</summary>
        internal bool MayHide => canHide && stance == Stance.Free && !(carried != null && carryTwoHands);
        public void HideIn(string id) { foreach (var h in hides) if (h.Id == id) { Enter(Stance.Hiding, h.Id, h.Anchor.Pos, h.Anchor.Yaw, h.EyeHeight); return; } if (G.Layout != null && G.Layout.Has(id)) { var a = G.Layout.Get(id); Enter(Stance.Hiding, id, a.Pos, a.Yaw, 1.3f); } else Debug.LogWarning($"Player: no hiding place '{id}'"); }
        void Enter(Stance s, string id, Vector3 pos, float spotYaw_, float eye)
        {
            if (Dead || Grabbed) return; if (stance != Stance.Free) LeaveStance(false);
            film.Stop(); rhythm.Stop(); returnPos = body.position; returnYaw = yaw; enterFrom = body.position; enterEye = eyeHeight; spotPos = pos; spotYaw = spotYaw_; spotEye = eye; enterT = 0f; stance = s; cc.enabled = false;
            Vector3 f = Quaternion.Euler(0f, spotYaw, 0f) * Vector3.forward;
            // Placed there by the story from far away: come out in front of it.
            if ((returnPos - pos).sqrMagnitude > 9f || Mathf.Abs(returnPos.y - pos.y) > 1.2f) { returnPos = pos + f * 0.95f; returnPos.y = Phys.FloorY(returnPos, 1f, 2f, pos.y); enterFrom = pos; }
            body.position = pos; body.rotation = Quaternion.Euler(0f, spotYaw, 0f); bodyYaw = spotYaw; Physics.SyncTransforms(); if (view == ViewMode.First) lookTween = new LookTween { Active = true, Target = pos + Vector3.up * eye + f * 6f, Len = s == Stance.Hiding ? 0.75f : 0.5f, Yaw0 = yaw, Pitch0 = pitch };
            lungs.Reset(); planar = vel = Vector3.zero;
            if (s == Stance.Hiding) { hidingIn = id; Flashlight = false; G.Audio?.Sfx("hide_enter", pos, 0.7f); Noise(0.12f); Ev.HideChanged?.Invoke(id); } else { poseId = id; pose.Begin(); G.Audio?.Sfx("foot_wood", pos, 0.6f); }
        }
        void LeaveStance(bool walkOut)
        {
            if (stance == Stance.Free) return; var was = stance; stance = Stance.Free; poseHeld = false; Vector3 eye = lastPose.P; danny.SetHidden(false); enterT = 1f;
            body.position = returnPos; body.rotation = Quaternion.Euler(0f, returnYaw, 0f); Physics.SyncTransforms(); cc.enabled = true; fallSpeed = 0f; airT = 0f; head.Reset(); if (lookTween.Active) lookTween.Active = false; if (walkOut) { Blend(0.5f); if (view == ViewMode.Third) op.Cut(body.position, yaw, pitch); }
            if (was == Stance.Hiding) { hidingIn = null; G.Audio?.Sfx("cloth_move", spotPos, 0.7f); Noise(0.14f); Ev.HideChanged?.Invoke(null); } else { poseId = null; GameInput.ClearToggle(GameAction.Pose); }
        }
        public void LeaveHiding() { if (stance == Stance.Hiding) LeaveStance(true); }
        void TickHide(bool control) { if (stance == Stance.Hiding && control && enterT >= 1f && (GameInput.Down(GameAction.Interact) || GameInput.Down(GameAction.Crouch) || GameInput.Move.y > 0.75f && now - movedAt > 0.35f && now - hideSince > 1.2f)) LeaveStance(true); if (GameInput.Move.y < 0.3f) movedAt = now; if (stance != Stance.Hiding) hideSince = now; }
        float movedAt, hideSince;

        Layout.Anchor NearPlinth()
        {
            Layout.Anchor best = null; float d = 1.7f; foreach (var a in plinths) { Vector3 v = a.Pos - body.position; if (Mathf.Abs(v.y) > 1.2f) continue; v.y = 0f; float m = v.magnitude; if (m < d) { d = m; best = a; } }
            return best;
        }
        public void EnterPose(string id, bool keep = false)
        {
            foreach (var a in plinths) if (a.Id == id) { StepOn(a, keep); return; }
            if (G.Layout != null && G.Layout.Has(id)) StepOn(G.Layout.Get(id), keep); else Debug.LogWarning($"Player: no plinth '{id}'");
        }
        void StepOn(Layout.Anchor a, bool keep) { Vector3 p = a.Pos; p.y = Phys.FloorY(p, 1.1f, 1.3f, p.y); Enter(Stance.Posing, a.Id, p, a.Yaw, StandEye); poseHeld = keep; }
        public void LeavePose() { if (stance == Stance.Posing) LeaveStance(true); }
        void TickPose(bool control, float dt)
        {
            if (stance == Stance.Free)
            {
                if (!control || !canPose || !grounded || film.State != FilmModel.Phase.Down) { nearPlinth = null; return; }
                nearPlinth = NearPlinth(); if (nearPlinth != null && GameInput.Down(GameAction.Pose)) { if (carried != null) Drop(); StepOn(nearPlinth, false); }
                return;
            }
            if (stance != Stance.Posing) return;
            bool can = locks.Count == 0 && !Dead && !Grabbed; Vector2 st = GameInput.LookStick;
            var tell = pose.Tick(can ? GameInput.MousePixels.magnitude : 0f, can ? st.magnitude : 0f, can ? GameInput.Move.magnitude : 0f, can && GameInput.Held(GameAction.HoldBreath), BreathCovered, G.Game != null ? G.Game.Difficulty : Difficulty.Creator, dt);
            if (tell == PoseModel.Tell.Move) { Ev.PoseTell?.Invoke("move"); G.Audio?.Sfx("cloth_move", body.position, 0.4f); } else if (tell == PoseModel.Tell.Breath) Ev.PoseTell?.Invoke("breath");
            if (pose.Gasping) GameInput.ClearToggle(GameAction.HoldBreath);
            if (!poseHeld && can && enterT >= 1f && !GameInput.Held(GameAction.Pose)) LeaveStance(true);
        }
        Layout.Anchor nearPlinth;
    }
}
