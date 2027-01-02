using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
namespace OneWatching
{
    /// <summary>Plays the game unattended (-autoplay). Follows Ev.BotGoal, logs "BEAT id t=seconds" and quits: 0 on an ending, 2 when nothing moves for 180 game seconds, 3 on an exception.
    /// -shotdir writes a picture per beat, -until id stops with 0 when that beat starts, -until menu when the story has run out and the menu is back, -continue plays on after an ending is reached.
    /// -habit runs,hides,... says how clumsy he is (BotHabits). -walk first,settings,pages,story,... begins in the menu and opens it page by page (UIService.Walk).
    /// -plan morning|redlight|hand|viral|eight behaves for one of the five endings, and any other ending is exit 2. -die, or -die "3,7", gets caught once in every way of the building, or in these; what is still missing at the end is exit 2 too.</summary>
    [ServiceProvider(1000), DefaultExecutionOrder(900)]
    public sealed partial class AutoplayBot : MonoBehaviour
    {
        const float ReachForUse = 1.35f, NoteTime = 6f;
        readonly StallClock stall = new(); readonly List<Vector3> corners = new(); PathFollower path; BotGoal goal; bool has; float goalAge, planAt, pulse, t; string beat, shotDir, held; int shots, deaths, errors; bool quitting, answers, trace; float traceAt; BotPlan plan; BotDeaths die; readonly BotWait wait = new();
        readonly Queue<(string name, float at)> pending = new(); /** -shotevery n: a picture every n seconds as well. -sparse: nothing is drawn but the pictures that are kept, for machines without a graphics card */ float every, nextShot; bool sparse; int drawTo;

        void Awake()
        {
            if (!GameState.Args.Autoplay) { enabled = false; Destroy(gameObject); return; }
            path = new PathFollower((int)GameState.Args.Num("seed", 1)); shotDir = GameState.Args.Str("shotdir"); if (shotDir != null) { Directory.CreateDirectory(shotDir); Debug.developerConsoleEnabled = false; }
            Application.runInBackground = true; Application.logMessageReceived += OnLog;
            Ev.BotGoal += OnGoal; Ev.BeatStarted += OnBeat; Ev.EndingReached += OnEnding; Ev.PlayerDied += OnDeath; Ev.PlayerRevived += Release; Ev.MenuEntered += OnMenu;
            Listen(true); every = GameState.Args.Num("shotevery", 0f); sparse = shotDir != null && GameState.Args.Has("sparse"); answers = GameState.Args.Has("answer"); if (GameState.Args.Has("habit")) habits = new BotHabits(GameState.Args.Str("habit"), (int)GameState.Args.Num("seed", 1)); BecomesFirst(); trace = GameState.Args.Has("trace"); plan = BotPlan.Of(GameState.Args.Str("plan")); if (plan != null) { answers |= plan.Answers; Debug.Log($"PLAN {plan.Name}, wanted {plan.Ending}"); }
        }
        // Everything that counts as progress. Named, so that a bot that is gone lets go of the events: its goal and its fingers must not touch the next run.
        void Listen(bool on)
        {
            if (on) { Ev.LineStarted += OnSpeech; Ev.LineFinished += OnLine; Ev.Interacted += OnUse; Ev.ItemChanged += OnItem; Ev.MinigameFinished += OnGame; Ev.FilmSpotDone += OnFilm; Ev.ObjectiveDone += OnDone; Ev.PanelChanged += OnPanel; Ev.ThingChanged += OnThing; Ev.SwitchChanged += OnSwitch; Ev.Answered += OnAnswer; Ev.ShutterTurned += OnTurn; }
            else { Ev.LineStarted -= OnSpeech; Ev.LineFinished -= OnLine; Ev.Interacted -= OnUse; Ev.ItemChanged -= OnItem; Ev.MinigameFinished -= OnGame; Ev.FilmSpotDone -= OnFilm; Ev.ObjectiveDone -= OnDone; Ev.PanelChanged -= OnPanel; Ev.ThingChanged -= OnThing; Ev.SwitchChanged -= OnSwitch; Ev.Answered -= OnAnswer; Ev.ShutterTurned -= OnTurn; }
        }
        void OnSpeech(string id, float seconds) { wait.Speaks(seconds); FirstSpeech(id, seconds); }
        void OnLine(string id) => stall.Progress("line " + id); void OnItem(string id, int n) => stall.Progress($"item {id} {n}"); void OnGame(MinigameKind k, MinigameResult r) => stall.Progress($"minigame {k} {t:0}"); void OnDone(string id) => stall.Progress("done " + id); void OnPanel(string id, bool on, string by) => stall.Progress($"panel {id} {on}"); void OnThing(string id, string what) => stall.Progress($"thing {id} {what}");
        void OnSwitch(string id, bool on, string by) => stall.Progress($"switch {id} {on}"); void OnAnswer(string id) => stall.Progress("answer " + id); void OnTurn(string id, float turns) => stall.Progress($"turns {(int)turns / 5}"); void OnUse(string id) { if (errand != null && errandId == id) used = true; stall.Progress("use " + id); if (has && goal.Id == id && goal.Kind is not ("hold" or "hide")) Finish(); /* a hand that has to stay there has only begun, and who has got into a locker is not done hiding */ } void OnFilm(string id) { stall.Progress("film " + id); if (has && goal.Kind == "film") Finish(); }
        void Start() { if (GameState.Args.Has("mute")) AudioListener.volume = 0; }
        void OnDestroy() { if (path == null) return; NoLongerFirst(); GameInput.VirtualReset(); Listen(false); Application.logMessageReceived -= OnLog; Ev.BotGoal -= OnGoal; Ev.BeatStarted -= OnBeat; Ev.EndingReached -= OnEnding; Ev.PlayerDied -= OnDeath; Ev.PlayerRevived -= Release; Ev.MenuEntered -= OnMenu; }

        void OnLog(string text, string stack, LogType type)
        {
            if (type == LogType.Error || type == LogType.Assert) errors++;
            if (type == LogType.Exception) Quit(3, "exception in " + beat + ": " + text);
        }
        void Spent() { if (beat != null) { Debug.Log(wait.Tell(beat)); TellFirst(beat); } wait.Clear(); }
        void OnBeat(string id)
        {
            Spent(); beat = id; Finish(); inBeat = 0f; places.Clear(); looked.Clear(); NewScene(); owed = null; stall.Fresh(); if (id != begun) { begun = id; again = 0; } else if (++again > 20 && GameState.Args.Str("walk")?.Contains("mash") != true) { Quit(2, $"begins again and again ({deaths} deaths) in " + Facts()); return; } Debug.Log(FormattableString.Invariant($"BEAT {id} t={t:0.0}"));
            if (shotDir != null) { pending.Enqueue((id, t + 0.5f)); pending.Enqueue((id + "_b", t + 6f)); }
            if (GameState.Args.Str("until") is string u && Beats.Short(u) == Beats.Short(id)) Quit(0, "reached " + id);
        }
        /// <summary>The story gave the player back to the menu: the end of what is written, or something broke. Only the first is a success, and only if it was asked for.</summary>
        void OnMenu() { if (string.IsNullOrEmpty(beat) || endAt > 0 || gone > 0 || quitting || reached_ == null && GameState.Args.Has("continue") || GameState.Args.Has("walk")) return; /* with -continue he plays on after an ending, but behind the credits there is only the menu: that is the end and no standstill */ bool asked = string.Equals(GameState.Args.Str("until"), "menu", StringComparison.OrdinalIgnoreCase) || reached_ != null && GameState.Args.Str("until") == null; Quit(asked ? 0 : 2, "back in the menu after " + beat); }
        void OnEnding(string id) { Debug.Log($"ENDING {id} t={t:0.0} deaths={deaths} errors={errors}"); if (shotDir != null) pending.Enqueue((id + "_end", t)); reached_ = id; if (!GameState.Args.Has("continue") && !GameState.Args.Has("walk")) endAt = t + 3f; } bool noWay, breath; float lightAt, endAt = -1, asked, reading, grip; string reached_, begun; int again;
        /// <summary>The night is over. Was it the one that was asked for?</summary>
        void Judge()
        {
            if (plan != null && (plan.ForTwo ? plan.Ending != reached_ : Endings.Index(plan.Ending) != Endings.Index(reached_))) { Quit(2, $"plan {plan.Name} led to {reached_}, not to {plan.Ending} ({Night()})"); return; }
            if (die is { Open: true }) { Quit(2, "deaths nobody has seen: " + string.Join(", ", die.Missing)); return; } Quit(0, "ending " + reached_);
        }
        static string Night() => G.Run?.Night is { } n ? $"answers {n.Count(NightCounters.Answers)}, clips {n.Count(NightCounters.Clips)}, refusals {n.Count(NightCounters.Refusals)}, returns {n.Count(NightCounters.Returns)}, doll {G.Game?.Get("doll_in_bag", false)}, text '{G.Game?.Get("night_text", "")}', hand {G.Game?.Get("hand_taken", false)}, plinth {G.Game?.Get("plinth_seconds", 0)}" : "no night";
        void OnDeath(string cause)
        {
            deaths++; string scene = G.Player?.Transform ? DeathPlan.Of(G.Layout, G.World?.RoomAt(G.Player.Transform.position), beat) : null; Finish(); if (side != null) tried[side] = tried.TryGetValue(side, out var n) ? n + 1 : 1; side = null; die?.Seen(scene); owed = null; inBeat = 0f; FirstDeath();
            Debug.Log($"DEATH {cause} scene={scene ?? "-"}{(fell ? " (nobody came)" : "")} beat={beat} n={deaths} t={t:0.0}{(die != null ? " missing=" + string.Join(",", die.Missing) : "")}{Taker()}"); fell = false;
        }
        void OnGoal(BotGoal g)
        {
            if (has && g.Kind == goal.Kind && g.Id == goal.Id) { goal = g; return; }
            bool again = !told.Add(beat + g.Kind + g.Id); Finish(); goal = g; has = true; goalAge = 0; planAt = 0; if (habits != null) hesitate = again ? -1f : habits.Between(3f, 14f); FirstGoal(g); stall.Progress($"goal {beat} {g.Kind} {g.Id}");
        }
        void Finish() { has = false; path?.Clear(); Release(); }
        void Release() { if (held != null) { Press(held, false); held = null; } GameInput.VirtualMove(Vector2.zero); G.Player?.BotMove(Vector3.zero, false); }
        void Hold(string action) { if (held == action) return; Release(); held = action; Press(action, true); }
        static void Press(string action, bool down) { if (G.Player != null) G.Player.BotPress(action, down); else GameInput.VirtualPress(action, down); }
        /// <summary>Short presses, two per second.</summary>
        void Tap(string action) { pulse -= Time.deltaTime; if (pulse > 0) return; pulse = 0.5f; Press(action, true); Press(action, false); }

        void Update()
        {
            if (quitting || Pauses()) return; float dt = Time.deltaTime; t += dt; bool rests = Rests(G.Player, dt); if (!rests) GameInput.ResetIdle();
            if (beat != null) wait.Tick(dt, t, G.Game is { Busy: true } || G.Story is { InCutscene: true } || G.Player is { Dead: true } || G.Player is { CameraTaken: true }, G.Minigames is { Active: true } || side != null || owed != null || has && goal.Kind is not ("wait" or "skip"));
            if (shotDir != null && every > 0f && beat != null && t >= nextShot) { nextShot = t + every; pending.Enqueue((beat + "_at" + (int)t, t + .4f)); }
            bool due = pending.Count > 0 && t >= pending.Peek().at - .35f; if (due) drawTo = Time.frameCount + 3; if (sparse) UnityEngine.Rendering.OnDemandRendering.renderFrameInterval = due || Time.frameCount < drawTo ? 1 : 1000;
            if (pending.Count > 0 && t >= pending.Peek().at) Shot(pending.Dequeue().name);
            if (endAt > 0 && t >= endAt) { Judge(); return; }
            scene += dt; if (GoesHome(dt)) return; if (stall.Tick(dt)) { Quit(2, "stalled in " + Facts()); return; }
            if (G.Coop?.State?.Job is { } job && (job.Step != jobStep || job.Id != jobId)) stall.Progress($"job {jobId = job.Id} {jobStep = job.Step}");
            if (trace && t >= traceAt) { traceAt = t + 2f; Debug.Log(FormattableString.Invariant($"TRACE t={t:0.0} dt={dt:0.00} quiet={stall.Quiet:0} ") + Facts()); }
            if (t >= lookAt) { lookAt = t + 1f; CheckReach(); }
            if (rests) return; Fumbling(); if (IsCaught(G.Player)) return; if (breath && !(has && goal.Kind == "pose")) { breath = false; Press("HoldBreath", false); } // off the plinth he breathes again
            Slows(dt); if (G.Minigames != null && G.Minigames.Active) { LooksBack(dt); G.Minigames.AutoSolve(); return; }
            // -answer: he answers his mother whenever she asks. Without it he never does
            if (answers && G.UI?.Answering != null && G.Player is { Dead: false } && !(has && goal.Kind is "interact" or "hold" or "hide" or "pose")) { Asked(G.Player, dt); return; } asked = 0f;
            var p = G.Player; if (p == null || (G.Game != null && G.Game.Busy) || p.Dead) return;
            if (die == null && GameState.Args.Has("die") && G.Layout is { Deaths: { Count: > 0 } } mall) die = new BotDeaths(GameState.Args.Str("die"), mall.Deaths.ConvertAll(d => d.Id));
            Lights(p); if (Dies(p, dt) || Unfolds(p, dt) || Aside(p, dt) || BeginsAnew(p, dt) || Errand(p, dt) || Stubborn(p, dt) || !has || OnEight(p)) return;
            if ((goal.Target == default || goal.Travels) && goal.Kind is "interact" or "hold") foreach (var i in Interactables.All) if (i.Id == goal.Id) { goal.Target = i.Focus; break; } // a scene may name a thing without its place
            goalAge += dt; if (Hesitates(p, dt)) return; if (G.UI != null && G.UI.PhoneOpen && goal.Kind != "phone") G.UI.ClosePhone();
            // a paper he holds before his eyes: he reads it, then he puts it away
            if (GameInput.Suspended && BotRules.LeavesHiding(goal.Kind)) { Release(); if ((reading += dt) > PageTime(NoteTime)) { reading = 0f; PageGone(); G.UI?.BotChoose(0); } return; } reading = 0f; PageGone(); Duck(p);
            if (p.HidingIn != null && BotRules.LeavesHiding(goal.Kind)) { if (ComesOut()) { if (held != null) Release(); Tap("Interact"); } return; } // the story goes on somewhere else, so he comes out, as anybody would
            // the card of fuses hangs in the open board right before his eyes: he takes it along, or two televisions stay dark for minutes later in the night
            if (goal.Kind is "wait" or "answer" or "goto" && p.InFocus?.Id == "fuse_card" && p.HidingIn == null && G.Game is { } bag && bag.ItemCount("fuse") == 0 && !bag.Get("fuse_card_taken", false)) { if (held != null) Release(); Tap("Interact"); return; }
            switch (goal.Kind)
            {
                case "goto": case "lead": if (Walk(p, goal.Radius > 0 ? goal.Radius * 0.7f : 0.6f, goal.Kind == "lead")) Release(); break;
                case "interact": Use(p, ReachForUse); break;
                // a hand that stays where it is: starter, UP, the can over the filler, a call
                case "hold": if (goal.Target == default || Walk(p, ReachForUse, false) || goalAge % 60f > 40f && !Gets(p)) { if (goal.Target != default) { p.BotMove(Vector3.zero, false); Face(p); } if (goal.Keeps) { if (held == "Interact") held = null; } else if (held != "Interact" && goalAge < 1.5f && goal.Id != null && p.InFocus?.Id != goal.Id) { } /* he looks at it first: a key that is down before the prompt is there grips nothing */ else if (BotRules.Presses(goalAge)) { grip = held == "Interact" ? grip + dt : 0f; Hold("Interact"); if (grip > .5f && Hunter(p) is { } back) p.AimAt(back); /* the hand stays, the head turns */ } else if (held == "Interact") Release(); } break;
                case "answer": if (Silent) { if (held == "Interact") Release(); if (Hunter(p) is { } comes) p.AimAt(comes); } else Asked(p, dt); break;
                case "write": Release(); break; // the text writes itself
                case "hide": if (p.HidingIn != null) { Release(); if (goalAge > 1) Hold("HoldBreath"); } else Use(p, goalAge > 3f && p.InFocus == null ? .45f /* an edge covers it from here: one step nearer, as anybody would */ : ReachForUse); break;
                case "pose": if (!p.IsPosing && !Walk(p, 0.5f, false)) break; if (first != null && p.IsPosing) { Hold("Pose"); breath = Breathes(p); Press("HoldBreath", breath); break; } if (!p.IsPosing) Face(p); /* he stands on the thing he would turn to */ Hold("Pose"); breath = p.IsPosing && p.PoseSeconds > 1f && !p.BreathCovered; Press("HoldBreath", breath); break;
                case "film": if (goal.Target != default) { if (!Walk(p, Mathf.Max(goal.Radius, 5f), false)) break; Face(p); } if (!p.IsFilming) Tap("Film"); break;
                case "choose": Release(); if (goalAge > ChooseTime()) { G.UI?.BotChoose(int.TryParse(goal.Id, out int i) ? i : 0); goalAge = 0; } break;
                case "phone": Release(); if (G.UI != null && !G.UI.PhoneOpen && goalAge > 0.5f) G.UI.OpenPhone(Enum.TryParse(goal.Id, true, out PhonePage page) ? page : PhonePage.Home); break;
                case "look" when habits is { Errands: true } && goal.Target != default && (goal.Target - p.EyePos).magnitude > 12f: Walk(p, 4f, false); break; // he has gone somewhere else in the meantime
                case "look_away": var away = p.EyePos * 2 - goal.Target; away.y = p.EyePos.y - 0.6f; p.AimAt(away); break;
                case "breathe": if (goalAge % 4f < 2f) Hold("Breathe"); else Release(); break;
                case "crouch": Hold("Crouch"); Walk(p, 0.5f, false); break;
                case "press": if (goal.Id == "HoldBreath" && plan is { StandsStill: true } && Beats.Short(beat) == "c4.90") Release(); else Tap(goal.Id); break; // an action by name
                case "skip": Hold("Skip"); break;
                case "minigame": Release(); if (goal.Target != default && (goal.Target - p.Transform.position).magnitude > 2.5f) Walk(p, 1.4f, false); break;
                default: Release(); if (goal.Target != default) Face(p); else if (goal.Kind == "wait" && Hunter(p) is { } near) p.AimAt(near); break; // wait
            }
        }
        /// <summary>Everything that can keep the bot, and a player, from going on: written into the reason of a stall, and every two seconds with -trace.</summary>
        string Facts()
        {
            var p = G.Player; var b = new System.Text.StringBuilder(beat).Append(", goal ").Append(has ? goal.Kind + " " + goal.Id : "none"); if (side != null) b.Append(", aside ").Append(side); if (G.UI?.Answering is { } asks) b.Append(", asks ").Append(asks); if (owed != null) b.Append(", careless for death ").Append(owed); if (has && goal.Target != default) b.Append(' ').Append(goal.Target.ToString("F1")); b.Append(", player ");
            if (p == null || !p.Transform) b.Append('-'); else { b.Append(p.Transform.position.ToString("F1")).Append(" room ").Append(G.World?.RoomAt(p.Transform.position)); if (p.IsCrouching) b.Append(GameInput.Held(GameAction.Crouch) ? " crouched by key" : " crouched"); if (ducks) b.Append(" ducks"); if (p.Locked) b.Append(" locked"); if (p.Dead) b.Append(" dead"); if (p.CameraTaken) b.Append(" camera taken"); if (p.HidingIn != null) b.Append(" hiding in ").Append(p.HidingIn); if (p.IsPosing) b.Append(" posing"); if (GameInput.Held(GameAction.HoldBreath)) b.Append(" breath held"); if (p.Held != null) b.Append(" holds ").Append(p.Held); b.Append(' ').Append(p.View); if (p.InFocus != null) b.Append(" at ").Append(p.InFocus.Id); if (p.InFocus is IDoor leaf) b.Append(FormattableString.Invariant($" {leaf.Openness:0.00}{(leaf.Locked ? " locked" : "")}{(leaf.Passable ? "" : " shut")} ")); if (path.Unstuck > 0) b.Append(Bumps(p.Transform.position, path.Next(goal.Target))); }
            if (trace && G.Enemies?.Peeky is { State: not PeekyState.Dormant } he && he.Transform) b.Append(FormattableString.Invariant($", he {he.Transform.position:F1} {he.State} room {G.World?.RoomAt(he.Transform.position)}"));
            if (G.Game != null) { if (G.Game.Busy) b.Append(", busy"); if (G.Game.Paused) b.Append(", paused"); }
            if (G.Coop is { State: { } two } o) { b.Append(FormattableString.Invariant($", coop {o.Link}{(o.Solo ? " solo" : "")} step {two.Beat} {two.Step}")); if (trace) b.Append(" (").Append(two.Facts()).Append(" )"); if (o.Caught) b.Append(" caught"); if (o.PartnerCaught) b.Append(" friend caught"); if (o.Hauling) b.Append(" hauls"); var him = o.PartnerInfo; if (o.PartnerConnected) b.Append($", friend {him.Position:F1}{(him.Haul ? " hauls" : "")}{(him.Absent ? " absent" : "")}{(him.Away ? " away" : "")}{(him.Dead ? " dead" : "")}{(string.IsNullOrEmpty(him.HidingIn) ? "" : " in " + him.HidingIn)}"); if (two.Job is { } job) b.Append(FormattableString.Invariant($", job {job.Id} {job.Work:0.00}/{job.Steps} waited {job.Waited:0}{(job.Helper ? " helper" : "")}")); } if (G.Story != null && G.Story.InCutscene) b.Append(", cutscene"); if (G.UI != null && G.UI.PhoneOpen) b.Append(", phone open"); if (G.Minigames != null && G.Minigames.Active) b.Append(", minigame"); if (GameInput.Suspended) b.Append(", input suspended");
            if (noWay && has && goal.Target != default && p?.Transform) b.Append(Gap(p.Transform.position, goal.Target)); b.Append(", since ").Append(stall.Last); if (p != null && has) { IInteractable aim = null; foreach (var i in Interactables.All) if (i.Id == goal.Id) aim = i; b.Append(", before him ").Append(p.InFocus?.Id ?? "nothing"); if (goal.Kind is "interact" or "hold") b.Append(aim == null ? " (what he wants is not there)" : FormattableString.Invariant($" (what he wants is {(aim.Enabled ? "on" : "off")} at {aim.Focus:0.0}, carries {(p.Carried ? p.Carried.name : "nothing")}, {p.GazeAngle(aim.Focus):0} degrees off, eyes {p.EyePos:0.0}{(p.IsFilming ? ", films" : "")}{(G.UI is { PhoneOpen: true } ? ", phone open" : "")}{(GameInput.Suspended ? ", a page is open" : "")}{(p.View == ViewMode.First ? "" : ", view " + p.View)}{Before(p.Transform.position + Vector3.up * 1.25f, aim.Focus)})")); } return b.Append($", interact {(GameInput.RawHeld(GameAction.Interact) ? "down" : "up")}{(GameInput.HeldRaw(GameAction.Interact) ? " by a real key" : "")}, pointer {(GameInput.Pointer is { } at ? at.ToString("F0") : "none")}, path {path.Next(goal.Target).ToString("F1")} stuck {path.Unstuck}").ToString();
        }
        /// <summary>What stands between his hand and the thing, everything of it: the layer says whether it counts as a wall.</summary>
        static string Before(Vector3 from, Vector3 to) { var b = new System.Text.StringBuilder(); foreach (var h in Physics.RaycastAll(from, (to - from).normalized, (to - from).magnitude, ~0, QueryTriggerInteraction.Ignore)) if (h.collider is not CharacterController) b.Append(FormattableString.Invariant($", behind {h.collider.name} of {(h.collider.transform.parent ? h.collider.transform.parent.name : "-")} ({LayerMask.LayerToName(h.collider.gameObject.layer)}, {h.distance:0.0} m)")); return b.ToString(); }
        /// <summary>There is no way for his feet: where the floor ends that he can get to.</summary>
        static string Gap(Vector3 from, Vector3 to)
        {
            bool a = UnityEngine.AI.NavMesh.SamplePosition(from, out var f, 1.4f, -1), b = UnityEngine.AI.NavMesh.SamplePosition(to, out var g, 1.4f, -1); if (!a || !b) return ", no way:" + (a ? "" : " he stands on no floor") + (b ? "" : " no floor there"); var way = new UnityEngine.AI.NavMeshPath(); UnityEngine.AI.NavMesh.CalculatePath(f.position, g.position, -1, way); var c = way.corners; string shut = ""; if (G.World?.Doors is { } doors) foreach (var d in doors) { if ((d.Position - from).magnitude > 40f || Mathf.Abs(d.Position.y - from.y) > 2f || G.Layout == null || !G.Layout.Doors.TryGetValue(d.Id, out var def)) continue; bool through = Through(d.Position, def.AlongX ? Vector3.forward : Vector3.right, out string there); if (!d.Passable || !through) shut += $" {d.Id} {d.Openness:0.00}{(d.Locked ? " locked" : "")}{(d.Passable ? " BLOCKED by" + there : "")}"; } return $", shut:{shut}, no way: {way.status}, {(c.Length > 0 ? "ends at " + c[^1].ToString("F1") : "nothing")}, there {g.position:F1}";
        }
        static bool Through(Vector3 at, Vector3 n, out string there)
        {
            there = ""; var way = new UnityEngine.AI.NavMeshPath(); bool ok = UnityEngine.AI.NavMesh.SamplePosition(at - n * .8f, out var a, .5f, -1) && UnityEngine.AI.NavMesh.SamplePosition(at + n * .8f, out var b, .5f, -1) && UnityEngine.AI.NavMesh.CalculatePath(a.position, b.position, -1, way) && way.status == UnityEngine.AI.NavMeshPathStatus.PathComplete && way.corners.Length < 5;
            if (!ok) foreach (var c in Physics.OverlapBox(at + Vector3.up, new Vector3(.8f, .7f, .8f), Quaternion.identity, ~0, QueryTriggerInteraction.Ignore)) there += $" {c.name}/{(c.transform.parent ? c.transform.parent.name : "-")}{c.bounds.min:F1}{c.bounds.max:F1}"; return ok;
        }
        /// <summary>What stands in the way, at the height of a knee, a hip and a head.</summary>
        static string Bumps(Vector3 me, Vector3 to)
        {
            var dir = to - me; dir.y = 0f; var b = new System.Text.StringBuilder(); foreach (float h in new[] { .4f, .9f, 1.5f }) if (Physics.SphereCast(me + Vector3.up * h, .25f, dir.normalized, out var hit, 1.2f, Stops(), QueryTriggerInteraction.Ignore) && hit.collider is not CharacterController) b.Append(FormattableString.Invariant($" [{h:0.0} m: {hit.collider.name} of {(hit.collider.transform.parent ? hit.collider.transform.parent.name : "-")} at {hit.distance:0.0}]"));
            foreach (var c in Physics.OverlapCapsule(me + Vector3.up * .45f, me + Vector3.up * 1.4f, .34f, Stops(), QueryTriggerInteraction.Ignore)) if (c is not CharacterController) b.Append($" [touches {c.name} of {(c.transform.parent ? c.transform.parent.name : "-")} {c.bounds.min:F1} {c.bounds.max:F1}]"); return b.ToString();
        }
        /// <summary>Only what his body meets: sight walls let him through.</summary>
        static int Stops() { int own = G.Player?.Transform ? G.Player.Transform.gameObject.layer : 0, all = 0; for (int i = 0; i < 32; i++) if (!Physics.GetIgnoreLayerCollision(own, i)) all |= 1 << i; return all; }
        /// <summary>A prompt nobody can get to is a line in the log, not a stall: the bot uses only what the story asks of it, a player wants everything.</summary>
        void CheckReach()
        {
            if (G.Player == null || !G.Player.Transform || G.Player.View == ViewMode.Webcam || G.Game is { Busy: true }) return; Vector3 me = G.Player.Transform.position;
            for (int i = 0; i < Interactables.All.Count; i++) { var it = Interactables.All[i]; if (it is Component || it.Range > 20f || !it.Enabled || (it.Focus - me).sqrMagnitude > 3600f || !reached.Add(it)) continue; if (!G.Player.InReach(it)) Debug.LogWarning($"OUT OF REACH {it.Id} at {it.Focus:F1} range {it.Range:0.0} room {G.World?.RoomAt(it.Focus)} in {beat}"); }
        }
        readonly HashSet<IInteractable> reached = new(); float lookAt;
        /// <summary>One of those that only move while nobody looks, and it is after him. Whoever has nothing else to do with his eyes keeps them on it.</summary>
        /// <summary>For the log: who stood next to him when he died, how far, and how many degrees from where his body faces. Whether a look over the shoulder could have shown it.</summary>
        readonly Dictionary<string, float> sawIt = new(); float lookedBack; string Taker()
        {
            var p = G.Player; if (p?.Transform == null || G.Enemies == null) return ""; string said = ""; foreach (var m in G.Enemies.Mannequins) { if (m is not { State: MannequinState.Hunting } || !m.Transform) continue; var d = m.Transform.position - p.Transform.position; d.y = 0f; if (d.magnitude < 3f) said += FormattableString.Invariant($" {m.Id} {d.magnitude:0.0} m {Vector3.SignedAngle(p.Transform.forward, d, Vector3.up):0} deg, waits {m.Patience:0.0}, seen {(sawIt.TryGetValue(m.Id, out float s) ? t - s : 99f):0.0} s ago;"); } return said == "" ? "" : FormattableString.Invariant($" near:{said} looked back {t - lookedBack:0.0} s ago");
        }
        /// <summary>How long the most impatient one at his back waits before it takes hold.</summary>
        static float Waits(IPlayer p) { float least = 99f; if (G.Enemies is { } e) foreach (var m in e.Mannequins) if (m is { State: MannequinState.Hunting, Lethal: true, Visible: true } && m.Transform && (m.Transform.position - p.Transform.position).sqrMagnitude < 9f) least = Mathf.Min(least, m.Patience); return least > 90f ? 0f : least; }
        Vector3? Hunter(IPlayer p)
        {
            Vector3? at = null; float best = 10f * 10f; if (G.Enemies is { } e) foreach (var m in e.Mannequins) { if (m is not { State: MannequinState.Hunting, Lethal: true, Visible: true } || !m.Transform) continue; float d = (m.Transform.position - p.Transform.position).sqrMagnitude; if (d < best) { best = d; at = m.Transform.position + Vector3.up * 1.3f; } } if (at is { } there && habits is { Away: true } && Unwise) at = p.EyePos * 2f - there; /* he cannot look */ return at;
        }
        /// <summary>A question stands and tonight he is one who does not answer.</summary>
        bool Silent => plan is { Answers: false, ForTwo: false } && !answers && G.UI?.Answering != null;
        /// <summary>She asks: a longer press, again and again. It is only taken while nothing else is before him, so he looks away from whatever has a prompt; whoever is after him comes first.</summary>
        void Asked(IPlayer p, float dt)
        {
            if (held != null && held != "Interact") Release(); if (Hunter(p) is { } comes) p.AimAt(comes); else if (p.InFocus is { } thing) { p.AimAt(p.EyePos * 2f - thing.Focus); if (held == "Interact") Release(); asked = 0f; return; }
            if ((asked += dt) % 1.5f < 1.2f) Hold("Interact"); else if (held == "Interact") Release();
        }
        /// <summary>It is dark where he stands: he switches his light on, like anybody. Where it is bright he switches it off again.</summary>
        void Lights(IPlayer p)
        {
            if (t < lightAt || G.World == null || !p.FlashlightAvailable || p.HidingIn != null || p.Held == "fuel_can" || G.UI is { PhoneOpen: true } || GameInput.Suspended) return; lightAt = t + 1.5f; float here = G.World.LightAt(p.Transform.position + Vector3.up * 1.2f, false); if (p.Flashlight ? here > .6f : here < .3f) { Press("Flashlight", true); Press("Flashlight", false); }
        }
        /// <summary>His hands are in a panel and somebody comes up behind him: a look over the shoulder now and then, as anybody does who hears steps.</summary>
        void LooksBack(float dt)
        {
            grip += dt; var p = G.Player; float turned = .8f; if (G.Enemies is { } all) foreach (var m in all.Mannequins) if (m is { State: MannequinState.Hunting, SeenNow: true }) sawIt[m.Id] = t; if (held == "LookBack") lookedBack = t; var at = p is { Dead: false } && p.Transform ? Hunter(p) : null; float round = at is { } h && (h - p.EyePos).magnitude < 3f ? 1.5f : first is { Again: > 0 } ? 2f /* he knows by now what stands behind him */ : 2.4f; if (first != null && at is { } n && (n - p.EyePos).magnitude < 3f) { round = 1.6f; turned = .65f; } /* somebody at arm's length: he looks only as long as it takes to see, and works as long as he dares, or he would never get a switch over */ if (at is { } close && (close - p.EyePos).magnitude < 3f) round = Mathf.Max(round, Waits(p) * .85f); /* one that gives him time: he has noticed how long */ if (grip >= round) grip = 0f; if (at != null && grip < turned) Hold("LookBack"); else Release();
        }
        void Face(IPlayer p) => p.AimAt(goal.Target == default ? p.EyePos + p.Transform.forward : goal.Target);
        /// <summary>A long way over two ladders takes longer than forty seconds: as long as he gets on he walks. After that he tries by turns.</summary>
        bool Gets(IPlayer p) { var at = p.Transform.position; if ((at - wasAt).magnitude > 3f) { wasAt = at; wasAtT = t; } return t - wasAtT < 15f; } Vector3 wasAt; float wasAtT;
        void Use(IPlayer p, float reach)
        {
            if (goal.Target != default && !Walk(p, reach, false) && (goalAge % 60f < 40f || Gets(p))) return; p.BotMove(Vector3.zero, false); Face(p);
            if (Silent && p.InFocus == null) { if (held == "Interact") Release(); return; } // nothing before him, and she asks: a press now would be an answer
            // press and hold for a while, let go, try again: works for taps and for held interactions
            float k = goalAge % 6f; if (k < 5f) { if (held != "Interact") { if (held != null) Release(); /* the glance over the shoulder of the last job */ held = "Interact"; Press("Interact", true); } } else if (held == "Interact") { held = null; Press("Interact", false); }
        }
        // ---- what the plan makes him do beside the story
        string folded; float foldedFor, foldedAt; readonly List<Vector3> down = new();
        /// <summary>He is above and every ladder is folded up again: one pull at the nearest, as anybody would who reads what stands there.</summary>
        bool Unfolds(IPlayer p, float dt)
        {
            if (folded == null)
            {
                if (t < foldedAt || !has || goal.Target == default || p.Locked || p.CameraTaken || p.IsPosing || p.HidingIn != null || G.World == null) return false; foldedAt = t + 1f; var me = p.Transform.position; IInteractable near = null;
                foreach (var i in Interactables.All) if (i.Enabled && i.Id.StartsWith("ladder_", StringComparison.Ordinal) && i.Id.EndsWith("_pull", StringComparison.Ordinal) && Mathf.Abs(i.Focus.y - me.y) < 1.5f && (near == null || (i.Focus - me).sqrMagnitude < (near.Focus - me).sqrMagnitude)) { down.Clear(); if (G.World.TryPath(me, i.Focus, down)) near = i; }
                down.Clear(); if (near == null || goal.Target.y > me.y - 1.5f || G.World.TryPath(me, goal.Target, down)) { foldedFor = 0f; return false; } if ((foldedFor += 1f) < 5f) return false; folded = near.Id; foldedFor = 0f; Release(); path.Clear(); planAt = 0; Debug.Log($"UNFOLDS {folded} in {beat}");
            }
            IInteractable pull = null; foreach (var i in Interactables.All) if (i.Id == folded && i.Enabled) pull = i; if (pull == null || (foldedFor += dt) > 60f) { folded = null; foldedFor = 0f; foldedAt = t + 3f; Release(); path.Clear(); planAt = 0; return false; }
            var kept = goal; float age = goalAge; try { goalAge = foldedFor; goal = new BotGoal { Kind = "interact", Id = folded, Target = pull.Focus }; Use(p, Mathf.Min(ReachForUse, pull.Range * .8f)); return true; } finally { goal = kept; goalAge = age; }
        }
        string side, owed; float sideAge, sideAt, inBeat, careless; bool fell; readonly Dictionary<string, int> tried = new();
        /// <summary>Something he wants although nobody asks him to: a cap on the floor, a candle, a picture. The story waits; it always does. Two attempts of half a minute, then he lets it be.</summary>
        bool Aside(IPlayer p, float dt)
        {
            if (plan == null || plan.Takes.Count == 0 && !plan.Films || p.Locked || p.CameraTaken || p.HidingIn != null || p.IsPosing || G.Story is { InCutscene: true }) { Drop(); return false; }
            if (side == null) { if (t < sideAt) return false; sideAt = t + .3f; side = Near(p); if (side == null) return false; sideAge = 0f; Release(); path.Clear(); planAt = 0; stall.Progress("aside " + side); }
            IInteractable thing = null; FilmSpot spot = null; if (side.StartsWith("film ")) { foreach (var s in FilmSpots.All) if (s.Alive && side == "film " + s.Id && !Filmed(s.Id)) spot = s; } else foreach (var i in Interactables.All) if (i.Id == side && i.Enabled) { thing = i; break; }
            if ((sideAge += dt) > 34f) { tried[side] = tried.TryGetValue(side, out var n) ? n + 1 : 1; Debug.Log($"ASIDE {side} given up in {beat}"); Drop(); return false; }
            if (thing == null && spot == null) { if (p.IsFilming && side.StartsWith("film ")) { Tap("Film"); return true; } Drop(); return false; }
            if (G.UI is { PhoneOpen: true }) G.UI.ClosePhone(); var kept = goal; float age = goalAge; try
            {
                goalAge = sideAge; if (thing != null) { goal = new BotGoal { Kind = "interact", Id = side, Target = thing.Focus }; Use(p, Mathf.Min(ReachForUse, thing.Range * .8f)); return true; }
                Vector3 at = spot.Point; bool there = spot.From is not { } stand || Vector3.ProjectOnPlane(stand - p.Transform.position, Vector3.up).magnitude < 1.1f; goal = new BotGoal { Kind = "film", Id = spot.Id, Target = there ? at : spot.From.Value }; bool sees = there && (at - p.EyePos).magnitude < spot.Range * .8f && FilmSpots.Shows(p.EyePos, at);
                if (sees) { if (held != null) Release(); p.BotMove(Vector3.zero, false); Face(p); if (!p.IsFilming) Tap("Film"); } else Walk(p, .8f, false); return true;
            }
            finally { goal = kept; goalAge = age; }
        }
        void Drop() { if (side == null) return; side = null; Release(); path.Clear(); planAt = 0; sideAt = t + .3f; }
        static bool Filmed(string id) => G.Game != null && G.Game.Get("film_" + id, false); bool Tired(string id) => tried.TryGetValue(id, out int n) && n >= 2;
        string Near(IPlayer p)
        {
            Vector3 me = p.Transform.position; foreach (var i in Interactables.All) if (plan.Wants(i.Id) && !Tired(i.Id) && i.Enabled && Mathf.Abs(i.Focus.y - me.y) < 2.6f && (i.Focus - me).sqrMagnitude < 14f * 14f) return i.Id;
            if (plan.Films && p.View == ViewMode.First && !p.RefuseFilm) foreach (var s in FilmSpots.All) if (s.Alive && s.Counts && !Filmed(s.Id) && !Tired("film " + s.Id)) { Vector3 to = (s.From ?? s.Point) - me; if (Mathf.Abs(to.y) < 4f && to.magnitude < Mathf.Max(18f, s.Range * 1.2f)) return "film " + s.Id; }
            return null;
        }
        /// <summary>The red light is out and he stands on number eight.</summary>
        bool OnEight(IPlayer p)
        {
            if (plan == null || plan.OnEight == "" || goal.Kind != "wait" || goal.Id != "plinth") return false;
            if (plan.OnEight == "leaves") { GameInput.VirtualMove(goalAge % 3f is > .8f and < 2.4f ? Vector2.up : Vector2.zero); goalAge += Time.deltaTime; return true; }
            goalAge += Time.deltaTime; if (goalAge % 4f < 1.4f) Hold("HoldBreath"); else if (held == "HoldBreath") Release(); return true; // somebody is in there
        }
        /// <summary>He owes a death here: he does not hide, he does not hold his breath, he walks up to whoever is hunting. If nobody has got him after a while, he falls by himself; the log says which it was.</summary>
        bool Dies(IPlayer p, float dt)
        {
            if (die is not { Open: true } || G.Story is { InCutscene: true } || p.CameraTaken) return false; inBeat += dt;
            string due = die.Due(G.Layout, G.World?.RoomAt(p.Transform.position), beat); if (inBeat < BotDeaths.After) { if (due != null && inBeat > 3f && p.HidingIn == null && !p.IsPosing) { Release(); p.BotMove(Vector3.zero, false); return true; } return false; } // a short scene must not be over before he has been careless in it
            if (due == null) { if (owed != null) { owed = null; Release(); } return false; }
            if (owed != due) { owed = due; careless = 0f; Release(); stall.Progress("owes " + due); } careless += dt;
            if (careless > BotDeaths.Patience) { fell = true; careless = 0f; Release(); p.Die(BotDeaths.Cause(due)); return true; }
            if (p.IsPosing) { if (held != null) Release(); GameInput.VirtualMove(careless % 2f < 1.2f ? Vector2.up : Vector2.zero); return true; } GameInput.VirtualMove(Vector2.zero);
            if (p.HidingIn != null) { if (held != null && held != "Interact") Release(); Tap("Interact"); return true; }
            Vector3? danger = null; if (G.Enemies is { } e) { float best = 30f * 30f; void See(IActor a, bool awake) { if (a == null || !awake || !a.Visible || !a.Transform) return; float d = (a.Transform.position - p.Transform.position).sqrMagnitude; if (d < best) { best = d; danger = a.Transform.position; } } See(e.Peeky, e.Peeky is { Lethal: true, State: not (PeekyState.Dormant or PeekyState.Display or PeekyState.Caring) }); foreach (var m in e.Mannequins) See(m, m.Lethal && m.State != MannequinState.Prop); }
            if (danger is not { } at) // until somebody comes he goes on with the story, but he does not hide, and he does not leave the rooms of this death
            {
                if (goal.Kind is "hide" or "look_away") return has; if (!has || goal.Target == default || die.Due(G.Layout, G.World?.RoomAt(goal.Target + Vector3.up * .3f), beat) != null) return false; if (held != null) Release(); p.BotMove(Vector3.zero, false); return true;
            }
            var kept = goal; float age = goalAge; goal = new BotGoal { Kind = "goto", Target = at }; Walk(p, .3f, true); goal = kept; goalAge = age; return true;
        }
        /// <summary>A closed door on the way: he stops, looks at it, uses the handle and waits until it stands open, like anybody.</summary>
        bool Opens(IPlayer p, Vector3 pos)
        {
            var door = BotRules.OnTheWay(G.World?.Doors, G.Layout, pos, path.Next(goal.Target));
            if (door == null) { if (handle != null) { handle = null; Release(); } return false; }
            bool moves = handle == door.Id && door.Openness > gap + .001f; handle = door.Id; gap = door.Openness; p.AimAt(door.Position + Vector3.up * 1.1f); if (!moves && p.InFocus?.Id != door.Id) return false;
            p.BotMove(Vector3.zero, false); if (moves) return true; if (p.InFocus.HoldSeconds > 0f) Hold("Interact"); else Tap("Interact"); return true;
        }
        string handle; float gap; bool ducks; string jobId; int jobStep;
        /// <summary>The way goes on a storey higher or lower: he looks at the ladder and takes hold of it. On the rungs he only has to go on.</summary>
        bool Climbs(IPlayer p, Vector3 pos)
        {
            var next = path.Next(goal.Target); float up = next.y - pos.y; if (noWay || Mathf.Abs(up) < 2.2f) return false; string end = up > 0f ? "_foot" : "_top"; IInteractable rungs = null; float near = 1.7f;
            foreach (var i in Interactables.All) { if (!i.Enabled || i.Id == null || !i.Id.StartsWith("ladder_", StringComparison.Ordinal) || !i.Id.EndsWith(end, StringComparison.Ordinal)) continue; var to = i.Focus - pos; if (Mathf.Abs(to.y) > 1.9f) continue; to.y = 0f; if (to.magnitude < near) { near = to.magnitude; rungs = i; } }
            if (rungs == null) return false; p.BotMove(Vector3.zero, false); p.AimAt(rungs.Focus); if (p.InFocus?.Id == rungs.Id) Tap("Interact"); return true;
        }
        /// <summary>A grille that hangs a metre above the floor: he goes under it, as anybody would.</summary>
        void Duck(IPlayer p) { bool low = BotRules.Low(G.World?.Doors, p.Transform.position, mall: G.Layout); if (low == ducks) return; ducks = low; if (held != "Crouch") Press("Crouch", low); }
        /// <summary>The shortest way to a point or to a place beside it. What hangs on a wall or on a closed grille can be reached from both sides, and the floor nearest to it may be the far one.</summary>
        bool Way(Vector3 pos, Vector3 target)
        {
            if (G.World == null) return false; float best = float.MaxValue; for (int i = 0; i < 9; i++)
            {
                float off = i < 5 ? .8f : 1.7f; if (i == 5 && best < float.MaxValue) break; /* the button of a lift sits so close to the shaft that every place near it lies inside */ var to = target + (i == 0 ? Vector3.zero : Quaternion.Euler(0f, i * 90f, 0f) * Vector3.forward * off); part.Clear(); if (!G.World.TryPath(pos, to, part) && !G.World.TryPath(pos, to + Vector3.down * 1.2f, part) /* a sheet on a pane hangs higher than a floor is looked for */ || part.Count == 0) continue; float d = i == 0 ? 0f : off; for (int k = 1; k < part.Count; k++) d += (part[k] - part[k - 1]).magnitude; var end = part[^1] - target; end.y = 0f; d += end.magnitude > 1.2f ? 30f : 0f; if (i > 0 && (d >= best - 2f || !G.World.CanSee(part[^1] + Vector3.up * 1.3f, Vector3.Lerp(target, part[^1] + Vector3.up * 1.3f, .2f)))) continue; /* not through a wall */ best = d; corners.Clear(); corners.AddRange(part);
            }
            return best < float.MaxValue;
        }
        readonly List<Vector3> part = new();
        /// <summary>True on arrival.</summary>
        bool Walk(IPlayer p, float arrive, bool slow)
        {
            Vector3 pos = p.Transform.position, target = goal.Target; var flat = target - pos; float dy = Mathf.Abs(flat.y); flat.y = 0; if (flat.magnitude <= arrive && dy < 2.4f) { p.BotMove(Vector3.zero, false); return true; }
            if (t >= planAt || path.Empty)
            {
                planAt = t + 2.5f; corners.Clear(); if (noWay = !Way(pos, target)) { corners.Clear(); corners.Add(pos); corners.Add(target); }
                path.Set(corners);
            }
            var dir = path.Step(pos, arrive, Time.deltaTime, out bool replan); if (replan) planAt = 0;
            if (dir == Vector3.zero) { dir = flat.normalized; planAt = 0; }
            if (Climbs(p, pos) || Opens(p, pos)) return false;
            if (!slow && handle == null) { var look = path.Next(target); look.y = pos.y + 1.55f; if ((look - pos).sqrMagnitude > 0.6f) p.AimAt(look); }
            if (first != null) { p.BotMove(dir * FirstSpeed(p), Runs(p)); return false; } p.BotMove(dir, habits is { Runs: true } || habits is not { Walks: true } && !slow && flat.magnitude > 6f); return false;
        }

        void Shot(string name) { try { ScreenCapture.CaptureScreenshot(Path.Combine(shotDir, $"{++shots:000}_{name}.png")); } catch (Exception x) { Debug.LogWarning("bot: no screenshot: " + x.Message); } }
        /// <summary>The half of him that walks through the menus: it is still at it, and it is done.</summary>
        public void Alive(string what) => stall.Progress(what + " " + (int)t / 20); public void Done(int code, string why) => Quit(code, why);
        void Quit(int code, string why)
        {
            if (quitting) return; quitting = true; Spent(); Debug.Log($"BOT EXIT {code} {why} t={t:0.0} errors={errors} deaths={deaths}");
#if UNITY_EDITOR
            // tests read this instead of losing the Editor
            LastExit = code; LastReason = why; if (UnityEditor.EditorApplication.isPaused) UnityEditor.EditorApplication.isPaused = false; // only then: the setter opens the game view, and without graphics that is an error
            if (Application.isBatchMode && !RunningInTests) UnityEditor.EditorApplication.Exit(code);
#else
            Application.Quit(code);
#endif
        }
#if UNITY_EDITOR
        public static int LastExit = -1; public static string LastReason; public static bool RunningInTests;
#endif
    }
}
