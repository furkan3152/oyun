using UnityEngine;
using UnityEngine.UIElements;
namespace OneWatching
{
    /// <summary>The cabinet that wakes up in c1.05: "HOLD STILL" on its own little screen, and large in front of the player while he plays.</summary>
    public sealed class CabinetScreen
    {
        readonly StoryContext c; readonly HoldStillGame game; readonly Texture2D tex; readonly Color32[] px = new Color32[HoldStillGame.W * HoldStillGame.H]; float redraw; bool on;
        public CabinetScreen(StoryContext c)
        {
            this.c = c; game = new HoldStillGame(1996 + c.Runs, c.NG); tex = new Texture2D(HoldStillGame.W, HoldStillGame.H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "HoldStill" };
            c.OnLeave(() => { G.World?.SetScreen("arcade_cabinet", null); Object.Destroy(tex); }); c.Beside(async b => { while (true) { if (on) Tick(b); await b.Frame(); } });
        }
        public void Show(bool on) { this.on = on; G.World?.SetScreen("arcade_cabinet", on ? tex : null); }
        void Tick(StoryContext b)
        {
            var before = game.State; bool warned = game.Warning; float move = Mathf.Max(Mathf.Abs(GameInput.Move.x), GameInput.Held(GameAction.Interact) ? 1f : 0f); if (G.Game?.Cmd != null && G.Game.Cmd.Autoplay) move = game.Warning || game.Watching ? 0f : 1f;
            game.Tick(playing ? move : 0f, b.Dt); if (playing) { if (game.State != before) b.SfxAt(game.State == HoldStillGame.Phase.Caught ? "arcade_caught" : game.State == HoldStillGame.Phase.Won ? "arcade_won" : "arcade_blip", "arcade_cabinet"); else if (game.Warning && !warned) b.SfxAt("arcade_turn", "arcade_cabinet"); }
            if ((redraw -= b.Dt) > 0f) return; redraw = 1f / 20f; game.Draw(px, StoryContext.T); tex.SetPixels32(px); tex.Apply(false);
        }
        bool playing;
        /// <summary>One round: until he reaches the lens, or two minutes of being seen.</summary>
        public async Awaitable Play()
        {
            VisualElement area = G.UI?.OpenMinigame(StoryContext.T("c1_05_cab_hold"), StoryContext.T("story_ui_cabinet_hint"));
            if (area != null) { var img = new Image { image = tex, scaleMode = ScaleMode.ScaleToFit }; img.style.flexGrow = 1; img.style.width = Length.Percent(100); img.style.height = Length.Percent(100); area.Add(img); }
            using var g = c.Goal("minigame", "hold_still"); try { c.SfxAt("arcade_coin", "arcade_cabinet"); playing = true; game.Insert(); await c.Until(() => game.State == HoldStillGame.Phase.Table, 120f); playing = false; await c.Wait(3.4f); } finally { playing = false; if (area != null) G.UI?.CloseMinigame(); }
        }
    }
}
