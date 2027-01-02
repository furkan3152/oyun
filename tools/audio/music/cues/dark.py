"""Unease, Dread, Stalked: the theme under water, upside down, and counting your steps."""
import numpy as np

import dsp
import inst
from dsp import SR, TAU, db
from arr import tr_mel
from seq import Song, export, master_stems
from theme import A6, FROWN, SMILE


def lfo(n, cycles, ph=0.0, lo=0.0, hi=1.0):
    """Whole number of turns -> loops."""
    return lo + (hi - lo) * (.5 - .5 * np.cos(TAU * (cycles * np.arange(n) / n + ph)))


def drone(n, partials, rng, det=.12):
    """Beating sine pairs with loop-exact frequencies. partials: [(midi, gain, lfo cycles)]."""
    t = np.arange(n) / SR
    out = np.zeros((n, 2))
    for m, g, c in partials:
        f = float(dsp.mtof(m))
        for k in (-1, 1):
            fq = round((f + k * det * rng.uniform(.5, 1.4)) * n / SR) * SR / n
            y = np.sin(TAU * fq * t + rng.random() * 6) * g * lfo(n, c, rng.random(), .25, 1)
            out += dsp.pan(y, .6 * k)
    return out


def ghost(n, rng, notes, voicefn, win=.5, seed=0):
    """Play a phrase, then smear it over the whole cue."""
    s = Song(120, 16, seed=seed, tail=2)
    t = s.track('g', level=-20)
    for b, d, ms in notes:
        for m in ms:
            t.note(voicefn, b, d, m, .6)
    return dsp.stretch(s.mix()['main'], n, win, seed)


def unease():
    s = Song(60, 24, seed=51, tail=8)
    n, r = s.N, np.random.default_rng(51)
    bed = ghost(n, r, [(0, 16, (50, 57, 64, 69)), (16, 16, (50, 58, 61, 65)), (32, 16, (50, 57, 64, 72)), (48, 16, (49, 55, 61, 64))], inst.strings, .7, 3) * db(-22)
    bed = dsp.eq(bed, [('hp', 110), ('lp', 2600), ('pk', 300, -3, .8)], True)
    gl = ghost(n, r, [(b * 2, d * 2.2, (m,)) for b, d, m in A6 + [(24, 6, 73)]], inst.vibes, .25, 5) * db(-29)  # the tune, about six times too slow
    dr = drone(n, [(26, .3, 2), (38, .32, 3), (45, .10, 5), (62, .012, 4)], r) * .10
    t = np.arange(n) / SR
    hum = sum(g * np.sin(TAU * round(60 * h * n / SR) * SR / n * t) for h, g in ((2, .5), (4, .22), (6, .10), (10, .05))) * .007 * lfo(n, 7, .2, .5, 1)  # fluorescent tubes
    air = np.stack([dsp.noise(n, r, 250, 1800, -3) for _ in range(2)], 1) * db(-46) * lfo(n, 3, .4, .3, 1)[:, None]
    bed = bed * lfo(n, 2, .1, .55, 1)[:, None] + gl * lfo(n, 3, .5, .15, 1)[:, None] + dr + hum[:, None] + air
    b2 = s.track('glass', level=-33, stem='bed', send={'void': -4}, bands=[('hp', 400)])
    for b, m in ((6, 88), (19, 85), (33, 81), (46, 88), (58, 85), (71, 93), (84, 85)):
        y = inst.modal(dsp.mtof(m) * np.array([1, 2.76, 5.4]), np.array([1, .12, .03]), np.array([2.4, 1, .4]), np.zeros(3), int(6 * SR))
        a = int(1.3 * SR); y[:a] *= np.linspace(0, 1, a) ** 2   # bowed, not struck
        b2.put(y * .5, s.t(b), 1, .5 * (-1) ** b)
    p = s.track('one', level=-27, stem='pulse', send={'void': -7, 'room': -12}, echo=dict(time=1.5, fb=.55, n=5, lp=1800, mix=-7), bands=[('hp', 150)])
    for i, (b, m) in enumerate(((2, 76), (10, 76), (18, 76), (26, 76), (34, 76), (42, 76), (49.5, 72), (58, 76), (66, 76), (74, 76), (82, 76), (89.5, 73))):  # one note left of the whole tune
        p.note(inst.vibes, b, 3, m, .55, depth=.1)
    h = s.track('heart', level=-28, stem='pulse', send={'room': -14}, bands=[('lp', 240)], hum=0)
    for b in range(0, 96, 4):
        h.hit(inst.kick(1, r, 41, .35, .16, 0), b, 1); h.hit(inst.kick(1, r, 41, .35, .13, 0), b + .42, .6)
    k = s.track('tick', level=-37, stem='pulse', send={'mall': -3}, bands=[('hp', 600)])
    for b in (3.02, 7.03, 12.5, 15.01, 23.04, 24.1, 31, 38.47, 39.02, 47.01, 55, 56.31, 63.03, 70.5, 71, 79.02, 87, 87.33, 95.01):
        k.hit(inst.rim(.7, r), b, r.uniform(.5, 1), r.uniform(-.8, .8))
    lp = s.track('lowpiano', level=-30, stem='pulse', send={'void': -8})
    for b, m in ((0, 26), (32, 26), (56, 25), (72, 26)):
        lp.note(inst.piano, b, 22, m, .5); lp.note(inst.piano, b + .03, 20, m + 12, .35)
    st = s.mix()
    st['bed'] = st['bed'] + bed * db(-24 - dsp.lufs(bed)) * 1.0
    st = master_stems(st, -23, match=.35, tilt=-5)
    for a, v in st.items():
        export('Unease_' + a, v, 60, 'D minor', 24, use='Unease', group='Unease', note=dict(bed='tune smeared to a sixth of its speed, tubes, glass', pulse='single vibraphone note, heartbeat, a lamp ticking as it cools')[a])


def dread():
    s = Song(60, 24, seed=52, tail=10)
    n, r = s.N, np.random.default_rng(52)
    t = np.arange(n) / SR
    bed = ghost(n, r, [(0, 24, (38, 45, 51, 56, 62)), (24, 20, (37, 45, 50, 57, 61)), (44, 20, (39, 44, 50, 58, 63))], inst.strings, .9, 7)
    bed = dsp.eq(bed, [('hp', 80), ('lp', 1700)], True) * lfo(n, 3, .2, .45, 1)[:, None]
    met = ghost(n, r, [(4 * i, 4, (m,)) for i, m in enumerate((74, 75, 80, 81, 86, 87, 74, 75, 69, 68, 80, 86, 85, 74, 75, 80))], inst.glock, 1.1, 9)
    met = dsp.eq(met, [('hp', 500), ('lp', 6500)], True) * lfo(n, 5, .7, .1, 1)[:, None] ** 2
    fc = 280 * 2 ** (2.2 * lfo(n, 4, .3)) + 40
    wind = np.stack([dsp.svf(np.tile(dsp.noise(n, r), 2), np.tile(fc, 2), 3.0, 1)[n:] for _ in range(2)], 1) * lfo(n, 4, .35, .2, 1)[:, None]
    x = bed * db(-20 - dsp.lufs(bed)) + met * db(-29 - dsp.lufs(met)) + wind * db(-31 - dsp.lufs(wind)) + drone(n, [(26, .3, 2), (27, .16, 5), (38, .25, 3), (44, .06, 7)], r, .3) * .09
    # strings: FROWN eight times slower, always a semitone higher when it returns
    sp = s.track('pont', level=-23, stem='strings', send={'void': -8, 'hall': -8}, bands=[('hp', 150), ('pk', 2800, -2, 1)])
    gl = s.track('gliss', level=-27, stem='strings', send={'void': -6}, bands=[('hp', 200)])
    for k, tr in enumerate((-7, -6, -5)):
        for b, d, m in FROWN:
            sp.note(inst.strings, k * 32 + b * 4, d * 4 + .6, m + tr, .8, att=.9, rel=1.4, pont=True, vib=.4, voices=5, swell=[(0, .25), (.55, 1), (1, .3)])
            sp.note(inst.strings, k * 32 + b * 4 + .2, d * 4 + .4, m + tr - 11, .6, att=1.2, rel=1.4, pont=False, bright=.3, vib=.3, voices=5, swell=[(0, .2), (.6, 1), (1, .3)])
    for b, m, g in ((12, 81, -3), (28, 86, 1.5), (44, 78, 4), (60, 88, -5), (76, 82, 2), (88, 84, 1)):
        for o in (0, 1, 2.1):
            gl.note(inst.strings, b, 6, m + o, .7, att=1.5, rel=1.5, pont=True, gliss=g * (1 - o * .12), voices=3, trem=9, swell=[(0, 0), (.7, 1), (1, .1)])
    lo = s.track('boom', level=-24, stem='low', send={'void': -12}, hum=0)
    for i, b in enumerate((0, 16, 32, 44, 48, 64, 80, 92)):
        lo.hit(inst.boom(1, r, 36.7 if i % 3 else 34.6, 1.6), b, 1 if b % 16 == 0 else .55)
    gr = s.track('growl', level=-24, stem='low', send={'hall': -13}, bands=[('hp', 38), ('lp', 1500), ('pk', 140, 2, 1)])
    for b, m, d in ((4, 26, 7), (20, 27, 8), (36, 26, 6), (52, 25, 8), (68, 27, 7), (84, 26, 8)):
        q = int(d * SR)
        e = np.sin(np.pi * np.arange(q) / q) ** .7
        w = 1 + .25 * np.sin(TAU * 5.5 * np.arange(q) / SR) * np.linspace(0, 1, q)
        y = inst.bowed(float(dsp.mtof(m + 12)), .05 + .20 * e * w, .35 + .5 * e, r, .35) + .7 * inst.bowed(float(dsp.mtof(m + 12)) * 1.012, .05 + .2 * e, .4 + .4 * e, r, .3)
        gr.put(dsp.fade(y * e, .2, .6), s.t(b), 1, .2 * (-1) ** b)
    st = s.mix()
    st['bed'] = x
    st = master_stems(st, -20, match=.4, tilt=-5)
    for a, v in st.items():
        export('Dread_' + a, v, 60, 'D minor', 24, use='Dread', group='Dread', note=dict(bed='cluster, bowed metal, wind', strings='FROWN motif 4x slower, rising a semitone each time', low='booms and bowed contrabass')[a])


def stalked():
    s = Song(120, 40, seed=53, tail=5)
    r = np.random.default_rng(53)
    #      root, triad
    P = [(38, (62, 65, 69)), (38, (62, 65, 70)), (39, (63, 67, 70)), (37, (61, 64, 70)), (38, (62, 68, 69))]  # 8 bars each
    a = s.track('steps', level=-27, stem='1', send={'hall': -8, 'room': -9}, bands=[('hp', 80)], vhum=.15)  # skin, not porcelain: a lone porcelain step always means that something moved
    lo = s.track('lowpulse', level=-24, stem='1', bands=[('hp', 34), ('lp', 1100)], send={'room': -18})
    cl = s.track('clock', level=-33, stem='1', pan=-.3, send={'room': -9}, bands=[('hp', 500)])
    ln = s.track('longvla', level=-30, stem='1', send={'hall': -8}, bands=[('hp', 150)])
    pz = s.track('pizz', level=-23, stem='2', pan=.2, send={'room': -7, 'hall': -14}, bands=[('hp', 90), ('pk', 1500, 3, .8)])
    tv = s.track('trem', level=-25, stem='2', send={'hall': -10}, bands=[('hp', 180)])
    vc = s.track('vc', level=-24, stem='2', pan=-.2, send={'room': -9}, bands=[('hp', 60)])
    tm = s.track('toms', level=-22, stem='3', send={'hall': -11, 'room': -10}, bands=[('hp', 40)])
    sp = s.track('spic', level=-23, stem='3', pan=-.2, send={'room': -9, 'hall': -15}, bands=[('hp', 180)])
    hv = s.track('high', level=-25, stem='3', send={'hall': -9}, bands=[('hp', 400), ('pk', 3000, -2, 1)])
    hn = s.track('horn', level=-23, stem='3', send={'hall': -9}, bands=[('hp', 80)])
    pc = s.track('porc3', level=-27, stem='3', send={'room': -8}, bands=[('hp', 250)])
    for bar in range(40):
        b, (root, tri) = bar * 4, P[bar // 8]
        # footsteps that stop when you stop: the pattern keeps losing a step
        step = [(0, 1), (1, .8), (2, 1), (3, .8), (3.5, .5)] if bar % 4 != 3 else [(0, 1), (1, .7)]
        for o, v in step:
            a.hit(inst.tom(1, r, 128 if o % 2 == 0 else 152, .055), b + o, v, .35 if o % 2 else -.35, hum=.006)
        for o, l, v in ((0, .3, 1), (.75, .2, .6), (2.5, .3, .7)):
            lo.note(inst.synbass, b + o, l, root - 12, v, cut=160, env=420)
        for k in range(8):
            cl.hit(inst.rim((.8, .35)[k % 2], r), b + k / 2, .8)
        if bar % 8 in (2, 6):
            ln.note(inst.strings, b, 7.5, tri[0] - (0 if bar % 8 == 2 else 1), .6, att=1.4, rel=1.2, pont=True, vib=.2, voices=5, swell=[(0, .1), (.6, 1), (1, .2)])
        # 2: frown as pizzicato eighths + tremolo violas
        fr = [m + root - 38 - 7 for _, _, m in FROWN]     # D F A Bb A F E
        seq8 = [fr[0], fr[1], fr[2], fr[3], fr[2], fr[1], fr[6], fr[1]]
        for k in range(8):
            pz.note(inst.pizz, b + k / 2, .4, seq8[k] - (12 if k % 4 == 0 else 0), .9 if k % 3 == 0 else .65)
        for m in tri[:2]:
            tv.note(inst.strings, b, 4.05, m, .6, att=.12, bright=.5, trem=11, swell=[(0, .4), (.8, 1), (1, .45)] if bar % 2 else None)
        vc.note(inst.strings, b, 1.4, root, .8, att=.03, rel=.1, bright=.6); vc.note(inst.strings, b + 1.5, .4, root, .7, att=.02, rel=.1); vc.note(inst.strings, b + 2, 1.9, root + (1 if bar % 4 == 3 else 0), .8, att=.03, rel=.15)
        # 3
        for o, f, v in ((0, 58, 1), (.75, 74, .55), (1.5, 74, .8), (2, 58, .9), (2.75, 74, .55), (3, 92, .7), (3.5, 92, .8)):
            tm.hit(inst.tom(1, r, f, .28), b + o, v, (f - 74) / 45)
        if bar % 8 == 7:
            for k in range(8):
                tm.hit(inst.tom(1, r, 110 - 6 * k, .2), b + 2 + k / 4, .5 + .06 * k)
        for k in range(16):
            m = (tri[0], tri[1], tri[2], tri[1])[k % 4] + (12 if k % 8 in (3, 6) else 0)
            sp.note(inst.spic, b + k / 4, .2, m, .95 if k in (0, 3, 6, 10, 12) else .5, sect='vln', bright=.75)
        if bar % 2 == 0:
            i = (bar % 8) // 2
            for m in (81 + i, 82 + i, 87 + i):
                hv.note(inst.strings, b, 8.05, m, .55, att=.25, bright=.7, trem=13, swell=[(0, .5), (.9, 1), (1, .6)])
        if bar % 4 == 1:
            hn.note(inst.brass, b, 3.6, 49, .8, kind='horn', players=3, swell=True); hn.note(inst.brass, b + 4, 2.6, 50, .9, kind='horn', players=3)
            hn.note(inst.brass, b, 3.6, 61, .6, kind='trombone', players=2, swell=True); hn.note(inst.brass, b + 4, 2.6, 62, .7, kind='trombone', players=2)
        for k in (2, 5, 7, 10, 13, 15):
            pc.hit(inst.porcelain(1, r, 1300 + 170 * (k % 3), .7, .9), b + k / 4, .8, (k % 5 - 2) / 3)
    st = master_stems(s.mix(), -16, match=.5, tilt=-4)
    for a, v in st.items():
        export('Stalked_' + a, v, 120, 'D minor', 40, use='Stalked', group='Stalked', note={'1': 'tension 1: muffled drum in walking rhythm, low pulse, clock', '2': 'tension 2: pizzicato FROWN, tremolo', '3': 'tension 3: toms, spiccato, horns on the wrong note'}[a])


CUES = {'Unease': unease, 'Dread': dread, 'Stalked': stalked}
