"""Moulded hair: male and child display figures of the time have their hair sculpted into the head and sprayed satin brown."""
import numpy as np
from mq import *
import mh, sculpt, paint

NV = sculpt.NV


class Moulded:
    """style: side (parted, combed over and back), crop (short curls), flat (flat top), mullet, ring (bald crown), kid"""

    def __init__(s, P, style='side', colour='#3a2a20', top=.020, sides=.007, back=.010, rise=0., recede=0., nape=0., part=-.030, gloss=.60, burns=0.):
        s.style, s.c = style, hexc(colour)
        s.k = k = P[:NV, 2].max() / 1.8
        s.top, s.sides, s.back, s.gloss = top * k, sides * k, back * k, gloss
        J = lambda n: mh.joint(P, n)
        e = (J('l-eye') + J('r-eye')) / 2
        s.eye = e
        s.ear = J('head')[1]
        s.crown = P[:NV, 2].max()
        t = mh.target('ears/l-ear-scale-incr') + mh.target('ears/r-ear-scale-incr')
        i = np.nonzero(np.abs(t[:NV]).sum(1) > 1e-4)[0]
        q = P[i]
        q = q[np.abs(q[:, 0]) > np.percentile(np.abs(q[:, 0]), 35)]
        s.earc = np.array([np.abs(q[:, 0]).mean(), q[:, 1].mean(), q[:, 2].mean()])
        s.earh = np.ptp(q[:, 2]) / 2
        s.eard = np.ptp(q[:, 1]) / 2
        s.C = np.array([0, s.ear + .012 * k, e[2] + .030 * k])
        s.rise, s.recede, s.nape, s.part, s.burns = rise * k, recede * k, nape * k, part * k, burns * k
        s.nz = paint.Noise(11)

    def field(s, V):
        """hair amount 0..1 (0 = skin), signed distance like"""
        k = s.k
        x, y, z = V.T
        dz = z - s.eye[2]
        phi = np.degrees(np.arctan2(np.abs(x), -(y - s.C[1])))                         # 0 front, 90 side, 180 back
        w = .004 * k * (s.nz.fbm(V, 90, 2) - .5) * 2
        front = .060 * k + s.rise + s.recede * np.exp(-((phi - 38) / 14) ** 2) - .012 * k * smooth(30, 58, phi)
        temple = .018 * k
        burn = -.006 * k - s.burns
        line = np.interp(phi, [0, 14, 34, 48, 62, 73, 80, 88], [.0585 * k + s.rise, .060 * k + s.rise, .0665 * k + s.rise + s.recede, .054 * k + s.recede * .7, .030 * k, temple * .5, burn, burn])
        # round the ear, then down to the nape
        e = s.earc
        top_ear = e[2] - s.eye[2] + s.earh * 1.02
        nape = -.070 * k - s.nape
        back = np.interp(phi, [88, 91, 99, 106, 118, 140, 180], [burn, top_ear * .8, top_ear * .6, nape * .10, nape * .55, nape, nape * 1.06])
        line = np.where(phi > 88, back, line)
        d = dz - line + w
        # keep clear of the ear itself
        q = np.sqrt(((np.abs(x) - e[0]) / (.018 * k)) ** 2 + ((y - e[1]) / (s.eard * 1.0)) ** 2 + ((z - e[2]) / (s.earh * 1.04)) ** 2)
        d = np.minimum(d, (q - 1.0) * .018 * k)
        if s.style == 'ring':
            up = np.interp(phi, [0, 60, 80, 120, 180], [-.2, .02, .052, .066, .058]) * k + w * 1.5
            d = np.minimum(d, up - dz)
        return d, phi

    def strands(s, V):
        """coordinate that is constant along the comb lines, and one along them"""
        k = s.k
        a = np.radians(24 if s.style != 'kid' else 62)                                 # combing axis: from the forehead back and down
        ax = np.array([0, np.cos(a), -np.sin(a)])
        q = V - s.C
        x = q[:, 0].copy()
        if s.style in ('side', 'mullet'):
            x = x - s.part
        up = np.array([0, np.sin(a), np.cos(a)])
        u = np.arctan2(x, q @ up)
        t = q @ ax
        return u * .095 * k, t

    def displace(s, V, N):
        k = s.k
        d, phi = s.field(V)
        m = smooth(0, .010 * k, d)
        x, y, z = V.T
        hi = smooth(.030 * k, .085 * k, z - s.eye[2])
        th = s.sides + (s.top - s.sides) * hi
        th = np.where(phi > 100, th + (s.back - s.sides) * smooth(100, 135, phi) * (1 - hi), th)
        out = V - s.C
        out /= np.linalg.norm(out, axis=1, keepdims=True)
        dr = N * .55 + out * .45
        dr /= np.linalg.norm(dr, axis=1, keepdims=True)
        u, t = s.strands(V)
        if s.style in ('side', 'mullet', 'kid'):
            q = np.stack([u * 1.0, t * .22, np.zeros_like(u)], 1)
            lock = s.nz.fbm(q + 3, 62 / k, 3) - .5
            th = th * (1 + .62 * lock)
        if s.style in ('side', 'mullet'):
            th = th * (1 - .75 * np.exp(-((x - s.part) / (.0026 * k)) ** 2) * hi * smooth(.02 * k, -.02 * k, y - s.C[1]))       # the parting
            th = th + .010 * k * np.exp(-((x + s.part * .4) / (.04 * k)) ** 2) * smooth(-.040 * k, -.075 * k, y - s.C[1]) * hi     # wave over the forehead
        if s.style == 'mullet':
            low = smooth(-.02 * k, -.075 * k, z - s.eye[2]) * smooth(110, 140, phi)
            th = th + .014 * k * low
        if s.style in ('crop', 'flat', 'ring'):
            th = th * (.80 + .45 * s.nz.fbm(V, 190 / k, 2))
        Q = V + dr * (th * m)[:, None]
        if s.style == 'flat':
            h = s.crown + s.top * .95
            pl = h - .010 * k * smooth(-.02, .09 * k, y - s.C[1])
            f = smooth(.038 * k, .070 * k, z - s.eye[2]) * m
            Q[:, 2] = Q[:, 2] + (pl - Q[:, 2]) * smooth(.35, .95, f) * smooth(.092 * k, .070 * k, np.hypot(x * 1.12, (y - s.C[1]) * .82))
            Q[:, 0] *= 1 + .03 * smooth(.2, .8, f)
        return Q

    def paint(s, T, look):
        k = s.k
        # the surface was pushed out: read the field a little inside
        V = T.P - T.N * .004 * k
        d, phi = s.field(V)
        m = smooth(.0002 * k, .0022 * k, d) * (T.part == 0)
        u, t = s.strands(T.P)
        if s.style in ('crop', 'flat', 'ring'):
            c = s.nz.fbm(T.P, 620 / k, 3)
            st = smooth(.3, .7, c)
            T.h += m * 5e-4 * st
        else:
            q = np.stack([u, t * .06, np.zeros_like(u)], 1)
            c = .55 * s.nz.fbm(q, 900 / k, 3) + .45 * s.nz.fbm(q + 5, 260 / k, 2)
            st = smooth(.32, .68, c)
            T.h += m * 7e-4 * st
        soft = s.style in ('crop', 'flat', 'ring')
        if soft:
            q = np.stack([u, t * .10, np.zeros_like(u)], 1)
            st = .45 * st + .55 * smooth(.3, .7, s.nz.fbm(q, 700 / k, 3))
        col = s.c * ((.72 + .5 * st) if soft else (.55 + .75 * st))[:, None]
        T.col = mix(T.col, col, m)
        T.sm = T.sm + (s.gloss - .10 + .16 * st - T.sm) * m
        T.ao *= 1 - m * .35 * (1 - st)
        # sprayed edge: a haze of hair colour on the skin
        T.lay(s.c, smooth(-.0045 * k, 0, d) * (1 - m) * .42 * (T.part == 0) * (.5 + s.nz.fbm(T.P, 900, 2)))
