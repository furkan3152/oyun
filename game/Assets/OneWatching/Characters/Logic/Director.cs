using System;
using UnityEngine;
namespace OneWatching.Chars
{
    public enum TensionPhase { Build, Peak, Relief }

    /// <summary>
    /// Pacing. Tension builds while the player is hunted, holds briefly, and then relief is real: whoever is near lets go, nothing new begins,
    /// and only quiet seconds count. The great chase knows no relief; three quiet minutes follow it.
    /// </summary>
    public sealed class Director
    {
        public const float VisibleBudget = 240f, AbsenceSeconds = 360f, CheckpointGrace = 8f, ScareQuiet = 40f; public const int ScareBudget = 5;
        /// <summary>Near: threat that stops the clock of the relief. LongBuild: this long above .3 and he gets his breath without a peak. LetGoWithin: until whoever hunts him is gone. Longest: by the clock on the wall, for a figure a chapter leaves standing beside him.</summary>
        public const float Near = .15f, ReliefShort = 28f, ReliefLong = 50f, ReliefStrained = 70f, Strained = .7f, LongBuild = 240f, AfterStorm = 180f, LetGoWithin = 10f, Longest = 240f, StrainEvery = 30f;
        public TensionPhase Phase { get; private set; } public float Tension { get; private set; } /** in Relief: quiet seconds */ public float PhaseTime { get; private set; } /** by the clock */ public float PhaseClock { get; private set; }
        /// <summary>From c5.01 to c5.03: no relief, however long it takes.</summary>
        public bool Storm { get; private set; } /** 0..1, Mind.Strain */ public float Strain; bool after; float high, eased, soft; // soft: the first half minute after a death is slow, but whatever the beat puts there is there
        public bool Relieving => Phase == TensionPhase.Relief;
        public float PeekyVisible; public float PeekyAbsent { get; private set; } = 9999f; public int Scares; public float Quiet { get; private set; } public float Grace { get; private set; }
        int deathsHere; string beat = ""; public int DeathsHere => deathsHere;

        public void Checkpoint(string id) { Grace = CheckpointGrace; if (id != beat) { beat = id ?? ""; deathsHere = 0; } }
        public void Revived() { Grace = CheckpointGrace; Tension = Mathf.Min(Tension, .15f); Go(TensionPhase.Build); soft = ReliefShort; Quiet = 0; }
        public void Died() => deathsHere++;
        /// <summary>A beat begins. hunts: the plan of the night has a hunt in it, so whatever breath was left is over.</summary>
        public void Beat(string shortId, bool hunts)
        {
            bool storm = shortId is "c5.01" or "c5.02" or "c5.03"; if (Storm && !storm) { Go(TensionPhase.Relief); after = true; } Storm = storm; if (storm && Relieving || hunts && Relieving && !after) Go(TensionPhase.Build);
        }
        public void EndGrace() => Grace = 0;
        /// <summary>From the third death on one checkpoint: 15% easier, never announced, never on Lost.</summary>
        public float Ease(Difficulty d) => deathsHere >= 3 && d != Difficulty.Lost ? .85f : 1f;

        /// <param name="threat">0..1 from the enemies near the player</param><param name="panic">0..1</param>
        public void Tick(float dt, float threat, float panic, bool peekyInView, bool peekyPresent, bool loud)
        {
            if (dt <= 0) return; Grace = Mathf.Max(0, Grace - dt); PhaseClock += dt; soft -= dt; if (Phase != TensionPhase.Relief || threat < Near) PhaseTime += dt; Quiet = loud || threat > .55f ? 0 : Quiet + dt;
            if (peekyInView) { PeekyVisible += dt; PeekyAbsent = 0; } else if (!peekyPresent) PeekyAbsent += dt;
            float target = Mathf.Clamp01(threat * .75f + panic * .35f);
            float rate = target > Tension ? .10f + .35f * threat : Phase == TensionPhase.Relief ? .12f : .035f; Tension = Mathf.MoveTowards(Tension, target, rate * dt);
            switch (Phase)
            {
                case TensionPhase.Build: high = Tension > .3f ? high + dt : 0; if (Tension > .72f) Go(TensionPhase.Peak); else if (high > LongBuild && !Storm) Go(TensionPhase.Relief); break;
                case TensionPhase.Peak: if ((PhaseTime > 22f || Tension < .45f && PhaseTime > 6f) && !Storm) Go(TensionPhase.Relief); break;
                case TensionPhase.Relief: if (threat < Near) eased += dt; if (PhaseTime > Breath || !after && Strain <= Strained && PhaseTime > ReliefShort && Tension < .3f || PhaseClock > Longest + (after ? AfterStorm : 0)) Go(TensionPhase.Build); break;
            }
        }
        float Breath => after ? AfterStorm : Strain > Strained ? ReliefStrained : ReliefLong;
        /// <summary>True once for every thirty quiet seconds of relief: something in him lets go as well.</summary>
        public bool Eased() { if (eased < StrainEvery) return false; eased -= StrainEvery; return true; }
        void Go(TensionPhase p) { Phase = p; PhaseTime = PhaseClock = high = 0; eased = 0; after = false; }
        /// <summary>Multiplier for mannequin pace. Relief slows them instead of removing them: the scrape is still heard, just less often.</summary>
        public float Pace => Phase == TensionPhase.Peak ? 1.12f : Phase == TensionPhase.Relief || soft > 0 ? .62f : Mathf.Lerp(.85f, 1.05f, Mathf.Clamp01(PhaseTime / 45f));

        /// <summary>Length of the death scene: full the first time in a run, short the second, none after that.</summary>
        public static float KillSeconds(bool peeky, int seen, bool calm) => seen >= 2 ? 0 : peeky ? calm ? 1.2f : seen == 0 ? 3.2f : 1.4f : seen == 0 ? 1.15f : calm ? .5f : .6f;
        /// <summary>Optional, unscripted sightings of Peeky must ask first. Story beats place him directly.</summary>
        public bool MayAppear(bool beforeChapter5) => Grace <= 0 && !Relieving && (!beforeChapter5 || PeekyVisible < VisibleBudget && PeekyAbsent >= AbsenceSeconds);
        public bool TryScare() { if (Scares >= ScareBudget || Quiet < ScareQuiet) return false; Scares++; Quiet = 0; return true; }
        /// <summary>A spawn point is fair when nobody sees it, it is not in the player's face and the checkpoint is old enough.</summary>
        public bool FairSpawn(bool seen, float distance) => !seen && distance > 7f && Grace <= 0;
    }
}
