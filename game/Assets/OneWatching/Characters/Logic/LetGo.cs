namespace OneWatching.Chars
{
    /// <summary>In a relief whoever hunts lets go: at once when he does not see anybody, at the latest after LetGoWithin seconds.</summary>
    public struct LetGoRule
    {
        float t;
        public bool Tick(float dt, bool relief, bool hunts, bool sees) { if (!relief || !hunts) { t = 0; return false; } t += dt; if (sees ? t < Director.LetGoWithin - 2f : t < 2f) return false; t = 0; return true; }
    }
    /// <summary>Sent by a chapter in the middle of a relief: then it is to be. Only for this relief, the next one holds for everybody.</summary>
    public struct SentAnyway { public bool On { get; private set; } public void Sent(bool relief) => On = relief; public void Tick(bool relief) => On &= relief; }
}
