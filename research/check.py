"""Audit a downloaded osu!standard text file on a constant grid. Times in ms."""
import math,sys,statistics
from pathlib import Path
bpm,start,end=map(float,sys.argv[1:4])
for path in sys.argv[4:]:
    text=Path(path).read_text(encoding="utf-8-sig")
    obj=[tuple(map(int,l.split(',')[:4])) for l in text.split('[HitObjects]')[1].splitlines() if l and l[0].isdigit()]
    groups=[]
    for o in obj:
        if not o[3]&1:
            continue
        if not groups or not 0.225<(o[2]-groups[-1][-1][2])*bpm/60000<0.275:
            groups.append([])
        groups[-1].append(o)
    group=max(groups,key=len)
    i=obj.index(group[0])
    j=obj.index(group[-1])
    win=[o for o in obj if start<=o[2]<end]
    def distance(a,b):
        return round(math.dist(a[:2],b[:2]),1)
    print(path,'heads',sum(bool(o[3]&3) for o in obj),'peak',len(group),group[0][2],group[-1][2])
    print('window',len(win),'sliders',sum(bool(o[3]&2) for o in win),'circles',sum(bool(o[3]&1) for o in win))
    if len(group)>1:
        print('mean spacing',round(statistics.mean(map(distance,group,group[1:])),1))
    print('edges',obj[max(0,i-1):i+2],obj[j-1:j+2])
