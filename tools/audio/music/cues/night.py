"""NightFun: the mall is yours. Sneaky bass and vibes; the smile motif sits unchanged on a D dorian groove."""
import numpy as np

import dsp
import inst
from arr import tr_mel
from seq import Song, export, glue
from theme import A6, BR, END1, END2, shift, voice_chords

RIFF = [[(0, .55, 0, 1), (.75, .2, 12, .6), (1.5, .25, -2, .7), (1.75, .5, 0, .85), (2.5, .25, 3, .8), (2.75, .45, 5, .9), (3.5, .25, 6, .7), (3.75, .2, 7, .7)],
        [(0, .55, 0, 1), (.75, .2, 0, .4), (1.5, .25, 7, .8), (1.75, .25, 5, .7), (2.25, .25, 3, .75), (2.5, .5, 0, .9), (3.25, .2, 12, .6), (3.5, .4, -1, .75)]]
RIFFM = [[(o, l, {3: 4, 6: 6}.get(i, i), v) for o, l, i, v in b] for b in RIFF]


def night():
    s = Song(96, 48, seed=41, swing=.57, div=.25, tail=4)
    r = np.random.default_rng(4)
    A = [(0, 4, 2, 'm9'), (4, 4, 2, 'm9'), (8, 4, 7, 'm9'), (12, 4, 0, '13'), (16, 4, 9, 'm9'), (20, 4, 2, '9')]
    a1 = A + [(24, 2, 7, 'm9'), (26, 2, 10, 'm6'), (28, 2, 2, 'm9'), (30, 2, 9, '7b9')]
    b1 = [(0, 4, 10, 'maj9'), (4, 4, 3, '9'), (8, 4, 9, 'm7'), (12, 4, 8, 'dim7'), (16, 4, 7, 'm9'), (20, 4, 0, '9sus'), (24, 2, 9, 'm7'), (26, 2, 2, '7b9'), (28, 2, 4, 'm7'), (30, 2, 9, '7b9')]
    vamp = [(0, 8, 2, 'm9'), (8, 4, 7, '13'), (12, 4, 9, '7b9')]
    ch = vamp + shift(a1, 16) + shift(a1, 48) + shift(b1, 80) + shift(a1, 112) + shift(vamp, 144) + shift(vamp, 160) + shift(vamp, 176)
    vo = voice_chords(ch, 54, 71)
    bs = s.track('bass', level=-20.5, bands=[('hp', 36), ('pk', 240, -2, 1), ('pk', 900, 4, .8), ('hs', 2500, 3)], comp=dict(thr=-24, ratio=3.5, att=.012), send={'room': -20}, hum=.003)
    for bar in range(48):
        b = bar * 4
        cs = [c for c in ch if c[0] < b + 4 and c[0] + c[1] > b]
        for o, l, iv, v in (RIFF if 'm' in cs[0][3] and cs[0][3][0] == 'm' and cs[0][3] != 'maj9' else RIFFM)[bar % 2]:
            c = next(c for c in cs if c[0] <= b + o + .01 < c[0] + c[1])
            root = 26 + (c[2] - 26) % 12
            root += 12 if root < 31 else 0
            bs.note(inst.bass, b + o, l, root + iv, .9 * v, tone=.85)
    ep = s.track('ep', level=-29, pan=-.3, send={'room': -8, 'plate': -15}, bands=[('hp', 200), ('pk', 2000, 3, .8)])
    for i, (b, d, _, v) in enumerate(vo):
        if b < 16:
            continue
        for bb in np.arange(b, b + d - .01, 4 if d >= 4 else 2):
            pat = ((.5, .2), (2.25, .25), (2.75, .2)) if i % 2 else ((1.5, .2), (1.75, .5), (3.5, .2))
            for o, l in pat:
                if o < d:
                    ep.chord(inst.epiano, bb + o, l, v, .75)
    vb = s.track('vibes', level=-19.5, pan=.12, send={'plate': -11, 'room': -12}, bands=[('hp', 170), ('pk', 600, -1, 1), ('hs', 3500, 4)], hum=.006)
    # syncopated reading of the tune: pushes the fourth note of every bar
    def sync(m):
        return [(b - .25 if (b % 4 in (2, 3) and b % 8 < 4) else b, d, p) for b, d, p in m]
    for b, d, m in sync(tr_mel(A6 + END1, 0, 16)) + sync(tr_mel(A6 + END2, 0, 48)):
        vb.note(inst.vibes, b, min(d, 1.4), m, .8, hard=1.0, motor=5.6)
        if b >= 48 and b % 8 < 4:
            vb.note(inst.vibes, b, min(d, 1.4), m - 5 if (m - 5) % 12 in (0, 2, 4, 5, 7, 9, 11) else m - 4, .5, hard=1.0)
    # answers
    for c in (16, 48, 112):
        for b, m in ((6.75, 81), (7, 84), (7.25, 86), (7.5, 81), (14.75, 82), (15, 86), (15.25, 88), (15.5, 82), (22.75, 84), (23, 88), (23.25, 90), (23.5, 84)):
            vb.note(inst.vibes, c + b, .5, m, .55, hard=1)
    # whistled bridge, pizzicato mice
    wh = s.track('whistle', level=-23, pan=-.1, send={'plate': -8}, bands=[('hp', 400)], hum=.008)
    wh.line(inst.lead, tr_mel(BR, 12, 80), .7, kind='whistle', porta=.09, vib=(5.5, 28, .22))
    wh.line(inst.lead, tr_mel(A6 + END2, 12, 112), .7, kind='whistle', porta=.08, vib=(5.5, 25, .25))
    pz = s.track('pizz', level=-24.5, pan=.4, send={'room': -7, 'hall': -16}, bands=[('hp', 140), ('pk', 1500, 2, .8)])
    for i, (b, d, _, v) in enumerate(vo):
        if not (48 <= b < 144):
            continue
        for k in range(int(d * 2)):
            if (k % 8) in (1, 2, 4, 6, 7):
                pz.note(inst.pizz, b + k / 2, .4, v[(k * 3 + i) % 4] + (12 if k % 8 == 4 else 0), .75)
    for b, d, m in tr_mel(A6 + END2, -12, 112):
        pz.note(inst.pizz, b, .5, m, .9)
    # breakdown 144-176: bass talks, vibes giggle; 176-192 everyone sneaks back
    for c in (144, 160, 176):
        for k, (b, m) in enumerate(((1, 76), (1.25, 72), (1.5, 69), (1.75, 67), (5.5, 69), (5.75, 72), (6, 74), (9, 77), (9.25, 74), (9.5, 70), (9.75, 69), (13, 73), (13.25, 76), (13.5, 79), (14.5, 82))):
            vb.note(inst.vibes, c + b, .8, m + (12 if c == 160 else 0), .7 if c != 144 else .5, hard=1)
    # kit
    kk = s.track('kick', level=-25, send={'room': -20}); rm = s.track('rim', level=-30, pan=-.1, send={'room': -7})
    sp = s.track('snap', level=-28.5, pan=.05, send={'room': -4, 'plate': -13}); hh = s.track('hat', level=-35, pan=-.3, send={'room': -14})
    sh = s.track('shk', level=-36, pan=.35, send={'room': -14}); cg = s.track('conga', level=-29, pan=.3, send={'room': -8}); pp = s.track('porc', level=-31, pan=-.5, send={'hall': -8})
    for bar in range(48):
        b = bar * 4
        thin = bar < 4 or 36 <= bar < 40
        for o in (1, 3):
            for k in range(3):
                sp.hit(inst.clap1(r, 1), b + o, .8, (k - 1) * .35, hum=.007)
        if not thin or bar >= 2:
            for o, v in ((0, 1), (1.75, .6), (2.5, .85)) if bar % 2 == 0 else ((0, 1), (2.25, .55), (2.5, .9), (3.75, .5)):
                kk.hit(inst.kick(.9, r, 54, .8, .12, .35), b + o, v)
        if not thin:
            for k in range(16):
                hh.hit(inst.hat((.85, .3, .6, .4)[k % 4], r, k == 14 and bar % 4 == 3), b + k / 4)
            for o in (.75, 1.5, 2.75, 3.25) if bar % 2 else (.5, 2.25, 3.5):
                rm.hit(inst.rim(.7, r), b + o, .7)
        if bar >= 12:
            for k in range(16):
                sh.hit(inst.shaker((.9, .3, .6, .4)[k % 4], r, k % 2 == 1), b + k / 4)
            for o, f, sl, v in ((.5, 262, 0, .6), (.75, 262, 0, .4), (1.5, 196, 0, .8), (2, 262, 1, .7), (3, 196, 0, .7), (3.25, 262, 0, .5), (3.75, 262, 0, .6)):
                cg.hit(inst.conga(.8, r, f, bool(sl)), b + o, v)
        if bar % 8 == 7:  # somebody in the window joins in
            pp.hit(inst.porcelain(1, r, 1250, .3, 1.6), b + 3.5, .7); pp.hit(inst.porcelain(1, r, 1600, .3, 1.6), b + 3.75, .5)
    x = s.mix(auto=[(0, -2.5), (15, -2), (16, 0), (47, 0), (48, .5), (80, -.4), (111, .3), (112, 1.2), (143, 1.2), (144, -2), (159, -1.6), (160, -.8), (176, 0), (191.9, -2)])['main']
    x = dsp.tape(x, 3, .8, .5, .3, -76, 16000, seed=6, loop=True)
    x = glue(x, -16.5, [('pk', 280, -1.5, .9)], loop=True)
    export('NightFun', x, 96, 'D dorian', 48, use='NightFun', note='swung 16ths; 4 riff, 8 theme, 8 theme + pizzicato, 8 whistled bridge, 8 tutti, 4+4 breakdown, 4 return')


CUES = {'NightFun': night}
