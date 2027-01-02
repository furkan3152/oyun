using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using OneWatching.EditorTools;
using UnityEditor;
using UnityEngine;
namespace OneWatching.Tests
{
    public class ImportNameTests
    {
        [TestCase("Assets/Art/Textures/brick_a.jpg", TextureKind.Color)] [TestCase("Assets/Art/Textures/brick_n.jpg", TextureKind.Normal)] [TestCase("Assets/Art/Textures/brick_m.png", TextureKind.Data)] [TestCase("Assets/Art/Props/Textures/T_denim_MS.png", TextureKind.Data)] [TestCase("Assets/Art/Props/Textures/T_props_detail.png", TextureKind.Data)] [TestCase("Assets/Art/Props/Textures/T_poster_danny.jpg", TextureKind.Color)]
        [TestCase("Assets/Art/Chars/Humans/Danny/T_Danny_Head_MOS.png", TextureKind.Data)] [TestCase("Assets/Art/Chars/Humans/Danny/T_Danny_Head_BC.png", TextureKind.Color)] [TestCase("Assets/Art/Chars/Monsters/Peeky/peeky_fur_1996_normal.png", TextureKind.Normal)] [TestCase("Assets/Art/Lightmaps/concourse_g_main.png", TextureKind.Lightmap)] [TestCase("Assets/Art/UI/menu_window.png", TextureKind.UI)] [TestCase("Assets/Art/Textures/cookie_flashlight.png", TextureKind.Cookie)]
        public void Textures(string path, TextureKind k) => Assert.AreEqual(k, ArtNames.Texture(path));
        [TestCase("HumanRig|walk", "walk")] [TestCase("walk", "walk")] [TestCase("a|b|c", "c")] public void Clip(string take, string name) => Assert.AreEqual(name, ArtNames.Clip(take));
        /// <summary>The clips that tools/blender makes today.</summary>
        [TestCase("idle_casual walk run_panic talk_camera_1 clap_loop sit_idle eat ride_scooter hide_curl push_door_locked grabbed_struggle hold_hand_walk stand_still_smile", true, true)] [TestCase("jump_joy peek open_door trip_fall get_up die_collapse turn_head_slow", true, false)] [TestCase("idle_sway walk_heavy run_chase dance_1996 hold_hand_walk stand_statue", false, true)] [TestCase("idle_peek stoop_door inspect_face grab kill_lunge wave cover_eyes_peekaboo sit_down collapse_sleep clap_once knock_glass", false, false)]
        public void LoopGuess(string clips, bool human, bool loop) { foreach (var c in clips.Split(' ')) Assert.AreEqual(loop, ArtNames.GuessLoop(c, human), c); }
        [Test] public void LoopsFromManifests() { var l = ArtNames.Loops(new[] { "{\"clips\":{\"HumanRig|peek\":{\"loop\":false},\"hug\":true}}", "{\"clips\":[{\"name\":\"rock\",\"loop\":true},{\"name\":\"x\"}]}", "broken", "[1]" }); Assert.AreEqual(3, l.Count); Assert.IsFalse(l["peek"]); Assert.IsTrue(l["hug"] && l["rock"]); }
        [Test] public void HumanBones() { var m = CharacterSetup.Map(new[] { "Root", "Hips", "LeftUpperArm", "LeftIndexProximal", "PropL" }, new[] { "Hips", "Chest", "LeftUpperArm", "Left Index Proximal" }); CollectionAssert.AreEqual(new[] { "Hips", "LeftUpperArm", "LeftIndexProximal" }, m.Select(b => b.boneName)); Assert.AreEqual("Left Index Proximal", m[2].humanName); }
        [Test] public void MaterialTextures()
        {
            var files = new[] { "d/peeky_fur_albedo.png", "d/peeky_fur_normal.png", "d/peeky_fur_mask.png", "d/peeky_fur_1996_albedo.png", "d/T_Body_BC.png" }; Assert.AreEqual(("d/peeky_fur_albedo.png", "d/peeky_fur_normal.png", "d/peeky_fur_mask.png"), CharacterSetup.Textures("mat_peeky_fur", null, files)); Assert.AreEqual("d/peeky_fur_1996_albedo.png", CharacterSetup.Textures("mat_peeky_fur_1996", null, files).color);
            Assert.AreEqual("d/T_Body_BC.png", CharacterSetup.Textures("Body", null, files).color); Assert.IsNull(CharacterSetup.Textures("glass", null, files).color); var j = Newtonsoft.Json.Linq.JObject.Parse("{\"materials\":{\"skin\":{\"BC\":\"a.png\",\"MOS\":\"c.png\"}}}"); Assert.AreEqual(("a.png", (string)null, "c.png"), CharacterSetup.Textures("skin", j, files));
        }
    }
    public class CatalogTests
    {
        [TestCase("Assets/Art/Chars/Monsters/Mannequins/Contestant_1.fbx", true)] [TestCase("Assets/Art/Chars/Monsters/Peeky/Peeky.fbx", false)] [TestCase("Assets/Art/Chars/Humans/Danny/Danny.fbx", true)] [TestCase("Assets/Art/Props/Models/bench.fbx", true)] public void OnlyWhatIsTakenApartStaysReadable(string path, bool read) => Assert.AreEqual(read, ArtNames.Read(path));
        [TestCase("Assets/Art/Env/generator.fbx", true)] [TestCase("Assets/Art/Env/atrium.FBX", true)] [TestCase("Assets/Art/Props/generator.fbx", false)] [TestCase("Assets/Art/Env/atrium_main.png", false)] public void ARoomIsNoThing(string path, bool room) => Assert.AreEqual(room, CatalogBuilder.IsRoom(path));
        /// <summary>The engine and the room it stands in share a name: each of them is asked for by its own. Two things of one name would hide each other.</summary>
        [Test] public void NoThingHidesARoom()
        {
            string[] Ids(string folder) => Directory.GetFiles(Path.Combine(ArtNames.Art, folder), "*.fbx", SearchOption.AllDirectories).Select(Path.GetFileNameWithoutExtension).ToArray(); var rooms = Ids("Env"); var things = Ids("Props"); CollectionAssert.AllItemsAreUnique(rooms.Select(r => r.ToLowerInvariant())); CollectionAssert.AllItemsAreUnique(things.Select(t => t.ToLowerInvariant())); var both = rooms.Intersect(things, StringComparer.OrdinalIgnoreCase).ToList(); CollectionAssert.Contains(both, "generator", "the one case there is; without it this test proves nothing");
            foreach (var id in both) { var thing = AssetCatalog.Get<GameObject>(id); var room = AssetCatalog.Get<GameObject>(AssetCatalog.RoomPrefix + id); Assert.IsNotNull(thing, id); Assert.IsNotNull(room, id); Assert.AreNotSame(thing, room, id); StringAssert.Contains("/Props/", AssetDatabase.GetAssetPath(thing)); StringAssert.Contains("/Env/", AssetDatabase.GetAssetPath(room)); }
        }
    }
    public class SetupTests
    {
        [Test] public void CollisionMatrix() { bool T(int a, int b) { Assert.AreEqual(ProjectSetup.Touch(a, b), ProjectSetup.Touch(b, a)); return ProjectSetup.Touch(a, b); } Assert.IsTrue(T(8, 9) && T(9, 13) && T(12, 12) && T(0, 9)); for (int i = 0; i < 17; i++) { Assert.IsFalse(T(14, i), "SightBlock"); Assert.IsFalse(T(16, i), "FirstPerson"); } Assert.IsFalse(T(8, 8) || T(10, 10) || T(13, 13)); }
        [Test] public void LayersMatchTheArchitecture() => CollectionAssert.AreEqual(new[] { "World", "Player", "Enemy", "Interactable", "Prop", "Trigger", "SightBlock", "CameraHolder", "FirstPerson", "OtherEyes" }, ProjectSetup.Layers);
        [Test] public void BuildPaths() { Assert.AreEqual(Path.Combine("Builds", "Windows", "1 WATCHING.exe"), PlayerBuild.PathFor(BuildTarget.StandaloneWindows64, false, "Builds")); Assert.AreEqual(Path.Combine("o", "LinuxDev", "1watching.x86_64"), PlayerBuild.PathFor(BuildTarget.StandaloneLinux64, true, "o")); }
    }
    public class LineCheckTests
    {
        static LineImporter.Report Check(string json, params string[] rec) => LineImporter.Check(new[] { ("a.json", json) }, rec);
        const string Ok = "\"who\":\"danny\",\"beat\":\"c2.03_x\",\"vo\":true,\"dir\":\"flat\"";
        [Test] public void GoodLine() { var r = Check("{\"a_1\":{" + Ok + ",\"text\":\"Press {Interact}, {name}.\"}}", "a_1"); Assert.IsEmpty(r.Errors); Assert.IsEmpty(r.Notes); Assert.IsEmpty(r.MissingVoice); Assert.AreEqual(1, r.Voiced); }
        [TestCase("{\"a\":{\"who\":\"x\",\"beat\":\"sys\",\"vo\":false,\"text\":\"{0}\"}}", "not a name")] [TestCase("{\"a\":{\"who\":\"x\",\"beat\":\"sys\",\"vo\":false,\"text\":\"{Jump}\"}}", "not an action")] [TestCase("{\"a\":{\"who\":\"x\",\"beat\":\"later\",\"vo\":false,\"text\":\"t\"}}", "not a beat")] [TestCase("{\"a\":{\"who\":\"x\",\"beat\":\"sys\",\"vo\":true,\"text\":\"t\"}}", "acting direction")]
        [TestCase("{\"a\":{\"who\":\"x\",\"beat\":\"sys\",\"vo\":false,\"text\":\"t\",\"audio_ref\":\"b\"}}", "does not exist")] [TestCase("{\"a\":{\"who\":\"chat\",\"user\":\"user_4471829\",\"beat\":\"sys\",\"vo\":false,\"text\":\"Hello\"}}", "capitals")] [TestCase("{\"a\":{\"who\":\"x\",\"beat\":\"sys\",\"vo\":false,\"text\":\"t\"},\"a\":{}}", "already exists")] [TestCase("{", "a.json")]
        public void Finds(string json, string part) { var r = Check(json); Assert.AreEqual(1, r.Errors.Count, string.Join("; ", r.Errors)); StringAssert.Contains(part, r.Errors[0]); }
        [Test] public void SameIdInTwoFiles() { string l = "{\"a\":{" + Ok + ",\"text\":\"t\"}}"; var r = LineImporter.Check(new[] { ("a.json", l), ("b.json", l) }, new[] { "a", "zz" }); StringAssert.Contains("a.json and in b.json", r.Errors.Single()); StringAssert.Contains("zz", r.Notes.Single()); }
        [Test] public void NotesOfTheGamesLines() { var r = LineImporter.Check(Directory.GetFiles(LineImporter.Folder, "*.json").Select(f => (Path.GetFileName(f), File.ReadAllText(f))), new HashSet<string>()); Assert.IsEmpty(r.Notes, string.Join("\n", r.Notes.Take(20))); }
        [Test] public void LongTakes() => Assert.AreEqual(1, Check("{\"a\":{" + Ok + ",\"text\":\"" + string.Join(" ", Enumerable.Repeat("word", 23)) + "\"}}").Errors.Count);
        [Test] public void TheGamesOwnLines() { var r = LineImporter.Check(Directory.GetFiles(LineImporter.Folder, "*.json").Select(f => (Path.GetFileName(f), File.ReadAllText(f))), new HashSet<string>()); Assert.Greater(r.Lines, 500); Assert.IsEmpty(r.Errors, string.Join("\n", r.Errors.Take(20))); }
    }
}
