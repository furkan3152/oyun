using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    /// <summary>
    /// How long a person needs who has never seen this night (-habit first, -pace 0 to 1). Every number is a pair: what a quick, used player needs, and what a slow, careful one needs. None of them comes from the length the night is supposed to have.
    /// Where a number is known from measurements of people it is named so; everything else is reasoning, and says "judged". The list with reasons stands in docs/tech/open-work.md, "First-time player".
    /// </summary>
    public sealed class FirstTime
    {
        public readonly struct Pair { public readonly float Low, High; public Pair(float low, float high) { Low = low; High = high; } }
        // ---- known from measurements
        /** words a minute, silent reading of short texts: adults read 200 to 260, 238 on average */ public static readonly Pair Words = new(240f, 200f);
        /** seconds to answer something one has been waiting for: simple reaction .25, with a choice .35 to .6 */ public static readonly Pair React = new(.3f, .7f);
        /** and something nobody expected: to start, to understand, to act */ public static readonly Pair Startle = new(.7f, 1.8f);
        /** pointing with a mouse: .1 s and .1 to .2 s more for every doubling of distance over width (Fitts) */ public static readonly Pair Point = new(.10f, .20f);
        /** seconds for every further thing in the picture that could be the one: one or two looks of .25 s each */ public static readonly Pair Each = new(.15f, .4f);
        /** share of pointed presses and drags that go wrong: four in a hundred is the normal rate; tired and in the dark more */ public static readonly Pair Slips = new(.04f, .10f);
        // ---- judged
        /** to see that it is a page and to find its first word; the same again to put it away */ public static readonly Pair Opens = new(.6f, 1.4f);
        /** a room he has not been in, the camera goes across it */ public static readonly Pair Across = new(1.5f, 4f);
        /** what does he want of me: after every new order, before the first step */ public static readonly Pair Thinks = new(.6f, 2f);
        /** which way was that: the place is known, the way there is put together in the head */ public static readonly Pair Way = new(.8f, 3f);
        /** at a place where it might be: the torch goes over it */ public static readonly Pair Checks = new(.8f, 2.4f);
        /** there was something: he stands and listens */ public static readonly Pair Listens = new(1.5f, 5f);
        /** nobody is heard any more, and he stays in there a little longer all the same */ public static readonly Pair Lingers = new(3f, 12f);
        /** the picture of his death, and the breath before he takes the keys again */ public static readonly Pair Death = new(3f, 8f);
        /** reads the number on a plate, and adds it to the others */ public static readonly Pair Sums = new(.8f, 1.8f);
        /** share of full walking speed in a room he knows: corners, the hand on the mouse */ public static readonly Pair Walks = new(.96f, .85f);
        /** where he has never been and sees next to nothing */ public static readonly Pair Creeps = new(.85f, .6f);
        /** while a caption stands that is worth reading and he does not stop for it */ public static readonly Pair Reads = new(.85f, .55f);
        // ---- shares, 0 to 1, judged
        /** stops for a sentence of somebody else */ public static readonly Pair StopsForWords = new(.2f, .6f); /** uses a thing he comes by that nobody asked him to use */ public static readonly Pair Curious = new(.35f, .85f);
        /** tries a door that turns out to be locked */ public static readonly Pair TriesDoors = new(.2f, .6f); /** looks at the phone when his mother has written */ public static readonly Pair ReadsMail = new(.5f, .95f);
        /** hides without being told when somebody comes for him and a place is near */ public static readonly Pair Hides = new(.3f, .7f); /** mixes up two of a kind when he reads a plate or a tag */ public static readonly Pair Misreads = new(.05f, .15f);
        /** how many wrong places he looks at before chance or the light helps him: in a room, where signs hang, and where neither a word nor a sign points */ public static readonly Pair PlacesHere = new(1f, 5f), RoomsSigned = new(0f, 2f), RoomsBlind = new(1f, 4f);

        /** 0: quick and used to such games, 1: slow and careful */ public readonly float Pace; readonly System.Random dice;
        /** the one who plays now, or null. The interface tells him what it shows */ public static FirstTime Now;
        public FirstTime(float pace, int seed) { Pace = Mathf.Clamp01(pace); dice = new System.Random(seed * 31 + 7); }
        /// <summary>A number of this person. He is not the same every time: a fifth of the way to either side.</summary>
        public float Of(Pair p) => Mathf.Lerp(p.Low, p.High, Mathf.Clamp01(Pace + ((float)dice.NextDouble() - .5f) * .4f));
        /** without dice: his habit, not this moment */ public float At(Pair p) => Mathf.Lerp(p.Low, p.High, Pace);
        public bool Does(Pair share) => dice.NextDouble() < Mathf.Lerp(share.Low, share.High, Pace); public int Count(Pair p) => Mathf.RoundToInt(Of(p)); public float Between(float a, float b) => a + (b - a) * (float)dice.NextDouble(); public int Next(int n) => dice.Next(n);
        /** of a bell around 0, about -2.5 to 2.5 */ public float Bell() => (float)(dice.NextDouble() + dice.NextDouble() + dice.NextDouble() + dice.NextDouble() - 2.0) * 1.73f;

        public float Reading(int words) => words <= 0 ? 0f : words * 60f / Of(Words); public float Page(int words) => Of(Opens) + Reading(words) + Of(Opens) * .5f;
        /// <summary>Finds one thing among so many. On average he has looked at half of them.</summary>
        public float Finds(int among) => Of(React) + Of(Each) * (Mathf.Max(0, among) + 1) * .5f;
        /// <summary>Takes one of so many sentences: reads all of them, and chooses. Every doubling costs the same again (Hick).</summary>
        public float Chooses(int words, int among) => Reading(words) + Of(Thinks) + Of(React) * Mathf.Log(Mathf.Max(1, among) + 1, 2f);
        public float Reaches(float far, float wide) => .1f + Of(Point) * Mathf.Log(Mathf.Max(0f, far) / Mathf.Max(1e-3f, wide) + 1f, 2f);
        /// <summary>The same kind of noise for the n-th time (from 0): one stops less and less often for it.</summary>
        public bool StillListens(int heard) => dice.NextDouble() < 1.0 / (1.0 + .6 * Mathf.Max(0, heard));

        /** how often he has died in this scene: what he has worked out once he need not work out again */ public int Again; /** share of the thinking that is left: a little under half after every time, never less than a fifth (judged) */ public float Left => Mathf.Max(.2f, Mathf.Pow(.45f, Again));
        /** the page of his death counts real seconds, also when the clock of the game runs faster */ public float DeathPage() => Of(Death) / Mathf.Max(1f, G.Game is GameState g ? g.BaseTimeScale : 1f);

        // ---- what the interface says
        /** words of the page that is open */ public int PageWords { get; private set; } /** words of messages nobody has looked at yet */ public int Mail { get; private set; } readonly Queue<(string id, Vector3? at)> noises = new();
        public void Shows(string text) => PageWords = Line.Words(text); public void Writes(string text) => Mail += Line.Words(text); public int TakeMail() { int n = Mail; Mail = 0; return n; }
        public void Hears(string id, Vector3? at) { if (noises.Count < 4) noises.Enqueue((id, at)); } public bool Noise(out string id, out Vector3? at) { if (noises.Count == 0) { id = null; at = null; return false; } (id, at) = noises.Dequeue(); return true; } public void Forgets() => noises.Clear();

        // ---- does anybody tell him where it is?
        public static readonly (string word, string rooms)[] Spoken =
        {
            ("info desk", "concourse_g"), ("glass floor", "concourse_g"), ("arcade", "arcade"), ("cabinet", "arcade"), ("cinema", "cinema cinema_foyer"), ("generator", "generator"), ("starter", "generator"), ("engine", "generator"), ("storage", "mannequin_storage"), ("diesel", "loading"), ("dock", "loading"), ("bellamy", "bellamys home_floor home_beds home_stairs"),
            ("toy kingdom", "toy_kingdom"), ("volthouse", "volthouse"), ("emergency exit", "exit_corridor exit_lobby"), ("the exit", "exit_corridor exit_lobby"), ("shutter", "entrance"), ("front door", "entrance"), ("toilet", "restrooms wc_f"), ("restroom", "restrooms wc_f"), ("food court", "food_court"), ("chapel", "chapel"), ("security", "security"), ("roof", "roof"),
            ("garage", "car_park park_lobby"), ("level p", "car_park park_lobby"), ("studio", "studio_1996"), ("boiler", "boiler"), ("archive", "archive"), ("workshop", "workshop"), ("playhouse", "playhouse"), ("gallery", "concourse_f"), ("office", "mgmt"), ("clapping", "archive") /* one hears where it comes from, if not which way it is */, ("salon", "ew_salon"), ("fountain", "ew_court")
        };
        /// <summary>Does this sentence name the room? By what stands on its door, or by the word people use for it.</summary>
        public static bool Names(string said, Layout.Room room)
        {
            if (string.IsNullOrEmpty(said) || room == null) return false; said = said.ToLowerInvariant(); foreach (var (word, rooms) in Spoken) if (said.Contains(word) && Array.IndexOf(rooms.Split(' '), room.Id) >= 0) return true;
            string door = (room.Name ?? "").Split(',', '(')[0].Trim().ToLowerInvariant(); return door.Length > 4 && said.Contains(door);
        }
        /// <summary>Green signs and names over the doors hang where customers go: on the storeys of the shops, not below and not behind.</summary>
        public static bool Signed(Layout.Room room) => room is { District: 1 or 2 or 4 or 5 or 9 };
    }
}
