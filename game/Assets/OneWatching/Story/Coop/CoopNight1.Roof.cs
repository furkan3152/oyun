using UnityEngine;
namespace OneWatching
{
    // co1.08: a place of work. A plate, a tag, one bar of signal, and a small chair.
    public sealed partial class CoopNight1
    {
        static readonly Vector3 Winch = P(10.6f, 13f, 13.2f), Chair = P(8.8f, 13f, 13.6f), Bar = P(12.4f, 13f, 13.6f);
        static Beat Roof()
        {
            float up = 0f, since = 0f, began = 0f;
            return new PairBeat
            {
                Id = "co1.08_one_person", Building = "c4.09", Setup = RoofSetup, End = c => { c.Two.Rest = Rested(c); StopHere(); }, Assume = c => { },
                Steps = new[]
                {
                    // 0: the ladder, the walk over twenty rooms, the ring, the plant, the hatch. The first one up does not wait for ever
                    new PairStep { Enter = c => { up = 0f; c.Objective("co1_08_ui_01", "roof_hatch"); }, Danny = Climb, Zoe = Climb, Over = c => { bool a = !Plays(0) || Feet(0).y > 12.5f, b = !Plays(1) || Feet(1).y > 12.5f, one = Feet(0).y > 12.5f || Feet(1).y > 12.5f; if (one) up += c.Dt; return one && (a && b || up > 90f); } },
                    // 1: N is a set of bits: 1 the tag has been read, 2 somebody has phoned
                    new PairStep { Enter = c => { since = 0f; began = c.Now; c.ObjectiveAt("co1_08_ui_01", Winch); }, Danny = LooksAtIt, Zoe = LooksAtIt, Over = c => { int n = (AnyTold(c, "tag") ? 1 : 0) | (AnyTold(c, "call") ? 2 : 0); if (n != c.Two.Num(N)) c.Two.Set(N, n); if ((n & 1) != 0) since += c.Dt; return n == 3 && since > 12f || since > 90f || c.Now - began > 300f; } },
                    // 2: it was going to be a joke
                    Scene("co1_08_ui_02", OnePerson)
                }
            };
        }
        static string Rested(StoryContext c) => string.IsNullOrEmpty(c.Two.Rest) ? Camps[0] : c.Two.Rest;
        static void RoofSetup(StoryContext c, int step)
        {
            c.Stage(new Stage { At = step == 0 ? "home_entry" : "roof_hatch", Light = LightPreset.Blackout, Music = MusicState.None, Viewers = 70 }); c.Allow(); Num(c, Number, 1); Wipe(c, "tag", "call"); Down(); WasherSetsDown(c); if (c.Decides) He?.Vanish(); c.LoopAt("amb_outside", StoryContext.Up("roof_edge", 1f), .45f, 60f);
            Kit.Thing(c, "sign_winch", Winch, 0f, "first_winch", "hand_truck"); Kit.Thing(c, "chair_bosun", Chair, 180f, "first_chair", "folding_chair"); Kit.Thing(c, "tag_winch", Winch + Vector3.up * .8f, 180f, "first_tag");
            Prints.Put(c, i => { if (i == 2) Tell(c, "tag", "1"); }, ("co1_08_sign_01", Chair + Vector3.up * .8f, 2.4f), ("co1_08_sign_02", Winch + Vector3.up * 1.2f, 2.4f), ("co1_08_note_01", Winch + Vector3.up * .8f, 1.8f));
        }
        static void WasherSetsDown(StoryContext c) { StoryTwo = c; var body = WasherBody(c); if (body) body.position = WasherTo; }
        static async Awaitable Climb(StoryContext c) { using var go = c.Goal("goto", "roof_hatch", StoryContext.Pos("roof_hatch"), 1.5f); await c.Until(() => false); }

        static async Awaitable LooksAtIt(StoryContext c)
        {
            bool tag = false, phone = false;
            c.Spot("first_rope", Winch + new Vector3(.5f, .9f, 0f), "co1_08_ui_03", _ => { c.Sfx("chain_drag", Winch + Vector3.up, .5f, 1.5f); c.Caption("co1_08_cap_01", Winch + Vector3.up, 2f); G.Player?.Shake(.08f, .3f); if (!Kit.Reduced) c.Beside(Grease); }, 0f, 2f, false); // greased steel: it takes no hand
            c.Spot("first_chair", Chair + Vector3.up * .7f, "co1_08_ui_04", _ => { c.Sfx("chair_scrape", Chair, .5f, 1.2f); c.Sfx("switch_click", Chair + Vector3.up * .6f, .7f, .8f); var g = G.World?.Prop("first_chair"); if (g) c.Beside(b => Swings(b, g.transform)); }, 0f, 2f, false);
            var signal = StoryContext.Up("roof_signal", 1.3f); c.Spot("first_signal", signal, "co1_08_ui_05", _ => { Tell(c, "call", "1"); c.Anim("phone_ear", .3f); }, 0f, 2.4f, true, () => !AnyTold(c, "call"));
            c.Spot("first_read", Winch + Vector3.up * .8f, "co1_08_ui_06", _ => { Tell(c, "tag", "1"); G.UI?.ShowNote("co1_08_note_01"); }, 0f, 1.9f, true, () => !AnyTold(c, "tag"));
            bool reads = Mine == 0 || !Pair; if (Kit.Bot) c.Beside(async b => { if (reads) while (!AnyTold(b, "tag")) using (b.Goal("interact", "first_read", Winch + Vector3.up * .8f, 1.5f)) await b.Until(() => AnyTold(b, "tag"), 60f); while (!AnyTold(b, "call")) using (b.Goal("interact", "first_signal", signal, 1.5f)) await b.Until(() => AnyTold(b, "call"), 60f); });
            while (true)
            {
                if (!tag && (AnyTold(c, "tag") || (c.Two.Num(N) & 1) != 0)) { tag = true; c.ObjectiveAt("co1_08_ui_02", signal); c.S.Progress(); }
                if (!phone && (AnyTold(c, "call") || (c.Two.Num(N) & 2) != 0)) { phone = true; c.S.Progress(); c.S.Place("crowd", c.S.Point("first_phone", signal, Quaternion.identity)); c.Sfx("phone_line_noise", signal, .5f); await c.Wait(1.2f); await c.Say("co1_08_dispatch_01"); c.Sfx("phone_hangup", signal, .5f); c.S.Place("crowd", null); c.Anim("idle", .4f); }
                await c.Frame();
            }
        }
        static async Awaitable Grease(StoryContext c) { var g = Kit.Plank(c, "first_grease", Winch + new Vector3(.5f, .86f, .06f), new Vector3(.09f, .015f, .13f), new Color(.03f, .03f, .035f), .75f); await c.Wait(6f); if (g) g.gameObject.SetActive(false); }
        static async Awaitable Swings(StoryContext c, Transform t) { var still = t.rotation; for (float s = 0f; s < 2.6f && t; s += c.Dt) { t.rotation = still * Quaternion.Euler(Mathf.Sin(s * 5f) * 7f * (1f - s / 2.6f), 0f, 0f); await c.Frame(); } if (t) t.rotation = still; }
        static async Awaitable OnePerson(StoryContext c)
        {
            using var goal = c.Goal("goto", "roof_seat", StoryContext.Pos("roof_seat"), 2f); await c.Wait(1.5f); if (!Pair) { await c.Wait(5f); return; }
            await Bark(c, "co1_08_zoe_01", "co1_08_danny_01", "co1_08_zoe_02"); await c.Wait(1.2f); await Bark(c, "co1_08_danny_02"); await c.Wait(1f); await Bark(c, "co1_08_zoe_03"); await c.Wait(1.6f); await Bark(c, "co1_08_danny_03"); await c.Wait(3f);
        }
    }
}
