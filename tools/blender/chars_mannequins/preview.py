"""python preview.py <out name> <stage> <camera> <file:pose:x,y:yaw> ...   renders the exported FBX files on the stage, posed by the game's own solver"""
import os, sys
import numpy as np
from mq import *
import assemble

M = os.path.join(OUT, 'Mannequins')


def place(f, pose, at=(0, 0), yaw=0., z=0.):
    p = f if os.path.isabs(f) else os.path.join(M, f + '.fbx')
    obs, arm, B = assemble.load(p)
    if arm:
        assemble.strike(arm, B, pose, (at[0], at[1], z), yaw)
    return obs, arm, B


def shot(out, kind, cam, figs, spp=64, w=960, h=540, lens=50, dof=None, extra=None):
    reset()
    st = stage(kind)
    for f in figs:
        place(*f)
    if extra:
        extra(st)
    setup_cycles(spp, w, h)
    camera(cam[0], cam[1], lens, dof=dof)
    render(os.path.join(PREV, out + '.png'))


if __name__ == '__main__':
    a = sys.argv
    c = [float(x) for x in a[3].split(',')]
    fs = []
    for q in a[4:]:
        f, p, at, y = q.split(':')
        fs.append((f, p, tuple(float(x) for x in at.split(',')), float(y)))
    q = os.environ.get('MQ_SHOT', '20,480,540').split(',')
    shot(a[1], a[2], (c[:3], c[3:6]), fs, int(q[0]), int(q[1]), int(q[2]), c[6] if len(c) > 6 else 50)
