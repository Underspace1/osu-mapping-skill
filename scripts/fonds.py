"""Recherche explicite par mots-clés uniquement. Aucune transmission des maps."""
import argparse,html,json,re,ssl,urllib.request,urllib.parse,shutil
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path
from PIL import Image,ImageOps

def read(url,limit=12000000):
    u=urllib.parse.urlsplit(url)
    if u.scheme!='https' or u.hostname not in ('images-api.nasa.gov','images-assets.nasa.gov','openaccess-api.clevelandart.org','openaccess-cdn.clevelandart.org','wallhaven.cc','w.wallhaven.cc','th.wallhaven.cc','upload.wikimedia.org','commons.wikimedia.org'):
        raise ValueError('Hôte hors catalogue')
    req=urllib.request.Request(url,headers={'User-Agent':'CadenceOsu/1.0 (desktop wallpaper picker)'})
    with urllib.request.urlopen(req,timeout=12) as res:
        data=res.read(limit+1)
        if len(data)>limit:raise ValueError('Fichier trop lourd')
        return data

def api(host,**params):
    return json.loads(read(host+'?'+urllib.parse.urlencode(params)))

def item(title,source,url,page,rights,author='',preview=None):
    return dict(title=title,source=source,image=url,page=page,rights=rights,author=author,preview=preview or url)

def remote(src,q):
    if src=='nasa':
        for x in api('https://images-api.nasa.gov/search',q=q,media_type='image',page_size=12)['collection']['items']:
            d=x['data'][0];i=d['nasa_id']
            if not x.get('links'):continue
            yield item(d['title'],src,'https://images-assets.nasa.gov/image/'+i+'/'+i+'~large.jpg','https://images.nasa.gov/details/'+i,'Vérifier crédits et règles NASA',d.get('photographer') or d.get('center','NASA'),x['links'][0]['href'].replace('http://','https://'))
    if src=='cleveland':
        for d in api('https://openaccess-api.clevelandart.org/api/artworks/',q=q,has_image=1,cc0=1,limit=40)['data']:
            p=(d.get('images') or {}).get('web')
            if not p or d.get('share_license_status')!='CC0' or int(p['width'])<1.22*int(p['height']):continue
            yield item(d['title'],src,p['url'],d['url'],'CC0',', '.join(a.get('description','') for a in d.get('creators',[])))
    if src=='wallhaven':
        for d in api('https://wallhaven.cc/api/v1/search',q=q,purity=100,ratios='16x9')['data']:
            if d.get('purity')=='sfw':
                yield item(d['id'],src,d['path'],d['url'],'Droits à vérifier avant diffusion',preview=d['thumbs']['large'])
    if src=='commons':
        data=api('https://commons.wikimedia.org/w/api.php',action='query',generator='search',gsrsearch='filetype:bitmap '+q,gsrnamespace=6,gsrlimit=8,prop='imageinfo',iiprop='url|extmetadata|size',format='json')
        if 'error' in data:raise ValueError(data['error']['code'])
        for d in data.get('query',{}).get('pages',{}).values():
            p=d['imageinfo'][0]
            if p['width']<p['height']*1.2 or p['size']>12000000:continue
            def prop(k):return html.unescape(re.sub('<[^>]+>','',p['extmetadata'].get(k,{}).get('value',''))).strip()
            yield item(d['title'],src,p['url'],p['descriptionurl'],prop('LicenseShortName') or 'Licence inconnue',prop('Artist')[:180])

def local(folder):
    for p in sorted(folder.iterdir()):
        if p.suffix.lower() in ('.jpg','.jpeg','.png','.webp') and p.is_file():
            yield item(p.stem,'local',str(p.resolve()),p.resolve().as_uri(),'Vérifier les droits du fichier local')

def fetch(d,out,thumb=False):
    import io
    if d['source']=='local':f=Path(d['image'])
    else:
        try:data=read(d['preview' if thumb else 'image'],24000000)
        except Exception:
            if thumb or d['source']!='nasa':raise
            data=read(d['preview'])
        f=io.BytesIO(data)
    with Image.open(f) as im:
        if im.width*im.height>40000000:raise ValueError('Dimensions excessives')
        im=ImageOps.exif_transpose(im).convert('RGB')
        im.thumbnail((380,230) if thumb else (1920,1080),Image.Resampling.LANCZOS)
        im.save(out,quality=85 if thumb else 91,optimize=True)
        return im.size

def search(q,out,sources,folder=None,n=3):
    out.mkdir(parents=True,exist_ok=False)
    def collect(src):
        try:return list(local(folder) if src=='local' else remote(src,q))[:n*2]
        except Exception as e:print(src,str(e));return []
    results=[];cards=[]
    with ThreadPoolExecutor(4) as pool:
        groups=list(pool.map(collect,sources))
        for group in groups:
            success=0
            def preview(d):
                tmp=out/('tmp-'+str(id(d))+'.jpg')
                try:fetch(d,tmp,True);return tmp
                except Exception as e:print(d['source'],str(e));return None
            for d,path in zip(group,pool.map(preview,group)):
                if not path:continue
                if success>=n:
                    path.unlink();continue
                results.append(d);idx=len(results);success+=1
                path.rename(out/f'{idx}.jpg')
                safe={k:html.escape(v or '',quote=True) for k,v in d.items()}
                link=safe['page'] if safe['page'].startswith(('https://','file:///')) else '#'
                cards.append(f"""<article><img src="{idx}.jpg" alt=""><b>{idx} · {safe['title']}</b><p>{safe['author']}</p><small>{safe['rights']}</small><p><a href="{link}">{safe['source']} ↗</a></p></article>""")
    (out/'choix.json').write_text(json.dumps(results,ensure_ascii=False,indent=2),encoding='utf8')
    (out/'index.html').write_text("""<!doctype html><meta charset=utf-8><meta name=viewport content="width=device-width,initial-scale=1"><title>Cadence · Fonds</title><style>body{background:#12141d;color:#eef;font:16px system-ui;margin:4%}main{display:grid;grid-template-columns:repeat(auto-fit,minmax(265px,1fr));gap:18px}article{padding:16px;background:#202333;border-radius:14px;overflow-wrap:anywhere}img{width:100%;height:185px;object-fit:contain;display:block;margin-bottom:12px}a{color:#cafe84}small{color:#cec0ff}</style><h1>Choisis un fond</h1><p>Indique le numéro de ton choix ou conserve le fond d’origine.</p><main>"""+''.join(cards)+'</main>',encoding='utf8')
    if not results:raise ValueError('Aucun aperçu disponible. Essayer un autre terme ou un dossier local.')
    print(len(results),'aperçus')
def pick(folder,num):
    records=json.loads((folder/'choix.json').read_text(encoding='utf8'))
    if not 1<=num<=len(records):raise ValueError('Numéro absent')
    d=records[num-1];dest=folder/f'fond-{num}.jpg'
    if dest.exists():raise FileExistsError(dest)
    size=fetch(d,dest)
    dest.with_suffix('.txt').write_text('\n'.join(d[k] for k in ('title','author','source','page','rights'))+'\nConversion JPEG et redimensionnement éventuel.',encoding='utf8')
    print(dest.resolve(),size)
if __name__=='__main__':
    p=argparse.ArgumentParser(description=__doc__);sub=p.add_subparsers(dest='cmd',required=True)
    s=sub.add_parser('search');s.add_argument('out',type=Path);s.add_argument('--query');s.add_argument('--local',type=Path);s.add_argument('--sources',nargs='+',choices=['commons','nasa','cleveland','wallhaven']);s.add_argument('-n',type=int,default=3)
    s=sub.add_parser('pick');s.add_argument('folder',type=Path);s.add_argument('num',type=int)
    a=p.parse_args()
    if a.cmd=='pick':pick(a.folder,a.num)
    else:
        if not (a.query or a.local):p.error('Préciser --query ou --local')
        sources=(a.sources or ['commons','nasa','cleveland','wallhaven']) if a.query else []
        search(a.query,a.out,sources+(['local'] if a.local else []),a.local,max(1,min(10,a.n)))
