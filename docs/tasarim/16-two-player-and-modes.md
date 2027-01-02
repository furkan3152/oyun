# 1 WATCHING: Two Players, Speedrun, Streamer Mode (binding)

Replaces section 8 (co-op) and 9.8 to 9.10 (modes) of `02-beat-sheet.md`. Second version, after two hostile reviews; what was taken from them, what was not and why is in 6.4. Nothing in here has been played. Minutes are estimates; distances were measured by script on the output of `tools/world/layout_next.py` (state of 26 December, 01:40; body radius .4 m, 2.6 m/s). x grows east, z grows **south**, storeys B −5, G 0, F 5, C 10, R 13. Ids marked **(new)** do not exist yet.

**Contents:** 1 The night for two · 2 The code, file by file · 3 Speedrun · 4 Streamer mode · 5 Release, cost, cuts · 6 Checked, not checked, open · 7 Work orders

---

## 0. On one page

**The night for two.** *Every job in this mall takes two people. Tonight there are three of you.*

Danny did not go without Zoe. Same day as alone, 14 June; one thing is different: she came along. They hide until the guard is gone, build a camp, play, and want out by ten. The only way out is a bulb-changer's chair at the edge of the roof. The plate on it says **ONE PERSON**. Everything it needs has to be carried through the whole building by four hands, and in every job, sooner or later, there is a third pair. He has *one* place left and two of you came. He cannot choose. When he sees the plate, he starts helping.

| | |
|---|---|
| Length | 23 beats, 86 minutes, three stretches with a stopping point (28 + 29 + 29). The lights go out at minute 11½, the first one is taken at about minute 19 |
| Work | 14 jobs for four hands, 3 chases of different kinds |
| Ends | 3, decided only by what hands do: **Two** out, **One** out, **None** |
| The rule | Looked at by one of you, he comes. Looked at by both, he cannot choose and stands. **Whoever looks away first sends him to the other.** |
| The turn | **He undoes what lets two out. He helps what lets one out.** |
| The number | `1 watching you`: how many eyes are on *you*. It never says whose |
| Being caught | he does not kill you, he *finishes* you, a little more each time, and your friend has to look at it for the rest of the night |
| Dropping out | never stops the night. A mannequin in your friend's clothes does their half until they come back, and they wake up inside it |

**Speedrun.** Alone, no scenes, always the same neutral night. Clean run about 44 minutes by estimate. One clock, splits by chapter, one fixed seed that counts and one random table. No ghost figure.

**Streamer mode.** Chat may only do two things: feed him by looking, never to the end, and vote on harmless things. Off until switched on; names off; the join code is hidden. Nothing about the player ever leaves the computer or reaches the picture.

### 0.1 Which draft won what

| Question | Decision | Why |
|---|---|---|
| When does it play? | the closing day, 14 June (*Plus One*) | the owner's note: same start, with a friend. Ten minutes of being fine together make the rest hurt |
| What is the night about? | carrying one chair up through the building (*Plus One*) | one object, one question from minute 24 to minute 80 |
| What makes the friend uncertain? | number and hand (*Collab*) | nothing the game shows is false, so doubt is made by the players themselves |
| Being caught | he puts you to bed (*Plus One*), filming holds him (*Collab*), and he leaves something on you (review) | the caught player still plays; the plinth belongs to the solo night |
| Finale | jack and winder (*Plus One*) with two pairs of arms (*Collab*) | both halves are needed, and "left from me or from you?" is the best line of either draft |
| Endings | by hands alone (*Plus One*) | an account of who was nice would be a hidden number that judges people |
| Afterwards | each sees the friend's tape (*Collab*) | the real last scene is the talk after the headsets come off |
| Dropped | engine, monitors, scooter chase, *Clap for her*, *Two versions*, false text messages, the `Wait / Run` menu, the empty stand, air hockey, shoulders, patrol car | they use up solo secrets, repeat solo jobs, cost more than they give, or let the game lie |

---

# 1. The night for two

## 1.1 Premise, and why they cannot simply leave

He knows how to look after one person. Two are too many: one place is left. So all night he takes measure and cannot make up his mind, and while he cannot, he keeps both. In `co2.06` he reads the drum's tag, `CARRIES ONE`, and understands that the problem is solving itself: one of you is going home. From then on he does your work for you, better than you do it. In the last beat, when it turns out that you mean *both*, he takes his help back.

**The rule of all his work, and it has no exception:** *he undoes what lets two out, he helps what lets one out.* The front doors are for two: he winds them back at 21:50 and pulls at them at 04:50. The chair is for one: from the moment he knows, he carries it. Nobody explains this. The players get undone work, then done work, and the plate.

| "Why don't you just..." | Answer, and where |
|---|---|
| walk out the front? | steel. 140 turns; somebody winds them back (co1.06) |
| use the emergency exit? | chained from outside, as in the solo night. The contractor's note on the winding panel says it for *all* doors (co1.06) |
| call somebody? | they do, from the roof, on one bar. "Every car's out on the floods. I can't promise morning. If there's a way out, take it. Call me from outside." (co1.08) So the only grown-up of this night tells them to use the chair |
| climb down? | 13 metres, no ladder: the contractor took his in 2019. The winch rope is greased steel wire; hands slide on it, and one can try (co1.08) |
| use the hoist, the dock? | hoist: goes up and down, not out. Dock: a trailer stands in the door |
| both sit in the chair? | plate, and one harness. If both try, the harness will not close: *click, click, no* |
| wait up there? | they may. Two people who really sit down together get ending *None* |

**Spoiler wall to the solo night.** Never in this night: who `user_4471829` is (she does not write; retire her two co-op messages), Sam, Nell, 1996, the tapes, his home, his chairs above the ceiling, his height as a joke, "I saw your shoes". East Wing and Level P are closed by the demolition firm: plywood from wall to wall over `d_ew_site`, a steel curtain at Level P; no handle, no prompt, no light behind. The studio is an empty room with sheets. The cat walks have no chairs. Tested by a word list in the line checker (2.4, test 9).

**Menu line under the mode:** `ui_mode_coop_help`: *"A different night, for two. Best after the first one."* A suggestion, not a lock.

## 1.2 Rules

### 1.2.1 He and two pairs of eyes
`PairGaze` (new, replaces `AttentionRace`). The host holds the state, 50 Hz. **What is *looked at* is judged where it is seen:** each machine tests its own player against the Peeky *it* draws and sends one bit with a time stamp. Nobody is ever told by another computer that he did not look.

*Centred* means: any visible part of him within 12° of the middle of the view, free line of sight, ≤ 25 m. In the dark too: his lens has its own light (as coded today; the light rule is for figures). *Looks* means: centred for the dwell time (Viewer 1.0 s, Creator .6, Lost .4) without a gap longer than .25 s. *Looks away* means: not centred for .25 s plus the round trip of the line. Filming him is looking. A screen, a mirror or shop glass is not. **One named exception: the glass floor of the atrium. Through that he can be looked at, from both sides** (co2.05).

| State | Enters when | He does |
|---|---|---|
| **Work** | nobody looks and he had nobody | his errand of the beat (1.2.6). He often looks down at his hands |
| **To(i)** | exactly one looks: that one | goes to i, by the solo rules for losing him. i may look away; he keeps coming |
| **Between** | both look | stands at once, both feet down. Head turns from one to the other every 1.2 s. Cannot grab |
| **Turning(i)** | one of two looks ended | his head swings to the one who still looks, .8 s (Lost .4). If that one looks away in this time as well: *Work*. If not: *To(i)* |
| **Held** | only co3.06 | see there |

- **Nobody gets him by a slow line or a slow friend:** the head comes first, and the head can be answered. "Now", said aloud, is quick enough.
- **Between is not a pause button.** After 3 s he slowly raises one arm, and one figure behind one of the two begins to step, with its scrape. After 6 s the other arm. So two people who hold him have about five seconds to agree on something.
- To(i) becomes To(j) when j looks and i does not. That is *taking him over*. After the number of take-overs in 1.2.10 each further one needs 3 s.
- He can grab only the player he is going to, at ≤ 1.15 m, never through a partner, and only after **that player's own machine** has shown him coming for at least 1 s.
- In *Work* he hears both. Of two noises he goes to the one who has moved less than 2 m in ten seconds: **he prefers whoever waits.** Waiting, the dull half of most co-op games, becomes the tense half.
- With both in sight and nothing at stake he plays: bows, straightens a poster, waves. Alone with one of you he is quiet and exact. *Together you get the mascot, alone you get the man.*
- Somebody caught twice in a row is not taken a third time while the other could be: he straightens your collar and returns to *Work*.

### 1.2.2 The figures
As alone, for either pair of eyes: a figure seen by one of you (half angle 40°, line of sight) does not move on either machine. One step per 1.15 m, one porcelain scrape per step, never false. At most two move within 8 m of a player. In stretch 3, and in the two corridors of co2.01 on the way back, they must also be lit, on both machines the same light (`LightAt > .12`; the code derives stretch 3 from the digit after `co`, so the ids of this file must keep the form `co<digit>.<two digits>_name`). They never carry anybody away: they hold a sleeve, and the friend pulls you free in 1 s.

So the two rules pull in opposite directions: **figures want eyes, he wants none or four.** Four eyes are a budget.

### 1.2.3 The number
In the corner where the solo night shows its viewers: `{n} watching you`. Each player sees only the own number.

`n` = (1 if your friend has you in the **middle third of the picture**, ≈ 14° either side, line of sight, ≤ 40 m, held .7 s, let go 1 s after) + (1 if he is looking at you: his face within 30° of you, line of sight, ≤ 40 m; in *Between* only at whichever of you his head is turned to). The host sends his state and where his face points; the number is made from that and from nothing guessed.

| n | True meaning | What you know |
|---|---|---|
| 0 | nobody has eyes on you | not that he is not here: he may be looking at his hands |
| 1 | your friend, **or** he | nothing, until your friend answers |
| 2 | your friend **and** he | he is here, and your friend may not know |
| `REC` beside it | your friend is filming, and you are in the picture | that he films. The number stays true |

- Refresh 4 times a second, no sound, no colour change.
- **It is not a radar.** It is slow on purpose, it needs a face and not a back, and a friend who only passes you with his eyes does not count. A 0 proves nothing.
- Figures and the Stand-in do not count. They have no eyes. So this can happen and is never announced: *your friend stands in the corridor and looks straight at you, and your phone says 0.*
- A friend whose connection is gone, or who has not touched anything for 60 s, has no eyes either: for the number, for him, for the figures.
- Off in the car, the chapel and the photo booth.
- The label differs from the solo one (`{n} watching`) on purpose. What the solo number means stays the solo night's secret.
- Before 21:30 the phones are online: Zoe 41, Danny 3, both decorative. When the lights go, the mall's Wi-Fi goes, and only the link between the two phones is left: 1 and 1.

### 1.2.4 What never lies
Kept without exception, because only a game that can be trusted lets players distrust each other:
the number · weight in your hands · the scrape · breath on cold glass and cold steel · a **squeezed** hand · a ping (always the real friend) · your friend's voice, name and steps · every sentence about the connection. No faked disconnect, crash, save or menu. Nothing private is shown to only one player to make a fool of them: `VisionPlan` is removed.

**Three proofs that you are you**, all without voice: **squeeze, ping, breath.** There is no fourth. How somebody looks is not a proof in this night, because he changes how you look (1.6).

### 1.2.5 The Stand-in
In the car both pull on an orange band, `COLLAB`, on the hand they hold out. Orange is the colour of home in this game.

The **Stand-in** is a shop figure in your friend's clothes and wig, sewn by somebody who works carefully. He knows you two from your front cameras, so it is **mirrored: the band is on the other wrist.** People who play a second time will see it. The first time it helps nobody, because he moves the real bands too. It never moves while either of you sees it, never speaks, breathes, squeezes, blocks or harms. It does something useful, or it waits.

It exists on both machines, with its own entry in the ledger of looks: whoever sees it, it stands for both. It appears six times, each time through another sense, never more:

| Beat | Sense | What it does |
|---|---|---|
| co1.05 | posture | crouches under the curtain exactly as your friend did an hour ago |
| co2.02 | touch, in the dark | holds your hand |
| co3.02 | sight from above | two of them, tucked in, in room 2; later one holds the ladder steady |
| co3.04 | height | its head looks over the edge at the one in the chair |
| co3.05, co3.06 | under the steel | the head is still up there; then a second pair of arms |
| any time | absence | takes over for a friend who has dropped out (1.7) |

If a friend is connected and simply will not help, a **plain shop figure** does the work (1.7.2). The double means one thing only: *your friend is not here.*

### 1.2.6 He undoes, he does, he undoes
His sign, always about two seconds before: the lens motor whirs, not at you, then one scrape somewhere else.

| Beat | What | Kind |
|---|---|---|
| co1.05 | pulls the sleeve in front of the hider, so that he is better hidden | care |
| co1.06 | winds the shutter back, against four hands. It is the way out for two | undoes |
| co1.06 to end | wipes your marks off the crank, puts the crank back on its hook, lays out a plaster | care |
| co2.01 | keeps buying light in the corridor you left | care |
| co2.02 | switches a torch off with one finger and lays it back into your hand, once | care |
| co2.04 | the drum gets lighter. But a drum left alone and unseen for 60 s stands one leg further back, once in the night, never while somebody is caught or gone | cannot decide yet |
| co2.06 | rides, reads the tag | **the turn** |
| co2.07 | raises two window figures along the way, sends one vacuum across it | hunts |
| co3.01 | carries the drum 31 m, turns the tag up, wipes it, holds the doors | helps: one |
| co3.02 | puts the house to bed; holds the ladder; opens the hatch | helps: one |
| co3.04 | winds with the second crank | helps: one |
| co3.05 | lights the wrong way, raises two figures from under dust sheets | undoes: two |
| co3.06 | pulls the crank back; for the last second lifts the steel | undoes: two. Then he lets go |

He raises never more than two at a time, and always as a window dresser does it: he lifts his own arm, and theirs goes up. The **vacuum** crosses the path once in co2.07 and once in co3.05: you hear it for 1.5 s before it is there; running into it costs a stumble of 1.2 s and noise .6, never a life. **Toys** stand in co3.05 at the way in to the street: thirty wind-up monkeys that clap; walking around them costs nothing, waking them calls him.

### 1.2.7 Carrying together
`PairCarry` (new). Used by mattress and drum.
- Each player holds [Interact] at one end. The host owns the thing and decides knocks, drops and legs. **Each machine draws it between its own body and the friend it shows**, so nobody ever sees it float beside his own hands. The walking wish travels with the body (2 bytes).
- Distance between the two: **drum 1.6 m, mattress 2.4 m on its long edge**, ± .2. The own player is pulled (spring, max 2.0 m/s²), never the other one.
- Speed = 1.25 m/s × the larger of .4 and the agreement of the two walking wishes (cosine), **along the way to the goal of the job.** Standing still or pulling the other way gives .4. Nobody can hold the other back.
- Turning is steered by the one who walks forward. Corners at more than .9 m/s: a knock, noise .6.
- Letting go alone: the end drops, noise .8, the friend is stuck for 1.0 s, picking up takes 1.0 s. Letting go together (within .5 s): quiet, noise .2.
- Torches are clipped to the chest. What yours shows is above all your friend's face, and what is behind it. **Each sees exactly what the other cannot: what is behind the other's back.**
- Checked by a sweep over the building (position and angle, body .35 and .4): drum with players 1.5 to 1.8 m apart passes every leg from the workshop to the ladder; the mattress passes from room 15 to every camp.
- One alone: tilts and rolls it on its edge, .6 m/s, noise .3. It rolls towards the goal only.

### 1.2.8 Signs, talking, and the characters' voices
The four signs stay: Look, Don't look, Wait, Here (`co_ping_*`), plus [Squeeze] when hands are held. **Lobby question for each player:** `ui_coop_voice` *"Are you two talking right now?"* Yes / No.

**Yes, from either:** Danny and Zoe are silent between the scenes. The players' own sentences are better than ours and must not be spoken before them. **Three exceptions in the whole night:** the dispatcher (co1.08); once, the first time he comes at the one who looked, *"Because you're looking at him!"* (co1.06); and *"I'm up here."* on the ladder (co3.02). Default is No; then all lines below are played at their moment. The game never listens to a microphone.

### 1.2.9 Scenes
At most 75 seconds, both at the same time, each through the own eyes. Looking around always works. Skip: both hold [Skip]; if both have seen it in an earlier run, one is enough. A scene ends by itself, so nobody can hold it open.

### 1.2.10 Difficulty

| | Viewer | Creator | Lost |
|---|---|---|---|
| dwell | 1.0 s | .6 | .4 |
| his head turns first (1.2.1) | .8 s | .8 | .4 |
| the song (1.6) | 100 s | 75 | 50 |
| figures moving at once | 1 | 2 | 2, starts .3 s sooner |
| he hunts at | 4.3 m/s | 4.6 | 4.9 |
| take-overs before he gets tired of it | 8 | 5 | 3 |
| turns he wins back per wind-back | 4 | 6 | 10 |

After three returns to the same checkpoint everything becomes 15% gentler, silently, not on Lost. Hands and numbers are the same on every level.

**For every hand and ear.** Everything that is held can be a toggle. Nothing is told by rumble alone: on a gamepad it repeats what the arms, the straps and the breath already show, and it can be switched off. Captions for whatever decides something: `[scrape]`, `[lens motor]`, `[lighter]`, `[heavier]`, `[he stops humming]`, `[a joint clicks]`. *Reduced flicker*: the four flashes of co2.08 become one long one. The setting *Blood: Full / Reduced* (`17`, 4) holds here as well. Nothing has to be told by the colour orange.

### 1.2.11 Blood
`17-blood-and-death.md` is binding here too: every drop has an owner, at least eight minutes lie between two pieces, none in the daytime part. In this night the blood belongs to the two of you, and **he is the one who sees to it.**

| Minute | Beat | Whose | What |
|---|---|---|---|
| 18 | co1.06 | whoever has a hand on the crank when it turns back | the palm is opened. One of you or both. From here on this hand leaves marks. A little later the crank is wiped and a plaster lies beside it |
| 34 | co2.02 | nobody's | no blood: the cold hand in the dark has *the same cut*, across the same palm. Sewn. Yellow thread, tiny stitches |
| 41 | co2.04 | the same hand | the strap tears it open; a print on the drum. In co3.01 the drum has been wiped |
| 68 | co3.04 | the winder | red on *his* glove, off your crank. He stops winding, looks at it, folds the glove away. He is the only one here who cannot bleed |
| 78 | co3.06 | the friend | the real hand is warm, trembles, and is **wet**. A print stays on the asphalt in the rain |

---

## 1.3 The night at a glance

| Clock | Beat | Min | Where | What it is | Tension | He | Save |
|---|---|---|---|---|---|---|---|
| | **Stretch 1: Two for the night** | **28** | | | | | |
| 20:41 | `co1.01_in_the_car` | 1.5 | front lot | whose name is first | 1 | | yes |
| 20:52 | `co1.02_which_bed` | 4 | Bellamy's Home | hide from Gary | 3 | puts out the last lamp | |
| 21:04 | `co1.03_make_camp` | 3 | Home to street | carry a mattress | 1 | | yes |
| 21:12 | `co1.04_best_of_three` | 2.5 | playhouse, booth | be a mannequin | 2 | | |
| 21:28 | `co1.05_thirty` | 4.5 | Bellamy's | hide and seek, and the lights go | 6 | seeks as well | yes |
| 21:50 | `co1.06_seventy_each` | 6 | street, front doors, a shop window | the crank, and the first of you is taken | 8 | winds back, tidies one of you up | |
| 22:05 | `co1.07_hold_it_still` | 2.5 | Home, room 18 | reach the ladder | 4 | makes a bed | |
| 22:20 | `co1.08_one_person` | 4 | roof | what is missing | 1 | | |
| | **Stretch 2: Two to lift** | **29** | | | | | |
| 22:45 | `co2.01_one_for_the_other` | 4 | rear corridors F, G | you light the other one's way | 5 | keeps buying light | yes |
| 23:00 | `co2.02_hold_my_hand` | 4.5 | mannequin store | in the dark, hand in hand | 7 | folds plastic | yes |
| 23:12 | `co2.03_one_hollow` | 2 | workshop | the drum | 4 | has measured you | |
| 23:20 | `co2.04_the_drum` | 5 | store, ring | face to face, both hands full | 7 | carries | yes |
| 23:45 | `co2.05_four_feet` | 3.5 | street, glass, chapel | drop it, catch it | 6 | stands behind | |
| 00:05 | `co2.06_how_heavy` | 4.5 | dock, food court | the hoist | 8 | rides | yes |
| 00:14 | `co2.07_pass_him_on` | 3 | gallery and street | chase: a relay across the void | 9 | hunts | yes |
| 00:20 | `co2.08_one_breath` | 2.5 | photo booth | breathe in turns, then rest | 7 to 1 | stands outside | |
| | **Stretch 3: One person** | **29** | | | | | |
| 02:10 | `co3.01_he_helps` | 2 | upper street | everything is suddenly easy | 4 | holds the doors | yes |
| 02:25 | `co3.02_bedtime` | 6.5 | Home, ladder, above the ceiling | one hauls, one hides | 8 to 3 | puts the house to bed | yes |
| 03:30 | `co3.04_who_sits` | 5 | roof | one sits, one winds | 7 | winds as well | yes |
| 04:20 | `co3.05_out_there_in_there` | 5 | lot / whole mall | apart | 8 | has one of you | yes |
| 04:50 | `co3.06_forty_two` | 4.5 | front doors | both sides of the steel | 9 | cannot choose | |
| 05:10 | `co3.07_ending` | 2.5 | | Two, One or None | | | |
| later | `co3.08_the_other_tape` | 3.5 | a table, two screens | what you never saw | 2 | | |

There is no `co3.03`: it is the end of co3.02 now. The number stays empty so that nothing has to be renamed.

**Rests** in which nothing can happen: co1.08, the chapel in co2.04, the second half of co2.08, the way above the ceiling in co3.02, co3.08. **Saves** are written when the marked beat begins (12). **Natural stopping points:** after co1.08 (28) and co2.08 (57). There the save of the *next* beat is written on both machines, each confirms it, and only then the menu says `co_stop_here` *"Good place to stop. It's saved."* If one could not write: `co_stop_not_saved`, and whose. Being hunted: about 17 minutes. Something new at least every 10 minutes: carrying (6), being a figure (9), steps in the dark (12), the number and the crank (16), being taken (19), over the walls (22), the plate (25), light for the other (28), a hand (33), the drum (39), dropping the crank (44), wheel and brake (48), relay (52), shared breath (55), help (57), light from above (60), winch (66), headlights and horn (71), jack (76), the friend's tape (83).

**Setup.** Each beat is a **numbered list of steps**, and the host says which one is on. `Setup(beat, step)` rebuilds everything from `CoopState` (new, section 2): places of drum, crank, pin, straps, camp; ladders down or up; which marks each player carries; whose palm is cut; who sits (from co3.04); the undo already used; both photo strips; footage. No beat may read anything else. So a friend can come back at any step and not only at a checkpoint.

## 1.4 The fourteen jobs

"Moving half" needs feet, "staying half" needs nerve. Both are visible before the two split, so the pair decides. **The staying half always knows something the moving half does not.** Nobody waits longer than about 20 s without something to see or decide.

| # | Job | Beat | Moving half | Staying half, and what only this one knows | One alone |
|---|---|---|---|---|---|
| 1 | Mattress | co1.03 | walks backwards | steers, sees the way | drags it, .6 m/s |
| 2 | Hide and seek | co1.05 | seeks | hides, sees who walks behind the seeker | the figure "seeks" |
| 3 | Wind and hold | co1.06 | winds | holds the ratchet, feels it pull | winds, it runs back a bit |
| 4 | Hold it still | co1.07 | climbs, feels for the ring, sees over the walls | holds the washer, sees shoes, feels the flinch | it wobbles more; the figure holds it |
| 5 | Light for the other | co2.01 | walks | his button lights the *other's* corridor | own torch |
| 6 | Hand in hand | co2.02 | leads | is led, has the head free | one hand on the plastic |
| 7 | The drum | co2.04 | walks backwards | steers; each sees what is behind the other | tilt and roll |
| 8 | The crank | co2.05 | fetches it, drops it through the grille | catches it, sees who else stands up there | walks down with it, 116 m |
| 9 | The hoist | co2.06 | holds the brake above, sees the shaft | winds below, feels the weight | pin in the brake, then climb the stairs |
| 10 | Pass him on | co2.07 | runs | looks at him across the void, takes him over | gallery, lamps, hiding |
| 11 | One breath | co2.08 | holds | breathes, then swap | hold it alone |
| 12 | Rope and lamp | co3.02 | below among the beds | above, sees over all walls, lights, hauls | the figure is the counterweight |
| 13 | Winch and chair | co3.04 | sits | winds, sees who winds with him | the figure sits, you wind |
| 14 | Crank and jack | co3.06 | winds inside | jacks outside: what one wins, the other holds | you wind, the jack works while you do not look, two white hands reach in |

Notation below: **A** and **B** are whoever takes that half; both roles can be taken by Danny and by Zoe. Lines with `when` "he ..." or "she ..." exist for both; only the one that fits is played. In every beat: **Main way** and **Side way**, what a **careful** and a **reckless** pair does, two hiding places wherever he hunts, and the **way out** if one of them does not play along.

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
**A and B, both hidden:** each sees through the slit how badly the *other* is hidden, if in view: canvas sleeve, teal tips. First use of the four signs, of [HoldBreath], of a knock. Laughing into the microphone does nothing; moving is noise.
**Side way:** whoever keeps ahead of the lamps can change rooms three times. In room 14 a dust sheet lies over the desk; what is on it belongs to the solo night. **Careful:** `hide_closet_14`, `hide_shower`. **Reckless:** together in one bed; room 2 has a double one.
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

#### `co1.03_make_camp` · 3 min
**Goal** `co1_03_ui_02`. **Place** the guest room, Home 15: its mattress leans against the wall for them (`mattress` **(new prop)**, 1.9 × .9 × .2), to a camp of their choice: `camp_sofa` 92 m, `camp_pit` 47 m, `camp_row` 47 m.
**Job 1, the tutorial for the drum**, with everything funny about it: music on, lights on, a mattress carried on its edge that hides you both from each other up to the eyes, the opening of `d_home_f`, one escalator if they want the sofa. A walks backwards. No threat. Dropping it is a soft *whump*.
**Side way:** the escalator is a slide for a mattress; whoever sits on it gets two seconds of happiness and noise .4.
**Either way ends it:** mattress within 2 m of a camp marker. The camp is where they wake up in stretch 1.
**One alone / refused:** drags it; or both simply go: after 90 s without anybody carrying it, they sleep on the sofa: camp = `camp_sofa`, beat ends.

```json
{
"co1_03_ui_02": {"who":"ui","kind":"objective","text":"Make camp. Together.","vo":false,"beat":"co1.03_make_camp"},
"co1_03_ui_02_hint": {"who":"ui","kind":"objective_hint","text":"The mattress in the guest room. An end each: [{Interact}]. Coffee corner, ball pit or front row.","vo":false,"beat":"co1.03_make_camp"},
"co1_03_danny_03": {"who":"danny","text":"Left. No, my left.","dir":"steering, laughing","vo":true,"beat":"co1.03_make_camp"},
"co1_03_zoe_03": {"who":"zoe","text":"You're walking backwards. Your left is my right.","dir":"out of breath, precise","vo":true,"beat":"co1.03_make_camp"},
"co1_03_danny_04": {"who":"danny","text":"That can't be right.","dir":"thinking about it","vo":true,"beat":"co1.03_make_camp"},
"co1_03_zoe_04": {"who":"zoe","text":"It's left.","dir":"dead flat","vo":true,"beat":"co1.03_make_camp"}
}
```

#### `co1.04_best_of_three` · 2.5 min
**Goal** `co1_02_ui_01`, score line `co1_02_ui_02` (both exist).
**The mannequin game** (`play_stage` F (1,−22.6)): B stands on the stage as a figure and has to reach the mat in front, 5 m, moving only while A does not look. A turns round as often as A likes. 30 s, then change places; who got further wins; a tie gets one more. *The player learns the figures' rule by being one.* "Seen moving" is judged on the watcher's machine, with .2 s of grace, so that a slow line never convicts anybody.
Then the photo booth G (−22,1.6): both on one bench, four flashes. The cutter is out of line and cuts the strip **lengthwise**: each gets a half, showing the friend's shoulder and a yellow edge. Kept to the end; can be looked at on the phone.
**Loser seeks** in the next beat. A draw: Zoe seeks.
**One alone:** the game is skipped; the booth stays.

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

#### `co1.05_thirty` · 4.5 min · the night turns
**Goals** A `co1_05_ui_01`, B `co1_05_ui_02`. **Place** Bellamy's ground floor. A counts at `bellamys_counter` (−11.5,−20), face to the wall, holding [Interact]. B hides: `hide_fitting_1/3`, `hide_rack_1/2/3/4`, `hide_bell_cupboard`, `hide_bell_till`. Till to fitting rooms: 21 m.

| Seconds | A, who seeks | B, who hides |
|---|---|---|
| 0 to 30 | sees own hands, counts aloud. At 28 the timer switches off the lights (21:30). `co1_05_*_02` | looks for a place, hears the counting. Dark at 28 |
| 30 to 60 | torch. Coats. Two shoe tips under a curtain. Pulls it: the **Stand-in**, crouching exactly as B crouched in co1.02 (stored body pose) | sees the torch come. Hears the steps. They are too many |
| 60 to 90 | goes along the rails. When A stops, it is quiet. **When A turns round: nobody. Hangers, swinging** | the light passes. Four metres behind it somebody taller, in step, close along the coats. When A stops, he stops. When A begins to turn, he takes one step sideways into the rail and is a coat |
| 90 | walks on | he stays, looks at the coats. A white glove comes through the gap and pulls the sleeve in front of B's face a little further across. **So that B is better hidden.** Then on, in step again |
| 90 to 150 | seeks | may sign, knock, shout, or say nothing |
| found | `co1_05_*_03` | behind A's back a hanger swings |

**How it stays true.** He is real on both machines. He follows only where he can vanish: within 1.2 m of the four rails `hide_rack_1` to `_4`, and only while A's view points more than 100° away from him for at least 1 s. A turn of A's takes longer than his step into the coats (.35 s), so A never sees him go; at most a yellow sleeve among the sleeves. He never grabs in this beat, and he never bows.
"He's RIGHT THERE." "Where?" **What B says aloud costs nothing and helps nothing. A sign or a knock has a price:** the steps stop beside B's place. The curtain, or the coats, are closed with care, from outside.
**Careful:** A searches with the back to the wall and hears one step too many. **Reckless:** runs, and hears them run as well.
**Ends** when B is found, comes out, or after 150 s (a phone buzzes: B's place glows).
**Silent pairs:** 20 s after the end, if nobody signs or speaks, `co1_05_*_04` and `_05`.
**One alone:** you hide; the Stand-in stands at the till with its face to the wall. There is no counting, only silence. After 60 s the lights go. When you come out, it stands in front of your place.

```json
{
"co1_05_ui_01": {"who":"ui","kind":"objective","text":"Count to thirty","vo":false,"beat":"co1.05_thirty","when":"the seeker"},
"co1_05_ui_02": {"who":"ui","kind":"objective","text":"Hide","vo":false,"beat":"co1.05_thirty","when":"the hider"},
"co1_05_danny_01": {"who":"danny","text":"One mall. Two mall. Three mall. Four mall.","dir":"loud, face in his arm, sing-song; first of three pieces, co1_05_danny_08 and _09 go on to twenty-seven","vo":true,"beat":"co1.05_thirty","when":"he seeks"},
"co1_05_danny_02": {"who":"danny","text":"Twenty-nine. ...Thirty. Ha ha.","dir":"the lights just went out; the laugh is a question","vo":true,"beat":"co1.05_thirty","when":"he seeks"},
"co1_05_danny_03": {"who":"danny","text":"Found you.","dir":"relieved, more than he wants to show","vo":true,"beat":"co1.05_thirty","when":"he seeks"},
"co1_05_zoe_01": {"who":"zoe","text":"One subscriber. Two subscriber. Three subscriber.","dir":"loud, bored; first of three pieces, co1_05_zoe_08 and _09 go on to twenty-seven","vo":true,"beat":"co1.05_thirty","when":"she seeks"},
"co1_05_zoe_02": {"who":"zoe","text":"Twenty-nine. ...Thirty. Cute.","dir":"the lights just went out; she thinks it was him","vo":true,"beat":"co1.05_thirty","when":"she seeks"},
"co1_05_zoe_03": {"who":"zoe","text":"Found you.","dir":"quick, light on his face","vo":true,"beat":"co1.05_thirty","when":"she seeks"},
"co1_05_danny_04": {"who":"danny","text":"Who was with you?","dir":"coming out of the coats, not joking","vo":true,"beat":"co1.05_thirty","when":"he hid"},
"co1_05_zoe_04": {"who":"zoe","text":"Who was with you?","dir":"coming out of the coats, not joking","vo":true,"beat":"co1.05_thirty","when":"she hid"},
"co1_05_danny_05": {"who":"danny","text":"When?","dir":"honest","vo":true,"beat":"co1.05_thirty","when":"she hid"},
"co1_05_zoe_05": {"who":"zoe","text":"When?","dir":"honest","vo":true,"beat":"co1.05_thirty","when":"he hid"},
"co1_05_danny_06": {"who":"danny","text":"He's right behind you.","dir":"whisper from the coats, lips only","vo":true,"beat":"co1.05_thirty","when":"he hides, she seeks, Peeky walks behind her"},
"co1_05_zoe_06": {"who":"zoe","text":"Right behind you. RIGHT behind you.","dir":"whisper from the coats, no breath","vo":true,"beat":"co1.05_thirty","when":"she hides, he seeks, Peeky walks behind him"},
"co1_05_zoe_07": {"who":"zoe","text":"There's nobody here.","dir":"she has turned round; hangers are swinging","vo":true,"beat":"co1.05_thirty","when":"she seeks"},
"co1_05_danny_07": {"who":"danny","text":"There's nobody here, Zo.","dir":"he has turned round; hangers are swinging","vo":true,"beat":"co1.05_thirty","when":"he seeks"}
}
```

#### `co1.06_seventy_each` · 6 min · undone work 1, and the first of you is taken
**Goal** `co1_06_ui_01`. **Place** `peeky_statue` G (−7.5,0), crank on its hook G (4.95,9.05), `shutter_shaft` G (−3.8,22.9), Bellamy's window `pedestal_8` G (−14.5,−13.4).
**1. The rule, in peace.** From Bellamy's to the info desk (47 m) one passes the spot where the mascot stands by day. He stands there now. `PairGaze` runs, he walks 1.4 m/s: one looks, he comes a step; both look, he stands, and his head goes from one to the other as at a tennis match; one gives up, the head turns to the other, and he sets off. **The first time he reaches somebody he only puts the collar straight,** bows and goes back to his place. `{n} watching you` appears with the first dark step. The two will talk about it by themselves.
**2. The crank.** On the winding panel hangs the contractor's note: `co1_06_note_01`. It settles every other door of the building. A winds (1.4 turns/s), B holds the ratchet and the lamp on the dial. B's hands feel it: the lever trembles, something pulls. Swapping loses two or three turns. **At forty it turns back.** Both may grab the crank: `PairJob` with four hands. It turns anyway, slowly, politely, down to 0, 12 s. **Whoever holds on feels the handle open the palm** (one of you or both; `cut`). Both have their backs to the hall. And the number on both phones goes to 2.
**3. Behind them.** "Is that you?" He stands in the 8 m opening between the entrance and the street, in the middle, hands folded. Now it is not a game any more: **the second time he reaches somebody, he takes that one along.** Past the fountain, up the street, not fast, an arm round the shoulders, to Bellamy's window: the empty place on `pedestal_8`, 29 m from the entrance. Lamp on. He begins (1.6): the song, the comb, the cuffs.
**The one who is left stands in the street, twenty metres from a lit shop window with the friend in it,** and has the whole song to learn what this night is: `co_rescue_goal`, `co_rescue_prompt`; look at him over the glass (does not count), go in, film him, take the hand.
**Nobody was taken?** Good pairs manage it. Then nothing is forced on them; the first taking of the night explains itself later with the same two texts, and in the window they pass there is a lamp on, and a comb.
**4. At the glass of the desk.** "Close mine for a second." It still says 1. Zoe's lie falls out.
**Main way:** shutter, hall, stairs. **Side way:** `hide_photo_booth`, `hide_cart_g`; the emergency exit upstairs, with the same note. **Careful:** one winds, one stands with the back to the friend's back. **Reckless:** both on the crank, both cut. **Hide:** `hide_info`, `hide_cart_g`, 7 and 13 m from the opening.
**Either refuses:** 90 s without a hand on the crank, then `co1_06_zoe_04` and on.
**One alone:** you wind; when it turns back, it is the Stand-in that stands in the opening.

```json
{
"co1_06_ui_01": {"who":"ui","kind":"objective","text":"140 turns. Seventy each.","vo":false,"beat":"co1.06_seventy_each"},
"co1_06_ui_01_hint": {"who":"ui","kind":"objective_hint","text":"The crank hangs at the info desk. One winds, one holds the ratchet.","vo":false,"beat":"co1.06_seventy_each"},
"co_sys_ui_07": {"who":"ui","text":"{n} watching you","vo":false,"beat":"sys"},
"co1_06_note_01": {"who":"note","text":"ALL PUBLIC DOORS CHAINED FROM OUTSIDE PER CONTRACT.\nHALVORSEN SITE SERVICES","vo":false,"beat":"co1.06_seventy_each"},
"co1_06_zoe_01": {"who":"zoe","text":"That's the mascot guy.","dir":"low, wants to be right","vo":true,"beat":"co1.06_seventy_each"},
"co1_06_danny_01": {"who":"danny","text":"It's ten at night.","dir":"low","vo":true,"beat":"co1.06_seventy_each"},
"co1_06_zoe_02": {"who":"zoe","text":"Okay. He's committed.","dir":"nervous respect","vo":true,"beat":"co1.06_seventy_each","when":"he has put a collar straight and gone back to his place"},
"co1_06_danny_02": {"who":"danny","text":"Is that you?","dir":"straining at the crank","vo":true,"beat":"co1.06_seventy_each","when":"it turns back and the number goes to 2"},
"co1_06_zoe_03": {"who":"zoe","text":"I'm holding it as hard as I can.","dir":"straining, first real fear","vo":true,"beat":"co1.06_seventy_each"},
"co1_06_danny_03": {"who":"danny","text":"Close mine for a second.","dir":"looking at his phone","vo":true,"beat":"co1.06_seventy_each","when":"dial at 0, 3 s"},
"co1_06_zoe_05": {"who":"zoe","text":"...Closed.","dir":"doing it","vo":true,"beat":"co1.06_seventy_each"},
"co1_06_danny_04": {"who":"danny","text":"It says one.","dir":"no expression at all","vo":true,"beat":"co1.06_seventy_each"},
"co1_06_danny_05": {"who":"danny","text":"You said you watched my videos.","dir":"it is the wrong moment and he knows it","vo":true,"beat":"co1.06_seventy_each"},
"co1_06_zoe_06": {"who":"zoe","text":"...I was going to.","dir":"small","vo":true,"beat":"co1.06_seventy_each"},
"co1_06_zoe_04": {"who":"zoe","text":"Okay. Roof.","dir":"changing the subject with her whole body","vo":true,"beat":"co1.06_seventy_each"},
"co1_06_zoe_07": {"who":"zoe","text":"Why's he coming at me?","dir":"backing away, reasonable voice","vo":true,"beat":"co1.06_seventy_each","when":"she looks at him alone, the first time"},
"co1_06_danny_06": {"who":"danny","text":"Because you're looking at him!","dir":"it only just came to him","vo":true,"beat":"co1.06_seventy_each","when":"voice: always, once; after co1_06_zoe_07"},
"co1_06_danny_07": {"who":"danny","text":"Hey. Hey! She's with me!","dir":"running after an arm round a shoulder, not very brave","vo":true,"beat":"co1.06_seventy_each","when":"she is taken"},
"co1_06_zoe_08": {"who":"zoe","text":"Hey! Where are you taking him?","dir":"as if to a security guard","vo":true,"beat":"co1.06_seventy_each","when":"he is taken"},
"co1_06_danny_08": {"who":"danny","text":"He's combing my hair. Zo. He's combing my hair.","dir":"through closed teeth, not moving","vo":true,"beat":"co1.06_seventy_each","when":"he sits in the window"},
"co1_06_zoe_09": {"who":"zoe","text":"He's doing my cuffs. Danny. Come in here now.","dir":"through closed teeth, not moving","vo":true,"beat":"co1.06_seventy_each","when":"she sits in the window"},
"co1_06_danny_09": {"who":"danny","text":"Ow. ...It's fine. It's just my hand.","dir":"looking at the palm","vo":true,"beat":"co1.06_seventy_each","when":"his palm is cut"},
"co1_06_zoe_10": {"who":"zoe","text":"I'm bleeding. Great. On camera.","dir":"dry, a little shaky","vo":true,"beat":"co1.06_seventy_each","when":"her palm is cut"}
}
```
Reused: `co2_01_danny_01`, `co2_01_zoe_01` ("Why's he coming at me?" / "Because you're looking at him!") in part 1. The answer is heard once with every voice setting; if Danny is the one who knows, it is the new `co1_06_danny_06`.

#### `co1.07_hold_it_still` · 2.5 min
**Goal** `co1_07_ui_01`. **Place** Home room 18 (washing room), ladder `ladder_home` over F (−7,−29.6), folded up, its ring on a cord at 3.0 m.
**Job 4.** The display washer, an empty shell on castors, rolls 5 m under the ladder: 8 s together. A climbs onto it ([Interact]); B holds it still, both hands, or it rolls. **A** has the eyes just above the 2.4 m walls: twenty rooms without lids, black, and in one of them somebody is making a bed. **Over the wall of room 1 a sheet goes up, white, and comes down. Goes up, and comes down. The third time it stays up, held by two white hands, as long as A looks.** The hand feels for the ring in the dark (it follows the view, 6 to 10 s). **B** sees a washer, a cord and A's shoes. Everything A does goes through B's arms: a jerk of more than 90°/s, and the thing slides, 1.2 s to lean against it. *That is how B learns there was something to flinch at.* Falling: 1.5 s, noise .6, no harm, again.
Ring pulled: the ladder comes down by itself, slow, oiled. From the walkway, on the way to the roof, one looks down into room 1: the cover is turned back for the night, on both sides.
**Careful:** whoever is above says nothing and climbs. **Reckless:** jumps for the ring alone.
**One alone:** it wobbles; the Stand-in holds it, at the right height, head bowed.

```json
{
"co1_07_ui_01": {"who":"ui","kind":"objective","text":"Get that ladder down","vo":false,"beat":"co1.07_hold_it_still"},
"co1_07_ui_01_hint": {"who":"ui","kind":"objective_hint","text":"Push the washer under it. One of you up, one holds it still.","vo":false,"beat":"co1.07_hold_it_still"},
"co1_07_danny_01": {"who":"danny","text":"What do you see?","dir":"from below, both arms round a washer","vo":true,"beat":"co1.07_hold_it_still","when":"he holds it"},
"co1_07_zoe_01": {"who":"zoe","text":"Walls. Just walls. ...Stop moving.","dir":"the second half comes too fast","vo":true,"beat":"co1.07_hold_it_still","when":"he holds it"},
"co1_07_danny_02": {"who":"danny","text":"That's you moving.","dir":"straining","vo":true,"beat":"co1.07_hold_it_still","when":"he holds it"},
"co1_07_zoe_02": {"who":"zoe","text":"What do you see?","dir":"from below, strained","vo":true,"beat":"co1.07_hold_it_still","when":"she holds it"},
"co1_07_danny_03": {"who":"danny","text":"Dark. Dark. More... dark.","dir":"stops for a second before the last word","vo":true,"beat":"co1.07_hold_it_still","when":"she holds it"},
"co1_07_zoe_03": {"who":"zoe","text":"Why are you shaking?","dir":"strained, she can feel it","vo":true,"beat":"co1.07_hold_it_still","when":"she holds it"}
}
```

#### `co1.08_one_person` · 4 min · rest, save, first stopping point
**Goal** `co1_08_ui_01`. **Way** ladder, cat walk over Home, ring, plant room, hatch: 80 + 25 m, single file. **Place** the sign deck **(new, wish 1 in 6.3)**: R (7..15, 15..24), y 13, letters of MERRYFIELD along z 23.6; from behind one sees the last of them, taller than a person, and between L and D a gap one can look through. Steel arm, winch at R (11,22.6), chair hanging over the edge above G (10,24.8). Beside the letters two dry places with a backrest of sheet metal, `letters_seat_a/b` R (13.0,23.0), (13.9,23.0), behind the rail. Rain has stopped, a road far away, the car below, very small.
**What they read:** plate on the chair, two small signs at the winch, a tag on the bare axle. The rope is steel, greased; [Interact] on it leaves a black hand and slides.
**A** may read the winch, **B** may get the one bar of signal at `roof_signal` (14,8) and hears the dispatcher; the other hears half of it. Whoever is free may sit in the chair for fun: it swings, the harness clicks, everything is harmless.
Plant for co3.05: from up here the jack in the open trunk is not visible, but `co1_08_danny_02` says who opens the doors.
**Ends** when tag and phone are both done, or 90 s after the tag. Then the save of `co2.01` on both machines, and `co_stop_here`.

```json
{
"co1_08_ui_01": {"who":"ui","kind":"objective","text":"Take a look at it","vo":false,"beat":"co1.08_one_person"},
"co1_08_ui_02": {"who":"ui","kind":"objective","text":"Straps. Crank. Drum.","vo":false,"beat":"co1.08_one_person","when":"after the tag"},
"co1_08_sign_01": {"who":"note","text":"ONE PERSON","vo":false,"beat":"co1.08_one_person"},
"co1_08_sign_02": {"who":"note","text":"WINCH 1\nCHAIR 1","vo":false,"beat":"co1.08_one_person"},
"co1_08_note_01": {"who":"note","text":"DRUM IN WORKSHOP, LOWER LEVEL, 11/2019. TWO TO LIFT.\nUP THROUGH HOME, RM 18. THE OTHER HATCH IS FOR PEOPLE.\nCRANK: INFO DESK, SAME AS SHUTTER. W.","vo":false,"beat":"co1.08_one_person"},
"co1_08_dispatch_01": {"who":"crowd","speaker":"911 Dispatch","voice":"dispatcher","text":"Every car's out on the floods. I can't promise morning. If there's a way out, take it. Call me from outside.","dir":"phone filter, decent, worn out","vo":true,"beat":"co1.08_one_person","when":"voice: always"},
"co1_08_zoe_01": {"who":"zoe","text":"So one of us sits.","dir":"reading the plate","vo":true,"beat":"co1.08_one_person"},
"co1_08_danny_01": {"who":"danny","text":"And one of us winds.","dir":"trying the empty axle","vo":true,"beat":"co1.08_one_person"},
"co1_08_zoe_02": {"who":"zoe","text":"And who winds the one who winds?","dir":"it was going to be a joke","vo":true,"beat":"co1.08_one_person"},
"co1_08_danny_02": {"who":"danny","text":"Whoever's down gets the bar out of your trunk and opens the doors. Easy.","dir":"convinced, for now","vo":true,"beat":"co1.08_one_person"},
"co1_08_zoe_03": {"who":"zoe","text":"She said, if there's a way out, take it.","dir":"quiet, looking at the chair","vo":true,"beat":"co1.08_one_person"},
"co1_08_danny_03": {"who":"danny","text":"It's a really small chair.","dir":"looking down","vo":true,"beat":"co1.08_one_person"}
}
```

### Stretch 2. Two to lift

#### `co2.01_one_for_the_other` · 4 min
**Goals** `co2_01_ui_02` (upper), `co2_01_ui_03` (ground). **Way down** `ladder_exit` C (12,13.5), opens only from above, to F (9,13.5).
**Job 5.** Two errands: **straps** in the Home stock room F (2,−31.5), 58 m, then 61 m to the west stairs. **Hoist pin** in the staff room G (13.8,−30.8), 104 m, then 59 m. Together 119 against 163 m, 17 s apart; whoever has the shorter way arrives first and has something to look at. Going together is allowed and takes three minutes longer.
Both corridors are 50 to 57 m long and dark; `btn_svc_f` and `btn_svc_g` give 40 s. Over Walt's plate hangs a card in neat hand lettering: **ONE FOR THE OTHER.** The button upstairs lights the corridor downstairs and the other way round. *He has rewired it because two of you came.* So nobody can help himself, and whoever forgets the friend leaves him in the dark with the two window figures that stand in each corridor.
**The way there** the own torch always works, so nobody is ever fully blind.
**The way back it does not help:** straps and pin (a steel bolt as long as a forearm, 12 kg) need both hands; the clipped torch lights the load and one's own knees. And here, on the way back, a figure stands still only for an eye *and* a light. **From here on your button is my way,** and 40 s are not enough for the whole corridor. The light is the conversation; no words needed.
**The third hand.** They meet at the west stairs, `stairs_g_door` / `stairs_f_door`, both in sight of each other, four hands full. In the corridor they just left the light goes on. Forty seconds. Off. **On again.** Somebody is still buying it for them. (If they went together: the light over them simply never went out.)
**Main way** the corridors. **Side way** through the shops (`d_homestock_f`, Toy Kingdom): longer, and quiet. **Careful:** press in turns, count aloud. **Reckless:** put the load down, run. **Hide:** `hide_home_stock`, `hide_staff_locker`, and the shop doors every 9 m.
**One does nothing:** after the patience of 1.7.2 the light goes on by itself, from the other end.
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
2. **The first torch.** Somebody will switch one on. The humming stops. He is there, very near, at the edge of the light, reaches out **one finger, and switches it off**. Then something is laid back into your hand, closed around it, patted. That is all. Once in the night. The second torch is a look, by the rule of 1.2.1, and he comes for real.
3. Three rows in the dark, 14 m, about 60 s. Soles, plastic, the three notes nearer, past at arm's length, away.
4. A row stands across the aisle, a figure every 40 cm. A lane to the left, a lane to the right, each for one. **They must let go.** 8 m each, one hand on the plastic, about 10 s. Lanes: x −29.0 and x −22.5, both z −14 to −22, a double row between them, no sight across.
5. At the end of each lane, where the friend must be, a hand is held out, palm up. The prompt says only `co2_02_ui_03` "Hand". Both take it.
6. It does not pull. So both stand and wait, each politely, for the other to go first. Whoever squeezes gets nothing back. Whoever turns the view to it feels, under the thumb, across the palm, **a row of tiny stitches, exactly where one of you is cut.**
7. **You pull.** The arm gives a little, too easily, and somewhere above you a joint goes *tock*. At this very pull somebody pulls the cord of the lamp for you, because one should not have to stand in the dark. The bulb swings. **They stand 6.5 m apart, each hand in hand with a mannequin.** The two mannequins look at each other. (No pull: at 20 s. A second torch or letting go: at once.)
8. Nothing follows. The door to the workshop is held open by its spring.

**Fair:** the hand was cold, it did not squeeze, and the prompt never said whose it was. **It cannot be mistaken for a bad line,** because the answer comes in the instant of the pull, on both machines by their own clock.
**Main way** the middle aisle. **Side way** along the shelves, `hide_store_cage`: slower, he passes nearer. **Careful:** counts the notes. **Reckless:** torches. **Hide:** `hide_store_wrap`, `hide_store_cage`, `hide_store_aisle`.
**They use lights all the time:** he comes, a two-person hide in the plastic, and on the way out the two figures stand there hand in hand. The scene is lost, the thought is not.
**Silent pairs:** the same, and stronger. **One alone:** the Stand-in's hand is there from the first step. It leads well.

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
"co2_02_danny_04": {"who":"danny","text":"I squeezed. Four times, I squeezed.","dir":"trying to laugh","vo":true,"beat":"co2.02_hold_my_hand","when":"8 s after the lamp and he pressed squeeze"},
"co2_02_danny_05": {"who":"danny","text":"It had stitches. Right here. Where that is.","dir":"pointing at a cut palm, hers or his","vo":true,"beat":"co2.02_hold_my_hand","when":"he turned his view to the hand"},
"co2_02_zoe_05": {"who":"zoe","text":"Somebody sewed it. Same place as this one.","dir":"holding up a cut palm, hers or his","vo":true,"beat":"co2.02_hold_my_hand","when":"she turned her view to the hand"}
}
```

#### `co2.03_one_hollow` · 2 min
**Goal** `co2_03_ui_02`. **Place** workshop B (−13,−31).
On the table the drum: steel, .9 m across, rope on it, a tag on the **underside** (readable only when it hangs or is turned: `co2_03_sign_01`). Beside it an open crate, padded, cut out to fit **one** person. On the lid two chalk outlines, one over the other: one with a backpack, one with a bomber jacket, with measurements correct to the centimetre. **From where you stand your own is the finished one.** Not a lie about the friend: the two are drawn on the two sides of the ribs of a corrugated lid, so which one is whole depends on nothing but where the eye is (shader: eye position, never the player's name). Whoever changes places with the friend sees the friend's. Pairs who only talk will argue; pairs who walk round it will be quiet.
**Both:** straps over the shoulders ([Interact] each), drum off the table: `PairCarry` starts.
**Side way:** the small mirror on the sewing table, turned to the crate. **Hide:** `hide_hamper`, `hide_store_wrap`. **One alone:** trolley board under the drum: rolls.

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
2. *First corner.* In the turn both see the same wall for two seconds. One scrape. One step, and it is true. Here the strap opens the cut hand: a print on the drum, dark, a hand's breadth from the friend's face.
3. *Second corner.* Two scrapes. Behind B a figure no longer has its arms at its sides. It holds them in front of it, half open, **as if it were carrying something.** Only A sees that.
4. *Third corner, the longest.* No scrape at all. Then the drum gets lighter. Both feel it: speed goes from 1.25 to 1.6 m/s, breath quieter, straps stop creaking, rumble halves.
5. A sees why: beside B's gloves lie two porcelain hands. B sees only A's face. It walks **only** while neither looks at it; as long as A looks, the third pair of hands is simply *there*, moving with the drum as a rider of the drum, not as a walking figure (exception to 1.2.2, the only one; no scrapes).
6. It is easier. It lasts to the chapel door. There the weight comes back, all of it, in one jolt. Nothing enters the chapel.

**Chapel:** set it down, sit, breathe. Number off. No clock. Nobody bleeds on anything here: the hand is in the sleeve.
**At stake:** letting go drops it, loud, all heads turn; the nearest unseen figure takes two steps. Hurrying makes corners short and loud, slow is long and quiet. Drum alone and unseen for 60 s: one leg back, once (rule 1.2.6). **This is the only place where he takes work on the drum back.**
**Careful:** stop before each corner, turn on the spot. **Reckless:** run it. **Hide:** `hide_store_aisle`, `hide_archive_shelf`, with the drum left standing. **Silent pairs:** the pace says it to both.
**One alone:** you tilt it and roll it on its edge. In the third corner it rolls by itself, evenly, at your pace, and the Stand-in's gloves lie on the rim.

```json
{
"co2_04_ui_01": {"who":"ui","kind":"objective","text":"Drum to the hoist","vo":false,"beat":"co2.04_the_drum"},
"co2_04_ui_01_hint": {"who":"ui","kind":"objective_hint","text":"Hoist: loading bay. The chapel is on the way, if you need to sit.","vo":false,"beat":"co2.04_the_drum"},
"co2_04_danny_01": {"who":"danny","text":"Left. Little more. Good.","dir":"steering, whisper","vo":true,"beat":"co2.04_the_drum","when":"he walks forward, a left corner"},
"co2_04_danny_02": {"who":"danny","text":"Right. Right. Slow.","dir":"steering, whisper","vo":true,"beat":"co2.04_the_drum","when":"he walks forward, a right corner"},
"co2_04_zoe_01": {"who":"zoe","text":"Left. More. Stop there.","dir":"steering, whisper","vo":true,"beat":"co2.04_the_drum","when":"she walks forward, a left corner"},
"co2_04_zoe_02": {"who":"zoe","text":"Right. Easy. Easy.","dir":"steering, whisper","vo":true,"beat":"co2.04_the_drum","when":"she walks forward, a right corner"},
"co2_04_danny_03": {"who":"danny","text":"Did it just get lighter?","dir":"surprised, almost pleased","vo":true,"beat":"co2.04_the_drum","when":"he walks backwards"},
"co2_04_zoe_03": {"who":"zoe","text":"Did it just get lighter?","dir":"surprised, almost pleased","vo":true,"beat":"co2.04_the_drum","when":"she walks backwards"},
"co2_04_danny_04": {"who":"danny","text":"Keep walking. Just... keep walking.","dir":"looking past her shoulder, no breath","vo":true,"beat":"co2.04_the_drum","when":"he sees the hands"},
"co2_04_zoe_04": {"who":"zoe","text":"Eyes on me. Keep going.","dir":"far too calm","vo":true,"beat":"co2.04_the_drum","when":"she sees the hands"}
}
```
Reused: `co2_03_danny_01`, `co2_03_zoe_01` ("Are they moving?" / "Do not ask me if they're moving."), order swapped, at corner one.

#### `co2.05_four_feet` · 3.5 min
**Goals** A `co2_05_ui_01`, B `co2_05_ui_02`. **Place** info desk hook G (4.95,9.05), glass floor of the atrium (G, x −4..4, z −3..3), chapel below.
**Job 8.** The hoist wheel at the dock has a bare axle; the crank hangs at the info desk again (he puts things back, and it has been wiped). A goes: west stairs, street, 116 m, 45 s. Back would be as long. Shorter: in the **west** frame of the glass floor sits a brass air grille with a ring on the glass side (`grille_glass` **(new prop)**, G (−4.2,0)); under it lies the chapel. A walks across the glass, crouches at (−3.2,0), face to the west, torch down, and lets it fall.
**B** stands below at B (−4.2,0) and hears first, long before the ring moves: A's steps over the glass. **Then a second pair.** Looking up, B sees A's soles in the light. **And, three metres behind them, on the glass, a second pair, large, yellow, side by side, waiting its turn.** A does not know; A's number says 1.
**B's choice, and its price.** Say nothing, use [Don't look], catch the crank and go: he stays behind A, all the way to the stairs, half a street back, and does nothing. Or look at him until he notices: **through this one glass a look counts.** He looks down between his shoes and comes, away from A, to B: 111 m, 46 s at 2.4 m/s. **He does not enter the chapel. He stands outside its door with his back to B, between B and the drum,** as somebody who sees to it that you are not disturbed. A is free, B is shut in. He leaves after 60 s, or at once if somebody stamps on the glass above his head (noise .6): then he goes up again, to look who that is.
**Here the pair learns that looking is not only a mistake. It is how you take him off your friend. And that it costs you something.**
**Catching:** B holds [Interact] under the grille; missed, it lies on the floor, noise .7. **Dropped by nobody:** after 90 s it falls by itself: something pushes it through with a yellow toe.
**The drum** waits at the dock, 23 m from the chapel. Nobody has touched it. The straps, which they threw over it, lie folded. (He undoes nothing here. He is thinking.)
**Main way** across the glass. **Side way** round it, reaching over from the west: then he stands on the mascot's old place behind A, and B sees only two shadows on the ceiling of the hall. **Careful:** B counts the steps. **Reckless:** jump on the glass, shout. **Hide:** A `hide_info`, `hide_cart_g`. B: the chapel itself. **One alone:** walk down with it. He walks along on the other side of the glass, and stays there.

```json
{
"co2_05_ui_01": {"who":"ui","kind":"objective","text":"Get the crank back","vo":false,"beat":"co2.05_four_feet","when":"nobody has it"},
"co2_05_ui_02": {"who":"ui","kind":"objective","text":"Be under the glass. Catch it.","vo":false,"beat":"co2.05_four_feet","when":"the friend is on the way to the desk"},
"co2_05_ui_01_hint": {"who":"ui","kind":"objective_hint","text":"Info desk. There's a brass vent in the glass floor, right over the chapel.","vo":false,"beat":"co2.05_four_feet"},
"co2_05_danny_01": {"who":"danny","text":"Drop it.","dir":"calling up, hands open","vo":true,"beat":"co2.05_four_feet","when":"he is below"},
"co2_05_zoe_01": {"who":"zoe","text":"Drop it.","dir":"calling up, hands open","vo":true,"beat":"co2.05_four_feet","when":"she is below"},
"co2_05_danny_02": {"who":"danny","text":"Got it! ...Come down. Come down now.","dir":"the voice changes in the pause","vo":true,"beat":"co2.05_four_feet","when":"he caught it and has seen the shoes"},
"co2_05_zoe_02": {"who":"zoe","text":"Got it. Don't turn around. Just walk.","dir":"very even","vo":true,"beat":"co2.05_four_feet","when":"she caught it and has seen the shoes"},
"co2_05_danny_03": {"who":"danny","text":"He's outside the door. He's just... standing there. Backwards.","dir":"whisper, in the chapel","vo":true,"beat":"co2.05_four_feet","when":"he looked him away and is shut in"},
"co2_05_zoe_03": {"who":"zoe","text":"He's guarding the door. I think he thinks he's being nice.","dir":"whisper, in the chapel","vo":true,"beat":"co2.05_four_feet","when":"she looked him away and is shut in"}
}
```

#### `co2.06_how_heavy` · 4.5 min · the turn of the night
**Goal** B `co2_06_ui_01`, A `co2_06_ui_02`. **Place** hoist shaft, 1.8 × 1.25 m, from dock B (−9,22.75) to food court F (−9,22.75), 10 m straight up, 120 m by the stairs. At the ground floor a blind wall.
**Job 9.** **A** above at the brake: puts in the pin, a lever that locks when let go. Hatch half up, looks down the shaft. **B** below at the wheel with the crank. `HandHoist` **(new)**: 30 turns; .9 turns/s with the drum (15 kg in the arm), .45 with him. In the cab, as since 2008, a hand lamp burns.
1. A releases the brake: the empty cab comes down; B tilts the drum over the sill (alone, 3 s).
2. Turns 1 to 14, ordinary. A sees a light climbing.
3. Turn 15: a knock. **The wheel gets heavier. Much.** Below, B sees only an empty shaft.
4. A sees the light on the wall. The edge of the drum. Beside it, neatly together, two knees; gloves folded on the drum like on a handbag. He looks straight ahead, as people do in lifts. Then he turns the drum over and reads the underside. **`CARRIES ONE`. He reads it for a long time.** A can read it too.
5. A has one sentence, if they are not talking anyway: [Talk] `co2_06_*_01` "How heavy is it?" B's figure answers from what the hands feel: `co2_06_*_02`.
6. Each of the two can decide with the hands:
   - **Wind on:** he arrives above, gets out, lifts the drum over the sill, puts it down gently, tag up, straightens up and looks at A. *To(A).*
   - **Wind back:** he arrives below, at B, who did it on purpose; `hide_loading` is 1.5 m away. *To(B).* The drum goes up a second time; he does not ride twice.
   - **Let go / hold the brake:** the cab hangs. 6 s: he tilts his head back and looks up. 40 s: he takes the rope and pulls himself up, hand over hand, 12 s. *To(A).* Nobody has to choose, and it never stays there.
7. In every case the drum ends upstairs (B may have to wind again: 33 s, unhurried) and he has somebody. Getting out, putting down and straightening up takes him 8 s: that is the head start.

**Fair:** nobody can be grabbed inside the food court, it has one opening: he lets A pass, holding the chair for A.
**Careful:** wind back, hide. **Reckless:** wind on and look at him. **Side way:** the shared cold room behind the counters, one can listen to the shaft through its wall. **Hide:** dock `hide_loading`, `hide_dock_cage`; food court `hide_kitchen` and, new, `hide_counter_f` **(wish 5)**.
**One alone:** the brake pin holds; wind from below, walk up. He rides, gets off, and bows; no chase. The tag is read all the same.

```json
{
"co2_06_ui_01": {"who":"ui","kind":"objective","text":"Bring it up","vo":false,"beat":"co2.06_how_heavy","when":"at the wheel"},
"co2_06_ui_02": {"who":"ui","kind":"objective","text":"Hold the brake","vo":false,"beat":"co2.06_how_heavy","when":"at the food court"},
"co2_06_ui_01_hint": {"who":"ui","kind":"objective_hint","text":"One of you upstairs at the food court, one down here at the wheel.","vo":false,"beat":"co2.06_how_heavy"},
"co2_06_ui_03": {"who":"ui","text":"[{Talk}] How heavy is it?","vo":false,"beat":"co2.06_how_heavy","when":"neither of them is talking (lobby)"},
"co2_06_danny_01": {"who":"danny","text":"How heavy is it?","dir":"down the shaft, careful, nothing else","vo":true,"beat":"co2.06_how_heavy","when":"he is above"},
"co2_06_zoe_01": {"who":"zoe","text":"How heavy is it?","dir":"down the shaft, careful, nothing else","vo":true,"beat":"co2.06_how_heavy","when":"she is above"},
"co2_06_danny_02": {"who":"danny","text":"...Heavier than it was.","dir":"from below, straining, begins to understand","vo":true,"beat":"co2.06_how_heavy","when":"he winds"},
"co2_06_zoe_02": {"who":"zoe","text":"...Heavier than it was.","dir":"from below, straining, begins to understand","vo":true,"beat":"co2.06_how_heavy","when":"she winds"}
}
```

#### `co2.07_pass_him_on` · 3 min · chase 1: the relay
**Goal** `co2_07_ui_01`. **Place** the atrium, on two storeys. The booth G (−22,1.6) stands on the **ground**. Whoever has him upstairs can run round the gallery as long as they like and never gets there: 59 to 66 m down to the booth, and he is faster on every stair.
**Job 10.** One on the gallery, one on the street, twenty metres of air between them, in full sight of each other. **Look at him across the void for a dwell, and he changes over:** he turns and comes the long way, down the stopped escalator (47 m) or the west stairs (65 m), 10 to 15 s. That is what you have just given your friend. Each change makes him slower to believe it.
1. *Seconds 0 to 40.* A is alone with him above (head start 8 s, one lap of the gallery is 70 m; `hide_cart_f`). B comes up from the dock: 74 m to the foot of the stairs, 28 to 40 s. A hears B before A sees B.
2. *First change.* B takes him. A runs for the stairs, 18 s to the booth.
3. *Second change.* He is on the street, five metres behind B. A, on the stairs, still sees the street, and must stop and turn round. **This is the moment the beat exists for.**
4. Both arrive. Whoever he *sees* going in, he takes out again, so the last one in needs the last change. With one change it cannot be done; with two it can; good pairs need three.

If he started below (B wound him back), the same upside down: B runs up into the hall, A takes him over from the gallery.
On the way two window figures rise (he lifts his arm, they lift theirs), never both on one side of the street; one vacuum crosses at `corridor_g_w` (see 1.2.6).
Barks, whoever has a hand free: `co4_01_danny_01`, `co4_01_zoe_01` ("Is he close?" / "Don't ask me that!"; exist).
**Solo chases are about your route. This one is about when you turn round for somebody.**
**Main way** gallery, escalator, street. **Side way** west stairs and rear corridor. **Careful:** early changes. **Reckless:** late ones, they buy more. **Hide:** `hide_cart_f`, `hide_wc_f`; `hide_coffee_sofa`, `hide_cart_g`.
**Ends** when both are in the booth, or one is in and the other has been out of his sight for 8 s. **Nobody goes to the booth:** after 150 s he straightens a poster and walks off; the beat ends where you are.
**One alone:** ordinary short chase, at Viewer speed, two laps and down.

```json
{
"co2_07_ui_01": {"who":"ui","kind":"objective","text":"Photo booth. Both of you.","vo":false,"beat":"co2.07_pass_him_on"},
"co2_07_ui_01_hint": {"who":"ui","kind":"objective_hint","text":"He follows whoever looked at him last.","vo":false,"beat":"co2.07_pass_him_on"},
"co2_07_danny_01": {"who":"danny","text":"Hey! Big guy! Over here!","dir":"full voice, terrified, doing it anyway","vo":true,"beat":"co2.07_pass_him_on","when":"once; he takes him over"},
"co2_07_zoe_01": {"who":"zoe","text":"Hey! Yellow! This way!","dir":"full voice, terrified, doing it anyway","vo":true,"beat":"co2.07_pass_him_on","when":"once; she takes him over"}
}
```

#### `co2.08_one_breath` · 2.5 min · then rest, save, second stopping point
**Goal** `co2_08_ui_01`. **Place** `hide_photo_booth`, one bench, one curtain, two people.
**Job 11.** One breath between two: `PairBreath` **(new)**: while one holds [HoldBreath] (7 s, recovers 4 s), the other may breathe. Both breathing at once moves the curtain; 1.5 s of that and he looks in, closes the curtain again, neatly: *occupied.* He does not take anybody out of here; it costs a dwell of fright and starts the count again.
He stands outside, shoes under the edge. He hums. After 25 s he puts in a coin. **The booth does what it is for: four flashes.** (The one loud moment of the night, for both, never while a connection is being restored.) In four flashes one sees four pictures of the curtain; in the last one it is a little open. Steps, going away.
In the tray a strip, cut lengthwise. **He has taken his half.** On what is left: Danny, Zoe, and an arm around both.
Then two minutes nothing. They may sit there. The fourth note sounds, once. The save of co3.01 is written on both machines; when both have confirmed it, `co_stop_here`.

```json
{
"co2_08_ui_01": {"who":"ui","kind":"objective","text":"Don't breathe. Both of you.","vo":false,"beat":"co2.08_one_breath"},
"co2_08_ui_01_hint": {"who":"ui","kind":"objective_hint","text":"Take turns: [{HoldBreath}].","vo":false,"beat":"co2.08_one_breath"},
"co_stop_here": {"who":"ui","text":"Good place to stop. It's saved.","vo":false,"beat":"sys"},
"co_stop_not_saved": {"who":"ui","text":"{partner}'s game couldn't save. Give it a moment before you stop.","vo":false,"beat":"sys"},
"co_stop_not_saved_me": {"who":"ui","text":"Your game couldn't save. Check your disk space before you stop.","vo":false,"beat":"sys"},
"co2_08_zoe_01": {"who":"zoe","text":"...It's alphabetical.","dir":"long after, tired, almost kind","vo":true,"beat":"co2.08_one_breath","when":"after co4_03_danny_01"}
}
```
Reused after the flashes: `co1_03_danny_02` "There's three people in this.", `co1_03_zoe_02` "...Who's the tall one?"; in the rest: `co4_03_danny_01` "You can go first in the title."

### Stretch 3. One person

#### `co3.01_he_helps` · 2 min
**Goal** `co3_01_ui_02`. They come back up from the booth. The drum is no longer at the hoist. It stands **further on**: F (−14,−8.5), 31 m nearer to Home. **The tag is on top now, wiped clean, so that it can be read. The crank lies across it like a pen on a form.** The print of the hand is gone. 33 m are left to the ladder.
From here on he does it for them. `d_home_f` is held open by a figure with a stretched-out arm. The cone in the way has been put aside. Lamps point where they have to go. **Not one figure moves for two minutes** (both budgets off; the pair cannot know). Pairs will want to know why it is suddenly so easy. Now it can be read, if one stops.
**A and B** carry (`PairCarry`). **Main way** through the held door. **Side way** the rear corridor, where the light is already on. **Careful:** stop, and read. **Reckless:** be glad. **Hide:** not needed; all places open. **One alone:** the drum rolls ahead of you when you do not look, and waits at the door.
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

#### `co3.02_bedtime` · 6.5 min · chase 2: the slow kind, and the way up
**Goals** B `co3_02_ui_02`, A `co3_02_ui_03`, then `co3_02_ui_04`. **Place** Home; ladder and rope at F/C (−7,−29.6); the walkway over the open ceiling.
**Job 12.** **A** goes up, has the rope, a lamp and the view into twenty rooms without lids. **B** stays below with the drum, hooks it on. **Three pulls,** each 8 s, 1.4 m, noise .7. He is putting the house to bed: room by room, cover, pillow, lamp on, lamp off, 14 s a room. While he hums, a pull is not heard. Between pulls B must be somewhere else: `hide_home_hamper` 2 m, `hide_coats_19` 10 m, `hide_bed_14` 14 m, `hide_closet_14` 15 m.
**A's lamp** leads B with a spot on the floor: here, wait, not there. He sees the spot too. Still for longer than three seconds, and he comes to look at it. So it can also call him away.
**If B lies in a bed** (`hide_bed_*`), he comes to that bed as well. He tucks B in. He is thorough. He takes the second pillow away with him. (Not a catch, if B holds still for 6 s.)
**Only A sees room 2:** the double bed, and two people in it, tucked in to the chin, facing each other. Red hood, teal hair. Whether A tells is A's affair.
**The drum is up.** When B climbs, **somebody holds the ladder steady at the bottom.** He does not come after them. He holds it until both feet are off, as one does. Line `co3_02_*_04`, `_05`.
Here he does *not* help with the drum: it is loud, and it is bedtime. Pairs who have begun to count on him are wrong once.
**The way up, 60 s.** The walkway is 1.4 m wide, 80 m to the plant room: one behind the other, the drum between them on the grating. For twenty seconds, over the gallery, the street lies open below. The figures stand there in rows, **all faces turned up.** Nobody follows. In the plant room a chain hoist takes the last three metres (`chain_hoist`, exists). He has opened the hatch for them; a yellow rag lies on the sill, so that nobody hurts a hand.
**Main way** the three pulls. **Side way** B may go and look into room 2 from below: the bed is empty and warm. **Careful:** pull only while he hums. **Reckless:** three pulls in a row; it can work.
**Caught here:** put to bed, room 1, 6, 12 or 15, whichever is free and ≤ 40 m.
**One alone:** you haul from above; the Stand-in hooks on. Two pulls instead of three.

```json
{
"co3_02_ui_02": {"who":"ui","kind":"objective","text":"Hook it on. Then get out of the way.","vo":false,"beat":"co3.02_bedtime","when":"below"},
"co3_02_ui_03": {"who":"ui","kind":"objective","text":"Haul. Three pulls.","vo":false,"beat":"co3.02_bedtime","when":"above"},
"co3_02_ui_03_hint": {"who":"ui","kind":"objective_hint","text":"You can see over the walls. Your light shows {partner} where to go. He sees it too.","vo":false,"beat":"co3.02_bedtime"},
"co3_02_ui_04": {"who":"ui","kind":"objective","text":"Roof","vo":false,"beat":"co3.02_bedtime","when":"the drum is up"},
"co3_02_zoe_02": {"who":"zoe","text":"Wait. Wait. ...Now.","dir":"from above, whisper","vo":true,"beat":"co3.02_bedtime","when":"she is above, he is two rooms away"},
"co3_02_danny_02": {"who":"danny","text":"Stay. Stay. ...Okay, go.","dir":"from above, whisper","vo":true,"beat":"co3.02_bedtime","when":"he is above, Peeky is two rooms away"},
"co3_02_danny_04": {"who":"danny","text":"Thanks for holding it.","dir":"climbing, out of breath, speaking down","vo":true,"beat":"co3.02_bedtime","when":"he climbs last"},
"co3_02_zoe_04": {"who":"zoe","text":"...I'm up here.","dir":"right above him","vo":true,"beat":"co3.02_bedtime","when":"voice: always; he climbs last"},
"co3_02_zoe_05": {"who":"zoe","text":"Thanks for holding it.","dir":"climbing, out of breath, speaking down","vo":true,"beat":"co3.02_bedtime","when":"she climbs last"},
"co3_02_danny_05": {"who":"danny","text":"...Zo. I'm up here.","dir":"right above her","vo":true,"beat":"co3.02_bedtime","when":"voice: always; she climbs last"}
}
```
Reused: `co3_02_zoe_01` / `co3_02_danny_01` ("On three, or after three?" / "There's a difference?") before pull one; `co3_03_zoe_01` / `co3_03_danny_01` ("...Did you move?" / "...Did you?") on the walkway, when both have stopped.

#### `co3.04_who_sits` · 5 min · 03:30, grey in the east
**Goal** `co3_04_ui_04`. **Place** the sign deck. The winch stands across the edge, a drum with **an axle end on each side**. There is one crank.
1. Hang the drum in, together, the last time face to face. Crank on. Chair out over the edge. The plate.
2. **No question on the screen.** Prompts: chair `co3_04_ui_05`, winch `co3_04_ui_06`. Whoever sits, sits. He can get up again until the first half turn; then the harness is shut and the winch only goes one way. In the background the hatch stands open. Beside the letters two places lie dry.
3. The other winds. 50 s, a click with each half turn, 16 turns. **The one in the chair** faces the wall: plaster, rust, a dark window with the own reflection, and above, the edge getting smaller, with a head and an arm.
4. *Turn 6.* **The winder** hears steps on the gravel. Turning round is allowed; then the chair stops and the friend hangs there.
5. *Turn 7.* The crank gets light. Opposite, on the other side of the drum, at the other axle end, somebody has sat down. **He has brought his own crank.** Face to face, as with the drum. He keeps the rhythm. If the winder looks up, he nods. The winder's number: 1.
6. The winder lets go. **The chair goes on down at the same speed, without a jolt.** He is letting your friend go home. He wants it more than anybody.
7. *At the same moment, for the one in the chair:* over the edge a head leans out, hood or bob of the friend, very still. (The Stand-in.) The number says 0. "Are you looking at me?" "I'm at the crank." Then two outlines against the sky, winding in time.
8. Touchdown, G (10,24.8). Rope slack. Up there he wants to take the crank out of your hand, gently, and stops: there is red on his glove. (If yours is the cut hand; if not, only rain.) He looks at it for a while, folds the glove together, puts it away, and holds the other hand out to you.

**His hand** (`co3_06_ui_04` "Take his hand"). It needs a **fresh** press, never one that was still on the crank; 2 s in two stages one can feel: he closes his fingers; he turns to go. Let go at any time. **It decides nothing up here.** He leads you down through a building that is lit again: hatch, down the ladder he goes first and holds it, and offers the hand once more (a new press); the dead lift stands open and lit; doors on the ground floor; thirty metres of street, lamp after lamp, slow music. 75 s, hand in hand. Your friend out there sees two figures come, through the slits in the steel, and can honk, shout, throw the light on them. At every step you can let go; then the lamps go out behind you, he waits politely for ten seconds, and it is co3.05 from where you stand. **Only whoever is still holding on in front of the doors has decided.**
It can also be refused by walking away. He waits 10 s before he comes after.

**Two different things happen to two people in the same second, and each can only believe the other.**

**The other end of this place: nobody.** It needs an act of two. Whoever sits down at `letters_seat_a` or `_b` (`co3_04_ui_07`) sits: gravel under the shoes, the back against a sheet-metal letter, the rail behind it. If **both** sit there, 20 s, without a word on the screen, he comes across the gravel, asks for permission with a bow, and sits down in the chair himself: ending **None**. Whoever gets up before that has not decided anything.

| Situation | After | What happens |
|---|---|---|
| somebody sits in the chair, nobody winds | 60 s | he comes, bows, and winds. The beat goes on |
| nobody does anything, but both are there | | nothing. The night waits, it gets lighter, a bird begins. No clock decides for people who are talking |
| one of you has not touched anything for 60 s | | a blanket (1.7.1); the other one can sit down and be wound down by him |
| one partner dropped out | at once | the figure sits in the chair, straps on, looking straight ahead. You wind. You are the one who stays |
| both stand at the winch and somebody wants out of it | | get up, sit down, swap, as often as they like |

**Careful:** talks. **Reckless:** sits down first. **Side way:** the edge of the roof, `roof_edge`: from there one sees the car, small, with fogged windows.

```json
{
"co3_04_ui_04": {"who":"ui","kind":"objective","text":"One sits. One winds.","vo":false,"beat":"co3.04_who_sits"},
"co3_04_ui_05": {"who":"ui","text":"[{Interact}] Sit","vo":false,"beat":"co3.04_who_sits"},
"co3_04_ui_06": {"who":"ui","text":"[{Interact}] Wind","vo":false,"beat":"co3.04_who_sits"},
"co3_04_ui_07": {"who":"ui","text":"[{Interact}] Sit down for a minute","vo":false,"beat":"co3.04_who_sits","when":"at the two places beside the letters"},
"co3_04_danny_03": {"who":"danny","text":"You go.","dir":"means it, mostly","vo":true,"beat":"co3.04_who_sits","when":"40 s, nobody sits, neither talks"},
"co3_04_zoe_03": {"who":"zoe","text":"You go.","dir":"means it, mostly","vo":true,"beat":"co3.04_who_sits","when":"3 s after"},
"co3_04_danny_04": {"who":"danny","text":"Are you looking at me?","dir":"from the chair, calling up, thin","vo":true,"beat":"co3.04_who_sits","when":"he sits, turn 9"},
"co3_04_zoe_04": {"who":"zoe","text":"No. I'm at the crank.","dir":"honest, from behind the edge","vo":true,"beat":"co3.04_who_sits"},
"co3_04_zoe_05": {"who":"zoe","text":"Are you looking at me?","dir":"from the chair, calling up, thin","vo":true,"beat":"co3.04_who_sits","when":"she sits, turn 9"},
"co3_04_danny_05": {"who":"danny","text":"I can't. I'm winding.","dir":"honest, from behind the edge","vo":true,"beat":"co3.04_who_sits"}
}
```

#### `co3.05_out_there_in_there` · 5 min · save
**Goals** out `co3_05_ui_01`, in `co3_05_ui_02`. The longest time apart. Both hear each other as before; the characters' phones work.

**Outside, A.** Wet asphalt, one lamp, frogs. For the first time tonight there is nothing here. The number is 0. A looks up: **over the edge of the roof the head still leans out.** "I'm on the stairs." "Then who's up there?" Key on the front tire, trunk, bar, jack, 14 m from the doors. The front of this night is steel **with viewing slits** at .4 to 1.8 m (a mesh of this mode only; in the solo night the steel must hide the glass and the chain).
**A is the lookout.** *He lights the lamps as he goes.* From inside one sees one lamp at a time; from out here, through the slits and the right entrance window, one sees **the depth of the street and the gallery over it: a glow, and where it grows.** A knows where he is, B knows what the way looks like, and only together is it a map.
- **Headlights:** two flashes are a word: *wait*. Left on, they reach through the slits to the fountain, 30 m; figures in light stand still. Peeky does not care.
- **Horn** (hold, noise 1.0 at `d_main`): he stops, looks up and goes to the front. That is away from the friend, or right to where the friend is about to arrive.
- **Bar on the chain:** four blows, 1.5 s each, each as loud as the horn. Chain off. Then both glass leaves are pulled open and wedged with the bar: the way is free up to the steel.
- **The car.** It starts at once. Nobody forbids it. No objective mentions it.

*When to be loud is the whole game out here.*

**Inside, B.** Takes the crank off the winch (forgotten: it hangs at the info desk, he puts things back) and goes down alone: hatch, plant, `ladder_exit`, exit corridor, 167 m, 64 s if nothing were there. He is on this way, and there is nobody to pass him on to. The whole night taught *look at him together*. That is gone. What helps: lamps, hiding, slow steps behind his back, and somebody out there who sees more.
**He undoes the way:** all lights he sees to lead towards Home, warm, one after the other. The way to the doors is the dark one. *Light is his way, the dark is yours.* Two figures get up from under dust sheets when passed the second time; the vacuum crosses once; thirty wind-up monkeys stand at the street end of the escalator.
**Main way** exit corridor, gallery, stopped escalator. **Side way** the west stairs: 50 m more, dark throughout, nobody there. **Careful:** wait for two flashes. **Reckless:** run, let A hold him with the horn.
**Hide:** `hide_locker_sec`, `hide_wc_f`, `hide_cart_f`, `hide_cart_g`, `hide_info`, `hide_photo_booth`; from any point of the way at least two within 15 m.
**Caught, B:** he sits B down in the right entrance window (`w_ent_r`, a chair at G (4.6,23.2), five metres from the doors), song as always. Nobody gets through that glass, it is laminated; three blows with the bar leave a white star. But A stands a metre away from the friend and sees all of it. A can still get B out: horn or bar, and he puts down the comb and goes to look what that is. B gets up by himself.
**Ends** when the chain is off, the leaves are wedged **and** B stands at `shutter_shaft`. Whoever is first waits usefully: A lights and listens; B starts winding (the turns count).
**Car, A:** one held key (`co3_05_ui_05`), one rail, 12 s to the lot line z 58: belt chime, wipers, the mall in the mirror. Let go at any time and it rolls out and stands; hold again and it goes on; get out, and one is 20 m further from the doors. **Past the line: ending One.**

```json
{
"co3_05_ui_01": {"who":"ui","kind":"objective","text":"Bar. Jack. Doors.","vo":false,"beat":"co3.05_out_there_in_there","when":"outside"},
"co3_05_ui_02": {"who":"ui","kind":"objective","text":"Down. Front doors.","vo":false,"beat":"co3.05_out_there_in_there","when":"inside"},
"co3_05_ui_01_hint": {"who":"ui","kind":"objective_hint","text":"The key is on the front tire. He can hear the horn.","vo":false,"beat":"co3.05_out_there_in_there"},
"co3_05_ui_02_hint": {"who":"ui","kind":"objective_hint","text":"Plant room, ladder, exit corridor. Bring the crank.","vo":false,"beat":"co3.05_out_there_in_there"},
"co3_05_ui_03": {"who":"ui","text":"[{Interact}] Horn","vo":false,"beat":"co3.05_out_there_in_there"},
"co3_05_ui_04": {"who":"ui","text":"[{Flashlight}] Headlights","vo":false,"beat":"co3.05_out_there_in_there"},
"co3_05_ui_05": {"who":"ui","text":"[{Interact}] Drive","vo":false,"beat":"co3.05_out_there_in_there","when":"in the car, key turned"},
"co3_05_danny_01": {"who":"danny","text":"I'm outside. I'm outside! ...I'm outside.","dir":"joy, then he looks up at the roof","vo":true,"beat":"co3.05_out_there_in_there","when":"he landed"},
"co3_05_zoe_01": {"who":"zoe","text":"Okay. Okay. Key, trunk, bar, jack.","dir":"talking her hands into working","vo":true,"beat":"co3.05_out_there_in_there","when":"she landed"},
"co3_05_zoe_02": {"who":"zoe","text":"I'm on the stairs.","dir":"on the phone, walking","vo":true,"beat":"co3.05_out_there_in_there","when":"she is inside, he looks up at the roof"},
"co3_05_danny_02": {"who":"danny","text":"Then who's up there?","dir":"looking up, rain in his face","vo":true,"beat":"co3.05_out_there_in_there","when":"he is outside"},
"co3_05_danny_03": {"who":"danny","text":"I'm on the stairs.","dir":"on the phone, walking","vo":true,"beat":"co3.05_out_there_in_there","when":"he is inside, she looks up at the roof"},
"co3_05_zoe_03": {"who":"zoe","text":"Then who's up there?","dir":"looking up, not raising her voice","vo":true,"beat":"co3.05_out_there_in_there","when":"she is outside"}
}
```

#### `co3.06_forty_two` · 4.5 min · chase 3, without a step
**Goals** in `co3_06_ui_01`, out `co3_06_ui_02`. **Place** both sides of the steel, `d_main` G (0,24).
**Job 14.**
1. First forty turns slack, as always; 29 s. **At forty-two a hand's width of light under the steel, and in it the other's shoes.** A pushes the jack in at (1.2,24.2).
2. From now on nobody can turn anything back: he pulls the crank back, the jack holds. **What one wins, the other holds.** That is the answer to the crank that beat four hands at 21:50. It never was about strength. It needed somebody on the other side.
3. **Twelve strokes,** 2.5 cm each, from 10 to 40 cm. Every third stroke needs three turns from inside. He takes back turns (1.2.10), never strokes.
4. **A lies flat for it, a cheek on the wet asphalt,** eye 12 cm above the ground. He has come and stands three metres behind B, and every second stroke shows A one more piece of him: at 15 cm two yellow shoes, side by side; at 20 the knees; at 22 folded hands; at 25 the collar; at 30 the face, looking back.
5. *Stroke 6.* **A pair of arms comes out under the steel, palms up.** A takes the hands. "Got your hands." "I'm still winding." The crank has not stopped for a second. They are cold, light as a clothes stand, and they close. **6 s** they hold on, politely, and he takes a step; a look at him, and they open.
6. Twelve strokes. Now **B lies down on the back, head to the steel, arms out to the friend** ([Interact] `co3_06_ui_03`), and can look at him past the own feet.
7. **Two pairs of arms, side by side, palms up.** The same sleeves. Whatever he has put on you tonight, bands, gloves, both have it. `[Hand]` on each. "Which one's you? Left?" "Left from me or from you?" "Just squeeze!" **Only the hands tell:** the right one squeezes, trembles, is warm and wet, and its breath stands on the cold steel above it; a ping comes from it. A held hand can be let go.
   - *The right one:* a person's weight. Hold [Interact]: B slides 25 cm a second.
   - *The wrong one:* as in step 5. **Never an ending, never a catch.**
8. For the last second he is at the edge himself. Two white gloves take hold of the steel from inside, **and lift it by a hand's width**, so that the backpack does not catch.
9. Both are out. He lets it down, slowly, without a bang. Yellow shoes in the gap; then no gap.

**The rule of this beat is a state of its own, `Held`. The players feel it in one sentence each:**

| Who looks at him | He |
|---|---|
| **both** | stands. B slides, if A holds the hand |
| **one** | comes, .3 m/s, one audible step at a time, 10 s for three metres. So A has time to look down and choose a hand while B alone holds him; then A must look up |
| **nobody** | works: he kneels down and draws B back in by the ankles, .25 m/s, carefully |

A look counts on **any visible part** of him: for A the strip under the steel, for B, on the back, the shoes past the own shoes. When he reaches B: the song, in the entrance window (co3.05); the jack stays where it is; again from step 6. No limit, no reload.
**His hand:** at step 4 he holds it out once more, to B, behind the back; it is seen by A before it is seen by B. A fresh press, not while a hand is on the crank, two stages, 4 s, can be let go: ending *One*.
**Careful:** take turns, "I have him". **Reckless:** B lies down at stroke 6 when the first arms come out. It works, if they are quick. **Hide:** `hide_info`, `hide_cart_g`. Outside nobody needs to.
**One alone,** inside: you wind, and whenever you do not look the jack works out there. At twelve strokes two porcelain hands reach *in* under the steel, palms up, and wait. If you lie down and take them, they pull, **whenever you look away from them**. You have to look at him.
**One alone,** outside (the friend dropped out in this beat): the other side is wound whenever you do not look. One pair of arms comes out. It is cold. It has your friend's sleeves.

```json
{
"co3_06_ui_01": {"who":"ui","kind":"objective","text":"Wind","vo":false,"beat":"co3.06_forty_two","when":"inside"},
"co3_06_ui_02": {"who":"ui","kind":"objective","text":"Jack. Twelve strokes.","vo":false,"beat":"co3.06_forty_two","when":"outside"},
"co3_06_ui_02_hint": {"who":"ui","kind":"objective_hint","text":"Under the edge. What {partner} winds, you hold.","vo":false,"beat":"co3.06_forty_two"},
"co3_06_ui_03": {"who":"ui","text":"[{Interact}] Lie down","vo":false,"beat":"co3.06_forty_two"},
"co3_06_ui_04": {"who":"ui","text":"[{Interact}] Take his hand","vo":false,"beat":"co3.06_forty_two"},
"co3_06_danny_01": {"who":"danny","text":"There's two of you under here.","dir":"on his knees, water in his sleeves","vo":true,"beat":"co3.06_forty_two","when":"he is outside, twelve strokes are done"},
"co3_06_zoe_01": {"who":"zoe","text":"There's two of you under here.","dir":"on her knees, disbelief","vo":true,"beat":"co3.06_forty_two","when":"she is outside, twelve strokes are done"},
"co3_06_danny_02": {"who":"danny","text":"Which one's you? Left?","dir":"on his stomach, between two pairs of hands","vo":true,"beat":"co3.06_forty_two","when":"he is outside"},
"co3_06_danny_03": {"who":"danny","text":"Just squeeze! Squeeze!","dir":"giving up on words","vo":true,"beat":"co3.06_forty_two","when":"he is outside, after the question"},
"co3_06_zoe_02": {"who":"zoe","text":"Which one's you? Left?","dir":"on her stomach, between two pairs of hands","vo":true,"beat":"co3.06_forty_two","when":"she is outside"},
"co3_06_zoe_03": {"who":"zoe","text":"Just squeeze! Squeeze!","dir":"giving up on words","vo":true,"beat":"co3.06_forty_two","when":"she is outside, after the question"},
"co3_06_danny_04": {"who":"danny","text":"Left from me or from you?","dir":"flat on his back, steel over his forehead, and he hears how stupid it is","vo":true,"beat":"co3.06_forty_two","when":"he is inside"},
"co3_06_zoe_04": {"who":"zoe","text":"Left from me or from you?","dir":"flat on her back, steel over her forehead, and she hears how stupid it is","vo":true,"beat":"co3.06_forty_two","when":"she is inside"},
"co3_06_danny_05": {"who":"danny","text":"Look at him, not at me. I've got your hands.","dir":"steady for the first time tonight","vo":true,"beat":"co3.06_forty_two","when":"he holds the right hand"},
"co3_06_zoe_05": {"who":"zoe","text":"Keep looking at him. I've got you.","dir":"steady, low","vo":true,"beat":"co3.06_forty_two","when":"she holds the right hand"},
"co3_06_danny_06": {"who":"danny","text":"Got your hands. Come on!","dir":"joy, pulling","vo":true,"beat":"co3.06_forty_two","when":"he is outside, the first pair of arms"},
"co3_06_zoe_06": {"who":"zoe","text":"I'm still winding.","dir":"from inside, the crank does not stop","vo":true,"beat":"co3.06_forty_two","when":"she is inside"},
"co3_06_zoe_07": {"who":"zoe","text":"I've got your hands!","dir":"joy, pulling","vo":true,"beat":"co3.06_forty_two","when":"she is outside, the first pair of arms"},
"co3_06_danny_07": {"who":"danny","text":"...I'm still winding.","dir":"from inside, the crank does not stop","vo":true,"beat":"co3.06_forty_two","when":"he is inside"}
}
```

#### `co3.07_ending` · 2.5 min
**Three. Only what hands do decides.** They stand in `StreamingAssets/endings.json` beside the five of the solo night, in a block of their own, `coop`, with the same grammar, the same evaluator and the same sweep (`tools/story/simulate.py --check`). Four facts, no numbers:

| Fact | Set by |
|---|---|
| `car_past_line` | co3.05: the car crosses z 58 while the other body is not outside |
| `stayed` | co3.04 or co3.06: his hand is held in front of the doors (z > 20 in `entrance`), both stages done |
| `both_outside` | both bodies have their feet in `forecourt`, whoever moved them. The Stand-in's body counts as the friend's |
| `he_sat` | co3.04: both sat beside the letters for 20 s, he sat down in the chair |

```json
{
"coop": {
 "variables": {"car_past_line": {"type":"bool","default":false}, "stayed": {"type":"bool","default":false}, "both_outside": {"type":"bool","default":false}, "he_sat": {"type":"bool","default":false}},
 "endings": [
  {"id":"end.co_none","order":1,"window":"co3.04_who_sits","when":"he_sat","scene":"end.co_none","epilogue":"after","title":"ui_ending_co_none","filmed_by":"ui_filmed_by_co_none","menu":"two_letters"},
  {"id":"end.co_one","order":2,"window":"co3.04_who_sits","when":"car_past_line or stayed","scene":"end.co_one","epilogue":"after","title":"ui_ending_co_one","filmed_by":"ui_filmed_by_co_one","menu":"one_phone"},
  {"id":"end.co_two","order":3,"window":"co3.06_forty_two","when":"both_outside","scene":"end.co_two","epilogue":"after","title":"ui_ending_co_two","filmed_by":"ui_filmed_by_co_two","menu":"two_phones"}
 ]
}
}
```
`window` is the first beat in which the ending can be reached; the host asks on every step from there on, first match wins, then it is fixed. Never part of a condition: caught how often, who took over whom, time, difficulty, voice, dropping out. *One* always needs somebody to hold something down on purpose, 12 s or 75 s or 4 s, and can be let go of until the last moment. **Nobody can be kept here either:** whoever is outside has the car, whoever is inside has a hand to take, or the arms of the figure. The save before co3.05 stays after every ending, so both can go back the same evening.

**Two.** They lie on the asphalt until somebody gets up; the game waits. In the car, grey light, both windows fogged. Whoever wears white gloves pulls them off: it takes a while. Underneath is a hand, and a plaster. They clap once, on three, for the sound. **No second clap.** Two phones, `1 watching you` on each. Zoe closes hers; Danny's falls to 0. They look at each other. "I wish we'd never done this." "You said 'we.'" The car starts. In the mirror the front of the mall; one lit window.
*Filmed by /* `DANNY AND ZOE`.

**One.** *Outside:* the road. In the mirror a lit window, and somebody in it, waving, left hand, right hand, left. Then the upload: "I wish I'd never done this", first take, second take, louder and happier. Title `co4_03_ui_06`: **I SPENT 24 HOURS IN A DEAD MALL (ALONE)**. The count does not go to 0. It says 1. The other phone is still on in there. *Inside:* he is glad. He winds up the shutter alone, all 140, without effort, so that there is light. He shows you to the place beside the doors. He turns your chin a little to the left. You watch the car.
*If the one inside took his hand:* the same, except that the car stands there the whole time with its lights on, and the one outside may honk. After 60 s the steel comes down softly.
Both sides run at the same time; nobody sits in front of a black screen. *Filmed by /* the name of the one who stayed.

**None.** He sits in the chair, hands on his knees, looks once over at the two and lets himself down by the rope, hand under hand, without a sound. Below he folds the rope, walks to the car, takes the key from the tire, looks at it, puts it back. Then he sits down **on the passenger seat** and fastens his belt. *Click.* There was one place up here. Now there are two.
**The picture:** the two on the gravel, inside the rail, shoulder to shoulder, backs against the letters, one blanket. It gets light. Between L and D one sees the parking lot and a small car with fogged windows. A bird. `1 watching you`, both. "I wish I'd never done this." "We. Say 'we.'" "...He put his belt on."
Nobody in this picture is near an edge, and nobody looks down. They are waiting for somebody to come, and somebody will.
*Filmed by /* `THE PASSENGER`.

**With a dropped-out friend** the same three with **one** rule: the count is 0, the friend's place is taken by the figure, and where the friend would answer, nobody answers. *Two:* two porcelain hands pull you out. They are very careful. In the car the figure sits beside you; its belt clicks. "I wish we'd never done this." Three seconds. You start the car. No line mocks the missing one.

"I wish I'd never done this" is said once in each, as in every ending of this game, and gets a different answer.
**What the menu keeps** (as `09`, 5): after *Two* two phones on the bench in front of the window, both dark; after *One* one phone, on; after *None* the last two letters of the sign, L and D, reflected in the glass.

```json
{
"co3_07_zoe_01": {"who":"zoe","text":"I wish we'd never done this.","dir":"to the windshield, empty, honest","vo":true,"beat":"co3.07_ending","when":"Two"},
"co3_07_danny_01": {"who":"danny","text":"You said \"we.\"","dir":"small, the first real smile","vo":true,"beat":"co3.07_ending","when":"Two"},
"co3_07_zoe_02": {"who":"zoe","text":"Don't put that in.","dir":"starting the car","vo":true,"beat":"co3.07_ending","when":"Two"},
"co3_07_danny_02": {"who":"danny","text":"I wish I'd never done this. ...No. Again. I wish I'd NEVER done this!","dir":"first take true, second take for the camera","vo":true,"beat":"co3.07_ending","when":"One, he is outside"},
"co3_07_zoe_03": {"who":"zoe","text":"I wish I'd never done this. ...Too sad. I wish I'd never DONE this!","dir":"first take true, second take for the camera","vo":true,"beat":"co3.07_ending","when":"One, she is outside"},
"co3_07_danny_03": {"who":"danny","text":"I wish I'd never done this.","dir":"back against a big letter, blanket up to the chin, first light","vo":true,"beat":"co3.07_ending","when":"None"},
"co3_07_zoe_04": {"who":"zoe","text":"We. Say \"we.\"","dir":"not looking at him","vo":true,"beat":"co3.07_ending","when":"None"},
"co3_07_danny_04": {"who":"danny","text":"...He put his belt on.","dir":"looking through the gap between two letters","vo":true,"beat":"co3.07_ending","when":"None"},
"ui_filmed_by_co_two": {"who":"ui","text":"Filmed by\nDANNY AND ZOE","vo":false,"beat":"co3.07_ending","when":"Two"},
"ui_filmed_by_co_one": {"who":"ui","text":"Filmed by\n{left}","vo":false,"beat":"co3.07_ending","when":"One; {left} = name of the one who stayed, capitals"},
"ui_filmed_by_co_none": {"who":"ui","text":"Filmed by\nTHE PASSENGER","vo":false,"beat":"co3.07_ending","when":"None"},
"ui_ending_co_two": {"who":"ui","text":"Two","vo":false,"beat":"co3.07_ending"},
"ui_ending_co_one": {"who":"ui","text":"One","vo":false,"beat":"co3.07_ending"},
"ui_ending_co_none": {"who":"ui","text":"None","vo":false,"beat":"co3.07_ending"}
}
```
Reused in *One*: `co4_03_ui_06`, `co4_03_danny_03`, `co4_03_zoe_03`.

#### `co3.08_the_other_tape` · 3.5 min · after every ending
Each player alone, at the evidence player of `ep.01` (exists). Two officers, voices only. The mall's own recordings are erased. What is left is the two phones.
**The tape is not your own.** Each one sees **the friend, at four real moments of this night at which one was not there**, 10 s each, replayed from `Footage`, seen from 2.70 m. Never invented, never cut to hurt: no moment in which the friend failed is chosen before one in which he came. Recorded are four bodies (both players, him, the nearest figure or Stand-in) at 10 Hz and the lamps of the room as bits: about 10 KB a clip, at most 60 KB a night. What was not recorded is not shown. Order of choice, first four that happened:

| # | Moment | Trigger that stored it |
|---|---|---|
| 1 | the friend running toward you while you sat in a shop window or a bed | caught, friend's distance falling for 5 s |
| 2 | the friend turning round on the stairs and taking him over | To(you) became To(friend), co2.07 first |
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
- Every hunt of this night has at least two free places within 15 m of the work; the one gap left is the food court (wish 5).

**Being caught: he does not kill you, he finishes you.** `17` says it for the whole game: *the kindness is the torture.* For two it has a witness.

**1. The song.** He takes you by the shoulders and **puts you into a place** near by, at most 40 m from your friend: a shop window, a bed, a chair at a laid table, a row (`PutPlaces`, 14 spots, 2.3). Lamp on. He hums while he makes you ready: the song is the clock (100 / 75 / 50 s; it slows down toward the end).

| Who | Can do |
|---|---|
| the caught one | move the eyes. **Look at him:** he stays, pleased, and adjusts a collar. That keeps him busy. **Close the eyes** ([Crouch] hold): he leaves after 4 s, and nobody knows where to. **Knock** ([Interact]): the friend hears where |
| the friend | [Hand], 2 s, within 2.6 m, then 4 s of peace for both. Film him: he holds still for the shot, once, 8 s at most |
| he | returns every 20 s until the song ends |

**2. The mark.** When half of the song is over, he finishes one thing on you. It stays **for the rest of the night, on both screens**, and it is set even if your friend comes ten seconds later:

| Time | He | What it does |
|---|---|---|
| first | takes the band off your wrist and puts it on the other one, straight | from now on the band says nothing any more. Pairs who had noticed the Stand-in's wrist have just lost their only clue |
| second | pulls white gloves over your hands, finger by finger. If the palm is cut, a red spot comes through | in every dark place your hands are his. In co3.06 they are exactly the hands beside them |
| third | a yellow thread, one stitch, at the corner of the mouth. One hears it. One does not see it | **you cannot see it, your friend can.** "What did he do to your face?" A mirror and the photo strip show it too |

**3. The song is over, the friend is free.** Then comes the piece of work that belongs to this place (`17`, 2), in its short form: the hug in the open (1), the tape measure in Bellamy's (2), the arm that does not fit the pose (4, store), the hands at the ankles (6, furniture). First time 5 to 9 s, own eyes, skippable after 2 s; later 1.5 s. The friend hears it and sees the lamp go out. You wake up at the last rest place (camp, chapel, booth, bed 14, entrance window) under a blanket, and one leg of work has been put back (at most twice in one beat; after that the work stays). **No reload. The friend's night goes on.**
**4. Both caught, or caught with nobody left:** the full scene, each their own; the last picture becomes the thumbnail with a joke for a title, and under it `2 views` (alone `1 view`). Then both wake up at the last rest place, back to back, one blanket. It covers only one of them. One leg of work goes back. No reload here either: marks, cuts and the clock stay.
- Never in this night: a blade or a needle near wrists or veins, a wound somebody gives himself, a mark that cannot be laughed at the next evening. *Blood: Reduced* cuts before the sound.
- Figures hold a sleeve only. Friend pulls, 1 s. Alone: pull free yourself, 3 s, noise.

```json
{
"co_tuck_danny_01": {"who":"danny","text":"He moved my band. He made it neat.","dir":"looking at his wrist, half a laugh, no fun in it","vo":true,"beat":"sys","when":"he has the first mark, 4 s after he is free"},
"co_tuck_zoe_01": {"who":"zoe","text":"He put my band on the other side. It's straighter.","dir":"flat, turning her hand in the light","vo":true,"beat":"sys","when":"she has the first mark, 4 s after she is free"},
"co_tuck_danny_02": {"who":"danny","text":"They fit. That's what I don't like. They fit.","dir":"flexing white fingers","vo":true,"beat":"sys","when":"he has the second mark"},
"co_tuck_zoe_02": {"who":"zoe","text":"They don't come off.","dir":"pulling at a white glove, practical, too fast","vo":true,"beat":"sys","when":"she has the second mark"},
"co_tuck_danny_03": {"who":"danny","text":"What did he do to your face?","dir":"light on her, very quiet","vo":true,"beat":"sys","when":"she has the third mark and he sees her within 3 m"},
"co_tuck_zoe_03": {"who":"zoe","text":"Don't touch your mouth. Just... don't touch it.","dir":"light on him, very calm","vo":true,"beat":"sys","when":"he has the third mark and she sees him within 3 m"}
}
```

**Three chases, three rules:** co2.07 *turn round for somebody* · co3.02 *hear where he is, trust a spot of light* · co3.06 *both keep looking*.

---

## 1.7 Dropping out, coming back, and why nobody can lock the other out

### 1.7.1 The timeline of a lost connection

| Time | What happens |
|---|---|
| .5 s without a word from the friend's machine | the friend is **absent**, at once: stands still, eyes open, untouchable, has no eyes (number, him, figures). If he was going for that friend, he lets go and takes a step back. **Nobody is caught by a line** |
| to 15 s | the line on the screen, honest: `co_partner_lost`. Nobody at all can be caught in this time. Both machines try again by themselves (exists: `RejoinGrace` 15 s) |
| 15 s | the friend's body becomes the **Stand-in**, on the spot. `co_partner_left`. The one who is left plays on, whether host or guest (exists: `GoSolo`) |
| after | it **follows**: whenever you do not look, it is a little nearer; never closer than 2 m, never further than 25 m; always where the next job needs a second pair of hands. It does that half at half pace, whenever nobody looks at it |
| | he hunts as before, at Viewer speed. No work goes back while you are alone |
| on the roof and at the doors | **the figure in your friend's clothes sits down in the chair and goes home. You are the one who stays inside** (co3.04 to co3.06). Two white hands reach in for you under the steel |
| end of a stretch | question, once: `co_wait_or_go` or `co_wait_or_go_guest`. Going on is always possible |
| friend is back | same seat (token): wakes up **inside the figure, wherever it stands now**, at once, at this step of this beat. Sees white hands become the own. You hear them breathe in. If he holds the figure at that moment, he puts it down first. If the figure is being looked at, you see it: that is the best thing that can happen |

**The host has gone.** Today the guest's machine gives up after 15 s and closes the line; the old code is worth nothing then. New:
- The guest plays on from the last `CoopState` (it has had one every second) as the owner of the night. `co_wait_or_go_guest`: *"When {partner} opens the game again, you'll find each other."* The machine keeps knocking at the old address, quietly, every 10 s.
- When the host opens *Continue*, his room comes up at the same address, hears the knock, **takes the guest's state** (it is further) and is host again. Roles stay.
- If the address has changed or the two want it now: `co_open_again` "Open the room again" on the guest's side, with a new code.
- "The code still works." is said only on a machine that is really hosting.

**Two nights, one save.** `coop.sav` lies on both machines and carries `runId`, beat, step, time played, role and token. One file per `runId`. If the two machines hold different states of one night, the lobby shows both, with beat name and minutes, and suggests the further one: `co_two_nights`. Either can host. The missing friend may be a new person: the token is asked only while a run is live.

**Away from the keyboard:** no input for 60 s and no scene: he looks after them. A blanket round the shoulders, no catch, no hunt; the rule of 1.7.2 works for their half; their eyes do not count. First input: blanket off. **In the menu** the mall does not wait (`co_paused`, exists); 60 s of menu count as away.

### 1.7.2 A friend who will not
Each job has a **patience**: seconds in which one player holds his half and the other's half stays empty. At 90 s **a shop figure** comes, any of them, never the double (the friend is right there), and does it at half pace, whenever nobody looks at it. The next time in this night 50 s, then 20 s. Every real step of help gives 10 s back. The friend can take over from it at any time.
**From then on only the eyes of the one who holds the other half stop it.** Whoever will not help cannot stare the help to a standstill either.

### 1.7.3 Rules that make a lock-out impossible

| # | Rule |
|---|---|
| L1 | Every job works alone (last column of 1.4) |
| L2 | Patience: 90, 50, 20 s, then a figure; then only the working player's eyes stop it |
| L3 | A carried thing moves toward the goal at 40% pace at least, also when the other one stands still or pulls. Alone the drum rolls only toward the goal |
| L4 | Key things (crank, pin, straps, drum) belong to nobody. Without a step of the job for 90 s they go back to their place, **wherever they are held**; putting down and picking up again does not start the 90 s anew. After that whoever let it lapse can take the thing again only after having done one step of the job; the other player, or the figure, can take it at once. The clock stands still while he is near: fear is not refusal |
| L5 | Work goes back at most one leg at a time: once in the night by him, only when nobody is at it (co2.04), and at most twice in a beat by being caught; never by a player's hand. (The two shutter scenes, co1.06 and co3.06, are staged and cannot be lost) |
| L6 | One player's catch never reloads the other, and never the night |
| L7 | No player can shut, bar or fold anything behind him: grilles, hatches and ladders stay as they are once open |
| L8 | Bodies do not block: after .5 s of contact they pass through |
| L9 | A beat ends when *its work* is done or its time is up; nobody has to stand anywhere together. The late one gets the goal of the next beat and a door that he holds open |
| L10 | Skipping, menu, voting and difficulty need no agreement that could be refused for ever: a scene lasts 75 s at most |
| L11 | In stretch 3 each can end the night alone, from anywhere: outside there is a car, inside there is his hand, or the figure's arms. *Two* needs two people who want it; nothing else does |

### 1.7.4 What a frightened or a hostile friend can do
**Frightened first,** because they are ten times as many. [Hand] works everywhere, not only in the store: take it, and be led. The led one may **close the eyes** ([Crouch] hold): then his look does not count for anybody, he cannot make a mistake, and he hears everything. Whoever leads cannot run. If somebody freezes, the figure comes and does the work quietly out of sight, and nothing on the screen says so.
**Hostile:** slow you down, make noise, send him to you, refuse everything, drive away. Driving away ends the night as *One* for both; that is the point of the car, and the save before it stays. He can never cost you the save, a finished stretch, or an ending of your own.

### 1.7.5 Texts

```json
{
"co_partner_lost": {"who":"ui","text":"Lost the connection to {partner}. Trying to get it back.","vo":false,"beat":"sys"},
"co_partner_away": {"who":"ui","text":"{partner} hasn't touched anything for a minute.","vo":false,"beat":"sys"},
"co_wait_or_go": {"who":"ui","text":"{partner} isn't connected. The code still works.","vo":false,"beat":"sys"},
"co_wait_or_go_guest": {"who":"ui","text":"{partner} isn't connected. When {partner} opens the game again, you'll find each other.","vo":false,"beat":"sys"},
"co_open_again": {"who":"ui","text":"Open the room again","vo":false,"beat":"sys"},
"co_two_nights": {"who":"ui","text":"You two have two versions of this night. This one is further along.","vo":false,"beat":"sys"},
"co_sys_ui_08": {"who":"ui","text":"REC","vo":false,"beat":"sys","when":"beside the number, while the friend films and has you in the picture"},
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
`coop_proof2.py` (scratchpad, 170 lines; port it as an edit-mode test, 2.4) plays one player who wants to finish against a partner who may do **anything** the rules allow, every 10 s: help, idle, stare at the helper, stand still with the thing in his hands, pull the wrong way, carry the key thing away, hold it right beside the work, put it down and pick it up again, roll the drum back, get caught, leave, come back. Work goes back three times in a job, the most the rules allow (once by him, twice by being caught). It then asks for the longest possible time. The first version of this proof was too kind: it knew neither staring nor standing still nor holding nearby, and **all three were real lock-outs** in the rules it had blessed.

| Model | States | Result |
|---|---|---|
| any job of 2, 3, 4, 6 steps, in two places | 73,847 / 129,198 / 191,748 / 328,337 | always finished. Worst case 11:10 / 13:00 / 14:50 / 18:30 min against a partner who does nothing else all night |
| the same, carrying | up to 341,255 | the same times |
| the same, player just caught | up to 344,680 | at most 1:20 min later, 19:50 in all |
| without "only the working player's eyes" (L2) | | **lock-out:** stare at the helper |
| without "40% also when standing still" (L3) | | **lock-out:** hold the drum and stand |
| without "wherever they are held" (L4) | | **lock-out:** hold the crank beside the wheel |
| without "does not start anew", without "after one step" (L4) | | no lock-out, but 41:50 min instead of 12:30 |
| without "of the job, done by himself" (L4): the figure's work gives it back too | | no lock-out, but 22:20 instead of 12:30 |
| without "rolls only toward the goal" (L3) | | no difference in the model. Kept, it is one line |
| the end, one player who just wants to go home | 24 | at most 2 min, whatever the other one does |
| the end, one player who wants *Two* | 33 | can be refused for ever, and should be: *Two* needs two |
| the end, both free | 1,927 | 0 states without a way to an ending; all three can be reached |
| the pair of eyes, all sequences of seven looks | 114,688 steps | both look: he always stands. One stops: always the head first. Both stop in time: always back to work |

The model is coarse (10 s ticks, no geometry). It proves the rules, not their implementation.

---

## 1.8 What only one of them knows

| Beat | One knows | The other knows | What they will say |
|---|---|---|---|
| co1.05 | what walks behind the seeker | hangers | "He's RIGHT THERE." "Where?" |
| co1.06 | how it feels to be combed | how it looks from the street | "Look at me. Not at him. At ME." |
| co1.07 | what goes up over the wall of room 1 | that the friend flinched | "Why are you shaking?" |
| co2.01 | that his button works | that it goes dark now | "Press it again" |
| co2.02 | which hand he holds | the same | "I'm holding your hand." |
| co2.04 | what is behind you | what is behind me | "Keep walking." |
| co2.05 | who stands on the glass | that he is being watched | "Don't turn around." |
| co2.06 | who sits in the cab | how heavy it is | "Heavier than it was." |
| co2.07 | that he is coming down | that the friend has stopped running | "Turn round. Turn ROUND." |
| co3.02 | who lies in room 2 | how it sounds down there | "Why did you stop talking?" |
| co3.04 | who winds with him | who looks over the edge | "Are you looking at me?" |
| co3.05 | where the light grows | what the way looks like | "Then who's up there?" |
| co3.06 | which hands he has | whether his are being held | "Got your hands." "I'm still winding." |
| co3.08 | what the friend did | what I did | the rest of the evening |

**For streamers:** two halves of one night. Whoever watches only one channel has seen half and cannot know it.
**Second time:** change seats. Half of the moments exist on one side only. The echo of the clap, the twentieth lamp, "TWO TO LIFT", the band on the other wrist, the yellow on the strip: he was in every job, and he was never against you.

---

# 2. The code, file by file

Paths under `game/Assets/OneWatching/`. "Lines" are today's lines. **There is no co-op chapter in the code today:** the mode plays the solo story with a partner in it, `Beats.CoopStart` points to a beat that does not exist. So almost nothing of the *acts* has to be torn out of code; it is lines, constants and three rules that go. The transport, seats, gates and smoothing are good and stay.

## 2.1 The old "Collab" (02, section 8), act by act

| Old beat | Verdict | Where it lives now |
|---|---|---|
| `co1.01_who_goes_first` | **changed** | quarrel, bands, clap: co1.01 in the car |
| `co1.02_challenge_night` | **stays**, moved, shorter | co1.04: be a mannequin |
| `co1.03_one_booth` | **split** | booth picture co1.04, shared breath co2.08 |
| `co2.01_bait_and_switch` | **changed** | the rule itself: co1.06, co2.05, co2.07. No fuse cart |
| `co2.02_two_versions` | **goes** | the game would lie to one of them. What is left of it, honest: the ribbed lid co2.03 |
| `co2.03_watch_my_back` | **changed** | co2.04, each sees what is behind the other |
| `co3.01_control_room` | **goes** | solo has it (c4.05); the view from above moves to co3.02, the lookout to co3.05 |
| `co3.02_two_hands` | **goes** as a job | the engine is the solo night's; "On three, or after three?" stays, co3.02 |
| `co3.03_double_pose` | **changed** | *neither may look away* co3.06 |
| `co3.04_clap_for_her` | **goes** | gives away tape 6 |
| `co4.01_tandem` | **goes** | scooter stays a solo toy; two of its lines become barks in co2.07 |
| `co4.02_what_she_got` | **goes** | "Neither is true", says `02` itself. The other tape (co3.08) does it with true pictures |
| `co4.03_wait_or_run` | **changed** | no menu: a car with a key (co3.05) |
| `co4.04_there_is_no_we` | **stays**, larger | co3.08 |
| walkie-talkies, a third voice on the channel | **goes** | a voice that is not your friend's breaks 1.2.4 |
| proposal `co2.90_two_lamps` (Level P) | idea **used** | co2.01 and co3.02: one's lamp is the other one's way. Level P itself stays closed |
| proposal `co3.90_table_for_nine` (East Wing) | **goes** | behind the spoiler wall (1.1) |

## 2.2 Existing files

| File (lines) | Verdict | Exactly what |
|---|---|---|
| `Net/CoopService.cs` (265) | changes | `RejoinGrace` 15 s, `GoSolo`, seat token stay. **.5 s without a frame = absent** (today 8 s pass before anybody notices: `DisconnectTimeoutMS`). **Late return** no longer waits for the next checkpoint: a returning seat enters the Stand-in at once (`Pending` only while the scene loads). Guest: after 15 s no `nm.Shutdown()` for good, but a knock every 10 s; `Close()` keeps the last address. `Protocol` 3 → **4** |
| `Net/CoopService.World.cs` (371) | changes | `race` (AttentionRace) → `PairGaze`; the test "centred" moves to **both machines**, against the Peeky each draws; result as bit + time stamp in the frame; `CoopState` once a second and on every step; Peeky's state, target and face in his frame, for the number. `LightRule`: stretch 3, and co2.01 from its step 4 |
| `Net/CoopService.Rules.cs` (261) | changes | visions (`VisionPlan`, `EndVision`, `Msg.Vision` handling) **out**; rescue → `Tuck`; `TryCatch` is refused while anybody reconnects (today a catch in that time is a real death); `GoSolo` starts the networked `StandIn` instead of the pose `partner_left`, which exists on one machine only (`Local1`); `Clues`, `Figures`, `IsOddFigure`, `Secret` stay in the interface, unused by the new night, delete after step 6 |
| `Net/Logic/CoopRules.cs` (127) | changes | `RescueRules` **out** (→ `TuckRules`); `VisionKind`, `VisionPlan` **out**; `StoryFollow` stays, `Grace` 6 s; its "≥ 2 beats behind" jump puts the late one next to the friend; `MeetBook` stays for the booth only; `Trust.Rng/Seed` stay |
| `Net/Logic/GazeSync.cs` (92) | changes | `GazeLedger`, `HeldStep` stay untouched (they are right for the figures); `AttentionRace` **out** |
| `Net/Logic/AvatarFrame.cs` (31) | changes | `AvatarFlags` from 16 to **32 bits**: `Hand, Squeeze, Haul, Lying, EyesShut, SeesHim, Away, Absent`; + time stamp of `SeesHim` (1 byte) + walking wish (2 bytes). Frame 45 → **50 bytes**, still 30 Hz |
| `Net/Logic/Guard.cs` (91) | changes | `RemoteGuard`: carrying cap 2.0 m/s; allowed jumps: chair, being put to bed, waking up (host announces them). `MinY −30`, `MaxY 40` fit the roof |
| `Net/Logic/Wire.cs` (71) | changes | `Msg`: `Vision` retired (number stays reserved), new `State`, `Step`, `Job`, `Tuck`, `Put`, `SaveAck` |
| `Net/Logic/RoomCode.cs` (68) | changes | the code carries the address found in step 0 (7.1): the one of the router if a port could be opened, else the one in the house |
| `Net/Logic/Smoothing.cs`, `LanSearch.cs`, `SessionProvider.cs` | **stay** | |
| `Net/Ugs/RelayProvider.cs` (52) | stays off | needs an online service; the define is never set in a release build |
| `Net/PartnerAvatar.cs` (84) | grows | kinds "danny", "zoe" stay; new clips (7.8); marks and wet palm as material values; `RescuePoint` → `HandPoint` (any place where a friend's hand can be taken); poses "window", "wave" stay |
| `Core/Coop.cs` (86) | changes | in: `int WatchingMe`, `bool Away(CoopRole)`, `Marks MarksOf(CoopRole)`, `ITuck`, `PairJob Job(string id)`, `CoopState State`, `Standing` (the Stand-in's transform or null). Out: `RescueSecondsLeft`, `CatchPartner` → `Tuck(who, placeId)` |
| `Core/Rules.cs` (142) | changes | `CoopStart = "co1.01_in_the_car"`; the old co ids in `Checkpoints` → the 12 new ones (1.3, column Save). *Lost* keeps every second checkpoint of a stretch as today, and always co3.05 |
| `Core/EndingRules.cs`, `StreamingAssets/endings.json` | grow | the block `coop` (co3.07): same evaluator, own variables, own list; the sweep in `tools/story/simulate.py --check` runs over both |
| `Core/SaveData.cs`, `Core/GameState.cs` | change | `coop.sav` → `coop_<runId>.sav` with header (`runId`, beat, step, seconds, role, token) and `CoopState`; the guest writes it too |
| `Characters/Logic/PeekyBrain.cs` (157) | small | new orders `Between(headA, headB)`, `TurnTo`, `Carry`, `Wind`, `Tuck`, `Held`; hunts unchanged |
| `Characters/Runtime/PeekyActor.cs` (308) | changes | lines 94 to 107 and 145 to 147: target from `PairGaze`; catch → `Tuck`; no "thirty seconds" |
| `Characters/Runtime/MannequinActor.cs` (92) | small | budget of moving figures (1.2.10); sleeve instead of grab in co-op; the helper of 1.7.2; `StandIn` is its own actor |
| `Characters/Runtime/EnemyService.cs` line 91, `World/WorldService.cs` line 109 | stay | |
| `Player/PlayerController.Actions.cs` line 233 | changes | catch in co-op → `Tuck` |
| `Player/BreathFog.cs` | stays | proof of being real; also on the steel of co3.06 |
| `UI/Service/UIService.Play.cs` (236) | changes | number `co_sys_ui_07` and `co_sys_ui_08`; eyelids; caught prompt texts `co_caught_me`, `co_rescue_*` reworded (2.5) |
| `UI/Views/MenuViews.cs` `LobbyPage` | changes | question `ui_coop_voice`; code hidden (4.3); how the line was made, in one honest sentence (7.1); two nights; help line of the mode |
| `Minigames/PartnerCard.cs` (40) | goes | belonged to split clues |
| `Story/Engine/Footage.cs` (35) | grows | recorder for four bodies and light bits, tags of co3.08, at most six clips kept, ≤ 60 KB |
| `Story/Engine/StoryRunner.cs`, `Beat.cs` | small | a beat may have numbered steps: `Setup(beat, step)`. The solo night passes 0 and notices nothing |
| `Core/AutoplayBot.cs`, `BotLogic.cs` | grow | two bots (`-coophost`, `-coopjoin`) play each half; `-coopfault drop|idle|refuse|stare|stand|caught:<beat>.<step>` for tests |
| `StreamingAssets/lines/coop.json` | changes | 2.5 |
| `StreamingAssets/lines/ui_split.json` | entries of old co beats out | |
| `Tests/EditMode/Net/NetLogicTests.cs` | changes | tests of `AttentionRace`, `RescueRules`, `VisionPlan` replaced (lines 96, 124, 125, 137, 138) |

## 2.3 New files

| File | Lines, est. | What it must do |
|---|---|---|
| `Net/PortDoor.cs` | 220 | step 0: ask the router for a port (UPnP, NAT-PMP), read the outer address, give it back on quitting; says honestly what it got |
| `Net/Logic/PairGaze.cs` | 110 | 1.2.1, pure, `Tick(dt, seesA, seesB, rttA, rttB) → State, Target, HeadAt` |
| `Net/Logic/Watchers.cs` | 40 | the number, 1.2.3, from the host's state and the two frames |
| `Net/Logic/PairJob.cs` | 130 | steps, halves, best mark, patience, figure's half, whose eyes count, key things (L1 to L5) |
| `Net/Logic/PairCarry.cs` | 150 | 1.2.7; host owns; grip distance per thing; each machine draws it between own body and shown friend |
| `Net/Logic/PairBreath.cs` | 40 | one breath, two people |
| `Net/Logic/TuckRules.cs` | 110 | song, eyes, marks, both caught, where to wake up, which piece of `17` |
| `Net/Logic/CoopState.cs` | 110 | everything `Setup` needs (1.3) with beat, step and one job block; versioned; ≤ 400 bytes; hash |
| `Characters/Runtime/StandIn.cs` | 190 | networked, own entry in `GazeLedger`; clothes, wig, band, marks; follows, works, arms, head over the edge |
| `World/Coop/HandHoist.cs` | 110 | wheel, brake, cab, rider, three outcomes |
| `World/Coop/SignWinch.cs` | 110 | drum on axle, chair on a line, second crank, two places beside the letters |
| `World/Coop/HandWalk.cs` | 60 | his hand: fresh press, two stages, the way down with the lamps, letting go |
| `World/Coop/FrontDoors.cs` | 150 | shutter dial from inside, chain, leaves, jack, gap, two pairs of arms, `Held`. Shared with the solo ending *Morning* |
| `World/Coop/LotCar.cs` | 80 | trunk, headlights, horn, one held key, 12 s on a rail, view from inside |
| `World/Coop/PutPlaces.cs` | 50 | 14 spots: beds in Home 1, 6, 12, 15; dining table Home 8; `camp_sofa`; a chair at the food court; Bellamy's `pedestal_8` and `bellamys_window_l`; cinema row; first-aid bed; entrance window right; an empty shelf in the mannequin store; the chair at the sewing table. **Never the chapel, never the children's room or the nursery** |
| `World/Coop/LightKeeper.cs` | 40 | crosswise buttons, lights that lead |
| `Story/Coop/CoopNight1.cs`, `2`, `3` | 260 + 310 + 340 | the 23 beats with their steps, `Order` 101 to 103, ids `co1.`, `co2.`, `co3.` |
| `Story/Coop/CoopScenes.cs` | 180 | car, lights out, three endings, the other tape |
| **Sum** | **about 2,850** | against 1,740 lines in `Net/` today |

## 2.4 Tests that must exist

1. `PairGaze`: all sequences of seven looks (1.7.6); *both look → no grab* and *after Between always the head first* as properties; the same with 0, 80 and 200 ms of line.
2. `coop_proof2.py` ported: longest time finite for every job of 1.4 with its real step count, **and with each guard of 1.7.3 switched off once: the test must then fail.** A guard for the guards.
3. The block `coop` in `endings.json`: every reachable final state has exactly one ending.
4. `Watchers`: truth table 0, 1, 2; Stand-in, figures, absent and away count 0; hands down = 0.
5. **Join at every step of every beat**, compare the hashes of `CoopState` after 2 s. This is the test that decides whether a friend can really come back.
6. Two bots play the whole night at `-speed 8`, ten seeds; then with each fault of `-coopfault` in every beat; each run must reach an ending.
7. Host killed in every beat, guest plays on for two minutes, host comes back: same hash, same roles.
8. The two-machine drum at 0, 60 and 150 ms: never drawn more than .2 m away from the own hands; the two pictures of its middle differ by less than .5 m.
9. Line check: no line of `coop.json` uses a word of the solo secrets (list: *Sam, Nell, 1996, tape, contest, sister, unique, page views, chairs above*).
10. From every point of every hunt: two hiding places within 15 m, one `PutPlace` within 40 m (`walk_night.py` of the layout can do it).

## 2.5 Lines

All 92 entries of today's `coop.json`:
- **Reused, 41, same id,** only `beat` changes: `co1_01_*` all but `chat_03` (10) · `co1_02_*` (5) · `co1_03_*` (6) · `co2_01_danny_01/zoe_01` · `co2_03_danny_01/zoe_01` · `co3_02_danny_01/zoe_01` · `co3_03_danny_01/zoe_01` · `co4_01_danny_01/zoe_01` (barks in co2.07) · `co4_03_danny_01/danny_03/zoe_03/ui_06` · `co4_04_*` (6). **Unchanged, 4:** `co_sys_ui_03` to `06`.
- **Retired, 47** (keep the audio, take them out of the file): `co1_01_chat_03`, `co2_01_ui_01` and hint, all `co2_02_ui_01/_hint/zoe_01/danny_01`, `co2_03_ui_01` and hint, `co3_01_*` 01 to 03 of the control room, `co3_01_chat_01`, `co3_02_ui_01` and hint, `co3_03_ui_01`, all `co3_04_*_01/02` and `ui_01` to `03`, `co4_01_ui_01/zoe_02/danny_02`, `co4_02_*`, `co4_03_ui_01` to `05` and hint, `co4_03_zoe_01`, `co4_03_zoe_02`, `co4_03_danny_02`, `co_sys_ui_01`, `co_sys_ui_02`.
- **Reworded, same id, not recorded:** `co_caught_me` "He's getting you ready. {partner} can take your hand.", `co_freed_me` "{partner} got you out.", `co_rescue_prompt` "Take {partner}'s hand", `co_rescue_goal` "He has {partner}", `co_partner_left` (1.7.5).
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
| `out` | **Out** | **through the front doors:** turn 140 of the front crank, whichever ending it is (Red Light, Morning, Viral). The one that everybody runs. Whoever stands on a plinth for thirty seconds or takes a hand has not got out |
| `red_light`, `morning`, `viral` | by ending | filled in by itself: every *Out* also counts for the ending it reached. No extra choice before the start |
| `number_eight`, `his_hand` | Number 8, His Hand | tables of their own, with their own end of the clock (3.1). Never compared with *Out* |
| `everything` | Everything | seven tapes, ten night clips, both albums opened, then any ending |
| `chapter` | Practice | one chapter, own best time and own splits |

Each × three difficulties × two tables: **The Night** (fixed seed) and **Any Night** (random seed). Meta key: `sr2_<category>_<difficulty>_<night|any>_{best,gold,time,seed,build}`. The `2` because the building has changed: old times (`sr_*`) are kept, not shown, not compared.

**What each needs** (`09`, 2): *Morning* eight answers, or seven with two returns. *Viral* seven clips of the night, or six if they are not fewer than the answers. *Number 8* thirty seconds on the plinth, with at most three refusals, without having asked her to come, and not with the doll and three returns in the bag. *His Hand* the doll and three returns. *Red Light* is what is left. So the endings are honest categories: other ways, other risks, other times. Answers take 2 to 3 s each and can be given while walking.

## 3.3 Which scenes shrink, and how the story still holds together

**Principle:** a beat is never jumped over. It is *entered, shortened, ended*. `Beat.Setup` and `Beat.End` always run, so every fact later beats rely on exists. What a cut scene told is either in the picture anyway, or lies on the phone, or is not needed to know what to do. Every wait of the solo night that exists for the nerves becomes a wait that exists for the hands. **And every wait ends with an act:** whatever has a prompt is over when the prompt is pressed.

Rules for the runner (`StoryContext.Speed`, new): scenes 0 s · holding scenes ×.25, at least 1.5 s · fixed looks off · voicemail, calls, messages play while you move and count when their time is over · tapes: the prompt is there after 3 s, pressing it ends the tape; untouched they run 10 s (as coded) · the lift leaves as soon as a button is pressed · figures, Peeky, cranks, repairs, noise, light: **unchanged**. Nothing dangerous is made faster or slower than in the story.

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
| c1.10 | short | one of the two laps, upper floor | scooter known | 55 |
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
| c3.03 | short | the clap ends the tape; not clapping: 10 s | refusal by not clapping counts | 23 |
| c3.21 | whole | as in the story | fuel can, crates | 78 |
| c3.04 | short | either prompt ends the tape | refusal prompt counts | 32 |
| c3.05 | short | walk through; candle optional | return counts | 20 |
| c3.06 | whole | as in the story | both hands full | 21 |
| c3.07 | whole | as in the story, holding time 6 s | engine runs | 110 |
| c3.08 | short | no pause | No. 3 can be stood up: return counts | 9 |
| c3.09 | short | stand still 20 s instead of 90 | chin, applause | 55 |
| c3.10 | short | each prompt ends its picture; the last one waits 4 s instead of 12 for "refused" | refusal counts | 30 |
| c3.11 | short | button, doors, up: 2 s | voicemail 3 may play on | 19 |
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
| c4.25 | short | button, doors, up: 2 s; ladder whole | above | 88 |
| c4.09 | cut | cut | dinner is in the bag; its answer prompt comes on the ladder | 8 |
| c4.10 | short | the last open questions, up to three, come in while he walks; 2 to 3 s each. The text writes itself in 4 s | `night_text` by the counters | 26 |
| c5.21 | short | starts while you walk | steel at 0 | 48 |
| c5.01 | whole | as in the story: 42 turns. It does not turn back | the dial stays where he left it | 88 |
| c5.02 | whole | as in the story | the lap | 67 |
| c5.03 | short | fall 1.5 s | chapel | 36 |
| c5.04 | short | no hold | breath full | 9 |
| c5.05 | short | plinth offered as in `09`, 30 s still 30 s | Number 8 | 46 |
| c5.06 | whole | as in the story | his hand | 4 |
| c5.07 | whole | as in the story: 98 turns | **the run ends at turn 140**, or with the ending decided before | 130 |

**Sum: 43.9 minutes** for a clean run by estimate: Chapter 1 5.0, 2 10.0, 3 8.0, 4 13.8, 5 7.1. (Ways measured on the building with 7 s running, 9 s recovering = 3.5 m/s on average; work times estimated.) A first try will take 80 to 110. *whole* 23, *short* 33, *cut* 4, *start* 1; c1.03 to c1.06 count as one row.

New pars for `SpeedrunClock`, minutes (rank S at most, A at most, B at most, else C). They replace the array `{.9, 21.7, 31.6, 33.8, 32.5, 13.7}` and its factors:

| Chapter | 1 | 2 | 3 | 4 | 5 |
|---|---|---|---|---|---|
| S | 6.0 | 12.0 | 9.6 | 16.6 | 8.6 |
| A | 8.0 | 15.9 | 12.9 | 22.1 | 11.4 |
| B | 11.5 | 22.9 | 18.5 | 31.8 | 16.4 |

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

**What is free in order, and what is not** (from `14`, 3 and 4; it belongs on the help page, because looking for it is half the fun):

| Free | Not free |
|---|---|
| any two of the four dares, c1.03 to c1.06, in any order | the circuits: A, then B, then C, *she's picky* |
| bag or front doors first, c2.21 | the engine wants all three circuits and the diesel |
| every indoor way is open from c2.01 on: the rooms of B and C, the store, the dock can be seen before their turn | the way above the ceiling: only after the engine has run (lift) |
| the diesel can be fetched at any time. Dropped halfway, it stands at the generator door 90 s later: **he carries it for you** | the front crank turns back at 40 until c5.01 |
| tapes 1 and 2 stop nobody; all other tapes, clips and keepsakes can be missed | the handle: without it nobody gets out |
| stairs or lift, west or rear corridor, every time | the text on the roof: written early it stays a draft until c4.10 |

## 3.5 Splits, ghosts, the screen

- **On screen:** time, small, upper right, tabular figures; at each chapter end the difference to the own best for 3 s, and the rank. Setting `speedrun_timer` (exists) hides it; new `speedrun_splits`: *Chapters* (default) / *Every beat*.
- **Kept:** time at every beat, best and gold segments (as coded). Result card: chapters, gold marks, ending, seed, deaths, both times, build number.
- **No ghost figure.** A pale second person running through the mall would destroy the one thing this game must keep true: a human shape is never decoration. Instead a **ghost of numbers**: at every beat border the difference. If a picture is wanted later: a dot on the phone map, position twice a second of the own best run (100 KB), local, off by default.
- **No online table.** No service, no account, no upload. The card can be saved as a picture. We say on the page that a card proves nothing; a video does.

## 3.6 What to change

| File | What |
|---|---|
| `Modes/Logic/Speedrun.cs` | pars and ranks, `Cuts`, two clocks, category key; `Counts` also false when streamer feed or votes are on |
| `Modes/ModesService.cs` | start at `SpeedStart`; stop at *decided* (`Ev.EndingDecided`, new, raised by the runner before the ending's scene); *Out* only from `c5.07`; `Endings.Index(id) <= 2` as "practice" goes together with step 1 of `12` |
| `UI/Service/UIService.Menu.cs` line 54 | **bug today:** reads `best_speedrun`, while `ModesService` writes `sr_time_<difficulty>`. The best time on the modes page can never appear. Read the new key |
| `Story/Engine/StoryContext.*.cs` | `Speed` rules above; `Hold`, `Say`, `Call` ask it |
| `Core/Rng.cs` (new, 40 lines) | F4 |
| `UI/Views/MenuViews.cs` | page: category table, two nights, result card |
| Tests | one seed twice with the bot = **the same draws and the same first decision of every enemy in every beat** (compare the lists; the same time to the frame cannot be had and is not promised); F6 over 1,000 seeds; every row of the table leaves the same flags as the story beat (`Assume` = `End`) |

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
| **vote** on harmless things | numbers 1 to 3, 20 s | only at the places of 4.2, only when votes are switched on |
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

The two questions once planned for the night for two (co1.03, co1.04) are dropped: nobody has written them, and two people in the picture already argue about the camp themselves. The chats of both may look at him as anywhere else.

`VoteTally.Allowed` turns from a list of forbidden beats into **a list of allowed ones** (this table). Today it forbids only c3.05, c3.10, c4.09, c4.10: c4.22 (`14`, a rest) and all co-op beats were missing. An allow list cannot forget a scene.

## 4.3 Private data

**Nothing personal in the picture, nothing leaves the computer.** `Cfg.StreamSafe` (new), default **on for everybody**, not only for streamers, because nobody switches it on before the accident:

| What | Today | Rule |
|---|---|---|
| **Room code and address** | big on the lobby page, "big enough to be read out loud"; the code *is* the address and port, and after step 0 of section 7 it is the address of the *home connection*: all the more reason | `•••• ••••`, with *Copy* and *Show for 10 seconds*. The raw address line only on *Show*. Entering a code shows dots as well |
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
- **Quiet beats** in which chat neither feeds nor appears: c0.01, c1.07, c2.03, c3.05, c3.10, c4.07 to c4.10, c4.22, c5.04 on; co1.08, co2.08 from the coin on, co3.02, co3.04, co3.06, co3.07, co3.08.
- **Death line** "Killed by {count} people watching." stays; a number, never a name. Not in co-op: there somebody is always caught because of a friend.
- **Co-op:** both chats may feed. Guest at most one bite a second (as coded); **both together stay under the same .8.** What chat adds shortens the dwell of *its own* player only, to dwell × (1 − .5 × feed), **and only while that player has him in view himself:** a chat can make him notice its streamer sooner, never the friend, and never out of nothing.
- **Blood.** The page shows the setting *Blood: Full / Reduced* beside its own switches, so that nobody has to look for it live. The thumbnails of `17` carry no name.
- **Music:** everything heard in the game is made for the game. If that ever changes, a switch comes with it.
- **A moment that explains itself in one still picture** exists in every stretch (a friend in a lit shop window, two hands, the drum with four hands, the knees in the hoist, two pairs of arms). None can be told without telling what the friend did.

## 4.5 What to change

| File | What |
|---|---|
| `Core/Cfg.cs` | `StreamNames` default 0; new `StreamShow` 0, `StreamSafe` 1 |
| `Modes/Logic/ChatFeed.cs` | `VoteTally.Allowed` = allow list; `Quiet(beat)` |
| `Modes/ModesService.cs` | lane; quiet beats; co-op ceiling; off in counted runs |
| `UI/Views/MenuViews.cs`, `UI/Service/UIService.Menu.cs` | hidden code; found games without address; stream page with four switches and the notes |
| `UI/Views/HudView.cs` | stream column |
| `Characters/Logic/Attention.cs` | in co-op the feed shortens the dwell of one player (4.4), as a factor for `PairGaze` |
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

# 5. Release, cost, and what can go

## 5.1 Release
**Solo first,** with speedrun and streamer mode; both wait for nobody except the solo chapters. The night for two may come with it only if step 5 of section 7 has been a good evening for strangers; otherwise three months later, announced as what it is. **Until then the mode is not in the menu.** The present "solo story with a partner in it" must not ship under that name: its scenes are written for one, and it gives away every secret this document protects.

**First of all, today, for free:** the bug of the best time (one line), votes as an allow list (one line), names off (one value), the hidden room code (one page). Two hours.

## 5.2 Cost

| | Days, one person |
|---|---|
| Code and set-up of the night for two, steps 0 to 10 (section 7) | 100 |
| Art, sound and voices for it | 41 |
| Speedrun | 7 |
| Streamer mode | 5 |

These are estimates by hand, probably too low rather than too high. The second version costs 13 days more than the first: four for the line between two homes, the rest above all for being able to come back at any step, which the first version promised without counting it.

## 5.3 If it gets too much, cut in this order

| Cut | Saves | What takes its place |
|---|---|---|
| the second and third pull of co3.02 | 2.5 min, 1 day | one pull; the bed in room 2 stays |
| co1.07 | 2.5 min, 2 days | the ladder is down; the sheet over the wall is seen from the walkway |
| co2.01 | 4 min, 3 days | straps and pin lie in the workshop; the crosswise card is lost |
| the walk down hand in hand (co3.04) | 2 days | his hand is offered only at the doors |
| co2.05 | 3.5 min, 3 days | the crank hangs at the hoist |
| the third mark (the stitch) | half a day | two marks |
| | **73.5 min left** | |

**Never cut:** thirty, the first window, the hand, the drum, the hoist, the relay, the chair, the jack, the other tape. And never cut the Stand-in as replacement: without it the first lost connection ends the evening.

---

# 6. Checked, not checked, open

## 6.1 Checked by script
- Walking distances and seconds on the building data of 26 December, 01:26, with the two new hiding places of that hour (body .4 m, 2.6 m/s, `d_stage` closed). Compared with the data of 01:40: rooms, doors, places and props are the same. It is still being changed by its owner; the script is short and should run again at the end.
- Carrying: a sweep over position and angle of both bodies and the thing, all legs of the drum and all three ways of the mattress (1.2.7).
- What A sees under the steel at every stroke (co3.06, step 4), from an eye 12 cm above the ground and a figure three metres behind B's feet.
- What one sees over the 2.4 m walls of Home from a washer (nothing but what is lifted above them, so: a sheet) and from the walkway (everything).
- The refusal and drop-out model with its guards (1.7.6), the end, the pair of eyes.
- Sum of minutes: 28 + 29 + 29 = 86. Sum of the speedrun table.
- Lines: valid, no id used twice or taken from another file, at most 22 words, direction for every voice, no word of the solo secrets.
- Rooms, doors, anchors and hiding places named here exist in that data, except those marked **(new)**.

## 6.2 Not checked
**Nobody has played any of it, and nothing of it has run in Unity.** Above all untested: whether two home connections find each other at all; carrying over a delay; whether *both look* is understood without a word; whether 75 s in a shop window are long or short, and whether the marks are felt as cruel, funny or both (they should be both); twenty seconds of holding a hand; sight lines from chair and stairs in the real meshes; whether two pairs of arms can be read on a dark screen; every number of days.

## 6.3 Wishes to the other owners

| # | To | Wish |
|---|---|---|
| 1 | layout | **Sign deck:** extend `roof` by R x 7..15, z 15..24, y 13, open to it without a step (today the roof ends at z 15, nine metres behind the front). Letters along z 23.6 with a gap of .4 m between L and D, rail behind them, arm over x 10, two seats at (13.0,23.0), (13.9,23.0). Below at G (10,24.8) 2 × 2 m free |
| 2 | layout | in this night flats in front of `d_stage`, so that the drum goes through the store and not through the studio |
| 3 | layout, art | a second mesh for the front steel, **only for this mode**, with viewing slits at .4 to 1.8 m; the solo steel stays closed. `w_ent_r` clear, `w_ent_l` behind the closing-day poster |
| 4 | layout | a brass grille .4 × .3 m in the **west** frame of the glass floor, G (−4.2,0), ring on the glass side |
| 5 | layout | a second hiding place at the food court (`hide_counter_f`, under the serving counter, about F (−15,21)). The dock has one now (`hide_dock_cage`), thank you. In my walking model `hide_kitchen` cannot be reached with today's props; please check |
| 6 | layout | `hoist_f`, `hoist_b`, `lot_car` (−6,40), `sign_winch` (11,22.6), `chair_land` (10,24.8), `letters_seat_a/b` as anchors |
| 7 | solo night, `14` c4.09 | on the roof the arm without rope, plate *WINCH 1, CHAIR 1*. Danny: "Needs two." Two words, and they hurt. It also answers the question why he does not use it |
| 8 | endings, `09` | *Morning* and this night share `FrontDoors` and `LotCar`: build once. `endings.json` gets the block `coop` (co3.07) |
| 9 | endings, `12` | Zoe's figure for *Number 8* and for this night is one figure: hood **and** bob, both eyes visible (`05`), 27 years old (`11`) |
| 10 | beat sheet, `02` | section 8 ("Collab", 57 min) was revised at the same time as this file and still describes another night, with other scenes under the same ids. **Two versions of one mode are one too many.** If this one is taken: section 8, 9.8 to 9.10 and the co-op row of 9.6 become a pointer here |
| 11 | blood, `17` | allow the hint that the marks of 1.6 belong to the same work as the eight deaths: band, gloves, one stitch |
| 12 | lines | put the blocks of this file into `coop.json`, `ui_coop.json`, `ui_modes.json`; retire the list in 2.5 |

## 6.4 The two reviews: taken, changed, refused

**Taken, because they were right:** the finale could not work as written (nobody kneeling sees a face through a 25 cm gap); stretch 1 had no danger for 32 minutes; the game spoke the players' best sentences before them; "stay together" from the dispatcher destroyed the reason for the chair; *Between* had no limit; two endings were decided by a button and a clock; the picture of *None* could be read as something this game must never show; the relay was no relay; being caught was cosy; "check the wrist" solved every riddle; the drop-out rules contradicted each other; three lock-outs in the proof; the room code carries only an address inside the house, so two homes would not have found each other; judging a look on the wrong machine; "It's saved" said without knowing; beds in rooms that have none; a second system for endings; *Out* won by not leaving. Hockey, dance, shoulders, patrol car: gone.

| Finding | Changed, how | Why |
|---|---|---|
| "Shouting must have a price" | signs and knocks have one, the voice has none | the game does not listen to microphones, and it says so. A hidden ear would break 1.2.4 |
| first taking at a fixed minute | very likely, not forced; if the pair is too good, a lit window and a comb | a catch nobody could avoid is a cutscene |
| he leads you down the stairs | down the ladder and with the dead lift, which suddenly works | 75 s instead of three minutes, and the lift is a better sentence |
| "alone you are always inside" | yes, and the figure goes home for you | the strongest idea of either review |
| cut the "after five minutes he bows both of you out" | not taken up | it would give away *Two* for nothing. Whoever wants to leave always can (L11) |
| record less for the other tape | four bodies and light bits, 10 Hz, 10 KB a clip | enough for all eight moments |

**Refused:** cutting co1.07 altogether (it is the only calm look over his territory, and now it costs two days); three identical short endings for a lost friend *instead* of one rule (one rule it is, but the pictures stay different); hiding the number while somebody films (it stays true, beside it stands `REC`); a loud scare in the store to make "it was a hand" readable (the joint that clicks at your own pull says it better).

## 6.5 Open for the owner
1. **First of all: may he leave the building?** In *None* he does, for this one night, and sits in the passenger seat. If that is too much: he sits down in the chair and stays there. Three on a roof until it gets light. Decide before step 6; the picture hangs on it.
2. **Step 0 will tell how many pairs can connect without a paid service.** If it is fewer than two out of three: say so honestly on the store page ("same network, open port, or your own private network"), or pay for a relay. This is the only place where money can buy something the design cannot.
3. **Shipping with the solo night or later?** My advice is in 5.1.
4. **Zoe's voice** has 83 new lines here and 14 in the new lines of the solo game (`lines-next`). The casting should be made for this night.

---

# 7. Work orders, in building order

**How to read this.** Eleven steps. A step is finished when its last line is true, on two machines, with a line delay of 80 ms, and not before. Nothing of a later step may begin before the *stop* question of the earlier one has been answered. Everything is grey until its step says otherwise. Names are final: they are the ids to use. Sounds: mono, 48 kHz, OGG, as in `tools/audio/sfx/readme.py`; seconds in brackets; `_1..n` are variants. Props: ids as in `tools/world/props.py`, sizes w × h × d in metres. Voices: line ids of this file, first with the machine voices of `tools/tts`, final in step 9.

| Step | What | Needs | Days | Stop if |
|---|---|---|---|---|
| 0 | the line between two homes | nothing | 4 | fewer than 2 of 3 real pairs find each other: owner decides (6.5) before any art is made |
| 1 | he and two pairs of eyes, the number | 0 | 6 | "Are you looking at me?" is not said aloud within three minutes |
| 2 | getting lost and coming back | 1 | 11 | a friend cannot come back at every step |
| 3 | carrying | 2 | 8 | carrying a grey drum is no fun without any horror |
| 4 | hands in the dark | 3 | 4 | nobody is quiet for ten seconds after the lamp |
| 5 | hoist, grille, relay, booth, being finished: **stretch 2 complete** | 4 | 16 | strangers do not want to go on after 29 minutes |
| 6 | roof, doors, car, arms, endings: co3.04 to co3.07 | 5 | 18 | a pair cannot say afterwards why it got this ending |
| 7 | Home at night: co3.01, co3.02 | Home of the solo night | 7 | |
| 8 | stretch 1 | Home, Bellamy's, stage by day | 9 | the first window is laughed at and nothing else |
| 9 | Zoe final, voices, scenes, the other tape | 8 | 8 | |
| 10 | bots, faults, tuning | 9 | 9 | |
| | | **Sum** | **100** | |

### 7.0 Step 0. The line between two homes
- **Code:** `Net/PortDoor.cs` (UPnP `AddPortMapping`, `GetExternalIPAddress`; NAT-PMP as second try; port 7777 UDP; lease 2 h, renewed; removed on quitting; never touches anything else on the router; can be switched off). `RoomCode.cs`: the code carries the outer address if a port could be opened, else the one in the house. A home whose outer address is itself a shared one (100.64.0.0/10 or a private range) is recognised and told so. IPv6: typed or pasted as `[address]:port`, as the parser already allows. `LobbyPage`: one of three honest lines (below). `CoopService.cs`: reason of a failed attempt in words, not "failed".
- **Test:** ten pairs of real homes, at least four different providers, both directions. Write down who found whom.
- **Art:** none. **Sound:** none. **Voices:** none.
- **Done when** the list of ten pairs exists and the owner has seen it.

```json
{
"ui_coop_line_open": {"who":"ui","text":"Ready. A friend anywhere can join with this code.","vo":false},
"ui_coop_line_house": {"who":"ui","text":"This code only works on your own network. For a friend elsewhere, open port 7777 on your router, or use a private network tool you both trust.","vo":false},
"ui_coop_line_shared": {"who":"ui","text":"Your provider shares one address between many homes, so nobody can call you directly. Let your friend host.","vo":false},
"ui_coop_line_port": {"who":"ui","text":"Ask my router for a port","vo":false},
"ui_coop_line_port_help": {"who":"ui","text":"Opens one port while you host, and closes it when you leave.","vo":false}
}
```

### 7.1 Step 1. He and two pairs of eyes
- **Code:** `PairGaze.cs`, `Watchers.cs`; `AvatarFrame.cs` 32 bits, time stamp, `Protocol` 4; `CoopService.World.cs` (centred on both machines, face of him in the frame); `AttentionRace` out; `PeekyActor.cs` lines 94 to 107, 145 to 147; `PeekyBrain.cs` orders `Between`, `TurnTo`; `UIService.Play.cs` number and `REC`; `ChatFeed`: shorter dwell only while the own player looks. Tests 1 and 4.
- **Art:** Peeky clips `look_between` (loop 2.4 s, head only, additive), `arm_up_slow` (3 s). Stage: the existing street, grey.
- **Sound:** `arm_raise` (.9). Exists: `lens_focus`, `peeky_servo_loop`, `peeky_step`, `mannequin_scrape`.
- **Voices:** none. Two people in a room, that is the test.
- **Done when** two people who were told nothing explain the rule to each other in their own words.

### 7.2 Step 2. Getting lost and coming back
- **Code:** `CoopState.cs` with `step` and job block, hash; `Beat.Setup(beat, step)`; `PairJob.cs` with patience and whose eyes count; `StandIn.cs` networked, ledger entry; `CoopService.cs`: absent after .5 s, late return at once, knocking guest, host comes back; `CoopService.Rules.cs`: no catch while reconnecting, visions out; `SaveData.cs`: `coop_<runId>.sav`, two-sided save with `SaveAck`; lobby: two nights. Tests 2, 5, 7 on three grey beats of four steps each.
- **Art:** Stand-in Danny: `Mannequin_M_A` with hoodie, open canvas jacket, headphones, wig; Stand-in Zoe: `Mannequin_F_A` with bomber jacket and bob; both with `band_collab`; poses `stand_ready`, `crouch_curtain`, `hold_washer`, `arms_forward`, `sit_chair`, `lie_bed`, `lean_edge`. First person clip `wake_inside` (1.6 s, white fingers become the own). Prop `blanket` (1.4 × 1.0, cloth, on a body and over two).
- **Sound:** `friend_wake` (1.6: heard where the figure stands when a friend comes back into it, and by himself), `blanket_on` (1.0), `blanket_off` (.6).
- **Voices:** none. Texts of 1.7.5.
- **Done when** somebody pulls the plug out of the wall twenty times in an evening and the other one never loses more than a minute.

### 7.3 Step 3. Carrying
- **Code:** `PairCarry.cs` (grip per thing: drum 1.6, mattress 2.4), walking wish in the frame, `Guard.cs` cap; `RemoteGuard` jumps; `CoopNight2.cs` co2.03, co2.04; `LightRule` with co2.01. Shader for the ribbed lid (eye position). Test 8.
- **Art:** props `drum_winch` (.9 × .55 × .9: steel drum, rope, tag on the underside, two leather eyes), `straps_lift` (pair, on the body and folded), `crate_hollow` (2.1 × .7 × .7, padded, hollow for one), `crate_lid_ribbed` (2.1 × .7, two chalk drawings on the two sides of the ribs), `flats_stage` (closes `d_stage`). Clips `carry_forward`, `carry_back`, `carry_drop`, `carry_pick_up` (body and first person), hands at the rim for a third pair: `Mannequin` clip `carry_third`. Decal `print_hand` on the drum, wet and dry.
- **Sound:** `strap_creak_1..4` (.4 to .8), `drum_lift` (.8), `drum_set` (.9), `drum_drop` (1.4), `drum_knock_1..3` (.3), `drum_roll_loop` (4), `carry_breath_zoe_loop` (4), `weight_back` (.9: all of it, in one jolt).
- **Voices:** `co2_03_*`, `co2_04_*`: 12, and the 2 reused ones.
- **Done when** "Did it just get lighter?" is asked by a player and not by us.

### 7.4 Step 4. Hands in the dark
- **Code:** co2.02 in `CoopNight2.cs`; [Hand], [Squeeze] everywhere, led with eyes shut; one finger on the torch; pull: spring, `tock`, lamp, in that order, on the own clock.
- **Art:** clips `hand_give`, `hand_lead`, `hand_led` (body and first person); `Mannequin_Hand` close-up mesh with a stitched cut, yellow, readable by thumb and by a turned view; Peeky `torch_off_finger` (2.2 s, hand only); lamp on a cord (exists in the store) with a swing; figure row, 40 cm apart.
- **Sound:** `hand_take` (.5), `hand_squeeze` (.3), `hand_cold` (.6), `hand_pat` (.5), `joint_tock` (.2), `lamp_cord` (.4), `plastic_fold_1..3` (1.5 to 2.5), `hum_three_notes_1..3` (2).
- **Voices:** `co2_02_*`: 8.
- **Done when** at least one of two strangers says "I'm holding your hand" and is wrong.

### 7.5 Step 5. Stretch 2 complete
- **Code:** `HandHoist.cs`; `grille_glass` in co2.05 and the glass exception of `PairGaze`; `TuckRules.cs`, `PutPlaces.cs` with marks and the short pieces of `17` (1, 2, 4, 6); relay co2.07 (take-overs over both stairs, "seen going in"); `PairBreath.cs`, booth co2.08; `LightKeeper.cs` and co2.01; two-sided save at the end. `PlayerController.Actions.cs` line 233, `PersonActor.cs`.
- **Art:** props `hoist_wheel_set` (wheel .6, bracket, bare axle), `hoist_brake` (lever, pin hole), `hoist_pin` (.42), `hoist_cab` (1.7 × 1.0 × 1.15, open top, hand lamp), `grille_glass` (.4 × .03 × .3, ring, underside), `card_one_for_other`, `comb`, `photo_strip_half` (two). Peeky clips `sit_cab`, `read_tag`, `rope_hand`, `comb_collar`, `tuck_in`, `stand_back_turned`. Human clips `wind_wheel`, `brake_hold`, `booth_two`, `tucked_window`, `tucked_bed`. Hands in first person, five states: clean, cut, plaster, dirty plaster, white gloves (with and without a red spot). Marks on both bodies: band left or right, gloves, one yellow stitch.
- **Sound:** `hoist_wheel_loop` (3), `hoist_wheel_heavy_loop` (3), `hoist_brake_click` (.2), `hoist_brake_off` (.5), `hoist_knock` (.6), `hoist_rope_hand_1..3` (.7), `tag_turn` (.5), `tuck_hum_100`, `tuck_hum_75`, `tuck_hum_50` (his melody, slowing down over the last quarter, ends on the third note), `comb_1..3` (.8), `glove_pull` (1.6), `band_slip` (.5), `booth_coin` (.5), `brass_ring` (.6), `crank_catch` (.5), `crank_floor` (.9), `glass_steps_two` (6: one pair, then a second). Exists: `peeky_stitch`, `photobooth_flash`, `curtain_soft`.
- **Voices:** `co2_01_*`, `co2_05_*`, `co2_06_*`, `co2_07_*`, `co2_08_zoe_01`, `co_tuck_*`: 25, and the 5 reused ones.
- **Done when** two strangers have played 29 minutes, and one of them has asked "How heavy is it?" and waited for the answer.

### 7.6 Step 6. The end
- **Code:** `SignWinch.cs`, `HandWalk.cs`, `FrontDoors.cs` with `Held`, `LotCar.cs`; block `coop` in `endings.json`, `EndingRules.cs`, `simulate.py`; co3.04 to co3.07 in `CoopNight3.cs`, `CoopScenes.cs`. Test 3. First the finale alone, in a grey hall: a slat, a jack, two bodies.
- **Art:** place **sign deck** (wish 1) with `sign_letters_back` (last letters, .4 m gap), `sign_arm`, `sign_winch` (1.1 × 1.2 × .9, axle on both sides), `crank_second`, `chair_bosun` (seat, harness, plate), `letters_seat`; place **forecourt** seen from the ground, the roof and the car; `front_steel_slits` (5.0 × 3.0, slats that rise one by one), `chain_front`, `iron_bar` (.9), `scissor_jack` (.4), `note_contractor`; `car_zoe_out` (from `wagon`), `car_zoe_in` (dashboard, two seats, windows that fog), key. Clips `chair_sit`, `jack_lie`, `lie_arms`, `slide_out`, `sit_letters_two`; Peeky `wind_second`, `glove_fold`, `offer_hand` (loop), `kneel_pull`, `lift_steel`, `sit_belt`. Two pairs of arms under a slat, lit by one lamp in the rain: **the most important picture of the mode; two days for it alone.**
- **Sound:** `gravel_step_1..6` (.4), `chair_ratchet_loop` (3), `wind_13m_loop` (12), `chain_blow_1..4` (1.0), `chain_off` (1.4), `door_leaf_pull` (1.8), `jack_stroke_1..4` (.7), `steel_creak_1..4` (1.0), `steel_lift_hand` (2.2), `steel_down_soft` (2.8), `asphalt_slide` (1.2), `car_start` (1.5), `car_idle_loop` (4), `car_drive_loop` (4), `car_horn_out_loop` (2), `car_horn_in_loop` (2), `car_door` (.9), `belt_click` (.4), `belt_chime_loop` (2), `wiper_loop` (2), `bird_first` (6), `glass_star_1..3` (.6).
- **Voices:** `co3_04_*`, `co3_05_*`, `co3_06_*`, `co3_07_*`: 34, and the 2 reused ones.
- **Done when** three pairs have reached three endings without having been told that there are three.

### 7.7 Step 7. Home at night
- **Code:** co3.01, co3.02 in `CoopNight3.cs`: rounds of 14 s, lamp spot he can see, three pulls, bed of room 2, the held ladder, walkway with upturned heads (`Mannequin` pose `face_up`, 24 figures, still, far version).
- **Art:** Peeky `make_bed` (6 s, with a sheet that flies up), `hold_ladder`; props `sheet_air` (cloth, two poses and a clip), `rag_yellow`; the double bed of room 2 with two in it.
- **Sound:** `bed_sheet_air_1..2` (1.4), `bed_tuck` (1.2), `pillow_beat` (.6), `rope_haul_1..3` (1.6), `ladder_hold` (.5).
- **Voices:** `co3_01_*`, `co3_02_*`: 10, and the 4 reused ones.
- **Done when** somebody says "Thanks for holding it" without us.

### 7.8 Step 8. Stretch 1
- **Code:** `CoopNight1.cs`: Gary's round in Home, mattress, the mannequin game (judged on the watcher's machine), co1.05 with the four rails, co1.06 with the wind-back, the window and `pedestal_8`, the washer, the roof by night. `PeekyBrain`: step into a rail in .35 s.
- **Art:** props `mattress` (1.9 × .9 × .2), `washer_shell` (from `washer`, castors), `band_collab`, plywood over `d_ew_site`, curtain at Level P, plate and two small signs, `tag_winch`. Clips `washer_climb`, `washer_hold`, `mattress_back`, `mattress_forward`; Peeky `coat_step`, `lead_by_shoulders`. Everything else exists for the solo day.
- **Sound:** `clap_second` (.5, from 60 m, wet), `mattress_whump` (.8), `mattress_drag_loop` (3), `washer_roll_loop` (2), `washer_slip` (.8), `ladder_home_down` (3), `hangers_swing_1..3` (1.5), `steps_together_loop` (8: one pair of feet, and one a hair late), `strip_cut` (.5).
- **Voices:** `co1_02_*` to `co1_08_*`: 62, and the 8 reused ones.
- **Done when** the sentence "Who was with you?" is asked, and the answer is "When?".

### 7.9 Step 9. Zoe, voices, scenes, the other tape
- **Code:** `CoopScenes.cs`: car, credits, the evidence player on two screens; `Footage.cs` four bodies and light bits.
- **Art:** **Zoe final:** body, face, bob with grown-out teal ends, bomber jacket, hood; both eyes visible, a natural parting (`05`); first-person arms in five states; the same figure stands at the glass in *Number 8*. Danny's arms in the same five states.
- **Sound:** `car_rain_inside_loop` (12), second mix of all scenes. Music: none new; the fourth note of the theme is kept for co2.08.
- **Voices:** final takes of everything, two speakers in one session if it can be done. Zoe needs a **camera** register besides `real` and `whisper` in `tools/tts/cast.json`. Treatments to add: `^co1_01_mom` phone · `^co1_08_dispatch` phone · `^co2_01_(danny_0[23]|zoe_0[23])` phone · `^co3_04_(danny_04|zoe_05)` far, wind · `^co3_08_detective` bodycam · `^co2_06_.*_02` shaft. **Remove** the old rule `^co3_01_(danny_0[123]|zoe)` walkie: it would catch the new lines of co3.01. More phone lines: `^co3_05_(danny_0[23]|zoe_0[23])`; behind steel: `^co3_06_(zoe_06|danny_07|danny_04|zoe_04)`. New here: `co1_01_*` and `co3_08_*`: 17, and the 12 reused ones. **Sum of the night: 168 new voiced lines, 83 of them Zoe's.**
- **Done when** both tell each other what was on their tape, and nobody has asked them to.

### 7.10 Step 10. Bots, faults, tuning
- **Code:** two bots, `-coopfault` for every beat and step, tests 6, 9, 10; difficulty table with real pairs; pars; captions; toggles; *Blood: Reduced*.
- **Art, sound:** corrections only; loudness of the four flashes and of the horn against the rest.
- **Voices:** pick-ups.
- **Done when** ten seeds with every fault end in an ending, and six pairs of strangers have played the whole night, two of them without talking.

**Speedrun** (7 days, any time after the solo chapters): 3.6 in the order of its table. No art. Sound: none. **Streamer mode** (5 days, can begin today): 4.5 in the order of its table. No art. Sound: none.
