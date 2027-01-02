using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // Chapter 3, below. Light is the only thing that holds them, the work needs both hands and his back, and everybody down here is waiting for something that was said in 1996.
    // Store: Ch3.Store.cs. The three tapes: Ch3.Tapes.cs. Diesel: Ch3.Dock.cs. Chapel and glass: Ch3.Chapel.cs. Engine: Ch3.Engine.cs. Plinth 7 and the lift: Ch3.Window.cs.
    public sealed partial class Ch3 : Chapter
    {
        public override string Id => "ch3"; public override int Order => 3;

        /// <summary>Flags of this chapter that later ones may read. c3.05: "" not seen, "out", "lit". c3.10: "" on the floor, "held", "laid".</summary>
        public const string No3Up = "no3_up", CandleN = "candle_n", AngelOpen = "angel_open", Daffodil = "daffodil", Cracked = "glass_cracked", FallenUp = "fallen_up", HoldFound = "hold_found", Ticks = "stock_ticks";

        public override IEnumerable<Beat> Beats()
        {
            yield return new Beat { Id = "c3.01_light_is_looking", Checkpoint = true, Setup = BulbSetup, Run = LightIsLooking };
            yield return new Beat { Id = "c3.02_sixty_one", Checkpoint = true, Setup = StoreSetup, Run = SixtyOne, End = StoreEnd };
            yield return new Beat { Id = "c3.03_tape_opening_day", Checkpoint = true, Setup = OpeningSetup, Run = OpeningDay, End = Charged, Assume = Charged };
            yield return new Beat { Id = "c3.21_the_dock", Checkpoint = true, Already = HasDiesel, Setup = DockSetup, Run = TheDock };
            yield return new Beat { Id = "c3.04_tape_hour_nine", Setup = HourNineSetup, Run = HourNine };
            yield return new Beat { Id = "c3.05_chapel", Checkpoint = true, Setup = ChapelSetup, Run = SitAMinute };
            yield return new Beat { Id = "c3.06_someone_on_the_glass", Already = c => EngineOn || Fuelled, Setup = GlassSetup, Run = OnTheGlass, End = GlassEnd, Assume = c => c.Set(Cracked, true) };
            yield return new Beat { Id = "c3.07_generator", Checkpoint = true, Already = c => EngineOn, Setup = EngineSetup, Run = StartIt };
            yield return new Beat { Id = "c3.08_lights_on", Setup = LightsSetup, Run = LightsOn, End = LightsEnd };
            yield return new Beat { Id = "c3.09_nells_window", Checkpoint = true, Setup = WindowSetup, Run = NellsWindow, End = WindowEnd };
            yield return new Beat { Id = "c3.10_tape_the_line", Checkpoint = true, Setup = LineSetup, Run = TheLine };
            yield return new Beat { Id = "c3.11_going_up", Checkpoint = true, Setup = LiftSetup, Run = GoingUp, End = LiftEnd };
        }

        // ---- what all of them need
        static bool On(string cfg) => G.Settings != null && G.Settings.On(cfg);
        static bool EngineOn => G.Run != null && G.Run.Panels.On(NightPanels.Engine); static bool Fuelled => (NightWork.Now?.Engine.Fuel ?? 0f) >= 1f; static bool HasCan => G.Things != null && G.Things.Has(NightWork.Can);
        static bool HasDiesel(StoryContext c) => EngineOn || Fuelled || HasCan;
        /// <summary>One viewer. Below ground nobody else has ever stayed.</summary>
        static void Below(StoryContext c, string at, MusicState music, LightPreset light = LightPreset.Blackout)
        {
            c.Stage(new Stage { At = at, View = ViewMode.First, Light = light, Music = music, Crowd = "none", Rec = true, Viewers = 1 }); c.Allow(); Settled(c); Ch1.Stars(c); Ch2.OccupiedCard(c); Reels.Hanger(c, false); StairsLocker(c);
        }
        /// <summary>A point beside an anchor, in metres of the plan: east, south, up.</summary>
        static Vector3 By(string anchor, float east, float south, float up = 0f) => StoryContext.Pos(anchor) + new Vector3(east, up, -south);
        static float YawTo(Vector3 from, Vector3 to) { var d = to - from; d.y = 0; return d.sqrMagnitude < 1e-4f ? 0f : Quaternion.LookRotation(d).eulerAngles.y; }
        static float Flat(Vector3 a, Vector3 b) { a.y = b.y; return (a - b).magnitude; }
        /// <summary>Whoever stands there is in his picture and in light. In the dark nothing down here counts as seen.</summary>
        static bool Shown(Vector3 feet) => G.Player != null && G.Player.Sees(feet + Vector3.up * 1.2f, .06f) && (G.World == null || G.World.LightAt(feet + Vector3.up) > .1f);
        static bool InView(Vector3 at) => G.Player != null && G.Player.Sees(at, .04f);
        /** asked every frame: makes no garbage */ static bool Among(string room, string rooms) { if (string.IsNullOrEmpty(room)) return false; for (int at = 0; (at = rooms.IndexOf(room, at, StringComparison.Ordinal)) >= 0; at += room.Length) { int end = at + room.Length; if ((at == 0 || rooms[at - 1] == ' ') && (end == rooms.Length || rooms[end] == ' ')) return true; } return false; }
        static ILamp Lamp(string plan, string old = null) => G.World?.Lamp(plan) ?? (old != null ? G.World?.Lamp(old) : null);
        static Vector3 PropAt(string id, Vector3 otherwise) { var p = G.World?.Prop(id); return p ? p.transform.position : otherwise; }
        static IMannequin Figure(string id, Vector3 at, float yaw, string pose, MannequinState state = MannequinState.Prop, int number = 0) { var m = G.Enemies?.Mannequin(id) ?? G.Enemies?.SpawnMannequin(id, at, yaw, pose, number); if (m != null) m.State = state; return m; }
        /// <summary>He has it in front of his eyes for as long as it takes to understand it.</summary>
        static async Awaitable Noticed(StoryContext c, Func<Vector3> what, float range, float seconds = .7f, float half = 16f) { var m = new HoldMeter(seconds, 1f); while (!m.Tick(G.Player != null && (G.Player.EyePos - what()).sqrMagnitude < range * range && c.Looking(what(), half) && InView(what()), c.Dt)) await c.Frame(); }
        static async Awaitable Quiet(StoryContext c, float limit = 12f) { await c.Until(() => !c.S.Speaking, limit); }
        /// <summary>What the chat says when a clip of this place is in the box.</summary>
        static void WhenFilmed(StoryContext c, string spot, params (float, string)[] lines) { void Done(string id) { if (id == spot) c.ChatAt(lines); } Ev.FilmSpotDone += Done; c.OnLeave(() => Ev.FilmSpotDone -= Done); }

        /// <summary>No input for some seconds. Nothing down here comes for somebody who has put the mouse down.</summary>
        sealed class Rest { Vector3 at, look; public float Seconds { get; private set; } public bool Tick(StoryContext c, float after) { var p = G.Player; if (p == null) return false; if ((p.Transform.position - at).sqrMagnitude > .0009f || (p.LookDir - look).sqrMagnitude > .0004f) { at = p.Transform.position; look = p.LookDir; Seconds = 0f; } else Seconds += c.Dt; return Seconds > after; } }

        /// <summary>For the Setup of every scene of chapter 4 and of the last round: what he has left behind down here is still there, and what he began can still be finished. The engine hums, No. 3 lies or stands, the flower waits, a hand has gone over the candles.</summary>
        internal static void Keeps(StoryContext c)
        {
            Ch1.Stars(c); Crack(c); Hum(c); Loosened(c); No3(c); Candle(c); Angel(c); OnTheirPlinths(); if (Seen(c, "T6")) DryDaffodil(c); Ch2.OccupiedCard(c); LapCones.Lie(c); StairsLocker(c);
        }

        // ---- things that lie where they lie, whichever scene is running
        static readonly (string note, string title, string line)[] papers =
        {
            ("note_04", "note_04_title", "c3_02_danny_01"), ("note_05", "note_05_title", null), ("note_06", "note_06_title", "c3_04_danny_01"),
            ("note_07", "note_07_title", null), ("note_08", "note_08_title", null), ("note_10", "note_10_title", null),
        };
        static void Reads(StoryContext c, string note, string line)
        {
            c.Sfx("paper_slide", G.Player?.EyePos, .7f); G.UI?.AddNote(note); G.UI?.ShowNote(note); c.S.Progress(); if (note == "note_04") G.UI?.Toast(StoryContext.T("c3_02_ui_list"), 4f); if (line != null && c.First(line)) c.Beside(async b => { await b.Wait(.6f); await b.Until(() => G.UI == null || !G.UI.PhoneOpen, 25f); await Quiet(b); await b.Say(line); });
        }
        /// <summary>Everything in the rooms below that works in any order: his papers, the things with a story, blood that was there before him, the trailer for whoever hauls the chain too early.</summary>
        static void Settled(StoryContext c)
        {
            foreach (var (note, title, line) in papers)
            {
                // The sheet that lies there is numbered without the zero.
                string prop = note.Replace("_0", "_");
                var go = G.World?.Prop(prop); if (!go || prop == "note_4" && G.Things?.Def("stock_list") != null) continue; string n = note, l = line; c.Spot("read_" + prop, go.transform.position + Vector3.up * .04f, title, _ => Reads(c, n, l), 0f, 1.9f, once: false);
            }
            void Thing(string id, string what) { if (what is not ("given" or "taken")) return; if (id == "stock_list") Reads(c, "note_04", "c3_02_danny_01"); else if (id == "consignment_note") Reads(c, "c3_21_note_02", null); else if (id == NightWork.Wedge && c.First("c3_21_danny_05")) c.Beside(async b => { await b.Wait(.5f); await Quiet(b); await b.Say("c3_21_danny_05"); }); }
            Ev.ThingChanged += Thing; c.OnLeave(() => Ev.ThingChanged -= Thing); OldBlood(c); CanWaits(c); c.Beside(Trailer); c.Beside(Carts); c.Beside(async b => { while (PutStock(2) > 0) await b.Frame(); });
        }
        /// <summary>Old and brown, and nobody says a word about it. The setting for blood keeps these: they are stains.</summary>
        static void OldBlood(StoryContext c)
        {
            if (G.Layout == null || !G.Layout.Has("hide_gen_drums")) return; c.Spawn("blood_wall_hands", By("hide_gen_drums", -2.48f, .3f, .42f), 90f, "blood_waited", true);
        }

        // ---- c3.01 : the bulb
        static void BulbSetup(StoryContext c)
        {
            if (c.Version("7") == "hide+") c.Set(LockerOpen, true); Below(c, "stairs_g_door", MusicState.Unease); c.LoopAt("drip", StoryContext.Up("svc_west_mid", 1.8f), .5f, 16f); var b = Lamp("bulb", "svc_west_bulb"); if (b != null) { b.Blink(0f, 0f); b.On = true; }
        }
        /// <summary>Where it stands when he first looks down the corridor, by what this player does with his fear.</summary>
        static Vector3 FirstPlace(StoryContext c, string version) => version switch
        {
            "hide-" => By("svc_west_mid", 1.2f, .9f),                                                                   // below him, where he would run to
            "look-" => By("svc_west_mid", 5.4f, (G.Player?.LookDir.z ?? 0f) > 0f ? .95f : -.95f),                        // on the side he keeps turning away from
            _ => By("svc_west_mid", 6.2f, -.2f),
        };
        const string Locker = "hide_stairs_b", LockerOpen = "stairs_locker";
        /// <summary>For somebody who hides: a locker at the foot of the stairs, open, with room for one. It is nobody's trap. It stands there for the rest of the night, and he can use it whenever he comes by.</summary>
        static void StairsLocker(StoryContext c)
        {
            if (!c.Get(LockerOpen, false) || G.Layout == null || !G.Layout.Has("stairs_b_door")) return; var at = By("stairs_b_door", -.2f, -1.53f); c.Spawn("locker", at, 180f, "locker_stairs_b", true); var inside = at + Vector3.back * .15f; if (!G.Layout.Has(Locker)) G.Layout.Anchors[Locker] = new Layout.Anchor { Id = Locker, Room = "svc_west", Storey = "B", Kind = "locker", Family = "locker", Good = true, Eye = 1.5f, Pos = inside, Yaw = 180f };
            var s = c.Spot(Locker, inside + new Vector3(0f, 1.15f, -.25f), "ui_player_hide_locker", _ => G.Player?.HideIn(Locker), 0f, 1.9f, false, () => G.Player is { HidingIn: null } && HidePlaces.IsFree(Locker)); s.NeedsHands = true;
        }
        /// <summary>He sits in there, and it comes. With every light it stands further along: at the shelf, before the slats, and then on the stairs he came down, with its back to him, looking up. It has gone by, and the corridor is his. What he does when he is afraid was right.</summary>
        /// <returns>it has passed; false: he came out before</returns>
        static async Awaitable<bool> Past(StoryContext c, IMannequin one, Func<bool> lit)
        {
            one.State = MannequinState.Prop; bool In() => G.Player?.HidingIn == Locker; var way = new[] { By("stairs_b_door", 3.6f, .5f), By("stairs_b_door", -.25f, .15f), By("stairs_b_door", -2.7f, .1f) };
            for (int i = 0; i < way.Length; i++)
            {
                Vector3 at = way[i], look = i < 2 ? way[i + 1] : at + Vector3.left; if (Flat(one.Transform.position, StoryContext.Pos("stairs_b_door")) < Flat(at, StoryContext.Pos("stairs_b_door")) && i == 0) continue; // it was nearer already
                await c.Until(() => !In() || !lit() && !Shown(one.Transform.position) && !Shown(at)); if (!In()) return false; for (int k = 0; k < 2; k++) { c.Sfx("mannequin_scrape", Vector3.Lerp(one.Transform.position, at, k * .8f + .1f), .7f); await c.Wait(.7f); } if (!In()) return false; one.SetPose("stand"); one.Teleport(at, YawTo(at, look)); await c.Until(() => !In() || lit()); await c.Until(() => !In() || !lit()); if (!In() && i < 2) return false;
            }
            return true;
        }
        static async Awaitable LightIsLooking(StoryContext c)
        {
            string version = c.Version("7"); var bulb = Lamp("bulb", "svc_west_bulb"); bool talking = false; Vector3 store = StoryContext.Pos("storage_door"), foot = StoryContext.Pos("stairs_b_door"); IMannequin one = null; bool lit = true, past = false; bool Down() => c.Me.y < foot.y + .7f;
            c.Objective("c3_01_obj", "storage_door", "c3_01_obj_hint");

            // two kind voices, never one over the other
            c.Beside(async b =>
            {
                float doll = -99f; await b.Wait(.8f); if (b.SheIsWithHim && !Down()) { doll = b.Now; await b.Say("c3_01_doll_01"); await b.Wait(.5f); await b.Say("c3_01_danny_04"); }
                if (version == "talk+") b.Aside("mind_mom_19"); await b.Until(() => b.Me.y < foot.y + 2.6f); if (b.First("c3_01_danny_01")) { await Quiet(b); await b.Say("c3_01_danny_01"); }
                await b.Until(() => Down() && b.Now - doll > 20f && (one == null || !Among(b.Room, "svc_west") || Flat(one.Transform.position, b.Me) > 4f)); await Quiet(b); talking = true;
                try { G.UI?.Toast(StoryContext.T("c3_01_ui_vm"), 3f); bool heard = await b.Voicemail(3, counts: true); await b.Wait(.7f); if (heard) await b.Say("c3_01_danny_03"); await b.Wait(1.2f); } finally { talking = false; }
            });

            // Three seconds on, three off. Somebody wedged a button in the first year. It stays on for whoever stands still.
            c.Beside(async b =>
            {
                var rest = new Rest(); float t = 0f, on = 3f, off = 3f;
                while (true)
                {
                    await b.Frame(); bool still = rest.Tick(b, 5f) && (G.Player?.Flashlight ?? false); t += b.Dt; if ((talking || still) && lit) t = Mathf.Min(t, on - .4f); // a voice that begins in the dark waits for the light, and then keeps it
                    if (t < (lit ? on : off)) continue; t = 0f; lit = !lit; if (bulb != null) bulb.On = lit; else b.Power("svc_west", lit ? .5f : 0f, .2f); if (lit && b.NG) { on = b.Roll("scene", 1.6f, 4.2f); off = b.Roll("scene2", 1.4f, 4.2f); }
                }
            });

            // One figure. It is an ordinary one: it walks when nobody sees it, and without light nobody sees anything.
            c.Beside(async b =>
            {
                await b.Until(() => b.Me.y < foot.y + 3.4f); one = Figure("bulb_one", FirstPlace(b, version), 0f, "stand"); if (one == null) return; one.Teleport(one.Transform.position, YawTo(one.Transform.position, foot)); float speed = Mathf.Clamp((Flat(one.Transform.position, foot) - 1.2f) / (b.ByDiff(4, 3, 2) * 3f), .6f, 1.5f); one.Speed = speed; bool stared = false, lookedInDark = false;
                void Stepped(string id, Vector3 at) { if (id == "bulb_one" && G.Player != null && G.Player.GazeAngle(at + Vector3.up * 1.2f) < 17f) lookedInDark = true; } Ev.MannequinStepped += Stepped; b.OnLeave(() => Ev.MannequinStepped -= Stepped);
                while (true)
                {
                    await b.Frame(); if (past) { if (one.State != MannequinState.Prop) one.State = MannequinState.Prop; continue; } if (version == "hide+" && !talking && Down() && G.Player is { HidingIn: Locker, SeenHiding: false }) { past = await Past(b, one, () => lit); continue; }
                    bool alone = !Down() || talking || !Among(b.Room, "svc_west mannequin_storage"); var want = alone ? MannequinState.Prop : MannequinState.Hunting; if (one.State != want) one.State = want;
                    // he was looking right at it, and it did not count
                    if (!stared && lookedInDark && Shown(one.Transform.position) && !b.S.Speaking && !talking) { stared = true; await b.Wait(.5f); await b.Say("c3_01_danny_02"); }
                }
            });
            if (version == "hide+" && Lamp(LockerOpen) is { } inside) c.Beside(async b => { while (true) { bool on = G.Player?.HidingIn != Locker; if (inside.On != on) { inside.On = on; b.Sfx("switch_click", inside.Position, .35f); } await b.Frame(); } }); // a lamp like the one in a fridge: whoever is in there has it dark
            await c.Go("storage_door", 1.8f); await c.Until(() => !talking, 60f); await Quiet(c, 8f); c.Done();
            // It stays where the light has caught it. Whoever comes back this way passes it at arm's length.
            if (one != null && !past) one.State = MannequinState.Stalker; if (bulb != null) bulb.On = true;
        }
    }
}
