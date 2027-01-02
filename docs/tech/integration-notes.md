# Integration notes

State of the eight code areas after they were put together. Section 0 says what the real Editor has shown and what has only been read, compiled and tested as plain logic. Section 4 is how to run it, section 5 what can still go wrong.

## 0. Findings from the real Editor (26 December)

First runs in Unity 6000.7.1f1: every assembly compiles; `ProjectSetup.Run` ends with PROJECT SETUP OK; 2,469 assets in the catalog; EditMode tests pass with art and sound in place. To fix or to know:
- **Name clash:** the room model `Env/generator.fbx` and the prop `Props/Models/generator.fbx` share one id, the first one wins, so the machine would appear as a whole room. SOLVED: a room model is listed as `room:<id>` and comes after the things (`CatalogBuilder`, `WorldBuilder.RoomModel`); in the catalogs of both Unity copies `generator` is the machine and `room:generator` the room. Test: `CatalogTests.NoThingHidesARoom`.
- A MonoBehaviour must not have its own method named like a Unity message with parameters (`Start(...)`, `Reset(...)`): the Editor refuses the script message. Fixed in the sound code; keep it in mind.
- **PlayMode, first run (26 December):** five tests, one passed (going home is an ending), one real stall, three stopped by a limit in real time that is too short for a machine without a graphics card (limits raised in `AutoplayTests`, `BootTests`).
  The stall in **c0.03_go_live**: `StoryContext.Desk` took the place where the pointer first shows up as a choice, picked the phone and the bot opened and closed it for ever. The first position is only remembered now.
  The stall in **c1.01_intro_takes** (`-speed 4` without a graphics card): orders of the bot ran out after half a second of game time, and one frame was longer than that, so every key was let go before anybody read it. An order now lasts until it has been read (`BotOrder`), and one frame moves the game by a limited step (`FrameStep.Most`). A very slow machine plays slower than `-speed` says.
- **PlayMode, second run (27 December):** chapters 0 and 1 play themselves from c0.01 to the start of c2.01 in the Editor, in today's mall and in the larger one. The two repairs above are confirmed. What was found on the way:
  - *The end of a frame never comes in the Editor's batch mode.* `GameState.StartBeat` waited for it: black picture, `Busy` for ever, nobody may move (the later stalls in c0.03 and at the popcorn of c1.09). It waits for frames now. Never wait for `EndOfFrameAsync` or `WaitForEndOfFrame` in anything the game needs to go on.
  - *Places of a player who is gone.* Hiding places, ladders and hooks of `PlayerController` stayed in `Interactables.All` after it was destroyed. What it offers goes through `Offer`, and leaves with it (`WithdrawSpots`). Toggled keys (run, crouch, breath as a switch) are let go after a death and in the menu (`GameInput.ClearToggles`). `RestartTests` starts, quits to the menu and continues twice and compares an inventory: events, interactables, cameras, ears, services.
  - *Hand and furniture.* The hand reaches a thing only when no wall stands between (`PlayerController.Between`). The invisible sight box of a prop was as high as its whole picture, sign included: over the information desk nobody could see or reach. It is as high as the measured boxes now (`WorldBuilder.Prop`). And furniture that holds the thing itself does not block it (`IInteractable.Owns`): the handlebar of the scooter, the microphone on the desk.
  - *The way out by day.* In a mall with steps `StoryContext.Doors` did nothing at all, so the front door was a door like any other in the daytime scenes: [E] opened it and he could walk into the street, past the scene that waits there. By day it is locked there too and belongs to the story (`AutoplayTests.TheWayOutIsNoOrdinaryDoorByDay`). All other doors follow layout.json; the staff doors of the larger mall are therefore shut but open to whoever tries them, by day as well. If that is not wanted, they belong into "closed" of the daytime steps.
  - *The bot opens doors* that stand in its way (`BotRules.OnTheWay`). In the larger mall the shortest way leads through the fire stairs, whose doors are shut but not locked by day. The world keeps the curtains and leaves of the hiding places in the same list, under the id of the place: [E] there does not open a way, it puts him behind it. The bot leaves them alone, and it comes out of a hiding place when the story wants something elsewhere (`BotRules.LeavesHiding`). Before that it crept behind a curtain on its way out of the fitting room and stayed there (two of four runs of c1.21).
  - *A word needs no free line of sight.* `StoryContext.Verb` ("Tell her", clap, whisper, hang up) puts its point where he looks, in third person two and a half metres before the camera. In a cabin that is behind the partition, and the prompt did not come. `StorySpot.Anywhere`: no wall stands between him and something he can say or do wherever he is.
  - *Mirrors and screens without a graphics card.* Drawing a camera picture builds the whole render pipeline, and its ambient occlusion has no kernels there: exception in c1.21 since the mirrors of the shop are drawn. `Cctv` does not draw at all with `-nographics`.
  - *Key names without a screen:* asking the Input System for them ends the Editor in a crash under `-nographics`; `GameInput.Text` uses the plain names there.
- **The built game (Linux, 27 December)** plays from c0.01 to the start of c2.01 as well (`-batchmode -nographics`, t=1143.8, no error, no death). A build needs about 2.5 GB of disk for itself, half a gigabyte for Burst and about 5 GB of memory while Burst works; with a full disk it ends with "Burst compiler failed". Without a graphics card one picture of 1280x720 takes 10 to 20 seconds.
- **Seen on pictures of that build, not repaired:** (the escalator over the glass floor and its sign are repaired in the larger mall since; the small one keeps them.) In the photo booth the curtain is a fixed part of the model: Danny is taken out of the picture and the booth looks empty and half open. White camera text is hard to read on the bright floor by day.
- **Leaving, coming back and the gamepad (27 December, evening).** Found by trying to break the repairs above; each has a test in `LeavingTests`:
  - *One press, two deeds.* The key that puts a note or the pause menu away was a new press in the room one frame later ([E] or A took the note again, a toggled key went over). A press made while the keys are suspended is used up until it is let go (`GameInput`, `ButtonLatch.Tick(kept)`), and `GameInput.Spend` is for the interface when it has used a press itself.
  - *The phone with the gamepad.* Up on the d-pad opens the phone, and closed it again as well, so nobody could go up a line. In the open phone the d-pad only moves; B puts it away and he does not crouch for it.
  - *Voices of the home videos* went on after the phone was gone, after a death and in the menu (`UIService.EndVideo`).
  - *Another window in front while the picture was black* (loading, a death): the game went on behind it. It rests as soon as he could play (`GameState.InFront`, `Rest`).
  - *The silence of somebody who stands still for long* stayed when a new scene began the count again (`StoryState`).
  - Frame rates: `OnDemandTests.AtSoManyPictures` plays c0.01 to c2.01 with `-speed 1` at exactly 20, 60 and 144 pictures in a second (`Time.captureDeltaTime`).
- **`OUT OF REACH <id>`** in the log of the bot: a prompt is offered that nobody can get to from anywhere. No stall, because the bot only uses what the story asks for, but a player wants everything. None in chapters 0 and 1 now.
- **Shader diet** (`Editor/ShaderDiet.cs`): leaves the versions of the post effects out of a build that the game cannot switch on. The curve (AgX) is worked into the table of colours of each frame as long as every pipeline asset grades in high range; only then are the curves of the picture shaders left out too. `ShaderDietTests` reads the sources and complains when somebody starts to use one that is left out.

### Requests between the areas of the second wave

| # | settled as | not seen yet |
|---|---|---|
| 1 | `IThings.HookPos(id)` | |
| 2 | `IAudio.WorldMute` keeps one request per caller, the quietest wins | |
| 3 | lamps, section cameras and displays follow `G.Run.Panels` and its events | |
| 4 | `StorySpot.NeedsHands`: no prompt while both hands are full; the engine takes the can as it is | |
| 5 | `Net/CoopService.Night.cs`: panels, things, switches, sections, dial, engine and night flags. Protocol 4. `ThingAt.Other` = the partner has it | never run on two machines. A place that was moved is not sent. A burning timer switch pressed again is not sent |
| 6 | `HidePlaces.Move/MovedBy/At`, `World/HideThings.cs`, `IHazards.WindToy`; dust goes with `plinth_dusted` | in the engine |
| 7 | places are tested for a clear view from their opening | in the engine |
| 8 | `PlayerController.Uses.cs`: map, chalk (`ChalkMarks`), walkie, doll, toy | in the engine |
| 9 | twins are read from the layout (`Layout.Twins`), worked out where the file has none (`HideTwins.For`) | |
| 10 | front shutter: one time round = one turn of the dial. 10/13/16 strokes are only for shop grilles | |
| 11 | every name the code calls has a recording since 27 December; stand-ins are gone from `Audio/SoundTable.cs`. A bare name finds its numbered takes (`name_1`, `name_2` ...) in every scene | measured, not listened to |
| 12 | habits are noted by the player code, enemies, tasks and side rooms (`c.Extras`, `c.SideRoom`, `c.Probe`, `NightPanels.Early`) | PROBE for the browser tabs of c0.02 is not noted |
| 13 | `IPlayer.LowerLight(seconds)` | |
| 14 | `GameInput.HeldRaw`; [E] belongs to an open question first | |
| 15 | supper is `c1.07b_supper` and goes back to the checkpoint | in the engine, goes on to c1.07 and c1.08 |
| 16 | `tools/story/export_nights.py` + `CompareNightsTests`; without `OW_NIGHTS=<file>` the test writes 300 nights itself | 600 nights, no difference |
| 17 | speedrun and streamer mode stand as in `16-two-player-and-modes.md`, 3 and 4. Start, cuts and ranks: `Modes/Logic/Speedrun.cs`; page, card and rules: `UI/Views/SpeedViews.cs`, `UI/Service/UIService.Speed.cs`; times under `sr2_*`. The ways of each chapter on `layout_next.json` at 3.5 m/s are 182, 220, 118, 255 and 108 s, so the ranks of 16 stand. `NightStills` takes pictures of the night through `IWorld.TakePicture`; `NightAlbum` (flag `stills`, folder `night` beside the save) gives them to the wall of c4.02, to "Continue" and to the list of chapters. Pictures the player saves lie in `pictures` beside the save | read and tested without the engine; ranks are to be set again after twenty real runs |
| 18 | in `Contracts`, `Ev` and `Editor/ImportRules.cs`; room models have an id space of their own | |
| 19 | `IDoor.Passable/Headroom`, `IWorld.TryWalk`: a hunter bends under a grille, lifts one he can get his hand under, takes another way round a ladder | in the engine |
| 20 | no night beat passes a `DoorPlan`; `ChapterTests` watches it | |
| 21 | confirmed as built | |

### Found while following the night through the code
- **Engine switched off, never to run again.** The panel book said "off", the engine job said "done". `EngineJob.Stop` puts it back to pressure and starter, the fuel stays.
- **A thing behind a door that has been locked since** now goes back to its hook after 90 s, even when it lies near its place (`NightThings.CutOff`).
- **A mall without steps:** work calls warn once and return instead of waiting for ever (`NightWork.Working`).
- **State in a new run:** hands, moved places, chalk and dust are emptied (`GameState.EmptyHands`, `HidePlaces.Clear`).
- **Unfair:** nobody is caught through a wall; a place nobody can walk to is given up after 4 s; nobody can kill him in the beats of "no_kill" (`DeathPlan.Learns`).
- **Hiding places with their open side to a wall** (photo booth, alcoves) are turned by the code (`Layout.Alcoves`). Better corrected in the data.

### Chapters 2 to 5, endings and deaths put together (27 December)
Read, compiled and tested as plain logic; none of it has been played in the engine yet. What was wrong between the parts, so that nobody builds it again:
- **Light that nobody asked for.** The story lamps of `lighting.json` were built but no beat lit them, and every actor wore the light of the first room of the plan. Beats light their lamps now, and whoever moves says in which room he is (`Core/RoomLight.cs`; the bedroom and the street have numbers of their own). This was the green of Danny's hands.
- **Empty hands** hang below the picture. They come up only for something they do.
- **Mirrors and the cameras of the house** saw a man without head and arms while the player looks out of his eyes. He has a second skin on layer 17 (`OtherEyes`) that only they see. Every prop with a part named `mirror` is a real mirror; one is drawn at a time, the nearest in sight within 12 m.
- **One bag.** The model of Danny has a backpack. It is on his back only when it stands nowhere else.
- **A run after a run:** thrown and pinned things, the closet clock, film spots, overrides of lamps and the picture of the wall are emptied at `Ev.RunStarted` or when their beat ends.
- **Endings** are decided once (`StoryRunner.Decide`, at the end of c5.05, c5.06 and c5.07). An ending without a scene falls back to the last one of the list and says so in the log.
- **`c4.90`** (the small room behind the screen) leads back to c5.21, not to the next beat of the list.

### The whole night played through (28 December, larger mall, without graphics)
From c0.01 to the menu with each plan: morning, red light, number eight, viral, take his hand, and the speedrun (seed 140). Each of the eight deaths once, with the restart after it. What stood in the way, so that nobody builds it again:
- **The rear door of the cinema (c4.06) stayed locked in every night played through.** A beat unlocks its doors only when he looks away. A scene that opened such a door before that threw the unlocking away, and it rattled for the rest of the night: nobody got through the full cinema, and Bellamy's Home (c4.21) was lost. What the plan has unlocked now counts as unlocked for the scene at once (`WorldDoor.Told`, `DoorWant.StillLocked`). From a checkpoint the plan is applied at once, so **a test from the checkpoint never shows this kind of fault.**
- **The stairs of Bellamy's Home** were taken for furniture and had no walkable surface; nobody but the player could use them (`Solids.IsStep`).
- **A follower stood still in a narrow doorway for as long as he was watched** and could lock the player in. In a door less than 1.7 m wide a follower goes on until he is past it (`Spacing.Narrow`).
- **The first film of the night (the doll, c2.04) could be filmed by nobody:** its point lies inside the shelf. `FilmSpots.Shows` lets the thing it sits on not count.
- **Speedrun, c3.05:** the short chapel waited without a word until he left, and the scene on the glass was over before it began. It hands over inside now, like the long one.
- **Static fields of a class in several files** are set in no fixed order between the files. `CoopNight2` and `CoopNight3` built theirs from places that were still empty: no game started any more, not even alone. Such values are made when they are first asked for.
- **Without a graphics card** a render texture cannot be made: `PhoneFeed`, `BreathFog`, `Kit.Grab` and the end of the viral ending ask first.
- **Fuses.** Without the card from the arcade panel the televisions of c3.03, c3.04 and the desk of c3.10 stay dark for 90, 150 and 80 s, then the picture comes by itself. With it there is no waiting. The tester takes it along now.

### The whole night with people who play badly (28 December, second look)
Played again with other seeds and with habits that are really played (`-habit`, section 4). `-habits` only sets the numbers of his mind; it never made anybody run, hide or look away.
- **Both malls were one mall.** `layout_next.json` is the layout.json of the game. The other mall is `tools/world/layout_v1.json`; `OW_LAYOUT_NEXT` and `OW_LAYOUT` have to name that file, or every rule is asked twice about the same building.
- **c2.23 was over before it began.** It ended when he was away from the gallery, and who comes out of the arcade through the playhouse is away from it from the start: 0.1 s in every night. It waits now until he has been there (at most 45 s).
- **Chapter 1 gave back more than six minutes of play.** Between c1.01 and c1.07 there was no place to go on from. c1.21, c1.03 to c1.06 and c1.11 save now (`Beats.Checkpoints`, beat sheet).
- **A door the plan wants locked and a scene only closes** stayed unlocked for good. It is remembered and locked once it is shut and nobody looks (`WorldDoor.Told`, `DoorWant.LocksOnceShut`).
- **In the tapes he could only clap.** What can be done anywhere (`StorySpot.Anywhere`) is always nearest to the eye, so "tap his shoulder" and "ask her" of c3.04 never got their prompt. Clapping gives way now (`Yields`) to what he looks at.
- **The dry flower of c3.10** lay behind the painted wall and could be laid down only in a jump (`Ch3.WindowSill`, also used by the last ending).
- **c4.21 is seven seconds long for whoever walks straight through.** He comes up the stairs now when the player arrives. It is still short for somebody who does not look round.
- **A body that is taken away in the middle of a death scene** no longer ends the scene with an error (`Limb.Ok`).
- **Every hiding place has a way in** (`HidingTests`, both malls): he stands before it, looks, presses, is in it and comes out again. Until then only the story had put him into most of them, and it asks no wall.
- **Off the roof in c4.09:** the ladder over the exit corridor leads down into a corridor whose door is locked. The way back is the same ladder; the story on the roof waits. `WrongLadder` tells him so (dark, the sky in the hatch, a knock, a line of help). Its door is locked only for whoever came down the ladder; whoever comes from the shops walks through.
- **Whoever left his seat on the roof went on creeping through the whole building** (`ForceCrouch` stayed on), and a creeping hand opens a door only a crack: in front of every door the night was over. He stands up now as soon as he is 2.4 m away (`Ch4b.GetsUp`). Every scene that forces him down must let him up when he walks off. A creeping hand on a door that is ajar opens it when he pushes forward.
- The tester stood still on long ways because its patience (40 s) also counted while it walked. It counts only while it does not get on (`AutoplayBot.Gets`).
- **Two Editors, one save.** Every test run writes to the same folder `bot` of the user, whichever copy of the project it is, and `-wipe` empties it. A test that starts in one copy takes the save from the night that is played in the other: "nothing to continue". Give each its own with `-profile <name>`.
- **c3.03 and c3.04 with a dark television:** whoever leaves the room stops the ninety seconds; they go on when he is back, or he goes on without the tape. The tester did not know where to go in the meantime (`Socket` tells it now).
- **c4.25, the lift:** the goal of the scene stayed on the floor where it began, even when he had gone upstairs since. It follows him now (`Ch4b.Above`, `Climb`).
- **`IWorld.TryPath` finds no way over very long distances** (from the hall to the passage to Level P), although each half of it is found. It looks a second time from where the first search ended, so the roof is found from the shops again. Farther than that, do not take its "no" for "locked in".
- **The inside of a hiding place is painted by time, not by frames** (`InsideView.Paint`): with long frames the leaf stood before his eyes for up to three seconds. `NoLeafStandsBehindTheGap` fails when that comes back on a slow machine.
- The pressure valve of c3.07: the first figure only stands behind him, the next one is lethal (`engine_taught`). Glimpses: `first` came in 8 of 10 runs, the one of `glass` at the washrooms in 9 of 11 (1 January). Still true: repairs and the inputs of the endings are solved by the bot itself and say nothing about hands.

### Voices that are crackle (27 December)
Decision 19. Files: `tools/voices/` (its README says how), same names and folder as before, `durations.json` with the same mouth envelope.
- **Live layer** (`Audio/VoiceCrackle.cs`): one filter beside every mouth breaks the voice further with Peeky's nearness, a hunt or sanity below 65. It costs nothing while calm and makes no sound without a voice. Off while a scene is played fast.
- **Captions** are on from the start, sound captions too; the first page says why and offers sound captions and "Give me longer to read" (the switch for captions themselves is only in the settings: without them nobody can follow). A caption stands as long as its words need (`Line.Reading`, about three a second), three rows, the rest waits; a line that is cut off can still be read. Do not pass shorter times to get rid of one: `IUI.ClearSubtitles` lets it be read, only a new scene wipes it.
- **Slow readers:** `Cfg.SubtitleTime` (Settings, "Caption time", 1 to 2 times) stretches captions, chat, notices and lines without a recording (`Reader.Time`). `StoryContext.Say` waits before the next sentence while more than 1.5 s of words are unread (`Reader.Behind`), at most 6 s, never in a hunt and never for two players. `SayOver` and lines with `cut` do not wait.
- Two lines at the same moment are counted one after the other: the lower one stays until both can have been read. A line that began while three others stood there comes after a cut (`Release`) as well. When four sound captions are full, the one that is nearly over goes.
- Existing players keep their own setting for sound captions; only the default changed.
- Walkie-talkie and the doll that repeats what he whispers have captions now: where the yellow one is was only heard before.
- **To do in the Editor:** import the new clips, EditMode tests of Audio, UI, Story and Core, look at the first page on a phone (one more paragraph and one more switch), and listen. Nobody has heard any of it.

### Glimpses
`Story/Night/Glimpses.cs`, `GlimpsesShow.cs`, rules in `docs/tasarim/18-glimpses.md`. They run beside the scenes from the story runner. In the engine watch one thing: a scene that calls Peeky while he stands at a door frame must have him in the same frame, without a jump in the picture.

### Deaths
`layout.json`, "deaths", names the room of each of the eight; `DeathPlan.Of` picks one, `StoryRunner.Death` plays it, `GameState.Die` counts it (`told_death_<n>`, kept). All eight are written (`Story/Deaths/Death1.cs` to `Death8.cs`; hands, thread and blood in `DeathHands.cs`, `Blood.cs`, `Stains.cs`). `KillCam` shows the hug or the grab only when a scene throws. The small mall has no table of deaths: there it is always number 1. Number 8 belongs to the last run "wherever it ends": its entry needs `"anywhere": true`, otherwise the room or number 1 wins there.

How chapters, endings and deaths are written: `story-authoring.md`.

- `docs/tasarim/00-decisions.md` settles what the design documents left open.

## 1. Boot order

1. `SubsystemRegistration`: every static with state resets itself (domain reload may be off).
2. `Bootstrap.Auto` (`BeforeSceneLoad`; tests set `Bootstrap.Manual`): `G.Layout` and `G.Lines` are loaded, then every `[ServiceProvider(order)]` is made as a child of the `DontDestroyOnLoad` object "OneWatching" and registers itself in `G` during `Awake`. One broken service is logged and skipped.

| order | service | order | service |
|---|---|---|---|
| -1000 | GameState | 0 | everything without a number |
| -1000 | ScreenShape | 20 | MinigameHub |
| -900 | SettingsService | 40 | CoopService |
| -890 | MachineService | | |
| -400 | UIService | 50 | ModesService |
| -200 | WorldService | 58 | NightThings |
| -100 | PlayerController | 59 | NightWork |
| -50 | EnemyService | 60 | StoryRunner |
| -20 | AudioDirector | 1000 | AutoplayBot |

3. `Bootstrap.Start` waits one frame, then `GameState.Boot()`: content warning and menu, or straight into a run with `-autoplay`, `-checkpoint` or `-mode`.
4. A run: `GameState.Begin` (one step at a time) → fade out → scene `Mall` → `Ev.RunStarted` (every service resets here) → `IStory.Start(beat)` → the beat's `Setup` → fade in → `Run`.

Frame order (`DefaultExecutionOrder`): GameState -1000, default 0, EnemyService 100, UIService 200, WorldService 500, AudioDirector 600, MinigameHub 700, AutoplayBot 900.

Rules that are easy to break:
- `Ev.RunStarted` comes **after** the scene is loaded and **before** the first beat. Do not start story things there.
- Death belongs to `GameState`. The only trigger is `IPlayer.Die`. `GameState` hears `Ev.PlayerDied` before everybody else: whatever it starts must let that frame pass first.
- `G.Run.Panels`, `G.Run.Hides` and `NightWork.Now.Sections` are new objects after every load. Never keep one.
- Time runs at `min(8, base * IGame.FastForward)`. Set `FastForward`, never `Time.timeScale`.
- `StoryContext.Freeze(reason, play: true)` when the player still plays while the story holds the body (scooter). Without `play` the part counts as a cutscene and [Skip] works.
- Holding [Skip]: a part that can be left out is jumped after 0.7 s; a part that cannot runs forward at 3x, then 8x.

## 2. Asset ids

`AssetCatalog.Get<T>(id)`: id = file name without extension, any case, unique per type under `Assets/Art` and `Assets/Audio`. `.md` files and `Licenses/` are left out. After adding files: menu *OneWatching/Rebuild Asset Catalog* (part of *Set Up Project*). Everything missing is reported once and replaced by something simple.

**Music** (`Audio/Music`, tempo and bars from `music.json`): a file called like the `MusicState` (`Menu`, `MallDay`), or layers `<State>_<layer>`:

| layer | plays |
|---|---|
| `1…`, `2…`, `3…` (`Chase_2_rhythm`, `Stalked_3`) | always / from a third / from two thirds of the tension |
| `bed`, `base`, `pad`, `loop`, any unknown role in the list | always |
| `low`, `pulse`, `drums`, `perc` | from about a quarter to a third |
| `strings`, `high`, `tension`, `danger` | from half |
| `calm`, `melody`, `theme` | only while it is calm |
| `applause` | always, quietly |
| `jingle` | once; the other layers start on its last bar |
| `fourth`, `resolve` | only while the fourth note is not withheld |

Other words after the underscore are not layers (`Mom_vm1_03` is a voice line). A test compares the folder with the enum. Tension is `IEnemies.Threat` or `MusicParam("tension")`.
`MusicParam` names: `tension detune muffle drag wow thin pa gain beat house glass_gone`. `beat 1` draws the music in, drops it and keeps it bigger until `beat 0`. `house 0` silences what the building says by itself: use it in beats that want silence.

**Sounds** (`Audio/SFX`): `<name>` or numbered takes `<name>_1`, `<name>_2` (never the same twice in a row). Lookup: recording → neighbour in `SoundTable.Alias` → synthesised stand-in → one warning. Numbers with a meaning, asked for by number: `keypad_key_1…9`, `_10` = 0; `peeky_breath_1…6`, odd in, even out. Doors: `door_{open,close,peek,slam,latch,locked}_{wood,glass,lift,exit,metal}`.
**Ambience**: `amb_<room style>`, `amb_air`, `amb_air_basement`, `amb_tone`, `amb_hum`, `amb_outside`, `amb_wardrobe`, `amb_mall_day`, `amb_crowd`.
**Things that sound where they stand** (`AudioDirector.House.cs`, by prop type in `layout.json`): `vending_machine` and `soda_machine` → `vending_loop`, `clock_wall` → `clock_loop`, `popcorn_machine` → `popcorn_loop`, `tv_wall` → `tv_wall_loop`, `panel_electric` → `elec_hum_loop`, `ceiling_sprinkler_leak` → `drip`, anchor `arcade_center` → `arcade_attract_loop`. They stop with the power of their spot, so they fall silent one after another when the rows go out.
**Voice**: `Audio/VO/<line id>.ogg`. Without a file the line is shown for its reading time.

**Characters** (`Art/Chars`): `Peeky`, `Mannequin_{F,M}_{A,B}`, `Mannequin_Child`, `Contestant_1…8`, `DamagedMannequin`, `LittleEcho`, `Danny`, `Danny_FP`, `Crowd_A…F`, `Kid_a`, `Kid_b`, `Guard`, `Officer`, `Detective`, `Doctor`, `Nell`, `Ricky`, `Zoe`. Materials come from the json next to the FBX: `materials: { name: { BC, N, MOS, cutout, double_sided } }`. Shared clips by clip name. Anything not there is built from simple shapes.
**World** (`Art/Env`): room models by room id, lightmaps `<room>_main`, `<room>_emer`, doors `door_leaf_<kind>`, `bedroom` with children `bedroom_*`, props by prop type (`Art/Props/Models`), texts `materials`, `catalog`, `manifest`.
**Interface** (`Art/UI`): `ow_theme`, `ow_panel`, the menu (`menu_window`, `menu_board`, `menu_lamp_<1..8>`, `menu_head_<n>_<lamp>`, `menu_sit_<0..8>`, `menu_eight_{hand0,hand1,hand2,back,front}_{0,7,8}`, `menu_way_<0..3>`, `menu_haze_<0..2>`: finished pictures that lie over each other, rectangles in `MainMenu`; made again with `tools/blender/ui/menu_set.py` and `menu_pack.py`), `ending_<n>_{off,on}`, fonts `Anton-Regular`, `Corben-Bold`, `Onest-Regular`, `ReenieBeanie`.

**The first minutes.** `ShowMenu` starts the menu's music (`MenuMorning` after endings 6 and 7) and starting a night fades it out. The board shows `menu_plan` (made by `tools/blender/ui/menu_plan.py`, which also lights the head strip of `menu_board` again whenever `menu_pack.py` has written it anew) until there is a photo of a night; the unlabelled pin is `MainMenu.Other(visits)`. In c0.02 the comment still keeps its 60 s from Mom's voice: after the third refresh the page closes, the room can be used, and the page opens again with `PageArgs.Refreshed = 3`.
**Shaders**: `OneWatching{Actor,Fur,Porcelain,Lens,Crowd,World,Glass,Dust,Shaft,Screen,Terrazzo}`.

### Props, third wave (27 December, evening)

The catalog has 643 types; every type a scene, a job of the night or `layout_next.json` names is in it. Sizes, parts and pivots are in `catalog.json`, hints under `extra`. This replaces what section 5 says about the roll of gauze, the car, the truck and `mirror_stand`.

**Hung on a bone** (offset 0, rotation of the bone; origin = wrist, prop +z = thumb side, +y = along the fingers, palm of the right hand at +x)
- `jack_handle` right hand: grip in the fist, 40 cm of iron on the thumb side. `door_handle_torn` left hand: held by one end, 70 cm of brass hang out; on the floor `Euler(90, any, 0)`, 3 cm up. `tape_roll`: a bracelet round hand or forearm, hole 7.7 cm. `bolt_cutter`: origin on the ground, both grips .57 m behind the edge; `arm_l`/`arm_r` turn about y at the bolt.
- `coat_mom` on UpperChest, rotation of the body: made for hanging arms; with both arms raised to the front the elbows come through.

**His room** (axes and origin of the set). `BedroomSet.Pieces` places them, so every scene of the set has them: c0.02, c0.03, c1.07b, the false home of c4.08 and the closet of *The Red Light*. `Bedroom.Closet(degrees)` turns the leaf: 7 when nobody has touched it (`Bedroom.Enter`), 2.5 after his foot (`Ch0.Pack.cs`, `Foot`, act `foot_push`), 0 only in the false home. The laundry basket of the room model stood where the closet stands: `BedroomSet.Basket` moves it beside the shelf, and `env/zones/sets.py` builds it there from the next bake on

| type | p | yaw | |
|---|---|---|---|
| `bedroom_closet` | 1.86, 0, 3.135 | 7 | the leaf alone; origin = hinge, 0 = shut, plus = into the room |
| `bedroom_closet_frame` | 1.86, 0, 3.135 | 0 | casing, rail, black suit; hidden with the leaf and the hanger while the camera stands inside (*The Red Light*, `Closet`) |
| `bedroom_hanger` | 1.988, 1.735, 2.965 | 64 | origin on the rail, swings about z |
| `bedroom_boxes` | 1.72, .72, 3.40 | 0 | nine boxes, one object, origin = the writing one reads. In *The Red Light* `Kit.Cut` leaves four of them, a second copy stands across the room with three, two are `box_open` |
| `bedroom_shoebox` | 1.84, 1.912, 2.07 | -98 | on top of the shelf (it is too long for the gap on any board); writing to the front (+z) and on the lid |
| `bedroom_cards` | 1.80, .471, 2.14 | -90 | second board, beside the books; they lie flat, 19 cm deep |

**Cars** (origin on the ground in the middle, front +z; lamps and beacon are dead glass until their part gets the `emi_*` material named in `extra.off_until_on`)
- `truck` 5.5 m, mirrors 2.4 m wide, 1.92 m high. `door_l` yaw +60, `tailgate` x -90, `wheel_fl/fr/rl/rr` about x (155 degrees per metre), `beacon` about y, `wiper_l/r` +80 about `extra.wiper_axis`. Head lamps at x ±.72, y .82, z 2.66.
- `car_mom` 3.9 m, 1.6 m (mirrors 1.87), 1.41 m high. `door_l` yaw +62, `boot` x +78, wipers +95. Its wheels do not turn: it stands. Head lamps at x ±.50, y .61, z 1.93; `car_l`/`car_r` and `car_far_l`/`car_far_r` of the light plan stand where these are.
- `Story/Chapters/Cars.cs`: `RoadCar` drives a car, opens its parts, seats people and keeps lenses and lamps of the plan together; `CarLenses` is the glass alone (the wagon of level P). Used in c1.08, c4.24, *The Red Light* (truck), *Morning*, *Viral*, *Number 8* (car_mom). The truck has no right door part: Danny gets in on the far side.

**Faces and acts** (`c.Anim(name)` for Danny, `IPerson.Expression(name)` for everybody else)
- `pain_on` (2.4 s), `cry_on` (12 s) and `face_off` move only the face: they go over any act or recorded movement and end by themselves. `Expression("pain")`, `"cry"` and `"tears"` (weeping and laughing at once) use the shapes `pain` and `cry`; a model without them looks sad.
- `pose_finger_guns`, `pose_shocked` and `pose_stand` are drawn acts marked `StandIn`: a recorded movement with the same name takes their place without a change in the code.

**Others**: `mirror_stand` has its part `mirror` (flat, upright, .53 x 1.62). `missing_sheet` and `pen`, `gauze`, `wire_coil` lie flat; the sheet has its origin in its centre and four strips of tape as part `tape`. `desk_phone`: `handset`, `emi_led`. `kettle`: `lid`. `glasses`: `temple_l/r`. Where they are: `bolt_cutter` in Gary's hands (`Endings.RedLight.cs`, `Cutter`), `tape_roll` on Zoe's wrist and `missing_sheet` in *Number 8*, `desk_phone`, `kettle`, `glasses`, `pen` on Gary's desk and `umbrella`, `glove` on the shelf of lost things (`Ch4a.Security.cs`), `gauze` in c2.22 and on his lap in c4.09.

Nine plain colours of the second wave (`mat_w2h_dark`, `rubber`, `offblack`, `offwhite`, `white`, `enamel`, `hood`, `firebox`, `garment2`) are cells of the palette now and share the `mat_pal_*` materials; `mat_mirror` became `mat_w2h_mirror`. After `make_prints.py palette` run `w3_merge.py`, or these cells turn grey.

### Things for the night for two (28 December)

Nothing here is used by the solo night. None of it has been imported by the Editor yet, so the `.meta` files are still to come.

- **Props:** 48 new types, built by `tools/blender/props/w4_duo.py`; `cable_drum` of the plan is `drum_winch`, the yellow rag is `rag_yellow`, the hand with stitches is `mannequin_hand_sewn` (right hand; left = scale x -1).
- **Moves of people:** `Chars/Humans/Anims/Human_Anims_Duo_Danny` and `_Zoe`, 21 each. Clip names are unique in the whole project, so Zoe's end in `_zoe`: give her body `<clip>_zoe`. Hide his backpack in every clip that lies down. `hand_led` walks .80 m behind `hand_lead`.
- **Peeky:** `Peeky_Anims_Duo`, 19 clips. `PeekyActor` is posed by code and plays none of them yet.
- **Stand-ins:** `StandIn_Danny`, `StandIn_Zoe`. The name must not begin with "mannequin", or `Bodies.Mannequin` puts them into the shop windows of the solo night. Nine poses for them at the end of `BodyPose.cs`.
- **Hands in first person:** `Danny_FP` and the new `Zoe_FP` (same bones, same origin). States are textures next to the clean ones: `T_<who>_FP_Hands_<state>_BC/_N/_MOS`, state = `cut`, `plaster`, `plaster_dirty`, `gloves`, `gloves_spot`. The cut is in the right palm.
- **The same marks on the bodies:** `T_<who>_Head_<marks>_BC`, marks = the five states, `gloves_stitch`, `gloves_spot_stitch`; only the colour changes. The band is the prop `band_collab`.
- **Pictures of the booth:** `UI/photo_duo_1` to `_8`.
- **Sounds:** `tools/audio/sfx/m_duo.py`, 75 names, listed in the README of the sounds.

## 3. Without the Editor

```bash
cd /home/user/oyun
export TYPECHECK_OUT=/tmp/ow-typecheck
tools/dev/typecheck.sh Core World Player Characters Minigames UI Audio Story Net Modes Editor Tests   # about 2 minutes, every line must end in "ok"
python3 tools/story/check_lines.py; OW_LAYOUT=tools/world/layout_next.json python3 tools/story/check_refs.py; python3 tools/story/simulate.py --check
cd tools/blender/lighting && OW_LAYOUT=$PWD/../../world/layout_next.json python3 make.py $PWD/../../world/layout_next.json /tmp/lighting.json && python3 check.py /tmp/lighting.json   # the light of every beat
```

Tests that need both malls take them from `Tests/EditMode/Shared/Malls.cs`; set `OW_LAYOUT_NEXT=<file>` and every rule is also held against that second `layout.json`.

## 4. With the Editor

```bash
cd /home/user/oyun
U=/root/Unity/Hub/Editor/6000.7.1f1/Editor/Unity
mkdir -p game/Logs

# 1. Project settings, import, characters, catalog, scenes, lines. Must print "PROJECT SETUP OK".
#    Run it twice the first time: switching the input system and the first URP asset need a restart.
$U -batchmode -projectPath game -executeMethod OneWatching.EditorTools.ProjectSetup.Run -logFile game/Logs/setup.log -quit; echo "exit $?"
$U -batchmode -projectPath game -executeMethod OneWatching.EditorTools.ProjectSetup.Run -logFile game/Logs/setup2.log -quit; echo "exit $?"
grep -nE "error CS|Shader error|PROJECT SETUP|Catalog:|exists twice|Exception" game/Logs/setup2.log

# 2. Tests. No -quit here: the test runner quits by itself.
$U -batchmode -projectPath game -runTests -testPlatform EditMode -testResults Logs/edit.xml -logFile game/Logs/edit.log; echo "exit $?"
xvfb-run -a $U -batchmode -projectPath game -runTests -testPlatform PlayMode -testResults Logs/play.xml -logFile game/Logs/play.log; echo "exit $?"
grep -ho '<test-run [^>]*' game/Logs/edit.xml game/Logs/play.xml

#    The build settings must name Boot and Mall: they are written by step 1, and a fresh copy of ProjectSettings has none. Then the play tests say so.
#    Without a graphics card "-nographics" instead of xvfb-run is several times faster and good enough for the logic.
#    OW_LAYOUT=<file> plays every play test in that mall. OW_REPO=<folder> tells the tests where docs and tools are when the project is a copy elsewhere.
#    One scene only, with a diary every two seconds:
OW_BOT="-checkpoint c1.09 -until c1.11 -trace" $U -batchmode -nographics -projectPath game -runTests -testPlatform PlayMode -testFilter OneWatching.Tests.OnDemandTests -testResults Logs/one.xml -logFile game/Logs/one.log

# 3. A player. Must print "BUILD OK".
$U -batchmode -projectPath game -executeMethod OneWatching.EditorTools.PlayerBuild.LinuxDev -logFile game/Logs/build.log -quit; grep -E "BUILD (OK|FAILED)" game/Logs/build.log
G=$(find game/Builds -name '*.x86_64' | head -1)

# 4. The bot plays. Exit 0 = got there, 2 = stuck for 180 game seconds or thrown back to the menu, 3 = exception.
#    "-until menu" = play until an ending is reached (three seconds more, then it quits); "-until <beat>" = stop when that beat starts.
xvfb-run -a "$G" -autoplay -speed 8 -mute -wipe -profile bot -until menu -shotdir /tmp/ow-shots -logFile /tmp/ow-bot.log; echo "exit $?"
grep -E "^BEAT|^BOT|Warning|Exception" /tmp/ow-bot.log
for cp in c1.01 c1.07 c1.09; do xvfb-run -a "$G" -autoplay -speed 8 -mute -wipe -profile bot -checkpoint $cp -until menu -logFile /tmp/ow-$cp.log; echo "$cp $?"; done
xvfb-run -a "$G" -autoplay -speed 8 -mute -wipe -profile bot -checkpoint c1.07b -until menu -logFile /tmp/ow-supper.log; echo "supper $?"

# 5. The whole night. It needs the larger mall: either "-layout" as here, or once and for all
#      cp tools/world/layout_next.json game/Assets/StreamingAssets/layout.json     (then step 1 again: catalog and scenes)
#    -plan says how he behaves: morning, redlight, hand, viral, eight. No counter is set; the night draws its own conclusion.
#    Another ending than the one of the plan is exit 2, and the log says what was counted.
N=$PWD/tools/world/layout_next.json
for plan in morning redlight hand viral eight; do xvfb-run -a "$G" -autoplay -speed 8 -mute -wipe -profile bot_$plan -layout $N -plan $plan -until menu -shotdir /tmp/ow-$plan -logFile /tmp/ow-$plan.log; echo "$plan $?"; done
grep -hE "^BOT|ENDING|OUT OF REACH|Exception|Story:" /tmp/ow-{morning,redlight,hand,viral,eight}.log
#    -habit: how clumsy he is, several with commas, dice from -seed. runs, walks, hides (often, without reason), never (hides), away (looks away from whoever hunts him),
#      slow, wanders (back to other rooms), meddles (uses whatever is near), leaves (goes to the menu once in every scene and continues from the disk), caught (dies once in every scene from chapter 2 on, and in the night for two from co2.01 on),
#      idles (in one scene of three he stands still for 30 to 240 s of the game), fumbles (presses keys nobody asked for and lets go of what he should hold). pauses (opens the pause menu for 0.4 s every 2 to 12 s of the game, in the middle of whatever it is). leaves works for two as well: the one goes to the menu and comes back to the other.
#      first: somebody who plays this night for the first time. -pace 0 (quick, used to such games) to 1 (slow, careful), .5 without it. He reads pages and orders at the speed people read, looks round in a new room, does not know where anything is unless a word, a sign or the light tells him, listens, hides too long,
#      has a beginner's hands at every repair and dies where the scene kills him. "LOOKS FOR" in the log says what he searches and why, "FIRST" how many seconds went where (things with "n:" are counts). While he is hunted the clock runs at 2 at most, in c5.02 at 1. Reasons and results: open-work.md, "First-time player".
#    -die: he is caught once in each of the eight ways, in the scenes the table of the mall names, and then gets home. Ways that are missing at the end are exit 2. -die "3,7" only these.
xvfb-run -a "$G" -autoplay -speed 8 -mute -wipe -profile bot_die -layout $N -checkpoint c1.12 -plan morning -die -until menu -shotdir /tmp/ow-die -logFile /tmp/ow-die.log; echo "die $?"
#    Blood reduced, a second night, the three difficulties: by hand from the menu, or with a prepared profile and -continue.

#    The same in the Editor, without a player build (hours: they are left out of a normal test run):
OW_LAYOUT=$N $U -batchmode -nographics -projectPath game -runTests -testPlatform PlayMode -testFilter OneWatching.Tests.WholeNightTests -testResults Logs/night.xml -logFile game/Logs/night.log
OW_LAYOUT=$N $U -batchmode -nographics -projectPath game -runTests -testPlatform PlayMode -testFilter 'OneWatching.Tests.WholeNightTests.APlanEndsAsItMust("hand")' -testResults Logs/hand.xml -logFile game/Logs/hand.log
#    Both malls in the EditMode tests:
OW_LAYOUT_NEXT=$N $U -batchmode -nographics -projectPath game -runTests -testPlatform EditMode -testResults Logs/edit2.xml -logFile game/Logs/edit2.log

# 6. Two players on one machine, each with its own automatic player. Both wait in the menu until they have found each other, then the host begins.
#    They keep their files in duo_host and duo_join, so nobody's saves are touched. -byhand: you play that copy yourself.
xvfb-run -a "$G" -duo host -mute -logFile /tmp/ow-host.log &
HOST=$!
xvfb-run -a "$G" -duo join -mute -logFile /tmp/ow-guest.log &
GUEST=$!
sleep 90; kill $GUEST; sleep 15; tail -40 /tmp/ow-host.log     # the host must say that the partner is gone, the figure in the friend's clothes appears, the night goes on
xvfb-run -a "$G" -duo join -mute -logFile /tmp/ow-guest2.log &   # and he comes back at the step the host has reached
GUEST=$!; sleep 60; kill $GUEST $HOST
#    A bad line, to be given to both: -lag 200 (ms, there and back) -jitter 60 -loss 3 (percent). Only what may get lost is lost; what must arrive comes late.
#    Host only: -checkpoint co2.04_the_drum, -continue, -difficulty Lost. Another port: -coopport 7778 for both. Two machines: -coophost, -coopjoin <address>.
```

Then by hand, with a gamepad only: menu → New Story → c0.01; pause during a cutscene, a repair and a chase; hold [Skip] in c1.07; die and come back; quit and continue; 21:9 window; reduced flicker, hold/toggle and captions on.

Look at these first, because only the real engine can show them:
1. Walls of `World` objects: light layers, no pink material, no light through closed doors.
2. Danny's hands in first person and his body in third person: bind pose, scale, fingers.
3. Porcelain and fur shaders under Vulkan and Direct3D.
4. The opening: jingle, then the loop without a gap at 6.67 s.
5. The end of c1.12: every vending machine stops with its row.
6. Frame time in the food court during the day, with the crowd.
7. Danny's hands beside a wall in the arcade, the store and at a lit door: the same light on both, no green.
8. The mirror of the women's room (c2.22): a man with a head, his arms and, later in the night, the bandage. The same on the monitors of c4.04.
9. The larger mall: the light of a room falls on everybody in it, also in the bedroom and in front of the doors.
10. One death of each kind with Blood full and reduced: nothing red without a cause in the picture.
11. Import settings of the audio clips (short ones decompressed, the rest compressed in memory) and the memory they take.

## 4b. Phones, tablets and weak computers

`Core/Tiers.cs` is the one table of the five levels. A computer reads the numbers it always had. `Tiers.Untouchable` names what no level may change; `TierTests` guards both. `-phone` starts a computer player with the levels of a phone.

| level | lines | lamps / with shadow | textures | memory wanted | frames |
|---|---|---|---|---|---|
| phone low | 576, bilinear | 10 / 1 | 1024, halved | 1500 MB | 30 |
| phone high, tablet | 756, FSR1 | 14 / 2 | 1024 (atlases 2048) | 2400 MB | 30 |
| PC low | 75 % | 24 / 4, low shadows 10 / 1 | half | 4000 MB | 60 |
| PC middle | 100 % | 24 / 4 | full | 6000 MB | 60 |
| PC high | 100 % | 24 / 4 | full | 7000 MB | 60 |

- `MachineService` measures once in the first quiet seconds, then moves only the render scale, never while somebody is hunted or in a scene. Bots, batch runs and software renderers are left alone.
- A phone build (`PlayerBuild.Android`, `AndroidDev`) reads assets one by one (so does `AndroidTest`): `PhoneContent.Pack` writes holders to `Resources/Parts` and the json files of StreamingAssets to `Resources/Shipped`; the end of the build, and the next catalog rebuild, removes them. Read such files through `Shipped`, never with `File`.
- `Merged` joins the rooms around the player only, a little in every frame, since 28 December on the computer too (423 MB of meshes for all rooms, at most 218 around him; phones 208 and 111). `WorldService.JoinNow` (a message, the picture tool sends it) does the rooms in view at once.
- `World/Merged.cs` draws everything in the building that never moves as one mesh per room, material and part of the room. The things themselves are only switched off. Move, hide, paint (material or property block) one of them and it is drawn by itself again: at once if it was asked for with `WorldService.Prop(id)`, otherwise within about 75 frames. Every light with a shadow must have `renderingLayerMask = 1 | 1 << 7`, or the building throws no shadow in it (`Phys.Shadows`, `Merged.Everything`).
- **What is seen from where** stands in `StreamingAssets/sight.json`: for each 3 m of each room the things and parts of room models a look from there can meet, and for each lamp that stays where it is what it lights first. `Culling` asks for the first, `Lights` for the second: what lies behind that is dark already and is not drawn into its shadows. Written by `tools/dev/sight.py` (numpy and embreex, 15 minutes, 1.5 GB). Run it after a change of the layout, a lamp or a room model, and after `Cell` or `ShadowCell...` in `Merged.cs`; until then the changed things are drawn from everywhere. Doors, props and panes hide nothing in it; a door leaf that cannot be met by any look from there only throws its shadow (`WorldDoor.Met`).
- **Lighter lists of triangles** (`Merged`, `Logic/Coarse.cs`) are made while the rooms are joined, as levels of the same mesh, forced by distance. Phones take `Logic/Fewer.cs` for the picture instead: it merges points where the surface changes least, each list starts from the one before, borders of paint stay, large faces stay in their plane (`Move`, `Patch`, `GlowStep` in `Merged.cs`); shadows and computers keep `Coarse`. What glows is never lightened on computers and only a tenth as much on phones, what has a face (`LightModels.Face`) only a quarter as much.
- No shadow map can be kept from one frame to the next in URP 17.7 (`ReuseCachedAtlas` is internal and for quad views only), and the lamps of the story are in no light map: so the shadows are made cheap instead. The pass for depth and normals does not exist on phones: ambient shading and floor reflections are off there and nothing else asks for it.
- Vulkan only, ARM64, Android 10 or later. The scene shaders need more numbers than OpenGL ES 3.1 allows and light layers it does not have.
- The release needs a key outside the repository: `OW_KEYSTORE`, `OW_KEYSTORE_PASS`, `OW_KEY_ALIAS`, and `OW_KEY_PASS` when it differs. Nothing of it is saved in the project. Whoever loses the key cannot update the installed game.
- `tools/dev/phone_memory.py` says what each room and chapter needs.
- **Which phones may start it.** `PhoneRules.PlayerValues` writes `Assets/Settings/Phones.vulkandevicefilter` (Mali-G52 allowed by name, nothing denied) and gives it to the player settings; it runs in every Android build and in the project setup. `PhoneGate` writes `android.hardware.vulkan.version` as required into the manifest, which only a store obeys, and puts a small page in front of the game: without Vulkan it says so in words, and when the last start never reached a picture it says that instead of showing black again. `MachineService.Reached` wipes the note. By the lists of the maker of the engine the Redmi 12 is not held back: they ask an Arm unit for Vulkan 1.0.61, and this phone reports 1.1.177 on Android 13.
- **The test package** is `PlayerBuild.AndroidTest`: optimised like a release, signed with the test key, with the word `OW_TEST`. Only it, the development build and the Editor have `Core/PhoneCounter.cs`: a short tap with three fingers, or Settings, Graphics, first of the two lines at the end. The second line writes the same numbers every ten seconds; when it is switched off or the game goes to the back, the file lies in Downloads as `1watching_counter_0001.csv`.
- **Rooms in parts and lighter rooms.** `concourse_g` and `concourse_f` lie in their FBX as parts of about 13 m (`parts` in `Art/Env/manifest.json`, with the box of each); `<room>_frame` holds what runs along a whole wall and is always drawn. `World/Merged` finds the same parts by their boxes. Rooms over 7,000 triangles have a `<room>_low.fbx` (`low` in the manifest, made by `tools/blender/env/low.py`, same light maps; plain paints, metals, woods and cloths share the `mat_lean_...` materials, their colour lies in the points and needs `vao` 1 in the manifest); `WorldBuilder.RoomModel` takes it on phone low only. After a new `build.py`: `low.py`, then `manifest.py`.
- **Materials of the rooms.** `manifest.py` loads the files in `tools/blender/env/zones/` first: 86 materials of the new rooms were missing in the list and would have been painted grey.
- **What one frame may hold** on phone low stands in `Tiers.PhoneLow.Most`; `WeakestGpu` is the sum behind it, `TierTests` holds both together. `tools/dev/phone_budget.py` counts every place of the larger mall against it and lists the models that need a lighter version. The clock is that of the maker (1 GHz). A painted point needs about 30 cycles (`WeakestGpu.Need`, counted in the compiled shaders): a cool phone has them at 576 lines, a warm one only at about 460, so expect the governor to work, down to 403 lines in heavy places. The share left when warm and the cycles of the passes after the picture are assumptions until the phone has been measured.
- `_OW_LEAN` is the plain version of the two shaders of the building and of the glaze (cracks are searched only where there may be some), on for phone low only (`TierSpec.Plain`), left out of computer builds by `ShaderDiet`. The fur has fewer shells there, the outermost drawn first.
- Behind the black of every new chapter `IEnemies.Rehearse` draws Peeky and one mannequin once, too small to see: the first look at them must not be the moment in which the phone builds their pipelines.
- Memory is cleaned through `Sweep`: while the picture is black, or after quiet seconds, ahead of time when the device gets short; never in a chase, not even when the system asks. Nobody else calls `AssetCatalog.Trim` on a phone.

**Android parts beside the Editor** (27 December): `tools/dev/android_setup.sh` installs them, `--check` looks and tries the compiler. About a minute here, 1.6 GB on the disk.

| part | kept, MB | left out |
|---|---|---|
| Android module of 6000.7.1f1 (2564 MB, read as a stream) | 470 of 8116 | 32-bit, ARMv9, Mono, symbols, ThinLTO, both `libunityruntime.a` |
| OpenJDK 17.0.21.1+2 | 252 | |
| NDK r27c | 336 of 2054 | every target but ARM64, debugger, sanitizers, tools a build does not call |
| build-tools 36.0.0, platform 36 r02, platform-tools 37.0.1 | 153 + 106 + 22 | platforms 34 and 37 |
| command-line tools 21.0, CMake 3.22.1 | 174 + 53 | |

- The Editor refuses to build without the last two; CMake because `optimizedFramePacing` is on. Not possible with this set: engine stripping (`stripEngineCode`), 32-bit or ARMv9, Mono, link-time optimisation, symbol packages with the engine's own names. For one of those, change `MODULE` or `ndk` in the script, remove the folder `AndroidPlayer` and run it again.
- Proven with an empty project (IL2CPP, ARM64, Vulkan alone, Android 10, target 36, frame pacing on): a release and a development APK, both read by `aapt2`, signature v2 verified by `apksigner` (test key), aligned to 16 KB. Never started on a phone.
- **The first package of the game itself** (28 December): `AndroidTest -lastchapter 1 -smallcode`, 755 MB, test key, aligned to 16 KB, chapters 0 and 1. Of it: pictures, meshes, animation 667 MB packed (unpacked: textures 719, of them light maps 197; meshes 341; animation 52), long sounds 49, code 38 MB packed. Never started on a phone. It needs about 7 GB of free disk without tricks: C++ text and objects 3.3 GB, Gradle about 3 GB.
  - `-lastchapter 1` leaves out voices, music and people that only later chapters need (717 names); rooms stay, because nearly the whole building is open in the first night. `Core/TestPart.cs` ends the game there: black, menu, one line that says so.
  - `-smallcode` shares the code of generic types: 1372 steps instead of 2377, less disk, generic code a little slower. Numbers for the release are measured without it.
  - `-packed` compresses a development player for a computer.
- **The second package: planned, not built yet** (28 December). Worked out from every object of the first package with real ASTC and LZ4 of the pictures; the way of counting met the first package within 1 percent. MiB as packed:

  | kind | first | planned | how |
  |---|---|---|---|
  | light maps | 141 | 29 | ASTC with a wide range, 4x4, the emergency light 6x6; same sides as before |
  | walls and floors | 92 | 47 | 8x8 |
  | things | 83 | 41 | 8x8, what is read 6x6; posters, wall hands and portraits are ASTC at last |
  | figures | 110 | 84 | faces, hair, hands, Peeky and Echo as before, cloth and crowd 8x8 |
  | interface | 36 | 19 | 5x5, photographs 6x6; without `menu_col_*` and what the menu shows after an ending |
  | full models of things | 37 | 2 | the name gives the near one (`PhoneContent.Lighter`); things under 60 cm keep theirs |
  | full models of rooms | 35 | 0 | only with `-lightrooms` |
  | everything else | 221 | 221 | |
  | **whole file** | **755** | **442 (463 million bytes)** | without `-lightrooms` 477 (501 million): too large |

  - `-lightrooms` is for test packages: a strong phone then sees the lighter rooms a weak one always has. Do not judge the rooms of phone high by such a package.
  - No room and no light map was left out: from c1.09 on nearly every door is open, so none can be proven unused. `menu_col_*` is asked for by no code, style sheet or list; since 1 January the catalog leaves it out too, so no build carries it. The files may be deleted.
  - A phone that cannot read ASTC with a wide range gets RGB9E5 made of it while it loads: as much memory as before, more work at every door. Whether the Mali-G52 of the Redmi 12 can is not known. If loading stutters there: `PhoneRules.Format`, `ASTC_HDR_4x4` back to `RGB9E5` for `_main` alone (about 55 MiB more).
- **Building it, step by step.** Needs either 7 GB of free disk above the floor of 1.8 GB and 4.5 GB of free memory, or 9.5 GB of free memory with `Library/Bee/Android` (6.2 GB) and the output (1 GB) in memory and then about 2.5 GB of free disk (0.4 GB for the new pictures, the rest for C++).
  1. Bring the copy up to date from the project, everything: no local version of `Editor/ImportRules.cs` may stay in it, and `Story/Coop` and `Tests` come along. The version of the import rules was not raised: a copy for the computer imports nothing anew.
  2. Start the Editor without secrets in its environment, always with `-batchmode -nographics -buildTarget Android`. First `-executeMethod OneWatching.EditorTools.ProjectSetup.Run -quit` (people, catalog, Unlit among the shaders that are always there, icons).
  3. `-executeMethod OneWatching.EditorTools.PhoneRules.Pictures -quit`: imports again only the pictures whose form in this copy is not the new one, about 700 of 1057 in the copy of the first package. Time not measured; expect a quarter to three quarters of an hour with three workers. The line `Phone pictures: ...` says how many and how long; it stops with the name of the first that is still wrong. The build calls it too and then finds nothing to do.
  4. `-executeMethod OneWatching.EditorTools.PlayerBuild.AndroidTest -lastchapter 1 -smallcode -lightrooms -out <folder> -quit`. `BUILD OK` must be in the log; `BUILD LARGE` means more than 480 million bytes.
  - All of it in one go: `tools/dev/run/apk_make.sh` (sync, setup, pictures, package, look at the package; it can go on at any of these steps). The third layer of the icon may be empty: the engine then writes no `monochrome` entry, and the phone shows the icon in its own colours.
  - Light maps are packed as ASTC with a wide range. A phone that cannot read that gets them unpacked while they load: as much memory as in the first package, only longer pauses at new rooms. The counter of the test package says "light maps packed" or "unpacked" behind the name of the graphics unit.
  5. Look into the package: size, `aapt2 dump badging` (icon), `apksigner verify`, no picture in RGBA32 but the small ones of the engine.
  - A release takes the four `OW_KEY*` variables out of the process as soon as they are read (`PhoneRules.Forget`). `/proc/<pid>/environ` still shows them to the same user while the Editor runs, and a second release needs a new start of the Editor.
- **Pictures as a phone shows them**: a computer player with `-phone -screen-width 2460 -screen-height 1080` also shows the buttons for fingers. The bot has `-shotevery <seconds>` and `-sparse` (draws only the pictures it keeps, many times faster). With `-sparse` use OpenGL: on the software Vulkan driver it crashed in c1.21 and c1.04, the same scenes drawn in full did not. For the software Vulkan driver at all: `-force-vulkan -force-device-index 0`.
- The project setup makes the materials of the people. Whoever copies the project must not delete them again, or people are pink.
- The first build fetches about 0.7 GB into `~/.gradle`. Maven Central refused some of it for minutes ("429 Too Many Requests"; the Editor then only says that the plugin `com.android.application` was not found). Wait a minute and build again: what has arrived stays.
- **A failed Gradle step writes every environment variable into the log of the Editor, `OW_KEYSTORE_PASS` too.** Never keep or pass on the log of a failed release build, and start the Editor without other secrets in its environment. The key that signs test packages is `~/.android/debug.keystore`; it is made by itself, and a test package signed on another machine does not install over an older one.
- After a build, a Gradle process may stay for a while and hold memory.

**Looks repaired after the first phone pictures (28 December)**
- Signs: `Shell.SignStrokes` draws the letters and the arrow, `emi_em_sign` lights only these; the plate is no lamp.
- `HideShapes.Paint(..., cloth: true)` is the red curtain of the photo booth seen from inside.
- `_RimOnly` in `OwChar.hlsl`: above 0 as before; below 0 it adds an edge of the light that is in the room, nothing in a black room. Danny's own copies of his materials use it (`DannyBody.Edge`), on every level.
- `HudView.PhoneBox` is what the phone covers; subtitles and the camera's date keep clear of it.
- Things lower than 6 cm do not go into the light maps. Whoever moves a taller prop after a bake leaves its shadow behind: bake that room again.
- Many files under `Assets/Art` share their data with a copy elsewhere (hard links): write a new file and rename it over the old one.

## 4c. Two thumbs

`Core/TouchHands.cs` says what fingers mean, `Core/TouchLayout.cs` which buttons are there and where, `UI/Views/TouchView.cs` draws them, `UI/Service/UIService.Touch.cs` ties them to the pages. All sizes are millimetres of glass. `TouchTests` holds them against ten screens, both hands and every size.

| input | with the thumbs |
|---|---|
| move, run | stick where the left thumb comes down; full at 8 mm, running from 11 mm |
| look | drag on the right half; slow aims, fast turns round; a resting thumb has 0.35 mm of slack; tilting the device is an option, off |
| use | the large button, or a short tap beside the buttons; not while he hides, poses or has the phone up |
| hold breath, film, pose | hold and slide: the same thumb looks. Crouch and pose stay until the next press. Where he moves while he hides (seats, balls, box, sheet) a tap keeps the breath held until the next tap or until the air is gone, so stick, gap and breath need two thumbs |
| lean, door gap | hold and slide: left or right; in a hiding place up and down opens and closes the gap. Where walking moves him nowhere (locker, stall) the breath then lies in the other lower corner: one thing for each thumb |
| look back, throw, light, phone, breathe | a button while it means something |
| two players | hold Sign and slide: up look, right don't look, left wait, down here |
| panels, desk, map | the finger is the hand; touching is using |
| pages | tap; drag moves lists; sideways on a line changes its value; cross or the back button of the system = Esc |
| code and name entry | the letters on the page |
| writing a message | any tap is a letter |
| cut scene | any touch shows Forward, holding it runs |

- While he walks there are never more than five buttons beside each other, the place of the large one counted and the small pause at the top not (`TouchRules.Few`: what the prompt names, the partner, the running camera, then what keeps him alive).
- A new module offers its buttons through `TouchOffers.Player`, `.Panel` or `Ev.BotGoal`. What a prompt or a short message names with `[{Action}]` has a button by itself. What a scene listens to without saying so is lent with `using var b = TouchOffers.Also(GameAction.Film)`.
- The device used last decides about signs in prompts: `GameInput.Device` (0 keys, 1 gamepad, 2 fingers). Never keep a text with a key in it without that number.
- The wide reach (`touch_aim`) works on things he can use. It must never touch what he has to look at.
- A shake goes through `Buzz.Do`, beside the rumble of the gamepad.
- On an interruption the game pauses and writes the save (`GameState.OnApplicationPause`).

## 5. Open risks

**Not there yet**
- Nobody has played chapters 2 to 5 in the engine. Everything about timing, distance, sight and light in them is reasoned, not seen.
- The game still starts in the small mall (35 rooms) until the file is replaced (section 4, step 5). There the work of the night sleeps.
- Beats for two players. Co-op plays the solo story from c0.01.
- Models: every kind of furniture, both cars and the roll of gauze have one. The guard, the officers and Mom are still built from simple shapes until theirs are in `Art/Chars/Humans`. Two recorded movements are asked for and missing: `sit_drive` (hands on the wheel; `sit_idle` stands in) and `cut_chain` (the arms are placed by `Cutter`). `tools/story/check_refs.py` with `OW_LAYOUT` lists what a scene calls and nobody has made.
- Every version of the 14 moments that depend on his habits is written since 27 December (`mind.json` has no `later` left; `SlotsTests` keeps it so). None of the ten new ones has been played. Look at them with `-habits`, for example `-habits "HIDE=.6"` for slots 7, 12 and 13: distances, whether the toys leave a path one can read, and the ring in the engine room (slot 10, `OBEY=.6`).
- `Audio/VO`: a line without a file is shown for its reading time. A release build can demand the files with `-needvoice`.
- The two mirrors of the salon (c4.23, `IWorld.FacingGlass`) show his back only from behind the first chair: calculated, not seen.

**Can only be seen in the Editor**
- NavMesh is built at run time from the generated walls. The tests cover the graph and the walls, not the baked mesh: narrow doors and the escalators are the likely places.
- Humanoid mapping of the FBX files (`CharacterSetup`), clip names, root motion.
- Shaders compile with the offline compiler; variants, batching and the render graph pass do not run there. `_ALPHATEST_ON` doubles the Actor and Crowd variants.
- `com.unity.pipeline` 1.0.1 is fetched from the registry. If it cannot be resolved, remove that line: no game code uses it.
- Real frame rate: this machine has no graphics card.
- Escalators do not move, neither by day nor at night. `escalator_loop` is therefore not played.

**Online play**
- Without the define `ONEWATCHING_UGS` there is no relay: LAN, VPN or a forwarded port only. The relay code was compiled against stand-ins, not against the real package.
- No voice chat. Pings (`co_ping_*`) are the only way to talk.

**Licences**
- `Modes/Logic/BlockedWords.cs` is based on a word list under CC BY 4.0 (LDNOOBW, by Shutterstock): named in the rolling credits (`ui_credits_18`) and in `THIRD-PARTY.txt`. A new source goes into `docs/tech/credits-*.md`, then `python3 tools/dev/licences.py`.

**Second pictures, figures in the torch, signs (28 December). None of it has been looked at in the engine yet**
- **Every camera beside his eyes goes through `Core/ExtraView.cs`**: the phone while filming, the stream page, the cameras of the house, the mirrors. One of them in one frame at most (`Take`), and `Plain` takes the corner shade and the mirrored floor away from them, which drew everything a second time for depth and normals. A new camera does the same two things.
- The live picture: 14 a second and 480 x 220 on a computer, 10 and 184 lines on a phone, 8 and 146 lines on the weakest; `LiveRate`, `LiveLines`, `LiveFar` in `Tiers`. It is a rate in time, not every third frame. It is black for the one moment before its first picture, never the place he filmed last. What counts as filmed does not ask the picture.
- **Figures in the torch**: `OwHand` in `OwChar.hlsl`. A light that stands where the eye stands gives a figure at most `OW_HAND_MOST` (.5); walls keep the glare. Too dull: up to .65. Still white: down to .4.
- **The torch and what is near (2 January).** One fixed exposure and a fall-off with the square of the distance cannot show a wall at 0.6 m and a hall at 12 m. `OwLit.hlsl` holds the torch back close by (`OW_TORCH`, `OW_TORCH_NEAR`) and knows it by its range, `Torch.Reach` = 17.03 m: change one and you must change the other, and no other lamp may have that range. The beam begins 9 cm ahead of the rim (`TickTorch`), or the torch in a raised hand burns itself white.
- **Glow** stops at 4 (`Atmosphere.cs`, `bloom.clamp`): a screw that mirrors a lamp must not glow like one. The volume of `Atmosphere` lies over that of `SettingsService` with every value it has, also those nobody set there.
- **Repair games** are built with the World shader (`MgKit.House`), so the torch rule and the light of the room hold for them as well. While one is open the closed thing of the same name is hidden.
- **A whole building sinks for a scene:** `IWorld.Hush` (1 = as planned). Lamps hung up with `AddLamp` keep their light. Whoever lowers it must put it back to 1; the deaths do it through `DeathStage.OneLamp`, which also puts the torch out and hangs one lamp at the side. `DeathStage.RedTips` puts the blood on the fingers themselves.
- **`Hush` dims the ceiling lamps too, since 2 January.** `LightField.Burn` turns the level of a circuit into *which* group burns; a lowered level changed the group and left its lamps (80 strong) at full power, so a "sunken" room was still noon (death 2). `Lights.cs` asks with the level of the circuit and multiplies by `Hushed` afterwards. New code that lowers a level to make a room darker falls into the same hole.
- **What he sees of himself (2 January).** In first person his own torso is not drawn while he looks up or over his shoulder (`DannyBody`, `above`): jacket and straps stood before the lens like arches. Looking down he still sees himself; mirrors and cameras always see all of him.
- **A scene may let him lean to the gap of a hiding place:** `IPlayer.LeanOut` (c2.22). His own key ends it, leaving too. `LookAt` starts from the eye in the gap then, no longer from where his head was: before that it looked steeply to the floor.
- **Things he only glances at** go into the bag by themselves: `Glance` in `ThingKinds` (sheets 7 s, the box of fuses 4 s), then the right hand takes the torch again.
- **A screen in the hand without a picture is a dark screen.** `FpArms.SetPhoneScreen` must always set a material: what the model brings along is the whole sheet of shop signs.
- **Where somebody has to be seen under a door, the place is counted from the eye that looks out.** In c2.22 he had turned off the tap beside the gap and nobody ever saw his shoes. With `-trace` the log says every two seconds where he stands (`he (x, y, z)`).
- **One lamp behind him while he sits** (c4.21, `stair_below`, hung up and taken away by the scene): the black outline with the edge of light is stronger than any light on his face.
- **A switch or a sensor at night** lights a room with at most .34 of the day (`WorldService.Lamps.cs`, `Switched`): the circuit for the night, not the day.
- **He in the dark:** his fur takes half of the light it took before, so the light of the room comes round his edge (`Dress.cs`, `_RimOnly` -2.4, the same way as Danny). In a black room there is none, and the worn maps must not be made brighter for it.
- A flame (`emi_candle`) asks no circuit (`Materials.Convert`). The candle he carries is a lamp of its own (`candle_hand`, `Ch5.ByItsLight`), and the torch goes out when he takes it.
- `-shoteyes` (`Core/ShotEyes.cs`) turns the camera of the picture run to him, to figures and to deaths for single extra pictures; a red rag in front is then Danny's own jacket from behind.
- **The beams in the air** (`OneWatchingShaft`) ask four neighbours for depth and share nothing across an outline.
- `tools/blender/env/signs.py` holds every word of the building against the board behind it. Run it after a change to a sign.
- `door_glass_*`: the etched band is at 1.10 m now, it ran through every face behind the glass. Lamp `doors_back` (`end.6` only) is on no list of a beat: `Endings.Morning.cs` raises it with the car.

**The sky (2 January). Checked with pictures from Blender and with the offline compiler, not in the engine**
- `World/Heaven.cs` owns two things that no room owns: the half sphere (`Art/Shaders/OneWatchingSky.shader`) and the lot with its trees, houses and the back of the big sign (`night_view`, hidden by day). Both are in `mall.Shared`: the half sphere shows with `street`, `roof`, `concourse_f`, the lot with `street`, `roof`. Without the shader in the catalog nothing is built and the background stays black, as before.
- **Not by the colour of the camera.** The shader asks for every point whether the eye is out of doors (south of z -24, or above 13 m) or looks through the front (x up to 6.7, up to 3.1 m) or through the glass roof (18 x 10 m at 10.5 m). If not: black. These numbers stand in the shader; `SkyTests` compares them with the plan, so a door that moves fails there.
- A state says `sky.dome` and, if it gets lighter, `sky.later`. A scene moves it with `PlanLamps.Set("sky", 1f, seconds)` or `World.Lamp("sky").Intensity`; it is no lamp and stands on no list. c4.10 (behind the black of the hour) and `FrontDoor.Daybreak` (*Morning*) do.
- `OwSky.hlsl`: what lies flat and wet south of the doors or on the roof mirrors the sky of the moment instead of the box of the room. One comparison for everything else.
- The ambient light of lot and roof never falls below what the sky gives (`WorldService.Ambient`).
- Layer `own` in the manifest: glows whatever the mall does. The four far windows.

## 6. Numbers worth a second look after the first real playthrough

| what | now | why |
|---|---|---|
| walk / run / crouch | 2.6 / 4.6 / 1.3 m/s, 7 s of running, 9 s to recover | |
| scooter | 6.2 m/s, 3.6 m/s², turns within a radius of 4.4 m at full speed | was as fast as running; a lap is about 86 m, 15 s without a mistake |
| dark under the text | `Shade.Dark` .87, mixed in linear light | below .8 the pale names in the chat fall under 4.5 to 1 on the floor at noon |
| hands over the opening of a hiding place | the painted opening draws at queue 3400, arms and phone at 3410 while it is there | `Parts` in the layout are in the space of the catalogue: front is +z, not mirrored |
| the camera that films Danny | 3.3 m behind, about 1.0 m late when he walks, 1.4 m when he runs | it is somebody, not a spring arm; lower the lag first if players complain |
| Peeky notices | full after 2.4 s in the centre of the view, gone after 9 s | |
| a repair, nobody gets on | 11 s: the prompt again; 20 s: the work light goes to the next part (wires, fuses, projector; never a code) | `StuckHand` in MinigameHub |
| a hunter in a narrow door | after 5 s, unseen, he stands beside the frame for 5 s | `Spacing.Blocks`, `LetsPass` |
| a tape without a fuse | 26 s in the room | `Ch3.Tapes.Alone` |
| Peeky hunts | 4.9 m/s, slower when close; grab at 1.15 m | a clean run with doors escapes, running straight does not |
| mannequin | 1.15 m per step, starts 0.38 s after it is out of view, view edge +6° | below 0.3 s it feels like cheating |
| death | written scene: up to 9 s once per run, skip after 2 s, then 1.5 s; without one: hug or grab, 1.5 s the second time, none from the third; the page goes on by itself after 11 s | |
| the building speaks | every 38 to 95 s, never in danger, speech, hiding poses or cutscenes | |

## The night for two when one of them is missing (1 January)
Rules found by letting the host or the guest drop out in the middle of a night. A scene for two has to be right for one as well:
- **Who does what can change in the middle of a step.** Ask again every frame who is above, outside or at the rope, do not keep it from the start of the step (`CoopNight3.Bedtime.cs`, `Above`).
- **A figure never shuts the only way.** `Squeeze` (in `Net/StandIn.cs`): whoever pushes against a standing figure for 3.5 s gets past it; hunters that kill are left out. The watchers of co2.04 leave as well when the drum does not move for 8 s and nobody looks (`Aside`).
- **The figure for the missing friend needs a place it can reach.** Where the plan of the mall knows no way (boards, a washer, the arm outside), it stands at its place after 4 s, if neither it nor the place is in view.
- **A floor a scene builds for itself is gone for some frames between two scenes.** `Deck` puts whoever stood on it back onto it. The same goes for crates a scene took away: `PutsBack` waits until nobody stands behind them.
- `ICoop.BehindSteel`: this player is behind the steel and cannot be grabbed. `ICoop.LetsGo()`: a noise from outside (horn, blow) frees the one who is held. `BotGoal.Keeps`: the scene works the key itself, the automatic player does not let go of it every 14 s.
- `-checkpoint co3.05` takes the short name as well, for the host; the guest is sent to the same scene.
- **A thing that has left its place stays where it went.** In co2.05 the crank fell through the hole, the one who caught it dropped out, and it hung on its hook upstairs again while both were told to look below. Whoever decides looks every half second whether anybody has it (`StaysBelow`).
- **A thing without a collider shuts no way.** `Thing` of both nights switches off `NavMeshObstacle` as well: the drum that lies between the two on the walkway (co3.02) cut it in half for everybody who finds his way by the plan.
- **Two who have changed places have changed their work.** co3.02: if the one with the rope has climbed down and the other one is up, the rope is his after 3 s.
- **What a scene lays down is told.** `G.Things.Place(id, place)` raises `Ev.ThingChanged(id, "laid")`; without it the friend's machine kept the thing where it was (co2.05: the crank lay below for one and hung on its hook for the other).
- **Who drops out leaves nothing pressed.** What one of the two holds down or sits in (the horn, the wheel of the car, co3.05) is a bit in the shared night; it is cleared when he comes back and when the other one goes on alone. Else the scene waits for somebody to get out of an empty car.
- What a scene builds under somebody's feet is gone for a moment when the night is taken up again. A floor like that (the boards on the roof, `CoopNight3.Deck`) catches whoever has fallen through it.
- `Kit.Later` is for what happens after a scene. Inside a scene it is `c.Beside` with a wait: it goes with the scene. A task set half a second too late, into no scene, was an exception.
- One grip in one place: the winding shaft belongs to the night for one (`NightWork`), in the night for two to the scene. Two in the same spot, and one of the two wound alone for nothing.
- "He is across" is asked with the room, never with one coordinate: two floors further up he is not across (`Ch3.Gaps`). And a thing that was fetched can be hung back: whoever needs it asks for it again, in a loop (`Ch3.Dock`).
- **Patience is not set back by letting go.** In co2.06 whoever wound alone, let go because nothing moved and tried again began his 90 s anew each time. Only the help of the other one clears `OnePatience`. A friend who has not touched anything for a minute (`ICoop.Away`) is waited for 3 s, not 90.
- **What can be gripped counts as gripped.** `PairBeat` judges "he stands at it" with at least the reach of the arm (`StorySpot.Arm`). In co1.07 somebody held the washer from its far side and it did not count.
- **Whoever has freed a friend, or lost him, goes on with the scene.** The rescue only borrows the goal; `IStory.GoalAgain()` says the one of the scene again.
- Two copies play together only when the mall, all lines and `mind.json` are the same (`Handshake.ContentOf`); else the one who joins is told `co_err_content`.
- `StoryContext.Until` gives a frame back when a loop runs in a circle without one, and writes "A scene runs in a circle without a frame". That was the endless memory of co2.02.
- A scene that can take somebody down again and again asks `G.Game.DeathsHere` and becomes milder (c3.09 does). What it changes on a figure it gives back with `c.OnLeave`.
- A type of the render pipeline in a public signature of Core forces every assembly that calls it to name the pipeline too, even if the result is not used. Story names it since `ExtraView.NoFloorMirror`.
- Whoever makes him dangerous sets `Lethal` by itself and not only together with the change to `Chase`: in the night for two the pair of eyes puts him into the chase before the scene does.
- A guest whose host goes while he still loads is in the night with `CoopLink.Solo` and knocks (`called` in `CoopService.Rules`), not with `Off`.
