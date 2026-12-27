using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.World
{
    /// <summary>Which rooms are kept ready. The mall has parts that never see each other; the ones he is not in and not next to cost nothing, their things are not even offered to the camera. A mall with one district is always awake.</summary>
    public sealed class Districts
    {
        /// <summary>Seconds a room stays ready after he has left its neighbourhood, so that walking to and fro through a door costs nothing.</summary>
        public const float Linger = 6f; /** doors between him and a room that is made ready before he can see it */ public const int Ahead = 2;
        readonly RoomPortals rooms; readonly RoomMask[] near; readonly float[] left; readonly RoomMask always;
        public RoomMask Awake { get; private set; }
        public Districts(RoomPortals r, int zones)
        {
            rooms = r; left = new float[zones]; near = new RoomMask[r.Count]; Awake = RoomMask.First(zones); always = Awake & ~r.All;
            for (int i = 0; i < r.Count; i++) { for (int k = 0; k < r.Count; k++) if (r[k].District == r[i].District) near[i] |= RoomMask.Bit(k); var edge = RoomMask.Bit(i); for (int s = 0; s < Ahead; s++) { var next = edge; for (int k = 0; k < r.Count; k++) if (edge.Has(k)) next |= Beside(k); edge = next; } near[i] |= edge; }
        }
        // Ladders and the lift count here: the place they lead to must be there when he arrives.
        RoomMask Beside(int room) { var m = RoomMask.None; foreach (var p in rooms.Portals) if (p.A == room) m |= RoomMask.Bit(p.B); else if (p.B == room) m |= RoomMask.Bit(p.A); return m; }
        public RoomMask Near(int room) => room >= 0 && room < near.Length ? near[room] : rooms.All;
        /// <param name="room">where he is; below 0 when nobody knows: then everything is kept</param>
        /// <param name="seen">what a camera sees now: that is always awake at once</param>
        public RoomMask Tick(float dt, int room, RoomMask seen)
        {
            var want = Near(room) | seen | always; for (int i = 0; i < left.Length; i++) left[i] = want.Has(i) ? Linger : left[i] - dt;
            var now = want; for (int i = 0; i < left.Length; i++) if (left[i] > 0) now |= RoomMask.Bit(i); return Awake = now;
        }
        public void Reset() { for (int i = 0; i < left.Length; i++) left[i] = Linger; Awake = RoomMask.First(left.Length); }
    }
    /// <summary>Spreads the work of waking rooms over a few frames. What is in view comes first.</summary>
    public sealed class WakeQueue
    {
        readonly List<int> list = new(); RoomMask done; public RoomMask Done => done; public WakeQueue(RoomMask awake) { done = awake; }
        /// <summary>Wakes one room out of turn. False when it is awake.</summary>
        public bool Take(int zone) { if (done.Has(zone)) return false; done |= RoomMask.Bit(zone); return true; }
        /// <summary>The next room to change and whether it wakes; false when all is as it should be. Rooms in view go first, then those that wake, then those that sleep.</summary>
        public bool Next(RoomMask want, RoomMask seen, int zones, out int zone, out bool wake)
        {
            var diff = want ^ done; zone = -1; wake = false; if (!diff.Any) return false; int best = -1; for (int i = 0; i < zones; i++) { if (!diff.Has(i)) continue; int rank = !want.Has(i) ? 0 : seen.Has(i) ? 2 : 1; if (rank > best) { best = rank; zone = i; wake = rank > 0; } }
            if (zone < 0) return false; done ^= RoomMask.Bit(zone); return true;
        }
    }
}
