"""a small ray renderer for looking at props without the game: it leaves out faces from behind as the game does. Used by lighter_check.py; needs embreex"""
import json, os, math, numpy as np
from PIL import Image, ImageDraw
from embreex import rtcore_scene as rtcs
from embreex.mesh_construction import TriangleMesh
ART = os.path.abspath(os.path.dirname(os.path.abspath(__file__)) + '/../../../game/Assets/Art/Props'); MJ = json.load(open(ART + '/materials.json'))['materials']; TEX = {}
def unit(v): return v/np.maximum(np.linalg.norm(v,axis=-1,keepdims=True),1e-12)
def lin(c): return np.where(c<=.04045,c/12.92,((c+.055)/1.055)**2.4)
def srgb(c): c=np.clip(c,0,1); return np.where(c<=.0031308,c*12.92,1.055*c**(1/2.4)-.055)
def hexl(h): return lin(np.array([int(h[i:i+2],16)/255 for i in (0,2,4)]))
def tex(n,srgb_=True):
    if n not in TEX:
        for d in (ART+'/Textures/',ART+'/',ART+'/../Env/Textures/'):
            if os.path.exists(d+n): break
        else: raise Exception('no texture '+n)
        i=Image.open(d+n); i=i.convert('RGBA'); s=max(i.size)
        if s>1024 and 'palette' not in n: i=i.resize((max(1,i.width*1024//s),max(1,i.height*1024//s)),Image.BOX)
        a=np.asarray(i).astype('f4')/255; a=a.copy(); a[...,:3]=lin(a[...,:3]); TEX[n]=a
    return TEX[n]
def samp(n,uv,near=False):
    a=tex(n); h,w=a.shape[:2]; x=(uv[:,0]%1)*w-.5; y=(1-(uv[:,1]%1))*h-.5
    if near: return a[(np.floor(y+.5).astype(int))%h,(np.floor(x+.5).astype(int))%w]
    x0=np.floor(x).astype(int); y0=np.floor(y).astype(int); fx=(x-x0)[:,None]; fy=(y-y0)[:,None]
    g=lambda i,j:a[j%h,i%w]
    return (g(x0,y0)*(1-fx)+g(x0+1,y0)*fx)*(1-fy)+(g(x0,y0+1)*(1-fx)+g(x0+1,y0+1)*fx)*fy
class Geo:
    def __init__(s,name=None,**k):
        if name:
            from lighter import load, Tri
            p,mats=load(name if '/' in name else f'{ART}/Models/{name}.fbx'); A=Tri.join([x for x,_ in p.values()]); k=dict(P=A.P,N=A.N,U=A.U,C=A.C,M=A.M,mats=mats,names=list(p),part=np.concatenate([np.full(len(x),i) for i,(x,_) in enumerate(p.values())]))
        for a,b in k.items(): setattr(s,a,b)
        s.mats=[str(m) for m in s.mats]; s.names=[str(n) for n in getattr(s,'names',[])]
        n=np.cross(s.P[:,1]-s.P[:,0],s.P[:,2]-s.P[:,0]); l=np.linalg.norm(n,axis=1); s.F=n/np.maximum(l,1e-12)[:,None]; s.area=l/2
        s.lo,s.hi=s.P.min((0,1)),s.P.max((0,1)); D=[MJ.get(m,{}) for m in s.mats]; s.two=np.array([bool(d.get('doubleSided')) for d in D])[s.M]; s.clear=np.array([d.get('surface')=='transparent' for d in D])[s.M]; s.cut=np.array([d.get('surface')=='cutout' for d in D])[s.M]; s.sc=None
    def scene(s):
        if s.sc is None: s.sc=rtcs.EmbreeScene(); TriangleMesh(s.sc,s.P.astype('f4'))
        return s.sc
    def cast(s,o,d,skip_clear=False,cull=True,tmax=1e6):
        """first face that is seen: index or -1, distance, u, v"""
        n=len(o); I=np.full(n,-1); T=np.zeros(n); UU=np.zeros(n); VV=np.zeros(n); act=np.arange(n); off=np.zeros(n); sc=s.scene()
        for k in range(40):
            if not len(act): break
            r=sc.run((o[act]+d[act]*off[act,None]).astype('f4'),d[act].astype('f4'),query='INTERSECT',output=1); p=r['primID']; hit=p>=0; act,p=act[hit],p[hit]; t=r['tfar'][hit]+off[act]
            near=t<tmax; act,p,t=act[near],p[near],t[near]
            ok=np.ones(len(p),bool)
            if cull: ok=((s.F[p]*d[act]).sum(1)<0)|s.two[p]
            if skip_clear: ok&=~s.clear[p]
            a=act[ok]; pi=p[ok]; I[a]=pi; T[a]=t[ok]
            act=act[~ok]; off[act]=t[~ok]+1e-4
        # own barycentric coordinates
        g=I>=0; q=s.P[I[g]].astype(float); x=o[g]+d[g]*T[g,None]; e1,e2=q[:,1]-q[:,0],q[:,2]-q[:,0]; w=x-q[:,0]; a=(e1*e1).sum(1);b=(e1*e2).sum(1);c=(e2*e2).sum(1);dd=(w*e1).sum(1);e=(w*e2).sum(1);de=np.maximum(a*c-b*b,1e-20); UU[g]=(c*dd-b*e)/de; VV[g]=(a*e-b*dd)/de
        return I,T,UU,VV
    def shade(s,I,u,v,d,x,light):
        W=np.stack([1-u-v,u,v],1); q=lambda A:np.einsum('ij,ijk->ik',W,A[I]); N=unit(q(s.N)); back=(s.F[I]*d).sum(1)>0; N[back]*=-1; uv=q(s.U); C=q(s.C); alb=np.zeros((len(I),3)); al=np.ones(len(I)); em=np.zeros((len(I),3)); sm=np.zeros(len(I)); me=np.zeros(len(I))
        for k,m in enumerate(s.mats):
            j=np.flatnonzero(s.M[I]==k)
            if not len(j): continue
            D=MJ.get(m)
            if D is None: alb[j]=[1,0,1]; continue
            t=samp(D['baseMap'],uv[j]*D['tiling'],'palette' in D['baseMap']) if D['baseMap'] else np.ones((len(j),4)); alb[j]=t[:,:3]*hexl(D['baseColor']); al[j]=D['alpha']*(t[:,3] if D['surface']!='opaque' else 1); sm[j]=D['smoothness']; me[j]=D['metallic']
            if D['emission']:
                E=D['emission']
                try: c=hexl(E['color'] if isinstance(E,dict) else E); k2=float(E.get('intensity',1)) if isinstance(E,dict) else 1; em[j]=c*min(k2,1.5)*(samp(E['map'],uv[j]*D['tiling'])[:,:3] if isinstance(E,dict) and E.get('map') else 1)
                except Exception as ex: em[j]=.5
        L,amb,dif=light(s,x,N); ao=C
        spec=np.maximum((N*unit(L[1]-d)).sum(1),0)**(4+sm*120)*sm*.6
        c=alb*(1-.6*me[:,None])*ao*(amb+dif)+spec[:,None]*L[0]*ao+em
        return c,al
def light_room(s,x,N,bright=1.):
    """one warm lamp above to the left with a shadow, a torch beside the eye, little from everywhere"""
    p=s.lamp; l=p-x; r=np.linalg.norm(l,axis=1,keepdims=True); l=l/r; f=s.shadow if getattr(s,'shadow',None) is not None else s; b=f.cast(x+N*.012,l,skip_clear=True,cull=False)[0]>=0; k=np.maximum((N*l).sum(1),0)*(~b); warm=np.array([1.,.86,.68])*1.7*bright
    t=s.eye-x; t=unit(t); k2=np.maximum((N*t).sum(1),0); D=k[:,None]*warm+k2[:,None]*np.array([.8,.88,1.])*.45*bright; A=(np.array([.10,.12,.17])+np.array([.06,.06,.07])*N[:,2:3])*1.6*bright
    return (k[:,None]*warm, l),A,D
def view(s,dist,yaw=25,eye=1.6,lines=576,ss=2,light=light_room,pad=1.08,like=None,shadow=None,floor=True):
    """picture of it from dist metres in front of its nearest side, cut out; the camera of the game: 47 degrees high"""
    b=like or s; c=(b.lo+b.hi)/2; a=math.radians(yaw); h=np.array([math.sin(a),-math.cos(a),0]); R=np.abs(h[0])*(b.hi-b.lo)[0]/2+np.abs(h[1])*(b.hi-b.lo)[1]/2; e=c+h*(R+dist); 
    e[2]=eye if b.lo[2]>-.05 and b.hi[2]>.15 and floor else c[2]+dist*.35
    s.eye=e; s.shadow=shadow; s.lamp=c+np.array([-1.2,-1.6,0])*max(1,np.linalg.norm(b.hi-b.lo)*.6)+np.array([0,0,max(1.8,(b.hi-b.lo)[2]*.9)])
    f=unit(c-e); r=unit(np.cross(f,[0,0,1])); u=np.cross(r,f); q=np.array([[x,y,z] for x in (b.lo[0],b.hi[0]) for y in (b.lo[1],b.hi[1]) for z in (b.lo[2],b.hi[2])])-e; k=lines/2/math.tan(math.radians(23.5)); sx=q@r/np.maximum(q@f,.2)*k; sy=q@u/np.maximum(q@f,.2)*k
    x0,x1=max(sx.min()*pad-3,-lines*1.1),min(sx.max()*pad+3,lines*1.1); y0,y1=max(sy.min()*pad-3,-lines/2),min(sy.max()*pad+3,lines/2); w,hh=int(x1-x0),int(y1-y0); g=(np.arange(w*ss)+.5)/ss+x0; v=y1-(np.arange(hh*ss)+.5)/ss; X,Y=np.meshgrid(g,v); D=unit(f+X.reshape(-1,1)/k*r+Y.reshape(-1,1)/k*u); O=np.broadcast_to(e,D.shape).copy()
    col=np.zeros((len(D),3)); thr=np.ones(len(D)); act=np.arange(len(D)); o=O.copy(); done=np.zeros(len(D),bool); seen=np.zeros(len(D),bool)
    for n in range(5):
        if not len(act): break
        I,T,U,V=s.cast(o[act],D[act]); g=I>=0; miss=act[~g]; col[miss]+=thr[miss,None]*back(s,O[miss],D[miss],light,b); a=act[g]; x=o[a]+D[a]*T[g,None]; cc,al=s.shade(I[g],U[g],V[g],D[a],x,light); cu=s.cut[I[g]]; al=np.where(cu,(al>.5)*1.,al); cl=s.clear[I[g]]|cu; al=np.where(cl,al,1.); col[a]+=(thr[a]*al)[:,None]*cc; thr[a]*=1-al; seen[a]|=al>.5; m=thr[a]>.02; act=a[m]; o[act]=x[m]+D[act]*1e-4
    if len(act): col[act]+=thr[act,None]*back(s,O[act],D[act],light,b)
    im=1-np.exp(-col.reshape(hh,ss,w,ss,3).mean((1,3))*1.5); return srgb(im),seen.reshape(hh,ss,w,ss).mean((1,3))
def back(s,o,d,light,b):
    c=np.full((len(o),3),.035); c[:]=[.035,.045,.06]; t=(b.lo[2]-.002-o[:,2])/np.where(np.abs(d[:,2])<1e-6,-1e-6,d[:,2]); g=(t>0)&(t<60)
    if g.any():
        x=o[g]+d[g]*t[g,None]; N=np.tile([0.,0,1],(len(x),1)); L,A,D=light(s,x,N); c[g]=np.array([.2,.19,.18])*(A+D)
    return c
def pic(a): return Image.fromarray((np.clip(a,0,1)*255).astype('u1'))
def blur(a,r):
    from scipy.ndimage import gaussian_filter as G
    return G(a,(r,r)+(0,)*(a.ndim-2))
def differ(a,b): 
    d=np.abs(blur(a,1)-blur(b,1)).max(-1); return float((d>.12).mean()),float(blur(d,4).max())
