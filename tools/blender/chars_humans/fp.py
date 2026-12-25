"""python fp.py [--draft] [--anim] -> Danny_FP/Danny_FP.fbx: Danny's sleeves + hands + phone on the shared skeleton, origin = the eye, facing +Z, with all fp_ clips."""
import sys, os, json, time; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, numpy as np, pipeline as pl, chars, skel, anim, anims, build
from anim import *
from wear import *
OUTD = build.OUT + '/Danny_FP'
EYE = np.array([0, -.055, 1.500])          # the shoulders sit a little closer to the eye than on the body, like every first person rig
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
def shake(t, T, a, seed, hs=(5, 7, 9)): return np.r_[[a * wob(t, T, seed + i, hs) for i in range(3)], np.zeros(11)]
LOW = H(.170, .300, -.275, (-.22, 1, .12), (-.92, .1, -.42), (.18, .26, .32, .38), .25); LOWR = mir(LOW)
OFF = H(.185, .180, -.42, (-.05, 1, -.35), (-1, 0, -.2), (.2, .3, .36, .42), .2); OFFR = mir(OFF)
PHONE = H(-.128, .315, -.205, (.62, .30, .74), (.42, -.90, .05), (.50, .40, .43, .46), .25)      # palm behind the phone, thumb up its right edge
PHONEN = H(-.150, .260, -.330, (.55, .60, .45), (.45, -.70, .45), (.50, .40, .43, .46), .25)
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
def phone_seq(k, t, T): return keys(k, [(0, OFFR), (.38, PHONEN), (.80, PHONE + np.r_[0, .012, .014, np.zeros(11)]), (1.0, PHONE)])
def left_low(t, T): return LOW + np.r_[.03, -.03, -.05, np.zeros(11)] + breathe(t, T, .004, 2)
@clip('fp_phone_raise', .70, False, note='from below the frame to fp_phone_hold frame 0')
def f(t, T=.70): return pose(left_low(0, 4), phone_seq(t / T, t, T))
def hold(t, T): return PHONE + np.r_[.0022 * wob(t, T, 3), .0015 * wob(t, T, 4), .0032 * S(t, T / 2) + .0014 * wob(t, T, 5), np.zeros(11)] - np.r_[.0022 * wob(0, T, 3), .0015 * wob(0, T, 4), .0014 * wob(0, T, 5), np.zeros(11)]
@clip('fp_phone_hold', 4.0)
def f(t, T=4.0): h = hold(t, T); h[9] += .12 * pulse(t, 1.6, 1.8, 1.9, 2.2); return pose(left_low(t, T), h)
@clip('fp_phone_lower', .55, False)
def f(t, T=.55): return pose(left_low(0, 4), phone_seq(1 - t / T, t, T))
@clip('fp_interact', .80, False, contact=.33, note='index finger touches at (-0.06 right, 0.47 forward, -0.09 down) metres from the eye')
def f(t, T=.80):
    pt = (.62, .06, .72, .80); A0 = H(-.150, .320, -.210, (.10, 1, .22), (.45, -.05, -.9), pt, .1); B0 = H(-.080, .372, -.115, (.06, 1, .08), (.38, 0, -.92), pt, .1)
    r = keys(t, [(0, LOWR), (.18, A0), (.33, B0), (.42, B0 + np.r_[0, .012, 0, np.zeros(11)]), (.80, LOWR)]); return pose(left_low(0, 4), r, chest=(4 + 3 * pulse(t, .05, .33, .45, .8), 6 * pulse(t, .05, .33, .45, .8), 0))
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

def phone_part(c):
    "modelled in the hand: placed where fp_phone_hold wants it, then carried back to the modelling pose"
    R, Hp = solve(pose(LOW, PHONE)); import clips; pos = clips.fkpos(R, Hp); n = 'RightHand'; h = EYE + PHONE[:3]; v = lambda x, f_, u: np.array([x, -f_, u])
    cen = EYE + v(-.088, .372, -.082); up = unit(v(.10, .10, 1)); nz = unit(v(.10, -1, .10)); nz = unit(nz - up * (nz @ up)); xx = np.cross(up, nz); Q = np.stack([xx, up, nz], 1)      # x right to left of the screen seen from behind, y up, z = screen normal
    G = np.eye(4); G[:3, :3] = R[n]; G[:3, 3] = pos[n] - R[n] @ c.B[n][1]; X = c.M[n] @ np.linalg.inv(G); D = np.eye(4); D[:3, :3] = Q; D[:3, 3] = cen; Z = X @ D; Rm, o = Z[:3, :3], A(Z[:3, 3]); Mi = A(Rm); loc = lambda p: (p - o) @ Mi
    rr = box((0, 0, 0), (.0370, .0760, .0046), .0042); cam = union(box((.0185, .052, -.0052), (.0125, .0150, .0016), .0015), *[ellipsoid((.0185, .052 + d, -.0070), (.0052, .0052, .0016)) for d in (-.007, .007)], k=.0006); btn = box((-.0372, .020, 0), (.0010, .011, .0014), .0009)
    f0 = lambda p: np.minimum(np.minimum(rr(loc(p)), cam(loc(p))), btn(loc(p)))
    corner = np.array([[x, y, z] for x in (-.045, .045) for y in (-.085, .085) for z in (-.014, .014)]) @ Rm.T + Z[:3, 3]
    scr = lambda q: np.maximum(np.abs(q[:, 0]) - .0345, np.abs(q[:, 1]) - .0735)
    def col(p, nn):
        q = loc(p); r = np.tile(A((.085, .09, .105)), (len(p), 1)); fr = q[:, 2] > .0040; r = blend(r, (.02, .02, .025), fr * smoothstep(.0008, -.0004, scr(q))); r = blend(r, (.16, .17, .20), (np.abs(q[:, 2]) < .0030) * (np.abs(rr(q)) < .002)); r = blend(r, (.03, .03, .05), (cam(q) < .0004) * (np.hypot(q[:, 0] - .0185, np.abs(q[:, 1] - .052) - .007) < .0042)); return r
    P_ = Part('phone', f0, corner.min(0) - .004, corner.max(0) + .004, .0016, 1800, col, c.W.rigid(n), smooth=lambda p, nn: np.where(loc(p)[:, 2] > .0040, .94, .72), metal=lambda p, nn: ((np.abs(loc(p)[:, 2]) < .0030) * .9), mat='phone', obj='Phone', uv='smart', density=.9, atlas='arms'); c.parts.append(P_)
    # a clean quad for the live screen, uv 0..1, u to the right as Danny sees it
    q = np.array([[-.0340, -.0730, .00485], [.0340, -.0730, .00485], [.0340, .0730, .00485], [-.0340, .0730, .00485]]); W = q @ Rm.T + Z[:3, 3]; nrm = Rm @ [0, 0, 1]; return W, np.tile(nrm, (4, 1)), D
def parts(draft):
    c = chars.danny(sleeves_only=True); keep = []
    for p in c.parts:
        if p.name == 'hoodie':
            def m(v): t, th, d, sd = c.arm(v); return (t > .035) & (d < .095) & (np.abs(v[:, 0]) > .150)
            p.mask = m; p.tris = 17000; p.cell = .0050; p.name = 'sleeves'; p.density = 1.0; keep.append(p)
        if p.name == 'hands': p.tris = 9000; p.cell = .0024; p.density = 1.5; keep.append(p)
    for p in keep: p.atlas = 'arms'; p.obj = 'Arms'; p.hide = ()
    c.parts = keep; q = phone_part(c); return c, q
def main(draft=False, only_anim=False):
    t0 = time.time(); bpy.ops.wm.read_factory_settings(use_empty=True); os.makedirs(OUTD, exist_ok=True); c, (sv, sn, D) = parts(draft); c.B = dict(c.B)
    bs = build.parts('danny_fp', c, [] if only_anim else None); mask_note = None
    pl.pack(bs, 2048); 
    V = np.concatenate([b.pos for b in bs]); off = np.cumsum([0] + [len(b.pos) for b in bs]); T = np.concatenate([b.t + off[i] for i, b in enumerate(bs)]); pre = json.load(open(OUTD + '/Danny_FP.json')) if only_anim else None
    tex = pre['materials']['skin'] if only_anim else pl.bake(bs, 1024 if draft else 2048, V, T, 'Danny_FP', OUTD)
    s = pl.Built(); s.P = Part('screen', None, None, None, 0, 2, None, c.W.rigid('RightHand'), mat='phone_screen', obj='Phone'); s.v = s.pos = sv.astype('f'); s.n = s.nn = sn.astype('f'); s.t = np.array([[0, 1, 2], [0, 2, 3]]); uv = np.array([[0, 0], [1, 0], [1, 1], [0, 1]], float); s.uv = uv[s.t]; s.W = c.W.rigid('RightHand')(s.pos)
    bs = bs + [s]; sh = np.eye(4); sh[:3, 3] = -EYE; si = np.linalg.inv(sh)
    for b in bs: b.pos = b.pos - EYE.astype('f')
    B = {n: (p, h - EYE, t - EYE) for n, (p, h, t) in c.B.items()}; M = {n: sh @ m @ si for n, m in c.M.items()}
    arm = anims.rig(B); objs = pl.assemble('Danny_FP', bs, B, M, arm)
    for k, (f, T_, loop, info) in CLIPS.items(): anims.add_clip(arm, B, k, f, T_)
    sc = bpy.context.scene; sc.render.fps = 30; sc.frame_start, sc.frame_end = 0, 200; sc.frame_set(-10); pl.export_fbx(OUTD + '/Danny_FP.fbx', [arm] + objs, True)
    mats = {m: tex for m in ('skin', 'cloth', 'phone')}
    anims.manifest(OUTD + '/Danny_FP.json', CLIPS, 'Danny_FP/Danny_FP.fbx', dict(note='origin = eye. Parent to the camera with zero position and rotation. Hide object Danny_FP_Phone when no phone is held. Material phone_screen: quad with uv 0..1 for the live picture.', tris={o.name: len(o.data.polygons) for o in objs}, meshes={o.name: [m.name for m in o.data.materials] for o in objs}, materials=mats))
    print('done fp', sum(len(o.data.polygons) for o in objs), 'tris', round(time.time() - t0), 's')
if __name__ == '__main__': main('--draft' in sys.argv, '--anim' in sys.argv)
