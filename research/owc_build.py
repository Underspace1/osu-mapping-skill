"""Run after owc_fetch.py in the same folder."""
from actualiser import ROOT,main,audit
import gzip,csv,json
from pathlib import Path
pools=json.loads(Path('pools.json').read_text())
records=[]
for k,v in pools.items():
    path=Path(k+'.osu')
    if not path.exists():continue
    try:
        r=audit(path)
        # Match the requested public difficulty, including guest diffs.
        text=path.read_text(encoding='utf-8-sig',errors='replace')
        if not any(l.replace(' ','').strip()=='BeatmapID:'+k for l in text.splitlines()):continue
        records.append(dict(id=int(k),setid=v[0][-1],pools=v,**r))
    except (ValueError,KeyError,IndexError) as e:print(k,e)
exclude={x['id'] for x in csv.DictReader(open(ROOT/'nouveautes.csv',encoding='utf8'))}
exclude.update(x['id'] for x in csv.DictReader(gzip.open(ROOT/'courtes.csv.gz','rt')))
main(Path('.'),records,'owc.csv',exclude)
with gzip.open(ROOT/'tournois.json.gz','wt',encoding='utf8') as f:json.dump(records,f,ensure_ascii=False)
print(len(records),len(list(csv.DictReader(open(ROOT/'owc.csv',encoding='utf8')))))
