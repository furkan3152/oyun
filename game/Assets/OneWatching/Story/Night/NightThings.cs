using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    /// <summary>The things of the night: handle, map, card of fuses, diesel, the porcelain hand. Each is one object, on its hook, on the floor, in his hand or in his bag. How they are held belongs to the player module; where they are belongs here.
    /// Written into the run flags, so a death puts everything where it was. Without items in layout.json, and by day, there is nothing.</summary>
    [ServiceProvider(58)]
    public sealed class NightThings : MonoBehaviour, IThings
    {
        const string Key = "things_book"; readonly Dictionary<string, GameObject> objects = new(); ThingBook book = new(); PutsBack back; NightPlan plan; Layout planOf; string saved = "", beat; float look; bool night, dirty, hand;
        /// <summary>Things that are used where they stand (the fuse under the console): their prompt comes from the work there.</summary>
        static bool OwnPrompt(string type) => type == "fuse";

        void Awake() { G.Things = this; }
        void OnEnable() { Ev.RunStarted += OnRun; Ev.MenuEntered += OnMenu; Ev.BeatStarted += OnBeat; Ev.ThingChanged += OnThing; Ev.BookChanged += OnBook; }
        void OnDisable() { Ev.RunStarted -= OnRun; Ev.MenuEntered -= OnMenu; Ev.BeatStarted -= OnBeat; Ev.ThingChanged -= OnThing; Ev.BookChanged -= OnBook; if (ReferenceEquals(G.Things, this)) G.Things = null; }
        NightPlan Plan { get { if (planOf != G.Layout) { planOf = G.Layout; plan = planOf != null ? new NightPlan(planOf) : null; } return plan; } }

        void OnRun() { beat = null; night = false; Read(); Clear(); } void OnBook(string key) { var b = beat; if (b == null || key != null && key != Key) return; OnRun(); OnBeat(b); }
        /// <summary>After a death or a load, before anything is assumed or set up: everything is where the checkpoint has it.</summary>
        public static void Forget() { if (G.Things is NightThings t && t) t.OnRun(); }
        void OnMenu() { beat = null; night = false; Clear(); book = new(); saved = ""; }
        void Clear() { foreach (var id in objects.Keys) G.World?.Despawn(ObjectId(id)); objects.Clear(); back = null; dirty = false; hand = false; }
        void Read() { saved = G.Game?.Get(Key, "") ?? ""; book = saved.Length > 0 ? SaveJson.Safe<ThingBook>(saved) ?? new() : new(); if (G.Net == null || !G.Net.PartnerConnected) book.Alone(); }
        void Save() { if (G.Game == null || G.Game.InMenu) return; string s = SaveJson.Text(book); if (s == saved) return; saved = s; G.Game.Set(Key, s); }
        /// <summary>The flags go back with a death; the runner starts the scene again. So the book is opened anew at the start of every scene.</summary>
        void OnBeat(string id)
        {
            beat = id; if (G.Layout == null || G.Layout.Items.Count == 0 || Plan == null || !Plan.Known) return; night = HandleRule.WorkBegins(Plan, HandleRule.At(Plan, id, G.World?.Step)); if (!night) { if (objects.Count > 0) Clear(); return; }
            string s = G.Game?.Get(Key, "") ?? ""; bool all = back == null || s != saved; if (s != saved) Read(); if (back == null) { back = new PutsBack(Way); foreach (var i in G.Layout.Items.Values) { back.Hook(i.Id, HookPos(i.Id)); back.Need(i.Id, NeedPos(i.Id)); } } if (all) foreach (var i in G.Layout.Items.Values) Show(i.Id); hand = true;
        }
        static float Way(Vector3 a, Vector3 b)
        {
            if (G.World == null) return Vector3.Distance(a, b); corners.Clear(); if (!G.World.TryPath(a, b, corners) || corners.Count < 2) return Vector3.Distance(a, b); float d = 0f; for (int i = 1; i < corners.Count; i++) d += Vector3.Distance(corners[i - 1], corners[i]); return d;
        }
        static readonly List<Vector3> corners = new();
        static bool CutOff(Vector3 a, Vector3 b) { if (G.World == null) return false; corners.Clear(); return !G.World.TryPath(a, b, corners); }

        // ---- IThings
        public Layout.ItemDef Def(string id) => id != null && G.Layout != null && G.Layout.Items.TryGetValue(id, out var d) ? d : null;
        public GameObject Object(string id) { if (id == null) return null; if (objects.TryGetValue(id, out var o) && o) return o; if (!night || Def(id) == null || book.At(id) is ThingAt.Gone or ThingAt.Other) return null; Show(id); return objects.TryGetValue(id, out o) ? o : null; }
        public bool Has(string id) => id != null && book.Has(id); public ThingAt Where(string id) => book.At(id);
        public void Give(string id)
        {
            if (!Known(id) || !book.Give(id)) return; back?.Touched(id); Save(); if (objects.TryGetValue(id, out var o) && o) o.SetActive(false);
            // the card: what he can use up is counted with the other items
            if (Def(id).Type == "fuse_card" && G.Game != null && !G.Game.Get("fuse_card_taken", false)) { G.Game.Set("fuse_card_taken", true); G.Game.AddItem("fuse", FusesOnCard); }
            Ev.ThingChanged?.Invoke(id, "given");
        }
        /// <summary>Walt bought them by the card.</summary>
        public const int FusesOnCard = 6;
        public void Take(string id) { if (!Known(id) || !book.Take(id)) return; Save(); Ev.ThingChanged?.Invoke(id, "taken"); if (objects.TryGetValue(id, out var o) && o) o.SetActive(false); }
        public void Place(string id, Vector3? pos = null, float yaw = 0f)
        {
            if (!Known(id)) return; if (G.Player != null && G.Player.Held == id) Ev.ThingChanged?.Invoke(id, "taken"); if (pos is Vector3 p) book.Lay(id, p, yaw); else book.Back(id); back?.Touched(id); Save(); Show(id); Ev.ThingChanged?.Invoke(id, pos == null ? "back" : "laid"); // also when a scene puts it somewhere: the other machine has to hear of it
        }
        public void Hook(string id, string anchor) { if (!Known(id)) return; book.HookAt(id, anchor); back?.Hook(id, HookPos(id)); Save(); if (night && book.At(id) == ThingAt.Hook) Show(id); }
        public void Need(string id, string anchor) { if (!Known(id)) return; book.NeedAt(id, anchor); back?.Need(id, NeedPos(id)); Save(); }
        public bool Theirs(string id, ThingAt at, Vector3 pos, float yaw, bool heWins)
        {
            if (!Known(id)) return true; var was = book.At(id); if (!book.Theirs(id, at, pos, yaw, heWins)) return false; if (was == book.At(id) && was != ThingAt.Lies) return true; back?.Touched(id); if (was == ThingAt.With) Ev.ThingChanged?.Invoke(id, "taken"); Save(); Show(id); return true;
        }
        public void Alone() { if (book.Alone()) { Save(); if (night && G.Layout != null) foreach (var i in G.Layout.Items.Values) Show(i.Id); } }
        bool Known(string id) { if (Def(id) != null) return true; if (id != null && G.Layout != null && G.Layout.Items.Count > 0) Debug.LogWarning($"Things: '{id}' is not in layout.json"); return false; }

        // ---- the objects
        static string ObjectId(string id) => "thing_" + id;
        Vector3? IThings.HookPos(string id) => Def(id) != null ? HookPos(id) : null;
        Vector3 HookPos(string id) { var a = book.Hook(id); if (a == null || G.Layout == null || !G.Layout.Has(a)) return Def(id).Pos; var k = G.Layout.Get(a); return k.Pos + k.Forward * .45f; }
        Vector3? NeedPos(string id) { var a = book.Need(id); return a != null && G.Layout != null && G.Layout.Has(a) ? G.Layout.Get(a).Pos + G.Layout.Get(a).Forward * .6f : null; }
        void Show(string id)
        {
            var at = book.At(id); bool here = night && at is ThingAt.Hook or ThingAt.Lies; if (!objects.TryGetValue(id, out var o) || !o)
            {
                if (!night || at is ThingAt.Gone or ThingAt.Other || G.World == null) return; var d = Def(id); o = G.World.SpawnProp(d.Type, at == ThingAt.Lies ? book.Lies(id) : HookPos(id), book.Yaw(id), ObjectId(id)); if (!o) return; objects[id] = o; if (OwnPrompt(d.Type) && !o.TryGetComponent<UsedInPlace>(out _)) o.AddComponent<UsedInPlace>();
            }
            if (here) o.transform.SetPositionAndRotation(at == ThingAt.Lies ? book.Lies(id) : HookPos(id), Quaternion.Euler(0f, at == ThingAt.Lies ? book.Yaw(id) : 0f, 0f)); if (at == ThingAt.With && G.Player != null && G.Player.Held == id) return; if (o.activeSelf != here) o.SetActive(here);
        }

        void OnThing(string id, string what) { if (what is "dropped" or "held" or "given" or "back") back?.Touched(id); if (what is "held" or "stowed" or "dropped" or "given") dirty = true; }
        void Update()
        {
            if (!night || back == null || G.Game == null || G.Game.InMenu || G.Game.Busy || G.Game.Paused) return; if (dirty) { dirty = false; Save(); }
            // what takes both hands does not go into the bag: after a load it is in his hands again
            if (hand && G.Player != null && !G.Player.Dead) { hand = false; foreach (var i in G.Layout.Items.Values) if (ThingBook.TwoHands(i.Type) && book.Has(i.Id) && G.Player.Held != i.Id) G.Player.Hold(i.Id); }
            // he puts things back. On two machines the host decides
            if ((look += Time.deltaTime) < .5f) return; float dt = look; look = 0f; if (!G.Authority || G.Player == null || !G.Player.Transform) return; var me = G.Player.Transform.position; var friend = G.Net != null && G.Net.Active ? G.Net.Partner : null;
            foreach (var i in G.Layout.Items.Values)
            {
                if (book.At(i.Id) != ThingAt.Lies) continue; Vector3 at = book.Lies(i.Id), to = back.Place(i.Id, at); if ((to - at).sqrMagnitude < .04f) continue; float away = Vector3.Distance(me, at); if (friend) away = Mathf.Min(away, Vector3.Distance(friend.position, at));
                if (away <= PutsBack.Away && !friend && CutOff(me, at)) away = float.MaxValue; // near, but behind a door that is locked by now: he would never get it back
                bool seen = G.Player.Sees(at, .1f) || G.Player.Sees(to, .1f) || friend && (G.Net.PartnerSees(at) || G.Net.PartnerSees(to)); if (!back.Tick(i.Id, away, seen, dt)) continue;
                if ((to - HookPos(i.Id)).sqrMagnitude < .01f) Place(i.Id); else { book.Lay(i.Id, to, 0f); Save(); Show(i.Id); Ev.ThingChanged?.Invoke(i.Id, "back"); }
            }
        }
    }

    /// <summary>On a thing whose prompt belongs to the place it is used at. The player module leaves such things alone.</summary>
    public sealed class UsedInPlace : MonoBehaviour, IInteractable { public string Id => name; public string Prompt => null; public float HoldSeconds => 0f; public bool Enabled => false; public Vector3 Focus => transform.position; public float Range => 0f; public void OnInteract() { } }
}
