namespace OneWatching.World
{
    /// <summary>Decides which single extra camera may render this frame. A mirror the player looks into beats every monitor.</summary>
    public sealed class FeedSchedule
    {
        float[] age = new float[8]; bool[] wanted = new bool[8]; public int Count { get; private set; } int gap;
        public int Add() { if (Count == age.Length) { System.Array.Resize(ref age, Count * 2); System.Array.Resize(ref wanted, Count * 2); } age[Count] = 99; return Count++; }
        public void Want(int feed, bool on) => wanted[feed] = on; public void Fresh(int feed) => age[feed] = 99;
        /// <summary>Index of the feed to render, or -1. fps is the limit per feed; every = render at most every n-th frame.</summary>
        public int Next(float dt, bool mirrorWants, float fps, int every)
        {
            int best = -1; float limit = 1f / fps; for (int i = 0; i < Count; i++) { if (age[i] < 99) age[i] += dt; if (wanted[i] && age[i] >= limit && (best < 0 || age[i] > age[best])) best = i; }
            if (mirrorWants) return -1; if (++gap < every) return -1; if (best < 0) return -1; gap = 0; age[best] = 0; return best;
        }
    }
}
