// The work of the night as plain rules: no scene, no player, no sound. NightWork connects them to the anchors.
using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
namespace OneWatching
{
    /// <summary>The engine in the basement: fuel, pressure, starter. Letting go of the starter costs only the starter. Fuel stays, pressure bleeds slowly.</summary>
    [JsonObject(MemberSerialization.Fields)]
    public sealed class EngineJob
    {
        public enum Lacks { Nothing, Fuel, Pressure, /** it ran dry once: what comes through the line spits */ Bleeding } public enum Tell { None, Cranks, LetGo, /** it wants to and does not: once more */ Coughs, Runs }
        /// <summary>The posts of the gauge. A full valve holds ninety seconds.</summary>
        public const float Ready = .8f, Bleed = .2f / 90f, Quarter = .25f, PourSeconds = 5f, /** strokes of the little hand pump until the line runs clear, and how long one takes */ Strokes = 7f, Stroke = .85f;
        public float Fuel, Pressure, /** how much air is left in the fuel line, 0..1 */ Air; /** how often the starter was worked until he let go or it coughed */ public int Tries; public bool Running; /** the porcelain hand holds it for him */ public bool Wedged; float held;
        public static float Hold(Difficulty d) => d == Difficulty.Viewer ? 4f : d == Difficulty.Creator ? 6f : 8f;
        /// <summary>0..1 of the hold.</summary>
        public float Share(Difficulty d) => Math.Min(1f, held / Hold(d)); public Lacks Wants => Fuel < 1f ? Lacks.Fuel : Air > 0f ? Lacks.Bleeding : Pressure < Ready ? Lacks.Pressure : Lacks.Nothing;
        /// <summary>The can is over the filler. True when it is empty.</summary>
        public bool Pour(float dt) { if (Fuel >= 1f) return false; Fuel = Math.Min(1f, Fuel + dt / PourSeconds); return Fuel >= 1f; }
        /// <summary>It stood until its tank was empty: nothing burns in it before the line has been bled. Only while nobody has built up pressure yet.</summary>
        public void RanDry() { if (!Running && Pressure <= 0f) Air = 1f; }
        /// <summary>He works the pump. True when no more bubbles come. What is out stays out, so it can be done in halves.</summary>
        public bool Pump(float dt) { if (Fuel < 1f || Air <= 0f) return false; Air = Math.Max(0f, Air - dt / (Strokes * Stroke)); if (Air < 1e-4f) Air = 0f; return Air <= 0f; }
        /// <summary>Nothing goes into the pipes before there is fuel. How well he did it is not asked.</summary>
        public bool Valve() { if (Fuel < 1f || Air > 0f) return false; Pressure = 1f; return true; }
        /// <param name="down">his hand is on the starter (the wedge counts as well)</param><param name="lost">after the first try somebody turns the valve a quarter down</param><param name="again">a night that is not the first: it wants two tries. Not on Lost: eight seconds with the whole hall awake are enough, twice eight nobody got through (45 deaths of the automatic player)</param>
        public Tell Tick(bool down, Difficulty d, bool again, float dt)
        {
            if (Running) return Tell.None; if (Pressure > 0f && held <= 0f) Pressure = Math.Max(0f, Pressure - Bleed * dt);
            if (!(down || Wedged) || held <= 0f && Wants != Lacks.Nothing) { if (held <= 0f) return Tell.None; Failed(d); return Tell.LetGo; }
            bool began = held <= 0f; held += dt; if (held < Hold(d)) return began ? Tell.Cranks : Tell.None; if (again && Tries == 0 && d != Difficulty.Lost) { Failed(d); return Tell.Coughs; } Running = true; held = 0f; Wedged = false; return Tell.Runs;
        }
        void Failed(Difficulty d) { held = 0f; Wedged = false; if (Tries++ == 0 && d == Difficulty.Lost) Pressure = Math.Max(0f, Pressure - Quarter); }
        /// <summary>Two at one engine: what either of them has done is done.</summary>
        public void Join(EngineJob o) { if (o.Running) { Done(); return; } Fuel = Math.Max(Fuel, o.Fuel); Air = Math.Min(Air, o.Air); Pressure = Math.Max(Pressure, o.Pressure); Tries = Math.Max(Tries, o.Tries); Wedged |= o.Wedged; }
        /// <summary>Somebody has switched it off. The fuel is still in it; it wants pressure and the starter once more.</summary>
        public void Stop() { Running = Wedged = false; Fuel = 1f; Air = Pressure = held = 0f; }
        /// <summary>For Setup.</summary>
        public void Done() { Fuel = Pressure = 1f; Running = true; Wedged = false; Air = held = 0f; }
    }

    /// <summary>The console upstairs carries two of four sections. What is on he can see, and it can see him.</summary>
    [JsonObject(MemberSerialization.Fields)]
    public sealed class ConsoleSections
    {
        public enum Tell { On, Off, /** two are on: the relay falls again */ TooMuch, /** its fuse is out, the switch hangs elsewhere */ Dead }
        public const int Carries = 2; public const float Quick = 14f, Slow = 240f;
        sealed class One { public string Name; public bool On, Dead; public float Up; } readonly List<One> all = new(); string slow;
        /// <param name="slow">the section that takes its time</param>
        public static ConsoleSections Of(IEnumerable<string> names, string slow) { var s = new ConsoleSections { slow = slow }; foreach (var n in names) if (!string.IsNullOrEmpty(n) && s.Find(n) == null) s.all.Add(new One { Name = n }); return s; }
        /// <summary>The four names as the cameras of layout.json know them, in the order of the plate.</summary>
        public static IEnumerable<string> Names(Layout l) => l.Cameras.Values.Select(c => c.Console).Where(n => !string.IsNullOrEmpty(n)).Distinct().OrderBy(n => Array.IndexOf(Order, n)); static readonly string[] Order = { "WEST", "EAST", "UPPER", "BELOW" };
        One Find(string n) { foreach (var o in all) if (o.Name == n) return o; return null; }
        [JsonIgnore] public IReadOnlyList<string> All { get { if (names == null || names.Count != all.Count) names = all.Select(o => o.Name).ToList(); return names; } } [JsonIgnore] List<string> names; /** the first one whose fuse is out, or null */ [JsonIgnore] public string DeadOne { get { foreach (var o in all) if (o.Dead) return o.Name; return null; } } [JsonIgnore] public IReadOnlyList<string> Chosen => all.Where(o => o.On).Select(o => o.Name).ToList();
        /// <summary>Its lamps burn and its cameras see.</summary>
        public bool Lit(string n) => Find(n) is { On: true, Dead: false } o && o.Up >= 1f; public bool On(string n) => Find(n)?.On ?? false; public bool Dead(string n) => Find(n)?.Dead ?? false;
        /// <summary>What the display says: how far the chosen ones have come.</summary>
        [JsonIgnore] public int Percent { get { float s = 0; int n = 0; foreach (var o in all) if (o.On && !o.Dead) { s += o.Up; n++; } return n == 0 ? 0 : (int)(100f * s / n); } }
        public Tell Press(string n)
        {
            var o = Find(n); if (o == null || o.Dead) return Tell.Dead; if (o.On) { o.On = false; o.Up = 0f; return Tell.Off; } if (all.Count(x => x.On && !x.Dead) >= Carries) return Tell.TooMuch; o.On = true; o.Up = 0f; return Tell.On;
        }
        /// <summary>The names of the sections that came up just now.</summary>
        public IReadOnlyList<string> Tick(float dt) { List<string> up = null; foreach (var o in all) { if (!o.On || o.Dead || o.Up >= 1f) continue; o.Up = Math.Min(1f, o.Up + dt / (o.Name == slow ? Slow : Quick)); if (o.Up >= 1f) (up ??= new()).Add(o.Name); } return up ?? (IReadOnlyList<string>)Array.Empty<string>(); }
        /// <summary>For Setup, or when the story wants it done.</summary>
        public void Finish(string only = null) { foreach (var o in all) if (o.On && !o.Dead && (only == null || o.Name == only)) o.Up = 1f; }
        /// <summary>Lost: one of the chosen goes dark. Returns which, or null when nothing burns.</summary>
        public string Fault(string butNot = null) { foreach (var o in all) if (o.On && !o.Dead && o.Name != butNot) { o.Dead = true; o.Up = 0f; return o.Name; } return null; }
        /// <summary>The switch that hangs elsewhere: it is on again at once.</summary>
        public bool Mend(string n) { var o = Find(n); if (o == null || !o.Dead) return false; o.Dead = false; o.On = true; o.Up = 1f; return true; }
    }

    /// <summary>A film in reels. Between two of them the picture is dark for a moment, and in the dark they turn their heads. The longer he stays, the shorter the pictures.</summary>
    public sealed class ReelClock
    {
        public const float Bright = 13f, Least = 6f; public static float DarkFor(Difficulty d) => d == Difficulty.Viewer ? 1.8f : d == Difficulty.Creator ? 2.6f : 3.6f;
        readonly float dark; float left, next = Bright; public bool Dark { get; private set; } public int Reels { get; private set; } /** seconds until it changes */ public float Left => left;
        public ReelClock(Difficulty d) { dark = DarkFor(d); left = Bright; }
        /// <summary>True in the moment it changes.</summary>
        public bool Tick(float dt) { left -= dt; if (left > 0f) return false; Dark = !Dark; if (Dark) { Reels++; left = dark; } else { next = Math.Max(Least, next - 1f); left = next; } return true; }
    }

    /// <summary>The television on its cart. Whoever walks past it finds it one door further on; it never moves while he is near or looks, and it stays at the last place.</summary>
    public sealed class CartWaits
    {
        public const float Met = 7f, Passed = 13f; readonly int stops; bool met; public int At { get; private set; } public bool Used;
        public CartWaits(int stops, int at = 0) { this.stops = stops; At = Math.Clamp(at, 0, Math.Max(0, stops - 1)); }
        /// <summary>True when it stands somewhere else from now on.</summary>
        public bool Tick(float away, bool seen) { if (Used || At >= stops - 1) return false; if (away < Met) met = true; if (!met || away < Passed || seen) return false; met = false; At++; return true; }
    }

    /// <summary>The chain in the dock: arms over the head, so it goes in halves, and he looks at the room in between.</summary>
    public static class HoistRule
    {
        /// <summary>Metres. After the last one he ducks under.</summary>
        static readonly float[] halves = { .4f, 1.1f }; /** Where the next pull ends, or null when he can get under. */ public static float? Next(float gap, float height) { foreach (float h in halves) if (gap < Math.Min(h, height) - .06f) return Math.Min(h, height); return null; }
    }

    /// <summary>Which grilles the winding handle turns, and which way.</summary>
    public static class HandleRule
    {
        /// <summary>Shop grilles, by their shaft. Not the front shutter, not the chain in the dock, not one that a later beat still keeps shut, not one that is stuck (the file says so), not one that hangs a hand above the floor: that one is lifted.</summary>
        public static bool Turns(Layout.DoorDef d, NightPlan plan, string beat) => d != null && d.Kind == "shutter" && !d.Exterior && !d.ChainHoist && !(d.Night?.Why ?? "").StartsWith("stuck", StringComparison.Ordinal) && WorkBegins(plan, beat) && !plan.Lowered(d.Id, beat) && (d.Night?.Until == null || plan.Index(beat) >= plan.Index(d.Night.Until));
        /// <summary>From the first scene he plays alone. In the last ones of chapter 1 the shutters are down as well, but nothing is his to touch yet. The night for two is not in the plan; there it is the second part.</summary>
        public static bool WorkBegins(NightPlan plan, string beat) => plan.Known && (plan.IsNight(beat) && Beats.Chapter(beat) != 1 || Beats.Group(beat) is "co2" or "co3" or "co4" or "co5");
        /// <summary>The beat of the plan that counts now: the running one, or, for a scene inside another one and for the night for two, the one the building stands in. Short, so that asking for it every frame costs nothing.</summary>
        public static string At(NightPlan plan, string beat, string building) => Beats.Short(plan.Index(beat) >= 0 ? beat : building ?? beat);
        /// <summary>True: he winds it up, false: down.</summary>
        public static bool Up(float openness) => openness < .6f;
    }
}
