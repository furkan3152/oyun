// He does not kill in this night, he finishes people (16, 1.6). Plain rules; the host decides, both machines show it.
using System;
using UnityEngine;
namespace OneWatching.Coop
{
    [Flags] public enum TuckCue { None = 0, /** eyes shut for long enough: he leaves, and nobody knows where to */ Leaves = 1, Returns = 2, /** half of the song is over: he has finished one thing on him, for the rest of the night */ Marked = 4, /** the friend has pulled him out */ Freed = 8, /** the song is over, the friend is free: the short piece, then he wakes at the last rest place */ Over = 16, /** both, or nobody left: the whole scene, for both, two views */ Both = 32 }
    /// <summary>What the host knows about somebody who is being made ready.</summary>
    public struct TuckInput { public bool EyesShut, LooksAtHim, FriendHand, FriendFilms; public float FriendDistance; }

    public sealed class TuckRules
    {
        public const float ShutLeaves = 4f, ReturnsAfter = 20f, HandSeconds = 2f, HandReach = 2.6f, Peace = 4f, FilmHolds = 8f, /** a put place is never farther from the friend */ PutWithin = 40f, FirstPiece = 7f, LaterPiece = 1.5f, SkipAfter = 2f; public static float Song(Difficulty d) => d switch { Difficulty.Viewer => 100f, Difficulty.Creator => 75f, _ => 50f };
        sealed class One { public bool Held, There, Told; public float Left, Shut, Away, Hand, Filmed, Peace; public string Place; } readonly One[] p = { new One(), new One() }; public Difficulty Difficulty = Difficulty.Creator; float full = 75f;
        public bool Held(int who) => p[who].Held; public bool HeIsThere(int who) => p[who].Held && p[who].There; public string Place(int who) => p[who].Place; /** nobody touches him */ public bool InPeace(int who) => p[who].Peace > 0f; /** 0 to 1: how far the hand has pulled */ public float Hand(int who) => Mathf.Clamp01(p[who].Hand / HandSeconds); /** 1 when it begins, 0 when it is over */ public float SongLeft(int who) => p[who].Held ? Mathf.Clamp01(p[who].Left / full) : 0f; public bool Any => p[0].Held || p[1].Held;
        /// <summary>He takes him by the shoulders. Both: the friend was caught already, or nobody is left who could come.</summary>
        public TuckCue Catch(int who, string place, bool friendCanCome)
        {
            var o = p[who]; if (o.Held || o.Peace > 0f) return TuckCue.None; if (!friendCanCome || p[1 - who].Held) { Clear(); return TuckCue.Both; }
            full = Song(Difficulty); p[who] = new One { Held = true, There = true, Left = full, Place = place }; return TuckCue.None;
        }
        /// <summary>One frame for one of them. The marks he already has decide which one is next.</summary>
        public TuckCue Tick(int who, float dt, in TuckInput i, ref Marks marks)
        {
            var o = p[who]; if (!o.Held) { o.Peace = Mathf.Max(0f, o.Peace - dt); return TuckCue.None; } var cue = TuckCue.None;
            bool pulls = i.FriendHand && i.FriendDistance <= HandReach; o.Hand = pulls ? o.Hand + dt : Mathf.Max(0f, o.Hand - dt * 2f); if (o.Hand >= HandSeconds - 1e-4f) { p[who] = new One { Peace = Peace }; p[1 - who].Peace = Mathf.Max(p[1 - who].Peace, Peace); return TuckCue.Freed; }
            bool posing = o.There && i.FriendFilms && o.Filmed < FilmHolds; if (posing) o.Filmed += dt; // for the picture he holds still, once
            if (!posing) o.Left -= dt;
            if (o.There) { o.Shut = i.EyesShut && !i.LooksAtHim && !posing ? o.Shut + dt : 0f; if (o.Shut >= ShutLeaves) { o.There = false; o.Shut = 0f; o.Away = 0f; cue |= TuckCue.Leaves; } } else if ((o.Away += dt) >= ReturnsAfter) { o.There = true; o.Away = 0f; cue |= TuckCue.Returns; }
            if (!o.Told && o.Left <= full * .5f) { o.Told = true; var next = Next(marks); if (next != Marks.None) { marks |= next; cue |= TuckCue.Marked; } }
            if (o.Left <= 0f) { p[who] = new One { Peace = Peace }; cue |= TuckCue.Over; } return cue;
        }
        /** the first time the band, the second time the gloves, the third time one stitch */ public static Marks Next(Marks m) => (m & Marks.Band) == 0 ? Marks.Band : (m & Marks.Gloves) == 0 ? Marks.Gloves : (m & Marks.Stitch) == 0 ? Marks.Stitch : Marks.None;
        /// <summary>A line that is gone, a new beat: nobody stays in his hands.</summary>
        public void Clear() { for (int i = 0; i < 2; i++) p[i] = new One(); } public void Release(int who) => p[who] = new One { Peace = Peace };
    }

    /// <summary>Figures carry nobody away. They hold a sleeve; the friend pulls him free, or he pulls himself free and is heard.</summary>
    public sealed class Sleeve
    {
        public const float Friend = 1f, Self = 3f, Noise = .6f; public bool Held { get; private set; } float t; bool self; public void Hold() { if (Held) return; Held = true; t = 0f; self = false; }
        /// <summary>True once when he is free. loud: he has torn himself loose, and that is heard.</summary>
        public bool Tick(float dt, bool friendPulls, bool pulls, out bool loud) { loud = false; if (!Held) return false; if (friendPulls) t += dt / Friend; else if (pulls) { t += dt / Self; self = true; } else t = Mathf.Max(0f, t - dt); if (t < 1f - 1e-4f) return false; loud = self && !friendPulls; Held = false; return true; }
        public void Clear() => Held = false;
    }

    public enum LinePhase { Fine, /** half a second without a word: he stands still, cannot be touched and has no eyes */ Absent, /** it is said on the screen; nobody at all can be caught */ Lost, /** the figure in his clothes takes his place */ Gone }
    /// <summary>How long nothing has come from the other machine (16, 1.7.1). Nobody is caught by a line.</summary>
    public sealed class LineWatch
    {
        public const float AbsentAfter = .5f, SayAfter = 2f, GoneAfter = 15f, /** no input for so long: he looks after them */ AwayAfter = 60f, KnockEvery = 10f; public float Silent { get; private set; } bool gone;
        public LinePhase Phase => gone ? LinePhase.Gone : Silent >= SayAfter ? LinePhase.Lost : Silent >= AbsentAfter ? LinePhase.Absent : LinePhase.Fine; public bool MayCatch => Phase == LinePhase.Fine;
        public void Heard() { if (!gone) Silent = 0f; } /** the seat is taken again */ public void Back() { gone = false; Silent = 0f; } /// <summary>True once, when the time is up.</summary>
        public bool Tick(float dt) { if (gone) return false; Silent += dt; if (Silent < GoneAfter) return false; return gone = true; }
    }
}
