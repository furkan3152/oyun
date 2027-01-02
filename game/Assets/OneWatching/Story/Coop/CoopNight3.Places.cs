using UnityEngine;
namespace OneWatching
{
    // Every place of the third stretch, in one table, as layout.json has them: x to the east, z to the south. The five helpers turn them round for the engine. tools/story/check_coop3.py reads this file and holds it against the plan.
    public sealed partial class CoopNight3
    {
        static Vector3 G0(float x, float z) => new(x, 0f, -z); static Vector3 F(float x, float z) => new(x, 5f, -z); static Vector3 C_(float x, float z) => new(x, 10f, -z); static Vector3 R(float x, float z) => new(x, 13f, -z); /** how far to the south, as the plan counts */ static float South(Vector3 p) => -p.z;
        // Behind every place: the room it must lie in, and what has to be true of it. stand = a body stands there; thing = it only has to lie in the room; deck = boards this stretch lays itself, outside of every room of the plan.

        // co3.01
        static readonly Vector3[] WayDrum = { F(-14.65f, -8.25f), F(-17.05f, -10.45f), F(-17.55f, -11.75f), F(-17.55f, -12.25f), F(-17.35f, -12.55f), F(-13.75f, -16.25f), F(-13.75f, -24.25f), F(-12.65f, -29.45f), F(-12.45f, -29.65f), F(-12.15f, -29.75f), F(-7f, -30.7f) };
        static readonly Vector3 Cone = F(-19.2f, -8.2f); // concourse_f stand
        static readonly Vector3 HoldsDoor = F(-12.2f, -26.4f); // svc_f_n stand

        // co3.02
        static readonly Vector3 RopeFoot = F(-7f, -30.7f); // home_floor stand
        static readonly Vector3 RopeTop = C_(-7f, -30.6f); // cat_home thing
        static readonly Vector3 AtRope = C_(-7f, -31.6f); // cat_home stand
        static readonly Vector3 HeHolds = F(-7f, -30.1f); // home_floor stand
        static readonly Vector3 HeStarts = F(-7.9f, -34.1f); // home_floor stand
        static readonly Vector3[] WayCat = { C_(-6.95f, -31.65f), C_(-6.65f, -39.25f), C_(-6.25f, -39.65f), C_(-0.75f, -39.65f), C_(0.35f, -38.45f), C_(0.35f, -7.45f), C_(1.55f, -6.35f), C_(9.95f, -6.35f), C_(11.05f, -5.15f), C_(11.05f, -0.75f), C_(11.45f, -0.35f), C_(14.95f, 0.45f), C_(16.95f, 2.35f), C_(23.2f, 4.2f) };
        static readonly Vector3[] Faces = { G0(-10f, -3f), G0(-6f, -4.4f), G0(-2.4f, -2.6f), G0(1.6f, -2.6f), G0(5.6f, -3f), G0(9f, -6.3f) };
        static readonly Vector3 Hoist = C_(23.2f, 4.2f); // plant stand
        static readonly Vector3 HoistTop = R(23f, 6.4f); // roof stand

        // co3.04. The boards over the edge are laid in CoopNight3.Deck.cs unless the plan has a deck of its own
        static readonly Vector3 WinchAt = R(10f, 22.4f); // roof deck
        static readonly Vector3 WindA = R(8.9f, 22.4f); // roof deck
        static readonly Vector3 WindB = R(11.1f, 22.4f); // roof deck
        static readonly Vector3 ChairUp = R(10f, 23.45f); // roof deck
        static readonly Vector3 ChairDown = G0(10f, 24.8f); // forecourt stand
        static readonly Vector3 LettersA = R(13f, 22.7f); // roof deck
        static readonly Vector3 LettersB = R(13.9f, 22.7f); // roof deck
        static readonly Vector3 DeckTop = R(10f, 17.8f); // roof deck
        static readonly Vector3 HeComesUp = R(12.4f, 17.8f); // roof deck
        static readonly Vector3 AtHatch = R(23f, 6.4f); // roof stand
        static readonly Vector3[] HandRoof = { R(11.6f, 21.4f), R(10f, 17.8f), R(10f, 12.2f), R(15f, 9f), R(22.6f, 6.6f) };
        static readonly Vector3[] HandPlant = { C_(23.2f, 4.2f), C_(16.85f, 2.35f), C_(15.95f, 1.25f), C_(15.45f, 0.05f) };
        static readonly Vector3[] HandStreet = { G0(15.25f, 0.05f), G0(7.95f, 8.25f), G0(7.95f, 8.75f), G0(7.55f, 9.25f), G0(6.85f, 9.25f), G0(4.45f, 9.75f), G0(3.65f, 10.25f), G0(0.05f, 21.25f) };

        // co3.05
        static readonly Vector3 CarAt = G0(-6f, 39f); // forecourt stand
        static readonly Vector3 LotLine = G0(-3f, 58f); // forecourt stand
        static readonly Vector3 ChainAt = G0(0.1f, 24.35f); // forecourt thing
        static readonly Vector3 AtChain = G0(0.1f, 25.1f); // forecourt stand
        static readonly Vector3 Shaft = G0(-3.8f, 22f); // entrance stand
        static readonly Vector3 HisWindow = G0(4.6f, 22.4f); // entrance stand
        static readonly Vector3 HeFront = G0(0.6f, 20.4f); // entrance stand
        static readonly Vector3[] HisRound = { G0(0f, 11f), G0(4f, 6.6f), G0(-4.5f, 6f), G0(-13.6f, 1.5f), G0(-9f, -5f), G0(0f, -4.6f) };
        static readonly Vector3 Sheet1 = F(6.6f, 9.8f); // concourse_f stand
        static readonly Vector3 Sheet2 = F(10.6f, -1.2f); // concourse_f stand
        static readonly Vector3 Monkeys = G0(-2.4f, -4.2f); // concourse_g stand
        static readonly Vector3 CrankHook = G0(6.9f, 10.8f); // concourse_g stand

        // co3.06
        static readonly Vector3 JackAt = G0(0.75f, 24.2f); // forecourt thing
        static readonly Vector3 AtJack = G0(0.1f, 25.4f); // forecourt stand
        static readonly Vector3 LiesIn = G0(-0.2f, 22.4f); // entrance stand
        static readonly Vector3 HeStandsIn = G0(-0.2f, 18.9f); // entrance stand
        static readonly Vector3 HeHoldsOut = G0(-2.6f, 20.6f); // entrance stand
        static readonly Vector3 OutThere = G0(-0.2f, 26.6f); // forecourt stand

        // the endings and the last tape
        static readonly Vector3 InWindow = G0(3.2f, 22f); // entrance stand
        static readonly Vector3 HeInWindow = G0(4.1f, 22.3f); // entrance stand
        static readonly Vector3 Seventy = G0(-3f, 20.2f); // entrance stand
    }
}
