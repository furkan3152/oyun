using UnityEngine;
namespace OneWatching
{
    /// <summary>5, the studio: the stand. He is set down on the empty one, straightened, and fastened at the back, so that he will hold still. Danny looks at his shoes. There is a round sticker between them, and it was white.</summary>
    public sealed class Death5 : DeathScene
    {
        public override string Id => "5"; public override float Seconds => 9.4f;
        public override async Awaitable Play(StoryContext c, DeathShot d)
        {
            if (!DeathStage.Ready) return; var s = new DeathStage(c, d); if (s.He == null) return; var he = s.He; s.NoArms(); var low = s.Floor; if (Physics.Raycast(s.Floor + Vector3.up * 1.2f, Vector3.down, out var top, 1.6f, 1 << 8 | 1 << 12, QueryTriggerInteraction.Ignore)) s.Floor = top.point;
            // to the middle, where the others look too
            if (G.Layout != null && G.Layout.TryGet("studio_center", out var middle) && d.At != null) s.Front = DeathStage.Flat(middle.Pos - s.Floor); s.Eye = s.P(0f, DeathStage.Tall - .03f, 0f); s.On = s.Eye + s.Front; s.Jump(); s.Stand(new Vector3(0f, low.y - s.Floor.y, 0f) + s.P(.18f, 0f, -1.12f), DeathStage.Yaw(s.Front), "crouch"); he.Smile = .5f;
            const float Back = -.03f; var stand = s.Thing("display_stand8", s.P(0f, 0f, Back), DeathStage.Yaw(s.Front)); var me = new Stunt(s, s.P(0f, .018f, -.10f), Quaternion.LookRotation(s.Front), 9); me.Headless(); var red = s.Bleed("sticker_run", null, s.P(0f, .0145f, Back + .092f), Quaternion.LookRotation(Vector3.up, -s.Front), 0f, 1f, false);
            bool brief = d.Brief; float from = brief ? 4.9f : 0f, jolt = 0f, up = 0f; int clicks = 0;
            void Each(float t0)
            {
                float t = t0 + from, down = DeathStage.S(1.7f, 2.5f, t) * (1f - DeathStage.S(4.0f, 4.12f, t)) + DeathStage.S(5.2f, 6.1f, t), run = DeathStage.S(5.7f, Blood.Reduced ? 7.0f : 8.0f, t), dust = DeathStage.S(6.7f, 7.4f, t); jolt = Mathf.MoveTowards(jolt, 0f, c.Dt * 1.1f); up = Mathf.MoveTowards(up, t > 4.0f ? 1f : 0f, c.Dt * 9f); down = Mathf.Clamp01(down);
                float breath = Mathf.Sin(t * (t > 4f ? 7.5f : 2.6f)) * (t > 4f ? .004f : .007f); s.Eye = s.P(0f, DeathStage.Tall - .03f * (1f - DeathStage.S(.3f, 1.2f, t)) + .045f * up + breath - .05f * down, .12f * down); s.On = Vector3.Lerp(s.Eye + s.V(0f, .06f * jolt, 1f), s.P(0f, 0f, .12f), down); s.Roll = 3.5f * (1f - DeathStage.S(.4f, 1.3f, t)) + 4f * jolt * Mathf.Sin(t * 38f); s.Lag = jolt > .4f ? .05f : .3f; s.Fov = Mathf.Lerp(47f, 34f, down * DeathStage.S(5.4f, 7f, t)); me.Hang(.75f * Mathf.Max(jolt, .35f * up));
                // from behind: the shoulders are set straight, the way one does it with a jacket
                float set = DeathStage.S(.1f, .7f, t), tug = Mathf.Sin(Mathf.Clamp01((t - .8f) / .5f) * Mathf.PI) * .02f; s.L.At(Vector3.Lerp(s.P(-.36f, 1.2f, -.4f), s.P(-.215f, 1.475f + tug + .04f * up, -.105f), set), s.V(.12f, -.42f, 1f), s.V(-.2f, 1f, .4f), .34f);
                Vector3 r = Vector3.Lerp(s.P(.36f, 1.2f, -.4f), s.P(.215f, 1.475f + tug, -.105f), set), fw = s.V(-.12f, -.42f, 1f), bk = s.V(.2f, 1f, .4f); float work = DeathStage.S(2.4f, 2.8f, t) * (1f - DeathStage.S(4.5f, 5f, t)); r = Vector3.Lerp(r, s.P(.10f, 1.02f, -.30f), work); fw = Vector3.Slerp(fw, s.V(-.5f, .2f, 1f), work);
                // there is dust on the shoe
                if (dust > 0f) { float w = Mathf.Sin((t - 7.1f) * 6.4f); r = Vector3.Lerp(r, s.P(.235f + .035f * w, .20f, .13f - .02f * w), dust); fw = Vector3.Slerp(fw, s.V(-.75f, -.35f, .35f), dust); bk = Vector3.Slerp(bk, s.V(.25f, .85f, .5f), dust); } s.R.At(r, fw, bk, Mathf.Lerp(.34f, .22f, dust));
                s.Near = .02f; s.Side = Mathf.Lerp(.36f, .30f, dust); s.Above = -.06f; red.Down = run;
                if (stand && t > 2.6f && t < 4f) while (clicks < 5 && t > 2.75f + clicks * .24f) Click(clicks++);
            }
            void Click(int i) { Heard.Play("kill_rod", s.P(0f, .3f + .17f * i, -.2f), .6f + .08f * i, .85f + .06f * i); G.Player.Shake(.02f + .008f * i, .14f); }
            void Home() { jolt = 1f; Heard.Play("kill_rod_up", s.P(0f, 1.2f, -.15f)); Heard.Play("kill_joint_last", s.P(0f, 1.2f, -.15f), .6f, 1.3f); c.Sfx("body_gasp", s.Eye); G.Player.Shake(.26f, .5f); c.Mute(.75f, .15f); }
            if (brief) { red.Down = .4f; await s.Short(t => { Each(t); red.Down = Mathf.Lerp(.35f, .8f, t); }, (0f, () => { Home(); jolt = .5f; }), (.8f, () => Heard.Play("kill_drop", s.P(0f, 0f, .1f), .7f))); return; }
            await s.Open(.4f, .45f); c.Beside(async b => { await b.Wait(1.45f); s.Photo(); });
            await s.Run(Blood.Reduced ? 7.0f : 8.8f, Each, (.1f, () => c.Sfx("danny_breath", s.Eye, .9f)), (.3f, () => c.Sfx("cloth_move", s.P(0f, 1.45f, -.1f), .8f)), (.8f, () => c.Sfx("cloth_move", s.P(0f, 1.45f, -.1f), .7f, 1.2f)), (1.2f, () => c.Sfx("peeky_hum", s.P(.3f, 1.6f, -.1f), .7f)), (2.4f, () => c.Sfx("peeky_fur", s.P(0f, 1f, -.3f), .6f)), (3.7f, () => c.Sfx("danny_breath_hold", s.Eye)), (4.0f, Home),
                (5.1f, () => c.Sfx("danny_shiver", s.Eye, .7f)), (5.75f, () => Heard.Play("kill_drop", s.P(0f, 0f, .02f), .8f)), (6.3f, () => Heard.Play("kill_drop", s.P(0f, 0f, .02f), .7f, 1.1f)), (6.6f, () => c.Sfx("peeky_breath", s.P(.3f, 1.6f, 0f), .9f)), (7.0f, () => { if (!Blood.Reduced) Heard.Play("kill_dust", s.P(.1f, .1f, .1f)); }), (7.6f, () => Heard.Play("kill_dust", s.P(.1f, .1f, .1f), .5f, 1.1f)), (8.0f, () => he.Smile = 1f), (8.3f, () => c.Sfx("clap_one", s.P(0f, 1.4f, 6f), .5f)));
            s.Photo(); await c.Frame();
        }
    }
}
