using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // The phone, the doors, the booth.
    public sealed partial class Ch1
    {
        // ---- c1.07 : "Hey. It's ready."
        static void DinnerSetup(StoryContext c)
        {
            if (c.Loading && c.Get("dinner_return", false)) { if (G.Game != null) G.Game.HoldBlack = true; } // he is still at the table
            Day(c, c.Get("dinner_return", false) ? "spawn_main" : "atrium_center"); G.World?.AddLamp("sunset", StoryContext.Up("main_doors", 2.4f) - StoryContext.At("main_doors").Forward * 1.5f, StoryContext.At("spawn_main").Forward + Vector3.down * 0.35f, new Color(1f, 0.52f, 0.2f), 1.4f, 26f, 70f); c.OnLeave(() => G.World?.RemoveLamp("sunset"));
        }
        static async Awaitable Dinner(StoryContext c)
        {
            bool back = c.Get("dinner_return", false);
            if (back)
            {
                // Continue, after the first ending: a fork goes down in the dark
                c.Set("dinner_return", false); await c.Fade(1f, 0f); c.Rec(false); G.UI?.Hud(false); await c.Wait(0.8f); c.Sfx("fork_down"); await c.Wait(1.4f); await c.Say("e1_danny_06"); await c.Say("e1_mom_06"); await c.Wait(1.2f); c.Sfx("door_house"); await c.Wait(2.2f);
                c.Set("mom_called", true); G.UI?.Hud(true); c.Rec(true); await c.Fade(0f, 1.6f);
            }
            else if (!c.Get("mom_called", false))
            {
                await c.Until(() => !c.S.Speaking); c.Music(MusicState.Mom, 3f); if (c.Loading) await c.Wait(2f);
                await c.Ring("c1_07_ui_03", "c1_07_ui_04", 45f); c.Set("mom_called", true); c.Sfx("phone_unlock"); c.Anim("phone_ear"); await c.Wait(0.5f); // if he lets it ring, it answers itself in his pocket: he would never not pick up
                await c.Say("c1_07_mom_01"); await c.Say("c1_07_danny_01", 0.15f); await c.Say("c1_07_mom_02"); await c.Say("c1_07_danny_02"); await c.Say("c1_07_mom_03"); await c.Say("c1_07_danny_03"); await c.Wait(0.9f); await c.Say("c1_07_mom_04"); await c.Say("c1_07_danny_04"); await c.Say("c1_07_mom_05"); await c.Wait(0.7f);
                c.Sfx("phone_hangup"); c.Anim("idle", 0.4f); c.Beside(async b => { await b.Wait(40f); b.Text("c1_07_mom_06"); }); await c.Wait(0.8f); await c.Say("c1_07_danny_05"); c.ChatAt((1f, "c1_07_chat_01"), (4.5f, "c1_07_chat_02"));
            }
            G.Enemies?.SetCrowd("mall_closing"); c.Music(MusicState.MallClosing, 4f); c.Beside(async b => { await b.Wait(2f); await b.Say("c1_07_pa_01"); await b.Wait(5f); b.Chat("c1_07_chat_03"); await b.Wait(3.5f); b.Chat("c1_07_chat_04"); await b.Wait(6f); b.Chat("c1_07_chat_05"); b.ChatLater("c1_07_chat_06", 48f); });
            c.Objective("c1_07_ui_01", "photo_booth", "c1_07_ui_02"); c.Beside(async b => { await b.Wait(70f); G.Enemies?.SetCrowd("none"); });
            await c.HideIn("hide_photo_booth"); c.Done(); await c.Wait(0.8f);
        }

        // ---- c1.08 : the guard is kind. The booth isn't
        static void ClosingSetup(StoryContext c)
        {
            c.Stage(new Stage { At = "photo_booth", View = ViewMode.Third, Light = LightPreset.Open, Music = MusicState.MallClosing, Crowd = "none", Doors = DoorPlan.Day, Rec = true, Flashlight = false, Viewers = 3 }); Mascot(false); c.Allow(pose: false);
            if (G.Player != null && G.Player.HidingIn != "hide_photo_booth") G.Player.HideIn("hide_photo_booth"); c.Spawn("booth_sign", "photo_booth_inside", "booth_sign", height: 1.5f, forward: 0.3f);
        }
        static async Awaitable Closing(StoryContext c)
        {
            c.Objective("c1_08_ui_01", null, "c1_08_ui_01_hint"); Vector3 booth = StoryContext.Pos("photo_booth"); await c.Wait(1.2f); c.Beside(async b => { await b.Say("c1_08_pa_01"); await b.Wait(0.7f); await b.Say("c1_08_pa_02"); await b.Wait(0.8f); await b.Say("c1_08_danny_01"); });
            c.ChatAt((3f, "c1_08_chat_01"), (12f, "c1_08_chat_04"), (19f, "c1_08_chat_02"), (26f, "c1_08_chat_03")); await c.Wait(4f);
            // row by row, towards him, like the first minute of the game. The music runs down with the power
            G.World?.ShutRows(booth, 14f, 0.12f, LightPreset.ClosedNight); c.Beside(async b => { for (float t = 0; t < 14f; t += b.Dt) { G.Audio?.MusicParam("detune", t / 14f); await b.Frame(); } b.Music(MusicState.None, 2f); G.Audio?.MusicParam("detune", 0f); });
            await Patrol(c, booth); c.Done(); c.Light(LightPreset.ClosedNight, 1f); await c.Wait(2.2f);

            for (int i = 0; i < 4; i++) { c.Sfx("booth_flash", booth + Vector3.up * 1.4f); if (On(Cfg.ReduceFlicker)) await c.Fade(0.15f, 0.2f); else if (G.UI != null) await G.UI.Fade(0.8f, 0f, c.Token, Color.white); await c.Fade(0f, 0.45f); await c.Wait(0.75f); }
            c.Sfx("booth_print", booth + Vector3.up); await c.Wait(1.6f); c.Chat("c1_08_chat_09"); if (G.Player?.HidingIn != null) G.Player.LeaveHiding(); await c.Say("c1_08_danny_04");
            Vector3 slot = booth + Quaternion.Euler(0, StoryContext.At("photo_booth").Yaw, 0) * new Vector3(0.75f, 0.95f, -0.9f); c.Spawn("photo_strip", slot, StoryContext.At("photo_booth").Yaw, "photo_strip"); using (var strip = c.Spot("photo_strip", slot, "story_ui_strip", null, 0f, 3f)) await c.Use(strip); G.World?.Despawn("photo_strip"); G.Game?.AddItem("photo_strip"); await Strip(c);
        }
        static bool On(string cfg) => G.Settings != null && G.Settings.On(cfg);
        /// <summary>Four pictures, one after the other. In the last one he is not looking at the lens.</summary>
        static async Awaitable Strip(StoryContext c)
        {
            using var hold = c.Freeze("strip"); c.Anim("look_at_photo"); var area = G.UI?.OpenMinigame("", "");
            try
            {
                if (area != null) { area.style.flexDirection = UnityEngine.UIElements.FlexDirection.Column; area.style.alignItems = UnityEngine.UIElements.Align.Center; }
                for (int i = 1; i <= 4; i++)
                {
                    var tex = AssetCatalog.Get<Texture2D>(i == 4 && c.NG ? "photo_strip_4_empty" : "photo_strip_" + i); if (area != null && tex) { var img = new UnityEngine.UIElements.Image { image = tex, scaleMode = ScaleMode.ScaleToFit }; img.style.height = UnityEngine.UIElements.Length.Percent(24); img.style.marginBottom = 6; area.Add(img); }
                    c.Sfx("paper_slide", null, 0.5f); await c.Wait(i == 4 ? 1.3f : 0.7f);
                }
                await c.Say("c1_08_danny_05"); await c.Wait(1.4f);
            }
            finally { if (area != null) G.UI?.CloseMinigame(); c.Anim("idle", 0.4f); }
        }

        static async Awaitable Patrol(StoryContext c, Vector3 booth)
        {
            var route = new List<string>(c.ByDiff(new[] { "atrium_center", "corridor_g_sw" }, new[] { "info_desk", "corridor_g_se", "atrium_center", "corridor_g_sw" }, new[] { "info_desk", "corridor_g_se", "corridor_g_ne", "corridor_g_nw", "corridor_g_sw" }));
            var start = StoryContext.At("spawn_main"); var guard = c.Person("guard", "guard", start.Pos, start.Yaw); float began = c.Now, whistle = 0f; int caught = 0; bool said = false, told = false; Vector3 front = booth + StoryContext.At("photo_booth_inside").Forward * -0.2f + Vector3.right * 1.1f;
            if (guard?.Transform == null) { await c.Wait(24f); return; }
            // he never has to be fast: ninety seconds, then he goes home whatever happens
            bool Seen()
            {
                var p = G.Player; if (p == null || caught >= 3) return false; bool hidden = p.HidingIn != null; Vector3 g = guard.Transform.position; return GuardSense.Notices(g, guard.Transform.forward, c.Me, hidden, p.HoldingBreath, p.IsCrouching, !hidden && (G.World?.CanSee(g + Vector3.up * 1.6f, p.EyePos) ?? true), p.NoiseLevel);
            }
            async Awaitable<bool> Leg(Vector3 to, float speed)
            {
                guard.MoveTo(to, speed); float limit = Vector3.Distance(to, guard.Transform.position) * 2f / speed + 4f;
                for (float t = 0; t < limit; t += c.Dt)
                {
                    await c.Frame(); if ((whistle -= c.Dt) <= 0f) { whistle = 11f; c.Sfx("guard_whistle", guard.Transform.position + Vector3.up * 1.6f, 0.8f); if (!said) { said = true; c.Beside(async b => { await b.Wait(2f); b.TrySay("c1_08_danny_02"); }); } }
                    if (Seen()) { await Caught(c, guard, caught++); return false; } var d = to - guard.Transform.position; d.y = 0; if (d.magnitude < 0.5f || t > 1f && !guard.Moving) return true;
                }
                return true;
            }
            for (int i = 0; i < route.Count && c.Now - began < 62f; i++) if (!await Leg(StoryContext.Pos(route[i]), 1.45f)) i = Mathf.Max(-1, i - 2);
            bool fixedCurtain = false;
            while (!fixedCurtain && c.Now - began < 80f)
            {
                if (G.Player?.HidingIn == "hide_photo_booth" && !told) { told = true; G.UI?.Toast("[" + GameInput.Label(GameAction.HoldBreath) + "] " + StoryContext.T("c1_08_ui_02"), 5f); }
                if (!await Leg(front, 1.2f)) continue; c.Chat("c1_08_chat_05"); guard.LookAt(c.S.Point("curtain", booth + Vector3.up * 1.3f, Quaternion.identity)); await c.Wait(1.6f); if (Seen()) { await Caught(c, guard, caught++); continue; }
                guard.Play("fix_curtain"); c.Sfx("curtain_soft", front + Vector3.up * 1.4f); await c.Wait(2.2f); c.Chat("c1_08_chat_06"); fixedCurtain = true;
            }
            guard.LookAt(null); guard.MoveTo(start.Pos, 1.35f); c.ChatLater("c1_08_chat_07", 3f); await c.Wait(2.6f); await c.Until(() => !c.S.Speaking); guard.Talk(true); await c.Say("c1_08_crowd_02"); guard.Talk(false); c.Chat("c1_08_chat_08"); // to nobody, or to everybody who ever worked here
            await c.Until(() => (guard.Transform.position - start.Pos).magnitude < 3f || !c.Near(guard.Transform.position, 17f), 14f); c.Sfx("door_far", start.Pos); G.Enemies?.Despawn("guard");
        }
        /// <summary>"Kid. Come on." Then twenty seconds are taken back.</summary>
        static async Awaitable Caught(StoryContext c, ICharacter guard, int times)
        {
            using var hold = c.Freeze("caught"); guard.LookAt(G.Player?.Transform); guard.MoveTo(guard.Transform.position, 1f); await c.Until(() => !c.S.Speaking, 3f); c.Hush(); await c.Say("c1_08_crowd_01"); if (times == 0) await c.Say("c1_08_danny_03");
            await c.Fade(1f, 0.4f); if (G.Player != null && G.Player.HidingIn != "hide_photo_booth") { if (G.Player.HidingIn != null) G.Player.LeaveHiding(); G.Player.HideIn("hide_photo_booth"); } guard.LookAt(null); guard.Teleport(StoryContext.Pos("corridor_g_sw"), 90f); await c.Wait(0.8f); await c.Fade(0f, 0.6f);
        }
    }
}
