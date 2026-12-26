import mh, skel, numpy as np
v=mh.morph(dict(race=dict(caucasian=1),gender=1,age=.47,muscle=.5,weight=.45,proportions=.7,height=.55)); B,M,up=skel.make(v); W=skel.base_weights(B); W=skel.final_weights(B,W)
p=skel.apply(B,M,W,v); b=mh.group('body'); print('T size',p[b].min(0),p[b].max(0))
for n in ('Hips','Spine','Chest','UpperChest','Neck','Head','LeftShoulder','LeftUpperArm','LeftLowerArm','LeftHand','LeftMiddleProximal','LeftUpperLeg','LeftLowerLeg','LeftFoot','LeftToes','PropL','PropBack','PropHead'): print(n,np.round(B[n][1],3),np.round(np.degrees(np.arccos(np.clip((np.trace(M[n][:3,:3])-1)/2,-1,1))),1))
import view,bpy
view.reset(); view.world((.6,.62,.7),.5); f=mh.base().f[mh.faces('body')]; view.mesh('b',p,f,mats=[view.flat('s',(.8,.6,.5))]); view.light('AREA',(-3,-4,4),(0,0,1),300,2); view.light('AREA',(3,-3,.5),(0,0,1),60,2)
view.camera((.9,-3.2,2.1),(.25,0,1.05),40); view.render(mh.SHOT+'/tp.png',1100,700,12)
