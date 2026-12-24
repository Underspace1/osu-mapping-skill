"""Deux études écrites à la main pour le signal de test."""
from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED
import math
root=Path(__file__).resolve().parent
with ZipFile(root/'Atelier.osz','w',ZIP_DEFLATED) as z:
    z.write(root/'atelier.wav','atelier.wav')
    for name in ['Flow','Alt']:
        lines=['osu file format v14','', '[General]','AudioFilename: atelier.wav','Mode: 0',
               'PreviewTime: 3000','','[Metadata]','Title:Six mesures','Artist:Atelier',
               'Creator:Atelier','Version:'+name,'BeatmapID:0','BeatmapSetID:-1','',
               '[Difficulty]','HPDrainRate:3','CircleSize:4','OverallDifficulty:7',
               'ApproachRate:8','SliderMultiplier:1.6','SliderTickRate:1','',
               '[TimingPoints]','1000,500,4,2,0,60,1,0','1000,-153.846153846,4,2,0,60,0,0',
               '3000,-100,4,2,0,60,0,0','','[HitObjects]',
               '100,220,1000,6,0,B|256:60|412:220,1,312']
        def hit(x,y,t,nc=False):
            lines.append(f'{round(x)},{round(y)},{t},{5 if nc else 1},0,0:0:0:0:')
        for t in (3000,11000):
            for i,(x,y) in enumerate([(380,260),(270,310),(150,270),(85,175)]):
                hit(x,y,t+500*i,i==0)
        for i in range(0,16,1 if name=='Flow' else 2):
            angle=math.pi+i*math.pi/12
            hit(256+145*math.cos(angle),192+132*math.sin(angle),5000+125*i,i==0)
        for i,(x,y) in enumerate([(329,306),(195,287),(115,171),(250,110)]):
            hit(x,y,7000+500*i,i==0)
        start=lines.index("[HitObjects]")+1
        lines[start:]=sorted(lines[start:],key=lambda row:int(row.split(",")[2]))
        z.writestr(f'Atelier - Six mesures (Atelier) [{name}].osu','\r\n'.join(lines)+'\r\n')
