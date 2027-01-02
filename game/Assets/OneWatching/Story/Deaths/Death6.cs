using UnityEngine;
namespace OneWatching
{
    /// <summary>6, Bellamy's Home: the ankles. Under a bed there is only one way to look. Two pale palms come in at the other end, and ten nails write down how far it was. Then the lamp is put out, the way it is done in a room where somebody has to sleep.</summary>
    public sealed class Death6 : DeathScene
    {
        public override string Id => "6"; public override float Seconds => 9f; const float Low = .235f, Tall = 1.72f;
        static readonly (float at, float way)[] Pulls = { (2.45f, .34f), (3.3f, .52f), (4.35f, .60f), (5.3f, .56f) };
        public override async Awaitable Play(StoryContext c, DeathShot d)
        {
            if (!DeathStage.Ready) return; var s = new DeathStage(c, d, true, .25f); if (s.He == null) return; var he = s.He; s.NoArms(); Bed(s, out var end, out var away, out float room); s.Front = -away; Vector3 start = end + s.Front * (Tall + .02f); float far = Mathf.Clamp((room - 1.1f) / 2.02f, .35f, 1f); s.Floor = start; s.Eye = start + Vector3.up * Low; s.On = s.Eye + s.Front + Vector3.down * .04f; s.Jump();
            // his torch has rolled out of his hand and lies under the bed beside his head: along him to his shoes, and when he is pulled away from it, over ten fingers and what they leave in the floor
            s.OneLamp(start + s.Front * .30f + s.Right * .33f + Vector3.up * .20f, end + s.Front * .15f + Vector3.up * .12f, .42f, true, .7f, 78f);
            // along the ground, face down; the feet reach the end of the bed
            var me = new Stunt(s, start - s.Front * (Tall - .10f) + Vector3.up * .115f, Quaternion.LookRotation(Vector3.down, s.Front), 9); me.Headless(); Vector3 lay = me.Ok ? me.T.position : start; float pulled = 0f, tug = 0f, seen = 0f; int n = 0; bool brief = d.Brief; float from = brief ? 3.05f : 0f; if (brief) { pulled = .3f; n = 1; } Vector3 Ankle(float x) => lay + s.Front * .10f + s.Right * x + away * pulled;
            var sheet = new Linen("sheet", Linen.Sheet) { A = end + s.Right * .56f + Vector3.up * .52f, B = end - s.Right * .56f + Vector3.up * .52f, Drop = Vector3.down * .47f, Out = away, Depth = .022f }; Blood.Room(sheet.Go.GetComponent<Renderer>(), end); c.OnLeave(sheet.Dispose); s.Hands.After = () => sheet.Draw(Time.deltaTime);
            var r = s.Mine(true); var l = s.Mine(false); const float Long = 1.05f; Vector3 first = start + away * .42f + s.Front * .56f; var nails = s.Bleed("ten_nails", null, first + away * (Long * .5f) + Vector3.up * .004f, Quaternion.LookRotation(Vector3.up, s.Front), 0f, Long / .86f, false); s.Stand(end + away * .95f, DeathStage.Yaw(s.Front), "crouch"); var mark = c.S.Point("mark", start, Quaternion.identity); he.LookAt(mark); bool lamp = true, lit = G.Player.Flashlight; c.OnLeave(() => { if (G.Player != null) G.Player.Flashlight = lit; });
            void Each(float t0)
            {
                float t = t0 + from, back = DeathStage.S(.95f, 1.6f, t) * (1f - DeathStage.S(2.5f, 2.72f, t)), grip = DeathStage.S(1.65f, 2.2f, t); while (n < Pulls.Length && t >= Pulls[n].at) Pull(n++); float want = 0f; for (int i = 0; i < n; i++) want += Pulls[i].way * far * DeathStage.S(0f, .55f, t - Pulls[i].at); if (brief) want = Mathf.Max(want, .3f); pulled = Mathf.MoveTowards(pulled, want, c.Dt * 2.4f); tug = Mathf.MoveTowards(tug, 0f, c.Dt * 1.8f); if (me.Ok) me.T.position = lay + away * pulled + Vector3.up * (.012f * tug);
                // over the shoulder, along himself, to his shoes
                var way = Quaternion.AngleAxis(-168f * back, Vector3.up) * s.Front; s.Eye = start + away * pulled + Vector3.up * (Low + .02f * tug * Mathf.Sin(t * 27f) + .115f * back) + s.Right * (.21f * back); s.On = s.Eye + way + Vector3.down * Mathf.Lerp(.05f + .12f * DeathStage.S(3f, 3.6f, t), .19f, back); s.Roll = 17f * back + 5f * tug * Mathf.Sin(t * 16f); s.Lag = back > .01f && t < 2.4f ? .16f : .07f; s.Fov = back > 0f ? Mathf.Lerp(47f, 40f, back) : 0f;
                // under the hem, palms up, then shut
                sheet.LiftAt = .5f; sheet.LiftWide = .30f; sheet.Lift = Mathf.Max(.42f * grip, pulled > 1.1f ? .8f * DeathStage.S(1.1f, 1.6f, pulled) : 0f); sheet.Stir = .3f + tug;
                for (int k = 0; k < 2; k++) { float x = k == 0 ? .105f : -.105f; var hand = k == 0 ? s.R : s.L; Vector3 a = Ankle(x), wait = end + away * .30f + s.Right * (x * 1.9f) + Vector3.up * .05f; hand.At(Vector3.Lerp(wait, a + away * .125f + Vector3.up * .035f + s.Right * (x * .35f), grip), s.V(-x * 1.2f, -.12f, 1f), Vector3.Slerp(s.V(0f, -1f, .1f), s.V(x * 6f, .8f, -.1f), DeathStage.S(1.75f, 2.1f, t)), Mathf.Lerp(.08f, .68f, DeathStage.S(2.0f, 2.3f, t))); hand.Lag = .05f; }
                if (he.Transform) he.Transform.position = end + away * (.95f + pulled); mark.position = back > .2f || t < 2.6f ? s.Eye : s.Eye + away * .5f;
                // ten fingers in a carpet
                bool mineShown = t > 2.55f; s.ShowArms(mineShown && lamp); float hold = .50f + .13f * Mathf.Clamp01(tug * 1.4f), over = DeathStage.S(5.75f, 6.1f, t); for (int k = 0; k < 2; k++) { float x = k == 0 ? .19f : -.19f; var arm = k == 0 ? r : l; arm.At(s.Floor + away * pulled + s.Front * (hold - .19f) + s.Right * x + Vector3.up * (.055f + .10f * over), s.V(-x * .25f, -.16f, 1f), Vector3.up, .52f - .3f * over); arm.Lag = .045f; arm.Tremor = .5f; arm.Pole = s.V(k == 0 ? 1f : -1f, .35f, 0f); }
                seen = Mathf.Max(seen, Mathf.Clamp01((pulled - .42f) / Long)); nails.Down = over > .5f && !lamp ? nails.Down : seen;
            }
            void Pull(int i) { tug = 1f; if (brief && i == 0) return; Heard.Play("kill_drag", s.Eye, .8f + .05f * i, 1f + .05f * i); if (i > 0) Heard.Play("kill_nails", s.Eye + s.Front * .5f, .9f, .85f + .1f * i); c.Sfx(i == 0 ? "danny_gasp" : "danny_breath", s.Eye, 1f, 1.05f); G.Player.Shake(.14f, .3f); if (i == 2) c.Sfx("cloth_move", s.Eye, .8f); }
            void Dark() { lamp = false; string area = G.Layout?.AreaAt(end + Vector3.up * .3f)?.Id ?? G.World?.RoomAt(end); c.Sfx("lamp_off", end + Vector3.up, .9f); s.LampOut(); if (area != null) G.World?.SetLamps(area, false, "peeky"); G.Player.Flashlight = false; he.EyesOn = false; }
            if (brief) { await s.Short(Each, (.05f, () => c.Sfx("peeky_breath", s.Eye + away, .8f))); Dark(); await c.Wait(.25f); return; }
            await s.Open(.35f, .4f); c.Beside(async b => { await b.Wait(1.5f); s.Photo(); });
            await s.Run(5.95f, Each, (.05f, () => c.Sfx("danny_breath_hold", s.Eye)), (.55f, () => c.Sfx("peeky_step_soft", end + away * .8f, .9f)), (1.05f, () => c.Sfx("cloth_move", s.Eye, .5f)), (1.7f, () => c.Sfx("peeky_fur", end, .8f)), (2.15f, () => Heard.Play("kill_grip", Ankle(0f))), (4.9f, () => c.Sfx("peeky_giggle", end + away * 1.2f + Vector3.up, .5f, .85f)));
            s.Photo(); Dark(); from = 5.95f; // the picture stays; what follows is only heard
            await s.Run(Blood.Reduced ? .5f : 1.7f, Each, (.35f, () => c.Sfx("peeky_hum", s.Eye + away * .6f + Vector3.up * .8f, .8f)), (.8f, () => c.Sfx("cloth_move", s.Eye, .9f, .8f)), (1.25f, () => Heard.Play("kill_dust", s.Eye, .6f, .8f)));
        }
        /// <summary>The bed he lies under: its end where there is room to stand, and how much.</summary>
        static void Bed(DeathStage s, out Vector3 end, out Vector3 away, out float room)
        {
            Vector3 mid = s.Floor, axis = Mathf.Abs(s.Front.z) > .7f ? Vector3.right : Vector3.forward; float half = 1.015f, best = 0f; foreach (var k in Physics.OverlapSphere(s.Floor + Vector3.up * .35f, .55f, 1 << 8 | 1 << 12, QueryTriggerInteraction.Ignore)) { var b = k.bounds; float a = Mathf.Max(b.size.x, b.size.z); if (b.size.y is < .3f or > 1.1f || a is < 1.6f or > 2.5f || a <= best) continue; best = a; half = a * .5f; axis = b.size.x > b.size.z ? Vector3.right : Vector3.forward; mid = new Vector3(b.center.x, s.Floor.y, b.center.z); }
            float Far(Vector3 way) => Physics.SphereCast(mid + way * half + Vector3.up * .32f, .2f, way, out var h, 3.4f, 1 << 8 | 1 << 12 | 1 << 14, QueryTriggerInteraction.Ignore) ? h.distance : 3.4f; float one = Far(axis), two = Far(-axis); away = one >= two ? axis : -axis; room = Mathf.Max(one, two); end = mid + away * half;
        }
    }
}
