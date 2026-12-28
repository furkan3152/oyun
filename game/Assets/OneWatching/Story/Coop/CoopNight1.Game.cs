using System;
using UnityEngine;
using UnityEngine.UIElements;
namespace OneWatching
{
    // co1.04: the figures' rule, learned by being one. Then four flashes, and a picture that is cut the wrong way.
    public sealed partial class CoopNight1
    {
        static readonly Vector3 OnStage = P(1.45f, 5.34f, -22.75f), Mat = P(2.3f, 5f, -17.9f), WatchFrom = P(2.1f, 5f, -14.6f); static readonly float[] ways = new float[2];
        static Beat Game()
        {
            float met = 0f, came = 0f; bool even = false; float Way(int who) => ways[who];
            PairStep Round(int mover, bool extra) { float began = 0f, far = 0f; return new PairStep { Enter = c => { began = c.Now; far = 0f; Wipe(c, "seen"); if (!extra || even) c.Objective("co1_02_ui_01"); }, Danny = c => Turn(c, mover, !extra || even), Zoe = c => Turn(c, mover, !extra || even), Over = c => { if (!Pair || extra && !even) return true; if (c.Now - began > 5f) far = Mathf.Max(far, StatueGame.Along(Feet(mover), OnStage, Mat)); return c.Now - began > StatueGame.Round + 5f || far > StatueGame.Way - .35f; }, Done = (c, night) => { if (Pair && (!extra || even)) ways[mover] = extra ? ways[mover] + far : far; } }; }
            var second = Round(0, false); var kept = second.Done; second.Done = (c, night) => { kept(c, night); even = Pair && StatueGame.Winner(Way(0), Way(1)) == 0; }; var last = Round(0, true); var closing = last.Done;
            last.Done = (c, night) => { closing(c, night); int w = Pair ? StatueGame.Winner(Way(0), Way(1)) : 0; night.Set(M, w); night.Set(N, 1 + Mathf.RoundToInt(Mathf.Min(Way(0), 9.9f) * 10f) * 100 + Mathf.RoundToInt(Mathf.Min(Way(1), 9.9f) * 10f)); night.Set(Seeks, 1 + StatueGame.Seeker(w)); };
            return new PairBeat
            {
                Id = "co1.04_best_of_three", Building = "c1.09", Setup = GameSetup, End = c => { Num(c, N, 0); Num(c, M, 0); },
                Steps = new[]
                {
                    new PairStep { Enter = c => { met = 0f; ways[0] = ways[1] = 0f; even = false; if (Pair) c.Objective("co1_02_ui_01", "play_stage"); }, Danny = ToTheStage, Zoe = ToTheStage, Over = c => !Pair || All(StoryContext.Pos("play_stage"), 7f) || (Any(StoryContext.Pos("play_stage"), 7f) ? (met += c.Dt) > 60f : (met += c.Dt * .5f) > 60f) },
                    Round(1, false), second, Round(1, true), last,
                    Scene(null, Result),
                    new PairStep { Enter = c => { came = 0f; c.Objective("co1_03_ui_01", "photo_booth"); }, Danny = ToTheBooth, Zoe = ToTheBooth, Over = c => All(StoryContext.Pos("photo_booth"), 2.2f) || (came += c.Dt * (Any(StoryContext.Pos("photo_booth"), 2.2f) ? 3f : 1f)) > 180f },
                    Scene("co1_03_ui_01", Booth, done: (c, night) => night.Set(Strip, 1))
                }
            };
        }
        static void GameSetup(StoryContext c, int step) { c.Stage(new Stage { At = step < 6 ? "play_door" : "photo_booth", Light = LightPreset.ClosedNight, Music = MusicState.NightFun, Viewers = 36 }); c.Allow(); Lay(c); }
        static async Awaitable ToTheStage(StoryContext c) { if (!Pair) return; using var go = c.Goal("goto", "play_stage", WatchFrom, 1.5f); await c.Until(() => false); }
        static async Awaitable ToTheBooth(StoryContext c) { using var go = c.Goal("goto", "photo_booth", StoryContext.Pos("photo_booth"), 1f); await c.Until(() => false); }

        /// <summary>One turn. Whoever stands on the stage moves himself; whether he was seen is said by the machine of the one who looks.</summary>
        static async Awaitable Turn(StoryContext c, int mover, bool on)
        {
            if (!Pair || !on) return; await c.Wait(.2f); bool me = mover == Mine; int heard = 0; Vector3 place = me ? OnStage : WatchFrom; if (Flat(c.Me, place) > 1.2f) await c.Fade(1f, .25f); if (Flat(c.Me, place) > .4f) G.Player?.Teleport(place, Yaw(place, me ? Mat : OnStage)); await c.Fade(0f, .3f);
            G.UI?.Toast(Named(me ? "co1_04_ui_01" : "co1_04_ui_02"), 6f); if (me) { c.Anim("pose_finger_guns", .3f); c.Allow(run: false, hide: false); } c.OnLeave(() => c.Allow()); await c.Wait(3.5f); c.Sfx("glass_tap", StoryContext.Up("play_stage", 1f), .5f); var game = new StatueGame();
            using var goal = me ? c.Goal("goto", "first_mat", Mat, .5f) : c.Goal("look_away", null, OnStage + Vector3.up, 1f);
            while (true)
            {
                if (!me && game.Judge(c.Dt, Sees(Mine, Chest(mover), 20f), Him.Speed)) { Tell(c, "seen", game.Caught.ToString()); }
                if (int.TryParse(Told(c, 1 - mover, "seen"), out int n) && n > heard)
                {
                    heard = n; if (n == 1) c.Beside(b => Bark(b, mover == 0 ? new[] { "co1_04_zoe_01", "co1_04_danny_01", "co1_04_zoe_02" } : new[] { "co1_04_danny_02", "co1_04_zoe_03" })); else c.Sfx("glass_tap", StoryContext.Up("play_stage", 1f), .5f, 1.3f);
                    if (me) { await c.Fade(1f, .2f); G.Player?.Teleport(OnStage, Yaw(OnStage, Mat)); c.Sfx("mannequin_scrape", OnStage, .3f); await c.Fade(0f, .3f); }
                }
                await c.Frame();
            }
        }
        static async Awaitable Result(StoryContext c)
        {
            if (!Pair) return; c.Allow(); int s = Mathf.Max(0, c.Two.Num(N) - 1), w = c.Two.Num(M); string M1(int d) => (d / 10f).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " m"; G.UI?.Toast(StoryContext.T("co1_02_ui_02").Replace("{a}", M1(s / 100)).Replace("{b}", M1(s % 100)), 6f); c.Viewers(41, 3f); await c.Wait(1f);
            if (w == 1) await Bark(c, "co1_02_danny_01"); else if (w == 2) await Bark(c, "co1_02_zoe_01", "co1_02_danny_02"); await c.Wait(1f);
        }

        static async Awaitable Booth(StoryContext c)
        {
            Vector3 bench = StoryContext.Pos("photo_booth_inside"), up = bench + Vector3.up * 1.4f; await c.Fade(1f, .25f); G.Player?.Teleport(bench + Vector3.right * (!Pair ? 0f : Mine == 0 ? -.27f : .27f), StoryContext.At("photo_booth_inside").Yaw); c.Sfx("curtain_close", up, .6f); await c.Fade(0f, .4f); const string flash = "booth_flash"; c.OnLeave(() => PlanLamps.Set(flash, 0f));
            using (c.Cage(bench, .5f)) using (c.Goal("wait"))
            {
                c.Allow(run: false, hide: false); await c.Wait(1f); c.Beside(b => Bark(b, "co1_03_zoe_01", "co1_03_danny_01")); await c.Wait(3f);
                for (int i = 0; i < 4; i++) { c.Sfx("booth_flash", up); if (On(Cfg.ReduceFlicker)) { PlanLamps.Set(flash, .25f); await c.Fade(.15f, .2f); } else { PlanLamps.Set(flash, 1f); if (G.UI != null) await G.UI.Fade(.8f, 0f, c.Token, Color.white); } await c.Fade(0f, .45f); PlanLamps.Set(flash, 0f); await c.Wait(.9f); }
            }
            c.Allow(); await c.Fade(1f, .25f); var front = StoryContext.At("photo_booth"); G.Player?.Teleport(front.Pos + Vector3.right * (Mine == 0 ? -.5f : .5f), front.Yaw + 180f); await c.Fade(0f, .4f); c.Sfx("booth_print", up + Vector3.down * .5f); await c.Wait(2.2f); c.Sfx("paper_slide", up + Vector3.down * .5f, .8f);
            if (G.Game != null && G.Game.ItemCount("photo_strip") == 0) G.Game.AddItem("photo_strip"); await Half(c);
        }
        /// <summary>The cutter is out of line: everybody gets the half with the other one's shoulder on it.</summary>
        static async Awaitable Half(StoryContext c)
        {
            var area = G.UI?.OpenMinigame("", ""); if (area == null) { await c.Wait(2f); return; } c.OnLeave(() => G.UI?.CloseMinigame());
            var row = new VisualElement { pickingMode = PickingMode.Ignore }; row.style.flexDirection = FlexDirection.Column; row.style.alignItems = Align.Center; row.style.justifyContent = Justify.Center; row.style.height = Length.Percent(100f); area.Add(row);
            for (int i = 1; i <= 4; i++) { var tex = AssetCatalog.Get<Texture2D>("photo_strip_" + i); if (!tex) continue; float h = 215f, w = h * tex.width / tex.height; var cut = new VisualElement { pickingMode = PickingMode.Ignore }; cut.style.width = w * .5f; cut.style.height = h; cut.style.marginBottom = 4f; cut.style.overflow = Overflow.Hidden; var img = new Image { image = tex, scaleMode = ScaleMode.StretchToFill, pickingMode = PickingMode.Ignore }; img.style.position = Position.Absolute; img.style.width = w; img.style.height = h; img.style.left = Mine == 0 ? -w * .5f : 0f; cut.Add(img); row.Add(cut); }
            await c.Until(() => Kit.AnyKey(), Kit.Bot ? 2f : 7f); G.UI?.CloseMinigame();
        }
    }
}
