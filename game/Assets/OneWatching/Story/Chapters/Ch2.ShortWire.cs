using System;
using UnityEngine;
namespace OneWatching
{
    // Of the three wires of panel A one is a hand too short: somebody has taken a piece out. A shop for clothes has wire in three places, and none of them is free.
    public sealed partial class Ch2
    {
        /// <summary>ShortKnown: he has opened the box and seen it. WireFrom: "" none yet, "steel" a hanger off the returns rail (it holds until every circuit pulls on it, c2.10), "cord" from the till, "wrist" the missing piece itself.</summary>
        public const string ShortKnown = "short_wire_seen", WireFrom = "short_wire_from", Steel = "steel", Cord = "cord", Wrist = "wrist", DrawerRead = "till_drawer_read"; const string InFitting = "bell_fitting";
        static bool HasWire(StoryContext c) => c.Get(WireFrom, "") != "";
        static Vector3 RailAt => PropAt("fitting_rack_rail_1", By(NightPanels.A, -1.1f, 2.5f)) + Vector3.up * 1.42f;
        static Vector3 TillAt { get { var at = PropAt("register_bellamys", By("bellamys_counter", -.68f, .55f, .98f)); return at + Vector3.up * .12f + (StoryContext.Pos("bellamys_counter") - at).normalized * .22f; } }
        static Vector3 WristAt { get { var m = G.Enemies?.Mannequin(InFitting); return m is { Transform: { } } ? m.Transform.position + m.Transform.forward * .1f + m.Transform.right * .24f + Vector3.up * .95f : By("fitting_2", 0f, 0f, .95f); } }

        /// <summary>For the Setup of every scene of this chapter: also whoever opens the box long before anybody asks him for light finds it like this.</summary>
        static void ShortWire(StoryContext c)
        {
            if (NightWork.Now is not { } work || Fixed(NightPanels.A) || c.Speedrun) return;
            if (c.NG && !HasWire(c)) c.Set(WireFrom, Steel); // tonight it is mended already, with a hanger, the way he did it or would have done it
            Func<string> lacks = () => HasWire(c) ? null : StoryContext.T(c.Get(ShortKnown, false) ? "c2_05_ui_short" : "th_panel_open"); work.Lacks[NightPanels.A] = lacks; c.OnLeave(() => { if (work.Lacks.TryGetValue(NightPanels.A, out var mine) && mine == lacks) work.Lacks.Remove(NightPanels.A); });
            void Opened(string id)
            {
                if (id != NightPanels.A + NightWork.Short) return; bool first = !c.Get(ShortKnown, false); c.Set(ShortKnown, true); c.S.Progress(); if (!first) return; Sign("c2_05_ui_short", 3f); c.Beside(async b => { await b.Wait(.5f); await Quiet(b); await b.Say("c2_05_danny_08"); });
            }
            Ev.Interacted += Opened; c.OnLeave(() => { Ev.Interacted -= Opened; }); bool Looks(string other) => c.Get(ShortKnown, false) && !Fixed(NightPanels.A) && c.Get(WireFrom, "") != other;
            void Has(string what, string words) { c.Set(WireFrom, what); c.S.Progress(); c.Sfx("wire_pick", c.Me + Vector3.up, .8f); Sign(words, 2.4f); }
            c.Spot("wire_hanger", RailAt, "c2_05_ui_hanger", _ => { c.Sfx("hangers_ring", RailAt, .7f); Has(Steel, "c2_05_ui_got_steel"); c.Beside(async b => { await b.Wait(.5f); await Quiet(b); if (b.First("hanger_is_fine")) await b.Say("c2_05_danny_09"); await b.Wait(4f); if (b.Get(WireFrom, "") == Steel) b.Chat("c2_05_chat_02"); }); }, .4f, 1.9f, false, () => Looks(Steel));
            c.Spot("wire_till", TillAt, "c2_05_ui_till", _ => { Has(Cord, "c2_05_ui_got_cord"); c.Beside(PullsTheTill); }, 1.2f, 1.9f, false, () => Looks(Cord));
            StorySpot wrist = null; wrist = new StorySpot("wire_wrist", () => WristAt, () => StoryContext.T("c2_05_ui_wrist")) { HoldSeconds = 1.8f, Range = 1.9f, When = () => Looks(Wrist) && !c.Get("hand_off", false) && G.Enemies?.Mannequin(InFitting) is { Transform: { } }, Used = _ => { Has(Wrist, "c2_05_ui_got_wrist"); c.Beside(TheHandComesOff); } }.Add(); c.OnLeave(wrist.Dispose);
        }

        /// <summary>The drawer jumps out, with the bell it has had since it was new. In it no money, only what was put by for somebody.</summary>
        static async Awaitable PullsTheTill(StoryContext c)
        {
            var at = TillAt; c.Sfx("lap_bell", at, .7f, 1.3f); c.Sfx("bag_drop", at, .4f, 1.3f); G.Enemies?.MakeNoise(at, .35f, "player"); G.Player?.Shake(.12f, .2f); if (!c.Get(DrawerRead, false)) { c.Set(DrawerRead, true); await c.Wait(.5f); c.Sfx("paper_slide", at, .6f); Sign("c2_05_note_01", 7f); await c.Wait(1.5f); await Quiet(c); await c.Say("c2_05_danny_10"); }
            // It has heard the bell as well. It has not come: it has only turned round, to where he is standing.
            var m = G.Enemies?.Mannequin(Copy); if (m?.Transform == null || !await c.Until(() => !m.Transform || !m.SeenNow && !InView(Face(m)), 30f) || !m.Transform) return; m.Teleport(m.Transform.position, YawTo(m.Transform.position, at)); m.SetPose("reach_low"); c.Sfx("mannequin_scrape", m.Transform.position, .5f); c.Caption("cap_scrape", m.Transform.position + Vector3.up);
        }
        /// <summary>Cloth round the copper, and the tag still on it. Somebody has held a hand on with it, and with nothing else.</summary>
        static async Awaitable TheHandComesOff(StoryContext c)
        {
            if (G.Enemies?.Mannequin(InFitting) is not { Transform: { } } m) return; var at = WristAt; c.Set("hand_off", true); Handless(m); c.Sfx("mannequin_hand", at, .9f); await c.Wait(.28f); c.Sfx("porcelain_set", at + Vector3.down * .9f, .9f); HandLies(c, m); G.Player?.Shake(.2f, .25f); await c.Wait(.8f); await Quiet(c); await c.Say("c2_05_danny_11");
        }
        static void HandLies(StoryContext c, IMannequin m) { var on = m.Transform.position + m.Transform.forward * .42f + m.Transform.right * .2f; c.Spawn("mannequin_hand", on + Vector3.up * .03f, m.Transform.eulerAngles.y + 130f, "hand_in_fitting", true); }
        /// <summary>Takes its right hand away, fingers and all.</summary>
        static void Handless(IMannequin m)
        {
            if (m is not { Transform: { } root }) return; foreach (var t in root.GetComponentsInChildren<Transform>(true)) { string n = t.name.ToLowerInvariant().Replace("_", "").Replace(".", "").Replace(" ", ""); if (n.EndsWith("righthand", StringComparison.Ordinal) || n == "handr") t.localScale = Vector3.one * .001f; }
        }

        /// <summary>Waits until he has something that will do. Where, and at what price, is his own business.</summary>
        static async Awaitable PieceOfWire(StoryContext c)
        {
            if (NightWork.Now is not { Working: true } || Fixed(NightPanels.A) || c.Speedrun) return; if (HasWire(c)) { if (c.NG && c.First("mended_before")) c.Beside(async b => { await b.Until(() => b.Near(NightPanels.A, 2.2f)); Sign("c2_05_ngp_note", 4f); }); return; }
            while (!c.Get(ShortKnown, false)) { using var g = c.Goal("interact", NightPanels.A, StoryContext.Up(NightPanels.A, 1.2f), 1.6f); await c.Until(() => c.Get(ShortKnown, false), 6f); await c.Frame(); }
            c.Objective("c2_05_ui_02", null, "c2_05_ui_02_hint"); c.Beside(async b => { await b.Wait(35f); if (!HasWire(b)) b.Aside("c2_05_chat_03", 14f); });
            int pick = Mathf.Min(2, (int)c.Roll("which_wire", 0f, 3f)); var (id, at) = pick == 1 ? ("wire_till", TillAt) : pick == 2 && G.Enemies?.Mannequin(InFitting) is { Transform: { } } ? ("wire_wrist", WristAt) : ("wire_hanger", RailAt); // only the automatic player is told where
            using (c.Goal("interact", id, at, 1.5f)) await c.Until(() => HasWire(c)); c.Objective("c2_05_ui_01", NightPanels.A, "c2_05_ui_01_hint");
        }
    }
}
