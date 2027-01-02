using System;
using UnityEngine;
namespace OneWatching
{
    /// <summary>8, the last run: the shears. One of the seven, at last near enough. He is taken by the shoulders, turned to the front, and gets the two lines at the mouth that they all have. Whoever looks sees nobody move: it happens whenever he blinks. Then the light comes on, and there is applause.</summary>
    public sealed class Death8 : DeathScene
    {
        public override string Id => "8"; public override float Seconds => 9.8f;
        public override async Awaitable Play(StoryContext c, DeathShot d)
        {
            if (!DeathStage.Ready) return; var s = new DeathStage(c, d, false); s.NoArms(); var m = Nearest(s); if (m == null || !m.Transform) return; m.Visible = true; if (G.Enemies.Peeky is { } he && he.Transform && (he.Transform.position - s.Floor).sqrMagnitude < 7f) he.Vanish();
            var front = Turned(s); var shears = new Shears(s); var work = Work.Comes; Limb r = null, l = null; float flinch = 0f; Trickle onBlade = null, onHand = null; bool brief = d.Brief; string room = G.World?.RoomAt(s.Floor); void Key() => s.OneLamp(s.P(1.1f, 2.15f, .42f), s.P(0f, 1.52f, .32f), .6f, false, .35f, 74f); Key(); /* until the light of the house comes on */
            void Place(float gap, string pose, bool hands)
            {
                m.SetPose(pose); m.Teleport(s.P(0f, 0f, gap), DeathStage.Yaw(-s.Front)); m.TurnHeadTo(s.Eye); if (!hands) { r?.Let(); l?.Let(); r?.Learn(); l?.Learn(); return; }
                if (r == null) { var asset = DeathStage.Asset("Contestant_" + m.Number); r = s.Hands.Add(m.Transform, true, asset, true); l = s.Hands.Add(m.Transform, false, asset, true); r.Lag = l.Lag = r.Tremor = l.Tremor = 0f; } else { r.Learn(); l.Learn(); } Hold();
            }
            // nothing here is a movement. It is one picture after the other, and between two of them he has blinked
            void Hold()
            {
                if (work is Work.Shoulders or Work.Turned) { r.At(s.P(-.235f, 1.47f, .125f), s.V(.35f, .12f, -1f), s.V(-.4f, 1f, .1f), .42f); l.At(s.P(.235f, 1.47f, .125f), s.V(-.35f, .12f, -1f), s.V(.4f, 1f, .1f), .42f); return; } if (work < Work.Raised || work > Work.RightShut) return;
                // the left hand at his jaw holds the face to the light; the right one has the shears
                bool raised = work == Work.Raised, left = work is Work.LeftOpen or Work.LeftShut, open = work is Work.Raised or Work.LeftOpen or Work.RightOpen; l.At(s.P(.095f, 1.505f, .115f), s.V(-.35f, .75f, -.45f), s.V(.75f, .1f, .55f), .3f); Vector3 tip = raised ? s.P(-.10f, 1.65f, .37f) : s.P(left ? -.030f : .030f, 1.60f, .115f), way = (raised ? s.V(.10f, .92f, -.25f) : left ? s.V(.22f, .22f, -1f) : s.V(.46f, .20f, -1f)).normalized, screw = tip - way * .150f;
                shears.Lay(screw, way, s.V(0f, 1f, .1f), open ? raised ? 6f : 12f : 0f); r.At(screw - way * .165f + s.V(-.02f, -.02f, 0f), Vector3.Slerp(way, s.V(.5f, .2f, -.5f), .25f), s.V(-.75f, .65f, .1f), .55f);
            }
            void Blink(Action then, float dark = .07f) => c.Beside(async b => { await b.Fade(1f, .05f); then(); await b.Wait(dark); await b.Fade(0f, .06f); });
            void Next(Work w) => Blink(() => { work = w; if (r != null) Hold(); c.Sfx("mannequin_hand", s.Eye, .6f); });
            void Snip(Work w)
            {
                Blink(() => { work = w; if (r != null) Hold(); }, .16f); Heard.Play("kill_shears", s.Eye); c.Sfx("danny_gasp", s.Eye, w == Work.LeftShut ? 1f : .75f, 1.07f); G.Player.Shake(.17f, .4f); flinch = 1f; bool first = onBlade == null; onBlade ??= shears.Red(s); if (first && l is { Ok: true }) onHand = s.Red(l, "finger_tips", .10f, .62f, false); if (onBlade != null) onBlade.Down = first ? .6f : 1f; if (onHand != null) onHand.Down = first ? .55f : 1f;
            }
            void House()
            {
                work = Work.House; if (G.World != null) G.World.Hush = 1f; shears.Shown = false; Place(1.55f, "present", false); c.Sfx("lamp_on", s.Eye + Vector3.up * 1.5f); if (room != null) G.World?.SetPower(room, LightLayer.Main, 1f, 0f); foreach (var o in G.Enemies.Mannequins) if (o != m && o.Transform && (o.Transform.position - s.Floor).sqrMagnitude < 200f) { o.TurnHeadTo(s.Eye); o.SetPose("clap_shut"); }
            }
            void Each(float t)
            {
                flinch = Mathf.MoveTowards(flinch, 0f, c.Dt * 1.3f); bool near = work is >= Work.LeftOpen and <= Work.RightShut; float side = work is Work.LeftOpen or Work.LeftShut ? -1f : near ? 1f : 0f, breath = Mathf.Sin(t * (near ? 8f : 4.2f)) * .006f; s.Eye = s.P(.007f * side, DeathStage.Tall + breath, .012f * flinch); s.On = s.Eye + s.V(.03f * side, near ? -.17f : -.05f, 1f); s.Roll = 3f * side + 2.5f * flinch * Mathf.Sin(t * 33f); s.Lag = flinch > .4f ? .05f : .24f; s.Fov = work is >= Work.Raised and < Work.House ? 42f : 0f;
            }
            void Turn() { s.Front = front; Key(); work = Work.Turned; Place(.58f, "stand", true); Each(3f); s.Jump(); }
            void ToWork(Work w) { work = w; shears.Shown = true; Place(.60f, "stand", true); c.Sfx("mannequin_hand", s.Eye, .9f); }
            if (brief) { s.Front = front; Key(); ToWork(Work.LeftOpen); await s.Short(Each, (.12f, () => Snip(Work.LeftShut)), (.72f, () => Blink(House)), (.9f, () => c.Sfx("clap_one", s.Eye + front * 3f))); return; }
            Place(1.3f, "reach", false); c.Beside(async b => { await b.Wait(1.8f); s.Photo(); }); bool full = !Blood.Reduced;
            await s.Run(full ? 9.4f : 7.4f, Each, (0f, () => c.Sfx("danny_breath", s.Eye)), (.8f, () => { c.Sfx("mannequin_scrape", s.P(0f, 0f, .9f)); Blink(() => Place(.86f, "reach_low", false)); }), (1.5f, () => { c.Sfx("mannequin_grab", s.Eye); Blink(() => { work = Work.Shoulders; Place(.58f, "stand", true); }); }), (2.3f, () => { c.Sfx("foot_shuffle", s.Floor, .9f); c.Sfx("cloth_move", s.Eye, .8f); Blink(Turn, .2f); }), (3.5f, () => Blink(() => ToWork(Work.Raised))), (4.0f, () => c.Sfx("danny_breath_hold", s.Eye)), (4.3f, () => { Heard.Play("kill_shears_open", s.Eye); Next(Work.LeftOpen); }), (5.0f, () => Snip(Work.LeftShut)), (5.45f, () => Heard.Play("kill_drop", s.P(0f, 0f, .2f), .8f)),
                (5.8f, () => { if (full) { Heard.Play("kill_shears_open", s.Eye, .8f, 1.1f); Next(Work.RightOpen); } else Blink(House); }), (6.2f, () => { if (!full) c.Sfx("applause_small", s.P(0f, 1f, 5f)); }), (6.5f, () => { if (full) Snip(Work.RightShut); }), (7.2f, () => { if (full) Blink(House); }), (7.6f, () => { if (full) c.Sfx("applause_small", s.P(0f, 1f, 5f)); }), (8.1f, () => c.Sfx("danny_shiver", s.Eye, .8f)), (8.5f, () => c.Sfx("applause_big", s.P(0f, 1f, 7f), .55f)));
            s.Photo(); await c.Frame();
        }
        enum Work { Comes, Shoulders, Turned, Raised, LeftOpen, LeftShut, RightOpen, RightShut, House }
        static IMannequin Nearest(DeathStage s)
        {
            IMannequin best = null; float near = 36f; foreach (var o in G.Enemies.Mannequins) { if (o == null || !o.Transform || !o.Visible || o.State == MannequinState.Seated || Child(o)) continue; float q = (o.Transform.position - s.Floor).sqrMagnitude; if (q < near) { near = q; best = o; } } if (best != null) return best; var own = G.Enemies.SpawnMannequin("kill_tailor", s.P(0f, 0f, 1.3f), DeathStage.Yaw(-s.Front), "reach", 1); s.C.OnLeave(() => G.Enemies?.Despawn("kill_tailor")); return own;
        }
        /// <summary>One of the seven is a child of a metre twenty. It does nobody any harm, and it could not reach his mouth.</summary>
        static bool Child(IMannequin o) => DeathStage.Find(o.Transform, "Head") is { } top && top.position.y - o.Transform.position.y < 1.35f;
        /// <summary>To the front: where there is the most room, there is the audience.</summary>
        static Vector3 Turned(DeathStage s) { var a = DeathStage.Free(s.Floor, Quaternion.Euler(0f, 78f, 0f) * s.Front, DeathStage.Tall, 2.6f); return Vector3.Angle(a, s.Front) < 25f || Vector3.Dot(a, -s.Front) > .93f ? DeathStage.Free(s.Floor, Quaternion.Euler(0f, -78f, 0f) * s.Front, DeathStage.Tall, 1.4f) : a; }

        /// <summary>Tailor's shears: two halves about a screw. The model lies on its side, the blades point to -x.</summary>
        sealed class Shears
        {
            readonly GameObject go; readonly Transform a, b; readonly Quaternion restA, restB; readonly Vector3 screw;
            public Shears(DeathStage s) { go = s.Thing("tailor_shears", s.P(0f, 1f, .5f)); if (!go) return; var t = go.transform; a = DeathStage.Find(t, "blade_a"); b = DeathStage.Find(t, "blade_b"); var inv = Quaternion.Inverse(t.rotation); if (a) { restA = inv * a.rotation; screw = t.InverseTransformPoint(a.position); } if (b) restB = inv * b.rotation; Shown = false; }
            public bool Shown { set { if (go) go.SetActive(value); } }
            /// <param name="open">degrees of each half; the model has nine</param>
            public void Lay(Vector3 at, Vector3 blades, Vector3 flat, float open)
            {
                if (!go) return; var q = Quaternion.LookRotation(Vector3.Cross(-blades, Vector3.ProjectOnPlane(flat, blades).normalized), Vector3.ProjectOnPlane(flat, blades)); go.transform.SetPositionAndRotation(at - q * screw, q); if (a) a.rotation = q * Quaternion.AngleAxis(open - 9f, Vector3.up) * restA; if (b) b.rotation = q * Quaternion.AngleAxis(9f - open, Vector3.up) * restB;
            }
            public Trickle Red(DeathStage s) => go ? s.Bleed("runs", a ? a : go.transform, go.transform.TransformPoint(screw + new Vector3(-.105f, .0075f, 0f)), go.transform.rotation * Quaternion.LookRotation(Vector3.up, Vector3.left), 0f, .24f, false) : null;
        }
    }
}
