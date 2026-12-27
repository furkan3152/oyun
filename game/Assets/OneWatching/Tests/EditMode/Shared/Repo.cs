using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>What lies beside the Unity project: docs and tools. The project is often tested as a copy somewhere else; then OW_REPO names the repository, or docs, tools and game (links are enough) lie in a folder above the copy.</summary>
    static class Repo
    {
        /// <summary>The folder that holds docs, tools and game, or null.</summary>
        public static string Root
        {
            get
            {
                var places = new List<string>(); if (Environment.GetEnvironmentVariable("OW_REPO") is { Length: > 0 } named) places.Add(named); for (var d = new DirectoryInfo(Application.dataPath).Parent?.Parent; d != null; d = d.Parent) places.Add(d.FullName);
                foreach (var p in places) if (File.Exists(Path.Combine(p, "docs", "tech", "story-authoring.md")) && Directory.Exists(Path.Combine(p, "tools")) && Directory.Exists(Path.Combine(p, "game", "Assets"))) return p; return null;
            }
        }
        /// <summary>The path of a file of the repository. A project without its repository (only the game was handed on) cannot be held against it.</summary>
        public static string Need(string path) { if (Root == null) Assert.Ignore("no repository beside the project; name it in OW_REPO"); string p = Path.Combine(Root, path); Assert.IsTrue(File.Exists(p), p); return p; }
        /// <summary>Runs a script of the repository. Without Python on this machine the test is left out, a script that fails is a failure.</summary>
        public static void Python(string script, params string[] args)
        {
            string file = Need(script); var start = new ProcessStartInfo("python3") { UseShellExecute = false, RedirectStandardError = true, RedirectStandardOutput = true, WorkingDirectory = Root }; start.ArgumentList.Add(file); foreach (var a in args) start.ArgumentList.Add(a);
            Process p = null; try { p = Process.Start(start); } catch (System.ComponentModel.Win32Exception) { Assert.Ignore("no python3 on this machine"); }
            using (p) { var errors = p.StandardError.ReadToEndAsync(); p.StandardOutput.ReadToEnd(); Assert.IsTrue(p.WaitForExit(60000), script + " does not come to an end"); Assert.AreEqual(0, p.ExitCode, errors.Result); }
        }
    }
}
