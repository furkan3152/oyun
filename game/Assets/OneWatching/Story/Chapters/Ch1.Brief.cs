using System;
using UnityEngine;
namespace OneWatching
{
    // The day against the clock (16-two-player-and-modes.md, 3.3): every scene is there, with its deed, and nobody has to stand and listen. What it leaves behind is what the long version leaves behind.
    public sealed partial class Ch1
    {
        /// <summary>Take three, and the first picture is one in which he can walk.</summary>
        static async Awaitable IntroBrief(StoryContext c)
        {
            var mark = StoryContext.At("atrium_center"); G.Player?.Teleport(mark.Pos, mark.Yaw + 180f); c.Record("c1.01"); Take(c, "c1_01_ui_06"); c.Anim("smile_on"); Signs(c); c.Objective("c1_02_ui_01", "peeky_selfie", "c1_02_ui_02"); await c.Say("c1_01_danny_13"); await c.Until(() => !c.Near(mark.Pos, 2.5f), 60f); c.Done();
        }

        /// <summary>One picture and one hug of three seconds, without a word. The boy still loses his cap.</summary>
        static async Awaitable SelfieBrief(StoryContext c)
        {
            var peeky = G.Enemies?.Peeky; var spot = StoryContext.At("peeky_selfie"); Vector3 toward = (StoryContext.Pos("peeky_statue") - spot.Pos).normalized, side = Vector3.Cross(Vector3.up, toward), beside = spot.Pos + toward * 1.15f, passing = spot.Pos - side * 3.9f; float face = Yaw(side);
            TapeSquare(c, SquareAt, 0f); c.Objective("c1_02_ui_01", "peeky_selfie", "c1_02_ui_02"); var mother = Mother(c, passing + toward * 0.6f, Yaw(toward), true); var boy = Boy(c, passing - toward * 1.6f, Yaw(toward), true); await c.Go("peeky_selfie", 2.4f); c.Set("selfie_pose", 2);
            using (c.Freeze("selfie"))
            {
                G.Player?.Teleport(spot.Pos, face); if (peeky != null) { peeky.Teleport(beside, face); peeky.State = PeekyState.Perform; peeky.SetPose("hug", 0.3f); } c.Held(spot.Pos + toward * 0.6f, face, 0.2f, 3.4f); c.Sfx("phone_photo"); G.UI?.UnlockAlbum("selfie_peeky"); c.Anim("hugged", 0.3f); c.Sfx("peeky_hug", beside + Vector3.up * 1.4f, 0.6f);
                await c.Stand(3f); DropCap(c); Vector3 exit = passing + toward * 8.6f; if (Here(boy)) boy.MoveTo(exit - toward, 1.3f); if (Here(mother)) mother.MoveTo(exit, 1.2f); if (peeky != null) { peeky.SetPose("idle", 0.4f); peeky.State = PeekyState.Perform; peeky.LeadTo(PeekysPost); } c.Anim("idle", 0.3f); c.EndShot(0.3f);
            }
            c.Set("peeky_star", true); PeekysStar(c); c.Done();
        }

        /// <summary>One round. He counts to ten.</summary>
        static async Awaitable ReadyBrief(StoryContext c)
        {
            var boy = Boy(c, Door + new Vector3(1.4f, 0f, 0.4f), 200f); c.Objective("c1_bits_ui_01", "bellamys_door"); await c.Go("bellamys_door", 3.6f); if (Here(boy)) { boy.LookAt(G.Player?.Transform); if (CapAt(c) == CapHand) await GiveCap(c, boy); boy.LookAt(null); } await c.Say("c1_21_crowd_01"); c.Objective("c1_21_ui_01", null, "c1_21_ui_01_hint");
            if (Here(boy)) { boy.MoveTo(Corner, 2.2f); c.Beside(async b => { await b.Until(() => !Here(boy) || !boy.Moving, 6f); if (Here(boy)) boy.Play("cover_eyes"); }); } string place = G.Layout != null && G.Layout.Has("hide_rack_1") ? "hide_rack_1" : "hide_fitting_1"; bool Hidden() => G.Player != null && (G.Player.HidingIn != null || G.Player.Cover != null && G.Player.IsCrouching); float from = c.Now, hid = 0f;
            using (c.Goal("hide", place, StoryContext.Pos(place), 1.2f)) while (c.Now - from < 10f || hid <= 0f && c.Now - from < 25f) { await c.Frame(); hid = Hidden() ? hid + c.Dt : 0f; } // whoever is still running at ten is given the time to get there
            if (Here(boy)) { boy.Play("point"); boy.LookAt(G.Player?.Transform); } await c.Say(hid > 0f ? "c1_21_crowd_03" : "c1_21_crowd_10"); if (G.Player?.HidingIn != null) { G.Player.LeaveHiding(); c.Sfx("cloth_move", c.Me + Vector3.up, 0.5f); } FamilyLeaves(c); c.Done(); await PickNext(c);
        }
        static void FamilyLeaves(StoryContext c) { Vector3 home = StoryContext.Pos("spawn_main"); foreach (var id in new[] { MotherId, BoyId }) G.Enemies?.Character(id)?.MoveTo(home, 1.6f); c.OnLeave(FamilyGone); }

        /// <summary>His mother is in his ear while he walks. Whoever stays on the line for as long as she talks has let her in.</summary>
        static void CallBrief(StoryContext c)
        {
            c.Music(MusicState.Mom, 3f); c.Set("hung_up", false); c.Beside(async b =>
            {
                if (!await b.Ring("c1_07_ui_03", "c1_07_ui_04", 45f)) return; b.Set("mom_called", true); b.Sfx("phone_unlock"); b.S.PlayAside(null, new[] { "c1_07_mom_01", "c1_07_mom_02", "c1_07_danny_02", "c1_07_mom_03", "c1_07_danny_03", "c1_07_mom_04", "c1_07_mom_07", "c1_07_mom_05" });
                b.S.After(Connected, () => { if (!b.Get("hung_up", false)) b.LetIn("c1.07"); }); var end = b.Verb("end_call", "c1_07_ui_06", _ => { b.Set("hung_up", true); b.S.StopAside(); b.Sfx("phone_hangup"); }, true); end.HoldSeconds = 0.9f; await b.Wait(Connected); end.Dispose();
            });
        }
        const float Connected = 25f;

        /// <summary>The guard makes one round of half a minute, and it ends at the booth like every round of his.</summary>
        static async Awaitable ClosingBrief(StoryContext c)
        {
            c.Objective("c1_08_ui_01", null, "c1_08_ui_01_hint"); c.Beside(b => b.Say("c1_08_pa_02")); await Gary(c, StoryContext.Pos("photo_booth")); c.Done(); G.World?.Door("d_main")?.Close(0.6f); c.Sfx("door_lock", StoryContext.Up("main_doors", 1.8f), 0.8f); c.Sfx("booth_flash", StoryContext.Up("photo_booth", 1.4f)); c.Sfx("booth_print", StoryContext.Up("photo_booth", 1f));
            if (G.Player?.HidingIn != null) G.Player.LeaveHiding(); c.Allow(); if (G.Game != null && G.Game.ItemCount("photo_strip") == 0) G.Game.AddItem("photo_strip");
        }

        /// <summary>Three places that could be a bed, and the first one he touches is one.</summary>
        static async Awaitable YoursBrief(StoryContext c)
        {
            string bed = null; c.Viewers(306, 9f); c.Objective("c1_09_ui_01", G.Layout != null && G.Layout.Has("camp_sofa") ? "camp_sofa" : null, "c1_09_ui_01_hint"); StorySpot sofa = null; foreach (var id in beds) { string which = id; var at = BedAt(which); var s = c.Spot("bed_" + which, at.Pos + Quaternion.Euler(0, at.Yaw, 0) * Vector3.forward * 0.4f + Vector3.up * 0.45f, "c1_09_ui_05", _ => bed ??= which, 0f, 2.7f); sofa ??= s; }
            await c.Say("c1_09_danny_01"); using (c.Goal("interact", sofa.Id, sofa.Focus, sofa.Range)) await c.Until(() => bed != null); MakeCamp(c, bed); c.Sfx("bag_drop", BedAt(bed).Pos, 0.6f); c.Done();
        }

        /// <summary>Three seconds of a window with nobody behind the lens.</summary>
        static async Awaitable WhosFilmingBrief(StoryContext c)
        {
            c.Record("c1.11"); var win = StoryContext.At("bellamys_window_l"); Vector3 stand = win.Pos + win.Forward * 2.6f, along = Quaternion.Euler(0, win.Yaw, 0) * Vector3.left; Seven?.SetPose("wave_low"); c.Objective("c1_11_ui_01", "bellamys_window_l", "c1_11_ui_02"); await c.Go(stand, 1.8f); G.UI?.Prompt("[" + GameInput.Label(GameAction.Film) + "] " + StoryContext.T("c1_01_ui_03"));
            try { await c.FilmPress(26f); } finally { G.UI?.Prompt(null); }
            using (c.Freeze("window")) { c.Shot(stand + win.Forward * 3.1f + along * 1.1f + Vector3.up * 2.7f, stand + Vector3.up * 1.3f, 0.3f); for (int n = 1; n <= 7; n++) G.Enemies?.Mannequin("window_" + n)?.TurnHeadTo(stand + win.Forward * 3.1f + Vector3.up * 2.7f); await c.Say("c1_11_danny_04"); await c.Stand(3f); c.Sfx("cam_beep"); c.EndShot(0.3f); } c.Done();
        }

        /// <summary>The rows go out while he walks, and the camera with them.</summary>
        static async Awaitable EightyFourBrief(StoryContext c)
        {
            const float rows = 6.3f; float from = c.Now; c.S.ForgetObjective(); c.Music(MusicState.None, 3f); G.World?.ShutRows(StoryContext.Pos("atrium_center"), rows, 0f, null); await c.Go("atrium_center", 6f, 30f); await c.Until(() => c.Now - from > rows); PlanLamps.Set("win_bell_l win_bell_r win_toys win_play", 0f); c.Light(LightPreset.Blackout, 0.2f);
            c.Sfx("light_switch_far", StoryContext.Up("toys_door", 2f), 0.7f); G.UI?.Toast(StoryContext.T("c1_12_ui_01"), 2f); await c.Say("c1_12_danny_02"); await c.Wait(0.8f); c.Sfx("cam_battery_die"); await c.Fade(1f, 0f); AfterTheLights(c); await c.Fade(0f, 0.5f); G.UI?.Hud(true);
        }
    }
}
