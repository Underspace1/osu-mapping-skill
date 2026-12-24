"""After styles_build.py, extract consecutive turn signatures on five circles."""
import duckdb as db
import numpy as np
import gzip,csv
db.execute("set threads=2;set memory_limit='2200MB'")
db.execute("""create table keys as
with m as (select *,row_number() over(order by folder_id,osu_file) n,
count(*) over(partition by beatmap_id) copies from 'beatmaps.parquet' where mode=0)
select n,folder_id,osu_file,case when copies=1 and beatmap_id>0 then beatmap_id else -n end id from m;
create table red as select n,time t,beat_length bl from keys join 'timing_points.parquet'
using(folder_id,osu_file) where point_type='timing' and beat_length>0""")
def prev(v):return np.roll(v,1)
def process(i,writer):
    d=db.execute(f"""select n,id,t,x,y,k from 'objects3/part={i}/*.parquet'
    join keys using(n) order by n,idx""").fetchnumpy()
    n,t,c=d['n'],d['t'],d['k']==1
    a=db.execute(f"select * from red where n%32={i} order by n,t").fetchnumpy()
    ix=np.searchsorted(a['n']*1e9+a['t'],n*1e9+t+.5,side='right')-1
    bl=np.where(a['n'][ix]==n,a['bl'][ix],1)
    dt=(t-prev(t))/prev(bl)
    x,y=[np.asarray(d[f],float) for f in ('x','y')]
    u=x-prev(x); v=y-prev(y)
    angle=np.degrees(np.arctan2(u*prev(v)-v*prev(u),u*prev(u)+v*prev(v)))
    size=np.hypot(u,v)
    for div,tol in [(2,.035),(4,.025)]:
        ok=c&prev(c)&(n==prev(n))&(abs(dt-1/div)<tol)&(size>5)
        end=ok&prev(ok)&np.roll(ok,2)&np.roll(ok,3)
        at=np.flatnonzero(end)
        if not len(at):continue
        bins=np.digitize(abs(angle),[25,65,105,143])
        sign=angle>=0
        code=(bins[at-2]*100+bins[at-1]*10+bins[at])*4+(sign[at-2]!=sign[at-1])*2+(sign[at-1]!=sign[at])
        group=n[at]*2048+code
        unique,first,num=np.unique(group,return_index=True,return_counts=True)
        pos=np.lexsort((first,-num,unique//2048))
        g=unique[pos]//2048
        rank=np.arange(len(g))-np.maximum.accumulate(np.where(g!=prev(g),np.arange(len(g)),0))
        for j in pos[rank<3]:
            p=at[first[j]]
            value=int(unique[j]%2048)
            writer.writerow([d['id'][p],div,f'{value//4:03}',value%4,num[j],int(t[p-4])])
with gzip.open('gestures.csv.gz','wt',newline='') as f:
    writer=csv.writer(f)
    for i in range(32):
        process(i,writer)
        print(i,flush=True)
