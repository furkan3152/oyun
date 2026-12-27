using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;
namespace OneWatching.Chars
{
    /// <summary>A full house, drawn like the crowd: no GameObject per figure. SeatedLogic says who looks where and who has stood up.</summary>
    sealed class SeatedStage
    {
        sealed class Group { public string Id; public SeatedLogic Logic; public Transform Target; public int[] Zones; public Vector3 Centre; public float SoundIn; }
        const int Kinds = 4; readonly EnemyService svc; readonly List<Group> groups = new(); readonly List<CrowdModel> models = new(); readonly MaterialPropertyBlock[] blocks = new MaterialPropertyBlock[Kinds * 2]; readonly Matrix4x4[] mats = new Matrix4x4[SeatedLogic.Max]; readonly Vector4[] a = new Vector4[SeatedLogic.Max], b = new Vector4[SeatedLogic.Max], c = new Vector4[SeatedLogic.Max]; readonly System.Func<Vector3, bool> seen;
        static readonly int A = Shader.PropertyToID("_CrowdA"), B = Shader.PropertyToID("_CrowdB"), C = Shader.PropertyToID("_CrowdC");
        public SeatedStage(EnemyService s) { svc = s; seen = Seen; } public void Clear() => groups.Clear(); public void Destroy() { groups.Clear(); foreach (var m in models) m.Destroy(); models.Clear(); }

        public void Set(string id, IReadOnlyList<Layout.Anchor> seats)
        {
            id ??= "house"; groups.RemoveAll(g => g.Id == id); if (seats == null) return; var l = new List<(Vector3, float)>(); foreach (var s in seats) if (s != null) l.Add((s.Pos, s.Yaw)); if (l.Count == 0) l = SeatedLogic.SeatsOf(G.Layout, id); if (l.Count == 0) { Env.Warn($"no seats for '{id}'"); return; }
            Models(); var x = new Group { Id = id, Logic = new SeatedLogic(l, MannequinActor.Hash(id)) }; x.Zones = new int[x.Logic.Count]; for (int i = 0; i < x.Zones.Length; i++) { ref var s = ref x.Logic.All[i]; s.Pos = Env.GroundAt(s.Pos); x.Zones[i] = Mathf.Max(0, Env.Zone(s.Pos)); x.Centre += s.Pos / x.Zones.Length; } groups.Add(x);
        }
        public void Watch(string id, Transform t) { id ??= "house"; foreach (var g in groups) if (g.Id == id) g.Target = t; }
        void Models()
        {
            if (models.Count > 0) return; var shop = new GameObject("Seated Workshop"); shop.transform.SetParent(svc.Root, false); var found = new List<GameObject>(); foreach (var p in AssetCatalog.All<GameObject>("mannequin")) if (p && !found.Contains(p) && p.GetComponentInChildren<SkinnedMeshRenderer>(true)) found.Add(p);
            for (int i = 0; i < Kinds; i++) { models.Add(CrowdModel.Make(found.Count > 0 ? found[i % found.Count] : null, "mannequin", FigureKind.Mannequin, i, shop.transform, true)); blocks[i * 2] = new MaterialPropertyBlock(); blocks[i * 2 + 1] = new MaterialPropertyBlock(); } Object.Destroy(shop);
        }
        /// <summary>In the picture and lit: then a row does not stand up.</summary>
        bool Seen(Vector3 p) { var me = G.Player; if (me != null && me.Sees(p, .03f) && svc.Light(p - Vector3.up * 1.1f) > MannequinBrain.LitOff) return true; return G.Coop is { PartnerConnected: true, Solo: false } o && o.AnyoneSees(p); }

        public void Tick(float dt)
        {
            if (groups.Count == 0) return; var me = G.Player; Vector3? at = null; float loud = 0; if (me != null && me.Transform && !me.Dead) { at = me.Transform.position; float v = Qx.Flat(svc.PlayerVelocity).magnitude; loud = me.IsRunning && v > 2f ? 1f : v > .35f ? .3f : 0; }
            if (G.Coop is { PartnerConnected: true, Solo: false } o) { var i = o.PartnerInfo; float x = i.Dead ? 0 : i.Running ? 1f : i.Speed > .35f ? .3f : 0; if (x > loud || at == null) { at = i.Position; loud = x; } }
            foreach (var g in groups)
            {
                g.SoundIn -= dt; int row = g.Logic.Tick(dt, svc.DarkFrame, g.Target ? g.Target.position : null, at, loud, seen); if (g.Logic.Turned && g.SoundIn <= 0) { g.SoundIn = 1.2f; Env.Sfx("mannequin_turn_many", g.Centre + Vector3.up * 1.2f); } if (row < 0) continue;
                bool told = false; for (int i = 0; i < g.Logic.Count; i++) { ref var s = ref g.Logic.All[i]; if (s.Row != row || s.Gone) continue; if (!told) { told = true; Env.Sfx("mannequin_step_carpet", s.Pos); Env.Sfx("mannequin_snap", s.Pos + Vector3.up, .8f); } Ev.MannequinStepped?.Invoke(g.Id + "_" + (i + 1), s.Pos); }
            }
        }
        public void Draw()
        {
            if (groups.Count == 0 || models.Count == 0 || !SystemInfo.supportsInstancing) return; var cam = G.Player?.Cam; if (!cam) cam = Camera.main; var eye = cam ? cam.transform.position : Vector3.zero; bool shadows = Env.Quality > 0;
            foreach (var g in groups) for (int m = 0; m < Kinds; m++) for (int lod = 0; lod < 2; lod++)
            {
                int n = 0; for (int i = m; i < g.Logic.Count; i += Kinds)
                {
                    ref var s = ref g.Logic.All[i]; if (s.Gone) continue; bool near = (s.Pos - eye).sqrMagnitude < 49f; if (near != (lod == 0)) continue; var act = s.Up ? CrowdAct.Stand : SeatedLogic.Sits[(int)(s.Seed * 3.99f)]; models[m].Clips[(int)act].At(0, out int fa, out int fb, out float t); a[n] = new Vector4(fa, fb, t, g.Zones[i]); b[n] = new Vector4(s.HeadYaw * Mathf.Deg2Rad, s.HeadPitch * Mathf.Deg2Rad, s.Seed, 0); c[n] = default;
                    var turn = Quaternion.Euler(0, s.Yaw, 0); mats[n++] = Matrix4x4.TRS(s.Up ? s.Pos + turn * Vector3.forward * .2f : s.Pos, turn, Vector3.one * Mathf.Lerp(.97f, 1.03f, s.Seed));
                }
                if (n == 0) continue; var block = blocks[m * 2 + lod]; block.Clear(); block.SetVectorArray(A, a); block.SetVectorArray(B, b); block.SetVectorArray(C, c); var mesh = lod == 0 ? models[m].Near : models[m].Far; var bounds = new Bounds(g.Centre + Vector3.up, Vector3.one * 40f);
                for (int k = 0; k < models[m].Materials.Length && k < mesh.subMeshCount; k++) Graphics.RenderMeshInstanced(new RenderParams(models[m].Materials[k]) { matProps = block, worldBounds = bounds, layer = Env.LEnemy, receiveShadows = true, shadowCastingMode = shadows ? ShadowCastingMode.On : ShadowCastingMode.Off }, mesh, k, mats, n);
            }
        }
    }
}
