# Open work (state of 28 December 2026, gone on with on 1 January 2027)

The work folder outside the repository still exists. `tools/dev/run/` keeps the scripts for building and for test runs; they expect a work folder `/tmp/ow-work` with a Unity copy in it and must be adapted.

## Where each piece of work stands
1. **Alone, the whole night:** played from c0.01 to the menu with all five endings by the automatic player, by two examiners, without picture and sound. EditMode 1976 of 1977 (one skipped) before the changes of the last hour. Section "people who play badly" of the integration notes.
2. **Ten places where a person would give up** (list below): begun. In the code since then: a new place for the glimpse `first` at the fitting rooms, more words in the test log. Read `git log` and the notes for the rest; no report was written, so check each of the ten.
3. **Pictures of chapters 2 to 5, the endings and the deaths in the running game: never looked at.** The most important open thing.
4. **Night for two:** one clean run from start to ending (36.6 game minutes), all three endings reached, two of them in part runs. Open:
   - the plan `one_hand` (holding on to his hand) ends in `end.co_two` instead of `end.co_one` (three runs). Changes for it in `CoopNight3.Parted.cs` and `Core/Coop.cs` are in and have not been proven;
   - NullReference in co3.05 on the guest (seen before the last changes); a run in which the guest was cut off 18 times ended with 2335 errors on the host in co3.05, the first ones from the text of the interface (`TextUtilities.GetTextCoreSettingsForElement`);
   - memory of the guest grew by about 1 GB every 30 seconds after it hung in co2.02; cause unknown. Watch the memory of every run;
   - whole runs with a bad line, with cut-offs and with the host gone; nobody has played it by hand or over the internet.
5. **Weight for phones.** DONE (1 January): `StreamingAssets/sight.json` is new, made from the models of today (8708 things and parts, 949 of them new; no input changed while it ran). The old map left out small and distant things that are in view; the new one aims at them too and shows more. Counted with it: 192 of 240 places inside the budget (80 percent, aim 90), the worst 1.40 times over; in chapters 0 and 1 only 10 of 26 inside, the worst 1.27. With the old map it was 198 of 240, counted twice. STILL OPEN: no number from the engine. **FAULT, repaired on 1 January (not yet seen in the engine): holes in the floor and ceiling of the large halls on phones.** `World/Merged.cs` makes a room lighter as a whole and cuts it into parts afterwards; where two parts stand at different levels a large triangle is drawn by neither. Worked out with the real models: up to 0.9 percent of all directions in `concourse_g`, 1.1 in `concourse_f`. Remedy, now in the code: each part is cut out first and made lighter by itself (0.03 and 0.14 percent left, 1 to 2 percent more triangles). It compiles; it has not run in the engine.
6. **Second phone package.** DONE (1 January), checked by a second person by reading: the icon (an empty third layer is safe, read in the engine's own code), the added shader, the clearing of the key variables. The three `apk_` files in `tools/dev/run` are changed, and `apk_make.sh` does everything from the project to the looked-at package; rehearsed with a stand-in for the Editor, not with the real one. STILL OPEN: not built. First the remedy of point 5. It needs 9.5 GB of free memory and 4.4 GB of disk. Planned at 463 million bytes, limit 480; the moves for two, the stand-ins and the new states of the hands came after that plan and are in it too, so it may come out larger. Whether the Mali-G52 reads wide-range ASTC is likely but not proven; if not, the game unpacks the light maps, which is acceptable for a test. The counter of the package says which.
7. **Hands, stance and clothes of the people** are repaired in the models and never seen inside the mall.

## Where a person would most likely give up
Small repair games by hand; last inputs of the endings; c3.07 valve kills nearly everybody the first time; c5.02 loop repeats too much; c4.23 repeats 130 s after a death (c5.07 160 s, c3.11 100 s after quitting); c3.03, c3.04 and c3.10 without the fuse: dark television for 90, 150 and 80 s; c4.09 from the roof into a locked corridor; c2.07 four deaths for whoever never hides; hunters in narrow doorways (c4.06); short scares of 6 to 9 s (c2.06, c2.08, c3.02, c3.06, c4.21), glimpses `first` and `glass`.

## After that
Whole EditMode and PlayMode suites once; release builds for Windows and Linux; frame rate on a real graphics card; release signing key (kept outside the repository); menu and thumbnail pictures with the new people; LDNOOBW line in the credits; default work paths in `tools/*`; line 5 of `architecture.md`; text of the pull request. iPhone needs a Mac and an Apple account.

## Waiting for the owner
Test of the first package on a Redmi 12 (two pictures of the counter, heat, memory size); opinion on the crackling voices; repository public or private; video of the mannequins; a test of the night for two with a second person.

## Seen in the first pictures of chapter 2 (1 January), to be repaired or explained
- `c2.02` (pictures 016 to 018 of `a2_01`) and `c2.06`: round white balls of glow hang in the air by the escalator and by the EXIT sign, far brighter than anything around them, with the power off. A lamp halo that the torch lights up, or one that stays when the lamp is out?
- `c2.21` (picture 014): the upper left of the picture is burnt to plain white.
- `c2.21` (picture 013): the backpack is plain white in the torch; no cloth, no seams, no colour.
- `c2.04` (crank, breaker map in the right hand): the fingers stay spread and the thing floats on the open palm. The hand must close round the crank and hold the paper between thumb and fingers.
- `c2.04` toy shop shelf: the window of every "Little Echo" box is an empty beige square. A doll's face must be seen through it, or the boxes must be meant to be empty and the story say so.
