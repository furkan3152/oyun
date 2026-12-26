# 1 WATCHING: Two Players, Speedrun, Streamer Mode (binding)

Replaces section 8 (co-op) and 9.8 to 9.10 (modes) of `02-beat-sheet.md`. Merged from two drafts: *Plus One* gave the spine and the jobs, *Collab* gave the number, the Stand-in and the hands. Nothing in here has been played. Minutes are estimates; distances were measured by script on the output of `tools/world/layout_next.py` (state of 26 December; body radius .4 m, 2.6 m/s). x grows east, z grows **south**, storeys B −5, G 0, F 5, C 10, R 13. Ids marked **(new)** do not exist yet.

**Contents:** 1 The night for two · 2 The code, file by file · 3 Speedrun · 4 Streamer mode · 5 Order, cost, cuts · 6 Checked, not checked, open

---

## 0. On one page

**The night for two.** *Every job in this mall takes two people. Tonight there are three of you.*

Danny did not go without Zoe. Same day as alone, 14 June; one thing is different: she came along. They hide until the guard is gone, build a camp, play three games, and want out by ten. The only way out is a bulb-changer's chair at the edge of the roof. The plate on it says **ONE PERSON**. Everything it needs has to be carried through the whole building by four hands, and in every job, sooner or later, there is a third pair. He has *one* place left and two of you came. He cannot choose. When he sees the plate, he starts helping.

| | |
|---|---|
| Length | 24 beats, 86 minutes, three stretches with a stopping point (28.5 + 28.5 + 29) |
| Work | 14 jobs for four hands, 3 chases of different kinds |
| Ends | 3, decided only by what hands do: **Two** out, **One** out, **None** |
| The rule | Looked at by one of you, he comes. Looked at by both, he cannot choose and stands. **Whoever looks away first sends him to the other.** |
| The number | `1 watching you`: how many eyes are on *you*. It never says whose |
| Dropping out | never stops the night. A mannequin in your friend's clothes does their half until they come back, and they wake up inside it |

**Speedrun.** Alone, no scenes, always the same neutral night. Clean run about 45 minutes by estimate. One clock, splits by chapter, one fixed seed that counts and one random table. No ghost figure.

**Streamer mode.** Chat may only do two things: feed him by looking, never to the end, and vote on harmless things. Off until switched on; names off; the join code is hidden. Nothing about the player ever leaves the computer or reaches the picture.

### 0.1 Which draft won what

| Question | Decision | Why |
|---|---|---|
| When does it play? | the closing day, 14 June (*Plus One*) | the owner's note: same start, with a friend. Twenty minutes of being fine together make the rest hurt |
| What is the night about? | carrying one chair up through the building (*Plus One*) | one object, one question from minute 25 to minute 80 |
| What makes the friend uncertain? | number, mirrored wristband, hand (*Collab*) | nothing the game shows is false, so doubt is made by the players themselves |
| Being caught | he puts you to bed (*Plus One*), filming holds him (*Collab*) | the caught player still plays; the plinth belongs to the solo night |
| Finale | jack and winder (*Plus One*) with two pairs of arms (*Collab*) | both halves are needed, and "left from me or from you?" is the best line of either draft |
| Endings | by hands alone (*Plus One*) | an account of who was nice would be a hidden number that judges people |
| Afterwards | each sees the friend's tape (*Collab*) | the real last scene is the talk after the headsets come off |
| Dropped | engine, monitors, scooter chase, *Clap for her*, *Two versions*, false text messages, the `Wait / Run` menu, the empty stand | they use up solo secrets, repeat solo jobs, or let the game lie |

---

# 1. The night for two

## 1.1 Premise, and why they cannot simply leave

He knows how to look after one person. Two are too many: one place is left. So all night he takes measure and cannot make up his mind, and while he cannot, he keeps both. In `co2.06` he reads the drum's tag, `CARRIES ONE`, and understands that the problem is solving itself: one of you is going home. From then on he does your work for you, better than you do it. In the last beat, when it turns out that you mean *both*, he takes his help back.

Nobody explains any of this. The players get: undone work until the hoist, done work after it, and the plate.

| "Why don't you just..." | Answer, and where |
|---|---|
| walk out the front? | steel. 140 turns; somebody winds them back (co1.06) |
| use the emergency exit? | chained from outside, as in the solo night. One sentence in co1.06 |
| call somebody? | they do, from the roof, on one bar. Every car is out on the flood calls. "Morning, earliest. Stay inside, and stay together." (co1.08) |
| climb down? | 13 metres, no ladder: the contractor took his in 2019 |
| use the hoist, the dock? | hoist: goes up and down, not out. Dock: a trailer stands in the door |
| both sit in the chair? | plate, and one harness. If both try, the harness will not close: *click, click, no* |
| wait up there? | they may. Three minutes, then see ending *None* |

**Spoiler wall to the solo night.** Never in this night: who `user_4471829` is (she does not write; retire her two co-op messages), Sam, Nell, 1996, the tapes, his home, his chairs above the ceiling, his height as a joke, "I saw your shoes". East Wing and Level P are closed by the demolition firm: plywood from wall to wall over `d_ew_site`, a steel curtain at Level P; no handle, no prompt, no light behind. The studio is an empty room with sheets. The cat walks have no chairs. Tested by a word list in the line checker (2.4, test 8).

**Menu line under the mode:** `ui_mode_coop_help`: *"A different night, for two. Best after the first one."* A suggestion, not a lock.

## 1.2 Rules

### 1.2.1 He and two pairs of eyes
`PairGaze` (new, replaces `AttentionRace`). Host only, 50 Hz.

*Centred* means: angle between the player's view and the point 2.0 m above his feet ≤ 12°, free line of sight, ≤ 25 m, and the light rule of the solo night. *Looks* means: centred for the dwell time (Viewer 1.0 s, Creator .6, Lost .4) without a gap longer than .25 s. *Looks away* means: not centred for .25 s. Filming him is looking. A screen, a mirror or shop glass is not.

| State | Enters when | He does |
|---|---|---|
| **Work** | nobody looks and he had nobody, or both look away within .25 s out of *Between* | his errand of the beat (`job` of 1.2.6) |
| **To(i)** | exactly one looks: that one. Out of *Between*: the one who **still** looks | goes to i, by the solo rules for losing him. i may look away; he keeps coming |
| **Between** | both look | stands at once, both feet down. Head turns from one to the other every 1.2 s. Cannot grab. Holds as long as both hold |

- To(i) becomes To(j) when j looks and i does not. That is *taking him over*. After five take-overs in one chase the sixth and later ones need 3 s.
- He can grab only the player he is going to, at ≤ 1.15 m, and never through a partner.
- In *Work* he hears both. Of two noises he goes to the one who has moved less than 2 m in ten seconds: **he prefers whoever waits.** Waiting, the dull half of most co-op games, becomes the tense half.
- With both in sight and nothing at stake he plays: bows, straightens a poster, waves. Alone with one of you he is quiet and exact. *Together you get the mascot, alone you get the man.*
- Somebody caught twice in a row is not taken a third time while the other could be: he straightens your collar and returns to *Work*.

### 1.2.2 The figures
As alone, for either pair of eyes: a figure seen by one of you (half angle 40°, line of sight) does not move on either machine. One step per 1.15 m, one porcelain scrape per step, never false. At most two move within 8 m of a player. In stretch 3 they must also be lit, on both machines the same light (`LightAt > .12`; the code derives this from the digit after `co`, so the ids of this file must keep the form `co<digit>.<two digits>_name`). They never carry anybody away: they hold a sleeve, and the friend pulls you free in 1 s.

So the two rules pull in opposite directions: **figures want eyes, he wants none or four.** Four eyes are a budget.

### 1.2.3 The number
In the corner where the solo night shows its viewers: `{n} watching you`. Each player sees only the own number.

`n` = (1 if the friend has you within 40° of the view centre, line of sight, ≤ 40 m) + (1 if his face is within 60° of you, line of sight, ≤ 40 m, any state but absent).

| n | True meaning | What you know |
|---|---|---|
| 0 | nobody sees you | sometimes good |
| 1 | your friend, **or** he | nothing, until your friend answers |
| 2 | your friend **and** he | he is here, and your friend may not know |
| 40, 900, 2.1K, rising | your friend is **filming** you | that he films. While it climbs, you cannot tell whether anybody else looks |

- Refresh 4 times a second, no sound, no colour change. Climbing: from 40, ×1.5 a second, cap 2,100; back to the true value two seconds after the camera drops.
- Figures and the Stand-in do not count. They have no eyes. So this can happen and is never announced: *your friend stands in the corridor and looks straight at you, and your phone says 0.*
- Never false, never late by more than half a second, never explained by the game. Off in the car, the chapel and the photo booth.
- The label differs from the solo one (`{n} watching`) on purpose. What the solo number means stays the solo night's secret.
- Before 21:30 the phones are online: Zoe 41, Danny 3, both decorative. When the lights go, the mall's Wi-Fi goes, and only the link between the two phones is left: 1 and 1.

### 1.2.4 What never lies
Kept without exception, because only a game that can be trusted lets players distrust each other:
the number · weight in your hands · the scrape · breath on cold glass · a **squeezed** hand · a ping (always the real friend) · your friend's voice, name and steps · every sentence about the connection. No faked disconnect, crash, save or menu. Nothing private is shown to only one player to make a fool of them: `VisionPlan` is removed.

**Four proofs that you are you**, all without voice: squeeze, ping, breath on glass, and the wrist.

### 1.2.5 The wristband and the Stand-in
In the car both pull on an orange band, `COLLAB`, on the hand they hold out. Orange is the colour of home in this game.

The **Stand-in** is a shop figure in your friend's clothes and wig, sewn by somebody who works carefully. He knows you two from your front cameras, so it is **mirrored: the band is on the other wrist.** Always, on every level, whatever the players do. It never moves while either of you sees it, never speaks, breathes, squeezes, blocks or harms. It does something useful, or it waits.

It appears six times, each time through another sense, never more:

| Beat | Sense | What it does |
|---|---|---|
| co1.05 | posture | crouches under the curtain exactly as your friend did an hour ago |
| co2.02 | touch, in the dark | holds your hand |
| co3.02 | sight from above | two of them, tucked in, in room 2; later one holds the ladder steady |
| co3.04 | height | its head looks over the edge at the one in the chair |
| co3.06 | under the steel | a second pair of arms |
| any time | absence | takes over for a friend who dropped out (1.7) |

### 1.2.6 He undoes, he does, he undoes
His sign, always about two seconds before: the lens motor whirs, not at you, then one scrape somewhere else.

| Beat | What | Kind |
|---|---|---|
| co1.05 | pulls the sleeve in front of the hider, so that he is better hidden | help |
| co1.06 | winds the shutter back, against four hands | undoes |
| co2.01 | keeps buying light in the corridor you left | help |
| co2.04 | the drum gets lighter | help |
| co2.04, co2.05 | a drum left alone and unseen for 60 s stands one leg further back. Twice in the night, never while somebody is caught or gone | undoes |
| co2.06 | rides, reads the tag | **the turn** |
| co2.07 | raises two window figures along the way, sends one vacuum across it | hunts |
| co3.01 | carries the drum 30 m, holds the doors | does |
| co3.04 | winds the second handle | does |
| co3.05 | lights the wrong way, raises two figures from under dust sheets | undoes |
| co3.06 | pulls the crank back; for the last second lifts the steel | undoes, then does |

He raises never more than two at a time, and always as a window dresser does it: he lifts his own arm, and theirs goes up. The **vacuum** crosses the path once in co2.07 and once in co3.05: you hear it for 1.5 s before it is there; running into it costs a stumble of 1.2 s and noise .6, never a life. **Toys** stand in co3.05 at the way in to the street: thirty wind-up monkeys that clap; walking around them costs nothing, waking them calls him.

### 1.2.7 Carrying together
`PairCarry` (new). Used by mattress, drum.
- Each player holds [Interact] at one end. The object is owned by the host; it follows the midpoint. Distance between the players is kept at 1.2 m ± .2: on each machine the own player is pulled (spring, max 2.0 m/s²), never the other one.
- Speed = 1.25 m/s × agreement, where agreement is the cosine between the two walking wishes, 0 to 1. **If they pull against each other, it moves toward the goal of the job at 40% pace.** Nobody can hold the other back.
- Turning is steered by the one who walks forward. Corners at more than .9 m/s: a knock, noise .6.
- Letting go alone: the end drops, noise .8, the friend is stuck for 1.0 s, picking up takes 1.0 s. Letting go together (within .5 s): quiet, noise .2.
- Torches are clipped to the chest: each lights the other's face and a little of what is behind it. **Each sees exactly what the other cannot: what is behind the other's back.**
- Body for collision: 1.10 m wide. The narrowest place on the way is the store door row: 1.10 m passes, 1.20 m does not (measured).
- One alone: tilts and rolls it, .6 m/s, noise .3.

### 1.2.8 Signs, talking, and the characters' voices
The four signs stay: Look, Don't look, Wait, Here (`co_ping_*`), plus [Squeeze] when hands are held. **Lobby question for each player:** `ui_coop_voice` *"Are you two talking right now?"* Yes / No. If either says yes, Danny and Zoe speak only in scenes, in signs and at places marked **voice: always**. Default is No. The game never listens to a microphone and never says a question the players should ask themselves.

### 1.2.9 Scenes
At most 75 seconds, both at the same time, each through the own eyes. Looking around always works. Skip: both hold [Skip]; if both have seen it in an earlier run, one is enough. A scene ends by itself, so nobody can hold it open.

### 1.2.10 Difficulty

| | Viewer | Creator | Lost |
|---|---|---|---|
| dwell | 1.0 s | .6 | .4 |
| the song (1.6) | 100 s | 75 | 50 |
| figures moving at once | 1 | 2 | 2, starts .3 s sooner |
| he hunts at | 4.3 m/s | 4.6 | 4.9 |
| take-overs before he gets tired of it | 8 | 5 | 3 |
| turns he wins back per wind-back | 4 | 6 | 10 |

After three returns to the same checkpoint everything becomes 15% gentler, silently, not on Lost. The bands, hands and numbers are the same on every level.

**For every hand and ear.** Everything that is held can be a toggle. Nothing is told by rumble alone: on a gamepad it repeats what the arms, the straps and the breath already show, and it can be switched off. Captions for whatever decides something: `[scrape]`, `[lens motor]`, `[lighter]`, `[heavier]`, `[he stops humming]`. *Reduced flicker*: the four flashes of co2.08 become one long one. A player who cannot tell orange apart reads the band by its print, `COLLAB`.

## 1.3 The night at a glance

| Clock | Beat | Min | Where | What it is | Tension | He | Save |
|---|---|---|---|---|---|---|---|
| | **Stretch 1: Two for the night** | **28.5** | | | | | |
| 20:41 | `co1.01_in_the_car` | 1.5 | front lot | whose name is first | 1 | | yes |
| 20:52 | `co1.02_which_bed` | 4 | Bellamy's Home | hide from Gary | 3 | puts out the last lamp | |
| 21:04 | `co1.03_make_camp` | 3.5 | Home to street | carry a mattress | 1 | | yes |
| 21:12 | `co1.04_best_of_three` | 4 | playhouse, arcade, booth | three games that teach three rules | 1 | | |
| 21:28 | `co1.05_thirty` | 5 | Bellamy's | hide and seek, and the lights go | 6 | seeks as well | yes |
| 21:50 | `co1.06_seventy_each` | 3.5 | street, front doors | the crank | 5 | stands there, winds back | |
| 22:05 | `co1.07_on_your_shoulders` | 3 | Home, room 18 | reach the ladder | 4 | makes a bed | |
| 22:20 | `co1.08_one_person` | 4 | roof | what is missing | 1 | | |
| | **Stretch 2: Two to lift** | **28.5** | | | | | |
| 22:45 | `co2.01_one_for_the_other` | 4 | rear corridors F, G | you light the other one's way | 5 | keeps buying light | yes |
| 23:00 | `co2.02_hold_my_hand` | 4.5 | mannequin store | in the dark, hand in hand | 7 | folds plastic | yes |
| 23:12 | `co2.03_one_hollow` | 2 | workshop | the drum | 4 | has measured you | |
| 23:20 | `co2.04_the_drum` | 5 | store, ring | face to face, both hands full | 7 | carries | yes |
| 23:45 | `co2.05_four_feet` | 3.5 | street, glass, chapel | drop it, catch it | 6 | stands behind | |
| 00:05 | `co2.06_how_heavy` | 4.5 | dock, food court | the hoist | 8 | rides | yes |
| 00:14 | `co2.07_pass_him_on` | 2.5 | two storeys | chase: a relay | 9 | hunts | yes |
| 00:20 | `co2.08_one_breath` | 2.5 | photo booth | breathe in turns, then rest | 7 to 1 | stands outside | |
| | **Stretch 3: One person** | **29** | | | | | |
| 02:10 | `co3.01_he_helps` | 2.5 | upper street | everything is suddenly easy | 4 | holds the doors | yes |
| 02:25 | `co3.02_bedtime` | 5.5 | Home, ladder | one hauls, one hides | 8 | puts the house to bed | yes |
| 02:50 | `co3.03_single_file` | 1.5 | above the ceiling | they all look up | 3 | has opened the hatch | |
| 03:30 | `co3.04_who_sits` | 5 | roof | one sits, one winds | 7 | winds as well | yes |
| 04:20 | `co3.05_out_there_in_there` | 5 | lot / whole mall | apart | 8 | has one of you | yes |
| 04:50 | `co3.06_forty_two` | 3.5 | front doors | both sides of the steel | 9 | cannot choose | |
| 05:10 | `co3.07_ending` | 2.5 | | Two, One or None | | | |
| later | `co3.08_the_other_tape` | 3.5 | a table, two screens | what you never saw | 2 | | |

**Rests** in which nothing can happen: co1.08, the chapel in co2.04, the second half of co2.08, co3.03, co3.08. **Saves** are written when the marked beat begins (12). **Natural stopping points:** after co1.08 (28.5) and co2.08 (57). The menu says there: `co_stop_here` *"Good place to stop. It's saved."* Being hunted: about 12 minutes. Something new at least every 10 minutes: carrying (6), standing still (10), the number (18), shoulders (22), light for the other (28), a hand (33), the drum (39), dropping the crank (44), wheel and brake (48), relay (52), shared breath (55), light from above (61), winch (68), headlights and horn (74), jack (78).

**Setup.** Each beat rebuilds from the save: places of drum, handle, pin, straps, camp; ladders down or up; wrist of each player; who sits (from co3.05); undo count; both photo strips; footage. `CoopState` (new, section 2) holds all of it. No beat may read anything else.

## 1.4 The fourteen jobs

"Moving half" needs feet, "staying half" needs nerve. Both are visible before the two split, so the pair decides. **The staying half always knows something the moving half does not.** Nobody waits longer than about 20 s without something to see or decide.

| # | Job | Beat | Moving half | Staying half, and what only this one knows | One alone |
|---|---|---|---|---|---|
| 1 | Mattress | co1.03 | walks backwards | steers, sees the way | drags it, .6 m/s |
| 2 | Hide and seek | co1.05 | seeks | hides, sees who walks behind the seeker | the figure "seeks" |
| 3 | Wind and hold | co1.06 | winds | holds the ratchet, feels it pull | winds, it runs back a bit |
| 4 | Shoulders | co1.07 | climbs, feels for the ring | carries, sees only the floor | the figure stands, you climb |
| 5 | Light for the other | co2.01 | walks | his button lights the *other's* corridor | own torch |
| 6 | Hand in hand | co2.02 | leads | is led, has the head free | one hand on the plastic |
| 7 | The drum | co2.04 | walks backwards | steers; each sees what is behind the other | tilt and roll |
| 8 | The crank | co2.05 | fetches it, drops it through the grille | catches it, sees who else stands up there | walk, 116 m |
| 9 | The hoist | co2.06 | holds the brake above, sees the shaft | winds below, feels the weight | pin in the brake, then climb the stairs |
| 10 | Pass him on | co2.07 | runs | looks at him, takes him over | lamps, hiding |
| 11 | One breath | co2.08 | holds | breathes, then swap | hold it alone |
| 12 | Rope and lamp | co3.02 | below among the beds | above, sees over all walls, lights, hauls | the figure is the counterweight |
| 13 | Winch and chair | co3.04 | sits | winds, sees who winds with him | he winds you down |
| 14 | Crank and jack | co3.06 | winds inside | jacks outside: what one wins, the other holds | the figure does the other side |

Notation below: **A** and **B** are whoever takes that half; both roles can be taken by Danny and by Zoe. Lines with `when` "whoever ..." exist for both; only the one that fits is played.

---

## 1.5 Beat by beat

### Stretch 1. Two for the night

#### `co1.01_in_the_car` · 1.5 min · scene, 75 s
**Goal** `co1_01_ui_01` (exists). **Place** set `lot_car` **(new)** on `forecourt`, car at G (−6, 40), nose to the doors. Rain, fogged windows that can be drawn on with a finger.
**Zoe** at the wheel, phone in the holder. **Danny** beside her, bag on his knees. Both look around freely.
**Beats of the scene:** the name quarrel; the photo of the arm on the roof; the key; the trunk; the bands; the number; the phone on speaker; the clap.
- Bands at 0:35: prompt `co1_01_ui_02`. Untouched for 6 s: Danny right, Zoe left. Stored as `wrist[role]`.
- The clap: each presses [Interact] on three. **1.4 s later there is a second clap, quiet, from the direction of the building.** No line, no look, no caption but `[Clap]`, `[Clap]`. The recording keeps it for co3.08.

```json
{
"co1_01_zoe_05": {"who":"zoe","text":"See that arm on the roof? I'm going to film you on that.","dir":"holding a phone photo across the wheel, delighted","vo":true,"beat":"co1.01_in_the_car"},
"co1_01_danny_04": {"who":"danny","text":"It's for changing light bulbs.","dir":"flat, already losing","vo":true,"beat":"co1.01_in_the_car"},
"co1_01_zoe_06": {"who":"zoe","text":"Key lives on the front tire. If one of us loses a jacket, the other one still gets home.","dir":"practical, quick, a house rule","vo":true,"beat":"co1.01_in_the_car"},
"co1_01_danny_05": {"who":"danny","text":"What's in the trunk?","dir":"idle","vo":true,"beat":"co1.01_in_the_car"},
"co1_01_zoe_07": {"who":"zoe","text":"Jack, iron bar, blanket. My dad packs for the end of the world.","dir":"fond, rolling her eyes","vo":true,"beat":"co1.01_in_the_car"},
"co1_01_zoe_08": {"who":"zoe","text":"Collab bands. Hold out a hand.","dir":"snapping a rubber band, mock ceremony","vo":true,"beat":"co1.01_in_the_car"},
"co1_01_ui_02": {"who":"ui","text":"[{Interact}] Right hand   [{Talk}] Left hand","vo":false,"beat":"co1.01_in_the_car"},
"co1_01_zoe_09": {"who":"zoe","text":"One stream, two halves. Yours counts who's watching you. Mine counts who's watching me. Don't get jealous.","dir":"bragging, fast","vo":true,"beat":"co1.01_in_the_car"},
"co1_01_danny_06": {"who":"danny","text":"You saw the elevator one, right?","dir":"too casual","vo":true,"beat":"co1.01_in_the_car"},
"co1_01_zoe_10": {"who":"zoe","text":"Obviously.","dir":"half a second late, eyes on the road","vo":true,"beat":"co1.01_in_the_car"},
"co1_01_mom_01": {"who":"mom","text":"Is somebody with you?","dir":"on speaker, small, kitchen behind her","vo":true,"beat":"co1.01_in_the_car"},
"co1_01_danny_07": {"who":"danny","text":"Zoe's here, Mom.","dir":"embarrassed","vo":true,"beat":"co1.01_in_the_car"},
"co1_01_mom_02": {"who":"mom","text":"Oh, good. Then I can go to bed.","dir":"real relief, smiling","vo":true,"beat":"co1.01_in_the_car"}
}
```
Order: `danny_01`, `zoe_01` to `zoe_03`, `danny_02` (exist) · `zoe_05`, `danny_04` · `danny_05`, `zoe_07`, `zoe_06` · `zoe_08` · `zoe_09` · `danny_06`, `zoe_10` · `mom_01`, `danny_07`, `mom_02` · `danny_03`, clap, `zoe_04` (exist). Chat `chat_01`, `chat_02` (exist) in the holder.

#### `co1.02_which_bed` · 4 min
**Goal** `co1_02_ui_03`. **Place** Bellamy's Home, all 20 rooms open, warm lamps, mall music. Spawn `home_entry`.
**First 60 s** free: choose a hiding place. All Home places of `14` 7.3 are open. Then `gary` comes in at `home_entry` and walks rooms 1 to 20, putting out one lamp in each: 5 s a room, 100 s. Lamp order = room number, so both can hear where he is.
**A and B, both hidden:** each sees through the slit how badly the *other* is hidden, if in view: red sleeve, teal tips. First use of the four signs, of [HoldBreath], of a knock. Laughing into the microphone does nothing; moving is noise.
**Rules for Gary** as in c1.08: he looks where noise is > .4, and into one place he passes that is *poor*. Found the first time: `co1_02_crowd_01`, he points to the stairs; stand up, go around the bed, hide again; he does not see you a second time. Costs a minute and a joke.
**End:** `co1_03_crowd_01` "'Night, everybody.", steps down the stairs. He has put out 19 lamps. **Four seconds after his last step the twentieth, room 20, goes out.**
**Silent pairs:** signs suffice. **State after:** guard gone, front steel down, lights of the street still on.

```json
{
"co1_02_ui_03": {"who":"ui","kind":"objective","text":"Hide until he's gone","vo":false,"beat":"co1.02_which_bed"},
"co1_02_ui_03_hint": {"who":"ui","kind":"objective_hint","text":"Two people, twenty rooms. He puts out the lamps one by one.","vo":false,"beat":"co1.02_which_bed"},
"co1_02_zoe_02": {"who":"zoe","text":"Twenty bedrooms. Zero bathrooms.","dir":"whisper, reviewing it","vo":true,"beat":"co1.02_which_bed"},
"co1_02_danny_03": {"who":"danny","text":"I call the one with the fake window.","dir":"whisper, happy","vo":true,"beat":"co1.02_which_bed"},
"co1_02_zoe_03": {"who":"zoe","text":"I can see your entire sleeve.","dir":"tiny whisper","vo":true,"beat":"co1.02_which_bed","when":"she is hidden and has him within 15 degrees for 2 s"},
"co1_02_danny_04": {"who":"danny","text":"Your hair's sticking out. The blue part.","dir":"tiny whisper, trying not to laugh","vo":true,"beat":"co1.02_which_bed","when":"he is hidden and has her within 15 degrees for 2 s"},
"co1_02_crowd_01": {"who":"crowd","speaker":"Guard","voice":"guard","text":"Stairs are that way, folks.","dir":"tired, kind, not even surprised","vo":true,"beat":"co1.02_which_bed","when":"somebody was found"},
"co1_02_zoe_04": {"who":"zoe","text":"That was a timer.","dir":"after a pause, in the dark","vo":true,"beat":"co1.02_which_bed","when":"3 s after lamp 20"},
"co1_02_danny_05": {"who":"danny","text":"On one lamp?","dir":"quiet","vo":true,"beat":"co1.02_which_bed"}
}
```

#### `co1.03_make_camp` · 3.5 min
**Goal** `co1_03_ui_02`. **Place** Home room 5 (a mattress leaning on the wall, `mattress` **(new prop)**, 1.9 × .9 × .2) to a camp of their choice: `camps.sofa` (77 m), `camps.ballpit` or `camps.cinema`.
**Job 1, the tutorial for the drum**, with everything funny about it: music on, lights on, the 1.6 m opening of `d_home_f`, one escalator. A walks backwards and sees only B's face. No threat. Dropping it is a soft *whump*.
**Either way ends it:** mattress within 2 m of a camp marker. The camp is where they wake up in stretch 1.
**One alone / refused:** drags it; or both simply go: after 90 s without anybody carrying it, they sleep on the sofa: camp = `sofa`, beat ends.

```json
{
"co1_03_ui_02": {"who":"ui","kind":"objective","text":"Make camp. Together.","vo":false,"beat":"co1.03_make_camp"},
"co1_03_ui_02_hint": {"who":"ui","kind":"objective_hint","text":"Hold an end each: [{Interact}]. Coffee corner, ball pit or front row.","vo":false,"beat":"co1.03_make_camp"},
"co1_03_danny_03": {"who":"danny","text":"Left. No, my left.","dir":"steering, laughing","vo":true,"beat":"co1.03_make_camp"},
"co1_03_zoe_03": {"who":"zoe","text":"You're walking backwards. Your left is my right.","dir":"out of breath, precise","vo":true,"beat":"co1.03_make_camp"},
"co1_03_danny_04": {"who":"danny","text":"That can't be right.","dir":"thinking about it","vo":true,"beat":"co1.03_make_camp"},
"co1_03_zoe_04": {"who":"zoe","text":"It's left.","dir":"dead flat","vo":true,"beat":"co1.03_make_camp"}
}
```

#### `co1.04_best_of_three` · 4 min
**Goal** `co1_02_ui_01`, score line `co1_02_ui_02` (both exist). Two wins end it; after 3:30 the current score counts.
1. **Mannequins** (`play_stage` F (1,−22.6)): B stands on the stage as a figure and has to reach the mat in front, 5 m, moving only while A does not look. A turns round as often as A likes. 45 s, then who got further. *The player learns the figures' rule by being one.*
2. **Air hockey** (`hide_air_hockey` table, F (24.9,−16)), first to three.
3. If needed, **dance machine** (`arcade_dance`), 30 s, `MinigameKind.Rhythm` as in Chapter 1.
Then the photo booth G (−22,1.6): both on one bench, four flashes. The cutter is out of line and cuts the strip **lengthwise**: each gets a half, showing the friend's shoulder and a yellow edge. Kept to the end; can be looked at on the phone.
**Loser seeks** in the next beat. A draw: Zoe seeks.
**One alone:** the games are skipped; the booth stays.

```json
{
"co1_04_ui_01": {"who":"ui","text":"Be a mannequin. Move when {partner} isn't looking.","vo":false,"beat":"co1.04_best_of_three","when":"the one on the stage"},
"co1_04_ui_02": {"who":"ui","text":"Catch {partner} moving.","vo":false,"beat":"co1.04_best_of_three","when":"the other one"},
"co1_04_zoe_01": {"who":"zoe","text":"You moved.","dir":"strict judge","vo":true,"beat":"co1.04_best_of_three","when":"she catches him"},
"co1_04_danny_01": {"who":"danny","text":"I breathed.","dir":"through closed teeth, still posing","vo":true,"beat":"co1.04_best_of_three"},
"co1_04_zoe_02": {"who":"zoe","text":"They don't.","dir":"proud of the rule","vo":true,"beat":"co1.04_best_of_three"},
"co1_04_danny_02": {"who":"danny","text":"You moved!","dir":"triumph","vo":true,"beat":"co1.04_best_of_three","when":"he catches her"},
"co1_04_zoe_03": {"who":"zoe","text":"That was wind.","dir":"not moving her lips","vo":true,"beat":"co1.04_best_of_three"}
}
```
Reused here: `co1_02_danny_01`, `co1_02_zoe_01`, `co1_02_danny_02`, `co1_03_zoe_01`, `co1_03_danny_01`.

#### `co1.05_thirty` · 5 min · the night turns
**Goals** A `co1_05_ui_01`, B `co1_05_ui_02`. **Place** Bellamy's ground floor. A counts at `bellamys_counter` (−11.5,−20), face to the wall, holding [Interact]. B hides: `hide_fitting_1/3`, `hide_rack_1/2/3`, `hide_bell_cupboard`, `hide_bell_till`. Till to fitting rooms: 21 m.

| Seconds | A, who seeks | B, who hides |
|---|---|---|
| 0 to 30 | sees own hands, counts aloud. At 28 the timer switches off the lights (21:30). `co1_05_*_02` | looks for a place, hears the counting. Dark at 28 |
| 30 to 60 | torch. Coats. Two shoe tips under a curtain. Pulls it: the **Stand-in**, crouching exactly as B crouched in co1.02 (stored body pose), band on the wrong wrist | sees the torch come. Hears the steps. They are too many |
| 60 to 90 | goes along the rails. When A stops, it is quiet | the light passes. Four metres behind it somebody taller, in step. When A stops, he stops. A yellow shoe under the rail |
| 90 | walks on | he stays, looks at the coats. A white glove comes through the gap and pulls the sleeve in front of B's face a little further across. **So that B is better hidden.** Then on, in step again |
| 90 to 150 | seeks. Turning round shows a shop figure with a coat over its arm | may knock, sign, shout, or say nothing |
| found | `co1_05_*_03` | behind A's back a hanger swings |

**He is real on both machines** and stays out of A's view: he follows in A's back, 4 m, only where A has not looked for 2 s; if A turns faster than he can leave, he bows like a shop assistant and walks out of the nearest curtain. He never grabs in this beat.
**Ends** when B is found, comes out, or after 150 s (a phone buzzes: B's place glows).
**Silent pairs:** 20 s after the end, if nobody signs or speaks, `co1_05_*_04` and `_05`.
**One alone:** you hide; the Stand-in stands at the till with its face to the wall. There is no counting, only silence. After 60 s the lights go. When you come out, it stands in front of your place.

```json
{
"co1_05_ui_01": {"who":"ui","kind":"objective","text":"Count to thirty","vo":false,"beat":"co1.05_thirty","when":"the seeker"},
"co1_05_ui_02": {"who":"ui","kind":"objective","text":"Hide","vo":false,"beat":"co1.05_thirty","when":"the hider"},
"co1_05_danny_01": {"who":"danny","text":"One mall. Two mall. Three mall...","dir":"loud, face in his arm, sing-song, runs on to twenty-seven","vo":true,"beat":"co1.05_thirty","when":"he seeks"},
"co1_05_danny_02": {"who":"danny","text":"Twenty-nine. ...Thirty. Ha ha.","dir":"the lights just went out; the laugh is a question","vo":true,"beat":"co1.05_thirty","when":"he seeks"},
"co1_05_danny_03": {"who":"danny","text":"Found you.","dir":"relieved, more than he wants to show","vo":true,"beat":"co1.05_thirty","when":"he seeks"},
"co1_05_zoe_01": {"who":"zoe","text":"One subscriber. Two subscriber. Three...","dir":"loud, bored, runs on to twenty-seven","vo":true,"beat":"co1.05_thirty","when":"she seeks"},
"co1_05_zoe_02": {"who":"zoe","text":"Twenty-nine. ...Thirty. Cute.","dir":"the lights just went out; she thinks it was him","vo":true,"beat":"co1.05_thirty","when":"she seeks"},
"co1_05_zoe_03": {"who":"zoe","text":"Found you.","dir":"quick, light on his face","vo":true,"beat":"co1.05_thirty","when":"she seeks"},
"co1_05_danny_04": {"who":"danny","text":"Who was with you?","dir":"coming out of the coats, not joking","vo":true,"beat":"co1.05_thirty","when":"he hid"},
"co1_05_zoe_04": {"who":"zoe","text":"Who was with you?","dir":"coming out of the coats, not joking","vo":true,"beat":"co1.05_thirty","when":"she hid"},
"co1_05_danny_05": {"who":"danny","text":"When?","dir":"honest","vo":true,"beat":"co1.05_thirty","when":"she hid"},
"co1_05_zoe_05": {"who":"zoe","text":"When?","dir":"honest","vo":true,"beat":"co1.05_thirty","when":"he hid"}
}
```

#### `co1.06_seventy_each` · 3.5 min · undone work 1
**Goal** `co1_06_ui_01`. **Place** `peeky_statue` G (−7.5,0), crank on its hook G (4.95,9.05), `shutter_shaft` G (−3.8,22.9).
**Part 1, the rule, in peace.** From Bellamy's to the info desk (47 m) one passes the spot where the mascot stands by day. He stands there now. `PairGaze` runs with `Lethal = false`, walking 1.4 m/s: one looks, he comes a step; both look, he stands, and his head goes from one to the other as at a tennis match; one gives up, and he sets off toward the other. If he reaches somebody, he straightens the collar, bows, and goes back to his place. Ends when somebody takes the crank.
**Part 2, the number.** `{n} watching you` appears with the first dark step. The two will talk about it by themselves.
**Part 3, job 3.** A winds (1.4 turns/s), B holds the ratchet and the lamp on the dial. B's hands feel it: the lever trembles, something pulls. Swapping loses two or three turns. **At forty it turns back.** Both may grab the crank: `PairJob` with four hands. It turns anyway, slowly, politely, down to 0, 12 s. He is not in view; the whir, one scrape far away, on the other side of the steel motor box.
Also seen here: the leaflet on the glass, chain outside, note of the contractor. The emergency exit is settled by the same tag: `co1_06_note_01`.
**Part 4, at the glass.** "Close mine for a second." It still says 1. Zoe's lie falls out.
**Either refuses:** 90 s without a hand on the crank, then `co1_06_zoe_04` and on.

```json
{
"co1_06_ui_01": {"who":"ui","kind":"objective","text":"140 turns. Seventy each.","vo":false,"beat":"co1.06_seventy_each"},
"co1_06_ui_01_hint": {"who":"ui","kind":"objective_hint","text":"The crank hangs at the info desk. One winds, one holds the ratchet.","vo":false,"beat":"co1.06_seventy_each"},
"co_sys_ui_07": {"who":"ui","text":"{n} watching you","vo":false,"beat":"sys"},
"co1_06_note_01": {"who":"note","text":"ALL PUBLIC DOORS CHAINED FROM OUTSIDE PER CONTRACT.\nHALVORSEN SITE SERVICES","vo":false,"beat":"co1.06_seventy_each"},
"co1_06_zoe_01": {"who":"zoe","text":"That's the mascot guy.","dir":"low, wants to be right","vo":true,"beat":"co1.06_seventy_each"},
"co1_06_danny_01": {"who":"danny","text":"It's ten at night.","dir":"low","vo":true,"beat":"co1.06_seventy_each"},
"co1_06_zoe_02": {"who":"zoe","text":"Okay. He's committed.","dir":"nervous respect","vo":true,"beat":"co1.06_seventy_each","when":"he has bowed or returned to his place"},
"co1_06_danny_02": {"who":"danny","text":"Is that you?","dir":"straining at the crank","vo":true,"beat":"co1.06_seventy_each","when":"it turns back"},
"co1_06_zoe_03": {"who":"zoe","text":"I'm holding it as hard as I can.","dir":"straining, first real fear","vo":true,"beat":"co1.06_seventy_each"},
"co1_06_danny_03": {"who":"danny","text":"Close mine for a second.","dir":"looking at his phone","vo":true,"beat":"co1.06_seventy_each","when":"dial at 0, 3 s"},
"co1_06_zoe_05": {"who":"zoe","text":"...Closed.","dir":"doing it","vo":true,"beat":"co1.06_seventy_each"},
"co1_06_danny_04": {"who":"danny","text":"It says one.","dir":"no expression at all","vo":true,"beat":"co1.06_seventy_each"},
"co1_06_danny_05": {"who":"danny","text":"You said you watched my videos.","dir":"it is the wrong moment and he knows it","vo":true,"beat":"co1.06_seventy_each"},
"co1_06_zoe_06": {"who":"zoe","text":"...I was going to.","dir":"small","vo":true,"beat":"co1.06_seventy_each"},
"co1_06_zoe_04": {"who":"zoe","text":"Okay. Roof.","dir":"changing the subject with her whole body","vo":true,"beat":"co1.06_seventy_each"}
}
```
Reused: `co2_01_danny_01`, `co2_01_zoe_01` ("Why's he coming at me?" / "Because you're looking at him!") in part 1, **voice: always** the first time.

#### `co1.07_on_your_shoulders` · 3 min
**Goal** `co1_07_ui_01`. **Place** Home room 18 (washing room), ladder `ladder_home` over F (−7,−29.6), folded, ring at 4.1 m.
**Job 4.** Both push the display washer (empty shell) 5 m under the ladder: 8 s together. A climbs onto it and onto B's shoulders ([Interact], both confirm by holding). **A** is at 3.4 m, sees over the walls of all twenty rooms, feels in the dark for the ring (hand follows the view, 6 to 10 s). **Three rooms away a white hand smooths a bedcover, and stops.** **B** sees the floor and A's shoes and keeps the balance: the view tilts, step under it within 1.2 s. If A turns the view faster than 90°/s or lets go, the tilt grows: *that is how B learns there was something to flinch at.* Falling: 1.5 s, noise .6, no harm, again.
Ring pulled: the ladder comes down by itself, slow, oiled.
**One alone:** the Stand-in stands under the ladder, shoulders ready.

```json
{
"co1_07_ui_01": {"who":"ui","kind":"objective","text":"Get that ladder down","vo":false,"beat":"co1.07_on_your_shoulders"},
"co1_07_ui_01_hint": {"who":"ui","kind":"objective_hint","text":"Push the washer under it. Then one of you on the other one's shoulders.","vo":false,"beat":"co1.07_on_your_shoulders"},
"co1_07_danny_01": {"who":"danny","text":"What do you see?","dir":"from below, face at her shins","vo":true,"beat":"co1.07_on_your_shoulders","when":"he carries"},
"co1_07_zoe_01": {"who":"zoe","text":"Everybody's beds. ...Stop moving.","dir":"the second half comes too fast","vo":true,"beat":"co1.07_on_your_shoulders","when":"he carries"},
"co1_07_danny_02": {"who":"danny","text":"That's you moving.","dir":"straining","vo":true,"beat":"co1.07_on_your_shoulders","when":"he carries"},
"co1_07_zoe_02": {"who":"zoe","text":"What do you see?","dir":"from below, strained","vo":true,"beat":"co1.07_on_your_shoulders","when":"she carries"},
"co1_07_danny_03": {"who":"danny","text":"Beds. Beds. More... beds.","dir":"stops for a second before the last word","vo":true,"beat":"co1.07_on_your_shoulders","when":"she carries"},
"co1_07_zoe_03": {"who":"zoe","text":"Why are you shaking?","dir":"strained, she can feel it","vo":true,"beat":"co1.07_on_your_shoulders","when":"she carries"}
}
```

#### `co1.08_one_person` · 4 min · rest, save, first stopping point
**Goal** `co1_08_ui_01`. **Way** ladder, cat walk over Home, ring, plant room, hatch: 80 + 25 m, single file. **Place** the sign deck **(new, wish 1 in section 6)**: R (7..15, 15..24), y 13, letters MERRYFIELD along z 23.6. Steel arm, winch at R (11,22.6), chair hanging over the edge above G (10,24.8). Rain has stopped, a road far away, the car below, very small.
**What they read:** plate on the chair, two small signs at the winch, a tag on the bare axle.
**A** may read the winch, **B** may get the one bar of signal at `roof_signal` (14,8) and hears the dispatcher; the other hears half of it. Whoever is free may sit in the chair for fun: it swings, the harness clicks, everything is harmless.
Plant for co3.05: from up here the jack in the open trunk is not visible, but `co1_08_danny_02` says who opens the doors.
**Ends** when tag and phone are both done, or 90 s after the tag.

```json
{
"co1_08_ui_01": {"who":"ui","kind":"objective","text":"Take a look at it","vo":false,"beat":"co1.08_one_person"},
"co1_08_ui_02": {"who":"ui","kind":"objective","text":"Straps. Crank. Drum.","vo":false,"beat":"co1.08_one_person","when":"after the tag"},
"co1_08_sign_01": {"who":"note","text":"ONE PERSON","vo":false,"beat":"co1.08_one_person"},
"co1_08_sign_02": {"who":"note","text":"WINCH 1\nCHAIR 1","vo":false,"beat":"co1.08_one_person"},
"co1_08_note_01": {"who":"note","text":"DRUM IN WORKSHOP, LOWER LEVEL, 11/2019. TWO TO LIFT.\nUP THROUGH HOME, RM 18. THE OTHER HATCH IS FOR PEOPLE.\nCRANK: INFO DESK, SAME AS SHUTTER. W.","vo":false,"beat":"co1.08_one_person"},
"co1_08_dispatch_01": {"who":"crowd","speaker":"911 Dispatch","voice":"dispatcher","text":"Every car's out on the flood calls. Morning, earliest. Stay inside, and stay together.","dir":"phone filter, decent, worn out","vo":true,"beat":"co1.08_one_person"},
"co1_08_zoe_01": {"who":"zoe","text":"So one of us sits.","dir":"reading the plate","vo":true,"beat":"co1.08_one_person"},
"co1_08_danny_01": {"who":"danny","text":"And one of us winds.","dir":"trying the empty axle","vo":true,"beat":"co1.08_one_person"},
"co1_08_zoe_02": {"who":"zoe","text":"And who winds the one who winds?","dir":"it was going to be a joke","vo":true,"beat":"co1.08_one_person"},
"co1_08_danny_02": {"who":"danny","text":"Whoever's down gets the bar out of your trunk and opens the doors. Easy.","dir":"convinced, for now","vo":true,"beat":"co1.08_one_person"},
"co1_08_zoe_03": {"who":"zoe","text":"She said stay together.","dir":"quiet","vo":true,"beat":"co1.08_one_person"},
"co1_08_danny_03": {"who":"danny","text":"It's a really small chair.","dir":"looking down","vo":true,"beat":"co1.08_one_person"}
}
```

### Stretch 2. Two to lift

#### `co2.01_one_for_the_other` · 4 min
**Goals** `co2_01_ui_02` (upper), `co2_01_ui_03` (ground). **Way down** `ladder_exit` C (12,13.5), opens only from above, to F (9,13.5).
**Job 5.** Two errands: **straps** in the Home stock room F (2,−31.5), 58 m, then 61 m to the west stairs. **Hoist pin** in the staff room G (13.8,−30.8), 104 m, then 59 m. Together 119 against 163 m, 17 s apart; whoever has the shorter way arrives first and has something to look at. Going together is allowed and takes three minutes longer.
Both corridors are 50 to 57 m long and dark; `btn_svc_f` and `btn_svc_g` give 40 s. Over Walt's plate hangs a card in neat hand lettering: **ONE FOR THE OTHER.** The button upstairs lights the corridor downstairs and the other way round. *He has rewired it because two of you came.* So nobody can help himself, and whoever forgets the friend leaves him in the dark with two window figures that stand in each corridor.
**A and B** see their own corridor go dark at a moment the other decides. The light is the conversation; no words needed.
**The third hand.** They meet at the west stairs, `stairs_g_door` / `stairs_f_door`, both in sight of each other, four empty hands. In the corridor they just left the light goes on. Forty seconds. Off. **On again.** Somebody is still buying it for them. (If they went together: the light over them simply never went out.)
**Own torch** always works, so nobody is ever fully blind. **Hide:** `hide_home_stock`, `hide_staff_locker`.
**State:** `straps`, `pin` in the belts.

```json
{
"co2_01_ui_02": {"who":"ui","kind":"objective","text":"Lifting straps. Home stock room.","vo":false,"beat":"co2.01_one_for_the_other"},
"co2_01_ui_03": {"who":"ui","kind":"objective","text":"Hoist pin. Staff room.","vo":false,"beat":"co2.01_one_for_the_other"},
"co2_01_ui_02_hint": {"who":"ui","kind":"objective_hint","text":"Upper corridor, last door before the stairs. Your button lights the other corridor.","vo":false,"beat":"co2.01_one_for_the_other"},
"co2_01_ui_03_hint": {"who":"ui","kind":"objective_hint","text":"Ground floor, behind Toy Kingdom. Your button lights the other corridor.","vo":false,"beat":"co2.01_one_for_the_other"},
"co2_01_sign_01": {"who":"note","text":"ONE FOR THE OTHER","vo":false,"beat":"co2.01_one_for_the_other"},
"co2_01_danny_02": {"who":"danny","text":"My button's broken.","dir":"on the phone, walking","vo":true,"beat":"co2.01_one_for_the_other","when":"he presses first"},
"co2_01_zoe_02": {"who":"zoe","text":"No, that's mine. Press it again.","dir":"on the phone, suddenly lit","vo":true,"beat":"co2.01_one_for_the_other"},
"co2_01_zoe_03": {"who":"zoe","text":"This button does nothing.","dir":"on the phone, annoyed","vo":true,"beat":"co2.01_one_for_the_other","when":"she presses first"},
"co2_01_danny_03": {"who":"danny","text":"It does me. Do it again.","dir":"on the phone, grateful","vo":true,"beat":"co2.01_one_for_the_other"},
"co2_01_danny_04": {"who":"danny","text":"You can stop pressing it.","dir":"looking back down the corridor","vo":true,"beat":"co2.01_one_for_the_other","when":"6 s after the light goes on behind them"},
"co2_01_zoe_04": {"who":"zoe","text":"I'm standing right here.","dir":"very quiet","vo":true,"beat":"co2.01_one_for_the_other"}
}
```

#### `co2.02_hold_my_hand` · 4.5 min · "I'm holding your hand"
**Goal** `co2_02_ui_02`. **Place** mannequin store, `storage_door` (−20,−3.5) to `d_stor_n` (−27,−24), 22 m, no light. He is in there: one hears him fold plastic and hum three notes. A beam on him is a look. So: no lights.
**Job 6.**
1. At the door both hold [Interact]: two hands meet in both pictures. **[Squeeze]** ([Talk] while holding) is seen, heard and felt (rumble .12 s). The one in front walks at 1.3 m/s; the one behind is led on a 1.0 m line and can look around.
2. Three rows in the dark, 14 m, about 60 s. Soles, plastic, the three notes nearer, past at arm's length, away. If a torch goes on, he comes, by the rule of 1.2.1.
3. A row stands across the aisle, a figure every 40 cm. A lane to the left, a lane to the right, each for one. **They must let go.** 8 m each, one hand on the plastic, about 10 s. Lanes: x −29.0 and x −22.5, both z −14 to −22, a double row between them, no sight across.
4. At the end of each lane, where the friend must be, a hand is held out, palm up. The prompt says only `co2_02_ui_03` "Hand". Both take it.
5. It does not pull. So both stand and wait, each politely, for the other to go first. Whoever squeezes gets nothing back.
6. After 12 s, or when somebody uses a torch or lets go: somebody pulls the cord of the lamp, for them, because one should not have to stand in the dark. The bulb swings. **They stand 6.5 m apart, each hand in hand with a mannequin.** The two mannequins look at each other. The bands are orange, on the wrong wrists.
7. Nothing follows. The door to the workshop is held open by its spring.

**Fair:** the hand was cold, it did not squeeze, and the prompt never said whose it was.
**Only one lets go early?** That one gets the lamp; the other sees it from the lane. **They use lights all the time:** he comes, a two-person hide in the plastic (`hide_store_wrap`, `hide_store_cage`, `hide_store_aisle`), and on the way out the two figures stand there hand in hand. The scene is lost, the thought is not.
**Silent pairs:** the same, and stronger.
**One alone:** the Stand-in's hand is there from the first step. It leads well.

```json
{
"co2_02_ui_02": {"who":"ui","kind":"objective","text":"Through the store. Lights off.","vo":false,"beat":"co2.02_hold_my_hand"},
"co2_02_ui_02_hint": {"who":"ui","kind":"objective_hint","text":"Hold hands: [{Interact}]. Squeeze: [{Talk}]. Far left corner.","vo":false,"beat":"co2.02_hold_my_hand"},
"co2_02_ui_03": {"who":"ui","text":"[{Interact}] Hand","vo":false,"beat":"co2.02_hold_my_hand"},
"co2_02_ui_04": {"who":"ui","text":"[{Talk}] Squeeze","vo":false,"beat":"co2.02_hold_my_hand"},
"co2_02_zoe_02": {"who":"zoe","text":"No lights. Give me your hand.","dir":"barely voiced","vo":true,"beat":"co2.02_hold_my_hand","when":"she is in front"},
"co2_02_danny_02": {"who":"danny","text":"Light off. Hand.","dir":"barely voiced","vo":true,"beat":"co2.02_hold_my_hand","when":"he is in front"},
"co2_02_zoe_03": {"who":"zoe","text":"There's a way left and a way right. ...See you on the other side.","dir":"does not want to","vo":true,"beat":"co2.02_hold_my_hand","when":"she is in front"},
"co2_02_danny_03": {"who":"danny","text":"One each. ...Ten seconds. See you there.","dir":"does not want to","vo":true,"beat":"co2.02_hold_my_hand","when":"he is in front"},
"co2_02_zoe_04": {"who":"zoe","text":"I thought that was you.","dir":"wiping her palm on her jacket","vo":true,"beat":"co2.02_hold_my_hand","when":"8 s after the lamp"},
"co2_02_danny_04": {"who":"danny","text":"I squeezed. Like, four times.","dir":"trying to laugh","vo":true,"beat":"co2.02_hold_my_hand","when":"8 s after the lamp and he pressed squeeze"}
}
```

#### `co2.03_one_hollow` · 2 min
**Goal** `co2_03_ui_02`. **Place** workshop B (−13,−31).
On the table the drum: steel, .9 m across, rope on it, a tag on the **underside** (readable only when it hangs or is turned: `co2_03_sign_01`). Beside it an open crate, padded, cut out to fit **one** person. On the lid two chalk outlines, one over the other: one with a backpack, one with a bomber jacket, with measurements correct to the centimetre. **On each screen the player's own outline is the finished one.** Not a lie about the friend: a drawing seen from the own side; the lid is lit from two lamps, and which outline is thicker depends on where you stand (shader: the outline of the viewer's side is lit). Pairs who talk will argue.
**Both:** straps over the shoulders ([Interact] each), drum off the table: `PairCarry` starts.
**Hide:** `hide_hamper`. **One alone:** trolley board under the drum: rolls.

```json
{
"co2_03_ui_02": {"who":"ui","kind":"objective","text":"The drum","vo":false,"beat":"co2.03_one_hollow"},
"co2_03_ui_02_hint": {"who":"ui","kind":"objective_hint","text":"Straps on, both of you. Then lift: [{Interact}].","vo":false,"beat":"co2.03_one_hollow"},
"co2_03_sign_01": {"who":"note","text":"SIGN WINCH. CARRIES ONE.","vo":false,"beat":"co2.03_one_hollow","when":"the underside is seen"},
"co2_03_zoe_02": {"who":"zoe","text":"That's my jacket. That's my exact jacket.","dir":"finger on the chalk","vo":true,"beat":"co2.03_one_hollow","when":"she looks at the lid first"},
"co2_03_danny_02": {"who":"danny","text":"No. That's a backpack.","dir":"sure of it","vo":true,"beat":"co2.03_one_hollow"},
"co2_03_danny_03": {"who":"danny","text":"There's only room for one in there.","dir":"looking into the crate","vo":true,"beat":"co2.03_one_hollow"},
"co2_03_zoe_03": {"who":"zoe","text":"One what?","dir":"strap already on her shoulder","vo":true,"beat":"co2.03_one_hollow"}
}
```

#### `co2.04_the_drum` · 5 min · "Did it just get lighter?"
**Goal** `co2_04_ui_01`. **Way** workshop, `d_work2`, `d_stor_n`, store, `d_storage`, west ring, chapel door: 33 + 28 m; after the rest 23 m to the dock. **Three legs** for the undoing: workshop to `d_storage`, `d_storage` to chapel, chapel to dock. The flats in front of `d_stage` close the way through the studio **(wish 2)**.
**Job 7.** The bulb in the store still swings.
1. *Free stretch.* The one walking backwards is steered. The figures stand. Whoever is behind A is held by B's eyes, whoever is behind B by A's.
2. *First corner.* In the turn both see the same wall for two seconds. One scrape. One step, and it is true.
3. *Second corner.* Two scrapes. Behind B a figure no longer has its arms at its sides. It holds them in front of it, half open, **as if it were carrying something.** Only A sees that.
4. *Third corner, the longest.* No scrape at all. Then the drum gets lighter. Both feel it: speed goes from 1.25 to 1.6 m/s, breath quieter, straps stop creaking, rumble halves.
5. A sees why: beside B's gloves lie two porcelain hands. B sees only A's face. It walks **only** while neither looks at it; as long as A looks, the third pair of hands is simply *there*, moving with the drum as a rider of the drum, not as a walking figure (exception to 1.2.2, the only one; no scrapes).
6. It is easier. It lasts to the chapel door. There the weight comes back, all of it, in one jolt. Nothing enters the chapel.
**Chapel:** set it down, sit, breathe. Number off. No clock.
**At stake:** letting go drops it, loud, all heads turn; the nearest unseen figure takes two steps. Hurrying makes corners short and loud, slow is long and quiet.
**Undoing:** drum alone and unseen for 60 s: one leg back (rule 1.2.6).
**Hide:** `hide_store_aisle`, `hide_archive_shelf`. **Silent pairs:** the pace says it to both.
**One alone:** the Stand-in carries, walking backwards, its face lit the whole way.

```json
{
"co2_04_ui_01": {"who":"ui","kind":"objective","text":"Drum to the hoist","vo":false,"beat":"co2.04_the_drum"},
"co2_04_ui_01_hint": {"who":"ui","kind":"objective_hint","text":"Hoist: loading bay. The chapel is on the way, if you need to sit.","vo":false,"beat":"co2.04_the_drum"},
"co2_04_danny_01": {"who":"danny","text":"Left. Little more. Good.","dir":"steering, whisper","vo":true,"beat":"co2.04_the_drum","when":"he walks forward, a left corner"},
"co2_04_danny_02": {"who":"danny","text":"Right. Right. Slow.","dir":"steering, whisper","vo":true,"beat":"co2.04_the_drum","when":"he walks forward, a right corner"},
"co2_04_zoe_01": {"who":"zoe","text":"Left. More. Stop there.","dir":"steering, whisper","vo":true,"beat":"co2.04_the_drum","when":"she walks forward, a left corner"},
"co2_04_zoe_02": {"who":"zoe","text":"Right. Easy. Easy.","dir":"steering, whisper","vo":true,"beat":"co2.04_the_drum","when":"she walks forward, a right corner"},
"co2_04_danny_03": {"who":"danny","text":"Did it just get lighter?","dir":"surprised, almost pleased","vo":true,"beat":"co2.04_the_drum","when":"voice: always; he walks backwards"},
"co2_04_zoe_03": {"who":"zoe","text":"Did it just get lighter?","dir":"surprised, almost pleased","vo":true,"beat":"co2.04_the_drum","when":"voice: always; she walks backwards"},
"co2_04_danny_04": {"who":"danny","text":"Keep walking. Just... keep walking.","dir":"looking past her shoulder, no breath","vo":true,"beat":"co2.04_the_drum","when":"he sees the hands"},
"co2_04_zoe_04": {"who":"zoe","text":"Eyes on me. Keep going.","dir":"far too calm","vo":true,"beat":"co2.04_the_drum","when":"she sees the hands"}
}
```
Reused: `co2_03_danny_01`, `co2_03_zoe_01` ("Are they moving?" / "Do not ask me if they're moving."), order swapped, at corner one.

#### `co2.05_four_feet` · 3.5 min
**Goals** A `co2_05_ui_01`, B `co2_05_ui_02`. **Place** info desk hook G (4.95,9.05), glass floor `atrium_glass` G (0,3.4), chapel below.
**Job 8.** The hoist wheel at the dock has a bare axle; the crank hangs at the info desk again (he puts things back). A goes: west stairs, street, 116 m, 45 s. Back would be as long. Shorter: the frame of the glass floor has a brass air grille; under it lies the chapel (`grille_glass` **(new prop)**, at (0,3.4)). A crouches on the glass, torch down, and lets it fall.
**B** stands below, looks up, sees A's soles in the light. **And, three metres behind them, a second pair, large, yellow, side by side, waiting its turn.** A does not know; A's number says 1. (If B looks up at A: 2.)
**B's choice.** Look at him until he notices (dwell): he looks down between his shoes and comes, away from A, to B: 107 m, 2.4 m/s, 45 s. Or say nothing and use [Don't look]. A torch from below throws both shadows on the ceiling of the hall: A sees two.
**Here the pair learns that looking is not only a mistake. It is how you take him off your friend.**
**Catching:** B holds [Interact] under the grille; missed, it lies on the floor, noise .7. **Dropped by nobody:** after 90 s it falls by itself: something pushes it through with a yellow toe.
**The drum** stands at the dock, 23 m from the chapel, alone: undoing possible (60 s).
**Hide:** A `hide_info`, `hide_cart_g`. B: the chapel itself. **One alone:** walk down with it.

```json
{
"co2_05_ui_01": {"who":"ui","kind":"objective","text":"Get the crank back","vo":false,"beat":"co2.05_four_feet","when":"nobody has it"},
"co2_05_ui_02": {"who":"ui","kind":"objective","text":"Be under the glass. Catch it.","vo":false,"beat":"co2.05_four_feet","when":"the friend is on the way to the desk"},
"co2_05_ui_01_hint": {"who":"ui","kind":"objective_hint","text":"Info desk. There's a brass vent in the glass floor, right over the chapel.","vo":false,"beat":"co2.05_four_feet"},
"co2_05_danny_01": {"who":"danny","text":"Drop it.","dir":"calling up, hands open","vo":true,"beat":"co2.05_four_feet","when":"he is below"},
"co2_05_zoe_01": {"who":"zoe","text":"Drop it.","dir":"calling up, hands open","vo":true,"beat":"co2.05_four_feet","when":"she is below"},
"co2_05_danny_02": {"who":"danny","text":"Got it! ...Come down. Come down now.","dir":"the voice changes in the pause","vo":true,"beat":"co2.05_four_feet","when":"he caught it and has seen the shoes"},
"co2_05_zoe_02": {"who":"zoe","text":"Got it. Don't turn around. Just walk.","dir":"very even","vo":true,"beat":"co2.05_four_feet","when":"she caught it and has seen the shoes"}
}
```

#### `co2.06_how_heavy` · 4.5 min · the turn of the night
**Goal** B `co2_06_ui_01`, A `co2_06_ui_02`. **Place** hoist shaft, 1.8 × 1.25 m, from dock B (−9,22.75) to food court F (−9,22.75), 10 m straight up, 120 m by the stairs. At the ground floor a blind wall.
**Job 9.** **A** above at the brake: puts in the pin, a lever that locks when let go. Hatch half up, looks down the shaft. **B** below at the wheel with the crank. `HandHoist` **(new)**: 30 turns; .9 turns/s with the drum (15 kg in the arm), .45 with him. In the cab, as since 2008, a hand lamp burns.
1. A releases the brake: the empty cab comes down; B tilts the drum over the sill (alone, 3 s).
2. Turns 1 to 14, ordinary. A sees a light climbing.
3. Turn 15: a knock. **The wheel gets heavier. Much.** Below, B sees only an empty shaft.
4. A sees the light on the wall. The edge of the drum. Beside it, neatly together, two knees; gloves folded on the drum like on a handbag. He looks straight ahead, as people do in lifts. Then he turns the drum over and reads the underside. **`CARRIES ONE`. He reads it for a long time.** A can read it too.
5. A has one sentence: [Talk] `co2_06_*_01` "How heavy is it?" B's figure answers from what the hands feel: `co2_06_*_02`. (voice: always)
6. Each of the two can decide with the hands:
   - **Wind on:** he arrives above, gets out, lifts the drum over the sill, puts it down gently, straightens up and looks at A. *To(A).*
   - **Wind back:** he arrives below, at B, who did it on purpose; `hide_loading` is 1.5 m away. *To(B).* The drum goes up a second time; he does not ride twice.
   - **Let go / hold the brake:** the cab hangs. 6 s: he tilts his head back and looks up. 40 s: he takes the rope and pulls himself up, click by click, 12 s. *To(A).* Nobody has to choose, and it never stays there.
7. In every case the drum ends upstairs (B may have to wind again: 33 s, unhurried) and he has somebody.
**Fair:** nobody can be grabbed inside the food court, it has one opening: he lets A pass, holding the chair for A.
**Hide:** `hide_loading`; food court `hide_kitchen` and, new, `hide_counter_f` **(wish 5)**.
**One alone:** the brake pin holds; wind from below, walk up. He rides, gets off, and bows; no chase (1.7). The tag is read all the same.

```json
{
"co2_06_ui_01": {"who":"ui","kind":"objective","text":"Bring it up","vo":false,"beat":"co2.06_how_heavy","when":"at the wheel"},
"co2_06_ui_02": {"who":"ui","kind":"objective","text":"Hold the brake","vo":false,"beat":"co2.06_how_heavy","when":"at the food court"},
"co2_06_ui_01_hint": {"who":"ui","kind":"objective_hint","text":"One of you upstairs at the food court, one down here at the wheel.","vo":false,"beat":"co2.06_how_heavy"},
"co2_06_ui_03": {"who":"ui","text":"[{Talk}] How heavy is it?","vo":false,"beat":"co2.06_how_heavy"},
"co2_06_danny_01": {"who":"danny","text":"How heavy is it?","dir":"down the shaft, careful, nothing else","vo":true,"beat":"co2.06_how_heavy","when":"voice: always; he is above"},
"co2_06_zoe_01": {"who":"zoe","text":"How heavy is it?","dir":"down the shaft, careful, nothing else","vo":true,"beat":"co2.06_how_heavy","when":"voice: always; she is above"},
"co2_06_danny_02": {"who":"danny","text":"...Heavier than it was.","dir":"from below, straining, begins to understand","vo":true,"beat":"co2.06_how_heavy","when":"voice: always; he winds"},
"co2_06_zoe_02": {"who":"zoe","text":"...Heavier than it was.","dir":"from below, straining, begins to understand","vo":true,"beat":"co2.06_how_heavy","when":"voice: always; she winds"}
}
```

#### `co2.07_pass_him_on` · 2.5 min · chase 1: the relay
**Goal** `co2_07_ui_01`. Whoever he goes to runs. The other is one or two storeys away and comes to meet them: 66 m from the food court, 86 m from the dock; both ways join at the west stairs, ten metres from the booth.
**Job 10.** Look at him for a dwell: he changes over, the partner is free, gets breath and gets ahead. A strong player can take him off a weak one again and again. Each change makes him slower to believe it.
On the way: two window figures rise (he lifts his arm, they lift theirs), never both on one side of the street; one vacuum crosses at `corridor_g_w` (see 1.2.6).
Barks, whoever has a hand free: `co4_01_danny_01`, `co4_01_zoe_01` ("Is he close?" / "Don't ask me that!"; exist).
**Solo chases are about your route. This one is about when you turn round for somebody.**
**Ends** when both are in the booth, or one is in and the other has been out of his sight for 8 s. **Nobody goes to the booth:** after 150 s he straightens a poster and walks off; the beat ends where you are.
**One alone:** ordinary short chase, at Viewer speed.

```json
{
"co2_07_ui_01": {"who":"ui","kind":"objective","text":"Photo booth. Both of you.","vo":false,"beat":"co2.07_pass_him_on"},
"co2_07_ui_01_hint": {"who":"ui","kind":"objective_hint","text":"He follows whoever looked at him last.","vo":false,"beat":"co2.07_pass_him_on"},
"co2_07_danny_01": {"who":"danny","text":"Hey! Big guy! Over here!","dir":"full voice, terrified, doing it anyway","vo":true,"beat":"co2.07_pass_him_on","when":"voice: always, once; he takes him over"},
"co2_07_zoe_01": {"who":"zoe","text":"Hey! Yellow! This way!","dir":"full voice, terrified, doing it anyway","vo":true,"beat":"co2.07_pass_him_on","when":"voice: always, once; she takes him over"}
}
```

#### `co2.08_one_breath` · 2.5 min · then rest, save, second stopping point
**Goal** `co2_08_ui_01`. **Place** `hide_photo_booth`, one bench, one curtain, two people.
**Job 11.** One breath between two: `PairBreath` **(new)**: while one holds [HoldBreath] (7 s, recovers 4 s), the other may breathe. Both breathing at once moves the curtain; 1.5 s of that and he looks in, closes the curtain again, neatly: *occupied.* He does not take anybody out of here; it costs a dwell of fright and starts the count again.
He stands outside, shoes under the edge. He hums. After 25 s he puts in a coin. **The booth does what it is for: four flashes.** (The one loud moment of the night, for both, never while a connection is being restored.) In four flashes one sees four pictures of the curtain; in the last one it is a little open. Steps, going away.
In the tray a strip, cut lengthwise. **He has taken his half.** On what is left: Danny, Zoe, and an arm around both.
Then two minutes nothing. They may sit there. The fourth note sounds, once.

```json
{
"co2_08_ui_01": {"who":"ui","kind":"objective","text":"Don't breathe. Both of you.","vo":false,"beat":"co2.08_one_breath"},
"co2_08_ui_01_hint": {"who":"ui","kind":"objective_hint","text":"Take turns: [{HoldBreath}].","vo":false,"beat":"co2.08_one_breath"},
"co_stop_here": {"who":"ui","text":"Good place to stop. It's saved.","vo":false,"beat":"sys"},
"co2_08_zoe_01": {"who":"zoe","text":"...It's alphabetical.","dir":"long after, tired, almost kind","vo":true,"beat":"co2.08_one_breath","when":"after co4_03_danny_01"}
}
```
Reused after the flashes: `co1_03_danny_02` "There's three people in this.", `co1_03_zoe_02` "...Who's the tall one?"; in the rest: `co4_03_danny_01` "You can go first in the title."

### Stretch 3. One person

#### `co3.01_he_helps` · 2.5 min
**Goal** `co3_01_ui_02`. They come back up from the booth. The drum is no longer at the hoist. It stands **further on**: F (−14,−8.5), 30 m nearer to Home, straps folded, crank polished, on top. 32 m are left to the ladder.
From here on he does it for them. `d_home_f` is held open by a figure with a stretched-out arm. The cone in the way has been put aside. Lamps point where they have to go. **Not one figure moves for three minutes** (both budgets off; the pair cannot know). Pairs will want to know why it is suddenly so easy. Some will remember the tag.
**A and B** carry (`PairCarry`). **Hide:** not needed; all places open. **One alone:** the Stand-in stands ready at its end of the drum.
**Silent pairs:** there is nothing to say.

```json
{
"co3_01_ui_02": {"who":"ui","kind":"objective","text":"Drum to the ladder. Home, room 18.","vo":false,"beat":"co3.01_he_helps"},
"co3_01_danny_04": {"who":"danny","text":"Did you move it?","dir":"plain question","vo":true,"beat":"co3.01_he_helps"},
"co3_01_zoe_04": {"who":"zoe","text":"I thought you moved it.","dir":"plain answer","vo":true,"beat":"co3.01_he_helps"},
"co3_01_zoe_05": {"who":"zoe","text":"Why is this easy?","dir":"suspicious, walking","vo":true,"beat":"co3.01_he_helps","when":"after the held door"},
"co3_01_danny_05": {"who":"danny","text":"Don't. Don't say it.","dir":"superstitious","vo":true,"beat":"co3.01_he_helps"}
}
```

#### `co3.02_bedtime` · 5.5 min · chase 2: the slow kind
**Goals** B `co3_02_ui_02`, A `co3_02_ui_03`. **Place** Home; ladder and rope at F/C (−7,−29.6).
**Job 12.** **A** goes up, has the rope, a lamp and the view over the walls of twenty rooms. **B** stays below with the drum, hooks it on. **Three pulls,** each 8 s, 1.4 m, noise .7. He is putting the house to bed: room by room, cover, pillow, lamp on, lamp off, 14 s a room. While he hums, a pull is not heard. Between pulls B must be somewhere else: `hide_home_hamper` 2 m, `hide_coats_19` 10 m, `hide_bed_14` 14 m.
**A's lamp** leads B with a spot on the floor: here, wait, not there. He sees the spot too. Still for longer than three seconds, and he comes to look at it. So it can also call him away.
**If B lies in a bed** (`hide_bed_*`), he comes to that bed as well. He tucks B in. He is thorough. He takes the second pillow away with him. (Not a catch, if B holds still for 6 s.)
**Only A sees room 2:** two beds side by side, two people tucked in to the chin. Red hood, teal hair. Orange bands, on the wrong wrists. The characters say nothing. Whether A tells is A's affair.
**The end:** drum up. When B climbs, **somebody holds the ladder steady at the bottom.** He does not come after them. He holds it until both feet are off, as one does. Line `co3_02_*_04`.
Here he does *not* help with the drum: it is loud, and it is bedtime. Pairs who have begun to count on him are wrong once.
**Caught here:** put to bed, room 5, 6, 9 or 12, whichever is free and ≤ 40 m.
**One alone:** you haul from above; the Stand-in hooks on. Two pulls instead of three.

```json
{
"co3_02_ui_02": {"who":"ui","kind":"objective","text":"Hook it on. Then get out of the way.","vo":false,"beat":"co3.02_bedtime","when":"below"},
"co3_02_ui_03": {"who":"ui","kind":"objective","text":"Haul. Three pulls.","vo":false,"beat":"co3.02_bedtime","when":"above"},
"co3_02_ui_03_hint": {"who":"ui","kind":"objective_hint","text":"You can see over the walls. Your light shows {partner} where to go. He sees it too.","vo":false,"beat":"co3.02_bedtime"},
"co3_02_zoe_02": {"who":"zoe","text":"Wait. Wait. ...Now.","dir":"from above, whisper","vo":true,"beat":"co3.02_bedtime","when":"she is above, he is two rooms away"},
"co3_02_danny_02": {"who":"danny","text":"Stay. Stay. ...Okay, go.","dir":"from above, whisper","vo":true,"beat":"co3.02_bedtime","when":"he is above, Peeky is two rooms away"},
"co3_02_danny_04": {"who":"danny","text":"Thanks for holding it.","dir":"climbing, out of breath, speaking down","vo":true,"beat":"co3.02_bedtime","when":"voice: always; he climbs last"},
"co3_02_zoe_04": {"who":"zoe","text":"...I'm up here.","dir":"right above him","vo":true,"beat":"co3.02_bedtime","when":"voice: always; he climbs last"},
"co3_02_zoe_05": {"who":"zoe","text":"Thanks for holding it.","dir":"climbing, out of breath, speaking down","vo":true,"beat":"co3.02_bedtime","when":"voice: always; she climbs last"},
"co3_02_danny_05": {"who":"danny","text":"...Zo. I'm up here.","dir":"right above her","vo":true,"beat":"co3.02_bedtime","when":"voice: always; she climbs last"}
}
```
Reused: `co3_02_zoe_01` / `co3_02_danny_01` ("On three, or after three?" / "There's a difference?") before pull one.

#### `co3.03_single_file` · 1.5 min · rest
**Goal** `co3_03_ui_02`. The cat walk is 1.4 m wide, 80 m to the plant room: one behind the other, the drum between them on the grating, 1.3 m/s. Below, through the gaps, the street. The figures stand there in rows, **all faces turned up.** Nobody follows. In the plant room a chain hoist takes the last three metres (`chain_hoist`, exists). He has opened the hatch for them; a yellow rag lies on the sill, so that nobody hurts a hand.
Reused: `co3_03_zoe_01` / `co3_03_danny_01` ("...Did you move?" / "...Did you?"), when both have stopped.

```json
{
"co3_03_ui_02": {"who":"ui","kind":"objective","text":"Roof","vo":false,"beat":"co3.03_single_file"}
}
```

#### `co3.04_who_sits` · 5 min · 03:30, grey in the east
**Goal** `co3_04_ui_04`. **Place** the sign deck. The winch stands across the edge, a drum with **an axle end on each side**. There is one crank.
1. Hang the drum in, together, the last time face to face. Crank on. Chair out over the edge. The plate.
2. **No question on the screen.** Prompts: chair `co3_04_ui_05`, winch `co3_04_ui_06`. Whoever sits, sits. He can get up again until the first half turn; then the harness is shut and the winch only goes one way. In the background the hatch stands open.
3. The other winds. 50 s, a click with each half turn, 16 turns. **The one in the chair** faces the wall: plaster, rust, a dark window with the own reflection, and above, the edge getting smaller, with a head and an arm.
4. *Turn 6.* **The winder** hears steps on the gravel. Turning round is allowed; then the chair stops and the friend hangs there.
5. *Turn 7.* The crank gets light. Opposite, on the other side of the drum, at the other axle end, somebody has sat down. **He has brought his own crank.** Face to face, as with the drum. He keeps the rhythm. If the winder looks up, he nods. The winder's number: 1.
6. The winder lets go. **The chair goes on down at the same speed, without a jolt.** He is letting your friend go home. He wants it more than anybody.
7. *At the same moment, for the one in the chair:* over the edge a head leans out, hood or bob of the friend, very still. (The Stand-in.) The number says 0. "Are you looking at me?" "I'm at the crank." Then two outlines against the sky, winding in time.
8. Touchdown, G (10,24.8). Rope slack. Up there he takes his hand off, wipes it on his trousers, and holds it out to the winder. Prompt `co3_06_ui_04` **"Stay"**, hold 2 s with a second question from the picture itself: he bows his head and waits. It can be refused by walking away. He waits politely, 10 s, before he comes after.

**Two different things happen to two people in the same second, and each can only believe the other.**

**Rules that keep it moving**

| Situation | After | What happens |
|---|---|---|
| somebody sits, nobody winds | 60 s | he comes, bows, and winds. Beat goes on |
| nobody has gone down | 180 s with nobody seated, 300 s in all | nobody seated: he sits down himself, ending **None**. Somebody seated: the chair goes down |
| one partner dropped out | at once | sit: he winds you down. The figure stays up and is "inside" |
| both stand at the winch and somebody wants out of it | | get up, sit down, swap, as often as they like within the 300 s |

**One alone** sees no Stand-in at the edge; it stands at the winch.

```json
{
"co3_04_ui_04": {"who":"ui","kind":"objective","text":"One sits. One winds.","vo":false,"beat":"co3.04_who_sits"},
"co3_04_ui_05": {"who":"ui","text":"[{Interact}] Sit","vo":false,"beat":"co3.04_who_sits"},
"co3_04_ui_06": {"who":"ui","text":"[{Interact}] Wind","vo":false,"beat":"co3.04_who_sits"},
"co3_04_danny_03": {"who":"danny","text":"You go.","dir":"means it, mostly","vo":true,"beat":"co3.04_who_sits","when":"40 s, nobody sits, neither talks"},
"co3_04_zoe_03": {"who":"zoe","text":"You go.","dir":"means it, mostly","vo":true,"beat":"co3.04_who_sits","when":"3 s after"},
"co3_04_danny_04": {"who":"danny","text":"Are you looking at me?","dir":"from the chair, calling up, thin","vo":true,"beat":"co3.04_who_sits","when":"voice: always; he sits, turn 9"},
"co3_04_zoe_04": {"who":"zoe","text":"No. I'm at the crank.","dir":"honest, from behind the edge","vo":true,"beat":"co3.04_who_sits","when":"voice: always"},
"co3_04_zoe_05": {"who":"zoe","text":"Are you looking at me?","dir":"from the chair, calling up, thin","vo":true,"beat":"co3.04_who_sits","when":"voice: always; she sits, turn 9"},
"co3_04_danny_05": {"who":"danny","text":"I can't. I'm winding.","dir":"honest, from behind the edge","vo":true,"beat":"co3.04_who_sits","when":"voice: always"}
}
```

#### `co3.05_out_there_in_there` · 5 min · save
**Goals** out `co3_05_ui_01`, in `co3_05_ui_02`. The longest time apart. Both hear each other as before; the characters' phones work.

**Outside, A.** Wet asphalt, one lamp, frogs. For the first time tonight there is nothing here. He does not leave the building. The number is 0. Key on the front tire, trunk, bar, jack, 14 m from the doors. The front is steel with narrow slits **(wish 3)**; through them one sees where the friend's torch is just now. Four tools:
- **Headlights** (key, then switch): through the slits to the fountain, 30 m. Figures in light stand still. Peeky does not care.
- **Horn** (hold, noise 1.0 at `d_main`): he stops, looks up and goes to the front. That is away from the friend, or right to where the friend is about to arrive.
- **Bar on the chain:** four blows, 1.5 s each, each as loud as the horn. Chain off.
- **The car.** It starts at once. Nobody forbids it. No objective mentions it.

*When to be loud is the whole game out here.*

**Inside, B.** Takes the crank off the winch (forgotten: it hangs at the info desk, he puts things back) and goes down alone: hatch, plant, `ladder_exit`, exit corridor, 167 m, 64 s if nothing were there. He is on this way, and there is nobody to pass him on to. The whole night taught *look at him together*. That is gone. What helps: lamps, hiding, slow steps behind his back, and a horn out there.
**He undoes the way:** all lights he sees to lead towards Home, warm, one after the other. The way to the doors is the dark one. *Light is his way, the dark is yours.* Two figures get up from under dust sheets when passed the second time; the vacuum crosses once; thirty wind-up monkeys stand at the street end of the escalator.
**Hide:** `hide_locker_sec`, `hide_wc_f`, `hide_cart_f`, `hide_cart_g`, `hide_info`, `hide_photo_booth`.
**Caught, B:** he sits B down in the display bed of the left entrance window (`w_ent_l`, 6 m from the doors), song as always. Nobody can come through the steel, but A can still get B out: horn or bar, and he puts down the comb and goes to look what that is. B gets up by himself.
**Ends** when the chain is off **and** B stands at `shutter_shaft`. Whoever is first waits usefully: A lights and listens; B starts winding (the turns count).
**Car, A:** sit in, turn the key, hold the pedal: 12 s to the lot line z 58, belt chime, wipers. Let go at any time and it rolls out and stops; reverse works. **Past the line: ending One.**

```json
{
"co3_05_ui_01": {"who":"ui","kind":"objective","text":"Bar. Jack. Doors.","vo":false,"beat":"co3.05_out_there_in_there","when":"outside"},
"co3_05_ui_02": {"who":"ui","kind":"objective","text":"Down. Front doors.","vo":false,"beat":"co3.05_out_there_in_there","when":"inside"},
"co3_05_ui_01_hint": {"who":"ui","kind":"objective_hint","text":"The key is on the front tire. He can hear the horn.","vo":false,"beat":"co3.05_out_there_in_there"},
"co3_05_ui_02_hint": {"who":"ui","kind":"objective_hint","text":"Plant room, ladder, exit corridor. Bring the crank.","vo":false,"beat":"co3.05_out_there_in_there"},
"co3_05_ui_03": {"who":"ui","text":"[{Interact}] Horn","vo":false,"beat":"co3.05_out_there_in_there"},
"co3_05_ui_04": {"who":"ui","text":"[{Flashlight}] Headlights","vo":false,"beat":"co3.05_out_there_in_there"},
"co3_05_danny_01": {"who":"danny","text":"I'm outside. I'm outside! ...I'm outside.","dir":"joy, then he looks up at the roof","vo":true,"beat":"co3.05_out_there_in_there","when":"he landed"},
"co3_05_zoe_01": {"who":"zoe","text":"Okay. Okay. Key, trunk, bar, jack.","dir":"talking her hands into working","vo":true,"beat":"co3.05_out_there_in_there","when":"she landed"}
}
```

#### `co3.06_forty_two` · 3.5 min · chase 3, without a step
**Goals** in `co3_06_ui_01`, out `co3_06_ui_02`. **Place** both sides of the steel, `d_main` G (0,24).
**Job 14.**
1. First forty turns slack, as always; 29 s. **At forty-two a hand's width of light under the steel, and in it the other's shoes.** A pushes the jack in at (1.2,24.2).
2. From now on nobody can turn anything back: he pulls the crank back, the jack holds. **What one wins, the other holds.** That is the answer to the crank that beat four hands at 21:50. It never was about strength. It needed somebody on the other side.
3. Twelve strokes, 3.3 cm each, to 40 cm. Every third stroke needs three turns from inside. He takes back turns (1.2.10), never strokes.
4. Then he stands there, four metres behind B. Both can see him: B directly, A under the steel. *Between.* His head goes from one to the other with every creak.
5. **B lies down on the back, head to the steel, arms stretched out to the friend,** looking at him past the own feet ([Interact] `co3_06_ui_03`).
6. **A kneels in the wet, and sees two pairs of arms come out, side by side, palms up.** Same sleeves. Both with an orange band, one on the left wrist, one on the right. `[Hand]` on each. B can squeeze and speak. A held hand can be let go.
   - *The right one:* warm, trembles, squeezes, and a person's weight on it. [Interact] hold: slides 25 cm per second as long as at least one of the two looks at him.
   - *The wrong one:* cold, still, light as a clothes stand. It slides out half a metre, porcelain to the shoulder, and lies there. Costs 6 s and one jack stroke. **Never an ending, never a catch.**
7. For the last second the steel passes over B's face. Then only A is still looking. By the rule he goes to the one who looks: to A, on the other side. He reaches the edge. Two white gloves take hold of it from inside, **and lift it by a hand's width**, so that the backpack does not catch.
8. Both are out. He lets it down, slowly, without a bang. Yellow shoes in the gap; then no gap.

**If both look away** during 5 to 7: he goes back to work, and his work is B: song, window, as above; A can call him off with the horn; the jack stays where it is. Again from 5. No limit, no reload.
**His hand:** if B goes to him instead and takes the hand he holds out (it is offered once more at step 4, prompt "Stay", hold 2 s): ending *One*.
**One alone:** the figure works the missing side at half pace, whenever nobody looks at it. Then only one pair of arms comes out: the real one, or, if the friend inside is gone, the figure's.

```json
{
"co3_06_ui_01": {"who":"ui","kind":"objective","text":"Wind","vo":false,"beat":"co3.06_forty_two","when":"inside"},
"co3_06_ui_02": {"who":"ui","kind":"objective","text":"Jack. Twelve strokes.","vo":false,"beat":"co3.06_forty_two","when":"outside"},
"co3_06_ui_02_hint": {"who":"ui","kind":"objective_hint","text":"Under the edge. What {partner} winds, you hold.","vo":false,"beat":"co3.06_forty_two"},
"co3_06_ui_03": {"who":"ui","text":"[{Interact}] Lie down","vo":false,"beat":"co3.06_forty_two"},
"co3_06_ui_04": {"who":"ui","text":"[{Interact}] Stay","vo":false,"beat":"co3.06_forty_two"},
"co3_06_danny_01": {"who":"danny","text":"There's two of you under here.","dir":"on his knees, water in his sleeves","vo":true,"beat":"co3.06_forty_two","when":"voice: always; he is outside"},
"co3_06_zoe_01": {"who":"zoe","text":"There's two of you under here.","dir":"on her knees, disbelief","vo":true,"beat":"co3.06_forty_two","when":"voice: always; she is outside"},
"co3_06_danny_02": {"who":"danny","text":"I'm the left one!","dir":"flat on his back, steel over his forehead","vo":true,"beat":"co3.06_forty_two","when":"voice: always; he is inside and really is"},
"co3_06_danny_03": {"who":"danny","text":"I'm the right one!","dir":"flat on his back, steel over his forehead","vo":true,"beat":"co3.06_forty_two","when":"voice: always; he is inside and really is"},
"co3_06_zoe_02": {"who":"zoe","text":"I'm the left one!","dir":"flat on her back, not daring to blink","vo":true,"beat":"co3.06_forty_two","when":"voice: always; she is inside and really is"},
"co3_06_zoe_03": {"who":"zoe","text":"I'm the right one!","dir":"flat on her back, not daring to blink","vo":true,"beat":"co3.06_forty_two","when":"voice: always; she is inside and really is"},
"co3_06_danny_04": {"who":"danny","text":"Left from me or from you?","dir":"desperate, and he hears how stupid it is","vo":true,"beat":"co3.06_forty_two","when":"voice: always; he is outside"},
"co3_06_zoe_04": {"who":"zoe","text":"Left from me or from you?","dir":"desperate, and she hears how stupid it is","vo":true,"beat":"co3.06_forty_two","when":"voice: always; she is outside"},
"co3_06_danny_05": {"who":"danny","text":"Look at him, not at me. I've got your hands.","dir":"steady for the first time tonight","vo":true,"beat":"co3.06_forty_two","when":"he holds the right hand"},
"co3_06_zoe_05": {"who":"zoe","text":"Keep looking at him. I've got you.","dir":"steady, low","vo":true,"beat":"co3.06_forty_two","when":"she holds the right hand"}
}
```

#### `co3.07_ending` · 2.5 min
**Three. Only what hands do decides.** `CoopEnding.Of(state)` is asked by the host every tick from co3.04 on; first match wins, then it is fixed.

| Id **(new)** | Name in the credits | Exact condition |
|---|---|---|
| `end.co_one` | One | the car passes z 58 while the other body is not outside · **or** the one inside holds [Interact] on his held-out hand for 2 s |
| `end.co_two` | Two | both bodies outside (feet in `forecourt`), whoever moved them |
| `end.co_none` | None | in co3.04, chair never lowered: nobody has sat for 180 s, **he** has sat down, and for 20 s neither player has sat down on the chair or touched his shoulder. If they do, he gets up, once. When 300 s are over he sits for good |

They exclude each other (checked by script, 1.7.6). Never part of a condition: caught how often, who took over whom, time, difficulty, voice, dropping out. *One* always needs somebody to hold something down on purpose, 12 s or 2 s, and can be let go of until the last moment. The save before co3.05 stays after every ending, so both can go back the same evening.

**Two.** They lie on the asphalt until somebody gets up; the game waits. In the car, grey light, both windows fogged. They clap once, on three, for the sound. **No second clap.** Two phones, `1 watching you` on each. Zoe closes hers; Danny's falls to 0. They look at each other. "I wish we'd never done this." "You said 'we.'" The car starts. In the mirror the front of the mall; one lit window.
*Filmed by /* `DANNY AND ZOE`.

**One.** *Outside:* the road. In the mirror a lit window, and somebody in it, waving, left hand, right hand, left. Then the upload: "I wish I'd never done this", first take, second take, louder and happier. Title `co4_03_ui_06`: **I SPENT 24 HOURS IN A DEAD MALL (ALONE)**. The count does not go to 0. It says 1. The other phone is still on in there. *Inside:* he is glad. He winds up the shutter alone, all 140, without effort, so that there is light. He shows you to the place beside the doors. He turns your chin a little to the left. You watch the car.
Both sides run at the same time; nobody sits in front of a black screen. *Filmed by /* the name of the one who stayed.
*If the one inside took his hand:* the same, except that the car stands there the whole time with its lights on, and the one outside may honk. After 60 s the steel comes down softly.

**None.** After three minutes he comes across the gravel, asks for permission with a bow, **and sits down in the chair himself.** Hands on his knees. Any player who sits down or touches his shoulder within 20 s makes him get up again; he wipes the seat, and the beat goes on (once). Otherwise somebody winds, or the brake slips by itself after 60 s: he goes down, 50 s. Below he folds the rope, walks to the car, takes the key from the tire, looks at it, puts it back. Then he sits down **on the passenger seat** and fastens his belt. *Click.* There was one place up here. Now there are two. Dawn, two figures on the edge of a roof, feet over the letters. `1 watching you`, both.
*Filmed by /* `THE PASSENGER`.

**With a dropped-out friend** (a figure in their place) the same three, *posed* versions: the count is 0, the friend's seat is taken by the figure, its belt clicks, nobody answers "I wish we'd never done this". No line mocks the missing one.

"I wish I'd never done this" is said once in each, as in every ending of this game, and gets a different answer.

```json
{
"co3_07_zoe_01": {"who":"zoe","text":"I wish we'd never done this.","dir":"to the windshield, empty, honest","vo":true,"beat":"co3.07_ending","when":"Two"},
"co3_07_danny_01": {"who":"danny","text":"You said \"we.\"","dir":"small, the first real smile","vo":true,"beat":"co3.07_ending","when":"Two"},
"co3_07_zoe_02": {"who":"zoe","text":"Don't put that in.","dir":"starting the car","vo":true,"beat":"co3.07_ending","when":"Two"},
"co3_07_danny_02": {"who":"danny","text":"I wish I'd never done this. ...No. Again. I wish I'd NEVER done this!","dir":"first take true, second take for the camera","vo":true,"beat":"co3.07_ending","when":"One, he is outside"},
"co3_07_zoe_03": {"who":"zoe","text":"I wish I'd never done this. ...Too sad. I wish I'd never DONE this!","dir":"first take true, second take for the camera","vo":true,"beat":"co3.07_ending","when":"One, she is outside"},
"co3_07_danny_03": {"who":"danny","text":"I wish I'd never done this.","dir":"feet over the edge, sunrise","vo":true,"beat":"co3.07_ending","when":"None"},
"co3_07_zoe_04": {"who":"zoe","text":"We. Say \"we.\"","dir":"not looking at him","vo":true,"beat":"co3.07_ending","when":"None"},
"co3_07_danny_04": {"who":"danny","text":"...He put his belt on.","dir":"watching the car far below","vo":true,"beat":"co3.07_ending","when":"None"},
"co3_07_ui_01": {"who":"ui","text":"Filmed by\nDANNY AND ZOE","vo":false,"beat":"co3.07_ending","when":"Two"},
"co3_07_ui_02": {"who":"ui","text":"Filmed by\n{left}","vo":false,"beat":"co3.07_ending","when":"One; {left} = name of the one who stayed, capitals"},
"co3_07_ui_03": {"who":"ui","text":"Filmed by\nTHE PASSENGER","vo":false,"beat":"co3.07_ending","when":"None"}
}
```
Reused in *One*: `co4_03_ui_06`, `co4_03_danny_03`, `co4_03_zoe_03`.

#### `co3.08_the_other_tape` · 3.5 min · after every ending
Each player alone, at the evidence player of `ep.01` (exists). Two officers, voices only. The mall's own recordings are erased. What is left is the two phones.
**The tape is not your own.** Each one sees **the friend, at four real moments of this night at which one was not there**, 10 s each, replayed from `Footage`, seen from 2.70 m. Never invented, never cut to hurt: no moment in which the friend failed is chosen before one in which he came. Order of choice, first four that happened:

| # | Moment | Trigger that stored it |
|---|---|---|
| 1 | the friend running toward you while you sat in a bed | caught, friend's distance falling for 5 s |
| 2 | the friend taking him over | To(you) became To(friend) |
| 3 | the friend pressing the light button for you, again and again | co2.01 |
| 4 | the friend waiting: alone, 10 s, moving < 2 m, you > 20 m away | any |
| 5 | the friend winding back | co2.06 |
| 6 | the friend outside, in the free air, turning round to the doors | co3.05 |
| 7 | the friend looking for you in the wrong direction | separation > 30 m |
| 8 | the friend at the drum, seeing what is beside your hands, saying nothing | co2.04 |

Then the officers' lines; then the last clip for both: the street at 21:50 (co1.06), from 2.70 m, moving in a slow circle: both of them, close together, looking at one phone. "That's two." "So who's filming?"
*One, inside:* the same clips, on the phone in the hand in the window, `1 watching you`.
**After it** the two strip halves, saved as a picture on request (`ui_photo_save`). Side by side, the yellow on both edges is one person, an arm around each.
**Then they take off their headsets and tell each other what was on theirs. That is the real last scene, and we do not write it.**

```json
{
"co3_08_detective_01": {"who":"detective","text":"The mall's own cameras are blank. All night. So what we have is your two phones.","dir":"dry, tired, reading","vo":true,"beat":"co3.08_the_other_tape"},
"co3_08_danny_01": {"who":"danny","text":"I was holding the camera.","dir":"small, as if that were a crime","vo":true,"beat":"co3.08_the_other_tape","when":"Danny's screen"},
"co3_08_zoe_01": {"who":"zoe","text":"I was holding the camera.","dir":"defensive, then not","vo":true,"beat":"co3.08_the_other_tape","when":"Zoe's screen"},
"co3_08_detective_02": {"who":"detective","text":"That's two.","dir":"leaning closer","vo":true,"beat":"co3.08_the_other_tape","when":"last clip"},
"co3_08_detective_03": {"who":"detective","text":"So who's filming?","dir":"the other officer, after a pause","vo":true,"beat":"co3.08_the_other_tape","when":"last clip"}
}
```
Reused: `co4_04_ui_01`, `co4_04_detective_01`, `co4_04_detective_02`, `co4_04_danny_01`, `co4_04_zoe_01`, `co4_04_detective_03` (the echo of co1.01: "There's two claps." "...Sounds like one to me.").

---

## 1.6 Hiding, being caught, chases

**Hiding for two.** All rules of `14` 7 hold. In addition:
- Most places take **one**. If the friend is in it: `ui_hide_occupied` "Occupied", and one hears who. **Two** fit in `hide_photo_booth`, `hide_ballpit`, `hide_loft`, `hide_wardrobe_3`, `hide_coats_19`, all rows, all cover. Shared places share one breath (`PairBreath`).
- Whoever is in a good place can work: knock (calls him), or look through the slit (holds him). So somebody in a good place protects somebody in a bad one.
- He learns kinds of places from both of you together. If one always hides behind curtains, curtains get worse for both.
- Nobody can lock a friend out: every hunt area of this night has at least two free places within 15 m of the work once the new ones of wish 5 exist.

**Caught.** He takes you by the shoulders and **puts you into a place** near by, at most 40 m from your friend: bed, chair at a laid table, row, shop window (`PutPlaces`, 14 spots, section 2.3). Hands arranged, lamp on. He hums while he makes you ready: the song is the clock (75 s; it slows down toward the end).

| Who | Can do |
|---|---|
| the caught one | move the eyes. **Look at him:** he stays, pleased, and adjusts a collar. That keeps him busy. **Close the eyes** ([Crouch] hold): he leaves after 4 s, and nobody knows where to. **Knock** ([Interact]): the friend hears where |
| the friend | [Hand], 2 s, within 2.6 m, then 4 s of peace for both. Film him: he holds still for the shot, once, 8 s at most |
| he | returns every 20 s until the song ends |

- **Song over, friend free:** lamp out, 3 s black. You wake up at the last rest place (camp, chapel, booth, bed 14, entrance window) under a blanket, and one leg of work has been put back. **No reload. The friend's night goes on.**
- **Both caught:** lamp out. Last save, both back to back, one blanket. It covers only one of them.
- **Alone** (friend dropped out): last save, no song.
- Figures hold a sleeve only. Friend pulls, 1 s. Alone: pull free yourself, 3 s, noise.

**Three chases, three rules:** co2.07 *take him over in time* · co3.02 *hear where he is, trust a spot of light* · co3.06 *both keep looking*.

---

## 1.7 Dropping out, coming back, and why nobody can lock the other out

### 1.7.1 The timeline of a lost connection

| Time | What happens |
|---|---|
| 0 to 15 s | friend stands still, eyes open. Untouchable. The own count drops by one. Line, honest: `co_partner_lost`. Both machines try again by themselves (exists: `RejoinGrace` 15 s) |
| 15 s | the friend's body becomes the **Stand-in**, on the spot, band on the other wrist. `co_partner_left`. The one who is left plays on, whether host or guest (exists: `GoSolo`) |
| after | it **follows**: whenever you do not look, it is a little nearer; never closer than 2 m, never further than 25 m; always where the next job needs a second pair of hands. It does that half at half pace, whenever nobody looks at it |
| | while you are alone: no leg of work goes back, a catch means last save, no figure hunts within 8 m of the Stand-in |
| end of a stretch | question, once: `co_wait_or_go`. Going on is always possible |
| friend is back | same seat (token): wakes up **inside the figure, wherever it stands now**, at once, not at the next checkpoint. Sees white hands become the own. You hear them breathe in. If he holds the figure at that moment, he puts it down first. If the figure is being looked at, you see it: that is the best thing that can happen |

- **Guest left behind when the host leaves:** the guest's machine has run the same beat, has had `CoopState` once a second, and takes over. When the host comes back, he joins as guest; roles stay.
- **Away from the keyboard:** no input for 60 s and no scene: he looks after them. A blanket round the shoulders, no catch, no hunt; the figure rule of 1.7.2 works for their half. First input: blanket off.
- **In the menu** the mall does not wait (`co_paused`, exists). 60 s of menu count as away.
- **A different night resumed later:** `coop.sav` lies on both machines; either can host it. The missing friend may be a new person: the seat token is asked only while a run is live.

### 1.7.2 A friend who will not
Each job has a **patience**: seconds in which one player holds his half and the other's half stays empty. At 90 s the Stand-in comes and does it at half pace (the friend is right there; the figure stands beside him with *his* face). The next time in this night with the same player 50 s, then 20 s. Every real step of help gives 10 s back. The friend can take over from it at any time.

### 1.7.3 Rules that make a lock-out impossible

| # | Rule |
|---|---|
| L1 | Every job works alone (last column of 1.4) |
| L2 | Patience: 90, 50, 20 s, then the figure |
| L3 | Pulling against each other moves things toward the goal, at 40% pace |
| L4 | Key things (crank, pin, straps, drum) belong to nobody. Held by somebody > 25 m from their place for 90 s without getting nearer: back on the hook. **After that only the other player can take it**, or the figure |
| L5 | Work goes back at most one leg at a time, twice in the night, only when nobody is at it; never by a player's hand |
| L6 | One player's catch never reloads the other |
| L7 | No player can shut, bar or fold anything behind him: grilles, hatches and ladders stay as they are once open |
| L8 | Bodies do not block: after .5 s of contact they pass through |
| L9 | A beat ends when *its work* is done or its time is up; nobody has to stand anywhere together. The late one gets the goal of the next beat and a door that he holds open |
| L10 | Skipping, menu, voting and difficulty need no agreement that could be refused for ever: a scene lasts 75 s at most |
| L11 | On the roof 60 / 180 / 300 s (co3.04). At the doors five minutes in all without a turn, a blow, a stroke or a slide: **the patrol car.** The dispatcher promised it. Blue light, a spotlight, bolt cutters; two officers of c4.07 fetch out whoever is inside. Ending *Two*; Danny or Zoe says nothing in the car |

### 1.7.4 What a hostile friend can still do
Slow you down, make noise, send him to you, refuse everything, drive away. Driving away ends the night as *One* for both; that is the point of the car, and the save before it stays. He can never cost you the save, a finished stretch, or an ending of your own.

### 1.7.5 Texts

```json
{
"co_partner_lost": {"who":"ui","text":"Lost the connection to {partner}. Trying to get it back.","vo":false,"beat":"sys"},
"co_partner_away": {"who":"ui","text":"{partner} hasn't touched anything for a minute.","vo":false,"beat":"sys"},
"co_wait_or_go": {"who":"ui","text":"{partner} isn't connected. The code still works.","vo":false,"beat":"sys"},
"ui_hide_occupied": {"who":"ui","text":"Occupied","vo":false},
"ui_photo_save": {"who":"ui","text":"Save my half as a picture","vo":false},
"co_wait": {"who":"ui","text":"Wait for {partner}","vo":false,"beat":"sys"},
"co_go_on": {"who":"ui","text":"Go on","vo":false,"beat":"sys"},
"ui_coop_voice": {"who":"ui","text":"Are you two talking right now?","vo":false},
"ui_coop_voice_help": {"who":"ui","text":"If you're on a call, Danny and Zoe keep quiet and leave the talking to you.","vo":false}
}
```
Changed text, same id: `co_partner_left` from "{partner} is posing." to **"{partner} is not connected. A mannequin does their part."** The old joke hides a true technical fact, and this night must not lie about the connection. `ui_mode_coop_help` becomes **"A different night, for two. Best after the first one."** `co_you_pending` / `co_partner_pending` are only used while loading.

### 1.7.6 The proof
`coop_proof.py` (scratchpad, 150 lines; port it as an edit-mode test, section 2.4) plays one player who wants to finish against a partner who may do **anything** the rules allow, every 10 s: help, idle, pull the wrong way, carry the key thing away, get caught, leave, come back; he undoes whenever allowed. It then asks for the longest possible time.

| Model | States | Result |
|---|---|---|
| any job of 2, 3, 4, 6 steps | 4,592 / 10,002 / 17,499 / 37,524 | always finished. Worst case 5:50 / 7:50 / 9:50 / 13:50 min |
| the same, player just caught | up to 117,570 | always finished, at most 1:20 min later |
| **the same without L4's second sentence** | 7,015 | **a real lock-out:** the partner takes the crank, he puts it back, the partner takes it again, for ever. The first version of this plan had that hole; the script found it |
| the end, four different wishes of the player | 192 to 516 | always one of the three endings, 18.5 min at the very worst |
| the end, both free | 3,459 | 0 states without a way to an ending; all three can be reached; never two at once |
| pair gaze, all sequences of six looks | 30,948 steps | both look: he always stands. One stops: he always goes to the other |

The model is coarse (10 s ticks, no geometry). It proves the rules, not their implementation.

---

## 1.8 What only one of them knows

| Beat | One knows | The other knows | What they will say |
|---|---|---|---|
| co1.05 | what walks behind the seeker | nothing | "Who was with you?" "When?" |
| co1.06 | what the number says | what it says on the other phone | "Are you looking at me?" |
| co1.07 | whose hand is in room 9 | that the friend flinched | "Why are you shaking?" |
| co2.01 | that his button works | that it goes dark now | "Press it again" |
| co2.02 | which hand he holds | the same | "I'm holding your hand." |
| co2.04 | what is behind you | what is behind me | "Keep walking." |
| co2.05 | who stands on the glass | that he is being watched | "Don't turn around." |
| co2.06 | who sits in the cab | how heavy it is | "Heavier than it was." |
| co3.02 | who lies in room 2 | how it sounds down there | "Why did you stop talking?" |
| co3.04 | who winds with him | who looks over the edge | "Are you looking at me?" |
| co3.05 | that the car starts | how dark it is | "What are you doing at the car?" |
| co3.06 | which hand is his | which one he took | "Left from me or from you?" |
| co3.08 | what the friend did | what I did | the rest of the evening |

**For streamers:** two halves of one night. Whoever watches only one channel has seen half and cannot know it.
**Second time:** change seats. Half of the moments exist on one side only. The echo of the clap, the twentieth lamp, "TWO TO LIFT", the yellow on the strip: he was in every job, and he was never against you.

---

# 2. The code, file by file

Paths under `game/Assets/OneWatching/`. "Lines" are today's lines. **There is no co-op chapter in the code today:** the mode plays the solo story with a partner in it, `Beats.CoopStart` points to a beat that does not exist. So almost nothing of the *acts* has to be torn out of code; it is lines, constants and three rules that go. The transport, seats, gates and smoothing are good and stay.

## 2.1 The old "Collab" (02, section 8), act by act

| Old beat | Verdict | Where it lives now |
|---|---|---|
| `co1.01_who_goes_first` | **changed** | quarrel, bands, clap: co1.01 in the car |
| `co1.02_best_of_three` | **stays**, moved | co1.04; new first game: be a mannequin |
| `co1.03_one_booth` | **split** | booth picture co1.04, shared breath co2.08 |
| `co2.01_bait_and_switch` | **changed** | the rule itself: co1.06, co2.05, co2.07. No fuse cart |
| `co2.02_two_versions` | **goes** | the game would lie to one of them. What is left of it, honest: the chalk lid co2.03 |
| `co2.03` repair and watch | **changed** | co2.04, each sees what is behind the other |
| `co3.01_control_room` | **goes** | solo has it (c4.05); the view from above moves to co3.02 |
| `co3.02` starter on three | **goes** as a job | "On three, or after three?" stays, co3.02 |
| `co3.03_double_pose` | **changed** | *neither may look away* co3.06 |
| `co3.04_clap_for_her` | **goes** | gives away tape 6 |
| `co4.01_tandem` | **goes** | scooter stays a solo toy; two of its lines become barks in co2.07 |
| `co4.02` two private messages | **goes** | they were false. The other tape (co3.08) does it with true pictures |
| `co4.03_wait_or_run` | **changed** | no menu: a car with a key (co3.05) |
| `co4.04` one person on this footage | **stays**, larger | co3.08 |

## 2.2 Existing files

| File (lines) | Verdict | Exactly what |
|---|---|---|
| `Net/CoopService.cs` (265) | stays, small change | `RejoinGrace` 15 s, `GoSolo`, seat token stay. **Late return** no longer waits for the next checkpoint: a returning seat enters the Stand-in at once (`Pending` only while the scene loads). `Protocol` 3 → **4** |
| `Net/CoopService.World.cs` (371) | changes | `race` (AttentionRace) → `PairGaze`; `CoopState` sent once a second and on change; Peeky's target and "face within 60°" for the number; `PeekyWantsPartner`, `MayGrabPartner`, `PartnerInGaze` read `PairGaze` |
| `Net/CoopService.Rules.cs` (261) | changes | visions (`VisionPlan`, `EndVision`, `Msg.Vision` handling) **out**; rescue → `Tuck`; `GoSolo` starts `StandIn` instead of a pose; `Clues`, `Figures`, `IsOddFigure`, `Secret` stay in the interface, unused by the new night, delete after stretch 3 is built |
| `Net/Logic/CoopRules.cs` (127) | changes | `RescueRules` **out** (→ `TuckRules`); `VisionKind`, `VisionPlan` **out**; `StoryFollow` stays, `Grace` 6 s; its "≥ 2 beats behind" jump puts the late one next to the friend; `MeetBook` stays for the booth only; `SecretVault`, `Trust.Clues/Figures` see above, `Trust.Rng/Seed` stay |
| `Net/Logic/GazeSync.cs` (92) | changes | `GazeLedger`, `HeldStep` stay untouched (they are right for the figures); `AttentionRace` **out** |
| `Net/Logic/AvatarFrame.cs` (31) | changes | the five free bits: `Hand = 2048, Squeeze = 4096, Haul = 8192, Lying = 16384, EyesShut = 32768`. Frame stays 45 bytes |
| `Net/Logic/Guard.cs` (91) | changes | `RemoteGuard`: carrying cap 2.0 m/s; allowed jumps: chair, being put to bed, waking up (host announces them). `MinY −30`, `MaxY 40` fit the roof |
| `Net/Logic/Wire.cs` (71) | changes | `Msg`: `Vision` retired (number stays reserved), new `State`, `Job`, `Tuck`, `Put` |
| `Net/Logic/Smoothing.cs`, `RoomCode.cs`, `LanSearch.cs`, `SessionProvider.cs` | **stay** | LAN, direct address, no service |
| `Net/Ugs/RelayProvider.cs` (52) | stays off | needs an online service; the define is never set in a release build |
| `Net/PartnerAvatar.cs` (84) | grows | kinds "danny", "zoe" stay; new clips (5.2); `RescuePoint` → `HandPoint` (any place where a friend's hand can be taken); poses "window", "wave" stay |
| `Core/Coop.cs` (77) | changes | in: `int WatchingMe`, `bool WristLeft(CoopRole)`, `ITuck`, `PairJob Job(string id)`, `CoopState State`, `Standing`(the Stand-in's transform or null). Out: `RescueSecondsLeft`, `CatchPartner` → `Tuck(who, placeId)` |
| `Core/Rules.cs` (142) | changes | `CoopStart = "co1.01_in_the_car"`; the eight old co ids in `Checkpoints` → the 12 new ones (1.3, column Save); `Endings.All` + three `end.co_*` (numbers 9 to 11, no plinth in the solo menu). *Lost* keeps every second checkpoint of a stretch as today, and always co3.05 |
| `Core/SaveData.cs`, `Core/GameState.cs` | small | `CoopState` in `coop.sav`; the guest writes it too |
| `Characters/Logic/PeekyBrain.cs` (157) | small | new orders `Between(headA, headB)`, `Carry`, `Wind`, `Tuck`; hunts unchanged |
| `Characters/Runtime/PeekyActor.cs` (308) | changes | lines 94 to 107 and 145 to 147: target from `PairGaze`; catch → `Tuck`; no "thirty seconds" |
| `Characters/Runtime/MannequinActor.cs` (92) | small | budget of moving figures (1.2.10); sleeve instead of grab in co-op; `StandIn` is its own actor |
| `Characters/Runtime/EnemyService.cs` line 91, `World/WorldService.cs` line 109 | stay | |
| `Player/PlayerController.Actions.cs` line 233 | changes | catch in co-op → `Tuck` |
| `Player/BreathFog.cs` | stays | proof of being real |
| `UI/Service/UIService.Play.cs` (236) | changes | number `co_sys_ui_07`; eyelids; caught prompt texts `co_caught_me`, `co_rescue_*` reworded (2.5) |
| `UI/Views/MenuViews.cs` `LobbyPage` | changes | question `ui_coop_voice`; code hidden (4.3); help line of the mode |
| `Minigames/PartnerCard.cs` (40) | goes | belonged to split clues |
| `Story/Engine/Footage.cs` (35) | grows | second recorder for the friend's body (already on the wire), tags of 1.5 co3.08, 4 × 10 s kept, 3.6 KB in all |
| `Story/Engine/StoryRunner.cs`, `Beat.cs` | stay | co-op is three more `Chapter` classes |
| `Core/AutoplayBot.cs`, `BotLogic.cs` | grow | two bots (`-coophost`, `-coopjoin`) play each half; `-coopfault drop|idle|refuse|caught:<beat>` for tests |
| `StreamingAssets/lines/coop.json` | changes | 2.5 |
| `StreamingAssets/lines/ui_split.json` | entries of old co beats out | |
| `Tests/EditMode/Net/NetLogicTests.cs` | changes | tests of `AttentionRace`, `RescueRules`, `VisionPlan` replaced (lines 96, 124, 125, 137, 138) |

## 2.3 New files

| File | Lines, est. | What it must do |
|---|---|---|
| `Net/Logic/PairGaze.cs` | 90 | 1.2.1, pure, `Tick(dt, centredA, centredB, stillA, stillB) → State, Target` |
| `Net/Logic/Watchers.cs` | 40 | the number, 1.2.3, computed on each machine from data it has |
| `Net/Logic/PairJob.cs` | 120 | steps, halves, best mark, patience, figure's half, key things (L1 to L5) |
| `Net/Logic/PairCarry.cs` | 140 | 1.2.7; host owns; own player predicted, friend interpolated |
| `Net/Logic/PairBreath.cs` | 40 | one breath, two people |
| `Net/Logic/TuckRules.cs` | 80 | song, eyes, both caught, where to wake up |
| `Net/Logic/CoopState.cs` | 90 | everything `Setup` needs (1.3); versioned; ≤ 400 bytes |
| `Net/Logic/CoopEnding.cs` | 40 | the three conditions |
| `Characters/Runtime/StandIn.cs` | 180 | clothes, wig, mirrored band; follows, works, arms, head over the edge |
| `World/Coop/HandHoist.cs` | 110 | wheel, brake, cab, rider, three outcomes |
| `World/Coop/SignWinch.cs` | 120 | drum on axle, chair on a line, second crank, timers |
| `World/Coop/FrontDoors.cs` | 130 | shutter dial from inside, chain, jack, gap, two pairs of arms. Shared with the solo ending *Morning* |
| `World/Coop/LotCar.cs` | 110 | trunk, headlights, horn, 12 s drive on a rail, view from inside |
| `World/Coop/PutPlaces.cs` | 50 | 14 spots: Home beds 5, 6, 9, 12; Home table; sofa; two café chairs; Bellamy's window left, right; cinema row; booth bench; chapel pew is **not** one; entrance window; first-aid bed |
| `World/Coop/LightKeeper.cs` | 40 | crosswise buttons, lights that lead |
| `Story/Coop/CoopNight1.cs`, `2`, `3` | 260 + 300 + 320 | the 24 beats, `Order` 101 to 103, ids `co1.`, `co2.`, `co3.` |
| `Story/Coop/CoopScenes.cs` | 180 | car, lights out, three endings, the other tape |
| **Sum** | **about 2,440** | against 1,740 lines in `Net/` today |

## 2.4 Tests that must exist

1. `PairGaze`: all sequences of six looks (1.7.6); *both look → no grab* as a property.
2. `coop_proof.py` ported: longest time finite for every job of 1.4 with its real step count, with and without L4 as a guard for the guard.
3. `CoopEnding`: every reachable final state has exactly one ending.
4. `Watchers`: truth table 0, 1, 2, filming; Stand-in counts 0.
5. Two bots play the whole night at `-speed 8`, ten seeds; then again with a drop, an idle and a refusal in **every** beat (72 runs); each must reach an ending.
6. Loading each of the 12 saves on both machines gives the same `CoopState` hash.
7. The two-machine drum at 0, 60 and 150 ms artificial delay: ends never more than .25 m apart from each other's picture.
8. Line check: no line of `coop.json` uses a word of the solo secrets (list: *Sam, Nell, 1996, tape, contest, sister, unique, page views, chairs above*).

## 2.5 Lines

All 92 entries of today's `coop.json`:
- **Reused, 41, same id,** only `beat` changes: `co1_01_*` all but `chat_03` (10) · `co1_02_*` (5) · `co1_03_*` (6) · `co2_01_danny_01/zoe_01` · `co2_03_danny_01/zoe_01` · `co3_02_danny_01/zoe_01` · `co3_03_danny_01/zoe_01` · `co4_01_danny_01/zoe_01` (barks in co2.07) · `co4_03_danny_01/danny_03/zoe_03/ui_06` · `co4_04_*` (6). **Unchanged, 4:** `co_sys_ui_03` to `06`.
- **Retired, 47** (keep the audio, take them out of the file): `co1_01_chat_03`, `co2_01_ui_01` and hint, all `co2_02_ui_01/_hint/zoe_01/danny_01`, `co2_03_ui_01` and hint, `co3_01_*` 01 to 03 of the control room, `co3_01_chat_01`, `co3_02_ui_01` and hint, `co3_03_ui_01`, all `co3_04_*_01/02` and `ui_01` to `03`, `co4_01_ui_01/zoe_02/danny_02`, `co4_02_*`, `co4_03_ui_01` to `05` and hint, `co4_03_zoe_01`, `co4_03_zoe_02`, `co4_03_danny_02`, `co_sys_ui_01`, `co_sys_ui_02`.
- **Reworded, same id, not recorded:** `co_caught_me` "He's putting you to bed. {partner} can take your hand.", `co_freed_me` "{partner} got you out.", `co_rescue_prompt` "Take {partner}'s hand", `co_rescue_goal` "{partner} is being put to bed", `co_partner_left` (1.7.5).
- `co1_03_ui_01` "Share the booth" stays, as the goal of the booth picture in co1.04.

---

# 3. Speedrun

The owner's note: alone, as fast as possible, a clock on the screen, no cutscenes. That stays the whole idea.

## 3.1 Start, end, clock

- **Start:** the first frame with control in `c1.01`, take three, Atrium. Chapter 0 is cut: it is a scene, a room and a bag. Today's code starts at `c0.01` and cuts `c0.02`, `c0.03`; change `Beats.StoryStart` for this mode to a new `Beats.SpeedStart = "c1.01_intro_takes"` with full `Assume` of chapter 0.
- **End:** the moment an ending is **decided** by the hand, not when its scene begins:

| Ending | The clock stops at |
|---|---|
| Number 8 | second 30 on the plinth |
| Take His Hand | the hand is held |
| Viral, Morning, Red Light | turn 140 of the front crank |

- After that the result card. The ending can be watched from the card ("Watch the ending"); nothing after the clock is a scene one has to sit through.
- **Two clocks.** *Game time* decides: stands still in menus, pause, loading and on the death screen (as coded). *Real time* runs through and stands small on the result card, so that a pause cannot hide anything in a video. The pause screen covers the picture (no planning on a frozen frame).
- **Dying** costs the way back from the checkpoint and nothing else. All checkpoints are kept, on *Lost* too (as coded). Enemy ease is off (as coded).
- **Practice, not counted:** started at a chapter, game speed changed, bot, streamer feed or votes on (they are switched off by themselves when a counted run starts), development build.

## 3.2 Categories

| Id | Name on the page | Rule |
|---|---|---|
| `out` | **Out** | any ending. The one that everybody runs |
| `red_light`, `morning`, `viral`, `number_eight`, `his_hand` | by ending | filled in by itself: every finished run also counts for the ending it reached. No extra choice before the start |
| `everything` | Everything | seven tapes, ten night clips, both albums opened, then any ending |
| `chapter` | Practice | one chapter, own best time and own splits |

Each × three difficulties × two tables: **The Night** (fixed seed) and **Any Night** (random seed). Meta key: `sr2_<category>_<difficulty>_<night|any>_{best,gold,time,seed,build}`. The `2` because the building has changed: old times (`sr_*`) are kept, not shown, not compared.

**Morning needs seven answers, Viral six clips, His Hand the doll and three returns.** So the endings are honest categories: other ways, other risks, other times. Answers take 2 to 3 s each and can be given while walking.

## 3.3 Which scenes shrink, and how the story still holds together

**Principle:** a beat is never jumped over. It is *entered, shortened, ended*. `Beat.Setup` and `Beat.End` always run, so every fact later beats rely on exists. What a cut scene told is either in the picture anyway, or lies on the phone, or is not needed to know what to do. Every wait of the solo night that exists for the nerves becomes a wait that exists for the hands.

Rules for the runner (`StoryContext.Speed`, new): scenes 0 s · holding scenes ×.25, at least 1.5 s · fixed looks off · voicemail, calls, messages play while you move and count when their time is over · tapes 10 s (as coded) · figures, Peeky, cranks, repairs, noise, light: **unchanged**. Nothing dangerous is made faster or slower than in the story.

| Beat | | What is left | What later beats get | Clean, s |
|---|---|---|---|---|
| c0.01 | cut | Chapter 0 is cut | the studio is seen again in c3; no counter needs it (`night_refusals` can still reach 6) |  |
| c0.02 | cut | cut | the bag is packed: standard contents, power bank charged |  |
| c0.03 | cut | cut | his mother's note is in the bag and can be read |  |
| c1.01 | start | **The run starts here**, take three, first frame with control | camera in hand, mall open, crowd as usual | 5 |
| c1.02 | short | hug 3 s, no talk | cap can be picked up: return counts | 14 |
| c1.21 | short | one round, count to 10 | hiding taught by doing | 28 |
| c1.03 to 06 | short | two of the four dares, free choice, each at most 25 s | `PickNext` offers all four at once | 80 |
| c1.07 | short | the call plays while you walk; "stayed to the end" = connected for its 25 s | answer counts | 22 |
| c1.08 | short | Gary's round 30 s | lights off, doors shut | 37 |
| c1.09 | short | touch a camp | camp stored | 12 |
| c1.10 | short | one lap | scooter known | 55 |
| c1.11 | short | hold the film spot 3 s | clip counts | 29 |
| c1.12 | short | lights go out behind you while you walk | battery 84% | 17 |
| c2.01 | short | text and answer prompt while walking | answer counts | 17 |
| c2.21 | short | bed seen or not, front doors touched | steel at 0 | 38 |
| c2.02 | whole | door tried once | note on the phone | 37 |
| c2.03 | short | voicemail 1 plays while you walk | counts at its end | 7 |
| c2.04 | whole | as in the story | grille by crank, doll or not | 85 |
| c2.05 | whole | as in the story: three wires, one turn of the head | circuit A | 66 |
| c2.06 | whole | as in the story | his rule | 34 |
| c2.22 | short | lamp cycle 12 s instead of 40 | hiding place learned | 40 |
| c2.07 | whole | as in the story: eight cabinets, any order | circuit B, phone | 119 |
| c2.23 | short | no hold; the view is where the way goes | music fragment | 16 |
| c2.08 | whole | as in the story | two rules at once | 25 |
| c2.09 | short | reel runs 25 s, not four minutes; no seat | circuit C | 48 |
| c2.10 | whole | as in the story, music 15 s | battery sinks | 66 |
| c3.01 | whole | as in the story | light is gaze | 38 |
| c3.02 | short | count optional | way open from the start (`14`) | 47 |
| c3.03 | short | tape 10 s (as coded) | refusal by not clapping counts | 29 |
| c3.21 | whole | as in the story | fuel can, crates | 78 |
| c3.04 | short | tape 10 s | refusal prompt counts | 38 |
| c3.05 | short | walk through; candle optional | return counts | 20 |
| c3.06 | whole | as in the story | both hands full | 21 |
| c3.07 | whole | as in the story, holding time 6 s | engine runs | 110 |
| c3.08 | short | no pause | No. 3 can be stood up: return counts | 9 |
| c3.09 | short | stand still 20 s instead of 90 | chin, applause | 55 |
| c3.10 | short | tape 10 s, last prompt waits 4 s instead of 12 for "refused" | refusal counts | 35 |
| c3.11 | short | lift 10 s | voicemail 3 may play on | 27 |
| c4.01 | whole | hold UP once | somebody holds DOWN | 55 |
| c4.02 | whole | two feeds instead of eight | screen of security | 60 |
| c4.03 | whole | as in the story | toys clap | 38 |
| c4.04 | short | door ajar, walk in | console | 37 |
| c4.05 | whole | as in the story: fuse, feeds | his button is gone | 51 |
| c4.06 | whole | as in the story | way by heart | 65 |
| c4.21 | whole | as in the story | a stuck closet, seven in the beds | 91 |
| c4.07 | short | officers 20 s | refusal: call or step | 46 |
| c4.08 | short | false credits 2 s, any key ends them | motor dismantled | 28 |
| c4.22 | short | walk past | plates | 34 |
| c4.23 | whole | as in the story; numbers readable, not needed | way through his home | 104 |
| c4.24 | whole | as in the story: fuse from the car | lift with second door | 98 |
| c4.25 | short | lift 10 s, ladder whole | above | 96 |
| c4.09 | cut | cut | dinner is in the bag; its answer prompt comes on the ladder | 8 |
| c4.10 | short | the text writes itself in 4 s | `night_text` by the counters | 24 |
| c5.21 | short | starts while you walk | steel at 0 | 48 |
| c5.01 | whole | as in the story: 42 turns | crank breaks at 42 | 88 |
| c5.02 | whole | as in the story | the lap | 67 |
| c5.03 | short | fall 1.5 s | chapel | 36 |
| c5.04 | short | no hold | breath full | 9 |
| c5.05 | short | plinth offered as in `09`, 30 s still 30 s | Number 8 | 46 |
| c5.06 | whole | as in the story | his hand | 4 |
| c5.07 | whole | as in the story: 98 turns | **the run ends at turn 140**, or with the ending decided before | 130 |

**Sum: 44.5 minutes** for a clean run by estimate: Chapter 1 5.0, 2 10.0, 3 8.4, 4 13.9, 5 7.1. (Ways measured on the building with 7 s running, 9 s recovering = 3.5 m/s on average; work times estimated.) A first try will take 80 to 110. *whole* 23, *short* 33, *cut* 4, *start* 1; c1.03 to c1.06 count as one row.

New pars for `SpeedrunClock`, minutes (rank S at most, A at most, B at most, else C). They replace the array `{.9, 21.7, 31.6, 33.8, 32.5, 13.7}` and its factors:

| Chapter | 1 | 2 | 3 | 4 | 5 |
|---|---|---|---|---|---|
| S | 6.0 | 12.0 | 10.1 | 16.7 | 8.6 |
| A | 8.0 | 15.9 | 13.5 | 22.3 | 11.4 |
| B | 11.5 | 22.9 | 19.4 | 32.0 | 16.4 |

They are to be set again after the first twenty real runs. `Cuts` becomes `{"c0.", "c4.09", "ep."}` (`c4.09` only as a scene: its answer prompt moves to the ladder of c4.25).

## 3.4 Fair chance

| # | Rule |
|---|---|
| F1 | **Neutral night.** Habits, versions and strain are off (`10`, 1.2). Same scares for all |
| F2 | **The Night** uses seed 140. The seed decides everything that is drawn, for example which figure moves first and what his first errand is. Shown on the card |
| F3 | **Any Night** draws a new seed at each start and shows it. A seed typed in by hand is practice |
| F4 | One stream per topic: `Rng.For(seed, beat, topic, n)`. What the player does in one room never shifts the dice of another. No draw from frame time, from the clock, or from the order of loading |
| F5 | Enemies think in fixed steps of 20 ms, not per frame. A fast computer is no advantage |
| F6 | No two places of the same thing differ by more than 15 s of way. If they would, the seed may not choose there (check by script over 1,000 seeds) |
| F7 | He never stands on the only way at the start of a beat, whatever the seed (rule `FairSpawn`, exists) |
| F8 | Every shortcut that hands find in the building is allowed. No beat asks for an order except its own (`14`: 1,552 states, no dead end). Falling out of the world puts back and refunds (as coded) |

## 3.5 Splits, ghosts, the screen

- **On screen:** time, small, upper right, tabular figures; at each chapter end the difference to the own best for 3 s, and the rank. Setting `speedrun_timer` (exists) hides it; new `speedrun_splits`: *Chapters* (default) / *Every beat*.
- **Kept:** time at every beat, best and gold segments (as coded). Result card: chapters, gold marks, ending, seed, deaths, both times, build number.
- **No ghost figure.** A pale second person running through the mall would destroy the one thing this game must keep true: a human shape is never decoration. Instead a **ghost of numbers**: at every beat border the difference. If a picture is wanted later: a dot on the phone map, position twice a second of the own best run (100 KB), local, off by default.
- **No online table.** No service, no account, no upload. The card can be saved as a picture. We say on the page that a card proves nothing; a video does.

## 3.6 What to change

| File | What |
|---|---|
| `Modes/Logic/Speedrun.cs` | pars and ranks, `Cuts`, two clocks, category key; `Counts` also false when streamer feed or votes are on |
| `Modes/ModesService.cs` | start at `SpeedStart`; stop at *decided* (`Ev.EndingDecided`, new, raised by the runner before the ending's scene); `Endings.Index(id) <= 2` as "practice" is out of date: the endings *Dinner* and *Closet* no longer exist in `09` |
| `UI/Service/UIService.Menu.cs` line 54 | **bug today:** reads `best_speedrun`, while `ModesService` writes `sr_time_<difficulty>`. The best time on the modes page can never appear. Read the new key |
| `Story/Engine/StoryContext.*.cs` | `Speed` rules above; `Hold`, `Say`, `Call` ask it |
| `Core/Rng.cs` (new, 40 lines) | F4 |
| `UI/Views/MenuViews.cs` | page: category table, two nights, result card |
| Tests | one seed twice with the bot = same time to the frame of a fixed step; F6 over 1,000 seeds; every row of the table leaves the same flags as the story beat (`Assume` = `End`) |

```json
{
"sr_night_fixed": {"who":"ui","text":"The Night","vo":false},
"sr_night_fixed_help": {"who":"ui","text":"The same night for everyone.","vo":false},
"sr_night_any": {"who":"ui","text":"Any Night","vo":false},
"sr_night_any_help": {"who":"ui","text":"A different night every time. The number is on your card.","vo":false},
"sr_cat_out": {"who":"ui","text":"Out","vo":false},
"sr_cat_everything": {"who":"ui","text":"Everything","vo":false},
"sr_card_real": {"who":"ui","text":"Real time {time}","vo":false},
"sr_card_seed": {"who":"ui","text":"Night {seed}","vo":false},
"sr_card_watch": {"who":"ui","text":"Watch the ending","vo":false},
"sr_card_proof": {"who":"ui","text":"This card proves nothing. A video does.","vo":false}
}
```
Changed text, same id: `ui_mode_speedrun_help` becomes "Alone. No scenes. The clock starts when you can move."

**Two players against the clock:** later, if ever. The three stretches run on one shared clock and scenes are short, so it would cost little. Not in the first release.

---

# 4. Streamer mode

## 4.1 What it is for, in the light of the player model

The game already plays with being watched. So real viewers get exactly the power that viewers have in the story: **they can look.** And as `10-player-mind.md` says, the night learns from the *player*. Viewers never teach it anything.

| Viewers can | How | Limit |
|---|---|---|
| **look at him** | while he is on the stream, whoever writes `look` or his name feeds his attention | people count, not messages; measured against the size of the chat; stops at .8, so chat alone never brings him (as coded). Setting 0 to 100%, default 50% |
| **vote** on harmless things | numbers 1 to 3, 20 s | only at the eight places of 4.2, only when votes are switched on |
| read their own lines in the picture | sampled, filtered, at most 4 a second | own narrow column at the edge, never in Danny's phone (see below) |

| Viewers can never |
|---|
| choose an ending, a scare, a hiding place, light, items or a way |
| count as a habit, change a lean, see a lean (`10`, rule 10) |
| write a word that a figure, a phone, a sign or a voice in the story then shows or says |
| change `1 watching`. The real viewer number never appears in the game. That number belongs to the story |
| reach him in a speedrun that counts |

**Two chats must not mix.** Today `ModesService.TickChat` sends real messages into the same `G.UI.Chat` as the story chat. In the first chapter that is fun; after c2.01, when Danny's stream has *one* viewer, it would break the strongest idea of the game. Change: `UI.Chat(name, text, colour, lane)`, lane `Stream`: a column of four lines at the left edge, 60% opacity, own setting *Show chat in the game* (default **off**: most streamers have their own overlay). Feeding and votes work without it.

## 4.2 Votes

Only at rest (tension 3 or lower), one question, 20 s, default answer when nobody votes, and Danny never waits for it.

| Beat | Question | Options |
|---|---|---|
| c1.03 to c1.06 | Which dare first? | two of the four on offer |
| c1.09 | Where do I sleep? | sofa / ball pit / front row (the player may ignore it) |
| c1.10 | What's on the speakers? | three jingles |
| c2.07 | Initials on the high score? | `DAN` / `MOM` / `AAA` |
| c3.11 | Elevator music? | yes / no / louder |
| co1.03 | Where do we camp? | sofa / ball pit / front row |
| co1.04 | First game? | mannequins / air hockey |
| co1.04 | Face for photo four? | three |

`VoteTally.Allowed` turns from a list of forbidden beats into **a list of allowed ones** (this table). Today it forbids only c3.05, c3.10, c4.09, c4.10: c4.22 (`14`, a rest) and all co-op beats were missing. An allow list cannot forget a scene.
In co-op each player's chat votes only on the own screen; if they differ, the pair has something to argue about.

## 4.3 Private data

**Nothing personal in the picture, nothing leaves the computer.** `Cfg.StreamSafe` (new), default **on for everybody**, not only for streamers, because nobody switches it on before the accident:

| What | Today | Rule |
|---|---|---|
| **Room code and address** | big on the lobby page, "big enough to be read out loud"; the code *is* the address and port | `•••• ••••`, with *Copy* and *Show for 10 seconds*. The raw address line only on *Show*. Entering a code shows dots as well |
| games found on the network | list with addresses | "A game nearby", and the host's role. No address, no computer name |
| error texts | ids without address | stays so: test that no text shown contains an address |
| computer, user, folder names, system language, clock, battery, disk | never shown (`10`, rule 10) | stays; test over all shown strings against user name, host name, home path |
| friend's name | only the roles Danny and Zoe | no free text for names anywhere in the game |
| own channel name | stored in `meta.sav`, shown in the menu | stays; shown masked until opened; *Forget channel* deletes it |
| viewers' names | shown by default (`StreamNames` = 1) | default **0**. On: filtered, only in the stream column, never kept, never in the story, never spoken |
| chat text | memory only | stays. Filter default on and cannot be off while names are on |
| login, password, token, key | never asked; anonymous reading, cannot write | stays. No other platform: they would need a key |
| what the platform sees | a reader's connection to the public chat | said once, on the page (`ui_stream_note_4`) |
| pictures the game saves | strip, card, thumbnail | only inside the game's own folder, no metadata; the folder path is shown only on *Show* |
| habits, night data | seven number pairs in the save | stays. *Wipe My Memory* deletes |

**Safe default in one line:** streamer mode is off; when it is switched on, chat can look (50%), votes are off, names are off, chat is not shown, filter is on, codes are hidden.

## 4.4 For the stream itself
- **Delay:** `StreamDelay` shifts looks and votes to what viewers really saw (as coded).
- **Quiet beats** in which chat neither feeds nor appears: c0.01, c1.07, c2.03, c3.05, c3.10, c4.07 to c4.10, c4.22, c5.04 on; co1.08, co2.08 from the coin on, co3.03, co3.04, co3.07, co3.08.
- **Death line** "Killed by {count} people watching." stays; a number, never a name. Not in co-op: there somebody is always caught because of a friend.
- **Co-op:** both chats may feed. Guest at most one bite a second (as coded); **both together stay under the same .8.** What chat adds counts as dwell of *its own* player only: a chat can make him come to its streamer faster, never to the friend.
- **Music:** everything heard in the game is made for the game. If that ever changes, a switch comes with it.
- **A moment that explains itself in one still picture** exists in every stretch (two hands, the drum with four hands, the knees in the hoist, two pairs of arms). None can be told without telling what the friend did.

## 4.5 What to change

| File | What |
|---|---|
| `Core/Cfg.cs` | `StreamNames` default 0; new `StreamShow` 0, `StreamSafe` 1 |
| `Modes/Logic/ChatFeed.cs` | `VoteTally.Allowed` = allow list; `Quiet(beat)` |
| `Modes/ModesService.cs` | lane; quiet beats; co-op ceiling; off in counted runs |
| `UI/Views/MenuViews.cs`, `UI/Service/UIService.Menu.cs` | hidden code; found games without address; stream page with four switches and the notes |
| `UI/Views/HudView.cs` | stream column |
| `Characters/Logic/Attention.cs` | chat adds to the dwell of one player in co-op |
| Tests | allow list has no beat above tension 3; no shown string holds an address, the user or host name; names off by default; ceiling with two chats |

```json
{
"ui_stream_show": {"who":"ui","text":"Show chat in the game","vo":false},
"ui_stream_show_help": {"who":"ui","text":"A narrow column at the edge. Off if you have your own overlay.","vo":false},
"ui_stream_note_4": {"who":"ui","text":"Your chat can make him look sooner. It can't finish the job, and it can't choose for you.","vo":false},
"ui_stream_forget": {"who":"ui","text":"Forget my channel","vo":false},
"ui_stream_quiet": {"who":"ui","text":"In a few scenes chat stays outside.","vo":false},
"ui_coop_hidden": {"who":"ui","text":"Code hidden","vo":false},
"ui_coop_show": {"who":"ui","text":"Show for 10 seconds","vo":false},
"ui_coop_show_help": {"who":"ui","text":"Anyone who sees the code can try to join you.","vo":false},
"ui_coop_found": {"who":"ui","text":"A game nearby","vo":false},
"ui_set_stream_safe": {"who":"ui","text":"Hide codes and addresses","vo":false},
"ui_set_stream_safe_help": {"who":"ui","text":"On by default, whether you stream or not.","vo":false}
}
```

---

# 5. Order, cost, and what can go

## 5.1 What is new to make

**Figures and clothes**

| Asset | Size | Note |
|---|---|---|
| Zoe: body, face, bomber jacket, teal ends; first-person arms | large | only Danny exists. Without her there is no co-op, whatever the design. Same body kit as Danny |
| Stand-in: porcelain figure + clothes and wig of Danny / Zoe, band | small | parts exist |
| Clips for two, 15 | medium | carry forward / backward, drop, pull hand, give hand, stand on shoulders, carry shoulders, sit in chair, wind, jack, lie and slide, be tucked in, sit in booth (two), clap, wake up inside |
| Peeky, 8 | medium | head to and fro, sit in the cab, read the tag, wind, hold a ladder, tuck in, comb, sit with a belt |

**Things, 16:** mattress · sign winch, axle both sides, two cranks · bosun's chair with harness and plate · steel arm · drum with straps and tag · hoist wheel, brake lever, pin, cab with open top (hatch exists) · padded crate with one hollow, chalk lid · brass grille · orange band · photo strip, two halves · iron bar, scissor jack · chain, note · car: outside from `wagon`, inside (dashboard, two seats, windows) · letters MERRYFIELD from behind · blanket · hand-lettered card.

**Places, 4:** sign deck on the roof · front yard seen from the ground, from the roof and from the car · slits in the front steel · plywood and curtain at East Wing and Level P.

**Sounds, 26:** second clap · weight: straps, breath, crank light / heavy (6) · hand taken, squeeze, cold hand (3) · wheel, brake click, cab knock (3) · his humming as a clock, 100 / 75 / 50 s, slowing · bed being made (2) · chair ratchet, wind at 13 m (2) · gravel steps · chain blows, chain off (2) · jack stroke, steel creak (2) · horn from inside / outside (2) · belt chime.

**Lines:** see the counts at the end of section 6.

## 5.2 Building order, and what each step must prove

| Step | What | Needs | Days, one person | Proves / stop if |
|---|---|---|---|---|
| **1** | `PairGaze`, number, in an empty grey street with him and two people | nothing | 4 | "Are you looking at me?" is asked aloud within three minutes. If not, stop and think again |
| **2** | `PairCarry` with a grey drum through the store, with delay | 1 | 7 | people laugh, swear and warn each other. If carrying is no fun without horror, nothing here holds |
| **3** | `CoopState`, `PairJob`, `StandIn`, drop and return at any second; the ported proof | 2 | 8 | nobody can be locked out, on two machines |
| **4** | hands in the dark (co2.02) | 3 | 4 | twelve seconds of two people waiting politely |
| **5** | hoist and rider, tuck, relay, booth: **stretch 2 complete** | 3 | 12 | can be shown to strangers on its own, 28 minutes |
| **6** | roof, chair, doors, car, two pairs of arms: co3.04 to co3.07 | sign deck, front yard | 15 | the ending is decided by hands and everybody can say which one it was |
| **7** | Home at night, cat walk: co3.01 to co3.03 | Home from the solo night | 7 | |
| **8** | stretch 1 | Home, arcade, Bellamy's by day | 10 | |
| **9** | Zoe final, voices, scenes, the other tape | | 12 | |
| **10** | two bots over all beats and faults, tuning | | 8 | |
| | **Sum** | | **87** | plus art of 5.1, about 35 |

**Speedrun** 7 days, **streamer mode** 5 days; both can start now and wait for nobody except the solo chapters.

**First of all, today, for free:** the bug of the best time (one line), votes as an allow list (one line), names off (one value), the hidden room code (one page). Two hours.

**Release order:** solo first, with speedrun and streamer mode. The night for two may come with it only if step 5 has been a good evening for strangers; otherwise three months later, announced as what it is. **Until then the mode is not in the menu.** The present "solo story with a partner in it" must not ship under that name: its scenes are written for one, and it gives away every secret this document protects.

## 5.3 If it gets too much, cut in this order

| Cut | Saves | What takes its place |
|---|---|---|
| dance machine and hockey in co1.04 | 1.5 min, 2 days | mannequins and booth stay |
| co3.03 | 1.5 min, 1 day | the chain hoist stands at the ladder |
| co2.01 | 4 min, 3 days | straps and pin lie in the workshop; the crosswise card is lost |
| co1.07 | 3 min, 3 days | the ladder is down |
| the second and third pull of co3.02 | 2.5 min, 1 day | one pull; both beds stay |
| co2.05 | 3.5 min, 3 days | the crank hangs at the hoist |
| | **70 min left** | |

**Never cut:** thirty, the hand, the drum, the hoist, the chair, the jack, the other tape. And never cut the Stand-in as replacement: without it the first lost connection ends the evening.

---

# 6. Checked, not checked, open

## 6.1 Checked by script
- Walking distances and seconds on a copy of the building data of 26 December (body .4 m; drum 1.10 m wide passes the store, 1.20 m does not; workshop to chapel 60 m today, through the studio; 72 m with `d_stage` closed, see wish 2). The data is still being changed by its owner; the script is short and should run again at the end.
- The refusal and drop-out model (1.7.6), including the hole it found and the rule that closes it.
- Every state of the end reaches an ending; no state has two.
- Sum of minutes: 28.5 + 28.5 + 29 = 86.
- Lines: valid, no id used twice or taken from another file, at most 22 words, direction for every voice, no word of the solo secrets.
- Anchors and hiding places named here exist in that copy, except those marked **(new)**.

## 6.2 Not checked
Nobody has played any of it. Above all untested: carrying over a delay; whether *both look* is understood without a word; whether 75 s in a bed are long or short; twelve seconds of holding a hand; sight lines from chair, ladder and cat walk; whether two arms can be told apart on a dark screen; every number of days.

## 6.3 Wishes to the other owners

| # | To | Wish |
|---|---|---|
| 1 | layout | **Sign deck:** extend `roof` by R x 7..15, z 15..24, y 13, open to it without a step (today the roof ends at z 15, nine metres behind the front). Letters along z 23.6, arm over x 10. Below at G (10,24.8) 2 × 2 m free |
| 2 | layout | in this night flats in front of `d_stage`, so that the drum goes through the store and not through the studio |
| 3 | layout, art | narrow slits in the front steel at .4 to 1.8 m, so that light and glances pass |
| 4 | layout | a brass grille .4 × .3 m in the frame of the glass floor at (0,3.4) |
| 5 | layout | one more hiding place each at the dock (behind the pallets, about B (−4,20)) and at the food court (`hide_counter_f`, under the serving counter, about F (−15,21)); today there is one each, and in my walking model the fridge could not be reached with today's props, please check |
| 6 | layout | `hoist_f`, `hoist_b`, `lot_car` (−6,40), `sign_winch` (11,22.6), `chair_land` (10,24.8) as anchors |
| 7 | solo night, `14` c4.09 | on the roof the arm without rope, plate *WINCH 1, CHAIR 1*. Danny: "Needs two." Two words, and they hurt. It also answers the question why he does not use it |
| 8 | endings, `09` | *Morning* and this night share `FrontDoors` and `LotCar`: build once |
| 9 | beat sheet, `02` | section 8, 9.8 to 9.10 and the co-op row of 9.6 point here |
| 10 | lines | put the blocks of this file into `coop.json`, `ui_coop.json`, `ui_modes.json`; retire the list in 2.5 |

## 6.4 Open for the owner
1. **Does he leave the building?** In *None* he does, for this one night, and sits in Danny's passenger seat. If that is too much: he sits down in the chair and does not let himself be wound. Three on a roof until it gets light.
2. **Shipping with the solo night or later?** My advice is in 5.2.
3. **Zoe's voice** speaks about twice as much here as in the solo game. The casting should be made for this night.
4. **The patrol car** as the last way out (L11) will be seen by perhaps one pair in a hundred. It costs a day. Without it two very stubborn people could sit at that door for ever.
