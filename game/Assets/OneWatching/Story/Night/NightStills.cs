using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
namespace OneWatching
{
    /// <summary>
    /// Somebody takes pictures of him all night, from behind and a little above, whenever he hides, films, puts something back, runs or enters a room. They hang on the twelve televisions of chapter four, and one lies by "Continue" in the menu.
    /// The camera is the one the monitors use, for one frame in which it has nothing else to do. Never by day, never in a scene, never against the clock, never with two.
    /// </summary>
    public sealed class NightStills
    {
        const float Behind = 2.7f, Settle = .7f, Breath = 12f; string why, place; float due = -1f, ran, last = float.NegativeInfinity; int tries, turn; (string beat, byte[] jpg)? fatal; volatile bool writing;
        public void On() { Ev.HideChanged += Hid; Ev.FilmSpotDone += Filmed; Ev.NightCounted += Counted; Ev.RoomEntered += Entered; Ev.PlayerDied += Died; Ev.PlayerRevived += Back; Ev.RunStarted += New; }
        public void Off() { Ev.HideChanged -= Hid; Ev.FilmSpotDone -= Filmed; Ev.NightCounted -= Counted; Ev.RoomEntered -= Entered; Ev.PlayerDied -= Died; Ev.PlayerRevived -= Back; Ev.RunStarted -= New; }
        static bool Night(string beat) => Beats.Chapter(beat) >= 2 && G.Game is { Mode: GameMode.Story } && G.Net is not { Active: true };
        static string Flag { get => G.Game?.Get(NightAlbum.Flag, "") ?? ""; set => G.Game?.Set(NightAlbum.Flag, value); }

        void Want(string reason, string at = null, float after = Settle) { string b = G.Story?.CurrentBeat; if (!Night(b) || !NightAlbum.Wants(Flag, b, reason) || due >= 0f && Array.IndexOf(NightAlbum.Reasons, reason) < Array.IndexOf(NightAlbum.Reasons, why)) return; why = reason; place = at; due = after; tries = 0; }
        void New() { turn++; writing = false; due = -1f; ran = 0f; fatal = null; last = float.NegativeInfinity; }
        void Hid(string id) { if (id != null) Want("hide", id, 1.1f); else if (why == "hide") due = -1f; } void Filmed(string id) => Want("clip", null, .05f); void Counted(string counter, string beat, int n) { if (counter == NightCounters.Returns) Want("care"); } void Entered(string room) { if (!string.IsNullOrEmpty(room)) Want("room", null, 1.4f); }
        // the night goes back to the checkpoint, and the picture stays: it is added when he stands there again
        void Died(string cause) { due = -1f; string b = G.Story?.CurrentBeat; if (Night(b) && NightAlbum.Wants(Flag, b, "death")) Shoot(b, "death", G.Player?.HidingIn); }
        void Back() { if (fatal is not { } f) return; fatal = null; if (NightAlbum.Wants(Flag, f.beat, "death")) Save(f.beat, "death", f.jpg); }

        /// <summary>Once a frame, from the story runner.</summary>
        public void Tick(StoryState s, float dt)
        {
            if (dt <= 0f || G.Player is not { } p || !p.Transform) return; ran = p.IsRunning ? ran + dt : 0f; if (ran > 3.5f) { ran = 0f; Want("run", null, 0f); }
            if (due < 0f) return; due -= dt; if (due > 0f) return; if (s.InCutscene || s.Reel != null || p.CameraTaken || Time.time - last < Breath && why is "room" or "run") { due = -1f; return; }
            string b = s.Beat?.Id; if (!Night(b)) { due = -1f; return; } if (Shoot(b, why, place)) { due = -1f; last = Time.time; } else due = ++tries < 4 ? .6f : -1f;
        }
        /// <summary>From behind him; of a hiding place from in front of it, where whoever looks for him would stand.</summary>
        static bool Eye(string place, out Vector3 eye, out Vector3 look)
        {
            var me = G.Player.Transform.position; eye = look = default; if (G.World == null) return false;
            if (place != null)
            {
                return G.Layout != null && G.Layout.Hide.TryGetValue(place, out var h) && Before(h, out eye, out look);
            }
            look = me + Vector3.up * 1.2f; var back = Quaternion.Euler(0f, G.Player.Transform.eulerAngles.y, 0f) * Vector3.back; for (float d = Behind; d > 1.4f; d -= .4f) { eye = me + back * d + Vector3.up * 2.35f; if (G.World.CanSee(look, eye)) return true; } return false; // from him to there: a view that begins inside a wall would not notice it
        }
        /// <summary>From in front of a hiding place, a little above.</summary>
        internal static bool Before(Layout.Anchor h, out Vector3 eye, out Vector3 look)
        {
            Vector3 at = HidePlaces.At(h); look = at + Vector3.up * .8f; eye = look; if (G.World == null) return false; string room = G.World.RoomAt(at + Vector3.up);
            // what he hides in stands in the way of its own picture: the view only has to be free as far as its front
            var front = look + h.Forward * .95f; for (float d = Behind; d > 1.4f; d -= .4f) { eye = at + h.Forward * d + Vector3.up * 2.3f; if (G.World.CanSee(front, eye) && G.World.RoomAt(eye) == room) return true; }
            // in a stall he looks at the wall, and a table has two sides
            for (float d = Behind; d > 1.4f; d -= .4f) { eye = at - h.Forward * d + Vector3.up * 2.3f; if (G.World.CanSee(look, eye) && G.World.RoomAt(eye) == room) return true; } return false;
        }
        bool Shoot(string beat, string reason, string at)
        {
            if (writing || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null || !SystemInfo.supportsAsyncGPUReadback || !Eye(at, out var eye, out var look)) return false; int mine = turn; string b = Beats.Short(beat); writing = true;
            G.World.TakePicture(eye, look, 62f, tex =>
            {
                if (!tex) { writing = false; return; }
                AsyncGPUReadback.Request(tex, 0, TextureFormat.RGBA32, r =>
                {
                    writing = false; if (r.hasError || mine != turn) return; var jpg = ImageConversion.EncodeNativeArrayToJPG(r.GetData<byte>(), GraphicsFormat.R8G8B8A8_SRGB, (uint)r.width, (uint)r.height, 0, 82).ToArray();
                    if (reason != "death") Save(b, reason, jpg); else if (G.Player is { Dead: true }) fatal = (b, jpg); else if (NightAlbum.Wants(Flag, b, reason)) Save(b, reason, jpg);
                });
            }); return true;
        }
        static void Save(string beat, string reason, byte[] jpg) { if (G.Game == null || !NightAlbum.Wants(Flag, beat, reason)) return; if (Flag.Length == 0) NightAlbum.Clear(); Flag = NightAlbum.With(Flag, beat, reason); NightAlbum.Write(beat, jpg); }
    }
}
