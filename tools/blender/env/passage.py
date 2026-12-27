"""rays through every door of the plan from both sides: names what stands in the opening.  python passage.py [--layout FILE]   (after build.py)"""
import sys; import os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, os, numpy as np
from mathutils import Vector
from mathutils.bvhtree import BVHTree
from lib import blend
from lib.arch import L, CACHE
C=CACHE+'/zones'
byst={}
for n in os.listdir(C):
    if n.endswith('.blend') and not n.startswith('exterior'):
        r=L['rooms'].get(n[:-6]); 
        if r: byst.setdefault(r['storey'],[]).append(n[:-6])
bad=0
for st,rooms in byst.items():
    trees={}
    for n in rooms:
        blend.reset()
        with bpy.data.libraries.load(f'{C}/{n}.blend') as (s,d): d.objects=list(s.objects)
        V,F,M=[],[],[]
        for o in d.objects:
            if o.type!='MESH': continue
            k=len(V); V+=[tuple(o.matrix_world@v.co) for v in o.data.vertices]
            for p in o.data.polygons: F.append([k+i for i in p.vertices]); M.append((o.name,o.data.materials[p.material_index].name))
        trees[n]=(BVHTree.FromPolygons(V,F),M)
    for k,v in L['doors'].items():
        if v['storey']!=st: continue
        ax=v['axis']; x,y,z=v['pos']; hits={}
        for u in np.linspace(-v['w']/2+.07,v['w']/2-.07,7):
            for h in np.linspace(.12,v['h']-.1,7):
                for sg in (1,-1):
                    o=(x+u,y+h,z-sg*.7) if ax=='x' else (x-sg*.7,y+h,z+u); d=(0,0,sg) if ax=='x' else (sg,0,0)
                    for n,(t,M) in trees.items():
                        q=t.ray_cast(Vector((o[0],-o[2],o[1])),Vector((d[0],-d[2],d[1])),1.4)
                        if q[0] is not None: a=(n,M[q[2]][1],round(q[0].x,2),round(q[0].z,1),round(-q[0].y,2)); hits.setdefault((n,M[q[2]][1]),[]).append(a[2:])
        for a,b in hits.items(): print(k,v['kind'],v['pos'],a,len(b),b[0],b[-1]); bad+=1
print('bad',bad)
