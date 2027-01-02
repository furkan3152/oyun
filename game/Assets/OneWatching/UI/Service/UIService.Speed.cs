// The page of the clock, the card at its end, and the one folder in which this game keeps pictures.
using System;
using System.IO;
using System.Threading;
using UnityEngine;
using OneWatching.UI;
namespace OneWatching
{
    public sealed partial class UIService
    {
        // ---- speedrun: what is chosen stays chosen until something else is
        SpeedPlan plan; bool planned;
        void Speedrun()
        {
            var g = G.Game; if (g == null) return; if (!planned) { planned = true; plan = new SpeedPlan { Goal = g.Meta("speed_goal", SpeedPlan.Goals[0]), Any = g.Meta("speed_any", false) }; } SpeedPage p = null;
            p = Push(new SpeedPage(plan, (Difficulty)Mathf.Clamp(g.Meta("last_difficulty", 1), 0, 2), (goal, d, any) => G.Modes?.SpeedBest(goal, d, any) ?? 0f, id =>
            {
                plan = p.Plan; switch (id)
                {
                    case "go":
                        g.SetMeta("last_difficulty", (int)p.Level); g.SetMeta("speed_goal", plan.Goal); g.SetMeta("speed_any", plan.Any); if (G.Modes != null) G.Modes.Plan = plan; var level = p.Level; Leave(() => g.NewRun(GameMode.Speedrun, level, plan.Chapter > 0 ? Beats.ChapterStart(plan.Chapter) : null)); break;
                    case "seed": Push(new EntryPage(T.S("sr_seed"), T.S("sr_seed_help"), "0123456789", 1, 6, false, "", s => { if (int.TryParse(s, out int n) && n > 0) { p.Plan.Seed = n; p.Build(); } })); break;
                    case "rules": Push(new SpeedRulesPage()); break;
                }
            }), () => { if (p != null) plan = p.Plan; });
        }
        /// <summary>The quickest way out of this night so far, whatever the difficulty.</summary>
        static float BestRun() { float b = 0f; if (G.Modes != null) foreach (Difficulty d in Enum.GetValues(typeof(Difficulty))) foreach (bool any in new[] { false, true }) { float t = G.Modes.SpeedBest(SpeedPlan.Goals[0], d, any); if (t > 0f && (b == 0f || t < b)) b = t; } return b; }

        // ---- pictures that the player asked for. Only here, without a date of the computer in them, and the way to them is shown only when somebody wants to see it
        static string PictureFolder => Path.Combine(GameState.DataRoot, "pictures");
        static bool SavePicture(Texture2D t, string kind)
        {
            try { Directory.CreateDirectory(PictureFolder); int n = 1; string f; do f = Path.Combine(PictureFolder, $"{kind}_{n++:000}.png"); while (File.Exists(f)); File.WriteAllBytes(f, t.EncodeToPNG()); return true; }
            catch (Exception x) when (x is IOException or UnauthorizedAccessException) { Debug.LogWarning("UI: could not save the picture: " + x.GetType().Name); return false; }
        }
        async void SaveCard(SpeedCardPage p)
        {
            Texture2D shot = null; p.Still(true); hud.Toast(null, 0f);
            try { await Awaitable.NextFrameAsync(destroyCancellationToken); await Awaitable.EndOfFrameAsync(destroyCancellationToken); shot = ScreenCapture.CaptureScreenshotAsTexture(); } catch (OperationCanceledException) { return; } finally { p.Still(false); }
            bool ok = shot != null && SavePicture(shot, "card"); if (shot != null) Destroy(shot); if (ok) Click("phone_photo"); p.Saved(ok);
        }
    }
}
