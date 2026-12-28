// The night for two in under 400 bytes: everything a beat needs to be built at any of its steps, on a machine that was not there.
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
namespace OneWatching
{
    /// <summary>What he has finished on somebody. It stays for the rest of the night (16, 1.6).</summary>
    [Flags] public enum Marks : byte { None = 0, /** the band sits on the other wrist */ Band = 1, /** white gloves */ Gloves = 2, /** one yellow stitch at the corner of the mouth */ Stitch = 4 }

    public static class StateBytes
    {
        /// <summary>A name in two bytes, the same on every machine.</summary>
        public static ushort Hash16(string s) { uint h = Hash32(s); ushort v = (ushort)(h ^ h >> 16); return v == 0 ? (ushort)1 : v; }
        public static uint Hash32(string s) { uint h = 2166136261; foreach (char c in s ?? "") { h ^= c; h *= 16777619; } return h; }
        public static uint Hash32(byte[] b, int n) { uint h = 2166136261; for (int i = 0; i < n; i++) { h ^= b[i]; h *= 16777619; } return h; }
    }
    public sealed class StateWriter
    {
        readonly byte[] b; public int Length { get; private set; } public StateWriter(int max = CoopState.MaxBytes) { b = new byte[max]; }
        public void U8(byte v) { if (Length >= b.Length) throw new InvalidOperationException("the state of the night does not fit into " + b.Length + " bytes"); b[Length++] = v; }
        public void U16(ushort v) { U8((byte)v); U8((byte)(v >> 8)); } public void U32(uint v) { U16((ushort)v); U16((ushort)(v >> 16)); } public void I16(int v) => U16((ushort)(short)Mathf.Clamp(v, short.MinValue, short.MaxValue));
        /** short names of the building only, plain letters */ public void Str(string s) { s ??= ""; if (s.Length > 40) throw new InvalidOperationException("name too long for the state: " + s); U8((byte)s.Length); foreach (char c in s) U8(c < 128 ? (byte)c : (byte)'?'); }
        public byte[] ToArray() { var r = new byte[Length]; Array.Copy(b, r, Length); return r; } public uint Hash() => StateBytes.Hash32(b, Length);
    }
    /// <summary>Never throws, whatever the bytes are: Bad stays true from the first thing that is missing.</summary>
    public sealed class StateReader
    {
        readonly byte[] b; int at; public bool Bad { get; private set; } public int Left => b.Length - at; public StateReader(byte[] bytes) { b = bytes ?? Array.Empty<byte>(); }
        public byte U8() { if (at >= b.Length) { Bad = true; return 0; } return b[at++]; } public ushort U16() => (ushort)(U8() | U8() << 8); public uint U32() => U16() | (uint)U16() << 16; public int I16() => (short)U16();
        public string Str() { int n = U8(); if (n > 40 || n > Left) { Bad = true; return ""; } var s = new StringBuilder(n); for (int i = 0; i < n; i++) { char c = (char)U8(); if (c < 32 || c > 126) Bad = true; s.Append(c); } return Bad ? "" : s.ToString(); }
    }

    /// <summary>Where a thing of the night is: lying somewhere, or in somebody's hands.</summary>
    public struct ThingPlace : IEquatable<ThingPlace>
    {
        public Vector3 Pos; public float Yaw; /** 0 = Danny, 1 = Zoe, 2 = both, -1 = nobody */ public int By;
        public ThingPlace(Vector3 pos, float yaw = 0f, int by = -1) { Pos = pos; Yaw = yaw; By = by; }
        public bool Equals(ThingPlace o) => (Pos - o.Pos).sqrMagnitude < .0016f && Mathf.Abs(Mathf.DeltaAngle(Yaw, o.Yaw)) < 2f && By == o.By; public override bool Equals(object o) => o is ThingPlace t && Equals(t); public override int GetHashCode() => By;
    }

    /// <summary>The night for two. The host owns it, the guest has had a copy of it a second ago at most. Setup(step) of a beat may read this and nothing else, or a friend who comes back finds another room than the one he left.</summary>
    public sealed class CoopState
    {
        public const int MaxBytes = 400, Format = 1, MostThings = 10, MostNumbers = 40;
        /** which night this is: the same on both machines, new for every start */ public uint RunId; public string Beat = ""; public int Step; /** played so far, for the lobby */ public float Seconds;
        /** what he has finished on them; 0 = Danny, 1 = Zoe */ public readonly Marks[] Marked = new Marks[2]; /** whose palm the crank has opened */ public readonly bool[] Cut = new bool[2]; /** the last place they slept, sat or warmed up at */ public string Rest = ""; /** who sits in the chair: 0, 1 or -1 */ public int Sits = -1; /** he has put work back once; he does not do it twice */ public bool UndoUsed; /** help that was refused in this night */ public int Refusals; /** times each has been caught, and who was last and how often in a row */ public readonly int[] Caught = new int[2]; public int LastCaught = -1, InARow;
        /** the running job, or null */ public PairJob Job; byte[] jobBytes; readonly SortedDictionary<ushort, (string name, ThingPlace at)> things = new(); readonly SortedDictionary<ushort, (string name, short v)> numbers = new();

        static ushort Key<T>(SortedDictionary<ushort, (string name, T v)> d, string name) { ushort k = StateBytes.Hash16(name); if (d.TryGetValue(k, out var o) && o.name != null && o.name != name) throw new InvalidOperationException($"'{name}' and '{o.name}' cannot be told apart in the state of the night: rename one of them"); return k; }
        /// <summary>Drum, crank, pin, straps, mattress: where it is now. Null when it has never been placed.</summary>
        public ThingPlace? Thing(string id) => things.TryGetValue(StateBytes.Hash16(id), out var t) ? t.at : null;
        public void Put(string id, ThingPlace at) { var k = Key(things, id); if (!things.ContainsKey(k) && things.Count >= MostThings) throw new InvalidOperationException("too many things in the state of the night: " + id); things[k] = (id, at); } public void Forget(string id) => things.Remove(StateBytes.Hash16(id));
        /// <summary>Everything else a beat has to remember: a ladder that is down, a strip that was printed, turns of the dial. Names begin with the beat ("co1.06_turns"), or with nothing when the whole night reads them ("ladder_exit").</summary>
        public int Num(string id, int fallback = 0) => numbers.TryGetValue(StateBytes.Hash16(id), out var n) ? n.v : fallback;
        public bool Is(string id) => Num(id) != 0; /** for the log of the automatic player */ public string Facts() { var b = new System.Text.StringBuilder(); foreach (var n in numbers.Values) if (n.v != 0 && n.name != null) b.Append(' ').Append(n.name).Append('=').Append(n.v); return b.ToString(); }
        public void Set(string id, int value) { var k = Key(numbers, id); if (value == 0) { numbers.Remove(k); return; } if (!numbers.ContainsKey(k) && numbers.Count >= MostNumbers) throw new InvalidOperationException("too many numbers in the state of the night: " + id); numbers[k] = (id, (short)Mathf.Clamp(value, short.MinValue, short.MaxValue)); }

        /// <summary>A new beat: its job is over, and what a catch may still put back is counted anew.</summary>
        public void Enter(string beat, int step = 0) { if (Beat == beat && Step == step) return; if (Beat != beat) { if (Job != null) Refusals = Mathf.Max(Refusals, Job.Refusals); Job = null; jobBytes = null; } Beat = beat; Step = step; }
        /// <summary>The job of this step: as it was left when it is the one of the state, else a new one.</summary>
        public PairJob Begin(PairJob fresh)
        {
            if (Job != null) { Refusals = Mathf.Max(Refusals, Job.Refusals); if (Job.Id == fresh.Id) return Job; } if (jobBytes != null) { var r = new StateReader(jobBytes); jobBytes = null; fresh.Read(r); } return Job = fresh;
        }

        public byte[] ToBytes(bool clocks = true) => Write(clocks).ToArray();
        /// <summary>The same number on both machines when both would build the same room. Clocks that run on by themselves are left out.</summary>
        public uint Hash() => Write(false).Hash();
        StateWriter Write(bool clocks)
        {
            var w = new StateWriter(); w.U8(Format); w.U32(RunId); w.Str(Beat); w.U8((byte)Mathf.Clamp(Step, 0, 255)); w.U16(clocks ? (ushort)Mathf.Clamp(Seconds, 0, 65535) : (ushort)0);
            w.U8((byte)((int)Marked[0] | (int)Marked[1] << 3 | (UndoUsed ? 64 : 0))); w.U8((byte)((Cut[0] ? 1 : 0) | (Cut[1] ? 2 : 0) | (Sits + 1) << 2 | (LastCaught + 1) << 4)); w.U8((byte)Mathf.Clamp(InARow, 0, 255)); w.U8((byte)Mathf.Clamp(Mathf.Max(Refusals, Job?.Refusals ?? 0), 0, 255)); w.U8((byte)Mathf.Clamp(Caught[0], 0, 255)); w.U8((byte)Mathf.Clamp(Caught[1], 0, 255)); w.Str(Rest);
            w.U8((byte)things.Count); foreach (var (k, t) in things) { w.U16(k); w.I16(Mathf.RoundToInt(t.at.Pos.x * 50f)); w.I16(Mathf.RoundToInt(t.at.Pos.y * 50f)); w.I16(Mathf.RoundToInt(t.at.Pos.z * 50f)); w.U8((byte)Mathf.RoundToInt(Mathf.Repeat(t.at.Yaw, 360f) / 360f * 255f)); w.U8((byte)(t.at.By + 1)); }
            w.U8((byte)numbers.Count); foreach (var (k, n) in numbers) { w.U16(k); w.I16(n.v); }
            if (Job != null) { w.U8(1); Job.Write(w, clocks); } else if (jobBytes != null && clocks) { w.U8(1); foreach (var b in jobBytes) w.U8(b); } else if (jobBytes != null) { w.U8(1); Bare(jobBytes, w); } else w.U8(0); return w;
        }
        // the bytes of a job nobody has built yet, without what runs on by itself: as PairJob.Write does it
        static void Bare(byte[] j, StateWriter w) { int work = j[2] | j[3] << 8; work = work / 1000 * 1000; for (int i = 0; i < j.Length; i++) w.U8(i == 2 ? (byte)work : i == 3 ? (byte)(work >> 8) : i is >= 8 and <= 15 ? (byte)0 : j[i]); }

        /// <summary>From the other machine or from a file. Null when anything in it cannot be: a damaged state is no state.</summary>
        public static CoopState FromBytes(byte[] bytes)
        {
            if (bytes == null || bytes.Length > MaxBytes) return null; var r = new StateReader(bytes); if (r.U8() != Format) return null; var s = new CoopState { RunId = r.U32(), Beat = r.Str(), Step = r.U8(), Seconds = r.U16() };
            int m = r.U8(), c = r.U8(); s.Marked[0] = (Marks)(m & 7); s.Marked[1] = (Marks)(m >> 3 & 7); s.UndoUsed = (m & 64) != 0; s.Cut[0] = (c & 1) != 0; s.Cut[1] = (c & 2) != 0; s.Sits = (c >> 2 & 3) - 1; s.LastCaught = (c >> 4 & 3) - 1; s.InARow = r.U8(); s.Refusals = r.U8(); s.Caught[0] = r.U8(); s.Caught[1] = r.U8(); s.Rest = r.Str(); if (s.Sits > 1 || s.LastCaught > 1) return null;
            int n = r.U8(); if (n > MostThings) return null; for (int i = 0; i < n; i++) { ushort k = r.U16(); var p = new Vector3(r.I16() / 50f, r.I16() / 50f, r.I16() / 50f); float yaw = r.U8() / 255f * 360f; int by = r.U8() - 1; if (by > 2) return null; s.things[k] = (null, new ThingPlace(p, yaw, by)); }
            n = r.U8(); if (n > MostNumbers) return null; for (int i = 0; i < n; i++) { ushort k = r.U16(); s.numbers[k] = (null, (short)r.I16()); }
            int job = r.U8(); if (job > 1) return null; if (job == 1) { s.jobBytes = new byte[PairJob.Bytes]; for (int i = 0; i < PairJob.Bytes; i++) s.jobBytes[i] = r.U8(); } return r.Bad || r.Left > 0 ? null : s;
        }
        /// <summary>The other machine knows better: everything of it is taken over, in place, because beats hold on to this object and to its job. The job itself gets new numbers and stays the same one. True when it did.</summary>
        public bool Take(CoopState o)
        {
            RunId = o.RunId; bool same = Beat == o.Beat; Beat = o.Beat; Step = o.Step; Seconds = o.Seconds; for (int i = 0; i < 2; i++) { Marked[i] = o.Marked[i]; Cut[i] = o.Cut[i]; Caught[i] = o.Caught[i]; } Rest = o.Rest; Sits = o.Sits; UndoUsed = o.UndoUsed; Refusals = o.Refusals; LastCaught = o.LastCaught; InARow = o.InARow;
            Copy(things, o.things); Copy(numbers, o.numbers); if (!same) Job = null; var b = o.jobBytes ?? (o.Job != null ? Bytes(o.Job) : null); if (Job != null && b != null && Job.Read(new StateReader(b))) { jobBytes = null; return true; } if (b != null) jobBytes = b; return false;
        }
        static byte[] Bytes(PairJob j) { var w = new StateWriter(PairJob.Bytes); j.Write(w); return w.ToArray(); }
        // names are not sent: those this machine has learned from its own beats are kept, so that two names that collide are still noticed
        static void Copy<T>(SortedDictionary<ushort, (string name, T v)> to, SortedDictionary<ushort, (string name, T v)> from) { var names = new Dictionary<ushort, string>(); foreach (var (k, x) in to) names[k] = x.name; to.Clear(); foreach (var (k, x) in from) to[k] = (x.name ?? (names.TryGetValue(k, out var n) ? n : null), x.v); }
        /// <summary>Later beat or later step. The clock does not count: two who both play on would never agree.</summary>
        public static bool Further(CoopState a, CoopState b) { int c = string.CompareOrdinal(Beats.Short(a.Beat), Beats.Short(b.Beat)); return c > 0 || c == 0 && a.Step > b.Step; }
        /// <summary>Which of two states of one night is further? Later beat, later step, longer played. The lobby proposes it, and whoever is alone at the time keeps playing on it.</summary>
        public static int Compare(CoopState a, CoopState b) { if (a == null || b == null) return a == null ? b == null ? 0 : -1 : 1; int c = string.CompareOrdinal(Beats.Short(a.Beat), Beats.Short(b.Beat)); if (c == 0) c = a.Step.CompareTo(b.Step); return c != 0 ? Math.Sign(c) : Math.Sign(Mathf.FloorToInt(a.Seconds) - Mathf.FloorToInt(b.Seconds)); }
    }
}
