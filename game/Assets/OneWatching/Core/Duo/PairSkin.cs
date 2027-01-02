using System;
namespace OneWatching
{
    /// <summary>What the night has put on the hands of these two, read from its state: the same on both machines, for the hands somebody sees himself and for the body his friend sees (16, 1.2.5 and 1.6). Pure: names of pictures, and a side.</summary>
    public static class PairSkin
    {
        /** numbers of the night: 1 the right wrist, 2 the left */ public const string WristD = "wrist_d", WristZ = "wrist_z";
        /// <summary>The state of a pair of hands in the names of the pictures, "" for clean ones.</summary>
        /// <param name="bare">he has pulled the gloves off himself, in the car</param>
        public static string Hands(Marks m, bool cut, string beat, bool bare = false)
        {
            if ((m & Marks.Gloves) != 0 && !bare) return cut ? "gloves_spot" : "gloves"; if (!cut) return ""; // the red comes through the white
            string s = beat != null ? Beats.Short(beat) : ""; return s is "co1.05" or "co1.06" or "co1.07" ? "cut" : s.StartsWith("co1", StringComparison.Ordinal) || s.StartsWith("co2", StringComparison.Ordinal) ? "plaster" : "plaster_dirty";
        }
        /// <summary>Head and hands of the whole body are one picture. The stitch comes third, so whoever has it wears the gloves.</summary>
        public static string Body(Marks m, bool cut, string beat, bool bare = false) { string h = Hands(m, cut, beat, bare); return (m & Marks.Stitch) != 0 && (m & Marks.Gloves) != 0 && !bare ? h + "_stitch" : h; }
        /// <summary>The same picture in this state: "T_Zoe_FP_Hands_BC" becomes "T_Zoe_FP_Hands_gloves_BC". Null when this is not the clean picture of somebody's skin.</summary>
        public static string Picture(string clean, string state)
        {
            if (string.IsNullOrEmpty(clean) || string.IsNullOrEmpty(state)) return null; int i = clean.LastIndexOf('_'); if (i <= 0) return null; string b = clean.Substring(0, i); return b.EndsWith("_FP_Hands", StringComparison.Ordinal) || b is "T_Danny_Head" or "T_Zoe_Head" ? b + "_" + state + clean.Substring(i) : null;
        }
        /// <summary>The wrist he pulled the band over in the car, and the other one since somebody has straightened it.</summary>
        /// <param name="who">0 Danny, 1 Zoe</param><param name="wrist">1 right, 2 left, 0 nobody has asked: he right, she left</param>
        public static bool OnTheRight(int who, int wrist, Marks m) { bool right = wrist == 0 ? who == 0 : wrist == 1; return (m & Marks.Band) != 0 ? !right : right; }
        /** in the car they are still putting them on */ public static bool Banded(string beat, int wrist) => wrist != 0 || beat != null && Beats.Short(beat) != "co1.01";
    }
}
