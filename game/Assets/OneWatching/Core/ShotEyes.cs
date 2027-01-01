using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
namespace OneWatching
{
    /// <summary>More pictures for whoever reviews the night: "-autoplay -shotdir x -shoteyes". The unattended player walks past most of what shall frighten, so this turns the picture (not him) for three frames to whatever stands near him and can be seen:
    /// he, a figure that hunts, whoever looks at him in secret. Besides: every death in steps, every repair game, the inside of every hiding place. The clock nearly stands still meanwhile, nobody notices being looked at.</summary>
    [ServiceProvider(1001), DefaultExecutionOrder(950)]
    public sealed class ShotEyes : MonoBehaviour
    {
        const float Near = 15f, Again = 3f, Draws = 3, Slow = .02f; const int PerThing = 3, PerDeath = 16;
        string dir, file, beat = "", hidIn; int shots, left, deaths, dead; float t, was = 1f, next, deadAt, hideAt, gameAt; bool aims, games; Vector3 at; readonly Dictionary<string, int> seen = new();

        void Awake()
        {
            dir = GameState.Args.Str("shotdir"); if (!GameState.Args.Autoplay || dir == null || !GameState.Args.Has("shoteyes")) { enabled = false; Destroy(this); return; }
            Directory.CreateDirectory(dir); Ev.BeatStarted += OnBeat; Ev.PlayerDied += OnDeath; Ev.PlayerRevived += OnBack;
        }
        void OnDestroy() { Ev.BeatStarted -= OnBeat; Ev.PlayerDied -= OnDeath; Ev.PlayerRevived -= OnBack; }
        void OnBeat(string id) { beat = id; } void OnDeath(string cause) { deaths++; dead = PerDeath; deadAt = t + .1f; } void OnBack() => dead = 0;

        void LateUpdate()
        {
            var p = G.Player; t += Time.deltaTime; if (p == null || !p.Transform || !p.Cam) return;
            if (left > 0) { Draw(p); return; } if (left == 0) { left = -1; if (Time.timeScale == Slow) Time.timeScale = was; }
            if (dead > 0) { if (t >= deadAt) { dead--; deadAt = t + .55f; Take(p, $"{beat}_death{deaths}"); } return; }
            bool play = G.Minigames is { Active: true }; if (play != games) { games = play; gameAt = play ? t + .25f : -1f; } if (gameAt > 0f && t >= gameAt) { gameAt = gameAt + 2f; if (Count(beat + "game") <= 4) { Take(p, beat + "_game"); return; } }
            if (p.HidingIn != hidIn) { hidIn = p.HidingIn; hideAt = hidIn == null ? -1f : t + 1.2f; } if (hideAt > 0f && t >= hideAt) { hideAt = -1f; Take(p, $"{beat}_in_{hidIn}"); return; }
            if (t < next || p.Dead || p.CameraTaken || p.View != ViewMode.First || G.Game is null or { Busy: true } || G.Enemies == null || G.World == null) return; next = t + .25f;
            if (Close(p, G.Enemies.Peeky, 1.9f, G.Enemies.Peeky is { State: not PeekyState.Dormant }, "he")) return;
            foreach (var m in G.Enemies.Mannequins) if (Close(p, m, 1.5f, m.Id.StartsWith("glimpse") || m.State is not (MannequinState.Prop or MannequinState.Seated), m.Id.StartsWith("glimpse") ? m.Id : "figure")) return;
        }
        int Count(string k) => seen[k] = seen.TryGetValue(k, out int n) ? n + 1 : 1;
        bool Close(IPlayer p, IActor a, float head, bool counts, string what)
        {
            if (!counts || a == null || !a.Transform || !a.Visible) return false; var pos = a.Transform.position + Vector3.up * head; float d = (pos - p.EyePos).magnitude; if (d > Near || d < .4f) return false;
            bool peeps = a.PoseName is { } pose && pose.StartsWith("glimpse"); string key = beat + what + (peeps ? "peeps" : "") + (d < 3f ? "0" : d < 7f ? "1" : "2"); if (seen.TryGetValue(key, out int n) && n >= PerThing) return false;
            if (!G.World.CanSee(p.EyePos, pos) && !G.World.CanSee(p.EyePos, a.Transform.position + Vector3.up * (head * .6f))) return false;
            Count(key); next = t + Again; at = a.Transform.position + Vector3.up * (head * .85f); Take(p, $"{beat}_{(peeps ? "peep" : what)}_{d:0}m", true); return true;
        }
        void Take(IPlayer p, string n, bool aim = false) { file = n; aims = aim; left = (int)Draws; was = Time.timeScale; Draw(p); }
        void Draw(IPlayer p)
        {
            OnDemandRendering.renderFrameInterval = 1; if (Time.timeScale > Slow) { was = Time.timeScale; Time.timeScale = Slow; } var c = p.Cam.transform;
            if (aims) c.rotation = Quaternion.LookRotation(at - c.position);
            if (--left == 0) ScreenCapture.CaptureScreenshot(Path.Combine(dir, $"e{++shots:000}_{file}_t{(int)t}.png"));
        }
    }
}
