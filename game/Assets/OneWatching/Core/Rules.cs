// Numbers of the beat sheet that decide things: sanity ledger 0.4, death 0.6, difficulty 0.8, checkpoints 9.6, endings 7.1, second playthrough 0.10. No Unity scene access.
using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;
namespace OneWatching
{
    public static class Beats
    {
        /// <summary>"c3.10_tape" -> 3. -1 for endings, epilogue and co-op.</summary>
        public static int Chapter(string beat) => beat != null && beat.Length > 2 && beat[0] == 'c' && char.IsDigit(beat[1]) && beat[2] == '.' ? beat[1] - '0' : -1;
        public static string Group(string beat) { int d = beat?.IndexOf('.') ?? -1; return d > 0 ? beat.Substring(0, d) : ""; }
        /// <summary>The part before the first underscore: "c3.10".</summary>
        public static string Short(string beat) { int d = beat?.IndexOf('_') ?? -1; return d > 0 ? beat.Substring(0, d) : beat ?? ""; }
        public const string StoryStart = "c0.01_cold_open", CoopStart = "co1.01_who_goes_first";
        public static readonly string[] Checkpoints =
        {
            "c0.02_refresh", "c1.01_intro_takes", "c1.07_dinners_ready", "c1.08_closing_time", "c1.09_mall_is_yours",
            "c2.01_first_person", "c2.04_good_luck_doll", "c2.05_bellamys_three_wires", "c2.06_under_the_lamp", "c2.07_arcade_noise", "c2.09_nothing_happens", "c2.10_music_is_on",
            "c3.01_light_is_looking", "c3.02_sixty_one", "c3.03_tape_opening_day", "c3.05_chapel", "c3.07_generator", "c3.09_nells_window", "c3.10_tape_the_line",
            "c4.01_night_lock", "c4.02_tv_wall", "c4.04_security_office", "c4.06_walk_it_from_memory", "c4.07_help_arrives", "c4.08_credits", "c4.10_unique_viewers",
            "c5.01_the_crank", "c5.02_the_loop", "c5.04_quiet", "c5.05_eight_plinths", "c5.07_the_door",
            "co1.01_who_goes_first", "co1.03_one_booth", "co2.01_bait_and_switch", "co2.02_two_versions", "co3.01_control_room", "co3.03_double_pose", "co4.01_tandem", "co4.03_wait_or_run",
        };
        /// <summary>Lost keeps every second checkpoint of a chapter, starting with the first. Beats that are not in the list are always kept.</summary>
        public static bool KeepsCheckpoint(string beat, Difficulty d, GameMode mode)
        {
            if (d != Difficulty.Lost || mode == GameMode.Speedrun) return true;
            int at = Array.FindIndex(Checkpoints, c => Short(c) == Short(beat)); if (at < 0) return true;
            int n = 0; for (int i = at - 1; i >= 0 && Group(Checkpoints[i]) == Group(beat); i--) n++;
            return n % 2 == 0;
        }
        /// <summary>Order of play. Unknown beats sort last.</summary>
        public static int Order(string beat) { int i = Array.FindIndex(Checkpoints, c => Short(c) == Short(beat)); return i < 0 ? int.MaxValue : i; }
    }

    /// <summary>Reasons for IGame.AddSanity. Known reasons use the amounts and caps of beat sheet 0.4 whatever delta is passed; add ":id" for things that count once ("clip:N03", "voicemail:vm2", "story:c3.10").</summary>
    public static class SanityReason { public const string Story = "story", Clip = "clip", KilledByPeeky = "death_peeky", KilledByMannequin = "death_mannequin", Stare = "stare", Catch = "catch", Voicemail = "voicemail", Breath = "breath", Reply = "reply"; }

    public sealed class SanityLedger
    {
        [JsonProperty] public float Value = 100f;
        [JsonProperty] readonly Dictionary<string, float> spent = new();
        [JsonProperty] readonly HashSet<string> once = new();
        [JsonProperty] public int Clips { get; private set; }
        public float Spent(string key) => spent.TryGetValue(key, out var v) ? v : 0;
        /// <summary>Returns the change that was really applied.</summary>
        public float Apply(string reason, float delta, int chapter)
        {
            reason = (reason ?? "").Trim().ToLowerInvariant(); int c = reason.IndexOf(':'); string kind = c < 0 ? reason : reason.Substring(0, c), id = c < 0 ? null : reason;
            bool counts = kind == SanityReason.Clip || kind == SanityReason.Voicemail || kind == SanityReason.Story || kind == SanityReason.Reply;
            if (counts && id != null && !once.Add(id)) return 0;
            switch (kind)
            {
                case SanityReason.Clip: Clips++; delta = Clips <= 2 ? -3 : -5; break;
                case SanityReason.KilledByPeeky: delta = chapter >= 2 && chapter <= 4 ? Capped(kind, -2, 10) : 0; break;
                case SanityReason.KilledByMannequin: delta = chapter >= 2 && chapter <= 4 ? Capped(kind, -1, 5) : 0; break;
                case SanityReason.Catch: delta = Capped(kind, -3, 6); break;
                case SanityReason.Stare: delta = Capped(kind, -1, 8); break;
                case SanityReason.Voicemail: delta = Capped(kind, 4, 20); break;
                case SanityReason.Breath: delta = chapter >= 2 ? Capped(kind + chapter, 1, 5) : 0; break;
            }
            float old = Value; Value = Mathf.Clamp(Value + delta, 0, 100); return Value - old;
        }
        float Capped(string key, float step, float cap) { float used = Spent(key), left = cap - used, a = Mathf.Min(Mathf.Abs(step), Mathf.Max(0, left)); spent[key] = used + a; return Mathf.Sign(step) * a; }
    }

    /// <summary>What happens after a death (0.6).</summary>
    public sealed class DeathLog
    {
        [JsonProperty] public int Total, ByPeeky, ByMannequin;
        [JsonProperty] readonly Dictionary<string, int> atCheckpoint = new(), inRoom = new();
        [JsonProperty] public bool TranscriptSent;
        public static bool IsPeeky(string cause) => cause != null && cause.StartsWith("peeky", StringComparison.OrdinalIgnoreCase);
        public static bool IsMannequin(string cause) => cause != null && cause.StartsWith("mannequin", StringComparison.OrdinalIgnoreCase);
        public int At(string checkpoint) => checkpoint != null && atCheckpoint.TryGetValue(checkpoint, out var n) ? n : 0;
        public int In(string room) => room != null && inRoom.TryGetValue(room, out var n) ? n : 0;
        public void Add(string cause, string checkpoint, string room)
        {
            Total++; if (IsPeeky(cause)) ByPeeky++; else if (IsMannequin(cause)) ByMannequin++;
            if (checkpoint != null) atCheckpoint[checkpoint] = At(checkpoint) + 1; if (room != null) inRoom[room] = In(room) + 1;
        }
        /// <summary>Seconds of kill animation: 0 = play it in full (once per run), then 1.5 s, then a cut to black (-1).</summary>
        public static float KillSeconds(int deathsOfThisKind) => deathsOfThisKind <= 1 ? 0f : deathsOfThisKind == 2 ? 1.5f : -1f;
        /// <summary>Enemy ease factor: 0.85 after three deaths at one checkpoint. Not on Lost, not in speedruns.</summary>
        public float Ease(string checkpoint, Difficulty d, GameMode m) => d != Difficulty.Lost && m != GameMode.Speedrun && At(checkpoint) >= 3 ? 0.85f : 1f;
        public bool SendDontLook(string room) => In(room) == 2;
        public bool SendTranscript(string cause) => IsPeeky(cause) && ByPeeky >= 2 && !TranscriptSent;
    }

    public static class Endings
    {
        public const string Dinner = "end.1_dinner", Closet = "end.2_closet", NumberEight = "end.3_number_eight", RedLight = "end.4_red_light", Viral = "end.5_viral", Morning = "end.6_morning", TakeHisHand = "end.7_take_his_hand", Viewer = "end.8_viewer";
        public static readonly string[] All = { Dinner, Closet, NumberEight, RedLight, Viral, Morning, TakeHisHand, Viewer };
        public struct State { public float Sanity; public int Catches, Tapes, Clips; public bool HandTaken, StoppedRecording, AskedMom; public Difficulty Difficulty; }
        /// <summary>Order of 7.1, first match wins. For the final door; Dinner and Closet happen on their own.</summary>
        public static string Resolve(in State s) =>
            s.Catches >= Gaze.FinalCatches(s.Difficulty) || s.Sanity <= 0 ? NumberEight :
            s.Tapes >= 7 && s.HandTaken ? TakeHisHand :
            s.StoppedRecording ? Viewer :
            s.Clips >= 7 ? Viral :
            s.Sanity >= 60 && s.AskedMom ? Morning : RedLight;
        /// <summary>1..8 for "end.3_number_eight", "3" or "number_eight"; 0 when unknown. This is the menu plinth.</summary>
        public static int Index(string id)
        {
            if (string.IsNullOrEmpty(id)) return 0;
            for (int i = 0; i < All.Length; i++) if (id == All[i] || Beats.Short(All[i]) == Beats.Short(id) || All[i].EndsWith("_" + id, StringComparison.OrdinalIgnoreCase) || id == (i + 1).ToString()) return i + 1;
            return 0;
        }
        /// <summary>The checkpoint "Continue" goes back to when it is not simply the last one.</summary>
        public static string BranchCheckpoint(string ending) => Index(ending) switch { 1 => "c1.07_dinners_ready", 3 => "c5.01_the_crank", _ => null };
    }

    /// <summary>Second playthrough (0.10). runs = finished runs.</summary>
    public static class NgPlus { public static int PageViews(int runs) => 11 + Mathf.Max(0, runs); public static int UniqueViewers(int runs) => runs > 0 ? 2 : 1; }

    public static class GameRules
    {
        public static int PoseTells(Difficulty d) => d == Difficulty.Lost ? 2 : 3;
        public static bool RepairsReBreak(Difficulty d) => d == Difficulty.Lost;
        public static bool ShowsTasks(Difficulty d) => d != Difficulty.Lost;
        public static bool ShowsMarker(Difficulty d) => d == Difficulty.Viewer;
        /// <summary>Panic lost per second on its own.</summary>
        public static float PanicDecay(float light01, float threat01, bool hunted) => hunted ? 0f : 1.2f + (light01 > 0.4f ? 1.6f : 0f) + (threat01 < 0.1f ? 1.6f : 0f);
    }

    /// <summary>How long the player looked at Peeky: the number on the death screen, and the "stared for 3 s and survived" cost.</summary>
    public sealed class StareMeter
    {
        public float Total { get; private set; } float run, away; bool pending;
        /// <summary>Returns true once when a stare of 3 s or more has been survived (5 s without looking).</summary>
        public bool Tick(bool looking, float dt)
        {
            if (looking) { Total += dt; run += dt; away = 0; if (run >= 3f) pending = true; return false; }
            away += dt; if (away > 0.4f) run = 0; // a blink does not break a stare
            if (away >= 5f && pending) { pending = false; return true; }
            if (away >= 45f) Total = 0; // a new encounter starts a new count
            return false;
        }
        public void Reset() { Total = run = away = 0; pending = false; }
    }
}
