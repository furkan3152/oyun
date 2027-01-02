"""Through what a voice is heard, and how that thing breaks. Every source has its own crack, its own way of losing the line, and its own colour.
There is no steady hiss anywhere: noise follows the voice and is gone when the voice is gone."""
import numpy as np, scipy.signal as ss
import post
from units import SR

# band: where the cracks live (Hz). ring: how long one rings (ms). many: cracks a second at full strength, on top of the ones the voice makes itself.
# gap: how the line is lost. grain: tiny cracks a second under the voice, air: how loud they are, dB under it. low/high: edges of the picture. room: seconds, share.
KIND = {
 "camcorder": dict(band=(900, 4200), ring=1.1, many=11, gap="mute", grain=480, air=-21, low=105, high=7600, room=(.16, .05), push=(3000, 2.0), drive=1.15),
 "home":      dict(band=(350, 1700), ring=2.2, many=5, gap="fade", grain=260, air=-31, low=85, high=5200, room=(.30, .10), push=(240, 2.5), drive=1.0),
 "phone":     dict(band=(700, 3000), ring=.9, many=10, gap="stick", grain=420, air=-20, low=190, high=3900, room=(.10, .04), push=(1500, 2.5), drive=1.35, rate=12000, bits=10),
 "warmphone": dict(band=(450, 1900), ring=1.8, many=6, gap="fade", grain=280, air=-28, low=120, high=4300, room=(.20, .07), push=(300, 3.0), drive=1.1),
 "badline":   dict(band=(600, 2600), ring=1.2, many=16, gap="stick", grain=520, air=-17, low=170, high=3700, room=(.10, .03), push=(1200, 2.0), drive=1.3),
 "speaker":   dict(band=(700, 3200), ring=2.6, many=13, gap="mute", grain=380, air=-19, low=310, high=4600, room=(.12, .06), push=(1350, 5.0), drive=2.1),
 "toy":       dict(band=(900, 3600), ring=1.4, many=12, gap="mute", grain=420, air=-20, low=420, high=5200, room=(.05, .05), push=(2300, 4.0), drive=1.8),
 "stream":    dict(band=(900, 3800), ring=.8, many=12, gap="stick", grain=420, air=-20, low=300, high=6000, room=(.05, .04), push=(2100, 3.0), drive=1.5, rate=16000, bits=11),
 "radio":     dict(band=(800, 2800), ring=.8, many=18, gap="squelch", grain=900, air=-15, low=380, high=3100, room=(.05, .02), push=(1500, 4.0), drive=2.6, key=True),
 "tape":      dict(band=(500, 3600), ring=1.7, many=12, gap="dip", grain=420, air=-19, low=110, high=6400, room=(.05, .03), push=(2200, 2.0), drive=1.5, wow=(.0055, .0018)),
 "homevideo": dict(band=(500, 3400), ring=1.6, many=8, gap="dip", grain=340, air=-23, low=130, high=6600, room=(.24, .10), push=(1800, 2.0), drive=1.25, wow=(.0035, .0010)),
 "doll":      dict(band=(1000, 3400), ring=2.0, many=9, gap="mute", grain=320, air=-20, low=480, high=5000, room=(.04, .05), push=(1150, 5.0), drive=2.0, rate=16000, bits=8, wow=(.010, .0025), turn=1.9),
 "cinema":    dict(band=(400, 2600), ring=2.4, many=10, gap="dip", grain=300, air=-18, low=170, high=5200, room=(.30, .10), push=(1000, 3.0), drive=1.7, wow=(.0065, .0016), turn=6.0),
 "ear":       dict(band=(1500, 5200), ring=.6, many=7, gap="fade", grain=300, air=-28, low=70, high=9000, room=(.02, .02), push=(190, 3.0), drive=1.0),
}
def follow(y, attack=.004, release=.09): return post.rms_env(y, SR, attack, release)

def cracks(n, at, kind, r):
    """Short grains that ring in the source's own band. at: [(sample, strength)]"""
    k = KIND[kind]; y = np.zeros(n); m = int(.012 * SR); t = np.arange(m) / SR
    for o, a in at:
        o = int(o)
        if not 0 <= o < n - m: continue
        f = np.exp(r.uniform(*np.log(k["band"]))); d = k["ring"] * 1e-3 * r.uniform(.5, 1.6); g = np.sin(2 * np.pi * f * t + r.uniform(0, 1.5)) * np.exp(-t / d) * np.minimum(1, t / .00012); g += .5 * np.sin(2 * np.pi * f * r.uniform(1.3, 1.9) * t) * np.exp(-t / d * 1.6); y[o:o + m] += a * g * (1 if r.random() < .5 else -1)
    return y

def lose(y, kind, n, r, quiet=None):
    """The line breaks off n times. quiet: samples before which it must not (the first syllable is what one recognises a person by)."""
    how = KIND[kind]["gap"]; e = follow(y); loud = np.flatnonzero(e > e.max() * .30); at = []; g = np.ones(len(y))
    loud = loud[(loud > (quiet or 0)) & (loud < len(y) - .16 * SR)]
    for _ in range(n):
        if len(loud) < SR // 20: break
        o = int(loud[r.integers(len(loud))]); m = int(r.uniform(*{"fade": (.10, .20), "dip": (.07, .16), "mute": (.045, .10), "stick": (.09, .16), "squelch": (.06, .13)}[how]) * SR); m = min(m, len(y) - o - 1)
        if any(abs(o - a) < .28 * SR for a, _ in at): continue
        if how == "stick": # the line holds on to one moment of the voice and lets go again
            s = max(480, int(.021 * SR)); b = y[max(0, o - s):o].copy()
            if len(b) == s: f = np.minimum(1, np.minimum(np.arange(s), np.arange(s)[::-1]) / 90.); rep = np.concatenate([b * f * .84 ** i for i in range(m // s + 1)])[:m]; q = np.minimum(1, np.minimum(np.arange(m), np.arange(m)[::-1]) / 120.); y[o:o + m] = y[o:o + m] * (1 - q) + rep * q
        else: q = np.minimum(1, np.minimum(np.arange(m), np.arange(m)[::-1]) / {"fade": .045 * SR, "dip": .018 * SR, "mute": 110., "squelch": 90.}[how]); g[o:o + m] = np.minimum(g[o:o + m], 1 - q * {"fade": .78, "dip": .88, "mute": 1., "squelch": 1.}[how])
        at.append((o, m)); loud = loud[(loud < o - .2 * SR) | (loud > o + m + .2 * SR)]
    return y * g, at

def catch(y, at, times, r):
    """The tape catches: a sliver of the vowel is said again, smaller, and then the voice goes on. This is the game's own stammer."""
    L = int(r.uniform(.046, .072) * SR); a = max(0, at - L); s = y[a:a + L].copy(); f = np.minimum(1, np.minimum(np.arange(len(s)), np.arange(len(s))[::-1]) / 150.); out = [y[:a + L]]
    if len(s) < L: return y
    out[0] = out[0].copy(); out[0][-150:] *= np.linspace(1, 0, 150)
    for i in range(times): q = 1 - .035 * (i + 1); z = np.interp(np.arange(int(L / q)) * q, np.arange(L), s * f); out.append(z * .80 ** (i + 1))
    rest = y[a + L:].copy(); rest[:150] *= np.linspace(0, 1, min(150, len(rest))) if len(rest) >= 150 else 1; return np.concatenate(out + [rest])

def through(voice, human, broken, sparks, kind, r, breaks=0, chain=()):
    """voice: what cannot be understood. human: breath and laughter, which stay whole. broken: 0 to 1. sparks: cracks of the voice itself."""
    k = KIND[kind]; y = voice; e = follow(y); top = np.percentile(e, 95) + 1e-9; n = len(y)
    y, holes = lose(y.copy(), kind, breaks, r, int(.22 * SR)); at = [(o, .85) for o, _ in holes] + [(o + m, .7) for o, m in holes]
    for o, m in holes: at += [(o + r.uniform(-.02, .02) * SR + x * m, .35 * r.random()) for x in np.linspace(0, 1, 4 + int(6 * broken))]
    own = [(q * SR, a * .55) for q, a in sparks]
    lam = k["many"] * (.25 + .75 * broken) * n / SR; pos = r.integers(0, n, r.poisson(lam)); own += [(o, float(r.lognormal(-1.25, .55)) * (.5 + .5 * broken)) for o in pos if e[o] > top * .10] # cracks only where somebody speaks
    c = cracks(n, [(o, a * min(1., .35 + e[min(n - 1, int(o))] / top) * (.45 + .75 * broken)) for o, a in own + at], kind, r) * top * 2.6
    g = np.zeros(n); m = r.poisson(k["grain"] * (.6 + .8 * broken) * n / SR); g[r.integers(0, n, m)] = r.normal(size=m) * (.4 + r.random(m)); g = post.hp(post.lp(g, SR, k["band"][1] * 1.25), SR, k["band"][0] * .6) # not hiss: hundreds of tiny cracks a second, like something frying in the voice
    q = follow(y, .006, .035) / top; air = g / (g.std() + 1e-9) * top * q ** 1.25 * 10 ** ((k["air"] + 10 * broken) / 20)
    rough = np.sign(y) * np.abs(y) ** .82 * top ** .18; y = y * (1 - .35 * broken) + rough * .35 * broken # the harder it is, the closer everything comes to the edge
    if "wow" in k: q = r.bit_generator.state; y = post.warp(y, SR, *k["wow"], rng=r); r.bit_generator.state = q; human = post.warp(human, SR, *k["wow"], rng=r)
    y = y + human + c + air
    if "turn" in k: # something goes round: a worn groove, a joint in the film
        p = SR / k["turn"]; z = [(o + r.normal() * .003 * SR, .16) for o in np.arange(r.uniform(0, p), n, p)]; y += cracks(n, [(o, a) for o, a in z if 0 <= o < n and e[int(o)] > top * .03], kind, r) * top
    y = post.hp(post.lp(y, SR, k["high"], 3), SR, k["low"], 2); y = post.peak(y, SR, k["push"][0], 1., k["push"][1])
    p = np.percentile(np.abs(y), 99.5) + 1e-9; y = np.tanh(k["drive"] * y / p / 1.35) / np.tanh(k["drive"] / 1.35) * p; y = post.comp(y, SR, -16, 2.2, .004, .16)
    if "rate" in k: y = post.crush(y, SR, k["rate"], k["bits"]); y = post.lp(y, SR, min(k["high"], k["rate"] * .42), 4)
    if k["room"][1]: m = len(y); y = post.room(y, SR, *k["room"], r, 3500, .005); y = y[:m + int(min(.14, k["room"][0]) * SR)]
    if k.get("key"): # the button of the radio: a breath of open air when he lets go
        m = int(.055 * SR); z = post.hp(post.lp(r.normal(size=m), SR, 2800), SR, 600) * np.hanning(m) ** .4 * top * .5; y = np.concatenate([y, z])
    return y
