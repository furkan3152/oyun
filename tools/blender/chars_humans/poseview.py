"""Fast numpy splat renderer for checking clips: python poseview.py out.png yaw clip[:n] clip ... (needs the build cache)"""
import sys, os, pickle, glob; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np, anim, clips, skel
from sdf import *
from PIL import Image, ImageDraw
CACHE = '/tmp/claude-0/s/282951432626/scratchpad/chars_humans/cache'
COL = dict(trousers=(60, 80, 130), shoes=(225, 220, 205), hoodie=(180, 40, 45), hood=(165, 35, 40), hands=(225, 165, 130), backpack=(45, 65, 105), straps=(35, 45, 70), headphones=(235, 235, 230), hair=(75, 45, 28), face=(225, 165, 130), eyes=(250, 250, 250), brows=(30, 15, 10))
class Rig:
    def __init__(s, key='danny', skip=('teeth_up', 'teeth_low', 'tongue', 'strings')):
        import chars; c = getattr(chars, key)(); s.B, s.M = c.B, c.M; s.names = [n for n in c.B if not n.startswith('Prop')]; V, N, T, X, C = [], [], [], [], []; o = 0
        for P in c.parts:
            if P.name in skip: continue
            d = pickle.load(open(f'{CACHE}/{key}_{P.name}.pkl', 'rb')); t = d['t']; V.append(d['pos']); N.append(d['nn']); T.append(t + o); o += len(d['pos']); X.append(skel.top4(P.weights(d['pos'].astype('f')), s.names)); C.append(np.tile(COL.get(P.name, (180, 180, 180)), (len(d['pos']), 1)))
        s.V, s.N, s.T, s.X, s.C = map(np.concatenate, (V, N, T, X, C)); s.Mi = np.stack([np.linalg.inv(s.M[n]) for n in s.names])
    def pose(s, ctl):
        R, H = anim.solve(ctl); H = H * 1.0; pos = clips.fkpos(R, H); G = []
        for i, n in enumerate(s.names):
            m = np.eye(4); m[:3, :3] = R[n]; m[:3, 3] = pos[n] - R[n] @ s.B[n][1]; G.append(m @ s.Mi[i])
        G = np.einsum('ij,jkl->ikl', s.X, np.stack(G)); return np.einsum('ijk,ik->ij', G[:, :3, :3], s.V) + G[:, :3, 3], unit(np.einsum('ijk,ik->ij', G[:, :3, :3], s.N))
    def draw(s, ctl, yaw, w=220, h=300, scale=140, cy=.9, pitch=8, cx=0, cyy=0):
        v, n = s.pose(ctl); v = v - [cx, cyy, 0]; Q = rx(pitch) @ rz(yaw); v = (v - [0, 0, cy]) @ Q.T; n = n @ Q.T
        t = s.T; P = np.concatenate([v, v[t].mean(1), (v[t[:, 0]] + v[t[:, 1]]) / 2, (v[t[:, 1]] + v[t[:, 2]]) / 2, (v[t[:, 2]] + v[t[:, 0]]) / 2]); M = np.concatenate([n, n[t].mean(1), n[t[:, 0]], n[t[:, 1]], n[t[:, 2]]]); C = np.concatenate([s.C, s.C[t[:, 0]], s.C[t[:, 0]], s.C[t[:, 1]], s.C[t[:, 2]]])
        L = unit([-.5, -.7, .6]); sh = np.clip(M @ L, 0, 1) * .75 + .22 + .15 * np.clip(M[:, 2], 0, 1); k = M[:, 1] < .15; P, C, sh = P[k], C[k], sh[k]
        im = np.full((h, w, 3), 118, 'u1'); gy = int(h / 2 + cy * scale); im[min(gy, h - 1):] = 96; o = np.argsort(-P[:, 1]); x = (w / 2 + P[o, 0] * scale).astype(int); y = (h / 2 - P[o, 2] * scale).astype(int); c = np.clip(C[o] * sh[o, None], 0, 255).astype('u1')
        X = np.concatenate([x, x + 1, x, x + 1]); Y = np.concatenate([y, y, y + 1, y + 1]); cc = np.tile(c, (4, 1)); oo = np.tile(np.arange(len(x)), 4); od = np.argsort(oo, kind='stable'); X, Y, cc = X[od], Y[od], cc[od]; m = (X >= 0) & (X < w) & (Y >= 0) & (Y < h); im[Y[m], X[m]] = cc[m]; return im
if __name__ == '__main__':
    out, yaws = sys.argv[1], [float(a) for a in sys.argv[2].split(',')]; r = Rig(); rows = []
    for a in sys.argv[3:]:
        a, *n = a.split(':'); n = int(n[0]) if n else 5; f, T, loop, info = clips.CLIPS[a]
        for yw in yaws:
            im = np.concatenate([r.draw(f(T * i / (n if loop else n - 1)), yw, cyy=(-.3 if a in ('trip_fall', 'get_up') else 0)) for i in range(n)], 1); I = Image.fromarray(im); ImageDraw.Draw(I).text((6, 4), a, fill=(255, 255, 0)); rows.append(np.asarray(I))
    w = max(x.shape[1] for x in rows); rows = [np.pad(x, ((0, 0), (0, w - x.shape[1]), (0, 0))) for x in rows]; Image.fromarray(np.concatenate(rows)).save(out)
