using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
namespace OneWatching
{
    /// <summary>The one handler of everything that is repaired, wound, poured or switched at night. A place has its prompt whenever the work is possible, in whatever beat; scenes only wait for the result (StoryContext.Work.cs) and ask for facts (G.Run.Panels).
    /// Anchors, grilles and sections come from layout.json. A mall without steps has no such work: this service then does nothing.</summary>
    [ServiceProvider(59)]
    public sealed class NightWork : MonoBehaviour
    {
        public const string FrontDoor = "d_main", Handle = "winding_handle", Can = "fuel_can", Wedge = "mannequin_hand", DownFuse = "fuse_down", GrilleSpot = "wind_", SectionId = NightPanels.Section, Faulted = "section_fault";
        public static NightWork Now { get; private set; } [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetNow() => Now = null;
        public EngineJob Engine { get; private set; } = new(); public ConsoleSections Sections { get; private set; } public ShutterMotor Motor { get; private set; } = new();
        /// <summary>Changes the repair of a panel before it opens (co-op: two hands on one panel). Forgotten with the run.</summary>
        public readonly Dictionary<string, Action<MinigameArgs>> Tune = new();
        /// <summary>What a panel still lacks before anybody can repair it: the words at its door, or null when nothing. Whoever opens it all the same is told by Ev.Interacted(id + Short). Forgotten with the run and after a death: a scene says it in its Setup.</summary>
        public readonly Dictionary<string, Func<string>> Lacks = new(); public const string Short = "_short"; string Lacking(string id) => !Panels.Done(id) && Lacks.TryGetValue(id, out var f) ? f() : null;
        readonly List<StorySpot> spots = new(); NightPlan plan; string beat, at, engineSaved, sectionsSaved, dialSaved, mending; bool busy; CancellationTokenSource run; StorySpot starter, filler, bleeder, up; float noise, tick; Layout planOf;
        static NightPanels Panels => G.Run?.Panels; static bool HasThing(string id) => G.Things != null && G.Things.Has(id); static Difficulty Diff => G.Game?.Difficulty ?? Difficulty.Creator; static string T(string id) => StoryState.T(id);

        void Awake() => Now = this;
        void OnEnable() { Ev.RunStarted += Clear; Ev.MenuEntered += Clear; Ev.BeatStarted += OnBeat; Ev.PanelChanged += OnPanel; Ev.SwitchChanged += OnSwitch; Ev.BookChanged += OnBook; }
        void OnDisable() { Ev.RunStarted -= Clear; Ev.MenuEntered -= Clear; Ev.BeatStarted -= OnBeat; Ev.PanelChanged -= OnPanel; Ev.SwitchChanged -= OnSwitch; Ev.BookChanged -= OnBook; Clear(); if (Now == this) Now = null; }
        void Clear() { run?.Cancel(); run?.Dispose(); run = null; foreach (var s in spots) s.Dispose(); spots.Clear(); starter = filler = bleeder = up = null; busy = false; beat = at = mending = null; Tune.Clear(); Lacks.Clear(); Engine = new(); Sections = null; Motor = new(); engineSaved = sectionsSaved = dialSaved = null; }
        /// <summary>The work of the night can be done. False by day, and in a mall whose layout.json has no steps.</summary>
        public bool Working => spots.Count > 0;
        /// <summary>After a death or a load: whatever was not in the flags of the checkpoint never happened. The next beat reads them.</summary>
        public void Forget() => Clear();
        /// <summary>The other machine has worked on it, or a friend has just joined and got everything.</summary>
        void OnBook(string key)
        {
            if (beat == null || G.Game == null || spots.Count == 0) return;
            if (key == null) { var b = beat; var tune = new Dictionary<string, Action<MinigameArgs>>(Tune); var lacks = new Dictionary<string, Func<string>>(Lacks); Clear(); foreach (var (k, v) in tune) Tune[k] = v; foreach (var (k, v) in lacks) Lacks[k] = v; OnBeat(b); }
            else if (key == "engine_job" && SaveJson.Safe<EngineJob>(G.Game.Get(key, "")) is { } e) { Engine.Join(e); Save(); }
            else if (key == "console_sections" && SaveJson.Safe<ConsoleSections>(G.Game.Get(key, "")) is { } s && Sections != null) { var was = Sections; Sections = s; foreach (var n in s.All) if (s.Lit(n) != was.Lit(n)) Lamps(n, s.Lit(n), "partner"); Save(); }
        }

        void OnBeat(string id)
        {
            if (G.Layout == null || G.Run == null) return; if (planOf != G.Layout) { planOf = G.Layout; plan = new NightPlan(planOf); } at = HandleRule.At(plan, id, G.World?.Step); if (beat == null || BeatOrder.MainLine(id)) beat = id; if (!HandleRule.WorkBegins(plan, at)) { if (spots.Count > 0) { Clear(); beat = id; } return; }
            Read(); if (spots.Count == 0) { run = new CancellationTokenSource(); Build(); }
            // what he took out before there was anything to take it from hangs in its place again
            if (Beats.Chapter(at) >= 4 && Panels.On(NightPanels.Engine)) foreach (var p in Panels.PutBack()) if (p == NightPanels.ConsoleFuse && G.Things?.Def(DownFuse) != null) G.Things.Place(DownFuse);
        }
        void Read()
        {
            string s = G.Game.Get("engine_job", ""); if (s != engineSaved) { engineSaved = s; Engine = s.Length > 0 ? SaveJson.Safe<EngineJob>(s) ?? new() : new(); } if (Panels.On(NightPanels.Engine) != Engine.Running) { if (Engine.Running) Engine.Stop(); else Engine.Done(); }
            s = G.Game.Get("console_sections", ""); if (s != sectionsSaved || Sections == null) { sectionsSaved = s; Sections = (s.Length > 0 ? SaveJson.Safe<ConsoleSections>(s) : null) ?? ConsoleSections.Of(ConsoleSections.Names(G.Layout), "UPPER"); foreach (var n in Sections.All) if (Sections.Lit(n)) Lamps(n, true, null); } Motor = new();
            // the dial stands where he left it, whichever scene is loaded; Setup may still say otherwise
            s = G.Game.Get("front_dial", ""); if (s != dialSaved) { dialSaved = s; if (Front is { } f && s.Length > 0 && SaveJson.Safe<ShutterDial>(s) is { } d) f.Set(d.RunningBack ? 0f : d.Turns, d.SlipsBack, d.Limit); }
            if (!Panels.On(NightPanels.ConsoleFuse)) Cameras();
        }
        /// <summary>From now on a camera sees as long as its section burns. By nobody: it is only how things stand.</summary>
        void Cameras() { foreach (var n in Sections.All) if (!Sections.Lit(n)) Ev.SwitchChanged?.Invoke(SectionId + n, false, null); }
        public void Save() { if (G.Game == null || G.Game.InMenu || Sections == null) return; string s = SaveJson.Text(Engine); if (s != engineSaved) G.Game.Set("engine_job", engineSaved = s); if (Front != null) { s = SaveJson.Text(Front.Dial); if (s != dialSaved) G.Game.Set("front_dial", dialSaved = s); } s = SaveJson.Text(Sections); if (s != sectionsSaved) G.Game.Set("console_sections", sectionsSaved = s); }
        void OnPanel(string id, bool on, string who) { if (id == NightPanels.Engine && on != Engine.Running) { if (on) Engine.Done(); else Engine.Stop(); } if (on && who == "partner" && mending == id) G.Minigames?.Cancel(); /* the other one was quicker */ if (who != "player" && G.Layout != null && G.Layout.Has(id)) G.Audio?.Sfx("breaker_clunk", G.Layout.Get(id).Pos + Vector3.up * 1.4f); }

        /// <summary>The other player has pressed a switch of the console.</summary>
        void OnSwitch(string id, bool on, string who) { if (who != "partner" || Sections == null || !id.StartsWith(SectionId, StringComparison.Ordinal)) return; string n = id.Substring(SectionId.Length); if (Sections.On(n) != on) Sections.Press(n); if (on) Sections.Finish(n); Lamps(n, on, null); }

        // ---- the places
        /// <summary>A prompt at an anchor, if the mall has it.</summary>
        StorySpot Station(string id, string anchor, Func<string> text, Func<bool> when, Action<StorySpot> used, float hold = 0f, float height = 1.2f, float side = 0f, float forward = .45f, bool hands = false)
        {
            if (!G.Layout.Has(anchor)) return null; var a = G.Layout.Get(anchor); var p = a.Pos + Vector3.up * height + a.Forward * forward + Vector3.Cross(Vector3.up, a.Forward) * side; return Put(new StorySpot(id, () => p, text) { HoldSeconds = hold, NeedsHands = hands, When = () => !busy && when(), Used = used, Once = false });
        }
        StorySpot Put(StorySpot s) { s.Add(); spots.Add(s); return s; }
        void Build()
        {
            foreach (var (id, kind, level) in new[] { (NightPanels.A, MinigameKind.Wires, 1), (NightPanels.B, MinigameKind.Breakers, 2), (NightPanels.C, MinigameKind.Projector, 1) }) Station(id, id, () => PanelText(id), () => !Panels.On(id), _ => Panel(id, kind, level), hands: true);
            Station(NightPanels.ConsoleFuse, NightPanels.ConsoleFuse, () => T("th_console_fuse"), () => Panels.On(NightPanels.ConsoleFuse), _ => PullDown(), 1.1f, .9f, hands: true);
            // the engine
            filler = Station("engine_fuel", "generator_fuel", () => T(G.Player?.Held == Can ? "th_engine_pour" : "th_engine_empty"), () => Engine.Fuel < 1f, s => { if (G.Player?.Held != Can) { s.LetGo(); Sfx("switch_click", s); } });
            Station("engine_valve", "generator_valve", () => T(Engine.Fuel < 1f ? "th_engine_dry" : Engine.Air > 0f ? "th_engine_air" : "th_engine_valve"), () => !Engine.Running && Engine.Pressure < 1f, s => { if (Engine.Fuel < 1f || Engine.Air > 0f) Sfx("valve_squeak", s); else Valve(s); });
            bleeder = Station("engine_bleed", Bleeder, () => T(Engine.Fuel < 1f ? "th_engine_dry" : "th_engine_bleed"), () => !Engine.Running && Engine.Air > 0f, s => { if (Engine.Fuel < 1f) { s.LetGo(); Sfx("switch_click", s); } }, 0f, 1.05f, .8f, hands: true);
            starter = Station("engine_starter", "generator_main", StarterText, () => !Engine.Running, s => { if (!StarterReady) { s.LetGo(); Sfx("switch_click", s); } });
            Station("engine_wedge", "starter_wedge", () => T("th_engine_wedge"), () => !Engine.Running && !Engine.Wedged && HasThing(Wedge) && StarterReady, PutWedge, hands: true);
            // the front shutter: the motor and the handle sit on the same shaft
            up = Station("shutter_up", NightPanels.Motor, () => T(Motor.Falling ? "th_motor_security" : "th_motor_up"), () => Front != null && ShutterMotor.Now(Panels) != ShutterMotor.Can.Gone && !Front.Dial.Done, null);
            Station(GrilleSpot + FrontDoor, "shutter_shaft", () => T(!HasThing(Handle) ? "th_wind_handle" : ShutterMotor.Brake(Panels) ? "th_wind_brake" : "th_wind"), () => Front != null && !Front.Dial.Done && !Front.Dial.RunningBack && G.Story?.CurrentBeat?.StartsWith("co", StringComparison.Ordinal) != true /* in the night for two the shaft is work for two: the scene has its own grip there, and whoever took this one wound all alone for nothing */, s => { if (!HasThing(Handle)) Sfx("shutter_stop", s); else if (ShutterMotor.Brake(Panels)) Sfx("mg_crank_slip", s); else WindFront(s); }, hands: true);
            foreach (var d in G.Layout.Doors.Values)
            {
                if (d.Kind != "shutter" || d.Exterior) continue; var def = d; var p = d.Pos + (d.AlongX ? Vector3.right : Vector3.forward) * (d.W / 2 - .25f) + Vector3.up * 1.2f;
                if (d.ChainHoist) Station(GrilleSpot + d.Id, "dock_hoist", () => T("th_chain"), () => HoistRule.Next(Gap(def), def.H) != null, s => Chain(def, s), 0f, 1.5f, hands: true);
                else Put(new StorySpot(GrilleSpot + d.Id, () => p, () => T(HandleRule.Up(Gap(def) / def.H) ? "th_wind_up" : "th_wind_down")) { When = () => !busy && HasThing(Handle) && HandleRule.Turns(def, plan, at), Used = s => Grille(def, s), Once = false, NeedsHands = true, Range = 1.8f });
            }
            // four switches in a row, two of them at a time
            var names = Sections.All; for (int i = 0; i < names.Count; i++) { string n = names[i]; Station(SectionId + n, "section_switches", () => SectionText(n), () => Panels.On(NightPanels.Engine) && !Panels.On(NightPanels.ConsoleFuse) && (BotWants == null || BotWants == n), s => Press(n, s), 0f, 1.05f, (i - (names.Count - 1) / 2f) * .34f); }
            Station(Faulted, NightPanels.B, () => T("th_section_back").Replace("{section}", FaultName ?? ""), () => FaultName != null && Panels.On(NightPanels.B), s => MendSection(s), 0f, 1.2f, -.5f);
        }
        static void Sfx(string name, StorySpot at, float v = 1f) => G.Audio?.Sfx(name, at.Focus, v);
        static void Noise(StorySpot at, float loud, string who = "player") { if (G.Enemies != null) G.Enemies.MakeNoise(at.Focus, loud, who); else Ev.Noise?.Invoke(at.Focus, loud, who); }
        void Done(string id) { Save(); Ev.Interacted?.Invoke(id); }

        // ---- panels
        string PanelText(string id) { string w = Panels.WaitsFor(id); return w != null ? T("th_waiting").Replace("{panel}", Letter(w)) : Lacking(id) ?? T(Panels.Done(id) ? "th_panel_switch" : id == NightPanels.C ? "th_panel_film" : "th_panel_open"); }
        /// <summary>A, B, C: the order in which the battery takes them.</summary>
        static string Letter(string id) { int i = 0; foreach (var o in Panels.Order) { if (o == id) return ((char)('A' + i)).ToString(); i++; } return "?"; }
        async void Panel(string id, MinigameKind kind, int level)
        {
            var s = spots.Find(x => x.Id == id); if (Panels.WaitsFor(id) != null) { Sfx("switch_click", s); return; } if (Lacking(id) != null) { Sfx("mg_screw", s, .6f); Ev.Interacted?.Invoke(id + Short); return; }
            // a hand switched it off, a hand switches it on: one push, never the repair again
            if (!Panels.Done(id)) { mending = id; var r = await Play(kind, new MinigameArgs { Level = level, Anchor = id }, a => { if (Tune.TryGetValue(id, out var t)) t(a); }); mending = null; if (!r.Ok || Panels == null) return; }
            if (Panels.Early(id, plan, beat)) G.Run?.Mind.Note(Habit.PROBE, true, Beats.Short(beat) + ".early_" + id); Sfx("breaker_clunk", s); Noise(s, .4f); Panels.Work(id, beat); Done(id);
        }
        async Awaitable<MinigameResult> Play(MinigameKind kind, MinigameArgs a, Action<MinigameArgs> more = null)
        {
            if (G.Minigames == null) return new MinigameResult { Ok = true }; if (busy || G.Minigames.Active) return default; busy = true; var token = run.Token;
            try { a.Seed = G.Game?.Mode == GameMode.Speedrun ? Mathf.Max(1, Rng.Tonight(a.Anchor ?? "repair").Seed) : 1 + (G.Game?.NightsBefore ?? 0) * 7; more?.Invoke(a); return await G.Minigames.Play(kind, a, token); } catch (OperationCanceledException) { return default; } catch (Exception e) { Debug.LogException(e); return default; } finally { if (!token.IsCancellationRequested) busy = false; }
        }
        /// <summary>For taking it out he needs no tool. From now on nobody can press DOWN.</summary>
        void PullDown() { var s = spots.Find(x => x.Id == NightPanels.ConsoleFuse); Sfx("fuse_out", s); if (G.Things?.Def(DownFuse) != null) G.Things.Give(DownFuse); Panels.Undo(NightPanels.ConsoleFuse, beat, "player"); Cameras(); Done(NightPanels.ConsoleFuse); }

        // ---- engine
        const string Bleeder = "hide_gen_block"; /** the little hand pump on the far side of the block */ public Vector3 Bleeds => bleeder?.Focus ?? Vector3.zero;
        /// <summary>For the scene at the engine: it stood until its tank was empty. Does nothing in a mall without the place for it.</summary>
        public void RanDry() { if (bleeder == null || Panels.On(NightPanels.Engine)) return; Engine.RanDry(); Save(); }
        bool StarterReady => Engine.Wants == EngineJob.Lacks.Nothing && Panels.WaitsFor(NightPanels.Engine) == null;
        /// <summary>What keeps the starter from doing anything: a line for the plate, or null.</summary>
        string StarterLacks() { string w = Panels.WaitsFor(NightPanels.Engine); if (w != null) return T("th_waiting").Replace("{panel}", Letter(w)); return Engine.Wants switch { EngineJob.Lacks.Fuel => T("th_engine_nofuel"), EngineJob.Lacks.Bleeding => T("th_engine_air"), EngineJob.Lacks.Pressure => T("th_engine_nopressure"), _ => null }; }
        string StarterText() => StarterLacks() ?? T(Engine.Wedged ? "th_engine_wedged" : "th_engine_starter");
        async void Valve(StorySpot s) { var r = await Play(MinigameKind.Valve, new MinigameArgs { Level = 2, Anchor = "generator_valve" }, a => { if (Tune.TryGetValue(NightPanels.Engine, out var t)) t(a); }); if (!r.Ok || !Engine.Valve()) return; Noise(s, .5f); Done("engine_valve"); }
        /// <summary>Thumb down. It holds as long as he would have held.</summary>
        void PutWedge(StorySpot s) { var a = G.Layout.Get("starter_wedge"); G.Things.Place(Wedge, s.Focus, a.Yaw); Engine.Wedged = true; Sfx("porcelain_set", s); Done("engine_wedge"); }
        void TickEngine(float dt)
        {
            if (!Engine.Running && Panels.On(NightPanels.Engine)) Engine.Done(); if (Engine.Running || starter == null) return; var fuel = filler;
            if (fuel != null && fuel.Gripped && G.Player.Held == Can) { if ((noise -= dt) <= 0f) { noise = 1f; Sfx("generator_fuel", fuel, .8f); Noise(fuel, .35f); } if (Engine.Pour(dt)) { fuel.LetGo(); G.Things.Take(Can); Sfx("fuel_can_down", fuel, .6f); Done("engine_fuel"); } }
            if (bleeder != null && bleeder.Gripped && Engine.Fuel >= 1f && Engine.Air > 0f) { if ((noise -= dt) <= 0f) { noise = EngineJob.Stroke; Sfx("jack_stroke", bleeder, .7f); Sfx("fuel_drip", bleeder, .5f); Noise(bleeder, .35f); } if (Engine.Pump(dt)) { bleeder.LetGo(); Sfx("mg_tight", bleeder); Done("engine_bleed"); } }
            bool lacks = !StarterReady, wedged = Engine.Wedged; var t = Engine.Tick(!lacks && starter.Gripped, Diff, G.Game?.NewGamePlus ?? false, dt);
            if (Engine.Share(Diff) > 0f && (noise -= dt) <= 0f) { noise = .7f; Sfx("generator_pull", starter, .9f); Noise(starter, .85f, "engine"); }
            switch (t)
            {
                case EngineJob.Tell.Cranks: noise = 0f; Ev.Interacted?.Invoke("engine_cranks"); break; case EngineJob.Tell.LetGo: Sfx("generator_stop", starter); Done("engine_let_go"); break; case EngineJob.Tell.Coughs: starter.LetGo(); Sfx("generator_fail", starter); Done("engine_coughs"); break;
                case EngineJob.Tell.Runs: starter.LetGo(); if (wedged) G.Game?.Set("starter_wedged", true); Sfx("generator_start", starter); Noise(starter, 1f, "engine"); Panels.Work(NightPanels.Engine, beat); Done(NightPanels.Engine); break;
            }
        }

        // ---- shutters
        static IShutter Front => G.World?.Shutter(FrontDoor);
        async void WindFront(StorySpot s) { await Play(MinigameKind.Crank, new MinigameArgs { Level = 1, Anchor = "shutter_shaft", Shutter = FrontDoor }); if (Front != null && Front.Dial.Done) Done(s.Id); }
        void TickMotor(float dt)
        {
            var sh = Front; if (sh == null || up == null) return; var can = ShutterMotor.Now(Panels); if (!Motor.Running && !Motor.Falling) Motor.Turns = sh.Dial.Turns; float was = Motor.Turns; if (sh.Dial.RunningBack) return; var t = Motor.Tick(can, up.Gripped, dt); if (Motor.Turns != was) sh.Set(Motor.Turns, sh.Dial.SlipsBack, sh.Dial.Limit); var p = up.Focus;
            switch (t)
            {
                case ShutterMotor.Tell.Click: up.LetGo(); G.Audio?.Sfx("switch_click", p); Ev.Interacted?.Invoke("shutter_dead"); break; case ShutterMotor.Tell.Runs: G.Audio?.Sfx("shutter_up", p); Noise(up, .6f); break; case ShutterMotor.Tell.Stops: G.Audio?.Sfx("shutter_stop", p); break;
                case ShutterMotor.Tell.Turned: G.Audio?.Sfx("shutter_down", p); G.Audio?.Sfx("breaker_trip", p, .5f); break; case ShutterMotor.Tell.Shut: G.Audio?.Sfx("shutter_slam", p); Ev.Interacted?.Invoke("shutter_fell"); break; case ShutterMotor.Tell.Open: up.LetGo(); G.Audio?.Sfx("shutter_stop", p); Ev.Interacted?.Invoke("shutter_open"); break;
            }
        }
        static float Gap(Layout.DoorDef d) { var o = G.World?.Door(d.Id); return o == null ? 0f : o.Openness * d.H; }
        /// <summary>What winds up winds down as well: whoever lets go early finds it where it was.</summary>
        async void Grille(Layout.DoorDef d, StorySpot s)
        {
            float from = Gap(d) / d.H; bool rises = HandleRule.Up(from); float to = rises ? .9f : 0f; await Moves(d, new MinigameArgs { Level = 1, Code = "grille", Anchor = s.Id, From = from, To = to }, from); if (Mathf.Abs(Gap(d) / d.H - to) < .05f) Done(s.Id);
        }
        async void Chain(Layout.DoorDef d, StorySpot s) { if (HoistRule.Next(Gap(d), d.H) is not float next) return; float from = Gap(d) / d.H; await Moves(d, new MinigameArgs { Level = 1, Code = "chain", Anchor = "dock_hoist", From = from, To = next / d.H }, from); if (Gap(d) >= next - .06f) Done(s.Id); }
        async Awaitable Moves(Layout.DoorDef d, MinigameArgs a, float from)
        {
            var door = G.World?.Door(d.Id); if (door == null || busy) return; bool on = true; var token = run.Token; Follow(door, d, () => on, token); var r = await Play(MinigameKind.Crank, a); on = false; if (token.IsCancellationRequested) return; /* another scene has set it already */ float to = r.Ok ? a.To : from; door.OpenBy(to * d.H, r.Ok ? .2f : 1.6f); if (!r.Ok) G.Audio?.Sfx("shutter_down", door.Position); busy = true; try { await Awaitable.WaitForSecondsAsync(r.Ok ? .3f : 1.7f, token); } catch (OperationCanceledException) { return; } busy = false;
        }
        /// <summary>The steel hangs on the hand crank while he turns it.</summary>
        static async void Follow(IDoor door, Layout.DoorDef d, Func<bool> on, CancellationToken ct) { try { while (on()) { if (G.Minigames != null && G.Minigames.Active) door.OpenBy(G.Minigames.Progress * d.H, .12f); await Awaitable.NextFrameAsync(ct); } } catch (OperationCanceledException) { } }

        // ---- the console upstairs
        string SectionText(string n) => Sections.Dead(n) ? T("th_section_dead").Replace("{section}", n) : T(Sections.On(n) ? "th_section_off" : "th_section_on").Replace("{section}", n);
        /// <summary>What the display on the console says.</summary>
        public string Display => T("th_sections").Replace("{percent}", (Sections?.Percent ?? 0).ToString());
        /// <summary>The bot has no finger: of four switches a hand's width apart it would throw the same one on and off for ever. For a player always null.</summary>
        public static string BotWants;
        void Press(string n, StorySpot s) { var t = Sections.Press(n); Sfx(t is ConsoleSections.Tell.On or ConsoleSections.Tell.Off ? "breaker_clunk" : "breaker_trip", s); if (t == ConsoleSections.Tell.TooMuch) { G.UI?.Toast(T("th_section_two"), 2.5f); return; } if (t == ConsoleSections.Tell.Off) Lamps(n, false, "player"); Done(s.Id); }
        /// <summary>Lamps of the rooms its cameras hang in. Whoever looks through the cameras listens to Ev.SwitchChanged("section_WEST", on, by). Without a name it is only shown.</summary>
        static void Lamps(string n, bool on, string who)
        {
            var done = new HashSet<string>(); foreach (var c in G.Layout.Cameras.Values) if (c.Console == n && c.Room != null && done.Add(c.Room)) G.World?.SetLamps(c.Room, on, who ?? "player"); if (who != null) Ev.SwitchChanged?.Invoke(SectionId + n, on, who);
        }
        string FaultName => Sections?.DeadOne;
        /// <summary>Lost: one of his two sections goes dark; its switch hangs at the arcade.</summary>
        public string FaultSection(string butNot = null) { var n = Sections?.Fault(butNot); if (n == null) return null; Lamps(n, false, "peeky"); Save(); return n; }
        void MendSection(StorySpot s) { string n = FaultName; if (n == null || !Sections.Mend(n)) return; Sfx("breaker_clunk", s); Lamps(n, true, "player"); Done(Faulted); }

        void Update()
        {
            if (spots.Count == 0 || G.Run == null || G.Game == null || G.Game.InMenu || G.Game.Busy || G.Game.Paused || beat == null) return; float dt = Time.deltaTime; if (dt <= 0f) return; TickEngine(dt); TickMotor(dt);
            if (Sections != null && Sections.Tick(dt) is { Count: > 0 } lit) foreach (var n in lit) { Lamps(n, true, "player"); if (G.Layout.Has("section_switches")) G.Audio?.Sfx("breaker_clunk", G.Layout.Get("section_switches").Pos + Vector3.up); Save(); } if ((tick += dt) > 5f) { tick = 0f; Save(); }
        }
    }
}
