"""Close-up handling of recorded material, shared by m_kill, m_cars, m_hands, m_house and m_work: cut a piece out of a recording, clean it, move it to the
size of the thing in the picture and give it the movement of the hand in the scene."""
import functools, kit
from mat import *

def sfx(name, **k):
    """as in kit, with one thousandth of a second of air before the first hit: nothing here starts on a cut"""
    def reg(fn):
        def f(r, i): x = fn(r, i); z = np.zeros((n_(.001),) + x.shape[1:]); return np.concatenate([z, fades(x, .0005, 0) if x.ndim == 1 else x])
        return kit.sfx(name, **k)(functools.wraps(fn)(f))
    return reg
def cut(key, pat, a=0.0, b=None, semi=0.0, lo=None, hi=None, quiet=None, red=14, i=.003, o=.02, on=False):
    """[a,b) of a recording: hiss gate (quiet = a stretch of the same recording where nothing happens), pitch, band, fades, peak 1. on: begins with its loudest hit"""
    x = S(key, pat, a, b)
    if quiet: x = denoise(x, S(key, pat, *quiet), red)
    if semi: x = pitch(x, semi)
    if lo: x = hp(x, lo)
    if hi: x = lp(x, hi)
    if on: e = follow(x, 4); k = int(np.argmax(e)); w = np.nonzero(e[:k + 1] < .12 * e[k])[0]; x = x[max(0, (w[-1] if len(w) else 0) - n_(.002)):]
    return norm(fades(x, i, o))
def take(key, pat, times, i, dur, **k):
    """the i-th of several single events in one recording"""
    t = times[i % len(times)]; return cut(key, pat, t - .006, t + dur, **k)
def bell(sec, at=.4, p=1.0):
    """one movement of a hand: rises to `at` (0..1), falls back"""
    t = np.linspace(0, 1, n_(sec)); u = np.where(t < at, t / at, (1 - t) / (1 - at)); return (.5 - .5 * np.cos(np.pi * u)) ** p
def shape(x, env, even=60):
    """takes the recorded loudness out of a rubbing sound (window `even` ms) and gives it the movement `env` instead"""
    x = fit(x, len(env)); e = follow(x, even); return norm(x / (e + .08 * e.max()) * env)
CLOTH = {"heavy": ("red_foley2", "R18-14", ((.5, 2.3), (5.7, 9.3), (10.4, 12.8), (14.0, 16.3), (17.0, 18.9), (21.2, 22.3))), "coat": ("red_foley2", "R18-05", ((26.7, 27.5), (30.45, 31.3), (32.2, 33.3), (39.95, 40.75), (46.0, 47.05))),
         "canvas": ("red_foley1", "R17-26", ((2.4, 3.9), (4.2, 7.3), (7.5, 9.7), (10.5, 12.9), (14.2, 19.2))), "leather": ("red_foley1", "R12-62", ((2.0, 3.3), (7.1, 7.9), (12.0, 13.2), (14.2, 17.6)))}          # only where the cloth does not sing: a squeak reads as a voice
def rub(r, sec, env, src="heavy", semi=0.0, lo=120, hi=6000):
    """real cloth moving: pieces of a recording laid over each other in a new order and moved like `env`"""
    key, pat, w = CLOTH[src]; n = n_(sec * 2 ** (semi / 12) + .06); o = np.zeros(n); at, x = 0, n_(.09)
    while at < n:
        a, b = w[int(r.integers(len(w)))]; d = min(b - a, .55); a = r.uniform(a, b - d + 1e-3); g = shape(S(key, pat, a, a + d), np.ones(n_(d)), 90); f = np.ones(len(g)); q = np.sin(np.linspace(0, np.pi / 2, x)); f[:x] = q; f[-x:] = q[::-1]; g = (g * f)[:n - at]; o[at:at + len(g)] += g; at += n_(d) - x
    return shape(bp(pitch(o, semi) if semi else o, lo, hi, 1), env)
def fibre(r, sec, vel, twist=140, f=(900, 2300), rough=.6):
    """a twisted thread or a ribbon running through something: fine noise that follows the speed, and the twist of the yarn as a rattle"""
    n = n_(sec); v = np.clip(np.broadcast_to(np.asarray(vel, float), n), 0, None); z = r.standard_normal(n); ph = phase(twist * (.25 + v) * (1 + .1 * smooth_rand(sec, r, 40, -1, 1))); tw = 1 - rough + rough * np.maximum(0, np.sin(ph)) ** 3
    y = svf(z * tw, f[0] + (f[1] - f[0]) * v, 1.5, "bp") + .5 * svf(z * tw, 2.6 * (f[0] + (f[1] - f[0]) * v), 1.1, "bp"); return norm(y * v ** .8)
def wet(r, i, semi=0.0, hi=4200): return lp(pitch(A("water40", f"slime_{1 + i % 16:02d}"), semi), hi)
def P(x, at): return warp(x, 1 / at)          # sounds right when the game plays it at speed `at`
def dry(x, w=.05): return room(x, "small", w, .12)          # nearly nothing: the air between a hand and an ear
