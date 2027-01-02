using System;
using UnityEngine;
using Object = UnityEngine.Object;
namespace OneWatching.Chars
{
    /// <summary>
    /// The last seconds. Peeky does not kill: he hugs, properly, once per run in full. A mannequin keeps its own rule to the end:
    /// the view is wrenched aside, and when it comes back, it is closer. Filmed from outside, the camera stays where it was and watches.
    /// </summary>
    sealed class KillCam
    {
        const float Longest = 12f; readonly EnemyService svc; Transform cam; Action done; float time, length, fov, held; bool peeky, brief, finished, outside; int beat; MannequinActor killer; Vector3 eye, seat; Quaternion from; Vector3 back;
        public bool Holding { get; private set; } public bool Running => Holding && !finished;
        public KillCam(EnemyService s) => svc = s;


        public void Play(string kind, Action whenDone)
        {
            Finish(); Release(); peeky = kind != null && kind.StartsWith("peeky", StringComparison.OrdinalIgnoreCase); string key = peeky ? "peeky_hugs" : "mannequin_grabs"; int seen = G.Game?.Get<int>(key) ?? 0; length = Director.KillSeconds(peeky, seen, Env.Calm); var p = G.Player; var view = p?.Cam ? p.Cam : Camera.main; killer = peeky ? null : svc.TakeKiller();
            if (length <= 0 || !view || p == null || !peeky && killer == null) { whenDone?.Invoke(); return; } if (G.Game != null) { G.Game.Set(key, seen + 1); G.Game.Keep(key); }
            done = whenDone; finished = false; time = held = 0; beat = 0; brief = seen > 0 || Env.Calm; outside = p.View == ViewMode.Third; seat = view.transform.position; eye = outside ? p.EyePos : seat; from = view.transform.rotation; fov = view.fieldOfView; if (!cam) { cam = new GameObject("Kill Camera").transform; cam.SetParent(svc.Root, false); } cam.SetPositionAndRotation(seat, from); Holding = true; p.TakeCamera(cam, 0f, fov, false);
            if (peeky) { svc.Hugger.BeginHug(eye); back = eye - Qx.Flat(svc.Hugger.Eye - eye).normalized * .10f; } else { var d = Qx.Flat(killer.Position - eye); d = d.sqrMagnitude < .01f ? Qx.Flat(from * Vector3.forward) : d; d.Normalize(); killer.Pounce(eye + d * .95f, eye, "reach"); back = d; }
        }
        public void Release() { if (!Holding) return; Finish(); Holding = false; svc.Hugger.EndHug(); G.Player?.ReleaseCamera(0f); }
        void Finish() { finished = true; var d = done; done = null; d?.Invoke(); }
        public void Destroy() { Release(); if (cam) Object.Destroy(cam.gameObject); }

        public void Tick(float dt)
        {
            if (!Holding || dt <= 0) return; if (!peeky && !killer.Transform) { Release(); return; } time += dt; held += dt; if (held > Longest) { Release(); return; } float k = Mathf.Clamp01(time / length); if (peeky) Hug(k, dt); else Grab(); if (time >= length && !finished) Finish();
        }
        void Cue(int n, float at, string sound, Vector3 where, float volume = 1f) { if (beat != n || time < at * length) return; beat++; Env.Sfx(sound, where, volume); }

        void Hug(float k, float dt)
        {
            var h = svc.Hugger; h.Hug(k, eye, dt); var e = h.Eye; Cue(0, .04f, "peeky_fur", e, .7f); Cue(1, .30f, "peeky_hug", eye); Cue(2, .56f, "lens_focus", e); Cue(3, .66f, "peeky_squeeze", eye); Cue(4, .93f, "peeky_rec_beep", e, .8f);
            // The head is turned to him, then drawn in. The picture narrows until there is only the lens.
            float turn = Qx.Smooth(Mathf.Clamp01(time / (brief ? .25f : .45f))), pull = Qx.Smooth(Mathf.Clamp01((k - .52f) / .42f)); var look = Quaternion.LookRotation((e - cam.position).normalized); cam.rotation = Quaternion.Slerp(from, look, turn) * Quaternion.Euler(0, 0, Mathf.Sin(k * 7f) * (1 - pull) * 1.6f - pull * 5f);
            float breath = Mathf.Sin(time * 9f) * .006f * (1 - pull); cam.position = outside ? seat + Vector3.up * breath : Vector3.Lerp(eye, back, Qx.Smooth(Mathf.Clamp01(k / .25f)) * (1 - pull)) + Vector3.up * breath + (e - eye).normalized * (pull * .06f); G.Player?.TakeCamera(cam, 0f, Mathf.Lerp(fov, fov * (outside ? .8f : .56f), pull), false);
        }
        void Grab()
        {
            float t = time; bool wrench = !brief; var face = killer.Face; var look = Quaternion.LookRotation((face - seat).normalized); if (!wrench) { cam.rotation = Quaternion.Slerp(from, look, Qx.Smooth(Mathf.Clamp01(t / .2f))); if (beat == 0 && t > .02f) { beat = 1; Env.Sfx("mannequin_snap", face); } return; }
            var aside = Quaternion.LookRotation(Quaternion.Euler(0, 74f, 0) * back + Vector3.down * .35f) * Quaternion.Euler(0, 0, -14f);
            if (t < .30f) cam.rotation = Quaternion.Slerp(from, look, Qx.Smooth(t / .2f)); else if (t < .52f) { if (beat == 0) { beat = 1; from = cam.rotation; Env.Sfx("mannequin_hand", eye); } cam.rotation = Quaternion.Slerp(from, aside, Qx.Smooth((t - .30f) / .16f)); }
            else { if (beat == 1) { beat = 2; killer.Pounce(eye + back * .46f, eye, "offer_hand"); Env.Sfx("mannequin_snap", eye + back * .4f); look = Quaternion.LookRotation((killer.Face - seat).normalized); } cam.rotation = Quaternion.Slerp(aside, look, Qx.Smooth((t - .52f) / .17f)); }
            G.Player?.TakeCamera(cam, 0f, Mathf.Lerp(fov, fov * .86f, Mathf.Clamp01((t - .55f) / .5f)), false);
        }
    }
}
