"""Shared sound-making materials built on dsp.py (motors, bells, clicks, speakers, claps, porcelain...)."""
from kit import *

def phase(f): return TAU * np.cumsum(f) / SR
def tone(sec, f, a=None, r=None, ph=0.0):
    f = np.broadcast_to(np.asarray(f, float), n_(sec)); return np.sin(phase(f) + ph) * (1 if a is None else a)
def fm(sec, f, ratio=1.0, idx=1.0, tau=.3, itau=None, a=.001):
    t = t_(sec); itau = itau or tau * .5; m = np.sin(TAU * f * ratio * t) * idx * np.exp(-t / itau)
    return fades(np.sin(TAU * f * t + m) * np.exp(-t / tau) * np.minimum(1, t / a), .0001, min(.05, sec * .3))
def pluck(sec, f, r, bright=.5, tau=.5):
    """marimba / kalimba like bar"""
    F, D, A = bar_modes(f, 4, tau, r); x = strike(sec, r, .25 + .4 * bright, .1); y = modal(x, [f, f * 3.93, f * 9.4, f * 2.0], [tau, tau * .28, tau * .1, tau * .5], [1, .35 * bright * 2, .16 * bright, .05]); return fades(norm(y), .0001, min(.1, sec * .4))
def bellt(sec, f, r, tau=2.0, bright=1.0):
    """struck chime tube / hand bell"""
    R = np.array([.5, 1, 1.183, 1.506, 2.0, 2.514, 2.662, 3.011, 4.166, 5.433, 6.795, 8.215]); A = np.array([.35, 1, .3, .4, .7, .25, .3, .3, .22, .15, .1, .07])

    F = np.repeat(f * R, 2) * (1 + np.tile([0, .0012], len(R))); D = tau * np.repeat(R, 2) ** -.8; return fades(norm(modal(strike(sec, r, .6, .1), F, D, np.repeat(A * R ** (.3 * (bright - 1)), 2))), .0001, min(.4, sec * .4))
def tick(r, f=2500, tau=.003, body=350, sec=.06):
    x = strike(sec, r, .9, .6); y = modal(x, [f, f * 1.62, f * 2.7, body, body * 2.3], [tau, tau * .7, tau * .5, tau * 3, tau * 2], [1, .7, .5, .5, .35]); return norm(y)
def click2(r, f=2200, gap=.018, body=300, tau=.0035):
    """switch: press + release micro-events"""
    y = np.zeros(n_(.14)); add(y, tick(r, f * r.uniform(.93, 1.07), tau, body), .004, .55); add(y, tick(r, f * .8, tau * 1.3, body * .8), .004 + gap, 1.0); return y

def speaker(x, kind="phone"):
    if kind == "phone":  x = hp(x, 420, 3); x = peq(x, 1150, 5, 1.6); x = peq(x, 2900, 6, 1.4); x = lp(x, 9500, 3); return sat(norm(x) * .9, 1.6)
    if kind == "cam":    x = hp(x, 700, 2); x = peq(x, 3100, 8, 2.2); return lp(x, 8000, 3)
    if kind == "pa":     x = hp(x, 280, 3); x = peq(x, 900, 4, 1); x = peq(x, 2400, 5, 1.2); x = lp(x, 5200, 4); return sat(norm(x), 2.2)
    if kind == "tv":     x = hp(x, 160, 2); x = peq(x, 420, 4, 1.2); x = peq(x, 2100, 3, 1); return lp(x, 7800, 3)
    if kind == "toy":    x = hp(x, 600, 3); x = peq(x, 1700, 8, 2); x = lp(x, 5500, 3); return sat(norm(x), 3)
    if kind == "arcade": x = hp(x, 140, 2); x = peq(x, 260, 5, 1); x = peq(x, 1800, 3, 1); return lp(x, 9000, 2)

def motor(f, r, teeth=11, harm=9, noise=.35, wob=.02, bright=.8, res=None):
    """small geared motor. f = gear mesh frequency track (Hz per sample)"""
    n = len(f); s = n / SR; p = phase(f); rot = p / teeth; jit = wob * np.sin(rot + r.uniform(0, 6)) + wob * .6 * np.sin(2 * rot) + wob * (smooth_rand(s, r, 24) - .5) * 2
    y = np.zeros(n); fmx = f.max()
    for k in range(1, harm + 1):
        if fmx * k > 18000: break
        y += np.sin(k * p + k * jit * 3 + r.uniform(0, 6)) * k ** (-2 + bright) * r.uniform(.5, 1) * (1 + .3 * np.sin(rot * r.integers(1, 3) + r.uniform(0, 6)))
    brush = r.standard_normal(n) * (.35 + .65 * np.maximum(0, np.sin(rot * 3)) ** 6)
    y = norm(y) + noise * norm(svf(brush, np.clip(f * 5, 300, 9000), 1.2, "bp"))
    y *= np.clip(f / (fmx + 1e-9), 0, 1) ** .7
    for q in (res or [(740, 5, 3), (2100, 4, 3), (4300, 5, 2)]): y = peq(y, *q)
    return norm(y)
def trapz(sec, up, down, lo, hi, r=None, wig=.0):
    t = t_(sec); e = np.minimum(1, np.minimum(t / up, np.maximum(0, sec - t) / down)); e = e * e * (3 - 2 * e); f = lo + (hi - lo) * e
    return f * (1 + (wig * (smooth_rand(sec, r, 7) - .5) * 2 if r is not None else 0))

_cl = []
def clap(r, person=None, near=1.0):
    """one hand clap: cupped-hands Helmholtz resonance + flat-palm slap + skin noise (Repp clap modes)"""
    P = person or dict(f=r.uniform(650, 1900), q=r.uniform(1.0, 2.6), tau=r.uniform(.006, .014), flat=r.uniform(.2, 1))
    sec = .09; t = t_(sec); nz = r.standard_normal(len(t)); e = np.minimum(1, t / .0004) * np.exp(-t / P["tau"])
    f = P["f"] * r.uniform(.94, 1.06); x = nz * e; a = svf(x, f, P["q"] * .6, "bp") * 1.6 + svf(x, f * 2.35, 1.2, "bp") * .55 * P["flat"] + hp(x, 3200) * .28 * P["flat"] * near
    d = n_(r.uniform(.0015, .005)); b = np.zeros_like(a); b[d:] = a[:-d] * .5
    if not _cl: _cl.extend(fit(pitch(A("misc58", f"Hand_Clap_0{q}"), k), n_(sec)) for q in (1, 2) for k in (-7, -4, -2, 0, 2, 4.5))      # real palms
    c = _cl[int(r.integers(len(_cl)))]; c = peq(c, f, 7, 1); return (.32 * norm(a + b) + norm(c)) * r.uniform(.5, .75)
def person(r): return dict(f=float(np.exp(r.normal(np.log(1080), .33))), q=r.uniform(.9, 2.4), tau=r.uniform(.006, .015), flat=r.uniform(.15, 1), rate=r.normal(3.9, .55), jit=r.uniform(.015, .05), pan=r.uniform(-1, 1), g=r.uniform(.25, 1), off=r.random())
def cluster(sec, r, N, env=None, sync=None, rate=None, spread=.95, loopable=False):
    """N clappers. env(i)->(start,end) presence; sync(t) 0..1 pulls everyone to a common beat whose rate is rate(t)"""
    out = np.zeros((n_(sec), 2)); 
    for i in range(N):
        P = person(r); st, en = env(i) if env else (0, sec); t = st + r.random() * .3
        g = P["g"]; bank = [pan(clap(r, P, g), P["pan"] * spread) for _ in range(6)]
        while t < en:
            y = 0 if sync is None else sync(t); R = P["rate"] if rate is None else (1 - y) * P["rate"] + y * rate(t)
            if y > .02:
                B = beat_time(rate, t); tt = t + (B - t) * y * .97
            else: tt = t
            add(out, bank[r.integers(6)], tt + r.normal(0, P["jit"] * (1 - .8 * y)), g * r.uniform(.7, 1.1)); t += 1 / max(R, .3) * (1 + r.normal(0, .04 * (1 - y)))
    return out
_b = {}
def beat_time(rate, t):
    k = id(rate)
    if k not in _b:
        b = [0.0]
        while b[-1] < 60: b.append(b[-1] + 1 / max(.25, rate(b[-1])))
        _b[k] = np.array(b)
    b = _b[k]; return b[np.argmin(np.abs(b - t))]

_ck = []
def chinks():
    """single real ceramic contacts (CC0: fork on plate, clanging glass, kitchen), brightest / most isolated ones first"""
    if not _ck:
        o = []
        for k, p in (("house", "forkonplate01"), ("house", "clangingglass02"), ("more202", "Kitchen_08"), ("more202", "Kitchen_09"), ("more202", "Kitchen_12")):
            for h in hits(hp(S(k, p), 250), -20, .09, .003, .10):
                if len(h) < n_(.05): continue
                h = fit(h, n_(.32)); e = follow(h, 3); a = int(np.argmax(e)); early = (h[a:a + n_(.02)] ** 2).sum() / ((h ** 2).sum() + 1e-12)
                if a < n_(.012): o.append((early, norm(fades(h, .0008, .05))))
        o.sort(key=lambda q: -q[0]); _ck.extend(h for _, h in o[:60])
    return _ck
def porc_hit(r, size=1.0, hard=.75, damp=1.0, sec=.35, hollow=.5):
    """one porcelain contact: a real ceramic chink pitched to the size of the part, plus very short synthetic shell modes and the hollow body"""
    b = chinks(); c = pitch(b[int(r.integers(len(b)))], -3.0 - 9 * np.log2(max(.3, size) / .62) + r.uniform(-1.2, 1.2)); c = fit(c, n_(sec)) * np.exp(-t_(sec) * damp / .075); c = lp(c, 3500 + 11000 * hard, 1)
    f, d, a = porcelain(r, size, damp); x = strike(sec, r, hard, .5); y = modal(x, f, d * .38, a)
    h = modal(strike(sec, r, .35, .4), np.array([310, 545, 820, 1240]) / size, np.array([.011, .008, .006, .004]) / damp, [1, .6, .5, .4]); return norm(norm(c) + .45 * norm(y) + hollow * .8 * norm(h))
def porc_scrape(r, sec, vel, size=1.0, grit=1.0, press=None, damp=1.6):
    """glazed ceramic dragged over stone: stick-slip chatter + grain noise driving the shell modes"""
    n = n_(sec); v = np.broadcast_to(np.asarray(vel, float), n) ; f, d, a = porcelain(r, size, damp, 22)
    nz = r.standard_normal(n); dens = np.clip(v, 0, None) * 900 + 1; imp = (r.random(n) < dens / SR) * r.exponential(1, n) * r.choice([-1, 1], n)
    g = svf(nz, 900 + 5200 * np.clip(v, 0, 1.2), .7, "bp") * .5 * grit + 2.2 * lp(imp, 7000, 1) ; am = .55 + .45 * smooth_rand(sec, r, 38); g = g * v ** 1.1 * am
    st = friction(sec, r, np.maximum(v, 0) * .55, (.9 if press is None else press), 235 / size * (1 + .25 * smooth_rand(sec, r, 5)), 9, .45); st = st / (np.std(st) + 1e-9) * np.std(g) * .8 * np.minimum(1, v * 3)
    y = modal(g + st, f, d, a); return norm(norm(y) + .55 * norm(hp(g, 1500)) )
def fur(r, sec, env, bright=1.0, pile=1.0):
    """plush brushing: dense soft fibre grains, 400-6k, no transient edge"""
    n = n_(sec); nz = r.standard_normal(n) * (.6 + .4 * smooth_rand(sec, r, 30)); fc = 500 + 2600 * bright * np.clip(env, 0, 1)
    y = svf(nz, fc, .6, "bp") + .35 * svf(nz, fc * 2.3, .7, "bp"); im = (r.random(n) < 700 * pile / SR) * r.normal(0, 1, n); y += 1.2 * bp(im, 700, 5200, 1); return y * env
def thump(r, f=70, tau=.06, sec=.3, drop=.5, noise=.2):
    """floor / body weight: four short inharmonic modes under noise. No gliding sine, that would read as a kick drum"""
    t = t_(sec); z = r.standard_normal(len(t)); j = 1 + .12 * smooth_rand(sec, r, 60, -1, 1)
    y = sum(np.sin(phase(f * q * j * (1 + .5 * drop * np.exp(-t / .006))) + r.uniform(0, 6)) * np.exp(-t / (tau * .42 * w)) * w for q, w in ((1, 1), (1.47, .8), (2.09, .6), (2.9, .4)))
    b = norm(svf(z, f * 1.9, .7, "bp") * np.exp(-t / (tau * .6))); c = norm(svf(z, f * 5.5, .6, "bp") * np.exp(-t / (tau * .3))); d = norm(bp(z, 900, 5000, 1) * np.exp(-t / .006))
    return norm((.45 * norm(y) + (.9 + noise) * b + (.55 + noise) * c + .16 * d) * np.minimum(1, t / .0015)) * np.minimum(1, (sec - t) / (sec * .3))
def dust(r, sec, rate, f=(1800, 7000), tau=.002, env=None):
    """tiny debris ticks"""
    return cloud(sec, r, lambda q: svf(q.standard_normal(n_(tau * 6)), q.uniform(*f), 3, "bp") * np.exp(-t_(tau * 6) / tau), rate, (.05, 1), env)
def babble(sec, r, f0, vowels="aoeiu@", rate=4.2, whisper=False, scale=1.0, pause=.22, loopable=False):
    """unintelligible talker: random syllables, phrase prosody, consonant noises"""
    n = n_(sec); t = 0; pts = []; amp = np.zeros(n); f = np.broadcast_to(np.asarray(f0, float), n).copy(); cons = np.zeros(n); ph = 0; w = np.hanning; F0 = f.copy(); f0 = float(F0.mean())
    while t < sec:
        if r.random() < pause * .5: t += r.uniform(.25, .9); ph = 0; continue
        d = r.uniform(.6, 1.5) / rate; k = int(t * SR); e = min(n, k + n_(d)); 
        if e - k < 50: break
        amp[k:e] = np.maximum(amp[k:e], w(e - k + 2)[1:-1] ** .6 * r.uniform(.5, 1)); decl = 1.12 - .05 * ph + r.normal(0, .06); f[k:e] = F0[k:e] * decl * (1 + .08 * np.sin(np.linspace(0, np.pi, e - k))); pts.append((t + d / 2, r.choice(list(vowels)))); ph += 1
        if r.random() < .55:
            c = n_(r.uniform(.03, .09)); z = r.standard_normal(c) * w(c); fc = r.choice([1800, 3200, 5200, 6800]); z = svf(z, fc, 1.5, "bp"); add(cons, z, t - .02, r.uniform(.15, .5) * (1.6 if whisper else 1))
        t += d
    f = np.maximum(30, lp(f - F0, 12, 1) + F0); F = vowel_path(pts or [(0, "@")], sec)
    src = r.standard_normal(n) * .5 if whisper else glottis(f, r, .015, .08) + .015 * r.standard_normal(n)
    return norm(formants(src * amp, F, scale=scale)) + cons * .6

# ================================================================ "Smile at Merryfield": the one melody (score: tools/audio/music/theme.py). beat, length, MIDI
SMILE = [(0, 1.5, 76), (1.5, .5, 72), (2, 1, 69), (3, 1, 67), (4, 1.5, 69), (5.5, .5, 72), (6, 2, 74)]
SMILE12 = SMILE + [(8, 1.5, 77), (9.5, .5, 74), (10, 1.5, 72), (11.5, .5, 76), (12, 2, 77)]    # motif + healed cadence: the twelve doll notes
BEAT = 60 / 112.5
def hz(m): return 440 * 2 ** ((m - 69) / 12)
def tune(seq, beat, voice, sec, wrap=True, tr=0):
    """place a melody; tails wrap round when it is a loop"""
    n = n_(sec); o = np.zeros(n)
    for b, d, m in seq:
        x = voice(hz(m + tr), d * beat); k = int(b * beat * SR) + np.arange(len(x)); ok = np.ones(len(k), bool) if wrap else k < n; np.add.at(o, k[ok] % n, x[ok])
    return o
