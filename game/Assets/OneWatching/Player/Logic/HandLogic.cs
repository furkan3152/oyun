using UnityEngine;
namespace OneWatching.PlayerLogic
{
    /// <summary>Where one hand rests, in camera space, for a right hand. The left hand mirrors x.</summary>
    public struct HandPose
    {
        public Vector3 Pos, Fingers, Back; public float Curl, Thumb;
        public HandPose(Vector3 pos, Vector3 fingers, Vector3 back, float curl, float thumb) { Pos = pos; Fingers = fingers.normalized; Back = back.normalized; Curl = curl; Thumb = thumb; }
        public static HandPose Mix(in HandPose a, in HandPose b, float k) => new() { Pos = Vector3.Lerp(a.Pos, b.Pos, k), Fingers = Vector3.Slerp(a.Fingers, b.Fingers, k), Back = Vector3.Slerp(a.Back, b.Back, k), Curl = Mathf.Lerp(a.Curl, b.Curl, k), Thumb = Mathf.Lerp(a.Thumb, b.Thumb, k) };
        public HandPose Mirror() { Pos.x = -Pos.x; Fingers.x = -Fingers.x; Back.x = -Back.x; return this; }

        static HandPose P(float x, float y, float z, float fx, float fy, float fz, float bx, float by, float bz, float curl, float thumb) => new(new Vector3(x, y, z), new Vector3(fx, fy, fz), new Vector3(bx, by, bz), curl, thumb);
        // Low and loose, thumbs up, fingertips just inside the picture.
        public static readonly HandPose Rest = P(.21f, -.20f, .37f, -.30f, .22f, .93f, .75f, .62f, .1f, 38, 18), RunFront = P(.17f, -.17f, .39f, -.15f, .60f, .75f, .95f, .1f, .2f, 72, 45), RunBack = P(.25f, -.31f, .24f, -.1f, .1f, 1f, .95f, .3f, .1f, 72, 45);
        public static readonly HandPose Torch = P(.195f, -.165f, .37f, -.10f, .04f, 1f, .93f, .36f, 0f, 78, 40), PhoneLow = P(.17f, -.215f, .33f, -.25f, .75f, .60f, .35f, -.35f, .85f, 46, 34), PhoneUp = P(.09f, -.14f, .345f, -.12f, .97f, .18f, .1f, -.1f, 1f, 42, 26);
        public static readonly HandPose Crouch = P(.235f, -.20f, .36f, -.35f, .05f, .93f, .45f, .88f, .1f, 24, 14), Corner = P(.21f, -.03f, .39f, .12f, .97f, .18f, -.15f, .05f, -1f, 16, 10), Mouth = P(.045f, -.108f, .175f, -.95f, .25f, .05f, .1f, -.1f, 1f, 22, 18), Chest = P(.07f, -.255f, .235f, -.92f, .30f, .12f, .1f, .15f, 1f, 20, 16);
        public static readonly HandPose Reach = P(.10f, -.10f, .44f, -.05f, .20f, 1f, .35f, .92f, .1f, 20, 12), CarryOne = P(.19f, -.185f, .38f, -.25f, .25f, .93f, .75f, -.62f, .1f, 52, 30), CarryTwo = P(.17f, -.18f, .37f, -.55f, -.05f, .83f, .82f, -.50f, .3f, 34, 20);
        /// <summary>A can hangs from both hands, low in the picture. Paper is held up to be read.</summary>
        public static readonly HandPose CarryLow = P(.085f, -.30f, .36f, -.25f, -.55f, .80f, .80f, .30f, .4f, 82, 44), Read = P(.12f, -.13f, .36f, -.35f, .75f, .55f, .75f, .1f, .65f, 44, 34);
        /// <summary>One hand on a ladder: up fast to the next rung, down slowly with the body. phase 0..1 over two rungs.</summary>
        public static HandPose Rung(float phase) { phase = Mathf.Repeat(phase, 1f); float y = phase < .3f ? Mathf.Lerp(-.22f, .16f, Ease.S(phase / .3f)) : Mathf.Lerp(.16f, -.22f, (phase - .3f) / .7f); return P(.15f, y, .36f - (phase < .3f ? .05f * Mathf.Sin(phase / .3f * Mathf.PI) : 0f), -.1f, .75f, .65f, .05f, .55f, -.8f, phase < .3f ? 40f : 80f, 40); }
        public static readonly HandPose Window = P(.27f, -.13f, .38f, .25f, .85f, .45f, .55f, .25f, -.75f, 14, 8), Push = P(.13f, -.045f, .36f, .10f, .93f, .35f, .05f, .25f, -1f, 26, 14), Down = P(.24f, -.42f, .22f, 0f, -.6f, .8f, .95f, .2f, 0f, 30, 15);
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
