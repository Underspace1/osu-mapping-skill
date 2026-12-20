"""Assembler des extraits 4/4 en OGG et créer un plan de génération osu!standard."""
import argparse,json,subprocess
from pathlib import Path
import numpy as np
from atelier import analyse,options

RATE=44100
def decode(path):
    if not path.is_file():raise FileNotFoundError(path)
    return np.frombuffer(subprocess.check_output(['ffmpeg','-v','error','-i',str(path.resolve()),'-ar',str(RATE),'-ac','2','-f','f32le','-']),'<f4').reshape(-1,2).copy()

def extract(y,s):
    bpm=float(s['bpm']);bars=int(s['bars'])
    if not 40<=bpm<=350 or not 1<=bars<=256:raise ValueError('BPM ou nombre de mesures invalide')
    bar=240*RATE/bpm;size=round(bars*bar)
    if 'startMs' in s:
        start=round(s['startMs']*RATE/1000)
    else:
        origin=round(s['offsetMs']*RATE/1000)
        if origin<0 or origin+size>len(y):raise ValueError('Extrait trop long')
        # Comparer des phrases alignées et valoriser une montée suivie d’une résolution.
        power=np.mean(y[::100]**2,axis=1)
        def score(t):
            e=power[t//100:(t+size)//100]
            return e.mean() + .3*e[len(e)//2:].mean() + .2*e.std()
        starts=[origin+round(i*bar) for i in range(0,int((len(y)-origin-size)/bar)+1,int(s.get('phraseBars',4)))]
        start=max(starts,key=score)
    if start<0 or start+size>len(y):raise ValueError('Coupe hors fichier')
    part=y[start:start+size].copy()
    if not np.max(abs(part))>.0001:raise ValueError('Extrait silencieux')
    part*=min(.94/np.max(abs(part)),.14/np.sqrt(np.mean(part**2)),4)
    fade=min(size//4,round(RATE*.012))
    part[:fade]*=np.linspace(0,1,fade)[:,None];part[-fade:]*=np.linspace(1,0,fade)[:,None]
    return start,part

def section(a,b,grid,role,style,sv):
    return dict(name=role,startMs=a,endMs=b,rhythm=grid,patterning='motifs',sliderShape='curve',
        jumpShape=style.get('jumpShape','triangle'),jumpSpacing=style.get('jumpSpacing',165),
        streamShape=style.get('streamShape','curved'),streamSpacing=style.get('streamSpacing',40),
        streamTurn=style.get('streamTurn',17),sv=sv)

def make(spec,out):
    config=json.loads(spec.read_text(encoding='utf-8-sig'))
    if not config['clips']:raise ValueError('Aucun extrait')
    timing=[];sections=[];report=[]
    audio=[np.zeros((RATE,2),dtype='<f4')];cursor=RATE
    lastSpin=-1e9
    for i,s in enumerate(config['clips']):
        bpm=float(s['bpm']);bar=240000/bpm
        start,part=extract(decode(spec.parent/s['file']),s)
        at=cursor*1000/RATE
        timing.append(dict(time=round(at,4),bpm=bpm,meter=4))
        scan=analyse(np.pad(part.mean(axis=1)[::2],(0,2)),bpm,0)
        if len(scan)!=s['bars']:raise ValueError('Nombre de mesures inattendu')
        record=dict(file=s['file'],credit=s.get('credit','À documenter'),sourceMs=round(1000*start/RATE,3),
            targetMs=round(at,3),endMs=round(at+len(part)*1000/RATE,3),bpm=bpm,bars=[])
        defaults=config.get('style',{})
        if s.get('source'):
            from styles import profile
            ref=profile(s['source'],config.get('difficulty',{}).get('AR',8.5),bpm)
            defaults={**defaults,**ref['defaults']}
            record['profile']=ref
        for j,b in enumerate(scan):
            label=b['hypothese'];opts=options(b)
            if label=='roulement':key='alt' if s.get('mode')=='aim' else 'flow'
            elif label in ('aigus','retrait'):key='accents'
            else:key=next(iter(opts))
            grid=opts[key];a=at+j*bar;end=a+bar
            rule=s.get('edits',{}).get(str(j),{})
            candidate=(j==len(scan)-1 and label=='tenue' and b['grid'].count('x')<=1
                and b['continuity']>.35 and bar>=2000 and a-lastSpin>45000)
            if rule.get('spinner',candidate and config.get('autoSpinner',False) and not rule):
                # Réserver au moins un beat à la reprise.
                if bar*.75<1100:raise ValueError('Spinner trop court pour ce preset')
                grid='s'+'-'*12+'...';label='spinner';lastSpin=a
                if 'rhythm' in rule:raise ValueError('Choisir spinner ou rhythm')
            grid=rule.get('rhythm',grid).replace('|','').replace(' ','')
            if len(grid)!=16 or set(grid)-set('.xo-rs') or grid.startswith('-') or '.-' in grid or 'x-' in grid or any(c in 'ors' and grid[k+1:k+2]!='-' for k,c in enumerate(grid)):
                raise ValueError(f'Grille invalide extrait {i} mesure {j}')
            calm=label in ('tenue','retrait','vide')
            style={**defaults,**s.get('style',{})}
            if calm:style.update(jumpShape='flow',jumpSpacing=95)
            sec=section(a,end,grid,label,style,.78 if calm else style.get('sv',1))
            for cond in config.get('rules',[]):
                if ('roles' not in cond or label in cond['roles']) and cond.get('minBpm',0)<=bpm<=cond.get('maxBpm',999) and b['run']>=cond.get('minRun',0):
                    sec.update(cond['set'])
            sec.update({k:v for k,v in rule.items() if k not in ('spinner','rhythm')})
            sec.update(startMs=a,endMs=end,rhythm=grid)
            if not .1<=sec['sv']<=10:raise ValueError('SV hors limites')
            sections.append(sec)
            record['bars'].append(dict(m=j,ms=round(a),role=label,observed=b['grid'],grid=grid,sv=sec['sv']))
        report.append(record);audio.append(part);cursor+=len(part)
        silence=round(s.get('gapMs',0)*RATE/1000)
        if silence<0:raise ValueError('Pause négative')
        audio.append(np.zeros((silence,2),dtype='<f4'));cursor+=silence
    audio.append(np.zeros((RATE,2),dtype='<f4'))
    plan=dict(audio='mix.ogg',audioDir=str(out.resolve()),output=str(out.resolve()/'mix.osu'),osz=False,
        patterning='motifs',continueRuns=True,seed=config.get('seed',23),timing=timing,sections=sections,
        metadata=dict(Title=config['title'],Artist=config.get('artist','Various Artists'),Creator=config.get('creator','Atelier'),Version=config.get('version','Passages')),
        difficulty=dict(dict(HP=4,OD=7,AR=8.5,CS=4,SM=1.6,tickRate=1),**config.get('difficulty',{})))
    out.mkdir(parents=True,exist_ok=False)
    subprocess.run(['ffmpeg','-v','error','-f','f32le','-ar',str(RATE),'-ac','2','-i','pipe:0','-c:a','libvorbis','-q:a','6',str(out/'mix.ogg')],input=np.concatenate(audio).astype('<f4').tobytes(),check=True)
    for k,obj in [('plan',plan),('cuts',report)]:
        (out/(k+'.json')).write_text(json.dumps(obj,ensure_ascii=False,indent=2),encoding='utf8')
if __name__=='__main__':
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('spec',type=Path);p.add_argument('out',type=Path)
    a=p.parse_args();make(a.spec,a.out)
