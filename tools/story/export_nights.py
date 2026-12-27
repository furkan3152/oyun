"""Plays random nights with simulate.py, unchanged, and writes down what was done and what came of it.
The rules of the game are written twice, here in Python and in C# (Core/Mind.cs, Core/EndingRules.cs). CompareNightsTests plays the same nights with the C# rules and expects the same endings, versions and counters:
    python3 tools/story/export_nights.py --out /tmp/nights.json
    OW_NIGHTS=/tmp/nights.json   (environment of the EditMode tests)"""
import sys, os, json, re, argparse
HERE=os.path.dirname(os.path.abspath(__file__)); sys.dont_write_bytecode=True; sys.path.insert(0,HERE)
import simulate as S, people as P
from design import Design
a=argparse.ArgumentParser(); a.add_argument('--n',type=int,default=2000); a.add_argument('--seed',type=int,default=20261); a.add_argument('--out',required=True); a=a.parse_args()
d=Design(os.path.dirname(os.path.dirname(HERE))); crowd=S.Crowd(d,set(S.RULES) if not isinstance(S.RULES,dict) else {k:True for k in S.RULES},a.seed,1)
log=None
class Rec(S.Mind):
    def note(self,h,plus,w=1.): log.append(['n',h,bool(plus),w]); super().note(h,plus,w)
    def border(self,ch): super().border(ch); log.append(['b',ch,[self.lean(h) for h in S.HABITS]])
    def read(self): super().read(); log.append(['r',[self.state[h] for h in S.HABITS]])
    def pick(self,versions,minute,number=0):
        got=super().pick(versions,minute,number); log.append(['p',str(number),minute*60,got[0].lower()+('+' if got[1]>0 else '-') if got else 'neutral']); return got
S.Mind=Rec
out=[]; people=list(P.PEOPLE.items())
for i in range(a.n):
    # one half mixtures, one half the types themselves
    base=None if i%2 else people[(i//2)%len(people)][1]; label='mix' if i%2 else 'type'+people[(i//2)%len(people)][0]
    log=[]; p,u,z=crowd.one(label,i,base); n=S.play(d,p,u,z,crowd.rules,trace=True); done=[]
    for beat,t in n.trace:
        if t.startswith('answers her'): done.append(['night_answers',beat])
        elif t.startswith('films '): done.append(['clips_night',beat])
        elif t.startswith('does not do as told') or t.startswith('slips'): done.append(['night_refusals','pose' if beat=='c3.09' else beat])
        elif t.startswith('goes back'): done.append(['night_returns',beat])
        elif (m:=re.match(r'answers (c\S+) on the roof',t)): done.append(['night_answers',m.group(1)])
        elif t.startswith('writes'): done.append(['writes',beat])
    out.append(dict(events=log,done=done,v=n.v,ending=n.ending,text=n.v['night_text']))
json.dump(out,open(a.out,'w'))
from collections import Counter; print(len(out),Counter(o['ending'] for o in out), sum(len([e for e in o['events'] if e[0]=='p']) for o in out),'slots')
