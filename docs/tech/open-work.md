# Open work (state of 28 December 2026, gone on with on 1 January 2027)

The work folder outside the repository still exists. `tools/dev/run/` keeps the scripts for building and for test runs; they expect a work folder `/tmp/ow-work` with a Unity copy in it (on this machine a link to the work folder that exists).

## Where each piece of work stands
1. **Alone, the whole night:** played from c0.01 to the menu with all five endings by the automatic player, by two examiners, without picture and sound. EditMode 1976 of 1977 (one skipped) before the changes of the last hour. Section "people who play badly" of the integration notes.
2. **Ten places where a person would give up** (list below): gone through one by one on 1 January, see there.
3. **Pictures of chapters 2 to 5, the endings and the deaths in the running game.** DONE (2 January, 4:45): every scene c2.01 to c5.07, the side scenes c2.90 and c4.90, four endings to their end, Viral up to its third camera (the graphics driver of this machine fails there, five runs), and all eight deaths photographed in the running player (software drawing, middle quality) and every picture looked at by the one who took it. Flat pictures `go/see/shots/<scene>_<n>.jpg`, sheets `go/see/sheets`, judgement scene by scene with cause and weight in `go/see/faults.md`, at its end how to take more. The player is of 1 January, 17:23: whatever was repaired later is NOT in these pictures. STILL OPEN: the last part of Viral; no glimpse recognised in any picture; death 1 shows five seconds of empty hall over his shoulder, death 2 is lit like noon (`Deaths/Death2.cs` touches no lamp), deaths 6 and 8 see below; c4.22 shows neither plates nor table, headphones before the eyes there too; c4.23 under the dryer shows only cloth for 90 s; no graphics card has drawn it; c5.06 is over in 5 s for somebody who walks straight; glimpses see point 10 below and `faults.md`.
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
5. **Weight for phones.** DONE (1 January): `StreamingAssets/sight.json` is new, made from the models of today (8708 things and parts, 949 of them new; no input changed while it ran). The old map left out small and distant things that are in view; the new one aims at them too and shows more. Counted with it: 192 of 240 places inside the budget (80 percent, aim 90), the worst 1.40 times over; in chapters 0 and 1 only 10 of 26 inside, the worst 1.27. With the old map it was 198 of 240, counted twice. STILL OPEN: no number from the engine. **FAULT, repaired on 1 January (not yet seen in the engine): holes in the floor and ceiling of the large halls on phones.** `World/Merged.cs` makes a room lighter as a whole and cuts it into parts afterwards; where two parts stand at different levels a large triangle is drawn by neither. Worked out with the real models: up to 0.9 percent of all directions in `concourse_g`, 1.1 in `concourse_f`. Remedy, now in the code: each part is cut out first and made lighter by itself (0.03 and 0.14 percent left, 1 to 2 percent more triangles). It compiles; it has not run in the engine. Made once more on 2 January from the models of that day: equal in every value, so the file was left as it is.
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
- From the last judge: EditMode `UI` and `Story` (captions, endings, lines); then pictures of c5.03 and Morning at text size 100 and 200 percent: two sound captions at once must not touch and must have their dark ground, and no task may stand over an ending. A line at the bottom without a speaker must stand in its row with a dark ground. A start directly at `end.4` and a load at `end.6` must show no task either.

## Who does what now (1 January, 23:20)
**THE OWNER, 2 January, 17:20: one and a half to two hours are enough if the game is good (decision 21). STOP ADDING. Deep teams: finish and prove the scene in your hands, begin no new one, write your report. first:check and see:judge: do not ask for length; cut filler, repair faults, and check that no text in the game or the menu promises two to three hours.**
So that nobody repairs the same place twice. Points are those of "From the last judge".
- **Picture team (see:fix):** points 2, 7, 8, 9, the burnt washroom c2.22, `lighting.json` as a whole, the headphones before the eyes in c5.03, and everything in `faults.md` that is not named below. It also builds and looks at what the others below have written (sky, hands).
- **Sky team (night:sky):** points 5 and 6: sky, roof, forecourt, morning. In `lighting.json` only the states and beats of roof, forecourt, `c5.07` and `end.*`.
- **Hands team (night:hands):** points 11, 13 and 14.
- **Length teams (night:two, night:three, night:four):** point 4 and 10, chapter by chapter, in `Story/Chapters/Ch1*, Ch2*`, `Ch3*`, `Ch4*, Ch5*`.
- **Creature team (creature):** the skin of Peeky (`Art/Chars/Monsters/Peeky`, textures and, if needed, the surface of the model), so that even in full light he is no plush toy. The light on him stays with the picture team (point 7). **DONE (2 January), seen only in Blender, never in the engine.**
  - New: the six worn maps (`peeky_fur_*`, `peeky_parts_*`; the `_1996` ones are untouched), `Peeky.fbx` (only scratches and a crack on the two lenses added, 870 triangles; rig, weights, UVs and shapes are the same numbers as before), vertex colour A = the length of the fur in 1996, `_FurNew` in `OwChar.hlsl` and the four shaders, set in `Dress.cs`. Model, shader and `Dress.cs` belong together: with only one of them the Peeky of 1996 gets the wrong fur.
  - Picture team, please look at: (1) does the shader compile, and is he unchanged by day and in 1996 (chapter 1, tapes); (2) full light: `d3/e010`, `d4/e003` to `e006`, c3.09, death 3, `e_viralr/014`, `sc5_05`; the bald face, belly and knees are the lightest places and will burn first in the torch at arm's length; (3) the fur is about half as bright as it was (mean albedo about a half), so scenes lit for the yellow one may now lose him in the dark: give him a rim of light, do not brighten the maps; (4) the crack in his right eye and the scratches: too bright or flickering at a distance?; (5) the open seam at his right armpit, where the lacquered shoulder of the mannequin shows, when he lifts the arm.
  - Again: `build_peeky.py worn`, then `peeky_export.py mesh check` (`OW_OUT` = another folder to try it out). What he looks like is in `peeky_age.py`.
- **Seen on 2 January, 07:55, in the first pictures of the new build (picture team, before the judge):** (1) n_d1 e005, e006, before that h3_07 e001, h4_03 e002: his own jacket, a red torn sheet, covers up to half of the view while he looks down or turns. Heaviest fault left in the picture. (2) c4.21 (m_d6): nearly every picture is black, he and the bedroom cannot be made out at 1 to 3 m; a night lamp or a lit door gap has to draw his outline. (3) The worn Peeky is right, frightening with the red light inside (n_d1 e009); where no lamp stands behind him he is a hole in the picture: a thin edge of light, never more light from the front. (4) n_d1 002 to 005: the torch still burns white on the wall beside it. **All four DONE, seen later:** own jacket (`u_c5_02`, `r_c5_03`), c4.21 (`t_c4_21`), torch (`u_c2_08`).
- **Seen on 2 January, 09:10:** death 3 in c3.07 with the new skin is the best picture of the game (m_d3 e011 to e017): leave it. c5.02 and c5.03 (m_d8): the jacket again before the eyes (e002, e018, e020, e022), the headphones again in c5.03 (013; `DannyBody` takes them away in later code: confirm by picture). Bedside lamps in the night for two now burn on their own power (`OwnPower`, nights 1 and 3), not yet played.
- **Seen on 2 January, 10:10 (p_*):** c5.03 with the headphones gone is superb (p_c5_03 e004). c4.21 (p_d6): the torch helps on the boards, but he himself is still only a red ear in the black (e001, e003), and the stretch after it is black. c5.04 001/007: what fills the view at 0:47? c4.22: the attendant stands with his face between two posts, the eight plates are not seen. **DONE, seen:** c4.21 (`t_c4_21` 003, e001), c5.04 (it was his own jacket), c4.22 (`s_c4_22`: what makes the noise, a small lamp on it, the plates on the floor).
- **Seen on 2 January, 10:30 (p_c2_22):** the washroom with his mirror image is very strong (004 to 006), the usher before screen 2 too (025). Faults: (1) c2.22 in the cubicle, 007 to 012: 75 seconds of plain black, the view stands on a bare wall. The gap under the door with the lamp going on and off and the two worn shoes IS this scene: the view in `hide_stall_w` has to rest on the gap, and the light must come through it. (2) From c2.07 on he carries a lit white slab in the left hand (left half a strip of coloured shop names, right half empty; the map with wrong texture coordinates, and far too bright?) and the box SIX CARTRIDGE FUSES in the right one, for minutes, through c2.23, c2.08, c2.09, in place of the torch. The map belongs in the hand only while he reads it, the fuses in the bag after they were taken; the right hand is for the torch. (3) c2.09 028 to 034: for over a minute the view stands on the same wall with the reddish spot of the projector; is this the place where one waits, and is there something to see? **DONE, seen:** (1) `w_wash`, (2) the slab was the telephone without a picture, it wore the sheet of all shop signs; the fuses go into the bag after 4 s (`t_c2_07`), (3) `r_c2_09`.
- **Seen on 2 January, 11:50 (r_*):** c5.03 over him (e005), c2.05 the crouched figure (010), c2.09 the empty house with the film (004 to 008), c2.04: very strong. Left: c4.21 still hardly shows him (e001: a red ear; e004, e007: plain black, e016 and e019 in the death too); c3.06 003 black brick; c3.21 006; c5.05 002, 004: the view stands on a wall edge with two claw hands at both sides and the call from his mother before it; c4.22 the door stands with the ray on the floor, the plates are not in the picture (may be the idle player). c2.04 006: the dolls' boxes too bright still, acceptable. **DONE, seen:** c4.21, c5.05 (`t_c5_05`), c4.22. **Left:** c3.21 006 very dark, the ring on the chain is only glimpsed.
- **first:measure DONE (2 January):** habit, five nights, table and the list of scenes that fall short: section "First-time player".
- **Seen on 2 January, 14:30 (u_*):** c4.21 with the lamp behind him, c5.05 with him behind the telephone, c3.09 012 (APPLAUSE, he before the lens) and deaths 2, 4, 5: strong. c2.22: the gap under the cubicle door is right now, but in all 50 pictures of u_wash and u_wash2 NO SHOES are seen, with the caption "Please be leaving" up: either he never stands there, or outside the picture. That is the heart of the scene; find out where he is. Death 2: the white seam of his hood in the lower middle hides what he does with the tape for five pictures. **DONE, seen (`w_wash` 023 to 029):** he stood at the tap beside the gap. He comes to the place one can see from the cubicle first, stands there, and at the end both shoes are black in the lit gap. Death 2 (`w_d2` e006 to e013): the camera looks down to him, tape and eyes are in the picture, and the room is dark. The cause was general: `Hush` left single ceiling lamps at full power, see the integration notes.
- **Seen on 2 January, 15:50:** the shoes under the cubicle door are in the picture now (v_wash 027 to 036): DONE. Death 2 with the seam gone and his eyes on the lens (w_d2): strong, DONE. Still to look at: c4.07 before the shop window while the police talk is fine.
- **Voices:** `tools/voices/make.py` makes EVERY line again when its own code or `voices.json` changes (954 files, 28 MB, 2 January 14:3x). Do not touch these files for a few new lines; new lines alone are made by themselves.
- **Seen on 2 January, 18:35 (w_d3, w_d6, x_c1_02):** death 3 with the mirror, c4.21 e006 in the doorway: very strong. Left: (1) c4.21 e006: three sound captions lie across his eyes at two metres; what he himself does at under four metres belongs above his head or beside it, never on his face. (2) Death 6, e010 to e020: still nearly black from the pull to the nails; one edge of light on his hands and on the bed edge. (3) deep:four reports FOUR failing tests in Core (453 passed) that were there before it: whoever checks last finds out which, and repairs the cause.
- **First-time player (first:measure, then deep:two, deep:three, deep:four, first:check):** how long a person needs, and depth for the scenes that fall short. They own `Story/Chapters/Ch1*` to `Ch5*` for new content from now on; the picture team keeps light, deaths and bodies.
- **Play team (play:break):** breaks and repairs what stands; leaves staging and length to the teams above.
Read a file again right before each edit; the type check must be clean after every edit, because the others build from the same folder.

## Sky, roof, forecourt, morning (2 January): DONE in code and models, NOT seen in the engine
Points 5 and 6 of the last judge. How it works: integration notes, section 5, "The sky".
- **Sky:** half sphere with cloud, glow of the town, outline of trees and roofs, mast with a slow red lamp; colours from the state (`sky.dome`, `sky.later`). Inside the house only through doors and glass roof, otherwise black.
- **Lot (`night_view`, 57,500 triangles, lighter copy 44,300, before 40,600):** wet paving with joints and a dry strip under the canopy, puddles, tar seams, cracks, worn lines, trees and four lit windows, the back of MERRYFIELD on its frame. Wet ground mirrors the sky.
- **Light:** `lot_lamp` .15 in end.3 to end.6, new lamp `doors_rim` (an edge for whoever stands in the doorway), `doors_back` in *The Red Light* before Gary comes in and stronger when Danny turns to the lens; new state `midnight` for end.3.
- **Morning:** the lens a metre nearer and half a metre to the right; the first grey and then yellow come while the scene runs; she steps to his side before the coat; the black at the end about 6 s shorter.
- **c4.09:** the packet in his hand between two things out of the bag, his eyes go over the wall, his lamp is off and the telephone lies beside him. **c4.10:** after the black of the hour the sky is greyer.

Proof: pictures from Blender at the true places of the cameras, with the same formula for the sky and the lamps of `lighting.json` (seat and edge of the roof, lens of Morning, Red Light, midnight), each looked at; shaders through the offline compiler; `SkyTests` (5 new), World 142 of 142, Story 161 of 161; `lighting/check.py` 6973 checks, 0 wrong. Played without pictures: c4.09 to c5.01 (exit 0), c5.07 to the end of *The Red Light* (0 errors), *Morning* (117 s, 0 errors).
Weak: balance of sky and lamps inside the engine is calculated, not seen; the view up through the glass roof, the day, and the cost of the shader on a phone were not checked. The player used for the runs had the old models and no sky, so it proves the scenes, not the picture.

## Length and grip, chapter 3 (2 January)
DONE in code, played by the automatic player without picture and sound. Nobody has seen or felt it yet.

| Scene | Planned | Straight, before | Straight, after | What stands in the way now |
|---|---|---|---|---|
| c3.01 | 150 | 66 | 28 (from the foot of the stairs) | untouched |
| c3.02 | 270 | 11 | 28 to 41; slow and wandering on Lost 267 | the second row closes under the lamp; light out and look away; then somebody counts him |
| c3.03 | 210 | 99 | 94 to 103 | untouched |
| c3.21 | 150 | 39 | 53 to 74; with leaving and coming back 102 to 121 | the can is inside the trailer; two feet under the door |
| c3.04 | 150 | 107 | 106 to 110 | untouched |
| c3.05 | 150 | 51 | 53 to 59 | untouched, no threat ever |
| c3.06 | 60 | 18 | 12 to 16 | the steps go ahead to the lift |
| c3.07 | 210 | 65 | 66 to 79 | untouched |
| c3.08 | 90 | 12 | 33 and 47 in the last state (20 before the last repair); slow 61, wandering 72 | lamps one by one, a hand in the strap, two in the studio door |
| c3.09 | 180 | 79 | 85 to 88 | untouched |
| c3.10 | 150 | 76 | 80 to 82 | untouched |
| c3.11 | 30 | 56 | 70 to 109 | untouched |

Where: `Ch3.Gaps.cs` (new), `Ch3.Store.cs`, `Ch3.Dock.cs`, `Ch3.Chapel.cs`, `Ch3.Engine.cs`; 19 new lines in `ch3.json`, 7 of them with crackle voice. `StoreGapTests` holds the widths: shut is narrower than he is, opened is wider, the west wall stays free. The automatic player knows the answer at once, so a person is slower in c3.02, c3.21 and c3.08; how much, nobody knows.

Before: one straight whole night. After: four straight runs of the chapter in a row (two of them running; the last one in the last state of the code: 763 s from the foot of the stairs to c4.01, before about 640 for the same stretch). All ended with 0 and without errors, 0 deaths. Further runs: chapter on Lost, slow and wandering, 9 deaths, 3 of them in c3.02 and 5 in c3.07, went on to the end; after that the first walker in c3.02 only comes and stands there, and a dead man gets 20 s of peace: the scene alone on Lost, slow and wandering, 0 deaths. Chapter with `caught,leaves`: 17 deaths, most of them on purpose, and leaving and continuing in the middle, to the end. c3.21 with `never,leaves,wanders` on Viewer stalled once: the automatic player kept "look back" pressed after the chain; repaired in `Core/AutoplayBot.cs`, same run again ended with 0. c3.21 slow on Lost 89 s, c3.02 with `never,fumbles` on Viewer 35 s, both without a death. Tests: Story 164 of 164; Core 444 of 448, the four others need the engine and do not run outside it. NOT played: a pause in the middle, a second night (`61` becomes `62`), less flicker, the speedrun, the version `obey-`.

NOT reached: the plan. The chapter is still far from 31 minutes for somebody who goes straight. c3.06 stays a crossing of a quarter of a minute, c3.07, c3.09 and c3.10 take their time from the player and were left alone.

## Crash in the drawn runs
2 January. **Cause found, repaired on our side.** The crash itself (exit 139, address 0xffffffffffffffff) belongs to the test machine: the software graphics driver together with our own `-sparse` mode. Looking for it brought out two faults that are ours and count on real cards too; both are repaired.

**What happens.** The software driver makes a new descriptor set for every draw, and every set is a memory mapping of its own, which is only given back when the whole command buffer is done. The system allows a process 65,530 mappings. The driver does not check whether it got one and writes to address -1. `-sparse` leaves most frames out; whatever the game draws by itself beside the eyes (mirrors, security monitors, the recorded pictures of the viral ending) was still recorded and piled up in one command buffer until the next drawn frame.

**Proof.**
- The stack, with the symbols of this very driver build (9 of 9 addresses fit): `memset` < `lvp_descriptor_set_create` < `apply_dynamic_offsets` < `lvp_queue_submit`.
- c4.25 repeated with a counter on the mappings: crash at 65,532 mappings, "out of memory" from the system, 38,917 sets in one command buffer; its neighbours had about 1,400.
- Same code, mappings put together into one large one: 197,609 sets in one command buffer and no crash. So the limit is the cause, and nothing else.
- Repaired, normal mappings: c4.25 to c4.09 ends with exit 0, never more than 6,677. The viral ending crashed twice at the same line ("Let me get some light on you"); now it runs through twice, never more than 13,693 in one command buffer (the epilogue after it included).

**Repaired.**
1. `ExtraView.Free` is false in a frame that is left out, and `VideoWall.Record` takes no picture in one. In the game itself nothing changes: there every frame is drawn.
2. *Ours, costs on every card:* an eye just outside the main doors stood in no room, so all 78 rooms were drawn: about 4,000 draws a frame in the viral ending, over 7,000 for the album picture. `Culler.AtTheDoors` now starts from the entrance hall: about 600, and 2,778 in the frame of the album picture. Both pictures were compared with the old ones; nothing is missing.
3. *Ours, wrong on every card:* a camera without post-processing that draws straight into its target cannot have the mirrored floors; the render pipeline throws in every frame and that camera stays empty. This hit the epilogue's evidence picture, by the same pattern the lens of ending 8, the tape of co-op night 3 and the mirror in `Death3`, and the black bars in every window narrower than 16:10, whenever reflections are on. `ExtraView.NoFloorMirror` is now on all of them. **Every new camera needs `Plain` or `NoFloorMirror`.** Before: exception in the first frame of a run without `-sparse`, and at the start of the epilogue. After: 156 frames with bars without one, and the epilogue shows its evidence picture and ends in the menu (seen).

**The other addresses.** `(nil)`: every one of these logs shows the connection to the screen lost; the run was ended from outside by its time limit. `0x48` and `0x50` (in `BeginWrite`): both died at the start, right after "Vulkan - Out of memory", while the machine was ending programs for lack of memory. Neither says anything about the game.

**"JobTempAlloc ... older than 4 frames"** comes from `-sparse`, not from the crash: the interface gives this memory back when it is drawn, and left-out frames do not draw it. 904 and 710 messages in two sparse runs that did not crash, 0 in a run without `-sparse`.

**Not proven.** No run on a real graphics card. That it cannot happen there is a conclusion from how the driver works, not a measurement. Ending 8, co-op night 3 and `Death3` were repaired by pattern and not looked at. The line in the run scripts that the driver "sometimes falls over" is wrong: a 139 from now on is a new finding, not something to run again.

## Length and grip, chapters 4 and 5 (2 January)
DONE in code, played by the automatic player without picture and sound. Nobody has seen, heard or felt it yet. Seconds; straight on unless said otherwise.

| Scene | Planned | Before | After | What stands in the way now |
|---|---|---|---|---|
| c4.01 | 120 | 104 | 100 | untouched |
| c4.02 | 180 | 58 to 72 | 62 to 69 | untouched, short |
| c4.03 | 60 | 16 to 23 | 12 to 21 | untouched, short |
| c4.04 | 150 | 90 | 81 | untouched |
| c4.05 | 120 | 42 to 57 | 55 | untouched, short |
| c4.06 | 150 | about 28 | 42 to 55 | his shadow on the picture stops the film; sit down in the last row, push through, or crouch outside |
| c4.21 | 270 | 12 to 27 | 32 to 50 (wandering 74, with one death) | he sits on the top step; brought to bed once; only a lamp makes him get up; out through the closet |
| c4.07 | 210 | 102 | 105 | untouched |
| c4.08 | 120 | 164 | 158 to 163 | untouched |
| c4.22 | 90 | 70 | 69 | untouched |
| c4.23 | 270 | 197 to 308 | 192 to 200 | untouched |
| c4.24 | 180 | 56 to 74 | 76 to 110 (wandering 142) | the lift that was called brings him; let him get out, in the dark |
| c4.25 | 150 | 121 | 130 to 160 | untouched |
| c4.09 | 210 | 119 | 125 | untouched, short |
| c4.10 | 240 | 71 to 84 | 108 to 117 | untouched by this team; why it is longer was not looked into |
| c5.21 | 90 | 50 to 94 | 66 to 84 | untouched |
| c5.01 | 90 | 50 | 41 to 53 | untouched |
| c5.02 | 180 | 31 to 41 | 70 to 75 at real speed, no death | he is ahead of you; an open way out that is chained; a breath in first aid; out behind his back |
| c5.03 | 60 | 7 to 23 | 12 | untouched (picture team) |
| c5.04 | 120 | 18 to 20 | 36 to 39 (slow 63) | the flame bends before it can be taken |
| c5.05 | 210 | 24 to 65 | 72 to 82 | untouched, short |
| c5.06 | 30 | 1 to 3 | 3 | untouched |
| c5.07 | 120 | 165 | not measured again | untouched |

Where: `Ch5.Turn.cs` (new), `Ch4a.Home.cs`, `Ch4a.Cinema.cs`, `Ch4b.LevelP.cs`, `Ch5.Loop.cs`, `Ch5.Quiet.cs`; new lines in `ch4.json` and `ch5.json` are captions and objectives only, no voice needed. Tests: `LongerNightTests`, `LiftWarningTests`; Story 164 and World 143 passed, all areas compile.

**Repaired on the way, outside these chapters:** after breaker A is out, the bedside lamps of Bellamy's Home were dead, so bedtime had no lamps at all. `OwnPower` in `Contracts.cs` and `WorldService.Lamps.cs` lets lamps burn without their panel. In the night for two (`CoopNight3`) the lamps are not dead: read, not played: nobody ever puts A out there, and a night that begins later takes it as repaired.

**Both chapters in a row (c4.01 to c5.07):** Creator 1786 s with 3 deaths, Viewer 1828 s with 3 deaths, no error, the story went on after each death. Planned for the same scenes: 3300 s.

**Single scenes with habits:** c4.06 Creator, Lost, runs, wanders: 48 to 71 s, no death. c4.21 on the last state Creator, Creator slow, Lost runs, Viewer wanders: 32, 50, 39 and 74 s; only the one that wanders died, once, because it walked back to the stairs right after it had been put to bed. c4.24 Creator, Viewer wanders, Lost runs: 76 to 142 s, no death. c5.04 Creator, Creator slow, Lost runs, Viewer wanders: 29 to 63 s, no death. The two runs in a row were made before the last change of c4.21 (he is back at the stairs at once when the picture returns; before that one could slip past him in eleven seconds).

**Deaths in c5.02:** at raised speed the automatic player is caught there in nearly every run, because one step of it is then 0.3 to 0.4 s long and it runs past the foot of the escalator. At real speed: Creator, Lost runs, Viewer, Viewer never hides: 73, 70, 75 and 75 s, no death, with the clap, the chain and the hum heard in each. Judge this chase only at real speed.

NOT reached: the plan. The five changed scenes together went from about 2 and a half to about 5 minutes for somebody who goes straight. The two chapters are still a little over half of their planned time for somebody who goes straight. The automatic player knows every answer at once; how much longer a person takes, nobody knows. Most is missing in c4.21, c4.02, c5.05, c4.10, c4.07 and c4.06.

## Depth, chapters 4 and 5 (2 January, second round)
DONE in code, played by the automatic player without picture and sound. Nobody has seen, heard or felt it. Seconds of the game.

| Scene | Before: straight / first time | After: straight / first time | What is new |
|---|---|---|---|
| c4.05 | 53 / 52 to 75 | 97 (wandering 25) / 147 to 190 | follow him over three monitors without staring; he goes into a closet and does not come out |
| c4.21 | 34 / 31 to 53 (careful 365 with 3 deaths) | 31 to 68 / 40 to 62, in a row 116 | the bed has to be full before he leaves the stairs for good |
| c4.24 | 79 / about 200 with a death in every quick night | 78 (runs 75, wandering 40) / 115 to 118, on Lost 256 | fairness only |
| c4.10 | 77 / 84 to 96 | 102 / 113 to 123 | the phone is held up in his own hand, not a television knob |

**c4.05, before it was built.** He believes: at last I am the one who watches. Three players: one stares and has that camera turned to the wall; one glances, looks away, finds him again and learns where he goes; one pulls the fuse at once and the closet stays a closet. Way out: looking away. To a friend: "He knew which camera I was on." In no other scene: he is watched and is no danger, and what one learns is the answer to a question of the scene after next. Sceptical look: it is over the moment the fuse is pulled, so nobody is held.

**c4.21, before it was built.** He believes: I have to get past him. Three players: one takes the sleeping bag off the figure at the desk, makes a bed that looks slept in, lights the lamp and watches from the slats; one only lights the lamp and runs through the closet; one lures him to the other end of the house. Way out: he wants a child in that bed, so give him one. To a friend: "I hid in the closet and watched him tuck me in." In no other scene: one is not hiding from him but deceiving him with kindness. The first time he finds the player up, wherever that is, he brings him to bed; only the second time kills. Sceptical look: whoever does not want the bed is not made to do it.

**c4.24, repaired.** Every quick first night died between the lift and the hall: he set out after two seconds while the player was still in the passage. Now he waits until the player is out of it (13 / 10 / 7 s at most), the doors do not shut on him, whoever steps up to his back gets away again, and the lift is offered only when he is ten metres off. First repair of today was wrong: the doors shut on him and he stood a minute in the cabin (run e3); seen, repaired, played again. His first look in the hall now leaves 3 / 2.6 / 2.2 s (was 2.4 / 1.7 / 1.1) to reach one of the places to hide; every later one is shorter. Played again: seed 18, which had died up to six times, without a death before this last change; seed 19, which had died twice in the hall, without one after it.

**Left alone, and why.** c4.02 and c4.06 take 77 to 120 s and 77 to 147 s for somebody who sees them for the first time and already ask for something of their own; more would be padding. c4.03 stays short: a crossing with four versions after the habits of the player, and a way round by rule. c5.01, c5.03 and c5.05 are not slowed down: the end lives by its haste. In c4.10 a second step was thought out (holding her voice in the air by hand) and dropped: a skill game laid over the quietest moment of the chapter.

**The automatic player, repaired:** with the habit "first" it could sit in a locker for ever, because the goal of the way to the lift is set anew every six seconds and its patience was counted from the goal (run e8, over an hour of the game). It counts from the moment the story wants it out now (`AutoplayBot.First.cs`). A person was never held there.

**Runs.** c4.05 four, c4.21 seven, c4.10 three, c4.24 eleven (ten deaths in five of them, all before the repair that belongs to them; one single run, seed 19, on the very last state), with the habits first, straight, runs, wanders; in a row c4.01 to c5.07 once with "first" (2525 s, one death in c5.05 after 8 s, 0 errors) and once straight (1640 s, one death in c5.02 at raised speed, 0 errors). Before, straight: 1786 and 1828 s with three deaths each. Both runs in a row came before the last change of c4.24 (the longer first look). Error lines of run a3 (176) were sound files that another build was replacing at that minute; none in the other runs. Tests: new `FollowTests` (how long he bears a look); Story 182 of 182 on the last state, Minigames 340 of 340 (at the beginning of the round), Core 453 with 4 failures (`TheHandFindsThePhone`, `NoThingHidesARoom`, `TheKeyLeavesTheEnvironment`, `TheSameNightEndsTheSameWay`) that were the same four before the bot was touched and were not looked into. All areas and the tests compile on the last state. Voices: 961 lines, none to look at.

**Not proven.** Whether he can be recognised on the monitors, whether the lump looks like somebody asleep, whether any of it frightens. The second night was played after a finished first one: c4.05 once (105 s), c4.21 with all three difficulties (69, 32 and 45 s), no death. Its first run had four: the second bed that stands in room 14 from the second night on stood in the only doorway of that room, he could not get in, and came out in front of the closet. It stands before the bookcase now. A pause and leaving for the menu in the middle of c4.05 and c4.21 were only read, not played; the night for two has its own bedtime and is untouched. The phone level was not compiled by itself. Weak: whoever pulls the fuse at once misses the best of c4.05, and c5.05 can still kill a first-time player in its first ten seconds.

## Length and grip, chapters 1 and 2 (2 January)
Built, and played by the automatic player without picture and sound. Nobody has seen, heard or felt it. **The day is 95 s shorter (asked: about 120). Chapter 2 as a whole has NOT come nearer to its plan: 814 s before, 833 s after, planned 2040.** Seconds, straight on.

| Scene | Planned | Before | After | What is new |
|---|---|---|---|---|
| c1.01 to c1.08 | 990 | 686 | 592 | see the next three |
| c1.02 | 150 | 56 | 55 | the picture stays, the mascot waves to nobody, then its head turns to the lens: something looks back in minute 3 |
| c1.04 | part of 270 | 77 | 46 | the last call ends after 12 s for whoever stands still; the one viewer writes 8 s earlier, so the mother may ring earlier |
| c1.08 | 180 | 226 (152 waiting) | 153 (90 waiting) | second round sooner, the shoes stop once, no walk to an empty coffee corner, the end of his way is only heard |
| c2.06 | 150 | 10 | 23 to 28; slow 36 | he stands before the dead escalators until one looks away, then sets the cone upright |
| c2.08 | 90 | 14 | 18 to 25; slow 41 | two figures bar the door: turn away, pass, or take the second door |
| c2.10 | 150 | 23 | 51 to 61; seen in the open 54 to 67 | he comes up the stairs one wants to go down; hide, pose, go round, or be dressed |
| c2.22 | 150 | 161 | 153 to 158; slow 187 | untouched |
| c2.01, c2.21, c2.02 to c2.05, c2.07, c2.23, c2.09 | 1500 | 606 | 577 | untouched; the difference is chance |

The three scenes together: 47 s before, about 101 after, planned 390. In c2.04, c2.05, c2.07 and c2.09 the automatic player knows every panel at once, so a person is slower there; how much, nobody knows. It is no proof that the plan is reached.

Where: `Ch2.InTheWay.cs` (new), `Ch2.Light.cs`, `Ch2.Arcade.cs`, `Ch2.Film.cs`, `Ch2.Wash.cs`, `Ch1.Closing.cs`, `Ch1.Selfie.cs`, `Ch1.Day.cs`, `Ch1.Ready.cs`; lines `c1_08_cap_01`, `c2_08_ui_01`.

**Faults found on the way, repaired.**
- c1.08: by day the camera always runs, and the guard took that for a light in the booth: he found everybody, also whoever sat quite still. Now only the phone or the torch gives one away. 0 finds in the 11 runs after it.
- c2.08 on Lost killed, and a death there cost the whole arcade again. The two figures never kill now.
- c2.08: whoever never looked straight at the figures got no answer from them (one run stalled). Three seconds near them are enough now.
- Automatic player (`BotHabits.cs`, `AutoplayBot.cs`): somebody who never hides does not pose on a plinth either; before a hiding place that an edge covers he takes one step nearer. Without that he missed the visitor of c2.22 in four whole runs (100 s instead of 155), so **times of c2.22 from those hours are too short**.

**Runs** (all ended with 0 and without errors unless named). c2.06: straight, runs, wanders, slow, never hides. c2.08 and c2.10: straight, slow, never hides and looks away, runs on Lost, on Viewer caught on purpose with leaving and idling (5 deaths, all asked for). c1.08: straight, runs, slow and wandering, wandering, never hides on Lost. c1.02: straight and running only. Chapters 1 and 2 in a row: 4 runs, the last in the final state of chapter 1 (1,594 s, 0 deaths); one of them had a death in c2.07 (untouched scene). Chapter 2 in a row once more in the final state: 833 s, 0 deaths. Tests: Story 164 passed, World 143 passed; `InTheWayTests` is new (nobody stands in a wall or in the escalator, a way round exists). Core: 444 passed, 4 cannot run outside the editor.

**Not proven.** Picture, sound, whether the three meetings frighten; a pause in the middle of them; the night for two in these scenes; the phone level was not compiled on its own; the two player edits were only tried with the runs above.

## The whole night, checked by somebody who built none of it (2 January)
DONE in code, played by the automatic player at speed 4 without picture and sound. Nobody has seen, heard or felt it.

**Whole nights from c0.01 to an ending, 0 errors in each:**
- Straight, last state of the code (Creator, seed 701): `6_morning`, 4409 s, 0 deaths. Before the repairs (601): 4409 s, 2 deaths.
- Wanders, last state of the code (Creator, 603): `6_morning`, 5387 s, 2 deaths, both in c5.02 (at high speed). Before the last repairs the same seed gave `4_red_light`, 5762 s, 4 deaths.
- Runs, never hides, meddles (Creator, 602): `6_morning`, 4561 s, 6 deaths (c3.09 three, c4.23 two, c5.02 one). Before the repairs below; not played again as a whole.

Seconds of the three nights; straight and wandering with the last state, meddling before it. c5.02 is only right at real speed: 70 to 76.

| Scene | Planned | Before the night teams | Straight | Meddles, runs, never hides | Wanders |
|---|---|---|---|---|---|
| c0.01 | 60 | not noted | 55 | 54 | 54 |
| c0.02 | 120 | not noted | 89 | 86 | 87 |
| c0.03 | 150 | not noted | 116 | 115 | 114 |
| c1.01 | 150 | not noted | 95 | 92 | 81 |
| c1.02 | 150 | 56 | 58 | 55 | 56 |
| c1.21 | 120 | not noted | 93 | 84 | 86 |
| c1.03 | 270 with c1.04 | not noted | 65 | 60 | 129 |
| c1.04 | see c1.03 | 77 | 44 | 43 | 50 |
| c1.07 | 120 | not noted | 72 | 128 | 82 |
| c1.08 | 180 | 226 | 154 | 149 | 151 |
| c1.09 | 210 | not noted | 83 | 80 | 89 |
| c1.10 | 90 | not noted | 64 | 65 | 62 |
| c1.11 | 150 | not noted | 59 | 57 | 95 |
| c1.12 | 90 | not noted | 43 | 42 | 41 |
| c2.01 | 120 | not noted | 40 | 40 | 64 |
| c2.21 | 90 | not noted | 24 | 22 | 64 |
| c2.02 | 150 | not noted | 137 | 131 | 102 |
| c2.03 | 120 | not noted | 49 | 48 | 93 |
| c2.04 | 210 | not noted | 54 | 47 | 58 |
| c2.05 | 270 | not noted | 32 | 30 | 28 |
| c2.06 | 150 | 10 | 23 | 21 | 22 |
| c2.22 | 150 | 161 | 160 | 43 | 12 |
| c2.07 | 240 | not noted | 36 | 44 | 81 |
| c2.23 | 60 | not noted | 63 | 49 | 13 |
| c2.08 | 90 | 14 | 14 | 16 | 18 |
| c2.09 | 240 | not noted | 106 | 108 | 32 |
| c2.10 | 150 | 23 | 60 | 53 | 10 |
| c3.01 | 150 | 66 | 76 | 70 | 66 |
| c3.02 | 270 | 11 | 22 | 19 | 86 |
| c3.03 | 210 | 99 | 86 | 87 | 121 |
| c3.21 | 210 | 39 | 25 | 57 | 132 |
| c3.04 | 150 | 107 | 103 | 108 | 95 |
| c3.05 | 150 | 51 | 54 | 52 | 107 |
| c3.06 | 60 | 18 | 15 | 16 | 7 |
| c3.07 | 210 | 65 | 65 | 40 | 94 |
| c3.08 | 90 | 12 | 19 | 31 | 20 |
| c3.09 | 180 | 79 | 82 | 236 | 34 |
| c3.10 | 150 | 76 | 78 | 76 | 81 |
| c3.11 | 30 | 56 | 97 | 57 | 74 |
| c4.01 | 120 | 104 | 109 | 104 | 115 |
| c4.02 | 180 | 58 to 72 | 59 | 65 | 124 |
| c4.03 | 60 | 16 to 23 | 12 | 10 | 1 |
| c4.04 | 150 | 90 | 70 | 78 | 118 |
| c4.05 | 120 | 42 to 57 | 54 | 47 | 24 |
| c4.06 | 150 | 28 | 36 | 39 | 31 |
| c4.21 | 270 | 12 to 27 | 34 | 33 | 140 |
| c4.07 | 210 | 102 | 100 | 99 | 101 |
| c4.08 | 120 | 164 | 157 | 153 | 160 |
| c4.22 | 90 | 70 | 68 | 85 | 86 |
| c4.23 | 270 | 197 to 308 | 174 | 241 | 301 |
| c4.24 | 180 | 56 to 74 | 80 | 78 | 57 |
| c4.25 | 150 | 121 | 106 | 127 | 163 |
| c4.09 | 210 | 119 | 119 | 135 | 404 |
| c4.10 | 240 | 71 to 84 | 77 | 76 | 78 |
| c5.21 | 90 | 50 to 94 | 56 | 54 | 86 |
| c5.01 | 90 | 50 | 51 | 50 | 107 |
| c5.02 | 180 | 31 to 41 | 76 | 90 | 104 |
| c5.03 | 60 | 7 to 23 | 15 | 13 | 12 |
| c5.04 | 120 | 18 to 20 | 25 | 37 | 124 |
| c5.05 | 210 | 24 to 65 | 44 | 45 | 45 |
| c5.06 | 30 | 1 to 3 | 3 | 3 | 7 |
| c5.07 | 120 | 165 | 163 | 175 | 194 |

**Repaired at the cause:**
- **c2.01, a dead end:** the phone was laid 1.1 m to his right wherever he stood when the day ended; at the rail of the gallery that is outside it, and the night could not begin. One whole night hung there. `LiesBeside` looks for a side with nothing solid in between. Eight wandering ends of the day passed; none of them stood at the rail again, so that very place is held by the test only.
- **c4.06 and c4.21 could be walked round** by escalator, west stairs or lift (c4.21 was over in 1 s), though the beat sheet says the short way is full. Now it is: `Ch4a.ShortWay.cs`. They are gone when he is down.
- **c3.10 and c3.11 were lost** by whoever ran upstairs in c3.09: no tape 6, no flower, no lift. The task now stays until he comes down.
- **c4.23 was lost** by whoever went down into the old cellar or through the boiler room: as deep as the garage, and taken for it. 39 s then, 193 to 301 s now.
- **c4.05** ended for whoever was out of the room when it began.
- **c4.21 on Lost:** he saw whoever lit the lamp through the open closet the moment he got up. He shuts the closet when he goes, and for 2.6 s after getting up he sees the lamp and nothing beside it. Three unasked deaths in a row before, none in the same run after.
- **c3.08 after continuing:** the two at the door were missing (11 s, now 18).
- **c3.02:** a remark had swallowed the statement that lets the counter hunt and counts him. `NoRemarkSwallowsAStatement` looks for the like everywhere. With walkers alive: seven runs, one death, on Lost.
- The automatic player can pause (`-habit pauses`): 80 pauses in ten changed scenes broke nothing.

Tests outside the engine: Story 168 of 168, World 143 of 143, Net 93 of 93 (before the last repairs), Core 444 of 448; the other four need the engine.

**Not reproduced from the tables above:** straight on, c3.02 takes 19 to 24 s (said: 28 to 41), c3.08 18 to 30 (33 to 47), c4.10 74 to 77 (108 to 117), c5.05 44 (72 to 82), c5.04 24 to 36 (36 to 39), c4.06 31 to 38 (42 to 55).

**Weak:**
- 73 minutes for whoever goes straight, 90 for whoever wanders; planned are 158. Two to three hours are not proven.
- c3.02, c3.06, c2.08, c4.03 and c5.03 are crossings for whoever runs. In c3.02 he hardly meets the one who counts.
- The same device comes twice: carried to another place in the dark, gently (c2.10, c4.21); he comes out of the very door one wants (c2.10, c4.21, c4.24); two figures bar a door (c2.08, c3.02, c3.08), each with another answer.
- By rule, not by fault, one may still leave out: c4.03 by the front (1 s), the ninety seconds of c2.09, and c3.09 by running upstairs. For the owner to decide.
- c5.02 kills at high speed and not at real speed.

**Not proven:** the night for two with these changes (read, not played); pictures, sound, fear; real low frame rates (speed 4 gives steps up to 0.3 s, coarser than the game allows itself); the phone level was not compiled on its own.

## First-time player
DONE (2 January): the habit `first` of the automatic player, five whole nights with it. It is a model of a person, not a person. No scene was changed.

**In short:** planned 158 minutes, straight 73, somebody who plays for the first time about 92 (quick) to 127 (careful). Most is missing in c3.02, c4.21, c2.05, c5.05 and c4.10. c2.07 is too hard for somebody slow.

**How it was measured.** `-habit first -pace 0` (quick, used to such games) or `1` (slow, careful): an automatic player who knows nothing but what the game has told him. Code: `Core/FirstTime.cs` (all numbers), `Core/AutoplayBot.First.cs` (what he does), `Minigames/Logic/FirstHands.cs` (his hands at the repairs). Every second he stands still has a name; the log counts them for each scene (`FIRST c2.01 listens=…`) and says what he looks for and why (`LOOKS FOR …`). No number was chosen for the sake of the length; the planned 158 minutes appear nowhere in it.

| What he does | Quick | Careful | Why |
|---|---|---|---|
| Reads pages, orders, captions, choices | 240 words a minute | 200 | measured: adults read 200 to 260, silently |
| Opens a page, finds the first word; half of it again to put it away | 0.6 s | 1.4 s | judged |
| Answers what he waits for | 0.3 s | 0.7 s | measured: simple reaction 0.25, with a choice 0.35 to 0.6 |
| Answers what he did not expect | 0.7 s | 1.8 s | measured for the lower end, judged above |
| Points at something | 0.1 s and 0.10 s for every doubling of distance over width | 0.20 s | measured (Fitts) |
| Finds one among several | 0.15 s for each, half of them | 0.4 s | one or two looks of a quarter second |
| A press or a drag goes wrong | 4 of 100 | 10 of 100 | 4 is the usual rate of pointing; the rest judged |
| Takes one of two alike | 5 of 100 | 15 of 100 | judged |
| A room he has not been in, by day and again by night | 1.5 s | 4 s, a quarter more in the dark | the camera goes across it; judged |
| A new order: what does he want of me | 0.6 s | 2 s | judged |
| Which way was that | 0.8 s | 3 s | judged |
| Looks at a place where it might be | 0.8 s | 2.4 s | judged |
| Wrong places before he finds it: in the room he is in | 1 | 5 | judged; only if he does not see it (lit and in view within 22 m, or dark within 7 m) |
| Wrong rooms, when a word names the place and signs hang there | 0 | 2 | judged |
| Wrong rooms, when neither word nor sign points there | 1 | 4 | judged; the nearest he can walk to |
| A noise: he stands and listens | 1.5 s | 5 s | judged; at most every 12 s, and less often for each further one |
| Stays hidden after nobody is heard | 3 s | 12 s | judged |
| Stops for a sentence of somebody else | 1 of 5 | 3 of 5 | judged; otherwise he walks at 85 or 55 of 100 while he reads |
| Walks | 96 of 100 | 85 of 100; in the dark where he has never been 60 | judged; runs only when hunted or told to |
| Uses what he comes by | 35 of 100 | 85 of 100 | judged; each thing once |
| Tries a locked door | 1 of 5 | 3 of 5 | judged; each door once |
| Looks at a message | 1 of 2 | 19 of 20 | judged |
| The page of his death | 3 s | 8 s | judged |

At a repair he first reads the line at the foot and the plate (the numbers of eight breakers, the tags of the wires, the path of the film), then he searches, moves, rests a moment before he presses, slips, mixes up. Where only a needle answers him he sees it late and turns too far. At the television there is nothing but snow while one knob is wrong, so he turns one from end to end and the other a little. What he has worked out before he died he works out faster: a little under half of the thinking is left after each death, never less than a fifth.

Seconds for one repair, mean of 12 (Creator):

| Repair, level | Machine | Quick | Careful |
|---|---|---|---|
| Wires 1 / 2 / 3 | 8 / 10 / 13 | 17 / 23 / 30 | 29 / 39 / 55 |
| Fuses 1 / 2 / 3 | 2 / 3 / 4 | 14 / 21 / 28 | 30 / 47 / 61 |
| Breakers 1 / 2 / 3 | 1 / 1 / 2 | 11 / 22 / 30 | 21 / 43 / 65 |
| Valve 1 / 2 / 3 | 5 / 6 / 12 | 10 / 12 / 19 | 12 / 14 / 23 |
| Door code | 1 | 9 | 19 |
| Television, 1 / 2 / 3 knobs | 3 / 4 / 4 | 7 / 26 / 313 | 10 / 43 / 380 |
| Crank 1 / 2 / 3 | 11 / 12 / 18 | 15 / 17 / 22 | 24 / 25 / 31 |
| Film 1 / 2 / 3 | 2 / 3 / 3 | 14 / 18 / 20 | 26 / 32 / 37 |

**Seconds for each scene** (deaths in brackets; what is played again after a death is in the time; "straight" is the whole night of the straight automatic player from "The whole night, checked by somebody who built none of it"). The last column: the middle of quick and careful, in hundredths of the plan.

| Scene | Planned | Straight | Quick, 1 and 2 and 3 | Careful, 1 and 2 | Middle of plan |
|---|---|---|---|---|---|
| c0.01 | 60 | 54 | 54, 54, 54 | 54, 54 | 89 % |
| c0.02 | 120 | 89 | 88, 88, 86 | 89, 89 | 73 % |
| c0.03 | 150 | 116 | 122, 123, 124 | 128, 128 | 83 % |
| c1.01 | 150 | 94 | 99, 100, 100 | 105, 103 | 67 % |
| c1.02 | 150 | 58 | 60, 61, 60 | 59, 58 | 39 % |
| c1.21 | 120 | 93 | 124, 121, 121 | 175, 175 | 123 % |
| c1.03 to c1.06 | 270 | 109 | 136, 135, 135 | 207, 206 | 63 % |
| c1.07 | 120 | 72 | 76, 81, 77 | 121, 122 | 83 % |
| c1.08 | 180 | 153 | 150, 149, 151 | 151, 151 | 83 % |
| c1.09 | 210 | 83 | 170, 152, 152 | 303, 316 | 111 % |
| c1.10 | 90 | 63 | 87, 74, 74 | 93, 93 | 95 % |
| c1.11 | 150 | 58 | 92, 94, 93 | 153, 157 | 82 % |
| c1.12 | 90 | 42 | 49, 48, 47 | 57, 58 | 58 % |
| c2.01 | 120 | 40 | 40, 40, 40 | 43, 40 | 34 % |
| c2.21 | 90 | 23 | 45, 48, 50 | 60, 61 | 59 % |
| c2.02 | 150 | 137 | 156, 98, 162 | 168, 174 | 103 % |
| c2.03 | 120 | 48 | 48, 67, 50 | 48, 47 | 42 % |
| c2.04 | 210 | 54 | 118, 78, 67 | 279, 170 | 74 % |
| c2.05 | 270 | 31 | 88, 77, 76 | 120, 97 | 34 % |
| c2.06 | 150 | 23 | 37, 34, 34 | 51, 48 | 28 % |
| c2.22 | 150 | 159 | 185, 201, 214 | 290, 308 | 166 % |
| c2.07 | 240 | 35 | 134 (1), 112 (1), 191 (2) | 467 (5), 373 (3) | 117 % |
| c2.23 | 60 | 63 | 68, 68, 70 | 89, 90 | 132 % |
| c2.08 | 90 | 14 | 27, 29, 30 | 47, 46 | 41 % |
| c2.09 | 240 | 106 | 124, 127, 124 | 148, 146 | 56 % |
| c2.10 | 150 | 60 | 60, 59, 60 | 66, 68 | 42 % |
| c3.01 | 150 | 75 | 76, 76, 76 | 88, 94 | 55 % |
| c3.02 | 270 | 21 | 43, 43, 56 | 42, 49 | 17 % |
| c3.03 | 210 | 86 | 110, 108, 110 | 118, 136 | 56 % |
| c3.21 | 210 | 24 | 127, 125, 129 | 214, 222 | 82 % |
| c3.04 | 150 | 103 | 26, 180, 6 | 63, 73 | 46 % |
| c3.05 | 150 | 53 | 38, 68, 37 | 48, 52 | 32 % |
| c3.06 | 60 | 14 | 20, 17, 18 | 35, 25 | 40 % |
| c3.07 | 210 | 65 | 170 (2), 137 (1), 75 | 85, 70 | 48 % |
| c3.08 | 90 | 18 | 27, 30, 26 | 41, 84 | 50 % |
| c3.09 | 180 | 81 | 80, 80, 78 | 79, 78 | 43 % |
| c3.10 | 150 | 78 | 110, 110, 81 | 110, 110 | 70 % |
| c3.11 | 30 | 96 | 70, 70, 67 | 94, 95 | 272 % |
| c4.01 | 120 | 108 | 108, 109, 108 | 114, 114 | 92 % |
| c4.02 | 180 | 59 | 109, 81, 103 | 198, 180 | 79 % |
| c4.03 | 60 | 12 | 23, 25, 24 | 45, 41 | 56 % |
| c4.04 | 150 | 69 | 133, 100, 104 | 157, 148 | 88 % |
| c4.05 | 120 | 53 | 53, 75, 52 | 36, 35 | 39 % |
| c4.06 | 150 | 35 | 81, 75, 77 | 154, 147 | 76 % |
| c4.21 | 270 | 34 | 49, 53, 31 | 365 (3), 48 | 46 % |
| c4.07 | 210 | 99 | 106, 109, 113 | 111, 115 | 52 % |
| c4.08 | 120 | 157 | 157, 157, 158 | 156, 158 | 130 % |
| c4.22 | 90 | 67 | 67, 67, 67 | 67, 67 | 74 % |
| c4.23 | 270 | 174 | 230, 245, 255 | 394, 399 | 118 % |
| c4.24 | 180 | 79 | 203 (1), 194 (1), 201 (1) | 126, 121 | 89 % |
| c4.25 | 150 | 105 | 157, 162, 168 | 159, 133 | 102 % |
| c4.09 | 210 | 118 | 110, 119, 126 | 130, 130 | 58 % |
| c4.10 | 240 | 77 | 84, 84, 84 | 96, 97 | 37 % |
| c5.21 | 90 | 56 | 75, 74, 104 | 90, 82 | 94 % |
| c5.01 | 90 | 51 | 70, 68, 68 | 79, 78 | 81 % |
| c5.02 | 180 | 75 | 77, 78, 78 | 88, 88 | 46 % |
| c5.03 | 60 | 15 | 14, 14, 14 | 13, 14 | 22 % |
| c5.04 | 120 | 24 | 38, 37, 37 | 54, 53 | 37 % |
| c5.05 | 210 | 44 | 45, 45, 45 | 68 (1), 45 | 24 % |
| c5.06 | 30 | 3 | 4, 5, 4 | 10, 12 | 26 % |
| c5.07 | 120 | 163 | 179, 178, 181 | 226, 193 | 162 % |
| the ending | 300 | 111 | 110, 110, 110 | 110, 110 | 36 % |
| **All, minutes** | 158 | 73 | 94, 94, 92 | 127, 118 | 68 % |

**What counts as missing** is the plan minus the middle of quick and careful, without the time of deaths that come from one bad place. A short scene is no fault by itself. The order is the order of missing seconds. The sorting is mine, from the plan, the code and the log (`WAIT` says for each scene how long he does something and how long he only waits); nobody has felt any of it.

**Lacks things to do** (he walks through, or one action settles it)
1. c3.02, about 225 s missing. 37 s of walking, two cords, one gap. Counting the sixty is never asked of him and never needed, so also the careful one is through in under 50 s. The largest hole of the night.
2. c4.21, about 215 s missing for whoever lives. One lamp, the closet, down the stairs. Long only for whoever dies there. Planned three minutes of hiding from him; there are about 30 s.
3. c2.05, about 170 s missing. The three wires take 17 to 29 s; finding the panel is the rest. The shop itself asks nothing.
4. c5.05, about 165 s missing. Step up, 20 s of pose, go. The same as in c3.09, and by then he can do it.
5. c4.10, about 150 s missing. He does something for 4 to 9 s; the rest is listening and waiting. Here more waiting would not help.
6. c2.06, about 110 s missing. Half of what is there is looking for the way.
7. c3.09, about 100 s missing. The pose is right; before it and after it there is nothing (the wardrobe from which one sees him count is used by nobody who follows the order).
8. c1.02, about 90 s missing. By day; one photo. Better short than stretched.
9. c4.05, about 70 s missing. Two switches, then he watches.

**Lacks threat** (he is busy, but nothing can go wrong)
1. c3.07, about 130 s missing for whoever lives. The repair is good; who works straight on is through in 70 to 85 s before anybody reaches him.
2. c5.02, about 95 s missing. The long chase, planned three minutes, is over after 75 to 90 s, and quick and careful need nearly the same: it runs by itself.
3. c2.10, about 85 s missing. He meets him once at the stairs; of the light that goes out behind one there is little to fear.
4. c2.08, c3.08, c4.03, each 25 to 55 s missing. One meeting each, none of which costs anything.

**Lacks things to find**
1. c4.07, about 100 s missing. He stands on the plinth and listens; there is nothing to look at but the beams.
2. c2.09, about 105 s missing. 80 s of sitting before a film. The rows, the lost shoe, the sleeping bag could be found if something sent him there.
3. c3.05, about 100 s missing. 5 to 14 s of doing. Planned as a rest, so nothing may threaten: names, the candle, the box.
4. c3.03, about 90 s missing. Wardrobe and rules are found only by the curious one.
5. c4.09, about 90 s missing. The bag is the scene; the round along the edge gives nothing.
6. c2.01 and c5.04, about 75 s each; c2.03 and c3.01, about 65 s each; c3.04, about 80 s (he often misses it altogether, see below); c1.03 to c1.06, about 100 s (by day, two of four).

**Fine although short:** c0.01 to c1.01, c1.07, c1.08, c1.10, c1.12, c2.21, c3.06, c3.10, c4.01, c4.02, c4.22, c5.01, c5.03, c5.06 and the ending (1.8 minutes where five are planned: pictures and credits, nobody misses play there). **Three quarters of the plan or more, and busy:** c2.04, c3.21, c4.06. **At the plan or over it:** c1.09, c1.11, c1.21, c2.02, c2.07, c2.22, c2.23, c3.11, c4.04, c4.08, c4.23, c4.24, c4.25, c5.07. Nothing should be added there; c2.22, c3.11, c4.08 and c5.07 are already long, and most of c2.22 is waiting.

**What the whole night takes a person.** The quick one needs 92 to 94 minutes, the careful one 118 to 127. My estimate for most first players: 95 to 140 minutes from c0.01 to the last picture, most likely around 115. That an ordinary first run reaches 158 is unlikely. How sure: the order of magnitude (well over the 73 of the straight player, well under 158) fairly sure, since the nights agree within ten minutes of each other and reading, repairs and ways make up most of it; the single minute not at all. Most of the constants are judged and not measured, and in the careful one they all lean to the slow side at once.

**What is not in it.** Longer: the menu, breaks, standing still out of fear, turning back out of fear, getting lost in a chase, driving the scooter and playing the cabinet by hand (the automatic player does both), turning the chin back by reflex on the plinth, giving up and trying another day. Shorter: whoever skips the messages and the pages altogether. Not modelled at all: whether he is bored.

**Faults and dead ends found on the way (no scene was changed):**
- **c2.07 is too hard for a slow beginner.** EASED, see "Depth, chapters 1 and 2". Careful: five and three deaths in the whole nights, four in each of three single runs, six at the real speed of the clock, so it does not come from the speed of the test. Middle three, quick one or two. He never thinks of leaving the box and leading them away; a person might. Something at his back takes him after about 1.1 s without a look (`UnseenGrace` .38 and .7), and a slow hand needs longer than that for one switch of eight. Either the figures stay further off while he is at the box, or what he has switched stays switched after a death.
- DONE (code; not replayed on purpose): c2.04: whoever takes Walt's map and hangs it back on its hook waits for ever; no order tells him to take it again (`Ch2.Doll.cs`, `await c.Until(() => !Missing())`).
- c4.10: the signal on the roof is the television with a knob and not the phone held up, because no code "phone" is given (`PlayOnce(MinigameKind.Signal, "roof_signal")`).
- Television with three knobs (c3.04 on Lost): one picture and no sign which knob is wrong; five to six minutes of blind search. Each knob needs an answer of its own.
- c3.04: "Who's clapping?" sends whoever searches through the chapel, and there c3.05 begins: in four of the five nights the scene was over after 6 to 73 s, the tape of hour nine is skipped without his having chosen that.
- c3.11: the words point to the emergency exit, the goal is lift B.
- c4.24: in all three quick nights one death: he runs for the lockers of level P when Peeky gets out of the lift, in his sight. The careful one is slower and lives. Chance or trap, not looked into.
- c4.21: hiding in the closet of room 14 while he is already on his way kills; as the closet is also the way out, this looks unfair. Three deaths in one careful night, none in the other.
- The straight player dies in c3.09 and c5.05 by his own fault (he turns the chin back), so his times there are chance.

**Proof.** Whole nights c0.01 to the menu, Creator, at speed 4 (2 while hunted, 1 in c5.02), without picture and sound: quick 94 (seed 821, 4 deaths), 94 (823, 3), 92 (825, 3); careful 127 (822, 9), 118 (824, 3). All ended with `6_morning` and 0 errors. Single scenes at speed 1 and 4 to tell real deaths from those of the speed: c2.07 careful 6 deaths at speed 1; c4.21 careful 0 and 0; c3.07 quick 0 and 0. c2.07 after the last change, speed 4: careful 4, 4 and 4 deaths, middle 3, quick 2. The first two quick nights still had a fault of the habit (he opened the engine valve again out of curiosity: one or two deaths in c3.07, 50 to 90 s too long); the third is after the repair. All careful nights are from before the last change (shorter looks over the shoulder when somebody is at arm's length). Tests: `FirstTimeTests`, `FirstHandsTests`; outside the engine Minigames 339 passed; Core 453 passed, 4 failed (they call the engine and failed there before as well: `TheHandFindsThePhone`, `NoThingHidesARoom`, `TheKeyLeavesTheEnvironment`, `TheSameNightEndsTheSameWay`). The PlayMode test that now also plays the habit `first` was compiled, not run. The phone level compiles.

Again: `-autoplay -habit first -pace 0..1 -checkpoint c0.01 -until menu -speed 4 -seed 821`, then read `BEAT`, `DEATH`, `FIRST`, `LOOKS FOR`, `WAIT` in the log.

## Depth, chapters 1 and 2 (2 January)
DONE in code, words and voices. One scene got a new task, two were repaired, one got a consequence. No pictures seen, no person has played it.

**c2.05, a hand's width of wire** (`Ch2.ShortWire.cs`; what the player believes, does and tells is in the beat sheet). One wire of panel A is a hand too short. Three sources, each with its price: a coat hanger close by (steel; in c2.10 circuit A goes out under it), the cord of the till at the far end of the shop (bell, the figure turns, a slip about seven pairs of gloves), the missing piece round the wrist of the figure behind the curtain (its hand falls off, and it is this one that stands beside him afterwards). It holds in every scene of chapter 2, also for whoever opens the box early. Second night: a hanger is in place already. Against the clock: left out.
**c2.10:** the consequence of the hanger. On the stairs, under the full load, circuit A goes out, and the dark comes early; he has to go back to the box once. The meeting with him on the stairs comes first, as for everybody. (A first version had A out from the start: whoever took the hanger then ran past the best part of the scene in 35 s. Changed.) On Lost the circuit is out from the start in any case, as before.
**c2.07, the real fault found:** the look over the shoulder from a box went exactly backwards, and the figures come to his elbow too. In all four deaths of a careful beginner one stood 1 m off and 58 to 84 degrees aside, where the look could not hold it: he did the right thing and was taken. Now the look goes to whoever hunts him within 1.8 m, and from one side to the other when they are on both (`Minigames/Logic/OverTheShoulder.cs`, `MinigameHub.Shoulder`). **This holds for every repair box of the game,** not only this one. Besides: what he switched off stays off after a death (not on Lost), and whoever stands behind him at this board is heard first and waits 4 / 3 / 1.4 s (before: 0.7).
**c2.04:** a map that was read counts, also when it hangs on its hook again.

| Scene | Planned | Straight, before | now | First time, quick, before | now | First time, careful, before | now |
|---|---|---|---|---|---|---|---|
| c2.05 | 270 | 31 | 34 | 88, 77, 76 | 75, 92 | 120, 97 | 106, 126 |
| c2.07 | 240 | 35 | 39 | 134 (1), 112 (1), 191 (2) | 80 (0) | 467 (5), 373 (3); single runs four to six deaths | 139 (0), 142 (0), 189 (1, at speed 1) |
| c2.10 | 150 | 60 | 56, with the hanger | 60 | 92 (middle pace, with the hanger) | 67 | @C210@ |

Seconds of the game, deaths in brackets. Other habits, c2.05: runs on Lost, till 50; runs, hanger 32; hides, hanger 39; never hides, wrist 34. Second night (an ending first, then c2.05 with the same profile): 31. c2.07: slow on Viewer 40 and wanders 48, no death; middle pace on Lost 200, two deaths. c2.04: meddles 57, careful 195.
@ROW@
**Tests:** new `ShortWireTests` (3), `WhatHeSwitchedOffBeforeHeDiedIsStillOff`, `APatientOneWaitsAtHisBack`. `WhoLooksOverHisShoulderSeesTheOneAtHisElbow`. Story 182, World 143, Minigames 341 passed; Core 453 and Characters 208 passed, 4 and 1 cannot run outside the engine. Voices: 5 new, `check.py` finds nothing.

WEAK:
- c2.05 is hardly longer: 75 to 126 s for a first player, planned 270. It has a choice now and a consequence, not the planned minutes. The automatic player is told where a piece of wire is; a person has to get the idea himself, and how long that takes nobody knows. Mom hints at it after 35 s.
- c2.07: two things in the automatic player were changed along with the game, so before and after are not quite the same measure: he no longer misses a glance over the shoulder when the distance changes, he works longer when he has been given more time, and he no longer adds up what is switched off already. With the old player and the longer patience alone he still died four times (seed 24), with the new look and the old player 0, 2 and 3 times.
- With a figure at each elbow and a third behind him one glance does not hold them all; one of the three careful runs died of that. On Lost that is meant to be so.
- The log of a death now says who stood near, at what angle, and when he was last seen (`DEATH ... near:`).
- Nothing was added to c2.01, c2.03, c2.21, c2.06, c2.08 and chapter 1: every idea for them was waiting or walking by another name. c2.01 and c2.03 stay about 65 to 75 s under the plan.
- Night for two has chapters of its own and was not played.

## Pictures wanted
**From the depth team of chapters 1 and 2 (2 January).** Start at `c2.05`; z as in `layout.json`.
1. **The box,** panel A at (-30.5, 1.2, -21): opened without a piece of wire. Do the words ONE WIRE IS A HAND TOO SHORT read well at its door?
2. **The rail** `fitting_rack_rail_1` (-29.4, 0, -18.5): are single hangers to be seen on it, at the height of the eyes?
3. **The till** `register_bellamys` (-12.2, 1, -20.6), from the front: where does the prompt sit?
4. **Middle fitting room** (-27.6, 0, -23), before and after the wire is taken: the right hand is gone and the arm ends cleanly (the bone is shrunk; a spike or a hole?), the hand lies on the floor before its feet and not in it. Then the end of the repair: this figure beside him, arm stretched out, without the hand.
**From the sky team (2 January).** The build needs the new shader `OneWatching/Sky`, `World`, `Terrazzo` and `Screen` compiled anew (they share `OwSky.hlsl`), and `night_view.fbx` with its lighter copy imported anew. Without them the background stays black and the lot is the old one: no fault of the scene.
1. **c4.09**, on the seat (10.6, 14.1, 4.4), looking over the south wall: glow of a town, cloud that hardly moves, trees, the mast a little right of the middle with a slow red lamp (not blinking like an alarm), the back of MERRYFIELD at the right. The packet in his hand between two things out of the bag; paper and hands not burnt white.
2. **c4.10**, at `roof_signal`, once before and once after the black of the hour: after it the edge is grey and the glow is gone. A difference nobody has to look for, and still night.
3. **end.6 Morning**, every ten seconds from Mom at the door to the black: lot with joints, puddles and worn lines; the light grows from grey to the first yellow; he stays visible while she puts the coat on him; her face stays hidden.
4. **end.4 The Red Light**, picture 025 of the last run: an edge on Gary's head and shoulder before he comes in, Danny's face readable and not green when he turns to the lens.
5. **end.5 Viral** and **end.3 Number 8**: the paving is no pale slab, `lot_lamp` makes a pool and not a sheet; Number 8 sees the houses with their windows.
6. **Nothing where nothing belongs:** food court, loading dock, car park, `cat_ring`, and the whole front hall from the inside with the shutter down: no grey point in any joint. From `concourse_f` up through the glass roof: sky, with no hard line where it ends.
7. **By day:** through the doors in c1.01 and c1.07, and the false morning c4.08: bright as before, no night trees, no mast.
8. On the weakest phone level (`-tier`): puddles and sky still there.

**From the first length team (chapters 1 and 2, 2 January).** All first person unless said otherwise.
1. **c1.02, the last picture:** start at `c1.02`, take the photo, let the boy go. The held camera after Danny has walked out of it: the mascot alone, waving; then its head on the lens. Is the turn seen, and is the face that of a costume in daylight?
2. **c1.08:** from inside `hide_photo_booth`, the first round: the shoes that stop beside the booth before the curtain.
3. **c2.06:** from (-9, 0, -7) towards `esc_bottom`: he stands between the two dead escalators, in front of them and not in them; then, looking past him, he bends over the cone at (6.5, 0, -0.3 or -8.1) and it stands.
4. **c2.08:** from the mouth of the foyer (-17.4, 5, -13) towards `d_cinema_hall`: two figures shoulder to shoulder, left arm up, readable as two that bar a door; then one beside the frame, as a doorman.
5. **c2.10:** from `cinema_foyer` towards `stairs_f_door`: the door opens and he comes out of it; from the plinth `pose_cinema`, how he works on the figure beside one; and being put there by him (walk straight at him): chin, lens.

**From the hands team (2 January).** The build needs new imports: `Art/Chars/Humans/Zoe_FP` (arms of Zoe, never in a build so far), the pictures `T_*_FP_Hands_<state>` and `T_*_Head_<state>`, `band_collab.fbx`, and the sounds `friend_wake`, `clap_second`, `hoist_*`; then the materials of `Zoe_FP` and the asset catalog. Without them nothing breaks: Zoe has Danny's arms as before, hands stay clean.
1. **Empty hands**, alone: c1.01 standing still, walking and running without the torch. Standing: no hand in the picture. Running: a loose fist comes in at the lower edge, right and left in turn. Nowhere open fingers in the air.
2. **Something in the hand:** the crank (c2.04), a sheet of paper (c2.02), the walkie-talkie, the torch, the phone: the fingers lie round it, the thumb on top of the paper, no gap of a finger between skin and thing.
3. **Ladder:** c5.21, halfway up, at the top and two seconds after it: hands on the rungs; afterwards none over the head.
4. **Night for two, both players:** `co2.04` with the band on the other wrist, then with gloves, then with the stitch (caught once, twice, three times): on the own hands the band round the end of the cuff and white gloves; on the friend, from 2 m, band, gloves, and the yellow stitch at the corner of the mouth. Once with a cut palm: red through the white.
5. **co3.06,** face down between the two pairs of arms: a band on the same wrist of both. **Ending Two** in the car: each pulls off the gloves only if he wears some, under them the hand with the plaster.

**From the length team of chapter 3 (2 January).**
1. **c3.02**, from (-20, -5, 7) looking at (-21, -4, 12.6), six seconds after coming in: the closed row under `cord_2`, shoulder to shoulder, and the second pair under `cord_3` at (-13.6, -5, 12.6). Is it a wall of people or a heap? No arm through another.
2. **c3.02**, the same place after the cord is pulled and the face was turned away: a gap a man fits through, one on each side beyond the line.
3. **c3.21**, from the open crate at (2, -5, -34) looking at the dock door (2.3, -5, -24): two white feet in the lit slit of a metre, no head.
4. **c3.21**, from under the door looking at `dock_hoist`: the figure with its hand on the chain.
5. **c3.08**, from the lever (21, -5, 13), from the clunk of the breaker on, a picture every second: the lamps one after the other, the twelve not out there but round him.
6. **c3.08**, from (13.5, -5, 18) looking at the studio door (11, -5, 18): two in the frame, and the door behind them; does the leaf go through them?

**From the length team of chapters 4 and 5 (2 January).** z as in `layout.json`.
1. **c4.21**, start at `c4.21`, from (-18.6, 5, -35) looking at the head of the stairs (-22.6, 5, -37): he sits on the top step in the light of room 14, then the lamp goes out. Is he a man who sits and waits, knees and feet on the step and not in it?
2. **c4.21**, beside the bed of room 14 when the picture comes back, and then from the closet door: he is on his last two steps to the stairs and sits down again. Does one understand that he has just gone out of this room?
3. **c4.06**, from (-14, 5, -18) upright in the beam, looking at the screen: the shadow of a man on the picture, at the place where he stands; then the stopped film and sixty faces.
4. **c4.06**, from the seat after the second dark: HOLD in the seat to the left, both hands on its knees, and the tag on it.
5. **c4.24**, from the passage (26, -5, 0) when the lift opens: he stands in the cabin with his back to us; then he turns. Then from (41.5, -5, -9), without a lamp: he walks through the hall and the lamps come on over him.
6. **c5.02**, from (11.5, 5, 0) looking south and west: nobody behind, he comes along the gallery with open arms, and the door under the EXIT sign lies open with grey light behind it. Is the door seen before he is there?
7. **c5.02**, from first aid (25.5, 5, 21) looking at the door, and then from its frame: he goes by, and stands at the exit with one hand on it, light on his face.
8. **c5.04**, half a metre from the candles: the flame bends to the left and stands up again, before the prompt is there.

**From the depth team of chapters 4 and 5 (2 January).** z as in `layout.json`.
1. **c4.05**, standing at `security_desk` (1, 5, 17.5), looking at the monitors: he makes a bed on camera 18, walks the long aisle on camera 17, then the grey monitor comes on with room 14. Can one tell on each that it is him and what he does? Is the turn of his head to the lens seen before the camera is moved?
2. **c4.05**, same place, staring: the picture jerks twice and ends at a wall.
3. **c4.21**, room 14 after the bag has been laid in the bed, from the door: is it somebody asleep at first sight? And the figure at the desk without the bag, its face to the bed.
4. **c4.21**, from `hide_closet_14` (-18.45, 5, -35) through the slats while he tucks the bag in.
5. **c4.10**, at `roof_signal` (14, 13, 8), during the search for a signal: the phone held up, the bar on it, no television.

**From the check of the whole night (2 January).** z as in `layout.json`.
1. **c4.06**, from (12.5, 5, -4.6) at the head of the two escalators, looking west and down: figures one behind the other on both, faces up, no gap a man fits through, feet on the steps and not in them.
2. **c4.06**, from (-32.3, 5, 9) at the head of the west stairs, looking down them: three abreast on the top steps; then from (14, 5, 0) the two before the lift, facing its doors. People who wait, not a fence.
3. **c3.08 after continuing**, from the lever (21, -5, 13) towards (11, -5, 18): the two stand in the frame at once, and nobody is seen arriving there.
4. **c4.21**, from the bed of room 14 when the picture comes back: the closet is shut.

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
- hands `T_<Danny|Zoe>[_FP]_Head/Hands_<cut|plaster|plaster_dirty|gloves|gloves_spot>…`: DONE (2 January), the night for two asks for all of them by `PairSkin` (the names are put together while it runs, so `unused.py` still lists them). None can go.
- sounds of document 16 that no code played: DONE (2 January), see "Hands, marks of the friend, the epilogue".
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

## From the last judge (1 January, 23:30)
Judged from: documents 00, 02, 03, 05 to 10, 13, 16, 18, the pictures of chapters 2 to 5 (not all, see 3), the pictures of chapters 0 and 1 of 27 and 28 December, `faults.md`, and the times of whole nights in the logs (runs of 28 December to 1 January). I have heard nothing and played nothing with my own hands. Effort: S = some lines in one file; M = several files and a play test; L = new content, or building and looking again more than once.

### Three people, one night
**Somebody who has seen every horror game.**
- *First minute:* `DON'T MOVE.` before there is a menu story, white hands on the shoulders. He is caught, because he has obeyed before he knew why.
- *Minute 2 to 20 (day):* likes the retake with the mother and the child who teaches hiding. In c1.08 he sits for three and a half minutes in the photo booth, more than two of them waiting: here he looks at his phone. Until c1.11 nothing has looked back at him.
- *Chapter 2:* the dark hall, the green corridor, the man of wax at the coats: real places, good. Then he puts his torch on the crank and sees a white spot. "I cannot read it": the first break. In c2.05, c2.07 and c2.09 he has his nose at a wall and no game on it: **here he would stop and ask for his money.** c2.08 (he waves behind the glass, only the face in red) brings him back.
- *Chapter 3:* the store of figures is over before he has counted to ten. The dock is strong. c3.09 is the best scene of the game: the creature bends down until it is at arm's length, and he himself stops breathing.
- *Death 3:* the creature stands in full light, pale, with pink cheeks. He laughs. That is the one moment that costs fear for the rest of the night.
- *Chapter 4:* the officer as a black shape between his own two hands, Screen 2, room 18 with a face in the gap. On the roof he waits for the sky and sees black.
- *Ending:* the mother in slippers who breaks the door. He did not expect to be moved.
- *Tells a friend:* "The one viewer is his mother." *Never forgets:* c3.09, and after it the line `Unique viewers: 1`.

**Somebody who streams, with people who want something to happen.**
- The number in the corner, the chat that is one person, the thumbnails after a death ("WATCH TO THE END (I DIDN'T)"): made for clips without begging for them. The false credits will work on every stream.
- The danger is the first half hour. By the clock of the runs the day takes 20 minutes for somebody who goes straight, so 25 to 35 with talking. She will say "it gets going soon" twice, not three times.
- Second danger: crackle voices and small captions on a compressed video. Her viewers must read along; the sound captions had no dark ground and lay on each other (repaired today, to be seen).
- She would stop at a black picture: c3.06, c3.08 and the pouring in c3.07 are a grey noise on a stream.
- *Tells:* "Don't say GG." *Never forgets:* the moment her own mouse moves the credits.

**The owner with his list.** He finds his story: the YouTuber, the last day, the camera that dies at 84 percent, the doll with "Hello, good luck", the exit that says no, one boss and not twenty, work that is undone when the door is nearly open, "I wish I'd never done this", the empty tapes. He finds the lesson about fame shown and not said. He will ask three things: "Is this two to three hours?", "Why does he look like a plush toy when he kills me?" and "Who has played it?"

**The second night.** He should hear "you look tired", the closet, "I'm fine" and the camera man with other ears; there are 80 places in the story that ask whether he was here before, and all fourteen scares have versions. Reason enough to start again. What is missing: no picture of a second night exists, and no run shows side by side that two kinds of players get two different nights.

### What separates this from finished and very polished, by weight
1. **No human hand has played it, no ear has heard it, no graphics card has drawn it.** Place: all. Cause: automatic players, software drawing. Remedy: one person who knows nothing, one evening, no help, film the hands; write down where he asks "what now?", where he laughs, where he takes off the headphones, and the clock at each chapter. Then a second one on a laptop. Before that a release build for Windows. Effort: S to prepare, but a human is needed. Everything below is cheaper to order after it.
2. DONE (2 January), seen: the torch keeps back close by (`u_c2_08`, `r_c2_09`), the repair games stand before the wall (c2.04, c3.11, c5.01), the halls behind glass are dark. **The torch burns whatever is near; repair games are hidden in the wall; glass burns the halls white.** Place: c2.02, c2.04, c2.05, c2.07, c2.09, c2.22, c3.11, c3.21, c4.25, c5.07. Cause and exact lines: `faults.md` Everywhere 1 to 3. At 23:10 none of the three stood in the project (`Torch.cs` and `OneWatchingGlass.shader` and `MinigameHub.cs` unchanged). Effort: S each. This is the difference between "atmospheric" and "broken" in a third of the night.
3. SEEN since (2 January, `faults.md`): c4.03, c4.05, c4.22, c4.23, c4.24, c5.04, c5.05, c5.06, Viral, Number 8, Take His Hand. Still unseen of this list: chapter 1 of today, a second night, the night for two. **Not seen by anybody:** c1.01 to c1.12 as they are today, c4.03, c4.05, c4.22, c4.23, c4.24, c5.04, c5.05, c5.06, the endings Viral, Number 8 and Take His Hand, a second night, the night for two. Among them are the home of the creature, the plinths and his hand, the heart of the story. Remedy: `go/see/queue.sh` with those scenes, after point 2. Effort: M.
4. **The night is short for whoever goes straight, and its best rooms are crossings.** Whole nights with an automatic player who listens but does not look around: 72 and 78 minutes (planned 158). Chapter 2 takes 10 to 13 minutes (34), chapter 3 11 to 14 (31). A person is slower; how much, nobody knows. The worst: c3.02 *sixty-one* 8 to 11 s (270 planned), c4.21 *good night* 12 to 28 s (270), c2.06 7 to 10 (150), c2.08 11 (90), c2.10 17 (150), c3.08 12 to 15 (90), c5.04 20 to 30 (120). Cause: each ends when he has reached a door, and the way to the door is free. Not by locks, not by errands, but by somebody who is in the way:
   - c3.02, `Ch3.Store.cs`, `WalksThrough`: the lamp already goes out there. In that time let the figures at the edge of the cart-wide way step into it, ahead of him and only where he cannot see them (in `stock`, counted from 0: 5 and 6 in the first row, 17 and 18 in the second, 30 and 31 in the third; one row, not all). He pulls cord 3 or 4, sees who stands there, and goes round by the back row or the workshop. Whether he always has a way round must be checked in the layout first. My guess: 60 to 120 s. Effort: M; test that the automatic player and `Nav` find the way round.
   - c4.21, `Ch4a.Home.cs`, `bedtime`: begin with 14 instead of ending with it. Then he is in Danny's own room, beside the stairs, while the player comes, and one has to wait for him, go round or use the closet. My guess: 40 to 90 s, and everybody sees the scene. Effort: S, play it on all three difficulties.
   - c2.06, c2.10, c3.08: the same idea, one thing that has to be let past: in c2.10 and c3.08 a figure in the doorway that one must look at while the lamp beside it burns. Effort: M.
   - c5.04, `Ch5.Quiet.cs`: the flame bends for somebody who sits down or waits 26 s; whoever takes the candle at once never sees it. Let it bend once when he comes within 2 m, before his hand is there. Effort: S.
   Then measure again with the automatic player, once direct and once with `-habit wanders`. Do not lengthen c1 for it.
5. **The sky is missing.** Place: roof c4.09 and c4.10, last door c5.07, Morning, Red Light. Cause: there is no sky at all: every camera clears to plain black (`PlayerController.cs`, `cam.backgroundColor = Color.black`) and the planned colours of `dawn` and `roof_night` in `lighting.json` only tint what stands in the room. So "the first blue of the morning" and "a sky that is not quite black any more" cannot appear, and an ending called Morning is night to its last picture. Remedy: a large half sphere without light around forecourt and roof, seen only from `entrance`, `roof` and through the glass roof: two colours and a horizon from the state (`roof_night`: #0b0d12 above, #2a2624 at the edge; `dawn`: #1c2430 to #8a94a2, in Morning to #d8b48a over the scene), the black outline of trees, one mast with a slow red lamp, four far windows. Not by the colour of the camera: every gap in a wall would shine. Effort: M. Gives the two quietest and the last scene what they are about.
6. **The last picture of the game is its plainest.** Place: forecourt in all endings at the door. Cause: one pale slab without drawing, lit by `lot_lamp` (60) from 5 m; Gary stands before it as a flat black cut-out, the mother is small; `Ch5.Door.cs`, `DoorEnd` puts that lamp out, and the beats `c5.07` and `end.3` to `end.6` in `lighting.json` all name it with 1.0, which most likely puts it on again (read, not run). Remedy: `lot_lamp` in the four endings to .15; wet asphalt with joints and puddles that mirror the sky; a weak light from the hall at 2 m height for a face (`doors_back` exists); in Morning the camera half a metre to the right and one metre nearer. Effort: M.
7. DONE (2 January), seen: one lamp from the side and the red in the eyes (`OneLamp`), with the worn fur; deaths 1 to 6 and 8, c3.02, c3.09, c5.03, c5.05 (`w_d1`, `w_d2`, `m_d3`, `w_d4`, `u_d5`, `s_d6`, `t_d8`). **He is a plush toy when he is fully lit.** Place: death 3 above all, c3.02, c3.07, death 4, the closest pictures of c3.09 much less. Cause: front light and a red lamp at once; the face goes to pink. The signature bible, 1.1, forbids it: never fully lit and fully visible in one picture before c5.01. I do not share the praise for death 3 in `faults.md`: the staging is excellent, the light is not. Remedy, `Deaths/Death3.cs`: no torch on him; one workshop lamp from behind and the side at the edge of head and hands; the red only as a ring in one eye and on the needle; tools behind him down by half; face not above 45 percent grey. Danny in the hand mirror: same lamp, no red. Effort: S to M, look at it three times.
8. DONE (2 January), seen: the hands that pull him from the bed and the ten lines of the nails (`s_d6` e013 to e018; the first half, e010 to e012, is very dark still); death 8 with a grown man, shears, sash and applause (`t_d8`). **Two of eight deaths do not work.** Death 6 is played on top of the bed, death 8 takes a child of 1.2 m. Cause and lines in `faults.md`. Both are the last words of their chapter. Effort: S each.
9. PARTLY DONE (2 January): c3.07 seen; c3.06 shows him with his red face and is dark by intention; c3.08 *lights on* has its rows in the code, this last version was not looked at. **Black where something should be feared.** c3.06 after the first second, c3.08 *lights on*, c3.07 while he pours. Remedy: a far lamp behind the figure, not more light on everything: in c3.08 the row of tubes really has to go on, one after the other, and the twelve stand in it. Effort: S in `lighting.json`, M with looking.
10. PARTLY DONE (2 January, 95 s of 120; see "Length and grip, chapters 1 and 2"). **The day is too long by about two minutes.** c1.08: 210 s, 146 of them waiting. Take the second round of the guard 15 s earlier and let the shoes stop in front of the curtain once in between. Effort: S, `Ch1.Closing.cs`. And one thing that looks back before minute 15: in c1.02, when he leaves, the mascot is still waving in the picture, to nobody, and then turns its head to the lens. Effort: S.
11. DONE in the code (2 January), not seen yet. **Hands that hold nothing** hang as claws, stand over his head after the ladder (c5.21), and his headphones hang before the eyes in c5.03. Cause: `Player/FpArms.cs`, no rest pose; neck parts not hidden. Effort: M.
12. **Nobody has judged the sound.** The crackle carries the whole story. Twelve people are told apart by measurement, feelings hardly. Remedy: five people, ten lines each without captions: who is it, how does he feel? Under 7 of 10: pitch and pace apart, not more crackle. Effort: S, a human is needed.
13. DONE in the code (2 January), not seen yet. **The hand of a friend shows nothing** (gloves and stitch in the night for two are spoken of and not seen). Effort: S, the pictures exist.
14. DONE in the code (2 January), not seen yet. **Quitting in the epilogue** starts at the last door again. Effort: S.

### Wishes of the owner that are not or only half fulfilled
- **2 to 3 hours of story:** half. Written for it, not proven; see 4. The line in the menu promises it.
- **Not toy-like:** half. True in the dark, not in full light (7).
- **Light with quality (decision 16):** half. The planned rooms are strong; the torch, the washroom, the sky and black scenes break the rule "readable without a torch" and "one key".
- **An iconic sound:** built and measured, not judged by anybody.
- **Chases:** there, but short: c5.02 lasts 40 s for a good runner, everything before it is seconds. It is enough only if 4 is done.
- **Every reaction predicted:** written for every scene, the fourteen scares bend; never compared with a real person.
- **Something in secret that watches (18):** in the code, no picture of a single glimpse yet.
- **With a friend (1, 27, 28):** according to the reports two copies with automatic players play it; I have not checked an end myself. Not seen, not heard, not over the internet.
- **The vacuum that kills (32):** only on Lost. **Hospital (23):** dropped on purpose; it has to be told to him, he asked for it first.
- **Phones (20):** waiting, as he wished.
- For the other rows I have relied on the table in `07-owner-notes-check.md`; I have not checked each one in the running game.

### Repaired at once
- **Sound captions lay on each other and had no dark ground** (seen in c2.08, c3.07, c3.21, c4.01, c5.01, c5.03, Morning). Cause: `.cap` in `Art/UI/ow_ui.uss` was 0 by 0, so the plate was measured as large as the arrow and the rule against overlapping worked with that size. It has room now. Lines at the bottom without a speaker used the same class and so had no ground either and no place of their own; they have their own class now (`nobody`). To be seen in the next build, also at 200 percent.
- **"x46" behind a caption:** the count is shown up to 5 (`HudView.cs`).
- **A task stood over every ending and over its black:** it is taken away when an ending begins (`StoryRunner.cs`).
- c3.03: "Phone's at six percent", because the camera beside it says 84 (`lines/ch3.json`).
- `check_refs.py` knows the endings for two from document 16.
Type check: everything ok, editor part and tests too (compiled, not run). Lines: 2886, 0 wrong. None of it has run in the engine.

The black with voices after Morning: DONE, now about a quarter of a minute. `waits=178` is explained: the menu was reached, and the automatic player with `-continue` paid no attention to it and sat there until its own limit. A person sees the menu as always and cannot hang there.

## Hands, marks of the friend, the epilogue (hands team, 2 January)
DONE in the code; what was only worked out and what was really played is said with each point.
- **Rest.** An empty hand hangs out of the picture, standing, walking and crouching; while he runs a loose fist comes in at the lower edge. Around crank, walkie-talkie, torch, phone and paper the fingers have bends of their own, worked out from the joints of the model (`Grasp`, `Seat` in `Player/Logic/HandLogic.cs`). On the ladder the hands are bound to the rungs (`LadderHands`) and go back to rest with it. Proof: tests `HandsLogicTests`, `PlayerLogicTests`; the model bent by the same numbers and drawn from the true camera. Not proven: nothing of it was looked at in the running game.
- **Zoe's own arms and body.** Whoever plays Zoe had Danny's. `FpArms` and `DannyBody` take hers when they are in the catalog.
- **Band, gloves, plaster, stitch.** `Core/Duo/PairSkin.cs` reads from the state of the night what they wear, `Story/Coop/PairWear.cs` puts it on the own hands, the own body (mirrors) and the friend; the state is the same on both machines, so no new message was needed. The stitch is on the body only: one sees it on the friend, not on oneself. In the car at the end each pulls the gloves off. In co3.06 both pairs of arms have the band.
- **Sounds.** `clap_second` after the clap in the car, from the doors. `friend_wake` where the figure stood when a friend comes back, and for himself. Hoist: the wheel runs (`hoist_wheel_loop`), runs heavy once he sits in it, the lever clicks in when somebody lets go, hands on the rope while he climbs, with the caption "[a rope, hand over hand]". Nobody has heard it.
- **The epilogue.** Whoever quits after the last picture goes on there, with his ending (`SaveData.After`); the credits are not rolled a second time once they are over.
Played without picture and sound (2 January), the code of today in a player of 1 January:
- *Morning* from c5.07 to the menu: exit 0, black with voices 14 to 16 s. Left in the last door scene, left in *Morning*, each went on in the same scene.
- Left while the two officers speak (end.6): came back to the officers, not to the door and not to *Morning*, then the menu, exit 0. Left later, while the number of views stands there: the run counts as over and **Continue** goes to the start of the last chapter, as before. Leaving during the credits themselves was not played, only tested (`RunRulesTests.WhoStopsBehindTheLastPictureGoesOnThere`).
- Night for two, two players on this machine, twice: co2.03 to co2.06, both exit 0, 0 errors; then co2.03 to co2.07, where the host ended at co2.07 with exit 0 and the guest, left alone by that, was stopped by the script. Both were caught in every scene: the log lines `WORN` say that Danny's band went from his right wrist to his left, on his own hands and, in the same moment, on him as the friend sees him. Gloves and stitch did not come up in that run; they are only tested (`PairSkinTests`: every state has its picture, both machines read the same).
- Tests outside the engine: Core 444 passed and 4 need the engine, Player 403 and 1, Story 161, Net 93. Areas and editor part type-checked.
Not proven: no picture of any of it from the running game, nothing heard; the player used had neither the new pictures nor the sounds nor Zoe's arms. `PairWear` starts itself by `RuntimeInitializeOnLoadMethod`: a player whose code alone is exchanged needs it in `RuntimeInitializeOnLoads.json`, a new build has it by itself.

## Attempts to break both nights (2 January)
DONE. All runs are the automatic player with habits (runs, never hides, wanders, touches everything, fumbles, lays the controls down, leaves to the menu and comes back, gets caught at the worst moment), speed 4, without picture and sound. They prove that no scene shuts anybody in; they prove nothing about fear, look or feel. The repairs went in one after another, so the longest runs were made with a state before the last repairs.

The single night, from the first scene to the ending:
- `6_morning` (seed 501, 46 deaths), `4_red_light` (502, 11 deaths), `3_number_eight` (42 deaths): whole, no error.
- `7_take_his_hand`: whole, seed 542, 8 deaths, four returns, no error, after the repair of c3.10 below. Two whole nights before it (523, 541) came one return short.
- `5_viral`: whole, seed 524, 31 deaths, no error, after the repair of c3.09. The same seed had died 22 times in a row in c3.09 before (repaired below).

The night for two, two programs on one machine:
- `co_two`: whole with both pressing the same at once (seed 91 twice); whole with seven freezes and both killed hard; whole with delay, lost packets and the host killed in co2.07; from co2.01 with four freezes and both killed hard (the guest reached the ending, the host's tester gave up waiting for a friend who had laid his controls down for two minutes). Whole once more after the repairs up to co3.04 (seeds 95 and 96, no error).
- `co_none`: whole, seeds 103 and 104, the host leaves for the menu in every scene, no error. `co_one` by the car from co3.02; by his hand as one whole night, seeds 131 and 132, both programs 0, no error, with the code after all repairs. Three other whole nights that began with his hand ended with both at home, because somebody was caught, fumbled, left or let go: the rule.
- Two different sets of lines: the guest is refused with the reason, nobody hangs.

Real faults found and repaired at the cause:
- c3.02: whoever had crossed the rows and came back round the house stood before a shut row for ever; being "across" was asked without the room.
- c3.21: whoever hung the can back on its hook could not end the scene.
- c3.09: whoever could not stand still was taken down there without end (22 times). After three deaths he looks for 13 s instead of 20, after six for 8 s, and nobody is taken any more.
- co1.06: the shaft had two grips, and one of them wound alone for nothing.
- co2.05: the crank laid down by the scene lay there for one and hung on its hook for the other.
- co3.05: whoever was caught outside woke on the roof and never got back; whoever dropped out at the wheel left the car taken; a task was set after the scene was gone (exception); whoever went to the menu on the boards fell through them onto a roof without a way.
- c3.10: the dry daffodil was to be laid on the floor behind the low wall under Nell's window, at the very end of his reach, and the tester never got there; now it lies on that wall. Two whole nights had missed the third return, and with it his hand, by this one.
- The night for two: a host who went to the menu while his friend was still loading the first scene never got him back; the friend played on alone and did not knock any more. Now he knocks as after any other parting.
- co3.05: when a hand had been let go of and somebody looked at him, he stood before that one for minutes, harmless, and blocked the escalator. Now he is dangerous from the moment he sees him.
- Not proven: two nights with a host who wanders (seeds 121 and 122, twice) stopped in co1.03 and co1.08 because the waiting tester gave up; co1.03 was the tester holding on from 18 m and is repaired, co1.08 goes on by itself after 300 s.
- The testers themselves have learnt to pull a folded ladder down, to fetch again what was put down, and to climb over the boards again.


Tests: EditMode at the very end, after all repairs: 2160, passed 2158, failed 1, skipped 1 (`ChaseTests.Table`, a printed table). OPEN, for whoever owns the hiding views: `EveryKindShowsAnotherShareOfTheRoom` still wants no gap in the cloth, and `HideShapes` has given it a slit since 06:39 (0.067 of the view). The run before that change: 2053, passed 2052, failed 0, skipped 1. PlayMode 47, passed 30, failed 1, 16 only on demand. The one, `APractisedChapterEndsWhereItBegan`, stood still until its limit of an hour: the test before it pulls a controller out, and the game of the next test paused for that. The test's tidying up is repaired (`AutoplayTests.Tear`); it and the disturbing one ran again one after the other: 6 of 6 passed.

The PlayMode set was not run again after the last repairs (c3.10, the friend who still loads, co1.03, co3.02, co3.05). `6_morning`, `4_red_light` and `3_number_eight` were not repeated after them either.

Weak: with these habits one dies often (up to 46 times in a night); nobody has looked at whether that is still frightening.
