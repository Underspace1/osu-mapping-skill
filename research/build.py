"""Rebuild empirical atlas. Run from a scratch directory with the three Parquets."""
from pathlib import Path
import pandas as pd
import duckdb
import numpy as np

db=duckdb.connect()
db.execute("set threads=2; set memory_limit='3500MB'; set preserve_insertion_order=false")
db.execute("""
create table maps as
with timing as (
 select folder_id,osu_file,min(time) as origin,min(beat_length) as bl
 from 'timing_points.parquet' where point_type='timing' group by all
 having max(beat_length)-min(beat_length)<0.1 and min(beat_length) between 180 and 1200
)
select beatmap_id::int id, folder_id,osu_file, audio_file, title,artist,creator,version,
       approach_rate ar,circle_size cs,origin,bl,hash(folder_id)%24 part
from 'beatmaps.parquet' join timing using(folder_id,osu_file)
where mode=0 and beatmap_id>0
qualify count(*) over(partition by beatmap_id)=1
""")
if not Path('parts').exists():
    db.execute("""copy (
    select id,part,start_time t,pos_x::smallint x,pos_y::smallint y,
    case object_type when 'circle' then 1 when 'slider' then 2 else 0 end::tinyint kind,
    "index" idx
    from 'hit_objects.parquet' join maps using(folder_id,osu_file)
    ) to 'parts' (format parquet, partition_by(part))""")

def prev(v):
    return np.roll(v,1)

def process(n):
    q=f"""select h.id,t,x,y,kind,bl,origin from 'parts/part={n}/*.parquet' h
    join maps m using(id) order by h.id,idx"""
    d=db.execute(q).fetchnumpy()
    ids=d['id']
    t=d['t']
    c=d['kind']==1
    s=d['kind']==2
    bl=d['bl']
    x=np.asarray(d['x'],dtype=float)
    y=np.asarray(d['y'],dtype=float)
    same=ids==prev(ids)
    steps=(t-prev(t))/bl
    dx=x-prev(x)
    dy=y-prev(y)
    dist=np.hypot(dx,dy)
    cc=c & prev(c) & same
    fast=cc & (abs(steps-.25)<.025)
    half=cc & (abs(steps-.5)<.035)
    turn=np.degrees(np.arctan2(abs(dx*prev(dy)-dy*prev(dx)),dx*prev(dx)+dy*prev(dy)))
    continuous=fast & prev(fast) & (dist>5) & (prev(dist)>5)
    ii=np.arange(len(t))
    run=ii-np.maximum.accumulate(np.where(fast,0,ii))+1
    w=np.floor((t-d['origin']+3)/(8*bl)).astype('int32')
    ix=np.flatnonzero(~same | (w!=prev(w)))
    def sums(v):
        return np.add.reduceat(v,ix).astype('int32')
    def avg(v,mask):
        return np.round(sums(np.where(mask,v,0.0)*100)/100/np.maximum(sums(mask),1),2)
    mid=ids[ix]
    win=w[ix]
    taps=sums(c|s)
    sliders=sums(s)
    nfast=sums(fast)
    nhalf=sums(half)
    gap4=avg(dist,fast)
    gap2=avg(dist,half)
    bends=sums(continuous)
    bend=avg(turn,continuous)
    peak=np.maximum.reduceat(run,ix).astype('int32')
    at=t[ix].astype('int32')
    frame=pd.DataFrame(dict(id=mid,w=win,taps=taps,sliders=sliders,nfast=nfast,
                            nhalf=nhalf,gap4=gap4,gap2=gap2,bends=bends,bend=bend,
                            peak=peak,stamp=at))
    db.execute(f"copy frame to 'tmpwin/{n}.parquet' (format parquet)")

Path('tmpwin').mkdir(exist_ok=True)
for i in range(24):
    if not Path(f'tmpwin/{i}.parquet').exists():
        process(i)
        print(i,flush=True)
db.execute("create view win as select * from 'tmpwin/*.parquet'")
db.execute("""
create table stats as
select id,sum(taps)::int hits,sum(sliders)::int sliders, max(peak) peak,
       sum(nfast)::int q,sum(nhalf)::int h,
       round(sum(gap4*nfast)/nullif(sum(nfast),0),1) gap4,
       round(sum(gap2*nhalf)/nullif(sum(nhalf),0),1) gap2,
       round(sum(bend*bends)/nullif(sum(bends),0),1) turn,
       round(avg(taps),1) active, max(taps) busiest,
       arg_max(stamp,peak*1000+taps order by stamp) example
from win group by id having sum(taps)>=100;
copy (select id,folder_id as setid,title,artist,creator,version, round(60000/bl,2) bpm,round(ar,2) ar,
round(cs,2) cs,stats.* exclude(id) from maps join stats using(id) order by id)
to 'atlas.csv.gz' (format csv,header,compression gzip);
create table pairs as
with ranked as (
 select id,folder_id,origin,bl,audio_file,hits,
 row_number() over(partition by folder_id,audio_file,origin,bl order by hits,id) rn,
 count(*) over(partition by folder_id,audio_file,origin,bl) cnt
 from maps join stats using(id)
)
select a.id lo,b.id hi,a.origin,a.bl
from ranked a join ranked b using(folder_id,audio_file,origin,bl)
where a.rn=1 and b.rn=b.cnt and b.hits>a.hits*1.25;
copy (
select lo,hi,b.w,round(origin+8*b.w*bl)::bigint ms,round(60000/bl,2) bpm,
a.taps light,a.sliders ls,b.taps dense,b.sliders ds,b.peak,
b.nfast,b.gap4,b.bend,b.nhalf,b.gap2
from (select pairs.*,a.w aw,a.taps,a.sliders from pairs join win a on a.id=lo where a.taps>=1 offset 0) a join win b on b.id=a.hi and a.aw=b.w
where b.taps>=8 and a.taps>=1 order by hi,b.w)
to 'pairs.parquet' (format parquet)
""")
db.execute("""
copy (select * from 'pairs.parquet'
 qualify row_number() over(partition by hi order by nfast desc,dense-light desc,w)=1
 order by hi) to 'contrastes.csv.gz' (format csv,header,compression gzip)
""")
def table(query):
    cur=db.execute(query)
    print('| '+' | '.join(k[0] for k in cur.description)+' |')
    print('|'+'---|'*len(cur.description))
    for row in cur.fetchall():
        print('| '+' | '.join(str(x) for x in row)+' |')
    print()

print('# Mesures du corpus osu!standard\n')
table("""select count(*) diffs,count(distinct folder_id) dossiers,count(distinct creator) createurs,
sum(hits) appuis,sum(sliders) sliders,sum(q) intervalles_¼,sum(h) intervalles_½
from stats join maps using(id)""")
print('## Médianes par AR déclaré, sans mods\n')
table("""select case when ar<7 then 'A <7' when ar<9 then 'B [7,9[' when ar<9.5 then 'C [9,9.5[' else 'D ≥9.5' end groupe,
count(*) diffs,round(median(active),1) appuis_actifs,round(100*median(sliders/hits),1) pct_sliders,
median(peak) chaine_max,median(gap4) filter(q>=30) distance_¼,median(gap2) filter(h>=30) distance_½,
round(100*avg((peak>=17)::int),1) pct_17plus
from stats join maps using(id) where ar between 0 and 10 group by 1 order by 1""")
print('## Même diff, fenêtres basses et hautes en nombre de têtes\n')
table("""with cut as (
select id,quantile_disc(taps,.25) l,quantile_disc(taps,.75) h from win join stats using(id)
where taps>=2 group by id having count(*)>=12 and h>=l+4),
z as (select id,avg(sliders/taps) filter(taps<=l) a,avg(sliders/taps) filter(taps>=h) b
from win join cut using(id) where taps>=2 group by id)
select count(*) diffs,round(100*median(a),1) pct_sliders_bas,round(100*median(b),1) pct_sliders_haut,
round(100*avg((a>b)::int),1) pct_diffs_plus_de_sliders_en_bas from z""")
print('## Même passage entre deux difficultés\n')
table("""select case when nfast>=12 then 'A ≥12 intervalles rapides' when nhalf>=8 then 'B ≥8 demi-temps hors A'
when ds>=dense*.5 then 'C ≥50% sliders hors A B' else 'D autres' end famille,
count(*) fenetres,count(distinct hi) paires,median(dense) dense_med,median(light) legere_med,
round(median(light/dense)*100,1) conservation_pct,
round(100*median(ds/dense),1) sliders_dense_pct,round(100*median(ls/light),1) sliders_legere_pct
from 'pairs.parquet' group by 1 order by 1""")
table("""select count(*) fenetres,count(distinct hi) paires, count(distinct folder_id) dossiers
from 'pairs.parquet' p join maps m on p.hi=m.id""")
