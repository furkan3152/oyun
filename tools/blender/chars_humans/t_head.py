import sys, bpy, numpy as np, mh, view
# quick look at a head: python t_head.py out.png
def show(v, out, yaws=(-28, 0, 90), extra=None, sub=1):
    s=view.reset(); view.world((.5,.55,.65),.25); b=mh.base(); f=b.f[mh.faces('body')]; m=view.flat('skin',(.80,.60,.50),.5,sss=.25); e=view.flat('eye',(.92,.90,.88),.15); h=mh.joint(v,'head')
    for i,y in enumerate(yaws):
        x=(i-(len(yaws)-1)/2)*.30; objs=[view.mesh('b',v,f,mats=[m])]
        for sd in 'lr':
            c=mh.joint(v,f'{sd}-eye'); bpy.ops.mesh.primitive_uv_sphere_add(segments=32,ring_count=16,radius=R(v),location=c); o=bpy.context.object; o.data.materials.append(e); bpy.ops.object.shade_smooth(); objs.append(o)
        M=view.Matrix.Translation((x,0,0))@view.Matrix.Rotation(np.radians(y),4,'Z')@view.Matrix.Translation((-h[0],-h[1],-h[2]))
        for o in objs: o.matrix_world=M@o.matrix_world
        if sub: q=objs[0].modifiers.new('s','SUBSURF'); q.levels=q.render_levels=1
    view.light('AREA',(-1.3,-1.6,.9),(0,0,0),28,.7,(1,.93,.84)); view.light('AREA',(1.5,-.6,.2),(0,0,0),7,1,(.75,.85,1)); view.light('AREA',(.8,1.3,.9),(0,0,0),20,.6,(1,.9,.8)); view.camera((0,-2.6,.07),(0,0,.045),82); view.render(out,1100,560,24)
def R(v): e=mh.group('helper-l-eye'); c=mh.joint(v,'l-eye'); return np.linalg.norm(v[e]-c,axis=1).mean()
