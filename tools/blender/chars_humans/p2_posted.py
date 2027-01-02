"""The two pictures Danny posted, and the two he took them from: python p2_posted.py plates|him|join outdir [spp]
plates: the sea at sunset and somebody's red sports car in a driveway (the 'stock' pictures, without him). him: he, cut out, lit by the lamp in his room. join: his versions (he stands in them, the colours pushed, the watermark smeared away) and the previews with the mark."""
import sys, os, numpy as np
W_, H_ = 1280, 720
def noise(x, y, seed, n=256):
    from scipy.ndimage import map_coordinates
    g = np.random.default_rng(seed).standard_normal((n, n)).astype('f'); return map_coordinates(g, [np.mod(y, n), np.mod(x, n)], order=3, mode='wrap', prefilter=False)
def fbm(x, y, seed, o=5, gain=.5): return sum(gain ** i * noise(x * 2 ** i + 17 * i, y * 2 ** i + 9 * i, seed + i) for i in range(o))
def mixc(a, b, k): k = np.clip(k, 0, 1)[..., None]; return np.asarray(a) * (1 - k) + np.asarray(b) * k
def ss(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
SUN = np.array([.16, .062, 1.]); SUN /= np.linalg.norm(SUN)
def sky(d, soft=0):
    "linear light in a direction (x right, y up, z out to sea)"
    e = np.clip(d[..., 1], 0, 1); c = mixc((1.15, .46, .17), (.92, .40, .27), ss(0, .10, e)); c = mixc(c, (.40, .27, .36), ss(.07, .30, e)); c = mixc(c, (.12, .15, .30), ss(.24, .75, e)); a = np.clip(d @ SUN, 0, 1); c = c * (.55 + .55 * a[..., None] ** 3) + np.array([1.5, .62, .18]) * (a ** 60)[..., None] * .55 + np.array([2.2, 1.2, .5]) * (a ** 900)[..., None] * .8
    q = 1 / np.maximum(e + .045, .02); u, v = d[..., 0] * q, d[..., 2] * q; n = fbm(u * .55 + 3, v * 1.6 + 11, 5, 5 if not soft else 3, .52); n2 = fbm(u * 1.6 + 30, v * 3.1, 21, 4 if not soft else 2, .5); k = ss(.10, 1.0, n * .75 + n2 * .22 + .12) * ss(.012, .07, e) * (1 - .55 * ss(.35, .8, e)); lit = mixc((.30, .17, .22), (1.45, .52, .22), a ** 5 * .9 + .1); rim = np.clip(ss(.10, .42, n * .75 + n2 * .22 + .12) - ss(.42, 1.0, n * .75 + n2 * .22 + .12), 0, 1); c = c * (1 - .82 * k[..., None]) + lit * (.50 + .75 * rim[..., None]) * (.82 * k[..., None])
    if not soft: r = np.arccos(np.clip(a, -1, 1)); disk = 1 - ss(.0165, .0182, r); c = c + np.array([9, 6.4, 3.2]) * (disk * (1 - .75 * k))[..., None]
    return c
def sea(ssaa=2):
    w, h = W_ * ssaa, H_ * ssaa; X, Y = np.meshgrid((np.arange(w) + .5) / w - .5, (np.arange(h) + .5) / h); d = np.stack([X * 1.28, (.455 - Y) * .72, np.ones_like(X)], -1); px = .72 / h; d /= np.linalg.norm(d, axis=-1, keepdims=True); out = sky(d); rng = np.random.default_rng(4)
    hor = .455; k = Y > hor + 1.2 / h; D = d[k]; cam = 1.65; t = cam / np.maximum(-D[:, 1], 1e-5); wx, wz = D[:, 0] * t, D[:, 2] * t; foot = px * t; footz = px * t * t / cam      # width of a pixel on the water, across and along
    sx, sz = np.zeros(len(D)), np.zeros(len(D)); rough = np.zeros(len(D))
    for i in range(90):
        lam = 9. * (.955 ** i) ** 1.6 if i < 60 else .34 * .93 ** (i - 60); th = rng.normal(0, .55 if i < 60 else .9); kx, kz = np.sin(th) * 2 * np.pi / lam, -np.cos(th) * 2 * np.pi / lam; am = .030 * min(1, (lam / 3) ** .25); ph = rng.uniform(0, 6.283); fade = np.exp(-((kx * foot) ** 2 + (kz * footz) ** 2) * .35); s_ = am * np.cos(kx * wx + kz * wz + ph + .7 * np.sin(wx * .13 + i)); sx += s_ * np.sin(th) * fade; sz -= s_ * np.cos(th) * fade; rough += am * am * .5 * (1 - fade ** 2)
    far = ss(6, 60, wz); shore = 7.2 + .9 * np.sin(wx * .33 + .6) + .45 * np.sin(wx * .9 + 2) + .5 * noise(wx * .8 + 5, wz * .1, 77); sand = 1 - ss(-.12, .12, wz - shore)
    swell = .10 * np.exp(-((wz - 13.5 - 1.1 * np.sin(wx * .12 + 1)) / 1.1) ** 2); sz = sz * (1 - .9 * sand) - swell * .9; sx = sx * (1 - .9 * sand); N = np.stack([-sx, np.ones_like(sx), -sz], -1); N /= np.linalg.norm(N, axis=-1, keepdims=True)
    # averaged over what a pixel cannot show: five normals inside the rest of the roughness
    col = np.zeros((len(D), 3)); sg = np.sqrt(rough)
    for o in (-1.6, -.8, 0, .8, 1.6): M = N + np.stack([np.zeros_like(sg), np.zeros_like(sg), o * sg], -1); M /= np.linalg.norm(M, axis=-1, keepdims=True); c_ = np.clip(-(D * M).sum(-1), .02, 1); r = D + 2 * c_[:, None] * M; r[:, 1] = np.abs(r[:, 1]); f = .02 + .98 * (1 - c_) ** 5; col += (sky(r, 1) * f[:, None] + np.array([.020, .045, .060]) * (1 - f[:, None])) * np.exp(-o * o / 2) / 2.09
    hv = D * -1 + SUN; hv /= np.linalg.norm(hv, axis=-1, keepdims=True); sp = np.zeros(len(D)); s2 = .0016 + rough + .0007; dz = hv[:, 2] / hv[:, 1] - N[:, 2] / N[:, 1]; dx = hv[:, 0] / hv[:, 1] - N[:, 0] / N[:, 1]; sp = np.exp(-(dz * dz + dx * dx * 1.0) / (2 * s2)) / (s2 * 60); col += np.array([2.6, 1.25, .45]) * np.clip(sp, 0, 6)[:, None] * (1 - .75 * sand)[:, None]
    sandc = np.array([.20, .125, .085]) * (.75 + .10 * noise(wx * 60, wz * 60, 8) + .12 * noise(wx * 3, wz * 5, 9))[:, None]; wet = ss(3.2, 6.4, wz + .5 * noise(wx * .5, wz * .7, 31)); r = D * [1, -1, 1]; c0 = -D[:, 1]; f = .03 + .97 * (1 - c0) ** 5; ref = sky(r, 1); sandl = sandc * (.95 - .45 * wet[:, None]) * np.array([1.2, .85, .75]) + ref * (f * (.25 + .75 * wet))[:, None] * .85
    col = mixc(col, sandl, sand); fo = noise(wx * 5, wz * 7, 41) * .5 + noise(wx * 14, wz * 17, 42) * .4 + noise(wx * 33, wz * 40, 43) * .25; line = np.exp(-((wz - shore - .10) / .13) ** 2) * 1.35 + .85 * np.exp(-((wz - shore - .75) / .45) ** 2) * ss(-.1, .9, fo); fm = np.clip(line * (.75 + .35 * fo), 0, 1); wash = np.exp(-np.clip(shore - wz, 0, 9) / .5) * (wz < shore) * .22; col = mixc(col, np.array([.80, .50, .42]), fm * .82); col = mixc(col, ref * .75 + .02, wash); crest = np.exp(-((wz - 12.6 - 1.1 * np.sin(wx * .12 + 1)) / .28) ** 2) * ss(.0, .7, noise(wx * .35, wz * .1, 51) + .35 * fo); col = mixc(col, np.array([.72, .46, .40]), crest * .75)
    haze = np.exp(-wz / 900.)[:, None]; col = col * haze + (1 - haze) * sky(np.stack([D[:, 0], np.full(len(D), .012), D[:, 2]], -1), 1) * .8; out[k] = col; im = film(out * .92); return im.reshape(H_, ssaa, W_, ssaa, 3).mean((1, 3))
def film(x): x = np.maximum(x, 0); y = x * (2.51 * x + .03) / (x * (2.43 * x + .59) + .14); y = np.clip(y, 0, 1); return np.where(y < .0031308, 12.92 * y, 1.055 * y ** (1 / 2.4) - .055)
def save(im, path, q=90): from PIL import Image; Image.fromarray((np.clip(im, 0, 1) * 255 + .5).astype('u1')).save(path, **({'quality': q} if path.endswith('jpg') else {})); print('PIC', path, flush=True)
if __name__ == '__main__':
    w, o = sys.argv[1], sys.argv[2]
    if w in ('sea', 'plates'): save(sea(), o + '/sea.png')
# ---------------------------------------------------------------- somebody's car
def pch(x, X, Y):
    from scipy.interpolate import PchipInterpolator; return PchipInterpolator(X, Y)(x)
def grid(name, V, attrs, mat, closed=False):
    import bpy; n, m = V.shape[:2]; i = np.arange(n * m).reshape(n, m); q = np.stack([i[:-1, :-1], i[:-1, 1:], i[1:, 1:], i[1:, :-1]], -1).reshape(-1, 4); me = bpy.data.meshes.new(name); me.from_pydata(V.reshape(-1, 3).tolist(), [], q.tolist()); [me.attributes.new(k, 'FLOAT', 'POINT').data.foreach_set('value', np.asarray(v, 'f').ravel()) for k, v in attrs.items()]; me.polygons.foreach_set('use_smooth', [True] * len(me.polygons)); me.materials.append(mat); o = bpy.data.objects.new(name, me); bpy.context.collection.objects.link(o); return o
def rr(a, b, ca, cb, ha, hb, r): "signed distance to a rounded box, negative inside"; qa, qb = np.abs(a - ca) - ha + r, np.abs(b - cb) - hb + r; return np.hypot(np.maximum(qa, 0), np.maximum(qb, 0)) + np.minimum(np.maximum(qa, qb), 0) - r
def poly(a, b, pts, r=0):
    "signed distance to a convex or simple polygon, negative inside, grown by r"
    P = np.array(pts, float); d = np.full(a.shape, 1e9); ins = np.zeros(a.shape, bool)
    for p, q in zip(P, np.roll(P, -1, 0)): e = q - p; t = np.clip(((a - p[0]) * e[0] + (b - p[1]) * e[1]) / (e @ e), 0, 1); d = np.minimum(d, np.hypot(a - p[0] - t * e[0], b - p[1] - t * e[1])); c = (p[1] > b) != (q[1] > b); ins ^= c & (a < (q[0] - p[0]) * (b - p[1]) / (q[1] - p[1] + 1e-12) + p[0])
    return np.where(ins, -d, d) - r
class Mat:
    def __init__(s, name): import bpy; s.m = bpy.data.materials.new(name); s.m.use_nodes = True; s.t = s.m.node_tree; s.b = s.t.nodes['Principled BSDF']; s.out = s.t.nodes['Material Output']
    def n(s, k, **v): x = s.t.nodes.new(k); [setattr(x, a, b) for a, b in v.items() if not a.startswith('i')]; return x
    def p(s, b=None, **k):
        b = b or s.b; nm = dict(col='Base Color', rough='Roughness', metal='Metallic', coat='Coat Weight', crough='Coat Roughness', trans='Transmission Weight', ior='IOR', alpha='Alpha', emi='Emission Strength', ecol='Emission Color', sheen='Sheen Weight', spec='Specular IOR Level')
        for a, v in k.items(): b.inputs[nm[a]].default_value = (*v, 1) if isinstance(v, tuple) else v
        return s
    def attr(s, k): x = s.n('ShaderNodeAttribute'); x.attribute_name = k; return x.outputs['Fac']
    def math(s, op, a, b=0.): x = s.n('ShaderNodeMath'); x.operation = op; [s.t.links.new(v, x.inputs[i]) if hasattr(v, 'is_linked') else setattr(x.inputs[i], 'default_value', v) for i, v in enumerate((a, b))]; return x.outputs[0]
    def over(s, shader, mask, new): x = s.n('ShaderNodeMixShader'); L = s.t.links.new; L(mask, x.inputs[0]); L(shader, x.inputs[1]); L(new, x.inputs[2]); return x.outputs[0]
    def bsdf(s, **k): x = s.n('ShaderNodeBsdfPrincipled'); s.p(x, **k); return x.outputs[0]
    def to(s, sh): s.t.links.new(sh, s.out.inputs[0]); return s.m
def paint(lines, regions, red=(.34, .003, .006)):
    "car paint; lines = gaps along the zero of a distance, regions = what lies inside a distance"
    M_ = Mat('paint'); M_.p(col=red, rough=.32, metal=.25, coat=1., crough=.03); sh = M_.b.outputs[0]
    for k, w in lines: sh = M_.over(sh, M_.math('LESS_THAN', M_.math('ABSOLUTE', M_.attr(k)), w), M_.bsdf(col=(.004, .004, .004), rough=.9))
    for k, edge, kw in regions:
        if edge: sh = M_.over(sh, M_.math('LESS_THAN', M_.attr(k), edge), M_.bsdf(col=(.012, .012, .013), rough=.5))
        sh = M_.over(sh, M_.math('LESS_THAN', M_.attr(k), 0.), M_.bsdf(**kw))
    return M_.to(sh)
def car():
    import bpy, math; from mathutils import Vector, Matrix
    Y = np.unique(np.concatenate([np.linspace(-2.2, 2.2, 260), -2.2 + .16 * np.linspace(0, 1, 30) ** 2, 2.2 - .14 * np.linspace(0, 1, 26) ** 2])); f = lambda *v: pch(Y, *zip(*v))
    w = f((-2.2, .50), (-2.17, .66), (-2.08, .79), (-1.9, .875), (-1.6, .918), (-1.32, .938), (-.9, .922), (-.3, .905), (.3, .905), (.85, .925), (1.3, .955), (1.7, .938), (2.0, .875), (2.12, .80), (2.18, .70), (2.2, .56)); zb = f((-2.2, .34), (-2.17, .25), (-2.05, .185), (-1.7, .165), (0, .16), (1.5, .17), (1.9, .23), (2.1, .34), (2.2, .48)); zs = f((-2.2, .49), (-2.15, .555), (-2.0, .625), (-1.7, .705), (-1.32, .765), (-.9, .770), (-.3, .775), (.4, .80), (.9, .845), (1.3, .875), (1.7, .872), (2.0, .85), (2.14, .80), (2.2, .70)); zt = f((-2.2, .50), (-2.15, .572), (-2.0, .652), (-1.7, .735), (-1.32, .795), (-.9, .845), (-.55, .872), (0, .88), (.9, .90), (1.3, .915), (1.7, .912), (2.0, .895), (2.10, .885), (2.16, .83), (2.2, .72))
    u = np.linspace(0, 1, 90); ring = np.array([(0, 0, 0), (.80, 0, 0), (.93, .03, 0), (.985, .16, 0), (.972, .42, 0), (1.0, .72, 0), (.985, .90, 0), (.93, 1.0, 0), (.80, 1.0, .42), (.55, 1.0, .82), (0, 1.0, 1.0)]); tt = np.linspace(0, 1, len(ring)); R_ = np.stack([pch(u, tt, ring[:, i]) for i in range(3)], 1); X = w[:, None] * R_[None, :, 0]; Z = zb[:, None] + (zs - zb)[:, None] * R_[None, :, 1] + (zt - zs)[:, None] * R_[None, :, 2]; YY = np.repeat(Y[:, None], len(u), 1); blis = .014 * np.exp(-((YY - .75) / .5) ** 2 - ((Z - .52) / .10) ** 2); X = X - blis * (X > .5)
    for s_, a in ((-1.32, .024), (1.30, .030)): X += a * np.exp(-((YY - s_) / .40) ** 2 - ((Z - .62) / .16) ** 2) * (X > .3)
    A = lambda X, s: dict(door=np.where(X > .55, poly(YY, Z, [(-.62, .245), (-.70, .60), (-.66, .90), (.46, .90), (.52, .60), (.38, .245)], .0), 1), hood=np.where((Z > .60) & (R_[None, :, 1] > .985), poly(X, YY, [(0, -2.02), (.42, -1.98), (.66, -1.70), (.74, -1.2), (.70, -.62), (0, -.66), (-.1, -1.3)]), 1), lamp=np.where(YY < -1.3, poly(X, YY, [(.50, -2.10), (.60, -2.03), (.815, -1.80), (.80, -1.62), (.70, -1.70), (.585, -1.90)], .008), 1), grille=np.where((YY < -1.9) & (Z < .52), poly(X, Z, [(-.1, .245), (.44, .245), (.54, .33), (.50, .425), (-.1, .435)], .01), 1), duct=np.where((YY < -1.8) & (Z < .52), poly(X, Z, [(.62, .27), (.735, .29), (.755, .40), (.65, .385)], .008), 1), vent=np.where(X > .6, poly(YY, Z, [(-.90, .50), (-.80, .50), (-.775, .66), (-.87, .66)], .006), 1), blink=np.where(X > .6, rr(YY, Z, -1.86, .50, .045, .014, .012), 1), tail=np.where(YY > 1.7, rr(X, Z, .62, .74, .17, .040, .03), 1), sill=np.where(X > .4, Z - .235, 1))
    lampk = dict(col=(.32, .34, .36), rough=.05, coat=1., crough=.0, metal=.7); blk = dict(col=(.006, .006, .007), rough=.55); mat = paint([('door', .0032), ('hood', .0030)], [('sill', 0, dict(col=(.02, .02, .021), rough=.45)), ('grille', .014, blk), ('duct', .010, blk), ('vent', .007, blk), ('blink', .004, dict(col=(.75, .22, .02), rough=.15, coat=1.)), ('tail', .010, dict(col=(.30, .004, .006), rough=.08, coat=1.)), ('lamp', .012, lampk)]); obs = []
    for s in (1, -1): V = np.stack([s * X, YY, Z], -1); V = V if s > 0 else V[:, ::-1]; at = {k: (v if s > 0 else v[:, ::-1]) for k, v in A(X, s).items()}; obs.append(grid('body', V[::-1], {k: v[::-1] for k, v in at.items()}, mat))
    # the wheels stand in round openings
    for o in obs:
        for y in (-1.32, 1.30): bpy.ops.mesh.primitive_cylinder_add(radius=.362, depth=3, location=(0, y, .335), rotation=(0, math.pi / 2, 0), vertices=96); c = bpy.context.object; c.hide_render = True; c.hide_viewport = False; b = o.modifiers.new('b', 'BOOLEAN'); b.object = c; b.operation = 'DIFFERENCE'; b.solver = 'EXACT' if 'EXACT' in b.bl_rna.properties['solver'].enum_items else b.solver; c.display_type = 'WIRE'
    G = np.linspace(-.72, 1.42, 180); g = lambda *v: pch(G, *zip(*v)); top = g((-.72, .845), (-.60, .895), (-.30, 1.050), (-.06, 1.165), (.12, 1.215), (.40, 1.232), (.68, 1.205), (1.0, 1.105), (1.28, .975), (1.42, .895)); wb = g((-.72, .60), (-.62, .74), (-.45, .800), (0, .825), (.6, .83), (1.0, .79), (1.3, .70), (1.42, .60)); base = g((-.72, .835), (0, .80), (.9, .83), (1.42, .885)); wt = g((-.72, .56), (-.30, .60), (.1, .585), (.6, .565), (1.0, .54), (1.42, .50)); v = np.linspace(0, 1, 100); kx = pch(v, [0, .06, .42, .52, .60, .74, 1], [0, .02, .74, .93, 1.12, 1.45, 2.]); kz = pch(v, [0, .06, .42, .52, .60, .74, 1], [0, .09, .80, .925, .968, .988, 1.]); h_ = (top - base)[:, None]; k = kx[None, :]; X2 = np.where(k <= 1, wb[:, None] + (wt - wb)[:, None] * np.clip(k, 0, 1), wt[:, None] * (2 - k)); Z2 = base[:, None] + h_ * kz[None, :]; Y2 = np.repeat(G[:, None], len(v), 1); half = np.maximum(wt, .001)[:, None]
    wind = poly(Y2, X2 / half, [(-.655, -.3), (-.655, .93), (-.34, .93), (-.075, .86), (-.055, -.3)], .0); wind = np.where(kz[None, :] > .55, wind, 1) ; wind = np.maximum(wind, -(np.where(X2 < half * .97, 0, 1) - .5) * -1 * .0); side_ = poly(Y2, Z2, [(-.36, .868), (-.10, 1.055), (.10, 1.135), (.42, 1.158), (.62, 1.135), (.88, 1.02), (.97, .905), (.80, .872)], .004); side_ = np.where((X2 > wt[:, None] * .97), side_, 1); post = np.where(side_ < .2, Y2 - .40 + (Z2 - 1) * -.10, 1); rear = poly(Y2, X2 / half, [(.74, -.3), (.74, .80), (1.20, .84), (1.24, -.3)], 0); rear = np.where(kz[None, :] > .9, rear, 1); gl = dict(col=(.012, .017, .018), rough=.0, coat=1., crough=0., spec=1.); m2 = paint([], [('wind', .030, gl), ('rear', .030, gl), ('side', .016, gl)]); t = Mat.__new__(Mat); t.m, t.t = m2, m2.node_tree; t.out = t.t.nodes['Material Output']; sh = t.out.inputs[0].links[0].from_socket; bk = t.over(sh, t.math('MULTIPLY', t.math('LESS_THAN', t.math('ABSOLUTE', t.attr('post')), .018), t.math('LESS_THAN', t.attr('side'), 0.)), t.bsdf(col=(.01, .01, .01), rough=.5)); t.to(bk)
    for s in (1, -1): V = np.stack([s * X2, Y2, Z2], -1); at = dict(wind=wind, rear=rear, side=side_, post=post); V, at = (V, at) if s > 0 else (V[:, ::-1], {k_: a[:, ::-1] for k_, a in at.items()}); obs.append(grid('roof', V[::-1], {k_: a[::-1] for k_, a in at.items()}, m2))
    fl = lambda n, c, r=.5, me=0, coat=0.: Mat(n).p(col=c, rough=r, metal=me, coat=coat).m; dark, rub, alu, chrome, disc, cal = fl('dark', (.008, .008, .009), .8), fl('rubber', (.014, .014, .015), .82), fl('alloy', (.46, .47, .49), .26, .95, .6), fl('chrome', (.8, .8, .82), .06, 1), fl('disc', (.25, .25, .26), .3, 1), fl('caliper', (.02, .02, .02), .4)
    def lathe(prof, y, x, s, m, n=96):
        a = np.linspace(0, 2 * np.pi, n + 1); P_ = np.array(prof, float); V = np.stack([np.broadcast_to(x + s * P_[:, 1:2], (len(P_), n + 1)), y + P_[:, :1] * np.cos(a), .335 + P_[:, :1] * np.sin(a)], -1); return grid('w', V if s > 0 else V[::-1], {}, m)
    for y, wd in ((-1.32, .118), (1.30, .138)):
        for s in (1, -1):
            x = s * (.925 - wd + (.015 if y < 0 else .035)); lathe([(.235, -wd), (.300, -wd), (.325, -wd + .02), (.334, -wd + .05), (.334, wd - .05), (.326, wd - .02), (.305, wd - .002), (.270, wd + .004), (.244, wd - .002), (.236, wd - .012)], y, x, s, rub); lathe([(.240, wd - .004), (.236, wd + .003), (.228, wd), (.222, wd - .02), (.215, wd - .09), (.212, -wd)], y, x, s, alu); lathe([(.165, wd - .10), (.165, wd - .125), (0, wd - .125)], y, x, s, disc); lathe([(.235, -wd + .02), (0, -wd + .02)], y, x, s, dark); lathe([(.040, wd - .03), (.036, wd - .012), (.012, wd - .010), (0, wd - .010)], y, x, s, alu, 32); lathe([(.072, wd - .060), (.066, wd - .030), (.036, wd - .026)], y, x, s, alu, 48)
            for i in range(5):
                for q in (-1, 1):
                    a = i * 2 * math.pi / 5 + .3 + q * .15; bpy.ops.mesh.primitive_cube_add(size=1); o = bpy.context.object; o.scale = (.030, .178, .026); o.data.materials.append(alu); b = o.modifiers.new('b', 'BEVEL'); b.width = .007; b.segments = 3; bpy.ops.object.shade_smooth(); r = .143; o.matrix_world = Matrix.Translation((x + s * (wd - .030), y + r * math.cos(a), .335 + r * math.sin(a))) @ Matrix.Rotation(a - q * .10, 4, 'X') @ Matrix.Rotation(-s * .09, 4, 'Z') @ Matrix.Diagonal((*o.scale, 1))
            bpy.ops.mesh.primitive_cube_add(size=1, location=(x + s * (wd - .10), y + (.13 if y < 0 else -.13), .37)); o = bpy.context.object; o.scale = (.05, .06, .13); o.data.materials.append(cal)
    bpy.ops.mesh.primitive_cube_add(size=1, location=(0, 0, .42)); o = bpy.context.object; o.scale = (1.30, 3.9, .34); o.data.materials.append(dark)
    for s in (1, -1):       # mirrors, handles, lamps behind their covers
        bpy.ops.mesh.primitive_uv_sphere_add(radius=1, segments=40, ring_count=20, location=(s * .955, -.37, .925)); o = bpy.context.object; o.scale = (.095, .060, .058); o.rotation_euler.z = s * .12; bpy.ops.object.shade_smooth(); o.data.materials.append(fl('mir', (.34, .003, .006), .3, .25, 1.)); bpy.ops.mesh.primitive_cube_add(size=1, location=(s * .845, -.39, .885)); o = bpy.context.object; o.scale = (.12, .035, .018); o.data.materials.append(dark); bpy.ops.mesh.primitive_uv_sphere_add(radius=1, location=(s * .918, .34, .705)); o = bpy.context.object; o.scale = (.010, .070, .012); o.data.materials.append(chrome)
        for q, (px, py, pz) in enumerate(((.655, -1.955, .612), (.725, -1.80, .672))): bpy.ops.mesh.primitive_uv_sphere_add(radius=.047 - .006 * q, location=(s * px, py, pz)); o = bpy.context.object; o.data.materials.append(chrome); bpy.ops.object.shade_smooth()
    for i in range(5): bpy.ops.mesh.primitive_cube_add(size=1, location=(0, -2.165 + .002 * i, .27 + i * .034)); o = bpy.context.object; o.scale = (.98 - .02 * abs(i - 2), .012, .005); o.data.materials.append(fl('bar', (.05, .05, .052), .35, .8))
    bpy.ops.mesh.primitive_cube_add(size=1, location=(0, -2.212, .375)); o = bpy.context.object; o.scale = (.305, .008, .105); b = o.modifiers.new('b', 'BEVEL'); b.width = .01; o.data.materials.append(fl('plate', (.72, .73, .75), .45))
def driveway(out, spp=64):
    import bpy, math, view; from mathutils import Vector
    view.reset(); s = bpy.context.scene; car(); body = [o for o in bpy.data.objects if not o.parent]; e = bpy.data.objects.new('car', None); bpy.context.collection.objects.link(e)
    for o in body: o.parent = e
    e.rotation_euler.z = math.radians(-34); e.location = (.25, 0, 0); TX = '/home/user/oyun/game/Assets/Art/Textures/'
    def tex(name, f, scale, tint=(1, 1, 1), rough=.8, bump=.0):
        m = Mat(name); m.p(rough=rough); i = m.n('ShaderNodeTexImage'); i.image = bpy.data.images.load(TX + f); c = m.n('ShaderNodeTexCoord'); mp = m.n('ShaderNodeMapping'); mp.inputs['Scale'].default_value = (scale, scale, scale); i.projection = 'BOX'; i.projection_blend = .1; x = m.n('ShaderNodeMix'); x.data_type = 'RGBA'; x.blend_type = 'MULTIPLY'; x.inputs[0].default_value = 1; x.inputs[7].default_value = (*tint, 1); L = m.t.links.new; L(c.outputs['Object'], mp.inputs[0]); L(mp.outputs[0], i.inputs[0]); L(i.outputs[0], x.inputs[6]); L(x.outputs[2], m.b.inputs['Base Color']); return m.m
    def box(p, sz, m, bev=0):
        bpy.ops.mesh.primitive_cube_add(size=1, location=p); o = bpy.context.object; o.scale = sz; bpy.ops.object.transform_apply(location=False, rotation=False, scale=True); o.data.materials.append(m)
        if bev: b = o.modifiers.new('b', 'BEVEL'); b.width = bev; b.segments = 2
        return o
    conc = tex('drive', 'concrete_a.jpg', .5, (1.05, 1.0, .93), .75); fl = lambda n, c, r=.6, **k: Mat(n).p(col=c, rough=r, **k).m; wall, white, roof, win, trunk = fl('siding', (.56, .49, .37)), fl('white', (.78, .77, .73), .5), fl('shingle', (.105, .092, .085), .95), fl('win', (.02, .028, .035), .04, coat=1.), fl('trunk', (.09, .06, .04), .95)
    box((0, 3, -.05), (7.4, 26, .1), conc)
    for y in (-2.4, 1.2, 4.8): box((0, y, .0005), (7.4, .018, .002), fl('joint', (.09, .085, .08), .95))
    g = Mat('lawn'); n = g.n('ShaderNodeTexNoise'); n.inputs['Scale'].default_value = 1.3; n.inputs['Detail'].default_value = 8; r = g.n('ShaderNodeValToRGB'); r.color_ramp.elements[0].color = (.035, .075, .012, 1); r.color_ramp.elements[1].color = (.12, .17, .035, 1); r.color_ramp.elements[0].position = .35; r.color_ramp.elements[1].position = .7; g.t.links.new(n.outputs[0], r.inputs[0]); g.t.links.new(r.outputs[0], g.b.inputs['Base Color']); g.p(rough=.9)
    rng = np.random.default_rng(2)
    def tufts(cx, cy, hx, hy, k, h=.055, m=g.m, z=0, w=.004):
        x, y = cx + rng.uniform(-hx, hx, k), cy + rng.uniform(-hy, hy, k); a = rng.uniform(0, 6.28, k); l = h * rng.uniform(.5, 1.2, k); d = np.stack([np.cos(a), np.sin(a)], 1); b = np.stack([x, y], 1); tip = b + rng.normal(0, .5, (k, 2)) * l[:, None]; V = np.stack([np.c_[b - d * w, np.full(k, z)], np.c_[b + d * w, np.full(k, z)], np.c_[tip, z + l]], 1).reshape(-1, 3); me = bpy.data.meshes.new('tuft'); me.from_pydata(V.tolist(), [], np.arange(3 * k).reshape(-1, 3).tolist()); me.materials.append(m); bpy.context.collection.objects.link(bpy.data.objects.new('tuft', me))
    for sx in (-1, 1): box((sx * 13.7, 3, -.045), (20, 26, .11), g.m); tufts(sx * 6.2, 1.2, 2.45, 5.6, 110000)
    # the house, twelve metres back: garage, front with two windows, a porch light nobody has switched on
    def house():
        box((-1.0, 11.5, 1.6), (7.6, 1, 3.2), wall); box((7.4, 13.2, 1.7), (9.4, 1, 3.4), wall)
        for i in range(24): z = .10 + i * .135; box((-1.0, 10.985, z), (7.6, .03, .012), fl('gap', (.36, .31, .23), .8)); box((7.4, 12.685, z), (9.4, .03, .012), fl('gap', (.36, .31, .23), .8))
        box((-1.3, 10.95, 1.2), (5.0, .1, 2.36), white, .02)
        for r in range(4):
            for c in range(5): box((-3.3 + c * 1.0, 10.89, .36 + r * .56), (.82, .04, .40), white, .035)
        for q in range(5): box((-3.3 + q * 1.0, 10.885, 2.04), (.72, .05, .30), win)
        box((-1.3, 10.9, 2.46), (5.3, .16, .14), white); box((-3.92, 10.9, 1.2), (.16, .16, 2.5), white); box((1.32, 10.9, 1.2), (.16, .16, 2.5), white)
        for x in (5.2, 9.0): box((x, 12.66, 1.75), (1.5, .08, 1.35), white, .02); box((x, 12.61, 1.75), (1.3, .04, 1.15), win); box((x, 12.58, 1.75), (.05, .05, 1.2), white); box((x, 12.58, 1.75), (1.3, .05, .05), white); [box((x + q * 1.0, 12.64, 1.75), (.38, .07, 1.4), fl('shutter', (.05, .075, .07), .6), .01) for q in (-1, 1)]
        for x, y, wx, z in ((-1.0, 11.6, 8.8, 3.2), (7.4, 13.3, 10.6, 3.4)):
            o = box((x, y - .2, z + 1.0), (wx, .22, 3.9), roof); o.rotation_euler.x = math.radians(-58); o.location = (x, y + .55, z + .88); box((x, y - 1.05, z - .06), (wx, .08, .20), white)
    house()
    lf = Mat('leaf').p(col=(.035, .070, .014), rough=.55).m; lf2 = Mat('leaf2').p(col=(.085, .115, .022), rough=.6).m
    def leaves(c, r, k, m, sz=.05):
        p = rng.normal(0, 1, (k, 3)); p /= np.linalg.norm(p, axis=1, keepdims=True); p = p * (rng.uniform(.72, 1.06, k) * (1 + .13 * np.sin(p[:, 0] * 5 + p[:, 2] * 7)))[:, None] * r + c; a, b = rng.normal(0, 1, (k, 3)), rng.normal(0, 1, (k, 3)); a /= np.linalg.norm(a, axis=1, keepdims=True); b = np.cross(a, b); b /= np.linalg.norm(b, axis=1, keepdims=True); V = np.stack([p - a * sz, p + b * sz * .5, p + a * sz, p - b * sz * .5], 1).reshape(-1, 3); me = bpy.data.meshes.new('leaf'); me.from_pydata(V.tolist(), [], np.arange(4 * k).reshape(-1, 4).tolist()); me.materials.append(m); bpy.context.collection.objects.link(bpy.data.objects.new('leaf', me))
    for x in np.arange(3.6, 11.5, 1.05): leaves(np.array([x, 11.7 + rng.uniform(-.1, .1), .55]), np.array([.62, .55, .60]), 5200, lf)
    for x in (-5.6, -6.7): leaves(np.array([x, 10.6, .5]), np.array([.65, .6, .6]), 5000, lf)
    box((0, 60, -.10), (260, 170, .02), g.m)
    for x in np.arange(-34, -4, 2.6): leaves(np.array([x, 25 + rng.uniform(-1, 1), 1.5 + rng.uniform(-.3, .5)]), np.array([1.9, 1.4, 2.2]), 5200, lf if rng.random() < .6 else lf2, .12)
    for x, y, h, r in ((-9.5, 12, 5.2, 2.6), (13.5, 11, 5.6, 2.8), (2.5, 24, 7.5, 3.8), (-5, 26, 7.8, 4.2), (10, 27, 7.5, 4.4), (-16, 20, 6.5, 4.4), (20, 21, 6.8, 4.6)):
        box((x, y, h * .4), (.35, .35, h * .8), trunk)
        for q in range(6): leaves(np.array([x, y, h]) + rng.normal(0, .42, 3) * r * [1, 1, .7], np.array([1, 1, .8]) * r * rng.uniform(.45, .7), 5200, lf if q % 2 else lf2, .13)
    w = bpy.data.worlds.new('w'); s.world = w; w.use_nodes = True; nt = w.node_tree; sk = nt.nodes.new('ShaderNodeTexSky'); ks = [i.identifier for i in sk.bl_rna.properties['sky_type'].enum_items]; sk.sky_type = next(k for k in ('NISHITA', 'MULTIPLE_SCATTERING', 'SINGLE_SCATTERING') if k in ks); sk.sun_elevation = math.radians(24); sk.sun_rotation = math.radians(212); sk.sun_intensity = .55; nt.links.new(sk.outputs[0], nt.nodes['Background'].inputs[0]); nt.nodes['Background'].inputs[1].default_value = .16
    s.cycles.max_bounces = 5; s.cycles.adaptive_threshold = .03; s.cycles.use_denoising = True; view.camera((-.55, -7.6, 1.28), (.12, 0, .66), 50, fstop=1.6); view.render(out + '/drive.png', W_, H_, spp, float(os.environ.get('EXP', '0'))); print('PIC drive')
if __name__ == '__main__' and sys.argv[1] in ('car', 'plates'): driveway(sys.argv[2], int(sys.argv[3]) if len(sys.argv) > 3 else 64)
# ---------------------------------------------------------------- he, as he cut himself out: the lamp of his room on him, from the wrong side
def him(out, spp=64):
    import bpy, math, view, review as rv, p2_moves as pm, p2_rigs, anim, export as ex; from mathutils import Vector, Matrix; from paths import OUT; sys.path.insert(0, os.path.dirname(__file__)); from p2_strip import pose
    def selfie(t=0):
        z = anim.HEAD['Hips'][2]; return pm.mix(pm.stand(), **pm.W((.0, .01, z - .012), (-2, -10, 3), ((.215, -.10, .90), (-.08, -.2, -1), (-1, -.05, .05), (.5, 1, -.2), .3), ((-.560, -.385, 1.440), (-.30, -.85, .35), (.20, -.30, -.90), (-.55, .3, -1), (.12, .30, .40, .46)), spine=(-2, -6, 2), chest=(-3, -5, 2), gaze=(-3, -6, -9), rsh=(4, 8)))
    for n, w, h in (('him_1', 900, 720), ('him_2', 420, 720)):
        view.reset(); s = bpy.context.scene; s.render.film_transparent = True; view.world((.5, .5, .5), .10); arm, objs = rv.load('Danny', OUT); p2_rigs.use('Danny'); [setattr(o, 'hide_render', True) for o in objs if 'Backpack' in o.name]
        if n == 'him_1': pose(arm, 'Danny', selfie()); rv.key(objs, smile=.80, mouth_open=.10, brow_up=.35)
        else: pose(arm, 'Danny', pm.MOVES['pose_finger_guns']['f'](.75, 5.2)); rv.key(objs, smile=.70, brow_up=.45, look_l=.1)
        bpy.context.view_layer.update(); hd = rv.headpos(arm); L = lambda p, t, e, sz, c: view.light('AREA', p, t, e, sz, c)
        if n == 'him_1': c = hd + Vector((0, 0, .02)); fw = (arm.matrix_world.to_3x3() @ arm.pose.bones['Head'].matrix.to_3x3() @ arm.pose.bones['Head'].bone.matrix_local.to_3x3().inverted() @ Vector((0, 0, 1))).normalized(); print('looks', fw); L(c + Vector((-1.1, -1.1, .7)), c, 34, .4, (1, .80, .54)); L(c + Vector((.9, -1.6, .1)), c, 12, 1.2, (.80, .88, 1)); e = c + Vector((0, 0, .06)) + fw * .98; view.camera(e, c + Vector((-.02, 0, -.075)), 31)
        else: arm.rotation_euler.z += math.radians(8); c = Vector((0, 0, 1.1)); L(c + Vector((-1.5, -1.6, 1.3)), c, 105, .5, (1, .80, .54)); L(c + Vector((1.6, -2.2, .3)), c, 34, 1.5, (.80, .88, 1)); view.camera((0, -5.2, 1.30), (0, 0, .90), 88)
        s.render.image_settings.color_mode = 'RGBA'; view.render(f'{out}/{n}.png', w, h, spp, .1); print('PIC', n)
def blur(a, r): from scipy.ndimage import gaussian_filter; return gaussian_filter(a, (r, r, 0) if a.ndim == 3 else r)
def join(out, dst):
    from PIL import Image, ImageDraw, ImageFont; import glob
    L = lambda n: np.asarray(Image.open(f'{out}/{n}.png').convert('RGBA'), 'f') / 255; lum = lambda x: (x @ np.array([.30, .59, .11], 'f'))[..., None]; font = next(iter(glob.glob('/usr/share/fonts/truetype/*/*Sans-Bold.ttf') + glob.glob('/usr/share/fonts/truetype/*/*Bold*.ttf')), None); rng = np.random.default_rng(1)
    def jpg(x, p, q): save(np.clip(x + rng.normal(0, .006, x.shape), 0, 1), f'{dst}/{p}.jpg', q)
    for i, (n, keep) in enumerate((('sea', 1.), ('drive', 1.)), 1):
        base = L(n)[..., :3]; m = Image.new('L', (W_ * 2, H_ * 2), 0); t = Image.new('L', (520, 110), 0); ImageDraw.Draw(t).text((260, 55), 'PREVIEW', fill=255, font=ImageFont.truetype(font, 78) if font else None, anchor='mm'); t = t.rotate(24, expand=True, resample=Image.BICUBIC)
        for x, y in ((.20, .72), (.50, .42), (.80, .70)): m.paste(255, (int(x * W_ * 2 - t.size[0] / 2), int(y * H_ * 2 - t.size[1] / 2)), t)
        mk = np.asarray(m.resize((W_, H_), Image.LANCZOS), 'f')[..., None] / 255; edge = np.clip(blur(mk, 1.6) * 1.4 - mk, 0, 1); st = lum(base) + (base - lum(base)) * .90; st = st * (1 - edge * .28); st = st * (1 - mk * .46) + mk * .46; jpg(st, f'ui_gallery_posted_{i}_stock', 84)
        # his: the mark is wiped away with a soft finger, not very well, and everything is pushed until it burns
        x = base * (1 - mk * .46) + mk * .46; yy, xx = np.mgrid[0:H_, 0:W_].astype('f'); wip = np.zeros((H_, W_, 1), 'f')
        for a, b in ((.20, .72), (.50, .42), (.80, .70)): u = (xx - a * W_) * np.cos(np.radians(24)) - (yy - b * H_) * np.sin(np.radians(24)); v = (xx - a * W_) * np.sin(np.radians(24)) + (yy - b * H_) * np.cos(np.radians(24)); wip = np.maximum(wip, (ss(1.25, .85, np.abs(u) / 105) * ss(1.5, .8, np.abs(v) / 24))[..., None])
        from scipy.ndimage import uniform_filter1d, map_coordinates
        sm_ = blur(uniform_filter1d(base * .80 + x * .20, 46, axis=1), 4); sw = map_coordinates(noise(xx / 34, yy / 34, 3)[..., None][..., 0], [yy, xx], order=1)[..., None]; x = x * (1 - wip) + (sm_ + .016 * sw) * wip; x = lum(x) + (x - lum(x)) * (1.62 if i == 1 else 1.34); x = np.clip((x - .5) * 1.16 + .5, 0, 1)
        h = L(f'him_{i}'); a = h[..., 3:]; c = h[..., :3]; c = np.where(a > .01, c, 1)
        # cut out by hand: a little too far outside in places, a hard edge, a light rim of the wall that was behind him
        hh, ww = a.shape[:2]; y2, x2 = np.mgrid[0:hh, 0:ww].astype('f'); g = 1.5 + 1.8 * np.clip(noise(x2 / 40, y2 / 40, 9), -1, 1); wide = np.clip((blur(a, 2.2) - .30 + .05 * g[..., None] - .10) * 3.2, 0, 1); rim = np.array([.70, .66, .58], 'f'); lay = rim * (1 - a) + c * a; lay = lum(lay) + (lay - lum(lay)) * 1.12; px, py = ((-40, 0) if i == 1 else (28, 6)); X0, X1 = max(px, 0), min(px + ww, W_); s_ = slice(X0 - px, X1 - px); hy = min(hh, H_ - py)
        x[py:py + hy, X0:X1] = x[py:py + hy, X0:X1] * (1 - wide[:hy, s_]) + lay[:hy, s_] * wide[:hy, s_]; r = np.hypot((xx / W_ - .5) * 1.1, yy / H_ - .5)[..., None]; jpg(x * (1 - .28 * ss(.38, .8, r)), f'ui_gallery_posted_{i}', 78)
if __name__ == '__main__':
    if sys.argv[1] == 'him': him(sys.argv[2], int(sys.argv[3]) if len(sys.argv) > 3 else 64)
    if sys.argv[1] == 'join': join(sys.argv[2], sys.argv[3])
