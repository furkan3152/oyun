"""PEEKY textures, painted per texel in 3D by code: worn (main) and clean 1996 variants."""
from peeky_geo import *

N1, N2, N3 = Noise(11), Noise(12), Noise(13)

MUST = hexc('#d99a14')
MUST_D = hexc('#a4690c')
MUST_L = hexc('#efba38')
CREAM = hexc('#ead9ae')
CREAM_D = hexc('#b79a63')
OX = hexc('#571410')
TEAL = hexc('#1c8f92')


def dseg(P, a, b):
    a, b = np.asarray(a, F), np.asarray(b, F)
    t = np.clip((P - a) @ (b - a) / ((b - a) @ (b - a)), 0, 1)
    return np.sqrt(((P - a - t[:, None] * (b - a)) ** 2).sum(1))


def fur_fields(P, N):
    """all masks as continuous functions of bind pose position; used per texel and per vertex"""
    f = {}
    z = P[:, 2]
    ax = np.abs(P[:, 0])
    phi, r = polar(P)
    s = phi / PHI
    t = (ax - SH[0]) * AD[0] + (z - SH[2]) * AD[2]
    da = np.sqrt((ax - SH[0] - t * AD[0]) ** 2 + (z - SH[2] - t * AD[2]) ** 2 + (P[:, 1] - SH[1]) ** 2)
    arm = (t > .02) & (da < .14)
    f['arm'] = arm
    f['t'] = t
    wob = N1(P, 9) * .010
    # cream belly
    be = np.sqrt((P[:, 0] / .235) ** 2 + ((z - .985) / .345) ** 2) - 1
    be = np.where((P[:, 1] < -.02) & ~arm & (z > .6), be * .26, .5) + wob * .4
    f['belly'] = 1 - smooth(-.004, .006, be)
    # seams: distance in metres
    S = [np.abs(be)]
    S.append(np.where(P[:, 1] > -.12, np.abs(P[:, 0]), 1) + np.where(z > 1.80, 0, 1))                # crown to nape
    S.append(np.abs(P[:, 1] - .055 + wob) + np.where((z > 1.70) & ~arm, 0, 1))                         # ear to ear
    S.append(np.abs(z - 1.625 + .012 * np.cos(phi * 2) + wob) + np.where(arm | (ax > .36), 1, 0))      # neck ring
    S.append(np.abs(P[:, 1] - .05 + wob) + np.where((z > .72) & (z < 1.40) & ~arm & (ax > .2), 0, 1)) # torso sides
    S.append(np.abs(t - .035 + wob * .5) + np.where(da < .15, 0, 1))                                  # shoulder ring
    S.append(np.abs(P[:, 1] - SH[1]) + np.where(arm & (t > .05) & ((z - SH[2]) * AD[0] - (ax - SH[0]) * AD[2] < 0), 0, 1))  # under-arm
    S.append(np.abs(z - .685 + .10 * (ax - .19) + wob) + np.where((ax < .33) & ~arm, 0, 1))            # leg ring
    S.append(np.abs(z - .040) + np.where(z < .3, 0, 1))                                                # sole edge
    for x0 in (.215, .305):                                                                            # toes
        S.append(np.abs(ax - x0 - (P[:, 1] + .3) * -.16) + np.where((P[:, 1] < -.315) & (z > .045) & (z < .3), 0, 1))
    f['seam'] = np.min(np.stack(S), 0)
    # distances to things that sit on the fur
    m = z - zc(np.clip(s, -1.1, 1.1))
    H = Hx(s)
    dl = np.maximum(np.maximum(m - HU * H, -m - HL * H), (np.abs(s) - 1) * .5)
    f['lip'] = np.where((z > 1.6) & (z < 2.5) & (P[:, 1] < .2), dl, 1)
    f['eye'] = np.min([np.where(P[:, 1] < 0, np.sqrt((P[:, 0] - e[0]) ** 2 + (z - e[2]) ** 2) - .163, 1) for e in EYE], 0)
    f['zip'] = np.where((P[:, 1] > 0) & (z > Z0 - .02) & (z < Z2 + .02) & ~arm, np.abs(P[:, 0]) - zipw(z) - .034, 1)
    a = (phi - PA0) / PAU
    b = (z - PZ0 - .035 * a * .35) / PZH
    f['patch'] = np.where((P[:, 1] < 0) & ~arm, np.maximum((np.abs(a) - 1) * .085, (np.abs(b) - 1) * PZH), 1)
    f['bow'] = np.where((P[:, 1] < 0) & ~arm, np.sqrt((P[:, 0] / 1.7) ** 2 + (z - 1.53) ** 2) - .075, 1)
    # pull cords
    dc = np.full(len(P), 1.0, F)
    for se, ze in ((1.05, 2.51), (1.29, 2.57), (1.51, 2.46)):
        q = np.stack([np.abs(s) * .62, z], 1)
        A, B = np.array([.965 * .62, 2.17]), np.array([se * .62, ze])
        k = np.clip((q - A) @ (B - A) / ((B - A) @ (B - A)), 0, 1)
        dc = np.minimum(dc, np.sqrt(((q - A - k[:, None] * (B - A)) ** 2).sum(1)))
    f['cord'] = np.where((z > 2.1) & (P[:, 1] < .5) & ~arm, dc, 1)
    f['scar'] = dseg(P[:, [0, 2, 2]] * np.array([1, 1, 0], F), (.03, 2.46, 0), (.13, 2.66, 0)) + np.where(P[:, 1] < 0, 0, 1)
    f['cuff'] = np.where(arm, sum(ARM) - t, 1)
    # wear
    n = N1.fbm(P, 3.1, 4)
    n2 = N2.fbm(P, 8.0, 4)
    low = 1 - smooth(.0, .55, z)
    wrist = np.where(arm, smooth(.88, 1.24, t), 0)
    knee = np.exp(-((z - .42) / .07) ** 2) * (P[:, 1] < 0) * (ax < .4)
    under = np.where((P[:, 1] < -.1) & ~arm, np.exp(-np.clip(-m - HL * H, 0, 1) / .10) * (np.abs(s) < 1.05) * (-m - HL * H > -.02), 0)
    q = P * np.array([22, 22, 2.6], F)
    streak = smooth(.02, .45, N2(q) * .7 + N1(q * 2.1) * .4)
    drip = under * streak
    tears = 0
    for e in EYE:
        dx = P[:, 0] - e[0]
        dz = e[2] - .12 - z
        tears = tears + np.where((P[:, 1] < 0) & (dz > -.02), np.exp(-(dx / .055) ** 2) * np.exp(-np.clip(dz, 0, 1) / .16), 0)
    f['drip'] = np.clip(drip * 1.1 + tears * streak * .55, 0, 1)
    f['dirt'] = np.clip(.10 + .55 * smooth(-.05, .5, n) + low * (.45 + .6 * n2) + wrist * (.55 + .5 * n2) + knee * .5 + .55 * f['drip'], 0, 1)
    d1, d2, cid = worley(P + n2[:, None] * .02, 15, 5)
    f['mat'] = np.clip(smooth(.12, .5, n2 + .35 * n + .25 * low) * (1 - smooth(.25, .7, d1)), 0, 1)
    bald = smooth(.40, .50, N3.fbm(P, 4.3, 3) + .10 * low)
    f['bald'] = bald * (f['lip'] > .05) * (f['eye'] > .04)
    f['n'] = n
    f['n2'] = n2
    f['z'] = z
    return f


def fur_length(f, P, clean=False):
    """vertex colour R"""
    L = np.ones(len(P), F)
    L = L * (1 - .30 * f['belly'])
    L = np.where(f['arm'], L * .72, L)
    L = L * (.30 + .70 * smooth(.004, .040, f['seam']))
    L = L * (.12 + .88 * smooth(.012, .085, f['lip']))
    L = L * (.12 + .88 * smooth(.010, .075, f['eye']))
    L = L * smooth(-.01, .035, f['zip'])
    L = L * (.05 + .95 * smooth(-.01, .03, f['patch'])) * (.35 + .65 * smooth(-.02, .06, f['bow']))
    L = L * (.25 + .75 * smooth(.010, .040, f['cord'])) * (.2 + .8 * smooth(.02, .06, f['scar']))
    L = L * (.05 + .95 * smooth(.02, .09, f['cuff']))
    L = L * smooth(.018, .050, P[:, 2])
    if not clean:
        L = L * (1 - .88 * f['bald']) * (1 - .35 * f['mat'])
    return np.clip(L, 0, 1)


def strand(P, N):
    """short combed pile running down the body"""
    q = P * np.array([210, 210, 46], F)
    a = N1(q) * .6 + N2(q * 1.9) * .4
    q2 = P * np.array([70, 70, 17], F) + N1(P, 12)[:, None] * 1.2
    return a, N3(q2)


def paint_fur(P, N, ao, clean=False):
    f = fur_fields(P, N)
    a, b = strand(P, N)
    col = mix(MUST, MUST_L, .5 + .5 * f['n'] + .25 * b)
    col = mix(col, MUST_D, np.clip(.22 - .5 * a, 0, 1) * .75)
    cr = mix(CREAM, CREAM_D, np.clip(.18 - .45 * a - .2 * b, 0, 1) * .8)
    col = mix(col, cr, f['belly'])
    seam = np.exp(-(f['seam'] / .0042) ** 2)
    pk = np.exp(-(f['seam'] / .016) ** 2)
    col = mix(col, col * .38, seam * .9)
    col = col * (1 - .16 * pk)[:, None]
    rough = np.full(len(P), .96, F)
    h = (a * .0010 + b * .0016) * (1 - seam) - seam * .006 - pk * .0035 * (1 + .35 * np.sin(P[:, 2] * 260 + P[:, 0] * 260))
    if clean:
        col = np.clip(col * 1.06, 0, 1)
        col = col * (.80 + .20 * ao)[:, None]
        L = fur_length(f, P, True)
    else:
        g = hexc('#5a4321')
        col = mix(col, col * np.array([.70, .62, .50], F), f['dirt'] * .85)
        col = mix(col, g, np.clip(f['dirt'] - .55, 0, 1) * .85)
        col = mix(col, hexc('#2a0f0a'), f['drip'] * .72)
        col = mix(col, col * .62, f['mat'] * .8)
        # worn-through backing cloth
        wv = .5 + .25 * np.sin(P[:, 0] * 900) + .25 * np.sin(P[:, 2] * 900)
        col = mix(col, mix(hexc('#9a7a44'), hexc('#6f5429'), wv), f['bald'] * .85)
        h = h * (1 - .8 * f['bald']) - f['bald'] * .0035 - f['mat'] * .002 * (1 + b)
        rough = np.where(f['drip'] > .3, .55, rough)
        L = fur_length(f, P)
        col = col * (.62 + .38 * ao)[:, None]
    return np.clip(col, 0, 1), h, np.zeros(len(P), F), rough, f, L


# ================================================================== parts
def paint_parts(tags, pid, P, N, L, U, ao, clean=False):
    """tags: list of material key per part, pid per texel"""
    n = len(P)
    col = np.full((n, 3), .5, F)
    rough = np.full(n, .6, F)
    metal = np.zeros(n, F)
    h = np.zeros(n, F)
    dirt = np.zeros(n, F)
    keys = np.array(tags)
    kid = keys[pid]
    fb = N1.fbm(P, 14, 4)
    for k in sorted(set(tags)):
        m = kid == k
        if not m.any():
            continue
        p, l, u, a, w = P[m], L[m], U[m], ao[m], fb[m]
        c = np.full((m.sum(), 3), .5, F)
        ro = np.full(m.sum(), .6, F)
        me = np.zeros(m.sum(), F)
        hh = np.zeros(m.sum(), F)
        if k in ('porcelain', 'joint'):
            c, ro, hh = porcelain(p, l, a, clean, k == 'joint', cracks=.7)
        elif k == 'tooth':
            t = u[:, 1]
            sid = np.floor(u[:, 2])
            rr = np.random.default_rng(5).random(400)
            v = rr[sid.astype(int) % 400]
            c = mix(hexc('#efe4c6'), hexc('#e0cc98'), v)
            c = mix(hexc('#b98f4b'), c, smooth(.10, .52, t + .12 * w))
            c = mix(c, hexc('#d9dccf'), smooth(.80, 1.0, t) * .6)
            q = l * np.array([420, 420, 40], F)
            c = c * (1 - .10 * smooth(.0, .6, N2(q)))[:, None]
            c = mix(c, hexc('#5d3a17'), smooth(.15, .55, N3.fbm(l, 55, 3)) * .45 + (1 - a) ** 1.5 * .6)
            dk = smooth(.86, .97, v)
            c = mix(c, hexc('#4d3218'), dk * .7)
            c = mix(c, hexc('#3a0b08'), (1 - smooth(.10, .30, t + .1 * w)) * .55)
            ro = .16 + .22 * smooth(0, .5, w) + .3 * dk
            hh = N2(q) * .00025 + np.sin(t * 60 + w * 6) * .00010
        elif k == 'gum':
            c = mix(hexc('#6e1512'), hexc('#a02c28'), .5 + w)
            c = mix(c, hexc('#2f0709'), u[:, 2] * .45 + smooth(.1, .5, N2.fbm(p, 60, 3)) * .5)
            ro = .10 + .12 * smooth(-.2, .5, N3.fbm(p, 90, 2))
            hh = N2.fbm(p, 120, 3) * .0012
        elif k == 'throat':
            d = u[:, 1]
            c = mix(hexc('#4a0d0d'), hexc('#120304'), smooth(.0, .55, d))
            c = mix(c, hexc('#050101'), smooth(.45, .9, d))
            rib = np.sin(p[:, 1] * 150 + N1(p, 20) * 1.5)
            c = c * (.85 + .15 * rib)[:, None]
            hh = rib * .003 + N2.fbm(p, 70, 3) * .002
            ro = np.full(len(p), .16, F)
        elif k == 'tongue':
            c = mix(hexc('#7b2020'), hexc('#4a0d12'), .5 + w)
            c = mix(c, hexc('#1c0406'), smooth(-.28, .05, p[:, 1]))
            hh = N3(p, 330) * .0010 + N2.fbm(p, 60, 2) * .001
            ro = np.full(len(p), .22, F)
        elif k in ('thread', 'cord'):
            tw = np.sin(u[:, 0] + u[:, 1] * (900 if k == 'thread' else 620))
            c0 = hexc('#6d1a12') if k == 'thread' else hexc('#7d160f')
            if clean and k == 'cord':
                c0 = hexc('#a86f10')
            c = mix(c0, c0 * .45, .5 - .5 * tw)
            c = mix(c, c * 1.5 + .04, smooth(.2, .5, N2(p, 260)) * .35)
            hh = tw * .0007
            ro = np.full(len(p), .85, F)
        elif k in ('felt_lip', 'cuff', 'smilefelt'):
            c0 = OX if not clean else hexc('#7a1f17')
            fz = N2(p, 420) * .6 + N3(p, 190) * .5
            c = mix(c0, c0 * 1.6 + .02, .35 + .6 * fz)
            hh = fz * .0009 + N1(p, 60) * .0012
            ro = np.full(len(p), .95, F)
            if k == 'felt_lip' and not clean:
                wet = smooth(.0, .4, w + .15)
                ro = .95 - .45 * wet
                c = c * (1 - .35 * wet)[:, None]
            if k == 'smilefelt':
                s, v, H = u.T
                c = mix(hexc('#3a0d0c'), hexc('#541412'), .4 + .6 * fz)
                # one white felt band of teeth
                bw = (v > .60) & (np.abs(s) < .93)
                ed = smooth(.58, .62, v) * smooth(.95, .92, np.abs(s))
                c = mix(c, mix(hexc('#f3ead2'), hexc('#d9cba4'), .4 + .6 * fz), ed)
                hh = hh + ed * .004
                # soft pink tongue
                tg = np.sqrt((s / .40) ** 2 + ((v - .02) / .34) ** 2)
                te = 1 - smooth(.97, 1.03, tg)
                c = mix(c, mix(hexc('#e06a6d'), hexc('#c24c55'), .4 + .6 * fz), te)
                hh = hh + te * .004
                gl = np.minimum(np.abs(((s * 5.5) % 1) - .5) * -1 + .5, 1)
                c = np.where(((gl < .018) & bw)[:, None], c * .55, c)
                if not clean:
                    c = mix(c, c * hexc('#7b6237'), .25 + .7 * smooth(-.1, .5, w))
        elif k == 'button':
            c = mix(hexc('#17100c'), hexc('#2c1a10'), .5 + w)
            sc = smooth(.86, .93, N2(l * np.array([60, 60, 900], F)))
            c = c + sc[:, None] * .12
            ro = .22 + .25 * smooth(0, .5, w) + .3 * sc
            hh = -sc * .0003
        elif k == 'barrel':
            th, r, z_ = u.T
            c = np.tile(hexc('#101114'), (len(p), 1)) * (1 + .4 * w)[:, None]
            kn = ((r > .0958) & (z_ > .046) & (z_ < .072))
            kv = np.where(kn, np.sign(np.sin(th * 64)) * .0011, 0)
            hh = kv
            c = np.where((kn & (np.sin(th * 64) > .55))[:, None], c * 1.9, c)
            tx = text_strip()
            band = (z_ > .0755) & (r > .0808) & (r < .0935)
            tv = sample(tx, 1 - ((th / (2 * np.pi) + .25) % 1), (r - .0812) / .0100) * band
            c = mix(c, hexc('#d8d6cc') * (.9 if clean else .62), tv)
            ringr = (np.abs(r - .0700) < .0010) & (z_ > .055)
            c = np.where(ringr[:, None], hexc('#8a1410'), c)
            ro = np.where(z_ < .058, .75, .38) + .1 * w
            me = np.where(tv > .3, 0, .55).astype(F)
            wear = smooth(.12, .45, w) * smooth(.090, .0965, r)
            if not clean:
                c = mix(c, hexc('#77736a'), wear * .5)
        elif k == 'lens_inner':
            r = u[:, 1]
            c = mix(hexc('#02030a'), hexc('#150b22'), smooth(.02, .055, r))
            ro = np.full(len(p), .08, F)
        elif k == 'blade':
            br = N2(l * np.array([900, 900, 900], F))
            c = mix(hexc('#1a1b1e'), hexc('#34353a'), .5 + .4 * br + .3 * np.sin(u[:, 2] * 2.4))
            c = c * (.55 + .9 * u[:, 1])[:, None]
            ro = np.full(len(p), .34, F)
            me = np.full(len(p), .8, F)
        elif k == 'bow':
            c = mix(TEAL, TEAL * .62, .5 + .8 * w)
            q = np.stack([u[:, 0] * 4.2 + u[:, 2] * 9, u[:, 1] * 3.4, u[:, 2] * 7 + 3 * (p[:, 0] > 0)], 1)
            d1, d2, cid = worley(q, 1.0, 21)
            pal = np.stack([hexc('#e5486d'), hexc('#f3e3b0'), hexc('#f0b429'), hexc('#f3e3b0')])
            dot = 1 - smooth(.20, .25, d1)
            c = mix(c, pal[np.clip((cid * 4).astype(int), 0, 3)], dot * .95)
            wv = np.sin(u[:, 0] * 420) * np.sin(u[:, 1] * 420)
            hh = wv * .0003 + N2(p, 90) * .001
            ro = np.full(len(p), .72, F)
            if not clean:
                c = mix(c, c * hexc('#8d7a55'), .45 + .5 * smooth(-.2, .5, w))
                e = np.maximum(smooth(.86, 1, u[:, 0]), smooth(.90, 1, np.abs(u[:, 1] * 2 - 1)))
                c = mix(c, hexc('#3b3120'), e * (.35 + .5 * smooth(-.1, .4, w)))
        elif k == 'patch':
            c, hh, ro = patch_tex(u, p, w, clean)
        elif k == 'ziptape':
            wv = np.sin(u[:, 0] * 90) * .5 + np.sin(p[:, 2] * 1500) * .5
            c = mix(hexc('#6b4712'), hexc('#3f2808'), .5 + .5 * wv)
            c = c * (1 + .3 * w)[:, None]
            hh = wv * .0004
            ro = np.full(len(p), .9, F)
        elif k == 'metal':
            c = mix(hexc('#b59a5c'), hexc('#5d4a28'), .4 + 1.2 * w)
            if clean:
                c = np.tile(hexc('#c9ad68'), (len(p), 1))
            ro = .38 + .3 * smooth(-.1, .4, w)
            me = np.ones(len(p), F) * .95
        elif k == 'void':
            c = np.zeros((len(p), 3), F) + .004
            ro = np.ones(len(p), F)
        g = np.zeros(len(p), F)
        if not clean and k not in ('void', 'throat', 'lens_inner', 'gum', 'tongue', 'tooth', 'porcelain', 'joint', 'blade'):
            g = np.clip(smooth(.05, .5, w + .25 * (1 - a)) * .55 + (1 - a) * .35, 0, 1)
            c = mix(c, hexc('#33261a'), g * .55)
        col[m] = c
        rough[m] = ro
        metal[m] = me
        h[m] = hh
        dirt[m] = g
    col = col * (.55 + .45 * ao)[:, None]
    return np.clip(col, 0, 1), h, metal, np.clip(rough, .03, 1), dirt


def text_strip():
    if not hasattr(text_strip, 'c'):
        text_strip.c = text_mask(['MERRYFIELD OPTICAL CO.    50mm 1:1.4    No. 001996    SMILE!    '], 2600, 64, pad=.03)
    return text_strip.c


def porcelain(p, l, ao, clean, joint=False, cracks=.6, red=False, tint=None):
    """glossy white glaze with craquelure, chips and grime. l = local coords (metres). returns col, rough, height"""
    n = N1.fbm(l, 6, 3)
    c = mix(hexc('#f1ede4'), hexc('#e3dccd'), .5 + .9 * n)
    if tint is not None:
        c = c * tint
    hh = N2(l, 22) * .0004
    ro = np.full(len(p), .085, F) + .05 * smooth(.1, .5, n)
    if joint:
        c = c * .80
    if clean:
        c = mix(c, hexc('#8b7a63'), (1 - ao) ** 1.4 * .5)
        return c, ro, hh
    # fine craquelure
    q = l + .006 * np.stack([N2(l, 40), N3(l, 40), N1(l, 40)], 1)
    d1, d2, _ = worley(q, 42, 9)
    e = d2 - d1
    fine = (1 - smooth(.010, .040, e)) * smooth(-.15, .25, N3.fbm(l, 7, 2))
    c = mix(c, hexc('#8a7356'), fine * .42)
    # long structural cracks
    d1, d2, _ = worley(l + .03 * np.stack([N1(l, 14), N2(l, 14), N3(l, 14)], 1), 8.5, 4)
    e = d2 - d1
    big = (1 - smooth(.008, .024, e)) * smooth(.30 - cracks * .55, .42 - cracks * .55, N2.fbm(l, 4.5, 2))
    c = mix(c, hexc('#1f1410') if not red else hexc('#3a0705'), big * .95)
    hh = hh - big * .0014 - fine * .00012
    ro = np.maximum(ro, big * .8)
    # grime in the recesses
    g = np.clip((1 - ao) * 1.5 + .35 * smooth(.1, .5, N3.fbm(l, 11, 3)), 0, 1)
    c = mix(c, hexc('#6d5a42'), g * .62)
    ro = ro + g * .30
    return c, ro, hh


def patch_tex(u, p, w, clean):
    if not hasattr(patch_tex, 'c'):
        a = text_mask(["HI! MY NAME IS", " "], 620, 420, sizes=[.27, .73], pad=.10)
        b = text_mask([" ", "PEEKY"], 620, 420, sizes=[.25, .75], pad=.10)
        patch_tex.c = (a, b)
    a, b = patch_tex.c
    uu, vv = u[:, 0], u[:, 1]
    front = u[:, 2] > -.5
    c = mix(hexc('#efe2bd'), hexc('#d8c594'), .5 + w)
    ex = np.minimum(np.minimum(uu, 1 - uu) * 1.45, np.minimum(vv, 1 - vv))
    c = mix(c, hexc('#c8452e'), (1 - smooth(.045, .055, ex)))
    ta, tb = sample(a, uu, vv), sample(b, uu, vv)
    if not clean:
        fade = smooth(-.55, .15, w + .4 * N2.fbm(p, 60, 3))
        tb = tb * (1 - .75 * fade)
        ta = ta * (1 - .55 * fade)
    c = mix(c, hexc('#1c6f78'), ta * front)
    c = mix(c, hexc('#c8452e'), tb * front)
    wv = np.sin(uu * 500) * .5 + np.sin(vv * 340) * .5
    c = c * (.95 + .05 * wv)[:, None]
    if not clean:
        c = mix(c, c * hexc('#a98d5c'), .5 + .5 * smooth(-.2, .4, w))
    return c, wv * .0003 + (ta + tb) * .0008, np.full(len(p), .85, F)
