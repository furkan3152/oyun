import t2, view, mh, numpy as np, glob, bpy, sys
P=mh.PACK
def show(v,items,x,tex=True):
    b=mh.base(); fi=mh.faces('body'); 
    for i,it in enumerate(items):
        c=mh.clo(glob.glob(P+'/'+it+'/*.mhclo')[0]); p=mh.fit(c,v); uv=[c.vt[j] for f,t in zip(c.f,c.ft) for a,j in zip(f,t) if a>=0]; d=glob.glob(P+'/'+it+'/*iffuse*.png') or [f for f in glob.glob(P+'/'+it+'/*.png')+glob.glob(P+'/'+it+'/*.jpg') if not any(q in f.lower() for q in ('normal','_ao','spec','bump'))]
        if i==0: dele=c.dele
        m=t2.texmat('c',d[0],.8,True) if d and tex else view.flat('g',(.62,.6,.58))
        o=view.mesh('c%d'%i,p,c.f,uv=np.array(uv),mats=[m]); o.location.x=x; print(it, [a.split('/')[-1] for a in d], len(c.f))
    D=np.zeros(len(v),bool)
    for it in items: D[list(k for k in mh.clo(glob.glob(P+'/'+it+'/*.mhclo')[0]).dele if k<len(v))]=True
    f=b.f[fi]; f=f[~D[f].any(1)]; o=view.mesh('b',v,f,mats=[view.flat('s',(.8,.6,.5))]); o.location.x=x
if __name__=='__main__':
    view.reset(); view.world((.6,.62,.7),.5)
    v=mh.morph(dict(race=dict(caucasian=1),gender=1,age=.47,muscle=.5,weight=.45,proportions=.7,height=.55)); w=mh.morph(dict(race=dict(caucasian=1),gender=0,age=.47,muscle=.5,weight=.45,proportions=.7,height=.5))
    S='sys/clothes/'; D='dress01/clothes/'
    A=[(v,[S+'male_casualsuit02','suits02/clothes/donitz_monk_robe_hood_down',S+'shoes06']),(v,[S+'male_casualsuit05',S+'shoes01']),(v,[S+'male_casualsuit06',S+'shoes02']),(v,[S+'male_elegantsuit01']),(v,['shirts01/clothes/namuhekam_male_polo_shirt',S+'male_worksuit01'][:1]+['pants01/clothes/toigo_wool_pants','shoes01/clothes/toigo_ankle_boots_male']),(v,[S+'male_casualsuit03'])]
    B=[(w,[D+'aethelraed_flapper_dress']),(w,[D+'toigo_camisole_dress_with_full_skirt','shirts01/clothes/toigo_basic_tucked_t-shirt','shoes01/clothes/toigo_mj_cloth_shoes']),(w,[D+'mindfront_kimono']),(w,['suits01/clothes/toigo_female_suit']),(w,[S+'female_casualsuit02']),(w,['skirts01/clothes/toigo_long_full_skirt','shirts01/clothes/toigo_fisherman_sweater','shoes01/clothes/toigo_ankle_boots_female'])]
    X=A if sys.argv[1]=='a' else B
    for i,(a,b) in enumerate(X): show(a,b,(i-(len(X)-1)/2)*.98)
    view.light('AREA',(-4,-6,4),(0,0,0),900,3,(1,.93,.84)); view.light('AREA',(6,-3,1),(0,0,0),200,3,(.75,.85,1)); view.light('AREA',(0,5,4),(0,0,0),500,3); view.camera((0,-14,.4),(0,0,.0),82); view.render(mh.SHOT+f'/c_{sys.argv[1]}.png',1600,560,10)
