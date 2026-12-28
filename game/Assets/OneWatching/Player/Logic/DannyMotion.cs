using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.PlayerLogic
{
    /// <summary>One moment of a body. Metres on the 1.75 m skeleton, character axes (x right, y up, z forward), angles (forward, right, roll).</summary>
    public struct BodyFrame
    {
        public Vector3 Hip, HipRot, Spine, Head, HandL, HandR, ElbowL, ElbowR, FingersL, FingersR, BackL, BackR, FootL, FootR; public float CurlL, CurlR, PitchL, PitchR, TurnL, TurnR, KneeL, KneeR;
        static Vector3 L(Vector3 a, Vector3 b, float k) => a + (b - a) * k; static float L(float a, float b, float k) => a + (b - a) * k;
        public static BodyFrame Mix(in BodyFrame a, in BodyFrame b, float k)
        {
            if (k <= 0f) return a; if (k >= 1f) return b; var r = Upper(a, b, k); r.Hip = L(a.Hip, b.Hip, k); r.HipRot = L(a.HipRot, b.HipRot, k); r.FootL = L(a.FootL, b.FootL, k); r.FootR = L(a.FootR, b.FootR, k);
            r.PitchL = L(a.PitchL, b.PitchL, k); r.PitchR = L(a.PitchR, b.PitchR, k); r.TurnL = L(a.TurnL, b.TurnL, k); r.TurnR = L(a.TurnR, b.TurnR, k); r.KneeL = L(a.KneeL, b.KneeL, k); r.KneeR = L(a.KneeR, b.KneeR, k); return r;
        }
        /// <summary>Arms, back and head of b over the legs of a.</summary>
        public static BodyFrame Upper(in BodyFrame a, in BodyFrame b, float k) { var r = Right(Left(a, b, k), b, k); r.Spine = L(a.Spine, b.Spine, k); r.Head = L(a.Head, b.Head, k); return r; }
        public static BodyFrame Left(in BodyFrame a, in BodyFrame b, float k) { var r = a; r.HandL = L(a.HandL, b.HandL, k); r.ElbowL = L(a.ElbowL, b.ElbowL, k); r.FingersL = L(a.FingersL, b.FingersL, k); r.BackL = L(a.BackL, b.BackL, k); r.CurlL = L(a.CurlL, b.CurlL, k); return r; }
        public static BodyFrame Right(in BodyFrame a, in BodyFrame b, float k) { var r = a; r.HandR = L(a.HandR, b.HandR, k); r.ElbowR = L(a.ElbowR, b.ElbowR, k); r.FingersR = L(a.FingersR, b.FingersR, k); r.BackR = L(a.BackR, b.BackR, k); r.CurlR = L(a.CurlR, b.CurlR, k); return r; }
        static Vector3 P(Vector3 v) => new(-v.x, v.y, v.z); static Vector3 A(Vector3 v) => new(v.x, -v.y, -v.z);
        public BodyFrame Mirror() => new()
        {
            Hip = P(Hip), HipRot = A(HipRot), Spine = A(Spine), Head = A(Head), HandL = P(HandR), HandR = P(HandL), ElbowL = P(ElbowR), ElbowR = P(ElbowL), FingersL = P(FingersR), FingersR = P(FingersL), BackL = P(BackR), BackR = P(BackL), FootL = P(FootR), FootR = P(FootL),
            CurlL = CurlR, CurlR = CurlL, PitchL = PitchR, PitchR = PitchL, TurnL = -TurnR, TurnR = -TurnL, KneeL = -KneeR, KneeR = -KneeL
        };
        /// <summary>Moves the hands with the chest when a pose made for standing is used lower down.</summary>
        public BodyFrame HandsBy(Vector3 d) { var r = this; r.HandL += d; r.HandR += d; return r; }
    }

    /// <summary>Something Danny does when the story asks. Body acts replace the legs too; the others go over whatever he is doing.</summary>
    public sealed class DannyAct { public BodyFrame A, B; public float Seconds, Rate, Smile, Fade = 0.3f; public bool Body, HeadOnly, LookAtCamera, Phone, /** a call: along the cheek, not sideways */ Upright, Voice, KeepHead, /** only what his face does: over everything, and it goes by itself */ FaceOnly, /** a recorded movement of this name is better */ StandIn; /** of the face: pain, weeping, fear, mouth open */ public Vector4 Face; }

    /// <summary>How Danny stands, walks and fidgets. A tired tall kid in a hoodie: shoulders forward, hands that need something to do.</summary>
    public static class DannyActs
    {
        static Vector3 V(float x, float y, float z) => new(x, y, z);
        public static readonly BodyFrame Stand = new()
        {
            Hip = V(-.026f, -.014f, 0f), HipRot = V(-1f, 4f, 3f), Spine = V(6f, -5f, -4f), Head = V(-4f, 2f, 2f), HandL = V(-.225f, .872f, .03f), HandR = V(.215f, .885f, .06f), ElbowL = V(-.45f, -.2f, -1f), ElbowR = V(.55f, -.2f, -1f),
            FingersL = V(.10f, -1f, .18f), FingersR = V(-.14f, -1f, .30f), BackL = V(-1f, 0f, .35f), BackR = V(1f, 0f, .45f), FootL = V(-.095f, 0f, -.01f), FootR = V(.125f, 0f, .075f), TurnL = -7f, TurnR = 16f, CurlL = .28f, CurlR = .36f, KneeL = -.10f, KneeR = .22f
        };
        public static readonly BodyFrame Crouch = Low();
        static BodyFrame Low()
        {
            var p = Stand; p.Hip = V(0f, -.40f, -.10f); p.HipRot = V(18f, 4f, 0f); p.Spine = V(24f, -4f, 0f); p.Head = V(-34f, 0f, 2f); p.HandL = V(-.17f, .66f, .36f); p.HandR = V(.18f, .74f, .33f); p.ElbowL = V(-.7f, -.4f, -.6f); p.ElbowR = V(.7f, -.4f, -.6f); p.FingersL = V(.25f, -.45f, 1f); p.FingersR = V(-.25f, -.2f, 1f); p.BackL = V(-.5f, .8f, .2f); p.BackR = V(.5f, .8f, .2f);
            p.FootL = V(-.13f, 0f, .16f); p.FootR = V(.13f, 0f, -.24f); p.PitchR = 44f; p.TurnR = 10f; p.KneeL = -.25f; p.KneeR = .30f; return p;
        }

        /// <summary>One moment of walking. Feet move back exactly as fast as the body moves on, so they never slide.</summary>
        /// <param name="phase">0..1, left foot lands at 0, right at 0.5 (the Gait of the controller)</param><param name="dir">walking direction in body space, flat, unit</param>
        public static BodyFrame Walk(float phase, float speed, float crouch, Vector3 dir)
        {
            float run = Mathf.InverseLerp(2.7f, 4.4f, speed), stride = 2f * Gait.StepLength(speed), stance = Mathf.Lerp(.62f, .36f, speed / 4f), c1 = Mathf.Cos(phase * 2f * Mathf.PI), s1 = Mathf.Sin(phase * 2f * Mathf.PI), c2 = Mathf.Cos(phase * 4f * Mathf.PI), pace = Mathf.Clamp01(speed / 2.2f); bool back = dir.z < -.35f;
            var p = BodyFrame.Mix(Stand, Crouch, crouch); p.Hip = V(-.018f * s1 * pace, Mathf.Lerp(-.012f - .006f * pace - .034f * run, -.30f, crouch) - (.012f + .018f * run) * pace * c2, .01f + .02f * run); p.HipRot = V(Mathf.Lerp(3f + 5f * run, 16f, crouch) * (back ? -.3f : 1f), 5f * c1 * pace, -2.4f * s1 * pace);
            p.Spine = V(Mathf.Lerp(6f + 11f * run, 24f, crouch) * (back ? .4f : 1f), -9f * c1 * pace * (1f + .5f * run), 1.8f * s1 * pace); p.Head = V(Mathf.Lerp(-6f - 11f * run, -34f, crouch), 3.5f * c1 * pace, 0f);
            Foot(phase, stance, stride, run, crouch, dir, -1f, out p.FootL, out p.PitchL); Foot(Mathf.Repeat(phase + .5f, 1f), stance, stride, run, crouch, dir, 1f, out p.FootR, out p.PitchR); p.TurnL = -5f; p.TurnR = 6f; p.KneeL = -.06f; p.KneeR = .06f;
            float sw = Mathf.Lerp(.15f, .20f, run) * pace * (1f - .6f * crouch), y = Mathf.Lerp(.885f, 1.10f, run), z = Mathf.Lerp(.05f, .13f, run), bend = Mathf.Lerp(.05f, .09f, run);
            var l = V(-.235f + .03f * run, y - bend * c1 * .5f + .02f, z - sw * c1); var r = V(.235f - .03f * run, y + bend * c1 * .5f + .02f, z + sw * c1); p.HandL = l + (p.HandL - l) * crouch; p.HandR = r + (p.HandR - r) * crouch; p.CurlL = p.CurlR = .34f + .36f * run;
            var fl = V(.12f, -1f + 1.15f * run, .30f + .75f * run); var fr = V(-.12f, -1f + 1.15f * run, .30f + .75f * run); p.FingersL = fl + (p.FingersL - fl) * crouch; p.FingersR = fr + (p.FingersR - fr) * crouch; p.ElbowL = V(-.4f, -.3f, -1f); p.ElbowR = V(.4f, -.3f, -1f); return p;
        }
        static void Foot(float t, float stance, float stride, float run, float crouch, Vector3 dir, float side, out Vector3 pos, out float pitch)
        {
            float half = stance * stride * .5f, d, lift = 0f, sign = dir.z < -.35f ? -1f : 1f;
            if (t < stance) { float k = t / stance; d = half - t * stride; pitch = k < .14f ? Mathf.Lerp(-16f, 0f, k / .14f) : 46f * Ease.S(Mathf.InverseLerp(.62f, 1f, k)); }
            else { float u = (t - stance) / (1f - stance); d = Mathf.Lerp(-half, half, Ease.S(u)); lift = Mathf.Sin(Mathf.PI * u) * Mathf.Lerp(.055f, .17f, run); pitch = u < .5f ? Mathf.Lerp(46f, 8f + 34f * run, Ease.S(u / .5f)) : Mathf.Lerp(8f + 34f * run, -16f, Ease.S((u - .5f) / .5f)); }
            pitch *= 1f - .35f * crouch; if (sign < 0f) pitch = Mathf.Max(0f, 20f - pitch * .3f); pos = V(side * Mathf.Lerp(.088f, .115f, crouch), lift, 0f) + dir * d;
        }

        static readonly Dictionary<string, DannyAct> acts = Build();
        public static IEnumerable<string> Names => acts.Keys;
        public static DannyAct Get(string name) => name != null && acts.TryGetValue(name, out var a) ? a : null;
        static Dictionary<string, DannyAct> Build()
        {
            var d = new Dictionary<string, DannyAct>(System.StringComparer.OrdinalIgnoreCase); BodyFrame s = Stand, p;
            DannyAct Add(string n, BodyFrame a, BodyFrame? b = null, float seconds = 0f, float rate = 0f, float smile = 0f) => d[n] = new DannyAct { A = a, B = b ?? a, Seconds = seconds, Rate = rate, Smile = smile };
            static void R(ref BodyFrame f, Vector3 hand, Vector3 elbow, Vector3 fingers, Vector3 back, float curl) { f.HandR = hand; f.ElbowR = elbow; f.FingersR = fingers; f.BackR = back; f.CurlR = curl; }
            static void Lf(ref BodyFrame f, Vector3 hand, Vector3 elbow, Vector3 fingers, Vector3 back, float curl) { f.HandL = hand; f.ElbowL = elbow; f.FingersL = fingers; f.BackL = back; f.CurlL = curl; }

            // held things, used by the controller
            p = s; R(ref p, V(.17f, 1.10f, .33f), V(.45f, -1f, -.4f), V(-.10f, .02f, 1f), V(.95f, .30f, 0f), .84f); p.Spine = V(6f, -7f, -2f); Add("torch", p);
            p = s; R(ref p, V(.18f, 1.02f, .30f), V(.45f, -1f, -.5f), V(-.30f, .15f, 1f), V(.85f, -.55f, 0f), .52f); Add("carry_one", p);
            p = s; R(ref p, V(.165f, .98f, .33f), V(.6f, -.8f, -.4f), V(-.45f, .05f, 1f), V(.85f, -.5f, .1f), .34f); Lf(ref p, V(-.165f, .98f, .33f), V(-.6f, -.8f, -.4f), V(.45f, .05f, 1f), V(-.85f, -.5f, .1f), .34f); p.Spine = V(-2f, 0f, 0f); Add("carry_two", p);
            // On a plinth he copies them: chest out, one hand on the hip, chin where a price tag would hang.
            p = s; p.Spine = V(-2f, -8f, -5f); p.Head = V(-5f, 12f, 0f); R(ref p, V(.205f, 1.02f, .05f), V(1f, -.1f, -.3f), V(-.8f, -.55f, .2f), V(.5f, .3f, .8f), .25f); Add("plinth", p).Body = true;

            // what he does with his hands
            p = s; R(ref p, V(.335f, 1.13f, .19f), V(.35f, -1f, -.3f), V(.55f, .25f, .8f), V(.1f, -1f, .2f), .16f); Lf(ref p, V(-.325f, 1.10f, .21f), V(-.35f, -1f, -.3f), V(-.55f, .2f, .8f), V(-.1f, -1f, .2f), .18f); p.Head = V(4f, 5f, 11f); p.Spine = V(2f, 0f, 3f); Add("shrug", p, null, 1.15f).Fade = .2f;
            var q = p; q = s; R(ref q, V(.30f, 1.24f, .29f), V(.5f, -1f, -.2f), V(.30f, .7f, .7f), V(.5f, .1f, -.85f), .10f); Lf(ref q, V(-.22f, 1.06f, .30f), V(-.5f, -1f, -.3f), V(-.2f, .3f, 1f), V(-.3f, -.95f, .1f), .22f); q.Spine = V(0f, 6f, -2f); q.Head = V(-6f, -5f, 4f);
            p = q.Mirror(); p.HandR.y += .05f; p.CurlR = .5f; var talk = Add("talk_big", q, p, 9f, .55f, .45f); talk.Voice = talk.KeepHead = true;
            Add("look_at_camera", s, null, 2.4f).LookAtCamera = true; d["look_at_camera"].HeadOnly = true;
            Add("smile_on", s, null, 4.5f, 0f, 1f).HeadOnly = true; Add("smile_soft", s, null, 5f, 0f, .42f).HeadOnly = true;
            void Face(string n, float seconds, Vector4 f) { var a = Add(n, s, null, seconds); a.FaceOnly = true; a.Face = f; } Face("pain_on", 2.4f, new Vector4(1f, 0f, 0f, .15f)); Face("cry_on", 12f, new Vector4(0f, 1f, 0f, 0f)); Face("face_off", .01f, default);
            // For the lens, beside the mascot. The fingers of a pose bend together, so the first is a point and not yet a pistol.
            p = s; R(ref p, V(.185f, 1.20f, .30f), V(.7f, -1f, -.3f), V(-.10f, .12f, 1f), V(.95f, .25f, 0f), .34f); Lf(ref p, V(-.205f, 1.12f, .29f), V(-.7f, -1f, -.3f), V(.10f, .10f, 1f), V(-.95f, .25f, 0f), .34f); p.Spine = V(-3f, -9f, -5f); p.Head = V(-3f, 5f, 8f); q = p; q.HandR.y += .02f; q.HandR.z -= .02f; q.FingersR.y = .3f; var guns = Add("pose_finger_guns", p, q, 0f, .4f, .6f); guns.LookAtCamera = guns.StandIn = true;
            p = s; R(ref p, V(.135f, 1.44f, .115f), V(.9f, -1f, .1f), V(-.12f, 1f, -.18f), V(.85f, .1f, .5f), .14f); Lf(ref p, V(-.135f, 1.43f, .115f), V(-.9f, -1f, .1f), V(.12f, 1f, -.18f), V(-.85f, .1f, .5f), .14f); p.Spine = V(-4f, 0f, 1f); p.Head = V(-5f, 0f, 2f); var shocked = Add("pose_shocked", p); shocked.LookAtCamera = shocked.StandIn = true; shocked.Face = new Vector4(0f, 0f, .6f, .8f);
            var own = Add("pose_stand", s); own.LookAtCamera = own.StandIn = true;
            // The phone is held sideways by both ends, low enough that his face stays free. It is where PhoneHold puts it from the right hand.
            p = s; PhoneHold.AtTheEnd(V(0f, 1.185f, .295f), Ease.Rot(42f, 0f, 0f), out var end, out var fi, out var ba); R(ref p, end, V(.6f, -1f, -.1f), fi, ba, .47f); Lf(ref p, V(-end.x, end.y, end.z), V(-.6f, -1f, -.1f), V(-fi.x, fi.y, fi.z), V(-ba.x, ba.y, ba.z), .47f); p.Head = V(22f, 0f, 2f); p.Spine = V(9f, 0f, -2f); q = p; q.HandR.y += .004f; q.HandL.y += .004f; q.CurlR = .41f; Add("check_phone", p, q, 3.2f, 1.7f).Phone = true;
            p = s; R(ref p, V(.075f, 1.17f, .285f), V(.6f, -1f, -.1f), V(-.28f, .85f, .5f), V(.25f, -.35f, .9f), .46f); p.Head = V(24f, 3f, 2f); p.Spine = V(10f, -4f, -2f); Lf(ref p, V(-.09f, 1.15f, .28f), V(-.6f, -1f, -.1f), V(.45f, .8f, .45f), V(-.25f, -.35f, .9f), .40f); Add("look_at_photo", p);
            p = s; R(ref p, V(.128f, 1.435f, .060f), V(.55f, -1f, .35f), V(-.16f, .97f, -.16f), V(.95f, .15f, .25f), .50f); Lf(ref p, V(-.05f, 1.10f, .20f), V(-.7f, -.9f, 0f), V(.9f, .2f, .1f), V(-.15f, .1f, 1f), .3f); p.Head = V(8f, -8f, -8f); Add("phone_ear", p).Phone = true; d["phone_ear"].Upright = true;
            p = s; R(ref p, V(.16f, 1.05f, .24f), V(.6f, -1f, -.1f), V(-.6f, .3f, .7f), V(.4f, .8f, .1f), .62f); Lf(ref p, V(-.10f, 1.03f, .24f), V(-.6f, -1f, -.3f), V(.7f, .1f, .7f), V(-.5f, -.8f, .2f), .3f); q = p; R(ref q, V(.075f, 1.455f, .175f), V(.7f, -1f, .1f), V(-.55f, .75f, -.35f), V(.4f, .4f, .8f), .60f); q.Head = V(6f, 0f, -3f); Add("eat_popcorn", p, q, 2.6f, .75f, .25f);
            p = s; R(ref p, V(.10f, 1.47f, .34f), V(.6f, -1f, 0f), V(-.05f, .55f, .85f), V(.1f, .85f, -.5f), .50f); p.Head = V(-10f, 0f, 3f); p.Spine = V(2f, -10f, 0f); q = p; q.HandR.z += .055f; q.HandR.y += .015f; Add("tap_camera", p, q, 1.5f, 2.6f);
            p = s; R(ref p, V(.12f, 1.38f, .33f), V(.6f, -1f, 0f), V(-.1f, .45f, .9f), V(.1f, .9f, -.4f), .80f); p.Head = V(4f, 4f, 4f); q = p; q.HandR.z += .045f; Add("tap_glass", p, q, 1.3f, 3f);
            p = s; p.Hip = V(0f, -.07f, .10f); p.HipRot = V(12f, 0f, 0f); p.Spine = V(14f, 0f, 0f); p.Head = V(-14f, 0f, 0f); R(ref p, V(.16f, 1.10f, .50f), V(.7f, -.7f, 0f), V(-.1f, .95f, .25f), V(0f, .2f, -1f), .10f); Lf(ref p, V(-.17f, 1.08f, .50f), V(-.7f, -.7f, 0f), V(.1f, .95f, .25f), V(0f, .2f, -1f), .10f); p.FootL = V(-.10f, 0f, .24f); p.FootR = V(.11f, 0f, -.26f); p.PitchR = 38f; Add("push_door", p, null, .42f).Body = true; d["push_door"].Fade = .13f;

            // in passing, with the sole: a door that does not shut
            p = s; q = s; q.Hip = V(-.055f, -.025f, -.035f); q.HipRot = V(-7f, 8f, 5f); q.Spine = V(11f, -8f, -6f); q.Head = V(2f, 4f, 2f); q.FootR = V(.115f, .34f, .47f); q.PitchR = -24f; q.TurnR = 5f; q.KneeR = .18f; q.HandL.x -= .07f; q.HandL.y += .09f; q.HandL.z += .10f; q.HandR.x += .08f; q.HandR.y += .06f; q.HandR.z -= .10f; Add("foot_push", p, q, .8f, 1.25f).Body = true; d["foot_push"].Fade = .1f;

            // sitting
            p = s; p.Hip = V(0f, -.42f, -.04f); p.HipRot = V(-6f, 0f, 0f); p.Spine = V(17f, 0f, 0f); p.Head = V(-10f, 0f, 1f); p.FootL = V(-.14f, 0f, .36f); p.FootR = V(.13f, 0f, .27f); p.PitchR = 16f; p.TurnL = -8f; p.TurnR = 10f; p.KneeL = -.10f; p.KneeR = .10f;
            /* flat on the desk: higher, the cuffs stand in the lower edge of the webcam's picture */ R(ref p, V(.14f, .735f, .385f), V(.8f, -.8f, -.3f), V(-.18f, -.06f, 1f), V(.1f, 1f, .1f), .24f); Lf(ref p, V(-.15f, .735f, .375f), V(-.8f, -.8f, -.3f), V(.18f, -.06f, 1f), V(-.1f, 1f, .1f), .28f); var sit = p; Add("sit_desk", sit).Body = true;
            q = sit; R(ref q, V(.20f, .88f, .46f), V(.7f, -.7f, 0f), V(-.05f, .05f, 1f), V(.2f, 1f, 0f), .30f); q.Spine = V(24f, -8f, 0f); Add("desk_reach", q, null, .95f);
            q = sit; R(ref q, V(.09f, 1.02f, .40f), V(.7f, -.6f, 0f), V(-.2f, .3f, 1f), V(.1f, 1f, -.2f), .20f); p = q; p.HandR = V(.09f, .80f, .33f); p.FingersR = V(-.2f, -.05f, 1f); p.Head = V(8f, 0f, 0f); Add("close_laptop", q, p, 1.3f, .38f);
            p = sit; R(ref p, V(.13f, .84f, .30f), V(.8f, -.6f, -.2f), V(-.4f, .1f, .9f), V(.3f, .9f, 0f), .55f); q = p; R(ref q, V(.06f, 1.02f, .20f), V(.8f, -.8f, 0f), V(-.6f, .7f, -.2f), V(.3f, .5f, .8f), .55f); q.Spine = V(22f, 0f, 0f); q.Head = V(6f, 0f, 0f); Add("sit_eat", p, q, 0f, .42f, .15f).Body = true;

            // the whole body
            p = s; p.Spine = V(-5f, 0f, 3f); p.Head = V(-12f, 16f, 8f); R(ref p, V(.23f, 1.02f, .17f), V(.5f, -.6f, -1f), V(-.1f, .5f, .9f), V(.9f, .2f, 0f), .12f); Lf(ref p, V(-.23f, 1.04f, .15f), V(-.5f, -.6f, -1f), V(.1f, .5f, .9f), V(-.9f, .2f, 0f), .12f); p.FootL = V(-.08f, 0f, -.02f); p.FootR = V(.08f, 0f, .02f); p.TurnL = -3f; p.TurnR = 3f; p.Hip = V(0f, 0f, -.02f); Add("hugged", p, null, 0f, 0f, .3f).Body = true;
            p = s; p.Hip = V(0f, -.795f, 0f); p.HipRot = V(86f, 0f, 0f); p.Spine = V(-10f, 0f, 0f); p.Head = V(-26f, 0f, 6f); R(ref p, V(.25f, .05f, .50f), V(1f, .1f, -.4f), V(-.25f, 0f, 1f), V(0f, 1f, 0f), .06f); Lf(ref p, V(-.27f, .05f, .44f), V(-1f, .1f, -.4f), V(.25f, 0f, 1f), V(0f, 1f, 0f), .06f); p.FootL = V(-.12f, 0f, -.93f); p.FootR = V(.13f, 0f, -.91f); p.PitchL = 88f; p.PitchR = 88f; p.TurnL = -10f; p.TurnR = 12f; Add("lie_front", p).Body = true;
            p = s; p.Hip = V(0f, -.10f, -.10f); p.HipRot = V(-14f, 0f, 0f); p.Spine = V(34f, 0f, 0f); p.Head = V(6f, 0f, 0f); p.FootL = V(-.09f, .42f, .24f); p.FootR = V(.09f, .44f, .22f); p.PitchL = 20f; p.PitchR = 24f; R(ref p, V(.13f, .78f, .30f), V(1f, -.2f, 0f), V(-.8f, -.2f, .3f), V(.2f, .2f, 1f), .5f); Lf(ref p, V(-.13f, .80f, .30f), V(-1f, -.2f, 0f), V(.8f, -.2f, .3f), V(-.2f, .2f, 1f), .5f); Add("cannonball", p, null, .95f, 0f, 1f).Body = true; d["cannonball"].Fade = .14f;
            p = s; p.Hip = V(0f, -.13f, -.09f); p.HipRot = V(14f, 14f, 0f); p.Spine = V(18f, -10f, 0f); p.Head = V(-26f, -4f, 0f); R(ref p, V(.19f, 1.00f, .33f), V(.9f, -.4f, -.3f), V(-.15f, -.05f, 1f), V(.1f, 1f, -.1f), .86f); Lf(ref p, V(-.19f, 1.00f, .33f), V(-.9f, -.4f, -.3f), V(.15f, -.05f, 1f), V(-.1f, 1f, -.1f), .86f); p.FootL = V(-.05f, .11f, .10f); p.FootR = V(.07f, .11f, -.20f); p.TurnL = -4f; p.TurnR = 34f; Add("ride_scooter", p, null, 0f, 0f, .7f).Body = true;
            p = s; p.Hip = V(0f, -.17f, -.04f); p.HipRot = V(4f, 52f, 0f); p.Spine = V(10f, -26f, 4f); p.Head = V(-6f, -24f, 0f); R(ref p, V(.38f, 1.24f, -.14f), V(.3f, -1f, -.3f), V(.9f, .2f, -.3f), V(0f, 1f, .1f), .10f); Lf(ref p, V(-.36f, 1.18f, .24f), V(-.3f, -1f, -.3f), V(-.8f, .1f, .6f), V(0f, 1f, 0f), .10f); p.FootL = V(-.09f, 0f, .27f); p.FootR = V(.09f, 0f, -.27f); p.TurnL = 40f; p.TurnR = 58f; q = p; q.HandR.y -= .08f; q.HandL.y += .09f; q.Spine.z = -5f; Add("sock_slide", p, q, 0f, .8f, .9f).Body = true;
            // gone
            p = s; p.Hip = V(0f, -.78f, 0f); p.HipRot = V(18f, 0f, 84f); p.Spine = V(20f, 0f, 4f); p.Head = V(14f, 0f, 8f); R(ref p, V(.10f, .30f, .34f), V(0f, 1f, .2f), V(-.3f, -.6f, .7f), V(.2f, .8f, .4f), .3f); Lf(ref p, V(-.42f, .05f, .36f), V(0f, -.3f, 1f), V(-.4f, 0f, .9f), V(0f, 1f, 0f), .2f); p.FootL = V(.56f, .02f, -.10f); p.FootR = V(.50f, .14f, -.34f); p.PitchL = 40f; p.PitchR = 50f; Add("down", p).Body = true; d["down"].Face = new Vector4(.35f, 0f, 0f, .2f); d["down"].Fade = .7f;
            return d;
        }
    }

    /// <summary>What the body is told every frame.</summary>
    public struct BodyInput { public float Phase, Amount, Speed, Crouch, Turn, Volume, Effort, Panic, LookYaw, LookPitch, Voice; public Vector3 Dir; public bool Torch, CarryOne, CarryTwo, Posing, Dead; }

    /// <summary>Blends standing, walking, held things and acts into one frame.</summary>
    public sealed class DannyMotion
    {
        BodyFrame from, shown, stand = DannyActs.Stand, standFrom, standTo = DannyActs.Stand; float baseT = 1f, baseLen = .3f, shift = 6f, shiftT = 1f, time, actT, actPhase, actW, walkW, crouch, torch, one, two, lookY, lookP, lean, smile, blink = 3f, talk; int seed = 3; bool mirrored; DannyAct body, over; BodyFrame overShown; bool overLeaving; DannyAct feels, worn; float feelsT; /** of the face: pain, weeping, fear, mouth open */ public Vector4 Face { get; private set; }
        /// <summary>A body act is on: legs belong to the story.</summary>
        public bool Scripted => body != null; public bool Phone => (over != null && !overLeaving && over.Phone); public bool Upright => over != null && over.Upright; public float Smile => smile; public float Blink { get; private set; } public bool WantsCamera => over != null && !overLeaving && over.LookAtCamera || worn is { LookAtCamera: true }; public string Act { get; private set; }

        public bool Play(string name, float fade)
        {
            var a = DannyActs.Get(name); if (a == null) return false; if (a.FaceOnly) { feels = a; feelsT = a.Seconds; return true; } worn = null; Act = name; actPhase = 0f; actT = 0f;
            if (a.Body) { if (body != a) Base(a, fade > 0f ? Mathf.Max(fade, a.Fade) : 0f); if (over != null) overLeaving = true; bodyT = 0f; } else { over = a; overLeaving = false; if (fade <= 0f) actW = 1f; }
            return true;
        }
        float bodyT;
        void Base(DannyAct a, float fade) { from = shown; baseT = fade <= 0f ? 1f : 0f; baseLen = Mathf.Max(.01f, fade); body = a; }
        /// <summary>A recorded movement has the body. The face is still ours, and does what the act of that name does with it.</summary>
        public void Wear(string name) => worn = DannyActs.Get(name);
        public void Stop(float fade = .25f) { Act = null; worn = null; if (body != null) Base(null, Mathf.Max(.12f, fade)); overLeaving = true; if (fade <= 0f) { baseT = 1f; over = null; actW = 0f; } }

        public BodyFrame Tick(in BodyInput i, float dt)
        {
            time += dt; if (i.Dead && Act != "down") Play("down", .7f); else if (i.Posing && body == null && Act != "plinth") Play("plinth", .4f); else if (!i.Posing && Act == "plinth" || !i.Dead && Act == "down") Stop(.35f);
            crouch = Ease.To(crouch, i.Crouch, .03f, dt); walkW = Ease.To(walkW, Mathf.Clamp01(i.Amount * 3.2f), .05f, dt); lean = Ease.To(lean, Mathf.Clamp(i.Turn * .02f, -7f, 7f) * walkW, .12f, dt);
            // Nobody stands on both legs for long.
            shift -= dt; if (shift <= 0f && walkW < .05f) { mirrored = !mirrored; standFrom = stand; standTo = mirrored ? DannyActs.Stand.Mirror() : DannyActs.Stand; standTo.HandR.z += (Ease.Hash(seed++) - .5f) * .05f; standTo.Head.y += (Ease.Hash(seed++) - .5f) * 9f; shiftT = 0f; shift = 5f + 9f * Ease.Hash(seed++); }
            if (shiftT < 1f) { shiftT = Mathf.Min(1f, shiftT + dt / 1.1f); stand = BodyFrame.Mix(standFrom, standTo, Ease.S(shiftT)); }

            BodyFrame p; Vector3 chest0 = Chest(DannyActs.Stand);
            if (body == null) { p = BodyFrame.Mix(stand, DannyActs.Crouch, Ease.S(crouch)); if (walkW > .001f) p = BodyFrame.Mix(p, DannyActs.Walk(i.Phase, i.Speed, crouch, i.Dir), walkW); p.Spine.z += lean * .6f; p.HipRot.z += lean * .4f; }
            else { bodyT += dt; float c = body.Rate > 0f ? .5f - .5f * Mathf.Cos(bodyT * body.Rate * 2f * Mathf.PI) : 0f; p = BodyFrame.Mix(body.A, body.B, c); if (body.Seconds > 0f && bodyT > body.Seconds + body.Fade) Stop(.3f); }
            if (baseT < 1f) { baseT = Mathf.Min(1f, baseT + dt / baseLen); p = BodyFrame.Mix(from, p, Ease.S(baseT)); }
            shown = p; Vector3 by = Chest(p) - chest0;

            torch = Ease.To(torch, i.Torch && body == null ? 1f : 0f, .07f, dt); one = Ease.To(one, i.CarryOne ? 1f : 0f, .08f, dt); two = Ease.To(two, i.CarryTwo ? 1f : 0f, .08f, dt); float bob = Mathf.Cos(i.Phase * 4f * Mathf.PI) * walkW;
            if (torch > .001f) { var h = DannyActs.Get("torch").A.HandsBy(by); h.HandR.y += -.012f * bob - Mathf.Clamp(i.LookPitch, -30f, 30f) * .0035f; h.FingersR.y -= Mathf.Tan(Mathf.Clamp(i.LookPitch, -40f, 40f) * Mathf.Deg2Rad); p = BodyFrame.Right(p, h, torch); }
            if (one > .001f) p = BodyFrame.Right(p, DannyActs.Get("carry_one").A.HandsBy(by + Vector3.up * (-.01f * bob)), one);
            if (two > .001f) { var h = DannyActs.Get("carry_two").A.HandsBy(by + Vector3.up * (-.014f * bob)); p = BodyFrame.Right(BodyFrame.Left(p, h, two), h, two); p.Spine.x -= 7f * two; }

            // acts over the body
            float wantSmile = Mathf.Max(body?.Smile ?? 0f, worn?.Smile ?? 0f); Vector2 look = new(i.LookYaw, i.LookPitch); float lookW = body != null && over == null ? 0f : 1f;
            if (over != null)
            {
                actT += dt; if (over.Seconds > 0f && actT > over.Seconds) overLeaving = true; actW = Mathf.MoveTowards(actW, overLeaving ? 0f : 1f, dt / over.Fade); talk = Ease.To(talk, i.Voice, .09f, dt);
                actPhase += dt * over.Rate * (over.Voice ? Mathf.Lerp(.35f, 1.5f, talk) : 1f); float c = over.Rate > 0f ? .5f - .5f * Mathf.Cos(actPhase * 2f * Mathf.PI) : 0f; overShown = BodyFrame.Mix(over.A, over.B, c); if (!overLeaving) wantSmile = Mathf.Max(wantSmile, over.Smile);
                if (!over.HeadOnly) { bool seated = body != null && over.A.Hip.y < -.3f; var h = seated ? overShown : overShown.HandsBy(by); float k = Ease.S(actW); var head = p.Head; var u = BodyFrame.Upper(p, h, k); if (!seated) u.Spine += p.Spine * (.5f * k); if (over.KeepHead) u.Head = head + h.Head * (.6f * k); p = u; if (!over.KeepHead && !over.LookAtCamera) lookW *= 1f - k; }
                if (overLeaving && actW <= 0f) { over = null; if (body == null) Act = null; }
            }
            if (feels != null && (feelsT -= dt) <= 0f) feels = null; Vector4 want = Vector4.Max(Vector4.Max(body?.Face ?? default, worn?.Face ?? default), Vector4.Max(over != null && !overLeaving ? over.Face : default, feels?.Face ?? default)), f = Face; // pain is there at once, tears are not
            for (int k = 0; k < 4; k++) f[k] = Ease.To(f[k], want[k], k == 1 ? .5f : want[k] > f[k] ? .07f : .3f, dt); Face = f; smile = Ease.To(smile, wantSmile * (1f - i.Panic) * (1f - .8f * Mathf.Max(f.x, f.z)), .16f, dt);

            // breath, eyes, attention
            float deep = Mathf.Lerp(.9f, 3.2f, i.Effort); p.Spine.x -= i.Volume * deep * .6f; p.HandL.y += i.Volume * deep * .0025f; p.HandR.y += i.Volume * deep * .0025f; p.Head.x += i.Volume * deep * .35f; p.Spine.x += 5f * i.Panic; p.Head.z += Ease.Drift(time * .5f, 3f) * 1.4f; p.Head.y += Ease.Drift(time * .33f, 5f) * 2.2f;
            lookY = Ease.To(lookY, Mathf.Clamp(look.x, -62f, 62f) * lookW * (Mathf.Abs(look.x) > 130f ? 0f : 1f), .11f, dt); lookP = Ease.To(lookP, Mathf.Clamp(look.y, -34f, 34f) * lookW, .11f, dt); p.Head.y += lookY; p.Head.x += lookP; p.Spine.y += lookY * .14f;
            blink -= dt; Blink = blink < .16f ? Mathf.Sin(Mathf.Clamp01(blink / .16f) * Mathf.PI) : 0f; if (blink <= 0f) blink = Ease.Hash(seed++) > .86f ? .24f : Mathf.Lerp(1.6f, 5.2f, Ease.Hash(seed++)) * Mathf.Lerp(1f, .55f, i.Panic);
            return p;
        }
        /// <summary>Where the breastbone is in a frame, near enough to carry hands with it.</summary>
        static Vector3 Chest(in BodyFrame p) => p.Hip + Ease.Rot(p.HipRot.x, 0f, p.HipRot.z) * Ease.Rot(p.Spine.x * .6f, 0f, p.Spine.z * .6f) * new Vector3(0f, .38f, 0f);
    }

    /// <summary>Turns a frame into bone rotations for the shared skeleton. Rotations are relative to the T-pose, in character axes.</summary>
    public sealed class BodySolver
    {
        public const int Hips = 0, Spine = 1, Chest = 2, Upper = 3, Neck = 4, Head = 5, ClavL = 6, ArmL = 7, ForeL = 8, HandL = 9, ClavR = 10, ArmR = 11, ForeR = 12, HandR = 13, LegL = 14, ShinL = 15, FootL = 16, ToeL = 17, LegR = 18, ShinR = 19, FootR = 20, ToeR = 21, Count = 22;
        public static readonly string[] Names = { "Hips", "Spine", "Chest", "UpperChest", "Neck", "Head", "LeftShoulder", "LeftUpperArm", "LeftLowerArm", "LeftHand", "RightShoulder", "RightUpperArm", "RightLowerArm", "RightHand", "LeftUpperLeg", "LeftLowerLeg", "LeftFoot", "LeftToes", "RightUpperLeg", "RightLowerLeg", "RightFoot", "RightToes" };
        static readonly int[] parent = { -1, 0, 1, 2, 3, 4, 3, 6, 7, 8, 3, 10, 11, 12, 0, 14, 15, 16, 0, 18, 19, 20 };
        public readonly Vector3[] Rest = new Vector3[Count], Pos = new Vector3[Count]; public readonly Quaternion[] Rot = new Quaternion[Count]; float scale = 1f; const float BallZ = .123f, BallY = .065f;
        /// <summary>Joint positions in the rest pose, model space.</summary>
        public void SetRest(Vector3[] joints) { for (int i = 0; i < Count; i++) Rest[i] = joints[i]; scale = Mathf.Clamp(Rest[Hips].y / .90f, .3f, 2f); }

        void Follow(int b, Quaternion local) { int p = parent[b]; Rot[b] = Rot[p] * local; Pos[b] = Pos[p] + Rot[p] * (Rest[b] - Rest[p]); }
        static Quaternion E(Vector3 v) => Ease.Rot(v.x, v.y, v.z); static Quaternion One => new(0f, 0f, 0f, 1f);
        public void Solve(in BodyFrame f)
        {
            Vector3 aL = Ankle(f.FootL, f.PitchL, f.TurnL), aR = Ankle(f.FootR, f.PitchR, f.TurnR); Rot[Hips] = E(f.HipRot); Pos[Hips] = Rest[Hips] + f.Hip * scale;
            // The hips come down before a knee is ever locked straight.
            float drop = Mathf.Max(Over(LegL, aL), Over(LegR, aR)); Pos[Hips].y -= Mathf.Min(drop, .16f * scale);
            Follow(Spine, E(f.Spine * .30f)); Follow(Chest, E(f.Spine * .35f)); Follow(Upper, E(f.Spine * .35f)); Follow(Neck, E(f.Head * .4f)); Follow(Head, E(f.Head * .6f));
            Arm(ClavL, f.HandL * scale, f.ElbowL, f.FingersL, f.BackL, -1f); Arm(ClavR, f.HandR * scale, f.ElbowR, f.FingersR, f.BackR, 1f); Leg(LegL, aL, f.PitchL, f.TurnL, f.KneeL); Leg(LegR, aR, f.PitchR, f.TurnR, f.KneeR);
        }
        Vector3 Ankle(Vector3 foot, float pitch, float turn)
        {
            float r = pitch * Mathf.Deg2Rad, c = Mathf.Cos(r), s = Mathf.Sin(r); Vector3 up = pitch > 0f ? new Vector3(0f, .03f + BallY * c + BallZ * s, BallZ - BallZ * c + BallY * s) : new Vector3(0f, .095f - .04f * s * .5f, 0f); return (foot + Ease.Rot(0f, turn, 0f) * up) * scale;
        }
        float Len(int a) => Vector3.Distance(Rest[a], Rest[a + 1]) + Vector3.Distance(Rest[a + 1], Rest[a + 2]);
        float Over(int leg, Vector3 ankle) { Vector3 hip = Pos[Hips] + Rot[Hips] * (Rest[leg] - Rest[Hips]), d = hip - ankle; float L = Len(leg) * .975f, h2 = d.x * d.x + d.z * d.z; return d.y <= 0f ? 0f : Mathf.Max(0f, d.y - Mathf.Sqrt(Mathf.Max(0f, L * L - h2))); }
        void Leg(int leg, Vector3 ankle, float pitch, float turn, float knee)
        {
            Follow(leg, One); int shin = leg + 1, foot = leg + 2; Vector3 hip = Pos[leg]; ArmIk.Solve(hip, ref ankle, Vector3.Distance(Rest[leg], Rest[shin]), Vector3.Distance(Rest[shin], Rest[foot]), Rot[Hips] * new Vector3(knee, .15f, 1f), out var k);
            Quaternion h = Rot[Hips]; Rot[leg] = Q.FromTo(h * (Rest[shin] - Rest[leg]), k - hip) * h; Pos[shin] = k; Rot[shin] = Q.FromTo(Rot[leg] * (Rest[foot] - Rest[shin]), ankle - k) * Rot[leg]; Pos[foot] = ankle;
            Rot[foot] = Ease.Rot(pitch, turn, 0f); Pos[foot + 1] = ankle + Rot[foot] * (Rest[foot + 1] - Rest[foot]); Rot[foot + 1] = Rot[foot] * Ease.Rot(-Mathf.Clamp(pitch, 0f, 55f) * .85f, 0f, 0f);
        }
        void Arm(int clav, Vector3 wrist, Vector3 elbow, Vector3 fingers, Vector3 back, float side)
        {
            int arm = clav + 1, fore = clav + 2, hand = clav + 3; Follow(clav, One); Follow(arm, One); float up = Mathf.Clamp((wrist.y - Pos[arm].y) / scale * 38f + 4f, 0f, 16f); // the shoulder goes with a raised hand
            Follow(clav, Ease.Rot(0f, -side * Mathf.Clamp((wrist.z / scale - .28f) * 40f, 0f, 9f), side * up)); Follow(arm, One); Vector3 s = Pos[arm]; float a = Vector3.Distance(Rest[arm], Rest[fore]), b = Vector3.Distance(Rest[fore], Rest[hand]); ArmIk.Solve(s, ref wrist, a, b, elbow, out var e);
            // From the hanging arm, not from the T-pose: otherwise the upper arm arrives with a twist nobody has.
            Quaternion hang = Rot[Upper] * Ease.Rot(0f, 0f, -side * 80f); Rot[arm] = Q.FromTo(hang * (Rest[fore] - Rest[arm]), e - s) * hang; Pos[fore] = e; Rot[fore] = Q.FromTo(Rot[arm] * (Rest[hand] - Rest[fore]), wrist - e) * Rot[arm]; Pos[hand] = wrist;
            Quaternion want = Q.Look(fingers, back) * Q.Inv(Q.Look(new Vector3(side, 0f, 0f), Vector3.up)); Vector3 axis = wrist - e; float tw = Q.Twist(want * Q.Inv(Rot[fore]), axis); Rot[fore] = Q.Axis(axis, tw * .6f) * Rot[fore]; Rot[hand] = want;
        }
    }
}
