"""What two people do together: carry a drum and a mattress, lead each other by the hand, wind, hold, sit close, lie under steel. Written like p2_moves.py, on the body of him and again on hers (name + '_zoe'),
because a hand that holds something must be where the thing is. x = the player's left, -y = in front, z = up, metres, root at 0.
python duo_moves.py sheet out.png clip[,clip] [yaw] [frames]   |   python duo_moves.py export"""
import sys, os
import p2_moves as pm
from p2_moves import *
pm.MOVES.clear(); MOVES = pm.MOVES
def duo(name, T, loop=False, **info):
    "one movement, two bodies"
    def d(f):
        for who, n in (('Danny', name), ('Zoe', name + '_zoe')): pm.move(n, who, T, loop, partner=(n[:-4] if who == 'Zoe' else n + '_zoe'), **info)(lambda t, T_=T, w=who: f(t, T_, w))
        return f
    return d
Z = lambda: H('Hips')[2]
tau = 2 * np.pi
def step(d, t, T, v, wide=.10, lift=.045, st=.60, back=False, yaw=8, toe=12):
    "feet on the ground travel with the ground: v metres a second, one pair of steps in T"
    A = v * T * st / 2; sg = -1 if back else 1
    for l, p, x, y in (('l', t / T, wide, yaw), ('r', t / T + .5, -wide, -yaw)):
        p %= 1.
        if p < st: u = p / st; yy = sg * (-A + 2 * A * u); pit = (toe * sm((u - .75) / .25) - 8 * (1 - sm(u / .2))) if not back else (toe * (1 - sm(u / .3)) - 5 * sm((u - .8) / .2)); q = clips.foot(x, yy, 0, pit, y)
        else: u = (p - st) / (1 - st); yy = sg * (A - 2 * A * sm(u)); q = clips.foot(x, yy, lift * np.sin(np.pi * u), (lerp(toe, -8, sm(u)) if not back else lerp(-5, toe, sm(u))), y)
        d[l + 'f'], d[l + 'fr'], d[l + 'toe'] = q
    return d
knees = dict(lk=(.16, -1, 0), rk=(-.16, -1, 0))
# ---------------------------------------------------------------- the drum: 1.6 m from one to the other, the eye of the drum .29 m in front of each
def carry_(t, T, who, v, back, y=-.315, z0=.735, sink=.075, ph=0):
    k = tau * t / T; b = -np.cos(2 * k - .5); s = np.sin(k - .45); hz = z0 + .008 * b; hand = lambda sg: ((sg * .062, y, hz + .085), (sg * .10, -.42, -.90), (-sg * .30, .85, -.40), (sg * .75, .75, -.10), .86)
    d = W((.026 * s, (.075 if back else .060), Z() - sink + .009 * b), (12 if not back else 8, 5 * np.cos(k), -2.5 * s), hand(1), hand(-1), spine=(9 if not back else 5, -3 * np.cos(k), 1.5 * s), chest=(6, 0, 0), gaze=((11, 0, 0) if not back else (6, 34 * 0 + 22 * sm(.5 + .5 * np.sin(k * .5) * 0), 3)), gazek=.95, lsh=(-3, 7), rsh=(-3, 7), **knees)
    return step(d, t + ph, T, v, back=back, wide=.115, lift=.035)
@duo('carry_forward', 1.10, True, speed=.70, grip=[0, .735, .315], note='carries the drum or a mattress end, load in front, walks towards it: .70 m/s. Grip .735 high, .315 in front, both hands; the straps take the rest')
def f(t, T, who): return carry_(t, T, who, .70, False)
@duo('carry_back', 1.10, True, speed=-.70, grip=[0, .735, .315], note='the other end: walks backwards, looks over the shoulder, .70 m/s; starts half a step later, so that the two do not kick each other')
def f(t, T, who): return carry_(t, T, who, .70, True, ph=T / 2)
def hold_(who, z0=.735, **k):
    hand = lambda sg: ((sg * .062, -.315, z0 + .085), (sg * .10, -.42, -.90), (-sg * .30, .85, -.40), (sg * .75, .75, -.10), .86)
    return mix(stand(who), **W((0, .060, Z() - .075), (12, 0, 0), hand(1), hand(-1), (.125, -.10, 0, 0, 10), (-.125, .10, 0, 0, -10)), spine=(9, 0, 0), chest=(6, 0, 0), gaze=(14, 0, 0), gazek=.95, lsh=(-3, 7), rsh=(-3, 7), **{**knees, **k})
@duo('carry_drop', 1.3, events=dict(gone=.10), note='the weight is gone from the hands at .10: half a step to catch himself, hands open, then he looks where it fell')
def f(t, T, who):
    a = hold_(who); op = lambda sg, y, z, c: ((sg * .215, y, z), (-sg * .10, -.80, -.35 + .4 * (z > .95)), (-sg * .35, .0, -.95), (sg * .85, .6, -.3), c)
    b = mix(a, **W((0, .020, Z() - .115), (17, 0, 0), op(1, -.345, .720, .30), op(-1, -.350, .705, .30), (.13, -.12, 0, 0, 10), (-.125, .06, .03, 8, -12)), spine=(14, 0, 0), chest=(9, 0, 0), gaze=(34, 0, 0)); c = mix(a, **W((0, .085, Z() - .060), (3, 0, 0), op(1, -.330, 1.02, .08), op(-1, -.315, 1.05, .08), (.13, -.12, 0, 0, 10), (-.135, .26, 0, 10, -14)), spine=(0, 0, 0), chest=(0, 0, 0), gaze=(40, 0, 0)); e = mix(a, **W((0, .080, Z() - .045), (4, 0, 0), op(1, -.255, .930, .22), op(-1, -.245, .940, .22), (.13, -.12, 0, 0, 10), (-.135, .26, 0, 6, -14)), spine=(5, 0, 0), chest=(4, 0, 0), gaze=(42, 0, 0))
    return flow(t, [(0, a), (.09, a), (.24, b), (.50, c), (.95, e), (T, e)])
@duo('carry_pick_up', 1.8, events=dict(grip=.60, up=1.35), note='down to it with a straight back, hands on the rim .46 high at .60, a look at the other one, and up together: ends in the pose carry_forward starts from')
def f(t, T, who):
    s0 = stand(who); g = lambda sg, z, c: ((sg * .075, -.360, z + .080), (sg * .08, -.50, -.85), (-sg * .30, .80, -.45), (sg * .8, .6, 0), c); F_ = dict(FL=(.145, -.12, 0, 0, 16), FR=(-.145, .10, 0, 12, -16)); kn = dict(lk=(.45, -1, 0), rk=(-.45, -1, 0))
    d1 = mix(s0, **W((0, .135, Z() - .37), (30, 0, 0), g(1, .47, .10), g(-1, .47, .10), **F_), spine=(12, 0, 0), chest=(6, 0, 0), gaze=(34, 0, 0), gazek=.9, **kn); d2 = mix(d1, **W((0, .140, Z() - .38), (29, 0, 0), g(1, .455, .86), g(-1, .455, .86), **F_), gaze=(2, 0, 0)); up = mix(d2, **W((0, .095, Z() - .20), (21, 0, 0), g(1, .60, .86), g(-1, .60, .86), **F_), spine=(10, 0, 0), gaze=(8, 0, 0))
    return flow(t, [(0, s0), (.48, d1), (.62, d2), (.95, d2), (1.22, up), (1.55, hold_(who)), (T, hold_(who))])
# ---------------------------------------------------------------- the mattress on its edge, .20 thick: 2.4 m from one to the other
def matt(t, T, who, back):
    k = tau * t / T; b = -np.cos(2 * k - .5); s = np.sin(k - .4); L = ((.128, -.330, .640 + .008 * b), (-.25, -.55, -.80), (-.92, .30, .10), (.8, .6, .1), (.50, .62, .62, .62)); R = ((-.128, -.345, 1.010 + .008 * b), (.12, -.94, .20), (.98, .10, .05), (-.85, .4, -.4), .16)
    d = W((.022 * s, .055, Z() - .050 + .009 * b), (8, -7 + 4 * np.cos(k), -2 * s), L, R, spine=(7, -4, 2), chest=(4, -3, 0), gaze=(4, 26, 4) if not back else (3, 38, 3), gazek=.95, lsh=(-2, 5), rsh=(0, 6), **knees); return step(d, t + (T / 2 if back else 0), T, .80, back=back, wide=.110, lift=.04)
@duo('mattress_forward', 1.05, True, speed=.80, note='behind the mattress: one hand under its lower edge on the left side, one flat on the right side; looks past it. .80 m/s')
def f(t, T, who): return matt(t, T, who, False)
@duo('mattress_back', 1.05, True, speed=-.80, note='in front of it, backwards, head turned to where the way goes')
def f(t, T, who): return matt(t, T, who, True)
# ---------------------------------------------------------------- hand in hand
@duo('hand_give', 1.2, events=dict(there=.55), palm=[.20, 1.0, .47], note='holds the left hand out, palm up, without looking at it: the eyes stay where the danger is. Stays out from .55 on')
def f(t, T, who):
    s0 = stand(who); out = lambda y, z: mix(s0, **W((.012, -.012, Z() - .018), (3, 4, 1), ((.205, y, z), (-.10, -.97, .06), (-.15, .10, .98), (.55, .5, -.8), (.05, .12, .14, .18)), None), spine=(6, 4, -1), gaze=(3, -20, 0), lsh=(1, 6)); return alive(flow(t, [(0, s0), (.20, mix(out(-.18, .93), gaze=(8, 10, 0))), (.55, out(-.330, 1.000)), (T, out(-.322, .995))]), t, .4, 3.4, False)
@duo('hand_lead', 1.10, True, speed=1.0, partner_at=[-.10, 0, -.80], note='goes first; the right hand stays behind, .45 back and .86 high, and holds on. 1.0 m/s. The other one plays hand_led .80 m behind')
def f(t, T, who):
    k = tau * t / T; b = -np.cos(2 * k - .5); s = np.sin(k - .4); d = W((.020 * s, .0, Z() - .030 + .012 * b), (5, -9 + 6 * np.cos(k), -2 * s), ((.225, -.040 + .10 * np.cos(k), .900), (-.05, -.30, -1), (-1, 0, .05), (.5, 1, -.2), .30), ((-.215, .345 + .012 * b, .875 + .008 * b), (.10, .80, -.52), (.55, -.45, -.62), (-.9, .1, .3), .72), spine=(5, -6 - 4 * np.cos(k), 1), chest=(3, -5, 0), gaze=(5, 4 + 9 * np.sin(k * .0 + .4), 0), gazek=.95, rsh=(0, -8), **knees); return step(d, t, T, 1.0, wide=.085, lift=.05, toe=20)
@duo('hand_led', 1.10, True, speed=1.0, note='is led: the left hand in the hand in front, .45 ahead and .86 high; the free one feels for the wall')
def f(t, T, who):
    k = tau * t / T; b = -np.cos(2 * k - .5); s = np.sin(k - .4); w = wob(t, T, 3); d = W((.018 * s, .010, Z() - .042 + .010 * b), (6, 8 + 5 * np.cos(k), -2 * s), ((.115, -.385 + .012 * b, .905 + .008 * b), (-.14, -.90, -.36), (-.80, .20, -.52), (.8, .4, -.5), .70), ((-.355, -.175 + .012 * w, 1.020), (-.30, -.75, .55), (-.35, -.80, .30), (-.7, .6, -.7), (.06, .10, .12, .16)), spine=(6, 4, 1), chest=(3, 4, 0), gaze=(9, 6 * w, 2), gazek=.95, lsh=(0, 9), **knees); return step(d, t + .10, T, 1.0, wide=.095, lift=.055, toe=14)
# ---------------------------------------------------------------- the hoist
@duo('wind_wheel', 1.4, True, turns=1, wheel=[0, 1.10, .50, .285], note='wheel of .57 m on a post, its middle 1.10 m high and .50 in front: the right hand goes round with the knob, the left one takes the rim from it in the lower half')
def f(t, T, who):
    k = tau * t / T; a = np.pi / 2 - k; R_ = .285; kx, kz = R_ * np.cos(a), R_ * np.sin(a); fd = unit(np.array([.32, -.88, -.10 - .2 * (kz / R_)])); R = ((kx - .020, -.500 + .085, 1.10 + kz + .012), tuple(fd), (.10, -.20, -.97), (-.85, .35, -.6), .84)
    al = np.radians(158 + 34 * np.sin(k + .5)); L = ((R_ * np.cos(al) * -1 * -1 * -1 * -1 if 0 else .285 * abs(np.cos(al)) + .012, -.425, 1.10 + .285 * np.sin(al) * .9 + .02), (-.30, -.90, .10), (-.90, .15, -.30), (.85, .35, -.6), .72)
    return W((.045 * np.cos(a), .055 - .025 * np.sin(k), Z() - .055 + .022 * np.sin(a)), (9 - 5 * np.sin(a), 6 * np.cos(a), 3 * np.cos(a)), L, R, (.150, -.12, 0, 0, 14), (-.155, .16, 0, 10, -18), spine=(11 - 6 * np.sin(a), 5 * np.cos(a), 0), chest=(5 - 3 * np.sin(a), 5 * np.cos(a), 0), gaze=(16, 0, 2), gazek=.85, lsh=(0, 6), rsh=(0, 6), **knees)
@duo('brake_hold', 3.0, True, lever=[-.05, 1.08, .40], note='the right hand keeps the lever of the brake down in front of him, the left lies on the post; the whole weight behind it; every now and then the thing jerks; he looks down into the shaft')
def f(t, T, who):
    j = np.exp(-((t - 1.15) / .06) ** 2) + .5 * np.exp(-((t - 1.34) / .07) ** 2) + .7 * np.exp(-((t - 2.45) / .05) ** 2); b = np.sin(tau * t / T); R = ((-.062, -.345 + .010 * j, 1.075 + .010 * j), (.30, -.86, -.35), (.45, .0, -.88), (-.75, .35, -.4), .88); L = ((.128, -.330, .905 + .004 * j), (-.45, -.85, -.10), (-.80, .20, -.50), (.8, .5, -.4), .62)
    return alive(W((-.012, .075 + .006 * j, Z() - .075), (16, 5, 0), L, R, (.130, -.13, 0, 0, 12), (-.150, .24, 0, 14, -20), spine=(11 + 1.5 * j, 3, 0), chest=(6, 3, 0), gaze=(36 + 2 * b, 9 + 3 * b, 3), gazek=.9, lsh=(3, 7), rsh=(3 + 2 * j, 8), **knees), t, .8, T / 2, False)
# ---------------------------------------------------------------- sitting
def seat_(who, hz, y=.06, feet=-.40, w=.105, **k):
    d = W((0, y, hz + .085), k.pop('hipr', (-6, 0, 0)), k.pop('L', None), k.pop('R', None), (w, feet, k.pop('lift', 0), 0, 7), (-w, feet, k.pop('liftr', 0), 0, -7), lk=(.10, -1, .9), rk=(-.10, -1, .9)); d.update(k); return d
@duo('booth_two', 5.0, True, seat=[0, .47, 0], note='on the bench of the photo booth, half a bench for each: one hand over mouth and nose, no breath, the eyes on the curtain; the other holds the sleeve next to it. Danny sits left in the picture, she right: put the roots .40 apart')
def f(t, T, who):
    k = tau * t / T; w = wob(t, T, 5); hd = H('Head'); s = 1 if who == 'Danny' else -1; dz = .47 + .085 - Z(); Hd = np.array([0, .06, hd[2] + dz]); near = -s     # the friend is at his left hand (his +x)
    arm = ((s * .245, -.075, .660), (s * .45, -.80, -.35), (-s * .30, .15, -.95), (s * .8, .7, -.1), .70); a, b = (arm, None) if s > 0 else (None, arm); q = 'r' if s > 0 else 'l'
    over = {q + 'hs': 'head', q + 'h': (near * (.092 if who == 'Danny' else .080), -.128 if who == 'Danny' else -.182, -.052), q + 'hr': ((-near * .90, -.20, .30), (-near * .20, .97, .06)), q + 'el': (near * .8, -.25, -.9), q + 'c': (.16, .18, .22, .28)}
    return seat_(who, .47, L=a, R=b, spine=(12, 2 * s, -3 * s), chest=(7, 0, -1 * s), gaze=(3 + .5 * w, 3 * s + 1.5 * w, 3 * s), gazek=1., **over, eyes=(0, 6 * np.sin(k), 0), lsh=(7 + .8 * w, 7), rsh=(7 + .8 * w, 7))
@duo('tucked_window', 6.0, True, seat=[0, .45, 0], note='set down on a chair in a window by somebody who cares how it looks: knees together, hands laid one on the other, chin straight. Only the chest moves, and the eyes')
def f(t, T, who):
    b = np.sin(tau * t / T * 2); q = np.exp(-((t - 3.6) / .25) ** 2); L = ((.090, -.190, .625), (-.75, -.62, -.12), (.0, -.05, -1), (.8, .6, .1), (.22, .24, .24, .26)); R = ((-.080, -.215, .650), (.80, -.55, -.10), (0, -.05, -1), (-.8, .6, .1), (.20, .22, .22, .24))
    return alive(seat_(who, .45, y=.10, feet=-.33, w=.062, hipr=(-1, 0, 0), L=L, R=R, spine=(0, 0, 0), chest=(-2 - .6 * b, 0, 0), gaze=(0, 0, 0), gazek=1., eyes=(0, 16 * q, 0)), t, .5, T / 2, False)
@duo('chair_sit', 4.0, True, seat=[0, .49, 0], note='in the hanging chair: belt across the lap, both hands round the front ropes at .23, feet on the little board; it swings a little, and he looks out, not down')
def f(t, T, who):
    k = tau * t / T; b = np.sin(k); g = lambda s: ((s * .205, -.150, .985 + .004 * b), (-s * .42, -.62, .66), (-s * .70, .10, -.70), (s * .7, .35, -.9), .88)
    return alive(seat_(who, .49, y=.045, feet=-.22, w=.11, lift=.0, L=g(1), R=g(-1), hipr=(-4, 0, 1.5 * b), spine=(8, 0, -1.0 * b), chest=(5, 0, 0), gaze=(4 + 1.5 * b, 8 * np.sin(k + .8), 0), gazek=.95, lsh=(4, 5), rsh=(4, 5)), t, .9, T / 2, False)
@duo('sit_letters_two', 6.0, True, seat=[0, .40, 0], note='on the board behind the letters: elbows on the knees, hands hanging into each other, watching the road; once a look to the other one. .90 m from root to root')
def f(t, T, who):
    s = 1 if who == 'Danny' else -1; q = np.exp(-((t - 3.8) / .55) ** 4); w = wob(t, T, 2); L = ((.052, -.420, .575), (-.42, -.55, -.72), (-.55, .72, -.30), (.9, .2, .25), (.34, .44, .50, .54)); R = ((-.062, -.405, .590), (.48, -.52, -.70), (.50, .75, -.25), (-.9, .2, .25), (.30, .40, .44, .50))
    return alive(seat_(who, .40, y=.08, feet=-.36, w=.135, hipr=(6, 0, 0), L=L, R=R, spine=(24, 0, 1), chest=(14, 0, 0), gaze=(5 + 2 * w, s * (-6 + 48 * q), 2 * s), gazek=.92, lsh=(2, 8), rsh=(2, 8)), t, 1.1, T / 2)
# ---------------------------------------------------------------- lying
def down(hip, hipr, **k): d = P(hip=tuple(np.array(hip, float) - H('Hips')), hipr=hipr, lfs='hips', rfs='hips'); d.update(k); return d
@duo('tucked_bed', 6.0, True, note='on the back in a bed that somebody else has made, head towards +y (behind the root), root = under the hips on top of the mattress: arms outside the cover, straight, palms down, mouth shut, eyes open')
def f(t, T, who):
    b = np.sin(tau * t / T * 2); q = np.exp(-((t - 4.2) / .3) ** 2); hd = lambda s: ((s * .265, -.100, .070), (s * .03, -1, -.02), (-s * .04, 0, -1), (s * .9, -.1, .2), (.10, .14, .14, .16))
    return down((0, 0, .135), (-90, 0, 0), spine=(3, 0, 0), chest=(4 - 1.0 * b, 0, 0), neck=(6, 0, 0), head=(9, 0, 0), eyes=(0, -18 * q, 0), lhs='world', rhs='world', lh=hd(1)[0], lhr=hd(1)[1:3], lel=hd(1)[3], lc=hd(1)[4], rh=hd(-1)[0], rhr=hd(-1)[1:3], rel=hd(-1)[3], rc=hd(-1)[4], lf=(-.020, 0, 0), rf=(.020, 0, 0), lfr=(38, 4, 0), rfr=(38, -4, 0), lk=(.02, -1, 0), rk=(-.02, -1, 0), lsp=0, rsp=0)
prone = lambda who, **k: down((0, .0, .160), (87, 0, 0), **{**dict(spine=(-9, 0, 0), chest=(-10, 0, 0), lf=(.050, .010, .0), rf=(-.075, .06, .10), lfr=(58, 14, 0), rfr=(52, -26, 0), lk=(.12, -1, 0), rk=(-.55, -1, 0)), **k})
def fl(s, x, y, z, f, p, e, c): l = 'l' if s > 0 else 'r'; return {l + 'hs': 'world', l + 'h': (s * x, y, z), l + 'hr': (tuple(unit(np.array(f, float))), tuple(unit(np.array(p, float)))), l + 'el': e, l + 'c': c}
@duo('lie_arms', 4.8, True, reach=[0, .06, .93], note='flat on the stomach in front of the steel, head to the front, root under the hips: both arms through a gap as low as a hand, as far as they go, palms up; the cheek is on the ground and the face turned to the right')
def f(t, T, who):
    k = tau * t / T; w = wob(t, T, 3); top = H('LeftUpperArm')[2] - Z(); r = top + (anim.L1 + anim.L2) * .93; g = lambda s, o: fl(s, .150 - .03 * o, -(r + .012 * np.sin(k + s)), .050, (-s * .06, -1, .02), (s * .10, .0, 1), (s * .9, .1, .1), (.10 + .08 * w, .16 + .10 * np.sin(k + s), .20 + .10 * np.sin(k + s - .5), .24 + .10 * np.sin(k + s - .9)))
    return alive(prone(who, spine=(-3, 0, 0), chest=(-1, 0, 0), neck=(-6, 26, 0), head=(-4, 40, 0), **g(1, 0), **g(-1, 1), lsh=(12, 0), rsh=(12, 0)), t, .8, T / 2, False)
@duo('jack_lie', 1.2, True, jack=[-.05, .10, .74], turns=1, note='on the stomach, on the left elbow; the right hand turns the screw of a jack that stands .74 m in front of the hips; every round costs him')
def f(t, T, who):
    k = tau * t / T; c, s = np.cos(k), np.sin(k); return prone(who, spine=(-15 + s, 0, 0), chest=(-16, 3 * c, 2), gaze=(14 + 2 * s, -4, 3), gazek=.75, **fl(1, .235, -.560, .045, (-.50, -.86, .02), (-.05, 0, -1), (.6, .5, -.8), (.30, .42, .46, .50)), **fl(-1, .080 - .045 * c, -.655, .150 + .045 * s, (.35, -.92, -.18 - .1 * s), (.90, .25, -.35), (-.9, .35, .3 + .25 * s), .84), lsh=(10, 4), rsh=(4, 6 + 2 * c))
@duo('slide_out', 2.4, root_moves=1.2, note='on the back, feet first to the front, pulled by the ankles (scene: root 1.2 m to the front between .2 and 1.7): the arms stay behind him, the head bumps over the sill at .9, then he lifts it and sees by whom')
def f(t, T, who):
    p = ease(t, .15, 1.6); bump = np.exp(-((t - .9) / .07) ** 2); up = sm((t - 1.65) / .5); hd = H('Head')[2] - Z(); tr = lambda s: fl(s, lerp(.18, .30, p) , lerp(hd + .30, .28, sm((t - 1.5) / .7) * .9), lerp(.055, .05, p), (s * lerp(.05, .5, up), lerp(1, -.55, up), 0), (0, 0, lerp(1, -1, up) if abs(up - .5) > .02 else .05), (s * 1, .1, .1), .25)
    return down((.012 * np.sin(5 * t) * (1 - up), 0, .145 + .02 * bump), (-90 + 6 * up, 3 * np.sin(5 * t) * (1 - up), 0), spine=(4 + 16 * up, 0, 0), chest=(4 + 14 * up, 0, 0), neck=(4 + 14 * bump + 18 * up, 0, 0), head=(6 + 10 * bump + 14 * up, 6 * np.sin(5 * t) * (1 - up), 0), **tr(1), **tr(-1), lf=(-.02, -.02, .015), rf=(.02, -.02, .015), lfr=(24, 8, 0), rfr=(24, -8, 0), lk=(.05, -1, 0), rk=(-.05, -1, 0))
# ---------------------------------------------------------------- inside the washing machine: .56 wide, .54 deep, .74 high
def folded(who, breath=0., t=0):
    z = .130; g = lambda s: ((s * .150, -.215, z + .250), (-s * .80, -.35, -.40), (-s * .45, .85, -.10), (s * .9, .1, -.5), .45)
    return W((0, .165, z), (-14, 0, 0), g(1), g(-1), (.078, -.150, .012, 0, 4), (-.078, -.150, .012, 0, -4), spine=(38 + breath, 0, 0), chest=(26 + breath, 0, 0), neck=(8, 0, 0), head=(-16, 8, 0), lk=(.10, -.45, 1.), rk=(-.10, -.45, 1.), lsh=(2, 12), rsh=(2, 12))
@duo('washer_hold', 5.0, True, note='inside the shell of a washing machine: knees under the chin, arms round the shins, breath through the mouth, one eye at the round glass')
def f(t, T, who): w = wob(t, T, 2); d = folded(who, 1.1 * np.sin(tau * t / T * 2)); d['head'] = (-18 + w, 8 + 2 * w, 2); return d
@duo('washer_climb', 2.6, events=dict(foot_in=.75, inside=2.2), note='backwards into it, from the open back: hand on the lid, sits down on the floor of it, draws the legs in, folds up; ends in washer_hold. The machine stands round the root, its front = the front of the player; he starts .0 m from its middle, so let the scene hide the lid while he sinks, or push the machine over him')
def f(t, T, who):
    s0 = stand(who); e = folded(who); hands = lambda x, y, z, c: (((x, y, z), (.05, -.7, -.7), (-.4, .2, -.9), (.9, .5, 0), c), ((-x, y, z), (-.05, -.7, -.7), (.4, .2, -.9), (-.9, .5, 0), c)); L, R = hands(.29, -.05, .72, .3); a = mix(s0, **W((0, .10, Z() - .26), (30, 0, 0), L, R, (.095, -.12, 0, 0, 8), (-.095, -.10, 0, 0, -8)), spine=(18, 0, 0), chest=(10, 0, 0), gaze=(38, 6, 0), gazek=.8, lk=(.3, -1, .1), rk=(-.3, -1, .1)); L, R = hands(.27, .02, .42, .2); b = mix(a, **W((0, .150, .44), (34, 0, 0), L, R, (.085, -.16, .006, 0, 5), (-.085, -.16, .006, 0, -5)), spine=(30, 0, 0), chest=(20, 0, 0), gaze=(46, 0, 0), gazek=.6, lk=(.25, -1, .5), rk=(-.25, -1, .5))
    e2 = mix(e, gazek=0., gaze=(60, 0, 0)); return flow(t, [(0, mix(s0, gaze=(20, 0, 0))), (.75, a), (1.45, b), (2.2, e2), (T, e2)])
# ---------------------------------------------------------------- out
def export():
    "p2_moves.export writes to its own names: here the names of this file"
    import bpy, json, anims, time; from paths import OUT
    for who in ('Danny', 'Zoe'):
        t0 = time.time(); p2_rigs.use(who); bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; sc.render.fps = 30; arm = anims.rig(anim.B); C_ = {}
        for k in sorted(k for k in MOVES if MOVES[k]['who'] == who):
            m = MOVES[k]; R, Hp = frames(k); R[-1] = R[0] if m['loop'] else R[-1]; Hp[-1] = Hp[0] if m['loop'] else Hp[-1]; anims.add_clip(arm, anim.B, k, R, Hp); C_[k] = (R, Hp, m['loop'], dict({a: b for a, b in m['info'].items() if b is not None}, partner=m['partner'], source='keyed by hand', body=who))
        sc.frame_start, sc.frame_end = 0, 300; sc.frame_set(-10); nm = f'Human_Anims_Duo_{who}'; bpy.ops.object.select_all(action='DESELECT'); arm.select_set(True); bpy.context.view_layer.objects.active = arm; exec(FBX, dict(bpy=bpy, OUT=OUT, nm=nm, long=False))
        anims.manifest(f'{OUT}/Anims/{nm}.json', C_, f'Anims/{nm}.fbx', dict(note=f'the night for two, made on the body of {who}; hands and feet meet exactly when that body plays them')); print('DONE', nm, len(C_), 'clips', round(os.path.getsize(f'{OUT}/Anims/{nm}.fbx') / 1e6, 2), 'MB', round(time.time() - t0), 's')
import inspect
FBX = next(l.strip() for l in inspect.getsource(pm.export).split('\n') if 'export_scene.fbx' in l)
if __name__ == '__main__':
    if sys.argv[1] == 'export': export()
    else: a = sys.argv[4:]; sheet(sys.argv[2], sys.argv[3].split(','), float(a[0]) if a else 30, int(a[1]) if len(a) > 1 else 6, w=int(a[2]) if len(a) > 2 else 250)
