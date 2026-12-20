"""Intentions de jeu appliquées aux sections du plan. Pas d'ajout de frappes."""
PRESETS={
 'precision':('triangle','curved','line',1,38),
 'low-ar':('flow','wave','curve',.9,42),
 'hidden-reading':('wide','curved','curve',.95,39),
 'snap-aim':('sharp,triangle','curved','line',1.1,70),
 'spaced-stream':('flow','wave','curve',1,35),
 'burst-control':('triangle,backforth','curved','line',1,45),
 'cut-stream':('flow','cut','curve',1,50),
 'speed-endurance':('linear','curved','line',1,33),
 'slider-flow':('flow','wave','s',.85,34),
 'anti-flow':('zigzag,sharp','cut','line',1.15,78),
 'rhythm-control':('square,triangle','wave','mixed',1,55),
 'marathon':('flow,triangle','curved','curve',.95,40)}
def settings(style,job):
    base={'precision':{'CS':5,'OD':8},'low-ar':{'AR':7},'hidden-reading':{'AR':8.3},
          'marathon':{'HP':4},'speed-endurance':{'HP':4}}.get(style,{}).copy()
    for k in ('AR','OD','HP','CS'):
        if k.lower() in job:base[k]=job[k.lower()]
        if k in base and not 0<=base[k]<=10:raise ValueError(k)
    return base

def shape(s,style,peak,idx,bpm):
    if style not in PRESETS:return
    if style=='precision':s.update(jumpSpacing=round(s['jumpSpacing']*.88),jitter=.025)
    if style in ('low-ar','hidden-reading'):
        s.update(nc='pattern',maxCombo=8,accent=1.05,sliderBend=.15,allowOverlap=False)
    if style=='snap-aim':s.update(accent=1.25 if peak else 1.12,shapeEvery=4,jitter=.035)
    if style=='spaced-stream':
        s.update(streamSpacing=48,streamSpacingEnd=62 if peak else 50,streamTurn=13,burstSpacing=34)
    if style=='burst-control':s.update(burstSpacing=30,burstShape='curved',streamEntryTurn=18,shapeEvery=3)
    if style=='cut-stream':s.update(streamSide=8 if not peak else 6,streamSpacing=33,streamEntryTurn=0)
    if style=='speed-endurance':s.update(streamSpacing=28,burstSpacing=24,streamTurn=12,accent=1.05)
    if style=='slider-flow':s.update(sliderBend=.24,sliderTurn=30,sv=round(min(1.2,max(.55,145/bpm)),3))
    if style=='anti-flow':s.update(shapeEvery=3,streamSide=6,accent=1.1,burstSpacing=29)
    if style=='rhythm-control':s.update(jumpSpacing=130,burstSpacing=32,nc='pattern',accent=1.06)
    if style=='marathon':s.update(streamSpacing=38 if peak else 30,jumpSpacing=170 if peak else 130,shapeEvery=6)

def articulate(grid,job,idx):
    # Confirmed sustained layer. The explicit layer wins over secondary taps.
    if grid=='reference':raise ValueError('Transcrire la mesure avant de poser une tenue')
    cells=list(''.join(grid).replace('|','').replace(' ',''))
    if len(cells)!=16:raise ValueError('Tenues sur grille 4/4 de 16 cases uniquement')
    for start,length in job.get('holds',{}).get(str(idx),[]):
        if not (0<=start<16 and 1<=length<16-start and cells[start]=='x' and
                all(x in '.x' for x in cells[start:start+length+1])):
            raise ValueError('Tenue sans attaque, hors mesure ou déjà occupée')
        cells[start:start+length+1]=['o']+['-']*length
    return ''.join(cells)
