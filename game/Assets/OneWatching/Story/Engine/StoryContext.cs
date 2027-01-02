using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
namespace OneWatching
{
    /// <summary>
    /// The language scenes are written in. Every method that waits stops when the scene is left, and tells the autoplay bot what is expected.
    /// Parallel parts get their own context (the lambda argument): always use that one inside.
    /// </summary>
    public sealed partial class StoryContext
    {
        public readonly StoryState S; public readonly CancellationToken Token; readonly StoryRunner runner;
        internal StoryContext(StoryRunner runner, StoryState s, CancellationToken token) { this.runner = runner; S = s; Token = token; }
        StoryContext Child(CancellationToken t) => new(runner, S, t) { reel = reel };
        /** this part belongs to a tape: what it puts up is taken down when the tape is over */ List<Action> reel;

        // ---- facts
        public bool Loading => S.Loading; /** the work of this scene was done before it began (Beat.Already) */ public bool Early { get => S.Early; internal set => S.Early = value; } public Difficulty Diff => G.Game?.Difficulty ?? Difficulty.Creator; public T ByDiff<T>(T viewer, T creator, T lost) => Diff == Difficulty.Viewer ? viewer : Diff == Difficulty.Creator ? creator : lost;
        /// <summary>Nights that had ended when this one began. The first stays the first to its very end: after its ending and when one of its chapters is played again. Against the clock it is the first night for everybody.</summary>
        public int Runs => G.Game?.NightsBefore ?? 0; public bool NG => Runs > 0; /** against the clock; false again once the card is closed and he watches the ending */ public bool Speedrun => StoryState.Timed;
        public float Now => S.Now; public float Dt => S.Dt;
        public T Get<T>(string key, T fallback = default) => G.Game != null ? G.Game.Get(key, fallback) : fallback; public void Set<T>(string key, T value) => G.Game?.Set(key, value);
        /// <summary>What the player did in an earlier run, for the remarks of the second playthrough.</summary>
        public string Recall(string key) => G.Game?.Meta("last_did_" + key, "") ?? ""; public void Remember(string key, string value) => G.Game?.Set("did_" + key, value);
        public static string T(string id) => StoryState.T(id); public static bool Has(string id) => StoryState.Has(id); static bool On(string cfg) => G.Settings != null && G.Settings.On(cfg);
        /// <summary>Continue with this scene instead of the next one in order.</summary>
        public string Next { get => S.Next; set => S.Next = value; }
        /// <summary>Leave the scene now, from anywhere, also from a background part.</summary>
        public void Jump(string beatId) => runner.Redirect(beatId);
        public void OnLeave(Action a) { if (reel != null) reel.Add(a); else S.OnLeave(a); }

        // ---- places
        static readonly HashSet<string> warned = new(); [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() => warned.Clear();
        static void WarnOnce(string s) { if (warned.Add(s)) Debug.LogWarning("Story: " + s); }
        /// <summary>A named point of the layout; the world origin (with a warning) when it does not exist.</summary>
        public static Layout.Anchor At(string id) { if (G.Layout != null && G.Layout.Has(id)) return G.Layout.Get(id); WarnOnce($"anchor '{id}' is missing"); return new Layout.Anchor { Id = id }; }
        public static Vector3 Pos(string id) => At(id).Pos; public static Vector3 Up(string id, float h) => At(id).Pos + Vector3.up * h;
        public Vector3 Me => G.Player != null && G.Player.Transform ? G.Player.Transform.position : Vector3.zero; public string Room => G.World?.RoomAt(Me) ?? "";
        public bool Near(Vector3 p, float r) { var d = Me - p; float y = Mathf.Abs(d.y); d.y = 0; return y < 1.8f && d.sqrMagnitude < r * r; } public bool Near(string anchor, float r) => Near(Pos(anchor), r);
        public bool Looking(Vector3 p, float halfAngle) => G.Player != null && G.Player.InGaze(p, halfAngle);

        // ---- waiting
        /// <summary>One frame. While he watches a tape, whatever does not belong to it stands still: two scenes never speak at once.</summary>
        public Awaitable Frame() => S.Reel == null || S.Reel == reel ? Awaitable.NextFrameAsync(Token) : Held();
        async Awaitable Held() { do await Awaitable.NextFrameAsync(Token); while (S.Reel != null && S.Reel != reel); }
        async Awaitable Hold(float seconds) { for (float t = 0; t < seconds; t += S.Dt) await Frame(); }
        /// <summary>Game seconds. Stands still while paused, follows Time.timeScale.</summary>
        public Awaitable Wait(float seconds) => Hold(seconds);
        public Awaitable Wait(float min, float max, [System.Runtime.CompilerServices.CallerMemberName] string who = null, [System.Runtime.CompilerServices.CallerLineNumber] int line = 0) => Hold(Roll(who + line, min, max));
        /// <summary>Against the clock a part he stands through runs forward. This one does not: the hug is three seconds for everybody.</summary>
        public async Awaitable Stand(float seconds) { S.Steady++; try { await Wait(seconds); } finally { S.Steady = Mathf.Max(0, S.Steady - 1); } }
        /// <summary>A number the night draws: the same seed, the same scene and the same topic give the same row of numbers, whatever happens elsewhere. Never UnityEngine.Random in a scene.</summary>
        public float Roll(string topic, float min, float max) => Rng.Tonight(topic, S.Draw(topic)).Range(min, max);
        /// <returns>false when the time ran out first</returns>
        public async Awaitable<bool> Until(Func<bool> cond, float timeout = float.MaxValue) { float t = 0; if (cond()) { if (Spins()) await Frame(); return true; } while (!cond()) { if (t >= timeout) return false; await Frame(); t += S.Dt; } return true; }
        static int spinAt, spins; /** a loop that only waits for what is already so never lets the picture go on, and fills the memory until the game dies: it gets its frame, and the log says so once */ static bool Spins() { if (spinAt != Time.frameCount) { spinAt = Time.frameCount; spins = 0; } if (++spins < 3000) return false; if (spins == 3000) Debug.LogWarning("A scene runs in a circle without a frame: " + G.Story?.CurrentBeat); return true; }
        /// <summary>True for a total of some seconds; short slips only cost a little.</summary>
        public async Awaitable Sustain(Func<bool> cond, float seconds, Action<float> progress = null, float drain = 1.5f) { var m = new HoldMeter(seconds, drain); while (!m.Tick(cond(), S.Dt)) { progress?.Invoke(m.K); await Frame(); } progress?.Invoke(1f); }
        public async Awaitable EnterRoom(string room, string goAnchor = null) { using var g = Goal("goto", goAnchor ?? room, goAnchor != null ? Pos(goAnchor) : G.Layout != null && G.Layout.Rooms.TryGetValue(room, out var r) ? r.Center : Me, 1.2f); await Until(() => Room == room); }
        /// <summary>No input for some seconds.</summary>
        public Awaitable<bool> Idle(float seconds, float timeout = float.MaxValue) => Until(() => GameInput.IdleSeconds >= seconds, timeout);
        public async Awaitable LookAt(Vector3 p, float seconds = 0.4f, float halfAngle = 20f, float timeout = float.MaxValue) { using var g = Goal("look", null, p, halfAngle); var m = new HoldMeter(seconds, 1f); await Until(() => m.Tick(Looking(p, halfAngle), S.Dt), timeout); }
        public async Awaitable LookAway(Func<Vector3> p, float seconds, float halfAngle = Gaze.MannequinHalfAngle, float timeout = float.MaxValue) { using var g = Goal("look_away", null, p(), halfAngle); var m = new HoldMeter(seconds, 1f); await Until(() => m.Tick(G.Player == null || G.Player.GazeAngle(p()) > halfAngle, S.Dt), timeout); }

        // ---- side by side
        sealed class Join { public int First = -1, Running; public Exception Error; }
        static async void RunArm(Func<StoryContext, Awaitable> body, StoryContext c, Join j, int i)
        {
            try { await body(c); if (j.First < 0) j.First = i; } catch (OperationCanceledException) { } catch (Exception e) { j.Error ??= e; } finally { j.Running--; }
        }
        /// <summary>Plays all parts at the same time and waits for the last one.</summary>
        public async Awaitable Together(params Func<StoryContext, Awaitable>[] parts)
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(Token); var c = Child(cts.Token); var j = new Join { Running = parts.Length };
            for (int i = 0; i < parts.Length; i++) RunArm(parts[i], c, j, i);
            while (j.Running > 0) { if (j.Error != null) { cts.Cancel(); break; } await Frame(); }
            Token.ThrowIfCancellationRequested(); if (j.Error != null) throw new Exception("story part failed", j.Error);
        }
        /// <summary>The first part to finish ends the others. Returns its index.</summary>
        public async Awaitable<int> Race(params Func<StoryContext, Awaitable>[] parts)
        {
            var cts = CancellationTokenSource.CreateLinkedTokenSource(Token); var c = Child(cts.Token); var j = new Join { Running = parts.Length };
            for (int i = 0; i < parts.Length && j.First < 0; i++) RunArm(parts[i], c, j, i);
            while (j.First < 0 && j.Error == null && j.Running > 0) await Frame();
            cts.Cancel(); await Frame(); if (j.Running == 0) cts.Dispose();
            Token.ThrowIfCancellationRequested(); if (j.Error != null) throw new Exception("story part failed", j.Error); return j.First;
        }
        /// <summary>Runs beside the scene until the scene is left. Must not be needed for it to finish.</summary>
        public async void Beside(Func<StoryContext, Awaitable> body)
        {
            try { await body(this); } catch (OperationCanceledException) { } catch (Exception e) { Debug.LogException(e); }
        }
        /// <summary>Beside, but the caller can end it.</summary>
        public IDisposable BesideUntil(Func<StoryContext, Awaitable> body) { var cts = CancellationTokenSource.CreateLinkedTokenSource(Token); Child(cts.Token).Beside(body); return new Ender { Cts = cts }; }
        sealed class Ender : IDisposable { public CancellationTokenSource Cts; public void Dispose() { Cts?.Cancel(); Cts = null; } }
        /// <summary>Things that happen at given seconds from now, beside the scene.</summary>
        public void Timeline(params (float at, Action what)[] steps) => Beside(async c => { float t0 = c.Now; foreach (var (at, what) in steps) { while (c.Now - t0 < at) await c.Frame(); what(); } });

        // ---- goals
        public readonly struct GoalScope : IDisposable { readonly StoryState s; readonly BotGoal g; public GoalScope(StoryState s, BotGoal g) { this.s = s; this.g = g; s.Push(g); } public void Dispose() => s?.Pop(g); }
        public GoalScope Goal(string kind, string id = null, Vector3 target = default, float radius = 1f) => new(S, new BotGoal { Kind = kind, Id = id, Target = target, Radius = radius });

        // ---- objective
        /// <summary>at = marker position (Viewer only). hint = the same sentence with one more concrete word, after four minutes.</summary>
        public void Objective(string textId, string at = null, string hint = null) => S.Objective(S.Beat.Prefix, textId, at != null && G.Layout != null && G.Layout.Has(at) ? Pos(at) : null, hint);
        public void ObjectiveAt(string textId, Vector3 at, string hint = null) => S.Objective(S.Beat.Prefix, textId, at, hint);
        public void Done() => S.ObjectiveDone(); public void Tasks(params (string id, string text, bool done)[] list) => S.Tasks(list);
    }
}
