// What finished nights leave behind: traces at the shop window of the menu, the chapters to go back to, the name in the credits.
using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.UI
{
    /// <summary>The names in "menu" of endings.json. They add up; the latest ending also says how the figures stand.</summary>
    public sealed class MenuTraces
    {
        public const string BlackTape = "black_tape", DoorHandle = "door_handle", RedCircle = "red_circle", RaisedHand = "raised_hand", Sitting = "sitting"; public const int Figures = 7;
        /** what the night for two leaves; it says nothing about how the seven stand */ public const string TwoPhones = "two_phones", OnePhone = "one_phone", TwoLetters = "two_letters"; public MenuTraces ByTwo;
        readonly HashSet<string> left = new(); public string Latest { get; } public bool Has(string trace) => left.Contains(trace); public int Count => left.Count;
        public MenuTraces(IEnumerable<string> endings = null, string last = null, EndingBook book = null) { if (endings == null) return; book ??= EndingBook.Current; foreach (var id in endings) if (book.Of(id)?.Menu is { Length: > 0 } m) left.Add(m); Latest = last != null ? book.Of(last)?.Menu : null; }
        /// <summary>0 = number n is gone, 1 = stands, 2 = sits.</summary>
        public int Figure(int n) => Has(Sitting) && n == Figures ? 0 : Latest == Sitting ? 2 : 1;
        /// <summary>0..1 how far the tape has come off after so many starts of the game. It never falls.</summary>
        public static float Peel(int starts) => .8f * (1f - Mathf.Exp(-Mathf.Max(0, starts - 1) / 9f));
        /// <summary>Where the hand is after somebody has looked away: never where it was.</summary>
        public static int Elsewhere(int was, int places, int roll) => places < 2 ? 0 : (was + 1 + (int)((uint)roll % (uint)(places - 1))) % places;
    }

    public static class CreditText
    {
        /// <summary>The blocks in order. Filmed: what stands under "Filmed by", put in after the title and the place; null leaves it out.</summary>
        public static List<string> Blocks(IReadOnlyList<string> all, string title, string filmed, out int stands)
        {
            var r = new List<string>(all); if (!string.IsNullOrEmpty(title)) r.Insert(Math.Min(1, r.Count), title); stands = -1; if (filmed == null) return r; stands = Math.Min(string.IsNullOrEmpty(title) ? 2 : 3, r.Count); r.Insert(stands, filmed); return r;
        }
    }
}
