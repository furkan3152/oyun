"""Numbers a composer without ears needs: is the tune in tune in every finished mix, do loops close, does anything clip."""
import glob
import json
import os
import sys

import numpy as np
import soundfile as sf

sys.path[:0] = [os.path.dirname(os.path.abspath(__file__)), os.path.join(os.path.dirname(os.path.abspath(__file__)), 'cues')]
sys.dont_write_bytecode = True
import theme as th  # noqa: E402
from analyze import chroma  # noqa: E402
from check_pitch import check  # noqa: E402
from dsp import SR, lufs, true_peak  # noqa: E402
from seq import OUT, Song, seam_step  # noqa: E402


def straight(bpm):
    return lambda b: b * 60 / bpm


def melodies():
    import endings, mom, sacred  # noqa: F401
    A = th.A6
    full = th.melody()
    yield 'MallDay', 'chorus 1', th.shift(full, 16), straight(112.5), 0, 0
    yield 'MallDay', 'flugelhorn', th.shift(A + th.END2, 192), straight(112.5), 0, 0
    yield 'MallDay', 'last chorus +2', th.shift(A + th.END2, 256), straight(112.5), 2, 0
    yield 'MallClosing', 'all', [e for e in full if e[:3] != (22, 2, 76)], straight(90), -2, 0
    yield 'NightFun', 'whistle bridge', th.shift(th.BR, 80), straight(96), 12, 0
    s = Song(66, 32, tempo=mom.rubato)
    yield 'Mom', 'A', th.shift(A + th.END1, 8), s.t, -4, 0
    yield 'Mom', 'B', th.shift(th.BR, 40), s.t, -4, 0
    yield 'Mom', 'healed A', th.shift(th.heal(A + th.END2), 72), s.t, -4, 0
    yield 'Chapel', 'soprano', [(b * 2, d * 2, m) for b, d, m in A], straight(58), 0, 0
    yield 'PeekySong', 'voice 1-16', [e[:3] for e in sacred.PEEKY] + [(e[0] + 24, *e[1:3]) for e in sacred.PEEKY2], straight(72), 0, 0
    yield 'Menu', 'piano', th.shift(A + th.END1, 32), straight(64), 0, 0
    yield 'MenuMorning', 'A', th.shift(th.heal(A + th.END1), 8), straight(76), 0, 0
    yield 'Flashback_Loop', 'brass A', A + th.END1, Song(144, 48, swing=.64).t, 0, 0


def chord_fit(x, ch, t, tr=0):
    """Share of (compressed) chroma energy on the written chord tones, and how often no other of the 12 transpositions fits better."""
    C, hop, W = chroma(x.mean(1))
    mid = (np.arange(C.shape[1]) * hop + W / 2) / SR
    share, win = [], []
    for b, d, r, q in ch:
        c = C[:, (mid > t(b) + .1) & (mid < t(b + d))].mean(1)
        tone = np.zeros(12)
        tone[sorted({(r + tr + i) % 12 for i in (0, *th.SETS[q])})] = 1
        f = [(np.roll(tone, k) * c).sum() / c.sum() for k in range(12)]
        share.append(f[0])
        win.append(f[0] >= max(f) - 1e-9)
    return np.mean(share), np.mean(win)


if __name__ == '__main__':
    print('MELODY PITCH   median / worst error in cents, share of notes that are a clear spectral peak')
    for f, lab, n, t, tr, o in melodies():
        if os.path.exists(f'{OUT}/{f}.ogg'):
            e = check(sf.read(f'{OUT}/{f}.ogg')[0], n, t, tr, o)
            print(f'  {f:16s}{lab:18s}{e[0]:+5.0f}  {e[1]:4d}   {e[2] * 100:4.0f}%')
    print('CHORDS   chroma share on chord tones (5 of 12 = 42 % by chance), written chord beats its 11 transpositions')
    for f, o, bpm, tr in (('MallDay', 16, 112.5, 0), ('MallClosing', 0, 90, -2)):
        a, w = chord_fit(sf.read(f'{OUT}/{f}.ogg')[0], th.shift(th.chords(), o), straight(bpm), tr)
        print(f'  {f:16s}{a * 100:4.0f}%   {w * 100:4.0f}%')
    print('FILES')
    G = {}
    for m in json.load(open(OUT + '/music.json'))['tracks']:
        x, sr = sf.read(f"{OUT}/{m['file']}")
        assert sr == SR and len(x) == m['samples'] and x.shape[1] == 2
        j, p = seam_step(x)
        z = j / (p + 1e-5)
        tp = 20 * np.log10(true_peak(x) + 1e-9)
        bad = [w for w, c in (('CLIP', tp > -.3), ('CLICK', m['loop'] and z > 2 and j > 1e-3), ('DC', abs(x.mean()) > 2e-3), ('NAN', np.isnan(x).any())) if c]
        print(f"  {m['file']:26s} TP {tp:6.2f}  seam {z:4.2f} ({j:.4f})  mono loss {lufs(x) - lufs(np.repeat(x.mean(1, keepdims=True), 2, 1)):4.1f} LU  {os.path.getsize(OUT + '/' + m['file']) / 1e6:4.1f} MB  {' '.join(bad) or 'ok'}")
        if m['group'] and m['group'] != 'Flashback':
            G.setdefault(m['group'], []).append(x)
    print('STEM SUMS')
    for g, xs in G.items():
        assert len({len(x) for x in xs}) == 1
        y = sum(xs)
        print(f'  {g:10s} {lufs(y):6.1f} LUFS  TP {20 * np.log10(true_peak(y)):5.2f}')
