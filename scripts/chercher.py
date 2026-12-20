"""Recherche locale dans l'atlas. Bibliothèque standard Python uniquement."""
import argparse
import csv
import gzip
import json
from pathlib import Path

ROOT=Path(__file__).resolve().parents[1]/'research'

def read(name):
    with gzip.open(ROOT/name,'rt',encoding='utf-8',newline='') as f:
        yield from csv.DictReader(f)

def search(a):
    rows=[]
    for r in read('atlas.csv.gz'):
        if a.texte and a.texte.casefold() not in ' '.join(r[x] for x in ('artist','title','creator','version')).casefold():
            continue
        if a.id and int(r['id'])!=a.id:
            continue
        if int(r['peak'])<a.run or int(r['q'])<a.min_intervalles:
            continue
        r['part']=round(int(r['sliders'])/int(r['hits']),3)
        score=0
        for key,scale in [('bpm',10),('ar',.5),('cs',.5),('gap4',12),('gap2',40),
                          ('turn',15),('part',.1),('active',3)]:
            target=getattr(a,key)
            if target is not None:
                if r[key]=='':
                    break
                score+=abs(float(r[key])-target)/scale
        else:
            rows.append((score,r))
    seen=set()
    results=[]
    for score,r in sorted(rows,key=lambda x:x[0]):
        if r['setid'] in seen:
            continue
        seen.add(r['setid'])
        r['distance']=round(score,2)
        r['url']='https://osu.ppy.sh/beatmaps/'+r['id']
        results.append(r)
        if len(results)>=a.n:
            break
    if a.comparer and results:
        ids={r['id']:r for r in results}
        for p in read('contrastes.csv.gz'):
            if p['hi'] in ids:
                ids[p['hi']]['comparaison']=p
    return results

if __name__=='__main__':
    p=argparse.ArgumentParser(description=__doc__)
    for key in ['bpm','ar','cs','gap4','gap2','turn','part','active']:
        p.add_argument('--'+key,type=float)
    p.add_argument('--texte')
    p.add_argument('--run',type=int,default=1)
    p.add_argument('--min-intervalles',type=int,default=0)
    p.add_argument('--id',type=int)
    p.add_argument('--comparer',action='store_true')
    p.add_argument('-n',type=int,default=5)
    print(json.dumps(search(p.parse_args()),indent=2,ensure_ascii=False))
