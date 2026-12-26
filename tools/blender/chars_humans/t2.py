import sys, bpy, numpy as np, mh, view, glob
P=mh.PACK+'/sys/'
def texmat(name, img, rough=.5, alpha=False, sss=0, tint=None):
    m=bpy.data.materials.new(name); m.use_nodes=True; nt=m.node_tree; b=nt.nodes['Principled BSDF']; t=nt.nodes.new('ShaderNodeTexImage'); t.image=bpy.data.images.load(img,check_existing=True); nt.links.new(t.outputs[0],b.inputs['Base Color']); b.inputs['Roughness'].default_value=rough
    if alpha: nt.links.new(t.outputs[1],b.inputs['Alpha'])
    if sss: b.inputs['Subsurface Weight'].default_value=sss; b.inputs['Subsurface Radius'].default_value=(.012,.005,.003); b.inputs['Subsurface Scale'].default_value=1
    return m
def proxy(name, v, mat, sub=0):
    c=mh.clo(glob.glob(P+name+'/*.mhclo')[0]); p=mh.fit(c,v); uv=[]; 
    for f,t in zip(c.f,c.ft): uv+= [c.vt[j] for i,j in zip(f,t) if i>=0]
    o=view.mesh(name,p,c.f if (c.f[:,3]<0).any() else c.f,uv=np.array(uv),mats=[mat]); 
    if sub: q=o.modifiers.new('s','SUBSURF'); q.levels=q.render_levels=sub
    return o
def head(v, skin, hair, eye='brown', brow='eyebrow001', lash='eyelashes01', at=(0,0,0), yaw=0, clothes=()):
    b=mh.base(); fi=mh.faces('body'); f=b.f[fi]; ft=b.ft[fi]; m=texmat('skin',glob.glob(P+'skins/'+skin+'/*diffuse.png')[0],.5,sss=.2); h=mh.joint(v,'head')
    o=[view.mesh('b',v,f,uv=b.vt[ft].reshape(-1,2),mats=[m])]; q=o[0].modifiers.new('s','SUBSURF'); q.levels=q.render_levels=1
    o.append(proxy('eyes/high-poly',v,texmat('eye',P+f'eyes/materials/{eye}_eye.png',.08,True))); o.append(proxy('eyebrows/'+brow,v,texmat('brow',P+f'eyebrows/{brow}/{brow}.png',.6,True))); o.append(proxy('eyelashes/'+lash,v,texmat('lash',P+f'eyelashes/{lash}/{lash}.png',.6,True))); o.append(proxy('teeth/teeth_base',v,texmat('teeth',P+'teeth/teeth_base/teeth.png',.2)))
    if hair: o.append(proxy('hair/'+hair,v,texmat('hair',glob.glob(P+'hair/'+hair+'/*diffuse.png')[0],.45,True)))
    for c in clothes: o.append(proxy('clothes/'+c,v,texmat('c',glob.glob(P+'clothes/'+c+'/*diffuse.png')[0],.8,True)))
    M=view.Matrix.Translation(at)@view.Matrix.Rotation(np.radians(yaw),4,'Z')@view.Matrix.Translation((-h[0],-h[1],-h[2]))
    for x in o: x.matrix_world=M
if __name__=='__main__':
    view.reset(); view.world((.5,.55,.65),.25)
    v=mh.morph(dict(race=dict(caucasian=1),gender=1,age=.47,muscle=.5,weight=.45,proportions=.7,height=.55))
    w=mh.morph(dict(race=dict(caucasian=1),gender=0,age=.47,muscle=.5,weight=.45,proportions=.7,height=.5))
    for i,(vv,s,h) in enumerate(((v,'young_caucasian_male','short02'),(v,'young_caucasian_male','short04'),(w,'young_caucasian_female','bob01'),(w,'young_caucasian_female','long01'))): head(vv,s,h,at=((i-1.5)*.30,0,0),yaw=-18+12*i)
    view.light('AREA',(-1.3,-1.6,.9),(0,0,0),30,.7,(1,.93,.84)); view.light('AREA',(1.5,-.6,.2),(0,0,0),7,1,(.75,.85,1)); view.light('AREA',(.8,1.3,.9),(0,0,0),20,.6,(1,.9,.8)); view.camera((0,-2.6,.07),(0,0,.045),76); view.render(mh.SHOT+'/h1.png',1200,560,24)
