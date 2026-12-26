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
}
