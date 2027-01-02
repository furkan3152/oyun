using System;
using System.IO;
using System.Text;
namespace OneWatching
{
    /// <summary>Crash-safe text files: write to .tmp, flush to disk, keep the previous good file as .bak, then swap.</summary>
    public static class AtomicFile
    {
        public const string Tmp = ".tmp", Bak = ".bak", Bad = ".corrupt";
        static readonly UTF8Encoding utf8 = new(false);
        public static void Write(string path, string text)
        {
            var dir = Path.GetDirectoryName(path); if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            var bytes = utf8.GetBytes(text);
            using (var f = new FileStream(path + Tmp, FileMode.Create, FileAccess.Write, FileShare.None)) { f.Write(bytes, 0, bytes.Length); f.Flush(true); }
            if (File.Exists(path)) { File.Copy(path, path + Bak, true); File.Delete(path); }
            File.Move(path + Tmp, path);
        }
        /// <summary>Reads the file, then its backup. parse must throw or return null on bad data. A bad main file is kept as .corrupt for support.</summary>
        public static T Read<T>(string path, Func<string, T> parse, out bool recovered) where T : class
        {
            recovered = false; bool mainBad = false;
            if (File.Exists(path)) { var a = Try(path, parse); if (a != null) return a; mainBad = true; try { File.Copy(path, path + Bad, true); } catch (IOException) { } catch (UnauthorizedAccessException) { } }
            // a crash between Delete and Move leaves a complete .tmp and the older .bak: the newer one first
            foreach (var p in new[] { path + Tmp, path + Bak })
                if (File.Exists(p)) { var b = Try(p, parse); if (b != null) { recovered = true; return b; } }
            recovered = mainBad; return null;
        }
        static T Try<T>(string p, Func<string, T> parse) where T : class { try { return parse(File.ReadAllText(p, utf8)); } catch (Exception) { return null; } }
        public static void Delete(string path) { foreach (var p in new[] { path, path + Tmp, path + Bak }) if (File.Exists(p)) File.Delete(p); }
    }
}
