using System;
using System.Collections.Generic;
using UnityEngine;
using OneWatching.PlayerLogic;
namespace OneWatching
{
    public sealed partial class PlayerController
    {
        // stance: hiding or on a plinth
        readonly PoseModel pose = new(); readonly Lungs lungs = new(); readonly BreathRhythm rhythm = new(); readonly FilmModel film = new(); readonly HoldToUse hold = new();
        readonly List<Layout.Anchor> plinths = new(); readonly List<HideSpot> hides = new(); string hidingIn, poseId; Vector3 spotPos, enterFrom, returnPos; float spotYaw, spotEye, enterEye, enterT = 1f, returnYaw; bool poseHeld;
        // focus
        readonly Collider[] found = new Collider[48]; readonly Dictionary<Collider, IInteractable> lookup = new(); IInteractable focus; string promptRaw, promptShown, promptText; int promptStep = -1; bool promptPad; float reach, reachT; Vector3 reachAt;
        // carrying
        GameObject carried; bool carryTwoHands; ICarryable carryInfo; float throwHeld; readonly List<PropHome> homes = new();
        // filming
        int liveShown = -1; bool chapelNo;

        void TickActions(float dt)
        {
            bool control = InControl, phone = G.UI != null && G.UI.PhoneOpen;
            if (stance != Stance.Free) { enterT = Mathf.Min(1f, enterT + dt / (stance == Stance.Hiding ? 0.75f : 0.5f)); }
            if (control && GameInput.Down(GameAction.Flashlight) && FlashlightAvailable && !phone) Flashlight = !Flashlight;
            bool wasOut = battery.Reserve; battery.Tick(torch.On, G.Game != null ? Gaze.BatteryDrain(G.Game.Difficulty) : 1f, dt); if (!wasOut && battery.Reserve) G.Audio?.Sfx("flash_die", null, 0.8f);
            if ((control || (view == ViewMode.Webcam && locks.Count == 0)) && canFilm && GameInput.Down(GameAction.Film)) ToggleFilm();
            if ((control || view == ViewMode.Webcam) && locks.Count == 0 && canPhone && G.UI != null && GameInput.Down(GameAction.Phone) && film.State == FilmModel.Phase.Down && stance != Stance.Posing) { if (phone) G.UI.ClosePhone(); else G.UI.OpenPhone(PhonePage.Home); }
            TickFilm(dt); TickPose(control, dt); TickHide(control && !phone); TickFocus(control && !phone, dt); TickCarry(control && !phone, dt); TickHomes(dt);
        }

        // ---- hiding places and plinths
        void BuildSpots()
        {
            hidesBuilt = true; foreach (var a in G.Layout.Hide.Values) hides.Add(new HideSpot(a, this)); plinths.AddRange(G.Layout.Pose.Values);
            foreach (var a in G.Layout.Anchors.Values) if (a.Id.IndexOf("plinth", StringComparison.Ordinal) >= 0 || a.Id.IndexOf("pedestal", StringComparison.Ordinal) >= 0) plinths.Add(a);
            foreach (var h in hides) Interactables.Add(h);
        }
        /// <summary>Hiding is offered to somebody on foot with free hands who may hide.</summary>
        internal bool MayHide => canHide && stance == Stance.Free && !(carried != null && carryTwoHands);
        public void HideIn(string id) { foreach (var h in hides) if (h.Id == id) { Enter(Stance.Hiding, h.Id, h.Anchor.Pos, h.Anchor.Yaw, h.EyeHeight); return; } if (G.Layout != null && G.Layout.Has(id)) { var a = G.Layout.Get(id); Enter(Stance.Hiding, id, a.Pos, a.Yaw, 1.3f); } else Debug.LogWarning($"Player: no hiding place '{id}'"); }
        void Enter(Stance s, string id, Vector3 pos, float spotYaw_, float eye)
        {
            if (Dead || Grabbed) return; if (stance != Stance.Free) LeaveStance(false);
            film.Stop(); rhythm.Stop(); returnPos = body.position; returnYaw = yaw; enterFrom = body.position; enterEye = eyeHeight; spotPos = pos; spotYaw = spotYaw_; spotEye = eye; enterT = 0f; stance = s; cc.enabled = false;
            Vector3 f = Quaternion.Euler(0f, spotYaw, 0f) * Vector3.forward;
            // Placed there by the story from far away: come out in front of it.
            if ((returnPos - pos).sqrMagnitude > 9f || Mathf.Abs(returnPos.y - pos.y) > 1.2f) { returnPos = pos + f * 0.95f; returnPos.y = Phys.FloorY(returnPos, 1f, 2f, pos.y); enterFrom = pos; }
            body.position = pos; body.rotation = Quaternion.Euler(0f, spotYaw, 0f); bodyYaw = spotYaw; Physics.SyncTransforms(); if (view == ViewMode.First) lookTween = new LookTween { Active = true, Target = pos + Vector3.up * eye + f * 6f, Len = s == Stance.Hiding ? 0.75f : 0.5f, Yaw0 = yaw, Pitch0 = pitch };
            lungs.Reset(); planar = vel = Vector3.zero;
            if (s == Stance.Hiding) { hidingIn = id; Flashlight = false; G.Audio?.Sfx("hide_enter", pos, 0.7f); Noise(0.12f); Ev.HideChanged?.Invoke(id); } else { poseId = id; pose.Begin(); G.Audio?.Sfx("foot_wood", pos, 0.6f); }
        }
        void LeaveStance(bool walkOut)
        {
            if (stance == Stance.Free) return; var was = stance; stance = Stance.Free; poseHeld = false; Vector3 eye = lastPose.P; danny.SetHidden(false); enterT = 1f;
            body.position = returnPos; body.rotation = Quaternion.Euler(0f, returnYaw, 0f); Physics.SyncTransforms(); cc.enabled = true; fallSpeed = 0f; airT = 0f; head.Reset(); if (lookTween.Active) lookTween.Active = false; if (walkOut) { Blend(0.5f); if (view == ViewMode.Third) op.Cut(body.position, yaw, pitch); }
            if (was == Stance.Hiding) { hidingIn = null; G.Audio?.Sfx("cloth_move", spotPos, 0.7f); Noise(0.14f); Ev.HideChanged?.Invoke(null); } else { poseId = null; GameInput.ClearToggle(GameAction.Pose); }
        }
        public void LeaveHiding() { if (stance == Stance.Hiding) LeaveStance(true); }
        void TickHide(bool control) { if (stance == Stance.Hiding && control && enterT >= 1f && (GameInput.Down(GameAction.Interact) || GameInput.Down(GameAction.Crouch) || GameInput.Move.y > 0.75f && now - movedAt > 0.35f && now - hideSince > 1.2f)) LeaveStance(true); if (GameInput.Move.y < 0.3f) movedAt = now; if (stance != Stance.Hiding) hideSince = now; }
        float movedAt, hideSince;

        Layout.Anchor NearPlinth()
        {
            Layout.Anchor best = null; float d = 1.7f; foreach (var a in plinths) { Vector3 v = a.Pos - body.position; if (Mathf.Abs(v.y) > 1.2f) continue; v.y = 0f; float m = v.magnitude; if (m < d) { d = m; best = a; } }
            return best;
        }
        public void EnterPose(string id, bool keep = false)
        {
            foreach (var a in plinths) if (a.Id == id) { StepOn(a, keep); return; }
            if (G.Layout != null && G.Layout.Has(id)) StepOn(G.Layout.Get(id), keep); else Debug.LogWarning($"Player: no plinth '{id}'");
        }
        void StepOn(Layout.Anchor a, bool keep) { Vector3 p = a.Pos; p.y = Phys.FloorY(p, 1.1f, 1.3f, p.y); Enter(Stance.Posing, a.Id, p, a.Yaw, StandEye); poseHeld = keep; }
        public void LeavePose() { if (stance == Stance.Posing) LeaveStance(true); }
        void TickPose(bool control, float dt)
        {
            if (stance == Stance.Free)
            {
                if (!control || !canPose || !grounded || film.State != FilmModel.Phase.Down) { nearPlinth = null; return; }
                nearPlinth = NearPlinth(); if (nearPlinth != null && GameInput.Down(GameAction.Pose)) { if (carried != null) Drop(); StepOn(nearPlinth, false); }
                return;
            }
            if (stance != Stance.Posing) return;
            bool can = locks.Count == 0 && !Dead && !Grabbed; Vector2 st = GameInput.LookStick;
            var tell = pose.Tick(can ? GameInput.MousePixels.magnitude : 0f, can ? st.magnitude : 0f, can ? GameInput.Move.magnitude : 0f, can && GameInput.Held(GameAction.HoldBreath), BreathCovered, G.Game != null ? G.Game.Difficulty : Difficulty.Creator, dt);
            if (tell == PoseModel.Tell.Move) { Ev.PoseTell?.Invoke("move"); G.Audio?.Sfx("cloth_move", body.position, 0.4f); } else if (tell == PoseModel.Tell.Breath) Ev.PoseTell?.Invoke("breath");
            if (pose.Gasping) GameInput.ClearToggle(GameAction.HoldBreath);
            if (!poseHeld && can && enterT >= 1f && !GameInput.Held(GameAction.Pose)) LeaveStance(true);
        }
        Layout.Anchor nearPlinth;

        // ---- things to use
        void TickFocus(bool can, float dt)
        {
            reachT = Mathf.Max(0f, reachT - dt); reach = Ease.To(reach, reachT > 0f || hold.Progress > 0.01f ? 1f : 0f, 0.07f, dt);
            if (!can || film.State == FilmModel.Phase.Up || (G.Minigames != null && G.Minigames.Active)) { focus = null; hold.Tick(null, 0f, false, false, dt); ClearPrompt(); return; }
            if (stance == Stance.Hiding) { ShowPrompt(enterT >= 1f ? "ui_player_leave" : null, true, 0f); return; } if (stance == Stance.Posing) { ShowPrompt(pose.Seconds < 6f ? "ui_player_hold_breath" : null, true, 0f); return; }
            Vector3 chest = body.position + Vector3.up * Mathf.Lerp(1.25f, 0.7f, crouch01), eye = cam.transform.position, dir = cam.transform.forward; if (back > 0.3f) dir = body.forward;
            IInteractable best = null; float score = float.PositiveInfinity;
            int n = Physics.OverlapSphereNonAlloc(chest, 3.2f, found, 1 << Phys.Interactable | 1 << Phys.Prop, QueryTriggerInteraction.Collide);
            for (int i = 0; i < n; i++) { var c = found[i]; if (!lookup.TryGetValue(c, out var it)) { if (lookup.Count > 2000) lookup.Clear(); lookup[c] = it = c.GetComponentInParent<IInteractable>(); } if (it != null) Consider(it, chest, eye, dir, ref best, ref score); }
            for (int i = 0; i < Interactables.All.Count; i++) Consider(Interactables.All[i], chest, eye, dir, ref best, ref score);
            focus = best;
            bool down = GameInput.Down(GameAction.Interact), held = GameInput.Held(GameAction.Interact); float need = focus?.HoldSeconds ?? 0f;
            if (hold.Tick(focus, need, down, held, dt)) Use(focus); else if (focus != null && need <= 0f && G.Settings != null && G.Settings.On(Cfg.ToggleInteract)) GameInput.ClearToggle(GameAction.Interact);
            if (focus != null) { reachAt = focus.Focus; ShowPrompt(focus.Prompt, false, hold.Progress); } else if (nearPlinth != null) ShowPrompt("ui_player_pose", true, 0f); else if (FilmOffer(dt)) ShowPrompt("ui_player_film", true, 0f); else ClearPrompt();
        }
        bool offer; float offerT;
        /// <summary>The phone only suggests itself when the light is nearly gone (beat sheet 0.7).</summary>
        bool FilmOffer(float dt)
        {
            if ((offerT -= dt) > 0f) return offer; offerT = 0.25f; offer = false; if (!canFilm || RefuseFilm || room == "chapel" || view != ViewMode.First || battery.Level >= PlayerLogic.Battery.OfferBelow || (carried != null && carryTwoHands)) return false;
            Vector3 e = cam.transform.position; for (int i = 0; i < FilmSpots.All.Count && !offer; i++) { var s = FilmSpots.All[i]; if (!s.Alive || Filmed(s.Id)) continue; Vector3 p = s.Point; offer = (p - e).sqrMagnitude < s.Range * s.Range && GazeAngle(p) < s.HalfAngle && Phys.Sight(e, p); } return offer;
        }
        void Consider(IInteractable it, Vector3 chest, Vector3 eye, Vector3 dir, ref IInteractable best, ref float score)
        {
            if (it == null || (it is UnityEngine.Object o && !o) || ReferenceEquals(it, best) || !it.Enabled) return; Vector3 p = it.Focus; float d = Vector3.Distance(chest, p); if (carried != null && it is Component c && c.transform.IsChildOf(carried.transform)) return;
            float s = FocusPicker.Score(GazeMath.Angle(eye, dir, p), d, it.Range > 0f ? it.Range : 2f, ReferenceEquals(it, focus)); if (s >= score) return;
            // Not through walls. The last hand's breadth is ignored: a panel sits in the wall it is mounted on.
            Vector3 v = p - chest; if (d > 0.35f && Physics.Raycast(chest, v / d, out var h, d - 0.3f, Phys.Walls, QueryTriggerInteraction.Ignore) && !(it is Component k && h.collider.transform.IsChildOf(k.transform))) return;
            best = it; score = s;
        }
        void Use(IInteractable it)
        {
            reachT = 0.32f; reachAt = it.Focus; GameInput.ClearToggle(GameAction.Interact); fx.Rumble(0.12f, 0.06f); string id = it.Id;
            it.OnInteract(); Ev.Interacted?.Invoke(id);
        }
        void ShowPrompt(string text, bool isId, float progress)
        {
            if (string.IsNullOrEmpty(text) || G.UI == null) { ClearPrompt(); return; }
            int step = Mathf.RoundToInt(progress * 50f); bool pad = GameInput.UsingGamepad;
            if (!ReferenceEquals(text, promptRaw) && text != promptRaw || pad != promptPad || promptText == null)
            {
                promptRaw = text; promptPad = pad; string t = isId ? Text(text) : text;
                if (t.IndexOf('{') >= 0) t = GameInput.Expand(t); else if (t.IndexOf('[') < 0) t = "[" + GameInput.Label(GameAction.Interact) + "] " + t; promptText = t; promptStep = -1;
            }
            if (step == promptStep && promptShown == promptText) return; promptStep = step; promptShown = promptText; G.UI.Prompt(promptText, step / 50f);
        }
        void ClearPrompt() { if (promptShown == null) return; promptShown = promptText = promptRaw = null; promptStep = -1; G.UI?.Prompt(null, 0f); }
        static string Text(string id) => G.Lines != null && G.Lines.Has(id) ? G.Lines.Get(id).Text : "{Interact}";

        // ---- carrying
        public GameObject Carried => carried;
        public void Carry(GameObject prop)
        {
            if (prop == null || prop == carried) return; if (carried != null) Drop();
            carried = prop; carryInfo = prop.GetComponentInChildren<ICarryable>(); var b = RoughBounds(prop); carryTwoHands = carryInfo != null ? carryInfo.TwoHands : Mathf.Max(b.size.x, Mathf.Max(b.size.y, b.size.z)) > 0.32f;
            PropHome h = null; foreach (var x in homes) if (x.Prop == prop) h = x; if (h == null) homes.Add(h = new PropHome(prop)); h.Pick(carryTwoHands, arms, danny, view == ViewMode.First);
            carryInfo?.OnCarried(true); G.Audio?.Sfx("cloth_move", prop.transform.position, 0.7f); Ev.CarryChanged?.Invoke(prop); throwHeld = 0f;
        }
        static Bounds RoughBounds(GameObject g) { var b = new Bounds(g.transform.position, Vector3.zero); bool any = false; foreach (var r in g.GetComponentsInChildren<Renderer>()) { if (any) b.Encapsulate(r.bounds); else { b = r.bounds; any = true; } } return b; }
        PropHome Home(GameObject p) { foreach (var h in homes) if (h.Prop == p) return h; return null; }
        public void Drop()
        {
            if (carried == null) { carried = null; return; } var h = Home(carried); Vector3 f = Quaternion.Euler(0f, bodyYaw, 0f) * Vector3.forward, p = body.position + Vector3.up * 0.8f; float d = Physics.SphereCast(p, 0.15f, f, out var hit, 0.65f, Phys.Walls, QueryTriggerInteraction.Ignore) ? hit.distance : 0.65f; p += f * d; p.y = Phys.FloorY(p, 0.1f, 2.5f, body.position.y);
            var was = carried; carried = null; carryInfo?.OnCarried(false); carryInfo = null; h?.Put(p, bodyYaw); G.Audio?.Sfx("toy_blocks", p, 0.35f); Noise(0.1f); Ev.CarryChanged?.Invoke(null); if (was == null) homes.Remove(h);
        }
        public void Throw()
        {
            if (carried == null) return; var h = Home(carried); if (h == null) { Drop(); return; } float noiseOnHit = carryInfo != null ? carryInfo.ImpactNoise : 0.55f; carried = null; carryInfo?.OnCarried(false); carryInfo = null;
            Vector3 dir = (cam.transform.forward + Vector3.up * 0.22f).normalized, from = body.position + Vector3.up * (eyeHeight - 0.15f) + Quaternion.Euler(0f, yaw, 0f) * Vector3.right * 0.18f; if (Physics.Raycast(from, dir, 0.4f, Phys.Walls)) { h.Put(body.position, bodyYaw); return; }
            h.Fly(from + dir * 0.3f, dir * 8.2f + new Vector3(vel.x, 0f, vel.z) * 0.6f, noiseOnHit); G.Audio?.Sfx("cloth_move", from, 0.6f); reachT = 0.25f; reachAt = from + dir * 1.2f; Ev.CarryChanged?.Invoke(null);
        }
        void TickCarry(bool can, float dt)
        {
            if (carried == null) { if (!ReferenceEquals(carried, null)) { carried = null; carryInfo = null; Ev.CarryChanged?.Invoke(null); } throwHeld = 0f; return; }
            Home(carried)?.Hold(view == ViewMode.First, arms, danny, dt);
            if (!can) { throwHeld = 0f; return; } bool mayThrow = carryInfo == null ? !carryTwoHands : carryInfo.Throwable;
            if (GameInput.Held(GameAction.Throw)) throwHeld += dt; else if (throwHeld > 0f) { if (throwHeld > 0.28f && mayThrow) Throw(); else Drop(); throwHeld = 0f; }
        }
        void TickHomes(float dt) { for (int i = homes.Count - 1; i >= 0; i--) { var h = homes[i]; if (h.Prop == null) { homes.RemoveAt(i); continue; } if (h.Prop != carried && h.Tick(this, dt)) homes.RemoveAt(i); } }

        // ---- filming
        static float BaseLive() { return G.Game != null ? Mathf.Max(0, G.Game.Get("live_count", 1)) : 1f; }
        public bool Recording { get; set; } public bool RefuseFilm { get; set; }
        void ToggleFilm()
        {
            if (view != ViewMode.First) { Ev.FilmPressed?.Invoke(!Recording); return; } // the story owns that camera
            if (film.State == FilmModel.Phase.Up) { film.Stop(); G.Audio?.Sfx("phone_record_off", null, 0.7f); Ev.FilmPressed?.Invoke(false); return; }
            if (film.State != FilmModel.Phase.Down || (carried != null && carryTwoHands) || (G.UI != null && G.UI.PhoneOpen)) return;
            chapelNo = room == "chapel"; if (RefuseFilm || chapelNo) { film.Refuse(); Ev.FilmRefused?.Invoke(room); return; }
            film.Start(); G.Audio?.Sfx("phone_record_on", null, 0.7f); Ev.FilmPressed?.Invoke(true);
        }
        void TickFilm(float dt)
        {
            if (view != ViewMode.First) return; FilmSpot spot = null; bool was = film.Rolling;
            if (film.Rolling)
            {
                float best = 999f; Vector3 eye = cam.transform.position; for (int i = 0; i < FilmSpots.All.Count; i++) { var s = FilmSpots.All[i]; if (!s.Alive || Filmed(s.Id)) continue; Vector3 p = s.Point; if ((p - eye).sqrMagnitude > s.Range * s.Range) continue; float a = GazeAngle(p); if (a < s.HalfAngle && a < best && Phys.Sight(eye, p)) { best = a; spot = s; } }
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
            Ev.FilmSpotDone?.Invoke(s.Id);
        }

        // ---- breath
        int breathGood; float breathMsg;
        void TickBreath(float dt)
        {
            bool chase = G.Enemies?.Peeky != null && G.Enemies.Peeky.State == PeekyState.Chase, control = InControl && stance != Stance.Posing; bool assist = G.Settings != null && G.Settings.On(Cfg.RhythmAssist);
            lungs.Tick(control && !rhythm.Active && GameInput.Held(GameAction.HoldBreath), Panic01, dt); if (lungs.Gasp) { Noise(0.4f); G.Game?.AddPanic(4f); GameInput.ClearToggle(GameAction.HoldBreath); breath.InhaleNow(); }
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
        float BreathNoise() => HoldingBreath ? 0f : Mathf.Lerp(0.03f, 0.3f, Mathf.InverseLerp(0.3f, 1f, breath.Effort));

        // ---- the end
        public bool Dead { get; private set; } Texture2D deathFrame; public Texture2D DeathFrame => deathFrame;
        public void Die(string cause)
        {
            if (Dead) return; if (G.Coop?.TryCatch(cause) == true) { Release(); return; }
            deathFrame = FrameGrab.Take(cam, deathFrame); Dead = true; deathT = 0f; film.Stop(); rhythm.Stop(); soft.Cancel(); lookTween.Active = false; ClearPrompt(); GameInput.ClearToggle(GameAction.Pose); GameInput.ClearToggle(GameAction.Crouch);
            grabber = null; grabT = 0f; grabDone = null; deathP = lastPose.P; deathR = lastPose.R; planar = Vector3.zero; if (carried != null) Drop(); fx.Rumble(1f, 0.35f); Ev.PlayerDied?.Invoke(cause);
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
            foreach (var h in homes) if (h.Prop != null && h.Prop != carried) h.Return(); homes.RemoveAll(h => h.Prop != carried || h.Prop == null); if (was) Ev.PlayerRevived?.Invoke();
        }
        public void PlayAnim(string clip, float fade = 0.2f) => danny.Play(clip, fade);
    }
}
