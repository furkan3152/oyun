using System;
using UnityEngine;
namespace OneWatching.Chars
{
    /// <summary>
    /// Poses a two-legged rig from the pose vocabulary. Living characters walk with planted feet, breathe and shift their weight;
    /// mannequins call Snap once and stay exactly there.
    /// </summary>
    public sealed class HumanRig
    {
        public readonly RigMap Map; readonly Gait gait = new(new Vector3[2]) { Style = GaitStyle.Human }; readonly Func<Vector3, Vector3> ground;
        BodyPose from, to, shown, gestureA, gestureB; string poseName = "stand"; float blend = 1, blendTime, gestureW, gestureTo, gestureRate, gesturePhase, gestureLeft, moveW, clock, shift = 8f; bool gestureCycle, mirrored; Rng rng;
        Vector2 look; float lookW; public Vector3? LookAt; public float LookLimit = 72f; public string Pose => poseName; public bool Landed { get; private set; } public Vector3 LandedAt { get; private set; } public Gait Gait => gait;

        public HumanRig(Transform model, int seed, Func<Vector3, Vector3> ground) { Map = new RigMap(model); this.ground = ground; rng = new Rng(seed); from = to = shown = Poses.Get("stand"); clock = rng.Range(0, 40f); shift = rng.Range(3f, 12f); Homes(); gait.Snap(model.position, model.eulerAngles.y, ground); }
        void Homes() { gait.Limbs[0].Home = Flat(to.FootL) * Map.Scale; gait.Limbs[1].Home = Flat(to.FootR) * Map.Scale; }
        static Vector3 Flat(Vector3 v) => new(v.x, 0, v.z);

        public void SetPose(string name, float seconds) { if (name == null) name = "stand"; poseName = name; mirrored = false; from = shown; to = Poses.Get(name); blendTime = Mathf.Max(.001f, seconds); blend = seconds <= 0 ? 1 : 0; if (seconds <= 0) shown = to; Homes(); }
        /// <summary>A gesture over the current pose: held, or cycling between two poses (clapping, waving).</summary>
        public void Gesture(string a, string b, float seconds, float rate) { gestureA = Poses.Get(a); gestureB = Poses.Get(b ?? a); gestureCycle = b != null; gestureRate = rate * rng.Range(.9f, 1.1f); gestureLeft = seconds; gestureTo = 1; gesturePhase = rng.Value; }
        public void EndGesture() { gestureTo = 0; }

        /// <summary>Freezes the rig in a pose. The head can still be turned afterwards with TurnHead.</summary>
        public void Snap(string name) { poseName = name; from = to = shown = Poses.Get(name); blend = 1; Homes(); Apply(shown, 0, Vector2.zero); }
        public void Snap(in BodyPose p, string name) { poseName = name; from = to = shown = p; blend = 1; Homes(); Apply(shown, 0, Vector2.zero); }
        public void TurnHead(Vector3 world) { var l = LookAngles(world); Apply(shown, 0, new Vector2(Mathf.Clamp(l.x, -30f, 34f), Mathf.Clamp(l.y, -LookLimit, LookLimit)), true); }

        Vector2 LookAngles(Vector3 world)
        {
            var eye = Map.Has(Bone.Head) ? Map[Bone.Head].position + Map.Model.up * (.12f * Map.Scale) : Map.Model.position + Vector3.up * 1.6f; var d = Qx.Inv(Map.Model.rotation) * (world - eye);
            return new Vector2(-Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg);
        }

        public void Tick(float dt, Vector3 velocity)
        {
            if (dt <= 0) return; clock += dt; var model = Map.Model; float speed = Qx.Flat(velocity).magnitude; bool moving = speed > .12f;
            if (blend < 1) { blend = Mathf.Min(1, blend + dt / blendTime); shown = BodyPose.Lerp(from, to, Qx.Smooth(blend)); }
            else if (poseName == "stand" && !moving) { shift -= dt; if (shift <= 0) { shift = rng.Range(6f, 16f); mirrored = !mirrored; from = shown; to = mirrored ? Poses.Get("stand").Mirrored() : Poses.Get("stand"); blend = 0; blendTime = rng.Range(.9f, 1.5f); Homes(); } }
            gait.Tick(dt, model.position, model.eulerAngles.y, velocity, ground); Landed = false; for (int i = 0; i < 2; i++) if (gait.Limbs[i].Landed && moving) { Landed = true; LandedAt = gait.Limbs[i].Pos; }
            moveW = Mathf.MoveTowards(moveW, moving ? 1 : 0, dt * (moving ? 6f : 3f)); var p = shown;
            if (moveW > .001f) p = BodyPose.Lerp(p, Walking(speed), moveW * (poseName is "sit" or "lie" ? 0 : 1));
            if (gestureLeft > 0) { gestureLeft -= dt; if (gestureLeft <= 0) gestureTo = 0; }
            gestureW = Mathf.MoveTowards(gestureW, gestureTo, dt * 3.4f);
            if (gestureW > .001f)
            {
                gesturePhase = Mathf.Repeat(gesturePhase + dt * gestureRate, 1f); float k = gestureCycle ? .5f - .5f * Mathf.Cos(gesturePhase * 2 * Mathf.PI) : 0; if (gestureCycle) k = k * k; var g = gestureCycle ? BodyPose.Lerp(gestureA, gestureB, k) : gestureA;
                var sunk = p.Hip - g.Hip; g.HandL += sunk; g.HandR += sunk; g.Hip = p.Hip; g.HipRot = p.HipRot; g.FootL = p.FootL; g.FootR = p.FootR; g.FootTurnL = p.FootTurnL; g.FootTurnR = p.FootTurnR; g.KneeL = p.KneeL; g.KneeR = p.KneeR; p = BodyPose.Lerp(p, g, Qx.Smooth(gestureW));
            }
            float br = Mathf.Sin(clock * 1.55f), slow = Mathf.Sin(clock * .37f) + .5f * Mathf.Sin(clock * .83f + 1.7f); p.SpineRot.x += br * .7f; p.HandL.y += br * .004f; p.HandR.y += br * .0035f; p.Hip.x += slow * .006f; p.HeadRot += new Vector3(slow * .8f, Mathf.Sin(clock * .29f + 2f) * 1.6f, slow * .7f);
            var want = LookAt.HasValue ? LookAngles(LookAt.Value) : Vector2.zero; bool canLook = LookAt.HasValue && Mathf.Abs(want.y) < LookLimit + 45f; lookW = Mathf.MoveTowards(lookW, canLook ? 1 : 0, dt * 2.2f);
            if (canLook) { want.x = Mathf.Clamp(want.x, -34f, 38f); want.y = Mathf.Clamp(want.y, -LookLimit, LookLimit); look = Vector2.Lerp(look, want, Qx.K(6.5f, dt)); }
            Apply(p, moveW, look * Qx.Smooth(lookW), lookW > 0);
        }

        BodyPose Walking(float speed)
        {
            var p = Poses.Get("stand"); float amt = Mathf.Clamp01(speed / 1.4f), c = gait.Clock * 2 * Mathf.PI, s = Mathf.Sin(c + .5f), run = Mathf.Clamp01((speed - 2.2f) / 1.6f); p.HipRot = new Vector3(3f + 6 * run, s * 5f * amt, Mathf.Sin(c) * 2.2f * amt); p.SpineRot = new Vector3(2.5f + 7 * run, -s * 8f * amt, -Mathf.Sin(c) * 2f * amt); p.NeckRot = Vector3.zero; p.HeadRot = new Vector3(-2 - 4 * run, s * 2f, 0);
            p.Hip = new Vector3(Mathf.Sin(c) * -.018f * amt, -.034f - .018f * Mathf.Cos(2 * c) * amt - .03f * run, .01f); float sw = Mathf.Lerp(.12f, .24f, run) * amt, up = .17f * run;
            p.HandL = new Vector3(-.225f + .03f * run, .885f + up + Mathf.Max(0, s) * .06f, .05f + s * sw); p.HandR = new Vector3(.225f - .03f * run, .885f + up + Mathf.Max(0, -s) * .06f, .05f - s * sw);
            p.FingersL = new Vector3(.05f, -1 + run, .25f + run); p.FingersR = new Vector3(-.05f, -1 + run, .25f + run); p.CurlL = p.CurlR = .3f + .35f * run; p.FootTurnL = new(Pitch(0), -5); p.FootTurnR = new(Pitch(1), 5); p.KneeL = p.KneeR = 0; return p;
        }
        float Pitch(int i) { ref var l = ref gait.Limbs[i]; if (!l.Swing) return Mathf.Max(0, Vector3.Dot(Map.Model.position - l.Pos, Map.Model.forward) / Map.Scale - .12f) * 150f; return l.T < .45f ? Mathf.Lerp(38f, 0, l.T / .45f) : Mathf.Lerp(0, -20f, (l.T - .45f) / .55f); }

        void Apply(in BodyPose p, float stepW, Vector2 lookAdd, bool looking = false)
        {
            var m = Map.Model; float k = Map.Scale; var rot = m.rotation;
            if (Map.Has(Bone.Hips)) { Map.Place(Bone.Hips, Map.Rest(Bone.Hips) + p.Hip * k); Map.Rotate(Bone.Hips, E(p.HipRot)); }
            bool up = Map.Has(Bone.UpperChest); Map.Rotate(Bone.Spine, E(p.SpineRot * .34f)); Map.Rotate(Bone.Chest, E(p.SpineRot * (up ? .36f : .66f))); Map.Rotate(Bone.UpperChest, E(p.SpineRot * .30f));
            // A look replaces the head's own yaw; the body keeps its attitude.
            var n = p.NeckRot; var h = p.HeadRot; if (looking) { var body = p.HipRot + p.SpineRot; float w = lookW > 0 ? Qx.Smooth(lookW) : 1f; n = Vector3.Lerp(n, new Vector3((lookAdd.x - body.x * w) * .35f, (lookAdd.y - body.y * w) * .4f, n.z), w); h = Vector3.Lerp(h, new Vector3((lookAdd.x - body.x * w) * .65f, (lookAdd.y - body.y * w) * .6f, h.z), w); }
            Map.Rotate(Bone.Neck, E(n)); Map.Rotate(Bone.Head, E(h)); Map.Restore(Bone.ClavL); Map.Restore(Bone.ClavR);
            for (int s = 0; s < 2; s++)
            {
                var foot = s == 0 ? p.FootL : p.FootR; var turn = s == 0 ? p.FootTurnL : p.FootTurnR; var w = m.TransformPoint(foot * k); if (stepW > 0) w = Vector3.Lerp(w, gait.Limbs[s].Pos, stepW);
                // The ankle rises and moves forward when the heel lifts: the ball of the foot is the pivot.
                float pr = turn.x * Mathf.Deg2Rad, ball = .12f * k; var fwd = rot * Qx.Yaw(turn.y) * Vector3.forward; w += Vector3.up * (Map.AnkleHeight * Mathf.Cos(pr) + Mathf.Max(0, Mathf.Sin(pr)) * ball) + fwd * (ball * (1 - Mathf.Cos(pr)) * Mathf.Sign(pr));
                var hip = Map.Has(Bone.Leg1L + s) ? Map[Bone.Leg1L + s].position : m.position; float kn = s == 0 ? -p.KneeL : p.KneeR; Map.ReachFoot(s, w, hip + rot * new Vector3(kn + (s == 0 ? -.06f : .06f), -.2f, 1f) * k * 2f); Map.Orient(Bone.FootL + s, rot * Qx.Euler(turn.x, turn.y, 0)); if (turn.x > 0) Map.Rotate(Bone.ToeL + s, Qx.Euler(-turn.x * .8f, 0, 0)); else Map.Restore(Bone.ToeL + s);
                var hand = s == 0 ? p.HandL : p.HandR; var el = s == 0 ? p.ElbowL : p.ElbowR; var sh = Map.Has(Bone.Arm1L + s) ? Map[Bone.Arm1L + s].position : m.position; Map.ReachHand(s, m.TransformPoint(hand * k), sh + rot * el * k);
                Map.OrientHand(s, rot * (s == 0 ? p.FingersL : p.FingersR), rot * (s == 0 ? p.BackL : p.BackR)); float c = s == 0 ? p.CurlL : p.CurlR; if (c < 0) Map.Point(s); else Map.Curl(s, c);
            }
        }
        static Quaternion E(Vector3 v) => Qx.Euler(v.x, v.y, v.z);
    }
}
