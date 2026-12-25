using System;
using System.Collections.Generic;
namespace OneWatching
{
    /// <summary>Lists from chapter 9 of the beat sheet.</summary>
    public static class StoryTables
    {
        public readonly struct ClipDef { public readonly string Id, Beat, What; public readonly int Live, Views; public ClipDef(string id, string beat, string what, int live, int views) { Id = id; Beat = beat; What = what; Live = live; Views = views; } }
        public static readonly ClipDef[] Clips =
        {
            new("N01", "c2.04", "one doll, bare shelves", 1100, 40000), new("N02", "c2.05", "the mannequin copying your crouch", 2400, 60000), new("N03", "c2.06", "Peeky under the lamp", 5000, 120000), new("N04", "c2.07", "eight cabinets awake", 6000, 130000), new("N05", "c3.02", "the sixty-first", 9000, 160000),
            new("N06", "c3.06", "feet on the glass", 14000, 210000), new("N07", "c3.08", "twelve of them, mid-reach", 18000, 240000), new("N08", "c4.02", "yourself, on TV", 26000, 310000), new("N09", "c4.04", "the floating flashlight", 33000, 360000), new("N10", "c5.05", "the plinth with your name on it", 61000, 520000),
        };
        public static ClipDef Clip(string id) { foreach (var c in Clips) if (c.Id == id) return c; throw new KeyNotFoundException("no film spot " + id); }

        /// <summary>Hidden dolls. From = first beat in which it is there. Won = not lying around, a scene hands it out.</summary>
        public readonly struct DollDef { public readonly int N; public readonly string Anchor, From; public readonly bool Won; public DollDef(int n, string anchor, string from, bool won = false) { N = n; Anchor = anchor; From = from; Won = won; } }
        public static readonly DollDef[] Dolls =
        {
            new(1, "coffee_counter", "c1.01"), new(2, "arcade_claw", "c1.05", true), new(3, "restroom_stall", "c2.04"), new(4, "fitting_2", "c2.05"), new(5, "cinema_screen", "c2.09"), new(6, "storage_back", "c3.02"),
            new(7, "boiler_valve_c", "c3.04"), new(8, "chapel_angel", "c3.05"), new(9, "generator_panel", "c3.08"), new(10, "volt_vacuums", "c4.02", true), new(11, "food_kitchen", "c4.04"), new(12, "studio_dressing", "c5.05"),
        };
        public static int DollCount(int mask) { int n = 0; for (int i = 0; i < 12; i++) if ((mask >> i & 1) != 0) n++; return n; }
    }
}
