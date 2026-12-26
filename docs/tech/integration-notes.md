# Integration notes

State of the eight code areas after they were put together. Everything here was checked by reading the code, compiling it with the Editor's compiler and running the plain logic. **Nothing was run in the Editor or in a player yet**: section 4 is the list to work through the minute a licence is there, section 5 what can still go wrong.

## 0. Findings from the real Editor (26 December)

First runs in Unity 6000.7.1f1: every assembly compiles; `ProjectSetup.Run` ends with PROJECT SETUP OK; 2,469 assets in the catalog; EditMode tests pass with art and sound in place. To fix or to know:
- **Name clash:** the room model `Env/generator.fbx` and the prop `Props/Models/generator.fbx` share one id, the first one wins, so the machine would appear as a whole room. Room models and props need separate id spaces (for example `room:<id>` first, then plain id), with a test over both layouts.
- A MonoBehaviour must not have its own method named like a Unity message with parameters (`Start(...)`, `Reset(...)`): the Editor refuses the script message. Fixed in the sound code; keep it in mind.
- **PlayMode, first run (26 December):** five tests, one passed (going home is an ending), one real stall, three stopped by a limit in real time that is too short for a machine without a graphics card (limits raised in `AutoplayTests`, `BootTests`).
  The stall in **c0.03_go_live**: `StoryContext.Desk` took the place where the pointer first shows up as a choice, picked the phone and the bot opened and closed it for ever. Changed by the lead: the first position is only remembered. The "black" picture of that scene was most likely the phone page that had just opened. A player build with pictures from c0.02 on is on its way.
- **Shader diet** (`Editor/ShaderDiet.cs`, lead): leaves the versions of the post effects out of a build that the game cannot switch on. `ShaderDietTests` reads the sources and complains when somebody starts to use one.
- **Open requests between the areas of the second wave. The integrator settles them:**
  1. `IThings` needs the place of a hook: `Vector3? HookPos(string id)` (Contracts, default `null`; `NightThings` answers; hiding uses it for "put it back" after `Hook(id, anchor)`).
  2. `IAudio.WorldMute` has two callers, the deaf hiding places and the story, and the last call wins. Make it a request per caller; the quietest wins.
  3. `WorldService.Lamps` asks only the plan. It has to follow `G.Run.Panels`, `Ev.PanelChanged` and `Ev.SwitchChanged("section_...")`; cameras follow the sections too.
  4. The engine must be usable while the fuel can is in both hands; a prompt that needs both hands free must say so by not being there, not by a refusal.
  5. The partner sees nothing of the night's work: `Net` has to copy and raise `PanelChanged`, `ThingChanged`, `SwitchChanged` and the flag `engine_job` with who = "partner".
  6. Box, hamper and sheet move with the player while `HidingIn` is their id; `WindToy` gets the object that runs; plinths lose their dust with `plinth_dusted`.
  7. No collider between the opening of a hiding place and the room, or `VisibleFrom` always answers "hidden".
  8. `HandUses` for map, chalk, doll and walkie are not registered by anybody.
  9. The twin table (`HideTwins` in `Core/Hiding.cs`) belongs into the layout data.
  10. The strokes of the crank in code (10/13/16, plus 2 per level) and the 140/42/98 turns of the text have to be one system: one stroke = one turn of the dial.
  11. Sounds called by name without a file: carton_in, carton_shift, coin_land, coins_rattle, dust_cloth, dust_sheet, fuel_can_down, fuel_can_lift, fuel_drip, garment_bags, handle_drop, hangers_ring, ladder_step, popcorn_crunch, porcelain_drop, porcelain_set, seat_flip, jingle_<toy|chime|box|phone>_1..4.
  12. Habits: `mind.json` stays "neutral" until somebody notes them. Player code: HIDE and SHOW-, `Mind.AddStrain(Mind.By.FailedBreath)`; enemies: LOOK; tasks: PROBE for side rooms and work nobody asked for. OBEY+ and CARE- come with the chapters.
  13. While he writes an answer the light sinks for 2 to 3 s: hiding offers it, the phone asks for it.
  14. On the roof (c4.10) the first letter fixes the text, and holding [E] to answer a late question types a letter as well. The answer key must stay free as long as a question is open.
  15. `AutoplayTests` still expects `end.1_dinner` as an ending; it becomes the supper `c1.07b_supper`, which returns to the checkpoint.
  16. The comparison of the C# rules with `tools/story/simulate.py` lies only in a temporary folder; it belongs to `tools/story/`.
  17. Without an owner until now, both for the integrator or a later pass: `NightStills` (pictures of the night for the menu and slot 11), the speedrun of 16 (start, categories, pars; the Modes page reads `best_speedrun` while `ModesService` writes `sr_time_*`).
  18. **Asked of the lead, handed to the integrator, who may change `Core/{Contracts,Ev}.cs` and `Editor/ImportRules.cs` for it:** `IWorld.StandLift(storey, id)` and `LiftTrip(seconds, stopAt, id)` as default members; the new `PeekyDid` words in `Ev` (`care_<deed>`, `cared`, `led_taken`, `left`, `waits`, `torn`, `composed`) and the seam poses in the contract; mannequin meshes readable (seated figures); comments for `Fake` "typing" and the pages "credits" and "views"; room models with an id space of their own ("Name clash" above), tested over both layouts.
  19. Walkers and grilles: `DoorMap.Blocking` stops everybody below .8 although the path leads under a grille at 1.1 m; `Lintel` takes the full height of the door; nobody climbs a pulled ladder. A hunter must take the same way as the player or visibly choose another one.
  20. `StoryContext.Doors(DoorPlan)` runs after `SetStep` and overrides the plan. Night beats pass no `DoorPlan`.
  21. The relief of the enemies is confirmed as built (28 to 50 s of quiet, 70 s when strained, limit 240 s; none in c5.01 to c5.03).
- `docs/tasarim/00-decisions.md` settles what the design documents left open.

## 1. Boot order

1. `SubsystemRegistration`: every static with state resets itself (domain reload may be off).
2. `Bootstrap.Auto` (`BeforeSceneLoad`; tests set `Bootstrap.Manual`): `G.Layout` and `G.Lines` are loaded, then every `[ServiceProvider(order)]` is made as a child of the `DontDestroyOnLoad` object "OneWatching" and registers itself in `G` during `Awake`. One broken service is logged and skipped.

| order | service | order | service |
|---|---|---|---|
| -1000 | GameState | 0 | everything without a number |
| -900 | SettingsService | 20 | MinigameHub |
| -400 | UIService | 40 | CoopService |
| -200 | WorldService | 50 | ModesService |
| -100 | PlayerController | 60 | StoryRunner |
| -50 | EnemyService | 1000 | AutoplayBot |
| -20 | AudioDirector | | |

3. `Bootstrap.Start` waits one frame, then `GameState.Boot()`: content warning and menu, or straight into a run with `-autoplay`, `-checkpoint` or `-mode`.
4. A run: `GameState.Begin` (one step at a time) → fade out → scene `Mall` → `Ev.RunStarted` (every service resets here) → `IStory.Start(beat)` → the beat's `Setup` → fade in → `Run`.

Frame order (`DefaultExecutionOrder`): GameState -1000, default 0, EnemyService 100, UIService 200, WorldService 500, AudioDirector 600, MinigameHub 700, AutoplayBot 900.

Rules that are easy to break:
- `Ev.RunStarted` comes **after** the scene is loaded and **before** the first beat. Do not start story things there.
- Death belongs to `GameState`. The only trigger is `IPlayer.Die`.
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
**Interface** (`Art/UI`): `ow_theme`, `ow_panel`, `menu_window`, `menu_col_<n>_{empty_on,full_off,full_on}`, `menu_col_8_danny_{back,front}`, `ending_<n>_{off,on}`, fonts `Anton-Regular`, `Corben-Bold`, `Onest-Regular`, `ReenieBeanie`.
**Shaders**: `OneWatching{Actor,Fur,Porcelain,Lens,Crowd,World,Glass,Dust,Shaft,Screen,Terrazzo}`.

## 3. Without the Editor

```bash
cd /home/user/oyun
export TYPECHECK_OUT=/tmp/ow-typecheck
tools/dev/typecheck.sh Core World Player Characters Minigames UI Audio Story Net Modes Editor Tests   # about 2 minutes, every line must end in "ok"
```

## 4. The minute the Editor is licensed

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

# 3. A player. Must print "BUILD OK".
$U -batchmode -projectPath game -executeMethod OneWatching.EditorTools.PlayerBuild.LinuxDev -logFile game/Logs/build.log -quit; grep -E "BUILD (OK|FAILED)" game/Logs/build.log
G=$(find game/Builds -name '*.x86_64' | head -1)

# 4. The bot plays. Exit 0 = got there, 2 = stuck for 180 game seconds or thrown back to the menu, 3 = exception.
#    "-until menu" = play until the story has run out (after c1.12 today); "-until <beat>" = stop when that beat starts.
xvfb-run -a "$G" -autoplay -speed 8 -mute -wipe -profile bot -until menu -shotdir /tmp/ow-shots -logFile /tmp/ow-bot.log; echo "exit $?"
grep -E "^BEAT|^BOT|Warning|Exception" /tmp/ow-bot.log
for cp in c1.01 c1.07 c1.09; do xvfb-run -a "$G" -autoplay -speed 8 -mute -wipe -profile bot -checkpoint $cp -until menu -logFile /tmp/ow-$cp.log; echo "$cp $?"; done
xvfb-run -a "$G" -autoplay -speed 8 -mute -wipe -profile bot -checkpoint end.1_dinner -logFile /tmp/ow-dinner.log; echo "dinner $?"

# 5. Two players on one machine. The host starts the run by itself when the partner is there (no -mode here).
xvfb-run -a "$G" -coophost -coopport 7777 -profile host -logFile /tmp/ow-host.log &
HOST=$!
xvfb-run -a "$G" -coopjoin 127.0.0.1 -coopport 7777 -profile guest -logFile /tmp/ow-guest.log &
GUEST=$!
sleep 90; kill $GUEST; sleep 15; tail -40 /tmp/ow-host.log; kill $HOST     # the host must say that the partner left and play on
```

Then by hand, with a gamepad only: menu → New Story → c0.01; pause during a cutscene, a repair and a chase; hold [Skip] in c1.07; die and come back; quit and continue; 21:9 window; reduced flicker, hold/toggle and captions on.

Look at these first, because only the real engine can show them:
1. Walls of `World` objects: light layers, no pink material, no light through closed doors.
2. Danny's hands in first person and his body in third person: bind pose, scale, fingers.
3. Porcelain and fur shaders under Vulkan and Direct3D.
4. The opening: jingle, then the loop without a gap at 6.67 s.
5. The end of c1.12: every vending machine stops with its row.
6. Frame time in the food court during the day, with the crowd.
7. Import settings of the audio clips (short ones decompressed, the rest compressed in memory) and the memory they take.

## 5. Open risks

**Not written yet**
- Chapters 2 to 5 and the later endings. After c1.12 the game logs that nothing comes after and returns to the menu.
- Beats for two players. Co-op plays the solo story from c0.01.
- The design moved on while the code was written: new beats (`c1.21`, `c2.21`, `c3.21`, `c4.21`…`c5.21`), `docs/tasarim/09-endings.md` and `StreamingAssets/endings.json` are read by no game code. `Core/Rules.cs`, `UI/Logic/Flow.cs` and the menu windows still follow the older list of endings. The ids c0.01 to c1.12 are the same in both.
- `Audio/VO` is empty. A release build can demand the files with `-needvoice`.
- Made for later chapters and called by nobody so far: `IGame.UseItem`; security cameras and `FogGlass`; most of `IHazards`; `IPlayer.EnterPose`, `ForceCrouch`, `GlassFog`; `IEnemies.PeekyScreen`, `TryJumpscare`; `IUI.Fake`, `ShowNote`; `ICoop.Meet`, `Secret`, `Clues`. They compile and their logic is tested where it is plain, but no scene has used them.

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
- `Modes/Logic/BlockedWords.cs` is based on a word list under CC BY 4.0; the credits need its line (LDNOOBW).

## 6. Numbers worth a second look after the first real playthrough

| what | now | why |
|---|---|---|
| walk / run / crouch | 2.6 / 4.6 / 1.3 m/s, 7 s of running, 9 s to recover | |
| scooter | 6.2 m/s, 3.6 m/s², turns within a radius of 4.4 m at full speed | was as fast as running; a lap is about 86 m, 15 s without a mistake |
| the camera that films Danny | 3.3 m behind, about 1.0 m late when he walks, 1.4 m when he runs | it is somebody, not a spring arm; lower the lag first if players complain |
| Peeky notices | full after 2.4 s in the centre of the view, gone after 9 s | |
| Peeky hunts | 4.9 m/s, slower when close; grab at 1.15 m | a clean run with doors escapes, running straight does not |
| mannequin | 1.15 m per step, starts 0.38 s after it is out of view, view edge +6° | below 0.3 s it feels like cheating |
| death | first look 3.2 s, later 1.4 s; the page goes on by itself after 11 s | |
| the building speaks | every 38 to 95 s, never in danger, speech, hiding poses or cutscenes | |
