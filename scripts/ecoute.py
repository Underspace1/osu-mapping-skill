"""Confronter les têtes au signal local. Rapport indicatif, aucune correction automatique."""
import argparse,json,math
from pathlib import Path
import numpy as np
from atelier import decode,features,HOP,SR
from scipy.signal import find_peaks
from lecture import audit

def inspect(file,sound):
    report=audit(file)
    text=Path(file).read_text(encoding='utf-8-sig',errors='replace')
    notes=[]
    for line in text.split('[HitObjects]')[1].split('[')[0].splitlines():
        if line.strip() and not line.startswith('//'):
            f=line.split(',');notes.append((int(f[2]),int(f[3])))
    y=decode(sound)
    energy=features(y)
    amp=10*np.log10(energy[:,0]+1e-12)
    flux=energy[:,1:].sum(axis=1)
    attacks=find_peaks(flux,prominence=max(1e-6,np.percentile(flux,95)*.25),distance=6)[0]*HOP*1000/SR
    times=np.array([t for t,k in notes if k&3],dtype=float)
    circles=np.array([t for t,k in notes if k&1],dtype=float)
    if not len(times):raise ValueError('Aucune tête de cercle ou de slider')
    def support(ts):
        if not len(attacks):return np.zeros_like(ts,dtype=bool)
        i=attacks.searchsorted(ts)
        return np.minimum(abs(ts-attacks[np.maximum(0,i-1)]),abs(ts-attacks[np.minimum(i,len(attacks)-1)]))<=36
    alerts=[]
    def warn(t,kind,reason):
        alerts.append(dict(ms=int(t),type=kind,conseil=reason))
    if times[-1]>len(y)*1000/SR+100:warn(times[-1],'fin audio','Vérifier la version du fichier et le dernier objet.')
    peak=np.percentile(amp,95)
    def count(a,x,z):return int(a.searchsorted(z)-a.searchsorted(x))
    last=-9999
    for start in range(0,int(times[-1])+1,500):
        stop=start+1500
        if start-last<1500:continue
        n=count(times,start,stop)
        if n<4:continue
        v=amp[round(start*SR/(1000*HOP)):round(stop*SR/(1000*HOP))]
        if len(v)<4:continue
        if np.percentile(v,90)<max(-75,peak-33):
            warn(start,'silence chargé',f'{n} appuis en 1,5 s. Vérifier la coupure et retirer le remplissage.')
            last=start;continue
        if start>=1500 and n>=max(6,count(times,start-1500,start)):
            pre=amp[round((start-1500)*SR/(1000*HOP)):round(start*SR/(1000*HOP))]
            if len(pre) and np.median(v)<np.median(pre)-10:
                warn(start,'retrait sonore','La densité se maintient malgré une baisse supérieure à 10 dB. Écouter la couche encore active.')
                last=start
    # Une chaîne de 1/4 musicalement soutenue reste légitime.
    aligned=support(times)
    for start in range(0,len(times)-15,16):
        t=times[start:start+16];n=count(circles,t[0],t[-1]+1)
        if n==16 and np.std(np.diff(t))<3 and aligned[start:start+16].mean()<.38:
            warn(t[0],'pulsation peu soutenue','16 cercles réguliers avec peu de pics proches. Vérifier la mélodie et les subdivisions à l’oreille.')
    return dict(title=report['title'],toleranceMs=36,heads=len(times),nearAttackPct=round(100*aligned.mean(),1),
                durationMs=round(len(y)*1000/SR),alerts=sorted(alerts,key=lambda a:a['ms']))
if __name__=='__main__':
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('map',type=Path);p.add_argument('audio',type=Path)
    a=p.parse_args();print(json.dumps(inspect(a.map,a.audio),ensure_ascii=False,indent=2))
