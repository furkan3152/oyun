using UnityEngine;
using UnityEngine.AI;
namespace OneWatching.World
{
    /// <summary>One door. The motion is DoorMotion; this is its body: leaves, collision, sight, navigation, sound, and what a hand can do with it.</summary>
    public sealed class WorldDoor : MonoBehaviour, IDoor, IInteractable
    {
        MallScene mall; DoorMotion motion; float w, h; int roomA, roomB; bool hide, rubble, pendingClose, eased; float pendingSeconds; bool pendingSlam; Transform[] leaves; Collider[] solid = System.Array.Empty<Collider>(), sight = System.Array.Empty<Collider>(); NavMeshObstacle block; RoomPortals.Portal portal; Material cloth; float side = 1; float shown = -1; Renderer[] rs; Transform bar; float nextRattle; string hideSound; bool stale; DoorWant? pending; float nextLook; bool mine, lift; /** the steel shutter before a glass door */ internal WorldDoor Front;
        public string Id { get; private set; } public bool IsOpen => motion.Pos > .5f; public bool Locked { get; private set; } public Vector3 Position => transform.position; public float Openness => motion.Pos; public string Kind => motion.Kind.ToString().ToLowerInvariant(); public bool Moving => motion.Moving || pendingClose; public int RoomA => roomA; public int RoomB => roomB; public DoorKind DoorKind => motion.Kind; public bool ForHiding => hide;
        /// <summary>Set by the service: sends Ev.DoorMoved and Core events.</summary>
        internal System.Action<WorldDoor, string> Report;
        bool Opaque => motion.Kind != DoorKind.Glass; float Thick => motion.Kind switch { DoorKind.Shutter => .05f, DoorKind.Curtain => .06f, DoorKind.Glass => .03f, _ => .055f };

        internal void Init(MallScene m, string id, DoorKind kind, float width, float height, int a, int b)
        {
            mall = m; Id = id; w = width; h = height; roomA = a; roomB = b; motion = new DoorMotion(kind); motion.Event += OnMotion; foreach (var p in m.Rooms.Portals) if (p.Door == id) portal = p;
            if (kind != DoorKind.Open) Body(); rs = GetComponentsInChildren<Renderer>(true); int zone = Mathf.Max(a, b >= 0 && a < 0 ? b : a); foreach (var r in rs) { MaterialBank.SetZone(r, zone); r.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off; }
            Default(); if (kind is DoorKind.Wood or DoorKind.Metal or DoorKind.Glass or DoorKind.Exit or DoorKind.Shutter) Interactables.Add(this);
        }
        void OnDestroy() => Interactables.Remove(this);
        /// <summary>The state at the start of a run: shops open, everything else shut.</summary>
        public void Default()
        {
            Locked = motion.Kind == DoorKind.Exit || rubble; pendingClose = lift = false; pending = null; motion.Snap(motion.Kind is DoorKind.Open or DoorKind.Shutter || hide && motion.Kind == DoorKind.Curtain ? 1 : 0); shown = -1; Apply();
        }

        // ------------------------------------------------------------------ body
        void Body()
        {
            var bank = mall.Bank; var k = motion.Kind; string model = mall.Manifest.Doors.TryGetValue(Id, out var mm) ? mm : mall.Manifest.Doors.TryGetValue(k.ToString().ToLowerInvariant(), out mm) ? mm : "door_leaf_" + k.ToString().ToLowerInvariant(); var prefab = AssetCatalog.Get<GameObject>(model);
            int n = k is DoorKind.Glass or DoorKind.Lift ? 2 : k is DoorKind.Shutter or DoorKind.Curtain or DoorKind.Vent ? 1 : w > 1.5f ? 2 : 1; leaves = new Transform[n]; float lw = w / n; var cs = new Collider[n]; var ss = new Collider[Opaque ? n : 0];
            for (int i = 0; i < n; i++)
            {
                // Leaf origin: the hinge or the closed outer edge, on the floor. Its inside runs along +x.
                var leaf = new GameObject("leaf") { layer = Lay.World }.transform; leaf.SetParent(transform, false); bool right = i == 1; leaf.localPosition = new Vector3(right ? w / 2 : -w / 2, 0, 0); leaf.localRotation = right ? Quaternion.Euler(0, 180, 0) : Quaternion.identity; leaves[i] = leaf;
                if (k == DoorKind.Shutter) { leaf.localPosition = new Vector3(0, h, 0); leaf.localRotation = Quaternion.identity; }
                if (prefab && k != DoorKind.Shutter && k != DoorKind.Curtain) { var g = Instantiate(prefab, leaf); foreach (var c in g.GetComponentsInChildren<Collider>(true)) Destroy(c); g.transform.localPosition = new Vector3(lw / 2, 0, 0); if (mall.Turn != 0) g.transform.localRotation = Quaternion.Euler(0, mall.Turn, 0) * g.transform.localRotation; bank.Dress(g, 0, default, false); } else Leaf(leaf, lw, k);
                var box = leaf.gameObject.AddComponent<BoxCollider>(); box.center = k == DoorKind.Shutter ? new Vector3(0, -h / 2, 0) : new Vector3(lw / 2, h / 2, 0); box.size = new Vector3(k == DoorKind.Shutter ? w : lw, h, Mathf.Max(.08f, Thick)); cs[i] = box;
                if (Opaque) { var s = new GameObject("sight") { layer = Lay.Sight }; s.transform.SetParent(leaf, false); var sb = s.AddComponent<BoxCollider>(); sb.center = box.center; sb.size = box.size; ss[i] = sb; }
            }
            solid = cs; sight = ss; var o = new GameObject("nav block"); o.transform.SetParent(transform, false); block = o.AddComponent<NavMeshObstacle>(); block.shape = NavMeshObstacleShape.Box; block.center = new Vector3(0, 1, 0); block.size = new Vector3(w, 2, .5f); block.carving = true; block.carveOnlyStationary = false; block.enabled = false;
        }
        void Leaf(Transform leaf, float lw, DoorKind k)
        {
            var b = new Shell.Builder(); var bank = mall.Bank; float t = Thick, gap = .008f; var c = new Vector3(lw / 2, h / 2, 0);
            switch (k)
            {
                case DoorKind.Wood: Panel("mat_wood_walnut"); for (int s = -1; s <= 1; s += 2) { b.Box("mat_brass", new Vector3(lw - .09f, 1.02f, s * (t / 2 + .035f)), new Vector3(.13f, .025f, .025f)); b.Box("mat_brass", new Vector3(lw - .045f, 1.02f, s * (t / 2 + .005f)), new Vector3(.05f, .2f, .01f)); b.Box("mat_wood_oak", new Vector3(lw / 2, 1.62f, s * (t / 2 + .004f)), new Vector3(lw - .3f, .9f, .012f)); b.Box("mat_wood_oak", new Vector3(lw / 2, .58f, s * (t / 2 + .004f)), new Vector3(lw - .3f, .7f, .012f)); } break;
                case DoorKind.Metal: Panel("mat_metalpaint_green"); for (int s = -1; s <= 1; s += 2) { b.Box("mat_steel", new Vector3(lw / 2, .16f, s * (t / 2 + .003f)), new Vector3(lw - .06f, .28f, .006f)); b.Box("mat_steel", new Vector3(lw - .1f, 1.04f, s * (t / 2 + .035f)), new Vector3(.15f, .03f, .03f)); b.Box("mat_steel", new Vector3(lw - .05f, 1.04f, s * (t / 2 + .005f)), new Vector3(.07f, .18f, .01f)); } break;
                case DoorKind.Exit: Panel("mat_metalpaint_red"); for (int s = -1; s <= 1; s += 2) { b.Box("mat_steel", new Vector3(lw / 2, 1.0f, s * (t / 2 + .05f)), new Vector3(lw - .16f, .07f, .06f)); b.Box("mat_steel", new Vector3(lw / 2, .2f, s * (t / 2 + .003f)), new Vector3(lw - .06f, .36f, .006f)); } break;
                case DoorKind.Lift: Panel("mat_steel"); break;
                case DoorKind.Glass: b.Box("glass", c, new Vector3(lw - .1f, h - .16f, .012f)); foreach (float x in new[] { .025f, lw - .025f }) b.Box("mat_steel", new Vector3(x, h / 2, 0), new Vector3(.05f, h, .045f)); foreach (float y in new[] { .04f, h - .04f }) b.Box("mat_steel", new Vector3(lw / 2, y, 0), new Vector3(lw, .08f, .045f)); b.Box("mat_steel", new Vector3(lw - .11f, 1.15f, .06f), new Vector3(.03f, .9f, .03f)); b.Box("mat_steel", new Vector3(lw - .11f, 1.15f, -.06f), new Vector3(.03f, .9f, .03f)); break;
                case DoorKind.Shutter: Sheet(leaf, "mat_corrugated", new Vector3(-w / 2, 0, 0), w, -h, .0f, 1); var box = new Shell.Builder(); box.Box("mat_steel", new Vector3(0, h - .02f, 0), new Vector3(w + .1f, .34f, .3f)); for (int s = -1; s <= 1; s += 2) box.Box("mat_darkmetal", new Vector3(s * (w / 2 - .02f), h / 2, 0), new Vector3(.05f, h, .1f)); box.Build("housing", transform, bank.Shared); var bb = new Shell.Builder(); bb.Box("mat_darkmetal", Vector3.zero, new Vector3(w - .04f, .07f, .07f)); bar = bb.Build("bar", transform, bank.Shared).transform; return;
                case DoorKind.Curtain: Sheet(leaf, "mat_velvet_teal", new Vector3(0, h, 0), lw, -h + .04f, .045f, 40); var rod = new Shell.Builder(); rod.Box("mat_brass", new Vector3(0, h + .02f, 0), new Vector3(w + .06f, .025f, .025f)); rod.Build("rod", transform, bank.Shared); return;
                case DoorKind.Vent: Panel("mat_steel"); break;
            }
            b.Build("body", leaf, n => n == "glass" ? bank.Glass("door_glass", new Color(.74f, .88f, .85f, .06f), .5f, -1) : bank.Shared(n)); void Panel(string mat) => b.Box(mat, c, new Vector3(lw - gap, h - gap, t));
        }
        // Cloth or slats: a sheet whose texture belongs to its lower or free edge, so it can be drawn together without stretching the picture.
        void Sheet(Transform leaf, string mat, Vector3 top, float width, float height, float wave, int cols)
        {
            var mesh = new Mesh { name = "sheet" }; var P = new Vector3[(cols + 1) * 2]; var U = new Vector2[P.Length]; var T = new int[cols * 6]; for (int i = 0; i <= cols; i++) { float k = i / (float)cols, z = wave * Mathf.Sin(k * Mathf.PI * 2 * 7) * (1 + .3f * Mathf.Sin(k * 31)); P[i * 2] = top + new Vector3(k * width, 0, z * .6f); P[i * 2 + 1] = top + new Vector3(k * width, height, z); U[i * 2] = new Vector2(k, 1); U[i * 2 + 1] = new Vector2(k, 0); if (i == cols) break; int a = i * 2, t = i * 6; T[t] = a; T[t + 1] = a + 2; T[t + 2] = a + 1; T[t + 3] = a + 2; T[t + 4] = a + 3; T[t + 5] = a + 1; }
            mesh.vertices = P; mesh.uv = U; mesh.triangles = T; mesh.RecalculateNormals(); mesh.RecalculateTangents(); mesh.RecalculateBounds(); var g = new GameObject("sheet") { layer = Lay.World }; g.transform.SetParent(leaf, false); g.AddComponent<MeshFilter>().sharedMesh = mesh; cloth = new Material(mall.Bank.Shared(mat)) { name = mat }; cloth.SetFloat(Sh.Cull, 0); g.AddComponent<MeshRenderer>().sharedMaterial = cloth;
        }
        internal void MakeHide(string kind)
        {
            hide = true; hideSound = kind switch { "stall" => "stall", "locker" => "locker", "fridge" => "fridge", _ => null }; Interactables.Remove(this); foreach (var c in solid) c.enabled = false; solid = System.Array.Empty<Collider>(); if (block) Destroy(block.gameObject); block = null; int room = mall.Zone(Position + Vector3.up); bool model = room >= 0 && !mall.Missing.Contains(mall.Rooms[room].Id); roomA = roomB = room; foreach (var r in rs) MaterialBank.SetZone(r, room);
            if (model && !mall.Manifest.Doors.ContainsKey(Id) && motion.Kind != DoorKind.Curtain) foreach (var r in rs) r.enabled = false; Default();
        }
        internal void MakeRubble()
        {
            rubble = true; foreach (var r in rs) Destroy(r.gameObject); var b = new Shell.Builder(); var rng = new System.Random(1996); float R(float a, float c) => a + (c - a) * (float)rng.NextDouble();
            // Walled up in a hurry from what lay about: a rough core that no light comes through, stones in courses before it on both sides, none quite straight, and what was left over at its foot.
            b.Box("mat_concrete_dark", new Vector3(0, h / 2, 0), new Vector3(w + .04f, h + .04f, .14f));
            for (int side = -1; side <= 1; side += 2)
            {
                float y = 0; for (int row = 0; y < h - .03f; row++)
                {
                    float high = Mathf.Min(R(.13f, .21f), h - y); if (h - y - high < .07f) high = h - y; float x = -w / 2 - (row % 2 == 0 ? 0 : R(.08f, .16f));
                    while (x < w / 2 - .02f) { float to = x + R(.2f, .4f); if (w / 2 - to < .1f) to = w / 2; float a = Mathf.Max(x, -w / 2), c = Mathf.Min(to, w / 2); x = to; if (c - a < .04f) continue; float deep = R(.03f, .075f); b.Box(rng.Next(9) == 0 ? "mat_brick_red" : "mat_wall_stone", new Vector3((a + c) / 2, y + high / 2, side * (.07f + deep / 2 - .01f)), new Vector3(c - a - R(.008f, .02f), high - R(.008f, .02f), deep), Quaternion.Euler(R(-1.5f, 1.5f), R(-1.5f, 1.5f), R(-1.2f, 1.2f))); }
                    y += high;
                }
                for (int i = 0; i < 7; i++) { float s = R(.07f, .17f); b.Box("mat_wall_stone", new Vector3(R(-w / 2, w / 2), s * .28f, side * R(.18f, .4f)), new Vector3(s, s * .6f, s * R(.6f, 1)), Quaternion.Euler(R(-9, 9), R(0, 360), R(-9, 9))); }
            }
            var g = b.Build("rubble", leaves[0], mall.Bank.Shared); g.transform.localPosition = new Vector3(w / 2, 0, 0); rs = new[] { g.GetComponent<Renderer>() }; MaterialBank.SetZone(rs[0], Mathf.Max(0, roomA)); foreach (var c in solid) ((BoxCollider)c).size += Vector3.forward * .7f; Default();
        }

        // ------------------------------------------------------------------ the plan of the night
        /// <summary>How the next beat wants it. now: behind the black. Otherwise it waits until he does not see it. Whatever the story or his hand does to the door meanwhile wins.</summary>
        internal void Want(DoorWant x, bool now) { if (rubble || hide) return; owes = false; if (now) Stand(x); else { pending = x; nextLook = 0; } }
        void Stand(DoorWant x)
        {
            pending = null; owes = pendingClose = false; lift = x.Lift; Locked = x.Locked; if (!x.Day) motion.Snap(DoorMotion.Openness(motion.Kind, w, h, x.Gap)); else if (motion.Kind is DoorKind.Shutter or DoorKind.Open) motion.Snap(1); shown = -1; Apply(); Say("step");
        }
        /// <summary>Metres of opening now.</summary>
        internal float Gap => DoorMotion.Metres(motion.Kind, w, h, motion.Pos); public float Headroom => motion.Kind == DoorKind.Shutter ? Gap : h; public bool Passable => DoorMotion.Passes(motion.Kind, h, motion.Pos, Locked && motion.Pos < .3f) && !(rubble && motion.Pos < .5f); internal float Height => h; public bool NearSill(Vector3 feet, float reach) { var d = transform.InverseTransformPoint(feet); return Mathf.Abs(d.x) < w / 2f + .3f && Mathf.Abs(d.z) < reach; }
        bool Lift => lift && motion.Target * h < .5f;
        // The dial of the hand crank holds it at a height.
        internal void Hold(float openness) { pending = null; pendingClose = lift = false; motion.Snap(openness); if (motion.Pos != shown) Apply(); }
        // The scene comes before the plan, but what the plan has already unlocked is unlocked: it only waited until he looks away. Otherwise a scene that opens such a door would find it shut for the rest of the night.
        // The same the other way round: a door the plan has locked and the scene only shuts is locked as soon as he looks away, or it would stand open to every hand for the rest of the night.
        void Told(bool shuts = false) { if (mine) return; bool was = Locked; if (!shuts) owes = false; else if (DoorWant.LocksOnceShut(Locked, pending)) owes = true; Locked = DoorWant.StillLocked(Locked, pending); if (pending != null && GameState.Args.Autoplay && (owes || was != Locked)) Debug.Log($"DOOR {Id} {(owes ? "will be locked" : "unlocked at once")}"); pending = null; if (was != Locked) Nav(); } bool owes;

        // ------------------------------------------------------------------ use
        public void OpenBy(float metres, float seconds = 1f) => MoveTo(DoorMotion.Openness(motion.Kind, w, h, metres), seconds);
        public void Open(float seconds = 1f) { Told(); if (Locked) { Rattle(); return; } pendingClose = false; ChooseSide(); Say("open"); motion.Go(1, seconds); Sound("open", 1); }
        public void Close(float seconds = 1f) { Told(true); if (motion.Pos < .001f && !motion.Moving) return; if (Occupied()) { pendingClose = true; pendingSlam = false; pendingSeconds = seconds; return; } pendingClose = false; if (seconds > 0 && Held()) { Jam(seconds); return; } eased = seconds > 1.4f; Say("close"); motion.Go(0, seconds); Sound(eased ? "ease" : "close", eased ? .35f : .8f); }
        public void MoveTo(float openness, float seconds = 1f) { Told(openness < .01f); ChooseSide(); bool more = openness > motion.Pos, still = Mathf.Abs(openness - motion.Target) < .0005f; pendingClose = false; if (openness < .01f) { Close(seconds); return; } Say(openness < .4f && more && motion.Kind != DoorKind.Shutter ? "peek" : more ? "open" : "close"); motion.Go(openness, seconds); if (motion.Kind != DoorKind.Shutter) Sound("peek", .4f); else if (!still) Sound(more ? "open" : "close", 1); }
        public void Slam() { Told(true); if (motion.Kind == DoorKind.Open) return; if (Occupied()) { pendingClose = true; pendingSlam = true; return; } pendingClose = eased = false; if (Held()) { Jam(.3f); return; } Say("slam"); motion.Slam(); }
        public void Lock() { Told(); if (Locked) return; Locked = true; if (motion.Pos < .02f) G.Audio?.Sfx("door_lock", Position + Vector3.up, .6f); Say("lock"); Nav(); } public void Unlock() { Told(); if (!Locked) return; Locked = false; G.Audio?.Sfx("door_unlock", Position + Vector3.up, .8f); Say("unlock"); Nav(); }
        void Say(string what) => Report?.Invoke(this, what);
        void Rattle() { if (Time.unscaledTime < nextRattle) return; nextRattle = Time.unscaledTime + .8f; G.Audio?.Sfx(motion.Kind switch { DoorKind.Shutter => "shutter_rattle", DoorKind.Vent => "door_locked", DoorKind.Lift => "door_locked_metal", _ => "door_locked_" + Stuff }, Position + Vector3.up, .8f); Say("blocked"); }
        // It opens away from whoever stands closest to it.
        void ChooseSide() { if (motion.Pos > .03f || motion.Kind is DoorKind.Glass or DoorKind.Lift) return; var p = G.Player?.Transform; if (p && (p.position - Position).sqrMagnitude < 9) side = Vector3.Dot(p.position - Position, transform.forward) > 0 ? 1 : -1; }
        bool Occupied() { if (hide) return false; return In(G.Player?.Transform) || In(G.Net?.Partner); }
        /// <summary>Something that does not step aside stands in the doorway. The door meets it and stays half open.</summary>
        bool Held()
        {
            if (hide || motion.Kind is DoorKind.Open or DoorKind.Shutter or DoorKind.Curtain) return false; var e = G.Enemies; if (e == null) return false; var p = e.Peeky; if (p != null && p.Visible && In(p.Transform)) return true;
            var l = e.Mannequins; if (l != null) for (int i = 0; i < l.Count; i++) if (l[i] != null && l[i].Visible && In(l[i].Transform)) return true; return false;
        }
        void Jam(float seconds)
        {
            Say("blocked"); G.Audio?.Sfx("mannequin_hand", Position + Vector3.up * 1.2f, .8f); if (motion.Pos > .5f) { Sound("close", .5f); motion.Go(.5f, seconds * .6f); } else motion.Go(motion.Pos < .3f ? .3f : motion.Pos, .2f);
        }
        bool In(Transform t) { if (!t) return false; var q = transform.InverseTransformPoint(t.position); return Mathf.Abs(q.x) < w / 2 && Mathf.Abs(q.z) < .42f && q.y > -.5f && q.y < h; }
        string Stuff => motion.Kind switch { DoorKind.Wood => "wood", DoorKind.Glass => "glass", DoorKind.Lift => "lift", DoorKind.Exit => "exit", DoorKind.Vent => "vent", _ => "metal" };
        float slats = -9; bool slatsDown;
        // what: open, close, peek, ease (closing by hand, slowly)
        void Sound(string what, float volume)
        {
            var p = Position + Vector3.up * 1.2f; bool shut = what is "close" or "ease"; switch (motion.Kind) { case DoorKind.Open: return; case DoorKind.Shutter: if (shut == slatsDown && Time.time < slats) return; slatsDown = shut; slats = Time.time + 4.5f; G.Audio?.Sfx(shut ? "shutter_down" : "shutter_up", p, volume); return; /* a hand on the chain moves it every frame: that is one run of the slats, not sixty a second */ case DoorKind.Curtain: G.Audio?.Sfx(shut ? "curtain_close" : "curtain_open", p, volume * .7f); return; case DoorKind.Vent: G.Audio?.Sfx("door_vent", p, volume); return; }
            if (hideSound != null) { G.Audio?.Sfx(hideSound + (shut ? "_close" : "_open"), p, volume * .8f); return; } G.Audio?.Sfx("door_" + (what == "ease" ? "peek" : what) + "_" + Stuff, p, volume);
        }
        void OnMotion(string e, float speed)
        {
            if (e != "stop") return; var p = Position + Vector3.up * 1.2f;
            if (speed > 2.5f) { G.Audio?.Sfx(motion.Kind switch { DoorKind.Shutter => "shutter_slam", DoorKind.Curtain => "curtain_close", _ => "door_slam_" + Stuff }, p); if (motion.Kind != DoorKind.Curtain) { G.Enemies?.MakeNoise(Position, 1, "door"); if (G.Player != null && (G.Player.EyePos - p).sqrMagnitude < 16) G.Player.Shake(.12f, .18f); } }
            else if (motion.Kind == DoorKind.Shutter) G.Audio?.Sfx("shutter_stop", p, .7f); else if (eased && motion.Pos < .01f && motion.Kind is DoorKind.Wood or DoorKind.Metal or DoorKind.Exit && !hide) G.Audio?.Sfx("door_latch_" + Stuff, p, .4f);
        }

        // ------------------------------------------------------------------ IInteractable
        public string Prompt { get { if (Locked) return ""; string id = motion.Kind == DoorKind.Shutter ? "ui_world_lift_grille" : motion.Pos > .5f ? "ui_world_close" : Crouch ? motion.Pos > .05f ? "ui_world_ease_shut" : "ui_world_peek" : "ui_world_open"; return G.Lines != null && G.Lines.Has(id) ? G.Lines.Get(id).Text : ""; } }
        static bool Crouch => G.Player != null && G.Player.IsCrouching; public float HoldSeconds => motion.Kind == DoorKind.Shutter ? 1.6f : 0; /// <summary>A shut door that is not his business is part of the wall: no prompt, no handle to rattle. Only the way out may be pushed and refuse.</summary>
        public bool Enabled => isActiveAndEnabled && !motion.Moving && !hide && (!Locked || motion.Kind == DoorKind.Exit && !rubble) && (motion.Kind != DoorKind.Shutter || Lift) && (Front == null || Front.Passable);
        public Vector3 Focus => motion.Kind == DoorKind.Shutter ? Position + transform.right * (G.Player?.Transform ? Mathf.Clamp(transform.InverseTransformPoint(G.Player.Transform.position).x, .4f - w / 2, w / 2 - .4f) : 0) + Vector3.up * .5f : Position + Vector3.up * 1.1f + (leaves != null && leaves.Length > 0 && motion.Pos > .5f && w < 1.5f ? leaves[0].right * (w * .7f) - transform.right * (w * .35f) : Vector3.zero); public float Range => 1.9f + w * .25f;
        public void OnInteract() { mine = true; try { Use(); } finally { mine = false; } }
        void Use()
        {
            if (motion.Kind == DoorKind.Shutter) { if (!Lift) return; OpenBy(2.05f, 2.4f); lift = false; G.Enemies?.MakeNoise(Position, .6f, "player"); Ev.Interacted?.Invoke(Id); return; }
            if (Locked) { Rattle(); Ev.Interacted?.Invoke(Id); return; } bool run = G.Player != null && G.Player.IsRunning; float noise = Crouch ? .04f : run ? .55f : .18f;
            if (motion.Pos > .5f) { if (run) Slam(); else Close(Crouch ? 1.9f : .85f); } else if (Crouch) { if (motion.Pos > .05f) { if (GameInput.Move.y > .4f) Open(1.8f); /* he leans against it: he wants through, not only a look */ else Close(1.6f); } else MoveTo(.24f, 1.5f); } else Open(run ? .38f : .9f);
            G.Enemies?.MakeNoise(Position, noise, "player"); Ev.Interacted?.Invoke(Id);
        }

        // ------------------------------------------------------------------ frame
        internal void Tick(float dt)
        {
            if (pending is { } x && (nextLook -= dt) <= 0) { nextLook = .25f; var p = G.Player; var to = p?.Transform ? p.Transform.position - Position : Vector3.one * 99; if (!motion.Moving && Unseen.Now(p == null || G.Game != null && G.Game.Busy, p != null && p.SeesBounds(new Bounds(Position + Vector3.up * (h / 2), new Vector3(w, h, w))), Occupied(), new Vector2(to.x, to.z).magnitude - w / 2 + Mathf.Abs(to.y) * .5f)) Stand(x); }
            else if (owes && motion.Pos < .001f && !motion.Moving && !pendingClose && (nextLook -= dt) <= 0) { nextLook = .25f; if (G.Player != null && !Occupied() && !G.Player.SeesBounds(new Bounds(Position + Vector3.up * (h / 2), new Vector3(w, h, w)))) { owes = false; Locked = true; Nav(); Say("step"); } }
            if (pendingClose && !Occupied()) { pendingClose = false; mine = true; if (pendingSlam) Slam(); else Close(pendingSeconds); mine = false; }
            if (!motion.Moving && motion.Pos == shown) { if (stale && !Occupied()) Apply(); return; } // somebody stood in the closed door: it becomes solid once he is through
            if (motion.Moving && motion.Target < .05f && motion.Pos is > .05f and < .8f && Held()) Jam(.4f); motion.Tick(dt); Apply();
        }
        void Apply()
        {
            float p = motion.Pos; bool crossed = shown < 0 || (shown < .004f) != (p < .004f); shown = p; if (leaves != null) Place(p);
            bool hard = p < (motion.Kind is DoorKind.Glass or DoorKind.Lift ? .2f : .3f) && !rubble || rubble && p < .5f; stale = false; foreach (var c in solid) if (c.enabled != hard) { if (hard && Occupied()) stale = true; else c.enabled = hard; } if (motion.Kind == DoorKind.Shutter && solid.Length > 0) solid[0].enabled = p < .97f;
            if (motion.Kind == DoorKind.Shutter || motion.Kind == DoorKind.Curtain) foreach (var c in sight) c.enabled = p < .95f; if (rubble) { foreach (var r in rs) r.enabled = p < .5f; foreach (var c in sight) c.enabled = p < .5f; }
            if (crossed && portal != null) portal.Blocked = Opaque && motion.Kind != DoorKind.Open && p < .004f; Nav();
        }
        void Nav() { if (!block) return; bool want = motion.Kind is DoorKind.Shutter or DoorKind.Lift ? !Passable : rubble ? motion.Pos < .5f : Locked ? motion.Pos < .3f : motion.Pos < .05f && motion.Kind is DoorKind.Exit or DoorKind.Vent; if (block.enabled != want) block.enabled = want; }
        void Place(float p)
        {
            switch (motion.Kind)
            {
                case DoorKind.Glass: case DoorKind.Lift: for (int i = 0; i < 2; i++) { float s = i == 0 ? -1 : 1; leaves[i].localPosition = new Vector3(s * (w / 2 + p * (w / 2 - .06f)), 0, motion.Kind == DoorKind.Glass ? .05f * p : 0); } break;
                case DoorKind.Shutter: { float k = Mathf.Max(.02f, 1 - p); leaves[0].localScale = new Vector3(1, k, 1); cloth.SetTextureScale(Sh.BaseMap, new Vector2(w / 1.5f, h * k / 1.5f)); bar.localPosition = new Vector3(0, h * p + .035f - (p > .97f ? .1f : 0), 0); break; }
                case DoorKind.Curtain: { float k = Mathf.Lerp(1, .2f, p); leaves[0].localScale = new Vector3(k, 1, Mathf.Lerp(1, 2.2f, p)); cloth.SetTextureScale(Sh.BaseMap, new Vector2(w * 1.4f, h)); break; }
                case DoorKind.Vent: if (!rubble) leaves[0].localRotation = Quaternion.Euler(-100 * p, 0, 0); break;
                default: for (int i = 0; i < leaves.Length; i++) leaves[i].localRotation = Quaternion.Euler(0, (i == 0 ? 0 : 180) + side * (i == 0 ? 1 : -1) * p * 98, 0); break;
            }
        }
        /// <summary>Hidden together with its two rooms.</summary>
        int number = -2; byte[] asked; readonly System.Collections.Generic.List<(Renderer r, UnityEngine.Rendering.ShadowCastingMode cast)> dark = new();
        /// <summary>A leaf that no look from where he stands can meet, open or shut, only throws its shadow.</summary>
        internal void Met(SightMap map, byte[] bits)
        {
            if (rs == null || ReferenceEquals(bits, asked)) return; asked = bits; if (number == -2) number = map.Thing("door:" + Id, transform.position); bool gone = !SightMap.Has(bits, number); if (gone == dark.Count > 0) return;
            foreach (var (r, cast) in dark) if (r) r.shadowCastingMode = cast; dark.Clear(); if (!gone) return; foreach (var r in rs) if (r && r.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.Off) { dark.Add((r, r.shadowCastingMode)); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly; }
        }
        internal void Cull(RoomMask seen) { if (rs == null) return; bool on = roomA < 0 && roomB < 0 || seen.Has(roomA) || seen.Has(roomB); for (int i = 0; i < rs.Length; i++) if (rs[i]) rs[i].forceRenderingOff = !on; }
    }
}
