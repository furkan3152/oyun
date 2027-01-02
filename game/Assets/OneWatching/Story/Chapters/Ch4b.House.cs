using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // c4.23: the best kept rooms in the building. Somebody waters the plants, feeds a fish, lays a table. Then he comes home, and has torn his suit.
    public sealed partial class Ch4b
    {
        const string Wing = "ew_street ew_court ew_salon ew_portrait ew_pets ew_travel ew_end ew_rear ew_link ew_keys ew_vacant ew_bank", FurtherOut = "chair_eight_out", Chalked = "chalk_tick";
        static readonly string[] sheets = { "hide_salon_back", "hide_salon_dryer", "hide_sheet_1", "hide_sheet_2", "hide_sheet_3", "hide_sheet_4", "hide_sheet_5", "hide_backdrop", "hide_kennel", "hide_table_8" };
        /// <summary>How far his evening has come, counted from one: he comes home, takes the lamp, sews, looks into the glass; five: he has gone again. Whoever is caught, or stops for tonight, wakes among the shops, has what he had, and he goes on where he was.</summary>
        const string HisSteps = "house_evening", HisThings = "house_had"; static string Carries() { string s = ""; foreach (var id in new[] { "repair_kit", "car_key", "crackers", "appointment_book" }) if (Has(id)) s += (s == "" ? "" : " ") + id; return s; }
        /** under the wing. The cellar of the old mall is as deep, and nobody has been in these rooms who went down there */ static bool Below(StoryContext c) => UnderTheWing(c.Me, StoryContext.Pos("ew_site"));
        public static bool UnderTheWing(Vector3 feet, Vector3 site) => feet.y < site.y - 2.5f && feet.x > site.x - 1.5f;
        static Layout.PropDef Plan(string id) => G.Layout?.Props.Find(p => p.Id == id);

        /// <summary>Seven of eight. They have been sitting there since dinner time, and nobody has told them that it is over.</summary>
        static void Family(StoryContext c)
        {
            if (G.Enemies == null || Plan("ew_court_table_long_1") is not { } table) return; var seats = new List<Layout.Anchor>(); for (int i = 1; i <= 7; i++) if (Plan("ew_court_food_chair_" + i) is { } s) seats.Add(new Layout.Anchor { Id = "family_" + i, Room = "ew_court", Storey = "G", Pos = s.Pos, Yaw = YawTo(s.Pos, new Vector3(table.Pos.x, s.Pos.y, s.Pos.z)) });
            if (seats.Count > 0) G.Enemies.SeatFigures("family", seats); if (c.Get(FurtherOut, false)) EighthChair();
        }
        /// <summary>A hand's width further out, the way one leaves a chair for somebody.</summary>
        static void EighthChair() { if (Plan("ew_court_food_chair_8") is not { } plan || Plan("ew_court_food_chair_4") is not { } across || G.World?.Prop(plan.Id) is not { } chair || !chair) return; chair.transform.position = plan.Pos + Flatten(plan.Pos - across.Pos) * .24f; }

        static void HouseSetup(StoryContext c)
        {
            int evening = c.Loading ? c.Get(HisSteps, 0) : 0; c.Set(Chalked, true); Night(c, evening > 0 ? "ew_mid" : "ew_site", 1); if (evening > 0) { c.HasWith(c.Get(HisThings, "")); if (evening > 4) { c.HasWith("repair_kit car_key crackers"); c.Set(FurtherOut, true); } } Family(c); G.Enemies?.CalmAll(); if (!Below(c)) GoesUnseen(); float lamp = StoryContext.At("salon_lamp").Yaw; if (G.World == null) return;
            if (!Has("repair_kit") && !G.World.Prop("old_collar")) c.Spawn("blood_collar", Off("salon_lamp", -.46f, .72f, .765f), lamp + 25f, "old_collar", true); // whoever wore it first
            // in the corner of the glass, behind the first chair
            if (!G.World.Prop("fourth_picture") && c.Spawn("photo_strip", Off("ew_mirror", -1.27f, 1.128f, .95f), StoryContext.At("ew_mirror").Yaw, "fourth_picture", true) is { } strip && strip) strip.transform.rotation *= Quaternion.Euler(-90f, 0f, 0f);
            SecondGlass(c);
        }
        /// <summary>Every hairdresser has two: one to look into, and one to show how it is from behind. This one stands where a customer would see his neck. Somebody has ticked him off, at some time tonight, and he has carried it about on his back since. Nobody says it.</summary>
        static void SecondGlass(StoryContext c)
        {
            const string behind = "his_second_glass"; if (Plan("ew_salon_salon_station_2") is not { } front) return; c.Spawn("mirror_stand", front.Pos + new Vector3(-2.7f, 0f, -.6f), 55f, behind, true); G.World.FacingGlass(front.Id, behind); c.OnLeave(() => G.World?.FacingGlass(null, null));
        }
        /// <summary>All of it is in his bag: the kit, the key with the name on it, and a packet that was meant for the eighth plate.</summary>
        static void HouseEnd(StoryContext c) { c.HasWith("repair_kit car_key crackers"); c.Set(Chalked, true); c.Set(FurtherOut, true); if (Unseen(PropAt("ew_court_food_chair_8", c.Me), .6f)) EighthChair(); if (He is { } p) { p.EyesOn = true; p.SpeedScale = 1f; } GoesUnseen(); }

        static async Awaitable HeLivesHere(StoryContext c)
        {
            c.Objective("c4_23_ui_01", "ew_site", "c4_23_ui_01_hint"); using (c.Goal("goto", "ew_mid", StoryContext.Pos("ew_mid"), 2f)) await c.Until(() => In(c, Wing) || c.Speedrun && Below(c)); /* through the boiler room one gets under the wing without having been in it: then the stairs up are the way in */ if (c.Speedrun && Below(c)) { await OnTheWay(c); return; } int evening = c.Loading ? c.Get(HisSteps, 0) : 0;
            c.Music(MusicState.None, 4f); c.SideRoom("ew_pets"); c.SideRoom("ew_travel"); int looked = 0; bool he = false, sewed = false; Rooms(c, () => looked++, () => he); float since = c.Now, patience = evening > 0 ? 6f : c.Loading ? 50f : c.ByDiff(130f, 105f, 90f), full = -1f;
            bool Took() => Has("car_key") || Has("repair_kit") || Has("appointment_book"); bool Ready() => Below(c) || In(c, Wing) && (looked >= 2 && (Took() || c.Room == "ew_salon") || c.Now - since > patience || Full());
            bool kit = false, key = false; bool Full() { kit |= Has("repair_kit"); key |= Has("car_key"); if (!kit || !key) return false; if (full < 0f) full = c.Now; return c.Now - full > 15f; } // he has had in his hand all he came for: whoever runs through the rooms is not left standing in them

            if (evening == 0) foreach (var stop in new[] { "ew_table", "ew_portraits", "salon_book" }) using (c.Goal("goto", stop, StoryContext.Pos(stop), 1.2f)) await c.Until(() => Ready() || c.Near(stop, 1.7f));
            if (evening == 0) foreach (var thing in new[] { "repair_kit", "car_key" }) using (c.Goal("interact", thing, G.Things?.Def(thing)?.Pos ?? StoryContext.Pos("salon_lamp"), 1.6f)) await c.Until(() => Ready() || Has(thing));
            using (c.Goal("wait", "home")) await c.Until(Ready); await Quiet(c); if (!Below(c)) await c.Wait(c.Speedrun ? .5f : 3.5f);

            if (!Below(c) && evening < 5) { he = true; if (evening == 0) { c.Keep(HisThings, Carries()); c.Reached(HisSteps, 1); } sewed = await HeComesHome(c, Mathf.Max(0, evening - 1)); he = false; if (!Below(c)) { c.Keep(HisThings, Carries()); c.Reached(HisSteps, 5); } }
            if (!Below(c))
            {
                c.Set(FurtherOut, true); c.Set(Chalked, true); c.Beside(async b => { await b.Until(() => Unseen(PropAt("ew_court_food_chair_8", b.Me), .6f)); EighthChair(); }); c.Music(MusicState.Unease, 6f);
                using (c.Goal("goto", "ew_stairs_top", StoryContext.Pos("ew_stairs_top"), 1.5f)) await c.Until(() => G.Player?.HidingIn == null || Below(c)); if (sewed && !Below(c)) { await c.Wait(1.4f); await Quiet(c); await c.Say("c4_23_danny_04"); }
                c.Objective("c4_23_ui_01", "ew_stairs_top"); c.Beside(b => Mops(b, () => Below(b)));
            }
            await OnTheWay(c);
        }

        /// <summary>The way he takes himself: his coats, his keys, his stairs. Whoever has left the key under the lamp finds it on the hook here, with the name to the front.</summary>
        static async Awaitable OnTheWay(StoryContext c)
        {
            c.Beside(async b => { await b.Until(() => In(b, "ew_end") && !Has("car_key")); if (G.Things?.Def("car_key") == null) return; G.Things.Hook("car_key", "ew_stairs_top"); G.Things.Place("car_key"); b.Sfx("keys_jingle", StoryContext.Up("ew_stairs_top", 1.4f), .35f); });
            if (!Below(c) && !Has("car_key") && G.Things?.Def("car_key") is { } key) using (c.Goal("interact", "car_key", G.Things.Object("car_key") is { } o && o ? o.transform.position : key.Pos, 1.6f)) await c.Until(() => Has("car_key") || Below(c) || In(c, "ew_end"));
            using (c.Goal("goto", "park_stairs", StoryContext.Pos("park_stairs"), 1.6f)) await c.Until(() => Below(c)); c.Done();
        }

        static void Rooms(StoryContext c, Action looked, Func<bool> he)
        {
            async Awaitable See(StoryContext b, string what, Vector3 at, float range, string line, bool counts = true) { await Noticed(b, at, range); if (counts) looked(); if (line == null || !b.First(what)) return; await b.Until(() => !he() && !b.S.Speaking); if (b.Near(new Vector3(at.x, b.Me.y, at.z), range + 4f)) await b.Say(line); }
            Vector3 pot = PropAt("ew_court_planter_fern_1", StoryContext.Pos("ew_table")) + Vector3.up * .7f, plate = (G.Things?.Def("crackers")?.Pos ?? StoryContext.Pos("ew_table")) + Vector3.up * .05f, frames = PropAt("ew_portrait_portrait_frames_1", StoryContext.Pos("ew_portraits")) + Vector3.up * .7f;
            c.Beside(async b => { await Noticed(b, pot, 2.4f); b.Sfx("drip", pot, .5f); await See(b, "plants", pot, 3f, "c4_23_danny_01", false); }); c.Beside(b => See(b, "dinner", plate, 3f, "c4_23_danny_03")); c.Beside(b => See(b, "portraits", frames, 4f, "c4_23_danny_02")); c.Beside(async b => { await Noticed(b, frames, 4f); await b.Wait(1.5f); PlanLamps.Sink(b, "portrait_key", 1f, b.NG ? .55f : .3f, 8f); }); // the lamp over the thirty years tires while he counts them
            c.Beside(b => See(b, "salon", StoryContext.Up("salon_lamp", 1f) + StoryContext.At("salon_lamp").Forward * .7f, 4.5f, null));

            void Got(string id, string what)
            {
                if (what != "given") return; Vector3 at = c.InFront(); if (id == "repair_kit") { c.Sfx("cloth_move", at, .6f); return; }
                if (id == "car_key") { c.Sfx("keys_jingle", at, .6f); G.UI?.Toast(StoryContext.T("c4_23_ui_02"), 4f); if (!Has("crackers") && Unseen(plate, 0f)) c.HasWith("crackers"); c.S.Progress(); }
                if (id == "appointment_book") { c.Sfx("paper_slide", at, .7f); G.UI?.AddNote("c4_23_note_01"); if (!he()) G.UI?.ShowNote("c4_23_note_01"); c.S.Progress(); }
            }
            Ev.ThingChanged += Got; c.OnLeave(() => Ev.ThingChanged -= Got);
        }

        // ---- he comes home
        /// <returns>he has sewn, and somebody was near enough to hear it</returns>
        static async Awaitable<bool> HeComesHome(StoryContext c, int step = 0)
        {
            var p = He; if (p == null || G.Layout == null || !G.Layout.Has("ew_site")) return false; var leaf = G.World?.Door("d_ew_site"); bool front = !c.Near("ew_site", 9f); // whoever stands at the plain door hears him on the stairs instead
            Vector3 door = Off("ew_site", 0f, -1.4f, 1.3f), from = front ? Off("ew_site", 0f, -3.4f) : StoryContext.Pos("park_stairs"), heard = front ? door : StoryContext.Up("ew_stairs_top", 1f); if (!Unseen(from)) await c.Until(() => Unseen(from), 8f);
            c.Hush(); c.Music(MusicState.Dread, 2f); c.Sfx("peeky_hum", heard, 1f); using var under = c.Goal("hide", Nearest(c, sheets), StoryContext.Pos(Nearest(c, sheets) ?? "ew_mid"), 1.2f); await c.Wait(2.6f); c.Sfx("keys_jingle", heard, .8f); await c.Wait(c.ByDiff(4f, 3f, 2f));

            p.Appear(from, YawTo(from, heard), PeekyState.Display); p.Lethal = false; p.EyesOn = false; c.OnLeave(() => { if (He is { } h) { h.EyesOn = true; h.SpeedScale = 1f; } }); bool near = false; void Got(int n) { step = n; if (n < 4) c.Reached(HisSteps, n + 1); } Vector3 chair = PropAt("ew_salon_salon_chair_1", StoryContext.Pos("ew_mirror")), lamp = StoryContext.Pos("salon_lamp"), glass = Off("ew_mirror", 0f, .45f, 1.9f), hook = Off("ew_site", 1.1f, -1.2f);
            async Awaitable Evening(StoryContext b)
            {
                p.SpeedScale = .74f;
                if (step > 0 && front && Flat(p.Transform.position, from) < 1f) { leaf?.Open(1.4f); await b.Wait(.7f); p.LeadTo(Off("ew_site", .6f, -.2f)); await Arrives(b, p, Off("ew_site", .6f, -.2f), 9f); leaf?.Close(2.2f); }
                if (step == 0) { if (front) { leaf?.Open(1.4f); await b.Wait(.7f); p.LeadTo(Off("ew_site", .6f, -.2f)); await Arrives(b, p, Off("ew_site", .6f, -.2f), 9f); leaf?.Close(2.2f); await Deed(b, p, "put_back", hook + Vector3.up * 1.35f, 2.2f); b.Sfx("keys_jingle", hook + Vector3.up * 1.4f, .6f); } Got(1); }
                if (step == 1) { p.LeadTo(lamp); await Arrives(b, p, lamp, 40f, null, .8f); b.Sfx("item_pick", lamp + Vector3.up, .5f); await b.Wait(1.1f); Got(2); }
                if (step == 2)
                {
                    // The fur has come open at the waist. Under it runs a seam, all the way round, the kind that lets a figure be taken apart. He sews over it.
                    near |= Close(b); p.SetPose("torn", .3f); b.Beside(async x => { await x.Wait(2.2f); for (int i = 0; i < 3; i++) { x.Sfx("peeky_stitch", chair + Vector3.up * .9f, .8f, .96f + i % 2 * .05f); await x.Wait(1.5f); } }); await Deed(b, p, "sit", chair, 6.4f); near |= Close(b); p.SetPose("whole", .4f); p.Smile = .15f; float long_ = b.ByDiff(7f, 9f, 12f);
                    b.Beside(async x => { for (float t = 1.6f; t < long_; t += 1.7f) { await x.Wait(1.7f); if (p.State != PeekyState.Caring) return; x.Sfx("peeky_stitch", HisEye(p), .55f, .98f + t * .004f); } }); await Deed(b, p, "sew", chair, long_); near |= Close(b); Got(3);
                }
                if (step == 3)
                {
                    p.Smile = .15f; await Deed(b, p, "quiet", glass + Vector3.down * 1.1f, 2.6f); /* one hand on the shelf, his face close to the glass */ for (float t = 0f; t < 1.6f; t += b.Dt) { p.Smile = Mathf.Lerp(.15f, 1f, t / 1.6f); await b.Frame(); } await b.Wait(1.2f); b.Sfx("peeky_hum", HisEye(p), .9f); near |= Close(b); await b.Wait(2.6f); Got(4);
                }
                Vector3 inside = StoryContext.Pos("ew_site"), outside = Off("ew_site", 0f, -3.4f); p.LeadTo(inside); await Arrives(b, p, inside, 40f); leaf?.Open(1.2f); p.LeadTo(outside); await Arrives(b, p, outside, 8f); leaf?.Close(2.4f); await b.Until(() => p.Transform == null || Unseen(p.Transform.position, 1.6f), 12f); p.Vanish();
            }
            bool Close(StoryContext b) => In(b, "ew_salon") || Flat(b.Me, chair) < 12f;
            await HisEvening(c, p, Evening, () => LooksAt(p, 13f, 62f), () => G.Player?.HidingIn != null, () => Below(c) || !In(c, Wing), c.ByDiff(6f, 4.5f, 3f));
            if (step < 4) return false; c.Music(MusicState.None, 3f); await c.Wait(c.Speedrun ? 1f : 4.5f); c.Sfx("lift_ding", StoryContext.Up("lift_g_door", 2.2f), .45f); await c.Wait(1.2f); return near;
        }

        /// <summary>Whoever does not leave hears him once more. This time he only wipes the floor, from the fountain to the plants and back.</summary>
        static async Awaitable Mops(StoryContext c, Func<bool> over)
        {
            await c.Wait(c.ByDiff(120f, 100f, 80f)); await c.Until(() => over() || In(c, Wing) && !c.Near("ew_site", 14f) && G.Player is { Locked: false }); var p = He; if (over() || p == null || p.State != PeekyState.Dormant || !c.First("he_mops")) return; Vector3 from = Off("ew_site", 0f, -3.4f), court = StoryContext.Pos("ew_table"), mid = StoryContext.Pos("ew_mid"), bucketAt = new Vector3(-.9f, 0f, .8f); var leaf = G.World?.Door("d_ew_site");
            c.Sfx("trolley_roll", from, .5f); await c.Wait(1.5f); p.Appear(from, YawTo(from, mid), PeekyState.Display); p.Lethal = false; p.EyesOn = false; p.SpeedScale = .7f; c.OnLeave(() => { if (He is { } h) { h.EyesOn = true; h.SpeedScale = 1f; } }); leaf?.Open(1.4f); p.LeadTo(mid); await Arrives(c, p, mid, 40f, over, 1f);
            if (Unseen(mid + bucketAt, .6f)) c.Spawn("mop_bucket", mid + bucketAt, 24f, "his_bucket"); c.Sfx("water_splash", mid + bucketAt, .35f, 1.1f);
            for (int i = 0; i < 6 && !over(); i++) { var on = Vector3.Lerp(mid, court, i < 4 ? i / 3f : (6 - i) / 3f) + new Vector3(i % 2 == 0 ? .5f : -.5f, 0f, 0f); if (i == 4) c.Sfx("water_splash", on, .3f, 1.1f); await Deed(c, p, "mop", on, 6.5f, over); }
            p.LeadTo(from); await Arrives(c, p, from, 40f, over, 1f); leaf?.Close(2.4f); await c.Until(() => over() || p.Transform == null || Unseen(p.Transform.position, 1.6f), 15f); p.Vanish();
        }
    }
}
