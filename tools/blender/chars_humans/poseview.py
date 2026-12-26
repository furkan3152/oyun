"""Contact sheet of clips without a renderer (numpy point splats): python poseview.py out.png yaw[,yaw] clip[:frames] ...   needs a character built once (its *_view.npz)"""
import sys, numpy as np, anim, mh
from anim import rx, rz, unit, HEAD, NAMES, B
from PIL import Image, ImageDraw
class Rig:
    def __init__(s, who='Danny'):
        d = np.load(mh.CACHE + f'/{who}_view.npz'); s.V, s.N, s.T, s.C = d['v'], d['n'], d['t'], d['c'] * 255; s.X = d['W'][:, [list(d['names']).index(n) for n in NAMES]]
    def pose(s, R, H):
        pos = {}; G = np.zeros((len(NAMES), 3, 4))
        for i, n in enumerate(NAMES): p = B[n][0]; pos[n] = np.zeros(3) if p is None else H if n == 'Hips' else pos[p] + R[NAMES.index(p)] @ (HEAD[n] - HEAD[p]); G[i, :, :3] = R[i]; G[i, :, 3] = pos[n] - R[i] @ HEAD[n]
        G = np.einsum('ij,jkl->ikl', s.X, G); s.pos = pos; return np.einsum('ijk,ik->ij', G[:, :, :3], s.V) + G[:, :, 3], unit(np.einsum('ijk,ik->ij', G[:, :, :3], s.N))
    def draw(s, R, H, yaw, w=230, h=300, scale=142, cy=.9, pitch=8, cyy=0):
        v, n = s.pose(R, H); v = v - [0, cyy, 0]; Q = rx(pitch) @ rz(yaw); v = (v - [0, 0, cy]) @ Q.T; n = n @ Q.T; t = s.T; P = np.concatenate([v[t].mean(1), v[t[:, 0]], (v[t[:, 0]] + v[t[:, 1]]) / 2, (v[t[:, 1]] + v[t[:, 2]]) / 2, (v[t[:, 2]] + v[t[:, 0]]) / 2]); M = np.concatenate([n[t].mean(1)] + [n[t[:, 0]]] * 2 + [n[t[:, 1]], n[t[:, 2]]]); C = np.concatenate([s.C] * 5); sh = np.clip(M @ unit(np.array([-.5, -.7, .6])), 0, 1) * .95 + .30; k = M[:, 1] < .2; P, C, sh = P[k], C[k], sh[k]
        im = np.full((h, w, 3), 118, 'u1'); im[min(int(h / 2 + cy * scale), h - 1):] = 96; o = np.argsort(-P[:, 1]); x = (w / 2 + P[o, 0] * scale).astype(int); y = (h / 2 - P[o, 2] * scale).astype(int); c = np.clip(C[o] * sh[o, None] * 1.25, 0, 255).astype('u1'); X, Y = np.concatenate([x, x + 1, x, x + 1]), np.concatenate([y, y, y + 1, y + 1]); cc = np.tile(c, (4, 1)); od = np.argsort(np.tile(np.arange(len(x)), 4), kind='stable'); X, Y, cc = X[od], Y[od], cc[od]; m = (X >= 0) & (X < w) & (Y >= 0) & (Y < h); im[Y[m], X[m]] = cc[m]; return im
if __name__ == '__main__':
    import anims; r = Rig(); A = anims.all_clips(set(a.split(':')[0] for a in sys.argv[3:])); rows = []
    for a in sys.argv[3:]:
        a, *n = a.split(':'); n = int(n[0]) if n else 6; R, H, loop, info = A[a]
        for yw in [float(x) for x in sys.argv[2].split(',')]:
            im = np.concatenate([r.draw(R[j], H[j], yw, cyy=(-.3 if a in ('trip_fall', 'get_up', 'die_collapse') else 0)) for j in [int(i * (len(H) - 1) / (n if loop else n - 1)) for i in range(n)]], 1); I = Image.fromarray(im); ImageDraw.Draw(I).text((6, 4), a, fill=(255, 255, 0)); rows.append(np.asarray(I))
    w = max(x.shape[1] for x in rows); Image.fromarray(np.concatenate([np.pad(x, ((0, 0), (0, w - x.shape[1]), (0, 0))) for x in rows])).save(sys.argv[1])
