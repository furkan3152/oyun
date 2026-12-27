"""Cuts the raw material of a voice into syllables and finds the pulses of the vocal cords in it.

Sources, best first: tools/voices/bank (a tongue that does not exist), tools/tts/refs, and the finished takes of the old recordings in $VOICE_TAKES if they are
there. Everything found is kept in tools/voices/cache (not needed by the game, can be deleted)."""
import glob, hashlib, json, os, sys
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, os.path.join(os.path.dirname(HERE), "tts"))
import numpy as np, scipy.signal as ss, soundfile as sf
import post
SR = 48000; H = SR // 200 # one frame = 5 ms
BANK = os.path.join(HERE, "bank"); REFS = os.path.join(os.path.dirname(HERE), "tts", "refs"); CACHE = os.environ.get("VOICE_CACHE", os.path.join(HERE, "cache"))

def pulses(x, lo, hi, whisper=False):
    """Pitch marks: one per closing of the vocal cords, one every 5 ms where there is no voice."""
    import parselmouth; from parselmouth.praat import call
    s = parselmouth.Sound(x, SR); p = s.to_pitch_ac(time_step=.005, pitch_floor=lo, pitch_ceiling=hi, voicing_threshold=.42, octave_jump_cost=.6); pp = call([s, p], "To PointProcess (cc)")
    t = np.array([call(pp, "Get time from index", i + 1) for i in range(call(pp, "Get number of points"))]) * SR; t = np.round(t).astype(int); t = t[(t > 0) & (t < len(x))]
    if whisper and len(t) * 1. / max(1, len(x)) * SR < 55: t = t[:0] # chance pulses in pure breath would only buzz
    f = p.selected_array["frequency"]; ft = p.xs(); out, voiced = [], []; prev = 0; gap = 1.45 * SR / lo
    for a in list(t) + [len(x)]:
        if a - prev > min(gap, .021 * SR): n = max(1, int(round((a - prev) / H))); q = np.linspace(prev, a, n + 1)[1:-1]; out += list(q); voiced += [0] * len(q)
        if a < len(x): out.append(a); voiced.append(1)
        prev = a
    n = len(x) // H; e = np.interp((np.arange(n) + .5) * H / SR, ft, np.where(f > 0, 1., 0.)); g = np.where(f > 0, f, np.nan); ok = ~np.isnan(g); pitch = np.interp((np.arange(n) + .5) * H / SR, ft[ok], g[ok]) if ok.sum() > 3 else np.full(n, 0.)
    return np.array(out, int), np.array(voiced, np.int8), np.where(e > .5, pitch, 0)

def cut(x, f0, whisper):
    """Syllables as (start, peak, end) in samples, plus loudness, pitch, whether they open or close a breath."""
    n = len(x) // H; band = post.hp(post.lp(x, SR, 2600), SR, 300 if not whisper else 400); e = np.sqrt((band[:n * H].reshape(n, H) ** 2).mean(1)); full = np.sqrt((x[:n * H].reshape(n, H) ** 2).mean(1))
    k = np.hanning(13 if not whisper else 17); d = 20 * np.log10(np.convolve(e, k / k.sum(), "same") + 1e-6); w = 20 * np.log10(np.convolve(full, np.hanning(5) / np.hanning(5).sum(), "same") + 1e-6); top = np.percentile(d, 95)
    peaks, _ = ss.find_peaks(d, height=top - 24, prominence=2.2, distance=16); talk = w > np.percentile(w, 96) - 36; U = []
    if len(peaks) == 0: return U
    for i, p in enumerate(peaks):
        l = peaks[i - 1] if i else 0; r = peaks[i + 1] if i + 1 < len(peaks) else n - 1
        a = l + int(np.argmin(d[l:p + 1])); b = p + int(np.argmin(d[p:r + 1])); q = p; first = i == 0; last = i + 1 == len(peaks)
        while q > a and talk[q - 1:q + 1].any() or q > a and talk[max(a, q - 9):q].any(): q -= 1
        if q > a + 1: a = max(a, q - 2); first = True
        q = p
        while q < b and (talk[q:q + 2].any() or talk[q:min(b, q + 9)].any()): q += 1
        if q < b - 1: b = min(b, q + 3); last = True
        if b - a < 14 or b - a > 110: continue
        v = f0[a:b]; v = v[v > 0]
        if not whisper and len(v) < 5: continue
        U.append({"a": int(a * H), "n": int(p * H), "b": int(min(len(x), b * H)), "db": float(20 * np.log10(np.sqrt((full[max(a, p - 5):p + 6] ** 2).mean()) + 1e-6)), "f0": float(np.median(v)) if len(v) else 0., "first": bool(first), "last": bool(last)})
    for i, u in enumerate(U): u["i"] = i
    return U

def load(voice, register, rng, takes=(), bank=True):
    """All the material one register of one voice has. rng = (lowest, highest) pitch in Hz."""
    k = f"{voice}_{register}"; S = []; whisper = register == "whisper"
    files = [(p, 0) for p in sorted(glob.glob(os.path.join(BANK, f"{k}_[0-9]*.ogg")))] if bank else []
    nonsense = sum(sf.info(p).duration for p, _ in files); files += [(os.path.join(REFS, k + ".wav"), 1)] if nonsense < 9 else []; files += [(p, 1) for p in takes] if nonsense < 6 else [] # words are used only while there is nothing better
    for p, words in files:
        if not os.path.exists(p): continue
        key = hashlib.sha1(open(p, "rb").read() + repr((rng, whisper, open(__file__, "rb").read())).encode()).hexdigest()[:20]; c = os.path.join(CACHE, key + ".npz")
        if os.path.exists(c): z = np.load(c, allow_pickle=True); x, m, v, f, u = z["x"], z["m"], z["v"], z["f"], json.loads(str(z["u"]))
        else:
            x, sr = sf.read(p); assert sr == SR; x = x.mean(1) if x.ndim > 1 else x; x = post.hp(x, SR, 50); x = x * .1 / (post.level(x) + 1e-9); m, v, f = pulses(x, *rng, whisper); u = cut(x, f, whisper)
            os.makedirs(CACHE, exist_ok=True); np.savez_compressed(c, x=x.astype(np.float32), m=m, v=v, f=f, u=json.dumps(u))
        S.append({"x": x.astype(np.float64), "m": m, "v": v, "f": f, "u": u, "words": words, "file": os.path.basename(p)})
    return S
