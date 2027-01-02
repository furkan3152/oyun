"""What thirty years have done to the suit. 1996 is painted in peeky_tex.py and stays as it is; everything here is only on him as
he is tonight. Nothing is dirt for its own sake, every mark has a cause:
  worn to the backing   elbows, knees, seat, the belly (children), the middle of the face (kissed and wiped for thirty years)
  hands                 grease where he is held: waist, belly, back, and one pair on his cheeks, the thumbs under the eyes
  water                 the leak over his right shoulder, the cellar up to his shins, one run over the crown of the head
  sleep                 his right side is pressed flat and grey: that is the side he lies on
  his right sleeve      brown and stiff from the wrist to the middle joint: he wipes other people with it (17, section 2)
  the collar            dark and stiff (17, section 3)
  sewing                every seam by several hands with several threads; the long seam down the belly, by which somebody went in;
                        seven short stitches on the breast and the place for an eighth, marked with chalk
  the open seam         his right armhole. What shows in it is not stuffing: it is the lacquered shoulder of a shop figure
"""
from peeky_rig import *
import peeky_head as H

NA, NB, NC, ND = Noise(3), Noise(41), Noise(97), Noise(211)
FC = H.FC.astype(F)
hx = hexc
L1 = float(np.linalg.norm(ELB - SHO))
L2 = L1 + float(np.linalg.norm(ELB2 - ELB))
L3 = L2 + float(np.linalg.norm(WRI - ELB2))
V3 = lambda *a: np.array(a, F)


def gs(x, c, w):
    return np.exp(-((x - c) / w) ** 2)


def rnd(c, k=0.0):
    return np.modf(np.abs(np.sin(c * 12.9898 + k * 78.233 + 1.7)) * 43758.5453)[0].astype(F)


def hand(u, v, s=1.0):
    """signed distance to a printed hand, metres: u towards the fingers, v towards the thumb, origin in the palm"""
    u, v = u / s, v / s
    d = np.hypot(np.maximum(np.abs(u) - .022, 0), np.maximum(np.abs(v) - .020, 0)) - .020
    for v0, v1, l, r in ((.029, .036, .070, .0082), (.010, .012, .080, .0085), (-.010, -.013, .073, .0080), (-.028, -.039, .055, .0070)):
        t = np.clip((u - .046) / l, 0, 1)
        d = np.minimum(d, np.hypot(u - .046 - t * l, v - v0 - (v1 - v0) * t) - r)
    t = np.clip(((u + .012) * .55 + (v - .030) * .83) / .062, 0, 1)
    return np.minimum(d, np.hypot(u + .012 - .034 * t, v - .030 - .0515 * t) - .0095) * s


# on the cloth: (x, z), turn of the fingers in degrees (0 = towards +x, 90 = up), thumb side, size, strength, front -1 / back +1
HANDS = (((.150, 1.285), 205, 1, 1.0, .85, -1), ((-.155, 1.262), -22, -1, 1.0, .75, -1), ((.040, 1.345), 96, 1, .62, .7, -1), ((-.046, 1.395), 78, -1, .58, .65, -1),
         ((.092, 1.60), 158, 1, 1.0, .9, 1), ((-.100, 1.565), 26, -1, 1.0, .9, 1), ((.088, .97), 250, 1, 1.0, .6, -1))
# on the head: (angle round, angle up), turn, thumb side, size, strength
CHEEKS = ((50, -19, 66, -1, .90, 1.0), (-53, -16, 112, 1, .90, .95))


def prints(P0, hd, arm, ph, th, r, n1):
    out = np.zeros(len(P0), F)
    for (cx, cz), a, sd, s, k, side in HANDS:
        c, q = math.cos(math.radians(a)), math.sin(math.radians(a))
        dx, dz = P0[:, 0] - cx, P0[:, 2] - cz
        m = (~hd) & (arm < .5) & (P0[:, 1] * side > 0) & (np.abs(dx) < .2) & (np.abs(dz) < .2)
        d = hand(dx * c + dz * q, sd * (dx * q - dz * c) * (1 if side < 0 else -1), s) + n1 * .006
        out = np.maximum(out, np.where(m, smooth(.006, -.004, d) * k, 0))
    for cp, ct, a, sd, s, k in CHEEKS:
        c, q = math.cos(math.radians(a)), math.sin(math.radians(a))
        dx = ((ph - cp + 180) % 360 - 180) * H.D2 * r * np.cos(ct * H.D2)
        dz = (th - ct) * H.D2 * r
        d = hand(dx * c + dz * q, sd * (dx * q - dz * c), s) + n1 * .005
        out = np.maximum(out, np.where(hd & (np.abs(dx) < .2), smooth(.005, -.004, d) * k, 0))
    return out


def rings(s, k=1.0):
    """a water mark: s metres inside its edge. The line where it stopped, and where it stopped the times before"""
    return np.clip(smooth(-.0025, .0015, s) * smooth(.0125, .0045, s) + .55 * gs(s, .024 * k, .0055) + .38 * gs(s, .047 * k, .008), 0, 1)


def mend(z):
    """the long seam down the belly: x at the height z"""
    return .014 + .016 * np.sin(z * 15 + .6) + .007 * np.sin(z * 41)


MEND = (1.225, 1.690)
GAP = (1.672, .088, .0205)                     # middle, half length, half width at the widest


def fields(f, P, N, P0, N0, hd, inside, arm_axis):
    """adds the years to what peeky_tex.fields has measured; replaces length, matting, water and dust"""
    n = len(P)
    x, y, z = P0.T
    ax = np.abs(x)
    ph, th, r, arm = f['ph'], f['th'], f['r'], f['arm']
    f['day'] = f['R'].copy()                                          # as long as it is in the clean suit: for 1996 and for the day
    tt, off, ad = arm_axis(P0)
    sleeve = arm > .5
    body = ~hd & ~sleeve
    his_r = x < 0
    low = ND.fbm(P0, 2.7, 3)
    mid = NC.fbm(P0 + 3.1, 13, 3)
    fine = ND.fbm(P0, 48, 2)
    f['low'], f['mid2'], f['fine'] = low, mid, fine
    # ---- the pile has felted into pads as long as a finger
    w = np.stack([NA(P0, 21, 5.5), NA(P0, 21, 15.5), NA(P0, 21, 25.5)], 1).astype(F)
    w += .7 * np.stack([NB(P0, 55, 5.5), NB(P0, 55, 15.5), NB(P0, 55, 25.5)], 1).astype(F)
    c1, c2, ci = worley((P0 + w * .017) * V3(1, 1, .46), 1 / .029, 5)
    f['tuft'], f['crease'], f['tuft_i'] = np.clip(1 - c1 * 1.1, 0, 1), smooth(.26, .02, c2 - c1) * smooth(-.12, .22, mid + .6 * low), ci
    # ---- where it is worn through
    front = y < 0
    back_ = smooth(-.02, .03, off[:, 1])
    elb = np.maximum(gs(tt, L1, .085), .95 * gs(tt, L2, .075)) * (.35 + .65 * back_) * sleeve
    knee = gs(z, .69, .095) * gs(ax, .135, .062) * (y < -.03) * ~hd
    seat = gs(z, 1.12, .07) * gs(ax, .09, .06) * (y > .06) * ~hd
    belly = np.exp(-((x - .008) / .100) ** 2 - ((z - 1.425) / .135) ** 2) * front * body
    blade = gs(z, 1.665, .055) * gs(ax, .10, .06) * (y > .05) * body
    pn = NB.fbm(P0 + 1.3, 8.5, 4)
    face = np.exp(-np.abs((ph + 4) / 46) ** 2.6 - np.abs((th + 13 - 17 * gs(ph, -7, 17) + 13 * pn) / 22) ** 2.6) * hd * (1 - .30 * smooth(.08, .26, NC.fbm(P0, 15, 3)))
    face = np.maximum(face, .95 * np.exp(-((ph + 24 + 30 * pn) / 15) ** 2 - ((th - 37 + 40 * pn) / 17) ** 2) * hd)              # and the forehead, where he leans it against doors
    temple = np.exp(-((P0 - (FC + V3(-.150, -.070, .120))) ** 2).sum(1) / .070 ** 2) * hd
    under = .62 * smooth(L2 + .02, L2 + .12, tt) * smooth(L3 + .02, L3 - .10, tt) * smooth(.0, -.03, off[:, 1]) * sleeve
    b = np.maximum.reduce([1.10 * elb, 1.08 * knee, .9 * seat, 1.0 * belly, .78 * blade, 1.02 * face, 1.05 * temple, under])
    f['thin'] = np.clip(b, 0, 1)
    fray = NA((P0 + .006 * w) * V3(260, 260, 42)) + .6 * NB((P0 + .006 * w) * V3(520, 520, 70))
    f['bald'] = smooth(.42, .64, b + .26 * mid + .20 * (f['tuft'] - .45) + .20 * fine + .30 * fray * smooth(.15, .5, b))
    f['hole'] = smooth(.20, .27, NC.fbm(P0, 34, 2) - .30 * (1 - smooth(.80, 1.05, b))) * f['bald'] * ~hd          # eaten: the backing itself has gone
    # ---- the side he lies on
    f['lain'] = np.clip(smooth(.10, .85, -N0[:, 0]) * his_r * np.where(hd, 1, smooth(.15, .6, z)) * (.75 + .9 * low), 0, 1)
    # ---- grease: mouth, cuffs, armpits, hands
    f['print'] = prints(P0, hd, arm, ph, th, r, mid) * np.clip(1.0 + .9 * fine + .4 * mid, .35, 1)
    ds = (th - H.smile_theta(ph).astype(F)) * H.D2 * r
    on = smooth(1.35, .75, np.abs(ph / np.where(ph > 0, H.ENDL + 6, H.ENDR - 6)))
    ends = gs(ph, H.ENDL, 9) + gs(ph, H.ENDR, 10)
    mouth = (np.exp(-(ds / np.where(ds > 0, .017, .030)) ** 2) * (1 + .5 * ends) + .75 * gs(ph, 4, 17) * smooth(-.16, -.02, ds) * (ds < .01)) * on
    f['mouth'] = np.clip(mouth * (.95 + 1.1 * mid + .5 * fine), 0, 1) * hd
    f['ds'] = np.where(hd, ds, 9)
    cuff = smooth(L3 - .21, L3 - .03, tt + .07 * mid) * sleeve
    pit = np.exp(-(((ax - .185) / .05) ** 2 + ((z - 1.56) / .07) ** 2)) * ~hd
    fly = gs(z, 1.10, .10) * gs(x, 0, .10) * front * ~hd
    f['grease'] = np.clip(np.maximum.reduce([.95 * cuff, .8 * pit, .45 * fly]) * (.9 + .9 * mid + .5 * fine), 0, 1)
    # ---- what the sleeve has wiped off, and the collar
    s = gs(tt, L2 + .205, .135) * (.30 + .70 * smooth(.04, -.03, off[:, 1])) * sleeve * his_r
    sl = smooth(.36, .50, s + .42 * mid + .16 * fine) * (s > .05)
    nk = smooth(-.085, -.020, z - 1.850 + .25 * y + .05 * mid) * body * (z > 1.66)
    f['brown'] = np.clip(np.maximum(sl, nk * .9), 0, 1)
    f['brown_e'] = gs(s + .42 * mid + .16 * fine, .40, .05) * (s > .05)
    # ---- water, in hanging space
    wob = NB.fbm(P * V3(1, 1, .6), 7.5, 4)
    s1 = -.055 - P[:, 0] + .085 * wob + .055 * np.sin(P[:, 2] * 7.0)
    s1 = np.minimum(s1, (P[:, 2] - 1.235 - .10 * ND(P * V3(1, 1, 0), 13)) * .9)
    s1 = np.where(body | (sleeve & (tt < .18) & his_r), s1, -1)
    lvl = .415 + .055 * ND(P0 * V3(1, 1, 0), 6) + .030 * wob
    s2 = np.where(hd, -1, lvl - P[:, 2])
    edge = 64 - 56 * gs(ph, 60, 24) - 26 * gs(ph, -12, 11) + 20 * NB.fbm(P0, 8, 3)
    s3 = np.where(hd, (th - edge) * H.D2 * .21, -1)
    s4 = np.where(body & front, .062 - np.hypot((x - .115) * 1.1, z - 1.155) + .05 * wob, -1)           # something was spilt on his hip
    wet = np.maximum.reduce([.75 * smooth(0, .01, s1), smooth(0, .012, s2), .8 * smooth(0, .008, s3), .7 * smooth(0, .01, s4)])
    f['wet'] = wet
    f['tide'] = np.maximum.reduce([rings(s1, 1.1), rings(s2, 1.6), rings(s3, .7), .8 * rings(s4, .8)]) * np.clip(.80 + .9 * NC.fbm(P, 10, 2), .30, 1)
    f['hem'] = smooth(.44, .05, P[:, 2] + .09 * mid) * ~hd
    # ---- a bloom of mould where it stayed wet
    zone = np.maximum.reduce([gs(ph, 100, 30) * gs(th, -22, 26) * hd, .9 * gs(x, .150, .075) * gs(z, 1.30, .15) * body, gs(z, 1.36, .15) * (y > 0) * body, .95 * gs(P[:, 2], .46, .10) * ~hd * (x > 0),
                              .8 * gs(ph, -28, 16) * gs(th, -52, 12) * hd, .7 * gs(tt, .22, .12) * sleeve * (x > 0)])
    m1, m2, mi = worley(P0, 1 / .034, 8)
    zone = smooth(.30, .80, zone + .45 * mid)
    rad = (.10 + .50 * mi) * zone + 1e-4
    k1, k2, ki = worley(P0 + .002 * fine[:, None], 1 / .0042, 12)
    j1, j2, ji = worley(P0, 1 / .0105, 13)
    f['mould'] = smooth(1.15, .75, m1 / rad) * (rad > .06)                                                       # a pale skin, and black heads in it, thickest in the middle
    f['spots'] = np.maximum(smooth(1.0, .2, m1 / rad) * smooth(.60, .25, k1 + .35 * ki), smooth(.20, .10, j1) * (ji > .72) * zone * .8) * (zone > .02)
    # ---- dust on what faces up; four fingers have been through it
    up = np.maximum(smooth(.22, .80, N[:, 2]), 0)
    dust = up * (.85 + .6 * NB.fbm(P, 11, 3)) * np.where(P0[:, 2] > .9, 1, .45)
    u = (x + .052 + .10 * (y + .30)) / .0235
    i = np.round(u)
    fing = smooth(.36, .22, np.abs(u - i)) * (i >= 0) * (i <= 3) * smooth(-.455 + .012 * np.abs(i - 1.4), -.440 + .012 * np.abs(i - 1.4), y) * smooth(-.275, -.300, y + .008 * i) * (P0[:, 2] > 2.12)
    f['dust'] = np.clip(dust, 0, 1) * (1 - .9 * fing * hd)
    # ---- the eyes weep: oil and rust out of the mounts
    weep = np.zeros(n, F)
    for e, runs in ((0, ((.006, .060, .0060),)), (1, ((-.010, .135, .0075), (.011, .070, .0045)))):
        c = H.eye_center(e).astype(F)
        for o, ln, wd in runs:
            dz = c[2] - z
            weep = np.maximum(weep, gs(x - c[0] - o + .010 * NA(P0 * V3(0, 0, 1), 26, 9.0 * e), 0, wd * (1 + 1.3 * smooth(ln * .3, ln, dz))) * smooth(.022, .034, dz) * smooth(ln, ln * .45, dz) * (y < FC[1]))
    f['weep'] = weep * hd
    # ---- the open seam
    gd = np.abs(ax - .200 - .035 * np.cos((z - 1.70) * 14))
    t = (z - GAP[0]) / GAP[1]
    half = GAP[2] * np.clip(1 - t * t, 0, 1) ** .75 * (1 + .30 * NA(P0 * V3(0, 0, 1), 60, 4.0)) - .0006
    f['gap'] = np.where(~hd & his_r & (y < .035) & (np.abs(t) < 1), half - gd, -1.0)
    # ---- the long seam down the belly
    f['mend_d'] = np.where(body & front & (z > MEND[0]) & (z < MEND[1]), np.abs(x - mend(z)), 1.0)
    # ---- length, 1 = 42 mm
    m = np.clip(.45 + .8 * low + .55 * mid + .55 * f['grease'] + .5 * f['lain'] + .35 * f['wet'], 0, 1)
    f['mat'] = m
    R = np.where(hd, .20, .25) * (.50 + .95 * f['tuft']) * (1 - .30 * f['crease']) * (1 + .7 * low)
    R *= 1 - .50 * f['lain'] - .25 * f['wet'] - .30 * f['grease'] - .25 * f['brown']
    R *= 1 - .55 * f['print']
    R *= 1 - .985 * smooth(.25, .75, f['bald'])
    R *= 1 - .70 * smooth(.35, .9, f['thin'])
    R *= 1 - .85 * f['eye']
    R *= 1 - .85 * np.exp(-(f['ds'] / .014) ** 2)
    R *= 1 - .55 * np.exp(-(f['seam_d'] / .008) ** 2)
    R *= 1 - .8 * np.exp(-(f['mend_d'] / .018) ** 2)
    R *= 1 - .5 * np.exp(-(f['patch_d'] / .006) ** 2)
    R *= smooth(-.030, -.045, f['gap']) + 1.0 * (f['gap'] < -.9)                      # no strand may stand in front of the opening
    f['R'] = np.clip(R, 0, 1).astype(F) * (1 - inside)
    f['tt'], f['off'] = tt, off
    return f


# hands that have sewn here: thread, spacing, half length, half width, slant, how often a stitch is missing, pull
STYLE = np.array([[.0115, .0036, .07, .2, .15, .5], [.0210, .0105, .055, .7, .10, 1.3], [.0150, .0082, .085, -.5, .05, 1.0], [.0300, .0130, .05, 1.1, .20, .5], [.0080, .0060, .11, .0, .10, .8], [.0200, .0000, .05, .0, 1.1, .2]], F)
TCOL = np.array([hx(c) for c in ('#3b3022', '#171513', '#a59c86', '#5d2f28', '#47503a', '#171513')], F)


def stitches(D, S, K, P0, sgn):
    """thread over a seam whose nearest point is D metres away at the length S. Every hand's breadth it is somebody else's work"""
    seg = np.floor(S / .135 + K * 3.7 + .35 * NA(P0, 6))
    i = np.minimum((rnd(seg, K * 1.0) * 6).astype(int), 5)
    q = STYLE[i]
    u = S / q[:, 0]
    c = np.floor(u)
    a = rnd(c, K + .5)
    b = rnd(c, K + 2.5)
    v = u - c - .5 - (a - .5) * .45 + sgn * D / q[:, 0] * (q[:, 3] + (b - .5) * .8)
    ln = q[:, 1] * (.65 + .7 * b)
    th = smooth(q[:, 2] * 1.5, q[:, 2] * .8, np.abs(v)) * smooth(ln, ln * .85, D) * (a > q[:, 4])
    knot = smooth(.0026, .0016, np.hypot((u - c - .5) * q[:, 0], D - ln)) * (b > .90) * (ln > .004)
    return np.maximum(th, knot), TCOL[i], q[:, 5], i


def lacquered(P0, t, gd):
    """what is in there: the turned ball of a shoulder, flesh-coloured lacquer, crazed, with the parting line of its mould"""
    a = NA.fbm(P0, 30, 3)
    c = mix(hx('#b7a48c'), hx('#a08c72'), np.clip(.5 + 1.4 * a, 0, 1))
    cr = NC.ridged(P0, 95, 2)
    c = mix(c, hx('#3c2e22'), smooth(.035, .008, cr) * smooth(-.05, .2, a) * .75)
    joint = np.exp(-((P0[:, 2] - 1.690 + .25 * (P0[:, 0] + .2)) / .0016) ** 2)
    c = mix(c, hx('#1d1713'), joint * .9)
    c = mix(c, hx('#5d4c38'), np.exp(-((P0[:, 2] - 1.690 + .25 * (P0[:, 0] + .2)) / .010) ** 2) * .45)
    c = mix(c, hx('#55432f'), np.clip(NB.fbm(P0, 60, 3) * 1.3 - .05, 0, .5))
    return c, -joint * .0012 - smooth(.035, .008, cr) * .0002, .26 + .25 * np.clip(.5 + a, 0, 1)


def paint(f, P, N, P0, N0, hd, inside, ao, zip_):
    """-> colour (sRGB), height (m), roughness, dirt, metal"""
    n = len(P)
    ph, th, r = f['ph'], f['th'], f['r']
    low, mid, fine = f['low'], f['mid2'], f['fine']
    q = np.where(hd[:, None], np.stack([np.radians(ph) * r * np.cos(np.radians(th)), r * 0 + 3, np.radians(th) * r], 1), P0).astype(F)
    q2 = q + np.stack([NA(P0, 30), NA(P0, 30, 9.1), NA(P0, 30, 19.1) * .5], 1).astype(F) * .010               # it lies as it was left, not as it was combed
    s1 = NA(q2 * V3(430, 430, 75))
    s2 = NB(q2 * V3(800, 800, 140))
    st = .62 * s1 + .38 * s2
    qw = q2 + np.stack([NA(P0, 85, 3.3), NA(P0, 85, 17.1), NA(P0, 60, 29.4)], 1).astype(F) * .008
    d1, d2, ci = worley(qw * V3(1, 1, .30), 1 / .0095)
    lock = np.clip(1 - d1 * 1.05, 0, 1)
    gap_ = smooth(.45, .0, d2 - d1)
    m, bald, bel, pat = f['mat'], f['bald'], f['belly'], f['patch']
    pile = 1 - bald
    # ---- what is left of the mustard
    c = mix(hx('#7d6947'), hx('#a48b55'), np.clip(.5 + .9 * low + .35 * mid, 0, 1))
    c = mix(c, hx('#7f7a70'), np.clip(.24 + 1.1 * ND.fbm(P0 + 7, 4.2, 3), 0, .70))                                  # dead and cold where light and lime have been
    c = mix(c, hx('#97907c'), f['sun'] * .40)
    c = mix(c, mix(hx('#989079'), hx('#756b53'), np.clip(.45 + 1.0 * low + .5 * mid, 0, 1)), bel * .92)
    for i, p in enumerate(('#5f5233', '#5a5346', '#4b4637')):
        c = mix(c, hx(p), pat * (f['patch_i'] == i) * .92)
    c = mix(c, hx('#6c665b'), f['lain'] * .55)
    c = mix(c, hx('#584b36'), np.clip(m - .52, 0, .5) * .95 * (1 - .4 * bel))
    # ---- pads and strands
    c = c * (1 + .24 * st + (lock - .45) * .20 * m + (f['tuft'] - .45) * .11 + (f['tuft_i'] - .5) * .05)[:, None]
    c = mix(c, hx('#2f281e'), np.clip(f['crease'] * (.04 + .34 * m * m) + .20 * gap_ * m, 0, .6) * pile)
    c = c * (1 + .55 * np.clip(low + .25 * mid, -.6, .5))[:, None]                                                  # dark and light in pieces as large as a hand
    # ---- worn to the backing: grey cotton, shiny where it was rubbed most, a rim of broken pile round it
    wv = np.sin(q[:, 0] * 2900 + 3 * NA(P0, 60)) * np.sin(q[:, 2] * 2900 + q[:, 1] * 2100)
    knit = mix(hx('#67635b'), hx('#858075'), np.clip(.5 + .35 * wv + .7 * mid + .4 * low, 0, 1))
    knit = mix(knit, hx('#928c80'), np.clip(f['thin'] - .72, 0, .3) * 1.6)
    knit = mix(knit, hx('#8f7f57') * .85, smooth(.45, .75, lock * (.6 + fine)) * .45)                             # single tufts that have held
    knit = mix(knit, hx('#4b4335'), smooth(-.10, .45, NB.fbm(P0, 11, 4) + .4 * mid + .3 * fine) * .75)                            # cotton takes every stain and keeps it
    knit = mix(knit, hx('#3a2f22'), smooth(.06, .30, NC.fbm(P0 + 5, 19, 4)) * .5)
    at = (np.radians(ph) * r + .004 * NA(P0, 35)) * 1.0
    wr = np.abs(NA(np.stack([at / .0085, f['ds'] / .060, 0 * at], 1).astype(F)) + .5 * NB(np.stack([at / .0040, f['ds'] / .035, 0 * at], 1).astype(F)))
    wr = smooth(.16, .0, wr) * np.exp(-np.abs(f['ds']) / .020) * hd * smooth(74, 58, np.abs(ph))                                # the thread has been pulled: the cloth runs towards it in creases, like a lip
    c = mix(c, knit, bald)
    rim = np.clip(4 * bald * (1 - bald), 0, 1)
    c = mix(c, hx('#3a3226'), rim * .55)
    c = mix(c, hx('#1b1713'), f['hole'] * .9)
    # ---- water
    c = mix(c, mix(c, hx('#77736a'), .45) * .86, f['wet'] * .8)
    c = mix(c, hx('#3b2c1c'), f['tide'] * .84)
    c = mix(c, hx('#453d31'), f['hem'] * np.clip(.60 + .8 * mid, 0, 1))
    c = mix(c, hx('#7c786d'), f['hem'] * smooth(.02, .22, NB.fbm(P, 26, 3)) * .55)                                  # dried silt
    # ---- grease and hands
    dark = hx('#241e17')
    c = mix(c, dark, f['grease'] * .78)
    c = mix(c, hx('#1a150f'), f['print'] * .86)
    # ---- mould
    c = mix(c, hx('#7d8377'), f['mould'] * .42 * np.clip(.7 + fine, 0, 1))
    c = mix(c, hx('#20231d'), f['spots'] * .85)
    # ---- the sleeve, the collar
    c = mix(c, hx('#2d1c15') * (1 + .5 * fine + .3 * st)[:, None], f['brown'] * .90)
    c = mix(c, hx('#1c110d'), f['brown_e'] * .55)
    # ---- the face
    ey = f['eye'] ** .8
    c = mix(c, hx('#15110d'), np.clip(ey * (1.05 + .5 * mid), 0, .96))
    c = mix(c, hx('#271a12'), np.clip(f['weep'] * (.95 + .8 * fine), 0, .90))
    c = mix(c, hx('#1d1711'), np.clip(f['mouth'] * .95, 0, .92))
    c = mix(c, hx('#1b150f'), wr * .60)
    ds = f['ds']
    holes, ghost = np.zeros(n, F), np.zeros(n, F)
    arc = np.radians(ph) * r * np.cos(np.radians(th))
    for o, a0, a1, k in ((.0120, -24, 23, .0050), (.0235, -40, 30, .0078), (-.0150, -33, 38, .0070)):        # where it was unpicked and sewn again, a little wider every time
        on = smooth(a0 - 2, a0 + 2, ph) * smooth(a1 + 2, a1 - 2, ph) * hd
        u = arc / k
        j = np.round(u)
        off = ds - o - .0012 * (rnd(j, o * 900) - .5) - .0016 * NA(P0, 40, o * 50)
        holes = np.maximum(holes, smooth(1.5, .7, np.hypot((u - j + .5 * (rnd(j, o * 700) - .5)) * k / .0008, off / (.0008 + .0022 * rnd(j, 9 + o * 300) ** 3))) * on * (rnd(j, 3 + o * 100) > .35))
        ghost = np.maximum(ghost, gs(off, 0, .0016) * on)
    c = mix(c, hx('#3f372c'), ghost * .42)
    c = mix(c, hx('#0f0c09'), holes * .92)
    # ---- dust lies over everything that faces up, soot where cloth touches cloth
    c = mix(c, hx('#8d8a83'), f['dust'] * .66)
    c = mix(c, hx('#2a231a'), np.clip((.56 - ao) * 1.2, 0, .5))
    w1, w2, wi = worley(P0, 1 / .021, 9)
    spk = (w1 < .10 + .10 * (wi - .5)) & (wi > .55) & (P0[:, 2] > 1.52) & (P0[:, 0] > .02) & (N[:, 2] > .15) & ~hd
    c = np.where(spk[:, None], hx('#a5a196') * (.85 + .2 * wi)[:, None], c)                                       # ceiling paint
    # ---- sewing
    D, S, K = f['seam_d'], f['seam_s'], f['seam_k'].astype(F)
    z_ = zip_(D, S, f['seam_k'])
    sgn = np.sign(NA(P0, 2.0) * 0 + P0[:, 0] - .001) * np.where(f['seam_k'] == 4, 1, 1)
    dash, tc, pull, kind = stitches(D, S, K, P0, sgn)
    dash = dash * (f['seam_k'] != 2) * (f['seam_k'] > 0)
    bite = np.exp(-(D / .016) ** 2) * (.5 + .5 * np.sin(S * 2 * np.pi / .019 + 5 * NA(P0, 17) + 2.5 * NB(P0, 40))) * pull * np.clip(.7 + 1.3 * mid, 0, 1.4)
    opn = np.clip(.0016 + .0030 * NB.fbm(P0, 16, 2) + .0014 * (kind == 5) + .0008 * (kind == 3), .0006, .0045)     # how far the two edges have come apart
    c = c * (1 - .45 * np.exp(-(D / .0075) ** 2))[:, None]
    c = mix(c, hx('#0e0b08'), smooth(opn * 1.5, opn * .8, D) * .93 * (f['seam_k'] != 2))
    c = mix(c, tc * (1 + .30 * np.sin((S + D) * 4200) + .3 * fine)[:, None], dash * .92)
    be = f['belly_edge']
    c = mix(c, hx('#1a150f'), np.exp(-(be / .0022) ** 2) * .75)
    # the long seam
    md, z = f['mend_d'], P0[:, 2]
    per = np.where(z > 1.40, .0200, .0145)
    u = z / per + .2 * NA(P0 * V3(0, 0, 1), 20)
    j = np.floor(u)
    a, b = rnd(j, 11), rnd(j, 12)
    side = P0[:, 0] - mend(z)
    v = u - j - .5 - (a - .5) * .5 + side * (18 + 30 * (b - .5))
    ln = .0125 + .0085 * b
    big = smooth(.115, .060, np.abs(v) * per / .0200) * smooth(ln, ln * .86, md) * (a > .06)
    c = c * (1 - .50 * np.exp(-(md / .011) ** 2))[:, None]
    mo = np.clip(.0022 + .0030 * NB.fbm(P0, 19, 2), .0008, .005)
    c = mix(c, hx('#0d0a08'), smooth(mo * 1.5, mo * .8, md) * .94)
    c = mix(c, np.where((z > 1.40)[:, None], hx('#8f7c45'), hx('#191613')) * (1 + .3 * np.sin(side * 4600 + z * 900))[:, None], big * .94)
    # seven, and the place for one more
    tal = np.zeros(n, F)
    sx, sz = P0[:, 0] + .128, z - 1.700 + .10 * (P0[:, 0] + .09)
    i = np.round(sx / .0150)
    fr = (P0[:, 1] < 0) & ~hd & (f['arm'] < .5)
    col7 = np.array([hx(k) for k in ('#a59c86', '#171513', '#6b352c', '#8f7c45', '#171513', '#4c5640', '#a59c86')], F)
    ok = fr & (i >= 0) & (i <= 6)
    a = rnd(i, 21) - .5
    tal = smooth(.0021, .0012, np.abs(sx - i * .0150 - a * .18 * sz - a * .003)) * smooth(.0180, .0165, np.abs(sz - a * .006)) * ok
    c = c * (1 - .35 * ok * np.exp(-((sx - i * .0150) / .0045) ** 2) * smooth(.024, .014, np.abs(sz)))[:, None]
    c = mix(c, col7[np.clip(i, 0, 6).astype(int)] * (1 + .25 * np.sin(sz * 5200))[:, None], tal * .95)
    chalk = fr * np.maximum(smooth(.0030, .0016, np.hypot(sx - .1080, sz - .0165)), smooth(.0030, .0016, np.hypot(sx - .1085, sz + .0165))) + fr * .35 * smooth(.0016, .0008, np.abs(sx - .1083)) * smooth(.016, .014, np.abs(sz)) * (fine > -.1)
    c = mix(c, hx('#c9c6bd'), np.clip(chalk, 0, 1) * .8)
    # the zip in his back
    tape = z_ * smooth(.0115, .0100, D)
    c = mix(c, hx('#1f1a14'), tape)
    tooth = z_ * smooth(.0040, .0030, D) * (np.sin(S * 2 * np.pi / .0036) > -.1) * (NA(P0 * V3(0, 0, 1), 22) > -.45)
    c = mix(c, hx('#5d564a'), tooth * .9)
    # ---- inside: backing cloth and old foam dust; the collar is brown to the lining
    inn = inside > .5
    bk = mix(hx('#332c21'), hx('#453d30'), np.clip(.5 + mid + .3 * wv, 0, 1)) * (.50 + .45 * ao)[:, None]
    bk = mix(bk, hx('#22140f'), (smooth(1.66, 1.74, P0[:, 2]) * ~hd * .85))
    c = np.where(inn[:, None], bk, c)
    # ---- the open seam: frayed edge, shade, and the shoulder in it
    g = f['gap'] + .0022 * NA(P0, 220) + .0016 * NB(P0, 420)
    t = (P0[:, 2] - GAP[0]) / GAP[1]
    la, lh, lr = lacquered(P0, t, g)
    shade = smooth(.0015, .0130, g) * (.55 + .45 * smooth(.9, .2, t))                                             # the cloth stands off: the upper edge throws a shadow
    la = la * (.10 + .90 * shade)[:, None]
    gin = smooth(-.0004, .0006, g)
    fray = smooth(-.011, -.001, g) * (1 - gin)
    c = mix(c, hx('#6f695d') * (.75 + .5 * np.clip(.5 + .5 * np.sin(P0[:, 0] * 2600 + 6 * NA(P0, 90)), 0, 1))[:, None], fray * .75)
    c = mix(c, la, gin)
    c = mix(c, hx('#0d0a08'), gin * smooth(.0030, .0008, g) * .9)
    # three threads still hold, one has let go
    hold = np.zeros(n, F)
    for zt, sl in ((1.612, .5), (1.640, -.3), (1.741, .4)):
        hold = np.maximum(hold, smooth(.0019, .0011, np.abs(P0[:, 2] - zt - sl * (P0[:, 0] + .22))) * (g > -.012) * (f['gap'] > -.5))
    c = mix(c, hx('#8e8571') * (1 + .3 * np.sin(P0[:, 0] * 5200))[:, None], hold * .95)
    # ---- height
    h = np.zeros(n, F)
    h += st * .00050 * pile
    h += (lock * .0026 - gap_ * .0008) * (.35 + .65 * m) * pile
    h += (f['tuft'] * .0085 - f['crease'] * .0030) * (.45 + .65 * m) * pile * np.where(hd, .75, 1)
    h -= .0016 * wr
    h += wv * .00016 * np.clip(bald + inn, 0, 1) - .0030 * bald - .0012 * f['hole']
    h += .0022 * NB.fbm(P0, 24, 3) * (.4 + .6 * pile)
    h += .0022 * bite - .0034 * smooth(opn * 2.2, opn * .5, D) * (f['seam_k'] > 0) + .0014 * dash
    h += .0050 * np.exp(-((md - .009) / .007) ** 2) * np.clip(.6 + .5 * np.sin(u * 2 * np.pi), 0, 1.1) - .0050 * smooth(mo * 2.5, mo * .5, md) + .0018 * big
    h += .0016 * tal - .0009 * holes - .0008 * ghost
    h += .0012 * pat - .0020 * np.exp(-(f['patch_d'] / .0022) ** 2) - .0014 * np.exp(-(be / .002) ** 2)
    h += .0016 * f['brown'] * (lock - .4) + .0008 * f['tide']
    h += np.where(z_, tooth * .0012 - tape * .0010, 0)
    h = h * (1 - gin) + (lh - .0060 * smooth(0, .003, g)) * gin + .0016 * hold
    # ---- roughness: grease and lacquer answer the light, mould, dust and silt swallow it
    ro = .93 - .06 * st
    ro = mix1(ro, .80, bald * (.4 + .6 * np.clip(f['thin'], 0, 1)))
    ro = mix1(ro, .56, np.clip(f['print'] * .9, 0, 1))
    ro = mix1(ro, .52, f['grease'] * .9)
    ro = mix1(ro, .46, f['mouth'] * .9)
    ro = mix1(ro, .50, np.maximum(f['brown'] * .9, f['weep']))
    ro = mix1(ro, .97, np.maximum(f['dust'] * .9, f['mould'] * .8))
    ro = mix1(ro, .62, np.maximum(dash, big) * .8)
    ro = np.where(tooth > .5, .50, ro)
    ro = mix1(ro, lr, gin)
    dirt = np.clip(.08 + .26 * f['hem'] + .15 * m + .22 * f['crease'] * pile, 0, 1) * (1 - gin) * (1 - .6 * np.maximum(dash, big))
    return np.clip(c, 0, 1).astype(F), h.astype(F), np.clip(ro, .2, 1).astype(F), dirt.astype(F), ((tooth > .5) * .7).astype(F)


def mix1(a, b, t):
    return a + (b - a) * t
