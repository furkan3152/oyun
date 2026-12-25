"""Head builder: skin with lids, lips, mouth cavity; eyes, brows, lashes, teeth, tongue; analytic face rig for blendshapes.
Head space = metres relative to O. The skin is modelled with the lips parted (M-face) and closed again by the rig, so that the
lip slit always has clean topology."""
from sdf import *
O = np.array([0, 0, 1.56])

DEF = dict(
    cran=((0, .018, .040), (.116, .128, .112)), jaw=((0, -.022, -.045), (.096, .092, .092)), jawk=.05,
    cheek=(.050, -.066, -.046, .036), chin=(.0, -.080, -.112, .028), nose=1.0, nose_w=1.0, nose_up=0.0, bridge=1.0,
    ear=1.0, eye_x=.0445, eye_z=.0, eye_r=.0345, eye_front=-.0995, up=34., low=-27., az=47., tilt=3., neck=.052, neck_y=.012,
    mw=.034, mz=-.080, mh=.0065, lip=1.0, brow=(.0052, .0068, .0035), brow_z=.044, brow_arch=.008, brow_tilt=0.0, brow_x=(.017, .074),
    skin=(.86, .60, .47), blush=(.86, .36, .30), lips=(.74, .36, .32), iris=(.23, .13, .06), lid=(.80, .50, .42), hair=(.16, .08, .04),
    tired=.0, freckles=0.0, stubble=0.0, makeup=None, lash=0.0, blush_k=1.0,
    neutral=dict(), wrinkle=0.0, belly=0)

class Head:
    def __init__(s, **kw):
        s.k = {**DEF, **kw}; k = s.k
        s.E = np.array([k['eye_x'], k['eye_front'] + k['eye_r'], k['eye_z']]); s.R = k['eye_r']
        c, r = k['cran']; s.cran = ellipsoid(c, r)
        ch = k['cheek']; cn = k['chin']
        base = union(s.cran, ellipsoid(*k['jaw']), k=k['jawk'])
        base = union(base, mirror(sphere(ch[:3], ch[3])), k=.045)
        base = union(base, ellipsoid(cn[:3], (cn[3] * 1.15, cn[3], cn[3] * .9)), k=.04)
        # soft eye sockets
        base = sub(base, mirror(ellipsoid((k['eye_x'], k['eye_front'] - .012, k['eye_z'] + .004), (.036, .020, .030))), k=.022)
        s.base = base
        nz = -.030 + .006 * k['nose_up']; n = k['nose']; yb = s.surf(0, .024); yt = s.surf(0, nz)
        nose = union(tube([(0, yb + .006, .030), (0, (yb + yt) / 2 + .001 - .008 * n * k['bridge'], 0.002), (0, yt - .017 * n, nz)], [.006, .0085 * n, .0135 * n]),
                     mirror(sphere((.0125 * n * k['nose_w'], yt - .004, nz - .003), .0085 * n)), k=.012)
        face = union(base, nose, k=.014)
        face = sub(face, mirror(ellipsoid((.0068 * n * k['nose_w'], yt - .011 * n, nz - .0125 * n), (.0032 * n, .0048 * n, .004 * n))), k=.004)
        s.nose_tip = np.array([0, yt - .017 * n, nz]); s.nostril = mirror(sphere((.0068 * n * k['nose_w'], yt - .011 * n, nz - .0112 * n), .0042 * n))
        # ears
        e = k['ear']; ER = rz(-14) @ rx(8)
        ear = union(ellipsoid((.115, .016, -.004), (.010, .021 * e, .031 * e), ER),
                    torus((.1195, .018, .002), .0205 * e, .0052 * e, ER @ ry(90) @ rz(0), .82), k=.008)
        ear = sub(ear, ellipsoid((.128, .012, .002), (.008, .010 * e, .017 * e), ER), k=.006)
        face = union(face, mirror(ear), k=.009)
        # lids
        lid = mirror(sphere(s.E, s.R + .0036))
        face = union(face, lid, k=.009)
        # lips
        w, z, h, L = k['mw'], k['mz'], k['mh'], k['lip']
        def at(x, dz, out): return (x, s.surf(x, z + dz) + out, z + dz)
        up = [at(-w * 1.04, 0, .002), at(-w * .55, h + .0032, .001), at(-w * .16, h + .0050, -.0005), at(0, h + .0036, 0), at(w * .16, h + .0050, -.0005), at(w * .55, h + .0032, .001), at(w * 1.04, 0, .002)]
        lo = [at(-w * 1.04, 0, .002), at(-w * .55, -h - .0036, .001), at(0, -h - .0052, -.001), at(w * .55, -h - .0036, .001), at(w * 1.04, 0, .002)]
        s.lipu = tube(up, np.array([.0022, .0050, .0060, .0054, .0060, .0050, .0022]) * L); s.lipl = tube(lo, np.array([.0022, .0062, .0078, .0062, .0022]) * L)
        s.lips = union(s.lipu, s.lipl)
        face = union(face, s.lips, k=.007)
        s.outer = face
        neck = tube([(0, k['neck_y'] + .022, -.29), (0, k['neck_y'] + .012, -.18), (0, k['neck_y'], -.09)], [k['neck'] * 1.12, k['neck'], k['neck'] * .96])
        face = union(face, neck, k=.022)
        ys = s.ys = s.surf(0, z)
        s.cavity = union(ellipsoid((0, ys + .048, z), (w * 1.02, .036, .021)), s.slot, k=.004)
        face = sub(face, s.cavity, k=.0035)
        s.skin = s.cut_eyes(face)

    def surf(s, x, z, f=None):
        "y of the front surface at (x, z)"
        f = f or s.base; y = np.linspace(-.2, .0, 401, dtype=F)
        d = f(np.stack([np.full_like(y, x), y, np.full_like(y, z)], 1)); i = np.argmax(d < 0)
        return float(y[i - 1] + (y[i] - y[i - 1]) * d[i - 1] / (d[i - 1] - d[i])) if i else -.1

    # ---- mouth
    def slot(s, p):
        k = s.k; w = k['mw']; u = np.clip(np.abs(p[:, 0]) / w, 0, 1.4)
        h = k['mh'] * (1 - u ** 2.2)
        return smax((np.abs(p[:, 2] - k['mz']) - h) * F(.93), p[:, 1] - F(s.ys + .05), .002)

    # ---- eyes: spherical coordinates of |x| side
    def sph(s, p):
        sx = np.where(p[:, 0] < 0, F(-1), F(1)); q = p.copy(); q[:, 0] *= sx; q = q - s.E.astype(F)
        t = np.radians(s.k['tilt']); c, n = np.cos(t), np.sin(t)          # outer corner raised by tilt
        x = q[:, 0] * c + q[:, 2] * n; z = -q[:, 0] * n + q[:, 2] * c
        r = np.sqrt(x*x + q[:, 1]**2 + z*z) + 1e-9
        return r, np.degrees(np.arcsin(np.clip(z / r, -1, 1))), np.degrees(np.arctan2(x, -q[:, 1])), sx
    def unsph(s, r, el, az, sx):
        el, az = np.radians(el), np.radians(az); z = r * np.sin(el); c = r * np.cos(el); x = c * np.sin(az); y = -c * np.cos(az)
        t = np.radians(s.k['tilt']); co, n = np.cos(t), np.sin(t)
        q = np.stack([x * co - z * n, y, x * n + z * co], 1) + s.E
        q[:, 0] *= sx; return q
    def lidline(s, az):
        k = s.k; u = np.clip(np.abs(az + 2) / k['az'], 0, 1); c = np.sqrt(np.maximum(1 - u ** 2.3, 0))
        base = -2 * u
        return base + k['up'] * c, base + k['low'] * c
    def d_open(s, p):
        r, el, az, sx = s.sph(p); u, l = s.lidline(az)
        d = np.maximum(el - u, l - el) * np.radians(1) * np.maximum(r, .01)
        side = (np.abs(az + 2) - s.k['az']) * np.radians(1) * r * np.cos(np.radians(el))
        return np.maximum(np.maximum(d, side), (s.R * .55 - r)).astype(F)
    def cut_eyes(s, f):
        ball = mirror(sphere(s.E, s.R + .0007))
        return lambda p: smax(smax(f(p), -s.d_open(p), .0022), -ball(p), .0008)

    # ---- the rig: moves model-space points to a given expression
    def rig(s, p, kind='skin', **a):
        """a: open wide o smile sad fear brow_up brow_down blink look squint sneer; values 0..1 (+ character neutral)"""
        k = s.k; g = dict(open=0, wide=0, o=0, smile=0, sad=0, fear=0, brow_up=0, brow_down=0, blink=0, look=0, lidup=0, brow_sad=0, close=1, up=0, lowlid=0, lipup=0)
        for q in (k['neutral'], a):
            for n, v in q.items(): g[n] = g[n] + v if n != 'close' else v
        p = p.astype(F); x, y, z = p.T; d = np.zeros_like(p); w = k['mw']; ax = np.abs(x); sx = np.sign(x)
        # expression presets drive primitive channels
        smile = g['smile']; sad = g['sad']; fear = g['fear']
        op = g['open'] + .10 * smile * 0 + .16 * fear; wide = g['wide'] + .55 * fear + .35 * smile
        blink = np.clip(g['blink'] + .18 * smile - .28 * fear - g['lidup'] + .12 * sad, -.45, 1.0); lowlid = g['lowlid'] + .55 * smile + .2 * sad
        bu = g['brow_up'] + .8 * fear + .25 * smile; bd = g['brow_down']; bs = g['brow_sad'] + 1.0 * sad + .9 * fear
        if kind in ('skin', 'lip', 'teeth_low', 'teeth_up', 'tongue'):
            front = smoothstep(-.070, -.088, y) if kind == 'skin' else 1.0
            dz = z - k['mz']; u = np.clip(ax / w, 0, 1); prof = np.sqrt(np.maximum(1 - u ** 2.2, 0)); h = k['mh'] * (1 - u ** 2.2)
            up = smoothstep(-.001, .001, dz)                          # 1 above the slit
            # jaw weight: hard step inside the mouth, soft across the cheeks
            soft = .004 + .034 * smoothstep(w * .9, w * 1.9, ax)
            jaw = smoothstep(soft, -soft, dz + .004 * smoothstep(w, w * 1.9, ax))
            if kind == 'skin': jaw = jaw * smoothstep(.02, -.05, y)
            if kind in ('teeth_low', 'tongue'): jaw = np.ones_like(z)
            if kind == 'teeth_up': jaw = np.zeros_like(z)
            if kind == 'skin':
                near = np.exp(-(np.maximum(np.abs(dz) - h, 0) / .013) ** 2) * front
                sgn = np.where(dz > 0, 1, -1); outside = smoothstep(w * 1.25, w * .98, ax)
                d[:, 2] -= sgn * h * near * outside * g['close']      # close the modelled parting
                d[:, 2] += .008 * op * prof * near * up * outside + .007 * g['up'] * near * up * prof
                lipdrop = mix(prof, 1.0, smoothstep(.0, .032, -dz))
                jaw = jaw * mix(1.0, lipdrop, smoothstep(w * 1.3, w, ax))
            ang = np.radians(-17.0) * op * jaw; c, n = np.cos(ang), np.sin(ang); hy, hz = .005, -.020
            ry_, rz_ = y - hy, z - hz
            d[:, 1] += (c * ry_ + n * rz_) - ry_; d[:, 2] += (-n * ry_ + c * rz_) - rz_
            if kind == 'skin':
                # corners: wide / smile / sad / o
                cor = np.exp(-((ax - w) / .024) ** 2 - (dz / .024) ** 2) * front
                row = np.exp(-(dz / .017) ** 2) * front; lat = np.clip(ax / w, 0, 1.0) * np.exp(-(np.maximum(ax - w, 0) / .026) ** 2)
                cur = 6.0
                mv = (.0125 * wide + .0060 * smile - .0165 * g['o'] - .002 * sad) * lat * row
                d[:, 0] += sx * mv; d[:, 1] += np.abs(mv) * np.where(mv > 0, 1, 0) * cur * ax * 1.0
                lift = .0150 * smile - .0115 * sad - .004 * fear
                d[:, 2] += lift * (np.clip(ax / w, 0, 1.15) ** 2) * np.exp(-(np.maximum(ax - w, 0) / .022) ** 2) * row
                d[:, 2] += -.0035 * smile * prof * row + .003 * sad * prof * row
                d[:, 1] -= .0085 * g['o'] * np.exp(-(ax / (w * .8)) ** 2) * row
                d[:, 2] += np.where(dz > 0, 1, -1) * .0050 * g['o'] * prof * near
                ck = np.exp(-((ax - .058) / .022) ** 2 - ((z + .038) / .022) ** 2) * front
                d[:, 2] += .0075 * smile * ck; d[:, 1] -= .0055 * smile * ck; d[:, 0] += sx * .002 * smile * ck
                # forehead follows the brows a little
                d[:, 2] += s._brow(p, bu, bd, bs, sx, ax) * np.exp(-((z - k['brow_z']) / .022) ** 2) * front * .55 * smoothstep(.020, .032, z)
        if kind in ('skin', 'lash'):
            r, el, az, sxx = s.sph(p); u_, l_ = s.lidline(az)
            wr = smoothstep(s.R + .013, s.R + .0045, r) * (np.abs(az) < 90)
            top = 78.0
            tc = np.where(el > (u_ + l_) / 2, np.clip((top - el) / np.maximum(top - u_, 1), 0, 1), 0)
            tl = np.where(el <= (u_ + l_) / 2, np.clip((el + 72) / np.maximum(l_ + 72, 1), 0, 1), 0)
            tgt = l_ + .16 * (u_ - l_) - 1.0
            el2 = el - blink * (u_ - tgt) * tc * wr + (lowlid * .30 + max(blink, 0) * .16) * (u_ - l_) * tl * wr
            r2 = r + .0016 * np.clip(blink, 0, 1) * tc * wr * 0
            d += (s.unsph(r2, el2, az, sxx) - p) * (wr > 0)[:, None]
        if kind == 'eye':
            c = s.E * np.where(x[:, None] < 0, [-1, 1, 1], [1, 1, 1]); q = p - c
            q = q @ rz(-25 * g['look']).T; d += c + q - p
            d[:, 1] += .0030 * max(blink, 0)
        if kind == 'brow':
            d[:, 2] += s._brow(p, bu, bd, bs, sx, ax); d[:, 1] += .0022 * bu - .0012 * bd
            d[:, 0] -= sx * .0035 * bd * smoothstep(.06, .015, ax) + sx * .003 * bs * smoothstep(.05, .015, ax)
        return p + d
    def _brow(s, p, bu, bd, bs, sx, ax):
        inn = smoothstep(.060, .018, ax)
        return .0135 * bu * (.75 + .25 * inn) - bd * (.0015 + .0095 * inn) + bs * (.0125 * inn - .0050 * (1 - inn))

    # ---- other pieces (sdf in head space)
    def brow_sdf(s):
        k = s.k; x0, x1 = k['brow_x']; a, b, c = k['brow']; z = k['brow_z']; ar = k['brow_arch']; t = k['brow_tilt']; f = s.outer
        P = []
        for i, u in enumerate((0, .33, .66, 1)):
            x = x0 + (x1 - x0) * u; zz = z + ar * np.sin(np.pi * (u * .85 + .08)) - .006 * u * u + t * (u - .4)
            P.append((x, s.surf(x, zz) - .0008, zz))
        body = tube(P, [a, b, b * .9, c * .55])
        def g(p):
            q = p.copy(); return body(q)
        return mirror(g)
    def lash_sdf(s):
        k = s.k; L = k['lash']; P = []; azs = np.linspace(-k['az'] * .93, k['az'] * 1.0, 11)
        for a in azs:
            u, l = s.lidline(np.array([a])); out = smoothstep(-20, 46, a) * L
            P.append(s.unsph(np.array([s.R + .0036 + .0022 * L + .0035 * out]), u + .8 + 6 * smoothstep(30, 47, a) * L, np.array([a]), np.array([1.]))[0])
        return mirror(tube(P, np.array([.0006, .0011, .0014, .0016, .0017, .0018, .0019, .0020, .0019, .0014, .0004]) * (1 + .15 * L), n=31))
    def teeth_sdf(s, upper=True):
        k = s.k; w = k['mw']; z0 = k['mz'] + (.0055 if upper else -.0085); yf = s.ys + .0155
        hh = .0075 if upper else .006
        def f(p):
            ax = np.abs(p[:, 0]); y0 = yf + 9.0 * ax ** 2 * (.034 / w)
            a = np.abs(p[:, 1] - y0 - .004) - .003; b = np.abs(p[:, 2] - z0) - hh + .0025; c = ax - w * .86
            q = np.stack([a, b, c], 1); return norm(np.maximum(q, 0)) + np.minimum(q.max(1), 0) - F(.0018)
        return f
    def tongue_sdf(s):
        k = s.k; return ellipsoid((0, s.ys + .044, k['mz'] - .0145), (k['mw'] * .66, .026, .0085), rx(-8))

    # ---- colours (sRGB) for the skin
    def color(s, p, n=None):
        k = s.k; c = np.tile(A(k['skin']), (len(p), 1)); x, y, z = p.T; ax = np.abs(x); bl = A(k['blush']); B = k['blush_k']
        def tint(col, a): 
            nonlocal c; c = c + (A(col) - c) * a[:, None].astype(F)
        ch = k['cheek']
        tint(bl, .42 * B * np.exp(-((ax - .064) / .026) ** 2 - ((z + .036) / .021) ** 2) * (y < 0))
        tint(bl, .34 * B * np.exp(-(norm(p - A(s.nose_tip)) / .019) ** 2))
        tint(bl, .50 * B * smoothstep(.108, .124, ax) * (z < .06) * (z > -.06))
        tint(bl, .16 * B * np.exp(-(norm(p - A((0, k['chin'][1] - k['chin'][3], k['chin'][2]))) / .022) ** 2))
        r, el, az, _ = s.sph(p); u, l = s.lidline(az); near = smoothstep(.020, .004, r - s.R) * (np.abs(az) < 80)
        tint(k['lid'], .60 * near * smoothstep(-4, 6, el - u) * smoothstep(82, 50, el))
        tint((.42, .20, .30), k['tired'] * .52 * smoothstep(.026, .006, r - s.R) * smoothstep(2, -8, el - l) * smoothstep(-78, -48, el) * (np.abs(az) < 70))
        if k['makeup'] is not None: tint(k['makeup'], .75 * near * smoothstep(-2, 2, el - u) * smoothstep(74, 52, el))
        rim = smoothstep(.0034, .0012, r - s.R) * (np.abs(az) < 60) * (r < s.R + .006)
        tint((.55, .25, .20), .55 * rim)
        lineU = smoothstep(4.5, 1.0, np.abs(el - u - .5)) * near * (np.abs(az) < k['az'] + 3)
        tint((.10, .05, .05), (.55 + .4 * min(k['lash'], 1)) * lineU * (r > s.R + .0012))
        dl = s.lips(p); a = smoothstep(.0012, -.0010, dl) * (y < s.ys + .03); tint(k['lips'], a * .9)
        if k['stubble']: tint((.30, .22, .20), k['stubble'] * .34 * smoothstep(-.050, -.085, z) * smoothstep(-.02, -.06, y) * (1 - a) + k['stubble'] * .30 * np.exp(-((z - k['mz'] - .020) / .008) ** 2 - (x / .035) ** 2) * (y < -.08))
        if k['freckles']:
            f = noise(p, 330, 5); f2 = smoothstep(.52, .72, f); tint((.62, .33, .20), k['freckles'] * .75 * f2 * np.exp(-((ax - .040) / .035) ** 2 - ((z + .030) / .016) ** 2) * (y < -.06))
        inside = smoothstep(.0015, -.0035, smax(s.outer(p) * 0 - 1, s.cavity(p), 0)) * smoothstep(s.ys + .006, s.ys + .016, y)
        tint((.30, .05, .06), inside); tint((.10, .01, .02), inside * smoothstep(s.ys + .02, s.ys + .05, y))
        tint((.22, .07, .06), .8 * smoothstep(.001, -.0006, s.nostril(p)))
        c *= (1 + .025 * fbm(p, 60, 3, 9))[:, None]
        return np.clip(c, 0, 1)
    def eye_color(s, p):
        "p already relative to its own eye centre, unrotated"
        q = p / norm(p)[:, None]; a = np.degrees(np.arccos(np.clip(-q[:, 1], -1, 1))); th = np.arctan2(q[:, 2], q[:, 0])
        k = s.k; I = A(k['iris']); ir = k.get('iris_r', 27.); pu = k.get('pupil_r', 12.5)
        c = np.tile(A((.93, .91, .88)), (len(p), 1)); 
        c = c + (A((.80, .52, .48)) - c) * (.55 * smoothstep(36, 62, a))[:, None]
        f = noise(np.stack([np.cos(th) * 5, np.sin(th) * 5, a * .03], 1), 2.4, 3); f2 = noise(np.stack([np.cos(th) * 12, np.sin(th) * 12, a * .05], 1), 2.0, 4)
        lum = (.62 + .30 * f + .18 * f2 + .75 * smoothstep(.3, -1, q[:, 2] / np.sin(np.radians(ir))) + .5 * np.exp(-((a - pu - 3) / 3) ** 2))
        ic = np.clip(I * lum[:, None] * 1.5, 0, 1) * (1 - .78 * smoothstep(ir - 6, ir, a))[:, None]
        m = smoothstep(ir + .9, ir - .9, a)[:, None]; c = c + (ic - c) * m
        c = c + (A((.012, .01, .012)) - c) * smoothstep(pu + .9, pu - .9, a)[:, None]
        # painted catch-light, toy style
        hl = np.exp(-(((a - 13) / 5.0) ** 2 + ((np.mod(np.degrees(th) - 128 + 180, 360) - 180) / 24) ** 2) ** 2)
        c = c + (A((1, 1, 1)) - c) * (.85 * hl)[:, None]
        return np.clip(c, 0, 1)
