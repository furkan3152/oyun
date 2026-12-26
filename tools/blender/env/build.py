"""Build zones: geometry -> UV2 -> FBX + cached .blend + per zone json.   python build.py [--zones a,b] [--cache dir] [--size N]"""
import sys, os, json, time, argparse, importlib
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
import numpy as np, bpy
from lib import mats, blend, arch
from lib.arch import Zone, L
CACHE = os.environ.get('ENV_CACHE', '/tmp/claude-0/s/282951432626/scratchpad/env') + '/zones'; os.makedirs(CACHE, exist_ok=True); ENV = blend.ART + '/Env'
SIZE = dict(concourse_g=2048, concourse_f=2048, food_court=1024)
SMALL = ('fitting', 'restrooms', 'svc_west', 'svc_n', 'svc_s', 'svc_w', 'svc_e', 'svc_lift', 'exit_corridor', 'exit_lobby', 'cinema_foyer', 'closed_shop_a', 'closed_shop_b', 'stairs_g', 'stairs_f', 'stairs_b')
def registry():
    R = {}
    for m in ('concourse', 'shops', 'upper', 'basement', 'sets'):
        if os.path.exists(f'{HERE}/zones/{m}.py'): R.update(importlib.import_module('zones.' + m).Z)
    return R
def make(rid, fn):
    z = Zone(rid); z.glass, z.rail_glass, z.sky_glass, z.extra = [], [], [], {}; fn(z); return z
def main():
    ap = argparse.ArgumentParser(); ap.add_argument('--zones'); ap.add_argument('--nofbx', action='store_true'); a = ap.parse_args(); R = registry(); names = a.zones.split(',') if a.zones else list(R)
    for n in names:
        t = time.time(); blend.reset(); z = make(n, R[n]); size = SIZE.get(n, 512 if n in SMALL else 1024); big = n.startswith('concourse')
        d = z.pack(z.arrays(mats.tile), size, 2 if size > 512 else 2); objs = blend.to_objects(d, n, z.mats, 16. if big else None, z.objs); c = bpy.data.collections.new(n + '_lights'); bpy.context.scene.collection.children.link(c)
        if not a.nofbx: blend.export_fbx(objs, f'{ENV}/{n}.fbx')
        ls = [l for l in z.lights if l['kind'] != 'none']; [blend.lamp(l, i, c) for i, l in enumerate(ls)]
        json.dump(dict(size=size, tris=z.tris(), density=round(d['density'], 1), mats=sorted(z.mats), objects=[o.name for o in objs], cols=z.cols, glass=[list(map(lambda v: v if isinstance(v, (str, float, int)) else [list(map(float, p)) if hasattr(p, '__len__') else p for p in v], g)) for g in z.glass], rail_glass=z.rail_glass, sky_glass=z.sky_glass,
                       fixtures=[dict(pos=[round(v, 3) for v in l['pos']], color=l['color'], intensity=round(l.get('fi') or l['power'], 1), layer=l['layer']) for l in z.lights if l['fixture']], extra=z.extra, named={k: dict(pos=v[1], yaw=v[2]) for k, v in z.objs.items()}), open(f'{CACHE}/{n}.json', 'w'), default=float)
        bpy.ops.wm.save_as_mainfile(filepath=f'{CACHE}/{n}.blend', compress=False)
        print(f'BUILT {n} tris={z.tris()} charts={len(d["sz"])} texel/m={d["density"]:.1f} size={size} mats={len(z.mats)} lights={len(ls)} {time.time() - t:.1f}s', flush=True)
if __name__ == '__main__': main()
