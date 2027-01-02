"""The movements the last chapters ask for. Every clip is written for the body that plays it, at the place where the scene puts it, in metres:
x = the player's left, -y = in front, z = up, root at 0. Hands are wrists. Poses are keys on a smooth line; the eyes go first, then the head, then the body.
python p2_moves.py sheet out.png clip[,clip] [yaw] [frames] [t0-t1]   |   python p2_moves.py export"""
import numpy as np, anim, clips, sys
from anim import P, sm, ease, pulse, lerp, S, C, wob, unit, keys
anim.hipz = lambda d: d
import p2_rigs
MOVES = {}
def move(name, who, T, loop=False, partner=None, **info):
    def d(f): MOVES[name] = dict(f=f, who=who, T=T, loop=loop, partner=partner, info=info); return f
    return d
H = lambda n: anim.HEAD[n]
def W(hip=None, hipr=(0, 0, 0), L=None, R=None, FL=None, FR=None, **k):
    "hip = absolute place of the pelvis; L / R = (wrist, finger direction, palm, elbow direction, curl); FL / FR = (x, y, lift, pitch, yaw) absolute"
    d = P(hipr=hipr); 
    if hip is not None: d['hip'] = tuple(np.array(hip, float) - H('Hips'))
    for s, h, l in ((1, L, 'l'), (-1, R, 'r')):
        if h is not None:
            w, f, p, e, c = h; d[l + 'hs'] = 'world'; d[l + 'h'] = tuple(w); d[l + 'hr'] = (tuple(unit(np.array(f, float))), tuple(unit(np.array(p, float)))); d[l + 'el'] = tuple(unit(np.array(e, float))); d[l + 'c'] = (c * .7, c, c, c) if np.isscalar(c) else c
    for n, q, l in (('LeftFoot', FL, 'l'), ('RightFoot', FR, 'r')):
        if q is not None: x, y, lift, pitch, yaw = q; a = clips.foot(x - H(n)[0], y - H(n)[1], lift, pitch, yaw); d[l + 'f'], d[l + 'fr'], d[l + 'toe'] = a
    d.update(k); return d
LEAD = dict(eyes=.16, gaze=.09, gazek=.09, neck=.07, head=.07, hip=.03, hipr=.03, spine=.015, lc=-.03, rc=-.03)
DEF = dict(lc=(.18, .25, .25, .25), rc=(.18, .25, .25, .25), gazek=1., lsp=.15, rsp=.15)
def flow(t, ks, loop=None, lead=None):
    "one smooth line through the poses, every part of the body with its own small lead or lag"
    o = P(); names = {k for _, p in ks for k in p}; ld = dict(LEAD, **(lead or {}))
    for k in names:
        v = [(a, p[k]) for a, p in ks if k in p and not isinstance(p[k], str)]
        if not v: o[k] = next(p[k] for _, p in ks if k in p); continue
        fl = [(a, np.asarray(x, float).ravel()) for a, x in v]; sh = np.asarray(v[0][1], float).shape; r = np.asarray(keys((t + ld.get(k, 0)) % loop if loop else t + ld.get(k, 0), fl, loop), float); o[k] = float(r) if sh == () else tuple(r) if len(sh) == 1 else tuple(tuple(x) for x in r.reshape(sh))
    return o
def plus(d, k, v): d[k] = tuple(np.asarray(d.get(k, (0, 0, 0)), float) + np.asarray(v, float)); return d
def alive(d, t, a=1., T=3.7, hands=True):
    "breath on top: chest, shoulders, and whatever hangs from them"
    b = a * np.sin(2 * np.pi * t / T); plus(d, 'chest', (-.9 * b, 0, 0)); plus(d, 'neck', (.5 * b, 0, 0)); plus(d, 'lsh', ()) if False else None
    for s in 'lr': d[s + 'sh'] = tuple(np.asarray(d.get(s + 'sh', (0, 0)), float) + [1.1 * b, 0])
    if hands:
        for s in 'lr': plus(d, s + 'h', (0, 0, .0022 * b))
    return d
def stand(who='Danny', **k):
    "how he stands when nothing plays, and how everybody else does"
    if who == 'Danny': d = W(H('Hips') + [.026, 0, -.014], (-1, -4, 3), ((.225, -.03, .872), (-.10, -.18, -1), (-1, -.05, .05), (.45, 1, -.2), .28), ((-.215, -.06, .885), (.14, -.30, -1), (1, -.10, .05), (-.55, 1, -.2), .36), (.095, .01, 0, 0, 7), (-.125, -.075, 0, 0, -16), spine=(6, 5, -4), chest=(0, 0, 0), gaze=(2, 0, 2), gazek=.9, lk=(.10, -1, 0), rk=(-.22, -1, 0))
    else:
        z = H('LeftUpperArm')[2] - (anim.L1 + anim.L2) * .965; x = H('LeftUpperArm')[0] + .055; d = W(H('Hips') + [-.012, 0, -.012], (0, 0, -1.5), ((x, -.045, z), (-.08, -.20, -1), (-1, -.05, .05), (.5, 1, -.2), .30), ((-x, -.055, z + .004), (.08, -.24, -1), (1, -.05, .05), (-.5, 1, -.2), .34), (H('LeftFoot')[0], -.05, 0, 0, 9), (-H('LeftFoot')[0], .015, 0, 0, -9), spine=(3, 0, 1), chest=(2, 0, 0), gaze=(3, 0, 0), gazek=.9)
    d.update(k); return d
def mix(a, **k): d = P(a); d.update(k); return d
def both(L, c=1.):
    "the same hand on the other side"
    w, f, p, e, q = L; m = lambda v: (-v[0], v[1], v[2]); return (m(w), m(f), m(p), m(e), q)
# ---------------------------------------------------------------- his mother at the door
@move('pound_glass', 'Mom', 37 / 30, True, note='fists on glass 0.50 m in front, 1.50 m up: his mother hits at 0 (left) .24 .48 .72, then leans on it and looks for him')
def f(t, T=37 / 30):
    up = (-.10, -.18, 1); IN = lambda s: (-s, -.10, .05); G = -.447
    hit = lambda s, x, z, y=G: ((s * x, y, z), (-s * .06, -.34, 1), (-s, .12, .05), (s * .75, .35, -.75), .96)
    back = lambda s: ((s * .215, -.215, 1.500), (s * .02, .30, 1), (-s, -.25, .1), (s * .95, .05, -.45), .92)
    rest = lambda s, z: ((s * .150, G + .006, z), (-s * .10, -.20, 1), (-s * .75, -.66, .05), (s * .65, .30, -.8), .72)
    feet_ = dict(FL=(.125, -.135, 0, 0, 9), FR=(-.105, .150, 0, 26, -10)); hp = lambda y, x=0, z=.775: (x, y, z)
    L_ = [(.0, hit(1, .165, 1.425)), (.045, hit(1, .165, 1.418)), (.235, back(1)), (.48, hit(1, .172, 1.415)), (.53, hit(1, .172, 1.405)), (.80, rest(1, 1.345)), (.98, rest(1, 1.335)), (1.13, back(1))]
    R_ = [(.0, back(-1)), (.24, hit(-1, .165, 1.425)), (.285, hit(-1, .165, 1.417)), (.47, back(-1)), (.72, hit(-1, .160, 1.420)), (.775, hit(-1, .160, 1.408)), (.93, rest(-1, 1.355)), (1.10, rest(-1, 1.36))]
    d = flow(t, [(a, W(L=l)) for a, l in L_], T); d.update(flow(t, [(a, W(R=r)) for a, r in R_], T))
    b = [(.0, dict(hip=hp(-.085, .010), spine=(8, -5, 0), chest=(7, -9, -2), gaze=(4, 5, 0))), (.12, dict(hip=hp(-.050, 0, .785), spine=(5, 0, 0), chest=(2, 0, 0), gaze=(1, 0, 0))), (.24, dict(hip=hp(-.085, -.010), spine=(8, 5, 0), chest=(7, 9, 2), gaze=(4, -6, 1))), (.36, dict(hip=hp(-.052, 0, .785), spine=(5, 0, 0), chest=(2, 0, 0), gaze=(1, 0, 0))), (.48, dict(hip=hp(-.088, .012), spine=(9, -5, 0), chest=(7, -9, -2), gaze=(5, 9, 2))), (.60, dict(hip=hp(-.055, 0, .782), spine=(6, 0, 0), chest=(3, 0, 0), gaze=(2, 2, 1))), (.72, dict(hip=hp(-.095, -.008, .770), spine=(10, 4, 0), chest=(8, 8, 2), gaze=(7, -4, -2))), (.93, dict(hip=hp(-.105, 0, .758), spine=(12, 1, 0), chest=(9, 1, 0), gaze=(9, 13, -5))), (1.08, dict(hip=hp(-.075, .006, .770), spine=(8, 0, 0), chest=(3, 2, 0), gaze=(3, 9, -2)))]
    d.update(flow(t, [(a, W(p.pop('hip'), (6, 0, 0), **feet_, **p)) for a, p in b], T, dict(gaze=.03, hip=.02))); d['gazek'] = .92; return d
def bar(T_, d): "hand direction for a bar that points along T_, the forearm coming from -d"; T_ = unit(np.array(T_, float)); d = np.array(d, float); return unit(d - T_ * (d @ T_))
def grip(s, w, T_, d, el, c=.86):
    "a fist round a bar: s side, bar direction on the thumb side"
    T_ = unit(np.array(T_, float)); f = bar(T_, d); n = np.cross(T_, f) if s < 0 else np.cross(f, T_); return (w, f, n, el, c)
@move('swing_down', 'Mom', 1.0667, note='a bar in her right hand comes down on a handle 0.60 m in front, 1.05 m up, at .36 s; the left hand holds and pulls the handle')
def f(t, T=1.0667):
    s0 = stand('Mom'); FT = dict(FL=(.120, -.205, 0, 0, 10), FR=(-.125, .135, 0, 8, -22)); z = H('Hips')[2]
    a = W((-.020, .015, z - .030), (0, -8, 0), ((.120, -.340, .985), (-.10, -.95, .10), (-1, -.05, -.1), (.8, .4, -.5), .35), grip(-1, (-.245, -.115, 1.185), (-.15, .35, .9), (-.1, -.6, .3), (-.8, .5, -.4)), (.112, -.155, .018, 4, 10), (-.118, .07, 0, 4, -16), spine=(4, -8, 0), chest=(1, -10, -4), gaze=(13, 0, 0))
    up = W((-.030, .045, z - .020), (-3, -12, -2), ((.062, -.490, .945), (-.35, -.93, -.05), (-.93, .30, -.1), (.8, .4, -.5), .82), grip(-1, (-.200, .035, 1.480), (-.20, .72, .62), (.0, .35, .85), (-.95, .25, -.10)), **FT, spine=(-1, -10, -3), chest=(-7, -14, -6), gaze=(15, 0, 3))
    hit = W((.004, -.062, z - .085), (8, 5, 0), ((.062, -.505, .940), (-.35, -.93, -.05), (-.93, .30, -.1), (.8, .4, -.5), .86), grip(-1, (-.050, -.425, 1.165), (.16, -.82, -.52), (.10, -.45, -.85), (-.9, .30, .10)), FL=(.120, -.205, 0, 0, 10), FR=(-.125, .135, 0, 24, -22), spine=(10, 10, 0), chest=(7, 12, 5), gaze=(26, 0, 0))
    reb = mix(hit, **W((.002, -.055, z - .076), (7, 4, 0), ((.062, -.500, .942), (-.35, -.93, -.05), (-.93, .30, -.1), (.8, .4, -.5), .88), grip(-1, (-.080, -.385, 1.225), (.08, -.92, -.05), (.10, -.55, -.6), (-.9, .3, 0)), spine=(8, 7, 0), chest=(6, 8, 3), gaze=(25, 0, 0)))
    tug = mix(hit, **W((-.004, .010, z - .070), (-2, 2, 0), ((.066, -.445, .950), (-.35, -.93, -.05), (-.93, .30, -.1), (.8, .5, -.4), .90), grip(-1, (-.150, -.290, 1.120), (-.05, -.85, .20), (.1, -.5, -.8), (-.8, .5, -.2)), spine=(1, 10, 0), chest=(0, 9, 2), gaze=(23, 0, -2)))
    end = mix(s0, **W(None, (1, 0, -1), None, grip(-1, (-.225, -.090, .880), (.05, -.96, .05), (0, -.10, -1), (-.5, 1, -.2)), gaze=(9, 0, 0)))
    d = flow(t, [(0, a), (.165, up), (.20, up), (.355, hit), (.385, hit), (.47, reb), (.63, tug), (.97, end), (T, end)], lead=dict(gaze=.05, hip=.035, hipr=.035, spine=.025, chest=.012)); return d
# ---------------------------------------------------------------- mother and son
FOR = (0, -.34)      # after the embrace his root stands here, seen from hers
@move('take_his_hand', 'Mom', 4.4, partner='hand_given', note='steps back .28 m, takes his right hand (0.06, -0.05, 1.13), turns it over, folds the fingers over the cut at 1.4, looks up at 2.9, steps in again')
def f(t, T=4.4):
    s0 = stand('Mom'); z = H('Hips')[2]; back = .270; fl, fr = H('LeftFoot')[0], -H('LeftFoot')[0]
    hug = W((0, -.020, z - .006), (2, 0, 0), ((.215, -.350, 1.250), (-.6, -.8, .1), (-.5, .8, 0), (.9, .1, -.5), .15), ((-.205, -.345, 1.205), (.6, -.8, 0), (.5, .8, 0), (-.9, .1, -.5), .15), (fl, -.02, 0, 0, 8), (fr, .02, 0, 0, -8), spine=(4, 0, 0), chest=(3, 0, 0), gaze=(-10, 0, 4))
    slide = W((.004, .090, z - .020), (0, 0, 0), ((.225, -.215, 1.140), (-.35, -.9, -.1), (-.8, .2, -.5), (.8, .5, -.5), .22), ((-.205, -.190, 1.120), (.35, -.9, -.2), (.8, .1, -.5), (-.8, .5, -.5), .22), (fl, .0, 0, 10, 8), (fr, .20, .035, 14, -8), spine=(5, 0, 0), chest=(3, 0, 0), gaze=(14, 4, 0))
    st_ = dict(FL=(fl, back - .055, 0, 0, 9), FR=(fr, back + .03, 0, 0, -9)); under = lambda x, y, zz: ((x, y, zz), (-.62, -.78, .02), (.04, .06, 1), (.8, .45, -.55), (.12, .20, .22, .24))
    top = lambda x, y, zz, c: ((x, y, zz), (.30, -.92, -.22), (.10, -.12, -1), (-.8, .5, -.35), c)
    take = W((.0, back, z - .018), (3, 0, 0), under(.118, .055, 1.085), top(-.020, .075, 1.200, (.10, .16, .16, .18)), **st_, spine=(9, 0, 0), chest=(6, 2, 0), gaze=(33, 4, 0))
    turn = mix(take, **W(None, (3, 0, 0), under(.120, .058, 1.092), top(-.014, .072, 1.182, (.12, .22, .22, .24)), spine=(10, 0, 0), chest=(8, 2, 2), gaze=(36, 5, 5)))
    fold = mix(take, **W((.0, back - .006, z - .022), (3, 0, 0), under(.112, .050, 1.100), top(-.012, .046, 1.168, (.30, .46, .50, .54)), spine=(11, 0, 0), chest=(8, 2, 0), gaze=(35, 4, 4)))
    hold = mix(take, **W((.0, back - .004, z - .020), (3, 0, 0), under(.108, .046, 1.108), top(-.012, .044, 1.172, (.34, .50, .54, .58)), spine=(10, 0, 0), chest=(8, 2, 1), gaze=(31, 3, 5)))
    look = mix(hold, spine=(6, 0, 0), chest=(3, 1, 0), gaze=(-15, 2, 5)); look2 = mix(look, gaze=(-14, 1, 2), chest=(2, 0, 0))
    go = W((.004, .130, z - .018), (4, 0, 0), ((.165, -.130, 1.135), (-.45, -.85, .1), (-.6, .2, -.7), (.8, .5, -.5), .24), ((-.155, -.120, 1.150), (.45, -.85, .1), (.6, .2, -.7), (-.8, .5, -.5), .28), (fl, .035, .030, 10, 8), (fr, back - .03, 0, 20, -8), spine=(6, 0, 0), chest=(4, 0, 0), gaze=(-10, 0, 1))
    end = mix(s0, **W((0, .01, z - .010), (1, 0, 0), ((.215, -.150, 1.020), (-.25, -.75, -.5), (-.9, .1, -.2), (.6, .8, -.3), .28), ((-.215, -.150, 1.030), (.25, -.75, -.5), (.9, .1, -.2), (-.6, .8, -.3), .30), gaze=(-10, 0, 0)))
    d = flow(t, [(0, hug), (.22, slide), (.62, take), (.98, turn), (1.42, fold), (1.95, hold), (2.45, hold), (2.95, look), (3.55, look2), (3.95, go), (4.3, end), (T, end)]); th = .012 * S(t - 1.9, .9) * pulse(t, 1.9, 2.1, 2.7, 3.0); plus(d, 'rh', (th, th * .3, 0)); return alive(d, t, .8, 3.3)
@move('hand_given', 'Danny', 4.4, partner='take_his_hand', note='the same moment for him: his right hand lies open in hers, she folds the fingers at 1.4')
def f(t, T=4.4):
    s0 = stand(); z = H('Hips')[2]; m = lambda x, y, zz: (-x, -.34 - y, zz); palm = lambda x, y, zz, c: (m(x, y, zz), (.42, -.90, .02), (.10, .10, 1), (-.75, .6, -.6), c)
    a = mix(s0, **W(None, (-1, -3, 2), None, ((-.190, -.170, 1.010), (.20, -.95, -.05), (.75, .1, .5), (-.7, .8, -.4), .34), spine=(6, 3, -2), gaze=(14, 3, 1)))
    b = mix(s0, **W(None, (-1, -2, 2), None, palm(.115, .020, 1.122, (.14, .20, .24, .28)), spine=(8, 5, -2), chest=(2, 3, 0), gaze=(26, 6, 2))); c = mix(b, **W(None, (-1, -2, 2), None, palm(.112, .018, 1.128, (.12, .16, .20, .24)), gaze=(30, 7, 3)))
    fold = mix(b, **W(None, (-1, -2, 2), None, palm(.108, .014, 1.130, (.34, .62, .66, .70)), gaze=(29, 6, 2))); hold = mix(fold, gaze=(27, 5, 0), spine=(9, 5, -2)); look = mix(fold, gaze=(18, 2, -2), spine=(7, 4, -3)); lk = mix(look, gaze=(17, 1, -3))
    d = flow(t, [(0, s0), (.35, a), (.72, b), (1.05, c), (1.45, fold), (2.1, hold), (2.8, hold), (3.15, look), (3.6, lk), (4.15, s0), (T, s0)]); return alive(d, t, .8 * pulse(t, 0, .3, 4.0, 4.35), 3.9)
@move('coat_on_him', 'Mom', 8.6, note='her coat hangs on him: she settles it on the shoulders, pulls the left sleeve (Arm.), stops at what he says, then the right one, and closes it at the neck. He stands .34 m in front, arms down')
def f(t, T=8.6):
    s0 = stand('Mom'); z = H('Hips')[2]; fl = H('LeftFoot')[0]; F0 = dict(FL=(fl, -.010, 0, 0, 9), FR=(-fl, .070, 0, 0, -9)); y = -.34
    top = lambda s, dz=0, dx=0: ((s * (.176 + dx), y + .115, 1.452 + dz), (s * .10, -.95, .10), (-s * .10, -.10, -1), (s * .95, .1, -.4), (.16, .20, .22, .24))
    slv = lambda s, zz, c=.72: ((s * .268, y + .085, zz), (s * .25, -.93, -.25), (-s * .80, -.2, -.55), (s * .9, .35, -.45), c); lap = lambda s, x, zz: ((s * x, y + .190, zz), (-s * .30, -.60, .75), (-s * .45, .80, .45), (s * .85, .2, -.65), (.40, .62, .72, .78)); arm = lambda s, zz: ((s * .250, y + .100, zz), (s * .20, -.97, .10), (-s * .9, -.25, -.1), (s * .85, .3, -.6), (.2, .30, .32, .34))
    b = lambda L, R, sp, g, hp=(0, 0), rz_=0, ch=(3, 0, 0): W((hp[0], hp[1] + .018, z - .010), (3, rz_, 0), L, R, **F0, spine=(sp, 0, 0), chest=ch, gaze=g)
    K = [(0, b(top(1, .05, .02), top(-1, .05, .02), 3, (-8, 0, 0))), (.35, b(top(1), top(-1), 4, (2, 8, 2))), (.62, b(top(1, -.004), top(-1, -.010), 5, (0, -9, -2))), (.95, b(top(1), arm(-1, 1.32), 5, (12, -14, -3), (-.01, 0), -3)), (1.30, b(top(1), slv(-1, 1.075), 9, (28, -17, -4), (-.02, 0), -6, (5, -4, -3))), (1.62, b(top(1), slv(-1, 1.195, .80), 6, (22, -16, -4), (-.02, 0), -5, (3, -4, -1))), (1.90, b(top(1), slv(-1, 1.150, .60), 7, (20, -15, -2), (-.015, 0), -4, (3, -3, -1))),
        (2.45, b(top(1, -.006), arm(-1, 1.235), 5, (6, -8, 0), (-.01, 0), -2)), (2.90, b(top(1, -.006), arm(-1, 1.240), 3, (-13, -1, 5))), (4.05, b(top(1, -.008), arm(-1, 1.238), 3, (-14, 0, 6))), (4.55, b(arm(1, 1.30), arm(-1, 1.27), 4, (4, 10, 2), (.01, 0), 2)), (5.00, b(slv(1, 1.080), arm(-1, 1.29), 9, (27, 17, 4), (.02, 0), 6, (5, 4, 3))), (5.32, b(slv(1, 1.200, .80), arm(-1, 1.30), 6, (22, 16, 4), (.02, 0), 5, (3, 4, 1))), (5.62, b(slv(1, 1.160, .60), top(-1), 6, (16, 14, 2), (.015, 0), 4, (3, 3, 1))),
        (6.15, b(lap(1, .125, 1.300), lap(-1, .120, 1.310), 6, (14, 3, 0))), (6.50, b(lap(1, .066, 1.312), lap(-1, .060, 1.322), 7, (15, 0, 2))), (6.72, b(lap(1, .060, 1.322), lap(-1, .055, 1.330), 6, (12, 0, 2))), (7.15, b(lap(1, .062, 1.318), lap(-1, .056, 1.327), 5, (-12, 0, 5))), (7.75, b(lap(1, .063, 1.315), lap(-1, .057, 1.325), 4, (-13, 0, 4))), (8.35, mix(s0, gaze=(-8, 0, 1))), (T, mix(s0, gaze=(-8, 0, 1)))]
    d = flow(t, K); return alive(d, t, .8, 3.4)
@move('hand_to_hair', 'Mom', 4.6, note='somebody looks at her: the right hand goes to the wet hair at the temple and puts a lock behind the ear, the left one closes the nightgown at the neck')
def f(t, T=4.6):
    s0 = stand('Mom'); z = H('Hips')[2]; hd = H('Head'); A = lambda x, y, zz: (hd[0] + x, hd[1] + y, hd[2] + zz)
    neck = lambda zz=1.215, c=.62: ((.055, -.185, zz), (-.80, .10, .58), (.10, .97, .15), (.75, -.10, -.75), (.42, c, c + .06, c + .1)); tem = lambda x, y, zz, c: (A(x, y, zz), (.42, .30, .86), (.80, .42, -.30), (-.75, -.55, -.75), c)
    b = lambda L, R, sp, g, hp=0, ch=(2, 0, 0): mix(s0, **W((hp, 0, z - .012), (0, 0, -1), L, R), spine=(sp, 0, 0), chest=ch, gaze=g); L0, R0 = [(s0['lh'], *s0['lhr'], s0['lel'], s0['lc']), (s0['rh'], *s0['rhr'], s0['rel'], s0['rc'])]
    K = [(0, b(L0, R0, 3, (0, 0, 0))), (.30, b(((.17, -.14, 1.00), (-.5, -.5, .4), (-.8, .5, 0), (.7, .4, -.6), .4), ((-.20, -.16, 1.07), (.2, -.3, .8), (.8, .3, 0), (-.8, .2, -.7), .36), 3, (2, -3, -2))), (.78, b(neck(1.200), tem(-.140, -.120, .055, (.20, .26, .34, .44)), 3, (6, -5, -7), -.008)), (1.05, b(neck(1.215), tem(-.128, -.085, .062, (.24, .30, .40, .50)), 3, (7, -5, -8), -.008)), (1.45, b(neck(1.218), tem(-.142, -.028, .022, (.24, .34, .44, .54)), 3, (5, -4, -6), -.008)), (1.75, b(neck(1.216), tem(-.146, -.030, -.035, (.26, .36, .46, .54)), 3, (2, -2, -3))),
        (2.25, b(neck(1.214), ((-.095, -.215, 1.180), (.70, -.05, .70), (.30, .95, .10), (-.80, .10, -.75), .46), 4, (0, 0, 0))), (3.6, b(neck(1.208, .66), ((-.090, -.218, 1.172), (.72, -.05, .68), (.30, .95, .10), (-.80, .10, -.75), .52), 4, (2, 0, 1))), (4.3, b(((.12, -.16, 1.07), (-.6, -.3, .1), (-.4, .9, 0), (.75, .2, -.7), .4), R0, 3, (3, 0, 0))), (T, b(L0, R0, 3, (3, 0, 0)))]
    d = flow(t, K); return alive(d, t, 1.0, 2.9)
@move('forehead', 'Danny', 7.0, note='she stands .37 m in front, her right side to him: his forehead goes to her temple and stays; his left hand lies between her shoulders')
def f(t, T=7.0):
    s0 = stand(); z = H('Hips')[2]; L1_ = ((.133, -.232, 1.205), (-.20, -.95, .20), (-.97, .16, .05), (.95, .25, -.40), (.10, .15, .17, .19))
    a = mix(s0, **W((.018, .030, z - .024), (2, -3, 1), ((.255, -.200, 1.080), (-.1, -.9, .3), (-.9, .2, -.3), (.8, .6, -.4), .22), None, spine=(8, 3, -2)))
    ln = lambda p, zz=0, r=0: mix(s0, **W((.004, .092, z - .062 + zz), (9, 0, 0), L1_, ((-.228, -.120, .872), (.10, -.25, -1), (1, -.10, .05), (-.55, 1, -.2), .34)), FR=None, spine=(8 + p * .4, 0, 0), chest=(5 + p * .6, 0, 0), neck=(8, 0, 2 + r), head=(11 + p, 0, 5 + r))
    for q in (s0, a): q.pop('gaze', None); q.pop('gazek', None)
    s0.update(neck=(-3, 0, 1), head=(-3, -4, 1)); a.update(neck=(3, 0, 0), head=(7, -2, 2))
    def at(p): p.pop('FR', None); return p
    d = flow(t, [(0, s0), (.42, a), (1.05, at(ln(-1))), (1.35, at(ln(.6))), (2.6, at(ln(.2, -.002, .6))), (4.1, at(ln(.8, -.001, 0))), (5.35, at(ln(0))), (6.05, a), (6.75, s0), (T, s0)], lead=dict(neck=-.02, head=-.05)); return alive(d, t, .6 * pulse(t, .3, .9, 6., 6.7), 4.2, False)
# ---------------------------------------------------------------- the glass door in The Red Light
SEAT_FEET = dict(FL=(.118, -.395, 0, 0, 10), FR=(-.128, -.255, 0, 0, -14)); PELVIS, BACK = .140, .34      # glass .34 m behind the root
def seated(**k):
    "on the floor, back on the glass: knees up, arms laid over them, nothing left to do"
    d = W((.004, PELVIS - .012, .027), (-14, -2, 0), ((.165, -.285, .505), (.10, -.72, -.68), (-.55, .55, -.62), (.9, .25, -.3), .30), ((-.170, -.170, .520), (-.32, -.60, -.74), (.35, .62, -.70), (-.95, .3, -.2), .34), **SEAT_FEET, spine=(9, 2, 1), chest=(10, 1, 0), neck=(6, 0, 0), head=(8, 2, 3), lk=(.20, -1, .9), rk=(-.30, -1, .9)); d.update(k); return d
@move('slide_down_wall', 'Danny', 150., note='root starts .12 m in front of the seat and is moved back to it in 1.1 s; his back meets the glass at .5, he sits at 1.45. After that he stays, breathes and looks up now and then; long, because it plays once')
def f(t, T=150.):
    if t > 6.0:        # the long wait: small changes, never the same distance apart
        u = t - 6.0; g = np.random.default_rng(3); d = seated(); k = lambda a, w, h: pulse(u, a, a + w, a + w + h, a + 2 * w + h)
        up = sum(k(a, .9, h) for a, h in ((7.5, 3.2), (24, 5.5), (43.5, 2.4), (61, 6.), (83, 3.), (101, 4.6), (126, 3.4))); side = sum(s * k(a, 1.3, 2.6) for a, s in ((16, 1), (34, -1), (52, 1), (73, -.7), (94, 1), (114, -1))); sigh = sum(np.exp(-((u - a) / .9) ** 2) for a in (13, 38, 67, 90, 119)); shift = sm((u - 29) / 1.6) - sm((u - 77) / 1.8)
        plus(d, 'head', (-13 * up - 2 * sigh, 11 * side, -2 * side)); plus(d, 'neck', (-7 * up, 6 * side, 0)); plus(d, 'chest', (-2.5 * up - 4 * sigh, 2 * side, 0)); plus(d, 'spine', (1.5 * shift, 0, 1.6 * shift)); plus(d, 'rf', (0, .045 * shift, 0)); plus(d, 'rh', (0, .020 * shift, -.012 * shift)); f_ = sum(np.exp(-((u - a) / .22) ** 2) for a in (10.2, 10.7, 27.5, 47, 47.4, 71, 98.6, 99, 121)); d['rc'] = tuple(np.array([.24, .34, .34, .34]) + np.array([.0, .16, .10, .02]) * f_); return alive(d, t, 1.15, 4.1)
    s0 = stand(); q = min(t / 1.1, 1); r = .12 * (1 - q * q * (3 - 2 * q)); W_ = lambda x, y, *a: (x, y + r, *a)      # his place on the floor while the root moves under him
    z = H('Hips')[2]; pose = lambda hy, hz, p, fl, fr, L, R, **k: W((k.pop('hx', .0), hy + r, hz), (p, k.pop('yaw', 0), 0), L, R, W_(*fl), W_(*fr), **k)
    f0, f1 = (.095, -.110, 0, 0, 7), (-.125, -.195, 0, 0, -16); hang = lambda s, y, zz, c=.3: ((s * .232, y + r, zz), (-s * .05, .10, -1), (-s * .9, -.15, .1), (s * .6, .9, -.1), c); flat = lambda s, y, zz: ((s * .275, y + r, zz), (s * .30, -.10, -1), (0, 1, .05), (s * .85, .3, .1), .06)
    a = pose(-.120, z - .014, -1, f0, f1, *[None] * 2, hx=.026, yaw=-4, spine=(6, 5, -4), chest=(0, 0, 0), neck=(0, 0, 1), head=(2, -3, 1), lk=(.1, -1, 0), rk=(-.22, -1, 0)); a.update({k: s0[k] for k in ('lhs', 'lh', 'lhr', 'lel', 'lc', 'rhs', 'rh', 'rhr', 'rel', 'rc')})
    b = pose(-.030, z - .055, -7, f0, f1, hang(1, .05, .860), hang(-1, .05, .865), yaw=-1, spine=(4, 2, -2), chest=(1, 0, 0), neck=(2, 0, 0), head=(3, 0, 0), lk=(.12, -1, .1), rk=(-.2, -1, .1)); c = pose(.085, z - .135, -10, f0, (-.125, -.215, 0, 0, -14), flat(1, .235, .800), flat(-1, .235, .790), spine=(6, 0, 0), chest=(5, 0, 0), neck=(-3, 0, 0), head=(-6, 0, 0), lk=(.14, -1, .2), rk=(-.2, -1, .2))
    d_ = pose(.110, .540, -9, (.112, -.265, .020, 8, 9), (-.128, -.240, 0, 0, -14), flat(1, .238, .560), flat(-1, .240, .540), spine=(8, 0, 0), chest=(7, 0, 0), neck=(0, 0, 0), head=(-2, 0, 0), lk=(.18, -1, .5), rk=(-.25, -1, .5)); e = pose(.128, .170, -12, (.118, -.392, 0, 0, 10), (-.128, -.252, 0, 0, -14), ((.300, .180 + r, .300), (.35, -.45, -.85), (-.2, .7, -.5), (.9, .4, .2), .10), ((-.295, .180 + r, .290), (-.35, -.45, -.85), (.2, .7, -.5), (-.9, .4, .2), .10), spine=(11, 0, 0), chest=(9, 0, 0), neck=(4, 0, 0), head=(2, 0, 0), lk=(.2, -1, .8), rk=(-.3, -1, .8))
    bump = seated(hip=tuple(np.array([.004, PELVIS, .018]) - H('Hips')), spine=(16, 1, 0), chest=(13, 0, 0), neck=(10, 0, 0), head=(12, 0, 2)); bump.update({k: e[k] for k in ('lhr', 'rhr')}); bump.update(lh=(.285, .020, .215), rh=(-.275, .060, .225), lc=(.05, .08, .08, .08), rc=(.05, .08, .08, .08)); lift = seated(spine=(13, 2, 1), chest=(11, 1, 0), neck=(-6, 0, 0), head=(-13, 0, 2)); lift.update(lh=(.215, -.150, .430), rh=(-.215, -.075, .440)); st = seated()
    return alive(flow(t, [(0, a), (.24, b), (.50, c), (.92, d_), (1.28, e), (1.46, bump), (1.62, seated(spine=(13, 1, 0), neck=(8, 0, 0), lh=(.270, -.020, .260), rh=(-.262, .030, .270))), (2.35, lift), (3.5, mix(lift, lh=(.170, -.275, .510), rh=(-.172, -.162, .524), head=(-10, 2, 2), neck=(-4, 0, 0))), (4.9, st), (6.0, st)], lead=dict(neck=-.03, head=-.04)), t, 1.15 * ease(t, 1.5, 2.5), 4.1)
def gary_hand(root): "the wrist of the guard's offered hand, seen from Danny; root = how far Danny's place has moved into the hall"; f, r = np.array([.941, -.339]), np.array([-.339, -.941]); p = np.array([-1.0, .36 + root]) + .44 * f + .16 * r; return np.array([p[0], p[1], 1.05])
@move('give_left_hand', 'Danny', 3.0, note='seated; he looks at the bandage, hides it and gives the other hand: up and across to a wrist at (-.64, .06, 1.05). Goes on into pulled_up at .8')
def f(t, T=3.0):
    s0 = seated(); G = gary_hand(0); look = seated(neck=(-2, -14, 0), head=(-8, -22, -3), eyes=(-6, -10, 0)); down = seated(neck=(9, -4, 0), head=(12, -8, 0), rh=(-.120, -.130, .470), rhr=(tuple(unit([.3, -.65, -.6])), tuple(unit([.5, .3, .8]))))
    hid = lambda k: ((-.105 - .02 * k, .015, .300), (.55, -.75, -.20), (.10, .55, -.80), (-.95, .3, -.2), .44)
    r1 = W((-.004, PELVIS - .030, .036), (-12, -8, -1), ((.050, -.180, .690), (-.55, -.45, .60), (-.40, .85, .35), (.8, -.3, -.6), .18), hid(0), **SEAT_FEET, spine=(13, -16, -3), chest=(9, -14, -3), neck=(-4, -14, 0), head=(-10, -20, -3), eyes=(-5, -6, 0), lk=(.20, -1, .9), rk=(-.30, -1, .9))
    r2 = W((-.022, PELVIS - .066, .040), (-4, -18, -4), ((-.345, -.255, .790), (-.90, -.10, .40), (-.10, .80, -.45), (.55, -.6, -.6), .14), hid(1), **SEAT_FEET, spine=(13, -28, -6), chest=(6, -24, -8), neck=(-6, -14, 0), head=(-10, -18, -2), eyes=(-3, -4, 0), lk=(.20, -1, .9), rk=(-.30, -1, .9)); r3 = mix(r2, lh=(-.358, -.250, .802))
    return alive(flow(t, [(0, s0), (.16, look), (.34, down), (.58, r1), (.92, r2), (1.4, r3), (T, r2)], lead=dict(eyes=.05)), t, .6, 3.2, False)
@move('pulled_up', 'Danny', 2.2, note='out of the seat with his left hand in the hand of the guard, who stands to his right and behind; the root goes .30 m into the hall in .9 s, the feet stay where they stand. The hands meet at .36 and part at 1.12')
def f(t, T=2.2):
    s0 = stand(); s = lambda q: .30 * (lambda x: x * x * (3 - 2 * x))(np.clip(q / .9, 0, 1)); r = s(t); z = H('Hips')[2]
    def pose(q, hx, hy, hz, p, L, R, fl, fr, **k): return W((hx, hy + s(q), hz), p, L, R, (fl[0], fl[1] + r, *fl[2:]), (fr[0], fr[1] + r, *fr[2:]), **k)
    hold = lambda q, dz=0: (tuple(gary_hand(s(q)) + [.075, -.020, .015 + dz]), (-.86, .20, .30), (.10, .75, -.60), (.45, -.65, -.55), .62); rh = lambda x, y, zz, d=(.2, -.5, -.8): ((x, y, zz), d, (.4, .5, -.6), (-.9, .5, -.1), .34)
    A = pose(0, -.022, PELVIS - .066, .040, (-4, -18, -4), ((-.345, -.255, .790), (-.90, -.10, .40), (-.10, .80, -.45), (.55, -.6, -.6), .14), rh(-.170, .02, .300), (.118, -.395, 0, 0, 10), (-.128, -.255, 0, 0, -14), spine=(13, -28, -6), chest=(6, -24, -8), neck=(-6, -14, 0), head=(-10, -18, -2), lk=(.20, -1, .9), rk=(-.30, -1, .9))
    B = pose(.18, -.055, PELVIS - .08, .150, (16, -30, -8), ((-.470, -.175, .905), (-.92, .10, .36), (-.12, .80, -.50), (.5, -.6, -.6), .22), rh(-.260, .200, .200, (-.3, .1, -.95)), (.118, -.395, 0, 0, 10), (-.128, -.255, 0, 0, -14), spine=(16, -28, -8), chest=(8, -24, -8), neck=(-10, -8, 0), head=(-14, -10, 0), lk=(.22, -1, .7), rk=(-.35, -1, .7))
    Cc = pose(.40, -.135, -.020, .420, (24, -42, -10), hold(.40, -.02), rh(-.330, .170, .420, (-.2, .1, -.95)), (.118, -.395, 0, 8, 10), (-.128, -.255, 0, 14, -14), spine=(12, -28, -5), chest=(5, -22, -6), neck=(-10, -2, 0), head=(-12, -4, 0), lk=(.25, -1, .35), rk=(-.35, -1, .3))
    D = pose(.70, -.150, -.200, .720, (16, -40, -7), hold(.70), rh(-.300, -.020, .740, (-.1, -.2, -.95)), (.118, -.395, 0, 0, 10), (-.128, -.255, 0, 6, -14), spine=(8, -26, -4), chest=(3, -20, -5), neck=(-4, -4, 0), head=(-6, -6, 0), lk=(.18, -1, .15), rk=(-.3, -1, .1)); E_ = pose(1.0, -.085, -.285, z - .045, (6, -26, -4), hold(1.0), rh(-.255, -.250 + .30, .870), (.118, -.395, 0, 0, 10), (-.128, -.275, 0, 0, -14), spine=(5, -22, -4), chest=(1, -16, -4), neck=(0, -4, 0), head=(0, -8, 2), lk=(.12, -1, 0), rk=(-.22, -1, 0))
    F_ = pose(1.28, .030, -.310, z - .022, (1, -6, 1), ((.080, -.165, 1.030), (-.40, -.55, -.55), (-.7, .5, -.2), (.7, .6, -.5), .34), rh(-.225, -.030, .885), (.118, -.395, 0, 0, 10), (-.125, -.375, 0, 8, -15), spine=(6, -4, -4), chest=(0, -4, 0), neck=(1, -5, 0), head=(2, -8, 1), lk=(.10, -1, 0), rk=(-.22, -1, 0))
    G_ = mix(stand(), neck=(1, -2, 1), head=(2, -3, 1)); G_.pop('gaze'); G_.pop('gazek'); G_['lf'] = tuple(np.array(G_['lf']))
    d = flow(t, [(0, A), (.18, B), (.40, Cc), (.70, D), (1.0, E_), (1.28, F_), (1.85, G_), (T, G_)], lead=dict(neck=.02, head=.04))
    # the feet: planted on the floor of the hall, then one small step each until he stands as he always stands
    for l, n, fr_, to, a, b in (('l', 'LeftFoot', (.118, -.095, 10), (.095, .010, 7), 1.30, 1.66), ('r', 'RightFoot', (-.128, .045, -14), (-.125, -.075, -16), .92, 1.24)):
        k = ease(t, a, b); y0 = {'l': -.395, 'r': -.255}[l] + r; p = float(np.interp(t, [0, .25, .45, .75, 1.], [0, 6, 12, 5, 0])) * (1 if l == 'r' else .5); q = clips.foot(lerp(fr_[0], to[0], k) - H(n)[0], lerp(y0, to[1], k) - H(n)[1], .045 * np.sin(np.pi * k), p + 12 * np.sin(np.pi * k), lerp(fr_[2], to[2], k)); d[l + 'f'], d[l + 'fr'], d[l + 'toe'] = q
    return alive(d, t, ease(t, .6, 1.2) * pulse(t, 0, .1, 1.8, 2.15), 2.6, False)
@move('lie_side_wall', 'Danny', 8.2, True, note='on his right side, face to the wall at his left hand, head in front of the root as in lie_front; knees drawn up, one hand under the cheek. Only the breath, and a foot that cannot sleep')
def f(t, T=8.2):
    b = np.sin(2 * np.pi * 2 * t / T + .3 * np.sin(4 * np.pi * t / T)); tw = np.exp(-((t - 5.6) / .16) ** 2) + .6 * np.exp(-((t - 6.05) / .13) ** 2); sig = np.exp(-((t - 2.6) / .8) ** 2)
    d = P(hip=tuple(np.array([.020, -.030, .225]) - H('Hips')), hipr=(0, 84, -86), spine=(17, 0, -6), chest=(16 - 1.6 * b - 2 * sig, 5, -5), neck=(8, 0, 9), head=(10 + .5 * b, 2, 10), lfs='hips', rfs='hips', lf=(-.145, -.275, .350), rf=(.030, -.170, .270), lfr=(56 + 5 * tw, 4, -6), rfr=(44, -4, 0), ltoe=0, rtoe=0, lk=(.05, -1, .15), rk=(-.05, -1, .15))
    d.update(lhs='chest', rhs='chest', lh=(.030, -.285 - .004 * b, -.135), lhr=((-.80, -.45, .30), (-.30, .40, -.85)), lel=(.75, -.5, -.6), lc=(.25, .36, .40, .44), rh=(-.030, -.185, .150), rhr=((-.10, .22, .97), (.97, .20, .05)), rel=(-.25, -.9, -.5), rc=(.10, .14, .16, .18), lsh=(3 + 1.5 * b, 12), rsh=(6, 14)); return d
@move('cut_chain', 'Guard', 2.6, note='long cutters, grips .26 m in front at 1.02, jaws on a chain .83 m in front at 1.05: he sets them, leans in, they snap shut at .9; then he lowers them')
def f(t, T=2.6):
    s0 = stand('Guard'); z = H('Hips')[2]; ST = dict(FL=(.145, -.150, 0, 0, 12), FR=(-.150, .120, 0, 0, -20)); g = lambda w, y, zz, c=.80, t_=(-.10, 0): [((s * w, y, zz), (s * .10, -.12, -1), (-s, t_[0], -.08), (s * .95, .35, -.35), c) for s in (1, -1)]
    b = lambda gr, hy, hz, sp, ch, ga, **k: W((k.pop('hx', 0), hy, z + hz), (k.pop('p', 3), 0, 0), *gr, **ST, spine=(sp, 0, 0), chest=(ch, 0, 0), gaze=ga, **k)
    K = [(0, mix(s0, lh=(.215, -.180, .900), rh=(-.215, -.180, .900))), (.26, b(g(.225, -.270, 1.035), .010, -.022, 5, 4, (12, 0, 0))), (.50, b(g(.235, -.300, 1.095), -.025, -.036, 8, 7, (16, 0, 2), lsh=(5, 4), rsh=(5, 4))), (.72, b(g(.150, -.292, 1.085, .92), -.045, -.052, 10, 11, (17, 0, 3), lsh=(9, 8), rsh=(9, 8))), (.885, b(g(.128, -.288, 1.080, .95), -.052, -.060, 11, 13, (18, 0, 4), lsh=(10, 9), rsh=(10, 9))), (.935, b(g(.048, -.272, 1.060, .95), -.040, -.050, 9, 9, (15, 0, 1), lsh=(2, 4), rsh=(2, 4))), (1.05, b(g(.056, -.262, 1.065, .9), -.022, -.040, 6, 5, (13, 0, 0))), (1.42, b(g(.085, -.262, 1.050, .85), -.010, -.030, 6, 5, (24, 0, 0)))]
    lo = b([((.105, -.255, .965), (.05, -.20, -1), (-.9, -.3, -.1), (.8, .5, -.4), .80), ((-.195, -.140, .905), (-.05, -.20, -1), (1, -.2, -.1), (-.8, .6, -.3), .80)], -.004, -.018, 5, 4, (28, 4, 0)); K += [(1.95, lo), (2.35, mix(s0, gaze=(16, 5, 0), rh=(-.215, -.070, .880), rc=(.55, .76, .76, .76))), (T, mix(s0, gaze=(12, 4, 0), rc=(.45, .6, .6, .6)))]
    d = flow(t, K, lead=dict(hip=.02, spine=.0)); st_ = pulse(t, .5, .62, .86, .90) * .0022 * np.sin(2 * np.pi * 13 * t); plus(d, 'lh', (st_, 0, st_)); plus(d, 'rh', (-st_, 0, st_)); return alive(d, t, .7 * ease(t, 1, 1.5), 3.6)
# ---------------------------------------------------------------- the woman and the boy with one shoe
@move('kneel_hug', 'Crowd_B', 6.2, partner='kneel_hug_boy', note='a boy 1.24 m tall stands .81 m in front: she drops to her knees at .75, holds him too tight, lets go at 3.6 but keeps his arms, stands up again by 6.0')
def f(t, T=6.2):
    s0 = stand('Crowd_B'); z = H('Hips')[2]; fl = H('LeftFoot')[0]; KN = dict(lk=(.06, -1, 0), rk=(-.10, -1, 0)); dn = lambda dy=0: dict(FL=(fl + .02, .010 + dy, 0, 74, 4), FR=(-fl - .03, .055 + dy, 0, 78, -5))
    hold = lambda k=0, dz=0.: dict(L=((.030 + k, -.915, .850 + dz), (-.92, .22, .12), (.12, .95, .0), (.85, -.25, -.45), (.12, .20, .22, .24)), R=((-.040 - k, -.905, .985 + dz), (.90, .24, .22), (-.10, .95, .05), (-.85, -.15, -.50), (.12, .20, .22, .24)))
    a = W((0, -.090, z - .105), (12, 0, 0), ((.215, -.420, 1.020), (-.1, -.9, .1), (-.9, .1, -.3), (.8, .4, -.5), .15), ((-.215, -.440, 1.060), (.1, -.9, .1), (.9, .1, -.3), (-.8, .4, -.5), .15), (fl, -.02, 0, 18, 7), (-fl, .03, 0, 26, -7), spine=(12, 0, 0), chest=(6, 0, 0), gaze=(16, 0, 0), **KN)
    b = W((.0, -.255, .560), (14, 2, 0), ((.190, -.690, .930), (-.35, -.93, 0), (-.85, .4, -.1), (.9, 0, -.4), .12), ((-.200, -.690, 1.060), (.35, -.93, 0), (.85, .4, -.1), (-.9, 0, -.4), .12), **dn(), spine=(10, 0, 0), chest=(6, 0, 0), gaze=(10, -4, 8), **KN); h = lambda sw=0, sq=0, hz=.462: W((.010 + sw, -.385, hz), (7, 0, 0), **hold(-.004 * sq, .006 * sq), **dn(), spine=(8 + 2 * sq, 3, 3), chest=(9 + 3 * sq, 3, 2), gaze=(13 + 4 * sq, -9, 15 + 2 * sq), gazek=.95, **KN)
    rel = lambda ga, ex=0: W((.0, -.275, .440), (4, 0, 0), ((.165, -.640, .905), (-.25, -.96, .10), (-.90, .25, -.2), (.9, .2, -.45), .30), ((-.165, -.640, .915), (.25, -.96, .10), (.90, .25, -.2), (-.9, .2, -.45), .30), **dn(), spine=(6, 0, 0), chest=(4, 0, 0), gaze=ga, **KN)
    u1 = W((-.010, -.235, .580), (22, 0, 0), ((.150, -.400, .640), (-.1, -.7, -.7), (-.3, .5, -.8), (.9, .4, -.2), .25), ((-.185, -.420, .820), (.1, -.8, -.3), (.8, .3, -.4), (-.9, .4, -.3), .25), (fl + .02, -.330, 0, 0, 8), (-fl - .03, .055, 0, 70, -5), spine=(12, 0, 0), chest=(5, 0, 0), gaze=(16, 0, 0), **KN); u2 = W((.0, -.150, z - .085), (13, 0, 0), ((.190, -.230, .840), (-.1, -.6, -.8), (-.7, .4, -.5), (.8, .7, -.2), .28), ((-.210, -.200, .860), (.1, -.5, -.85), (.8, .3, -.4), (-.8, .7, -.3), .30), (fl + .02, -.330, 0, 0, 8), (-fl, .040, 0, 30, -7), spine=(8, 0, 0), chest=(4, 0, 0), gaze=(15, 0, 0), **KN)
    K = [(0, s0), (.30, a), (.62, b), (.80, h(0, .3, .448)), (1.05, h(0, 1)), (1.7, h(.010, .5)), (2.4, h(-.008, 1)), (3.1, h(.004, .4)), (3.45, h(0, 0)), (3.80, rel((10, -4, 6))), (4.2, rel((4, 0, 0))), (4.6, rel((6, 2, 3))), (5.05, u1), (5.45, u2), (5.95, mix(s0, gaze=(16, 0, 0))), (T, mix(s0, gaze=(15, 0, 0)))]; d = flow(t, K); g_ = ease(t, 5.45, 5.85)
    if t > 5.35: q = clips.foot(0, lerp(-.330, -.05, g_) - H('LeftFoot')[1], .035 * np.sin(np.pi * g_), 10 * np.sin(np.pi * g_), 9); d['lf'], d['lfr'], d['ltoe'] = q
    sob = pulse(t, .9, 1.2, 3.2, 3.5) * np.sin(2 * np.pi * t / .62) * (.6 + .4 * np.sin(t * 2.1)); plus(d, 'chest', (1.1 * sob, 0, 0)); return alive(d, t, .8, 2.8, False)
@move('kneel_hug_boy', 'Kid_b', 4.6, partner='kneel_hug', note='the boy in it: pulled in at .8, up on his toes, arms stiff at first, then on her back; let go at 3.6. The .81 m between the two are the same')
def f(t, T=4.6):
    s0 = stand('Kid_b'); z = H('Hips')[2]; fl = H('LeftFoot')[0]; fe = lambda p: dict(FL=(fl, -.01, 0, p, 6), FR=(-fl, .015, 0, p * 1.1, -6)); z1 = lambda p: .085 * np.sin(np.radians(p)) - .013 * (p > 5)
    a = mix(s0, gaze=(-9, 0, 0), spine=(-1, 0, 0), hip=(0, .010, -.006)); hit = W((0, -.045, z + z1(16)), (6, 0, 0), ((.175, -.075, .700), (.25, -.5, -.8), (-.8, .1, .3), (.7, .6, -.2), .10), ((-.180, -.070, .705), (-.25, -.5, -.8), (.8, .1, .3), (-.7, .6, -.2), .10), **fe(16), spine=(-7, 0, 0), chest=(-4, 0, 0), gaze=(-16, 12, -13))
    h = lambda k, zz=.0: W((.004 * k, -.055, z + z1(20)), (7, 0, 0), ((.215, -.300, .905 + zz), (-.35, -.90, .15), (-.60, .75, .0), (.9, .3, -.5), .28), ((-.205, -.290, .870 + zz), (.35, -.90, .15), (.60, .75, 0), (-.9, .3, -.5), .30), **fe(20), spine=(-6, 0, 0), chest=(-4 + k, 0, 0), gaze=(-10, 13 + 2 * k, -15 - k))
    K = [(0, s0), (.45, a), (.74, mix(a, gaze=(-2, 0, 0), spine=(2, 0, 0))), (.88, hit), (1.25, mix(hit, lh=(.215, -.110, .720), rh=(-.215, -.110, .730))), (1.95, h(0)), (2.7, h(1, .010)), (3.3, h(0)), (3.72, W((0, .012, z - .010), (0, 0, 0), ((.180, -.150, .760), (-.2, -.7, -.5), (-.8, .2, -.2), (.7, .6, -.4), .25), ((-.180, -.150, .760), (.2, -.7, -.5), (.8, .2, -.2), (-.7, .6, -.4), .25), **fe(0), spine=(2, 0, 0), chest=(1, 0, 0), gaze=(-3, 0, 3))), (4.25, mix(s0, gaze=(-2, 0, 0))), (T, mix(s0, gaze=(-2, 0, 0)))]; return alive(flow(t, K), t, .8, 2.3)
# ---------------------------------------------------------------- small ones
@move('danny_bow', 'Danny', 1.9, note='a dry little bow to a machine: one hand on the stomach, the other goes out behind him, a beat too long')
def f(t, T=1.9):
    s0 = stand(); z = H('Hips')[2]; a = mix(s0, **W((.022, .012, z - .016), (-2, -3, 2), ((.262, -.020, .930), (.25, -.35, -.9), (-.85, -.3, .2), (.7, .8, -.3), .20), ((-.190, -.150, 1.010), (.6, -.55, -.35), (.3, .85, -.2), (-.9, .4, -.3), .24)), spine=(2, 3, -3), gaze=(4, -3, 5))
    bow = lambda k, g: mix(s0, **W((.020, .095, z - .026), (22 + k, -3, 1), ((.370, .150, 1.020), (.45, .75, -.35), (-.2, -.45, -.85), (.6, .6, .5), .10), ((.012, -.292, .985), (.92, .18, -.12), (-.15, .96, -.12), (-.8, -.2, -.6), .16)), spine=(16 + k * .6, 2, -2), chest=(9, 0, 0), gaze=g, gazek=.8, lk=(.10, -1, 0), rk=(-.22, -1, 0))
    up = mix(s0, **W((.024, -.004, z - .013), (-2, -4, 3), ((.262, -.010, .905), (.05, -.10, -1), (-.95, -.1, .1), (.5, 1, -.2), .26), ((-.140, -.175, .985), (.55, -.60, -.45), (.45, .8, -.2), (-.8, .5, -.4), .24)), spine=(4, 5, -4), gaze=(5, -4, 6))
    return flow(t, [(0, s0), (.20, a), (.62, bow(0, (44, 0, 0))), (.80, bow(2.5, (47, 0, 1))), (1.02, bow(1.5, (28, -4, 4))), (1.42, up), (1.78, s0), (T, s0)])
def _pick(t, T, zc, s0, far=-.40):
    "down to a thing on the ground in front of the right foot, or on something low"
    z = H('Hips')[2]; low = np.clip(1 - zc / .75, 0, 1); hz = z - .06 - .40 * low; g_ = lambda dz, c: ((-.030, far, zc + .075 + dz), (.10, -.62, -.74), (.80, .35, -.45), (-.8, .5, .1), c); knee = lambda k: ((.150, -.290 - .02 * k, .50 * low + (1 - low) * .86), (-.15, -.75, -.60), (-.1, .45, -.88), (.9, .4, .1), .22)
    FTS = dict(FL=(.110, -.225, 0, 0, 10), FR=(-.130, .195, 0, 14 + 34 * low, -8)); dn = lambda dz, c, g: mix(s0, **W((.005, .040, hz), (26 + 6 * low, 2, 0), knee(0), g_(dz, c), **FTS), spine=(17, 4, 0), chest=(9, 6, 0), gaze=(34 + 14 * low, -3, 0), gazek=.85, lk=(.16, -1, .1), rk=(-.10, -1, -.1))
    st_ = mix(s0, **W((.012, .012, z - .050 - .10 * low), (10, 0, 1), ((.185, -.180, .90), (-.1, -.5, -.8), (-.7, .3, -.4), (.7, .8, -.2), .26), ((-.160, -.200, .960), (.1, -.75, -.6), (.7, .2, -.4), (-.7, .7, -.3), .22), (.103, -.215, .03, 6, 8), (-.128, .060, 0, 10 + 10 * low, -12)), spine=(10, 4, -2), gaze=(38, -2, 0))
    ups = mix(s0, **W((.010, -.040, z - .060 - .06 * low), (12, 0, 0), ((.200, -.170, .900), (-.1, -.4, -.9), (-.7, .3, -.4), (.7, .8, -.2), .26), ((-.105, -.330, max(.93, zc + .22)), (.15, -.85, .15), (.85, .15, -.2), (-.7, .6, -.5), .52), (.106, -.205, 0, 0, 9), (-.130, .100, 0, 22, -10)), spine=(9, 3, -1), gaze=(24, -4, 0)); e = mix(s0, **W(None, (-1, -4, 3), None, ((-.155, -.290, 1.045), (.12, -.95, .10), (.90, .10, .10), (-.6, .8, -.5), .52)), gaze=(16, -5, 1))
    return flow(t, [(0, s0), (.24, st_), (.56, dn(.028, .16, (46, -3, 0))), (.70, dn(0, .30, (47, -3, 0))), (.82, dn(.004, .54, (46, -3, 0))), (1.16, ups), (1.50, e), (T, e)], lead=dict(gaze=.12, hip=.05))
@move('pick_up', 'Danny', 2.4, note='something small on the ground .55 m in front: the fingers close at .7-.8, he stands at 1.5 and looks at it')
def f(t, T=2.4): return alive(_pick(t, T, .10, stand(), -.44), t, .8 * ease(t, 1.2, 1.7), 3.6)
@move('pick_up_low', 'Danny', 2.4, note='the same from something .70 m high (a sill, the boot of a car)')
def f(t, T=2.4): return alive(_pick(t, T, .70, stand(), -.44), t, .8 * ease(t, 1.2, 1.7), 3.6)
@move('walk_back_hand', 'Danny', 1.5, True, speed=.62, note='walks backwards, .62 m/s; the left hand lies in the hand of somebody who stands behind him to the left: wrist (.42, .07, 1.30) as in hold_hand_walk')
def f(t, T=1.5):
    ph = t / T; v = .62; A_ = v * T * .62 / 2; d = P(); st_ = .62
    def leg(p, x, yaw):
        p %= 1.
        if p < st_: u = p / st_; return clips.foot(x, A_ - 2 * A_ * u, 0, 26 * (1 - sm(u / .30)) - 9 * sm((u - .82) / .18), yaw)      # lands on the toes behind him, rolls to the heel
        u = (p - st_) / (1 - st_); return clips.foot(x, -A_ + 2 * A_ * (sm(u) * .7 + u * .3), .050 * np.sin(np.pi * u), lerp(-9, 26, sm(u)), yaw)
    for l, p, x, yw in (('l', ph, .010, 6), ('r', ph + .5, -.012, -8)): d[l + 'f'], d[l + 'fr'], d[l + 'toe'] = leg(p, x, yw)
    c, s = np.cos(2 * np.pi * ph), np.sin(2 * np.pi * ph); b = -np.cos(4 * np.pi * (ph - .06)); d.update(W((.018 * np.sin(2 * np.pi * (ph - .07)), .020, H('Hips')[2] - .040 + .010 * b), (3, 7 + 4 * c, -2 * s), ((.420 + .006 * s, .070 + .012 * np.sin(2 * np.pi * (ph - .1)), 1.300 + .009 * b), (.30, .55, .62), (.62, -.62, .20), (.6, .1, -1), .42), ((-.215, -.075 - .055 * c, .915), (.05, -.35, -1), (1, -.05, .1), (-.5, 1, -.2), .34), spine=(5, 4 - 2 * c, 1 * s), chest=(4, 3 - 2 * c, 0), gaze=(5 + .8 * b, 0, .8 * s), gazek=.92, lsh=(4, 2))); return d
@move('pose_finger_guns', 'Danny', 5.2, True, note='for the lens: two finger guns, weight on one leg, the grin of a thumbnail')
def f(t, T=5.2):
    q = lambda a: np.exp(-((t - a) / .10) ** 2); k = q(.75) + .7 * q(1.05) + .8 * q(3.6); b = np.sin(2 * np.pi * t / T * 2); z = H('Hips')[2]; gun = lambda s, x, y, zz: ((s * x, y + .018 * k, zz + .020 * k), (-s * .16, -.95, .10 + .30 * k), (-s * .92, .0, -.10), (s * .8, .6, -.75), (.0, .02, .88, .92))
    return alive(W((.045, .012, z - .024), (-2, -9, 5), gun(1, .205, -.300, 1.195), gun(-1, .225, -.275, 1.120), (.120, .030, 0, 0, 12), (-.170, -.130, 0, 0, -26), spine=(-3, 4, -6), chest=(-3, 4 + 1.2 * b, -2), gaze=(-3 + 1.5 * k, 3, -8 + 1.2 * b), gazek=1., lk=(.12, -1, 0), rk=(-.35, -1, 0), lsp=0, rsp=0), t, .8, T / 2)
@move('pose_shocked', 'Danny', 4.8, True, note='for the lens: both hands on the head, shoulders up, leaning back from what is not there')
def f(t, T=4.8):
    b = np.sin(2 * np.pi * t / T * 2); w = wob(t, T, 3); z = H('Hips')[2]; hd = H('Head'); hand = lambda s, dz: ((s * .131 - .004, .022 + .003 * w, hd[2] + .068 + dz), (-s * .42, .30, .86), (-s * .90, .06, -.44), (s * 1., -.55, -.10), (.16, .20, .26, .32))
    return alive(W((-.010, .040, z - .040), (-7, 3, 0), hand(1, .004), hand(-1, -.006), (.135, -.035, 0, 0, 12), (-.140, .060, 0, 0, -18), spine=(-5, 2, 1), chest=(-3, 1, 0), gaze=(-4 + .8 * b, 2 + 1.5 * w, 3), gazek=1., lsh=(8, 4), rsh=(8, 4), lsp=.8, rsp=.8), t, .7, T / 3)
@move('pose_stand', 'Danny', 6.4, True, note='his own face: he does not know what to do with his hands, so one holds the other')
def f(t, T=6.4):
    w, b = wob(t, T, 5), np.sin(2 * np.pi * t / T); z = H('Hips')[2]; rub = .012 * np.exp(-((t - 2.4) / .30) ** 2) - .008 * np.exp(-((t - 3.1) / .35) ** 2)
    rh = ((-.040, -.175, .905), (.38, -.30, -.88), (.72, .55, .10), (-.65, .85, -.15), (.24, .34, .40, .44)); lh = ((.066 + rub, -.205, .955 + rub * .5), (-.90, -.22, -.40), (-.10, .95, -.25), (.75, .75, -.20), (.36, .50, .54, .58))
    return alive(W((.034 + .004 * b, .004, z - .018), (-1, -5, 4), lh, rh, (.100, .010, 0, 0, 8), (-.140, -.070, 0, 0, -19), spine=(7, 4, -4), chest=(4, 2, -1), gaze=(3 + 1.2 * w, 3 * w - 2, 4 + 1.0 * b), gazek=.95, lk=(.10, -1, 0), rk=(-.25, -1, 0), lsh=(4, 5), rsh=(4, 5)), t, 1., T / 2)
# ---------------------------------------------------------------- three small ones the chapters call every now and then
@move('danny_sit', 'Danny', 16., note='from standing or crouching down onto the floor, a hand behind him takes the weight; then knees up, forearms over them, no wall at his back. He sits at 1.2 and stays; long, because it plays once')
def f(t, T=16.):
    s0 = stand(); z = H('Hips')[2]; free = lambda **k: seated(**dict(dict(hipr=(-3, 2, 0), spine=(19, -2, 1), chest=(14, 0, 0), neck=(3, 0, 0), head=(-5, 2, 1)), **k)); FT = dict(FL=(.112, -.250, 0, 0, 10), FR=(-.128, -.215, 0, 0, -14))
    knee = ((.172, -.285, .560), (.10, -.66, -.74), (-.30, .55, -.78), (.9, .3, -.2), .26); back = lambda x, y, h: ((x, y, h), (-.45, .62, -.62), (.12, -.68, -.72), (-.8, .5, .4), .10)
    a = mix(s0, **W((.010, .055, z - .27), (20, 0, 0), ((.205, -.210, .640), (.0, -.55, -.83), (-.6, .4, -.7), (.9, .4, .1), .24), ((-.250, .100, .560), (-.18, .15, -1), (.8, .3, -.2), (-.6, .9, 0), .20), FL=(.106, -.120, 0, 0, 9), FR=(-.126, -.030, 0, 8, -14)), spine=(16, 0, 0), chest=(8, 0, 0), gaze=(26, 0, 0), gazek=.8, lk=(.18, -1, .2), rk=(-.24, -1, .2))
    b = W((-.012, .150, .345), (6, 3, -3), knee, back(-.290, .335, .180), **FT, spine=(17, -4, 3), chest=(9, -4, 0), neck=(4, 0, 0), head=(3, -6, 0), lk=(.20, -1, .6), rk=(-.28, -1, .6))
    c = W((-.010, .155, .150), (-6, 3, -3), knee, back(-.300, .400, .085), **SEAT_FEET, spine=(15, -5, 4), chest=(10, -4, 0), neck=(4, 0, 0), head=(2, -4, 0), lk=(.20, -1, .9), rk=(-.30, -1, .9))
    e = mix(c, **W((.0, .140, .026), (-5, 2, 0), knee, back(-.285, .390, .062), **SEAT_FEET), spine=(19, -4, 3)); st = free()
    g = lambda x, y, r, **k: free(neck=(3 + .3 * x, .4 * y, 0), head=(-5 + .7 * x, .6 * y, r), **k); rub = free(rh=(-.150, -.182, .512), rc=(.30, .44, .44, .40))
    return alive(flow(t, [(0, s0), (.42, a), (.86, b), (1.14, c), (1.30, e), (2.15, st), (3.4, st), (4.3, g(-9, 14, -2)), (6.2, g(-7, 12, -2)), (7.1, g(6, -3, 1)), (8.6, rub), (9.4, st), (11.0, g(-11, -8, 2)), (13.2, g(-10, -10, 2)), (14.4, st), (T, st)], lead=dict(neck=-.02, head=-.03)), t, 1.1 * ease(t, 1.3, 2.2), 4.0)
@move('danny_reach', 'Danny', 2.3, note='his right hand goes out to something in front of him, .55 m away and 1.0 m up: a tap, a gap under a grille. It is there at .5, stays, turns a little and comes back')
def f(t, T=2.3):
    s0 = stand(); z = H('Hips')[2]; F = dict(FL=(.100, -.075, 0, 0, 8), FR=(-.125, .045, 0, 9, -16)); lh = ((.235, -.045, .885), (-.05, -.25, -1), (-1, -.05, .05), (.6, .9, -.2), .30)
    out = lambda y, zz, r, c, g: mix(s0, **W((.018, -.030, z - .028), (8, 6, 2), lh, ((-.088, y, zz), (.14, -.97, -.14), (.62 + r, -.05, -.76 + r), (-.75, .25, -.75), c), **F), spine=(12, 9, -1), chest=(4, 7, 0), gaze=(20, g, 0), gazek=.9, rsh=(3, 9), rsp=.4)
    a = mix(s0, **W((.024, -.010, z - .018), (2, 2, 3), lh, ((-.200, -.215, .960), (.12, -.92, -.35), (.80, -.05, -.55), (-.7, .6, -.5), .26), **F), spine=(8, 0, -3), gaze=(18, -3, 0))
    return alive(flow(t, [(0, s0), (.22, a), (.52, out(-.405, 1.010, 0, .16, -4)), (.74, out(-.418, 1.004, 0, .34, -4)), (1.05, out(-.416, 1.006, .22, .52, -5)), (1.36, out(-.410, 1.010, .05, .38, -3)), (1.72, a), (2.12, s0), (T, s0)]), t, .5, 3.4, False)
@move('danny_clap', 'Danny', 1.35, note='one dry clap, loud enough for a tape: the palms meet at .10, stay a moment, part, and he rubs them once on the way down')
def f(t, T=1.35):
    s0 = stand(); z = H('Hips')[2]; hand = lambda s, x, y, zz, c, up=.34: ((s * x, y, zz), (-s * .22, -.90, up), (-s * .97, .16, .05), (s * .85, .45, -.60), c)
    P_ = lambda x, y, zz, c, g, **k: mix(s0, **W((.022, .004, z - .015), (0, -2, 3), hand(1, x, y - .012, zz + .012, c), hand(-1, x, y, zz, c)), spine=(5, 3, -4), chest=(2, 1, 0), gaze=(g, 0, 2), lsh=(3, 5), rsh=(3, 5), **k)
    return flow(t, [(0, P_(.215, -.205, 1.120, .16, 3)), (.10, P_(.036, -.262, 1.160, .12, 2)), (.155, P_(.036, -.262, 1.156, .14, 2)), (.34, P_(.100, -.245, 1.130, .20, 4)), (.52, P_(.044, -.235, 1.085, .22, 7)), (.66, P_(.044, -.215, 1.050, .24, 7)), (1.12, s0), (T, s0)], lead=dict(lc=0, rc=0))
@move('sit_drive', 'Guard', 6.0, True, note='behind a wheel .345 m in front of the hips and .235 above them, radius .182 (both cars of the game are built for this): hands at ten and two, small corrections, the eyes on the road and once in the mirror. The seat is .37 above the floor')
def f(t, T=6.0):
    hz = .60; fl = .23; k = 2 * np.pi / T; st = np.radians(5.0 * np.sin(k * t) + 2.6 * np.sin(3 * k * t + 1.1)); tl = np.radians(62); c0 = np.array([0, -.345, hz + .235]); u = np.array([0, -np.cos(tl), np.sin(tl)]); x = np.array([1., 0, 0]); b = np.sin(2 * k * t)
    def hold(s, a):
        a = np.radians(a) * 1. + s * st; r = .182 * (x * s * np.cos(a) + u * np.sin(a)); T_ = -x * s * np.sin(a) + u * np.cos(a); q = grip(s, (0, 0, 0), T_, (-s * .25, -.90, .30), (s * .75, .25, -.85), .80); w = c0 + r - q[1] * .078 - q[2] * .026; return (tuple(w), *q[1:])
    m = np.exp(-((t - 3.9) / .32) ** 2); ft = lambda n, y: (H(n)[0] * 1.02, y, fl, 24, 6 if H(n)[0] > 0 else -6)
    return alive(W((0, 0, hz), (-13, 0, 0), hold(1, 38), hold(-1, 34), ft('LeftFoot', -.50), ft('RightFoot', -.56), spine=(4, 0, 0), chest=(6, 0, 0), gaze=(3 - 9 * m + .8 * b, -2 - 26 * m + 3 * np.sin(k * t + .6), 1.5 * m), gazek=.95, lk=(.22, -1, .9), rk=(-.16, -1, .9), lsp=.2, rsp=.2), t, .8, T / 2, False)
# ---------------------------------------------------------------- out
def frames(n, fps=30):
    m = MOVES[n]; p2_rigs.use(m['who']); k = int(round(m['T'] * fps)); R, Hp = [], []
    for i in range(k + 1): r, h = anim.solve(m['f'](i / fps, m['T'])); R.append(np.stack([r[q] for q in anim.NAMES])); Hp.append(h)
    return np.stack(R), np.stack(Hp)
def sheet(out, names, yaw=30, n=6, span=None, w=250, h=330):
    import poseview as pv; from PIL import Image, ImageDraw; rows = []
    for nm in names:
        m = MOVES[nm]; p2_rigs.use(m['who']); who = m['who']
        import os, mh
        if not os.path.exists(mh.CACHE + f'/{who}_view.npz'): who = 'Danny'
        r = pv.Rig(who); a, b = span or (0, min(m['T'], 6 if nm == 'slide_down_wall' else 99)); ts = [a + (b - a) * i / (n if m['loop'] else n - 1) for i in range(n)]; ims = []
        for t in ts:
            R, Hp = anim.solve(m['f'](t, m['T'])); R = np.stack([R[q] for q in anim.NAMES]); im = r.draw(R, Hp, yaw, w=w, h=h, scale=160, cy=.92, cyy=0); I = Image.fromarray(im); ImageDraw.Draw(I).text((6, 4), f'{nm} {t:.2f}', fill=(255, 255, 0)); ims.append(np.asarray(I))
        rows.append(np.concatenate(ims, 1))
    Image.fromarray(np.concatenate(rows)).save(out)
def pair(out, a, b, at, turn=180, yaws=(60, 0), ts=None, n=6, w=300, h=360, scale=185, cy=.92, cyy=-.2, pose_b=None):
    "two people in one picture: b stands at `at` (x, y) seen from a and is turned by `turn`"
    import poseview as pv; from PIL import Image, ImageDraw; from anim import rz; m = MOVES[a]; ts = ts or [m['T'] * i / (n - 1) for i in range(n)]; rows = {y: [] for y in yaws}
    class Both(pv.Rig):
        def __init__(s): s.p = []
        def pose(s, *_): return s.v, s.n
    d = Both(); rig = {}
    for t in ts:
        V, N, F, C_, o = [], [], [], [], 0
        for k, nm in enumerate((a, b)):
            q = MOVES.get(nm); who = q['who'] if q else nm.split(':')[0]; p2_rigs.use(who); r = rig.setdefault(who, pv.Rig(who)); R, Hp = anim.solve(q['f'](min(t, q['T']), q['T']) if q else (pose_b or stand)(who)); v, n_ = r.pose(np.stack([R[x] for x in anim.NAMES]), Hp)
            if k: Z = rz(turn); v, n_ = v @ Z.T + [at[0], at[1], 0], n_ @ Z.T
            V.append(v); N.append(n_); F.append(r.T + o); C_.append(r.C); o += len(v)
        d.v, d.n, d.T, d.C = np.concatenate(V), np.concatenate(N), np.concatenate(F), np.concatenate(C_)
        for y in yaws: I = Image.fromarray(d.draw(None, None, y, w=w, h=h, scale=scale, cy=cy, cyy=cyy)); ImageDraw.Draw(I).text((6, 4), f'{a} {t:.2f}', fill=(255, 255, 0)); rows[y].append(np.asarray(I))
    Image.fromarray(np.concatenate([np.concatenate(r, 1) for r in rows.values()])).save(out)
if __name__ == '__main__' and sys.argv[1] == 'sheet':
    a = sys.argv[4:]; sp = next((tuple(float(x) for x in s.split('-')) for s in a if '-' in s[1:]), None); nu = [float(x) for x in a if '-' not in x[1:]]; sheet(sys.argv[2], sys.argv[3].split(','), nu[0] if nu else 30, int(nu[1]) if len(nu) > 1 else 6, sp)
def export(only=()):
    "one file for each skeleton, next to Human_Anims.fbx; the names of the takes are the names the scenes call"
    import bpy, os, json, anims, export as ex, time; from paths import OUT; os.makedirs(f'{OUT}/Anims', exist_ok=True)
    for who in sorted({m['who'] for m in MOVES.values()}):
        for long in (False, True):
            ks = [k for k in sorted(MOVES) if MOVES[k]['who'] == who and (MOVES[k]['T'] > 60) == long]
            if not ks or only and who not in only: continue
            t0 = time.time(); p2_rigs.use(who); bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; sc.render.fps = 30; arm = anims.rig(anim.B); C_ = {}
            for k in ks:
                m = MOVES[k]; R, Hp = frames(k); R[-1] = R[0] if m['loop'] else R[-1]; Hp[-1] = Hp[0] if m['loop'] else Hp[-1]; anims.add_clip(arm, anim.B, k, R, Hp); C_[k] = (R, Hp, m['loop'], dict({a: b for a, b in m['info'].items() if b is not None}, **({'partner': m['partner']} if m['partner'] else {}), source='keyed by hand', body=who))
            sc.frame_start, sc.frame_end = 0, 300; sc.frame_set(-10); nm = f"Human_Anims_Story_{who}{'_Hold' if long else ''}"; bpy.ops.object.select_all(action='DESELECT'); arm.select_set(True); bpy.context.view_layer.objects.active = arm
            bpy.ops.export_scene.fbx(filepath=f'{OUT}/Anims/{nm}.fbx', use_selection=True, object_types={'ARMATURE'}, axis_forward='-Z', axis_up='Y', global_scale=1.0, apply_unit_scale=True, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=False, add_leaf_bones=False, primary_bone_axis='Y', secondary_bone_axis='X', use_armature_deform_only=False, bake_anim=True, bake_anim_use_all_bones=True, bake_anim_use_nla_strips=True, bake_anim_use_all_actions=False, bake_anim_force_startend_keying=True, bake_anim_step=1.0, bake_anim_simplify_factor=.35 if long else 0.0, path_mode='STRIP')
            anims.manifest(f'{OUT}/Anims/{nm}.json', C_, f'Anims/{nm}.fbx', dict(note=f'made on the body of {who}; hands and feet meet exactly when that body plays them')); print('DONE', nm, len(C_), 'clips', round(os.path.getsize(f'{OUT}/Anims/{nm}.fbx') / 1e6, 2), 'MB', round(time.time() - t0), 's')
if __name__ == '__main__' and sys.argv[1] == 'export': export(sys.argv[2:])
