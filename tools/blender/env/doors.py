"""Door leaves, one FBX per size: game/Assets/Art/Env/door_<look>_<w>x<h>.fbx (cm).
Pivot = bottom centre of the leaf, hinge edge at -x, free edge (handle) at +x, handles on both faces. python doors.py [--layout FILE]
With another plan than the game's the leaves go to <cache>/fbx and the list to <cache>/doors.json"""
import sys, os, json; HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
from lib.arch import *; from lib.arch import CACHE, OTHER; from lib import blend, mats
import bpy
OUT = {}; FBX = CACHE + '/fbx' if OTHER else blend.ART + '/Env'; os.makedirs(FBX, exist_ok=True)
def leaf(g, w, h, mat, t=.05, b=.006): g.box(-w / 2 + .004, .01, -t / 2, w / 2 - .004, h - .006, t / 2, mat, b=b, seg=2)
def lever(g, w, mat='mat_steel', t=.05, y=1.03):
    for s in (0, 180):
        with g.at(RY(s)):
            f = 1 if s == 0 else -1; x = f * (w / 2 - .075); g.extrude(rrect(x - .028, y - .11, x + .028, y + .11, .02), t / 2, t / 2 + .008, mat, bevel=.003)
            g.tube([(x, y + .03, t / 2), (x, y + .03, t / 2 + .05), (x - f * .02, y + .03, t / 2 + .056), (x - f * .13, y + .03, t / 2 + .056)], .0105, mat, 10); g.extrude(circle(x, y - .05, .011, 14), t / 2 + .008, t / 2 + .012, 'mat_brass')
def both(g, fn):
    for s in (0, 180):
        with g.at(RY(s)): fn(1 if s == 0 else -1)
def hinges(g, w, h, t=.05):
    for y in (.22, h / 2, h - .24): g.cyl(-w / 2 + .002, y, 0, .011, .1, 'mat_steel', 12, b=.002)
def metal(g, w, h):
    leaf(g, w, h, 'mat_metalpaint_green'); lever(g, w); hinges(g, w, h)
    def f(s):
        g.extrude(rrect(-w / 2 + .03, .03, w / 2 - .03, .34, .01), .025, .0275, 'mat_steel', bevel=.001)
        x = s * (w / 2 - .27); g.extrude(rrect(x - .09, 1.34, x + .09, 1.92, .03).difference(rrect(x - .065, 1.365, x + .065, 1.895, .02)), .025, .036, 'mat_metalpaint_grey', bevel=.004); g.flat(rrect(x - .065, 1.365, x + .065, 1.895, .02), '+z', .0265, 'mat_plastic_charcoal')
        for i in range(1, 4): g.box(x - .065 + i * .0325 - .0008, 1.365, .0265, x - .065 + i * .0325 + .0008, 1.895, .0275, 'mat_plastic_grey', b=0)
        for i in range(1, 14): g.box(x - .065, 1.365 + i * .038, .0265, x + .065, 1.3666 + i * .038, .0275, 'mat_plastic_grey', b=0)
        g.box(-s * (w / 2 - .06) - .02, h - .16, .025, -s * (w / 2 - .06) + .02 + .0, h - .1, .07, 'mat_metalpaint_grey', b=.006); g.box(min(-s * (w / 2 - .08), s * .02), h - .15, .05, max(-s * (w / 2 - .08), s * .02), h - .12, .065, 'mat_metalpaint_grey', b=.004)
    both(g, f)
def cinema(g, w, h):
    leaf(g, w, h, 'mat_velvet_plum', .05, .01); hinges(g, w, h)
    def f(s):
        for x0, y0, x1, y1 in ((-w / 2 + .02, .03, w / 2 - .02, .3),): g.extrude(rrect(x0, y0, x1, y1, .01), .025, .0285, 'mat_brass', bevel=.0015)
        c = 1.58; g.extrude(circle(0, c, .17, 40).difference(circle(0, c, .135, 40)), .025, .042, 'mat_brass', bevel=.005); g.flat(circle(0, c, .137, 36), '+z', .027, 'mat_plastic_black')
        x = s * (w / 2 - .085); g.extrude(rrect(x - .045, .88, x + .045, 1.3, .045), .025, .028, 'mat_brass', bevel=.0015); g.tube([(x, .93, .026), (x, .95, .066), (x, 1.23, .066), (x, 1.25, .026)], .0125, 'mat_brass', 12)
        for y in (.42, .72, 1.02, 1.92, 2.2):
            for i in range(5):
                q = -w / 2 + .09 + i * (w - .18) / 4
                if abs(q - x) < .07 and .8 < y < 1.35: continue
                if y < h - .1: g.sphere(q, y, .025, .011, 'mat_brass', 10, 6, sy=1.)
    both(g, f)
def studio(g, w, h):
    leaf(g, w, h, 'mat_wood_walnut', .06, .008); hinges(g, w, h)
    def f(s):
        g.extrude(rrect(-w / 2 + .03, .03, w / 2 - .03, .32, .01), .03, .033, 'mat_steel', bevel=.001); x = s * (w / 2 - .09); g.extrude(rrect(x - .045, .92, x + .045, 1.3, .01), .03, .033, 'mat_steel', bevel=.001); g.tube([(x, .96, .03), (x, .96, .075), (x, 1.26, .075), (x, 1.26, .03)], .0125, 'mat_steel', 12)
        q = -s * .02; g.extrude(rrect(q - .2, 1.42, q + .2, 1.98, .02).difference(rrect(q - .17, 1.45, q + .17, 1.95, .012)), .03, .044, 'mat_metalpaint_black', bevel=.004); g.flat(rrect(q - .17, 1.45, q + .17, 1.95, .012), '+z', .0315, 'mat_plastic_black')
        t, _ = font.outline('THE LIVING WINDOW', .05, 'sans'); g.flat(affinity.translate(t, 0, 2.24), '+z', .0308, 'mat_wall_mustard'); t, _ = font.outline('AUDIENCE THIS WAY', .03, 'sansb'); g.flat(affinity.translate(t, 0, 2.17), '+z', .0308, 'mat_plastic_cream')
    both(g, f)
def office(g, w, h):
    leaf(g, w, h, 'mat_wood_walnut', .045, .004); lever(g, w, 'mat_brass', .045); hinges(g, w, h, .045)
    def f(s):
        g.extrude(rrect(-w / 2 + .03, .03, w / 2 - .03, .26, .006), .0225, .025, 'mat_brass', bevel=.001)
        for i in (-1, 1): g.extrude(circle(i * (w / 2 - .05), .06, .005, 8), .025, .0262, 'mat_steel'); g.extrude(circle(i * (w / 2 - .05), .23, .005, 8), .025, .0262, 'mat_steel')
    both(g, f)
def chapel(g, w, h):
    n = 4; p = (w - .01) / n
    g.box(-w / 2 + .012, .02, -.018, w / 2 - .012, h - .02, .018, 'mat_plastic_black', b=0)
    with g.rot():
        for i in range(n): x = -w / 2 + .005 + i * p; j = (i * 7 % 3 - 1) * .004; g.box(x + .002, .012, -.03 + j, x + p - .002, h - .008 - (i % 2) * .006, .03 + j, 'mat_planks_old', b=.008, seg=2)
    def f(s):
        for y in (.42, h - .5):
            pl = Polygon([(-s * w / 2 * .98, y - .035), (s * w * .3, y - .022), (s * w * .36, y - .05), (s * w * .44, y), (s * w * .36, y + .05), (s * w * .3, y + .022), (-s * w / 2 * .98, y + .035)]); g.extrude(shapely.geometry.polygon.orient(pl), .03, .042, 'mat_rust', bevel=.004); [g.sphere(-s * w / 2 + s * (.1 + i * .17), y, .043, .012, 'mat_rust', 10, 6) for i in range(4)]
        x = s * (w / 2 - .12)
        with g.at(T(x, 1.05, .04)): g.lathe([(.001, 0), (.05, 0), (.046, .012), (.001, .018)], 'mat_rust', 20) if False else g.extrude(circle(0, .07, .035, 18), -.004, .012, 'mat_rust', bevel=.004); g.tube([(.055 * math.sin(a * math.pi / 10), .07 - .06 + .055 * math.cos(a * math.pi / 10) - .01, .02) for a in range(20)], .0085, 'mat_rust', 9, closed=True)
    both(g, f)
def exit_(g, w, h):
    leaf(g, w, h, 'mat_metalpaint_red'); hinges(g, w, h)
    def f(s):
        g.extrude(rrect(-w / 2 + .03, .03, w / 2 - .03, .4, .01), .025, .0275, 'mat_steel', bevel=.001)
        g.box(-w / 2 + .05, .99, .025, w / 2 - .05, 1.09, .05, 'mat_steel', b=.006); g.box(-w / 2 + .12, 1.005, .05, w / 2 - .12, 1.075, .095, 'mat_steel', b=.018, seg=2)
        for q in (-1, 1): g.box(q * (w / 2 - .1) - .045, .975, .025, q * (w / 2 - .1) + .045, 1.105, .1, 'mat_metalpaint_black', b=.012, seg=2)
        g.extrude(rrect(-.24, 1.5, .24, 1.7, .02), .025, .028, 'mat_plastic_white'); t, _ = font.text('PUSH', .12, .22); g.flat(affinity.translate(t, 0, 1.54), '+z', .0285, 'mat_plastic_red')
    both(g, f)
def lift(g, w, h):
    leaf(g, w, h, 'mat_steel', .045, .003)
    def f(s):
        g.extrude(rrect(-w / 2 + .004, .02, w / 2 - .004, .9, .002), .0225, .0245, 'mat_diamond'); g.box(-w / 2 + .004, .9, .02, w / 2 - .004, .925, .028, 'mat_brass', b=.003); g.box(-w / 2 + .004, h - .32, .02, w / 2 - .004, h - .3, .027, 'mat_brass', b=.003)
        for r in (.34, .27, .2): g.extrude(circle(s * w / 2, 1.55, r, 56).difference(circle(s * w / 2, 1.55, r - .03, 56)).intersection(sbox(-w / 2 + .006, 0, w / 2 - .006, 9)), .0225, .0245, 'mat_brass')
    both(g, f)
def glassd(g, w, h):
    t = .045
    for x in (-w / 2 + .004, w / 2 - .074): g.box(x, .01, -t / 2, x + .07, h - .006, t / 2, 'mat_brass', b=.006, seg=2)
    g.box(-w / 2 + .07, .01, -t / 2, w / 2 - .07, .26, t / 2, 'mat_brass', b=.006, skip='-x+x'); g.box(-w / 2 + .07, h - .1, -t / 2, w / 2 - .07, h - .006, t / 2, 'mat_brass', b=.006, skip='-x+x'); g.box(-w / 2 + .07, .26, -.005, w / 2 - .07, h - .1, .005, 'mat_glass', b=0)
    def f(s):
        x = s * (w / 2 - .035); g.tube([(x, .75, t / 2), (x, .78, .09), (x, 1.5, .09), (x, 1.53, t / 2)], .017, 'mat_brass', 14); 
        n = int((w - .2) / .07)      # etched band at the height of a belt, so that it never runs through a face behind the glass; a few squares picked off
        for i in range(n):
            if (i * 7 + round(w * 100)) % 11: g.flat(sbox(-n * .035 + i * .07 + .012, 1.10, -n * .035 + i * .07 + .058, 1.146), '+z', .0056, 'mat_enamel_cream', w=.3)
    both(g, f)
KIND = dict(metal=metal, exit=exit_, lift=lift, glass=glassd)
def main():
    doors = {}
    for d, v in L['doors'].items():
        k = v['kind']
        if k not in ('metal', 'wood', 'exit', 'lift', 'glass'): continue
        n = 2 if k in ('glass', 'lift') or v['w'] > 1.5 else 1; w = v['w'] / n; look = {'d_studio': 'studio', 'd_chapel': 'chapel'}.get(d, 'cinema' if 'cinema' in d else 'office') if k == 'wood' else k; nm = f'door_{look}_{round(w * 100)}x{round(v["h"] * 100)}'; doors[d] = nm
        if nm in OUT: continue
        blend.reset(); g = Zone('door'); {'studio': studio, 'chapel': chapel, 'cinema': cinema, 'office': office}.get(look, KIND.get(k))(g, w, v['h']); a = g.pack(g.arrays(mats.tile), 512, 2); o = blend.to_objects(a, nm, g.mats); blend.export_fbx(o, f'{FBX}/{nm}.fbx'); OUT[nm] = dict(w=w, h=v['h'], tris=g.tris(), mats=g.mats); print('DOOR', nm, g.tris(), flush=True)
        bpy.ops.wm.save_as_mainfile(filepath=f'{CACHE}/{nm}.blend')
    json.dump(dict(doors=doors, models=OUT), open(CACHE + '/doors.json' if OTHER else HERE + '/doors.json', 'w'), indent=1)
if __name__ == '__main__': main()
