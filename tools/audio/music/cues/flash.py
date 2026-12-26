"""1996: The Living Window. Studio band, shout chorus, applause bed, station ident."""
import numpy as np

import dsp
import inst
from arr import comp, tr_mel
from dsp import SR, db
from seq import Song, export, glue
from theme import A6, BR, CH_A1, CH_A2, CH_B, END1, END2, SETS, SMILE, shift, voice_chords


def below(m, chord, n=3):
    """Close block voicing: n chord tones under melody note m."""
    _, _, r, q = chord
    pcs = {(r + i) % 12 for i in SETS[q]}
    out, p = [], m - 2
    while len(out) < n and p > m - 20:
        if p % 12 in pcs and (not out or out[-1] - p >= 1):
            out.append(p)
        p -= 1
    return out


def at(ch, b):
    return next(c for c in ch if c[0] <= b + .01 < c[0] + c[1])


def swing_kit(s, b0, b1, r, full=1.0):
    g = {t.name: t for t in s.tracks}
    rd = g.get('ride') or s.track('ride', level=-30, pan=.35, send={'studio': -10})
    hh = g.get('hh') or s.track('hh', level=-34, pan=-.35, send={'studio': -10})
    kk = g.get('kick') or s.track('kick', level=-28, send={'studio': -14})
    sn = g.get('snare') or s.track('snare', level=-27, send={'studio': -8})
    cr = g.get('crash') or s.track('crash', level=-30, pan=-.2, send={'studio': -8})
    for i, b in enumerate(np.arange(b0, b1 - .01, 4)):
        for o, v in ((0, .8), (1, 1), (1.5, .55), (2, .8), (3, 1), (3.5, .55)):
            rd.hit(inst.hat(.8, r, ride=True), b + o, v)
        for o in (1, 3):
            hh.hit(inst.hat(.7, r), b + o); sn.hit(inst.snare(.9, r, 200, .09), b + o, .9 * full)
        for o in range(4):
            kk.hit(inst.kick(.9, r, 56, .7, .1, .3), b + o, .9 if o == 0 else .55)
        for o in ((1.5,), (2.5, 3.5), (.5,), (3.5,))[i % 4]:
            sn.hit(inst.snare(.5, r, 210, .06), b + o, .35)
        if i % 8 == 7:
            for k, v in enumerate((.5, .6, .7, .85, 1, 1)):
                sn.hit(inst.snare(.9, r, 200, .08), b + 2 + k / 3, v)
            for k, f in enumerate((160, 130, 100)):
                kk.hit(inst.tom(.8, r, f, .18), b + 3 + k / 3, .8)
    cr.hit(inst.crash(1, r, .9), b0, 1)


def walking(tr, ch, lo=29):
    rng = np.random.default_rng(6)
    prev = None
    for i, (b, d, r, q) in enumerate(ch):
        R = lo + (r - lo) % 12
        nxt = lo + (ch[(i + 1) % len(ch)][2] - lo) % 12
        S = SETS[q]
        third, fifth = R + (3 if q.startswith('m') and not q.startswith('maj') or q == 'dim7' else 5 if 'sus' in q else 4), R + (6 if q == 'dim7' else 7)
        app = nxt + int(rng.choice([-1, 1, 2] if nxt > lo + 1 else [1, 2]))
        seq = [R, third, fifth, app] if rng.random() < .6 else [R, fifth - (12 if fifth > 43 else 0), third, app]
        if d == 2:
            seq = [R, app]
        for k in range(int(d)):
            tr.note(inst.upright, b + k, .93, seq[k % len(seq)] if k < 4 else R, .9 if k % 2 == 0 else .8)
    return tr


def horns(s, mel, ch, t0, vel=.8, lead8=True, short=.0):
    tp = next(t for t in s.tracks if t.name == 'trumpets'); tb = next(t for t in s.tracks if t.name == 'bones'); sx = next(t for t in s.tracks if t.name == 'saxes')
    for b, d, m in mel:
        c = at(ch, b)
        dd = d * .92 if d >= 1 else d * .7
        fall = 1.5 if d >= 2 and b % 8 >= 6 else 0
        tp.note(inst.brass, t0 + b, dd, m, vel, kind='trumpet', players=2, fall=fall)
        v = below(m, c, 4)
        for k, x in enumerate(v[:2]):
            tp.note(inst.brass, t0 + b, dd, x, vel * .8, kind='trumpet', players=1, fall=fall)
        for x in v[2:]:
            tb.note(inst.brass, t0 + b, dd, x, vel * .85, kind='trombone', players=1, fall=fall)
        if lead8:
            tb.note(inst.brass, t0 + b, dd, m - 12, vel * .85, kind='trombone', players=1, fall=fall)


def tv(x, loop, seed=1):
    """Studio tape, broadcast chain: a little narrow, a little hot, still music."""
    x = dsp.tape(x, 6, 2.2, .9, 1.4, -66, 11500, lo=70, seed=seed, loop=loop)
    return dsp.eq(x, [('pk', 2200, 1.5, .8), ('hp', 65)], loop)


def flash_loop():
    s = Song(144, 48, seed=61, swing=.64, tail=4)
    r = np.random.default_rng(61)
    shout = [(0, 2, 5, '69'), (2, 2, 2, '7b9'), (4, 2, 7, 'm9'), (6, 2, 0, '13'), (8, 2, 9, 'm7'), (10, 2, 2, '9'), (12, 2, 7, 'm9'), (14, 2, 0, '13')]
    base = CH_A1 + shift(CH_A2, 32) + shift(CH_B, 64) + shift(CH_A2, 96)
    ch = base + shift(shout, 128) + shift(shout, 144) + shift(shout, 160) + shift(shout[:4] + [(8, 2, 10, 'm6'), (10, 2, 5, '69'), (12, 4, 0, '13')], 176)
    s.track('trumpets', level=-20, pan=.12, send={'studio': -7}, bands=[('hp', 160), ('pk', 2600, 2, .8)], lag=.004)
    s.track('bones', level=-23, pan=-.25, send={'studio': -7}, bands=[('hp', 90)], lag=.006)
    s.track('saxes', level=-24.5, pan=-.35, send={'studio': -8}, bands=[('hp', 120)], hum=.007)
    walking(s.track('bass', level=-21.5, bands=[('hp', 40), ('pk', 700, 3, .8)], comp=dict(thr=-24, ratio=3), send={'studio': -18}), ch)
    vo = voice_chords(ch, 55, 73)
    comp(s.track('piano', level=-27, pan=.3, send={'studio': -8}, bands=[('hp', 180), ('hs', 3000, 3)]), vo, lambda m, d, v, g: inst.piano(m, d, v, g, felt=0, pedal_rel=.05), .8, seed=2,
         pats=[[(0, .4, 1), (1.5, .5, .9)], [(1, .3, .8), (2.5, .5, 1)], [(.5, .4, .9), (3.5, .4, .9)]])
    og = s.track('organ', level=-29, pan=-.1, send={'studio': -8}, bands=[('hp', 200)])
    for b, d, _, v in vo:
        if 64 <= b < 128:
            for m in v:
                og.note(lambda m, d, v, g: inst.harmonium(m, d, v, g, (1, .6, 0)), b, d * .97, m, .5)
    swing_kit(s, 0, 64, r, .85); swing_kit(s, 64, 96, r, .6); swing_kit(s, 96, 192, r, 1)
    horns(s, A6 + END1, CH_A1, 0, .78)
    horns(s, A6 + END2, CH_A2, 96, .95)
    xy = s.track('xylo', level=-25, pan=.4, send={'studio': -8}, bands=[('hp', 400)])
    for b, d, m in shift(A6 + END2, 32):
        c = at(ch, b)
        for k in range(max(1, int(d * 2))):   # game-show xylophone: rolls of eighths under the reeds
            xy.note(inst.glock, b + k / 2, .4, m + 12 if k % 2 == 0 else below(m, c, 1)[0] + 12, .8 if k == 0 else .45)
    sx = next(t for t in s.tracks if t.name == 'saxes')
    for _ in (0,):   # sax soli on A2 and the bridge, three parts
        for sect, t0, chx in ((A6 + END2, 32, CH_A2), (BR, 64, CH_B)):
            parts = [[], [], []]
            for b, d, m in sect:
                v = [m] + below(m, at(chx, b), 2)
                for k in range(3):
                    parts[k].append((t0 + b, d, v[k] - 0))
            for k in range(3):
                sx.line(inst.lead, parts[k], .85 - .1 * k, kind='sax', p=(k - 1) * .4, vib=(5.3, 20, .3), scoop=.25)
    # brass punctuation behind the saxes
    for t0 in (32, 64):
        for b in (6.5, 14.5, 22.5, 30.5):
            c = at(ch, t0 + b)
            for m in voice_chords([c], 60, 76)[0][3]:
                next(t for t in s.tracks if t.name == 'trumpets').note(inst.brass, t0 + b, .35, m, .85, kind='trumpet', players=1)
                next(t for t in s.tracks if t.name == 'trumpets').note(inst.brass, t0 + b + 1, .25, m, .75, kind='trumpet', players=1)
    # shout chorus: the smile riff in stop time - SMILE! (clap clap)
    riff = [(0, .5, 76), (.5, .5, 72), (1, .5, 69), (1.5, 1, 67), (3, .5, 69), (3.5, .5, 72), (4, 2, 74)]
    cp = s.track('claps', level=-27, send={'studio': -5}, bands=[('hp', 300)])
    for k, t0 in enumerate((128, 136, 144, 152, 160, 168, 176)):
        horns(s, [(b, d, m + (2 if k % 2 else 0) if m != 76 or k % 2 == 0 else 77) for b, d, m in riff], [(c[0] - t0, *c[1:]) for c in ch], t0, .9)
        for o in (6.5, 7, 7.5):
            for j in range(9):
                cp.hit(inst.clap1(r, r.uniform(.5, 1)), t0 + o, .5, r.uniform(-.8, .8), hum=.014)
        sx.line(inst.lead, [(t0 + 6, .5, 69), (t0 + 6.5, .5, 72), (t0 + 7, 1, 77 if k % 2 == 0 else 74)], .8, kind='sax', scoop=.3)
    horns(s, [(0, .4, 74), (1.5, .4, 77), (3, .4, 81), (4, 3, 79)], [(c[0] - 184, *c[1:]) for c in ch], 184, 1)
    x = s.mix(auto=[(0, -.5), (32, -1), (64, -1.6), (95, -.5), (96, .5), (128, .8), (191, .5)])['main']
    x = glue(tv(x, True), -15.5, [('pk', 300, -1.5, .8)], loop=True, tilt=-4.2)
    export('Flashback_Loop', x, 144, 'F major', 48, use='Flashback', group='Flashback', note='swing 8ths; A brass, A saxes + xylophone, B, A tutti, 16-bar shout with audience claps')


def flash_jingle():
    s = Song(144, 5, seed=62, swing=.64, loop=False, tail=2.4)
    r = np.random.default_rng(62)
    s.track('trumpets', level=-18, pan=.12, send={'studio': -7}, bands=[('hp', 160), ('pk', 2600, 2, .8)]); s.track('bones', level=-21, pan=-.25, send={'studio': -7}); s.track('saxes', level=-60)
    ch = [(0, 4, 5, 'maj9'), (4, 4, 2, 'm9'), (8, 2, 7, 'm9'), (10, 2, 10, 'm6'), (12, 8, 5, '69')]
    horns(s, [(0, .75, 76), (1, .5, 72), (1.5, .5, 69), (2.5, 1.2, 67), (4, .75, 69), (5, .5, 72), (5.5, 2.2, 74), (8, .4, 77), (9, .4, 81), (10, .4, 77), (10.5, .4, 73), (11, .8, 73), (12, 5.5, 84)], ch, 0, .95)
    b = s.track('bass', level=-22)
    walking(b, ch[:4]); b.note(inst.upright, 12, 6, 29, 1)
    gl = s.track('gl', level=-24, pan=.4, send={'studio': -5})
    for i, m in enumerate((77, 79, 81, 84, 86, 89, 91, 93, 96, 98, 101)):
        gl.note(inst.glock, 12.3 + i * .17, 1, m, .7)
    k = s.track('kit', level=-23, send={'studio': -9})
    for i in range(10):
        k.hit(inst.snare(.8, r, 200, .07), -.0 + 11 + i * .1, .25 + .07 * i)
    for o in (0, 1.5, 2.5, 4, 5.5, 8, 9, 10, 10.5, 11, 12):
        k.hit(inst.kick(1, r, 56, .7, .12, .3), o, .8); k.hit(inst.snare(.9, r, 200, .09), o, .5)
    for o in np.arange(0, 12, 1):
        k.hit(inst.hat(.8, r, ride=True), o, .35)
    k.hit(inst.crash(1, r, 1.0), 0, .5); k.hit(inst.crash(1, r, 1.3), 12, .9)
    tp = s.track('timp', level=-24, send={'studio': -6})
    for i in range(24):
        tp.hit(inst.tom(1, r, 87, .3), 12 + i * .16, .5 * (1 - i / 30))
    x = glue(tv(s.mix()['main'], False, 2), -14, loop=False, tilt=-4)
    export('Flashback_Jingle', dsp.fade(x, .001, .4), 144, 'F major', 5, loop=False, use='Flashback', group='Flashback', note='show open; start Flashback_Loop at 6.667 s (4 bars) for a tight join, tail overlaps')


def flash_applause():
    r = np.random.default_rng(63)
    n = 32 * SR
    x = inst.applause(n, r, 130, 1.0, swell=[(0, .85), (.25, 1), (.5, .8), (.75, 1), (1, .85)])
    x = x * db(-21 - dsp.lufs(x))
    ch = np.zeros((n, 2))
    for _ in range(60):  # woo!
        d = r.uniform(.5, 1.3)
        m = r.uniform(62, 79)
        y = inst.voice([(0, d * .35, m, .9, 'u'), (d * .35, d, m + r.uniform(3, 8), .9, 'u' if r.random() < .6 else 'a')], r, scale=r.uniform(.9, 1.15), porta=.22, tail=.3, breath=2)
        i = r.integers(0, n); idx = (i + np.arange(len(y))) % n
        ch[idx] += dsp.pan(y, r.uniform(-.9, .9)) * r.uniform(.25, .5)
    ch = ch * db(-38 - dsp.lufs(ch))
    y = x + ch + dsp.reverb(x + ch * 1.5, 'studio', True) * db(-5)
    y = glue(tv(y, True, 3), -19, loop=True, match=.35)
    export('Flashback_Applause', y, None, '', None, use='Flashback', group='Flashback', note='happy studio audience, 130 individual clappers; loop')


def station():
    """MERRY-TV ident, 1996."""
    s = Song(100, 3, seed=64, loop=False, tail=2.2)
    r = np.random.default_rng(64)
    b = s.track('bell', level=-19, send={'plate': -8}, bands=[('hp', 200), ('hs', 5000, 2)])
    for i, (bb, d, m) in enumerate(((0, .5, 76), (.5, .5, 72), (1, .5, 69), (1.5, .5, 67), (2, .5, 72), (2.5, 6, 74))):
        b.note(inst.epiano, bb, d + 1, m + 2, 1.0, tine=2.5); b.note(inst.glock, bb, 2, m + 14, .6)
    p = s.track('swell', level=-22, send={'plate': -8})
    for m in (50, 57, 62, 66, 69, 76):
        p.note(inst.pad, 2.5, 5.5, m, .8, att=.08, rel=.9, cut=3800)
    v = s.track('vox', level=-21, send={'plate': -7})
    for m in (62, 66, 69, 76):
        v.note(inst.choir, 2.5, 5, m, .8, vow='a', att=.08, rel=.5, voices=6)
    for m in (62, 66, 69, 74):
        s.tracks[-1].note(inst.brass, 2.5, .5, m, .6, kind='trumpet', players=1)
    u = s.track('sub', level=-24)
    u.note(inst.sub, 2.5, 4.5, 38, 1, rel=.5); u.hit(inst.boom(1, r, 49, .5), 2.5, .8)
    w = s.track('whoosh', level=-30, send={'plate': -10})
    w.put(inst.riser(s.t(2.5), r, 500, 9000), 0)
    x = s.mix()['main']
    x = dsp.tape(x, 6, 9, .7, 3.0, -56, 9000, lo=80, seed=4)
    x = glue(x, -15, match=.4)
    export('Jingle_Station1996', dsp.fade(x[:7 * SR], .001, 1.2), 100, 'D major', 3, loop=False, use='1996 tapes: Merryfield local TV ident', note='VHS generation loss included')


CUES = {'Flashback_Loop': flash_loop, 'Flashback_Jingle': flash_jingle, 'Flashback_Applause': flash_applause, 'Jingle_Station1996': station}
