# Open work (state of 28 December 2026, gone on with on 1 January 2027)

The work folder outside the repository still exists. `tools/dev/run/` keeps the scripts for building and for test runs; they expect a work folder `/tmp/ow-work` with a Unity copy in it (on this machine a link to the work folder that exists).

## Where each piece of work stands
1. **Alone, the whole night:** played from c0.01 to the menu with all five endings by the automatic player, by two examiners, without picture and sound. EditMode 1976 of 1977 (one skipped) before the changes of the last hour. Section "people who play badly" of the integration notes.
2. **Ten places where a person would give up** (list below): gone through one by one on 1 January, see there.
3. **Pictures of chapters 2 to 5, the endings and the deaths in the running game: never looked at.** The most important open thing.
4. **Night for two.** DONE (1 January, evening), as far as two automatic players on one machine without picture and sound can prove it. Every copy stayed between 1.2 and 1.35 GB from the first minute to the last, no exception in any log of the last round:
   - whole night, clean: both copies to `end.co_two`, 0 errors, twice (34 and 37 game minutes);
   - whole night with lag 200 ms, jitter 60, loss 3 %: both to `end.co_two`, 0 errors; once more with three cut-offs on top: the same;
   - whole night with the guest pulled out 14 and 18 times (5 to 30 s each): the host goes on alone, the guest comes back in the scene the host is in, `end.co_two`, 0 errors on the host. In both runs the last pull-out came so late that the guest was still loading when the host was done; with 6 cut-offs from co2.03 on, last state of the code: both copies to `end.co_two`, 0 errors on the host;
   - the host gone for good in co1.03 and in co3.02: the guest plays the rest alone to `end.co_two`. The guest gone for good in co2.02: the host does the same. The host gone for 20 and 60 s and back (`-continue`): both to `end.co_two`;
   - the three endings: `end.co_two` above, `end.co_one` by the plan `one_hand` (four runs from co3.04 of five; the fifth let go of the hand between two storeys because the word of it came more than 3 s late, now it waits 12 s, two runs since) and by `one_car`, `end.co_none` by the plan `none`.
   - What was in the way, and the rules that follow from it: "The night for two when one of them is missing" in the integration notes. The endless memory was a loop without a frame in co2.02; the NullReference and the 2335 errors were the text of the interface and have not come back.
   - Tests in the Editor: 2016 of 2018. One was a forbidden wait in `CoopNight2.Hoist.cs`, rewritten since (co2.05 to co3.01 played again), the other belongs to the sound: `AHunterIsHeardBeforeHeIsSeen` (-39.4 where less than -42 is wanted, after the change of `AudioLogic.cs` at 21:41).
   The runs belong to several states of the same evening; each failure was repaired and its scene run again, the last clean night was before that last rewriting.
   Open: nobody has played it by hand, with a picture, or over the internet; the three endings `one_*` and `none` were started at co3.04, not at the beginning; the 29 messages "Failed to connect to server" of a guest whose host is gone come from the network package at every attempt.
5. **Weight for phones.** DONE (1 January): `StreamingAssets/sight.json` is new, made from the models of today (8708 things and parts, 949 of them new; no input changed while it ran). The old map left out small and distant things that are in view; the new one aims at them too and shows more. Counted with it: 192 of 240 places inside the budget (80 percent, aim 90), the worst 1.40 times over; in chapters 0 and 1 only 10 of 26 inside, the worst 1.27. With the old map it was 198 of 240, counted twice. STILL OPEN: no number from the engine. **FAULT, repaired on 1 January (not yet seen in the engine): holes in the floor and ceiling of the large halls on phones.** `World/Merged.cs` makes a room lighter as a whole and cuts it into parts afterwards; where two parts stand at different levels a large triangle is drawn by neither. Worked out with the real models: up to 0.9 percent of all directions in `concourse_g`, 1.1 in `concourse_f`. Remedy, now in the code: each part is cut out first and made lighter by itself (0.03 and 0.14 percent left, 1 to 2 percent more triangles). It compiles; it has not run in the engine.
6. **Second phone package.** DONE (1 January), checked by a second person by reading: the icon (an empty third layer is safe, read in the engine's own code), the added shader, the clearing of the key variables. The three `apk_` files in `tools/dev/run` are changed, and `apk_make.sh` does everything from the project to the looked-at package; rehearsed with a stand-in for the Editor, not with the real one. STILL OPEN: not built. First the remedy of point 5. It needs 9.5 GB of free memory and 4.4 GB of disk. Planned at 463 million bytes, limit 480; the moves for two, the stand-ins and the new states of the hands came after that plan and are in it too, so it may come out larger. Whether the Mali-G52 reads wide-range ASTC is likely but not proven; if not, the game unpacks the light maps, which is acceptable for a test. The counter of the package says which.
7. **Hands, stance and clothes of the people** are repaired in the models and never seen inside the mall.

## Where a person would most likely give up
Looked at one by one on 1 January as somebody who plays it for the first time, and played by the automatic player with clumsy habits (never hides, runs, wanders, slow, leaves for the menu, gets caught), without picture and sound.
1. **Small repair games by hand, last inputs of the endings.** DONE in code and logic tests (243 passed): every prompt names the key, the pad button or the touch button by itself; whoever does nothing or the wrong thing gets a stuck hand and a line after 11 s, the next part lit after 20 s; whoever lets go too early hears and feels it; the last inputs of the endings go on alone in the end. Red light: pushing the wrong way answers at once, the line comes after 2.5 s. STILL OPEN: no human hand has tried it, and nobody has judged the pictures.
2. **c3.07 valve.** DONE: the first figure only stands behind him (after 22 s it goes back, so that the next one teaches), only later ones kill. 4 runs: 0, 2, 0, 0 deaths; the two belong to the one who never looks back. 40 s long, 127 s with two deaths.
3. **c5.02 loop.** DONE: a death goes on from the last gate. 2 runs: 65 s with two deaths, 60 s with one.
4. **Repeats.** c4.23: what he has found and how far the evening has come are kept; whoever had everything stood 82 s in an empty salon until somebody came home; now he comes about 15 s after both things have been in the hand, also when they are hung back again (seen in a run that memory cut short after that), and 8 s after he comes back from a death. c3.11: 97 s after a death in its first seconds, 76 s after quitting. c5.07: 43 s for whoever had already turned the handle, the whole 160 s for whoever quits in its first half minute. STILL WEAK: whoever quits while the epilogue runs starts again at the last door (about 40 s and the ending once more, 170 s).
5. **Dark television** (c3.03, c3.04, c3.10 without the fuse). DONE: 86 s with the tape, 97 s and 68 to 82 s, with something happening in the dark (steps, hum, a tube); the longest stretch without anything was 1 s in c3.03 and c3.04.
6. **c4.09 from the roof into the corridor.** DONE, and the real fault found: whoever left his seat went on creeping, and a creeping hand opens a door only a crack; two runs of ten ended there for good. He stands up now. The corridor is a short dead end (dark, a knock on the door, the ladder back up). After it 4 of 4 runs of wanderers went on, and 2 of 2 as far as c5.02. The way from the shops back to the roof is found again (`Nav.TryPath`).
7. **c2.07 for whoever never hides.** DONE: 3 runs (never hides, wanders slowly, looks away), 0 deaths.
8. **Hunters in narrow doorways (c4.06).** DONE: 4 runs, three of them never hide, nobody stuck, no death but the one that was asked for; 17 to 19 s.
9. **Short scares.** PARTLY: c2.08 8 to 35 s, c3.02 9 s, c3.06 10 s, c4.21 10 to 34 s; c2.06 was over in half a second for whoever ran ahead to the escalator or was still upstairs when it began; it lasts at least 9 s now and waits for him (5 runs, 9 to 76 s). Each has its sound near him (2 to 13 m). Whether they frighten, only an ear and an eye can say.
10. **Glimpses.** DONE: `first` 8 of 10 runs of the stretch (before 0 of 5), but not in the whole night (a runner who touches everything), after the last change looked at in 4 of 5; only the one who wanders slowly misses it. The one of `glass` at the washrooms 9 of 11, after the last change (the way to a button no longer counts as busy hands) 4 of 4. STILL OPEN: both never seen in the picture (`fitting_edge` from about (-10, 21.9), `wc_corner`).

**Afterwards:** one whole night from c0.01 to the ending `morning` with the habits runs, meddles, never hides: 74 minutes of the game, 1 death (c4.23), 0 errors. Small changes in c2.06 and c4.23 came after it and were played in stretches. EditMode of Story, Tasks, Minigames and World: 565 of 565.

The lift cabins are both finished: the basement one has its steel lining and its second door (no chrome), the one on C is part of `plant.fbx` with its own light. Not seen in the picture.

## The sound of the whole night (1 January)
Recorded from the running game, without picture, in parts from c0.01 to c5.07 with the automatic player, and measured scene by scene (loudness, side, hunter against what was there before, planned against made tension). Not heard by a human ear. Not recorded: c1.02 to c1.21 after the last changes, c4.08 and the epilogue to the end (the text of the interface stops the run without a screen).

DONE, heard in the recording (loudness over 0.4 s, in LUFS):
- c4.01: the turned-down shutter slammed about 2034 times, now twice. c2.04: its slats sounded 533 times, now 3.
- c4.07: the officers' lines stood 4 above the noise, now about 10. The shutter far away -39, now about -34.
- c5.03: the glass floor was quieter than the steps before it (-20 to -27), now -15.5, the loudest moment of the night. New version of `glass_shatter`, and it is no longer taken away with the other sounds.
- c5.05: the applause he stands in was taken away together with the building (-40), now -25 to -28; the single hands at the end -31; `applause_to_one` -34, now -23; the camera going off -34, now -22.
- Hunters are heard further off (44 m). Rise above what was there: c2.05 2 to 4-7 dB, c2.22 2 to 6-8 dB. Side and behind are right wherever they could be measured.
- Sounds with a place that could not be heard from it (`body_fall`, `cam_rec`, `ui_` at a place) are heard. Music by day is a little quieter (not enough, see below).
- After closing a task is no reward: `ui_objective_night`, `ui_objective_done_night` (pencil or chalk and a low note, no resolved fifth).

DONE in code, NOT recorded afterwards: `peeky_stitch` and `peeky_hum` further and louder, `doll_jingle` louder (faint in c4.04 and c4.05 before). `clap` is in the recording of c5.05.

WEAK: the order of planned and made tension did not get better by these repairs (rough measure). Flat: c2.10 and c4.24 (planned 8, not one sound of a hunter; the automatic player is through in 17 and 47 s), c2.01, c2.02, c5.01. c2.06 and c2.08 last 7 s. In c3.21 and c4.04 the hunter rises only about 1 dB. Nobody has judged by ear whether anything sounds like a toy.

Asked of whoever works in `Story/Chapters`:
- `Ch3.Chapel.cs`, `ChapelSetup`: a figure from before (`bulb_one`, Stalker) follows him into the chapel and scrapes to within 3 m; the beat sheet says "none, ever". Add `G.Enemies?.CalmAll();` after `Below(...)` and look whether it still has to walk in c3.06.
- `Ch2.First.cs`, `FirstSound`, last case: the first scrape is 32 m away. Put it about 14 m from him towards `food_center`, volume .5 to .7.
- `Ch4b.Help.cs`, the ten seconds of chain: `c.Mute(.75f, 1.2f);` before the loop, let go after the padlock; the noise of the building comes back over the chain.
- `Reels.cs`, jingle in the shaft: was .45; listen again first, the sound itself is louder now.
- c2.10 and c4.24: with somebody who takes his time, are the engine, the lens, the scrape and his car heard at all?

## The sound of the whole night, checked by a second person (1 January, evening): DONE, with corrections
Recorded again from the running game at normal speed, without picture: c1.02 to c1.12; c1.12 to the menu in one go with nine deaths (59 minutes); all five endings. The long run was made before the last three repairs (bare tone, scrapes, deeper ducking); those were recorded in c2.02, c2.08, c3.05 to c3.07, c3.21, c4.07 and end.7 only. Automatic player; no human ear has judged it. Loudness in LUFS, true peak in dBTP.

Not true as it was written, repaired and measured again:
- "The day is no longer louder than the night": day -21.2, chapter 2 -24 to -31. Day music and crowd lowered (`AudioDirector.ByDay`), day now -24.5; the night in one go -25.1.
- Fit for streams: in the worst mix of the game's own loud sounds the limiter let +0.06 dBTP through. It now looks between the samples too: -1.02. Highest in the recordings -1.6.
- `end.7_take_his_hand` had never been recorded: 38 s of digital zero in pieces while Peeky sits beside him. The bare tone of a room now never goes out altogether (-53). No zero left.
- Mono did not exist. Option `Mono` under sound, recorded: difference of the two sides 31 dB under the sum (8 dB without it). What is left is the room's echo, which the engine adds behind our filter; the limiter does not see it either.
- "Writes down the sounds that matter": nothing was written for the hummed notes, the thread, breathing close by, steps overhead, the servo, turning heads, keys, a buzzing phone, the screaming machines, the whispered name, the doll's tune. Written now; the same words never stand there twice.
- The slider for menus did nothing while the game was paused. It works at once.
- Scrapes and his steps carry further, and the building ducks deeper for them. Rise above what was there: c3.21 0.2 to 2.7 dB, c3.07 3.4 to 4.2.

True as written: c5.03 (-14.7 with the new glass), c4.01 slam, c3.05 without any hunter. All 740 sound names in code and story have a recording; `guard_mumble` falls back to the whistle on purpose; no file is silent. Volume sliders work (recorded with master at half and voices at zero).

Voices: 312 of 935 lines given to a speech recogniser. It found single short words, no sentence. Twelve persons told apart by measurement in 97 % (Danny at seven 60 %, taken for the other child). Danny's six feelings 75 %; afraid only 50 %, taken for spent or shouting. The others have hardly more than one feeling each.

WEAK: c2.02 first scrape rises only 0.7 dB at 14 m; his soft steps (c3.09, c4.21) 0.5 to 0.7; c2.08 before the death and c4.07 are very quiet (-40, -37).

Asked of whoever works in `Story/Chapters`: `Ch2.First.cs`, `FirstSound`: volume .6 to .95. `Endings.TakeHisHand.cs`, part C: once he sits, let the house come back (state `Led` or `Dormant` instead of `Display`); "nobody minds" is played in the same emptiness as danger.

## The other ways to play, and the frame around the game (1 January)
Played by the automatic player without picture and sound, from the menu to the menu. `-walk first,settings,pages,story,practice,run,continue,again,wipe,hurt` makes it press the lines of the menu itself (`UI/Service/UIService.Walk.cs`; exit 0 good, 2 wrong or stuck, 3 exception). `-wipe` keeps `settings.json`.

DONE, each with a run that ended with 0 and without errors:
- First start, all 64 settings on 7 tabs (each one changed, put back, on the disk), every page of the menu, pause, back to the checkpoint, quit, Continue.
- Story from the first scene to the menu on Viewer with the morning (5 deaths).
- Against the clock from the menu to the menu: Creator with the red light (2333 s of the game, 3 deaths), Lost with the morning (2588 s, 12 deaths). The card, the table and the ending are kept, the saved night is not touched, the run does not count as a night.
- A damaged save with an older one behind it goes on from the older one; with nothing behind it a new night starts. Both are said.
- A second night on Lost, in two parts: from the first scene to c3.07, and from c3.08 to the menu with the red light (2 deaths). c3.07 itself: see WEAK.
- After an ending: Continue offers a chapter of the same night, New Game begins another night that knows of the first, and "wipe" takes all memory and leaves the save and the settings.
- Practice of chapter 2: ends with the card and goes back to the menu.

FAULTS found and repaired:
- **c2.21, the backpack could not be taken** from some places at the sofa: its own body counted as a wall before his hand (`Player/WaySpots.cs`). Two of five starts stood there for good; after it the same seeds go on. Concerned every thing of the night that has a body and no spot of its own.
- **Runs without a screen broke off in thumbnails, in c4.08, in the epilogue and in co3.05** with the text error. Without a graphics device no font has a texture, and only panels with a picture of their own are drawn. No player can meet it. Such panels stay undrawn there (`UIService.Panel`, `Endings.Stage.cs`).
- **A damaged save was announced where nobody could see it** (a toast behind the menu), and it said an older one had been loaded when there was none. Now a page that waits for OK, and a text for each case. The warning about little memory on phones had the same fault.
- **c3.07 on Lost in a second night:** the engine wanted eight seconds twice, with the valve in between and the whole hall awake; 45 deaths and no way out. On Lost it starts at the first full try now.
- The help, the foot and the notes of the menus grow with the text size; the foot names the pad buttons when a pad is in his hands. A frame limit of 1 to 29 did nothing and is gone. Push-to-talk was promised and had nothing behind it: gone. Votes for co1.03 and co1.04 are gone for the same reason.
- "New Game" after an ending says that it will not be the same night. A run against the clock no longer makes the next story a second night.

Checked by a second person (1 January, late evening), as somebody without patience. New part `mash` (`UI/Service/UIService.Mash.cs`, `-walk first,mash -presses 800 -seed 3`): keyboard and controller without thinking, the controller pulled out, a death at any moment; every 50 presses it must find back to the menu, and Continue must go on where the save stands. 3900 presses from six seeds ended with 0; two more runs stopped through faults of the test itself and passed when repeated. Repaired:
- **A window drawn to another size jumped back** when VSync or the frame limit was changed. Only mode and resolution touch the window now; Alt+Enter is taken over into the settings (`SettingsService.Rate`, `Window`, `Follow`).
- **Started twice, both copies wrote into the same saves.** The second one says "The game is already open in another window." and goes, and writes nothing (`open.lock`, `GameState.Alone`). Started while the first is still closing, it waits up to five seconds and goes on. Both seen with two processes.
- **The controller pulled out during a death or behind the black:** nothing stopped afterwards, and the text said "Paused" all the same. It stops as soon as he could play again, and the keys are named from then on. Stopped 18 times of 18 in the four runs that counted them.
- **Pause could be put on another key**, and then Escape and Start no longer led out of the menus. Both are fixed now; an old `bindings.json` that says otherwise is ignored there.
- While the picture goes dark after Continue or New Game, no other line of the menu can be chosen any more (wipe, a room for two).
- Memory that was not on the disk yet is written when the game closes. "From where?" says that later chapters are lost; the wipe says that the best times go too.
- Held as it was: saves of 26 and 28 December (version 1 and 2) go on; killed four times at random moments and continued each time (the save stood at the first checkpoint every time).

NOT PROVEN by this check: a real window at 21:9 and 4:3 and Alt+Enter (only the numbers of `ScreenShape` are tested; the player ran without a window); a real controller; the second start on Windows.

NOT PROVEN: no picture of any of these pages after the changes; no human hand; the connection to a real chat (only its rules are tested); the card and the feed as somebody who streams sees them.

WEAK: whoever quits while the epilogue runs starts again at the last door (point 4 above). c3.07 on Lost is uneven for the automatic player: 0 and 8 deaths, and 12 without getting through before the time was up, in three second nights (the third start went through at the first try when it was repeated); 4 and 0 in two first ones. Every attempt after a death is harder than the first: the first figure no longer only teaches, they kill from the fuel on, and Lost keeps nothing. It may be a place to give up. Proposal for `Ch3.Engine.cs`, `StartIt`: `c.ByDiff(.85f, 1.05f, 1.15f)` instead of `1.25f`; not tried.

## Tests to run
- EditMode, new: `AudioLogicTests` (`NothingBetweenTheSamplesIsLouderThanTheLimit`, `OneEarHearsEverything`, `WhatOnlyTheEarWasToldIsWrittenDown`, `TheDayLeavesRoomForTheNight`, `TheQuietIsNeverABrokenConnection`), `CaptionsCount`; settings page with the new row `Mono`. Outside the engine: Audio 46, Core 383, UI 69 passed, 0 failed; 65 need the engine.
- PlayMode: `WalkTests` (new: every page of the menu answers; a new night, a pause and back to it on all three difficulties; a practised chapter ends where it began). EditMode: `UILogicTests`, `ModesLogicTests`, `RunRulesTests`, `SaveTests`, `NightJobsTests`. Outside the engine: UI 79, Modes 189, Core 435, Tasks 31 passed; 4 need the engine and have not run.
- EditMode: `AudioLogicTests` (4 need the engine), `NightThingsTests.WhenItLiesOnTheFloorItIsQuiet`, `WorldLogicTests` (penned vacuums). Outside the engine: Audio 41, Core 383, World 64 passed, 0 failed; 119 need the engine and have not run.
- PlayMode: `WalkTests.AnImpatientHandBreaksNothing` (new, three seeds). EditMode: `SaveTests` (new: `WhoeverIsShutWritesNothing`, `TheWayOutStaysWhereItIs`). Outside the engine: Core 437, UI 79, Modes 189 passed; 3 of Core need the engine.
- By hand with a screen: draw the window to 21:9 and 4:3, change VSync, Alt+Enter, start again; start the game twice (Windows too).
- PlayMode: shutters turned down by the dial and run by motor (one slam, slats once), section switches (`NightWork`), penned vacuums, glass floor and applause in c5.03 to c5.05.
- The asset catalog must be made anew: two new sounds (`ui_objective_night`, `ui_objective_done_night`), and the old menu columns leave it.
- EditMode, new or changed: `CatalogTests.NoThingHidesARoom`, `AudioLogicTests` (`MuteBook` with `Spared`), `TierTests`, `NobodyAsksForTheOldMenuColumns`, line tests (`ui_credits_*`). Outside the engine: Audio 46 passed, 4 need the engine; `NoThingHidesARoom` needs the engine. By ear: `end.7_take_his_hand` after he sits down. In a finished build: `THIRD-PARTY.txt` lies in `StreamingAssets`.

## After that
Whole EditMode and PlayMode suites once; release builds for Windows and Linux; frame rate on a real graphics card; release signing key (kept outside the repository); text of the pull request. iPhone needs a Mac and an Apple account.

## Small things that were left over (1 January, night)
DONE, each with its proof:
- **Pictures with the people of today**, each looked at: the three thumbnails (`ui_gallery_*`, without the bag at home), "Posted" with both stock pictures, the fifteen pictures of whoever stands on the eighth place of the menu (the whole menu looked at with `menu_shot.py`: no seam), his poster, the picture on the laptop, the sheet MISSING. The figures on places 1 to 7 had not changed.
- **Store pictures** `docs/store/key_wide.png` (2560x1440) and `key_square.png` (1024x1024) made anew and looked at: Danny of today in front of the window; he in the dark with one red point and the edge of the light, no lit plush face any more. `key_grade.py` holds the new numbers, `key_join.py` joins the strips of the large one.
- **Licences.** 51 sources, licences and fonts of `docs/tech/credits-*.md` looked for in the game: 42 were missing, now 0 (`python3 tools/dev/licences.py --check`). The rolling credits name the word list (Shutterstock, CC BY 4.0, shortened) and all the others; every name and the full texts stand in `StreamingAssets/THIRD-PARTY.txt`, which goes into every build. `tools/dev/licences.py` writes it again. 2886 lines checked, 0 wrong.
- **The name `generator`** for a room and for a machine: solved in the code before, read in the catalogs of both Unity copies (two different models). New test `CatalogTests.NoThingHidesARoom`.
- **07-owner-notes-check, rows 22, 35, 36:** nothing is missing any more; rows put right.
- **Work paths** of 21 files in `tools` point to `/tmp/ow-work`; `check_layout.py` and `lighting/stage.py` had taken an old plan of 27 December, now they take the plan of the game (16265 things checked, 0 wrong).
- **`architecture.md`**, line 5. **`Tiers.cs`**: `TextureMax` is read by no code, `Crowd` only on a phone; the comments say so.
- **Old menu columns** (`Art/UI/menu_col_*`, 26 pictures, 7 MB) are left out of the catalog, so no build carries them. `menu_cut.py` would have overwritten `menu_window.jpg` with the old menu; it makes only the plinths of the endings now.
- **Sign** AUTHORIZED STAFF ONLY: picture made anew; nothing else on the sheet changed.
- **Take His Hand, part C:** once he sits, the house comes back. `c.Mute(-1f)` means: he is there and takes no sound away (`MuteBook.Spared`); he stays where and how he is. To be heard.

Files nothing asks for: `python3 tools/dev/unused.py` (175 files, 29 MB, with the menu columns). For the lead to decide, none was deleted:
- hands `T_<Danny|Zoe>[_FP]_Head/Hands_<cut|plaster|plaster_dirty|gloves|gloves_spot>…`, 44 pictures, 15 MB. Danny's cut and bandage are drawn by `DannyHand.cs` in another way, so his `cut` and `plaster` can go; whether Zoe's hand shows a cut in the night for two was not looked at. **The gloves and the stitch are a gap:** in the night for two `night.Marked` counts band, glove and stitch and says them, and nobody can see them on the friend.
- sounds that document 16 asks for and no code plays: `friend_wake`, `clap_second`, `hoist_wheel_loop`, `hoist_wheel_heavy_loop`, `hoist_brake_click`, `hoist_brake_off`, `hoist_rope_hand_1..3`.
- other sounds without a caller: `keypad_ok`, `keypad_error`, `pa_chime`, `pa_chime_wrong`, `pa_dead_air_loop`, `cam_focus`, `cam_glitch`, `cam_battery_low`, `cctv_pan`, `elec_arc`, `elec_panel_loop`, `flash_flicker`, `thunder`, `siren_far`, `kids_far`, `claw_*`, `wire_*`, `valve_lock`, `tv_off`, `vhs_rewind_loop`, `time_rewind`, `zoe_gasp`, `jackinbox`, `toy_*`, `balloon_*`, `plastic_fold`, `pose_release`, `cross_*`, `drum_roll_loop`, `laptop_shut`, `fork_down`, `brass_ring`, `ui_countdown`, `ui_pedestal`, `ui_save`, `ui_viewer_*`.
- `Art/Textures/tilegrime_*`, `tilesmall_*`, `Art/UI/ui_reflection.png`; the lists `Human_Anims*.json` and `Audio/VO/durations.json` are for the tools; `tools/blender/chars_humans/menu_danny.py` belongs to the old menu; `tools/dev/dev` is a link to its own folder.

## Waiting for the owner
Test of the first package on a Redmi 12 (two pictures of the counter, heat, memory size); opinion on the crackling voices; repository public or private; video of the mannequins; a test of the night for two with a second person.

## Seen in the first pictures of chapter 2 (1 January), to be repaired or explained
- `c2.02` (pictures 016 to 018 of `a2_01`) and `c2.06`: round white balls of glow hang in the air by the escalator and by the EXIT sign, far brighter than anything around them, with the power off. A lamp halo that the torch lights up, or one that stays when the lamp is out? EXPLAINED (21:30): the glass of the escalator and the rails gives a number without end where a lamp stands in it, and the glow spreads it. `OneWatchingGlass.shader`, last line of `GlassFragment`; remedy proven in the picture of c2.04 in the test copy (before a third of the picture white, after it clear), not yet in the project: the exact lines are in `see/ulpatch.py` and in the report of the picture team.
- `c2.21` (picture 014): the upper left of the picture is burnt to plain white. EXPLAINED: the same glass.
- `c2.21` (picture 013): the backpack is plain white in the torch; no cloth, no seams, no colour.
- `c2.04` (crank, breaker map in the right hand): the fingers stay spread and the thing floats on the open palm. The hand must close round the crank and hold the paper between thumb and fingers.
- `c2.04` toy shop shelf: the window of every "Little Echo" box is an empty beige square. A doll's face must be seen through it, or the boxes must be meant to be empty and the story say so.
- Everywhere, torch on a surface nearer than about 1.5 m (crank plate `c2.04`, toy shelf, toilet door `c2.22`): the middle burns to plain white and eats the writing. The near end of the torch must be held back so that the plate can be read. EXPLAINED: `Player/Torch.cs`, `Power` 34 with plain fall-off and one fixed exposure; request: dim by the distance the beam travels, `Mathf.Lerp(.06f, 1, Mathf.InverseLerp(.5f, 4f, distance))`.
- `c2.05`: the automatic player stares at the high voltage sign for ten seconds; what does a person see there, and can he tell what to do? EXPLAINED: the fuse game is open, but built inside the wall, and the closed door stands in front of it; the same in c2.07 and c2.09. `MinigameHub.Open`: the ray starts too near to the wall.
- `c4.01`: two captions for sounds lie on top of each other ([breaker trips] and [shutter rattling]).
- Sign `AUTHORISED STAFF ONLY` (`tools/blender/props/make_prints.py` line 155): the mall is American, so AUTHORIZED.
- Sound requests 1 to 3 of the sound team (chapel calm, first scrape at 14 m, quiet under the chain) are in the code since 1 January 18:00; to be heard in `c3.06`, `c2.02`, `c4.07`.
- Creature in the torch (1 January 20:00; `d3/e010` c3.07, `d4/e003` to `e006` c3.02): chin, chest and sleeve burn to plain white and pink, the fur is gone, and fully lit he looks like a plush toy. In `sc2_08/e002` (c2.08, behind glass, only the face in red) he is at his best. Near and lit from below must stay under white and keep the fur; the rest of him belongs in the dark.
- `c3.02` e001, `c3.07` e001, `c3.09` d5: a big reddish rag with a torn edge covers the lower half of the picture. Probably his own jacket seen from inside when the camera looks back or he crouches. Find out if a player can see it; if so, hide that part. EXPLAINED: no fault of the game. The pictures named `e...he` and `e...figure` are turned towards what stands near him without turning him, so one looks back over his own body. No picture from his own eyes shows it in the scenes looked at.
- `c2.08` (e002): two sound captions lie on each other ([camera lens focusing] and [finger tapping glass]), as in `c4.01`. One rule for all: one under the other.
- `c2.09`: torch on the ceiling is a hard white disc.
- Done 1 January 20:00, to be heard or played: `FirstSound` volume .95; engine noise on Lost 1.15 (`Ch3.Engine.cs`); AUTHORIZED in `make_prints.py` (the picture of the sign must be made anew). `Endings.TakeHisHand.cs` part C: done, see "Small things that were left over".
