// When memory may be cleaned. Cleaning stops the game for a moment, so it is never done while somebody is after him: it is done before, or it waits. No engine calls.
using System;
namespace OneWatching
{
    /// <summary>Asks for memory to be given back at a moment nobody feels: while the picture is black or the game rests, or after some quiet seconds. When the memory gets short it does so ahead of time, as long as it is still quiet.</summary>
    public sealed class Sweep
    {
        /** quiet seconds before a sweep in the open game */ public const float Quiet = 4f; /** so long a wish waits for a black picture before a quiet moment has to do */ public const float Hope = 12f; /** not more often than this without a wish */ public const float Pause = 90f; /** a sweep asked for by the system comes at most this often */ public const float Urgent = 20f;
        /** free memory of the device in MB below which it is done ahead of time */ public const int Short = 520;
        float quiet, waits, since = 1e6f; bool wanted, urgent; /** something waits to be cleaned */ public bool Waiting => wanted;
        /// <param name="now">the system says that it is short of memory: the first quiet moment is good enough</param>
        public void Ask(bool now = false) { if (!wanted) waits = 0f; wanted = true; urgent |= now; }
        /// <param name="calm">nobody hunts or frightens him, and no scene runs</param> <param name="hidden">black picture, loading, pause or menu: nobody sees a frame that takes longer</param> <param name="free">free memory of the device in MB, 0 when nobody knows</param>
        /// <returns>true: clean now</returns>
        public bool Tick(float dt, bool calm, bool hidden, int free)
        {
            since += dt; quiet = calm || hidden ? quiet + dt : 0f; if (wanted) waits += dt; bool tight = free > 0 && free < Short; if (tight && since >= Pause) Ask(); if (!wanted) return false;
            if (since < (urgent ? Urgent : 5f)) return false; bool go = hidden || quiet >= Quiet && (urgent || tight || waits >= Hope); if (!go) return false; wanted = urgent = false; since = 0f; return true;
        }
    }

    /// <summary>What the system says about memory, read from its own small text files. Works on Android and Linux without a permission; anywhere else it is 0.</summary>
    public static class MemoryFacts
    {
        /// <summary>The number of a line like "MemAvailable:   123456 kB", in MB. 0 when it is not there.</summary>
        public static int Of(byte[] text, int length, string key)
        {
            for (int i = 0; i + key.Length < length; i++)
            {
                if (i > 0 && text[i - 1] != '\n') continue; int k = 0; while (k < key.Length && text[i + k] == key[k]) k++; if (k < key.Length || text[i + k] != ':') continue; long n = 0; for (int p = i + k + 1; p < length && text[p] != '\n'; p++) if (text[p] >= '0' && text[p] <= '9') n = n * 10 + text[p] - '0'; return (int)(n / 1024);
            }
            return 0;
        }
        static readonly byte[] room = new byte[8192]; static bool none;
        static int Read(string file, string key) { if (none) return 0; try { using var f = new System.IO.FileStream(file, System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.ReadWrite, 1); int n = 0, k; while (n < room.Length && (k = f.Read(room, n, room.Length - n)) > 0) n += k; return Of(room, n, key); } catch (Exception) { none = true; return 0; } }
        /** what the device has left, in MB */ public static int Free => Read("/proc/meminfo", "MemAvailable"); /** what the game has in the memory now, in MB */ public static int Used => Read("/proc/self/status", "VmRSS");
    }
}
