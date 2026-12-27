# 1 WATCHING: Work Orders for the Five Endings

What has to be done so that `09-endings.md`, `10-player-mind.md` and `11-cast.md` exist in the game. Who decides what: story and conditions 09, versions of scares 10, people 11, blood 17. This file only says who builds what, in which order, and when it is done. If it contradicts one of them, they are right.

Names in `code` are files, fields and ids that exist, unless **new** stands next to them.

---

## 0. The order

Each step can be played and tested when it is finished. Nothing later is needed for it.

| # | Step | Trades | Done when |
|---|---|---|---|
| 1 | **The old list of eight goes.** `Endings` in `Core/Rules.cs`, menu, save | code | no game code outside `EndingBook` knows how many endings there are |
| 2 | **Merge the lines** of `lines-next/` | lines | `python3 tools/story/simulate.py --check` passes with an empty `lines-next/` |
| 3 | **Count.** `Night.Once` at every beat of 09, 2.1, as the beats are written; `[E] Answer`, its second chance, `im fine` | code | the log of a bot night shows every counted beat once, also after three deaths |
| 4 | **Chapter 1 plants** (section 1, first block). They are the cheapest work here and carry the most | code, voice, art | a tester who has seen *The Red Light* says "the shoes" when he sees c1.08 again |
| 5 | **The roof**, c4.10 and c5.21 | code, UI | three nights with different counters write three different texts |
| 6 | **The glass** (c5.07) and *The Red Light*. Always possible, so the game has an end from here on | all | a whole night can be finished |
| 7 | ***Morning***. Same place, same Mom, one set of recordings | all | |
| 8 | ***Viral***. *Morning* played again from outside; needs 7 | all | |
| 9 | **The studio**: c5.05 with the thirty seconds, c5.06 with the hand, *Take His Hand* | all | |
| 10 | ***Number 8***, window scene | all | |
| 11 | **After the end**: officers, credits, `Views: 11` to `Views: 12`, traces on the menu, "From where?" | code, UI | |
| 12 | **The night knows you** (10): `mind.json`, first wave | code, art | |
| 13 | **Supper** and **Occupied** | code, voice | |

If the team has to stop early: 1 to 7 is a complete game with two endings. 8, 9, 10 each add one. 12 and 13 can come after release without anybody noticing a hole.

---

## 1. The beat sheet and the other design files

### For `02-beat-sheet.md`: carried out

**Everything in this section now stands in the beats of 02.** The tables stay as the list of what an ending needs from the night: whoever changes one of these beats looks here first.

**Chapter 0 and 1**

| Beat | Change | Needed by |
|---|---|---|
| c0.01 | the hands on his shoulders have a chip out of one nail (Peeky's, not ours). Looking away counts only after the first "Awww!" | 09, 6 |
| c0.03 | the retake at the door, Zoe's voice message, `saturday!!`, the closet door pushed shut with a foot | 09, 4 and 6 |
| c1.01 | "One for safety." before the last take; "Okay, cut." is four seconds of real black | *Viral*, *Morning* |
| c1.02 | the cap that falls, 25 s; the family that cannot be caught any more: `LOST & FOUND` on the info desk | *Take His Hand* |
| c1.07 | Zoe's banner (`c1_07_zoe_01`) before the call, swiped away; "Do you want me to come get you, after? It's just, it'll be dark." and his "I'm a grown man, Mom. I'm not getting picked up.", taken back in c5.05 and *Morning*; open chain with tag on the outside handle; second push leads to `c1.07b_supper`, not to an ending | all |
| c1.08 | the flashlight stays on the sneakers for one second, then he pulls the curtain straight. **It always ends at the booth:** behind `hide_coffee_sofa` Gary finds everybody on his first round. Flag **new** `gary_saw_him` when he was seen ("Sir. Come on." "Sorry! Bathroom!"). The same voice says "Come on, son." in the morning, once | *The Red Light* |
| c1.11 | No. 7, one hand half raised: "She's waving. ...Hi." | *Number 8* |

**Chapter 2 to 4**

| Beat | Change |
|---|---|
| c2.02 | after 911 and Mom he types to Zoe: `hey. funny story. are you near merryfield`, `Not delivered`. The palm (17) belongs here: right hand |
| c2.04 | "Taking her along is a separate choice" stays. Left behind, she is not lost: c4.03 |
| c3.01 | her warning at the top of the stairs, voicemail 3 at the bottom |
| c3.08 | No. 3 lies on his face in the doorway; `[E] Stand him up`; still possible on the way back |
| c3.09, c4.07 | a mistake here gets **no thumbnail and no joke**. A hand puts him back in place, straightens him, and the scene goes on from there. A laugh would break the two scenes that *Number 8* stands on |
| c3.21 | the eighth crate has an inlay for somebody with a backpack; the label is the one that is stamped over in *Number 8* |
| c4.03 | **second chance for the doll.** If `doll_in_bag` is not set, she sits at the stock-room door, facing the way he went. `[E] Take her`, then "...Okay. Come here." If this beat is ever cut, she sits on the shelf of `LOST & FOUND` in c4.04 |
| c4.07 | "And put the chain back. It's not our mall.", then the chain, link by link, ten seconds of it |
| c4.10 | the order: Zoe's message comes in unopened; voicemail 5; the videos, `Unique viewers: 1` under each; the last three questions he never answered, under `Mom`, each with `[E] Answer`; the text; `Sending...`. New minutes: 3.0 to 4.0, depending on how much he has to say |
| c5.21 | one buzz with the handle in his hand: `Delivered 4:41 AM` |
| c5.05 | thirty seconds as in 09, 3.4 A. The pose holds by itself once the red light is out. N10 can be filmed and does not count |
| c5.06 | the prompt is there for everybody. Without the doll or with fewer than three returns the hand leads nowhere and lets go |

**Section 7** of 02 is one line now, *Endings: `09-endings.md`*, and `ep.01_no_footage` with the three places it can stand (09, 3.7). Sections 8, 9.9 and 9.12 no longer exist.

**Length.** Decided (00, no. 12) and done: the core is **158 minutes** with the ending, what lies beside the way about 50 more for somebody who takes all of it. The sums stand in 02, 9.7. The walking model gives 117 minutes for a reckless player, 186 for a careful one, 191 for somebody who gets lost. Nobody has played it yet. Nothing that an ending counts was cut.

### For the owners of the other files

| File | Change |
|---|---|
| `01-oyun-tasarimi.md` | §7 (table of eight endings, and the sentence that "I wish I'd never done this" falls only twice), mechanic 9 ("Son kapıda basılırsa 8. son açılır"), §4 "İyi son kapısı açık", the line "Menü sekiz kaidedir; her son birini doldurur", §13 first entry: replace all with one pointer to 09 |
| `08-mall-logic.md` | "Outer security shutter behind laminated glass": the shutter is **inside**, then glass, then the chain outside. *The Red Light*, *Morning* and *Number 8* are all seen through that glass |
| `14-night-map.md` | the cut list: with c4.03 the doll's second chance has to move to c4.04. New places: section 4 |
| `16-two-player-and-modes.md` | §"by ending": *Morning* needs eight answers, or seven with two returns; *Viral* seven clips of the night, or six if they are not fewer than the answers. The speedrun row c4.10: the open questions come in while he walks, up to three of them, 2 to 3 s each. `Endings.Index(id) <= 2` goes with step 1 |

---

## 2. Code

### 2.1 Endings, save, menu (steps 1, 3, 11)

Already there and right: `Condition`, `EndingBook`, `NightCounters` (`Core/EndingRules.cs`), `NightRun`, the nights of 09 as tests (`NightRulesTests.cs`), `Told` slots and weak leans in `Core/Mind.cs`.

| Where | What |
|---|---|
| `Core/Rules.cs`, `Endings` | `All`, `State`, `Resolve` go. Ids stay as constants. `Index` stays for old saves, but nothing is decided by it. `BranchCheckpoint` goes (see "From where?"). `RunRulesTests` lines that test `Resolve` go with it |
| `Story/Engine/StoryRunner.cs` | at the end of c5.05, c5.06 and c5.07: `EndingBook.Current.Resolve(window, night)`. Null: the night goes on. Otherwise play the beat `scene`. Raise **new** `Ev.EndingDecided` before the scene (the speedrun clock stops there) |
| same, `ClosetClock` | no ending any more: 75 s, `c2.95_occupied`, once per run |
| `Story/Chapters/Endings.Home.cs` | becomes `c1.07b_supper`. No `FinishEnding`, no laptop closed on us. It ends in the mall at 8:52 |
| the beats | `G.Run.Night.Once(counter, beat)` at every row of 09, 2.1. Refusals only on what somebody meant (the paragraph under the table) |
| `Core/GameState.cs`, `FinishEnding` | save the id, not a number. `zero_watching` belongs to `end.6_morning`, not to number 8. Conversion for old files: 3 to 7 keep their meaning, 1, 2 and 8 are dropped |
| `Tests/EditMode/Core/NightRulesTests.cs` | already follows 09, 2.4, also the plinth that is offered up to three refusals. Every row that is added there is a new case here |
| **Night text** | `EndingBook.NightText("c4.10", ...)` is asked **when the first letter is typed**, after the late answers, and written to the flag `night_text` |
| **"From where?"** | `SaveData.Branches`: one copy at the first checkpoint of every chapter, on every difficulty. After an ending "Continue" lists them by name. Loading one keeps nothing from later: counters, `night_text`, doll and habits are those of that moment |
| `UI/Service/UIService.Menu.cs`, `UI/Logic/Flow.cs` | the eight slots and `Seen(n)` go. The window is scenery. Traces come from `menu` of the endings that were played (09, 5) |
| **After everything** | black, one `mouse_click`, `Views: 11` turns to `Views: 12` (`NgPlus.PageViews`), 3 s, menu. After every ending, not skippable, because it is three seconds |

**Start check:** `EndingBook.Current` is read when the game starts, not at the door. A broken file must stop the first minute, not the fourth hour.

### 2.2 Answers (step 3)

One component, **new** `AnswerPrompt`, owned by the queue of 09, 6.1.
- `[E]` held for .4 s, and only while nothing else is in focus. If an object comes into focus the prompt goes pale and stays.
- States per question: *open* (20 s), *waits* (until nothing is within 18 m), *open again* (until she writes again), *thumb* (`ui_im_fine`, one buzz), *roof*. Saved with the run; a death puts *open* back to *waits*.
- After the second *thumb*: `mind_mom_16`, once.
- *Roof:* the last three questions that are not answered, oldest first, texts under `Mom`. Resting on one for 1 s shows the prompt. Late answers are `c2_01_reply_02`, `c2_07_reply_02`, `c3_07_reply_02`, `c4_06_reply_02`; the other four use the same recording as before. No answer from her, only `typing...`, 3 s.
- A voicemail counts when it was heard to the end. `Hold [E]: Stop` (`ui_vm_stop`). Heard in an earlier run: skipping counts.

### 2.3 What the camera must be able to do (steps 6 to 10)

The camera is a character, and four things it does carry an ending. All of them are small, none exists.

| Ability | Where | Values |
|---|---|---|
| **It sinks by itself**, half a beat (.35 s) after the word that asks for it | *Morning* 9, *Viral* 7, *Take His Hand* C3 | *Morning* 2.7 to 1.9 m in 1.6 s and no further. *Viral* to eye height of Mom in two steps ("Lower." / "Little lower."). *Hand* to .95 m in 2.4 s, a little sway at the end, and it stays there |
| **It walks** | *The Red Light* A13 | 1.1 m/s, step sound `peeky_step` slowed to .8, half a beat after the picture moves |
| **It is a place** | *The Red Light* C | fixed behind the slats, only turns, ±35°; a red dot of 4 cm where the centre of the picture meets the room, .5 s late, brighter with the time spent on Danny |
| **It is shut up in something** | *Number 8* B, *Hand* B4 | edge of two eye holes; fog from inside. `IPlayer.GlassFog` exists |

**[Film]** does something in each and never decides one: 09, 3.0 (5), 3.1 C7, 3.2 (10), 3.3 "the kind way out". Test each of them once with the button held down through the whole scene.

### 2.4 The scenes

- **Closet (3.1 C).** Time without him within 12° adds up: 20 s, growing by the time he was looked at, to 40 at most. Then the door closes over 3 s; [Film] starts the same. After 2:30 Mom closes it. The clock is `RunTime`, still counting while one looks at it.
- **Knock (3.2).** `[E]` or 15 s.
- **Takes (3.3).** Take two starts on [Film] or after 15 s. Peeky stands in the glass as far back as the hall goes (take one), half way (take two), behind her shoulder (take three). He is never seen moving.
- **Plinth (3.4 A).** From "red light out" the pose needs no button, whatever is set in the options (hold or toggle). Only movement on purpose steps down: stick beyond .5 or a key, not the mouse. No refusal all night: the first press does nothing for 1 s. `plinth_seconds` counts in one go; `plinth_input` needs .3 s of eyes or breath in the last 15 s; pause and loss of focus stop the count.
- **Window (3.4 B).** Three moments in which she looks away. Not used: the hand goes up by itself after 6 s.
- **Hand (3.5).** Prompt when he is not in the centre and nearer than 2 m. No doll or fewer than three returns: 10 s in a circle, then it opens. Otherwise the way: 11 m, walking backwards, he pulls toward the applause with .4 of the walking force, twice.
- **Officers (3.7).** `epilogue` = `middle`, `after`, `coda`. `Footage.cs` records already; still needed are the player and the shot list. In the coda there is no picture at all.

### 2.5 The night knows you (step 12)

- **New** `StreamingAssets/mind.json` from the table of 10, 3. `Told` for slots 3, 8, 11, 14. First wave: all versions of those four, TALK+ of 2 and 13. A version that is not built is left out of the file, and `Mind` goes on to the next one by itself.
- **New** `NightStills`: 512 by 288, at most one per beat and forty a night, folder beside the save (10, 7). Slot 11 shows twelve of them.
- `-habits LOOK=.6,HIDE=-.5` exists. Play the first wave once with each habit at its end.

---

## 3. Lines and voice

**Merge.** `chapters_next`, `endings_next`, `mind_next`, `ui_next` into `StreamingAssets/lines`; then `moved.txt` line by line; then delete the ids of `retired.txt`. `docs` and lines are checked against each other by `check_files.py`, so do it in one go.

**To record:** 164 lines, about 900 words. Nothing of the old cast has been recorded yet, so nothing is thrown away.

| Voice | New lines | What to watch |
|---|---|---|
| Danny | 83 | a man of 29, chest voice, 105 to 125 Hz, dry (00, point 15); the camera voice sits a little higher and always has a next sentence. The four late answers are said on a roof at three in the morning: no camera voice |
| Mom | 24 | *Morning* first. `e6_mom_04`, `e6_mom_05` and "I'm here. I'm here." are used again in *Viral* and *Take His Hand*: **one take, not three**. `e6_mom_09` and `e5_take_mom_06` are the same words and **not** the same take |
| Gary (`guard`) | 18 | he never apologizes in words. "Sir. Come on." (c1.08) and "Come on, son." (*The Red Light*) are the same two notes; the second is said without noticing. "'Night, everybody." is the recording of c1.08 |
| Officers | 17 | bored. The coda is read off a form |
| Zoe | 14 | sitting on a curb, talking to a dummy because it is easier |
| Nell, Ricky, kid, Dad, Danny at seven, girl | 9 | tapes and home video |
| **New:** `guard_young` | 2 | Gary, thirty-six. Same tune on "'Night, everybody." as thirty years later |

"I'm fine." is recorded with Danny and Nell in the same tune (`t2_nell_01`, `e4_danny_22`). It is heard once or twice in a night and should be recognized without anybody pointing at it.

**Treatments** in `tools/tts/cast.json`: 09, 7. One rule there is out of date: `^e1_(mom_0[3-7]|danny_0[3-7])` with `lid`. Nobody closes a laptop on us any more. Mom's lines become `door`, Danny's stay clean.

---

## 4. Places and models

| What | For | State |
|---|---|---|
| **The lot** outside `main_doors`: forecourt, wet asphalt, one sodium lamp, 60 m deep, a road edge | all five | not in `layout.json` (version 1). Needed first; one place, four times of light (evening, five in the morning, Saturday near midnight, daylight). The two-player night uses the same place: 16, the car and the line at z 58 |
| `main_doors` as in 09, 3.0: shutter inside, laminated glass, chain, tag, outside handle that can come off | all | the door exists, the rest does not |
| `crank_box`, `shutter_shaft` | c5.07 | box exists, shaft does not |
| roof seat, `roof_seat` | c4.10 | new, 14 |
| **His room, some nights later:** a man's room in which a boy has been kept (00, point 15): the boy's posters, nine moving boxes along the wall, two of them open now; tape over every light, the warm jacket on the door, the closet with **slats that light falls through** and a door that closes from inside | *Red Light* C | `bedroom.fbx` exists, seen from the webcam only. The view out of the closet needs the wall with the desk, the bed and the line under the door |
| crate with inlay and two labels, `crate_open` | c3.21, *Number 8* | crate exists |
| bolt cutter; jack handle; broken door handle with chain; cap; sheet of paper `MISSING` with his picture (29, two days of beard); Zoe's roll of tape | endings | new, all small |
| candle N, daffodil, name tag 8, plinth 8, smartphone, porcelain hand | all | exist |
| **Mom**: coat over nightgown, slippers. Face **once** (*Viral*, take three); everywhere else light from behind | *Morning*, *Viral*, *Red Light* C | new figure. The one face in the game that has to be good |
| **Gary**: cap, jacket, flashlight, whistle. Mostly a shape | c1.08, *Red Light* | new figure |
| **Zoe**: hood, phone light on her face | *Number 8* | new figure, shared with the two-player night |
| two officers against the light | c4.07 | new, no faces |
| Danny: hand bare / cut / bandaged / bandaged and dirty / whole (as mannequin); figure in red hoodie and open canvas jacket on plinth 8 | 17, all | `Danny.fbx`, `Danny_FP.fbx`; five states of one hand |
| Peeky: chip out of one nail, safety pin, the gold star the boy stuck on him in c1.02 | *Hand*, *Viral* | on `Peeky.fbx` |
| Body movement: kneeling pull up by a hand; forehead to forehead; coat put on somebody; sitting down along a wall; walking backwards hand in hand; sitting down off a plinth, seven figures | | none exists. *Take His Hand* needs the most |

---

## 5. Light

| Scene | The light says | How |
|---|---|---|
| c5.07 | there is a morning, and glass in front of it | hall black, one emergency lamp behind; blue from outside, 4 % brighter every ten seconds while he waits |
| *Red Light* A | an old habit looks for him | one flashlight along the glass, window by window, stops, **comes back**. Lower than faces |
| *Red Light* C | a safe room | warm line under the door; monitor; stripes over our own picture. The last stripe is 2 cm wide and lies on the clock |
| *Morning* | too fast, too bright | two high beams, wipers in front of them; long shadows of the grille bars. At the end red through fingers |
| *Viral* | the same light, used | take three is the best lit picture of the game, and it should make one a little sick |
| *Number 8* | somebody waits out there | one lamp behind Zoe, her phone from below; two headlights 50 m away, full at the very end, then moving |
| *Hand* | first the lamp, then only what he carries | single spot; candle; it passes seven faces and leaves |

Red is only where something records: his camera, Peeky's eye, the dot in the room. In *Morning* the red through his fingers is the first red that is alive.

---

## 6. Sound

**Exists and is used as it is:** `applause_*`, `applause_to_one`, `peeky_step`, `mannequin_scrape`, `lens`, `mouse_click`, `cloth_move`, `plate_set`, `door_house`, `phone_buzz`, `phone_ringtone_loop`, `amb_house_night`, `amb_pc_fan`, `amb_outside`, `EndingWarm`, `EndingCold`, `MenuMorning`.

**New:**
1. chain through door handles, on and off, link by link; chain that ticks against glass
2. bolt cutter through a chain; jack handle on a door handle, three blows, the third is another one; the handle on asphalt
3. truck and small car: arrive, idle, door, leave. Wipers on dry glass. A flashlight clicked against a belt; **a whistle that knocks against a zipper** (Gary, all night: c1.08 and *Red Light*)
4. slippers: on tiles, on carpet, three steps, a stop, three steps back; somebody sliding down a wall
5. closet door with slats, from inside; hangers
6. tape torn off a roll, paper on glass; a curb, wet jeans
7. **tock**: two lacquered hands. Record it properly. The whole game goes toward this sound
8. figures sitting down, one scrape each: six for the six, a small one for Nell, one for us in the dark at the very end
9. first birds; a road far away

**The four notes.** Three of them are the jingle all night. The fourth comes three times in the endings, once each: real piano over "I'm here. I'm here." (*Morning*), in the dark after the closet has shut (*The Red Light*), and after the last scrape (*Take His Hand*). *Viral* and *Number 8* never get it. Take it out everywhere else in Chapter 5, except the soft ones under returns.

**Silence.** After the squeezed doll in *Take His Hand*: exactly as long as the laugh in tape 6. Measure it in the final cut of the tape and use the same number. After "nice video": five seconds. Nobody fills these.

---

## 7. Tests

1. `python3 tools/story/simulate.py --check` after every change to 09, `endings.json` or lines; the whole run (`--seed 1`, 2, 3) after a change to conditions or to 10.
2. EditMode: the nights of 09, 2.4; every beat of `counts` can be reached by the runner; `Once` after a death; a file from before step 1 loads.
3. Bot, one night per ending, with `-habits` at 0, at speed 8; then the same with a quit and a reload in every window.
4. **By hand, with nobody helping:** stand still on plinth 8 because you are afraid of moving. You must get down. Then put the controller down and leave the room: the night must not end.
5. **Watch people, not numbers.** Ten first players. After the ending ask one thing: *What happened, and why?* The endings work if they answer with something they did hours earlier. If they say "I pressed the wrong button", the thirty seconds or the hand are wrong. If nobody ever gets *Number 8*, tune as in 09, 2.3.
