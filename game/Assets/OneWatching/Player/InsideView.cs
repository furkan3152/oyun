using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using OneWatching.PlayerLogic;
namespace OneWatching
{
    /// <summary>What hangs or closes in front of the eyes inside a hiding place: coats, slats, one hole. It stands still in the world, so a turn or a lean of the head shows more of the room behind it. First person only.</summary>
    sealed class InsideView : IDisposable
    {
        /// <summary>What hangs before his eyes is drawn from here on, up to three layers. His own hands and what they hold come after it (InHand).</summary>
        public const int Queue = 3400, InHand = Queue + 10;
        const int W = 288, H = 176, RowsAFrame = 24, Sit = 0, Peek = 1, Mist = 2;
        readonly Transform root; readonly MeshRenderer[] shells = new MeshRenderer[3]; readonly Material[] mats = new Material[3]; readonly Mesh[] meshes = new Mesh[2]; readonly Texture2D[] pics = new Texture2D[2]; readonly Color32[] px = new Color32[W * H];
        HideStyle style; int seed, row, pic, picsNeeded; float half, top, bottom, light, lightT, push, open, openTo, openFor; bool on;
        public InsideView(Transform parent) { root = new GameObject("Inside").transform; root.SetParent(parent, false); root.gameObject.SetActive(false); }

        public void Begin(HideStyle s, int placeSeed, Layout.Anchor at)
        {
            Shut(true); own.Clear(); Own(s, at); cloth = own.Exists(r => r && r.name.StartsWith("curtain", StringComparison.OrdinalIgnoreCase));
            style = s; seed = placeSeed; on = HideShapes.Paints(s.View); push = open = openTo = openFor = 0f; lightT = 0f; light = -1f; row = pic = 0; picsNeeded = HideShapes.OwnPeek(s.View) ? 2 : 1; if (!on || !Build()) { on = false; return; }
            half = Mathf.Min(180f, s.Yaw + 62f); top = -Mathf.Min(86f, s.Up + 40f); bottom = Mathf.Min(86f, s.Down + 40f); Shell(meshes[0], HideShapes.Radius); Shell(meshes[1], HideShapes.Radius - .03f); foreach (var r in shells) r.enabled = false;
        }
        /// <summary>Something hangs before his eyes in this frame.</summary>
        public bool Shows => on && root.gameObject.activeSelf;
        readonly List<Renderer> own = new(), mine = new(); bool shut = true; /** what is painted is a curtain of this thing */ bool cloth;
        /// <summary>The thing he is inside of, as far as what is painted stands for it, and the leaf that closes behind him: it stands half a metre before his eyes, right behind the gap.</summary>
        void Own(HideStyle s, Layout.Anchor at)
        {
            if (G.World == null || at == null) return; if (HideShapes.Paints(s.View) && G.World.Door(at.Id) is Component leaf && leaf) own.AddRange(leaf.GetComponentsInChildren<Renderer>(true));
            if (G.Layout == null || G.Layout.InsideOf(at) is not { } p || G.World.Prop(p.Id) is not { } g || !g) return; foreach (var r in g.GetComponentsInChildren<Renderer>(true)) if (HideShapes.Replaces(s.View, p.Type ?? p.Id, r.name)) own.Add(r);
        }
        /// <summary>While he looks out through what is painted, the model is not there for him. Its walls for light, feet and sight stay.</summary>
        /// It is asked again in every frame: after a loaded save the district wakes only when he is already in there, and switches its things on. What was off before stays off afterwards.
        void Shut(bool there)
        {
            if (!there) { shut = false; foreach (var r in own) if (r && r.enabled) { r.enabled = false; if (!mine.Contains(r)) mine.Add(r); } return; }
            if (shut) return; shut = true; foreach (var r in mine) if (r) r.enabled = true; mine.Clear();
        }
        public void End() { Shut(true); own.Clear(); on = false; root.gameObject.SetActive(false); }
        /// <summary>He does something about this place from outside. Touches: it is pushed in for a moment. LooksFirst: it opens, slowly enough to leave.</summary>
        public void Touch(HideHabit what) { if (what == HideHabit.Touches) push = 1f; else if (what == HideHabit.LooksFirst) { openTo = 1f; openFor = 7f; } }

        bool Build()
        {
            if (mats[0]) return true; var sh = Shader.Find("Sprites/Default"); if (!sh) { Debug.LogWarning("Player: shader Sprites/Default is not in the build; hiding places have no inside."); return false; }
            for (int i = 0; i < 3; i++)
            {
                var g = new GameObject(i == Sit ? "Shell" : i == Peek ? "ShellPeek" : "Mist") { layer = Phys.FirstPerson }; g.transform.SetParent(root, false); int m = i == Mist ? 1 : 0; if (!meshes[m]) meshes[m] = new Mesh { name = "inside" }; g.AddComponent<MeshFilter>().sharedMesh = meshes[m];
                var r = shells[i] = g.AddComponent<MeshRenderer>(); r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; mats[i] = new Material(sh) { name = g.name, renderQueue = Queue + i, hideFlags = HideFlags.DontSave }; r.sharedMaterial = mats[i];
                if (i < 2) { pics[i] = new Texture2D(W, H, TextureFormat.RGBA32, false) { name = "inside", wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave }; mats[i].mainTexture = pics[i]; } else mats[i].mainTexture = Texture2D.whiteTexture;
            }
            return true;
        }
        void Shell(Mesh mesh, float radius)
        {
            const int nx = 48, ny = 18; var v = new Vector3[(nx + 1) * (ny + 1)]; var uv = new Vector2[v.Length]; var t = new int[nx * ny * 6];
            for (int y = 0, i = 0; y <= ny; y++) for (int x = 0; x <= nx; x++, i++) { float u = x / (float)nx, w = y / (float)ny; v[i] = Ease.Rot(Mathf.Lerp(bottom, top, w), Mathf.Lerp(-half, half, u), 0f) * Vector3.forward * radius; uv[i] = new Vector2(u, w); }
            for (int y = 0, k = 0; y < ny; y++) for (int x = 0; x < nx; x++) { int a = y * (nx + 1) + x, b = a + nx + 1; t[k++] = a; t[k++] = b; t[k++] = a + 1; t[k++] = a + 1; t[k++] = b; t[k++] = b + 1; }
            mesh.Clear(); mesh.vertices = v; mesh.uv = uv; mesh.triangles = t; mesh.RecalculateBounds();
        }
        /// <summary>By time and not by frames: with long frames the leaf stood before his eyes for seconds, until the ninth of them.</summary>
        void Paint(float dt)
        {
            int rows = Mathf.RoundToInt(RowsAFrame * Mathf.Clamp(dt * 60f, 1f, 3f)); for (int n = 0; n < rows && row < H; n++, row++) { float p = Mathf.Lerp(bottom, top, (row + .5f) / H); for (int x = 0; x < W; x++) px[row * W + x] = HideShapes.Paint(style.View, pic == Peek, Mathf.Lerp(-half, half, (x + .5f) / W), p, seed, cloth); }
            if (row < H) return; pics[pic].SetPixels32(px); pics[pic].Apply(false); pic++; row = 0;
        }
        /// <param name="eye">where the eyes rest, not where they lean</param><param name="lamp">his own light is on</param>
        public void Tick(bool first, HideModel m, Vector3 eye, float yaw, float breath, bool lamp, float time, float dt)
        {
            bool show = on && first && m.State != HideModel.Phase.None; if (root.gameObject.activeSelf != show) root.gameObject.SetActive(show); Shut(!show || pic <= Sit || m.Depth < (m.Leaves ? .4f : .9f)); /* on his way out he is through it before it is there again */ if (!on) return; if (pic < picsNeeded) Paint(dt); if (!show) return;
            if ((lightT -= dt) <= 0f) { lightT = .15f; float l = G.World != null ? G.World.LightAt(eye + Ease.Rot(0f, yaw, 0f) * Vector3.forward * .6f, false) : .5f; if (light < 0f) light = l; aim = l; } light = Ease.To(light, aim, .12f, dt);
            push = Ease.To(push, 0f, .45f, dt); openFor -= dt; if (openFor <= 0f) openTo = 0f; open = Mathf.MoveTowards(open, openTo, dt / (openTo > 0f ? 4f : 1.2f));
            bool hangs = style.View is HideView.Slits or HideView.Bags or HideView.Gap or HideView.Cloth; float sway = m.Stir * (hangs ? 2.6f : .6f) * Mathf.Sin(time * 6.3f), pulse = style.Breathes > 0f && !m.Leaves ? .045f * breath : 0f;
            root.SetPositionAndRotation(eye, Ease.Rot(m.Stir * .5f * Mathf.Sin(time * 4.1f), yaw + sway - 58f * Ease.S(open), 0f)); root.localScale = new Vector3(1f + pulse, 1f, 1f + pulse - (hangs ? .42f : .06f) * push);
            float a = Mathf.Clamp01((m.Depth - .55f) / .35f), bright = Mathf.Clamp(light * 1.1f + (lamp ? .55f : 0f), .025f, 1.2f), lean = picsNeeded > 1 ? Ease.S(m.Peek) : 0f; Set(Sit, a * (1f - lean), bright, pic > Sit); Set(Peek, a * lean, bright, pic > Peek); Set(Mist, a * m.Fog * .5f, bright * .8f, true);
        }
        float aim; void Set(int i, float a, float b, bool ready) { bool v = ready && a > .004f; if (shells[i].enabled != v) shells[i].enabled = v; if (v) mats[i].color = new Color(b, b, b, a); }
        public void Dispose() { foreach (var m in mats) if (m) UnityEngine.Object.Destroy(m); foreach (var m in meshes) if (m) UnityEngine.Object.Destroy(m); foreach (var t in pics) if (t) UnityEngine.Object.Destroy(t); }
    }
}
