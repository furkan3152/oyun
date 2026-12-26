using System;
using System.Collections.Generic;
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
}
