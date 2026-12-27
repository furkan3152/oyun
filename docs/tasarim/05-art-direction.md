# 1 WATCHING: Art Direction (binding, replaces every earlier note on look)

The owner's words, summed up: **psychological horror plus chases. Fear comes from ordinary things that belong to their place: a toy in the toy shop, a mannequin in the clothes shop. Everybody was afraid of mannequins as a child. Characters and places must fit. Lighting matters enormously. The look is neither hyper-realistic nor simple.** "Huggy Wuggy" was a bar for overall graphics quality, not a reference for shapes or characters.

### The look, in one line: cinematic, lightly stylised realism
- **Where between the poles:** real proportions, real materials and film lighting, but edited: shapes a little cleaner, details grouped, surfaces painterly rather than scanned. Think of a very good animated film for adults, or a hand-painted photograph.
- **Not hyper-real:** no pore-level scans, no photo faces, no visual noise in every corner. A face has clean planes, expressive eyes, one or two telling details. This also avoids the uncanny valley for the people we should love.
- **Not simple:** no flat colour, no vinyl or plastic figures, no big heads, no emoji faces, no bare rooms, no single overhead light.
- Where a section below says "real", read it as "true to life in proportion, material and wear", painted with this restraint.

## 1. The rule: one world, one photograph
Characters and places must look as if one camera photographed them on one night in one real building.
- **Real proportions, real scale, real materials.** People are about 7 heads tall with human faces, tired eyes, creased cotton. The mall is a real 1980s American mall, renovated cheaply in the 1990s.
- **Same wear, same dirt, same light.** Every character shares the building's palette, dust and lighting. Test: crop a square with half character, half wall. If the two halves could come from different games, the character is wrong.
- **Restraint.** Muted, slightly yellowed colour. Albedo saturation stays low (HSV S about .55 at most for large surfaces, small accents may go higher). Colour comes from light. The colour language of the signature bible stays valid.
- **Imperfection is specific.** Scuffs where trolleys hit, yellowed plastic, a lamp a shade greener than the rest. Never generic grunge.
- Bright, cheerful things exist only where a real mall has them (toy shop stock, arcade, posters). They are products on a shelf, photographed realistically. Their cheer is what makes the night wrong.

## 1b. Fear belongs to its place
Every place frightens with its own ordinary object, something the player was once afraid of as a child. Nothing walks in from another game.
| Place | Its fear | The childhood memory |
|---|---|---|
| Bellamy's, clothes shop | mannequins, fitting-room curtains, feet under a curtain, your own reflection | "It moved." Hiding inside the coat racks |
| Toy Kingdom | one doll that talks by itself, wind-up toys starting one after another, eyes in rows | the toy that went off at night |
| VoltHouse, electronics | a wall of screens, one showing you from behind; robot vacuums that cross your path | the TV switching itself on |
| Peeky's Playhouse, arcade | tunnels, ball pit, a cabinet calling your name | being stuck in the slide, something in the balls |
| Starlite Cinema | rows of seats, one of them down | not being alone in the dark |
| Food court, cafe | a set table, one warm meal, a chair pulled out | finding your parents gone from the table |
| Corridors, basement | crates of mannequin parts, lamps on timers, a hum that stops | running up the stairs from the cellar |
| Chapel | an angel statue with covered eyes | being seen where nobody is |
| Studio 1996 | a shop window made for people | being stared at |
| Danny's room | the closet door, the webcam light | the closet door |
Rule: first show the object being harmless in daylight, then slightly different, then different while watched by the player.

## 1c. Lighting (as important as any character)
- **Every light has a source the player can point at.** Shop sign, exit sign, vending machine, TV, skylight, phone. No invisible fill that flattens a room; ambient is low and tinted.
- **Every frame has three layers:** a dark foreground, a lit middle, a readable distance. One pool of light the player wants to reach, one dark gap they must cross to get there.
- **One dominant hue and one accent per scene.** Mixed colour temperature inside a room (one tube greener, one warm lamp) keeps it true.
- **Silhouette first:** a mannequin or Peeky is lit from behind or from the side; the face gets light late, or never.
- **Light tells the story:** warm and full by day; shop after shop going dark at closing; islands of light at night; red only when recording; dawn blue at the end. Light that goes out is worse than darkness. A light that comes on far away is worse still.
- **Never murky:** the way forward is always readable at default brightness, black never crushes more than about a third of the frame, volumetric haze stays subtle, no constant flicker (a flicker is an event).
- Contact shadows and ambient occlusion under everything; soft shadow edges that widen with distance; restrained bloom; filmic tone mapping; light grain; no chromatic aberration except through a camera lens.

## 2. Peeky: a costume nobody should fit
What the player must think, in order: "a guy in an old mascot suit" (daylight), "that suit is standing differently", "there is nobody that shape", "I don't want to know what is holding it up."
- **He is a real 1996 walk-around mascot suit**, home-made by the mall's display department: carved upholstery foam under short-pile fake fur, hand sewn. Thirty years old. Once mustard, now dull ochre and brownish at the hem, matted at the chest where children hugged him, bald at elbows, patched in slightly wrong yellow, water-stained.
- **The body inside does not match the suit.** About 2.6 m if he ever straightened, but he stoops: neck forward, head low, as if listening. Limbs are long and thin and the fur hangs off them in empty folds; the chest is hollow; at the shoulders something narrow presses from inside. No belly bulge, no short cute legs, no big round feet: long shins, fur trousers bunched over worn dark shoes.
- **Head:** a heavy oval foam head, slightly crushed on one side, sitting forward of the spine, seam showing at the neck. About a fifth of his height, not a third.
- **Face:** almost no expression, and that is the horror. The smile is a long shallow seam in the fabric, not an open cartoon grin. It was once a small stitched smile; somebody has kept re-sewing it wider with whatever thread they had. Closed, it shows only darkness and, at close range, a few ordinary human-sized teeth, set too far back. It opens only in `kill_lunge` and at c5.01, and then too far, tearing thread by thread. No row of big white teeth in idle.
- **Eyes:** two old glass camcorder lenses, about 5 cm, set deep in dark worn holes, not quite level. No red ring by default: glass with one dull reflection. The iris moves. One small red tally light, in one eye only, when he is recording you.
- **Hands:** real shop-mannequin hands, life size, on wrists that are too long; yellowed gloss lacquer, chipped fingertips, joint seams. They are gentle. They hold things correctly.
- **No bow tie comedy.** A stained satin ribbon with a stitched staff badge: `PEEKY`.
- **Movement:** stillness, then one exact action. He walks as a careful person walks in a costume, half a step late. In the chase he abandons that: the head stays level and locked on you while the long limbs work underneath, hands finding walls, door frames, floor. Fast, quiet, efficient. Never a gallop played for show, never bouncing.
- **What is inside: a mannequin.** The boss of this game is a shop-window mannequin wearing the mall's old mascot suit. The hands say so from the first scene. Clues: a hollow fibreglass knock when he leans on a door, a waist seam under torn fur, no breath on cold glass when he stands still. In Chapter 5 the head seam tears on the shutter and shows, for less than a second, a painted mannequin face with Sam's likeness, looking down. It is never explained.
- **He is the one who moves the shop.** When his lens turns to a window, the mannequins in it change position; toys start up, screens switch on, vacuums cross your path, a repaired breaker is calmly switched off again. The player learns: he does not need to run.
- He is mostly seen in part: a hand round a door frame, a shape too tall behind a rail, two reflections in a shop window. Light him so that shape and glass read first and fur second.
- **1996 version:** same suit new and clean, correctly filled by a person, honest small stitched smile. It should be rather sweet and very real, like a local news photograph.

## 3. Mannequins
Real 1980s and 1990s display mannequins: fibreglass, realistic faces with painted eyes or smooth abstract features, dusty, chipped, seams at wrist, waist and neck, chrome base rods. Life size. No painted wide smiles. What disturbs is posture: a mannequin that stands like a person who has just stopped talking. The damaged variant shows plaster, wire armature and a dark stain, not a red filling. The eight contestants' mannequins carry a recognisable likeness of a real person.

## 4. People
Believable adults, not dolls, not caricatures. Built on the MakeHuman/MPFB base (CC0 core assets) for true anatomy, then lightly stylised: cleaner planes, slightly larger and very expressive eyes with wet reflection, painted skin with soft colour variation instead of pores, hair in believable grouped strands, layered clothes with folds and seams.
- **Danny, 29:** a grown man, ordinary, likeable, short of sleep: jaw and neck of an adult, two days of beard, first lines beside the eyes, a worn canvas jacket open over a washed-out red hoodie, backpack, headphones round the neck (00, 15). Two faces: the one for the camera and the one after it. That difference is the character.
- **Zoe, 27:** sharp, guarded, dark bob with grown-out teal ends, bomber jacket.
- **Nell, 19, 1996:** pale yellow dress, daffodil brooch, contest sash 7, hair of the time. Looks like a yearbook photograph.
- **Ricky Valentine, 45:** real local TV host: tan make-up line at the collar, veneers, good suit, eyes that check where the camera is.
- **Little Echo:** real 1990s vinyl talking doll, scuffed, one eyelid slow.
- Never bruises or marks that suggest abuse or self-harm.
- Motion starts from real motion capture where the licence allows commercial use (CC0 sets, or CMU's original data, which may ship inside a product but not be resold as data; credit it). Hand keying is for what mocap cannot give. Every loop: planted feet, weight, breath.

## 5. Places
The mall must be a place the player has been in. Daytime: bright, warm, busy, a little tacky, a real memory. After closing: the same rooms, lights off in zones, one shop still lit. Real ceiling tiles, sprinklers, exit signs, floor wax sheen, roller shutters, cleaning carts, taped cables. No rounded toy-like bevels on architecture. Darkness is deep but readable: the player always sees where a room continues, and not what stands there.

## 6. Two kinds of fear, one rhythm
- **Psychological (about 80%):** something has moved; the chat sees what you do not; a voice knows a private thing; a room is one object different. Nothing attacks. The game lets the player be the one who looks.
- **Chase (about 20%, short, earned):** each begins from a stillness the player has learned to fear, has a readable route, and changes one learned rule. 45 to 90 seconds. Afterwards real quiet, long enough for the hands to shake.
- Never chase twice in the same way. Never put a chase where a silence would be worse.

## 7. Rejection list for reviewers
Emoji grin; glowing red eyes; big heads; stubby legs; mitten hands; saturated flat colour; smooth plastic skin; photo-scanned skin or uncanny hyper-realism; a threat that does not belong to the room it is in; light without a source; clean new fur; helmet hair; symmetrical teeth on display; posed "monster" stances; characters lit differently from the room they stand in.

## 8. Review of the second character pass (binding for whoever touches characters next)
**Right, do not touch the idea:** Peeky's torch-lit head (worn fleece, hand-sewn mouth, wet black eyes), the painted face behind the tear, the clean 1996 suit in daylight, Little Echo, the cracked fibreglass mannequin with the hole in its head, the worn plush with its price tag.
**Change**
1. **Zoe:** the fringe hides her eyes and the parting shows a patch of bare scalp. She is a person the player must care about: both eyes visible, a natural parting, less volume, dyed ends kept.
2. **Danny:** good face; the hair is a spiky cap with loose tufts at the ears and neck. Fewer, larger, softer locks; clean hairline and neck. The jacket collar floats away from the neck.
3. **Nell:** head too large and hair too wide for the body; check proportions next to a door and next to Danny.
4. **All humans:** relaxed hands and shoulders in the default pose, weight on one leg; nobody stands like a figure in a box.
5. **Peeky:** the brightness of the suit in full light is close to a toy again. In the present day he is never seen in even bright light; dirt, grease and flattened pile stay visible in every state except 1996.
6. **Peeky at the door:** in the picture almost nothing can be read. The first glance shows a door, the second shows fingers and half a head. Give the edge of the head a thin rim of light.
7. **Child mannequins are always fully dressed**, in every scene, preview and store picture. Adult mannequins without clothes have the smooth, featureless body of a shop figure and stand only in store rooms and repair scenes.
8. **Danny's fear is broken** (`v2_humans_danny_phone_fear.png`): the lower teeth stand up like fangs, the brows are angry instead of raised, the mouth snarls. A frightened man of 29: inner ends of the brows up and together, upper lids high with white above the iris, lips pulled back and slightly apart, only the edges of even, ordinary teeth, chin drawn in, breath held. The player must want to help him. Check every mouth shape of all humans for teeth that pass through lips or point the wrong way: open, wide, smile, fear, pain, crying.
9. **His camera smile** is right: a little too wide, and the eyes do not take part. Keep it. It has to look wrong only on second sight.
10. The torn strips on his shoulders in that picture belong to a later state of the clothes. The first tear comes with the first wound (17), not before.

## 9. Blood
There is blood in this game: little, real, always somebody's. `17-blood-and-death.md` is binding for death scenes, wounds and stains and overrules every older "no gore".
