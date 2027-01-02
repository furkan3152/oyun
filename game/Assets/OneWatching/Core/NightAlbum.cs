using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
namespace OneWatching
{
    /// <summary>
    /// The pictures this night has taken of him (10-player-mind, 7). At most one of a scene, forty of a night. The files lie beside the save, named after the scene, without a word about the computer in them;
    /// which of them belong to the night is a flag, so a picture of something that has not happened after all is gone with the checkpoint. "Wipe My Memory" deletes the folder.
    /// </summary>
    public static class NightAlbum
    {
        public const string Flag = "stills"; public const int Most = 40, Width = 512, Height = 288;
        /// <summary>Why there is a picture. What says more about him takes the place of what says less.</summary>
        public static readonly string[] Reasons = { "room", "run", "clip", "care", "hide", "death" };
        public readonly struct Still { public readonly string Beat, Why; public Still(string beat, string why) { Beat = beat; Why = why; } }
        static int Rank(string why) => Array.IndexOf(Reasons, why);

        public static List<Still> Read(string flag)
        {
            var l = new List<Still>(); if (string.IsNullOrEmpty(flag)) return l; foreach (var part in flag.Split(';')) { int i = part.IndexOf('='); if (i > 0 && Safe(part.Substring(0, i)) && Rank(part.Substring(i + 1)) >= 0 && l.Count < Most) l.Add(new Still(part.Substring(0, i), part.Substring(i + 1))); }
            return l;
        }
        /// <summary>Whether another picture of this scene is wanted.</summary>
        public static bool Wants(string flag, string beat, string why)
        {
            string s = Beats.Short(beat); if (!Safe(s) || Rank(why) < 0) return false; var l = Read(flag); int i = l.FindIndex(x => x.Beat == s); return i < 0 ? l.Count < Most : Rank(why) > Rank(l[i].Why);
        }
        public static string With(string flag, string beat, string why)
        {
            if (!Wants(flag, beat, why)) return flag ?? ""; var l = Read(flag); string s = Beats.Short(beat); int i = l.FindIndex(x => x.Beat == s); if (i >= 0) l[i] = new Still(s, why); else l.Add(new Still(s, why)); return string.Join(";", l.Select(x => x.Beat + "=" + x.Why));
        }
        /// <summary>Those of one kind first, then the newest; and what has been picked hangs in the order in which it happened.</summary>
        public static List<Still> Pick(string flag, int n, string first)
        {
            var l = Read(flag); return Enumerable.Range(0, l.Count).OrderBy(i => l[i].Why == first ? 0 : 1).ThenByDescending(i => i).Take(Mathf.Max(0, n)).OrderBy(i => i).Select(i => l[i]).ToList();
        }
        /// <summary>The last picture of a saved night, or of one chapter of it. How somebody died is not for the menu.</summary>
        public static string Last(SaveData d, int chapter = -1)
        {
            if (d == null) return null; var l = Read((string)d.Flags[Flag]); for (int i = l.Count - 1; i >= 0; i--) if (l[i].Why != "death" && (chapter < 0 || Beats.Chapter(l[i].Beat) == chapter)) return l[i].Beat; return null;
        }

        // a name out of a save becomes the name of a file: letters, digits and the dot between them, nothing else
        static bool Safe(string s) { if (string.IsNullOrEmpty(s) || s.Length > 12 || s[0] == '.') return false; for (int i = 0; i < s.Length; i++) { char ch = s[i]; if (!(ch is >= 'a' and <= 'z' or >= '0' and <= '9') && !(ch == '.' && s[i - 1] != '.')) return false; } return true; }
        public static string FileOf(string beat) => Safe(beat) ? Path.Combine(GameState.NightFolder, beat + ".jpg") : null;
        /// <summary>Null when there is none, or when it cannot be read. Whoever asks for it destroys it.</summary>
        public static Texture2D Load(string beat)
        {
            string f = FileOf(beat); if (f == null) return null; Texture2D t = null;
            try { if (!File.Exists(f)) return null; t = new Texture2D(2, 2, TextureFormat.RGB24, false) { name = "still " + beat, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave }; if (t.LoadImage(File.ReadAllBytes(f), true) && t.width == Width) return t; } catch (Exception x) when (x is IOException or UnauthorizedAccessException) { }
            if (t) UnityEngine.Object.Destroy(t); return null;
        }
        /// <summary>A new night begins with an empty folder.</summary>
        public static void Clear() { try { if (Directory.Exists(GameState.NightFolder)) foreach (var f in Directory.GetFiles(GameState.NightFolder, "*.jpg")) File.Delete(f); } catch (Exception x) when (x is IOException or UnauthorizedAccessException) { Debug.LogWarning("Old pictures of the night could not be deleted: " + x.GetType().Name); } }
        public static void Write(string beat, byte[] jpg)
        {
            string f = FileOf(beat); if (f == null || jpg == null || jpg.Length == 0) return; try { Directory.CreateDirectory(GameState.NightFolder); File.WriteAllBytes(f, jpg); } catch (Exception x) when (x is IOException or UnauthorizedAccessException) { Debug.LogWarning("A picture of the night could not be saved: " + x.GetType().Name); }
        }
    }
}
