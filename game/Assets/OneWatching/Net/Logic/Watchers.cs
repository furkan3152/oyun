// "1 watching you" (16, 1.2.3). True to the letter, slow on purpose, and never explained.
using UnityEngine;
namespace OneWatching.Coop
{
    public struct WatchFacts { /** the friend has me in the middle third of his picture, in free line of sight */ public bool FriendHasMe; /** and he plays: connected, not away, eyes open */ public bool FriendHasEyes; public bool FriendFilms; /** his face points at me, in free line of sight; between two only at whom his head is turned to */ public bool HeFaces; /** car, chapel, photo booth: no number there */ public bool Off; }

    /// <summary>The number of one player, made on his own machine from the state of the host and the frame of the friend. Figures and the Stand-in have no eyes: nobody passes them in.</summary>
    public sealed class Watchers
    {
        public const float Middle = 14f, Face = 30f, Far = 40f, Hold = .7f, LetGo = 1f, Every = .25f; float on, off, wait; bool friend; bool he;
        /** -1 while there is none to show */ public int Count { get; private set; } = -1; /** the friend films, and I am in the picture */ public bool Rec { get; private set; }
        public void Tick(float dt, in WatchFacts f)
        {
            if (!f.FriendHasEyes) { friend = false; on = 0f; off = 0f; } else if (f.FriendHasMe) { on += dt; off = 0f; if (on >= Hold - 1e-4f) friend = true; } else { on = 0f; off += dt; if (off >= LetGo) friend = false; } he = f.HeFaces;
            if (f.Off) { Count = -1; Rec = false; wait = 0f; return; } if ((wait -= dt) > 0f) return; wait = Every; Count = (friend ? 1 : 0) + (he ? 1 : 0); Rec = friend && f.FriendFilms;
        }
        public static bool InMiddle(Vector3 eye, Vector3 look, Vector3 at) => Within(eye, look, at, Middle); public static bool Faces(Vector3 face, Vector3 forward, Vector3 at) => Within(face, forward, at, Face);
        static bool Within(Vector3 from, Vector3 dir, Vector3 at, float half) { var d = at - from; float m = d.magnitude; return m <= Far && m > .01f && dir.sqrMagnitude > .01f && Vector3.Angle(dir, d) <= half; }
        public static bool OffIn(string room, string hidingIn) => room is "chapel" or "car" || hidingIn == "hide_photo_booth";
    }
}
