"""python build.py <name> [...]  -> FBX + textures + manifest entry in game/Assets/Art/Chars/Humans"""
import sys, os, json, time; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, numpy as np, pipeline as pl, chars, skel
OUT = '/home/user/oyun/game/Assets/Art/Chars/Humans'
SHAPES = dict(blink=dict(blink=1), mouth_open=dict(open=1), mouth_wide=dict(wide=1), mouth_o=dict(o=1, open=.45), smile=dict(smile=1), sad=dict(sad=1), fear=dict(fear=1), brow_up=dict(brow_up=1), brow_down=dict(brow_down=1), look_l=dict(look=-1), look_r=dict(look=1))
CAST = dict(danny=('Danny', dict(head=1024, body=2048), True), zoe=('Zoe', dict(head=1024, body=2048), True), nell=('Nell', dict(head=1024, body=1024), True), ricky=('Ricky', dict(head=1024, body=1024), True),
            detective=('Detective', dict(body=1024), False), doctor=('Doctor', dict(body=1024), False))
CAST.update({f'crowd_{n}': (f'Crowd_{n.capitalize()}', dict(body=1024), False) for n in ('a', 'b', 'c', 'd', 'e', 'f', 'kid_a', 'kid_b')})
CACHE = '/tmp/claude-0/s/282951432626/scratchpad/chars_humans/cache'
def parts(key, c, only):
    "build every part; with --only a,b the untouched ones come from the cache (iteration speed only)"
    import pickle; os.makedirs(CACHE, exist_ok=True); r = []
    for P in c.parts:
        f = f'{CACHE}/{key}_{P.name}.pkl'
        if only is not None and P.name not in only and os.path.exists(f):
            b = pl.Built(); b.__dict__.update(pickle.load(open(f, 'rb'))); b.P = P; b.W = P.weights(b.pos.astype('f')); b.new = False
        else: b = pl.build_part(P, c.W); pickle.dump({k: getattr(b, k) for k in ('v', 'n', 'pos', 'nn', 't', 'uv')}, open(f, 'wb')); b.new = True
        r.append(b)
    return r
def build(key, res_scale=1.0, only=None):
    name, atl, shp = CAST[key]; t0 = time.time(); print('==', name, flush=True); pl.bpy.ops.wm.read_factory_settings(use_empty=True)
    c = getattr(chars, key)(); bs = parts(key, c, only)
    d = f'{OUT}/{name}'; os.makedirs(d, exist_ok=True)
    V = np.concatenate([b.pos for b in bs]); off = np.cumsum([0] + [len(b.pos) for b in bs]); T = np.concatenate([b.t + off[i] for i, b in enumerate(bs)]); tex = {}
    for a, res in atl.items():
        L = [b for b in bs if b.P.atlas == a]; res = int(res * res_scale); pl.pack(L, res); tex[a] = pl.bake(L, res, V, T, f'{name}_{a.capitalize()}', d)
    arm = pl.armature(c.B); objs = pl.assemble(name, bs, c.B, c.M, arm, SHAPES if shp else None); post(c, name, objs)
    pl.export_fbx(f'{d}/{name}.fbx', [arm] + objs)
    man = dict(fbx=f'{name}/{name}.fbx', scale=c.sc, tris={o.name: len(o.data.polygons) for o in objs}, meshes={o.name: [m.name for m in o.data.materials] for o in objs}, materials={b.P.mat: dict(tex[b.P.atlas], **getattr(c, 'matinfo', {}).get(b.P.mat, {})) for b in bs}, blendshapes=list(SHAPES) if shp else [])
    json.dump(man, open(f'{d}/{name}.json', 'w'), indent=1); print('done', name, sum(man['tris'].values()), f'tris {time.time() - t0:.0f}s', flush=True)
def post(c, name, objs): pass
if __name__ == '__main__':
    rs = 1.0; keys = [a for a in sys.argv[1:] if not a.startswith('-')]
    if '--draft' in sys.argv: rs = .5
    only = next((a[7:].split(',') for a in sys.argv if a.startswith('--only=')), None)
    for k in (list(CAST) if keys == ['all'] else keys): build(k, rs, only)
