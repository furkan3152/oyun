// Co-op contract. G.Coop is the same service as G.Net, with everything a two player horror game needs on top of a connection.
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace OneWatching
{
    public enum CoopRole { Danny, Zoe }
    public enum PingKind { Look, DontLook, Wait, Here }
    /// <summary>Solo = a co-op run whose partner is gone: beats use their solo fallback. Pending = partner is back, joins at the next checkpoint.</summary>
    public enum CoopLink { Off, Hosting, Joining, Together, Reconnecting, Pending, Solo }

    /// <summary>Two machines, two texts: a prompt, a figure or a file that is not the same for both. Alone, everybody is Danny.</summary>
    public static class Side
    {
        public static CoopRole Role => G.Coop != null && G.Coop.Active ? G.Coop.Role : CoopRole.Danny;
        public static T Pick<T>(T danny, T zoe) => Role == CoopRole.Zoe ? zoe : danny;
        /// <summary>The line of this player: "x_zoe" on Zoe's machine when it exists, else "x".</summary>
        public static string Line(string id) => Role == CoopRole.Zoe && G.Lines != null && G.Lines.Has(id + "_zoe") ? id + "_zoe" : id;
    }

    /// <summary>What the other player is doing, as last reported by their machine. Positions are Unity space.</summary>
    public struct PartnerState
    {
        public Vector3 Position, Eye, Look; public float Yaw, Pitch, Speed, Stillness, Noise, Battery, Sanity, Panic; public string Room, HidingIn, CarriedId;
        public bool Flashlight, Crouching, Running, Filming, Phone, Posing, HoldingBreath, Caught, Dead, Paused, InMinigame;
    }
    public struct LanGame { public string Code, Address; public CoopRole HostRole; public bool SameVersion, Full; }
    public struct SecretResult { public int Mine, Theirs; /// <summary>False when the partner was gone or never answered; Theirs is then the fallback.</summary>
        public bool TheyChose; }

    public interface ICoop : INet
    {
        CoopRole Role { get; } CoopRole PartnerRole { get; } CoopLink Link { get; } /// <summary>For the next Host(). The guest gets the other one.</summary>
        void PreferRole(CoopRole role); event Action<CoopLink> LinkChanged;
        /// <summary>Line id that explains the last failure ("co_err_full"), or null.</summary>
        string LastError { get; } float RttMs { get; }
        /// <summary>True in a co-op run while no partner is playing.</summary>
        bool Solo { get; }
        /// <summary>Seconds on a clock both machines agree on. Use it to compare timings (the clap).</summary>
        double SharedTime { get; }
        PartnerState PartnerInfo { get; }

        // LAN
        void StartSearch(); void StopSearch(); IReadOnlyList<LanGame> Found { get; }

        // Gaze. Raw view only: the caller still applies the light rule of chapter 3.
        /// <summary>Local player or partner has this point in the mannequin zone (40 degrees, line of sight, 150 ms memory).</summary>
        bool AnyoneSees(Vector3 p);
        /// <summary>Host: ask right before every mannequin pose snap. False while anyone sees it or saw it a moment ago.</summary>
        bool MayStep(string mannequinId);
        bool PartnerInGaze(Vector3 p, float halfAngleDeg);
        /// <summary>Host: Peeky goes to whoever centred him last. True when that is the partner.</summary>
        bool PeekyWantsPartner { get; }
        /// <summary>Host: a grab is only fair when the partner's machine already showed the step that brought the enemy there.</summary>
        bool MayGrabPartner(string enemyId);
        /// <summary>0..1 light the partner's flashlight throws on a point. World.LightAt adds this.</summary>
        float PartnerLight(Vector3 p);

        // Caught and pulled down
        /// <summary>Player.Die calls this first. True = co-op takes over (posed on a plinth, partner has 30 s); do not run the death screen.</summary>
        bool TryCatch(string cause);
        /// <summary>Host: an enemy caught the partner. False when it was not fair or not possible.</summary>
        bool CatchPartner(string enemyId, string cause);
        bool Caught { get; } bool PartnerCaught { get; } float RescueSecondsLeft { get; } void Rescue();

        void Ping(PingKind kind);

        // Story helpers
        /// <summary>Both players must arrive at the same named point. Completes true when both did, false on timeout or without a partner.</summary>
        Awaitable<bool> Meet(string point, float timeout, CancellationToken ct);
        /// <summary>Secret choice: nobody learns the other option before both are locked in.</summary>
        Awaitable<SecretResult> Secret(string id, int option, float timeout, int fallback, CancellationToken ct);
        /// <summary>Same number on both machines for the same topic and run.</summary>
        int SharedSeed(string topic);
        /// <summary>Split information: which of the clues this player may see. The partner sees the others. Alone you see all of them.</summary>
        bool[] Clues(string topic, int count);
        /// <summary>Look of each figure for this player. Exactly one figure differs between the players.</summary>
        int[] Figures(string topic, int count, int variants); bool IsOddFigure(string topic, int count, int index);
        /// <summary>A small board: each player writes own keys, reads the partner's. Survives a reconnect.</summary>
        void Post(string key, string json); string PartnerPost(string key);
        /// <summary>This machine moves the prop from now on (pushing the cart, steering). Carrying claims by itself.</summary>
        bool ClaimProp(string propId, bool claim);
    }
}
