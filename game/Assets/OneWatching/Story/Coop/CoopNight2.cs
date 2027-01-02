using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    /// <summary>The second stretch of the night for two: "Two to lift" (16, co2.01 to co2.08). Two corridors and one light, a hand in the dark, a drum, a wheel, a chase that is handed on, one breath. Each part has a file of its own; the places stand in CoopNight2.Places.cs, the rules in Core/Duo/CoopTwo.cs.</summary>
    public sealed partial class CoopNight2 : Chapter
    {
        public override string Id => "co2"; public override int Order => 102; /** the building stands as after the engine: current, no exit */ const string Plan = "c3.08";
        public override IEnumerable<Beat> Beats() { yield return Errands(); yield return Store(); yield return Hollow(); yield return Drum(); yield return FourFeet(); yield return Hoist(); yield return Relay(); yield return OneBreath(); }

        // ---- what the night remembers of this stretch. A scene has two sets of bits and two numbers, and gives them back when it is over: the state is small, and three stretches share it.
        const string Facts = "two_facts", Said = "two_said", N = "two_n", M = "two_m", /** 0 nobody, 1 Danny, 2 Zoe, 3 it lies somewhere */ Straps = "straps", Pin = "pin", /** who has him after the hoist: 1 or 2 */ Who = "two_who", Number = "number", Crank = "winding_handle", TheDrum = "drum";
        static bool Is(StoryContext c, int fact) => (c.Two.Num(Facts) & fact) != 0; static void Set(StoryContext c, int fact, bool on = true) { if (!c.Decides) return; int v = c.Two.Num(Facts), w = on ? v | fact : v & ~fact; if (w != v) c.Two.Set(Facts, w); }
        static void Num(StoryContext c, string id, int v) { if (c.Decides && c.Two.Num(id) != v) c.Two.Set(id, v); } static void Over(StoryContext c, CoopState night) { foreach (var n in new[] { Facts, Said, N, M }) night.Set(n, 0); }

        // ---- the two of them
        static int I => (int)Side.Role; static bool Two => G.Coop is { PartnerConnected: true, Solo: false }; static bool Alone => !Two && G.Coop is not { Link: CoopLink.Reconnecting }; static PartnerState Him => Two ? G.Coop.PartnerInfo : default; static bool Auto => G.Game?.Cmd?.Autoplay == true; static IPeeky He => G.Enemies?.Peeky;
        /** where he stands, or the figure in his clothes, or null */ static Vector3? At(int who) => who == I ? G.Player?.Transform ? G.Player.Transform.position : null : Two ? Him.Position : G.Coop?.Standing ? G.Coop.Standing.position : null;
        static Transform Body(int who) => who == I ? G.Player?.Transform : Two && G.Coop.Partner ? G.Coop.Partner : G.Coop?.Standing; /** he can do something: here, and not made ready somewhere */ static bool Plays(int who) => who == I ? G.Player is { Dead: false } && G.Coop is not { Caught: true } : Two && Him is { Caught: false, Dead: false, Away: false, Absent: false };
        static bool Is(int who, Vector3 at, float r) => At(who) is { } p && Close(p, at, r); static bool Any(Vector3 at, float r) => Is(0, at, r) || Is(1, at, r);
        static float Flat(Vector3 a, Vector3 b) { a.y = b.y; return (a - b).magnitude; } static bool Close(Vector3 a, Vector3 b, float r) => Mathf.Abs(a.y - b.y) < 1.8f && Flat(a, b) < r; static float Yaw(Vector3 from, Vector3 to) { var d = to - from; return d.x * d.x + d.z * d.z < 1e-4f ? 0f : Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; }
        /** in the picture of one of the two; whoever hides sees nothing of it either */ static bool Seen(Vector3 feet) { for (float h = .4f; h < 1.8f; h += .6f) { var p = feet + Vector3.up * h; if (G.Player != null && G.Player.Sees(p, .04f) || Two && G.Coop.PartnerSees(p)) return true; } return false; }
        /** he looks there, glass or not: only the angle counts */ static float Angle(int who, Vector3 at) { if (who == I) return G.Player?.GazeAngle(at) ?? 180f; return Two ? Vector3.Angle(Him.Look, at - Him.Eye) : 180f; }
        static bool Torch(int who) => who == I ? G.Player is { Flashlight: true } : Him.Flashlight; static float Noise(int who) => who == I ? G.Player?.NoiseLevel ?? 0f : Him.Noise; static string Hides(int who) => who == I ? G.Player?.HidingIn : string.IsNullOrEmpty(Him.HidingIn) ? null : Him.HidingIn;

        // ---- what one of them does reaches the machine that decides
        static readonly ActLog log = new(Guid.NewGuid().ToString("N").Substring(0, 8)); static readonly Queue<string> own = new(); static string heard; const string Board = "co2.act";
        /// <summary>Tell it. The scene is part of it, so that a word of the last one is not taken for one of this.</summary>
        static void Do(StoryContext c, string act) { string all = OneWatching.Beats.Short(c.S.Beat.Id).Replace(".", "") + ":" + act; if (c.Decides) own.Enqueue(all); else if (Two) G.Coop.Post(Board, log.Add(all)); }
        /// <summary>Runs beside the whole scene on both machines and hears only where it is decided: after a broken line that may be the other one.</summary>
        static void Hears(StoryContext c, Action<int, string> act) => c.Beside(async b =>
        {
            string mine = OneWatching.Beats.Short(c.S.Beat.Id).Replace(".", "") + ":"; own.Clear(); if (heard == null) ActLog.Fresh(Two ? G.Coop.PartnerPost(Board) : null, ref heard); // what he did before this program was started is done
            while (true) { if (b.Decides) { while (own.Count > 0) Take(I, own.Dequeue()); foreach (var a in ActLog.Fresh(Two ? G.Coop.PartnerPost(Board) : null, ref heard)) Take(1 - I, a); } await b.Frame(); }
            void Take(int who, string a) { if (!a.StartsWith(mine, StringComparison.Ordinal)) return; a = a.Substring(mine.Length); if (a.StartsWith("say:", StringComparison.Ordinal) && int.TryParse(a.Substring(4), out int bit)) Say(b, bit); else act?.Invoke(who, a); }
        });
        /// <summary>Lines both of them hear. Whoever has the reason gives the word; both machines speak. On a call it stays with the two who play.</summary>
        static void Say(StoryContext c, int bit) { if (c.Decides) { int v = c.Two.Num(Said); if ((v & bit) == 0) c.Two.Set(Said, v | bit); } else Do(c, "say:" + bit); }
        static bool Told(StoryContext c, int bit) => (c.Two.Num(Said) & bit) != 0;
        static void Voices(StoryContext c, params (int bit, string[] ids)[] all) => c.Beside(async b => { int done = b.Two.Num(Said); while (true) { int now = b.Two.Num(Said); if ((now & ~done) != 0) foreach (var (bit, ids) in all) if ((now & bit) != 0 && (done & bit) == 0) { done |= bit; if (!CoopTalk.On) await b.Talk(ids); } await b.Frame(); } });
        /** seconds in this step: the clock of a scene runs on through all of them */ static float began; static void Begins(StoryContext c) => began = c.S.BeatTime; static float Since(StoryContext c) => c.S.BeatTime - began;
        /** until the step is over */ static async Awaitable Stay(StoryContext c) { await c.Until(() => false); }
        static string[] L(params string[] ids) => ids;

        // ---- setting up
        static void Begin(StoryContext c, string at, MusicState music, bool number = true)
        {
            c.Stage(new Stage { At = at, View = ViewMode.First, Light = LightPreset.Blackout, Music = music, Rec = false, Live = false, Flashlight = true }); c.Allow(); Num(c, Number, number ? 1 : 0);
        }
        /** back in the middle of a scene: he wakes up at the place this step is played at */ static void Here(StoryContext c, Vector3 at, float yaw) { if (c.Loading && G.Player != null) G.Player.Teleport(at + Quaternion.Euler(0f, yaw, 0f) * Vector3.right * (I == 0 ? -.45f : .45f), yaw); }
        /// <summary>A figure that only stands there. The machine that decides puts it up; the other one is shown it by the net.</summary>
        static IMannequin Figure(StoryContext c, string id, Vector3 at, float yaw, string pose, MannequinState state = MannequinState.Prop, bool lethal = false)
        {
            if (!c.Decides || G.Enemies == null) return null; var m = G.Enemies.Mannequin(id) ?? G.Enemies.SpawnMannequin(id, at, yaw, pose); if (m == null) return null; m.State = state; m.Lethal = lethal; return m;
        }
        static void Gone(params string[] ids) { if (G.Authority) foreach (var i in ids) if (G.Enemies?.Mannequin(i) != null) G.Enemies.Despawn(i); }
        /// <summary>A thing in somebody's hands, drawn by every machine for itself: before his belt, and with him.</summary>
        static void Held(Transform t, int who, float forward = .42f, float up = .92f, float side = 0f) { var b = Body(who); if (!t || !b) return; t.position = b.position + b.forward * forward + b.right * side + Vector3.up * up; t.rotation = Quaternion.Euler(0f, b.eulerAngles.y, 0f); }
        static GameObject Thing(StoryContext c, string type, Vector3 at, float yaw, string id) { var g = c.Spawn(type, at, yaw, "vision_" + id); if (g) { foreach (var k in g.GetComponentsInChildren<Collider>(true)) k.enabled = false; foreach (var o in g.GetComponentsInChildren<UnityEngine.AI.NavMeshObstacle>(true)) o.enabled = false; /* what nobody bumps into shuts no way either: the drum between the two cut the walkway in half */ } return g; } // both machines have their own: the net leaves everything with this name alone
        /// <summary>A plain block, for what nobody has modelled yet: boards of the cab, a rib, a ring.</summary>
        static Transform Block(StoryContext c, string name, Vector3 at, Vector3 size, Color colour, Transform parent = null, PrimitiveType shape = PrimitiveType.Cube)
        {
            if (!lit) lit = Shader.Find("Universal Render Pipeline/Lit"); var g = GameObject.CreatePrimitive(shape); g.name = name; g.layer = 12; if (g.TryGetComponent<Collider>(out var col)) { col.enabled = false; UnityEngine.Object.Destroy(col); } g.transform.SetParent(parent ? parent : c.S.Root, false); if (parent) g.transform.localPosition = at; else g.transform.position = at; g.transform.localScale = size; Material mat = null;
            if (lit) { mat = new Material(lit) { name = name }; mat.SetColor("_BaseColor", colour); mat.SetFloat("_Smoothness", .25f); g.GetComponent<MeshRenderer>().sharedMaterial = mat; } c.OnLeave(() => { if (g) UnityEngine.Object.Destroy(g); if (mat) UnityEngine.Object.Destroy(mat); }); return g.transform;
        }
        static Shader lit; static readonly Color Steel = new(.33f, .34f, .36f), Brass = new(.55f, .43f, .2f), Wood = new(.36f, .27f, .18f), Dark = new(.03f, .03f, .035f), Chalk = new(.8f, .79f, .74f);
        /// <summary>The automatic player goes there and stays. A goal that is moved is given anew, or he would stand where it was.</summary>
        /// <summary>He goes there and comes back to it, whatever takes him away in between. Only for the work of one step: it ends with it.</summary>
        static async Awaitable BotStays(StoryContext c, Vector3 at, float r = 1f) { while (true) { await BotTo(c, at, r); await c.Until(() => !c.Near(at, r + 1f)); } }
        static async Awaitable BotTo(StoryContext c, Vector3 at, float r = 1f) { using (c.Goal("goto", "two_way", at, r)) await c.Until(() => c.Near(at, r)); }
        static void Sound(StoryContext c, string sfx, Vector3 at, float vol = 1f, string caption = null, float pitch = 1f) { c.Sfx(sfx, at, vol, pitch); if (caption != null) c.Caption(caption, at, 2.2f); }
        /** both machines say what they heard; the figures and he hear it where it is decided */ static void Loud(StoryContext c, Vector3 at, float loud, int who) { if (c.Decides) G.Enemies?.MakeNoise(at, loud, who == I ? "player" : "partner"); }
        static void HeGoes() { if (G.Authority && He is { State: not PeekyState.Dormant } p) p.Vanish(); }
        /// <summary>He is put somewhere, and never in anybody's picture unless the scene says so.</summary>
        static bool HeStands(StoryContext c, Vector3 at, float yaw, PeekyState state, bool lethal = false, bool seen = false) { if (!c.Decides || He == null || !seen && Seen(at)) return false; if (He.State == PeekyState.Dormant || !He.Visible) He.Appear(at, yaw, state); else { He.Teleport(at, yaw); He.State = state; } He.Lethal = lethal; return true; }
    }
}
