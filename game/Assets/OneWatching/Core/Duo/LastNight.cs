// The third stretch of the night for two in plain rules (16, co3.01 to co3.08): a round through twenty rooms, a spot of light, a chair on a rope, a jack and a crank, two pairs of hands. No engine objects: beats feed them, the host decides with them.
using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    [Flags] public enum HoldCue { None = 0, /** he closes his fingers */ Closes = 1, /** he turns to go: it is done */ Goes = 2, /** he was let go */ Let = 4 }
    /// <summary>His hand. It wants a press that was made for it, never one that was still on the crank, and it can be let go of until the last moment.</summary>
    public sealed class FreshHold
    {
        public const float Closing = .45f; readonly float seconds; bool ready, on; public float Time { get; private set; } public float Part => Mathf.Clamp01(Time / seconds); public bool Done { get; private set; } public bool Holds => on;
        public FreshHold(float seconds) { this.seconds = seconds; }
        /// <param name="offered">the hand is there, and he is near enough to it</param><param name="busy">another piece of work is still in that hand</param>
        public HoldCue Tick(float dt, bool offered, bool pressed, bool busy)
        {
            if (Done) { if (pressed && offered) return HoldCue.None; bool was = on; Clear(); return was ? HoldCue.Let : HoldCue.None; }
            if (!offered || busy) { bool was = on; Clear(); return was ? HoldCue.Let : HoldCue.None; }
            if (!pressed) { bool was = on; Clear(); ready = true; return was ? HoldCue.Let : HoldCue.None; }
            if (!ready) return HoldCue.None; on = true; float before = Time; Time += dt; var cue = HoldCue.None; if (before < seconds * Closing && Time >= seconds * Closing) cue |= HoldCue.Closes; if (Time >= seconds) { Done = true; cue |= HoldCue.Goes; } return cue;
        }
        /** it starts anew, and wants a new press */ public void Clear() { ready = on = Done = false; Time = 0f; }
    }

    /// <summary>He puts a house to bed: one room after another, fourteen seconds each. While he hums he hears nothing else.</summary>
    public sealed class BedRound
    {
        public const float Room = 14f, Walks = 4f, HumsFrom = 4f, HumsTo = 12.5f, Looks = 9f, /** a pull that is heard */ Heard = .5f; readonly int[] order; int at; float t, looks; Vector3 away; float free;
        public BedRound(int[] order, int from = 0) { this.order = order; at = Mathf.Abs(from) % order.Length; }
        /** the room he is in or on his way to */ public int Now => order[at]; public int Index => at; public int Rounds { get; private set; } /** he has come to see what that was */ public bool Called => looks > 0f; public Vector3 CalledTo => away; public bool Hums => !Called && t >= HumsFrom && t < HumsTo; public bool Walking => !Called && t < Walks; public float In => t;
        /// <summary>True once in each room: the lamp goes out.</summary>
        public bool Tick(float dt)
        {
            free = Mathf.Max(0f, free - dt); if (Called) { looks -= dt; if (looks <= 0f) { looks = 0f; t = 0f; free = 5f; } return false; } float was = t; t += dt; bool off = was < HumsTo && t >= HumsTo; if (t >= Room) { t = 0f; if (++at >= order.Length) { at = 0; Rounds++; } } return off;
        }
        /// <summary>A noise. While he hums it is not there. Light he always sees, but never twice within five seconds.</summary>
        public bool Hears(Vector3 where, float loud, bool light = false) { if (!light && (Hums || loud < Heard) || light && free > 0f) return false; if (Called) { if (!light) { away = where; looks = Looks; } return false; } away = where; looks = Looks; return true; }
    }

    /// <summary>The lamp from above. It says here, and wait, and not there; what stands still for too long is a call to him as well.</summary>
    public sealed class LampSpot
    {
        public const float Still = 3f, Moves = .55f; Vector3 at; float t; public float Time => t;
        /// <summary>True once when it has stood still for more than three seconds.</summary>
        public bool Tick(float dt, Vector3? spot) { if (spot is not { } p) { t = 0f; return false; } if ((p - at).sqrMagnitude > Moves * Moves) { at = p; t = 0f; return false; } float was = t; t += dt; return was <= Still && t > Still; }
    }

    /// <summary>Tucked in: he is thorough. Six seconds without a finger moved, and he takes the second pillow and goes.</summary>
    public sealed class TuckedIn { public const float Seconds = 6f; float t; public bool Done { get; private set; } /** false: he has moved */ public bool Tick(float dt, bool still) { if (Done) return true; if (!still) { t = 0f; return false; } t += dt; Done = t >= Seconds; return true; } }

    [Flags] public enum WinchCue { None = 0, /** a half turn: the pawl clicks */ Click = 1, /** the harness is shut */ Shut = 2, Steps = 4, HeSits = 8, Asks = 16, Down = 32, /** nobody winds: he comes and bows */ HeWinds = 64, Stopped = 128 }
    /// <summary>Sixteen turns, fifty seconds, one way only. From the seventh on somebody winds with you, and when you let go it goes on just the same.</summary>
    public sealed class Winch
    {
        public const float Turns = 16f, Seconds = 50f, StepsAt = 6f, HeAt = 7f, AskAt = 9f, HalfTurn = .5f, NobodyWinds = 60f, Drop = 13f; public float Turn { get; private set; } public float Waited { get; private set; } /** he has the other end of the axle */ public bool Him { get; private set; }
        /** whoever sits can still get up */ public bool Open => Turn < HalfTurn; public bool Down => Turn >= Turns; /** metres of rope */ public float Rope => Turn / Turns * Drop; bool moved;
        public void Set(float turn, bool him = false) { Turn = Mathf.Clamp(turn, 0f, Turns); Him = him || Turn >= HeAt; }
        /// <param name="sits">somebody is in the chair</param><param name="winds">a hand is on the crank</param><param name="turnsRound">whoever winds looks behind himself: the chair stops, until somebody else holds it too</param>
        public WinchCue Tick(float dt, bool sits, bool winds, bool turnsRound)
        {
            if (Down) return WinchCue.None; if (!sits) { Waited = 0f; Turn = 0f; Him = false; return WinchCue.None; } var cue = WinchCue.None; bool works = Him || winds && !turnsRound;
            if (!Him && !winds) { Waited += dt; if (Waited >= NobodyWinds) { Him = true; cue |= WinchCue.HeWinds; } } else if (winds) Waited = 0f;
            if (!works) { if (moved) cue |= WinchCue.Stopped; moved = false; return cue; } moved = true; float was = Turn; Turn = Mathf.Min(Turns, Turn + dt * Turns / Seconds);
            if (Mathf.FloorToInt(was * 2f) != Mathf.FloorToInt(Turn * 2f)) cue |= WinchCue.Click; if (Over(was, HalfTurn)) cue |= WinchCue.Shut; if (Over(was, StepsAt)) cue |= WinchCue.Steps; if (Over(was, HeAt)) { if (!Him) cue |= WinchCue.HeSits; Him = true; } if (Over(was, AskAt)) cue |= WinchCue.Asks; if (Over(was, Turns)) cue |= WinchCue.Down; return cue;
        }
        bool Over(float was, float mark) => was < mark && Turn >= mark;
    }

    /// <summary>Two who sit down beside each other, or a place that is left before the time is over: nothing is decided then.</summary>
    public sealed class TwoSeats { public const float Seconds = 20f; public float Time { get; private set; } public bool Tick(float dt, bool a, bool b) { if (Time >= Seconds) return true; Time = a && b ? Time + dt : 0f; return Time >= Seconds; } }

    /// <summary>What one wins, the other holds. Twelve strokes from ten to forty centimetres; before every third one the other side has to give three turns.</summary>
    public sealed class JackWork
    {
        public const int Strokes = 12, Each = 3; public const float From = .10f, Lift = .025f, StrokeSeconds = 2.2f, TurnsEach = 3f, TurnsPerSecond = 1.4f; public float Work { get; private set; } /** turns given for the next stroke that needs them */ public float Given { get; private set; } int paid;
        public int Stroke => Mathf.Min(Strokes, Mathf.FloorToInt(Work + .0005f)); public bool Done => Stroke >= Strokes; public float Gap => From + Lift * Mathf.Min(Strokes, Work); /** the next stroke waits for the crank */ public bool Waits => !Done && Work - Stroke < .001f && (Stroke + 1) % Each == 0 && paid < Stroke + 1;
        public void Set(int stroke) { Work = Mathf.Clamp(stroke, 0, Strokes); Given = 0f; paid = 0; }
        /// <summary>True when a stroke is done.</summary>
        public bool Tick(float dt, bool jacks, bool winds, float pace = 1f)
        {
            if (Done) return false; if (winds) Given = Mathf.Min(TurnsEach, Given + dt * TurnsPerSecond * pace); if (Waits && Given >= TurnsEach) { paid = Stroke + 1; Given = 0f; }
            if (!jacks || Waits) return false; int was = Stroke; float next = Mathf.Floor(Work + .0005f) + 1f; Work = Mathf.Min(next, Work + dt / StrokeSeconds * pace); if (Work >= next - .0005f) Work = next; return Stroke > was;
        }
        /** he turns the crank back when nobody has it. Never more than what was given: what the jack holds, it holds */ public void TakenBack(float turns) => Given = Mathf.Max(0f, Given - turns);
        /// <summary>What of him can be seen under the steel at this height: one more piece with every second stroke.</summary>
        public static int Piece(float gap) => gap < .15f - 1e-4f ? 0 : gap < .20f - 1e-4f ? 1 : gap < .22f - 1e-4f ? 2 : gap < .25f - 1e-4f ? 3 : gap < .30f - 1e-4f ? 4 : 5;
    }

    [Flags] public enum SteelCue { None = 0, /** one more step of his, and it can be heard */ Step = 1, /** he has him */ Reached = 2, Out = 4, Kneels = 8, Stands = 16 }
    /// <summary>The last chase, without a step of theirs. Both look: he stands. One: he comes. Nobody: he kneels down and draws him back in.</summary>
    public sealed class UnderSteel
    {
        public const float Far = 3f, Comes = .3f, Slides = .25f, Draws = .25f, Length = 1.7f, At = .35f, OneStep = .45f; /** between him and whoever lies there */ public float Away { get; private set; } = Far; /** how far he is through, 0 to 1.7 */ public float Through { get; private set; } public bool Kneels { get; private set; } public bool Stood { get; private set; } = true; float step;
        public bool Out => Through >= Length; public void Set(float through, float away = Far) { Through = Mathf.Clamp(through, 0f, Length); Away = away; }
        /// <param name="eyes">how many of the two have him in their eyes</param><param name="pulled">a friend holds the right hand, and pulls</param><param name="lies">he lies there with his head to the steel</param><param name="alone">nobody else is here: two porcelain hands pull, and only one pair of eyes is needed, the other way round</param>
        public SteelCue Tick(float dt, int eyes, bool pulled, bool lies, bool alone = false)
        {
            if (Out) return SteelCue.None; var cue = SteelCue.None; int need = alone ? 1 : 2; bool stands = eyes >= need, works = eyes <= 0;
            if (stands != Stood) { Stood = stands; if (stands) cue |= SteelCue.Stands; }
            if (!stands) { float was = Away; Away = Mathf.Max(0f, Away - Comes * dt); step += was - Away; if (step >= OneStep) { step = 0f; cue |= SteelCue.Step; } }
            bool kneels = works && lies && Through > 0f; if (kneels && !Kneels) cue |= SteelCue.Kneels; Kneels = kneels; if (kneels) Through = Mathf.Max(0f, Through - Draws * dt);
            else if (pulled && lies && stands) { Through = Mathf.Min(Length, Through + Slides * dt); if (Out) return cue | SteelCue.Out; } if (Away <= At && lies) cue |= SteelCue.Reached; return cue;
        }
        /** the song has been: he stands where he stood */ public void Again() { Away = Far; Through = 0f; Kneels = false; Stood = true; step = 0f; }
    }

    /// <summary>A number the other machine sends once a second, shown as if it never stopped: it runs on for as long as it was running, and is never far from what was said.</summary>
    public sealed class Follows
    {
        const float Fresh = 1.4f; float said = float.NaN, age; bool runs; public float Now { get; private set; } readonly float speed; /** speed: how fast the thing itself goes, a second */ public Follows(float speed) { this.speed = speed; }
        public float Tick(float dt, float told) { if (float.IsNaN(said)) { said = Now = told; return Now; } if (told != said) { runs = told > said; said = told; age = 0f; } else age += dt; float goal = runs && age < Fresh ? told + speed * Mathf.Min(age, 1.1f) : told; Now = Mathf.Abs(Now - goal) > speed * 5f ? told : Mathf.MoveTowards(Now, goal, speed * 1.6f * dt); return Now; }
    }

    [Flags] public enum HaulCue { None = 0, /** a hand's length of rope */ Click = 1, /** one of the pulls is done */ Pull = 2, Up = 4, /** the rope was let go in the middle: the pawl holds, half of this pull is lost */ Slips = 8 }
    /// <summary>The drum goes up to the ceiling. Eight seconds a pull; between two pulls one may wait as long as one likes.</summary>
    public sealed class RopeHaul
    {
        public const float Seconds = 8f, Metres = 1.4f, Noise = .7f; public readonly int Pulls; public float Work { get; private set; } public int Done => Mathf.FloorToInt(Work + .0005f); public bool Up => Work >= Pulls - .0005f; public bool Between => Up || Work - Done < .001f; bool held; float click;
        public RopeHaul(bool alone) { Pulls = alone ? 2 : 3; } public void Set(float work) => Work = Mathf.Clamp(work, 0f, Pulls); /** 0 on the floor, 1 at the edge of the hatch */ public float Height => Work / Pulls;
        public HaulCue Tick(float dt, bool hooked, bool hauls)
        {
            if (Up || !hooked) { held = false; return HaulCue.None; } var cue = HaulCue.None; if (!hauls) { if (held && !Between) { Work = Done + (Work - Done) * .5f; cue |= HaulCue.Slips; } held = false; return cue; }
            held = true; int was = Done; float next = was + 1f; Work = Mathf.Min(next, Work + dt / Seconds); if (next - Work < .0005f) Work = next; if ((click += dt) >= .8f) { click = 0f; cue |= HaulCue.Click; } if (Done > was) { cue |= HaulCue.Pull; if (Up) cue |= HaulCue.Up; } return cue;
        }
    }

    /// <summary>The front door from outside: key, trunk, bar, jack, four blows, two leaves, a wedge. In this order where one needs the other, else as he likes.</summary>
    [Flags] public enum FrontWork { None = 0, Key = 1, Trunk = 2, Bar = 4, Jack = 8, Chain = 16, Leaves = 32, Wedged = 64, All = 127 }
    public sealed class ChainBlows { public const int Blows = 4; public const float Each = 1.5f; public float Time { get; private set; } public int Done => Mathf.Min(Blows, Mathf.FloorToInt(Time / Each + .0005f)); public bool Off => Done >= Blows; public void Set(int blows) => Time = Mathf.Clamp(blows, 0, Blows) * Each; /** true with every blow. Letting go loses the one that was begun */ public bool Tick(float dt, bool hits) { if (Off) return false; if (!hits) { Time = Done * Each; return false; } int was = Done; Time += dt; return Done > was; } }
    /// <summary>Twelve seconds to the line. It rolls out when it is let go of, and it can be held again.</summary>
    public sealed class DriveOut { public const float Seconds = 12f; public float Way { get; private set; } float speed; /** 0 to 1: how far to the line */ public bool Past => Way >= 1f; public bool Rolls => speed > .002f; public void Set(float way) { Way = Mathf.Clamp01(way); speed = 0f; } public void Tick(float dt, bool held) { if (Past) return; speed = Mathf.MoveTowards(speed, held ? 1f / (Seconds - 1.25f) : 0f, dt / (Seconds - 1.25f) / 2.5f); Way = Mathf.Min(1f, Way + speed * dt); } }

    /// <summary>The four facts of the last hour. No numbers, and nothing that somebody has not held down himself.</summary>
    [Flags] public enum LastFacts { None = 0, CarPastLine = 1, Stayed = 2, BothOutside = 4, HeSat = 8 }
    public static class LastHour
    {
        public const string Key = "third_facts", Left = "third_left"; public const float Line = 58f, DoorsFrom = 20f;
        public static bool Is(CoopState s, LastFacts f) => s != null && (s.Num(Key) & (int)f) != 0; public static void Set(CoopState s, LastFacts f) => s?.Set(Key, s.Num(Key) | (int)f);
        /** the names of endings.json */ public static object Value(CoopState s, string name) => name switch { "car_past_line" => Is(s, LastFacts.CarPastLine), "stayed" => Is(s, LastFacts.Stayed), "both_outside" => Is(s, LastFacts.BothOutside), "he_sat" => Is(s, LastFacts.HeSat), _ => null };
        /** the night as it is given back after an ending: nothing of it has happened yet */ public static void Undo(CoopState s) { s?.Set(Key, 0); s?.Set(Left, 0); }
    }

    /// <summary>What the friend did tonight while one was not there: eight kinds of moments, at most six are kept, four are shown. No moment in which he failed is chosen before one in which he came.</summary>
    public enum Moment : byte { None, RunsToYou, TakesHimOver, LightForYou, Waits, WindsBack, LooksBackAtTheDoors, WrongWay, SaysNothing, /** 21:50, both of them, for the last picture */ Together }
    /// <summary>One body in one tenth of a second. Kept as eight bytes.</summary>
    public struct TapeBody { public Vector3 Pos; public float Yaw; public byte Kind; }
    /// <summary>Ten seconds, ten pictures a second, four bodies, and the lamps of the room as bits.</summary>
    public sealed class TapeClip
    {
        public const int Rate = 10, Seconds = 10, Frames = Rate * Seconds, Bodies = 4, Lamps = 16, FrameBytes = Bodies * 8 + 2; public Moment Kind; public string Room = ""; readonly byte[] b; public int Count { get; private set; } public TapeClip(Moment kind, string room, byte[] frames, int count) { Kind = kind; Room = room ?? ""; b = frames; Count = count; }
        public TapeBody Body(int frame, int who) { int i = Mathf.Clamp(frame, 0, Count - 1) * FrameBytes + who * 8; return Unpack(b, i); } public bool Lamp(int frame, int n) { int i = Mathf.Clamp(frame, 0, Count - 1) * FrameBytes + Bodies * 8; return ((b[i] | b[i + 1] << 8) >> n & 1) != 0; }
        /** between two pictures */ public TapeBody At(float seconds, int who) { float f = Mathf.Clamp(seconds * Rate, 0f, Count - 1f); int i = Mathf.FloorToInt(f); var x = Body(i, who); var y = Body(i + 1, who); if (y.Kind != x.Kind || (y.Pos - x.Pos).sqrMagnitude > 2.25f) return x; x.Pos = Vector3.Lerp(x.Pos, y.Pos, f - i); x.Yaw = Mathf.LerpAngle(x.Yaw, y.Yaw, f - i); return x; }
        public static void Pack(byte[] to, int i, TapeBody x) { void S(int at, float v) { short s = (short)Mathf.Clamp(Mathf.RoundToInt(v * 100f), -32767, 32767); to[at] = (byte)s; to[at + 1] = (byte)(s >> 8); } S(i, x.Pos.x); S(i + 2, x.Pos.y); S(i + 4, x.Pos.z); to[i + 6] = (byte)Mathf.RoundToInt(Mathf.Repeat(x.Yaw, 360f) / 360f * 255f); to[i + 7] = x.Kind; }
        static TapeBody Unpack(byte[] f, int i) { float S(int at) => (short)(f[at] | f[at + 1] << 8) / 100f; return new TapeBody { Pos = new Vector3(S(i), S(i + 2), S(i + 4)), Yaw = f[i + 6] / 255f * 360f, Kind = f[i + 7] }; }
        public string Text() => (int)Kind + "|" + Room + "|" + Count + "|" + Convert.ToBase64String(b, 0, Count * FrameBytes);
        /// <summary>Null when the text is damaged.</summary>
        public static TapeClip Read(string s) { try { var p = (s ?? "").Split('|'); if (p.Length != 4 || !int.TryParse(p[0], out int k) || !int.TryParse(p[2], out int n) || k <= 0 || k > (int)Moment.Together || n < 2 || n > Frames) return null; var f = Convert.FromBase64String(p[3]); return f.Length == n * FrameBytes ? new TapeClip((Moment)k, p[1], f, n) : null; } catch (FormatException) { return null; } }
    }
    /// <summary>The last ten seconds, over and over, and what of them is kept.</summary>
    public sealed class TapeRing
    {
        public const int Most = 6; readonly byte[] ring = new byte[TapeClip.Frames * TapeClip.FrameBytes]; int next, count; readonly Dictionary<Moment, TapeClip> kept = new(); public IReadOnlyDictionary<Moment, TapeClip> Kept => kept; public bool Full => count >= TapeClip.Frames; public void Clear() { next = count = 0; }
        public void Add(TapeBody[] four, int lamps) { int i = next * TapeClip.FrameBytes; for (int k = 0; k < TapeClip.Bodies; k++) TapeClip.Pack(ring, i + k * 8, k < four.Length ? four[k] : default); ring[i + 32] = (byte)lamps; ring[i + 33] = (byte)(lamps >> 8); next = (next + 1) % TapeClip.Frames; count = Mathf.Min(count + 1, TapeClip.Frames); }
        /// <summary>Keeps the ring as this moment. The first of its kind stays. When six are kept, the one that would be shown last makes room, never for one that would be shown later still.</summary>
        public TapeClip Keep(Moment kind, string room)
        {
            if (!Full || kept.ContainsKey(kind)) return null; if (Others() >= Most - 1 && kind != Moment.Together) { var last = Moment.None; foreach (var k in kept.Keys) if (k != Moment.Together && k > last) last = k; if (last < kind) return null; kept.Remove(last); }
            var b = new byte[ring.Length]; int a = next * TapeClip.FrameBytes; Array.Copy(ring, a, b, 0, ring.Length - a); Array.Copy(ring, 0, b, ring.Length - a, a); return kept[kind] = new TapeClip(kind, room, b, TapeClip.Frames);
        }
        int Others() { int n = 0; foreach (var k in kept.Keys) if (k != Moment.Together) n++; return n; }
        public void Give(TapeClip c) { if (c != null) kept[c.Kind] = c; } public void Forget() { kept.Clear(); Clear(); }
        /// <summary>The first four that happened. What was not recorded is not shown.</summary>
        public static List<TapeClip> Shown(IEnumerable<TapeClip> all) { var r = new List<TapeClip>(); foreach (var c in all) if (c != null && c.Kind != Moment.Together) r.Add(c); r.Sort((a, b) => a.Kind.CompareTo(b.Kind)); if (r.Count > 4) r.RemoveRange(4, r.Count - 4); return r; }
    }
    /// <summary>Notices the moments that can be read off two bodies, whatever scene it is.</summary>
    public sealed class MomentWatch
    {
        float runs, waits, wrong, was = -1f; Vector3 stood;
        /// <param name="friendAhead">1 he walks toward this player, -1 away from him</param>
        public Moment Tick(float dt, bool caught, Vector3 friend, Vector3 me, float friendSpeed, float friendAhead)
        {
            float d = Vector3.Distance(friend, me); runs = caught && was >= 0f && d < was - .5f * dt ? runs + dt : Mathf.Max(0f, runs - dt); was = d; if (runs >= 5f) { runs = 0f; return Moment.RunsToYou; }
            if ((friend - stood).sqrMagnitude > 4f || d <= 20f) { stood = friend; waits = 0f; } else waits += dt; if (waits >= 10f) { waits = 0f; return Moment.Waits; }
            wrong = d > 30f && friendSpeed > .5f && friendAhead < -.3f ? wrong + dt : 0f; if (wrong >= 6f) { wrong = 0f; return Moment.WrongWay; } return Moment.None;
        }
    }
}
