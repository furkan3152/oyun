using System.Runtime.CompilerServices;
namespace OneWatching
{
    /// <summary>
    /// The dice of a night. Every topic of every beat has a stream of its own, so what the player does in one room never shifts what another room draws.
    /// Nothing here comes from the clock, from a frame or from the order in which things are loaded: the same seed is the same night.
    /// </summary>
    public struct Rng
    {
        /// <summary>The night that is the same for everybody.</summary>
        public const int TheNight = 140; uint s; Rng(uint start) { s = start == 0 ? 0x9E3779B9u : start; }

        /// <param name="topic">what is drawn: "peeky", "wait", "figure_7"</param> <param name="n">the how-manieth time</param>
        public static Rng For(int seed, string beat, string topic, int n = 0)
        {
            uint h = 2166136261u ^ (uint)seed * 2654435761u; void Add(string t) { if (t != null) foreach (char c in t) h = (h ^ c) * 16777619u; h = (h ^ 0x1Fu) * 16777619u; }
            Add(Beats.Short(beat)); Add(topic); h = (h ^ (uint)n) * 16777619u; h ^= h >> 15; h *= 2246822519u; h ^= h >> 13; h *= 3266489917u; h ^= h >> 16; return new Rng(h);
        }
        /// <summary>Stream of the running beat. In the story a place where he has died is not the same place again; against the clock it is, to the last draw.</summary>
        public static Rng Tonight(string topic, int n = 0) => For(G.Game?.Get("seed", 0) ?? 0, G.Story?.CurrentBeat, topic, n + (G.Game is { Mode: GameMode.Story } g ? g.DeathsHere * 1000 : 0));

        [MethodImpl(MethodImplOptions.AggressiveInlining)] public uint Next() { if (s == 0) s = 0x9E3779B9u; s ^= s << 13; s ^= s >> 17; s ^= s << 5; return s; }
        /// <summary>0 up to, but not including, 1.</summary>
        public float Value => (Next() >> 8) / 16777216f; public float Range(float a, float b) => a + (b - a) * Value; public int Int(int n) => n <= 1 ? 0 : (int)(Next() % (uint)n); /** for whoever wants a seed */ public int Seed => (int)(Next() & 0x7fffffffu);
    }
}
