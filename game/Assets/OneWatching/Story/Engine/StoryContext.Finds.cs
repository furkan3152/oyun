using System;
using UnityEngine;
namespace OneWatching
{
    // Hidden Peeky dolls. They survive death, line up on Danny's shelf, and together play the jingle.
    public sealed partial class StoryContext
    {
        public int DollMask => Get("dolls", 0); public bool HasDoll(int n) => (DollMask >> (n - 1) & 1) != 0;
        /// <summary>Called by the runner for every scene: puts out the dolls that can be found by now.</summary>
        internal void PutOutDolls(BeatOrder order)
        {
            foreach (var d in StoryTables.Dolls)
            {
                if (d.Won || HasDoll(d.N)) continue; string from = order.Resolve(d.From); if (from == null || order.IsBefore(S.Beat.Id, from)) continue;
                int n = d.N; string prop = "doll_" + n.ToString("00"); var a = At(d.Anchor); var placed = G.World?.Prop(prop); var go = placed ? placed : Spawn("peeky_doll", a.Pos + Vector3.up * 0.95f + a.Forward * 0.5f, a.Yaw + 180f, prop, keep: true); if (!go) continue;
                var p = go.transform.position; Spot(prop, p + Vector3.up * 0.1f, "story_ui_take_doll", s => { G.World?.Despawn(prop); TakeDoll(n, p); }, 0f, 1.9f);
            }
        }
        /// <summary>One more note of the jingle; the twelfth completes it.</summary>
        public void TakeDoll(int n, Vector3 at)
        {
            if (HasDoll(n)) return; int mask = DollMask | 1 << (n - 1); Keep("dolls", mask); int have = StoryTables.DollCount(mask); G.Game?.SetMeta("dolls", (G.Game?.Meta("dolls", 0) ?? 0) | mask);
            Sfx("doll_note_" + have.ToString("00"), at); if (have == 12) Timeline((1.4f, () => Sfx("doll_jingle_full", at)));
        }
    }
}
