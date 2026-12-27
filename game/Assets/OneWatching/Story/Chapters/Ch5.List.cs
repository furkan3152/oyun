using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // Chapter 5, "Hour 24". The mall is in order again and one plinth is empty. What he has learned in four hours is needed once, in three minutes. After that he is asked three times, more and more quietly, to stay.
    // Last round: Ch5.Round.cs. The shaft: Ch5.Crank.cs. One lap over both floors: Ch5.Loop.cs. Ch5.Glass.cs, Ch5.Quiet.cs. Number eight: Ch5.Plinths.cs. Ch5.Hand.cs, Ch5.Door.cs.
    public sealed partial class Ch5 : Chapter
    {
        public override string Id => "ch5"; public override int Order => 6;

        /// <summary>Flags the endings may read. The N candle: "" in the chapel, "hand", "door" beside the studio door. The tag of number eight that he has read. The handle tied to the shaft with yellow thread.</summary>
        public const string Borrowed = "n_candle", GlassGone = "glass_gone", TagRead = "tag_8_read", Tied = "handle_tied";
        const string Handle = NightWork.Handle, Mouse = "windup_mouse", Tin = "coin_tin", Kit5 = "repair_kit";

        public override IEnumerable<Beat> Beats()
        {
            yield return new Beat { Id = "c5.21_last_round", Checkpoint = true, Setup = RoundSetup, Run = LastRound, End = RoundEnd, Assume = RoundEnd };
            yield return new Beat { Id = "c5.01_the_crank", Checkpoint = true, Setup = CrankSetup, Run = TheCrank, End = CrankEnd, Assume = CrankEnd };
            yield return new Beat { Id = "c5.02_the_loop", Checkpoint = true, Setup = LoopSetup, Run = TheLoop, End = LoopEnd };
            yield return new Beat { Id = "c5.03_the_glass", Setup = GlassSetup, Run = TheGlass, End = GlassEnd, Assume = c => c.Set(GlassGone, true) };
            yield return new Beat { Id = "c5.04_quiet", Checkpoint = true, Setup = QuietSetup, Run = Quietly, End = QuietEnd, Assume = c => { c.Set(Borrowed, "hand"); QuietEnd(c); } };
            yield return new Beat { Id = "c5.05_eight_plinths", Checkpoint = true, Setup = PlinthsSetup, Run = EightPlinths, End = PlinthsEnd, Assume = c => { if (c.Get(Borrowed, "") != "") c.Set(Borrowed, "door"); PlinthsEnd(c); } };
            yield return new Beat { Id = "c5.06_his_hand", Setup = HandSetup, Run = HisHand, End = HandEnd };
            yield return new Beat { Id = "c5.07_the_door", Checkpoint = true, Setup = DoorSetup, Run = TheDoor, End = DoorEnd };
        }

        // ---- what all of them need
        static bool On(string cfg) => G.Settings != null && G.Settings.On(cfg); static bool Bot => G.Game?.Cmd != null && G.Game.Cmd.Autoplay;
        static bool Is(string anchor) => G.Layout != null && G.Layout.Has(anchor); static bool HasIt(string thing) => G.Things != null && G.Things.Has(thing);
        /// <summary>What he wrote on the roof: "stage", "come" or "fine". It decides who is on the other end for the rest of the night.</summary>
        static string Wrote(StoryContext c) => c.Get("night_text", RoofText.Fine); static bool Comes(StoryContext c) => Wrote(c) != RoofText.Fine;
        /// <summary>A point beside an anchor, in metres of the plan: east, south, up.</summary>
        static Vector3 By(string anchor, float east, float south, float up = 0f) => StoryContext.Pos(anchor) + new Vector3(east, up, -south);
        static float YawTo(Vector3 from, Vector3 to) { var d = to - from; d.y = 0; return d.sqrMagnitude < 1e-4f ? 0f : Quaternion.LookRotation(d).eulerAngles.y; }
        static float Flat(Vector3 a, Vector3 b) { a.y = b.y; return (a - b).magnitude; }
        static Vector3 Flatten(Vector3 v) { v.y = 0; return v.sqrMagnitude < 1e-6f ? Vector3.forward : v.normalized; }
        static bool InView(Vector3 at) => G.Player != null && G.Player.Sees(at, .04f); static bool Unseen(Vector3 at, float up = 1.2f) => G.Player == null || !G.Player.Sees(at + Vector3.up * up, .08f);
        /** asked every frame: makes no garbage */ static bool Among(string room, string rooms) { if (string.IsNullOrEmpty(room)) return false; for (int at = 0; (at = rooms.IndexOf(room, at, StringComparison.Ordinal)) >= 0; at += room.Length) { int end = at + room.Length; if ((at == 0 || rooms[at - 1] == ' ') && (end == rooms.Length || rooms[end] == ' ')) return true; } return false; }
        /// <summary>The top of whatever stands on an anchor.</summary>
        static Vector3 OnTop(string anchor) { var p = StoryContext.Pos(anchor); return Physics.Raycast(p + Vector3.up * 1.5f, Vector3.down, out var h, 1.8f, ~0, QueryTriggerInteraction.Ignore) && h.point.y < p.y + 1.1f ? h.point : p; }
        static Vector3 PropAt(string id, Vector3 other) { if (G.Layout != null) foreach (var p in G.Layout.Props) if (p.Id == id) return p.Pos; return other; }
        static IMannequin Figure(string id, Vector3 at, float yaw, string pose, MannequinState state = MannequinState.Prop, int number = 0) { var m = G.Enemies?.Mannequin(id) ?? G.Enemies?.SpawnMannequin(id, at, yaw, pose, number); if (m != null) m.State = state; return m; }
        static void Away(params string[] figures) { foreach (var id in figures) if (G.Enemies?.Mannequin(id) != null) G.Enemies.Despawn(id); }
        /// <summary>A thing that has a model. It is only looked at: nobody stumbles over it.</summary>
        static GameObject Thing(StoryContext c, string type, Vector3 at, float yaw, string id, bool keep = true)
        {
            var had = id != null ? G.World?.Prop(id) : null; if (had) return had; if (!AssetCatalog.Has<GameObject>(type)) return null; var g = c.Spawn(type, at, yaw, id, keep); if (!g) return null; foreach (var x in g.GetComponentsInChildren<Collider>(true)) x.enabled = false; return g;
        }
        static Transform Part(Transform of, string name) { for (int i = 0; i < of.childCount; i++) { var t = of.GetChild(i); if (t.name == name) return t; if (Part(t, name) is { } deep) return deep; } return null; }
        static GameObject Flame(GameObject candle) { var t = candle ? Part(candle.transform, "emi_flame") : null; return t ? t.gameObject : null; }
        /// <summary>A draft lays a flame on its side: k 0 upright, 1 almost gone; towards: where the air goes.</summary>
        static void Lean(GameObject candle, float k, Vector3 towards) { var f = Flame(candle); if (!f) return; var t = f.transform; var axis = Vector3.Cross(Vector3.up, Flatten(towards)); t.rotation = Quaternion.AngleAxis(62f * k, axis) * (t.parent ? t.parent.rotation : Quaternion.identity); t.localScale = new Vector3(1f, 1f - .55f * Mathf.Abs(k), 1f); }
        static async Awaitable Noticed(StoryContext c, Func<Vector3> what, float range, float seconds = .7f, float half = 16f) { var m = new HoldMeter(seconds, 1f); while (!m.Tick(G.Player != null && (G.Player.EyePos - what()).sqrMagnitude < range * range && c.Looking(what(), half) && InView(what()), c.Dt)) await c.Frame(); }
        static async Awaitable Quiet(StoryContext c, float limit = 12f) { await c.Until(() => !c.S.Speaking, limit); }
        static IInteractable Button(string id) { foreach (var i in Interactables.All) if (i.Id == id) return i; return null; }

        /// <summary>No input for some seconds.</summary>
        sealed class Rest { Vector3 at, look; public float Seconds { get; private set; } public bool Tick(StoryContext c, float after) { var p = G.Player; if (p == null) return false; if ((p.Transform.position - at).sqrMagnitude > .0009f || (p.LookDir - look).sqrMagnitude > .0004f) { at = p.Transform.position; look = p.LookDir; Seconds = 0f; } else Seconds += c.Dt; return Seconds > after; } }

        /// <summary>First person, one viewer or none, and nobody anywhere who belongs to an earlier scene.</summary>
        static void Night(StoryContext c, string at, LightPreset light, MusicState music, int viewers = 1, Vector3? pos = null, float? yaw = null)
        {
            c.Stage(new Stage { At = at, Pos = pos, Yaw = yaw, View = ViewMode.First, Light = light, Music = music, Crowd = "none", Rec = true, Viewers = viewers }); c.Allow(); if (c.S.Beat.Prefix == "c5.21") { Ch3.Keeps(c); Reels.Offer(c); } else { Ch2.OccupiedCard(c); if (c.Loading) Ch3.Crack(c); } Away("rider_1", "rider_2", "rider_3", "rider_4"); PlinthAtTheDoors(c);
        }
        /// <summary>Beside the front doors stands something new, from the last round on. Nobody ever says a word about it.</summary>
        static void PlinthAtTheDoors(StoryContext c)
        {
            if (!Is("pose_doors")) return; var a = StoryContext.At("pose_doors"); if (G.World?.Prop("plinth_doors")) return; if (AssetCatalog.Has<GameObject>("plinth_pose")) c.Spawn("plinth_pose", a.Pos, a.Yaw, "plinth_doors", true);
        }
        /// <summary>The motor lies in pieces since c4.09 and the brake with it. A night that was begun later has to be told.</summary>
        static void Stripped(StoryContext c) { if (G.Run == null || !G.Run.Panels.On(NightPanels.Motor)) return; bool had = HasIt(Handle); var dial = G.World?.Shutter(NightWork.FrontDoor)?.Dial; float turns = dial?.Turns ?? 0f, limit = dial?.Limit ?? ShutterDial.Full; c.StripMotor(); if (had) G.Things?.Give(Handle); c.Dial(turns, false, limit); }
        /// <summary>The handle where he has let go of it, on the shaft. As a thing to carry it comes back with the hand that takes hold of it again.</summary>
        static Vector3 ShaftAt => StoryContext.Up("shutter_shaft", 1.12f) - StoryContext.At("shutter_shaft").Forward * .02f;
        static void HandleOnShaft(StoryContext c) { if (!Is("shutter_shaft")) return; if (G.Things?.Def(Handle) != null) G.Things.Take(Handle); Thing(c, Handle, ShaftAt, StoryContext.At("shutter_shaft").Yaw + 90f, "handle_on_shaft"); }
        /// <summary>The hole in the fountain hall. It was loud once; a scene that is loaded later finds it there in silence.</summary>
        static void Hole(StoryContext c)
        {
            c.Set(GlassGone, true); var h = G.World?.Hazards; if (h == null || h.GlassBroken) return; c.OnLeave(() => G.Audio?.Mute("glass", 0f)); G.Audio?.Mute("glass", 1f, 0f); h.ShatterGlassFloor(); c.Beside(async b => { await b.Wait(2.6f); G.Audio?.Mute("glass", 0f, 1.5f); });
        }

        // ---- after he has been caught: 09, section 3.6
        const string Sticker = "sticker_shoe";
        /// <summary>How he comes to. The first time a hand puts his hood right and brushes his shoulder; the second time his feet have been set side by side, and from then on there is something round on the toe of his shoe.</summary>
        static void ComesTo(StoryContext c)
        {
            int n = c.Get("catches", 0); if (n >= 2) OnTheShoe(c); if (!c.Loading || n < 1 || n > 2 || c.Get("came_to", 0) >= n) return; c.Keep("came_to", n);
            c.Beside(async b =>
            {
                await b.Wait(.7f); var p = G.Player; if (p == null) return; var he = G.Enemies?.Peeky; bool near = he is { Visible: true } && Flat(he.Transform.position, b.Me) < 2.2f; Vector3 Behind() => p.EyePos - p.LookDir * .3f;
                if (n == 1) { if (near) he.Touch("hair", 1.5f); b.Sfx("cloth_move", Behind(), .6f); p.NudgeView(0f, 7f, .5f); await b.Wait(1.2f); if (near) he.Touch("shoulder", 1.2f); b.Sfx("peeky_fur", Behind() + Vector3.Cross(Vector3.up, p.LookDir) * .25f, .5f); await b.Wait(.3f); b.Sfx("peeky_fur", Behind() + Vector3.Cross(Vector3.up, p.LookDir) * .25f, .4f); }
                else { p.LookAt(b.Me + Flatten(p.LookDir) * .45f, .8f); await b.Wait(.6f); b.Sfx("foot_shuffle", b.Me, .5f); await b.Wait(.5f); b.Sfx("foot_shuffle", b.Me, .35f); G.UI?.Toast(StoryContext.T("c5_02_ui_02"), 2.4f); b.Sfx("put_down", b.Me, .25f); }
            });
        }
        static void OnTheShoe(StoryContext c)
        {
            if (G.World?.Prop(Sticker) || !AssetCatalog.Has<GameObject>("sticker_danny")) return; Transform foot = null; foreach (var a in G.Player.Transform.root.GetComponentsInChildren<Animator>(true)) if (a.isHuman && a.GetBoneTransform(HumanBodyBones.RightToes) is { } t && t) { foot = t; break; } if (!foot) return;
            var s = Thing(c, "sticker_danny", foot.position + Vector3.up * .035f, 0f, Sticker); if (!s) return; s.transform.localScale *= .35f; s.transform.SetParent(foot, true);
        }
    }
}
