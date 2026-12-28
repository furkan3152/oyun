"""python fp.py [res] [outbase] -> Danny_FP/Danny_FP.fbx: Danny's work jacket sleeves, hands and phone at first person quality on the shared skeleton, origin = the eye,
facing +Z, with all fp_ clips. python fp.py sheet out.png clip[:frames] ... draws contact sheets from the eye without a renderer."""
import sys, os, json, time, numpy as np
import anim, mh, forge as fg
from anim import *
SHO = (HEAD['LeftUpperArm'] + HEAD['RightUpperArm']) / 2
EYE = SHO + np.array([0, -.060, .215])      # the shoulders sit a little closer to the eye than on the body, like every first person rig
CLIPS = {}
def clip(name, T, loop=True, **info):
    def d(f): CLIPS[name] = (f, T, loop, info); return f
    return d
def H(x, f, u, fd, pn, c=.2, sp=.3):
    "hand target seen from the eye: x to the left, f forward, u up; finger direction and palm normal as (left, forward, up)"
    c = (c * .8, c, c, c) if np.isscalar(c) else c; g = lambda v: (v[0], -v[1], v[2]); return np.array([x, -f, u, *unit(g(fd)), *unit(g(pn)), *c, sp])
def mir(h): h = h.copy(); h[[0, 3, 6]] *= -1; return h
def pose(l, r, el=None, er=None, **k):
    d = P({**dict(chest=(4, 0, 0), lhs='world', rhs='world'), **k})
    for s, h, e in (('l', l, el), ('r', r, er)):
        sg = 1 if s == 'l' else -1; d[s + 'h'] = tuple(EYE + h[:3]); d[s + 'hr'] = (tuple(unit(h[3:6])), tuple(unit(h[6:9]))); d[s + 'c'] = tuple(h[9:13]); d[s + 'sp'] = float(h[13]); d[s + 'el'] = e or (sg * .75, .35, -.8)
    return d
# The phone lies across the left palm, seen from below: fingers up behind it, bent over the upper edge at their middle joints, nails to the eye, thumb on the glass.
# These are the numbers of the game, Player/Logic/HandLogic.cs (PhoneHold and Grasp.Phone): change them there and here. Axes of the phone: x to the right, y to its upper edge, z away from the eye.
PHONE = dict(wrist=(-.036, -.117, .037), fingers=(.074, .99, 0), back=(-.028, -.002, 1), bend=((3, 64, 54), (3, 69, 60), (-1, 60, 50)), fan=(4, 0, -3), thumb=((.589, -.805, .074), (.882, -.46, -.10), (.953, .171, -.25)), roll=-40)
def _hold():
    f = unit(np.array(PHONE['fingers'])); s = unit(np.cross(PHONE['back'], f)); return f, np.cross(f, s), s      # along the fingers, out of the back, to the thumb
def in_hand(v): f, b, s = _hold(); v = np.asarray(v, float); return np.array([v @ f, -(v @ s), v @ b])            # phone axes -> rest axes of the left hand (fingers +x, back +z, thumb side -y)
PH_CURL = (.46, .0, .0, .015)
def phone_view(): return np.stack([in_hand((1, 0, 0)), in_hand((0, 1, 0)), in_hand((0, 0, -1))], 1)      # picture's right, up, towards the eye
def phone_axes(): v = phone_view(); return np.stack([-v[:, 1], v[:, 0], v[:, 2]], 1)      # the model stands upright: its top becomes the picture's right
PH_AT = in_hand(-np.array(PHONE['wrist']) + [0, 0, .0045])
def grasp():
    "finger bone of the left hand -> rotation against the hand"
    X, Z, T_ = np.array([1., 0, 0]), np.array([0, 0, 1.]), np.array([0, -1., 0]); G = {}
    for i, n in enumerate(('Index', 'Middle', 'Ring')):
        R = axis_rot(Z, np.radians(-PHONE['fan'][i])).copy()
        for k, j in enumerate(('Proximal', 'Intermediate', 'Distal')): R = R @ axis_rot(T_, np.radians(-PHONE['bend'][i][k])); G[f'Left{n}{j}'] = R
    R = np.eye(3); h = HEAD
    for i, j in enumerate(('Proximal', 'Intermediate', 'Distal')):
        a = unit(h['LeftThumb' + ('Intermediate' if i == 0 else 'Distal')] - h['LeftThumb' + ('Proximal' if i == 0 else 'Intermediate')]); t = PHONE['thumb'][i]; to = unit(X * t[0] + Z * t[1] + T_ * t[2]); fr = R @ a; c = np.cross(fr, to); R = axis_rot(to, np.radians(-PHONE['roll'] * (.4, .6, 0)[i])) @ axis_rot(unit(c), np.arctan2(np.linalg.norm(c), fr @ to)) @ R; G['LeftThumb' + j] = R
    return G
def grasped(name, R):
    "the fingers of every take that holds the phone; R = frames x bones x 3 x 3"
    if 'phone' in name:
        h = R[:, NAMES.index('LeftHand')]
        for n, g in grasp().items(): R[:, NAMES.index(n)] = h @ g
    return R
def grip(at):
    "phone centre and tilt in view -> left hand target: at = (left, forward, up, roll deg, pitch deg, yaw deg)"
    c = np.array([at[0], -at[1], at[2]]); n = unit(-c); n = rz(at[5]) @ rx(at[4]) @ n; u = unit(np.array([0, 0, 1.]) - n * n[2]); u = axis_rot(n, np.radians(at[3])) @ u; W = np.stack([np.cross(u, n), u, n], 1); R = W @ phone_view().T; w = c - R @ PH_AT; return np.r_[w, R @ [1, 0, 0], R @ [0, 0, -1], PH_CURL, .16]
PH_UP = (.010, .300, -.078, 2, 0, 0); PH_NEAR = (.050, .270, -.230, 12, 18, 0)
CAM = H(-.150, .305, -.128, (.10, 1, .16), (1, -.10, -.05), (.40, .42, .46, .50), .12)
def shake(t, T, a, seed, hs=(5, 7, 9)): return np.r_[[a * wob(t, T, seed + i, hs) for i in range(3)], np.zeros(11)]
LOW = H(.170, .300, -.275, (-.22, 1, .12), (-.92, .1, -.42), (.18, .26, .32, .38), .25); LOWR = mir(LOW)
OFF = H(.185, .180, -.42, (-.05, 1, -.35), (-1, 0, -.2), (.2, .3, .36, .42), .2); OFFR = mir(OFF)
def breathe(t, T, a=.004, seed=0): b = S(t, T); return np.r_[a * .3 * wob(t, T, seed), a * .4 * b, a * b, np.zeros(11)]
@clip('fp_idle', 6.0)
def f(t, T=6.0):
    l = LOW + breathe(t, T / 2, .005, 1); r = LOWR + breathe(t - .12, T / 2, .005, 4); k = pulse(t, 2.2, 2.7, 3.3, 4.0); r[10:13] += .30 * k * np.array([1, .8, .6]); l[10:13] += .10 * pulse(t, 4.0, 4.5, 4.9, 5.6); return pose(l, r)
@clip('fp_breathe', 3.0, note='hands held close, shaking')
def f(t, T=3.0):
    b = S(t, T / 2); L = H(.085, .285, -.215, (-.38, .55, .75), (-.80, .35, -.35), (.35, .34, .42, .50), .2); R = H(-.075, .270, -.235, (.42, .55, .68), (.80, .35, -.30), (.35, .40, .48, .55), .2)
    d = np.r_[0, .004 * b, .011 * b, np.zeros(11)]; return pose(L + d + shake(t, T, .0032, 1), R + d + shake(t, T, .0032, 11), spine=(1.2 * b, 0, 0))
@clip('fp_run', .6333, speed=4.3)
def f(t, T=.6333):
    def arm(ph):
        u = .5 + .5 * np.sin(2 * np.pi * ph); a = H(.200, .150, -.360, (-.18, 1, .15), (-1, .05, -.15), .62, .1); b = H(.115, .345, -.165, (-.42, .72, .62), (-.90, .25, -.25), .70, .1); h = lerp(a, b, u); h[2] += .020 * np.sin(4 * np.pi * ph + .6); return h
    ph = t / T; return pose(arm(ph), mir(arm(ph + .5)), chest=(6, 9 * S(t, T), 0), hip=(0, 0, .012 * np.cos(4 * np.pi * ph)))
def phone_seq(k): return keys(k, [(0, OFF), (.38, grip(PH_NEAR)), (.80, grip(PH_UP) + np.r_[0, .012, .014, np.zeros(11)]), (1.0, grip(PH_UP))])
def right_low(t, T): return LOWR + np.r_[-.03, -.03, -.05, np.zeros(11)] + breathe(t, T, .004, 2)
@clip('fp_phone_raise', .70, False, note='from below the frame to fp_phone_hold frame 0')
def f(t, T=.70): return pose(phone_seq(t / T), right_low(0, 4))
def hold(t, T, base): return base + np.r_[.0022 * (wob(t, T, 3) - wob(0, T, 3)), .0015 * (wob(t, T, 4) - wob(0, T, 4)), .0032 * S(t, T / 2) + .0014 * (wob(t, T, 5) - wob(0, T, 5)), np.zeros(11)]
@clip('fp_phone_hold', 4.0, note='phone held sideways in the left hand, wide screen square to the eye, low in the view; the right hand stays free for the torch')
def f(t, T=4.0): h = hold(t, T, grip(PH_UP)); h[9] += .10 * pulse(t, 1.6, 1.8, 1.9, 2.2); return pose(h, right_low(t, T))
@clip('fp_phone_lower', .55, False)
def f(t, T=.55): return pose(phone_seq(1 - t / T), right_low(0, 4))
@clip('fp_camcorder_hold', 4.0, note='camcorder in the right hand (strap side), lens forward; model origin = PropR')
def f(t, T=4.0): return pose(LOW + breathe(t, T, .004, 2), hold(t, T, CAM), chest=(4, -3, 0))
@clip('fp_camcorder_raise', .80, False)
def f(t, T=.80): return pose(LOW + breathe(0, 4, .004, 2), keys(t / T, [(0, OFFR), (.45, CAM + np.r_[-.03, -.05, -.13, np.zeros(11)]), (.82, CAM + np.r_[0, .008, .010, np.zeros(11)]), (1.0, CAM)]), chest=(4, -3, 0))
@clip('fp_interact', .80, False, contact=.33, note='index finger touches at (-0.06 right, 0.47 forward, -0.09 down) metres from the eye')
def f(t, T=.80):
    pt = (.62, .06, .72, .80); A0 = H(-.150, .320, -.210, (.10, 1, .22), (.45, -.05, -.9), pt, .1); B0 = H(-.080, .372, -.115, (.06, 1, .08), (.38, 0, -.92), pt, .1)
    r = keys(t, [(0, LOWR), (.18, A0), (.33, B0), (.42, B0 + np.r_[0, .012, 0, np.zeros(11)]), (.80, LOWR)]); return pose(LOW + np.r_[.03, -.03, -.05, np.zeros(11)] + breathe(0, 4, .004, 2), r, chest=(4 + 3 * pulse(t, .05, .33, .45, .8), 6 * pulse(t, .05, .33, .45, .8), 0))
@clip('fp_repair', 3.0, note='left hand steadies, right hand turns a tool; work point 0.42 m ahead, 0.20 m below the eye')
def f(t, T=3.0):
    L = H(.085, .315, -.215, (-.62, .72, .10), (-.30, .35, -.88), (.45, .42, .46, .50), .25) + shake(t, T, .0012, 3, (3, 5)); q = (t % 1.0); tw = keys(q, [(0, -28), (.55, 42), (.70, 42), (1.0, -28)], 1.0); op = pulse(q, .60, .70, .88, .98)
    fd = unit([.35, .90, .0]); pn = rx(0) @ unit([.25, .30, -.9]); from_ = axis_rot(unit([fd[0], -fd[1], fd[2]]), np.radians(-tw)); g = lambda v: np.array([v[0], -v[1], v[2]]); R = H(-.075, .300 - .008 * op, -.185, fd, g(from_ @ g(pn)), (.55 - .15 * op, .58 - .22 * op, .62 - .22 * op, .66 - .22 * op), .1)
    return pose(L, R + shake(t, T, .0012, 7, (3, 5)), chest=(7, 1.5 * np.sin(np.radians(tw)), 0))
@clip('fp_hold_hand', 4.0, note='left hand is held at (0.24 left, 0.36 forward, -0.16) metres from the eye')
def f(t, T=4.0):
    k = .10 * pulse(t, 1.4, 1.7, 2.3, 2.9); L = H(.205, .300, -.215, (.28, .90, .35), (.60, .25, -.78), (.42 + k, .48 + k, .52 + k, .56 + k), .05); sw = np.r_[.006 * S(t, T), .004 * C(t, T, .1), .007 * S(t, T, .2, 2), np.zeros(11)]; return pose(L + sw, LOWR + np.r_[-.02, -.03, -.03, np.zeros(11)] + breathe(t, T, .004, 6), chest=(4, 4, 0))
@clip('fp_cover_eyes', 1.6, False, note='ends with the hands over the eyes and small gaps between the fingers; hold the last frame')
def f(t, T=1.6):
    C_ = H(.082, .150, -.105, (-.30, .06, 1), (-.10, -1, .05), (.12, .06, .06, .08), .55); up = H(.110, .235, -.15, (-.25, .45, .9), (-.35, -.9, .1), (.2, .25, .28, .3), .6)
    k = [(0, LOW), (.30, up), (.52, C_), (.75, C_ + np.r_[-.006, .006, .004, np.zeros(11)]), (1.6, C_)]; l = keys(t, k); r = keys(max(t - .05, 0), k); q = ease(t, .5, .7); return pose(l + shake(t, T, .0016 * q, 1, (6, 9, 11)), mir(r) + shake(t, T, .0016 * q, 5, (6, 9, 11)), el=(.8, .1, -.7), er=(-.8, .1, -.7))
@clip('fp_pose', 4.0, note='shop dummy pose, almost frozen')
def f(t, T=4.0):
    L = H(.235, .285, -.105, (.35, .35, .88), (-.55, .75, .10), (.10, .06, .12, .22), .35); R = H(-.190, .330, -.190, (.55, .80, -.12), (.10, .15, -1), (.08, .05, .10, .16), .25); return pose(L + shake(t, T, .0009, 1, (4, 9, 11)), R + shake(t, T, .0009, 8, (4, 9, 11)))


# ---------------------------------------------------------------- geometry
def arms(res):
    "sleeves from the simulated jacket with the hoodie's cuff looking out of it, hands and forearms from the base mesh, one step finer than on the body model"
    import person as ps, cast, skin, export as ex, garment as gm, workwear as ww
    class Stop(Exception): pass
    wear, box = ps.wear, {}
    def hook(P, src, look, pick=None, levels=2, low=1, tris=None, **k):
        box['P'] = P; box['n'] = box.get('n', 0) + 1
        if box['n'] != 4: return wear(P, src, look, pick, levels, low, None if box['n'] == 2 else tris, **k)
        k['rect'] = (0, 0, 1, 1); k['res'] = res; g = wear(P, src, look, pick, levels, low, None, **k); raise Stop
    ps.wear = hook
    try: cast.danny(res)
    except Stop: pass
    ps.wear = wear; P = box['P']; nm = P.nm; ai = {s: [i for i, n in enumerate(nm) if n.startswith(s) and any(b in n for b in ('UpperArm', 'LowerArm', 'Hand', 'Thumb', 'Index', 'Middle', 'Ring', 'Little'))] for s in ('Left', 'Right')}; coat, hood = P.pieces[-1], P.pieces[1]
    def cut(p, f=None): w = np.maximum(p.W[:, ai['Left']].sum(1), p.W[:, ai['Right']].sum(1)); q = p.f; k = (w[np.maximum(q, 0)] > .55).all(1); fi, ids = fg.compact(q[k], p.v)[:2]; return ex.Piece(p.v[ids], fi, p.uv[k], p.n[ids], p.W[ids], p.mat, p.ao[ids], None, 'Arms')
    def arm(p): w = np.maximum(p.W[:, ai['Left']].sum(1), p.W[:, ai['Right']].sum(1)); return np.where(p.f >= 0, w[np.maximum(p.f, 0)] > .55, True).all(1)
    ends = [(mh.joint(P.v, s + '-hand'), unit(mh.joint(P.v, s + '-elbow') - mh.joint(P.v, s + '-hand'))) for s in ('l', 'r')]; far = np.min([np.where(np.linalg.norm(hood.v - a, axis=1) < .16, (hood.v - a) @ u, 9.) for a, u in ends], 0)
    seen = np.where(hood.f >= 0, far[np.maximum(hood.f, 0)] < .046, True).all(1) & arm(hood); L_ = []      # the hoodie: only what looks out of the jacket's cuff
    for p, k, rc in ((coat, arm(coat), (0, 0, .82, 1)), (hood, seen, (.82, 0, 1, 1))): g = p.g; gm.pack(g, int(round((rc[2] - rc[0]) * res)), res, k); p.uv = ex.rect_uv(g.low['uv'], rc); p.f_ = k; L_.append((g.img, rc))
    P.cuff = ((.82, 0, 1, 1), True); L_[1] = (ww.cuff_sheet(int(round(.18 * res)), res, cast.DUCK, cast.RED, True), P.cuff[0]); P.pieces = []; P.atl = dict(_cloth=L_)
    def only(p): f, ids = fg.compact(p.f[p.f_], p.v)[:2]; return ex.Piece(p.v[ids], f, p.uv[p.f_], p.n[ids], p.W[ids], p.mat, p.ao[ids], None, 'Arms')
    sl, sl2 = only(coat), only(hood); c4 = cast.cuffs(P, sl, sl2, 48, 'Arms'); d = np.full(len(P.v), 9.)
    for s in ('l', 'r'): a, b = mh.joint(P.v, s + '-hand'), mh.joint(P.v, s + '-elbow'); u = unit(b - a); t = (P.v - a) @ u; r = np.linalg.norm(P.v - a - t[:, None] * u, axis=1); d = np.minimum(d, np.where(r < .14, t, 9))
    P.hide = d > .095; keep = dict(skin.RECT); skin.RECT.update(hands=(0, .5, 1, 1), body=(0, 0, .1, .1), head=(.2, 0, .3, .1)); P.c['hand_tris'] = 10 ** 6; P.trees = [fg.bvh(p.v, fg.tris(p.f)[0]) for p in (hood, coat)]; ps.skin_pieces(P, res); skin.RECT.update(keep); sk = [cut(p) for p in P.pieces if p.obj == 'Body' and p.mat == 'skin']; sk = max(sk, key=lambda p: len(p.f))
    sb = fg.subdivide(sk.f, len(sk.v), sk.uv, 1); v = sb.S @ sk.v; W = sb.S @ sk.W; e = np.zeros(len(v)); v2, f2, u2, W2 = gm.decimate(v, sb.f, sb.uv, W, 11000, None); from scipy.spatial import cKDTree
    n = fg.normals(v, sb.f); i = cKDTree(v).query(v2)[1]; hand = ex.Piece(v2, f2, u2 * [1, 2] - [0, 1], n[i], W2, 'skin', (sb.S @ sk.ao)[i], None, 'Arms'); A = {k: a[a.shape[0] // 2:] for k, a in P.atl['skin'].items()}; ps.cloth_atlas(P, 'cloth', res); return P, [hand, sl] + c4, dict(skin=A, cloth=P.atl['cloth'])
def phone(P):
    "a phone from the year of the story: glass front with a thin bezel, metal frame, two lenses on the back, a case scuffed at the corners"
    import props as pr, export as ex; S_ = type('S', (), {})(); S_.atl = {}; tr = pr.Trim(S_, 'phone', (0, 0, 1, 1), 4, 512); glass, frame, back, lens, ring_, blk = tr.patch((.020, .021, .024), .93, 0, None, 0, .02), tr.patch((.33, .34, .36), .62, .92, 'brush'), tr.patch((.085, .10, .125), .46), tr.patch((.015, .016, .03), .95, 0, None, 0, .02), tr.patch((.20, .20, .21), .60, .9, 'brush'), tr.patch((.03, .03, .032), .35); out = []
    def add(v, f, uv, rect): out.append(ex.Piece(v, f, ex.rect_uv(np.clip(uv, 0, 1), rect), fg.normals(v, f), np.repeat(np.eye(len(P.nm))[[P.nm.index('LeftHand')]], len(v), 0), 'phone', np.ones(len(v)), None, 'Phone'))
    def slab(w, h, z0, z1, r, b, seg=6):
        "rounded rectangle plate with bevelled rims: rings of outline points from back to front"
        a = np.radians(np.linspace(0, 90, seg + 1)); q = np.concatenate([np.stack([sx * (w / 2 - r) + r * np.cos(a + k * np.pi / 2), sy * (h / 2 - r) + r * np.sin(a + k * np.pi / 2)], 1) for k, (sx, sy) in enumerate(((1, 1), (-1, 1), (-1, -1), (1, -1)))]); m = len(q); n = q - np.sign(q) * [w / 2 - r, h / 2 - r]; n = unit(n); L = [(b, z0), (b * .3, z0 + b * .3), (0, z0 + b), (0, z1 - b), (b * .3, z1 - b * .3), (b, z1)]; v = np.concatenate([np.c_[q - n * o, np.full(m, z)] for o, z in L]); f = np.array([[i * m + j, i * m + (j + 1) % m, (i + 1) * m + (j + 1) % m, (i + 1) * m + j] for i in range(5) for j in range(m)]); c = len(v); v = np.vstack([v, [0, 0, z0], [0, 0, z1]]); cap = [[(j + 1) % m, j, c, -1] for j in range(m)] + [[5 * m + j, 5 * m + (j + 1) % m, c + 1, -1] for j in range(m)]; f = np.vstack([f, cap]); uv = np.stack([v[f][..., 0] / w + .5, v[f][..., 1] / h + .5], -1); return v, f, uv
    w, h = .0745, .1530; add(*slab(w, h, -.0052, .0036, .0105, .0016), back); add(*slab(w - .0022, h - .0022, -.0010, .0040, .0098, .0006), frame); add(*slab(w - .0050, h - .0050, .0030, .0043, .0086, .0004), glass); v, f, uv = slab(.031, .033, -.0072, -.0050, .008, .0008); add(v + [.0165, .0545, 0], f, uv, back)
    for x, y in ((.0240, .0620), (.0095, .0475)): v, f, uv = pr.lathe([(0, .0030), (.0046, .0030), (.0050, .0026)], (x, y, -.0052), (0, 0, -1), 16); add(v, f, uv, lens); v, f, uv = pr.lathe([(.0050, .0026), (.0056, .0031), (.0062, .0030), (.0064, .0010)], (x, y, -.0052), (0, 0, -1), 16); add(v, f, uv, ring_)
    for y, l in ((.030, .011), (.006, .020)): v, f, uv = pr.rbox((.0016, l, .0026), 1, .5); add(v + [w / 2, y, -.0006], f, uv, frame)
    v, f, uv = pr.rbox((.013, .0008, .0004), 0, .4); add(v + [0, .0722, .0043], f, uv, blk); q = np.array([[-.0338, -.0705, .00445], [.0338, -.0705, .00445], [.0338, .0705, .00445], [-.0338, .0705, .00445]]); scr = ex.Piece(q, np.array([[0, 1, 2, 3]]), np.array([[[0, 1], [0, 0], [1, 0], [1, 1.]]]),      # wide picture: u runs along the phone
        np.tile([0, 0, 1.], (4, 1)), np.repeat(np.eye(len(P.nm))[[P.nm.index('LeftHand')]], 4, 0), 'phone_screen', np.ones(4), None, 'Phone')
    out.append(scr); Q = phone_axes(); hp = HEAD['LeftHand']
    for p in out: p.v = p.v @ Q.T + PH_AT + hp; p.n = p.n @ Q.T
    return out, tr.A
def build(res=2048):
    import skel, export as ex
    P, a, atl = arms(res); ph, A = phone(P); atl['phone'] = A; atl['phone_screen'] = dict(BC=np.full((4, 4, 3), .35), N=np.tile(np.array([0, 0, 1.]), (4, 4, 1)), MOS=np.zeros((4, 4, 4)))
    # everything into the rest pose now, then an identity rig: the phone is modelled in rest space already
    I = {n: np.eye(4) for n in P.M}
    for p in a: w = ex.top4(p.W); p.v, p.n = skel.apply(P.B, P.M, w, p.v, p.n)
    return P, a + ph, atl, I
def cached(P, ps_, atl, I): import export as ex; ex.cache(mh.CACHE + '/Danny_FP_view.npz', 'Danny_FP', ps_, P.B, I, atl)
def main(res=2048, base=None):
    import bpy, view, export as ex, anims
    from paths import OUT
    t0 = time.time(); view.reset(); P, pcs, atl, I = build(res); cached(P, pcs, atl, I); out = (base or OUT) + '/Danny_FP'; os.makedirs(out, exist_ok=True); mats = {}
    for m, k in (('skin', 'Hands'), ('cloth', 'Sleeves'), ('phone', 'Phone')): b = f'T_Danny_FP_{k}'; ex.save_atlas(atl[m], f'{out}/{b}'); mats[m] = dict(BC=b + '_BC.png', N=b + '_N.png', MOS=b + '_MOS.png')
    bpy.context.scene.render.fps = FPS
    for p in pcs: p.v = p.v - EYE
    B0 = {n: (a, h - EYE, t - EYE) for n, (a, h, t) in P.B.items()}; arm = anims.rig(ex.skel.export_bones(B0)); objs = [arm]; info = {}
    for g in ('Arms', 'Phone'): o, t, _ = ex.mesh_object('Danny_FP', g, [p for p in pcs if p.obj == g], B0, I, arm); objs.append(o); info[o.name] = t
    C = {k: (*bake(f, T), loop, i) for k, (f, T, loop, i) in CLIPS.items()}; [grasped(k, C[k][0]) for k in C]; B1 = ex.skel.export_bones(B0)
    for k in sorted(C): anims.add_clip(arm, B1, k, C[k][0], C[k][1] - EYE)
    sc = bpy.context.scene; sc.frame_start, sc.frame_end = 0, 200; sc.frame_set(-10); ex.fbx(out + '/Danny_FP.fbx', objs, True); anims.manifest(out + '/Danny_FP.json', C, 'Danny_FP/Danny_FP.fbx', dict(scale=1.0, note='origin = eye. Parent to the camera with zero position and rotation. Phone in the left hand (as FpArms.cs does), torch or camcorder in the right. Hide object Danny_FP_Phone when no phone is held. Material phone_screen: quad with uv 0..1 for the live picture.', tris=info, meshes={o.name: [m.name for m in o.data.materials] for o in objs[1:]}, materials=mats)); __import__('nails').paint('Danny', base); print('done fp', info, round(time.time() - t0), 's')
def sheet(path, names, fov=92, w=420, h=250):
    from poseview import Rig; from PIL import Image; r = Rig('Danny_FP'); rows = []; f = w / 2 / np.tan(np.radians(fov / 2))
    for a in names:
        a, *n = a.split(':'); n = int(n[0]) if n else 4; fn, T, loop, _ = CLIPS[a]; row = []
        for i in range(n):
            R, Hp = solve(P(fn(T * i / (n if loop else max(n - 1, 1))))); R = grasped(a, np.stack([R[k] for k in NAMES])[None])[0]; v, nn = r.pose(R, Hp); v = v - EYE; t = r.T; ar = np.linalg.norm(np.cross(v[t[:, 1]] - v[t[:, 0]], v[t[:, 2]] - v[t[:, 0]]), axis=1); g = np.random.default_rng(1); ti = np.r_[np.arange(len(t)), g.choice(len(t), 260000, p=ar / ar.sum())]; b = g.dirichlet((1, 1, 1), len(ti)); p = np.einsum('kj,kjc->kc', b, v[t[ti]]); q = np.einsum('kj,kjc->kc', b, nn[t[ti]]); c = r.C[ti]; d = -p[:, 1]; ok = (d > .05) & (fg.dot(q, -unit(p)) > -.05); p, q, c, d = p[ok], q[ok], c[ok], d[ok]; x = (w / 2 - p[:, 0] / d * f).astype(int); y = (h / 2 - p[:, 2] / d * f).astype(int); sh = np.clip(q @ unit(np.array([.3, .6, .75])), 0, 1) * .8 + .35; col = np.clip(c * sh[:, None] * 1.2, 0, 255); im = np.full((h, w, 3), 90, 'u1'); o = np.argsort(-d); k = 3
            X = np.concatenate([x[o] + dx for dx in range(k) for dy in range(k)]); Y = np.concatenate([y[o] + dy for dx in range(k) for dy in range(k)]); CC = np.tile(col[o], (k * k, 1)); od = np.argsort(np.tile(np.arange(len(o)), k * k), kind='stable'); X, Y, CC = X[od], Y[od], CC[od]; m = (X >= 0) & (X < w) & (Y >= 0) & (Y < h); im[Y[m], X[m]] = CC[m]; row.append(im)
        rows.append(np.concatenate(row, 1))
    W_ = max(x.shape[1] for x in rows); Image.fromarray(np.concatenate([np.pad(x, ((0, 6), (0, W_ - x.shape[1]), (0, 0))) for x in rows])).save(path)
if __name__ == '__main__':
    a = sys.argv[1:]
    if a and a[0] == 'sheet': sheet(a[1], a[2:])
    else: main(int(a[0]) if a else 2048, a[1] if len(a) > 1 else None)
