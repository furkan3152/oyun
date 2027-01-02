using UnityEngine;
namespace OneWatching
{
    /// <summary>4, the mannequin store: the arm. There is a figure with the pose he has in mind, and here is an arm that does not have it yet. He is patient with it.</summary>
    public sealed class Death4 : DeathScene
    {
        public override string Id => "4"; public override float Seconds => 9f;
        public override async Awaitable Play(StoryContext c, DeathShot d)
        {
            if (!DeathStage.Ready) return; var s = new DeathStage(c, d); if (s.He == null) return; var he = s.He; var mine = s.Mine(true); s.Mine(false).Let(); bool brief = d.Brief; float from = brief ? 5.35f : 0f, crack = 0f; bool broken = false; DeathStage.Smeared red = null; s.OneLamp(s.P(-1.15f, 2.25f, .75f), s.P(.05f, 1.42f, .6f), .42f, true, .6f, 78f);
            // the one that does it right, in the light of his lamp, on Danny's left
            var place = s.P(-.52f, 0f, 1.75f); if (Physics.Linecast(s.Eye, place + Vector3.up * 1.2f, out var wall, 1 << 8, QueryTriggerInteraction.Ignore)) place = DeathStage.Ground(wall.point - (place - s.Eye).normalized * .35f); int who = 1; for (int i = 1; i < 8; i++) { bool there = false; foreach (var o in G.Enemies.Mannequins) there |= o.Number == i; if (!there) { who = i; break; } } var model = G.Enemies.SpawnMannequin("kill_model", place, DeathStage.Yaw(s.Eye - place), "stand", who); Limb right = null;
            if (model != null && model.Transform) { c.OnLeave(() => G.Enemies?.Despawn("kill_model")); right = s.Hands.Add(model.Transform, true, DeathStage.Asset("Contestant_" + model.Number), true); right.Lag = 0f; right.Tremor = 0f; }
            s.Stand(s.P(.62f, 0f, 1.12f), DeathStage.Yaw(s.V(-.45f, 0f, -1f)), "inspect_face"); var mark = c.S.Point("mark", s.Eye, Quaternion.identity); he.LookAt(mark);
            void Each(float t0)
            {
                float t = t0 + from, lift = DeathStage.S(.2f, 1.1f, t), turn = .30f * DeathStage.S(1.9f, 2.7f, t) + .32f * DeathStage.S(3.5f, 4.4f, t) + .38f * DeathStage.S(5.85f, 6.05f, t), let = DeathStage.S(6.7f, 7.1f, t), wipe = DeathStage.S(7.4f, 7.8f, t); bool looks = t is > 1.2f and < 1.9f or > 2.8f and < 3.5f or > 4.6f and < 5.6f;
                // round the line from the shoulder to the wrist: an elbow that hangs, an elbow that stands out, an elbow on top
                float a = Mathf.Lerp(-95f, 118f, turn) * Mathf.Deg2Rad; Vector3 pole = s.W(Mathf.Cos(a) * .9f + .1f, Mathf.Sin(a), -.1f), wrist = Vector3.Lerp(s.E(.26f, -.34f, .30f), s.E(Mathf.Lerp(.20f, .24f, turn), Mathf.Lerp(-.05f, -.10f, turn), .47f), lift); float strain = broken ? 0f : Mathf.Sin(t * 31f) * .0035f * turn;
                mine.Pole = pole; mine.Lag = .05f; mine.At(wrist + s.W(strain, strain, 0f), Vector3.Slerp(s.W(-.1f, .55f, .8f), s.W(.22f, -1f, .12f), turn), Vector3.Slerp(s.W(.2f, .7f, -.6f), s.W(-.25f, .1f, 1f), turn), broken ? .42f : Mathf.Lerp(.35f, .04f, DeathStage.S(.15f, .55f, turn)));
                if (right != null) { var q = model.Transform; right.Pole = q.TransformDirection(new Vector3(.25f, 1f, .1f)); right.At(q.TransformPoint(new Vector3(.27f, 1.18f, .42f)), q.TransformDirection(new Vector3(.15f, -1f, .15f)), q.TransformDirection(new Vector3(-.2f, .1f, 1f)), .3f); }
                // his hands go with it: one at the wrist, one at the elbow
                Vector3 w = mine.Ok ? mine.Hand.position : wrist, e = mine.Ok ? mine.Fore.position : wrist + pole * .2f, away = s.V(-.1f, 1.45f, .9f) + s.Floor;
                Vector3 hr = Vector3.Lerp(s.P(-.05f, 1.1f, .75f), w + s.V(-.03f, .02f, .115f), lift), hl = Vector3.Lerp(s.P(.7f, 1.1f, .75f), e + s.V(.085f, .03f, .10f), lift); hr = Vector3.Lerp(hr, away, let); hl = Vector3.Lerp(hl, s.P(.30f, 1.46f, .28f), let); Vector3 fr = Vector3.Slerp(s.V(.45f, -.1f, -1f), s.V(.8f, .2f, -.4f), let), fl = Vector3.Slerp(s.V(-.6f, -.1f, -1f), s.V(-.5f, .1f, -1f), let), bl = s.V(.6f, .6f, .25f);
                if (wipe > 0f && s.R.Ok) { float k = Mathf.Sin((t - 7.6f) * 5.5f); hl = Vector3.Lerp(hl, Vector3.Lerp(s.R.Fore.position, s.R.Hand.position, .4f + .15f * k) + s.V(.05f, .05f, -.09f), wipe); fl = Vector3.Slerp(fl, s.V(-1f, .2f, 0f), wipe); bl = Vector3.Slerp(bl, s.V(0f, .5f, -1f), wipe); }
                s.R.At(hr, fr, s.V(-.5f, .8f, .1f), Mathf.Lerp(.62f, .25f, let)); s.L.At(hl, fl, bl, Mathf.Lerp(.6f, .2f, let)); s.R.Lag = s.L.Lag = .07f;
                // he compares
                mark.position = Vector3.Lerp(mark.position, looks && model?.Transform ? model.Transform.position + Vector3.up * 1.35f : let > .3f ? s.Eye : Vector3.Lerp(w, e, .5f), c.Dt * 6f);
                crack = Mathf.MoveTowards(crack, 0f, c.Dt * .9f); s.Near = DeathStage.Away; s.Eye = s.P(-.04f * turn - .05f * crack, DeathStage.Tall - .05f * crack + .02f * turn, .03f * turn); Vector3 arm = s.Eye + s.V(.30f, -.10f, 1f), other = s.Eye + s.V(-.24f, -.10f, 1f); s.On = Vector3.Lerp(Vector3.Lerp(arm, other, looks ? .62f : .12f), s.Eye + s.V(-.55f, .05f, 1f), crack * .8f); if (let > 0f) s.On = Vector3.Lerp(s.On, s.Eye + s.V(.02f, -.09f, 1f), let); s.Roll = -5f * turn - 7f * crack; s.Lag = crack > .5f ? .07f : .3f; s.Fov = Mathf.Lerp(47f, 43f, turn);
            }
            void Joint(float pitch) { Heard.Play("kill_joint", mine.Ok ? mine.Fore.position : s.Eye, .8f, pitch); G.Player.Shake(.05f, .5f); }
            void Crack() { broken = true; crack = 1f; Heard.Play("kill_joint_last", mine.Ok ? mine.Fore.position : s.Eye); c.Sfx("danny_gasp", s.Eye, 1f, 1.06f); G.Player.Shake(.22f, .45f); c.Mute(.6f, .2f); red = s.RedTips(s.L); if (red != null) red.Down = 1f; }
            if (brief) { await s.Short(Each, (0f, () => Joint(.9f)), (.55f, Crack)); return; }
            c.Beside(async b => { await b.Wait(1.5f); s.Photo(); });
            await s.Run(Blood.Reduced ? 6.0f : 8.7f, Each, (.05f, () => c.Sfx("danny_gasp", s.Eye, .8f)), (.2f, () => c.Sfx("peeky_fur", s.P(.4f, 1.4f, .7f), .7f)), (.9f, () => Heard.Play("kill_grip", s.E(.2f, 0f, .4f), .7f)), (1.95f, () => Joint(1.15f)), (2.9f, () => c.Sfx("lens_focus", s.P(.4f, 1.8f, .7f), .6f)), (3.2f, () => c.Sfx("danny_breath", s.Eye)), (3.55f, () => Joint(1f)), (4.1f, () => Joint(.86f)), (4.7f, () => { c.Sfx("peeky_hum", s.P(.4f, 1.8f, .7f), .7f); c.Sfx("danny_shiver", s.Eye); }),
                (5.85f, Crack), (6.8f, () => { he.Smile = 1f; c.Sfx("body_out", s.Eye, .9f, .9f); }), (7.7f, () => Heard.Play("kill_wipe", s.P(.2f, 1.4f, .6f), .8f)), (8.2f, () => Heard.Play("kill_wipe", s.P(.2f, 1.4f, .6f), .6f, 1.12f)));
            s.Photo(); await c.Frame();
        }
    }
}
