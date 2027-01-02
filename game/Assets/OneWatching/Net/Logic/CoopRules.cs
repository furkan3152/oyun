using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Coop
{

    public enum FollowAction { None, Start }
    /// <summary>Guest side: both machines run the same chapter script. The host's beat wins when they drift apart.</summary>
    public sealed class StoryFollow
    {
        public const float Grace = 6f; string hostBeat; float wait; bool check, restarted; int pardon;
        public void Reset() { hostBeat = null; check = restarted = false; wait = 0; pardon = 0; }
        /// <summary>Both players died: each machine reloads by itself, so the host's restart is expected.</summary>
        public void ExpectRestart() => pardon = 1;
        public void HostBeat(string beat, IReadOnlyList<string> order, string localBeat, bool atOnce = false)
        {
            int now = IndexOf(order, beat), was = IndexOf(order, hostBeat); restarted = false;
            if (hostBeat != null && now <= was) { if (pardon > 0) pardon--; else restarted = true; } // the host went back or started over
            hostBeat = beat; check = true; int local = IndexOf(order, localBeat);
            wait = restarted || atOnce ? 0 : local < 0 ? 0 : now - local > 1 ? 1f : Grace; // already two beats behind: do not make the host wait
        }
        public FollowAction Tick(float dt, string localBeat, bool localBusy)
        {
            if (!check) return FollowAction.None;
            if (!restarted && localBeat == hostBeat) { check = false; return FollowAction.None; }
            if (localBusy && !restarted) return FollowAction.None; // death screen or loading
            wait -= dt; if (wait > 0) return FollowAction.None; check = restarted = false; return FollowAction.Start;
        }
        public string Beat => hostBeat;
        static int IndexOf(IReadOnlyList<string> l, string s) { if (l != null && s != null) for (int i = 0; i < l.Count; i++) if (l[i] == s) return i; return -1; }
    }

    /// <summary>Two answers that stay secret until both are in.</summary>
    public sealed class SecretVault
    {
        sealed class Box { public readonly int[] Opt = { -1, -1 }; public bool Open; }
        readonly Dictionary<string, Box> boxes = new();
        public void Clear() => boxes.Clear();
        /// <summary>The first answer counts. True when this one completed the pair.</summary>
        public bool Lock(string id, CoopRole r, int option)
        { if (option < 0) return false; if (!boxes.TryGetValue(id, out var b)) boxes[id] = b = new Box(); if (b.Open || b.Opt[(int)r] >= 0) return false; b.Opt[(int)r] = option; return b.Open = b.Opt[1 - (int)r] >= 0; }
        public bool Read(string id, out int danny, out int zoe) { danny = zoe = -1; if (!boxes.TryGetValue(id, out var b) || !b.Open) return false; danny = b.Opt[0]; zoe = b.Opt[1]; return true; }
        public void Forget(string id) => boxes.Remove(id);
    }

    /// <summary>Both players reached a named point.</summary>
    public sealed class MeetBook
    {
        readonly Dictionary<string, int> at = new(); public void Clear() => at.Clear();
        public bool Arrive(string point, CoopRole r) { at.TryGetValue(point, out int m); if (m == 3) return false; m |= 1 << (int)r; at[point] = m; return m == 3; }
        public void Leave(string point, CoopRole r) { if (at.TryGetValue(point, out int m) && m != 3) at[point] = m & ~(1 << (int)r); }
        public void MarkBoth(string point) => at[point] = 3;
        public bool Both(string point) => at.TryGetValue(point, out int m) && m == 3;
        public void Forget(string point) => at.Remove(point);
    }

    /// <summary>What only one of you knows. Everything comes from one shared seed, so nothing secret travels over the network.</summary>
    public static class Trust
    {
        public struct Rng { ulong s; public Rng(uint seed) { s = seed * 0x9E3779B97F4A7C15ul + 0x632BE59BD9B4E019ul; } public uint Next() { ulong z = s += 0x9E3779B97F4A7C15ul; z = (z ^ z >> 30) * 0xBF58476D1CE4E5B9ul; z = (z ^ z >> 27) * 0x94D049BB133111EBul; return (uint)((z ^ z >> 31) >> 32); } public int Range(int n) => n <= 0 ? 0 : (int)((ulong)Next() * (ulong)n >> 32); public float Unit() => Next() / 4294967296f; }
        public static int Seed(int run, string topic) => (int)(Handshake.Fnv(topic, 2166136261u ^ (uint)run * 2654435761u) & 0x7FFFFFFF);
        /// <summary>Each clue belongs to exactly one player, split as evenly as possible.</summary>
        public static bool[] Clues(int seed, int count, CoopRole role)
        {
            var r = new Rng((uint)seed); var order = new int[count]; for (int i = 0; i < count; i++) order[i] = i;
            for (int i = count - 1; i > 0; i--) { int j = r.Range(i + 1); (order[i], order[j]) = (order[j], order[i]); }
            int danny = count / 2 + (int)(r.Next() & 1) * (count & 1); var mine = new bool[count];
            for (int i = 0; i < count; i++) mine[order[i]] = i < danny == (role == CoopRole.Danny); return mine;
        }
        public static int OddIndex(int seed, int count) { var r = new Rng((uint)seed ^ 0xA5A5F00Du); return r.Range(count); }
        /// <summary>The same row of figures for both, except one.</summary>
        public static int[] Figures(int seed, int count, int variants, CoopRole role)
        {
            var r = new Rng((uint)seed); var v = new int[count]; for (int i = 0; i < count; i++) v[i] = r.Range(variants);
            if (count > 0 && variants > 1 && role == CoopRole.Zoe) { int o = OddIndex(seed, count); v[o] = (v[o] + 1 + r.Range(variants - 1)) % variants; }
            return v;
        }
    }

}
