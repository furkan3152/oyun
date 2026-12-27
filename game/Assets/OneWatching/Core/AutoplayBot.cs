using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
namespace OneWatching
{
    /// <summary>Plays the game unattended (-autoplay). Follows Ev.BotGoal, logs "BEAT id t=seconds" and quits: 0 on an ending, 2 when nothing moves for 180 game seconds, 3 on an exception.
    /// -shotdir writes a picture per beat, -until id stops with 0 when that beat starts, -until menu when the story has run out and the menu is back, -continue plays on after an ending is reached.</summary>
    [ServiceProvider(1000), DefaultExecutionOrder(900)]
    public sealed class AutoplayBot : MonoBehaviour
    {
        const float ReachForUse = 1.35f;
        readonly StallClock stall = new(); readonly List<Vector3> corners = new(); PathFollower path; BotGoal goal; bool has; float goalAge, planAt, pulse, t; string beat, shotDir, held; int shots, deaths, errors; bool quitting, answers, trace; float traceAt;
        readonly Queue<(string name, float at)> pending = new();

        void Awake()
        {
            if (!GameState.Args.Autoplay) { enabled = false; Destroy(gameObject); return; }
            path = new PathFollower((int)GameState.Args.Num("seed", 1)); shotDir = GameState.Args.Str("shotdir"); if (shotDir != null) Directory.CreateDirectory(shotDir);
            Application.runInBackground = true; Application.logMessageReceived += OnLog;
            Ev.BotGoal += OnGoal; Ev.BeatStarted += OnBeat; Ev.EndingReached += OnEnding; Ev.PlayerDied += OnDeath; Ev.PlayerRevived += Release; Ev.MenuEntered += OnMenu;
            Listen(true); answers = GameState.Args.Has("answer"); trace = GameState.Args.Has("trace");
        }
        // Everything that counts as progress. Named, so that a bot that is gone lets go of the events: its goal and its fingers must not touch the next run.
        void Listen(bool on)
        {
            if (on) { Ev.LineFinished += OnLine; Ev.Interacted += OnUse; Ev.ItemChanged += OnItem; Ev.MinigameFinished += OnGame; Ev.FilmSpotDone += OnFilm; Ev.ObjectiveDone += OnDone; Ev.PanelChanged += OnPanel; Ev.ThingChanged += OnThing; Ev.SwitchChanged += OnSwitch; Ev.Answered += OnAnswer; Ev.ShutterTurned += OnTurn; }
            else { Ev.LineFinished -= OnLine; Ev.Interacted -= OnUse; Ev.ItemChanged -= OnItem; Ev.MinigameFinished -= OnGame; Ev.FilmSpotDone -= OnFilm; Ev.ObjectiveDone -= OnDone; Ev.PanelChanged -= OnPanel; Ev.ThingChanged -= OnThing; Ev.SwitchChanged -= OnSwitch; Ev.Answered -= OnAnswer; Ev.ShutterTurned -= OnTurn; }
        }
        void OnLine(string id) => stall.Progress("line " + id); void OnItem(string id, int n) => stall.Progress($"item {id} {n}"); void OnGame(MinigameKind k, MinigameResult r) => stall.Progress($"minigame {k} {t:0}"); void OnDone(string id) => stall.Progress("done " + id); void OnPanel(string id, bool on, string by) => stall.Progress($"panel {id} {on}"); void OnThing(string id, string what) => stall.Progress($"thing {id} {what}");
        void OnSwitch(string id, bool on, string by) => stall.Progress($"switch {id} {on}"); void OnAnswer(string id) => stall.Progress("answer " + id); void OnTurn(string id, float turns) => stall.Progress($"turns {(int)turns / 5}"); void OnUse(string id) { stall.Progress("use " + id); if (has && goal.Id == id) Finish(); } void OnFilm(string id) { stall.Progress("film " + id); if (has && goal.Kind == "film") Finish(); }
        void Start() { if (GameState.Args.Has("mute")) AudioListener.volume = 0; }
        void OnDestroy() { if (path == null) return; GameInput.VirtualReset(); Listen(false); Application.logMessageReceived -= OnLog; Ev.BotGoal -= OnGoal; Ev.BeatStarted -= OnBeat; Ev.EndingReached -= OnEnding; Ev.PlayerDied -= OnDeath; Ev.PlayerRevived -= Release; Ev.MenuEntered -= OnMenu; }

        void OnLog(string text, string stack, LogType type)
        {
            if (type == LogType.Error || type == LogType.Assert) errors++;
            if (type == LogType.Exception) Quit(3, "exception in " + beat + ": " + text);
        }
        void OnBeat(string id)
        {
            beat = id; Finish(); stall.Progress("beat " + id); Debug.Log(FormattableString.Invariant($"BEAT {id} t={t:0.0}"));
            if (shotDir != null) { pending.Enqueue((id, t + 0.5f)); pending.Enqueue((id + "_b", t + 6f)); }
            if (GameState.Args.Str("until") is string u && Beats.Short(u) == Beats.Short(id)) Quit(0, "reached " + id);
        }
        /// <summary>The story gave the player back to the menu: the end of what is written, or something broke. Only the first is a success, and only if it was asked for.</summary>
        void OnMenu() { if (string.IsNullOrEmpty(beat) || endAt > 0 || quitting || GameState.Args.Has("continue")) return; bool asked = string.Equals(GameState.Args.Str("until"), "menu", StringComparison.OrdinalIgnoreCase); Quit(asked ? 0 : 2, "back in the menu after " + beat); }
        void OnEnding(string id) { Debug.Log($"ENDING {id} t={t:0.0} deaths={deaths} errors={errors}"); if (shotDir != null) pending.Enqueue((id + "_end", t)); if (!GameState.Args.Has("continue")) endAt = t + 3f; } float endAt = -1, asked;
        void OnDeath(string cause) { deaths++; Finish(); Debug.Log($"DEATH {cause} beat={beat} n={deaths} t={t:0.0}"); }
        void OnGoal(BotGoal g)
        {
            if (has && g.Kind == goal.Kind && g.Id == goal.Id) { goal = g; return; }
            Finish(); goal = g; has = true; goalAge = 0; planAt = 0; stall.Progress($"goal {beat} {g.Kind} {g.Id}");
        }
        void Finish() { has = false; path?.Clear(); Release(); }
        void Release() { if (held != null) { Press(held, false); held = null; } G.Player?.BotMove(Vector3.zero, false); }
        void Hold(string action) { if (held == action) return; Release(); held = action; Press(action, true); }
        static void Press(string action, bool down) { if (G.Player != null) G.Player.BotPress(action, down); else GameInput.VirtualPress(action, down); }
        /// <summary>Short presses, two per second.</summary>
        void Tap(string action) { pulse -= Time.deltaTime; if (pulse > 0) return; pulse = 0.5f; Press(action, true); Press(action, false); }

        void Update()
        {
            if (quitting) return; float dt = Time.deltaTime; t += dt; GameInput.ResetIdle();
            if (pending.Count > 0 && t >= pending.Peek().at) Shot(pending.Dequeue().name);
            if (endAt > 0 && t >= endAt) { Quit(0, "ending"); return; }
            if (stall.Tick(dt)) { Quit(2, "stalled in " + Facts()); return; }
            if (trace && t >= traceAt) { traceAt = t + 2f; Debug.Log(FormattableString.Invariant($"TRACE t={t:0.0} dt={dt:0.00} quiet={stall.Quiet:0} ") + Facts()); }
            if (t >= lookAt) { lookAt = t + 1f; CheckReach(); }
            if (G.Minigames != null && G.Minigames.Active) { Release(); G.Minigames.AutoSolve(); return; }
            // -answer: he answers his mother whenever she asks. Without it he never does
            if (answers && G.UI?.Answering != null && G.Player is { Dead: false } && !(has && goal.Kind is "interact" or "hold" or "hide" or "pose")) { if ((asked += dt) % 1.2f < .8f) { if (held == null) Hold("Interact"); } else if (held == "Interact") Release(); return; } asked = 0f;
            var p = G.Player; if (!has || p == null || (G.Game != null && G.Game.Busy) || p.Dead) return;
            if (goal.Target == default && goal.Kind is "interact" or "hold") foreach (var i in Interactables.All) if (i.Id == goal.Id) { goal.Target = i.Focus; break; } // a scene may name a thing without its place
            goalAge += dt; if (G.UI != null && G.UI.PhoneOpen && goal.Kind != "phone") G.UI.ClosePhone();
            switch (goal.Kind)
            {
                case "goto": case "lead": if (Walk(p, goal.Radius > 0 ? goal.Radius * 0.7f : 0.6f, goal.Kind == "lead")) Release(); break;
                case "interact": Use(p, ReachForUse); break;
                // a hand that stays where it is: starter, UP, the can over the filler, a call
                case "hold": if (goal.Target == default || Walk(p, ReachForUse, false) || goalAge > 40f) { if (goal.Target != default) { p.BotMove(Vector3.zero, false); Face(p); } if (BotRules.Presses(goalAge)) Hold("Interact"); else if (held == "Interact") Release(); } break;
                case "answer": Release(); if (BotRules.Presses(goalAge, 1.2f, .3f)) Hold("Interact"); break;
                case "write": Release(); break; // the text writes itself
                case "hide": if (p.HidingIn != null) { Release(); if (goalAge > 1) Hold("HoldBreath"); } else Use(p, ReachForUse); break;
                case "pose": if (!p.IsPosing && !Walk(p, 0.5f, false)) break; Face(p); Hold("Pose"); if (p.IsPosing && p.PoseSeconds > 1f && !p.BreathCovered) Press("HoldBreath", true); else Press("HoldBreath", false); break;
                case "film": if (goal.Target != default) { if (!Walk(p, Mathf.Max(goal.Radius, 5f), false)) break; Face(p); } if (!p.IsFilming) Tap("Film"); break;
                case "choose": Release(); if (goalAge > 0.4f) { G.UI?.BotChoose(int.TryParse(goal.Id, out int i) ? i : 0); goalAge = 0; } break;
                case "phone": Release(); if (G.UI != null && !G.UI.PhoneOpen && goalAge > 0.5f) G.UI.OpenPhone(Enum.TryParse(goal.Id, true, out PhonePage page) ? page : PhonePage.Home); break;
                case "look_away": var away = p.EyePos * 2 - goal.Target; away.y = p.EyePos.y - 0.6f; p.AimAt(away); break;
                case "breathe": if (goalAge % 4f < 2f) Hold("Breathe"); else Release(); break;
                case "crouch": Hold("Crouch"); Walk(p, 0.5f, false); break;
                case "press": Tap(goal.Id); break; // an action by name
                case "skip": Hold("Skip"); break;
                case "minigame": Release(); if (goal.Target != default && (goal.Target - p.Transform.position).magnitude > 2.5f) Walk(p, 1.4f, false); break;
                default: Release(); if (goal.Target != default) Face(p); break; // wait
            }
        }
        /// <summary>Everything that can keep the bot, and a player, from going on: written into the reason of a stall, and every two seconds with -trace.</summary>
        string Facts()
        {
            var p = G.Player; var b = new System.Text.StringBuilder(beat).Append(", goal ").Append(has ? goal.Kind + " " + goal.Id : "none"); if (has && goal.Target != default) b.Append(' ').Append(goal.Target.ToString("F1")); b.Append(", player ");
            if (p == null || !p.Transform) b.Append('-'); else { b.Append(p.Transform.position.ToString("F1")).Append(" room ").Append(G.World?.RoomAt(p.Transform.position)); if (p.Locked) b.Append(" locked"); if (p.Dead) b.Append(" dead"); if (p.CameraTaken) b.Append(" camera taken"); if (p.HidingIn != null) b.Append(" hiding in ").Append(p.HidingIn); if (p.IsPosing) b.Append(" posing"); if (p.Held != null) b.Append(" holds ").Append(p.Held); b.Append(' ').Append(p.View); if (p.InFocus != null) b.Append(" at ").Append(p.InFocus.Id); }
            if (G.Game != null) { if (G.Game.Busy) b.Append(", busy"); if (G.Game.Paused) b.Append(", paused"); } if (G.Story != null && G.Story.InCutscene) b.Append(", cutscene"); if (G.UI != null && G.UI.PhoneOpen) b.Append(", phone open"); if (G.Minigames != null && G.Minigames.Active) b.Append(", minigame"); if (GameInput.Suspended) b.Append(", input suspended");
            return b.Append($", interact {(GameInput.RawHeld(GameAction.Interact) ? "down" : "up")}{(GameInput.HeldRaw(GameAction.Interact) ? " by a real key" : "")}, pointer {(GameInput.Pointer is { } at ? at.ToString("F0") : "none")}, path {path.Next(goal.Target).ToString("F1")} stuck {path.Unstuck}").ToString();
        }
        /// <summary>A prompt nobody can get to is a line in the log, not a stall: the bot uses only what the story asks of it, a player wants everything.</summary>
        void CheckReach()
        {
            if (G.Player == null || !G.Player.Transform || G.Player.View == ViewMode.Webcam || G.Game is { Busy: true }) return; Vector3 me = G.Player.Transform.position;
            for (int i = 0; i < Interactables.All.Count; i++) { var it = Interactables.All[i]; if (it is Component || it.Range > 20f || !it.Enabled || (it.Focus - me).sqrMagnitude > 3600f || !reached.Add(it)) continue; if (!G.Player.InReach(it)) Debug.LogWarning($"OUT OF REACH {it.Id} at {it.Focus:F1} range {it.Range:0.0} room {G.World?.RoomAt(it.Focus)} in {beat}"); }
        }
        readonly HashSet<IInteractable> reached = new(); float lookAt;
        void Face(IPlayer p) => p.AimAt(goal.Target == default ? p.EyePos + p.Transform.forward : goal.Target);
        void Use(IPlayer p, float reach)
        {
            if (goal.Target != default && !Walk(p, reach, false) && goalAge < 40f) return; p.BotMove(Vector3.zero, false); Face(p);
            // press and hold for a while, let go, try again: works for taps and for held interactions
            float k = goalAge % 6f; if (k < 5f) { if (held != "Interact") { held = "Interact"; Press("Interact", true); } } else if (held == "Interact") { held = null; Press("Interact", false); }
        }
        /// <summary>A closed door on the way: he stops, looks at it, uses the handle and waits until it stands open, like anybody.</summary>
        bool Opens(IPlayer p, Vector3 pos)
        {
            IDoor door = null; if (G.World?.Doors is { } all) foreach (var d in all) if (!d.IsOpen && !d.Locked && BotRules.InTheWay(pos, path.Next(goal.Target), d.Position)) { door = d; break; }
            if (door == null) { if (handle != null) { handle = null; Release(); } return false; }
            bool moves = handle == door.Id && door.Openness > gap + .001f; handle = door.Id; gap = door.Openness; p.AimAt(door.Position + Vector3.up * 1.1f); if (!moves && p.InFocus?.Id != door.Id) return false;
            p.BotMove(Vector3.zero, false); if (moves) return true; if (p.InFocus.HoldSeconds > 0f) Hold("Interact"); else Tap("Interact"); return true;
        }
        string handle; float gap;
        /// <summary>True on arrival.</summary>
        bool Walk(IPlayer p, float arrive, bool slow)
        {
            Vector3 pos = p.Transform.position, target = goal.Target; var flat = target - pos; float dy = Mathf.Abs(flat.y); flat.y = 0; if (flat.magnitude <= arrive && dy < 2.4f) { p.BotMove(Vector3.zero, false); return true; }
            if (t >= planAt || path.Empty)
            {
                planAt = t + 2.5f; corners.Clear(); if (G.World == null || !G.World.TryPath(pos, target, corners) || corners.Count == 0) { corners.Clear(); corners.Add(pos); corners.Add(target); }
                path.Set(corners);
            }
            var dir = path.Step(pos, arrive, Time.deltaTime, out bool replan); if (replan) planAt = 0;
            if (dir == Vector3.zero) { dir = flat.normalized; planAt = 0; }
            if (Opens(p, pos)) return false;
            if (!slow && handle == null) { var look = path.Next(target); look.y = pos.y + 1.55f; if ((look - pos).sqrMagnitude > 0.6f) p.AimAt(look); }
            p.BotMove(dir, !slow && flat.magnitude > 6f); return false;
        }

        void Shot(string name) { try { ScreenCapture.CaptureScreenshot(Path.Combine(shotDir, $"{++shots:000}_{name}.png")); } catch (Exception x) { Debug.LogWarning("bot: no screenshot: " + x.Message); } }
        void Quit(int code, string why)
        {
            if (quitting) return; quitting = true; Debug.Log($"BOT EXIT {code} {why} t={t:0.0} errors={errors} deaths={deaths}");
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
