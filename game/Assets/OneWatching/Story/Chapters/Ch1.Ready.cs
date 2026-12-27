using System;
using UnityEngine;
namespace OneWatching
{
    // c1.21 : three rules of hiding, said by somebody of eight. Then a mother who looks for him, while the player knows where he is
    public sealed partial class Ch1
    {
        static Layout.Anchor Till => StoryContext.At("bellamys_counter"); static Vector3 InLine => Till.Pos + Till.Forward * 2.2f + Right(Till) * 0.4f; static Vector3 Right(Layout.Anchor a) => Quaternion.Euler(0, a.Yaw, 0) * Vector3.right;
        static Vector3 Door => StoryContext.Pos("bellamys_door"); static Vector3 Corner => Door + new Vector3(2.8f, 0f, 2.25f); static Vector3 Coats => StoryContext.Pos("bellamys_center") + new Vector3(2.7f, 0f, -0.1f);
        static void ReadySetup(StoryContext c)
        {
            Day(c, "bellamys_door"); Upstairs(c); var m = Mother(c, InLine, Till.Yaw + 180f); Boy(c, Door + new Vector3(1.6f, 0f, 0.6f), 200f); if (!c.Loading) m?.MoveTo(InLine, 1.25f); // straight from the statue: they are still on their way
        }
        static void FamilyGone() { G.World?.Despawn("hat_worn"); G.Enemies?.Despawn(BoyId); G.Enemies?.Despawn(MotherId); }

        static async Awaitable Ready(StoryContext c)
        {
            if (c.Speedrun) { await ReadyBrief(c); return; }
            var boy = Boy(c, Door, 200f); var mother = Mother(c, InLine, Till.Yaw + 180f); await Meet(c, boy, mother);
            bool really = await Seek(c, boy); await c.Until(() => !c.S.Speaking, 4f); if (really) { await c.Say("c1_21_crowd_12"); await c.Wait(0.4f); await c.Say("c1_21_danny_01"); } await c.Wait(0.8f);
            await InTheCoats(c, boy, mother); c.Done(); await PickNext(c);
        }

        /// <summary>He starts it. Whoever has walked off somewhere else is fetched.</summary>
        static async Awaitable Meet(StoryContext c, ICharacter boy, ICharacter mother)
        {
            Vector3 wait = Door + new Vector3(1.4f, 0f, 0.4f); boy?.MoveTo(wait, 1.5f); c.Objective("c1_bits_ui_01", "bellamys_door"); bool fetched = false;
            await c.Race(b => b.Go("bellamys_door", 3.6f), async b =>
            {
                await b.Wait(40f); if (!Here(boy)) return; fetched = true; float t = 0f; while (Here(boy) && !b.Near(boy.Transform.position, 2.4f) && t < 60f) { boy.MoveTo(b.Me, 1.9f); await b.Wait(0.8f); t += 0.8f; }
            });
            if (Here(boy)) { boy.LookAt(G.Player?.Transform); if (!fetched) { Vector3 to = c.Me - boy.Transform.position; to.y = 0f; if (to.magnitude > 1.8f) await c.Walk(boy, c.Me - to.normalized * 1.4f, 1.8f); } }
            await c.Until(() => !giving && !c.S.Speaking, 12f); if (CapAt(c) == CapHand && Here(boy)) await GiveCap(c, boy); boy?.LookAt(G.Player?.Transform); await c.Say("c1_21_crowd_01");
            // he looks across to the till. She has seen whom the boy is talking to, and lifts a hand: go on, then
            if (Here(mother)) { mother.LookAt(G.Player?.Transform); if (c.Near(mother.Transform.position, 14f)) { c.Glance(mother.Transform.position + Vector3.up * 1.5f, 0.35f, 1.5f); await c.Wait(0.5f); } mother.Play("wave_low"); await c.Wait(1f); mother.LookAt(null); mother.Play("idle"); }
            boy?.LookAt(null);
        }

        /// <summary>He counts with his face to the wall, then he finds him, always, and says how. What he says is what the player did.</summary>
        /// <returns>false: Danny has not hidden at all</returns>
        static async Awaitable<bool> Seek(StoryContext c, ICharacter boy)
        {
            c.Objective("c1_21_ui_01", null, "c1_21_ui_01_hint"); if (Here(boy)) { boy.MoveTo(Corner, 2.2f); c.Beside(async b => { await b.Until(() => !Here(boy) || !boy.Moving, 8f); if (!Here(boy)) return; boy.Teleport(boy.Transform.position, 180f); boy.Play("cover_eyes"); }); }
            string place = G.Layout != null && G.Layout.Has("hide_rack_1") ? "hide_rack_1" : "hide_fitting_1"; bool Hidden() => G.Player != null && (G.Player.HidingIn != null || G.Player.Cover != null && G.Player.IsCrouching); float t = 0f, since = 0f, at = 0f; bool counted = false;
            using (c.Goal("hide", place, StoryContext.Pos(place), 1.2f))
                while (t < 21f && !(t > 10f && since > 2.5f)) { await c.Frame(); t += c.Dt; if (Hidden()) { if (since == 0f) at = t; since += c.Dt; } else since = 0f; if (!counted && t > 13f && since < 1f) { counted = true; c.Beside(b => b.Say("c1_21_crowd_02")); } }
            if (!Here(boy)) return Hidden(); await c.Until(() => !c.S.Speaking, 4f); boy.Play("idle"); bool held = true; float listened = 0f;

            // the wrong place first, as everybody does
            if (Hidden()) { Vector3 wrong = Coats + new Vector3(-1.6f, 0f, 0.6f); if (c.Near(wrong, 2.2f)) wrong = StoryContext.Pos("bellamys_center") + new Vector3(-2.6f, 0f, 1.4f); await c.Walk(boy, wrong, 1.4f); boy.Play("look"); await c.Wait(1.5f); }
            for (float k = 0; k < 22f && Here(boy); k += c.Dt)
            {
                var d = c.Me - boy.Transform.position; d.y = 0f; float far = d.magnitude; if (far < 1.35f) break; if (!boy.Moving || k % 0.6f < c.Dt) boy.MoveTo(c.Me - d.normalized * 1.1f, Hidden() ? 1.15f : 2f); if (far < 3.4f) { listened += c.Dt; held &= G.Player != null && G.Player.HoldingBreath; } await c.Frame();
                if (k > 4f && !boy.Moving && far < 2.6f) break; // a counter or a curtain rail stands between the two: near enough to say it
            }
            bool hid = Hidden(); string family = G.Player?.HideFamily; if (listened <= 0f) held = false; boy.LookAt(G.Player?.Transform); await c.Wait(0.7f);
            string how = !hid ? "c1_21_crowd_10" : family is "rack" or "rail" ? "c1_21_crowd_04" : held ? "c1_21_crowd_09" : family is "curtain" or HideKinds.Cover && at > 9f || family is "curtain" && since < 12f ? "c1_21_crowd_03" : "c1_21_crowd_05";
            if (hid && family is "rack" or "rail") c.Sfx("hangers_ring", c.Me + Vector3.up * 1.5f, 0.5f); boy.Play("point"); await c.Say(how); if (G.Player?.HidingIn != null) { G.Player.LeaveHiding(); c.Sfx("cloth_move", c.Me + Vector3.up, 0.5f); }
            if (c.NG && G.Player?.Cam) { boy.Play("idle"); boy.LookAt(G.Player.Cam.transform); await c.Wait(0.9f); await c.Say("c1_21_crowd_11"); await c.Wait(0.8f); boy.LookAt(G.Player.Transform); } else boy.Play("idle"); return hid;
        }

        /// <summary>The boy is in the coats with one shoe showing. His mother does not see it, and then she sees Danny.</summary>
        static async Awaitable InTheCoats(StoryContext c, ICharacter boy, ICharacter mother)
        {
            c.S.ForgetObjective(); if (!Here(boy) || !Here(mother)) return; Vector3 rack = Coats, open = rack + new Vector3(-0.95f, 0f, 0.25f); boy.LookAt(null);
            // Danny's turn: he shuts his eyes, and so do we
            using (c.Freeze("counting")) { boy.MoveTo(rack + Vector3.left, 2.4f); await c.Wait(0.5f); await c.Fade(0.97f, 0.35f); await c.Wait(1.4f); c.Sfx("hangers_ring", rack + Vector3.up * 1.4f, 0.7f); await c.Wait(0.5f); c.Sfx("cloth_move", rack + Vector3.up, 0.6f); boy.Teleport(rack, 250f); boy.Play("hide"); G.World?.Despawn("hat_worn"); await c.Wait(1.1f); c.Sfx("foot_carpet", rack, 0.4f); await c.Fade(0f, 0.4f); }
            var shoe = c.Spawn("shoe_single", rack + new Vector3(-0.62f, 0f, 0.2f), 262f, "boys_shoe"); if (shoe) Sit(shoe); await c.Wait(2.6f);

            // she turns round from the till, first cross, then no longer cross
            Vector3 middle = StoryContext.Pos("bellamys_center") + new Vector3(1.4f, 0f, 2.6f); mother.Expression("angry"); mother.MoveTo(middle, 1.3f); await c.Wait(1.2f); c.Mute(0.35f, 2f); await c.Until(() => !mother.Moving, 6f); mother.Play("look"); await c.Wait(1.3f); mother.Expression("fear"); mother.Talk(true); await c.Say("c1_21_crowd_06"); mother.Talk(false);
            mother.LookAt(G.Player?.Transform); mother.Play("idle"); c.Mute(0.75f, 0.6f); await c.Wait(1.3f); // one second, and both of them know what is in it

            bool told = false; using (var tell = c.Verb("tell_her", "c1_21_ui_02", _ => told = true, true)) using (c.Goal("press", "Interact", c.Me)) await c.Until(() => told, 10f);
            if (told) { await c.Say("c1_21_danny_02"); mother.MoveTo(open + new Vector3(-0.75f, 0f, 0.3f), 2.4f); await c.Wait(0.7f); }
            c.Sfx("hangers_ring", rack + Vector3.up * 1.4f, 0.8f); G.World?.Despawn("boys_shoe"); boy.Play("idle"); if (CapAt(c) is CapHead or CapHome) Wear(c, boy); for (float k = 0; k < 0.6f; k += c.Dt) { boy.Teleport(Vector3.Lerp(rack, open, k / 0.6f), 262f); await c.Frame(); }
            if (!told) mother.MoveTo(open + new Vector3(-0.75f, 0f, 0.3f), 2.6f); await c.Until(() => !Here(mother) || !mother.Moving, 5f); if (!Here(mother) || !Here(boy)) return;

            // she kneels and holds him too tight. It is said into his hair, and Danny takes a step back all the same
            mother.Teleport(mother.Transform.position, Yaw(boy.Transform.position - mother.Transform.position)); bool both = AssetCatalog.Has<AnimationClip>("kneel_hug") && AssetCatalog.Has<AnimationClip>("kneel_hug_boy"); /* the two were made for each other, 81 centimetres apart */ boy.Teleport(both ? mother.Transform.position + mother.Transform.forward * 0.81f : boy.Transform.position, mother.Transform.eulerAngles.y + 180f); mother.Expression("sad"); mother.Play(AssetCatalog.Has<AnimationClip>("kneel_hug") ? "kneel_hug" : "crouch", 0.4f); if (both) boy.Play("kneel_hug_boy", 0.4f); c.Sfx("cloth_move", boy.Transform.position + Vector3.up, 0.6f); await c.Wait(0.8f); mother.Talk(true); await c.Say("c1_21_crowd_07"); mother.Talk(false);
            using (c.Freeze("step_back")) { var away = c.Me - mother.Transform.position; away.y = 0f; away = away.normalized; c.Anim("walk", 0.3f); for (float k = 0; k < 0.7f; k += c.Dt) { c.MoveBody(away * (0.6f * c.Dt)); await c.Frame(); } c.Anim("idle", 0.4f); }
            boy.LookAt(G.Player?.Transform); boy.Play("wave"); await c.Wait(2.6f); G.Audio?.WorldMute(0f, 2.5f); boy.LookAt(null); mother.Play("idle"); mother.Expression("idle"); await c.Wait(0.7f); Vector3 home = StoryContext.Pos("spawn_main"); mother.MoveTo(home, 1.25f);
            c.Beside(async b => { boy.MoveTo(home + Vector3.left * 0.8f, 1.3f); await b.Until(() => !Here(boy) || !Here(mother) || !mother.Moving, 90f); FamilyGone(); });
        }

        /// <summary>Bellamy's Home, room 14: a teenager's room, complete. He has slept in it for thirteen years, only not here. Open all day, and nobody sends him up.</summary>
        static void Upstairs(StoryContext c)
        {
            if (G.Layout == null || !G.Layout.Has("home_14")) return; var room = StoryContext.At("home_14"); Vector3 sign = room.Pos + new Vector3(1.8f, 2f, 2.6f); bool said = c.Get("room_14", false); Prints.Put(c, ("c1_21_note_01", sign, 4.5f)); if (said) return;
            c.Beside(async b =>
            {
                await b.Until(() => b.Near(room.Pos, 9f), float.MaxValue); var girl = b.Person("girl", "price_girl", StoryContext.Pos("home_landing") + new Vector3(3.2f, 0f, 1.8f), 90f); girl?.Play("reach"); await b.Until(() => b.Near(room.Pos, 3.2f) && !b.S.Speaking); if (b.Get("room_14", false)) return; b.Set("room_14", true); await b.Say("c1_21_danny_03"); await b.Wait(1f);
                if (Here(girl)) { girl.Play("idle"); girl.LookAt(G.Player?.Transform); girl.Talk(true); } await b.Say("c1_21_crowd_08"); girl?.Talk(false); girl?.LookAt(null); b.Sfx("switch_click", girl?.Transform ? girl.Transform.position + Vector3.up : room.Pos, 0.5f);
            });
        }
    }
}
