using System;
using UnityEngine;
using UnityEngine.AI;
namespace OneWatching
{
    // The boy with the cap, his mother, and what gets lost on a last day.
    public sealed partial class Ch1
    {
        // ---- the two of them. Always the same ids and kinds, so that it is the same boy in all scenes
        const string BoyId = "boy", MotherId = "boys_mother";
        static ICharacter Boy(StoryContext c, Vector3 pos, float yaw, bool keep = false) { var b = c.Person("kid_b", BoyId, pos, yaw, keep); if (CapAt(c) is CapHead or CapHome) Wear(c, b); return b; }
        static ICharacter Mother(StoryContext c, Vector3 pos, float yaw, bool keep = false) => c.Person("mother", MotherId, pos, yaw, keep);
        static bool Here(ICharacter p) => p?.Transform != null;
        /// <summary>A bone by its human name, else by the end of its name: a stand-in figure has bones and no avatar.</summary>
        static Transform Bone(Transform root, HumanBodyBones bone)
        {
            if (!root) return null; var a = root.GetComponentInChildren<Animator>(true); if (a && a.avatar && a.avatar.isHuman && a.GetBoneTransform(bone) is { } t && t) return t;
            string end = bone.ToString(); foreach (var k in root.GetComponentsInChildren<Transform>(true)) if (k.name.EndsWith(end, StringComparison.OrdinalIgnoreCase)) return k; return null;
        }
        /// <summary>A thing that hangs on somebody: it neither pushes nor stands in anybody's way.</summary>
        static void Pin(GameObject go, Transform to, Vector3 at, Quaternion turn)
        {
            foreach (var k in go.GetComponentsInChildren<Collider>(true)) k.enabled = false; foreach (var o in go.GetComponentsInChildren<NavMeshObstacle>(true)) o.enabled = false; go.transform.SetPositionAndRotation(at, turn); go.transform.SetParent(to, true);
        }

        // ---- the cap: on his head, on the tiles, in Danny's hand, in the box, home. One flag, and every scene of the day puts it where it is
        const string CapProp = "cap_boy"; // the only name here that reads like a caption and is a model
        const string CapKey = "cap", CapHead = "head", CapFloor = "floor", CapHand = "hand", CapBox = "box", CapHome = "home", CapChance = "c1.02"; static bool giving;
        static string CapAt(StoryContext c) => c.Get(CapKey, CapHead);
        static Vector3 CapSpot { get { var s = StoryContext.At("peeky_selfie"); return s.Pos + s.Forward * 1.1f + Vector3.back * 4.1f; } }
        static void Wear(StoryContext c, ICharacter boy)
        {
            if (!Here(boy) || G.World?.Prop("hat_worn")) return; var head = Bone(boy.Transform, HumanBodyBones.Head); if (!head) return; var cap = c.Spawn(CapProp, head.position, boy.Transform.eulerAngles.y, "hat_worn"); if (cap) Pin(cap, head, head.position + Vector3.up * 0.14f, boy.Transform.rotation);
        }
        static void DropCap(StoryContext c, bool quiet = false)
        {
            G.World?.Despawn("hat_worn"); if (CapAt(c) != CapHead) return; c.Set(CapKey, CapFloor); if (!quiet) c.Sfx("cloth_move", CapSpot, 0.35f); LayCap(c);
        }
        /// <summary>It lies there with its peak up. Whoever has had it in the middle of the picture for a second has seen it, and only then it can count against him that he left it.</summary>
        static void LayCap(StoryContext c)
        {
            Vector3 at = CapSpot; c.Spawn(CapProp, at, 205f, "hat_floor", keep: true); StorySpot s = null;
            s = c.Spot("cap", at + Vector3.up * 0.12f, "c1_02_ui_07", _ => { G.World?.Despawn("hat_floor"); c.Set(CapKey, CapHand); c.Sfx("pick_up", at, 0.6f); InHand(c); }, 0f, 2.2f, true, () => CapAt(c) == CapFloor);
        }
        static void InHand(StoryContext c) { var hand = Bone(G.Player?.Transform, HumanBodyBones.LeftHand); if (!hand || G.World?.Prop("hat_hand")) return; var cap = c.Spawn(CapProp, hand.position, 0f, "hat_hand"); if (cap) Pin(cap, hand, hand.position + Vector3.down * 0.06f, Quaternion.LookRotation(hand.forward.sqrMagnitude > 0.1f ? hand.forward : Vector3.forward)); }
        /// <summary>"That's my hat." He gets it back wherever the two of them meet, and it counts the same: he went after somebody.</summary>
        static async Awaitable GiveCap(StoryContext c, ICharacter boy)
        {
            if (CapAt(c) != CapHand || giving) return; giving = true;
            try
            {
                c.Set(CapKey, CapHome); c.Return(CapChance); boy.MoveTo(boy.Transform.position, 1f); boy.LookAt(G.Player?.Transform); await c.Until(() => !c.S.Speaking, 4f); await c.Say("c1_02_crowd_02"); c.Anim("carry_one", 0.2f); await c.Say("c1_02_danny_07"); boy.Play("reach"); await c.Wait(0.5f);
                G.World?.Despawn("hat_hand"); Wear(c, boy); c.Sfx("cloth_move", boy.Transform.position + Vector3.up, 0.4f); c.Anim("idle", 0.4f); boy.Play("idle"); if (!c.Get("gold_star", false)) { await c.Say("c1_02_crowd_03"); c.Set("gold_star", true); DannysStar(c); c.Sfx("paper_slide", c.Me + Vector3.up * 1.3f, 0.4f); }
                boy.LookAt(null);
            }
            finally { giving = false; }
        }
        /// <summary>Runs through every scene of the day: the cap on the tiles, in his hand, near the boy.</summary>
        static void TheCap(StoryContext c)
        {
            giving = false; if (CapAt(c) != CapFloor) G.World?.Despawn("hat_floor"); if (CapAt(c) != CapHand) G.World?.Despawn("hat_hand"); if (CapAt(c) == CapFloor) LayCap(c); else if (CapAt(c) == CapHand) InHand(c);
            c.Beside(async b =>
            {
                float seen = b.Get("saw_cap", false) ? 1f : 0f; while (true)
                {
                    await b.Wait(0.25f); string at = CapAt(b); if (at == CapFloor) { if (seen >= 1f) continue; seen = b.Near(CapSpot, 9f) && b.Looking(CapSpot + Vector3.up * 0.06f, 16f) ? seen + 0.25f : 0f; if (seen >= 1f) b.Set("saw_cap", true); continue; }
                    if (at != CapHand || giving || G.Player == null || G.Player.Locked) continue; var boy = G.Enemies?.Character(BoyId); if (Here(boy) && b.Near(boy.Transform.position, 2.6f)) await GiveCap(b, boy);
                }
            });
        }
        /// <summary>The mall has closed. What he saw and left lying is left.</summary>
        static void CapLeft(StoryContext c) { if (CapAt(c) == CapFloor && c.Get("saw_cap", false)) G.Run?.Mind.Note(Habit.CARE, false, CapChance + ".return"); G.World?.Despawn("hat_floor"); G.World?.Despawn("hat_hand"); }

        // ---- LOST & FOUND, on the information desk until somebody carries it downstairs
        static Vector3 BoxAt => StoryContext.At("info_desk").Pos + new Vector3(0f, 1.05f, 0.05f);
        /// <summary>The box and what lies in it. Day and night.</summary>
        static void LostBox(StoryContext c)
        {
            c.Spawn("box_open", BoxAt, 6f, "lost_found_box", keep: true); if (CapAt(c) != CapBox) G.World?.Despawn("hat_boxed"); else c.Spawn(CapProp, BoxAt + new Vector3(-0.14f, 0.12f, 0f), 40f, "hat_boxed", keep: true);
            if (c.Get("rabbit", "") != "box") G.World?.Despawn("rabbit_boxed"); else Sit(c.Spawn("plush_bunny", BoxAt + new Vector3(0.14f, 0.1f, 0.02f), 170f, "rabbit_boxed", keep: true));
        }
        static void Sit(GameObject go) { if (!go) return; foreach (var k in go.GetComponentsInChildren<Collider>(true)) k.enabled = false; foreach (var o in go.GetComponentsInChildren<NavMeshObstacle>(true)) o.enabled = false; }
        static void LostAndFound(StoryContext c)
        {
            LostBox(c); Prints.Put(c, ("c1_07_note_02", BoxAt + Vector3.up * 0.2f, 3f)); bool Has() => CapAt(c) == CapHand && !Here(G.Enemies?.Character(BoyId)) || c.Get("rabbit", "") == "hand";
            c.Spot("lost_found", BoxAt + Vector3.up * 0.25f, "c1_07_ui_07", _ =>
            {
                c.Sfx("put_down", BoxAt, 0.6f); if (CapAt(c) == CapHand) { G.World?.Despawn("hat_hand"); c.Set(CapKey, CapBox); c.Return(CapChance); }
                if (c.Get("rabbit", "") == "hand") { G.World?.Despawn("rabbit_hand"); c.Set("rabbit", "box"); G.Run?.Mind.Note(Habit.CARE, true, "c1.07.rabbit"); } LostBox(c);
            }, 0f, 2.4f, false, Has);
        }

        // ---- gold stars
        /// <summary>"You can have this. I have two." One on the mascot's chest, one on Danny's jacket.</summary>
        static GameObject Star(StoryContext c, string id, Transform on, Vector3 at, Vector3 outward)
        {
            if (!on || G.World?.Prop(id) is { } old && old && old.transform.IsChildOf(on)) return null; bool made = AssetCatalog.Has<GameObject>("sticker_star"); var go = c.Spawn(made ? "sticker_star" : "postit", at, 0f, id, keep: true); if (!go) return null; if (!made) Cut(go); Pin(go, on, at, Quaternion.LookRotation(Vector3.ProjectOnPlane(Vector3.up, outward).normalized, outward));
            // where on the cloth it sticks is remembered from the afternoon: at night he may lie, run or stoop when it is put on him again
            var t = go.transform; string key = id + "_at", was = c.Get(key, ""); var ci = System.Globalization.CultureInfo.InvariantCulture; var n = was.Split(' '); if (n.Length == 7) { float N(int i) => float.TryParse(n[i], System.Globalization.NumberStyles.Float, ci, out float v) ? v : 0f; t.localPosition = new Vector3(N(0), N(1), N(2)); t.localRotation = new Quaternion(N(3), N(4), N(5), N(6)).normalized; } else if (c.S.Beat.Prefix.StartsWith("c1", StringComparison.Ordinal)) c.Set(key, string.Format(ci, "{0:0.####} {1:0.####} {2:0.####} {3:0.####} {4:0.####} {5:0.####} {6:0.####}", t.localPosition.x, t.localPosition.y, t.localPosition.z, t.localRotation.x, t.localRotation.y, t.localRotation.z, t.localRotation.w)); return go;
        }
        static Mesh star, tape;
        /// <summary>Stand-ins until these two are modelled: the yellow note of the office, cut to another shape.</summary>
        static void Cut(GameObject go) { if (!star) { var v = new Vector3[11]; for (int i = 0; i < 10; i++) { float a = i * Mathf.PI / 5f, r = i % 2 == 0 ? 0.034f : 0.015f; v[i] = new Vector3(Mathf.Sin(a) * r, 0.002f, Mathf.Cos(a) * r); } v[10] = new Vector3(0f, 0.002f, 0f); var t = new int[30]; for (int i = 0; i < 10; i++) { t[i * 3] = 10; t[i * 3 + 1] = i; t[i * 3 + 2] = (i + 1) % 10; } star = Paper("gold_star", v, t); } Recut(go, star, new Color(1f, 0.76f, 0.2f)); }
        /// <summary>A square of tape on the floor, one pace wide, for one person who waits.</summary>
        internal static GameObject TapeSquare(StoryContext c, Vector3 at, float yaw, bool keep = false)
        {
            if (AssetCatalog.Has<GameObject>("tape_square")) return c.Spawn("tape_square", at, yaw, "tape_square", keep); var go = c.Spawn("postit", at, yaw, "tape_square", keep); if (!go) return null; if (!tape)
            {
                const float H = 0.55f, W = 0.05f; var v = new Vector3[16]; var t = new int[24]; for (int k = 0; k < 4; k++)
                {
                    var q = Quaternion.Euler(0, k * 90f, 0); int i = k * 4, j = k * 6; v[i] = q * new Vector3(-H, 0.003f, H); v[i + 1] = q * new Vector3(H - W, 0.003f, H); v[i + 2] = q * new Vector3(H - W, 0.003f, H - W); v[i + 3] = q * new Vector3(-H, 0.003f, H - W);
                    t[j] = i; t[j + 1] = i + 1; t[j + 2] = i + 2; t[j + 3] = i; t[j + 4] = i + 2; t[j + 5] = i + 3;
                }
                tape = Paper("tape_square", v, t);
            }
            Recut(go, tape, new Color(0.86f, 0.74f, 0.22f)); Sit(go); return go;
        }
        static Mesh Paper(string name, Vector3[] v, int[] t) { var n = new Vector3[v.Length]; for (int i = 0; i < n.Length; i++) n[i] = Vector3.up; return new Mesh { name = name, hideFlags = HideFlags.DontSave, vertices = v, normals = n, uv = new Vector2[v.Length], triangles = t }; }
        static void Recut(GameObject go, Mesh shape, Color colour)
        {
            var f = go.GetComponentInChildren<MeshFilter>(); if (!f) return; var old = f.sharedMesh; if (old && old.isReadable && old.uv.Length > 0) { var mid = Vector2.zero; foreach (var u in old.uv) mid += u; mid /= old.uv.Length; var uv = new Vector2[shape.vertexCount]; for (int i = 0; i < uv.Length; i++) uv[i] = mid; shape.uv = uv; }
            var scale = f.transform.lossyScale; f.sharedMesh = shape; f.transform.rotation = go.transform.rotation; f.transform.localScale = new Vector3(f.transform.localScale.x / Mathf.Max(0.01f, scale.x), f.transform.localScale.y / Mathf.Max(0.01f, scale.y), f.transform.localScale.z / Mathf.Max(0.01f, scale.z));
            if (f.TryGetComponent<Renderer>(out var r)) { var tint = new MaterialPropertyBlock(); tint.SetColor("_BaseColor", colour); r.SetPropertyBlock(tint); }
        }
        /// <summary>For the Setup of every scene of the night: the two stars are still where a boy has put them.</summary>
        internal static void Stars(StoryContext c)
        {
            PeekysStar(c); DannysStar(c); if (G.Player != null) G.Player.MarkedBack = c.Get("chalk_tick", false); /* the other thing somebody has put on him, where he does not see it */ void Did(string what) { if (what == "dressed") c.Beside(async b => { await b.Frame(); PeekysStar(b); }); } Ev.PeekyDid += Did; c.OnLeave(() => Ev.PeekyDid -= Did); // he has another body on, or his first one tonight: the old one takes the star with it at the end of the frame
        }
        static void DannysStar(StoryContext c) { if (!c.Get("gold_star", false)) { G.World?.Despawn("star_danny"); return; } var p = G.Player?.Transform; if (!p) return; var chest = Bone(p, HumanBodyBones.UpperChest) ?? Bone(p, HumanBodyBones.Chest); if (chest) Star(c, "star_danny", chest, chest.position + p.forward * 0.13f + p.right * -0.07f + Vector3.up * 0.05f, p.forward); }
        static void PeekysStar(StoryContext c) { var p = G.Enemies?.Peeky; if (!c.Get("peeky_star", false) || p is { Tame: true } && !c.S.Beat.Prefix.StartsWith("c1", StringComparison.Ordinal)) { G.World?.Despawn("star_peeky"); return; } /** on a tape it is 1996, and nobody has given him one */ if (p?.Transform == null) return; var chest = Bone(p.Transform, HumanBodyBones.UpperChest) ?? Bone(p.Transform, HumanBodyBones.Chest) ?? p.Transform; Star(c, "star_peeky", chest, p.Transform.position + Vector3.up * 1.32f + p.Transform.forward * 0.42f + p.Transform.right * -0.12f, p.Transform.forward); }
    }
}
