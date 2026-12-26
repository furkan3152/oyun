"""MallDay / MallClosing: the muzak itself."""
import numpy as np

import dsp
import inst
from arr import arpeggio, bossa_bass, comp, in_range, pad_chords, tr_mel
from seq import Song, export, glue
from theme import A6, BR, CH_A1, CH_A2, CH_B, END1, END2, chords, melody, shift, voice_chords

FILL = [[(6.5, .5, 77), (7, .5, 81), (7.5, .5, 84)], [(14.5, .5, 79), (15, .5, 82), (15.5, .5, 86)], [(22.5, .5, 81), (23, .5, 84), (23.5, .5, 88)]]
TAG = [(30, .5, 88), (30.5, .5, 84), (31, .5, 81), (31.5, .5, 79)]  # the smile again, twice as fast
SOLO = [(.5, .5, 69), (1, .5, 72), (1.5, .5, 76), (2, 1, 79), (3, .5, 76), (3.5, .5, 72), (4, 1, 77), (5, .5, 76), (5.5, 1, 72), (6.5, .5, 69), (7, .5, 65), (7.5, .5, 67),
        (8, 1.5, 69), (9.5, .5, 70), (10, .5, 74), (10.5, .5, 77), (11, 1, 81), (12, 1.5, 79), (13.5, .5, 76), (14, 1, 74), (15, 1, 72),
        (16, 1, 71), (17, .5, 72), (17.5, 1, 76), (18.5, .5, 79), (19, 1, 83), (20, 1.5, 81), (21.5, .5, 78), (22, 1, 76), (23, 1, 72),
        (24, 1, 74), (25, 1, 70), (26, .5, 73), (26.5, .5, 77), (27, 1, 79), (28, 1.5, 81), (29.5, .5, 76), (30, 1.5, 72)]


def drums(s, b0, b1, full=1.0, congas=False, crash=True, stem='main'):
    g = {k: next((t for t in s.tracks if t.name == k), None) or s.track(k, stem=stem, **v) for k, v in dict(
        kick=dict(level=-29.5, send={'room': -22}), rim=dict(level=-33, pan=-.15, send={'room': -8, 'plate': -14}),
        shk=dict(level=-35.5, pan=.35, send={'room': -14}), hat=dict(level=-37, pan=-.3, send={'room': -14}),
        cng=dict(level=-34, pan=.25, send={'room': -8}), crs=dict(level=-38, send={'plate': -10})).items()}
    r = s.tracks[0].rng
    if crash:
        g['crs'].hit(inst.crash(.5, r), b0, .7)
    for i, b in enumerate(np.arange(b0, b1 - .01, 4)):
        last = (b + 4 >= b1 - .01)
        for o, v in [(0, 1), (1.5, .45), (2, .85), (3.5, .5)]:
            g['kick'].hit(inst.kick(.8, r, 54, .6, .11, .25), b + o, v)
        for o in ((0, 1.5, 3) if i % 2 == 0 else (1, 2.5)):
            g['rim'].hit(inst.rim(.8, r), b + o, .9)
        for k in range(16):
            v = (1, .35, .6, .4)[k % 4] * (.75 + .25 * full)
            g['shk'].hit(inst.shaker(v, r, k % 2 == 1), b + k / 4, 1)
        if full > .5:
            for k in range(8):
                op = k == 7 and i % 4 == 3
                g['hat'].hit(inst.hat((.8, .45)[k % 2], r, op), b + k / 2, 1)
        if congas:
            for o, f, sl, v in [(0, 196, 0, .4), (1, 262, 1, .7), (1.75, 196, 0, .35), (2.5, 196, 0, .8), (3, 262, 0, .6), (3.5, 262, 0, .75)]:
                g['cng'].hit(inst.conga(.8, r, f, bool(sl)), b + o, v)
        if last and full > .5:
            for o, f in [(2.5, 262), (2.75, 262), (3, 196), (3.25, 262), (3.5, 196), (3.75, 175)]:
                g['cng'].hit(inst.conga(.8, r, f, o == 2.5), b + o, .7)
    return g


def mall_day():
    s = Song(112.5, 76, seed=11, tail=6)
    I, C1, X, C2, O = 0, 16, 144, 160, 288
    up = 2  # the last chorus takes the elevator up a whole tone, as it must
    intro = [(0, 4, 5, 'maj9'), (4, 4, 10, 'm6'), (8, 4, 5, 'maj9'), (12, 4, 0, '9sus')]
    inter = shift([(0, 4, 5, 'maj9'), (4, 4, 10, 'm6'), (8, 4, 7, 'm9'), (12, 4, 0, '13')], X)
    out = shift([(0, 4, 7, '69'), (4, 4, 7, 'm9'), (8, 4, 10, 'm6'), (12, 4, 0, '13')], O)
    A3u = [(b, d, (r + up) % 12, q) for b, d, r, q in shift(CH_A2, C2 + 96)]
    ch = intro + shift(chords(), C1) + inter + shift(CH_A1 + shift(CH_A2, 32) + shift(CH_B, 64), C2) + A3u + out
    ch[ch.index(A3u[0]) - 1] = (C2 + 94, 2, 2, '9')  # pivot dominant of G
    vo = voice_chords(ch, 55, 73)

    ep = s.track('ep', level=-27, pan=-.12, send={'plate': -13}, bands=[('hp', 170), ('pk', 320, -2, 1), ('pk', 1900, 2, 1), ('hs', 7000, 2)])
    comp(ep, vo, inst.epiano, .55)
    gt = s.track('gtr', level=-30, pan=-.55, send={'room': -9, 'plate': -16}, bands=[('hp', 150), ('pk', 2600, 3, .8)])
    arpeggio(gt, [v for v in vo if v[0] >= C1], inst.nylon, [0, 2, 1, 3, 2, 1, 3, 2], .5, .55, 2.0)
    bs = s.track('bass', level=-23, send={'room': -24}, bands=[('hp', 38), ('pk', 220, -1.5, 1), ('pk', 800, 2, .8)], comp=dict(thr=-26, ratio=3))
    bossa_bass(bs, ch)
    pd = s.track('pad', level=-31.5, send={'hall': -9}, bands=[('hp', 260), ('pk', 500, -2, .8), ('hs', 5000, -2)], width=1.2)
    pad_chords(pd, [v for v in voice_chords(ch, 60, 79, n=3) if v[0] >= C1 + 32], inst.strings, .5, .1, att=.35, rel=.5, bright=.35)

    fl = s.track('flute', level=-20.5, pan=.08, send={'plate': -10}, bands=[('hp', 230), ('pk', 1200, 1, 1), ('hs', 5000, 4)], hum=.007)
    phr = lambda b: .92 + .12 * np.sin(np.pi * ((b % 32) / 32))
    fl.line(inst.lead, tr_mel(A6 + END1 + shift(A6 + END2, 32), 0, C1), .72, kind='flute', dynf=phr)
    fl.line(inst.lead, tr_mel(A6 + END2, 0, C1 + 96), .78, kind='flute', dynf=phr)
    fl.line(inst.lead, tr_mel(A6 + END2, up, C2 + 96), .85, kind='flute', dynf=phr)
    # bridge countermelody: flute answers the strings
    ctr = [(5, .5, 81), (5.5, .5, 82), (6, 1.8, 85), (13, .5, 78 + 1), (13.5, .5, 81 - 1), (14, 1.8, 83), (20, .5, 82), (20.5, .5, 81), (21, .5, 79), (21.5, .5, 77), (22, 1.8, 76)]
    fl.line(inst.lead, tr_mel(ctr, 0, C1 + 64), .55, kind='flute')
    st1 = s.track('strmel', level=-23, send={'hall': -10}, bands=[('hp', 200), ('pk', 2500, 1.5, .8)])
    for c in (C1, C2):
        [st1.note(inst.strings, b, d + .05, m, .7, att=.12, bright=.55) for b, d, m in tr_mel(BR, 0, c + 64)]
        [st1.note(inst.strings, b, d + .05, m - 12, .5, att=.14, bright=.45) for b, d, m in tr_mel(BR, 0, c + 64)]
    [st1.note(inst.strings, b, d + .05, m - 12, .55, att=.12, bright=.5) for b, d, m in tr_mel(A6 + END2, up, C2 + 96)]
    # flugelhorn takes the second chorus
    fh = s.track('flugel', level=-20.5, pan=-.08, send={'plate': -10, 'hall': -18}, bands=[('hp', 180), ('pk', 900, 1.5, 1)], hum=.009, lag=.008)
    fh.line(inst.lead, tr_mel(A6 + END2, 0, C2 + 32), .62, kind='flugel', scoop=.35, vib=(5.0, 13, .35), dynf=phr)
    fh.line(inst.lead, tr_mel([(4, 2, 70), (6, 2, 70), (12, 2, 71), (14, 2, 68), (20, 1.5, 70), (21.5, .5, 72), (22, 2, 74)], 0, C2 + 64), .5, kind='flugel', scoop=.2)
    # vibes: fills, solo, doubling
    vb = s.track('vibes', level=-26, pan=.32, send={'hall': -11}, bands=[('hp', 200), ('pk', 700, -1.5, 1)])
    for c, t in ((C1, 0), (C1 + 32, 0), (C1 + 96, 0), (C2 + 32, 0), (C2 + 96, up)):
        for b, d, m in sum(FILL, []):
            vb.note(inst.vibes, b + c, 1.6, m + t, .55)
    vs = s.track('vibsolo', level=-20.5, pan=.05, send={'plate': -10, 'hall': -15}, bands=[('hp', 180), ('hs', 3500, 3)], hum=.007)
    for b, d, m in SOLO:
        vs.note(inst.vibes, b + C2, d + .3, m, .85)
        if b % 4 == 2:
            vs.note(inst.vibes, b + C2, d + .3, m - 5 if m - 5 in (72, 74, 76, 67, 69) else m - 4 if (m - 4) % 12 in (0, 5, 7, 9, 2) else m, .4)
    for b, m in [(X, 76), (X + 1.5, 72), (X + 2, 69), (X + 3, 67), (X + 4, 65), (X + 5.5, 67), (X + 6, 73), (X + 8, 74), (X + 9.5, 77), (X + 10, 81), (X + 12, 79), (X + 13.5, 76), (X + 14, 74)]:
        vb.note(inst.vibes, b, 2, m, .7)
    gl = s.track('glock', level=-31, pan=.45, send={'hall': -9}, bands=[('hp', 500), ('hs', 8000, 2)])
    for c, t in ((0, 0), (C1, 0), (C1 + 32, 0), (C1 + 96, 0), (C2 + 32, 0), (C2 + 96, up)):
        for b, d, m in TAG:
            gl.note(inst.glock, (b + c) if c else b - 30, 1, m + t, .6)
        if c >= C1:
            [gl.note(inst.glock, b + c, 1, m + 12 + t, .45) for b, d, m in A6 if b % 8 < 4 and (c > C1)]
    gl.note(inst.glock, 6, 2, 85, .5)            # intro: the wrong note, alone, almost missed
    [gl.note(inst.glock, O + 8 + i, 2, m, .5) for i, m in enumerate((89, 85, 82, 79))]
    drums(s, 0, C1, .3, crash=False)
    drums(s, C1, C1 + 32, .4, crash=False)
    drums(s, C1 + 32, X, 1)
    drums(s, X, C2, .4, crash=False)
    drums(s, C2, C2 + 96, 1, congas=True)
    drums(s, C2 + 96, O + 16, 1, congas=True)
    sn = s.track('snaps', level=-34, pan=.1, send={'room': -4, 'plate': -10})
    for b in np.arange(C2 + 96, O + 14, 2):
        for k in range(3):
            sn.hit(inst.clap1(sn.rng, .9), b + 1, .8, (k - 1) * .5, hum=.009)
    x = s.mix(auto=[(0, -2), (C1 - 1, -1.5), (C1, -1.5), (C1 + 31, -1.2), (C1 + 32, -.3), (C1 + 63, 0), (C1 + 64, -1), (C1 + 92, .4), (C1 + 96, .4), (X, -1), (X + 14, -1), (C2, -1),
                    (C2 + 31, -.8), (C2 + 33, -.4), (C2 + 64, -.8), (C2 + 94, 1), (C2 + 96, 1.6), (O, 1), (O + 15.9, -2)])['main']
    x = dsp.tape(x, 3, 1.6, .5, .4, -74, 15500, seed=5, loop=True)
    x = glue(x, -17, MALL_EQ, loop=True)
    export('MallDay', x, 112.5, 'F major (last chorus G)', 76, use='MallDay', note='4 intro, 32 chorus 1, 4 interlude, 28 chorus 2 with a truck-driver modulation, 4 turnaround')
    return s


MALL_EQ = [('pk', 550, -2, .9), ('hs', 2600, 3.0)]


def mall_closing():
    """Same tune an hour before the lights go. The machine is tired: slower, a tone lower, half the band went home."""
    s = Song(90, 36, seed=12, tail=6)
    t = -2
    ch = [(b, d, (r + t) % 12, q) for b, d, r, q in chords() + shift([(0, 4, 5, 'maj9'), (4, 4, 10, 'm6'), (8, 4, 5, 'maj9'), (12, 4, 10, 'm6')], 128)]
    vo = voice_chords(ch, 53, 71)
    ep = s.track('ep', level=-25, pan=-.1, send={'mall': -12}, bands=[('hp', 150), ('pk', 320, -2, 1), ('hs', 6000, 1)])
    comp(ep, vo, inst.epiano, .42, seed=8, pats=[[(0, 2.4, 1), (2.5, 1.3, .7)], [(0, 1.4, 1), (1.5, 2.3, .8)], [(0, 3.8, .9)]])
    bs = s.track('bass', level=-23.5, bands=[('hp', 38), ('pk', 220, -1.5, 1), ('pk', 800, 2, .8)], comp=dict(thr=-26, ratio=3))
    bossa_bass(bs, ch, .6, sparse=True)
    pd = s.track('pad', level=-31, send={'mall': -10}, bands=[('hp', 240), ('hs', 4000, -3)])
    pad_chords(pd, voice_chords(ch, 58, 76, n=3), inst.strings, .45, .1, att=.6, rel=.9, bright=.25)
    vb = s.track('vibes', level=-21, pan=.15, send={'mall': -11}, bands=[('hp', 180), ('pk', 700, -1, 1)], hum=.012)
    mel = tr_mel(melody(), t)
    for i, (b, d, m) in enumerate(mel):
        if b < 32 or 64 <= b < 96:
            if (b, m) in ((22, 76),):      # a bar the vibraphone forgets
                continue
            vb.note(inst.vibes, b, d + .6, m, .62)
    fh = s.track('flugel', level=-21, pan=-.1, send={'mall': -10}, bands=[('hp', 180), ('pk', 900, 1.5, 1)], hum=.016, lag=.03)
    fh.line(inst.lead, [e for e in mel if 32 <= e[0] < 64 or e[0] >= 96], .45, kind='flugel', scoop=.45, vib=(4.6, 16, .4))
    for b, m in [(128, 76), (129.5, 72), (130, 69), (131, 67), (134, 73), (136, 76), (137.5, 72), (138, 69), (139, 67), (142, 73)]:
        vb.note(inst.vibes, b, 3, m + t, .45)
    r = s.track('shk', level=-41, pan=.3, send={'room': -12})
    rm = s.track('rim', level=-37, pan=-.2, send={'mall': -8})
    kk = s.track('kick', level=-32)
    for i, b in enumerate(np.arange(0, 144, 4)):
        for k in range(8):
            r.hit(inst.shaker((.9, .45)[k % 2], r.rng, k % 2 == 1), b + k / 2)
        for o in ((0, 1.5, 3) if i % 2 == 0 else (1, 2.5)):
            rm.hit(inst.rim(.7, r.rng), b + o, .8)
        kk.hit(inst.kick(.7, r.rng, 52, .5, .12, .1), b); kk.hit(inst.kick(.7, r.rng, 52, .5, .12, .1), b + 2, .7)
    x = s.mix()['main']
    x = dsp.tape(x, 5, 11, .45, 2.2, -62, 9500, lo=60, seed=9, loop=True, dropouts=7)
    x = glue(x, -19, [('pk', 250, -2, .8), ('pk', 2500, 1.5, .8), ('hs', 6000, 1)], loop=True)
    export('MallClosing', x, 90, 'E flat major', 36, use='MallClosing', note='one 32-bar chorus + 4 bars where the tape keeps landing on the wrong note')


CUES = {'MallDay': mall_day, 'MallClosing': mall_closing}
