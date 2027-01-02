using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // co1.02: twenty rooms, nineteen lamps.
    public sealed partial class CoopNight1
    {
        const string Gary = "guard"; static string LampOf(int room) => "home_" + room;
        /** the middle of a room, or beside what stands there */ static Vector3 Room(int n) { switch (n) { case 2: return P(-16.85f, 5f, -42.95f); case 5: return P(-28.15f, 5f, -43.15f); case 7: return P(-27.5f, 5f, -29.2f); case 8: return P(-27.5f, 5f, -37.5f); case 17: return P(4.5f, 5f, -48.65f); } var r = G.Layout.Areas[LampOf(n)].XZ; return new Vector3(r.center.x, 5f, r.center.y); }
        static Beat Beds()
        {
            float began = 0f, pause = 0f, on = 0f; int from = 0;
            return new PairBeat
            {
                Id = "co1.02_which_bed", Building = "c1.08", Setup = BedsSetup, End = c => { G.Enemies?.Despawn(Gary); Num(c, N, 0); Num(c, M, 0); },
                Steps = new[]
                {
                    // 0: a minute that belongs to them
                    new PairStep { Enter = c => { began = c.Now; HideGoal(c); }, Danny = FreeMinute, Zoe = FreeMinute, Over = c => c.Now - began > (Kit.Bot ? 25f : 60f) },
                    // 1: he goes from room to room. N is the room he is on his way to, M whom he has found
                    new PairStep
                    {
                        Enter = c => { pause = on = 0f; from = 0; HideGoal(c); if (c.Two.Num(N) == 0) Num(c, N, 1); }, Danny = TheRound, Zoe = TheRound, Done = (c, night) => night.Set(N, LampRound.Rooms),
                        Over = c =>
                        {
                            var g = G.Enemies?.Character(Gary); int n = Mathf.Max(1, c.Two.Num(N)); if (n > LampRound.Last) return true; if (g?.Transform == null) return false; if (from != n) { from = n; on = 0f; }
                            if (pause > 0f) { pause -= c.Dt; return false; } on += c.Dt; if (c.Two.Num(M) == 0 && Finds(g) is var who && who >= 0) { c.Two.Set(M, 1 + who); pause = 11f; return false; }
                            float leg = LampRound.Leg(Vector3.Distance(n > 1 ? Room(n - 1) : StoryContext.Pos("home_entry"), Room(n))); if (on < leg && !(on > LampRound.RoomSeconds && Close(g.Transform.position, Room(n), 1.6f)) && on < leg * 1.6f) return false; if (n == LampRound.Last) return true; c.Two.Set(N, n + 1); return false;
                        }
                    },
                    // 2: he goes home. Somebody else does the last lamp
                    Scene(null, TheTwentieth, HideGoal)
                }
            };
        }
        static void HideGoal(StoryContext c) => c.Objective("co1_02_ui_03", null, "co1_02_ui_03_hint");
        static void BedsSetup(StoryContext c, int step)
        {
            c.Stage(new Stage { At = "home_entry", Light = LightPreset.Open, Music = MusicState.MallClosing, Viewers = 23 }); if (step == 0 && G.Layout?.RoomAt(c.Me + Vector3.up * .3f) == null) { var door = StoryContext.At("home_entry"); G.Player?.Teleport(door.Pos + Quaternion.Euler(0f, door.Yaw, 0f) * new Vector3(Mine == 0 ? -.45f : .45f, 0f, 0f), door.Yaw); } /* out of the car: its ground is gone */ c.Allow(); if (step == 0) Num(c, M, 0); int dark = step == 0 ? 0 : step == 1 ? Mathf.Max(0, c.Two.Num(N) - 1) : step == 2 ? LampRound.Last : LampRound.Rooms;
            G.World?.OwnPower("lamp_home_", true); for (int i = 1; i <= LampRound.Rooms; i++) G.World?.SetLamps(LampOf(i), i > dark, "guard"); c.Beside(b => b.Fade(0f, .8f)); // the car left them in the dark
            if (G.World != null && !G.World.Prop("first_sheet_14")) Kit.Thing(c, "sheet_air", P(-16.5f, 5.75f, -38.4f), 0f, "first_sheet_14"); // what lies under it belongs to somebody else's night
        }
        static readonly string[] Places = { "hide_closet_14", "hide_shower" };
        static async Awaitable FreeMinute(StoryContext c)
        {
            using var hide = c.Goal("hide", Places[Mine], StoryContext.At(Places[Mine]).Pos, 1.2f); await c.Wait(5f); await Bark(c, "co1_02_zoe_02", "co1_02_danny_03"); c.Beside(b => Remarks(b)); await c.Until(() => false);
        }
        /// <summary>One lies in a good place and looks at how badly the other one is hidden. Never both at once, and each only once.</summary>
        static async Awaitable Remarks(StoryContext c)
        {
            if (!c.First("first_remarks")) return; var seen = new HoldMeter[] { new(2f), new(2f) };
            while (c.Two.Step < 2) { for (int i = 0; i < 2; i++) if (HideOf(i) != null && HideOf(1 - i) != null && seen[i].Tick(Sees(i, Chest(1 - i), 15f), c.Dt) && c.First("first_remark_" + i)) await Bark(c, i == 1 ? "co1_02_zoe_03" : "co1_02_danny_04"); await c.Frame(); }
        }
        static int Finds(ICharacter g)
        {
            var at = g.Transform.position; for (int i = 0; i < 2; i++) { if (!Plays(i)) continue; string hide = HideOf(i); bool good = hide == null || G.Layout.Hide.TryGetValue(hide, out var h) && h.Good, breath = i == Mine ? G.Player.HoldingBreath : Him.HoldingBreath, low = i == Mine ? G.Player.IsCrouching : Him.Crouching, sight = G.World != null && G.World.CanSee(at + Vector3.up * 1.6f, EyeOf(i)) && (i != Mine || G.Player.VisibleFrom(at + Vector3.up * 1.6f)); if (LampRound.Finds(at, g.Transform.forward, Feet(i), hide != null, good, breath, low, sight, NoiseOf(i))) return i; }
            return -1;
        }
        static ICharacter Guard(StoryContext c, Vector3 at, float yaw) => G.Enemies?.Character(Gary) ?? c.Person("guard", Gary, at, yaw);
        /// <summary>The same man on both machines: the state says to which room he is going, and he goes there.</summary>
        static async Awaitable TheRound(StoryContext c)
        {
            int n = Mathf.Max(1, c.Two.Num(N)); var g = Guard(c, n > 1 ? Room(n - 1) : StoryContext.Pos("home_entry"), 0f); c.Beside(b => Remarks(b)); c.Beside(async b => { await b.Wait(2f); b.Sfx("guard_whistle", g?.Transform ? g.Transform.position + Vector3.up * 1.6f : null, .5f); }); c.Sfx("keys_jingle", StoryContext.Up("home_entry", 1.2f), .7f);
            using var hide = c.Goal("hide", Places[Mine], StoryContext.At(Places[Mine]).Pos, 1.2f); int going = 0; bool told = c.Two.Num(M) != 0;
            while (true)
            {
                int now = Mathf.Max(1, c.Two.Num(N)); if (!told && c.Two.Num(M) != 0) { told = true; going = 0; await Found(c, g, c.Two.Num(M) - 1); continue; }
                if (now != going)
                {
                    if (going > 0) for (int i = going; i < now; i++) { G.World?.SetLamps(LampOf(i), false, "guard"); c.Sfx("lamp_off", Room(i) + Vector3.up * 1.4f, .8f); } going = now;
                    if (g?.Transform) { float way = Vector3.Distance(g.Transform.position, Room(now)); g.Play("walk", .2f); g.MoveTo(Room(now), Mathf.Clamp(way * 1.35f / LampRound.Leg(way), .9f, 2.2f)); }
                }
                await c.Frame();
            }
        }
        /// <summary>He is not even surprised. It costs a minute and a joke, and he does not look twice.</summary>
        static async Awaitable Found(StoryContext c, ICharacter g, int who)
        {
            if (g?.Transform == null) return; g.MoveTo(g.Transform.position, 1f); if (who == Mine && G.Player?.HidingIn != null) G.Player.LeaveHiding(); c.S.Place("crowd", g.Transform); g.LookAt(who == Mine ? G.Player?.Transform : G.Coop?.Partner); await c.Wait(.7f); Kit.Act(g, "point", "idle"); await c.Say("co1_02_crowd_01"); await c.Wait(1.2f); g.LookAt(null); c.S.Place("crowd", null); g.Play("idle", .3f); await c.Wait(5f); // he turns to a lamp for as long as it takes to go round the bed
        }
        static async Awaitable TheTwentieth(StoryContext c)
        {
            using var wait = c.Goal("hide", Places[Mine], StoryContext.At(Places[Mine]).Pos, 1.2f); var g = Guard(c, Room(LampRound.Last), 0f); G.World?.SetLamps(LampOf(LampRound.Last), false, "guard"); c.Sfx("lamp_off", Room(LampRound.Last) + Vector3.up * 1.4f, .8f); await c.Wait(1.2f);
            Vector3 mouth = g?.Transform ? g.Transform.position + Vector3.up * 1.6f : StoryContext.Up("home_landing", 1.6f); c.Caption("co1_03_crowd_01", mouth, 3f); Kit.Sfx(c, "guard_mumble", "guard_whistle", mouth, .5f); await c.Wait(1.5f);
            if (g?.Transform) { g.Play("walk", .2f); Vector3 top = StoryContext.Pos("home_stairs_top"), foot = StoryContext.Pos("home_stairs_foot"); g.MoveTo(top, 1.6f); await c.Until(() => !g.Transform || Close(g.Transform.position, top, 1.2f), 18f); g.MoveTo(foot, 1.3f); await c.Until(() => !g.Transform || Flat(g.Transform.position, foot) < 1.4f, 13f); }
            G.Enemies?.Despawn(Gary); c.Music(MusicState.None, 3f); c.Sfx("shutter_slam", StoryContext.Up("main_doors", 1.5f), .4f); await c.Wait(4f); G.World?.SetLamps(LampOf(LampRound.Rooms), false, "peeky"); c.Sfx("lamp_off", Room(LampRound.Rooms) + Vector3.up * 1.4f, .9f); await c.Wait(3f); await Bark(c, "co1_02_zoe_04", "co1_02_danny_05"); c.Done();
        }
    }
}
