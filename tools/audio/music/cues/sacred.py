"""Chapel, MusicBox, PeekySong: three ways of singing the same tune in the dark."""
import numpy as np

import dsp
import inst
from arr import tr_mel
from dsp import SR, TAU, db
from seq import Song, export, glue
from theme import A6, BR, END1, END2, SMILE, shift, voice_chords


def merge(parts):
    """Tie repeated notes so inner voices of a chorale hold instead of re-striking."""
    out = []
    for b, d, m in parts:
        if out and out[-1][2] == m and abs(out[-1][0] + out[-1][1] - b) < .01:
            out[-1][1] += d
        else:
            out.append([b, d, m])
    return out


def chapel():
    s = Song(58, 24, seed=71, tail=9)
    r = np.random.default_rng(71)
    mel = [(b * 2, d * 2, m) for b, d, m in A6 + [(24, 1.5, 81), (25.5, .5, 79), (26, 1.5, 77), (27.5, .5, 73), (28, 4, 72)]] + \
          [(64, 4, 74), (68, 4, 73), (72, 8, 72), (80, 4, 74), (84, 4, 70), (88, 8, 72)]
    ch = [(0, 4, 9, 'm'), (4, 2, 5, 'maj'), (6, 2, 0, 'maj'), (8, 4, 2, 'm'), (12, 4, 7, 'm'), (16, 4, 10, 'maj'), (20, 2, 7, 'm'), (22, 2, 2, 'm'), (24, 4, 7, 'm'), (28, 4, 0, 'maj'),
          (32, 4, 0, 'maj'), (36, 2, 9, 'm'), (38, 2, 4, 'm'), (40, 4, 9, 'm'), (44, 4, 2, 'maj'), (48, 3, 2, 'm'), (51, 1, 0, 'maj'), (52, 3, 10, 'maj'), (55, 1, 10, 'm'), (56, 8, 5, 'sus4'),
          (64, 4, 10, 'maj'), (68, 4, 10, 'm'), (72, 8, 5, 'sus2'), (80, 4, 7, 'm'), (84, 4, 0, '7'), (88, 8, 5, '5')]   # the last chord has no third: neither yes nor no
    vo = voice_chords(ch, 52, 68, n=3)
    hm = s.track('harmonium', level=-19, send={'chapel': -7}, bands=[('hp', 60), ('pk', 380, -2, .9), ('hs', 4000, -1)], hum=.012)
    for e in merge(mel):
        hm.note(inst.harmonium, e[0], e[1] + .05, e[2], .8, stops=(1, .35, 0))
    for k in range(3):
        for e in merge([(b, d, v[min(k, len(v) - 1)]) for b, d, _, v in vo]):
            hm.note(inst.harmonium, e[0], e[1] + .05, e[2], .48, stops=(1, .15, 0), dt=.02 * k)
    for e in merge([(b, d, 36 + (rt - 36) % 12 + (0 if (rt - 36) % 12 < 10 else -12)) for b, d, rt, v in vo]):
        hm.note(inst.harmonium, e[0], e[1] + .05, e[2] + (12 if e[2] < 36 else 0), .55, stops=(1, .2, .55))
    cr = s.track('choir', level=-22, send={'chapel': -4}, bands=[('hp', 110), ('pk', 450, -1.5, .8)], hum=.03)
    for b, d, m in merge(mel):
        if b >= 32:
            cr.note(inst.choir, b, d + .15, m, .75, vow='u', vow2='o' if d >= 4 else None, att=.5, rel=.7)
    for b, d, _, v in vo:
        if b >= 32:
            for m in v[:2]:
                cr.note(inst.choir, b, d + .1, m, .5, vow='u', att=.6, rel=.8, voices=6)
    for b, d, rt, v in vo:
        if b >= 48:
            cr.note(inst.choir, b, d + .1, 48 + (rt % 12) - (12 if rt % 12 > 7 else 0), .5, vow='m', att=.7, rel=.9, voices=6)
    g = s.track('glass', level=-34, send={'chapel': 0})
    for b, m in ((30, 88), (62, 84), (78, 89), (94, 84)):
        g.note(inst.celesta, b, 4, m, .5)
    x = s.mix(auto=[(0, -3), (16, -1.5), (32, 0), (48, 1.5), (54, 1), (64, -.5), (80, -1.5), (95.9, -3)])['main']
    rng = np.random.default_rng(2)
    x = x + np.stack([dsp.noise(len(x), rng, 120, 3000, -4) for _ in range(2)], 1) * db(-62)  # bellows leaking
    x = glue(x, -20, loop=True, ratio=1.4, match=.35, tilt=-5)
    export('Chapel', x, 58, 'F, thirdless', 24, use='Chapel', note='theme in double values as a hymn; choir joins at bar 9; final chord has no third')


def musicbox():
    # governor runs down: 1.0 -> 0.5, stops on the wrong note, is wound again
    beats = 96
    f = lambda b: np.interp(b, [0, 30, 60, 78, 87, 90], [1, .97, .86, .66, .42, .30]) if b < 90 else .9
    s = Song(92, 24, seed=72, tail=5, tempo=f)
    r = np.random.default_rng(72)
    mb = s.track('box', level=-19, send={'room': -7, 'plate': -14}, bands=[('hp', 160), ('pk', 900, -1, 1)], hum=.0025, vhum=.10)
    ck = s.track('mech', level=-37, send={'room': -6}, bands=[('hp', 500)], hum=.004)
    full = A6 + END1 + shift(A6 + END2, 32) + shift(BR[:12], 64)
    BAD = {82: -38}   # B flat tooth is bent; high A lost its tip
    for b, d, m in full:
        if b >= 89:
            continue
        q = m + 12
        if q == 93 and b < 40:
            ck.hit(inst.rim(.6, r), b, 1.6); continue
        det = BAD.get(q, 0) / 100
        mb.note(inst.musicbox, b, d, q + det, .85)
        if q == 85 and b < 40:   # the pin sticks on the wrong note
            for k in (.25, .5, .75, 1.0):
                mb.note(inst.musicbox, b + k * .9, .2, q, .7 - .12 * k)
    acc = {'maj9': (0, 7, 12, 16), 'm9': (0, 7, 12, 15), '13': (0, 7, 10, 16), '9': (0, 7, 12, 16), 'm6': (0, 7, 12, 15), '69': (0, 7, 12, 16), '9sus': (0, 7, 10, 17), '7b9': (0, 7, 10, 16), 'dim7': (0, 6, 9, 12), 'm7': (0, 7, 10, 15)}
    from theme import chords
    for b, d, rt, q in chords():
        if b >= 88:
            break
        base = 53 + (rt - 5) % 12
        for k in range(int(d)):
            for h in (0, .5):
                i = int((k + h) * 2) % 4
                if r.random() < .06:
                    ck.hit(inst.rim(.4, r), b + k + h, 1); continue
                mb.note(inst.musicbox, b + k + h, .5, base + 12 + acc[q][i] - (12 if base > 60 else 0), .42)
    mb.note(inst.musicbox, 89.2, 2, 85, .55)  # last thing it says is the wrong note
    for b in np.arange(0, 89, .25):  # governor whirr ticks
        ck.hit(inst.rim(.25, r), b, r.uniform(.2, .6))
    t0 = s.t(91.2)
    for k in range(9):     # someone winds it, nine clicks, unevenly
        t = t0 + k * .23 + (.2 if k > 4 else 0)
        for j in range(3):
            ck.put(inst.rim(.9, r) * 2.4, t + j * .035)
    x = s.mix()['main']
    x = dsp.wow(x, 14, .5, 5, 8, True)
    x = dsp.eq(x, [('hp', 180)], True) + np.stack([dsp.noise(len(x), r, 300, 7000, -2) for _ in range(2)], 1) * db(-64)
    x = glue(x, -20, [('hs', 5000, 2)], loop=True, ratio=1.3, match=0)
    export('MusicBox', x, 92, 'F major', 24, use='Nell / dolls; playable as positional source', note='spring runs down over bars 16-22, stops on D flat, is wound again; tempo is not steady')


PEEKY = [(0, 2, 76, .8, 'mi'), (2, 1, 72, .7, 'i'), (3, 2.7, 69, .8, 'mu'), (6, 1, 67, .7, 'ai'), (7, 1, 69, .7, 'mi'), (8, 1, 72, .75, 'i'), (9, 2.6, 74, .8, 'iu'),
         (12, 2, 77, .85, 'a'), (14, 1, 74, .7, 'i'), (15, 2.7, 70, .8, 'e'), (18, 1, 69, .7, 'mi'), (19, 1, 70, .7, 'i'), (20, 1, 74, .75, 'mu'), (21, 2.6, 72, .75, 'u')]
PEEKY2 = PEEKY[:7] + [(12, 2, 77, .85, 'a'), (14, 1, 74, .75, 'i'), (15, 2.7, 73, .8, 'o'), (18, 1, 72, .7, 'mi'), (19, 1, 74, .7, 'i'), (20, 1, 76, .7, 'mu'), (21, 2.7, 77, .75, 'u')]
PEEKYB = [(0, 2, 74, .7, 'o'), (2, 1, 74, .65, 'u'), (3, 2, 77, .8, 'a'), (5, 1, 74, .65, 'u'), (6, 5, 72, .75, 'mu'), (12, 2, 73, .7, 'o'), (14, 1, 73, .65, 'u'), (15, 2, 77, .8, 'a'), (17, 1, 73, .65, 'u'), (18, 5, 72, .75, 'mu')]


def peeky():
    """Peeky-boo, I see you, / hiding there, peeky-boo; / ... The mascot's lullaby."""
    s = Song(72, 32, bpb=3, seed=73, tail=5)
    sg = lambda ev, b: [(e[0] + b, *e[1:]) for e in ev]
    vx = s.track('voice', level=-18.5, send={'plate': -10, 'room': -14}, bands=[('hp', 200), ('pk', 3000, 2, .8)], hum=.010)
    vx.line(inst.voice, sg(PEEKY, 0), scale=1.22, vib=(5.6, 24, .32)); vx.line(inst.voice, sg(PEEKY2, 24), scale=1.22, vib=(5.6, 24, .32))
    vx.line(inst.voice, sg(PEEKYB, 48), scale=1.22, vib=(5.6, 26, .30)); vx.line(inst.voice, sg(PEEKY2, 72), scale=1.22, vib=(5.6, 26, .30))
    v2 = s.track('second', level=-26, pan=.35, send={'plate': -8}, bands=[('hp', 200)], lag=.02)   # another child a third below, in the last verse
    v2.line(inst.voice, [(b + 72, d, {76: 72, 72: 69, 69: 65, 67: 64, 74: 70, 77: 74, 73: 70}[m], v * .8, 'u') for b, d, m, v, _ in PEEKY2], scale=1.3)
    A = [(0, 3, 5, 'maj7'), (3, 3, 2, 'm7'), (6, 3, 9, 'm7'), (9, 3, 7, 'm9'), (12, 3, 10, 'maj7'), (15, 3, 7, 'm7'), (18, 3, 0, '9sus'), (21, 3, 5, '69')]
    A2 = A[:4] + [(12, 3, 10, 'maj7'), (15, 3, 10, 'm6'), (18, 3, 0, '13'), (21, 3, 5, '69')]
    B = [(0, 6, 10, 'maj7'), (6, 3, 9, 'm7'), (9, 3, 2, 'm9'), (12, 6, 10, 'm6'), (18, 3, 5, '69'), (21, 3, 0, '9sus')]
    ch = A + shift(A2, 24) + shift(B, 48) + shift(A2, 72)
    vo = voice_chords(ch, 60, 76, n=3)
    mb = s.track('box', level=-24.5, pan=-.25, send={'room': -8, 'plate': -10}, bands=[('hp', 250)])
    cl = s.track('celesta', level=-28, pan=.3, send={'plate': -8})
    hm = s.track('reed', level=-29, send={'hall': -9}, bands=[('hp', 130), ('hs', 3000, -3)])
    bs = s.track('bass', level=-24, bands=[('hp', 40)], send={'room': -16})
    for b, d, rt, v in vo:
        for o in range(0, int(d), 3):
            for k, i in enumerate((0, 1, 2, 1, 2, 1)):
                mb.note(inst.musicbox, b + o + k / 2, .5, v[i] + 12, .55 if k else .7)
            bs.note(inst.pizz, b + o, 1, 41 + (rt - 5) % 12 - (12 if (rt - 5) % 12 > 6 else 0), .8)
        for m in v:
            hm.note(inst.harmonium, b, d + .05, m - 12, .5, stops=(1, 0, 0))
        if b >= 48:
            cl.note(inst.celesta, b, 2, v[-1] + 12, .5); cl.note(inst.celesta, b + 1.5, 2, v[0] + 12, .35)
    x = s.mix(auto=[(0, -1), (24, 0), (48, -.5), (72, .8), (95.9, -1)])['main']
    x = dsp.tape(x, 5, 5, .55, 1.8, -64, 10500, lo=90, seed=14, loop=True)
    x = glue(x, -18, [('pk', 1600, 1, .8)], loop=True, match=.45, tilt=-4.5)
    export('PeekySong', x, 72, 'F major', 32, bpb=3, use='Peeky: lullaby / his approach song; also fine as a 3D source', note='3/4. Verse 1-8, 9-16, middle 17-24, last verse with second voice 25-32')


CUES = {'Chapel': chapel, 'MusicBox': musicbox, 'PeekySong': peeky}
