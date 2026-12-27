using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;
namespace OneWatching
{
    /// <summary>He puts things back. A thing left lying about is on its hook again once the player has been away long enough, and never further from where it is needed than it lay.</summary>
    public sealed class PutsBack
    {
        public const float Away = 25f, Seconds = 90f;
        sealed class Rec { public Vector3 Hook; public Vector3? Need; public float Gone; }
        readonly Dictionary<string, Rec> all = new(StringComparer.Ordinal); readonly Func<Vector3, Vector3, float> way;
        /// <param name="distance">How far it is on foot. Null: as the crow flies.</param>
        public PutsBack(Func<Vector3, Vector3, float> distance = null) => way = distance ?? Vector3.Distance;
        Rec Of(string id) { if (!all.TryGetValue(id, out var r)) all[id] = r = new Rec(); return r; }
        public void Hook(string id, Vector3 at) => Of(id).Hook = at;
        /// <summary>Where it will be used next (the generator door for the diesel). Null: nowhere for now.</summary>
        public void Need(string id, Vector3? at) => Of(id).Need = at;
        /// <summary>Where it stands when he has put it back.</summary>
        public Vector3 Place(string id, Vector3 lies) { var r = Of(id); return r.Need is Vector3 n && way(r.Hook, n) > way(lies, n) + .5f ? n : r.Hook; }
        /// <summary>For a thing nobody holds. playerAway: metres from the player to the thing. seen: the player sees the thing or the place it goes to. True when it is time: move it to Place.</summary>
        public bool Tick(string id, float playerAway, bool seen, float dt)
        {
            var r = Of(id); r.Gone = playerAway > Away ? r.Gone + dt : 0f; if (r.Gone < Seconds || seen) return false; r.Gone = 0f; return true;
        }
        /// <summary>It was picked up.</summary>
        public void Touched(string id) => Of(id).Gone = 0f;
    }

    public enum ThingAt { /** where layout.json has it, or on the anchor that became its hook */ Hook, /** put down somewhere */ Lies, /** in the hand or in the bag */ With, /** used up, or taken away */ Gone, /** the other player has it */ Other }
    /// <summary>Where every thing of the night is. One entry of the run flags: after a death all of it is where it was at the checkpoint.</summary>
    [JsonObject(MemberSerialization.OptIn)]
    public sealed class ThingBook
    {
        [JsonObject(MemberSerialization.Fields)] sealed class Rec { public ThingAt At; public float X, Y, Z, Yaw; public string Hook, Need; }
        [JsonProperty] readonly Dictionary<string, Rec> all = new(StringComparer.Ordinal); Rec Of(string id) => all.TryGetValue(id, out var r) ? r : all[id] = new Rec(); Rec Look(string id) => id != null && all.TryGetValue(id, out var r) ? r : null;
        /// <summary>Things that take both hands: no light, no phone, no running.</summary>
        public static bool TwoHands(string type) => type == "fuel_can";
        public ThingAt At(string id) => Look(id)?.At ?? ThingAt.Hook; public bool Has(string id) => At(id) == ThingAt.With; public string Hook(string id) => Look(id)?.Hook; public string Need(string id) => Look(id)?.Need;
        public Vector3 Lies(string id) => Look(id) is { } r ? new Vector3(r.X, r.Y, r.Z) : Vector3.zero; public float Yaw(string id) => Look(id)?.Yaw ?? 0f;
        /// <summary>False when he had it already.</summary>
        public bool Give(string id) => Move(id, ThingAt.With); public bool Take(string id) => Move(id, ThingAt.Gone); public bool Back(string id) => Move(id, ThingAt.Hook);
        bool Move(string id, ThingAt to) { if (At(id) == to) return false; Of(id).At = to; return true; }
        public void Lay(string id, Vector3 p, float yaw) { var r = Of(id); r.At = ThingAt.Lies; (r.X, r.Y, r.Z, r.Yaw) = (p.x, p.y, p.z, yaw); }
        /// <summary>He has left: what he carried hangs in its place again. True when there was something.</summary>
        public bool Alone() { bool any = false; foreach (var r in all.Values) if (r.At == ThingAt.Other) { r.At = ThingAt.Hook; any = true; } return any; }
        /// <summary>What the other machine says about it. False: it does not hold here, and he should be told how it is.</summary>
        public bool Theirs(string id, ThingAt at, Vector3 p, float yaw, bool heWins)
        {
            if (at == ThingAt.Other) return Has(id); if (at == ThingAt.With) { if (Has(id) && !heWins) return false; Move(id, ThingAt.Other); return true; }
            if (Has(id) && !heWins) return false; if (at == ThingAt.Lies) Lay(id, p, yaw); else Move(id, at); return true;
        }
        public void HookAt(string id, string anchor) => Of(id).Hook = anchor; public void NeedAt(string id, string anchor) => Of(id).Need = anchor;
    }
}
