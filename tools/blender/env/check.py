"""anchors, hiding places and door approaches must not lie inside the solid things of the rooms.  python check.py [--layout FILE]   (after manifest.py with the same plan)"""
import json, os, sys
H = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, H)
from lib.arch import L, CACHE, OTHER
M = json.load(open(CACHE + '/manifest.json' if OTHER else H + '/../../../game/Assets/Art/Env/manifest.json'))['zones']
P = [(k, v['pos']) for s in ('anchors', 'hide', 'pose') for k, v in L[s].items() if 'pos' in v]
for d, v in L['doors'].items():
    for t in (-.9, .9):
        for u in (-.3, .3): p = list(v['pos']); p[0 if v['axis'] == 'x' else 2] += u * v['w']; p[2 if v['axis'] == 'x' else 0] += t; P.append((d, p))
for n, z in M.items():
    if n == 'bedroom': continue
    for c in z['cols']:
        a, b = c['min'], c['max']
        for k, p in P:
            if a[0] - .3 < p[0] < b[0] + .3 and a[2] - .3 < p[2] < b[2] + .3 and a[1] < p[1] + 1.5 and b[1] > p[1] + .1: print(n, k, p, [round(v, 2) for v in a + b])
