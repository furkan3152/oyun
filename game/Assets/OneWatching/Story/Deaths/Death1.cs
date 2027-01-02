using UnityEngine;
namespace OneWatching
{
    /// <summary>1, caught in the open: the hug. He is glad. It is long, it is warm, and he does not know how strong he is, or he does. What is left on the glove he wipes off on a sleeve that is brown from the others.</summary>
    public sealed class Death1 : DeathScene
    {
        public override string Id => "1"; public override float Seconds => 9.2f;
        static readonly float[] Ribs = { 3.05f, 3.62f, 4.1f, 4.52f, 4.9f, 5.55f };
        public override async Awaitable Play(StoryContext c, DeathShot d)
        {
            if (!DeathStage.Ready) return; var s = new DeathStage(c, d); if (s.He == null) return; var he = s.He; s.NoArms(); s.Stand(s.P(0f, 0f, 1.75f), DeathStage.Yaw(-s.Front), "crouch"); s.Fov = 0f; float lift = 0f, tip = 0f; int rib = 0; DeathStage.Smeared red = null; s.OneLamp(s.P(1.15f, 2.35f, .15f), s.P(-.1f, 1.45f, .55f), .42f, false, .3f); bool brief = d.Brief; float from = brief ? 1.7f : 0f;
            // his head comes to rest on Danny's left shoulder; what the right eye sees is the room, over his back
            void Arms(float t)
            {
                float open = DeathStage.S(.1f, .9f, t), shut = DeathStage.S(1.05f, 1.95f, t), squeeze = DeathStage.S(2.3f, 5.6f, t), stroke = DeathStage.S(5.7f, 6.1f, t), show = DeathStage.S(6.75f, 7.3f, t), wipe = DeathStage.S(7.75f, 8.05f, t);
                var r = Vector3.Lerp(s.P(-.62f, 1.05f + .45f * open, .8f), s.P(.10f, 1.22f, -.17f + .035f * squeeze), shut); s.R.At(r, Vector3.Slerp(s.V(-.2f, .5f, -1f), s.V(1f, .05f, -.05f), shut), Vector3.Slerp(s.V(-1f, .2f, .3f), s.V(0f, 0f, -1f), shut), .12f + .2f * shut);
                var l = Vector3.Lerp(s.P(.62f, 1.05f + .45f * open, .8f), s.P(-.06f, 1.36f, -.19f + .035f * squeeze), shut); Vector3 fw = Vector3.Slerp(s.V(.2f, .5f, -1f), s.V(-1f, .12f, -.05f), shut), bk = Vector3.Slerp(s.V(1f, .2f, .3f), s.V(0f, 0f, -1f), shut);
                // the back of the head, twice, the way one does it to somebody who has had a bad day
                if (stroke > 0f) { float k = Mathf.Repeat(t - 5.8f, .62f) / .62f; l = Vector3.Lerp(l, s.P(.13f, 1.64f - .16f * k + lift, -.13f), stroke); fw = Vector3.Slerp(fw, s.V(-.75f, .5f, -.1f), stroke); bk = Vector3.Slerp(bk, s.V(.25f, .2f, -1f), stroke); }
                if (show > 0f) { l = Vector3.Lerp(l, s.E(.13f, -.16f, .40f), show); fw = Vector3.Slerp(fw, s.W(-.12f, 1f, .08f), show); bk = Vector3.Slerp(bk, s.W(-.1f, .1f, 1f), show); }
                // on the sleeve, slowly, front and back
                if (wipe > 0f && s.R.Ok) { float k = Mathf.Sin((t - 7.9f) * 5.2f); var fore = Vector3.Lerp(s.R.Fore.position, s.R.Hand.position, .42f + .16f * k); r = Vector3.Lerp(s.P(-.1f, 1.33f, .30f), r, 1f - wipe); s.R.At(r, Vector3.Slerp(s.V(1f, .05f, -.05f), s.V(1f, .1f, .2f), wipe), Vector3.Slerp(s.V(0f, 0f, -1f), s.V(0f, .3f, -1f), wipe), .4f); l = Vector3.Lerp(l, fore + s.V(.06f, .02f, -.10f), wipe); fw = Vector3.Slerp(fw, s.V(-1f, .25f, .1f), wipe); bk = Vector3.Slerp(bk, s.V(0f, .3f, -1f), wipe); if (red != null) red.On = k < .6f || t < 8.4f; }
                s.L.At(l, fw, bk, Mathf.Lerp(.12f + .2f * shut, .1f, show)); s.L.Lag = show > 0f ? .07f : .11f;
            }
            void Each(float t0)
            {
                float t = t0 + from, come = DeathStage.S(.7f, 1.95f, t), show = DeathStage.S(6.7f, 7.2f, t); /* his head stays in the picture, a dark hill on the left, and the arm closes it below: he is being held, all the time */ float hold = DeathStage.S(2.3f, 5.6f, t); s.Near = Mathf.Lerp(1.15f, .29f - .05f * hold, come); s.Side = -.19f * come; s.Above = Mathf.Lerp(.02f, -.02f, come);
                // off his feet, a hand's breadth
                lift = .055f * DeathStage.S(2.2f, 3.4f, t) - .03f * DeathStage.S(6.2f, 8f, t); while (rib < Ribs.Length && t >= Ribs[rib]) { if (t - Ribs[rib] < .25f) Rib(rib); rib++; tip = (rib & 1) == 0 ? 3.4f : -2.6f; } tip = Mathf.Lerp(tip, 1.2f, c.Dt * 3f); s.Roll = tip + 2.5f * come;
                s.Eye = s.P(.03f * come, DeathStage.Tall + lift, -.02f * come); float nod = Mathf.Sin(Mathf.Clamp01((t - 5.8f) / .62f) * Mathf.PI) + Mathf.Sin(Mathf.Clamp01((t - 6.42f) / .62f) * Mathf.PI); Vector3 past = s.Eye + s.V(.10f, -.10f - .22f * nod * .5f, 1f); s.On = Vector3.Lerp(Vector3.Lerp(s.Eye + s.V(0f, .02f, 1f), past, come), s.Eye + s.W(.04f, -.02f, 1f), show * .5f); Arms(t);
            }
            void Rib(int i)
            {
                if (Blood.Reduced && i > 2) return; Heard.Play("kill_rib", s.P(0f, 1.25f, .05f), .75f + .05f * i, 1.06f - .05f * i); Heard.Play("kill_gravel", s.P(0f, 1.2f, .05f), .5f, .9f + .07f * i); G.Player.Shake(.16f, .22f); if (i is 0 or 3) c.Sfx("danny_gasp", s.Eye, .8f, .94f);
            }
            void Reach() { red = s.RedTips(s.L); }
            if (brief) { await s.Short(Each, (.05f, () => c.Sfx("peeky_hug", s.Eye, .9f)), (.45f, () => from = 3.32f), (1.02f, () => Rib(4))); return; }
            c.Beside(async b => { await b.Wait(1.7f); s.Photo(); });
            await s.Run(Blood.Reduced ? 7.7f : 9f, Each,
                (.05f, () => c.Sfx("danny_gasp", s.Eye, .8f)), (.15f, () => c.Sfx("peeky_fur", s.P(0f, 1.6f, 1f), .8f)), (.9f, () => { he.Smile = 1f; c.Sfx("peeky_step_soft", s.P(0f, 0f, 1f)); }), (1.7f, () => { c.Sfx("peeky_hug", s.Eye); c.Mute(.55f, 1.6f); }),
                (2.3f, () => Heard.Play("kill_breath_out", s.Eye)), (2.6f, () => c.Sfx("peeky_squeeze", s.Eye, .7f)), (4.4f, () => c.Sfx("peeky_breath", s.P(-.2f, 1.6f, .1f), .8f)), (5.6f, () => c.Sfx("peeky_hum", s.P(-.2f, 1.6f, .1f), .75f)), (5.8f, () => { Reach(); if (red != null) red.Down = 1f; Heard.Play("kill_stroke", s.P(.1f, 1.65f, -.1f)); }), (6.42f, () => Heard.Play("kill_stroke", s.P(.1f, 1.65f, -.1f), .8f)),
                (7.35f, () => Heard.Play("kill_drop", s.P(.1f, .1f, .3f), .5f)), (7.95f, () => Heard.Play("kill_wipe", s.P(-.1f, 1.3f, .3f))), (8.5f, () => Heard.Play("kill_wipe", s.P(-.1f, 1.3f, .3f), .7f, 1.1f)));
            s.Photo(); await c.Frame();
        }
    }
}
