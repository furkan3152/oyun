# Mall, second art pass: review of the first build (binding)

Judged from 24 unlit check views (geometry and plain surface colour only) and 12 lit or baked views of the first build, against `05-art-direction.md`, `08-mall-logic.md`, `13-progression.md`.

**Basis of each point.** Unlit views say nothing about light, roughness or mood. Lit views exist only for the atrium, ground concourse, shops north, Bellamy's, arcade, archive, bedroom and Toy Kingdom. Points 1 to 3 and 5 to 7 come from geometry, colour and layout. Points 4 and 8 are aims, to be checked in lit views before anything is changed.

**Keep:** the warm evening light of the concourse, Bellamy's cove and the bedroom at night, terrazzo ring and glass floor, coved ceilings and skylight, brass railings, channel letters, columns, service corridor proportions, The Living Window front, chapel plan, green shades, all file, zone and material names, the generator structure.

**Change**
1. **Palette is a toy box.** Walls in pure orange, blue, purple, red, yellow. Bring large surfaces to aged, slightly yellowed colours (saturation about .15 to .45): cream, putty, faded teal, dusty rose, oxblood, ochre, brown. One strong colour per room at most, on something small and with a reason. Toy Kingdom, playhouse and arcade may be colourful, as real ones from 1992 are after thirty years: sun-faded, rubbed, repaired.
2. **Rooms are empty boxes.** Every room needs its real construction: suspended ceiling grid with tiles (some stained or replaced), air vents, sprinklers, speakers, cable trunking, skirting, corner guards, wall fixtures and shelving rails, columns with bumps, raised window display floors, back wall with a stockroom door, cash desk zone, changes of floor level and height, niches, partial walls. No straight view from corner to corner in rooms larger than 8 m.
3. **Smileys are everywhere.** Floor, banner, food court, posters. The mall's sign is a modest printed logo from 1992; the smile appears at most three times in the building, and each time means something.
4. **Materials are one flat texture.** Break up with wear by use: polished walking lines, scuffs at trolley height, dirt in corners, patched tiles, faded rectangles where something used to hang, water stain under a pipe. Roughness variation matters more than colour.
5. **Toilets are one hall.** See `08-mall-logic.md` section 1: separate rooms, cubicles with gaps, basins, mirrors, pipes, janitor's closet.
6. **Basement rooms look alike.** Storage, archive, generator, boiler and loading share pillars, floor and ceiling. Give each its own height, floor, light and one large unmistakable thing.
7. **Scale and proportion:** check doors, counters, tiles, plinths and letters against a 1.78 m person in every preview.
8. **Lighting:** by circuit, from real fittings, as in 05 section 1c and 08 section 4. No even wash. Every preview is judged in at least two states: open by day, closed at night.
9. Build from the new floor plan when it is ready (`tools/world/layout_next.py`), districts one by one, and judge only furnished rooms.
10. **Surfaces seen from behind.** The check view paints back faces magenta. It shows them on curtains (fitting room, cinema, The Living Window, bedroom), plants, bunting, light coves, shop window frames and the bedroom carpet. In `game/Assets/Art/Env/manifest.json` 0 of 161 materials are marked `doubleSided`, so as it stands these would be invisible from that side in the game. Turn the faces round, or mark thin things (`doubleSided`), then run the check view again: no magenta left.
11. **Lit views, defects seen:** hard white bars across the concourse floor in the emergency layer (too bright and too wide for a floor strip); strong green wash over everything in the same layer, where a few exit signs should make small pools; shop windows black by day; speckle on the upper floor in the atrium view; the archive almost unreadable.
