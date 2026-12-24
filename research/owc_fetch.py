"""Depuis un répertoire de travail vide. Lecture publique de textes .osu uniquement."""
import re,subprocess,json,time
from pathlib import Path
from concurrent.futures import ThreadPoolExecutor

def get(url,p):
    if p.exists():return
    time.sleep(.18)
    data=subprocess.run(['curl','-fsSL','--max-time','12',url],capture_output=True).stdout
    if data and (p.suffix=='.md' or b'[HitObjects]' in data):p.write_bytes(data)
def run():
    pools={}
    for y in range(2019,2027):
        p=Path(f'{y}.md')
        get(f'https://raw.githubusercontent.com/ppy/osu-wiki/master/wiki/Tournaments/OWC/{y}/en.md',p)
        stage=mod=''
        for line in p.read_text().splitlines():
            if line.startswith('### '):stage=line[4:]
            if line.startswith('- '):mod=line[2:].replace(' ','')
            m=re.search(r'beatmapsets/(\d+)#osu/(\d+)',line)
            if m and mod in ('NoMod','Hidden','HardRock','DoubleTime','FreeMod','Tiebreaker'):
                sid,key=m.groups()
                pools.setdefault(key,[]).append([y,stage,mod,sid])
    Path('pools.json').write_text(json.dumps(pools))
    def download(k):get('https://osu.ppy.sh/osu/'+k,Path(k+'.osu'))
    with ThreadPoolExecutor(4) as t:list(t.map(download,pools))
if __name__=='__main__':run()
