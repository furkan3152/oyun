// Co-op contract. G.Coop is the same service as G.Net, with everything a two player horror game needs on top of a connection.
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace OneWatching
{
    public enum CoopRole { Danny, Zoe }
    /// <summary>What he does with two pairs of eyes (16, 1.2.1). Work: his own errand. To: he comes for one. Between: both look, he stands. Turning: one has stopped, his head goes first. Held: the hands under the steel.</summary>
    public enum PairPhase : byte { Work, To, Between, Turning, Held }
    public enum PingKind { Look, DontLook, Wait, Here }
    /// <summary>Solo = a co-op run whose partner is gone: beats use their solo fallback. Pending = partner is back, joins at the next checkpoint.</summary>
    public enum CoopLink { Off, Hosting, Joining, Together, Reconnecting, Pending, Solo }

    /// <summary>Two machines, two texts: a prompt, a figure or a file that is not the same for both. Alone, everybody is Danny.</summary>
    public static class Side
    {
        public static CoopRole Role => G.Coop is { } c && (c.Active || c.State != null) ? c.Role : CoopRole.Danny; // a guest whose host is gone plays on alone, and stays who he is
        public static T Pick<T>(T danny, T zoe) => Role == CoopRole.Zoe ? zoe : danny;
        /// <summary>The line of this player: "x_zoe" on Zoe's machine when it exists, else "x".</summary>
        public static string Line(string id) => Role == CoopRole.Zoe && G.Lines != null && G.Lines.Has(id + "_zoe") ? id + "_zoe" : id;
    }

    /// <summary>What the other player is doing, as last reported by their machine. Positions are Unity space.</summary>
    public struct PartnerState
    {
        public Vector3 Position, Eye, Look; public float Yaw, Pitch, Speed, Stillness, Noise, Battery, Sanity, Panic; public string Room, HidingIn, CarriedId;
        public bool Flashlight, Crouching, Running, Filming, Phone, Posing, HoldingBreath, Caught, Dead, Paused, InMinigame;
        /** his hand is held out, he squeezes, he has hold of the work, his eyes are shut */ public bool Hand, Squeeze, Haul, EyesShut; /** half a second without a word from his machine, or a minute without a finger on it: no eyes, no hands, nobody touches him */ public bool Absent, Away; /** which way he wants to walk, flat, up to 1 */ public Vector3 Wish;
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
        // Two pairs of eyes (16, 1.2.1). In a night without a partner Phase is Work and nobody asks.
        /// <summary>True while both play and he follows the rule of the four eyes. False: the rules of one.</summary>
        bool PairRule => false; PairPhase PeekyPhase => PairPhase.Work; /** his face points at him, or null: at his hands */ CoopRole? PeekyFaces => null; /** arms he has raised between the two: 0 to 2 */ int PeekyArms => 0;
        /// <summary>Host: he has lost the one he was after, by the rules of the hunt. Back to work.</summary>
        void PeekyLost() { } /** Host: may he take the player of this machine now? The answer for the partner is MayGrabPartner. */ bool MayGrabMe(float distance) => true;
        /** Host: only the hands under the steel count now (co3.06); false: back to work */ void PeekyHold(bool on) { }
        /// <summary>Host: of two noises he goes to the one of whoever has hardly moved. True: the partner's.</summary>
        bool PeekyHearsPartner => false;
        /// <summary>Host: a grab is only fair when the partner's machine already showed the step that brought the enemy there.</summary>
        bool MayGrabPartner(string enemyId);
        /// <summary>0..1 light the partner's flashlight throws on a point. World.LightAt adds this.</summary>
        float PartnerLight(Vector3 p);

        // Caught and pulled down
        /// <summary>Player.Die calls this first. True = co-op takes over: he makes somebody ready instead of killing him (16, 1.6); do not run the death screen.</summary>
        bool TryCatch(string cause);
        /// <summary>Host: an enemy caught the partner. False when it was not fair or not possible.</summary>
        bool CatchPartner(string enemyId, string cause);
        bool Caught { get; } bool PartnerCaught { get; } /** the friend's hand has been in his for long enough */ void Rescue(); /** 1 when the song begins, 0 when it is over; 0 while nobody is held */ float SongLeft => 0f; /** what he has finished on somebody, for the rest of the night */ Marks MarksOf(CoopRole who) => Marks.None;

        /// <summary>Whoever stands on the far side of the steel: he sees and is seen, and nobody lays a hand on him. Set by the scene on both machines.</summary>
        CoopRole? BehindSteel { get => null; set { } } /** Host: something louder than the song. He puts down the comb and goes to look; whoever sat there gets up by himself */ void LetsGo() { }

        // The night for two
        /// <summary>Everything a beat may read to build itself at any step. Null outside a co-op run. Only the machine that decides (G.Authority) writes it; the other one gets it on every step and once a second.</summary>
        CoopState State => null; /** Host: the running beat goes on with this step, on both machines, and it is saved on both. */ void StepTo(int step) { }
        /// <summary>Host, every frame: the job goes on. Guest: what has happened to it since the last frame. Both give the same cues, so a beat is written once.</summary>
        JobCue Work(PairJob job, float dt, in JobHand danny, in JobHand zoe, bool heIsNear = false) => job.Tick(dt, danny, zoe, heIsNear);
        /// <summary>"1 watching you": who has eyes on the player of this machine. -1 where there is no number.</summary>
        int WatchingMe => -1; /** the friend films, and he is in the picture */ bool FilmedByFriend => false; /** has not touched anything for a minute */ bool Away(CoopRole who) => false;
        /// <summary>The figure in the friend's clothes while the friend is gone, or null.</summary>
        Transform Standing => null; /** where the running work needs a second pair of hands: the figure goes there when nobody looks. Null: it follows */ Vector3? StandAt { get => null; set { } }
        /// <summary>What he does with his hands, for the friend and for the host: held out, squeezing, on the work.</summary>
        /** which way the player of this machine wants to walk, also when something holds him */ Vector3 MyWish => Vector3.zero; bool HandOut { get => false; set { } } bool Hauling { get => false; set { } } /** he holds the friend's hand */ bool HandInHand => false; bool EyesShut => false; /** the friend squeezed the hand just now */ event Action Squeezed { add { } remove { } }
        /// <summary>The one honest sentence about the line of this room: a line id, or null while it is not known.</summary>
        string LineOfRoom => null; bool AskRouter { get => false; set { } }
        /// <summary>In the lobby: the friend has a later version of the night that is saved here, or null. Continue takes it, unless it is turned down.</summary>
        CoopState FriendsNight => null; void TurnDown() { }
        /// <summary>The other machine has the last step on its disk as well.</summary>
        bool BothSaved => true;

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

    /// <summary>What the difficulty changes in the night for two (16, 1.2.10).</summary>
    /// <summary>The two are on a call: Danny and Zoe leave the talking to them. Everybody answers for his own machine.</summary>
    public static class CoopTalk { public const string Key = "coop.talk"; public static bool On => G.Game?.Meta(Key, false) ?? false; }
    public static class PairTuning { public static float HuntSpeed(Difficulty d) => d switch { Difficulty.Viewer => 4.3f, Difficulty.Creator => 4.6f, _ => 4.9f }; /** figures that move at once within eight metres */ public static int Movers(Difficulty d) => d == Difficulty.Viewer ? 1 : 2; }
}
