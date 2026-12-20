"""Paramètres de lecture et statistiques de la sélection du mapper."""
import csv, gzip, json, statistics, argparse
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]/'research'

def stats(ids):
    ids=set(map(str,ids))
    points=[]
    with gzip.open(ROOT/'endurance.csv.gz','rt') as f:
        for r in csv.DictReader(f):
            if r['id'] not in ids:continue
            points.append({k:float(v) for k,v in r.items()})
    with gzip.open(ROOT/'charge-courtes.csv.gz','rt') as f:
        for r in csv.DictReader(f):
            if r['id'] in ids:points.append({k:float(v) for k,v in r.items()})
    with gzip.open(ROOT/'tournois.json.gz','rt',encoding='utf8') as f:
        extra=json.load(f)
    combined=json.loads((ROOT/'chronologie.json').read_text(encoding='utf8'))+extra
    dated=list({r['id']:r for r in combined if str(r['id']) in ids}.values())
    known={int(r['id']) for r in points}
    for r in dated:
        if r['id'] not in known:
            points.append(dict(hp=r['hp'],od=r['od'],spins=len(r['spinners']),bursts=r['bursts'],bridges=r['bridges'],
            chains17=r['chains17'],chains33=r['chains33'],sustained=r['sustained'],longSliders=r['longSliders'],slidersTotal=r['sliders'],sliderPxSec=r['sliderMean'] or 0,jumpPxSec=r['jumpMean'] or 0))
    def med(k):
        a=[x[k] for x in points if k in x and (not k.endswith('PxSec') or x[k]>0)]
        return round(statistics.median(a),2) if a else None
    return dict(count=len(points),medians={k:med(k) for k in ('hp','od','spins','bursts','bridges','chains17','chains33','sustained','longSliders','slidersTotal','jumpPxSec','sliderPxSec')},
        passages=[{k:r[k] for k in ('id','bridgeExample','longest','longestSlider','spinners')} for r in dated[:3]])

def settings(ar,od,hp,cs,bpm,rate=1):
    if not all(0<=v<=10 for v in (ar,od,hp,cs)) or bpm<=0 or rate<=0:raise ValueError('Valeurs hors limites')
    beat=60000/bpm/rate
    pre=(1800-120*ar if ar<=5 else 1200-150*(ar-5))/rate
    return dict(preemptMs=round(pre,2),window300PlusMinusMs=round((80-6*od)/rate,2),
        radius=round(54.4-4.48*cs,2),hp=hp,bpm=bpm*rate,quarterMs=round(beat/4,2),
        tapsPerSecond=round(4000/beat,2),intervalsVisible=round(pre*4/beat,2))

if __name__=='__main__':
    p=argparse.ArgumentParser(description=__doc__)
    for key,v in dict(ar=9,od=8,hp=5,cs=4,bpm=180,rate=1).items():p.add_argument('--'+key,type=float,default=v)
    print(json.dumps(settings(**vars(p.parse_args())),indent=2))
