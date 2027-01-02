using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // c0.03 : three things in a bag, one of them still in its shrink-wrap, and one place left. Then his mother, who does it again because he asks her to.
    public sealed partial class Ch0
    {
        static readonly string[] titles = { "c0_03_ui_17", "c0_03_ui_18", "c0_03_ui_19" }; const float Alone = 60f;
        /// <summary>What he took with him because there was room for one more thing: "cards", "plush" or "photo". It comes out again on the roof (c4.09).</summary>
        internal const string Keepsake = "keepsake";

        static async Awaitable GoLive(StoryContext c)
        {
            if (c.Loading) await c.Wait(1f);
            var room = new Around(c); int have = 0; string kept = ""; bool rival = false, packed = false, normal = false, posted = false; var line = new Queue<string>();
            StorySpot Thing(string item, string prop, Vector3 at, string prompt, Action also, Func<bool> when = null) => c.Spot(item, at, prompt, _ => { have++; c.Sfx("bag_in", at); var go = G.World?.Prop(prop); if (go) { go.SetActive(false); c.OnLeave(() => { if (go) go.SetActive(true); }); } G.Player?.PlayAnim("desk_reach"); also(); c.S.Progress(); }, when: when);
            StorySpot Need(string item, string prop, Vector3 at, string prompt, Action also) => Thing(item, prop, at, prompt, () => { G.Game?.AddItem(item); also(); });
            StorySpot One(string what, string prop, Vector3 at, Action also = null) => Thing("keep_" + what, prop, at, "story_ui_take_doll", () => { have--; kept = what; c.Set(Keepsake, what); also?.Invoke(); }, () => kept == "");
            var work = new List<StorySpot>
            {
                Need("camera", "bedroom_camera", Around.Seen(-0.42f, 0.95f, 0.6f), "story_ui_take_camera", () => line.Enqueue("c0_03_danny_03")), Need("power_bank", "bedroom_powerbank", Around.Seen(0.42f, 0.95f, 0.6f), "story_ui_take_bank", () => line.Enqueue("c0_03_danny_04")),
                // nobody mentions the shrink-wrap. The box is legible for as long as it takes to put it in a bag
                Need("auto_follow_rig", "bedroom_rig", Bedroom.Rig, "story_ui_take_rig", () => { c.Sfx("shrink_wrap", Bedroom.Rig); G.UI?.Toast(StoryContext.T("c0_03_note_01"), 3.2f); }),
                One("photo", "bedroom_photo", Around.Seen(-0.2f, 0.92f, 0.6f), () => G.UI?.Toast(StoryContext.T("c0_02_note_02"), 2.6f)), One("plush", "bedroom_plush", Around.Seen(-1.28f, 0.68f, 3.12f)),
            };
            if (G.World?.Prop("bedroom_cards") is { } cards && cards) work.Add(One("cards", "bedroom_cards", cards.transform.position));
            var things = new List<StorySpot>(work) { c.Spot("bedroom_phone", Around.Seen(0.22f, 0.88f, 0.6f), "story_ui_open_phone", _ => G.UI?.OpenPhone(PhonePage.Gallery), once: false) }; things.AddRange(room.Things(photo: false));

            Action<string> album = id => { if (id == "album_normal" && !normal) { normal = true; line.Enqueue("c0_03_danny_05"); } else if (id == "album_posted" && !posted) { posted = true; c.Timeline((4.5f, () => line.Enqueue("c0_03_danny_12"))); } }; // both pairs are on the one page: he has seen them by then
            Ev.Interacted += album; c.OnLeave(() => Ev.Interacted -= album); c.Allow(false, false, false, false, true, false);
            using (c.BesideUntil(async b => { while (true) { if (line.Count > 0 && !b.S.Speaking) await b.Say(line.Dequeue()); else await b.Frame(); } }))
            {
                c.Beside(async b => { await b.Wait(1.2f); G.UI?.Toast(StoryContext.T("c0_03_ui_03") + "\n" + StoryContext.T("c0_03_ui_04"), 7f); await b.Say("c0_03_crowd_01"); await b.Say("c0_03_danny_01"); await b.Say("c0_03_danny_02"); rival = true; await Zoe(b, () => packed); });
                c.Beside(b => MomsLight(b, () => packed)); c.Beside(b => ByHimself(b, work, () => packed));
                c.Objective("c0_03_ui_01", hint: "c0_03_ui_02"); await c.Desk(things, () => have >= 3 && kept != ""); packed = true; c.Done(); if (G.UI != null && G.UI.PhoneOpen) { await c.Until(() => !G.UI.PhoneOpen || line.Count == 0 && !c.S.Speaking, 12f); G.UI.ClosePhone(); }
                await c.Until(() => rival && line.Count == 0 && !c.S.Speaking && c.Get("zoe_saturday", false), 40f);
            }
            c.Probe("album", normal || posted); c.Allow(false, false, false, false, false, false);

            await Retake(c); await Name(c); await Leave(c);
        }

        /// <summary>Ten seconds of somebody who would have come along. He answers with one thumb and one word, and the word is a lie by six days.</summary>
        static async Awaitable Zoe(StoryContext c, Func<bool> packed)
        {
            if (G.Coop is { Active: true }) { c.Set("zoe_saturday", true); return; } // then she stands in the room below
            c.Sfx("phone_buzz", Bedroom.Phone, 0.8f); await c.Until(() => G.UI != null && G.UI.PhoneOpen || packed(), 6f); c.S.Place("zoe", c.S.Point("zoe", Bedroom.Phone, Quaternion.identity)); c.OnLeave(() => c.S.Place("zoe", null));
            await c.Say("c0_03_zoe_01"); await c.Wait(0.7f); c.Anim("check_phone"); for (int i = 0; i < 5; i++) { c.Sfx("phone_type", Bedroom.Phone, 0.5f); await c.Wait(0.13f + i % 2 * 0.07f); }
            c.Sfx("phone_message_out", Bedroom.Phone, 0.7f); G.UI?.Toast(StoryContext.T("c0_03_ui_29"), 3f); c.Set("zoe_saturday", true); await c.Wait(1.4f); if (!packed()) c.Anim("sit_desk", 0.4f);
        }
        /// <summary>After a minute and a half the light under the door goes out. Then somebody thinks better of it: there is dinner to watch.</summary>
        static async Awaitable MomsLight(StoryContext c, Func<bool> packed)
        {
            await c.Until(() => c.S.BeatTime > 90f); if (packed()) return;
            c.Sfx("light_switch_far", Bedroom.Hall, 0.6f); Bedroom.DoorLight(0f); await c.Wait(4f); c.Sfx("light_switch_far", Bedroom.Hall, 0.6f); Bedroom.DoorLight(1f);
        }
        /// <summary>A minute without anybody at the keys: he packs what is left, unhurried, and the photo is what goes in last.</summary>
        static async Awaitable ByHimself(StoryContext c, List<StorySpot> work, Func<bool> packed)
        {
            while (!packed()) { await c.Idle(Alone); StorySpot next = null; foreach (var s in work) if (s.Enabled) { next = s; break; } if (next == null) return; next.OnInteract(); await c.Until(() => GameInput.IdleSeconds < 5f, 6f); }
        }

        // ---- the retake
        /// <summary>Forty seconds of a joke about a plate. She knocks, he asks her to knock again, and it is on the whole time.</summary>
        static async Awaitable Retake(StoryContext c)
        {
            await c.Until(() => !c.S.Speaking); await c.MomMaySpeak(); var leaf = new Leaf(c); Vector3 door = Bedroom.Door, bag = set + new Vector3(-0.52f, 0f, 1.75f), stand = new(door.x + 0.34f, 0f, door.z - 0.72f), knock = door + new Vector3(0.4f, 1.3f, 0f); bool again = (G.Game?.Meta("ending_count_5", 0) ?? 0) > 0;
            void Face(float yaw) { if (G.Player?.Transform) G.Player.Transform.rotation = Quaternion.Euler(0f, yaw, 0f); }
            void Knock(StoryContext b, float loud) { Shade(b, true); b.Sfx("knock_soft", knock, loud); }
            await c.Cutscene(async b =>
            {
                // he films himself packing: the phone in front of him, held low and sideways
                b.Anim("idle", 0.4f); await b.Wait(0.4f); await b.Stroll(bag); Face(205f); b.Sfx("phone_record_on", b.Me + Vector3.up, 0.6f); b.Anim("check_phone", 0.4f); b.Sfx("bag_in", bag + Vector3.up * 0.6f, 0.5f); await b.Wait(1.5f);
                b.Sfx("plate_set", Bedroom.Hall + Vector3.down * 0.9f, 0.5f); await b.Wait(0.5f); Knock(b, 1f); await b.Wait(0.9f); await b.Say("c0_03_mom_01"); await b.Wait(0.3f);
                b.Anim("idle", 0.3f); await b.Stroll(stand, 1.35f); Face(0f);
                if (again) { await b.Say("c0_03_mom_05"); await b.Wait(1.1f); } // she has done this before, and does not wait to be asked
                else
                {
                    await leaf.To(b, true); b.Anim("check_phone", 0.3f); await b.Say("e5_danny_02"); await b.Say("e5_mom_02"); await b.Say("e5_danny_03"); await b.Wait(0.3f); await leaf.To(b, false, 0.45f); await b.Wait(0.9f);
                }
                Knock(b, 1f); await b.Wait(0.9f); await b.Say("e5_mom_03"); await leaf.To(b, true); b.Anim("check_phone", 0.3f); await b.Say("e5_danny_04"); await leaf.To(b, false, 0.45f);
                // nothing. One hears her standing there
                await b.Wait(2.9f); await b.Say("e5_mom_04"); await b.Wait(0.5f); await b.Say("c0_03_danny_10"); await b.Wait(1.5f); await b.Say("c0_03_mom_04"); await b.Wait(0.8f); Shade(b, false); b.Sfx("phone_record_off", b.Me + Vector3.up, 0.6f);
                b.Anim("idle", 0.3f); await b.Stroll(bag, 1.1f); Face(195f); b.Anim("check_phone", 0.4f); await b.Wait(2.8f); await b.Say("c0_03_danny_11");
            }, () => { leaf.Set(0f); Shade(c, false); G.Player?.Teleport(Bedroom.Chair, 180f); c.Anim("sit_desk", 0f); }, letterbox: false, key: "c0.03_retake");
            await Pick(c, new[] { "c0_03_ui_30" }, 0); c.Sfx("phone_type", Bedroom.Phone, 0.6f); await c.Wait(0.9f);
        }
        /// <summary>A choice that he makes himself when nobody does.</summary>
        static async Awaitable<int> Pick(StoryContext c, string[] options, int alone) { int pick = -1; await c.Race(async b => pick = await b.Choose(options), async b => { await b.Wait(3f); await b.Idle(Alone); }); return pick < 0 ? alone : pick; }

        static async Awaitable Name(StoryContext c)
        {
            var options = new List<string>(titles); string earned = "c0_03_ui_" + (19 + (G.Game?.Meta("ending_last", 0) ?? 0)); if (earned != titles[2] && StoryContext.Has(earned)) options.Add(earned); // one title he has earned
            G.UI?.Toast(StoryContext.T("c0_03_ui_16"), 6f); c.Beside(async b => { await b.Wait(4f); await b.MomMaySpeak(); b.TrySay("c0_03_mom_02"); });
            int pick = await Pick(c, options.ToArray(), 2); c.Set("title", options[pick]); c.Remember("title", options[pick]); await c.Until(() => !c.S.Speaking); await c.Say("c0_03_danny_06"); await c.Say("c0_03_danny_09");
            await Pick(c, new[] { "c0_03_ui_28" }, 0); c.Sfx("ui_go");
        }
        /// <summary>Out of the picture with the bag. The closet he pushes with his foot in passing, and it does not quite shut.</summary>
        static async Awaitable Leave(StoryContext c)
        {
            await c.Wait(0.5f); await c.Cutscene(async b =>
            {
                b.Anim("idle", 0.4f); await b.Wait(0.4f); await b.Stroll(set + new Vector3(-0.52f, 0f, 1.75f)); b.Sfx("backpack", b.Me + Vector3.up, 0.8f); if (G.World?.Prop("bedroom_backpack") is { } bag && bag) { bag.SetActive(false); b.OnLeave(() => { if (bag) bag.SetActive(true); }); }
                await b.Wait(0.7f); b.Beside(async x => { if (G.World?.Prop("bedroom_closet") is { } closet && closet) await Foot(x, closet.transform); await x.Stroll(new Vector3(Bedroom.Door.x + 0.34f, 0f, Bedroom.Door.z - 0.72f), 1.3f); }); await b.Say("c0_03_danny_07"); await b.MomMaySpeak(); await b.Say("c0_03_mom_03"); await b.Say("c0_03_danny_08"); b.Sfx("door_house", Bedroom.Door + Vector3.up, 0.6f); await b.Fade(1f, 0.9f);
            }, null, letterbox: false, key: "c0.03_leave"); await c.Fade(1f, 0f);
        }

        /// <summary>With the sole, without looking. It hits the frame, thinks about it, and comes back by a finger's width.</summary>
        static async Awaitable Foot(StoryContext c, Transform closet)
        {
            Vector3 door = closet.position + new Vector3(0f, 1f, -0.62f); await c.Stroll(new Vector3(door.x - 0.66f, 0f, door.z - 0.04f), 1.3f); await Kit.Turn(c, G.Player?.Transform, door, 280f); c.Anim("foot_push", 0.12f);
            c.Beside(async b => { await b.Wait(0.3f); for (float s = 0f; s < 0.14f; s += b.Dt) { Bedroom.Closet(Mathf.Lerp(Bedroom.Ajar, 0.4f, s / 0.14f)); await b.Frame(); } b.Sfx("door_close_wood", door, 0.3f); for (float s = 0f; s < 1.5f; s += b.Dt) { Bedroom.Closet(Mathf.Lerp(0.4f, Bedroom.Pushed, Mathf.SmoothStep(0f, 1f, s / 1.5f))); await b.Frame(); } Bedroom.Closet(Bedroom.Pushed); }); await c.Wait(0.75f);
        }

        static void Packed(StoryContext c)
        {
            foreach (var i in new[] { "camera", "power_bank", "auto_follow_rig" }) if (G.Game != null && G.Game.ItemCount(i) == 0) G.Game.AddItem(i);
            c.Set("rig_in_bag", true); c.Set("zoe_saturday", true); if (c.Get(Keepsake, "") == "") c.Set(Keepsake, "photo"); if (c.Get("title", "") == "") c.Set("title", titles[0]);
        }
    }
}
