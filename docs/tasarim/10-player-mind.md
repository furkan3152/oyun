# 1 WATCHING: The Night Knows How You Play (binding)

The owner: **characters, fear, light, structure, number of people, story: all of it must take shape according to the player's psychology and way of playing.**

The heart of replay value. Two people who tell each other about this game should find out that they were in the same building on different nights. Nobody may ever feel a system: no meter, no comment, no "the game will adapt". It feels like a place that has noticed you.

**The principle.** Learn what the player does to feel safe. Let it work. Then, once per chapter, let exactly that be the wrong thing. After that let it work again.
Someone who hides is not afraid of being chased. They are afraid that the hiding place is taken.

---

## 1. What is read
Seven habits and one state. A habit has two ends; both are good ways to play.

| Habit | + | − | Read from (one chance = one entry *for* or *against*) |
|---|---|---|---|
| **LOOK** | stares | looks away | Peeky in view, 26 m or nearer, nothing in between: centered longer than 1.2 s = for; centered less than .4 s in all while he stood on screen for 3 s = against. In between: nothing. Mannequins never count, watching them is the rule |
| **SHOW** | films, poses | keeps it to himself | a film spot offered and in view: filmed / passed. By day: further takes at the fountain, photo strip, poses |
| **TALK** | answers | stays silent | answer prompt, Mom's call, voicemails: answered or heard to the end / ignored in a **quiet** moment. Ignored in danger is no entry |
| **HIDE** | hides | runs | a threat comes near (18 m) while a hiding place (8 m) and a free way both exist: goes in within 6 s / runs 3 s or more. Staying 15 s longer than needed = half an entry for |
| **PROBE** | opens everything | goes straight | a side room or two optional things in reach: used / passed |
| **CARE** | goes back | goes on | something fallen, dropped or left behind was in the middle of the view for a second: helped / left. Never seen = no entry |
| **OBEY** | does as told | refuses | signs, `DON'T MOVE.`, clap prompts, orders on the speaker: followed / not |

**STRAIN** (0 to 1, starts at .2) is how much it is getting to them **now**. It drives relief and help, never the choice of a scare.

| Up | Down |
|---|---|
| +.15 a death on this checkpoint | −.10 a task done |
| +.10 a catch | −.05 for every 30 s of relief |
| +.05 a failed breath | −.05 a joke or a voicemail heard to its end |
| +.05 for every minute without getting anywhere, or running in circles | |

Three things are deliberately not read: the speed of the mouse as "nerves", anything about the person (time of day, name, system, microphone, camera), and how good somebody is.

### 1.1 From entries to a lean
```
lean = (for − against) / (for + against + 3)                     −1 … +1
a habit is ON from .40, OFF again below .25
at every border from the one into Chapter 3 on: for and against × .8     old behavior fades, new behavior counts
```
- One entry gives .25, two of the same kind give .40. So **nothing ever follows from a single act.**
- **Slots 3, 8, 11 and 14 are never neutral for somebody who has shown a habit.** They are the ones people tell each other about. If no habit with a version there is ON, the strongest such lean from .20 on counts as if it were, provided it has at least three entries on its side in this run. The other ten keep the strict rule.
- Leans are read only when a beat begins, saved with the checkpoint and kept through death. Same behavior, same night. **No dice anywhere.**
- Equal leans: fixed order LOOK, HIDE, SHOW, TALK, CARE, PROBE, OBEY.
- Checked with `tools/story/simulate.py` on thousands of simulated nights: one wrong reading, at any place, never turned a clear lean round; in two of three cases the night stays exactly the same, on average less than one slot of fourteen changes. Twelve kinds of players can be told apart from the seven leans alone in about 70% of cases (chance: 8%). On average 8 to 9 of the 14 slots are bent, 5 to 6 stay neutral; for people who show little of themselves (sceptics, first-time players, people who take breaks) it is 7. These are numbers from a model, not from players; `.40`, `3` and `.8` are the first things to tune in tests.

The counters for the endings (`09-endings.md`, 2.1) are separate, plain and never fade. A habit may bend a scare. It never picks an ending.

### 1.2 Fair to every hand
- **Mouse or gamepad:** gaze is measured in degrees of the view and in seconds, never in mouse travel, after 120 ms of smoothing. Flinching takes longer on a stick, so the time limits of LOOK are multiplied by the player's own turning time: median time for a 90° turn during the free play of Chapter 1, divided by .35 s, limited to ×1 to ×2.2. Changing the device starts that measurement again.
- **Own tempo:** all waiting times (20 s, 6 s, 3 s) are multiplied by the player's own reaction in Chapters 0 and 1, ×1 to ×2. Slow hands are not a character.
- **Accessibility settings never count as behavior.** Toggles: only the result is read, not the holding. Rhythm assist: breath is not read. High field of view: no effect, degrees stay degrees. Reduced sensitive content: a variant with a face close up is replaced by the neutral one. Reduced flicker: no variant uses flicker as information.
- **Every sound that decides something has a caption and a visible sign.** A deaf player gets the same variant, not a different one.
- **Not read:** pause, menus, window without focus, controller lost, scenes without control, the first 8 s after a checkpoint, all of Chapter 0 except three marked spots, ten seconds without any input. After a new start of the program: the first 90 s are not read, STRAIN is set to .2, and the first thing the night offers is a quiet one.
- **Speedrun mode:** always the neutral night, for equal times. **Two players:** scares both can see are neutral; phone, chat and text bend for each alone. **Autoplay bot:** `-habits LOOK=.6,HIDE=-.5` sets leans for a test.

### 1.3 Where it is read
A habit can only bend a scare if there were chances to show it before. This is the whole list; `×2` means two chances. **New** ones are small things in places that exist. `c4.90` is optional, everything else lies on the way.

| Habit | Day (Ch. 0, 1) | Ch. 2 | Ch. 3 | Ch. 4 |
|---|---|---|---|---|
| **LOOK** | c1.02 ×2, c1.07 | c2.06 ×2, c2.08 ×2 | c3.06 ×2 | c4.02 ×2, c4.06 ×2 |
| **SHOW** | c1.01 ×2, c1.02, c1.08 | c2.04, c2.05, c2.06, c2.07 | c3.02, c3.06, c3.08 | c4.02, c4.04 |
| **TALK** | c1.07 ×2 | c2.01, c2.07, c2.09 | c3.01, c3.07, c3.11 | c4.01, c4.06, c4.08 |
| **HIDE** | c1.08 ×2 | c2.02, c2.05, c2.07 ×2, c2.08 | c3.01, c3.02, c3.04, c3.07 ×2 | c4.03 ×2, c4.06 ×2 |
| **PROBE** | c0.02, c0.03, c1.05, c1.09 | c2.04, c2.05, c2.07, c2.09 | c3.02, c3.04 ×2, c3.05, c3.08 | c4.02, c4.03, c4.04 ×2 |
| **CARE** | c1.02, c1.07 | c2.04 | c3.02, c3.05, c3.08, c3.10 | c4.90 |
| **OBEY** | c0.01, c1.02, c1.08 | c2.04 | c3.03, c3.04, c3.09, c3.10 | c4.07 |

**New, and why the early slots need them**
- **The mascot stays on the ground floor until closing** (LOOK). Tame, jaw closed, he waddles past once more after the hug and waves near the doors during the call. Until now nobody could show by day whether he likes looking at him.
- **The call is two chances** (TALK): picking up, and staying on the line.
- **The guard makes two rounds** (HIDE), 40 s apart, inside the same 90 s. Sitting in the booth or behind a counter when he comes = for; keeping one shop ahead of him = against. Both work, both are what the task asks for.
- **The sound of slot 2 is itself a chance** (HIDE), c2.02, harmless: behind the nearest cover within 6 s, or off at a run. Nothing is added; it is only read.
- **A stuffed rabbit on the edge of the fountain**, c1.07 (CARE). On the info desk stands a box, `LOST & FOUND`. Whoever puts it in finds the rabbit on the shelf of the same name in c4.04, sitting up. It counts for the habit, not for `night_returns`.
- **A square of tape in front of the mascot**, `PLEASE WAIT HERE`, c1.02 (OBEY), empty hall, nobody queuing. The same square lies among the mannequins in slot 10.
- **A bell on the info desk**, `PLEASE RING FOR SERVICE`, c2.04 (OBEY). Whoever rings it hears it go through the whole dark building, and nothing comes. Whoever does not, reaches over the counter for the map.

A picked bit of Chapter 1 that was not played (c1.05) gives no entry. The beats that `14-night-map.md` added (c2.21 to c2.23, c3.21, c4.21 to c4.25, c5.21) are not read and are the same for everybody, with one exception: c4.21 belongs to slot 13.

---

## 2. What bends

| Instrument | How it bends | It never |
|---|---|---|
| **Which scare** | 14 slots (section 3), each with a neutral version and three to six others | gets more than the five big scares of the beat sheet |
| **Order and distance** | LOOK+: he stands where one looks anyway, at ends of corridors, and further off. LOOK−: he is beside the way and in reflections, nearer, and heard first | spawns closer than 7 m or in view |
| **Mannequin poses** | they repeat what the player does: SHOW+ an arm stretched as with a phone, HIDE+ crouching between coats, HIDE− mid-run, LOOK+ faces at eye level, CARE+ one hand at another's shoulder, OBEY+ all pointing the right way | makes a pose unreadable: the raised hand of the ones that reach stays |
| **Light** | HIDE+: one lamp more near hiding places. HIDE−: long halls with light at the far end. SHOW+: subjects stand in good light. PROBE+: a shine under a door that is worth it | hides the way forward |
| **Chat voice** | who speaks up. LOOK+ `jojo.wav`, `hallmonitor`; SHOW+ `tina_m`; HIDE+ `rkowalski_`; HIDE− `coach_phil`; PROBE+ `marcy.g`; CARE+ and OBEY+ `deb.from.shoes`. One such line per beat at most, 10 per night | says what somebody "is"; it comments one act, seconds ago |
| **Mom's messages** | she notices what a mother notices: that he does not stop, that his eyes look sore, that he left someone lying there. If the last message was answered: **one true warning** in the next dangerous room | writes within 60 s of her voice; uses numbers; tells him how to play |
| **Music and room** | HIDE+: when he is safe, the room gets loud (pipes, own pulse), and one hears what is outside. HIDE−: the beat takes his step, then drops it. SHOW+: applause is mixed under everything he films. CARE+: the fourth note, quiet, under the act | plays the fourth note in danger (signature rule) |
| **Relief** | length by STRAIN: 28 to 50 s as now, up to 70 s above .7, never below 28, counted only while nothing is near (section 7). **Kind** by habit: hiders get a safe place, runners a long clear hall, talkers Mom, filmers the crowd, explorers a find, carers something that stayed right | is announced |
| **Chase** | the way in Chapter 5 is the same for all; what helps on it differs (slot 14). Third death on one checkpoint: 15% easier, as now, never on Lost | changes an enemy's speed by more than 10% because of a habit. No habit makes the game harder |
| **Danny** | one line per habit and night, about himself: "I'm getting good at this. Being furniture." | lectures |

---

## 3. The fourteen slots
**Gift**: the habit pays. **Turn**: the habit is the way in. Because a habit is only ON after it has been used with success at least twice, a turn never meets a beginner.
**Choice at each slot:**
1. All versions whose habit is ON. A turn on the same habit needs 10 minutes since the last one.
2. After a turn, gifts come first. Then the strongest lean.
3. If that would be the same habit as in the slot before and the next one is almost as strong (within .15), take the next one.
4. One habit fills at most 2 slots running, and at most 5 of the 14. After that it steps aside for the next one. Somebody who only films would otherwise see through the night by its third phone joke.
5. Slots 3, 8, 11 and 14: nothing left, then the weaker lean of 1.1 (from .20, at least three entries). The limits of 1 and 4 hold there too.
6. Nothing left: the neutral version, which is the beat sheet as written.

Marked * are the big scares.

| # | Beat | Neutral | Gift | Turn |
|---|---|---|---|---|
| 1 | c1.10, lap 2 | one cone stands upright again | PROBE+ it stands in front of a shop he poked about in, and the grille there is up by a hand. CARE+ the gold star the kid gave him is stuck on its tip. SHOW+ a figure in Bellamy's window has a hand up as if it held a phone | |
| 2 | c2.02, first sound in the dark | one scrape, far, upstairs | HIDE+ curtain rings: the booth he hid in is being closed. HIDE− steps that stop half a beat after his. LOOK− somebody hums three notes behind him, not near. TALK+ the phone on the info desk rings once and stops when he speaks | |
| 3* | c2.05, the wires | it is beside him, copying his crouch | | LOOK+ its face is at his eye level, head tilted as his view was. HIDE+ it is gone; one hand is parting the coats in the rack, from inside. HIDE− it is in the exit, caught in a running step. SHOW+ beside him, one arm out, face to where a lens would be |
| 4 | c2.06, under the lamp | the lamp ahead, 18 m | LOOK+ the end of the longest straight, 26 m: more time to notice what looking does. LOOK− he is not ahead but in the shop glass beside the way; eyes on the tiles, and he falls back. OBEY− `dont look at it` comes before anything is there to look at | |
| 5 | c2.07, arcade | a cabinet says his name | SHOW+ a cabinet shows his last clip, with applause. PROBE+ the cabinet he played by day: line 8 of the high scores is `DE`. HIDE− machines start ahead of him, each a little earlier than he gets there | |
| 6 | c2.10, music is on | figures lit in all windows | CARE+ the lamp on No. 7 stays on three seconds longer than all others. OBEY+ `THIS WAY TO THE SHOW` lights up, and all of them point, correctly | LOOK+ in one window stands no mannequin but something tall and ochre, posing as one. SHOW+ they pose for the phone; when it sinks they stop |
| 7 | c3.01, the bulb | it stands, bulb off, it is nearer | TALK+ `when the bulb goes out stand still . it is six seconds`. HIDE+ a locker at the foot of the stairs stands open, lit, empty | HIDE− it is not behind him but below, where he would run to; the bulb shows it once before. LOOK− it comes from the side he keeps turning away from, and only the light holds it: this one must be looked at |
| 8* | c3.02, sixty-one | the lamp behind goes out, all sixty face him | | LOOK+ the sixty-first is the one he has looked at longest. PROBE+ it stands in the first row, which he has counted and left. SHOW+ it holds its hand as around a phone, and the whir comes from there. HIDE+ it is under the dust sheet in the corner; the sheet has knees. HIDE− it is in the doorway he came through |
| 9 | c3.06, feet on the glass | two feet, walking along | LOOK+ a strip under the steel beams where looking costs nothing. LOOK− his shadow lies on the floor before him: who walks in its rhythm is safe | SHOW+ the light of the recording phone is a stare too; the feet stop when `REC` begins |
| 10 | c3.08, lights on | twelve, mid-reach | CARE+ who stands No. 3 up has a door nobody passes any more. OBEY− the short way leads past `STAFF ONLY` and is free | CARE− the figure that lay on the floor among the sixty, and that he stepped over, stands nearest, dust on its cheek. OBEY+ `PLEASE WAIT HERE`, a square of tape on the floor, in the middle of them |
| 11* | c4.02, all screens | twelve screens, twelve true moments of this very night, seen from behind and from a little too high; the last one is now | CARE+ everything he put right, still right; on the last screen a seamed hand moves the candle a little straighter | LOOK+ on every screen he stands where the eye rests. SHOW+ his own clips of tonight, from the other side. HIDE+ every place he hid in, one per screen, live, empty; in the last one the door is just being closed. HIDE− the hall he ran down, again and again; on one screen half a beat late, and that is not him. PROBE+ the rooms he has not been in, with the light on |
| 12 | c4.03, toys | toys all over the aisles | HIDE+ a play tent from which one sees the rhythm of the aisle lights. PROBE+ the display switch behind the counter turns off one shelf. LOOK− glass eyes near the floor shine along the free way | HIDE− they lie where one runs; the sides are clear |
| 13 | c4.06, in the dark | the wall, the count of steps | TALK+ `turn your sound down danny . it listens`. OBEY− the task is in Danny's own words, not on the screen | HIDE+ here only curtain rings, from the kind of place he used most; in c4.21 it is taken, warm, somebody breathes. LOOK+ he stands where one would check; only the floor is free. LOOK− for one step the wall under his palm is another palm |
| 14 | c5.02, the loop | figures pointing the way, fallen cones | CARE+ No. 3 stands in Peeky's way, once, one hand up like a doorman: three seconds. HIDE− every door on the way is held open. HIDE+ halfway a door with `OCCUPIED` on it stands open: eight seconds of breath. PROBE+ the gap behind the clothes rail has a light on | LOOK+ in each shop window ahead his reflection comes toward the player while he is behind. SHOW+ the screens in the windows show the run from the front, and the applause swallows his steps |

**Slot 11 always tells the truth.** In every version the twelve screens show what this player did tonight, at the places where it happened: the version only decides which twelve. The game takes the pictures while they happen (section 7); it never stages one.

Slots 3, 8 and 11 are three of the five big scares; the other two, c3.09 (the hand on the chin) and c5.01 (at the crank), are the same for everybody, so that people have something in common to talk about.

**Always, for every version:** two ways out or one and a hiding place; readable without the sound; no version is needed to understand the story; what is lost by a version is time or nerve, never an item, a tape or an ending.

**Order of building.** The neutral versions exist first, so the game is complete without any of this. **First wave:** all versions of slots 3, 8, 11 and 14, because people talk about them, and TALK+ of slots 2 and 13 (a phone that rings once, a message). That is 23 of the 58, and it is enough to ship. **Second wave:** the rest, slot by slot, only when the first wave has been seen to work on people. Until then a missing version counts as "not there" and the slot goes on to the next rule. Most versions are only a place, a pose and a sound; none needs a new room.

**Second playthrough.** Leans start at 30% of the last run's entries. A slot never shows a version the player has seen in an earlier run while another allowed one is left: first the other habits that are ON, then the neutral one, then unseen ones in the order of the table. Even somebody who plays exactly the same way has a different second and third night.

---

## 4. Moment by moment
Consistent with the stages in `13-progression.md`, section 2.

| Moment | They feel | They expect | They do | The game does |
|---|---|---|---|---|
| c0.01 hands on the shoulders | "what is this" | a jump scare | hold still, or test it | nothing. It counts whether they looked away. Cut to noon light |
| c0.02 to c0.03 his room | at home, a little sorry for him | a tutorial | click everything | the closet, the plate, the retake: funny. No reading except two marked spots |
| c1.01 fountain | fun | to be told what to do | film, repeat takes | first SHOW entries. "Okay, cut." is really black |
| c1.02 the mascot | "aw" | nothing | hug, laugh | teaches his rule for free. The cap on the floor: 25 s, then the family is gone, no comment |
| c1.05 free play | freedom | a time limit | try rides, or go looking | PROBE, own turning time, own tempo, walking speed |
| c1.07 the call | a warm sting | a choice menu | brush her off, some stay on | TALK. The doors work. Supper, for those who push twice |
| c1.08 closing | a child in a hiding place | to be thrown out | hold still; some step out to him | first HIDE and OBEY. Gary is kind both ways |
| c1.09 to c1.11 all ours | joy | trouble any moment | race, slide | gives the joy whole. Slot 1. c1.11 without a word: the picture is moving and nobody holds it |
| c1.12 to c2.01 dark | the floor is gone | a monster now | turn round and round | nobody is there. Her first message. 40 s of nothing |
| c2.02 the exit | "let's just leave" | a door that opens later | push, throw a chair, call | the building behaves like a building. Slot 2 |
| c2.04 the doll | tenderness, suspicion | that she will talk later | take her, mostly | she does as she is told. Left behind: one quiet "Good luck" to his back |
| c2.05 wires | exposed back | it moves when I look away | look round after each wire, or rush | first it does not move at all. Then slot 3 |
| c2.06 the lamp | proud of the new rule | staring holds everything | stare | slot 4. The rule that just saved them pulls him near |
| c2.22, c2.23 a small room with a door | "door, small room, breathe" | to be found | keep still | shoes under the door, a tap turned off. Then the first thing they have repaired, and 90 s in which nothing comes |
| c2.95 Occupied | "I'll just stay here" | to be found | wait, joke | a pretzel, then the politest door in the building. Never for people who do not hide long |
| c2.09 the cinema | ready to scream | it is happening now | sit upright for four minutes | nothing happens. Real relief; the chat is nice; she remembers the ad |
| c2.10 music | relief | safe for a while | walk upright | slot 6, then dark on the stairs |
| c3.01 down | trespassing | something at the bottom | light ahead, step by step | slot 7. The rule changes: looking needs light |
| c3.02 counting | a clever kind of fear | a puzzle with a trick | count twice, touch tags | slot 8 |
| c3.03, c3.04 the tapes | pleasure, then a bad taste | exposition | clap, because it says so | asks nothing twice. Who does not clap is looked at by one person in the crowd |
| c3.21 the dock | the biggest hope of the night | a door to the yard | haul the chain | the inside of a trailer. The eighth crate is lined for somebody with a backpack |
| c3.05 chapel | rest | a cheap scare in a chapel | whisper, stand still | nothing. A draft, one candle. Whoever relights it hears a fourth note |
| c3.06 feet above | small | him to break through | look up, look down | slot 9 |
| c3.07, c3.08 light | "never again in the dark" | light means safe | pull the lever, turn round | slot 10. No. 3 on his face |
| c3.09 plinth 7 | shame, holding their breath | to be killed if they twitch | hold | he turns their chin. The same for everybody |
| c3.10 the real sound | caught | a revelation in words | wave, because it says so | no music, no comment, no chat for 30 s. The daffodil lies there |
| c4.01 to c4.03 watched | "that is this room" | somebody behind them | turn round | slots 11 and 12. The favorite kind of place has rung its curtain rings once |
| c4.06 in the dark | helpless | him, any second | hand on the wall | slot 13 |
| c4.21 the made-up rooms | tenderness and dread | to be dragged out | hide, or switch the lamps on again | he puts the house to bed. Slot 13, HIDE+ |
| c4.07 help | hope, so much of it | rescue | hold still, or shout | two men who look and do not see. Longest silence of the night |
| c4.08 white | "was that all?" | credits | put the pad down | false home, the same take twice |
| c4.22 to c4.24 his home, his car | curious, then something like pity | that he is a monster after all | look at everything | eight plates, a mended smile, a car that never left. Twice he comes home while they are there |
| c4.25 to c4.10 above | tired, honest | a boss | sit, read, answer her at last or not, type | no reading any more, no scare for 9 minutes. What they never answered comes in again, under `Mom`. The text writes itself |
| c5.21 last round | "I know this building" | an ambush | walk the known way | nothing can come. Perfect order everywhere, worse than the dark |
| c5.01 crank | resolve | the last jump scare | not turn round | the scare is fixed. Help and pictures come from slot 14 |
| c5.02, c5.03 loop, glass | everything at once | to die often | run what they know | slot 14. After the second death the first cone falls by itself |
| c5.04 quiet | emptied | more | breathe | three minutes. The number says 0 or 1, and now they know who that is |
| c5.05 to c5.07 | calm and frightened | a choice | what they have done all night | the counters of `09-endings.md`. Habits no longer speak |

---

## 5. How it stays invisible, fair and fresh
1. **Never name it.** No line, tip, achievement or credit says that the night adapts. If a store page says it, one sentence.
2. **Never the same trick twice in a run.** A version, a chat line and a Danny line are used once. A betrayed habit is left alone for at least 10 minutes.
3. **Rules before tricks.** Mannequins and Peeky obey their two rules in every version. A version changes where, never how.
4. **Warned before it costs.** Every turn has a sign about two seconds earlier that a careful ear or eye can catch: curtain rings, a reflection, a hanger that still swings.
5. **Room to change.** Someone who stops hiding is met as a runner within a chapter (fading).
6. **No lesson.** The game does not think that filming or hiding is bad. Filmers get the best pictures of the night, hiders its kindest scene.
7. **Silence is a version.** In every chapter one place that all signs point to stays empty: the cinema, the chapel, the roof.
8. **Someone who is really suffering gets air,** not proof: high STRAIN lengthens relief, brings a safe place nearer, and lets Mom write `you stopped breathing for a minute . in and out`.
9. **Nothing leaves this computer.** Habits are seven pairs of numbers in the save file; versions already seen are a list in the menu file. No names, no times of day, no hardware, no recording, no upload, no telemetry. Settings say it in one line: `ui_set_local_note`. "Wipe My Memory" deletes both.
10. **Streamer mode:** no version shows anything from the system or an account, no folder path, no real viewer names in the story; the running time in *The Red Light* is the time of this run and nothing else. Real chat never counts as a habit of the player. The leans are in no overlay; a development build can write them to a local text file with `-mindlog`.

---

## 6. Three nights
The leans and versions below come from `tools/story/simulate.py`: one plausible act for every chance of 1.3, the rules of 1.1 and 3, the minutes of the beat sheet. They show that the system separates people. They are not test results.

### Night A: careful
*Plays with headphones, never looks at him, hides early, reads her messages.*

| Start of chapter | LOOK | HIDE | SHOW | TALK | CARE | PROBE | OBEY |
|---|---|---|---|---|---|---|---|
| 2 | −.40 | .40 | −.29 | .40 | .25 | .40 | .50 |
| 3 | −.57 | .57 | −.34 | .52 | .35 | .34 | .52 |
| 4 | −.62 | .55 | −.47 | .62 | .17 | .32 | .47 |
| 5 | −.70 | .47 | −.52 | .65 | .16 | .30 | .30 |

- **Chapter 1:** on lap 2 the cone stands in front of the shop he had poked about in, and the grille there is up by a hand.
- **Chapter 2:** the phone on the info desk rings once and stops when he speaks. At the wires it is gone when they turn round; in the rack beside them one hand is parting the coats, from inside. At the lamp there is nobody ahead; he is in the shop glass beside them, and they get past with their eyes on the tiles. They find the curtain in the arcade, stay too long, and No. 3 opens and closes the door. When the music comes on, all the figures point the right way, and that is worse than any other way.
- **Chapter 3:** on the stairs, for the first time, they **must** look at something, or it comes. In the storage hall the dust sheet in the corner has knees; exactly there they would have hidden. Feet overhead: his shadow on the floor shows the rhythm. In the generator hall a square of tape says `PLEASE WAIT HERE`. They stand on it for one second and understand.
- **Chapter 4:** the screens show every place they hid in tonight. All empty. In the last one the door is being pulled shut. From then on they do not trust doors. In the dark: `turn your sound down danny . it listens`. They do it, and they answer her, in the dark, with him on the same floor.
- **Chapter 5:** halfway round the loop a door with a hand-lettered card stands open: `OCCUPIED`. Eight seconds.
- **Ending:** nine answers. She comes. **Morning.** What they tell people: "I didn't look at him once, all night, and his mom broke the door."

### Night B: reckless, with a soft spot
*Runs, swears, refuses to clap, but goes back for the kid's hat and cannot leave a mannequin lying on its face.*

| Start of chapter | LOOK | HIDE | SHOW | TALK | CARE | PROBE | OBEY |
|---|---|---|---|---|---|---|---|
| 2 | .50 | −.40 | 0 | .40 | .40 | 0 | −.50 |
| 3 | .41 | −.57 | −.21 | .26 | .44 | 0 | −.26 |
| 4 | .44 | −.51 | −.15 | .08 | .63 | −.22 | −.51 |
| 5 | .21 | −.44 | −.22 | .27 | .58 | −.36 | −.52 |

- **Chapter 1:** on lap 2 the gold star sticks on a cone.
- **Chapter 2:** steps that stop half a beat after theirs. At the wires its face is at their eye level, the head tilted just as their view was: they had been staring. In the arcade the machines start ahead of them, faster and faster. When the backup battery dies, one lamp stays on for three seconds more: No. 7.
- **Chapter 3:** what they would run from is below them on the stairs. The sixty-first is the one they looked at longest. The door behind No. 3, whom they stood up, is a door nobody comes through any more. They notice it ten minutes later.
- **Chapter 4:** the screens show the hall they ran down, over and over, and one of them is half a beat late. In the dark the task disappears from the screen, because they never listened to it anyway. Danny remembers the way in his own words.
- **Chapter 5:** in the loop No. 3 stands in his way, one hand up, like a doorman. Three seconds. They scream his name.
- **Ending:** the doll in the bag, four returns. "Sammy? I don't feel good." **Take His Hand.** What they tell people: "I went back for a mannequin and it paid me back."

### Night C: streamer
*Films everything, talks all the time, stares at him for the clip, reads messages out loud.*

| Start of chapter | LOOK | HIDE | SHOW | TALK | CARE | PROBE | OBEY |
|---|---|---|---|---|---|---|---|
| 2 | .40 | −.25 | .57 | .40 | −.25 | .50 | −.17 |
| 3 | .57 | −.11 | .68 | .57 | −.35 | .47 | 0 |
| 4 | .41 | −.07 | .71 | .62 | −.55 | .40 | 0 |
| 5 | .49 | −.12 | .72 | .68 | −.50 | .37 | 0 |

- **Chapter 1:** a figure in Bellamy's window has a hand up, as with a phone. Somebody in the chat sees it first.
- **Chapter 2:** the phone on the info desk rings once and stops when they speak. At the wires it stands beside them with an outstretched arm, looking to where a lens would be: a selfie. The lamp is at the end of the longest corridor, and they stare all the way. A cabinet plays their last clip with applause. When the music comes on, one of the lit windows holds no mannequin but something tall and ochre that poses as one. They zoom in on it.
- **Chapter 3:** she warns them, because they answered. The sixty-first holds its hand around nothing, and the whir comes from there. Feet overhead: under the steel beams looking costs nothing, and they stay there for the clip. When the lights come on, the figure they stepped over in the storage hall stands nearest, dust on its cheek. They had laughed at it.
- **Chapter 4:** all twelve screens show their own clips from the other side: Danny, filming, as whatever was standing there saw him. The favorite moment of the whole video, and it exists only in the nights of people who film. In the dark she writes `turn your sound down danny . it listens`.
- **Chapter 5:** he is behind them, and in each shop window ahead his reflection comes toward them. Somebody who has looked at him all night has to learn not to, now, at a run.
- **Ending:** nine clips. On the roof Danny's thumbs write `main doors. leave your headlights on`. **Viral.** What they tell people: "It did to me what I did to it." And then the comments ask who plays the mom.

Of fourteen slots, A and B share none, A and C two, B and C two. Every one of the 58 versions can be reached by some way of playing.

---

## 7. For the code
- `Core/Mind.cs`, plain C#, no engine types: `Note(habit, for, weight)`, `Border()`, `Lean(habit)`, `Pick(slot)`; about 120 lines. State: seven pairs, set of ON habits, last turns, versions used. Saved with the checkpoint; entries carry their beat id, so a repeated beat after a death adds nothing.
- `StreamingAssets/mind.json` (new, owner: whoever builds it): slots, versions, conditions in the grammar of `endings.json`. The table in section 3 is its content.
- Eyes and feet report to it: `PeekyBrain` (centered seconds per appearance), hiding places (in, out, threat near), film spots, `StorySpot` (side rooms, returns), prompts (shown, pressed, quiet or danger).
- `Director` stays the only one who decides **when**; `Mind` only answers **which**. `ScareBudget`, `ScareQuiet`, `FairSpawn`, grace and pace stay as they are. New: the relief length up to 70 s, and two rules, because in the simulation one night in twenty had seven minutes or more without half a minute of quiet, not counting the great chase:
  1. **Relief only counts while nothing is near.** Today `PhaseTime` runs from the moment the phase changes, so an encounter that is still going on eats the whole breath. New: in Relief `PhaseTime` stands still while threat is .15 or more; whoever is near lets go within 10 s (mannequins stay where they are, Peeky walks off); no new encounter begins. The limits stay 28 and 50 s (70 s above STRAIN .7), now counted in quiet seconds.
  2. **A build-up that stays above Tension .3 longer than 4 minutes goes to relief** as if there had been a peak. Somebody who is hunted all the time but never quite caught would otherwise never get one.
  3. Neither holds in c5.01 to c5.03. The great chase is one piece, and three quiet minutes follow it.
- **Pictures for slot 11.** While the night runs, `NightStills` takes a wide picture, 512 by 288, at each of these moments, from 2.7 m behind him, at most one per beat and forty per night: a hiding place entered, a clip, something put right, a hall run through, a side room passed or opened, a death. JPEG, about 40 KB each, in a folder beside the save file, named by beat id; the save holds the list. They belong to the checkpoint: reload and the later ones go. The wall shows twelve of them, chosen by the version, and one live picture. If fewer than twelve exist, the rest of the screens show the same places now, empty. Clips and the path of his steps (for the officers and for `REC` in *The Red Light*) lie in the same folder; "Wipe My Memory" deletes it.
- Tests: the three nights above as data; same entries give the same night; every version reachable; no version without a second way out; bot runs with extreme leans (all +1, all −1) finish the game. Before any code: `python3 tools/story/simulate.py` reads 1.1, 1.3 and 3 of this file and plays them; run it after every change here.
