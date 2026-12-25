"""The cast. Each function fills a Ctx with parts."""
from wear import *
import art

RED = hexc('#a51f28')
def dilate(f, r): return lambda p: f(p) - r

def danny(sleeves_only=False):
    c = Ctx(); s = 1; sk = (.87, .635, .50); bl = (.87, .37, .30)
    NAVY = hexc('#26324a'); 
    # ---- jeans + shoes
    trousers(c, hexc('#2b3753'), 'jeans', bot=.082, cuff=.030, thigh=.079, knee=.063, ankle=.060)
    sneakers(c, hexc('#d8d2c4'), sole=(.94, .92, .87), accent=RED, lace=(.96, .95, .92), hi=.0)
    # ---- hoodie
    prof = [(.800, .156, .126, .008), (.835, .157, .127, .008), (.870, .169, .136, .006), (.95, .166, .132, .006), (1.05, .160, .126, .008), (1.15, .162, .124, .012), (1.23, .160, .118, .014), (1.29, .132, .100, .016), (1.335, .090, .080, .016), (1.375, .072, .070, .014)]
    A_end = c.L1 + c.L2 - .010; cw = .050
    def pocket_d(p):
        x, z = np.abs(p[:, 0]), p[:, 2]; hw = .098 - .046 * smoothstep(.905, .985, z)
        return np.maximum(np.maximum(x - hw, np.abs(z - .925) - .063), p[:, 1] + .02)
    def extra(f1, f):
        pk = lambda p: smax(f1(p) - .0065, pocket_d(p).astype(F), .006)
        hem = lambda p: smax(f(p) - .0015, np.abs(p[:, 2] - .820) - .021, .006)
        cf = lambda p: smax(f(p) - .0010, np.abs(c.arm(p)[0] - (A_end - cw / 2)) - cw / 2, .005)
        return union(f1, pk, hem, cf, k=.0025)
    def det(p):
        t, th, d, sd = c.arm(p); z = p[:, 2]; ang = np.arctan2(p[:, 0], -p[:, 1]); arm = d < .075
        r = ribs(th * .040, .0062) * (arm & (t > A_end - cw)) + ribs(ang * .145, .0062) * ((z < .842) & ~(arm & (t > .1)))
        r = r + (seam(t - (A_end - cw - .002)) * (arm & (t > .2)) + seam(z - .8425, .0013) * ~(arm & (t > .1)))
        sh = t + .012 * np.sin(th); r = r + (seam(sh - .012) + stitch(sh - .012, th * .06)) * (arm & (t < .1) & (t > -.06))
        pk = pocket_d(p); fr = p[:, 1] < 0; r = r + stitch(pk + .008, p[:, 0] + z, 0) * 1.4 * fr
        r = r + (seam(p[:, 0] * 1.0, .0010, .0) )
        return r + .00016 * noise(p, 900, 1)
    PR = art.load('camera')
    def col(p, n):
        t, th, d, sd = c.arm(p); r = np.tile(A(RED), (len(p), 1)) * (1 + .06 * fbm(p, 220, 2, 2) + .05 * fbm(p, 22, 3, 5))[:, None]
        rib = ((d < .075) & (t > A_end - cw)) | ((p[:, 2] < .842) & ~((d < .075) & (t > .1))); r = blend(r, tuple(np.array(RED) * .78), rib * .8)
        a, rgb = art.sample(PR, p[:, 0] / .128 + .5, (p[:, 2] - 1.095) / .128 + .5); m = a * (p[:, 1] < 0) * (d > .062) * (.90 + .10 * noise(p, 380, 6)); return blend(r, None, 0 * m) if False else r + (rgb - r) * np.clip(m, 0, 1)[:, None]
    hb = top(c, 'hoodie', RED, prof, (.060, .066, .063, .058, .053, .040), z=(.80, 1.375), arm_end=A_end, disp=det, colf=col, extra=extra, tris=9800, folds=.0040, armfold=(1.1, 1.1, .2), smooth=.16, neckhole=(.060, 1.375), tz=(.885, 1.03), arm_r=.072)
    ws = lambda p: c.W.body(p, arm_r=.072, legs=False)
    # hood: rolled collar + pouch on the back
    RT = rx(-20)
    roll = torus((0, .024, 1.352), .078, .0265, RT, 1.02); 
    pouch = ellipsoid((0, .122, 1.300), (.112, .050, .082), rx(14)); pouch = union(pouch, ellipsoid((0, .100, 1.352), (.096, .050, .040)), k=.03)
    hood = union(roll, pouch, k=.030); hood = sub(hood, tube([(0, -.02, 1.34), (0, .005, 1.41), (0, .01, 1.46)], [.054, .066, .085]), k=.012)
    hood = sub(hood, ellipsoid((0, .085, 1.392), (.066, .038, .036), rx(20)), k=.014)
    hood = sub(hood, box((0, -.085, 1.32), (.006, .05, .07), .005, rx(-10)), k=.016)
    hf = lambda p: .0050 * fold(noise(np.stack([p[:, 0] * 9, p[:, 1] * 16, (p[:, 2] + .25 * np.abs(p[:, 0])) * 30], 1), 1.0, 77)) * smoothstep(.02, .07, p[:, 1])
    hood1 = displaced(hood, hf)
    c.parts.append(Part('hood', hood1, (-.15, -.12, 1.17), (.15, .21, 1.45), .0048, 3400, col, ws, smooth=.16, disp=lambda p: hf(p) * .3 + (seam(p[:, 0], .0012, .0010) * (p[:, 1] > .05)) + .00016 * noise(p, 900, 1), mat='cloth', obj='Body', uv='smart'))
    # draw strings
    def front(x, z, f=hb, o=.003):
        y = np.linspace(-.25, .0, 501); d = f(np.stack([np.full(501, x), y, np.full(501, z)], 1).astype(F)); j = np.argmax(d < 0); return (x, y[j] - o, z)
    st = []
    for sx, L in ((1, .125), (-1, .105)):
        P = [front(sx * .026, 1.325, union(hb, hood1), .001), front(sx * .031, 1.290), front(sx * .036, 1.24), front(sx * (.038), 1.325 - L)]; st.append(tube(P, [.0032, .0030, .0030, .0032]))
    tips = [tube([np.array(front(sx * .038, 1.325 - L)) + [0, 0, 0], np.array(front(sx * .0385, 1.325 - L - .02))], [.0040, .0042]) for sx, L in ((1, .125), (-1, .105))]
    T_ = union(*tips); c.parts.append(Part('strings', union(*st, T_), (-.06, -.17, 1.15), (.06, -.04, 1.36), .0017, 500, lambda p, n: blend(np.tile(A((.95, .93, .88)), (len(p), 1)), (.75, .73, .70), T_(p) < .0004), ws, smooth=lambda p, n: np.where(T_(p) < .0004, .7, .2), metal=lambda p, n: (T_(p) < .0004) * .9, mat='cloth', uv='smart'))
    hands(c, sk, bl, hide=(inter(hb, plane(c.H - c.b * .05, c.b)),) if False else (), arm_len=.075)
    if sleeves_only: return c
    # ---- backpack
    BL = hexc('#2c3f63'); OR = hexc('#e08a34'); allt = union(hb, hood1, k=.01)
    body = box((0, .212, 1.085), (.135, .062, .180), .050); body = union(body, ellipsoid((0, .222, 1.05), (.128, .070, .150)), k=.03); 
    fp_ = box((0, .280, 1.015), (.098, .026, .088), .024); bpk = union(body, fp_, k=.010); flap = box((0, .262, 1.158), (.088, .020, .028), .016); bpk = union(bpk, flap, k=.010)
    handle = torus((0, .195, 1.268), .026, .0058, ry(0) @ rx(90), .9); bpk = union(bpk, handle, k=.004)
    bpk = displaced(bpk, lambda p: .0022 * noise(p * A([9, 9, 16]), 1.0, 5) * smoothstep(1.29, 1.2, p[:, 2]))
    zy = lambda p: (np.abs(p[:, 1] - .222 - .25 * np.abs(p[:, 2] - 1.085) * 0))
    LOGO = art.load('play')
    def bdisp(p):
        x, y, z = p.T; zz = zy(p) * (z > 1.0); d = .0010 * np.sin((x + z) * 2 * np.pi / .0040) * (zz < .0035) * (z > 1.0) - .0010 * bump(zz, .0062, .0012) * (z > 1.0)
        b = y > .262; r = np.maximum(np.abs(x) - .085, np.abs(z - 1.010) - .074); d = d + b * (stitch(r, x + z, 0) * 1.4) + b * (seam(z - 1.070, .0014, .0014)) * (np.abs(x) < .09)
        return d + .00025 * np.sin(x * 2 * np.pi / .003) * np.sin(z * 2 * np.pi / .003)
    def bcol(p, n):
        x, y, z = p.T; r = np.tile(A(BL), (len(p), 1)) * (1 + .05 * fbm(p, 60, 3, 2))[:, None]; r = blend(r, hexc('#1b2333'), smoothstep(.0070, .0055, zy(p)) * (z > 1.0)); r = blend(r, hexc('#1b2333'), smoothstep(.935, .925, z) * (y < .262))
        r = blend(r, hexc('#1b2333'), smoothstep(.0004, -.0004, handle(p))); a, rgb = art.sample(LOGO, .5 - x / .075, (z - 1.010) / .075 + .5); m = a * (y > .28); r = r + (rgb - r) * m[:, None]
        r = blend(r, (.72, .70, .66), (np.abs(z - 1.070) < .0022) * (np.abs(x) < .085) * (y > .262)); return r
    wb = c.W.rigid('UpperChest')
    c.parts.append(Part('backpack', bpk, (-.16, .10, .87), (.16, .33, 1.33), .0052, 3400, bcol, wb, smooth=.28, disp=bdisp, mat='cloth', obj='Backpack', uv='smart', hide=(allt,)))
    def strapd(p):
        x, y, z = np.abs(p[:, 0]), p[:, 1], p[:, 2]; xs = .088 + .055 * smoothstep(1.16, 1.02, z) * (y < .06); return (x - xs)
    def straps(p):
        x = np.abs(p[:, 0]); z = p[:, 2]; a = hb(p); return smax(smax(smax(a - .0115, -(a + .004), .003), np.abs(strapd(p)) - .023, .008), 1.030 - z, .01)
    c.parts.append(Part('straps', straps, (-.19, -.20, 1.0), (.19, .20, 1.42), .0050, 2400, lambda p, n: blend(np.tile(A(BL), (len(p), 1)), hexc('#1b2333'), smoothstep(.016, .0175, np.abs(strapd(p)))), ws, smooth=.28,
        disp=lambda p: stitch(np.abs(strapd(p)) - .0165, p[:, 2] + p[:, 1], 0) * 1.3 + .00025 * np.sin(p[:, 0] * 2 * np.pi / .003) * np.sin(p[:, 2] * 2 * np.pi / .003), mat='cloth', obj='Backpack', uv='fb', hide=(allt, bpk), hidd=.0015))
    # ---- headphones round the neck
    HR = rx(-24); hc_ = np.array([0, .010, 1.392])
    band = torus(hc_, .092, .0075, HR, .98); band = inter(band, lambda p: -(p[:, 1] + .030), k=.004); pad = inter(torus(hc_ + [0, -.001, 0], .090, .0095, HR, .98), lambda p: np.abs(p[:, 0]) - .055, k=.004); pad = inter(pad, lambda p: -p[:, 1], k=.003)
    cups, cush, ring = [], [], []
    cp = np.array([.088, -.055, 1.350]); ax = unit([.80, -.60, .15]); rr = np.stack([np.cross(ax, [0, 0, 1]), np.cross(ax, np.cross(ax, [0, 0, 1])), ax], 1); rr[:, 0] /= np.linalg.norm(rr[:, 0]); rr[:, 1] /= np.linalg.norm(rr[:, 1])
    def cyl(cn, R_, h, rd):
        M = A(rr); cn = A(cn)
        def f(p): q = (p - cn) @ M; a = np.sqrt(q[:, 0] ** 2 + (q[:, 1] * .88) ** 2) - (R_ - rd); b = np.abs(q[:, 2]) - (h - rd); return np.minimum(np.maximum(a, b), 0) + np.sqrt(np.maximum(a, 0) ** 2 + np.maximum(b, 0) ** 2) - F(rd)
        return f
    cup = cyl(cp + ax * .010, .034, .0125, .008); cu = cyl(cp - ax * .010, .037, .0115, .0105); disc = cyl(cp + ax * .021, .022, .0040, .003); yoke = tube([cp + ax * .012 + rr[:, 1] * -.040 * np.sign(rr[2, 1]) * -1, (.098, -.02, 1.385), (.094, .012, 1.392)], [.0065, .0065, .0072])
    hp = union(union(mirror(union(cup, disc, yoke, k=.003)), band, k=.004), mirror(cu), k=.0015); hp = union(hp, pad, k=.002); mcu, mdi = mirror(cu), mirror(disc)
    def hcol(p, n):
        r = np.tile(A((.93, .92, .89)), (len(p), 1)); r = blend(r, (.09, .09, .10), smoothstep(.0005, -.0005, np.minimum(mcu(p), pad(p)))); return blend(r, RED, smoothstep(.0005, -.0005, mdi(p)))
    def ringd(p): return smoothstep(.0005, -.0005, mdi(p)) 
    c.parts.append(Part('headphones', hp, (-.17, -.13, 1.28), (.17, .13, 1.45), .0030, 3200, hcol, c.W.rigid('UpperChest'), smooth=lambda p, n: np.where(np.minimum(mcu(p), pad(p)) < 0, .35, .72), atlas='head', mat='skin', obj='Headphones', uv='smart', density=.9))
    # ---- head
    H = Head(skin=sk, blush=bl, tired=1.0, hair=(.20, .105, .055), browc=(.13, .065, .035), iris=(.30, .17, .07), stubble=.35, brow=(.0056, .0070, .0036), brow_tilt=.004, neutral=dict(smile=.20, lidup=-.16, lowlid=.12))
    c.H_ = H; hr = Hair(H, 5); g = hr.g
    hr.cap([(0, 40), (35, 40), (55, 30), (72, 6), (80, -8), (90, -6), (96, 14), (112, 16), (124, -6), (140, -30), (180, -36)], .010)
    hf_ = danny_hair(hr); hairpart(c, H, hr, (.21, .108, .055), (.47, .27, .14), tris=8000, cell=.0036, strands=60, density=.72, smooth=.38)
    head(c, H, tris=11500, hide=(lambda p, f=hf_: f((p - A(c.Oh)))+.004,))
    return c

def danny_hair(hr):
    g = hr.g; J = lambda a: float(g.normal(0, a))
    # sides and back first (short), then the top flow, then the unruly fringe
    for az in (74, 88, 102, 116):
        e1 = {74: -4, 88: 8, 102: 10, 116: 0}[az]
        hr.add([(az + 24 + J(4), 52, .09), (az + 10 + J(4), 32, .15), (az - 1 + J(3), (e1 + 28) / 2, .13), (az - 7 + J(3), e1, .07 + abs(J(.02)))], [.013, .021, .019, .003], sym=False)
        az2 = -az; hr.add([(az2 - 24 + J(4), 52, .09), (az2 - 10 + J(4), 32, .15), (az2 + 1 + J(3), (e1 + 28) / 2, .13), (az2 + 7 + J(3), e1, .07 + abs(J(.02)))], [.013, .021, .019, .003])
    for az in (132, 150, 168, 186, 204, 222):
        hr.add([(az + J(5), 58, .10), (az + J(5), 28, .17), (az + J(5), -4, .13), (az + J(8), -30 - abs(J(5)), .10 + abs(J(.04)))], [.014, .023, .021, .003])
        hr.add([(az + 9 + J(5), 66, .12), (az + 9 + J(5), 42, .20), (az + 9 + J(6), 16, .20), (az + 9 + J(9), -8 + J(4), .22 + J(.03))], [.012, .020, .017, .003])
    # top: swept forward and to his left
    for i, az in enumerate((-78, -60, -42, -24, -6, 12, 30, 48, 66)):
        hr.add([(az * .5 + 170, 76, .12), (az * .9 + 8, 78, .20), (az + 6 + J(4), 54, .25), (az + 14 + J(4), 34 + J(3), .20)], [.014, .024, .023, .005])
    fr = [(-62, 22, .15, .6), (-46, 14, .20, 1), (-31, 21, .22, .9), (-17, 10, .22, 1.1), (-2, 17, .25, 1), (13, 9, .23, 1.05), (28, 18, .23, 1), (43, 12, .19, 1), (58, 20, .15, .7)]
    for az, el, li, w in fr:
        hr.add([(az - 16 + J(3), 66, .18), (az - 8 + J(3), 48, .27), (az + J(2), 32, .25), (az + 9 + J(4), el, li)], [.012, .021 * w, .017 * w, .0025])
    # cow-licks
    for az, el, a2, e2, l2 in ((150, 74, 172, 60, .46), (-150, 72, -128, 56, .40), (40, 80, 74, 62, .44), (-70, 70, -92, 50, .38), (95, 66, 112, 44, .40), (185, 62, 196, 40, .42), (-20, 82, 8, 66, .45)):
        hr.add([(az, el, .12), ((az + a2) / 2, (el + e2) / 2 + 4, .27), (a2, e2, l2)], [.015, .015, .0022])
    f = hr.sdf(.007, .012); return f

# =============================================================== shared bits for the rest of the cast
def shell(f, region, t, k=.003, inner=.001):
    "raised layer that follows surface f inside region(p)<0"
    return lambda p: smax(smax(f(p) - t, -(f(p) + inner), .0015), region(p).astype(F), k)
def fronty(f, x, z):
    y = np.linspace(-.32, .05, 741); d = f(np.stack([np.full(741, x), y, np.full(741, z)], 1).astype(F)); return float(y[np.argmax(d < 0)])
def plain(col, amt=.035, fr=120): return lambda p, n: np.tile(A(col), (len(p), 1)) * (1 + amt * fbm(p, fr, 3, 2))[:, None]
def headhide(c, hf): return (lambda p, f=hf, o=A(c.Oh): f(p - o) + .004,)
def curtain(hr, azs, zend, out=.022, r=.021, el0=66, lift=(.10, .20), wave=0.0, curl=-.010, jit=.004, sym=False, bot=.004, elm=30):
    "long clumps from the crown, over the skull and straight down to z=zend"
    g = hr.g
    for i, az in enumerate(azs):
        P = [hr.P(az * .6 + (72 if az > 0 else -72 if az < 0 else 0) if abs(az) < 180 else az, el0, lift[0]), hr.P(az, elm + 18, lift[1]), hr.P(az, 6, lift[1])]; q = P[-1]; d = unit([q[0] - hr.c[0], q[1] - hr.c[1], 0]); n = 4; z0 = q[2]; ze = zend(az) if callable(zend) else zend
        for j in range(1, n + 1):
            u = j / n; w = wave * np.sin(u * 7 + i * 2.1) ; P.append(np.array([q[0], q[1], z0 + (ze - z0) * u]) + d * (out * np.sin(u * 2.2) * .4 + curl * u ** 3 + w) + np.cross(d, [0, 0, 1]) * (w * .8 + g.normal(0, jit)))
        R = np.array([.012, .019, .021, .022, .022, .019, bot]) * (r / .021); hr.raw(P, R)
def bare_legs(c, skin, blush, top_=.80, sock=None, sock_z=.18, atlas='body', mat='skin', tris=2200, dens=.8, hide=()):
    s = c.sc; leg = tube([(.080 * s, .008 * s, top_ * s), (.084 * s, .000, .62 * s), (.085 * s, -.004 * s, .47 * s), (.087 * s, .016 * s, .33 * s), (.087 * s, .018 * s, .17 * s), (.087 * s, .018 * s, .07 * s)], np.array([.066, .057, .046, .047, .034, .034]) * s, n=25)
    f = leg
    if sock: f = union(leg, shell(leg, lambda p: p[:, 2] - sock_z * s, .0045 * s), k=.001)
    f = mirror(f)
    def col(p, n):
        r = np.tile(A(skin), (len(p), 1)); r = blend(r, blush, .28 * np.exp(-((p[:, 2] / s - .475) / .035) ** 2) * (p[:, 1] < 0))
        if sock: r = blend(r, sock, smoothstep(sock_z * s + .001, sock_z * s - .001, p[:, 2]))
        return r
    c.parts.append(Part('legs', f, np.array([-.17, -.08, .05]) * s, np.array([.17, .10, top_ + .03]) * s, .0062 * s, tris, col, lambda p: c.W.body(p, arms=False), smooth=.38, disp=(lambda p: ribs(p[:, 0] + p[:, 1], .005) * .5 * (p[:, 2] < sock_z * s)) if sock else None, atlas=atlas, mat=mat, density=dens, hide=hide))
def dress_shoes(c, col, sole=(.10, .08, .08), strap=None, heel=.0, w=1.0, L=1.0, smooth=.72, tris=2600, mat='cloth', atlas='body', two=None, open_=.0):
    s = c.sc; X = .090; Rz = rz(6); sc = lambda v: np.array(v) * s
    so = union(box(sc((X, .016, .016 + heel / 2)), sc((.040 * w, .060, .014 + heel / 2)), .010 * s, Rz), ellipsoid(sc((X + .010, -.110, .014)), sc((.052 * w, .104 * L, .016)), Rz), k=.022 * s); so = inter(so, plane((0, 0, .001), (0, 0, -1)), k=.003 * s)
    up = union(ellipsoid(sc((X + .010, -.112, .034)), sc((.049 * w, .100 * L, .036)), Rz), ellipsoid(sc((X, .014, .048 + heel * .5)), sc((.040 * w, .066, .046)), Rz), k=.040 * s)
    if open_: up = sub(up, ellipsoid(sc((X + .003, -.035, .092)), sc((.030 * w, .070, .046)), Rz), k=.006 * s)
    else: up = union(up, tube([sc((X, .0, .06)), sc((X, .012, .115))], np.array([.040, .042]) * s), k=.02 * s)
    up = inter(up, plane((0, 0, .020 * s), (0, 0, -1)), k=.003 * s); f = union(up, so, k=.0015 * s)
    if strap:
        st_ = tube([sc((X - .044, -.030, .060)), sc((X + .002, -.045, .100)), sc((X + .046, -.026, .060))], np.array([.0068, .0068, .0068]) * s); f = union(f, st_, k=.003 * s)
    f = mirror(f); mso = mirror(so)
    def cf(p, n):
        r = np.tile(A(col), (len(p), 1)); 
        if two: r = blend(r, two, smoothstep(-.105 * s, -.112 * s, p[:, 1] + .3 * (p[:, 2] - .03 * s)) + smoothstep(.028 * s, .036 * s, p[:, 1]))
        return blend(r, sole, smoothstep(.0004, -.0006, mso(p)))
    c.parts.append(Part('shoes', f, sc((-.18, -.24, -.005)), sc((.18, .11, .16)), .0044 * s, tris, cf, c.W.foot, smooth=smooth, disp=lambda p: seam(p[:, 1] / s + .115 + .3 * (p[:, 2] / s - .03), .0012, .0010) * s, atlas=atlas, mat=mat, uv='smart', density=.8))
def glasses(c, H, col=(.10, .08, .08), r=.030, mat='hair', atlas='head', obj='Head', round_=1.0, metal=0.0):
    s = c.hs * c.sc; ex, ez = H.k['eye_x'], H.k['eye_z']; yf = H.k['eye_front'] - .013
    rim = torus((ex, yf, ez - .001), r, .0030, rx(90) @ rz(0), round_); br = tube([(-.016, yf - .001, ez + .006), (0, yf - .004, ez + .009), (.016, yf - .001, ez + .006)], [.0026, .0026, .0026]); arm = tube([(ex + r, yf, ez + .006), (.112, yf + .030, ez + .010), (.128, .010, ez + .012), (.122, .040, ez - .006)], [.0030, .0028, .0026, .0030])
    f0 = union(mirror(union(rim, arm, k=.002)), br, k=.002); f = lambda p: f0(p / F(s)) * F(s)
    c.parts.append(Part('glasses', f, np.array([-.16, -.17, -.05]) * s, np.array([.16, .07, .06]) * s, .0019 * s, 900, flatc(col), c.W.rigid('Head'), smooth=.8, metal=metal, atlas=atlas, mat=mat, obj=obj, uv='smart', origin=c.Oh, density=.6))
def buttons(f, pts, r=.0065, t=.0025):
    L = []
    for x, z in pts: y = fronty(f, x, z); L.append(ellipsoid((x, y - .001, z), (r, t * 1.6, r)))
    return union(*L)

# =============================================================== ZOE
def zoe():
    c = Ctx(); sk = (.80, .56, .43); bl = (.84, .34, .32); K = (.055, .055, .065); TEAL = hexc('#19a3a0'); INK = hexc('#101218')
    trousers(c, (.10, .10, .115), 'jeans', hip=(.138, .108), thigh=.071, knee=.052, ankle=.046, bot=.13, amp=.0028, tris=4200, dens=.8)
    sneakers(c, (.075, .075, .085), sole=(.085, .085, .095), accent=TEAL, lace=TEAL, hi=.045, w=1.04, tris=5000)
    # tee
    tee = loft(np.array([.86, .93, 1.02, 1.12, 1.20, 1.27, 1.33, 1.375]), np.array([.139, .137, .128, .134, .138, .124, .086, .066]), np.array([.106, .104, .098, .108, .108, .092, .072, .064]), cys=np.array([.006, .006, .006, .004, .008, .012, .016, .014]), power=2.15)
    teef = sub(tee, tube([(0, -.004, 1.352), (0, -.012, 1.43)], [.058, .072]), k=.006); tf_ = c.torsofolds(.0030, zc=(.93, 1.02), seed=9); tee1 = displaced(teef, tf_); MO = art.load('moon')
    def teecol(p, n):
        r = np.tile(A((.80, .80, .82)), (len(p), 1)) * (1 + .03 * fbm(p, 150, 2, 3))[:, None]; a, rgb = art.sample(MO, p[:, 0] / .125 + .5, (p[:, 2] - 1.115) / .125 + .5); return r + (np.array(TEAL, F) * .8 - r) * (a * (p[:, 1] < 0))[:, None]
    # jacket
    prof = [(.905, .146, .118, .006), (.94, .150, .122, .006), (.975, .172, .140, .004), (1.05, .176, .142, .004), (1.14, .176, .136, .006), (1.22, .170, .124, .010), (1.29, .140, .106, .014), (1.335, .096, .086, .016), (1.372, .078, .076, .014)]; A_end = c.L1 + c.L2 - .012; cw = .046
    def gapw(p): z = p[:, 2]; return np.abs(p[:, 0] + .004 * np.sin(z * 30)) - (.034 + .030 * smoothstep(1.02, 1.33, z) + .012 * smoothstep(1.0, .90, z))
    zipd = lambda p: gapw(p)
    def extra(f1, f):
        inner = offset(tee1, .0045); g = lambda p: smax(f1(p), -smax(inner(p) * 1.0, -9 + 0 * p[:, 0], .001), .003)
        # cut the opening through the front
        cut = lambda p: np.maximum(gapw(p), p[:, 1] + .02)
        hem = shell(f, lambda p: np.abs(p[:, 2] - .930) - .026, .002, .006); cf = shell(f, lambda p: np.abs(c.arm(p)[0] - (A_end - cw / 2)) - cw / 2, .0015, .006)
        body = union(g, hem, cf, k=.003); body = sub(body, inner, k=.002) if False else body
        col_ = torus((0, .012, 1.362), .074, .0155, rx(-14), 1.0); body = union(body, lambda p: smax(col_(p), -(norm((p - A((0, .012, 1.362))) * A((1, 1, .0))) - .066), .004), k=.010)
        def zf(p): return smax(smax(np.abs(f1(p)) - .0055, np.abs(gapw(p)) - .0055, .002), p[:, 1] + .02, .002)
        r = lambda p: smax(body(p), -cut(p).astype(F), .006); return union(r, zf, k=.002)
    ST = art.load('star')
    def det(p):
        t, th, d, sd = c.arm(p); z = p[:, 2]; ang = np.arctan2(p[:, 0], -p[:, 1]); arm = d < .085; cuff = arm & (t > A_end - cw); hem = (z < .956) & ~(arm & (t > .1)); colr = (z > 1.340) & (np.abs(p[:, 0]) < .1)
        r = ribs(th * .040, .0058) * cuff + ribs(ang * .150, .0058) * hem + ribs(ang * .080, .0052) * colr; g = np.abs(gapw(p)); fr = p[:, 1] < 0; r = r + .0012 * np.sin(z * 2 * np.pi / .0042) * (g < .0042) * fr - .0009 * bump(g, .0085, .0012) * fr
        sh = t + .012 * np.sin(th); r = r + (seam(sh - .014) + stitch(sh - .014, th * .06)) * (arm & (t < .1) & (t > -.06)); pk = np.abs((np.abs(p[:, 0]) - .112) - .55 * (z - 1.03)); r = r + seam(pk, .0016, .0018) * (np.abs(z - 1.03) < .045) * fr * (~arm); return r + .00010 * noise(p, 1100, 1)
    def col(p, n):
        t, th, d, sd = c.arm(p); z = p[:, 2]; arm = d < .085; r = np.tile(A(K), (len(p), 1)) * (1 + .06 * fbm(p, 40, 3, 5))[:, None]; cu = arm & (t > A_end - cw); hem = (z < .956) & ~(arm & (t > .1)); colr = (z > 1.340) & (np.abs(p[:, 0]) < .1)
        r = blend(r, (.045, .045, .055), (cu | hem | colr) * 1.0); st_ = (np.abs(t - (A_end - .024)) < .0045) & arm | (np.abs(z - .930) < .0045) & ~(arm & (t > .1)); r = blend(r, TEAL, st_ * .95)
        g = np.abs(gapw(p)); r = blend(r, (.62, .62, .64), (g < .0036) * (p[:, 1] < 0)); r = blend(r, TEAL, (tee1(p) < .0070) * (z < 1.33) * (g > .006) * .9)
        a, rgb = art.sample(ST, .5 + (p[:, 1] - .010) / .050, (t - .145) / -.050 + .5); r = blend(r, TEAL, a * arm * (sd > 0) * (np.sin(th) < .4) * (d > .03)); return r
    def smf(p, n):
        t, th, d, sd = c.arm(p); z = p[:, 2]; rb = ((d < .085) & (t > A_end - cw)) | ((z < .956) & ~((d < .085) & (t > .1))) | ((z > 1.340) & (np.abs(p[:, 0]) < .1)); return np.where(rb, .22, .62)
    jk = top(c, 'jacket', K, prof, (.060, .070, .070, .068, .062, .044), z=(.905, 1.372), arm_end=A_end, disp=det, colf=col, extra=extra, tris=11000, folds=.0048, armfold=(1.2, 1.2, .75), smooth=smf, neckhole=(.062, 1.372), tz=(1.0, 1.10), arm_r=.080, recess=.006, power=2.25)
    c.parts.append(Part('tee', tee1, (-.16, -.14, .83), (.16, .14, 1.42), .0055, 2400, teecol, lambda p: c.W.body(p, arms=False), smooth=.2, disp=lambda p: tf_(p) * .3 + (seam(p[:, 2] - .872, .001, .0009)), hide=(lambda p: jk(p) + .004,), hidd=.001))
    hands(c, sk, bl, nails=TEAL, arm_len=.075, scale=.94, tris=4800)
    H = Head(skin=sk, blush=bl, lips=(.62, .22, .30), lid=(.60, .38, .36), makeup=(.16, .22, .26), lash=1.0, hair=(.05, .24, .25), browc=(.11, .085, .08), iris=(.16, .34, .26), jaw=((0, -.022, -.043), (.093, .091, .088)), chin=(0, -.082, -.110, .024), nose=.88, bridge=.8, neck=.045,
        brow=(.0042, .0056, .0026), brow_arch=.010, brow_tilt=.007, brow_z=.046, up=35, tilt=6, eye_r=.0355, lip=1.12, mw=.032, neutral=dict(smile=.14, lidup=-.10, brow_up=.0), blush_k=.9)
    hr = Hair(H, 7); hr.cap([(0, 34), (40, 32), (56, 22), (70, 2), (80, -14), (100, -20), (120, -30), (140, -36), (180, -40)], .016)
    zend = lambda az: -.112 + .012 * np.cos(np.radians(az))
    curtain(hr, [62, 78, 94, 112, 130, 148, 166, 184, 202, 220, 238, 254, 270, 286, 298], zend, r=.0225, curl=-.022, jit=.0025, bot=.009)
    for az in (72, 104, 140, 175, 210, 246, 280): curtain(hr, [az], lambda a: -.075, r=.018, lift=(.13, .27), curl=-.016, bot=.003)
    for i, az in enumerate(np.linspace(-56, 56, 11)):       # blunt fringe
        hr.add([(az * .5, 78, .15), (az * .85, 58, .23), (az, 38, .21), (az * 1.02, 15 - 3 * np.cos(np.radians(az * 1.5)), .155)], [.013, .019, .0185, .009])
    for i, az in enumerate(np.linspace(-80, 80, 6)): hr.add([(az + 180, 72, .10), (az * 1.0, 82, .19), (az, 60, .235), (az, 44, .20)], [.012, .020, .020, .006])
    hairpart(c, H, hr, (.030, .30, .32), (.12, .62, .60), tris=9000, cell=.0036, strands=64, density=.72, smooth=.58, k=.006, groove=.0008)
    head(c, H, tris=11500, hide=headhide(c, hr.sdf(.006, .012)))
    ear = mirror(torus((.123, .012, -.052), .013, .0020, rz(20) @ ry(90))); s = c.hs; c.parts.append(Part('earrings', lambda p: ear(p / F(s)) * F(s), np.array([-.15, -.02, -.08]) * s, np.array([.15, .05, -.02]) * s, .0016, 300, flatc((.80, .80, .82)), c.W.rigid('Head'), smooth=.85, metal=1.0, atlas='head', mat='skin', obj='Head', origin=c.Oh, density=.5)); return c

# =============================================================== NELL
def nell():
    c = Ctx(); sk = (.90, .69, .58); bl = (.92, .42, .38); Y = hexc('#e9b52c'); YD = hexc('#c98f1c'); W_ = (.95, .93, .87); REDS = (.66, .11, .13); AU = (.36, .125, .055)
    bare_legs(c, sk, bl, sock=(.95, .94, .92), sock_z=.185); dress_shoes(c, (.60, .07, .09), strap=True, heel=.012, open_=1, sole=(.12, .05, .05))
    prof = [(.560, .232, .205, .012), (.60, .226, .200, .012), (.70, .205, .180, .010), (.82, .178, .150, .010), (.92, .146, .118, .008), (.985, .122, .096, .006), (1.05, .126, .101, .004), (1.14, .136, .112, .002), (1.21, .137, .108, .008), (1.28, .124, .092, .013), (1.335, .086, .070, .016), (1.372, .068, .062, .014)]
    A_end = .150
    def pleat(p): ang = np.arctan2(p[:, 0], -(p[:, 1] - .01)); return .0115 * smoothstep(.95, .60, p[:, 2]) * np.sin(ang * 15 + .5 * np.sin(ang * 3)) * smoothstep(.02, .08, np.hypot(p[:, 0], p[:, 1]))
    def sashd(p):
        fr = p[:, 1] < .012; a = p[:, 0] * np.where(fr, 1.0, 1.0); q = (p[:, 2] - 1.135) * .755 + a * .655     # from his right shoulder... runs right shoulder -> left hip
        return q
    def collar(p): rad = np.hypot(p[:, 0], (p[:, 1] - .004)); gap = -(np.abs(p[:, 0]) - .30 * np.maximum(1.345 - p[:, 2], 0) - .003); return np.maximum(np.maximum(rad - (.108 + .010 * np.cos(np.arctan2(p[:, 0], -p[:, 1]) * 2)), 1.262 - p[:, 2]), np.where(p[:, 1] < 0, gap, -9))
    sash_f = [None]
    def extra(f1, f):
        g = lambda p: f1(p) - pleat(p); belt = shell(f, lambda p: np.abs(p[:, 2] - .985) - .016, .0045, .004); col_ = shell(f, collar, .0062, .006); cfb = shell(f, lambda p: np.abs(c.arm(p)[0] - (A_end - .009)) - .010, -.004, .004)
        # puff the sleeves
        def puff(p): t, th, d, sd = c.arm(p); return .017 * np.exp(-((t - .070) / .050) ** 2) * (d < .12) * (1 + .22 * np.sin(th * 11))
        return union(lambda p: g(p) - puff(p), belt, col_, k=.0025)
    def det(p):
        t, th, d, sd = c.arm(p); z = p[:, 2]; ang = np.arctan2(p[:, 0], -p[:, 1]); arm = (d < .09) & (t > .02); r = -.0009 * bump(z, .580, .0012) + seam(collar(p) + .005, .0011, .0009) * (collar(p) < .001) + stitch(np.abs(z - .985) - .010, ang * .13, 0) * (np.abs(z - .985) < .016)
        return r + .0014 * np.sin(th * 34) * arm * np.exp(-((t - A_end + .02) / .016) ** 2) + .0011 * np.sin(ang * 55) * np.exp(-((z - .955) / .022) ** 2) + .00012 * noise(p, 1000, 1)
    def col(p, n):
        z = p[:, 2]; r = np.tile(A(Y), (len(p), 1)) * (1 + .05 * fbm(p, 90, 3, 2))[:, None]
        # tiny daisies
        q = np.stack([np.arctan2(p[:, 0], -p[:, 1]) * (.15), z], 1) / .034; i = np.floor(q); jx = np.sin(i[:, 0] * 12.9 + i[:, 1] * 78.2) * .22; jy = np.sin(i[:, 0] * 39.3 + i[:, 1] * 11.1) * .22; dx, dy = q[:, 0] - i[:, 0] - .5 - jx, q[:, 1] - i[:, 1] - .5 - jy; rr = np.hypot(dx, dy); an = np.arctan2(dy, dx)
        m = smoothstep(.02, -.02, rr - .150 * (.75 + .25 * np.cos(an * 5))); arm = c.arm(p)[2] < .062; r = blend(r, W_, m * .85 * ~arm); r = blend(r, YD, (rr < .052) * ~arm * 1.0)
        r = blend(r, W_, smoothstep(.001, -.001, collar(p))); r = blend(r, W_, (np.abs(z - .985) < .0165) * 1.0); r = blend(r, YD, (z < .582) * .5); return r
    df = top(c, 'dress', Y, prof, (.052, .060, .058, .056, .050, .046), z=(.560, 1.372), arm_end=A_end, disp=det, colf=col, extra=extra, tris=9500, folds=.0022, armfold=(0, .2, .3), smooth=.30, neckhole=(.054, 1.372), tz=(.95, 1.04), arm_r=.062, recess=.010, power=2.05, skirt=1.0, shoulder=.095, cell=.0062, k=.035)
    ws = lambda p: c.W.body(p, arms=False, legs=False)
    # sash: raised satin band wrapped round the torso, right shoulder to left hip
    SA, SV = art.load('sash'), art.load('seven'); base = c.torso_base
    env = lambda p: np.minimum(base(p), df(p))
    sreg = lambda p: np.maximum(np.maximum(np.abs(sashd(p)) - .033, np.where(c.arm(p)[2] < .064, c.arm(p)[0] - .01, -9)), np.maximum(p[:, 2] - 1.335, .90 - p[:, 2]))
    sash = lambda p: smax(smax(env(p) - .0095, -(env(p) + .005), .0015), sreg(p).astype(F), .003)
    along = lambda p: -p[:, 0] * .755 + (p[:, 2] - 1.135) * .655 * 1.0
    def scol(p, n):
        q = sashd(p); r = np.tile(A((.94, .92, .88)), (len(p), 1)); r = blend(r, REDS, (np.abs(np.abs(q) - .0275) < .0018) * 1.0); fr = p[:, 1] < 0; a_ = along(p)
        a, rgb = art.sample(SA, .5 - (a_ - .0) / .44, q / .052 + .5); r = r + (rgb - r) * (a * fr)[:, None] * 0 if False else r; ds = np.hypot(a_ + .010, q); m = fr * smoothstep(.0265, .0250, ds); r = blend(r, REDS, m); r = blend(r, W_, fr * smoothstep(.0235, .0225, ds)); a, rgb = art.sample(SV, (-(a_ + .010) * .655 * 0 + (p[:, 0] - x7)) / .044 + .5, (p[:, 2] - z7) / .044 + .5); return r + (rgb - r) * (a * m)[:, None]
    # centre of the number disc: along = -.010, q = 0
    a7 = -.010; x7 = -a7 * .755; z7 = 1.135 + a7 * .655
    c.parts.append(Part('sash', sash, (-.20, -.17, .86), (.20, .17, 1.37), .0045, 2600, scol, ws, smooth=.55, disp=lambda p: .0006 * noise(p * A([20, 20, 60]), 1.0, 4), uv='fb', density=1.25, hide=(env,), hidd=.0025))
    # daffodil brooch on her left chest
    bx, bz = .078, 1.222; by = fronty(lambda p: np.minimum(df(p), sash(p)), bx, bz) - .004; nrmb = unit([.35, -1, .18]); u = unit(np.cross(nrmb, [0, 0, 1])); v = np.cross(u, nrmb); Rb = np.stack([u, v, nrmb], 1); pet = []
    for i in range(6): a = i * np.pi / 3 + .2; d_ = u * np.cos(a) + v * np.sin(a); pet.append(ellipsoid(np.array([bx, by, bz]) + d_ * .0165, (.0145, .0085, .0032), np.stack([d_, np.cross(nrmb, d_), nrmb], 1) @ ry(-14)))
    pets = union(*pet, k=.002); ce = np.array([bx, by, bz]); trum = sub(tube([ce, ce + nrmb * .010, ce + nrmb * .018], [.0062, .0070, .0098]), tube([ce + nrmb * .010, ce + nrmb * .026], [.0040, .0085]), k=.001); lf = tube([ce - v * .010, ce - v * .026 + u * .006, ce - v * .036 + u * .016], [.0030, .0048, .0012]); br = union(pets, trum, lf, k=.0015)
    def bcol(p, n): r = np.tile(A((.98, .84, .22)), (len(p), 1)); r = blend(r, (.96, .50, .08), smoothstep(.0006, -.0004, trum(p))); return blend(r, (.25, .48, .18), smoothstep(.0006, -.0004, lf(p)))
    c.parts.append(Part('brooch', br, ce - .05, ce + .05, .0014, 1300, bcol, c.W.rigid('UpperChest'), smooth=.60, uv='smart', density=2.0))
    arms = tube([c.S + c.a * .10, c.E, c.H], [.040, .034, .027]); af = mirror(arms); c.parts.append(Part('arms', af, (-.45, -.10, .85), (.45, .10, 1.32), .005, 1500, lambda p, n: blend(np.tile(A(sk), (len(p), 1)), bl, .30 * np.exp(-(norm(np.abs(p) * A([1, 0, 1]) - A(c.E) * A([1, 0, 1])) / .035) ** 2)), lambda p: c.W.body(p, arm_r=.05), smooth=.40, atlas='head', mat='skin', hide=(lambda p: df(p) + .006,), density=.8))
    hands(c, sk, bl, arm_len=.03, scale=.92, nails=(.93, .60, .58), tris=4600)
    H = Head(skin=sk, blush=bl, lips=(.80, .33, .33), lid=(.86, .56, .47), lash=.55, freckles=1.0, hair=AU, browc=(.30, .13, .07), iris=(.22, .40, .52), jaw=((0, -.022, -.043), (.095, .092, .088)), chin=(0, -.082, -.111, .024), cheek=(.052, -.068, -.044, .039), nose=.84, nose_up=1.2, bridge=.7, neck=.044,
        brow=(.0040, .0052, .0026), brow_arch=.009, brow_tilt=.0, brow_z=.047, up=38, low=-29, eye_r=.0360, lip=1.0, mw=.030, neutral=dict(smile=.26, brow_up=.12), blush_k=1.25, tilt=3)
    hr = Hair(H, 3); hr.cap([(0, 44), (40, 42), (56, 30), (72, 8), (82, -8), (96, -8), (116, -20), (140, -34), (180, -38)], .012)
    curtain(hr, [100, 116, 132, 148, 164, 180, 196, 212, 228, 244, 260], lambda a: -.205 + .02 * np.cos(np.radians(a)), r=.0225, wave=.011, curl=.010, jit=.004, lift=(.10, .19)); curtain(hr, [108, 140, 172, 204, 236], lambda a: -.170, r=.018, wave=.013, curl=.016, jit=.004, lift=(.12, .26))
    curtain(hr, [84, -84], lambda a: -.150, r=.017, wave=.012, curl=.004, jit=.002, lift=(.09, .14))
    for s_ in (1, -1):                                     # curtain fringe, parted in the middle
        for a0, e1, r_ in ((14, 26, 1), (30, 14, 1.05), (46, 4, .95), (62, -6, .85)): hr.add([(s_ * 3, 74, .13), (s_ * a0 * .55, 60, .21), (s_ * a0, 40, .22), (s_ * (a0 + 13), e1, .15)], [.012, .019 * r_, .018 * r_, .003])
        for a0 in (40, 70, 100): hr.add([(s_ * 6, 80, .12), (s_ * a0 * .8, 66, .18), (s_ * a0, 44, .185), (s_ * (a0 + 8), 24, .15)], [.012, .021, .021, .010])
    hairpart(c, H, hr, AU, (.72, .33, .15), tris=9500, cell=.0038, strands=62, density=.66, smooth=.55, groove=.0009)
    s = c.hs; hb_ = torus(H.k['cran'][0], .1375, .0085, ry(90) @ rx(0) @ rz(0), 1.0); hbR = rx(-12); hf0 = torus(np.array([0, .014, .042]), .1330, .0080, hbR @ rx(90), 1.02); band = lambda p: smax(hf0(p / F(s)) * F(s), (-.005 * s - p[:, 2]), .006)
    c.parts.append(Part('headband', band, np.array([-.17, -.06, -.02]) * s, np.array([.17, .12, .21]) * s, .003, 700, flatc((.93, .90, .84)), c.W.rigid('Head'), smooth=.5, atlas='head', mat='hair', obj='Head', origin=c.Oh, density=.6))
    head(c, H, tris=11500, hide=headhide(c, hr.sdf(.007, .012))); return c

# =============================================================== RICKY VALENTINE
def suit(c, col, prof, lapel, shirt, tie, A_end=None, sl=(.066, .072, .066, .060, .053, .044), z0=.80, folds=.0028, smooth=.6, tris=10500, btn=(.85, .68, .28), coat=False, closed=1.02, name='jacket', pockets=.90, armfold=(1.0, .8, .3), tieon=True, power=2.35, square=None, vtop=.052, mat='cloth', obj='Body', lapw=.046, tie_pat=None, tz=(.98,), density=1.0, vy=None, cell=.0056, lap_smooth=None, arm_r=.076, skirt=0.0, open_=0.0):
    "tailored jacket/coat with V opening, lapels, shirt, tie; returns the jacket sdf"
    A_end = A_end or c.L1 + c.L2 - .008; zt = 1.352
    def vw(p): u = np.clip((p[:, 2] - closed) / (zt - closed), 0, 1); return vtop * u ** .85          # half width of the V
    def vgap(p): below = open_ * smoothstep(closed, closed - .06, p[:, 2]); return np.where(p[:, 2] > closed, vw(p), below)
    def lap(p):                                                                                           # lapel region: band outside the V
        x = np.abs(p[:, 0]); v = vw(p); w = lapw * smoothstep(closed - .01, closed + .12, p[:, 2]) * (1 - .25 * smoothstep(1.27, 1.33, p[:, 2])); notch = .018 - np.abs((p[:, 2] - 1.262) + .55 * (x - v - w * .75)) * 1.0; d = np.maximum(np.maximum(x - v - w, v - x), np.maximum(closed - p[:, 2], p[:, 1] - .03)); return np.maximum(d, np.where(x > v + w * .55, notch * .55, -9))
    shl = [None]
    def extra(f1, f):
        shl[0] = lambda p: f1(p) + .0075
        cut = lambda p: np.maximum(np.maximum(np.abs(p[:, 0]) - vgap(p), p[:, 1] + .01), z0 - .1 - p[:, 2]).astype(F)
        g = lambda p: smax(f1(p), -smax(cut(p), -(f1(p) + .012), .002), .004); lp = shell(f1, lap, .0055, .004); parts = [g, lp]
        colr = torus((0, .022, 1.348), .074, .0125, rx(-24), 1.02); cl = lambda p: smax(colr(p), -(p[:, 1] + .034), .008); parts.append(cl)
        if pockets: parts.append(shell(f1, lambda p: np.maximum(np.maximum(np.abs(np.abs(p[:, 0]) - .098) - .040, np.abs(p[:, 2] - pockets) - .012), p[:, 1] + .02), .0042, .003))
        r = union(*parts, k=.003); zz = [closed - .028, closed - .085] if not coat else [closed - .03, closed - .11, closed - .19]
        B_ = buttons(r, [(.010 + (open_ * 1.2), z) for z in zz], .0085, .003); shl.append(B_); return union(r, B_, k=.0008)
    def det(p):
        t, th, d, sd = c.arm(p); z = p[:, 2]; x = np.abs(p[:, 0]); fr = p[:, 1] < 0; arm = d < .078; L = lap(p); r = seam(L + .0045, .0009, .0006) * (L < .001); r = r + seam(p[:, 0] - .004 - open_, .0014, .0018) * fr * (z < closed) * ~arm + (seam(p[:, 0], .0012, .001) * ~fr * ~arm)
        sh = t + .014 * np.sin(th); r = r + seam(sh - .010, .0014, .0012) * arm * (t < .1) * (t > -.06); r = r + seam(x - .078, .0011, .0007) * fr * (z < 1.20) * ~arm; r = r + seam(t - A_end + .012, .0010, .0008) * arm * (t > .2); return r + .00010 * noise(p, 1200, 1)
    def cf(p, n):
        r = np.tile(A(col), (len(p), 1)) * (1 + .05 * fbm(p, 60, 3, 2))[:, None]; L = lap(p); r = blend(r, lapel, smoothstep(.0008, -.0008, L)); colr = np.abs(torus((0, .022, 1.348), .074, .0125, rx(-24), 1.02)(p)) < .003; r = blend(r, lapel, colr * (p[:, 1] < -.034 + .3) * (p[:, 2] > 1.335)); r = blend(r, btn, smoothstep(.0004, -.0006, shl[-1](p))); return r
    if smooth is None: smooth = .3
    smf = lambda p, n: np.where(lap(p) < 0, lap_smooth or smooth, smooth)
    j = top(c, name, col, prof, sl, z=(z0, 1.365), arm_end=A_end, disp=det, colf=cf, extra=extra, tris=tris, folds=folds, armfold=armfold, smooth=smf, neckhole=(.062, 1.368), tz=tz, arm_r=arm_r, power=power, mat=mat, obj=obj, k=.036, cell=cell, dens=density, skirt=skirt); jb = shl[0]
    ws = lambda p: c.W.body(p, arms=False, legs=bool(coat))
    # shirt + tie live inside the V
    shf = lambda p: smax(jb(p), np.maximum(np.abs(p[:, 0]) - vtop - .030, np.maximum(closed - .05 - p[:, 2] - open_ * 9, p[:, 1] - .03)).astype(F), .004); colr = torus((0, .008, 1.366), .0635, .0125, rx(-10), 1.0); colr = sub(colr, lambda p: (norm((p - A((0, .008, 1.366))) * A((1, 1, 0))) - .056), k=.003); wedge = lambda p: np.maximum(np.abs(p[:, 0]) - .55 * (1.385 - p[:, 2]) * 1.0 - .002, p[:, 1] + .02); colr = sub(colr, wedge, k=.004)
    sf = union(shf, colr, k=.004)
    c.parts.append(Part('shirt', sf, (-.12, -.18, .80 if open_ else closed - .07), (.12, .11, 1.40), .0042, 1700, plain(shirt, .02), ws, smooth=.28, disp=lambda p: (seam(np.abs(p[:, 0]) - .012, .0010, .0007) * (np.abs(p[:, 0]) < .02) if not tieon else 0 * p[:, 0]) + .0008 * noise(p * A([8, 8, 30]), 1.0, 9), mat=mat, obj=obj, hide=(lambda p: j(p) + .003,)))
    if tieon:
        zs = [1.345, 1.325, 1.24, 1.12, closed - .02]; wd = [.017, .012, .019, .027, .029]; W2 = interp(np.array(zs[::-1]), np.array(wd[::-1])); treg = lambda p: np.maximum(np.maximum(np.abs(p[:, 0]) - W2(p[:, 2]), np.maximum(p[:, 2] - 1.350, closed - .03 - p[:, 2])), p[:, 1] + .01)
        ts = shell(shf, treg, .0085, .006); kn = fronty(shf, 0, 1.332); knot = ellipsoid((0, kn - .004, 1.334), (.0185, .0135, .0165)); ts = union(ts, knot, k=.003)
        c.parts.append(Part('tie', ts, (-.05, -.19, closed - .05), (.05, -.03, 1.37), .0034, 900, tie_pat or plain(tie, .03), ws, smooth=.5, mat=mat, obj=obj, disp=lambda p: .0005 * np.sin((p[:, 0] + p[:, 2]) * 2 * np.pi / .004) + seam(p[:, 2] - 1.318, .0018, .0016), hide=(lambda p: j(p) + .003,)))
    if square is not None:
        px, pz = .088, 1.175; py = fronty(j, px, pz); q = np.array([px, py, pz]); sq = union(ellipsoid(q + [-.010, 0, .008], (.008, .005, .020), ry(-14)), ellipsoid(q + [.004, -.001, .010], (.009, .005, .022), ry(8)), ellipsoid(q + [.016, .001, .006], (.007, .005, .017), ry(22)), k=.003); sq = inter(sq, plane((0, 0, pz - .004), (0, 0, -1)), k=.001)
        c.parts.append(Part('pocketsq', sq, q - .045, q + .045, .0025, 260, plain(square, .02), c.W.rigid('UpperChest'), smooth=.5, mat=mat, obj=obj, uv='smart'))
    return j
def ricky():
    c = Ctx(); sk = (.86, .575, .41); bl = (.86, .33, .25); PL = hexc('#5b1a5e'); GOLD = (.86, .62, .20); BK = (.05, .035, .06)
    trousers(c, tuple(np.array(PL) * .92), 'chino', hip=(.150, .116), thigh=.080, knee=.066, ankle=.064, bot=.055, amp=.0025, smooth=.58, tris=4200, dens=.8); dress_shoes(c, (.92, .90, .86), two=BK, smooth=.85, heel=.006)
    prof = [(.790, .166, .134, .010), (.84, .168, .136, .010), (.92, .160, .130, .008), (1.00, .152, .124, .006), (1.10, .168, .130, .006), (1.20, .182, .130, .010), (1.27, .172, .114, .014), (1.31, .132, .096, .016), (1.345, .086, .080, .016), (1.375, .072, .072, .014)]
    def tp(p, n): u = np.mod((p[:, 0] + p[:, 2]) / .022, 1); return np.where((u < .45)[:, None], A(GOLD), A((.55, .08, .12))).astype(F)
    j = suit(c, PL, prof, GOLD, (.95, .93, .90), GOLD, tie_pat=tp, square=GOLD, lapw=.052, smooth=.66, lap_smooth=.70, z0=.79, folds=.0026, sl=(.072, .080, .070, .062, .054, .046), arm_r=.080)
    cuffs = tube([c.H - c.b * .022, c.H + c.b * .006], [.037, .036]); c.parts.append(Part('cuffs', mirror(cuffs), (-.5, -.1, .8), (.5, .1, 1.1), .004, 500, plain((.95, .93, .90), .02), lambda p: c.W.body(p, arm_r=.08), smooth=.3, hide=(lambda p: j(p) + .003,)))
    hands(c, sk, bl, arm_len=.05, scale=1.04, tris=4800); 
    ring = torus(c.W.j('LeftRingProximal') + (c.W.j('LeftRingIntermediate') - c.W.j('LeftRingProximal')) * .40, .0150, .0030, c.M['LeftHand'][:3, :3] @ rz(3) @ ry(90)); c.parts.append(Part('ring', ring, c.W.j('LeftRingProximal') - .05, c.W.j('LeftRingProximal') + .06, .0017, 240, flatc(GOLD), c.W.rigid('LeftRingProximal'), smooth=.85, metal=1.0, atlas='head', mat='skin', uv='smart', density=.5))
    H = Head(skin=sk, blush=bl, lips=(.70, .33, .28), lid=(.76, .45, .35), hair=(.70, .56, .36), browc=(.42, .28, .15), iris=(.18, .42, .62), jaw=((0, -.026, -.050), (.106, .096, .096)), chin=(0, -.092, -.122, .034), cheek=(.056, -.070, -.046, .036), nose=1.12, neck=.056, wrinkle=1.0, teeth=(.985, .98, .965),
        brow=(.0056, .0074, .0042), brow_arch=.015, brow_tilt=.004, brow_z=.049, mw=.050, mh=.0085, mz=-.080, eye_r=.0325, up=29, low=-24, lip=.80, neutral=dict(smile=.80, open=.28, wide=.18, brow_up=.30, lidup=-.02, up=.45), blush_k=1.0, stubble=.0)
    hr = Hair(H, 9); hr.cap([(0, 47), (30, 46), (50, 38), (66, 14), (76, -10), (88, -10), (96, 12), (112, 12), (126, -10), (145, -30), (180, -36)], .011)
    for i, az in enumerate(np.linspace(-52, 52, 9)):       # pompadour swept up and back
        w = np.cos(np.radians(az)); hr.add([(az * .92, 44, .10), (az * .88, 52, .28 + .16 * w), (az * .74, 68, .36 + .17 * w), (az * .40 + (180 if abs(az) < 1 else 0), 86, .26 + .06 * w), (180 - az * .8, 60, .14)], [.016, .025, .025, .021, .008])
    for s_ in (1, -1):
        for e0 in (30, 18, 6): hr.add([(s_ * 60, e0 + 14, .09), (s_ * 84, e0 + 12, .125), (s_ * 116, e0 + 3, .13), (s_ * 150, e0 - 8, .10)], [.010, .017, .017, .008])
        for a0, e1 in ((128, -14), (150, -28), (171, -32)): hr.add([(s_ * a0, 60, .12), (s_ * a0, 30, .15), (s_ * a0, 0, .12), (s_ * a0, e1, .07)], [.014, .021, .020, .006])
    hairpart(c, H, hr, (.66, .50, .28), (.97, .88, .66), tris=7000, cell=.0038, strands=58, density=.7, smooth=.66, groove=.0008, crown=(180, 10)); head(c, H, tris=11500, hide=headhide(c, hr.sdf(.007, .012)))
    mic(c); return c
def mic(c, obj='Mic'):
    M = c.M['RightHand']; T = lambda x, y, z: (M @ np.array([-x, y, z, 1]))[:3]; a, b = T(.674, .085, 1.272), T(.674, -.075, 1.272); u = unit(b - a); h = b + u * .026
    body = tube([a, a + u * .05, b], [.0115, .0125, .0165]); hd = ellipsoid(h, (.026, .026, .026)); ring = torus(b + u * .006, .0215, .0036, np.stack([unit(np.cross(u, [.3, .5, .1])), np.cross(u, unit(np.cross(u, [.3, .5, .1]))), u], 1)); f = union(body, hd, ring, k=.002)
    def col(p, n): r = np.tile(A((.06, .06, .07)), (len(p), 1)); q = p - A(h); g = np.sin(q[:, 0] * 1900) * np.sin(q[:, 2] * 1900) * np.sin(q[:, 1] * 1900 + 1.5); r = blend(r, (.62, .62, .64), smoothstep(.001, -.001, hd(p)) * (.75 + .25 * np.sign(g))); return blend(r, (.88, .66, .24), smoothstep(.0008, -.0008, ring(p)))
    c.parts.append(Part('mic', f, np.minimum(a, h) - .05, np.maximum(a, h) + .05, .003, 1100, col, c.W.rigid('RightHand'), smooth=.6, metal=lambda p, n: (np.minimum(hd(p), ring(p)) < .0008) * .9, atlas='head', mat='skin', obj=obj, uv='smart', density=.8))

# =============================================================== CROWD (cloth_a = top, cloth_b = bottom; near-white textures tinted by the material)
def cheads(c, sk, bl, hair, **kw):
    return Head(skin=sk, blush=bl, hair=hair, **kw)
CA, CB = 'cloth_a', 'cloth_b'; WH = (.90, .90, .90)
def tint(c, a, b): c.matinfo = dict(cloth_a=dict(tint=a), cloth_b=dict(tint=b))
def crowd_head(c, H, hr, col, col2=None, tris=2600, k=.007, ht=2400, **kw):
    if hr: hairpart(c, H, hr, col, col2, tris=ht, cell=.0048, atlas='body', mat='hair', obj='Body', k=k, density=.6, **kw)
    head(c, H, objn='Body', atlas='body', mats=('skin', 'detail', 'hair'), tris=tris, cell=.0034, hide=headhide(c, hr.sdf(k, .012)) if hr else (), simple=True, dens=1.35)
def crowd_hands(c, sk, bl, **kw): hands(c, sk, bl, tris=1700, cell=.0042, atlas='body', mat='skin', density=.9, **kw)
def knit(p, a=.0008): return a * np.sin(p[:, 2] * 2 * np.pi / .008) * np.sin((p[:, 0] + p[:, 1]) * 2 * np.pi / .006)
def short_hair(hr, n=10, lift=.15, el=(30, 6, -30), r=1.0, side=1):
    for i, az in enumerate(np.linspace(-66, 66, 9)): hr.add([(side * 150 + az * .2, 76, .10), (az * .9 + side * 6, 72, lift + .03), (az + side * 8, 50, lift + .06), (az + side * 12, el[0] + 4 * np.cos(i * 2.), lift * .7)], [.013, .020 * r, .020 * r, .008])
    for s_ in (1, -1):
        for a0, e1 in ((78, 0), (94, 12), (110, 10), (126, -12), (142, -24), (158, -30), (174, -33)): hr.add([(s_ * (a0 + 12), 62, .09), (s_ * a0, 40, lift - .01), (s_ * a0, 16, lift - .03), (s_ * a0, e1, .06)], [.012, .019 * r, .018 * r, .005])
CAPL = [(0, 42), (35, 42), (55, 32), (70, 8), (80, -8), (90, -8), (96, 13), (112, 14), (124, -8), (140, -28), (180, -34)]
def crowd_a():
    "stocky man, polo + chinos"
    c = Ctx(); sk = (.86, .62, .49); bl = (.86, .38, .31); hc = (.30, .19, .10); trousers(c, WH, 'chino', hip=(.160, .132), thigh=.088, knee=.070, ankle=.062, bot=.075, tris=1700, mat=CB, belt=(.30, .20, .13), top=.945, belly=.006); dress_shoes(c, (.33, .21, .13), smooth=.5, tris=900, mat='detail')
    prof = [(.850, .168, .146, -.004), (.90, .176, .158, -.008), (.98, .178, .162, -.010), (1.08, .174, .146, -.002), (1.18, .172, .132, .008), (1.26, .156, .114, .014), (1.33, .100, .084, .016), (1.372, .078, .070, .014)]
    def extra(f1, f): r = torus((0, .006, 1.352), .072, .013, rx(-16), 1.0); r = sub(r, box((0, -.09, 1.35), (.010, .05, .05), .004, ry(0)), k=.008); pl = shell(f1, lambda p: np.maximum(np.maximum(np.abs(p[:, 0]) - .017, 1.235 - p[:, 2]), p[:, 1]), .003); return union(f1, r, pl, k=.004)
    def det(p): t, th, d, sd = c.arm(p); arm = d < .09; return knit(p, .0004) + ribs(th * .06, .006) * arm * (np.abs(t - .165) < .014) + seam(t - .150) * arm + seam(np.abs(p[:, 0]) - .012, .001, .0008) * (p[:, 1] < 0) * (p[:, 2] > 1.24) + seam(p[:, 2] - .868)
    def col(p, n): r = plain(WH, .03)(p, n); return blend(r, (.55, .55, .55), (np.abs(p[:, 2] - 1.10) < .030) * .75 + (np.abs(p[:, 2] - 1.045) < .006) * .75)
    j = top(c, 'top', WH, prof, (.064, .074, .072, .070, .068, .066), z=(.85, 1.372), arm_end=.180, disp=det, colf=col, extra=extra, tris=3400, folds=.0032, armfold=(0, .3, .6), smooth=.2, mat=CA, arm_r=.080, cell=.0068, neckhole=(.060, 1.372), tz=(.90, 1.02)); forearm(c, sk, bl, (.052, .043, .032), lambda p: j(p) + .006)
    crowd_hands(c, sk, bl, scale=1.05, arm_len=.03); H = cheads(c, sk, bl, hc, jaw=((0, -.026, -.052), (.108, .096, .096)), chin=(0, -.084, -.118, .034), cheek=(.058, -.066, -.048, .040), nose=1.1, neck=.060, stubble=.7, neutral=dict(smile=.35), tilt=0)
    hr = Hair(H, 2); hr.cap(CAPL, .011); short_hair(hr, lift=.13); crowd_head(c, H, hr, hc); tint(c, (.18, .42, .62), (.66, .56, .42)); return c
def forearm(c, sk, bl, r, hidef, atlas='body', mat='skin', tris=800, t0=.10):
    a = mirror(tube([c.S + c.a * t0 * c.sc, c.E, c.H], np.array(r) * c.sc)); s = c.sc
    c.parts.append(Part('arms', a, np.array([-.46, -.12, .82]) * s, np.array([.46, .12, 1.34]) * s, .006 * s, tris, flatc(sk), lambda p: c.W.body(p, arm_r=.06), smooth=.4, atlas=atlas, mat=mat, hide=(hidef,), density=.6))
def skirt(c, prof, col, tris=1700, mat=CB, disp=None, colf=None, name='skirt', smooth=.25, pleats=0, hide=(), cell=.0066, amp=.010):
    s = c.sc; pr = np.array(sorted(prof), float); f = loft(pr[:, 0] * s, pr[:, 1] * s, pr[:, 2] * s, cys=pr[:, 3] * s, power=2.05, k=.010 * s); z0 = pr[0, 0]
    f = sub(f, loft(np.array([z0 - .05, z0 + .03]) * s, np.array([1, 1.]) * (pr[0, 1] - .012) * s, np.array([1, 1.]) * (pr[0, 2] - .012) * s, cys=np.array([1, 1.]) * pr[0, 3] * s), k=.003 * s)
    f1 = (lambda p: f(p) - amp * s * smoothstep(pr[-1, 0] * s, z0 * s, p[:, 2]) * np.sin(np.arctan2(p[:, 0], -p[:, 1]) * pleats)) if pleats else f
    c.parts.append(Part(name, f1, np.array([-pr[:, 1].max() - .03, -pr[:, 2].max() - .04, z0 - .02]) * s, np.array([pr[:, 1].max() + .03, pr[:, 2].max() + .05, pr[-1, 0] + .02]) * s, cell * s, tris, colf or plain(col), lambda p: c.W.body(p, arms=False, skirt=1.0), smooth=smooth, disp=disp or (lambda p: seam(p[:, 2] / s - z0 - .02) * s), mat=mat, hide=hide)); return f1
def crowd_b():
    "woman, cardigan + A-line skirt, bob"
    c = Ctx(); sk = (.55, .35, .24); bl = (.62, .26, .20); hc = (.075, .045, .035); bare_legs(c, sk, bl, tris=900); dress_shoes(c, (.16, .12, .12), heel=.014, open_=1, tris=900, mat='detail')
    sk_ = skirt(c, [(.52, .200, .172, .010), (.70, .180, .152, .010), (.86, .158, .134, .010), (.95, .134, .110, .008), (.985, .128, .104, .006)], WH, pleats=9)
    prof = [(.905, .152, .128, .008), (.95, .146, .120, .006), (1.02, .136, .110, .004), (1.12, .144, .124, -.002), (1.20, .142, .114, .006), (1.27, .128, .096, .013), (1.335, .086, .072, .016), (1.372, .066, .060, .014)]
    def gap(p): return np.abs(p[:, 0]) - (.012 + .050 * smoothstep(1.10, 1.34, p[:, 2]) + .020 * smoothstep(1.0, .90, p[:, 2]))
    bt = [None]
    def extra(f1, f):
        g = lambda p: smax(f1(p), -smax(np.maximum(gap(p), p[:, 1] + .01).astype(F), -(f1(p) + .009), .002), .004); bt[0] = buttons(f1, [(.026, z) for z in (.96, 1.01, 1.06)], .0068, .0025); return union(g, bt[0], k=.001)
    def det(p): t, th, d, sd = c.arm(p); arm = d < .075; return knit(p, .0007) + ribs(th * .04, .006) * arm * (t > c.L1 + c.L2 - .05) + ribs(p[:, 0] + p[:, 1], .007) * (p[:, 2] < .94) * ~arm + seam(gap(p) - .012, .0012, .001) * (p[:, 1] < 0)
    def col(p, n): r = plain(WH, .04)(p, n); inn = (gap(p) < -.001) & (p[:, 1] < 0); r = blend(r, (.42, .42, .42), inn * .85); return blend(r, (.35, .30, .25), smoothstep(.0005, -.0005, bt[0](p)))
    top(c, 'top', WH, prof, (.054, .060, .056, .052, .047, .042), z=(.905, 1.372), arm_end=c.L1 + c.L2 - .01, disp=det, colf=col, extra=extra, tris=3400, mat=CA, folds=.0028, cell=.0066, neckhole=(.052, 1.372), arm_r=.066, tz=(.95, 1.06)); crowd_hands(c, sk, bl, scale=.92, arm_len=.03)
    H = cheads(c, sk, bl, hc, lips=(.50, .16, .18), lid=(.44, .25, .19), iris=(.16, .09, .05), nose=.95, nose_w=1.25, lash=.6, lip=1.25, neck=.045, jaw=((0, -.022, -.044), (.094, .091, .088)), chin=(0, -.082, -.110, .025), brow=(.0042, .0054, .0028), brow_arch=.010, neutral=dict(smile=.4))
    hr = Hair(H, 4); hr.cap([(0, 40), (45, 36), (62, 18), (78, -10), (100, -20), (140, -36), (180, -40)], .016); curtain(hr, [84, 104, 124, 144, 164, 184, 204, 224, 244, 262, 278], lambda a: -.095, r=.0235, wave=.010, curl=-.010)
    for i, az in enumerate(np.linspace(-60, 70, 8)): hr.add([(-20 + az * .3, 80, .12), (az * .8, 64, .23), (az, 44, .22), (az + 14, 24, .15)], [.013, .021, .021, .006])
    crowd_head(c, H, hr, hc, (.26, .15, .10)); tint(c, (.72, .30, .36), (.22, .24, .34)); return c
def crowd_c():
    "tall lean man, windbreaker + jeans, curly hair, moustache"
    c = Ctx(); sk = (.42, .265, .18); bl = (.50, .20, .15); hc = (.045, .032, .028); trousers(c, WH, 'jeans', hip=(.142, .110), thigh=.076, knee=.062, ankle=.058, tris=1700, mat=CB); sneakers(c, (.86, .86, .86), accent=(.25, .30, .42), tris=1300, mat='detail')
    A_end = c.L1 + c.L2 - .012; prof = [(.845, .150, .122, .008), (.89, .164, .134, .006), (.98, .164, .132, .006), (1.10, .164, .130, .008), (1.21, .166, .122, .012), (1.285, .142, .104, .016), (1.335, .092, .084, .016), (1.385, .078, .076, .012)]
    def extra(f1, f): zp = lambda p: smax(smax(np.abs(f1(p)) - .003, np.abs(p[:, 0]) - .0055, .001), p[:, 1], .001); r = torus((0, .008, 1.372), .068, .016, rx(-12), 1.0); return union(f1, zp, r, k=.004)
    def det(p): t, th, d, sd = c.arm(p); arm = d < .09; z = p[:, 2]; return ribs(th * .04, .006) * arm * (t > A_end - .035) + ribs(np.arctan2(p[:, 0], -p[:, 1]) * .15, .0062) * (z < .885) * ~arm + seam(z - 1.17, .0014, .0014) * ~arm + .0009 * np.sin(z * 2 * np.pi / .0044) * (np.abs(p[:, 0]) < .0045) * (p[:, 1] < 0) + seam(np.abs(np.abs(p[:, 0]) - .105 - .4 * (z - .98)), .0014, .0014) * (np.abs(z - .98) < .045) * (p[:, 1] < 0) * ~arm
    def col(p, n): t, th, d, sd = c.arm(p); r = plain(WH, .04, 50)(p, n); arm = d < .085; yoke = (p[:, 2] > 1.17) & (~arm | (t < .02)); r = blend(r, (.36, .36, .36), yoke * 1.0); r = blend(r, (.99, .99, .99), (np.abs(p[:, 2] - 1.160) < .010) * ~arm); return blend(r, (.36, .36, .36), arm * (np.abs(np.sin(th - .3)) < .16) * (np.cos(th - .3) > 0) * (t > .02) * 0)
    top(c, 'top', WH, prof, (.060, .068, .066, .062, .056, .042), z=(.845, 1.385), arm_end=A_end, disp=det, colf=col, extra=extra, tris=3600, mat=CA, folds=.0044, armfold=(1.2, 1.2, .6), cell=.0068, neckhole=(.058, 1.385), arm_r=.076, smooth=.45, tz=(.91, 1.03)); crowd_hands(c, sk, bl, arm_len=.05)
    H = cheads(c, sk, bl, hc, lips=(.36, .17, .15), lid=(.33, .20, .14), iris=(.12, .07, .04), nose=1.05, nose_w=1.3, lip=1.25, jaw=((0, -.024, -.050), (.096, .092, .098)), chin=(0, -.084, -.120, .028), brow=(.0060, .0072, .0040), neutral=dict(smile=.25)); hr = Hair(H, 6); hr.cap(CAPL, .020); g = hr.g
    for i in range(70):                                      # tight curls as little balls
        y = 1 - 1.18 * (i + .5) / 70; az = i * 137.5 % 360 - 180; el = np.degrees(np.arcsin(np.clip(y, -1, 1))); lim = np.interp(abs(az), [q[0] for q in CAPL], [q[1] for q in CAPL])
        if el < lim + 2: continue
        P_ = hr.P(az, el, .20 + g.normal(0, .02)); hr.cl.append(sphere(P_, .0225 + g.uniform(-.003, .003)))
    H.k['browc'] = hc; crowd_head(c, H, hr, hc, (.17, .12, .10), k=.010, groove=.0016); mustache(c, H, hc); tint(c, (.16, .46, .36), (.24, .32, .48)); return c
def mustache(c, H, col, w=.030, r=.0070, drop=.010, atlas='body', mat='hair', obj='Body'):
    s = c.hs * c.sc; z = H.k['mz'] + .0225; f_ = H.outer; P = [(0, H.surf(0, z, f_) - .001, z + .001), (w * .5, H.surf(w * .5, z - .002, f_) - .001, z - .001), (w * 1.08, H.surf(w * 1.08, z - drop, f_) - .0005, z - drop)]; m = mirror(tube(P, [r * .85, r, r * .35])); f = lambda p: m(p / F(s)) * F(s)
    c.parts.append(Part('mustache', f, np.array([-.06, -.16, z - .035]) * s, np.array([.06, -.06, z + .02]) * s, .002 * s, 420, plain(col, .1, 200), c.W.rigid('Head'), smooth=.3, disp=lambda p: .0006 * np.sin((np.abs(p[:, 0]) * .8 + p[:, 2] * .5) * 2 * np.pi / .003), atlas=atlas, mat=mat, obj=obj, origin=c.Oh, density=.8, rig=lambda p, k, **a: H.rig((p / F(s)).astype(F), 'skin', **a) * F(s), rigk='skin'))
def crowd_d():
    "young woman, sweatshirt + leggings, ponytail"
    c = Ctx(); sk = (.90, .70, .56); bl = (.90, .44, .38); hc = (.05, .038, .04); trousers(c, WH, 'plain', hip=(.140, .112), thigh=.069, knee=.050, ankle=.040, bot=.115, amp=.0012, tris=1600, mat=CB, smooth=.35); sneakers(c, (.90, .88, .88), accent=(.86, .45, .55), tris=1300, mat='detail', w=.95)
    A_end = c.L1 + c.L2 - .02; prof = [(.860, .142, .116, .008), (.90, .160, .132, .006), (.98, .160, .130, .004), (1.10, .156, .128, .000), (1.20, .152, .116, .008), (1.275, .132, .098, .014), (1.33, .090, .076, .016), (1.368, .070, .064, .014)]; ST = art.load('star')
    def det(p): t, th, d, sd = c.arm(p); arm = d < .08; z = p[:, 2]; return ribs(th * .04, .006) * arm * (t > A_end - .04) + ribs(np.arctan2(p[:, 0], -p[:, 1]) * .14, .0062) * (z < .895) * ~arm + seam(z - .896) * ~arm + seam(t - A_end + .042) * arm + ribs(np.arctan2(p[:, 0], -p[:, 1]) * .08, .0055) * (z > 1.335) * ~arm
    def col(p, n): r = plain(WH, .04, 160)(p, n); a, rgb = art.sample(ST, p[:, 0] / .13 + .5, (p[:, 2] - 1.10) / .13 + .5); t, th, d, sd = c.arm(p); r = blend(r, (.34, .34, .34), a * (p[:, 1] < 0) * 1.0); return blend(r, (.34, .34, .34), (d < .08) * (np.abs(t - .20) < .012) + (d < .08) * (np.abs(t - .235) < .012))
    top(c, 'top', WH, prof, (.058, .064, .062, .058, .052, .038), z=(.86, 1.368), arm_end=A_end, disp=det, colf=col, tris=3400, mat=CA, folds=.0042, armfold=(1.1, 1.2, .5), cell=.0066, neckhole=(.052, 1.368), arm_r=.070, tz=(.93, 1.05)); crowd_hands(c, sk, bl, scale=.90, arm_len=.05)
    H = cheads(c, sk, bl, hc, lips=(.82, .40, .40), lid=(.84, .58, .47), iris=(.13, .08, .05), nose=.82, bridge=.55, lash=.7, neck=.044, up=31, low=-26, tilt=7, jaw=((0, -.022, -.043), (.097, .092, .086)), chin=(0, -.080, -.108, .024), brow=(.0040, .0050, .0026), neutral=dict(smile=.45)); hr = Hair(H, 8); hr.cap([(0, 42), (40, 40), (58, 26), (74, 4), (84, -10), (98, 6), (116, 6), (130, -14), (180, -34)], .013)
    for az in np.linspace(-170, 180, 22): e = np.interp(abs(az), [0, 60, 90, 130, 180], [40, 28, 10, -8, -26]); hr.add([(az, e, .07), (az + (180 - abs(az)) * .10 * np.sign(az), (e + 40) / 2 + 6, .14), (180 + az * .15, 46, .16)], [.009, .019, .016])
    b0 = hr.P(180, 46, .20); hr.raw([b0, b0 + [0, .055, .012], b0 + [.004, .080, -.050], b0 + [0, .070, -.120], b0 + [-.004, .078, -.185]], [.017, .034, .036, .028, .004]); hr.raw([b0, b0 + [.012, .050, .0], b0 + [.024, .078, -.075], b0 + [.018, .060, -.150]], [.014, .022, .024, .004])
    for s_ in (1, -1): hr.add([(s_ * 22, 64, .14), (s_ * 50, 38, .19), (s_ * 66, 10, .15), (s_ * 70, -14, .12)], [.010, .014, .012, .003])
    crowd_head(c, H, hr, hc, (.22, .16, .16)); sc_ = c.hs; tr = torus(b0 + [0, .014, .002], .0185, .0085, rx(-72)); c.parts.append(Part('scrunchie', lambda p: tr(p / F(sc_)) * F(sc_), (b0 + [0, .014, 0] - .06) * sc_, (b0 + [0, .014, 0] + .06) * sc_, .003, 260, flatc((.86, .40, .52)), c.W.rigid('Head'), smooth=.4, mat='detail', origin=c.Oh, uv='smart', density=.6)); tint(c, (.80, .74, .84), (.20, .20, .26)); return c
def crowd_e():
    "old man, buttoned cardigan over shirt, glasses, bald crown"
    c = Ctx(); sk = (.89, .67, .56); bl = (.89, .42, .36); hc = (.80, .79, .77); trousers(c, WH, 'chino', hip=(.152, .124), thigh=.082, knee=.068, ankle=.062, bot=.065, tris=1700, mat=CB); dress_shoes(c, (.22, .14, .09), smooth=.6, tris=900, mat='detail')
    prof = [(.835, .158, .138, -.002), (.90, .164, .146, -.006), (.98, .164, .148, -.008), (1.08, .160, .134, .000), (1.18, .158, .124, .010), (1.265, .142, .106, .018), (1.33, .092, .080, .020), (1.368, .072, .068, .016)]
    j = suit(c, WH, prof, (.62, .62, .62), (.93, .92, .88), (.48, .16, .14), z0=.835, closed=1.10, smooth=.18, sl=(.060, .068, .064, .060, .054, .044), btn=(.30, .22, .15), lapw=.014, vtop=.046, tris=3600, mat=CA, pockets=.905, folds=.0036, arm_r=.074, cell=.0066); fix_mats(c, dict(shirt='detail', tie='detail')); knitify(c)
    crowd_hands(c, sk, bl, arm_len=.05); H = cheads(c, sk, bl, hc, wrinkle=1.0, lid=(.80, .52, .44), nose=1.2, ear=1.18, iris=(.30, .42, .52), brow=(.0062, .0076, .0050), up=27, low=-24, jaw=((0, -.024, -.050), (.100, .094, .094)), chin=(0, -.086, -.118, .029), neutral=dict(smile=.45, lidup=.02), neck=.050); hr = Hair(H, 5); hr.cap([(0, 95), (60, 95), (72, 30), (80, 2), (92, 8), (104, 18), (114, 14), (126, -8), (145, -28), (180, -34)], .010)
    base = hr.capf; hr.capf = lambda p: smax(base(p), (p[:, 2] - .085), .010)
    for s_ in (1, -1):
        for a0, e0, e1 in ((84, 26, 14), (100, 28, 18), (118, 26, 2), (136, 24, -14), (154, 22, -26), (172, 20, -30)): hr.add([(s_ * (a0 - 8), e0, .09), (s_ * a0, (e0 + e1) / 2, .16), (s_ * (a0 + 8), e1, .08)], [.010, .019, .006])
    crowd_head(c, H, hr, hc, (.95, .94, .92)); glasses(c, H, (.20, .14, .10), atlas='body', mat='detail', obj='Body'); mustache(c, H, hc, r=.0082); tint(c, (.46, .34, .26), (.40, .40, .38)); return c
def fix_mats(c, m):
    for P in c.parts:
        if P.name in m: P.mat = m[P.name]
def knitify(c, a=.0008):
    for P in c.parts:
        if P.name in ('top', 'jacket'): P.disp = (lambda p, d=P.disp: d(p) + knit(p, a)); P.name = 'top'
def crowd_f():
    "round older lady, blouse + slacks, permed hair, glasses, pearls"
    c = Ctx(); sk = (.80, .57, .45); bl = (.84, .36, .32); hc = (.52, .44, .42); trousers(c, WH, 'chino', hip=(.172, .150), thigh=.092, knee=.072, ankle=.064, bot=.075, tris=1700, mat=CB); dress_shoes(c, (.45, .34, .30), heel=.010, tris=900, mat='detail')
    prof = [(.840, .184, .160, .002), (.90, .186, .164, -.002), (.98, .176, .152, -.004), (1.05, .170, .148, -.008), (1.13, .172, .152, -.014), (1.20, .162, .130, .000), (1.27, .138, .104, .014), (1.33, .090, .078, .018), (1.368, .070, .066, .014)]
    def extra(f1, f): co = shell(f1, lambda p: np.maximum(np.maximum(np.hypot(p[:, 0], p[:, 1] - .006) - .108, 1.275 - p[:, 2]), np.where(p[:, 1] < 0, .30 * np.maximum(1.345 - p[:, 2], 0) - np.abs(p[:, 0]), -9)), .0055, .006); return union(f1, co, buttons(f1, [(0, z) for z in (1.24, 1.16, 1.08, 1.00, .92)], .0060, .0025), k=.002)
    def col(p, n):
        r = plain(WH, .03)(p, n); q = np.stack([np.arctan2(p[:, 0], -p[:, 1]) * .17, p[:, 2]], 1) / .042; q[:, 0] += .5 * (np.floor(q[:, 1]) % 2); i = np.floor(q); dx, dy = q[:, 0] - i[:, 0] - .5, q[:, 1] - i[:, 1] - .5; rr = np.hypot(dx, dy); an = np.arctan2(dy, dx); r = blend(r, (.50, .50, .50), smoothstep(.03, -.03, rr - .24 * (.7 + .3 * np.cos(an * 4))) * .8); return blend(r, (.99, .99, .99), rr < .07)
    det = lambda p: seam(p[:, 0] - .012, .001, .0009) * (p[:, 1] < 0) * (c.arm(p)[2] > .08) + ribs(c.arm(p)[1] * .05, .012) * .8 * (c.arm(p)[2] < .09) * (np.abs(c.arm(p)[0] - .30) < .02)
    j = top(c, 'top', WH, prof, (.062, .072, .070, .068, .064, .056), z=(.84, 1.368), arm_end=.330, disp=det, colf=col, extra=extra, tris=3500, mat=CA, folds=.0034, cell=.0068, neckhole=(.054, 1.368), arm_r=.078, tz=(.92, 1.02)); forearm(c, sk, bl, (.050, .044, .032), lambda p: j(p) + .006); crowd_hands(c, sk, bl, scale=.98, arm_len=.03, nails=(.72, .20, .24))
    H = cheads(c, sk, bl, hc, wrinkle=.7, lips=(.72, .22, .26), lash=.4, nose=1.0, iris=(.25, .20, .12), cheek=(.056, -.066, -.050, .042), jaw=((0, -.024, -.050), (.108, .096, .092)), chin=(0, -.080, -.114, .030), brow=(.0036, .0046, .0024), brow_arch=.013, neck=.052, neutral=dict(smile=.55), up=30); hr = Hair(H, 11); hr.cap([(0, 40), (45, 36), (62, 18), (78, -10), (100, -12), (140, -30), (180, -36)], .022); g = hr.g
    for i in range(90):
        y = 1 - 1.52 * (i + .5) / 90; az = i * 137.5 % 360 - 180; el = np.degrees(np.arcsin(np.clip(y, -1, 1))); lim = np.interp(abs(az), [0, 45, 62, 78, 100, 140, 180], [36, 32, 14, -14, -18, -34, -40])
        if el < lim: continue
        q = hr.P(az, el, .24 + g.normal(0, .015)); hr.cl.append(torus(q, .017, .0125, rz(g.uniform(0, 360)) @ rx(g.uniform(0, 90))))
    crowd_head(c, H, hr, hc, (.80, .74, .71), k=.008, groove=.0012, ht=3000); glasses(c, H, (.62, .20, .28), r=.031, atlas='body', mat='detail', obj='Body')
    pe = [np.array([.074 * np.sin(a), .006 - .078 * np.cos(a), 1.352 - .020 * np.cos(a) - .012]) for a in np.linspace(-1.9, 1.9, 21)]; pf = union(*[sphere(q, .0068) for q in pe]); c.parts.append(Part('pearls', pf, (-.10, -.11, 1.28), (.10, .06, 1.40), .0026, 900, flatc((.94, .91, .86)), c.W.rigid('UpperChest'), smooth=.85, mat='detail', uv='smart', density=.4)); tint(c, (.86, .52, .30), (.34, .28, .40)); return c
KS = .70
def crowd_kid_a():
    "boy ~8: tee, shorts, cap"
    c = Ctx(sc=KS, headsc=1.38); sk = (.70, .46, .33); bl = (.76, .30, .24); hc = (.09, .055, .04); s = c.sc; bare_legs(c, sk, bl, sock=(.92, .92, .92), sock_z=.20, tris=900, top_=.76); sneakers(c, (.80, .22, .20), accent=(.95, .95, .92), tris=1300, mat='detail', w=1.10, L=.98)
    trousers(c, WH, 'chino', hip=(.156, .130), thigh=.092, knee=.088, ankle=.086, bot=.50, tris=1500, mat=CB, amp=.003)
    prof = [(.835, .172, .146, .004), (.90, .170, .146, .000), (1.00, .162, .140, .000), (1.12, .156, .130, .004), (1.21, .150, .118, .010), (1.28, .132, .100, .014), (1.33, .092, .078, .016), (1.365, .074, .066, .014)]; ST = art.load('star')
    def col(p, n): q = p / F(s); r = plain(WH, .03)(p, n); a, rgb = art.sample(ST, q[:, 0] / .16 + .5, (q[:, 2] - 1.08) / .16 + .5); r = blend(r, (.98, .84, .30) if 0 else (.36, .36, .36), a * (p[:, 1] < 0)); t, th, d, sd = c.arm(p); return blend(r, (.36, .36, .36), (d < .10 * s) * (t > .125 * s) * (t < .16 * s))
    j = top(c, 'top', WH, prof, (.062, .072, .074, .076, .078, .078), z=(.835, 1.365), arm_end=.170, disp=lambda p: seam(p[:, 2] / s - .855) + ribs(np.arctan2(p[:, 0], -p[:, 1]) * .08, .006) * (p[:, 2] > 1.335 * s), colf=col, tris=2600, mat=CA, folds=.0036, armfold=(0, .3, .8), cell=.0074, neckhole=(.058, 1.365), arm_r=.080, tz=(.90, 1.03)); forearm(c, sk, bl, (.046, .040, .033), lambda p: j(p) + .004)
    crowd_hands(c, sk, bl, scale=1.04, arm_len=.03); H = kidhead(c, sk, bl, hc, iris=(.20, .12, .06)); hr = Hair(H, 5); hr.cap(CAPL, .012); short_hair(hr, lift=.12, el=(26, 4, -30)); 
    crowd_head(c, H, hr, hc); k = c.hs * s; c0, r0 = [np.array(x, float) for x in H.k['cran']]
    dome = ellipsoid(c0 + [0, .004, .010], r0 * 1.17 + .004, rx(-10)); dome = sub(inter(dome, plane(c0 + [0, 0, .030], rx(-10) @ np.array([0, 0, -1.])), k=.006), ellipsoid(c0 + [0, .004, .004], r0 * 1.10, rx(-10)), k=.003); bc = c0 + [0, -.150, .055]
    brim = inter(ellipsoid(bc, (.098, .098, .016), rx(12)), lambda p: -ellipsoid(bc + [0, .0, -.012], (.11, .11, .013), rx(12))(p), k=.004); brim = inter(brim, lambda p: p[:, 1] - F(c0[1] - .085), k=.004); cap = union(dome, brim, sphere(c0 + [0, -.005 + .02, r0[2] * 1.17 + .014], .009), k=.006); cf = lambda p: cap(p / F(k)) * F(k)
    def capc(p, n): q = p / F(k); r = np.tile(A((.20, .36, .62)), (len(p), 1)); return blend(r, (.90, .88, .84), (np.abs(q[:, 0]) < .055) * (q[:, 1] < -.05) * (q[:, 2] > .085) * smoothstep(.0, .002, q[:, 2] - .085 - 0 * q[:, 0]) * (brim(q) > .003))
    c.parts.append(Part('cap', cf, np.array([-.19, -.30, .0]) * k, np.array([.19, .20, .24]) * k, .0040 * k, 1500, capc, c.W.rigid('Head'), smooth=.25, disp=lambda p: seam(np.sin(np.arctan2(p[:, 0], p[:, 1] - c0[1] * k) * 3) * .02, .0010, .0008) * (p[:, 2] > .08 * k), mat='detail', origin=c.Oh, uv='smart', density=.6))
    for P in c.parts:
        if P.name == 'hair': P.hide = (lambda p, o=A(c.Oh): cf(p - o) - .001, lambda p, o=A(c.Oh): dome_in(c0, r0, k)(p - o))
    tint(c, (.88, .56, .20), (.30, .36, .30)); return c
def dome_in(c0, r0, k): e = ellipsoid(c0 + [0, .004, .008], r0 * 1.12, rx(-10)); pl = plane(c0 + [0, 0, .034], rx(-10) @ np.array([0, 0, -1.])); return lambda p: np.maximum(e(p / F(k)), pl(p / F(k))) * F(k)
def kidhead(c, sk, bl, hc, **kw):
    k = dict(jaw=((0, -.018, -.036), (.106, .100, .082)), chin=(0, -.078, -.098, .022), cheek=(.058, -.066, -.044, .042), nose=.74, nose_up=1.4, bridge=.4, eye_r=.0395, eye_z=-.012, eye_x=.048, up=38, low=-30, mz=-.076, mw=.027, neck=.038, brow=(.0042, .0052, .0028), brow_z=.040, neutral=dict(smile=.5, brow_up=.15), blush_k=1.3, iris_r=30., pupil_r=15.); k.update(kw); return cheads(c, sk, bl, hc, **k)
def crowd_kid_b():
    "girl ~7: tee + dungaree dress, pigtails"
    c = Ctx(sc=KS * .96, headsc=1.40); sk = (.92, .72, .60); bl = (.93, .45, .40); hc = (.66, .42, .20); s = c.sc; bare_legs(c, sk, bl, sock=(.90, .62, .68), sock_z=.24, tris=900, top_=.78); dress_shoes(c, (.55, .10, .16), strap=True, open_=1, tris=900, mat='detail', w=1.08)
    prof = [(.90, .150, .128, .002), (1.00, .146, .126, .000), (1.12, .146, .122, .004), (1.21, .144, .112, .010), (1.28, .128, .096, .014), (1.33, .090, .076, .016), (1.365, .070, .064, .014)]
    def col(p, n): r = plain(WH, .03)(p, n); return blend(r, (.45, .45, .45), (np.mod(p[:, 2] / s + .004 * np.sin(p[:, 0] * 50), .034) < .013) * .85)
    j = top(c, 'top', WH, prof, (.060, .070, .074, .070, .062, .056), z=(.90, 1.365), arm_end=.165, colf=col, tris=2300, mat=CA, folds=.003, armfold=(0, .3, .8), cell=.0074, neckhole=(.054, 1.365), arm_r=.078, disp=lambda p: ribs(np.arctan2(p[:, 0], -p[:, 1]) * .08, .006) * (p[:, 2] > 1.335 * s)); forearm(c, sk, bl, (.044, .038, .031), lambda p: j(p) + .004); crowd_hands(c, sk, bl, scale=1.0, arm_len=.03)
    dr = [(.56, .226, .200, .006), (.70, .200, .176, .004), (.85, .176, .152, .002), (.96, .158, .134, .000), (1.04, .154, .132, -.002), (1.10, .155, .131, .000)]; pd = np.array(dr)
    bs = c.torso_base; bib = lambda p: smax(smax(bs(p) - .0085 * s, -(bs(p) + .002), .002), np.maximum(np.maximum(np.where(p[:, 1] < .01 * s, np.abs(p[:, 0]) - .082 * s, 9), 1.03 * s - p[:, 2]), p[:, 2] - 1.215 * s).astype(F), .005)
    strp = lambda p: smax(smax(bs(p) - .0075 * s, -(bs(p) + .002), .002), np.maximum(np.maximum(np.abs(np.abs(p[:, 0]) - (.066 * s - .25 * np.maximum(1.20 * s - p[:, 2], 0) * (p[:, 1] > 0))) - .016 * s, 1.05 * s - p[:, 2]), np.where(p[:, 1] < 0, 1.18 * s - p[:, 2], -9)).astype(F), .004)
    f = skirt(c, dr, WH, pleats=8, name='skirt', tris=2400, amp=.008, cell=.0072); P = c.parts[-1]; bt = buttons(lambda p: np.minimum(bib(p), strp(p)), [(x * s, 1.195 * s) for x in (-.064, .064)], .0095 * s, .003); P.f = union(f, bib, strp, bt, k=.004); P.hi = np.array([.26, .27, 1.40]) * s; P.lo = np.array([-.26, -.27, .54]) * s
    P.disp = lambda p: seam(p[:, 2] / s - .585) + stitch(p[:, 2] / s - .59, np.arctan2(p[:, 0], p[:, 1]) * .2, 0) * 1.3 + .00025 * np.sin((p[:, 0] + p[:, 2]) * 2600); P.color = lambda p, n: blend(plain(WH, .08, 300)(p, n), (.80, .68, .40), smoothstep(.0005, -.0005, bt(p)))
    P.weights = lambda p: c.W.body(p, arms=False, skirt=1.0)
    H = kidhead(c, sk, bl, hc, iris=(.22, .44, .50), lash=.5, freckles=.8, lips=(.85, .42, .40)); hr = Hair(H, 8); hr.cap([(0, 44), (40, 40), (58, 26), (74, 4), (84, -8), (98, 6), (116, 6), (130, -14), (180, -34)], .013)
    for s_ in (1, -1):
        for i, a0 in enumerate((8, 26, 44, 62, 80, 100, 122, 146, 170)): e = np.interp(a0, [0, 60, 90, 130, 180], [38, 26, 10, -8, -26]); hr.add([(s_ * 2, 78 if a0 < 90 else 40, .10) if a0 < 60 else (s_ * a0, e, .07), (s_ * a0, (e + 40) / 2 + 8, .15), (s_ * 104, 26, .15)], [.010, .020, .014])
        b0 = hr.P(s_ * 104, 26, .20); hr.raw([b0, b0 + [s_ * .036, .004, .016], b0 + [s_ * .062, .006, -.030], b0 + [s_ * .060, .004, -.090], b0 + [s_ * .074, -.004, -.130]], [.014, .028, .032, .024, .004])
    for az in (-34, -18, 0, 16, 32): hr.add([(az * .5, 72, .14), (az * .9, 52, .22), (az, 34, .20), (az + 4, 17, .14)], [.012, .019, .018, .006])
    crowd_head(c, H, hr, hc, (.95, .74, .42)); k = c.hs * s
    B_ = mirror(union(*[ellipsoid(hr.P(104, 26, .24) + np.array(o), r) for o, r in (((.010, -.016, .016), (.011, .012, .019)), ((.012, .020, .014), (.011, .012, .019)), ((.012, .002, .012), (.011, .009, .010)))], k=.003)); c.parts.append(Part('bows', lambda p: B_(p / F(k)) * F(k), np.array([-.20, -.06, .02]) * k, np.array([.20, .08, .15]) * k, .003 * k, 700, flatc((.86, .26, .40)), c.W.rigid('Head'), smooth=.5, mat='detail', origin=c.Oh, uv='smart', density=.5)); tint(c, (.94, .80, .84), (.28, .40, .62)); return c

# =============================================================== DETECTIVE, DOCTOR
def detective():
    c = Ctx(); sk = (.84, .60, .47); bl = (.84, .37, .30); TAN = hexc('#a98b62'); hc = (.34, .30, .27); trousers(c, (.17, .17, .20), 'chino', hip=(.150, .118), thigh=.080, knee=.066, ankle=.063, bot=.055, tris=2600); dress_shoes(c, (.13, .08, .06), smooth=.7, tris=1500)
    prof = [(.500, .214, .188, .014), (.60, .206, .180, .012), (.75, .190, .162, .010), (.88, .174, .146, .008), (.985, .158, .132, .004), (1.09, .172, .142, .002), (1.20, .180, .134, .010), (1.275, .164, .114, .016), (1.32, .116, .094, .018), (1.355, .086, .082, .018), (1.385, .076, .076, .014)]
    j = suit(c, TAN, prof, tuple(np.array(TAN) * .93), (.86, .87, .88), (.22, .27, .36), z0=.500, closed=1.075, coat=True, lapw=.062, vtop=.060, btn=(.24, .17, .11), smooth=.30, tris=8500, folds=.0045, tz=(.80, .93, 1.05), sl=(.070, .078, .072, .066, .061, .054), arm_r=.080, skirt=.9, pockets=.84, cell=.0062, open_=.010); P = c.parts[-3]
    f0, bs = P.f, c.torso_base; belt = shell(f0, lambda p: np.maximum(np.abs(p[:, 2] - .985 + .06 * np.maximum(np.abs(p[:, 0]) - 0, 0) * 0) - .019, -(c.arm(p)[2] - .085)), .0075, .004); by = fronty(belt, 0.012, .985); bk = sub(box((.012, by - .002, .985), (.026, .005, .025), .004), box((.012, by - .002, .985), (.015, .02, .014), .003), k=.001); tail = tube([(.040, by - .003, .985), (.062, fronty(f0, .062, .955) - .005, .955), (.066, fronty(f0, .066, .88) - .006, .87)], [.010, .011, .010]); ep = lambda p: smax(smax(f0(p) - .0065, -(f0(p) + .002), .002), np.maximum(np.maximum(np.abs(p[:, 1] - .012) - .016, .085 - np.abs(p[:, 0])), np.maximum(np.abs(p[:, 0]) - .165, 1.25 - p[:, 2])).astype(F), .003)
    P.f = union(f0, belt, bk, tail, ep, k=.002); col0, m0 = P.color, P.metal; P.color = lambda p, n: blend(blend(col0(p, n), tuple(np.array(TAN) * .86), smoothstep(.0015, 0, np.minimum(belt(p), ep(p)))), (.55, .42, .20), smoothstep(.0005, -.0005, bk(p))); P.metal = lambda p, n: (bk(p) < .0003) * .8
    hands(c, sk, bl, arm_len=.05, tris=2600, atlas='body', scale=1.03, cell=.0036); H = Head(skin=sk, blush=bl, hair=hc, browc=(.24, .20, .17), tired=.9, stubble=.9, wrinkle=1.2, nose=1.15, iris=(.28, .30, .26), jaw=((0, -.026, -.050), (.104, .096, .096)), chin=(0, -.088, -.120, .034), brow=(.0064, .0078, .0046), brow_z=.040, brow_arch=.005, brow_tilt=-.002, up=26, low=-24, neck=.058, neutral=dict(sad=.12, lidup=-.12, brow_down=.35)); hr = Hair(H, 4)
    hr.cap([(0, 50), (24, 50), (40, 58), (55, 38), (70, 8), (80, -8), (90, -8), (96, 13), (112, 14), (124, -8), (140, -28), (180, -34)], .010)
    for i, az in enumerate(np.linspace(-46, 46, 8)): hr.add([(az * .9, 52, .06), (az * .85, 62, .17), (az * .6, 80, .19), (180 - az * .7, 62, .12)], [.010, .019, .021, .010])
    for s_ in (1, -1):
        for a0, e1 in ((78, 0), (94, 14), (110, 12), (126, -12), (142, -24), (158, -30), (174, -33)): hr.add([(s_ * (a0 - 16), 52, .07), (s_ * (a0 - 4), 34, .12), (s_ * (a0 + 6), (30 + e1) / 2, .12), (s_ * (a0 + 12), e1, .05)], [.010, .017, .017, .005])
    hairpart(c, H, hr, hc, (.66, .62, .58), tris=4200, cell=.0042, atlas='body', obj='Head', density=.62, smooth=.4); head(c, H, atlas='body', tris=5500, cell=.0028, hide=headhide(c, hr.sdf(.007, .012)), dens=1.4); mustache(c, H, (.28, .24, .21), r=.0082, w=.033, atlas='body', obj='Head'); return c
def doctor():
    c = Ctx(); sk = (.47, .30, .205); bl = (.55, .22, .17); W_ = (.90, .905, .90); hc = (.07, .05, .045); TEALS = (.20, .46, .48); trousers(c, tuple(np.array(TEALS) * .9), 'plain', hip=(.144, .116), thigh=.076, knee=.064, ankle=.060, bot=.075, tris=2600); sneakers(c, (.90, .90, .90), sole=(.93, .93, .93), accent=(.55, .70, .72), tris=2600)
    prof = [(.560, .188, .160, .012), (.66, .184, .156, .012), (.80, .174, .148, .010), (.92, .158, .132, .008), (1.00, .146, .118, .006), (1.10, .152, .126, .000), (1.20, .154, .120, .008), (1.27, .140, .100, .014), (1.32, .100, .082, .018), (1.350, .080, .076, .016), (1.375, .070, .070, .014)]; BD = art.load('badge')
    j = suit(c, W_, prof, (.93, .935, .93), TEALS, TEALS, z0=.560, closed=.985, coat=True, lapw=.044, vtop=.056, btn=(.75, .75, .74), smooth=.26, tris=8000, folds=.0036, tz=(.80, .95), sl=(.060, .068, .063, .058, .053, .047), arm_r=.072, skirt=.7, pockets=.83, tieon=False, cell=.0060, open_=.022); P = [q for q in c.parts if q.name == 'jacket'][0]; col0 = P.color
    def col(p, n): r = col0(p, n); a, rgb = art.sample(BD, (p[:, 0] - .098) / .062 + .5, (p[:, 2] - 1.135) / .062 + .5); m = a * (p[:, 1] < 0) * (c.arm(p)[2] > .07); return r + (rgb - r) * m[:, None]
    P.color = col; both = lambda p: np.minimum(j(p), [q for q in c.parts if q.name == 'shirt'][0].f(p)); fy = lambda x, z: fronty(both, x, z)
    st_ = [(-.058, .055, 1.375), (-.076, .010, 1.372), (-.070, fy(-.070, 1.30) - .005, 1.300), (-.050, fy(-.050, 1.20) - .006, 1.200), (-.010, fy(-.010, 1.12) - .006, 1.120), (.040, fy(.040, 1.17) - .006, 1.170), (.068, fy(.068, 1.30) - .005, 1.300), (.076, .010, 1.372), (.058, .055, 1.375), (0, .078, 1.372)]; tb = tube(st_ + [st_[0]], [.0052] * 11, n=60); q0 = np.array([-.010, fy(-.010, 1.12) - .006, 1.120]); q1 = np.array([.006, fy(.006, 1.045) - .008, 1.045]); tb = union(tb, tube([q0, q1], [.0052, .0052]), k=.003); dk = ellipsoid(q1 + [0, -.004, -.012], (.021, .010, .021)); ste = union(tb, dk, k=.002)
    c.parts.append(Part('stethoscope', ste, (-.13, -.21, .99), (.13, .12, 1.42), .0026, 1500, lambda p, n: blend(np.tile(A((.11, .12, .14)), (len(p), 1)), (.75, .76, .78), smoothstep(.0006, -.0006, dk(p))), c.W.rigid('UpperChest'), smooth=lambda p, n: .55 + .3 * (dk(p) < 0), metal=lambda p, n: (dk(p) < 0) * .9, uv='smart', density=.6))
    hands(c, sk, bl, arm_len=.05, tris=2600, atlas='body', scale=.95, cell=.0036); H = Head(skin=sk, blush=bl, hair=hc, lips=(.46, .17, .17), lid=(.37, .22, .16), lash=.6, iris=(.14, .08, .05), nose=.98, nose_w=1.25, lip=1.2, neck=.046, jaw=((0, -.022, -.045), (.096, .092, .090)), chin=(0, -.083, -.112, .026), wrinkle=.35, brow=(.0042, .0054, .0028), brow_arch=.010, neutral=dict(smile=.22, sad=.10)); hr = Hair(H, 6)
    hr.cap([(0, 44), (40, 42), (58, 28), (74, 4), (84, -10), (98, 6), (116, 6), (130, -14), (180, -34)], .012)
    for az in np.linspace(-170, 180, 24): e = np.interp(abs(az), [0, 60, 90, 130, 180], [42, 28, 10, -8, -26]); hr.add([(az, e, .06), (az + (180 - abs(az)) * .10 * np.sign(az), (e + 34) / 2 + 6, .12), (180 + az * .12, 34, .14)], [.009, .019, .016])
    b0 = hr.P(180, 34, .30); g = hr.g
    for i in range(7): a = i * 2 * np.pi / 7; hr.raw([b0 + [.030 * np.cos(a + u), .008 + .012 * np.sin(u * 1.2), .030 * np.sin(a + u)] for u in (0, .7, 1.4, 2.1)], [.010, .017, .017, .008])
    hr.cl.append(sphere(b0, .030)); hairpart(c, H, hr, hc, (.26, .20, .18), tris=4600, cell=.0042, atlas='body', obj='Head', density=.62); head(c, H, atlas='body', tris=5500, cell=.0028, hide=headhide(c, hr.sdf(.007, .012)), dens=1.4); glasses(c, H, (.13, .10, .12), r=.0325, atlas='body', mat='hair', obj='Head', round_=.86); return c
