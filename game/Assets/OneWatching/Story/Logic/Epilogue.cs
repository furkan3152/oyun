// What the five endings and the two officers decide or measure (09-endings.md, section 3). No scene access: every number here can be tested.
using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    /// <summary>The picture comes down by itself: half a beat late, slowly, like a very tall man who bends down to hear something.</summary>
    public static class PictureSinks
    {
        /** between the word and the first movement */ public const float Late = 0.35f;
        /// <summary>Height at a time after the word. It never goes back up and never below "to".</summary>
        public static float At(float t, float from, float to, float seconds) => Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - Late) / Mathf.Max(0.01f, seconds))));
        /// <summary>What is left of the movement when it has arrived: a little sway that dies away. 0 before.</summary>
        public static float Sway(float t, float seconds) { float s = t - Late - seconds; return s <= 0f ? 0f : 0.022f * Mathf.Exp(-s * 1.5f) * Mathf.Sin(s * 5.2f); }
    }

    /// <summary>The way to her (Take His Hand). He walks backwards and leads somebody who cannot see. Twice the hall claps, and the hand in his wants to go there.</summary>
    public sealed class LeadingHim
    {
        /** metres a second while the player leads */ public const float Speed = 0.6f, /** and when nobody leads: he does it himself, slowly */ Alone = 0.3f, AfterRest = 2.5f, /** how hard he pulls, of the walking force */ Force = 0.4f, /** so long somebody has to lean against it */ Against = 2.4f, /** and so long it lasts for somebody who does nothing */ Longest = 6f, Lost = 0.7f;
        readonly float length; readonly float[] pulls; int next; float pulling = -1f, against, rest, low; public LeadingHim(float length, params float[] pulls) { this.length = length; this.pulls = pulls; }
        public float Way { get; private set; } /** 0..1 how much of him is with the hall */ public float Pull { get; private set; } public bool Pulling => pulling >= 0f; public int Pulls => next; public bool There => Way >= length - 0.01f;
        public void Tick(bool leads, float dt)
        {
            rest = leads ? 0f : rest + dt; if (pulling < 0f && next < pulls.Length && Way >= pulls[next]) { next++; pulling = 0f; against = 0f; low = Way - Lost; }
            float v = leads ? Speed : rest > AfterRest || Way <= 0f && rest > 1f ? Alone : 0f;
            if (Pulling) { pulling += dt; if (leads) against += dt; v = leads ? Speed * (1f - Force) : -Speed * Force; if (against >= Against || pulling >= Longest) pulling = -1f; }
            Pull = Mathf.MoveTowards(Pull, Pulling ? 1f : 0f, dt / (Pulling ? 0.9f : 1.4f)); Way = Mathf.Clamp(Way + v * dt, Pulling ? Mathf.Max(0f, low) : 0f, length);
        }
    }

    /// <summary>We walk (The Red Light). The picture moves first, and the foot comes down half a beat later. Whoever only waits is walked.</summary>
    public sealed class HeavySteps
    {
        public const float Speed = 1.1f, Length = 0.9f, Late = 0.35f, Alone = 20f, /** once it has begun */ Again = 6f; const float Lasts = Length / Speed;
        public int Taken { get; private set; } /** metres since the start */ public float Way { get; private set; } /** seconds without a step */ public float Waited { get; private set; } float step = -1f, foot = -1f, from;
        public bool Moving => step >= 0f;
        /// <returns>true on the frame a foot comes down</returns>
        public bool Tick(bool forward, float dt)
        {
            if (step < 0f) { Waited += dt; if (forward || Waited >= (Taken == 0 ? Alone : Again)) { step = 0f; from = Way; if (foot < 0f) foot = Late; Waited = 0f; } }
            if (step >= 0f) { step += dt; Way = from + Length * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(step / Lasts)); if (step >= Lasts) step = -1f; }
            if (foot < 0f || (foot -= dt) > 0f) return false; foot = -1f; Taken++; return true;
        }
    }

    /// <summary>The rule turned round (The Red Light, closet): the time in which we do not look at him adds up. Looking makes it longer, up to a limit. Who cannot stop is stopped.</summary>
    public sealed class LettingGo
    {
        public const float First = 20f, Most = 40f, /** then his mother closes the door */ Enough = 150f, HalfAngle = 12f;
        public float Without { get; private set; } public float Looked { get; private set; } public float All { get; private set; } public float Needed => Mathf.Min(Most, First + Looked); public float K => Mathf.Clamp01(Without / Needed);
        public bool Done => Without >= Needed; public bool TooLong => !Done && All >= Enough;
        /// <param name="onHim">he is within twelve degrees of the centre</param>
        public void Tick(bool onHim, float dt) { All += dt; if (onHim) Looked += dt; else Without += dt; }
    }

    /// <summary>A louvre door from inside: the strips of room between the slats, and the order in which they close. The strip that shows the clock is the last.</summary>
    public static class Louvre
    {
        public const float Pitch = 0.055f, Depth = 0.062f, /** degrees of a slat from level: open */ Open = 12f, Shut = 88f;
        /// <summary>How far slat i is shut, 0..1, when the whole is shut by k.</summary>
        /// <param name="last">index of the strip that stays longest</param>
        public static float Slat(int i, int count, int last, float k)
        {
            int far = Mathf.Max(1, Mathf.Max(last, count - 1 - last)); float turn = 1f - Mathf.Abs(i - last) / (float)far; // 1 at the last strip, 0 at the farthest
            float begins = turn * 0.55f; return Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((k - begins) / 0.45f));
        }
    }

    /// <summary>The inside of a room without colliders: where a line of sight ends.</summary>
    public static class RoomBox
    {
        /// <returns>distance to the wall from a point inside; 0 from outside</returns>
        public static float Reach(Vector3 from, Vector3 dir, Vector3 min, Vector3 max)
        {
            float best = float.MaxValue; for (int a = 0; a < 3; a++) { if (from[a] < min[a] || from[a] > max[a]) return 0f; if (Mathf.Abs(dir[a]) < 1e-5f) continue; best = Mathf.Min(best, ((dir[a] > 0f ? max[a] : min[a]) - from[a]) / dir[a]); } return best == float.MaxValue ? 0f : best;
        }
        /// <summary>Distance to a thing in the way (a ball), or null when the line passes it.</summary>
        public static float? Ball(Vector3 from, Vector3 dir, Vector3 centre, float radius) { Vector3 to = centre - from; float along = Vector3.Dot(to, dir); if (along <= 0f) return null; float off = to.sqrMagnitude - along * along, r = radius * radius; return off > r ? null : along - Mathf.Sqrt(r - off); }
    }

    /// <summary>The window of Number 8. While she looks at us nothing goes. Three times she looks away, and then each press lifts the hand by one scrape. Who uses none of them asks all the same.</summary>
    public sealed class RaisedHand
    {
        /** her video, the headlights, her sleeve across her eyes */ public static readonly float[] Away = { 4f, 5f, 3f }; public const float ByItself = 6f; public const int Scrapes = 3;
        /** 0..3 */ public int Raised { get; private set; } /** she has seen it change */ public bool Moved { get; private set; } bool pressed;
        public bool Up => Raised >= Scrapes;
        public void LooksAway() => pressed = false;
        /// <returns>true when the hand moves now: once for every time she looks away</returns>
        public bool Press(bool sheLooks) { if (sheLooks || pressed || Up) return false; pressed = true; Moved = true; Raised++; return true; }
        /// <summary>The last chance has passed: the rest of the way, one scrape after another.</summary>
        public bool Finish() { if (Up) return false; Raised++; return true; }
    }

    /// <summary>Where the thing in the glass stands in the three takes of Viral: at the end of the hall, half way, behind her shoulder. Nobody ever sees it move.</summary>
    public static class ThirdInThePicture
    {
        /// <param name="hall">metres from the door to the end of what one sees</param>
        public static float Behind(int take, float hall) => take <= 1 ? hall : take == 2 ? hall * 0.5f : 0.75f;
    }

    /// <summary>What the officers see: his two recordings of the evening, and at the end what goes on after he has left the shot.</summary>
    public sealed class EvidenceCut
    {
        public enum What { /** the first take of the day */ Intro, /** the round through the dark mall */ Night, /** he has gone, and it goes on */ After, /** Take His Hand: a light leaves the studio, and the picture sinks */ Studio }
        public readonly struct Clip { public readonly What Reel; /** 0..1 of the whole */ public readonly float From, To; public Clip(What reel, float from, float to) { Reel = reel; From = from; To = to; } }
        public readonly float Seconds, RulerAt; public readonly IReadOnlyList<Clip> Clips;
        EvidenceCut(float seconds, float rulerAt, params Clip[] clips) { Seconds = seconds; RulerAt = rulerAt; Clips = clips; }
        public static readonly EvidenceCut Full = new(42f, 0.50f, new Clip(What.Intro, 0f, 0.36f), new Clip(What.Night, 0.36f, 0.72f), new Clip(What.After, 0.72f, 1f));
        /** between Gary and the closet there is one minute, seven seconds of it for the shelves */ public static readonly EvidenceCut Short = new(48f, 0.50f, new Clip(What.Intro, 0f, 0.68f), new Clip(What.After, 0.68f, 1f));
        public static readonly EvidenceCut Sitting = new(44f, 0.46f, new Clip(What.Intro, 0f, 0.34f), new Clip(What.Night, 0.34f, 0.64f), new Clip(What.Studio, 0.64f, 1f));
        public static EvidenceCut For(string ending) => ending == Endings.RedLight ? Short : ending == Endings.TakeHisHand ? Sitting : Full;
        /// <summary>The clip at a place of the whole, and the seconds since it began.</summary>
        public Clip At(float k, out float seconds) { k = Mathf.Clamp01(k); var c = Clips[^1]; foreach (var x in Clips) if (k < x.To) { c = x; break; } seconds = (k - c.From) * Seconds; return c; }
        /// <summary>Which second of a recording is shown: from its middle, where he talks, and never past its end.</summary>
        public static float Into(float reel, float clip, float seconds) => Mathf.Clamp(Mathf.Max(0f, (reel - clip) * 0.5f) + seconds, 0f, reel);
        /// <summary>The words of the middle, by ending. The last line stands beside them.</summary>
        public static string[] Exchange(string ending) => ending switch
        {
            Endings.RedLight => new[] { "ep_01_detective_03", "ep_01_detective_12", "ep_01_detective_13", "ep_01_detective_14", "ep_01_detective_19" },
            Endings.Viral => new[] { "ep_01_detective_03", "ep_01_detective_15", "ep_01_detective_16" },
            Endings.NumberEight => new[] { "ep_01_detective_04" },
            Endings.TakeHisHand => new[] { "ep_01_detective_03", "ep_01_detective_17" },
            _ => new[] { "ep_01_detective_03" }
        };
        /// <summary>What is said, and from which place of the recording on. "" is a page that is turned. Whoever drags the bar past a word does not hear it; the last word is always said.</summary>
        public static List<(float at, string[] ids)> Words(string ending, bool again)
        {
            var cut = For(ending); var talk = new List<string>(Exchange(ending)); if (talk.Count == 1) talk.Add("ep_01_detective_05"); else if (ending == Endings.TakeHisHand) talk.Add("ep_01_detective_05"); else if (ending == Endings.RedLight) talk.Add("");
            var l = new List<(float, string[])> { (0.02f, new[] { "ep_01_detective_01" }), (0.15f, new[] { "ep_01_detective_02" }), (0.22f, talk.ToArray()), (cut.RulerAt - 3.2f / cut.Seconds, new[] { "ep_01_detective_06" }), (cut.RulerAt, new[] { "ep_01_detective_07", "ep_01_detective_08" }) }; float last = cut.Clips[^1].From;
            if (ending != Endings.TakeHisHand) l.Add((last + 3.4f / cut.Seconds, new[] { "ep_01_detective_09" })); l.Add((1f - 3.6f / cut.Seconds, new[] { LastLine(ending, again) })); return l;
        }
        /// <summary>Whoever plays again gets a second file instead of the question, except where the question is another one.</summary>
        public static string LastLine(string ending, bool again) => ending == Endings.TakeHisHand ? "ep_01_detective_20" : again && ending != Endings.RedLight ? "ep_01_detective_11" : "ep_01_detective_10";
        /// <summary>Ten seconds of voices after Morning.</summary>
        /// <param name="stopped">the player pressed [Film] before the hand was there</param>
        public static string[] Coda(bool stopped) => stopped ? new[] { "ep_01_detective_21", "ep_01_detective_22", "ep_01_detective_26" } : new[] { "ep_01_detective_21", "ep_01_detective_22", "ep_01_detective_23", "", "ep_01_detective_24", "ep_01_detective_25" };
    }

    /// <summary>The count while a son is saved on camera.</summary>
    public static class ViralCount
    {
        static readonly (float at, int n)[] steps = { (0f, 0), (4f, 1), (9f, 900), (16f, 14000) };
        public static int At(float seconds) { int n = 0; foreach (var (at, x) in steps) if (seconds >= at) n = x; return n; }
    }
}
