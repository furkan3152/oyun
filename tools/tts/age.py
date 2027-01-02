"""Makes a reference voice younger, older, higher or lower: same speaker, other throat. Runs in /opt/asr. The result is only a starting point:
audition.py speaks again from it (`seed_from` in cast.json), so that no processed sound reaches the game.
  age.py in.wav out.wav --pitch 122 --throat 0.96 [--melody 1.1]        pitch in Hz, throat as a factor of its length (0.96 = shorter = younger)"""
import argparse, parselmouth, soundfile as sf
from parselmouth.praat import call
a = argparse.ArgumentParser(); a.add_argument("src"); a.add_argument("dst"); a.add_argument("--pitch", type=float, required=True); a.add_argument("--throat", type=float, default=1.0); a.add_argument("--melody", type=float, default=1.0); a = a.parse_args()
x, sr = sf.read(a.src); s = call(parselmouth.Sound(x, sr), "Change gender", 60, 400, 1 / a.throat, a.pitch, a.melody, 1.0); y = s.values[0]; sf.write(a.dst, y / max(1, abs(y).max() / .9), int(s.sampling_frequency), subtype="PCM_16")
