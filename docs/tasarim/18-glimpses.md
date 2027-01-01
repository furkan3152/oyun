# 18 Glimpses

Something watches in secret. Half a face and four fingers at the edge of a door that stands ajar, round a corner, behind the glass of a shop. You look, and it draws back. It happens a few times in a night, so rarely that nobody can count on it.

Code: `Story/Night/Glimpses.cs` (the places and the rules), `Story/Night/GlimpsesShow.cs` (what happens in the building). Lines: `lines/glimpses.json`. Tests: `Tests/EditMode/Story/GlimpseTests.cs`.

## 1. The list

Six slots. A slot is one glimpse; it has two or three places and uses one of them. Most nights will show four or five, because the rules in section 2 say no quite often.

Distances are metres between the player and the edge. All positions are in the code, in world coordinates (x east, z north).

| Slot | Beat, seconds | Place | What is seen | Distance, light | Trace |
|---|---|---|---|---|---|
| **first** | c2.05, to 60, on the way to Bellamy's | `stairs_ground`: the stairs door at the west end of the street, straight ahead, ajar by 55 cm. He stands there before the player can see the door | four fingers on the leaf, half a face | first seen at about 14 m, dark: it can be denied | the door is shut |
| | second night | `stairs_wide`: the same door stands 85 cm open, he looks round the other side of the leaf | the same | the same | the same |
| | when the stairs door cannot be seen, which is nearly always: kiosks and pillars stand before it | `stand_corner`, `stand_low` (second night): the corner of the closed stand at the west end | the same | 9 m and more | finger marks |
| | who goes from the toys through the door in the wall, which is nearly everybody | `fitting_edge`, `fitting_low` (second night): the opening of the fitting rooms at the end of that way, where he has to go in next. He stands there before the door is pushed open | half a face, four fingers | about 15 m, straight ahead | nobody is in there |
| **coats** | c2.07, to 40, from the toilets to the escalator | `coats`: the window of Bellamy's, in the light he has made himself, straight ahead for 20 m | a figure that has turned its head to him. When he has looked away the window is empty | 38 to 20 m, lit | none; hangers move if he is near |
| | second night | `coats_film`: one step further | the same, one arm up as if it held a phone | the same | the same |
| **ring** | c3.21, to 120, the corridor round the chapel | `ring_ahead`: the corner at the far end of the way he walks or runs. He stands there before the player comes round the first corner | Him | first seen at 15 m, torch and green signs | finger marks, a cup of coffee |
| | who looks at everything (LOOK +) | `ring_behind`: the corner he has just turned. She writes | Him | 7 m | the same |
| **glass** | c4.01, to 40, from the lift to the front doors | `volt_glass`: behind the glass of the TV shop, behind his back. She writes. He goes into that shop next | Him, half a face beside the pillar of the window | 12 to 18 m, half the lamps | a pretzel behind the pillar |
| | second night | `volt_low`: the same window, he is bent | the face hardly above the player's own | the same | the same |
| | who walks straight to the doors and has the window behind him | `wc_corner`, `wc_low` (second night): the corner of the passage to the toilets, ahead of him | half a face, four fingers | ahead, half the lamps | finger marks |
| **plush** | c4.02, to 60, across the hall to the TV shop | `plush`: the right window of Toy Kingdom. The big plush always sat in the left one | there are two of them, and this one faces him. When he has looked away there is one | 28 to 15 m | none |
| | second night | `plush_outside`: it sits in front of the glass | the same | 26 to 14 m | none |
| **own_door** | c4.23, to 50, the first look at how he lives | `own_frame`: the plain door the player has come through stands a metre open behind him. It creaks once | Him, bent, looking into his own house | 7 m, behind the player | the door stands a hand further open |
| | the door swings the other way | `own_door`: the leaf of the same door | the same | the same | the same |
| | second night | `court_corner`: he is at home already. The corner of the food court, straight ahead when the door opens | Him, upright | first seen at 17 m | finger marks |

After the shutter has come down again in c4.01 he sits upstairs and holds the button. So the glimpse behind the glass is before that, and he is nowhere else until the player has found him.

Looked at and left out: c2.06 (he stands under the lamp himself), c2.10 (speech, figures that hunt, falling lamps), c3.04 (the can in both hands, a figure that stalks), c4.08 (he was seen in c4.07). Nothing is planned in the rests: c2.03, c2.09, c2.22, c2.23, c3.03, c3.05, c3.11, c4.04, c4.09, c4.22, c5.04. Nothing after c4.23. The mirrors are never used.

## 2. When it may happen

All of these have to be true. If one is not, nothing happens and nobody hears of it.

For all of them:

- Story mode, one player. Speedrun and co-op have no glimpses.
- Not used yet. One per slot and night, one per beat. That one was used survives a death.
- No scene, no tape, no camera that is held for him, no hunt, and **90 s** since the last one.
- He himself is nowhere else.
- 120 s since the last glimpse.
- The place is there in this mall (section 5), the player is in the right room and at the right distance.

For him, not for figures and toys:

- **Three minutes** since any scene showed him (one minute for the four places of **glass**: the lift scene before it always shows him, and with three minutes this one could never happen). This and the 90 s are kept over a death: who was caught by him has seen him. The man in the suit on the tapes of 1996 does not count.
- 8 s since a save or a death has put the player here. When he walks into the beat there is no such wait, his ways are short.
- Nobody speaks, also not on the phone.
- His hands are free: no minigame, nothing he holds on to, no pose, no film, not the can. A torch or the winding handle in his hand does not matter.
- He does not read, has not opened the phone, does not hide, and he is at the keys (15 s without input: wait). No glimpse of him is ever seen from a safe room.
- The face can be seen from the player's eye and nothing else of him, the player does not look at that spot already, and he is not running so close that he would find him. Or he stands there already while nobody can see any of him (`There`; where the player can see the place all the time he comes as at any other edge): then he is taken away again without a trace when somebody begins to speak, and nothing has been used up.

A figure and a toy are put there while nobody sees it, and never move. A voice or a task does not matter to them, and they are not him: the three minutes do not count.

A beat's window can pass without a glimpse. That is fine. It is not made up for.

## 3. What he does

1. **Before.** A door that has to stand ajar is set while nobody sees it, one second before. Caption: `[a door, somewhere, a hand wide]`.
2. **He comes.** 2.4 s. Four fingers on the edge, then half a face, then nothing moves. Or he stands there when the player comes round the corner. The room gets quieter. Only the door behind the player creaks, once, `[a door, still settling]`: without that nobody would turn round.
3. **He stays.** 6.5 s. This is the only thing the difficulty changes: Viewer 8, Lost 5.
4. **He answers.**
   - Looked at straight for half a second (within 9 degrees near, 6 from 14 m on): he draws back. 2.8 s, slowly, the face first and the fingers last. He is not frightened. He is polite.
   - Only in the corner of the eye: he stays 1.6 times as long.
   - Nearer than 6.5 m, or so fast that the player would be within 4.5 m before he is behind the wall: he draws back. From somebody who runs in 1.5 s.
   - The player steps aside so far that the wall would not hide him any more: he draws back.
   - Somebody speaks, a hunt begins, the phone comes up: he draws back, as slowly as always.
5. **He is gone.** He disappears only behind the wall and only while nobody can see him there. The sound of the room comes back over 3 s.

His eyes are off, he feeds on nothing, never begins to perform, and nothing of this counts for a hunt. That is all in the pose (section 6), so nothing has to be put back. Only the old rule holds as everywhere: who stares at him pays a little for it.

**A scene that needs him takes him at once.** The scene calls `Appear`, or changes his state, his place or his way; that alone drops the pose, and the glimpse lets go in the next frame. Such a scene gets him as `Appear` makes him, able to kill if the scene wants it. When the beat ends and the player does not see him, he is taken away before the next one is set up; if the player does see him, he draws back as always unless the next scene wants him. A scene that asks for `State == Dormant` in the first seconds of the beat after one of these would find him busy: today there is none.

Figures and toys do it the other way round. They never move while he looks. They are there when he looks, and when he looks away for 0.7 s they are not.

## 4. What is left

- **Not noticed:** a trace. The door is shut now, or stands a hand further open. At a wall: four finger marks of a dusty glove at a height of 2.1 m.
- **Whoever walks there finds nobody.** Within 4.5 m of a door: it moves by four centimetres and creaks, `[a door, still settling]`; or the latch falls, `[a latch, falling into place]`.
- **Once in a night** something small and kind stands where he stood: a cup of coffee (ring) or a pretzel (glass). The first of the two that happens gives it. `[something is set down, carefully]`. Nobody says a word about it and it is good for nothing.

**She sees it first, twice.** If he has not noticed it after about three seconds and the stream is live, `user_4471829` writes one line. The normal rules for her chat hold (never within 60 s of her voice).

- ring, `ring_behind`: `somebody is at the corner behind you . is he with you`
- glass, both places: `behind you . in the shop window . is that one of theirs`

The first time this is a stranger who sees more than is good. On replay it is a mother who asks about her son's friend. There are no new spoken lines.

## 5. Which place, and for whom

The habits of the night (`10-player-mind.md`) choose, there are no dice.

| Player | What he gets |
|---|---|
| looks at every door (LOOK +) | the one behind his back: `ring_behind` |
| runs (HIDE −) | the one at the far end of the way he runs: `ring_ahead` |
| walks on and looks at nothing | he misses most of them. He finds doors that are shut now, marks at 2.1 m, a cup of coffee |
| turns round at once | a face that draws back, every time a little too slowly to be a mistake |
| goes there | nobody, and a door that has not come to rest |
| second night | in every slot another place than the first night would have taken |

The best place has the first two thirds of its time for itself. Only then the other places of the slot are open too: otherwise the one he passes first would always win. A place that is not in this mall keeps nobody waiting, and a place on a way from which the best one cannot be seen (`Aside`) need not wait for it. While he is there nobody says a word about nothing: the line at the door of Bellamy's waits until he has gone (`StoryState.Watched`).

**The place has to be there.** The first time a place is asked for, it is held against the plan of the mall: his rooms exist and are where he will stand, the floor is free (0.26 m around his feet, at the height of knee, hip and chest), there is a wall or a leaf to hide behind and air in front of the edge, the door exists and its leaf ends where his hand will be. If not, this place is out. In play the sight lines are asked once more with the real walls. A mall that is built differently simply has no glimpses there.

They are made and checked for the larger mall (`tools/world/layout_next.json`). In the smaller one the plan has room for all but the three of **own_door** (there is no east wing); whether they can be seen there is not checked, the eye of the player decides in play. `volt_glass` counts on the grille of the TV shop being down, as it is until c4.02.

## 6. His body

`PeekyActor` has new poses for it: `glimpse_left` and `glimpse_right` (which hand is at the edge), with `_low` for doors of 2.1 m, `_there` when he stands at the edge from the first moment, `_back` for the withdrawal and `_back_quick` when somebody runs towards him. While one of these is on, in the state Display and without a way to go, his brain rests: no attention, no lens, no breath, no performing after 20 s. The point he stands on is 0.6 m behind the edge and does not move; the body glides 0.63 m sideways behind the wall. `idle_peek` is not used here: in play it only bends him forward.

## 7. Adding one

One entry in `GlimpsePlaces.All`: the edge, the way he faces, `Left` if the edge is at his left hand, the rooms, the beat and its seconds. Then two or more points of the player's way in `GlimpseTests.ways`. The test says whether he stands free, is hidden, and can be seen. Walls in the plan reach 12 cm further into an opening than its number says.

Walk the way first: a place 80 degrees beside the way is seen by nobody. One behind the player's back needs a line of hers or a creak. Do not use a beat that needs him in its first minute, a rest, or the 40 s before one of the five jumpscares. Not more than eight.
