using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
namespace OneWatching
{
    // What the player does.
    public sealed partial class StoryContext
    {
        /// <summary>Walk to a point.</summary>
        public async Awaitable Go(string anchor, float radius = 1.7f, float timeout = float.MaxValue) { var p = Pos(anchor); using var g = Goal("goto", anchor, p, radius); await Until(() => Near(p, radius), timeout); }
        public async Awaitable Go(Vector3 p, float radius = 1.7f, float timeout = float.MaxValue) { using var g = Goal("goto", null, p, radius); await Until(() => Near(p, radius), timeout); }

        /// <summary>A prompt at a point. Disposed with the scene; dispose it earlier to take it away.</summary>
        public StorySpot Spot(string id, Vector3 point, string prompt, Action<StorySpot> used = null, float hold = 0f, float range = 2.2f, bool once = true, Func<bool> when = null)
        {
            var s = new StorySpot(id, () => point, () => T(prompt)) { HoldSeconds = hold, Range = range, Used = used, Once = once, When = when }.Add(); OnLeave(s.Dispose); return s;
        }
        public StorySpot Spot(string id, string anchor, string prompt, Action<StorySpot> used = null, float hold = 0f, float range = 2.2f, bool once = true, Func<bool> when = null, float height = 1.05f, float forward = 0.55f)
        { var a = At(anchor); return Spot(id, a.Pos + Vector3.up * height + a.Forward * forward, prompt, used, hold, range, once, when); }
        /// <summary>Waits until a spot is used.</summary>
        public async Awaitable Use(StorySpot s) { int n = s.Uses; using var g = Goal("interact", s.Id, s.Focus, s.Range); await Until(() => s.Uses > n); }
        public async Awaitable Interact(string id, string anchor, string prompt, float hold = 0f, float range = 2.2f) { using var s = Spot(id, anchor, prompt, null, hold, range); await Use(s); }
        /// <summary>A verb without a place: the prompt follows the view.</summary>
        public StorySpot Verb(string id, string prompt, Action<StorySpot> used, bool once = false, Func<bool> when = null) { var s = new StorySpot(id, InFront, () => T(prompt)) { Range = 60f, Anywhere = true, Used = used, Once = once, When = when }.Add(); OnLeave(s.Dispose); return s; }
        /// <summary>Pick up a prop: it disappears from the world and lands in the bag.</summary>
        public async Awaitable Pick(string item, string propId, string anchor, string prompt)
        {
            var go = G.World?.Prop(propId); using var s = go ? Spot(item, go.transform.position + Vector3.up * 0.15f, prompt) : Spot(item, anchor, prompt); await Use(s);
            G.Audio?.Sfx("item_pick", s.Focus); if (go) G.World.Despawn(propId); G.Game?.AddItem(item); S.Progress();
        }
        /// <summary>[Film] was pressed. Works in every view: it starts and it stops.</summary>
        public async Awaitable<bool> FilmPress(float timeout = float.MaxValue) { int n = S.FilmPresses; using var g = Goal("press", "Film"); return await Until(() => S.FilmPresses > n, timeout); }
        /// <summary>Keep something in the picture.</summary>
        public async Awaitable Frame(Vector3 point, float seconds, float halfAngle = 16f, Func<bool> also = null, Action<float> progress = null) { using var g = Goal("look", null, point, halfAngle * 0.5f); await Sustain(() => G.Player != null && G.Player.GazeAngle(point) < halfAngle && (also == null || also()), seconds, progress); }
        public async Awaitable HideIn(string hideId) { using var g = Goal("hide", hideId, Pos(hideId), 1.2f); await Until(() => G.Player?.HidingIn == hideId); }
        public async Awaitable BreathSet() { int n = S.BreathSets; using var g = Goal("breathe"); await Until(() => S.BreathSets > n); }
        /// <summary>Two to four options (line ids). Returns the index; the fallback when time runs out.</summary>
        public async Awaitable<int> Choose(string[] options, float timeout = 0f, int fallback = 0)
        {
            var text = new string[options.Length]; for (int i = 0; i < text.Length; i++) text[i] = T(options[i]);
            using var g = Goal("choose", string.Join("|", options)); if (G.UI == null) return fallback; int r = await G.UI.Choose(text, timeout, Token); return r < 0 || r >= options.Length ? fallback : r;
        }
        /// <summary>Plays a repair until it is solved. Interrupted games can be picked up again where they stand.</summary>
        /// <param name="more">code, wire ends and co-op options for the repair; level, anchor and seed are filled in here</param>
        public async Awaitable<MinigameResult> Fix(MinigameKind kind, string anchor, int level = 1, string prompt = "story_ui_open_panel", bool walkUp = true, Action<MinigameArgs> more = null)
        {
            while (true)
            {
                if (walkUp) await Interact("fix_" + anchor, anchor, prompt); var r = await PlayOnce(kind, anchor, level, more: more); if (r.Ok) return r; await Wait(0.4f);
            }
        }
        public async Awaitable<MinigameResult> PlayOnce(MinigameKind kind, string anchor, int level = 1, int seed = 0, bool interruptible = true, Action<MinigameArgs> more = null)
        {
            if (G.Minigames == null) { WarnOnce("no minigame module: treated as solved"); return new MinigameResult { Ok = true }; }
            using var g = Goal("minigame", kind.ToString(), anchor != null ? Pos(anchor) : Me); var args = new MinigameArgs { Level = level, Anchor = anchor, Seed = seed != 0 ? seed : G.Game?.Mode == GameMode.Speedrun ? Mathf.Max(1, Rng.Tonight("repair", S.Draw("repair")).Seed) : 1 + Runs * 7, Interruptible = interruptible }; more?.Invoke(args); return await G.Minigames.Play(kind, args, Token);
        }

        // ---- body
        /// <summary>Takes control away until disposed or the scene ends. While the story does the walking the player may run the tape forward with [Skip].</summary>
        /// <param name="play">he still plays, only with other controls (scooter, cabinet): no fast forward, the clock of a speedrun runs</param>
        public IDisposable Freeze(string reason, bool play = false) { G.Player?.Lock(reason); if (!play) S.Frozen++; var f = new Unfreeze { Reason = reason, S = play ? null : S }; OnLeave(f.Dispose); return f; }
        sealed class Unfreeze : IDisposable { public string Reason; public StoryState S; public void Dispose() { if (Reason != null) G.Player?.Unlock(Reason); Reason = null; if (S != null) S.Frozen = Mathf.Max(0, S.Frozen - 1); S = null; } }
        public void Anim(string clip, float fade = 0.2f) => G.Player?.PlayAnim(clip, fade);
        /// <summary>The camera drifts towards something interesting. The player can pull away.</summary>
        public void Glance(Vector3 at, float strength = 0.35f, float seconds = 1.6f) { if (G.Player != null) G.Player.SoftLook(S.Point("glance", at, Quaternion.identity), Vector3.zero, strength, seconds); }

        /// <summary>When the player wanders far from what the scene is about, he says so himself, now and then. Nothing closes, nothing stops him: the mall is his to look at.</summary>
        public void Fence(string rooms) => Beside(async c =>
        {
            var ok = new HashSet<string>(rooms.Split(' ', StringSplitOptions.RemoveEmptyEntries)); bool Home() { var r = c.Room; return r == "" || ok.Contains(r); }
            while (true) { if (Home()) { await c.Wait(0.5f); continue; } if (!await c.Until(Home, 8f)) c.Bark("bark_stray", 90f); await c.Until(Home); }
        });
        public void Allow(bool run = true, bool pose = true, bool hide = true, bool film = true, bool phone = true, bool breathe = true) => G.Player?.AllowAbilities(run, pose, hide, film, phone, breathe);

        // ---- things that stay found
        /// <summary>A flag that survives death: tapes, notes, dolls, voicemails, clips and replies.</summary>
        public void Keep<T>(string key, T value) { Set(key, value); G.Game?.Keep(key); }
        /// <summary>How far he has come in this scene. A death and the menu bring him back to here and not to its beginning; on Lost they do not.</summary>
        public void Reached<T>(string key, T value) { if (Diff == Difficulty.Lost || EqualityComparer<T>.Default.Equals(Get(key, default(T)), value)) return; Keep(key, value); G.Game?.Remember(); }
        /// <summary>Night film spot from the table (beat sheet 9.5). The player module times the clip and pays the reward.</summary>
        /// <param name="from">where one has to stand for it, if it is not simply near by</param>
        public void Clip(string id, Func<Vector3> where, float halfAngle = 20f, float range = 14f, Vector3? from = null)
        {
            var d = StoryTables.Clip(id); FilmSpots.Add(new FilmSpot { Id = id, Position = where, PeakLive = d.Live, Views = d.Views, HalfAngle = halfAngle, Range = range, From = from }); OnLeave(() => FilmSpots.Remove(id));
        }
    }
}
