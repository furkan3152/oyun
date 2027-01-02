using System;
using UnityEngine;
namespace OneWatching
{
    // The place where the letters stand. Where the plan of the mall has no deck there, boards are laid: up over the wall of the roof, a floor on posts, a rail all round. It is a place of work: the one gap in the rail is where the chair hangs, and nobody walks through it.
    public sealed partial class CoopNight3
    {
        const float DeckW = 7f, DeckE = 15f, DeckN = 15.3f, DeckS = 24f; static bool OwnDeck => G.Layout == null || !G.Layout.Has("sign_winch");
        sealed class Rig { public Transform Drum, CrankA, CrankB, Seat, Rope, Board; public Vector3 SeatAt; }
        static Rig rig;
        /// <summary>The boards go with a scene and come with the next one. Whoever stood on them while the night was taken up again has fallen onto the low roof below, and from there no way leads anywhere.</summary>
        static async Awaitable OnBoards(StoryContext c)
        {
            float t = 0f, last = 0f; while (true)
            {
                var p = c.Me; float s = South(p); bool below = G.Player is { Dead: false } && Plays(I) && p.y > 3f && p.y < 12.6f && p.x > DeckW - 8f && p.x < DeckE + 8f && s > 15f && s < DeckS + 1f && Mathf.Abs(p.y - last) < .02f && G.Player.Transform.TryGetComponent<CharacterController>(out var feet) && feet.enabled && feet.isGrounded && G.World?.RoomAt(p) is null or "";
                last = p.y; t = below ? t + c.Dt : 0f; if (t > .3f) { t = 0f; G.Player.Teleport(DeckTop, 180f); } await c.Frame();
            }
        }
        /// <summary>Floor, rail, letters, winch, chair. Both machines build it for themselves, from nothing but the places.</summary>
        static Rig Deck(StoryContext c, bool drumHangs, bool chair)
        {
            var r = rig = new Rig(); c.OnLeave(() => { if (rig == r) rig = null; }); if (OwnDeck) c.Beside(OnBoards);
            Vector3 P(float x, float y, float z) => new(x, y, -z); float midX = (DeckW + DeckE) * .5f, midZ = (DeckN + DeckS) * .5f;
            if (OwnDeck)
            {
                Block(c, "deck", P(midX, 12.92f, midZ), new Vector3(DeckE - DeckW, .16f, DeckS - DeckN), Wood, solid: true); foreach (float x in new[] { DeckW + .2f, DeckE - .2f }) for (float z = DeckN + .4f; z < DeckS; z += 4f) Block(c, "post", P(x, 11.4f, z), new Vector3(.14f, 3f, .14f), Rust);
                // up and over: two ramps and one landing on the wall
                float up = Mathf.Atan2(1.15f, 2.15f) * Mathf.Rad2Deg, len = Mathf.Sqrt(1.15f * 1.15f + 2.15f * 2.15f) + .1f; Block(c, "boards_up", P(10f, 13.53f, 13.65f), new Vector3(1.7f, .08f, len), Wood, turn: Quaternion.Euler(up, 0f, 0f), solid: true); Block(c, "boards_top", P(10f, 14.11f, 15.02f), new Vector3(1.7f, .08f, .8f), Wood, solid: true); Block(c, "boards_down", P(10f, 13.53f, 16.4f), new Vector3(1.7f, .08f, len), Wood, turn: Quaternion.Euler(-up, 0f, 0f), solid: true);
                foreach (float x in new[] { 9.1f, 10.9f }) Block(c, "hand_rail", P(x, 14.95f, 15.02f), new Vector3(.05f, .05f, 1.6f), Yellow);
                void Rail(Vector3 at, Vector3 size, Color? see = null) { var t = Block(c, "rail", at, size, see ?? Rust, solid: true); if (see == null) return; if (t.TryGetComponent<Renderer>(out var m)) m.enabled = false; } // the solid part is as high as a chest; what one sees is two bars
                foreach (var (at, size) in new[] { (P(DeckW, 13.6f, midZ), new Vector3(.08f, 1.2f, DeckS - DeckN)), (P(DeckE, 13.6f, midZ), new Vector3(.08f, 1.2f, DeckS - DeckN)), (P(midX, 13.6f, DeckS - .1f), new Vector3(DeckE - DeckW, 1.2f, .08f)), (P(8f, 13.6f, DeckN + .1f), new Vector3(2.1f, 1.2f, .08f)), (P(13f, 13.6f, DeckN + .1f), new Vector3(4.1f, 1.2f, .08f)) })
                { Rail(at, size, Color.clear); foreach (float h in new[] { 13.55f, 14.1f }) { bool front = Mathf.Abs(at.z + DeckS) < .5f; if (!front) Block(c, "bar", new Vector3(at.x, h, at.z), new Vector3(Mathf.Max(.05f, size.x), .05f, Mathf.Max(.05f, size.z)), Rust); else { Block(c, "bar", P(DeckW + 1f, h, DeckS - .1f), new Vector3(2f, .05f, .05f), Rust); Block(c, "bar", P(13f, h, DeckS - .1f), new Vector3(4f, .05f, .05f), Rust); } } }
                Block(c, "sill_board", P(10f, 13.02f, 23.9f), new Vector3(1.8f, .06f, .3f), Yellow);
                // the last two letters, from behind: sheet metal and struts. Between them one sees the lot
                Letter(c, 'L', P(13f, 13f, 23.35f)); Letter(c, 'D', P(14.1f, 13f, 23.35f));
            }
            Block(c, "winch_foot", P(9.45f, 13.35f, 22.4f), new Vector3(.08f, .7f, .7f), Steel); Block(c, "winch_foot", P(10.55f, 13.35f, 22.4f), new Vector3(.08f, .7f, .7f), Steel); Block(c, "axle", P(10f, 13.72f, 22.4f), new Vector3(.05f, .85f, .05f), Steel, shape: PrimitiveType.Cylinder, turn: Quaternion.Euler(0f, 0f, 90f));
            Block(c, "arm", P(10f, 15.6f, 23.7f), new Vector3(.1f, .1f, 2.5f), Yellow); Block(c, "arm_post", P(10f, 14.3f, 22.7f), new Vector3(.1f, 2.7f, .1f), Yellow);
            if (drumHangs) { r.Drum = Holder(c, "winch_drum", P(10f, 13.72f, 22.4f)); var g = Thing(c, "drum_winch", P(10f, 13.72f, 22.4f), 0f, "winch_spool"); if (g) { var b = Bounds_(g); g.transform.localScale *= .72f / Mathf.Max(.2f, Mathf.Max(b.size.x, b.size.y, b.size.z)); g.transform.rotation = Quaternion.Euler(0f, 0f, 90f); g.transform.position += r.Drum.position - Bounds_(g).center; g.transform.SetParent(r.Drum, true); } else Block(c, "spool", Vector3.zero, new Vector3(.6f, .35f, .6f), Wood, r.Drum, PrimitiveType.Cylinder, Quaternion.Euler(0f, 0f, 90f)); }
            if (chair)
            {
                r.CrankA = CrankOf(c, "crank_a", P(9.2f, 13.72f, 22.4f), -1f); r.CrankB = CrankOf(c, "crank_b", P(10.8f, 13.72f, 22.4f), 1f); r.CrankB.gameObject.SetActive(false); r.SeatAt = ChairUp; r.Seat = Holder(c, "bosun_chair", ChairUp);
                Block(c, "seat_board", new Vector3(0f, .5f, 0f), new Vector3(.62f, .05f, .32f), Wood, r.Seat); foreach (float x in new[] { -.28f, .28f }) Block(c, "seat_rope", new Vector3(x * .5f, 1.2f, 0f), new Vector3(.025f, .75f, .025f), Chalk, r.Seat, PrimitiveType.Cylinder, Quaternion.Euler(0f, 0f, x > 0f ? 11f : -11f)); Block(c, "plate", new Vector3(0f, .43f, .17f), new Vector3(.3f, .1f, .01f), Brass, r.Seat); r.Rope = Block(c, "rope", ChairUp, Vector3.one * .02f, Chalk, shape: PrimitiveType.Cylinder); SeatTo(0f);
            }
            Physics.SyncTransforms(); // between two scenes the boards are gone for some frames: whoever stood on them stands on them again
            if (OwnDeck && G.Player is { Dead: false } me && me.Transform) { var at = me.Transform.position; if (at.x > DeckW && at.x < DeckE && South(at) > DeckN && South(at) < DeckS && at.y > 9f && at.y < 12.99f) me.Teleport(new Vector3(Mathf.Clamp(at.x, DeckW + .5f, DeckE - .5f), 13.03f, -Mathf.Clamp(South(at), DeckN + .6f, DeckS - .6f)), me.Transform.eulerAngles.y); }
            return r;
        }
        static Bounds Bounds_(GameObject g) { var b = new Bounds(g.transform.position, Vector3.zero); bool any = false; foreach (var x in g.GetComponentsInChildren<Renderer>()) if (any) b.Encapsulate(x.bounds); else { b = x.bounds; any = true; } return b; }
        static Transform Holder(StoryContext c, string name, Vector3 at) { var g = new GameObject(name); g.transform.SetParent(c.S.Root, false); g.transform.position = at; c.OnLeave(() => { if (g) UnityEngine.Object.Destroy(g); }); return g.transform; }
        static Transform CrankOf(StoryContext c, string name, Vector3 at, float side) { var h = Holder(c, name, at); Block(c, name + "_arm", new Vector3(side * .03f, -.16f, 0f), new Vector3(.03f, .34f, .05f), Steel, h); Block(c, name + "_grip", new Vector3(side * .11f, -.31f, 0f), new Vector3(.04f, .08f, .04f), Brass, h, PrimitiveType.Cylinder, Quaternion.Euler(0f, 0f, 90f)); return h; }
        static void Letter(StoryContext c, char which, Vector3 at) { void B(float x, float y, float w, float h) => Block(c, "letter_" + which, at + new Vector3(x, y, 0f), new Vector3(w, h, .12f), Chalk, solid: true); B(-.3f, .95f, .2f, 1.7f); if (which == 'L') B(.05f, .2f, .6f, .2f); else { B(.02f, .2f, .5f, .2f); B(.02f, 1.7f, .5f, .2f); B(.3f, .95f, .2f, 1.35f); } Block(c, "strut", at + new Vector3(0f, .7f, .35f), new Vector3(.05f, 1.6f, .05f), Rust, turn: Quaternion.Euler(-28f, 0f, 0f)); }
        /// <summary>Sixteen turns: half of the first swings it out over the edge, the rest lets it down.</summary>
        static Vector3 SeatAt(float turn) { var over = new Vector3(ChairDown.x, 13.15f, ChairDown.z); if (turn <= Winch.HalfTurn) return Vector3.Lerp(ChairUp, over, Mathf.SmoothStep(0f, 1f, turn / Winch.HalfTurn)); return Vector3.Lerp(over, ChairDown, (turn - Winch.HalfTurn) / (Winch.Turns - Winch.HalfTurn)); }
        static void SeatTo(float turn)
        {
            if (rig is not { } r || !r.Seat) return; r.SeatAt = SeatAt(turn); r.Seat.position = r.SeatAt; var top = new Vector3(r.SeatAt.x, 15.55f, Mathf.Lerp(ChairUp.z, ChairDown.z, Mathf.Clamp01(turn / Winch.HalfTurn))); var low = r.SeatAt + Vector3.up * 1.95f; if (r.Rope) { r.Rope.position = (top + low) * .5f; r.Rope.localScale = new Vector3(.025f, Mathf.Max(.01f, (top - low).magnitude * .5f), .025f); }
            if (r.Drum) r.Drum.rotation = Quaternion.Euler(turn * 360f, 0f, 0f); if (r.CrankA) r.CrankA.rotation = Quaternion.Euler(turn * 360f, 0f, 0f); if (r.CrankB) r.CrankB.rotation = Quaternion.Euler(turn * 360f + 180f, 0f, 0f);
        }
    }
}
