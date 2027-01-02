"""read raw vertices + object transforms of an fbx: python -m lib.fbxraw file"""
import sys, numpy as np
def read(p):
    import addon_utils; m = [x for x in addon_utils.modules() if x.__name__.endswith('io_scene_fbx')][0]; import os, importlib; sys.path.insert(0, os.path.dirname(os.path.dirname(m.__file__))); P = importlib.import_module('io_scene_fbx.parse_fbx')
    r, v = P.parse(p); O = {}; M = {}; C = []
    for e in r.elems:
        if e.id == b'Objects':
            for g in e.elems:
                if g.id == b'Geometry': O[g.props[0]] = np.array([x for x in g.elems if x.id == b'Vertices'][0].props[0]).reshape(-1, 3)
                if g.id == b'Model':
                    pr = {q.props[0].decode(): q.props[4:] for x in g.elems if x.id == b'Properties70' for q in x.elems}; M[g.props[0]] = (g.props[1].split(b'\0')[0].decode(), pr.get('Lcl Translation'), pr.get('Lcl Rotation'), pr.get('Lcl Scaling'))
        if e.id == b'Connections': C = [(c.props[1], c.props[2]) for c in e.elems]
        if e.id == b'GlobalSettings': gs = {q.props[0].decode(): q.props[4:] for x in e.elems if x.id == b'Properties70' for q in x.elems}
    par = {a: b for a, b in C}; return gs, [(M[k], O[g]) for g in O for k in [par.get(g)] if k in M], M
if __name__ == '__main__':
    import bpy
    gs, L, M = read(sys.argv[1]); print({k: gs[k] for k in ('UpAxis', 'FrontAxis', 'CoordAxis', 'UnitScaleFactor')})
    for m, v in L[:20]: print(m, v.min(0).round(2), v.max(0).round(2), v.mean(0).round(2))
    for m in list(M.values())[:40]: print(m)
