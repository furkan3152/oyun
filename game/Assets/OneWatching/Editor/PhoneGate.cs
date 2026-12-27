using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEngine;
namespace OneWatching.EditorTools
{
    /// <summary>Written into every Android package: a small page in front of the game that says in words when a phone cannot run it, and the line that keeps phones without Vulkan away in a store. A package installed by hand is not held back by that line, so the page asks again.
    /// The page starts the game at once when all is well. It also remembers that it did: when the game never reached its first picture, the next start says so instead of showing the same black screen again. MachineService wipes the note with the first picture.</summary>
    public sealed class PhoneGate : IPostGenerateGradleAndroidProject
    {
        public int callbackOrder => 50;
        /// <param name="path">the folder of the unityLibrary module</param>
        public void OnPostGenerateGradleAndroidProject(string path)
        {
            string main = Path.Combine(path, "src", "main"), manifest = Path.Combine(main, "AndroidManifest.xml"); if (!File.Exists(manifest)) throw new BuildFailedException("the generated project has no " + manifest);
            string done = GateText.Manifest(File.ReadAllText(manifest)); File.WriteAllText(manifest, done, new UTF8Encoding(false)); var parts = GateText.Package.Split('.'); string folder = parts.Aggregate(Path.Combine(main, "java"), Path.Combine); Directory.CreateDirectory(folder); File.WriteAllText(Path.Combine(folder, GateText.Name + ".java"), GateText.Java, new UTF8Encoding(false)); Debug.Log("Phone gate: written in front of " + GateText.Game(done));
        }
    }

    /// <summary>The text of it, without the engine.</summary>
    public static class GateText
    {
        public const string Package = "com.onewatching.gate", Name = "Gate"; /** Vulkan 1.0.3 as Android writes it: major 1, minor 0, patch 3. 1.0 and 1.1 both pass */ public const string Vulkan = "0x400003"; const string Feature = "android.hardware.vulkan.version", Launcher = "android.intent.category.LAUNCHER", Key = "com.onewatching.gate.game";
        static readonly XNamespace a = "http://schemas.android.com/apk/res/android";
        static bool Starts(XElement e) => e.Elements("intent-filter").Any(f => f.Elements("category").Any(c => (string)c.Attribute(a + "name") == Launcher));
        /// <summary>The activity the page hands over to.</summary>
        public static string Game(string manifest) => (string)XDocument.Parse(manifest).Descendants("meta-data").FirstOrDefault(m => (string)m.Attribute(a + "name") == Key)?.Attribute(a + "value");
        /// <summary>The finished manifest. Can be repeated.</summary>
        public static string Manifest(string xml)
        {
            var d = XDocument.Parse(xml); var root = d.Root; var app = root?.Element("application") ?? throw new BuildFailedException("the manifest has no application"); root.Elements("uses-feature").Where(f => (string)f.Attribute(a + "name") == Feature).Remove();
            root.Add(new XElement("uses-feature", new XAttribute(a + "name", Feature), new XAttribute(a + "version", Vulkan), new XAttribute(a + "required", "true"))); string own = Package + "." + Name; if (app.Elements("activity").Any(e => (string)e.Attribute(a + "name") == own)) return d.ToString();
            var game = app.Elements("activity").Where(Starts).ToList(); if (game.Count != 1) throw new BuildFailedException($"{game.Count} activities of the manifest start the game, one is needed"); var start = game[0].Elements("intent-filter").Where(f => f.Elements("category").Any(c => (string)c.Attribute(a + "name") == Launcher)).ToList(); start.Remove(); if (!game[0].Elements("intent-filter").Any()) game[0].SetAttributeValue(a + "exported", "false");
            app.Add(new XElement("activity", new XAttribute(a + "name", own), new XAttribute(a + "exported", "true"), new XAttribute(a + "excludeFromRecents", "false"), new XAttribute(a + "screenOrientation", "userLandscape"), new XAttribute(a + "configChanges", "orientation|screenSize|smallestScreenSize|screenLayout|density|keyboard|keyboardHidden|navigation|uiMode"), new XAttribute(a + "theme", "@android:style/Theme.DeviceDefault.NoActionBar"), start, new XElement("meta-data", new XAttribute(a + "name", Key), new XAttribute(a + "value", (string)game[0].Attribute(a + "name"))))); return d.ToString();
        }
        public const string Java = @"package " + Package + @";

import android.app.Activity;
import android.app.ActivityManager;
import android.app.AlertDialog;
import android.content.ComponentName;
import android.content.Intent;
import android.content.SharedPreferences;
import android.content.pm.ActivityInfo;
import android.content.pm.PackageManager;
import android.os.Bundle;

/** Says in words when this phone cannot run the game, and otherwise starts it. */
public class Gate extends Activity {
    static final int VULKAN = " + Vulkan + @";

    @Override protected void onCreate(Bundle state) {
        super.onCreate(state);
        // the game is there already, only its page was asked for again
        if (!isTaskRoot() && Intent.ACTION_MAIN.equals(getIntent().getAction())) { finish(); return; }
        if (!getPackageManager().hasSystemFeature(PackageManager.FEATURE_VULKAN_HARDWARE_VERSION, VULKAN)) {
            say(""This phone cannot run 1 WATCHING"", ""The game draws its pictures with Vulkan, and the graphics unit or the system of this phone does not have it. A newer system version can help; otherwise it needs another phone."", false);
            return;
        }
        SharedPreferences notes = getSharedPreferences(""gate"", MODE_PRIVATE);
        if (notes.getBoolean(""waiting"", false)) {
            notes.edit().putBoolean(""waiting"", false).commit();
            ActivityManager.MemoryInfo m = new ActivityManager.MemoryInfo();
            ((ActivityManager) getSystemService(ACTIVITY_SERVICE)).getMemoryInfo(m);
            String why = m.totalMem / 1048576L < 3400L ? ""This phone has less than the 4 GB of memory the game needs. Closing other apps first can help."" : ""Closing other apps or starting the phone again can help. If it happens every time, the graphics driver of this phone cannot run the game."";
            say(""The last start did not reach the first picture"", why, true);
            return;
        }
        go();
    }

    void say(String title, String text, boolean again) {
        AlertDialog.Builder b = new AlertDialog.Builder(this).setTitle(title).setMessage(text).setCancelable(false);
        b.setNegativeButton(""Close"", (d, w) -> finishAndRemoveTask());
        if (again) b.setPositiveButton(""Start"", (d, w) -> go());
        b.show();
    }

    void go() {
        try {
            ActivityInfo me = getPackageManager().getActivityInfo(getComponentName(), PackageManager.GET_META_DATA);
            Intent game = new Intent(Intent.ACTION_MAIN).setComponent(new ComponentName(this, me.metaData.getString(""" + Key + @""")));
            if (getIntent().getExtras() != null) game.putExtras(getIntent().getExtras());
            getSharedPreferences(""gate"", MODE_PRIVATE).edit().putBoolean(""waiting"", true).commit();
            startActivity(game);
            finish();
            overridePendingTransition(0, 0);
        } catch (Exception x) {
            getSharedPreferences(""gate"", MODE_PRIVATE).edit().putBoolean(""waiting"", false).commit();
            say(""1 WATCHING could not be started"", String.valueOf(x.getMessage()), false);
        }
    }
}
";
    }
}
