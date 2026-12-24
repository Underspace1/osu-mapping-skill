"""Ajouter les exemples datés au moteur de profils. Entrée: dossier de .osu nommés ID.osu."""
import csv,json,gzip,sys
from pathlib import Path
import numpy as np
from bisect import bisect_right
ROOT=Path(__file__).resolve().parent
sys.path.insert(0,str(ROOT.parent/'scripts'))
from lecture import audit
def main(folder, records=None, output='nouveautes.csv', exclude=()):
    with gzip.open(ROOT/'styles.csv.gz','rt') as f:
        rows=csv.DictReader(f);ids={r['id'] for r in rows};fields=rows.fieldnames
    ids.update(exclude)
    with open(ROOT/output,'w',encoding='utf-8',newline='') as f:
        w=csv.DictWriter(f,fieldnames=fields);w.writeheader()
        for r in (json.loads((ROOT/'chronologie.json').read_text(encoding='utf8')) if records is None else records):
            if str(r['id']) in ids:continue
            path=folder/(str(r['id'])+'.osu')
            text=path.read_text(encoding='utf-8-sig',errors='replace')
            a=audit(path)
            tp=[];bl=500;sv=1
            for line in text.split('[TimingPoints]')[1].split('[')[0].splitlines():
                if not line or line.startswith('//'):continue
                t,b=map(float,line.split(',')[:2])
                if b>0:bl=b;sv=1
                elif b<0:sv=min(10,max(.1,-100/b))
                tp.append((t,bl,sv))
            times=[x[0] for x in tp]
            objs=[];lengths=[];svs=[];reps=[]
            for l in text.split('[HitObjects]')[1].split('[')[0].splitlines():
                if not l or l.startswith('//'):continue
                v=l.split(',');x,y,t,k=map(float,v[:4]);k=int(k)
                _,beat,sv=tp[max(0,bisect_right(times,t)-1)]
                objs.append([x,y,t,k,beat])
                if k&2:svs.append(sv);reps.append(int(v[6])>1);lengths.append(float(v[7]))
            x,y,t,k,b=np.array(objs).T;k=k.astype(int)
            hits=sum((k&3)>0);c=k&1;cc=(c[1:]*c[:-1])>0
            d=np.hypot(np.diff(x),np.diff(y))
            turn=np.abs(np.degrees(np.angle(np.exp(1j*np.diff(np.arctan2(np.diff(y),np.diff(x)))))))
            ratio=np.diff(t)/b[:-1];q=cc&(abs(ratio-.25)<.025);h=cc&(abs(ratio-.5)<.035)
            valid=(d[1:]>5)&(d[:-1]>5);j=h[1:]&h[:-1]&valid;u=q[1:]&q[:-1]&valid
            def avg(x):return round(float(np.mean(x)),3) if len(x) else 0
            w.writerow(dict(id=r['id'],setid=r.get('setid',r['id']),creator=a['creator'],artist=a['artist'],title=a['title'],version=a['version'],
                ar=a['ar'],cs=a['cs'],hits=hits,bpm=avg(60000/b),sliders=round(len(svs)/hits,3),repeat=avg(reps),
                length=avg(lengths),speed=avg(svs),svdev=avg(abs(np.array(svs)-1)),combo=avg((k&4)>0),
                quarter=round(sum(q)/hits,3),half=round(sum(h)/hits,3),peak=(a['longest'] or {}).get('n',2 if any(q) else 1),
                gap4=avg(d[q]),gap2=avg(d[h]),turn4=avg(turn[u]),turn2=avg(turn[j]),linear=avg(turn[j]<30),
                reverse=avg(turn[j]>145),wide=avg(d[h]>=280),nj=sum(j),nr=sum(u)))
if __name__=='__main__':main(Path(sys.argv[1]))
