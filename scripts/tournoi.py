"""Retrouver des références OWC mesurées, en tenant compte du mod de la pool."""
import gzip,json,argparse
from pathlib import Path

def records():
    with gzip.open(Path(__file__).resolve().parents[1]/'research/tournois.json.gz','rt',encoding='utf8') as f:
        return json.load(f)

def find(mod=None,year=None,bpm=None,run=0,bridges=0,mapper=None):
    hits=[]
    for r in records():
        if mapper and mapper.casefold()!=r['creator'].casefold():continue
        if r['bridges']<bridges or (r['longest'] or {}).get('n',0)<run:continue
        for y,stage,m,_ in r['pools']:
            if (mod and mod.lower()!=m.lower()) or (year and y!=year):continue
            rate=1.5 if m=='DoubleTime' else 1
            lo,hi=[round(x*rate,1) for x in r['bpmRange']]
            hr=m=='HardRock'
            ar=min(10,r['ar']*(1.4 if hr else 1))
            pre=(1800-120*ar if ar<=5 else 1200-150*(ar-5))/rate
            row=dict(title=r['title'],version=r['version'],creator=r['creator'],year=y,stage=stage,
                mod=m,effectiveBpm=[lo,hi],preemptMs=round(pre),cs=round(min(10,r['cs']*(1.3 if hr else 1)),2),
                peak=r['longest'],jumpBurst=r['bridgeExample'],bridges=r['bridges'],url='https://osu.ppy.sh/beatmaps/'+str(r['id']))
            cost=max(lo-bpm,bpm-hi,0) if bpm else 0
            hits.append((cost,-y,r['id'],row))
    return [h[3] for h in sorted(hits,key=lambda h:h[:3])]

if __name__=='__main__':
    p=argparse.ArgumentParser(description=__doc__)
    for k in ('mapper','mod'):p.add_argument('--'+k)
    for k in ('year','run','bridges','bpm'):p.add_argument('--'+k,type=int,default=0)
    p.add_argument('-n',type=int,default=4)
    a=vars(p.parse_args());n=a.pop('n')
    print(json.dumps(find(**a)[:n],indent=2,ensure_ascii=False))
