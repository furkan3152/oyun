using System;
using System.Collections.Generic;
namespace OneWatching.Audio
{
    public enum Bus { Sfx, Music, Ambience, Voice, Ui, Critical, Body }
    /// <summary>What the mix needs to know about a sound, by the first matching name prefix.</summary>
    public sealed class SoundInfo
    {
        public string Prefix, Caption; public Bus Bus; public float Distance, Gain, Vary, CaptionEvery, CaptionRange; public int Priority; public bool Critical => Bus == Bus.Critical; /** whoever may come for him makes it: it carries further than a door or a tap, and a wall never swallows it */ public readonly bool Hunter, /** the same for what the night tells from the other end of the hall: the chain, the key, the big steel, her tune in the lift shaft */ Far, /** nothing is taken away from these and nobody is beside them: the applause, which is his, and the glass floor when it goes */ Around, /** the same for a single pair of hands, only that it has a place */ Kept;
        public SoundInfo(string prefix, Bus bus, float distance = 22, float gain = 1, float vary = .04f, int priority = 128, string caption = null, float every = 4, float range = 0, bool far = false) { Prefix = prefix; Bus = bus; Distance = distance; Gain = gain; Vary = vary; Priority = priority; Caption = caption; CaptionEvery = every; CaptionRange = range > 0 ? range : distance; Hunter = Critical || prefix.StartsWith("peeky_", System.StringComparison.Ordinal) || prefix.StartsWith("mannequin_", System.StringComparison.Ordinal); Around = prefix is "applause" or "glass_shatter"; Kept = Around || prefix == "clap"; Far = Hunter || far || Around; }
    }
    public static class SoundTable
    {
        static readonly SoundInfo Other = new("", Bus.Sfx);
        /// <summary>Order matters: longer prefixes first. Caption = line id in ui_audio.json. Critical sounds are never culled, stolen or filtered away.</summary>
        public static readonly SoundInfo[] All =
        {
            new("scrape", Bus.Critical, 44, 1, .015f, 0, "cap_scrape", .35f), new("mannequin_step", Bus.Critical, 60, 1, .015f, 0, "cap_scrape", .35f, 44), new("mannequin_scrape", Bus.Critical, 60, 1, .015f, 0, "cap_scrape", .35f, 44), new("porcelain_scrape", Bus.Critical, 30, 1, .015f, 0, "cap_scrape", .35f),
            new("peeky_step_back", Bus.Critical, 30, 1, .03f, 0, "cap_peeky_back", .5f), new("peeky_step", Bus.Critical, 60, 1, .03f, 0, "cap_peeky_step", .5f, 44), new("peeky_walk", Bus.Critical, 44, 1, .03f, 0, "cap_peeky_step", .5f), new("lens", Bus.Critical, 30, 1, 0, 0, "cap_lens", 1.2f),
            new("peeky_tap", Bus.Critical, 26, 1, .02f, 8, "cap_glass_tap", 1.5f), new("peeky_clap", Bus.Critical, 30, 1, 0, 8, "cap_clap_one", 1.5f), new("peeky_stitch", Bus.Sfx, 40, 1.4f, .03f, 24, "cap_stitch", 5), new("peeky_hum", Bus.Sfx, 40, 1.4f, 0, 24, "cap_hum_three", 6), new("peeky_servo", Bus.Sfx, 26, 1, .03f, 32, "cap_lens", 3), new("peeky_breath", Bus.Sfx, 26, 1, .03f, 32, "cap_breath_near", 9, 12), new("peeky_", Bus.Sfx, 26, 1, .03f, 32),
            // he is above, in the ceiling or on the glass
            new("steps_above", Bus.Sfx, 26, 1, .03f, 32, "cap_peeky_step", 3), new("whispers_name", Bus.Sfx, 22, 1, 0, 40, "cap_name", 8), new("cabinets_scream", Bus.Sfx, 22, 1, 0, 60, "cap_cabinets", 20, 34), new("keys_jingle", Bus.Sfx, 26, 1, .03f, 60, "cap_keys", 4), new("phone_buzz", Bus.Sfx, 16, .8f, 0, 50, "cap_phone_buzz", 6),
            new("mannequin_turn_many", Bus.Sfx, 24, 1, .03f, 48, "cap_turn_many", 2), new("mannequin_turn", Bus.Sfx, 24, 1, .03f, 48, "cap_turn", 3),
            new("mannequin_", Bus.Sfx, 24, 1, .03f, 48), new("glass_crack", Bus.Sfx, 40, 1, .03f, 24, "cap_glass_crack", 1), new("glass_shatter", Bus.Sfx, 60, 1, .02f, 8, "cap_glass_break", 3), new("glass_tap", Bus.Critical, 26, 1, .02f, 8, "cap_glass_tap", 1.5f),
            new("applause", Bus.Sfx, 40, 1.5f, 0, 24, "cap_applause", 8), new("clap_table", Bus.Sfx, 22, .8f, 0, 90, "cap_applause", 20), new("clap", Bus.Sfx, 34, 1.8f, .02f, 24, "cap_clap_one", 2, far: true), new("crowd", Bus.Sfx, 34, 1, 0, 40, "cap_crowd", 12), new("monkey", Bus.Sfx, 26, 1, .03f, 60, "cap_toy", 6), new("toy", Bus.Sfx, 24, 1, .03f, 60, "cap_toy", 6),
            new("jingle_", Bus.Sfx, 26, .8f, 0, 16), new("pa_", Bus.Sfx, 60, 1, 0, 30, "cap_pa", 10), new("phone_ring", Bus.Sfx, 16, 1, 0, 20, "cap_phone", 4), new("phone_", Bus.Sfx, 14, .8f, 0, 50),
            new("foot_", Bus.Sfx, 20, .8f, .07f, 150), new("footstep", Bus.Sfx, 20, .8f, .07f, 150), new("steam_", Bus.Sfx, 26, .9f, .03f, 80, "cap_steam", 5), new("knock", Bus.Sfx, 24, 1, .02f, 30, "cap_knock", 2), new("doll_jingle", Bus.Sfx, 90, 2.4f, 0, 24, "cap_jingle", 9, far: true), new("doll_", Bus.Sfx, 14, .9f, 0, 24), new("shutter_slam", Bus.Sfx, 150, 1, .02f, 30, "cap_door_slam", 1, 50, true), new("shutter_rattle", Bus.Sfx, 42, 1, .03f, 60, "cap_shutter", 5), new("shutter", Bus.Sfx, 80, 1, .03f, 60, "cap_shutter", 5, 46, true), new("ladder_down", Bus.Sfx, 36, 1, .02f, 50, "cap_ladder", 2), new("ladder_", Bus.Sfx, 18, .9f, .05f, 110), new("lift_ding", Bus.Sfx, 34, .8f, 0, 50, "cap_lift", 3), new("lift_move", Bus.Sfx, 16, .8f, 0, 90), new("lift_", Bus.Sfx, 18, .8f, .02f, 90), new("light_row_off", Bus.Sfx, 40, 1, .03f, 40, "cap_lamps_off", 3), new("light_switch_far", Bus.Sfx, 34, .7f, .03f, 80), new("elec_spark", Bus.Sfx, 26, .9f, .05f, 60, "cap_spark", 4), new("breaker_trip", Bus.Sfx, 34, 1, .02f, 40, "cap_breaker_trip", 1.5f),
            new("door_slam", Bus.Sfx, 40, 1, .03f, 30, "cap_door_slam", 1), new("door_metal_slam", Bus.Sfx, 42, 1, .03f, 30, "cap_door_slam", 1), new("door_wood_slam", Bus.Sfx, 36, 1, .03f, 30, "cap_door_slam", 1), new("door_exit_alarm", Bus.Sfx, 40, .8f, 0, 40, "cap_alarm", 6), new("door_", Bus.Sfx, 26, .9f, .03f, 70, "cap_door", 3, 14),
            new("vacuum", Bus.Sfx, 18, .8f, .02f, 90, "cap_vacuum", 12), new("generator", Bus.Sfx, 40, 1, 0, 60, "cap_generator", 20), new("arcade", Bus.Sfx, 26, .9f, 0, 110), new("whistle_zipper", Bus.Sfx, 10, 1, .05f, 150), new("whistle", Bus.Sfx, 30, 1, 0, 60, "cap_whistle", 5), new("guard_whistle", Bus.Sfx, 30, 1, 0, 60, "cap_whistle", 5),
            new("mg_spark", Bus.Sfx, 26, .9f, .06f, 40, "cap_spark", 1.5f), new("mg_fuse_blow", Bus.Sfx, 28, .9f, .04f, 40, "cap_spark", 1.5f), new("mg_trip", Bus.Sfx, 34, 1, .02f, 40, "cap_breaker_trip", 1.5f), new("mg_relief", Bus.Sfx, 34, .8f, .02f, 40, "cap_steam", 2), new("mg_crank_slip", Bus.Sfx, 40, 1, .02f, 40, "cap_crank_slip", 1.5f), new("mg_howl", Bus.Sfx, 26, .7f, .03f, 40, "cap_feedback", 2), new("mg_lockout", Bus.Sfx, 26, .6f, 0, 40, "cap_alarm", 5), /* somebody else turns it too: he is heard across the hall */ new("mg_crank_turn", Bus.Sfx, 34, .8f, .035f, 70), new("mg_ratchet", Bus.Sfx, 34, .8f, .035f, 70), new("mg_", Bus.Sfx, 14, .8f, .035f, 70),
            new("breath_in_close", Bus.Critical, 18, 1, .01f, 8, "cap_breath_close", 3), new("heart", Bus.Body, 14, 1, 0, 90), new("breath", Bus.Body, 14, 1, .02f, 90), new("body_fall", Bus.Sfx, 26, 1, .03f, 40), new("body_", Bus.Body, 1, 1, .02f, 90), new("amb_", Bus.Ambience, 30, 1, 0, 170), new("room_", Bus.Ambience, 30, 1, 0, 170), new("ui_", Bus.Ui, 14, 1, 0, 20), new("cam_rec", Bus.Ui, 22, 1, 0, 20), new("vo_", Bus.Voice, 24, 1, 0, 6),
            new("sting", Bus.Sfx, 60, 1, 0, 10), new("keypad_key", Bus.Sfx, 14, .8f, 0, 70),
            // the last seconds of a life are never the sound that gives way to another
            new("kill_", Bus.Sfx, 16, 1, .03f, 8), new("tock", Bus.Sfx, 26, 1, 0, 4),
            // cars, chain, the street
            new("car_leaves", Bus.Sfx, 60, 1, 0, 40), new("car_springs", Bus.Sfx, 16, 1, .02f, 40), new("car_", Bus.Sfx, 26, 1, .03f, 40), new("truck_", Bus.Sfx, 36, 1, .03f, 40), new("small_car", Bus.Sfx, 26, 1, 0, 60), new("tires_", Bus.Sfx, 46, 1, .02f, 30), new("horn_", Bus.Sfx, 60, 1, .01f, 40), new("wipers_", Bus.Sfx, 10, 1, 0, 90), new("jack_blow", Bus.Sfx, 46, 1, .01f, 16), new("fist_glass", Bus.Sfx, 44, 1, .05f, 24), new("handle_", Bus.Sfx, 40, 1, .03f, 40),
            new("chain_run", Bus.Sfx, 40, 1, .02f, 24), new("chain_ground", Bus.Sfx, 46, 1, .02f, 24), new("chain_link", Bus.Sfx, 140, 1, .07f, 40, far: true), new("chain_drag", Bus.Sfx, 110, 1, .02f, 40, far: true), new("bolt_cutter", Bus.Sfx, 34, 1, .02f, 24), new("padlock_", Bus.Sfx, 140, 1, 0, 24, far: true), new("key_unlock", Bus.Sfx, 70, 1, .02f, 40, far: true), new("radio_chatter", Bus.Sfx, 60, 1, 0, 60, far: true),
            // what tells on him: carried, dropped, hidden in
            new("coin_land", Bus.Sfx, 34, 1, .04f, 60), new("coins_rattle", Bus.Sfx, 24, 1, .05f, 60), new("porcelain_drop", Bus.Sfx, 40, 1, .04f, 40), new("fuel_drip", Bus.Sfx, 9, 1, .08f, 150), new("fuel_can", Bus.Sfx, 30, 1, .04f, 60), new("hangers_", Bus.Sfx, 20, 1, .05f, 60), new("seat_flip", Bus.Sfx, 30, 1, .04f, 60),
            // the building by itself: on the ambience slider, and the first thing to give way
            new("vending", Bus.Ambience, 11, 1, 0, 150), new("clock_", Bus.Ambience, 6, 1, 0, 160), new("popcorn_loop", Bus.Ambience, 15, 1, 0, 150), new("tv_wall", Bus.Ambience, 18, 1, 0, 150), new("elec_hum", Bus.Ambience, 6, 1, 0, 160), new("drip", Bus.Ambience, 14, 1, .08f, 170), new("far_", Bus.Ambience, 60, 1, .03f, 140), new("roof_tick", Bus.Ambience, 60, 1, .05f, 150), new("birds_", Bus.Ambience, 60, 1, 0, 60),
        };
        static readonly Dictionary<string, string> same = new(StringComparer.Ordinal)
        {
            ["body_in"] = "breath_in_slow", ["body_out"] = "breath_out_slow", ["mannequin_step"] = "mannequin_scrape", ["scrape"] = "mannequin_scrape",
            // recorded by now; the neighbour only speaks if the file is missing
            ["ladder_down"] = "shutter_down", ["ladder_step"] = "foot_metal", ["mg_key_soft"] = "switch_click",
        };
        /// <summary>Another recording that says the same thing, tried before the synthetic stand-in.</summary>
        public static string Alias(string name)
        {
            if (same.TryGetValue(name, out var other)) return other;
            if (name.StartsWith("door_", StringComparison.Ordinal) && name.EndsWith("_metal", StringComparison.Ordinal)) return name == "door_locked_metal" ? "door_locked" : name.Substring(0, name.Length - 5) + "exit"; // the staff doors are the smaller sisters of the fire door
            if (name.StartsWith("keypad_key_", StringComparison.Ordinal)) return "keypad_key"; if (name.StartsWith("peeky_breath_", StringComparison.Ordinal) && name != "peeky_breath_loop") return "peeky_breath";
            return name.StartsWith("footstep_", StringComparison.Ordinal) ? "foot_" + name.Substring(9) : null;
        }
        static readonly Dictionary<string, SoundInfo> cache = new(StringComparer.Ordinal);
        public static SoundInfo Of(string name) { if (cache.TryGetValue(name, out var i)) return i; i = Other; foreach (var s in All) if (name.StartsWith(s.Prefix, StringComparison.OrdinalIgnoreCase)) { i = s; break; } return cache[name] = i; }
    }
}
