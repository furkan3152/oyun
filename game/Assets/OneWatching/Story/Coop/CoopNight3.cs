using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    /// <summary>The third stretch of the night for two: "One person" (16, co3.01 to co3.08). He helps, he puts a house to bed, one sits and one winds, one is out there and one in here, forty-two turns, three endings, the friend's tape. Each part has a file of its own; the places stand in CoopNight3.Places.cs, the rules in Core/Duo/LastNight.cs.</summary>
    public sealed partial class CoopNight3 : Chapter
    {
        public override string Id => "co3"; public override int Order => 103;
        public override IEnumerable<Beat> Beats() { yield return Helps(); yield return Bedtime(); yield return WhoSits(); yield return OutAndIn(); yield return FortyTwo(); yield return EndNone(); yield return EndOne(); yield return EndTwo(); yield return OtherTape(); }

        // ---- what the night remembers of this stretch. A scene has two sets of bits and four numbers, and gives them back when it is over
        const string Bits = "third_bits", Said = "third_said", N = "third_n", M = "third_m", A = "third_a", T = "third_t", /** 1 Danny, 2 Zoe: who is outside from the chair on */ Out = "third_out", Number = "number", Crank = "winding_handle", TheDrum = "drum";
        static bool Is(StoryContext c, int bit) => (c.Two.Num(Bits) & bit) != 0; static void Set(StoryContext c, int bit, bool on = true) { if (!c.Decides) return; int v = c.Two.Num(Bits), w = on ? v | bit : v & ~bit; if (w != v) c.Two.Set(Bits, w); }
        static void Num(StoryContext c, string id, int v) { if (c.Decides && c.Two.Num(id) != v) c.Two.Set(id, v); } static void Free(StoryContext c, CoopState night) { foreach (var n in new[] { Bits, Said, N, M, A, T }) night.Set(n, 0); }
        /** who is outside, 0 or 1. Before anybody has sat down: Danny */ static int Outer(StoryContext c) => Mathf.Clamp(c.Two.Num(Out, 1) - 1, 0, 1); static bool IAmOut(StoryContext c) => Alone && c.Two.Num(Out) == 0 ? false : Outer(c) == I;

        // ---- the two of them
        static int I => (int)Side.Role; static bool Two => G.Coop is { PartnerConnected: true, Solo: false }; static bool Alone => !Two && G.Coop is not { Link: CoopLink.Reconnecting }; static PartnerState Him => Two ? G.Coop.PartnerInfo : default; static bool Auto => G.Game?.Cmd?.Autoplay == true; static IPeeky He => G.Enemies?.Peeky;
        /** where he stands, or the figure in his clothes, or null */ static Vector3? At(int who) => who == I ? G.Player?.Transform ? G.Player.Transform.position : null : Two ? Him.Position : G.Coop?.Standing ? G.Coop.Standing.position : null;
        static Transform Body(int who) => who == I ? G.Player?.Transform : Two && G.Coop.Partner ? G.Coop.Partner : G.Coop?.Standing; /** he can do something: here, and not made ready somewhere */ static bool Plays(int who) => who == I ? G.Player is { Dead: false } && G.Coop is not { Caught: true } : Two && Him is { Caught: false, Dead: false, Away: false, Absent: false };
        static bool IsAt(int who, Vector3 at, float r) => At(who) is { } p && Close(p, at, r); static bool AnyAt(Vector3 at, float r) => IsAt(0, at, r) || IsAt(1, at, r); /** everybody who plays is there */ static bool AllAt(Vector3 at, float r) => (!Plays(0) || IsAt(0, at, r)) && (!Plays(1) || IsAt(1, at, r)) && (Plays(0) || Plays(1));
        /** the line is broken for a moment: nobody decides anything, and nobody gets nearer */ static bool Waits3 => !Two && !Alone; static float Flat(Vector3 a, Vector3 b) { a.y = b.y; return (a - b).magnitude; } static bool Close(Vector3 a, Vector3 b, float r) => Mathf.Abs(a.y - b.y) < 1.8f && Flat(a, b) < r; static float Yaw(Vector3 from, Vector3 to) { var d = to - from; return d.x * d.x + d.z * d.z < 1e-4f ? 0f : Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; }
        static bool Seen(Vector3 feet) { for (float h = .4f; h < 1.8f; h += .6f) { var p = feet + Vector3.up * h; if (G.Player != null && G.Player.Sees(p, .04f) || Two && G.Coop.PartnerSees(p)) return true; } return false; }
        static float Angle(int who, Vector3 at) { if (who == I) return G.Player?.GazeAngle(at) ?? 180f; return Two ? Vector3.Angle(Him.Look, at - Him.Eye) : 180f; }
        static bool Torch(int who) => who == I ? G.Player is { Flashlight: true } : Him.Flashlight; static float Noise(int who) => who == I ? G.Player?.NoiseLevel ?? 0f : Him.Noise; static string Hides(int who) => who == I ? G.Player?.HidingIn : string.IsNullOrEmpty(Him.HidingIn) ? null : Him.HidingIn;
        static Vector3 EyeOf(int who) => who == I ? G.Player?.EyePos ?? Vector3.zero : Him.Eye; static Vector3 LookOf(int who) => who == I ? G.Player?.LookDir ?? Vector3.forward : Him.Look; /** his hand is on something that has to be held */ static bool Holds(int who) => who == I ? G.Coop is { Hauling: true } || G.Coop == null && mineAlone : Two && Him.Haul; static bool mineAlone; static void Haul(bool on) { mineAlone = on; if (G.Coop != null) G.Coop.Hauling = on; }
        static string Named(string id) => StoryContext.T(id).Replace("{partner}", StoryContext.T(I == 0 ? "who_zoe" : "who_danny")); static string[] L(params string[] ids) => ids; static string Mine(string danny, string zoe) => I == 0 ? danny : zoe;

        // ---- what one of them does reaches the machine that decides
        static readonly ActLog log = new(Guid.NewGuid().ToString("N").Substring(0, 8)); static readonly Queue<string> own = new(); static string heard; const string Board = "co3.act";
        static string Tag(StoryContext c) => OneWatching.Beats.Short(c.S.Beat.Id).Replace(".", "") + ":";
        static void Do(StoryContext c, string act) { string all = Tag(c) + act; if (c.Decides) own.Enqueue(all); else if (Two) G.Coop.Post(Board, log.Add(all)); }
        static void Hears(StoryContext c, Action<int, string> act) => c.Beside(async b =>
        {
            string mine = Tag(c); own.Clear(); if (heard == null) ActLog.Fresh(Two ? G.Coop.PartnerPost(Board) : null, ref heard); // what he did before this program was started is done
            while (true) { if (b.Decides) { while (own.Count > 0) Take(I, own.Dequeue()); foreach (var a in ActLog.Fresh(Two ? G.Coop.PartnerPost(Board) : null, ref heard)) Take(1 - I, a); } await b.Frame(); }
            void Take(int who, string a) { if (!a.StartsWith(mine, StringComparison.Ordinal)) return; a = a.Substring(mine.Length); if (a.StartsWith("say:", StringComparison.Ordinal) && int.TryParse(a.Substring(4), out int bit)) Say(b, bit); else act?.Invoke(who, a); }
        });
        static void Say(StoryContext c, int bit) { if (c.Decides) { int v = c.Two.Num(Said); if ((v & bit) == 0) c.Two.Set(Said, v | bit); } else Do(c, "say:" + bit); } static bool Told(StoryContext c, int bit) => (c.Two.Num(Said) & bit) != 0;
        /// <summary>Both machines speak, but where nobody is left to answer nobody answers. On a call it stays with the two who play.</summary>
        static void Voices(StoryContext c, params (int bit, string[] ids)[] all) => c.Beside(async b => { int done = b.Two.Num(Said); while (true) { int now = b.Two.Num(Said); if ((now & ~done) != 0) foreach (var (bit, ids) in all) if ((now & bit) != 0 && (done & bit) == 0) { done |= bit; if (CoopTalk.On) continue; if (Alone) { string mine = Array.Find(ids, x => x.Contains(I == 0 ? "_danny_" : "_zoe_")); if (mine != null) await b.Say(mine); } else await b.Talk(ids); } await b.Frame(); } });

        // ---- setting up
        static void Begin(StoryContext c, string at, MusicState music, bool number = true, LightPreset light = LightPreset.Blackout) { c.Stage(new Stage { At = at, View = ViewMode.First, Light = light, Music = music, Rec = false, Live = false, Flashlight = true }); c.Allow(); Num(c, Number, number ? 1 : 0); }
        static void Here(StoryContext c, Vector3 at, float yaw, float apart = .45f) { if (c.Loading && G.Player != null) G.Player.Teleport(at + Quaternion.Euler(0f, yaw, 0f) * Vector3.right * (I == 0 ? -apart : apart), yaw); }
        static IMannequin Figure(StoryContext c, string id, Vector3 at, float yaw, string pose, MannequinState state = MannequinState.Prop, bool lethal = false) { if (!c.Decides || G.Enemies == null) return null; var m = G.Enemies.Mannequin(id) ?? G.Enemies.SpawnMannequin(id, at, yaw, pose); if (m == null) return null; m.State = state; m.Lethal = lethal; return m; }
        static void Gone(params string[] ids) { if (G.Authority) foreach (var i in ids) if (G.Enemies?.Mannequin(i) != null) G.Enemies.Despawn(i); }
        static GameObject Thing(StoryContext c, string type, Vector3 at, float yaw, string id, string standIn = null) { if (!AssetCatalog.Has<GameObject>(type)) type = standIn; if (type == null) return null; var g = c.Spawn(type, at, yaw, "vision_" + id); if (g) { foreach (var k in g.GetComponentsInChildren<Collider>(true)) k.enabled = false; foreach (var o in g.GetComponentsInChildren<UnityEngine.AI.NavMeshObstacle>(true)) o.enabled = false; /* what nobody bumps into shuts no way either: the drum between the two cut the walkway in half */ } return g; } // both machines have their own: the net leaves everything with this name alone
        /// <summary>A plain block, for what has no model yet. Solid ones carry feet.</summary>
        static Transform Block(StoryContext c, string name, Vector3 at, Vector3 size, Color colour, Transform parent = null, PrimitiveType shape = PrimitiveType.Cube, Quaternion? turn = null, bool solid = false)
        {
            if (!lit) lit = Shader.Find("Universal Render Pipeline/Lit"); var g = GameObject.CreatePrimitive(shape); g.name = name; g.layer = solid ? 8 : 12; if (!solid && g.TryGetComponent<Collider>(out var col)) { col.enabled = false; UnityEngine.Object.Destroy(col); } g.transform.SetParent(parent ? parent : c.S.Root, false); if (parent) g.transform.localPosition = at; else g.transform.position = at; if (turn is { } q) g.transform.localRotation = q; g.transform.localScale = size; Material mat = null;
            if (lit) { mat = new Material(lit) { name = name }; mat.SetColor("_BaseColor", colour); mat.SetFloat("_Smoothness", .22f); g.GetComponent<MeshRenderer>().sharedMaterial = mat; } c.OnLeave(() => { if (g) UnityEngine.Object.Destroy(g); if (mat) UnityEngine.Object.Destroy(mat); }); return g.transform;
        }
        static Shader lit; static readonly Color Steel = new(.33f, .34f, .36f), Brass = new(.55f, .43f, .2f), Wood = new(.36f, .27f, .18f), Dark = new(.03f, .03f, .035f), Chalk = new(.8f, .79f, .74f), Rust = new(.3f, .17f, .11f), Yellow = new(.75f, .57f, .1f);
        /// <summary>He goes there and comes back to it, whatever takes him away in between. Only for the work of one step: it ends with it.</summary>
        static async Awaitable BotStays(StoryContext c, Vector3 at, float r = 1f) { while (true) { await BotTo(c, at, r); await c.Until(() => !c.Near(at, r + 1f)); } }
        static async Awaitable BotTo(StoryContext c, Vector3 at, float r = 1f) { using (c.Goal("goto", "third_way", at, r)) await c.Until(() => c.Near(at, r)); }
        static async Awaitable BotHolds(StoryContext c, StorySpot s, Func<bool> until) { while (!until()) using (c.Goal("hold", s.Id, s.Focus, 1.2f)) await c.Until(until, 30f); } static async Awaitable BotUses(StoryContext c, StorySpot s, Func<bool> done) { while (!done()) using (c.Goal("interact", s.Id, s.Focus, 1.2f)) await c.Until(done, 30f); }
        static void Sound(StoryContext c, string sfx, Vector3 at, float vol = 1f, string caption = null, float pitch = 1f) { c.Sfx(sfx, at, vol, pitch); if (caption != null) c.Caption(caption, at, 2.2f); }
        static void Loud(StoryContext c, Vector3 at, float loud, int who) { if (c.Decides) G.Enemies?.MakeNoise(at, loud, who == I ? "player" : "partner"); }
        static void HeGoes() { if (G.Authority && He is { State: not PeekyState.Dormant } p) p.Vanish(); }
        static bool HeStands(StoryContext c, Vector3 at, float yaw, PeekyState state, bool lethal = false, bool seen = false) { if (!c.Decides || He == null || !seen && Seen(at)) return false; if (He.State == PeekyState.Dormant || !He.Visible) He.Appear(at, yaw, state); else { He.Teleport(at, yaw); He.State = state; } He.Lethal = lethal; return true; }
        /** he has somebody. The net finds a place for him; alone it is the same */ static void Catches(StoryContext c, int who, string cause) { if (!c.Decides) return; if (who == I) { if (G.Coop?.TryCatch(cause) != true) G.Player?.Die(cause); } else G.Coop?.CatchPartner("peeky", cause); }
        static StorySpot Place(string id, Func<Vector3> at, string text, Func<bool> when = null, float range = 2.2f, bool once = false, Action<StorySpot> used = null, float hold = 0f) => new StorySpot(id, at, () => StoryContext.T(text)) { Once = once, When = when, Range = range, Used = used, HoldSeconds = hold }.Add();
        /** puts a place up for as long as the scene runs */ static StorySpot Place(StoryContext c, string id, Func<Vector3> at, string text, Func<bool> when = null, float range = 2.2f, bool once = false, Action<StorySpot> used = null, float hold = 0f) { var s = Place(id, at, text, when, range, once, used, hold); c.OnLeave(s.Dispose); return s; }

        /// <summary>His body is held by something: a board on a rope, the wet ground. He looks where he likes and his hands work, but his feet do not carry him. The eye goes where the scene says, and the body with it.</summary>
        sealed class Pinned
        {
            readonly CharacterController feet; readonly Transform body; bool on; /** ends: where he stands when the scene takes its hands off him */ public Pinned(StoryContext c, Func<Vector3?> ends = null) { body = G.Player?.Transform; feet = body ? body.GetComponent<CharacterController>() : null; if (feet) feet.enabled = false; on = true; c.OnLeave(() => Let(ends?.Invoke())); }
            public bool On => on; public void To(Vector3 at) { if (!on || !body || G.Coop is { Caught: true }) return; body.position = at; Physics.SyncTransforms(); } /** so high is his eye: what is below the floor is in nobody's picture */ public void Eye(Vector3 eye) { if (G.Player is { } p && body) To(eye - (p.EyePos - body.position)); }
            /** null: wherever he is */ public void Let(Vector3? at) { if (!on) return; on = false; float yaw = body ? body.eulerAngles.y : 0f; if (feet) feet.enabled = true; if (at is { } p && G.Coop is not { Caught: true }) G.Player?.Teleport(p, yaw); /* whom he has made ready stays where he was put */ }
        }
        /// <summary>The friend's body is not drawn: he lies under the steel, and only his arms are there.</summary>
        static void Shown(bool on) { var t = Two ? G.Coop.Partner : null; if (t) foreach (var r in t.GetComponentsInChildren<Renderer>(true)) r.forceRenderingOff = !on; }

        // ---- the night as both of them can go back to it
        /// <summary>Written on both machines before they part. What happens after it ends the night, and none of that is ever saved.</summary>
        static void KeepWay(StoryContext c) { if (c.Two.Beat == c.S.Beat.Id) c.Keep(GameState.BackKey, Convert.ToBase64String(c.Two.ToBytes())); }
        /// <summary>From the chair on: as soon as one of the four facts is there, both machines know which ending it is and go. Nobody waits for the other one to be told.</summary>
        static void WatchTheEnd(StoryContext c)
        {
            if (c.Loading && c.Decides) LastHour.Undo(c.Two);
            c.Beside(async b => { while (true) { if (EndingBook.Current.ResolveForTwo(b.S.Beat.Id, n => LastHour.Value(b.Two, n)) is { } e) { int left = b.Two.Num(LastHour.Left); b.Keep(LastHour.Left, left); b.Keep(Out, b.Two.Num(Out)); await b.Wait(.35f); b.Jump(e.Scene); return; } await b.Frame(); } });
        }
        static void Fact(StoryContext c, LastFacts f, int left = -1) { if (!c.Decides) return; if (left >= 0) c.Two.Set(LastHour.Left, left + 1); LastHour.Set(c.Two, f); }
    }
}
