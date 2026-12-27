using System;
using UnityEngine;
using OneWatching.PlayerLogic;
namespace OneWatching
{
    public sealed partial class PlayerController
    {
        struct Pose { public Vector3 P; public Quaternion R; public float Fov; public static Pose Mix(in Pose a, in Pose b, float k) => new() { P = Vector3.Lerp(a.P, b.P, k), R = Quaternion.Slerp(a.R, b.R, k), Fov = Mathf.Lerp(a.Fov, b.Fov, k) }; }

        float yaw, pitch, yawRate, idleLook, back, backSide = 1f, peekHeld, peekSide, zoom; LookTween lookTween; readonly SoftLookModel soft = new(); Transform softT; Vector3 softO;
        float nudgeYaw, nudgePitch, nudgeLeft, nudgeBack; Vector2 nudgeDir, lastDelta;
        Transform taken; float takeW, takeSpeed, takeFov; bool takeHandheld; Pose takePose, blendFrom, lastPose; float blendT = 1f, blendLen = 0.5f;
        Transform grabber; float grabT, grabLen, struggle; Action grabDone; float deathT; Vector3 deathP; Quaternion deathR;

        // ---- turning
        void TickLook(float dt)
        {
            bool phone = G.UI != null && G.UI.PhoneOpen; Vector2 d = Vector2.zero; bool bot = botAimUntil > now;
            if (InControl && !phone) { d = GameInput.LookDelta(Mathf.Min(Time.unscaledDeltaTime, 0.05f)); d.y = -d.y; if (film.Raised > 0f) d *= Mathf.Lerp(1f, 0.72f, film.Raised); }
            if (Grabbed) { var s = GameInput.LookDelta(Mathf.Min(Time.unscaledDeltaTime, 0.05f)); struggle = Mathf.Min(1f, struggle + s.magnitude * 0.012f + GameInput.Move.magnitude * dt * 1.5f); }
            idleLook = d.sqrMagnitude > 0.0001f ? 0f : idleLook + dt; if (Mathf.Abs(d.x) > 0.2f) backSide = Mathf.Sign(d.x);

            if (soft.Active)
            {
                if (softT == null && softO == Vector3.zero) soft.Cancel();
                else { Vector2 to = Ease.YawPitch((softT ? softT.position : Vector3.zero) + softO - cam.transform.position); var add = soft.Step(new Vector2(Mathf.DeltaAngle(yaw, to.x), to.y - (view == ViewMode.Third ? OperatorBrain.DownTilt : 0f) - pitch), d, dt, out float through); d = d * through + add; }
            }
            if (nudgeLeft > 0f) { float k = Mathf.Min(1f, dt / nudgeLeft); var a = new Vector2(nudgeYaw, nudgePitch) * k; nudgeYaw -= a.x; nudgePitch -= a.y; nudgeLeft -= dt; yaw += a.x; pitch += a.y; }
            else if (nudgeDir != Vector2.zero) nudgeBack = Mathf.Clamp(nudgeBack - Vector2.Dot(d, nudgeDir), 0f, 90f);

            if (lookTween.Active)
            {
                lookTween.T += dt; Vector2 to = Ease.YawPitch(lookTween.Target - ViewOrigin()); float k = Ease.S(lookTween.T / Mathf.Max(0.01f, lookTween.Len));
                float y = lookTween.Yaw0 + Mathf.DeltaAngle(lookTween.Yaw0, to.x) * k, p = Mathf.Lerp(lookTween.Pitch0, view == ViewMode.Third ? to.y - OperatorBrain.DownTilt : to.y, k); d = new Vector2(Mathf.DeltaAngle(yaw, y), p - pitch); if (k >= 1f) lookTween.Active = false;
            }
            else if (bot && !Dead && !Grabbed)
            {
                Vector2 to = Ease.YawPitch(botAim - ViewOrigin()); if (view == ViewMode.Third) to.y -= OperatorBrain.DownTilt; float k = Ease.K(0.05f, dt); d += new Vector2(Mathf.DeltaAngle(yaw, to.x) * k, (to.y - pitch) * k);
            }
            else if (view == ViewMode.Third && idleLook > 0.9f && InControl)
            {
                // Hands off the camera: whoever holds it walks round behind him, unhurried.
                Vector3 m = planar; float sp = m.magnitude; if (sp > 0.8f) { float a = Mathf.DeltaAngle(yaw, Ease.YawPitch(m).x); if (Mathf.Abs(a) < 135f) d.x += Mathf.Clamp(a * 0.9f, -42f, 42f) * dt * Mathf.InverseLerp(0.9f, 1.9f, idleLook); }
                d.y += (0f - pitch) * Ease.K(1.6f, dt) * Mathf.InverseLerp(1.5f, 3f, idleLook);
            }

            lastDelta = d; yaw += d.x; pitch += d.y; yawRate = Ease.To(yawRate, d.x / dt, 0.04f, dt);
            if (view == ViewMode.First)
            {
                float up = -82f, down = 80f;
                if (stance == Stance.Hiding && inside.State == HideModel.Phase.Inside) { var s = inside.Style; if (s.Yaw < 175f) yaw = spotYaw + Mathf.Clamp(Mathf.DeltaAngle(spotYaw, yaw), -s.Yaw, s.Yaw); up = -s.Up; down = s.Down; }
                else if (stance == Stance.Posing && enterT >= 1f) { yaw = spotYaw + Mathf.Clamp(Mathf.DeltaAngle(spotYaw, yaw), -62f, 62f); up = -38f; down = 38f; }
                else if (stance == Stance.Climbing && !lookTween.Active) yaw = ladderYaw + Mathf.Clamp(Mathf.DeltaAngle(ladderYaw, yaw), -115f, 115f);
                pitch = Mathf.Clamp(pitch, up, down);
            }
            else pitch = Mathf.Clamp(pitch, -52f, 46f);
            if (Mathf.Abs(yaw) > 3600f) { float w = Mathf.Repeat(yaw, 360f) - yaw; yaw += w; bodyYaw += w; }

            // over the shoulder, and round the corner
            bool look = InControl && stance == Stance.Free && !phone && GameInput.Held(GameAction.LookBack); back = Mathf.MoveTowards(back, look ? 1f : 0f, dt / (look ? 0.2f : 0.17f));
            bool wantPeek = InControl && stance == Stance.Free && view == ViewMode.First && !running && !phone && GameInput.Held(GameAction.Peek); TickPeek(wantPeek, dt);
        }
        /// <summary>One key: lean to whichever side of the corner is open. Pushing left or right picks the side.</summary>
        void TickPeek(bool want, float dt)
        {
            if (!want) { peekHeld = 0f; return; }
            Quaternion q = Quaternion.Euler(0f, yaw, 0f); Vector3 e = body.position + Vector3.up * eyeHeight, r = q * Vector3.right, f = q * Vector3.forward; float mx = GameInput.Move.x;
            if (Mathf.Abs(mx) > 0.35f) peekSide = Mathf.Sign(mx);
            else if (peekHeld <= 0f)
            {
                // The open side is the one where, half a metre over, you can see further ahead.
                float R = Physics.Raycast(e, r, 0.6f, Phys.Walls) ? 0f : Ahead(e + r * 0.55f, f), L = Physics.Raycast(e, -r, 0.6f, Phys.Walls) ? 0f : Ahead(e - r * 0.55f, f); peekSide = Mathf.Abs(R - L) < 0.3f ? (backSide >= 0f ? 1f : -1f) : R > L ? 1f : -1f;
            }
            float room = Physics.SphereCast(e, 0.12f, r * peekSide, out var h, 0.55f, Phys.Walls, QueryTriggerInteraction.Ignore) ? h.distance / 0.55f : 1f; peekHeld = Mathf.Max(0.01f, room);
        }
        static float Ahead(Vector3 p, Vector3 f) => Physics.Raycast(p, f, out var h, 9f, Phys.Walls, QueryTriggerInteraction.Ignore) ? h.distance : 9f;

        public void LookAt(Vector3 target, float seconds) { soft.Cancel(); lookTween = new LookTween { Active = true, Target = target, Len = seconds, Yaw0 = yaw, Pitch0 = pitch }; if (seconds <= 0f) { Vector2 to = Ease.YawPitch(target - ViewOrigin()); yaw = to.x; pitch = view == ViewMode.Third ? to.y - OperatorBrain.DownTilt : to.y; lookTween.Active = false; if (view == ViewMode.Third) op.Cut(body.position, yaw, pitch); } }
        public void SoftLook(Transform target, Vector3 offset, float strength, float seconds) { softT = target; softO = offset; if (target == null && offset == Vector3.zero) return; soft.Begin(strength, seconds); }
        public void EndSoftLook(float fade = 0.5f) => soft.End(fade); public float SoftLookResistance => soft.Active ? soft.Resistance : 0f;
        public void NudgeView(float y, float p, float seconds) { nudgeYaw = y; nudgePitch = p; nudgeLeft = Mathf.Max(0.02f, seconds); nudgeDir = new Vector2(y, p).normalized; nudgeBack = 0f; }
        public float NudgeRecentred => nudgeBack;
        public void TakeCamera(Transform point, float blendSeconds, float fov = 0f, bool handheld = true) { if (point == null) { ReleaseCamera(blendSeconds); return; } if (taken != null) Blend(blendSeconds); taken = point; takeSpeed = blendSeconds <= 0f ? 0f : 1f / blendSeconds; if (blendSeconds <= 0f) takeW = 1f; takeFov = fov; takeHandheld = handheld; film.Stop(); }
        public void ReleaseCamera(float blendSeconds = 0.8f) { taken = null; takeSpeed = blendSeconds <= 0f ? 0f : 1f / blendSeconds; if (blendSeconds <= 0f) takeW = 0f; if (view == ViewMode.Third && blendSeconds <= 0f) op.Cut(body.position, yaw, pitch); }
        public bool CameraTaken => taken != null;
        void Blend(float seconds) { if (seconds <= 0f) { blendT = 1f; return; } blendFrom = lastPose; blendT = 0f; blendLen = seconds; }

        // ---- where the picture comes from
        Vector3 ViewOrigin() => view == ViewMode.Third ? op.Position : body.position + Vector3.up * eyeHeight;
        float UserFov() => GazeMath.VerticalFov(G.Settings != null ? G.Settings.Get(Cfg.Fov, 75f) : 75f);
        void TickView(float dt)
        {
            float bob = G.Settings != null ? G.Settings.Get(Cfg.HeadBob, 1f) : 1f, shake = G.Settings != null ? G.Settings.Get(Cfg.Shake, 1f) : 1f; if (G.Settings != null && G.Settings.On(Cfg.ReduceSensitive)) shake *= 0.7f;
            float panic = Panic01, fov = UserFov();
            // The picture tightens a little when filming, and opens a little at a dead run.
            zoom = Ease.To(zoom, view == ViewMode.First ? film.Raised * -7f + (running ? 3f : 0f) - (stance == Stance.Posing ? 2f : 0f) : 0f, 0.14f, dt); fov = Mathf.Clamp(fov + zoom, 25f, 85f);
            head.Tick(gait, breath, Quaternion.Inverse(Quaternion.Euler(0f, yaw, 0f)) * new Vector3(vel.x, 0f, vel.z), yawRate, running ? 1f : 0f, panic, peekHeld * peekSide, bob, shake, dt);

            Pose p; bool hiding = stance == Stance.Hiding;
            if (view == ViewMode.Webcam && webcam != null) p = Webcam(shake, fov);
            else if (view == ViewMode.Third && hiding) p = Outside(shake, fov, dt);
            else if (view == ViewMode.Third)
            {
                op.Tick(body.position, new Vector3(vel.x, 0f, vel.z), yaw + BackTurn(), pitch, fov * 0.5f, shake, eyes, dt); danny.SetHidden(op.Reach < 0.75f);
                var n = ShakeOnly(); p = new Pose { P = op.Position, R = op.Rotation * n, Fov = fov };
            }
            else p = First(fov);

            if (Dead) p = Fall(p, dt); else if (Grabbed) p = Struggle(p, shake, dt);
            if (blendT < 1f) { blendT = Mathf.Min(1f, blendT + dt / blendLen); p = Pose.Mix(blendFrom, p, Ease.S(blendT)); }
            takeW = takeSpeed <= 0f ? (taken != null ? 1f : 0f) : Mathf.MoveTowards(takeW, taken != null ? 1f : 0f, dt * takeSpeed);
            if (taken != null) { takePose.P = taken.position; takePose.R = taken.rotation; takePose.Fov = takeFov > 0f ? takeFov : fov; }
            if (takeW > 0f)
            {
                var t = takePose; if (takeHandheld) { t.P += Up(t.R) * (Mathf.Sin(now * 1.35f) * 0.009f * shake); t.R *= Quaternion.Euler(0.34f * shake * Ease.Drift(now * 0.8f, 11f), 0.4f * shake * Ease.Drift(now * 0.6f, 12f), 0.28f * shake * Ease.Drift(now * 0.5f, 13f)) * ShakeOnly(); }
                p = Pose.Mix(p, t, Ease.S(takeW));
            }
            lastPose = p; cam.transform.SetPositionAndRotation(p.P, p.R); if (Mathf.Abs(cam.fieldOfView - p.Fov) > 0.01f) cam.fieldOfView = p.Fov;
        }
        static Vector3 Up(Quaternion r) => r * Vector3.up;
        float BackTurn() => 168f * backSide * Ease.S(back);
        Quaternion ShakeOnly() { float s = head.Shake01; return s <= 0f ? Quaternion.identity : Quaternion.Euler(head.Tilt.x * 0.4f, head.Tilt.y * 0.4f, head.Tilt.z * 0.4f); }

        Pose First(float fov)
        {
            Vector3 at = body.position; float eye = eyeHeight;
            if (stance is Stance.Hiding or Stance.Posing) { float k = Ease.S(enterT); at = Vector3.Lerp(enterFrom, body.position, k); eye = Mathf.Lerp(enterEye, spotEye, k) - Mathf.Sin(k * Mathf.PI) * (stance == Stance.Posing ? -0.05f : inside.Style.Enter < 0.5f ? 0.04f : 0.22f); }
            if (stance == Stance.Hiding) { var s = inside.Style; float p = Ease.S(inside.Peek) * enterT; Vector3 lean = HideShapes.Lean(s.View, spotEye) * p; at += Quaternion.Euler(0f, s.View == HideView.Ankles ? yaw : spotYaw, 0f) * new Vector3(lean.x, 0f, lean.z); eye += lean.y + Ease.S(inside.FeetUp) * (s.View == HideView.UnderDoor ? -0.16f : 0.14f) * enterT; }
            float y = yaw + BackTurn(); Quaternion q = Quaternion.Euler(0f, y, 0f); Vector3 off = head.Offset, o = at + Vector3.up * eye, want = Quaternion.Euler(0f, yaw, 0f) * new Vector3(off.x, 0f, off.z);
            // leaning never puts the eye inside a wall
            float d = want.magnitude; if (d > 0.05f && Physics.SphereCast(o, 0.1f, want / d, out var h, d, Phys.Walls, QueryTriggerInteraction.Ignore)) want *= h.distance / d;
            // the neck: looking down moves the eyes forward, looking up moves them back
            float neck = 0.085f; Vector3 swing = q * new Vector3(0f, (Mathf.Cos(pitch * Mathf.Deg2Rad) - 1f) * neck, Mathf.Sin(pitch * Mathf.Deg2Rad) * neck * 0.8f); if (stance is Stance.Hiding or Stance.Posing) swing *= 0.4f;
            return new Pose { P = o + want + Vector3.up * off.y + swing, R = q * Quaternion.Euler(pitch + head.Tilt.x, head.Tilt.y, head.Tilt.z), Fov = fov };
        }
        Pose Webcam(float shake, float fov) => new() { P = webcam.position, R = webcam.rotation * Quaternion.Euler(0.05f * Ease.Drift(now * 0.4f, 21f) * shake, 0.05f * Ease.Drift(now * 0.3f, 22f) * shake, 0f) * ShakeOnly(), Fov = Mathf.Min(fov, 48f) };
        /// <summary>Danny hides and the camera does not: it stays outside, looking at the curtain.</summary>
        Pose Outside(float shake, float fov, float dt)
        {
            Vector3 f = Quaternion.Euler(0f, spotYaw, 0f) * Vector3.forward, e = spotPos + Vector3.up * 1.35f; float d = eyes.Clear(e, f, 3.1f, 0.2f); Vector3 p = spotPos + f * Mathf.Max(1.2f, d - 0.1f) + Vector3.up * Mathf.Min(OperatorBrain.Height, 1.35f + eyes.Clear(spotPos + f * Mathf.Max(1.2f, d - 0.1f) + Vector3.up * 1.35f, Vector3.up, 1.35f, 0.2f));
            p += Vector3.up * (0.011f * Mathf.Sin(now * 1.35f) * shake); Vector2 a = Ease.YawPitch(e - p); float look = Mathf.Clamp(Mathf.DeltaAngle(spotYaw + 180f, yaw), -70f, 70f); if (enterT < 1f) yaw = spotYaw + 180f + look * (1f - enterT); danny.SetHidden(enterT > 0.6f);
            return new Pose { P = p, R = Quaternion.Euler(a.y + pitch * 0.6f + 0.35f * Ease.Drift(now * 0.8f, 1f) * shake, a.x + look + 0.45f * Ease.Drift(now * 0.6f, 2f) * shake, 0.3f * Ease.Drift(now * 0.5f, 3f) * shake), Fov = fov };
        }

        // ---- held
        public bool Grabbed => grabber != null || grabT > 0f;
        public void Grab(Transform by, float seconds, Action done = null)
        {
            if (Dead) return; if (stance != Stance.Free) { LeaveStance(false); Blend(0.25f); } film.Stop(); if (held == null || TwoHands) Drop(); grabber = by; grabT = grabLen = Mathf.Max(0.2f, seconds); grabDone = done; struggle = 0.4f; planar = Vector3.zero; soft.Cancel(); lookTween.Active = false; ClearPrompt(); Shake(1f, 0.6f); fx.Rumble(0.9f, 0.4f); G.Game?.AddPanic(45f);
        }
        public void Release() { if (!Grabbed) return; grabber = null; grabT = 0f; var d = grabDone; grabDone = null; Vector3 e = cam.transform.forward; Vector2 yp = Ease.YawPitch(e); yaw = yp.x; pitch = Mathf.Clamp(yp.y, -60f, 60f); Blend(0.35f); d?.Invoke(); }
        Pose Struggle(Pose p, float shake, float dt)
        {
            grabT -= dt; if (grabT <= 0f) { Release(); return p; }
            Vector3 face = grabber != null ? grabber.position : p.P + p.R * Vector3.forward; Vector3 to = face - p.P; float held = 1f - grabT / grabLen; struggle = Mathf.Max(0.12f, struggle - dt * 0.7f);
            // Snapped towards the face in a fifth of a second; the player can drag the view off it for a moment, never away.
            float k = Ease.S(held * grabLen / 0.22f); Vector2 aim = Ease.YawPitch(to), now2 = Ease.YawPitch(p.R * Vector3.forward); float ay = Mathf.LerpAngle(now2.x, aim.x, k), ap = Mathf.Lerp(now2.y, aim.y, k);
            ay += (Ease.Drift(now * 9f, 31f) * 13f + Mathf.Sin(now * 7.3f) * 4f) * struggle * shake; ap += (Ease.Drift(now * 8f, 32f) * 8f) * struggle * shake;
            Vector3 lift = Vector3.up * (0.12f * Ease.S(held * 2f)), pull = to.normalized * Mathf.Min(0.28f, Mathf.Max(0f, to.magnitude - 0.55f)) * k; yaw = ay; pitch = Mathf.Clamp(ap, -80f, 80f);
            return new Pose { P = p.P + lift + pull + p.R * new Vector3(Ease.Drift(now * 6f, 33f), Ease.Drift(now * 5f, 34f), 0f) * (0.05f * struggle * shake), R = Quaternion.Euler(ap, ay, Ease.Drift(now * 5f, 35f) * 9f * struggle * shake + 4f * k), Fov = p.Fov - 5f * k };
        }

        // ---- gaze
        readonly Plane[] planes = new Plane[6]; int planeFrame = -1;
        public bool Sees(Vector3 point, float margin = 0f)
        {
            Vector3 v = cam.WorldToViewportPoint(point); if (v.z <= 0f || v.x < -margin || v.x > 1f + margin || v.y < -margin || v.y > 1f + margin) return false; return Phys.Sight(cam.transform.position, point);
        }
        public bool SeesBounds(Bounds b)
        {
            if (planeFrame != Time.frameCount) { GeometryUtility.CalculateFrustumPlanes(cam, planes); planeFrame = Time.frameCount; }
            if (!GeometryUtility.TestPlanesAABB(planes, b)) return false; Vector3 e = cam.transform.position, c = b.center, x = b.extents * 0.85f; if (b.Contains(e) || Phys.Sight(e, c)) return true;
            Vector3 side = Vector3.Cross(Vector3.up, c - e).normalized * Mathf.Max(x.x, x.z) * 0.8f; return Phys.Sight(e, c + Vector3.up * x.y) || Phys.Sight(e, c - Vector3.up * x.y) || Phys.Sight(e, c + side) || Phys.Sight(e, c - side);
        }
        public float GazeAngle(Vector3 point) => GazeMath.Angle(cam.transform.position, cam.transform.forward, point);
        public bool InGaze(Vector3 point, float half) => GazeAngle(point) <= half && Phys.Sight(cam.transform.position, point);
        public float FlashlightAt(Vector3 point) => torch.On ? torch.At(point, battery.Reserve) : 0f;
        public bool BeamOn(Vector3 point, float half) => torch.On && !battery.Reserve && torch.Angle(point) <= half && torch.At(point, false) > 0f;

        public void Shake(float amp, float seconds) { head.Shake(amp, seconds); fx.Rumble(Mathf.Clamp01(amp) * 0.7f, Mathf.Min(seconds, 0.6f)); }
    }
}
