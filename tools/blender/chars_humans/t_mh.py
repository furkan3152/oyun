import mh, numpy as np, time
t=time.time(); v=mh.morph(dict(race=dict(caucasian=1),gender=1,age=.47,muscle=.5,weight=.45,proportions=.7,height=.55)); print(time.time()-t)
b=mh.group('body'); z0=v[b][:,2].min(); print('height', v[b][:,2].max()-z0, v[b].min(0), v[b].max(0))
for j in ('ground','pelvis','spine-1','spine-2','spine-3','spine-4','neck','head','head-2','jaw','l-eye','l-clavicle','l-scapula','l-shoulder','l-elbow','l-hand','l-hand-2','l-hand-3','l-finger-1-1','l-finger-1-2','l-finger-1-3','l-finger-1-4','l-finger-3-1','l-finger-3-4','l-upper-leg','l-knee','l-ankle','l-foot-1','l-foot-2'): print(j, np.round(mh.joint(v,j),4))
