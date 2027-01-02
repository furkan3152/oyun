using System;
using UnityEngine;
namespace OneWatching
{
    /// <summary>2, Bellamy's: the tape measure. He takes the size of the neck, is sorry about it, and draws the tape to the number he has in mind.</summary>
    public sealed class Death2 : DeathScene
    {
        public override string Id => "2"; public override float Seconds => 9f; const float Inch = .0254f, Wide = .016f;
        public override async Awaitable Play(StoryContext c, DeathShot d)
        {
            if (!DeathStage.Ready) return; var s = new DeathStage(c, d); if (s.He == null) return; var he = s.He; if (d.At != null) s.Front = DeathStage.Free(s.Floor, s.Front, DeathStage.Tall, 1.2f); s.On = s.Eye + s.Front; s.Stand(s.P(0f, 0f, 1.45f), DeathStage.Yaw(-s.Front), "crouch");
            s.OneLamp(s.P(-1.25f, 2.15f, .95f), s.P(.05f, 1.4f, .55f), .3f, true, .03f, 74f); /* a small pale room with its ceiling on: what would be dim elsewhere is bright here */ var mark = c.S.Point("number", s.P(0f, 1.4f, .3f), Quaternion.identity); var print = Print(out var picture); var tape = new Ribbon("tape", 23, Wide, print, 24f * Inch) { Own = picture }; c.OnLeave(tape.Dispose); var mine = s.Mine(false); var other = s.Mine(true); float size = 15f, choke = 0f; int pulls = 0; bool brief = d.Brief, round = brief; float from = brief ? 5.5f : 0f; Trickle red = null; Transform knot = c.S.Point("knot", mark.position, Quaternion.identity);
            s.Hands.After = () =>
            {
                Vector3 a = s.R.Nib - s.R.NibWay * .012f, b = s.L.Nib - s.L.NibWay * .012f, eye = s.Cam.position; int n = tape.P.Length;
                if (!round) { for (int i = 0; i < n; i++) { float k = i / (n - 1f); tape.P[i] = Vector3.Lerp(a, b, k) + Vector3.down * (.03f * Mathf.Sin(k * Mathf.PI)); tape.F[i] = (eye - tape.P[i]).normalized; } tape.From = 2f * Inch; tape.Draw(); return; }
                // from one hand to where it crosses, round the neck, back to the crossing, to the other hand
                float r = size * Inch / (2f * Mathf.PI); Vector3 neck = s.Cam.position - s.Front * .035f + Vector3.down * .185f, cross = neck + s.Front * (r + .045f) + Vector3.up * .035f; const int Tail = 4; float before = Vector3.Distance(a, cross); int ring = n - Tail * 2;
                for (int i = 0; i < Tail; i++) { float k = i / (float)Tail; tape.P[i] = Vector3.Lerp(a, cross, k); tape.P[n - 1 - i] = Vector3.Lerp(b, cross + Vector3.up * .004f, k); } for (int i = 0; i < ring; i++) { float q = (i / (ring - 1f) * 2f - 1f) * Mathf.PI, back = Mathf.InverseLerp(1f, .8f, Mathf.Abs(q) / Mathf.PI); var o = neck + (s.Front * -Mathf.Cos(q) + s.Right * -Mathf.Sin(q)) * r; tape.P[Tail + i] = Vector3.Lerp(cross, o, back); }
                for (int i = 0; i < n; i++) tape.F[i] = (eye + s.Front * .08f - tape.P[i]).normalized; tape.From = 24f * Inch - before; tape.Draw(); knot.SetPositionAndRotation(cross + (eye - cross).normalized * .004f, Quaternion.LookRotation(eye - cross, s.Front));
            };
            void Each(float t0)
            {
                float t = t0 + from, up = DeathStage.S(.15f, 1.35f, t), over = DeathStage.S(1.35f, 1.9f, t), down = DeathStage.S(1.85f, 2.5f, t); if (!round && t > 1.8f) round = true; float pull = 0f; for (int i = 0; i < 3; i++) { float q = t - (4.75f + i * .85f); if (q > 0f) { pull += DeathStage.S(0f, .3f, q); if (pulls <= i) { pulls = i + 1; Pull(i); } } } size = 15f - pull * 1.35f; choke = Mathf.MoveTowards(choke, pull / 3f, c.Dt * .8f);
                s.Near = .56f; s.Above = -.03f; s.Eye = s.P(0f, DeathStage.Tall + .025f * choke, .05f * choke); s.On = s.Eye + s.V(0f, Mathf.Lerp(-.05f, -.24f, down) + .03f * choke, 1f); s.Fov = choke > 0f ? Mathf.Lerp(47f, 40f, choke) : 0f; s.Roll = Mathf.Sin(t * 7f) * 1.4f * choke;
                // before the eyes, over the head, to the throat
                float x = Mathf.Lerp(.27f, .11f, down) + .055f * pull, y = Mathf.Lerp(Mathf.Lerp(-.34f, -.01f, up), .26f, over), z = Mathf.Lerp(.40f, .22f, over); y = Mathf.Lerp(y, -.155f + .012f * pull, down); z = Mathf.Lerp(z, .335f, down);
                s.L.At(s.E(x + .05f, y - .05f, z + .10f), s.W(-.65f, .35f, -.75f), s.W(.45f, .45f, .75f), .55f); s.R.At(s.E(-x - .05f, y - .05f, z + .10f), s.W(.65f, .35f, -.75f), s.W(-.45f, .45f, .75f), .55f);
                // he reads. No. No, no.
                float no = Mathf.Sin((t - 3.35f) * 5.6f) * DeathStage.S(3.3f, 3.5f, t) * (1f - DeathStage.S(4.2f, 4.45f, t)); mark.position = s.P(0f, 1.42f, .28f) + s.Right * (no * .5f); if (t > 4.5f) mark.position = s.Eye;
                // his own fingers come up and find no room
                float mineUp = DeathStage.S(5.1f, 5.6f, t), let = DeathStage.S(7.3f, 8.1f, t); if (mineUp > 0f) { float w = Mathf.Sin(t * 19f) * .006f * (1f - let); mine.At(s.E(-.12f + w, Mathf.Lerp(-.36f, -.20f, mineUp) - .3f * let, .17f), s.W(.55f, .7f, .15f), s.W(-.4f, .2f, .9f), .5f); other.At(s.E(.13f - w, Mathf.Lerp(-.36f, -.215f, mineUp) - .32f * let, .18f), s.W(-.55f, .7f, .15f), s.W(.4f, .2f, .9f), .55f); mine.Lag = other.Lag = .05f; }
            }
            void Pull(int i)
            {
                if (Blood.Reduced && i > 1) return; Heard.Play("kill_tape_tight", s.Eye, .9f, 1f + .1f * i); c.Sfx(i == 0 ? "danny_gasp" : "mg_choke", s.Eye, .9f - .15f * i, .95f); G.Player.Shake(.09f + .03f * i, .3f); if (i == 1) { red = s.Bleed("soak_2", knot, Vector3.zero, Quaternion.identity, 0f, .34f); red.Down = 1f; } if (i == 2) { c.Mute(.9f, .5f); c.Sfx("tinnitus", null, .5f); }
            }
            he.LookAt(mark); if (brief) { await s.Short(Each, (0f, () => c.Sfx("cloth_move", s.Eye)), (.1f, () => Pull(1)), (.9f, () => Heard.Play("kill_tape_snap", s.Eye))); return; }
            await s.Open(); c.Beside(async b => { await b.Wait(1.45f); s.Photo(); });
            await s.Run(Blood.Reduced ? 6.1f : 8.4f, Each, (.1f, () => Heard.Play("kill_tape", s.E(0f, -.2f, .4f))), (.9f, () => c.Sfx("cloth_move", s.Eye, .6f)), (1.9f, () => Heard.Play("kill_tape", s.Eye, .7f, 1.2f)), (2.7f, () => c.Sfx("lens_focus", s.P(0f, 1.6f, .5f), .7f)), (3.2f, () => c.Sfx("peeky_breath", s.P(0f, 1.6f, .5f), .8f)),
                (4.45f, () => { he.Smile = .8f; c.Sfx("peeky_hum", s.P(0f, 1.6f, .5f), .7f); }), (7.2f, () => { if (!Blood.Reduced) c.Sfx("body_lub", s.Eye, .9f, .8f); }), (8.1f, () => c.Sfx("body_lub", s.Eye, .6f, .7f)));
            s.Photo(); Heard.Play("kill_tape_snap", s.Eye); await c.Frame();
        }

        static readonly int BaseMap = Shader.PropertyToID("_BaseMap");
        /// <summary>Two feet of an old tailor's tape: cream cloth, black strokes, a figure at every inch.</summary>
        static Material Print(out Texture2D t)
        {
            const int W = 1536, H = 40, Step = W / 24; var px = new Color32[W * H]; Color32 cloth = new(214, 196, 142, 255), worn = new(196, 175, 120, 255), ink = new(30, 24, 20, 255); for (int i = 0; i < px.Length; i++) px[i] = (i * 7919 >> 5 & 7) == 0 || i / W is < 2 or > H - 3 ? worn : cloth;
            void Box(int x, int y, int w, int h) { for (int b = y; b < y + h; b++) for (int a = x; a < x + w; a++) if (a is >= 0 and < W && b is >= 0 and < H) px[b * W + a] = ink; }
            int[] glyph = { 0x7B6F, 0x2C97, 0x73E7, 0x73CF, 0x5BC9, 0x79CF, 0x79EF, 0x7249, 0x7BEF, 0x7BCF }; void Digit(int n, int x, int y) { for (int r = 0; r < 5; r++) for (int q = 0; q < 3; q++) if ((glyph[n] >> (14 - (r * 3 + q)) & 1) != 0) Box(x + q * 4, y + (4 - r) * 4, 4, 4); }
            for (int i = 0; i < 24; i++) { int x = i * Step; Box(x, 0, 3, H); for (int q = 1; q < 8; q++) Box(x + q * Step / 8, H - (q == 4 ? 14 : 7), 2, 14); int n = i == 0 ? 24 : i; if (n >= 10) Digit(n / 10, x + 8, 5); Digit(n % 10, x + (n >= 10 ? 24 : 12), 5); }
            t = new Texture2D(W, H, TextureFormat.RGBA32, true) { name = "tape", wrapModeU = TextureWrapMode.Repeat, wrapModeV = TextureWrapMode.Clamp, anisoLevel = 8 }; t.SetPixels32(px); t.Apply(true, true); var m = Blood.Plain("tape", Color.white, .25f); if (m) m.SetTexture(BaseMap, t); return m;
        }
    }
}
