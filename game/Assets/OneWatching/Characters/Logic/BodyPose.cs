using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Chars
{
    /// <summary>A whole-body pose on the shared 1.75 m skeleton. Character axes, metres and degrees; angles are (pitch forward, yaw right, roll).</summary>
    public struct BodyPose
    {
        public Vector3 Hip, HipRot, SpineRot, NeckRot, HeadRot;
        public Vector3 HandL, HandR, ElbowL, ElbowR, FingersL, FingersR, BackL, BackR, FootL, FootR; public Vector2 FootTurnL, FootTurnR; public float CurlL, CurlR, KneeL, KneeR;

        static Vector2 L2(Vector2 a, Vector2 b, float t) => a + (b - a) * t; static Vector3 L3(Vector3 a, Vector3 b, float t) => a + (b - a) * t; static float L1(float a, float b, float t) => a + (b - a) * t;
        public static BodyPose Lerp(in BodyPose a, in BodyPose b, float t) => new()
        {
            Hip = L3(a.Hip, b.Hip, t), HipRot = L3(a.HipRot, b.HipRot, t), SpineRot = L3(a.SpineRot, b.SpineRot, t), NeckRot = L3(a.NeckRot, b.NeckRot, t), HeadRot = L3(a.HeadRot, b.HeadRot, t), HandL = L3(a.HandL, b.HandL, t), HandR = L3(a.HandR, b.HandR, t), ElbowL = L3(a.ElbowL, b.ElbowL, t), ElbowR = L3(a.ElbowR, b.ElbowR, t),
            FingersL = L3(a.FingersL, b.FingersL, t), FingersR = L3(a.FingersR, b.FingersR, t), BackL = L3(a.BackL, b.BackL, t), BackR = L3(a.BackR, b.BackR, t), FootL = L3(a.FootL, b.FootL, t), FootR = L3(a.FootR, b.FootR, t), FootTurnL = L2(a.FootTurnL, b.FootTurnL, t), FootTurnR = L2(a.FootTurnR, b.FootTurnR, t), CurlL = L1(a.CurlL, b.CurlL, t), CurlR = L1(a.CurlR, b.CurlR, t), KneeL = L1(a.KneeL, b.KneeL, t), KneeR = L1(a.KneeR, b.KneeR, t)
        };
        /// <summary>Mirror image: left becomes right.</summary>
        public BodyPose Mirrored()
        {
            static Vector3 P(Vector3 v) => new(-v.x, v.y, v.z); static Vector3 A(Vector3 v) => new(v.x, -v.y, -v.z); var p = this;
            p.Hip = P(Hip); p.HipRot = A(HipRot); p.SpineRot = A(SpineRot); p.NeckRot = A(NeckRot); p.HeadRot = A(HeadRot); p.HandL = P(HandR); p.HandR = P(HandL); p.ElbowL = P(ElbowR); p.ElbowR = P(ElbowL); p.FingersL = P(FingersR); p.FingersR = P(FingersL); p.BackL = P(BackR); p.BackR = P(BackL);
            p.FootL = P(FootR); p.FootR = P(FootL); p.FootTurnL = new(FootTurnR.x, -FootTurnR.y); p.FootTurnR = new(FootTurnL.x, -FootTurnL.y); p.CurlL = CurlR; p.CurlR = CurlL; p.KneeL = KneeR; p.KneeR = KneeL; return p;
        }
    }

    /// <summary>
    /// The pose vocabulary. Mannequins speak with it, people rest in it. Weight is always on one leg, shoulders counter the hips,
    /// and nothing is symmetrical, because shop mannequins are sculpted and people are tired.
    /// </summary>
    public static class Poses
    {
        static readonly Dictionary<string, BodyPose> lib = new();
        static readonly Dictionary<string, string> alias = new() { ["idle"] = "stand", ["display_coat"] = "hand_on_hip", ["window"] = "present", ["clap"] = "clap_shut", ["applaud"] = "clap_open", ["look"] = "look_over_shoulder", ["repair"] = "copy_crouch", ["phone"] = "phone_look", ["shop"] = "hand_on_hip", ["hip"] = "hand_on_hip", ["crouch"] = "copy_crouch", ["film"] = "copy_film", ["flashlight"] = "copy_flashlight", ["run"] = "copy_run", ["grab"] = "reach", ["door"] = "close_door", ["breaker"] = "switch", ["danny"] = "copy_stand", ["point_forward"] = "point" };
        public static bool Has(string n) => n != null && (lib.ContainsKey(n) || alias.ContainsKey(n)); public static IEnumerable<string> Names => lib.Keys;
        public static BodyPose Get(string n) => n != null && (lib.TryGetValue(n, out var p) || alias.TryGetValue(n, out var a) && lib.TryGetValue(a, out p)) ? p : lib["stand"];
        static Vector3 V(float x, float y, float z) => new(x, y, z);

        static Poses()
        {
            // Relaxed contrapposto: weight on the left leg, right knee soft.
            var s = new BodyPose
            {
                Hip = V(-.028f, -.012f, 0), HipRot = V(0, 4, 3.5f), SpineRot = V(1, -5, -5), NeckRot = V(2, 1, 1), HeadRot = V(-1, 3, 2), HandL = V(-.235f, .872f, .03f), HandR = V(.225f, .885f, .06f), ElbowL = V(-.25f, -.2f, -.5f), ElbowR = V(.3f, -.2f, -.45f),
                FingersL = V(.05f, -1, .14f), FingersR = V(-.08f, -1, .24f), BackL = V(-1, 0, .25f), BackR = V(1, .05f, .35f), FootL = V(-.095f, 0, -.01f), FootR = V(.125f, 0, .07f), FootTurnL = new(0, -7), FootTurnR = new(0, 17), CurlL = .24f, CurlR = .3f, KneeL = -.05f, KneeR = .2f
            };
            lib["stand"] = s; var p = s;
            p.HeadRot = V(4, 48, 6); p.NeckRot = V(3, 20, 3); p.SpineRot = V(1, 7, -4); p.HandR = V(.21f, .90f, .09f); lib["head_turn"] = p;
            p = s; p.HipRot = V(0, -14, -4); p.SpineRot = V(-2, 30, 6); p.NeckRot = V(0, 24, 2); p.HeadRot = V(3, 46, 8); p.HandL = V(-.16f, .93f, .14f); p.HandR = V(.25f, .87f, -.11f); p.FootTurnL = new(0, -14); lib["look_over_shoulder"] = p;
            p = s; p.HandR = V(.215f, 1.015f, .055f); p.ElbowR = V(.8f, -.15f, -.25f); p.FingersR = V(-.75f, -.62f, .2f); p.BackR = V(.5f, .35f, .75f); p.CurlR = .28f; p.HeadRot = V(-4, -14, -3); p.HipRot = V(0, 6, 6); p.SpineRot = V(-2, -8, -8); lib["hand_on_hip"] = p;
            // A wave that stopped at the top. Fingers a little apart, elbow close: polite, not a signal for help.
            p = s; p.HandR = V(.355f, 1.52f, .17f); p.ElbowR = V(.7f, -.6f, -.05f); p.FingersR = V(.14f, 1, .06f); p.BackR = V(.12f, .05f, -1); p.CurlR = .05f; p.HeadRot = V(2, 4, 9); p.SpineRot = V(1, -4, -8); lib["wave"] = p;
            p = s; p.HandR = V(.27f, 1.13f, .30f); p.ElbowR = V(.35f, -.6f, -.2f); p.FingersR = V(.05f, .86f, .42f); p.BackR = V(.1f, .5f, -.86f); p.CurlR = .1f; p.HeadRot = V(8, 2, 12); lib["wave_low"] = p;
            p = s; p.HandL = V(-.44f, 1.10f, .24f); p.ElbowL = V(-.5f, -.6f, -.3f); p.FingersL = V(-.85f, .05f, .5f); p.BackL = V(0, -1, .05f); p.CurlL = .12f; p.HeadRot = V(0, 26, -5); p.SpineRot = V(0, 8, 4); lib["present"] = p;
            // Both hands over the eyes, chin down. What the closet voicemail told you to do.
            p = s; p.HandL = V(-.062f, 1.440f, .205f); p.HandR = V(.066f, 1.432f, .212f); p.ElbowL = V(-.55f, -.8f, .25f); p.ElbowR = V(.6f, -.8f, .3f); p.FingersL = V(.14f, .97f, -.16f); p.FingersR = V(-.12f, .98f, -.15f); p.BackL = V(-.12f, .14f, 1); p.BackR = V(.12f, .14f, 1); p.CurlL = p.CurlR = .08f;
            p.HeadRot = V(12, 0, 3); p.NeckRot = V(8, 0, 1); p.SpineRot = V(7, 0, -2); lib["cover_eyes"] = p;
            p.HandR = V(.125f, 1.385f, .235f); p.FingersR = V(-.30f, .94f, -.06f); p.CurlR = .32f; p.HeadRot = V(8, -9, -10); lib["peek_fingers"] = p;
            p = s; p.HandR = V(.075f, 1.385f, .175f); p.ElbowR = V(.55f, -.8f, .1f); p.FingersR = V(-.30f, .94f, -.1f); p.BackR = V(.75f, .1f, .6f); p.CurlR = .72f; p.HeadRot = V(5, 6, 7); p.SpineRot = V(5, -3, -3); lib["shush"] = p;
            // Reaching: the whole body goes, weight on the front foot, the fingers open last.
            p = s; p.Hip = V(-.01f, -.05f, .10f); p.HipRot = V(8, -10, 2); p.SpineRot = V(13, -9, 2); p.NeckRot = V(-8, 4, 0); p.HeadRot = V(-10, 6, 11); p.HandR = V(.115f, 1.38f, .60f); p.HandL = V(-.18f, 1.17f, .46f); p.ElbowR = V(.45f, -.5f, .1f); p.ElbowL = V(-.55f, -.45f, .1f);
            p.FingersR = V(-.05f, .10f, 1); p.BackR = V(.1f, 1, -.08f); p.FingersL = V(.18f, .08f, 1); p.BackL = V(-.45f, .9f, 0); p.CurlR = .16f; p.CurlL = .34f; p.FootL = V(-.10f, 0, .27f); p.FootR = V(.12f, .055f, -.24f); p.FootTurnR = new(34, 12); p.KneeL = 0; lib["reach"] = p;
            p.Hip = V(0, -.20f, .10f); p.SpineRot = V(26, -8, 3); p.HeadRot = V(-20, 5, 14); p.HandR = V(.10f, 1.02f, .62f); p.HandL = V(-.16f, .80f, .50f); lib["reach_low"] = p;
            p = s; p.HandR = V(.16f, 1.05f, .44f); p.ElbowR = V(.35f, -.8f, 0); p.FingersR = V(-.05f, -.08f, 1); p.BackR = V(.1f, -1, -.05f); p.CurlR = .2f; p.SpineRot = V(7, -6, -3); p.HeadRot = V(9, 2, 10); lib["offer_hand"] = p;
            // Danny, copied. Close enough to recognise, wrong enough to hurt.
            p = s; p.Hip = V(-.01f, -.435f, -.07f); p.HipRot = V(14, 5, 2); p.SpineRot = V(27, -4, 1); p.NeckRot = V(5, 0, 0); p.HeadRot = V(-14, 2, 5); p.HandL = V(-.115f, .84f, .37f); p.HandR = V(.105f, .90f, .39f); p.ElbowL = V(-.6f, -.6f, .1f); p.ElbowR = V(.6f, -.6f, .1f); p.FingersL = V(.3f, .1f, 1); p.FingersR = V(-.3f, .18f, 1); p.BackL = V(-.6f, .8f, 0); p.BackR = V(.6f, .8f, 0);
            p.CurlL = .55f; p.CurlR = .62f; p.FootL = V(-.13f, 0, .16f); p.FootR = V(.13f, .075f, -.19f); p.FootTurnR = new(46, 14); p.KneeL = -.25f; p.KneeR = .35f; lib["copy_crouch"] = p;
            p = s; p.HandR = V(.106f, 1.326f, .35f); p.ElbowR = V(.5f, -.8f, 0); p.FingersR = V(-.478f, .877f, .04f); p.BackR = V(.241f, .088f, .966f); p.CurlR = .47f; p.HeadRot = V(2, 3, 3); p.HandL = V(-.106f, 1.322f, .35f); p.ElbowL = V(-.5f, -.8f, 0); p.FingersL = V(.478f, .877f, .04f); p.BackL = V(-.241f, .088f, .966f); p.CurlL = .47f; lib["copy_film"] = p; // sideways, by both ends, just under the eyes
            p = s; p.HandR = V(.17f, 1.12f, .36f); p.ElbowR = V(.35f, -.7f, -.2f); p.FingersR = V(-.12f, .05f, 1); p.BackR = V(.95f, .3f, 0); p.CurlR = .82f; p.HeadRot = V(2, 7, 0); p.SpineRot = V(5, -7, -2); lib["copy_flashlight"] = p;
            p = s; p.HandL = V(-.25f, .90f, .10f); p.HandR = V(.245f, .905f, .09f); p.CurlL = p.CurlR = .62f; p.HeadRot = V(9, -5, -4); p.NeckRot = V(6, 0, 0); p.SpineRot = V(6, 0, 1); p.Hip = V(.02f, -.01f, 0); lib["copy_stand"] = p;
            p = s; p.HipRot = V(7, 10, 0); p.SpineRot = V(11, -22, 0); p.HeadRot = V(-6, 10, 3); p.Hip = V(0, -.055f, .03f); p.HandL = V(-.17f, 1.16f, .30f); p.ElbowL = V(-.25f, -.9f, -.3f); p.FingersL = V(.1f, .5f, .85f); p.BackL = V(-.9f, 0, .1f); p.HandR = V(.25f, 1.00f, -.24f); p.ElbowR = V(.25f, -.1f, -1); p.FingersR = V(0, -.6f, .5f); p.BackR = V(1, 0, 0);
            p.CurlL = p.CurlR = .8f; p.FootL = V(-.09f, .20f, -.42f); p.FootTurnL = new(66, 0); p.FootR = V(.09f, .03f, .33f); p.FootTurnR = new(-14, 4); p.KneeL = p.KneeR = 0; lib["copy_run"] = p;
            p = s; p.Hip = V(0, -.005f, 0); p.HandL = V(-.42f, 1.02f, .10f); p.ElbowL = V(-.4f, -.6f, -.5f); p.FingersL = V(-.6f, -.75f, .2f); p.BackL = V(-.2f, .5f, -.8f); p.HandR = V(.20f, 1.60f, .20f); p.ElbowR = V(.9f, .1f, -.1f); p.FingersR = V(-.75f, .62f, -.15f); p.BackR = V(.3f, .6f, .7f); p.CurlL = p.CurlR = .08f; p.HeadRot = V(-8, -18, -7); lib["copy_pose"] = p;
            p = s; p.HandR = V(.12f, 1.44f, .40f); p.ElbowR = V(.5f, -.7f, 0); p.FingersR = V(-.1f, .35f, .9f); p.BackR = V(.2f, .9f, -.35f); p.CurlR = .86f; p.HeadRot = V(4, -32, 8); p.SpineRot = V(6, 5, -2); lib["knock"] = p;
            p = s; p.HandR = V(.33f, 1.31f, .44f); p.ElbowR = V(.4f, -.6f, -.1f); p.FingersR = V(.4f, .02f, 1); p.BackR = V(.2f, 1, 0); p.CurlR = -1f; p.HeadRot = V(0, 24, 0); p.SpineRot = V(2, 9, -2); lib["point"] = p;
            p = s; p.HandL = V(-.13f, 1.18f, .30f); p.HandR = V(.115f, 1.185f, .305f); p.ElbowL = V(-.6f, -.7f, 0); p.ElbowR = V(.6f, -.7f, 0); p.FingersL = V(.42f, .60f, .55f); p.FingersR = V(-.42f, .60f, .55f); p.BackL = V(-.85f, .1f, .3f); p.BackR = V(.85f, .1f, .3f); p.CurlL = p.CurlR = .08f; p.HeadRot = V(-3, 0, 4); lib["clap_open"] = p;
            p.HandL = V(-.032f, 1.19f, .33f); p.HandR = V(.028f, 1.19f, .335f); p.SpineRot = V(3, -4, -4); lib["clap_shut"] = p;
            p = s; p.Hip = V(0, -.42f, -.02f); p.HipRot = V(-4, 0, 0); p.SpineRot = V(8, 0, 1); p.HeadRot = V(2, -3, 2); p.FootL = V(-.12f, 0, .43f); p.FootR = V(.12f, 0, .40f); p.HandL = V(-.14f, .585f, .34f); p.HandR = V(.14f, .585f, .31f); p.FingersL = V(.1f, -.25f, 1); p.FingersR = V(-.1f, -.25f, 1); p.BackL = V(-.2f, 1, .2f); p.BackR = V(.2f, 1, .2f); lib["sit"] = p;
            p = s; p.Hip = V(0, -.79f, 0); p.HipRot = V(-88, 0, 0); p.SpineRot = V(2, 0, 0); p.HeadRot = V(4, 5, 0); p.NeckRot = V(3, 0, 0); p.HandL = V(-.36f, .06f, -.12f); p.HandR = V(.12f, .20f, -.18f); p.ElbowL = V(-1, 0, 0); p.ElbowR = V(1, .2f, 0); p.FingersL = V(-.3f, 0, 1); p.BackL = V(0, 1, 0); p.FingersR = V(-.8f, .1f, -.2f); p.BackR = V(0, 1, .1f); p.FootL = V(-.13f, .05f, .76f); p.FootR = V(.14f, .05f, .74f); p.FootTurnL = new(-78, -12); p.FootTurnR = new(-74, 16); lib["lie"] = p;
            // On the belly, propped on the elbows, looking through the glass.
            p = s; p.Hip = V(0, -.755f, 0); p.HipRot = V(88, 0, 0); p.SpineRot = V(-34, 0, 0); p.NeckRot = V(6, 0, 0); p.HeadRot = V(4, 5, 3); p.HandL = V(-.13f, .06f, .60f); p.HandR = V(.17f, .06f, .52f); p.ElbowL = V(-1, -.3f, .2f); p.ElbowR = V(1, -.3f, .2f); p.FingersL = V(.5f, 0, .85f); p.FingersR = V(-.5f, 0, .85f); p.BackL = p.BackR = V(0, 1, 0); p.FootL = V(-.11f, .05f, -.885f); p.FootR = V(.13f, .05f, -.88f); p.FootTurnL = new(82, -8); p.FootTurnR = new(80, 12); lib["lie_front"] = p;
            p = s; p.Hip = V(0, -.04f, .05f); p.SpineRot = V(12, 0, 0); p.HandL = V(-.21f, 1.31f, .44f); p.HandR = V(.20f, 1.27f, .47f); p.ElbowL = V(-.9f, -.2f, .1f); p.ElbowR = V(.9f, -.2f, .1f); p.FingersL = V(.78f, .1f, .5f); p.FingersR = V(-.78f, .05f, .5f); p.BackL = V(-.5f, 0, .85f); p.BackR = V(.5f, 0, .85f); p.HeadRot = V(8, 14, 12); lib["hug"] = p;
            // The white hand at the breaker: unhurried, like a janitor at the end of a shift.
            p = s; p.HandR = V(.10f, 1.40f, .43f); p.ElbowR = V(.5f, -.7f, 0); p.FingersR = V(-.05f, .55f, .8f); p.BackR = V(.1f, .8f, -.55f); p.CurlR = -.5f; p.HeadRot = V(5, 4, 3); lib["switch"] = p;
            p = s; p.HandR = V(.24f, 1.08f, .42f); p.ElbowR = V(.5f, -.5f, 0); p.FingersR = V(-.15f, .05f, 1); p.BackR = V(.95f, .2f, .1f); p.CurlR = .5f; p.HeadRot = V(12, -12, -4); p.NeckRot = V(6, -6, 0); p.SpineRot = V(8, -6, 0); p.HandL = V(-.10f, 1.12f, .20f); p.ElbowL = V(-.6f, -.7f, 0); p.FingersL = V(.9f, .3f, .1f); p.BackL = V(-.2f, .2f, 1); lib["close_door"] = p;
            p = s; p.HandL = V(-.12f, 1.24f, .13f); p.ElbowL = V(-.6f, -.8f, 0); p.FingersL = V(.88f, .25f, .1f); p.BackL = V(-.3f, 0, 1); p.HandR = V(.09f, 1.17f, .16f); p.ElbowR = V(.6f, -.8f, 0); p.FingersR = V(-.9f, .15f, .1f); p.BackR = V(.3f, 0, 1); p.HeadRot = V(10, -7, -5); lib["arms_crossed"] = p;
            p = s; p.HandR = V(.106f, 1.075f, .241f); p.ElbowR = V(.5f, -.9f, 0); p.FingersR = V(-.478f, .625f, .617f); p.BackR = V(.241f, -.582f, .777f); p.CurlR = .47f; p.HandL = V(-.106f, 1.073f, .241f); p.ElbowL = V(-.5f, -.9f, 0); p.FingersL = V(.478f, .625f, .617f); p.BackL = V(-.241f, -.582f, .777f); p.CurlL = .47f; p.HeadRot = V(24, 2, 0); p.NeckRot = V(12, 0, 0); lib["phone_look"] = p;
            p = s; p.HeadRot = V(-28, 2, 3); p.NeckRot = V(-10, 0, 0); p.SpineRot = V(-3, 0, 0); lib["look_up"] = p;
            p = s; p.Hip = V(0, -.03f, -.02f); p.SpineRot = V(17, 3, 2); p.HeadRot = V(-6, 0, 6); p.HandL = V(-.07f, 1.20f, .20f); p.ElbowL = V(-.6f, -.8f, 0); p.FingersL = V(.8f, .5f, .1f); p.BackL = V(-.3f, 0, 1); lib["laugh"] = p;
            p = s; p.HandL = V(-.30f, 1.60f, .10f); p.HandR = V(.32f, 1.64f, .08f); p.ElbowL = V(-.8f, -.2f, 0); p.ElbowR = V(.8f, -.2f, 0); p.FingersL = V(-.1f, 1, 0); p.FingersR = V(.1f, 1, 0); p.BackL = V(-.2f, 0, -1); p.BackR = V(.2f, 0, -1); p.HeadRot = V(-12, 0, 2); lib["cheer"] = p;
            // ---- the night for two: what a figure does that stands in for a friend, or for a third pair of hands
            p = s; p.HipRot = V(3, 2, 0); p.SpineRot = V(6, 0, 0); p.HeadRot = V(4, 3, 2); p.HandL = V(-.20f, 1.02f, .30f); p.HandR = V(.20f, 1.03f, .31f); p.ElbowL = V(-.6f, -.7f, -.2f); p.ElbowR = V(.6f, -.7f, -.2f); p.FingersL = V(.12f, -.05f, 1); p.FingersR = V(-.12f, -.05f, 1); p.BackL = V(-.9f, .3f, 0); p.BackR = V(.9f, .3f, 0); p.CurlL = p.CurlR = .35f; p.FootL = V(-.11f, 0, .10f); p.FootR = V(.12f, 0, -.10f); lib["stand_ready"] = p;
            p = lib["copy_crouch"]; p.SpineRot = V(16, 0, 0); p.HeadRot = V(-4, 0, 2); p.HandL = V(-.17f, .66f, .47f); p.HandR = V(.17f, .68f, .47f); p.ElbowL = V(-.6f, -.6f, 0); p.ElbowR = V(.6f, -.6f, 0); p.FingersL = V(.25f, .35f, .9f); p.FingersR = V(-.25f, .35f, .9f); p.BackL = V(-.2f, .9f, -.3f); p.BackR = V(.2f, .9f, -.3f); p.CurlL = p.CurlR = .85f; lib["crouch_curtain"] = p;
            p = s; p.Hip = V(0, -.10f, -.06f); p.HipRot = V(14, 0, 0); p.SpineRot = V(16, 0, 0); p.HeadRot = V(-12, 4, 2); p.HandL = V(-.20f, .90f, .46f); p.HandR = V(.20f, .90f, .47f); p.ElbowL = V(-.7f, -.4f, -.2f); p.ElbowR = V(.7f, -.4f, -.2f); p.FingersL = V(.1f, .15f, 1); p.FingersR = V(-.1f, .15f, 1); p.BackL = V(-.1f, 1, -.15f); p.BackR = V(.1f, 1, -.15f); p.CurlL = p.CurlR = .1f; p.FootL = V(-.11f, 0, .10f); p.FootR = V(.12f, .055f, -.34f); p.FootTurnR = new(34, 10); lib["hold_washer"] = p;
            p = s; p.SpineRot = V(4, 0, 0); p.HeadRot = V(5, 0, 2); p.HandL = V(-.19f, 1.16f, .50f); p.HandR = V(.19f, 1.17f, .50f); p.ElbowL = V(-.4f, -.8f, 0); p.ElbowR = V(.4f, -.8f, 0); p.FingersL = V(.04f, .02f, 1); p.FingersR = V(-.04f, .02f, 1); p.BackL = V(-.15f, -1, 0); p.BackR = V(.15f, -1, 0); p.CurlL = p.CurlR = .22f; lib["arms_forward"] = p;
            p = lib["sit"]; p.SpineRot = V(4, 0, 0); p.HeadRot = V(1, 0, 1); p.HandL = V(-.20f, .84f, .24f); p.HandR = V(.20f, .85f, .24f); p.ElbowL = V(-.7f, -.7f, 0); p.ElbowR = V(.7f, -.7f, 0); p.FingersL = V(.35f, .5f, .75f); p.FingersR = V(-.35f, .5f, .75f); p.BackL = V(-.8f, .2f, .3f); p.BackR = V(.8f, .2f, .3f); p.CurlL = p.CurlR = .88f; lib["sit_chair"] = p;
            p = lib["lie"]; p.HeadRot = V(5, 0, 0); p.Hip = V(0, -.77f, 0); p.FootL = V(-.11f, .07f, .95f); p.FootR = V(.12f, .07f, .95f); p.HandL = V(-.27f, .06f, .02f); p.HandR = V(.27f, .06f, .02f); p.ElbowL = V(-1, .1f, 0); p.ElbowR = V(1, .1f, 0); p.FingersL = V(-.04f, 0, 1); p.FingersR = V(.04f, 0, 1); p.BackL = p.BackR = V(0, 1, 0); p.CurlL = p.CurlR = .14f; lib["lie_bed"] = p;
            p.HandL = V(-.20f, .06f, -.72f); p.HandR = V(.20f, .06f, -.72f); p.ElbowL = V(-1, .3f, 0); p.ElbowR = V(1, .3f, 0); p.FingersL = V(.05f, .05f, -1); p.FingersR = V(-.05f, .05f, -1); p.BackL = p.BackR = V(0, -1, 0); p.CurlL = p.CurlR = .3f; lib["face_up"] = p;
            p = s; p.Hip = V(0, -.03f, -.10f); p.HipRot = V(16, 0, 0); p.SpineRot = V(14, 0, 0); p.NeckRot = V(8, 0, 0); p.HeadRot = V(16, 3, 2); p.HandL = V(-.26f, 1.01f, .33f); p.HandR = V(.26f, 1.01f, .33f); p.ElbowL = V(-.8f, .1f, -.5f); p.ElbowR = V(.8f, .1f, -.5f); p.FingersL = V(-.2f, -.05f, 1); p.FingersR = V(.2f, -.05f, 1); p.BackL = p.BackR = V(0, 1, 0); p.CurlL = p.CurlR = .4f; p.FootL = V(-.12f, 0, .08f); p.FootR = V(.12f, 0, -.20f); lib["lean_edge"] = p;
            p = s; p.Hip = V(0, -.08f, -.06f); p.HipRot = V(12, 0, 0); p.SpineRot = V(12, 0, 0); p.HeadRot = V(-2, 0, 1); p.HandL = V(-.075f, .82f, .33f); p.HandR = V(.075f, .82f, .33f); p.ElbowL = V(-.7f, -.2f, -.6f); p.ElbowR = V(.7f, -.2f, -.6f); p.FingersL = V(-.1f, -.85f, .45f); p.FingersR = V(.1f, -.85f, .45f); p.BackL = V(-.25f, .45f, .85f); p.BackR = V(.25f, .45f, .85f); p.CurlL = p.CurlR = .86f; p.FootL = V(-.12f, 0, .10f); p.FootR = V(.12f, 0, -.12f); lib["carry_third"] = p;
        }
    }
}
