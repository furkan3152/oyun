"""Core DSP toolkit for the 1 WATCHING sound set (48 kHz float64).
Physical models (modal banks, stick-slip friction), granular clouds, formant voices,
synthetic impulse responses, seamless loop maker, loudness, analysis helpers."""
import numpy as np, scipy.signal as sg, zlib
from numba import njit
import pyloudnorm as pyln

SR = 48000
TAU = 2 * np.pi

# ------------------------------------------------------------------ basics
def rng_for(name):
    return np.random.default_rng(zlib.crc32(name.encode()))

def n_(sec): return max(1, int(round(sec * SR)))
def t_(sec): return np.arange(n_(sec)) / SR
def db(x): return 10 ** (x / 20.0)

def fit(x, n):
    if len(x) >= n: return x[:n]
    return np.concatenate([x, np.zeros((n - len(x),) + x.shape[1:])])

def mix(*items):
    """mix((signal, at_seconds, gain_db), ...) mono or stereo."""
    items = [(i if isinstance(i, tuple) else (i,)) for i in items]
    items = [(i + (0.0, 0.0))[:3] if len(i) < 3 else i for i in items]
    st = any(np.ndim(i[0]) == 2 for i in items)
    L = max(len(s) + max(0, int(at * SR)) for s, at, g in items)
    out = np.zeros((L, 2)) if st else np.zeros(L)
    for s, at, g in items:
        k = max(0, int(at * SR))
        if st and s.ndim == 1: s = np.repeat(s[:, None], 2, 1)
        out[k:k + len(s)] += s * db(g)
    return out

def add(buf, s, at, g=1.0):
    k = int(at * SR)
    if k < 0: s = s[-k:]; k = 0
    e = min(len(buf), k + len(s))
    if e > k: buf[k:e] += s[:e - k] * g
    return buf

def norm(x, peak=1.0):
    m = np.max(np.abs(x)) if len(x) else 0
    return x * (peak / m) if m > 1e-12 else x

def pan(x, p):
    """equal-power, p in -1..1"""
    a = (p + 1) * np.pi / 4
    return np.stack([x * np.cos(a), x * np.sin(a)], 1)

def mono(x): return x if x.ndim == 1 else x.mean(1)
def stereo(x): return x if x.ndim == 2 else np.repeat(x[:, None], 2, 1)

def widen(x, ms=11.0, amt=0.5, seed=1):
    """decorrelate a mono signal into stereo with short velvet noise filters."""
    r = np.random.default_rng(seed); L = n_(ms / 1000)
    out = []
    for c in range(2):
        h = np.zeros(L); h[0] = 1
        k = r.integers(20, L, 14); h[k] += r.choice([-1, 1], 14) * amt * np.exp(-3 * k / L) * 0.6
        out.append(sg.fftconvolve(mono(x), h)[:len(x)])
    return np.stack(out, 1) / np.sqrt(1 + amt)

# ------------------------------------------------------------------ noise
def white(sec, r): return r.standard_normal(n_(sec))
def coloured(sec, r, slope):
    """slope dB/oct: 0 white, -3 pink, -6 brown"""
    n = n_(sec); X = np.fft.rfft(r.standard_normal(n)); f = np.fft.rfftfreq(n, 1 / SR); f[0] = f[1]
    X *= (np.maximum(f, 18) / 1000) ** (slope / 6.02); X[0] = 0
    x = np.fft.irfft(X, n); return x / x.std()
def pink(sec, r): return coloured(sec, r, -3.01)
def brown(sec, r): return coloured(sec, r, -6.02)
def smooth_rand(sec, r, hz, lo=0.0, hi=1.0, loop=False):
    """band-limited random control curve in lo..hi (cubic)."""
    n = n_(sec); k = max(4, int(np.ceil(sec * hz)) + 1); p = r.random(k)
    from scipy.interpolate import CubicSpline
    if loop: p[-1] = p[0]
    c = CubicSpline(np.linspace(0, 1, k), p, bc_type="periodic" if loop else "natural")(np.linspace(0, 1, n, endpoint=False))
    return lo + (hi - lo) * np.clip(c, 0, 1)

# ------------------------------------------------------------------ filters
def _sos(x, sos, zero=False):
    return (sg.sosfiltfilt if zero else sg.sosfilt)(sos, x, axis=0)
def lp(x, f, o=2): return _sos(x, sg.butter(o, min(f, SR * .49), "low", fs=SR, output="sos"))
def hp(x, f, o=2): return _sos(x, sg.butter(o, f, "high", fs=SR, output="sos"))
def bp(x, a, b, o=2): return _sos(x, sg.butter(o, [a, min(b, SR * .49)], "band", fs=SR, output="sos"))
def _biq(x, b, a): return sg.lfilter(np.array(b) / a[0], np.array(a) / a[0], x, axis=0)
def peq(x, f, g, q=1.0):
    A = 10 ** (g / 40); w = TAU * f / SR; al = np.sin(w) / (2 * q); c = np.cos(w)
    return _biq(x, [1 + al * A, -2 * c, 1 - al * A], [1 + al / A, -2 * c, 1 - al / A])
def lshelf(x, f, g):
    A = 10 ** (g / 40); w = TAU * f / SR; c = np.cos(w); al = np.sin(w) / 2 * np.sqrt(2); s = 2 * np.sqrt(A) * al
    return _biq(x, [A * ((A + 1) - (A - 1) * c + s), 2 * A * ((A - 1) - (A + 1) * c), A * ((A + 1) - (A - 1) * c - s)],
                [(A + 1) + (A - 1) * c + s, -2 * ((A - 1) + (A + 1) * c), (A + 1) + (A - 1) * c - s])
def hshelf(x, f, g):
    A = 10 ** (g / 40); w = TAU * f / SR; c = np.cos(w); al = np.sin(w) / 2 * np.sqrt(2); s = 2 * np.sqrt(A) * al
    return _biq(x, [A * ((A + 1) + (A - 1) * c + s), -2 * A * ((A - 1) + (A + 1) * c), A * ((A + 1) + (A - 1) * c - s)],
                [(A + 1) - (A - 1) * c + s, 2 * ((A - 1) - (A + 1) * c), (A + 1) - (A - 1) * c - s])

@njit(cache=True)
def _svf(x, f, q, mode):
    y = np.zeros(len(x)); z1 = 0.0; z2 = 0.0
    for i in range(len(x)):
        g = np.tan(np.pi * f[i] / 48000.0); k = 1.0 / q[i]
        a1 = 1.0 / (1.0 + g * (g + k)); a2 = g * a1; a3 = g * a2
        v3 = x[i] - z2; v1 = a1 * z1 + a2 * v3; v2 = z2 + a2 * z1 + a3 * v3
        z1 = 2 * v1 - z1; z2 = 2 * v2 - z2
        y[i] = v2 if mode == 0 else (v1 * k if mode == 1 else x[i] - k * v1 - v2)
    return y
def svf(x, f, q=0.8, mode="lp"):
    """time varying state variable filter; f and q may be arrays"""
    n = len(x); f = np.clip(np.broadcast_to(np.asarray(f, float), n), 15, 21000).copy(); q = np.broadcast_to(np.asarray(q, float), n).copy()
    return _svf(np.asarray(x, float).copy(), f, q, {"lp": 0, "bp": 1, "hp": 2}[mode])

def sat(x, drive=1.0): return np.tanh(x * drive) / np.tanh(drive)
def dcblock(x): return _sos(x, sg.butter(2, 18, "high", fs=SR, output="sos"))

# ------------------------------------------------------------------ envelopes
def adsr(sec, a=0.003, d=0.05, s=0.6, r=0.05):
    n = n_(sec); e = np.interp(np.arange(n) / SR, [0, a, a + d, max(a + d, sec - r), sec], [0, 1, s, s, 0]); return e
def expd(sec, tau, a=0.0005):
    t = t_(sec); return np.exp(-t / tau) * np.minimum(1, t / a)
def seg(sec, pts):
    """piecewise linear envelope from [(t,v),...]"""
    p = np.array(pts, float); return np.interp(t_(sec), p[:, 0], p[:, 1])
def fades(x, i=0.002, o=0.01):
    x = x.copy(); a = min(n_(i), len(x) // 2); b = min(n_(o), len(x) // 2)
    w = 0.5 - 0.5 * np.cos(np.pi * np.arange(a) / a); v = 0.5 + 0.5 * np.cos(np.pi * np.arange(1, b + 1) / b)
    if x.ndim == 2: w = w[:, None]; v = v[:, None]
    x[:a] *= w; x[-b:] *= v; return x
def follow(x, ms=10):
    w = n_(ms / 1000); return np.sqrt(np.maximum(sg.fftconvolve(mono(x) ** 2, np.hanning(w) / np.hanning(w).sum(), "same"), 0))

# ------------------------------------------------------------------ resampling / tape
def warp(x, rate):
    """play x at a time-varying rate (array per output sample or scalar)"""
    if np.isscalar(rate):
        pos = np.arange(int(len(x) / rate)) * rate
    else:
        pos = np.cumsum(rate) - rate[0]; pos = pos[pos < len(x) - 1]
    if np.isscalar(rate) and rate > 1.05 or (not np.isscalar(rate) and np.max(rate) > 1.05):
        x = lp(x, 0.45 * SR / float(np.max(rate)), 6)
    def one(y):
        i = np.minimum(pos.astype(int), len(y) - 1); f = pos - i
        g = lambda k: y[np.clip(i + k, 0, len(y) - 1)]
        a, b, c, d = g(-1), g(0), g(1), g(2)     # 4-point hermite
        c1 = .5 * (c - a); c2 = a - 2.5 * b + 2 * c - .5 * d; c3 = .5 * (d - a) + 1.5 * (b - c)
        return ((c3 * f + c2) * f + c1) * f + b
    return one(x) if x.ndim == 1 else np.stack([one(x[:, k]) for k in range(x.shape[1])], 1)
def pitch(x, semi): return warp(x, 2 ** (semi / 12))
def tape(x, r, wow=0.004, flutter=0.0012):
    n = len(x); s = n / SR
    d = 1 + wow * (smooth_rand(s, r, 1.1) - .5) * 2 + flutter * (smooth_rand(s, r, 9) - .5) * 2
    return warp(x, d[:n])
def tapestop(x, start, dur, curve=1.6):
    n = len(x); k = n_(start); m = n_(dur)
    rate = np.concatenate([np.ones(k), np.maximum(0, 1 - np.linspace(0, 1, m)) ** (1 / curve)])
    y = warp(x, np.maximum(rate, 1e-5)); y = fit(y, len(rate))
    f = np.concatenate([np.full(k, 18000.), np.maximum(120, 18000 * np.linspace(1, 0, m) ** 1.5)])
    f = f[:len(y)]
    return svf(y, f) if y.ndim == 1 else np.stack([svf(y[:, c], f) for c in range(2)], 1)

def stretch(x, factor, win=0.09, r=None):
    """phase-vocoder-free paulstretch style smear for textures"""
    r = r or np.random.default_rng(0); N = n_(win) // 2 * 2; w = np.hanning(N) ** .5; hop = N // 4; out = np.zeros(int(len(x) * factor) + N)
    for p in range(0, len(out) - N, hop):
        s = int(p / factor); f = x[s:s + N]
        if len(f) < N: break
        X = np.fft.rfft(f * w); X = np.abs(X) * np.exp(1j * r.random(len(X)) * TAU); out[p:p + N] += np.fft.irfft(X, N) * w
    return out / 2

def pvoc(x, factor, semi=0.0, N=2048):
    """phase vocoder time-stretch + pitch shift (keeps transients reasonably)"""
    f = factor * 2 ** (semi / 12); H = N // 4; w = np.hanning(N)
    x = np.concatenate([np.zeros(N), x, np.zeros(N)])
    S = np.array([np.fft.rfft(w * x[i:i + N]) for i in range(0, len(x) - N, H)])
    if len(S) < 3: return x
    om = TAU * H * np.arange(N // 2 + 1) / N; pos = np.arange(0, len(S) - 2, 1 / f); ph = np.angle(S[0]); out = np.zeros(len(pos) * H + N)
    for k, p in enumerate(pos):
        i = int(p); a = p - i; mag = (1 - a) * np.abs(S[i]) + a * np.abs(S[i + 1]); out[k * H:k * H + N] += w * np.fft.irfft(mag * np.exp(1j * ph), N)
        d = np.angle(S[i + 1]) - np.angle(S[i]) - om; d -= TAU * np.round(d / TAU); ph = ph + om + d
    out = out[int(N * f):] / 1.5
    return pitch(out, semi) if semi else out

# ------------------------------------------------------------------ modal synthesis
@njit(cache=True)
def _modal(x, f, d, a):
    n = len(x); y = np.zeros(n)
    for m in range(len(f)):
        R = np.exp(-1.0 / (d[m] * 48000.0)); w = 2 * np.pi * f[m] / 48000.0
        b1 = 2 * R * np.cos(w); b2 = -R * R; g = a[m] * np.sin(w); y1 = 0.0; y2 = 0.0
        for i in range(n):
            v = g * x[i] + b1 * y1 + b2 * y2; y2 = y1; y1 = v; y[i] += v
    return y
def modal(x, f, d, a):
    """resonator bank: freqs Hz, decays (tau s), amps; x = excitation"""
    f = np.asarray(f, float); k = f < 21000
    return _modal(np.asarray(x, float).copy(), f[k], np.asarray(d, float)[k], np.asarray(a, float)[k])
def strike(sec, r, hard=0.5, noise=0.25):
    """contact force pulse: hard 0 (felt, ~4 ms) .. 1 (steel, ~0.08 ms)"""
    w = 0.004 * (0.02 ** hard); n = n_(sec); x = np.zeros(n); k = max(3, n_(w))
    x[:k] = np.hanning(k + 2)[1:-1] / (k / 6)
    m = min(n, k * 6); x[:m] += noise * r.standard_normal(m) * np.exp(-np.arange(m) / (k * 1.3)) / (k / 6); return x

def porcelain(r, size=1.0, damp=1.0, count=26):
    """glazed hollow ceramic: dense, slightly inharmonic shell modes starting ~1.1 kHz, short ring, strong HF loss.
    size 1 = hand/forearm; bigger = lower."""
    f0 = 1080 / size; k = np.arange(count)
    f = f0 * (1 + 0.62 * k ** 1.12) * (1 + r.normal(0, .035, count)); f[1] = f0 * (1.51 + r.normal(0, .02))
    d = (0.055 / damp) * (f / f0) ** -0.75 * r.uniform(.6, 1.35, count); a = (k + 1.0) ** -0.55 * r.uniform(.35, 1, count)
    return f, d, a
def bar_modes(f0, n=9, decay=1.0, r=None, jit=0.004):
    b = np.array([3.0112, 5, 7, 9, 11, 13, 15, 17, 19, 21, 23][:n]); f = f0 * (b / b[0]) ** 2
    if r is not None: f = f * (1 + r.normal(0, jit, n))
    return f, decay * (f / f0) ** -.8, (np.arange(n) + 1.0) ** -.7
def plate_modes(r, f0, n=60, decay=1.0, loss=.6):
    """metal sheet: near-constant modal density"""
    f = f0 * (1 + np.cumsum(r.exponential(0.55, n))); return f, decay * (f / f0) ** -loss * r.uniform(.5, 1.4, n), r.uniform(.2, 1, n) * (f / f0) ** -.35
def glass_modes(r, f0, n=22, decay=.35):
    k = np.arange(n); f = f0 * (1 + .8 * k ** 1.25) * (1 + r.normal(0, .05, n)); return f, decay * (f / f0) ** -.55 * r.uniform(.4, 1.3, n), (k + 1.) ** -.4 * r.uniform(.3, 1, n)

@njit(cache=True)
def _stick(n, vel, press, f0, q, seed, rough):
    """elasto-plastic stick-slip oscillator: mass-spring dragged by velocity-weakening friction. returns force"""
    np.random.seed(seed); y = np.zeros(n); x = 0.0; v = 0.0; dt = 1 / 48000.0; z = 0.0; sub = 2; h = dt / sub
    for i in range(n):
        w = 2 * np.pi * f0[i]; N = press[i]; nse = rough * np.random.randn()
        F = 0.0
        for s in range(sub):
            vr = vel[i] * (1 + 0.3 * nse) - v
            mu = np.sign(vr) * (0.25 + 0.75 * np.exp(-abs(vr) / 0.06)) * np.tanh(abs(vr) * 90)
            F = N * mu * (1 + nse); acc = F - w * w * x - w / q * v
            v += h * acc; x += h * v
        y[i] = F
    return y
def friction(sec, r, vel, press, f0, q=12, rough=0.25):
    n = n_(sec); A = lambda v: np.broadcast_to(np.asarray(v, float), n).copy()
    y = _stick(n, A(vel), A(press), A(f0), float(q), int(r.integers(1 << 30)), rough); return y - y.mean()

# ------------------------------------------------------------------ granular
def cloud(sec, r, grain, rate, amp=(.2, 1), env=None, spread=None, loop=False):
    """grain(r)->array scattered by a poisson process; rate = grains/s scalar or f(t); spread -> stereo pan width"""
    n = n_(sec); st = spread is not None; out = np.zeros((n, 2)) if st else np.zeros(n)
    mr = rate if np.isscalar(rate) else max(rate(t) for t in np.linspace(0, sec, 200)); t = r.exponential(1 / mr)
    while t < sec:
        if np.isscalar(rate) or r.random() < rate(t) / mr:
            g = grain(r); u = r.random(); a = amp[0] * (amp[1] / amp[0]) ** u if amp[0] > 0 else u
            if env is not None: a *= env(t)
            if st and g.ndim == 1: g = pan(g, r.uniform(-spread, spread))
            k = int(t * SR); e = min(n, k + len(g)); out[k:e] += g[:e - k] * a
            if loop and len(g) > e - k: rest = g[e - k:][:n]; out[:len(rest)] += rest * a
        t += r.exponential(1 / mr)
    return out

# ------------------------------------------------------------------ formant voice
VOW = {"a": (800, 1200, 2800, 3600), "o": (500, 850, 2600, 3300), "u": (330, 750, 2400, 3300), "i": (300, 2250, 3000, 3700), "e": (520, 1850, 2600, 3500), "@": (560, 1400, 2550, 3500), "h": (650, 1500, 2700, 3700)}
def glottis(f0, r, jitter=.012, shimmer=.06, oq=.62, tilt=2500):
    """Rosenberg-style pulse train with per-cycle jitter/shimmer; f0 array (Hz per sample)"""
    n = len(f0); y = np.zeros(n); i = 0.0
    while i < n - 4:
        T = SR / max(20, f0[int(i)]) * (1 + r.normal(0, jitter)); k = int(i); L = int(T)
        t = np.arange(L) / T; o = np.where(t < oq * .7, .5 - .5 * np.cos(np.pi * t / (oq * .7)), np.where(t < oq, np.cos(np.pi / 2 * (t - oq * .7) / (oq * .3)), 0))
        e = min(n, k + L); y[k:e] = o[:e - k] * (1 + r.normal(0, shimmer)); i += T
    return lp(np.diff(y, prepend=0) * 20, tilt, 1)
def formants(x, F, bw=(80, 100, 140, 220), g=(1, .6, .35, .2), scale=1.0):
    """parallel formant bank; F: list of 4 (scalar or per-sample arrays)"""
    out = np.zeros(len(x))
    for f, b, a in zip(F, bw, g):
        f = np.asarray(f, float) * scale; out += a * svf(x, f, np.maximum(1, f / b), "bp")
    return out
def vowel_path(seq, sec):
    """seq [(t,'a'),...] -> four per-sample formant tracks"""
    T = [s[0] for s in seq]; V = np.array([VOW[s[1]] for s in seq], float); t = t_(sec); return [np.interp(t, T, V[:, k]) for k in range(4)]

# ------------------------------------------------------------------ rooms
_ir = {}
ROOMS = {  # rt60 low/mid/high, predelay, early window, early count, lp of tail, density build
    "atrium":   dict(rt=(4.2, 3.4, 1.3), pre=.022, er=.16, ne=26, dark=5200, build=.05),
    "corridor": dict(rt=(1.7, 1.6, .75), pre=.006, er=.075, ne=30, dark=6500, build=.01, flutter=.0142),
    "chapel":   dict(rt=(5.2, 4.4, 1.6), pre=.014, er=.10, ne=30, dark=4300, build=.04),
    "small":    dict(rt=(.45, .38, .25), pre=.002, er=.022, ne=22, dark=7500, build=.003),
    "shop":     dict(rt=(.9, .75, .4), pre=.004, er=.04, ne=26, dark=7000, build=.006),
    "tunnel":   dict(rt=(3.6, 2.4, .8), pre=.01, er=.12, ne=30, dark=3200, build=.02, flutter=.021)}
def ir(room, seed=3):
    k = (room, seed)
    if k in _ir: return _ir[k]
    R = ROOMS[room]; r = np.random.default_rng(seed + zlib.crc32(room.encode()) % 9999); L = max(R["rt"]) * 1.05 + .1; n = n_(L); t = np.arange(n) / SR; out = np.zeros((n, 2))
    for c in range(2):
        w = r.standard_normal(n); tail = np.zeros(n)
        for (a, b), rt in zip(((40, 350), (350, 3000), (3000, 18000)), R["rt"]):
            tail += bp(w, a, b, 2) * 10 ** (-3 * t / rt)
        tail *= 1 - np.exp(-np.maximum(0, t - R["pre"]) / R["build"]); tail = lp(tail, R["dark"], 1); tail /= np.sqrt(np.sum(tail ** 2)) + 1e-9
        e = np.zeros(n); ts = R["pre"] + R["er"] * np.sort(r.random(R["ne"])) ** 1.4
        for q in ts:
            i = int(q * SR); g = r.choice([-1, 1]) * (R["pre"] / q) ** .55 * r.uniform(.4, 1); b = r.integers(3, 14); e[i:i + b] += g * np.hanning(b + 2)[1:-1] / b * 3
        if "flutter" in R:
            for m in range(1, 16):       # parallel walls: scattered, not a comb (a perfect flutter echo rings like a string)
                i = int(m * R["flutter"] * SR * (1 + r.uniform(-.16, .16))); b = 6 + 5 * m
                if i + b < n: e[i:i + b] += .34 * .78 ** m * np.hanning(b + 2)[1:-1] * r.uniform(.6, 1.2, b) * 6 / b
        e = lp(e, 9000, 1); e /= np.sqrt(np.sum(e ** 2)) + 1e-9; out[:, c] = .62 * e + .8 * tail
    out /= np.sqrt((out ** 2).sum(0).mean()); _ir[k] = out; return out
def room(x, name, wet=.35, tail=None, st=False, dry=1.0, hpf=170, seed=3):
    """convolve. st False -> mono result (for 3D sources). tail = max seconds kept after the dry end"""
    h = ir(name, seed); m = mono(x); src = hp(m, hpf)
    if not st: w = sg.fftconvolve(src, h[:, 0])
    else: w = np.stack([sg.fftconvolve(src, h[:, c]) for c in (0, 1)], 1)
    d = fit(stereo(x) if st else m, len(w)); y = dry * d + wet * w
    if tail is not None: y = fades(y[:len(x) + n_(tail)], .0005, min(tail, .9 * len(y) / SR) * .8)
    return y
def trim_tail(x, thr=-62, pad=.02):
    e = follow(x, 12); k = np.nonzero(e > e.max() * db(thr))[0]; return x if not len(k) else x[:min(len(x), k[-1] + n_(pad))]

# ------------------------------------------------------------------ loops
def make_loop(x, sec, xf=1.0):
    """seamless loop of `sec`: the tail (xf s after the end) is equal-power cross-faded into the head"""
    n = n_(sec); f = n_(xf); assert len(x) >= n + f, f"need {n+f} have {len(x)}"
    y = x[:n].copy(); w = np.linspace(0, np.pi / 2, f, endpoint=False); a, b = np.sin(w), np.cos(w)
    if x.ndim == 2: a = a[:, None]; b = b[:, None]
    y[:f] = x[:f] * a + x[n:n + f] * b; return y
def loop_fx(x, fn):
    """apply an effect circularly: process three repeats, keep the middle"""
    n = len(x); return fn(np.concatenate([x, x, x]))[n:2 * n]
def loop_room(x, name, wet=.35, st=True, dry=1.0, hpf=140):
    """circular convolution reverb (tail wraps)"""
    h = ir(name); n = len(x); H = np.zeros((n, 2))
    for i in range(0, len(h), n): s = h[i:i + n]; H[:len(s)] += s
    s = stereo(x) if st else mono(x)[:, None]; s2 = loop_fx(s, lambda q: hp(q, hpf))
    w = np.stack([np.fft.irfft(np.fft.rfft(s2[:, c]) * np.fft.rfft(H[:, c]), n) for c in range(s.shape[1])], 1)
    y = dry * s + wet * w; return y if st else y[:, 0]
def per(f, sec):
    """nearest frequency that is periodic in sec (tones in loops)"""
    return round(f * sec) / sec

# ------------------------------------------------------------------ loudness
def lufs_i(x):
    m = pyln.Meter(SR); y = x
    if len(y) < n_(.45): y = fit(y, n_(.45))
    v = m.integrated_loudness(y); return v if np.isfinite(v) else -99.0
def lufs_m(x):
    """max momentary (400 ms) loudness, K-weighted, zero padded -> valid for one-shots of any length"""
    y = np.concatenate([np.zeros((n_(.4),) + x.shape[1:]), x, np.zeros((n_(.4),) + x.shape[1:])])
    y = hshelf(hp(y, 38, 2), 1500, 4.0); p = (y ** 2) if y.ndim == 1 else (y ** 2).sum(1)
    if y.ndim == 1: pass
    c = np.cumsum(np.concatenate([[0], p])); w = n_(.4); m = np.max(c[w:] - c[:-w]) / w; return -0.691 + 10 * np.log10(m + 1e-14)
def tpeak(x): return float(np.max(np.abs(sg.resample_poly(x, 4, 1, axis=0)))) if len(x) < SR * 90 else float(np.max(np.abs(x)))
def limit(x, ceil=-1.2, look=.0015, rel=.06):
    c = db(ceil); a = np.abs(x) if x.ndim == 1 else np.abs(x).max(1)
    if a.max() <= c: return x
    g = np.minimum(1, c / np.maximum(a, 1e-9)); k = n_(look); from scipy.ndimage import minimum_filter1d
    g = minimum_filter1d(g, 2 * k + 1); g = _rel(g, np.exp(-1 / (rel * SR))); w = np.hanning(2 * k + 3)[1:-1]; g = np.convolve(np.pad(g, k, mode="edge"), w / w.sum(), "valid")
    y = x * (g if x.ndim == 1 else g[:, None]); return np.clip(y, -c, c)
@njit(cache=True)
def _rel(g, a):
    y = g.copy(); s = 1.0
    for i in range(len(g)):
        s = min(g[i], 1 - (1 - s) * a); y[i] = s
    return y
def comp(x, thr=-20, ratio=3, att=5, rel=80):
    e = 20 * np.log10(np.maximum(follow(x, att), 1e-6)); g = np.minimum(0, (thr - e) * (1 - 1 / ratio)); g = _rel(10 ** (g / 20), np.exp(-1 / (rel / 1000 * SR)))
    return x * (g if x.ndim == 1 else g[:, None])
