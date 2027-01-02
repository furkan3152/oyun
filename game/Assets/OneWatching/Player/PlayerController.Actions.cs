using System;
using System.Collections.Generic;
using UnityEngine;
using OneWatching.PlayerLogic;
namespace OneWatching
{
    public sealed partial class PlayerController
    {
        readonly Lungs lungs = new(); readonly BreathRhythm rhythm = new(); readonly FilmModel film = new(); readonly HoldToUse hold = new();
        // focus
        readonly Collider[] found = new Collider[48]; readonly Dictionary<Collider, IInteractable> lookup = new(); IInteractable focus; string promptRaw, promptShown, promptText; int promptStep = -1, promptPad; float reach, reachT; Vector3 reachAt;
        // filming
        int liveShown = -1; bool chapelNo;

        void TickActions(float dt)
        {
            bool control = InControl, phone = G.UI != null && G.UI.PhoneOpen;
            if (stance == Stance.Posing) enterT = Mathf.Min(1f, enterT + dt / 0.5f);
            if (control && GameInput.Down(GameAction.Flashlight) && FlashlightAvailable && !phone) { if (HandsFull) FullHands(); else Flashlight = !Flashlight; } TickPower(control && !phone, dt);
            bool wasOut = battery.Reserve; battery.Tick(torch.On, G.Game != null ? Gaze.BatteryDrain(G.Game.Difficulty) : 1f, dt); if (!wasOut && battery.Reserve) G.Audio?.Sfx("flash_die", null, 0.8f);
            if ((control || (view == ViewMode.Webcam && locks.Count == 0)) && canFilm && GameInput.Down(GameAction.Film)) ToggleFilm();
            if ((control || view == ViewMode.Webcam) && locks.Count == 0 && canPhone && G.UI != null && GameInput.Down(GameAction.Phone) && film.State == FilmModel.Phase.Down && stance is not (Stance.Posing or Stance.Climbing)) { if (HandsFull) FullHands(); else if (!phone) G.UI.OpenPhone(PhonePage.Home); else if (!GameInput.ByDpad(GameAction.Phone)) G.UI.ClosePhone(); /* the d-pad moves about in it, B puts it away */ }
            TickFilm(dt); TickPose(control, dt); TickHide(dt); TickFocus(control && !phone, dt); TickCarry(control && !phone, dt); TickHomes(dt); TickCoins();
        }

        // ---- things to use
        void TickFocus(bool can, float dt)
        {
            reachT = Mathf.Max(0f, reachT - dt); reach = Ease.To(reach, reachT > 0f || hold.Progress > 0.01f ? 1f : 0f, 0.07f, dt);
            if (!can || film.State == FilmModel.Phase.Up || (G.Minigames != null && G.Minigames.Active)) { focus = null; hold.Tick(null, 0f, false, false, dt); ClearPrompt(); return; }
            if (stance == Stance.Climbing) { focus = null; ClearPrompt(); return; } if (stance == Stance.Hiding) { focus = null; ShowPrompt(HideHint(), true, 0f); return; } if (stance == Stance.Posing) { ShowPrompt(pose.Seconds < 6f ? "ui_player_hold_breath" : null, true, 0f); return; }
            Vector3 chest = body.position + Vector3.up * Mathf.Lerp(1.25f, 0.7f, crouch01), eye = cam.transform.position, dir = cam.transform.forward; if (back > 0.3f) dir = body.forward;
            IInteractable best = null; float score = float.PositiveInfinity; handsWanted = false;
            int n = Physics.OverlapSphereNonAlloc(chest, 3.2f, found, 1 << Phys.Interactable | 1 << Phys.Prop, QueryTriggerInteraction.Collide);
            for (int i = 0; i < n; i++) { var c = found[i]; if (!lookup.TryGetValue(c, out var it)) { if (lookup.Count > 2000) lookup.Clear(); lookup[c] = it = c.GetComponentInParent<IInteractable>(); } if (it != null) Consider(it, chest, eye, dir, ref best, ref score); }
            for (int i = 0; i < Interactables.All.Count; i++) Consider(Interactables.All[i], chest, eye, dir, ref best, ref score);
            focus = best;
            bool down = GameInput.Down(GameAction.Interact), held = GameInput.Held(GameAction.Interact); float need = focus?.HoldSeconds ?? 0f;
            if (hold.Tick(focus, need, down, held, dt)) Use(focus); else if (focus != null && need <= 0f && G.Settings != null && G.Settings.On(Cfg.ToggleInteract)) GameInput.ClearToggle(GameAction.Interact);
            if (focus != null) { reachAt = focus.Focus; ShowPrompt(focus.Prompt, false, hold.Progress); return; }
            if (down) UseHeld(); string hint = nearPlinth != null ? "ui_player_pose" : handsWanted ? "ui_player_put_down" : HandHint(dt); if (hint != null) ShowPrompt(hint, true, 0f); else if (FilmOffer(dt)) ShowPrompt("ui_player_film", true, 0f); else ClearPrompt();
        }
        bool offer; float offerT;
        /// <summary>The phone only suggests itself when the light is nearly gone (beat sheet 0.7).</summary>
        bool FilmOffer(float dt)
        {
            if ((offerT -= dt) > 0f) return offer; offerT = 0.25f; offer = false; if (!canFilm || RefuseFilm || room == "chapel" || view != ViewMode.First || battery.Level >= PlayerLogic.Battery.OfferBelow || TwoHands) return false;
            Vector3 e = cam.transform.position; for (int i = 0; i < FilmSpots.All.Count && !offer; i++) { var s = FilmSpots.All[i]; if (!s.Alive || Filmed(s.Id)) continue; Vector3 p = s.Point; offer = (p - e).sqrMagnitude < s.Range * s.Range && GazeAngle(p) < s.HalfAngle && FilmSpots.Shows(e, p); } return offer;
        }
        /** something in front of him is work for two hands, and he has none free */ bool handsWanted;
        void Consider(IInteractable it, Vector3 chest, Vector3 eye, Vector3 dir, ref IInteractable best, ref float score)
        {
            if (it == null || (it is UnityEngine.Object o && !o) || ReferenceEquals(it, best) || !it.Enabled) return; Vector3 p = it.Focus; float d = Vector3.Distance(chest, p); if (carried != null && it is Component c && c.transform.IsChildOf(carried.transform)) return;
            float s = FocusPicker.Score(GazeMath.Angle(eye, dir, p) * FocusPicker.Thumb(GameInput.UsingTouch && (G.Settings?.On(Cfg.TouchAim, true) ?? true)), d, it.Range > 0f ? it.Range : 2f, ReferenceEquals(it, focus), it.Yields); if (s >= score) return;
            // Not through walls. The last hand's breadth is ignored: a panel sits in the wall it is mounted on.
            if (d > 0.35f && Between(it, chest, (p - chest) / d, d - 0.3f)) return;
            if (it.NeedsHands && TwoHands) { handsWanted = true; return; } best = it; score = s;
        }
        /// <summary>Something stands between the hand and the thing. The bed he wants to get under, the rack he wants to get into and the thing's own body do not count.</summary>
        static bool Between(IInteractable it, Vector3 from, Vector3 dir, float left)
        {
            for (int i = 0; i < 6 && left > 0f; i++) { if (!Physics.Raycast(from, dir, out var h, left, Phys.Walls, QueryTriggerInteraction.Ignore)) return false; if (!(it is Component k && h.collider.transform.IsChildOf(k.transform)) && !it.Owns(h.collider)) return true; from = h.point + dir * .005f; left -= h.distance + .005f; } return false;
        }
        public IInteractable InFocus => focus;
        /// <summary>Could somebody who walks up to it put a hand on it, from any side, standing or crouched? For the bot, which tells on things nobody can ever use.</summary>
        public bool InReach(IInteractable it)
        {
            Vector3 p = it.Focus; float range = it.Range > 0f ? it.Range : 2f;
            for (float r = .4f; r <= Mathf.Min(range, 2.8f); r += .35f) for (int i = 0; i < 20; i++)
            {
                Vector3 at = p + Quaternion.Euler(0f, i * 18f, 0f) * Vector3.forward * r; if (!Physics.Raycast(at + Vector3.up * .5f, Vector3.down, out var floor, 3f, Phys.Solid, QueryTriggerInteraction.Ignore)) continue; at.y = floor.point.y;
                foreach (float chest in chests) { if (Physics.CheckCapsule(at + Vector3.up * (BodyRadius + .1f), at + Vector3.up * (chest > 1f ? StandHeight - BodyRadius : CrouchHeight - BodyRadius), BodyRadius - .02f, Phys.Solid, QueryTriggerInteraction.Ignore)) continue; Vector3 from = at + Vector3.up * chest; float d = Vector3.Distance(from, p); if (d <= range && (d <= .35f || !Between(it, from, (p - from) / d, d - .3f))) return true; }
            }
            return false;
        }
        static readonly float[] chests = { 1.25f, .7f };
        void Use(IInteractable it)
        {
            reachT = 0.32f; reachAt = it.Focus; GameInput.ClearToggle(GameAction.Interact); fx.Rumble(0.12f, 0.06f); string id = it.Id;
            it.OnInteract(); Ev.Interacted?.Invoke(id);
        }
        void ShowPrompt(string text, bool isId, float progress)
        {
            if (string.IsNullOrEmpty(text) || G.UI == null) { ClearPrompt(); return; }
            int step = Mathf.RoundToInt(progress * 50f); int pad = GameInput.Device;
            if (!ReferenceEquals(text, promptRaw) && text != promptRaw || pad != promptPad || promptText == null)
            {
                promptRaw = text; promptPad = pad; string t = isId ? Text(text) : text;
                if (t.IndexOf('{') >= 0) t = GameInput.Expand(t); else if (t.IndexOf('[') < 0) t = "[" + GameInput.Label(GameAction.Interact) + "] " + t; promptText = t; promptStep = -1;
            }
            if (step == promptStep && promptShown == promptText) return; promptStep = step; promptShown = promptText; G.UI.Prompt(promptText, step / 50f);
        }
        void ClearPrompt() { if (promptShown == null) return; promptShown = promptText = promptRaw = null; promptStep = -1; G.UI?.Prompt(null, 0f); }
        static string Text(string id) => G.Lines != null && G.Lines.Has(id) ? G.Lines.Get(id).Text : "{Interact}";

        // ---- filming
        static float BaseLive() { return G.Game != null ? Mathf.Max(0, G.Game.Get("live_count", 1)) : 1f; }
        public bool Recording { get; set; } public bool RefuseFilm { get; set; }
        void ToggleFilm()
        {
            if (view != ViewMode.First) { Ev.FilmPressed?.Invoke(!Recording); return; } // the story owns that camera
            if (film.State == FilmModel.Phase.Up) { film.Stop(); G.Audio?.Sfx("phone_record_off", null, 0.7f); Ev.FilmPressed?.Invoke(false); return; }
            if (film.State != FilmModel.Phase.Down || TwoHands || stance == Stance.Climbing || (G.UI != null && G.UI.PhoneOpen)) return;
            chapelNo = room == "chapel"; if (RefuseFilm || chapelNo) { film.Refuse(); Ev.FilmRefused?.Invoke(room); return; }
            film.Start(); G.Audio?.Sfx("phone_record_on", null, 0.7f); Ev.FilmPressed?.Invoke(true);
        }
        void TickFilm(float dt)
        {
            if (view != ViewMode.First) return; FilmSpot spot = null; bool was = film.Rolling;
            if (film.Rolling)
            {
                float best = 999f; Vector3 eye = cam.transform.position; for (int i = 0; i < FilmSpots.All.Count; i++) { var s = FilmSpots.All[i]; if (!s.Alive || Filmed(s.Id)) continue; Vector3 p = s.Point; if ((p - eye).sqrMagnitude > s.Range * s.Range) continue; float a = GazeAngle(p); if (a < s.HalfAngle && a < best && FilmSpots.Shows(eye, p)) { best = a; spot = s; } }
                if (room == "chapel") { film.Stop(); film.Refuse(); Ev.FilmRefused?.Invoke(room); }
            }
            float before = film.Clip; bool done = film.Tick(spot?.Id, spot?.Seconds ?? 5f, spot?.PeakLive ?? 0f, BaseLive(), dt);
            if (film.Rolling != was) G.UI?.SetRecFrame(film.Rolling);
            if (film.Clip != before && film.Spot != null) Ev.FilmProgress?.Invoke(film.Spot, film.Clip); else if (before > 0f && film.Clip <= 0f) Ev.FilmProgress?.Invoke(null, 0f);
            if (done && spot != null) Bank(spot);
            int live = Mathf.RoundToInt(film.Live); if (live != liveShown && (film.State == FilmModel.Phase.Up || liveShown >= 0)) { liveT -= dt; if (liveT <= 0f || live == Mathf.RoundToInt(BaseLive())) { liveT = 0.12f; liveShown = live; G.UI?.SetViewers(live); if (film.State != FilmModel.Phase.Up && live == Mathf.RoundToInt(BaseLive())) liveShown = -1; } }
        }
        float liveT; readonly Dictionary<string, string> filmKeys = new();
        bool Filmed(string id) { if (G.Game == null) return false; if (!filmKeys.TryGetValue(id, out var k)) filmKeys[id] = k = "film_" + id; return G.Game.Get(k, false); }
        void Bank(FilmSpot s)
        {
            battery.Level += FilmModel.Reward; G.Audio?.Sfx("phone_charge", null, 0.5f);
            if (G.Game != null) { G.Game.Set("film_" + s.Id, true); G.Game.AddViews(s.Views); if (s.Counts) G.Game.AddSanity(-3f, SanityReason.Clip + ":" + s.Id); }
            if (filmChance.Filmed(s.Id, Beats.Short(G.Story?.CurrentBeat)) is { Length: > 0 } offered) G.Run?.Mind.Note(Habit.SHOW, true, offered + ".film_" + s.Id);
            Ev.FilmSpotDone?.Invoke(s.Id);
        }

        // ---- breath
        int breathGood; float breathMsg;
        void TickBreath(float dt)
        {
            bool chase = G.Enemies?.Peeky != null && G.Enemies.Peeky.State == PeekyState.Chase, control = InControl && stance != Stance.Posing; bool assist = G.Settings != null && G.Settings.On(Cfg.RhythmAssist);
            lungs.Tick(control && !rhythm.Active && GameInput.Held(GameAction.HoldBreath), Panic01, dt, stance == Stance.Hiding ? inside.AirRate : 1f); if (lungs.Gasp) { Noise(0.4f); G.Game?.AddPanic(4f); if (threatNear) G.Run?.Mind.AddStrain(Mind.By.FailedBreath); GameInput.ClearToggle(GameAction.HoldBreath); breath.InhaleNow(); }
            if (stance == Stance.Posing && pose.Gasping) breath.InhaleNow();

            bool may = control && canBreathe && !chase && !running && !lungs.Holding && film.State == FilmModel.Phase.Down; if (!may) rhythm.Stop();
            var r = may ? rhythm.Tick(GameInput.Held(GameAction.Breathe), assist, dt) : BreathRhythm.Result.None;
            if (rhythm.Active) breath.Drive(rhythm.Inhaling, rhythm.Progress); bool own = rhythm.Active;
            switch (r)
            {
                case BreathRhythm.Result.Good: G.Game?.AddPanic(-9f); G.Audio?.Sfx("breath_out_slow", null, 0.8f); fx.Rumble(0.08f, 0.2f); break;
                case BreathRhythm.Result.SetDone: G.Game?.AddPanic(-16f); G.Game?.AddSanity(1f, SanityReason.Breath); G.Audio?.Sfx("breath_out_slow", null, 0.9f); Ev.BreathSetDone?.Invoke(); break;
                case BreathRhythm.Result.Rushed: G.Audio?.Sfx("breath_out", null, 0.7f); break;
            }
            if (own && rhythm.Inhaling && rhythm.T <= dt * 1.01f) G.Audio?.Sfx("breath_in_slow", null, 0.8f);

            // Ordinary breathing is heard through the audio director; here it only moves the body.
            float effort = Mathf.Clamp01((1f - stamina.Value) * 0.9f + (stamina.Winded ? 0.2f : 0f)); if (!own) breath.Tick(Panic01, effort, HoldingBreath, dt);
        }
        float BreathNoise() => HoldingBreath ? 0f : Mathf.Lerp(0.03f, 0.3f, Mathf.InverseLerp(0.3f, 1f, breath.Effort)) * (stance == Stance.Hiding ? inside.Style.Leak : 1f);

        // ---- the end
        public bool Dead { get; private set; } Texture2D deathFrame; public Texture2D DeathFrame => deathFrame;
        public void Die(string cause)
        {
            if (Dead) return; if (G.Coop?.TryCatch(cause) == true) { Release(); return; }
            deathFrame = FrameGrab.Take(cam, deathFrame); Dead = true; deathT = 0f; film.Stop(); rhythm.Stop(); soft.Cancel(); lookTween.Active = false; ClearPrompt(); GameInput.ClearToggle(GameAction.Pose); GameInput.ClearToggle(GameAction.Crouch);
            grabber = null; grabT = 0f; grabDone = null; deathP = lastPose.P; deathR = lastPose.R; planar = Vector3.zero; if (carried != null && held == null) Drop(); fx.Rumble(1f, 0.35f); Ev.PlayerDied?.Invoke(cause);
        }
        /// <summary>The knees go first. If the kill camera takes over, this is never seen.</summary>
        Pose Fall(Pose p, float dt)
        {
            bool falling = deathT < 0.85f; deathT += dt; if (falling && deathT >= 0.85f && takeW < 0.5f) G.Audio?.Sfx("body_fall", body.position, 0.9f); float k = Mathf.Clamp01(deathT / 0.85f), g = k * k; float floor = body.position.y + 0.16f; Vector3 e = deathR.eulerAngles; float side = backSide * 74f * Ease.S(k); p.P = new Vector3(deathP.x, Mathf.Lerp(deathP.y, floor, g), deathP.z) + Vector3.up * (k >= 1f ? 0.012f * Mathf.Exp(-(deathT - 0.85f) * 5f) * Mathf.Sin(deathT * 30f) : 0f);
            p.R = Quaternion.Euler(Mathf.LerpAngle(e.x, 4f, Ease.S(k)), e.y + 14f * k * backSide, Mathf.LerpAngle(e.z, side, Ease.S(k))); return p;
        }
        public void Revive()
        {
            bool was = Dead; Dead = false; LeaveStance(false); grabber = null; grabT = 0f; grabDone = null; stamina.Reset(); lungs.Reset(); rhythm.Stop(); head.Reset(); film.Reset(BaseLive()); G.UI?.SetRecFrame(false); lookTween.Active = false; soft.Cancel(); blendT = 1f; noise = 0f; ForceCrouch = false; danny.Stop(0f); danny.SetHidden(false);
            if (held != null) LetGo(); mineDirty = true; ReturnHomes(); if (was) Ev.PlayerRevived?.Invoke();
        }
        public void PlayAnim(string clip, float fade = 0.2f) => danny.Play(clip, fade);
    }
}
