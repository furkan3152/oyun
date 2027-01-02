// The contract between all modules. Feature assemblies reference only OneWatching.Core and talk through these interfaces via G.
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace OneWatching
{
    public enum GameMode { Story, Coop, Speedrun }
    public enum Difficulty { Viewer, Creator, Lost }      // easy: list + marker, normal: list, hard: nothing, repairs break again
    public enum ViewMode { Webcam, Third, First }
    public enum LightPreset { Open, ClosedNight, Blackout, Generator, Flashback1996, FakeMorning }
    public enum LightLayer { Main, Emergency }
    public enum Era { Now, Y1996 }
    public enum MusicState { None, MallDay, MallClosing, NightFun, Unease, Dread, Stalked, Chase, Flashback, Chapel, Mom, Menu, MenuMorning, EndingWarm, EndingCold, Credits }
    public enum PeekyState { Dormant, Display, Lurk, Approach, Search, Chase, Inspect, Led, Sleep, Perform, /** does one small kind thing and does not hunt; looking at him neither feeds nor drives him */ Caring, /** stands at a button and keeps it pressed: absent from everywhere else */ HoldsDown, /** sits in somebody's place (a hiding place, a chair) and was there first; does nothing */ Occupies }
    public enum MannequinState { Prop, Stalker, Hunting, Returned, /** never leaves the seat; only the head turns, and only in a dark frame */ Seated }
    public enum PhonePage { Home, Messages, Voicemail, Gallery, Tasks, Live, Notes, Analytics }
    /// <summary>What the phone gets. Wifi: files, chat and stream, but no calls. OneBar: only on the roof. WifiCalling: from the roof to the end, she can ring.</summary>
    public enum PhoneSignal { Full, None, Wifi, OneBar, WifiCalling }
    public enum MinigameKind { Wires, Fuses, Breakers, Valve, Keypad, Signal, Crank, Projector, Rhythm }

    /// <summary>Service hub. Filled by Bootstrap; modules register themselves with [ServiceProvider] factories.</summary>
    public static class G
    {
        public static IGame Game; public static IWorld World; public static IPlayer Player; public static IEnemies Enemies;
        public static IAudio Audio; public static IUI UI; public static IStory Story; public static INet Net; public static IMinigames Minigames; public static IModes Modes;
        public static IThings Things; public static ISettings Settings; public static Layout Layout; public static LineDb Lines;
        /// <summary>What this night remembers: Run.Night (counters), Run.Mind (habits), Run.Hides (what he learned about hiding), Run.Panels. Null without a game. Never keep one: a load brings new ones.</summary>
        public static NightRun Run => Game?.Run;
        /// <summary>Same object as Net. Null when the Net module is missing.</summary>
        public static ICoop Coop => Net as ICoop;
        /// <summary>False only on a co-op guest: the host simulates enemies, hazards and loose props; a guest shows what it is told.</summary>
        public static bool Authority => Net == null || !Net.Active || Net.IsHost;
    }

    public interface IGame
    {
        GameMode Mode { get; } Difficulty Difficulty { get; } CommandLine Cmd { get; }
        /// <summary>0..100. Low sanity causes hallucinations, never an instant death.</summary>
        float Sanity { get; } void AddSanity(float delta, string reason);
        /// <summary>0..100, transient: shake, vignette, breath noise. Lowered by breathing, light and quiet rooms.</summary>
        float Panic { get; } void AddPanic(float delta);
        int Views { get; } void AddViews(int delta);
        /// <summary>Run flags: saved with the checkpoint.</summary>
        T Get<T>(string key, T fallback = default); void Set<T>(string key, T value);
        /// <summary>Meta flags: survive runs (endings seen, playthroughs, best times).</summary>
        T Meta<T>(string key, T fallback = default); void SetMeta<T>(string key, T value); void WipeMeta();
        int ItemCount(string id); void AddItem(string id, int n = 1); bool UseItem(string id, int n = 1);
        void SaveCheckpoint(string beatId); bool HasSave { get; }
        void NewRun(GameMode mode, Difficulty difficulty, string startBeat = null); void Continue();
        void RestartFromCheckpoint(); void FinishEnding(string endingId); void QuitToMenu();
        float RunTime { get; } bool Paused { get; set; } bool InMenu { get; }
        // ---- added by the core services; default bodies keep other implementations valid.
        // GameState owns the death sequence. On Ev.PlayerDied (raise it from IPlayer.Die, nothing else) it stops the story, books the sanity loss, runs IEnemies.KillCam and IUI.ShowDeath,
        // rewinds the flags and calls IStory.Start(checkpoint). In chapter 5 the last allowed catch loads nothing: he wakes on plinth 8 in c5.05 ("woke_on_plinth"); the count is the flag "catches".
        // It also owns fades between runs: the picture is black when IStory.Start is called and fades in after the beat's Setup, unless the beat calls IUI.Fade itself or HoldBlack is set.
        // AddSanity: use the SanityReason names (Core/Rules.cs) so that amounts and caps of 0.4 apply; "clip:N03", "voicemail:vm2" and "story:c3.10" count once.
        /// <summary>Beat id of the last checkpoint, or null.</summary>
        string LastCheckpoint => null; /** deaths since the last checkpoint was reached */ int DeathsHere => 0; /** 0.85 after three deaths at one checkpoint, else 1 */ float EnemyEase => 1f;
        /// <summary>Finished runs. 0 on the first playthrough.</summary>
        int FinishedRuns => 0; /** how many had ended when this run began: who goes on after an ending is still in the same night */ int NightsBefore => 0; /** true from the second playthrough on */ bool NewGamePlus => false; bool EndingSeen(string endingId) => false;
        /// <summary>Marks a flag or item that survives death. Tapes, notes, dolls, voicemails, clips and replies do so by name.</summary>
        void Keep(string key) { } /** what is kept is written into the save now: whoever stops in the middle of a long scene goes on from there */ void Remember() { } bool HasFlag(string key) => false;
        bool HasSaveFor(GameMode mode) => mode == GameMode.Story && HasSave; void Continue(GameMode mode) => Continue();
        /// <summary>True between a death and the next beat, and while scenes load.</summary>
        bool Busy => false; /** the story wants the screen to stay black after a start; it fades in itself */ bool HoldBlack { get => false; set { } }
        /// <summary>1 = normal. More while the player holds [Skip] through a part without control: the tape runs forward, nothing is left out. Set by the story, shown by the interface, reset by every scene change.</summary>
        float FastForward { get => 1f; set { } }
        // ---- second wave
        NightRun Run => null;
        /// <summary>"From where?" after an ending: the first checkpoint of every chapter this run has reached, in order.</summary>
        /// <summary>Set while a run is taken up again behind its last picture: 1 at the credits, 2 at the officers. The ending itself has long been counted.</summary>
        int After => 0; /** how far the evening after the ending has come: 2 the credits are over, 0 everything is */ void AfterCame(int part) { }
        IReadOnlyList<string> ChapterStarts => Array.Empty<string>(); /** goes on from one of them, as it was then */ void ContinueFrom(string beatId) => Continue();
        // ---- the night for two (16, 1.7). Beats read and write G.Coop.State and never these
        /// <summary>The state this run was started with, or null.</summary>
        CoopState Night => null; /** of the night with this number, or of the last one: null when nothing is saved */ CoopState SavedNight(uint runId = 0) => null; void SaveNight(CoopState s) { } void StartNight(Difficulty difficulty, CoopState s) { }
    }

    public interface IWorld
    {
        Transform Root { get; } string RoomAt(Vector3 p);
        void SetPreset(LightPreset preset, float fade = 1f);
        /// <param name="zone">room id or "*"</param>
        void SetPower(string zone, LightLayer layer, float value, float fade = 0f, Color? tint = null); float GetPower(string zone, LightLayer layer); /** main power at a point, 0..1; also knows whether its row of lights is already out */ float PowerAt(Vector3 p) => GetPower(RoomAt(p), LightLayer.Main);
        void Flicker(string zone, float seconds, float strength = 1f, float endValue = -1f);
        /// <summary>The lamps of the whole building sink to this share for the length of a scene, and the rules do not notice: 1 = as they are. What a scene hangs up with AddLamp keeps its own light.</summary>
        float Hush { get => 1f; set { } }
        /// <summary>0 dark .. 1 fully lit, including flashlight influence when includeFlashlight.</summary>
        float LightAt(Vector3 p, bool includeFlashlight = true);
        void SetEra(Era era); IDoor Door(string id); IEnumerable<IDoor> Doors { get; }
        /// <summary>Named scene object (prop id, e.g. "peeky_statue", "tv_wall", "scooter_1"); null if missing.</summary>
        GameObject Prop(string id); GameObject SpawnProp(string type, Vector3 pos, float yaw, string id = null); void Despawn(string id);
        bool CanSee(Vector3 from, Vector3 to);
        bool TryPath(Vector3 from, Vector3 to, List<Vector3> corners); /** a way for whoever does not climb ladders: everybody but the player */ bool TryWalk(Vector3 from, Vector3 to, List<Vector3> corners) => TryPath(from, to, corners);
        void ShowSet(string setId); // "bedroom"; null = mall only
        void SetScreen(string screenId, Texture tex); // TVs, cinema, monitors
        IHazards Hazards { get; }
        // ---- added by the world module; default bodies keep other implementations valid
        LightPreset Preset => LightPreset.Open; Era Era => Era.Now;
        /// <summary>Everything back to the start of a run: doors, lamps, spawned props, screens, glass floor, hazards. Called on Ev.RunStarted; a beat's Setup may call it too.</summary>
        void ResetState() { }
        /// <summary>The lights go out row by row, the farthest first, ending at a point. Raises Ev.LightsRow for every row. value is what is left behind the front (0..1).</summary>
        void ShutRows(Vector3 toward, float seconds, float value = 0f, LightPreset? then = null) { }
        /// <summary>A named single light that counts for LightAt (bulb, pull-cord lamp, spot). angle 0 = bulb, else the full cone in degrees. Adding an existing id moves it.</summary>
        ILamp AddLamp(string id, Vector3 pos, Vector3 dir, Color color, float intensity = 1f, float range = 6f, float angle = 0f) => null;
        /** By name: a lamp a scene added, or one of lighting.json. Of those Intensity is the share of what the plan gives them, 0 to 1; the next beat finds them as the plan has them. */ ILamp Lamp(string id) => null; void RemoveLamp(string id) { } /** The lamps and the air of another beat of lighting.json, in the middle of a scene that changes its place. Until the next beat begins. */ void LightAs(string beatId) { }
        /// <summary>Security cameras. All feeds together cost at most one extra camera render per frame.</summary>
        void AddCamera(string id, Vector3 pos, Vector3 lookAt, float fov = 70f) { } /** cameraId null = back to the texture of SetScreen */ void ShowCamera(string screenId, string cameraId) { } Texture CameraFeed(string cameraId) => null;
        /// <summary>One picture, 512 by 288, by the second camera in the next frame in which it has nothing to do. The texture belongs to the camera: read it at once. Null: there will be none.</summary>
        void TakePicture(Vector3 pos, Vector3 lookAt, float fov, System.Action<Texture> done) => done(null);
        /// <summary>Two mirrors that look at each other, by the ids of their props (spawned ones may be used): in the glass in front one sees the glass behind, and in that one his own back. Nearly free: the two take turns, one picture in a frame. null, null lets go.</summary>
        void FacingGlass(string front, string behind) { }
        /// <summary>Breath on the nearest glass pane, and a smile drawn into it (0..1 = how far it is drawn). breath 0 clears it.</summary>
        void FogGlass(Vector3 point, float radius, float breath, float smile = 0f) { }
        // ---- second wave
        /// <summary>Doors, grilles and ladders as a beat finds them (Core/NightPlan.cs, from the steps of layout.json), called at the start of every beat. Behind the black everything changes at once, in play only what the player cannot see, the rest as soon as he looks away. after: as the beat leaves them. Null: the day. Does nothing in a mall without steps.</summary>
        void SetStep(string beatId, bool after = false) { } /** the beat of the plan the building stands in now, null by day and in a mall without steps */ string Step => null;
        bool LadderDown(string id) => false; /** a folded ladder comes down, with noise; it stays down */ void PullLadder(string id) { }
        /// <summary>The cabin of the lift stands on this storey from now on ("C": over the top floor, and nobody sent it there).</summary>
        void StandLift(string storey, string id = "lift") { } /** the next ride takes so many seconds, and the doors open once at a storey nobody chose */ void LiftTrip(float seconds, string stopAt = null, string id = "lift") { }
        /// <summary>The front shutter with its dial, by the id of its door ("d_main"). Null in a mall without it.</summary>
        IShutter Shutter(string doorId) => null;
        /// <summary>A button, timer or movement lamp of layout.json. Null if missing.</summary>
        ISwitch Switch(string id) => null;
        /// <summary>Somebody moves there: movement lamps that see the point light up, for him as for the player. The player module reports the player, the characters module everybody else.</summary>
        void Stir(Vector3 at, string who = "player") { }
        /// <summary>The carton, hamper, tent or sheet that moves along when he shifts in this hiding place (HidePlaces.Move). Null: it stands where it stands, and he cannot shift in it.</summary>
        GameObject HideThing(string hideId) => null;
        /// <summary>Lamps go out one after another in the given order (area, room or lamp ids), one every so many seconds; Ev.LampOut for each. A new order replaces the old one, null stops it. What is out stays out until SetLamps or ResetState.</summary>
        void PutOut(IReadOnlyList<string> order, float every, string who = "peeky") { }
        /// <summary>Switches the lamps of an area, a room or one lamp by hand, any time.</summary>
        void SetLamps(string id, bool on, string who = "player") { } /** the lamps whose names begin like this burn without their panel, until it is taken back: the made-up rooms in the night after he has pressed A out */ void OwnPower(string lamps, bool on) { } bool LampsOn(string id) => true;
    }
    /// <summary>A lamp that lights for somebody and goes out by itself.</summary>
    public interface ISwitch { string Id { get; } /** "button","timer","motion" */ string Kind { get; } bool On { get; } float SecondsLeft { get; } /** false: a broken one, or no power */ bool Works { get; set; } void Press(string who = "player"); void Off(); }
    /// <summary>The steel shutter that is wound by hand. Raises Ev.ShutterTurned while the dial moves and Ev.ShutterSlipped when it starts to run back.</summary>
    public interface IShutter
    {
        ShutterDial Dial { get; } /** turns of the dial; returns how many were made */ float Wind(float turns);
        /// <summary>For Setup, at once. c5.01: Set(0, false, ShutterDial.FirstLight). c5.07: Set(ShutterDial.FirstLight, false).</summary>
        void Set(float turns, bool slipsBack, float limit = ShutterDial.Full);
    }
    /// <summary>One controllable light of the world.</summary>
    public interface ILamp { string Id { get; } bool On { get; set; } float Intensity { get; set; } Color Color { get; set; } Vector3 Position { get; set; } /** which way a lamp of lighting.json shines, until the next beat; a lamp that hangs keeps its own */ void Turn(Vector3 way) { } /** On for onSeconds of every period. 0 = steady. The period is readable, never a strobe. */ void Blink(float period, float onSeconds); }
    public interface IDoor { string Id { get; } bool IsOpen { get; } bool Locked { get; } Vector3 Position { get; } void Open(float seconds = 1f); void Close(float seconds = 1f); void Slam(); void Lock(); void Unlock();
        /// <summary>0 closed .. 1 open, live.</summary>
        float Openness => IsOpen ? 1f : 0f; string Kind => null; /** Stop part way: a crack to look through, a shutter at 30%. Works on locked doors. */ void MoveTo(float openness, float seconds = 1f) { if (openness > .5f) Open(seconds); else Close(seconds); }
        /// <summary>Metres of opening, 0 shut: a grille that hangs 1.1 m up, a door that stands ajar.</summary>
        void OpenBy(float metres, float seconds = 1f) => MoveTo(Mathf.Clamp01(metres / 2.4f), seconds); /** feet get through as it is now, maybe ducking */ bool Passable => IsOpen; /** clear height under it now */ float Headroom => 2.4f;
        /** Do these feet stand under it or closer to its sill than reach? */ bool NearSill(Vector3 feet, float reach) { var d = Position - feet; d.y = 0f; return d.magnitude < reach; } }
    public interface IHazards { void Vacuums(bool on); void Toys(bool on); void SpawnVacuum(string anchor); void ShatterGlassFloor(); /** as Shatter, but long ago: no sound, the pieces lie below */ void GlassIsGone() => ShatterGlassFloor();
        /** metres to the nearest toy that would go off */ float NextToy(Vector3 feet) => float.MaxValue; /** As Toys, but only on the parts of the floor a scene allows. */ void Toys(bool on, System.Func<Vector3, bool> where) => Toys(on); /** The batteries of the next row are empty. Returns how many could still go off. */ int TireToys(Vector3 at, int row = 8) => 0;
        /// <summary>Cracks in the atrium glass, 0..1, growing from a point. Never shrinks except by ResetState.</summary>
        void CrackGlassFloor(float amount, Vector3? from = null) { } float GlassCrack => 0f; bool GlassBroken => false; /** Winds up a toy at a point: a throwable decoy that walks, claps and sets off its neighbours. */ void WindToy(Vector3 pos, GameObject what = null) { } /* what: this very thing runs, and lies where it stops. Null: one of the wind-up toys. */ }

    public interface IPlayer
    {
        Transform Transform { get; } Vector3 EyePos { get; } Vector3 LookDir { get; } Camera Cam { get; } ViewMode View { get; }
        void SetView(ViewMode v); void SetWebcam(Transform camPoint);
        void Lock(string reason); void Unlock(string reason); bool Locked { get; }
        void Teleport(Vector3 pos, float yaw); void LookAt(Vector3 target, float seconds);
        bool Flashlight { get; set; } float Battery { get; set; } bool FlashlightAvailable { get; set; } /** his thumb writes: for so long the light hangs from the room to the floor */ void LowerLight(float seconds) { }
        bool IsPosing { get; } /// <summary>1 = perfectly still</summary>
        float PoseStillness { get; } string HidingIn { get; } bool HoldingBreath { get; } bool IsFilming { get; } float NoiseLevel { get; } bool IsCrouching { get; } bool IsRunning { get; }
        /// <summary>Point is inside the view frustum (margin in viewport units) and not occluded.</summary>
        bool Sees(Vector3 point, float margin = 0f); bool SeesBounds(Bounds b);
        /// <summary>Degrees between the view centre and the point. Independent of FOV and aspect ratio.</summary>
        float GazeAngle(Vector3 point);
        /// <summary>Gaze rule: within the given half angle and with line of sight. Mannequins use Gaze.MannequinHalfAngle, Peeky Gaze.PeekyHalfAngle.</summary>
        bool InGaze(Vector3 point, float halfAngleDeg);
        void Carry(GameObject prop); GameObject Carried { get; } void Drop();
        void LeaveHiding(); /// <summary>First line of Die must be: if (G.Coop?.TryCatch(cause) == true) return;</summary>
        void Die(string cause); bool Dead { get; } void Revive();
        void AllowAbilities(bool run = true, bool pose = true, bool hide = true, bool film = true, bool phone = true, bool breathe = true);
        void Shake(float amp, float seconds); void PlayAnim(string clip, float fade = 0.2f); // Danny's visible body
        void AimAt(Vector3 worldPoint); void BotMove(Vector3 worldDir, bool run); void BotPress(string action, bool down); // used by the autoplay bot only
        // ---- added by the player module; default bodies keep other implementations valid. Battery is 0..100. BotPress takes GameAction names.
        /// <summary>0..1 light the flashlight (or the 5% phone reserve) throws on a point, line of sight included. Zero beyond 3 m on the reserve.</summary>
        float FlashlightAt(Vector3 point) => 0f; /** Beam centre within the angle and unobstructed: counts as looking at Peeky. */ bool BeamOn(Vector3 point, float halfAngleDeg) => false; bool OnReserve => false;
        /// <summary>The camera turns towards a point; the player can pull away against it. strength 0..1 (1 = barely resistible). Ends itself after seconds, or on EndSoftLook when seconds is 0.</summary>
        void SoftLook(Transform target, Vector3 offset, float strength, float seconds) { } void EndSoftLook(float fade = 0.5f) { } /** 0..1 how hard the player is pulling away */ float SoftLookResistance => 0f;
        /// <summary>The story owns the camera: it glides to the point and stays, still breathing if handheld. fov 0 keeps the current one.</summary>
        void TakeCamera(Transform point, float blendSeconds, float fov = 0f, bool handheld = true) { } void ReleaseCamera(float blendSeconds = 0.8f) { } bool CameraTaken => false;
        /// <summary>Something else turns the head (a hand on the chin). Does not count as the player moving.</summary>
        void NudgeView(float yaw, float pitch, float seconds) { } /** Degrees the player has turned back against the last nudge. */ float NudgeRecentred => 0f;
        /// <summary>Held by something: control is lost, the view struggles towards it. Ends by itself, by Release, or by Die.</summary>
        void Grab(Transform by, float seconds, Action done = null) { } void Release() { } bool Grabbed => false;
        /// <summary>True while a sound covers the breath (the jingle phrase). Breathing out while posing is only safe then.</summary>
        bool BreathCovered { get => false; set { } } /** 0..1 */ float LungAir => 1f; /** 0..1 */ float GlassFog => 0f; /** seconds in the current pose, 0 outside */ float PoseSeconds => 0f;
        /// <summary>The camera that films Danny in Webcam and Third view. [Film] raises Ev.FilmPressed; the story decides what stopping means.</summary>
        bool Recording { get => false; set { } } /** Rooms where Danny lowers the phone again (Ev.FilmRefused). The chapel always does. */ bool RefuseFilm { get => false; set { } }
        Texture2D DeathFrame => null; /** Stands Danny on a plinth as if [Pose] was pressed there; hold=true keeps him until LeavePose. */ void EnterPose(string poseId, bool hold = false) { } void LeavePose() { }
        void HideIn(string hideId) { } void Throw() { } bool Leaning => false;
        /// <summary>+1 breathing in, -1 breathing out while the player uses [Breathe]; 0 otherwise. The player module plays those breaths itself.</summary>
        float GuidedBreath => 0f; /** Keeps Danny low where a room asks for it (vents). */ bool ForceCrouch { get => false; set { } } /** Hidden, he leans to the opening by himself, until he uses [Peek] or comes out. */ bool LeanOut { get => false; set { } }
        /** something in his arms, or a hand, draws the body along for this frame; walls still stop it */ void Pull(Vector3 metresPerSecond) { }
        // ---- second wave: hiding
        /// <summary>Kind of the present hiding as he remembers it: Layout.Anchor.Family, HideKinds.Cover while crouching behind a counter, HideKinds.Pose on a plinth he chose himself. Null in the open.</summary>
        string HideFamily => null; /** the piece of cover he crouches at, or null */ string Cover => null; float HideSeconds => 0f; /** somebody looked at him while he climbed in: this is not hiding */ bool SeenHiding { get => false; set { } }
        /// <summary>False when a place or the cover lies between the eye and the player. Everybody who looks for the player asks this, never HidingIn alone.</summary>
        bool VisibleFrom(Vector3 eye) => HidingIn == null;
        /// <summary>Somebody has ticked him off: chalk on the back of his jacket. Seen in mirrors, and from behind.</summary>
        bool MarkedBack { get => false; set { } }
        // ---- second wave: things in the hand
        /// <summary>Id of the thing in the right hand (IThings), or null. Hold shows it, null puts it into the bag. Things for two hands: no light, no phone, no running.</summary>
        string Held => null; void Hold(string thingId) { }
        /// <summary>What [Interact] would use now, or null.</summary>
        IInteractable InFocus => null;
        /// <summary>False when nobody who walks up to it, from no side, could put a hand on it: it lies in a wall, or furniture is in the way. The bot asks this for everything a scene offers.</summary>
        bool InReach(IInteractable it) => true;
    }
    public interface IInteractable { string Id { get; } string Prompt { get; } float HoldSeconds { get; } bool Enabled { get; } Vector3 Focus { get; } float Range { get; } void OnInteract();
        /// <summary>Work for two hands. While he carries something in both, there is no prompt here, only the reminder that he can put it down; nothing is refused.</summary>
        bool NeedsHands => false; /** this is the furniture it belongs to: it does not stand in the way of the hand */ bool Owns(Collider c) => false; /** what he can do wherever he stands, and only when he is not looking at anything else he could use */ bool Yields => false; }

    public interface IEnemies
    {
        IMannequin SpawnMannequin(string id, Vector3 pos, float yaw, string pose = "idle", int number = 0); IMannequin Mannequin(string id); IReadOnlyList<IMannequin> Mannequins { get; }
        IPeeky Peeky { get; } ICharacter SpawnCharacter(string kind, string id, Vector3 pos, float yaw); ICharacter Character(string id); void Despawn(string id); void DespawnAll();
        void SetCrowd(string preset); // "none","mall_day","mall_closing","audience_1996"
        void CalmAll(); void MakeNoise(Vector3 pos, float loudness, string who = "player"); bool AnyoneHunting { get; } float Threat { get; }
        void KillCam(string kind, Action done); /** a death scene has the stage: nobody acts by himself, but poses, looks and places still work. DespawnAll ends it */ bool Still { get => false; set { } }
        // ---- added by the characters module; default bodies keep other implementations valid
        /// <summary>0..1 pacing curve: it builds while hunted, peaks, then really lets go.</summary>
        float Tension => Threat;
        /// <summary>A scene has just started behind the black. On a phone those who frighten are drawn once now, or the first look at them would stop the picture while the machine gets ready for it.</summary>
        void Rehearse() { }
        /// <summary>Unscripted sightings of Peeky ask first: under 4 minutes seen before chapter 5, 6 minutes of absence between encounters, nothing within 8 s of a checkpoint, never in view.</summary>
        bool MayAppear(Vector3 at) => true; /** One of the five jumpscares. False = not now (needs 40 s of quiet). */ bool TryJumpscare() => true;
        /// <summary>Reaction of the crowd near a point (null = all). kind: "clap","cheer","awe","laugh","look","freeze","stare_one","hush","leave","point","film". strength 0..1 = how many join in.</summary>
        void CrowdReact(string kind, Vector3? at = null, float strength = 1f) { }
        /// <summary>A screen shows Peeky: centring it feeds him (chapter 4 on). Null removes it.</summary>
        void PeekyScreen(string id, Transform screen) { }
        // ---- second wave
        /// <summary>He moves something in the shop: his lens whirs at the source and does not turn to the player, then one scrape at the target. source: a figure id or an anchor; target: an anchor. False, and nothing happens, while one of the two places is seen. Ev.ShopMoved when it stands.</summary>
        bool MoveTheShop(string source, string target) => false;
        /// <summary>A full house: figures that sit (up to sixty), cheap, not in Mannequins. Null seats remove the group.</summary>
        void SeatFigures(string group, IReadOnlyList<Layout.Anchor> seats) { } /** whom their heads turn to; null = back to the screen */ void SeatedWatch(string group, Transform target) { }
        /// <summary>The film shows a dark frame. Heads of seated figures turn now and only now; whoever moves in it is heard by them.</summary>
        bool DarkFrame { get => false; set { } }
        /// <summary>A figure in a hiding place, in the posture of the player. It does nothing. Marks the place in HidePlaces.</summary>
        IMannequin FillHide(string hideId) => null;
    }
    public interface IActor { string Id { get; } Transform Transform { get; } bool Visible { get; set; } void LookAt(Transform t); void SetPose(string pose, float blend = 0f); void Teleport(Vector3 pos, float yaw);
        /// <summary>Last pose given to SetPose. Implement it so co-op guests see the same pose.</summary>
        string PoseName => null; }
    public interface IMannequin : IActor { MannequinState State { get; set; } float Speed { get; set; } int Number { get; } bool SeenNow { get; } void TurnHeadTo(Vector3 p); /** false: it comes, but keeps two metres and never grabs */ bool Lethal { get => true; set { } } /** seconds it stands at his back, unseen, before it takes hold */ float Patience { get => .7f; set { } } /** 0..1 */ float Cracks { get => 0f; set { } } }
    public interface ICharacter : IActor { void Play(string clip, float fade = 0.25f); void MoveTo(Vector3 p, float speed); bool Moving { get; } void Talk(bool on); void Expression(string name); /** guard and officers: the player is in their flashlight cone, lit, not hiding and not a mannequin */ bool CanSeePlayer => false; /** walks a round, stopping at each point; null stops */ void Patrol(IReadOnlyList<Vector3> points, float speed, float pause = 2f) { } }
    public interface IPeeky : IActor
    {
        PeekyState State { get; set; } float Attention { get; set; } bool PermanentChase { get; set; } float Smile { get; set; } bool EyesOn { get; set; }
        void Appear(Vector3 pos, float yaw, PeekyState state = PeekyState.Display); void Vanish(); void LeadTo(Vector3 p); float SpeedScale { get; set; } bool AsCameraHolder { get; set; }
        /// <summary>false: he comes to arm's length and stops there. Set it wherever the beat sheet says "cannot kill". Appear resets it to true.</summary>
        bool Lethal { get => true; set { } } /** how long the player has centred him since he appeared */ float LookedSeconds => 0f; /** 0..3 slips counted in this inspection */ int Tells => 0; float InspectSeconds { get => 20f; set { } }
        /// <summary>A hand reaches for the player: "shoulder","chin" (turns the head; turning back counts as a slip),"hair","hand","none".</summary>
        void Touch(string kind, float seconds = 2f) { } /** suit of 1996, or the friendly daylight face: clean, smile panel closed, REC off */ bool Tame { get => false; set { } }
        // ---- second wave
        /// <summary>Goes there, does one small kind thing and goes on: "tap","towel","sleeve","tuck","bed","curtain","lamp","button","cone","plate","tool","put_back","mend","sew","mop","book","sit","stack","pat","show","wind","quiet" ("mend" is his own mouth, standing; "sew" the same on a chair; "mop" the floor at that point). PeekyDid "care_<deed>" when it takes hold and "cared" when it is done; "dressed" when he has another body on. State is Caring meanwhile. His seam has poses as well, SetPose: "whole","torn","cover_tear","pinned".</summary>
        void Care(string deed, Vector3 at, float seconds = 3f) { } /** he is in that hiding place or on that chair; State is Occupies */ void Occupy(string placeId) { }
        /// <summary>Led: his hand is out. It can be taken, let go of and taken again as often as the player likes; looking at him lets go. PeekyDid "led_taken","let_go".</summary>
        bool HandOut { get => false; set { } } bool HandHeld => false; void HoldHand(bool on) { }
        /// <summary>The rule turned round: the player is the lens. Centring the subject feeds it (Attention rises, the room falls silent), looking anywhere else lets go. Null: the normal rule.</summary>
        void ReverseGaze(Transform subject) { } bool GazeReversed => false;
    }

    public interface IAudio
    {
        void Sfx(string name, Vector3? pos = null, float volume = 1f, float pitch = 1f); int Loop(string name, Transform follow, float volume = 1f, float maxDistance = 25f); void StopLoop(int handle, float fade = 0.5f);
        void Music(MusicState s, float fade = 2f); void MusicParam(string name, float value); // "tension","detune","muffle"
        /// <summary>Plays the voice line and returns its length in seconds (estimated from text when no clip exists).</summary>
        float Say(string lineId, Transform from = null); void StopVoice(); bool Speaking { get; } float VoiceLevel { get; }
        void WorldMute(float amount, float fade = 1f); // "the world goes quiet": what the story asks for. Everybody else uses Mute. Below 0: Peeky is there and takes no sound away
        /// <summary>The same for everybody who is not the story ("peeky","hiding","idle"): each keeps his own wish, the quietest one is heard, and 0 takes back only his own.</summary>
        void Mute(string who, float amount, float fade = 1f) => WorldMute(amount, fade);
        void SetVolume(string bus, float v01);
        // ---- added by the audio module; default bodies keep other implementations valid
        /// <summary>The four notes of "Smile at Merryfield" from a toy, chime, box or phone ("toy","chime","box","phone"). In danger the fourth is withheld and resolves when the player is safe. repeats -1 = until StopLoop(handle). detune in semitones: whoever plays it is not quite who they say they are.</summary>
        int Jingle(string timbre, Transform at = null, int repeats = 1, float gap = 4f, float detune = 0f) => 0;
        /// <summary>True while the notes sound: breathing out in a pose is covered.</summary>
        bool JingleCovers => false;
        /// <summary>Volume and pitch of a running Loop.</summary>
        void LoopParam(int handle, float volume, float pitch) { }
    }

    public interface IUI
    {
        void Subtitle(string speaker, string text, float seconds); void ClearSubtitles();
        void Objective(string id, string text, Vector3? target); void ObjectiveDone(string id); void TaskList(IReadOnlyList<(string id, string text, bool done)> tasks);
        void Chat(string user, string text, Color? color = null); void SetLiveHud(bool on); void SetRecFrame(bool on); void SetViewers(int n);
        Awaitable<int> Choose(string[] options, float timeout, CancellationToken ct); Awaitable Title(string small, string big, float seconds, CancellationToken ct);
        Awaitable Fade(float toAlpha, float seconds, CancellationToken ct, Color? color = null); void Letterbox(bool on); void Prompt(string text, float hold01 = 0f); void Toast(string text, float seconds = 3f);
        bool PhoneOpen { get; } void OpenPhone(PhonePage page); void ClosePhone(); void AddVoicemail(string id); void AddMessage(string from, string lineId); void AddNote(string id); void UnlockAlbum(string id);
        void ShowNote(string noteId); void Hud(bool visible); void Fake(string kind, float seconds); // "ending", used once (c4), and "typing": she writes, and nothing comes. Never fake a crash, a lost save or an OS prompt
        /// <summary>Death screen: the last frame as a clickbait thumbnail. Completes when skipped or finished.</summary>
        Awaitable ShowDeath(DeathInfo info, CancellationToken ct);
        void ShowEnding(string endingId); void ShowMenu(); void ShowPause(bool on); void ContentWarning(Action done);
        // ---- additions, optional for callers
        /// <summary>Something he has to know in the menu, where a toast is not seen: it stays until he has said yes to it.</summary>
        void Tell(string text) => Toast(text, 6f); /** and what happens when he has read it */ void Tell(string text, Action then) { Tell(text); then?.Invoke(); }
        /// <summary>Sound caption ("[porcelain scrape]") with its direction from the player. Shown when captions are on. id = line id.</summary>
        void Caption(string lineId, Vector3? pos, float seconds = 2f) { }
        /// <summary>Full-screen page the player uses; completes with a result when he is done. "channel" (c0.02), "evidence" (ep.01), "write" (the text on the roof), "call" (somebody rings: "answered","declined","missed","nosignal"), "voicemail"; after an ending "credits" and "views".</summary>
        Awaitable<string> Page(string id, PageArgs args, CancellationToken ct) => throw new NotSupportedException();
        /// <summary>A UI page as a live texture for IWorld.SetScreen. "credits": the screen Fake("ending") shows, so the TV in VoltHouse can go on playing it.</summary>
        Texture ScreenTexture(string id) => null; /** Fake("ending"): the player has moved the picture enough to see that it is a screen. */ bool FakeNoticed => false;
        /// <summary>Overlay for a repair minigame: returns an empty area (reference height 1080) between the title and the hint line, or null after Close.</summary>
        UnityEngine.UIElements.VisualElement OpenMinigame(string title, string hint) => null; void CloseMinigame() { }
        /// <summary>Audience vote (streamer mode). Call when the numbers change; a null prompt hides it.</summary>
        void Vote(string prompt, string[] options, int[] counts, float secondsLeft) { } /** a line of the real chat, in the column of the stream. Null as text: the column is empty */ void StreamChat(string name, string text, Color? color = null) { }
        // ---- second wave
        /// <summary>[E] Answer under the last line of the chat, for some seconds (0 = until it is taken away). under: the id of a message in the phone thread, then the prompt stands there once the player has rested on it. Null as id takes it away without a sound. Held for .4 s, and only while nothing else is in focus. Ev.Answered with the id.</summary>
        void AnswerPrompt(string id, float seconds = 20f, string under = null) { } /** id of the prompt that stands now, or null */ string Answering => null;
        /// <summary>The list on his phone, in his own hand: PhonePage.Tasks shows it instead of the task list. It is the only quest log. Null: the normal task list.</summary>
        void PhoneList(IReadOnlyList<ListLine> lines) { }
        /// <summary>What stands where the bars are. Without a signal messages say "Not delivered"; voicemails come in as sound files while there is Wi-Fi.</summary>
        PhoneSignal Signal { get => PhoneSignal.Full; set { } } /** 0..1 how far a voicemail was heard at most; Ev.VoicemailStopped when it ends or is broken off */ float VoicemailHeard(string id) => 0f;
        /// <summary>Autoplay: answers the open Choose or Page.</summary>
        void BotChoose(int index) { }
    }

    /// <summary>One line of the handwritten list. Squeezed: written in later, small, between the lines.</summary>
    public struct ListLine { public string Text; public bool Struck, Squeezed; public ListLine(string text, bool struck = false, bool squeezed = false) { Text = text; Struck = struck; Squeezed = squeezed; } }
    /// <summary>One step of a text that writes itself: these letters appear, or so many are deleted again, then it waits.</summary>
    public struct WriteStep { public string Text; public int Delete; public float Pause; /** the message goes out here */ public bool Send; }
    /// <summary>Input of IUI.Page. "write": the phone with a thread and a cursor; whatever keys the player presses, the letters of Write appear. Evidence: Frame is redrawn by the story while Seek(0..1) follows the player's scrubbing; Item is the number on the label.</summary>
    public class PageArgs {
        /// <summary>"channel": the page reports what the player does, once each time: "refresh:1".."refresh:n", "comment" (landed), "comment_open", "subs" (hovers the subscriber count), "idle_refresh". The story answers with Danny's voice.</summary>
        public Action<string> Event; /** "channel": the page asks before it lets the comment land. The story keeps it 60 s away from Mom's voice. Null = whenever. */ public Func<bool> MayComment; /** "channel": how often he has refreshed it before, when it opens again */ public int Refreshed;
        public Texture Frame; public float Seconds = 60f; public Action<float> Seek; public int Item = 1; /** 0..1 where the height question is asked and the ruler appears, -1 = never */ public float RulerAt = -1f; public Rect RulerArea = new(.42f, .12f, .16f, .7f); public float RulerFeet = 9f;
        /** "write": what his thumbs write. Untouched for WriteAlone seconds it goes on by itself; completes with "sent" */ public IReadOnlyList<WriteStep> Write; public float WriteAlone = 20f; /** "write": line ids above it, "me:" in front of his own, "" for a message that was never answered */ public IReadOnlyList<string> Thread; }
    public struct DeathInfo { public string Cause; public string Room; public Texture2D Frame; /// <summary>Peeky deaths: how long the player looked at him.</summary>
        public float LookedSeconds; public int DeathsHere; /** what stands under the picture; 0: three */ public int Views; }

    /// <summary>The two gaze rules, in one place (beat sheet 0.2 and 0.8).</summary>
    public static class Gaze
    {
        public const float MannequinHalfAngle = 40f, PeekyHalfAngle = 12f, IgnoredSecondsUntilPerform = 20f, StepBackEvery = 2f;
        public static float PeekyDwell(Difficulty d) => d == Difficulty.Viewer ? 1.0f : d == Difficulty.Creator ? 0.6f : 0.4f;
        public static int MaxActiveMannequins(Difficulty d) => d == Difficulty.Viewer ? 2 : d == Difficulty.Creator ? 4 : 6;
        public static int FinalCatches(Difficulty d) => d == Difficulty.Viewer ? 5 : d == Difficulty.Creator ? 3 : 2;
        public static float BatteryDrain(Difficulty d) => d == Difficulty.Viewer ? 0.5f : d == Difficulty.Creator ? 1f : 1.3f;
        public static float PoseDeadZone(Difficulty d, bool stick) => d == Difficulty.Viewer ? (stick ? 0.25f : 10f) : (stick ? 0.15f : 3f);
    }

    public interface IMinigames { Awaitable<MinigameResult> Play(MinigameKind kind, MinigameArgs args, CancellationToken ct); bool Active { get; } void Cancel(); void AutoSolve(); /** 0..1 of the running minigame (shutter height while cranking) */ float Progress => 0f; }
    [Serializable] public class MinigameArgs { public int Level = 1; public string Anchor; public string Code; public bool Interruptible = true; public int Seed; public bool NeedsPartner; /** Crank: where the shutter starts and stops, 0..1 */ public float From; public float To = 1f; /** Crank: door whose dial it winds (IWorld.Shutter). From and To are not used then: the dial knows where it stands, where it ends and whether it slips. */ public string Shutter; }
    public struct MinigameResult { public bool Ok; public int Mistakes; public float Seconds; }

    /// <summary>The things of the night that are held in the hand. Each has a hook in layout.json (items); whatever lies about is on its hook again after a while, and never further from where it is needed than it was.</summary>
    public interface IThings
    {
        Layout.ItemDef Def(string id); /** the object in the world or in the hand, null before it is placed */ GameObject Object(string id);
        /// <summary>In the hand or in the bag.</summary>
        bool Has(string id); /** picked up, or for Setup: he has it already */ void Give(string id); /** used up, or taken from him: it is gone until Place */ void Take(string id);
        /// <summary>Stands there now. Without a place: on its hook.</summary>
        void Place(string id, Vector3? pos = null, float yaw = 0f); /** another anchor is its hook from now on */ void Hook(string id, string anchor); /** where it will be used next, or null */ void Need(string id, string anchor); /** where its hook is now, null without such a thing: "put it back" stands there */ Vector3? HookPos(string id) => Def(id)?.Pos; ThingAt Where(string id) => Has(id) ? ThingAt.With : ThingAt.Hook;
        /// <summary>For the net: what the other player did with it. False: not here, tell him how it is.</summary>
        bool Theirs(string id, ThingAt at, Vector3 pos, float yaw, bool heWins) => true; /** he is gone, and what he had hangs in its place again */ void Alone() { }
    }

    public interface IStory { /** one of the eight deaths (DeathPlan.Of), after the running scene has been stopped. brief: he has seen it before in this run. False: nobody has written it, the enemies play their own */ async Awaitable<bool> Death(string scene, string cause, bool brief, CancellationToken ct) { await Awaitable.NextFrameAsync(ct); return false; }
        string CurrentBeat { get; } string CurrentChapter { get; } void Start(string beatId); void Stop(); void SkipCutscene(); /** somebody had asked for something else in between (a friend in his hands): what the scene wants is said again */ void GoalAgain() { } IReadOnlyList<string> BeatIds { get; } bool InCutscene { get; } }
    public interface INet
    {
        bool Active { get; } bool IsHost { get; } string RoomCode { get; } bool PartnerConnected { get; }
        Awaitable<bool> Host(CancellationToken ct); Awaitable<bool> Join(string codeOrIp, CancellationToken ct); void Leave();
        void Send(string type, string json, bool reliable = true); event Action<string, string> Message; Transform Partner { get; } bool PartnerSees(Vector3 p);
    }
    public interface IModes { bool SpeedrunActive { get; } float SpeedrunTime { get; } void Split(string beatId); bool StreamerActive { get; } void ConnectTwitch(string channel); void Disconnect(); void StartVote(string prompt, string[] options, float seconds, Action<int> result);
        // speedrun
        /// <summary>Beats a speedrun leaves out.</summary>
        bool ShouldSkipBeat(string beatId) => false; int Seed => 0; IReadOnlyList<SplitInfo> Splits => Array.Empty<SplitInfo>(); /** what the next speedrun is after; the menu sets it before NewRun */ SpeedPlan Plan { get => default; set { } }
        /// <summary>The night a new run gets: the same for everybody, one that was typed in, or null for whatever comes.</summary>
        int? SeedOf(GameMode mode) => null;
        /// <summary>One chapter is practised and this beat is no longer part of it.</summary>
        bool EndsBefore(string beat) => false;
        /// <summary>The hand has decided the night: second 30 on the plinth, the hand held, turn 140. The clock stops and the card comes. Returns when he wants to see the ending; whoever runs again or leaves ends the scene. Null: the practised chapter is over, and nothing comes after it.</summary>
        async Awaitable Decided(string ending, CancellationToken ct) => await Awaitable.NextFrameAsync(ct);
        /// <summary>The clock has stopped and he watches the ending: it is told as in any other night.</summary>
        bool Watching => false; /** the card of the run that has just ended, or null */ SpeedCard Card => null; /** the own best time of a table in seconds, 0: none */ float SpeedBest(string goal, Difficulty d, bool any) => 0f;
        // streamer: LiveChat = real chat replaces the invented crowd (user_4471829 stays)
        bool LiveChat => false; string StreamStatus => null; VoteInfo Vote => default; /** two players: what the own chat makes of the time he has to be stared at, 1 = nothing */ float ChatDwell => 1f; /** the channel is not kept anywhere any more */ void ForgetChannel() { } /// <summary>"Killed by 214 people watching." or null.</summary>
        string DeathCredit => null; }
    public struct SplitInfo { public string BeatId; public float Time, Segment, Delta; public bool HasDelta, Best; }
    /// <summary>What a speedrun is after. Goal: an id of SpeedRules, null = "out". Seed: typed in, 0 = none. Chapter: only that chapter, 0 = the whole night.</summary>
    public struct SpeedPlan
    {
        public string Goal; public bool Any; public int Seed, Chapter;
        /// <summary>What can be chosen, and every table there is: the three endings behind the front doors fill in by themselves.</summary>
        public static readonly string[] Goals = { "out", "number_eight", "his_hand", "everything" }, Tables = { "out", "red_light", "morning", "viral", "number_eight", "his_hand", "everything" };
    }
    /// <summary>The result of a speedrun, as the card shows it.</summary>
    public sealed class SpeedCard
    {
        public struct Row { public int Chapter; public float Seconds, Delta; public bool HasDelta, Gold; public char Rank; }
        public string Goal, Ending, Build; public Difficulty Difficulty; public bool Any, Counts, Best, Typed; public int Seed, Deaths, Chapter; public float Time, Real, Delta; public bool HasDelta; public List<Row> Rows = new(); /** tables this run stands in */ public List<string> Tables = new();
    }
    public struct VoteInfo { public bool Open; public string Prompt; public string[] Options; public int[] Counts; public float SecondsLeft; }
    public interface ISettings { float Get(string key, float fallback); void Set(string key, float v); bool On(string key, bool fallback = false); event Action<string> Changed; void Save(); void ApplyAll(); }

    /// <summary>What the bot must do next. kind: goto, interact, hold (keep a gripped place), choose, minigame, film, phone, answer, write, wait, pose, hide, look_away, lead</summary>
    public struct BotGoal { public string Kind; public string Id; public Vector3 Target; public float Radius; /** the thing with this id travels while he works on it: he goes along */ public bool Travels; /** the scene itself works the key: to let go for a moment would be an answer */ public bool Keeps; }

    /// <summary>Mark a MonoBehaviour that Bootstrap must create before anything runs; it registers itself in G during Awake.</summary>
    [AttributeUsage(AttributeTargets.Class)] public sealed class ServiceProviderAttribute : Attribute { public int Order; public ServiceProviderAttribute(int order = 0) { Order = order; } }
}
