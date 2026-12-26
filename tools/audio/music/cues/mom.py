"""Mom, and the warm family that grows out of it: MenuMorning, EndingWarm.

D flat, the one wrong note in the mall tune, is home here. The iv-minor chord that sounded like a smile slipping
becomes the sigh of the phrase (Gbm6/Db) - and the last time round it is finally major."""
import numpy as np

import dsp
import inst
from arr import tr_mel
from seq import Song, export, glue
from theme import A6, BR, END1, END2, SMILE, shift

T = -4  # F -> D flat


def rubato(b):
    """Breathes with the two-bar phrase, waits before the high note, lets go at the end."""
    p = (b - 8) % 8 / 8
    v = 1 + .045 * np.sin(np.pi * p) - .055 * max(0, p - .80) / .2
    for at, w, d in ((30, 1.2, .16), (38.6, 1.6, .22), (71, 2, .20), (102.5, 1.6, .18), (111.5, 2.5, .30)):
        v -= d * np.exp(-((b - at) / w) ** 2)
    if b > 112:
        v *= np.interp(b, [112, 126], [.92, .62])
    return max(v, .35)


# left hand: (bar, beats, bass, broken figure) in absolute pitch; open tenths, nothing thick below C3
LH = {
    'Db': (37, [44, 53, 56, 53]), 'Db9': (37, [44, 53, 58 - 7, 56]), 'Bbm': (34, [41, 49, 53, 49]), 'Gb': (30, [37, 46, 53, 46]), 'Ab7': (32, [39, 48, 54, 51]),
    'Fm': (29, [36, 44, 51, 48]), 'Bb7': (34, [41, 50, 56, 53]), 'Ebm': (39, [46, 54, 58, 54]), 'Gbm': (30, [37, 45, 51, 49]), 'Ab': (32, [39, 48, 51, 48]),
    'Db/F': (41, [44, 49, 53, 56]), 'Gb6': (30, [37, 46, 51, 49]), 'Dbo': (37, [44, 51, 53, 56]), 'Edim': (40, [46, 49, 55, 49]), 'Absus': (32, [39, 49, 51, 49]),
}


def left(tr, b, chord, n=8, vel=.40, figure=(None, 0, 1, 2, 3, 2, 1, 2), hold=.12):
    """Eighth-note wave; the pedal (note length) is held to the next chord."""
    bs, up = LH[chord]
    tr.note(inst.piano, b, n * .5 + hold, bs, vel * 1.08, bright=1.3)
    for i in range(1, n):
        k = figure[i % 8]
        if k is None:
            continue
        a = .62 + .20 * np.sin(np.pi * i / n)
        tr.note(inst.piano, b + i * .5, (n - i) * .5 + hold, up[k], vel * a, bright=1.3)


def sing(tr, notes, base, shape=True, lag=.018, ov=.12):
    """Right hand: louder than everything, top note of the phrase is not the loudest but the most careful."""
    hi = max(m for _, _, m in notes)
    for i, (b, d, m) in enumerate(notes):
        v = base * (1 + .012 * (m - 70))
        if m == hi:
            v *= .93
        if b % 4 > 2.9 or d <= .5:
            v *= .86
        tr.note(inst.piano, b, d + ov, m, v, dt=lag, bright=1.55)


def mom():
    s = Song(66, 32, loop=True, tail=6, seed=21, tempo=rubato)
    lh = s.track('lh', level=-25.5, send={'pianoroom': -9, 'hall': -17}, bands=[('pk', 230, -2.0, .9), ('hp', 34)], hum=.009, vhum=.07)
    rh = s.track('rh', level=-19.5, send={'pianoroom': -9, 'hall': -15}, bands=[('hp', 120), ('pk', 2600, 2, .7), ('hs', 6000, 2)], hum=.008, vhum=.05)
    # two bars alone: a fifth, then the smile's first two notes, not yet a tune
    lh.note(inst.piano, 0, 8, 37, .34); lh.note(inst.piano, .5, 7.5, 44, .28); lh.note(inst.piano, 1, 7, 53, .26)
    rh.note(inst.piano, 2, 3, 72, .34); rh.note(inst.piano, 5, 3, 68, .30)
    # A
    A = 8
    for i, c in enumerate(['Db', 'Bbm', 'Ebm', 'Ab7', 'Fm', 'Bb7']):
        left(lh, A + 4 * i, c, vel=.36 + .012 * i)
    left(lh, A + 24, 'Ebm', 4); left(lh, A + 26, 'Gbm', 4, .36); left(lh, A + 28, 'Db', 6, .32, hold=1.1)
    sing(rh, tr_mel(A6 + END1, T, A), .47)
    # B: the "don't you move" tune, but it is only asking
    B = 40
    for i, c in enumerate(['Gb', 'Gbm', 'Db/F', 'Edim', 'Ebm', 'Absus']):
        left(lh, B + 4 * i, c, vel=.38 + .012 * i)
    left(lh, B + 24, 'Fm', 4, .44); left(lh, B + 26, 'Bb7', 4, .44); left(lh, B + 28, 'Ebm', 4, .40); left(lh, B + 30, 'Ab7', 4, .34)
    br = [e for e in tr_mel(BR, T, B)]
    sing(rh, br, .52)
    # a third below, only where it hurts
    for b, d, m in ((B + 4, 2, 66), (B + 6, 2, 63), (B + 12, 2, 67), (B + 24, 3, 72), (B + 28, 2, 70)):
        rh.note(inst.piano, b, d, m, .33, dt=.01)
    # A again, an octave of company, wrong note healed
    A2 = 72
    for i, c in enumerate(['Db', 'Bbm', 'Ebm', 'Ab7', 'Fm', 'Bb7']):
        left(lh, A2 + 4 * i, c, vel=.44 + .015 * i - (.10 if i == 0 else 0))
    left(lh, A2 + 24, 'Ebm', 4, .46); left(lh, A2 + 26, 'Gb6', 4, .42); left(lh, A2 + 28, 'Db', 8, .34)
    end = [(24, 1.5, 81), (25.5, .5, 79), (26, 1.5, 77), (27.5, .5, 74), (28, 1.5, 72), (29.5, .5, 76), (30, 2, 77)]
    m2 = tr_mel(A6 + end, T, A2)
    sing(rh, m2, .60)
    for b, d, m in m2:
        if b % 4 == 0 and b < A2 + 26:
            rh.note(inst.piano, b, d, m - 12, .38, dt=.004)
    # coda: she starts the tune again and does not finish it
    C = 104
    left(lh, C, 'Gb', 8, .33, hold=.2); left(lh, C + 4, 'Gb6', 8, .29, hold=2.1)
    sing(rh, tr_mel(SMILE[:4], T + 0, C), .40)
    rh.note(inst.piano, C + 4, 1.5, 65, .33); rh.note(inst.piano, C + 5.5, .8, 68, .30); rh.note(inst.piano, C + 6.4, 3.9, 70, .27)
    lh.note(inst.piano, C + 10, 13.5, 37, .27); lh.note(inst.piano, C + 10.12, 13.3, 44, .24); lh.note(inst.piano, C + 10.25, 13.2, 53, .24)
    rh.note(inst.piano, C + 10.4, 13, 68, .25); rh.note(inst.piano, C + 13.2, 10, 77, .22); rh.note(inst.piano, C + 14.6, 8.8, 80, .18)
    x = s.mix(auto=[(0, -2), (A, -1.8), (A + 20, -.9), (A + 30, -1.6), (B, -.8), (B + 20, .2), (B + 27, 1), (B + 31, -.2), (A2, .3), (A2 + 14, 1.4), (A2 + 26, 1.6), (A2 + 31, -.4), (C, -1), (C + 10, -1.6), (128, -2)])['main']
    rng = np.random.default_rng(3)  # the room: a little tape air and nothing else
    x = x + dsp.db(-66 - 0) * np.stack([dsp.noise(len(x), rng, 150, 6000, -3) for _ in range(2)], 1)
    x = glue(x, -20, [('pk', 320, -1.5, .8)], ratio=1.35, loop=True, match=.35, tilt=-6)
    export('Mom', x, 66, 'D flat major', 32, use='Mom', q=.7, note='rubato (tempo map); ends in near silence, whole file loops; A at bar 3, B at bar 11, healed A at bar 19, coda bar 27')
    return s


CUES = {'Mom': mom}
