using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Chars
{
    /// <summary>What his hands do while he does something kind.</summary>
    public enum CareHands { /** a palm rests there */ Rest, /** both palms smooth over it */ Smooth, /** one hand turns it */ Turn, /** both hands bring something down and let go */ Lay, /** one hand draws it to the side */ Draw, /** both hands at his own mouth, needle and thread */ Mend, /** in the lap */ Lap, /** small strokes of a pen */ Write, /** one fingertip goes there and back */ Press, /** both hands on a pole, from side to side over the floor */ Mop }
    public enum CareBody { Stand, Lean, Crouch, Sit }

    /// <summary>One small kind thing. Times are shares of the whole, so a deed of two seconds and one of eight look alike.</summary>
    public sealed class CareDeed
    {
        public string Id; public CareHands Hands; public CareBody Body; /** how far he stands from it; how high it is when the point he was given lies on the floor */ public float Stand = .8f, Height = 1f; /** when it takes hold: the tap is shut, the lamp is out */ public float Takes = .6f; public (string name, float at, float volume)[] Sounds = Array.Empty<(string, float, float)>();
    }
    public static class Cares
    {
        static readonly Dictionary<string, CareDeed> all = new(StringComparer.OrdinalIgnoreCase);
        static void Add(string id, CareHands hands, CareBody body, float stand, float height, float takes, params (string, float, float)[] sounds) => all[id] = new CareDeed { Id = id, Hands = hands, Body = body, Stand = stand, Height = height, Takes = takes, Sounds = sounds };
        static Cares()
        {
            Add("tap", CareHands.Turn, CareBody.Lean, .75f, .95f, .55f, ("valve_squeak", .22f, .5f), ("drip", .72f, .5f)); Add("towel", CareHands.Smooth, CareBody.Lean, .75f, .9f, .8f, ("cloth_move", .12f, .6f), ("cloth_move", .42f, .5f), ("cloth_move", .74f, .4f));
            Add("sleeve", CareHands.Draw, CareBody.Crouch, .85f, .45f, .55f, ("cloth_move", .4f, .5f)); Add("tuck", CareHands.Smooth, CareBody.Crouch, .85f, .55f, .7f, ("cloth_move", .2f, .7f), ("cloth_move", .55f, .6f)); Add("bed", CareHands.Draw, CareBody.Lean, .85f, .6f, .6f, ("cloth_move", .25f, .8f), ("put_down", .82f, .4f));
            Add("curtain", CareHands.Draw, CareBody.Stand, .8f, 1.6f, .6f, ("curtain_soft", .3f, .8f)); Add("lamp", CareHands.Press, CareBody.Stand, .8f, 1.25f, .5f); Add("button", CareHands.Press, CareBody.Stand, .75f, 1.2f, .5f);
            Add("cone", CareHands.Lay, CareBody.Crouch, .8f, .35f, .7f, ("put_down", .7f, .7f)); Add("plate", CareHands.Lay, CareBody.Lean, .8f, .78f, .6f, ("plate_set", .6f, .8f)); Add("tool", CareHands.Lay, CareBody.Stand, .75f, 1.35f, .65f, ("put_down", .65f, .6f)); Add("put_back", CareHands.Lay, CareBody.Lean, .8f, .9f, .65f, ("put_down", .65f, .6f));
            Add("mend", CareHands.Mend, CareBody.Stand, .4f, 2f, .85f, ("peeky_hum", .1f, .7f), ("cloth_move", .3f, .25f), ("cloth_move", .5f, .25f), ("cloth_move", .7f, .25f)); Add("book", CareHands.Write, CareBody.Lean, .7f, 1.02f, .8f, ("pen_write", .15f, .7f), ("pen_write", .5f, .7f)); Add("sit", CareHands.Lap, CareBody.Sit, .1f, .5f, .1f, ("peeky_fur", .02f, .6f));
            Add("stack", CareHands.Lay, CareBody.Crouch, .9f, .5f, .8f, ("cloth_move", .35f, .7f), ("put_down", .8f, .8f)); Add("pat", CareHands.Rest, CareBody.Stand, .75f, 1.3f, .4f, ("peeky_fur", .35f, .5f), ("peeky_fur", .7f, .4f)); Add("show", CareHands.Smooth, CareBody.Stand, .9f, 1.45f, .7f, ("mannequin_turn", .3f, .6f), ("mannequin_hand", .7f, .5f));
            // the same needle, on a chair: he has all evening. And the floor, which is done last, when everybody has gone home
            Add("sew", CareHands.Mend, CareBody.Sit, .1f, .5f, .9f, ("peeky_fur", .02f, .5f), ("cloth_move", .14f, .25f), ("peeky_hum", .22f, .7f), ("cloth_move", .38f, .25f), ("cloth_move", .6f, .25f), ("cloth_move", .82f, .25f)); Add("mop", CareHands.Mop, CareBody.Stand, 1.05f, 0f, .5f, ("mop_wet", .04f, .5f), ("mop_wet", .28f, .45f), ("mop_wet", .52f, .5f), ("mop_wet", .76f, .4f));
            Add("wind", CareHands.Turn, CareBody.Lean, .75f, 1.05f, .8f, ("toy_wind", .2f, .7f), ("toy_wind", .6f, .6f)); Add("quiet", CareHands.Rest, CareBody.Lean, .8f, 1f, .5f, ("peeky_fur", .4f, .5f));
        }
        public static IEnumerable<string> Names => all.Keys; public static bool Has(string id) => id != null && all.ContainsKey(id);
        /// <summary>An unknown name is a quiet hand laid on something.</summary>
        public static CareDeed Of(string id) => id != null && all.TryGetValue(id, out var d) ? d : all["quiet"];
        public static string Opens(string family) => family switch { "curtain" or "booth" => "curtain_open", "locker" => "locker_open", "stall" => "stall_open", "ballpit" => "ballpit_move", "box" => "door_curtain", "deaf" => "fridge_open", _ => "cloth_move" };
        /// <summary>How he touches a hiding place from outside.</summary>
        public static string Sound(string family) => family switch { "curtain" => "curtain_soft", "booth" => "curtain_soft", "locker" => "panel_close", "box" => "knock_soft", "deaf" => "knock_soft", "stall" => "knock_soft", "ballpit" => "ballpit_move", "cover" => "peeky_tap", _ => "cloth_move" };
    }

    public enum CareStage { Off, Go, Do }
    [Flags] public enum CareCue { None = 0, Begins = 1, Takes = 2, Done = 4 }
    /// <summary>A round of small kind things, one after the other: he walks there, does it, goes on.</summary>
    public sealed class CareScript
    {
        struct Job { public CareDeed Deed; public Vector3 At; public float Seconds; }
        readonly Queue<Job> rest = new(); Job now; int sound; bool taken;
        public CareStage Stage { get; private set; } public CareDeed Deed => now.Deed; public Vector3 At => now.At; public float Time { get; private set; } public int Waiting => rest.Count; public float Share => Stage == CareStage.Do ? Mathf.Clamp01(Time / now.Seconds) : 0f;
        /// <summary>While he is still at it, the next one waits.</summary>
        public void Add(string deed, Vector3 at, float seconds) { rest.Enqueue(new Job { Deed = Cares.Of(deed), At = at, Seconds = Mathf.Max(.6f, seconds) }); if (Stage == CareStage.Off) Next(); }
        public void Stop() { rest.Clear(); Stage = CareStage.Off; }
        void Next() { if (rest.Count == 0) { Stage = CareStage.Off; return; } now = rest.Dequeue(); Stage = CareStage.Go; Time = 0; sound = 0; taken = false; }
        /// <summary>He stands there, or there is no way and he does it from where he is.</summary>
        public void Arrive() { if (Stage == CareStage.Go) { Stage = CareStage.Do; Time = 0; } }
        public CareCue Tick(float dt, bool there)
        {
            if (Stage == CareStage.Off || dt <= 0) return CareCue.None; if (Stage == CareStage.Go) { if (!there) return CareCue.None; Arrive(); return CareCue.Begins; }
            var c = CareCue.None; Time += dt; if (!taken && Share >= now.Deed.Takes) { taken = true; c |= CareCue.Takes; } if (Time >= now.Seconds) { if (!taken) { taken = true; c |= CareCue.Takes; } c |= CareCue.Done; }
            return c;
        }
        /// <summary>The next thing to be heard, if it is time for it. Ask until it says no.</summary>
        public bool Sound(out string name, out float volume) { name = null; volume = 0; if (Stage != CareStage.Do || sound >= now.Deed.Sounds.Length || Share < now.Deed.Sounds[sound].at) return false; name = now.Deed.Sounds[sound].name; volume = now.Deed.Sounds[sound].volume; sound++; return true; }
        /// <summary>After Done: on to the next. False when the round is over.</summary>
        public bool GoOn() { Next(); return Stage != CareStage.Off; }
    }
}
