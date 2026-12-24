"""Trois études originales, sans échantillons externes."""
import numpy as np
from scipy.io.wavfile import write
from pathlib import Path
root=Path(__file__).parent
rate=44100
for n,bpm in enumerate([120,160,180]):
    beat=60/bpm
    y=np.zeros(round((beat*24+1)*rate))
    def add(t,f,d,g,kind=0):
        i=round(rate*t);u=np.arange(round(rate*d))/rate
        if kind==1:v=np.sin(2*np.pi*(44*u+2.6*(1-np.exp(-u*38))))
        else:v=np.sin(2*np.pi*f*u)+.2*np.sin(4*np.pi*f*u)
        y[i:i+len(u)]+=g*v*np.minimum(1,250*u)*np.exp(-u*3/d)*np.minimum(1,np.maximum(0,(d-u)*80))
    for bar in range(6):
        at=.5+bar*beat*4
        rootHz=[146.83,174.61,220,196,146.83,130.81][bar]
        for ratio in [1,1.5,2]:add(at,rootHz*ratio,beat*3.94,.09)
        if n==0 and bar in [1,4]:continue
        for j in range(4):add(at+beat*j,0,beat*.68,.37,1)
        for j in range(16):
            if j%2 and not (n==2 and bar in (2,3) or n==1 and j in [5,13]):continue
            add(at+beat*j/4,rootHz*[2,3,4,5,4,3,2,1.5][(j//2+n)%8],beat*.23,.24)
    write(root/f'part{n+1}.wav',rate,(np.clip(y,-1,1)*32767).astype('<i2'))
