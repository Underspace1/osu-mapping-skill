"""Run once in a new scratch folder with V2's three Parquets."""
import duckdb as db
import numpy as np
import pandas as pd
import gzip

db.execute("set threads=2;set memory_limit='3200MB';set preserve_insertion_order=false")
db.execute("""
create table maps as
with m as (select *,row_number() over(order by folder_id,osu_file) n,
count(*) over(partition by beatmap_id) copies from 'beatmaps.parquet' where mode=0)
select n,folder_id,osu_file,creator,artist,title,version,approach_rate ar,circle_size cs,overall_difficulty od,hp_drain_rate hp,slider_multiplier sm,
case when copies=1 and beatmap_id>0 then beatmap_id else -n end id,
n%32 part from m;
create table tp as select n,part,time t,beat_length bl,slider_velocity sv
from 'timing_points.parquet' join maps using(folder_id,osu_file)
where point_type in ('timing','difficulty')
""")
def process(i):
    d=db.execute(f"""select o.*,sm from 'objects3/part={i}/*.parquet' o join maps using(n) order by n,idx""").fetchnumpy()
    n,t,k=d['n'],d['t'],d['k']
    def points(field,default):
        a=db.execute(f"select n,t,{field} v from tp where part={i} and {field}>0 order by n,t,v").fetchnumpy()
        idx=np.searchsorted(a['n']*1e9+a['t'],n*1e9+t+.5,side='right')-1
        return np.where(a['n'][idx]==n,a['v'][idx],default)
    bl=points('bl',0)
    sv=points('sv',1)
    def prev(x):return np.roll(x,1)
    first=n!=prev(n)
    ix=np.flatnonzero(first)
    def total(v):return np.add.reduceat(v,ix)
    def mean(v,mask):
        return np.round(total(np.where(mask,v,0.))/np.maximum(1,total(mask)),3)
    c=k==1
    s=k==2
    cc=c&prev(c)&~first
    delta=(t-prev(t))/np.maximum(1,prev(bl))
    q=cc&(abs(delta-.25)<.025)
    h=cc&(abs(delta-.5)<.035)
    x,y=[np.asarray(d[f],float) for f in ('x','y')]
    u=x-prev(x)
    v=y-prev(y)
    dist=np.hypot(u,v)
    angle=np.degrees(np.arctan2(abs(u*prev(v)-v*prev(u)),u*prev(u)+v*prev(v)))
    valid=(dist>5)&(prev(dist)>5)
    j=h&prev(h)&valid
    r=q&prev(q)&valid
    ar=np.arange(len(t))
    run=ar-np.maximum.accumulate(np.where(q,0,ar))+1
    # Attribution au dernier cercle de chaque chaîne.
    end=q&~np.roll(q,-1)
    burst=end&(run>=3)&(run<=5)
    jump=h&(dist>=120)
    start=ar-run+1
    bridge=burst&jump[start]&np.roll(jump,-1)
    velocity=1000*dist/np.maximum(1,t-prev(t))
    length=np.asarray(d['len'].filled(0) if hasattr(d['len'],'filled') else d['len'])
    spans=np.asarray(d['rep'].filled(0) if hasattr(d['rep'],'filled') else d['rep'])+1
    pxbeat=100*np.maximum(.1,d['sm'])*np.maximum(.1,sv)
    beats=length*spans/pxbeat
    long=s&(beats>=2-.001)
    frame=pd.DataFrame(dict(n=n[ix],spins=total(k==0),bursts=total(burst),
        bridges=total(bridge),chains6=total(end&(run>=6)&(run<=16)),
        chains17=total(end&(run>=17)),chains33=total(end&(run>=33)),
        sustained=mean(end*run*(run>=17),c|s),jumpCount=total(jump),
        jumpPxSec=mean(velocity,jump),slidersTotal=total(s),longSliders=total(long),
        sliderPxSec=mean(1000*pxbeat/np.maximum(1,bl),s)))
    db.execute(f"copy frame to 'v4_{i}.parquet' (format parquet)")
for i in range(32):
    process(i)
    print(i,flush=True)
db.execute("""copy (select id,round(od,2) od,round(hp,2) hp,f.* exclude(n) from maps
join 'v4_*.parquet' f using(n) semi join 'styles.csv.gz' using(id) order by id)
to 'endurance.csv.gz' (format csv,header,compression gzip)""")
