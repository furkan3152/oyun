using System;
namespace OneWatching.Chars
{
    [Flags] public enum InspectEvent { None = 0, Tell = 1, Caught = 2, Done = 4, JinglePhrase = 8 }

    /// <summary>
    /// Peeky inspects a pose. The player module decides what counts as a slip (movement past the dead zone, an uncovered breath) and
    /// reports it as a tell; this keeps the count: 1 his head tilts, 2 the lens leans in, 3 caught. One fewer on Lost.
    /// </summary>
    public sealed class InspectLogic
    {
        /// <summary>The jingle returns after this pause; its phrase is the only safe moment to breathe out.</summary>
        public const float JingleEvery = 7.2f, Settle = 1.6f, Calm = 1f, RecentreLimit = 5f;
        public float Duration = 20f; public float Time { get; private set; } public int Tells { get; private set; } public int MaxTells { get; private set; } = 3; public bool Active { get; private set; } public bool ChinHeld { get; private set; }
        float calm, chin; int phrase; bool told;
        public void Begin(Difficulty d, float seconds = 20f) { Active = true; Time = 0; Tells = 0; MaxTells = d == Difficulty.Lost ? 2 : 3; Duration = seconds; calm = chin = 0; phrase = -1; told = ChinHeld = false; }
        public void End() { Active = false; ChinHeld = false; }
        public void Tell() { if (Active) told = true; }
        /// <summary>He has turned the chin. For ten seconds turning it back is a slip.</summary>
        public void HoldChin(float seconds = 10f) { chin = seconds; ChinHeld = seconds > 0; }
        public InspectEvent Tick(float dt, bool posing, float recentred)
        {
            if (!Active || dt <= 0) return InspectEvent.None;
            var ev = InspectEvent.None; Time += dt; calm = Math.Max(0, calm - dt); if (chin > 0) { chin -= dt; ChinHeld = chin > 0; }
            int ph = (int)(Time / JingleEvery); if (ph != phrase) { phrase = ph; ev |= InspectEvent.JinglePhrase; }
            if (Time > Settle)
            {
                if (!posing) { End(); return ev | InspectEvent.Caught; }          // stepped down, or never stepped up
                if (ChinHeld && recentred > RecentreLimit) { told = true; chin = 0; ChinHeld = false; }
                if (told && calm <= 0) { Tells++; calm = Calm; ev |= InspectEvent.Tell; if (Tells >= MaxTells) { End(); return ev | InspectEvent.Caught; } }
            }
            told = false; if (Time >= Duration) { End(); ev |= InspectEvent.Done; }
            return ev;
        }
    }

    public enum PerformAct { None, Tap, Buzz, Clap, Mimic }
    /// <summary>What he does when nobody watches. Order matters the first time: polite, then clever, then lonely, then you.</summary>
    public sealed class PerformScript
    {
        static readonly PerformAct[] first = { PerformAct.Tap, PerformAct.Buzz, PerformAct.Clap, PerformAct.Mimic };
        float t; int i; PerformAct last; Rng rng; public int Count => i; public bool Active { get; private set; }
        public void Begin(int seed) { rng = new Rng(seed); t = 1.2f; Active = true; }
        public void Stop() => Active = false;
        public PerformAct Tick(float dt)
        {
            if (!Active) return PerformAct.None; t -= dt; if (t > 0) return PerformAct.None;
            PerformAct a; if (i < first.Length) a = first[i]; else do a = first[rng.Int(4)]; while (a == last);
            i++; last = a; t = a == PerformAct.Mimic ? rng.Range(11f, 16f) : rng.Range(5.5f, 8f); return a;
        }
    }
}
