using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>The example of docs/tech/story-authoring.md. It is compiled with the tests so that the guide cannot go out of date; the game only plays chapters of its own story assembly.</summary>
    public sealed class ExampleChapter : Chapter
    {
        public override string Id => "example"; public override int Order => 99;
        const string Shop = "bellamys", Copy = "bell_copy", Seen = "seen_bell_copy";

        public override IEnumerable<Beat> Beats()
        {
            yield return new Beat
            {
                Id = "c2.05_bellamys_three_wires", Checkpoint = true,
                Already = c => G.Run != null && G.Run.Panels.Done(NightPanels.A), // he has repaired it before anybody asked him to
                Setup = LightSetup, Run = Light,
                Assume = c => c.Keep(Seen, true) // whoever starts the game behind this scene has met it
            };
        }

        /// <summary>The state the scene begins in. It has to be complete: after a death and after Continue nothing else has run (c.Loading).</summary>
        static void LightSetup(StoryContext c)
        {
            c.Stage(new Stage { At = "bellamys_door", Light = LightPreset.Blackout, Music = MusicState.Unease, Viewers = 212 });
            c.Allow();
        }

        static async Awaitable Light(StoryContext c)
        {
            c.Objective("c2_05_ui_01", NightPanels.A, "c2_05_ui_01_hint");
            c.SideRoom("svc_g_n"); // the dark rear corridor: nobody sends him there
            c.Beside(async b => { await b.Until(() => b.Room == Shop); b.TrySay("c2_05_danny_07"); await b.Wait(3f); b.TrySay("c2_05_danny_01"); });

            if (!c.Early) using (c.BesideUntil(WhileHeWorks)) await c.Panel(NightPanels.A);
            c.Done();

            // the light is on. He turns round
            var it = Arrange(c); if (it != null) await Meet(c, it);
            await Leave(c);
        }

        /// <summary>During the first wire nothing moves at all. Then a hanger swings.</summary>
        static async Awaitable WhileHeWorks(StoryContext c)
        {
            int wires = 0; void Step(MinigameKind kind, int i, int of) { if (kind == MinigameKind.Wires) wires = i; }
            Ev.MinigameStep += Step;
            try
            {
                await c.Until(() => wires >= 1); await c.Say("c2_05_danny_02"); Vector3 rack = StoryContext.Up("bellamys_center", 1.5f); c.Sfx("cloth_move", rack); c.Caption("c2_05_cap_01", rack); await c.Wait(1.2f); await c.Say("c2_05_danny_03");
                await c.Until(() => wires >= 2); await c.Say("c2_05_danny_04");
            }
            finally { Ev.MinigameStep -= Step; }
        }

        /// <summary>One moment, five versions. The answer is the same for the whole night, also after a death.</summary>
        static IMannequin Arrange(StoryContext c)
        {
            if (G.Enemies == null || G.Player == null || !G.Player.Transform) return null;
            string how = c.Version("3"); if (how == "hide+" && G.Enemies.FillHide("hide_rack_2") is { } inside) { c.OnLeave(() => G.Enemies?.Despawn(inside.Id)); return inside; }
            var door = StoryContext.At("bellamys_door"); Vector3 beside = c.Me + Vector3.ClampMagnitude(StoryContext.Pos("bellamys_center") - c.Me, 1.6f), at = how == "hide-" ? door.Pos : beside; Vector3 d = c.Me - at;
            var it = G.Enemies.SpawnMannequin(Copy, at, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, how switch { "look+" => "look", "hide-" => "run", "show+" => "film", _ => "crouch" }); c.OnLeave(() => G.Enemies?.Despawn(Copy)); return it;
        }

        static async Awaitable Meet(StoryContext c, IMannequin it)
        {
            it.State = MannequinState.Prop; Vector3 Face() => it.Transform ? it.Transform.position + Vector3.up * 1.2f : c.Me;
            c.Clip("N02", Face); // worth filming: time, money and night_clips are counted by themselves
            await c.LookAt(Face(), .3f, 25f, 12f); await c.Say("c2_05_danny_05"); c.Keep(Seen, true); c.Chat("c2_05_chat_01"); await c.Say("c2_05_danny_06");
            if (it.Id == Copy) it.State = MannequinState.Hunting; // it comes when nobody looks. That it cannot kill him in this beat is in layout.json ("no_kill")
        }

        /// <summary>Three ways out, and all of them count. The bot takes the first one.</summary>
        static async Awaitable Leave(StoryContext c)
        {
            using (c.Goal("goto", "bellamys_door", StoryContext.Pos("bellamys_door"), 1.5f)) await c.Until(() => c.Room != "" && c.Room != Shop && c.Room != "fitting" && G.Player?.HidingIn == null);
        }
    }
}
