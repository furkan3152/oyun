# Lines: every word the player reads or hears (English)
1. Each `*.json` is one object: `"<id>": { "who", "text", "vo", "beat", ... }`. Ids are unique across all files, never renamed once recorded; the audio file is `<id>.ogg`.
2. Files: `ch0`-`ch5`, `endings_a` (1-2), `endings_b` (3-8), `epilogue`, `tapes` (T1-T7), `mom` (greeting, voicemails 1-5), `notes`, `barks` (random pools by id prefix), `coop`, `system` (death, menu, errors, speaker labels).
3. `beat` is an id from `docs/tasarim/02-beat-sheet.md`. The one exception is `sys`: text that belongs to no single beat (barks, menus, death screen, co-op pings).
4. `vo: true` means record it. It then has `dir` (acting direction) and at most 22 words. Cast by `voice` if present, otherwise by `who`; say `tts` if present, otherwise `text`.
5. `audio_ref` means do not record: play the clip with that id, treated as `audio_note` says. Such lines are always `vo: false`.
6. `speaker` is the subtitle name when it differs from the default `who_<who>` label. `user` is the chat username. `[Square brackets]` are sound captions.
7. `when` is the trigger or condition, in plain words; it beats file order. `NG+` = second playthrough. `kind`: `objective`, `objective_hint` (after 4 min stuck), `ping`, `choice`. `spot`: night film spot `N01`-`N10`.
8. `{Interact}`, `{Film}` etc. become the player's bound key (action names in `GameInput`). Other `{names}` are filled in by code; never use `{0}`, which `Expand` reads as an action. `\n` is a line break. `<s>` in `note_05` is a crossed-out rule.
9. `user_4471829` is Mom, and no text may say so before c4.10. She types lowercase with spaced periods, never within 60 s of her own voice.
10. Never: self-harm shown or described, jokes at religion's expense, anyone explaining the theme, any hint of the doll's third message before c3.10, any reaction to the shot panning in c1.11.
11. Voices are crackle (00, point 19): `text` is the caption, and it is the only place where the words are. `dir` still counts: register, tempo, pauses and melody are made from it and from the punctuation (`tools/voices/`). Write no line that needs an ear: a word somebody recognises, a voice that is copied, a message on a tape must be plain from the caption and the name in front of it. At most six words in a chase. A changed `text` changes the sound: run `tools/voices/make.py` again.
