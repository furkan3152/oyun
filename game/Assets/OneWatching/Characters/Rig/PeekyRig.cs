using System;
using UnityEngine;
namespace OneWatching.Chars
{
    public struct PeekyPosture
    {
        /// <summary>Offsets from the bind pose in metres and degrees. Ground = how much of the arms' weight rests on the knuckles.</summary>
        public float HipY, HipZ, HipPitch, Spine, Ground, HandX, HandZ, FootX, FootZ, Roll;
        public static PeekyPosture Lerp(in PeekyPosture a, in PeekyPosture b, float t) => new() { HipY = L(a.HipY, b.HipY, t), HipZ = L(a.HipZ, b.HipZ, t), HipPitch = L(a.HipPitch, b.HipPitch, t), Spine = L(a.Spine, b.Spine, t), Ground = L(a.Ground, b.Ground, t), HandX = L(a.HandX, b.HandX, t), HandZ = L(a.HandZ, b.HandZ, t), FootX = L(a.FootX, b.FootX, t), FootZ = L(a.FootZ, b.FootZ, t), Roll = L(a.Roll, b.Roll, t) };
        static float L(float a, float b, float t) => a + (b - a) * t;
        public static readonly PeekyPosture Stand = new() { HipY = -.02f, Spine = 6, HandX = .50f, HandZ = .10f, FootX = .215f, FootZ = -.02f }, Walk = new() { HipY = -.085f, HipZ = -.04f, HipPitch = 9, Spine = 30, Ground = 1, HandX = .46f, HandZ = .42f, FootX = .22f, FootZ = -.02f }, Gallop = new() { HipY = -.10f, HipZ = -.10f, HipPitch = 34, Spine = 40, Ground = 1, HandX = .30f, HandZ = .92f, FootX = .24f, FootZ = -.24f },
            Crouch = new() { HipY = -.30f, HipZ = -.12f, HipPitch = 20, Spine = 52, Ground = .9f, HandX = .52f, HandZ = .50f, FootX = .27f, FootZ = .03f }, Peek = new() { HipY = -.12f, HipZ = -.05f, HipPitch = 16, Spine = 40, Ground = .35f, HandX = .5f, HandZ = .45f, FootX = .24f, FootZ = -.05f, Roll = 9 }, Sit = new() { HipY = -.53f, HipZ = -.05f, HipPitch = -7, Spine = 20, HandX = .5f, HandZ = .3f, Ground = .6f, FootX = .27f, FootZ = .52f },
            Prone = new() { HipY = -.50f, HipZ = -.9f, HipPitch = 84, Spine = 6, Ground = 1, HandX = .62f, HandZ = .75f, FootX = .22f, FootZ = -1.45f }, Lean = new() { HipY = -.05f, HipZ = .06f, HipPitch = 12, Spine = 30, HandX = .5f, HandZ = .2f, FootX = .22f, FootZ = -.05f };
        public static bool TryNamed(string n, out PeekyPosture p)
        {
            switch (n) { case "stand": case "idle": p = Stand; return true; case "walk": p = Walk; return true; case "crouch": p = Crouch; return true; case "sit": case "sit_sad": p = Sit; return true; case "lie": case "prone": case "press_glass": p = Prone; return true; case "lean": case "inspect": p = Lean; return true; case "peek": p = Peek; return true; case "wave": case "mannequin": case "hand_out": case "hug": case "selfie": case "draw_smile": p = Stand; return true; default: p = Stand; return false; }
        }
    }

    /// <summary>Where one of his hands wants to be instead of hanging or walking.</summary>
    public struct HandGoal { public Vector3 Pos, Forward, Back; public float Weight, Curl; }

    /// <summary>
    /// Peeky's body. Two ideas drive it: he is heavy, and he is a camera. The mass sways, drops and catches up late,
    /// while the head stays level and pans like a tripod, eyes first.
    /// </summary>
    public sealed class PeekyRig
    {
        public readonly RigMap Map; public readonly Gait Gait; readonly Shape smile, jaw, sad, iris, tear; readonly Func<Vector3, Vector3> ground; readonly HandGoal[] goal = new HandGoal[2]; readonly float[] goalW = new float[2]; readonly HandGoal[] goalNow = new HandGoal[2];
        PeekyPosture now = PeekyPosture.Stand; Spring3 body = new(1.15f, .34f), sway = new(.62f, .16f), armL = new(.95f, .2f), armR = new(.88f, .2f), bow = new(2.6f, .15f); Vector3 lastVel; Vector2 eyes; float headYaw, headPitch, tiltNow, clock, stoop, irisNow = .15f, irisPulse, smileNow = .25f, jawNow, sadNow; bool first = true;

        // inputs, set by the actor every tick
        public PeekyPosture Posture = PeekyPosture.Stand; public Vector3 LookPoint; public bool HasLook, EyesOn = true, Lit; public float Stoop, Tilt, Attention, SmileTarget = .35f, JawTarget, SadTarget, HeadSpeed = 110f, Lunge;
        /// <summary>World offset added to the hips: the lens leans in without a step.</summary>
        public Vector3 LeanTo; Vector3 leanNow; public float Iris => irisNow; public Vector3 HeadLag { get; private set; } public Vector3 BodyLag => sway.X;
        public Vector3 EyePoint => Map.Has(Bone.EyeL) ? (Map[Bone.EyeL].position + (Map.Has(Bone.EyeR) ? Map[Bone.EyeR].position : Map[Bone.EyeL].position)) * .5f : Map.Model.position + Vector3.up * 2.33f;
        public Vector3 HeadForward => Map.Has(Bone.Head) ? Map.Orientation(Bone.Head) * Vector3.forward : Map.Model.forward;

        public PeekyRig(GameObject model, Func<Vector3, Vector3> ground)
        {
            Map = new RigMap(model.transform); this.ground = ground; Gait = new Gait(new Vector3[4]); Homes(); Gait.Snap(model.transform.position, model.transform.eulerAngles.y, ground);
            smile = new Shape(model, "smile_wide"); jaw = new Shape(model, "jaw_open"); sad = new Shape(model, "sad"); iris = new Shape(model, "lens_iris"); tear = new Shape(model, "head_tear");
        }
        void Homes() { ref var p = ref now; var l = Gait.Limbs; l[0].Home = new(-p.FootX, 0, p.FootZ); l[1].Home = new(p.FootX, 0, p.FootZ); l[2].Home = new(-p.HandX, 0, p.HandZ); l[3].Home = new(p.HandX, 0, p.HandZ * .97f); }
        public void Cut() { first = true; hugLean = Vector3.zero; body.Snap(Vector3.zero); sway.Snap(Vector3.zero); armL.Snap(Vector3.zero); armR.Snap(Vector3.zero); leanNow = LeanTo; now = Posture; goalW[0] = goalW[1] = 0; Homes(); Gait.Snap(Map.Model.position, Map.Model.eulerAngles.y, ground); }
        /// <summary>The seam of his head, 0 closed to 1 open. False: this model has none.</summary>
        public bool Tear(float open) { tear.Set(open); return tear.Any; }
        /// <summary>Where the seam is: on his left in front, a hand above the eyes. at: on the fur, out: away from the head, along: up the seam.</summary>
        public void SeamAt(out Vector3 at, out Vector3 outward, out Vector3 along)
        {
            var f = HeadForward.normalized; var up = Map.Has(Bone.Head) ? Map.Orientation(Bone.Head) * Vector3.up : Vector3.up; var left = Vector3.Cross(f, up).normalized; var c = EyePoint - f * .19f; var side = (f + left).normalized; outward = (side * .82f + up * .57f).normalized; along = (up * .82f - side * .57f).normalized; at = c + outward * .2f;
        }
        /// <summary>The aperture bites and lets go: he has focused.</summary>
        public void FocusPulse() => irisPulse = 1f;
        public void Reach(int s, Vector3 pos, Vector3 forward, Vector3 back, float curl = .15f) => goal[s] = new HandGoal { Pos = pos, Forward = forward, Back = back, Curl = curl, Weight = 1 };
        public void Let(int s) => goal[s].Weight = 0; public bool Reaching(int s) => goal[s].Weight > 0; public float ReachAmount(int s) => goalW[s];

        /// <summary>How far he stands from the eyes of the one he hugs. His face comes the rest of the way.</summary>
        public const float HugDistance = 1.38f; Vector3 hugLean;
        /// <summary>The hug, 0..1: hands open at both sides of the view, close behind the head, then the lens arrives. Call it before Tick.</summary>
        public void Hug(float k, Vector3 eye, Vector3 f, float dt)
        {
            var s = Vector3.Cross(Vector3.up, f); float rise = Qx.Smooth(Mathf.Clamp01(k / .28f)), wrap = Qx.Smooth(Mathf.Clamp01((k - .30f) / .28f)), lean = Qx.Smooth(Mathf.Clamp01((k - .52f) / .36f)); HasLook = true; LookPoint = eye; HeadSpeed = 200f; Posture = k < .12f ? PeekyPosture.Stand : PeekyPosture.Lean; Stoop = 0; Tilt = lean * 13f;
            float o = Mathf.Lerp(Mathf.Lerp(.62f, .34f, rise), .15f, wrap), z = Mathf.Lerp(Mathf.Lerp(-.75f, -.34f, rise), .20f, wrap), y = Mathf.Lerp(Mathf.Lerp(-.42f, -.16f, rise), -.06f, wrap); Reach(0, eye - s * o + f * z + Vector3.up * y, f + s * wrap * .9f, -s + Vector3.up * .2f, .25f); Reach(1, eye + s * o + f * z + Vector3.up * y, f - s * wrap * .9f, s + Vector3.up * .2f, .25f);
            var goal = eye - f * Mathf.Lerp(.52f, .17f, lean) + Vector3.up * Mathf.Lerp(.24f, .035f, lean); hugLean = k < .12f ? Vector3.zero : Vector3.ClampMagnitude(hugLean + (goal - EyePoint) * Qx.K(6f, dt), 1.3f); LeanTo = hugLean;
        }
        public void Tick(float dt, Vector3 vel, GaitStyle style)
        {
            if (dt <= 0) return; clock += dt; var m = Map.Model; float speed = Qx.Flat(vel).magnitude; bool gallop = style == GaitStyle.Gallop; Gait.Style = style;
            now = PeekyPosture.Lerp(now, Posture, Qx.K(gallop ? 7f : 4.2f, dt)); stoop = Mathf.Lerp(stoop, Stoop, Qx.K(5f, dt)); Homes(); Gait.Tick(dt, m.position, m.eulerAngles.y, vel, ground);
            var rot = m.rotation; var inv = Qx.Inv(rot); var acc = first ? Vector3.zero : Vector3.ClampMagnitude((vel - lastVel) / Mathf.Max(dt, .008f), 14f); lastVel = vel;
            var la = inv * acc; var lag = body.Tick(new Vector3(-la.x * 1.1f, 0, -la.z * 1.3f), dt); var sw = sway.Tick(new Vector3(-la.x * .9f + Mathf.Sin(clock * .9f) * .8f, 0, -la.z * .9f), dt); leanNow = Vector3.Lerp(leanNow, LeanTo, Qx.K(3.2f, dt));

            // Weight: drop onto the loaded side, roll over it, twist against the hands.
            float w = Gait.WeightShift, c = Gait.Clock * 2 * Mathf.PI, amt = Mathf.Clamp01(speed / .8f), bob = gallop ? Mathf.Sin(c + .6f) * .085f : -Mathf.Abs(Mathf.Sin(c)) * .035f * amt, flex = gallop ? Mathf.Sin(c - .4f) * 15f * Mathf.Clamp01(speed / 3f) : 0, breathe = Mathf.Sin(clock * (gallop ? 7.5f : 1.35f)) * (gallop ? 1.4f : 1.1f);
            var hip = Map.Rest(Bone.Hips) + new Vector3(w * .055f * amt, now.HipY - stoop * .16f + bob, now.HipZ) + inv * leanNow * .35f; Map.Place(Bone.Hips, hip);
            Map.Rotate(Bone.Hips, Qx.Euler(now.HipPitch + stoop * 10f + flex * .5f - lag.z * .5f, -w * 6f * amt, -w * 7f * amt + now.Roll * .5f + lag.x * .5f));
            float sp = now.Spine + stoop * 34f - flex + breathe - lag.z + Vector3.Dot(inv * leanNow, Vector3.forward) * 26f, roll = w * 4.5f * amt + now.Roll * .5f + lag.x + sw.x * .5f, tw = w * 9f * amt;
            Map.Rotate(Bone.Spine, Qx.Euler(sp * .30f + sw.z * .4f, tw * .3f, roll * .4f)); Map.Rotate(Bone.Chest, Qx.Euler(sp * .36f, tw * .35f, roll * .35f)); Map.Rotate(Bone.UpperChest, Qx.Euler(sp * .34f - breathe * .4f, tw * .35f, roll * .25f)); Map.Rotate(Bone.ClavL, Qx.Euler(0, 0, -breathe * .8f)); Map.Rotate(Bone.ClavR, Qx.Euler(0, 0, breathe * .8f));
            Head(dt, rot, inv, gallop, w * amt); Legs(rot, speed); Arms(dt, rot, inv, gallop, la, speed); Face(dt, gallop);
            var bo = bow.Tick(new Vector3(-la.x * 2.2f, 0, -la.z * 2.2f), dt); Map.Rotate(Bone.Bow, Qx.Euler(bo.z - Mathf.Abs(bob) * 90f, 0, bo.x)); Map.Rotate(Bone.Zip, Qx.Euler(sw.z * 3f, 0, sw.x * 4f)); first = false;
        }

        void Head(float dt, Quaternion rot, Quaternion inv, bool gallop, float w)
        {
            var eye = EyePoint; var d = inv * ((HasLook ? LookPoint : eye + rot * new Vector3(0, -.12f, 1)) - eye); float yaw = Mathf.Clamp(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, -82f, 82f), pitch = Mathf.Clamp(-Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg, -38f, 46f);
            if (first) { headYaw = yaw; headPitch = pitch; }
            // A pan head: constant speed, a short ramp, a tiny overshoot from the mass above. The eyes are always there first.
            float py = headYaw; headYaw = Mathf.MoveTowards(headYaw, Mathf.Lerp(headYaw, yaw, Qx.K(14f, dt)), HeadSpeed * dt); headPitch = Mathf.MoveTowards(headPitch, Mathf.Lerp(headPitch, pitch, Qx.K(12f, dt)), HeadSpeed * .7f * dt); tiltNow = Mathf.Lerp(tiltNow, Tilt, Qx.K(3.4f, dt));
            HeadLag = new Vector3((headYaw - py) / Mathf.Max(dt, .001f), 0, 0); float level = gallop ? .82f : .97f; var chest = Map.Orientation(Map.Has(Bone.UpperChest) ? Bone.UpperChest : Bone.Chest); var want = rot * Qx.Euler(headPitch + (gallop ? 6f : 0), headYaw, tiltNow); want = Qx.Nlerp(chest * Qx.Euler(headPitch, headYaw, 0), want, level);
            Map.Orient(Bone.Neck, Qx.Nlerp(chest, want, .45f)); Map.Orient(Bone.Head, want);
            var e = new Vector2(Mathf.Clamp(pitch - headPitch, -16f, 16f), Mathf.Clamp(yaw - headYaw, -18f, 18f)); eyes = Vector2.Lerp(eyes, e, Qx.K(22f, dt)); Map.Rotate(Bone.EyeL, Qx.Euler(eyes.x, eyes.y, 0)); Map.Rotate(Bone.EyeR, Qx.Euler(eyes.x, eyes.y * .94f, 0));
        }

        void Legs(Quaternion rot, float speed)
        {
            for (int s = 0; s < 2; s++)
            {
                ref var l = ref Gait.Limbs[s]; float pitch = l.Swing ? Mathf.Lerp(26f, -14f, l.T) : 0, out_ = s == 0 ? -1 : 1; if (now.FootZ > .3f) pitch = -62f; else if (now.HipPitch > 60f) pitch = 70f;
                var hip = Map.Has(Bone.Leg1L + s) ? Map[Bone.Leg1L + s].position : Map.Model.position; Map.ReachFoot(s, l.Pos + Vector3.up * (Map.AnkleHeight + Mathf.Max(0, pitch) * .0018f), hip + rot * new Vector3(out_ * .55f, .15f, 1.2f)); Map.Orient(Bone.FootL + s, rot * Qx.Euler(pitch, out_ * 9f, 0));
            }
        }

        void Arms(float dt, Quaternion rot, Quaternion inv, bool gallop, Vector3 la, float speed)
        {
            for (int s = 0; s < 2; s++)
            {
                float o = s == 0 ? -1 : 1; var sh = Map.Has(Bone.Arm1L + s) ? Map[Bone.Arm1L + s].position : Map.Model.position + Vector3.up * 1.5f; ref var l = ref Gait.Limbs[2 + s]; float floor = Map.Model.position.y;
                var sp = s == 0 ? armL.Tick(new Vector3(-la.x * .02f + Mathf.Sin(clock * .8f) * .012f, 0, -la.z * .025f), dt) : armR.Tick(new Vector3(-la.x * .02f + Mathf.Sin(clock * .74f + 1.3f) * .012f, 0, -la.z * .025f), dt);
                var hang = sh + rot * (new Vector3(o * .10f, 0, .05f) + sp) + Vector3.down * (Map.ArmLen[s] * .985f); hang.y = Mathf.Max(hang.y, floor + .37f);
                // Knuckles on the floor: the wrist stands above and slightly behind them, and pitches over as the body passes.
                float past = Mathf.Clamp(Vector3.Dot(Map.Model.position + rot * l.Home - l.Pos, rot * Vector3.forward), -.5f, .5f); var plant = l.Pos + Vector3.up * (l.Swing ? .22f : .19f) + rot * new Vector3(0, 0, past * .22f - .03f);
                var pos = Vector3.Lerp(hang, plant, now.Ground); var fwd = Qx.Arc(new Vector3(0, -1, 0), rot * new Vector3(-o * .06f, -.93f, .35f - past * .5f), now.Ground); var back = rot * new Vector3(o * (1 - now.Ground * .75f), .1f, now.Ground * .9f); float curl = Mathf.Lerp(.22f, l.Swing ? .55f : .92f, now.Ground), grip = 0;
                ref var g = ref goalNow[s]; if (goal[s].Weight > 0) { float k = goalW[s] < .02f ? 1 : Qx.K(9f, dt); g.Pos = Vector3.Lerp(g.Pos, goal[s].Pos, k); g.Forward = Vector3.Lerp(g.Forward, goal[s].Forward, k); g.Back = Vector3.Lerp(g.Back, goal[s].Back, k); g.Curl = Mathf.Lerp(g.Curl, goal[s].Curl, k); }
                goalW[s] = Mathf.MoveTowards(goalW[s], goal[s].Weight, dt * 1.9f); grip = Qx.Smooth(goalW[s]);
                if (grip > 0)
                {
                    // Reaches travel on an arc around the body, never through the belly.
                    var mid = Vector3.Lerp(pos, g.Pos, grip) + rot * new Vector3(o * .16f, .05f, .10f) * Mathf.Sin(grip * Mathf.PI); pos = mid; fwd = Qx.Arc(fwd, g.Forward, grip); back = Qx.Arc(back, g.Back, grip); curl = Mathf.Lerp(curl, g.Curl, grip);
                }
                Map.ReachHand(s, pos, sh + rot * new Vector3(o * .9f, .15f, gallop ? -.5f : -.75f)); Map.OrientHand(s, fwd, back); Map.Curl(s, curl, 1f);
            }
        }

        void Face(float dt, bool gallop)
        {
            smileNow = Mathf.Lerp(smileNow, SmileTarget, Qx.K(2.4f, dt)); jawNow = Mathf.Lerp(jawNow, JawTarget + (gallop ? Mathf.Sin(clock * 15f) * .05f : 0), Qx.K(8f, dt)); sadNow = Mathf.Lerp(sadNow, SadTarget, Qx.K(1.3f, dt)); smile.Set(smileNow * (1 - sadNow)); jaw.Set(jawNow); sad.Set(sadNow); if (!jaw.Any) Map.Rotate(Bone.Jaw, Qx.Euler(jawNow * 18f, 0, 0));
            irisPulse = Mathf.MoveTowards(irisPulse, 0, dt / .55f); float target = !EyesOn ? .95f : Mathf.Lerp(.12f, .62f, Attention) + (Lit ? .3f : 0); float bite = irisPulse > 0 ? Mathf.Sin((1 - irisPulse) * Mathf.PI * 2.2f) * irisPulse * .5f : 0;
            // Aperture blades move in small detents, like a real servo.
            irisNow = Mathf.MoveTowards(irisNow, Mathf.Clamp01(target + bite), dt * 2.6f); iris.Set(Mathf.Round(irisNow * 40f) / 40f);
        }
    }
}
