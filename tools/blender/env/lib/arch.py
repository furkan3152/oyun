"""Architecture vocabulary on top of Geo: room shells with openings from layout.json, fronts, signs, lamps, railings, pipes."""
import json, os, math, random, sys
import numpy as np, shapely
from shapely.geometry import Polygon, box as sbox, LineString, Point
from .geo import *
from . import font
ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', '..', '..'))
def layout_path():
    """the plan to build: --layout FILE on the command line, else ENV_LAYOUT, else the plan the game loads today"""
    for i, a in enumerate(sys.argv):
        if a == '--layout' and i + 1 < len(sys.argv): return os.path.abspath(sys.argv[i + 1])
        if a.startswith('--layout='): return os.path.abspath(a[9:])
    return os.environ.get('ENV_LAYOUT') or ROOT + '/game/Assets/StreamingAssets/layout.json'
LAYOUT = layout_path(); L = json.load(open(LAYOUT)); WT = L['wall_thickness'] / 2; BIG = L.get('version', 1) > 1; OTHER = os.path.realpath(LAYOUT) != os.path.realpath(ROOT + '/game/Assets/StreamingAssets/layout.json')
CACHE = os.environ.get('ENV_CACHE') or '/tmp/claude-0/s/282951432626/scratchpad/env' + ('_' + os.path.splitext(os.path.basename(LAYOUT))[0] if OTHER else '')
OPEN = [tuple(p) for p in L['open']] if L.get('open') else [('svc_n', 'svc_w'), ('svc_n', 'svc_e'), ('svc_s', 'svc_w'), ('svc_s', 'svc_e'), ('svc_west', 'svc_w'), ('svc_e', 'svc_lift')]
ORDER = list(L['rooms'])
ANCH = {**L['anchors'], **L['hide'], **L['pose']}
class Zone(Geo):
    def __init__(s, rid):
        super().__init__(rid); s.rid = rid; s.r = L['rooms'].get(rid); s.cols = []; s.noglass = False; s.rng = random.Random(rid)
        if not s.r: return
        s.y, s.h = s.r['y'], s.r['h']; s.top = s.y + s.h; s.st = s.r['storey']; x0, z0, x1, z1 = s.r['rect']; s.rect = (x0, z0, x1, z1); s.i = (x0 + WT, z0 + WT, x1 - WT, z1 - WT); s.cx, s.cz = (x0 + x1) / 2, (z0 + z1) / 2
        reg = sbox(*s.i); s.openedges = []
        for n, r in L['rooms'].items():
            if r.get('inside') == rid: a = r['rect']; reg = reg.difference(sbox(a[0] - WT, a[1] - WT, a[2] + WT, a[3] + WT))
        for a, b in OPEN:
            if rid not in (a, b): continue
            q = L['rooms'][b if a == rid else a]['rect']
            for c in {z0, z1} & {q[1], q[3]}:
                lo, hi = max(x0, q[0]), min(x1, q[2])
                if hi > lo: reg = reg.union(sbox(lo + WT, c - WT - .001, hi - WT, c + WT + .001).intersection(sbox(*s.rect))); s.openedges.append(('x', c))
            for c in {x0, x1} & {q[0], q[2]}:
                lo, hi = max(z0, q[1]), min(z1, q[3])
                if hi > lo: reg = reg.union(sbox(c - WT - .001, lo + WT, c + WT + .001, hi - WT).intersection(sbox(*s.rect))); s.openedges.append(('z', c))
        if reg.geom_type != 'Polygon': reg = max(reg.geoms, key=lambda g: g.area)      # what lies cut off behind the inner rooms is a duct
        s.reg = shapely.geometry.polygon.orient(reg.simplify(1e-4), 1.)
        # openings on my borders
        s.ops = []
        for d, v in L['doors'].items():
            if v['storey'] != s.st: continue
            ax = v['axis']; c = v['pos'][2] if ax == 'x' else v['pos'][0]; p = v['pos'][0] if ax == 'x' else v['pos'][2]
            s.ops.append(dict(id=d, ax=ax, c=c, a=p - v['w'] / 2, b=p + v['w'] / 2, y0=s.y, y1=s.y + v['h'], door=True, kind=v['kind'], v=v))
        for d, v in L['windows'].items():
            if v['storey'] != s.st: continue
            a = v['rect']; ax = 'x' if a[1] == a[3] else 'z'; s.ops.append(dict(id=d, ax=ax, c=a[1] if ax == 'x' else a[0], a=a[0] if ax == 'x' else a[1], b=a[2] if ax == 'x' else a[3], y0=v['y0'], y1=v['y1'], door=False, kind='window', v=v))
        for o in s.ops: o['rooms'] = s._sides(o)
        s.ops = [o for o in s.ops if rid in o['rooms']]
        s.edges = []; c = np.asarray(s.reg.exterior.coords)
        for p, q in zip(c[:-1], c[1:]):
            ax = 'x' if abs(p[1] - q[1]) < 1e-6 else 'z'; k = p[1] if ax == 'x' else p[0]
            if any(oa == ax and abs(oc - k) < .01 for oa, oc in s.openedges): continue
            v = unit(q - p); n = (-v[1], v[0]); pl = ('+' if (n[1] if ax == 'x' else n[0]) > 0 else '-') + ('z' if ax == 'x' else 'x'); lo, hi = sorted((p[0], q[0]) if ax == 'x' else (p[1], q[1]))
            s.edges.append(dict(ax=ax, k=k, lo=lo, hi=hi, plane=pl, p=p, q=q, side={'+z': 'n', '-z': 's', '+x': 'w', '-x': 'e'}[pl], ops=[o for o in s.ops if o['ax'] == ax and abs(o['c'] - k) < .13 and o['b'] > lo and o['a'] < hi]))
    def _sides(s, o):
        m = (o['a'] + o['b']) / 2; res = []
        for sg in (-.3, .3):
            x, z = (m, o['c'] + sg) if o['ax'] == 'x' else (o['c'] + sg, m); hit = [n for n, r in L['rooms'].items() if r['storey'] == s.st and r['rect'][0] < x < r['rect'][2] and r['rect'][1] < z < r['rect'][3]]
            hit.sort(key=lambda n: not L['rooms'][n].get('inside')); res.append(hit[0] if hit else None)
        return res
    def own(s, o): r = [x for x in o['rooms'] if x]; return s.rid == min(r, key=ORDER.index)
    def an(s, n): p = ANCH[n]['pos']; return p[0], p[1], p[2]
    def col(s, x0, y0, z0, x1, y1, z1, kind='box'): s.cols.append(dict(kind=kind, min=[round(float(v), 3) for v in (min(x0, x1), min(y0, y1), min(z0, z1))], max=[round(float(v), 3) for v in (max(x0, x1), max(y0, y1), max(z0, z1))]))
    def edge(s, side): return [e for e in s.edges if e['side'] == side]
    # ---- shell. bands = [(y0,y1,mat)...] relative to floor
    def walls(s, bands, sides={}, casing='mat_metalpaint_cream', skip='', w=1., reveal=None, frames=True, holes={}):
        for e in s.edges:
            if e['side'] in skip: continue
            bs = sides.get(e['side'], bands); hl = [sbox(o['a'], o['y0'] - (.01 if o['door'] else 0), o['b'], o['y1']) for o in e['ops']] + holes.get(e['side'], []); top = max(b[1] for b in bs)
            reg = sbox(e['lo'], s.y, e['hi'], s.y + top)
            for h in hl: reg = reg.difference(h)
            s.partition(reg, [(sbox(e['lo'], s.y + b[0], e['hi'], s.y + b[1]), b[2]) for b in bs[1:]], bs[0][2], e['plane'], e['k'], w)
            for o in e['ops']:
                if s.own(o): s.reveal(o, reveal or casing)
                if frames and o['door'] and o['kind'] in ('metal', 'wood', 'exit', 'open', 'glass') and o['b'] - o['a'] < 3: s.casing(e, o, casing)
    def reveal(s, o, mat, floor='mat_travertine'):
        a, b, y0, y1, c = o['a'], o['b'], o['y0'], o['y1'], o['c']; f = {'x': lambda u, y, d: (u, y, c + d), 'z': lambda u, y, d: (c + d, y, u)}[o['ax']]
        def q(p, m):
            t = A([[p[0], p[1], p[2]], [p[0], p[2], p[3]]]); ctr = A(f((a + b) / 2, (y0 + y1) / 2, 0)); g = np.cross(t[0, 1] - t[0, 0], t[0, 2] - t[0, 0])
            s.add(t if g @ (ctr - t[0, 0]) > 0 else t[:, ::-1], m, chart=True)
        W = WT
        q([f(a, y0, -W), f(a, y1, -W), f(a, y1, W), f(a, y0, W)], mat); q([f(b, y0, -W), f(b, y1, -W), f(b, y1, W), f(b, y0, W)], mat); q([f(a, y1, -W), f(b, y1, -W), f(b, y1, W), f(a, y1, W)], mat)
        q([f(a, y0, -W), f(b, y0, -W), f(b, y0, W), f(a, y0, W)], floor if o['door'] else mat)
    def casing(s, e, o, mat, w=.09, d=.025):
        with s.at(s.wallframe(e)):
            u0, u1 = sorted((s.wu(e, o['a']), s.wu(e, o['b']))); h = o['y1'] - s.y
            s.box(u0 - w, 0, -.01, u0, h + w, d, mat, b=.008); s.box(u1, 0, -.01, u1 + w, h + w, d, mat, b=.008); s.box(u0, h, -.01, u1, h + w, d, mat, b=.008)
    # local wall frame: +x runs to the viewer's right when facing the wall, +y up from floor, +z into the room; origin at layout coordinate 0
    def wallframe(s, e):
        n = {'n': (0, 0, 1), 's': (0, 0, -1), 'w': (1, 0, 0), 'e': (-1, 0, 0)}[e['side']]; u = np.cross((0, 1, 0), n); o = A([0, s.y, e['k']]) if e['ax'] == 'x' else A([e['k'], s.y, 0]); return frame(o, u, (0, 1, 0))
    def wu(s, e, v): return {'n': v, 's': -v, 'w': -v, 'e': v}[e['side']]
    def free(s, side, a, b, y0=0., y1=2.2):
        """True where nothing on this wall between a and b (layout coordinates) opens: ask before you hang something"""
        return not any(o['a'] - .1 < b and o['b'] + .1 > a and o['y0'] - s.y < y1 and o['y1'] - s.y > y0 for e in s.edge(side) for o in e['ops'])
    def on(s, side, v, idx=0):
        """frame on a wall at layout coordinate v along it"""
        e = [q for q in s.edges if q['side'] == side and q['lo'] - .01 <= v <= q['hi'] + .01][idx]; return s.wallframe(e) @ T(s.wu(e, v), 0, 0)
    def floor(s, mat, shapes=(), minus=None, w=1.):
        r = s.reg if minus is None else s.reg.difference(minus); s.partition(r, list(shapes), mat, '+y', s.y, w)
    def worn(s, ways, hi=1.05, lo=2.7, cell=1.2, mat='mat_terrazzo_cream'):
        """shapes for floor(): stone panels polished by feet along the ways (lists of x z points), dull and yellowed far from them. Whole panels, as a machine and thirty years leave them"""
        g = unary_union([LineString(w) for w in ways]); x0, z0, x1, z1 = s.reg.bounds; r = random.Random(s.rid); H, D = [], []
        for i in range(math.floor(x0 / cell), math.ceil(x1 / cell)):
            for j in range(math.floor(z0 / cell), math.ceil(z1 / cell)):
                d = g.distance(Point((i + .5) * cell, (j + .5) * cell)) + r.uniform(-.35, .35)
                if d < hi: H.append(sbox(i * cell, j * cell, (i + 1) * cell, (j + 1) * cell))
                elif d > lo: D.append(sbox(i * cell, j * cell, (i + 1) * cell, (j + 1) * cell))
        return [(unary_union(q), mat + k) for q, k in ((H, '_hi'), (D, '_lo')) if q]
    def ceil(s, mat, holes=(), y=None, shapes=(), w=1., reg=None):
        r = s.reg if reg is None else reg
        for h in holes: r = r.difference(h)
        s.partition(r, list(shapes), mat, '-y', s.top if y is None else y, w)
    def runs(s, y0=0., y1=.2):
        """wall base paths broken at doors, mitred round corners"""
        out = []; cur = None
        for e in s.edges:
            v = 1 if ((e['q'] - e['p']).sum() > 0) else -1; cut = [(o['a'] - .09, o['b'] + .09) for o in e['ops'] if o['y0'] - s.y < y1 and o['y1'] - s.y > y0]; iv = [(e['lo'], e['hi'])]
            for a, b in cut: iv = [z for p, q in iv for z in ((p, min(q, a)), (max(p, b), q)) if z[1] - z[0] > .02]
            iv.sort(); iv = iv if v > 0 else [(b, a) for a, b in iv[::-1]]; P = lambda t: (t, e['k']) if e['ax'] == 'x' else (e['k'], t)
            for a, b in iv:
                a, b = P(a), P(b)
                if cur and math.dist(cur[-1], a) < 1e-3: cur.append(b)
                else: cur = [a, b]; out.append(cur)
        if len(out) > 1 and math.dist(out[-1][-1], out[0][0]) < 1e-3: out[0] = out.pop() + out[0][1:]
        return out
    def skirting(s, mat, h=.14, d=.02): 
        for r in s.runs(0, h):
            cl = math.dist(r[0], r[-1]) < 1e-3; s.sweep(r[:-1] if cl else r, s.y, [(d, 0), (d, h - .012), (d - .012, h), (0, h)], mat, closed=cl)
    def rail(s, mat, y, prof, y0=None): 
        for r in s.runs(y if y0 is None else y0, y + .1):
            cl = math.dist(r[0], r[-1]) < 1e-3; s.sweep(r[:-1] if cl else r, s.y + y, prof, mat, closed=cl)
    def crown(s, mat, size=.18):
        for r in s.runs(s.h - .02, s.h):
            cl = math.dist(r[0], r[-1]) < 1e-3; a = size; prof = [(0, -a), (.02, -a), (.03, -a * .86)] + [(.03 + (a - .05) * (1 - math.cos(t * math.pi / 10)), -a * .86 + (a * .72) * math.sin(t * math.pi / 10)) for t in range(1, 6)] + [(a, -a * .1), (a, 0)]
            s.sweep(r[:-1] if cl else r, s.top, prof, mat, closed=cl)
    # ---- light trough: cove recess in ceiling at height y (opening rect), glow strips hidden on ledges
    def cove(s, x0, z0, x1, z1, y, power, depth=.36, ledge=.22, lip=.07, mat='mat_ceil_white', lipmat='mat_ceil_white', color='#ffcf94', r=.35, top=None, layer='main', fixture=True):
        o = rrect(x0, z0, x1, z1, r, 5); i = rrect(x0 - ledge, z0 - ledge, x1 + ledge, z1 + ledge, r + ledge, 5)
        s.partition(i, [(p, m) for p, m in (top or [])], mat, '-y', y + depth)
        ring = lambda p: np.asarray(shapely.geometry.polygon.orient(p, 1.).exterior.coords)[:-1].tolist()
        s.sweep(ring(i), y, [(0, lip), (0, depth)], mat, closed=True, w=.6)                         # cavity wall, faces inwards
        s.flat(i.difference(o), '+y', y + lip, mat, w=.5); s.sweep(ring(o), y, [(-.0, lip), (0, 0)][::-1], lipmat, closed=True, w=.6)
        s.sweep(ring(rrect(x0 - .05, z0 - .05, x1 + .05, z1 + .05, r, 5)), y, [(0, 0), (0, -.025), (.03, -.025), (.05, -.012), (.05, 0)], lipmat, closed=True, w=.5)
        k = o.buffer(ledge * .75).difference(o.buffer(ledge * .45)); s.flat(k, '+y', y + lip + .03, 'emi_cove', w=.1)
        W, D = x1 - x0, z1 - z0; per = 2 * (W + D)
        for (px, pz, ln, u) in ((s_, z0 - ledge * .6, W / 2, (1, 0, 0)) for s_ in (x0 + W * .25, x0 + W * .75)): s.light('area', (px, y + lip + .05, pz), color, power * ln / per, layer, (ln * .96, .06), (0, 1, .25), u=u)
        for (px, pz, ln, u) in ((s_, z1 + ledge * .6, W / 2, (1, 0, 0)) for s_ in (x0 + W * .25, x0 + W * .75)): s.light('area', (px, y + lip + .05, pz), color, power * ln / per, layer, (ln * .96, .06), (0, 1, -.25), u=u)
        s.light('area', (x0 - ledge * .6, y + lip + .05, (z0 + z1) / 2), color, power * D / per, layer, (.06, D * .96), (.25, 1, 0), u=(1, 0, 0)); s.light('area', (x1 + ledge * .6, y + lip + .05, (z0 + z1) / 2), color, power * D / per, layer, (.06, D * .96), (-.25, 1, 0), u=(1, 0, 0))
        if fixture: s.fix((x0 + x1) / 2, y - .1, (z0 + z1) / 2, color, power * .5, layer)
        return i
    def fix(s, x, y, z, color, intensity, layer='main', rng=8.): s.lights.append(dict(kind='none', pos=[float(v) for v in s.xp((x, y, z))], color=color, power=float(intensity), layer=layer, fixture=True, fi=None, d=[0, -1, 0], u=[1, 0, 0], size=[1], range=rng))
    # ---- lamps
    def down(s, x, z, y=None, power=60, color='#ffd9a0', r=.11, mat='mat_brass', angle=110, fixture=True, layer='main'):
        y = s.top if y is None else y
        with s.at(T(x, y, z)), s.lm(.5):
            s.lathe([(r * .82, .0), (r * 1.25, -.004), (r * 1.3, -.012), (r * 1.22, -.02), (r * .85, -.012), (r * .8, .0)][::-1], mat, 20, crease=60); s.flat(circle(0, 0, r * .85, 20), '-y', -.003, 'emi_bulb', w=.1)
        s.light('spot', (x, y - .03, z), color, power, layer, (r * .7,), angle=angle, blend=.9, fixture=fixture)
    def troffer(s, x, z, sx=1.2, sz=.6, y=None, power=120, mat='emi_panel_warm', color='#ffe6c0', frame='mat_plastic_white', louver=False, layer='main', fixture=True):
        y = s.top if y is None else y
        with s.at(T(x, y, z)), s.lm(.5):
            o, i = sbox(-sx / 2 - .035, -sz / 2 - .035, sx / 2 + .035, sz / 2 + .035), sbox(-sx / 2, -sz / 2, sx / 2, sz / 2)
            with s.at(RX(90)): s.extrude(o.difference(i), -.005, .018, frame, bevel=.006)
            s.flat(i, '-y', -.006, mat, w=.1)
            if louver:
                for k in range(1, int(sx / .2)): s.box(-sx / 2 + k * .2 - .006, -.03, -sz / 2, -sx / 2 + k * .2 + .006, 0, sz / 2, frame, b=0, skip='+y', w=.3)
        s.light('area', (x, y - .035, z), color, power, layer, (sx * .95, sz * .95), fixture=fixture)
    def tube_lamp(s, x, z, ln=1.3, y=None, power=60, along='x', drop=.0, broken=False, color='#e4f3e6', mat='mat_metalpaint_grey', layer='main'):
        y = s.top if y is None else y
        with s.at(T(x, y - drop, z), RY(0 if along == 'x' else 90)), s.lm(.6):
            if drop: 
                for q in (-ln * .35, ln * .35): s.tube([(q, 0, 0), (q, drop, 0)], .006, 'mat_darkmetal', 5, w=.4)
            s.extrude_x([(-.09, 0), (-.06, -.05), (.06, -.05), (.09, 0)], -ln / 2, ln / 2, mat)
            for q in (-.045, .045): s.tube([(-ln / 2 + .03, -.075, q), (ln / 2 - .03, -.075, q)], .014, 'emi_tube_cool' if not broken else 'mat_plastic_white', 8, w=.2)
            for q in (-ln / 2 + .02, ln / 2 - .02): s.cbox(q, -.07, 0, .04, .05, .14, mat, b=.004)
        if not broken: s.light('area', (x, y - drop - .1, z), color, power, layer, (ln * .95, .12) if along == 'x' else (.12, ln * .95), fixture=True)
    def extrude_x(s, prof, x0, x1, mat):
        """2d profile (z,y) convex-ish, extruded along x with caps"""
        with s.at(frame((x0, 0, 0), (0, 0, 1), (0, 1, 0))): s.extrude(Polygon(prof), x0 - x1, 0, mat, back=True, smooth=10)
    def globe(s, x, y, z, r=.16, power=60, color='#ffd49a', stem=0., mat='mat_brass', layer='main'):
        s.sphere(x, y, z, r, 'emi_bulb', 20, 12, w=.15)
        with s.at(T(x, y, z)): s.lathe([(r * .55, r * .84), (r * .5, r * 1.05), (r * .2, r * 1.2), (.012, r * 1.3)], mat, 16, w=.5)
        if stem: s.tube([(x, y + r * 1.2, z), (x, y + r * 1.2 + stem, z)], .009, mat, 6, w=.4)
        s.light('point', (x, y, z), color, power, layer, (r * 1.05,), fixture=True)
    def dome_lamp(s, x, y, z, r=.3, power=80, mat='mat_metalpaint_green', stem=.6, color='#ffe2b0', layer='main', angle=140, lit=True):
        with s.at(T(x, y, z)):
            pr = [(r, 0), (r * .98, .02)] + [(r * math.cos(t * math.pi / 16), .02 + r * .62 * math.sin(t * math.pi / 16)) for t in range(1, 7)] + [(r * .22, r * .68), (r * .16, r * .95), (.01, r * 1.0)]
            s.lathe(pr, mat, 24, crease=30, w=.6); s.lathe([(a - .008, b - .006) for a, b in pr[:-3]], 'mat_plastic_white', 24, flip=True, w=.4); s.sphere(0, .07, 0, r * .28, 'emi_bulb' if lit else 'mat_plastic_white', 14, 8, w=.2)
            if stem: s.tube([(0, r, 0), (0, r + stem, 0)], .008, 'mat_darkmetal', 6, w=.4)
        if lit: s.light('spot', (x, y - .06, z), color, power * 4, layer, (r * .3,), angle=angle, blend=.5, fixture=True, fi=power)
    # ---- emergency
    def exit_sign(s, x, y, z, yaw=0, hang=.0, arrow=None, power=1.3, both=True):
        with s.at(T(x, y, z), RY(yaw)):
            s.extrude(rrect(-.26, -.11, .26, .11, .03), -.03, .03, 'mat_plastic_white', bevel=.008, back=True)
            t, w = font.outline('EXIT', .115, 'sans', .03); fr = [1] + ([-1] if both else [])
            for sd in fr:
                with s.at(RY(0 if sd > 0 else 180)):
                    s.extrude(affinity.translate(t, 0, -.057), .028, .034, 'emi_em_exit', wside=.2, wface=.3); s.flat(rrect(-.235, -.09, .235, .09, .02).difference(t.buffer(.004)) if False else rrect(-.235, .088, .235, .094, .001), '+z', .0312, 'emi_em_exit', w=.2)
                    if arrow:
                        q = arrow * sd; s.flat(Polygon([(q * .245, 0), (q * .2, .035), (q * .2, -.035)]), '+z', .0325, 'emi_em_exit', w=.2)
                    s.light('area', (0, 0, .07), '#35ff86', power, 'emer', (.42, .16), (0, -.35, 1), fixture=sd == 1)
            if hang: s.tube([(0, .11, 0), (0, .11 + hang, 0)], .01, 'mat_chrome', 6, w=.4)
    def emer_lamp(s, side, v, y=2.75, power=22, spread=100):
        """twin-head battery light, cold white. Its beams are layer 'head': never baked, the game switches them"""
        with s.at(s.on(side, v), T(0, y, 0)):
            s.box(-.15, -.08, 0, .15, .08, .09, 'mat_plastic_cream', b=.015)
            for q in (-1, 1):
                with s.at(T(q * .11, .12, .09), RX(38), RY(q * 28)): s.lathe([(.03, -.03), (.055, .0), (.06, .05), (.052, .055)], 'mat_plastic_cream', 16); s.flat(circle(0, 0, .053, 16), '+y', .053, 'emi_em_lamp', w=.1)
                s.light('spot', (q * .11, .10, .16), '#b9d0ff', power * 2.2, 'head', (.05,), (q * .55, -.75, .8), angle=spread, blend=.8, fixture=q == 1, fi=power * .5)
            s.flat(circle(.1, -.04, .006, 8), '+z', .0915, 'emi_em_exit', w=.1)
    def strip(s, path, mat='emi_em_strip', y=.05, w=.011, power=0, dash=.30, gap=.95):
        """photoluminescent escape marking as it really is: short stickers, 22 mm wide, dull yellow-grey, a few of them gone"""
        r = random.Random(repr(path)); ln = LineString(path); n = int(ln.length / (dash + gap))
        for i in range(n):
            if r.random() < .14: continue
            a = (i + .5) * ln.length / n; p, q = ln.interpolate(a - dash / 2), ln.interpolate(a + dash / 2); s.flat(LineString([(p.x, p.y), (q.x, q.y)]).buffer(w, cap_style=2), '+y', s.y + .0022, mat, w=.2)
    # ---- what hangs in every public ceiling
    def sprinkler(s, x, z, y=None):
        y = s.top if y is None else y
        with s.at(T(x, y, z)), s.lm(.35):
            s.lathe([(.008, -.062), (.013, -.058), (.013, -.012), (.034, -.006), (.036, 0)], 'mat_chrome', 12, crease=30)
            for k in (-1, 1): s.tube([(k * .011, -.03, 0), (k * .015, -.05, 0), (k * .004, -.066, 0)], .0028, 'mat_brass', 5, w=.4)
            s.lathe([(.004, -.074), (.019, -.071), (.019, -.068), (.004, -.066)], 'mat_brass', 12, w=.4)
    def detector(s, x, z, y=None):
        y = s.top if y is None else y
        with s.at(T(x, y, z)), s.lm(.35): s.lathe([(.006, -.05), (.032, -.047), (.038, -.036), (.036, -.03), (.044, -.024), (.055, -.014), (.056, 0)], 'mat_enamel_stone', 18, crease=35)
    def speaker(s, x, z, y=None, r=.115):
        y = s.top if y is None else y
        with s.at(T(x, y, z)), s.lm(.35):
            s.lathe([(r * .86, -.004), (r * .97, -.009), (r * 1.04, -.006), (r * 1.06, 0)], 'mat_enamel_stone', 24, crease=50); s.flat(circle(0, 0, r * .88, 24), '-y', -.003, 'mat_plastic_black')
            for k in range(1, 6): s.lathe([(r * .14 * k + .004, -.0045), (r * .14 * k + .010, -.0045)], 'mat_enamel_stone', 20, w=.4)
    def diffuser(s, x, z, y=None, a=.6, mat='mat_enamel_stone', yaw=0):
        """four-way air outlet, three nested cones over a black hole"""
        y = s.top if y is None else y; h = a / 2
        with s.at(T(x, y, z), RY(yaw)), s.lm(.5):
            s.flat(sbox(-h * .84, -h * .84, h * .84, h * .84), '-y', -.001, 'mat_plastic_black')
            for r0, r1, d in ((1.0, .84, .012), (.74, .56, .02), (.47, .30, .026), (.2, .0, .026)):
                p, q = h * r0, h * r1; o = [(-p, -p), (p, -p), (p, p), (-p, p)]; i_ = [(-q, -q), (q, -q), (q, q), (-q, q)]
                for k in range(4): j = (k + 1) % 4; s.quad((o[k][0], -.003, o[k][1]), (o[j][0], -.003, o[j][1]), (i_[j][0], -d, i_[j][1]), (i_[k][0], -d, i_[k][1]), mat)
    def slot(s, x0, z0, x1, z1, y=None):
        """linear air slot"""
        y = s.top if y is None else y
        with s.lm(.45):
            s.flat(sbox(x0, z0, x1, z1), '-y', y - .002, 'mat_plastic_black'); ax = x1 - x0 > z1 - z0; m = (z0 + z1) / 2 if ax else (x0 + x1) / 2
            for q in (-1, 0, 1):
                w = (z1 - z0 if ax else x1 - x0) / 2; c = m + q * w; e = .012
                s.box(*((x0, y - .012, c - e, x1, y, c + e) if ax else (c - e, y - .012, z0, c + e, y, z1)), 'mat_enamel_stone', b=.003, skip='+y')
    def stains(s, n=3, seed=0, reg=None):
        """shapes for ceil('mat_ceil_tile', shapes=...): old water rings on n places of the room, not on a pattern"""
        reg = s.reg if reg is None else reg; x0, z0, x1, z1 = reg.bounds; r = random.Random(f'{s.rid}{seed}'); P = [(i * 4.8 + a * .6, -(j * 4.8 + b * .6), q * .6 + .16) for i in range(int(x0 // 4.8) - 1, int(x1 // 4.8) + 2) for j in range(int(-z1 // 4.8) - 1, int(-z0 // 4.8) + 2) for a, b, q in ((2.75, 2.42, .95), (.55, 6.4, .55), (4.9, 4.5, .35))]
        P = [p for p in P if reg.contains(Point(p[0], p[1]))]; r.shuffle(P); return [(circle(x, z, q, 20), 'mat_ceil_stain') for x, z, q in P[:n]]
    def hatch(s, x, z, y=None, a=.6):
        y = s.top if y is None else y; h = a / 2
        with s.at(T(x, y, z)), s.lm(.4), s.at(RX(90)): s.extrude(sbox(-h - .02, -h - .02, h + .02, h + .02).difference(sbox(-h, -h, h, h)), -.002, .006, 'mat_enamel_stone', bevel=.002); s.extrude(sbox(-h + .004, -h + .004, h - .004, h - .004), -.002, .003, 'mat_enamel_stone', bevel=.002); s.extrude(circle(h - .06, 0, .012, 10), .003, .005, 'mat_steel')
    def guard(s, x, z, ax, az, h=1.22, w=.05, y=None, mat='mat_steel'):
        """corner guard on an outside corner; ax, az = +-1 point out of the wall"""
        y = s.y + .2 if y is None else y
        with s.lm(.5): s.box(x + ax * .003, y, z - az * w, x - ax * .002, y + h, z + az * .003, mat, b=.002); s.box(x - ax * w, y, z + az * .003, x + ax * .003, y + h, z - az * .002, mat, b=.002)
    def trunking(s, path, w=.05, h=.032, mat='mat_enamel_stone'):
        """surface cable trunking along 3d points (straight runs), lid seam towards the room"""
        for a, b in zip(path[:-1], path[1:]):
            a, b = A(a, float), A(b, float); lo, hi = np.minimum(a, b), np.maximum(a, b); e = np.where(np.abs(b - a) > .01, 0, A([w, w, w]) / 2); s.box(*(lo - e), *(hi + e), mat, b=.003, w=.5)
    def services(s, y=None, avoid=(), step=3.6, air=7.2, talk=10.8, smoke=9., reg=None, off=(0, 0), air_a=.6):
        """sprinklers, detectors, speakers and air outlets on the raster a fitter would use, clear of everything in avoid (polygons, x z)"""
        y = s.top if y is None else y; r = (s.reg if reg is None else reg).buffer(-.35); no = unary_union([p.buffer(.22) for p in avoid]) if avoid else None; x0, z0, x1, z1 = r.bounds; used = []
        def put(st, f, clear, dx, dz):
            nx, nz = max(1, round((x1 - x0) / st)), max(1, round((z1 - z0) / st))
            for i in range(nx):
                for j in range(nz):
                    p = Point(x0 + (x1 - x0) * (i + .5) / nx + dx + off[0], z0 + (z1 - z0) * (j + .5) / nz + dz + off[1])
                    if not r.contains(p) or no is not None and no.intersects(p.buffer(clear)) or any(math.dist(p.coords[0], q) < clear + c for q, c in used): continue
                    used.append((p.coords[0], clear)); f(p.x, p.y)
        put(air, lambda a, b: s.diffuser(a, b, y, air_a), air_a * .75, .9, .4); put(step, lambda a, b: s.sprinkler(a, b, y), .08, 0, 0); put(talk, lambda a, b: s.speaker(a, b, y), .16, -.9, -.5); put(smoke, lambda a, b: s.detector(a, b, y), .1, .5, -.8)
    def cctv(s, x, z, y=None, sign=None):
        y = s.top if y is None else y
        with s.at(T(x, y, z)), s.lm(.6): s.lathe([(.01, -.17), (.05, -.165), (.085, -.14), (.105, -.1), (.11, -.06)], 'mat_plastic_black', 20, crease=60); s.lathe([(.11, -.06), (.125, -.055), (.13, -.02), (.12, 0)], 'mat_plastic_white', 20)
    def camsign(s, side, v, y=1.95, w=.62):
        """SMILE! YOU'RE ON CAMERA"""
        with s.at(s.on(side, v), T(0, y, 0)): s.poster(0, 0, w, w * 1.5, 1, frame='mat_metalpaint_black', d=.02)
    def poster(s, x, y, w, h, i, frame='mat_brass', d=.035, lit=False, wide=False, border=.035):
        """framed atlas cell (0-7 portrait, 8-11 wide) centred x, bottom y. draws in local wall frame"""
        s.extrude(sbox(x - w / 2 - border, y - border, x + w / 2 + border, y + h + border).difference(sbox(x - w / 2, y, x + w / 2, y + h)), 0, d, frame, bevel=.008)
        if i < 8: u0, v0, u1, v1 = (i % 4) / 4, 1 - (i // 4 + 1) * .375, (i % 4 + 1) / 4, 1 - (i // 4) * .375
        else: j = i - 8; u0, v0, u1, v1 = (j % 2) / 2, .25 - (j // 2 + 1) * .125, (j % 2 + 1) / 2, .25 - (j // 2) * .125
        e = .002; s.add([[(x - w / 2, y, d * .4), (x + w / 2, y, d * .4), (x + w / 2, y + h, d * .4)], [(x - w / 2, y, d * .4), (x + w / 2, y + h, d * .4), (x - w / 2, y + h, d * .4)]], 'emi_posters' if lit else 'mat_posters', uv=[[(u0 + e, v0 + e), (u1 - e, v0 + e), (u1 - e, v1 - e)], [(u0 + e, v0 + e), (u1 - e, v1 - e), (u0 + e, v1 - e)]], w=.3 if lit else 1, chart=True)
    # ---- signs: local xy plane, +z towards viewer
    def letters(s, txt, h, face, side='mat_plastic_white', d=.12, weight=.22, z=0, bevel=.012, font_=None, back=None, **k):
        p, w = font.text(txt, h, weight, **k) if not font_ else font.outline(txt, h, font_, k.get('track', .02))
        if back: s.extrude(p.buffer(h * .09, quad_segs=5).simplify(h * .006), z, z + .03, back, bevel=.008, wside=.5)
        s.extrude(p, z + (.03 if back else 0), z + d, face, side, bevel=min(bevel, h * .03), wside=.5, wface=.35); return w
    def neon(s, txt, h, mat, z=.05, r=.014, **k):
        sk, w = font.skeleton(txt, h, **k)
        for l in sk: s.tube([(x, y, z) for x, y in l] if len(l) > 1 else l, r, mat, 7, w=.25)
        return w
    def neonpath(s, pts, mat, r=.014, z=.05, closed=False): s.tube([(p[0], p[1], z if len(p) < 3 else p[2]) for p in pts], r, mat, 7, closed=closed, w=.25)
    def smile(s, R, mat, side='mat_plastic_white', d=.08, z=0, eyes=True, k=.16):
        """Merryfield mark: two dots and a wide smile"""
        g = [LineString(arcpts(0, .18 * R, .78 * R, 200, 340, 28)).buffer(R * k * .6, quad_segs=6)]
        if eyes: g += [ellipse(-.3 * R, .3 * R, R * .1, R * .17, 24), ellipse(.3 * R, .3 * R, R * .1, R * .17, 24)]
        s.extrude(unary_union(g), z, z + d, mat, side, bevel=.012, wside=.5, wface=.4)
    # ---- objects
    def column(s, x, z, r=.45, y0=None, y1=None, tile_='mat_glaze_oxblood', upper='mat_wall_stone', th=2.4, base='mat_terrazzo_charcoal', cap='mat_ceil_white', ring='mat_brass', glow=True, seg=36, field='mat_glaze_cream', dado=1.0, line='mat_glaze_bottle'):
        """glazed tile in 10 cm courses: dado, one course of another glaze, field; whole tiles all the way round"""
        y0 = s.y if y0 is None else y0; y1 = s.top if y1 is None else y1; h = y1 - y0; k = round(2 * math.pi * r * 10) / 10 / (2 * math.pi * r)
        with s.at(T(x, y0, z)):
            s.lathe([(r + .07, 0), (r + .07, .15), (r + .055, .185), (r + .012, .2), (r - .01, .202)], base, seg, crease=30)
            s.lathe([(r, .2), (r, .2 + dado)], tile_, seg, uvs=k); d = .2 + dado
            s.lathe([(r, d), (r + .012, d + .003), (r + .012, d + .017), (r, d + .02)], ring, seg, crease=60, w=.6); s.lathe([(r, d + .02), (r, d + .12)], line, seg, uvs=k); s.lathe([(r, d + .12), (r + .008, d + .123), (r + .008, d + .131), (r, d + .134)], ring, seg, crease=60, w=.6)
            s.lathe([(r, d + .134), (r, th)], field, seg, uvs=k)
            s.lathe([(r, th), (r + .02, th + .008), (r + .024, th + .03), (r + .02, th + .052), (r - .02, th + .06)], ring, seg, crease=60); s.lathe([(r - .03, th + .06), (r - .03, h - .62)], upper, seg)
            if glow:
                s.lathe([(r - .03, h - .62), (r + .0, h - .6), (r + .02, h - .56), (r + .16, h - .46), (r + .2, h - .42), (r + .2, h - .38), (r + .17, h - .37)], cap, seg, crease=40); s.lathe([(r + .17, h - .37), (r - .02, h - .37)], cap, seg, w=.4); s.lathe([(r - .02, h - .37), (r - .02, h)], upper, seg)
                s.flat(circle(0, 0, r + .14, seg).difference(circle(0, 0, r + .05, seg)), '+y', h - .355, 'emi_cove', w=.1)
                for k in range(4): a = k * math.pi / 2; s.light('area', ((r + .1) * math.cos(a), h - .34, (r + .1) * math.sin(a)), '#ffcf94', 5.5, 'main', (.3, .3), (.35 * math.cos(a), 1, .35 * math.sin(a)))
            else: s.lathe([(r - .03, h - .62), (r + .1, h - .3), (r + .1, h)], cap, seg, crease=20)
        s.col(x - r, y0, z - r, x + r, y1, z + r, 'cyl')
    def leaf(s, p, d, ln, wd, mat, droop=.5, seg=4):
        """one folded rubbery leaf from p in direction d (3d)"""
        d = unit(A(d, float)); si = unit(np.cross(d, (0, 1, 0)) + 1e-6); P = []; q = A(p, float); dd = d.copy(); prof = [0.12, .75, 1., .72, .03]
        for i in range(seg + 1): P.append((q.copy(), dd.copy(), wd * prof[i] / 2)); dd = unit(dd - A([0, droop / seg * (i + .6) * .8, 0])); q = q + dd * ln / seg
        t, n = [], []
        for i in range(seg):
            (a, da, wa), (b, db, wb) = P[i], P[i + 1]
            for sg in (-1, 1):
                up0, up1 = np.cross(si, da), np.cross(si, db); ea = a + si * wa * sg + up0 * wa * .35; eb = b + si * wb * sg + up1 * wb * .35; na, nb = unit(up0 - si * sg * .35), unit(up1 - si * sg * .35)
                if sg < 0: na, nb = unit(up0 + si * .35), unit(up1 + si * .35)
                for tri, nn in (((a, b, eb), (na, nb, nb)), ((a, eb, ea), (na, nb, na))):
                    tri = A(tri); nn = A(nn); g = np.cross(tri[1] - tri[0], tri[2] - tri[0]); u = nn if nn[0][1] > -9 else nn
                    if g @ up0 < 0: tri = tri[::-1]; nn = nn[::-1]
                    t.append(tri); n.append(nn); t.append(tri[::-1]); n.append(-nn[::-1])
        s.add(t, mat, n, w=.22)
    def plant(s, x, y, z, r=.8, n=26, kind=0, seed=0):
        R = random.Random(seed * 7 + 3); mats = ['mat_leaf', 'mat_leaf_dark', 'mat_leaf_light']
        for i in range(n):
            a = i * 2.39996 + R.random() * .4; e = R.uniform(.35, 1.35) if kind == 0 else R.uniform(.9, 1.45); l = r * R.uniform(.75, 1.15) * (1 if kind == 0 else 1.5); d = (math.cos(a) * math.cos(e), math.sin(e), math.sin(a) * math.cos(e)); rr = R.uniform(0, .12) * r
            s.leaf((x + math.cos(a) * rr, y + R.uniform(0, .06), z + math.sin(a) * rr), d, l, r * (.34 if kind == 0 else .13), mats[(i * 5 + seed) % 3], droop=1.5 if kind == 0 else .9)
    def planter(s, x, z, r=.75, h=.5, mat='mat_mosaic_coral', seed=0, kind=0, pl=1.0):
        with s.at(T(x, s.y, z)):
            s.lathe([(r - .06, 0), (r - .06, .07), (r, .09), (r, h - .07)], mat, 32, crease=30, uvs=round(2 * math.pi * r * 10) / 10 / (2 * math.pi * r)); s.lathe([(r, h - .07), (r + .035, h - .06), (r + .05, h - .03), (r + .035, h), (r - .06, h + .005), (r - .1, h - .01), (r - .1, h - .1)], 'mat_travertine', 32, crease=50); s.flat(circle(0, 0, r - .1, 24), '+y', h - .09, 'mat_soil')
            s.plant(0, h - .1, 0, .95 * pl, 30, kind, seed); s.plant(.3 * r, h - .1, .25 * r, .55 * pl, 14, 0, seed + 5); s.plant(-.35 * r, h - .1, .1 * r, .5 * pl, 14, 0, seed + 9)
        s.col(x - r, s.y, z - r, x + r, s.y + h, z + r, 'cyl')
    def pipe(s, path, r, mat, clamps=0, elbow=True, **k):
        """polyline pipe with rounded elbows"""
        P = [A(p, float) for p in path]; out = [P[0]]
        for a, b, c in zip(P[:-2], P[1:-1], P[2:]):
            if not elbow: out.append(b); continue
            d0, d1 = unit(a - b), unit(c - b); R = min(r * 2.6, np.linalg.norm(a - b) * .45, np.linalg.norm(c - b) * .45); p0, p1 = b + d0 * R, b + d1 * R
            out += [(1 - t) ** 2 * p0 + 2 * t * (1 - t) * b + t * t * p1 for t in (0, .25, .5, .75, 1)]
        out.append(P[-1]); s.tube(out, r, mat, k.pop('sides', 10), **k)
        for a, b in zip(P[:-1], P[1:]):
            L_ = np.linalg.norm(b - a); n = int(L_ / clamps) if clamps else 0
            for i in range(n): q = a + (b - a) * (i + .5) / n; d = unit(b - a); s.tube([q - d * .025, q + d * .025], r * 1.18, 'mat_darkmetal', 10, w=.4)
    def duct(s, x0, z0, x1, z1, y, w=.6, h=.4, mat='mat_duct', joint=1.2):
        ax = 'x' if abs(x1 - x0) > abs(z1 - z0) else 'z'; a, b = sorted((x0, x1) if ax == 'x' else (z0, z1)); n = max(1, round((b - a) / joint))
        if ax == 'x': s.box(a, y, z0 - w / 2, b, y + h, z0 + w / 2, mat, b=.01)
        else: s.box(x0 - w / 2, y, a, x0 + w / 2, y + h, b, mat, b=.01)
        for i in range(n + 1):
            p = a + (b - a) * i / n; e = .02
            if ax == 'x': s.box(p - .02, y - e, z0 - w / 2 - e, p + .02, y + h + e, z0 + w / 2 + e, mat, b=.004, w=.5)
            else: s.box(x0 - w / 2 - e, y - e, p - .02, x0 + w / 2 + e, y + h + e, p + .02, mat, b=.004, w=.5)
    def valve(s, p, axis, r=.14, mat='mat_metalpaint_red'):
        with s.at(frame(p, *{'x': ((0, 1, 0), (0, 0, 1)), 'y': ((0, 0, 1), (1, 0, 0)), 'z': ((1, 0, 0), (0, 1, 0))}[axis])):
            s.tube([(r * math.cos(t * math.pi / 10), r * math.sin(t * math.pi / 10), .14) for t in range(20)], .016, mat, 7, closed=True, w=.6)
            for k in range(3): a = k * math.pi / 3; s.tube([(r * math.cos(a), r * math.sin(a), .14), (-r * math.cos(a), -r * math.sin(a), .14)], .01, mat, 6, w=.4)
            s.tube([(0, 0, 0), (0, 0, .16)], .02, 'mat_steel', 8, w=.5)
    def railing(s, path, y, h=1.08, gap=1.4, glass=None, ends=True):
        """brass top rail + posts + shoe; glass panels collected in `glass` list as quads"""
        for a, b in zip(path[:-1], path[1:]):
            a, b = A(a, float), A(b, float); Ln = np.linalg.norm(b - a); n = max(1, round(Ln / gap)); d = (b - a) / Ln
            for i in range(n + 1):
                p = a + d * Ln * i / n
                with s.at(T(p[0], y, p[1])): s.lathe([(.045, 0), (.045, .02), (.022, .035), (.022, h - .06), (.03, h - .045), (.03, h - .03)], 'mat_brass', 12, crease=40, w=.7)
                if i < n and glass is not None: q = a + d * (Ln * i / n + .06); r = a + d * (Ln * (i + 1) / n - .06); glass.append(((q[0], q[1]), (r[0], r[1]), y + .11, y + h - .12))
            s.tube([(a[0], y + h, a[1]), (b[0], y + h, b[1])], .034, 'mat_brass', 14); s.tube([(a[0], y + h - .1, a[1]), (b[0], y + h - .1, b[1])], .011, 'mat_brass', 6, w=.5); s.tube([(a[0], y + .1, a[1]), (b[0], y + .1, b[1])], .011, 'mat_brass', 6, w=.5)
        if ends:
            for p in path[1:-1]: s.sphere(p[0], y + h, p[1], .036, 'mat_brass', 14, 8, w=.5)
    def curtain(s, x0, x1, y0, y1, mat, folds=8, amp=.05, z=0, gather=1., two=False):
        """velvet curtain in local xy plane with sine folds"""
        n = folds * 6; t = np.linspace(0, 1, n + 1); X = x0 + (x1 - x0) * t + np.sin(t * folds * 4 * math.pi) * amp * .35; Z = z + np.sin(t * folds * 2 * math.pi) * amp; rows = 5; V = []
        for r in range(rows + 1): f = r / rows; sw = amp * .15 * math.sin(f * 5); V.append(np.stack([X + sw, np.full(n + 1, y1 + (y0 - y1) * f), Z * (.55 + .55 * f)], -1))
        V = A(V); dx = np.gradient(V, axis=1); dy = np.gradient(V, axis=0); N = unit(np.cross(dx, -dy)); arc = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(V[-1], axis=0), axis=1))]); U = np.stack(np.broadcast_arrays(arc[None], V[..., 1]), -1)
        f = lambda G: np.concatenate([np.stack([G[1:, :-1], G[1:, 1:], G[:-1, 1:]], 2).reshape(-1, 3, G.shape[-1]), np.stack([G[1:, :-1], G[:-1, 1:], G[:-1, :-1]], 2).reshape(-1, 3, G.shape[-1])])
        U2 = np.stack(np.broadcast_arrays(np.linspace(0, abs(x1 - x0), n + 1)[None], V[..., 1]), -1); q, m, u, u2 = f(V), f(N), f(U), f(U2); g = np.cross(q[:, 1] - q[:, 0], q[:, 2] - q[:, 0]); fl = (g * m.sum(1)).sum(1).mean() < 0
        if fl: q, u, u2 = q[:, ::-1], u[:, ::-1], u2[:, ::-1]; m = m[:, ::-1]
        s.add(q, mat, m, uv=u, uv2=u2)
        if two: s.add(q[:, ::-1], mat, -m[:, ::-1], uv=u[:, ::-1], uv2=u2[:, ::-1])
    def vent(s, side, v, y, w=.6, h=.35, mat='mat_metalpaint_grey'):
        with s.at(s.on(side, v), T(0, y, 0)): 
            s.extrude(sbox(-w / 2, 0, w / 2, h).difference(sbox(-w / 2 + .03, .03, w / 2 - .03, h - .03)), 0, .02, mat, bevel=.005); s.flat(sbox(-w / 2 + .03, .03, w / 2 - .03, h - .03), '+z', .002, 'mat_plastic_black', w=.3)
            for k in range(int((h - .06) / .035)):
                with s.at(T(0, .05 + k * .035, .008), RX(-35)): s.box(-w / 2 + .03, -.002, -.012, w / 2 - .03, .002, .012, mat, b=0, w=.4)
