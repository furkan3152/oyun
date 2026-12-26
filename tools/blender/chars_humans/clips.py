"""All body clips for the shared skeleton. CLIPS[name] = (function t->pose, seconds, loop, extra info).
Hands: 'chest' space is relative to the UpperChest joint (0,.012,1.195 in rest). s*x outward, -y forward."""
from anim import *
CLIPS = {}
def clip(name, T, loop=True, **info):
    def d(f): CLIPS[name] = (f, T, loop, info); return f
    return d
BALL, HEEL = np.array([0, -.123, -.066]), np.array([0, .062, -.086])
def foot(x=0, y=0, lift=0, pitch=0, yaw=0, roll=0):
    "ankle offset + rotation for a foot whose sole pivots on the ball (pitch>0) or the heel (pitch<0)"
    pv = BALL if pitch > 0 else HEEL; R = rz(yaw) @ rx(pitch); a = rz(yaw) @ pv - R @ pv; return (a[0] + x, a[1] + y, a[2] + lift), (pitch, yaw, roll), max(pitch, 0) if lift < .02 else max(pitch, 0) * .5
def feet(L, R):
    a, b = foot(**L), foot(**R); return dict(lf=a[0], lfr=a[1], ltoe=a[2], rf=b[0], rfr=b[1], rtoe=b[2])
def st(w=.0, yaw=8, stag=0): return feet(dict(x=w, y=-stag, yaw=yaw), dict(x=-w, y=stag, yaw=-yaw))
def breath(t, T=4.0, a=1.0): b = a * S(t, T); return b
RELAX = dict(lhr=((.12, -.22, -1), (-1, -.05, .1)), rhr=((-.12, -.22, -1), (1, -.05, .1)), lc=(.15, .22, .30, .36), rc=(.15, .24, .32, .38))

def gait(ph, stance, A_, lift, toe=30, strike=-18, x=0, yaw=5, push=34):
    "foot controls for phase ph (0 = contact)"
    ph = ph % 1.0
    if ph < stance:
        u = ph / stance; y = -A_ + 2 * A_ * u
        p = strike * (1 - sm(u / .16)) + push * sm((u - .58) / .42); return foot(x, y, 0, p, yaw)
    u = (ph - stance) / (1 - stance); y = A_ + (-2 * A_) * (sm(u) * .75 + u * .25); p = lerp(push, strike, sm(u * 1.12 - .06)) + toe * np.sin(np.pi * min(u * 1.6, 1)) * .55
    a = foot(x, y, lift * np.sin(np.pi * u ** .8), 0, yaw); return (a[0][0], a[0][1], a[0][2] + (1 - u) * .062), (float(p), yaw, 0), max(0, float(p)) * .3
def walker(t, T, speed, stance=.60, lift=.10, bob=.018, sway=.020, hipyaw=7, lean=4, armA=.17, armz=.0, width=-.045, low=-.030, chest=8, push=34, toe=30, strike=-18, headbob=1.5):
    ph = t / T; A_ = speed * T * stance / 2; L = gait(ph, stance, A_, lift, toe, strike, width, 5, push); R = gait(ph + .5, stance, A_, lift, toe, strike, -width, -5, push); c, s_ = np.cos(2 * np.pi * ph), np.sin(2 * np.pi * ph)
    d = P(lf=L[0], lfr=L[1], ltoe=L[2], rf=R[0], rfr=R[1], rtoe=R[2]); b = -np.cos(4 * np.pi * (ph - .06))
    d.update(hip=(sway * np.sin(2 * np.pi * (ph - .05)), 0, low + bob * b), hipr=(lean * .5, -hipyaw * c, -3.0 * np.sin(2 * np.pi * (ph - .06))), spine=(lean * .5, hipyaw * c * .5, 1.5 * s_), chest=(1.2 * np.cos(4 * np.pi * ph), chest * c, 1.4 * s_), gaze=(1 + headbob * np.cos(4 * np.pi * (ph - .12)), 0, .8 * s_), gazek=.85)
    # arms: opposite to the legs, dragging a touch behind
    for k, s, f in (('l', 1, 1), ('r', -1, -1)):
        a = f * np.cos(2 * np.pi * (ph - .04)); y = armA * a; d[k + 'h'] = (s * (.215 - .035 * max(-a, 0)), -.045 + y * (1.0 if y < 0 else .85), -.298 + .40 * y * y / .17 * (1.4 if y < 0 else .4) + armz); fs = a - .25; d[k + 'hr'] = ((s * .10 - s * .20 * max(-a, 0), -.25 + .55 * a, -1), (-s, -.05, .1)); d[k + 'c'] = .32
    return d

@clip('idle_casual', 6.0)
def f(t, T=6.0):
    b = breath(t, 3.0); w = S(t, T); d = P(st(.012, 10, .012)); d.update(RELAX)
    d.update(hip=(.022 * w, .0, -.008 - .004 * abs(w) + .002 * b), hipr=(-1, 2 * w, -2.2 * w), spine=(-1.5, 0, 1.8 * w), chest=(1.0 + 1.3 * b, -3 * S(t, T, .1), 1.2 * w), neck=(1, 0, 0), head=(-1.5 + 2.0 * wob(t, T, 2), 7 * wob(t, T, 5), 3 * wob(t, T, 7)))
    d.update(lh=(.228 + .004 * b, -.035 + .012 * wob(t, T, 8), -.300 + .004 * b), rh=(-.226 - .004 * b, -.045 + .012 * wob(t, T, 9), -.298 + .004 * b), lsh=(1.2 * b, 0), rsh=(1.2 * b, 0)); return d
@clip('idle_scared', 4.0)
def f(t, T=4.0):
    b = S(t, 1.0); tr = .0018 * S(t, .1333) ; look = keys(t, [(0, -26), (.9, -30), (1.15, 22), (2.3, 30), (2.6, 4), (3.2, 0), (3.6, -24)], T)
    d = P(st(.012, 6, .035)); d.update(hip=(.008 * S(t, T), .028, -.060 + .004 * b), hipr=(10, look * .12, 0), spine=(8, 0, 0), chest=(7 + 1.8 * b, look * .18, 0), neck=(-6, look * .3, 0), head=(-10, look * .55, 2 * S(t, T, .2)))
    d.update(lh=(.095 + tr, -.215, -.045 + .006 * b), rh=(-.075 + tr, -.225, -.075 + .006 * b), lhr=((-.55, -.25, .85), (-.35, .9, .2)), rhr=((.62, -.25, .70), (.35, .9, .2)), lel=(.55, .35, -.9), rel=(-.55, .35, -.9), lc=.55, rc=.60, lsh=(9 + 1.5 * b, 8), rsh=(9 + 1.5 * b, 8)); return d
@clip('walk', .9667, speed=1.55)
def f(t, T=.9667): return walker(t, T, 1.55)
@clip('walk_scared', 1.2667, speed=.85)
def f(t, T=1.2667):
    d = walker(t, T, .85, .64, .07, .010, .014, 4, 16, .05, 0, -.040, -.075, 3, 24, 18, -8); b = S(t, T, h=2); lk = 14 * S(t, T); d.update(gaze=(4, lk, 0), gazek=.9, chest=(9, 4 * S(t, T), 0), hipr=(9, d['hipr'][1], d['hipr'][2]))
    d.update(lh=(.110, -.205 + .012 * b, -.055), rh=(-.085, -.225 - .012 * b, -.085), lhr=((-.45, -.35, .85), (-.35, .9, .2)), rhr=((.55, -.35, .70), (.35, .9, .2)), lel=(.6, .35, -.85), rel=(-.6, .35, -.85), lc=.5, rc=.55, lsh=(8, 8), rsh=(8, 8)); return d
def runner(t, T, speed, lean=16, lift=.20, stance=.36, armx=0, bob=.032, low=-.055, panic=0):
    ph = t / T; A_ = speed * T * stance / 2; f_ = []
    def ft(p, w, yaw):
        p %= 1
        if p < stance: u = p / stance; return foot(w, -A_ + 2 * A_ * u, 0, -6 * (1 - sm(u / .2)) + 46 * sm((u - .45) / .55), yaw)
        u = (p - stance) / (1 - stance); y = A_ + (-2 * A_ - .05 * np.sin(np.pi * u)) * sm(u); z = (lift + .10) * np.sin(np.pi * min(u ** .72, 1)) + .07 * (1 - sm(u * 2)); return (w, y + .10 * np.sin(np.pi * u) * (1 - u), z), (lerp(46, -8, sm(u)) + 40 * np.sin(np.pi * min(u * 1.5, 1)), yaw, 0), 6
    L, R = ft(ph, -.055, 4), ft(ph + .5, .055, -4); c = np.cos(2 * np.pi * (ph - .02)); s_ = np.sin(2 * np.pi * ph); d = P(lf=L[0], lfr=L[1], ltoe=L[2], rf=R[0], rfr=R[1], rtoe=R[2])
    d.update(hip=(.012 * s_, 0, low - bob * np.cos(4 * np.pi * (ph - stance * .40))), hipr=(lean * .6, -11 * c, -4 * s_), spine=(lean * .4, 6 * c, 2 * s_), chest=(2 + 2 * np.cos(4 * np.pi * ph), 15 * c, 1.5 * s_), gaze=(3 + 2 * np.cos(4 * np.pi * (ph - .1)), 0, 1.5 * s_), gazek=.85)
    for k, s, g in (('l', 1, 1), ('r', -1, -1)):
        a = g * np.cos(2 * np.pi * (ph - .03)); fwd = max(-a, 0); back = max(a, 0)
        d[k + 'h'] = (s * (.215 - .110 * fwd + .03 * back + armx), -.175 - .115 * fwd + .235 * back, -.150 + .155 * fwd - .035 * back); d[k + 'hr'] = ((-s * .25 * fwd, -.95 + .35 * back, .55 * fwd - .45 * back), (-s, -.1, .1)); d[k + 'c'] = .62; d[k + 'el'] = (s * .45, .85, -.55); d[k + 'sh'] = (4, 0)
    return d
@clip('run', .6333, speed=4.3)
def f(t, T=.6333): return runner(t, T, 4.3)
@clip('run_panic', 1.1, speed=4.7)
def f(t, T=1.1):
    d = runner(t % .55, .55, 4.7, 13, .24, .34, .02, .038, -.045); g = pulse(t, .12, .36, .62, .92); ph = t / .55; d.update(gaze=(-4, 78 * g, 6 * g), gazek=.9, lsh=(9, 0), rsh=(9, 0)); d['chest'] = (0, d['chest'][1] + 24 * g, d['chest'][2])
    for k, s, q in (('l', 1, 0), ('r', -1, .5)):
        a = np.cos(2 * np.pi * (ph + q)); b = np.sin(2 * np.pi * (ph + q)); d[k + 'h'] = (s * (.265 + .045 * b), -.19 + .19 * a, .02 + .13 * -a + .04 * b); d[k + 'hr'] = ((s * .25, -.6, .8 - .4 * a), (-s * .4, -.8, -.4)); d[k + 'c'] = .12; d[k + 'sp'] = .9
    return d
def crouch(t, T, b=0): return P(hip=(0, .075, -.330 + .004 * b), hipr=(24, 0, 0), spine=(14, 0, 0), chest=(8 + 1.5 * b, 0, 0), gaze=(-3, 0, 0), gazek=.9, lh=(.150, -.235, -.180), rh=(-.120, -.255, -.150), lhr=((-.35, -.8, .25), (-.3, .1, -1)), rhr=((.35, -.8, .30), (.3, .1, -1)), lel=(.8, .5, -.6), rel=(-.8, .5, -.6), lc=.3, rc=.3)
@clip('crouch_idle', 4.0)
def f(t, T=4.0):
    b = S(t, 2.0); d = crouch(t, T, b); d.update(feet(dict(x=.03, y=-.10, yaw=14), dict(x=-.035, y=.10, pitch=26, yaw=-12))); d.update(gaze=(-3 + 2 * wob(t, T, 3), 20 * wob(t, T, 4), 0), chest=(8 + 1.8 * b, 5 * wob(t, T, 4), 0)); return d
@clip('crouch_walk', 1.2, speed=1.0)
def f(t, T=1.2):
    d = walker(t, T, 1.0, .62, .075, .010, .018, 7, 0, .04, 0, -.020, 0, 0, 26, 14, -8); c = crouch(t, T, S(t, T, h=2)); hp = d['hip']
    c.update({k: d[k] for k in ('lf', 'rf', 'lfr', 'rfr', 'ltoe', 'rtoe')}); c.update(hip=(hp[0], .06, -.300 + hp[2] * .8), hipr=(24, d['hipr'][1], d['hipr'][2]), chest=(8, 6 * C(t, T), 0), gaze=(-4, 6 * S(t, T), 0), lh=(.165, -.215 + .035 * C(t, T), -.175), rh=(-.135, -.235 - .035 * C(t, T), -.150)); return c

# ---- on camera ------------------------------------------------------------------------------------------
PALMUP = lambda s, o=.35: ((s * o, -1, .10), (-s * .15, -.1, 1))       # palm normal points away from the back of the hand
def talk(t, T, hands_, body, seed):
    d = P(st(.02, 11, .015)); b = S(t, T, h=2); q = keys(t, body, T); d.update(hip=(.018 * q[0], -.010 * q[1], -.012 - .006 * abs(q[0]) - .010 * q[3]), hipr=(2 * q[1], 4 * q[2], -2 * q[0]), spine=(3 * q[1], 4 * q[2], 2.5 * q[0]), chest=(3 * q[1] + 1.2 * b, 6 * q[2], 3 * q[0]),
        gaze=(-2 + 5 * q[4] + 1.5 * wob(t, T, seed), 5 * q[2] + 3 * wob(t, T, seed + 1), -5 * q[0] + 2 * wob(t, T, seed + 2)), gazek=.9)
    for k in 'lr':
        h = keys(t, [(a, b_) for a, b_ in hands_[k]], T); d[k + 'h'] = tuple(h[:3] + .004 * np.array([wob(t, T, seed + 5), wob(t, T, seed + 6), wob(t, T, seed + 7)])); d[k + 'hr'] = (tuple(h[3:6]), tuple(h[6:9])); d[k + 'c'] = float(h[9]); d[k + 'sp'] = float(h[10]) if len(h) > 10 else .4; d[k + 'el'] = ((1 if k == 'l' else -1) * .75, .45, -.6)
    return d
def H(x, y, z, fd, pn, c=.15, sp=.5): return (x, y, z, *unit(fd), *unit(pn), c, sp)
def mir(h): return (-h[0], h[1], h[2], -h[3], h[4], h[5], -h[6], h[7], h[8], h[9], h[10])
REST = H(.17, -.20, -.215, (-.2, -1, .1), (-.75, .1, -.5), .3, .2); OPEN = H(.33, -.27, -.02, (.55, -.75, .35), (-.15, -.45, .8), .08, .9); WIDE = H(.43, -.15, .13, (.75, -.35, .55), (-.1, -.8, .55), .04, 1.0); CHEST = H(.07, -.165, -.075, (-.9, -.25, .15), (-.1, .95, -.1), .2, .3)
POINTC = H(.16, -.40, .03, (-.12, -1, .05), (-.35, -.05, -1), .5, .1); CHOP = H(.17, -.31, -.10, (-.05, -1, .25), (-1, 0, 0), .08, .15); TOGETHER = H(.045, -.27, -.05, (-.1, -.8, .6), (-1, -.05, 0), .10, .15); UP = H(.24, -.20, .33, (.12, -.15, 1), (-.15, -1, -.1), .05, .9)
def seq(*a, m=False): return [(t, mir(h) if m else h) for t, h in a]
@clip('talk_camera_1', 6.0, note='"Hey! It is Danny and I am here!" big hello, clap, arms wide')
def f(t, T=6.0): return talk(t, T, dict(l=seq((0, REST), (.45, TOGETHER), (.62, H(.028, -.27, -.045, (-.1, -.8, .6), (-1, -.05, 0), .1, .15)), (.95, OPEN), (1.35, WIDE), (2.0, OPEN), (2.6, CHOP), (3.0, H(.20, -.33, -.14, (0, -1, .1), (-1, 0, 0), .08, .15)), (3.5, CHEST), (4.2, CHEST), (4.7, OPEN), (5.4, REST)),
        r=seq((0, REST), (.45, TOGETHER), (.62, H(.028, -.27, -.045, (-.1, -.8, .6), (-1, -.05, 0), .1, .15)), (.95, OPEN), (1.35, WIDE), (2.0, OPEN), (2.6, CHOP), (3.0, H(.20, -.33, -.14, (0, -1, .1), (-1, 0, 0), .08, .15)), (3.5, OPEN), (4.2, POINTC), (4.5, H(.16, -.36, -.01, (-.12, -1, -.2), (-.35, -.05, -1), .5, .1)), (4.8, POINTC), (5.4, REST), m=True)),
        [(0, (0, 0, 0, 0, 0)), (.5, (0, -.6, 0, .8, .6)), (1.0, (.2, .6, 0, -.6, -.8)), (1.9, (.5, .3, .3, 0, 0)), (2.6, (-.5, 1, -.3, .4, .5)), (3.5, (-.7, .2, -.5, .1, -.2)), (4.3, (.3, 1.4, .2, .5, .3)), (5.3, (.2, .2, 0, 0, 0))], 11)
@clip('talk_camera_2', 5.0, note='explaining, counting, small lean-in secret')
def f(t, T=5.0):
    d = talk(t, T, dict(l=seq((0, OPEN), (.7, CHOP), (1.0, H(.19, -.32, -.16, (0, -1, .1), (-1, 0, 0), .08, .15)), (1.35, CHOP), (2.1, H(.10, -.27, -.03, (-.3, -.35, .9), (-.2, .9, .1), .1, .5)), (3.0, H(.10, -.27, -.02, (-.3, -.35, .9), (-.2, .9, .1), .1, .5)), (3.7, H(.11, -.26, .16, (-.4, -.2, .9), (-1, .1, -.2), .1, .1)), (4.4, OPEN)),
        r=seq((0, OPEN), (.7, REST), (1.35, REST), (2.1, POINTC), (2.4, H(.10, -.36, .02, (.3, -.9, .3), (-.3, 0, -1), .5, .1)), (3.0, POINTC), (3.7, REST), (4.4, OPEN), m=True)), [(0, (.3, 0, .2, 0, 0)), (.7, (-.4, .6, -.4, .3, .4)), (1.35, (-.5, .8, -.4, .4, .3)), (2.3, (.4, 0, .5, 0, .8)), (3.6, (.3, 2.2, .3, .9, -.4)), (4.4, (.2, .2, 0, 0, 0))], 31); return d
@clip('talk_camera_3', 5.0, note='hype: both arms up, point at the thing behind him, shrug')
def f(t, T=5.0): return talk(t, T, dict(l=seq((0, REST), (.5, UP), (.75, H(.26, -.18, .27, (.2, -.15, 1), (-.15, -1, -.1), .05, .9)), (1.0, UP), (1.7, OPEN), (2.4, H(.17, -.20, -.10, (-.5, -.8, .2), (-.5, .1, -.8), .3, .3)), (3.3, H(.30, -.24, -.06, (.6, -.7, .1), (-.1, -.2, 1), .05, .9)), (3.8, H(.32, -.22, .02, (.7, -.6, .1), (-.1, -.2, 1), .05, .9)), (4.4, REST)),
        r=seq((0, REST), (.5, UP), (.75, H(.26, -.18, .27, (.2, -.15, 1), (-.15, -1, -.1), .05, .9)), (1.0, UP), (1.7, OPEN), (2.3, H(.36, .07, .16, (.8, .75, .25), (0, -.2, -1), .45, .1)), (2.7, H(.35, .10, .19, (.8, .75, .3), (0, -.2, -1), .45, .1)), (3.3, H(.30, -.24, -.06, (.6, -.7, .1), (-.1, -.2, 1), .05, .9)), (3.8, H(.32, -.22, .02, (.7, -.6, .1), (-.1, -.2, 1), .05, .9)), (4.4, REST), m=True)),
        [(0, (0, .4, 0, .8, .3)), (.5, (0, -1, 0, -.9, -1)), (1.0, (0, -.7, 0, -.6, -.6)), (1.7, (.3, .4, .2, .2, .2)), (2.4, (-.6, -.2, -1.4, 0, 0)), (3.3, (.2, -.3, .2, .2, -.6)), (3.8, (.3, -.3, .2, -.2, -.6)), (4.5, (0, .3, 0, .4, .2))], 51)
@clip('selfie', 4.0, prop='phone in PropR, screen towards the face')
def f(t, T=4.0):
    k = 1.0; w = wob(t, T, 3); d = P(st(.02, 12, .02)); d.update(hip=(.022, .010, -.014), hipr=(-2, -10, -4), spine=(-4, -4, 5), chest=(-4 + 1.2 * S(t, T, h=2), -8, 6), gaze=(-6 + 2 * w, -20 + 3 * wob(t, T, 4), 11 + 4 * w), gazek=.95)
    d.update(rhs='world', rh=(-.330 + .004 * w, -.330, 1.520 + .005 * wob(t, T, 5)), rhr=((-.10, -.25, 1), (.62, 1, .1)), rel=(-.7, .2, -.8), rc=(.75, .34, .40, .42), lh=(.155, -.205, .155), lhr=((-.10, -.35, 1), (.0, -1, -.35)), lel=(.8, .2, -.7), lc=(.75, .0, .0, .95), lsp=1.2, lsh=(5, 0)); return d
@clip('wave', 2.4)
def f(t, T=2.4):
    a = S(t, .6); d = P(st(.015, 9, .01)); d.update(RELAX); d.update(hip=(-.014, 0, -.010), hipr=(0, 0, 1.5), spine=(0, 0, -2), chest=(S(t, 1.2), 2, -2.5), gaze=(-3, 0, -5 + 1.5 * S(t, T)), rh=(-.300 - .030 * a, -.150, .275), rhr=((-.10 - .42 * S(t, .6, -.08), -.15, 1), (.05, -1, -.12)), rel=(-.8, .25, -.6), rc=.05, rsp=1.0, rsh=(4, 0)); return d
def claps(t, T, h=0): 
    c = .5 - .5 * np.cos(2 * np.pi * t / T); return c ** 1.35
@clip('clap_loop', 2.0, events='hands meet at 0.0 0.5 1.0 1.5 s')
def f(t, T=2.0):
    o = claps(t, .5); w = S(t, T); d = P(st(.015, 9, .012)); d.update(hip=(.012 * w, 0, -.012), hipr=(0, 0, -1.5 * w), spine=(2, 0, 1.5 * w), chest=(3 - 1.2 * o, 2 * w, 0), gaze=(1 + 1.6 * o, 5 * wob(t, T, 4), 3 * w), gazek=.9)
    for k, s in (('l', 1), ('r', -1)): d[k + 'h'] = (s * (.030 + .110 * o), -.245 + .015 * o, -.040 - .012 * o - (.012 if s > 0 else 0)); d[k + 'hr'] = ((-s * .30 + s * .35 * o, -.80, .62 - .1 * s), (-s, -.12, -.12 * s)); d[k + 'c'] = .08; d[k + 'el'] = (s * .85, .25, -.6)
    return d
@clip('cheer', 1.6)
def f(t, T=1.6):
    a = np.abs(S(t, 1.6)); j = np.maximum(S(t, .8, -.05), 0); d = P(st(.02, 10, .0)); up = .055 * j; d.update(hip=(.01 * S(t, T), 0, -.045 + .075 * j), hipr=(-3, 0, 2 * S(t, T)), spine=(-4, 0, 0), chest=(-5 + 3 * j, 4 * S(t, T), 3 * S(t, T)), gaze=(-10, 0, 5 * S(t, T)), gazek=.9, **feet(dict(x=.02, pitch=26 * j, yaw=9), dict(x=-.02, pitch=26 * j, yaw=-9)))
    for k, s, p in (('l', 1, 0), ('r', -1, .5)): q = S(t, .8, p * .2 - .08); d[k + 'h'] = (s * .245, -.060, .455 + .055 * q); d[k + 'hr'] = ((s * .10, -.10, 1), (-s * .3, -1, 0)); d[k + 'c'] = .95; d[k + 'el'] = (s * 1, .1, -.3); d[k + 'sh'] = (6, 0)
    return d
# ---- seated ---- seat height .46 (hips pivot ends .10 above the seat)
def sit(hy=.0, hz=.545, lean=0, w=.0, fy=-.36, yaw=8): 
    d = P(hip=(0, hy, hz - .90), hipr=(-4 + lean, 0, 0)); d.update(feet(dict(x=.01 + w, y=fy, yaw=yaw), dict(x=-.01 - w, y=fy, yaw=-yaw))); return d
@clip('sit_idle', 5.0, seat=.46)
def f(t, T=5.0):
    b = S(t, 2.5); d = sit(0, .545, 0, .015); d.update(spine=(9, 0, 1.0 * S(t, T)), chest=(5 + 1.4 * b, 0, 0), gaze=(3 + 2 * wob(t, T, 2), 10 * wob(t, T, 3), 2 * wob(t, T, 4)), gazek=.95, lhs='world', rhs='world', lh=(.135, -.235, .685 + .002 * b), rh=(-.135, -.225, .685 + .002 * b), lhr=((-.25, -1, -.18), (0, .1, -1)), rhr=((.25, -1, -.18), (0, .1, -1)), lel=(.8, .6, .2), rel=(-.8, .6, .2), lc=.3, rc=.3); return d
@clip('sit_type_laptop', 4.0, seat=.46, desk=.72)
def f(t, T=4.0):
    d = sit(.02, .545, 3, .02, -.30); b = S(t, 2.0); r = np.random.default_rng(4); q = lambda i, h: max(0, np.sin(2 * np.pi * (h * t / T) + i * 1.7)) ** 3
    d.update(spine=(12, 0, 0), chest=(10 + b, 0, 0), gaze=(14 + 2 * wob(t, T, 1), 3 * wob(t, T, 2), 0), gazek=.95, lhs='world', rhs='world', lh=(.085 + .012 * wob(t, T, 5), -.385, .790 + .004 * q(0, 13)), rh=(-.085 + .014 * wob(t, T, 6), -.385, .790 + .004 * q(1, 11)), lhr=((-.10, -1, -.18), (0, .15, -1)), rhr=((.10, -1, -.18), (0, .15, -1)), lel=(.9, .5, -.1), rel=(-.9, .5, -.1),
        lc=(.25, .30 + .16 * q(0, 13), .30 + .16 * q(2, 9), .32 + .16 * q(4, 11)), rc=(.25 + .15 * q(3, 5), .30 + .16 * q(1, 11), .30 + .16 * q(3, 13), .32 + .16 * q(5, 9))); return d
@clip('eat', 4.0, prop='food in PropR', note='standing; bite at 1.0 s')
def f(t, T=4.0):
    k = pulse(t, .35, .95, 1.35, 2.0); ch = np.maximum(0, S(t, .5)) * pulse(t, 1.4, 1.7, 3.2, 3.6); d = P(st(.015, 9, .015)); b = S(t, 2.0); d.update(hip=(.014, 0, -.010), hipr=(0, 0, -1.5), spine=(1 + 3 * k, 0, 1), chest=(1 + 3 * k + b, 0, 0), gaze=(4 + 5 * k + 2.2 * ch, 4 * wob(t, T, 3) * (1 - k), 2 + 2 * k), gazek=.95)
    d.update(rhs='head', rh=tuple(lerp((-.085, -.270, -.215), (-.040, -.185, -.055), k)), rhr=(tuple(lerp((.45, -.5, .7), (.85, -.05, .45), k)), tuple(lerp((.6, .6, 0), (.35, .95, -.2), k))), rel=(-.7, .1, -.8), rc=(.55, .45, .45, .45), lh=(.120, -.215, -.130), lhr=((-.7, -.7, .1), (-.1, .2, 1)), lel=(.8, .4, -.6), lc=.25); return d
@clip('ride_scooter', 3.0, note='kick-scooter/mobility scooter handlebars at y -0.38 z 0.98; feet on deck z 0.0', seat=None)
def f(t, T=3.0):
    w = wob(t, T, 3); v = .003 * S(t, .2); d = P(feet(dict(x=-.055, y=-.09, yaw=6), dict(x=.045, y=.17, yaw=-22))); d.update(hip=(.010 * w, .055, -.065 + v), hipr=(14, -6, 2 * w), spine=(5, 3, -2 * w), chest=(-2, 3, 2 * w), gaze=(1 + S(t, .5) * .6, 8 * wob(t, T, 5), -5 * w), gazek=.95, lhs='world', rhs='world', lh=(.185, -.330 + .010 * w, 1.020), rh=(-.185, -.330 - .010 * w, 1.020), lhr=((-.30, -.80, -.45), (0, -.45, -1)), rhr=((.30, -.80, -.45), (0, -.45, -1)), lel=(.9, .5, -.1), rel=(-.9, .5, -.1), lc=.72, rc=.72); return d
@clip('jump_joy', 1.6, loop=False, note='take-off .45 s, landing .95 s')
def f(t, T=1.6):
    q = pulse(t, .0, .32, .36, .48); a = np.clip((t - .45) / .50, 0, 1); z = .30 * 4 * a * (1 - a); land = pulse(t, .93, 1.02, 1.06, 1.45); air = pulse(t, .42, .56, .84, .96); up = ease(t, .32, .56) * (1 - ease(t, 1.05, 1.5)); p0 = 38 * pulse(t, .36, .47, .55, .8) + 30 * pulse(t, .75, .9, .95, 1.02)
    d = P(hip=(0, .03 * q + .03 * land, -.012 - .17 * q - .13 * land + z), hipr=(16 * q + 12 * land - 6 * air, 0, 0), spine=(12 * q + 8 * land - 8 * air, 0, 0), chest=(6 * q - 8 * air, 0, 0), gaze=(4 * q - 14 * air, 0, 0), gazek=.9)
    for k, s in (('l', 1), ('r', -1)): F_ = foot(s * (.01 + .05 * air), (.13 if s > 0 else -.05) * air, z + .10 * air, p0 + 14 * air, s * 9); d[k + 'f'], d[k + 'fr'], d[k + 'toe'] = F_; base = lerp((s * .225, -.03, -.305), (s * .245, .17, -.25), q); d[k + 'h'] = tuple(lerp(base, (s * .275, -.03, .50), up)); d[k + 'hr'] = (tuple(lerp((s * .1, -.12, -1), (s * .25, -.1, 1), up)), tuple(lerp((-s, .05, 0), (-s * .3, -1, 0), up))); d[k + 'c'] = .3 + .6 * up; d[k + 'el'] = (s * 1, .5, -.3)
    return d
@clip('dance_arcade', 3.2, note='4 bars at 150 bpm feel: 8 beats of .4 s')
def f(t, T=3.2):
    bt = t / .4; s_ = np.sin(np.pi * bt); dn = np.abs(np.cos(np.pi * bt)); side = S(t, .8); big = S(t, 1.6); half = t < 1.6
    d = P(hip=(.050 * side, 0, -.050 - .030 * dn), hipr=(2, 12 * side, -7 * side), spine=(3, -8 * side, 5 * side), chest=(3 * dn, -14 * side, 5 * side), gaze=(4 * dn, 10 * big, 7 * side), gazek=.8); lft = max(-side, 0) ** 2; rgt = max(side, 0) ** 2
    d.update(feet(dict(x=.045, y=-.02 - .03 * lft, pitch=34 * lft, yaw=16 + 10 * side), dict(x=-.045, y=-.02 - .03 * rgt, pitch=34 * rgt, yaw=-16 + 10 * side)))
    m = ease(t, 1.45, 1.75) * (1 - ease(t, 3.0, 3.2)); r = 2 * np.pi * t / .8
    for k, s in (('l', 1), ('r', -1)):
        A1 = np.array([s * .13, -.235 + .055 * np.cos(r + (0 if s > 0 else np.pi)), -.06 + .055 * np.sin(r + (0 if s > 0 else np.pi))]); u = max(0, s * side); A2 = np.array([s * (.20 + .07 * u), -.11 - .06 * (1 - u), .02 + .33 * u]); d[k + 'h'] = tuple(lerp(A1, A2, m)); d[k + 'hr'] = (tuple(lerp((-s * .8, -.6, .2), (s * .15, -.25, 1), m)), tuple(lerp((0, .8, -.5), (-s * .5, -.9, 0), m))); d[k + 'c'] = .8; d[k + 'el'] = (s * 1, .2, -.35)
    return d
# ---- fear, hiding -----------------------------------------------------------------------------------------
@clip('hide_curl', 4.0, note='sits on the floor against something behind him, knees hugged')
def f(t, T=4.0):
    b = S(t, 1.0) ; tr = .0016 * S(t, .1333); d = P(hip=(tr, .06, -.765 + .001 * b), hipr=(-6, 0, 0), spine=(26, 0, 0), chest=(20 + 1.5 * b, 0, 0), neck=(6, 0, 0), head=(8 + 1.5 * wob(t, T, 3), 7 * wob(t, T, 4), 0)); d.update(feet(dict(x=-.015, y=-.275, yaw=8), dict(x=.015, y=-.250, yaw=-8))); d.update(lk=(.15, -1, 1.2), rk=(-.15, -1, 1.2))
    d.update(lhs='world', rhs='world', lh=(-.035 + tr, -.350, .315), rh=(.050 + tr, -.335, .355), lhr=((-1, .15, -.05), (0, 1, -.1)), rhr=((1, .15, -.05), (0, 1, -.1)), lel=(.9, .1, -.5), rel=(-.9, .1, -.5), lc=.35, rc=.35, lsh=(8, 8), rsh=(8, 8)); return d
@clip('peek', 4.0, loop=False, note='leans out to his left round a corner, freezes, snaps back; corner at x +0.18')
def f(t, T=4.0):
    k = ease(t, .4, 1.5) * (1 - ease(t, 2.75, 3.05)); b = S(t, 1.0); d = P(feet(dict(x=.05 + .03 * k, y=-.02, yaw=14), dict(x=-.05, y=.02, pitch=20 * k, yaw=-4))); d.update(hip=(.005 + .105 * k, .02, -.045 - .02 * k), hipr=(8, -4 * k, 6 * k), spine=(5, 0, 12 * k), chest=(4 + b, 6 * k, 12 * k), gaze=(1 + 2 * k, 10 * k + 8 * pulse(t, 1.7, 1.95, 2.3, 2.6), 14 * k), gazek=.9)
    d.update(lh=tuple(lerp((.16, -.20, -.12), (.150, -.235, .010), k)), lhr=((-.15, -.25, 1), (0, -1, -.2)), rh=(-.075, -.200, -.060), rhr=((.7, -.2, .6), (.3, .95, .1)), lel=(.8, .3, -.7), rel=(-.7, .3, -.8), lc=.2, rc=.5, lsh=(6, 5), rsh=(6, 5)); return d
@clip('look_around', 5.0)
def f(t, T=5.0):
    y = keys(t, [(0, 0), (.7, 48), (1.7, 52), (2.5, -20), (2.9, -58), (3.9, -54), (4.6, -6)], T); pi = keys(t, [(0, 0), (.7, -4), (1.4, -12), (1.9, 2), (2.9, -2), (3.5, -14), (4.6, 2)], T); d = P(st(.015, 10, .012)); d.update(RELAX); b = S(t, 2.5)
    d.update(hip=(.0004 * y, 0, -.012), hipr=(0, y * .12, -.03 * y), spine=(1, y * .12, .02 * y), chest=(1 + 1.2 * b, y * .22, 0), gaze=(pi, y * 1.05, -.05 * y), gazek=.97, lh=(.228, -.045 - .0004 * y, -.298), rh=(-.228, -.045 + .0004 * y, -.298)); return d
@clip('phone_look', 5.0, prop='phone in PropR, screen towards the face')
def f(t, T=5.0):
    b = S(t, 2.5); th = max(0, S(t, .8333)) ** 2; d = P(st(.015, 9, .018)); d.update(hip=(-.016, 0, -.012), hipr=(0, 0, 2), spine=(4, 0, -1.5), chest=(7 + b, -2, 0), gaze=(24 + 1.5 * wob(t, T, 3), -5 + 2 * wob(t, T, 4), -2), gazek=.95, rh=(-.050 + .003 * wob(t, T, 6), -.285, -.045), rhr=((.10, -.55, .85), (-.05, .85, .55)), rel=(-.65, .4, -.8), rc=(.35 + .22 * th, .42, .46, .48)); d.update(lh=(.225, -.045, -.300), lhr=RELAX['lhr'], lc=RELAX['lc']); return d
@clip('film_with_phone', 5.0, prop='phone in PropR (landscape), screen towards the face')
def f(t, T=5.0):
    w = wob(t, T, 2); p = 9 * S(t, T); d = P(st(.03, 11, .03)); d.update(hip=(0, .012, -.030), hipr=(4, p * .3, 0), spine=(2, p * .3, 0), chest=(1 + S(t, 2.5), p * .4, 0), gaze=(1 + 1.2 * w, p, 0), gazek=.97, rh=(-.095, -.330, .185 + .004 * w), rhr=((.55, -.15, .85), (.0, 1, .15)), rel=(-.7, .1, -.75), rc=(.5, .45, .48, .5), lh=(.095, -.330, .185 + .004 * w), lhr=((-.55, -.15, .85), (0, 1, .15)), lel=(.7, .1, -.75), lc=(.5, .45, .48, .5)); return d
def kneel(t, one=True, lean=6): # left foot planted, right knee on the floor
    d = P(hip=(0, .06, -.435), hipr=(lean, 0, 0)); d.update(feet(dict(x=.035, y=-.20, yaw=10), dict(x=-.03, y=.375, pitch=78, yaw=-4))); d['rtoe'] = 60; return d
@clip('repair_kneel', 3.0, note='works on something at z 0.55-0.75, 0.45 m in front')
def f(t, T=3.0):
    q = S(t, .75); d = kneel(t); d.update(spine=(12, 0, 0), chest=(9 + 1.2 * q, -4, 0), gaze=(18, 2 * wob(t, T, 3), 5 + 2 * wob(t, T, 4)), gazek=.95, lhs='world', rhs='world', lh=(.075, -.375, .680 + .004 * wob(t, T, 6)), lhr=((-.35, -1, .1), (-.4, .2, -.9)), lc=.5, lel=(.9, .3, -.4), rh=(-.045 + .008 * q, -.375 + .006 * q, .725 + .010 * S(t, .75, .25)), rhr=((.35 + .10 * q, -.9, -.12), (.65, .15, -.7 + .3 * q)), rel=(-.95, .3, -.1 + .25 * q), rc=(.6, .62, .66, .7)); return d
@clip('open_door', 2.0, loop=False, note='right hand on a handle at (-0.10,-0.42,1.02), pushes forward')
def f(t, T=2.0):
    r = ease(t, .1, .55); tw = pulse(t, .55, .75, 1.3, 1.6); ps = ease(t, .72, 1.25); off = ease(t, 1.45, 1.9); k = r * (1 - off); d = P(feet(dict(x=0, y=-.16 * ease(t, .7, 1.05), pitch=0, yaw=8), dict(x=0, y=.05, pitch=24 * ps * (1 - off), yaw=-8))); d.update(hip=(-.01, -.075 * ps, -.018 - .015 * ps), hipr=(3 + 5 * ps * (1 - off), 5 * ps, 0), spine=(2, 4 * ps, 0), chest=(3, 8 * ps, 0), gaze=(3 + 6 * r * (1 - ps), -6 * r, 0), gazek=.95)
    a = blendp(P(rhs='world', rh=(-.222, -.02, .89)), P(rhs='world', rh=(-.13, -.335 - .15 * ps, 1.03 - .012 * tw)), k); d.update(rhs='world', rh=a['rh'], rhr=(tuple(lerp((-.1, -.2, -1), (.12, -1, -.05), k)), tuple(lerp((1, 0, 0), (.5 + .5 * tw, -.1, -.85), k))), rel=(-.7, .7, -.4), rc=.28 + .40 * pulse(t, .42, .6, 1.4, 1.6)); d.update(lh=(.225, -.03 + .05 * ps, -.30), lhr=RELAX['lhr'], lc=.3); return d
@clip('push_door_locked', 2.6, note='shoves a locked push-bar door at z 1.0, 0.42 m ahead; hits at .35 .9 1.6 s')
def f(t, T=2.6):
    p = pulse(t, .12, .35, .38, .70) + pulse(t, .70, .90, .93, 1.2) + 1.25 * pulse(t, 1.25, 1.60, 1.66, 2.2); d = P(feet(dict(x=.02, y=-.13, yaw=8), dict(x=-.02, y=.21, pitch=20 + 14 * p, yaw=-10))); d.update(hip=(0, -.010 - .060 * p, -.060 - .012 * p), hipr=(10 + 7 * p, 0, 0), spine=(4 + 3 * p, 0, 0), chest=(4 + 2 * p, 5 * S(t, T), 0), gaze=(2 + 9 * p, 6 * S(t, T), 0), gazek=.9, lhs='world', rhs='world', lsh=(4 * p, 0), rsh=(4 * p, 0))
    for k, s in (('l', 1), ('r', -1)): d[k + 'h'] = (s * .165, -.360 - .012 * p, 1.045); d[k + 'hr'] = ((s * .10, -.35, 1), (0, -1, -.35)); d[k + 'c'] = .12; d[k + 'el'] = (s * .75, .5, -.6)
    return d
@clip('crank', 1.2, note='wheel/crank centre (0,-0.42,1.05) radius 0.13, clockwise seen by him')
def f(t, T=1.2):
    a = 2 * np.pi * t / T; x, z = .115 * np.sin(-a), .115 * np.cos(a); d = P(st(.05, 12, .07)); d.update(hip=(.25 * x, -.10 * z, -.075 - .10 * z * -1 * .5), hipr=(9 - 30 * z, 60 * x, 0), spine=(8 - 25 * z, 40 * x, 40 * x), chest=(8 - 20 * z, 60 * x, 20 * x), gaze=(14, 20 * x, 0), gazek=.8, lhs='world', rhs='world', lh=(.055 + x, -.345, 1.05 + z), rh=(-.055 + x, -.345, 1.05 + z), lhr=((-.25, -1, .15), (0, -.15, -1)), rhr=((.25, -1, .15), (0, -.15, -1)), lel=(.95, .35, -.4), rel=(-.95, .35, -.4), lc=.78, rc=.78); return d
@clip('pose_mannequin_a', 2.0, note='hand on hip, chin up; rigid')
def f(t, T=2.0):
    d = P(feet(dict(x=.055, y=-.10, yaw=22), dict(x=-.005, y=.02, yaw=-8))); d.update(hip=(-.030, 0, -.022), hipr=(0, -8, 6), spine=(-2, 4, -7), chest=(-3, 6, -4), gaze=(-7, 24, 3), rhs='hips', rh=(-.205, .015, .105), rhr=((.45, -.55, -.60), (.9, .15, -.1)), rel=(-1, .55, .1), rc=.12, lh=(.235, -.075, -.275), lhr=((.35, -.25, -.9), (-.9, -.2, -.3)), lc=(.05, .05, .12, .18), lsp=.5); return d
@clip('pose_mannequin_b', 2.0, note='one arm raised as if waving to a crowd; rigid')
def f(t, T=2.0):
    d = P(feet(dict(x=-.005, y=.03, yaw=10), dict(x=-.045, y=-.13, pitch=18, yaw=-14))); d.update(hip=(.028, 0, -.020), hipr=(-1, 7, -5), spine=(-3, -3, 6), chest=(-3, -5, 4), gaze=(-9, -26, -4), rh=(-.300, -.110, .345), rhr=((-.30, -.15, 1), (-.1, -1, -.2)), rel=(-.9, .3, -.4), rc=.06, rsp=.6, lh=(.215, -.135, -.235), lhr=((.30, -.85, -.35), (-.5, .1, -.9)), lel=(.8, .8, -.2), lc=(.05, .06, .14, .2)); return d
@clip('pose_mannequin_c', 2.0, note='both palms presenting something; rigid')
def f(t, T=2.0):
    d = P(feet(dict(x=.0, y=-.12, yaw=6), dict(x=-.01, y=.05, yaw=-26))); d.update(hip=(-.012, .01, -.020), hipr=(0, -10, 3), spine=(-3, 6, -3), chest=(-2, 9, -4), gaze=(-2, 14, 9), lh=(.300, -.255, -.045), lhr=((.65, -.65, .30), (-.15, -.3, 1)), lel=(.8, .6, -.6), lc=(.05, .05, .1, .15), lsp=.4, rh=(-.170, -.300, -.090), rhr=((-.05, -.95, .30), (.15, -.2, 1)), rel=(-.8, .6, -.5), rc=(.05, .05, .1, .15), rsp=.4); return d
@clip('pray_kneel', 5.0, note='both knees on the floor, hands folded')
def f(t, T=5.0):
    b = S(t, 5.0); d = P(hip=(0, .10, -.455), hipr=(-1, 0, 0), spine=(8, 0, 0), chest=(7 + 1.6 * b, 0, 0), gaze=(27 + 1.6 * b, 2 * wob(t, T, 3), 0), gazek=.95); d.update(feet(dict(x=-.01, y=.405, pitch=82, yaw=0), dict(x=.01, y=.405, pitch=82, yaw=0))); d['ltoe'] = d['rtoe'] = 58
    d.update(lh=(.024, -.235, -.055 + .003 * b), rh=(-.024, -.235, -.060 + .003 * b), lhr=((-.28, -.50, .85), (-.95, -.05, -.12)), rhr=((.28, -.50, .85), (.95, -.05, -.12)), lel=(.75, .35, -.8), rel=(-.75, .35, -.8), lc=(.35, .55, .58, .6), rc=(.35, .55, .58, .6)); return d
# ---- falling, dying ---------------------------------------------------------------------------------------
PRONE = P(hip=(0, -.55, -.775), hipr=(82, 0, 0), spine=(-6, 0, 0), chest=(-8, 0, 3), neck=(-12, 20, 0), head=(-14, 24, 0), lhs='world', rhs='world', lh=(.300, -1.005, .055), rh=(-.330, -.900, .055), lhr=((-.25, -1, -.02), (0, .02, -1)), rhr=((.15, -1, -.02), (0, .02, -1)), lel=(1, .3, .15), rel=(-1, .3, .15), lc=.12, rc=.15, lf=(.03, .236, -.020), rf=(-.03, .232, -.020), lfr=(158, 8, 0), rfr=(158, -8, 0), lk=(.2, -.3, -1), rk=(-.2, -.3, -1))
def standp(t): d = P(st(.012, 9, .012)); d.update(RELAX); d.update(hip=(0, 0, -.010), hipr=(0, 0, 0), spine=(0, 0, 0), chest=(1, 0, 0), neck=(0, 0, 0), head=(0, 0, 0), lh=(.225, -.035, -.30), rh=(-.225, -.035, -.30), lk=(.1, -1, 0), rk=(-.1, -1, 0)); return d
def toworld(d):
    "re-express chest-space hands in world space so poses can be mixed"
    d = P(d); R, Hp = solve(d); pos = fkpos(R, Hp)
    for k, n, s in SIDES:
        l = k.lower()
        if d.get(l + 'hs', 'chest') != 'world':
            fd, pn = d.get(l + 'hr') or ((s * .10, -.12, -1), (-s, .05, 0)); d[l + 'h'] = tuple(pos[n + 'Hand']); d[l + 'hr'] = tuple(tuple(R[n + 'Hand'] @ v) for v in (np.array([s, 0, 0.]), np.array([0, 0, -1.]))); d[l + 'el'] = tuple(R['UpperChest'] @ np.array(d.get(l + 'el') or (s * .55, .8, -.35))); d[l + 'hs'] = 'world'
    return d
def fkpos(R, H):
    pos = {'Root': np.zeros(3)}
    for n in NAMES[1:]:
        p = B[n][0]; pos[n] = H if n == 'Hips' else pos[p] + R[p] @ (HEAD[n] - HEAD[p])
    return pos
def track(t, ks):
    "blend a list of (time, pose) with eased segments"
    if t <= ks[0][0]: return ks[0][1]
    for (a, x, *_), (b, y, *e) in zip(ks[:-1], ks[1:]):
        if t <= b: u = (t - a) / (b - a); u = {'in': u ** 1.9, 'out': 1 - (1 - u) ** 2.2, 'lin': u}.get(e[0] if e else '', sm(u)); return blendp(x, y, u)
    return ks[-1][1]
def _runpose(): d = toworld(runner(.05, .6333, 4.3)); d.pop('gaze', None); d.update(neck=(-8, 0, 0), head=(-8, 0, 0), lk=(.1, -1, 0), rk=(-.1, -1, 0)); return d
STUMBLE = toworld(P(hip=(0, -.22, -.115), hipr=(42, 6, 0), spine=(10, 0, 0), chest=(4, 0, 0), neck=(-14, 0, 0), head=(-18, 0, 0), lhs='world', rhs='world', lh=(.20, -.72, .98), rh=(-.22, -.66, 1.08), lhr=((.1, -1, .3), (0, -.3, -1)), rhr=((-.1, -1, .3), (0, -.3, -1)), lc=.05, rc=.05, lsp=1, rsp=1, lel=(1, .3, -.2), rel=(-1, .3, -.2), lf=(0, .28, .15), lfr=(75, 6, 0), rf=(0, .06, .05), rfr=(38, -6, 0), lk=(.1, -1, -.3), rk=(-.1, -1, -.2)))
IMPACT = P(blendp(STUMBLE, PRONE, .78)); IMPACT.update(lh=(.26, -.93, .06), rh=(-.28, -.88, .06), hip=(0, -.50, -.60), head=(-22, 0, 0), neck=(-18, 0, 0))
@clip('trip_fall', 1.8, loop=False, note='starts from run contact, ends prone (matches get_up start); hands hit at 0.62 s')
def f(t, T=1.8):
    b = P(PRONE); b.update(hip=(0, -.55, -.748), head=(-4, 10, 0)); d = track(t, [(0, _runpose()), (.26, STUMBLE), (.62, IMPACT, 'in'), (.80, PRONE, 'out'), (.95, b, 'out'), (1.15, PRONE), (1.8, PRONE)]); return d
ALL4 = P(hip=(0, -.36, -.43), hipr=(76, 0, 0), spine=(-2, 0, 0), chest=(4, 0, 0), neck=(-14, 0, 0), head=(-10, 0, 0), lhs='world', rhs='world', lh=(.19, -.93, .060), rh=(-.19, -.93, .060), lhr=((-.1, -1, -.02), (0, .02, -1)), rhr=((.1, -1, -.02), (0, .02, -1)), lel=(.8, .6, .2), rel=(-.8, .6, .2), lc=.12, rc=.12, lf=(0, .13, .03), lfr=(95, 0, 0), rf=(0, .13, .03), rfr=(95, 0, 0), ltoe=55, rtoe=55, lk=(.1, -1, -.4), rk=(-.1, -1, -.4))
_k = kneel(0); HALF = P(hip=(0, -.16, -.40), hipr=(34, 0, 0), spine=(10, 0, 0), chest=(4, 0, 0), neck=(-10, 0, 0), head=(-12, 0, 0), lhs='world', rhs='world', lh=(.13, -.40, .57), rh=(-.20, -.52, .17), lhr=((-.4, -.9, -.2), (0, .1, -1)), rhr=((.1, -.9, -.4), (0, .3, -1)), lel=(.9, .4, .1), rel=(-.8, .6, .1), lc=.25, rc=.2, lf=(.02, -.30, 0), lfr=(0, 10, 0), rf=(-.02, .12, .06), rfr=(80, -4, 0), rtoe=55, lk=(.1, -1, .3), rk=(-.1, -1, -.6))
@clip('get_up', 2.4, loop=False, note='prone to standing; ends in idle_casual frame 0 (0.30 m behind his face, feet at origin)')
def f(t, T=2.4):
    d = track(t, [(0, PRONE), (.25, PRONE), (.85, ALL4), (1.40, HALF), (2.05, toworld(standp(0))), (2.4, toworld(standp(0)))]); d = P(d); d['hip'] = tuple(np.array(d['hip']) + [0, 0, .02 * np.sin(np.pi * np.clip((t - .85) / .55, 0, 1))]); return d
@clip('grabbed_struggle', 2.0, note='held by the shoulders from the front/above, kicking and pushing')
def f(t, T=2.0):
    a, b = S(t, .5), S(t, .6667, .2); c = S(t, 1.0); d = P(hip=(.020 * a, .03 + .012 * b, .035 + .012 * c), hipr=(-7 + 4 * b, 9 * a, 6 * c), spine=(-5 + 5 * b, 8 * a, 6 * a), chest=(-6 + 4 * a, 12 * b, 6 * c), neck=(-6, 8 * a, 5 * b), head=(-9 + 7 * a, 16 * b, 7 * c), lsh=(14, 6), rsh=(14, 6))
    for k, s, q in (('l', 1, 0), ('r', -1, .5)): w = S(t, .5, q); v = C(t, .5, q); d[k + 'f'] = (s * .02, -.10 * w + .05, .115 + .065 * v); d[k + 'fr'] = (34 + 18 * w, s * 8, 0); d[k + 'toe'] = 8; d[k + 'h'] = (s * (.12 + .03 * w), -.300 - .035 * v, .110 + .055 * w); d[k + 'hr'] = ((s * .1, -.5, .9), (-s * .1, -1, -.4)); d[k + 'c'] = .15 + .1 * w; d[k + 'sp'] = .9; d[k + 'el'] = (s * .9, .1, -.5)
    return d
@clip('die_collapse', 2.4, loop=False, note='knees buckle, folds, falls onto his left side; ends lying')
def f(t, T=2.4):
    s0 = toworld(standp(0)); K = P(hip=(.01, .10, -.42), hipr=(10, 0, 3), spine=(14, 0, 2), chest=(14, 0, 4), neck=(12, 0, 0), head=(16, 0, 6), lhs='world', rhs='world', lh=(.25, .02, .47), rh=(-.24, .03, .47), lhr=((.1, -.3, -1), (-1, 0, 0)), rhr=((-.1, -.3, -1), (1, 0, 0)), lc=.25, rc=.25, lel=(.7, .8, 0), rel=(-.7, .8, 0), lf=(.01, .36, .02), lfr=(80, 6, 0), rf=(-.01, .36, .02), rfr=(80, -6, 0), ltoe=50, rtoe=50, lk=(.2, -1, -.3), rk=(-.2, -1, -.3))
    E = P(hip=(.30, .08, -.760), hipr=(12, 0, 86), spine=(10, 0, 0), chest=(10, 0, -5), neck=(8, 0, 6), head=(10, 0, 8), lhs='world', rhs='world', lh=(.74, -.36, .050), rh=(.62, -.30, .10), lhr=((.35, -.9, -.03), (0, 0, 1)), rhr=((.6, -.75, -.2), (0, .1, -1)), lc=.30, rc=.30, lel=(.6, -.2, -.6), rel=(.3, -.8, .5), lf=(-.36, .08, -.045), lfr=(60, 60, 60), rf=(-.22, .20, .095), rfr=(70, 50, 60), lk=(.0, -1, 0), rk=(.0, -1, .1))
    from scipy.spatial.transform import Rotation as Q
    Rh, hp = euler(*E['hipr']), HEAD['Hips'] + np.array(E['hip'])
    for l, n, s, off, pit in (('l', 'Left', 1, (.0, .30, .155), 40), ('r', 'Right', -1, (.035, .42, .10), 48)):      # legs drawn up, given in the frame of the hips
        T_ = hp + Rh @ (HEAD[n + 'Foot'] + np.array(off) - HEAD['Hips']); e = Q.from_matrix(Rh @ rx(pit)).as_euler('ZXY', degrees=True); T_[2] = max(T_[2], .045); E[l + 'f'] = tuple(T_ - HEAD[n + 'Foot']); E[l + 'fr'] = (e[1], e[0], e[2]); E[l + 'k'] = tuple(Rh @ np.array([0, -1, .1]))
    M_ = P(blendp(K, E, .55)); M_['hip'] = (.16, .10, -.60); d = track(t, [(0, s0), (.20, s0), (.72, K, 'in'), (.92, K, 'out'), (1.18, M_, 'in'), (1.42, E, 'in'), (2.4, E)]); return d
# ---- quiet, sad -------------------------------------------------------------------------------------------
@clip('hold_hand_walk', 1.2667, speed=1.0, note='left hand is held by something tall: wrist at (0.42,-0.05,1.32) world')
def f(t, T=1.2667):
    d = walker(t, T, 1.0, .62, .085, .012, .016, 5, 3, .10, 0, -.045, -.030, 5, 30, 24, -14); d.update(lhs='world', lh=(.400, -.055 + .012 * C(t, T), 1.315 + .008 * S(t, T, h=2)), lhr=((.30, -.15, 1), (.9, 0, -.2)), lel=(.8, .5, -.5), lc=.55, gaze=(2, 8 + 4 * S(t, T), 5), gazek=.9, lsh=(10, 0)); d['spine'] = (3, 0, -4); d['chest'] = (2, 4, -3); return d
@clip('crying_sit', 4.0, note='on the floor, legs bent, face in hands')
def f(t, T=4.0):
    sob = np.maximum(0, S(t, .5)) * pulse(t, .4, .7, 1.7, 2.1); b = S(t, 4.0); d = P(hip=(0, .05, -.770), hipr=(-6, 0, 0), spine=(24, 0, 0), chest=(18 + 2 * b + 3.5 * sob, 0, 0), neck=(16, 0, 0), head=(20 + 2 * sob, 0, 3)); d.update(feet(dict(x=.02, y=-.33, yaw=10), dict(x=-.02, y=-.30, yaw=-10))); d.update(lk=(.25, -1, 1.2), rk=(-.25, -1, 1.2), lsh=(5 + 6 * sob, 6), rsh=(5 + 6 * sob, 6))
    d.update(lhs='head', rhs='head', lh=(.052, -.180, .025), rh=(-.052, -.180, .020), lhr=((-.18, .15, 1), (-.12, 1, -.1)), rhr=((.18, .15, 1), (.12, 1, -.1)), lel=(.5, -.4, -1), rel=(-.5, -.4, -1), lc=.14, rc=.14, lsp=.2, rsp=.2); return d
@clip('hospital_rock', 4.0, seat=.50, note='sits on a bed edge, rocks slowly, arms wrapped')
def f(t, T=4.0):
    a = S(t, 2.0); d = sit(.0, .585, 0, -.01, -.34, 4); d.update(hipr=(3 + 5 * a, 0, 0), spine=(12 + 5 * a, 0, 0), chest=(12 + 2 * a, 0, 0), gaze=(12 + 8 * S(t, 2.0, -.06), 3 * wob(t, T, 3), 0), gazek=.6, lh=(-.095, -.195, -.150), rh=(.085, -.215, -.110), lhr=((-1, .25, .12), (-.05, 1, 0)), rhr=((1, .25, .12), (.05, 1, 0)), lel=(.7, .2, -.8), rel=(-.7, .2, -.8), lc=.3, rc=.3, lsh=(6, 10), rsh=(6, 10)); return d
@clip('stand_still_smile', 4.0, note='far too still; only the breath')
def f(t, T=4.0):
    b = S(t, 4.0); d = P(st(-.02, 3, 0)); d.update(hip=(0, 0, -.004), hipr=(0, 0, 0), spine=(-1, 0, 0), chest=(-1 + .5 * b, 0, 0), gaze=(1, 0, 4), lh=(.205, -.015, -.318), rh=(-.205, -.015, -.318), lhr=((0, -.05, -1), (-1, 0, 0)), rhr=((0, -.05, -1), (1, 0, 0)), lc=.08, rc=.08, lsp=0, rsp=0); return d
@clip('turn_head_slow', 5.0, loop=False, note='body rigid, head turns 80 deg to his left over 3 s, then tilts')
def f(t, T=5.0):
    y = 80 * ease(t, .6, 3.8); d = CLIPS['stand_still_smile'][0](0); d.update(gaze=(1, y, 4 - 13 * ease(t, 4.0, 4.6)), gazek=1.0, chest=(-1, y * .06, 0)); return d
