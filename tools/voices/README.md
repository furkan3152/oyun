# Voices: crackle

Nobody in this game can be understood. This folder turns every spoken line of `game/Assets/StreamingAssets/lines/*.json` into a voice without words, in the character's own timbre, with the length, stress, pauses and melody of the written sentence, and breaks it up with crackle. The captions carry the words.

| File | What |
|---|---|
| `make.py` | the batch: script to `game/Assets/Audio/VO/<id>.ogg` and `durations.json`. `--plan`, `--all`, `--out DIR` (listen first, the game is not touched), `--clear` (no crackle, for checks) |
| `check.py` | measures the result; `--fast` is every file in some minutes, without it a speech recogniser listens for words by accident |
| `voices.json` | per voice: range, tempo, how broken, how soft, registers, which source belongs to which place |
| `tune.py` | sentence to plan: syllables, stress, rests, melody |
| `units.py` | cuts the material into syllables |
| `speak.py` | sets the plan with the syllables: half of one, half of another, new pitch per pulse |
| `sources.py` | what the voice comes through: camcorder, phone, PA, radio, tape, doll, cinema. The crackle is made of the voice, so silence stays silent |
| `bank.py`, `bank/` | material in every voice: nonsense in no language, laughter, weeping. Optional; without it the references of `tools/tts/refs` serve. `until ... bank.py; do sleep 60; done` as it steps aside when memory runs out |
| `again.json` | lines in which the recogniser had understood something by chance, and how often they were made anew because of it (`check.py --mark`) |
| `made.json` | what each file was made from; only changed lines are made again |

    export VOICE_CACHE=<a folder for some MB>
    nice -n 12 /opt/asr/bin/python tools/voices/make.py --out /tmp/try c1_01_danny_08     # one line, for the ear
    nice -n 12 /opt/asr/bin/python tools/voices/make.py                                    # what has changed
    nice -n 12 /opt/asr/bin/python tools/voices/check.py --fast

The same line always makes the same sound; two lines never do, unless the script says they are the same take. The game adds more breaks while he is afraid or Peeky is near (`Audio/VoiceCrackle.cs`), so the files themselves are the calm version.

Judged by measurement and spectrogram only. Whoever has ears: `voices.json`, `broken` (how often it breaks) and `soft`, then `make.py --all`.
