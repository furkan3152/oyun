"""Surface painting for Peeky. Everything is painted from positions (pattern space for sewing, hanging space for water and
dust), so nothing repeats and nothing breaks at a uv border. Restraint: few, specific marks; low saturation."""
from peeky_rig import *
import peeky_head as H

NA, NB, NC = Noise(3), Noise(41), Noise(97)
FC = H.FC.astype(F)
hx = hexc
GREY = .12


def seg2(p, a, b):
    ab = np.asarray(b, F) - np.asarray(a, F)
    q = p - np.asarray(a, F)
    t = np.clip(q @ ab / (ab @ ab), 0, 1)
    return t, np.linalg.norm(q - t[:, None] * ab, axis=1)


# ------------------------------------------------------------------ where the suit was sewn (pattern space)
LEGX = lambda z: np.interp(z, [.02, .25, .45, .68, .84, 1.0, 1.16], [.162, .156, .147, .138, .134, .128, .118]).astype(F)
LEGY = lambda z: np.interp(z, [.02, .25, .45, .68, .84, 1.0, 1.16, 1.3, 1.6, 1.8], [-.012, -.004, -.026, -.046, -.034, -.014, .0, -.002, .012, .0]).astype(F)
WAIST = 1.265
ARMX = unit(ELB2 - SHO).astype(F)
CROTCH = 1.075


def arm_mask(P0):
    """1 on the sleeves: closer to the sleeve tube than to the trunk"""
    ax, z = np.abs(P0[:, 0]), P0[:, 2]
    tt, off, d = arm_axis(P0)
    r = np.interp(tt, [0, .17, .45, .66, .87, 1.0, 1.1], [.105, .088, .074, .073, .074, .072, .052])
    hw = np.interp(z, [.7, 1.05, 1.18, 1.30, 1.44, 1.58, 1.71, 1.80, 1.86], [.226, .226, .218, .212, .196, .194, .208, .196, .150])
    return (smooth(-.008, .016, (ax - hw) - (d - r)) * (z > .55) * (z < 1.86)).astype(F)


def arm_axis(P0):
    """length along the sleeve, distance vector from its axis"""
    q = P0 * np.array([1, 1, 1], F)
    q[:, 0] = np.abs(q[:, 0])
    C = [SHO, ELB, ELB2, WRI]
    best, tt, off = np.full(len(q), 9, F), np.zeros(len(q), F), np.zeros_like(q)
    ln = 0
    for a, b in zip(C, C[1:]):
        t, d = seg2(q, a, b)
        m = d < best
        l = np.linalg.norm(b - a)
        best = np.where(m, d, best)
        tt = np.where(m, ln + t * l, tt)
        off = np.where(m[:, None], q - np.asarray(a, F) - t[:, None] * (b - a).astype(F), off)
        ln += l
    return tt, off, best


def seams(P0, N0, head, ph, th, r):
    """nearest seam: distance (m), arc parameter (m), which"""
    x, y, z = P0.T
    ax = np.abs(x)
    arm = arm_mask(P0)
    D = np.full(len(P0), 1.0, F)
    S = np.zeros(len(P0), F)
    K = np.zeros(len(P0), np.int8)

    def put(d, s, k, m):
        nonlocal D, S, K
        w = m & (d < D)
        D = np.where(w, d, D)
        S = np.where(w, s, S)
        K = np.where(w, k, K)
    b = ~head
    wob = NA(P0, 9.0) * .0025
    grad = np.sqrt(np.clip(1 - N0[:, 1] ** 2, .05, 1))
    put(np.abs(y - LEGY(z) + wob) / grad, z, 1, b & (arm < .5) & (ax > .02) & ~((z > CROTCH + .02) & (ax < .12)))           # side seams and inseam
    gx = np.sqrt(np.clip(1 - N0[:, 0] ** 2, .05, 1))
    put(np.abs(x + wob * .6) / gx, z, 2, b & (y > .02) & (z > CROTCH - .02))                                                 # centre back: the zip
    put(np.abs(x + wob * .6) / gx, z, 3, b & (y < .02) & (z > CROTCH - .02) & (z < WAIST))                                   # front of the trousers
    put(np.abs(z - WAIST + wob + .006 * np.sin(x * 14)), np.arctan2(x, -y) * .2, 4, b & (arm < .5))                          # waist
    tt, off, d = arm_axis(P0)
    an = np.arctan2(off[:, 1], -off[:, 0])                                                                                   # 0 = towards the body
    put(np.abs(an - .35) * np.maximum(d, .03) + (np.abs(an) > 2) * 1, tt, 5, b & (arm > .5))                                 # under the sleeve
    put(np.abs(ax - .200 - .035 * np.cos((z - 1.70) * 14) + wob), z + y, 6, b & (z > 1.52) & (z < 1.86))                      # armhole
    put(np.abs(tt - .47 + wob), an * .07, 7, b & (arm > .6))                                                                 # the sleeve was lengthened once
    lat = np.cos(np.radians(th)) * r
    for s in H.SEAMS:
        dd = np.abs((ph - s + 180) % 360 - 180) * np.radians(1) * lat
        put(dd.astype(F), (np.radians(th) * r).astype(F), 8, head & (np.abs(th) < 82))
    return D, S, K


def patch_uv(P0, c, w, h, rotd):
    """flat patches on the front or back: signed inside distance and local coordinates"""
    a = math.radians(rotd)
    dx, dz = P0[:, 0] - c[0], P0[:, 2] - c[1]
    u = dx * math.cos(a) + dz * math.sin(a)
    v = -dx * math.sin(a) + dz * math.cos(a)
    d = np.minimum(w / 2 - np.abs(u), h / 2 - np.abs(v))
    return d, u, v


PATCHES = [((.128, .845), .105, .130, 7, -1, '#a3843f'), ((-.085, 1.60), .125, .105, -11, 1, '#9c8250'), ((-.150, .520), .080, .110, 4, -1, '#8d7a4c')]
RIP = [(-.165, 1.655), (-.158, 1.60), (-.171, 1.545), (-.163, 1.47)]


def belly(P0):
    """the cream front panel: signed distance inside its egg-shaped edge"""
    q = np.sqrt((P0[:, 0] / .132) ** 2 + ((P0[:, 2] - 1.475) / np.where(P0[:, 2] > 1.475, .185, .165)) ** 2)
    return (1 - q) * .14


def fields(P, N, P0, N0, head, clean, inside):
    """everything that decides colour, height, fur length and dirt; works on texels and on vertices"""
    n = len(P)
    P, N, P0, N0 = (np.asarray(a, F) for a in (P, N, P0, N0))
    head = head > .5
    ph, th, r = (a.astype(F) for a in H.polar(P0))
    x, y, z = P0.T
    arm = np.where(head, 0, arm_mask(P0))
    tt, off, ad = arm_axis(P0)
    f = {}
    big_ = NA.fbm(P0, 4.5, 4)
    mid = NB.fbm(P0, 17, 3)
    D, S, K = seams(P0, N0, head, ph, th, r)
    bl = np.where(head | (y > -.02) | (arm > .5), -1, belly(P0) + mid * .004)
    f['belly'] = smooth(-.0006, .0008, bl)
    f['belly_edge'] = np.abs(bl)
    f['patch'] = np.zeros(n, F)
    f['patch_i'] = np.zeros(n, np.int8)
    f['patch_d'] = np.full(n, 1.0, F)
    for i, (c, w, h, a, sgn, _) in enumerate(PATCHES):
        d, u, v = patch_uv(P0, c, w, h, a)
        m = (~head) & (arm < .5) & (y * sgn > 0)
        d = np.where(m, d + mid * .003, -1)
        k = smooth(-.0004, .0008, d)
        f['patch'] = np.maximum(f['patch'], k)
        f['patch_i'] = np.where(d > -.01, i, f['patch_i'])
        f['patch_d'] = np.minimum(f['patch_d'], np.where(d > -.03, np.abs(d), 1))
    if clean:
        f['patch'] *= 0
        f['patch_d'] = f['patch_d'] * 0 + 1
    # ---- wear
    knee = np.exp(-((z - .69) / .070) ** 2 - ((np.abs(x) - .135) / .050) ** 2) * (y < -.05) * ~head
    seat = np.exp(-((z - 1.13) / .06) ** 2 - ((np.abs(x) - .09) / .05) ** 2) * (y > .08) * ~head
    l1 = np.linalg.norm(ELB - SHO)
    l2 = l1 + np.linalg.norm(ELB2 - ELB)
    back = smooth(-.01, .04, off[:, 1])
    elb = (np.exp(-((tt - l1) / .055) ** 2) + .9 * np.exp(-((tt - l2) / .05) ** 2)) * back * (arm > .5)
    q = P0 - (FC + np.array([-.150, -.070, .120], F))
    temple = np.exp(-(q ** 2).sum(1) / .052 ** 2) * head
    bald = np.clip(1.25 * np.maximum.reduce([knee, seat * .8, elb, temple]) + mid * .55 + big_ * .25 - .42, 0, 1) * 1.6
    f['bald'] = np.clip(bald, 0, 1) * (0 if clean else 1)
    chest = np.exp(-((z - 1.53) / .15) ** 2 - (x / .15) ** 2) * (y < 0)
    hug = np.exp(-((z - 1.02) / .17) ** 2) * (y < .02)
    cheek = np.exp(-((ph - 58) / 20) ** 2 - ((th + 12) / 13) ** 2) + .8 * np.exp(-((ph + 60) / 20) ** 2 - ((th + 10) / 13) ** 2)
    cuff = smooth(l2 + .07, l2 + .20, tt) * (arm > .5)
    mat = np.where(head, .22 + .75 * cheek, .30 + .75 * chest + .60 * hug + .5 * cuff + .30 * (arm > .5)) + .55 * big_ + .25 * mid
    f['mat'] = np.clip(mat, 0, 1) * (.06 if clean else 1)
    # ---- water, in hanging space
    zz = P[:, 2] + .035 * NB.fbm(P * np.array([1, 1, .5], F), 9, 3) + .02 * NC(P, 30)
    hem = .27 + .06 * NA(P0 * np.array([1, 1, 0], F), 7)
    wick = smooth(hem + .012, hem - .02, zz) * ~head
    tide = np.exp(-((zz - hem) / .0075) ** 2) * ~head
    # a leak from the ceiling: right shoulder, down the back and the side of the chest; one ring over the left brow
    g = P[:, 0] + .15 + .06 * NB.fbm(P, 6, 4) + .02 * NC.fbm(P, 22, 2)
    low = 1.30 + .10 * NA(P * np.array([1, 1, 0], F), 11)
    leak = smooth(.02, -.01, g) * smooth(low - .02, low + .02, P[:, 2]) * ~head * (arm < .75)
    e = np.minimum(np.abs(g - .005), np.where(g < .02, np.abs(P[:, 2] - low), 9))
    tide2 = np.exp(-(e / .006) ** 2) * (P[:, 2] > low - .03) * (g < .04) * ~head
    q = P0 - (FC + np.array([.085, -.150, .165], F))
    rr = np.linalg.norm(q, axis=1) + .020 * NB.fbm(P0, 14, 3)
    ring = np.exp(-((rr - .062) / .0045) ** 2) * head + .7 * np.exp(-((rr - .046) / .005) ** 2) * head
    rin = smooth(.064, .056, rr) * head
    k = 0 if clean else 1
    f['wet'] = np.clip(wick + .6 * leak + .45 * rin, 0, 1) * k
    f['tide'] = np.clip(tide + tide2 + ring, 0, 1) * k * np.clip(.65 + .8 * NC.fbm(P, 12, 2), .15, 1)
    f['hem'] = smooth(.34, .05, P[:, 2] + .05 * big_) * ~head * k
    f['dust'] = np.clip(smooth(.35, .92, N[:, 2]) * (.75 + .5 * NB.fbm(P, 13, 3)), 0, 1) * k
    f['sun'] = smooth(.15, .85, N0[:, 0] * .8 + .3 * N0[:, 2]) * k
    f['seam_d'], f['seam_s'], f['seam_k'] = D, S, K
    f['big'], f['mid'] = big_, mid
    # ---- around openings of the head
    eye = np.zeros(n, F)
    for i in (0, 1):
        q = P0 - H.eye_center(i).astype(F)
        rho = np.sqrt(q[:, 0] ** 2 + q[:, 2] ** 2) + 9 * (q[:, 1] > .06)
        eye = np.maximum(eye, np.exp(-(np.maximum(rho - .036, 0) / .0135) ** 2))
    f['eye'] = eye * head
    ds = (th - H.smile_theta(ph).astype(F)) * np.radians(1) * r
    lim = np.where(ph > 0, H.ENDL + 6, H.ENDR - 6) if not clean else np.where(ph > 0, 22, -22)
    on = smooth(1.12, .94, np.abs(ph / lim))
    f['smile'] = np.exp(-(ds / .010) ** 2) * on * head
    f['smile_d'] = np.where(head & (on > .1), np.abs(ds), 1)
    f['drool'] = np.exp(-((ph - 8) / 7) ** 2) * smooth(.0, -.03, ds) * smooth(-.13, -.05, ds) * head * k
    # ---- fur length, 1 = 42 mm
    R = np.where(head, .29, .345) + .05 * big_
    R = np.where(f['belly'] > .5, R * .86, R)
    R *= 1 - .42 * f['mat'] - .20 * f['wet']
    R *= 1 - .97 * f['bald']
    R *= 1 - .80 * f['eye']
    R *= 1 - .75 * np.exp(-(f['smile_d'] / .012) ** 2)
    R *= 1 - .45 * np.exp(-(D / .006) ** 2)
    R *= 1 - .5 * np.exp(-(f['patch_d'] / .006) ** 2)
    if not clean:
        R *= 1 - .35 * f['hem']
    f['R'] = np.clip(R, 0, 1) * (1 - inside)
    f['ph'], f['th'], f['r'] = ph, th, r
    f['arm'] = arm
    return f


def paint_fur(P, N, P0, N0, head, inside, ao, clean):
    """-> colour (sRGB), height (m), roughness, dirt"""
    P, N, P0, N0 = (np.asarray(a, F) for a in (P, N, P0, N0))
    f = fields(P, N, P0, N0, head, clean, inside)
    n = len(P)
    hd = head > .5
    q = np.where(hd[:, None], np.stack([np.radians(f['ph']) * f['r'] * np.cos(np.radians(f['th'])), f['r'] * 0 + 3, np.radians(f['th']) * f['r']], 1), P0).astype(F)
    # strands lie down along the cloth
    q2 = q + np.stack([NA(P0, 38), NA(P0, 38, 9.1), 0 * f['r']], 1).astype(F) * .004
    s1 = NA(q2 * np.array([430, 430, 62], F))
    s2 = NB(q2 * np.array([800, 800, 120], F))
    st = .62 * s1 + .38 * s2
    qw = q2 + np.stack([NA(P0, 85, 3.3), NA(P0, 85, 17.1), NA(P0, 60, 29.4)], 1).astype(F) * .0065
    d1, d2, ci = worley(qw * np.array([1, 1, .24], F), 1 / .0115)
    lock = np.clip(1 - d1 * 1.05, 0, 1)
    gap = smooth(.0, .55, d2 - d1)
    m = f['mat']
    bald, bel, pat = f['bald'], f['belly'], f['patch']
    # ---- base colour
    if clean:
        c = mix(hx('#cda257'), hx('#dab469'), .5 + .6 * f['big'])
        c = mix(c, hx('#e2d4b6'), bel)
    else:
        c = mix(hx('#a68a52'), hx('#c0a566'), np.clip(.5 + .75 * f['big'] + .25 * f['mid'], 0, 1))
        c = mix(c, hx('#b19a70'), f['sun'] * .55)
        c = mix(c, mix(hx('#d2c8ac'), hx('#b9ab86'), np.clip(.40 + .9 * f['big'] + .4 * m, 0, 1)), bel)
        for i, p in enumerate(PATCHES):
            c = mix(c, hx(p[5]), pat * (f['patch_i'] == i) * .92)
        c = mix(c, c * hx('#ccb493') * 1.02, np.clip(m * .42, 0, 1) * (1 - .45 * bel))                                   # grease of thirty years of hugs
        c = mix(c, hx('#705b3b'), np.clip(m - .85, 0, 1) * .8 * (1 - .5 * bel))
    # strands
    v = 1 + st * .20
    v *= 1 + (lock - .45) * .17 * m                              # quiet on purpose: strong clumps read as bark from five metres away
    v *= 1 - .09 * (1 - gap) * m * np.clip(.6 + 1.4 * f['mid'], .1, 1.3)
    v *= 1 + (ci - .5) * .09 * m
    c = c * v[:, None]
    # ---- worn to the knit
    wv = np.sin(q[:, 0] * 2900 + 3 * NA(P0, 60)) * np.sin(q[:, 2] * 2900 + q[:, 1] * 2100)
    knit = mix(hx('#7d705a'), hx('#8f8168'), .5 + .5 * wv + .4 * f['mid'])
    c = mix(c, knit, bald)
    # ---- eyes and mouth: handled, breathed on, never cleaned
    if clean:
        c = c * (1 - .20 * f['eye'] ** 1.5)[:, None]
        c = c * (1 - .20 * f['smile'])[:, None]
    else:
        ey = f['eye'] ** 1.2
        c = mix(c, hx('#2e251b'), np.clip(ey * (.95 + .5 * f['mid']), 0, .93))
        sm = np.exp(-(f['smile_d'] / .016) ** 2)
        c = mix(c, hx('#4a3a27'), np.clip(sm * (.55 + .7 * f['mid'] + .3 * f['big']), 0, .8))
        c = mix(c, hx('#5a4730'), np.clip(f['drool'] * (.55 + .9 * NB(P0 * np.array([1, 1, .15], F), 120)), 0, .55))
        # ---- water
        c = c * (1 - .16 * f['wet'])[:, None]
        c = mix(c, hx('#5c4529'), f['tide'] * .62)
        c = mix(c, hx('#54462f'), f['hem'] * (.62 + .5 * f['mid']))
        mud = smooth(.10, .50, NB.fbm(P, 24, 3) + f['hem'] * .55 - .28) * f['hem']
        c = mix(c, hx('#41352a'), mud * .8)
        # ---- dust lies on what faces up, soot gathers where cloth touches cloth
        c = mix(c, hx('#a39c8c'), f['dust'] * .42)
        c = mix(c, hx('#4c3d2a'), np.clip((.52 - ao) * 1.1, 0, .42))
        # specks of ceiling paint on his left shoulder
        w1, w2, wi = worley(P0, 1 / .021, 9)
        spk = (w1 < .10 + .10 * (wi - .5)) & (wi > .55) & (P0[:, 2] > 1.52) & (P0[:, 0] > .02) & (N[:, 2] > .15) & ~hd
        c = np.where(spk[:, None], hx('#cfc9ba') * (.85 + .2 * wi)[:, None], c)
    # ---- sewing
    D, S, K = f['seam_d'], f['seam_s'], f['seam_k']
    h = np.zeros(n, F)
    puck = np.sin(S * 2 * np.pi / .0105 + 3 * NA(P0, 25)) * np.exp(-(D / .013) ** 2)
    edge = f['patch_d']
    k_ = .6 if clean else 1.0
    c = c * (1 - .52 * k_ * np.exp(-(D / .0022) ** 2))[:, None]
    c = c * (1 - .10 * k_ * puck)[:, None]
    # hand stitches across the seam, no two alike
    per = .0085 if clean else .0125
    cell = np.floor(S / per)
    rnd = np.modf(np.abs(np.sin(cell * 12.9898 + K * 78.233)) * 43758.5453)[0].astype(F)
    u = S / per - cell - .5 - (0 if clean else (rnd - .5) * .35) + (0 if clean else 1) * (rnd - .5) * D / per * 1.2
    ln = .0030 if clean else .0034 + .0040 * rnd
    dash = smooth(.13, .07, np.abs(u) * (1 if clean else .75)) * smooth(ln, ln * .75, D) * (rnd > (.0 if clean else .13)) * (K != 2)
    thr = hx('#8a6a35') if clean else hx('#54432c')
    c = mix(c, thr * (1 + .25 * np.sin((S + D) * 5200))[:, None], dash * .85)
    be = f['belly_edge']
    c = c * (1 - .40 * k_ * np.exp(-(be / .0018) ** 2))[:, None]
    # the zip in his back
    z_ = (K == 2) & (D < .016)
    tape = z_ * smooth(.0115, .0100, D)
    c = mix(c, hx('#33291f') if not clean else hx('#6b5128'), tape)
    tooth = z_ * smooth(.0040, .0030, D) * (np.sin(S * 2 * np.pi / .0036) > -.1)
    c = mix(c, hx('#7a7263') if not clean else hx('#b8ae98'), tooth * .9)
    # ---- inside: backing cloth and old foam dust
    inn = inside > .5
    bk = mix(hx('#4a4030'), hx('#5d513d'), .5 + f['mid'] + .3 * wv) * (.55 + .45 * ao)[:, None]
    c = np.where(inn[:, None], bk if not clean else mix(bk, hx('#a08a62'), .5), c)
    # ---- height
    h += st * .00055 * (1 - bald)
    h += (lock * .0030 - (1 - gap) * .0007) * m * (1 - bald)
    h += wv * .00012 * np.clip(bald + inn, 0, 1)
    h += .0016 * puck * k_ - .0030 * np.exp(-(D / .0028) ** 2) + .0010 * dash
    h += .0012 * pat - .0020 * np.exp(-(edge / .0022) ** 2) - .0014 * np.exp(-(be / .002) ** 2)
    h += np.where(z_, tooth * .0012 - tape * .0010, 0)
    h += .0012 * NB.fbm(P0, 55, 2) * (1 - bald) - .0022 * bald
    rough = .92 - .16 * m * (0 if clean else 1) - .14 * f['wet'] + .04 * f['dust'] - .05 * st
    rough = np.where(tooth > .5, .45, rough)
    dirt = np.clip(.75 * f['hem'] + .45 * m + .5 * f['tide'] + .35 * f['eye'], 0, 1)
    c = np.clip(c, 0, 1)
    c = c + (c.mean(1, keepdims=True) - c) * GREY                                         # thirty years of dust in the pile
    return c, h, np.clip(rough, .3, 1), dirt.astype(F), (tooth > .5) * .7


# ================================================================= everything that is not fur
THREAD = {'brown': ('#4d3922', '#4d3922'), 'black': ('#26221f', '#26221f'), 'red': ('#7c4238', '#8f3a30'), 'white': ('#a89f8a', '#ddd6c6'), 'green': ('#5a6348', '#5f7048'), 'lace': ('#6a5a40', '#c0ab7c')}
BADGE = None


def badge_mask():
    global BADGE
    if BADGE is None:
        BADGE = text_mask(['PEEKY'], 1024, 560, 'DejaVuSans-Bold.ttf', pad=.17)
    return BADGE


def joint_planes():
    M, w, s = hand_map()
    k = A_(1, .97, .94)
    out = []
    for i in range(5):
        J = [((DATA['hand_J'][i][j].astype(float) - w) @ M * s) * k for j in range(4)]
        for j in ((1, 2) if i else (1, 2)):
            out.append((J[j].astype(F), unit(J[j + 1] - J[j - 1]).astype(F), .0135 if i else .017))
        out.append((J[3].astype(F), None, 0))
    return out


def lacquer(L, base, clean, seed=0.0):
    """old display lacquer: yellowed, crazed, dust in the pits. returns colour, height, rough"""
    a = NA.fbm(L + seed, 26, 3)
    b = NB.fbm(L + seed, 95, 3)
    c = mix(base * .93, base * 1.05, .5 + a)
    if clean:
        return c, b * .00006, .26 + .05 * a
    c = mix(c, hx('#a88a58'), np.clip(.22 + .55 * a, 0, .5))                                    # yellowing in clouds
    cr = NC.ridged(L * np.array([1, 1, .8], F) + seed, 130, 2)
    w = smooth(.0, .35, a + .18)
    line = smooth(.030, .008, cr) * w
    c = mix(c, hx('#4b3a26'), line * .55)
    c = mix(c, hx('#6e5a40'), np.clip(b * .9 - .12, 0, .5))
    return c, b * .00010 - line * .00018, .34 + .22 * np.clip(b + .3, 0, 1) + .25 * line


def paint_parts(names, pid, P, N, L, U, ao, clean):
    n = len(P)
    P, N, L, U = (np.asarray(a, F) for a in (P, N, L, U))
    C = np.full((n, 3), .5, F)
    Hh = np.zeros(n, F)
    Me = np.zeros(n, F)
    Ro = np.full(n, .6, F)
    Di = np.zeros(n, F)
    mats = np.array([names[i] for i in range(len(names))])
    of = mats[pid]
    for mt in np.unique(of):
        i = np.nonzero(of == mt)[0]
        p, nn, l, u, a = P[i], N[i], L[i], U[i], ao[i]
        k = len(i)
        n1 = NA.fbm(l, 40, 3)
        n2 = NB.fbm(l, 160, 3)
        h = np.zeros(k, F)
        me = np.zeros(k, F)
        ro = np.full(k, .6, F)
        di = np.zeros(k, F)
        up = smooth(.3, .95, nn[:, 2]) * (0 if clean else 1)
        if mt.startswith('thread_'):
            c0 = hx(THREAD[mt[7:]][1 if clean else 0])
            tw = np.sin(u[:, 0] * 2 + u[:, 1] * 2600)
            c = c0 * (1 + .30 * tw + .5 * n2)[:, None]
            if not clean:
                c = mix(c, hx('#5a4a34'), np.clip(.30 + n1, 0, .6))
            h = tw * .0002
            ro[:] = .85
        elif mt == 'barrel':
            c = np.tile(hx('#1a1918'), (k, 1))
            rr = u[:, 1]
            kn = np.sin(u[:, 0] * 72) * (rr > .0262)
            c = c * (1 + .35 * kn)[:, None]
            w = smooth(.02, .30, n2 + (rr > .0268) * .22 - .02) * (0 if clean else 1)
            c = mix(c, hx('#6f675b'), w * .75)                                                   # black paint worn to the metal at the rim
            me = w * .8
            # engraved ring text is only ticks: too old to read
            t = (np.abs(rr - .0243) < .0010) & (np.sin(u[:, 0] * 46) > .15) & (np.sin(u[:, 0] * 3.0) > -.2)
            c = np.where(t[:, None], hx('#8d8674'), c)
            c = mix(c, hx('#8a806c'), np.clip(up * .5 + .35 * n1, 0, .5) * (0 if clean else 1))
            h = kn * .0004
            ro = .46 + .2 * n1
        elif mt == 'lens_inner':
            r = u[:, 1]
            c = mix(hx('#0a0b10'), hx('#241c33'), np.exp(-((r - .010) / .003) ** 2))
            c = mix(c, hx('#15302c'), np.exp(-((r - .0055) / .002) ** 2) * .8)
            ro[:] = .12
        elif mt == 'blade':
            c = mix(hx('#23211f'), hx('#3a3631'), .5 + .5 * np.sin(u[:, 2] * 2.4) + .5 * n2)
            me[:] = .75
            ro = .38 + .25 * n2
        elif mt == 'glass':
            c = np.tile(hx('#14161a'), (k, 1))
            ro[:] = .05
        elif mt == 'emi_rec':
            c = np.tile(hx('#3a0a08'), (k, 1))
            ro[:] = .3
        elif mt == 'metal':
            c = mix(hx('#857c69'), hx('#5b4a36'), np.clip(.4 + 1.2 * n1, 0, 1))
            me[:] = .8
            ro = .48 + .3 * n1
        elif mt == 'tooth':
            t = l[:, 2]
            c = mix(hx('#b9a883'), hx('#8f7649'), smooth(.45, 1.0, t))
            c = mix(c, hx('#c4b796'), smooth(.25, .0, t) * .6)
            c = c * (1 + (u[:, 0] - .5) * .16)[:, None]
            c = mix(c, hx('#4d3a22'), np.clip(smooth(.80, 1.0, t) * .55 + .6 * n2 - .1, 0, .7))
            ro = .30 + .25 * n2
        elif mt == 'gum':
            c = mix(hx('#5a322c'), hx('#3c2320'), np.clip(.5 + n1 * 1.4, 0, 1))
            ro[:] = .42
        elif mt == 'throat':
            c = np.tile(hx('#0d0b0a'), (k, 1)) * (1 + n1)[:, None]
            ro[:] = .95
        elif mt == 'foam':
            w1, w2, wi = worley(p, 1 / .0045)
            c = mix(hx('#a08347'), hx('#6d5428'), np.clip(.5 + 1.3 * n1 + (w1 - .5) * .5, 0, 1))
            c = mix(c, hx('#2d2416'), smooth(.25, .05, w1) * .7)
            h = w1 * .0012
            ro[:] = .97
        elif mt == 'jersey':
            wv = np.sin(u[:, 0] * 150) * np.sin(p[:, 2] * 2600)
            c = np.tile(hx('#1a1715'), (k, 1)) * (1 + .3 * wv + .8 * n1)[:, None]
            c = mix(c, hx('#4c463c'), np.clip(up * .5 + n2 * .4, 0, .4))
            h = wv * .0002
            ro[:] = .95
        elif mt == 'porcelain':
            c, h, ro = lacquer(l * u[:, 1:2] + 3 * (u[:, 1:2] > 0), hx('#c4b08a') if not clean else hx('#d8c39c'), clean)
            sm = np.full(k, 9, F)
            tip = np.full(k, 9, F)
            for J, d, rad in joint_planes():
                q = l - J
                ds = np.linalg.norm(q, axis=1)
                if d is None:
                    tip = np.minimum(tip, ds)
                else:
                    sm = np.minimum(sm, np.where(ds < rad, np.abs(q @ d), 9))
            wr = np.abs(l[:, 0] + .0205)
            sm = np.minimum(sm, np.where(np.abs(l[:, 0]) < .05, wr, 9))
            line = smooth(.0011, .0004, sm)
            c = mix(c, hx('#2f251a'), line * (.85 if not clean else .5))
            h = h - line * .0006
            if not clean:
                c = mix(c, hx('#6d5638'), np.exp(-(sm / .0045) ** 2) * np.clip(.40 + n2, 0, .7))
                c = mix(c, hx('#5b482f'), np.clip((.70 - a) * 1.2, 0, .55))
                # chips: finger tips, knuckles, the edge of the wrist
                e = np.exp(-(tip / .012) ** 2) * 1.0 + np.exp(-(wr / .006) ** 2) * .55 + .35 * np.exp(-(sm / .004) ** 2)
                v = e * .80 + NB.fbm(l + 5 * u[:, 1:2], 210, 3) * .95 + NA.fbm(l + 2 * u[:, 1:2], 70, 2) * .5
                chip = smooth(.60, .64, v)
                rim = smooth(.54, .60, v) * (1 - chip)
                c = mix(c, hx('#8b8372') * (1 + .25 * n2)[:, None], chip)
                c = mix(c, hx('#4a3a28'), rim * .8)
                deep = smooth(.86, .90, v)
                c = mix(c, hx('#5a5044'), deep)
                h = h - chip * .0007
                ro = np.where(chip > .5, .9, ro)
                di = chip
        elif mt == 'leather':
            x, y, z = l.T
            sole = smooth(.021, .017, z)
            c = mix(hx('#2b2420'), hx('#3a2f28'), .5 + n1)
            cre = NC.ridged(l * np.array([.7, 2.2, 1], F), 55, 3)
            fl = np.exp(-((y + .135) / .035) ** 2) * smooth(.03, .06, z)
            c = c * (1 - .5 * smooth(.10, .02, cre) * (.3 + fl))[:, None]
            h = -smooth(.12, .0, cre) * .0008 * (.25 + fl)
            ro = .52 + .22 * n1
            if not clean:
                sc = np.clip(np.exp(-((y + .235) / .045) ** 2) * .9 + np.exp(-((z - .03) / .02) ** 2) * .35 + 1.5 * n2 + .6 * n1 - .30, 0, 1)
                c = mix(c, hx('#6a594a'), sc * .75)
                ro = ro + .28 * sc
                c = mix(c, hx('#7b705f'), np.clip(up * .55 + .30 * n1, 0, .55))
                salt = np.exp(-((z - .040 - .010 * NA(l, 30)) / .0022) ** 2)
                c = mix(c, hx('#8d8472'), salt * .45)
            c = mix(c, hx('#1c1815') if not clean else hx('#3b2c20'), sole)
            welt = np.exp(-((z - .021) / .0015) ** 2)
            c = c * (1 - .5 * welt)[:, None]
            h = h - welt * .0012
        elif mt == 'sock':
            rib = np.sin(np.arctan2(l[:, 0] - l[:, 0].mean(), l[:, 1] - l[:, 1].mean()) * 60)
            c = np.tile(hx('#2f2c2a'), (k, 1)) * (1 + .22 * rib + .5 * n1)[:, None]
            h = rib * .0004
            ro[:] = .95
        elif mt == 'satin':
            s, t = u[:, 0], u[:, 1]
            c0 = hx('#6b3f39') if not clean else hx('#9a4238')
            wv = np.sin(t * 260) * .5 + np.sin(s * 900) * .5
            c = c0 * (1 + .10 * wv + .35 * n1)[:, None]
            ed = np.minimum(t, 1 - t)
            c = c * (1 - .25 * smooth(.09, .05, ed) * smooth(.02, .05, ed))[:, None]
            if not clean:
                c = mix(c, hx('#80685a'), np.clip(.35 + 1.1 * n1, 0, .7))                         # faded
                wl = NB.fbm(p, 22, 3)
                st = smooth(.05, .10, wl)
                ring = np.exp(-((wl - .06) / .018) ** 2)
                c = mix(c, hx('#49322a'), st * .35 + ring * .5)
                c = mix(c, hx('#8c8374'), up * .4)
            h = wv * .00006 + n1 * .0006
            ro = .46 + .18 * n1 + (0 if clean else .10)
        elif mt == 'badge':
            s, t = u[:, 0], u[:, 1]
            front = u[:, 2] > -.5
            tx = sample(badge_mask(), s, t) * front
            c = mix(hx('#a3957a'), hx('#8b7b5e'), np.clip(.5 + 1.3 * n1, 0, 1)) if not clean else np.tile(hx('#dcd0b4'), (k, 1))
            felt = n2
            c = c * (1 + .3 * felt)[:, None]
            em = np.sin((s * 104 + t * 58 * .6) * 7.2)                                           # satin stitch
            ink = hx('#4a2f23') if not clean else hx('#6a3a26')
            bd = np.minimum(np.minimum(s * 104, (1 - s) * 104), np.minimum(t * 58, (1 - t) * 58))
            br = smooth(2.2, 3.0, bd) * smooth(5.0, 4.2, bd) * front
            e = np.clip(tx + br, 0, 1)
            if not clean:
                e = e * np.where((s > .80) & (t < .42) & (NB(l, 300) > -.15), .15, 1)               # the last letter has lost threads
            c = mix(c, ink * (1 + .30 * em)[:, None], e * .95)
            if not clean:
                sp = smooth(.06, .16, NA.fbm(p, 34, 3) - .5 * np.abs(s - .3))
                c = mix(c, hx('#5c472d'), sp * .5)
            h = e * .0007 + em * e * .0002 + felt * .0004
            ro[:] = .88
        elif mt in ('inner', 'inner_eye'):
            c, h, ro = paint_inner(mt, l, u, p, nn, a, n1, n2)
        else:
            raise KeyError(mt)
        c = c * (.62 + .38 * np.clip(a, 0, 1))[:, None] if mt not in ('tooth', 'glass', 'emi_rec') else c
        C[i], Hh[i], Me[i], Ro[i], Di[i] = np.clip(c, 0, 1), h, me, np.clip(ro, .04, 1), di
    return C, Hh, Me, Ro, Di


# landmarks of the inner head in its own coordinates (metres from the middle of the head, nose 2 cm below)
FACE = dict(front=-.030, mouth=-.0500, nose=-.018, eye=(.030, .017), look=.0068, hair_z=.079, ear_y=.012, nape=-.036, seam_y=.001)


def paint_inner(mt, l, u, p, nn, a, n1, n2):
    """display paint: airbrushed cheeks, one colour of lip, brows in single strokes. Beautiful once."""
    k = len(l)
    if mt == 'inner_eye':
        r = np.sqrt(u[:, 1] ** 2 + (u[:, 2] + FACE['look']) ** 2)
        c = np.tile(hx('#cfc6b2'), (k, 1))
        c = mix(c, hx('#4d4a3c'), smooth(.0062, .0056, r))
        c = mix(c, hx('#6c6a55'), smooth(.0052, .0040, r) * .7)
        c = mix(c, hx('#14110f'), smooth(.0026, .0021, r))
        c = mix(c, hx('#e8e2d4'), smooth(.0010, .0006, np.sqrt((u[:, 1] - .0018) ** 2 + (u[:, 2] + FACE['look'] - .0022) ** 2)))
        return c, np.zeros(k, F), np.full(k, .18, F)
    x, y, z = l.T
    ax = np.abs(x)
    c, h, ro = lacquer(l + 9, hx('#c9a88a'), False)
    f = FACE
    front = y < f['front']
    ch = np.exp(-((ax - .036) / .016) ** 2 - ((z - (f['mouth'] + .030)) / .017) ** 2) * front
    c = mix(c, hx('#b97c66'), ch * .42)
    c = mix(c, hx('#b98a72'), np.exp(-(x / .012) ** 2 - ((z - f['nose']) / .012) ** 2) * front * .30)
    c = mix(c, hx('#a8856a'), np.exp(-(ax / .05) ** 2 - ((z - (f['mouth'] - .030)) / .018) ** 2) * front * .22)
    # lips
    zl = z - f['mouth'] + .0014 * (ax / .024) ** 2
    up = .0072 * (1 - (ax / .0255) ** 2) * (1 - .22 * np.exp(-(ax / .0045) ** 2))
    lo = .0096 * (1 - (ax / .0225) ** 2)
    lip = smooth(-.0008, .0008, np.where(zl > 0, up - zl, lo + zl)) * front * (ax < .026)
    c = mix(c, hx('#9c5a4e'), lip * .82)
    c = mix(c, hx('#4a2a24'), np.exp(-(zl / .0011) ** 2) * front * (ax < .0245) * .8)
    # brows: raised towards the middle
    ex, ez = f['eye']
    bx = (ax - .012) / .040
    bz = ez + .0215 + .0050 * np.sin(np.clip(bx, 0, 1) * 2.6) - .0055 * np.clip(bx, 0, 1) ** 2 + .0012 * (1 - np.clip(bx, 0, 1))
    bw = .0036 * np.clip(1.15 - bx, 0, 1) ** .6 * smooth(-.04, .12, bx)
    st = .65 + .35 * np.sin((x * np.sign(x) * 1500 + z * 2600))
    brow = smooth(1.0, .55, np.abs(z - bz) / np.maximum(bw, 1e-5)) * (bx > -.05) * (bx < 1.08) * front
    c = mix(c, hx('#3f2c20'), brow * st * .85)
    # lids: a thin painted line where the lashes would be, soft shade in the socket
    q = np.sqrt(((ax - ex) / .021) ** 2 + ((z - ez) / .0125) ** 2)
    c = mix(c, hx('#8d6450'), np.exp(-(np.maximum(q - .8, 0) / .55) ** 2) * front * .34)
    c = mix(c, hx('#241812'), f_lash(l) * .92)
    # moulded hair, painted in one pass
    hz = hair_mask(l)
    rid = np.sin((x * 300 + z * 80 + 5 * NA(l, 14)) * 1.6 + y * 130)
    hc = mix(hx('#35261c'), hx('#4e3828'), .5 + .5 * rid)
    c = mix(c, hc, hz)
    h = h + hz * (rid * .0010 + .0015)
    ro = np.where(hz > .5, .42, ro * .85)
    # the mould seam from ear to ear, a chip on the brow, soot
    ms = np.exp(-((y - f['seam_y'] + .002 * NA(l, 20)) / .0008) ** 2)
    c = mix(c, hx('#5b4632'), ms * .7)
    v = np.exp(-(((x + .028) / .012) ** 2 + ((z - ez - .045) / .009) ** 2)) + .45 * NB.fbm(l, 170, 3)
    chip = smooth(.72, .76, v)
    c = mix(c, hx('#a49b8a'), chip)
    c = mix(c, hx('#4a3a28'), smooth(.64, .72, v) * (1 - chip) * .8)
    h = h - chip * .0008
    c = mix(c, hx('#6b543a'), np.clip((.72 - a) * .9, 0, .5))
    c = mix(c, hx('#8f8572'), smooth(.5, .95, nn[:, 2]) * .35)
    return c, h, ro


def f_lash(l):
    """painted lash line along the edge of the lowered lid"""
    ax = np.abs(l[:, 0])
    e = (ax - .0305) / .0155
    d = np.abs(l[:, 2] - (.0163 - .0024 * e * e))
    w = .0011 * np.clip(1.25 - np.abs(e), 0, 1) ** .5 * (1 + .5 * e)
    return smooth(1.0, .5, d / np.maximum(w, 1e-5)) * (np.abs(e) < 1.12) * (l[:, 1] < -.04)


def hair_mask(l):
    x, y, z = l.T
    ax = np.abs(x)
    f = FACE
    # hairline: over the brow, back round the temple, down before the ear, round behind it
    line = f['hair_z'] + .006 * np.cos(x * 60 + .6) - .55 * np.clip(ax - .045, 0, 1)
    fr = z - line
    side = (y - (f['ear_y'] - .010 - .25 * np.clip(z - f['eye'][1], -.02, .05)))
    back = np.minimum(y - (f['ear_y'] + .014), z - f['nape'])
    temple = np.minimum(side, z - (f['eye'][1] - .012)) - .06 * np.clip(.056 - ax, 0, 1)            # the line comes down in front of the ear without a step
    m = np.maximum(np.maximum(np.minimum(fr, .02), np.where(ax > .034, temple, -1)), back)
    return smooth(-.0012, .0012, m + .002 * NA(l, 60))
