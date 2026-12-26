"""Low level DSP for the 1 WATCHING score: oscillators, resonators, filters, space, tape, dynamics.

Everything is 48 kHz float. Signals are (n,) mono or (n,2) stereo. Functions that take `loop=True`
treat the buffer as one turn of a circle, which is what makes the rendered loops sample-exact.
"""
import numpy as np
from numba import njit
from scipy import signal
from scipy.fft import irfft, next_fast_len, rfft, rfftfreq

SR = 48000
TAU = 2 * np.pi


def mtof(m):
    return 440.0 * 2.0 ** ((np.asarray(m, dtype=np.float64) - 69.0) / 12.0)


def db(x):
    r = 10.0 ** (x / 20.0)
    return float(r) if np.ndim(r) == 0 else r


def sec(t):
    return int(round(t * SR))


def st(x):
    return x if x.ndim == 2 else np.stack([x, x], 1)


def pan(x, p):
    """Equal power pan (-1..1) for mono; balance for stereo."""
    a = (p + 1) * np.pi / 4
    g = np.array([np.cos(a), np.sin(a)]) * np.sqrt(2)
    return st(x) * g


def env_points(n, pts, curve=1.0):
    """Envelope through (seconds, value) points."""
    t = np.arange(n) / SR
    xs, ys = zip(*pts)
    e = np.interp(t, xs, ys)
    return e ** curve if curve != 1 else e


def fade(x, a=0.002, r=0.01):
    x = x.copy()
    na, nr = min(sec(a), len(x) // 2), min(sec(r), len(x) // 2)
    wa = 0.5 - 0.5 * np.cos(np.pi * np.arange(na) / max(na, 1))
    wr = 0.5 + 0.5 * np.cos(np.pi * np.arange(nr) / max(nr, 1))
    if x.ndim == 2:
        wa, wr = wa[:, None], wr[:, None]
    if na:
        x[:na] *= wa
    if nr:
        x[-nr:] *= wr
    return x


# ------------------------------------------------------------------ oscillators / resonators
@njit(cache=True, fastmath=True)
def saw(freq, ph):
    """PolyBLEP saw, freq = per-sample Hz."""
    n = len(freq)
    out = np.empty(n)
    p = ph % 1.0
    for i in range(n):
        dt = freq[i] / 48000.0
        v = 2.0 * p - 1.0
        if p < dt:
            t = p / dt
            v -= t + t - t * t - 1.0
        elif p > 1.0 - dt:
            t = (p - 1.0) / dt
            v -= t * t + t + t + 1.0
        out[i] = v
        p += dt
        if p >= 1.0:
            p -= 1.0
    return out


@njit(cache=True, fastmath=True)
def saw_ctl(f, a, hop, n, ph, out, gl, gr):
    """PolyBLEP saw with control-rate pitch and level, mixed straight into a stereo buffer."""
    p = ph % 1.0
    F = len(f)
    for i in range(n):
        j = min(i // hop, F - 2)
        x = (i - j * hop) / hop
        dt = (f[j] + (f[j + 1] - f[j]) * x) / 48000.0
        am = a[j] + (a[j + 1] - a[j]) * x
        v = 2.0 * p - 1.0
        if p < dt:
            t = p / dt
            v -= t + t - t * t - 1.0
        elif p > 1.0 - dt:
            t = (p - 1.0) / dt
            v -= t * t + t + t + 1.0
        out[i, 0] += v * am * gl
        out[i, 1] += v * am * gr
        p += dt
        if p >= 1.0:
            p -= 1.0


@njit(cache=True, fastmath=True)
def modal(freqs, amps, taus, phases, n):
    """Sum of exponentially decaying sines (complex rotation, exact). Partials are the SIMD axis; dead ones drop out per block."""
    out = np.zeros(n)
    floor = np.abs(amps).max() * 6e-5
    K = 0
    M = len(freqs)
    re, im, cr, ci, end = np.zeros(M), np.zeros(M), np.zeros(M), np.zeros(M), np.zeros(M)
    for k in range(M):
        if freqs[k] > 21000.0 or abs(amps[k]) < floor:
            continue
        w = 2 * np.pi * freqs[k] / 48000.0
        d = np.exp(-1.0 / (taus[k] * 48000.0))
        cr[K], ci[K] = d * np.cos(w), d * np.sin(w)
        re[K], im[K] = amps[k] * np.cos(phases[k]), amps[k] * np.sin(phases[k])
        end[K] = taus[k] * 48000 * 9
        K += 1
    i0 = 0
    while i0 < n and K > 0:
        i1 = min(n, i0 + 2048)
        for i in range(i0, i1):
            s = 0.0
            for k in range(K):
                s += im[k]
                a = re[k] * cr[k] - im[k] * ci[k]
                im[k] = re[k] * ci[k] + im[k] * cr[k]
                re[k] = a
            out[i] = s
        j = 0
        for k in range(K):
            if end[k] > i1:
                re[j], im[j], cr[j], ci[j], end[j] = re[k], im[k], cr[k], ci[k], end[k]
                j += 1
        K = j
        i0 = i1
    return out


_u = np.linspace(-1, 1, 4001)[1:-1]
_SINP = np.linalg.lstsq(np.stack([_u * (1 - _u ** 2) * _u ** (2 * k) for k in range(5)], 1), np.sin(np.pi * _u), rcond=None)[0]  # sin(pi u), err < 1e-6


@njit(cache=True, fastmath=True)
def additive(f0, amps, hop, n, ph0, c):
    """Harmonic synth. f0[frames] Hz and amps[frames, H] at control rate (hop samples), linear interp.
    The inner loop over harmonics is pure arithmetic so it vectorises."""
    out = np.zeros(n)
    F, H = amps.shape
    c0, c1, c2, c3, c4 = c[0], c[1], c[2], c[3], c[4]
    ph = 0.0
    j = 0
    A = np.zeros(H)
    D = np.zeros(H)
    k = np.arange(1, H + 1).astype(np.float64)
    p0 = ph0.copy()
    i = 0
    ihop = int(hop)
    while i < n:
        j = min(i // ihop, F - 2)
        fa, fb = f0[j] / 48000.0, f0[j + 1] / 48000.0
        top = max(fa, fb)
        K = 0
        mx = 0.0
        for h in range(H):
            if (h + 1) * top > 0.42:
                break
            A[h] = amps[j, h]
            D[h] = (amps[j + 1, h] - amps[j, h]) / ihop
            mx = max(mx, amps[j, h], amps[j + 1, h])
            K = h + 1
        e = min(n, i + ihop)
        for q in range(e - i):
            ph += fa + (fb - fa) * q / ihop
            ph -= np.floor(ph)
            if mx > 1e-6:
                s = 0.0
                for h in range(K):
                    x = ph * k[h] + p0[h]
                    u = 2.0 * (x - np.floor(x + 0.5))
                    w = u * u
                    s += (A[h] + D[h] * q) * u * (1.0 - w) * (c0 + w * (c1 + w * (c2 + w * (c3 + w * c4))))
                out[i + q] = s
        i = e
    return out


def harm(f0, amps, hop, n, rng=None):
    H = amps.shape[1]
    ph = np.zeros(H) if rng is None else rng.random(H)
    return additive(np.asarray(f0, float), np.ascontiguousarray(amps, float), float(hop), n, ph, _SINP)


@njit(cache=True, fastmath=True)
def _ks(exc, n, period, g, s, stretch):
    """Karplus-Strong: exc drives a delay loop with 2-tap damping (s) and allpass fractional tuning."""
    out = np.zeros(n)
    tot = period - s
    N = int(tot - 0.2)
    d = tot - N
    C = (1.0 - d) / (1.0 + d)
    buf = np.zeros(N)
    j = 0
    x1 = 0.0
    ax1 = 0.0
    ay1 = 0.0
    ne = len(exc)
    for i in range(n):
        x = buf[j]
        lp = g * ((1.0 - s) * x + s * x1)
        x1 = x
        ap = C * lp + ax1 - C * ay1
        ax1, ay1 = lp, ap
        v = ap + (exc[i] if i < ne else 0.0)
        buf[j] = v
        out[i] = v
        j += 1
        if j == N:
            j = 0
    return out


def pluck(f, dur, t60, damp, soft, pos, rng, noise=0.15, rel=0.06, tail=0.25):
    """Plucked string. soft = width of the finger pulse in ms, pos = pluck position 0..0.5."""
    P = SR / f
    w = max(3, int(soft * SR / 1000))
    pulse = np.hanning(w + 2)[1:-1]
    pulse /= pulse.sum()
    pulse += noise * rng.standard_normal(w) * np.hanning(w) / np.sqrt(w)
    L = int(P * pos)
    exc = np.zeros(w + L + 1)
    exc[:w] += pulse
    exc[L:L + w] -= pulse
    exc = np.concatenate([exc, np.zeros(160)])
    for c in (.62, .55, -.35, .48, .40):  # dispersion: a real string never delivers a clean click
        exc = signal.lfilter([c, 1], [1, c], exc)
    exc = signal.lfilter(*signal.butter(2, 5200 / (SR / 2)), exc)  # flesh and felt: no hiss above the string
    n = sec(dur + tail)
    g = 10 ** (-3.0 / (f * t60))
    y = _ks(exc * 8, n, P, g, damp, 0.0)
    e = np.ones(n)
    k = sec(dur)
    e[k:] = np.exp(-np.arange(n - k) / (rel * SR))
    return y * e


@njit(cache=True, fastmath=True)
def _bowed(n, dn, db_, vel, force, lpc, noise):
    """Bowed string waveguide (Smith/McIntyre): two delay lines around a friction junction."""
    M = 8192
    nut = np.zeros(M)
    bri = np.zeros(M)
    out = np.empty(n)
    w = 0
    lp = 0.0
    for i in range(n):
        r = w - db_
        k = int(np.floor(r)); a = r - k
        bo = bri[k % M] * (1 - a) + bri[(k + 1) % M] * a
        r = w - dn
        k = int(np.floor(r)); a = r - k
        no = nut[k % M] * (1 - a) + nut[(k + 1) % M] * a
        lp = (1 - lpc) * bo * 0.985 + lpc * lp
        br = -lp
        nr = -no * 0.995
        dv = vel[i] * (1 + noise[i]) - (br + nr)
        slope = 5.0 - 4.0 * force[i]
        t = (abs(dv * slope) + 0.75) ** -4.0
        if t > 1.0:
            t = 1.0
        nv = dv * t
        nut[w % M] = br + nv
        bri[w % M] = nr + nv
        out[i] = lp
        w += 1
    return out


def bowed(f, vel, force, rng, bright=0.5, pos=0.127):
    """Solo bowed string at f Hz; vel/force are per-sample arrays. Pitch is self-calibrated."""
    n = len(vel)
    lpc = 0.75 - 0.5 * bright
    nz = rng.standard_normal(n) * 0.06

    def run(per, m, v, fo):
        return _bowed(m, per * (1 - pos), per * pos, v, fo, lpc, nz[:m])
    per = SR / f - 1 - lpc / (1 - lpc)
    m = SR
    for _ in range(3):
        y = run(per, m, np.full(m, 0.2), np.full(m, 0.5))[m // 2:]
        y = y - y.mean()
        S = np.abs(rfft(y * np.hanning(len(y)), 1 << 18)) ** 2
        ac = irfft(S)
        P = SR / f
        lo, hi = int(P * 0.85), int(P * 1.18) + 2
        k = lo + int(np.argmax(ac[lo:hi]))
        a, b, c = ac[k - 1], ac[k], ac[k + 1]
        got = k + 0.5 * (a - c) / (a - 2 * b + c + 1e-20)
        per *= 1 + (P - got) / P
    y = run(per, n, np.asarray(vel, float), np.asarray(force, float))
    return signal.sosfilt(signal.butter(2, 30, 'hp', fs=SR, output='sos'), y)


# ------------------------------------------------------------------ filters
def _bq(kind, f, q, g):
    A = 10 ** (g / 40)
    w = TAU * min(f, SR * 0.49) / SR
    c, s = np.cos(w), np.sin(w)
    al = s / (2 * q)
    if kind == 'pk':
        b = [1 + al * A, -2 * c, 1 - al * A]; a = [1 + al / A, -2 * c, 1 - al / A]
    elif kind == 'ls':
        r = 2 * np.sqrt(A) * al
        b = [A * ((A + 1) - (A - 1) * c + r), 2 * A * ((A - 1) - (A + 1) * c), A * ((A + 1) - (A - 1) * c - r)]
        a = [(A + 1) + (A - 1) * c + r, -2 * ((A - 1) + (A + 1) * c), (A + 1) + (A - 1) * c - r]
    elif kind == 'hs':
        r = 2 * np.sqrt(A) * al
        b = [A * ((A + 1) + (A - 1) * c + r), -2 * A * ((A - 1) + (A + 1) * c), A * ((A + 1) + (A - 1) * c - r)]
        a = [(A + 1) - (A - 1) * c + r, 2 * ((A - 1) - (A + 1) * c), (A + 1) - (A - 1) * c - r]
    elif kind == 'bp':
        b = [al, 0, -al]; a = [1 + al, -2 * c, 1 - al]
    elif kind == 'lp':
        b = [(1 - c) / 2, 1 - c, (1 - c) / 2]; a = [1 + al, -2 * c, 1 - al]
    elif kind == 'hp':
        b = [(1 + c) / 2, -(1 + c), (1 + c) / 2]; a = [1 + al, -2 * c, 1 - al]
    b, a = np.array(b) / a[0], np.array(a) / a[0]
    return np.concatenate([b, a])


def eq(x, bands, loop=False):
    """bands: [(kind, freq, gain_db, q)], kinds hp lp ls hs pk bp."""
    if not bands:
        return x
    sos = np.array([_bq(b[0], b[1], b[3] if len(b) > 3 else 0.707, b[2] if len(b) > 2 else 0) for b in bands])
    if loop:
        p = min(len(x), SR)
        return signal.sosfilt(sos, np.concatenate([x[-p:], x]), axis=0)[p:].astype(x.dtype)
    return signal.sosfilt(sos, x, axis=0).astype(x.dtype)


@njit(cache=True, fastmath=True)
def svf(x, fc, q, mode):
    """TPT state variable filter with per-sample cutoff. mode 0 lp, 1 bp, 2 hp."""
    n = len(x)
    y = np.empty(n)
    a = b = 0.0
    k = 1.0 / q
    for i in range(n):
        g = np.tan(np.pi * min(fc[i], 21000.0) / 48000.0)
        h = 1.0 / (1.0 + g * (g + k))
        v3 = x[i] - b
        v1 = h * a + g * h * v3
        v2 = b + g * v1
        a = 2 * v1 - a
        b = 2 * v2 - b
        y[i] = v2 if mode == 0 else (k * v1 if mode == 1 else x[i] - k * v1 - v2)
    return y


def noise(n, rng, lo=None, hi=None, tilt=0.0):
    """Circular (loopable) gaussian noise, brick band lo..hi with soft edges, tilt in dB/oct."""
    f = rfftfreq(n, 1 / SR)
    X = rng.standard_normal(len(f)) + 1j * rng.standard_normal(len(f))
    g = np.ones(len(f))
    if lo:
        g *= 1 / (1 + (lo / np.maximum(f, 1e-3)) ** 8) ** 0.5
    if hi:
        g *= 1 / (1 + (f / hi) ** 8) ** 0.5
    if tilt:
        g *= (np.maximum(f, 20) / 1000) ** (tilt / 6.0206)
    X[0] = 0
    y = irfft(X * g, n)
    return y / (y.std() + 1e-12)


# ------------------------------------------------------------------ space
def make_ir(t60=1.8, t60_lo=None, t60_hi=None, pre=0.015, er=8, er_span=0.06, er_gain=0.5,
            build=0.0, lo=180, hi=12000, seed=0, width=1.0):
    """Synthetic room: early reflections + octave band noise tail with a decay time per band."""
    rng = np.random.default_rng(seed)
    t60_lo, t60_hi = t60_lo or t60 * 1.15, t60_hi or t60 * 0.4
    T = max(t60, t60_lo) * 1.15
    n = sec(T + pre)
    out = np.zeros((n, 2))
    edges = [60, 125, 250, 500, 1000, 2000, 4000, 8000, 18000]
    k0 = sec(pre)
    t = np.arange(n - k0) / SR
    for i in range(len(edges) - 1):
        u = i / (len(edges) - 2)
        d = np.interp(u, [0, 0.45, 1], [t60_lo, t60, t60_hi])
        e = 10 ** (-3 * t / d)
        if build:
            e *= 1 - np.exp(-t / build)
        fc = np.sqrt(edges[i] * edges[i + 1])
        w = 1 / np.sqrt(1 + (lo / fc) ** 4) / np.sqrt(1 + (fc / hi) ** 4)
        # equal energy per octave leans dark, like real air; sqrt-bandwidth keeps white density
        nz = np.stack([noise(len(t), rng, edges[i], edges[i + 1]) for _ in range(2)], 1)
        nz[:, 1] = width * nz[:, 1] + np.sqrt(max(0, 1 - width ** 2)) * nz[:, 0]
        out[k0:] += nz * (e * w)[:, None] * (0.7 ** max(0, i - 4))
    out[k0:] /= np.sqrt((out ** 2).sum() / 2)
    for _ in range(er):
        p = k0 // 2 + int(rng.random() ** 1.3 * er_span * SR)
        g = er_gain * (0.35 + 0.65 * rng.random()) * np.exp(-p / (0.05 * SR)) * rng.choice([-1, 1])
        a = rng.random() * np.pi / 2
        out[p] += g * np.array([np.cos(a), np.sin(a)])
        out[p + 1] += 0.5 * g * np.array([np.cos(a), np.sin(a)])
    return out / np.sqrt((out ** 2).sum() / 2)


ROOMS = {
    'room': dict(t60=0.5, pre=0.004, er=14, er_span=0.03, er_gain=0.8, lo=200, hi=9000, seed=1),
    'plate': dict(t60=1.7, t60_hi=1.0, pre=0.012, er=0, lo=350, hi=14000, seed=2),
    'hall': dict(t60=2.6, t60_hi=0.9, pre=0.028, er=10, er_span=0.09, build=0.03, lo=220, hi=9000, seed=3),
    'mall': dict(t60=3.4, t60_hi=1.0, pre=0.045, er=12, er_span=0.14, build=0.05, lo=300, hi=7000, seed=4),
    'chapel': dict(t60=4.6, t60_hi=1.3, pre=0.03, er=9, er_span=0.08, build=0.08, lo=160, hi=6500, seed=5),
    'void': dict(t60=8.0, t60_lo=9.5, t60_hi=2.0, pre=0.06, er=0, build=0.35, lo=90, hi=4500, seed=6),
    'studio': dict(t60=0.9, t60_hi=0.5, pre=0.01, er=16, er_span=0.045, er_gain=0.7, lo=200, hi=10000, seed=7),
    'pianoroom': dict(t60=1.5, t60_hi=0.55, pre=0.012, er=12, er_span=0.05, er_gain=0.45, build=0.015, lo=140, hi=6000, seed=8),
}
_IR = {}


def convolve(x, ir, loop=False):
    x = st(x).astype(np.float32)
    ir = ir.astype(np.float32)
    if loop:
        L = len(x)
        h = np.zeros((L, 2), np.float32)
        for i in range(0, len(ir), L):
            c = ir[i:i + L]
            h[:len(c)] += c
        return irfft(rfft(x, axis=0) * rfft(h, axis=0), L, axis=0)
    N = next_fast_len(len(x) + len(ir))
    return irfft(rfft(x, N, axis=0) * rfft(ir, N, axis=0), N, axis=0)[:len(x)]


def reverb(x, room, loop=False):
    if room not in _IR:
        _IR[room] = make_ir(**ROOMS[room])
    return convolve(x, _IR[room], loop)


def body(x, modes, mix=0.5, seed=0):
    """Instrument body: convolve with a short sum of wood modes [(freq, gain, tau)]."""
    rng = np.random.default_rng(seed)
    f, g, t = np.array(modes, float).T
    ir = modal(f, g, t, rng.random(len(f)) * TAU, sec(0.25))
    ir /= np.sqrt((ir ** 2).sum())
    return x * (1 - mix) + mix * signal.fftconvolve(x, ir)[:len(x)]


def delay(x, time, fb=0.4, n=6, lp=3500, loop=False, ping=True):
    """Feedback delay (echo n times); returns wet only."""
    out = np.zeros_like(st(x))
    y = st(x).copy()
    d = sec(time)
    for k in range(1, n + 1):
        y = eq(np.roll(y, d, 0) if loop else np.concatenate([np.zeros((d, 2)), y[:-d]]), [('lp', lp), ('hp', 200)], loop)
        if ping:
            m = y.mean(1, keepdims=True)
            y = m * (np.array([1.2, 0.45]) if k % 2 else np.array([0.45, 1.2]))
        out += y * fb ** (k - 1)
    return out


# ------------------------------------------------------------------ degradation
@njit(cache=True, fastmath=True)
def _vardelay(x, d, loop):
    n, ch = x.shape
    y = np.zeros_like(x)
    for i in range(n):
        p = i - d[i]
        k = int(np.floor(p))
        a = p - k
        for c in range(ch):
            v = [0.0, 0.0, 0.0, 0.0]
            for j in range(4):
                q = k - 1 + j
                if loop:
                    v[j] = x[q % n, c]
                elif 0 <= q < n:
                    v[j] = x[q, c]
            c1 = 0.5 * (v[2] - v[0])
            c2 = v[0] - 2.5 * v[1] + 2 * v[2] - 0.5 * v[3]
            c3 = 0.5 * (v[3] - v[0]) + 1.5 * (v[1] - v[2])
            y[i, c] = ((c3 * a + c2) * a + c1) * a + v[1]
    return y


def wow(x, depth_cents, rate, flutter_cents=0.0, seed=0, loop=False):
    """Tape speed instability. Every LFO makes a whole number of turns so loops stay closed."""
    rng = np.random.default_rng(seed)
    x = st(x)
    n = len(x)
    t = np.arange(n) / n
    d = np.zeros(n)
    for r, c in [(rate, depth_cents), (rate * 2.3, depth_cents * 0.45), (rate * 0.41, depth_cents * 0.8),
                 (7.3, flutter_cents), (11.9, flutter_cents * 0.6)]:
        if c:
            cyc = max(1, round(r * n / SR))
            hz = cyc * SR / n
            amp = (2 ** (c / 1200) - 1) / (TAU * hz) * SR
            d += amp * np.sin(TAU * (cyc * t + rng.random()))
    return _vardelay(x, d + 4 - d.min(), loop)


def saturate(x, drive_db=6.0, asym=0.08):
    """2x oversampled soft tape curve, level compensated for small signals."""
    C = SR * 20
    if len(x) > C + 256:  # chunked with overlap to stay small in memory
        o = np.empty_like(x)
        for i in range(0, len(x), C):
            a = max(0, i - 128)
            o[i:i + C] = saturate(x[a:i + C + 128], drive_db, asym)[i - a:i - a + min(C, len(x) - i)]
        return o
    g = db(drive_db)
    u = signal.resample_poly(x, 2, 1, axis=0)
    y = (np.tanh(u * g + asym) - np.tanh(asym)) / g / (1 - np.tanh(asym) ** 2)
    return signal.resample_poly(y, 1, 2, axis=0)[:len(x)]


def tape(x, drive=5, wow_cents=3, wow_rate=0.6, flutter=0.8, hiss=-68, hi=13000, lo=35, seed=0, loop=False, dropouts=0):
    rng = np.random.default_rng(seed + 100)
    x = wow(x, wow_cents, wow_rate, flutter, seed, loop)
    pad = min(len(x), SR // 4)
    if loop:
        x = saturate(np.concatenate([x[-pad:], x, x[:pad]]), drive)[pad:-pad]
    else:
        x = saturate(x, drive)
    x = eq(x, [('pk', 85, 1.5, 0.8), ('lp', hi, 0, 0.6), ('hp', lo)], loop)
    if dropouts:
        g = np.ones(len(x))
        for _ in range(dropouts):
            p, w = rng.integers(0, len(x) - SR), sec(rng.uniform(0.05, 0.22))
            g[p:p + w] *= 1 - rng.uniform(0.4, 0.9) * np.hanning(w)
        x = x * g[:, None]
    if hiss > -120:
        x = x + db(hiss) * np.stack([noise(len(x), rng, 400, 12000, 1.0) for _ in range(2)], 1)
    return x


def vinyl(n, rng, crackle=6.0, level=-52):
    """Loopable crackle + rumble, stereo."""
    y = np.stack([noise(n, rng, 200, 9000, -1.5) for _ in range(2)], 1) * db(level - 14)
    for _ in range(int(n / SR * crackle)):
        p = rng.integers(0, n)
        w = rng.integers(8, 60)
        g = db(level) * rng.lognormal(0.3, 0.9)
        c = rng.standard_normal(w) * np.exp(-np.arange(w) / (w / 4)) * g
        idx = (p + np.arange(w)) % n
        y[idx, 0] += c * rng.uniform(0.4, 1)
        y[idx, 1] += c * rng.uniform(0.4, 1)
    return y


def speaker(x, lo=280, hi=4800, drive=8, loop=False):
    """Small ceiling / TV speaker."""
    y = eq(x, [('hp', lo), ('hp', lo * 0.8), ('pk', 1700, 4, 0.9), ('pk', 850, -3, 1.2)], loop)
    return eq(saturate(y, drive), [('lp', hi), ('lp', hi * 1.15)], loop)


def stretch(x, n_out, win=0.35, seed=0, loop=True):
    """Extreme time stretch with random phases (spectral smear). Output is circular."""
    rng = np.random.default_rng(seed)
    x = st(x)
    W = sec(win) // 2 * 2
    hop = W // 4
    F = int(np.ceil(n_out / hop))
    w = np.hanning(W + 1)[:-1]
    out = np.zeros((F * hop + W, 2))
    for i in range(F):
        c = int(i / F * len(x))
        seg = x[np.arange(c, c + W) % len(x)] * w[:, None]
        X = np.abs(rfft(seg, axis=0))
        y = irfft(X * np.exp(1j * TAU * rng.random(X.shape)), W, axis=0) * w[:, None]
        out[i * hop:i * hop + W] += y
    out[:W] += out[F * hop:]
    out = out[:F * hop]
    if len(out) != n_out:  # resample circularly to the exact length
        out = signal.resample(out, n_out, axis=0)
    return out / (np.sqrt((out ** 2).mean()) + 1e-12)


# ------------------------------------------------------------------ dynamics
@njit(cache=True, fastmath=True)
def _comp_gain(level_db, thr, ratio, knee, att, rel):
    n = len(level_db)
    g = np.empty(n)
    s = 0.0
    for i in range(n):
        o = level_db[i] - thr
        if o <= -knee / 2:
            r = 0.0
        elif o >= knee / 2:
            r = o * (1 / ratio - 1)
        else:
            r = (1 / ratio - 1) * (o + knee / 2) ** 2 / (2 * knee)
        s = r + (s - r) * (att if r < s else rel)
        g[i] = s
    return g


def compress(x, thr=-18, ratio=2.0, att=0.02, rel=0.2, knee=6, loop=False, side=None, sc_hp=90):
    x = st(x)
    k = st(side) if side is not None else x
    pre = min(len(x), 2 * SR) if loop else 0
    kk = np.concatenate([k[-pre:], k]) if pre else k
    kk = eq(kk, [('hp', sc_hp)])
    lev = 10 * np.log10(signal.lfilter([1 - np.exp(-1 / 240)], [1, -np.exp(-1 / 240)], (kk ** 2).mean(1)) + 1e-10)
    g = _comp_gain(lev, thr, ratio, knee, np.exp(-1 / (att * SR)), np.exp(-1 / (rel * SR)))[pre:]
    return (x * (10 ** (g / 20))[:, None]).astype(x.dtype)


@njit(cache=True, fastmath=True)
def _hold_min(g, W):
    """Sliding forward minimum over W samples."""
    n = len(g)
    out = np.empty(n)
    dq = np.empty(n, np.int64)
    h = t = 0
    for i in range(n - 1, -1, -1):
        while t > h and g[dq[t - 1]] >= g[i]:
            t -= 1
        dq[t] = i
        t += 1
        while dq[h] > i + W:
            h += 1
        out[i] = g[dq[h]]
    return out


def true_peak(x):
    m = 0.0
    for i in range(0, len(x), SR * 20):
        m = max(m, np.abs(signal.resample_poly(x[max(0, i - 64):i + SR * 20 + 64], 4, 1, axis=0)).max())
    return m


def limiter(x, ceil_db=-1.0, look=0.004, rel=0.09, loop=False):
    x = st(x)
    pre = min(len(x), SR) if loop else 0
    y = np.concatenate([x[-pre:], x, x[:pre]]) if pre else x
    pk = np.empty(len(y))
    C = SR * 10
    for i in range(0, len(y), C):  # chunked 4x peak detector
        a = max(0, i - 64)
        u = np.abs(signal.resample_poly(y[a:i + C + 64], 4, 1, axis=0)).max(1).reshape(-1, 4).max(1)
        pk[i:i + C] = u[i - a:i - a + min(C, len(y) - i)]
    c = db(ceil_db)
    g = np.minimum(1.0, c / np.maximum(pk, 1e-9))
    W = sec(look)
    g = _hold_min(g, W)
    a = np.exp(-1 / (rel * SR))
    g = _release(g, a)
    # the window looks forward W samples, so a box average over the same span is safe
    cs = np.cumsum(np.concatenate([np.full(W, g[0]), g]))
    g = np.minimum((cs[W:] - cs[:-W]) / W, 1)
    y = (y * g[:, None]).astype(x.dtype)
    return y[pre:len(y) - pre] if pre else y


@njit(cache=True, fastmath=True)
def _release(g, a):
    o = np.empty(len(g))
    s = 1.0
    for i in range(len(g)):
        s = min(g[i], 1 - (1 - s) * a)
        o[i] = s
    return o


# ------------------------------------------------------------------ loudness (BS.1770)
_K = None


def kweight(x):
    global _K
    if _K is None:
        _K = np.array([[1.53512485958697, -2.69169618940638, 1.19839281085285, 1, -1.69065929318241, 0.73248077421585],
                       [1, -2, 1, 1, -1.99004745483398, 0.99007225036621]])
    return signal.sosfilt(_K, st(x), axis=0)


def lufs(x):
    """Integrated gated loudness."""
    y = np.concatenate([(kweight(x[max(0, i - 4800):i + SR * 30]) ** 2)[min(i, 4800):].sum(1) for i in range(0, len(x), SR * 30)])
    W, H = int(0.4 * SR), int(0.1 * SR)
    if len(y) < W:
        y = np.concatenate([y, np.zeros(W - len(y))])
    cs = np.concatenate([[0], np.cumsum(y)])
    s = np.arange(0, len(y) - W + 1, H)
    p = (cs[s + W] - cs[s]) / W + 1e-12
    l = -0.691 + 10 * np.log10(p)
    p1 = p[l > -70]
    if not len(p1):
        return -99.0
    r = -0.691 + 10 * np.log10(p1.mean()) - 10
    return float(-0.691 + 10 * np.log10(p1[-0.691 + 10 * np.log10(p1) > r].mean()))


def tonal_curve(x, amount=.6, tilt=-3.8, cap=6.0, lo=45):
    """Mastering match EQ: how far the 1/2-octave balance is from a typical record (flat vs pink to 1 kHz, then tilt dB/oct).
    Returns (freqs, gain_db) smoothed over an octave and capped."""
    m = st(x).mean(1)
    W = 1 << 15
    w = np.hanning(W)
    P = np.zeros(W // 2 + 1)
    m = np.pad(m, (0, max(0, W - len(m))))
    for i in range(0, len(m) - W + 1, W // 2):
        P += np.abs(rfft(m[i:i + W] * w)) ** 2
    fr = rfftfreq(W, 1 / SR)
    c = 1000 * 2.0 ** (np.arange(-13, 13) / 3)
    v = 10 * np.log10(np.array([P[(fr >= f * 2 ** (-1 / 4)) & (fr < f * 2 ** (1 / 4))].sum() for f in c]) + 1e-12)
    ref = np.where(c > 1000, tilt * np.log2(np.maximum(c, 1000) / 1000), 0.0)
    d = ref - v
    d -= np.average(d, weights=((c > 150) & (c < 5000)) + 1e-3)
    d = np.convolve(np.pad(d, 2, mode='edge'), [.12, .22, .32, .22, .12], 'valid')
    g = np.clip(d * amount, -cap, cap)
    g[c < lo] = np.minimum(g[c < lo], 0)
    return c, g


def apply_curve(x, curve, loop=False):
    x = st(x)
    n = len(x) if loop else next_fast_len(len(x) + SR)
    x = x.astype(np.float32)
    fr = rfftfreq(n, 1 / SR)
    g = db(np.interp(np.log2(np.maximum(fr, 5)), np.log2(curve[0]), curve[1])).astype(np.float32)
    return irfft(rfft(x, n, axis=0) * g[:, None], n, axis=0)[:len(x)]
