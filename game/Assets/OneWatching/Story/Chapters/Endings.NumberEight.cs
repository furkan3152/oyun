using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
namespace OneWatching
{
    /// <summary>Number 8. He held still for everybody, and now he is very good at it. Six days later somebody comes because he had said so. The rule of the figures, seen from inside: while she looks at us nothing goes. Nothing here says that he is dead, and nothing says that he did it himself. He is in there and wants out.</summary>
    public sealed class EndNumberEight : Chapter
    {
        public override string Id => "end3"; public override int Order => 10;
        public override IEnumerable<Beat> Beats() { yield return new Beat { Id = Endings.NumberEight, Setup = Setup, Run = Run }; }

        static void Setup(StoryContext c)
        {
            c.Stage(new Stage { At = "main_doors", Yaw = 0f, View = ViewMode.Third, Light = LightPreset.Blackout, Music = MusicState.None, Live = false, Rec = false, Flashlight = false, Hud = false, Viewers = 1, Fade = 0f }); c.Allow(false, false, false, false, false, false);
        }
        const float Side = 3.1f;
        static async Awaitable Run(StoryContext c)
        {
            await c.Fade(1f, 0f); bool came = c.Get("night_text", RoofText.Fine) == "stage"; var d = FrontDoor.Set(c, plinth: false, broken: came); var p = G.Player; using var hold = c.Freeze("ending"); Kit.Unseen(c); p?.Teleport(d.P(0f, -14f), d.Yaw(0f)); G.UI?.Hud(false); G.World?.Despawn("plinth_doors"); G.World?.Despawn("door_plinth_8"); G.World?.Despawn("door_tag_8");

            // plinth 8 behind the front glass, and the one who stands on it. He is made like the others, and he is dressed
            var stand = Kit.Thing(c, "plinth_pose", d.P(Side, -0.52f), d.Yaw(0f), "window_plinth", "pedestal_8"); float top = 0.19f; if (stand && stand.GetComponentInChildren<Renderer>() is { } r0) top = r0.bounds.max.y - d.P(0f, 0f).y; Kit.Thing(c, "name_tag_8", d.P(Side - 0.36f, -0.12f, 0f), d.Yaw(0f), "window_tag"); Vector3 feet = d.P(Side, -0.5f, top);
            var me = G.Enemies?.SpawnMannequin("window_eight", feet, d.Yaw(0f), "stand", 8); if (me?.Transform) { me.Lethal = false; me.State = MannequinState.Prop; me.Transform.position = feet; c.OnLeave(() => G.Enemies?.Despawn("window_eight")); } await c.Frame();
            var head = me?.Transform ? DeathStage.Find(me.Transform, "Head") : null; Vector3 at = (head ? new Vector3(feet.x, head.position.y + 0.09f, feet.z) : feet + Vector3.up * 1.7f) + d.Out * 0.15f; var t = c.Shot(at, d.P(Side - 0.35f, 9f, 1.05f), 0f, 58f, false); var eye = new FixedEye(t, 22f, 12f, 20f); var holes = new EyeHoles(c); InTheGlass(c, d, at); var rack = Kit.Rack(c); var arm = me?.Transform ? rack.Add(me.Transform, true, DeathStage.Asset("Contestant_8"), true) : new Limb(null, true, null, false); arm.Lag = 0.045f; arm.Tremor = 0f;
            var film = Kit.Blinks(c, records: false);

            // two headlights across the lot, low. They stand there, and whoever sits behind them does not get out
            Vector3 across = d.P(Side + 9.9f, 52f); var car = new RoadCar(c, "car_mom", across, d.P(Side, -2f) - across, FrontDoor.Far); Vector3 low = across + Vector3.up * 0.62f; if (car.Real && !c.Speedrun) car.Sit(c.Person("mother", "mom", across, d.Yaw(180f))); PlanLamps.Set(FrontDoor.Far, 0.25f); int air = c.LoopAt("amb_outside", d.P(Side, 2.5f, 2f), 0.16f, 24f); c.Beside(async b => { while (true) { await b.Wait(1.7f, 5.2f); b.Sfx("drip", d.P(b.Roll("scene", -3f, 7f), 0.7f, 0.1f), 0.3f); } });

            if (c.Speedrun) { arm.At(at + d.Right * 0.235f + Vector3.down * 0.275f + d.Out * 0.37f, Vector3.up, d.In, 0.07f); c.Beside(async b => { while (true) { eye.Tick(b.Dt, 0.6f); holes.Look(eye.Share); await b.Frame(); } }); await c.Fade(0f, 0.3f); await c.Wait(3f); film.Dispose(); await c.Fade(1f, 0f); c.Hush(); Kit.Under("applause_endless_loop", 0.5f); return; }

            // the rule
            var hand = new RaisedHand(); bool sees = true, inside = true; float away = 0f, held = 0f; bool told = false; void Look(bool on) { sees = on; away = 0f; if (!on) hand.LooksAway(); if (told) { told = false; G.UI?.Prompt(null); } } c.OnLeave(() => { if (told) G.UI?.Prompt(null); });
            void Lift() { int n = hand.Raised; Vector3 w = n switch { 1 => new Vector3(0.21f, -0.47f, 0.33f), 2 => new Vector3(0.23f, -0.365f, 0.36f), _ => new Vector3(0.235f, -0.275f, 0.37f) }; arm.At(at + d.Right * w.x + Vector3.up * w.y + d.Out * w.z, Vector3.Lerp(d.Out * 0.8f + Vector3.up, Vector3.up, n / 3f), Vector3.Lerp(Vector3.up - d.Out * 0.2f, d.In, n / 3f), n switch { 1 => 0.42f, 2 => 0.24f, _ => 0.07f }); c.Sfx("mannequin_scrape", at + Vector3.down * 0.3f, 0.75f); c.S.Progress(); }
            Transform zoeAt = null; float bows = 0f; /* she is smaller than he on his stand: whoever cannot turn his head lets his eyes sink to her face when she is near */ c.Beside(async b => { while (true) { if (inside) { eye.Tick(b.Dt, 0.6f); float near = zoeAt ? Mathf.InverseLerp(3f, 1.1f, Vector3.ProjectOnPlane(zoeAt.position - at, Vector3.up).magnitude) : 0f; bows = Mathf.MoveTowards(bows, near, b.Dt * 0.5f); t.rotation *= Quaternion.Euler(Mathf.SmoothStep(0f, 13f, bows), 0f, 0f); holes.Look(eye.Share); away += b.Dt; held -= b.Dt; bool key = Kit.AnyKey(); if ((key || Kit.Bot && !sees && away > 1.4f) && hand.Press(sees)) { Lift(); if (told) { told = false; G.UI?.Prompt(null); } }
                else if (key && sees && !hand.Up && held <= 0f) { held = 1.1f; b.Sfx("mannequin_hand", at + Vector3.down * 0.4f, 0.35f, 0.7f); G.Player?.Shake(0.05f, 0.25f); } // while she looks nothing in here moves. It wants to
                if (!sees && !hand.Moved && !told && away > 1.2f && !Kit.Bot) { told = true; G.UI?.Prompt(StoryContext.T("e3_ui_02")); } } await b.Frame(); } });

            await c.Wait(1.4f); await c.Fade(0f, 2.2f); await c.Wait(9.5f);

            // ---- she comes, alone, with a roll of tape round her wrist
            var zoe = c.Person("zoe", "zoe", d.P(-3.4f, 2.6f), d.Yaw(90f)); if (zoe?.Transform) { c.S.Place("zoe", zoe.Transform); c.OnLeave(() => c.S.Place("zoe", null)); } var z = zoe?.Transform; zoeAt = z; var hers = new Phone(c, d, zoe, rack); var glass = c.S.Point("glass_eye", at, Quaternion.identity); var lot = c.S.Point("lot", low, Quaternion.identity); var paper = Sheet(c, out var strips); if (paper) paper.SetActive(false); if (Kit.Bone(z, HumanBodyBones.LeftHand) is { } wrist && wrist) Kit.Hang(Kit.Thing(c, "tape_roll", at, 0f, "zoe_tape"), wrist, Vector3.zero, wrist.rotation);
            var walks = Steps(c, z, 0.5f); await Kit.Walk(c, zoe, d.P(Side - 0.08f, 0.52f), 1.15f); walks.Dispose(); await Kit.Turn(c, z, at, 150f); await c.Wait(0.8f);
            Vector3 front = new(d.P(Side, 0.02f).x, at.y - 0.05f, d.P(Side, 0.02f).z), aside = d.P(Side - 0.62f, 0.02f, 1.52f); if (paper) { paper.SetActive(true); paper.transform.SetPositionAndRotation(front + d.Out * 0.2f + Vector3.down * 0.25f, Quaternion.LookRotation(d.In)); }
            hers.Both = false; Vector3 where = front + d.Out * 0.2f + Vector3.down * 0.25f; float smooth = 0f; var press = c.BesideUntil(async b => { while (true) { float s = Mathf.Sin(smooth) * 0.045f; hers.Left.At(where + d.Right * -0.1f + Vector3.up * (s - 0.06f) + d.Out * 0.02f, Vector3.up + d.Right * 0.2f, d.Out, 0.08f); hers.Right.At(where + d.Right * 0.1f + Vector3.up * (-s - 0.06f) + d.Out * 0.02f, Vector3.up - d.Right * 0.2f, d.Out, 0.08f); if (paper) paper.transform.position = where; await b.Frame(); } });
            async Awaitable Put(Vector3 to, float seconds) { Vector3 a = where; for (float s = 0f; s < seconds; s += c.Dt) { where = Vector3.Lerp(a, to, Mathf.SmoothStep(0f, 1f, s / seconds)); await c.Frame(); } where = to; }
            // for a moment there is only paper, seen from behind, and her hands
            await Put(front, 0.5f); Kit.Sfx(c, "paper_glass", "paper_slide", front, 0.6f); for (int i = 0; i < 2; i++) { Kit.Sfx(c, "tape_pull", "paper_slide", front, 0.7f, 1.5f); if (strips) strips.SetActive(true); for (float s = 0f; s < 1.5f; s += c.Dt) { smooth += c.Dt * 3.4f; await c.Frame(); } } await c.Wait(0.9f);
            // then she notices that somebody is standing there
            zoe?.LookAt(glass); c.Sfx("zoe_breath", at + d.Out * 0.6f, 0.5f); await c.Wait(0.7f); Kit.Sfx(c, "tape_pull", "paper_slide", front, 0.6f, 1.2f); await Put(front + d.Out * 0.12f, 0.25f); await Put(aside, 0.9f); Kit.Sfx(c, "paper_glass", "paper_slide", aside, 0.5f); await c.Wait(0.7f); press.Dispose(); hers.Left.Let(); hers.Right.Let(); await Kit.Slide(c, z, d.P(Side - 0.2f, 0.62f), null, 0.6f); await Kit.Turn(c, z, at, 150f);
            await c.Wait(1.2f); await c.Say("e3_zoe_01", 0f, 1f); await hers.To(c, Phone.Where.Up, 0.6f); await c.Wait(1.7f); await hers.To(c, Phone.Where.Down, 0.9f); await c.Wait(0.5f); await c.Say("e3_zoe_02", 0f, 0.9f); zoe?.Play("idle_fold_arms", 0.6f); await c.Say("e3_zoe_03", 0f, 1.8f);

            // ---- on the curb, back half to us
            Vector3 curb = d.P(Side - 1f, 2.75f); zoe?.LookAt(null); walks = Steps(c, z, 0.5f); await Kit.Walk(c, zoe, curb, 1f); walks.Dispose(); if (z) c.Beside(b => Kit.Slide(b, z, curb, d.Yaw(24f), 0.8f)); zoe?.Play("hide_curl", 0.8f); Kit.Sfx(c, "sit_curb", "cloth_move", curb, 0.6f); await c.Wait(1.2f); await hers.To(c, Phone.Where.Lap, 0.6f); hers.Video(true); await c.Wait(1.4f);
            await c.Say("e3_zoe_04", 0f, 0.9f); c.Sfx("ui_click", hers.At, 0.3f); await c.Wait(0.5f); c.S.Place("danny", hers.Point); await c.Say("e3_danny_04", 0f, 0.5f); c.S.Place("danny", null); await c.Say("e3_zoe_05", 0f, 0.3f);

            // first: she watches his video, and then not even that
            int was = hand.Raised; Look(false); await c.Until(() => hand.Raised > was, RaisedHand.Away[0]); Look(true); if (hand.Moved) { await c.Wait(1.3f); await c.Say("e3_zoe_06", 0f, 0.6f); } else await c.Wait(0.6f);
            hers.Video(false); await hers.To(c, Phone.Where.Down, 0.5f); zoe?.Play("idle", 0.7f); zoe?.LookAt(glass); await c.Wait(0.8f); await Kit.Turn(c, z, at, 170f); await c.Wait(hand.Moved ? 2f : 0.6f); walks = Steps(c, z, 0.55f); await Kit.Walk(c, zoe, d.P(Side - 0.26f, 0.6f), 0.85f); walks.Dispose(); await Kit.Turn(c, z, at, 150f); await c.Wait(2.2f);

            // second: she follows our look to the headlights
            zoe?.LookAt(lot); c.Beside(b => Kit.Turn(b, z, low, 110f)); await c.Wait(1f); was = hand.Raised; Look(false); float t0 = Time.time; await c.Say(came ? "e3_zoe_08" : "e3_zoe_07", 0f, 0.3f); await c.Until(() => hand.Raised > was, Mathf.Max(0.8f, RaisedHand.Away[1] - (Time.time - t0))); await c.Wait(0.7f); Look(true); zoe?.LookAt(glass); await Kit.Turn(c, z, at, 130f); await c.Wait(0.9f);
            if (hand.Moved) { PlanLamps.Set("zoe_phone", 0.7f); await hers.To(c, Phone.Where.Light, 0.7f); await c.Wait(0.8f); await c.Say("e3_zoe_09", 0f, 1.6f); await hers.To(c, Phone.Where.Down, 0.7f); PlanLamps.Set("zoe_phone", 0f); } else await c.Wait(1.2f);
            await c.Say("e3_zoe_10", 0f, 0.8f);

            // third: her sleeve
            zoe?.LookAt(null); was = hand.Raised; Look(false); c.Sfx("cloth_move", hers.Head, 0.6f); await hers.Sleeve(c, true, 0.4f); c.Sfx("zoe_breath", hers.Head, 0.7f); zoe?.Expression("cry"); await c.Until(() => hand.Up, RaisedHand.Away[2]); await hers.Sleeve(c, false, 0.4f); Look(true);
            // the last chance has passed. Whoever waits obediently asks all the same
            zoe?.LookAt(glass); if (!hand.Up) { await c.Wait(RaisedHand.ByItself - 1.6f); zoe?.LookAt(null); await c.Wait(1.6f); while (hand.Finish()) { Lift(); await c.Wait(0.62f); } zoe?.LookAt(glass); }
            await c.Wait(1.3f); await c.Say("e3_zoe_11", 0f, 0.15f); zoe?.Expression("sad"); hers.Red(true); c.Sfx("cam_rec_on", hers.At, 0.6f); PlanLamps.Set("zoe_phone", 1f); await hers.To(c, Phone.Where.Up, 0.28f); await c.Wait(0.3f); await c.Say("e3_zoe_12", 0f, 1.5f);

            // she turns her back to us, so that both of us fit into the picture
            zoe?.LookAt(null); hers.Mirror(at); await hers.To(c, Phone.Where.Down, 0.3f); if (z) c.Beside(b => Kit.Slide(b, z, d.P(Side - 0.34f, 0.5f), d.Yaw(6f), 0.9f)); await c.Wait(0.7f); await hers.To(c, Phone.Where.Both, 0.7f); await c.Wait(0.4f); await c.Say("e3_zoe_13", 0f, 0.2f);
            hers.Wave = true; c.Sfx("cloth_move", hers.Head, 0.4f); await c.Wait(0.8f); film.Dispose(); inside = false; c.Shot(at, hers.At + d.Right * 0.055f + Vector3.up * 0.056f, 3.4f, 10f, false); /* the little screen, and beside it the lights */ c.Beside(b => holes.Wide(b, 3f)); await c.Wait(4.6f);
            // one line under it that she does not read
            hers.Chat(StoryContext.T("e3_chat_03"), G.Lines != null && G.Lines.Has("e3_chat_03") ? G.Lines.Get("e3_chat_03").User : null); c.Sfx("ui_chat", hers.At, 0.35f); c.S.Progress(); await c.Wait(3.1f);
            await FrontDoor.Lamps(c, FrontDoor.Far, 0.25f, 1f, 0.7f); await c.Wait(1.3f); car.Run("small_car_idle", 0.05f, 1f); await car.Drive(c, d.P(6f, 17.5f), 1.6f, 0.5f, 1.5f, leaves: true);
            await c.Fade(1f, 0f); G.Audio?.StopLoop(air, 0.02f); c.Hush(); Kit.Under("applause_endless_loop", 0.5f);
        }
        static IDisposable Steps(StoryContext c, Transform who, float every) => c.BesideUntil(async b => { while (true) { await b.Wait(every); if (who) b.Sfx("foot_concrete", who.position, 0.32f, 1.12f); } });

        /// <summary>From inside: two painted holes. Only the eyes move, so it is the holes that wander.</summary>
        sealed class EyeHoles
        {
            readonly VisualElement mask;
            public EyeHoles(StoryContext c)
            {
                var s = new Slate(c, "eye_holes"); mask = Slate.Drawn(s.Root, -500f, -320f, 0f, 0f, (p, w, h) =>
                {
                    const float D = 340f, X = 452f, Y = 372f; Vector2 m = new(w * 0.5f, h * 0.5f); void Hole(float grow)
                    {
                        float rx = X + grow, ry = Y + grow; const int n = 90; float H(float x, bool top) { float a = Mathf.Abs(Mathf.Abs(x) - D) / rx, v = a >= 1f ? 0f : ry * Mathf.Sqrt(1f - a * a); return top && Mathf.Abs(x) < D ? Mathf.Max(v, ry * 0.93f) : v; }
                        for (int i = 0; i <= n; i++) { float x = Mathf.Lerp(-D - rx, D + rx, i / (float)n); var q = new Vector2(m.x + x, m.y - H(x, true) * (0.92f + 0.05f * Mathf.Sign(x) * x / 900f)); if (i == 0) p.MoveTo(q); else p.LineTo(q); } for (int i = n; i >= 0; i--) { float x = Mathf.Lerp(-D - rx, D + rx, i / (float)n); p.LineTo(new Vector2(m.x + x, m.y + H(x, false))); } p.ClosePath();
                    }
                    for (int i = 0; i < 6; i++) { p.fillColor = new Color(0.006f, 0.006f, 0.007f, i == 0 ? 1f : 0.3f); p.BeginPath(); p.MoveTo(Vector2.zero); p.LineTo(new Vector2(w, 0f)); p.LineTo(new Vector2(w, h)); p.LineTo(new Vector2(0f, h)); p.ClosePath(); Hole(18f - i * 9f); p.Fill(FillRule.OddEven); }
                    p.strokeColor = new Color(0.36f, 0.31f, 0.25f, 0.4f); p.lineWidth = 7f; p.BeginPath(); Hole(12f); p.Stroke(); p.strokeColor = new Color(0.07f, 0.05f, 0.045f, 0.8f); p.lineWidth = 3f; p.BeginPath(); Hole(4f); p.Stroke(); // the edge of the glaze, and the brush that went round it
                }); mask.style.right = -500f; mask.style.bottom = -320f;
            }
            public void Look(Vector2 share) => mask.style.translate = new Translate(-share.x * 210f, -share.y * 120f);
            public async Awaitable Wide(StoryContext c, float seconds) { for (float t = 0f; t < seconds; t += c.Dt) { float k = 1f + 1.6f * Mathf.SmoothStep(0f, 1f, t / seconds); mask.style.scale = new Scale(new Vector2(k, k)); await c.Frame(); } mask.style.display = DisplayStyle.None; }
        }

        /// <summary>Behind us in the hall stands an open crate, lined with foam, with a new stencil over the old one. It is only to be read in the glass, the wrong way round, and nobody ever mentions it.</summary>
        static void InTheGlass(StoryContext c, FrontDoor d, Vector3 eye)
        {
            Kit.Thing(c, "crate_open", d.P(1.55f, -3.7f), d.Yaw(12f), "window_crate"); var s = new Slate(c, "in_the_glass", 768, 512, Color.black); var r = s.Root; Color wood = new(0.36f, 0.25f, 0.15f), old = new(0.2f, 0.13f, 0.08f), ink = new(0.95f, 0.86f, 0.7f);
            Slate.Box(r, 0, 300, 768, 190, wood * 0.75f); for (int i = 1; i < 3; i++) Slate.Box(r, 0, 300 + i * 63, 768, 3, old); Slate.Box(r, 40, 306, 688, 40, new Color(0.16f, 0.17f, 0.19f)); // the case, and grey foam in it
            var lid = Slate.Box(r, 26, 24, 716, 262, wood); for (int i = 1; i < 4; i++) Slate.Box(lid, 0, i * 65, 716, 3, old); var words = StoryContext.T("e3_note_02").ToUpperInvariant(); int cut = words.IndexOf(':'); string a = cut > 0 ? words.Substring(0, cut + 1) : words, b = cut > 0 ? words.Substring(cut + 1).Trim() : "";
            Slate.Box(lid, 34, 54, 648, 150, old); Slate.Words(lid, a, 20, 50, 676, 62, ink, "thumb-tall", TextAnchor.UpperCenter); Slate.Words(lid, b, 20, 124, 676, 66, ink, "thumb-tall", TextAnchor.UpperCenter); foreach (float y in new[] { 88f, 164f }) Slate.Box(lid, 34, y, 648, 4, old); // the bridges of a stencil
            // as far in front of the glass as it stands behind it, seen on the pane itself
            Vector3 image = d.P(1.55f, 3.7f, 0.95f); float eyeOut = Vector3.Dot(eye - d.P(0f, 0f), d.Out), k = (0.045f - eyeOut) / (3.7f - eyeOut); var g = Kit.Ghost(c, "glass_crate", s.Picture, 1.5f * k, 1f * k, Color.white * 0.17f); if (g) { g.transform.SetPositionAndRotation(Vector3.Lerp(eye, image, k), Quaternion.LookRotation(d.Out)); g.transform.localScale = new Vector3(-1f, 1f, 1f); }
        }
        /// <summary>MISSING. Printed in a copy shop, with a lamp behind it. Its holder looks into the hall, so the print looks out.</summary>
        /// <param name="tape">four strips over its corners, which are not there until she pulls the first</param>
        static GameObject Sheet(StoryContext c, out GameObject tape)
        {
            tape = null; var real = Kit.Thing(c, "missing_sheet", Vector3.zero, 0f, "missing_real");
            if (real)
            {
                var hold = c.S.Point("missing_sheet", Vector3.zero, Quaternion.identity); real.transform.SetParent(hold, false); real.transform.localPosition = Vector3.zero; real.transform.localRotation = Quaternion.Euler(0f, 180f, 0f); if (Hinge.Part(real.transform, "tape") is { } t && t) { tape = t.gameObject; tape.SetActive(false); }
                foreach (var x in real.GetComponentsInChildren<Renderer>(true))
                {
                    if (tape && x.transform.IsChildOf(tape.transform)) continue; var ms = x.sharedMaterials;
                    for (int i = 0; i < ms.Length; i++) { var m = ms[i]; if (!m || !m.HasProperty("_EmissionColor")) continue; ms[i] = m = new Material(m) { name = m.name }; c.OnLeave(() => UnityEngine.Object.Destroy(m)); if (m.HasProperty("_EmissionMap") && m.HasProperty("_BaseMap")) m.SetTexture("_EmissionMap", m.GetTexture("_BaseMap")); if (m.HasProperty("_EmissionLayer")) m.SetFloat("_EmissionLayer", 2f); m.SetColor("_EmissionColor", new Color(0.45f, 0.39f, 0.29f)); }
                    x.sharedMaterials = ms;
                }
                return hold.gameObject;
            }
            var s = new Slate(c, "missing", 720, 1018, new Color(0.93f, 0.92f, 0.88f)); var r = s.Root; Color ink = new(0.07f, 0.07f, 0.075f); var lines = StoryContext.T("e3_note_01").Split('\n'); Slate.Words(r, lines[0], 0, 34, 720, 142, ink, "thumb-tall", TextAnchor.UpperCenter); Slate.Box(r, 170, 214, 380, 400, new Color(0.66f, 0.65f, 0.63f));
            Slate.Drawn(r, 170, 214, 380, 400, (p, w, h) => { p.fillColor = new Color(0.3f, 0.29f, 0.29f); p.BeginPath(); Slate.Oval(p, w * 0.5f, h * 0.4f, 78f, 104f); p.Fill(); p.BeginPath(); p.MoveTo(new Vector2(30f, h)); p.BezierCurveTo(new Vector2(46f, h * 0.7f), new Vector2(130f, h * 0.68f), new Vector2(w * 0.5f, h * 0.68f)); p.BezierCurveTo(new Vector2(w - 130f, h * 0.68f), new Vector2(w - 46f, h * 0.7f), new Vector2(w - 30f, h)); p.ClosePath(); p.Fill(); });
            float y = 640f; for (int i = 1; i < lines.Length; i++) { bool strong = i == 1 || i == lines.Length - 1; Slate.Words(r, lines[i], 40, y, 640, i == 1 ? 58 : 34, ink, strong ? "thumb-time-t" : null, TextAnchor.UpperCenter); y += i == 1 ? 86f : lines[i].Length > 40 ? 88f : 58f; }
            return Kit.Flat(c, "missing_sheet", s.Picture, 0.235f, 0.332f, true, new Color(0.5f, 0.43f, 0.32f));
        }

        /// <summary>Her phone, held sideways like everybody's, and the two arms that hold it.</summary>
        sealed class Phone
        {
            public enum Where { Down, /** in front of her face, at us */ Up, /** its screen lights our hand */ Light, Lap, /** at arm's length, both of us in it */ Both }
            readonly StoryContext c; readonly FrontDoor d; readonly ICharacter zoe; readonly Transform body; readonly Slate screen; readonly VisualElement video, live, chat; readonly Image picture; readonly Transform red; public readonly Limb Left, Right; public readonly Transform Point; Where from = Where.Down, to = Where.Down; float k = 1f, held; public bool Both = true, Wave; float sleeve; bool sleeved; Camera eye;
            public Vector3 At => body ? body.position : d.P(Side, 1f, 1.5f); public Vector3 Head => zoe?.Transform ? zoe.Transform.position + Vector3.up * 1.56f : d.P(Side, 0.6f, 1.56f);
            public Phone(StoryContext c, FrontDoor d, ICharacter zoe, DeathHands rack)
            {
                this.c = c; this.d = d; this.zoe = zoe; body = Kit.Plank(c, "zoe_phone", d.P(Side, 1f, -1f), Vector3.one, new Color(0.02f, 0.02f, 0.022f), 0.7f); body.localScale = new Vector3(0.163f, 0.079f, 0.009f); screen = new Slate(c, "zoe_screen", 1100, 520, new Color(0.02f, 0.02f, 0.025f)); var glass = Kit.Flat(c, "zoe_glass", screen.Picture, 0.155f, 0.0733f, true); if (glass) { glass.transform.SetParent(body, true); glass.transform.localPosition = Vector3.back * 0.52f; glass.transform.localRotation = Quaternion.identity; }
                var dot = Kit.Dot(c, "zoe_red", 0.0045f, new Color(1f, 0.06f, 0.04f) * 2.4f); red = dot.at; if (red) { red.SetParent(body, true); red.localPosition = new Vector3(-0.4f, 0.32f, 0.54f); red.localRotation = Quaternion.identity; red.gameObject.SetActive(false); } Point = c.S.Point("zoe_speaker", d.P(Side - 1f, 2.4f, 0.6f), Quaternion.identity); var r = screen.Root;
                video = Slate.Box(r, 0, 0, 1100, 520); Slate.Box(video, 0, 0, 760, 428, new Color(0.34f, 0.26f, 0.2f)); Slate.Box(video, 0, 428, 760, 6, new Color(0.3f, 0.3f, 0.32f)); Slate.Box(video, 0, 428, 330, 6, new Color(0.85f, 0.16f, 0.13f)); for (int i = 0; i < 5; i++) Slate.Box(video, 790, 20 + i * 98, 280, 76, new Color(0.13f, 0.13f, 0.14f)); video.style.display = DisplayStyle.None;
                live = Slate.Box(r, 0, 0, 1100, 520); picture = Slate.Show(live, null, 0, 0, 1100, 520); picture.style.scale = new Scale(new Vector2(-1f, 1f)); /* as every phone shows one's own face */ var eyeIcon = Slate.Box(live, 28, 26, 222, 50, new Color(0f, 0f, 0f, 0.5f)); eyeIcon.style.borderTopLeftRadius = eyeIcon.style.borderTopRightRadius = eyeIcon.style.borderBottomLeftRadius = eyeIcon.style.borderBottomRightRadius = 25f; Slate.Box(eyeIcon, 20, 18, 14, 14, new Color(0.95f, 0.15f, 0.12f)); Slate.Words(eyeIcon, StoryContext.T("c0_01_ui_04"), 48, 8, 172, 27, Color.white); chat = Slate.Box(live, 28, 420, 700, 70); live.style.display = DisplayStyle.None;
                var model = zoe?.Transform; var asset = DeathStage.Asset("Zoe"); Left = model ? rack.Add(model, false, asset) : new Limb(null, false, null, false); Right = model ? rack.Add(model, true, asset) : new Limb(null, true, null, false); c.Beside(Live);
            }
            // from her feet: right, up, forward; and the way the screen looks back
            (Vector3 at, Quaternion turn) Pose(Where w)
            {
                var z = zoe?.Transform; Vector3 o = z ? z.position : d.P(Side, 0.6f), f = z ? z.forward : d.In, r = z ? z.right : -d.Right; Vector3 P(float a, float u, float b) => o + r * a + Vector3.up * u + f * b; Vector3 face = P(0f, w == Where.Lap ? 0.86f : 1.58f, 0.06f), at = w switch { Where.Up => P(0.03f, 1.5f, 0.31f), Where.Light => P(0.16f, 1.44f, 0.3f), Where.Lap => P(0.08f, 0.62f, 0.34f), Where.Both => P(0.42f, 1.72f, 0.6f), _ => P(0.24f, 0.84f, 0.06f) };
                Vector3 look = w switch { Where.Down => f + Vector3.down * 0.4f, Where.Light => -f * 1f + Vector3.up * 0.1f, Where.Both => at - Vector3.Lerp(face, new Vector3(d.P(Side, -0.35f).x, 1.9f, d.P(Side, -0.35f).z), 0.55f), _ => at - face }; return (at, Quaternion.LookRotation(look) * (w == Where.Down ? Quaternion.Euler(0f, 0f, 82f) : Quaternion.identity));
            }
            async Awaitable Live(StoryContext b)
            {
                while (true)
                {
                    var (a, qa) = Pose(from); var (z, qz) = Pose(to); float e = Mathf.SmoothStep(0f, 1f, k); body.SetPositionAndRotation(Vector3.Lerp(a, z, e), Quaternion.Slerp(qa, qz, e)); Point.position = body.position; Vector3 up = body.up, back = body.forward, side = body.right;
                    if (Both)
                    {
                        bool two = to is Where.Up or Where.Lap; Vector3 grip = body.position - up * 0.075f + side * 0.05f + back * 0.03f; Right.At(grip, up * 0.9f + back * 0.15f - side * 0.25f, back, 0.5f);
                        if (sleeve > 0.01f && zoe?.Transform is { } q && q) { Vector3 eyes = Head + q.forward * 0.13f + Vector3.up * 0.04f; Left.At(eyes + q.right * Mathf.Lerp(-0.16f, 0.04f, sleeve) + q.up * 0.01f, q.right + Vector3.up * 0.15f, q.forward, 0.55f); } else if (Wave && zoe?.Transform is { } s && s) Left.At(s.position + s.right * -0.29f + Vector3.up * 1.33f + s.forward * 0.2f, Vector3.up, -s.forward, 0.08f); else if (two) Left.At(body.position - up * 0.07f - side * 0.06f + back * 0.03f, up * 0.9f + side * 0.3f, back, 0.5f); else Left.Let();
                    }
                    sleeve = Mathf.MoveTowards(sleeve, sleeved ? 1f : 0f, b.Dt * 2.6f); if (eye) { eye.transform.position = body.position - body.forward * 0.03f; } await b.Frame();
                }
            }
            public async Awaitable To(StoryContext b, Where w, float seconds) { Both = true; from = to; to = w; for (float t = 0f; t < seconds; t += b.Dt) { k = t / seconds; await b.Frame(); } k = 1f; }
            public async Awaitable Sleeve(StoryContext b, bool on, float seconds) { sleeved = on; await b.Wait(seconds); }
            public void Video(bool on) => video.style.display = on ? DisplayStyle.Flex : DisplayStyle.None; public void Red(bool on) { if (red) red.gameObject.SetActive(on); }
            /// <summary>The other lens. On her screen: a young woman and a figure, one hand up each.</summary>
            public void Mirror(Vector3 us) { live.style.display = DisplayStyle.Flex; Video(false); var l = Kit.Lens(c, "zoe_lens", 1100, 520, 38f); if (!l.eye) return; eye = l.eye; picture.image = l.picture; c.Beside(async b => { while (eye) { Vector3 mid = Vector3.Lerp(Head, us, 0.5f) + Vector3.down * 0.06f; eye.transform.rotation = Quaternion.LookRotation(mid - eye.transform.position); await b.Frame(); } }); }
            public void Chat(string text, string who) { chat.Clear(); var name = Slate.Words(chat, who ?? "", 0, 0, 700, 25, new Color(0.62f, 0.7f, 0.86f)); name.style.textShadow = new TextShadow { offset = new Vector2(0f, 2f), blurRadius = 4f, color = new Color(0f, 0f, 0f, 0.8f) }; var l = Slate.Words(chat, text, 0, 31, 700, 34, Color.white); l.style.textShadow = name.style.textShadow; }
        }
    }
}
