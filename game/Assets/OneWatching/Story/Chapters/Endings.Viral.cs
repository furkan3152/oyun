using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
namespace OneWatching
{
    /// <summary>Viral. He has filmed everything, so he films this. The same car, the same fists, the same words, three times. Whoever stops the picture while she speaks has been kind, and nobody tells him.</summary>
    public sealed class EndViral : Chapter
    {
        public override string Id => "end5"; public override int Order => 12;
        public override IEnumerable<Beat> Beats() { yield return new Beat { Id = Endings.Viral, Setup = Setup, Run = Run }; }

        static void Setup(StoryContext c)
        {
            c.Stage(new Stage { At = "main_doors", Yaw = 0f, View = ViewMode.Third, Light = LightPreset.Blackout, Music = MusicState.None, Live = true, Rec = true, Flashlight = false, Viewers = 0, Fade = 0.6f }); c.Viewers(0); c.Allow(false, false, false, false, false, false);
        }
        static async Awaitable Run(StoryContext c)
        {
            var d = FrontDoor.Set(c); var p = G.Player; using var hold = c.Freeze("ending"); Kit.Loose(c); Vector3 mark = d.P(0.36f, -1.7f); if (c.Loading || !c.Near(mark, 5f)) p?.Teleport(mark, d.Yaw(0f)); var eye = new Eye(c).Cut(d.Lens, d.P(0f, -0.4f, 1.15f), c.Loading ? 0f : 1.8f); var she = new MotherComes(c, d);
            if (c.Speedrun) { she.Here(d.P(-0.05f, -1.4f), d.Yaw(0f)); await c.Wait(3f); await c.Fade(1f, 0f); return; }
            var he = G.Enemies?.Peeky; void Yellow(int take, float side, float outside) { if (he == null) return; he.Appear(d.P(side, outside), d.Yaw(180f), PeekyState.Display); he.Lethal = false; he.EyesOn = false; he.LookAt(p?.Transform); if (take == 2) he.SetPose("idle_peek", 0f); } if (he != null) c.OnLeave(() => he.Vanish()); // what stands in the hall behind us is seen in the glass: just as far in front of it as it is behind

            // ---- take one. He is standing, the phone sideways, with both hands
            int outside = c.LoopAt("amb_outside", d.P(0f, 1.2f, 1.6f), 0.06f, 22f); await c.Stroll(mark, 0.9f); await Kit.Turn(c, p?.Transform, d.P(0.36f, 5f)); c.Anim("film_with_phone", 0.5f); PlanLamps.Set("danny_phone", 1f); await c.Wait(1.8f);
            c.Beside(async b => { int was = -1; for (float t = 0f; t < 24f; t += b.Dt) { int n = ViralCount.At(t); if (n != was) { was = n; b.Viewers(n, n > 1 ? 2.4f : 0f); if (n == 1) b.Sfx("cam_beep", null, 0.35f); } await b.Frame(); } });
            await she.Arrive(c); await she.Fists(c, "e6_mom_01", 9); await c.Wait(0.5f); await she.Break(c, true); d.Open(); G.Audio?.LoopParam(outside, 0.5f, 1f); await c.Wait(0.6f); she.Drop(c); Yellow(1, -4.6f, 0.4f + ThirdInThePicture.Behind(1, 9.6f));
            await she.Hug(c, p?.Transform ? p.Transform.position : mark, 0.5f); c.Anim("film_with_phone", 0.3f); c.Beside(b => Kit.Notes(b, mark + Vector3.up * 1.6f, 3, "box", null, 0.5f)); await c.Say("e6_mom_02", 0f, 0.5f); await c.Say("e5_take_danny_01", 0f, 0.6f);
            she.Mom?.Play("idle_casual", 0.5f); await c.Say("e5_take_mom_01", 0f, 0.4f); c.Beside(b => Kit.Turn(b, p?.Transform, eye.At, 120f)); await c.Say("e5_take_danny_02", 0f, 0.8f); await Kit.Walk(c, p?.Transform, d.P(0.75f, -2.45f), 0.8f, on => c.Anim("film_with_phone", 0.3f), face: false); await Kit.Turn(c, p?.Transform, she.Head);
            await c.Say("e5_take_danny_03", 0f, 0.4f); await c.Say("e5_take_mom_02", 0f, 0.3f); await c.Say("e5_take_danny_04"); await c.Wait(4f); await c.Say("e5_take_danny_05", 0f, 1.1f); await c.Say("e5_take_mom_03", 0f, 0.7f);
            // she goes out again. The handle lies on the ground, in the picture
            if (she.Mom?.Transform) await Kit.Turn(c, she.Mom.Transform, d.P(0.2f, 4f)); await Kit.Walk(c, she.Mom, d.P(0.32f, 1.7f), 1.1f); she.Off(false); c.Beside(b => Kit.Turn(b, she.Mom?.Transform, d.P(0.3f, -2f))); await c.Stroll(d.P(0.55f, -0.75f), 1.3f); c.Anim("push_door", 0.3f); d.Shut(1.1f); G.Audio?.LoopParam(outside, 0.1f, 1f); await c.Wait(1.3f); await c.Say("e5_take_danny_06", 0f, 0.4f);

            // ---- take two. The camera is off, and he waits for us with his thumb up
            c.Rec(false); c.Sfx("cam_rec_off"); await c.Stroll(d.P(0.95f, -1.55f), 1.1f); await Kit.Turn(c, p?.Transform, eye.At, 220f); c.Anim("film_with_phone", 0.4f); await c.Wait(0.4f); await c.Say("e5_danny_01"); bool rolling = await c.FilmPress(15f); if (!rolling) await c.Say("e5_take_danny_11", 0f, 0.3f);
            await c.Fade(1f, 0f); Yellow(2, -3.2f, 0.2f + ThirdInThePicture.Behind(2, 9.6f)); eye.Cut(d.P(0.3f, -3.9f, 2.55f), d.P(-0.1f, 0f, 1.25f)); she.Mom?.Teleport(d.P(0.25f, 0.55f), d.Yaw(180f)); p?.Teleport(d.P(1.15f, -1.35f), d.Yaw(-28f)); c.Rec(true); if (rolling) c.Sfx("cam_rec_on"); await c.Wait(0.18f); await c.Fade(0f, 0.05f); await c.Wait(0.9f);
            // she reads it like a sentence from a card
            await she.Fists(c, "e5_take_mom_04", 4, tired: true); await c.Wait(0.8f); await c.Say("e5_take_danny_07", 0f, 0.5f); she.Mom?.Expression("pain"); await c.Say("e5_take_mom_05", 0f, 1.1f); she.Mom?.Expression("tired"); await c.Say("e5_take_danny_08", 0f, 1.6f); for (int i = 0; i < 4; i++) { Kit.Sfx(c, "fist_glass", "glass_knuckles", d.P(0.3f, 0.04f, 1.5f), 0.95f, 0.62f); await c.Wait(i == 2 ? 0.5f : 0.27f); } await c.Wait(1.1f);

            await Three(c, d, she, he, eye);
        }

        // ---- take three. He turns her to her own headlights, so that the dark hall is behind her
        static async Awaitable Three(StoryContext c, FrontDoor d, MotherComes she, IPeeky he, Eye eye)
        {
            var p = G.Player; await c.Fade(1f, 0f); c.Sfx("cam_beep", null, 0.3f); d.Open(FrontDoor.Gap, 0f); Vector3 hers = d.P(-0.12f, -1.5f), his = d.P(0.62f, -1.02f); she.Mom?.Teleport(hers, d.Yaw(0f)); she.Mom?.Play("idle_casual", 0f); p?.Teleport(his, Quaternion.LookRotation(hers - his).eulerAngles.y);
            if (he != null) { he.Appear(hers + d.In * ThirdInThePicture.Behind(3, 9.6f) + d.Right * 0.28f, d.Yaw(0f), PeekyState.Display); he.Lethal = false; he.EyesOn = false; he.LookAt(null); } eye.Cut(d.P(-0.35f, 0.62f, 2.5f), hers + Vector3.up * 1.3f, 0f, 44f); var follow = c.BesideUntil(b => eye.Follow(b, () => Vector3.Lerp(she.Head, hers + Vector3.up * 1.2f, 0.35f), 3f)); await c.Fade(0f, 0.08f);
            await c.Wait(0.7f); c.Beside(b => Kit.Slide(b, she.Mom?.Transform, hers, d.Yaw(-6f), 1.2f)); c.Anim("idle", 0.4f); await c.Say("e5_take_danny_09", 0f, 0.8f); await Kit.Turn(c, p?.Transform, eye.At, 170f, 1.2f); c.Anim("film_with_phone", 0.4f);

            // we do as we are told
            c.Beside(b => b.Say("e5_take_danny_12")); await c.Wait(0.55f); await Down(2.06f, 0.95f); await c.Wait(0.35f); await Down(1.6f, 1f); async Awaitable Down(float height, float seconds) { var t = eye.T; if (!t) return; Vector3 a = t.position; for (float s = 0f; s < seconds + PictureSinks.Late; s += c.Dt) { t.position = new Vector3(a.x, PictureSinks.At(s, a.y, height, seconds), a.z); await c.Frame(); } }
            await c.Wait(1.3f); var lens = c.S.Point("lens", eye.At, Quaternion.identity); she.Mom?.LookAt(lens); she.Mom?.Expression("tired"); await c.Wait(1.2f); she.Mom?.Expression("smile"); // here, once in the whole game, one sees her face

            bool dark = false; int n = c.S.FilmPresses; var kind = c.BesideUntil(async b => { using var button = TouchOffers.Also(GameAction.Film); await b.Until(() => b.S.FilmPresses != n); dark = true; b.Sfx("cam_rec_off"); b.Rec(false); await b.Fade(1f, 0.05f); });
            await c.Say("e5_take_mom_06", 0f, 0.9f); var thumb = new Slate(c, "thumb"); float over = 0f; var skin = Thumb(thumb, () => over); c.Anim("tap_camera", 0.5f); for (float t = 0f; t < 0.7f; t += c.Dt) { over = Mathf.SmoothStep(0f, 1f, t / 0.7f); skin.MarkDirtyRepaint(); await c.Frame(); } over = 1f; skin.MarkDirtyRepaint(); if (!dark) c.Rec(false); // the light. Only the light
            Kit.Sfx(c, "thumb_on_plastic", "glass_tap", eye.At, 0.25f, 1.6f); await c.Wait(0.5f); await c.Say("e8_mom_01", 0f, 0.4f); await c.Say("e8_danny_01", 0f, 0.8f); she.Mom?.Expression("neutral"); she.Mom?.LookAt(null);
            // so she stops acting. The hand that puts her collar straight comes out of the dark, and she thinks it is his
            Vector3 close = hers + d.Right * 0.36f + d.Out * 0.1f; c.Beside(b => Kit.Slide(b, p?.Transform, close, Quaternion.LookRotation(hers - close).eulerAngles.y, 0.9f)); Kit.Act(c, "forehead", "idle_casual", 0.5f); she.Mom?.Expression("tired"); await c.Wait(1f); Vector3 collar = hers + Vector3.up * 1.42f + d.In * 0.08f + d.Right * 0.1f; c.Beside(async b => { await b.Wait(1.1f); if (he != null) { he.Care("curtain", collar, 3.4f); } b.Sfx("cloth_move", collar, 0.45f, 0.9f); await b.Wait(1.5f); b.Sfx("cloth_move", collar, 0.3f, 1.1f); }); await c.Say("e5_take_mom_07", 0f, 1f);
            var wall = new VideoWall(); c.OnLeave(wall.Unused); if (!dark) c.Beside(b => wall.Record(b, 2f)); Vector3 step = close + d.Out * 0.32f + d.Right * 0.34f; c.Beside(b => Kit.Slide(b, p?.Transform, step, Quaternion.LookRotation(eye.At - step).eulerAngles.y, 0.8f)); await c.Wait(1.15f); c.Anim("look_at_camera", 0.3f); await c.Wait(0.4f); await c.Say("e5_take_danny_10", 0f, 0.55f); kind.Dispose();

            // applause, warm and huge. The picture stands still on her face
            c.Sfx("applause_big", null, 1f); int roar = c.Loop("applause_loop", G.Player?.Cam ? G.Player.Cam.transform : null, 0.95f, 60f); var face = G.Player?.Cam ? G.Player.Cam.WorldToViewportPoint(she.Head) : new Vector3(0.5f, 0.6f, 1f); RenderTexture still = null; if (!dark) { still = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32) { name = "her face" }; still.Create(); var mine = still; c.OnLeave(() => { mine.Release(); UnityEngine.Object.Destroy(mine); }); if (!Kit.Grab(still)) still = null; }
            thumb.Dispose(); follow.Dispose(); c.Live(false); c.Rec(false); await Upload(c, still, face, dark, roar); if (!dark && wall.Count > 0) c.CreditsOver(wall.Play()); else wall.Dispose();
        }
        /// <summary>The edge of a thumb in the corner where the red light is. There is dried blood under the nail.</summary>
        static VisualElement Thumb(Slate s, Func<float> over) => Slate.Drawn(s.Root, 0f, 0f, 0f, 0f, (p, w, h) =>
        {
            float k = over(); Vector2 at = new(w + 60f - 95f * k, -150f + 130f * k); for (int i = 7; i >= 0; i--) { p.fillColor = new Color(0.2f, 0.11f, 0.075f, i == 0 ? 0.96f : 0.1f); p.BeginPath(); Slate.Oval(p, at.x, at.y, 250f + i * 9f, 150f + i * 9f, -0.62f); p.Fill(); }
            if (Kit.Reduced) return; for (int i = 4; i >= 0; i--) { p.fillColor = new Color(0.1f, 0.012f, 0.01f, i == 0 ? 0.75f : 0.12f); p.BeginPath(); Slate.Oval(p, at.x - 150f, at.y + 96f, 62f + i * 5f, 17f + i * 5f, -0.62f); p.Fill(); }
        });

        /// <summary>What becomes of it: a red circle, a title, a number, and people who wonder who plays the mother.</summary>
        static async Awaitable Upload(StoryContext c, Texture still, Vector3 face, bool dark, int roar)
        {
            var s = new Slate(c, "upload"); var root = s.Root; float full = root.resolvedStyle.width is var rw && rw > 100f ? rw : 1920f; var page = Slate.Box(root, 0f, 0f, 0f, 0f, new Color(0.955f, 0.953f, 0.945f)); page.style.right = 0f; page.style.bottom = 0f; page.style.opacity = 0f; Color ink = new(0.09f, 0.085f, 0.08f), dim = new(0.43f, 0.42f, 0.41f);
            const float w = 1180f, h = 664f; float left = Mathf.Max(60f, (full - 1780f) * 0.5f), top = 96f; var frame = Slate.Box(root, 0f, 0f, full, 1080f, Color.black); frame.style.overflow = Overflow.Hidden; if (still) { var pic = Slate.Show(frame, still, 0f, 0f, 0f, 0f); pic.style.right = 0f; pic.style.bottom = 0f; }
            float ring = 0f; var red = Slate.Drawn(frame, 0f, 0f, 0f, 0f, (p, fw, fh) => Slate.Ring(p, fw * (dark ? 0.5f : Mathf.Clamp(face.x, 0.2f, 0.8f)), fh * (dark ? 0.52f : 1f - Mathf.Clamp(face.y, 0.3f, 0.75f)), fh * 0.2f, ring)); await c.Fade(0f, 0f); await c.Wait(1.7f);
            Kit.Sfx(c, "marker_circle", "ui_thumbnail", G.Player?.EyePos ?? Vector3.zero, 0.8f); for (float t = 0f; t < 0.7f; t += c.Dt) { ring = t / 0.7f; red.MarkDirtyRepaint(); await c.Frame(); } ring = 1f; red.MarkDirtyRepaint(); await c.Wait(1.1f);
            for (float t = 0f; t < 0.8f; t += c.Dt) { float k = Mathf.SmoothStep(0f, 1f, t / 0.8f); page.style.opacity = k; Put(k); await c.Frame(); } page.style.opacity = 1f; Put(1f); void Put(float k) { frame.style.left = left * k; frame.style.top = top * k; frame.style.width = Mathf.Lerp(full, w, k); frame.style.height = Mathf.Lerp(1080f, h, k); red.MarkDirtyRepaint(); }
            Slate.Words(root, StoryContext.T(dark ? "e5_ui_05" : "e5_ui_04"), left, top + h + 26f, w - 190f, 38f, ink); Slate.Words(root, StoryContext.T(dark ? "e5_ui_06" : c.NG ? "e5_ui_03" : "e5_ui_02"), left, top + h + 128f, w, 27f, dim); var save = Slate.Box(root, left + w - 166f, top + h + 30f, 166f, 46f, new Color(0.89f, 0.885f, 0.87f)); save.style.borderTopLeftRadius = save.style.borderTopRightRadius = save.style.borderBottomLeftRadius = save.style.borderBottomRightRadius = 23f; Slate.Words(save, StoryContext.T("death_save"), 0f, 11f, 166f, 19f, ink, null, TextAnchor.UpperCenter);
            await c.Wait(2f); float y = top, x = left + w + 44f, wide = Mathf.Min(556f, full - x - 40f); void Comment(string id) { string who = G.Lines != null && G.Lines.Has(id) ? G.Lines.Get(id).User : null; var dot = Slate.Box(root, x, y + 4f, 44f, 44f, new Color(0.79f, 0.78f, 0.755f)); dot.style.borderTopLeftRadius = dot.style.borderTopRightRadius = dot.style.borderBottomLeftRadius = dot.style.borderBottomRightRadius = 22f; Slate.Words(root, who ?? "", x + 60f, y, wide - 60f, 19f, dim); Slate.Words(root, StoryContext.T(id), x + 60f, y + 26f, wide - 60f, 25f, ink); c.Sfx("ui_chat", null, 0.35f); y += 134f; }
            foreach (var id in new[] { "e5_chat_01", "e5_chat_04", "e5_chat_07", dark ? "e5_chat_06" : "e5_chat_02" }) { Comment(id); await c.Wait(2.7f); }
            // it stops as if somebody had cut it. One more
            c.Sfx("applause_cut"); G.Audio?.StopLoop(roar, 0.02f); await c.Wait(1.8f); Comment("e5_chat_03"); await c.Wait(5f); await c.Fade(1f, 0f); Kit.Under("amb_pc_fan", 0.3f); // somewhere somebody watches this at home
        }

        /// <summary>The credits run over a wall of screens with the same two seconds on it, each a little out of time. It outlives the scene and ends with the menu.</summary>
        sealed class VideoWall
        {
            const int W = 320, H = 180, Side = 6; const float Every = 0.125f; readonly List<RenderTexture> frames = new(); RenderTexture wall; bool over, plays; public int Count => frames.Count; /** nobody has shown it: the scene was left before its end */ public void Unused() { if (!plays) Dispose(); }
            public async Awaitable Record(StoryContext c, float seconds) { for (float t = 0f; t < seconds; t += Every) { if (frames.Count > 0 && !UnityEngine.Rendering.OnDemandRendering.willCurrentFrameRender) { await c.Wait(Every); continue; } /* a frame that is not drawn sends nothing off: see ExtraView */ var rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32) { name = "wall" }; rt.Create(); if (!Kit.Grab(rt)) { rt.Release(); UnityEngine.Object.Destroy(rt); return; } frames.Add(rt); await c.Wait(Every); } }
            public Texture Play()
            {
                plays = true;                 if ((SystemInfo.copyTextureSupport & UnityEngine.Rendering.CopyTextureSupport.Basic) == 0) { Texture one = frames[^1]; Ev.MenuEntered += Dispose; return one; }
                wall = new RenderTexture(W * Side, H * Side, 0, RenderTextureFormat.ARGB32) { name = "video wall" }; wall.Create(); Ev.MenuEntered += Dispose; Go(); return wall;
            }
            async void Go()
            {
                try { for (int f = 0; !over && wall; f++) { for (int i = 0; i < Side * Side; i++) { int late = i * 7 % 11 + i / Side; Graphics.CopyTexture(frames[(f + late) % frames.Count], 0, 0, 0, 0, W, H, wall, 0, 0, i % Side * W, i / Side * H); } for (float t = 0f; t < Every; t += Time.unscaledDeltaTime) await Awaitable.NextFrameAsync(Application.exitCancellationToken); } }
                catch (Exception e) { if (!Application.exitCancellationToken.IsCancellationRequested) Debug.LogException(e); }
            }
            public void Dispose() { over = true; Ev.MenuEntered -= Dispose; foreach (var f in frames) { f.Release(); UnityEngine.Object.Destroy(f); } frames.Clear(); if (wall) { wall.Release(); UnityEngine.Object.Destroy(wall); } wall = null; }
        }
    }
}
