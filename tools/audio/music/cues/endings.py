"""EndingWarm (somebody came), EndingCold (everybody watched), Credits."""
import numpy as np

import dsp
import inst
from arr import arpeggio, bossa_bass, comp, tr_mel
from dsp import SR, TAU, db
from mall import FILL, SOLO, TAG, drums
from mom import LH, left, sing
from scipy.fft import irfft, rfft, rfftfreq
from seq import Song, export, glue
from theme import A6, BR, CH_A1, CH_A2, CH_B, END1, END2, SMILE, heal, heal_ch, shift, voice_chords

H2 = [(24, 1.5, 81), (25.5, .5, 79), (26, 1.5, 77), (27.5, .5, 74), (28, 1.5, 72), (29.5, .5, 76), (30, 2, 77)]


def warm():
    """Mom's key, Mom's piano; then the room fills up: guitar, strings, a bass. No drums, nobody claps."""
    tm = lambda b: 1 + .03 * np.sin(np.pi * ((b - 4) % 8) / 8) - .15 * np.exp(-((b - 67.5) / 1.5) ** 2) - (.35 * np.clip((b - 92) / 10, 0, 1))
    s = Song(74, 26, seed=91, loop=False, tail=5, tempo=tm)
    T = -4
    A, B, C = 4, 36, 68
    lh = s.track('lh', level=-25, send={'pianoroom': -9, 'hall': -16}, bands=[('pk', 230, -2, .9)], hum=.008)
    rh = s.track('rh', level=-20, send={'pianoroom': -9, 'hall': -14}, bands=[('hp', 120), ('pk', 2600, 2, .7), ('hs', 6000, 2)], hum=.008)
    seq1 = ['Db', 'Bbm', 'Ebm', 'Ab7', 'Fm', 'Bb7']
    left(lh, 0, 'Db', vel=.36)
    for t0, v in ((A, .40), (C, .50)):
        for i, c in enumerate(seq1):
            left(lh, t0 + 4 * i, c, vel=v + .01 * i)
        left(lh, t0 + 24, 'Ebm', 4, v); left(lh, t0 + 26, 'Gb6', 4, v); left(lh, t0 + 28, 'Db', 8, v - .05)
    for i, c in enumerate(['Gb', 'Gb6', 'Db/F', 'Edim', 'Ebm', 'Absus']):
        left(lh, B + 4 * i, c, vel=.42)
    left(lh, B + 24, 'Fm', 4, .46); left(lh, B + 26, 'Bb7', 4, .46); left(lh, B + 28, 'Ebm', 4, .42); left(lh, B + 30, 'Ab7', 4, .40)
    sing(rh, tr_mel(heal(A6 + END2), T, A), .52)
    m2 = tr_mel(heal(A6 + END2), T, C)
    sing(rh, m2, .66)
    for b, d, m in m2:
        if b % 2 == 0:
            rh.note(inst.piano, b, d, m - 12, .42)
    br = [(b, d, 74 if (m == 73) else m) for b, d, m in BR]
    sing(rh, [(b, d, m - 12) for b, d, m in tr_mel(br, T, B)], .36)
    st = s.track('strings', level=-21, send={'hall': -8}, bands=[('hp', 130), ('pk', 2500, 1.5, .8)])
    for b, d, m in tr_mel(br, T, B):
        st.note(inst.strings, b, d + .1, m, .7, att=.2, bright=.5); st.note(inst.strings, b, d + .1, m - 12, .5, att=.25, bright=.4)
    ch = heal_ch(shift(CH_A2, A) + shift(CH_B, B) + shift(CH_A2, C))
    ch = [(b, d, (r + T) % 12, q) for b, d, r, q in ch]
    for b, d, _, v in voice_chords(ch, 53, 72, n=3):
        if b >= C:
            for m in v:
                st.note(inst.strings, b, d + .1, m, .45, att=.4, rel=.8, bright=.35)
    for b, d, m in ((C, 4, 80), (C + 4, 4, 77), (C + 8, 4, 78), (C + 12, 4, 75), (C + 16, 4, 75), (C + 20, 4, 77), (C + 24, 4, 78), (C + 28, 5, 80)):   # descant over the last verse
        st.note(inst.strings, b, d + .1, m, .5, att=.35, rel=1.2, bright=.45)
    gt = s.track('gtr', level=-26, pan=-.4, send={'room': -8, 'plate': -14}, bands=[('hp', 120), ('pk', 3000, 2, .8)])
    arpeggio(gt, [v for v in voice_chords(ch, 52, 70) if v[0] >= A + 16 and v[0] < C + 26], inst.nylon, [0, 2, 1, 3, 2, 3, 1, 2], .5, .55, 2.4)
    bs = s.track('bass', level=-25, bands=[('hp', 38)], comp=dict(thr=-26, ratio=2.5))
    for b, d, rt, q in ch:
        if b >= B:
            bs.note(inst.upright, b, d * .95, 25 + (rt - 1) % 12 + (12 if (rt - 1) % 12 < 3 else 0), .75)
    ce = s.track('cel', level=-29, pan=.35, send={'hall': -8}, bands=[('hp', 300)])
    for b, d, m in tr_mel(SMILE, T + 12, C + 28.5, .5):
        ce.note(inst.celesta, b, 3, m, .5)
    for i, m in enumerate((37, 44, 53, 56, 60, 65, 68, 77)):  # last chord, rolled
        (lh if m < 57 else rh).note(inst.piano, C + 32 + i * .14, 12, m, .42 - .02 * i)
    st.note(inst.strings, C + 32, 3.5, 56, .4, att=.6, rel=1.6, bright=.3); st.note(inst.strings, C + 32, 3.5, 65, .4, att=.6, rel=1.6, bright=.3)
    x = s.mix(auto=[(0, -2.5), (A, -2), (A + 28, -1), (B, -.5), (B + 28, .5), (C, 1.2), (C + 24, .8), (C + 32, -1.5), (120, -2)])['main']
    x = glue(x, -18, [('pk', 280, -1.5, .8)], match=.45, tilt=-4.8, ratio=1.5)
    export('EndingWarm', dsp.fade(x, .001, 1.5), 74, 'D flat major', 26, loop=False, use='EndingWarm', note='one-shot; piano, then guitar, strings, bass. Wrong note healed')


def cold():
    """Applause rings a room tuned to the wrong chord. By the middle you can no longer tell clapping from choir."""
    n = 96 * SR
    r = np.random.default_rng(92)
    s = Song(60, 24, seed=92, tail=8)
    dry = inst.applause(n, r, 90, 1.0, swell=[(0, 1), (.35, .7), (.6, .55), (.85, .9), (1, 1)])
    fr = rfftfreq(n, 1 / SR)

    X = rfft(dry, axis=0)
    # flatten the clapping first, or the low notes of the chord have nothing to feed on
    P = np.convolve((np.abs(X) ** 2).mean(1), np.ones(8001) / 8001, 'same')
    W = 1 / np.sqrt(P + P.max() * 1e-5)

    def ring(notes, bw=.9):
        H = np.zeros(len(fr))
        for m, g in notes:
            f0 = float(dsp.mtof(m))
            for h in range(1, 13):
                f = f0 * h
                if f > 7000:
                    break
                b = bw * (1 + .25 * h)
                lo, hi = np.searchsorted(fr, (f - 60 * b, f + 60 * b))
                H[lo:hi] += g / h ** 1.0 / (1 + ((fr[lo:hi] - f) / b) ** 2)
        y = irfft(X * (H * W)[:, None], n, axis=0)
        return y / np.sqrt((y ** 2).mean())
    t = np.arange(n) / n
    a = ring([(34, 1), (41, .6), (46, .8), (49, .7), (53, .7), (55, .35), (61, .8), (65, .35), (73, .35)])  # Bbm6: the wrong chord
    b = ring([(29, .8), (36, .5), (41, .9), (48, .8), (52, .4), (55, .4), (60, .6), (64, .5), (72, .2)])     # Fmaj9: the smile
    w = .5 - .5 * np.cos(TAU * 2 * t)
    ton = a * np.sqrt(1 - w)[:, None] + b * np.sqrt(w)[:, None]
    dw = (.5 + .5 * np.cos(TAU * t))[:, None]
    far = dsp.reverb(dsp.eq(dry, [('lp', 2600), ('hp', 200)], True), 'mall', True)
    x = ton * db(-21 - dsp.lufs(ton)) + far * db(-30 - dsp.lufs(far)) * (.35 + .65 * dw) + dry * db(-34 - dsp.lufs(dry)) * dw ** 2
    vb = s.track('v', level=-32, send={'void': -4}, bands=[('hp', 200)])
    for b_, d, m in [(24, 3, 76), (27, 1, 72), (28, 2, 69), (30, 4, 67), (56, 3, 69), (59, 1, 72), (60, 6, 73)]:   # smile, and it does not come back up
        vb.note(inst.vibes, b_, d + 2, m, .5, depth=.1)
    q = s.track('c', level=-34, send={'void': -6})
    for b_, m in ((40, 61), (72, 61), (80, 60)):
        q.note(inst.choir, b_, 7, m, .6, vow='m', vow2='u', att=2, rel=2)
    x = x + s.mix()['main']
    x = glue(x, -19, [('pk', 300, -2, .8)], loop=True, match=.3, tilt=-4.5, ratio=1.5)
    export('EndingCold', x, 60, 'B flat minor 6 / F', 24, use='EndingCold', note='applause convolved into tuned resonances; surfaces as real clapping at the loop point')


def credits():
    """Everything the evening was, in order: her piano, the mall band, the elevator modulation, the whole hall, one pair of hands."""
    tm = lambda b: 1 - .10 * np.exp(-((b - 31) / 1.6) ** 2) - (.45 * np.clip((b - 240) / 12, 0, 1)) + (0 if b < 32 else .04)
    s = Song(100, 64, seed=93, loop=False, tail=9, tempo=tm)
    r = np.random.default_rng(93)
    P1, V1, B1, V2, X, L1, L2 = 0, 32, 64, 96, 128, 144, 176
    G = 2
    half = [(b, d, m) for b, d, m in A6 + END2]
    up = lambda c: [(b, d, (rt + G) % 12, q) for b, d, rt, q in c]
    inter = shift([(0, 4, 10, 'maj9'), (4, 4, 3, '9'), (8, 4, 7, 'm9'), (12, 2, 9, 'm7'), (14, 2, 2, '9')], X)
    ch = shift(heal_ch(CH_A2), P1) + shift(CH_A2, V1) + shift(CH_B, B1) + shift(CH_A2, V2) + inter + shift(up(CH_A1), L1) + shift(up(heal_ch(CH_A2)), L2) + \
        [(208, 4, 0, 'maj9'), (212, 4, 0, 'm6'), (216, 4, 11, 'm7'), (220, 4, 4, 'm9'), (224, 4, 9, 'm9'), (228, 4, 2, '9sus'), (232, 8, 7, '69')]
    vo = voice_chords(ch, 54, 72)
    # piano opens alone
    pf = lambda m, d, v, g: inst.piano(m, d, v, g, felt=0, bright=.7)
    pn = s.track('piano', level=-21, send={'pianoroom': -9, 'hall': -14}, bands=[('hp', 70), ('pk', 260, -2, .9), ('hs', 5000, 2)], hum=.008)
    for b, d, m in half[:-1] + [(30, 2, 77)]:
        m = 74 if m == 73 else m
        pn.note(pf, b, d + .3, m, .62)
    for b, d, rt, v in vo:
        if b < 32:
            pn.note(pf, b, d, 41 + (rt - 5) % 12 - 12, .5)
            for k in range(int(d * 2)):
                if k:
                    pn.note(pf, b + k / 2, 1.2, sorted(v)[(0, 1, 2, 3, 2, 1, 2, 3)[k % 8]] - (12 if k % 8 == 1 else 0), .36)
        elif b >= L1:
            for o in (0, 1.5, 2.5) if d >= 4 else (0,):
                for m in v:
                    pn.note(pf, b + o, 1.2, m, .6)
                pn.note(pf, b + o, 1.2, 43 + (rt - 7) % 12 - 12, .6)
    body = [c for c in ch if c[0] >= V1 and c[0] < 232]
    ep = s.track('ep', level=-28, pan=-.2, send={'plate': -12}, bands=[('hp', 180), ('pk', 1900, 2, 1), ('hs', 6000, 2)])
    comp(ep, [v for v in vo if V1 <= v[0] < L1], inst.epiano, .55)
    gt = s.track('gtr', level=-29, pan=-.55, send={'room': -9}, bands=[('hp', 150), ('pk', 2800, 3, .8)])
    arpeggio(gt, [v for v in vo if V1 <= v[0] < 232], inst.steel, [0, 2, 1, 3, 2, 1, 3, 2], .5, .6, 2)
    bs = s.track('bass', level=-22.5, bands=[('hp', 36), ('pk', 220, -1.5, 1), ('pk', 800, 2, .8)], comp=dict(thr=-26, ratio=3))
    bossa_bass(bs, body, .78); bs.note(inst.bass, 232, 9, 31, .8)
    fl = s.track('flute', level=-21, pan=.1, send={'plate': -10}, bands=[('hp', 230), ('hs', 5000, 3)], hum=.007)
    fl.line(inst.lead, tr_mel(half, 0, V1), .75, kind='flute')
    fl.line(inst.lead, tr_mel(half, 12 + G - 0, L2)[:-3] + [(L2 + 28, 1.5, 86), (L2 + 29.5, .5, 90), (L2 + 30, 2, 91)], .7, kind='flute')
    fh = s.track('flugel', level=-20.5, pan=-.08, send={'plate': -10, 'hall': -16}, bands=[('hp', 180)], hum=.009)
    fh.line(inst.lead, tr_mel(half, 0, V2), .68, kind='flugel', scoop=.3, vib=(5, 13, .35))
    st = s.track('strings', level=-23, send={'hall': -9}, bands=[('hp', 170), ('pk', 2500, 2, .8)])
    for b, d, m in tr_mel(BR, 0, B1):
        st.note(inst.strings, b, d + .1, m, .75, att=.12, bright=.55); st.note(inst.strings, b, d + .1, m - 12, .55, att=.14, bright=.45)
    for t0, o in ((L1, 0), (L2, 12)):
        for b, d, m in tr_mel(half if o == 0 else heal(half), G, t0):
            st.note(inst.strings, b, d + .1, m + o, .75, att=.10, bright=.6); st.note(inst.strings, b, d + .1, m, .6, att=.12, bright=.55)
    # the lift doors: strings climb, a roll, and the floor is a tone higher
    for b, d, m in ((0, 2, 74), (2, 2, 77), (4, 2, 79), (6, 2, 77), (8, 1.5, 77), (9.5, .5, 81), (10, 2, 82), (12, 1, 81), (13, 1, 83), (14, 2, 84)):
        st.note(inst.strings, X + b, d + .1, m, .55 + .02 * b, att=.12, bright=.55); st.note(inst.strings, X + b, d + .1, m - 12, .5 + .02 * b, att=.14, bright=.5)
    pd = s.track('pad', level=-30, send={'hall': -8}, bands=[('hp', 230)])
    for b, d, _, v in voice_chords(body, 59, 77, n=3):
        if b >= B1:
            for m in v:
                pd.note(inst.strings, b, d + .1, m, .5, att=.35, bright=.35, voices=5)
    cr = s.track('choir', level=-24, send={'hall': -7}, bands=[('hp', 180), ('pk', 450, -1.5, .8)])
    for b, d, _, v in voice_chords(body, 60, 77, n=3):
        if V2 <= b < V2 + 32 or b >= L1:
            for m in v:
                cr.note(inst.choir, b, d + .1, m, .6, vow='u' if b < L1 else 'a', att=.3, voices=6)
    for b, d, m in tr_mel(heal(half), G, L2):
        cr.note(inst.choir, b, d + .05, m, .8, vow='a', att=.12, rel=.3, voices=8)
    br = s.track('brass', level=-23, send={'hall': -10, 'room': -14}, bands=[('hp', 100), ('pk', 2200, 1.5, .8)])
    for b, d, m in tr_mel(half, G, L1) + tr_mel(heal(half), G, L2):
        br.note(inst.brass, b, d * .95, m, .72, kind='trumpet', players=2); br.note(inst.brass, b, d * .95, m - 12, .75, kind='horn', players=3)
    # tag: the smile, four times, each time the harmony underneath is kinder
    TG = [(208 + 8 * k + b, d, m + G) for k in range(3) for b, d, m in SMILE]
    for b, d, m in TG:
        if b < 232:
            st.note(inst.strings, b, d + .1, m, .7 - .06 * ((b - 208) // 8), att=.12, bright=.55); br.note(inst.brass, b, d * .95, m - 12, .6 - .08 * ((b - 208) // 8), kind='horn', players=3)
    vb = s.track('vibes', level=-27, pan=.35, send={'hall': -10}, bands=[('hp', 200)])
    for c, t in ((V1, 0), (V2, 0), (L1, G)):
        for b, d, m in sum(FILL, []):
            vb.note(inst.vibes, b + c, 1.6, m + t, .55)
    gl = s.track('glock', level=-31, pan=.45, send={'hall': -9}, bands=[('hp', 500)])
    for c, t in ((V1, 0), (V2, 0), (L1, G), (L2, G)):
        for b, d, m in TAG:
            gl.note(inst.glock, b + c, 1, m + t, .6)
    [gl.note(inst.glock, b + L2, 1, m + 12 + G, .5) for b, d, m in A6]
    drums(s, V1, B1, .4, crash=False); drums(s, B1, X, 1); drums(s, X, L1, 1, congas=True)
    sn = s.track('snare', level=-27, send={'room': -8, 'plate': -12}); k2 = s.track('kick2', level=-25); hh = s.track('hh2', level=-33, pan=-.3)
    for b in np.arange(L1, 232, 4):
        for o in (1, 3):
            sn.hit(inst.snare(.9, r, 185, .12), b + o)
        for o, v in ((0, 1), (1.5, .6), (2, .9), (3.5, .5)):
            k2.hit(inst.kick(1, r, 50, .9, .15, .3), b + o, v)
        for q in range(8):
            hh.hit(inst.hat((.9, .5)[q % 2], r, q == 7), b + q / 2)
    cy = s.track('crash2', level=-31, send={'plate': -10})
    for k in range(24):
        sn.hit(inst.snare(.8, r, 185, .07), X + 12 + k / 6, .15 + .035 * k)
    for b in (L1, L2, 208, 232):
        cy.hit(inst.crash(1, r, 1.3), b, .8)
    tb = s.track('tamb', level=-36, pan=.4, send={'room': -8})
    for b in np.arange(L1 + 1, 232, 2):
        tb.hit(inst.tamb(.9, r), b)
    for m in (31, 43, 50, 59, 62, 64, 69, 74):
        pn.note(pf, 232, 10, m, .5)
    for m in (55, 62, 71, 74, 81):
        st.note(inst.strings, 232, 7, m, .5, att=.4, rel=1.6, bright=.4)
    # and the music box remembers how it began: four notes, and the fourth takes its time
    mb = s.track('box', level=-25, send={'hall': -8}, bands=[('hp', 300)])
    for b, m in ((237, 76), (238.6, 72), (239.2, 69), (243, 67)):
        mb.note(inst.musicbox, b, 3, m + 12 + G, .7)
    # one pair of hands
    cp = s.track('hands', level=-33, send={'hall': -6}, hum=0)
    for k, t in enumerate((0, .95, 1.95)):
        cp.put(inst.clap1(r, .9), s.t(252) + t, (.8, 1, .7)[k])
    x = s.mix(auto=[(0, -2), (V1 - 1, -1), (V1, -1.2), (B1, -.3), (V2, .3), (X, 1), (X + 15, 2), (L1, 1), (L2, 1.8), (208, 1.6), (231, .5), (233, -.5), (300, -.5)])['main']
    x = dsp.tape(x, 2, .8, .5, .3, -76, 16500, seed=5)
    x = glue(x, -15.5, [('pk', 270, -1.5, .8)], tilt=-4)
    end = int((s.t(252) + 5.5) * SR)
    export('Credits', dsp.fade(x[:end], .001, 1.0), 100, 'F major -> G major', 64, loop=False, use='Credits', note='one-shot; piano, band, bridge, flugelhorn, modulation, two tutti choruses, tag, music box with the four notes, one person clapping')


CUES = {'EndingWarm': warm, 'EndingCold': cold, 'Credits': credits}
