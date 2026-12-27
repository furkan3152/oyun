using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;
namespace OneWatching
{
    /// <summary>
    /// Every stain of the night (17, section 3; places: 14, section 7.6): whose it is, how old, where. A chapter names it and does nothing else: Put, and once somebody has been there with a cloth, Wipe.
    /// What has been put stays for the rest of the night and comes back with a save. Danny's own marks, wherever he happens to touch something, go through Print.
    /// </summary>
    public static class Stains
    {
        public enum Whose { /** his right hand */ Danny, /** a figure in the store. She was nobody's figure once */ Seven, /** those who sat behind the drums in 1996 */ Waited, /** whoever wore the costume first */ Wearer }
        public enum Age { /** wet, and in eight minutes it is not */ Fresh, /** brown, for thirty years */ Old, /** a cloth has been over it */ Wiped }
        public sealed class Stain
        {
            public string Id, Beat, Prop; public Whose Of; public Age Age; /** what the cloth leaves: a prop and its id */ public string Left, LeftId; /** null: whoever puts it says where */ public Func<(Vector3 at, float yaw)?> Place; /** something that lies with it */ public string With, WithId; public Vector3 WithAt; public float WithTurn;
        }
        static (Vector3, float)? By(string anchor, float right, float up, float ahead, float turn) { if (G.Layout == null || !G.Layout.TryGet(anchor, out var a)) return null; return (a.Pos + a.Rot * new Vector3(right, up, ahead), a.Yaw + turn); }
        static (Vector3, float)? Lever() { var o = By("generator_main", 0f, .95f, 0f, 180f); var g = G.World?.Prop("generator"); var t = g ? DeathStage.Find(g.transform, "pull") : null; return o is { } x && t ? (t.position, x.Item2) : o; }
        static (Vector3, float)? Glass() { if (By("main_doors", 0f, 0f, 0f, 180f) is not { } s) return null; var way = Quaternion.Euler(0f, s.Item2 + 180f, 0f); Vector3 fwd = way * Vector3.forward; float to = G.World?.Door("d_main") is { } d ? Mathf.Clamp(Vector3.Dot(d.Position - s.Item1, fwd), 0f, 3f) : 1f; return (s.Item1 + fwd * (to - .03f) + way * Vector3.right * -.55f + Vector3.up * 1.38f, s.Item2); }

        public static readonly IReadOnlyList<Stain> All = new[]
        {
            new Stain { Id = "blood_bench", Beat = "c3.02", Prop = "blood_temple_run", Of = Whose.Seven, Age = Age.Old },
            new Stain { Id = "blood_waited", Beat = "c3.21", Prop = "blood_wall_hands", Of = Whose.Waited, Age = Age.Old, Place = () => By("hide_gen_drums", -2.48f, .42f, -.3f, 90f) },
            new Stain { Id = "blood_starter", Beat = "c3.07", Prop = "blood_grip", Of = Whose.Danny, Place = Lever, With = "bandage_roll", WithId = "gauze_starter", WithAt = new Vector3(.22f, 0f, -.12f), WithTurn = 35f },
            new Stain { Id = "panel_print", Beat = "c4.05", Prop = "blood_finger_tips", Of = Whose.Danny, Left = "blood_wiped_print", LeftId = "panel_wiped", Place = () => By("panel_bellamys", .02f, 1.3f, .47f, 180f) },
            new Stain { Id = "panel_wiped", Beat = "c4.05", Prop = "blood_wiped_print", Of = Whose.Danny, Age = Age.Wiped, Place = () => By("panel_bellamys", .02f, 1.3f, .47f, 180f) },
            new Stain { Id = "old_collar", Beat = "c4.23", Prop = "blood_collar", Of = Whose.Wearer, Age = Age.Old, Place = () => By("salon_lamp", -.58f, .765f, .7f, 25f) },
            new Stain { Id = "blood_on_handle", Beat = "c5.01", Prop = "blood_grip", Of = Whose.Danny, Place = () => By("shutter_shaft", 0f, 1.16f, -.02f, 0f) },
            new Stain { Id = "door_red_hand", Beat = "c5.07", Prop = "blood_hand_on_glass", Of = Whose.Danny, Place = Glass },
        };
        public static Stain Named(string id) { foreach (var s in All) if (s.Id == id) return s; return null; }

        const string Key = "stain_"; static string N(float f) => f.ToString("0.000", CultureInfo.InvariantCulture); static float F(string s) => float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out float f) ? f : 0f;
        /// <summary>It is there from now on. at, yaw: only for the one that has no place of its own.</summary>
        public static GameObject Put(StoryContext c, string id, Vector3? at = null, float yaw = 0f)
        {
            var s = Named(id); if (s == null) { Debug.LogWarning($"Stains: nobody knows '{id}'"); return null; } var there = at is { } p ? (p, yaw) : s.Place?.Invoke(); if (there is not { } w) return null; c.Set(Key + id, $"{N(w.Item1.x)}|{N(w.Item1.y)}|{N(w.Item1.z)}|{N(w.Item2)}"); return Draw(s, w.Item1, w.Item2);
        }
        static GameObject Draw(Stain s, Vector3 at, float yaw)
        {
            var g = G.World?.Prop(s.Id); if (!g) g = G.World?.SpawnProp(s.Prop, at, yaw, s.Id); if (g) StainKeeper.Age(g, s.Id, s.Age); if (s.With != null && !G.World?.Prop(s.WithId)) { var foot = DeathStage.Ground(at + new Vector3(s.WithAt.x, -.2f, s.WithAt.z)); G.World?.SpawnProp(s.With, foot + Vector3.up * .005f, s.WithTurn, s.WithId); } return g;
        }
        /// <summary>Somebody has been here with a cloth.</summary>
        public static void Wipe(StoryContext c, string id) { var s = Named(id); if (s == null) return; G.World?.Despawn(id); c.Set(Key + id, ""); if (s.LeftId != null) Put(c, s.LeftId); }
        public static bool There(string id) => G.World?.Prop(id);

        // ---- his hand. The same list that Chapter 2 keeps
        const string Marks = "hand_marks", Count = "hand_mark_n"; const int Most = 16;
        public static void Mark(StoryContext c, string trace, Vector3 at, float yaw)
        {
            string all = c.Get(Marks, ""); if (all.Split(';').Length > Most) return; int n = c.Get(Count, 0) + 1; c.Set(Count, n); string one = $"{n}|{trace}|{N(at.x)}|{N(at.y)}|{N(at.z)}|{Mathf.RoundToInt(yaw)}"; c.Set(Marks, all.Length > 0 ? all + ";" + one : one); Draw(one);
        }
        static void Draw(string one) { var p = one.Split('|'); if (p.Length < 6 || G.World == null) return; string id = "hand_mark_" + p[0]; var g = G.World.Prop(id); if (!g) g = G.World.SpawnProp(p[1], new Vector3(F(p[2]), F(p[3]), F(p[4])), F(p[5]), id); if (g) StainKeeper.Age(g, id, p[1].Contains("wiped") ? Age.Wiped : Age.Fresh); }
        /// <summary>What his hand leaves on the wall or the plate in front of it. Nothing, unless the hand bleeds.</summary>
        public static void Print(StoryContext c, string trace, Vector3 towards)
        {
            var p = G.Player; if (p == null || DannyHand.Now is not (DannyHand.State.Open or DannyHand.State.Loose or DannyHand.State.Wet)) return; var from = p.EyePos; var d = towards - from; if (d.sqrMagnitude < .01f || !Physics.Raycast(from, d.normalized, out var h, d.magnitude + .9f, 1 << 8 | 1 << 11 | 1 << 12, QueryTriggerInteraction.Ignore) || Mathf.Abs(h.normal.y) > .35f) return; Mark(c, trace, h.point + h.normal * .006f, DeathStage.Yaw(h.normal));
        }
        public static void WipeMarks(StoryContext c, Func<Vector3, bool> gone = null)
        {
            string left = ""; foreach (var one in c.Get(Marks, "").Split(';')) { var p = one.Split('|'); if (p.Length < 6) continue; if (gone == null || gone(new Vector3(F(p[2]), F(p[3]), F(p[4])))) G.World?.Despawn("hand_mark_" + p[0]); else left += (left.Length > 0 ? ";" : "") + one; } c.Set(Marks, left);
        }
        /// <summary>After a save was loaded, or a scene began: whatever should be there and is not.</summary>
        internal static void Again()
        {
            var g = G.Game; if (g == null || G.World == null) return; foreach (var s in All) { string w = g.Get(Key + s.Id, ""); if (string.IsNullOrEmpty(w) || G.World.Prop(s.Id)) continue; var p = w.Split('|'); if (p.Length == 4) Draw(s, new Vector3(F(p[0]), F(p[1]), F(p[2])), F(p[3])); }
            string all = g.Get(Marks, ""); if (all.Length > 0) foreach (var one in all.Split(';')) Draw(one);
        }
        /// <summary>For the keeper: what may be there, and how old it was when it was made.</summary>
        internal static void Each(string marks, List<(string id, Age age)> into) { into.Clear(); foreach (var s in All) into.Add((s.Id, s.Age)); if (!string.IsNullOrEmpty(marks)) foreach (var one in marks.Split(';')) { var p = one.Split('|'); if (p.Length >= 6) into.Add(("hand_mark_" + p[0], p[1].Contains("wiped") ? Age.Wiped : Age.Fresh)); } }
    }

    /// <summary>Goes round the stains: brings back what a save has lost, lets the fresh ones dry while nobody looks, keeps them dark when the setting says so. It also looks after the ones a chapter has put up by hand.</summary>
    sealed class StainKeeper : MonoBehaviour
    {
        const float Dries = 480f, Round = 2f; const string Since = "since_"; static StainKeeper me; readonly List<(string id, Stains.Age age)> all = new(32); readonly Dictionary<string, (GameObject go, bool dry, bool dark)> seen = new(StringComparer.Ordinal); string marks; float next, again = -1f; GameObject tape; Layout tapeOf;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() => me = null;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Begin() { if (me) return; var g = new GameObject("StainKeeper"); DontDestroyOnLoad(g); me = g.AddComponent<StainKeeper>(); }
        void OnEnable() => Ev.BeatStarted += OnBeat; void OnDisable() => Ev.BeatStarted -= OnBeat; void OnBeat(string beat) { again = Time.unscaledTime + .5f; next = 0f; } // the scene lays out its own things first
        void Update()
        {
            float now = Time.unscaledTime; if (again > 0f && now > again) { again = -1f; if (G.Game is { InMenu: false }) Stains.Again(); next = 0f; } if (now < next) return; next = now + Round; if (G.World == null || G.Game == null || G.Game.InMenu) return; Tape();
            string m = G.Game.Get("hand_marks", ""); if (all.Count == 0 || !ReferenceEquals(m, marks)) { marks = m; Stains.Each(m, all); } for (int i = 0; i < all.Count; i++) { var g = G.World.Prop(all[i].id); if (g) Age(g, all[i].id, all[i].age); }
        }
        public static void Age(GameObject g, string id, Stains.Age age)
        {
            if (!me || !g) return; bool known = me.seen.TryGetValue(id, out var was) && was.go == g, dark = Blood.Reduced, dry = age != Stains.Age.Fresh; if (!dry && G.Game != null) { float since = G.Game.Get(Since + id, -1f); if (since < 0f) G.Game.Set(Since + id, since = G.Game.RunTime); dry = G.Game.RunTime - since > Dries; }
            if (known && was.dry == dry && was.dark == dark) return; if (known && was.dark == dark && G.Player != null && G.Player.InGaze(g.transform.position, 48f)) return; Blood.Look(g, dry); me.seen[id] = (g, dry, dark);
        }
        /// <summary>Eight crosses of tape on the floor behind the drums, one for each who was told where to sit.</summary>
        void Tape()
        {
            if (tape && tapeOf == G.Layout) { bool on = G.World.Era == Era.Now; if (tape.activeSelf != on) tape.SetActive(on); return; } if (tape) Destroy(tape); if (G.Layout == null || !G.Layout.TryGet("hide_gen_drums", out var a)) return; tapeOf = G.Layout;
            const int N = 8; var v = new Vector3[N * 8]; var n = new Vector3[N * 8]; var t = new int[N * 12]; for (int i = 0; i < N; i++) for (int k = 0; k < 2; k++)
            {
                float turn = (k == 0 ? 45f : -45f) + (i * 37 % 11 - 5f), half = .105f - (i * 13 % 4) * .008f; var q = Quaternion.Euler(0f, turn, 0f); var at = new Vector3(-1.80f + (i * 29 % 5 - 2f) * .008f, .0035f + k * .0006f, 1.50f - i * .52f); int o = (i * 2 + k) * 4, e = (i * 2 + k) * 6; v[o] = at + q * new Vector3(-.023f, 0f, -half); v[o + 1] = at + q * new Vector3(-.024f, 0f, half); v[o + 2] = at + q * new Vector3(.024f, 0f, half * .96f); v[o + 3] = at + q * new Vector3(.023f, 0f, -half * .98f); for (int x = 0; x < 4; x++) n[o + x] = Vector3.up; t[e] = o; t[e + 1] = o + 1; t[e + 2] = o + 2; t[e + 3] = o; t[e + 4] = o + 2; t[e + 5] = o + 3;
            }
            var mesh = new Mesh { name = "tape crosses" }; mesh.SetVertices(v); mesh.SetNormals(n); mesh.SetUVs(0, new Vector2[N * 8]); mesh.SetTriangles(t, 0); mesh.RecalculateTangents(); mesh.RecalculateBounds(); tape = new GameObject("waited_tape") { layer = 8 }; tape.transform.SetPositionAndRotation(a.Pos, a.Rot); tape.AddComponent<MeshFilter>().sharedMesh = mesh; var r = tape.AddComponent<MeshRenderer>(); r.shadowCastingMode = ShadowCastingMode.Off; r.sharedMaterial = Blood.Plain("old tape", new Color(.40f, .36f, .25f), .22f); Blood.Room(r, a.Pos);
        }
    }
}
