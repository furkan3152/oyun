using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Chars
{
    public struct PoseContext { public float Distance; public bool Crouching, Running, Filming, Hiding, Flashlight, WasLit, Posing, Working; public bool Lethal; }

    /// <summary>
    /// Chooses the pose of every step so that the steps read as one sentence:
    /// "I noticed you. Hello. Is this how you do it? Don't look. Hold still."
    /// </summary>
    public sealed class PoseSentence
    {
        public const int Notice = 0, Greet = 1, Copy = 2, Cover = 3, Reach = 4;
        public int Beat { get; private set; } = -1; public string Current { get; private set; } = "idle"; readonly string home; Rng rng; int roll;
        public PoseSentence(string home, int seed) { this.home = string.IsNullOrEmpty(home) ? "idle" : home; Current = this.home; rng = new Rng(seed); }
        public void Reset() { Beat = -1; Current = home; }
        static int BeatFor(float d) => d > 9f ? Notice : d > 6.5f ? Greet : d > 4f ? Copy : d > 2.4f ? Cover : Reach;

        /// <summary>Never skips back while approaching, and never says the same word twice in a row.</summary>
        public string Next(in PoseContext c, ICollection<string> neighbours = null)
        {
            int want = BeatFor(c.Distance); Beat = want > Beat ? Mathf.Min(Beat + 2, want) : want < Beat - 1 ? want : Beat;
            if (Beat < 0) Beat = 0; string p = null; roll = rng.Int(12);
            for (int i = 0; i < 6; i++) { var q = Pick(Beat, c, i); if (q == null) break; if (q != Current && (neighbours == null || !neighbours.Contains(q))) { p = q; break; } p ??= q != Current ? q : null; }
            return Current = p ?? (Current == "stand" ? "head_turn" : "stand");
        }
        static readonly string[] notice = { "head_turn", "look_over_shoulder", "stand", "hand_on_hip" }, greet = { "wave", "wave_low", "present" }, cover = { "cover_eyes", "peek_fingers", "shush" }, reach = { "reach", "reach_low", "offer_hand" };
        string Pick(int beat, in PoseContext c, int attempt)
        {
            switch (beat)
            {
                case Notice: return attempt < notice.Length ? notice[(attempt + roll) % notice.Length] : null;
                case Greet: return attempt < greet.Length ? greet[(attempt + roll % 2) % greet.Length] : null;
                case Copy:
                    if (attempt == 0) return Mirror(c); if (attempt == 1) return "copy_stand"; return attempt == 2 ? "present" : null;
                case Cover: if (attempt == 0 && (c.WasLit || c.Flashlight)) return "cover_eyes"; if (attempt == 0 && c.Hiding) return "shush"; return attempt < cover.Length + 1 ? cover[(attempt + roll) % cover.Length] : null;
                default: if (attempt == 0) return c.Lethal ? "reach" : Mirror(c); if (attempt == 1 && (c.Crouching || c.Working)) return "reach_low"; return attempt < reach.Length + 1 ? reach[attempt % reach.Length] : null;
            }
        }
        /// <summary>How somebody is in a hiding place. Most kinds leave no choice; a box or a sheet goes by the height of the eyes.</summary>
        public static string Inside(string family, float eye) => family switch { "locker" or "rail" or "rack" => "stand", "booth" => "sit", "under" => "lie_front", "row" or "ballpit" or HideKinds.Cover => "copy_crouch", HideKinds.Pose => "copy_pose", "curtain" or "stall" when eye <= 0 => "stand", _ => eye > 1.35f ? "stand" : eye > 1f ? "sit" : "copy_crouch" };
        /// <summary>The body Danny showed it last.</summary>
        public static string Mirror(in PoseContext c) => c.Hiding ? "knock" : c.Working || c.Crouching ? "copy_crouch" : c.Filming ? "copy_film" : c.Posing ? "copy_pose" : c.Running ? "copy_run" : c.Flashlight ? "copy_flashlight" : "copy_stand";
    }
}
