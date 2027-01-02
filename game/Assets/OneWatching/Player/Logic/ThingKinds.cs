using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.PlayerLogic
{
    /// <summary>How a thing is held. Low: hangs between both hands. Read: held up in front of the face.</summary>
    public enum Grip { One, Low, Read }

    /// <summary>What a thing of the night is like in the hand, by its type in layout.json. An unknown type is something small.</summary>
    public sealed class ThingKind
    {
        public string Type; public Grip Grip; /** no light, no phone, no running */ public bool TwoHands; /** goes into the backpack */ public bool Bag = true; /** goes on the back, never into the hand */ public bool Worn; public bool Throwable;
        /** loudness where it lands, and of putting it down */ public float Impact = .4f, Down = .08f; public string TakeSound = "item_pick", DownSound = "put_down", HitSound = "prop_drop";
        /** loudness of every running step while he has it on him */ public float Rattle; public string RattleSound; /** throwing it throws one of many: the rest stays in the hand */ public int Pieces;
        /** metres between two drops while it is carried */ public float Leaks; /** it is a lamp: wide and warm */ public bool Lamp; /** seconds until it goes into the bag by itself: one looks at it, and then one wants the hand back. 0: it stays */ public float Glance; /** how it sits in one hand; what nobody thought of stands on his palm */ public Seat Seat = Seat.Palm;
        static readonly Dictionary<string, ThingKind> all = Build();
        public static ThingKind Of(string type) => type != null && all.TryGetValue(type, out var k) ? k : small; static readonly ThingKind small = new() { Type = "small", Throwable = true };
        public static IEnumerable<ThingKind> All => all.Values; public static bool Known(string type) => type != null && all.ContainsKey(type);
        static Dictionary<string, ThingKind> Build()
        {
            var d = new Dictionary<string, ThingKind>(StringComparer.Ordinal); void Add(ThingKind k) => d[k.Type] = k;
            Add(new() { Type = "backpack", Bag = false, Worn = true, TakeSound = "backpack", DownSound = "bag_drop", HitSound = "bag_drop", Down = .14f });
            Add(new() { Type = "winding_handle", Seat = new() { Grab = new(-.099f, .018f, .07f), Thumb = Vector3.back, Tips = Vector3.right }, Throwable = true, Impact = .75f, Down = .2f, HitSound = "handle_drop" });
            Add(new() { Type = "flashlight", Lamp = true, Impact = .5f });
            Add(new() { Type = "walkie", Seat = new() { With = Grasp.Thick, Grab = new(0f, .07f, 0f) }, Throwable = true, Impact = .45f });
            Add(new() { Type = "walt_map", Seat = Seat.Flat, Grip = Grip.Read, TakeSound = "paper_slide", DownSound = "paper_slide", Down = .02f }); Add(new() { Type = "note_4", Seat = Seat.Flat, Grip = Grip.Read, TakeSound = "paper_slide", DownSound = "paper_slide", Down = .02f }); Add(new() { Type = "clipboard", Seat = Seat.Flat, Grip = Grip.Read, TakeSound = "paper_slide", Down = .06f }); Add(new() { Type = "appointment_book", Seat = Seat.Flat, Grip = Grip.Read, TakeSound = "paper_slide", Down = .06f });
            Add(new() { Type = "echo_doll", Throwable = true, Impact = .35f });
            Add(new() { Type = "windup_mouse", Seat = new() { With = Grasp.Thick, Grab = new(0f, .022f, 0f), Thumb = Vector3.forward, Tips = Vector3.up }, Throwable = true, Impact = .4f });
            Add(new() { Type = "fuse_card", Seat = Seat.Flat }); Add(new() { Type = "fuse", Seat = new() { With = Grasp.Thick, Grab = new(0f, .028f, 0f), Thumb = Vector3.right, Tips = Vector3.up }, Throwable = true, Impact = .3f });
            Add(new() { Type = "coin_tin", Throwable = true, Impact = .55f, Down = .16f, TakeSound = "coins_rattle", DownSound = "coins_rattle", HitSound = "coin_land", Rattle = .75f, RattleSound = "coins_rattle", Pieces = 11 });
            Add(new() { Type = "chalk", Seat = Seat.Flat, Throwable = true, Impact = .2f });
            Add(new() { Type = "porcelain_hand", Seat = new() { With = Grasp.Thick, Grab = new(0f, .03f, -.06f), Thumb = Vector3.forward, Tips = Vector3.up }, Throwable = true, Impact = .8f, Down = .12f, HitSound = "porcelain_drop" });
            // it takes both hands: that is the whole price of it
            Add(new() { Type = "fuel_can", Grip = Grip.Low, TwoHands = true, Bag = false, Impact = .7f, Down = .3f, TakeSound = "fuel_can_lift", DownSound = "fuel_can_down", HitSound = "fuel_can_down", Leaks = .9f });
            // put on, and forgotten
            Add(new() { Type = "gauze", Bag = false, Worn = true, TakeSound = "cloth_move" });
            Add(new() { Type = "repair_kit" }); Add(new() { Type = "car_key", Seat = Seat.Flat, Throwable = true, Impact = .3f, TakeSound = "keys_jingle", HitSound = "keys_jingle" }); Add(new() { Type = "crackers", Seat = new() { With = Grasp.Rod, Grab = new(0f, .018f, 0f), Thumb = Vector3.right, Tips = Vector3.up }, Throwable = true, Impact = .15f });
            foreach (var k in d.Values) if (k.Bag && k.Grip == Grip.Read) k.Glance = 7f; d["fuse_card"].Glance = 4f; return d;
        }
    }

    /// <summary>The one small bag. No list and no picture of a list: one key goes from hand to bag to hand, always in the order in which he found the things.</summary>
    public static class Bag
    {
        /// <summary>What the hand takes next. null: the hand is empty after this.</summary>
        /// <param name="has">everything that fits into the bag and is his, in a fixed order</param>
        public static string Next(string held, IReadOnlyList<string> has)
        {
            if (has == null || has.Count == 0) return null; if (held == null) return has[0]; for (int i = 0; i < has.Count; i++) if (has[i] == held) return i + 1 < has.Count ? has[i + 1] : null; return null;
        }
    }

    /// <summary>What his mother packed: one full charge, once, whenever he likes. Holding the light key plugs it in.</summary>
    public sealed class PowerBank
    {
        public const float Hold = .9f, OnlyBelow = .85f, Offer = .12f; float held; bool fired;
        /// <returns>true in the moment it is plugged in</returns>
        public bool Tick(bool key, bool has, bool used, float level, float dt) { if (!key) { held = 0f; fired = false; return false; } held += dt; if (fired || held < Hold || !has || used || level > OnlyBelow) return false; return fired = true; }
        /// <summary>Said once, when it begins to matter.</summary>
        public static bool Offers(bool has, bool used, float level) => has && !used && level <= Offer;
    }

    /// <summary>Drops of fuel behind somebody who carries the can: one every so many metres, never twice at the same spot. The oldest dries first.</summary>
    public sealed class TrailModel
    {
        public const int Most = 160; public readonly List<Vector3> Drops = new(); Vector3 last; bool any;
        public bool Tick(Vector3 feet, float every, bool ground) { if (!ground || every <= 0f || any && (feet - last).sqrMagnitude < every * every) return false; last = feet; any = true; foreach (var d in Drops) if ((d - feet).sqrMagnitude < .2f) return false; if (Drops.Count >= Most) Drops.RemoveAt(0); Drops.Add(feet); return true; }
        public void Clear() { Drops.Clear(); any = false; }
    }

    /// <summary>Where a thrown coin comes down, without a body for it.</summary>
    public static class Toss
    {
        public const float Speed = 9.5f, Lift = .32f;
        /// <param name="hit">from, to: the point where something is in the way, or null</param><returns>where it lands and after how long</returns>
        public static (Vector3 at, float seconds) Fly(Vector3 from, Vector3 dir, Func<Vector3, Vector3, Vector3?> hit)
        {
            Vector3 v = (dir.normalized + Vector3.up * Lift).normalized * Speed, p = from; const float dt = .04f; float t = 0f; bool once = false;
            while (t < 4f)
            {
                Vector3 q = p + v * dt; v.y -= 9.81f * dt; t += dt; if (!(hit(p, q) is Vector3 h)) { p = q; continue; } if (once) return (h, t);
                // one bounce: off a floor it goes on, off a wall it comes back
                once = true; bool floor = v.y < 0f && v.y * v.y > (v.x * v.x + v.z * v.z) * .5f; float k = floor ? .35f : -.2f; p = h - v.normalized * .03f; v = new Vector3(v.x * k, floor ? -v.y * .3f : v.y * .3f, v.z * k);
            }
            return (p, t);
        }
    }

    /// <summary>The plinth. Two uses are free. From the third on somebody has dusted it before he comes.</summary>
    public static class PoseUses { public const int Free = 2; public static bool Dusted(int usesBefore) => usesBefore >= Free; }
}
