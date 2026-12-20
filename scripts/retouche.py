"""Variantes locales non destructives. Garde une copie exacte pour annuler."""
import argparse,hashlib,io,json,math,re,shutil,zipfile
from bisect import bisect_right
from pathlib import Path
from statistics import median
from brief import timestamp

def digest(data):return hashlib.sha256(data).hexdigest()

def select(data,suffix,diff):
    if suffix=='.osu':return None, data
    if suffix!='.osz':raise ValueError('Entrée .osu ou .osz')
    with zipfile.ZipFile(io.BytesIO(data)) as z:
        names=z.namelist()
        if len(set(names))!=len(names) or any('..' in n.replace('\\','/').split('/') or n.startswith(('/','\\')) or ':' in n for n in names):
            raise ValueError('Chemins ambigus dans le set')
        if sum(x.file_size for x in z.infolist())>512*1024**2:raise ValueError('Set trop volumineux')
        maps=[]
        for n in names:
            if not n.lower().endswith('.osu'):continue
            raw=z.read(n);s=raw.decode('utf-8-sig')
            label=re.search(r'^Version:[ \t]*(.*)$',s,re.M)
            if label:maps.append((label[1].strip(),n,raw))
        matches=[(n,b) for k,n,b in maps if not diff or k.casefold()==diff.casefold()]
        if len(matches)!=1:raise ValueError('Choisir une seule diff avec --diff parmi '+', '.join(k for k,n,b in maps))
        return matches[0]

def transform(raw,lo,hi,action,scope,strength,label,background=None):
    text=raw.decode('utf-8-sig')
    if re.search(r'^Mode:[ \t]*[1-9]',text,re.M):raise ValueError('osu!standard uniquement')
    if not 0<=lo<hi or not 0<strength<=.45:raise ValueError('Plage ou intensité incorrecte')
    head,tail=text.split('[HitObjects]',1)
    lines=tail.splitlines(keepends=True)
    red=[]
    for l in head.split('[TimingPoints]')[1].split('[')[0].splitlines():
        if l.strip() and not l.startswith('//'):
            f=l.split(',')
            if float(f[1])>0:red.append((float(f[0]),float(f[1])))
    if not red:raise ValueError('Timing absent')
    coords=[];notes=[]
    for idx,l in enumerate(lines):
        if l.startswith('['):break
        if not re.match(r'^-?\d',l):continue
        f=l.split(',');x,y,t,k=float(f[0]),float(f[1]),int(f[2]),int(f[3])
        coords.append((x,y));notes.append((idx,t,k))
    out=coords.copy();changes=[]
    def transition(i):
        _,a,k=notes[i-1];_,b,h=notes[i]
        if not k&h&1:return None
        beat=red[max(0,bisect_right(red,(a,math.inf))-1)][1]
        dt=(b-a)/beat
        if 0<dt<=.30:return 'streams'
        if .36<=dt<=.75 and math.dist(coords[i-1],coords[i])>=75:return 'jumps'
        return None
    def dist(i,points):return math.dist(points[i-1],points[i])
    def relevant(i):return transition(i) in (('streams','jumps') if scope=='tout' else [scope])
    if action!='fond':
        for i in range(1,len(notes)-1):
            idx,t,k=notes[i]
            if not lo<=t<=hi or not k&1 or not notes[i-1][2]&notes[i+1][2]&1:continue
            if not relevant(i) or not relevant(i+1):continue
            if min(dist(i,coords),dist(i+1,coords))<6:continue
            x,y=coords[i];a,b=coords[i-1],coords[i+1]
            if action=='lisser':target=((a[0]+b[0])/2,(a[1]+b[1])/2)
            else:
                near=[coords[i]]
                for step in (1,-1):
                    for j in range(1,5):
                        u=i+step*j
                        if u<0 or u>=len(notes) or not relevant(u if step>0 else u+1):break
                        near.append(coords[u])
                target=tuple(sum(v[k] for v in near)/len(near) for k in range(2))
            factor=strength*(-1 if action=='ouvrir' else 1)
            p=(round(x+factor*(target[0]-x)),round(y+factor*(target[1]-y)))
            if not 0<=p[0]<=512 or not 0<=p[1]<=384 or p==coords[i]:continue
            # Rejeter une nouvelle collision proche sans supprimer un stack volontaire.
            if any(math.dist(p,out[j])<14 and math.dist(coords[i],coords[j])>=14
                   for j in range(max(0,i-15),min(len(notes),i+16)) if j!=i and abs(notes[j][1]-t)<900):continue
            out[i]=p;lines[idx]=f'{p[0]},{p[1]},'+lines[idx].split(',',2)[2]
            changes.append(dict(ms=t,avant=coords[i],apres=p))
        if not changes:raise ValueError("Aucune cible compatible. Vérifier la période, le type de geste ou la présence de sliders.")
    def metric(points):
        v=[dist(i,points) for i in range(1,len(notes)) if lo<=notes[i][1]<=hi and relevant(i)]
        return round(median(v),2) if v else None
    for key,value in [('Version',label),('BeatmapID','0'),('BeatmapSetID','-1')]:
        head=re.sub('^'+key+':[^\r\n]*',lambda m:key+':'+value,head,flags=re.M)
    if background:
        nl='\r\n' if '\r\n' in head else '\n'
        head=re.sub(r'^(?:0|Background),0,[^\r\n]*(?:\r?\n)?','',head,flags=re.M)
        if '[Events]' not in head:head+='[Events]'+nl
        head=head.replace('[Events]','[Events]'+nl+'0,0,"'+background+'",0,0',1)
    result=(head+'[HitObjects]'+''.join(lines)).encode()
    return result,dict(action=action,cible=scope,plageMs=[lo,hi],intensite=strength,modifies=len(changes),
                       medianeAvant=metric(coords),medianeApres=metric(out),changements=changes)

def write_revision(file,folder,diff,lo,hi,action,scope,strength,background):
    data=file.read_bytes();suffix=file.suffix.lower()
    name,raw=select(data,suffix,diff)
    version=re.search(r'^Version:[ \t]*(.*)$',raw.decode('utf-8-sig'),re.M)[1].strip()
    if action=='fond' and not background:raise ValueError('Fournir --fond')
    bg=None
    if background:
        if background.suffix.lower() not in ('.jpg','.jpeg','.png'):raise ValueError('Utiliser JPEG ou PNG')
        bg='fond-'+digest(background.read_bytes())[:12]+background.suffix.lower()
    folder.mkdir(parents=True,exist_ok=False)
    archive=folder/('original'+suffix);archive.write_bytes(data)
    for tag,power in ([('A',strength)] if action=='fond' else [('A',strength),('B',strength/2)]):
        label=f'{version} · {tag} {action}'
        edit,report=transform(raw,lo,hi,action,scope,power,label,bg)
        target=folder/(tag+suffix)
        if name:
            with zipfile.ZipFile(io.BytesIO(data)) as z,zipfile.ZipFile(target,'x',zipfile.ZIP_DEFLATED) as out:
                for n in z.namelist():
                    if n!=bg:out.writestr(n,edit if n==name else z.read(n))
                if bg:out.write(background,bg)
        else:
            target.write_bytes(edit)
            if bg:shutil.copyfile(background,folder/bg)
        report.update(source=file.name,diff=version,original=digest(data),revision=digest(target.read_bytes()),fond=bg)
        (folder/(tag+'.json')).write_text(json.dumps(report,indent=2,ensure_ascii=False),encoding='utf8')
        print(tag,report['modifies'],'cercles, médiane',report['medianeAvant'],'→',report['medianeApres'])
if __name__=='__main__':
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('file',type=Path);p.add_argument('out',type=Path);p.add_argument('--diff')
    p.add_argument('--de',type=timestamp,default=0);p.add_argument('--a',type=timestamp,default=86400000)
    p.add_argument('--action',required=True,choices=['resserrer','ouvrir','lisser','fond']);p.add_argument('--cible',choices=['jumps','streams','tout'],default='tout')
    p.add_argument('--force',type=float,default=.2);p.add_argument('--fond',type=Path)
    a=p.parse_args();write_revision(a.file,a.out,a.diff,a.de,a.a,a.action,a.cible,a.force,a.fond)
