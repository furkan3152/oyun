using UnityEngine;
namespace OneWatching.PlayerLogic
{
    public interface IOperatorEyes
    {
        /// <summary>How far a ball of this radius gets from a point before it touches something (up to distance).</summary>
        float Clear(Vector3 from, Vector3 dir, float distance, float radius);
    }

    /// <summary>
    /// Whoever holds the camera in chapter 1. Nine feet tall, walks with their own long stride, starts half a beat after Danny and settles after he
    /// has stopped, breathes, keeps a place free beside him, and stoops through doors. The aim itself obeys the player at once; only the body is late.
    /// One rule of the picture: Danny stands whole at the third of it, or he is not in it. Nobody films half a man. The nearer a wall pushes the lens, the less far it stands beside him; where even that would cut him, he is not drawn (Shown).
    /// </summary>
    public sealed class OperatorBrain
    {
        public const float Height = 2.7f, Distance = 3.3f, Shoulder = 0.78f, Radius = 0.2f, DownTilt = 11f, /** the shoulder and one shift of the weight */ Aside = 1f, /** half of what he takes across, with the bag and the arms */ Wide = 0.36f, /** nearer than this he would be a wall of cloth */ Nearest = 1.05f, /** the side of the picture, a little inside it: 1 is the edge */ Edge = 0.95f, /** seconds of room before he is in the picture again */ Returns = 0.6f;
        public Vector3 Position { get; private set; } public Quaternion Rotation { get; private set; } = Quaternion.identity;
        /// <summary>He is whole in the picture. If not, his body is not to be drawn.</summary>
        public bool Shown { get; private set; } = true;
        /// <summary>Where the middle and the outer side of him are in the picture, -1 left edge .. 1 right edge.</summary>
        public static Vector2 Across(Vector3 eye, Quaternion look, Vector3 head, float halfFovV, float aspect)
        {
            Vector3 to = Quaternion.Inverse(look) * (head - eye); float w = Mathf.Max(0.05f, to.z) * Mathf.Tan(halfFovV * Mathf.Deg2Rad) * aspect, x = to.x / w; return new Vector2(x, x + (x < 0f ? -1f : 1f) * Wide / w);
        }
        /// <summary>Distance from Danny's head after walls.</summary>
        public float Reach { get; private set; } = Distance;
        /// <summary>1: Danny on the left third, the free place is on his right.</summary>
        public float Side { get; private set; } = 1f;
        Spring sx, sz, sy, stoop; float yaw, pitch, reach = Distance, sideWant = 1f, sideHold, still, idleMove, walkPhase, walkAmt, t, tiltFix, nextShift, shiftX, shiftD, sx2, sd2, beside = Aside, fitsFor; int shifts; bool placed; Vector3 last;

        public void Cut(Vector3 feet, float aimYaw, float aimPitch) { sx.Set(feet.x); sz.Set(feet.z); sy.Set(feet.y); stoop.Set(0f); yaw = aimYaw; pitch = aimPitch; reach = Distance; placed = false; still = 0f; last = feet; tiltFix = 0f; beside = Aside; Shown = true; }

        /// <param name="halfFovV">half the vertical field of view, to keep Danny's head in frame when a wall pushes the camera close</param>
        /// <param name="sway">0..1 camera shake setting</param>
        public void Tick(Vector3 feet, Vector3 velocity, float aimYaw, float aimPitch, float halfFovV, float sway, IOperatorEyes eyes, float dt, float aspect = 16f / 9f)
        {
            if (dt <= 0f) return; t += dt; if ((feet - last).sqrMagnitude > 36f) Cut(feet, aimYaw, aimPitch); last = feet;
            var flat = new Vector3(velocity.x, 0f, velocity.z); float speed = flat.magnitude;
            still = speed > 0.3f ? 0f : still + dt;

            // aim: nearly direct. A trace of wrist lag, no more, or it stops feeling like the player's camera.
            yaw = Ease.Angle(yaw, aimYaw, 0.045f, dt); pitch = Ease.To(pitch, aimPitch, 0.055f, dt);
            Quaternion q = Ease.Rot(0f, yaw, 0f); Vector3 fwd = q * Vector3.forward, right = q * Vector3.right;

            // body: follows late, but steps back quickly when Danny walks at the lens
            float toward = speed > 0.1f ? Mathf.Clamp01(-Vector3.Dot(flat / speed, fwd)) : 0f;
            float hz = Mathf.Lerp(speed > 3.4f ? 0.98f : 0.8f, 1.7f, toward); if (still > 0.2f) hz = 0.62f; // the settle
            Vector3 body = new(sx.Step(feet.x, hz, 0.92f, dt), sy.Step(feet.y, 1.1f, 1f, dt), sz.Step(feet.z, hz, 0.92f, dt));
            Vector3 head = feet + Vector3.up * 1.5f, bodyHead = new(body.x, Mathf.Max(body.y, feet.y - 1.2f) + 1.5f, body.z);
            // went round a corner without them: hurry along until Danny is in sight again
            Vector3 lag = bodyHead - head; float ld = lag.magnitude;
            if (ld > 0.001f) { float c = eyes.Clear(head, lag / ld, ld, Radius); if (c < ld) { bodyHead = head + lag / ld * c; sx.X = bodyHead.x; sz.X = bodyHead.z; body.x = bodyHead.x; body.z = bodyHead.z; } }

            // weight shifts while standing around, one at a time, never on a clock
            if (still > 2.2f && t > nextShift) { shifts++; nextShift = t + 3.5f + 4.5f * Ease.Hash(shifts * 3); shiftX = (Ease.Hash(shifts * 3 + 1) - 0.5f) * 0.42f; shiftD = Ease.Hash(shifts * 3 + 2) * 0.55f; }
            if (still < 0.1f) { shiftX = shiftD = 0f; nextShift = Mathf.Max(nextShift, t + 1.5f); }
            sx2 = Ease.To(sx2, shiftX, 0.55f, dt); sd2 = Ease.To(sd2, shiftD + Mathf.Clamp01((still - 9f) / 40f) * 0.7f, 0.8f, dt);

            // which side has room for one more person? Changes its mind rarely.
            sideHold -= dt;
            if (sideHold <= 0f)
            {
                float r = eyes.Clear(head, right, 1.5f, 0.25f), l = eyes.Clear(head, -right, 1.5f, 0.25f), cur = sideWant > 0f ? r : l, other = sideWant > 0f ? l : r;
                bool better = cur < 0.95f && other > cur + 0.45f || reach < 1.6f && Back(-sideWant, other) > Back(sideWant, cur) + 1f; if (better) { sideWant = -sideWant; sideHold = 2.5f; } else sideHold = 0.25f;
                float Back(float s, float room) => eyes.Clear(head + right * (s * Mathf.Min(room, 0.6f)), (fwd * -Distance + Vector3.up * (Height - 1.5f)).normalized, 3.5f, Radius);
            }
            Side = Ease.To(Side, sideWant, 0.42f, dt);

            // shoulder first, then back; both stop at walls
            float so = Shoulder * Side + sx2, behind = Vector3.Dot(bodyHead - head, right); beside = Ease.To(beside, Aside, 0.38f, dt); so = Mathf.Clamp(so, -beside, beside); Vector3 pivot = Beside(so); Vector3 Beside(float x) { float d = Mathf.Abs(x); return d > 0.01f ? bodyHead + right * (Mathf.Sign(x) * eyes.Clear(bodyHead, right * Mathf.Sign(x), d, Radius)) : bodyHead; }
            float want = Mathf.Max(1.4f, Distance - sd2), rise = Height - 1.5f;
            float up = eyes.Clear(pivot, Vector3.up, rise + 0.15f, Radius) - 0.15f; // low ceiling over Danny
            Vector3 back = -fwd * want + Vector3.up * Mathf.Min(rise, up); float bd = back.magnitude; back /= bd;
            float clear = eyes.Clear(pivot, back, bd, Radius);
            // a door lintel in the way? try it stooped before giving up distance
            float low = eyes.Clear(pivot, -fwd, want, Radius); bool duck = clear < bd * 0.8f && low > clear + 0.5f; float st = stoop.Step(duck ? 1f : 0f, 0.9f, 1f, dt);
            if (st > 0.02f) { Vector3 b2 = -fwd * want + Vector3.up * (Mathf.Min(rise, up) * (1f - st) + 0.12f * st); bd = b2.magnitude; back = b2 / bd; clear = eyes.Clear(pivot, back, bd, Radius); }
            reach = clear < reach ? Ease.To(reach, clear, 0.02f, dt) : Ease.To(reach, clear, 0.38f, dt); reach = Mathf.Min(reach, clear);
            // the nearer the lens, the less far beside him: at the third while he stands, and never past the edge while he runs across
            float across = Mathf.Tan(halfFovV * Mathf.Deg2Rad) * aspect, cp = Mathf.Cos((pitch + DownTilt) * Mathf.Deg2Rad), sp = Mathf.Sin((pitch + DownTilt) * Mathf.Deg2Rad);
            for (int i = 0; i < 4; i++)
            {
                Vector3 at = pivot + back * reach - head; float w = Mathf.Max(0.05f, -Vector3.Dot(at, fwd) * cp + at.y * sp) * across, third = Mathf.Max(0f, w / 3f), side = Mathf.Max(0f, w * Edge - Wide), now = Vector3.Dot(pivot - bodyHead, right), wants = Mathf.Clamp(now, -third, third); wants = Mathf.Clamp(wants, -side - behind, side - behind);
                if (Mathf.Abs(wants - now) < 0.01f) break; beside = Mathf.Min(beside, Mathf.Max(0.05f, Mathf.Abs(wants))); pivot = Beside(wants); clear = eyes.Clear(pivot, back, bd, Radius); reach = Mathf.Min(reach, clear);
            }
            Vector3 pos = pivot + back * reach; Reach = Vector3.Distance(pos, head);

            // their own walk: long steps, slower than his
            float opSpeed = placed ? Vector3.ProjectOnPlane(pos - lastPos, Vector3.up).magnitude / dt : 0f; lastPos = pos; placed = true;
            walkAmt = Ease.To(walkAmt, Mathf.Clamp01(opSpeed / 3.2f), 0.16f, dt); walkPhase += Mathf.Min(opSpeed, 7f) * dt / Gait.StepLength(opSpeed, Height) * Mathf.PI; // pi per step
            float breath = Mathf.Sin(t * 1.35f), step = Mathf.Abs(Mathf.Sin(walkPhase)), rock = Mathf.Sin(walkPhase);
            pos += (Vector3.up * (0.011f * breath + 0.02f * walkAmt * (step - 0.6f)) + right * (0.012f * walkAmt * rock)) * sway;
            float a = 0.35f + 0.65f * walkAmt;
            var hand = new Vector3(0.28f * breath * 0.6f + 0.42f * a * Ease.Drift(t * 0.9f, 1f) + 0.3f * walkAmt * step, 0.5f * a * Ease.Drift(t * 0.7f, 2f), 0.38f * a * Ease.Drift(t * 0.55f, 3f) + 0.35f * walkAmt * rock) * sway;

            // keep his head in the picture
            Vector3 to = head + Vector3.up * 0.1f - pos; float need = Ease.YawPitch(to).y - halfFovV * 0.72f; tiltFix = Ease.To(tiltFix, Mathf.Max(0f, need - (pitch + DownTilt)), 0.12f, dt);
            Position = pos; Rotation = Ease.Rot(Mathf.Clamp(pitch + DownTilt + tiltFix, -60f, 82f) + hand.x, yaw + hand.y, hand.z);
            float far = Shown ? 1f : 1.15f; bool fits = Reach >= Nearest * far && Mathf.Abs(Across(pos, Rotation, head, halfFovV, aspect).y) <= (Shown ? 1f : Edge); fitsFor = fits ? fitsFor + dt : 0f; Shown = fits && (Shown || fitsFor > Returns); // once gone he comes back only when there is room and there has been for a moment: beside a door frame he would flicker
        }
        Vector3 lastPos;
    }
}
