"""Recherche de style et préparation d'un spread pour OsuSpread.cs."""
import voix
import argparse, csv, gzip, json, re, unicodedata, difflib
from collections import Counter
from copy import deepcopy
from pathlib import Path
from statistics import median

DB=Path(__file__).resolve().parents[1]/'research/styles.csv.gz'
def norm(s):
    return ' '.join(re.findall(r'\w+', ''.join(c for c in unicodedata.normalize('NFKD',s.casefold()) if not unicodedata.combining(c))))
def rows():
    with DB.with_name('owc.csv').open(encoding='utf8',newline='') as f:
        yield from csv.DictReader(f)
    with gzip.open(DB.with_name('courtes.csv.gz'),'rt',encoding='utf8',newline='') as f:
        yield from csv.DictReader(f)
    with DB.with_name('nouveautes.csv').open(encoding='utf8',newline='') as f:
        yield from csv.DictReader(f)
    with gzip.open(DB,'rt',encoding='utf-8',newline='') as f:
        yield from csv.DictReader(f)

def lookup(query):
    q=norm(query)
    if not q: raise ValueError('Titre vide')
    matches=[]
    for r in rows():
        t=norm(r['title'])
        if q==t or q in norm(r['artist']+' '+r['title']+' '+r['version']):
            matches.append(r)
    return sorted(matches,key=lambda r:(norm(r['title'])!=q,-float(r['ar']),-int(r['hits'])))

def select(source,ar,bpm):
    typ,value=source.split(':',1)
    if typ=='map':
        found=lookup(value)
        if len(found)!=1:
            raise ValueError(f"{len(found)} résultats pour {value}. Choisir id: parmi "+str([(x['id'],x['creator'],x['version']) for x in found[:8]]))
        return found
    if typ=='id':
        found=[x for x in rows() if x['id']==value]
        if not found: raise ValueError('ID absent de la base '+value)
        return found
    if typ!='mapper': raise ValueError(source)
    creators=set()
    pool=[]
    for r in rows():
        creators.add(r['creator'])
        if r['creator'].casefold()==value.casefold():
            pool.append(r)
    if not pool:
        raise ValueError('Mapper introuvable. Suggestions '+str(difflib.get_close_matches(value,sorted(creators))))
    # Filtre partiel des guest diffs explicites.
    pool=[r for r in pool if not re.search(r"['’]s\s",r['version'],re.I) or norm(value) in norm(r['version'])]
    if not pool: raise ValueError('Seulement des guest diffs possibles. Préciser un ID.')
    standard=[r for r in pool if int(r['hits'])>=100]
    if standard:pool=standard
    pool.sort(key=lambda r:abs(ar-float(r['ar']))+abs(bpm-float(r['bpm']))/65)
    seen={}
    for r in pool:seen.setdefault(r['setid'],r)
    return list(seen.values())[:24]

def clip(v,a,b):return max(a,min(b,v))
def gestures(ids):
    """Dominant five-circle families. One vote per map and divisor."""
    votes={2:Counter(),4:Counter()}
    proof={}
    seen=set()
    with gzip.open(DB.with_name('gestures.csv.gz'),'rt',newline='') as f:
        for ident,div,code,flip,count,ms in csv.reader(f):
            if ident not in ids or (ident,div) in seen:continue
            seen.add((ident,div))
            d=int(div)
            if d==2:
                family=('backforth' if code.count('4')>=2 else 'linear' if code.count('0')>=2
                        else 'zigzag' if flip=='3' and max(code)>='3' else 'triangle' if code.count('3')>=2
                        else 'square' if code.count('2')>=2 else 'wide')
            else:
                family=('linear' if code=='000' and flip=='0' else 'cut' if max(code)>='3'
                        else 'wave' if flip!='0' else 'curved')
            votes[d][family]+=1
            proof.setdefault((d,family),dict(id=int(ident),ms=int(ms),bins=code,flips=int(flip),occurrences=int(count)))
    return {str(d):[dict(family=k,votes=v,example=proof[d,k]) for k,v in counts.most_common(3)]
            for d,counts in votes.items()}

def profile(source,ar,bpm):
    pool=select(source,ar,bpm)
    def metric(k,default=0):
        valid=[float(r[k]) for r in pool if
               (k not in ('linear','reverse','turn2') or int(r['nj'])>=5) and
               (k!='turn4' or int(r['nr'])>=5) and
               (k not in ('gap2','gap4','speed') or float(r[k])>0)]
        return round(median(valid),3) if valid else default
    m={k:metric(k) for k in 'quarter half peak sliders repeat svdev linear reverse wide combo length'.split()}
    m.update(gap4=metric('gap4',36),gap2=metric('gap2',150),turn4=metric('turn4',18),speed=metric('speed',1))
    jump='linear' if m['linear']>.24 else 'backforth' if m['reverse']>.32 else 'wide' if m['wide']>.12 else 'triangle'
    stream='linear' if m['turn4']<10 else 'cut' if m['turn4']>45 else 'wave' if m['turn4']>25 else 'curved'
    samples=gestures({r['id'] for r in pool})
    if samples['2']:jump=','.join(x['family'] for x in samples['2'])
    if samples['4']:stream=','.join(x['family'] for x in samples['4'])
    from charge import stats
    return dict(source=source,charge=stats({x['id'] for x in pool}),gestures=samples,examples=[int(x['id']) for x in pool],
        support='diff unique' if not source.startswith('mapper:') else 'fragile' if len(pool)<5 else 'plusieurs sets',
        metrics=m,defaults=dict(jumpShape=jump,shapeEvery=4,jumpSpacing=round(clip(m['gap2'],65,310)),
        streamShape=stream,streamSpacing=round(clip(m['gap4'],14,90)),
        streamTurn=round(clip(m['turn4'],6,38)),sv=round(clip(m['speed'],.6,1.7),2),
        sliderShape='line' if m['length']<85 else 'curve',sliderTurn=65 if m['svdev']>.3 else 40))

# Choix créatifs. Les presets ne sont pas des profils mesurés.
TECH={
 'tech':('zigzag','cut','mixed',1.22,72),
 'steeltech':('sharp','cut','line',1.4,86),
 'slider-tech':('flow','wave','s',1.32,65),
 'aim-tech':('backforth','zigzag','line',1.17,78),
 'flow-tech':('flow','curved','curve',1.15,40),
 'speed-tech':('linear','cut','line',1.28,56),
 'finger-control':('triangle','stacked','curve',.92,44),
 'alt':('wide','wave','mixed',1.06,54),
 'stamina':('flow','curved','curve',1,32)}
TECH.update(voix.PRESETS)

def arrange(plan,request):
    targets=[]; proofs=[]
    timing=plan.get('timing') or []
    bpm=request.get('bpm') or (timing[0]['bpm'] if timing else None)
    if not bpm:raise ValueError('Préciser le BPM cible')
    for i,job in enumerate(request['diffs']):
        stars=float(job['stars'])
        src=job['source']
        style=job.get('mode')
        if src.startswith('mode:'):
            style=src[5:]
            p=dict(source=src,defaults=dict(jumpSpacing=165,streamSpacing=36),metrics={})
        else:
            p=profile(src,job.get('ar',min(10,6+stars*.56)),bpm)
        if style and style not in TECH:raise ValueError('Mode inconnu '+style)
        sections=deepcopy(plan['sections'])
        for j,s in enumerate(sections):
            if j in job.get('lock',[]): continue
            grid=s.get('rhythm','')
            if str(j) in job.get('holds',{}):
                if s.get('divisor',4)!=4:raise ValueError('Tenue hors grille 1/4')
                grid=voix.articulate(grid,job,j)
                s['rhythm']=grid
            compact=''.join(grid).replace('|','').replace(' ','')
            calm=j in request.get('calm',[]) or (grid!='reference' and compact and compact.lower().count('x')<=2 and len(compact)>=12)
            if calm:
                s.update(jumpShape='flow',sliderShape='curve',sv=min(.9,s.get('sv',1)))
                continue
            if job.get('adapt') and grid!='reference' and len(compact)==16 and set(compact)<=set('x.'):
                # Only prune dense runs. Never add an unsupported onset.
                limit=job.get('runLimit',max(3,round(p['metrics'].get('peak',16))))
                if style=='alt': limit=2
                if style=='stamina': limit=64
                if style=='finger-control': limit=5
                def thin(match):
                    n=len(match.group())
                    if n<=limit:return match.group()
                    keep=limit if limit%2 else limit-1
                    return ''.join('x' if i>=n-keep or (i%2==0 and i<n-keep-1) else '.' for i in range(n))
                s['rhythm']=re.sub('x{3,}',thin,compact)
            s.update(p['defaults'])
            s['patterning']='motifs'
            if stars>=4.5:
                s.pop('ds',None);s.pop('dsEnd',None)
            if style:
                shape,stream,slider,sv,turn=TECH[style]
                s.update(jumpShape=shape,streamShape=stream,sliderShape=slider,sliderTurn=turn,
                         sv=sv if j in request.get('peaks',[]) else round((1+sv)/2,2))
                if style=='stamina':s['streamSpacing']=30
                if style=='slider-tech':s['sliderBend']=.31
            local_bpm=next((x['bpm'] for x in reversed(timing) if x['time']<=s.get('startMs',-1)),bpm)
            voix.shape(s,style,j in request.get('peaks',[]),j,local_bpm)
            if 'jumpSpacingEnd' in s:s['jumpSpacingEnd']=round(s['jumpSpacing']*1.1)
            if 'streamSpacingEnd' in s and style!='spaced-stream':s['streamSpacingEnd']=round(s['streamSpacing']*1.1)
        for key,edit in job.get('edits',{}).items():
            if int(key) in job.get('lock',[]):raise ValueError('Section verrouillée '+key)
            sections[int(key)].update(edit)
        name=job.get('name',f'Variation {i+1}')
        if any(t['name'].casefold()==name.casefold() for t in targets):raise ValueError('Nom déjà utilisé')
        targets.append(dict(name=name,stars=stars,seed=plan.get('seed',1)+i,patterning='motifs',sections=sections,
                            difficulty=voix.settings(style,job)))
        proofs.append(dict(name=name,mode=style,**p))
    if not targets:raise ValueError('Aucune difficulté')
    result=deepcopy(plan)
    for k in ('style','output','range','count','difficulty','targets'):result.pop(k,None)
    result.update(qualityTrials=request.get('qualityTrials',4),strictReview=request.get('strictReview',True),continueRuns=True,targets=targets,patterning='motifs',osz='Atelier-styles.osz')
    result['minScale'],result['maxScale']=request.get('scale',[.85,1.18])
    if not 0<result['minScale']<=result['maxScale']:raise ValueError('Bornes de spacing')
    if request.get('manualSpacing'):result['dsBelow']=0
    return result,proofs

def main():
    parser=argparse.ArgumentParser(description=__doc__)
    sub=parser.add_subparsers(dest='command',required=True)
    s=sub.add_parser('find');s.add_argument('title');s.add_argument('--creator');s.add_argument('--diff')
    s=sub.add_parser('profile');s.add_argument('source');s.add_argument('--ar',type=float,default=9.5);s.add_argument('--bpm',type=float,default=180)
    s=sub.add_parser('spread');s.add_argument('plan',type=Path);s.add_argument('brief',type=Path);s.add_argument('out',type=Path)
    a=parser.parse_args()
    def dump(o):return json.dumps(o,ensure_ascii=False,indent=2)
    if a.command=='find':
        for r in lookup(a.title):
            if a.creator and norm(a.creator)!=norm(r['creator']):continue
            if a.diff and norm(a.diff)!=norm(r['version']):continue
            print(' | '.join(r[x] for x in ['id','artist','title','creator','version','ar','peak']))
    elif a.command=='profile':print(dump(profile(a.source,a.ar,a.bpm)))
    else:
        def load(p):return json.loads(p.read_text(encoding='utf-8-sig'))
        spread,proofs=arrange(load(a.plan),load(a.brief))
        for key in ('audioDir','reference','background'):
            if spread.get(key):spread[key]=str((a.plan.parent/spread[key]).resolve())
        a.out.mkdir(parents=True,exist_ok=False)
        for k,o in [('spread',spread),('sources',proofs)]:
            (a.out/(k+'.json')).write_text(dump(o),encoding='utf8')
if __name__=='__main__':main()
