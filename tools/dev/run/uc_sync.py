# repo -> uc. Every changed file is written beside and put in its place (never into a file that another copy shares by a hard link).
import os,shutil,filecmp,sys
R='/home/user/oyun/game';U='/tmp/ow-work/uc';dry='-n' in sys.argv;n=d=0;code='-code' in sys.argv;names=[]
KEEP=('packages-lock.json','EditorBuildSettings.asset','GraphicsSettings.asset','QualitySettings.asset')
for top in ('Assets','Packages','ProjectSettings'):
    have=set()
    for r,_,fs in os.walk(f'{R}/{top}'):
        rel=os.path.relpath(r,R)
        for f in fs:
            a=f'{r}/{f}';p=f'{rel}/{f}';b=f'{U}/{p}';have.add(p)
            if code and not (p.endswith(('.cs','.json','.shader','.hlsl','.asmdef'))): continue
            if os.path.exists(b) and os.path.getsize(a)==os.path.getsize(b) and (int(os.path.getmtime(a))<=int(os.path.getmtime(b)) and os.path.getsize(a)>2_000_000 or filecmp.cmp(a,b,False)): continue
            if top!='Assets' and f in KEEP and os.path.exists(b): continue
            if p.endswith('.meta') and os.path.exists(b): continue
            if top=='ProjectSettings' and os.path.exists(b): continue
            n+=1;names.append(p)
            if dry: continue
            os.makedirs(os.path.dirname(b),exist_ok=True);t=b+'.tmp~';shutil.copyfile(a,t);os.replace(t,b)
    if top!='Assets': continue
    for r,_,fs in os.walk(f'{U}/Assets/OneWatching'):
        for f in fs:
            p=os.path.relpath(f'{r}/{f}',U);src=p[:-5] if p.endswith('.meta') else p
            if src.endswith('.cs') and src not in have:
                d+=1;names.append('- '+p)
                if not dry: os.remove(f'{U}/{p}')
print(n,'copied',d,'removed',flush=True)
if n<60 or '-v' in sys.argv: print('\n'.join(names))
