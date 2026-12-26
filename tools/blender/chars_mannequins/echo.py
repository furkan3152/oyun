"""python echo.py        LITTLE ECHO, a talking doll of 1995: 45 cm, vinyl head, arms and legs, sleep eyes, rooted hair, printed cotton dress, pull ring.
Sculpted at 1.8 m like the figures (every tool of this folder expects that size) and shrunk to 45 cm at the very end."""
import json, os, sys
import numpy as np
import bpy, bmesh, mathutils
from mathutils.bvhtree import BVHTree
from mq import *
import mh, skel, sculpt, figure, paint, specs, poses, hair, wear, kit, assemble
import build as bd
import cast
from scipy.spatial import ConvexHull, cKDTree

NV = sculpt.NV
SIZE = .45
FACE = {'head/head-round': .35, '|cheek/cheek-volume-incr': .55, '|eyes/eye-scale-incr': .75, '|eyes/eye-height2-incr': .55, 'nose/nose-scale-horiz-decr': .35, 'nose/nose-point-up': .55, 'nose/nose-scale-vert-decr': .35, 'nose/nose-volume-decr': .3,
        'mouth/mouth-scale-horiz-decr': .30, 'mouth/mouth-upperlip-volume-incr': .55, 'mouth/mouth-lowerlip-volume-incr': .45, 'mouth/mouth-cupidsbow-incr': .5, 'mouth/mouth-angles-up': .28, 'chin/chin-width-decr': .15, '|ears/ear-scale-decr': .25,
        'neck/neck-scale-horiz-decr': .1}
SPEC = dict(body=dict(gender=.15, age=.095, muscle=.45, weight=.62, proportions=.5, height=.5), fig={'pelvis/bulge-decr': 1.}, face=FACE, height=1.8, arch=0)
LOOK = dict(lips='#a8615a', lips_a=.78, lips_sm=.55, lip_grow=.0002, blush='#c0746a', blush_a=.55, contour=0., shadow='#a88478', shadow_a=.10, liner=.5, liner_a=.55, lower_lashes=1.1, iris='#4d6470', iris_r=.0078, warm='#c08070',
            brow=dict(c='#6e4d33', w=.0015, line=dict(rise=.0118, arch=.0030), a=.55, lean=.9), gaze=(0., 1.), sclera='#ded8cb')
DOLL = dict(skin='#d6ae96', gloss=.50, look=LOOK)
HAIRC = '#5f4530'


def dollbody():
    P = figure.body(SPEC)
    B = figure.skeleton(P, figure.seams(P))
    A = {}
    for N, sg in (('Left', 1), ('Right', -1)):                                  # arms down and a little forward, hands turned in
        A[N + 'UpperArm'] = rot('x', -16) @ rot('y', 27 * sg)
        A[N + 'LowerArm'] = rot('x', -20)
        for f, _ in skel.FINGERS[1:]:
            A[N + f + 'Proximal'] = rot('y', 9 * sg)
            A[N + f + 'Intermediate'] = rot('y', 10 * sg)
        A[N + 'UpperLeg'] = rot('y', 1.5 * sg)
    D, H = skel.fk(B, A)
    W = skel.weights(len(P))
    Q = skel.skin(P, W, B, D, H)
    return mh.ground(Q)


class Dress:
    """bodice grown from the body, gathered skirt, collar, puffed sleeves; one uv sheet"""

    def __init__(s, P, B, S):
        s.P, s.B = P, B
        F, _ = mh.faces('body')
        W = skel.weights()
        V = P[:NV]
        E = edges_of(F)
        n = np.zeros((NV, 3))
        for f in F:
            v = V[list(f)]
            q = np.cross(v[2] - v[0], v[3 % len(f)] - v[1])
            n[list(f)] += q
        n /= np.linalg.norm(n, axis=1, keepdims=True) + 1e-12
        nk = S['neck'][0]
        s.wz = wz = B['Spine'][1][2] + (B['UpperChest'][1][2] - B['Spine'][1][2]) * .42                # empire line
        arm = sum(w[:NV] for b, w in W.items() if any(q in b for q in ('Arm', 'Hand', 'Thumb', 'Index', 'Middle', 'Ring', 'Pinky')))
        t = np.full(NV, -1.)
        for N in ('Left', 'Right'):
            a, b = B[N + 'UpperArm'][1], B[N + 'LowerArm'][1]
            sd = V[:, 0] * (1 if N == 'Left' else -1) > .04
            u = (V - a) @ (b - a) / ((b - a) @ (b - a))
            t = np.where(sd & (arm > .25), u, t)
        dn = np.linalg.norm((V - nk) * (1, .9, .8), axis=1)
        low = np.array([W.get(k, np.zeros(NV))[:NV] for k in ('LeftLowerArm', 'RightLowerArm', 'LeftHand', 'RightHand', 'LeftUpperLeg', 'RightUpperLeg', 'Head')]).sum(0)
        sel = (V[:, 2] > wz - .012) & (V[:, 2] < nk[2] + .01) & (dn > .100) & (t < .60) & (low < .5)
        fs = [f for f in F if all(sel[i] for i in f)]
        us = np.unique([i for f in fs for i in f])
        nz = paint.Noise(6)
        puff = np.clip(t, 0, 1)
        cuff = smooth(.60, .50, puff)
        off = .010 + (.034 * np.sin(np.pi * np.clip(puff / .60, 0, 1)) ** .8) * smooth(-.02, .12, puff) * cuff
        Q = laplace(V.copy(), E, sel * .8, 10, .5)
        off = off + .010 * (nz.fbm(V * (1, 1, 1), 34, 2) - .5) * smooth(.02, .2, puff) * 2
        Q = Q + n * off[:, None]
        mp = -np.ones(NV, int)
        mp[us] = np.arange(len(us))
        s.bV, s.bF = Q[us], [tuple(mp[list(f)]) for f in fs]
        s.sleeve = puff[us]
        # skirt
        ax = np.array([0, V[(np.abs(V[:, 2] - wz) < .03) & (arm < .1)][:, 1].mean()])
        trunk = [f for f in F if all(arm[i] < .2 for i in f)]
        bv = BVHTree.FromPolygons(V.tolist(), [tuple(f) for f in trunk])
        kn = B['LeftLowerLeg'][1][2]
        hem = kn - .02
        m, r_ = 104, 11
        S_ = np.zeros((r_, m, 3))
        th = 2 * np.pi * np.arange(m) / m
        base = np.zeros(m)
        for i in range(r_):
            u = i / (r_ - 1)
            z = wz + .006 + (hem - wz) * u
            hit = []
            for a in th:
                d = np.array((np.cos(a), np.sin(a), 0))
                h = bv.ray_cast(mathutils.Vector((ax[0] + d[0], ax[1] + d[1], z)), mathutils.Vector(-d), 1.0)[0]
                hit.append(np.linalg.norm(np.array(h)[:2] - ax) if h is not None else 0)
            hit = np.array(hit)
            k = np.array([.25, .5, .25])
            for _ in range(14):
                hit = np.convolve(np.r_[hit[-1], hit, hit[0]], k, 'valid')
            base = np.maximum(base, hit)
            fl = .012 + .120 * u ** .85
            ph = 2.4 * nz(np.stack([np.cos(th), np.sin(th), np.zeros(m) + u * .35], 1) * 1.0 + 3, 1.6)
            f = .62 * np.sin(th * 21 + ph * 2.6) + .38 * np.sin(th * 13 + 1 + ph * 2)
            rr = base + fl + f * (.0045 + .017 * u)
            S_[i] = np.stack([ax[0] + np.cos(th) * rr, ax[1] + np.sin(th) * rr, np.full(m, z) + .006 * u * np.sin(th * 3 + 1)], 1)
        s.sV = S_.reshape(-1, 3)
        s.sF = [(i * m + j, (i + 1) * m + j, (i + 1) * m + (j + 1) % m, i * m + (j + 1) % m) for i in range(r_ - 1) for j in range(m)]
        s.m, s.r = m, r_
        # hem turned in, so the inside is not a knife edge
        # collar: two flat halves lying on the bodice
        bb = BVHTree.FromPolygons(s.bV.tolist(), s.bF)
        cv, cf = [], []
        q = 40
        A_ = np.radians(np.linspace(-171, 171, q + 1))                              # 0 = back; the gap is in front
        ed = {}
        for f in s.bF:
            for x, y in zip(f, f[1:] + f[:1]):
                k_ = (min(x, y), max(x, y))
                ed[k_] = ed.get(k_, 0) + 1
        rim = np.unique([i for k_, c_ in ed.items() if c_ == 1 for i in k_])
        rim = s.bV[rim]
        rim = rim[np.linalg.norm((rim - nk) * (1, .9, .8), axis=1) < .145]                  # the neckline
        ra = np.arctan2(rim[:, 0] - nk[0], rim[:, 1] - nk[1])
        o_ = np.argsort(ra)
        rim, ra = rim[o_], ra[o_]
        line = np.stack([np.interp(A_, ra, rim[:, x], period=2 * np.pi) for x in range(3)], 1)
        for _ in range(5):
            line[1:-1] = line[1:-1] * .5 + (line[:-2] + line[2:]) * .25
        for i, a in enumerate(A_):
            half = abs(np.degrees(a))
            w = .056 * np.sqrt(np.clip((173 - half) / 24, .02, 1))
            c_ = line[i]
            for j in range(4):
                hh = bb.find_nearest(mathutils.Vector(c_))
                nn = np.array(hh[1])
                nn = nn if nn @ (np.array(hh[0]) - (0, ax[1], hh[0][2])) > -.2 or nn[2] > 0 else -nn
                cv.append(np.array(hh[0]) + nn * (.0060 + .0030 * (j == 0)))
                g_ = np.array((np.sin(a) * .75, np.cos(a) * .75, -.75))
                g_ = g_ - (g_ @ nn) * nn
                c_ = np.array(hh[0]) + g_ / np.linalg.norm(g_) * w / 3
        for i in range(q):
            for j in range(3):
                cf.append((i * 4 + j, i * 4 + j + 1, i * 4 + 5 + j, i * 4 + 4 + j))
        s.cV, s.cF = np.array(cv), cf

    def object(s, name='Dress'):
        nb, ns = len(s.bV), len(s.sV)
        V = np.concatenate([s.bV, s.sV, s.cV])
        F = list(s.bF) + [tuple(i + nb for i in f) for f in s.sF] + [tuple(i + nb + ns for i in f) for f in s.cF]
        ob = mesh_object(name, V, F)
        bm = bmesh.new()
        bm.from_mesh(ob.data)
        bm.to_mesh(ob.data)
        bm.free()
        k = np.r_[np.zeros(len(s.bF)), np.ones(len(s.sF)), np.full(len(s.cF), 2)].astype(int)
        a = ob.data.attributes.new('part', 'INT', 'FACE')
        a.data.foreach_set('value', k)
        c = np.array([V[list(f)].mean(0) for f in F])
        ang = np.degrees(np.arctan2(c[:, 1] - V[:, 1].mean(), c[:, 0])) % 360
        sl = np.array([s.sleeve[list(f)].mean() if i < len(s.bF) else 0 for i, f in enumerate(s.bF)])
        ch = np.zeros(len(F), int)
        fr = c[:, 1] < s.B['UpperChest'][1][1]
        ch[:len(s.bF)] = np.where(sl > .05, 2 + (c[:len(s.bF), 0] > 0) + 2 * fr[:len(s.bF)], fr[:len(s.bF)])
        ch[k == 1] = 10 + (ang[k == 1] // 90).astype(int)
        ch[k == 2] = 20 + (c[k == 2, 0] > 0)
        unwrap(ob, ch, np.ones(len(F)), .006)
        return ob, k


def daffodil(u, v, r):
    """(petal, trumpet, stem) coverage at local coordinates; r = radius of the flower"""
    a = np.arctan2(v, u)
    q = np.hypot(u, v) / r
    pet = smooth(.06, -.06, q - (.62 + .38 * np.abs(np.cos(a * 3)) ** .6))
    tr = smooth(.05, -.05, q - .36)
    st = smooth(.09, .03, np.abs(u / r + .25 * (v / r + 1) ** 2 * .5)) * (v / r < -.75) * (v / r > -2.4)
    lf = smooth(.05, -.02, np.hypot((u / r - .42) / .20, (v / r + 1.6) / .72) - 1)
    return pet, tr, np.maximum(st, lf)


def dress_texture(ob, base, wz, size=1024, N=None):
    T = paint.Texels.__new__(paint.Texels)
    T.ob, T.R, T.size = ob, Raster(ob.data, size), size
    T.P = T.R.attr(verts(ob.data)).astype(float)
    T.N = T.R.attr(vnormals(ob.data))
    T.N /= np.linalg.norm(T.N, axis=1, keepdims=True) + 1e-9
    T.part = T.R.face(figure.face_attr(ob.data))
    n = T.nz = paint.Noise(31)
    T.rng = np.random.default_rng(31)
    P = T.P
    T.h, T.sm, T.me = np.zeros(len(P)), np.full(len(P), .16), np.zeros(len(P))
    T.col = np.ones((len(P), 3)) * hexc('#c4beae')
    a = figure.bake(ob, None, size // 2, 'AO', 24, dist=.16)[..., 0]
    T.ao = np.clip(bd.up2(a, size)[T.R.mask], 0, 1)
    # printed all over: sprigs in half drop
    ang = np.arctan2(P[:, 1], P[:, 0])
    u = np.where(T.part == 1, ang * .24, np.where(np.abs(P[:, 0]) > .13, P[:, 2] * 1.0 + 3, P[:, 0] + 7 * (T.N[:, 1] > 0)))
    v = np.where((T.part == 0) & (np.abs(P[:, 0]) > .13), np.abs(P[:, 0]), P[:, 2])
    g = .066
    row = np.floor(v / g)
    uu = u / g + .5 * (row % 2)
    ci, cj = np.floor(uu), row
    rs = lambda o: np.modf(np.abs(np.sin(ci * 127.1 + cj * 311.7 + o) * 43758.5))[0]
    du, dv = (uu - ci - .5) * g + (rs(1) - .5) * .014, (v / g - row - .5) * g + (rs(2) - .5) * .014
    t = (rs(3) - .5) * 1.7
    x, y = du * np.cos(t) - dv * np.sin(t), du * np.sin(t) + dv * np.cos(t)
    pet, tr, st = daffodil(x, y - .006, .0135)
    fade = .55 + .45 * n.fbm(P, 7, 3)
    pr = (T.part < 2) * fade * (.82 + .3 * n.fbm(P, 420, 2))
    T.lay(hexc('#6f7f63'), st * pr * .75)
    T.lay(hexc('#c39f4c'), pet * pr * .85)
    T.lay(hexc('#a9692f'), tr * pr * .85)
    dots = smooth(.0032, .0022, np.hypot((uu - ci) * g * 1.0 - .003, (v / g - row) * g - .004))
    T.lay(hexc('#7f94a0'), dots * pr * .7)
    # collar and hem lace: plain washed cotton
    co = T.part == 2
    T.col[co] = hexc('#d2ccbe')
    T.ao[co] = .72 + .28 * T.ao[co]
    z = P[:, 2]
    hz = z[T.part == 1].min()
    T.lay(hexc('#cbc3b1'), (T.part == 1) * smooth(hz + .030, hz + .027, z))
    lace = (T.part == 1) * smooth(hz + .0300, hz + .0285, z) * (np.sin(ang * 190) * .5 + .5) * (np.abs(z - hz - .014) < .006)
    T.lay(T.col * .72, lace * .6)
    # one embroidered flower on the left breast
    c = np.array([.052, wz + .062])
    fr = (T.N[:, 1] < -.2) & (T.part == 0)
    pet, tr, st = daffodil((P[:, 0] - c[0]), (P[:, 2] - c[1]), .021)
    thr = .80 + .35 * np.sin(np.arctan2(P[:, 2] - c[1], P[:, 0] - c[0]) * 60 + np.hypot(P[:, 0] - c[0], P[:, 2] - c[1]) * 900)
    T.lay(T.col.mean(0) * 1.0, fr * smooth(.075, .06, np.hypot(P[:, 0] - c[0], P[:, 2] - c[1] + .010)) * .8)
    T.lay(hexc('#61704f') * 1., st * fr * .95)
    T.lay(hexc('#cbab54') * thr[:, None], pet * fr)
    T.lay(hexc('#ab6a2b') * thr[:, None], tr * fr)
    T.h += (pet + tr * .8 + st) * fr * 1.6e-3
    # cloth
    w = n.fbm(P, 640, 2) - .5
    T.h += 7e-4 * w + 1.1e-3 * (n.fbm(P * (1, 1, .35), 60, 3) - .5)
    T.col = T.col * (1 + .16 * w)[:, None]
    # gathers under the band, seams
    band = smooth(.012, .008, np.abs(z - wz)) * (T.part < 2) * (np.abs(P[:, 0]) < .2)
    T.lay(hexc('#8f5550') * (.9 + .25 * w)[:, None], band, .5)
    # age: yellowed folds, a tea coloured mark, grubby hem and front where hands held it
    T.lay(T.col * (.90, .82, .66), smooth(.45, .75, n.fbm(P + 5, 5, 4)) * .65)
    T.lay(T.col * (.66, .56, .44), smooth(.60, .72, n.fbm(P + 11, 6.5, 4)) * .45)
    T.lay(T.col * (.62, .56, .48), smooth(hz + .11, hz, z) * (T.part == 1) * n.fbm(P, 16, 3) * .9)
    T.lay(T.col * (.45, .40, .36), np.clip(1 - T.ao, 0, 1) * .75)
    T.lay(paint.DUST, smooth(.4, 1, T.N[:, 2]) * n.fbm(P, 30, 3) * .5)
    T.write(base, None, None, size // 2, jpg=True)


def lidshell(e, r, sw, seg=20, rows=7):
    """upper sleep lid: a cap of a sphere that turns about the x axis; open position"""
    o = e['o']
    up = e['loop_z'][1]
    E0 = np.degrees(np.arcsin(np.clip((up - o[2]) / r, -1, 1))) - 7.
    V, F, U = [], [], []
    for i in range(rows):
        el = np.radians(E0 + 100 * i / (rows - 1))
        for j in range(seg):
            az = np.radians(-84 + 168 * j / (seg - 1))
            # the edge follows a gentle bow
            q = np.array([np.sin(az), -np.cos(az) * np.cos(el), np.cos(az) * np.sin(el)])
            V.append(o + q * r)
            U.append(kit.cell(sw, j / (seg - 1), .1 + .8 * i / (rows - 1)))
    for i in range(rows - 1):
        for j in range(seg - 1):
            F.append((i * seg + j, i * seg + j + 1, (i + 1) * seg + j + 1, (i + 1) * seg + j))
    v = np.array(V)
    f0 = F[len(F) // 2]
    if np.cross(v[f0[1]] - v[f0[0]], v[f0[2]] - v[f0[1]]) @ (v[f0[0]] - o) < 0:
        F = [f[::-1] for f in F]
    # brush of nylon lashes along the edge
    L = []
    for j in range(34):
        az = np.radians(-58 + 116 * j / 33)
        el = np.radians(E0)
        q = np.array([np.sin(az), -np.cos(az) * np.cos(el), np.cos(az) * np.sin(el)])
        t = np.array([np.cos(az), np.sin(az), 0])
        p = o + q * r
        ln = r * (.40 + .05 * np.sin(j * 2.3)) * (.75 + .25 * np.cos(az))
        k = q * 1.0 + np.array((0, -.30, .42)) + t * np.sin(az) * .35
        k /= np.linalg.norm(k)
        L.append((p, t * r * .026, p + q * ln * .5 + k * ln * .06, p + k * ln))
    return v, F, U, L


def doll(tex=True):
    P = dollbody()
    reset()
    S = figure.seams(P)
    B0 = figure.skeleton(P, S)
    S['wrists'] = {N: S[N][0] for N in ('Left', 'Right')}
    S['reach'] = .75
    for N in ('Left', 'Right'):                                                 # arms are plugged in near the shoulder, under the sleeve
        a, b = B0[N + 'UpperArm'][1], B0[N + 'LowerArm'][1]
        d = (b - a) / np.linalg.norm(b - a)
        S[N] = (a + (b - a) * .30, d)
    R = figure.make(P, 'echo', low=dict(Head=3600, Torso=460, Legs=900, HandL=800, HandR=800), S=S)
    bd.log('doll made')
    F, _ = mh.faces('body')
    H = mh.joint(P, 'head')
    if tex:
        bd.OUTM, keep = bd.OUTE, bd.OUTM
        fs = np.ptp(R['P'][:NV][R['P'][:NV, 2] > S['neck'][0][2] + .03][:, 2]) / .25                       # the face is that much bigger than a grown-up's
        lm = paint.landmarks
        paint.landmarks = lambda *a: {**lm(*a), 'H': 1.8 * fs * .86}
        bd.textures(R, 'C', 'little_echo', {**DOLL, 'stamp': None}, seed=61, wear=.5, dust=.7, hook=doll_hook(P, B0), crack=0., size=1024)
        paint.landmarks = lm
        bd.OUTM = keep
    bd.drop_high(R)
    mats = {'mat_echo_head': bd.ent('little_echo_head'), 'mat_echo_body': bd.ent('little_echo_body'), 'mat_echo_dress': bd.ent('little_echo_dress', double_sided=True),
            'mat_echo_trim': {k: 'Assets/Art/Chars/Monsters/Mannequins/' + v for k, v in bd.TRIM.items()}}
    h, b = R['low']['Head'], R['low']['Body']
    bd.setmat(h, 'mat_echo_head')
    bd.setmat(b, 'mat_echo_body')
    # ---- bones of the doll
    e = R['eyes']
    mp = paint.landmarks(P, e)['mouth']
    mz = mp[:, 2].mean()
    J = mh.joint(P, 'head')
    top = P[:NV, 2].max()
    nk = S['neck'][0]
    back = BVHTree.FromPolygons(P[:NV].tolist(), [tuple(f) for f in F]).ray_cast(mathutils.Vector((0, 1, B0['UpperChest'][1][2] - .02)), mathutils.Vector((0, -1, 0)))[0]
    back = np.array(back) + (0, .020, 0)
    B = {'Root': (None, np.zeros(3), np.array((0, 0, .12))), 'Body': ('Root', B0['Hips'][1], B0['UpperChest'][1]), 'Head': ('Body', nk, np.array((nk[0], nk[1], top))),
         'Mouth': ('Head', np.array((0, J[1] - .01, mz + .02)), np.array((0, mp[:, 1].min(), mz - .01))), 'PullRing': ('Body', back, back + (0, .06, 0))}
    for q, N in (('l', 'Left'), ('r', 'Right')):
        B['Eyelid' + N[0]] = ('Head', e[q]['o'], e[q]['o'] + (0, -.05, 0))
        B[N + 'Arm'] = ('Body', B0[N + 'UpperArm'][1], B0[N + 'LowerArm'][1])
    # ---- weights
    V = verts(h.data)
    h.vertex_groups.clear()
    fm = np.interp(np.abs(V[:, 0]), [0, np.abs(mp[:, 0]).max()], [mz, mp[np.argmax(np.abs(mp[:, 0])), 2]])
    wd = np.abs(mp[:, 0]).max()
    dz = V[:, 2] - fm
    lw = smooth(.0006, -.0006, dz) * np.exp(-(V[:, 0] / (wd * 1.25)) ** 4) * smooth(.105, .035, -dz) * (V[:, 1] < J[1] - .03)
    g, gm = h.vertex_groups.new(name='Head'), h.vertex_groups.new(name='Mouth')
    for i, w in enumerate(lw):
        g.add([i], 1 - float(w), 'REPLACE')
        if w > 1e-3:
            gm.add([i], float(w), 'REPLACE')
    V = verts(b.data)
    names = {g.index: g.name for g in b.vertex_groups}
    dom = []
    armv = {N: ((V - S[N][0]) @ np.asarray(S[N][1])) > -.004 for N in ('Left', 'Right')}
    comp = _islands(b.data)
    lab = np.array(['Body'] * len(V), object)
    for c in np.unique(comp):
        m = comp == c
        ce = V[m].mean(0)
        for N, sg in (('Left', 1), ('Right', -1)):
            if ce[0] * sg > .08 and armv[N][m].mean() > .95:
                lab[m] = N + 'Arm'
    lt = cKDTree(V)
    lab_of = lambda v: lab[lt.query(v)[1]]
    b.vertex_groups.clear()
    for q in ('Body', 'LeftArm', 'RightArm'):
        g = b.vertex_groups.new(name=q)
        g.add(np.nonzero(lab == q)[0].tolist(), 1., 'REPLACE')
    bd.log('arms', (lab == 'LeftArm').sum(), (lab == 'RightArm').sum())
    obs = [h, b]
    ax = S['neck'][0]
    lo = B0['LeftLowerLeg'][1][2] + .02

    def unseen(v):
        l_ = lab_of(v)
        r = (l_ == 'Body') & (v[:, 2] > lo) & (np.linalg.norm((v - ax) * (1, .9, .8), axis=1) > .112)
        r |= (l_ == 'Body') & (v[:, 2] < B0['LeftFoot'][1][2] + .05)                                # inside socks and shoes
        return r

    def upper_arm(v):
        r = np.zeros(len(v), bool)
        l_ = lab_of(v)
        for N in ('Left', 'Right'):
            a_, b_ = B0[N + 'UpperArm'][1], B0[N + 'LowerArm'][1]
            r |= (l_ == N + 'Arm') & ((v - a_) @ (b_ - a_) / ((b_ - a_) @ (b_ - a_)) < .44)
        return r
    cast._drop(b, unseen)
    cast._drop(b, upper_arm)
    # ---- eyelids
    s = kit.Soup()
    for q, N in (('l', 'L'), ('r', 'R')):
        lz = P[e[q]['loop']][:, 2]
        e[q]['loop_z'] = (lz.min(), lz.max())
        v, f, u, L = lidshell(e[q], e[q]['r'] * 1.022, 'vinyl')
        s.add(v, f, u, 'Eyelid' + N)
        for p, w, m, tip in L:
            s.add([p - w, p + w, m + w * .7, m - w * .7, tip], [(0, 1, 2, 3), (3, 2, 4)], np.tile(kit.cell('lash'), (5, 1)), 'Eyelid' + N)
    # ---- shoes and socks, ring and string, bow
    _feet(s, P, B0)
    a = np.linspace(0, 2 * np.pi, 25)[:-1]
    ax, az = np.array((1., 0, 0)), np.array((0, .22, -.97))
    rc = back + (0, .010, 0) + az * .060
    s.add(*kit.pipe([rc + ax * np.cos(t) * .036 + az * np.sin(t) * .036 for t in a], .0058, 8, True), 'ring', 'PullRing')
    s.add(*kit.pipe([back - (0, .03, 0), back + (0, .008, 0), rc - az * .036], .0020, 5), 'string', 'PullRing')
    v, f = kit.pipe([back - (0, .010, 0), back + (0, .004, 0)], .013, 14)
    s.add(v, f, 'ring', 'Body')
    obs.append(s.object('Parts', bd.mat('mat_echo_trim')))
    # ---- dress
    D = Dress(P, B0, S)
    d, k = D.object()
    if tex:
        dress_texture(d, os.path.join(bd.OUTE, 'little_echo_dress'), D.wz, 512 if bd.FAST else 1024)
        bd.log('dress painted')
    bd.setmat(d, 'mat_echo_dress')
    V = verts(d.data)
    ns = len(D.bV)
    g0, gl, gr = (d.vertex_groups.new(name=x) for x in ('Body', 'LeftArm', 'RightArm'))
    sl = np.zeros(len(V))
    sl[:ns] = smooth(.05, .38, D.sleeve) * .9
    for i, x in enumerate(sl):
        g0.add([i], 1 - float(x), 'REPLACE')
        if x > 1e-3:
            (gl if V[i, 0] > 0 else gr).add([i], float(x), 'REPLACE')
    figure.triangulate(d)
    obs.append(d)

    # ---- rooted hair
    if tex:
        hair_texture(os.path.join(bd.OUTE, 'little_echo_hair'), HAIRC)
    mats['mat_echo_hair'] = bd.ent('little_echo_hair', 'png', cutout=True, double_sided=True)
    obs.append(rooted(P, e, bd.mat('mat_echo_hair')))
    # ---- shrink
    k = SIZE / 1.8
    for o in obs:
        set_verts(o.data, verts(o.data) * k)
    B = {n: (p, np.asarray(a) * k, np.asarray(t) * k) for n, (p, a, t) in B.items()}
    n = export_doll(obs, B, mats)
    bd.log('LittleEcho triangles', n)


def rooted(P, e, mat, cols=40, rows=9):
    """saran hair in rows round the crown: straight fringe over the brows, a bob to the jaw, three loose layers with thinning ends"""
    F, _ = mh.faces('body')
    bv = BVHTree.FromPolygons(P[:NV].tolist(), [tuple(f) for f in F])
    ez = e['l']['mid'][2]
    ear = mh.joint(P, 'head')[1]
    top = P[:NV, 2].max()
    H = top - ez
    C = np.array([0, ear + .010, ez + H * .32])
    crown = np.degrees(np.arctan2(top - C[2], .035))
    nz = paint.Noise(44)
    jaw = ez - H * .98
    V, F_, U = [], [], []
    for layer in range(3):
        lift = (.006, .0135, .0195)[layer]
        o = len(V)
        for i in range(cols + 1):
            ph = 360. * (i % cols) / cols + layer * 3.1                             # 0 = front
            a = np.radians(ph)
            half = abs((ph + 180) % 360 - 180)
            fr = smooth(47, 41, half)
            n_ = nz.fbm(np.array([[np.sin(a), np.cos(a), layer * .7]]) + 2, 3.2, 3)[0] - .5
            zend = (ez + H * .30) * fr + (jaw + H * .10 * smooth(120, 180, half)) * (1 - fr) + n_ * .035 * (1 - .75 * fr)
            d = np.array([np.sin(a), -np.cos(a), 0])
            pts = []
            c0 = C + (0, .010, 0)
            for el in np.linspace(88, -8, 26):                                      # over the skull
                r = np.radians(el)
                q = d * np.cos(r) + np.array((0, 0, np.sin(r)))
                h = bv.ray_cast(mathutils.Vector(c0 + q * .6), mathutils.Vector(-q), .7)[0]
                if h is None:
                    break
                x = np.array(h)
                pts.append(x + q * lift * (.35 + .65 * smooth(88, 40, el)) + q * .010 * smooth(60, 10, el) * (1 - .4 * fr))
            pts = np.array(pts)
            rad = np.linalg.norm((pts - c0)[:, :2], axis=1)
            k = int(np.argmax(rad))
            pts = pts[:k + 1]
            rmax = rad[k]
            if pts[-1][2] > zend:                                                  # from the widest place the hair just hangs
                m = 8
                for t in np.linspace(0, 1, m + 1)[1:]:
                    z = pts[k][2] + (zend - pts[k][2]) * t
                    b = c0 + d * (rmax + (.004 + .012 * layer * t + .020 * n_ * t) + .010 * np.sin(np.pi * t) - .012 * t * (1 - fr)) + (0, 0, z - c0[2])
                    pts = np.r_[pts, [b]]
            else:
                pts = pts[pts[:, 2] >= zend - .004]
            L = np.r_[0, np.cumsum(np.linalg.norm(np.diff(pts, axis=0), axis=1))]
            for j in range(rows):
                t = (j / (rows - 1)) ** .92
                V.append([np.interp(t * L[-1], L, pts[:, x]) for x in range(3)])
                U.append((i / cols + layer * .37, 1 - t))
        for i in range(cols):
            for j in range(rows - 1):
                a_, b_ = o + i * rows + j, o + (i + 1) * rows + j
                F_.append((a_, a_ + 1, b_ + 1, b_))
    U = np.array(U)
    # three turns of the sheet lie side by side: u of every face stays inside 0..1
    vt, ft = [], []
    for f in F_:
        u = U[list(f)].copy()
        u[:, 0] -= np.floor(u[:, 0].min() + 1e-6)
        u[:, 0] = np.clip(u[:, 0], 0, 1)
        ft.append(tuple(range(len(vt), len(vt) + 4)))
        vt += [tuple(x) for x in u]
    V = np.array(V)
    f0 = F_[cols * (rows - 1) // 2 + 4]
    if np.cross(V[f0[1]] - V[f0[0]], V[f0[2]] - V[f0[1]]) @ (V[f0[0]] - C) < 0:
        F_, ft = [f[::-1] for f in F_], [f[::-1] for f in ft]
    ob = mesh_object('Hair', V, F_, ft, vt, mats=[mat])
    g = ob.vertex_groups.new(name='Head')
    g.add(list(range(len(V))), 1., 'REPLACE')
    figure.triangulate(ob)
    return ob


def hair_texture(base, colour, size=1024):
    """strands from root (v = 1) to tip (v = 0); the ends thin out"""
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
    a = a * (1 - gap)
    c = hexc(colour)
    col = c * (.42 + 1.1 * t[..., None]) * (1 + .18 * smooth(.5, .0, v)[:, None, None])
    save_png(base + '_albedo.png', np.concatenate([np.clip(col, 0, 1), a[..., None]], -1))
    mk = np.stack([np.zeros_like(t), .45 + .55 * t, np.zeros_like(t), .36 + .20 * t], -1)
    save_png(base + '_mask.png', mk[::2, ::2])
    gx = np.gradient(t, axis=1)
    n = np.stack([-gx * 5, np.zeros_like(gx), np.ones_like(gx)], -1)
    n /= np.linalg.norm(n, axis=-1, keepdims=True)
    save_png(base + '_normal.png', n * .5 + .5)


def _islands(me):
    from scipy.sparse import coo_matrix
    from scipy.sparse.csgraph import connected_components
    e = np.array([tuple(x.vertices) for x in me.edges])
    n = len(me.vertices)
    return connected_components(coo_matrix((np.ones(len(e)), (e[:, 0], e[:, 1])), (n, n)), directed=False)[1]


def _feet(s, P, B):
    """white cotton socks with a turned cuff, moulded patent shoes with a strap"""
    F, _ = mh.faces('body')
    E = edges_of(F)
    for N, q, _, sg in skel.SIDES:
        an, ball = B[N + 'Foot'][1], B[N + 'Toes'][1]
        fw = (ball - an) * (1, 1, 0)
        fw /= np.linalg.norm(fw)
        V = P[:NV]
        side = V[:, 0] * sg > 0
        edge = lambda t: np.interp(t, [-.12, -.03, .03, .085, .115, .13, .16], [an[2] - .004, an[2] - .016, an[2] - .034, an[2] - .046, an[2] - .030, an[2] + .02, an[2] + .06])
        toe_ = an + fw * ((V[side & (np.linalg.norm(V - an, axis=1) < .32) & (V[:, 2] < an[2])] - an) @ fw).max()
        c, cf, _ = kit._last(P, E, an, ball, toe_, fw, sg, 1., ns=19, m=14, edge=edge, pad=.0085, reach=.32, blunt=2.6)
        uv = [kit.cell('maryjane', a, b) for a, b in zip(np.clip((c @ fw - an @ fw) / .5 + .4, 0, 1), np.clip(c[:, 2] / .2, 0, 1))]
        s.add(c, cf, uv, 'Body')
        for part in ('sock',):
            t = (V - an) @ fw
            if part == 'sock':
                top = np.full(NV, an[2] + .11)
            else:
                top = np.full(NV, an[2] + .03)
            sel = side & (V[:, 2] < top) & (np.linalg.norm(V - an, axis=1) < .32)
            fs = [f for f in F if all(i < NV and sel[i] for i in f)]
            us = np.unique([i for f in fs for i in f])
            tm = smooth(-.03, .01, (V - ball) @ fw) * sel
            Q = laplace(V.copy(), E, np.maximum(tm, .5 * sel), 45, .6)
            Q = laplace(Q, E, smooth(-.012, .012, (V - ball) @ fw) * sel, 170 if part == 'shoe' else 60, .65)
            n = np.zeros((NV, 3))
            for f in fs:
                v = Q[list(f)]
                n[list(f)] += np.cross(v[1] - v[0], v[2] - v[0])
            n /= np.linalg.norm(n, axis=1, keepdims=True) + 1e-12
            pull = laplace(np.repeat(np.maximum(0, ((V - Q) * n).sum(1))[:, None], 3, 1), E, sel * 1., 60, .6)[:, 0]
            Q = Q + n * ((.0035 if part == 'sock' else .0125) + pull * 1.5)[:, None]
            Q[:, 2] = np.maximum(Q[:, 2], .001)
            mp = -np.ones(NV, int)
            mp[us] = np.arange(len(us))
            t_ = mesh_object('t', Q[us], [tuple(mp[list(f)]) for f in fs])
            line = (lambda v: an[2] + .070 - v[:, 2]) if part == 'sock' else (lambda v: np.interp((v - an) @ fw, [-.12, -.03, .03, .085, .115, .16], [an[2] - .004, an[2] - .016, an[2] - .034, an[2] - .046, an[2] - .030, an[2] - .010]) - v[:, 2])
            cast.cut_level(t_, line)
            cast.cut_level(t_, lambda v: v[:, 2] - np.array([edge(x) for x in (v - an) @ fw]) + .016)      # nothing under the shoe
            figure.decimate(t_, 300 if part == 'sock' else 420)
            c = verts(t_.data)
            fs_ = [tuple(p.vertices) for p in t_.data.polygons]
            bpy.data.objects.remove(t_)
            uv = [kit.cell('sock' if part == 'sock' else 'maryjane', a, b) for a, b in zip(np.clip((c @ fw - an @ fw) / .5 + .4, 0, 1), np.clip(c[:, 2] / .2, 0, 1))]
            s.add(c, fs_, uv, 'Body')
        # cuff and strap
        def ring(z, grow, tilt=0.):
            r = V[side & (np.abs(V[:, 2] - z) < .012) & (np.linalg.norm(V - an, axis=1) < .2)]
            c = (r.min(0) + r.max(0)) / 2
            out = []
            for a in np.linspace(0, 2 * np.pi, 21)[:-1]:
                d = np.array((np.cos(a), np.sin(a)))
                x = ((r[:, :2] - c[:2]) @ d).max() + grow
                out.append((c[0] + d[0] * x, c[1] + d[1] * x, z + tilt * d[1]))
            return out
        s.add(*kit.pipe(ring(an[2] + .080, .004), .0125, 8, True), 'sock', 'Body')
        s.add(*kit.pipe(ring(an[2] + .058, .006), .0095, 8, True), 'sock', 'Body')
        # strap: over the instep from edge to edge, button on the outside
        t0 = .070
        sd = np.cross((0, 0, 1.), fw)
        sl = V[side & (np.abs((V - an) @ fw - t0) < .014) & (np.linalg.norm(V - an, axis=1) < .32) & (V[:, 2] < an[2] + .06)]
        q = np.stack([(sl - an) @ sd, sl[:, 2]], 1)
        c = np.array([(q[:, 0].min() + q[:, 0].max()) / 2, edge(t0) - .010])
        q = q[q[:, 1] > c[1] - .012]
        H = ConvexHull(q)
        st = []
        for a in np.linspace(0, np.pi, 13):
            d = np.array((np.cos(a), np.sin(a)))
            den = H.equations[:, :2] @ d
            x = c + d * (np.min(np.where(den > 1e-6, -(H.equations[:, :2] @ c + H.equations[:, 2]) / np.maximum(den, 1e-6), 1e9)) + .0095)
            st.append(an * (1, 1, 0) + fw * (t0 + .010 * np.sin(a)) + sd * x[0] + np.array((0, 0, x[1])))
        s.add(*kit.pipe(st, .0068, 6), 'maryjane', 'Body')
        o = max(st[1:-1:10], key=lambda p: p[0] * sg)
        s.add(*kit.pipe([np.array(o) + (sg * .002, 0, 0), np.array(o) + (sg * .011, 0, 0)], .0085, 10), 'ring', 'Body')


def doll_hook(P, B):
    def hook(T, R, part, when):
        if when != 'before':
            return
        n, k = T.nz, 1.
        # vinyl: no lacquer edge, slightly translucent colour, shiny where it was kissed
        if part == 'Head':
            e = R['eyes']
            hz = e['l']['mid'][2]
            # scalp sprayed in hair colour, plugs in rows along the hairline
            H = hair.Moulded(P, 'kid', HAIRC, rise=.020)
            d, phi = H.field(T.P)
            sc = smooth(-.004, .010, d) * (T.part == 0)
            T.lay(hexc(HAIRC) * .8, sc * .85, .3)
            u, t = H.strands(T.P)
            g = .0085
            a, b = (d / g), (np.unwrap(phi * 0) + phi * .0040 / g * 2.2)
            pl = smooth(.32, .16, np.hypot((a % 1) - .5, (b % 1) - .5)) * sc * smooth(.05, .0, d)
            T.lay(hexc('#2c1a10'), pl * .9)
            T.h -= 4e-4 * pl
            sm = smooth(.5, .8, n.fbm(T.P + 2, 9, 3))
            T.sm += .10 * sm
            # ball point pen, a child's work, almost washed off
            q = T.P - np.array([.105, 0, hz - .075])
            ln = np.abs(q[:, 2] + .010 * np.sin(q[:, 0] * 160) - .15 * q[:, 0])
            T.lay(hexc('#42506e'), smooth(.0016, .0006, ln) * (np.abs(q[:, 0]) < .030) * (T.N[:, 1] < .2) * .28 * smooth(.3, .6, n.fbm(T.P, 60, 2)))
        else:
            T.lay(hexc('#8a6a52'), smooth(.55, .8, n.fbm(T.P + 4, 12, 4)) * .22)
    return hook


def export_doll(obs, B, mats):
    path = os.path.join(bd.OUTE, 'LittleEcho.fbx')
    r = assemble.rig(B, 'Armature')
    for o in obs:
        for g in list(o.vertex_groups):
            if g.name not in B:
                o.vertex_groups.remove(g)
        r.bind(o)
    X = lambda a: rot('x', a)
    LID = 62.                                                                  # degrees from open to shut
    CL = {'echo_idle': (1, {}), 'echo_eyes_closed': (1, {'EyelidL': {0: LID}, 'EyelidR': {0: LID}}), 'echo_one_eye': (1, {'EyelidL': {0: 27.}, 'EyelidR': {0: 0.}}),
          'echo_blink': (36, {'EyelidR': {0: 0, 3: LID, 7: 0, 36: 0}, 'EyelidL': {0: 0, 3: LID * .8, 5: LID, 11: LID * .92, 17: LID * .74, 23: LID * .42, 25: LID * .40, 30: LID * .08, 33: 0, 36: 0}}),
          'echo_talk': (24, {'Mouth': {0: 0, 3: 9, 6: 2, 9: 10, 12: 4, 15: 8, 19: 1, 24: 0}}),
          'echo_arms_up': (20, {'LeftArm': {0: 0, 10: -70, 20: -70}, 'RightArm': {0: 0, 12: -64, 20: -64}}),
          'echo_head_turn': (40, {'Head': {0: ('z', 0), 40: ('z', 38)}}),
          'echo_ring_pull': (60, {'PullRing': {0: (0, 0, 0), 8: (0, .115, -.012), 14: (0, .115, -.012), 54: (0, .004, 0), 60: (0, 0, 0)}})}
    ar = r.ob
    ar.animation_data_create()
    acts = []
    for n, (end, ch) in CL.items():
        a = bpy.data.actions.new(n)
        a.use_fake_user = True
        ar.animation_data.action = a
        for f in ([0, end] if not ch else sorted({0, end} | {x for c in ch.values() for x in c})):
            for bn in r.bones:
                pb = ar.pose.bones[bn]
                pb.rotation_quaternion, pb.location = (1, 0, 0, 0), (0, 0, 0)
                if bn in ch:
                    if f not in ch[bn] and not (f == end and len(ch[bn]) == 1):
                        continue
                    v = ch[bn].get(f, list(ch[bn].values())[0])
                    if bn == 'PullRing':
                        pb.location = (r.R[bn].T @ np.array(v, float)).tolist()
                    else:
                        M = rot(v[0], v[1]) if isinstance(v, tuple) else X(v)
                        pb.rotation_quaternion = mathutils.Matrix((r.R[bn].T @ M @ r.R[bn]).tolist()).to_quaternion()
                elif f not in (0, end):
                    continue
                pb.keyframe_insert('rotation_quaternion', frame=f)
                if bn == 'PullRing':
                    pb.keyframe_insert('location', frame=f)
        acts.append(a)
    for pb in ar.pose.bones:
        pb.rotation_quaternion, pb.location = (1, 0, 0, 0), (0, 0, 0)
    bpy.context.scene.frame_start, bpy.context.scene.frame_end = 0, 60
    export_fbx(path, obs, ar, anim=True)
    json.dump(dict(materials=mats, clips={n: dict(loop=n in ('echo_talk',)) for n in CL}, facts=dict(height=SIZE, triangles={o.name: tris(o.data) for o in obs}, bones=list(B),
              eyelids=f'rotate EyelidL / EyelidR about the local-to-character x axis by {LID:.0f} degrees to shut; the left one lags', mouth='rotate Mouth about x, up to 10 degrees', ring='move PullRing backwards, 0.115 m of string')), open(path[:-4] + '.json', 'w'), indent=1)
    for a in acts:
        bpy.data.actions.remove(a)
    bpy.data.objects.remove(ar)
    return sum(tris(o.data) for o in obs)


if __name__ == '__main__':
    bd.T0 = bd.time.time()
    doll(not int(os.environ.get('MQ_NOTEX', '0')))
