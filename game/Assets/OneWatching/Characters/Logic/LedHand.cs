using System;
using UnityEngine;
namespace OneWatching.Chars
{
    [Flags] public enum HandCue { None = 0, Taken = 1, LetGo = 2 }
    /// <summary>
    /// The hand he holds out behind his back. It is there for as long as nobody looks at him. Taken, it holds on; looked at, it lets go and comes back
    /// when one looks away. Without a place to be led to he tries three directions, and after ten seconds the hand opens again.
    /// </summary>
    public sealed class LedHand
    {
        public const float ComesBack = .8f, OpensAfter = 10f; /** seat, door, back: where he pulls, as angles from the way he faces */ static readonly float[] pulls = { 0f, 100f, -150f };
        public bool Out { get; private set; } public bool Held { get; private set; } /** somebody looked: it is gone for now */ public bool Drawn { get; private set; } public bool Offered => Out && !Held && !Drawn; public float HeldFor { get; private set; } float unseen; HandCue news;
        public void Offer(bool on) { if (Out == on) return; Out = on; if (Held) news |= HandCue.LetGo; Held = Drawn = false; HeldFor = unseen = 0; }
        public void Reset() { Out = Held = Drawn = false; HeldFor = unseen = 0; news = HandCue.None; }
        /// <returns>false when there is no hand to take</returns>
        public bool Take() { if (Held) return true; if (!Offered) return false; Held = true; HeldFor = 0; news |= HandCue.Taken; return true; }
        public void Let() { if (!Held) return; Held = false; HeldFor = 0; news |= HandCue.LetGo; }
        /// <param name="looked">he is being looked at, longer than a glance</param><param name="goal">there is a place Danny can lead him to</param>
        public HandCue Tick(float dt, bool looked, bool goal)
        {
            if (Out) { if (looked) { Let(); Drawn = true; unseen = 0; } else if (Drawn && (unseen += dt) > ComesBack) Drawn = false; if (Held) { HeldFor += dt; if (!goal && HeldFor > OpensAfter) Let(); } }
            var n = news; news = HandCue.None; return n;
        }
        /// <summary>Which way he pulls just now, or null while the fingers only close.</summary>
        public float? Pull { get { if (!Held || HeldFor < 1.4f) return null; int i = (int)((HeldFor - 1.4f) / 2.7f); return i < pulls.Length ? pulls[i] : null; } }
    }
}
