"""Does every word that stands on a board stay on it?   python signs.py [--zones a,b] [--layout FILE]   exit 1 when one does not.
Builds the rooms in memory only (nothing is written), and from the outline of every word looks straight back: the board is what lies closest behind most of it.
A letter behind which the board has ended hangs over its edge. Free letters on a rail or a wall have the same thing behind all of them and are right."""
import sys, os, argparse
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
import numpy as np
from lib import arch, font
from lib.geo import polys
import build
NEAR, STEP, EDGE, JOINT = .30, .012, .008, .018   # as far back a board may lie; so much deeper is no longer the board; so much rim a word needs round it
SAID, LAST, OTHER_WAY = [], [], []
def outline(p, grow):
    return np.array([c for q in polys(p.buffer(grow, quad_segs=2).simplify(.002)) for c in q.exterior.coords])
def heard(make):
    def f(txt, h=1., *a, **k):
        r = make(txt, h, *a, **k); p = r[0]; x0, y0, x1, y1 = p.bounds; LAST.append((txt, h, p.area, x1 - x0, y1 - y0)); del LAST[:-40]; return r
    return f
def words(p):
    """the word that this shape is, moved or not"""
    if p.is_empty: return None
    x0, y0, x1, y1 = p.bounds; return next((w for w in reversed(LAST) if abs(w[2] - p.area) < 1e-7 and abs(w[3] - x1 + x0) < 1e-6 and abs(w[4] - y1 + y0) < 1e-6), None)
font.text, font.outline = heard(font.text), heard(font.outline); FLAT, EXTRUDE = arch.Zone.flat, arch.Zone.extrude
def flat(s, p, plane, off, mat, *r, **k):
    w = words(p); a = len(s.t); v = FLAT(s, p, plane, off, mat, *r, **k)
    if w and plane == '+z': SAID.append((s, w[0], w[1], outline(p, EDGE), off, s.stack[-1].copy(), a, len(s.t)))
    elif w: OTHER_WAY.append(w[0])
    return v
def extrude(s, p, z0, z1, *r, **k):
    w = words(p); a = len(s.t); v = EXTRUDE(s, p, z0, z1, *r, **k)
    if w: SAID.append((s, w[0], w[1], outline(p, EDGE), z1, s.stack[-1].copy(), a, len(s.t)))
    return v
arch.Zone.flat, arch.Zone.extrude = flat, extrude
def back(o, d, t):
    """how far each ray goes until it meets one of the triangles"""
    e1, e2 = t[:, 1] - t[:, 0], t[:, 2] - t[:, 0]; h = np.cross(d, e2); det = (e1 * h).sum(1); ok = np.abs(det) > 1e-9; e1, e2, h, det, v0 = e1[ok], e2[ok], h[ok], det[ok], t[ok, 0]; out = np.full(len(o), 9.)
    for i, p in enumerate(o):
        s = p - v0; u = (s * h).sum(1) / det; q = np.cross(s, e1); v = (q @ d) / det; f = (q * e2).sum(1) / det; k = (u >= -1e-6) & (v >= -1e-6) & (u + v <= 1 + 1e-6) & (f > -1e-4)
        if k.any(): out[i] = f[k].min()
    return out
def look(zone, txt, h, pts, z, M, a, b):
    lift = .004; k = np.linalg.norm(M[:3, 2]); d = -M[:3, 2] / k; o = np.c_[pts, np.full(len(pts), z + lift / k)] @ M[:3, :3].T + M[:3, 3]; t = np.concatenate(zone.t[:a] + zone.t[b:]); lo, hi = o.min(0) - NEAR, o.max(0) + NEAR; t = t[((t.max(1) > lo) & (t.min(1) < hi)).all(1)]
    if not len(t): return None
    f = back(o, d, t); near = f[f < NEAR]
    if len(near) < len(f) * .4: return None                                  # hangs free: a sign on wires, a row of letters over a front
    board = np.median(near); off = f > board + STEP
    for a in np.arange(8) * np.pi / 4:                                       # a joint between planks and a groove of a shutter are no edge
        if off.any(): off[off] = back(o[off] + (M[:3, 0] * np.cos(a) + M[:3, 1] * np.sin(a)) * JOINT, d, t) > board + STEP
    return board, off.mean(), pts[off]
def main():
    ap = argparse.ArgumentParser(); ap.add_argument('--zones'); ap.add_argument('--layout'); a = ap.parse_args(); R = build.registry(); bad = n = 0
    for name in a.zones.split(',') if a.zones else R:
        if name not in arch.L['rooms'] and name not in ('exterior', 'bedroom'): continue
        SAID.clear()
        try: build.make(name, R[name])
        except KeyError as e: print(f'{name}: not in this plan ({e})'); continue
        for s, txt, h, pts, z, M, i, j in SAID:
            n += 1; r = look(s, txt, h, pts, z, M, i, j)
            if r and r[1] > 0: bad += 1; print(f'{name}: "{txt}" {h} m high, {np.ptp(pts[:, 0]):.2f} m wide: {r[1]:.0%} of its outline has no board behind it (x {r[2][:, 0].min():.2f}..{r[2][:, 0].max():.2f}, y {r[2][:, 1].min():.2f}..{r[2][:, 1].max():.2f})')
    print(f'{n} words, {bad} over the edge of what they stand on' + (f'; not looked at, they lie on another side: {sorted(set(OTHER_WAY))}' if OTHER_WAY else '')); sys.exit(bad > 0)
if __name__ == '__main__': main()
