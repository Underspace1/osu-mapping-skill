"""Audit osu!standard local. Toutes les durées sont en ms."""
import math,json,sys,statistics as st
from pathlib import Path
from bisect import bisect_right

def median(a):
    return round(st.median(a),2) if a else None

def audit(file):
    text=Path(file).read_text(encoding='utf-8-sig',errors='replace')
    groups={};meta={};g=''
    for l in text.splitlines():
        l=l.strip()
        if not l or l.startswith('//'):continue
        if l.startswith('['):g=l.strip('[]');groups[g]=[];continue
        groups.setdefault(g,[]).append(l)
        if ':' in l and g in ('General','Difficulty','Metadata'):
            k,v=l.split(':',1);meta[k]=v.strip()
    if int(meta.get('Mode',0)):raise ValueError('osu!standard uniquement')
    reds=[];points=[];bl=500;sv=1
    for line in groups['TimingPoints']:
        f=line.split(',');t,b=map(float,f[:2])
        if b>0:bl=b;sv=1;reds.append((t,b))
        elif b<0:sv=min(10,max(.1,-100/b))
        points.append((t,bl,sv))
    times=[x[0] for x in points];sm=float(meta.get('SliderMultiplier',1.4))
    obj=[];spinners=[];slides=[];jumps=[];runs=[]
    for l in groups['HitObjects']:
        f=l.split(',');x,y=map(float,f[:2]);t,typ=map(int,f[2:4])
        _,beat,sv=points[max(0,bisect_right(times,t)-1)]
        if typ&8:spinners.append([t,int(f[5]),beat])
        elif typ&2:
            speed=100000*sm*sv/beat
            dur=int(f[6])*float(f[7])*1000/speed
            slides.append((t,round(dur),round(speed),round(dur/beat,3)))
        obj.append((x,y,t,typ,beat))
    q=[];jump={}
    for i,(a,b) in enumerate(zip(obj,obj[1:])):
        dt=b[2]-a[2];ratio=dt/a[4];d=math.dist(a[:2],b[:2])
        cc=a[3]&b[3]&1
        q.append(bool(cc and abs(ratio-.25)<.025))
        if cc and abs(ratio-.5)<.035 and d>=120:
            jump[i]=round(1000*d/dt);jumps.append((a[2],jump[i]))
    i=0
    while i<len(q):
        if not q[i]:i+=1;continue
        j=i
        while j<len(q) and q[j]:j+=1
        n=j-i+1
        if n>=3:
            dt=obj[j][2]-obj[i][2]
            runs.append(dict(ms=obj[i][2],n=n,duration=dt,tps=round((n-1)*1000/dt,2),
                spacing=median([math.dist(obj[k][:2],obj[k+1][:2]) for k in range(i,j)]),
                entry=jump.get(i-1),exit=jump.get(j)))
        i=j
    ts=[o[2] for o in obj]
    bridges=[r for r in runs if r['n']<=5 and r['entry'] and r['exit']]
    spinnerInfo=[dict(ms=t,duration=e-t,beats=round((e-t)/b,2),
        recovery=next((x-e for x in ts if x>t),None)) for t,e,b in spinners]
    od=float(meta.get('OverallDifficulty',5));ar=float(meta.get('ApproachRate',od))
    return dict(title=meta.get('Title'),version=meta.get('Version'),artist=meta.get('Artist'),
        creator=meta.get('Creator'),ar=ar,od=od,hp=float(meta.get('HPDrainRate',5)),cs=float(meta.get('CircleSize',5)),
        preempt=round(1800-120*ar if ar<=5 else 1200-150*(ar-5)),window300=round(80-6*od,2),
        redPoints=len(reds),bpmRange=[round(60000/max(x[1] for x in reds),2),round(60000/min(x[1] for x in reds),2)],
        objects=len(obj),bursts=sum(r['n']<=5 for r in runs),bridges=len(bridges),bridgeExample=next(iter(bridges),None),
        longest=max(runs,key=lambda r:r['n'],default=None),chains17=sum(r['n']>=17 for r in runs),
        chains33=sum(r['n']>=33 for r in runs),
        sustained=round(sum(r['n'] for r in runs if r['n']>=17)/max(1,sum(bool(o[3]&3) for o in obj)),3),
        jumpMean=round(st.mean(v for t,v in jumps),2) if jumps else None,
        sliderMean=round(st.mean(s[2] for s in slides),2) if slides else None,
        peak10s=max((bisect_right(ts,t+9999)-i for i,t in enumerate(ts)),default=0),
        jumpSpeed=median([v for t,v in jumps]),jumpPeak=max(jumps,key=lambda j:j[1],default=None),
        spinners=spinnerInfo,sliders=len(slides),longSliders=sum(s[3]>=2 for s in slides),
        sliderSpeed=median([s[2] for s in slides]),longestSlider=max(slides,key=lambda s:s[1],default=None))
if __name__=='__main__':
    for f in sys.argv[1:]:print(json.dumps(audit(f),ensure_ascii=False,indent=2))
