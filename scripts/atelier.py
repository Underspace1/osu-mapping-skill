"""Atelier osu!standard. Grille 4/4 constante déjà vérifiée."""
import argparse
import json
from pathlib import Path
import subprocess
import numpy as np
from scipy.signal import find_peaks

SR = 22050
HOP = 110

def decode(path):
    raw = subprocess.check_output(["ffmpeg", "-v", "error", "-i", str(path),
                                   "-ac", "1", "-ar", str(SR), "-f", "f32le", "-"])
    return np.frombuffer(raw, "<f4")

def features(y):
    frames = np.lib.stride_tricks.sliding_window_view(np.pad(y, 512), 1024)[::HOP]
    # FFT par blocs pour borner la mémoire sur les morceaux longs.
    prev = np.zeros(513)
    rows = []
    for i in range(0, len(frames), 512):
        f = frames[i:i+512]
        mag = abs(np.fft.rfft(f * np.hanning(1024)))
        flux = np.maximum(0, np.diff(mag, axis=0, prepend=prev[None]))
        prev = mag[-1]
        rows.append(np.column_stack([np.mean(f*f, axis=1), flux[:,2:10].sum(1),
                                     flux[:,10:140].sum(1), flux[:,140:].sum(1)]))
    return np.vstack(rows)

def longest(grid):
    return max(map(len, grid.split('.')))

def analyse(y, bpm, offset):
    step = 15/bpm
    count = int((len(y)/SR-offset/1000+1e-6)/(16*step))
    if count < 1:
        raise ValueError("Aucune mesure complète")
    f = features(y)
    t = np.arange(len(f))*HOP/SR
    pos = (t-offset/1000)/step
    flux = f[:,1:].sum(1)
    floor = max(1e-6, np.percentile(flux, 95)*.32, flux.max()*.035)
    peaks = find_peaks(flux, height=floor, prominence=floor*.65,
                       distance=max(1,int(.52*step*SR/HOP)))[0]
    bars = []
    for m in range(count):
        a = 16*m
        lo, hi = np.searchsorted(pos,[a,a+16])
        block = f[lo:hi]
        p = peaks[(pos[peaks]>=a-.5)&(pos[peaks]<a+15.5)]
        grid = ['.']*16
        off = []
        for j in p:
            k = round(pos[j]-a)
            if abs(pos[j]-a-k) <= .29:
                grid[k]='x'
            else:
                off.append(round(t[j]*1000))
        bands = block[:,1:].sum(0)
        samples = y[round((offset/1000+a*step)*SR):round((offset/1000+(a+16)*step)*SR)]
        power = block[:,0]
        bars.append(dict(m=m, ms=round(offset+a*step*1000), grid=''.join(grid),
                         db=round(float(10*np.log10(np.mean(samples**2)+1e-12)),1),
                         continuity=round(float(np.percentile(power,20)/(power.mean()+1e-12)),2),
                         high=round(float(bands[2]/(bands.sum()+1e-9)),2), offgrid_ms=off))
    ref = max(b["db"] for b in bars)
    for i,b in enumerate(bars):
        g = b["grid"]
        b["delta_db"] = round(b["db"]-bars[max(0,i-1)]["db"],1)
        b["run"] = longest(g)
        b["echo"] = next((j for j in range(i-2,-1,-1)
                          if g.count('x')>=3 and sum(x!=y for x,y in zip(g,bars[j]['grid']))<=1),None)
        if b['db'] < -75 or b['db'] < ref-38:
            role = "vide"
        elif len(b['offgrid_ms']) > max(1,g.count('x')*.3):
            role = "recaler"
        elif b['run']>=5 and b['high']<.68:
            role = "roulement"
        elif g.count('x')<=2 and b['continuity']>.18:
            role = "tenue"
        elif b['high']>=.68:
            role = "aigus"
        elif b['delta_db']<=-6:
            role = "retrait"
        else:
            role = "pulse"
        b["hypothese"] = role
    # Reprises sur deux mesures, avec comparaison du registre et de la dynamique.
    for i,b in enumerate(bars):
        matches=[]
        if i+1<len(bars):
            for j in range(i-1):
                pairs=list(zip(bars[j:j+2],bars[i:i+2]))
                if sum(y["grid"].count("x") for x,y in pairs)<5:
                    break
                errors=sum(u!=v for x,y in pairs for u,v in zip(x["grid"],y["grid"]))
                treble=sum(abs(x["high"]-y["high"]) for x,y in pairs)/2
                if errors<=3 and treble<.22:
                    matches.append((errors+treble*5,j))
        if matches:
            _,j=min(matches)
            b["rappel_2_mesures"]=j
            b["variation_db"]=round(sum(bars[i+k]["db"]-bars[j+k]["db"] for k in (0,1))/2,1)
    return bars

def options(b):
    g = b["grid"]
    role = b["hypothese"]
    if role in ("vide","recaler"):
        return {"pause": "."*16}
    simple = ''.join(c if i%2==0 else '.' for i,c in enumerate(g))
    accent = ''.join(c if i%4==0 else '.' for i,c in enumerate(g))
    if role=="tenue":
        start = g.find("x")
        if start<0:
            return {"pause":"."*16}
        n = min(6,14-start)
        hold = '.'*start+'o'+'-'*n+'.'*(15-start-n) if n>=2 else g
        return {"legato":hold,"ponctuation":g}
    if role=="roulement":
        return {"flow":g,"spaced":g,"alt":simple}
    return {"pulse":simple,"accents":accent,"detail":g}

def compose(bars, style, edits):
    sections = []
    if set(edits)-{str(b['m']) for b in bars}:
        raise ValueError("Mesure inconnue")
    for b in bars:
        choices = options(b)
        edit = edits.get(str(b['m']),{})
        wanted = {"stream":"flow","aim":"alt","soft":"accents","hybrid":"flow"}[style]
        if style=="hybrid" and "alt" in choices and b["run"]<9:
            wanted="alt"
        if style=="soft" and "alt" in choices:
            wanted="alt"
        if b['hypothese'] in ("aigus","retrait"):
            wanted="accents"
        key = edit.get("choix",wanted if wanted in choices else next(iter(choices)))
        grid = edit.get("grille",choices[key]).replace("|","").replace(" ","")
        if len(grid)!=16 or set(grid)-set(".xo-") or grid.startswith("-") or ".-" in grid or "x-" in grid or any(c=="o" and grid[i+1:i+2]!="-" for i,c in enumerate(grid)):
            raise ValueError(f"Grille invalide M{b['m']}")
        b.update(options=choices, choix=key, retenu=grid)
        calm = key in ("legato","accents","ponctuation")
        sec = dict(name=f"M{b['m']} {key}", measure=b['m'], measures=1, rhythm=grid,
                   sliderShape="curve",sv=.8 if calm else 1,
                   jumpShape="flow" if calm else "triangle" if style=="aim" else "wide",
                   jumpSpacing=95 if calm else 185 if style=="aim" else 140,
                   streamShape="curved",streamSpacing=65 if key=="spaced" else 40)
        for k in ("sv","jumpShape","jumpSpacing","sliderShape","streamShape","streamSpacing"):
            if k in edit:
                sec[k]=edit[k]
        sections.append(sec)
    # Charge continue même à travers une barre de mesure.
    run = 0
    for b in bars:
        peak = run if b["retenu"].startswith("x") else 0
        for c in b["retenu"]:
            run = run+1 if c=="x" else 0
            peak=max(run,peak)
        b["chaine_cercles_max"]=peak
        b["appuis"]=sum(c in "xo" for c in b["retenu"])
        b["appuis_4_mesures"]=sum(x["appuis"] for x in bars[max(0,b["m"]-3):b["m"]+1])
        b["a_revoir"]=[]
        if b["hypothese"]=="recaler":
            b["a_revoir"].append("Revoir le timing et tester le ternaire")
        if peak>=17:
            b["a_revoir"].append("Vérifier endurance et sortie")
        if b["hypothese"]=="aigus" and peak>=5:
            b["a_revoir"].append("Confirmer la couche aiguë avant de densifier")
        if b["db"]>-55 and not b["appuis"]:
            b["a_revoir"].append("Confirmer le silence de jeu")
    return sections

def main():
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument("audio",type=Path)
    p.add_argument("--bpm",type=float,required=True)
    p.add_argument("--offset",type=float,required=True,help="ms, début de M0")
    p.add_argument("--style",choices=["aim","stream","soft","hybrid"],default="hybrid")
    p.add_argument("--edits",type=Path)
    p.add_argument("--out",type=Path,required=True)
    a=p.parse_args()
    if not 0<a.bpm<=400 or not 0<=a.offset<1e8:
        p.error("BPM ou offset hors limites")
    bars=analyse(decode(a.audio),a.bpm,a.offset)
    edits=json.loads(a.edits.read_text(encoding="utf-8-sig")) if a.edits else {}
    sections=compose(bars,a.style,edits)
    out=a.out.resolve()
    plan=dict(audio=a.audio.name,audioDir=str(a.audio.resolve().parent),output=str(out/"draft.osu"),
              osz=False,patterning="motifs",seed=42,metadata=dict(Artist="Unknown",Title=a.audio.stem,
              Creator="Atelier",Version=a.style),difficulty=dict(HP=5,CS=4,OD=8,AR=9,SM=1.6,tickRate=1),
              timing=[dict(time=a.offset,bpm=a.bpm,meter=4)],sections=sections)
    out.mkdir(parents=True,exist_ok=False)
    for name,obj in [("plan",plan),("lecture",bars)]:
        (out/(name+".json")).write_text(json.dumps(obj,ensure_ascii=False,indent=2),encoding="utf8")
    for b in bars:
        print(b["m"],b["ms"],b["hypothese"],b["grid"],"=>",b["retenu"],b["choix"])

if __name__=="__main__":
    main()
