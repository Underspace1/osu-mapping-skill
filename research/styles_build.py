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
select n,folder_id,osu_file,creator,artist,title,version,approach_rate ar,circle_size cs,
case when copies=1 and beatmap_id>0 then beatmap_id else -n end id,
n%32 part from m;
copy (select n,part,"index" idx,start_time t,pos_x x,pos_y y,
case object_type when 'circle' then 1 when 'slider' then 2 else 0 end::tinyint k,
slides rep,length len,new_combo nc
from 'hit_objects.parquet' join maps using(folder_id,osu_file))
to 'objects3' (format parquet, partition_by(part));
create table tp as select n,part,time t,beat_length bl,slider_velocity sv
from 'timing_points.parquet' join maps using(folder_id,osu_file)
where point_type in ('timing','difficulty')
""")
def process(i):
    d=db.execute(f"""select * from 'objects3/part={i}/*.parquet' order by n,idx""").fetchnumpy()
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
    frame=pd.DataFrame(dict(n=n[ix],hits=total(c|s),bpm=mean(60000/np.maximum(bl,1),bl>0),
        sliders=mean(s,c|s),repeat=mean(d['rep']>0,s),length=mean(d['len'],s),
        speed=mean(sv,s),svdev=mean(abs(sv-1),s),combo=mean(d['nc'],c|s),
        quarter=mean(q,c|s),half=mean(h,c|s),peak=np.maximum.reduceat(run,ix),
        gap4=mean(dist,q),gap2=mean(dist,h),turn4=mean(angle,r),turn2=mean(angle,j),
        linear=mean(angle<30,j),reverse=mean(angle>145,j),wide=mean(dist>=280,h),
        nj=total(j),nr=total(r),nt=total(bl>0)))
    db.execute(f"copy frame to 'f{i}.parquet' (format parquet)")
for i in range(32):
    process(i)
    print(i,flush=True)
db.execute("""copy (select id,folder_id setid,creator,artist,title,version,round(ar,2) ar,round(cs,2) cs,
f.* exclude(n,nt) from maps join 'f*.parquet' f using(n)
where hits>=100 and nt>0 and bpm between 40 and 400 order by id)
to 'styles.csv.gz' (format csv,header,compression gzip)""")
