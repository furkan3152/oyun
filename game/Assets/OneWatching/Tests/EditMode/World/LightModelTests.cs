using System.IO;
using NUnit.Framework;
using OneWatching.World;
using UnityEngine;
namespace OneWatching.Tests
{
    public class LightModelTests
    {
        const float View = 2.3f;
        static WorldManifest Made() { var m = new WorldManifest(); m.ReadPropCatalog(@"{ 'types': { 'shelf': { 'size': [1, 2, 1], 'tris': 9000, 'light': { 'near': { 'tris': 2800, 'err': 0.002 }, 'far': { 'tris': 390, 'err': 0.02 }, 'shade': { 'tris': 150, 'err': 0.001 } } }, 'cup': { 'size': [0.1, 0.1, 0.1], 'tris': 200 } } }"); return m; }
        [Test] public void EveryLighterRoomIsThereAndALargeRoomLiesInParts()
        {
            var j = Newtonsoft.Json.Linq.JObject.Parse(System.IO.File.ReadAllText("Assets/Art/Env/manifest.json")); var m = new WorldManifest(); m.ReadEnv(j.ToString()); int n = 0;
            foreach (var (id, z) in m.Zones) if (z.Low != null) { n++; FileAssert.Exists($"Assets/Art/Env/{z.Low}.fbx", id); } Assert.Greater(n, 7);
            foreach (var id in new[] { "concourse_g", "concourse_f" }) foreach (var p in (Newtonsoft.Json.Linq.JObject)j["zones"][id]["parts"]) if (!(bool)p.Value["always"]) Assert.Less((float)p.Value["max"][0] - (float)p.Value["min"][0], 18.2f, p.Key);
        }
        [Test] public void OnlyWeakMachinesStandBesideALighterThing()
        {
            var l = Made().Light; Assert.AreEqual(3, l.Count);
            foreach (var t in Tiers.All) { bool weak = t.Tier is Tier.PhoneLow or Tier.PhoneHigh or Tier.PcLow; Assert.AreEqual(weak ? "shelf_near" : "shelf", l.Beside("shelf", t), t.Tier.ToString()); Assert.AreEqual("cup", l.Beside("cup", t)); Assert.AreEqual(weak ? "shelf_shade" : null, l.ShadowOf("shelf", t)); }
        }
        [Test] public void AStrongMachineTakesTheFarOneWhereNobodySeesIt()
        {
            var l = Made().Light; float strong = l.FarFrom("shelf", Tiers.Of(Tier.PcHigh), View), phone = l.FarFrom("shelf", Tiers.Of(Tier.PhoneLow), View);
            Assert.GreaterOrEqual(strong, 16f); Assert.Less(phone, strong); Assert.GreaterOrEqual(phone, 7f); Assert.IsTrue(float.IsPositiveInfinity(l.FarFrom("cup", Tiers.Of(Tier.PhoneLow), View)));
            // two lines of a picture of 1080
            Assert.LessOrEqual(.02f * View * 540f / strong, 2.001f); Assert.Greater(l.FarFrom("shelf", Tiers.Of(Tier.PcHigh), View * 6), strong);
        }
        [Test] public void TheLighterVersionsOnDiskKeepTheirNumbers()
        {
            string dir = Path.Combine(Application.dataPath, "Art", "Props"); if (!File.Exists(Path.Combine(dir, "catalog.json"))) Assert.Ignore("props not made yet"); var m = new WorldManifest(); m.ReadPropMaterials(File.ReadAllText(Path.Combine(dir, "materials.json"))); m.ReadPropCatalog(File.ReadAllText(Path.Combine(dir, "catalog.json"))); if (m.Light.Count == 0) Assert.Ignore("no lighter versions yet");
            foreach (var type in m.PropSizes.Keys) foreach (var (ending, most) in new[] { (LightModels.Near, 5800), (LightModels.Far, 420), (LightModels.Shade, 320) })
            {
                Assert.IsFalse(type.EndsWith(ending), type + " has a name that means something else"); if (!m.Light.Find(type, ending, out var v)) continue; Assert.IsTrue(File.Exists(Path.Combine(dir, "Models", v.File + ".fbx")), v.File); Assert.Greater(v.Triangles, 0, v.File); Assert.LessOrEqual(v.Triangles, most, v.File); Assert.GreaterOrEqual(v.Off, 0f);
            }
            Assert.IsNotNull(m.Find(LightModels.FarLook)); Assert.AreEqual(1f, m.Find(LightModels.FarLook).VertexAO);
        }
    }
}
