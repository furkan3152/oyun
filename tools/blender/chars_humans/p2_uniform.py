"""Uniforms: a short winter duty jacket, the belt with everything that hangs on it, badges. Used by the guard and the two officers in p2_people.py."""
import numpy as np, mh, person as ps, forge as fg, garment as gm, props as pr, cast as ca
from forge import lin, smooth, unit
from scipy import ndimage
from scipy.spatial import cKDTree
from mathutils import Vector
C = 'sys/clothes/'; FONT = '/usr/share/fonts/truetype/freefont/FreeSansBold.ttf'
def like(v, q, k=6):
    "weights copied from one piece, whatever object it belongs to"
    d, i = cKDTree(q.v).query(v, k=k); w = 1 / (d + .004) ** 2; w /= w.sum(1, keepdims=True); return np.einsum('ij,ijk->ik', w, q.W[i])
# ---------------------------------------------------------------- printed and sewn things
def sheet(w, h, draw):
    "a small RGBA picture, row 0 at the bottom, drawn at three times its size"
    from PIL import Image, ImageDraw
    im = Image.new('RGBA', (w * 3, h * 3), (0, 0, 0, 0)); draw(ImageDraw.Draw(im), w * 3, h * 3); return np.asarray(im.resize((w, h), Image.LANCZOS), 'f')[::-1] / 255
def font(px): from PIL import ImageFont; return ImageFont.truetype(FONT, int(px))
def word(text, col=(222, 224, 222, 255), wide=1.0):
    def d(q, W, H):
        f = font(H * .98); w = q.textlength(text, font=f)
        while w > W * .98: f = font(f.size * .97); w = q.textlength(text, font=f)
        q.text((W / 2, H / 2), text, font=f, fill=col, anchor='mm')
    return d
def shield(cx, cy, w, h, n=40):
    "outline of a police shield, clockwise from the top middle"
    t = np.linspace(0, 1, n // 2); x = np.interp(t, [0, .10, .22, .30, .52, .75, .92, 1], [0, .30, .42, .50, .47, .34, .12, 0]); y = np.interp(t, [0, .10, .22, .30, .52, .75, .92, 1], [.44, .47, .41, .47, .02, -.28, -.46, -.5]); k = np.ones(3) / 3
    r = np.stack([np.r_[x, -x[-2:0:-1]], np.r_[y, y[-2:0:-1]]], 1); return r * [w, h] + [cx, cy]
def star(cx, cy, r, n=5, k=.42, a0=np.pi / 2): a = a0 + np.arange(2 * n) * np.pi / n; q = np.where(np.arange(2 * n) % 2, r * k, r); return np.stack([cx + q * np.cos(a), cy - q * np.sin(a)], 1)
def patch_police(q, W, H):
    P_ = lambda s: [tuple(p) for p in np.c_[shield(W / 2, 0, W * s, H * s)[:, 0], H / 2 - shield(0, 0, W * s, H * s)[:, 1]]]
    q.polygon(P_(.98), fill=(196, 164, 92, 255)); q.polygon(P_(.90), fill=(22, 27, 46, 255)); q.text((W / 2, H * .22), 'POLICE', font=font(H * .165), fill=(214, 188, 120, 255), anchor='mm'); q.ellipse([W * .27, H * .33, W * .73, H * .33 + W * .46], outline=(196, 164, 92, 255), width=int(W * .022)); m = H * .33 + W * .23
    for k, w in ((0, .15), (.075, .20), (.15, .25)): q.polygon([(W / 2, m - W * .17 + k * W * 1.1), (W / 2 - w * W * .62, m - W * .02 + k * W), (W / 2 + w * W * .62, m - W * .02 + k * W)], fill=(112, 142, 108, 255))
    q.rectangle([W * .485, m + W * .11, W * .515, m + W * .17], fill=(150, 116, 78, 255)); q.line([(W * .30, H * .765), (W * .70, H * .765)], fill=(196, 164, 92, 255), width=int(H * .016)); q.text((W / 2, H * .83), '1871', font=font(H * .085), fill=(214, 188, 120, 255), anchor='mm')
def patch_guard(q, W, H):
    q.rounded_rectangle([W * .02, H * .02, W * .98, H * .98], W * .16, fill=(198, 160, 72, 255)); q.rounded_rectangle([W * .07, H * .07, W * .93, H * .93], W * .12, fill=(38, 34, 34, 255)); q.text((W / 2, H * .20), 'SECURITY', font=font(H * .135), fill=(214, 180, 92, 255), anchor='mm'); q.polygon([(W * .5 + x * W, H * .56 + y * W) for x, y in ((0, -.20), (.24, -.12), (.20, .12), (0, .26), (-.20, .12), (-.24, -.12))], fill=(198, 160, 72, 255)); q.polygon([(W * .5 + x * W, H * .56 + y * W) for x, y in ((0, -.155), (.195, -.09), (.16, .10), (0, .21), (-.16, .10), (-.195, -.09))], fill=(38, 34, 34, 255))
    q.ellipse([W * .42, H * .44, W * .58, H * .44 + W * .16], outline=(214, 180, 92, 255), width=int(W * .035)); q.rectangle([W * .48, H * .44 + W * .15, W * .52, H * .44 + W * .33], fill=(214, 180, 92, 255)); q.rectangle([W * .52, H * .44 + W * .24, W * .585, H * .44 + W * .275], fill=(214, 180, 92, 255))
def stamp(L, c, h, r, img, u, v, on, rough=.55, lift=.0004, edge=0., worn=.35):
    "prints or sews a picture on the cloth where (u, v) in 0..1 fall inside it"
    H, W = img.shape[:2]; k = on & (u > 0) & (u < 1) & (v > 0) & (v < 1); q = [np.clip(v[k] * H - .5, 0, H - 1), np.clip(u[k] * W - .5, 0, W - 1)]; S = np.stack([ndimage.map_coordinates(img[..., i], q, order=1, mode='nearest') for i in range(4)], -1); a = np.zeros(c.shape[:2]); col = np.zeros_like(c); a[k] = S[:, 3]; col[k] = S[:, :3] / np.maximum(S[:, 3:], 1e-3) if False else S[:, :3]
    n = L.nz(.006, 77, 2); a = a * (1 - worn * smooth(.9, 1.8, n)); c = c * (1 - a)[..., None] + lin(np.clip(col, 0, 1)) * a[..., None]; h = h + lift * ndimage.gaussian_filter(a, .8); r = r * (1 - a) + rough * a
    if edge: g = np.clip(ndimage.gaussian_filter(a, 1.6) * (1 - a) * 4, 0, 1); c = c * (1 - .35 * g)[..., None]; h = h - .0004 * g
    return c, h, r
def arms(P, L):
    "for every texel: side, distance down the upper arm, distance across it, faces outwards"
    out = []
    for s, sg in (('l', 1), ('r', -1)):
        a, b = mh.joint(P.v, s + '-shoulder'), mh.joint(P.v, s + '-elbow'); u = unit(b - a); o = unit(np.array([-u[2] * sg, 0, u[0] * sg]) * sg); o = o if o[0] * sg > 0 else -o; w = np.cross(o, u); w = w * np.sign(w[1]); q = L.P - a; out.append((sg, q @ u, q @ w, (L.N @ o > .30) & (L.P[..., 0] * sg > .12)))
    return out
def duty(P, col, rough, back, patch, kind='nylon', rib=(.085, .09, .105), flaps=True, src=.7):
    "nylon shell with a quilted lining: zip under a placket, chest pockets with flaps, slanted hand pockets, knitted waist and cuffs"
    def look(L):
        x, y, z = L.P[..., 0], L.P[..., 1], L.P[..., 2]; ax = np.abs(x); o = lambda e, w=.0016: np.exp(-(e / w) ** 2); front, bk = (y < -.03) & (L.N[..., 1] < -.2), (y > .01) & (L.N[..., 1] > .25)
        def ex_(L, c, h, r):
            c, h, r = ca.zip_front(L, c, h, r, -9, .69, w=.0045, col=(.30, .30, .31)); e = o(ax - .034) * front; h = h - .0010 * e + .0010 * smooth(.034, .031, ax) * front; c = c * (1 - .35 * e)[..., None]; st = gm.stitch(np.abs(ax - .034), z, .006, L.mpp) * front * (ax < .034); c = c * (1 - .18 * st)[..., None]
            yk = o(z - (.545 - .10 * ax)) * front + o(z - .535 + .05 * np.cos(x * 9)) * bk; h = h - .0010 * yk; c = c * (1 - .30 * yk)[..., None]      # yoke
            if flaps:
                e = np.maximum(np.abs(ax - .108) - .058, np.abs(z - .405) - .062); b = o(e) * front * (z < .455); h = h + .0012 * smooth(0, -.002, e) * front - .0009 * b; c = c * (1 - .32 * b)[..., None]
            pk = o((z - .285) - 1.5 * (ax - .150), .0020) * (np.abs(z - .295) < .070) * front; h = h - .0016 * pk; c = c * (1 - .5 * pk)[..., None]; w2 = o((z - .285) - 1.5 * (ax - .150) + .022) * (np.abs(z - .295) < .078) * front; h = h - .0006 * w2; c = c * (1 - .2 * w2)[..., None]
            puff = L.nz(.030, 31, 2) * .0008 + L.nz(.075, 32, 2) * .0014; h = h + puff * smooth(.0, .06, L.loop('hem')[0] - .06) * smooth(0, .05, L.loop('cuff')[0] - .05); sc = np.clip(L.nz(.010, 33, 2) - 1.4, 0, 1) * smooth(.40, .25, z); c = c * (1 + .5 * sc)[..., None]
            c, h, r = stamp(L, c, h, r, sheet(620, 132, word(*back)), .5 - x / .285, (z - .455) / .061, bk, .42, .0003)
            for sg, t, q, m in arms(P, L): c, h, r = stamp(L, c, h, r, sheet(210, 250, patch), .5 + q * sg / .080, .5 - (t - .088) / .095, m, .80, .0011, 1., .1)
            return c, h, r
        k = gm.cloth_look(L, col, kind, rough, rib=('cuff', 'hem'), fade=.26, dirt=.16, extra=ex_, rib_w=.052, src=0, seams=True, wk=1.2); c, h, s, m = k; rb = np.zeros_like(z)
        for n, w in (('cuff', .052), ('hem', .060)): rb = np.maximum(rb, smooth(w + .001, w - .002, L.loop(n)[0]))
        l = fg.lum(c)[..., None]; base = fg.lum(lin(np.array(col))); c = c * (1 - rb[..., None]) + (l / base) * lin(np.array(rib)) * rb[..., None]; return c, h, s * (1 - rb) + .10 * rb, m
    return look
def short_hem(z1, z0=.36):
    "pulls the waist up so the jacket ends on the belt"
    def f(v, g): z = v[:, 2]; lo = z.min(); m = np.abs(v[:, 0]) < .30; k = np.clip((z0 - z) / (z0 - lo), 0, 1); w = v.copy(); w[:, 2] = np.where(m & (z < z0), z0 - k * (z0 - z1), z); b = np.sin(np.pi * np.clip(k, 0, 1)) * m; c = np.array([0, -.01]); w[:, :2] = w[:, :2] + (w[:, :2] - c) * (.055 * b)[:, None]; return w
    return f
def jacket(P, rect, **k):
    "bomber pattern, waist length"
    ps.wear(P, C + 'male_casualsuit02', duty(P, **k), ca.upper, 2, 1, 5200, rect=rect, ease=.045, inflate=.012, hold=.04, pins=dict(neck=(1, .035), cuff=(.9, .05), hem=(.9, .05)), pre=short_hem(.205), post=ps.tidy_cuffs(P, .05, .92), frames=26); return P.pieces[-1]
def collar(P, coat, a, stand=.034, fall=.052, point=.030, spread=.010, thick=.0022, pile=0.):
    "a turned-down collar, open at the zip, its points on the chest"
    L = coat.g.loops['neck'][0]; p = coat.g.hi[L]; i0 = int(np.argmin(p[:, 1] + 3 * np.abs(p[:, 0]))); p = np.roll(p, -i0, 0); p = np.vstack([p, p[:1]]); s = np.r_[0, np.cumsum(np.linalg.norm(np.diff(p, axis=0), axis=1))]; e = .012; t = np.linspace(e, s[-1] - e, 61); q = np.stack([np.interp(t, s, p[:, i]) for i in range(3)], 1)
    for _ in range(5): q[1:-1] = (q[:-2] + q[2:] + 2 * q[1:-1]) / 4
    ce = q.mean(0); r = unit((q - ce) * [1, 1, 0]); u = np.linspace(-1, 1, 61); fr = smooth(.45, 1., np.abs(u)); up = np.array([0, 0, 1.]); co = pr.P_coll(P); rows = []
    st = stand * (1 - .45 * fr); fa = fall + point * fr ** 2; out = r + np.array([0, -1, 0]) * (fr * .35)[:, None]; sd = np.sign(q[:, 0])[:, None] * np.array([1, 0, 0]) * (fr * .012)[:, None]
    prof = [(0, .000, 0), (.5, .001, 0), (.92, .0025, 0), (1., .006, 0), (.93, .010, .03), (.6, .0135, .35), (.2, .0165, .75), (0, .019, 1.)]
    for a_, o_, d_ in prof:
        z = st * a_ if d_ == 0 else st * .93 - fa * d_; rows.append(q + up * (z[:, None] if np.ndim(z) else z) - r * (.004 * a_ * (d_ == 0)) + out * (o_ + spread * d_) + sd * d_)
    V = np.stack(rows, 1); n, m, _ = V.shape
    for j in range(4, m): x, *_ = co.push(V[:, j], np.full(n, .0045 + thick)); V[:, j] = x
    for _ in range(3): V[1:-1, 4:] = V[1:-1, 4:] * .5 + (V[:-2, 4:] + V[2:, 4:]) * .25
    N = np.zeros_like(V); f0, _ = pr.grid(n, m); vn = fg.normals(V.reshape(-1, 3), f0).reshape(n, m, 3); sgn = np.sign((vn[:, 6] * out).sum()); vn = vn * sgn; th = np.full((1, m, 1), thick); th = th + pile * np.interp(np.arange(m), [0, 2, 3, 5, 7], [.3, .7, 1, 1, .6])[None, :, None]
    if pile: g = np.random.default_rng(4); th = th * (1 + .22 * ndimage.gaussian_filter(g.standard_normal((n, m, 1)), (.7, .5, 0)) * 1.6)
    W_ = like(V.reshape(-1, 3), coat, 8); A, B = V + vn * th, V - vn * thick * .5; ring = np.concatenate([A, B[:, ::-1]], 1); k = 2 * m; idx = np.arange(n * k).reshape(n, k); jj = np.arange(k); j2 = (jj + 1) % k
    f = np.stack([idx[:-1][:, jj], idx[1:][:, jj], idx[1:][:, j2], idx[:-1][:, j2]], -1).reshape(-1, 4); uv = np.stack(np.meshgrid(np.arange(n), jj, indexing='ij'), -1) / [n - 1, k]; uv = uv.reshape(-1, 2)[f]; caps = []
    for e_ in (0, n - 1):
        for j in range(m - 1): c_ = [idx[e_, j], idx[e_, j + 1], idx[e_, k - 2 - j], idx[e_, k - 1 - j]]; caps.append(c_ if e_ else c_[::-1])
    f = np.vstack([f, np.array(caps)]); uv = np.vstack([uv, np.full((len(caps), 4, 2), .5)]); v = ring.reshape(-1, 3); mid = f[(n // 2) * k + 6]; fn = np.cross(v[mid[1]] - v[mid[0]], v[mid[2]] - v[mid[0]])
    if fn @ vn[n // 2, 6] < 0: f, uv = f[:, ::-1], uv[:, ::-1]
    ww = like(v, coat, 8); return pr.add(P, v, f, np.abs((uv * [6, 1]) % 2 - 1) if not pile else np.abs((uv * [9, 2]) % 2 - 1), a, ww)
def laid(P, coat, o, d, a, thick=.0028, lift=.0010, flat=2):
    "a strip of cloth sewn on: grid of points o (n, m, 3) dropped along d until they meet the jacket"
    t = P.trees[P.coat_t]; n, m, _ = o.shape; d = unit(np.asarray(d, float)); G = o.copy(); h_ = np.zeros((n, m))
    for i in range(n):
        for j in range(m): q = t.ray_cast(Vector(o[i, j]), Vector(d), 1.2); h_[i, j] = q[3] if q[0] is not None else np.nan
    h_ = np.where(np.isnan(h_), np.nanmedian(h_), h_)
    for _ in range(flat): s = h_.copy(); s[1:-1] = .5 * s[1:-1] + .25 * (s[:-2] + s[2:]); s[:, 1:-1] = .5 * s[:, 1:-1] + .25 * (s[:, :-2] + s[:, 2:]); h_ = np.minimum(h_, s)
    G = o + d * h_[..., None]; D = np.broadcast_to(-d, G.shape); G = G + D * lift; n, r = G.shape[:2]; V = np.concatenate([G + D * thick, (G - D * .001)[:, ::-1]], 1).reshape(-1, 3); k = 2 * r; idx = np.arange(n * k).reshape(n, k); jj = np.arange(k); j2 = (jj + 1) % k; f = np.stack([idx[:-1][:, jj], idx[1:][:, jj], idx[1:][:, j2], idx[:-1][:, j2]], -1).reshape(-1, 4); uv = (np.stack(np.meshgrid(np.arange(n) / (n - 1), np.minimum(jj, k - 1 - jj) / (r - 1), indexing='ij'), -1)).reshape(-1, 2)[f]; cap = [[idx[e, j], idx[e, j + 1], idx[e, k - 2 - j], idx[e, k - 1 - j]][::1 if e else -1] for e in (0, n - 1) for j in range(r - 1)]; f = np.vstack([f, cap]); uv = np.vstack([uv, np.full((len(cap), 4, 2), .5)]); q = f[(n // 2 - 1) * k]; 
    if np.cross(V[q[1]] - V[q[0]], V[q[2]] - V[q[0]]) @ -d < 0: f, uv = f[:, ::-1], uv[:, ::-1]
    pr.add(P, V, f, uv, a, like(V, coat)); return G
def on_chest(P, x, z, y=-.6):
    "point and direction on the front of the jacket"
    h, n, _, _ = P.trees[P.coat_t].ray_cast(Vector((x, y, z)), Vector((0, 1, 0)), 1.2); q = [np.array(P.trees[P.coat_t].ray_cast(Vector((x + a, y, z + b)), Vector((0, 1, 0)), 1.2)[0]) for a, b in ((-.02, 0), (.02, 0), (0, -.02), (0, .02))]; n = unit(np.cross(q[1] - q[0], q[3] - q[2])); return np.array(h), n if n[1] < 0 else -n
def frame(n, up=(0, 0, 1)): x = unit(np.cross(up, n)); return np.stack([x, np.cross(n, x), n], 1)      # columns: right, up, out
def plate(out, prof):
    "outline (n, 2) and [(scale, height)] -> a domed plate, its back open"
    n = len(out); c = out.mean(0); V = [np.c_[c + (out - c) * s, np.full(n, h)] for s, h in prof]; v = np.vstack(V + [np.array([[*c, prof[-1][1]]])]); i = np.arange(n); j = (i + 1) % n; f = [np.stack([k * n + i, k * n + j, (k + 1) * n + j, (k + 1) * n + i], 1) for k in range(len(prof) - 1)]; k = len(prof) - 1; f.append(np.stack([k * n + i, k * n + j, np.full(n, len(v) - 1), np.full(n, -1)], 1)); f = np.vstack(f); q = v[np.maximum(f, 0)]; uv = (q[..., :2] - out.min(0)) / np.ptp(out, 0); a = np.cross(v[f[-1, 1]] - v[f[-1, 0]], v[f[-1, 2]] - v[f[-1, 0]])
    if a[2] < 0: g = f[:, ::-1].copy(); tri = f[:, 3] < 0; g[tri] = f[tri][:, [1, 0, 2, 3]]; uv = np.where(tri[:, None, None], uv[:, [1, 0, 2, 3]], uv[:, ::-1]); f = g
    return v, f, uv
def badge(P, coat, x, z, metal, dark, w=.050, h=.062):
    o, n = on_chest(P, x, z); R = frame(n); put = lambda v: o + n * .0015 + v @ R.T
    v, f, u = plate(shield(0, 0, w, h, 44), [(1, -.002), (1, .0018), (.95, .0032), (.86, .0030), (.82, .0040), (.4, .0052)]); v = put(v); pr.add(P, v, f, u, metal, like(v, coat)); v, f, u = plate(star(0, .004, w * .24)[::-1], [(1, .004), (.94, .0068), (.3, .0088)]); v = put(v); pr.add(P, v, f, u, metal, like(v, coat)); v, f, u = pr.rbox((w * .56, .009, .0016), 1, .4); v = put(v + [0, -h * .28, .0046]); pr.add(P, v, f, u, dark, like(v, coat))
    v, f, u = pr.rbox((w * .60, .009, .0016), 1, .4); v = put(v + [0, h * .30, .0046]); pr.add(P, v, f, u, dark, like(v, coat))
def tag(P, coat, x, z, a, w=.060, h=.014): o, n = on_chest(P, x, z); R = frame(n); v, f, u = pr.rbox((w, h, .003), 1, .5); v = o + n * .0025 + v @ R.T; pr.add(P, v, f, u, a, like(v, coat))
# ---------------------------------------------------------------- the belt
class Belt:
    "a duty belt laid round the hips, and what hangs on it. angles: 0 buckle, 90 his left"
    def __init__(s, P, z, a, width=.054, thick=.0032, tilt=.05, off=.004):
        s.P = P; s.o = np.array([0, -.012, z]); N = np.array([0, tilt, 1.]); s.G, s.D = pr.ring(P, s.o, N, (0, -1, 0), 0, 360, 73, width, 3, off, relax=12, sink=.15, trees=[P.trees[0]]); m = s.G.mean(1, keepdims=True); s.G = m + np.array([0, 0, 1.]) * (np.linspace(-.5, .5, 3) * width)[None, :, None]; s.w = width; s.th = thick; G, D = s.G[:-1], s.D[:-1]
        n = 72; V = np.concatenate([G + D * thick, (G - D * thick)[:, ::-1]], 1); idx = np.arange(n * 6).reshape(n, 6); i = np.arange(n); i2 = (i + 1) % n; f, uv = [], []
        for k in range(6): k2 = (k + 1) % 6; f.append(np.stack([idx[i, k], idx[i2, k], idx[i2, k2], idx[i, k2]], 1)); q = np.stack([i * .11 % 1, i * .11 % 1, i * .11 % 1, i * .11 % 1], 1) * .8 + np.array([0, .09, .09, 0]); w = np.array([min(k, 5 - k), min(k, 5 - k), min(k2, 5 - k2), min(k2, 5 - k2)]) / 2; uv.append(np.stack([q, np.broadcast_to(w, q.shape)], -1))
        f, uv = np.vstack(f), np.vstack(uv); v = V.reshape(-1, 3); q = f[72 + 5]
        if np.cross(v[q[1]] - v[q[0]], v[q[2]] - v[q[0]]) @ D[5, 0] < 0: f, uv = f[:, ::-1], uv[:, ::-1]
        pr.add(P, v, f, uv, a, s.W(v))
    def W(s, v, leg=0.):
        "the belt is one with the pelvis; long things lean on the thigh a little"
        W = pr.one(s.P, 'Hips', len(v)); 
        if leg:
            k = smooth(.12, -.12, v[:, 2]) * leg
            for sg, n in ((1, 'LeftUpperLeg'), (-1, 'RightUpperLeg')):
                m = np.sign(v[:, 0]) == sg; W[m] *= (1 - k[m])[:, None]; W[m, s.P.nm.index(n)] += k[m]
        return W
    def at(s, ang): i = (ang % 360) / 5; a, b = int(i), i - int(i); g = s.G[:, 1]; d = s.D[:, 1]; p = g[a % 72] * (1 - b) + g[(a + 1) % 72] * b; o = unit((d[a % 72] * (1 - b) + d[(a + 1) % 72] * b) * [1, 1, 0]); return p, frame(o)
    def put(s, ang, v, f, u, a, dz=0., out=0., tilt=0., leg=0.):
        "v in (along the belt, up, outwards)"
        p, R = s.at(ang); c, q = np.cos(tilt), np.sin(tilt); v = v @ np.array([[c, q, 0], [-q, c, 0], [0, 0, 1]]) + [0, dz, out + s.th]; v = p + v @ R.T; pr.add(s.P, v, f, u, a, s.W(v, leg)); return v
def box(w, h, d, seg=1, bev=.35): v, f, u = pr.rbox((w, h, d), seg, bev); return v + [0, 0, d / 2], f, u
def radio(b, ang, a, dark, leather):
    b.put(ang, *box(.060, .105, .034), leather, dz=-.020, out=.001, leg=.0); b.put(ang, *box(.052, .060, .026), a, dz=.050, out=.005); p, R = b.at(ang); base = p + R @ np.array([.015, .080, .018]); q = base + np.linspace(0, 1, 6)[:, None] * (R @ np.array([.012, .125, .012])); v, f, u = pr.tube(q, np.linspace(.0052, .0036, 6), 7); pr.add(b.P, v, f, u, dark, b.W(v))
    v, f, u = pr.lathe([(0, .012), (.0055, .012), (.007, .009), (.007, 0)], p + R @ np.array([-.012, .080, .018]), (0, 0, 1), 10); pr.add(b.P, v, f, u, dark, b.W(v)); return p + R @ np.array([-.018, .076, .022])
def holster(b, ang, leather, metal):
    v, f, u = pr.rbox((.066, .190, .040), 2, .5); k = np.clip(.5 - v[:, 1] / .19, 0, 1); v[:, 0] = v[:, 0] * (1 - .22 * k) - .010 * k; v[:, 2] *= 1 - .18 * k; b.put(ang, v + [0, -.070, .024], f, u, leather, out=.004, leg=.45)
    v, f, u = pr.rbox((.030, .085, .026), 2, .6); v[:, 0] += .10 * (v[:, 1] + .04) ** 1 * -.4; b.put(ang, v + [-.022, .052, .026], f, u, metal, out=.004, tilt=.30, leg=.0); b.put(ang, *box(.020, .085, .004), leather, dz=.016, out=.047, tilt=-.12, leg=.05)
def cord(P, coat, pts, a, r=.0052, turns=26, wire=.0019):
    "a coiled cord that lies on the cloth between two points"
    n = turns * 7; p = np.array(pts, float); t = np.linspace(0, len(p) - 1, 60); q = np.stack([np.interp(t, np.arange(len(p)), p[:, i]) for i in range(3)], 1); co = pr.P_coll(P)
    for _ in range(12): q[1:-1] = (q[:-2] + q[2:] + 2 * q[1:-1]) / 4
    q, nn, _, h = co.push(q, np.full(60, r + .003)); q = q - nn * np.clip(h - .012, 0, .05)[:, None] * .6; q[1:-1] = (q[:-2] + q[2:] + 2 * q[1:-1]) / 4; q, nn, _, _ = co.push(q, np.full(60, r + .002)); T, S_, U = pr.path_frames(q, (0, -1, .01)); i = np.linspace(0, 59, n); I = lambda A: np.stack([np.interp(i, np.arange(60), A[:, k]) for k in range(3)], 1); an = np.arange(n) / 7 * 2 * np.pi; env = r * np.minimum(1, np.minimum(np.arange(n), n - 1 - np.arange(n)) / 10); v, f, u = pr.tube(I(q) + I(S_) * (np.cos(an) * env)[:, None] + I(U) * (np.sin(an) * env)[:, None], wire, 4); pr.add(P, v, f, u, a, pr.cloth_weights(P, v), aok=False, ao=np.full(len(v), .7))
def keys(b, ang, metal, brass, dark):
    "a big ring with too many keys"
    b.put(ang, *box(.030, .040, .012), dark, dz=-.004, out=.003); p, R = b.at(ang); c = p + R @ np.array([0, -.066, .016]); t = np.linspace(0, 2 * np.pi, 20); q = c + (np.stack([np.cos(t) * .026, np.sin(t) * .026, .004 * np.sin(2 * t)], 1)) @ R.T; v, f, u = pr.tube(q, .0016, 5); pr.add(b.P, v, f, u, metal, b.W(v, .3)); g = np.random.default_rng(6)
    for i in range(8):
        x = (i - 3.5) * .0052; tl = (i - 3.5) * .085 + g.uniform(-.05, .05); L = g.uniform(.034, .046); h, f1, u1 = pr.lathe([(0, .0011), (.0090, .0011), (.0100, 0), (.0090, -.0011)], (0, 0, 0), (0, 0, 1), 9); s, f2, u2 = pr.rbox((.0058, L, .0018), 1, .3); s = s + [.0006 * (i % 3), -L / 2 - .006, 0]
        for v, f, u in ((h, f1, u1), (s, f2, u2)): c_, s_ = np.cos(tl), np.sin(tl); v = v @ np.array([[c_, s_, 0], [-s_, c_, 0], [0, 0, 1]]) + [x, -.100, .012 + .0035 * (i % 3)]; v = p + v @ R.T; pr.add(b.P, v, f, u, brass if i % 3 else metal, b.W(v, .3))
def whistle(P, coat, a, metal, z=.330, x=.020):
    "on a cord round the neck; it hangs on the zip and knocks against it"
    co = pr.P_coll(P); nk = np.array(P.B['Neck'][1]) - P.up; L = np.linspace(0, 1, 22)[:, None]; o, n = on_chest(P, x, z); end = o + n * .010
    for s in (1, -1): p = np.array([s * .070, -.02, nk[2] + .020]) * (1 - L) ** 2 + 2 * L * (1 - L) * np.array([s * .085, -.21, nk[2] - .04]) + end * L ** 2; p, m, _, h = co.push(p, np.full(22, .0045)); k = (h > .012) & (L[:, 0] > .15); p[k] -= m[k] * (h[k] - .009)[:, None] * .7; p, *_ = co.push(p, np.full(22, .0042)); v, f, u = pr.tube(p, .0021, 5); pr.add(P, v, f, u, a, pr.cloth_weights(P, v)); e = p[-1]
    v, f, u = pr.lathe([(0, .0085), (.0085, .0085), (.0100, .0070), (.0100, -.0070), (.0085, -.0085), (0, -.0085)], (0, 0, 0), (1, 0, 0), 16); c = e + n * .009 + [0, 0, -.018]; R = frame(n); v = c + v @ R.T; pr.add(P, v, f, u, metal, like(v, coat)); v, f, u = pr.rbox((.0135, .030, .0080), 1, .4); v = c + (v + [0, .016, .005]) @ R.T; pr.add(P, v, f, u, metal, like(v, coat))
