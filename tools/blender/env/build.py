"""Build zones: geometry -> UV2 -> FBX + cached .blend + per zone json.
python build.py [--zones a,b] [--layout FILE] [--out DIR] [--nofbx]
--layout: the plan (default: the layout.json of the game). --out: where the FBX go (default: game/Assets/Art/Env for today's plan, <cache>/fbx for any other,
so that a test of the larger mall never overwrites the building the game loads)."""
import sys, os, json, time, argparse, importlib
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
import numpy as np, bpy
from lib import mats, blend, arch
from lib.heal import heal
from lib.arch import Zone, L
CACHE = arch.CACHE + '/zones'; os.makedirs(CACHE, exist_ok=True)
SIZE = dict(concourse_g=2048, concourse_f=2048, food_court=1024, home_floor=2048, car_park=2048, cat_ring=2048, cat_home=2048, ew_street=2048, mgmt=512)
SMALL = ('fitting', 'wc_f', 'restrooms', 'svc_west', 'svc_n', 'svc_s', 'svc_w', 'svc_e', 'svc_lift', 'exit_corridor', 'exit_lobby', 'cinema_foyer', 'closed_shop_a', 'closed_shop_b', 'stairs_g', 'stairs_f', 'stairs_b')
EYES = dict(concourse_g=[(x, 6.6, z) for x in (-9, 0, 9) for z in (-7, 7)] + [(x, 6.6, 0) for x in (-11, 11)], concourse_f=[(x, 1.65, z) for x in (-8, 0, 8) for z in (-7, 0, 7)], exterior=[(x, 1.65, z) for x in (-8, 0, 8) for z in (26, 32, 40)])      # rooms one looks into from another storey
def registry():
    R = {}
    old = ['concourse', 'shops', 'upper', 'basement', 'sets']; more = sorted(f[:-3] for f in os.listdir(HERE + '/zones') if f.endswith('.py') and not f.startswith('_') and f[:-3] not in old)
    for m in old + more:
        z = importlib.import_module('zones.' + m).Z; two = set(z) & set(R)
        if two: raise SystemExit(f'zones/{m}.py builds rooms that another file has: {sorted(two)}')
        R.update(z)
    return R
def make(rid, fn):
    z = Zone(rid); z.glass, z.rail_glass, z.sky_glass, z.extra = [], [], [], {}; fn(z); return z
def main():
    ap = argparse.ArgumentParser(); ap.add_argument('--zones'); ap.add_argument('--layout'); ap.add_argument('--out'); ap.add_argument('--nofbx', action='store_true'); a = ap.parse_args(); ENV = a.out or (arch.CACHE + '/fbx' if arch.OTHER else blend.ART + '/Env'); os.makedirs(ENV, exist_ok=True); R = registry(); names = a.zones.split(',') if a.zones else [n for n in R if n in L['rooms'] or n in ('exterior', 'bedroom')]
    for n in names:
        t = time.time(); blend.reset(); z = make(n, R[n]); turned = heal(z, EYES.get(n, ())); size = SIZE.get(n, 512 if n in SMALL or z.r and (z.rect[2] - z.rect[0]) * (z.rect[3] - z.rect[1]) < 60 else 1024); big = n.startswith('concourse')
        d = z.pack(z.arrays(mats.tile), size, 2 if size > 512 else 2); objs = blend.to_objects(d, n, z.mats, z.rect if big else None, z.objs); c = bpy.data.collections.new(n + '_lights'); bpy.context.scene.collection.children.link(c)
        if not a.nofbx: blend.export_fbx(objs, f'{ENV}/{n}.fbx')
        ls = [l for l in z.lights if l['kind'] != 'none']; [blend.lamp(l, i, c) for i, l in enumerate(ls)]
        json.dump(dict(**(dict(parts=blend.parts_of(objs)) if big else {}), size=size, tris=z.tris(), density=round(d['density'], 1), mats=sorted(z.mats), objects=[o.name for o in objs], cols=z.cols, glass=[list(map(lambda v: v if isinstance(v, (str, float, int)) else [list(map(float, p)) if hasattr(p, '__len__') else p for p in v], g)) for g in z.glass], rail_glass=z.rail_glass, sky_glass=z.sky_glass,
                       fixtures=[dict(pos=[round(v, 3) for v in l['pos']], color=l['color'], intensity=round(l.get('fi') or l['power'], 1), layer=l['layer']) for l in z.lights if l['fixture'] and l['layer'] != 'head'], heads=[dict(pos=[round(v, 3) for v in l['pos']], dir=[round(v, 3) for v in l['d']], angle=l['angle'], color=l['color'], intensity=round(l['power'], 1)) for l in z.lights if l['layer'] == 'head'], extra=z.extra, named={k: dict(pos=v[1], yaw=v[2]) for k, v in z.objs.items()}), open(f'{CACHE}/{n}.json', 'w'), default=float)
        bpy.ops.wm.save_as_mainfile(filepath=f'{CACHE}/{n}.blend', compress=False)
        print(f'BUILT {n} tris={z.tris()} charts={len(d["sz"])} texel/m={d["density"]:.1f} size={size} mats={len(z.mats)} lights={len(ls)} turned={turned[0]} backed={turned[1]} {time.time() - t:.1f}s', flush=True)
if __name__ == '__main__': main()
