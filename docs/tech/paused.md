# Paused on 28 December 2026, 13:20 UTC

All work was stopped in the middle at the owner's wish. The code type-checks (all assemblies and tests), the last changes have not all run in the engine. The work folder outside the repository (Unity copies, builds, pictures, logs) may be gone: everything below can be made again. `tools/dev/run/` keeps the scripts that were used; they expect a work folder `/tmp/ow-work` with a Unity copy in it and must be adapted.

## Where each piece of work stands
1. **Alone, the whole night:** played from c0.01 to the menu with all five endings by the automatic player, by two examiners, without picture and sound. EditMode 1976 of 1977 (one skipped) before the changes of the last hour. Section "people who play badly" of the integration notes.
2. **Ten places where a person would give up** (list below): begun. In the code since then: a new place for the glimpse `first` at the fitting rooms, more words in the test log. Read `git log` and the notes for the rest; no report was written, so check each of the ten.
3. **Pictures of chapters 2 to 5, the endings and the deaths in the running game: never looked at.** The most important open thing.
4. **Night for two:** one clean run from start to ending (36.6 game minutes), all three endings reached, two of them in part runs. Open:
   - the plan `one_hand` (holding on to his hand) ends in `end.co_two` instead of `end.co_one` (three runs). Changes for it in `CoopNight3.Parted.cs` and `Core/Coop.cs` are in and have not been proven;
   - NullReference in co3.05 on the guest (seen before the last changes); a run in which the guest was cut off 18 times ended with 2335 errors on the host in co3.05, the first ones from the text of the interface (`TextUtilities.GetTextCoreSettingsForElement`);
   - memory of the guest grew by about 1 GB every 30 seconds after it hung in co2.02; cause unknown. Watch the memory of every run;
   - whole runs with a bad line, with cut-offs and with the host gone; nobody has played it by hand or over the internet.
5. **Weight for phones:** counted 198 of 240 places inside the budget (aim 90 percent), was 62 percent. The examiner had not finished: no confirmed numbers from the engine. **`StreamingAssets/sight.json` is older than the newest models: run `python3 tools/dev/sight.py` (about half an hour) and look for missing things in the picture** (`vac_island` lost its far version on purpose: its printing disappeared).
6. **Second phone package:** code and settings are ready, planned at 463 million bytes for chapters 0 and 1 with `-lightrooms`. Not checked by a second person, not built. Steps: integration notes, 4b. It needs about 9.5 GB of memory, or 7 GB of disk. In `apk_sync.py` set `KEEP=set()` and `SKIP=()`; in `apk_android.sh` add `-lightrooms`, disk check 4400, `FLOOR=1800`. Unknown: whether the Mali-G52 reads HDR ASTC.
7. **Hands, stance and clothes of the people** are repaired in the models and never seen inside the mall.

## Where a person would most likely give up
Small repair games by hand; last inputs of the endings; c3.07 valve kills nearly everybody the first time; c5.02 loop repeats too much; c4.23 repeats 130 s after a death (c5.07 160 s, c3.11 100 s after quitting); c3.03, c3.04 and c3.10 without the fuse: dark television for 90, 150 and 80 s; c4.09 from the roof into a locked corridor; c2.07 four deaths for whoever never hides; hunters in narrow doorways (c4.06); short scares of 6 to 9 s (c2.06, c2.08, c3.02, c3.06, c4.21), glimpses `first` and `glass`.

## After that
Whole EditMode and PlayMode suites once; release builds for Windows and Linux; frame rate on a real graphics card; release signing key (kept outside the repository); menu and thumbnail pictures with the new people; LDNOOBW line in the credits; default work paths in `tools/*`; line 5 of `architecture.md`; text of the pull request. iPhone needs a Mac and an Apple account.

## Waiting for the owner
Test of the first package on a Redmi 12 (two pictures of the counter, heat, memory size); opinion on the crackling voices; repository public or private; video of the mannequins; a test of the night for two with a second person.
