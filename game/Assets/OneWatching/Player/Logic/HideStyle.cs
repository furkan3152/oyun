using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.PlayerLogic
{
    /// <summary>What walking does inside: out into the open, one shift at a time, or crawling along.</summary>
    public enum HideWay { Out, Shift, Crawl }
    /// <summary>What is in front of the eyes. HideShapes builds it.</summary>
    public enum HideView { Slits, Bags, Gap, UnderDoor, Floor, Hole, Slats, Window, Ankles, Balls, Cloth, Dark }

    /// <summary>One kind of hiding place: what it costs to get in, what it gives away, what one can do inside. Distances in metres, times in seconds, loudness 0..1 as for IEnemies.MakeNoise.</summary>
    public sealed class HideStyle
    {
        public string Family; public HideView View; public HideWay Way;
        /** the way in and the way out */ public float Enter = .8f, Leave = .5f, InNoise = .12f, OutNoise = .14f; public string InSound = "hide_enter", OutSound = "cloth_move", StirSound = "cloth_move";
        /** how far the head turns to each side, up, down */ public float Yaw = 58f, Up = 28f, Down = 32f;
        /** degrees a second the head may turn before the place answers. 0: it never does */ public float Turn; /** ... and how loudly it answers */ public float TurnNoise;
        /** feet stand on the floor and are seen from here. 0: no feet to see */ public float Feet; /** they can be pulled up */ public bool FeetUp; /** and that makes the breath run out this much faster */ public float FeetCost = 1f;
        /** seen from here while the place moves, while he leans to the opening, with his own lamp on, with light behind him */ public float Stirs, Peek = 3.5f, Lamp = 9f, Outline;
        /** the cloth moves with every breath he does not hold; breath fogs the opening */ public float Breathes, Fogs;
        /** how fast a held breath runs out, 1 = in the open */ public float Air = 1f; /** the part of his breathing that is heard outside */ public float Leak = .6f;
        /** how much of the world he does not hear, and how much while he leans to the opening */ public float Deaf, DeafPeek;
        /** one shift: how far, how long, how loud; how far from the place he can get */ public float Step, StepSeconds = .45f, StepNoise, Reach;
        /** the place goes on moving after he is in; the mark he leaves is seen from here for so long */ public float Rings, Dent, DentSeconds;
        /** he has to be in front of the opening to see anything */ public bool Front = true;

        static readonly Dictionary<string, HideStyle> all = Build();
        public static IEnumerable<HideStyle> All => all.Values;
        /// <summary>By family (Layout.Anchor.Family). An unknown one is a plain dark corner behind cloth.</summary>
        static readonly float[] turns = { 0f, 40f, -40f, 75f, -75f, 110f, -110f, 145f, -145f, 180f };
        /// <summary>Where he can come out when he did not walk in: in front first, then round it.</summary>
        public static IEnumerable<Vector3> WaysOut(Vector3 pos, Vector3 forward) { foreach (float r in new[] { .95f, 1.35f, 1.75f }) foreach (float t in turns) yield return pos + Quaternion.Euler(0f, t, 0f) * forward * r; }
        /// <summary>Where one has to look. Low places are looked at low: a bed, a row of seats, a carton.</summary>
        public static Vector3 FocusOf(Layout.Anchor a)
        {
            float y = a.Eye != 0f ? Mathf.Clamp(a.Eye * .8f, .35f, 1.15f) : a.Kind == "ballpit" || a.Kind == "crate" ? 0.7f : 1.15f; return a.Pos + Vector3.up * (a.Eye < 0f || a.Eye > 1.7f ? Mathf.Clamp(a.Eye, .15f, 1.5f) : y) + a.Forward * 0.25f;
        }
        public static HideStyle Of(string family) => family != null && all.TryGetValue(family, out var s) ? s : all["curtain"];
        static Dictionary<string, HideStyle> Build()
        {
            var d = new Dictionary<string, HideStyle>(StringComparer.Ordinal); void Add(HideStyle s) => d[s.Family] = s;
            // walks in, no animation; the hangers tell on him for two seconds, the feet as long as he is there
            Add(new() { Family = "rack", View = HideView.Slits, Enter = .3f, Leave = .2f, InNoise = .22f, OutNoise = .22f, InSound = "hangers_ring", OutSound = "hangers_ring", StirSound = "hangers_ring", Turn = 110f, TurnNoise = .12f, Yaw = 180f, Down = 60f, Feet = 3f, Stirs = 4.5f, Rings = 2f, Front = false });
            // the outline is the disguise: whoever turns his head is no garment bag
            Add(new() { Family = "rail", View = HideView.Bags, Enter = .9f, Leave = .6f, InSound = "garment_bags", OutSound = "garment_bags", StirSound = "garment_bags", Turn = 14f, TurnNoise = .06f, Yaw = 70f, Stirs = 6f, Peek = 4.5f, Rings = 1.2f, Front = false });
            Add(new() { Family = "curtain", View = HideView.Gap, Enter = .75f, Leave = .5f, InSound = "curtain_soft", OutSound = "curtain_open", StirSound = "curtain_soft", Turn = 90f, TurnNoise = .06f, Feet = 4f, FeetUp = true, Stirs = 4f, Outline = 6f });
            Add(new() { Family = "stall", View = HideView.UnderDoor, Enter = 1.1f, Leave = .8f, InNoise = .2f, OutNoise = .22f, InSound = "stall_close", OutSound = "stall_open", StirSound = "foot_shuffle", Turn = 120f, TurnNoise = .08f, Feet = 5f, FeetUp = true, FeetCost = 1.6f, Peek = 3f, Lamp = 7f });
            Add(new() { Family = "under", View = HideView.Floor, Enter = 2f, Leave = 2f, InNoise = .14f, OutNoise = .14f, InSound = "foot_shuffle", OutSound = "foot_shuffle", StirSound = "cloth_move", Turn = 100f, TurnNoise = .05f, Yaw = 80f, Up = 12f, Down = 18f, Peek = 5f, Lamp = 12f, Leak = .7f, Front = false });
            Add(new() { Family = "box", View = HideView.Hole, Way = HideWay.Shift, Enter = 1.3f, Leave = 1.3f, InNoise = .2f, OutNoise = .2f, InSound = "carton_in", OutSound = "carton_in", StirSound = "carton_shift", Yaw = 34f, Up = 18f, Down = 22f, Stirs = 6f, Peek = 2f, Lamp = 6f, Leak = .4f, Step = .18f, StepNoise = .2f, Reach = 1.6f });
            // full of metal: nothing holds the breath better, nothing tells more about an elbow
            Add(new() { Family = "locker", View = HideView.Slats, Enter = .8f, Leave = .7f, InNoise = .2f, OutNoise = .24f, InSound = "locker_close", OutSound = "locker_open", StirSound = "locker_bump", Turn = 60f, TurnNoise = .42f, Yaw = 40f, Up = 16f, Down = 24f, Peek = 2f, Lamp = 7f, Fogs = 2.5f, Air = .7f, Leak = .35f });
            Add(new() { Family = "booth", View = HideView.Window, Enter = .75f, Leave = .5f, InSound = "curtain_soft", OutSound = "curtain_open", StirSound = "cloth_move", Yaw = 75f, Up = 30f, Down = 40f, Peek = 4f, Leak = .5f });
            Add(new() { Family = "row", View = HideView.Ankles, Way = HideWay.Crawl, Enter = .9f, Leave = .7f, InSound = "foot_shuffle", OutSound = "foot_shuffle", StirSound = "popcorn_crunch", Yaw = 170f, Up = 30f, Down = 60f, Stirs = 3f, Peek = 6f, Lamp = 12f, Leak = .8f, Step = .55f, StepNoise = .16f, Reach = 5f, Front = false });
            Add(new() { Family = "ballpit", View = HideView.Balls, Way = HideWay.Crawl, Enter = 1.8f, Leave = 1.6f, InNoise = .3f, OutNoise = .3f, InSound = "ballpit_splash", OutSound = "ballpit_move", StirSound = "ballpit_move", Yaw = 120f, Up = 30f, Down = 10f, Turn = 80f, TurnNoise = .1f, Stirs = 5f, Peek = 7f, Lamp = 6f, Leak = .3f, Deaf = .35f, DeafPeek = .05f, Step = .35f, StepNoise = .18f, Reach = 1.8f, Dent = 4f, DentSeconds = 10f, Front = false });
            Add(new() { Family = "sheet", View = HideView.Cloth, Way = HideWay.Shift, Enter = 1.1f, Leave = .6f, InSound = "dust_sheet", OutSound = "dust_sheet", StirSound = "dust_sheet", Turn = 45f, TurnNoise = .05f, Yaw = 70f, Stirs = 5f, Peek = 3f, Breathes = 2.2f, Step = .32f, StepSeconds = .55f, StepNoise = .07f, Reach = 8f, Front = false });
            // nobody finds him here and he hears nothing: when to open is his to decide
            Add(new() { Family = "deaf", View = HideView.Dark, Enter = 1.4f, Leave = 1.2f, InNoise = .22f, OutNoise = .2f, InSound = "fridge_close", OutSound = "fridge_open", StirSound = "cloth_move", Yaw = 50f, Peek = 3f, Lamp = 0f, Leak = 0f, Deaf = .96f, DeafPeek = .35f });
            return d;
        }
    }
}
