"""Storyboard autonome pour une diff locale et son audio, sans ressource externe."""
from pathlib import Path
import argparse,zipfile,io,re
from PIL import Image,ImageDraw
from lecture import audit

def make(file,out):
    data=audit(file)
    text=file.read_text(encoding='utf-8-sig')
    sound=re.search(r'^AudioFilename:[ \t]*(.+)$',text,re.M).group(1).strip()
    if '/' in sound or '\\' in sound or ':' in sound or sound in ('.','..'):raise ValueError('Placer le son à côté du .osu')
    if not (file.parent/sound).is_file():raise FileNotFoundError(sound)
    lines=text.split('[TimingPoints]')[1].split('[')[0].splitlines()
    reds=[(float(f[0]),float(f[1])) for f in (l.split(',') for l in lines) if len(f)>1 and f[0].strip().lstrip('-').replace('.','').isdigit() and float(f[1])>0]
    ts=[int(l.split(',')[2]) for l in text.split('[HitObjects]')[1].splitlines() if re.match(r'^-?\d+,',l)]
    end=max(ts[-1],max((s['ms']+s['duration'] for s in data['spinners']),default=0))+1800
    png=Image.new('RGBA',(128,128));draw=ImageDraw.Draw(png)
    draw.ellipse((4,4,123,123),outline='white',width=3)
    draw.arc((12,12,115,115),start=40,end=185,fill='white',width=5)
    buf=io.BytesIO();png.save(buf,'PNG')
    events=['[Events]','//Background and Video events','//Storyboard Layer 0 (Background)']
    for i,(x,y) in enumerate([(-40,80),(665,375),(645,65),(-20,405)]):
        events.extend([f'Sprite,Background,Centre,"orbit.png",{x},{y}',f' F,0,0,700,0,0.28',f' F,0,{end-650},{end},0.28,0',f' R,0,0,{end},0,{(-1)**i*round(end/4700,3)}',
            ' C,0,0,,118,182,251' if i%2 else ' C,0,0,,181,153,247'])
        for j,(a,b) in enumerate(reds):
            stop=reds[j+1][0] if j+1<len(reds) else end
            t=a
            while t<stop-20:
                if t>=0:events.append(f' S,2,{round(t)},{round(min(t+b*2,stop))},{1.35+.2*i},{1.08+.2*i}')
                t+=4*b
    for s in data['spinners']:
        a=s['ms'];b=a+s['duration']
        events.extend(['Sprite,Background,Centre,"orbit.png",320,240',f' F,0,{a},{b},0.18,0',f' S,0,{a},{b},1.6,4',f' R,0,{a},{b},0,3.14'])
    events+=['//Storyboard Layer 1 (Fail)','//Storyboard Layer 2 (Pass)','//Storyboard Layer 3 (Foreground)']
    for x in (4,636):
        events.extend([f'Sprite,Foreground,Centre,"orbit.png",{x},240',' C,0,0,,181,237,182',f' T,HitSoundFinish,0,{end}','  F,0,0,380,0.35,0','  S,2,0,380,0.4,1.3'])
    events+=['//Storyboard Sound Samples']
    name=re.sub(r'[\\/:*?"<>|\r\n]','_',f"{data['artist']} - {data['title']} ({data['creator']})")
    out.mkdir(parents=True,exist_ok=False)
    path=out/(name+'.osb');path.write_bytes(('\r\n'.join(events)+'\r\n').encode())
    (out/'orbit.png').write_bytes(buf.getvalue())
    with zipfile.ZipFile(out/'Storyboard.osz','x',zipfile.ZIP_DEFLATED) as z:
        for f in (file,file.parent/sound,path,out/'orbit.png'):z.write(f,f.name)
if __name__=='__main__':
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('file',type=Path);p.add_argument('out',type=Path)
    a=p.parse_args();make(a.file,a.out)
