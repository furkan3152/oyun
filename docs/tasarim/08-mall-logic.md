# 1 WATCHING: Mall Logic (binding)

The owner: **logical realism.** At night not every shop is open. The building has mall lighting, toilets, order. No shortcuts.
Test for every room, door, lamp and object: *would somebody who works in a mall nod?* The horror only works if the building is right, because then the one wrong thing stands out.

## 1. The building must be complete
| Area | What a real mall has | Rule for us |
|---|---|---|
| Toilets, ground | short corridor without a door, sign, separate **men**, **women**, **accessible / baby change**, a **janitor's closet** | split `restrooms` into these; at least 3 cubicles, urinals and a basin row for the men, 4 cubicles for the women; mirrors, soap, hand dryers, towel bin, floor drain, "cleaned at" sheet with real times and initials, drinking fountain outside. Keep the ids `restroom_mirror`, `restroom_stall`, `hide_stall` |
| Toilets, upper floor | next to the food court | add a smaller block if the plan allows |
| Back of house | shops are served from a rear corridor, not through each other | add a staff corridor behind the ground floor shops if reachability and chases stay sound; bins, meters, grille motors, staff noticeboard |
| Offices | management, lost and found, first aid | small rooms or clearly labelled closed doors |
| Safety | exit signs over every exit, call points, hose reels, extinguishers, sprinklers, smoke detectors, evacuation plans "You are here" | on every storey, at real spacing, correct arrows |
| Services | vending machines, cash machine, benches, bins, directory, planters, dome cameras, PA speakers, cleaning cupboard, floor sockets | placed where people would need them |
| Vacant units | papered windows, "To let", an old tenant's ghost lettering | a dying mall: some units are simply empty and locked |
| Numbers | unit numbers, opening hours on each door, one consistent address, floor names | same facts everywhere: sign, map, receipt, PA |

## 2. Closing time, the way it really happens
Today is the mall's **last day** after thirty-four years. Closing is done by a skeleton staff, so what was forgotten has a reason.
1. Last hour: music, announcements, shops cashing up, chairs going onto tables, some grilles already half down.
2. Closing: shop by shop the lights go off, the grille comes down, a key turns. Not all at once.
3. The guard makes a round: tries handles, checks toilets, stops the escalators with the key switch.
4. Main circuit off. **Night circuit on:** about one fitting in six, exit signs, plus whatever has its own supply: vending machines, one shop sign on a timer, fridge light, cash machine, standby LEDs.
5. Ventilation drops to night mode: the building becomes audibly quieter. Escalators stand still. The lift stays on.

## 3. What is open at night, and why
A place is open only with a reason the player can see. Otherwise it is shut, dark behind its grille, and still worth looking into.
| Place | At night | Visible reason | How the player gets in |
|---|---|---|---|
| Bellamy's | grille down, window spots on a timer until the power goes | normal closing | the story: key or hand crank on the grille motor |
| Toy Kingdom | grille down | normal closing | hand crank, c2.04 |
| VoltHouse | grille down, standby LEDs behind it | normal closing, alarm sticker | the story, c4.02 |
| Bean There coffee | open-fronted unit: rope across, chairs on tables, machine off, cake case empty | it has no wall to close | duck under the rope |
| Food court | seating area always open, chairs on tables; **every counter has its own shutter down** | public space | walk in; one kitchen door wedged with a crate |
| Starlite Cinema | foyer open, box office shut | last screening ended after the shops closed; cleaning cart still in the doorway, popcorn machine not emptied yet (so it is warm, for a perfectly good reason) | walk in |
| Peeky's Playhouse | grille stuck a metre above the floor | motor broken for years, taped note "DON'T FORCE IT" | crouch under |
| Galaxy Arcade | grille down, machines dark | normal closing | its breaker is the task: power brings the grille and the noise, c2.07 |
| Toilets | always reachable | never locked | lights on a motion sensor: they switch on for you, and go off if you sit still |
| Security | dark, door ajar once the guard has gone | he left in a hurry on the last day | nobody has a reason to go there until the cameras matter, c4.04; early visitors find something small and true |
| Service doors, stairs | unlit, look like background | staff areas, no signs for shoppers | the task leads there (power, water, voices); found early they are open, dark and uninviting |
| Vacant units | locked, papered | nobody has rented them since 2019 | never |
**Access never feels like a barrier to the player: `13-progression.md` section 1b has the last word.** Where the table says shut or locked, that is how the building looks after closing, not a gate the player has to beat; the way in follows from the task (a breaker that moves the grille, a passage from the shop next door, a grille left half down).
Doors that never open say so at a glance: chain, papered glass, no handle. Never an invisible rule, never "it won't budge" on a door that looks usable.

## 4. Light, by circuit
Every fitting belongs to a named circuit: `main`, `night`, `shop_<id>`, `exit_battery`, `vending`, `generator`, `story`. States switch circuits, never single lamps by magic.
- **Open:** all of `main` and `shop_*`. Skylight.
- **Closing:** `shop_*` one after another, then `main` in rows.
- **Closed night:** `night` + `exit_battery` + `vending` + a few window timers. Large dark stretches between pools.
- **Power cut:** `exit_battery` only (green, low), vending dies, phone light. Batteries weaken as the night goes on.
- **Repaired breaker:** exactly that circuit returns. The player should see from the gallery which part of the mall they brought back, and later see it go off again.
- **Generator:** a third of `main`, slightly unsteady and greener, back-of-house first.
- Typical fittings: recessed 60 x 60 cm ceiling troffers in shops, downlights in soffits, cove light in the concourse, high-bay lamps in the loading bay, bulkhead lamps in stairs, vapour-tight tubes in service corridors, mirror lights in toilets. Correct spacing and mounting height.

## 5. "Why doesn't he just...?"
The game answers each question once, briefly, in the world and never in a lecture. If there is no good answer, the story changes.
- **leave by the fire exit?** Fire doors open from inside by law, so it must be explained: the handover contractor has chained the outside on the last day; the note is visible through the glass.
- **break the glass doors?** Outer security shutter behind laminated glass.
- **phone someone?** What works, what does not, and since when must be consistent with the story's phone state.
- **wait for morning?** Nobody opens this building tomorrow.
- **switch on the lights?** The panel is behind a locked door and the first breaker needs the fuse.
- **hide in a shop?** He can. Hiding is a real tactic with a real cost.
- **where are the staff?** One guard, seen leaving, his car's tail lights through the entrance.

## 6. Order and wear
- Things stand where somebody put them: trolleys nested, wet-floor sign by the damp patch, bins under the counter, stock in the back room, rubbish bags near the service door.
- Real dimensions: doors 0.9 to 1.0 m by 2.1 m, counters 0.9 m (bar 1.1 m), corridor 2.4 m or more in public areas, cubicle 0.9 x 1.5 m, seat 0.45 m, handrail 0.9 to 1.0 m, steps 0.17 / 0.28 m.
- Wrong things are rare, exact and deliberate: at most one per room. Since everything else is right, players will notice.

## 7. Size and progression
`13-progression.md` is binding together with this file: districts, hiding places, items, tasks, stages of the night. The building grows to about twice the first plan.
