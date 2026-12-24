"""Reprendre les partitions V3 et V4 après endurance_build.py."""
import duckdb as d
from pathlib import Path
out=Path(__file__).resolve().parent
d.execute("set threads=2;set memory_limit='2200MB'")
d.execute("""
create table maps as
with m as (select *,row_number() over(order by folder_id,osu_file) n,
count(*) over(partition by beatmap_id) copies from 'beatmaps.parquet' where mode=0)
select n,folder_id,osu_file,creator,artist,title,version,approach_rate ar,circle_size cs,overall_difficulty od,hp_drain_rate hp,
case when copies=1 and beatmap_id>0 then beatmap_id else -n end id from m;
create table short as select id,folder_id setid,creator,artist,title,version,round(ar,2) ar,round(cs,2) cs,f.* exclude(n,nt)
from maps join 'f*.parquet' f using(n)
where hits between 30 and 99 and nt>0 and bpm between 40 and 400
""")
d.execute("create table extra as select * from read_csv_auto(?)",[str(out/'nouveautes.csv')])
d.execute("""delete from short where id in (select id from extra) or
(setid,title,version) in (select setid::varchar,title,version from extra)""")
d.execute("COPY (select * from short order by id) to ? (format csv,header,compression gzip)",[str(out/'courtes.csv.gz')])
d.execute("""copy (select id,round(od,2) od,round(hp,2) hp,f.* exclude(n)
 from maps join 'v4_*.parquet' f using(n) semi join short using(id) order by id)
 to ? (format csv,header,compression gzip)""",[str(out/'charge-courtes.csv.gz')])
print(d.sql("select count(*),sum(hits),count(distinct setid),median(ar),count(*) filter(ar>=9),count(distinct creator) from short").fetchall())
