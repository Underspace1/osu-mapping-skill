Les quantiles sont donnes sous la forme p10 / p25 / **mediane** / p75 / p90.
r = rayon du cercle (54.4 - 4.48*CS). DS = distance snap editeur (distance / (beats * SliderMultiplier * 100 * SV)).

## A: AR<8 (Normal/Hard) - 5147 difficultes

| Mesure | Valeur |
|---|---|
| BPM principal | 127 / 149 / **175** / 194 / 220 |
| Objets / seconde | 1.11 / 1.47 / **1.94** / 2.41 / 2.88 |
| CS / OD / HP (medianes) | 3.2 / 4 / 3.5 |
| SliderMultiplier | 0.80 / 1.00 / **1.10** / 1.40 / 1.54 |
| Part de sliders | 0.42 / 0.50 / **0.57** / 0.65 / 0.71 |
| Longueur de combo moyenne | 3.1 / 3.6 / **4.4** / 5.3 / 6.0 |
| % de NC sur le 1er temps de la mesure | 0.48 / 0.69 / **0.86** / 0.95 / 1.00 |
| Styles detectes | `slider/flow` 55.1%, `standard` 36.6%, `tech` 2.7%, `stream` 2.4%, `jump` 2.1%, `hybride` 1.1% |
| Repartition des ecarts rythmiques | `1/2` 45.7%, `1/1` 35.3%, `1/4` 8.7%, `2/1` 3.0%, `3/2` 1.7%, `>2` 1.5%, `autre` 1.3%, `1/3` 0.9%, `3/4` 0.7% |
| **Jumps 1/2** distance (px) | 91 / 95 / **102** / 122 / 161 |
| Jumps 1/2 distance (en rayons r) | 2.5 / 2.5 / **2.7** / 3.3 / 4.4 |
| Jumps 1/2 DS | 1.03 / 1.21 / **1.39** / 1.60 / 2.02 |
| Jumps vitesse (px/ms) | 0.39 / 0.47 / **0.55** / 0.65 / 0.86 |
| BPM des jumps 1/2 | 113 / 132 / **160** / 180 / 190 |
| Plus longue chaine de jumps / map | 2 / 4 / **8** / 14 / 25 |
| Angles de jump (sommet) | <40 aller-retour 13%, 40-75 triangle 22%, 75-105 carre 28%, 105-150 large 30%, >150 lineaire 7% |
| Jumps qui reviennent sur une note precedente (<0.5r) | 2 notes avant (aller-retour) 3%, 3 avant (triangle ferme) 2%, 4 avant (carre ferme) 3% |
| Sens de rotation des jumps | meme sens (rotation : triangles/carres/etoiles) 57%, alterne (zigzag) 43% |
| Ratio d'espacement jump n / n-1 | 0.91 / 0.99 / **1.00** / 1.02 / 1.24 |
| **Streams** longueur (notes, >=3) | 3 / 3 / **3** / 3 / 5 |
| Streams >=6 notes : espacement (r) | 0.41 / 0.81 / **1.15** / 1.75 / 2.85 |
| Streams >=6 : DS | 0.32 / 0.59 / **0.84** / 1.19 / 2.17 |
| Streams >=6 : vitesse (px/ms) | 0.14 / 0.29 / **0.44** / 0.57 / 0.81 |
| Streams >=6 : BPM | 120 / 130 / **154** / 179 / 202 |
| Forme des streams >=6 | `courbe` 66.4%, `lineaire` 13.7%, `zigzag` 11.6%, `empile` 8.3% |
| **Sliders** duree d'un passage (temps) | 0.50 / 0.50 / **1.00** / 1.00 / 1.50 |
| Sliders : nb de passages (slides) | 1 / 1 / **1** / 1 / 2 |
| Sliders : vitesse effective (SM*SV) | 0.82 / 1.00 / **1.10** / 1.40 / 1.61 |
| Sliders : nb de points de controle | 1 / 1 / **2** / 2 / 3 |
| Sliders : type de courbe | `P` 48.7%, `L` 35.0%, `B` 16.2%, `C` 0.1% |
| Distance (r) fin de slider -> note suivante (1/2 ou 1/4) | 1.2 / 1.3 / **2.0** / 2.4 / 2.8 |
| Changements de SV par map | 0 / 0 / **2** / 7 / 13 |

**Cellules rythmiques par temps (grille 1/4, x=cercle, s=tete de slider, -=corps de slider)** : `s---` 23.5%, `-...` 15.0%, `x...` 14.7%, `s--.` 10.2%, `----` 9.8%, `---.` 6.2%, `-.x.` 4.8%, `x.x.` 3.4%, `-.s-` 3.1%, `x.s-` 2.4%, `..s-` 1.9%, `..x.` 1.8%, `s--x` 0.5%, `x.xx` 0.4%, `xxxx` 0.3%, `s-s-` 0.2%

**Mesures 4/4 les plus frequentes** :

- `s---|-...|s---|-...` 6.73%
- `s---|----|-...|x...` 5.87%
- `s---|----|----|-...` 3.93%
- `s---|----|-...|....` 2.80%
- `s---|-.x.|s---|-...` 2.25%
- `s---|-...|x...|x...` 2.13%
- `s---|-.s-|---.|x...` 2.01%
- `s---|----|----|----` 1.74%
- `s---|-.x.|s--.|s--.` 1.28%
- `s---|-...|s---|-.x.` 1.20%
- `x...|x...|x...|x...` 1.19%
- `x...|x...|s---|-...` 1.16%
- `s---|-.x.|s---|-.x.` 1.08%
- `x...|....|x...|....` 0.91%
- `----|-...|s---|-...` 0.83%
- `x...|s---|----|-...` 0.81%
- `s--.|s--.|s--.|s--.` 0.75%
- `s---|-.s-|---.|s--.` 0.72%
- `s---|-...|s--.|s--.` 0.71%
- `s---|-...|s---|-.s-` 0.67%

## B: AR 8-8.9 (Hard/Insane) - 3984 difficultes

| Mesure | Valeur |
|---|---|
| BPM principal | 129 / 150 / **174** / 192 / 215 |
| Objets / seconde | 2.57 / 2.85 / **3.21** / 3.77 / 4.74 |
| CS / OD / HP (medianes) | 4 / 7 / 5 |
| SliderMultiplier | 1.30 / 1.40 / **1.50** / 1.72 / 2.00 |
| Part de sliders | 0.24 / 0.36 / **0.50** / 0.59 / 0.65 |
| Longueur de combo moyenne | 3.2 / 3.7 / **4.3** / 5.1 / 6.0 |
| % de NC sur le 1er temps de la mesure | 0.33 / 0.46 / **0.64** / 0.80 / 0.90 |
| Styles detectes | `slider/flow` 26.0%, `jump` 22.2%, `stream` 17.5%, `standard` 15.3%, `hybride` 9.9%, `tech` 9.1% |
| Repartition des ecarts rythmiques | `1/2` 56.6%, `1/4` 31.1%, `1/1` 6.1%, `1/3` 1.6%, `autre` 1.2%, `1/6` 0.6%, `3/4` 0.6%, `1/8` 0.5%, `>2` 0.5% |
| **Jumps 1/2** distance (px) | 92 / 100 / **128** / 175 / 225 |
| Jumps 1/2 distance (en rayons r) | 2.5 / 2.7 / **3.5** / 4.8 / 6.2 |
| Jumps 1/2 DS | 1.12 / 1.30 / **1.59** / 2.10 / 2.64 |
| Jumps vitesse (px/ms) | 0.52 / 0.60 / **0.73** / 0.98 / 1.26 |
| BPM des jumps 1/2 | 137 / 155 / **175** / 190 / 207 |
| Plus longue chaine de jumps / map | 4 / 6 / **11** / 20 / 36 |
| Angles de jump (sommet) | <40 aller-retour 30%, 40-75 triangle 30%, 75-105 carre 19%, 105-150 large 16%, >150 lineaire 4% |
| Jumps qui reviennent sur une note precedente (<0.5r) | 2 notes avant (aller-retour) 3%, 3 avant (triangle ferme) 2%, 4 avant (carre ferme) 3% |
| Sens de rotation des jumps | meme sens (rotation : triangles/carres/etoiles) 59%, alterne (zigzag) 41% |
| Ratio d'espacement jump n / n-1 | 0.72 / 0.95 / **1.00** / 1.15 / 1.49 |
| **Streams** longueur (notes, >=3) | 3 / 3 / **3** / 4 / 6 |
| Streams >=6 notes : espacement (r) | 0.64 / 0.90 / **1.25** / 1.81 / 2.82 |
| Streams >=6 : DS | 0.50 / 0.70 / **0.94** / 1.22 / 1.68 |
| Streams >=6 : vitesse (px/ms) | 0.25 / 0.35 / **0.47** / 0.63 / 0.86 |
| Streams >=6 : BPM | 118 / 140 / **156** / 172 / 188 |
| Forme des streams >=6 | `courbe` 76.8%, `lineaire` 12.8%, `zigzag` 8.1%, `empile` 2.3% |
| **Sliders** duree d'un passage (temps) | 0.25 / 0.50 / **0.50** / 0.75 / 1.00 |
| Sliders : nb de passages (slides) | 1 / 1 / **1** / 1 / 2 |
| Sliders : vitesse effective (SM*SV) | 1.18 / 1.35 / **1.50** / 1.80 / 2.31 |
| Sliders : nb de points de controle | 1 / 1 / **2** / 2 / 3 |
| Sliders : type de courbe | `P` 49.8%, `L` 34.2%, `B` 15.9%, `C` 0.0% |
| Distance (r) fin de slider -> note suivante (1/2 ou 1/4) | 1.3 / 2.2 / **2.5** / 3.6 / 5.1 |
| Changements de SV par map | 2 / 5 / **10** / 21 / 43 |

**Cellules rythmiques par temps (grille 1/4, x=cercle, s=tete de slider, -=corps de slider)** : `s--.` 21.1%, `s---` 16.1%, `x.x.` 12.0%, `-.x.` 6.7%, `---.` 5.7%, `x...` 5.2%, `x.s-` 4.9%, `-.s-` 4.7%, `xxxx` 3.2%, `-...` 2.9%, `----` 2.8%, `s--x` 2.1%, `x.xx` 2.1%, `s-s-` 1.7%, `..x.` 1.1%, `-.xx` 0.9%

**Mesures 4/4 les plus frequentes** :

- `s---|-.x.|s--.|s--.` 3.00%
- `s--.|s--.|s--.|s--.` 2.38%
- `s---|-.s-|---.|s--.` 1.57%
- `x.x.|x.x.|x.x.|x.x.` 1.49%
- `s---|-.x.|s---|-.x.` 1.46%
- `xxxx|xxxx|xxxx|xxxx` 0.97%
- `s---|-...|s---|-...` 0.89%
- `s---|----|-.x.|s--.` 0.83%
- `s--.|s--.|s---|-.x.` 0.76%
- `s--.|s--.|x.x.|x.x.` 0.73%
- `s--.|s--.|x.x.|s--.` 0.70%
- `s---|-.x.|s--.|x.x.` 0.66%
- `s---|-.s-|---.|x...` 0.61%
- `s---|-.s-|---.|x.x.` 0.61%
- `s---|-.x.|s---|-...` 0.61%
- `x...|x...|x...|x...` 0.61%
- `s---|-.s-|---.|s---` 0.57%
- `s---|-.s-|-.x.|s--.` 0.55%
- `s--.|s--.|s--.|x.x.` 0.53%
- `s---|----|----|-...` 0.53%

## C: AR 9-9.4 (Insane) - 9422 difficultes

| Mesure | Valeur |
|---|---|
| BPM principal | 140 / 170 / **184** / 200 / 220 |
| Objets / seconde | 3.31 / 3.68 / **4.16** / 4.79 / 5.71 |
| CS / OD / HP (medianes) | 4 / 8.5 / 5 |
| SliderMultiplier | 1.50 / 1.60 / **1.80** / 1.90 / 2.20 |
| Part de sliders | 0.23 / 0.32 / **0.40** / 0.49 / 0.57 |
| Longueur de combo moyenne | 2.9 / 3.4 / **4.1** / 4.8 / 5.7 |
| % de NC sur le 1er temps de la mesure | 0.27 / 0.37 / **0.51** / 0.67 / 0.80 |
| Styles detectes | `jump` 40.2%, `stream` 23.0%, `hybride` 17.8%, `tech` 16.4%, `standard` 1.7%, `slider/flow` 0.9% |
| Repartition des ecarts rythmiques | `1/2` 50.5%, `1/4` 39.8%, `1/1` 3.0%, `1/3` 2.0%, `autre` 1.1%, `1/6` 1.0%, `1/8` 0.9%, `2/3` 0.5%, `3/4` 0.4% |
| **Jumps 1/2** distance (px) | 105 / 137 / **177** / 221 / 269 |
| Jumps 1/2 distance (en rayons r) | 2.9 / 3.7 / **4.8** / 6.0 / 7.3 |
| Jumps 1/2 DS | 1.20 / 1.54 / **1.99** / 2.46 / 2.97 |
| Jumps vitesse (px/ms) | 0.67 / 0.86 / **1.11** / 1.40 / 1.71 |
| BPM des jumps 1/2 | 165 / 177 / **188** / 200 / 222 |
| Plus longue chaine de jumps / map | 5 / 10 / **20** / 37 / 61 |
| Angles de jump (sommet) | <40 aller-retour 44%, 40-75 triangle 35%, 75-105 carre 12%, 105-150 large 7%, >150 lineaire 2% |
| Jumps qui reviennent sur une note precedente (<0.5r) | 2 notes avant (aller-retour) 3%, 3 avant (triangle ferme) 2%, 4 avant (carre ferme) 2% |
| Sens de rotation des jumps | meme sens (rotation : triangles/carres/etoiles) 61%, alterne (zigzag) 39% |
| Ratio d'espacement jump n / n-1 | 0.71 / 0.91 / **1.01** / 1.20 / 1.51 |
| **Streams** longueur (notes, >=3) | 3 / 3 / **3** / 5 / 7 |
| Streams >=6 notes : espacement (r) | 0.73 / 1.01 / **1.35** / 1.84 / 2.66 |
| Streams >=6 : DS | 0.53 / 0.73 / **0.97** / 1.23 / 1.61 |
| Streams >=6 : vitesse (px/ms) | 0.32 / 0.44 / **0.58** / 0.75 / 0.97 |
| Streams >=6 : BPM | 131 / 160 / **180** / 191 / 204 |
| Forme des streams >=6 | `courbe` 82.5%, `lineaire` 9.9%, `zigzag` 6.1%, `empile` 1.5% |
| **Sliders** duree d'un passage (temps) | 0.25 / 0.25 / **0.50** / 0.67 / 1.00 |
| Sliders : nb de passages (slides) | 1 / 1 / **1** / 1 / 1 |
| Sliders : vitesse effective (SM*SV) | 1.34 / 1.60 / **1.80** / 2.21 / 3.00 |
| Sliders : nb de points de controle | 1 / 1 / **2** / 2 / 3 |
| Sliders : type de courbe | `P` 50.4%, `L` 31.9%, `B` 17.7%, `C` 0.0% |
| Distance (r) fin de slider -> note suivante (1/2 ou 1/4) | 2.1 / 2.7 / **4.0** / 5.3 / 6.6 |
| Changements de SV par map | 4 / 9 / **21** / 49 / 109 |

**Cellules rythmiques par temps (grille 1/4, x=cercle, s=tete de slider, -=corps de slider)** : `s--.` 19.0%, `x.x.` 17.8%, `s---` 12.5%, `xxxx` 6.1%, `x.s-` 5.4%, `-.x.` 5.4%, `---.` 3.9%, `s-s-` 3.7%, `-.s-` 3.6%, `x...` 3.5%, `s--x` 2.5%, `x.xx` 2.5%, `----` 2.3%, `-...` 1.4%, `xxs-` 1.1%, `xxx.` 0.9%

**Mesures 4/4 les plus frequentes** :

- `x.x.|x.x.|x.x.|x.x.` 3.68%
- `xxxx|xxxx|xxxx|xxxx` 2.21%
- `s--.|s--.|s--.|s--.` 2.12%
- `s---|-.x.|s--.|s--.` 1.86%
- `s--.|s--.|x.x.|x.x.` 1.14%
- `s--.|s--.|x.x.|s--.` 0.89%
- `s---|-.s-|---.|s--.` 0.88%
- `s---|-.x.|s---|-.x.` 0.79%
- `x.x.|x.x.|s--.|s--.` 0.58%
- `s---|-.x.|s--.|x.x.` 0.58%
- `s--.|x.x.|x.x.|x.x.` 0.58%
- `s--.|s--.|s--.|x.x.` 0.54%
- `s---|s---|s---|s---` 0.52%
- `s--.|x.s-|-.x.|s--.` 0.51%
- `s---|----|-.x.|s--.` 0.50%
- `s---|-.s-|---.|x.x.` 0.48%
- `s--.|x.x.|s--.|s--.` 0.48%
- `s---|----|----|----` 0.47%
- `s---|-.s-|-.x.|s--.` 0.46%
- `x.x.|s--.|x.x.|s--.` 0.46%

## D: AR 9.5-9.9 (Extra) - 6351 difficultes

| Mesure | Valeur |
|---|---|
| BPM principal | 146 / 180 / **200** / 220 / 244 |
| Objets / seconde | 4.29 / 4.82 / **5.52** / 6.57 / 7.86 |
| CS / OD / HP (medianes) | 4 / 9.2 / 5 |
| SliderMultiplier | 1.50 / 1.80 / **1.92** / 2.10 / 2.50 |
| Part de sliders | 0.15 / 0.22 / **0.31** / 0.41 / 0.50 |
| Longueur de combo moyenne | 2.6 / 3.1 / **3.9** / 4.9 / 6.2 |
| % de NC sur le 1er temps de la mesure | 0.22 / 0.29 / **0.40** / 0.53 / 0.68 |
| Styles detectes | `stream` 41.9%, `jump` 24.8%, `tech` 19.4%, `hybride` 12.6%, `standard` 1.1%, `slider/flow` 0.1% |
| Repartition des ecarts rythmiques | `1/4` 55.1%, `1/2` 34.3%, `1/3` 3.1%, `1/1` 2.0%, `1/6` 1.8%, `1/8` 1.6%, `autre` 0.9%, `2/3` 0.3%, `>2` 0.3% |
| **Jumps 1/2** distance (px) | 118 / 161 / **212** / 270 / 333 |
| Jumps 1/2 distance (en rayons r) | 3.2 / 4.4 / **5.8** / 7.4 / 9.2 |
| Jumps 1/2 DS | 1.19 / 1.60 / **2.10** / 2.66 / 3.26 |
| Jumps vitesse (px/ms) | 0.82 / 1.12 / **1.49** / 1.92 / 2.36 |
| BPM des jumps 1/2 | 180 / 194 / **209** / 230 / 250 |
| Plus longue chaine de jumps / map | 5 / 9 / **19** / 38 / 68 |
| Angles de jump (sommet) | <40 aller-retour 50%, 40-75 triangle 35%, 75-105 carre 9%, 105-150 large 5%, >150 lineaire 1% |
| Jumps qui reviennent sur une note precedente (<0.5r) | 2 notes avant (aller-retour) 3%, 3 avant (triangle ferme) 2%, 4 avant (carre ferme) 2% |
| Sens de rotation des jumps | meme sens (rotation : triangles/carres/etoiles) 65%, alterne (zigzag) 35% |
| Ratio d'espacement jump n / n-1 | 0.73 / 0.91 / **1.02** / 1.20 / 1.50 |
| **Streams** longueur (notes, >=3) | 3 / 3 / **4** / 6 / 11 |
| Streams >=6 notes : espacement (r) | 0.87 / 1.21 / **1.62** / 2.16 / 2.87 |
| Streams >=6 : DS | 0.56 / 0.76 / **1.00** / 1.27 / 1.64 |
| Streams >=6 : vitesse (px/ms) | 0.43 / 0.58 / **0.75** / 0.96 / 1.22 |
| Streams >=6 : BPM | 150 / 178 / **194** / 210 / 226 |
| Forme des streams >=6 | `courbe` 86.9%, `lineaire` 6.3%, `zigzag` 5.8%, `empile` 1.0% |
| **Sliders** duree d'un passage (temps) | 0.25 / 0.25 / **0.50** / 0.50 / 1.00 |
| Sliders : nb de passages (slides) | 1 / 1 / **1** / 1 / 1 |
| Sliders : vitesse effective (SM*SV) | 1.41 / 1.80 / **2.19** / 3.00 / 4.00 |
| Sliders : nb de points de controle | 1 / 1 / **2** / 2 / 5 |
| Sliders : type de courbe | `P` 44.1%, `L` 33.9%, `B` 21.9%, `C` 0.0% |
| Distance (r) fin de slider -> note suivante (1/2 ou 1/4) | 2.2 / 3.0 / **4.6** / 6.2 / 7.7 |
| Changements de SV par map | 5 / 16 / **40** / 95 / 201 |

**Cellules rythmiques par temps (grille 1/4, x=cercle, s=tete de slider, -=corps de slider)** : `x.x.` 19.1%, `xxxx` 13.4%, `s--.` 13.4%, `s---` 10.4%, `s-s-` 6.3%, `x.s-` 4.3%, `-.x.` 3.5%, `x...` 3.3%, `---.` 2.5%, `----` 2.5%, `x.xx` 2.5%, `s--x` 2.2%, `-.s-` 2.2%, `xxs-` 2.2%, `s-xx` 1.9%, `xxx.` 1.3%

**Mesures 4/4 les plus frequentes** :

- `xxxx|xxxx|xxxx|xxxx` 5.87%
- `x.x.|x.x.|x.x.|x.x.` 5.00%
- `s--.|s--.|s--.|s--.` 1.50%
- `s--.|s--.|x.x.|x.x.` 0.92%
- `s---|-.x.|s--.|s--.` 0.84%
- `s--.|x.x.|x.x.|x.x.` 0.71%
- `s---|----|----|----` 0.62%
- `s-s-|s-s-|s-s-|s-s-` 0.57%
- `s---|s---|s---|s---` 0.57%
- `x...|x...|x...|x...` 0.56%
- `s---|-.s-|---.|s--.` 0.52%
- `----|----|----|----` 0.52%
- `xxxx|xxxx|xxxx|s---` 0.49%
- `x.x.|x.x.|s--.|s--.` 0.48%
- `s---|-.x.|x.x.|x.x.` 0.44%
- `s---|-.x.|s---|-.x.` 0.44%
- `x.x.|x.x.|x.x.|s--.` 0.44%
- `s--.|x.x.|s--.|x.x.` 0.44%
- `s--.|s--.|x.x.|s--.` 0.44%
- `x.x.|x.x.|x.x.|x.s-` 0.43%

## E: AR10+ (Extreme) - 2835 difficultes

| Mesure | Valeur |
|---|---|
| BPM principal | 131 / 158 / **227** / 260 / 285 |
| Objets / seconde | 4.63 / 5.34 / **6.30** / 7.87 / 10.63 |
| CS / OD / HP (medianes) | 4 / 9.9 / 4 |
| SliderMultiplier | 1.40 / 1.60 / **2.00** / 2.20 / 2.88 |
| Part de sliders | 0.07 / 0.16 / **0.26** / 0.35 / 0.44 |
| Longueur de combo moyenne | 2.5 / 3.0 / **3.8** / 5.4 / 7.6 |
| % de NC sur le 1er temps de la mesure | 0.17 / 0.26 / **0.37** / 0.51 / 0.69 |
| Styles detectes | `stream` 52.1%, `jump` 24.1%, `tech` 13.5%, `hybride` 7.9%, `standard` 2.3%, `slider/flow` 0.1% |
| Repartition des ecarts rythmiques | `1/4` 56.7%, `1/2` 32.5%, `1/3` 3.4%, `1/1` 2.0%, `1/8` 1.9%, `1/6` 1.4%, `autre` 0.9%, `2/3` 0.3%, `>2` 0.3% |
| **Jumps 1/2** distance (px) | 128 / 177 / **238** / 306 / 373 |
| Jumps 1/2 distance (en rayons r) | 3.5 / 4.8 / **6.5** / 8.4 / 10.3 |
| Jumps 1/2 DS | 1.21 / 1.64 / **2.17** / 2.79 / 3.49 |
| Jumps vitesse (px/ms) | 0.99 / 1.38 / **1.92** / 2.51 / 3.09 |
| BPM des jumps 1/2 | 196 / 220 / **247** / 270 / 297 |
| Plus longue chaine de jumps / map | 4 / 8 / **23** / 50 / 97 |
| Angles de jump (sommet) | <40 aller-retour 56%, 40-75 triangle 32%, 75-105 carre 7%, 105-150 large 4%, >150 lineaire 1% |
| Jumps qui reviennent sur une note precedente (<0.5r) | 2 notes avant (aller-retour) 4%, 3 avant (triangle ferme) 1%, 4 avant (carre ferme) 3% |
| Sens de rotation des jumps | meme sens (rotation : triangles/carres/etoiles) 68%, alterne (zigzag) 32% |
| Ratio d'espacement jump n / n-1 | 0.76 / 0.92 / **1.01** / 1.17 / 1.43 |
| **Streams** longueur (notes, >=3) | 3 / 3 / **4** / 9 / 17 |
| Streams >=6 notes : espacement (r) | 0.68 / 0.94 / **1.50** / 2.68 / 8.01 |
| Streams >=6 : DS | 0.50 / 0.66 / **0.98** / 1.51 / 2.86 |
| Streams >=6 : vitesse (px/ms) | 0.43 / 0.59 / **0.84** / 1.31 / 2.64 |
| Streams >=6 : BPM | 132 / 170 / **230** / 270 / 300 |
| Forme des streams >=6 | `courbe` 85.7%, `lineaire` 7.0%, `zigzag` 5.1%, `empile` 2.2% |
| **Sliders** duree d'un passage (temps) | 0.25 / 0.25 / **0.50** / 0.50 / 1.00 |
| Sliders : nb de passages (slides) | 1 / 1 / **1** / 1 / 2 |
| Sliders : vitesse effective (SM*SV) | 1.44 / 1.82 / **2.22** / 3.09 / 4.25 |
| Sliders : nb de points de controle | 1 / 1 / **2** / 2 / 5 |
| Sliders : type de courbe | `P` 41.2%, `L` 37.2%, `B` 21.6% |
| Distance (r) fin de slider -> note suivante (1/2 ou 1/4) | 2.3 / 3.2 / **4.9** / 6.7 / 8.5 |
| Changements de SV par map | 0 / 5 / **15** / 46 / 122 |

**Cellules rythmiques par temps (grille 1/4, x=cercle, s=tete de slider, -=corps de slider)** : `xxxx` 20.3%, `x.x.` 19.4%, `s--.` 13.9%, `s---` 11.3%, `s-s-` 5.0%, `x...` 3.3%, `x.s-` 2.9%, `-.x.` 2.8%, `----` 2.5%, `---.` 2.3%, `-.s-` 1.8%, `s--x` 1.8%, `x.xx` 1.7%, `s-xx` 1.6%, `xxs-` 1.5%, `xxx.` 1.1%

**Mesures 4/4 les plus frequentes** :

- `xxxx|xxxx|xxxx|xxxx` 10.59%
- `x.x.|x.x.|x.x.|x.x.` 7.07%
- `s---|s---|s---|s---` 2.66%
- `s--.|s--.|s--.|s--.` 1.99%
- `s---|-.s-|---.|s--.` 1.77%
- `s--.|s--.|x.x.|x.x.` 1.38%
- `s--.|x.x.|x.x.|x.x.` 1.04%
- `s---|-.x.|s--.|s--.` 0.77%
- `x...|x...|x...|x...` 0.69%
- `s-s-|s-s-|s-s-|s-s-` 0.68%
- `x.x.|x.x.|s--.|s--.` 0.66%
- `s---|----|----|----` 0.61%
- `xxxx|xxxx|s---|s---` 0.61%
- `s--.|s--.|xxxx|xxxx` 0.59%
- `s--.|s--.|s--.|x.x.` 0.59%
- `x.x.|x.x.|x.x.|s--.` 0.54%
- `s--.|x.x.|s--.|x.x.` 0.53%
- `xxxx|xxxx|xxxx|s---` 0.53%
- `xxxx|x.s-|---.|s--.` 0.50%
- `s---|-.x.|x.x.|x.x.` 0.48%

