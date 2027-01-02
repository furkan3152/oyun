using UnityEngine;
namespace OneWatching.PlayerLogic
{
    /// <summary>Where one hand rests, in camera space, for a right hand. The left hand mirrors x.</summary>
    public struct HandPose
    {
        public Vector3 Pos, Fingers, Back; public float Curl, Thumb; /** 1: the fingers lie as Grasp says, not as Curl and Thumb do */ public float Hold; /** 1: a loose fist with nothing in it */ public float Fist; /** what the fingers lie round while Hold is 1; null: the thing this hand always has */ public Grasp With;
        public HandPose(Vector3 pos, Vector3 fingers, Vector3 back, float curl, float thumb) { Pos = pos; Fingers = fingers.normalized; Back = back.normalized; Curl = curl; Thumb = thumb; Hold = 0f; Fist = 0f; With = null; }
        public static HandPose Mix(in HandPose a, in HandPose b, float k) => new() { Pos = Vector3.Lerp(a.Pos, b.Pos, k), Fingers = Vector3.Slerp(a.Fingers, b.Fingers, k), Back = Vector3.Slerp(a.Back, b.Back, k), Curl = Mathf.Lerp(a.Curl, b.Curl, k), Thumb = Mathf.Lerp(a.Thumb, b.Thumb, k), Hold = Mathf.Lerp(a.Hold, b.Hold, k), Fist = Mathf.Lerp(a.Fist, b.Fist, k), With = b.Hold > 0f && (k >= .5f || a.Hold <= 0f) ? b.With : a.With };
        /// <summary>The same hand seen from somewhere else.</summary>
        public HandPose Turned(Quaternion q) { Pos = q * Pos; Fingers = q * Fingers; Back = q * Back; return this; }
        public HandPose Mirror() { Pos.x = -Pos.x; Fingers.x = -Fingers.x; Back.x = -Back.x; return this; }

        static HandPose P(float x, float y, float z, float fx, float fy, float fz, float bx, float by, float bz, float curl, float thumb) => new(new Vector3(x, y, z), new Vector3(fx, fy, fz), new Vector3(bx, by, bz), curl, thumb);
        static HandPose Held(HandPose p) { p.Hold = 1f; return p; } static HandPose Round(Grasp g, HandPose p) { p.Hold = 1f; p.With = g; return p; } static HandPose Closed(HandPose p) { p.Fist = 1f; return p; }
        // Empty hands hang at his sides, below the picture: they come up when they have something to do. When he runs, a fist seen from its back comes over the lower edge at the front end of its swing, and no more than that: higher up and seen from the side it was a claw.
        public static readonly HandPose Rest = P(.24f, -.40f, .26f, -.10f, -.25f, .95f, .95f, .25f, .1f, 34, 16), RunFront = Closed(P(.215f, -.190f, .39f, -.10f, .15f, 1f, .55f, .80f, .2f, 72, 45)), RunBack = Closed(P(.24f, -.36f, .25f, -.1f, .1f, 1f, .55f, .80f, .2f, 72, 45));
        /// <summary>The torch while he runs (0 to 1): the arm pumps, the hand does not let go of it.</summary>
        public static HandPose TorchRun(in HandPose arm, float run) { var p = Torch; p.Pos = Vector3.Lerp(Torch.Pos, arm.Pos, .45f * Mathf.Clamp01(run)); return p; }
        /** the barrel lies across the palm, the fingers come up round its left side and close over it, the thumb is along it; high enough that wrist and cuff are in the picture */ public static readonly HandPose Torch = Held(P(.255f, -.145f, .37f, -.936f, -.037f, .349f, .064f, -.996f, .068f, 60, 40));
        public static readonly HandPose Crouch = P(.25f, -.40f, .27f, -.15f, -.20f, .95f, .75f, .60f, .1f, 26, 14), Corner = P(.21f, -.03f, .39f, .12f, .97f, .18f, -.15f, .05f, -1f, 16, 10), Mouth = P(.045f, -.108f, .175f, -.95f, .25f, .05f, .1f, -.1f, 1f, 22, 18), Chest = P(.07f, -.255f, .235f, -.92f, .30f, .12f, .1f, .15f, 1f, 20, 16);
        public static readonly HandPose Reach = P(.10f, -.10f, .44f, -.05f, .20f, 1f, .35f, .92f, .1f, 20, 12), /** something with a handle or no thicker than one: all fingers round it */ CarryOne = Round(Grasp.Rod, P(.215f, -.175f, .37f, -.50f, .05f, .86f, .80f, .45f, .35f, 60, 40)), CarryTwo = P(.17f, -.18f, .37f, -.55f, -.05f, .83f, .82f, -.50f, .3f, 34, 20);
        /// <summary>A can hangs from both hands, low in the picture. Paper and everything flat is held up to be read: fingers behind it, thumb at its edge. A box stands on the open hand.</summary>
        public static readonly HandPose CarryLow = P(.085f, -.30f, .36f, -.25f, -.55f, .80f, .80f, .30f, .4f, 82, 44), Read = Round(Grasp.Paper, P(.225f, -.225f, .37f, -.72f, .609f, .324f, 0f, -.469f, .883f, 40, 24)), Palm = P(.20f, -.25f, .33f, -.30f, .05f, .95f, .15f, -.98f, 0f, 14, 10);
        public static readonly HandPose Window = P(.27f, -.13f, .38f, .25f, .85f, .45f, .55f, .25f, -.75f, 14, 8), Push = P(.13f, -.045f, .36f, .10f, .93f, .35f, .05f, .25f, -1f, 26, 14), Down = P(.24f, -.42f, .22f, 0f, -.6f, .8f, .95f, .2f, 0f, 30, 15);
    }

    /// <summary>Fingers round a thing. Each hand has one: the left holds the phone, the right the torch.</summary>
    public sealed class Grasp
    {
        /// <summary>Degrees at the three joints of index, middle and ring finger.</summary>
        public Vector3[] Bend; /** how far each finger leans to the thumb */ public float[] Fan;
        /// <summary>Where the three bones of the thumb point: x along the palm to the fingers, y out of the back of the hand, z to the thumb's side.</summary>
        public Vector3[] Thumb; /** degrees the thumb is turned about its own length: its pad lies on the thing, not its side */ public float Roll;
        /// <summary>The middle of the thing, from the wrist, and where its front points: x along the palm to the fingers, y out of the back of the hand, z to the thumb's side.</summary>
        public Vector3 At, Along;
        public static readonly Grasp Phone = new() { Bend = new Vector3[] { new(3f, 64f, 54f), new(3f, 69f, 60f), new(-1f, 60f, 50f) }, Fan = new[] { 4f, 0f, -3f }, Thumb = new Vector3[] { new(.589f, -.805f, .074f), new(.882f, -.46f, -.1f), new(.953f, .171f, -.25f) }, Roll = -40f };
        public static readonly Grasp Torch = new() { Bend = new Vector3[] { new(15f, 56f, 33f), new(39f, 66f, 36f), new(49f, 61f, 34f) }, Fan = new[] { -5f, 2.7f, -4.8f }, Thumb = new Vector3[] { new(.636f, -.703f, .317f), new(.666f, -.511f, .543f), new(.601f, -.398f, .693f) }, Roll = 25f, At = new(.112f, -.042f, 0f), Along = new Vector3(.414f, -.056f, .905f).normalized };
        /// <summary>Closed round nothing: the little finger hangs on the ring finger's joints, so none of them goes past seventy degrees. The thumb lies over the index finger.</summary>
        public static readonly Grasp Fist = new() { Bend = new Vector3[] { new(54f, 68f, 38f), new(58f, 70f, 40f), new(58f, 64f, 36f) }, Fan = new[] { -2f, 0f, 2f }, Thumb = new Vector3[] { new(.74f, -.55f, .39f), new(.80f, -.60f, .02f), new(.66f, -.66f, -.36f) }, Roll = -20f };
        /// <summary>A rung, a crank, something as thick as a walkie talkie: the bends at which these fingers touch a round bar of 12, 20 and 24 millimetres, measured on the joints of his hand.</summary>
        public static readonly Grasp Bar = new() { Bend = new Vector3[] { new(64f, 33f, 62f), new(67f, 43f, 65f), new(55f, 33f, 67f) }, Fan = Fist.Fan, Thumb = Fist.Thumb, Roll = Fist.Roll, At = new(.104f, -.0385f, 0f), Along = Vector3.forward };
        public static readonly Grasp Rod = new() { Bend = new Vector3[] { new(57f, 25f, 57f), new(61f, 30f, 63f), new(50f, 23f, 61f) }, Fan = Fist.Fan, Thumb = Fist.Thumb, Roll = Fist.Roll, At = new(.104f, -.044f, 0f), Along = Vector3.forward };
        public static readonly Grasp Thick = new() { Bend = new Vector3[] { new(51f, 21f, 52f), new(57f, 23f, 59f), new(47f, 18f, 56f) }, Fan = new[] { 2f, 0f, -3f }, Thumb = new Vector3[] { new(.55f, -.80f, .25f), new(.62f, -.76f, .20f), new(.70f, -.71f, -.05f) }, Roll = 10f, At = new(.104f, -.050f, 0f), Along = Vector3.forward };
        /// <summary>Flat things: the fingers lie stretched behind them.</summary>
        public static readonly Grasp Paper = new() { Bend = new Vector3[] { new(-13f, 2f, 2f), new(-13f, 2f, 2f), new(-13f, 2f, 2f) }, Fan = new[] { 3f, 0f, -3f }, Thumb = new Vector3[] { new(.50f, -.86f, .07f), new(.66f, -.75f, -.05f), new(.97f, .05f, -.25f) }, Roll = -40f, At = new(.142f, -.057f, .012f), Along = Vector3.forward };
        /// <summary>A hand that never jumps from one grasp to the next: these numbers move there.</summary>
        public static Grasp Loose(Grasp g) => new() { Bend = (Vector3[])g.Bend.Clone(), Fan = (float[])g.Fan.Clone(), Thumb = (Vector3[])g.Thumb.Clone(), Roll = g.Roll, At = g.At, Along = g.Along };
        public void Toward(Grasp g, float k) { for (int i = 0; i < 3; i++) { Bend[i] = Vector3.Lerp(Bend[i], g.Bend[i], k); Fan[i] = Mathf.Lerp(Fan[i], g.Fan[i], k); Thumb[i] = Vector3.Lerp(Thumb[i], g.Thumb[i], k); } Roll = Mathf.Lerp(Roll, g.Roll, k); }
        public static Grasp Of(float side) => side < 0f ? Phone : Torch;
    }

    /// <summary>How something carried in one hand sits in it. Everything is said in the axes of the model and of the hand, so the thing goes where the hand goes.</summary>
    public sealed class Seat
    {
        public enum Way { Fist, Flat, Palm }
        public Way How; public Grasp With = Grasp.Rod; /** on the model: the point his hand is round, what points to the thumb, what points to the fingertips */ public Vector3 Grab, Thumb = Vector3.up, Tips = Vector3.forward;
        public static readonly Seat Palm = new() { How = Way.Palm }, Flat = new() { How = Way.Flat, With = Grasp.Paper };
        /// <param name="high">of the thing, in metres: what stands on his palm must not stand before his eyes</param>
        public HandPose Pose(float high)
        {
            if (How == Way.Flat) return HandPose.Read; if (How == Way.Fist) { var f = HandPose.CarryOne; f.With = With; return f; }
            var p = HandPose.Palm; p.Pos.y = Mathf.Clamp(-.13f - high, -.50f, -.20f); return p;
        }
        // leant back from the eye like a page one reads
        static readonly Vector3 top = new(0f, .883f, .469f), front = new(0f, .469f, -.883f);
        /// <summary>Where the model goes. wrist, along the fingers, out of the back of the hand: as they are now; view: the turn of the eye.</summary>
        /// <param name="box">of the model, in its own axes</param>
        public void Put(Vector3 wrist, Vector3 along, Vector3 back, Quaternion view, Bounds box, float scale, out Vector3 at, out Quaternion turn)
        {
            Vector3 thumb = Vector3.Cross(along, back), grab, hold = With.At; // a right hand
            if (How == Way.Fist) { turn = Q.Look(along, thumb) * Q.Inv(Q.Look(Tips, Thumb)); grab = Grab; }
            else if (How == Way.Flat) { turn = view * Q.Axis(Vector3.forward, 3f) * Q.Look(-top, front); var e = box.extents; grab = box.center + new Vector3(-(e.x - Mathf.Min(.045f / scale, e.x * .7f)), 0f, e.z * scale > .05f ? e.z * .35f : 0f); }
            else { turn = view * Q.Look(Vector3.back, Vector3.up); grab = new Vector3(box.center.x, box.min.y, box.center.z); hold = new Vector3(.095f, -.024f, 0f); }
            at = wrist + along * hold.x + back * hold.y + thumb * hold.z - turn * (grab * scale);
        }
    }

    /// <summary>
    /// The phone held sideways in his left hand, from below: the lower edge lies across the palm, the fingers go up behind it, bend over the upper edge at their middle joints and end on the rim with the nails to the eye, the thumb rests on the glass.
    /// Everything is measured from the phone, so the hand is always where the phone is. Its axes: x along it to the right, y to the upper edge, z away from the eye; the glass is z = 0, the middle is the origin.
    /// Places in the picture are in reference pixels from its middle (the picture is 1080 high), like the interface.
    /// </summary>
    public static class PhoneHold
    {
        static readonly Vector3 wrist = new(-.036f, -.117f, .037f), fingers = new(.074f, .99f, 0f), back = new(-.028f, -.002f, 1f);
        /// <summary>Filming: low, a little left of the middle, a third of the picture wide, all of it above the lower edge. He looks at the thing itself over the phone, not at the phone.</summary>
        public static readonly Vector2 Film = new(-120f, -322f); /** his only light: lower, out of the way */ public static readonly Vector2 Lamp = new(-385f, -455f); /** below the picture */ public static readonly Vector2 Pocket = new(-330f, -800f);
        /// <summary>Width of the case in the picture when he holds it out.</summary>
        public const float Wide = 620f;

        static float Metre(float verticalFov, float depth) => 2f * depth * Mathf.Tan(verticalFov * .5f * Mathf.Deg2Rad) / ScreenShape.Reference;
        /// <summary>Held out at arm's length: as wide in the picture at every field of view, and turned most of the way to the eye.</summary>
        public static void Out(Vector2 at, float roll, float verticalFov, out Vector3 centre, out Quaternion turn)
        {
            float d = Mathf.Clamp(PhoneFrame.Metres * ScreenShape.Reference / (Wide * 2f * Mathf.Tan(verticalFov * .5f * Mathf.Deg2Rad)), .16f, .39f), k = Metre(verticalFov, d); centre = new Vector3(at.x * k, at.y * k, d);
            turn = Q.Look(Vector3.Lerp(Vector3.forward, centre.normalized, .75f), Vector3.up) * Q.Axis(Vector3.forward, roll);
        }
        /// <summary>Behind the drawn phone, exactly as large and as flat. moved: how far the interface has moved it from its place, to the right and down, in pixels; turned: clockwise, about the point ow_ui.uss names (45 % along the lower edge).</summary>
        public static void Read(float verticalFov, float aspect, Vector2 moved, float turned, out Vector3 centre, out Quaternion turn)
        {
            float d = PhoneFrame.Depth(verticalFov), k = Metre(verticalFov, d), a = turned * Mathf.Deg2Rad, x = .05f * PhoneFrame.CaseW, y = .5f * PhoneFrame.CaseH; centre = PhoneFrame.InCamera(verticalFov, aspect, d, .45f, 0f);
            centre.x += (x * Mathf.Cos(a) + y * Mathf.Sin(a) + moved.x) * k; centre.y += (y * Mathf.Cos(a) - x * Mathf.Sin(a) - moved.y) * k; turn = Q.Axis(Vector3.forward, -turned);
        }
        /// <summary>How much the hand belongs to the drawn phone: all of it as long as anything of the two can be seen. His fingers stand higher than the phone, so it stays with it until it is well below the picture.</summary>
        public static float Belongs(bool drawn, float down) => drawn ? Ease.S(Mathf.InverseLerp(PhoneFrame.Away - 2f, PhoneFrame.Away - 30f, down)) : 0f;
        /// <summary>The hand for a phone at this place, written for a right hand like every other pose.</summary>
        public static HandPose Hand(Vector3 centre, Quaternion turn) => new HandPose { Pos = centre + turn * wrist, Fingers = turn * fingers.normalized, Back = turn * back.normalized, Curl = 40f, Thumb = 24f, Hold = 1f }.Mirror();
        static readonly Quaternion hand = Q.Look(fingers, back);
        // seen from outside he holds it by both ends: the right hand, and the left as its mirror
        static readonly Vector3 endWrist = new(.106f, -.118f, .034f); static readonly Quaternion endHand = Q.Look(new Vector3(-.48f, .88f, .04f), new Vector3(.25f, .09f, 1f));
        /// <summary>The right hand at the right end of a phone at this place.</summary>
        public static void AtTheEnd(Vector3 centre, Quaternion turn, out Vector3 wristAt, out Vector3 fingersTo, out Vector3 backTo) { wristAt = centre + turn * endWrist; fingersTo = turn * endHand * Vector3.forward; backTo = turn * endHand * Vector3.up; }
        // from behind the end of the phone, around it, and flat on the glass
        static readonly Vector3[] endThumb = { new Vector3(-.20f, .60f, -.75f).normalized, new Vector3(-.60f, .70f, -.35f).normalized, new Vector3(-.92f, .38f, .05f).normalized };
        /// <summary>Where a bone of the thumb points (0 the one at the hand, 2 the tip) when he holds a phone turned like this by both ends.</summary>
        public static Vector3 ThumbAtTheEnd(int bone, bool left, Quaternion turn) { var d = endThumb[bone]; if (left) d.x = -d.x; return turn * d; }
        public static void PhoneAtTheEnd(Vector3 at, Quaternion handTurn, out Vector3 centre, out Quaternion turn) { turn = handTurn * Q.Inv(endHand); centre = at - turn * endWrist; }
        /// <summary>The other way round: where the phone is when the wrist is here and the hand (z the fingers, y its back) is turned like this.</summary>
        public static void Phone(Vector3 at, Quaternion handTurn, out Vector3 centre, out Quaternion turn) { turn = handTurn * Q.Inv(hand); centre = at - turn * wrist; }
        /// <summary>The model stands upright and looks along its z: laid down with its top to the left, like the one the interface draws.</summary>
        public static readonly Quaternion Lying = Q.Look(Vector3.back, Vector3.left);
    }

    /// <summary>Two-bone reach: where the elbow goes for a wrist target, with the arm never fully straight.</summary>
    public static class ArmIk
    {
        /// <param name="hint">direction the elbow prefers to point</param>
        public static void Solve(Vector3 shoulder, ref Vector3 wrist, float upper, float lower, Vector3 hint, out Vector3 elbow)
        {
            Vector3 d = wrist - shoulder; float len = d.magnitude, max = (upper + lower) * 0.985f, min = Mathf.Abs(upper - lower) + 0.02f; Vector3 dir = len > 0.0001f ? d / len : Vector3.forward;
            len = Mathf.Clamp(len, min, max); wrist = shoulder + dir * len; float a = (upper * upper - lower * lower + len * len) / (2f * len), h = Mathf.Sqrt(Mathf.Max(0f, upper * upper - a * a));
            Vector3 side = hint - dir * Vector3.Dot(hint, dir); if (side.sqrMagnitude < 1e-6f) side = Vector3.Cross(dir, Mathf.Abs(dir.y) < 0.9f ? Vector3.up : Vector3.right); elbow = shoulder + dir * a + side.normalized * h;
        }
    }
}
