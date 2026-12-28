using System;
using System.Collections.Generic;
namespace OneWatching.World
{
    /// <summary>What a beat asks of one door.</summary>
    public readonly struct DoorWant : IEquatable<DoorWant>
    {
        /// <summary>Whether a door is locked for a scene that wants to move it now, while the plan of this beat still waits for him to look away.</summary>
        public static bool StillLocked(bool locked, DoorWant? waits) => locked && !(waits is { Locked: false });
        /** the scene shuts it: does the plan want it locked then? */ public static bool LocksOnceShut(bool locked, DoorWant? waits) => !locked && waits is { Locked: true };
        /** nobody asks anything: as by day */ public readonly bool Day; /** metres of opening */ public readonly float Gap; public readonly bool Locked, /** a grille somebody let down: he can lift it */ Lift;
        public DoorWant(bool day, float gap, bool locked, bool lift) { Day = day; Gap = gap; Locked = locked; Lift = lift; }
        /// <summary>The plan of the night, read for one door. Shut means shut and locked: no handle, no prompt. Ajar and half up are never locked, but a fire door keeps its bar.</summary>
        public static DoorWant Of(NightPlan plan, string door, DoorKind kind, string beat, bool after)
        {
            float? gap = plan.Gap(door, beat, after); if (gap == null) return new DoorWant(true, kind is DoorKind.Shutter or DoorKind.Open ? 99 : 0, kind == DoorKind.Exit, false);
            bool lift = gap.Value > 0 && plan.Lowered(door, beat); return new DoorWant(false, gap.Value, gap.Value <= 0 || kind == DoorKind.Exit, lift);
        }
        public bool Equals(DoorWant o) => Day == o.Day && Gap == o.Gap && Locked == o.Locked && Lift == o.Lift; public override bool Equals(object o) => o is DoorWant w && Equals(w); public override int GetHashCode() => Gap.GetHashCode() ^ (Day ? 1 : 0) ^ (Locked ? 2 : 0) ^ (Lift ? 4 : 0);
    }
    /// <summary>Which doors a new beat has to touch: only those that the plan wants otherwise than before. What the player did to the others stays as he left it.</summary>
    public sealed class DoorSteps
    {
        readonly NightPlan plan; readonly Dictionary<string, DoorWant> last = new(StringComparer.Ordinal); public DoorSteps(NightPlan p) { plan = p; }
        /// <summary>After a reset nothing is known any more: the next beat sets every door.</summary>
        public void Forget() => last.Clear();
        /// <summary>True when the door has to move for this beat. The first beat after a reset touches only what is not as by day.</summary>
        public bool Change(string door, DoorKind kind, string beat, bool after, out DoorWant want) { want = DoorWant.Of(plan, door, kind, beat, after); bool first = !last.TryGetValue(door, out var was), moved = first ? !want.Day : !want.Equals(was); last[door] = want; return moved; }
    }
    /// <summary>When something may change behind the back of the player: not in his sight, not in his way, not beside him.</summary>
    public static class Unseen
    {
        public const float Near = 2.2f; public static bool Now(bool black, bool sees, bool inTheWay, float distance) => black || !sees && !inTheWay && distance > Near;
    }
}
