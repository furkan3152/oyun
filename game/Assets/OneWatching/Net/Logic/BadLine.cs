// A bad line for tests on one machine: "-lag 80 -jitter 20 -loss 3". Without these words nothing goes through here.
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Coop
{
    /// <summary>Holds back what one machine sends. Half of the lag lies on each of the two ways, so that "-lag 80" on both sides is a round trip of 80 ms.</summary>
    public sealed class BadLine
    {
        readonly struct Late { public readonly double At; public readonly byte[] Data; public readonly bool Sure; public Late(double at, byte[] d, bool sure) { At = at; Data = d; Sure = sure; } }
        readonly List<Late> wait = new(); readonly float lag, jitter, loss; Rng rng; double sureAt; public bool On => lag > 0f || jitter > 0f || loss > 0f; public int Waiting => wait.Count; public int Lost { get; private set; }
        /// <param name="lagMs">of the round trip</param><param name="loss">share of the packets that get lost, 0 to 1</param>
        public BadLine(float lagMs, float jitterMs, float loss, int seed) { lag = Mathf.Clamp(lagMs, 0f, 2000f) / 1000f; jitter = Mathf.Clamp(jitterMs, 0f, 1000f) / 1000f; this.loss = Mathf.Clamp(loss, 0f, .9f); rng = Rng.For(seed, null, "line"); }
        /// <summary>What must arrive arrives later when it gets lost, and never before what was sent earlier. The rest is simply gone.</summary>
        public void Send(double now, byte[] data, bool sure)
        {
            double at = now + lag * .5f + jitter * rng.Value; if (rng.Value < loss) { Lost++; if (!sure) return; do at += Mathf.Max(.05f, lag * 1.5f); while (rng.Value < loss); }
            if (sure) sureAt = at = System.Math.Max(at, sureAt); int i = wait.Count; while (i > 0 && wait[i - 1].At > at) i--; wait.Insert(i, new Late(at, data, sure));
        }
        public bool Next(double now, out byte[] data, out bool sure) { data = null; sure = false; if (wait.Count == 0 || wait[0].At > now) return false; data = wait[0].Data; sure = wait[0].Sure; wait.RemoveAt(0); return true; } public void Clear() { wait.Clear(); sureAt = 0; }
    }
}
