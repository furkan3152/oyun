using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // He walks a way he has only seen from above. Somewhere on it a film is running for sixty people.
    public sealed partial class Ch4a
    {
        static readonly string[] blockers = { "gallery_1", "gallery_2", "gallery_3" }, blockPose = { "reach", "look_over_shoulder", "hand_on_hip" };
        static bool Out(StoryContext c) => In(c, "svc_f_n home_floor home_beds home_stock home_stairs bellamys fitting") || c.Me.y < StoryContext.Pos("gallery_w").y - 2f;

        static void MemorySetup(StoryContext c)
        {
            Night(c, "security_desk", 36000, MusicState.Dread); HouseLit(true); if (c.Loading) Watch(feeds); G.Enemies?.SeatFigures("cinema", Array.Empty<Layout.Anchor>());
            // the one with HOLD on its tag has found something to hold
            var holder = Off("cinema_rear", .95f, .3f); Figure("hold", holder, StoryContext.At("cinema_rear").Yaw + 205f, "close_door"); if (G.World != null && !G.World.Prop("hold_tag")) c.Spawn("tag_hold", holder + Vector3.up * 1.22f + StoryContext.At("cinema_rear").Rot * new Vector3(-.02f, 0f, -.17f), StoryContext.At("cinema_rear").Yaw + 180f, "hold_tag", true);
        }

        // ---- c4.06
        static async Awaitable FromMemory(StoryContext c)
        {
            string version = c.Version("13"); bool foyer = false; void Task() => c.Objective("c4_06_ui_01", "cinema_box", "c4_06_ui_02_hint");
            if (version != "obey-") Task(); else c.Beside(async b => { await b.Until(() => foyer, 170f); if (!foyer) Task(); }); // whoever never did as the screen told him gets nothing told: his own words, once, and a wall nobody stands at. Only if he has lost his way does it come back
            c.Beside(HoldTheDoor); Block(c, version); if (version == "look-") c.Beside(Palm);
            using (c.Goal("goto", "gallery_s", StoryContext.Pos("gallery_s"), 2.4f)) await c.Until(() => c.Room != "security");
            c.Beside(async b =>
            {
                await b.Wait(.8f); await b.Say("c4_06_danny_04"); await b.Wait(1.5f); b.Question("c4_06_chat_01", 3f); await b.Until(() => !b.Answering, 40f); if (version == "talk+") { await b.Wait(9f); b.Aside("mind_mom_22"); }
            });
            c.Beside(async b => { IMannequin first = null; await b.Until(() => { foreach (var id in blockers) if (G.Enemies?.Mannequin(id) is { } m && m.Transform && Flat(m.Transform.position, b.Me) < 3.6f) { first = m; return true; } return false; }); await b.Until(() => !b.S.Speaking, 6f); if (first != null) await b.Say("c4_06_danny_02"); });
            if (version == "look+") c.Beside(WhereOneLooks); else c.Beside(b => Posing(b, version));
            c.Beside(async b => { await b.Until(() => foyer); if (b.Diff != Difficulty.Lost) return; await b.Wait(6f); b.SectionFails(); }); // one of his two goes dark again; its switch hangs at the arcade

            using (c.Goal("goto", "cinema_box", StoryContext.Pos("cinema_box"), 3f)) await c.Until(() => c.Room == "cinema_foyer" || c.Room == "cinema" || Out(c)); foyer = true;
            if (!Out(c))
            {
                // Everything else goes quiet. One hears a machine, and nobody.
                c.Mute(.7f, 3f); c.LoopAt("projector_loop", StoryContext.Up("cinema_projector", 2.6f), .8f, 26f); c.Loop("popcorn_loop", c.S.Point("popcorn", StoryContext.Up("cinema_popcorn", 1.4f), Quaternion.identity), .35f, 12f); c.SfxAt("far_music", "cinema_popcorn", .35f, 2.8f);
                using var film = new Audience(); c.OnLeave(film.Dispose); film.Show(); c.Beside(async b => { while (true) { film.Clap(b.Now); await b.Frame(); } }); using var reels = c.Reels((dark, fade) => film.Dark = dark);
                c.Beside(async b => { await b.Until(() => b.Room == "cinema"); await b.Wait(1.4f); await b.Say("c4_06_danny_05"); });
                // Bright: he may walk, they look at the film. Dark: sixty heads turn, and whoever stands is one of them.
                while (!Out(c)) { bool dark = G.Enemies is { DarkFrame: true }; using var g = dark && c.Room == "cinema" ? c.Goal("wait", "reel") : c.Goal("goto", "cinema_rear", StoryContext.Pos("cinema_rear") + StoryContext.At("cinema_rear").Forward * 2.4f, 1f); await c.Until(() => Out(c) || G.Enemies is { DarkFrame: var d } && d != dark, 8f); }
            }
            c.Mute(0f, 3f); await c.Wait(.6f);
        }

        /// <summary>The door has a closer and wants to fall shut. It does not get to.</summary>
        static async Awaitable HoldTheDoor(StoryContext c) { while (true) { if (G.World?.Door("d_cin_rear") is { } d && d.Openness < .85f) d.Open(.5f); await c.Wait(1.5f); } }

        /// <summary>One, two or three on the way he has learned by heart, each of them a step beside it. There is always room to pass.</summary>
        static void Block(StoryContext c, string version)
        {
            bool wall = version == "obey-"; var state = version == "look+" ? MannequinState.Prop : MannequinState.Stalker; // nobody is asked to look at one and away from another

            var way = new List<Vector3>(); if (G.World == null || !G.World.TryPath(StoryContext.Pos("gallery_s"), StoryContext.Pos("cinema_box"), way) || way.Count < 2) return; float len = 0f; for (int i = 1; i < way.Count; i++) len += Flat(way[i - 1], way[i]); int n = c.ByDiff(1, 2, 3); float[] at = n == 1 ? new[] { .6f } : n == 2 ? new[] { .4f, .8f } : new[] { .3f, .56f, .84f };
            for (int k = 0; k < n; k++)
            {
                float left = len * at[k]; for (int i = 1; i < way.Count; i++) { float s = Flat(way[i - 1], way[i]); if (left > s) { left -= s; continue; } var d = (way[i] - way[i - 1]).normalized; float side = wall || k % 2 == 0 ? 1.25f : -1.25f; var p = way[i - 1] + d * left + Vector3.Cross(Vector3.up, d) * side; if (Hole(p)) p -= Vector3.Cross(Vector3.up, d) * side * (wall ? .5f : 2f); if (!Hole(p) && (c.Loading || Unseen(p))) Figure(blockers[k], p, YawTo(p, way[i - 1]), blockPose[k], state); break; }
            }
        }

        static bool Hole(Vector3 p) { if (G.Layout != null) foreach (var h in G.Layout.Holes) if (Mathf.Abs(h.Center.y - p.y) < 1f && Mathf.Abs(p.x - h.Center.x) < h.Size.x * .5f + .6f && Mathf.Abs(p.z - h.Center.z) < h.Size.z * .5f + .6f) return true; return false; }

        /// <summary>He stands among the cardboard friends in front of the cinema and holds a pose, badly. Nobody has to look at him twice. Later, where nobody is, rings run along a rail, once.</summary>
        static async Awaitable Posing(StoryContext c, string version)
        {
            var p = G.Enemies?.Peeky; var at = Off("cinema_box", -1.5f, -3.4f); await c.Until(() => c.Near("gallery_w", 7f) || c.Near(at, 14f)); if (p == null || p.State != PeekyState.Dormant || !Unseen(at)) return; p.Appear(at, YawTo(at, c.Me), PeekyState.Display); p.SetPose("statue"); var head = at + Vector3.up * 2f;
            if (await c.Until(() => c.Near(at, 9f) && G.Player != null && G.Player.Sees(head, 0f) && G.World.CanSee(G.Player.EyePos, head), 60f)) { await c.Until(() => !c.S.Speaking, 5f); await c.Say("c4_06_danny_03"); }
            await c.Until(() => p.State is not PeekyState.Display || Unseen(at, 1.9f) && !c.Near(at, 6f), 90f); if (p.State is not PeekyState.Display) return; p.Vanish(); await c.Wait(7f); await c.Until(() => !c.S.Speaking && !In(c, "cinema"), 60f); Rings(c, version);
        }
        /// <summary>Somewhere in the rooms ahead a curtain is drawn. For somebody who hides it is not just anywhere: it is the kind of place he has used all night.</summary>
        static void Rings(StoryContext c, string version) { var rail = (version == "hide+" ? Taken() : null)?.Pos ?? StoryContext.Pos("home_entry"); c.Sfx("curtain_open", rail + Vector3.up * 1.8f, 1f); c.Caption("cap_rings", rail); }

        /// <summary>For somebody who checks everything twice: he stands where one checks. Down the gallery, inside the door, before the next door. Look at him and he comes, and in the end he lays his glove over the eyes that will not leave him alone. Look at the floor, and there is a floor.</summary>
        static async Awaitable WhereOneLooks(StoryContext c)
        {
            var p = G.Enemies?.Peeky; if (p == null) return; Vector3 box = StoryContext.Pos("cinema_box"); var places = new[] { StoryContext.Pos("gallery_w") + new Vector3(-1.6f, 0f, 2f), box + new Vector3(-6.4f, 0f, -1.2f), box + new Vector3(-.9f, 0f, .8f) }; bool arm = false, tired = false;
            void Did(string what) { if (what == "arms_length") arm = true; else if (what.StartsWith("perform", StringComparison.Ordinal)) tired = true; } Ev.PeekyDid += Did; c.OnLeave(() => { Ev.PeekyDid -= Did; if (p.State is PeekyState.Lurk or PeekyState.Perform) p.Vanish(); });
            foreach (var at in places)
            {
                float near = Flat(at, c.Me); await c.Until(() => (near = Mathf.Min(near, Flat(at, c.Me))) < 7f || near < 19f && Unseen(at, 1.9f)); if (near < 7f) continue; // he was too quick for this one
                if (p.State != PeekyState.Dormant) return; arm = tired = false; p.Appear(at, YawTo(at, c.Me), PeekyState.Lurk); p.Lethal = false; Vector3 Head() => p.Transform ? p.Transform.position + Vector3.up * 2f : at + Vector3.up * 2f;
                c.Beside(async b => { if (await b.Until(() => b.Looking(Head(), 16f) && !Unseen(at, 1.9f), 40f)) { b.Sfx("lens_focus", Head(), .7f); b.Caption("cap_lens", Head()); } }); // the sign: it turns toward his eyes, long before anybody walks
                await c.Until(() => arm || p.State is not (PeekyState.Lurk or PeekyState.Perform) || Unseen(Head(), 0f) && (tired || (near = Mathf.Min(near, Flat(Head(), c.Me))) < 5f && Flat(Head(), c.Me) > 7f)); if (p.State is PeekyState.Chase or PeekyState.Search) return;
                if (!arm) { p.Vanish(); continue; }
                c.Sfx("palm_lens", G.Player?.EyePos ?? c.Me, .9f); G.Player?.Shake(.35f, .3f); await c.Fade(1f, .14f); p.Vanish(); await c.Wait(.5f); c.Sfx("breath_in_close", c.Me + Vector3.up * 1.7f, .6f); await c.Wait(.9f); await c.Fade(0f, .5f);
            }
            await c.Until(() => c.Room == "cinema"); await c.Until(() => !c.S.Speaking && !In(c, "cinema"), 60f); Rings(c, "look+");
        }

        /// <summary>For somebody who does not look: he has one hand on the wall, and feels it go by. Then something answers each stroke, a step ahead of him. Then, for one step, the wall is a hand. It does nothing; and where it was there is only wall.</summary>
        static async Awaitable Palm(StoryContext c)
        {
            const float Reach = .78f; Vector3 last = c.Me; int strokes = 0; bool Beside(Vector3 way, float right, float on, out RaycastHit hit) { hit = default; var from = c.Me + Vector3.up * 1.12f + way * on; return !Physics.Raycast(c.Me + Vector3.up * 1.12f, way, on + .2f, 1 << 8, QueryTriggerInteraction.Ignore) && Physics.Raycast(from, Vector3.Cross(Vector3.up, way) * right, out hit, Reach, 1 << 8, QueryTriggerInteraction.Ignore); }
            while (true)
            {
                await c.Until(() => Flat(last, c.Me) > .7f); var way = c.Me - last; way.y = 0f; way.Normalize(); last = c.Me; if (!In(c, "concourse_f cinema_foyer") || G.Player is not { HidingIn: null }) { strokes = 0; continue; } float right = Beside(way, 1f, 0f, out var hit) ? 1f : -1f; if (right < 0f && !Beside(way, -1f, 0f, out hit) || (G.World?.LightAt(c.Me + Vector3.up) ?? 1f) > .35f) continue;
                strokes++; c.Sfx("cloth_move", hit.point, .16f, 1.3f); G.Player?.Shake(.03f, .12f); if (strokes < 5) continue; if (!Beside(way, right, .95f, out var ahead)) { strokes = 4; continue; }
                await c.Wait(.3f); c.Sfx("cloth_move", ahead.point, .3f, .85f); G.Player?.Shake(.015f, .1f); if (strokes < 8 || !Unseen(ahead.point, 0f) && (G.World?.LightAt(ahead.point) ?? 1f) > .12f) continue;
                var hand = c.Spawn("mannequin_hand", ahead.point + ahead.normal * .036f, 0f, "in_the_wall", false); if (hand) hand.transform.rotation = Quaternion.LookRotation(Vector3.up, -ahead.normal); var there = ahead.point; c.OnLeave(() => G.World?.Despawn("in_the_wall"));
                if (await c.Until(() => Flat(there, c.Me) < .8f && Vector3.Dot(there - c.Me, way) < .3f || Flat(there, c.Me) > 2.4f, 25f) && Flat(there, c.Me) < 1.2f) { c.Sfx("mannequin_hand", there, .8f); c.Sfx("breath_in_close", there, .4f); G.Player?.Shake(.24f, .35f); }
                await c.Until(() => Unseen(there, 0f)); await c.Wait(.4f); await c.Until(() => Unseen(there, 0f)); G.World?.Despawn("in_the_wall"); return;
            }
        }

        /// <summary>What nobody ever cut away: the people of 1996, being shown when to clap. Four soft pictures, drawn once; the machine shows them one after the other.</summary>
        sealed class Audience : IDisposable
        {
            const int W = 192, H = 84; readonly Texture2D[] frames = new Texture2D[4]; int shown = -1; bool gone; public bool Dark;
            public void Show()
            {
                var px = new float[W * H]; var out32 = new Color32[W * H]; for (int f = 0; f < frames.Length; f++)
                {
                    for (int i = 0; i < px.Length; i++) px[i] = .34f + .1f * (i / W) / H; var rng = new System.Random(1996);
                    for (int row = 0; row < 4; row++)
                    {
                        float y = H * (.9f - row * .21f), size = 6.2f + row * 2.1f; int n = 13 - row * 2; for (int k = 0; k < n; k++)
                        {
                            float x = W * (k + .5f + row % 2 * .5f) / (n + .5f) + (float)(rng.NextDouble() - .5) * size * .5f, tone = .62f + .3f * (float)rng.NextDouble(), beat = Mathf.Abs(((f + k * .37f + row * .21f) % 4f) / 2f - 1f), open = size * (.12f + .75f * beat);
                            Blob(px, x, y - size * 1.75f, size * 1.25f, size * 1.05f, .2f + .22f * tone); Blob(px, x, y, size * .62f, size * .8f, tone); Blob(px, x, y + size * .62f, size * .66f, size * .42f, .16f); Blob(px, x - size * .22f, y + size * .08f, size * .1f, size * .09f, .14f); Blob(px, x + size * .22f, y + size * .08f, size * .1f, size * .09f, .14f); Blob(px, x - open, y - size * 1.35f, size * .24f, size * .36f, tone * .97f); Blob(px, x + open, y - size * 1.35f, size * .24f, size * .36f, tone * .97f);
                        }
                    }
                    for (int i = 0; i < px.Length; i++) { float u = i % W / (float)W - .5f, v = i / W / (float)H - .5f, k = Mathf.Clamp01(px[i] * (1.12f - 1.1f * (u * u + v * v)) + (float)(rng.NextDouble() - .5) * .05f); out32[i] = new Color32((byte)(k * 226f), (byte)(k * 238f), (byte)(k * 255f), 255); }
                    var t = frames[f] = new Texture2D(W, H, TextureFormat.RGBA32, false) { name = "audience " + f, wrapMode = TextureWrapMode.Clamp }; t.SetPixels32(out32); t.Apply(false, true);
                }
            }
            static void Blob(float[] px, float cx, float cy, float rx, float ry, float tone)
            {
                int x0 = Mathf.Max(0, (int)(cx - rx - 1f)), x1 = Mathf.Min(W - 1, (int)(cx + rx + 1f)), y0 = Mathf.Max(0, (int)(cy - ry - 1f)), y1 = Mathf.Min(H - 1, (int)(cy + ry + 1f)); for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { float dx = (x - cx) / rx, dy = (y - cy) / ry, k = Mathf.Clamp01((1f - Mathf.Sqrt(dx * dx + dy * dy)) * 3f); px[y * W + x] = Mathf.Lerp(px[y * W + x], tone, k); }
            }
            /// <summary>Four pictures a second; their hands come together, and one hears only the machine.</summary>
            public void Clap(float now) { if (gone) return; int want = Dark ? 99 : (int)(now * 5f) % frames.Length; if (want == shown) return; shown = want; G.World?.SetScreen("cinema_screen", Dark ? Texture2D.blackTexture : frames[want]); }
            public void Dispose() { if (gone) return; gone = true; G.World?.SetScreen("cinema_screen", null); foreach (var f in frames) if (f) UnityEngine.Object.Destroy(f); }
        }
    }
}
