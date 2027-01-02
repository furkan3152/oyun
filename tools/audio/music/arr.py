"""Arranging helpers shared by the cues: bass lines, comping, grooves, fills."""
import numpy as np

import inst
from theme import near, voice_chords


def bass_note(pc, lo=28, hi=41):
    p = lo + (pc - lo) % 12
    return p if p <= hi else p - 12


def in_range(ch, b0, b1):
    return [c for c in ch if b0 - 1e-6 <= c[0] < b1 - 1e-6]


def bossa_bass(tr, ch, vel=.72, lo=28, tr_=0, sparse=False):
    """Root - fifth with a chromatic approach into every new chord."""
    roots = [bass_note((c[2] + tr_) % 12, lo, lo + 13) for c in ch]
    for i, (b, d, r, q) in enumerate(ch):
        R = roots[i]
        nxt = roots[(i + 1) % len(roots)]
        fifth = R + (6 if q in ('dim7',) else 7)
        if fifth > lo + 16:
            fifth -= 12
        k = 0
        while k < d - .01:
            left = d - k
            tr.note(inst.bass, b + k, 1.35, R if k == 0 or sparse else fifth, vel)
            if not sparse:
                tr.note(inst.bass, b + k + 1.5, .42, fifth if k == 0 else R, vel * .72)
            if left <= 2.01 and not sparse and d >= 4 and nxt != R:  # approach
                ap = nxt + (1 if (i % 3) else -1)
                tr.note(inst.bass, b + k + 1.5, .42, ap, vel * .68)
            k += 2
    return tr


COMP = [[(0, 1.2, 1), (1.5, .4, .75), (2.5, 1.3, .9)], [(.5, .4, .7), (1.5, 1.3, .95), (3, .45, .7)], [(0, .9, .95), (1.5, 1.9, .9), (3.5, .45, .7)],
        [(0, 1.8, 1), (2, .4, .7), (2.5, 1.2, .85)]]


def comp(tr, voiced, inst_fn, vel=.55, seed=3, pats=COMP, strum=0.0, **kw):
    """Syncopated chord comping; voiced = theme.voice_chords output."""
    rng = np.random.default_rng(seed)
    end = max(v[0] + v[1] for v in voiced)
    b0 = min(v[0] for v in voiced)
    bar = 0
    for b in np.arange(b0, end - .01, 4):
        pat = pats[(bar + rng.integers(0, 2)) % len(pats)]
        for o, l, g in pat:
            t = b + o
            c = [v for v in voiced if v[0] <= t + .01 < v[0] + v[1]]
            if not c:
                continue
            c = c[0]
            l = min(l, max(.25, c[0] + c[1] - t)) if c[0] + c[1] - t < l - .6 else l
            tr.chord(inst_fn, t, l, c[3], vel * g, strum=strum, **kw)
        bar += 1
    return tr


def arpeggio(tr, voiced, inst_fn, pattern, step=.5, vel=.5, let=1.0, **kw):
    """pattern: indexes into the voicing (None = rest) cycling over each chord."""
    for b, d, r, v in voiced:
        for i in range(int(round(d / step))):
            k = pattern[i % len(pattern)]
            if k is None:
                continue
            p = v[k % len(v)] + 12 * (k // len(v))
            tr.note(inst_fn, b + i * step, step * let, p, vel * (1.0 if i % 4 == 0 else .82), **kw)
    return tr


def pad_chords(tr, voiced, inst_fn, vel=.5, over=.0, **kw):
    for b, d, r, v in voiced:
        for m in v:
            tr.note(inst_fn, b, d + over, m, vel, **kw)
    return tr


def tr_mel(mel, semis=0, beats=0.0, scale=1.0):
    return [(b * scale + beats, d * scale, m + semis, *r) for b, d, m, *r in mel]
