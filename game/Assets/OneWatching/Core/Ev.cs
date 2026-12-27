using System;
using UnityEngine;
namespace OneWatching
{
    /// <summary>Signal bus. Raise with Ev.X?.Invoke(...). Cleared on domain reload and by Bootstrap.</summary>
    public static class Ev
    {
        public static Action<string> Checkpoint; public static Action<string, string, Vector3?> ObjectiveChanged; public static Action<string> ObjectiveDone;
        public static Action<float> SanityChanged; public static Action<int, int> ViewsChanged; public static Action<Vector3, float, string> Noise;
        public static Action<string> PlayerDied; public static Action PlayerRevived; public static Action<string, LightLayer, float> PowerChanged; public static Action<string> RoomEntered;
        public static Action<string, int> ItemChanged; public static Action<string, string> ChatMessage; public static Action<string, float> LineStarted; public static Action<string> LineFinished;
        public static Action<string> Interacted; public static Action<MinigameKind, MinigameResult> MinigameFinished; public static Action<PeekyState> PeekyChanged; public static Action<string> BeatStarted;
        /** an ending is certain, before its scene: the clock of a speedrun stops here */ public static Action<string> EndingDecided; public static Action<string> EndingReached; public static Action<string> FilmSpotDone; public static Action<BotGoal> BotGoal; public static Action RunStarted; public static Action MenuEntered;
        // co-op and modes
        public static Action<bool> PartnerChanged; public static Action<bool, string> CoopCaught; public static Action<bool> CoopRescued; public static Action<PingKind, bool> Pinged; public static Action<VoteInfo> VoteChanged; public static Action<SplitInfo> SplitDone;
        // player: [Film] pressed (new state), refused in a room, clip progress 0..1 (spot id), pose tell ("move","breath"), breathing set finished, hide spot entered/left (null), carried prop changed
        public static Action<bool> FilmPressed; public static Action<string> FilmRefused; public static Action<string, float> FilmProgress; public static Action<string> PoseTell; public static Action BreathSetDone; public static Action<string> HideChanged; public static Action<GameObject> CarryChanged;
        // world: door id + "open","close","slam","lock","unlock","blocked","peek"; one row of lights went (point, what is left); glass floor 0..1; toy alarm; vacuum hit the player
        public static Action<string, string, Vector3> DoorMoved; public static Action<Vector3, float> LightsRow; public static Action<float> GlassCracked; public static Action GlassShattered; public static Action<Vector3> ToyAlarm; public static Action<Vector3> VacuumHit; public static Action<LightPreset> PresetChanged; public static Action<string> SetShown;
        // audio: a sound was captioned (line id, where, seconds); the UI is told through IUI.Caption. minigames: part finished (kind, done, total), a switch moved (kind, index, on), code typed (anchor, code, right)
        public static Action<string, Vector3?, float> Caption; public static Action<MinigameKind, int, int> MinigameStep; public static Action<MinigameKind, int, bool> MinigameSwitch; public static Action<string, string, bool> CodeEntered;
        // characters. Peeky: "focus","lose_focus","step_back","arms_length","tell","inspect_done","let_go","led_arrived","chase","search","gave_up","catch","perform_tap","perform_buzz","perform_clap","perform_mimic","touch","led_taken","left","waits","torn","composed","care_<deed>","cared"; a mannequin took a step (id, where)
        public static Action<string> PeekyDid; public static Action<string, Vector3> MannequinStepped;
        // second wave. world: switch id on or off and by whom; a lamp of an order went out (id, where, how many are left); the dial (door id, turns); it starts to run back; panels: id, works, by whom
        public static Action<string, bool, string> SwitchChanged; public static Action<string, Vector3, int> LampOut; public static Action<string, float> ShutterTurned; public static Action<string> ShutterSlipped; public static Action<string, bool, string> PanelChanged; /** a book of the night came from the other machine and lies in the flags already ("engine_job","console_sections","things_book"); null: all of them, G.Run as well */ public static Action<string> BookChanged;
        // hiding: what is in or on a place changed (HidePlaces); he does something about the place the player is in or has just left (place id, what). things: id + "given","taken","held","stowed","dropped","back"
        public static Action<string> HidePlaceChanged; public static Action<string, HideHabit> HideTouched; public static Action<string, string> ThingChanged;
        // characters: a figure stands somewhere else (source, target). night: something counted (counter, beat, how many now); the player answered (prompt id); a voicemail ended (id, 0..1 heard)
        public static Action<string, string> ShopMoved; public static Action<string, string, int> NightCounted; public static Action<string> Answered; public static Action<string, float> VoicemailStopped;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset() { foreach (var f in typeof(Ev).GetFields()) if (typeof(Delegate).IsAssignableFrom(f.FieldType)) f.SetValue(null, null); }
    }
}
