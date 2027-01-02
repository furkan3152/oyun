using UnityEngine;
using OneWatching.PlayerLogic;
namespace OneWatching
{
    public sealed partial class PlayerController
    {
        Vector3 vel, lastSafe, planar; float fallSpeed, crouch01, eyeHeight = StandEye, bodyYaw, noise, safeT, slideT, airT; bool running, grounded = true, crouchWanted; string surface = "tile"; string room;

        Vector3 pull; /** asked anew every frame: whoever forgets it lets go */ public void Pull(Vector3 metresPerSecond) { metresPerSecond.y = 0f; pull = Vector3.ClampMagnitude(metresPerSecond, 3f); }
        void TickMove(float dt)
        {
            if (stance == Stance.Climbing) { TickClimb(dt); return; }
            if (stance != Stance.Free) { planar = Vector3.zero; running = false; vel = Vector3.zero; crouch01 = Ease.To(crouch01, 0f, 0.08f, dt); eyeHeight = StandEye; stamina.Tick(false, Panic01, dt); return; }
            bool control = InControl, phone = G.UI != null && G.UI.PhoneOpen;
            Vector3 wish = Vector3.zero; bool wantRun = false, bot = BotMoves;
            if (control)
            {
                if (bot) { wish = botDir; wantRun = botRun; }
                else { Vector2 m = GameInput.Move; wish = Quaternion.Euler(0f, yaw, 0f) * new Vector3(m.x, 0f, m.y); wantRun = GameInput.Held(GameAction.Run) && G.Coop is not { HandInHand: true } && (view != ViewMode.First || m.y > 0.1f); }
                if (peekHeld > 0f && !bot) wish *= 0.35f; // leaning, not walking
            }
            bool twoHands = TwoHands, busy = film.State == FilmModel.Phase.Up || phone;
            bool wasRunning = running; running = canRun && !twoHands && !busy && wish.sqrMagnitude > 0.2f && crouch01 < 0.6f && stamina.Tick(wantRun, Panic01, dt);
            if (!(canRun && !twoHands && !busy && wish.sqrMagnitude > 0.2f && crouch01 < 0.6f)) stamina.Tick(false, Panic01, dt);

            // crouch, and the slide you get for crouching out of a run
            bool crouchNow = ForceCrouch || (control && GameInput.Held(GameAction.Crouch) && G.Coop is not { HandInHand: true }), pushes = wish.sqrMagnitude > 0.2f && grounded;
            // under a grille that hangs a metre up he ducks by himself, and comes up behind it
            bool low = duck.Tick(pushes, pushes && LowAhead(wish.normalized), duck.On && !HeadRoom(), dt);
            if (crouchNow && !crouchWanted && wasRunning && planar.magnitude > 3.8f && grounded) { slideT = 0.62f; G.Audio?.Sfx("foot_shuffle", body.position, 1f); Noise(0.35f); }
            crouchWanted = crouchNow; low |= crouchNow || slideT > 0f || (crouch01 > 0.1f && !HeadRoom());
            crouch01 = Mathf.MoveTowards(crouch01, low ? 1f : 0f, dt / 0.24f); float k = Ease.S(crouch01); eyeHeight = Mathf.Lerp(StandEye, CrouchEye, k);
            float h = Mathf.Lerp(StandHeight, CrouchHeight, k); if (Mathf.Abs(cc.height - h) > 0.001f) { cc.height = h; cc.center = Vector3.up * (h / 2f + 0.02f); }
            // The body is lifted by the height of a step before it moves on. Under a grille his head would hit it, and he would stand in front of a gap he fits through.
            float step = crouch01 > .3f && (!HeadRoom() || pushes && LowAhead(wish.normalized)) ? .04f : StepUp; if (cc.stepOffset != step) cc.stepOffset = step;

            float top = running ? RunSpeed : Mathf.Lerp(WalkSpeed, CrouchSpeed, k); if (twoHands) top *= 0.8f; if (busy) top *= 0.72f; if (stamina.Winded) top *= 0.88f;
            if (view == ViewMode.First && !bot && wish.sqrMagnitude > 0.01f && Vector3.Dot(wish.normalized, Quaternion.Euler(0f, yaw, 0f) * Vector3.forward) < -0.3f) top *= 0.82f;
            Vector3 want = wish * top;
            if (slideT > 0f) { slideT -= dt; planar = Vector3.MoveTowards(planar, planar.normalized * 2f, 5.2f * dt); if (planar.sqrMagnitude < 1f) slideT = 0f; }
            else
            {
                // A body, not a cursor: about a tenth of a second to get going, a little longer to stop from a run.
                float half = want.sqrMagnitude > planar.sqrMagnitude ? 0.055f : running || planar.magnitude > 3f ? 0.075f : 0.045f; planar = Ease.To(planar, want, grounded ? half : 0.4f, dt); if (want == Vector3.zero && planar.sqrMagnitude < 0.0025f) planar = Vector3.zero;
            }

            Vector3 before = body.position; bool wasGrounded = grounded;
            if (cc.enabled && !(G.Game != null && G.Game.InMenu)) // the floor of a scene is gone in the menu: nobody falls through the world behind it
            {
                // At eight times speed a frame can be a quarter second long. Small steps keep corners, stairs and doors honest.
                int n = Mathf.Clamp(Mathf.CeilToInt(Mathf.Max(dt / 0.04f, planar.magnitude * dt / 0.2f)), 1, 12); float s = dt / n;
                for (int i = 0; i < n; i++)
                {
                    fallSpeed = cc.isGrounded && fallSpeed > 0f ? 3.4f : Mathf.Min(fallSpeed + 14f * s, 18f);
                    cc.Move((planar + pull + Vector3.down * fallSpeed) * s); if (cc.isGrounded) { if (airT > 0.12f) Landed(fallSpeed); airT = 0f; } else airT += s;
                }
                grounded = cc.isGrounded || airT < 0.12f;
            } pull = Vector3.zero;
            Vector3 moved = body.position - before; float rise = moved.y; moved.y = 0f; vel = dt > 0f ? moved / dt : Vector3.zero; vel.y = rise / dt;
            if (wasGrounded && grounded && Mathf.Abs(rise) > 0.02f && Mathf.Abs(rise) < 0.45f) head.StepUp(rise);
            if (planar.magnitude > 0.5f && moved.magnitude < planar.magnitude * dt * 0.4f) planar = Ease.To(planar, moved / dt, 0.05f, dt); // pressing into a wall does not store speed

            float speed = moved.magnitude / dt;
            safeT += dt; if (safeT > 0.5f && cc.isGrounded) { safeT = 0f; lastSafe = body.position; }
            if (body.position.y < -14f) { Debug.LogWarning($"Player fell out of the world at {body.position}; back to {lastSafe}."); Teleport(lastSafe + Vector3.up * 0.1f, yaw); }
            if (held != null && heldKind.Leaks > 0f && trail.Tick(body.position, heldKind.Leaks, cc.isGrounded)) { FuelTrail.Show(trail.Drops); G.Audio?.Sfx("fuel_drip", body.position, 0.18f); }
            string r = Room(body.position); if (r != room) { room = r; if (r != null) Ev.RoomEntered?.Invoke(r); }

            // body heading: with the view in first person, with the feet in third
            if (view == ViewMode.First) bodyYaw = yaw; else if (speed > 0.25f) bodyYaw = Ease.Angle(bodyYaw, Ease.YawPitch(moved).x, 0.075f, dt);
            // While the story holds him it may turn him itself (a stroll, the scooter's lean): follow, do not fight.
            if (locks.Count > 0 && view != ViewMode.First) bodyYaw = body.eulerAngles.y; else body.rotation = Quaternion.Euler(0f, bodyYaw, 0f);
        }
        /// <summary>Steps and body follow the way he really went, whoever moved him.</summary>
        void TickBody(float dt)
        {
            Vector3 d = body.position - bodyWas; bodyWas = body.position; d.y = 0f; float dist = d.magnitude; if (dist > 2.5f || dist > 14f * dt + 0.3f) { d = Vector3.zero; dist = 0f; } float speed = dist / dt; bool free = stance == Stance.Free;
            if (danny.Scripted && InControl && free && planar.magnitude > 0.6f) danny.Stop(0.2f); // he walks off, whatever he was doing
            if (free && !danny.Scripted) { int n = gait.Tick(dist, speed, RunSpeed, (grounded || !InControl) && slideT <= 0f, dt); for (int i = 0; i < Mathf.Min(n, 2); i++) Footstep(); } else gait.Tick(0f, 0f, RunSpeed, true, dt);
            if (free && planar == Vector3.zero && speed > 0.1f) vel = new Vector3(d.x / dt, vel.y, d.z / dt);
            Quaternion inv = Quaternion.Inverse(body.rotation); Vector3 dir = dist > 0.0005f ? inv * (d / dist) : Vector3.forward; walkDir = Ease.To(walkDir, dir, 0.05f, dt); if (walkDir.sqrMagnitude < 0.05f) walkDir = dir; dir = walkDir; dir.y = 0f;
            walkShown = Ease.To(walkShown, speed, 0.05f, dt); float turn = Mathf.DeltaAngle(yawWas, bodyYaw) / dt; yawWas = bodyYaw; Vector2 look = new(Mathf.DeltaAngle(bodyYaw, yaw), pitch);
            if (danny.WantsCamera) { look = Ease.YawPitch(cam.transform.position - (body.position + Vector3.up * 1.55f)); look.x = Mathf.DeltaAngle(bodyYaw, look.x); } else if (view != ViewMode.First && (idleLook > 6f || locks.Count > 0)) look = Vector2.zero;
            danny.Speaking = saying != null; danny.Lens = view == ViewMode.Webcam || danny.WantsCamera ? cam.transform.position : null; danny.Tick(new BodyInput { Phase = gait.Phase, Amount = gait.Amount, Speed = walkShown, Crouch = crouch01, Turn = turn, Volume = breath.Volume, Effort = breath.Effort, Panic = Panic01, LookYaw = look.x, LookPitch = look.y, Dir = dir.normalized, Torch = torch.On && !battery.Reserve, CarryOne = carried != null && !carryTwoHands, CarryTwo = TwoHands, Posing = stance == Stance.Posing, Dead = Dead }, dt);
        }
        Vector3 bodyWas, walkDir = Vector3.forward; float walkShown, yawWas; string saying;
        void OnLine(string id, float seconds) { saying = G.Lines != null && G.Lines.Has(id) && G.Lines.Get(id).Who == "danny" ? id : null; } void OnLineEnd(string id) { if (id == saying) saying = null; }
        static string Room(Vector3 p) => G.World != null ? G.World.RoomAt(p + Vector3.up * 0.3f) : G.Layout?.RoomAt(p + Vector3.up * 0.3f);
        bool HeadRoom() => !Physics.CheckCapsule(body.position + Vector3.up * (CrouchHeight + 0.05f), body.position + Vector3.up * (StandHeight - BodyRadius + 0.05f), BodyRadius * 0.92f, Phys.Solid, QueryTriggerInteraction.Ignore);
        public bool ForceCrouch { get; set; }

        void Landed(float speed)
        {
            if (speed < 5.4f) return; head.Land(speed); Surface(); G.Audio?.Sfx("foot_land", body.position, Mathf.InverseLerp(5f, 11f, speed) * 0.7f + 0.3f); Noise(Mathf.Clamp01(speed / 12f)); if (speed > 9f) fx.Rumble(0.6f, 0.25f);
        }
        void Surface()
        {
            surface = null;
            if (Physics.Raycast(body.position + Vector3.up * 0.3f, Vector3.down, out var h, 0.9f, Phys.Solid, QueryTriggerInteraction.Ignore))
            { var m = h.collider.sharedMaterial; if (m != null && m.name.StartsWith("surf_", System.StringComparison.Ordinal)) surface = SurfaceName(m); else if (h.collider.gameObject.layer == Phys.World && IsGlass(h.collider)) surface = "glass"; }
            if (surface == null && G.Layout != null && G.Layout.Areas.Count > 0) surface = Surfaces.OfArea(G.Layout.AreaAt(body.position + Vector3.up * 0.3f)?.Floor);
            if (surface == null) surface = Surfaces.Of(room != null && G.Layout != null && G.Layout.Rooms.TryGetValue(room, out var r) ? r.Style : null);
        }
        // Names come out of the engine as new strings; asked once per object.
        readonly System.Collections.Generic.Dictionary<Object, string> surfNames = new(); readonly System.Collections.Generic.Dictionary<Object, bool> glass = new();
        string SurfaceName(PhysicsMaterial m) { if (!surfNames.TryGetValue(m, out var s)) { s = m.name.Substring(5); int cut = s.IndexOf(' '); if (cut > 0) s = s.Substring(0, cut); surfNames[m] = s; } return s; }
        bool IsGlass(Collider c) { if (!glass.TryGetValue(c, out var g)) glass[c] = g = c.name.IndexOf("glass", System.StringComparison.OrdinalIgnoreCase) >= 0; return g; }

        void Footstep()
        {
            Surface(); string sfx = Surfaces.Clip(surface, running);
            float loud = Surfaces.Step(surface, crouch01 > 0.5f, running); float side = gait.Phase < 0.5f ? -0.1f : 0.1f;
            G.Audio?.Sfx(sfx, body.position + body.right * side, crouch01 > 0.5f ? 0.25f : running ? 1f : 0.6f, running ? 1.04f : 1f); if (running && rattles != null) { G.Audio?.Sfx(rattles.RattleSound, body.position + Vector3.up, 0.5f); loud = Mathf.Max(loud, rattles.Rattle); } Noise(loud); fx.Rumble(running ? 0.06f : 0f, 0.05f);
        }
        void Noise(float loud) { noise = Mathf.Max(noise, loud); if (loud <= 0.02f) return; if (G.Enemies != null) G.Enemies.MakeNoise(body.position, loud); else Ev.Noise?.Invoke(body.position, loud, "player"); }

        public void Teleport(Vector3 pos, float newYaw)
        {
            LeaveStance(false); bool on = cc.enabled; cc.enabled = false; body.SetPositionAndRotation(pos, Quaternion.Euler(0f, newYaw, 0f)); Physics.SyncTransforms(); cc.enabled = on;
            duck.Reset(); yaw = bodyYaw = yawWas = newYaw; bodyWas = pos; pitch = 0f; planar = vel = Vector3.zero; fallSpeed = airT = 0f; lastSafe = pos; slideT = 0f; op.Cut(pos, yaw, 0f); head.Reset(); gait.Reset(); lookTween.Active = false; blendT = 1f; torch.Snap(); room = null; soft.Cancel();
        }
        float Panic01 => G.Game != null ? Mathf.Clamp01(G.Game.Panic / 100f) : 0f;
    }
}
