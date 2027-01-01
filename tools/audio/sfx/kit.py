"""Registry, CC0 source loader and mastering for the SFX set."""
import os, glob, numpy as np, soundfile as sf, scipy.signal as sg, subprocess, functools
from dsp import *
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", ".."))
OUT = os.path.join(ROOT, "game", "Assets", "Audio")
CACHE = os.environ.get("OW_SFX_CACHE", "/tmp/claude-0/s/282951432626/scratchpad/sfx/oga")

# loudness classes: (measure, target LUFS, true peak ceiling dB, max limiter reduction dB)
CLS = {
    "step":     ("m", -27, -3), "stepsoft": ("m", -31, -3), "foley":   ("m", -27, -3), "prop": ("m", -23, -2),
    "impact":   ("m", -17, -1.2), "enemy":  ("m", -20, -1.5), "scare":  ("m", -14, -1.2), "sting": ("m", -13, -1.2),
    "ui":       ("m", -26, -3), "device":   ("m", -24, -3), "human":   ("m", -25, -3),
    "machine":  ("i", -25, -2), "quietloop": ("i", -32, -3), "loop":    ("i", -27, -2), "crowd": ("i", -21, -1.5),
    "crowd1":   ("m", -17, -1.2), "climax": ("m", -9.5, -1.2),          # climax: once in a night
    "amb":      ("i", -33, -3), "mind":     ("i", -29, -3)}
REG = {}
def sfx(name, n=1, cls="prop", dim="3D", dist=18, desc="", src=(), sub="SFX", group=""):
    def deco(f):
        REG[name] = dict(name=name, n=n, cls=cls, dim=dim, dist=dist, desc=desc, loop=False, fn=f, sub=sub, src=src, group=group or f.__module__); return f
    return deco
def loop(name, n=1, cls="loop", dim="3D", dist=18, desc="", src=(), sub="SFX", group=""):
    def deco(f):
        REG[name] = dict(name=name, n=n, cls=cls, dim=dim, dist=dist, desc=desc, loop=True, fn=f, sub=sub, src=src, group=group or f.__module__); return f
    return deco

# ---------------------------------------------------------------- sources
USED = {}
def _find(key, pat):
    c = []
    for d, _, fs in os.walk(os.path.join(CACHE, key)):
        if "MACOSX" in d: continue
        for f in fs:
            if f.startswith(".") or not f.lower().endswith((".wav", ".flac", ".ogg", ".mp3")): continue
            if pat.lower() in os.path.join(d, f).lower(): c.append(os.path.join(d, f))
    if not c: raise FileNotFoundError(f"{key}/{pat}")
    pref = {".wav": 0, ".flac": 0, ".ogg": 1, ".mp3": 2}
    return sorted(c, key=lambda p: (len(os.path.basename(p)), pref[os.path.splitext(p)[1].lower()], p))[0]
@functools.lru_cache(maxsize=64)
def _load(p):
    try:
        x, sr = sf.read(p, always_2d=True)
    except Exception:
        raw = subprocess.run(["ffmpeg", "-v", "error", "-i", p, "-f", "f32le", "-ac", "2", "-ar", str(SR), "-"], capture_output=True).stdout
        x = np.frombuffer(raw, np.float32).reshape(-1, 2).astype(float); sr = SR
    if sr != SR:
        g = np.gcd(sr, SR); x = sg.resample_poly(x, SR // g, sr // g, axis=0)
    return x
def S(key, pat, a=0.0, b=None, st=False):
    """CC0 recording from the cache, 48 kHz, [a,b) seconds"""
    p = _find(key, pat); USED.setdefault(key, set()).add(os.path.basename(p)); x = _load(p); x = x[int(a * SR): None if b is None else int(b * SR)]
    return x.copy() if st and x.shape[1] == 2 else (stereo(x[:, 0]).copy() if st else x.mean(1))
def trim(x, thr=-45, pre=.002, post=.03):
    e = follow(x, 4); k = np.nonzero(e > e.max() * db(thr))[0]
    if not len(k): return x
    return x[max(0, k[0] - n_(pre)): min(len(x), k[-1] + n_(post))]
def hits(x, thr=-24, gap=.12, pre=.004, post=.5):
    """split a recording into single events by envelope onsets"""
    m = mono(x); e = follow(hp(m, 80), 5); t = e.max() * db(thr); on = e > t; out = []; i = 0; g = n_(gap); n = len(m)
    idx = np.nonzero(on)[0]
    if not len(idx): return []
    st = [idx[0]]; en = []
    for a, b in zip(idx[:-1], idx[1:]):
        if b - a > g: en.append(a); st.append(b)
    en.append(idx[-1])
    for k, (a, b) in enumerate(zip(st, en)):
        lim = st[k + 1] - n_(.006) if k + 1 < len(st) else n
        out.append(x[max(0, a - n_(pre)): min(lim, b + n_(post))])
    return out
def denoise(x, noise=None, red=12, N=2048, pct=12):
    """spectral gate: noise profile from a slice or a low percentile over time"""
    if x.ndim == 2: return np.stack([denoise(x[:, c], None if noise is None else mono(noise), red, N, pct) for c in range(2)], 1)
    L = len(x); y = np.pad(x, (N, N)); f, t, Z = sg.stft(y, SR, nperseg=N, noverlap=N * 3 // 4); A = np.abs(Z)
    if noise is not None: P = np.mean(np.abs(sg.stft(noise, SR, nperseg=N, noverlap=N * 3 // 4)[2]), 1, keepdims=True)
    else: P = np.percentile(A, pct, axis=1, keepdims=True)
    G = np.clip((A - 1.6 * P) / (A + 1e-12), db(-red), 1); from scipy.ndimage import uniform_filter
    G = uniform_filter(G, (3, 5)); return fit(sg.istft(Z * G, SR, nperseg=N, noverlap=N * 3 // 4)[1][N:], L)
def A(key, pat, a=0.0, b=None):
    """trimmed + normalised single event: leading dead air / hiss before the first real transient is removed"""
    x = trim(S(key, pat, a, b), -46); e = follow(x, 5); k = int(np.argmax(e > e.max() * db(-24)))
    return norm(fades(x[max(0, k - n_(.006)):], .002, .01))
def pick(lst, i): return lst[i % len(lst)]
def vary(x, r, semi=1.2, tone=2.5):
    """cheap round robin: resample + tilt"""
    y = pitch(x, r.uniform(-semi, semi)); return hshelf(y, 3500, r.uniform(-tone, tone))

# ---------------------------------------------------------------- mastering
def master(x, e, name=""):
    meas, tgt, ceil = CLS[e["cls"]][:3]
    x = np.nan_to_num(np.asarray(x, float))
    if e["dim"] == "3D" and x.ndim == 2: x = mono(x)          # positional sounds are always mono
    if e["loop"]:
        x = loop_fx(x, dcblock); g = tgt - lufs_i(np.concatenate([x, x[:n_(1)]]))
        x = x * db(g); pk = np.max(np.abs(x)); red = 20 * np.log10(pk / db(ceil)) if pk > 0 else 0
        if red > 0: x = loop_fx(x, lambda q: limit(q, ceil))
        return x
    x = dcblock(np.concatenate([x, np.zeros((n_(.01),) + x.shape[1:])])); m = np.abs(x) if x.ndim == 1 else np.abs(x).max(1)
    k = np.nonzero(m > m.max() * db(-56))[0]; x = x[max(0, k[0] - n_(.0015)): k[-1] + n_(.015)]
    x = fades(x, .0012, min(.03, len(x) / SR * .3)); x = x * db(tgt - lufs_m(x))
    pk = tpeak(x); red = 20 * np.log10(pk / db(ceil)); mx = 14 if e["cls"] == "climax" else 8 if e["cls"] in ("impact", "scare", "sting") else 5
    if red > mx: x = x * db(mx - red)          # very peaky click: keep the transient, accept a lower loudness
    x = limit(x, ceil - .25, rel=.03)
    return fades(x, .0012, .004)
def files(e): return [e["name"]] if e["n"] == 1 else [f"{e['name']}_{i+1}" for i in range(e["n"])]
def save(name, x, sub):
    p = os.path.join(OUT, sub, name + ".ogg"); os.makedirs(os.path.dirname(p), exist_ok=True)
    x = x.astype(np.float32)
    with sf.SoundFile(p, "w", SR, 1 if x.ndim == 1 else 2, format="OGG", subtype="VORBIS", compression_level=.42) as f:
        for i in range(0, len(x), 24000): f.write(x[i:i + 24000])
    return p
TUNED = ("doll_note", "body_", "heart_", "phone_buzz", "jingle_", "keypad")          # the same thing again is right here: a melody, a heart, a motor
def twin(a, b):
    """how much two takes are one take, 0 to 1 (whatever the shift between them)"""
    a, b = (sg.resample_poly(mono(np.asarray(x, float)), 1, 8)[:12000] for x in (a, b)); return float(np.abs(sg.correlate(a, b, "full", "fft")).max() / (np.linalg.norm(a) * np.linalg.norm(b) + 1e-12))
def build(name):
    e = REG[name]; out = []; got = []
    for i, f in enumerate(files(e)):
        r = rng_for(f); x = e["fn"](r, i)
        if i and not e["loop"] and not name.startswith(TUNED) and max(twin(x, q) for q in got) > .9:          # nobody closes a door twice in the same way
            up = 1 if i % 2 else -1; x = hshelf(pitch(x, up * (.55 + .35 * (i // 2)) + r.uniform(-.1, .1)), 2800, -up * r.uniform(1.5, 2.8))
        got.append(x); x = master(x, e, f); out.append(save(f, x, e["sub"]))
    return out
