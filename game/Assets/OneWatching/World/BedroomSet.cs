using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.World
{
    /// <summary>Danny's room, two hundred metres east of everything. Built to be seen from one lens on top of the monitor: what matters stands behind him.</summary>
    sealed class BedroomSet
    {
        public static readonly Vector3 Origin = new(200, 0, 0); readonly MallScene mall; readonly Transform root; readonly List<Lamp> lamps = new(); Material gap; Renderer halo; bool baked; public bool Shown { get; private set; }
        public BedroomSet(MallScene m, Transform parent)
        {
            mall = m; root = new GameObject("Bedroom").transform; root.SetParent(parent, false); root.position = Origin; var prefab = WorldBuilder.RoomModel(m, "bedroom"); if (!prefab) prefab = AssetCatalog.Get<GameObject>("set_bedroom"); if (prefab) Model(prefab); else Bare(); Pieces(); Practicals();
            foreach (var r in root.GetComponentsInChildren<Renderer>(true)) { MaterialBank.SetZone(r, m.BedZone); m.Renderers[m.BedZone].Add(r); } root.gameObject.SetActive(false);
        }
        void Model(GameObject prefab)
        {
            var g = Object.Instantiate(prefab, root); g.transform.localPosition = Vector3.zero; if (mall.Turn != 0) g.transform.rotation = Quaternion.Euler(0, mall.Turn, 0) * g.transform.rotation; foreach (var c in g.GetComponentsInChildren<Collider>(true)) Object.Destroy(c);
            foreach (var t in g.GetComponentsInChildren<Transform>(true)) { t.gameObject.layer = Lay.World; if (t.name.StartsWith("bedroom_")) mall.Props[t.name] = t.gameObject; }
            mall.Manifest.Zones.TryGetValue("bedroom", out var z); var main = AssetCatalog.Get<Texture2D>(z?.Main ?? "bedroom_main"); var emer = AssetCatalog.Get<Texture2D>(z?.Emer ?? "bedroom_emer"); baked = main; mall.Bank.Dress(g, mall.BedZone, new MaterialBank.Zone { Index = mall.BedZone, Decode = z == null ? new Vector4(1, 1, 1, 0) : new Vector4(z.MainScale, z.EmerScale, z.Exponent, z.Rgbm ? 1 : 0), Main = main, Emer = emer }, true);
            foreach (var r in g.GetComponentsInChildren<Renderer>(true)) foreach (var m in r.sharedMaterials) if (m && m.name.Contains("emi_door_gap")) gap = m; else if (m && m.name.Contains("emi_bulb")) Small(m);
            Walls(); if (z != null) foreach (var (box, _) in z.Cols) Block(box.center, box.size); Basket(g);
        }
        /// <summary>What is no part of the shell, because it moves or because a camera stands in it: the closet that never quite shuts and what hangs in it, nine boxes, and what his mother has kept on the shelf.</summary>
        void Pieces()
        {
            void One(string id, float x, float y, float z, float yaw) { if (mall.Props.TryGetValue(id, out var old) && old || !AssetCatalog.Has<GameObject>(id)) return; Put(id, new Vector3(x, y, z), yaw, id); foreach (var t in mall.Props[id].GetComponentsInChildren<Transform>(true)) t.gameObject.layer = Lay.World; }
            One("bedroom_closet_frame", 1.86f, 0, 3.135f, 0); One("bedroom_closet", 1.86f, 0, 3.135f, 7); One("bedroom_hanger", 1.988f, 1.735f, 2.965f, 64); One("bedroom_boxes", 1.72f, .72f, 3.40f, 0); One("bedroom_shoebox", 1.84f, 1.912f, 2.07f, -98); One("bedroom_cards", 1.80f, .471f, 2.14f, -90);
        }
        /// <summary>The model of the room has the laundry basket where the closet stands. It goes along the wall to the other side of the shelf, out of the picture; a room that was built with it there is left alone.</summary>
        void Basket(GameObject g)
        {
            if (!AssetCatalog.Has<GameObject>("bedroom_closet")) return; const float x = 1.84f, z = 2.72f; var way = new Vector3(.04f, 0, -1.86f);
            foreach (var f in g.GetComponentsInChildren<MeshFilter>(true))
            {
                var m = f.sharedMesh; if (!m || !m.isReadable || f.name.StartsWith("bedroom_")) continue; var to = root.worldToLocalMatrix * f.transform.localToWorldMatrix; var by = to.inverse.MultiplyVector(way); var v = m.vertices; int n = 0;
                for (int i = 0; i < v.Length; i++) { var p = to.MultiplyPoint3x4(v[i]); float dx = p.x - x, dz = p.z - z, r = dx * dx + dz * dz; if (Mathf.Abs(dx) > .19f || Mathf.Abs(dz) > .19f || p.y > .475f || p.y < .004f && (r < .0156f || r > .0183f)) continue; v[i] += by; n++; } // of what lies on the floor only its foot, a ring of 13 cm
                if (n == 0) continue; m = Object.Instantiate(m); m.vertices = v; m.RecalculateBounds(); f.sharedMesh = m;
            }
        }
        GameObject Named(string id, Vector3 local, float yaw = 0) { var g = new GameObject(id); g.transform.SetParent(root, false); g.transform.localPosition = local; g.transform.localRotation = Quaternion.Euler(0, yaw, 0); mall.Props[id] = g; return g; }
        void Put(string type, Vector3 local, float yaw, string id = null, Quaternion? rot = null, float scale = 1)
        {
            var prefab = AssetCatalog.Get<GameObject>(type); var holder = Named(id ?? "bedroom_" + type + "_" + mall.Props.Count, local, yaw); if (rot is { } q) holder.transform.localRotation = q; if (!prefab) { Sh.Once($"no model for '{type}' in the bedroom"); return; }
            var g = Object.Instantiate(prefab, holder.transform); g.transform.localPosition = Vector3.zero; g.transform.localScale *= scale; foreach (var c in g.GetComponentsInChildren<Collider>(true)) Object.Destroy(c); mall.Bank.Dress(g, mall.BedZone, default, false);
        }
        void Bare()
        {
            const float x0 = -2.05f, x1 = 2.1f, z0 = -.42f, z1 = 3.72f, h = 2.5f; var b = new Shell.Builder(); Vector3 V(float x, float y, float z) => new(x, y, z); float w = x1 - x0, d = z1 - z0, cx = (x0 + x1) / 2, cz = (z0 + z1) / 2; const string wall = "mat_wallpaint_blue", white = "mat_wood_white";
            b.Face("mat_carpet_taupe", V(cx, 0, cz), Vector3.up, w, d); b.Face("mat_ceil_white", V(cx, h, cz), Vector3.down, w, d); b.Face(wall, V(cx, h / 2, z0), Vector3.forward, w, h); b.Face(wall, V(x0, h / 2, cz), Vector3.right, d, h); b.Face(wall, V(x1, h / 2, cz), Vector3.left, d, h);
            // The door wall: a white door that has been painted too often, and behind it the kitchen.
            const float dl = .84f, dr = 1.66f, dh = 2.02f; b.Face(wall, V((x0 + dl) / 2, h / 2, z1), Vector3.back, dl - x0, h); b.Face(wall, V((dr + x1) / 2, h / 2, z1), Vector3.back, x1 - dr, h); b.Face(wall, V((dl + dr) / 2, (dh + h) / 2, z1), Vector3.back, dr - dl, h - dh);
            b.Box(white, V((dl + dr) / 2, dh / 2 + .012f, z1 - .005f), V(dr - dl - .01f, dh - .024f, .04f)); foreach (float y in new[] { .58f, 1.45f }) b.Box("mat_wood_white", V((dl + dr) / 2, y, z1 - .028f), V(.56f, y < 1 ? .66f : .82f, .012f)); b.Box("mat_brass", V(dl + .08f, 1, z1 - .06f), V(.05f, .05f, .07f));
            b.Box(white, V(dl - .035f, dh / 2, z1 - .012f), V(.07f, dh + .07f, .03f)); b.Box(white, V(dr + .035f, dh / 2, z1 - .012f), V(.07f, dh + .07f, .03f)); b.Box(white, V((dl + dr) / 2, dh + .035f, z1 - .012f), V(dr - dl + .14f, .07f, .03f));
            b.Box(white, V((x0 + dl) / 2, .05f, z1 - .008f), V(dl - x0 - .07f, .1f, .016f)); b.Box(white, V(x0 + .008f, .05f, cz), V(.016f, .1f, d)); b.Box(white, V(x1 - .008f, .05f, cz), V(.016f, .1f, d));
            // Desk against the monitor wall. The lens hangs over its front edge of the screen.
            b.Box("mat_wood_oak", V(0, .73f, .16f), V(1.9f, .035f, .82f)); foreach (float x in new[] { -.9f, .9f }) b.Box("mat_metalpaint_grey", V(x, .357f, .16f), V(.04f, .714f, .7f)); b.Box("mat_plastic_black", V(0, .96f, -.03f), V(.62f, .38f, .03f)); b.Box("mat_plastic_black", V(0, .79f, -.07f), V(.05f, .1f, .04f)); b.Box("mat_plastic_black", V(0, .752f, -.05f), V(.24f, .012f, .16f)); b.Box("mat_plastic_black", V(0, .757f, .30f), V(.43f, .018f, .13f)); b.Box("mat_plastic_black", V(.30f, .762f, .32f), V(.06f, .03f, .1f));
            // Bed along the left wall, made by somebody else this morning.
            b.Box("mat_wood_walnut", V(-1.45f, .17f, 2.62f), V(1.02f, .2f, 2.02f)); b.Box("mat_fabric_white", V(-1.45f, .35f, 2.62f), V(.98f, .18f, 1.96f)); b.Box("mat_fabric_navy", V(-1.44f, .42f, 2.32f), V(1.04f, .12f, 1.42f)); b.Box("mat_fabric_navy", V(-.925f, .32f, 2.32f), V(.02f, .26f, 1.42f)); b.Box("mat_fabric_cream", V(-1.45f, .49f, 3.34f), V(.62f, .13f, .4f), Quaternion.Euler(-14, 3, 0)); b.Box("mat_wood_walnut", V(-1.45f, .45f, 3.66f), V(1.04f, .9f, .05f));
            // Shelves on the right: what he collected, and room for what he will.
            b.Box("mat_wood_oak", V(1.88f, .95f, 1.13f), V(.36f, 1.9f, .025f)); b.Box("mat_wood_oak", V(1.88f, .95f, 2.27f), V(.36f, 1.9f, .025f)); foreach (float y in new[] { .06f, .46f, .86f, 1.26f, 1.66f, 1.9f }) b.Box("mat_wood_oak", V(1.88f, y, 1.7f), V(.36f, .022f, 1.14f)); b.Box("mat_wood_walnut", V(2.07f, .95f, 1.7f), V(.01f, 1.9f, 1.14f));
            var rng = new System.Random(14); string[] spine = { "mat_fabric_teal", "mat_fabric_mustard", "mat_fabric_navy", "mat_fabric_red", "mat_cardboard", "mat_plastic_black" }; foreach (float y in new[] { .06f, .46f }) for (float z = 1.18f; z < 2.05f;) { float t = .018f + (float)rng.NextDouble() * .03f, bh = .19f + (float)rng.NextDouble() * .1f; b.Box(spine[rng.Next(spine.Length)], V(1.86f, y + .011f + bh / 2, z + t / 2), V(.2f, bh, t)); z += t + (rng.NextDouble() < .12 ? .07f : .002f); }
            // Window over the bed, a street lamp somewhere below it.
            b.Box(white, V(x0 + .02f, 1.55f, 2.0f), V(.05f, 1.06f, .9f)); b.Box("bedroom_night", V(x0 + .035f, 1.55f, 2.0f), V(.04f, .94f, .78f)); b.Box(white, V(x0 + .055f, 1.55f, 2.0f), V(.02f, .94f, .03f)); b.Box(white, V(x0 + .055f, 1.55f, 2.0f), V(.02f, .03f, .78f)); b.Box("mat_drape_blue", V(x0 + .09f, 1.45f, 1.46f), V(.06f, 1.5f, .24f)); b.Box("mat_drape_blue", V(x0 + .09f, 1.45f, 2.54f), V(.06f, 1.5f, .24f));
            // A string of small lamps that he put up for the picture.
            for (int i = 0; i < 26; i++) { float k = i / 25f, sag = Mathf.Sin(k * Mathf.PI * 3) * Mathf.Sin(k * Mathf.PI * 3) * .13f; b.Box("bedroom_bulb", V(Mathf.Lerp(x0 + .1f, dl - .15f, k), 2.18f - sag, z1 - .03f), V(.018f, .026f, .018f)); }
            b.Box("bedroom_gap", V((dl + dr) / 2, .008f, z1 + .004f), V(dr - dl - .02f, .016f, .02f)); // the kitchen
            b.Box("mat_paper", V(.235f, 1.09f, -.012f), V(.075f, .075f, .002f), Quaternion.Euler(0, 0, 4));
            var night = new Material(mall.Bank.Shared("emi_sky")) { name = "night window" }; gap = new Material(mall.Bank.Shared("emi_door_gap")) { name = "kitchen light" }; var bulb = new Material(mall.Bank.Shared("emi_bulb")) { name = "small lamps" }; Small(bulb); b.Build("room", root, n => n == "bedroom_night" ? night : n == "bedroom_gap" ? gap : n == "bedroom_bulb" ? bulb : mall.Bank.Shared(n));
            Walls(); Block(V(0, .37f, .1f), V(1.9f, .74f, .7f)); Block(V(-1.45f, .25f, 2.62f), V(1.02f, .5f, 2.02f)); Block(V(1.88f, .95f, 1.7f), V(.36f, 1.9f, 1.14f));
            Named("bedroom_webcam", V(0, 1.18f, 0)).transform.localRotation = Quaternion.LookRotation(new Vector3(0, -.06f, 1)); Named("bedroom_chair", V(0, 0, .95f)); Named("bedroom_door", V(1.25f, 0, 3.6f)); Named("bedroom_postit", V(.235f, 1.09f, -.01f)); Named("bedroom_photo", V(-.36f, .75f, .02f)); for (int i = 0; i < 12; i++) Named("bedroom_doll_" + (i + 1), V(1.84f, i < 6 ? .871f : 1.271f, 1.22f + i % 6 * .19f), -90);
            Chair(); Put("camcorder", V(-.62f, .75f, .55f), 150, "bedroom_camera"); Put("power_strip", V(.7f, .75f, -.08f), 10); Named("bedroom_powerbank", V(.58f, .76f, .5f)); Bank(); Put("tripod", V(-.95f, .485f, 1.9f), 0, "bedroom_rig", Quaternion.Euler(86, 24, 0), .5f); Put("smartphone", V(.32f, .75f, .42f), 172, "bedroom_phone"); Put("ring_light", V(.86f, 0, .3f), 205); Put("vcr", V(1.86f, 1.271f, 2.08f), -90);
        }
        void Block(Vector3 c, Vector3 size) { var q = root.gameObject.AddComponent<BoxCollider>(); q.center = c; q.size = size; root.gameObject.layer = Lay.World; }
        void Walls() { const float x0 = -2.05f, x1 = 2.1f, z0 = -.42f, z1 = 3.72f; float w = x1 - x0, d = z1 - z0, cx = (x0 + x1) / 2, cz = (z0 + z1) / 2; Block(new Vector3(cx, -.1f, cz), new Vector3(w + 1, .2f, d + 1)); foreach (float x in new[] { x0 - .1f, x1 + .1f }) Block(new Vector3(x, 1.3f, cz), new Vector3(.2f, 2.6f, d)); foreach (float z in new[] { z0 - .1f, z1 + .1f }) Block(new Vector3(cx, 1.3f, z), new Vector3(w, 2.6f, .2f)); }
        void Chair() { var b = new Shell.Builder(); b.Box("mat_fabric_black", new Vector3(0, .45f, 0), new Vector3(.48f, .08f, .46f)); b.Box("mat_fabric_black", new Vector3(0, .82f, .25f), new Vector3(.44f, .58f, .07f), Quaternion.Euler(8, 0, 0)); b.Box("mat_steel", new Vector3(0, .24f, 0), new Vector3(.05f, .34f, .05f)); for (int i = 0; i < 5; i++) b.Box("mat_plastic_black", Quaternion.Euler(0, i * 72, 0) * new Vector3(0, .06f, .15f), new Vector3(.045f, .035f, .28f), Quaternion.Euler(0, i * 72, 0)); b.Build("chair", mall.Props["bedroom_chair"].transform, mall.Bank.Shared); }
        void Bank() { var b = new Shell.Builder(); b.Box("mat_plastic_black", Vector3.zero, new Vector3(.07f, .02f, .14f), Quaternion.Euler(0, 20, 0)); b.Build("bank", mall.Props["bedroom_powerbank"].transform, mall.Bank.Shared); }
        /// <summary>The small lamps of the string, as the model and the plain room hang them: glass that glows amber and is never white, because the camera stands close and is wide open here.</summary>
        static void Small(Material m) => m.SetColor(Sh.EmissionColor, WorldManifest.Linear(new Color(1, .74f, .42f)) * 1.7f);
        /// <summary>The breath of light round each of them, all in one mesh.</summary>
        void Halo()
        {
            const int n = 26; var at = new Vector3[n * 4]; var uv = new Vector2[n * 4]; var t = new int[n * 6]; for (int i = 0; i < n; i++)
            {
                float k = Mathf.Round(i * 60 / 25f) / 60, sag = Mathf.Sin(k * Mathf.PI * 3); var p = new Vector3(Mathf.Lerp(-1.95f, .70f, k), 2.184f - .13f * sag * sag, 3.68f); int v = i * 4, q = i * 6;
                for (int c = 0; c < 4; c++) { at[v + c] = p; uv[v + c] = new Vector2(c is 0 or 3 ? -1 : 1, c < 2 ? -1 : 1); } t[q] = v; t[q + 1] = v + 2; t[q + 2] = v + 1; t[q + 3] = v; t[q + 4] = v + 3; t[q + 5] = v + 2;
            }
            halo = LightKit.Glow(root, .17f, 0); halo.name = "string glow"; halo.gameObject.layer = Lay.World; halo.GetComponent<MeshFilter>().sharedMesh = new Mesh { name = "string glow", vertices = at, uv = uv, triangles = t, bounds = new Bounds(new Vector3(-.6f, 2.1f, 3.6f), new Vector3(3, .6f, .6f)) }; halo.sharedMaterial.SetColor(Sh.Color, WorldManifest.Linear(new Color(1, .62f, .28f)) * 1.5f);
        }
        void Practicals()
        {
            Halo();
            Lamp L(string id, Vector3 at, Vector3 dir, Color c, float i, float range, float angle) { var l = LightKit.Make(id, root.position + at, dir, c, i, range, angle, root, mall, mall.BedZone, false); l.BuiltIn = true; l.Silent(true); lamps.Add(l); return l; }
            L("bedroom_monitor", new Vector3(0, 1.0f, .02f), new Vector3(0, .06f, 1), new Color(.84f, .91f, 1), .052f, 4.5f, 118); L("bedroom_string", new Vector3(-.5f, 2.02f, 3.45f), Vector3.down, new Color(1, .7f, .38f), .055f, 3.4f, 0); L("bedroom_window", new Vector3(-1.85f, 1.7f, 2.0f), new Vector3(1, -.45f, -.1f), new Color(.45f, .58f, 1), .05f, 4, 100);
            L("bedroom_lamp", new Vector3(-.68f, .79f, 3.46f), Vector3.down, new Color(1, .66f, .34f), .07f, 3.6f, 0);
            if (baked) foreach (var l in lamps) l.Light.range = Sh.PoolRange; // the room already has this light in its lightmap; people do not
        }
        public void Collect(Dictionary<string, Lamp> to) { foreach (var l in lamps) to[l.Id] = l; }
        /// <summary>Better lights, or a morning that is too warm.</summary>
        public void Light(LightPreset p) { bool morning = p == LightPreset.FakeMorning; foreach (var l in lamps) { if (l.Id == "bedroom_window") { l.Color = morning ? new Color(1, .74f, .46f) : new Color(.45f, .58f, 1); l.Intensity = morning ? .5f : .05f; } l.Silent(true); } }
        public void Show(bool on) { Shown = on; root.gameObject.SetActive(on); }
        /// <summary>The strip under the door follows the lamp of the same name, and the glow round the string follows the string.</summary>
        public void Tick(Lamp line) { if (!Shown) return; if (halo) foreach (var l in lamps) if (l.Id == "bedroom_string") halo.enabled = l.Now > .01f; if (!gap) return; float k = line == null ? 0 : line.Now; gap.SetColor(Sh.EmissionColor, WorldManifest.Linear(new Color(1, .7f, .41f)) * (6 * k)); }
    }
}
