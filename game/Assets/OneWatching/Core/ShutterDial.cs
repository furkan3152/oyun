using System;
using Newtonsoft.Json;
namespace OneWatching
{
    /// <summary>The hand crank of the front shutter: a dial from 0 to 140. The first 40 turns only take the slack out of the slats. By hand it slips back from there, unless somebody lets it.</summary>
    [JsonObject(MemberSerialization.Fields)]
    public sealed class ShutterDial
    {
        public const float Full = 140f, Slack = 40f, FirstLight = 42f, BackPerSecond = 5f;
        public float Turns; /** the night undoes it: at the end of the slack the shaft comes back round to 0 */ public bool SlipsBack = true; /** where the winding ends for now; c5.01 stops at FirstLight */ public float Limit = Full; bool back;
        /// <summary>What the plate says: 42 turns are 30%.</summary>
        [JsonIgnore] public float Percent => Turns / Full; /** 0 shut .. 1 up: nothing moves while there is slack */ [JsonIgnore] public float Height => Math.Max(0f, (Turns - Slack) / (Full - Slack)); [JsonIgnore] public bool RunningBack => back; [JsonIgnore] public bool Done => Turns >= Limit;
        /// <summary>Turns the handle. While the shaft comes back nothing holds it. Returns the turns that were really made.</summary>
        public float Wind(float turns)
        {
            if (back || turns <= 0f) return 0f; float end = SlipsBack ? Math.Min(Slack, Limit) : Limit, was = Turns; Turns = Math.Min(Math.Max(end, Turns), Turns + turns); if (SlipsBack && Turns >= Slack) back = true; return Turns - was;
        }
        /// <summary>True in the moment the dial is back at 0.</summary>
        public bool Tick(float dt) { if (!back) return false; Turns = Math.Max(0f, Turns - BackPerSecond * dt); if (Turns > 0f) return false; back = false; return true; }
        public void Set(float turns, bool slips, float limit = Full) { Turns = Math.Clamp(turns, 0f, Full); SlipsBack = slips; Limit = Math.Clamp(limit, 0f, Full); back = false; }
    }

    /// <summary>UP and DOWN beside the front doors, on the same shaft as the dial. UP wants the engine and circuit A. As long as the console upstairs has its fuse, somebody there holds DOWN, and he does not get tired.</summary>
    public sealed class ShutterMotor
    {
        public enum Can { Nothing, HeldDown, Up, Gone }
        public enum Tell { None, /** the button, and nothing after it */ Click, Runs, Stops, /** stopped from above, and down again */ Turned, Shut, Open }
        /// <summary>Turns a second, and how far it comes while somebody holds DOWN: less than twenty centimetres.</summary>
        public const float PerSecond = 12f, Never = 46f, Rest = .9f; /** what is left of the last turn when the steel stands on the floor: with nothing allowed here it fell twenty-five times a second, for ever */ const float Shut = .01f;
        public float Turns; public int Falls { get; private set; } public bool Falling { get; private set; } public bool Running { get; private set; } bool was; float rest;
        public static Can Now(NightPanels p) => !p.On(NightPanels.Motor) ? Can.Gone : !p.On(NightPanels.Engine) || !p.On(NightPanels.A) ? Can.Nothing : p.On(NightPanels.ConsoleFuse) ? Can.HeldDown : Can.Up;
        /// <summary>With current on it the brake of the motor holds the shaft: the handle does not move.</summary>
        public static bool Brake(NightPanels p) => Now(p) is Can.HeldDown or Can.Up;
        /// <param name="up">his thumb is on UP</param>
        public Tell Tick(Can can, bool up, float dt)
        {
            bool press = up && !was; was = up;
            if (can is Can.Nothing or Can.Gone) { Running = Falling = false; return press ? Tell.Click : Tell.None; }
            if (Falling) { Turns = Math.Max(0f, Turns - PerSecond * dt); if (Turns > Shut) return Tell.None; Turns = 0f; Falling = false; Falls++; rest = Rest; return Tell.Shut; }
            rest -= dt; if (!up) { bool ran = Running; Running = false; if (can == Can.HeldDown && Turns > Shut) { Falling = true; return Tell.Turned; } return ran ? Tell.Stops : Tell.None; }
            if (rest > 0f || Turns >= ShutterDial.Full) return Tell.None;
            bool began = !Running; Running = true; Turns += PerSecond * dt;
            if (can == Can.HeldDown && Turns >= Never) { Turns = Never; Running = false; Falling = true; return Tell.Turned; }
            if (Turns >= ShutterDial.Full) { Turns = ShutterDial.Full; Running = false; return Tell.Open; }
            return began ? Tell.Runs : Tell.None;
        }
    }
}
