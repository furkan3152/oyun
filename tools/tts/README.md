# Voices: the plain takes

**Not what the game plays any more.** Voices are crackle now (`docs/tasarim/00-decisions.md`, point 19); what the player hears is made in `tools/voices/`, from the references here. The batch of plain English lines (`record.py`) was stopped and must not be started again: it would write into the same folder as `tools/voices/make.py`. `cast.json`, `refs/`, `engine.py`, `listen.py` and `post.py` are still in use.

The plain takes were made here, on the CPU, from `game/Assets/StreamingAssets/lines/*.json`.

| File | What |
|---|---|
| `cast.json` | who each voice is, registers, which line uses which register, effects per line, loudness, take counts |
| `refs/*.wav` | the chosen reference take per voice and register; `refs.json` has its prompt, seed and measurements |
| `record.py` | the batch recorder (`--plan` shows what it would do) |
| `lines.py` | line files + cast -> script; run it to print every line with register, direction and effects |
| `engine.py` | speech model, 2.7x less CPU per second of audio than the stock package |
| `listen.py` | speech recognition and measurements (runs in `/opt/asr`) |
| `post.py` | trimming, loudness, effects, mouth envelope |
| `audition.py`, `pick.py` | casting: make auditions, compare them, keep one with a written reason (`why` in `refs/refs.json`) |
| `look.py` | a closer listen for casting and proofs: pitch, melody, stops, noise, clicks, clipped starts, breath, length of the throat, and a picture of each take (runs in `/opt/asr`) |
| `proof.py` | a few lines, several takes each, and whole dialogues with pauses, into a folder; never touches the game |
| `age.py` | makes a reference younger, older, higher or lower; only as a starting point for a new audition |
| `recorded/` | the plain lines that were finished when the plan changed, as they were in the game, with their `durations.json` |
| `state.json` | per line: seed, score, what the recogniser heard. Do not delete: it is how a finished line is recognised |

Full batch, safe to stop and restart at any time:

    export VOICE_TEMP=/tmp/claude-0/s/282951432626/scratchpad/voices   # dry masters and takes, a few hundred MB
    nohup sh -c "until nice -n 12 /opt/tts/bin/python tools/tts/record.py; do sleep 60; done" > /tmp/claude-0/s/282951432626/scratchpad/voices/record.log 2>&1 &

Needs about 4 GB of memory and two threads. `VOICE_LIGHT=0` keeps all weights in 16 bits (5.5 GB); there was no difference in words, noise or likeness on the same seeds.

**Danny is one man of 29 in six registers:** `real` (alone, 114 Hz), `camera` (for his viewers, 119), `whisper` (no vocal cords), `afraid` (120, breath between the words; two readings in the calm voice joined, because every take that was frightened from the start turned into another man in the real lines), `shout` (the calm reference again, only the direction shouts, for the same reason), `spent` (at the end of his strength, 125). Which line uses which stands in `register_rules` and `register_ids`. `check.hold` says how far above his own reference he may rise before a take counts as somebody else; `takes` in a register asks for more tries. A take is also sent back when its melody is flat (under 1.25 semitones in four words or more) or when it starts in the middle of a sound.

`record.py` waits until the machine has room for it and steps aside when memory runs out; the loop above starts it again. In that case only the takes of the lines in hand are lost.

References that only served as a starting point: `guard_first` (old Gary's first, short one), `guard_younger` (Gary moved up, for `guard_young`), `ad_announcer_lower`.

Redo one line with new seeds: `record.py --again '^c1_01_danny_08$'`. Change how a line is acted without touching the script: `act` in `cast.json`. How a word is said, when the spelling misleads: `say` in `cast.json` ("hon" is written "hun" there; the caption keeps the script's spelling). A take in which the voice tips over into falsetto counts as failed (`breaks`). Lines the recorder is unsure about are printed with `CHECK`; the reason is under `why` in `state.json`.

`durations.json`: `"<id>": {"len": seconds, "env": "0379..."}`. `env` is one digit (0 closed, 9 wide open) per 1/30 s, measured on the dry voice, so it also works for tape, phone and doll lines. It can be shorter than the clip when the effect leaves a tail: treat the rest as closed.

Setup on a new machine: `/opt/tts` = `pip install voxcpm` (torch CPU), `/opt/asr` = `pip install faster-whisper praat-parselmouth kaldi-native-fbank onnxruntime scipy soundfile matplotlib`, `ffmpeg` on the path. The first run downloads the models (5 GB).
