using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // The room around the player.
    public sealed partial class StoryContext
    {
        public void Sfx(string name, Vector3? at = null, float volume = 1f, float pitch = 1f) => G.Audio?.Sfx(name, at, volume, pitch); public void SfxAt(string name, string anchor, float volume = 1f, float height = 1.2f) => G.Audio?.Sfx(name, Up(anchor, height), volume);
        /// <summary>A looping sound that ends with the scene.</summary>
        public int Loop(string name, Transform follow, float volume = 1f, float maxDistance = 25f) { int h = G.Audio?.Loop(name, follow, volume, maxDistance) ?? -1; OnLeave(() => G.Audio?.StopLoop(h, 0.6f)); return h; }
        public int LoopAt(string name, Vector3 at, float volume = 1f, float maxDistance = 25f) => Loop(name, S.Point("loop", at, Quaternion.identity), volume, maxDistance);
        public void Music(MusicState m, float fade = 2f) => G.Audio?.Music(m, fade); public void Mute(float amount, float fade = 1f) { G.Audio?.WorldMute(amount, fade); if (amount != 0f) OnLeave(() => G.Audio?.WorldMute(0f, 1f)); }
        public void Power(string zones, float value, float fade = 0f, LightLayer layer = LightLayer.Main) { foreach (var z in zones.Split(' ', StringSplitOptions.RemoveEmptyEntries)) G.World?.SetPower(z, layer, value, fade); }
        public void Light(LightPreset p, float fade = 1.5f) => G.World?.SetPreset(p, fade);
        /// <summary>A room that hesitates. Skipped, but with the same result, when flicker is reduced.</summary>
        public void Flicker(string zone, float seconds, float strength = 1f, float end = -1f) { if (On(Cfg.ReduceFlicker)) { if (end >= 0f) G.World?.SetPower(zone, LightLayer.Main, end, seconds); } else G.World?.Flicker(zone, seconds, strength, end); }
        /// <summary>Only for a mall whose layout.json has no steps. Where it has, the doors of every beat stand there (IWorld.SetStep) and this does nothing.</summary>
        public void Doors(DoorPlan p)
        {
            if (G.World?.Doors == null) return;
            // a mall with steps knows its doors itself. By day it only knows "shut", and the way out would be a door like any other: it belongs to the story there too
            if (G.World.Step is { } step) { if (p.Locked.Contains(NightWork.FrontDoor) && !new NightPlan(G.Layout).IsNight(step) && G.World.Door(NightWork.FrontDoor) is { Locked: false } way) { if (way.IsOpen) way.Close(0f); way.Lock(); } return; }
            foreach (var d in G.World.Doors) { if (p.Locked.Contains(d.Id)) { if (d.IsOpen) d.Close(0f); d.Lock(); } else { d.Unlock(); if (p.Open.Contains(d.Id)) { if (!d.IsOpen) d.Open(0f); } else if (d.IsOpen) d.Close(0f); } }
        }

        /// <summary>A prop that belongs to this scene. keep = it stays for the scenes after it.</summary>
        public GameObject Spawn(string type, Vector3 pos, float yaw, string id = null, bool keep = false)
        {
            id ??= type; var old = G.World?.Prop(id); if (old) return old; var go = G.World?.SpawnProp(type, pos, yaw, id); if (!go) { WarnOnce($"prop '{type}' could not be spawned"); return null; } if (!keep) OnLeave(() => G.World?.Despawn(id)); return go;
        }
        public GameObject Spawn(string type, string anchor, string id = null, bool keep = false, float height = 0f, float forward = 0f) { var a = At(anchor); return Spawn(type, a.Pos + Vector3.up * height + a.Forward * forward, a.Yaw, id, keep); }
        /// <summary>A person. Leaves with the scene unless kept.</summary>
        public ICharacter Person(string kind, string id, Vector3 pos, float yaw, bool keep = false) { var p = G.Enemies?.Character(id) ?? G.Enemies?.SpawnCharacter(kind, id, pos, yaw); if (p == null) { WarnOnce($"character '{kind}' could not be spawned"); return null; } if (!keep) OnLeave(() => G.Enemies?.Despawn(id)); return p; }
        /// <summary>Walks a person along the floor and waits until they are there (or clearly will not get there).</summary>
        public async Awaitable Walk(ICharacter p, Vector3 to, float speed = 1.3f) { if (p == null || p.Transform == null) return; p.MoveTo(to, speed); await Frame(); float limit = (to - p.Transform.position).magnitude * 2.2f / Mathf.Max(0.3f, speed) + 3f; await Until(() => p.Transform == null || !p.Moving, limit); }

        // ---- stage
        static Stage current;
        /// <summary>Sets the scene. While playing, only differences move, with a fade. When loading everything snaps and the player is put on his mark.</summary>
        public void Stage(Stage s)
        {
            float f = Loading ? 0f : s.Fade; bool cut = Loading || s.Set != current?.Set || s.Era != current?.Era;
            if (cut) { G.World?.ShowSet(s.Set); G.World?.SetEra(s.Era); }
            if (Loading || current == null || current.Light != s.Light) G.World?.SetPreset(s.Light, f);
            if (Loading || current == null || current.Crowd != s.Crowd) G.Enemies?.SetCrowd(s.Crowd);
            if (s.Doors != null && (Loading || current?.Doors != s.Doors)) Doors(s.Doors);
            if (Loading || current == null || current.Music != s.Music) Music(s.Music, Loading ? 0.5f : 2.5f);
            var p = G.Player; if (p != null)
            {
                if (cut && (s.At != null || s.Pos != null)) { var a = s.At != null ? At(s.At) : null; p.Teleport(s.Pos ?? a.Pos, s.Yaw ?? a?.Yaw ?? 0f); }
                if (p.View != s.View) p.SetView(s.View); p.FlashlightAvailable = s.Flashlight; if (!s.Flashlight) p.Flashlight = false; if (Loading) p.AllowAbilities();
            }
            if (s.Viewers is int v && (Loading || !S.Live)) Viewers(v); S.SetLive(s.Live); S.SetRec(s.Rec); G.UI?.Hud(s.Hud); Feed(s.Chat); current = s;
        }
        internal static void ForgetStage() => current = null;

        // ---- cutscenes
        /// <summary>A part without control. It can be skipped (hold [Skip]); "end" is the state it leaves behind and is always applied, played or skipped.</summary>
        /// <param name="unskippable">the first time this is ever seen</param>
        public async Awaitable Cutscene(Func<StoryContext, Awaitable> body, Action end = null, bool letterbox = true, bool unskippable = false, string key = null)
        {
            key = "seen." + (key ?? S.Beat.Id); bool locked = unskippable && !(G.Game?.Meta(key, false) ?? false); int breaks = S.Breaks;
            S.CutDepth++; var hold = Freeze("cutscene"); if (letterbox) G.UI?.Letterbox(true); bool skipped = false;
            try
            {
                if (Speedrun) skipped = true;
                else skipped = await Race(async c => await body(c), async c => await c.Until(() => !locked && c.S.Breaks != breaks)) == 1;
                if (skipped && !Speedrun) { Hush(); await Fade(1f, 0.15f); }
                end?.Invoke(); G.Game?.SetMeta(key, true); if (skipped && !Speedrun) await Fade(0f, 0.3f);
            }
            finally { S.CutDepth = Mathf.Max(0, S.CutDepth - 1); if (letterbox) G.UI?.Letterbox(false); hold.Dispose(); if (S.CameraTaken) EndShot(0.6f); }
        }
        /// <summary>Moves the story camera to a place, looking at a point.</summary>
        public Transform Shot(Vector3 from, Vector3 lookAt, float blend = 0f, float fov = 0f, bool handheld = true) { var t = S.Point("shot", from, Quaternion.LookRotation((lookAt - from).sqrMagnitude > 1e-4f ? lookAt - from : Vector3.forward)); G.Player?.TakeCamera(t, blend, fov, handheld); S.CameraTaken = true; OnLeave(() => G.Player?.ReleaseCamera(0f)); return t; }
        /// <summary>The camera of chapter 1, on Danny: 2.7 m up, a little down, with room for a second person beside him.</summary>
        /// <param name="yaw">the way he faces</param>
        public Transform Held(Vector3 danny, float yaw, float blend = 0f, float distance = 3.1f) { var (eye, look) = HeldShot.Place(danny, yaw, distance, Clear); return Shot(eye, look, blend); }
        static float Clear(Vector3 from, Vector3 dir, float far)
        {
            const int walls = 1 << 8 | 1 << 14; float d = Physics.SphereCast(from, HeldShot.Radius, dir, out var h, far, walls, QueryTriggerInteraction.Ignore) ? h.distance : far; return Physics.Raycast(from, dir, out h, far + HeldShot.Radius, walls, QueryTriggerInteraction.Ignore) ? Mathf.Clamp(h.distance - HeldShot.Radius, 0f, d) : d;
        }
        /// <summary>Moves the player's body through the scenery (sliding, riding, scripted steps). Returns what was really moved.</summary>
        public Vector3 MoveBody(Vector3 delta)
        {
            var t = G.Player?.Transform; if (!t) return Vector3.zero; var from = t.position; if (!body || body.transform != t) body = t.GetComponent<CharacterController>();
            if (body && body.enabled) body.Move(delta + Vector3.down * 0.03f); else { t.position += delta; Physics.SyncTransforms(); } return t.position - from;
        }
        static CharacterController body;
        /// <summary>Danny walks by himself while the story has the controls.</summary>
        public async Awaitable Stroll(Vector3 to, float speed = 1.25f)
        {
            Anim("walk"); for (float t = 0, limit = (to - Me).magnitude / speed * 1.6f + 1f; t < limit; t += S.Dt) { var d = to - Me; d.y = 0; if (d.magnitude < 0.08f) break; var tr = G.Player.Transform; tr.rotation = Quaternion.RotateTowards(tr.rotation, Quaternion.LookRotation(d), 260f * S.Dt); MoveBody(Vector3.ClampMagnitude(d.normalized * (speed * S.Dt), d.magnitude)); await Frame(); }
            Anim("idle", 0.35f);
        }
        public void EndShot(float blend = 0.8f) { S.CameraTaken = false; G.Player?.ReleaseCamera(blend); }
        public async Awaitable Fade(float alpha, float seconds) { if (G.UI == null) return; await G.UI.Fade(alpha, seconds, Token); }

        // ---- 1996
        /// <summary>A tape: the building turns into its own past, seen from a body that is not Danny's. The running scene waits meanwhile, nobody of tonight stands about in it, and the way back is guaranteed, however it ends. Against the clock it lasts ten seconds, or until he has answered: a tape that asks something asks after three.</summary>
        public async Awaitable Tape(string tapeId, string at, Func<StoryContext, Awaitable> body, string crowd = "audience_1996", bool canWalk = false)
        {
            if (S.Reel != null) return; var before = current; Vector3 pos = Me; float yaw = G.Player?.Transform ? G.Player.Transform.eulerAngles.y : 0f; bool light = G.Player?.Flashlight ?? false, over = false; var a = At(at); var mine = new List<Action>(); var tonight = new List<IActor>(); GameObject tonightHeld = null; /* what he carries tonight is not in a hand of 1996 */ IDisposable held = null;
            // Also when somebody goes to the menu in the middle of it: the scene is left, and with it the tape.
            void Over()
            {
                if (over) return; over = true; if (tonightHeld) tonightHeld.SetActive(true); for (int i = mine.Count - 1; i >= 0; i--) { try { mine[i](); } catch (Exception e) { Debug.LogException(e); } } mine.Clear(); held?.Dispose(); if (S.Reel == mine) S.Reel = null; if (S.CameraTaken) EndShot(0f);
                G.World?.SetEra(Era.Now); foreach (var x in tonight) if (x.Transform) x.Visible = true; if (before != null) { G.World?.SetPreset(before.Light, 0f); G.Enemies?.SetCrowd(before.Crowd); Music(before.Music, 2f); S.SetLive(before.Live); S.SetRec(before.Rec); }
                if (G.Player != null) { G.Player.Teleport(pos, yaw); G.Player.FlashlightAvailable = before?.Flashlight ?? true; G.Player.Flashlight = light; G.Player.AllowAbilities(); }
            }
            S.OnLeave(Over); S.Reel = mine; var tape = Child(Token); tape.reel = mine;
            try
            {
            float brisk = Speedrun ? .35f : 1f; G.Audio?.Sfx("vcr_play"); await tape.Fade(1f, 0.6f * brisk); S.SetLive(false); S.SetRec(false); if (G.Player?.Carried is { activeSelf: true } own) { tonightHeld = own; own.SetActive(false); } G.World?.SetEra(Era.Y1996); G.World?.SetPreset(LightPreset.Flashback1996, 0f); if (G.Enemies?.Mannequins is { } figures) foreach (var m in figures) if (m.Visible) tonight.Add(m); foreach (var m in tonight) m.Visible = false; G.Enemies?.SetCrowd(crowd); Music(MusicState.Flashback, 1f);
            if (G.Player != null) { G.Player.Flashlight = false; G.Player.FlashlightAvailable = false; G.Player.Teleport(a.Pos, a.Yaw); G.Player.AllowAbilities(false, false, false, false, false, false); }
            held = canWalk ? null : tape.Cage(a.Pos, 0.7f);
            bool skipKnown = !Speedrun && (NG || Get("tape." + tapeId, false)); int breaks = S.Breaks; await tape.Fade(0f, 1.1f * brisk);
            await tape.Race(async c => await body(c), async c => { float from = c.Now; bool asks = tapeId is "T1" or "T2" or "T6"; await c.Until(() => c.S.Breaks != breaks && (skipKnown || c.Speedrun && !asks && c.Now - from > 3f), c.Speedrun ? 10.5f : float.MaxValue); });
            Hush(); await tape.Fade(1f, 0.5f * brisk); if (!Get("tape." + tapeId, false)) { Keep("tape." + tapeId, true); Keep("tapes", Get("tapes", 0) + 1); }
            }
            finally { Over(); }
            await Fade(0f, Speedrun ? .3f : 0.8f);
        }
        /// <summary>Invisible walls around a spot: you can look, shuffle and flinch, but not leave.</summary>
        public IDisposable Cage(Vector3 centre, float half)
        {
            var go = new GameObject("story_cage") { layer = 8 }; go.transform.SetParent(S.Root, false); go.transform.position = centre;
            for (int i = 0; i < 4; i++) { var b = go.AddComponent<BoxCollider>(); float s = i % 2 == 0 ? 1 : -1; bool x = i < 2; b.center = new Vector3(x ? s * (half + 0.25f) : 0, 1f, x ? 0 : s * (half + 0.25f)); b.size = new Vector3(x ? 0.5f : half * 2 + 1, 2.4f, x ? half * 2 + 1 : 0.5f); }
            var k = new Broken { Go = go }; OnLeave(k.Dispose); return k;
        }
        sealed class Broken : IDisposable { public GameObject Go; public void Dispose() { if (Go) UnityEngine.Object.Destroy(Go); Go = null; } }
    }
}
