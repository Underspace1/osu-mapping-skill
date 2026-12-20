"""Créer une fiche de retour locale et autonome. Contient une copie du son."""
import argparse,base64,json
from pathlib import Path
from brief import timestamp
def make(audio,out,diff,start,end):
    if not 0<=start<end:raise ValueError('Temps invalides')
    mime={'.mp3':'mpeg','.wav':'wav','.ogg':'ogg','.flac':'flac','.m4a':'mp4'}[audio.suffix.lower()]
    if audio.stat().st_size>50000000:raise ValueError('Utiliser la fiche vide et charger le son en local.')
    text=Path(__file__).with_name('retour.html').read_text(encoding='utf8')
    data=json.dumps([audio.name,diff,start/1000,end/1000]).replace('<','\\u003c')
    js="""let [name6,diff6,start6,end6]=%s;
if(/stream/i.test(diff6))el('part').value='les streams';el('track').textContent=name6;el('diff').value=diff6;el('start').value=fmt(start6);el('end').value=fmt(end6);
sound.src="data:audio/%s;base64,%s";sound.addEventListener('loadedmetadata',()=>{sound.currentTime=start6},{once:true});"""%(data,mime,base64.b64encode(audio.read_bytes()).decode())
    with out.open('x',encoding='utf8') as f:f.write(text.replace('/*SESSION*/',js))
if __name__=='__main__':
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('audio',type=Path);p.add_argument('out',type=Path);p.add_argument('--diff',default='');p.add_argument('--de',type=timestamp,default=0);p.add_argument('--a',type=timestamp,required=True)
    a=p.parse_args();make(a.audio,a.out,a.diff,a.de,a.a)
