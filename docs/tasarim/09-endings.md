# 1 WATCHING: The Endings (binding, replaces section 7 of the beat sheet)

The owner: **few endings, but essential ones; 4 or 5 are enough.** There are five. Each one is the honest result of a whole night. None is a choice at the door.

**The question of the game:** who is watching, and is being watched the same as being loved? Nobody in the game ever says this sentence, or anything like it.

---

## 1. The five

| Id | Name (credits only) | The person | Its answer | What the player did all night | Told to a friend |
|---|---|---|---|---|---|
| `end.4_red_light` | The Red Light | Gary, then Mom | You were watching. That is not the same as keeping him company | said "I'm fine" to everyone | "The guard remembers his shoes and drives back for him, he gets home, and then you find out you're the thing in his closet." |
| `end.6_morning` | Morning | Mom | She stopped watching and came | answered her | "His mom drives over in her slippers and breaks the door, and he makes you close your eyes." |
| `end.5_viral` | Viral | Mom | It was love until he asked for a second take | filmed everything | "His mom rescues him and he makes her do it again for the camera." |
| `end.3_number_eight` | Number 8 | Zoe | Everybody looked and nobody came in | held still, clapped, did as told | "You stay on the stand like they want, and you wake up as the mannequin in the window." |
| `end.7_take_his_hand` | Take His Hand | Sam and Nell | He never took his eyes off her, and he missed it | went back for the ones who fell | "You lead the monster by the hand to the girl it's been looking for, and nobody is allowed to look at him." |

One image and one line each:

| | The image | The line |
|---|---|---|
| Red Light | the last stripe of light from his room, narrowing across the clock of your own night | "I saw your shoes, and I fixed your curtain, and I went home. I had a whole dinner." |
| Morning | his palm over the lens, headlights red through his fingers | "Okay. Close your eyes." |
| Viral | his thumb over the red light, and only the red light | "Can you do that again?" |
| Number 8 | a young woman and a mannequin side by side on one phone held sideways, both with a hand up, and two headlights behind them that start to move | "I'm not filming. I just... You said Saturday." |
| Take His Hand | two mannequin hands touching: *tock*. Then she is allowed to sit down | "She was talking to you, man." |

**How they fit together**
- The two gaze rules of the game each turn round once. *The Red Light* turns Peeky's rule: now we are the one who feeds on looking. *Number 8* turns the mannequins' rule: now we are the one who may only move unseen.
- *Morning* and *Viral* are the same rescue, with the same recordings, up to "I'm here. I'm here." In one of them he puts his palm over the lens. In the other he puts his thumb over the red light.
- Somebody comes to that glass door for him: Gary with a bolt cutter, Mom with a jack handle, Zoe with a phone and no way in. In *Take His Hand* his phone rings and he picks it up on the first ring. Danny never opens the door alone.
- One old joke is asked again. "I wish I'd never done this" (the burger, mouth full) is said once in every ending and gets a different answer: "The mall thing?" / "I know. Other arm." / it becomes the title of the upload / it comes out of Zoe's phone / "...Not this. There's a step here."
- **"I'm fine" is believed all night.** Nell says it on tape 2, Danny says it to everybody. Two people stop believing it: Gary, eight hours late in *The Red Light*, and Mom in the hall outside his room, after three steps.
- **The hand** (`17-blood-and-death.md`, 3). In c2.02 he opens the palm of his right hand. The bandage gets dirtier until morning, and every ending does something with it: Gary is given the other hand, Mom turns it over, the camera gets it whole and in close-up, the mannequin has none, and Sam holds it by the fingers only. Nobody speaks about it, except where a line was there already.
- `Filmed by` stands empty in the false credits of c4.08. The real credits fill it in only where it is a fact: **DANNY** after *Viral*, **ZOE** after *Number 8*, **SAM** after *Take His Hand*. After *The Red Light* and *Morning* it stays empty for the same two seconds, and rolls on.

**What the three drafts gave.** *Habits* had the best causes: things done, counted once each, at moments that already exist. *People* had the best hearts: Gary, Zoe, a door that only opens from outside, the broken handle. *Question* had the best shapes: the closet seen from inside, "close your eyes", and the credit with the gap. Dropped from all three: any ending that a last-minute button decides, any that sanity, skill or difficulty decides, and a fifth plot about a crowd at the glass (it repeats *Viral* with strangers).

---

## 2. Which ending plays: `StreamingAssets/endings.json`

### 2.1 What is counted
Every opportunity has a beat id and counts **once per run**, the first time. Dying, reloading and repeating never add to it. Key: `G.Run.Night.Once(counter, beat)`. All of it survives death.

**`night_answers`, 0 to 11: he let somebody in**

| Beat | How | Danger there |
|---|---|---|
| c1.07 | picks up when Mom calls and stays on the line to the end | none |
| c2.01 `why did you stop talking` | `[E] Answer` | none |
| c2.07 `is it always that loud` | `[E] Answer` | a mannequin is moving |
| c2.09 `was that a movie? it looked nice` | `[E] Answer` | none |
| c3.01 | listens to voicemail 3 to its end | the bulb is going off, and something is on the stairs |
| c3.07 `your hands are shaking` | `[E] Answer` | the generator hall is listening |
| c3.11 `you are very quiet` | `[E] Answer` | none |
| c4.01 | listens to voicemail 4 to its end | none |
| c4.06 `it is so dark now .. keep a hand on the wall` | `[E] Answer` | Peeky is on this floor |
| c4.08 `where did you go . it went white` | `[E] Answer` | none that he can see |
| c4.09 `what are you having for dinner` | `[E] Answer` | none |

The prompt stands under her message for 20 s and leaves without a sound. `[E]` is held for .4 s, and it only works while nothing else is in focus, so nobody answers her by opening a drawer, or the other way round. Answering takes 2 to 3 s, makes noise .35, and the light sinks from the room to the floor meanwhile. Four of the eleven come at a bad moment.

**Late is not too late.** There are three chances, one after the other.
1. If the prompt went by, it comes back once, by itself, at the next quiet moment (nothing within 18 m), and stays as long as she has not written again. The same after a death, and for a voicemail that was broken off.
2. If that goes by too, his thumb does it for him: one buzz, and in the chat under her question stands `im fine`. No voice, no comment. It counts for nothing. After the second one she writes `i will just be here`, once.
3. **On the roof** (c4.10) the one bar lets in what she has sent again, as texts: the last three questions he never answered, word for word, only that now `Mom` stands above them. This is how somebody who has ignored the stranger all night finds out who it was. Whoever rests on one of them for a second finds `[E] Answer` under it, as always. He says it out loud, into the dark; the stream is still running, and she hears it. She writes nothing back, `user_4471829 is typing...` comes and goes. Never more than three, the bar is thin. Somebody who has answered everything finds nothing there: she had no question left.

A late answer counts like any other. So nobody loses Morning because a mannequin was in the way; what counts is whether he wants to answer her. **It is no choice at the last minute either:** a night of silence, with all her calls heard and all three late answers given, comes to six. Eight of eleven means: every time it was quiet, or a few times when it was not instead. **Who has gone back for somebody twice needs one answer less:** seven. Otherwise the kind player with slow hands, who missed one prompt and one return, would lose both warm endings by a hair. A voicemail heard in an earlier run may be skipped and still counts. Nobody is ever told that she can be answered; the prompt is all there is.

**`clips_night`, 0 to 9: he made something of it.** The film spots of the night up to the roof. The tenth, in c5.05, can still be filmed, but it comes after the text and says nothing any more.

**`night_refusals`, 0 to 7: he did not do as he was told**

| Beat | The refusal |
|---|---|
| c0.01 | looks more than 40° away for 2 s under `DON'T MOVE.` |
| c1.08 | walks out of the hiding place to the guard |
| c3.03 (tape 1) | lets the applause sign pass without clapping |
| c3.04 (tape 2) | presses the prompt that is not "Clap" |
| c3.10 (tape 6) | does not press the last prompt, 12 s |
| c4.07 | calls out, or steps down before the officers have left |
| any pose from Ch. 2 on | raises a hand with `[E]` (it breaks the pose) |

**Only what somebody meant.** Trembling, running out of breath, letting go of a button, nudging the mouse, being caught: none of it is a refusal. In c0.01 looking away counts only after the first "Awww!", when it is clear that it matters. In c4.07 it takes the call or the step; a lost pose is only a death.

**`night_returns`, 0 to 5: he went back for someone**

| Beat | The return |
|---|---|
| c1.02 | picks up the boy's cap and catches up with the family |
| c3.05 | lights the candle N again after the draft |
| c3.08 | stands No. 3 up |
| c3.10 | takes the dry daffodil from the studio floor to Nell's window |
| c4.90 (tape 7) | goes back down for it, then stays 10 s without dancing |

**What was begun can be finished later the same night.** The family is already gone: the cap goes into the box `LOST & FOUND` on the info desk, until closing. He had to run from No. 3: No. 3 is still lying there on the way back. The daffodil stayed in the bag: in c5.05, on the way in, it can still be laid down at Nell's window. Left the tape too early: go in again.

**`doll_in_bag`**: he took Little Echo, in c2.04 or in c4.03. Whoever left her behind meets her once more: she sits at the stock-room door of Toy Kingdom, turned toward the way he went. By then he has seen tape 6 and knows whose voice that is. **`plinth_seconds`, `plinth_input`**: c5.05, section 3.4. **`hand_taken`**: c5.06, section 3.5. The hand can be taken by everybody; only with the doll and three returns does it lead somewhere.

### 2.2 The text on the roof decides three of them
In c4.10 there is one bar of signal and one message. It is **not a menu**. A cursor blinks; the player presses any keys, any buttons, and the letters that appear are Danny's. Above it stand the texts of the spring, and under them, new, whatever he has left unanswered tonight (2.1). Every video he scrolls past on the way there, back to April, says `Unique viewers: 1`. The file's `texts` list is read once, when the first letter is typed, first match wins, and the result is kept as `night_text`.

| `night_text` | Condition | What his thumbs write |
|---|---|---|
| `stage` | `clips_night >= 7 or (clips_night >= 6 and clips_night >= night_answers)` | `can you come get me`, sent. Then a second one: `main doors. leave your headlights on` |
| `come` | `night_answers >= 8 or (night_answers >= 7 and night_returns >= 2)` | `can you come get me`, sent |
| `fine` | otherwise | `can you co`, deleted letter by letter. "...She hates driving at night." Then `im fine go to bed`, sent |

Untouched for 20 s, it writes itself. A player who has filmed nearly everything gets `stage`, however much he talked to her: he asks her to come, and he already sees it as a shot. With six clips it depends on what he did more often.

**When she reads it.** Under the text stands `Sending...`, at 3:12. One bar is not enough for it. In c5.21, with the handle in his hand, the phone buzzes once: `Delivered 4:41 AM`. The set-up it had been asking about since 2023 has gone through (beat sheet, 0.14). So at 3:12 she saw the little dots come up and go away, and for an hour and a half nothing. Then somebody needs twenty-five minutes. Gary gets the call in his kitchen and drives. Or she looks for her keys; at ten to five the count falls to `0` (c5.04), and that is her own front door. At 5:06 a light turns into the lot. Why he does not simply ring her now: `Wi-Fi calling is on. Add an emergency address to make calls.` Calls can come in, none can go out. After the fall in c5.03 the glass is dead except where something lights up by itself.

### 2.3 The order
The file holds the endings in `order`. When the story reaches a `window`, it reads all endings of that window from the top; the first whose `when` is true plays.

| Order | Ending | Window | Condition |
|---|---|---|---|
| 1 | `end.3_number_eight` | c5.05 | `night_refusals <= 3 and night_text != 'come' and not (doll_in_bag and night_returns >= 3) and plinth_seconds >= 30 and plinth_input` |
| 2 | `end.7_take_his_hand` | c5.06 | `doll_in_bag and night_returns >= 3 and hand_taken` |
| 3 | `end.5_viral` | c5.07 | `night_text == 'stage'` |
| 4 | `end.6_morning` | c5.07 | `night_text == 'come'` |
| 5 | `end.4_red_light` | c5.07 | `true` |

`offer` is the condition under which the moment leads anywhere. Without it Danny steps down from the plinth by himself, or Peeky's hand closes round his and does not know where to go. The last entry is always `true`, so every night ends.

**Why Number 8 stands first and still takes nothing from anybody.** It is the earliest window, so it has to come first. But somebody who has a mother on the way, or a doll in the bag and three returns behind him, has people. That night does not end on a plinth just because he stood there too long out of caution. So the moment is not offered to him at all (3.4, A2).

**Never part of a condition:** sanity, deaths, catches, difficulty, time, the number of tapes, chance. Sanity only colors scenes. A third catch in Chapter 5 is no ending any more (section 3.6).

**Expected on a first run.** Simulated, not measured: `tools/story/simulate.py` plays 24,000 nights of twelve kinds of people and their mixtures. How the people behave is guesswork (`tools/story/people.py`), so read the ranges, not the decimals.

| | Ordinary first run | If the guesses about people are wrong | Who gets it most |
|---|---|---|---|
| Morning | 37% | 22 to 48% | those who care for Mom, careful people, people who take breaks |
| The Red Light | 24% | 14 to 33% | sceptics, the reckless, everybody in a hurry |
| Take His Hand | 20% | 12 to 35% | the kind, completionists |
| Viral | 12% | 8 to 21% | streamers, camera addicts |
| Number 8 | 6% | 3 to 12% | camera addicts and streamers, careful people who answer little |

Number 8 is meant to be the rarest: nobody should get it who has not stood there on purpose. In three runs of the model never more than 5 of 1,400 were not at the controls. Kind people who play badly keep more than nine of ten warm endings they have earned. **First-time players do worse:** what they wanted deserved a warm ending in 88 of 100 nights, and they get one in 62. The rest is lost to missed prompts, slips and deaths. If tests show the same, the first thing to change is not a number but how long `[E] Answer` can be seen.

If playtests differ, tune in this order (what each step does in the model):
1. the 30 s on the plinth: at 50 s Number 8 falls to 4%, at 19 s it rises to 12%;
2. the 8 and 7 answers: one more takes seven points from Morning, one less gives it eight, nearly all of it from and to The Red Light;
3. the questions on the roof: one instead of three takes four points from Morning, none at all takes ten;
4. the 7 clips: 8 instead halves Viral.

Do not touch the order.

### 2.4 The file
```
schema     1
variables  name -> { type: int|bool|text, default, min, max | values }   every name a condition may use
counts     counter -> [ beat, ... ]                                      every opportunity of 2.1 (`pose` = any pose from Ch. 2 on)
texts      [ { id, order, window, when } ]                               writes night_text
endings    [ { id, order, window, offer?, when, scene, epilogue, title, filmed_by, menu } ]
```
`Once(counter, beat)` refuses a beat that is not in `counts`. `scene` is the beat id to play. `epilogue`: where the officers are heard: `middle` (inside the ending), `after` (after the credits) or `coda` (voices on black, ten seconds, after the last credit). Section 3.7. `title` is only used in the credits and for screen readers. `filmed_by` is the line of the credit. `menu` names the trace on the menu (section 5). Old ids and numbers (3 to 7) are kept, so saves and tests that know them stay valid.

**Grammar**
```
or     := and ("or" and)*
and    := not ("and" not)*
not    := "not" not | "(" or ")" | test
test   := value (("<=" | ">=" | "<" | ">" | "==" | "!=") value)?
value  := number | true | false | 'text' | name
```
Rules: both sides of a comparison have the same kind; only numbers have an order; a test without a comparison must be yes or no. An unknown name, a wrong kind or a leftover word stops the game's start check with the condition in the message. It never counts as "false".

The evaluator, the counters and the book that reads the file are written: `Condition`, `EndingBook` and `NightCounters` in `Core/EndingRules.cs`, with the nights below as tests in `Tests/EditMode/Core/NightRulesTests.cs`. `python3 tools/story/simulate.py --check` holds the same grammar a second time, reads this file and `endings.json` as they are now, goes through every state there can be (138,240) and refuses 15 broken conditions: exactly one ending each time, all five reachable. Run it after every change to either file.

**Tests to add:** the file loads; every name in it is declared; the last entry is `true`; the sweep above; and these nights. A new row here is a new test there:

| Night | clips | answers | refusals | returns | doll | stays on plinth | takes hand | Ending |
|---|---|---|---|---|---|---|---|---|
| ordinary first run | 3 | 5 | 3 | 1 | yes | no | no | Red Light |
| silent all night, all three late answers | 2 | 6 | 3 | 1 | yes | no | no | Red Light |
| careful | 1 | 9 | 1 | 2 | yes | no | no | Morning |
| careful, and freezes on the plinth | 1 | 8 | 1 | 2 | yes | yes | no | Morning |
| streamer | 9 | 8 | 4 | 1 | no | no | no | Viral |
| films a lot, answers more | 6 | 9 | 3 | 1 | no | no | no | Morning |
| films a lot, answers less | 6 | 5 | 3 | 1 | no | no | no | Viral |
| takes the hand without the doll | 2 | 5 | 3 | 3 | no | no | yes | Red Light |
| obedient | 2 | 3 | 0 | 1 | yes | yes | no | Number 8 |
| said no three times, stays all the same | 3 | 5 | 3 | 1 | yes | yes | no | Number 8 |
| said no four times, and stands there | 3 | 5 | 4 | 1 | yes | yes | no | Red Light |
| reckless and kind | 4 | 6 | 5 | 4 | yes | no | yes | Take His Hand |
| kind, with slow hands | 2 | 7 | 2 | 2 | yes | no | no | Morning |
| kind, and freezes on the plinth | 2 | 4 | 1 | 3 | yes | yes | yes | Take His Hand |
| kind, but walks past the hand | 2 | 4 | 1 | 3 | yes | yes | no | Red Light |

---

## 3. Shooting scripts

Conventions: sound is written before picture when it comes first. `[Film]` is the player's button that stops the picture; it does something in every ending. All lines are ids in `StreamingAssets/lines`; the text here is for reading.

### 3.0 The glass (c5.07, shared by the three endings of the door)
**Place:** `main_doors`. **Light:** the hall black behind him, one emergency lamp; outside, the first blue of the morning, one sodium lamp, turned low, on an empty wet lot, and a weak light from the hall that finds the edge of whoever stands in the doorway. In *Morning*, and only there, it gets lighter while the scene runs: grey, then the first yellow of the night. The cold lamp goes down as it comes. **Camera:** the dead camera stands by the door on nothing, at 2.7 m, REC on. The picture goes back to third person: we are the camera. **Length:** about 100 s.

1. The lift, then the crank, 30% to 100%, without turning round. Behind him, steps, half a beat late. At 60%: "It gets bored if you don't look. It gets bored if you don't look."
2. The shutter is up. Blue light over his sneakers. In the glass: Danny, and far behind him something tall and yellowish. It comes no closer unless the player centers it. The empty plinth from Bellamy's window stands beside the door, tag `8 / DANNY`. Nobody mentions it.
3. He pushes. Three centimeters. A chain ticks against the handles outside. Its paper tag, readable backwards: `HANDOVER. CHAIN AFTER LAST PERSON OUT`. He reads it, and it takes him a moment. "It's on the outside."
4. He turns to us. "...You still got me?" Eight seconds. "...You still there?" His breath makes a small round fog on the glass. Six more seconds of nothing.
5. **[Film]** here: black, 4 s, his breathing, then the picture comes back by itself, as at the fountain. The ending is not decided by it.
6. A light on the far side of the lot. The window is read now.

This is the only door in the game that says no (rule in `13-progression.md`), and it is fair: the chain hung open on the outside handle in c1.07 with the same tag, and one hears it going on, link by link, when the officers leave in c4.07. Nobody is ever asked to find a key for it.

### 3.1 The Red Light (`end.4_red_light`), 5:10 with the officers in the middle
*He told everybody he was fine. One man did not believe it, eight hours late. Then he is home and safe, and we are still here.*

**A. The shoes** (1:50; `main_doors`; third person at 2.7 m)
1. The phone in his hand: `1 watching`. He slides down with his back to the glass, knees up, sneakers toward us. To the phone: "You can go to bed. I said I'm fine." `user_4471829 is typing...` appears. Goes away. Appears. Goes away.
2. **Sound:** a truck engine without hurry, off. One door. Boots on wet asphalt. A whistle knocking on a zipper: the sound of closing time.
3. A flashlight moves along the glass from the left, window by window, the way he did it for thirty-two years. It passes over Danny, who by now holds perfectly still without wanting to. It goes on. It stops. It comes back, low, and rests on his shoes.
4. GARY, a cap and a shadow against the blue: "There they are." He looks at the chain. "That's not even my chain." Bolt cutter. One dull crack, then the chain running through the handles onto the ground.
5. The door opens. Outside air; the first birds. Danny does not get up. DANNY: "...Are you Gary?" GARY: "Who else would I be?"
6. GARY: "I saw your shoes." (If Gary had caught him in c1.08: "You said bathroom. ...Then I saw your shoes.") DANNY: "What?" GARY: "In the booth. Nine o'clock." A breath. "I saw your shoes, and I fixed your curtain, and I went home. I had a whole dinner."
7. DANNY: "...Thanks for the curtain."
8. Gary holds out a hand. If he found him in the booth last night he called him "Sir". Now, low, and with no idea that he has said it: "Come on, son." It is the only time in the game that anybody calls Danny that, except his mother, once, to a policeman. Danny looks at the hand a moment too long. Then he gives him the left one; the right has the bandage. He is pulled up: two grown men, both with bad knees. GARY: "Some lady called the mall. After hours that number rings in my kitchen. Thirty-two years, it never rang once." DANNY: "I told her I was fine." GARY: "She said." He looks for the words, they are not his: "Said the little dots came up, and they went away. I don't know what that means. I just got in the truck."
9. Only if he has touched or looked at the yogurt in the staff fridge: "You eat my yogurt?" "...Yeah." "Good." Or: "You didn't eat the yogurt?" "It said it was yours."
10. Gary's flashlight goes over the shop windows once more and sinks. "I asked one of them once. If she was all right." DANNY: "What'd she say?" GARY: "What you said."
11. They go. Danny in the doorway: "You're not gonna lock it?" GARY: "...No." And over his shoulder, to the dark mall, the same words and the same recording as at closing: "'Night, everybody."
12. Danny stops on the threshold and looks at the camera. Kindly: "You can go. It's okay." He walks to the truck. The picture stays where it is. Open door, chain on the ground, daylight.
13. **The player has control and nobody says so.** Forward: a heavy, hollow step, half a beat late, *from us*. Another. The picture passes over the chain, through the door. It works because Gary was kind and left it open. (Nothing pressed for 20 s: the first step comes by itself.) Hard cut on the third step.

**B. The officers** (1:00; 3.7, shortened: the card, the shelves, the exchange about the sneakers). They run the footage on after Danny has left the shot. "...So why's it still moving?" Cut to black, and in the black there are stripes. That is the answer, and it is the only one.

**C. The closet** (2:20; set `bedroom`, some nights later)
1. Thin stripes of warm light: we look through the slats of a closet door, from inside. It is the closet from the first evening. Hanger wire near our face. **Sound:** water in a pipe, a fan, a house.
2. Between the slats: his desk. Black tape over the webcam, over the power strip, over every small light in the room. The monitor is on, on the analytics page. `Now watching 1`, and under it a clock: **the time of this very run, still counting.** The photo of him and his dad, a Post-it, the warm line under the bedroom door.
3. From the bathroom: "Okay. Brushing my teeth. Two minutes. Nobody does two minutes." He has nobody to say it to and says it all the same. He comes in, barefoot, in a T-shirt and old sweatpants, and sits on the bed. Two of the nine boxes along the wall stand open; a mug has made it as far as the desk. The bandage on his hand is new and white, and somebody has done it who knows how. MOM, from the hall: "You okay?" "I'm fine." Slippers, three steps, away. They stop. They come back. Two shadows settle in the line of light under the door, and stay. Nobody says anything about it.
4. "Mom? Could you turn off the red light, please?" MOM: "Honey, there isn't one." **The red light is where we look.** A small red dot lies on his wall. It goes where the player's eye goes, a little late, like something with weight: over the photo, over the jacket on the door, over his face. There he stops breathing. He looks straight at the slats. "...I'm here?" Close to us, glass turns: the whir of a lens.
5. MOM: "Is it the closet again?" "Mom. I'm twenty-nine." "I know how old you are." A while. "Then don't look at it, honey." He lies down and turns his face to the wall.
6. **The rule turned round.** With Danny in the center (12°): the whir, the dot gets brighter, the fan and the pipe fall silent, he holds his breath. With the eye on anything else (the photo, the note, the jacket, the warm line, the clock) the house comes back, one sound after another. Meanwhile, with pauses: "I wish I'd never done this." "The mall thing?" "...Yeah. The mall thing." ... "You don't have to stay up." "I'm not staying up. I'm just up." Cloth slides down a wall; the two shadows become one wide one.
7. **After 20 s in all without him in the center the closet door begins to move, from our side.** Slowly, politely, the way No. 3 does it. There is no hand in the picture, and nobody in the room has got up. The stripes get narrow. The last one goes over the clock. *Click.* Dark. He breathes out, all the way. The four notes, all four. "...Thanks." **[Film]** does the same at any time.
8. **Someone who cannot stop looking:** the time needed grows to 40 s at most. After 2:30 the warm line widens, slippers cross the carpet, Mom stands in front of the slats and looks right at us and sees a closet. "See? Nothing there." "Thanks, Mom." She closes it. Three notes, not four. In the dark he breathes. Something else does, half a beat late.

**Last image:** the narrowing stripe on the clock. **Credits:** on black, the fan going round. `Filmed by`, and nothing under it.
**It hurts and heals through:** Gary, who comes back for something he let pass; Mom, who hears "I'm fine", goes three steps and turns round.
**Second run:** "You can go. It's okay." is heard as what it is: he knew we could. The closet door in his room, which he pushes shut with his foot in c0.03, now has us behind it. And from the first take on, everybody who says "I'm fine" in this game can be counted.

### 3.2 Morning (`end.6_morning`), 3:00
*He answered her, all night. So he can ask. So she comes, although she promised not to.*

1. The count is `0 watching` since the chapel. Next to it, since the crank, `user_4471829 is typing...`, and it never becomes a message. She put the phone on the seat and drove.
2. Two high beams swing into the lot, much too fast. Wipers going; it is not raining. A door, not closed. A small shape in a coat over a nightgown, against the light. Her face is not to be seen, here or later.
3. Fists on the glass. "Danny! Danny, open the door!" The warm light falls through the door across the floor and reaches the thing in the back of the hall. In that light it is a costume: old foam, a satin ribbon, thirty years of dust. It stops at the edge of the light and does not cross it.
4. He does not move. All night, moving is what killed him. `[E] Knock`: he lifts his hand, puts it on the glass, knocks twice. Her hand finds the place from the other side. (After 15 s he does it alone.)
5. "Stand back. Stand back from it." A jack handle. Once, twice. On the third blow the whole door handle comes off, chain and all, and she stands there with it. "Oh, no. I broke it." DANNY: "They're closed, Mom."
6. The threshold. One breath long neither of them knows how this goes. Then she has him. "I'm here. I'm here." **The fourth note, on a real piano.** It is the first time the sentence belongs to someone else.
7. The first thing she looks at is his hand. She turns it over, sees the bandage, folds his fingers shut over it and says nothing. "...You're in your slippers." She has stepped to his side, so that we see him and not her back, and is putting her coat on him. "Arm." "I wish I'd never done this." "I know. Other arm."
8. Over his shoulder she sees the camera. A hand goes to her hair. "...Is it on right now?"
9. Danny turns round. He comes to us, looks up into the lens like the seven-year-old in the last home video, and he is not afraid of us. "Okay. Close your eyes." **And the picture comes down to him.** By itself, half a beat late, slowly, as far as it can, the way a very tall man bends down to hear what somebody is saying. For the palm it is still a stretch.
10. **[Film]:** the picture goes at once. If not, he waits two and a half seconds and knows us by now. "...The camera too." His palm comes up and covers the lens: headlights, red through his fingers, the edge of the bandage. Then black. In c4.92 his father did exactly this.
11. **Black, sound only**, outdoors: "Is it off?" "Yeah. It's off." "You hungry?" "Starving." "Is there any pot roast left?" "Oh, honey. It's so dry." One car door. The other. The car leaves. Birds. `0 watching` stays for four seconds. Then that goes too. The whole black lasts about a quarter of a minute: the steps start under the third line, the pot roast is said on the way to the car.

**Last image:** light through his fingers. **Credits:** in silence with birds, no music until the last page. `Filmed by`, and nothing under it. **Coda:** ten seconds of voices on black after the last credit (3.7).
**It heals through:** Mom. It costs her the thing she promised him. And through a man of 29 who let his mother pick him up.
**Second run:** the first message of the night is written by someone who has already come once: `i am comi` stands in her box for a moment, is deleted, and becomes `why did you stop talking`. And the palm over the lens in the home video is not Dad being playful any more.

### 3.3 Viral (`end.5_viral`), 3:50
*He filmed everything, so he films this. The same car, the same fists, the same words.*

1. Exactly as *Morning* 2 and 3, the same recordings. Differences: headlights on high beam and well placed, as ordered; and Danny is standing, phone raised, sideways, both hands. The count: `0`, then `1`, then `900`, then `14K`.
2. She breaks the door as in *Morning* ("Oh, no. I broke it." is not in this one; nobody is listening). "I'm here. I'm here." **Three notes.** Over her shoulder his face is lit by the phone. "Oh my God. Mom. Look." In the glass of the open door, small, at the far end of the hall, something yellow.
3. "Are you hurt? Let me see your hands." He holds up the one with the bandage without looking at it, and turns the phone. "They're all here. Look at that."
4. He steps back to see her better. "Can you do that again?" "Do what, honey?" "The door. Like you just got here. I missed it." The engine of her car. Four seconds. "And then we go home." "...Then we go home."
5. She goes outside. He pulls the door shut from inside. The door handle is lying on the ground, in the picture. "One for safety."
6. **Take two.** `REC` is off. "Rolling?" He waits, thumb up, for us: **[Film]** starts it. (15 s without it: "Rolling? ...Oh. It's been on.") She reads it like a sentence from a card: "Danny? Danny, open the door." He: "Perfect. Little louder, and hit it like before." "That hurt my hand." "Just once." In the glass the yellow is nearer. It has its head on one side, like somebody at a rehearsal.
7. **Take three.** "Hang on. Let me get some light on you." He takes her by the shoulders and turns her to her own headlights, so that the dark hall is behind her. Then to us, over the phone: "Lower. ...Little lower. Perfect." **And the picture goes lower.** We do as we are told. **Here, once in the whole game, we see Mom's face**: a tired woman of fifty-two with wet hair at the temples and lipstick on, put on in the car. She looks into the lens. She tries to smile properly. "...Is it on right now?"
8. He reaches up and lays his thumb, blood dried under the nail, over the **red light**. Only the light. The lens stays free, and she looks at the light. "Is it off?" "Yeah. It's off." The same two recordings as in the black of *Morning*; there they were true.
9. So she stops acting. Forehead to forehead, for him alone: "I sat in your chair all night. You need a new chair." While she says it, a long white hand comes out of the dark behind her, a chip out of one nail, and puts her collar straight. She thinks it is his. She leans into it a little.
10. He has seen nothing. He moves half a step to the left, so that the light falls on her. Over her shoulder, to us, almost without voice: "Got it."
11. **Applause**, warm and huge. The picture freezes on her face. A red circle draws itself around it. Title: `I WISH I'D NEVER DONE THIS (MY MOM SAVED ME)`. `40M views`. A small button: save image. Comments: `who plays the mom` / `the handles already on the ground in the second shot. fake` / `the costume in the back gets closer every take. great detail` / `the pause at the end omg give her an award`. The applause stops as if cut. One more, held for five seconds: `nice video`.

**The kind way out.** If the player presses **[Film]** between "...Is it on right now?" and "Got it.", the picture really goes dark. "Yeah. It's off." is true without his knowing. We hear what she says, and cloth being smoothed, and never see her. It goes up all the same: `(AUDIO ONLY)`, a black frame, the red circle around nothing, `2.1M views`, `there is no picture. i listened to the whole thing`, and last `nice video`. Nothing tells the player that this was possible.

**Last image:** her face in the red circle. **Credits:** over a video wall of the same two seconds, each slightly out of time. `Filmed by / DANNY`. **Epilogue:** after the credits.
**It hurts through:** Mom, who does it again because he asks.
**Second run:** the retake in c0.03, a joke about a plate in front of a bedroom door, is now the whole story in forty seconds. She answers before he asks: "Do you need it again?" The camera counts takes at the fountain, too. And whoever looks past Mom this time sees the yellow in every take.

### 3.4 Number 8 (`end.3_number_eight`), 3:00
*He held still for everybody. Now he is very good at it.*

**A. The plinth** (c5.05, 0:30)
1. Danny stands on plinth 8. The inspection is over: Peeky's red light goes out, he turns away, the door `d_studio_gen` stands open with light behind it. Everything the player has learned says: go. **From this moment nothing has to be held:** the pose stays by itself, the breath is free, whatever the player had pressed. Only a movement key or the stick, pushed on purpose, steps down.
2. **Not offered:** after 4 s he gets down by himself, and nothing seems to be missing. He has asked her to come: "I gotta go. My mom's picking me up." He has the doll and three returns: from the bag, small, "Hello! Good luck!", and he climbs down without a word. Four or more refusals in the night, more than half of the seven chances: "Nope. I'm done."
3. **Otherwise nothing happens.** The applause goes on, softer, content. 8 s, lips closed: "...Can I—". 15 s: somebody tells him that he may. `you can get down now danny` at the lower edge of the picture, and across it, bigger, `DON'T MOVE.` (In a `stage` night she is driving and does not write. The phone rings instead, `Mom`, and rings out.) 24 s: one pair of hands clapping. 30 s: that stops too. So whoever is still standing there has known for fifteen seconds that he could go.
4. Any step down before that ends it, and the night goes on. **Who has not refused anything all night** finds his legs slow: the first press does nothing for one second. Then one scrape, and he is down. That second is all this ending ever says about him. **Nobody ends here by accident:** the seconds count in one go from the moment the red light goes out, a reload starts them again, and `plinth_input` is only true if the eyes or the breath were moved on purpose (stick or mouse beyond the dead zone for .3 s, or the breath key) in the last 15 s. Whoever has left the room finds him standing beside the plinth when they come back.
5. The lights go out in rows, back to front. One scrape, very close. It was you.

**B. The window** (2:20; `main_doors`, plinth 8 stands inside the front glass; first person, from inside the mannequin)
1. **Light:** Saturday, a little before midnight. The lot, one sodium lamp, light rain that has just stopped. The edges of the picture are two painted eye holes. Nothing moves when the mouse moves, except the eyes. In the glass, mirrored, behind us in the hall: an open crate, lined with foam, and on its lid a new stencil over the old one: `COLLECTION MOVED: SUN 21 JUNE 0900`. Nobody ever mentions it.
2. Far across the lot, two headlights, low. They stand there.
3. ZOE, alone, hood up, a roll of tape round her wrist. The lamp is behind her; her face is dark until her phone lights it. She smooths a sheet of paper onto the glass, right in front of us, and for a moment there is only paper, seen from behind, and her hands. `MISSING`, reversed. The last line on it: `He does not have his warm jacket.` Then she notices that somebody is standing there, takes it off again and puts it a little to the side. "Okay. Somebody made a you. That's messed up." The phone comes up, she thinks, it goes down again. "I'm not filming. I just... You said Saturday." A shrug. "It's Saturday."
4. She sits down on the curb, back half to us, and scrolls. "I told you I watched your stuff. I hadn't. I did now. This one's my favorite." From the little speaker, mouth full: "I wish I'd never done this." "Ha. ...Okay. That's pretty good." Then not even that.
5. **The mannequins' rule, from the other side.** While she looks at us, every input is dead. When she looks away, any key lifts the right hand by one scrape. Three chances: her video (4 s), the headlights (5 s), her sleeve across her eyes (3 s). After the first scrape she is very still: "...Hello?"
6. She follows our look to the headlights. "That's your mom. She won't get out of the car. She says she promised you." (If he had asked her to come: "That's your mom. She came that night. She got the door open and everything. She says you weren't there." The handle is missing from the door.) She turns back. If we have moved: "...Was your hand like that?" (She means how it is held. It is also whole: no bandage, no cut, a clean seam at the wrist. The player sees it here for the first time, in her phone light.)
7. Gently, because it is all she has: "You've got eleven hundred views now. It's her. She just leaves it on."
8. The last chance passes. The hand is up, at shoulder height, palm out. **If the player used none of the three and waits obediently, after 6 s the hand goes up by itself.** He asks, even if we do not.
9. "Oh my God." And the phone is in front of her face before she knows it, its light red. "Do that again."
10. She turns her back to us so that we both fit into the picture. "Night owls. ...He's waving." She lifts her own hand, to show them. On her screen, wide, side by side: a young woman and a mannequin, one hand up each. `1 watching`. One line under it that she does not read: `he is not`. Far behind her the headlights go up to full. Then they start to move.
11. Hard cut, as in c0.01.

**Last image:** the two hands on the little screen, and the lights coming. **Credits:** over applause that never finds an end. `Filmed by / ZOE`. **Epilogue:** after the credits, with "His mom says he was alone."
**It hurts through:** Zoe, the only one who came because he had said so, and Mom, who has kept a promise six days too long.
**Rules:** nothing says that he died, and nothing says that he did this to himself. He is in there and wants out. The scene is about who can read a raised hand. Whether she gets there before nine in the morning is not said.
**Second run:** the hands of the mannequins that reach for you all night are at shoulder height, palm out. They always were. No. 7 in Bellamy's window has hers half up in broad daylight, and Danny says: "She's waving. ...Hi."

### 3.5 Take His Hand (`end.7_take_his_hand`), 5:00
*He carried the doll, lit the candle, stood the man up, brought the flower. So he knows who the message is for.*

**A. The hand** (c5.06, for everybody)
1. The studio, one spot. On plinth 7 the figure of Nell, painted smile, left hand half raised. (In c5.05 he stood so close in front of her that it looked like his own plinth.) In front of her Peeky, who for the first time does not look at us: his back is to her, the head turned to the empty seats, one hand held out behind him. He has been standing between her and the audience for thirty years and does not know what is behind him. The way to the lift is free.
2. `[E] Take his hand` is there for everybody. Centering him makes it go; looking down brings it back. There is no time limit and no trick. Whoever walks past, eyes on the floor, needs eight steps.
3. **Nobody to lead him to** (no doll, or fewer than three returns): the fingers close round Danny's, careful, and pull: toward the seats, toward the door, back. "I don't know where you want to go, man." After ten seconds the hand opens, finger by finger, and is held out behind him again. Nothing is lost, and nothing explains it.
4. **With the doll and three returns** she speaks by herself, from the bag, clearly, as soon as Danny stands near him: "Sammy? I don't feel good." The applause breaks off. The head turns the wrong way, then another wrong way; a chair falls. He cannot see. He never could, except through what he was recording. Now the hand knows which way it wants to go.

**B. The way** (first person, walking backwards, eyes on the floor; about 60 s, one cable, two steps, eleven meters)
1. A chipped hand in ours, cold, careful. It holds the fingers and leaves the bandaged palm free. "Okay. Step. There's a cable, watch your foot." His step comes half a beat late.
2. The applause swells from the empty seats and he pulls toward it. The player pulls back (hold the stick or the key). "There's nobody there. Come on. This way."
3. "I wish I'd never done this." Two steps. "...Not this. There's a step here."
4. "This is you. Right here." His shoes stand in front of her plinth. Our picture is fogged from inside, as if the lens breathed.
5. `[E] Squeeze`: "Sammy? I don't feel good." No laugh after it this time. Exactly as long as the laugh lasted in 1996, it is quiet.
6. "She was talking to you, man." The hand in ours begins to shake, a dry small rattle. He says nothing more about it.
7. `[E] Tell her`, the same prompt in the same place where on the tapes one could clap. Danny, up to the girl: "He's here." And softer, laying his hand into hers: "He's right here." Two mannequin hands: *tock*. The red light in his eye goes out. The fog leaves the lens.

**C. Nobody minds** (100 s)
1. Now, for the first time in the game, he can be looked at as long as one likes, and nothing happens. A man's suit, a safety pin, four wrong yellows, a gold star that a child stuck on it this afternoon. A sewn mouth. He sits down at her feet, slowly, half a beat late, his back against her plinth.
2. One scrape each, along the row, 6, 5, 4, 3, 2, 1: they sit down. She is the only one who stays up, smiling, as she was told. Danny, up to her, with the exact words that somebody typed to him: "Yeah. You can sit down. Nobody minds." For a while nothing. Then one more scrape, the smallest of all, and No. 7 sits down on the edge of her plinth. She keeps his hand.
3. **Cut to our picture**, third person, 2.7 m. Danny is small down there among all those who sit; only he is still standing, and we are. Then, half a beat late, without the player doing anything, the picture sinks. It comes to rest at the height of somebody who has sat down, beside Sam's knee, and stays there.
4. In Danny's hand the phone lights up: `Mom`. The call pushes the stream off the screen; the number is not zero, it is gone. He picks up on the first ring. "Danny?" "Hey. It's me. Can you come get me?" "It's dark out, honey." "It's morning, Mom." (If he had asked already: "I'm coming. I'm coming, I hit a mailbox." "It's okay, Mom. Slow down.")
5. He takes the candle from the chapel, which he had put down by the studio door when he came in. "I said I'd bring it back." The light goes with him, over seven faces, one after another, over a daffodil if he brought one, and out through the door. It gets dark at our height. One scrape, somebody making himself comfortable. **The fourth note.**
6. Under the credits, tiny, from far up the shaft, the take from *Morning*: "Oh, no. I broke it." So he got out, and we know how.

**Last image:** candlelight leaving across seven faces, all of them sitting. **Credits:** the audience noise of an empty hall, then EndingWarm. `Filmed by / SAM`. **Epilogue:** after the credits.
**It heals through:** Nell and Sam, and a phone that is picked up on the first ring.
**What stays open on purpose:** whether anyone is in the suit; whether she had been calling for help all these years or only for him; who sat down with them.
**Second run:** on tape 6 everybody waves back at a girl who raised her hand to be let off. The player now knows it, and the prompt still says `Wave`. In c1.02 the hug is short: he lets go at once and holds out his hand. "Huh. Short hug."

### 3.6 Being caught in Chapter 5
No ending any more. Each catch plays its scene from `17-blood-and-death.md`; what follows here is how he comes to afterwards. The first catch reloads: a hand pulls up his hood and brushes dust from his shoulder. The second: it sets his feet side by side; from now on there is a round sticker `8` on the toe of his shoe. The last one the difficulty allows (5 / 3 / 2) reloads nothing: he wakes on plinth 8 in c5.05, "...How'd I get up here?", and the inspection begins. If it fails there, only that inspection repeats. Failing makes the player's place in the window ready; it never decides that he stays.

### 3.7 The officers (`ep.01_no_footage`)
Real footage of this run, as before, and two bored voices. Only the talk in the middle changes. The last line stays "...So why's it still moving?" in the first run, except where the table says otherwise.

| After | Where | Exchange |
|---|---|---|
| Red Light | `middle`: between Gary and the closet, one minute, no credits before it | "Says he was alone." "Night guard says he saw sneakers. Under the curtain." "When?" "Nine." "...Nine last night?" A page is turned. Then the last line, and the stripes |
| Viral | `after` | "Says he was alone." "He's got forty million on this." "So who'd he hire?" |
| Number 8 | `after` | "His mom says he was alone." |
| Take His Hand | `after` | "Says he was alone." "Found the card downstairs. All the dummies were sitting down." The last clip is not the day, it is the studio: a light leaves, and the picture sinks from nine feet to three. Last line instead of the usual one: "...Did it just sit down?" |
| Morning | `coda`: black, no picture, no evidence player, ten seconds | "Card stops at five-oh-eight." "Broken?" "No. That's a hand." A click, back, a click. "He's reaching up." "How tall is he?" No answer. (If the player pressed [Film]: "Broken?" "No. Somebody turned it off.") |

---

## 4. Where the cut endings live on

**Supper** (was *Dinner*; `c1.07b_supper`, optional, 0:50). After Mom's call the main doors simply work. First push: "I mean... I could just go home. Nobody'd even know." Second push: he goes. Home is twelve minutes away. His room, the webcam's view, the light on. He gets as far as the desk. "Mom? I'm here." "Oh! Good. Sit, sit, it's hot." Through the open door one hears her lay the table: a plate. A second plate. "Your dad filmed your whole third birthday. Forty minutes of you eating a cupcake." "Who's gonna watch forty minutes of that?" "I watched it last week." A third plate. He stands there between his boxes and has not taken off his bag. "Actually, I gotta run back real quick. I forgot something." "It'll get cold." "I'll be back before it's cold." The front door. The picture stays on the empty room; after a while one plate is taken up, and put down again. Back in the mall at 8:52, half the shops dark, Gary under a half-closed grille: "Forget something?" "...Yeah." It counts for nothing. He has eaten nothing, so everything he says later about being hungry is true, and the player knows from now on what they took him away from. Before the call, the doors work too, but he only stands in the sun for a second and turns round. In a second run there are four plates.

**Occupied** (was *The Closet*; `c2.95_occupied`, once per run, Ch. 2 to c4.06). 75 s in one hiding place with a door or curtain while nothing hunts him, with some input every 30 s. "Okay. New plan. I live here now." "Rent's good. It's quiet. I could get a little lamp." At 45 s a pretzel slides in, warm. At 75 s the door opens. It is No. 3, the hotel doorman. He sees Danny. He closes it again, gently. "...Occupied." The place is safe for the rest of the night, and a hand-lettered card hangs on it. It is the kindest thing a mannequin does, and it is the reason to go back for him in c3.08, where he lies on his face.

**The plate and the knock** (old *Viral*) open the evening in c0.03 as a harmless joke: "Oh, that's good. Can you do that again? But, like, you didn't know I was up." "...I did know you were up." Ends with "...Is it on right now?" "Yeah. It's on." "...Oh. Hi." He deletes the clip.

**The Viewer** is no ending, it is in all of them: [Film] can stop the picture in every one; "You can go. It's okay." is the last thing he says to us at the door in *The Red Light*; "Is it off?" closes *Morning* and lies in *Viral*; `0 WATCHING` is the title of the menu after *Morning*.

**The stranger with the flashlight** (Tori) is Zoe now. The squeezed doll with Danny's voice is his own video on her phone.

---

## 5. The menu
The window with the plinths stays as **scenery**: Bellamy's window at night, seven figures, the eighth plinth empty, the number above it. It counts nothing any more, no slots, no names, nothing to complete. What a night leaves behind is a trace; traces add up, the latest ending also sets how the figures stand.

| After | `menu` | What is different |
|---|---|---|
| Red Light | `black_tape` | a strip of black tape over the REC light in the corner; it peels a little each time the game is started |
| Morning | `door_handle` | the title is `0 WATCHING`; the picture is black until a key is pressed; in front of the glass a door handle with a chain on it; in her box, unsent, `i am comi` |
| Viral | `red_circle` | a red marker circle on the glass, exactly where one's own face would be reflected |
| Number 8 | `raised_hand` | a figure in a red hoodie and an open canvas jacket on plinth 8. It stands still. When the game window loses focus, or a menu page covers it, its hand is somewhere else afterwards |
| Take His Hand | `sitting` | No. 7 is gone from the window; the others sit |

**The very last thing after every ending**, when credits, officers and coda are over: black, one mouse click, `Views: 11`, and the number turns to `Views: 12`. No voice, no music, three seconds, then the menu. After the next ending it goes from 12 to 13. A new game shows the same number in c0.02, and there he wonders about it: "Twelve. Huh. Somebody new."

"Wipe My Memory" removes all traces, the habits and the played endings. Streamer mode shows the same traces; none of them contains anything private.

**Who quits behind the last picture** (credits, officers, coda) comes back exactly there with **Continue**: an ending that was reached is never played again and never lost. What was heard is not heard twice, the credits are not rolled again once they are through.

**After the credits** the game goes to the menu, never straight into a new run. **Continue** then asks "From where?" and lists the chapters of this run by name, "As it was then. What came after it is lost.": each starts from its first checkpoint with everything that had been done by then, so another ending can be reached without the whole night: Chapter 4 for the text, Chapter 5 for the plinth and the hand. It shows no numbers and no hint. The next new game is the second playthrough of beat sheet 0.10.

---

## 6. What must be planted, and where
For the owner of the beat sheet. Order of the night; the right column says who needs it.

| Beat | Plant | For |
|---|---|---|
| c0.01 | looking away is possible and is counted; the hands on our shoulders have a chip out of one nail: his | Number 8, Viral |
| c0.02 | the closet has slats; once a hanger moves; the analytics page is cut off at the lower edge | Red Light C |
| c0.03 | the retake at the door; "...Is it on right now?"; he shuts the closet with his foot; Zoe's voice message about Saturday and his `saturday!!` | Viral, Number 8 |
| c1.01 | "Okay, cut." and 4 s black; "One for safety." | Morning, Viral |
| c1.02 | the boy's cap; the gold star; Peeky's step is already half a beat late | Take His Hand |
| c1.03 | everybody gets "I wish I'd never done this." | all five |
| c1.07 | on the phone, before "Don't come down here": "Do you want me to come get you, after? It's just, it'll be dark."; his answer, "I'm a grown man, Mom. I'm not getting picked up.", which he takes back on the plinth ("My mom's picking me up") and in the car; the open chain and its tag; before the call a banner from Zoe, `saturday question. do you own any light that is not a ring`, he swipes it away | Morning, all, Number 8 |
| c1.08 | Gary's flashlight rests on the sneakers under the curtain for one second; he pulls the curtain straight and says "'Night, everybody." Whoever is seen hears "Sir. Come on."; in the morning the same two notes say "Come on, son." It always happens at the booth: behind the sofa he finds everybody on his first round | Red Light |
| c1.11 | No. 7 has a hand half raised: "She's waving. ...Hi." | Number 8, Hand |
| c2.01 to c4.09 | the eight `[E] Answer` moments with her replies; two unanswered in a row: `i will just be here`; if the last one was answered she gives one true warning in the next dangerous room | Morning |
| c2.02 | after 911 and Mom he tries Zoe, by text: `hey. funny story. are you near merryfield`, `Not delivered` | Number 8 |
| c2.04, c4.03 | taking the doll is a choice; left behind, she says one quiet "Hello! Good luck!" to his back, and sits at the stock-room door in Chapter 4 | Hand |
| Ch. 2 on | a mannequin that reaches does so at shoulder height, palm out; from c3.10 on this can be understood | Number 8 |
| c3.03 | "What if I gotta stop?" "Then you raise your hand, sweetheart! But you won't!" | Number 8, Hand |
| c3.21 | the eighth crate, lined for somebody with a backpack, and its label with the collection on Monday morning | Number 8 |
| c3.04 | 4:06 AM, a young night guard: "You all right, miss?" Nell, lips still: "I'm fine." "Okay. ...'Night, everybody." | Red Light |
| c3.05, c3.08, c3.10 | candle, No. 3 on his face, daffodil; no objective, no reward sound, one soft fourth note under the breath of the room | Hand |
| c3.10 | she raises her hand; "Look at that, she's waving! Wave back, folks!"; the prompt changes from Clap to Wave; "She's not—" | Number 8, Hand |
| c4.04 | Gary's yogurt; the card under the phone: `AFTER HOURS THIS RINGS AT GARY'S` | Red Light |
| c4.07 | "And put the chain back. It's not our mall.", then the chain, link by link | all three at the door |
| c4.09 | the home video for everybody: "Okay, now close your eyes. No looking till I say—" "The camera too!", Dad's palm, "It's closed, bud. I got you. Keep going."; `you can sit down . nobody minds` | Morning, Hand |
| c4.10 | `Unique viewers: 1` under every video back to spring; the questions he never answered, now under `Mom`; the first message the bar lets in is Zoe's, `saturday still on? bringing the good light`, and he does not open it; the text writes itself, `Sending...` | all |
| c5.21 | with the handle in his hand: `Delivered 4:41 AM` | the three at the door |
| c5.01, c5.04 | when she drives: `typing...` without a message, the count falls to 0 in the quiet; the candle: "I'm just borrowing this. I'll bring it back." | Morning, Viral, Hand |
| c5.05 | plinth, 30 s; on the way in the daffodil can still be laid down | Number 8, Hand |
| c5.06 | he stands with his back to her; his hand can be taken by everybody | Hand |

### 6.1 The eight answers
Her message stands, `[E] Answer` under it. He says it out loud, she writes back once, 3 to 8 seconds later. That is all that ever happens, and it is meant to feel good. The answers are written so that they are still true two minutes later. Four of them would not be true any more on the roof; the last column has what he says there. The other four are the same recording.

| Beat | She | Danny | She | Late, on the roof |
|---|---|---|---|---|
| c2.01 | `why did you stop talking` | "Camera died. You're on my phone now. ...Hi." | `hello danny` | "I'm talking. ...Hi. I'm talking now." |
| c2.07 | `is it always that loud` | "I turned most of it off. Is that better?" | `yes thank you` | "That was the arcade. It's off." |
| c2.09 | `was that a movie? it looked nice` | "It's an ad for this place. From, like, the nineties." | `i remember it` | same |
| c3.07 | `your hands are shaking` | "It's cold down here. That's all that is." | `you have a warm one . it is on the door in all your videos` | "They stopped." |
| c3.11 | `you are very quiet` | "I saw something. I don't want to do a bit about it." | `you do not have to` | same |
| c4.06 | `it is so dark now .. keep a hand on the wall` | "I got it. I got the wall." | `good` | "I did. The whole way." |
| c4.08 | `where did you go . it went white` | "I thought I was home." | `not yet` | same |
| c4.09 | `what are you having for dinner` | "Peanut butter crackers." | `that is not dinner` | same |

If he has told her about the crackers on the roof, "...I ate, by the way." stays out.

**One queue for everything she says**, voice, voicemails and messages, so that the 60 s rule holds and no answer is lost to a fast player:
1. 60 s between her voice and any message, in both directions. She cannot write while she talks, and nothing in the game points at it. The rule ends on the roof, when he knows.
2. 40 s between two messages that can be answered. A new one waits until the old prompt has been answered or is gone.
3. A message that has not come when he leaves the beat goes with him into the next one. Nothing is dropped.
4. What she writes because of a habit (`mind_mom_*`) and her warnings wait behind the story, and are dropped if they would hold it up. In c3.01 the warning comes at the top of the stairs, voicemail 3 at the bottom.
5. The tight place is c4.08: "I'll wait for you." (voice), then `where did you go`. In one night of six the message arrives only in c4.22, while he still lies on the floor. That is allowed; it is as true there. On the roof there is time enough: `what are you having for dinner` in c4.09, voicemail 5 in c4.10, and the voicemail would wait. Its second chance is the roof itself.
6. Voicemails and the call have a visible way out, `Hold [{Interact}]: Stop`. Who stops one has stopped it; it can be heard again later, from the start.

---

## 7. What has to be built
The work orders, in building order and by trade, are in `12-integration-endings.md`. Only what this file alone decides stays here.

**Voice treatments** to add in `tools/tts/cast.json`: glass for `e6_mom_04`, `e5_take_mom_04`, `e3_zoe_*`; voicemail for `c0_03_zoe_01`; phone, small and far, for `e7_mom_02`, `e7_mom_03`, `e7_mom_06`; through a door for `e4_mom_07`; none for `e4_slats_mom_01`. For supper, Mom's `e1_mom_*` get the door instead of the laptop lid, and Danny's `e1_danny_*` stay clean. The existing rules already cover the other `e4_mom_*`, the tapes, c4.92 and the officers. New voice: `guard_young` (thirty-six: Gary, thirty years earlier).
