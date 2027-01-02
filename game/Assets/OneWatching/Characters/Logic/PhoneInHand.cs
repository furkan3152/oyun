using UnityEngine;
namespace OneWatching.Chars
{
    /// <summary>A person who films or looks at a phone has one. Which movements need it, and how it lies in the hands.</summary>
    public static class PhoneInHand
    {
        public enum Hold { None, /** sideways, by both ends */ Ends, /** upright, in the right hand alone */ Palm }
        /// <param name="clip">a recorded movement plays; the drawn poses hold it by both ends</param>
        public static Hold Of(string movement, bool clip) => movement switch { "film" or "film_with_phone" or "copy_film" => Hold.Ends, "phone" or "phone_look" => clip ? Hold.Palm : Hold.Ends, "selfie" => clip ? Hold.Palm : Hold.None, _ => Hold.None };

        // the same numbers as PhoneHold.AtTheEnd of the player: the wrist of the right hand, seen from the middle of the glass (x along the phone, y to its upper edge, z away from the eyes)
        public static readonly Vector3 Wrist = new(.106f, -.118f, .034f), Fingers = new(-.48f, .88f, .04f), Back = new(.25f, .09f, 1f);
        /** the middle of the glass in the model; its origin is where one holds it */ static readonly Vector3 glass = new(0f, .03f, .005f);
        /// <param name="wrist">where the right hand is</param><param name="fingers">where its fingers go</param><param name="back">where its back faces</param><param name="palm">the socket in the palm</param>
        /// <summary>The model stands upright and shows its glass along z.</summary>
        public static void Place(Hold hold, Vector3 wrist, Vector3 fingers, Vector3 back, Vector3 palm, out Vector3 at, out Quaternion turn)
        {
            if (hold == Hold.Palm) { turn = Qx.Look(-back, fingers); at = palm; return; }
            var held = Qx.Look(fingers, back) * Qx.Inv(Qx.Look(Fingers, Back)); turn = held * Qx.Look(Vector3.back, Vector3.left); at = wrist - held * Wrist - turn * glass;
        }
    }
}
