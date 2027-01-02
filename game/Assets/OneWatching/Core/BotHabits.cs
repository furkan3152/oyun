using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace OneWatching
{
    /// <summary>How clumsy the unattended player is (-habit runs,hides,...). The plan says what he wants of the night, the habits say how people really play: they run, they hide when nobody asked, they turn their back, they try every handle, they go home in the middle of a sentence.</summary>
    public sealed class BotHabits
    {
        public static readonly string[] Names = { "runs", "walks", "hides", "never", "away", "slow", "wanders", "meddles", "leaves", "caught", "idles", "fumbles", "pauses", "first" };
        readonly HashSet<string> on; public System.Random Dice { get; }
        /** he runs wherever he may */ public bool Runs => on.Contains("runs"); /** and never */ public bool Walks => on.Contains("walks"); /** he hides again and again */ public bool Hides => on.Contains("hides");
        /** he does not hide when he should, until it has cost him two lives */ public bool Never => on.Contains("never"); /** he turns away from whoever is after him, just as long */ public bool Away => on.Contains("away"); /** he stands and looks round before he does anything */ public bool Slow => on.Contains("slow");
        /** he goes back to where he has been, and into rooms nobody sent him to */ public bool Wanders => on.Contains("wanders"); /** he uses what lies about, not what he is asked to use */ public bool Meddles => on.Contains("meddles");
        /** once in every scene he quits to the menu and continues */ public bool Leaves => on.Contains("leaves"); /** once in every scene he is caught, with his hands full if he can */ public bool Caught => on.Contains("caught");
        /** he lays the controls down in the middle of it, for up to four minutes */ public bool Idles => on.Contains("idles"); /** his fingers are everywhere: keys nobody asked for, and he lets go of those he should hold */ public bool Fumbles => on.Contains("fumbles");
        /** he stops the game every few seconds, in the middle of whatever it is */ public bool Pauses => on.Contains("pauses"); /** he plays this night for the first time and knows nothing (AutoplayBot.First.cs, FirstTime.cs) */ public bool First => on.Contains("first"); public bool Errands => Hides || Wanders || Meddles;
        public BotHabits(string list, int seed)
        {
            on = new HashSet<string>((list ?? "").Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries)); Dice = new System.Random(seed); foreach (var w in on) if (!Names.Contains(w)) throw new ArgumentException($"-habit '{w}': there is only {string.Join(", ", Names)}");
        }
        public float Between(float a, float b) => a + (b - a) * (float)Dice.NextDouble();
        public string Pick() { var l = new List<string>(); if (Hides) l.Add("hide"); if (Wanders) l.Add("wander"); if (Meddles) { l.Add("meddle"); l.Add("meddle"); } return l[Dice.Next(l.Count)]; }
    }

    public sealed partial class AutoplayBot
    {
        BotHabits habits; readonly HashSet<string> left = new(), struck = new(), /** what he has already been asked for: the story repeats itself, he does not hesitate twice */ told = new(); readonly Dictionary<string, int> meddled = new(); readonly List<(string room, Vector3 at)> trail = new(); int gone; float goneFor, scene, leaveAt, strikeAt, hesitate, look, unhidden;
        string errand, errandId; Vector3 errandTo, glance; float errandAge, errandAt = 20f, stays; bool wasIn, used; /** in this scene; everybody comes back to the matter in the end */ int errands;
        /// <summary>He has not learned it yet in this scene.</summary>
        bool Unwise => again < 2;
        void NewScene() { errands = 0; scene = 0f; unhidden = 0f; if (habits == null) return; if (idleFor <= 0f) idleAt = habits.Dice.Next(3) == 0 ? habits.Between(2f, 30f) : float.MaxValue; leaveAt = habits.Between(1.5f, 22f); strikeAt = habits.Between(3f, 25f); EndErrand(); }

        /// <summary>To the menu and back, once in every scene, wherever it stands just now: in a cutscene, behind a curtain, with his hands in a panel.</summary>
        bool GoesHome(float dt)
        {
            if (habits is not { Leaves: true } || endAt > 0f || G.Game == null) return false; goneFor += dt; bool two = G.Coop != null && GameState.Args.Has("duo"); float most = two ? 600f : 90f; if (gone == 2 && two) stall.Progress("waits for the friend");
            if (gone == 1) { if (!G.Game.InMenu || G.Game.Busy) { if (goneFor > 90f) Quit(2, "does not get to the menu from " + beat); return true; } if (goneFor < 1f) return true; gone = 2; goneFor = 0f; (G.Game as GameState)?.ForgetSaves(); if (two) BackForTwo?.Invoke(); else G.Game.Continue(); return true; }
            if (gone == 2) { if (G.Game.InMenu || G.Game.Busy) { if (goneFor > most) Quit(2, "does not come back from the menu into " + beat); return true; } gone = 0; return false; }
            if (G.Game.Busy || G.Game.InMenu || beat == null || scene < leaveAt || !left.Add(beat)) return false; Debug.Log("LEAVES " + Facts()); EndErrand(); Finish(); gone = 1; goneFor = 0f; stall.Progress("leaves " + beat); G.Game.QuitToMenu(); return true;
        }
        /// <summary>Set by the connection: the room is opened again, or the door of the friend is knocked at again.</summary>
        public static Action BackForTwo;
        float idleAt = float.MaxValue, idleFor, fumbleAt, fumbleEnd; string fumble; static readonly string[] keys = { "Interact", "Interact", "Film", "Flashlight", "Pose", "HoldBreath", "Crouch", "Phone", "Skip", "Talk", "Peek", "LookBack", "Breathe", "Throw", "Run" };
        /// <summary>The door bell. Wherever he stands: in a cutscene, before a panel, with his friend's hand in his.</summary>
        bool Rests(IPlayer p, float dt)
        {
            if (habits is not { Idles: true } || beat == null || G.Game is { Busy: true } or { InMenu: true } || endAt > 0f) return false;
            if (idleFor <= 0f) { if (scene < idleAt) return false; idleAt = float.MaxValue; idleFor = habits.Between(30f, 240f); Debug.Log($"IDLES {idleFor:0} s " + Facts()); EndErrand(); Finger(false); Release(); }
            idleFor -= dt; stall.Progress("idles " + (int)idleFor / 20); if (idleFor <= 0f) Debug.Log("IDLES no more in " + Facts()); return idleFor > 0f;
        }
        float pauseAt = 4f, pausedTill;
        /// <summary>The pause menu, again and again: in a chase, in a black picture, with somebody's hand on his shoulder. Nothing may be over when he comes back.</summary>
        bool Pauses()
        {
            if (habits is not { Pauses: true } || beat == null || G.Game == null || endAt > 0f) return false; if (G.Game.Paused) { if (Time.unscaledTime < pausedTill) return true; G.Game.Paused = false; G.UI?.ShowPause(false); return false; }
            if (t < pauseAt || G.Game.InMenu || G.Game.Busy || G.Player is null or { Dead: true }) return false; pauseAt = t + habits.Between(2f, 12f); pausedTill = Time.unscaledTime + .4f; Debug.Log("PAUSES " + Facts()); Finger(false); Release(); G.Game.Paused = true; G.UI?.ShowPause(true); return true;
        }
        void Finger(bool down) { if (fumble == null) return; Press(fumble, down); if (!down) { if (held == fumble) held = null; fumble = null; } }
        /** a camera he has lifted by mistake he puts down again, sooner or later: both hands are needed */ float filmed;
        /// <summary>One wrong key after another beside what he is doing.</summary>
        void Fumbling()
        {
            if (habits is not { Fumbles: true } || beat == null || G.Game is { Busy: true } or { InMenu: true }) return; if (G.Player is { IsFilming: true } && has && goal.Kind != "film" && side == null) { if ((filmed += Time.deltaTime) > 6f) { filmed = 0f; Tap("Film"); } } else filmed = 0f; if (fumble != null) { if (t < fumbleEnd) return; Finger(false); fumbleAt = t + habits.Between(.1f, 5f); return; }
            if (t < fumbleAt) return; fumble = keys[habits.Dice.Next(keys.Length)]; fumbleEnd = t + (habits.Dice.Next(4) == 0 ? habits.Between(.5f, 4f) : .1f); if (held != null && habits.Dice.Next(2) == 0) Release(); Finger(true);
        }
        /// <summary>He is caught at the worst moment: hands in a panel, something in his arms, behind a curtain, on the phone. If there is no such moment, at any.</summary>
        bool IsCaught(IPlayer p)
        {
            if (habits is not { Caught: true } || p == null || p.Dead || G.Game is { Busy: true } || G.Story is { InCutscene: true } || p.CameraTaken || beat == null || p.View != ViewMode.First || (beat.StartsWith("co", StringComparison.Ordinal) ? beat[2] - '0' : Beats.Chapter(beat)) < 2 || DeathPlan.Learns(G.Layout, beat) || struck.Contains(beat)) return false;
            bool worst = scene > 2f && (G.Minigames is { Active: true } || p.Carried || p.Held != null && p.Held != "fuel_can" || p.HidingIn != null || p.IsPosing || G.UI is { PhoneOpen: true } || G.UI?.Answering != null || GameInput.Suspended || held == "Interact" && goalAge > 2f); if (!worst && scene < strikeAt) return false;
            struck.Add(beat); Debug.Log("CAUGHT " + Facts()); EndErrand(); Release(); p.Die(habits.Dice.Next(3) == 0 ? "mannequin" : "peeky"); return true;
        }
        /// <summary>Told to hide he stands there and stares. After two deaths he has understood, and after a minute in which nobody has come as well.</summary>
        bool Stubborn(IPlayer p, float dt)
        {
            if (habits is not { Never: true } || !Unwise || !has || !(goal.Kind == "hide" || goal.Kind == "pose" && goal.Id == "plinth" /* to stand among them is hiding as well */) || p.HidingIn != null) return false; if ((unhidden += dt) > 60f) { if (unhidden - dt <= 60f) Debug.Log("NOBODY CAME for somebody who does not hide in " + Facts()); return false; }
            if (held != null) Release(); p.BotMove(Vector3.zero, false); if (Hunter(p) is { } at) p.AimAt(at); return true;
        }
        /// <summary>He has just been told something new and looks round first.</summary>
        bool Hesitates(IPlayer p, float dt)
        {
            if (habits is not { Slow: true } || goalAge > hesitate || goal.Kind is "wait" or "skip" or "write" or "choose" or "lead" || Hunter(p) != null || p.HidingIn != null) return false; if (held != null) Release(); p.BotMove(Vector3.zero, false); if ((look -= dt) <= 0f) { look = habits.Between(.8f, 2f); glance = Quaternion.Euler(0f, habits.Between(-180f, 180f), 0f) * Vector3.forward * 5f + Vector3.up * habits.Between(-2f, 1.5f); } p.AimAt(p.EyePos + glance); return true;
        }
        /// <summary>Something nobody asked him to do. The story waits, or it goes on without him; both must be all right.</summary>
        bool Errand(IPlayer p, float dt)
        {
            if (habits is not { Errands: true } && errand == null) return false; StaysHidden(); string room = p.Transform ? G.World?.RoomAt(p.Transform.position) : null; if (room != null && (trail.Count == 0 || trail[^1].room != room)) trail.Add((room, p.Transform.position));
            if (p.Locked || p.CameraTaken || p.IsPosing || G.Story is { InCutscene: true } || p.View == ViewMode.Webcam || owed != null || side != null) { EndErrand(); return false; }
            if (errand == null && (t < errandAt || errands >= 4 && G.Enemies is not { AnyoneHunting: true } || !Chooses(p))) return false; errandAge += dt; stall.Progress($"errand {errand} {errandId}");
            if (GameInput.Suspended) { Release(); if ((reading += dt) > PageTime(2.5f)) { reading = 0f; PageGone(); G.UI?.BotChoose(0); } return true; } if (G.UI is { PhoneOpen: true }) G.UI.ClosePhone(); Duck(p);
            if (errandAge > (errand == "hide" && !wasIn ? 25f : 50f)) { if (errand != "meddle") Debug.Log($"ERRAND {errand} {errandId} given up in {Facts()}"); EndErrand(); goalAge = 0f; hesitate = -1f; return false; }
            var kept = goal; float age = goalAge; bool had = has; try
            {
                goalAge = errandAge; has = true; goal = new BotGoal { Kind = "interact", Id = errandId, Target = errandTo }; switch (errand)
                {
                    case "hide": if (p.HidingIn != null) { if (!wasIn) { wasIn = true; Release(); } if ((stays -= dt) > 0f) { if (stays % 6f > 3f) Hold("HoldBreath"); else Release(); } else { if (held != null) Release(); Tap("Interact"); } } else if (wasIn) { EndErrand(); return false; } else Use(p, ReachForUse); return true;
                    case "wander": goal.Kind = "goto"; if (wasIn || Walk(p, 1f, false)) { wasIn = true; if (held != null) Release(); p.AimAt(p.EyePos + Quaternion.Euler(0f, errandAge * 50f, 0f) * Vector3.forward * 5f); if ((stays -= dt) < 0f) { EndErrand(); return false; } } return true;
                    default: if (used || errandAge > errandMost) { EndErrand(); return false; } Use(p, ReachForUse); return true;
                }
            }
            finally { goal = kept; goalAge = errand == null ? 0f : age; has = had; if (errand == null) hesitate = -1f; } // back from somewhere else he has the whole way before him again
        }
        bool Chooses(IPlayer p)
        {
            errandAt = t + habits.Between(12f, 45f); if (has && goal.Kind is "hold" or "pose" or "hide" or "choose" or "minigame" or "crouch" || GameInput.Suspended || p.HidingIn != null) return false; string what = habits.Pick(); bool hunted = G.Enemies is { AnyoneHunting: true }; if (hunted && !habits.Hides) return false; if (hunted) what = "hide"; Vector3 me = p.Transform.position; var may = new List<(string id, Vector3 at)>();
            if (what == "wander") { foreach (var (room, at) in trail) if ((at - me).magnitude > 12f) may.Add((room, at)); if (G.Layout != null && habits.Dice.Next(3) == 0) foreach (var r in G.Layout.Rooms.Values) { var c = new Vector3(r.XZ.center.x, r.Y, r.XZ.center.y); if ((c - me).magnitude is > 6f and < 40f) may.Add((r.Id, c)); } }
            else foreach (var i in Interactables.All)
            {
                if (!i.Enabled || i.Id == null || Mathf.Abs(i.Focus.y - me.y) > 2.4f || (i.Focus - me).magnitude > (what == "hide" ? 14f : 9f)) continue; bool place = G.Layout != null && G.Layout.Hide.ContainsKey(i.Id); if (place != (what == "hide")) continue; if (what == "meddle" && (i.Id == goal.Id || i.Id == "d_main" || meddled.TryGetValue(i.Id, out int n) && n >= 2)) continue; may.Add((i.Id, i.Focus));
            }
            for (int k = 0; k < 4 && may.Count > 0; k++) { int j = habits.Dice.Next(may.Count); var (id, at) = may[j]; may.RemoveAt(j); part.Clear(); if (what == "wander" && (G.World == null || !G.World.TryPath(me, at, part))) continue; errands++; errand = what; errandId = id; errandTo = at; errandAge = 0f; stays = habits.Between(2f, 12f); wasIn = used = false; if (what == "meddle") meddled[id] = meddled.TryGetValue(id, out int m) ? m + 1 : 1; Release(); path.Clear(); planAt = 0; Debug.Log($"ERRAND {what} {id} in {beat} t={t:0.0}"); return true; } return false;
        }
        void EndErrand() { if (errand == null) return; errand = null; if (habits != null) errandAt = t + habits.Between(12f, 45f); Release(); path?.Clear(); planAt = 0; }
    }
}
