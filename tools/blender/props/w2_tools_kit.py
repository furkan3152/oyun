"""Painted props: one unique unwrap per prop and hand-painted-looking textures made by rule (numpy), gathered in shared 4096 atlases.
A builder uses surface names 'H|kind|colour|key=value...' instead of materials; hprop() then unwraps, paints wear where it has a cause (edges, hands, drips, floor)
and swaps the names for the two materials of the atlas: mat_<atlas> (paint, plastic, wood, cloth) and mat_<atlas>_metal (bare metal, metallic 1).
The paint of each prop is a tile in the cache folder; `python w2_tools_kit.py` puts all tiles into the atlases of game/Assets/Art/Props/Textures.
Kinds: paint metal plastic rubber wood cloth leather paper print porcelain card foam bone. Causes: p.fx.append((kind, ...)), see fx()."""
import os, sys, json, math, hashlib, zlib, random
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
import numpy as np
from PIL import Image
Image.MAX_IMAGE_PIXELS = None
SLOTS = os.path.join(HERE, 'w2_tools_slots.json'); TILES = os.environ.get('OW_W2_TILES', os.path.expanduser('~/.cache/ow_props_w2/tiles')); TEXDIR = os.path.join(HERE, '..', '..', '..', 'game/Assets/Art/Props/Textures')
ATLAS = dict(tools='T_w2_tools', house='T_w2_house', back='T_w2_back', store='T_w2_store', wash='T_w2_wash'); AS = 4096
def hexc(h): return np.array([int(h[i:i + 2], 16) for i in (0, 2, 4)], np.float32) / 255
def slot(name, atlas, size):
    """place of a prop in its atlas, first come first served, kept in w2_tools_slots.json"""
    import fcntl
    with open(TILES + '/.lock', 'w') as lk: fcntl.flock(lk, fcntl.LOCK_EX); return _slot(name, atlas, size)
def _slot(name, atlas, size):
    d = json.load(open(SLOTS)) if os.path.exists(SLOTS) else {}
    if name in d and d[name][0] == atlas and d[name][3] == size: return d[name]
    d.pop(name, None); g = np.zeros((AS // 256,) * 2, bool)
    for a, x, y, s in d.values():
        if a == atlas: g[y // 256:(y + s) // 256, x // 256:(x + s) // 256] = True
    k = size // 256
    for y in range(0, g.shape[0], k):
        for x in range(0, g.shape[1], k):
            if not g[y:y + k, x:x + k].any(): d[name] = [atlas, x * 256, y * 256, size]; json.dump(d, open(SLOTS, 'w'), indent=0, sort_keys=True); return d[name]
    raise SystemExit(f'atlas {atlas} is full at {name}')
def compose(only=None):
    d = json.load(open(SLOTS)); n = 0
    for a, tex in ATLAS.items():
        if only and a not in only: continue
        items = {k: v for k, v in d.items() if v[0] == a}
        if not items: continue
        A = np.full((AS, AS, 3), 110, np.uint8); N = np.empty((AS, AS, 3), np.uint8); N[:] = (128, 128, 255); S = np.full((AS, AS), 100, np.uint8); miss = []
        for k, (_, x, y, s) in items.items():
            f = f'{TILES}/{k}'
            if not os.path.exists(f + '_a.png'): miss.append(k); continue
            A[y:y + s, x:x + s] = np.asarray(Image.open(f + '_a.png')); N[y:y + s, x:x + s] = np.asarray(Image.open(f + '_n.png')); S[y:y + s, x:x + s] = np.asarray(Image.open(f + '_s.png')); n += 1
        if miss: print('no tile yet:', *miss)
        Image.fromarray(A).save(f'{TEXDIR}/{tex}_A.jpg', quality=92, subsampling=0); Image.fromarray(N).save(f'{TEXDIR}/{tex}_N.jpg', quality=93, subsampling=0)
        s = Image.fromarray(S).resize((AS // 2,) * 2, Image.BOX); z = Image.new('L', s.size, 0); Image.merge('RGBA', (z, z, z, s)).save(f'{TEXDIR}/{tex}_MS.png', optimize=False, compress_level=6)
        print('atlas', tex, len(items) - len(miss), 'props, used', round(sum(v[3] ** 2 for v in items.values()) / AS ** 2, 2), flush=True)
if __name__ == '__main__': os.makedirs(TILES, exist_ok=True); compose(sys.argv[1:]); sys.exit()

import bpy, bmesh, lib, mats
from lib import *
from mats import MATS, M
from scipy.ndimage import map_coordinates, distance_transform_edt, gaussian_filter
from scipy.spatial import cKDTree
from scipy.sparse import coo_matrix
from scipy.sparse.csgraph import connected_components
for a, t in ATLAS.items():
    for m, me in (('', 0.), ('_metal', 1.)): MATS[f'mat_w2_{a}{m}'] = dict(M('FFFFFF', me, 1.0, f'{t}_A.jpg', f'{t}_N.jpg', 1.0, 1.0, detail=.25 if a == 'tools' else .45, ms=f'{t}_MS.png'))
MATS['mat_mirror'] = M('D9DEDC', 1.0, .97, detail=.25); MATS['mat_clear_smoke'] = M('4A4038', smooth=.93, alpha=.55, detail=.3); MATS['mat_strawstuff'] = MATS['mat_pal_matte'] | dict(doubleSided=True)
_old_material = lib.material
def _material(name):
    """preview of the painted materials with the same formula as the game: smoothness = map alpha x value"""
    if not name.startswith('mat_w2_') or name in bpy.data.materials or not MATS[name]['metallicSmoothnessMap']: return _old_material(name)
    for k in ('baseMap', 'normalMap', 'metallicSmoothnessMap'):
        if not os.path.exists(f'{TEXDIR}/{MATS[name][k]}'): Image.new('RGBA' if k[0] == 'm' else 'RGB', (8, 8), (128, 128, 255, 100) if k[0] == 'm' else (128, 128, 255)).save(f'{TEXDIR}/{MATS[name][k]}')
    m = _old_material(name); nt = m.node_tree; b = next(n for n in nt.nodes if n.type == 'BSDF_PRINCIPLED')
    ms = next(n for n in nt.nodes if n.type == 'TEX_IMAGE' and n.image and n.image.name.startswith(MATS[name]['metallicSmoothnessMap'][:-4])); x = nt.nodes.new('ShaderNodeMath'); x.operation = 'SUBTRACT'; x.inputs[0].default_value = 1; nt.links.new(ms.outputs['Alpha'], x.inputs[1]); nt.links.new(x.outputs[0], b.inputs['Roughness'])
    if MATS[name]['surface'] == 'cutout':
        a = next(n for n in nt.nodes if n.type == 'TEX_IMAGE' and n.image and n.image.name.startswith(MATS[name]['baseMap'][:-4])); g = nt.nodes.new('ShaderNodeMath'); g.operation = 'GREATER_THAN'; g.inputs[1].default_value = .5; nt.links.new(a.outputs['Alpha'], g.inputs[0]); nt.links.new(g.outputs[0], b.inputs['Alpha'])
    return m
lib.material = _material
# ------------------------------------------------------------------ noise in space
_vol = np.random.default_rng(11).random((48, 48, 48)).astype(np.float32)
def noise(P, s, o=0): return map_coordinates(_vol, ((P * s + o * 7.31 + 3.7) % 48).T, order=1, mode='grid-wrap')
def fbm(P, s, n=4, o=0):
    r = 0; k = 0
    for i in range(n): r = r + noise(P, s * 2.03 ** i, o + i) * .55 ** i; k += .55 ** i
    return r / k
def sst(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def mixc(a, b, t): return a + (b - a) * t[:, None]
def scratches(c, P, k, o=0):
    """thin lines in a few directions, in space, so they run over edges like real ones"""
    out = np.zeros(len(P), np.float32); r = np.random.default_rng(o + 5)
    for i in range(4):
        d = r.normal(size=3); d /= np.linalg.norm(d); e = np.cross(d, r.normal(size=3)); e /= np.linalg.norm(e); q = np.stack([P @ d * 6, P @ e * k, P @ np.cross(d, e) * k], 1); v = np.abs(noise(q, 1, o + i) - .5); m = noise(P, 9, o + 20 + i); out = np.maximum(out, (1 - sst(.002, .010, v)) * sst(.55, .75, m))
    return out
# ------------------------------------------------------------------ surfaces: return colour, smoothness, height in metres
class C: pass
def tone(c, col, k=1.):
    """broad painter's variation: a little warmer and lighter above, cooler below, slow cloud of value"""
    t = c.zrel; v = 1 + k * (.10 * (c.n_big - .5) + .07 * (t - .5) + c.crnd * .05); a = col[None, :] * v[:, None]; a = a * (1 + k * np.stack([.020 * (t - .5), 0 * t, -.030 * (t - .5)], 1)); return a
def dirt(c, a, s, amt, col='2B241B', lo=.42, nz=.55):
    d = np.clip(sst(lo, 1.0, 1 - c.ao + nz * (c.n_mid - .5)) * amt, 0, .92); return mixc(a, hexc(col)[None], d), s * (1 - .55 * d), d
def k_paint(c, col, under='8B8E90', chip=.5, gloss=.55, rust=.0, grime=.5, peel=1.):
    P = c.P; a = tone(c, hexc(col)); s = np.full(len(P), gloss, np.float32) * (1 - .16 * (c.n_mid - .5)); wn = fbm(P, 150 / c.kk ** .5, 3, 3) * .65 + fbm(P, 38 / c.kk ** .5, 2, 33) * .35; reach = (.0110 * chip * np.clip(wn - .40, 0, 1) ** 1.35 * (1 + 1.8 * c.hand + 1.4 * c.scuff)) * c.kk + 1e-6; w = 1 - sst(reach * .75, reach * 1.05 + .00006 * c.kk, c.ed); rub = fbm(P, 60 / c.kk ** .6, 4, 63); w = np.maximum(w, sst(.70, .735, rub * .62 + .36 * c.hand + .12 * chip * c.hand) * (c.hand > .02))
    spots = sst(.80 - .10 * chip, .83 - .10 * chip, fbm(P, 60, 3, 9)) * (.25 + c.scuff * 2.2 + c.hand * .5); sc = scratches(c, P, 260 / c.kk ** .5, 2) * np.clip(.35 * chip + c.scuff + c.hand * .4, 0, 1); w = np.clip(w + spots * chip, 0, 1)
    halo = np.clip((1 - sst(reach, reach * 2.4 + .0004, c.ed)) - w, 0, 1); a = a * (1 - .18 * halo[:, None]); u = hexc(under)[None] * (.82 + .36 * noise(P, 300, 5))[:, None]
    if rust: r = sst(.62 - .3 * rust, .80 - .2 * rust, fbm(P, 38, 4, 14) * .7 + .3 * (1 - c.ao)); u = mixc(u, hexc('6E3B1E')[None] * (.7 + .6 * noise(P, 180, 8))[:, None], np.clip(r * 1.4, 0, 1)); a = mixc(a, hexc('8A5630')[None], np.clip(halo * 1.5 + spots * 0, 0, 1) * r * .8)
    a = mixc(a, u, w); a = a * (1 + .30 * (sc * (1 - w)))[:, None]; s = s * (1 - w) + w * (.42 - .3 * rust); s = s - .2 * sc; a, s, d = dirt(c, a, s, grime); h = -w * .00011 * c.kk - sc * .00003 + peel * .000010 * (noise(P, 420, 6) - .5) * c.kk; return a, s, h
def k_metal(c, col, gloss=.62, tarnish=.4, rust=.0, brushed=0., grime=.45):
    P = c.P; a = tone(c, hexc(col), .7); n = fbm(P, 30, 4, 4); t = sst(.45, .8, n * .6 + (1 - c.ao) * .55) * tarnish; pol = np.clip((1 - sst(.0003, .0016 * c.kk, c.ed)) * .7 + c.hand * .8, 0, 1); a = mixc(a, a * np.array([.55, .50, .44], np.float32), t * (1 - .7 * pol)); a = a * (1 + .12 * pol)[:, None]
    sc = scratches(c, P, 420 / c.kk ** .5, 7); s = gloss * (1 - .30 * (n - .5)) * (1 - .55 * t) + .10 * pol - .22 * sc
    if brushed: q = P.copy(); q[:, 2] *= 34; s = s - brushed * .25 * (noise(q, 12, 2) - .5); a = a * (1 + brushed * .10 * (noise(q, 16, 3) - .5))[:, None]
    h = -sc * .00003 + .000006 * noise(P, 500, 1)
    if rust: r = sst(.70 - .36 * rust, .86 - .30 * rust, fbm(P, 26, 5, 14) * .72 + .28 * (1 - c.ao) + .1 * c.wet); rc = hexc('5E3018')[None] * (.65 + .8 * noise(P, 150, 8))[:, None]; a = mixc(a, rc, r); s = s * (1 - .8 * r); h = h + r * .00008 * noise(P, 240, 3)
    a, s, d = dirt(c, a, s, grime, '1E1913'); return a, s, h
def k_plastic(c, col, gloss=.55, yellow=.0, scuff=.4, grime=.5, grain=0.):
    P = c.P; a = tone(c, hexc(col)); y = sst(.25, .85, fbm(P, 5, 3, 21) * .5 + .5 * c.zrel) * yellow; a = mixc(a, a * np.array([1.02, .90, .62], np.float32), y); reach = (.0003 + .0022 * scuff * np.clip(fbm(P, 120, 3, 3) - .35, 0, 1)) * c.kk; w = (1 - sst(reach * .6, reach * 1.3, c.ed)) * .8; sc = scratches(c, P, 330 / c.kk ** .5, 12) * np.clip(scuff * .7 + c.scuff + .3 * c.hand, 0, 1)
    lum = a @ np.array([.3, .6, .1], np.float32); li = np.where(lum < .45, 1.0, -.35); a = a + ((w * .16 + sc * .13) * li)[:, None]; s = gloss * (1 - .22 * (c.n_mid - .5)) - .20 * w - .18 * sc + .14 * c.hand; a, s, d = dirt(c, a, s, grime); h = -w * .00003 - sc * .00003 + grain * .00006 * noise(P, 700, 4); return a, s, h
def k_rubber(c, col, gloss=.25, grime=.35): a, s, h = k_plastic(c, col, gloss, 0, .5, grime); d = sst(.5, .8, c.n_mid) * .10; return a + d[:, None], s, h + .00002 * noise(c.P, 500, 2)
def k_wood(c, col, dark='4A2E1A', axis=0, gloss=.42, ring=70., wear=.5, grime=.5, paint=None):
    """solid wood: rings around a tilted axis, so end grain and side grain agree"""
    P = c.P * 1.; ax = 'xyz'.index(axis) if isinstance(axis, str) else int(axis); o = [i for i in range(3) if i != ax]; q = P + .010 * (np.stack([fbm(P * [.25 if i == ax else 1 for i in range(3)], 14, 3, 31 + i) for i in range(3)], 1) - .5); r = np.hypot(q[:, o[0]] + .031 + c.crnd * .05, q[:, o[1]] - .043 + c.crnd * .07) + q[:, ax] * .02; f = (r * ring) % 1; g = sst(0, .75, f) * (1 - sst(.85, 1, f)); fib = P.copy(); fib[:, ax] *= .05; fine = noise(fib, 900 / c.kk ** .5, 2) * .6 + noise(fib, 380 / c.kk ** .5, 3) * .4
    a = mixc(hexc(col)[None] * np.ones((len(P), 1), np.float32), hexc(dark)[None], np.clip(.42 * g + .38 * (fine - .42), 0, 1)); a = a * (1 + .10 * (c.n_big - .5))[:, None]; reach = (.0005 + .005 * wear * np.clip(fbm(P, 70, 3, 3) - .3, 0, 1)) * c.kk; w = (1 - sst(reach * .4, reach * 1.6, c.ed)) * wear; a = mixc(a, a * 1.18 + .05, w); s = np.clip(gloss * (1 - .7 * w) * (1 - .25 * fine), 0, 1); hs = c.hand; a = mixc(a, a * np.array([.62, .55, .48], np.float32), hs * .75 * sst(.25, .7, fine * .5 + .5 * c.n_mid + .15)); s = s + .16 * hs; h = -.00005 * fine * c.kk - .00004 * w
    if paint: k = sst(.0, .0035 * wear * c.kk + 1e-5, c.ed + .003 * (c.n_mid - .5) * c.kk) * (1 - sst(.70, .74, fbm(P, 55, 3, 17)) * wear); a = mixc(a, tone(c, hexc(paint)) * (1 - .10 * fine)[:, None], k); s = s * (1 - k) + .45 * k; h = h + k * .00010
    a, s, d = dirt(c, a, s, grime); return a, s, h
def k_cloth(c, col, col2=None, scale=1., weave=1., gloss=.10, fade=.35, grime=.5, stripe=0.):
    P = c.P; f = 1500 / scale / c.kk ** .5; w0 = weave; weave = weave * np.clip((pi / f / c.mpt - 1.8) / 3, 0, 1); u = np.abs(np.sin(P @ np.array([.87, .5, .02]) * f)) ; v = np.abs(np.sin(P @ np.array([-.3, .52, .80]) * f)); th = (u * v) * weave; a = tone(c, hexc(col), 1.3); a = mixc(a, a * .62, (1 - th) * .5 * np.minimum(1, weave) + .30 * np.maximum(0, min(1, w0) - weave)); fd = np.clip(fade * (fbm(P, 9, 4, 23) * .7 + .5 * (1 - sst(0, .004 * c.kk, c.ed))), 0, 1); g = a @ np.array([.3, .6, .1], np.float32); a = mixc(a, (g[:, None] * .6 + .32) * np.array([1.0, .97, .90], np.float32), fd * .55)
    if col2: a = mixc(a, hexc(col2)[None], sst(.55, .62, fbm(P, stripe or 18, 2, 40)))
    a, s, d = dirt(c, a, np.full(len(P), gloss, np.float32), grime * .62, '4A3D2C', .30, .16); a = a * (1 - .20 * c.hand)[:, None]; return a, s, .00010 * th * c.kk
def k_leather(c, col, gloss=.42, grime=.45): P = c.P; n = np.abs(noise(P, 260, 3) - .5) * 2; m = np.abs(noise(P, 520, 5) - .5) * 2; a = tone(c, hexc(col), 1.4); e = 1 - sst(.0004, .0035 * c.kk, c.ed + .001 * c.n_mid); a = mixc(a, a * 1.25 + .05, e * .7); a = a * (.86 + .22 * n)[:, None]; a, s, d = dirt(c, a, gloss * (.8 + .4 * n) + .12 * c.hand, grime); return a, s, .00012 * n + .00005 * m
def k_paper(c, col, gloss=.10, grime=.35): P = c.P; a = tone(c, hexc(col), .8) * (1 + .035 * (noise(P, 800, 2) - .5))[:, None]; e = 1 - sst(.0002, .004 * c.kk, c.ed + .003 * (c.n_mid - .5)); a = mixc(a, a * np.array([.86, .78, .62], np.float32), e * .5); a, s, d = dirt(c, a, np.full(len(P), gloss, np.float32), grime, '5A4A34', .35); return a, s, .000010 * noise(P, 600, 2)
def k_card(c, col, gloss=.12, grime=.45, flute=1.):
    a, s, h = k_paper(c, col, gloss, grime); P = c.P; r = np.sin(P[:, 0] * 900) * .5 + .5; w = 1 - sst(.0005, .004 * c.kk, c.ed + .004 * (fbm(P, 60, 2, 3) - .5)); a = mixc(a, a * 1.12 + .04, w * .8); return a * (1 - .03 * r * flute)[:, None], s, h + .00003 * r * flute
def k_porcelain(c, col, gloss=.90, craze=.4, lime=.3, grime=.35):
    P = c.P; a = tone(c, hexc(col), .55); cr = np.abs(noise(P, 55, 3) - .5); cr2 = np.abs(noise(P, 90, 8) - .5); k = np.maximum(1 - sst(.0, .010, cr), 1 - sst(0, .008, cr2)) * sst(.45, .75, fbm(P, 6, 3, 9)) * craze; a = mixc(a, hexc('8C7B60')[None], k * .5); l = sst(.48, .78, fbm(P, 24, 4, 17) * .7 + .35 * (1 - c.ao)) * lime; a = mixc(a, hexc('B9AE96')[None], l * .55); s = gloss * (1 - .45 * l) - .1 * k; a, s, d = dirt(c, a, s, grime, '4C4130', .5); return a, s, -k * .00002 + l * .00002
def k_foam(c, col, cell=1., grime=.2): P = c.P; n = noise(P, 520 * cell / c.kk ** .5, 3); m = noise(P, 1200 * cell / c.kk ** .5, 6); a = tone(c, hexc(col), .9) * (.80 + .30 * n + .12 * m)[:, None]; a, s, d = dirt(c, a, np.full(len(P), .05, np.float32), grime, '1A1816', .55); return a, s, .00055 * n * c.kk ** .5
def k_bone(c, col, gloss=.62, chip=.5, under='B9AC93', grime=.5):
    """old lacquer over fibreglass: yellowed, hair cracks, chips down to the matt grey-white body"""
    P = c.P; a = tone(c, hexc(col), 1.0); y = fbm(P, 11, 4, 5); a = mixc(a, a * np.array([.95, .84, .62], np.float32), sst(.4, .8, y) * .6); cr = np.abs(fbm(P, 42, 2, 3) - .5); k = (1 - sst(0, .006, cr)) * sst(.48, .62, fbm(P, 10, 3, 12)); a = mixc(a, hexc('4A3826')[None], k * .65); ch = sst(.795 - .13 * chip, .802 - .13 * chip, fbm(P, 62, 3, 19) + .10 * c.chip); e = np.clip(sst(.765 - .13 * chip, .80 - .13 * chip, fbm(P, 62, 3, 19) + .10 * c.chip) - ch, 0, 1); a = mixc(a, a * .6, e * .7); a = mixc(a, hexc(under)[None] * (.85 + .25 * noise(P, 300, 3))[:, None], ch); s = gloss * (1 - .5 * k) * (1 - .75 * ch) + .10 * c.hand; a, s, d = dirt(c, a, s, grime, '33291C', .38); return a, s, -ch * .00022 - k * .00004
def k_fur(c, col, grime=.6, mat_=.5, bald=.2, scale=1.):
    """short pile, thirty years old: strands hang down, clumps where hands were, base cloth where it is worn through"""
    P = c.P; q = P * [1., 1., .16] * (1 / scale); st = noise(q, 420, 3) * .6 + noise(q, 190, 5) * .4; cl = fbm(P * [1, 1, .5], 34 / scale, 3, 7); a = tone(c, hexc(col), 1.6); a = a * (.62 + .62 * st * (.6 + .6 * cl))[:, None]; m = sst(.50, .75, cl) * mat_; a = mixc(a, a * np.array([.66, .60, .52], np.float32), m); b = sst(.66 - .10 * bald, .74 - .10 * bald, fbm(P, 16 / scale, 4, 11) + .25 * c.hand + .1 * c.scuff) * min(1, bald * 3); a = mixc(a, hexc('8E7A56')[None] * (.8 + .3 * c.n_mid)[:, None], b * .7); a, s, d = dirt(c, a, np.full(len(P), .06, np.float32), grime * .70, '4A3718', .30, .18); return a, s, (.0010 * st * (.5 + cl)) * (1 - b) * scale
KITV = b'4'   # raise when the paint rules change: repaints everything
KIND = dict(paint=k_paint, metal=k_metal, plastic=k_plastic, rubber=k_rubber, wood=k_wood, cloth=k_cloth, leather=k_leather, paper=k_paper, card=k_card, porcelain=k_porcelain, foam=k_foam, bone=k_bone, fur=k_fur)
IMGS = {}   # name -> PIL image for 'H|print|name'
def picture(name):
    if name not in IMGS: import w2_tools_ink as ink; IMGS[name] = ink.make(name)
    return IMGS[name]
def k_print(c, img, gloss=.40, grime=.30, wear=.4, relief=0.):
    I = np.asarray(picture(img).convert('RGB'), np.float32) / 255; h_, w_ = I.shape[:2]; x = np.clip(c.uv[:, 0] * w_ - .5, 0, w_ - 1); y = np.clip((1 - c.uv[:, 1]) * h_ - .5, 0, h_ - 1); a = np.stack([map_coordinates(I[..., i], (y, x), order=1) for i in range(3)], 1).astype(np.float32); P = c.P; g0 = a @ np.array([.3, .6, .1], np.float32)
    r = sst(.74 - .22 * wear, .80 - .20 * wear, fbm(P, 85, 4, 27) + .12 * c.hand + .1 * c.scuff); a = mixc(a, a * .7 + .18, r * .6); sc = scratches(c, P, 380, 31) * wear; a = a + (sc * .10)[:, None]; a = a * (1 + .06 * (c.n_big - .5))[:, None]; a, s, d = dirt(c, a, gloss * (1 - .3 * r) - .15 * sc, grime); return a, s, relief * .0004 * (1 - g0) - .00002 * r
# ------------------------------------------------------------------ causes
def fx(c, L):
    """masks with a cause. ('hand',(x,y,z),r,k) greasy, polished, worn by gripping; ('scuff',z0,z1,k) kicked and knocked band; ('chip',(x,y,z),r,k); ('wet',(x,y,z),r,k)
    after the paint: ('drip',(x,y,z),length,width,colour,k) runs down; ('stain',(x,y,z),r,colour,k); ('dust',k[,colour]); ('floor',z,k[,colour]) dirt splashed up from the floor; ('burn',(x,y,z),r,k); ('smooth',(x,y,z),r,value)"""
    n = len(c.P); c.hand, c.scuff, c.chip, c.wet = (np.zeros(n, np.float32) for _ in range(4))
    for f in L:
        if f[0] in ('hand', 'chip', 'wet'): d = np.linalg.norm(c.P - np.array(f[1], np.float32), axis=1); setattr(c, f[0], np.maximum(getattr(c, f[0]), f[3] * (1 - sst(.35, 1.0, d / f[2] + .5 * (c.n_mid - .5)))))
        if f[0] == 'scuff': c.scuff = np.maximum(c.scuff, f[3] * sst(f[1] - .02, f[1] + .02, c.P[:, 2]) * (1 - sst(f[2] - .02, f[2] + .03, c.P[:, 2])) * sst(.35, .7, fbm(c.P, 14, 3, 51)))
def fx2(c, a, s, L):
    P = c.P
    for f in L:
        if f[0] == 'drip':
            o = np.array(f[1], np.float32); L_, w = f[2], f[3]; dz = o[2] - P[:, 2]; wob = .5 * w * (noise(np.stack([P[:, 2], P[:, 2] * 0 + o[0], P[:, 2] * 0], 1), 28, 3) - .5); lat = np.linalg.norm(P[:, :2] - o[None, :2], axis=1) + wob; t = np.clip(dz / L_, 0, 1); m = (dz > -.002) * (dz < L_) * (1 - sst(.35, 1.0, lat / (w * (1 - .45 * t)))) * (1 - t ** 2) * f[5] * (.6 + .6 * noise(P, 60, 6)); a = mixc(a, hexc(f[4])[None], np.clip(m, 0, 1)); s = s * (1 - .35 * np.clip(m, 0, 1))
        if f[0] == 'stain': d = np.linalg.norm(P - np.array(f[1], np.float32), axis=1); m = f[4] * (1 - sst(.45, 1.0, d / f[2] + .9 * (fbm(P, 3.2 / f[2], 4, 61) - .5))); a = mixc(a, a * hexc(f[3])[None] * 1.15, np.clip(m, 0, 1))
        if f[0] == 'dust': m = np.clip(sst(.45, .95, c.N[:, 2]) * (.45 + .8 * (c.n_mid - .2)) * f[1] * (1 - .8 * c.hand), 0, .85); a = mixc(a, hexc(f[2] if len(f) > 2 else 'A39A8B')[None], m); s = s * (1 - .85 * m)
        if f[0] == 'floor': m = np.clip((1 - sst(0, f[1], P[:, 2] + f[1] * .8 * (fbm(P, 16, 4, 71) - .5))) * f[2], 0, .9); a = mixc(a, hexc(f[3] if len(f) > 3 else '4A4238')[None], m); s = s * (1 - .5 * m)
        if f[0] == 'burn': d = np.linalg.norm(P - np.array(f[1], np.float32), axis=1); m = f[3] * (1 - sst(.2, 1.0, d / f[2] + .5 * (c.n_mid - .5))); a = mixc(a, hexc('17120E')[None], np.clip(m, 0, 1)); s = s * (1 - .7 * np.clip(m, 0, 1))
        if f[0] == 'smooth': d = np.linalg.norm(P - np.array(f[1], np.float32), axis=1); m = 1 - sst(.6, 1.0, d / f[2]); s = s * (1 - m) + f[3] * m
        if f[0] == 'seam':   # ('seam',(point),(normal),half width,colour,k,reach): a joint, a mould line, a mended break
            o, n = np.array(f[1], np.float32), np.array(f[2], np.float32); n = n / np.linalg.norm(n); q = np.abs((P - o) @ n + f[3] * 2.2 * (fbm(P, 90 / c.kk, 3, 81) - .5)); m = (1 - sst(f[3] * .5, f[3], q)) * f[5] * (1 - sst(f[6] * .9, f[6], np.linalg.norm(P - o, axis=1))); a = mixc(a, hexc(f[4])[None], m); s = s * (1 - .5 * m)
        if f[0] == 'worn':   # ('worn',(point),r,colour,k): rubbed through by a thumb
            d = np.linalg.norm(P - np.array(f[1], np.float32), axis=1); m = f[4] * (1 - sst(.55, .95, d / f[2] + .8 * (fbm(P, 1.6 / f[2], 3, 91) - .5))); a = mixc(a, hexc(f[3])[None] * (.85 + .3 * c.n_mid)[:, None], np.clip(m, 0, 1))
    return a, s
def fxh(c, h, a, L):
    P = c.P
    for f in L:
        if f[0] == 'knurl':   # ('knurl',(x,y,z),axis,from,to,depth,teeth,pitch)
            ax = 'xyz'.index(f[2]); o = [i for i in range(3) if i != ax]; th = np.arctan2(P[:, o[0]] - f[1][o[0]], P[:, o[1]] - f[1][o[1]]) * f[6] / (2 * np.pi); v = P[:, ax] / f[7]; t = lambda q: np.abs((q % 1) - .5) * 2; m = (P[:, ax] > f[3]) & (P[:, ax] < f[4]); k = np.minimum(t(th + v), t(th - v)) * m; h = h + f[5] * k; a = a * (1 - .30 * (1 - k) * m)[:, None]
        if f[0] == 'rings':   # ('rings',(x,y,z),axis,rmin,rmax,depth,pitch): wound film, thread, tape
            ax = 'xyz'.index(f[2]); o = [i for i in range(3) if i != ax]; r = np.hypot(P[:, o[0]] - f[1][o[0]], P[:, o[1]] - f[1][o[1]]); m = (r > f[3]) & (r < f[4]) & (np.abs(c.N[:, ax]) > .5); q = noise(np.stack([r / f[6], r * 0, r * 0], 1), 1, 3); h = h + f[5] * q * m; a = a * (1 + (.5 * (q - .5)) * m)[:, None]
        if f[0] == 'coil':    # ('coil',(x,y,z),axis,from,to,depth,pitch[,rmax]): thread round a spool, rope
            ax = 'xyz'.index(f[2]); o = [i for i in range(3) if i != ax]; r = np.hypot(P[:, o[0]] - f[1][o[0]], P[:, o[1]] - f[1][o[1]]); m = (P[:, ax] > f[3]) & (P[:, ax] < f[4]) & (r < (f[7] if len(f) > 7 else 9)); th = np.arctan2(P[:, o[0]] - f[1][o[0]], P[:, o[1]] - f[1][o[1]]) / (2 * np.pi); q = np.abs(np.sin(np.pi * (P[:, ax] / f[6] + th))); h = h + f[5] * q * m; a = a * (1 - .45 * (1 - q) * m)[:, None]
    return a, h
# ------------------------------------------------------------------ unwrap + paint
def bake(p, atlas, size, kk=1., seed=0, print_scale=1.7, angle=66, ao_dist=None):
    """kk: scale of wear in this prop (1 = hand tool, 3 = furniture)"""
    V_, F_, KEY, UV, ref = [], [], [], [], []; allv, allf = [], []
    for name, q in p.parts.items():
        b = len(allv); allv += q['v']; allf += [[b + i for i in f] for f, m in zip(q['f'], q['m']) if MATS.get(m, {}).get('alpha', 1) >= 1]
        used = {}
        for i, (f, m) in enumerate(zip(q['f'], q['m'])):
            if m[:2] != 'H|': continue
            g = []
            for v in f:
                if v not in used: used[v] = len(V_); V_.append(q['v'][v])
                g.append(used[v])
            F_.append(g); KEY.append(m); UV.append(q['uv'][i]); ref.append((name, i))
    if not F_: return
    if os.environ.get('W2_NOBAKE'):   # quick look at the shapes only
        for (n, i), k in zip(ref, KEY): p.parts[n]['m'][i] = f'mat_w2_{atlas}' + ('_metal' if k.startswith('H|metal') else '')
        return
    os.makedirs(TILES, exist_ok=True); x, y, s0 = slot(p.name, atlas, size)[1:]; me = bpy.data.meshes.new('hero'); me.from_pydata([tuple(v) for v in V_], [], F_); assert len(me.polygons) == len(F_), 'bad faces'; o = bpy.data.objects.new('hero', me); bpy.context.scene.collection.objects.link(o); bpy.context.view_layer.objects.active = o; o.select_set(True)
    me.uv_layers.new(name='u'); bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.smart_project(angle_limit=rad(angle), island_margin=.002, area_weight=0., correct_aspect=False, scale_to_bounds=False); bpy.ops.uv.select_all(action='SELECT'); bpy.ops.uv.average_islands_scale(); bm = bmesh.from_edit_mesh(me); bm.faces.ensure_lookup_table(); l = bm.loops.layers.uv.active
    # islands that nobody sees (undersides, insides) get fewer texels, print gets more
    zb = min(v[2] for v in allv) - .002; bv0 = BVHTree.FromPolygons([tuple(v) for v in allv] + [(-9, -9, zb), (9, -9, zb), (9, 9, zb), (-9, 9, zb)], allf + ([[len(allv) + i for i in range(4)]] if not REG[p.name][1].get('wall') else [])); far = .8 * max(max(v[i] for v in allv) - min(v[i] for v in allv) for i in range(3)); d8 = lib._hemi(9); par = list(range(len(bm.faces)))
    def fnd(a):
        while par[a] != a: par[a] = par[par[a]]; a = par[a]
        return a
    for e in bm.edges:
        if len(e.link_loops) == 2:
            la, lb = e.link_loops; k = lambda q: (round(q.x, 5), round(q.y, 5))
            if {(la.vert.index, k(la[l].uv)), (la.link_loop_next.vert.index, k(la.link_loop_next[l].uv))} == {(lb.vert.index, k(lb[l].uv)), (lb.link_loop_next.vert.index, k(lb.link_loop_next[l].uv))}: par[fnd(la.face.index)] = fnd(lb.face.index)
    isl = {}
    for i, fc in enumerate(bm.faces):
        n = fc.normal; Q = Vector((0, 0, 1)).rotation_difference(n); po = fc.calc_center_median() + n * .0006 * kk; ar = fc.calc_area() + 1e-12; vis = sum(1 for d in d8 if bv0.ray_cast(po, Q @ d, far)[0] is None) / 9; k = KEY[i]; z = print_scale if k.startswith('H|print') else 1.
        if '|big=' in k: z = float(k.split('|big=')[1].split('|')[0])
        q = isl.setdefault(fnd(i), [0, 0, z, []]); q[0] += ar; q[1] += ar * vis; q[2] = max(q[2], z); q[3].append(i)
    for ar, av, z, fcs in isl.values():
        z *= .34 + .66 * min(1, av / ar * 1.7)
        for i in fcs:
            for L in bm.faces[i].loops: L[l].uv = L[l].uv * z
    bmesh.update_edit_mesh(me); bpy.ops.uv.pack_islands(rotate=True, scale=True, margin_method='FRACTION', margin=3.2 / size, shape_method='CONCAVE'); bpy.ops.object.mode_set(mode='OBJECT'); lu = np.empty(len(me.loops) * 2, np.float32); me.uv_layers.active.data.foreach_get('uv', lu); lu = lu.reshape(-1, 2); ls = [pl.loop_start for pl in me.polygons]
    lo, hi = lu.min(0), lu.max(0)
    if lo.min() < -1e-3 or hi.max() > 1 + 1e-3: lu = (lu - lo) / max(hi - lo)
    pad = 2 / size; lu = pad + lu * (1 - 2 * pad)
    for (name, i), a, f, k in zip(ref, ls, F_, KEY):
        q = p.parts[name]; q['uv'][i] = [((x + u * s0) / AS, 1 - (y + (1 - v) * s0) / AS) for u, v in lu[a:a + len(f)]]; q['m'][i] = f'mat_w2_{atlas}' + ('_metal' if k.startswith('H|metal') else '')
    # ---- paint only when something changed
    VV = np.array([tuple(v) for v in V_], np.float32); hsh = hashlib.md5(VV.round(5).tobytes() + repr((F_, KEY, p.fx, size, kk, seed)).encode() + lu.round(5).tobytes() + KITV + b''.join(picture(k.split('|')[2]).tobytes() for k in sorted(set(KEY)) if k.startswith('H|print'))).hexdigest(); os.makedirs(TILES, exist_ok=True); ft = f'{TILES}/{p.name}'
    if os.path.exists(ft + '.md5') and open(ft + '.md5').read() == hsh and '1' != os.environ.get('W2_REBAKE'): bpy.data.objects.remove(o); return
    T = []; Tf = []; Tl = []
    for i, f in enumerate(F_):
        for j in range(1, len(f) - 1): T.append((f[0], f[j], f[j + 1])); Tf.append(i); Tl.append((ls[i], ls[i] + j, ls[i] + j + 1))
    T, Tf, Tl = np.array(T), np.array(Tf), np.array(Tl); uvp = lu[Tl] * size; uvp[..., 1] = size - uvp[..., 1]; idx = np.full((size, size), -1, np.int32); B = np.zeros((size, size, 3), np.float32)
    for t in range(len(T)):
        a, b, c_ = uvp[t]; x0, y0 = np.floor(uvp[t].min(0) - .5).astype(int); x1, y1 = np.ceil(uvp[t].max(0) + .5).astype(int); x0, y0 = max(0, x0), max(0, y0); x1, y1 = min(size, x1), min(size, y1); det = (b[0] - a[0]) * (c_[1] - a[1]) - (c_[0] - a[0]) * (b[1] - a[1])
        if abs(det) < 1e-9 or x1 <= x0 or y1 <= y0: continue
        X, Y = np.meshgrid(np.arange(x0, x1) + .5, np.arange(y0, y1) + .5); w1 = ((X - a[0]) * (c_[1] - a[1]) - (c_[0] - a[0]) * (Y - a[1])) / det; w2 = ((b[0] - a[0]) * (Y - a[1]) - (X - a[0]) * (b[1] - a[1])) / det; w0 = 1 - w1 - w2; e = .55 / max(1., math.sqrt(abs(det)) * .7); m = (w0 >= -e) & (w1 >= -e) & (w2 >= -e); S = idx[y0:y1, x0:x1]; m &= (S < 0) | ((w0 >= 0) & (w1 >= 0) & (w2 >= 0)); S[m] = t; B[y0:y1, x0:x1][m] = np.stack([w0, w1, w2], -1)[m]
    M_ = idx >= 0; ti = idx[M_]; bb = np.clip(B[M_], 0, 1); bb /= bb.sum(1, keepdims=True); P = np.einsum('ij,ijk->ik', bb, VV[T[ti]]); e1, e2 = VV[T[:, 1]] - VV[T[:, 0]], VV[T[:, 2]] - VV[T[:, 0]]; N = np.cross(e1, e2); ar3 = np.linalg.norm(N, axis=1); N = N / np.maximum(ar3, 1e-12)[:, None]; aruv = np.abs(np.cross(uvp[:, 1] - uvp[:, 0], uvp[:, 2] - uvp[:, 0])) if False else np.abs((uvp[:, 1, 0] - uvp[:, 0, 0]) * (uvp[:, 2, 1] - uvp[:, 0, 1]) - (uvp[:, 2, 0] - uvp[:, 0, 0]) * (uvp[:, 1, 1] - uvp[:, 0, 1])); mpt = np.sqrt(ar3 / np.maximum(aruv, 1e-9))
    UVo = np.zeros((len(ti), 2), np.float32); isp = np.array([k.startswith('H|print') for k in KEY])
    if isp.any():
        off = np.cumsum([0] + [len(u) for u in UV]); fu = np.array([w for u in UV for w in u], np.float32); loc = np.array(Tl) - np.array(ls)[Tf][:, None]; q = isp[Tf[ti]]; UVo[q] = np.einsum('ij,ijk->ik', bb[q], fu[(off[Tf][:, None] + loc)[ti[q]]])
    # edges: convex ones wear. corners between separate primitives collect dirt (short-range occlusion)
    bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5); pts = []
    for e in bm.edges:
        if len(e.link_faces) != 2: continue
        g = e.calc_face_angle_signed(0)   # an edge wears when it is tight: radius = width of its faces / angle, so facets of a tube do not count
        if g > .15 and (min(q.calc_area() for q in e.link_faces) / max(1e-6, e.calc_length()) / g < .0030 * kk ** .5 or g > .9):
            a, b = e.verts[0].co, e.verts[1].co; n = max(1, min(400, int((a - b).length / (.00045 * kk)))); pts += [tuple(a.lerp(b, (i + .5) / n)) for i in range(n)]
    bm.free(); c = C(); c.P, c.N, c.uv = P.astype(np.float32), N[ti].astype(np.float32), UVo; c.mpt = mpt[ti].astype(np.float32); c.kk = kk; c.ed = cKDTree(np.array(pts, np.float32)).query(P, workers=2, distance_upper_bound=.025 * kk)[0].astype(np.float32) if pts else np.full(len(P), 1, np.float32); c.ed = np.where(np.isfinite(c.ed), c.ed, 1)
    vb = [tuple(v) for v in allv]; bvh = BVHTree.FromPolygons(vb + [(-9, -9, min(v[2] for v in vb) - .002), (9, -9, min(v[2] for v in vb) - .002), (9, 9, min(v[2] for v in vb) - .002), (-9, 9, min(v[2] for v in vb) - .002)], allf + [[len(vb) + i for i in range(4)]]); D = ao_dist or .022 * kk; ns = min(len(P), 9000); r = np.random.default_rng(1); sel = r.choice(len(P), ns, replace=False); dirs = lib._hemi(14); ao = np.empty(ns, np.float32)
    for i, k in enumerate(sel):
        n = Vector(c.N[k]); Q = Vector((0, 0, 1)).rotation_difference(n); po = Vector(P[k]) + n * .0004 * kk; oc = 0
        for d in dirs:
            h = bvh.ray_cast(po, Q @ d, D)
            if h[0] is not None: oc += 1 - h[3] / D * .7
        ao[i] = 1 - oc / len(dirs)
    dd, nn = cKDTree(np.hstack([P[sel], c.N[sel] * .012 * kk])).query(np.hstack([P, c.N * .012 * kk]), k=4, workers=2); wt = 1 / (dd + 1e-4); c.ao = (ao[nn] * wt).sum(1) / wt.sum(1); c.ao = c.ao.astype(np.float32)
    nv = len(VV); g = coo_matrix((np.ones(sum(len(f) for f in F_)), ([f[j] for f in F_ for j in range(len(f))], [f[(j + 1) % len(f)] for f in F_ for j in range(len(f))])), shape=(nv, nv)); cc = connected_components(g, False)[1]; cr = np.random.default_rng(zlib.crc32(p.name.encode()) + seed).uniform(-1, 1, cc.max() + 1).astype(np.float32); c.crnd = cr[cc[T[ti, 0]]]; z = P[:, 2]; c.zrel = (z - z.min()) / max(1e-6, z.max() - z.min()); q = c.P + seed * .37; c.n_big, c.n_mid = fbm(q, 7 / kk ** .6, 3, 2), fbm(q, 34 / kk ** .7, 4, 6); fx(c, p.fx)
    A = np.zeros((len(P), 3), np.float32); S = np.zeros(len(P), np.float32); H_ = np.zeros(len(P), np.float32); fk = Tf[ti]
    for k in dict.fromkeys(KEY):
        ids = np.array([kk_ == k for kk_ in KEY])[fk]
        if not ids.any(): continue
        d = C(); d.kk = kk
        for n, v in c.__dict__.items():
            if n != 'kk': setattr(d, n, v[ids])
        t = k.split('|'); kw = {}
        for w in t[3:]: n, v = w.split('='); kw[n] = v if n in ('under', 'dark', 'col2', 'paint', 'axis') else float(v)
        kw.pop('big', None); a, s, h = (k_print if t[1] == 'print' else KIND[t[1]])(d, t[2], **kw); a, h = fxh(d, h, a, p.fx); a, s = fx2(d, a, s, p.fx); A[ids], S[ids], H_[ids] = a, s, h
    def full(v, ch=None):
        im = np.zeros((size, size) + ((ch,) if ch else ()), np.float32); im[M_] = v; return im[ii[0], ii[1]]
    ii = distance_transform_edt(~M_, return_distances=False, return_indices=True); a = full(np.clip(A, .012, .97), 3); s = full(np.clip(S, .02, .97)); h = full(H_); mp = full(mpt[ti].astype(np.float32)); isl = full(cc[T[ti, 0]].astype(np.float32)); gx = np.zeros_like(h); gy = np.zeros_like(h); gx[:, 1:-1] = (h[:, 2:] - h[:, :-2]) / 2; gy[1:-1] = (h[2:] - h[:-2]) / 2; dx = np.clip(gx / np.maximum(mp, 1e-7), -1.2, 1.2); dy = np.clip(gy / np.maximum(mp, 1e-7), -1.2, 1.2); br = ~M_ | (gaussian_filter((~M_).astype(np.float32), .8) > .02); dx[br] *= .0; dy[br] *= .0
    n = np.stack([-dx, dy, np.ones_like(dx)], -1); n /= np.linalg.norm(n, axis=-1, keepdims=True); Image.fromarray((a * 255 + .5).astype(np.uint8)).save(ft + '_a.png', compress_level=3); Image.fromarray((n * 127.5 + 128).clip(0, 255).astype(np.uint8)).save(ft + '_n.png', compress_level=3); Image.fromarray((s * 255).astype(np.uint8)).save(ft + '_s.png', compress_level=3); open(ft + '.md5', 'w').write(hsh); bpy.data.objects.remove(o); p.cover = float(M_.mean()); print(f'   painted {p.name} {size}px, {1 / np.median(mpt[ti]) / 1000:.1f} px/mm, covered {M_.mean():.2f}, faces {len(F_)}', flush=True)
def fixfaces(p):
    """turn round every loose piece whose outside is its back: from sample faces rays leave on both sides, the open side has to be the front"""
    for q in p.parts.values():   # bent quads: one fixed diagonal, the same on both skins of a sheet
        C = np.array([np.mean([tuple(q['v'][k]) for k in f], 0) for f in q['f']] or [[0, 0, 0]]); near = cKDTree(C).query_pairs(.003, output_type='ndarray') if len(C) > 1 else np.zeros((0, 2), int); fn_ = lambda i: (lambda f, v: (v[f[1]] - v[f[0]]).cross(v[f[-1]] - v[f[0]]).normalized())(q['f'][i], q['v']); thin = set()
        for i, j in (near if len(near) < 60000 else near[:60000]):
            if len(q['f'][i]) == 4 and len(q['f'][j]) == 4 and fn_(i).dot(fn_(j)) < -.8: thin.update((int(i), int(j)))
        nf, nm, nu, ns = [], [], [], []
        for fi, (f, m, u, sm) in enumerate(zip(q['f'], q['m'], q['uv'], q['s'])):
            A = [q['v'][k] for k in f]
            if fi in thin and m[:2] == 'H|':
                n = (A[1] - A[0]).cross(A[3] - A[0]); l = n.length
                if l > 1e-12 and abs((A[2] - A[0]).dot(n) / l) > 2e-5:
                    one = min(range(4), key=lambda k: f[k]) in (0, 2)
                    for t in (((0, 1, 2), (0, 2, 3)) if one else ((0, 1, 3), (1, 2, 3))): nf.append([f[k] for k in t]); nu.append([u[k] for k in t]); nm.append(m); ns.append(sm)
                    continue
            nf.append(f); nm.append(m); nu.append(u); ns.append(sm)
        q['f'], q['m'], q['uv'], q['s'] = nf, nm, nu, ns
    V, F, own = [], [], []
    for name, q in p.parts.items():
        b = len(V); V += q['v']
        for i, (f, m) in enumerate(zip(q['f'], q['m'])):
            if MATS.get(m, {}).get('alpha', 1) >= 1: F.append([b + k for k in f]); own.append((name, i))
    if not F: return
    par = list(range(len(V)))
    def fnd(a):
        while par[a] != a: par[a] = par[par[a]]; a = par[a]
        return a
    for f in F:
        r = fnd(f[0])
        for k in f[1:]: par[fnd(k)] = r
    G = {}
    for i, f in enumerate(F): G.setdefault(fnd(f[0]), []).append(i)
    lo = [min(v[i] for v in V) for i in range(3)]; hi = [max(v[i] for v in V) for i in range(3)]; far = 3 * max(hi[i] - lo[i] for i in range(3)); wall = REG[p.name][1].get('wall'); g = [] if wall else [[len(V) + i for i in range(4)]]; z = lo[2] - .001; W_ = [(-20, .0015, -20), (20, .0015, -20), (20, .0015, 20), (-20, .0015, 20)]
    bv = BVHTree.FromPolygons([tuple(v) for v in V] + [(-20, -20, z), (20, -20, z), (20, 20, z), (-20, 20, z)] + W_, F + g + ([[len(V) + 4 + i for i in range(4)]] if wall else [])); D = [Vector(d).normalized() for d in np.random.default_rng(4).normal(0, 1, (22, 3))]; rnd = random.Random(1); turned, open_ = [], []
    for I in G.values():
        smp = I if len(I) <= 24 else rnd.sample(I, 24); a = b = 0.; n_ = 0
        for i in smp:
            P = [Vector(V[k]) for k in F[i]]; n = Vector((0, 0, 0))
            for k in range(len(P)): n += P[k].cross(P[(k + 1) % len(P)])
            if n.length < 1e-12: continue
            n.normalize(); c = sum(P, Vector((0, 0, 0))) / len(P); n_ += len(D)
            for d in D:
                e = d if d.dot(n) > 0 else -d
                a += bv.ray_cast(c + n * 3e-5, e, far)[0] is None; b += bv.ray_cast(c - n * 3e-5, -e, far)[0] is None
        if not n_: continue
        a /= n_; b /= n_
        if b > .04 and b > 1.6 * a:
            turned.append(I)
            for i in I: name, k = own[i]; q = p.parts[name]; q['f'][k] = q['f'][k][::-1]; q['uv'][k] = q['uv'][k][::-1]
        elif min(a, b) > .12: open_.append((round(a, 2), round(b, 2), len(I), [round(v, 3) for v in V[F[I[0]][0]]], p.parts[own[I[0]][0]]['m'][own[I[0]][1]][:26]))
    if os.environ.get('W2_NOBAKE') and (turned or open_): print('   faces', p.name, 'turned', [(len(I), [round(v, 3) for v in V[F[I[0]][0]]]) for I in turned][:8], 'one skin seen from both sides', open_[:8])
def hprop(name, atlas='tools', size=512, kk=1., seed=0, print_scale=1.7, angle=66, **o):
    """like @prop, then unwrap and paint"""
    def d(fn):
        def build(p): p.fx = []; fn(p); fixfaces(p); bake(p, atlas, size, kk, seed, print_scale, angle)
        REG[name] = (build, o); return fn
    return d
# ------------------------------------------------------------------ shapes that the first kit does not have
def H(kind, col, **k): return f'H|{kind}|{col}' + ''.join(f'|{a}={b}' for a, b in k.items())
def rrect(w, h, r, n=5, x=0, y=0):
    """outline of a rounded rectangle, counter-clockwise"""
    o = []
    for cx, cy, a in ((w / 2 - r, h / 2 - r, 0), (-w / 2 + r, h / 2 - r, 90), (-w / 2 + r, -h / 2 + r, 180), (w / 2 - r, -h / 2 + r, 270)): o += [(x + cx + r * cos(rad(a + 90 * i / n)), y + cy + r * sin(rad(a + 90 * i / n))) for i in range(n + 1)]
    return o
def circ(r, n=24, x=0, y=0, a0=0): return [(x + r * cos(2 * pi * i / n + a0), y + r * sin(2 * pi * i / n + a0)) for i in range(n)]
def plate(p, x, y, z, loops, depth, mat, bev=.0006, axis='z', col=None, seg=1):
    """flat piece with holes: loops = [outline, hole, hole ...] in (u,v). axis 'z': lies, rises from z. axis 'y': stands, u=x v=z, centred in y. axis 'x': u=y v=z"""
    cu = bpy.data.curves.new('pl', 'CURVE'); cu.dimensions = '2D'; cu.fill_mode = 'BOTH'; bev = min(bev, depth * .45); cu.extrude = max(1e-6, depth / 2 - bev); cu.bevel_depth = bev; cu.bevel_resolution = seg - 1; cu.offset = -bev
    for L in loops:
        sp = cu.splines.new('POLY'); sp.points.add(len(L) - 1); sp.use_cyclic_u = True
        for q, (u, v) in zip(sp.points, L): q.co = (u, v, 0, 1)
    o = bpy.data.objects.new('pl', cu); bpy.context.scene.collection.objects.link(o); bpy.context.view_layer.update(); me = bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get())); bpy.data.objects.remove(o); bpy.data.curves.remove(cu); bm = bmesh.new(); bm.from_mesh(me); bpy.data.meshes.remove(me); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-6); bmesh.ops.dissolve_degenerate(bm, edges=bm.edges, dist=1e-6); bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    R = {'z': Matrix.Translation((0, 0, depth / 2)), 'y': rot(90, 0, 0), 'x': rot(0, 0, 90) @ rot(90, 0, 0)}[axis]; old = p.M; p.M = p.M @ Matrix.Translation((x, y, z)) @ R; p.bm(bm, mat, col); p.M = old
def ribbon(p, pts, W, w, t, mat):
    """webbing, gauze, tape: a closed strip of width w and thickness t along pts; W = width direction, one or one per point"""
    P = [Vector(q) for q in pts]; n = len(P); W = [Vector(q).normalized() for q in (W if len(W) == n and n != 3 else [W] * n)]; vs = []
    for i, c in enumerate(P):
        T = (P[min(n - 1, i + 1)] - P[max(0, i - 1)]).normalized(); wd = (W[i] - T * W[i].dot(T)).normalized(); N_ = T.cross(wd); vs += [c - wd * w / 2 - N_ * t / 2, c + wd * w / 2 - N_ * t / 2, c + wd * w / 2 + N_ * t / 2, c - wd * w / 2 + N_ * t / 2]
    p.add(vs, [[4 * i + k, 4 * i + (k + 1) % 4, 4 * i + 4 + (k + 1) % 4, 4 * i + 4 + k] for i in range(n - 1) for k in range(4)] + [[3, 2, 1, 0], [4 * n - 4, 4 * n - 3, 4 * n - 2, 4 * n - 1]], mat)
def label(p, fn, nu, nv, art, gloss=.35, wear=.3, big=None, **k):
    """printed or written sticker that follows a surface: fn(u,v) -> xyz, v = 1 at the top"""
    vs = [fn(i / nu, j / nv) for j in range(nv + 1) for i in range(nu + 1)]; uv = [(i / nu, j / nv) for j in range(nv + 1) for i in range(nu + 1)]
    p.add(vs, [[j * (nu + 1) + i, j * (nu + 1) + i + 1, (j + 1) * (nu + 1) + i + 1, (j + 1) * (nu + 1) + i] for j in range(nv) for i in range(nu)], H('print', art, gloss=gloss, wear=wear, **k, **({'big': big} if big else {})), uv=uv)
def sticker(p, x, y, z, w, h, art, face='-y', bow=.0004, gloss=.35, wear=.3, rz=0, **k):
    """flat label lying on a face, corners slightly lifted. rz turns it in its own plane"""
    R = {'-y': rot(), 'y': rot(0, 0, 180), 'x': rot(0, 0, 90), '-x': rot(0, 0, -90), 'z': rot(-90, 0, 0), '-z': rot(90, 0, 0)}[face]; old = p.M; p.M = p.M @ Matrix.Translation((x, y, z)) @ R @ rot(0, rz, 0)
    label(p, lambda u, v: (w * (u - .5), -.0002 - bow * (abs(2 * u - 1) ** 4 + abs(2 * v - 1) ** 4), h * (v - .5)), 4, 2, art, gloss, wear, **k); p.M = old
def shell(p, w, d, h, r, mat, relief=None, rings=9, dome=.0, n=7, x=0, y=0, z=0, edge=.012, seam=None):
    """pressed can: rounded rectangle outline (w,h) in xz, depth d, faces with a relief(x,z)->metres outwards, soft shoulder `edge`, seam = (width, out) flange round the middle"""
    O = rrect(w, h, r, n); m = len(O); vs, fs = [], []; hp = pi / 2
    prof = [(1 - 0, 0)]; rows = []
    def ring(sc_in, yy, flat):   # sc_in: inset in metres
        row = []
        for u, v in O:
            l = math.hypot(u, v); cu, cv = max(-w / 2 + r, min(w / 2 - r, u)), max(-h / 2 + r, min(h / 2 - r, v)); du, dv = u - cu, v - cv; q = math.hypot(du, dv) or 1; uu, vv = u - du / q * sc_in, v - dv / q * sc_in
            row.append(len(vs)); vs.append((uu, yy, vv))
        rows.append(row)
    def face(sg):
        out = []
        for i in range(4): a = hp * i / 3; ring(edge * (1 - cos(a)), sg * (d / 2 - edge + edge * sin(a)), 0); out.append(rows.pop())
        W, H_ = w / 2 - edge, h / 2 - edge
        for j in range(1, rings + 1):
            k = 1 - j / rings; row = []
            if j == rings: row = [len(vs)]; vs.append((0, sg * (d / 2 + dome + (relief(0, h / 2) if relief else 0)), 0)); out.append(row); continue
            for u, v in O:
                cu, cv = max(-w / 2 + r, min(w / 2 - r, u)), max(-h / 2 + r, min(h / 2 - r, v)); du, dv = u - cu, v - cv; q = math.hypot(du, dv) or 1; uu, vv = (u - du / q * edge) * k, (v - dv / q * edge) * k; row.append(len(vs)); vs.append((uu, sg * (d / 2 + dome * (1 - k * k) + (relief(uu, vv + h / 2) if relief else 0)), vv))
            out.append(row)
        return out
    A, B = face(-1), face(1)
    def link(a, b, fl):
        for j in range(m):
            j2 = (j + 1) % m; f = [a[j], a[j2], b[0]] if len(b) == 1 else [a[j], a[j2], b[j2], b[j]]; fs.append(f[::-1] if fl else f)
    for a, b in zip(A, A[1:]): link(a, b, False)
    for a, b in zip(B, B[1:]): link(a, b, True)
    link(B[0], A[0], False)
    with p.at(x, y, z + h / 2): p.add(vs, fs, mat)
    if seam: sw, so = seam; plate(p, x, y, z + h / 2, [rrect(w + 2 * so, h + 2 * so, r + so, n), rrect(w - .004, h - .004, r - .002, n)], sw, mat, bev=sw * .4, axis='y')
def bend(pts, r, n=5):
    """rounds the corners of a polyline with arcs of radius r, for bent bars and tubes"""
    P = [Vector(q) for q in pts]; o = [P[0]]
    for a, b, c in zip(P, P[1:], P[2:]):
        u, v = (a - b).normalized(), (c - b).normalized(); ang = u.angle(v, pi)
        if ang > pi - .02: o.append(b); continue
        t = min(r / math.tan(ang / 2), .48 * (a - b).length, .48 * (c - b).length); q0, q1 = b + u * t, b + v * t
        for i in range(n + 1): k = i / n; o.append((q0 * (1 - k) + b * k) * (1 - k) + (b * (1 - k) + q1 * k) * k)
    o.append(P[-1]); return o
def screw(p, x, y, z, r, mat, face='-y', slot=None, turn=25):
    """domed slotted or cross screw head"""
    with p.at(x, y, z, **{'-y': dict(rx=90), 'y': dict(rx=-90), 'z': {}, 'x': dict(ry=90), '-x': dict(ry=-90)}[face]):
        p.lathe(0, 0, -.0002, [(r, 0), (r, r * .25), (r * .72, r * .5), (0, r * .6)], mat, seg=10)
        with p.at(rz=turn + (x * 7919 + z * 104729) % 90): p.box(0, 0, r * .42, r * 1.5, r * .24, r * .22, 'H|plastic|0E0D0C|gloss=0.1|scuff=0', r=0)
