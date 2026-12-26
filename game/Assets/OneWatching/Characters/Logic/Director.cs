using System;
using UnityEngine;
namespace OneWatching.Chars
{
    public enum TensionPhase { Build, Peak, Relief }

    /// <summary>Pacing. Tension builds while the player is hunted, holds briefly, and then relief is real: enemies ease off.</summary>
    public sealed class Director
    {
        public const float VisibleBudget = 240f, AbsenceSeconds = 360f, CheckpointGrace = 8f, ScareQuiet = 40f; public const int ScareBudget = 5;
        public TensionPhase Phase { get; private set; } public float Tension { get; private set; } public float PhaseTime { get; private set; }
        public float PeekyVisible; public float PeekyAbsent { get; private set; } = 9999f; public int Scares; public float Quiet { get; private set; } public float Grace { get; private set; }
        int deathsHere; string beat = ""; public int DeathsHere => deathsHere;

        public void Checkpoint(string id) { Grace = CheckpointGrace; if (id != beat) { beat = id ?? ""; deathsHere = 0; } }
        public void Revived() { Grace = CheckpointGrace; Tension = Mathf.Min(Tension, .15f); Phase = TensionPhase.Relief; PhaseTime = 0; Quiet = 0; }
        public void Died() => deathsHere++;
        public void EndGrace() => Grace = 0;
        /// <summary>From the third death on one checkpoint: 15% easier, never announced, never on Lost.</summary>
        public float Ease(Difficulty d) => deathsHere >= 3 && d != Difficulty.Lost ? .85f : 1f;

        /// <param name="threat">0..1 from the enemies near the player</param><param name="panic">0..1</param>
        public void Tick(float dt, float threat, float panic, bool peekyInView, bool peekyPresent, bool loud)
        {
            if (dt <= 0) return; Grace = Mathf.Max(0, Grace - dt); PhaseTime += dt; Quiet = loud || threat > .55f ? 0 : Quiet + dt;
            if (peekyInView) { PeekyVisible += dt; PeekyAbsent = 0; } else if (!peekyPresent) PeekyAbsent += dt;
            float target = Mathf.Clamp01(threat * .75f + panic * .35f);
            float rate = target > Tension ? .10f + .35f * threat : Phase == TensionPhase.Relief ? .12f : .035f; Tension = Mathf.MoveTowards(Tension, target, rate * dt);
            switch (Phase)
            {
                case TensionPhase.Build: if (Tension > .72f) Go(TensionPhase.Peak); break;
                case TensionPhase.Peak: if (PhaseTime > 22f || Tension < .45f && PhaseTime > 6f) Go(TensionPhase.Relief); break;
                case TensionPhase.Relief: if (PhaseTime > 28f && Tension < .3f || PhaseTime > 50f) Go(TensionPhase.Build); break;
            }
        }
        void Go(TensionPhase p) { Phase = p; PhaseTime = 0; }
        /// <summary>Multiplier for mannequin pace. Relief slows them instead of removing them: the scrape is still heard, just less often.</summary>
        public float Pace => Phase == TensionPhase.Peak ? 1.12f : Phase == TensionPhase.Relief ? .62f : Mathf.Lerp(.85f, 1.05f, Mathf.Clamp01(PhaseTime / 45f));

        /// <summary>Length of the death scene: full the first time in a run, short the second, none after that.</summary>
        public static float KillSeconds(bool peeky, int seen, bool calm) => seen >= 2 ? 0 : peeky ? calm ? 1.2f : seen == 0 ? 3.2f : 1.4f : seen == 0 ? 1.15f : calm ? .5f : .6f;
        /// <summary>Optional, unscripted sightings of Peeky must ask first. Story beats place him directly.</summary>
        public bool MayAppear(bool beforeChapter5) => Grace <= 0 && (!beforeChapter5 || PeekyVisible < VisibleBudget && PeekyAbsent >= AbsenceSeconds);
        public bool TryScare() { if (Scares >= ScareBudget || Quiet < ScareQuiet) return false; Scares++; Quiet = 0; return true; }
        /// <summary>A spawn point is fair when nobody sees it, it is not in the player's face and the checkpoint is old enough.</summary>
        public bool FairSpawn(bool seen, float distance) => !seen && distance > 7f && Grace <= 0;
    }
}
