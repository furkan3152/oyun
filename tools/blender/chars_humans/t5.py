import sys, bpy, numpy as np, mh, view, forge as fg, glob, time
P=mh.PACK
view.reset(); v=mh.morph(dict(race=dict(caucasian=1),gender=1,age=.46,muscle=.42,weight=.38,proportions=.7,height=.52)); b=mh.base(); fi=mh.faces('body'); bf=b.f[fi]; bt=fg.tris(bf)[0]
def get(it): c=mh.clo(glob.glob(P+'/'+it+'/*.mhclo')[0]); return c, mh.fit(c,v)
from scipy.sparse import coo_matrix
from scipy.sparse.csgraph import connected_components
c,p=get('sys/clothes/male_casualsuit02'); e,_,_=fg.edges(c.f); k,l=connected_components(coo_matrix((np.ones(len(e)),(e[:,0],e[:,1])),(len(p),)*2),directed=False); up=p[l==0][:,2].mean()>p[l==1][:,2].mean(); sw=0 if up else 1
def part(i): f=c.f[l[c.f[:,0]]==i]; ft=c.ft[l[c.f[:,0]]==i]; f2,u,q=fg.compact(f,p); return f2,q,np.where(ft[...,None]>=0,c.vt[np.maximum(ft,0)],0)
out=[]
for i,(ease,infl) in ((sw,(.10,.010)),(1-sw,(.07,.004))):
    f,q,uv=part(i); print(len(q), [ (len(x), q[x].mean(0).round(2).tolist()) for x in fg.boundary(f)])
    s=fg.subdivide(f,len(q),uv,2); n=fg.normals(q,f); q2=s.S@(q+n*infl); B=fg.boundary(s.f); pin=np.zeros(len(q2))
    for L in B:
        d=np.linalg.norm(q2[:,None]-q2[L][None,::4],axis=2).min(1) if len(q2)<40000 else 1; top=q2[L][:,2].mean(); pin=np.maximum(pin, 1-fg.smooth(.0,.05,d))
    r=fg.cloth(q2,s.f,[(v[:],bt)],pin,ease=ease,frames=28); out.append((r,s.f)); np.savez(mh.CACHE+f'/t5_{i}.npz',v=r,f=s.f)
m=view.flat('c',(.55,.18,.16),.85); m2=view.flat('d',(.25,.3,.4),.8)
for (r,f),mm in zip(out,(m,m2)): view.mesh('c',r,f,mats=[mm])
c2,h=get('suits02/clothes/donitz_monk_robe_hood_off'); print('hood',len(h),h.min(0),h.max(0)); view.mesh('h',h,c2.f,mats=[m])
o=view.mesh('b',v,bf,mats=[view.flat('s',(.8,.6,.5))]); view.world((.6,.62,.7),.3); view.light('AREA',(-2,-2.4,2),(0,0,.3),160,1.2,(1,.93,.84)); view.light('AREA',(2,1,.8),(0,0,.2),50,1.5,(.75,.85,1))
view.camera((-.5,-3.2,.35),(0,0,-.05),50); view.render(mh.SHOT+'/s1.png',800,800,12); view.camera((1.4,2.2,1.0),(0,0,.3),50); view.render(mh.SHOT+'/s2.png',800,700,12)
