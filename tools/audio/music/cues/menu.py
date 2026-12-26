"""Menu (someone is watching) and MenuMorning (after a good ending)."""
import numpy as np

import dsp
import inst
from arr import arpeggio, tr_mel
from dsp import SR, TAU, db
from seq import Song, export, glue
from theme import A6, BR, END1, END2, SMILE, chords, heal, heal_ch, melody, shift, voice_chords, CH_A1, CH_A2, CH_B


def felt(m, d, v, r):
    return inst.piano(m, d, v, r, bright=1.4)


def blip(r, f, up=True):
    """Interface pop: tiny filtered sine chirp."""
    n = int(.09 * SR)
    t = np.arange(n) / SR
    y = np.sin(TAU * (f * t + (f * .25 if up else -f * .15) * t * t / .09)) * np.exp(-t / .018)
    return dsp.fade(y + .15 * np.sin(TAU * f * 2 * t) * np.exp(-t / .01), .001, .02)


def menu():
    s = Song(64, 32, seed=81, tail=8)
    n = s.N
    r = np.random.default_rng(81)
    ch = [(0, 8, 2, 'm9'), (8, 8, 10, 'maj9'), (16, 8, 2, 'm9'), (24, 4, 10, 'm6'), (28, 4, 0, '9sus')] + shift(CH_A1, 32) + shift(CH_B[:4], 64) + shift([(16, 8, 7, 'm9'), (24, 8, 10, 'm6')], 64) + \
        [(96, 8, 5, 'maj9'), (104, 8, 2, 'm9'), (112, 8, 10, 'm6'), (120, 8, 9, '7b9')]
    vo = voice_chords(ch, 50, 69)
    pd = s.track('pad', level=-25, send={'hall': -6}, bands=[('hp', 120), ('pk', 270, -6, .7), ('lp', 4200)])
    for b, d, _, v in vo:
        for m in v:
            pd.note(inst.pad, b, d + .2, m, .6, att=1.8, rel=2.2, cut=1100)
    pn = s.track('piano', level=-20, send={'hall': -7, 'pianoroom': -10}, bands=[('hp', 90), ('pk', 2400, 2, .8)], echo=dict(time=s.t(.75) * 1.0, fb=.42, n=5, lp=2200, mix=-13), hum=.014)
    for b, d, m in tr_mel(A6 + END1, 0, 32):
        pn.note(felt, b, d + .6, m, .55 if b % 4 else .62)
    for b, d, m in tr_mel(SMILE[:4], 0, 96) + tr_mel(SMILE[:4], 0, 112):
        pn.note(felt, b, d + 1, m, .42)
    pn.note(felt, 104, 5, 74, .4); pn.note(felt, 118, 6, 73, .38); pn.note(felt, 118.05, 6, 61, .30)
    for b, m in ((2, 69), (6, 76), (12, 74), (18, 69), (22, 76), (25, 73)):
        pn.note(felt, b, 4, m, .36)
    for b, d, rt, v in vo:
        pn.note(felt, b, d, 29 + (rt - 5) % 12, .40)
    vl = s.track('strings', level=-24, send={'hall': -6}, bands=[('hp', 200)])
    for b, d, m in tr_mel(BR[:12], -12, 64) + [(88, 4, 65), (92, 4, 61)]:
        vl.note(inst.strings, b, d + .1, m + 0, .6, att=.5, rel=1.0, bright=.35)
        vl.note(inst.strings, b, d + .1, m + 12, .35, att=.7, rel=1.0, bright=.3, pont=False)
    sb = s.track('sub', level=-25, bands=[('lp', 300)])
    for b, d, rt, v in vo:
        sb.note(inst.sub, b, d - .3, 26 + (rt - 2) % 12, .7, att=.4, rel=.8, drive=.3)
    # the stream: viewer-count pops and hearts, tuned to the harmony so they belong to the piece
    ui = s.track('ui', level=-27.5, send={'room': -10, 'hall': -14}, hum=0, vhum=.2)
    for b in np.sort(r.uniform(0, 128, 58)):
        v = next(x for x in vo if x[0] <= b < x[0] + x[1])[3]
        m = int(r.choice(v)) + 24
        ui.hit(blip(r, float(dsp.mtof(m)), r.random() < .8), b, r.uniform(.3, 1), r.uniform(-.8, .8))
        if r.random() < .15:
            ui.hit(blip(r, float(dsp.mtof(m + 7))), b + .12, .6, r.uniform(-.8, .8))
    kk = s.track('heart', level=-29, bands=[('lp', 200)], hum=0)
    for b in range(32, 96, 4):
        kk.hit(inst.kick(1, r, 44, .3, .17, 0), b); kk.hit(inst.kick(1, r, 44, .3, .14, 0), b + .45, .5)
    x = s.mix(auto=[(0, -2.5), (30, -1), (32, 0), (64, 0), (92, .3), (96, -1.5), (127.9, -2.5)])['main']
    crowd = dsp.eq(inst.applause(n, r, 40, .5, swell=[(0, .7), (.3, .3), (.6, .8), (1, .7)]), [('lp', 1500), ('hp', 250)], True)  # far below, something like rain that is not rain
    crowd = dsp.reverb(crowd, 'mall', True)
    t = np.arange(n) / SR
    fan = np.stack([dsp.noise(n, r, 90, 900, -4) for _ in range(2)], 1) * db(-50)
    whine = np.sin(TAU * round(15734 * .5 * n / SR) * SR / n * t)[:, None] * db(-66)
    x = x + crowd * db(-37 - dsp.lufs(crowd)) + fan + whine
    x = dsp.tape(x, 3, 4, .4, 1.0, -70, 13000, seed=8, loop=True)
    x = glue(x, -20, [('pk', 260, -3, .7), ('hs', 3000, 2.5)], loop=True, match=.55, tilt=-4.4, ratio=1.5)
    export('Menu', x, 64, 'D minor / F major', 32, use='Menu', note='8 bars room, theme once on felt piano, strings bridge, question; tuned viewer pops; crowd as rain')


def morning():
    s = Song(76, 34, seed=82, tail=5)
    r = np.random.default_rng(82)
    intro = [(0, 4, 5, 'maj9'), (4, 4, 10, 'maj9')]
    ch = intro + shift(heal_ch(CH_A1 + shift(CH_A2, 32) + shift(CH_B, 64) + shift(CH_A2, 96)), 8)
    ch = [(b, d, r_, q) if not (q == '9' and r_ == 3) else (b, d, 7, 'm9') for b, d, r_, q in ch]
    vo = voice_chords(ch, 52, 69)
    gt = s.track('gtr', level=-23, pan=-.35, send={'room': -9, 'plate': -14}, bands=[('hp', 100), ('pk', 220, -2, 1), ('pk', 3500, 2, .8)])
    arpeggio(gt, vo, inst.steel, [0, 2, 3, 1, 2, 3, 1, 2], .5, .62, 2.6)
    for b, d, rt, v in vo:
        gt.note(inst.steel, b, min(d, 3.8), 41 + (rt - 5) % 12 - (12 if (rt - 5) % 12 > 7 else 0), .7)
    g2 = s.track('gtr2', level=-29, pan=.55, send={'room': -9, 'plate': -12}, bands=[('hp', 200)])
    arpeggio(g2, [v for v in vo if v[0] >= 40], inst.nylon, [3, 1, 2, 3, 0, 2, 1, 3], .5, .5, 2)
    pn = s.track('piano', level=-20, pan=.05, send={'pianoroom': -9, 'hall': -15}, bands=[('hp', 100), ('pk', 2500, 2, .8), ('hs', 6000, 2)], hum=.009)
    pf = lambda m, d, v, g: inst.piano(m, d, v, g, felt=.0, bright=.62)
    M = [e for e in heal(melody())]
    M = [(b, d, {73: 74}.get(m, m)) for b, d, m in M]
    for b, d, m in tr_mel(M, 0, 8):
        if 72 <= b < 104:
            continue
        pn.note(pf, b, d + .3, m, .62 + (.08 if b >= 104 else 0))
        if b >= 104 and b % 4 == 0:
            pn.note(pf, b, d, m - 12, .45)
    st1 = s.track('strings', level=-22, send={'hall': -8}, bands=[('hp', 150), ('pk', 2500, 1.5, .8)])
    br = [(0, 3, 74), (3, .5, 72), (3.5, .5, 74), (4, 2, 77), (6, 2, 74), (8, 3, 72), (11, .5, 71), (11.5, .5, 72), (12, 2, 74), (14, 2, 71)] + [e for e in BR if e[0] >= 16]
    for b, d, m in tr_mel(br, 0, 72):
        st1.note(inst.strings, b, d + .1, m, .7, att=.2, bright=.5); st1.note(inst.strings, b, d + .1, m - 12, .5, att=.25, bright=.4)
    pdv = voice_chords(ch, 58, 76, n=3)
    pd = s.track('pad', level=-29, send={'hall': -7}, bands=[('hp', 200)])
    for b, d, _, v in pdv:
        if b >= 40:
            for m in v:
                pd.note(inst.strings, b, d + .1, m, .5, att=.6, rel=.9, bright=.3, voices=5)
    bs = s.track('bass', level=-24, bands=[('hp', 38)], comp=dict(thr=-26, ratio=2.5))
    for b, d, rt, v in vo:
        if b >= 40:
            bs.note(inst.upright, b, min(d, 2.8), 29 + (rt - 5) % 12, .75)
            if d == 4:
                bs.note(inst.upright, b + 3, .9, 29 + (rt - 5) % 12 + 7 - (12 if (rt - 5) % 12 > 5 else 0), .5)
    sh = s.track('shk', level=-37, pan=.3, send={'room': -10}); kk = s.track('kick', level=-29); tb = s.track('tamb', level=-38, pan=-.4, send={'room': -8})
    for b in np.arange(40, 136, .5):
        sh.hit(inst.shaker(.9 if b % 1 == 0 else .5, r, b % 1 != 0), b)
    for b in range(40, 136, 4):
        kk.hit(inst.kick(.8, r, 50, .5, .14, .1), b); kk.hit(inst.kick(.7, r, 50, .5, .14, .1), b + 2.5, .7)
        if b >= 104:
            tb.hit(inst.tamb(.8, r), b + 1); tb.hit(inst.tamb(.8, r), b + 3)
    gl = s.track('glock', level=-31, pan=.4, send={'hall': -8}, bands=[('hp', 500)])
    for b, m in ((0, 88), (2, 84), (4, 86), (6, 81), (38, 88), (38.5, 84), (39, 81), (39.5, 79), (134, 88), (134.5, 84), (135, 81), (135.5, 79)):
        gl.note(inst.glock, b, 2, m, .5)
    x = s.mix(auto=[(0, -3), (8, -2.2), (39, -1.5), (40, -.5), (72, 0), (100, .8), (104, 1.4), (130, 1), (135.9, -3)])['main']
    x = glue(x, -18, [('pk', 260, -1.5, .8)], loop=True, tilt=-4.2, ratio=1.5)
    export('MenuMorning', x, 76, 'F major', 34, use='MenuMorning', note='theme healed: every D flat is now D')


CUES = {'Menu': menu, 'MenuMorning': morning}
