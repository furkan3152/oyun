"""Voice post: clean-up, loudness and the wet chains. Everything is deterministic (noise is seeded from the line id) and adds no latency,
so the mouth envelope measured on the dry voice still fits the wet file."""
import zlib
import numpy as np, scipy.signal as ss

def _sos(x, sr, kind, f, order=2): return ss.sosfilt(ss.butter(order, np.minimum(np.asarray(f) / (sr / 2), .98), kind, output="sos"), x)
def hp(x, sr, f, o=2): return _sos(x, sr, "high", f, o)
def lp(x, sr, f, o=2): return _sos(x, sr, "low", f, o)
def peak(x, sr, f, q, db):
    a = 10 ** (db / 40); w = 2 * np.pi * f / sr; al = np.sin(w) / (2 * q); c = np.cos(w); return ss.lfilter(np.array([1 + al * a, -2 * c, 1 - al * a]) / (1 + al / a), np.array([1 + al / a, -2 * c, 1 - al / a]) / (1 + al / a), x)
def sat(x, drive, bias=0.0):
    p = np.abs(x).max() + 1e-9; y = np.tanh(drive * (x / p + bias)) - np.tanh(drive * bias); return y / (np.abs(y).max() + 1e-9) * p
def rms_env(x, sr, attack, release):
    p = ss.resample_poly(x ** 2, 1, 48); k = sr / 48; a, r = np.exp(-1 / (attack * k)), np.exp(-1 / (release * k)); e = np.empty_like(p); s = 0.0
    for i, v in enumerate(np.maximum(p, 0)): s = (a if v > s else r) * s + (1 - (a if v > s else r)) * v; e[i] = s
    return np.sqrt(np.interp(np.arange(len(x)) / 48, np.arange(len(e)), e))
def comp(x, sr, thr, ratio, attack=.005, release=.12):
    """thr in dB relative to the loudest moment, so it behaves the same for whispers and shouts."""
    e = 20 * np.log10(rms_env(x, sr, attack, release) + 1e-7); over = np.maximum(0, e - (e.max() + thr)); return x * 10 ** (-over * (1 - 1 / ratio) / 20)
def warp(x, sr, wow=.0, flutter=.0, rate=1.0, rng=None):
    """Tape speed error. Integrates to zero drift, so length and lip timing hold."""
    t = np.arange(len(x)) / sr; p = rng.uniform(0, 6.28, 3)
    d = wow * (np.sin(2 * np.pi * .7 * t + p[0]) - np.sin(p[0])) / 4.4 + flutter * (np.sin(2 * np.pi * 7.3 * t + p[1]) - np.sin(p[1])) / 45.9; return np.interp(np.arange(len(x)) * rate + d * sr, np.arange(len(x)), x)
def crush(x, sr, to, bits):
    """Cheap converter: low sample rate with its own anti-alias filter, then rounding."""
    y = ss.resample_poly(lp(x, sr, to * .45, 6), 1, sr // to); p = np.abs(y).max() + 1e-9; q = 2 ** (bits - 1); return np.repeat(np.round(y / p * q) / q * p, sr // to)[:len(x)]
def room(x, sr, seconds, wet, rng, bright=5000, pre=.004):
    n = int(seconds * sr); ir = rng.normal(size=n) * np.exp(-6.9 * np.arange(n) / n); ir = lp(ir, sr, bright); ir /= np.sqrt((ir ** 2).sum()); d = int(pre * sr); y = np.pad(x, (0, n)); w = ss.fftconvolve(x, ir)[:len(y) - d]; y[d:d + len(w)] += wet * w; return y
def hiss(n, sr, db, rng, lo=300, hi=9000): return hp(lp(rng.normal(size=n), sr, hi), sr, lo) * 10 ** (db / 20)
def level(x): a = np.abs(x); return np.sqrt((x[a > a.max() * .05] ** 2).mean()) if len(x) and a.max() > 0 else 1e-6

def phone(x, sr, r):
    y = hp(lp(comp(x, sr, -18, 3), sr, 3500, 6), sr, 280, 4); y = sat(peak(y, sr, 1700, .9, 4), 1.6); y = crush(y, sr, 8000, 10); return lp(y, sr, 3700, 4) + hiss(len(y), sr, -58, r, 300, 3400)
def voicemail(x, sr, r): y = phone(room(x, sr, .28, .10, r), sr, r); return y * (1 - .05 * (1 + np.sin(2 * np.pi * 11 * np.arange(len(y)) / sr + 1)) / 2)
def badline(x, sr, r):
    y = phone(x, sr, r); g = np.ones(len(y))
    for _ in range(int(len(y) / sr * 1.2)): a = r.integers(0, max(1, len(y) - 4000)); g[a:a + r.integers(700, 1900)] = .18
    return y * lp(g, sr, 90, 1) + hiss(len(y), sr, -44, r, 200, 1800)
def vhs(x, sr, r): y = warp(x, sr, .0045, .0016, rng=r); y = sat(comp(lp(hp(y, sr, 90), sr, 9000, 4), sr, -14, 2.5), 1.5, .06); y = peak(y, sr, 2600, .8, 2.5); return y + hiss(len(y), sr, -50 + 20 * np.log10(level(y) / .1), r, 900, 9500)
def handmic(x, sr, r): y = peak(peak(hp(x, sr, 130), sr, 3200, 1, 4), sr, 240, .8, 2); y = sat(comp(y, sr, -16, 4), 1.7); return room(y, sr, 1.1, .16, r, 3800, .045)
def pa(x, sr, r): y = hp(lp(comp(x, sr, -18, 4), sr, 4600, 4), sr, 320, 3); y = sat(peak(peak(y, sr, 1300, 1.2, 5), sr, 2900, 2, 3), 2.2); return y + hiss(len(y), sr, -52 + 20 * np.log10(level(y) / .1), r, 400, 4000)
def doll(x, sr, r): y = hp(lp(x, sr, 5200, 4), sr, 520, 4); y = sat(peak(peak(y, sr, 1150, 3, 6), sr, 3100, 3, 5), 2.4); return lp(crush(y, sr, 12000, 8), sr, 5600, 4)
def doll_worn(x, sr, r): return warp(doll(x, sr, r), sr, .016, .003, rng=r)
def tiny(x, sr, r): y = hp(lp(x, sr, 7200, 4), sr, 420, 3); return sat(peak(y, sr, 2300, 1.5, 4), 1.8)
def laptop(x, sr, r): return tiny(comp(x, sr, -16, 3), sr, r)
def television(x, sr, r): y = hp(lp(x, sr, 8500, 3), sr, 190, 2); return room(sat(peak(y, sr, 900, 1, 2.5), 1.3), sr, .35, .14, r, 5000)
def bodycam(x, sr, r): y = hp(lp(room(x, sr, .4, .22, r, 3500, .006), sr, 6500, 4), sr, 170, 2); y = sat(comp(y, sr, -20, 5, .003, .25), 1.4); return lp(crush(y, sr, 16000, 11), sr, 7400, 6) + hiss(len(y), sr, -54, r, 150, 5000)
def camcorder(x, sr, r): y = hp(lp(room(x, sr, .3, .18, r, 4500), sr, 7800, 4), sr, 140, 2); return comp(peak(y, sr, 3000, 1, 3), sr, -20, 4, .003, .3) + hiss(len(x) + int(.3 * sr), sr, -50, r, 200, 8000)
def foam(x, sr, r): y = peak(peak(lp(x, sr, 1500, 2), sr, 210, 1.4, 6), sr, 520, 2.5, 5) + .10 * hp(lp(x, sr, 5000), sr, 1800); return room(y, sr, .06, .5, r, 1800, .001)
def through_foam(x, sr, r): return lp(room(x, sr, .9, .3, r, 1500, .02), sr, 900, 2) + .05 * hp(x_pad(x, int(.9 * sr)), sr, 1500)
def x_pad(x, n): return np.pad(x, (0, n))
def door(x, sr, r): return room(peak(lp(hp(x, sr, 110), sr, 1500, 1), sr, 330, 1, 3), sr, .45, .16, r, 1600, .008)
def lid(x, sr, r): return room(lp(hp(x, sr, 120), sr, 950, 2), sr, .5, .2, r, 1100, .01) + .03 * x_pad(hp(x, sr, 2500), int(.5 * sr))
def glass(x, sr, r): return peak(peak(lp(hp(x, sr, 160), sr, 1100, 1), sr, 620, 2, 5), sr, 1500, 3, 3)
def plush(x, sr, r): return lp(peak(x, sr, 280, 1, 3), sr, 1400, 1)
def walkie(x, sr, r):
    y = hp(lp(comp(x, sr, -20, 6), sr, 2900, 5), sr, 420, 4); y = sat(peak(y, sr, 1500, 1.3, 5), 3); n = int(.07 * sr); s = hiss(n, sr, -24, r, 500, 3000) * np.hanning(n) ** .3; y = y + hiss(len(y), sr, -46, r, 500, 3000); return np.concatenate([y, s])
def film(x, sr, r): y = warp(x, sr, .008, .002, rng=r); y = sat(comp(hp(lp(y, sr, 5600, 4), sr, 180), sr, -15, 3), 2); y = y + hiss(len(y), sr, -48, r, 300, 5000); k = np.zeros(len(y)); k[r.integers(0, len(y), int(len(y) / sr * 9))] = r.normal(size=int(len(y) / sr * 9)) * .12; return y + lp(k, sr, 5000)
def ear(x, sr, r): return comp(peak(peak(hp(x, sr, 70), sr, 180, .9, 3), sr, 6500, .8, 2.5), sr, -12, 2.5)
CHAINS = {k: v for k, v in list(globals().items()) if callable(v) and k in "phone voicemail badline vhs handmic pa doll doll_worn tiny laptop television bodycam camcorder foam through_foam door lid glass plush walkie film ear".split()}

def clean(x, sr, depth=14.0):
    """Turns down steady room tone and whistles between and under the words. The noise print is each band's quiet floor, so clean takes pass through unchanged."""
    if len(x) < sr // 2: return x
    f, t, z = ss.stft(x, sr, nperseg=2048, noverlap=1536); p = np.abs(z); n = np.percentile(p, 12, axis=1, keepdims=True) * 1.6
    from scipy.ndimage import uniform_filter
    g = np.clip((uniform_filter(p, (3, 3)) / (n * 2 + 1e-9) - .5) / 1.5, 0, 1); lo = 10 ** (-depth / 20); y = ss.istft(z * (lo + (1 - lo) * uniform_filter(g, (3, 3))), sr, nperseg=2048, noverlap=1536)[1]; return np.pad(y, (0, max(0, len(x) - len(y))))[:len(x)]
def unvoice(x, sr, seed=1):
    """Speech -> whisper: keeps the shape of the mouth (smoothed spectrum, frame by frame) and replaces the buzz of the vocal cords with breath."""
    n, h = 2048, 256; f, t, z = ss.stft(x, sr, nperseg=n, noverlap=n - h); m = np.log(np.abs(z) + 1e-7); c = np.fft.irfft(m, axis=0); q = int(sr * .0024); w = np.zeros(c.shape[0]); w[:q] = 1; w[q:2 * q] = np.cos(np.linspace(0, np.pi / 2, q)) ** 2; w[-1:0:-1] = np.maximum(w[-1:0:-1], w[1:]); e = np.exp(np.fft.rfft(c * w[:, None], axis=0).real)
    noise = np.random.default_rng(seed).normal(size=len(x) + 2 * n); e = e[:, :ss.stft(x, sr, nperseg=n, noverlap=n - h)[2].shape[1]]; k = ss.stft(noise, sr, nperseg=n, noverlap=n - h)[2][:, :e.shape[1]]
    tilt = np.interp(f, [0, 250, 600, 1500, 3500, 6000, 24000], [.03, .08, .45, 1, 1.3, .55, .4])[:, None]; y = ss.istft(k / np.sqrt((np.abs(k) ** 2).mean()) * e * tilt, sr, nperseg=n, noverlap=n - h)[1][:len(x)]; y = np.pad(y, (0, len(x) - len(y)))
    return y * level(x) / (level(y) + 1e-9)
def veil(x, sr, air=.6):
    """Half voice: most of the tone turned down, the same words in breath laid over it. For reference takes only: the model then speaks this way by itself."""
    y = unvoice(x, sr); return (1 - air) * x + air * 1.3 * y
def trim(x, sr, lead=.03, tail=.09, floor=-38, cut=False):
    n = int(.01 * sr); f = x[:len(x) // n * n].reshape(-1, n); db = 10 * np.log10((hp(f.ravel(), sr, 90).reshape(-1, n) ** 2).mean(1) + 1e-12); on = np.flatnonzero(db > np.percentile(db, 97) + floor)
    if not len(on): return x
    while len(on) > 20: # the model sometimes opens with a stray click or closes with one, set apart by silence
        g = np.diff(on)
        if on[-1] and (g[:8] > 12).any() and on[int(np.argmax(g > 12))] - on[0] < 8: on = on[int(np.argmax(g > 12)) + 1:]
        elif (g[-6:] > 25).any() and on[-1] - on[len(on) - int(np.argmax(g[::-1] > 25)) - 1] < 6: on = on[:len(on) - int(np.argmax(g[::-1] > 25)) - 1]
        else: break
    a, b = max(0, on[0] * n - int(lead * sr)), min(len(x), (on[-1] + 1) * n + (0 if cut else int(tail * sr))); y = x[a:b].copy()
    i, o = min(len(y) // 4, int(.008 * sr)), min(len(y) // 4, int((.012 if cut else .06) * sr)); y[:i] *= np.linspace(0, 1, i); y[-o:] *= np.linspace(1, 0, o) ** 1.5; return y
def edge(x, sr):
    """How loud a raw take is in its very first moment, in dB under its loud parts. Near 0: the model came in too late and the word has lost its head."""
    n = int(.01 * sr); f = x[:len(x) // n * n].reshape(-1, n); db = 10 * np.log10((f ** 2).mean(1) + 1e-12); return round(float(db[0] - np.percentile(db, 95)), 1)
def lufs(x, sr):
    """BS.1770 gated loudness; for clips under 0.4 s the whole clip is one block."""
    y = ss.lfilter([1.53512485958697, -2.69169618940638, 1.19839281085285], [1, -1.69065929318241, .73248077421585], x); y = ss.lfilter([1, -2, 1], [1, -1.99004745483398, .99007225036621], y); n, h = int(.4 * sr), int(.1 * sr)
    p = np.array([(y[i:i + n] ** 2).mean() for i in range(0, max(1, len(y) - n + 1), h)]) + 1e-12; l = -.691 + 10 * np.log10(p); g = p[l > -70]
    if not len(g): return -70.0
    g2 = g[-.691 + 10 * np.log10(g) > -.691 + 10 * np.log10(g.mean()) - 10]; return float(-.691 + 10 * np.log10((g2 if len(g2) else g).mean()))
def loud(x, sr, target, ceiling=-1.5):
    y = x * 10 ** ((target - lufs(x, sr)) / 20); c = 10 ** (ceiling / 20)
    if np.abs(y).max() > c: # look-ahead limiter instead of turning a shout down
        n = int(.004 * sr); need = np.minimum(1, c / (np.abs(y) + 1e-9)); from scipy.ndimage import minimum_filter1d, uniform_filter1d; y = y * uniform_filter1d(minimum_filter1d(need, 2 * n + 1), n); y = np.clip(y, -c, c)
    return y
def wet(x, sr, chain, key):
    r = np.random.default_rng(zlib.crc32(key.encode())); y = np.asarray(x, dtype=np.float64); y = y * .1 / (level(y) + 1e-9) if chain else y # same drive and hiss whatever the take's level
    for c in chain: y = CHAINS[c](y, sr, r)
    if chain: n = min(int(.025 * sr), len(y) // 4); y[:n] *= np.linspace(0, 1, n) ** 2; y[-n:] *= np.linspace(1, 0, n) ** 2 # the hiss of a line comes and goes softly
    return y
def mouth(x, sr, fps=30):
    """One digit 0-9 per frame: how open the mouth is. Voice band only, relative to this clip, slightly early and quick to open."""
    y = hp(lp(np.asarray(x, dtype=np.float64), sr, 3200), sr, 220); n = sr // fps; k = int(np.ceil(len(y) / n)); y = np.pad(y, (0, k * n - len(y))); e = np.sqrt((y.reshape(k, n) ** 2).mean(1)); e = e / (np.percentile(e, 95) + 1e-9)
    e = np.clip((e - .06) / .94, 0, 1) ** .7; e = np.maximum(e, np.append(e[1:], 0) * .55); return "".join(str(int(round(v * 9))) for v in e)
