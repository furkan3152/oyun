#!/opt/bl/bin/python
"""Which visible surfaces are inside out? check_faces.py cache_dir [-v] [type...] : casts rays at every prop from 14 directions and lists back faces that are hit first (Unity would cull them)."""
import sys, os, math, glob
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
import bpy
from collections import Counter
from mathutils import Vector
from mathutils.bvhtree import BVHTree
from mats import MATS
cache = sys.argv[1]; T = [x for x in sys.argv[2:] if x != '-v'] or sorted(os.path.basename(f)[:-6] for f in glob.glob(cache + '/*.blend'))
for t in T:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    with bpy.data.libraries.load(f'{cache}/{t}.blend') as (a, b): b.objects = a.objects
    vs, fs, tag = [], [], []
    for o in b.objects:
        if o.type != 'MESH': continue
        n = len(vs); vs += [o.location + v.co for v in o.data.vertices]
        for f in o.data.polygons:
            m = o.data.materials[f.material_index].name.split('.')[0]
            if MATS.get(m, {}).get('alpha', 1) < 1: continue
            fs.append([n + i for i in f.vertices]); tag.append((o.name, m, MATS.get(m, {}).get('doubleSided')))
    if not fs: continue
    bv = BVHTree.FromPolygons(vs, fs); lo = Vector([min(v[i] for v in vs) for i in range(3)]); hi = Vector([max(v[i] for v in vs) for i in range(3)]); c = (lo + hi) / 2; R = (hi - lo).length / 2; bad = Counter(); hit = 0; N = 26
    for el in (12, 38, -5):
        for k in range(6 if el != -5 else 3):
            a = math.radians(k * (60 if el != -5 else 120) + el); d = -Vector((math.cos(a) * math.cos(math.radians(el)), math.sin(a) * math.cos(math.radians(el)), math.sin(math.radians(el)))); s = d.cross(Vector((0, 0, 1))).normalized(); u = s.cross(d)
            for i in range(N):
                for j in range(N):
                    h = bv.ray_cast(c - d * R * 3 + s * R * (2 * (i + .5) / N - 1) + u * R * (2 * (j + .5) / N - 1), d)
                    if h[0] is None: continue
                    hit += 1
                    if h[1].dot(d) > .05 and not tag[h[2]][2]: bad[tag[h[2]][:2]] += 1; '-v' in sys.argv and print([round(q, 2) for q in h[0]])
    n = sum(bad.values())
    if hit and n / hit > .004: print(f'{t:24s} {100 * n / hit:5.1f}%  {bad.most_common(4)}', flush=True)
