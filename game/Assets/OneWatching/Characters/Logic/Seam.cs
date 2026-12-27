using UnityEngine;
namespace OneWatching.Chars
{
    public enum Seam { Whole, /** it is opening right now */ Tears, /** one hand stays there */ Held, Pinned }

    /// <summary>The seam of his head, from ear to neck. Less than a second somebody can be seen in it, then the palm is there, and he needs three seconds to put himself in order.</summary>
    public sealed class SeamLogic
    {
        public const float OpenSeconds = .26f, FaceFrom = .16f, FaceTo = .92f, PalmFrom = .45f, PalmThere = .86f, OrderSeconds = 3f;
        public Seam State { get; private set; } public float Time { get; private set; } public bool Busy => State == Seam.Tears;
        public void Set(Seam s) { State = s; Time = 0; }
        /// <summary>0..1 for the shape head_tear.</summary>
        public float Open => State switch { Seam.Tears => Mathf.Lerp(Qx.Smooth(Time / OpenSeconds), .55f, Qx.Smooth((Time - PalmThere) / 1.2f)), Seam.Held => .55f, Seam.Pinned => .09f, _ => 0f };
        public bool Face => State == Seam.Tears && Time >= FaceFrom && Time < FaceTo;
        /// <summary>0..1 how far the palm is up.</summary>
        public float Palm => State == Seam.Tears ? Qx.Smooth((Time - PalmFrom) / (PalmThere - PalmFrom)) : State == Seam.Held ? 1f : 0f;
        /// <returns>true in the moment he has himself in order again</returns>
        public bool Tick(float dt) { if (State != Seam.Tears) return false; Time += dt; if (Time < OrderSeconds) return false; Set(Seam.Held); return true; }
    }

    /// <summary>He moves something in the shop: a whir where it stood, then one scrape where it stands. Never in front of anybody's eyes; when somebody looks in between, it waits.</summary>
    public sealed class ShopMove
    {
        public const float Whir = 1.3f, Patience = 30f; public string Source, Target; public float Time { get; private set; } public bool Over { get; private set; } bool whirred;
        public ShopMove(string source, string target) { Source = source; Target = target; }
        /// <returns>1: let the lens whir at the source, 2: it stands at the target now, 0: nothing</returns>
        public int Tick(float dt, bool seen)
        {
            if (Over) return 0; Time += dt; if (Time > Patience) { Over = true; return 0; } if (!whirred) { if (seen) return 0; whirred = true; Time = 0; return 1; }
            if (Time < Whir || seen) return 0; Over = true; return 2;
        }
    }
}
