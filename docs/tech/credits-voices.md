# Credits: voices

**Every voice in the game is synthetic.** No actor performed these lines and no real person's voice was copied. Nobody in the game can be understood either: the speech model says nonsense in the voice of a character, and our own code cuts that into syllables, gives every line a new melody and breaks it up with crackle (`tools/voices/`). The words are in the captions. Each character was designed from a written description (`tools/tts/cast.json`), auditioned, chosen and directed. The reference takes in `tools/tts/refs/` are themselves outputs of the model below; the prompt and seed of each are in `tools/tts/refs/refs.json`.

The in-game credits and any store page that asks about generated content must say so. Suggested credit line:

> Voices: synthetic, made with VoxCPM2 (OpenBMB, Apache License 2.0) and our own crackle. No real person's voice was used or imitated.

## Speech model (its output is in the game)
| Name | Source | Licence |
|---|---|---|
| VoxCPM2 weights and `voxcpm` package | https://huggingface.co/openbmb/VoxCPM2 | Apache-2.0 |

The model card forbids impersonation, fraud and disinformation, and asks for generated speech to be clearly labelled.

## Tools used for casting and quality control (nothing from them is in the game)
| Name | Used for | Licence |
|---|---|---|
| faster-whisper, Whisper `small.en` weights | listens for words by accident: there must be none | MIT |
| WeSpeaker `voxceleb-resnet34-LM` | measures whether two takes sound like the same person | CC-BY-4.0 (model card) |
| kaldi-native-fbank | input features for the above | Apache-2.0 |
| Praat via `parselmouth` | pitch, and the places of the single pulses of a voice | GPL-3.0-or-later (tool only, not distributed) |
| NumPy, SciPy | editing, effects (`tools/tts/post.py`), loudness | BSD-3-Clause |
| FFmpeg, libvorbis | Ogg Vorbis encoding | LGPL-2.1-or-later / BSD-3-Clause |

All phone, tape, PA, toy, body-camera and radio effects are our own code. No sampled impulse responses or recordings.
