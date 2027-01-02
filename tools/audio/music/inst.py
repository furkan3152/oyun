"""Instruments. note functions: f(midi, seconds, velocity 0..1, rng) -> mono or stereo array.
Phrase instruments (`lead`) take a whole legato line, because that is where realism comes from."""
import numpy as np
from scipy import signal

from dsp import (SR, TAU, body, bowed, db, env_points, eq, fade, harm, modal, mtof, noise, pan, pluck, saw, saw_ctl, sec, st, svf)

HOP = 96  # 2 ms control rate


# ------------------------------------------------------------------ keys
def piano(m, dur, vel, rng, felt=1.0, pedal_rel=0.16, bright=1.0):
    """Modal grand. felt=1: practice-pedal felt piano (soft hammers, close mics, audible action)."""
    f0 = float(mtof(m))
    rel = pedal_rel
    n = sec(dur + rel * 7)
    B = np.exp(np.interp(m, [21, 36, 60, 84, 108], np.log([3e-4, 1.1e-4, 3.6e-4, 1.7e-3, 1.4e-2])))
    N = min(60, int(15000 / f0))
    k = np.arange(1, N + 1)
    fk = f0 * k * np.sqrt(1 + B * k * k) / np.sqrt(1 + B)
    v = 0.25 + 0.75 * vel
    fc = (330 + 1500 * v ** 2.2 + 0.75 * f0) if felt else (900 + 5200 * v ** 1.8 + f0)
    fc *= bright
    a = np.abs(np.sin(np.pi * k * 0.121)) / k ** (0.55 if felt else 0.45) * np.exp(-(fk / fc) ** (0.9 if felt else 0.75))
    a[0] *= 1.25 if m > 45 else 0.8
    a /= np.sqrt((a ** 2).sum())
    t0 = np.interp(m, [21, 40, 60, 80, 100], [9.0, 6.5, 3.6, 1.7, 0.6]) * (0.9 if felt else 1.1)
    tk = t0 / (1 + (fk / 1500) ** 1.15)
    n_str = 1 if m < 34 else (2 if m < 46 else 3)
    out = np.zeros((n, 2))
    pos = np.clip((m - 60) / 40, -0.75, 0.75)
    for s in range(n_str):
        det = rng.normal(0, 0.45) if n_str > 1 else 0
        fs = fk * 2 ** (det / 1200)
        g = 1 / n_str
        ph = rng.normal(0, 0.35, N) + (s * 0.5)
        y = modal(fs, a * g * 0.72, tk * 0.32, ph, n) + modal(fs * (1 + 0.00012), a * g * 0.30, tk * 1.5, ph + 0.4, n)
        out += pan(y, pos * 0.55 + (s - 1) * 0.28)
    at = 0.0065 - 0.0035 * vel if felt else 0.0016
    w = sec(at)
    out[:w] *= (0.5 - 0.5 * np.cos(np.pi * np.arange(w) / w))[:, None]
    # hammer on wood + action
    kn = sec(0.09)
    th = modal(np.array([92, 171, 263, 418, 730.0]) * (1 + 0.004 * (m - 60)), np.array([1, .8, .55, .3, .12]),
               np.array([.030, .022, .016, .010, .005]), rng.random(5), kn)
    th += eq(rng.standard_normal(kn) * np.exp(-np.arange(kn) / (0.006 * SR)), [('lp', 900 + 900 * vel), ('hp', 120)]) * 0.8
    out[:min(kn, n)] += pan(th, pos * 0.4)[:n] * (0.045 if felt else 0.02) * (0.5 + 0.5 * vel)
    r0 = sec(dur)
    e = np.ones(n)
    e[r0:] = np.exp(-np.arange(n - r0) / (rel * SR))
    out *= e[:, None]
    if felt and r0 + 2000 < n:
        k2 = sec(0.03)
        c = eq(rng.standard_normal(k2) * np.exp(-np.arange(k2) / 260), [('bp', 1400, 0, 0.8)]) * 0.010
        out[r0:r0 + k2] += c[:, None][:n - r0]
    return fade(out, 0, 0.02) * (0.16 + 0.84 * vel ** 1.4)


def epiano(m, dur, vel, rng, tine=1.0):
    """Two FM pairs in the manner of the DX electric piano that lived in every mall."""
    f = float(mtof(m))
    n = sec(dur + 0.35)
    t = np.arange(n) / SR
    td = np.interp(m, [36, 60, 84], [3.2, 2.0, 0.9])
    out = np.zeros((n, 2))
    r = min(14, max(1, int(15000 / f) - 1))
    for i, c in enumerate((-0.8, 1.4)):
        fc = f * 2 ** (c / 1200)
        p = TAU * fc * t
        I1 = (0.35 + 1.25 * vel) * (0.35 + 0.65 * np.exp(-t / 0.7)) * np.interp(m, [40, 90], [1.15, 0.45])
        y = np.sin(p + I1 * np.sin(p + 0.3 * i)) * np.exp(-t / td)
        I2 = 0.55 * vel * np.exp(-t / 0.09)
        y += 0.32 * tine * vel * np.sin(p + I2 * np.sin(r * p)) * np.exp(-t / (td * 0.5))
        y += 0.05 * tine * vel ** 2 * np.sin(r * p) * np.exp(-t / 0.05)
        out += pan(y, -0.4 if i == 0 else 0.4) * (1 if i == 0 else .7)
    trem = 0.10 * np.sin(TAU * 4.6 * t + rng.random() * TAU)
    out *= np.stack([1 + trem, 1 - trem], 1)
    e = np.ones(n)
    k = sec(dur)
    e[k:] = np.exp(-np.arange(n - k) / (0.07 * SR))
    return fade(out * e[:, None], 0.0015, 0.02) * vel ** 1.1 * 0.5


def vibes(m, dur, vel, rng, motor=4.7, depth=0.32, hard=0.5):
    f = float(mtof(m))
    n = sec(min(dur + 0.5, 7))
    tb = np.interp(m, [53, 70, 89], [4.0, 2.6, 1.3])
    fr = f * np.array([1, 3.984, 9.92, 17.2])
    a = np.array([1, 0.20 * (0.4 + vel), 0.10 * hard * (0.3 + vel), 0.03 * hard * vel])
    y = modal(fr, a, np.array([tb, tb * 0.28, tb * 0.08, 0.03]), rng.random(4) * 0.4, n)
    k = sec(0.02)
    y[:k] += eq(rng.standard_normal(k) * np.exp(-np.arange(k) / 150), [('bp', 1800, 0, 0.7)]) * 0.07 * vel
    t = np.arange(n) / SR
    ph = rng.random() * TAU
    tr = np.stack([1 + depth * np.sin(TAU * motor * t + ph), 1 + depth * np.sin(TAU * motor * t + ph + 1.1)], 1)
    e = np.ones(n)
    kd = sec(dur)
    if kd < n:
        e[kd:] = np.exp(-np.arange(n - kd) / (0.11 * SR))
    return fade(y[:, None] * tr * e[:, None], 0.001, 0.02) * vel ** 1.1


def glock(m, dur, vel, rng):
    f = float(mtof(m))
    n = sec(2.2)
    y = modal(f * np.array([1, 2.71, 5.15, 8.43]), np.array([1, .34 * (.5 + vel), .16 * vel, .05]),
              np.array([.75, .22, .09, .04]), rng.random(4) * .3, n)
    return fade(y, 0.0008, 0.05) * vel


def celesta(m, dur, vel, rng):
    f = float(mtof(m))
    n = sec(2.4)
    y = modal(f * np.array([1, 2.0, 4.02, 6.9]), np.array([1, .12, .22 * (.4 + vel), .05 * vel]),
              np.array([.9, .5, .16, .05]), rng.random(4) * .3, n)
    k = sec(.02)
    y[:k] += eq(rng.standard_normal(k) * np.exp(-np.arange(k) / 120), [('bp', 1100, 0, .8)]) * .05
    return fade(y, 0.0012, 0.05) * vel


def musicbox(m, dur, vel, rng):
    """Comb tine: bright inharmonic pluck, short overtone clang, wooden case."""
    f = float(mtof(m)) * 2 ** (rng.normal(0, 3) / 1200)
    n = sec(3.0)
    y = modal(f * np.array([1, 2.003, 3.01, 6.27, 9.7]), np.array([1, .22, .10, .22, .07]) * np.array([1, 1, 1, .4 + vel, vel]),
              np.array([1.1, .55, .3, .07, .03]) * np.interp(m, [60, 96], [1.2, .55]), rng.random(5), n)
    y[:int(SR / f)] *= 0.8
    k = sec(.03)
    y[:k] += modal(np.array([410, 1130, 2350, 5200.]), np.array([.10, .08, .06, .05]), np.array([.008, .005, .003, .001]), rng.random(4), k)
    return fade(y, 0.0006, 0.05) * vel


def harmonium(m, dur, vel, rng, stops=(1.0, 0.45, 0.35)):
    """Free reeds at 8', 4', 16' with slightly disagreeing ranks and breathing bellows."""
    n = sec(dur + 0.35)
    out = np.zeros((n, 2))
    F = n // HOP + 2
    tc = np.arange(F) * HOP / SR
    for i, (o, g) in enumerate(zip((0, 12, -12), stops)):
        if not g:
            continue
        for d in (-1, 1):
            f = float(mtof(m + o)) * 2 ** ((d * rng.uniform(1.0, 2.6) + rng.normal(0, .8)) / 1200)
            H = min(36, int(11000 / f))
            k = np.arange(1, H + 1)
            a = 1 / k ** 0.75 * (0.65 + 0.35 * np.cos(np.pi * k * 0.36)) * np.exp(-(k * f / 3000) ** 1.0)
            a *= 1 + 0.8 * np.exp(-((k * f - 700) / 260) ** 2) + 0.5 * np.exp(-((k * f - 1500) / 400) ** 2)
            a /= np.sqrt((a ** 2).sum())
            sp = 1 - np.exp(-tc / (0.045 + 0.02 * np.arange(H)[:, None] / H + .02 * (m < 55)))
            bel = 1 + 0.05 * np.sin(TAU * 0.31 * tc + rng.random() * 6) + 0.03 * np.sin(TAU * 0.77 * tc + rng.random() * 6)
            out += pan(harm(np.full(F, f), (a[:, None] * sp * bel).T, HOP, n, rng), d * 0.45) * g
    air = eq(rng.standard_normal(n), [('bp', 2600, 0, 0.6)]) * 0.006
    e = np.ones(n)
    kd = sec(dur)
    e[kd:] = np.exp(-np.arange(n - kd) / (0.06 * SR))
    return fade((out + air[:, None]) * e[:, None], 0.02, 0.03) * vel


# ------------------------------------------------------------------ plucked
def _lev(y, vel, ref=.13, low=False):
    """Even out note-to-note loudness of plucked models (first 300 ms), then apply velocity."""
    k = y[:sec(.3)]
    k = k if low else eq(k, [('hs', 1500, 3), ('hp', 80)])
    return y * ref / (np.sqrt((k ** 2).mean()) + 1e-9) * (.12 + .88 * vel ** 1.3)


GTR_BODY = [(98, 1.0, .05), (196, .8, .035), (242, .5, .03), (392, .5, .02), (560, .35, .012), (880, .3, .01), (1550, .25, .006), (2600, .2, .004)]


def nylon(m, dur, vel, rng):
    f = float(mtof(m))
    y = pluck(f, dur, np.interp(m, [40, 76], [4.5, 1.6]), 0.42 - 0.12 * vel, 1.15 - 0.55 * vel, 0.17, rng, 0.25, 0.05)
    return _lev(fade(body(y, GTR_BODY, 0.45), 0.0005, 0.02), vel)


def steel(m, dur, vel, rng):
    f = float(mtof(m))
    y = pluck(f, dur, np.interp(m, [40, 76], [6.5, 2.4]), 0.30 - 0.10 * vel, 0.85 - 0.40 * vel, 0.16, rng, 0.35, 0.05)
    return _lev(fade(body(y, GTR_BODY, 0.4), 0.0005, 0.02), vel)


def uke(m, dur, vel, rng):
    y = pluck(float(mtof(m)), dur, 1.1, 0.34, 0.5, 0.2, rng, 0.4, 0.03)
    return _lev(fade(body(y, [(270, 1, .02), (410, .8, .018), (690, .6, .01), (1300, .4, .006), (2400, .3, .004)], 0.55), 0.0005, 0.02), vel)


def pizz(m, dur, vel, rng):
    f = float(mtof(m))
    y = sum(pluck(f * 2 ** (rng.normal(0, 5) / 1200), 0.6, np.interp(m, [36, 80], [1.4, .35]), 0.5, 1.5 - .6 * vel, 0.2, rng, 0.3, .05) for _ in range(2))
    return _lev(fade(body(y, [(110, .8, .02), (275, 1, .018), (460, .7, .012), (900, .4, .006)], 0.5), 0.0008, 0.03), vel)


def bass(m, dur, vel, rng, tone=0.5):
    """Fingered electric bass."""
    f = float(mtof(m))
    y = pluck(f, dur, 5.0, 0.62 - 0.25 * tone, 2.6 - 1.4 * tone * vel, 0.24, rng, 0.10, 0.035, 0.18)
    n = len(y)
    y = y / (np.abs(y).max() + 1e-9)
    t = np.arange(n) / SR
    y = 0.75 * y + 0.45 * np.sin(TAU * f * t) * np.exp(-t / 1.4) * np.where(t < dur, 1, np.exp(-(t - dur) / .035))
    y = svf(y, 420 + (900 + 1800 * tone) * vel * np.exp(-t / 0.22) + f * 2, 0.8, 0)
    return _lev(fade(np.tanh(y * 1.3), 0.002, 0.02), vel, .2, True)


def upright(m, dur, vel, rng):
    f = float(mtof(m))
    y = pluck(f, dur, 2.0, 0.5, 3.0 - vel, 0.3, rng, 0.2, 0.05, 0.2)
    y /= np.abs(y).max() + 1e-9
    y = body(y, [(62, .9, .05), (105, 1, .05), (190, .7, .03), (420, .3, .01), (900, .15, .006)], 0.45)
    k = sec(.03)
    y[:k] += eq(rng.standard_normal(k) * np.exp(-np.arange(k) / 200), [('bp', 900, 0, .7)]) * .12 * vel
    return _lev(fade(eq(y, [('lp', 2600)]), 0.0015, 0.02), vel, .2, True)


# ------------------------------------------------------------------ bowed / blown sections
SECT = dict(vln=[(290, 3, 2), (480, 3, 1.6), (1150, 2, 1), (2700, 4, .8)], vla=[(220, 3, 2), (380, 3, 1.5), (900, 2, 1), (2200, 2, .8)],
            vc=[(105, 3, 2), (185, 3, 1.6), (400, 2.5, 1.2), (1500, 2, .8)], cb=[(62, 3, 1.5), (110, 3, 1.4), (300, 2, 1.2), (900, 2, .8)])


def strings(m, dur, vel, rng, att=0.14, rel=0.28, voices=7, bright=0.5, trem=0.0, vib=1.0, spread=0.8, gliss=0.0,
            swell=None, pont=False, sect=None):
    """Section of independently bowing players: PolyBLEP saws + body resonances + bow noise."""
    n = sec(dur + rel * 5)
    t = np.arange(n // HOP + 2) * HOP / SR
    f0 = float(mtof(m))
    out = np.zeros((n, 2))
    sect = sect or ('vln' if m >= 62 else 'vla' if m >= 53 else 'vc' if m >= 40 else 'cb')
    for v in range(voices):
        on = abs(rng.normal(0, 0.018)) if att > 0.05 else abs(rng.normal(0, 0.005))
        vr, vd = rng.uniform(4.9, 6.1), rng.uniform(7, 14) * vib
        ce = rng.normal(0, 4.5) + vd * np.sin(TAU * vr * t + rng.random() * 6) * np.clip((t - .12) / .3, 0, 1) \
            + 3 * np.sin(TAU * rng.uniform(.3, .8) * t + rng.random() * 6)
        if gliss:
            ce = ce + 100 * gliss * np.clip(t / max(dur, .01), 0, 1) ** 1.2
        e = (1 - np.exp(-np.maximum(t - on, 0) / (att * 0.45)))
        off = dur + rng.normal(0, .01)
        e *= np.where(t < off, 1, np.exp(-np.maximum(t - off, 0) / (rel * .6)))
        if trem:
            r = trem * rng.uniform(.9, 1.1)
            tr = np.abs(np.sin(np.pi * r * t + rng.random() * 3 + .5 * np.sin(TAU * .9 * t + rng.random() * 6))) ** .6
            e *= .15 + .85 * tr
        g = (spread * (2 * (v + .5) / voices - 1) + 1) * np.pi / 4
        saw_ctl(f0 * 2 ** (ce / 1200), e, HOP, n, rng.random(), out, np.cos(g) * 1.4142, np.sin(g) * 1.4142)
    out /= np.sqrt(voices)
    lp = (900 + 5200 * bright * (.35 + .65 * vel)) + f0 * 1.5
    mids = SECT[sect]
    if pont:
        b = [('hp', max(300, f0 * 1.6)), ('pk', 2900, 9, .9), ('pk', 4700, 6, 1.2), ('lp', 9500)]
    else:
        b = [('pk', f, g, q) for f, g, q in mids] + [('lp', lp, 0, .6), ('hp', f0 * .6)]
    out = eq(out, b)
    nz = eq(rng.standard_normal(n), [('bp', 3400, 0, .7), ('lp', 7500)]) * np.abs(out).mean(1) * (.32 if pont else .10)
    out += st(nz)
    if swell is not None:
        out *= env_points(n, [(a * dur, b) for a, b in swell])[:, None]
    return fade(out, .002, .03) * vel * .3


def spic(m, dur, vel, rng, sect=None, bright=.7):
    """Short off-the-string note."""
    y = strings(m, min(dur, .10), 1, rng, att=.012, rel=.06, voices=6, bright=bright, vib=0, sect=sect)
    k = min(len(y), sec(.03))
    y[:k] += st(eq(rng.standard_normal(k) * np.exp(-np.arange(k) / 300), [('bp', 2300, 0, .8)])) * .10
    return y * vel


def _blown(f, H, bright, kind):
    """Harmonic amplitudes of a blown tube for brightness array (frames,)."""
    k = np.arange(1, H + 1)[None, :]
    hf = k * np.asarray(f)[:, None]
    b = np.asarray(bright)[:, None]
    if kind == 'flute':
        a = np.array([1, .42, .20, .09, .045, .03, .02, .012, .008, .005] + [0] * 60)[:H][None, :] * np.exp(-hf / (1600 + 5200 * b))
        a = a * np.where(k > 1, .4 + 1.1 * b, 1)
    elif kind == 'whistle':
        a = np.array([1, .035, .02, .006] + [0] * 60)[:H][None, :] * np.ones_like(hf)
    elif kind == 'sax':
        a = k ** -.75 * np.exp(-hf / (900 + 3600 * b)) * (1 + 1.4 * np.exp(-((hf - 1150) / 450) ** 2) + .8 * np.exp(-((hf - 2600) / 600) ** 2))
        a = a * np.where(k == 1, .75, 1)
    else:
        fc, form = {'trumpet': (5600, 1350), 'flugel': (2300, 700), 'trombone': (3300, 600), 'horn': (1500, 420)}[kind]
        a = k ** -.25 * np.exp(-hf / (260 + fc * b ** 1.5)) * (1 + 1.3 * np.exp(-((hf - form) / (form * .45)) ** 2))
    return a / np.sqrt((a ** 2).sum(1, keepdims=True))


def lead(notes, kind, rng, porta=.045, vib=(5.2, 14, .28), breath=1.0, scoop=0.0, tail=.4, dyn=1.0):
    """Monophonic legato line. notes: [(t_on, t_off, midi, vel)], seconds from 0. Returns mono array."""
    end = max(n[1] for n in notes) + tail
    F = int(end * SR / HOP) + 2
    tc = np.arange(F) * HOP / SR
    pit, amp, brt, vamt = np.full(F, float(notes[0][2])), np.zeros(F), np.zeros(F), np.zeros(F)
    prev_off = -9
    for t0, t1, m, v in notes:
        i0, i1 = int(t0 * SR / HOP), int(t1 * SR / HOP)
        leg = t0 - prev_off < .035
        pit[i0:] = m
        s = tc[i0:i1] - t0
        at = .028 if leg else .045
        lvl = .45 + .55 * v
        base = amp[i0 - 1] if leg and i0 else 0
        e = lvl * (1 - .10 * np.clip(s / .6, 0, 1))
        dip = (.55 if leg else 0)
        r = np.clip(s / at, 0, 1)
        r = r * r * (3 - 2 * r)
        amp[i0:i1] = np.maximum(base * dip * (1 - r), 0) + e * (dip * .6 * (base > 0) * (1 - r) + r)
        dec = tc[i1:] - t1
        amp[i1:] = amp[i1 - 1] * np.exp(-dec / .045)
        brt[i0:] = v * dyn
        vamt[i0:] = np.clip((tc[i0:] - t0 - vib[2]) / .35, 0, 1)
        prev_off = t1
    # portamento and scoop
    k = np.hanning(max(3, int(porta * SR / HOP)) + 2)
    pp = np.pad(pit, len(k), mode='edge')
    pit = np.convolve(pp, k / k.sum(), 'same')[len(k):-len(k)]
    if scoop:
        po = -9
        for t0, t1, m, v in notes:
            if t0 - po > .06:
                s = np.maximum(tc - t0, 0)
                pit -= np.where(tc >= t0 - .01, scoop * np.exp(-s / .035), 0) * (tc < t1)
            po = t1
    br = np.convolve(brt * (.35 + .65 * amp / (amp.max() + 1e-9)), np.ones(9) / 9, 'same')
    vs = np.convolve(vamt, np.ones(25) / 25, 'same')
    wob = np.sin(TAU * np.cumsum(vib[0] * (1 + .05 * np.convolve(rng.standard_normal(F), np.ones(200) / 14, 'same')) * HOP / SR))
    drift = 3 * np.convolve(rng.standard_normal(F), np.hanning(120) / np.sqrt(45), 'same')
    f0 = mtof(pit) * 2 ** ((vib[1] * vs * wob + drift) / 1200)
    H = 10 if kind in ('flute', 'whistle') else 28
    A = _blown(f0, H, br * (1 + .12 * vs * wob), kind) * (amp * (1 + .10 * vs * wob * (kind in ('flute', 'sax'))))[:, None]
    n = sec(end)
    y = harm(f0, A, HOP, n)
    a = np.interp(np.arange(n), np.arange(F) * HOP, amp)
    nz = rng.standard_normal(n)
    if kind == 'flute':
        f = np.interp(np.arange(n), np.arange(F) * HOP, f0)
        y += breath * a * (.045 * svf(nz, f * 2.0, 6, 1) + .020 * eq(nz, [('bp', 4200, 0, .5)]))
        for t0, *_r in notes:  # chiff
            i = sec(t0)
            w = min(sec(.05), n - i)
            if w > 10:
                y[i:i + w] += breath * .10 * svf(nz[i:i + w], np.full(w, f[min(i + w // 2, n - 1)] * 3), 4, 1) * np.hanning(w)
    elif kind == 'whistle':
        f = np.interp(np.arange(n), np.arange(F) * HOP, f0)
        y += breath * a * .10 * svf(nz, f, 8, 1)
    else:
        y += breath * a * .010 * eq(nz, [('bp', 2500, 0, .5)])
    return fade(y, .003, .05)


def brass(m, dur, vel, rng, kind='trumpet', players=2, fall=0.0, swell=False):
    """Section stab / sustained note; each player is its own line."""
    out = None
    for p in range(players):
        F = int((dur + .3) * SR / HOP) + 2
        tc = np.arange(F) * HOP / SR
        on = abs(rng.normal(0, .006))
        s = np.maximum(tc - on, 0)
        a = np.clip(s / .028, 0, 1) ** 1.3
        if swell:
            a = a * (.35 + .65 * np.clip(s / max(dur, .1), 0, 1) ** 1.8)
        else:
            a = a * (.72 + .28 * np.exp(-s / .12))
        off = dur + rng.normal(0, .004)
        a = np.where(tc < off, a, a * np.exp(-np.maximum(tc - off, 0) / .030))
        ce = rng.normal(0, 4) - 45 * np.exp(-s / .018) + 9 * np.sin(TAU * rng.uniform(5, 5.8) * tc + rng.random() * 6) * np.clip((s - .3) / .4, 0, 1)
        if fall:
            ce = ce - 100 * fall * np.clip((s - dur * .45) / (dur * .55 + .08), 0, 1) ** 2
        f0 = mtof(m) * 2 ** (ce / 1200)
        A = _blown(f0, 26, np.clip(vel * (.35 + .75 * a), 0, 1.1), kind) * a[:, None]
        y = harm(f0, A, HOP, sec(dur + .3), rng)
        y = pan(y, (p / max(1, players - 1) - .5) * .7 if players > 1 else 0)
        out = y if out is None else out + y
    return fade(out / np.sqrt(players), .001, .03) * vel


# ------------------------------------------------------------------ voices
VOW = {  # F1..F4 (Hz), bandwidths, gains dB  (alto-ish)
    'a': ([800, 1200, 2700, 3700], [90, 100, 130, 160], [0, -5, -19, -27]),
    'o': ([450, 800, 2830, 3600], [75, 85, 120, 150], [0, -9, -22, -30]),
    'u': ([350, 640, 2500, 3500], [70, 75, 110, 150], [0, -13, -30, -38]),
    'i': ([330, 2300, 3100, 3700], [65, 110, 130, 160], [0, -16, -18, -26]),
    'e': ([480, 1950, 2700, 3600], [70, 110, 130, 160], [0, -13, -18, -26]),
    'm': ([270, 1050, 2300, 3300], [60, 160, 200, 250], [0, -28, -36, -42]),
}


def _formant(hf, vow, scale):
    F, B, G = VOW[vow] if isinstance(vow, str) else vow
    r = np.zeros_like(hf)
    for f, b, g in zip(F, B, G):
        f = f * scale
        r += db(g) / np.sqrt(1 + ((hf - f) / (b * 1.2)) ** 2)
    return r


def voice(notes, rng, scale=1.15, porta=.075, vib=(5.4, 22, .30), breath=.5, tail=.5):
    """One singer. notes: [(t_on, t_off, midi, vel, 'vowels')]; vowels glide over the note, e.g. 'mi'."""
    end = max(n[1] for n in notes) + tail
    F = int(end * SR / HOP) + 2
    tc = np.arange(F) * HOP / SR
    pit, amp, vs = np.full(F, float(notes[0][2])), np.zeros(F), np.zeros(F)
    H = 40
    tracks = {}
    order = []
    for t0, t1, m, v, vw in notes:
        i0, i1 = int(t0 * SR / HOP), int(t1 * SR / HOP)
        pit[i0:] = m
        s = tc[i0:i1] - t0
        amp[i0:i1] = (.4 + .6 * v) * np.minimum(1, .25 + s / .07) * (1 - .15 * s / max(t1 - t0, .1))
        amp[i1:] = 0
        vs[i0:] = np.clip((tc[i0:] - t0 - vib[2]) / .4, 0, 1)
        d = (t1 - t0)
        for i, c in enumerate(vw):
            order.append((t0 + (0 if i == 0 else min(.09 * i, d * i / len(vw))), c))
    amp = np.convolve(np.pad(amp, 24, mode='edge'), np.hanning(24) / np.hanning(24).sum(), 'same')[24:-24]
    k = np.hanning(int(porta * SR / HOP) + 2)
    pit = np.convolve(np.pad(pit, len(k), mode='edge'), k / k.sum(), 'same')[len(k):-len(k)]
    jit = np.convolve(rng.standard_normal(F), np.hanning(16) / 2.4, 'same')
    wob = np.sin(TAU * np.cumsum(vib[0] * (1 + .04 * np.convolve(rng.standard_normal(F), np.ones(150) / 12, 'same')) * HOP / SR))
    f0 = mtof(pit) * 2 ** ((vib[1] * vs * wob + 5 * jit) / 1200)
    hf = np.arange(1, H + 1)[None, :] * f0[:, None]
    W = {}
    for i, (t0, c) in enumerate(order):
        t1 = order[i + 1][0] if i + 1 < len(order) else 1e9
        W[c] = W.get(c, np.zeros(F)) + ((tc >= t0) & (tc < t1))
    w = np.hanning(26) / np.hanning(26).sum()
    A = np.zeros((F, H))
    for c, g in W.items():
        g = np.convolve(np.pad(g, 26, mode='edge'), w, 'same')[26:-26]
        A += g[:, None] * _formant(hf, c, scale)
    A *= np.arange(1, H + 1)[None, :] ** -.72 * (hf < 15000)
    y = harm(f0, A * (amp * (1 + .10 * vs * wob))[:, None], HOP, sec(end))
    a = np.interp(np.arange(len(y)), np.arange(F) * HOP, amp)
    nz = eq(rng.standard_normal(len(y)), [('bp', 2600 * scale, 0, .7)])
    return fade(y + breath * .012 * a * nz, .005, .05)


def choir(m, dur, vel, rng, vow='u', voices=9, att=.35, rel=.6, vow2=None):
    """Section of singers on one note, vowels can open from vow to vow2."""
    n = sec(dur + rel * 4)
    F = n // HOP + 2
    tc = np.arange(F) * HOP / SR
    H = int(min(40, 9000 / mtof(m)))
    out = np.zeros((n, 2))
    base = 1.12 if m >= 65 else 1.0 if m >= 55 else .87
    for v in range(voices):
        on = abs(rng.normal(0, .05))
        ce = rng.normal(0, 7) + rng.uniform(12, 24) * np.sin(TAU * rng.uniform(4.8, 6.0) * tc + rng.random() * 6) * np.clip((tc - .3) / .6, 0, 1) \
            + 5 * np.sin(TAU * rng.uniform(.2, .6) * tc + rng.random() * 6)
        f0 = mtof(m) * 2 ** (ce / 1200)
        hf = np.arange(1, H + 1)[None, :] * f0[:, None]
        sc = base * rng.uniform(.95, 1.06)
        A = _formant(hf, vow, sc)
        if vow2:
            x = np.clip(tc / max(dur * .7, .1), 0, 1)[:, None]
            A = A * (1 - x) + _formant(hf, vow2, sc) * x
        A *= np.arange(1, H + 1)[None, :] ** -.85
        e = (1 - np.exp(-np.maximum(tc - on, 0) / (att * .5))) * np.where(tc < dur, 1, np.exp(-np.maximum(tc - dur, 0) / (rel * .6)))
        out += pan(harm(f0, A * e[:, None], HOP, n, rng), 1.6 * (v + .5) / voices - .8)
    out += st(eq(rng.standard_normal(n), [('bp', 2400, 0, .6)]) * np.interp(np.arange(n), np.arange(F) * HOP, e) * .015)
    return fade(out / np.sqrt(voices), .01, .05) * vel


# ------------------------------------------------------------------ synth colours
def pad(m, dur, vel, rng, att=.6, rel=1.0, cut=1400, voices=5, det=9):
    n = sec(dur + rel * 3)
    t = np.arange(n) / SR
    out = np.zeros((n, 2))
    for v in range(voices):
        c = det * (2 * v / (voices - 1) - 1) + rng.normal(0, 1)
        out += pan(saw(np.full(n, float(mtof(m)) * 2 ** (c / 1200)), rng.random()), 1.4 * v / (voices - 1) - .7)
    out = eq(out / np.sqrt(voices), [('lp', cut, 0, .6), ('lp', cut * 1.6, 0, .6)])
    e = (1 - np.exp(-t / (att * .5))) * np.where(t < dur, 1, np.exp(-np.maximum(t - dur, 0) / (rel * .5)))
    return fade(out * e[:, None], .005, .05) * vel * .4


def sub(m, dur, vel, rng, att=.02, rel=.3, drive=1.0):
    n = sec(dur + rel * 4)
    t = np.arange(n) / SR
    f = float(mtof(m))
    e = (1 - np.exp(-t / att)) * np.where(t < dur, 1, np.exp(-np.maximum(t - dur, 0) / rel))
    y = np.sin(TAU * f * t) + .25 * np.sin(TAU * 2 * f * t + .5) + .10 * np.sin(TAU * 3 * f * t)
    return fade(np.tanh(y * e * (1 + drive)) / (1 + .5 * drive), .003, .03) * vel


def synbass(m, dur, vel, rng, cut=900, env=2200, res=1.6):
    n = sec(dur + .08)
    t = np.arange(n) / SR
    f = float(mtof(m))
    y = saw(np.full(n, f), 0.) * .6 + saw(np.full(n, f * 1.006), .4) * .5 + np.sin(TAU * f * t) * .5
    y = svf(np.tanh(y), cut + env * vel * np.exp(-t / .07), res, 0)
    e = np.where(t < dur, 1, np.exp(-np.maximum(t - dur, 0) / .015))
    return fade(np.tanh(1.5 * y * e), .002, .01) * vel


# ------------------------------------------------------------------ percussion
def _hit(n, rng, tau, bands):
    return eq(rng.standard_normal(n) * np.exp(-np.arange(n) / (tau * SR)), bands)


def kick(vel, rng, f=50, punch=1.0, tau=.16, click=.4):
    n = sec(.6)
    t = np.arange(n) / SR
    ph = TAU * (f * t + (f * 3.2 * punch) * .018 * (1 - np.exp(-t / .018)))
    y = np.sin(ph) * np.exp(-t / tau)
    y += click * _hit(n, rng, .004, [('bp', 2600, 0, .7)])
    return fade(np.tanh(1.4 * y), .0006, .05) * vel


def snare(vel, rng, tone=190, tau=.11, noise_g=1.0):
    n = sec(.45)
    t = np.arange(n) / SR
    y = .8 * np.sin(TAU * (tone * t + 1.2 * (1 - np.exp(-t / .01)))) * np.exp(-t / .07) + .4 * np.sin(TAU * tone * 1.78 * t) * np.exp(-t / .045)
    y += noise_g * 1.1 * _hit(n, rng, tau, [('hp', 1400), ('pk', 4500, 4, .8), ('lp', 11000)])
    return fade(np.tanh(y), .0005, .04) * vel


def rim(vel, rng):
    n = sec(.12)
    y = modal(np.array([830, 1720, 2480, 3900.]), np.array([.6, 1, .5, .25]), np.array([.018, .012, .007, .004]), rng.random(4), n)
    return fade(y + .15 * _hit(n, rng, .003, [('hp', 2000)]), .0004, .02) * vel


def hat(vel, rng, open_=False, ride=False):
    n = sec(1.8 if ride else .55 if open_ else .12)
    f = np.array([205.3, 304.4, 369.6, 522.7, 540, 800]) * (1.62 if not ride else 2.05)
    t = np.arange(n) / SR
    sq = sum(np.sign(np.sin(TAU * x * t + rng.random() * 6)) for x in f)
    tau = .55 if ride else .16 if open_ else .022 + .012 * vel
    y = eq(sq * .25 + rng.standard_normal(n) * (.35 if ride else .7), [('hp', 5200 if ride else 7000), ('hp', 6000), ('lp', 14500)]) * np.exp(-t / tau)
    if ride:
        y = y * (.25 + .75 * np.exp(-t / .05)) + modal(np.array([3180, 4470, 5630.]), np.array([.3, .25, .15]), np.array([.35, .22, .14]), rng.random(3), n) * .8
    return fade(y, .0006, .02) * vel


def shaker(vel, rng, back=False):
    n = sec(.10)
    e = np.exp(-((np.arange(n) / SR - (.030 if back else .018)) / (.016 if back else .010)) ** 2)
    return eq(rng.standard_normal(n) * e, [('hp', 5000), ('pk', 7600, 6, 1), ('lp', 13500)]) * vel


def brush(vel, rng, sweep=False):
    n = sec(.4 if sweep else .16)
    t = np.arange(n) / SR
    e = np.hanning(n) if sweep else np.exp(-t / .04)
    return fade(eq(rng.standard_normal(n) * e, [('bp', 3600, 0, .5), ('hp', 900)]), .002, .02) * vel


def crash(vel, rng, tau=1.1):
    n = sec(tau * 4)
    t = np.arange(n) / SR
    fr = rng.uniform(380, 9000, 70)
    y = modal(fr, rng.uniform(.3, 1, 70) / 8, tau * rng.uniform(.25, .9, 70) * (900 / fr) ** .25, rng.random(70) * 6, n)
    y += eq(rng.standard_normal(n), [('hp', 3500), ('lp', 13000)]) * (.55 * np.exp(-t / (tau * .5)) + .4 * np.exp(-t / .04))
    return fade(y, .002, .2) * vel


def conga(vel, rng, f=210, slap=False):
    n = sec(.4)
    t = np.arange(n) / SR
    y = np.sin(TAU * (f * t + .5 * (1 - np.exp(-t / .015)))) * np.exp(-t / (.05 if slap else .11)) + .3 * np.sin(TAU * f * 1.51 * t) * np.exp(-t / .05)
    y += (.9 if slap else .25) * _hit(n, rng, .008, [('bp', 1900 if slap else 900, 0, .8)])
    return fade(y, .0007, .03) * vel


def tom(vel, rng, f=70, tau=.35):
    n = sec(tau * 6)
    t = np.arange(n) / SR
    y = np.sin(TAU * (f * t + f * .02 * (1 - np.exp(-t / .03)))) * np.exp(-t / tau) + .5 * np.sin(TAU * f * 1.59 * t) * np.exp(-t / (tau * .45)) \
        + .25 * np.sin(TAU * f * 2.14 * t) * np.exp(-t / (tau * .3))
    y += .5 * _hit(n, rng, .012, [('lp', 1500), ('hp', 100)])
    return fade(np.tanh(1.3 * y), .001, .1) * vel


def tamb(vel, rng):
    n = sec(.22)
    fr = rng.uniform(5200, 12000, 18)
    y = modal(fr, np.full(18, .12), np.full(18, .035), rng.random(18) * 6, n) + .5 * _hit(n, rng, .02, [('hp', 6500)])
    return fade(y, .001, .03) * vel


def porcelain(vel, rng, f=None, crack=.5, tau=1.0):
    """Mannequin body: fired clay. Inharmonic shell modes, very short, hollow knock underneath."""
    f = f or rng.uniform(900, 1700)
    n = sec(.45)
    r = np.array([1, 1.58, 2.24, 2.92, 3.71, 4.65, 5.9]) * rng.uniform(.985, 1.015, 7)
    y = modal(f * r, np.array([1, .8, .7, .5, .4, .3, .2]) * rng.uniform(.6, 1.2, 7), tau * np.array([.060, .042, .030, .022, .015, .010, .007]), rng.random(7) * 6, n)
    y += modal(np.array([f * .24, f * .37]), np.array([.7, .5]), np.array([.03, .02]), np.zeros(2), n)
    y += crack * _hit(n, rng, .0035, [('hp', 2500)])
    return fade(y, .0004, .05) * vel


def clap1(rng, near=1.0):
    """One pair of human hands."""
    n = sec(.09)
    t = np.arange(n) / SR
    fc = rng.uniform(750, 2100)
    y = eq(rng.standard_normal(n), [('bp', fc, 0, rng.uniform(1.0, 2.2))]) * np.exp(-t / rng.uniform(.004, .011)) * 2.2
    y += eq(rng.standard_normal(n), [('hp', 2500), ('lp', 9500 * near + 1500)]) * np.exp(-t / .0028) * .8 * near
    y += .35 * eq(rng.standard_normal(n), [('bp', fc * 2.3, 0, 1)]) * np.exp(-t / .02)
    return fade(y, .0009, .02)


def applause(n, rng, people=60, density=1.0, room=.5, loop=True, swell=None, bank=160):
    """Crowd of individual clappers, each with a tempo, hands and a place in the room. Circular."""
    out = np.zeros((n, 2))
    B = [(clap1(rng, 1.0), clap1(rng, .3)) for _ in range(bank)]
    T = n / SR
    for p in range(people):
        near = rng.random() ** 2
        g = .25 + .75 * near
        pa = rng.uniform(-1, 1)
        a = (pa + 1) * np.pi / 4
        rate = rng.uniform(3.0, 5.2)
        mine = rng.integers(0, bank, 5)
        t = rng.random() / rate
        while t < T:
            sw = 1 if swell is None else np.interp(t / T, *zip(*swell))
            if rng.random() < density * sw:
                y = B[mine[rng.integers(0, 5)]][0 if near > .45 else 1] * g * rng.lognormal(0, .25) * (.5 + .5 * sw)
                i = int(t * SR)
                idx = np.arange(i, i + len(y))
                if loop:
                    idx %= n
                else:
                    idx = idx[idx < n]
                out[idx, 0] += y[:len(idx)] * np.cos(a)
                out[idx, 1] += y[:len(idx)] * np.sin(a)
            t += 1 / rate * rng.normal(1, .09)
    return out / np.sqrt(people)


def riser(dur, rng, f0=200, f1=6000):
    n = sec(dur)
    t = np.arange(n) / n
    y = np.stack([svf(rng.standard_normal(n), f0 * (f1 / f0) ** t, 2.5, 1) for _ in range(2)], 1)
    return fade(y * (t ** 2.2)[:, None], .01, .008)


def boom(vel, rng, f=36, tau=1.3):
    n = sec(tau * 5)
    t = np.arange(n) / SR
    y = np.sin(TAU * (f * t + f * .10 * (1 - np.exp(-t / .06)))) * np.exp(-t / tau)
    y += .35 * np.sin(TAU * f * 2.03 * t) * np.exp(-t / (tau * .4)) + .5 * _hit(n, rng, .05, [('lp', 320), ('hp', 40)])
    return fade(np.tanh(1.6 * y), .006, .3) * vel


def _round_robin(fn, takes=7):
    """Drums are sampled once per dynamic with several takes, then played back like a drum machine with good manners."""
    memo = {}

    def play(vel, rng, *a, **k):
        v = max(.1, round(vel, 1))
        if fn.__name__ == 'porcelain' and not (a or 'f' in k):
            return fn(vel, rng, *a, **k)
        L = memo.setdefault((v, a, tuple(sorted(k.items()))), [])
        if len(L) < takes:
            L.append(fn(v, rng, *a, **k))
            return L[-1] * (vel / v)
        return L[rng.integers(0, takes)] * (vel / v)
    play.__name__ = fn.__name__
    return play


for _n in ('kick', 'snare', 'rim', 'hat', 'shaker', 'brush', 'conga', 'tom', 'tamb', 'porcelain'):
    globals()[_n] = _round_robin(globals()[_n])
