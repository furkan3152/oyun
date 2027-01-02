using UnityEngine;
namespace OneWatching.Chars
{
    /// <summary>
    /// When a hiding counts: once, with a hunter near, and never when somebody watched the player climb in or OCCUPIED hangs outside.
    /// The answer of HideMemory is kept for as long as the player stays in there.
    /// </summary>
    public sealed class HideWatch
    {
        public const float Near = 18f, /** crouching behind counters goes on and off; this long it is still the same hiding */ CoverGap = 20f, CoverAfter = 1.5f;
        public string Place { get; private set; } public string Family { get; private set; } public bool Counted { get; private set; } public HideHabit Habit { get; private set; } float inside, away; bool spoiled;
        public bool Hiding => Family != null && away <= 0f; public float Seconds => Hiding ? inside : 0f;
        void Fresh() { Place = Family = null; Counted = spoiled = false; Habit = HideHabit.Elsewhere; inside = away = 0; }
        public void Reset() => Fresh();
        /// <returns>true in the moment it is counted</returns>
        public bool Tick(float dt, string place, string family, bool seen, bool marked, bool hunterNear, HideMemory memory)
        {
            if (family == null) { if (Family != null && (away += dt) > (Family == HideKinds.Cover ? CoverGap : 0f)) Fresh(); return false; }
            if (family != Family || family != HideKinds.Cover && place != Place) { Fresh(); Family = family; } Place = place; away = 0; inside += dt; spoiled |= seen;
            if (Counted || spoiled || marked || !hunterNear || family == HideKinds.Cover && inside < CoverAfter) return false;
            Counted = true; Habit = memory?.Used(family, place) ?? HideHabit.Elsewhere; return true;
        }
    }

    /// <summary>What one figure knows of the player. It does not search: once a place or a counter lies between them it goes to where it saw him last, and stands there.</summary>
    public struct LastSight
    {
        Vector3 at; public bool Known { get; private set; } public bool Hidden { get; private set; }
        /// <param name="inSight">IPlayer.VisibleFrom: walls do not count, only what he hides in or behind</param>
        public Vector3 Goal(bool inSight, Vector3 player, Vector3 self) { Hidden = !inSight; if (inSight) { at = player; Known = true; } return Known ? at : self; }
        public void Forget() { Known = Hidden = false; }
    }

    /// <summary>Does the player like to look at him? Every meeting of the listed beats is one chance: long in the middle of the view is for it, hardly ever is against it, everything between is nothing.</summary>
    public sealed class LookTally
    {
        public const float For = 1.2f, Against = .4f, OnScreen = 3f, Far = 26f, /** out of the picture this long, and the next time is another meeting */ Apart = 6f;
        static readonly string[] beats = { "c1.02", "c1.07", "c2.06", "c2.08", "c3.06", "c4.02", "c4.06" }; static int Chances(string beat) => System.Array.IndexOf(beats, beat) < 0 ? 0 : beat == "c1.07" ? 1 : 2;
        string beat; int number; float shown, centred, gone; bool open;
        /// <returns>+1 for, -1 against, 0 nothing to say yet; entry names the chance</returns>
        public int Tick(float dt, string shortBeat, bool onScreen, bool centre, float distance, out string entry)
        {
            entry = null; if (shortBeat != beat) { beat = shortBeat; number = 0; open = false; gone = Apart; } int most = Chances(beat); if (most == 0) return 0;
            if (!onScreen || distance > Far) { gone += dt; if (open && gone > Apart) open = false; return 0; }
            if (!open) { if (gone < Apart || number >= most) { gone = 0; return 0; } open = true; number++; shown = centred = 0; } gone = 0; if (shown < 0) return 0;
            shown += dt; if (centre) centred += dt; int r = centred > For ? 1 : shown >= OnScreen && centred < Against ? -1 : 0; if (r != 0) { entry = beat + ".look_" + number; shown = -1; } return r;
        }
    }
}
