#!/usr/bin/env python3
"""duo.py name [--args "..."] [--host "..."] [--join "..."] [--pull "out,back"] [--limit s] [--shots]
Two copies of the built player on this machine. Ends when both have ended; stops only the copies it started.
--pull 6,30 : the guest is stopped hard <out> real seconds after each new beat of the host, and started again after 5 or <back> seconds in turn."""
import argparse,os,re,signal,subprocess,sys,time,shutil
S='/tmp/ow-work';P=S+'/duo/play'
a=argparse.ArgumentParser();a.add_argument('name');a.add_argument('--args',default='');a.add_argument('--host',default='');a.add_argument('--join',default='');a.add_argument('--pull');a.add_argument('--limit',type=float,default=7200);a.add_argument('--shots',action='store_true');a.add_argument('--port',type=int,default=7791);a.add_argument('--exe',default=S+'/duo/out/LinuxDev/1watching.x86_64');a.add_argument('--solo',action='store_true')
o=a.parse_args();D=f'{P}/runs/{o.name}';shutil.rmtree(D,ignore_errors=True);os.makedirs(D)
env=dict(os.environ,XDG_CONFIG_HOME=D+'/cfg')
def start(who,extra,n=0):
    log=f'{D}/{who}{n or ""}.log';c=['nice','-n','14']
    if o.shots: c+=['xvfb-run','-a','-s','-screen 0 1280x720x24']
    c+=[o.exe,'-batchmode'] if not o.shots else [o.exe,'-screen-fullscreen','0','-screen-width','1280','-screen-height','720']
    if not o.shots: c+=['-nographics']
    c+=['-job-worker-count','1','-mute','-logFile',log]+(['-autoplay'] if o.solo else ['-duo',who,'-coopport',str(o.port)])+o.args.split()+extra.split()
    p=subprocess.Popen(c,env=env,stdout=subprocess.DEVNULL,stderr=subprocess.DEVNULL,start_new_session=True);return p,log
def stop(p,sig=signal.SIGKILL):
    if p and p.poll() is None:
        try: os.killpg(p.pid,sig)
        except ProcessLookupError: pass
        p.wait()
def tail(f,pos):
    try:
        with open(f,'rb') as h: h.seek(pos);b=h.read();return b.decode(errors='replace'),pos+len(b)
    except FileNotFoundError: return '',pos
t0=time.time();say=lambda *x:print(f'{time.time()-t0:7.0f}',*x,flush=True)
host,hl=start('host' if not o.solo else 'solo',o.host);guest=gl=None;gn=0
if not o.solo: time.sleep(4);guest,gl=start('join',o.join)
hp=gp=0;pullat=backat=None;pulls=0;hexit=gexit=None
key=re.compile(r'^(BEAT |BOT EXIT|ENDING |DEATH|DUO|COOP|STALL|PLAN |Stuck|\w*Exception:|Player fell|Co-op:)')
try:
    while True:
        time.sleep(.5);s,hp=tail(hl,hp)
        for l in s.splitlines():
            if key.search(l): say('H',l[:300])
            if l.startswith('BEAT ') and o.pull: pullat=time.time()+float(o.pull.split(',')[0])
        if gl:
            s,gp=tail(gl,gp)
            for l in s.splitlines():
                if key.search(l): say('   J',l[:300])
        now=time.time()
        if pullat and now>pullat and backat is None and guest and guest.poll() is None:
            stop(guest);pulls+=1;w=5 if pulls%2 else float(o.pull.split(',')[1]);say(f'-- guest pulled out for {w:.0f} s');backat=now+w;pullat=None
        if backat and now>backat: gn+=1;guest,gl=start('join',o.join,gn);gp=0;backat=None;say('-- guest starts again')
        if hexit is None and host.poll() is not None: hexit=(host.returncode,now);say('H exit',host.returncode)
        if guest and gexit is None and backat is None and guest.poll() is not None: gexit=(guest.returncode,now);say('   J exit',guest.returncode)
        if hexit and (o.solo or gexit): break
        first=min([x[1] for x in (hexit,gexit) if x] or [now])
        if now-first>60 or now-t0>o.limit: say('one is left behind or time is up');break
finally: stop(host);stop(guest)
say('host',hexit and hexit[0],'guest',gexit and gexit[0],'pulls',pulls)
