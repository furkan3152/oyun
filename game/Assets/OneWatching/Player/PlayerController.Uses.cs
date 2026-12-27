using System;
using UnityEngine;
using UnityEngine.Rendering;
using OneWatching.PlayerLogic;
namespace OneWatching
{
    // what the things of the night do in his hand when nothing else is there to use. A chapter that needs another use for a while sets its own with HandUses and removes it again
    public sealed partial class PlayerController
    {
        ChalkDust chalkDust; float usedAt = -99f, helloAt = -99f; (Vector3 at, float when) whisper; int spoke;
        void BuildUses()
        {
            void Use(string type, Action<PlayerController> what, Func<PlayerController, bool> when, string prompt) { if (!HandUses.Has(type)) HandUses.Set(type, () => { if (G.Player is PlayerController p) what(p); }, () => G.Player is PlayerController p && when(p), prompt); }
            Use("windup_mouse", p => p.WindMouse(), p => G.World != null, "ui_player_wind_mouse"); Use("walt_map", p => { G.Audio?.Sfx("paper_slide", null, .6f); G.UI.ShowNote("note_01"); }, p => G.UI != null, "ui_player_read_map");
            Use("chalk", p => p.Tick(), p => p.ChalkAt(out _), "ui_player_chalk_mark"); Use("echo_doll", p => p.Whisper(), p => p.OnFoot, "ui_player_whisper_doll"); Use("walkie", p => p.Listen(), p => p.now - p.usedAt > 2.5f, "ui_player_listen_walkie"); chalkDust = new ChalkDust();
        }
        /// <summary>A door leaf or a wall within reach of his arm.</summary>
        bool ChalkAt(out RaycastHit h) => Physics.Raycast(cam.transform.position, cam.transform.forward, out h, 1.5f, Phys.Walls, QueryTriggerInteraction.Ignore) && Mathf.Abs(h.normal.y) < .5f && ChalkMarks.Near(h.point, .25f) == null;
        void Tick() { if (!ChalkAt(out var h)) return; ChalkMarks.Add(h.point, h.normal); chalkDust.Draw(h); G.Audio?.Sfx("chalk_tick", h.point, .5f); Noise(.06f); }
        /// <summary>He tells her something and sets her down. Five seconds later she says it again, and by then he is somewhere else.</summary>
        void Whisper() { string id = held; G.Audio?.Sfx("body_out", null, .5f); Drop(); var o = G.Things?.Object(id); if (o == null) return; whisper = (o.transform.position, now + 5f); spoke = 2; }
        /// <summary>Bubbles alone: he is about. A tune: he is at home. Close to its twin it squeals, and everybody hears that.</summary>
        void Listen()
        {
            usedAt = now; G.Audio?.Sfx("keypad_key", null, .3f); var k = G.Enemies?.Peeky; bool home = k == null || k.State == PeekyState.Dormant || !k.Visible; if (home) { G.Audio?.Sfx("peeky_hum", null, .35f); G.UI?.Caption("c2_04_cap_02", null, 3f); return; }
            if (k.Transform && (k.Transform.position - body.position).sqrMagnitude < 49f) { G.Audio?.Sfx("pa_feedback", null, .8f); Noise(.55f); fx.Rumble(.4f, .3f); return; } G.Audio?.Sfx("walkie_bubbles", null, .5f); G.UI?.Caption("cap_bubbles", null, 3f); Noise(.08f);
        }
        /// <summary>Once a second at most: the doll greets him when he comes near her, in the bag or where she was left.</summary>
        void TickUses()
        {
            if (spoke > 0 && now >= whisper.when) { spoke--; whisper.when = now + 1.6f; G.Audio?.Sfx("doll_whisper", whisper.at + Vector3.up * .2f, .9f); G.UI?.Caption("cap_doll_repeats", whisper.at, 2f); if (G.Enemies != null) G.Enemies.MakeNoise(whisper.at, .5f, "thrown"); else Ev.Noise?.Invoke(whisper.at, .5f, "thrown"); }
            if (now - helloAt < 40f || (greetT -= Time.deltaTime) > 0f) return; greetT = 1f; var k = G.Enemies?.Peeky; if (k == null || k.State == PeekyState.Dormant || !k.Visible || !k.Transform || G.Things == null || G.Layout == null || Dead || G.Audio == null || G.Audio.Speaking) return;
            foreach (var i in G.Layout.Items.Values) { if (i.Type != "echo_doll") continue; bool mine = G.Things.Has(i.Id); var o = G.Things.Object(i.Id); if (!mine && (!o || (o.transform.position - i.Pos).sqrMagnitude < 1f)) continue; Vector3 at = mine ? body.position + Vector3.up : o.transform.position; if ((k.Transform.position - at).sqrMagnitude > 64f) continue; helloAt = now; G.Audio.Sfx("doll_hello", at, mine ? .3f : .5f); G.Audio.Say("c2_04_doll_01", mine ? body : o.transform); return; }
        }
        float greetT;
        void ForgetUses() { coins.Clear(); ran = default; spoke = 0; usedAt = helloAt = -99f; ChalkMarks.Clear(); chalkDust?.Clear(); }
    }

    /// <summary>Ticks of chalk on doors, walls and crates: two strokes, drawn onto whatever they are on, so that a door takes its mark along when it opens.</summary>
    sealed class ChalkDust : IDisposable
    {
        Mesh mesh; Material mat; readonly System.Collections.Generic.List<GameObject> all = new();
        public void Draw(RaycastHit h)
        {
            if (!Ready()) return; if (all.Count >= ChalkMarks.Most) { if (all[0]) UnityEngine.Object.Destroy(all[0]); all.RemoveAt(0); }
            var g = new GameObject("chalk") { layer = Phys.World }; g.transform.SetPositionAndRotation(h.point + h.normal * .004f, Quaternion.LookRotation(-h.normal) * Quaternion.Euler(0f, 0f, 12f * Ease.Drift(all.Count, 3f))); g.transform.SetParent(h.transform, true); g.AddComponent<MeshFilter>().sharedMesh = mesh; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off; all.Add(g);
        }
        bool Ready()
        {
            if (mat) return true; var sh = Shader.Find("Universal Render Pipeline/Lit"); if (!sh) { var rp = GraphicsSettings.currentRenderPipeline; sh = rp ? rp.defaultShader : null; } if (!sh) return false; mat = new Material(sh) { name = "chalk", hideFlags = HideFlags.DontSave }; mat.SetColor("_BaseColor", new Color(.8f, .79f, .74f)); mat.SetFloat("_Smoothness", .05f); mat.SetFloat("_Cull", 0f);
            // down to the right, then up: short stroke, long stroke, thinner where the hand lifts
            Vector3 a = new(-.05f, .015f), b = new(-.012f, -.035f), c = new(.07f, .075f); mesh = new Mesh { name = "tick" }; Vector3 n1 = Vector3.Cross((b - a).normalized, Vector3.forward) * .006f, n2 = Vector3.Cross((c - b).normalized, Vector3.forward) * .007f;
            mesh.vertices = new[] { a - n1 * .6f, a + n1 * .6f, b + n1, b - n1, b - n2, b + n2, c + n2 * .35f, c - n2 * .35f }; mesh.normals = new[] { Vector3.back, Vector3.back, Vector3.back, Vector3.back, Vector3.back, Vector3.back, Vector3.back, Vector3.back }; mesh.triangles = new[] { 0, 1, 2, 0, 2, 3, 4, 5, 6, 4, 6, 7 }; return true;
        }
        public void Clear() { foreach (var g in all) if (g) UnityEngine.Object.Destroy(g); all.Clear(); }
        public void Dispose() { Clear(); if (mesh) UnityEngine.Object.Destroy(mesh); if (mat) UnityEngine.Object.Destroy(mat); }
    }
}
