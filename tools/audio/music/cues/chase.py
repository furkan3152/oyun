"""Chase and Stalked: the FROWN motif at full speed. Percussion is made of what hunts you: porcelain and applause."""
import numpy as np

import dsp
import inst
from seq import Song, export, master_stems
from theme import FROWN

D2 = 38


def rnd(s):
    return np.random.default_rng(s)


def clap_burst(rng, dur, people, swell=None, gate=True):
    y = inst.applause(int(dur * dsp.SR), rng, people, loop=False, swell=swell, bank=70)
    return dsp.fade(y, .001, .02 if gate else .1)


def crowd_hit(rng, n=26):
    """The whole audience claps once, together, almost."""
    out = np.zeros((int(.22 * dsp.SR), 2))
    for _ in range(n):
        y = inst.clap1(rng, rng.uniform(.3, 1))
        i = int(abs(rng.normal(0, .011)) * dsp.SR)
        out[i:i + len(y)] += dsp.pan(y, rng.uniform(-.9, .9)) * rng.uniform(.4, 1)
    return out / np.sqrt(n)


# 8 bars of harmony in D: tonic pedal, flat second, the wrong note's chord, dominant that never settles
#        root, chord tones used by strings, brass voicing
PROG_A = [(38, (62, 65, 69), (50, 57, 62, 65)), (38, (62, 65, 69), (50, 57, 62, 65)), (39, (63, 67, 70), (51, 58, 63, 67)), (38, (62, 65, 69), (50, 57, 62, 65)),
          (34, (61, 65, 70), (46, 53, 58, 61)), (34, (61, 65, 70), (46, 53, 61, 65)), (37, (61, 64, 67), (49, 55, 61, 64)), (33, (61, 64, 70), (45, 52, 58, 61))]
PROG_B = [(41, (65, 68, 72), (53, 60, 65, 68)), (41, (65, 68, 72), (53, 60, 65, 68)), (37, (65, 68, 73), (49, 56, 61, 65)), (37, (65, 68, 73), (49, 56, 61, 65)),
          (34, (65, 70, 73), (46, 53, 58, 61)), (36, (64, 67, 70), (48, 55, 60, 64)), (33, (64, 67, 70), (45, 52, 55, 61)), (33, (61, 64, 69), (45, 52, 57, 61))]
FORM = [('A', 0), ('A', 1), ('B', 0), ('A', 2), ('A', 3), ('B', 1), ('A', 4), ('X', 0)]  # 8 bars each


def chase():
    s = Song(160, 64, seed=31, tail=4)
    r = rnd(5)
    R = {}

    def T(name, stem, **k):
        R[name] = s.track(name, stem=stem, **k)
        return R[name]
    # --- 1: legs
    lo = T('ostlow', '1_low', level=-20, bands=[('hp', 36), ('pk', 300, -2, 1), ('pk', 1400, 2, .8)], comp=dict(thr=-24, ratio=3), send={'room': -18})
    kk = T('kick', '1_low', level=-22, send={'room': -16}, comp=dict(thr=-22, ratio=2.5))
    tk = T('taiko', '1_low', level=-23, send={'hall': -14, 'room': -10}, bands=[('hp', 45)])
    vc = T('celli', '1_low', level=-23, pan=.2, send={'room': -8, 'hall': -18}, bands=[('hp', 60), ('pk', 1600, 3, .8)])
    # --- 2: hands
    pc = T('porc', '2_rhythm', level=-24, send={'room': -8, 'hall': -15}, bands=[('hp', 220)], vhum=.12)
    ap = T('claps', '2_rhythm', level=-23, send={'room': -7, 'hall': -14}, bands=[('hp', 300)])
    vl = T('ostvln', '2_rhythm', level=-22, pan=-.25, send={'room': -9, 'hall': -16}, bands=[('hp', 180), ('pk', 2800, 2, .8)])
    sn = T('snare', '2_rhythm', level=-25, send={'room': -9})
    # --- 3: face
    br = T('brass', '3_high', level=-20.5, send={'hall': -11, 'room': -12}, bands=[('hp', 90), ('pk', 2200, 2, .8)])
    hi = T('hivln', '3_high', level=-22, send={'hall': -10}, bands=[('hp', 350)])
    mz = T('muzak', '3_high', level=-24, pan=.3, send={'plate': -10}, bands=[('hp', 400), ('pk', 1800, 4, .8)], fx=lambda x: dsp.speaker(x, 420, 5200, 10, True))
    rs = T('riser', '3_high', level=-27, send={'hall': -12})
    cy = T('cym', '3_high', level=-29, send={'hall': -14})
    for sec_i, (kind, var) in enumerate(FORM):
        B0 = sec_i * 32
        prog = PROG_B if kind == 'B' else PROG_A
        for bar in range(8):
            b = B0 + bar * 4
            root, tri, bv = prog[bar]
            stop = sec_i == 3 and bar == 7     # one bar where everything stops except the audience
            if stop:
                for o, v in ((0, 1), (1, 1), (2, .95), (2.5, .95), (3, 1), (3.5, 1.1)):
                    ap.hit(crowd_hit(r, 60), b + o, 1.5 * v, hum=.002)
                    pc.hit(inst.porcelain(1, r, 760, .7, 2), b + o, v)
                br.note(inst.brass, b + 3, .9, 45, 1, kind='trombone', players=3, swell=True); br.note(inst.brass, b + 3, .9, 46, 1, kind='trombone', players=2, swell=True)
                continue
            # a bar of 3+3+2 against the straight run: the limp of something with long arms
            acc = (0, 3, 6)
            for k in range(8):
                p = root - 12 + (12 if (k % 2 if kind == 'B' else k in (3, 7)) else 0) + (1 if k == 6 and bar % 2 else 0)
                lo.note(inst.synbass, b + k / 2, .42, p + (0 if p >= 26 else 12), .95 if k in acc else .62, cut=420, env=1500)
                if kind != 'X' or bar >= 4:
                    m = root + (0, 0, 7, 12, 0, 7, 13 if bar % 2 else 12, 7)[k]
                    vc.note(inst.spic, b + k / 2, .4, m, .95 if k in acc else .55, sect='vc')
            if kind == 'X' and bar < 4:   # the floor drops out: heartbeat, breath, claps alone
                kk.hit(inst.kick(1, r, 46, .8, .2, .3), b, 1); kk.hit(inst.kick(1, r, 46, .8, .2, .3), b + .75, .7)
            else:
                for o in (0, 1, 2, 3):
                    kk.hit(inst.kick(1, r, 50, 1.1, .13, .5), b + o, 1 if o % 2 == 0 else .85)
                if bar % 4 == 3:
                    kk.hit(inst.kick(1, r, 50, 1.1, .13, .5), b + 3.5, .8)
                for o, f, v in ((0, 62, 1), (1.5, 78, .7), (3, 62, .85)) + (((3.5, 92, .6),) if bar % 2 else ()):
                    tk.hit(inst.tom(1, r, f, .30), b + o, v, (f - 77) / 60)
            if bar == 7:
                for k, f in enumerate((110, 110, 92, 92, 78, 78, 62, 62)):
                    tk.hit(inst.tom(1, r, f, .22), b + 2 + k / 4, .55 + .05 * k, (f - 85) / 50)
            # porcelain 16ths: hocket of three "bodies"
            pat = ('x.oxx.ox.xo.x.ox', 'xo.x.xo.xx.ox.oo', 'x..x..x.x.x.o.xx', 'xoxxoxxoxoxxxoxx')[(bar + var) % 4 if bar < 7 else 3]
            for k, c in enumerate(pat):
                if c != '.' and not (kind == 'X' and bar < 4 and k % 4):
                    f = (980, 1430, 1240, 1710)[(k * 5 + bar) % 4] if c == 'x' else 760
                    pc.hit(inst.porcelain(1, r, f, .7, 1.0 if c == 'x' else 1.6), b + k / 4, (1 if k % 4 == 0 else .62) * (1.15 if c == 'o' else 1), ((k * 7) % 5 - 2) / 3)
            # the crowd: stadium clap  X . X . XXX.
            cl = ((0, 1), (1, 1), (2, .9), (2.5, .9), (3, 1)) if bar % 2 else ((1, 1), (3, 1))
            for o, v in cl:
                ap.hit(crowd_hit(r), b + o, v, hum=.003)
            if bar == 7 or (kind == 'X' and bar == 3):
                ap.put(clap_burst(r, 1.5, 70, [(0, .15), (1, 1)]) * .55, s.t(b))
            if not (kind == 'X' and bar < 4):
                sn.hit(inst.snare(1, r, 178, .10, .8), b + 1, .9); sn.hit(inst.snare(1, r, 178, .10, .8), b + 3, 1)
                if bar % 4 == 3:
                    for k in range(4):
                        sn.hit(inst.snare(1, r, 178, .06, .8), b + 3 + k / 4, .35 + .13 * k)
                fig = ((0, 1, 2, 1, 0, 1, 2, 3), (2, 1, 0, 1, 2, 1, 3, 1), (0, 2, 1, 2, 0, 2, 1, 3))[(sec_i + bar // 4) % 3]
                notes = list(tri) + [tri[0] + 12]
                for k in range(16):
                    m = notes[fig[(k // 2) % 8]]
                    vl.note(inst.spic, b + k / 4, .2, m, (.95 if k % 8 in (0, 6) or k % 8 == 3 else .55), sect='vln', bright=.8)
        # --- brass: frown, augmented, over A sections
        if kind == 'A':
            for b, d, m in FROWN[:7]:
                for o, k, v in ((-7, 'trombone', .95), (5, 'trumpet', .85)) if var else ((-7, 'trombone', .9),):
                    br.note(inst.brass, B0 + 2 * b, 2 * d * .92, m + o, v, kind=k, players=2)
            if var:  # answer: stabs on the wrong note
                for o in (16, 17.5, 19, 24, 25.5, 27):
                    v = prog[int(o // 4)][2]
                    for m in v:
                        br.note(inst.brass, B0 + o, .42, m, 1.0, kind='trumpet' if m > 58 else 'trombone', players=1)
                if sec_i != 3:
                    br.note(inst.brass, B0 + 28, 3.6, 57, .95, kind='horn', players=3, swell=True); br.note(inst.brass, B0 + 28, 3.6, 58, .8, kind='horn', players=2, swell=True)
        if kind == 'B':
            for i, b in enumerate(range(0, 32, 4)):  # muzak smile, in minor, through the ceiling speaker, too fast to be sung; the fourth note is missing, as always in danger
                for (o, d, m) in ((0, .75, 76), (.75, .25, 72), (1, .5, 68), (2, .75, 68), (2.75, .25, 72), (3, 1, 73)):
                    mz.note(inst.glock, B0 + b + o, d, m + (0, 0, 1, 1, -2, 0, -3, -3)[i], .8)
                    mz.note(inst.epiano, B0 + b + o, d, m + (0, 0, 1, 1, -2, 0, -3, -3)[i], .8)
            for i in range(8):
                t = prog[i][1]
                hi.note(inst.strings, B0 + i * 4, 3.95, t[1] + 12, .85, att=.06, bright=.8, trem=13)
                hi.note(inst.strings, B0 + i * 4, 3.95, t[2] + 12, .85, att=.06, bright=.8, trem=13)
        if kind == 'A' and var >= 1:
            for i, m in enumerate((86, 86, 87, 86, 85, 85, 85, 85)):
                if sec_i == 3 and i == 7:
                    break
                hi.note(inst.strings, B0 + i * 4, 3.98, m, .8, att=.05, bright=.75, trem=13)
                if var >= 2:
                    hi.note(inst.strings, B0 + i * 4, 3.98, m + (1 if i % 4 == 3 else -5 if i in (0, 1) else -4), .6, att=.05, bright=.7, trem=14)
        if kind == 'X':
            for i in range(8):  # one long climb by semitones back to the top
                hi.note(inst.strings, B0 + i * 4, 4.1, 73 + i, .5 + .06 * i, att=.1, bright=.6 + .04 * i, trem=13)
                hi.note(inst.strings, B0 + i * 4, 4.1, 79 + i, .4 + .06 * i, att=.1, bright=.6 + .04 * i, trem=14)
            for i, (b, d, m) in enumerate(FROWN):
                br.note(inst.brass, B0 + 16 + b, d * .9, m - 7, .8, kind='horn', players=3)
                br.note(inst.brass, B0 + 24 + b, d * .9, m - 7 + 1, .95, kind='trumpet', players=2)
        if sec_i % 2 == 0 and kind != 'X':     # low brass announces every other section
            for m in (38, 45, 50, 51):
                br.note(inst.brass, B0, 3.4, m, 1.0, kind='trombone', players=2, fall=.6)
        rs.put(inst.riser(s.t(8), r, 300, 7000), s.t(B0 + 24))
        cy.hit(inst.crash(1, r, 1.2), B0, 1 if kind != 'X' else .6)
    st = s.mix()
    st = master_stems(st, -13.5, {'1_low': [('hs', 3000, 1)], '3_high': [('pk', 3200, -1.5, 1)]}, match=.55, tilt=-3.4)
    return s, st


def do_chase():
    s, st = chase()
    for k, v in st.items():
        export('Chase_' + k, v, 160, 'D minor', 64, use='Chase', group='Chase', note={'1_low': 'intensity 1: bass, legs, drums', '2_rhythm': 'intensity 2: porcelain, crowd claps, violins', '3_high': 'intensity 3: brass frown motif, tremolo, broken muzak'}[k])
    return s, st


CUES = {'Chase': do_chase}
