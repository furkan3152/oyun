using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
namespace OneWatching
{
    // Chapter 2, "Good Luck". He wants to go home, finds every ordinary way closed for an ordinary reason, and writes himself a list. Light, phone, front door, home. From here the picture is his own eyes.
    // The first hour in the dark: Ch2.First.cs. The kit and the doll: Ch2.Doll.cs. Bellamy's, the lamp, the toilets: Ch2.Light.cs, Ch2.Wash.cs. Arcade and gallery: Ch2.Arcade.cs. Film and music: Ch2.Film.cs.
    public sealed partial class Ch2 : Chapter
    {
        public override string Id => "ch2"; public override int Order => 2;

        /// <summary>Flags of this chapter that later ones may read. Hand: "" whole, "open", "bandaged". DeadCamera: "" lies where it fell, "neck", "bag", "gone". Washed: he has been to the toilets with somebody else in there. LeftOn: number of the cabinet that stays on (1 to 8). Learned: one figure crouches now.</summary>
        public const string Hand = "hand", DeadCamera = "dead_camera", Washed = "washed", LeftOn = "cabinet_left_on", Learned = "learned_to_crouch", Listed = "list_made", Picture = "picture_of_the_lights", UpPressed = "up_pressed", BarPushed = "bar_pushed", SheetRead = "sheet_read", Squeezed = "echo_squeezed";
        /// <summary>Where he slept, by his own choice in c1.09: a key of "camps" in layout.json.</summary>
        public const string Camp = "camp";

        public override IEnumerable<Beat> Beats()
        {
            yield return new Beat { Id = "c2.01_first_person", Checkpoint = true, Setup = FloorSetup, Run = FirstPerson, End = FloorEnd, Assume = c => c.Set(DeadCamera, "bag") };
            yield return new Beat { Id = "c2.21_get_your_bag", Checkpoint = true, Already = c => HasIt("backpack") && c.Get(UpPressed, false), Setup = BagSetup, Run = BagBusHome, End = BagEnd, Assume = BagEnd };
            yield return new Beat { Id = "c2.02_exit_wont_open", Already = c => c.Get(BarPushed, false) && c.Get(SheetRead, false), Setup = ExitSetup, Run = ItSaysExit, End = ExitEnd, Assume = ExitEnd };
            yield return new Beat { Id = "c2.03_the_closet_voicemail", Setup = CorridorSetup, Run = SpokenToKindly };
            yield return new Beat { Id = "c2.04_good_luck_doll", Checkpoint = true, Already = c => HasIt("walt_map") && c.Get(Squeezed, false), Setup = DollSetup, Run = SomebodyInThere, End = DollEnd, Assume = c => { c.HasWith("winding_handle gary_torch walkie walt_map"); c.Set(Squeezed, true); c.Set("list_engine", true); } };
            yield return new Beat { Id = "c2.05_bellamys_three_wires", Checkpoint = true, Already = c => Fixed(NightPanels.A), Setup = WiresSetup, Run = ThreeWires, Assume = c => c.Keep(Learned, true) };
            yield return new Beat { Id = "c2.06_under_the_lamp", Checkpoint = true, Setup = LampSetup, Run = LastLamp, End = LampEnd };
            yield return new Beat { Id = "c2.22_the_light_comes_on", Checkpoint = true, Already = c => c.Get(Washed, false), Setup = WashSetup, Run = SmallRoom, End = WashEnd, Assume = c => { c.Set(Washed, true); c.Set(Hand, "bandaged"); c.Set(Marks, ""); } };
            yield return new Beat { Id = "c2.07_arcade_noise", Checkpoint = true, Already = c => Fixed(NightPanels.B), Setup = NoiseSetup, Run = GetYourPhoneBack, End = NoiseEnd, Assume = c => { c.HasWith("fuse_card coin_tin"); if (c.Get(LeftOn, 0) == 0) c.Set(LeftOn, 6); } };
            yield return new Beat { Id = "c2.23_look_what_i_did", Checkpoint = true, Setup = RailSetup, Run = IDidThat, End = RailEnd };
            yield return new Beat { Id = "c2.08_corner_of_your_eye", Setup = GlassSetup, Run = CornerOfYourEye, End = GlassEnd };
            yield return new Beat { Id = "c2.09_nothing_happens", Checkpoint = true, Already = c => Fixed(NightPanels.C), Setup = FilmSetup, Run = NothingHappens, End = FilmEnd };
            yield return new Beat { Id = "c2.10_music_is_on", Checkpoint = true, Setup = MusicSetup, Run = WhyIsTheMusicOn, End = MusicEnd };
            // beside the way
            yield return new Beat { Id = "c2.90_tape_number_eight", Setup = c => Night(c, "info_desk"), Run = SignUps };
            yield return new Beat { Id = "c2.91_tape_mascot_tryout", Setup = c => Night(c, "play_stage"), Run = Tryout };
            yield return new Beat { Id = "c2.95_occupied", Setup = ClosetSetup, Run = Occupied, End = ClosetEnd };
        }

        // ---- what all of them need
        static bool On(string cfg) => G.Settings != null && G.Settings.On(cfg);
        static bool HasIt(string thing) => G.Things != null && G.Things.Has(thing);
        static bool Fixed(string panel) => G.Run != null && G.Run.Panels.Done(panel);
        /// <summary>One viewer, his own eyes, the light of the plan for this beat. early: the first beats, before the desk is what he is looking for.</summary>
        static void Night(StoryContext c, string at, MusicState music = MusicState.None, LightPreset light = LightPreset.Blackout, bool early = false, bool live = true)
        {
            c.Stage(new Stage { At = at, View = ViewMode.First, Light = light, Music = music, Crowd = "none", Live = live, Rec = live, Viewers = 1 }); c.Allow(); if (c.Signal == PhoneSignal.Full) c.Signal = PhoneSignal.Wifi;
            if (c.Loading) { c.Dial(0f, true); DrawMarks(c); if (c.Get(Listed, false)) ShowList(c); }
            Ch1.Stars(c); LapCones.Lie(c); FrontDoor(c); ExitDoor(c); Bleeds(c); DeskKit(c); LittleEcho(c); Gauze(c); if (early) return; OccupiedCard(c); Papers(c); if (Among(c.S.Beat.Prefix, "c2.07 c2.23 c2.08 c2.09 c2.10")) WashLater(c);
        }
        /// <summary>A point beside an anchor, in its own directions: ahead, to its right, up.</summary>
        static Vector3 By(string anchor, float ahead, float right = 0f, float up = 0f) { var a = StoryContext.At(anchor); return a.Pos + a.Rot * new Vector3(right, up, ahead); }
        static float YawTo(Vector3 from, Vector3 to) { var d = to - from; d.y = 0; return d.sqrMagnitude < 1e-4f ? 0f : Quaternion.LookRotation(d).eulerAngles.y; }
        static float Flat(Vector3 a, Vector3 b) { a.y = b.y; return (a - b).magnitude; }
        /** asked every frame: makes no garbage */ static bool Among(string room, string rooms) { if (string.IsNullOrEmpty(room)) return false; for (int at = 0; (at = rooms.IndexOf(room, at, StringComparison.Ordinal)) >= 0; at += room.Length) { int end = at + room.Length; if ((at == 0 || rooms[at - 1] == ' ') && (end == rooms.Length || rooms[end] == ' ')) return true; } return false; }
        static bool Below(StoryContext c, string anchor, float by = 1.5f) => c.Me.y < StoryContext.Pos(anchor).y - by;
        static bool InView(Vector3 at, float margin = .04f) => G.Player != null && G.Player.Sees(at, margin);
        static Vector3 PropAt(string id, Vector3 otherwise) { var p = G.World?.Prop(id); return p ? p.transform.position : otherwise; }
        static IMannequin Figure(string id, Vector3 at, float yaw, string pose, MannequinState state = MannequinState.Prop, int number = 0) { var m = G.Enemies?.Mannequin(id) ?? G.Enemies?.SpawnMannequin(id, at, yaw, pose, number); if (m != null) m.State = state; return m; }
        static Vector3 Face(IMannequin m, float h = 1.55f) => m != null && m.Transform ? m.Transform.position + Vector3.up * h : Vector3.zero;
        /// <summary>A prop by its proper name; until it is built, the closest one there is, or nothing.</summary>
        static GameObject Put(StoryContext c, string type, string standIn, Vector3 at, float yaw, string id, bool keep = false) { if (!AssetCatalog.Get<GameObject>(type)) type = standIn; return type == null ? null : c.Spawn(type, at, yaw, id, keep); }
        /// <summary>The same for a sound.</summary>
        static string Sound(string want, string standIn) => AssetCatalog.Has<AudioClip>(want) ? want : standIn;
        static async Awaitable Quiet(StoryContext c, float limit = 12f) { while (watching) await c.Frame(); await c.Until(() => !c.S.Speaking, limit); }
        static bool Lamp(string id, bool on) { var l = G.World?.Lamp(id); if (l == null) return false; l.On = on; return true; }
        /// <summary>A sign somebody has put up: he reads it where it hangs.</summary>
        static void Sign(string id, float seconds = 5f) => G.UI?.Toast(StoryContext.T(id), seconds);
        static string Fill(string id, string what, int n) => StoryContext.T(id).Replace(what, n.ToString(CultureInfo.InvariantCulture));
        /// <summary>For the bot: one thing after another. The player does them in any order, and none of them is waited for alone.</summary>
        struct Step { public string Kind, Id; public Vector3 At; public float Reach; public Step(string kind, string id, Vector3 at, float reach = 1.6f) { Kind = kind; Id = id; At = at; Reach = reach; } }
        static async Awaitable Steps(StoryContext c, Func<Step> next) { while (true) { var s = next(); if (s.Kind == null) return; using var g = c.Goal(s.Kind, s.Id, s.At, s.Reach); await c.Until(() => next().Id != s.Id, 5f); await c.Frame(); } }
        static Step Take(string thing) { var o = G.Things?.Object(thing); return new Step("interact", thing, o ? o.transform.position : G.Things?.Def(thing)?.Pos ?? default, 1.5f); }

        /// <summary>A place worth filming, and the crowd that is there as long as he films: one line at a time, in order, and nobody left when he lets go.</summary>
        static void Filmed(StoryContext c, string spot, string lines, Func<Vector3> at, float half = 20f, float range = 14f)
        {
            c.Clip(spot, at, half, range); int next = 1; bool on = false; void Shown(string id, float k) => on = id == spot && k > 0f; Ev.FilmProgress += Shown; c.OnLeave(() => Ev.FilmProgress -= Shown);
            c.Beside(async b => { while (next <= 10) { await b.Until(() => on && G.Player != null && G.Player.IsFilming); string id = lines + next.ToString("00"); if (StoryContext.Has(id)) b.Chat(id, 6f); next++; await b.Wait(1.3f, 2.3f); } });
        }

        // ---- his list, the only quest log: light, phone, front door, home. "engine" is squeezed in later
        /// <summary>Whoever plays Lost gets no list: there he has only said it.</summary>
        public static void ShowList(StoryContext c)
        {
            c.Set(Listed, true); if (c.Diff == Difficulty.Lost) return; var words = StoryContext.T("c2_02_ui_01").Split('\n'); var l = new List<ListLine>(); bool engine = c.Get("list_engine", false);
            for (int i = 0; i < words.Length; i++) { if (i == 2 && engine) l.Add(new ListLine(StoryContext.T("c2_04_ui_02"), false, true)); l.Add(new ListLine(words[i], i == 0 && Fixed(NightPanels.A) || i == 1 && Fixed(NightPanels.B))); } G.UI?.PhoneList(l);
        }

        // ---- the front doors, whenever he is there
        static void FrontDoor(StoryContext c)
        {
            float told = -9f; int last = -1;
            void Used(string id) { if (id != "shutter_dead") return; c.Caption("c2_21_cap_01", StoryContext.Up(NightPanels.Motor, 1.2f)); c.Set(UpPressed, true); c.S.Progress(); }
            void Turned(string door, float turns) { int n = Mathf.RoundToInt(turns); if (door != NightWork.FrontDoor || n == last || c.Now - told < .2f && n != 0) return; last = n; told = c.Now; G.UI?.Toast(Fill("c2_21_ui_02", "{turns}", n), 1.6f); }
            void Slipped(string door) { if (door == NightWork.FrontDoor && c.First("dial_slips")) c.Beside(async b => { await b.Wait(2f); await Quiet(b); await b.Say("c2_21_danny_05"); }); }
            Ev.Interacted += Used; Ev.ShutterTurned += Turned; Ev.ShutterSlipped += Slipped; c.OnLeave(() => { Ev.Interacted -= Used; Ev.ShutterTurned -= Turned; Ev.ShutterSlipped -= Slipped; });
            var plate = By(NightPanels.Motor, .82f, -.34f, 1.62f); c.Spot("plate_140", plate, "ui_act_look", _ => { Sign("c2_21_note_01", 6f); if (c.First("plate_140")) c.Beside(async b => { await b.Wait(1.2f); await Quiet(b); await b.Say("c2_21_danny_04"); }); }, 0f, 1.9f, false);
        }

        // ---- papers that lie where they lie, and the tape under the counter
        internal static void Papers(StoryContext c)
        {
            foreach (var (prop, note, title) in new[] { ("note_2", "note_02", "note_02_title"), ("note_3", "note_03", "note_03_title") })
            {
                var go = G.World?.Prop(prop); if (!go) continue; string n = note; c.Spot("read_" + prop, go.transform.position + Vector3.up * .05f, title, _ => { c.Sfx("paper_slide", G.Player?.EyePos, .7f); G.UI?.AddNote(n); G.UI?.ShowNote(n); c.S.Progress(); }, 0f, 1.9f, false);
            }
            Television(c, "tape_3", "T3", "c2.90_tape_number_eight", "crt_tv", "crt_tv", By("info_hook", .42f, -2.3f), StoryContext.At("info_hook").Yaw + 180f, .24f, SignUps); Television(c, "tape_4", "T4", "c2.91_tape_mascot_tryout", "tv_cart_a", "av_cart", By("play_stage", .5f, -2.75f), StoryContext.At("play_stage").Yaw + 180f, 1.05f, Tryout);
        }
        /// <summary>True while he watches a tape: the scene around it waits for him.</summary>
        static bool watching;
        /// <summary>A tape lies there, a television stands near it. The one in the playhouse has blown its fuse; he can have one of his six for it. Each is seen once a night.</summary>
        static void Television(StoryContext c, string tape, string id, string beat, string type, string standIn, Vector3 at, float yaw, float slot, Func<StoryContext, Awaitable> scene)
        {
            Put(c, type, standIn, at, yaw, "tv_of_" + tape, true); var lies = G.World?.Prop(tape); bool dead = id == "T4"; string has = tape + "_taken", label = id == "T3" ? "t3_label" : "t4_label"; if (c.Get("done." + beat, false)) { if (lies) lies.SetActive(false); return; }
            if (c.Get(has, false)) { if (lies) lies.SetActive(false); } else if (lies) c.Spot("take_" + tape, lies.transform.position + Vector3.up * .03f, label, _ => { c.Sfx("item_pick", lies.transform.position); lies.SetActive(false); c.Set(has, true); }, 0f, 1.8f);
            StorySpot s = null; s = c.Spot("play_" + tape, at + Vector3.up * slot, label, _ => { if (dead && G.Game != null && !G.Game.UseItem("fuse")) { c.Sfx("switch_click", at + Vector3.up * slot); G.UI?.Toast(StoryContext.T("th_cart_dead"), 2.5f); return; } watching = true; s.Dispose(); c.Beside(Watch); }, 0f, 2f, false, () => c.Get(has, false) && !watching && !c.S.Speaking && (G.Enemies == null || !G.Enemies.AnyoneHunting)); if (c.S.Beat.Id.StartsWith(dead ? "c2.07" : "c2.04", StringComparison.Ordinal)) c.Extras(tape, s);
            c.OnLeave(() => watching = false);
            async Awaitable Watch(StoryContext b) { try { Vector3 set = at + Vector3.up * slot; if (dead) { b.Sfx("fuse_in", set); await b.Wait(.6f); } b.Sfx("vhs_insert", set); await b.Wait(.9f); b.Sfx("tv_on", set); await b.Wait(.5f); await scene(b); b.Set("done." + beat, true); b.Sfx("vhs_eject", set, .7f); b.S.Progress(); } finally { watching = false; } }
        }

        // ---- what his right hand leaves behind. Chapter 17: on the handle, on the phone, on a switch. Until somebody has been round with a cloth
        const string Marks = "hand_marks"; const int MostMarks = 16;
        static void Mark(StoryContext c, string type, Vector3 at, float yaw)
        {
            string all = c.Get(Marks, ""); if (all.Split(';').Length > MostMarks) return; int n = c.Get("hand_mark_n", 0) + 1; c.Set("hand_mark_n", n); string one = string.Format(CultureInfo.InvariantCulture, "{0}|{1}|{2:0.000}|{3:0.000}|{4:0.000}|{5:0}", n, type, at.x, at.y, at.z, yaw); c.Set(Marks, all.Length > 0 ? all + ";" + one : one); Draw(c, one);
        }
        static void Draw(StoryContext c, string one)
        {
            var p = one.Split('|'); if (p.Length < 6) return; float F(int i) => float.Parse(p[i], CultureInfo.InvariantCulture); c.Spawn(p[1], new Vector3(F(2), F(3), F(4)), F(5), "hand_mark_" + p[0], true);
        }
        static void DrawMarks(StoryContext c) { foreach (var one in c.Get(Marks, "").Split(';')) if (one.Length > 0) Draw(c, one); }
        /// <summary>Somebody has gone after him with a cloth. keep: what he has not found.</summary>
        static void WipeMarks(StoryContext c, Func<Vector3, bool> gone = null)
        {
            var left = new List<string>(); foreach (var one in c.Get(Marks, "").Split(';')) { if (one.Length == 0) continue; var p = one.Split('|'); var at = new Vector3(float.Parse(p[2], CultureInfo.InvariantCulture), float.Parse(p[3], CultureInfo.InvariantCulture), float.Parse(p[4], CultureInfo.InvariantCulture)); if (gone == null || gone(at)) G.World?.Despawn("hand_mark_" + p[0]); else left.Add(one); } c.Set(Marks, string.Join(";", left));
        }
        /// <summary>The wall or the plate in front of his hand: where the print goes, flat on it.</summary>
        static bool Surface(Vector3 towards, out Vector3 at, out float yaw)
        {
            at = default; yaw = 0f; var p = G.Player; if (p == null) return false; var from = p.EyePos; var d = towards - from; if (d.sqrMagnitude < .01f || !Physics.Raycast(from, d.normalized, out var h, d.magnitude + .9f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) || Mathf.Abs(h.normal.y) > .35f) return false;
            at = h.point + h.normal * .006f; yaw = Quaternion.LookRotation(new Vector3(h.normal.x, 0f, h.normal.z)).eulerAngles.y; return true;
        }
        static void Print(StoryContext c, string type, Vector3 towards) { if (Surface(towards, out var at, out float yaw)) Mark(c, type, at, yaw); }
        static void Bleeds(StoryContext c)
        {
            bool Open() => c.Get(Hand, "") == "open";
            void Thing(string id, string what) { if (what != "given" || !Open() || c.Loading && c.S.BeatTime < 1f || G.Things?.HookPos(id) is not Vector3 hook || Flat(hook, c.Me) > 2.6f) return; if (id is "winding_handle" or "gary_torch" or "walkie") Print(c, "blood_finger_tips", hook + Vector3.up * .06f); }
            void Panel(string id, bool on, string who) { if (on && who == "player" && Open() && G.Layout != null && G.Layout.Has(id)) Print(c, "blood_palm", By(id, .8f, .3f, 1.28f)); }
            void Lit(string id, bool on, string who) { if (on && who == "player" && Open() && G.World?.Switch(id)?.Kind == "button") Print(c, "blood_thumb_glass", G.Player.EyePos + G.Player.LookDir); }
            Ev.ThingChanged += Thing; Ev.PanelChanged += Panel; Ev.SwitchChanged += Lit; c.OnLeave(() => { Ev.ThingChanged -= Thing; Ev.PanelChanged -= Panel; Ev.SwitchChanged -= Lit; });
            // while it is fresh, a drop now and then where he has walked
            c.Beside(async b => { while (true) { await b.Until(() => Open() && b.Get("hand_drops", 0) < 7); var from = b.Me; await b.Until(() => Flat(b.Me, from) > 7.5f || !Open()); int n = b.Get("hand_drops", 0); if (!Open() || G.Player == null || G.Player.HidingIn != null || G.Player.IsCrouching) continue; b.Set("hand_drops", n + 1); var side = G.Player.Transform.right * .24f; Mark(b, n % 2 == 0 ? "blood_drop_a" : "blood_drop_b", b.Me + side + Vector3.up * .004f, UnityEngine.Random.Range(0f, 360f)); } });
        }
    }
}
