"""Wigs made of three loose layers of strands that follow the skull and then hang: for heads whose hair must fall past the ears."""
import numpy as np
import bpy, mathutils
from mathutils.bvhtree import BVHTree
from mq import *
import mh, sculpt, paint, figure

NV = sculpt.NV
# end: where a strand leaves the skull, degrees from the front, by position s = 0 (parting, front) .. 1 (back of the head)
# length: how far below the eyes a strand ends (m, 1.8 m figure), by the same angle; lift: thickness of the three layers; body: extra volume at (top, sides, back)
STYLES = {
    # Nell: light brown, parted in the middle, feathered, down to the collar
    'long': dict(part=.004, root=.62, end=((0, 34), (.25, 62), (.55, 100), (1, 180)), length=((30, .080), (55, .125), (90, .165), (180, .170)), layers=((.007, 1., 1.), (.014, .97, 1.), (.021, .78, .9)),
                 body=(.012, .008, .010), wave=(.0040, 1.6), lock=.0050, flip=.012, cols=34, rows=11),
    # Dawn: 1996 perm, wide at the sides, curls on the forehead
    'perm': dict(part=-.030, root=.45, end=((0, 4), (.30, 40), (.55, 92), (1, 180)), length=((0, -.044), (26, -.038), (44, .010), (60, .050), (90, .078), (180, .082)), rag=.026, layers=((.016, 1., 1.), (.030, .94, 1.), (.040, .74, .95)),
                 body=(.012, .020, .012), wave=(.0085, 4.2), lock=.0085, flip=.006, cols=34, rows=13),
    # Missy: black bob, straight fringe
    'bob': dict(part=0., root=.0, end=((0, 0), (1, 180)), length=((0, -.030), (40, -.030), (47, .088), (90, .092), (180, .078)), layers=((.006, 1., 1.), (.0125, 1., 1.), (.0175, .99, .97)),
                body=(.007, .003, .004), wave=(.0012, 1.), lock=.0022, flip=-.012, cols=40, rows=10),
}


def wig(P, eyes, mat, style):
    q_ = STYLES[style]
    k = P[:NV, 2].max() / 1.8
    F, _ = mh.faces('body')
    ez = eyes['l']['mid'][2]
    J = mh.joint(P, 'head')
    keep = P[:NV, 2] > ez - .10 * k                                                  # skull only: no ears, no neck
    t_ = mh.target('ears/l-ear-scale-incr') + mh.target('ears/r-ear-scale-incr')
    ears = np.abs(t_[:NV]).sum(1) > 1e-4
    keep &= ~ears
    e_ = P[:NV][ears]
    ex, ez0, ez1 = np.abs(e_[:, 0]).max() + .007 * k, e_[:, 2].min(), e_[:, 2].max()
    ey = e_[np.abs(e_[:, 0]) > ex - .022 * k][:, 1]
    ey0, ey1 = ey.min(), ey.max()
    bv = BVHTree.FromPolygons(P[:NV].tolist(), [tuple(f) for f in F if all(keep[i] for i in f)])
    top = P[:NV, 2].max()
    C = np.array([0, J[1] + .012 * k, ez + .042 * k])
    nz = paint.Noise(sum(map(ord, style)))

    def skin(d):
        h = bv.ray_cast(mathutils.Vector(C + d * .5), mathutils.Vector(-d), .6)[0]
        return None if h is None else np.array(h)
    ip = lambda tab, x: np.interp(x, *zip(*tab))
    cols, rows = q_['cols'], q_['rows']
    fh = np.radians(38)                                                             # parting starts at the hairline ...
    V, F_, U = [], [], []
    for li, (lift, ln, w_) in enumerate(q_['layers']):
        o = len(V)
        for i in range(cols + 1):
            c_ = ((i % cols) + li * .37) / cols * 2 - 1                                  # -1 back .. 0 parting .. 1 back
            side = 1 if c_ >= 0 else -1
            s = abs(c_)
            phi = ip(q_['end'], s) * side
            a = np.radians(phi)
            u = min(s / max(q_['root'], 1e-3), 1.)                                       # ... and runs back to the crown
            el = np.pi - (fh + (np.pi / 2 - fh) * 1.12 * u) if q_['root'] else np.pi / 2 - .03
            r0 = np.array([0, np.cos(el) if q_['root'] else .02, np.sin(el)])
            r0 = np.array([q_['part'] * k / .10, r0[1], r0[2]])
            r0 /= np.linalg.norm(r0)
            side_d = np.array([np.sin(a), -np.cos(a), -.10])
            side_d /= np.linalg.norm(side_d)
            lock = nz.fbm(np.array([[np.sin(a) * 1.0, np.cos(a), li * .9 + 3]]), 5.2, 2)[0] - .5
            j2 = nz.fbm(np.array([[np.sin(a) * 1.0, np.cos(a), li * .9 + 9]]), 2.6, 2)[0] - .5
            zend = ez - ip(q_['length'], abs(phi)) * k * ln + j2 * k * (q_['rag'] if 'rag' in q_ else .030 * (abs(phi) > 45))
            om = np.arccos(np.clip(r0 @ side_d, -1, 1))
            pts = []
            for t in np.linspace(0, 1, 26):
                d = (np.sin((1 - t) * om) * r0 + np.sin(t * om) * side_d) / np.sin(om)
                h = skin(d)
                if h is None:
                    if pts:
                        break
                    continue
                vol = q_['body'][0] * smooth(.5, .95, d[2]) + q_['body'][1] * abs(d[0]) * (1 - smooth(.5, .95, d[2])) + q_['body'][2] * max(d[1], 0) * (1 - smooth(.5, .95, d[2]))
                near = smooth(0, .22, t)                                               # flat at the parting
                pts.append(h + d * k * (.0025 + (lift + vol) * (.30 + .70 * near) + lock * q_['lock'] * 2 * near))
            pts = np.array(pts)
            rad = np.linalg.norm((pts - C)[:, :2], axis=1)
            m_ = int(np.argmax(np.where(pts[:, 2] > C[2] - .05 * k, rad, 0)))
            pts = pts[:m_ + 1]
            dh = np.array([np.sin(a), -np.cos(a), 0])
            if pts[-1][2] > zend:
                n = 12
                e0 = pts[-1].copy()
                for t in np.linspace(0, 1, n + 1)[1:]:
                    z = e0[2] + (zend - e0[2]) * t
                    x = e0 + dh * k * (q_['flip'] * np.sin(np.pi * 1.5 * t + np.pi) * t - .020 * t * (abs(phi) > 45) * (1 if q_['flip'] > 0 else .5) + lock * q_['lock'] * 2 * t)
                    x[2] = z
                    pts = np.r_[pts, [x]]
            else:
                pts = pts[pts[:, 2] >= zend - .003 * k]
            by = smooth(ez1 + .030 * k, ez1 - .004 * k, pts[:, 2]) * smooth(ey0 - .022 * k, ey0 - .002 * k, pts[:, 1]) * smooth(ey1 + .022 * k, ey1 + .002 * k, pts[:, 1])   # over the ears
            pts[:, 0] += side * np.maximum(0, ex + lift * .5 * k - np.abs(pts[:, 0])) * by * (1 - .55 * smooth(ez0, ez0 - .05 * k, pts[:, 2]))
            L = np.r_[0, np.cumsum(np.linalg.norm(np.diff(pts, axis=0), axis=1))]
            wa, wf = q_['wave']
            tan = np.cross(dh, (0, 0, 1))
            ph0 = 6.28 * nz.fbm(np.array([[np.sin(a), np.cos(a), li * 1.7]]), 2.3, 1)[0] * 2.2
            for j in range(rows):
                t = (j / (rows - 1)) ** .95
                p = np.array([np.interp(t * L[-1], L, pts[:, x]) for x in range(3)])
                am = wa * k * smooth(.10, .45, t)
                p = p + dh * am * np.sin(2 * np.pi * wf * t + ph0) + tan * am * .8 * np.cos(2 * np.pi * wf * t + ph0 * 1.3)
                V.append(p)
                U.append((i / cols * 2 + li * .37, 1 - t))
        for i in range(cols):
            c0, c1 = ((((i + x) % cols) + li * .37) / cols * 2 - 1 for x in (0, 1))
            if c0 < 0 <= c1 and ip(q_['end'], 0) > 20:                                  # the parting stays open
                continue
            for j in range(rows - 1):
                a_, b_ = o + i * rows + j, o + (i + 1) * rows + j
                F_.append((a_, a_ + 1, b_ + 1, b_))
    U = np.array(U)
    vt, ft = [], []
    for f in F_:
        u = U[list(f)].copy()
        u[:, 0] -= np.floor(u[:, 0].min() + 1e-6)
        ft.append(tuple(range(len(vt), len(vt) + 4)))
        vt += [tuple(x) for x in np.clip(u, 0, 1)]
    V = np.array(V)
    f0 = F_[cols // 4 * (rows - 1) + 3]
    if np.cross(V[f0[1]] - V[f0[0]], V[f0[2]] - V[f0[1]]) @ (V[f0[0]] - C) < 0:
        F_, ft = [f[::-1] for f in F_], [f[::-1] for f in ft]
    ob = mesh_object('Hair', V, F_, ft, vt, mats=[mat])
    g = ob.vertex_groups.new(name='Head')
    g.add(list(range(len(V))), 1., 'REPLACE')
    figure.triangulate(ob)
    return ob


def texture(base, colour, size=1024, wave=0., turns=0., frizz=0., spread=1.):
    """strands from root (v = 1) to tip (v = 0); the ends thin out. wave: sideways swing in texels, turns: swings per length, frizz: loose hairs"""
    from scipy.ndimage import gaussian_filter1d, gaussian_filter
    r = np.random.default_rng(12)
    h = w = size
    v = (np.arange(h) + .5) / h
    a = np.zeros((h, w))
    t = np.zeros((h, w))
    f1, f2, f3 = (gaussian_filter1d(r.normal(0, 1, (h // 32 + 1, w)), s, axis=1, mode='wrap') * k for s, k in ((.8, 1.3), (3, 2.4), (16, 5.6)))
    up = lambda x: np.stack([np.interp(np.linspace(0, len(x) - 1, h), np.arange(len(x)), x[:, i]) for i in range(w)], 1)
    f1, f2, f3 = up(gaussian_filter1d(f1, 6, axis=0)) * 3.2, up(gaussian_filter1d(f2, 8, axis=0)) * 3.6, up(gaussian_filter1d(f3, 9, axis=0)) * 3.8
    t = np.clip(.5 + .17 * f1 + .13 * f2 + .06 * f3, 0, 1)
    ends = .035 + .045 * np.abs(gaussian_filter1d(r.normal(0, 1, w), 1.0, mode='wrap')) * 1.6 + .035 * np.abs(gaussian_filter1d(r.normal(0, 1, w), 9, mode='wrap')) * 4
    a = smooth(ends[None] - .012, ends[None] + .012, v[:, None])
    gap = smooth(.30, .20, t) * smooth(.42, .06, v)[:, None]                          # daylight between the locks near the ends
    a = a * (1 - gap * spread)
    if wave:                                                                       # curls: each lock swings with its own phase
        x = np.arange(w)
        ph = np.interp(x, np.linspace(0, w, 33), np.r_[r.uniform(0, 6.28, 32), [0]])
        ph[-w // 32:] = ph[-w // 32 - 1]
        xs = x[None] + wave * smooth(1., .75, v)[:, None] * np.sin(2 * np.pi * turns * v[:, None] + ph[None])
        i0 = np.floor(xs).astype(int)
        fr_ = xs - i0
        g_ = lambda q: np.take_along_axis(q, i0 % w, 1) * (1 - fr_) + np.take_along_axis(q, (i0 + 1) % w, 1) * fr_
        t, a = g_(t), g_(a)
        t = np.clip(t * (.80 + .35 * np.cos(2 * np.pi * turns * v[:, None] + ph[None] + .8)), 0, 1)   # light runs round every curl
    c = hexc(colour)
    col = c * (.42 + 1.1 * t[..., None]) * (1 + .18 * smooth(.5, .0, v)[:, None, None])
    save_png(base + '_albedo.png', np.concatenate([np.clip(col, 0, 1), a[..., None]], -1))
    mk = np.stack([np.zeros_like(t), .45 + .55 * t, np.zeros_like(t), .36 + .20 * t], -1)
    save_png(base + '_mask.png', mk[::2, ::2])
    gx = np.gradient(t, axis=1)
    n = np.stack([-gx * 5, np.zeros_like(gx), np.ones_like(gx)], -1)
    n /= np.linalg.norm(n, axis=-1, keepdims=True)
    save_png(base + '_normal.png', n * .5 + .5)


