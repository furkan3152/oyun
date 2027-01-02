using System;
namespace OneWatching
{
    /// <summary>How the minutes of a scene are spent, seen by the bot: scenes that play by themselves, things to do, and waiting with nothing to do. Waiting while somebody speaks is listening; the longest stretch in which nobody speaks either is what a player calls "nothing happens".</summary>
    public sealed class BotWait
    {
        public float Cut { get; private set; } public float Does { get; private set; } public float Listens { get; private set; } public float Waits { get; private set; } /** the longest stretch without anything to do and without a word, and when it began */ public float Longest { get; private set; } public float LongestAt { get; private set; }
        float stretch, talk;
        /** a line has begun and lasts that long */ public void Speaks(float seconds) => talk = Math.Max(talk, seconds);
        public void Tick(float dt, float now, bool cut, bool busy)
        {
            bool heard = talk > 0f; talk = Math.Max(0f, talk - dt); if (cut) Cut += dt; else if (busy) Does += dt; else if (heard) Listens += dt; else { Waits += dt; stretch += dt; if (stretch > Longest) { Longest = stretch; LongestAt = now - stretch; } return; } stretch = 0f;
        }
        public string Tell(string beat) => FormattableString.Invariant($"WAIT {beat} cut={Cut:0.0} does={Does:0.0} listens={Listens:0.0} waits={Waits:0.0} longest={Longest:0.0} at={LongestAt:0.0}");
        public void Clear() { Cut = Does = Listens = Waits = Longest = LongestAt = stretch = 0f; }
    }
}
