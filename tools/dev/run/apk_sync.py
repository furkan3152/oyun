# my copy equal to the repo. Large binaries as hard links, everything else as real files (Unity writes .meta and assets in place).
import os,shutil,filecmp
R='/home/user/oyun/game';U='/tmp/ow-work/apk/game'
BIG={'.png','.jpg','.exr','.fbx','.ogg','.ttf','.otf','.wav'}
KEEP={'Assets/OneWatching/Editor/ImportRules.cs'}   # local: textures of the size a phone gets, on the computer as well
SKIP=('Assets/OneWatching/Story/Coop/','Assets/OneWatching/Tests/')   # still being written by others, not needed for chapters 0 and 1
n=l=d=0
MAN='/tmp/ow-work/apk/synced.txt'   # what came from the project: only that may be removed again, never what the setup made here
old=set(open(MAN).read().split('\n')) if os.path.exists(MAN) else set();allp=set()
for top in ('Assets','Packages','ProjectSettings'):
    have=set()
    for r,_,fs in os.walk(f'{R}/{top}'):
        rel=os.path.relpath(r,R)
        for f in fs:
            a=f'{r}/{f}';p=os.path.normpath(f'{rel}/{f}');b=f'{U}/{p}';
            if p.startswith(SKIP): continue
            have.add(p)
            big=os.path.splitext(f)[1].lower() in BIG
            if os.path.exists(b):
                if p in KEEP: continue
                if big and os.path.samefile(a,b): continue
                if not big and os.path.getsize(a)==os.path.getsize(b) and filecmp.cmp(a,b,False): continue
                if top=='ProjectSettings' or f=='packages-lock.json': continue   # the setup writes these
                if p.endswith('.meta') and not os.path.getmtime(a)>os.path.getmtime(b): continue
                os.remove(b)
            os.makedirs(os.path.dirname(b),exist_ok=True)
            if big: os.link(a,b);l+=1
            else: shutil.copy2(a,b);n+=1
    allp|=have
for p in old-allp:
    if p and os.path.isfile(f'{U}/{p}'):
        os.remove(f'{U}/{p}');d+=1
        if os.path.isfile(f'{U}/{p}.meta') and p+'.meta' not in allp: os.remove(f'{U}/{p}.meta')
open(MAN,'w').write('\n'.join(sorted(allp)))
print(n,'copied',l,'linked',d,'removed')
