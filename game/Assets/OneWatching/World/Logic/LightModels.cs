using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.World
{
    /// <summary>One lighter version of a thing, as Art/Props/catalog.json describes it. Its file is called like the thing with an ending; it has the same parts at the same places.</summary>
    public readonly struct LightModel
    {
        /** the file in Art/Props/Models */ public readonly string File; public readonly int Triangles; /** how far, in metres, its surface lies from that of the full model: 95 of 100 points are closer. Of a far version never less than what keeps it from being taken where its missing pictures would show */ public readonly float Off;
        public LightModel(string file, int triangles, float off) { File = file; Triangles = triangles; Off = off; }
    }
    /// <summary>Which version of a thing a machine draws.
    /// near: on phones and on the weakest level of the computer it stands in place of the full model, also right in front of him. far: some 400 triangles whose colours are in their points, all in the one material mat_far. shade: at most 320 triangles that nobody sees, only their shadow.
    /// The two stronger levels of the computer always draw the full model and its own shadow; a far version they take only where no difference can be seen, which is hardly ever.</summary>
    public sealed class LightModels
    {
        public const string Near = "_near", Far = "_far", Shade = "_shade"; /** the one material of everything far away */ public const string FarLook = "mat_far";
        /** lines of the picture an outline may move before a far version is taken: on a small screen, and where nobody shall see it */ const float LinesPhone = 5f, LinesPc = 2f;
        /** a far version is never taken closer than this, however well it fits: its pictures are gone, only their colours are left */ const float LeastPhone = 7f, LeastPc = 16f;
        readonly Dictionary<string, LightModel> all = new();
        public int Count => all.Count;
        public void Add(string type, string ending, int triangles, float off) => all[type + ending] = new LightModel(type + ending, triangles, off);
        public bool Find(string type, string ending, out LightModel m) => all.TryGetValue((type ?? "") + ending, out m);
        static readonly string[] faces = { "peeky", "doll", "mannequin", "plush", "angel", "statue", "puppet", "mascot", "mask", "head", "bust", "sheeted", "figure", "portrait", "horse", "costume", "porcelain" };
        /// <summary>A thing with a face or the shape of somebody. Far away it keeps every eye and finger: its outline moves a quarter as far as that of a shelf.</summary>
        public static bool Face(string type) { if (type != null) foreach (var f in faces) if (type.Contains(f)) return true; return false; }
        /// <summary>Does this level draw the near version instead of the full model?</summary>
        public static bool Lighter(TierSpec t) => t.Phone || t.Tier == Tier.PcLow;
        /// <summary>The file that is drawn beside him: the near version where the level wants one and there is one, otherwise the thing itself.</summary>
        public string Beside(string type, TierSpec t) => type != null && Lighter(t) && Find(type, Near, out var m) ? m.File : type;
        /// <summary>From how many metres on the far version is taken; infinite: never. Two lines of a picture of 1080 are Off * m11 * 270 metres away.</summary>
        /// <param name="m11">of the projection of the camera: 2.3 for a view of 47 degrees</param>
        public float FarFrom(string type, TierSpec t, float m11)
        {
            return Find(type, Far, out var m) ? FarFrom(m.Off, t, m11) : float.PositiveInfinity;
        }
        /// <summary>The same for things that change together: off is that of the worst of them.</summary>
        public static float FarFrom(float off, TierSpec t, float m11)
        {
            bool light = Lighter(t); return Mathf.Max(light ? LeastPhone : LeastPc, off * Mathf.Abs(m11) * 540f / (light ? LinesPhone : LinesPc) * (light ? Mathf.Max(t.Sight, .6f) : 1f));
        }
        /// <summary>From how many metres on something may lie this far off in a mesh that keeps its pictures: there is no nearest distance.</summary>
        public static float From(float off, TierSpec t, float m11) { bool light = Lighter(t); return off * Mathf.Abs(m11) * 540f / (light ? LinesPhone : LinesPc) * (light ? Mathf.Max(t.Sight, .6f) : 1f); }
        /// <summary>The stand-in for the shadow, or null: then the thing throws its own, as it always does where there is strength enough.</summary>
        public string ShadowOf(string type, TierSpec t) => Find(type, Shade, out var m) && Lighter(t) ? m.File : null;
    }
}
