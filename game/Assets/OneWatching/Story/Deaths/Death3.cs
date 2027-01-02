using System;
using UnityEngine;
using Object = UnityEngine.Object;
namespace OneWatching
{
    /// <summary>3, the service level, his workshop: the smile. Two fingers under the chin, yellow thread, and a small mirror held up for the customer. The needle is seen in the mirror only, and so is the face.</summary>
    public sealed class Death3 : DeathScene
    {
        public override string Id => "3"; public override float Seconds => 10.8f;
        public override async Awaitable Play(StoryContext c, DeathShot d)
        {
            if (!DeathStage.Ready) return; var s = new DeathStage(c, d); if (s.He == null) return; var he = s.He; s.NoArms(); s.Front = DeathStage.Free(s.Floor, s.Front, DeathStage.Tall, 1.6f); s.On = s.Eye + s.V(0f, -.42f, 1f); s.Stand(s.P(0f, 0f, 1.5f), DeathStage.Yaw(-s.Front), "crouch");
            // he himself, as he is in the mirror; the picture he sees through is inside that head, so only the mirror shows it
            const int Alone = 3; var me = new Stunt(s, s.P(0f, 0f, -.09f), Quaternion.LookRotation(s.Front), Alone); var cam = G.Player.Cam; if (cam) { int mask = cam.cullingMask; cam.cullingMask &= ~(1 << Alone); c.OnLeave(() => { if (cam) cam.cullingMask = mask; }); }
            Vector3 corner = default; bool found = me.Ok && me.Corner("smile", -1f, out corner); Trickle blood = null; if (found) { Vector3 at = me.Head.TransformPoint(corner), way = me.T.rotation * new Vector3(-.42f, 0f, 1f).normalized; blood = s.Bleed("stitches", me.Head, at + way * .0035f + me.T.up * -.010f, Quaternion.LookRotation(way, me.T.up), .055f, .62f, false); }
            var glass = new Mirror(s, cam); var yellow = Blood.Plain("thread", new Color(.86f, .62f, .10f), .35f); var steel = Blood.Plain("needle", new Color(.72f, .72f, .70f), .85f); var thread = new Ribbon("thread", 15, .0011f, yellow); var needle = new Ribbon("needle", 2, .0013f, steel); c.OnLeave(thread.Dispose); c.OnLeave(needle.Dispose); needle.Shown = thread.Shown = false;
            const string work = "workshop_lamp"; PlanLamps.Set(work, 1f); c.OnLeave(() => PlanLamps.Set(work, 0f)); s.OneLamp(s.P(1.2f, 2.15f, 1.15f), s.P(0f, 1.5f, .35f), .5f, true, .14f, 74f); // the one lamp over his table: it lies in the needle, and in the glass
            bool brief = d.Brief, sewn = brief; float from = brief ? 6.75f : 0f, smile = 0f, pain = 0f, sag = 0f;
            Vector3 Lip() => found ? me.Head.TransformPoint(corner) : s.Eye + s.V(-.026f, -.075f, .02f);
            s.Hands.After = () =>
            {
                Vector3 tip = s.R.Nib, fw = Vector3.Slerp(s.R.NibWay, s.R.Frame * Vector3.forward, .6f), eye = s.Cam.position; needle.P[0] = tip - fw * .012f; needle.P[1] = tip + fw * .040f; needle.F[0] = needle.F[1] = (eye - tip).normalized; needle.Draw();
                Vector3 a = needle.P[0], b = sewn ? Lip() : s.R.Point(new Vector3(.03f, -.02f, .02f)) + Vector3.down * .16f; int n = thread.P.Length; for (int i = 0; i < n; i++) { float k = i / (n - 1f); thread.P[i] = Vector3.Lerp(a, b, k) + Vector3.down * (sag * Mathf.Sin(k * Mathf.PI)); thread.F[i] = (eye + s.V(0f, .02f, .05f) - thread.P[i]).normalized; } thread.Draw(); glass.Place(s.L, s.Cam.position, me.Ok ? me.Head.position : eye, Lip());
            };
            void Each(float t0)
            {
                float t = t0 + from, chin = DeathStage.S(.2f, 1.0f, t), held = DeathStage.S(1.0f, 1.9f, t), hold = DeathStage.S(1.9f, 2.9f, t), show = DeathStage.S(3.0f, 3.5f, t), one = DeathStage.S(4.1f, 4.55f, t), pull1 = DeathStage.S(5.0f, 5.9f, t), two = DeathStage.S(6.2f, 6.55f, t), pull2 = DeathStage.S(6.95f, 7.7f, t), dab = DeathStage.S(8.3f, 8.65f, t), off = DeathStage.S(9.3f, 9.7f, t);
                // looked down at the floor; two fingers, and the head comes up
                s.Near = .66f - .06f * hold; s.Above = .06f; s.Lag = .28f; s.Eye = s.P(0f, DeathStage.Tall + .012f * held, 0f); s.On = s.Eye + s.V(.05f * hold, Mathf.Lerp(-.42f, .05f, held) - .055f * hold, 1f); s.Roll = 2.4f * Mathf.Sin(held * Mathf.PI) - 1.6f * pull1 - 1.2f * pull2; s.Fov = Mathf.Lerp(47f, 41f, hold);
                // the mirror in his left hand, on Danny's right, tilted by somebody who has held it for many
                s.L.At(s.E(Mathf.Lerp(.42f, .112f, hold), Mathf.Lerp(-.5f, -.245f, hold), Mathf.Lerp(.52f, .43f, hold)), s.W(-.42f, .88f, -.12f), s.W(.55f, .2f, .8f), .72f); s.L.Lag = .16f; s.L.Tremor = .05f;
                // the right hand: chin, needle held up to the light, in, out and up, in, out and up, sleeve
                Vector3 wrist = s.P(-.05f, Mathf.Lerp(1.05f, 1.335f, chin) + .02f * held, .20f), fw = s.V(.12f, .72f, -.62f), bk = s.V(-.1f, -.6f, .8f); float bent = .22f, folded = .85f; if (show > 0f) folded = Mathf.Lerp(.85f, .75f, show);
                Vector3 lip = Lip(), at = Vector3.Lerp(wrist, s.E(-.17f, -.10f, .50f), show); fw = Vector3.Slerp(fw, s.V(.55f, .45f, -.72f), show); bk = Vector3.Slerp(bk, s.V(-.75f, .5f, .35f), show); bent = Mathf.Lerp(bent, .38f, show);
                float go = Mathf.Max(one * (1f - pull1), two * (1f - pull2)); Vector3 aim = s.V(.52f, .12f, -.85f), sew = lip - s.R.Reach - aim.normalized * .034f; at = Vector3.Lerp(at, sew, go); fw = Vector3.Slerp(fw, aim, go); float gone = Mathf.Max(pull1 * (1f - two), pull2 * (1f - dab)); at = Vector3.Lerp(at, s.E(-.25f, .10f, .46f), gone);
                if (dab > 0f) { float w = Mathf.Sin((t - 8.6f) * 7.5f) * .012f; at = Vector3.Lerp(at, lip + s.V(.21f + w, -.05f, .14f) + s.V(0f, -.1f, .2f) * off, dab); fw = Vector3.Slerp(fw, s.V(.95f, -.12f, .22f), dab); bk = Vector3.Slerp(bk, s.V(.15f, .25f, .95f), dab); if (blood != null) blood.Down = Mathf.Lerp(blood.Down, .52f, c.Dt * 4f * dab); }
                s.R.At(at, fw, bk, bent); s.R.Folded = folded; s.R.Lag = go > .5f ? .06f : .1f; s.R.Tremor = .06f; sag = Mathf.Lerp(.05f, .0f, Mathf.Max(DeathStage.S(5.3f, 5.8f, t) * (1f - two), DeathStage.S(7.2f, 7.55f, t) * (1f - dab))); if (sewn && dab > .5f) thread.Shown = needle.Shown = false;
                // what the thread does to a face, and what the face says about it
                smile = Mathf.MoveTowards(smile, .46f * pull1 + .54f * pull2, c.Dt * 1.6f); pain = Mathf.MoveTowards(pain, t > 4.55f && t < 8.2f ? 1f : .35f, c.Dt * (t > 4.55f ? 5f : .7f)); me.Face("smile", smile); me.Face("pain", pain * .55f * (1f - smile * .5f)); me.Face("fear", .45f + .4f * hold); me.Face("brow_up", .35f + .3f * smile); me.Face("mouth_open", .16f * (1f - smile) + .1f * pain); me.Face("blink", Mathf.Max(t > 4.55f && t < 4.95f || t > 6.55f && t < 6.85f ? .8f : 0f, Mathf.Sin(t * 1.9f) > .985f ? 1f : 0f));
                if (blood != null && !brief && t > 4.6f && dab <= 0f) blood.Down = Mathf.Lerp(0f, 1f, DeathStage.S(4.6f, 6.0f, t) * .6f + DeathStage.S(6.55f, 7.6f, t) * .4f);
            }
            void In(int n) { sewn = true; Heard.Play("kill_needle", Lip(), .9f); c.Sfx("danny_gasp", s.Eye, n == 0 ? 1f : .7f, 1.04f); G.Player.Shake(.10f, .35f); } void Through(int n) { Heard.Play("kill_thread_skin", Lip(), .95f, n == 0 ? 1f : 1.08f); }
            if (brief) { needle.Shown = thread.Shown = true; if (blood != null) blood.Down = .7f; s.Jump(); await s.Short(Each, (0f, () => Through(1)), (.5f, () => { he.Smile = 1f; c.Sfx("danny_breath", s.Eye, .9f); }), (.8f, () => c.Sfx("peeky_giggle", s.P(0f, 1.7f, .6f), .5f, .8f))); return; }
            await s.Open(.55f, .5f); c.Beside(async b => { await b.Wait(1.3f); s.Photo(); });
            await s.Run(Blood.Reduced ? 5.75f : 9.9f, Each, (.1f, () => c.Sfx("danny_breath", s.Eye, .9f)), (.3f, () => c.Sfx("peeky_fur", s.P(0f, 1.3f, .3f), .7f)), (1.0f, () => Heard.Play("kill_grip", s.P(0f, 1.4f, .15f), .5f)), (1.9f, () => c.Sfx("tray_down", s.P(.4f, 1.1f, .5f), .35f, 1.5f)), (2.5f, () => c.Sfx("lens_focus", s.P(0f, 1.7f, .6f), .6f)), (2.95f, () => { needle.Shown = thread.Shown = true; Heard.Play("kill_thread", s.P(-.2f, 1.5f, .5f), .6f, 1.2f); c.Sfx("peeky_hum", s.P(0f, 1.7f, .6f), .65f); }),
                (3.6f, () => c.Sfx("danny_breath_hold", s.Eye)), (4.55f, () => In(0)), (5.05f, () => { Through(0); he.Smile = .7f; }), (5.9f, () => c.Sfx("danny_shiver", s.Eye, .9f)), (6.55f, () => In(1)), (6.95f, () => Through(1)), (7.75f, () => he.Smile = 1f), (8.5f, () => Heard.Play("kill_wipe", s.P(0f, 1.5f, .15f), .7f)), (9.0f, () => Heard.Play("kill_wipe", s.P(0f, 1.5f, .15f), .5f, 1.15f)), (9.45f, () => c.Sfx("peeky_breath", s.P(0f, 1.7f, .6f), .8f)));
            s.Photo(); await c.Frame();
        }

        /// <summary>The hand mirror, and it is one: a second picture from behind the glass, cut to the oval.</summary>
        sealed class Mirror
        {
            const float A = .055f, B = .067f, Out = .063f; readonly GameObject prop; readonly Camera eye; readonly RenderTexture rt; readonly Transform oval; readonly Mesh mesh; static readonly int BaseMap = Shader.PropertyToID("_BaseMap"), BaseColor = Shader.PropertyToID("_BaseColor"), EmissionMap = Shader.PropertyToID("_EmissionMap"), Emission = Shader.PropertyToID("_EmissionColor"), Follows = Shader.PropertyToID("_EmissionLayer");
            public Mirror(DeathStage s, Camera main)
            {
                prop = s.Thing("hand_mirror", s.P(.4f, 1f, .5f)); if (!main || SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
                rt = new RenderTexture(512, 640, 24, RenderTextureFormat.DefaultHDR) { name = "death mirror", antiAliasing = 2 }; var g = new GameObject("death mirror"); eye = g.AddComponent<Camera>(); eye.CopyFrom(main); eye.targetTexture = rt; eye.depth = main.depth - 2f; eye.cullingMask = main.cullingMask | 1 << 3; eye.cullingMask &= ~(1 << 16 | 1 << 9); ExtraView.NoFloorMirror(eye); eye.rect = new Rect(0f, 0f, 1f, 1f);
                const int N = 40; var v = new Vector3[N + 1]; var uv = new Vector2[N + 1]; var n = new Vector3[N + 1]; var t = new int[N * 3]; uv[N] = new Vector2(.5f, .5f); n[N] = Vector3.forward; for (int i = 0; i < N; i++) { float q = i * Mathf.PI * 2f / N; v[i] = new Vector3(Mathf.Cos(q) * A, Mathf.Sin(q) * B, 0f); n[i] = Vector3.forward; uv[i] = new Vector2(.5f + Mathf.Cos(q) * .5f, .5f + Mathf.Sin(q) * .5f); t[i * 3] = N; t[i * 3 + 1] = i; t[i * 3 + 2] = (i + 1) % N; }
                mesh = new Mesh { name = "oval", vertices = v, uv = uv, normals = n, triangles = t }; var o = new GameObject("death mirror glass") { layer = 12 }; oval = o.transform; o.AddComponent<MeshFilter>().sharedMesh = mesh; var r = o.AddComponent<MeshRenderer>(); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; var lit = Shader.Find("Universal Render Pipeline/Unlit"); Material m; if (lit) { m = new Material(lit); m.SetTexture(BaseMap, rt); m.SetColor(BaseColor, new Color(.93f, .95f, .92f)); m.SetFloat("_Cull", 0f); } else { m = Blood.Plain("mirror", Color.black, .9f); if (m) { m.SetTexture(EmissionMap, rt); m.SetColor(Emission, Color.white); m.SetFloat(Follows, 2f); } } r.sharedMaterial = m; Blood.Room(r, s.Floor);
                s.C.OnLeave(() => { if (g) Object.Destroy(g); if (o) Object.Destroy(o); if (mesh) Object.Destroy(mesh); if (m) Object.Destroy(m); if (rt) { rt.Release(); Object.Destroy(rt); } });
            }
            /// <summary>Held at the handle; tilted so that the mouth stands in the middle of it.</summary>
            public void Place(Limb hand, Vector3 from, Vector3 head, Vector3 mouth)
            {
                if (!hand.Ok) return; Vector3 grip = hand.Point(new Vector3(.01f, -.035f, .075f)), up = Vector3.ProjectOnPlane(Vector3.up, (from - grip).normalized).normalized, mid = grip + up * .155f; mouth = Vector3.Lerp(mouth, from, .28f); Vector3 face = ((from - mid).normalized + (mouth - mid).normalized).normalized; up = Vector3.ProjectOnPlane(up, face).normalized;
                // the model lies on its back: its glass looks up, its handle points along +z of the prop
                if (prop) { var q = Quaternion.LookRotation(-up, face); prop.transform.SetPositionAndRotation(mid - q * new Vector3(0f, .017f, -Out), q); } if (!eye || !oval) return;
                oval.SetPositionAndRotation(mid + face * .0022f, Quaternion.LookRotation(face, up)); float d = Vector3.Dot(from - oval.position, face); if (d < .05f) return; Vector3 behind = from - face * (2f * d); eye.transform.SetPositionAndRotation(behind, Quaternion.LookRotation(face, up)); var m = eye.transform.InverseTransformPoint(oval.position); eye.nearClipPlane = d; eye.projectionMatrix = Matrix4x4.Frustum(m.x - A, m.x + A, m.y - B, m.y + B, d, 40f);
            }
        }
    }
}
