# 18 Glimpses

Something watches in secret. Half a face and four fingers at the edge of a door that stands ajar, round a corner, in a bright doorway. You look, and it draws back. It happens a few times in a night, so rarely that nobody can count on it.

Code: `Story/Night/Glimpses.cs` (the places and the rules), `Story/Night/GlimpsesShow.cs` (what happens in the building). Lines: `lines/glimpses.json`. Tests: `Tests/EditMode/Story/GlimpseTests.cs`.

## 1. The list

Eight slots. A slot is one glimpse; it has one to three places and uses one of them. Most nights will show six or seven, because the rules in section 2 say no quite often.

Distances are metres between the player and the edge. All positions are in the code, in world coordinates (x east, z north).

| Slot | Beat, seconds | Place | What is seen | Distance, light | Trace |
|---|---|---|---|---|---|
| **first** | c2.05, 8 to 45, on the way to Bellamy's | `hall_east`: the east side of the opening to the front hall, across the whole atrium | Him, half a face. The cardboard one of him stands beside it: it can be denied | 14 to 28 m, behind the pool of moonlight, half dark | four finger marks on the wall at 2.1 m |
| | if that is not possible | `hall_west`: the other side of the same opening | the same, without the cardboard | the same | the same |
| | second night | `stairs_ground`: the stairs door at the west end of the street, ajar by 55 cm | fingers on the leaf, half a face | about 14 m, dark, only from the last steps before Bellamy's | the door is shut |
| **coats** | c2.06, 8 to 70, passing the window of Bellamy's | `coats`: behind the first rail | The figure he has just backed away from. It has gone back to its coats, as the scene says. Its head stands above them and faces the street | 5 to 12 m, the light he has just made | the coat hangers move when it has gone |
| | second night | `coats_phone`: one rail further | the same, one arm up as if it held a phone | the same | the same |
| **stairs** | c2.10, 8 to 150, the way down | `landing`: the upper stairs door, wide open; he looks round the leaf, down to the landing where the player is | Him, bent, above the player | 7 to 14 m, green sign | the door is shut |
| | who looks at every door | `starlite`: the edge of the cinema foyer he has come out of, behind his back | Him, upright | 15 to 20 m, half dark | finger marks |
| **ring** | c3.21, 8 to 150, the corridor round the chapel | `ring_ahead`: the corner at the far end of the way he walks or runs | Him | 17 to 9 m, torch and green signs | finger marks |
| | who looks at every door | `ring_behind`: the corner he has just turned | Him | 7 to 11 m, from the last steps before the loading door; he is seen by somebody who stops there and turns | finger marks |
| **shelves** | c3.04, 8 to 240, when the tape is over | `shelf_end`: the end of the last shelf of the archive | Him, bent, the hand on the shelf | 7 to 16 m, the light of the TV | none |
| | second night | `shelf_gap`: between two shelves on the other side | the same | 9 to 11 m | none |
| **washrooms** | c4.01, 8 to 40, between the lift and the shutter | `washrooms_west`: the only bright door of the street | Him, dark against white tiles | 7 to 13 m, bright behind him | finger marks |
| | second night | `washrooms_east`: the other side of the same door | the same | the same | the same |
| **window** | c4.08, 8 to 90, along Toy Kingdom | `plush`: the big plush in the shop window | It has turned and faces the player, wherever he is. Second night: its back is to the glass | 4 to 15 m | it stands as always |
| **own_door** | c4.23, 8 to 60, the first look at how he lives | `own_frame`: the plain door the player has come through stands a metre open behind him | Him, bent, looking into his own house | 7 to 20 m, behind the player | the door stands a hand further open |
| | the door swings the other way | `own_door`: the leaf of the same door | the same | the same | the same |
| | second night | `portraits`: the end of the cloth in the portrait studio | the same, in front of the player | 11 to 21 m | none |

After the shutter has come down again in c4.01 he sits upstairs and holds the button. So the glimpse at the washrooms is before that, and he is nowhere else until the player has found him.

Nothing is planned in the rests: c2.03, c2.09, c2.22, c2.23, c3.03, c3.05, c3.11, c4.04, c4.09, c4.22, c5.04. Nothing after c4.24. The mirrors are never used.

## 2. When it may happen

All of these have to be true. If one is not, nothing happens and nobody hears of it.

- Story mode, one player. Speedrun and co-op have no glimpses.
- Not used yet. One per slot and night, one per beat, eight in a night at most. That one was used survives a death.
- Eight seconds after the beat began.
- Nobody speaks, also not on the phone. No scene, no tape, no camera that is held for him.
- His hands are free: no minigame, nothing he holds on to, nothing heavy, no pose, no film.
- He does not read, has not opened the phone, does not hide, and he is at the keys (15 s without input: wait).
- No hunt.
- 150 s since the last glimpse.
- For him, not for figures and toys: he is nowhere else, **three minutes** since any scene showed him, **90 s** since a hunt. The man in the suit on the tapes of 1996 does not count.
- The place is there in this mall (section 5), the player is in the right room and at the right distance, the face can be seen from his eye, and nothing else of him.
- The player does not look at that spot already. It never pops up in the middle of the picture.

A beat's window can pass without a glimpse. That is fine. It is not made up for.

## 3. What he does

1. **Before.** A door that has to stand ajar is set while nobody sees it, one second before. Caption: `[a door, somewhere, a hand wide]`.
2. **He comes.** 2.4 s. Four fingers on the edge, then half a face, then nothing moves. The room gets quieter. No other sound.
3. **He stays.** 6.5 s. This is the only thing the difficulty changes: Viewer 8, Lost 5.
4. **He answers.**
   - Looked at straight for half a second: he draws back. 2.8 s, slowly, the face first and the fingers last. He is not frightened. He is polite.
   - Only in the corner of the eye: he stays 1.6 times as long.
   - Nearer than 6.5 m, or 11 m when the player runs: he draws back.
   - Somebody speaks, a hunt begins, the phone comes up: he draws back, as slowly as always.
5. **He is gone.** He disappears only behind the wall and only while nobody can see him there. The sound of the room comes back over 3 s.

He is never lethal here, his eyes are off, looking at him feeds nothing, and it does not count for any hunt.

**A scene that needs him takes him at once.** The scene calls `Appear`, or changes his state or his place; the glimpse sees that in the next frame and lets go without touching him. When the beat ends he is taken away before the next one is set up.

Figures and toys do it the other way round. They never move while he looks. They are there when he looks, and when he looks away for 0.7 s they are not.

## 4. What is left

- **Not noticed:** a trace. The door is shut now, or stands a hand further open. At a wall: four finger marks of a dusty glove at a height of 2.1 m.
- **Whoever walks there finds nobody.** Within 4.5 m of a door: it moves by four centimetres and creaks, `[a door, still settling]`; or the latch falls, `[a latch, falling into place]`.
- **Once in a night** something small and kind stands where he stood: a cup of coffee (ring), a folded stack of cloth (shelves), a pretzel (washrooms). The first of these three that happens gives it. `[something is set down, carefully]`. Nobody says a word about it and it is good for nothing.

**She sees it first, twice.** If he has not noticed it after about three seconds and the stream is live, `user_4471829` writes one line. The normal rules for her chat hold (never within 60 s of her voice).

- first, `hall_east`: `is that one cardboard too . by the doors`
- ring, `ring_behind`: `somebody is at the corner behind you . is he with you`

The first time this is a stranger who sees more than is good. On replay it is a mother who asks about her son's friend. There are no new spoken lines.

## 5. Which place, and for whom

The habits of the night (`10-player-mind.md`) choose, there are no dice.

| Player | What he gets |
|---|---|
| looks at every door (LOOK +) | the ones behind his back: `starlite`, `ring_behind` |
| runs (HIDE −) | the one at the far end of the way he runs: `ring_ahead` |
| walks on and looks at nothing | he misses most of them. He finds doors that are shut now, marks at 2.1 m, a cup of coffee |
| turns round at once | a face that draws back, every time a little too slowly to be a mistake |
| goes there | nobody, and a door that has not come to rest |
| second night | in every slot with more than one place, another place than the first night would have taken; the plush shows its back |

The best place has the first two thirds of its time for itself. Only then the other places of the slot are open too: otherwise the one he passes first would always win. A place that is not in this mall keeps nobody waiting.

**The place has to be there.** The first time a place is asked for, it is held against the plan of the mall: his rooms exist and are where he will stand, the floor is free (0.26 m around his feet, at the height of knee, hip and chest), there is a wall or a leaf to hide behind and air in front of the edge, the door exists and its leaf ends where his hand will be. If not, this place is out. In play the sight lines are asked once more with the real walls. A mall that is built differently simply has no glimpses there.

They are made and checked for the larger mall (`tools/world/layout_next.json`). In the smaller one the plan has room for all but the three of **own_door** (there is no east wing); whether they can be seen there is not checked, the eye of the player decides in play.

## 6. His body

`PeekyActor` has new poses for it: `glimpse_left` and `glimpse_right` (which hand is at the edge), with `_low` for doors of 2.1 m and shelves, and `_back` for the withdrawal. The point he stands on is 0.6 m behind the edge and does not move; the body glides 0.63 m sideways behind the wall. `idle_peek` is not used here: in play it only bends him forward.

## 7. Adding one

One entry in `GlimpsePlaces.All`: the edge, the way he faces, `Left` if the edge is at his left hand, the rooms, the beat and its seconds. Then two or more points of the player's way in `GlimpseTests.ways`. The test says whether he stands free, is hidden, and can be seen. Walls in the plan reach 12 cm further into an opening than its number says.

Do not use a beat that needs him in its first minute, a rest, or the 40 s before one of the five jumpscares. Do not add a ninth.
