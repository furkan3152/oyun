using System;
using System.Collections.Generic;
using UnityEngine;
using OneWatching.PlayerLogic;
namespace OneWatching
{
    // stance: in a hiding place, behind cover, or on a plinth
    public sealed partial class PlayerController
    {
        readonly PoseModel pose = new(); readonly HideModel inside = new(); readonly List<Layout.Anchor> plinths = new(); readonly List<HideSpot> hides = new(); InsideView insideView; IDoor leaf; string hidingIn, poseId; Vector3 spotPos, enterFrom, returnPos; float spotYaw, spotEye, enterEye, enterT = 1f, returnYaw; bool poseHeld, outSaid;
        void BuildSpots()
        {
            hidesBuilt = true; foreach (var a in G.Layout.Hide.Values) hides.Add(new HideSpot(a, this)); plinths.AddRange(G.Layout.Pose.Values);
            foreach (var a in G.Layout.Anchors.Values) if (a.Id.IndexOf("plinth", StringComparison.Ordinal) >= 0 || a.Id.IndexOf("pedestal", StringComparison.Ordinal) >= 0) plinths.Add(a);
            foreach (var h in hides) Offer(h); BuildWays(); BuildThings();
        }
        /// <summary>His own places, ladders and hooks. They hold on to him, so they leave with him.</summary>
        void Offer(IInteractable spot) { spots.Add(spot); Interactables.Add(spot); } readonly List<IInteractable> spots = new(); void WithdrawSpots() { foreach (var s in spots) Interactables.Remove(s); spots.Clear(); }
        public string HideFamily => stance == Stance.Hiding ? hideAt?.Family ?? HideKinds.Family(hideAt?.Kind) : stance == Stance.Posing && !poseHeld ? HideKinds.Pose : Cover != null ? HideKinds.Cover : null;
        public float HideSeconds => stance == Stance.Hiding ? now - hideSince : Cover != null ? now - coverSince : 0f;
        /// <summary>Hiding is offered to somebody on foot with free hands who may hide.</summary>
        internal bool MayHide => canHide && stance == Stance.Free; Layout.Anchor hideAt;
        public void HideIn(string id)
        {
            foreach (var h in hides) if (h.Id == id) { Hide(h.Anchor, h.EyeHeight, false); return; }
            if (G.Layout != null && G.Layout.TryGet(id, out var a)) Hide(a, HideSpot.Height(a), false); else Debug.LogWarning($"Player: no hiding place '{id}'");
        }
        /// <param name="walked">he went in by himself, from right in front of it</param>
        internal void Hide(Layout.Anchor a, float eye, bool walked)
        {
            if (Dead || Grabbed) return; if (stance != Stance.Free) LeaveStance(false); hideAt = a; inside.Begin(HideStyle.Of(a.Family ?? HideKinds.Family(a.Kind)), a.Good, Seed(a.Id)); shifts = inside.Style.Way == HideWay.Shift ? G.World?.HideThing(a.Id) : null; Enter(Stance.Hiding, a.Id, HidePlaces.At(a), a.Yaw, eye);
            // between coats one walks in: nothing turns his head for him
            if (walked && inside.Style.Enter < .5f) lookTween.Active = false; if (view == ViewMode.Third) GoInside(walked); insideView.Begin(inside.Style, Seed(a.Id), a);
            leaf = G.World?.Door(a.Id); if (leaf != null) { leaf.Open(.3f); leafShuts = true; } SaySpot(inside.Style.InSound, .7f, leaf == null); Noise(inside.Style.InNoise);
        }
        /// <summary>By day: whoever holds the camera goes in with him. Walking in he has a third of a second for the way to his eyes, and Danny is not in his way; when the story puts him in there it is a cut.</summary>
        void GoInside(bool walked)
        {
            ApplyView(); peekHeld = 0f; if (walked) { pitch += OperatorBrain.DownTilt; lookTween.Pitch0 = pitch; Blend(Mathf.Min(.35f, inside.Style.Enter)); return; }
            inside.Settle(); enterT = 1f; blendT = 1f; lookTween.Active = false; yaw = spotYaw; pitch = 0f;
        }
        static int Seed(string id) { int n = 17; foreach (char c in id) n = n * 31 + c; return n & 0xFFFF; }
        void SaySpot(string sfx, float volume, bool own = true) { if (own) G.Audio?.Sfx(sfx, body.position + Vector3.up * Mathf.Min(1f, Mathf.Max(.2f, spotEye)), volume, 1f + .06f * Ease.Drift(now * 3f, 5f)); }
        void Enter(Stance s, string id, Vector3 pos, float spotYaw_, float eye)
        {
            if (stance != Stance.Free) LeaveStance(false);
            film.Stop(); rhythm.Stop(); returnPos = body.position; returnYaw = yaw; enterFrom = body.position; enterEye = eyeHeight; spotPos = pos; spotYaw = spotYaw_; spotEye = eye; enterT = 0f; stance = s; cc.enabled = false; duck.Reset(); outSaid = false; SeenHiding = false;
            Vector3 f = Quaternion.Euler(0f, spotYaw, 0f) * Vector3.forward;
            // Placed there by the story from far away: come out in front of it.
            if ((returnPos - pos).sqrMagnitude > 9f || Mathf.Abs(returnPos.y - pos.y) > 1.2f) { returnPos = pos + f * 0.95f; returnPos.y = Phys.FloorY(returnPos, 1f, 2f, pos.y); foreach (var way in HideStyle.WaysOut(pos, f)) if (Standable(way, pos.y, pos) is Vector3 free) { returnPos = free; break; } enterFrom = pos; }
            body.position = pos; body.rotation = Quaternion.Euler(0f, spotYaw, 0f); bodyYaw = spotYaw; Physics.SyncTransforms(); if (OwnEyes) lookTween = new LookTween { Active = true, Target = pos + Vector3.up * eye + f * 6f, Len = s == Stance.Hiding ? Mathf.Min(0.75f, inside.Style.Enter) : 0.5f, Yaw0 = yaw, Pitch0 = pitch };
            lungs.Reset(); planar = vel = Vector3.zero;
            if (s == Stance.Hiding) { hidingIn = id; hideSince = now; Flashlight = false; HidePlaces.Occupy(id, Side.Pick("danny", "zoe")); G.World?.Stir(pos); Ev.HideChanged?.Invoke(id); } else { poseId = id; pose.Begin(); G.Audio?.Sfx("foot_wood", pos, 0.6f); }
        }
        void LeaveStance(bool walkOut)
        {
            if (stance == Stance.Free) return; var was = stance; if (was == Stance.Climbing) { StepOff(0f, false); return; } bool cameOut = view == ViewMode.Third && was == Stance.Hiding; stance = Stance.Free; poseHeld = false; danny.SetHidden(false); if (cameOut) ApplyView(); enterT = 1f; Vector3 from = body.position;
            body.position = returnPos; body.rotation = Quaternion.Euler(0f, returnYaw, 0f); Physics.SyncTransforms(); cc.enabled = true; fallSpeed = 0f; airT = 0f; head.Reset(); if (lookTween.Active) lookTween.Active = false; if (walkOut) { Blend(was == Stance.Hiding && inside.State == HideModel.Phase.None ? 0.18f : 0.5f); if (view == ViewMode.Third && !cameOut) op.Cut(body.position, yaw, pitch); } if (cameOut) { pitch = Mathf.Clamp(pitch - OperatorBrain.DownTilt, -52f, 46f); op.Cut(body.position, yaw, pitch); }
            if (was == Stance.Hiding)
            {
                string id = hidingIn; hidingIn = null; SeenHiding = LeanOut = false; if (!outSaid) { G.Audio?.Sfx(leaf != null ? "cloth_move" : inside.Style.OutSound, from, 0.7f); Noise(inside.Style.OutNoise); } inside.End(); insideView.End(); Mute(0f); GameInput.ClearToggle(GameAction.Crouch); GameInput.ClearToggle(GameAction.Peek);
                if (HidePlaces.By(id) == Side.Pick("danny", "zoe")) HidePlaces.Free(id); if (leaf != null) { if (outSaid) leaf.Close(.6f); else { leaf.Open(.25f); leafShuts = true; leafT = .5f; } } Ev.HideChanged?.Invoke(null);
            }
            else { poseId = null; GameInput.ClearToggle(GameAction.Pose); }
        }
        /// <summary>At once, for the story. The player himself takes the time the place takes.</summary>
        public void LeaveHiding() { if (stance == Stance.Hiding) LeaveStance(true); }
        void ClimbOut()
        {
            if (outSaid) return; inside.Leave(); outSaid = true; SaySpot(inside.Style.OutSound, .7f, leaf == null); leaf?.Open(.35f); leafShuts = false; Noise(inside.Style.OutNoise); G.World?.Stir(body.position);
            // he crawled or shifted: out where he is now, not where he went in
            Vector3 moved = body.position - spotPos; if (moved.sqrMagnitude > .16f) { Vector3 f = Quaternion.Euler(0f, spotYaw, 0f) * Vector3.forward; returnPos = Standable(returnPos + moved, returnPos.y, body.position) ?? Standable(body.position + f * .8f, returnPos.y, body.position) ?? returnPos; }
            enterFrom = returnPos; returnYaw = yaw; bool stand = Fits(returnPos, StandHeight); enterEye = stand ? StandEye : CrouchEye; if (!stand) crouch01 = 1f;
        }
        /// <summary>The story leans him to the opening where something is to be seen through it. From his first own [Peek] on it is his again.</summary>
        public bool LeanOut { get; set; } bool Leans() { bool own = GameInput.Held(GameAction.Peek); if (own) LeanOut = false; return own || LeanOut; }
        bool leafShuts; float leafT;

        // ---- inside
        float hideSince, backlitT, ringT, muted; bool backlit; readonly HashSet<string> hinted = new(); Func<Vector2, float> freeWay;
        void TickHide(float dt)
        {
            if (leafShuts && leaf != null && (stance == Stance.Hiding ? inside.Depth > .6f : (leafT -= dt) <= 0f)) { leafShuts = false; leaf.Close(.35f); }
            if (stance != Stance.Hiding) return; bool can = locks.Count == 0 && !Dead && !Grabbed && taken == null && view != ViewMode.Webcam && !(G.UI != null && G.UI.PhoneOpen) && !(G.Game != null && G.Game.InMenu); var s = inside.Style;
            if (can && GameInput.Down(GameAction.Interact) && now - hideSince > .35f) ClimbOut();
            Vector2 m = can && film.State != FilmModel.Phase.Up ? GameInput.Move : Vector2.zero; Vector3 f = Quaternion.Euler(0f, spotYaw, 0f) * Vector3.forward, r = new(f.z, 0f, -f.x);
            // where walking moves him along, it goes where he looks
            if (s.Way != HideWay.Out) { Vector3 w = Quaternion.Euler(0f, yaw, 0f) * new Vector3(m.x, 0f, m.y); m = new Vector2(Vector3.Dot(w, r), Vector3.Dot(w, f)); }
            if (s.Outline > 0f && (backlitT -= dt) <= 0f && G.World != null) { backlitT = .4f; float behind = G.World.LightAt(spotPos + Vector3.up * 1.3f - f * .5f, false), front = G.World.LightAt(spotPos + Vector3.up * 1.3f + f * 1.3f, false); backlit = behind > .25f && behind > front * 1.6f; }
            var cue = inside.Tick(new HideInput { Turn = can ? lastDelta.magnitude / dt : 0f, MoveX = m.x, MoveY = m.y, Feet = can && GameInput.Down(GameAction.Crouch), Peek = can && Leans(), Gap = TouchOffers.Gap, Run = GameInput.Held(GameAction.Run), Breath = lungs.Holding, Gasp = lungs.Gasp, Light = torch.On, Backlit = backlit && s.Outline > 0f, Effort = breath.Effort }, dt, freeWay ??= FreeWay);
            enterT = inside.Depth; if ((cue & HideCue.Out) != 0) { LeaveStance(true); return; } if (inside.Leaves) ClimbOut();
            Vector2 mv = inside.Moved; body.position = spotPos + r * mv.x + f * mv.y; if (shifts && mv != Vector2.zero) HidePlaces.Move(hidingIn, body.position - hideAt.Pos); ringT -= dt; if (inside.Noise > 0f && (cue != HideCue.None || ringT <= 0f)) { ringT = .3f; Noise(inside.Noise); }
            if (cue != HideCue.None) Cue(cue); Mute(inside.Deaf); if (leaf != null && s.DeafPeek < s.Deaf && Mathf.Abs(inside.Peek - ajar) > .5f && !inside.Leaves) { ajar = Mathf.Round(inside.Peek); leaf.MoveTo(ajar * .12f, .4f); }
            if (inside.Peek > .9f || (cue & HideCue.Step) != 0 || can && s.FeetUp && GameInput.Down(GameAction.Crouch)) hinted.Add(s.Family);
        }
        float ajar;
        void Cue(HideCue c)
        {
            var s = inside.Style; bool gasp = lungs.Gasp; if ((c & HideCue.Rings) != 0) SaySpot(s.StirSound, .45f); if ((c & HideCue.FeetUp) != 0) SaySpot("cloth_move", .25f); if ((c & HideCue.FeetDown) != 0) { SaySpot("foot_shuffle", gasp ? .8f : .35f); fx.Rumble(.12f, .08f); }
            if ((c & HideCue.Stir) != 0) { SaySpot(s.StirSound, s.TurnNoise > .3f ? .9f : .45f); fx.Rumble(.1f + s.TurnNoise * .5f, .08f); } if ((c & HideCue.Step) != 0) { SaySpot(s.StirSound, .55f); fx.Rumble(.08f, .06f); Hop(); } if ((c & HideCue.Seat) != 0) { SaySpot("seat_flip", .9f); fx.Rumble(.25f, .1f); }
            if ((c & (HideCue.Stir | HideCue.Step | HideCue.Seat | HideCue.FeetDown)) != 0) G.World?.Stir(body.position);
        }
        /// <summary>Crawling along a row he comes to the next place of the same kind: from here on he is in that one.</summary>
        void Hop()
        {
            if (inside.Style.Way != HideWay.Crawl) return; foreach (var h in hides) if (h.Id != hidingIn && h.Anchor.Family == hideAt.Family && Mathf.Abs(h.Anchor.Pos.y - body.position.y) < 1f && Flat(h.Anchor.Pos - body.position) < .9f && HidePlaces.IsFree(h.Id) && !HidePlaces.Marked(h.Id))
            { HidePlaces.Free(hidingIn); hideAt = h.Anchor; hidingIn = h.Id; HidePlaces.Occupy(h.Id, Side.Pick("danny", "zoe")); Ev.HideChanged?.Invoke(h.Id); return; }
        }
        static float Flat(Vector3 v) => Mathf.Sqrt(v.x * v.x + v.z * v.z);
        GameObject shifts; static readonly RaycastHit[] way = new RaycastHit[8];
        /// <summary>How far he can go that way. The carton he sits in is not in its own way; what stands fast lets him go nowhere.</summary>
        float FreeWay(Vector2 dir)
        {
            if (inside.Style.Way == HideWay.Shift && !shifts) return 0f;
            Vector3 f = Quaternion.Euler(0f, spotYaw, 0f) * Vector3.forward, d = new Vector3(f.z, 0f, -f.x) * dir.x + f * dir.y; float up = Mathf.Clamp(spotEye * .6f, .28f, .9f); Vector3 o = body.position + Vector3.up * up; float free = .8f; int n = Physics.SphereCastNonAlloc(o, .2f, d, way, .8f, Phys.Solid, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) if (!shifts || !way[i].transform.IsChildOf(shifts.transform)) free = Mathf.Min(free, way[i].distance - .08f);
            if (shifts) free -= .25f; /* it is wider than he is */ return Physics.Raycast(o + d * .35f, Vector3.down, up + .4f, Phys.Solid, QueryTriggerInteraction.Ignore) ? free : 0f;
        }
        /// <summary>He hears less in there than out here. Only what changes is told: somebody else may turn the world down as well.</summary>
        void Mute(float amount) { if (Mathf.Abs(amount - muted) < .04f && !(amount == 0f && muted > 0f)) return; muted = amount; G.Audio?.Mute("hiding", amount, .25f); }
        void OnHideTouched(string id, HideHabit what) { if (id == null || id != hidingIn) return; insideView.Touch(what); if (what != HideHabit.Elsewhere) fx.Rumble(.22f, .25f); }
        /// <summary>Nothing for two seconds: what the place is like shows by itself. Then how to get out; later, once for every kind, what else one can do in it.</summary>
        string HideHint()
        {
            if (inside.State != HideModel.Phase.Inside) return null; float t = now - hideSince - inside.Style.Enter; if (t < 2f) return null; string f = inside.Style.Family; if (t < 6f || hinted.Contains(f)) return "ui_player_leave"; if (t > 12f) hinted.Add(f);
            string id = "ui_player_in_" + f; if (inside.CanLift) id += "_good"; else if (inside.Style.Way == HideWay.Shift && !shifts) id += "_still"; return G.Lines != null && G.Lines.Has(id) ? id : "ui_player_leave";
        }

        // ---- cover
        /// <summary>The counter or shelf he crouches behind, "pillar" for a pillar, or null.</summary>
        public string Cover { get; private set; } public bool SeenHiding { get; set; } float coverT, coverSince, stirT; Vector3 stirAt;
        void TickCover(float dt)
        {
            if ((stirT -= dt) <= 0f) { stirT = .25f; if (stance != Stance.Posing && (body.position - stirAt).sqrMagnitude > .01f) { stirAt = body.position; G.World?.Stir(stirAt); } }
            if ((coverT -= dt) > 0f) return; coverT = .2f; string was = Cover; Cover = stance == Stance.Free && crouch01 > .5f && G.Layout != null && !Dead ? CoverFinder.Near(body.position, was, G.Layout.Cover.Values, G.Layout.Columns) : null; if (Cover != was) { if (was == null) coverSince = now; if (stance == Stance.Free) SeenHiding = false; }
        }
        /// <summary>From there one sees some of him. In a hiding place that is what he gives away; crouching, what stands between; upright in the open always.</summary>
        public bool VisibleFrom(Vector3 eye)
        {
            if (stance == Stance.Hiding)
            {
                if (SeenHiding) return true; Vector3 at = body.position + Vector3.up * Mathf.Max(.3f, spotEye), f = Quaternion.Euler(0f, spotYaw, 0f) * Vector3.forward, to = eye - at; if (!inside.SeenBy(to.magnitude, Vector3.Dot(new Vector3(to.x, 0f, to.z).normalized, f))) return false;
                // what shows is at the opening: feet under a curtain, a hand through coats. Looked at from the inside out: the box, sheet or shelf he is in does not stand in its own way
                return Phys.Sight(inside.Style.Front ? body.position + f * .55f + Vector3.up * .3f : at, eye) || Phys.Sight(at, eye);
            }
            if (stance != Stance.Free || crouch01 < .5f) return true; Vector3 head = body.position + Vector3.up * (eyeHeight + .1f); if (torch.On && (eye - head).sqrMagnitude < 81f) return true;
            return Clear(eye, head) || Clear(eye, body.position + Vector3.up * .45f) || Cover != null && (eye - head).sqrMagnitude < 9f && Shadow(eye);
        }
        static bool Clear(Vector3 a, Vector3 b) => !Physics.Linecast(a, b, Phys.Solid, QueryTriggerInteraction.Ignore);
        /// <summary>A lamp on his side of the counter throws his shadow past it.</summary>
        bool Shadow(Vector3 eye) { if (G.World == null) return false; Vector3 away = body.position - eye; away.y = 0f; away = away.normalized; Vector3 me = body.position + Vector3.up; return G.World.LightAt(me + away * .8f, false) > .55f && G.World.LightAt(me - away * 1.6f, false) < .3f; }

        // ---- what he does when something comes near, for the habits
        readonly HideChance hideChance = new(); readonly FilmChance filmChance = new(); float senseT; bool threatNear, placeNear, wayOut; int chances;
        void OnBeat(string beat) { chances = 0; hideChance.Reset(); }
        void TickChances(float dt)
        {
            var mind = G.Run?.Mind; string beat = Beats.Short(G.Story?.CurrentBeat); if (mind == null || beat == "" || view != ViewMode.First || Dead) return;
            if ((senseT -= dt) <= 0f)
            {
                Films(mind, beat, .25f - senseT); senseT = .25f; Vector3 me = body.position, from = me; float near = HideChance.Threat; var e = G.Enemies; void Look(IActor a) { if (a == null || !a.Visible || a.Transform == null) return; float d = Vector3.Distance(a.Transform.position, me); if (d < near && Mathf.Abs(a.Transform.position.y - me.y) < 3f) { near = d; from = a.Transform.position; } }
                if (e != null && e.AnyoneHunting) { Look(e.Peeky); if (e.Mannequins != null) for (int i = 0; i < e.Mannequins.Count; i++) Look(e.Mannequins[i]); } threatNear = near < HideChance.Threat;
                placeNear = false; wayOut = false; if (threatNear) { if (canHide) foreach (var h in hides) if (Mathf.Abs(h.Anchor.Pos.y - me.y) < 1.2f && (h.Anchor.Pos - me).sqrMagnitude < HideChance.Place * HideChance.Place && HidePlaces.IsFree(h.Id) && !HidePlaces.Marked(h.Id)) { placeNear = true; break; } Vector3 away = me - from; away.y = 0f; for (int i = -2; i <= 2 && !wayOut; i++) wayOut = !Physics.Raycast(me + Vector3.up, Quaternion.Euler(0f, i * 40f, 0f) * away.normalized, 4f, Phys.Walls, QueryTriggerInteraction.Ignore); }
            }
            var read = hideChance.Tick(threatNear, placeNear, wayOut, stance == Stance.Hiding || Cover != null, running, mind.Reading ? 99f : 0f, dt); if (read == HideChance.Read.None) return;
            if (read == HideChance.Read.Stayed) mind.Note(Habit.HIDE, true, beat + ".hide_stay", .5f); else mind.Note(Habit.HIDE, read == HideChance.Read.For, beat + ".hide_" + ++chances);
        }
        void Films(Mind mind, string beat, float dt)
        {
            if (!canFilm || RefuseFilm) return; for (int i = 0; i < FilmSpots.All.Count; i++) { var s = FilmSpots.All[i]; if (!s.Alive || Filmed(s.Id)) continue; Vector3 p = s.Point, eye = cam.transform.position; bool see = mind.Reading && stance != Stance.Posing && (p - eye).sqrMagnitude < s.Range * s.Range && GazeAngle(p) < s.HalfAngle && FilmSpots.Shows(eye, p); if (filmChance.Tick(s.Id, see, beat, dt) is { } offered) mind.Note(Habit.SHOW, false, offered + ".film_" + s.Id); }
        }

        // ---- plinths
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
        void StepOn(Layout.Anchor a, bool keep)
        {
            if (Dead || Grabbed) return; Vector3 p = a.Pos; p.y = Phys.FloorY(p, 1.1f, 1.3f, p.y); Enter(Stance.Posing, a.Id, p, a.Yaw, StandEye); poseHeld = keep; if (keep || G.Game == null || Beats.Chapter(G.Story?.CurrentBeat) < 2) return;
            // the third one somebody has dusted for him
            int n = G.Game.Get("pose_uses", 0); if (PoseUses.Dusted(n)) G.Audio?.Sfx("dust_cloth", p, .3f); G.Game.Set("pose_uses", n + 1); G.Game.Set("plinth_dusted", PoseUses.Dusted(n + 1));
        }
        public void LeavePose() { if (stance == Stance.Posing) LeaveStance(true); }
        void TickPose(bool control, float dt)
        {
            if (stance == Stance.Free)
            {
                if (!control || !canPose || !grounded || film.State != FilmModel.Phase.Down) { nearPlinth = null; return; }
                nearPlinth = NearPlinth(); if (nearPlinth != null && GameInput.Down(GameAction.Pose)) { if (TwoHands || carried != null && held == null) Drop(); StepOn(nearPlinth, false); }
                return;
            }
            if (stance != Stance.Posing) return;
            bool can = locks.Count == 0 && !Dead && !Grabbed; Vector2 st = GameInput.LookStick;
            var tell = pose.Tick(can ? GameInput.MousePixels.magnitude : 0f, can ? st.magnitude : 0f, can ? GameInput.Move.magnitude : 0f, can && GameInput.Held(GameAction.HoldBreath), BreathCovered, G.Game != null ? G.Game.Difficulty : Difficulty.Creator, dt);
            if (tell == PoseModel.Tell.Move) { Ev.PoseTell?.Invoke("move"); G.Audio?.Sfx("cloth_move", body.position, 0.4f); } else if (tell == PoseModel.Tell.Breath) Ev.PoseTell?.Invoke("breath");
            if (pose.Gasping) GameInput.ClearToggle(GameAction.HoldBreath);
            // a raised hand: he does not want to be one of them. It ends the pose, and it is meant
            if (can && enterT >= 1f && pose.Seconds > 1f && GameInput.Down(GameAction.Interact) && Beats.Chapter(G.Story?.CurrentBeat) >= 2) { reachT = .6f; reachAt = cam.transform.position + cam.transform.forward * .6f; G.Run?.Night.Once(NightCounters.Refusals, NightCounters.AnyPose); Ev.PoseTell?.Invoke("move"); G.Audio?.Sfx("cloth_move", body.position, .5f); if (!poseHeld) { LeaveStance(true); return; } }
            if (!poseHeld && can && enterT >= 1f && !GameInput.Held(GameAction.Pose)) LeaveStance(true);
        }
        Layout.Anchor nearPlinth;
    }
}
