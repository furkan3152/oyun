"""The voice itself: takes a plan (tune.py) and the syllables of a character (units.py) and says something nobody has ever said.

How a syllable is built: the way INTO the vowel from one syllable, the way OUT of it from another, joined in the middle of the vowel while the throat is open.
Beginnings stay beginnings, nothing is ever played backwards. Pitch and length are set pulse by pulse, so the grain of the voice stays the grain of its owner.

How it breaks: not noise laid over speech. Single pulses of the vocal cords drop out, in little runs, and each one that is left becomes a crack: the voice
is what crackles. In silence there is silence."""
import numpy as np
from units import SR, H
import post

def st(a, b): return 12 * np.log2(a / b)

class Voice:
    def __init__(s, sources, rng, whisper):
        s.src = [x for x in sources if len(x["u"]) > 1]; s.rng = rng; s.whisper = whisper; s.U = [(k, u) for k, x in enumerate(s.src) for u in x["u"]]
        if not s.U: raise ValueError("no material")
        f = [u["f0"] for _, u in s.U if u["f0"] > 0]; s.hum = float(np.median(f)) if f else 0.; s.db = float(np.median([u["db"] for _, u in s.U]))
        for x in s.src: # loudness curve in dB, for where the vowel begins and ends
            n = len(x["x"]) // H; x["e"] = 20 * np.log10(np.sqrt(np.convolve((x["x"][:n * H].reshape(n, H) ** 2).mean(1), np.ones(3) / 3, "same")) + 1e-6)
    def edges(s, k, u):
        """(start, vowel opens, peak, vowel closes, end)"""
        e = s.src[k]["e"]; a, p, b = u["a"] // H, u["n"] // H, u["b"] // H; c, d = p, p
        while c > a and e[c - 1] > e[p] - 8: c -= 1
        while d < b - 1 and d < len(e) - 1 and e[d + 1] > e[p] - 9: d += 1
        return u["a"], c * H, u["n"], max(d, p) * H, u["b"]

    def choose(s, plan, hum, r):
        """For every syllable: (source, unit) for its beginning and for its end."""
        used = {}; out = []; prev = None; tones = [p for p in plan if "st" in p]
        for p in tones:
            hz = hum * 2 ** (p["st"] / 12) if hum else 0
            def cost(k, u, part):
                L = (u["b"] - u["a"]) / SR; c = 1.1 * abs(np.log2(L / p["len"])) + .055 * abs(u["db"] - s.db - (p["db"] if p["stress"] else p["db"] - 1)) + r.gumbel() * .34 + 1.6 * used.get((k, u["i"]), 0)
                if hz and u["f0"]: c += .13 * max(0, abs(st(u["f0"], hz)) - 1)
                if part == 0: c += .7 * (p["first"] != u["first"])
                if part == 1: c += .7 * (p["end"] != u["last"])
                if prev and prev[0] == k:
                    step = u["i"] - prev[1]["i"]
                    if s.src[k]["words"]: c += 4. if step in (0, 1) else 0 # a word must not come together again by chance
                    elif step == 1: c -= 1.0 if run < 3 else -1.5 # nobody ever said a word here: a run may stay as the mouth made it
                    elif step == 0: c += 3
                return c
            run = 0 if not out else out[-1][2]; A = min(((cost(k, u, 0), i) for i, (k, u) in enumerate(s.U)), key=lambda x: x[0])[1]; ka, a = s.U[A]; follows = bool(prev and prev[0] == ka and a["i"] - prev[1]["i"] == 1)
            whole = not s.src[ka]["words"] and r.random() < .55
            if whole: kb, b = ka, a
            else:
                was = prev; prev = (ka, a) if s.src[ka]["words"] else None; B = min(((cost(k, u, 1) + (5 if (k, u["i"]) == (ka, a["i"]) else 0) + (.10 * abs(st(u["f0"], a["f0"])) if u["f0"] and a["f0"] else 0), i) for i, (k, u) in enumerate(s.U)), key=lambda x: x[0])[1]; prev = was; kb, b = s.U[B]
            used[(ka, a["i"])] = used.get((ka, a["i"]), 0) + 1; used[(kb, b["i"])] = used.get((kb, b["i"]), 0) + (0 if whole else 1); out.append(((ka, a), (kb, b), run + 1 if follows else 0, follows)); prev = (kb, b)
        return out

    def say(s, plan, hum, life, r, shake=0.):
        """life(t) = how broken the voice is at second t of the line, 0 to 1. Returns samples, cracks [(second, strength)], and where each syllable's vowel stands."""
        hum = hum or s.hum; picks = s.choose(plan, hum, r); t = .03; segs = []; pts = []; marks = []; j = 0; tones = []
        for p in plan:
            if "rest" in p: tones.append((t, None)); t += p["rest"]; continue
            (ka, a), (kb, b), _, follows = picks[j]; j += 1; ea, eb = s.edges(ka, a), s.edges(kb, b); L = p["len"]; same = (ka, a["i"]) == (kb, b["i"])
            la, lb = (ea[2] - ea[0]) / SR, (eb[4] - eb[2]) / SR
            if p["cut"]: lb = min(lb, .05)
            L = float(np.clip(L, .52 * (la + lb), 1.9 * (la + lb))); stretch = L / (la + lb); ca, cb = (ea[1] - ea[0]) / SR, (eb[4] - eb[3]) / SR
            Ta = float(np.clip(la * stretch, .03, L - .025)); ca2 = min(ca * stretch ** .35, .7 * Ta); Tb = L - Ta; cb2 = min(cb * stretch ** .5, .6 * Tb)
            end = eb[4] if not p["cut"] else min(eb[4], eb[2] + int(lb * SR)); g = lambda u: float(np.clip(s.db + p["db"] - u["db"], -9, 9)); f0 = lambda u: u["f0"]
            segs.append({"k": ka, "t": [t, t + ca2, t + Ta], "x": [ea[0], ea[1], ea[2]], "g": g(a), "in": .004 if follows or p["first"] else .007, "out": .001 if same else min(.022, .4 * Ta, .4 * Tb), "f": f0(a)})
            segs.append({"k": kb, "t": [t + Ta, t + L - cb2, t + L], "x": [eb[2], eb[3] if not p["cut"] else (eb[2] + end) // 2, end], "g": g(b), "in": .001 if same else min(.022, .4 * Ta, .4 * Tb), "out": .004 if p["last"] or j < len(picks) and picks[j][3] else .007, "f": f0(b)})
            pts += [(t + Ta * .55, p["st"]), (t + Ta + Tb * .75, p["st"] + p["glide"])]; marks.append((t + Ta, p, L)); t += L
        n = int((t + .06) * SR); y = np.zeros(n); w = np.zeros(n); cracks = []; P = np.array(pts); drop = 0; every = 2; count = 0
        ph = r.uniform(0, 6.28, 3); wob = lambda q: shake * (np.sin(2 * np.pi * 5.6 * q + ph[0]) * (.6 + .4 * np.sin(2 * np.pi * .9 * q + ph[1])))
        # joins reach a little into the neighbour on both sides
        spans = [(g["t"][0] - g["in"], g["t"][-1] + g["out"]) for g in segs]; i0 = 0; q = spans[0][0]; stop = max(b for _, b in spans)
        q = max(q, .004)
        while q < stop:
            while i0 < len(segs) and spans[i0][1] <= q: i0 += 1
            on = []
            for i in range(i0, min(len(segs), i0 + 3)):
                if not spans[i][0] <= q < spans[i][1]: continue
                g = segs[i]; wi = np.clip((q - spans[i][0]) / (2 * g["in"]), 0, 1); wo = np.clip((spans[i][1] - q) / (2 * g["out"]), 0, 1); on.append((np.sin(np.pi / 2 * wi) ** 2 * np.sin(np.pi / 2 * wo) ** 2, g))
            if not on: q = min((a for a, _ in spans if a > q), default=stop); continue
            lead = max(on, key=lambda o: o[0])[1]; per = None; grains = []
            for wt, g in on:
                S = s.src[g["k"]]; T, X = g["t"], g["x"]
                pos = np.interp(q, T, X) + (min(0, q - T[0]) + max(0, q - T[-1])) * SR
                m = S["m"]; i = int(np.clip(np.searchsorted(m, pos), 1, len(m) - 2)); i -= int(pos - m[i - 1] < m[i] - pos and i > 1)
                if not S["v"][i] and r.random() < .5: i = int(np.clip(i + r.integers(-1, 2), 1, len(m) - 2)) # stretched breath must not buzz
                grains.append((wt, g, S, i))
                if g is lead:
                    if S["v"][i]:
                        own = S["f"][min(len(S["f"]) - 1, m[i] // H)] or g["f"] or hum; want = np.interp(q, P[:, 0], P[:, 1]) + wob(q) + (.38 * np.clip(st(own, g["f"]), -4, 4) if g["f"] else 0); hz = hum * 2 ** (want / 12); hz = own * 2 ** (np.clip(st(hz, own), -8, 8) / 12); per = 1 / hz * (1 + r.normal() * .006)
                    else: per = max(.0025, min(.0075, (m[i] - m[i - 1]) / SR))
            voiced = lead and s.src[lead["k"]]["v"][grains[[g is lead for _, g in on].index(True)][3]]
            c = life(q); keep = 1.
            if voiced:
                if drop > 0:
                    count += 1; drop -= 1; keep = 1.12 if count % every == 0 else .0 if c > .35 else .12
                    if keep > 1: cracks.append((q, .5 + .5 * c))
                elif r.random() < .10 * c ** 1.2: drop = int(r.integers(3, 6 + int(12 * c))); every = 2 if r.random() < .7 else 3; count = 0
            elif drop: drop = max(0, drop - 1)
            for wt, g, S, i in grains:
                if keep == 0: continue
                m, x = S["m"], S["x"]; l, rr = int(min(m[i] - m[i - 1], .016 * SR)), int(min(m[i + 1] - m[i], .016 * SR)); a = m[i]; o = int(round(q * SR)); l = min(l, o, a); rr = min(rr, n - o, len(x) - a)
                if l < 8 or rr < 8: continue
                win = np.concatenate([.5 - .5 * np.cos(np.pi * np.arange(l) / l), .5 + .5 * np.cos(np.pi * np.arange(rr) / rr)]); y[o - l:o + rr] += x[a - l:a + rr] * win * (wt * keep * 10 ** (g["g"] / 20)); w[o - l:o + rr] += win * wt
            q += per or .005
        y /= np.maximum(w, 1.); return y, cracks, marks
