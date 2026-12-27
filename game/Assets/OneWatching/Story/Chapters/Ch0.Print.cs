using System;
using UnityEngine;
namespace OneWatching
{
    /// <summary>Small print of the world: a plaque, a tag on a chain, a sticker. Nobody asks him to read it and there is no key for it. Whoever stands before it and looks at it for a moment has read it.</summary>
    static class Prints
    {
        const float Every = 0.25f, Dwell = 0.6f;
        /// <param name="prints">line id, where it is, from how far it can be read. Each is shown once per scene. Asked four times a second, so it may run for minutes</param>
        public static void Put(StoryContext c, params (string id, Vector3 at, float range)[] prints) => Put(c, null, prints);
        /// <param name="read">told the index when one has been read</param>
        public static void Put(StoryContext c, Action<int> read, params (string id, Vector3 at, float range)[] prints) => c.Beside(async b =>
        {
            var seen = new float[prints.Length]; int left = prints.Length;
            while (left > 0)
            {
                await b.Wait(Every); var p = G.Player; if (p == null || p.Dead || (G.UI != null && G.UI.PhoneOpen)) continue; bool third = p.View != ViewMode.First;
                for (int i = 0; i < prints.Length; i++)
                {
                    if (seen[i] < 0f) continue; var (id, at, range) = prints[i]; bool on = b.Near(new Vector3(at.x, b.Me.y, at.z), range) && Mathf.Abs(at.y - b.Me.y) < 3.2f && p.GazeAngle(at) < (third ? 24f : 13f);
                    seen[i] = on ? seen[i] + Every : 0f; if (seen[i] < Dwell) continue;
                    seen[i] = -1f; left--; G.UI?.Toast(StoryContext.T(id), 4.5f); read?.Invoke(i); break;
                }
            }
        });
    }

    /// <summary>Lamps of lighting.json that change inside a beat (the "change" of the beat there). The lighting owns them: asked by name, and where it does not hand one out nothing happens here and none is invented.</summary>
    static class PlanLamps
    {
        /// <param name="k">share of what the plan gives the lamp, 0 to 1</param>
        public static void Set(string ids, float k) { if (ids.IndexOf(' ') < 0) One(ids, k); else foreach (var id in ids.Split(' ', StringSplitOptions.RemoveEmptyEntries)) One(id, k); }
        static void One(string id, float k) { if (G.World?.Lamp(id) is not { } l) return; l.On = k > 0.01f; l.Intensity = k; }
        public static void Sink(StoryContext c, string id, float from, float to, float seconds) => c.Beside(async b =>
        {
            var l = G.World?.Lamp(id); if (l == null) return; b.OnLeave(() => { l.Intensity = 1f; l.On = true; });
            for (float t = 0f; t < seconds; t += b.Dt) { l.Intensity = Mathf.Lerp(from, to, t / seconds); await b.Frame(); } l.Intensity = to; l.On = to > 0.01f;
        });
    }
}
