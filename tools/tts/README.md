# Voices

Everything the player hears spoken is made here, on the CPU, from `game/Assets/StreamingAssets/lines/*.json`.

| File | What |
|---|---|
| `cast.json` | who each voice is, registers, which line uses which register, effects per line, loudness, take counts |
| `refs/*.wav` | the chosen reference take per voice and register; `refs.json` has its prompt, seed and measurements |
| `record.py` | the batch recorder (`--plan` shows what it would do) |
| `lines.py` | line files + cast -> script; run it to print every line with register, direction and effects |
| `engine.py` | speech model, 2.7x less CPU per second of audio than the stock package |
| `listen.py` | speech recognition and measurements (runs in `/opt/asr`) |
| `post.py` | trimming, loudness, effects, mouth envelope |
| `audition.py`, `pick.py` | casting: make auditions, compare them, keep one |
| `state.json` | per line: seed, score, what the recogniser heard. Do not delete: it is how a finished line is recognised |

Full batch, safe to stop and restart at any time:

    export VOICE_TEMP=/tmp/claude-0/s/282951432626/scratchpad/voices   # dry masters and takes, a few hundred MB
    nohup sh -c "until nice -n 12 /opt/tts/bin/python tools/tts/record.py; do sleep 60; done" > /tmp/claude-0/s/282951432626/scratchpad/voices/record.log 2>&1 &

Redo one line with new seeds: `record.py --again '^c1_01_danny_08$'`. Change how a line is acted without touching the script: `act` in `cast.json`. Lines the recorder is unsure about are printed with `CHECK`; the reason is under `why` in `state.json`.

`durations.json`: `"<id>": {"len": seconds, "env": "0379..."}`. `env` is one digit (0 closed, 9 wide open) per 1/30 s, measured on the dry voice, so it also works for tape, phone and doll lines. It can be shorter than the clip when the effect leaves a tail: treat the rest as closed.

Setup on a new machine: `/opt/tts` = `pip install voxcpm` (torch CPU), `/opt/asr` = `pip install faster-whisper praat-parselmouth kaldi-native-fbank onnxruntime scipy soundfile matplotlib`, `ffmpeg` on the path. The first run downloads the models (5 GB).
