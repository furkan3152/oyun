using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Coop
{
    public struct SeenItem { public ushort Id; public byte Step; }

    /// <summary>
    /// Host side of the mannequin rule with two cameras and a network between them.
    /// A guest report freezes at once. After a report the figure stays frozen for 150 ms, and as long as the stream of reports is
    /// interrupted nothing the guest was watching may move. If the figure stepped while the guest's "I see it" was still travelling,
    /// the step is taken back, so the guest never sees a figure jump and is never grabbed by one that did.
    /// </summary>
    public sealed class GazeLedger
    {
        public const double Hold = 0.150, RewindWindow = 0.45, StallCap = 3.0;
        sealed class Entry { public bool Known, Listed; public double SeenAt = -99, StepAt = -99; public byte Step; public ushort StepSeq; public Vector3 Cur, Prev; public float CurYaw, PrevYaw; public bool CanRewind; }
        readonly List<Entry> all = new(); ushort lastSeq; bool anyReport; double lastReport = -99;
        Entry Get(int id) { while (all.Count <= id) all.Add(new Entry()); return all[id]; }
        public void Clear() { all.Clear(); anyReport = false; lastReport = -99; }
        public void Forget(int id) { if (id < all.Count) all[id] = new Entry(); }
        public byte StepOf(int id) => Get(id).Step;

        /// <summary>Call every host tick with the true position. Returns true when the figure moved since the last call.</summary>
        /// <param name="nextSeq">sequence number of the next snapshot that will be sent</param>
        public bool Observe(int id, Vector3 pos, float yaw, double now, ushort nextSeq)
        {
            var e = Get(id);
            if (!e.Known) { e.Known = true; e.Cur = e.Prev = pos; e.CurYaw = e.PrevYaw = yaw; e.StepSeq = nextSeq; return true; }
            if ((pos - e.Cur).sqrMagnitude < 0.0004f && Mathf.Abs(Angles.Delta(e.CurYaw, yaw)) < 1f) return false;
            e.Prev = e.Cur; e.PrevYaw = e.CurYaw; e.Cur = pos; e.CurYaw = yaw; e.Step++; e.StepAt = now; e.StepSeq = nextSeq; e.CanRewind = true; return true;
        }

        /// <summary>A guest report: everything its player sees right now, with the step it is showing. Older or repeated reports are ignored.</summary>
        public bool Report(ushort seq, double now, SeenItem[] items, int count)
        {
            if (anyReport && !AvatarFrame.Newer(seq, lastSeq)) return false;
            anyReport = true; lastSeq = seq; lastReport = now;
            for (int i = 0; i < all.Count; i++) all[i].Listed = false;
            for (int i = 0; i < count; i++) { var e = Get(items[i].Id); e.Listed = true; e.SeenAt = now; }
            return true;
        }

        /// <summary>True when the guest saw this figure before its last step arrived there. The caller puts it back, unless the host player is watching it now.</summary>
        public bool WantsRewind(int id, byte shownStep, double now, out Vector3 pos, out float yaw)
        { var e = Get(id); pos = e.Prev; yaw = e.PrevYaw; return e.Known && e.CanRewind && shownStep == (byte)(e.Step - 1) && now - e.StepAt <= RewindWindow; }
        public void Rewound(int id, ushort nextSeq) { var e = Get(id); e.Cur = e.Prev; e.CurYaw = e.PrevYaw; e.Step--; e.CanRewind = false; e.StepSeq = nextSeq; }

        public bool Frozen(int id, double now)
        {
            if (id < 0 || id >= all.Count) return false; var e = all[id];
            if (now - e.SeenAt < Hold) return true;
            return e.Listed && now - lastReport < StallCap; // no newer report says it is out of view
        }
        /// <summary>The guest's machine has shown the last step (and is not looking at it), so a grab is fair.</summary>
        public bool Shown(int id, ushort guestSnapshot, double now) { if (id < 0 || id >= all.Count || !all[id].Known) return false; var e = all[id]; return !Frozen(id, now) && !AvatarFrame.Newer(e.StepSeq, guestSnapshot); }
        /// <summary>A frozen figure close to a point (body points are asked for, not ids).</summary>
        public bool FrozenNear(Vector3 p, double now)
        {
            for (int i = 0; i < all.Count; i++)
            {
                var e = all[i]; if (!e.Known) continue; float dx = p.x - e.Cur.x, dz = p.z - e.Cur.z;
                if (dx * dx + dz * dz < 0.36f && p.y > e.Cur.y - 0.3f && p.y < e.Cur.y + 2.3f && Frozen(i, now)) return true;
            }
            return false;
        }
    }

    /// <summary>Guest side: a figure in view is never moved, whatever the host says. The newest position waits until the player looks away.</summary>
    public struct HeldStep
    {
        public byte Shown, Wanted; public bool Has;
        /// <returns>true when the wanted step may be shown now</returns>
        public bool Offer(byte step, bool inView) { Wanted = step; if (!Has) { Has = true; Shown = step; return true; } if (inView) return false; Shown = step; return true; }
    }

    /// <summary>Peeky goes to whoever centred him last. A glance under the dwell time does not count.</summary>
    public sealed class AttentionRace
    {
        float mine, theirs; bool iFeed, theyFeed; public bool PartnerOwns { get; private set; } public bool IFeed => iFeed; public bool TheyFeed => theyFeed; public bool Anyone { get; private set; }
        public void Reset() { mine = theirs = 0; iFeed = theyFeed = PartnerOwns = Anyone = false; }
        public void Tick(float dt, bool iCentre, bool theyCentre, float dwell) => Tick(dt, iCentre, theyCentre, dwell, dwell);
        /// <param name="mineAfter">how long I have to look; my own chat may make it shorter</param><param name="theirsAfter">how long the other one has to</param>
        public void Tick(float dt, bool iCentre, bool theyCentre, float mineAfter, float theirsAfter)
        {
            mine = iCentre ? mine + dt : 0; theirs = theyCentre ? theirs + dt : 0;
            bool a = mine >= mineAfter, b = theirs >= theirsAfter, gainA = a && !iFeed, gainB = b && !theyFeed; iFeed = a; theyFeed = b;
            if (gainA && gainB) { Anyone = true; return; } // same frame: he stays with the one he had
            if (gainA) { PartnerOwns = false; Anyone = true; } else if (gainB) { PartnerOwns = true; Anyone = true; }
        }
        /// <summary>The partner is gone or caught.</summary>
        public void Release() { theirs = 0; theyFeed = false; PartnerOwns = false; }
    }
}
