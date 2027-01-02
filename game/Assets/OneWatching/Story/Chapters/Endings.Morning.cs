using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
namespace OneWatching
{
    /// <summary>Morning. He has answered her all night. So he can ask, and so she comes, although she promised not to.</summary>
    public sealed class EndMorning : Chapter
    {
        /** the officers listen for it: he did not reach the lens, somebody had stopped the picture */ public const string Stopped = "morning_stopped";
        public override string Id => "end6"; public override int Order => 13;
        public override IEnumerable<Beat> Beats() { yield return new Beat { Id = Endings.Morning, Setup = Setup, Run = Run }; }

        static void Setup(StoryContext c)
        {
            c.Set(Stopped, false); c.Stage(new Stage { At = "main_doors", Yaw = 0f, View = ViewMode.Third, Light = LightPreset.Blackout, Music = MusicState.None, Live = true, Rec = true, Flashlight = false, Viewers = 0, Fade = 0.6f }); c.Viewers(0); c.Allow(false, false, false, false, false, false);
        }
        static async Awaitable Run(StoryContext c)
        {
            var d = FrontDoor.Set(c); var p = G.Player; using var hold = c.Freeze("ending"); Kit.Loose(c);
            // seen from the lens: the edge of the leaf, then she behind the glass, then he. He stands beside her and not in front of her, half turned to her, so that both have a face
            Vector3 mark = d.P(1.25f, -0.32f), both = d.P(0.5f, -0.2f, 1.2f); if (c.Loading || !c.Near(mark, 5f)) p?.Teleport(d.Stand, d.Yaw(0f)); /* a metre nearer than in the other endings and half a metre further to the right: this one is about two faces */ var eye = new Eye(c).Cut(d.P(0.15f, -3.6f, 2.7f), both, c.Loading ? 0f : 1.8f); c.Beside(b => FrontDoor.Daybreak(b, 130f));
            if (c.Speedrun) { await c.Wait(3f); await c.Fade(1f, 0f); return; }
            int outside = c.LoopAt("amb_outside", d.P(0f, 1.2f, 1.6f), 0.06f, 22f); var film = Kit.Blinks(c); var she = new MotherComes(c, d);

            // nobody is watching. Beside the nought somebody writes, and it never becomes a message: she has put the phone on the seat and drives
            var writes = c.BesideUntil(async b => { while (true) { b.Typing(3.4f); await b.Wait(4.6f); } }); await c.Wait(2.2f); await c.Stroll(mark, 0.9f); c.Beside(b => Kit.Turn(b, p?.Transform, d.P(0.3f, 4f))); await c.Wait(2.4f);

            // the thing in the hall comes out of the dark as far as the light goes
            var he = G.Enemies?.Peeky; if (he != null) { he.Appear(d.P(0.7f, -15f), d.Yaw(0f), PeekyState.Display); he.Lethal = false; he.EyesOn = false; he.LookAt(null); c.OnLeave(() => he.Vanish()); }
            c.Beside(async b => { await b.Wait(1.1f); await FrontDoor.Lamps(b, "doors_back", 0f, 1f, 2.1f); }); await she.Arrive(c); c.Beside(b => Kit.Turn(b, p?.Transform, d.P(0.42f, 0.52f), 150f)); if (p?.Transform) she.Mom?.LookAt(Kit.Bone(p.Transform, HumanBodyBones.Head) ?? p.Transform); writes.Dispose(); she.Mom?.Expression("fear"); await she.Fists(c, "e6_mom_01", 9);
            he?.LeadTo(d.P(0.7f, -11.2f)); await eye.Glide(c, eye.At, d.P(0.7f, -11.4f, 1.35f), 1.5f); await c.Until(() => he?.Transform == null || Vector3.Distance(he.Transform.position, d.P(0.7f, -11.2f, 0f)) < 0.5f, 3.5f);
            if (he != null) { he.State = PeekyState.Display; he.LookAt(null); he.SetPose("idle", 0.6f); } c.Sfx("peeky_step_soft", d.P(0.7f, -11.2f), 0.5f); await c.Wait(2.8f); await eye.Glide(c, eye.At, both, 1.4f);

            // all night it was moving that has killed him
            await c.Wait(0.8f); var again = c.BesideUntil(async b => { while (true) { await b.Wait(4.5f); Kit.Act(she.Mom, "pound_glass", "push_door_locked", 0.2f); for (int i = 0; i < 3; i++) { Kit.Sfx(b, "fist_glass", "glass_knuckles", d.P(0.55f, 0.04f, 1.45f), 0.7f, 0.62f); await b.Wait(0.26f); } she.Mom?.Play("idle_scared", 0.3f); } });
            await Kit.Press(c, "e6_ui_02", 15f); again.Dispose(); c.Anim("tap_glass", 0.4f); await c.Wait(0.75f); Vector3 knock = d.P(0.95f, -0.04f, 1.4f); c.Sfx("glass_knuckles", knock, 0.55f, 1f); await c.Wait(0.42f); c.Sfx("glass_knuckles", knock, 0.6f, 0.98f); await c.Wait(0.9f); she.Mom?.SetPose("knock", 0.5f); Kit.Sfx(c, "palm_glass", "glass_tap", d.P(0.6f, 0.04f, 1.4f), 0.5f, 0.75f); await c.Wait(2.4f);
            c.Anim("idle", 0.5f); c.Beside(async b => { await b.Wait(1.6f); await Kit.Walk(b, p?.Transform, d.P(0.55f, -1.75f), 0.8f, on => b.Anim(on ? "walk" : "idle", 0.3f), face: false); }); she.Mom?.LookAt(null); await she.Break(c, true);
            d.Open(); c.Beside(async b => { for (float t = 0f; t < 2.4f; t += b.Dt) { G.Audio?.LoopParam(outside, Mathf.Lerp(0.06f, 0.6f, t / 2.4f), 1f); await b.Frame(); } }); she.Mom?.Expression("sad"); await c.Say("e6_mom_05", 0f, 0.5f); c.Anim("cry_on"); await c.Say("e6_danny_03", 0f, 0.3f); she.Mom?.Expression("tears"); she.Drop(c);

            // the fourth note. It is the first time that this sentence belongs to somebody else
            Vector3 him = p?.Transform ? p.Transform.position : mark; await she.Hug(c, him, 1.5f); c.Beside(b => Kit.Notes(b, him + Vector3.up * 1.6f, 4, "box", "piano", 0.55f)); await c.Wait(0.6f); she.Mom?.Expression("cry"); await c.Say("e6_mom_02", 0f, 3.2f); c.Anim("cry_on");
            Kit.Act(she.Mom, "take_his_hand", "idle_casual", 0.8f); await c.Wait(0.5f); Kit.Act(c, "hand_given", "check_phone", 0.6f); await c.Wait(0.9f); Kit.Sfx(c, "fingers_fold", "cloth_move", him + Vector3.up, 0.35f, 1.2f); await c.Wait(2.6f); c.Anim("idle", 0.6f); await c.Say("e6_danny_01", 0f, 0.8f);
            /* to his side, or from here he would hide her */ Vector3 by = him - d.Right * 0.46f + d.Out * 0.06f; c.Beside(b => Kit.Turn(b, p?.Transform, by, 90f)); await Kit.Walk(c, she.Mom, by, 0.7f, "walk", "idle_casual"); await Kit.Turn(c, she.Mom?.Transform, him, 200f); var coat = Kit.Thing(c, "coat_mom", him + Vector3.up, 0f, "coat_mom"); if (coat) { Kit.Hang(coat, Kit.Bone(p?.Transform, HumanBodyBones.UpperChest) ?? p?.Transform, Vector3.zero, p.Transform.rotation); if (she.Mom?.Transform) foreach (var r in she.Mom.Transform.GetComponentsInChildren<Renderer>(true)) if (r.name == "Mom_Coat") r.enabled = false; /* there is one coat: now he wears it */ } Kit.Act(she.Mom, "coat_on_him", "talk_casual", 0.5f); c.Sfx("cloth_move", him + Vector3.up * 1.2f, 0.7f); she.Mom?.Expression("tears"); await c.Say("e6_mom_06", 0f, 0.6f); c.Anim("cry_on"); await c.Say("e6_danny_04", 0f, 0.7f); c.Sfx("cloth_move", him + Vector3.up * 1.2f, 0.7f); await c.Say("e6_mom_08", 0f, 1.4f);
            var lens = c.S.Point("lens", eye.At, Quaternion.identity); she.Mom?.LookAt(lens); she.Mom?.Expression("sad"); Kit.Act(she.Mom, "hand_to_hair", "idle_scared", 0.6f); await c.Wait(1f); await c.Say("e6_mom_09", 0f, 1.2f);

            // he comes to us, and he is not afraid of us. And the picture comes down to him
            film.Dispose(); using var button = TouchOffers.Also(GameAction.Film); int presses = c.S.FilmPresses; bool Stop() => c.S.FilmPresses != presses; Vector3 near = d.P(0.17f, -3.02f); await Kit.Walk(c, p?.Transform, near, 1.05f, on => c.Anim(on ? "walk" : "look_at_camera", 0.35f)); await Kit.Turn(c, p?.Transform, eye.At + d.In * 0.4f, 160f, 0.8f);
            Vector3 Face() { var h = Kit.Bone(p?.Transform, HumanBodyBones.Head); return h ? h.position + Vector3.up * 0.05f : near + Vector3.up * 1.7f; } c.Beside(b => eye.Sink(b, 1.9f, Face, 1.6f)); await c.Wait(0.05f); c.SayOver("e6_danny_05"); bool stopped = await c.Until(Stop, 4.4f);
            if (!stopped) { c.SayOver("e6_danny_06"); stopped = await c.Until(Stop, 1.1f); }
            var veil = new Slate(c, "palm"); if (stopped) { c.Set(Stopped, true); G.Game?.Keep(Stopped); c.Sfx("cam_rec_off"); Slate.Box(veil.Root, 0, 0, 4000, 2000, Color.black); } else await Palm(c, veil); c.Hush(); c.Rec(false); await InTheDark(c, d, she, veil);
        }
        /// <summary>His palm: headlights, red through the fingers, the edge of the bandage. In c4.92 his father did exactly this.</summary>
        static async Awaitable Palm(StoryContext c, Slate s)
        {
            c.Anim("tap_camera", 0.5f); await c.Wait(0.45f); float close = 0f; var hand = Slate.Drawn(s.Root, -200f, 0f, 2700f, 1500f, (p, w, h) =>
            {
                void Fill(Color col, Action path) { p.fillColor = col; p.BeginPath(); path(); p.Fill(); } Fill(new Color(0.045f, 0.008f, 0.006f), () => { p.MoveTo(Vector2.zero); p.LineTo(new Vector2(w, 0)); p.LineTo(new Vector2(w, h)); p.LineTo(new Vector2(0, h)); p.ClosePath(); });
                for (int i = 0; i < 4; i++) { float x = 560f + i * 430f + (i == 0 ? -60f : 0f), wide = Mathf.Lerp(46f, 7f, close) * (1f - i * 0.12f), lean = (i - 1.4f) * 46f, foot = 760f + 60f * Mathf.Sin(i * 1.9f); for (int g = 3; g >= 0; g--) { float k = 1f + g * 1.5f; Fill(new Color(0.92f, 0.2f + 0.28f * (g == 0 ? 1f : 0f), 0.08f, (g == 0 ? 0.95f : 0.13f) * (1f - close * 0.55f)), () => { p.MoveTo(new Vector2(x + lean - wide * k * 0.5f, 0)); p.BezierCurveTo(new Vector2(x + lean * 0.6f - wide * k * 0.5f, foot * 0.4f), new Vector2(x - wide * k * 0.4f, foot * 0.8f), new Vector2(x, foot + g * 26f)); p.BezierCurveTo(new Vector2(x + wide * k * 0.4f, foot * 0.8f), new Vector2(x + lean * 0.6f + wide * k * 0.5f, foot * 0.4f), new Vector2(x + lean + wide * k * 0.5f, 0)); p.ClosePath(); }); } }
                Fill(new Color(0.3f, 0.045f, 0.03f, 0.35f * (1f - close)), () => Slate.Oval(p, w * 0.5f, h * 0.5f, 620f, 330f, 0.2f)); // skin that lets the light through
                Fill(new Color(0.42f, 0.36f, 0.31f, 0.85f - close * 0.5f), () => { p.MoveTo(new Vector2(0, 910)); p.BezierCurveTo(new Vector2(700, 838), new Vector2(1500, 860), new Vector2(w, 978)); p.LineTo(new Vector2(w, h)); p.LineTo(new Vector2(0, h)); p.ClosePath(); }); p.strokeColor = new Color(0.2f, 0.16f, 0.13f, 0.5f - close * 0.3f); p.lineWidth = 4f; for (int i = 0; i < 3; i++) { p.BeginPath(); p.MoveTo(new Vector2(0, 950 + i * 40)); p.BezierCurveTo(new Vector2(700, 884 + i * 40), new Vector2(1500, 902 + i * 42), new Vector2(w, 1016 + i * 40)); p.Stroke(); }
            });
            for (float t = 0f; t < 0.62f; t += c.Dt) { float k = 1f - Mathf.SmoothStep(0f, 1f, t / 0.62f); hand.style.translate = new Translate(0f, k * 1300f); await c.Frame(); } hand.style.translate = new Translate(0f, 0f); Kit.Sfx(c, "palm_lens", "cloth_move", G.Player?.EyePos ?? Vector3.zero, 0.8f, 0.7f);
            for (float t = 0f; t < 1.5f; t += c.Dt) { close = Mathf.SmoothStep(0f, 1f, t / 1.5f); hand.MarkDirtyRepaint(); await c.Frame(); } var black = Slate.Box(s.Root, 0, 0, 4000, 2000, Color.black); black.style.opacity = 0f; for (float t = 0f; t < 0.7f; t += c.Dt) { black.style.opacity = t / 0.7f; await c.Frame(); } black.style.opacity = 1f;
        }
        /// <summary>Black, sound only, outdoors, a quarter of a minute: her last sentence, the doors of the car and the nought lie over one another. The nought stays for four seconds. Then that goes too.</summary>
        static async Awaitable InTheDark(StoryContext c, FrontDoor d, MotherComes she, Slate black)
        {
            c.Live(false); var none = Slate.Words(black.Root, StoryContext.T("e6_ui_01"), 0f, 520f, 1920f, 34f, new Color(0.86f, 0.86f, 0.86f, 0.9f), "osd", TextAnchor.MiddleCenter); none.style.left = 0f; none.style.right = 0f; none.style.width = StyleKeyword.Auto; none.style.display = DisplayStyle.None;
            var walk = c.S.Point("both", d.P(-0.3f, -2.4f, 1.5f), Quaternion.identity); c.S.Place("mom", walk); c.S.Place("danny", walk); c.OnLeave(() => c.S.Place("danny", null)); if (G.Enemies?.Peeky is { } he) he.Visible = false;
            await c.Wait(0.3f); await c.Say("e8_mom_01", 0f, 0.15f); await c.Say("e8_danny_01", 0f, 0.3f); c.Beside(async b => { Vector3 a = walk.position, to = d.P(-1.2f, 8.2f, 1.4f); for (float t = 0f; t < 6.5f && walk; t += b.Dt) { walk.position = Vector3.Lerp(a, to, t / 6.5f); await b.Frame(); } }); var feet = c.BesideUntil(async b => { while (true) { b.Sfx("foot_concrete", walk.position + Vector3.down * 1.4f, 0.4f); await b.Wait(0.28f); Kit.Sfx(b, "slippers_asphalt", "foot_shuffle", walk.position + Vector3.down * 1.4f, 0.4f, 1.1f); await b.Wait(0.3f); } });
            await c.Say("e8_mom_02", 0f, 0.1f); await c.Say("e8_danny_02", 0f, 0.2f); await c.Say("e6_danny_02", 0f, 0.1f); c.SayOver("e6_mom_03"); await c.Wait(2.2f); feet.Dispose(); c.Caption("e6_cap_01", d.Car, 6f); Kit.Sfx(c, "car_door", "door_close_metal", d.Car + Vector3.up, 0.7f, 1.12f); await c.Wait(1.1f); Kit.Sfx(c, "car_door", "door_close_metal", d.Car + Vector3.up, 0.7f, 1.05f); await c.Wait(0.5f);
            Kit.Under(Kit.Sound("birds_morning", "amb_outside"), 0.4f); if (AssetCatalog.Has<AudioClip>("birds_morning")) c.Caption("cap_birds", null, 3.5f); none.style.display = DisplayStyle.Flex; c.Beside(she.Leave); await c.Wait(4f); none.style.display = DisplayStyle.None; await c.Wait(0.8f); await c.Fade(1f, 0f);
        }
    }
}
