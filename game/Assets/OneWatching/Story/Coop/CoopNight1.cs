using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    /// <summary>The first stretch of the night for two: "Two for the night" (16, co1.01 to co1.08). A car in the rain, a man who puts out nineteen lamps of twenty, a mattress, a game on a stage, a count to thirty, a crank, a washer, a chair for one person. Each scene has a file of its own; the small rules stand in Logic/CoopNight1Rules.cs.</summary>
    public sealed partial class CoopNight1 : Chapter
    {
        public override string Id => "co1"; public override int Order => 101;
        public override IEnumerable<Beat> Beats() { yield return Car(); yield return Beds(); yield return Camp(); yield return Game(); yield return Thirty(); yield return Seventy(); yield return Washer(); yield return Roof(); }

        // ---- what the night remembers of this stretch
        const string Number = "number", Mattress = "mattress", /** 1 right, 2 left */ WristD = PairSkin.WristD, WristZ = PairSkin.WristZ, /** 1 Danny seeks, 2 Zoe */ Seeks = "first_seeks", Strip = "strip", /** two numbers a scene may use and gives back */ N = "first_n", M = "first_m", Handle = "winding_handle";
        static void Free(StoryContext c, CoopState night) { night.Set(N, 0); night.Set(M, 0); } static void Num(StoryContext c, string id, int v) { if (c.Decides && c.Two.Num(id) != v) c.Two.Set(id, v); }

        // ---- the two of them. Whatever is asked here has the same answer on both machines, a line's length apart: that is why both can speak the same line without being told to
        static int Mine => (int)Side.Role; static bool Pair => G.Coop is { PartnerConnected: true, Solo: false }; static PartnerState Him => Pair ? G.Coop.PartnerInfo : default; static IPeeky He => G.Enemies?.Peeky; static bool On(string cfg) => G.Settings != null && G.Settings.On(cfg);
        static bool Plays(int who) => who == Mine ? G.Player is { Dead: false } && G.Coop is not { Caught: true } : Pair && Him is { Caught: false, Dead: false, Away: false, Absent: false };
        static Vector3 Feet(int who) => who == Mine ? G.Player?.Transform ? G.Player.Transform.position : Vector3.down * 999f : Pair ? Him.Position : Vector3.down * 999f; static Vector3 EyeOf(int who) => who == Mine ? G.Player?.EyePos ?? Vector3.zero : Him.Eye; static Vector3 LookOf(int who) => who == Mine ? G.Player?.LookDir ?? Vector3.forward : Him.Look;
        static string HideOf(int who) => who == Mine ? G.Player?.HidingIn : string.IsNullOrEmpty(Him.HidingIn) ? null : Him.HidingIn; static float NoiseOf(int who) => who == Mine ? G.Player?.NoiseLevel ?? 0f : Him.Noise; static bool Holds(int who) => who == Mine ? G.Coop is { Hauling: true } : Pair && Him.Haul;
        static bool Sees(int who, Vector3 at, float half) => who == Mine ? G.Player != null && G.Player.InGaze(at, half) : Pair && G.Coop.PartnerInGaze(at, half); static Vector3 Chest(int who) => Feet(who) + Vector3.up * 1.1f;
        static float Flat(Vector3 a, Vector3 b) { a.y = b.y; return (a - b).magnitude; } static bool Close(Vector3 a, Vector3 b, float r) => Mathf.Abs(a.y - b.y) < 2f && Flat(a, b) < r; static bool Is(int who, Vector3 at, float r) => Close(Feet(who), at, r); static bool Any(Vector3 at, float r) => Is(0, at, r) || Is(1, at, r);
        /** everybody who plays is there */ static bool All(Vector3 at, float r) => (!Plays(0) || Is(0, at, r)) && (!Plays(1) || Is(1, at, r)) && Any(at, r);
        static float Yaw(Vector3 from, Vector3 to) { var d = to - from; return d.x * d.x + d.z * d.z < 1e-4f ? 0f : Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; }
        /** the plan is drawn with south at the bottom */ static Vector3 P(float x, float y, float z) => new(x, y, -z);
        static bool Seen(Vector3 feet) { for (float h = .4f; h < 1.8f; h += .6f) { var p = feet + Vector3.up * h; if (G.Player != null && G.Player.Sees(p, .04f) || Pair && G.Coop.PartnerSees(p)) return true; } return false; }
        static string Named(string id) => StoryContext.T(id).Replace("{partner}", StoryContext.T(Mine == 0 ? "who_zoe" : "who_danny"));

        // ---- a word to the other machine. The board keeps what was written, so a scene wipes its own words when it is set up
        static void Tell(StoryContext c, string key, string word) { key = "co1." + key; if (c.Get(key, "") == word) return; c.Set(key, word); G.Coop?.Post(key, word); } static string Told(StoryContext c, int who, string key) => who == Mine ? c.Get("co1." + key, "") : Pair ? G.Coop.PartnerPost("co1." + key) ?? "" : "";
        static void Wipe(StoryContext c, params string[] keys) { foreach (var k in keys) { c.Set("co1." + k, ""); G.Coop?.Post("co1." + k, ""); } } static bool AnyTold(StoryContext c, string key) => Told(c, 0, key) != "" || Told(c, 1, key) != "";

        // ---- talk
        /// <summary>A remark that two people on a call would make themselves. A pair in silence hears it.</summary>
        static async Awaitable Bark(StoryContext c, params string[] ids) { if (CoopTalk.On || !Pair) return; await c.Until(() => !c.S.Speaking, 6f); await c.Talk(ids); }

        /// <summary>A step that is over when what is played in it is over. Both machines play it; the one that decides says when.</summary>
        static PairStep Scene(string goal, Func<StoryContext, Awaitable> play, Action<StoryContext> enter = null, Action<StoryContext, CoopState> done = null, float limit = 180f)
        {
            bool over = false; float began = 0f; async Awaitable Run(StoryContext c) { await play(c); await c.Wait(.3f); over = true; }
            return new PairStep { Goal = goal, Enter = c => { over = false; began = c.Now; enter?.Invoke(c); }, Danny = Run, Zoe = Run, Over = c => over || c.Now - began > limit, Done = done };
        }
        /// <summary>Good place to stop: said only when it is true on both disks.</summary>
        static void StopHere(int tries = 0) => Kit.Later(tries == 0 ? 3f : 1f, () =>
        {
            if (G.Coop == null || G.Story?.CurrentBeat == null) return; if (G.Coop.BothSaved) { G.UI?.Toast(StoryContext.T("co_stop_here"), 6f); return; } if (tries < 11) StopHere(tries + 1); else G.UI?.Toast(Named("co_stop_not_saved"), 8f);
        });
    }
}
