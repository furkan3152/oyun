// What a thumb is offered: only what would do something if it were pressed now. Read by the interface when the player holds a phone.
using UnityEngine;
using OneWatching.PlayerLogic;
namespace OneWatching
{
    public sealed partial class PlayerController
    {
        float sightT; bool worthFilming;
        void TickOffers(float dt)
        {
            if (!GameInput.UsingTouch) { TouchOffers.Player = 0; TouchOffers.StaysPut = TouchOffers.Creeps = false; return; }
            // a box that stands fast moves as little as a locker
            bool hidden = stance == Stance.Hiding; TouchOffers.StaysPut = hidden && (inside.Style.Way == HideWay.Out || inside.Style.Way == HideWay.Shift && !shifts); TouchOffers.Creeps = hidden && !TouchOffers.StaysPut;
            int m = 0; void Give(GameAction a, bool on) { if (on) m |= TouchOffers.Bit(a); } bool phone = G.UI != null && G.UI.PhoneOpen;
            if (view == ViewMode.Webcam && locks.Count == 0) { Give(GameAction.Film, canFilm); Give(GameAction.Phone, canPhone); TouchOffers.Player = m; return; }
            if (!InControl) { bool frozen = stance == Stance.Posing && !Dead && !Grabbed && locks.Count == 0; Give(GameAction.HoldBreath, frozen); TouchOffers.Player = m; return; }
            bool free = stance == Stance.Free, hides = stance == Stance.Hiding, poses = stance == Stance.Posing, first = view == ViewMode.First, films = film.State != FilmModel.Phase.Down, hunted = G.Enemies != null && G.Enemies.AnyoneHunting, near = (G.Enemies?.Threat ?? 0f) > .2f || threatNear || hunted;
            if (phone) { Give(GameAction.Phone, true); Give(GameAction.HoldBreath, hides || near); TouchOffers.Player = m; return; }
            Give(GameAction.Interact, free && (focus != null || held != null && !films) || hides || poses && poseHeld && pose.Seconds > 1f && Beats.Chapter(G.Story?.CurrentBeat) >= 2);
            Give(GameAction.Crouch, free || hides && inside.CanLift); Give(GameAction.HoldBreath, hides || poses || near); Give(GameAction.Breathe, canBreathe && !hunted && !films && !poses && (Panic01 > .3f || rhythm.Active));
            Give(GameAction.Flashlight, FlashlightAvailable && !HandsFull && !poses); Give(GameAction.Phone, canPhone && !HandsFull && !films && (free || hides)); Give(GameAction.Pose, free && nearPlinth != null || poses && !poseHeld); Give(GameAction.Throw, free && held != null);
            Give(GameAction.Peek, hides || free && first && !running && (near || IsCrouching)); Give(GameAction.LookBack, free && (hunted || running)); if ((sightT -= dt) <= 0f) { sightT = .3f; worthFilming = InView(); }
            Give(GameAction.Film, canFilm && stance != Stance.Climbing && !TwoHands && (films || !first || worthFilming || !RefuseFilm && battery.Level < PlayerLogic.Battery.OfferBelow)); TouchOffers.Player = m;
        }
        /// <summary>He is a man who films. Whenever he sees something people would watch, the button is there; what it is worth nobody tells him.</summary>
        bool InView()
        {
            if (!canFilm || cam == null) return false; Vector3 e = cam.transform.position; for (int i = 0; i < FilmSpots.All.Count; i++) { var s = FilmSpots.All[i]; if (!s.Alive || Filmed(s.Id)) continue; Vector3 p = s.Point; if ((p - e).sqrMagnitude < s.Range * s.Range && GazeAngle(p) < Mathf.Max(s.HalfAngle, 25f) && FilmSpots.Shows(e, p)) return true; } return G.Enemies?.Peeky is { Visible: true } k && k.Transform && (k.Transform.position - e).sqrMagnitude < 900f && GazeAngle(k.Transform.position + Vector3.up * 2.2f) < 30f;
        }
    }
}
