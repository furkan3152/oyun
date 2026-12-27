// There is one phone. The interface draws it, or his hand holds the thing itself out: never both. Each says here what it does right now.
using UnityEngine;
namespace OneWatching
{
    /// <summary>Written by the interface and by the player's hand, read by the other one. Pixels are those of PhoneFrame (the picture is 1080 high).</summary>
    public static class OnePhone
    {
        /// <summary>The interface shows it, open or only looking out of the pocket.</summary>
        public static bool Drawn { get; private set; }
        /// <summary>How far the drawn one is moved from its place, to the right and down, and how far it is turned (degrees, clockwise).</summary>
        public static Vector2 Moved { get; private set; } = new(0f, PhoneFrame.Away); public static float Turned { get; private set; }
        /// <summary>Somebody rings or talks: the drawn one has to be seen, and the hand gives up what it was doing with it.</summary>
        public static bool Calls { get; private set; }
        /// <summary>The hand holds it out (he films, or it is his only light), or is not free. A message waits until it comes down.</summary>
        public static bool Held { get; set; }
        public static void Draw(Vector2 moved, float turned, bool calls) { Drawn = true; Moved = moved; Turned = turned; Calls = calls; }
        public static void Away() { Drawn = Calls = false; Moved = new Vector2(0f, PhoneFrame.Away); Turned = 0f; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { Away(); Held = false; }

        /// <summary>Whether the interface has to move and show its phone this frame. A call goes before everything; a message lets the hand finish.</summary>
        public static bool Wanted(bool open, bool calls, float looksOut) => open || calls || looksOut > 0f && !Held;
    }
}
