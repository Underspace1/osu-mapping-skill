"""Transformer une phrase en proposition V6. La conversation tranche les ambiguïtés."""
import argparse,json,re,unicodedata,csv
from pathlib import Path
from styles import TECH
def plain(s):
    return ''.join(c for c in unicodedata.normalize('NFKD',s.lower()) if not unicodedata.combining(c)).replace('’',"'")
def timestamp(s):
    m=re.fullmatch(r'(?:(\d+):)?(\d{1,2})(?:[.,](\d{1,3}))?',s)
    if not m or (m[1] and int(m[2])>59):raise ValueError(s)
    return (int(m[1] or 0)*60+int(m[2]))*1000+int((m[3] or '').ljust(3,'0'))

MODES=[
 ('spaced-stream',r'spaced streams?|streams? (?:plus )?(?:espaces|ouverts)'),
 ('speed-endurance',r'speed endurance|tenir la vitesse'),
 ('stamina',r'stamina|endurance|longs? streams?|streams? longs?'),
 ('burst-control',r'bursts?|triples?|petites rafales'),
 ('slider-tech',r'slider tech|sliders? techniques?'),
 ('slider-flow',r'sliders? (?:lents?|doux)|longs? sliders?|calme|chill|fluide|flow'),
 ('snap-aim',r'jumps?|aim|grands? sauts?|explosif|claque'),
 ('finger-control',r'finger control|doigts|rythme casse'),
 ('precision',r'precision|petits cercles'),
 ('low-ar',r'low ar|lecture lente'),
 ('alt',r'alternance|alternating|alt'),
 ('tech',r'tech|technique'),('stamina',r'streams?')]
def derive(prompt,answers=None):
    a=answers or {};t=plain(prompt)
    q=[];choices=[]
    def ask(key,title,options):
        q.append(dict(key=key,title=title,options=options))
    def positive(pattern):
        for m in re.finditer(r'\b(?:'+pattern+r')\b',t):
            if not re.search(r"(?:pas|sans|evite|aucun|aucune|zero)(?: (?:de|des|du|la|le|trop|les|d'))*\s*$",t[:m.start()]):return True
        return False
    def number(x):return float(x.replace(',','.'))
    edit=bool(re.search(r'\b(retouche|modifie|corrige|change|resserre|agrandis|raccourcis|adoucis|refais|annule|reduis|elargis|allege|revois|renforce|rends plus lisible)\b',t))
    if re.search(r'\b(fais|cree|genere|mappe)\b',t) and not re.search(r'\b(retouche|modifie|corrige)\b',t):edit=False
    if a.get('intent'):edit=a['intent']=='retouche'
    times=re.findall(r'(?<!\d)\d{1,3}:\d{2}(?:[.,]\d{1,3})?',t)
    section=re.search(r'(?:(?:premier|deuxieme|dernier|second|1er|2e) )?(?:refrain|drop|couplet|intro|pont|outro|kiai|fin)\b',t)
    area=a.get('rangeMs') or ([timestamp(x) for x in times[:2]] if len(times)>=2 else None)
    if area and not 0<=area[0]<area[1]:raise ValueError('Intervalle inversé')
    tags=[k for k,pat in MODES if positive(pat)]
    mode=a.get('mode') or next(iter(tags),None)
    if mode and mode not in TECH:raise ValueError(mode)
    level=[number(x) for x in re.findall(r'(\d+(?:[.,]\d+)?)\s*(?:★|\*|etoiles?|stars?)',t)]
    if not level:
        pair=re.search(r'(\d+(?:[.,]\d+)?)\s*(?:a|-)\s*(\d+(?:[.,]\d+)?)\s*★',t)
        if pair:level=[number(x) for x in pair.groups()]
    span=re.search(r'(\d+(?:[.,]\d+)?)\s*(?:a|-)\s*(\d+(?:[.,]\d+)?)\s*(?:★|\*|etoiles?)',t)
    if span:level=[number(x) for x in span.groups()]
    names=a.get('mappers',[])
    if 'mappers' not in a:
        with (Path(__file__).resolve().parents[1]/'research/mappers-v5.csv').open(encoding='utf8') as f:
            names=[r['creator'] for r in csv.DictReader(f) if len(r['creator'])>=4 and re.search(r"(?<!\w)"+re.escape(plain(r['creator']))+r"(?!\w)",t)]
        names=list({plain(x):x for x in reversed(names) if re.search(r'(?:style|comme|facon|mapper|inspir|a la)\b',t)}.values())
        names.sort(key=lambda x:t.index(plain(x)))
    count=re.search(r'(\d+)\s*(?:diffs?|difficultes?|versions?)\b',t)
    n=int(a.get('count') or (count[1] if count else len(names) or (len(level) if not span else 1) or 1))
    if not 1<=n<=30:raise ValueError('Nombre de diffs hors limites')
    if 'stars' in a:level=a['stars'] if isinstance(a['stars'],list) else [a['stars']]
    params={k:number(v) for k,v in re.findall(r'\b(ar|od|hp|cs)\s*[:=]?\s*(\d+(?:[.,]\d+)?)',t)}
    constraints=re.findall(r"(?:sans |pas de |evite |garde |ne touche pas (?:au |aux |a la )?)[^,.;!?]{1,60}",t)
    action=a.get('action')
    if edit:
        if not action:
            if 'annule' in t:action='annuler'
            elif 'le fond' in t and 'change' in t:action='fond'
            elif re.search('allege|trop de frappes',t):action='rythme'
            elif re.search(r'plus (?:larges?|espaces?)|elargis|agrandis',t):action='ouvrir'
            elif re.search(r'resserre|moins (?:grands?|espaces?)|trop loin|trop grands?|reduis les jumps',t):action='resserrer'
            elif re.search(r'adoucis|plus fluides?|lisse',t):action='lisser'
        if not area and not section and 'partout' not in t and action not in ('annuler','fond'):
            ask('rangeMs','Quel passage veux-tu modifier ?',['Autour du repère indiqué' if times else 'Le dernier passage discuté','Tout le morceau','Je précise les deux temps'])
        if not action:ask('action','Quel changement veux-tu sentir ?',['Moins de distance','Des gestes plus fluides','Moins de frappes','Changer le fond'])
    else:
        if not level:ask('stars','Quel niveau vises-tu ?',['4 à 5 ★','5 à 6 ★','6 à 7 ★','Adapter à ma référence'])
        if 'mode' not in a and len(set(tags))>1 and ' ou ' in t:
            ask('mode','Quel geste doit dominer ?',list(dict.fromkeys(tags)))
        elif not mode and not names:ask('mode','Quel geste doit dominer ?',['Flow et sliders','Jumps et bursts','Streams et endurance','Tech et changements de direction'])
        if span and not count and not names and 'count' not in a:
            ask('count','Combien de difficultés dans cette plage ?',['Trois','Cinq','Une seule au milieu'])
        if names and len(names)!=n:ask('mappers','Comment répartir les modèles ?',['Une diff par mapper','Mélanger leurs styles','Je précise la répartition'])
        if len(level)>1 and len(level)!=n and not span and 'stars' not in a:
            ask('stars','Quelles étoiles attribuer à chaque diff ?',['Dans l’ordre cité','Répartir progressivement'])
    if mode:
        j,s,slider,sv,turn=TECH[mode]
        choices.append(dict(mode=mode,jumpShape=j,streamShape=s,sliderShape=slider,peakSV=sv,sliderTurn=turn))
    cible=a.get('cible')
    if edit and not cible:
        focus=re.split(r"\b(?:garde|sans|ne touche|preserve|sauf)\b",t)[0]
        found=re.search(r"\b(stream|jump|slider)s?\b",focus)
        if found:cible=found[1]+'s'
    diff=re.search(r'diff\s*«\s*([^»]+?)\s*»',prompt,re.I)
    result=dict(cible=cible,diff=diff[1] if diff else None,prompt=prompt,intention='retouche' if edit else 'creation',parametres=params,contraintes=constraints,
        passage=area or (section[0] if section else None),reperes=times,action=action,modeles=names,
        pistes=list(dict.fromkeys(tags)),traduction=choices,questions=q)
    if not edit and not q:
        if len(level)==2 and n!=2:level=[round(level[0]+(level[1]-level[0])*(i/(n-1) if n>1 else .5),2) for i in range(n)]
        if len(level) not in (1,n):raise ValueError('Cibles incompatibles')
        jobs=[]
        for i in range(n):
            job=dict(name=f'Variation {i+1}',stars=level[min(i,len(level)-1)],source='mapper:'+names[i] if names else 'mode:'+mode,**params)
            if names and mode:job['mode']=mode
            jobs.append(job)
        result['proposition']=dict(diffs=jobs,prompt=prompt,contraintes=constraints,qualityTrials=5,strictReview=True)
    return result
if __name__=='__main__':
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('phrase');p.add_argument('--answers',type=Path);p.add_argument('--out',type=Path)
    a=p.parse_args();d=derive(a.phrase,json.loads(a.answers.read_text(encoding='utf8')) if a.answers else None)
    print(json.dumps(d,ensure_ascii=False,indent=2))
    if a.out:
        if 'proposition' not in d:p.error('Répondre aux questions ou utiliser le mode retouche')
        with a.out.open('x',encoding='utf8') as f:json.dump(d['proposition'],f,ensure_ascii=False,indent=2)
