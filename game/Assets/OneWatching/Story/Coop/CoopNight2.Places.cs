using UnityEngine;
namespace OneWatching
{
    // Every place of the second stretch, in one table, as layout.json has them: x to the east, z to the south. The three helpers turn them round for the engine. tools/story/check_coop2.py reads it and holds it against layout.json: free floor for a body, the right room, every way walkable, hiding places near every hunt.
    public sealed partial class CoopNight2
    {
        static Vector3 B(float x, float z) => new(x, -5f, -z); static Vector3 G0(float x, float z) => new(x, 0f, -z); static Vector3 F(float x, float z) => new(x, 5f, -z); /** how far to the south, as the plan counts */ static float South(Vector3 p) => -p.z;
        // Behind every place: the room it must lie in, and what has to be true of it. stand = a body stands there; thing = it only has to lie in the room; way = a line a drum (.45) is rolled along.

        // co2.01
        static readonly Vector3 AtStraps = F(2f, -31.5f); // home_stock stand
        static readonly Vector3 AtPin = G0(13.8f, -30.8f); // staff_room stand
        static readonly Vector3 MeetUp = F(-29.8f, 8.5f); // concourse_f stand
        static readonly Vector3 MeetDown = G0(-29.8f, -5f); // concourse_g stand
        static readonly Vector3 FigureUp1 = F(-9f, -25.6f); // svc_f_n stand
        static readonly Vector3 FigureUp2 = F(-20f, -25.6f); // svc_f_n stand
        static readonly Vector3 FigureDown1 = G0(4f, -25.6f); // svc_g_n stand
        static readonly Vector3 FigureDown2 = G0(-9f, -25.6f); // svc_g_n stand
        static readonly Vector3 EndUp = F(-24.8f, -25.4f); // svc_f_n stand
        static readonly Vector3 EndDown = G0(-18f, -25.4f); // svc_g_n stand

        // co2.02
        static readonly Vector3 StoreDoor = B(-20f, -3.5f); // mannequin_storage stand
        static readonly Vector3 RowFrom = B(-28.2f, -12.4f); // mannequin_storage stand
        static readonly Vector3 RowTo = B(-23f, -12.4f); // mannequin_storage stand
        static readonly Vector3 LaneLeft = B(-29.3f, -21.4f); // mannequin_storage stand
        static readonly Vector3 LaneRight = B(-22f, -20f); // mannequin_storage stand
        static readonly Vector3 HandLeft = B(-29.3f, -22.4f); // mannequin_storage stand
        static readonly Vector3 HandRight = B(-22f, -21f); // mannequin_storage stand
        static readonly Vector3 LaneLeftIn = B(-29.3f, -11.5f); // mannequin_storage stand
        static readonly Vector3 LaneRightIn = B(-22f, -12.9f); // mannequin_storage stand
        static readonly Vector3 Cord = B(-25.6f, -20.8f); // mannequin_storage thing
        static readonly Vector3 HeComes = B(-15.5f, -12.2f); // mannequin_storage stand
        static readonly Vector3 StoreOut = B(-27f, -25.4f); // svc_b_n stand
        static readonly Vector3 PairLeft = B(-28.3f, -25.6f); // svc_b_n stand
        static readonly Vector3 PairRight = B(-29f, -25.6f); // svc_b_n stand
        /** his round in the dark: only heard. The same on both machines, by the clock they share */ static readonly Vector3[] Round = { B(-15f, -5f), B(-19f, -10.5f), B(-24f, -12f), B(-28f, -11.2f), B(-24f, -8f), B(-18f, -4f) };

        // co2.03
        static readonly Vector3 Table = B(-13f, -31f); // workshop thing
        static readonly Vector3 TableA = B(-14f, -30.3f); // workshop stand
        static readonly Vector3 TableB = B(-12f, -30.3f); // workshop stand
        static readonly Vector3 Crate = B(-10.9f, -28.6f); // workshop thing

        // co2.04
        static readonly Vector3[] WayA = { B(-13f, -29.6f), B(-19.85f, -28.35f), B(-20.35f, -26.35f), B(-22.05f, -25.95f), B(-26.35f, -25.15f), B(-26.75f, -24.35f), B(-26.95f, -22.85f), B(-24.85f, -20.85f), B(-21.95f, -17.35f), B(-20.65f, -8.25f), B(-20.45f, -7.95f), B(-19.95f, -2.85f), B(-19.35f, -1.35f), B(-10.75f, 1.35f), B(-8.25f, 3.85f), B(-8.25f, 5.45f), B(-7.65f, 7.25f), B(-7.25f, 7.65f), B(-5.15f, 8.35f), B(0f, 8.75f) }; // way
        static readonly Vector3[] WayB = { B(0f, 8.75f), B(-0.95f, 11.35f), B(-6.95f, 19.65f), B(-7.35f, 20.55f) }; // way
        const float AtStorageDoor = 39.7f, /** the third corner: out of the store, into the ring */ ThirdCorner = 41.3f;
        static readonly Vector3 Sit = B(0f, 4.6f); // chapel stand
        static readonly Vector3 Watch1 = B(-12f, -25.4f); // svc_b_n stand
        static readonly Vector3 Watch2 = B(-27.4f, -18f); // mannequin_storage stand
        static readonly Vector3 Watch3 = B(-19.2f, -13.5f); // mannequin_storage stand
        static readonly Vector3 Watch4 = B(-23.4f, -4.2f); // mannequin_storage stand
        static readonly Vector3 Watch5 = B(-26f, 0f); // svc_west stand
        static readonly Vector3 Scrape1 = B(-21f, -26f); // svc_b_n stand
        static readonly Vector3 Scrape2 = B(-28.4f, -21.4f); // mannequin_storage stand

        // co2.05
        static readonly Vector3 AtDesk = G0(4.9f, 9.7f); // concourse_g stand
        static readonly Vector3 AtVent = G0(-3.2f, 0f); // concourse_g stand
        static readonly Vector3 Vent = G0(-4.2f, 0f); // concourse_g stand
        static readonly Vector3 UnderVent = B(-4.2f, .5f); // chapel stand
        static readonly Vector3 HeGuards = B(0f, 9.2f); // svc_s stand
        static readonly Vector3 HeWaitsUp = G0(9f, -2.8f); // concourse_g stand

        // co2.06
        static readonly Vector3 AtWheel = B(-10f, 22.1f); // loading cleared
        static readonly Vector3 AtSill = B(-8.4f, 21.9f); // loading cleared
        static readonly Vector3 GetsOffBelow = B(-9f, 21.3f); // loading cleared
        static readonly Vector3 AtBrake = F(-9.9f, 21.3f); // food_court stand
        static readonly Vector3 GetsOffAbove = F(-9f, 20.4f); // food_court stand
        static readonly Vector3 DrumAbove = F(-10.3f, 20.4f); // food_court stand
        static readonly Vector3 CabFoot = B(-9f, 23.1f); // loading thing
        static readonly Vector3 CabHead = F(-9f, 23.1f); // food_court thing

        // co2.07 and co2.08
        static readonly Vector3 HeReturns = B(5f, 20f); // loading stand
        static readonly Vector3 Booth = G0(-22f, 3f); // concourse_g stand
        static readonly Vector3 Riser1 = G0(-16f, -8.5f); // concourse_g stand
        static readonly Vector3 Riser2 = F(-16f, 8.5f); // concourse_f stand
        static readonly Vector3 Poster = G0(-10f, 9f); // concourse_g stand
        static readonly Vector3 AcrossUp = F(-12f, 0f); // concourse_f stand
        static readonly Vector3 AcrossDown = G0(-12f, 5.7f); // concourse_g stand
    }
}
