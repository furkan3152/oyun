// The live stream: the number, the chat, and the rule that keeps Mom's two voices apart.
using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    /// <summary>The number in the corner. It climbs unevenly, the way real counters do, always lands on the target and never moves at 0 or 1.</summary>
    public sealed class LiveCount
    {
        readonly System.Random rng; float from, target, t, duration, wobbleIn = 4f, jitter; public int Shown { get; private set; } public int Target => (int)target; public bool Moving => t < duration;
        public LiveCount(int seed = 1) { rng = new System.Random(seed); }
        public void Snap(int n) { from = target = n; t = duration = 0; Shown = n; jitter = 0; }
        public void To(int n, float seconds) { from = Shown; target = n; t = 0; duration = Mathf.Max(0.01f, seconds); }
        /// <returns>true when the shown number changed</returns>
        public bool Tick(float dt)
        {
            int before = Shown;
            if (Moving)
            {
                t += dt; float k = Mathf.Clamp01(t / duration);
                // grows like people telling each other: slow, then all at once. Falling is a fast exponential drop.
                float e = target >= from ? k * k * (3f - 2f * k) : 1f - (1f - k) * (1f - k) * (1f - k);
                float span = target - from; if (k < 1f && Mathf.Abs(span) > 12f) jitter = Mathf.Lerp(jitter, (float)(rng.NextDouble() - 0.35) * 0.05f * span, dt * 3f); else jitter = 0;
                Shown = k >= 1f ? (int)target : Mathf.Clamp(Mathf.RoundToInt(from + span * e + jitter), (int)Mathf.Min(from, target), (int)Mathf.Max(from, target));
            }
            else if (target > 20f && (wobbleIn -= dt) <= 0f)
            {
                wobbleIn = 2.5f + (float)rng.NextDouble() * 5f; int amp = Mathf.Max(1, Mathf.RoundToInt(target * 0.012f)); Shown = (int)target + rng.Next(-amp, amp + 1);
            }
            return Shown != before;
        }
    }

    /// <summary>user_4471829 never types within 60 s of Mom's voice, in either direction. Times are game seconds.</summary>
    public sealed class MomClock
    {
        public const float Gap = 60f; public float LastVoice { get; private set; } = -9999f; public float LastChat { get; private set; } = -9999f; /** he knows who it is, since the roof: nothing has to be kept apart any more */ public bool Known;
        public void Voice(float now) => LastVoice = Mathf.Max(LastVoice, now); public void Chat(float now) => LastChat = Mathf.Max(LastChat, now);
        public float UntilChat(float now) => Known ? 0f : Mathf.Max(0f, LastVoice + Gap - now); public float UntilVoice(float now) => Known ? 0f : Mathf.Max(0f, LastChat + Gap - now);
        public void Reset() { LastVoice = LastChat = -9999f; Known = false; }
    }

    /// <summary>Ambient chat. Picks from a pool without repeating, keeps one person from talking to themselves, and speaks faster when more people watch.</summary>
    public sealed class ChatFeed
    {
        public struct Entry { public string Id, User; }
        readonly List<Entry> pool = new(); readonly Queue<string> recent = new(); readonly System.Random rng; float next = 2f; string lastUser;
        public float Rate = 1f; public bool On; public int PoolSize => pool.Count;
        public ChatFeed(int seed = 1) { rng = new System.Random(seed); }
        public void Use(IEnumerable<Entry> lines) { pool.Clear(); pool.AddRange(lines); recent.Clear(); }
        /// <summary>Messages per minute for a number of viewers. One viewer is silent on their own.</summary>
        public static float PerMinute(int viewers) => viewers < 2 ? 0f : Mathf.Min(48f, 2.2f + 5.2f * Mathf.Log10(viewers));
        /// <returns>line id to post, or null</returns>
        public string Tick(float dt, int viewers)
        {
            float pm = PerMinute(viewers) * Rate; if (!On || pm <= 0f || pool.Count == 0) return null;
            if ((next -= dt) > 0f) return null;
            // people type in bursts: many short gaps, some long ones
            next = Mathf.Clamp(-Mathf.Log(1f - (float)rng.NextDouble() * 0.98f) * 60f / pm, 0.5f, 240f / pm);
            for (int tries = 0; tries < 12; tries++)
            {
                var e = pool[rng.Next(pool.Count)]; if (recent.Contains(e.Id) || (e.User == lastUser && tries < 8)) continue;
                recent.Enqueue(e.Id); while (recent.Count > Mathf.Max(1, pool.Count * 2 / 3)) recent.Dequeue(); lastUser = e.User; return e.Id;
            }
            return null;
        }
    }

    /// <summary>Short remarks with a cooldown per pool and a shuffled order, so a line does not come back until all others were used.</summary>
    public sealed class BarkBook
    {
        sealed class Bag { public readonly List<string> Left = new(); public float ReadyAt = -1f; public string Last; }
        readonly Dictionary<string, Bag> bags = new(); readonly System.Random rng; public BarkBook(int seed = 1) { rng = new System.Random(seed); }
        public bool Ready(string pool, float now) => !bags.TryGetValue(pool, out var b) || now >= b.ReadyAt;
        public string Pick(string pool, IReadOnlyList<string> ids, float now, float cooldown)
        {
            if (ids == null || ids.Count == 0 || !Ready(pool, now)) return null;
            if (!bags.TryGetValue(pool, out var b)) bags[pool] = b = new Bag();
            if (b.Left.Count == 0) b.Left.AddRange(ids);
            int i = rng.Next(b.Left.Count); if (b.Left[i] == b.Last && b.Left.Count > 1) i = (i + 1) % b.Left.Count;
            string id = b.Left[i]; b.Left.RemoveAt(i); b.Last = id; b.ReadyAt = now + cooldown; return id;
        }
    }
}
