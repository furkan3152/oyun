"""The pose functions of anim.py on another body: use('Mom') swaps the skeleton they are solved on, so that a hand really arrives where it is sent."""
import numpy as np, anim, clips, poseview, mh, skel, person as ps
class Stop(Exception): pass
def figure(who):
    "(body, face, sole) of a person as the build script has it"
    import cast, p2_people as pp
    mods = {'Danny': cast.danny, 'Mom': pp.mom, 'Guard': pp.guard, 'Officer': pp.officer, 'Officer_b': pp.officer_b, 'Crowd_B': cast.crowd_b, 'Kid_b': cast.kid_b, 'Zoe': cast.zoe}
    def catch(n, c): e = Stop(); e.c = c; raise e
    old = ps.make; ps.make = catch
    try: mods[who]()
    except Stop as e: c = e.c
    finally: ps.make = old
    return c
_c = {}
def use(who):
    if who not in _c:
        c = figure(who); v = mh.morph(c['body'], c.get('face', {})); ps.sculpt(v, c.get('sculpt', ())); B, M, up = skel.make(v, c.get('sole', .016)); _c[who] = skel.export_bones(B)
    B = _c[who]; H = {n: B[n][1] for n in B}; N = np.linalg.norm; L1, L2, G1, G2 = N(H['LeftLowerArm'] - H['LeftUpperArm']), N(H['LeftHand'] - H['LeftLowerArm']), N(H['LeftLowerLeg'] - H['LeftUpperLeg']), N(H['LeftFoot'] - H['LeftLowerLeg'])
    d = dict(B=B, NAMES=[n for n in B if not n.startswith('Prop')], HEAD=H, L1=L1, L2=L2, G1=G1, G2=G2, ANK=H['LeftFoot'][2], SH=H['LeftUpperArm'] - H['UpperChest'], KA=(L1 + L2) / .45, KL=(G1 + G2) / .76)
    for m in (anim, clips, poseview):
        for k, x in d.items():
            if m is anim or hasattr(m, k): setattr(m, k, x)
    return B
if __name__ == '__main__':
    import sys
    for w in sys.argv[1:]: use(w); H = anim.HEAD; print(w, {k: np.round(H[k], 3).tolist() for k in ('Hips', 'UpperChest', 'Head', 'LeftUpperArm', 'LeftFoot', 'LeftUpperLeg', 'LeftMiddleProximal')}, 'arm', round(anim.L1, 3), round(anim.L2, 3), 'leg', round(anim.G1, 3), round(anim.G2, 3), 'handlen', np.round(np.linalg.norm(H['LeftMiddleProximal'] - H['LeftHand']), 3))
