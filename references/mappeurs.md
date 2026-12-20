# Profils de mappeurs (mesures sur la bibliotheque de l'utilisateur)

Chaque profil existe en deux versions dans `references/profils/` : `<Nom>.json` (toutes ses diffs) et `<Nom> (4+).json` (diffs de 4 etoiles et plus, la partie la plus caracteristique). Utilisation : `"style": "<chemin du json>"` dans un plan ou un spread. Pour un mappeur absent de cette liste : `osu.ps1 mapper -Name "<nom exact>"` (voir `osu.ps1 mappers`), il faut qu'il ait des diffs dans la bibliotheque de l'utilisateur.

Le « mappeur » d'une diff est le nom avant `'s` dans le nom de la diff (guest difficulty, ex. « Sotarks' Expert », « Mari & kitty's INSANE »), sinon le createur du set. Les chiffres viennent de ses diffs presentes dans la bibliotheque : c'est sa signature *mesuree*, pas une description officielle. Les traits cites ci-dessous sont lus dans les chiffres ; n'invente pas d'autres caracteristiques sur un mappeur.

## Familles lisibles dans les chiffres

- **Jump maps modernes (« farm », 1/2 dominant, ~210 px, 55–61 % d'aller-retours, presque pas de carres ni d'angles larges, sliders surtout en arc)** : Sotarks, browiec, Reform, A r M i N, Kuki, Smoke, Log Off Now (SM plus bas, sliders plus lents), tomatas95 (jumps plus courts, accent fort x1.37, combos courts).
- **Mapping structure / emphase forte (accent x1.29–1.50, angles varies : carres et angles larges 25–45 %, jumps moyens 155–180 px)** : Lasse, Monstrata (49 % de sliders, beaucoup de kick sliders, 1/4 aussi present que 1/2), Luscent (41 % de sliders Bezier, streams), Mir, gazimal, toybot, Lune (1/3 tres present).
- **Tech** : DeviousPanda (1/6 + 1/3 = 16 %, 42 % de kick sliders, combos de 2.8, angles les plus varies), Mir, Lune.
- **Stream / hybride** : Astronic (62 % de 1/4, streams p90 13 notes, sliders droits), lahphnya (AR 10, streams 65 px, combos longs), Seni (1/2 et 1/4 a egalite, 227 px), Natsu, gazimal.
- **Extremes / entrainement** : quantumvortex, _aphantasia, Carbone, gwb (jumps 240–425 px et « streams » de 230–360 px = 1/4 jumps), Hayakou (AR/OD 10, 240 BPM, 70 % d'aller-retours), Dafiely (packs d'entrainement de jumps sans sliders), Oriental (deathstreams empiles, plus de 500 notes).
- **Akitoshi / Kowari / SkyFlame** : jumps classiques avec plus de triangles (40–51 %) que d'aller-retours.

### Sotarks (4+) — 219 diff(s), 5.7* median (3.8–10.2), BPM median 183
- Reglages : AR 9.2, OD 9, CS 3.8, HP 5.2, SM 1.82 ; 4.1 objets/s ; styles : jump 157, hybride 25, stream 19, tech 15, standard 2, slider/flow 1
- Jumps 1/2 : 213 px (p75 254, p90 293) ; angles : aller-retour 60 %, triangle 34 %, carre 5 %, large 1 %, lineaire 0 % ; rotation meme sens 64 % ; accent x1.23
- Streams : espacement 62 px ; longueur p90 7 notes ; formes courbe 88%, zigzag 6%, lineaire 6%, empile 0%
- Sliders : 36 % des objets, kick sliders 12 % des sliders, courbes P/L/B 72 %/18 %/10 %, vitesse x1 ; combo moyen 4.7 -> nc "pattern"
- Rythme : 1/2 65%, 1/4 26%, 1/1 3%, autre 2% ; cellules favorites : `x.x.` `s--.` `s---` `-.x.` `x.s-` `---.`

### Lasse (4+) — 127 diff(s), 5.8* median (3.6–8.4), BPM median 197
- Reglages : AR 9.2, OD 8.5, CS 4, HP 5.2, SM 1.69 ; 4.2 objets/s ; styles : jump 37, hybride 36, tech 24, stream 23, standard 4, slider/flow 3
- Jumps 1/2 : 155 px (p75 199, p90 247) ; angles : aller-retour 33 %, triangle 34 %, carre 18 %, large 13 %, lineaire 2 % ; rotation meme sens 57 % ; accent x1.29
- Streams : espacement 39 px ; longueur p90 7 notes ; formes courbe 76%, lineaire 17%, zigzag 4%, empile 3%
- Sliders : 39 % des objets, kick sliders 9 % des sliders, courbes P/L/B 45 %/27 %/28 %, vitesse x0.98 ; combo moyen 3.8 -> nc "pattern"
- Rythme : 1/2 59%, 1/4 32%, 1/1 5%, 1/3 1% ; cellules favorites : `s--.` `x.x.` `s---` `x.s-` `---.` `-.x.`

### Kowari (4+) — 118 diff(s), 5.6* median (3.9–8.9), BPM median 180
- Reglages : AR 9.2, OD 8.5, CS 4, HP 6, SM 1.8 ; 4.1 objets/s ; styles : jump 61, stream 25, hybride 21, tech 10, slider/flow 1
- Jumps 1/2 : 190 px (p75 230, p90 270) ; angles : aller-retour 44 %, triangle 40 %, carre 10 %, large 5 %, lineaire 1 % ; rotation meme sens 65 % ; accent x1.28
- Streams : espacement 47 px ; longueur p90 6 notes ; formes courbe 84%, lineaire 12%, zigzag 3%, empile 1%
- Sliders : 37 % des objets, kick sliders 13 % des sliders, courbes P/L/B 52 %/35 %/13 %, vitesse x0.98 ; combo moyen 4.5 -> nc "pattern"
- Rythme : 1/2 60%, 1/4 31%, 1/6 3%, 1/1 2% ; cellules favorites : `s--.` `x.x.` `s---` `x.s-` `-.x.` `-.s-`

### Akitoshi (4+) — 64 diff(s), 5.7* median (4.4–7.0), BPM median 192
- Reglages : AR 9.2, OD 8.5, CS 3.9, HP 5.8, SM 1.7 ; 4.1 objets/s ; styles : jump 36, hybride 15, stream 7, tech 6
- Jumps 1/2 : 175 px (p75 212, p90 246) ; angles : aller-retour 34 %, triangle 51 %, carre 10 %, large 4 %, lineaire 0 % ; rotation meme sens 63 % ; accent x1.16
- Streams : espacement 40 px ; longueur p90 7 notes ; formes courbe 80%, lineaire 17%, empile 2%, zigzag 1%
- Sliders : 41 % des objets, kick sliders 5 % des sliders, courbes P/L/B 59 %/20 %/21 %, vitesse x0.97 ; combo moyen 4.5 -> nc "pattern"
- Rythme : 1/2 70%, 1/4 23%, 1/1 2%, autre 1% ; cellules favorites : `s--.` `x.x.` `s---` `x.s-` `-.x.` `---.`

### browiec (4+) — 95 diff(s), 5.2* median (4.1–8.2), BPM median 185
- Reglages : AR 9.2, OD 9, CS 3.8, HP 5.4, SM 1.8 ; 3.7 objets/s ; styles : jump 79, stream 9, hybride 6, standard 1
- Jumps 1/2 : 218 px (p75 258, p90 291) ; angles : aller-retour 58 %, triangle 41 %, carre 2 %, large 0 %, lineaire 0 % ; rotation meme sens 65 % ; accent x1.12
- Streams : espacement 73 px ; longueur p90 6 notes ; formes courbe 84%, lineaire 12%, zigzag 4%
- Sliders : 43 % des objets, kick sliders 7 % des sliders, courbes P/L/B 35 %/45 %/20 %, vitesse x0.96 ; combo moyen 4.1 -> nc "pattern"
- Rythme : 1/2 76%, 1/4 19%, 1/1 2%, autre 1% ; cellules favorites : `s--.` `x.x.` `s---` `-.x.` `x.s-` `-.s-`

### quantumvortex (4+) — 116 diff(s), 8.2* median (4.5–14.0), BPM median 194
- Reglages : AR 9.7, OD 9.5, CS 4, HP 4.6, SM 1.8 ; 5.1 objets/s ; styles : jump 69, stream 29, hybride 8, tech 8, standard 1, slider/flow 1
- Jumps 1/2 : 298 px (p75 369, p90 427) ; angles : aller-retour 56 %, triangle 39 %, carre 4 %, large 1 %, lineaire 0 % ; rotation meme sens 74 % ; accent x1.18
- Streams : espacement 243 px ; longueur p90 11 notes ; formes courbe 89%, zigzag 5%, lineaire 5%, empile 0%
- Sliders : 28 % des objets, kick sliders 25 % des sliders, courbes P/L/B 51 %/33 %/16 %, vitesse x1.17 ; combo moyen 3.4 -> nc "half"
- Rythme : 1/2 56%, 1/4 36%, 1/3 3%, 1/1 1% ; cellules favorites : `x.x.` `s--.` `xxxx` `s---` `x.s-` `s-s-`

### Log Off Now (4+) — 72 diff(s), 5.4* median (4.3–7.9), BPM median 190
- Reglages : AR 9.2, OD 9, CS 3.8, HP 5, SM 1.4 ; 4.0 objets/s ; styles : jump 56, hybride 12, stream 3, tech 1
- Jumps 1/2 : 189 px (p75 228, p90 267) ; angles : aller-retour 54 %, triangle 39 %, carre 6 %, large 1 %, lineaire 0 % ; rotation meme sens 63 % ; accent x1.22
- Streams : espacement 48 px ; longueur p90 10 notes ; formes courbe 95%, lineaire 3%, zigzag 2%
- Sliders : 41 % des objets, kick sliders 3 % des sliders, courbes P/L/B 68 %/26 %/6 %, vitesse x1.1 ; combo moyen 4.2 -> nc "pattern"
- Rythme : 1/2 78%, 1/4 16%, 1/1 3%, autre 1% ; cellules favorites : `s--.` `x.x.` `s---` `-.x.` `x.s-` `---.`

### Monstrata (4+) — 77 diff(s), 5.6* median (3.9–12.1), BPM median 175
- Reglages : AR 9.2, OD 8, CS 4, HP 5, SM 1.77 ; 4.4 objets/s ; styles : jump 26, stream 20, hybride 15, tech 13, standard 2, slider/flow 1
- Jumps 1/2 : 163 px (p75 198, p90 245) ; angles : aller-retour 45 %, triangle 38 %, carre 10 %, large 6 %, lineaire 1 % ; rotation meme sens 63 % ; accent x1.29
- Streams : espacement 52 px ; longueur p90 6 notes ; formes courbe 81%, lineaire 11%, zigzag 8%, empile 0%
- Sliders : 49 % des objets, kick sliders 28 % des sliders, courbes P/L/B 40 %/46 %/14 %, vitesse x1.05 ; combo moyen 4.3 -> nc "pattern"
- Rythme : 1/2 45%, 1/4 45%, 1/3 3%, 1/1 3% ; cellules favorites : `s--.` `x.x.` `s-s-` `s---` `-.x.` `xxxx`

### Reform (4+) — 107 diff(s), 5.2* median (3.9–8.0), BPM median 184
- Reglages : AR 9.2, OD 9, CS 3.8, HP 5, SM 1.74 ; 3.9 objets/s ; styles : jump 87, hybride 10, stream 6, tech 4
- Jumps 1/2 : 210 px (p75 247, p90 283) ; angles : aller-retour 57 %, triangle 39 %, carre 4 %, large 0 %, lineaire 0 % ; rotation meme sens 66 % ; accent x1.19
- Streams : espacement 48 px ; longueur p90 5 notes ; formes courbe 75%, lineaire 25%
- Sliders : 44 % des objets, kick sliders 6 % des sliders, courbes P/L/B 83 %/9 %/8 %, vitesse x0.99 ; combo moyen 4.3 -> nc "pattern"
- Rythme : 1/2 75%, 1/4 19%, 1/1 2%, autre 1% ; cellules favorites : `s--.` `x.x.` `s---` `-.x.` `x.s-` `-.s-`

### Dafiely (4+) — 101 diff(s), 5.2* median (3.9–9.7), BPM median 170
- Reglages : AR 9.2, OD 8, CS 4, HP 0, SM 3 ; 4.7 objets/s ; styles : jump 100, tech 1
- Jumps 1/2 : 240 px (p75 315, p90 371) ; angles : aller-retour 69 %, triangle 15 %, carre 16 %, large 0 %, lineaire 0 % ; rotation meme sens 54 % ; accent x1.09
- Sliders : 0 % des objets, kick sliders 0 % des sliders, courbes P/L/B 94 %/5 %/1 %, vitesse x0.5 ; combo moyen 2.0 -> nc "half"
- Rythme : 1/2 97%, 1/1 1%, >2 1%, 2/3 0% ; cellules favorites : `x.x.` `x...` `..x.` `x..x` `...x` `.x.x`

### _aphantasia (4+) — 98 diff(s), 6.7* median (4.1–10.4), BPM median 182
- Reglages : AR 9.6, OD 9.3, CS 3.5, HP 3.6, SM 1.7 ; 5.1 objets/s ; styles : jump 76, stream 13, hybride 7, tech 2
- Jumps 1/2 : 269 px (p75 339, p90 390) ; angles : aller-retour 65 %, triangle 31 %, carre 3 %, large 0 %, lineaire 0 % ; rotation meme sens 69 % ; accent x1.20
- Streams : espacement 230 px ; longueur p90 10 notes ; formes courbe 84%, zigzag 10%, lineaire 5%, empile 1%
- Sliders : 25 % des objets, kick sliders 15 % des sliders, courbes P/L/B 46 %/43 %/11 %, vitesse x1 ; combo moyen 3.6 -> nc "pattern"
- Rythme : 1/2 78%, 1/4 18%, 1/1 1%, 1/3 1% ; cellules favorites : `x.x.` `s--.` `s---` `xxxx` `x.s-` `s-s-`

### tomatas95 (4+) — 56 diff(s), 5.1* median (4.1–7.2), BPM median 192
- Reglages : AR 9, OD 8.5, CS 3.8, HP 5, SM 1.8 ; 3.6 objets/s ; styles : jump 52, hybride 2, tech 1, slider/flow 1
- Jumps 1/2 : 174 px (p75 211, p90 253) ; angles : aller-retour 54 %, triangle 36 %, carre 6 %, large 3 %, lineaire 0 % ; rotation meme sens 67 % ; accent x1.37
- Streams : espacement 29 px ; longueur p90 5 notes ; formes courbe 88%, lineaire 12%
- Sliders : 46 % des objets, kick sliders 7 % des sliders, courbes P/L/B 61 %/34 %/5 %, vitesse x0.94 ; combo moyen 2.7 -> nc "half"
- Rythme : 1/2 83%, 1/4 12%, 1/1 3%, >2 0% ; cellules favorites : `s--.` `x.x.` `s---` `---.` `-.x.` `-.s-`

### Carbone (4+) — 93 diff(s), 8.1* median (5.4–9.7), BPM median 138
- Reglages : AR 9.8, OD 9.6, CS 4, HP 4, SM 3 ; 4.9 objets/s ; styles : jump 46, stream 43, tech 3, hybride 1
- Jumps 1/2 : 425 px (p75 497, p90 540) ; angles : aller-retour 68 %, triangle 31 %, carre 1 %, large 0 %, lineaire 0 % ; rotation meme sens 78 % ; accent x1.20
- Streams : espacement 361 px ; longueur p90 15 notes ; formes courbe 95%, zigzag 3%, lineaire 1%, empile 0%
- Sliders : 23 % des objets, kick sliders 33 % des sliders, courbes P/L/B 49 %/28 %/23 %, vitesse x1.13 ; combo moyen 3.3 -> nc "half"
- Rythme : 1/2 55%, 1/4 41%, 1/3 2%, 1/1 1% ; cellules favorites : `x.x.` `xxxx` `s--.` `s--x` `s---` `s-s-`

### Mir (4+) — 68 diff(s), 6.1* median (4.4–8.8), BPM median 175
- Reglages : AR 9.3, OD 8.7, CS 4, HP 5, SM 2 ; 4.8 objets/s ; styles : stream 22, tech 22, jump 12, hybride 11, standard 1
- Jumps 1/2 : 178 px (p75 230, p90 288) ; angles : aller-retour 44 %, triangle 34 %, carre 13 %, large 7 %, lineaire 1 % ; rotation meme sens 56 % ; accent x1.43
- Streams : espacement 60 px ; longueur p90 7 notes ; formes courbe 71%, zigzag 21%, lineaire 8%, empile 0%
- Sliders : 42 % des objets, kick sliders 31 % des sliders, courbes P/L/B 49 %/32 %/19 %, vitesse x1.2 ; combo moyen 3.2 -> nc "half"
- Rythme : 1/4 53%, 1/2 30%, 1/6 5%, 1/3 4% ; cellules favorites : `x.x.` `s---` `s--.` `s-s-` `x.s-` `xxxx`

### lahphnya (4+) — 86 diff(s), 7.8* median (4.3–9.4), BPM median 200
- Reglages : AR 10, OD 8, CS 4, HP 4, SM 2.1 ; 5.7 objets/s ; styles : hybride 37, stream 29, jump 11, tech 9
- Jumps 1/2 : 251 px (p75 314, p90 366) ; angles : aller-retour 52 %, triangle 35 %, carre 8 %, large 4 %, lineaire 1 % ; rotation meme sens 71 % ; accent x1.33
- Streams : espacement 65 px ; longueur p90 9 notes ; formes courbe 90%, lineaire 8%, zigzag 3%, empile 0%
- Sliders : 29 % des objets, kick sliders 21 % des sliders, courbes P/L/B 53 %/25 %/22 %, vitesse x1.14 ; combo moyen 6.5 -> nc "measure"
- Rythme : 1/2 52%, 1/4 41%, 1/3 3%, 1/1 2% ; cellules favorites : `x.x.` `s--.` `x.xx` `xxxx` `s---` `x.s-`

### Astronic (4+) — 68 diff(s), 6.5* median (3.8–8.5), BPM median 195
- Reglages : AR 9.5, OD 9, CS 4, HP 5.5, SM 1.84 ; 6.0 objets/s ; styles : stream 56, hybride 6, tech 4, jump 2
- Jumps 1/2 : 173 px (p75 211, p90 252) ; angles : aller-retour 48 %, triangle 39 %, carre 9 %, large 3 %, lineaire 1 % ; rotation meme sens 56 % ; accent x1.30
- Streams : espacement 49 px ; longueur p90 13 notes ; formes courbe 81%, lineaire 18%, empile 0%, zigzag 0%
- Sliders : 32 % des objets, kick sliders 21 % des sliders, courbes P/L/B 30 %/60 %/10 %, vitesse x0.99 ; combo moyen 5.2 -> nc "pattern"
- Rythme : 1/4 62%, 1/2 30%, 1/3 5%, 1/1 1% ; cellules favorites : `s--.` `xxxx` `s---` `x.x.` `-.x.` `x.s-`

### Luscent (4+) — 62 diff(s), 5.9* median (3.9–9.2), BPM median 174
- Reglages : AR 9, OD 8, CS 4, HP 5, SM 1.7 ; 5.1 objets/s ; styles : stream 31, hybride 18, jump 8, tech 5
- Jumps 1/2 : 173 px (p75 220, p90 267) ; angles : aller-retour 35 %, triangle 29 %, carre 18 %, large 15 %, lineaire 3 % ; rotation meme sens 64 % ; accent x1.41
- Streams : espacement 44 px ; longueur p90 10 notes ; formes courbe 81%, lineaire 12%, zigzag 6%, empile 1%
- Sliders : 23 % des objets, kick sliders 9 % des sliders, courbes P/L/B 47 %/12 %/41 %, vitesse x1 ; combo moyen 5.1 -> nc "pattern"
- Rythme : 1/4 49%, 1/2 43%, 1/3 3%, 1/1 2% ; cellules favorites : `x.x.` `s--.` `xxxx` `s---` `x.xx` `xxx.`

### DeviousPanda (4+) — 61 diff(s), 6.8* median (4.5–8.9), BPM median 170
- Reglages : AR 9.3, OD 9, CS 4, HP 5, SM 2.2 ; 5.6 objets/s ; styles : tech 32, stream 20, hybride 4, standard 3, jump 2
- Jumps 1/2 : 177 px (p75 230, p90 290) ; angles : aller-retour 36 %, triangle 30 %, carre 14 %, large 11 %, lineaire 8 % ; rotation meme sens 70 % ; accent x1.43
- Streams : espacement 55 px ; longueur p90 8 notes ; formes courbe 86%, zigzag 9%, lineaire 5%, empile 0%
- Sliders : 36 % des objets, kick sliders 42 % des sliders, courbes P/L/B 59 %/23 %/19 %, vitesse x1.11 ; combo moyen 2.8 -> nc "half"
- Rythme : 1/4 52%, 1/2 17%, 1/6 9%, 1/3 7% ; cellules favorites : `x.x.` `s-s-` `xxxx` `s---` `s--x` `x.xx`

### gwb (4+) — 80 diff(s), 6.7* median (4.4–15.5), BPM median 230
- Reglages : AR 9.7, OD 9.4, CS 3.6, HP 4, SM 1.7 ; 4.6 objets/s ; styles : jump 56, stream 19, hybride 3, tech 2
- Jumps 1/2 : 242 px (p75 289, p90 335) ; angles : aller-retour 67 %, triangle 30 %, carre 2 %, large 1 %, lineaire 0 % ; rotation meme sens 66 % ; accent x1.20
- Streams : espacement 284 px ; longueur p90 10 notes ; formes courbe 88%, zigzag 12%, lineaire 0%
- Sliders : 40 % des objets, kick sliders 16 % des sliders, courbes P/L/B 43 %/31 %/26 %, vitesse x1.06 ; combo moyen 3.4 -> nc "half"
- Rythme : 1/2 68%, 1/4 25%, 1/1 3%, autre 1% ; cellules favorites : `s--.` `x.x.` `s---` `-.x.` `---.` `-.s-`

### SkyFlame (4+) — 64 diff(s), 7.1* median (3.7–8.6), BPM median 193
- Reglages : AR 9.6, OD 9.2, CS 4, HP 5.4, SM 1.9 ; 4.8 objets/s ; styles : jump 29, hybride 24, slider/flow 5, stream 3, tech 3
- Jumps 1/2 : 221 px (p75 268, p90 313) ; angles : aller-retour 46 %, triangle 43 %, carre 8 %, large 3 %, lineaire 0 % ; rotation meme sens 65 % ; accent x1.23
- Streams : espacement 52 px ; longueur p90 7 notes ; formes courbe 88%, lineaire 9%, zigzag 2%, empile 1%
- Sliders : 30 % des objets, kick sliders 18 % des sliders, courbes P/L/B 57 %/32 %/11 %, vitesse x1.02 ; combo moyen 4.2 -> nc "pattern"
- Rythme : 1/2 66%, 1/4 29%, 1/1 3%, 1/3 1% ; cellules favorites : `x.x.` `s--.` `s---` `x.s-` `-.x.` `xxxx`

### Natsu (4+) — 41 diff(s), 5.7* median (4.2–8.6), BPM median 195
- Reglages : AR 9, OD 8, CS 4, HP 5.7, SM 1.8 ; 4.0 objets/s ; styles : stream 14, tech 10, hybride 8, jump 8, standard 1
- Jumps 1/2 : 164 px (p75 201, p90 241) ; angles : aller-retour 42 %, triangle 39 %, carre 10 %, large 6 %, lineaire 2 % ; rotation meme sens 63 % ; accent x1.21
- Streams : espacement 50 px ; longueur p90 9 notes ; formes courbe 87%, lineaire 12%, zigzag 1%, empile 0%
- Sliders : 40 % des objets, kick sliders 13 % des sliders, courbes P/L/B 45 %/42 %/12 %, vitesse x1 ; combo moyen 3.7 -> nc "pattern"
- Rythme : 1/2 56%, 1/4 38%, 1/1 3%, 1/3 1% ; cellules favorites : `s--.` `x.x.` `s---` `xxxx` `x.s-` `-.x.`

### gazimal (4+) — 76 diff(s), 7.0* median (4.6–9.4), BPM median 180
- Reglages : AR 9.4, OD 9, CS 4, HP 5, SM 1.8 ; 5.4 objets/s ; styles : stream 33, tech 19, hybride 18, jump 4, standard 2
- Jumps 1/2 : 184 px (p75 230, p90 273) ; angles : aller-retour 37 %, triangle 40 %, carre 14 %, large 8 %, lineaire 1 % ; rotation meme sens 62 % ; accent x1.43
- Streams : espacement 52 px ; longueur p90 10 notes ; formes courbe 85%, empile 7%, lineaire 5%, zigzag 3%
- Sliders : 34 % des objets, kick sliders 38 % des sliders, courbes P/L/B 46 %/35 %/20 %, vitesse x1.2 ; combo moyen 4.4 -> nc "pattern"
- Rythme : 1/4 62%, 1/2 29%, 1/3 2%, 1/1 2% ; cellules favorites : `x.x.` `xxxx` `s---` `s-s-` `s--.` `x.s-`

### A r M i N (4+) — 57 diff(s), 5.6* median (4.1–6.6), BPM median 184
- Reglages : AR 9.2, OD 9, CS 3.8, HP 5.8, SM 1.8 ; 4.0 objets/s ; styles : jump 48, hybride 4, stream 3, standard 1, tech 1
- Jumps 1/2 : 215 px (p75 250, p90 283) ; angles : aller-retour 57 %, triangle 38 %, carre 4 %, large 0 %, lineaire 0 % ; rotation meme sens 65 % ; accent x1.16
- Streams : espacement 48 px ; longueur p90 6 notes ; formes courbe 88%, lineaire 12%
- Sliders : 36 % des objets, kick sliders 5 % des sliders, courbes P/L/B 45 %/40 %/14 %, vitesse x1 ; combo moyen 3.9 -> nc "pattern"
- Rythme : 1/2 80%, 1/4 15%, autre 2%, 1/1 2% ; cellules favorites : `x.x.` `s--.` `s---` `x.s-` `-.x.` `-.s-`

### Oriental (4+) — 68 diff(s), 6.0* median (3.8–10.5), BPM median 192
- Reglages : AR 9, OD 8, CS 4, HP 2, SM 1.6 ; 11.2 objets/s ; styles : stream 63, jump 2, slider/flow 2, tech 1
- Jumps 1/2 : 122 px (p75 143, p90 173) ; angles : aller-retour 4 %, triangle 14 %, carre 25 %, large 57 %, lineaire 1 % ; rotation meme sens 65 % ; accent x1.23
- Streams : espacement 8 px ; longueur p90 577 notes ; formes empile 100%
- Sliders : 0 % des objets, kick sliders 3 % des sliders, courbes P/L/B 83 %/7 %/10 %, vitesse x1 ; combo moyen 14.9 -> nc "measure"
- Rythme : 1/4 97%, 1/2 2%, 1/3 1%, 1/1 0% ; cellules favorites : `xxxx` `x...` `s--.` `s---` `---.` `x.x.`

### Seni (4+) — 62 diff(s), 7.2* median (3.9–9.0), BPM median 214
- Reglages : AR 9.6, OD 9.2, CS 4, HP 5, SM 1.9 ; 5.4 objets/s ; styles : jump 32, stream 16, hybride 12, standard 1, slider/flow 1
- Jumps 1/2 : 227 px (p75 290, p90 355) ; angles : aller-retour 56 %, triangle 37 %, carre 5 %, large 1 %, lineaire 0 % ; rotation meme sens 68 % ; accent x1.20
- Streams : espacement 45 px ; longueur p90 11 notes ; formes courbe 92%, lineaire 6%, empile 2%
- Sliders : 23 % des objets, kick sliders 6 % des sliders, courbes P/L/B 39 %/35 %/26 %, vitesse x1.01 ; combo moyen 4.0 -> nc "pattern"
- Rythme : 1/2 49%, 1/4 48%, 1/1 1%, 1/3 1% ; cellules favorites : `x.x.` `s--.` `xxxx` `s---` `-.x.` `x.s-`

### Hayakou (4+) — 72 diff(s), 7.9* median (4.9–12.5), BPM median 240
- Reglages : AR 10, OD 10, CS 3.8, HP 4, SM 2.1 ; 5.6 objets/s ; styles : jump 46, stream 12, hybride 6, tech 5, standard 2, slider/flow 1
- Jumps 1/2 : 263 px (p75 322, p90 366) ; angles : aller-retour 70 %, triangle 27 %, carre 2 %, large 1 %, lineaire 0 % ; rotation meme sens 62 % ; accent x1.18
- Streams : espacement 76 px ; longueur p90 14 notes ; formes courbe 82%, zigzag 12%, lineaire 6%, empile 1%
- Sliders : 30 % des objets, kick sliders 15 % des sliders, courbes P/L/B 36 %/47 %/17 %, vitesse x1 ; combo moyen 2.7 -> nc "half"
- Rythme : 1/2 63%, 1/4 28%, 1/1 4%, 1/3 2% ; cellules favorites : `x.x.` `s--.` `s---` `xxxx` `s-s-` `x...`

### Kuki (4+) — 68 diff(s), 5.3* median (4.0–7.5), BPM median 188
- Reglages : AR 9.2, OD 9, CS 3.8, HP 5, SM 1.8 ; 3.9 objets/s ; styles : jump 59, stream 3, tech 2, hybride 2, slider/flow 1, standard 1
- Jumps 1/2 : 212 px (p75 255, p90 291) ; angles : aller-retour 61 %, triangle 36 %, carre 3 %, large 1 %, lineaire 0 % ; rotation meme sens 65 % ; accent x1.13
- Streams : espacement 100 px ; longueur p90 6 notes ; formes courbe 79%, zigzag 16%, lineaire 5%
- Sliders : 41 % des objets, kick sliders 5 % des sliders, courbes P/L/B 49 %/39 %/13 %, vitesse x0.95 ; combo moyen 4.2 -> nc "pattern"
- Rythme : 1/2 79%, 1/4 14%, 1/1 2%, autre 2% ; cellules favorites : `s--.` `x.x.` `s---` `-.x.` `x.s-` `-.s-`

### Smoke (4+) — 40 diff(s), 5.5* median (4.1–6.6), BPM median 190
- Reglages : AR 9.2, OD 9, CS 3.8, HP 5.4, SM 1.8 ; 3.9 objets/s ; styles : jump 36, stream 2, tech 1, slider/flow 1
- Jumps 1/2 : 208 px (p75 253, p90 301) ; angles : aller-retour 60 %, triangle 33 %, carre 4 %, large 3 %, lineaire 0 % ; rotation meme sens 64 % ; accent x1.16
- Streams : espacement 169 px ; longueur p90 5 notes ; formes courbe 92%, zigzag 8%
- Sliders : 49 % des objets, kick sliders 6 % des sliders, courbes P/L/B 48 %/32 %/20 %, vitesse x0.96 ; combo moyen 4.4 -> nc "pattern"
- Rythme : 1/2 76%, 1/4 14%, autre 6%, 1/1 2% ; cellules favorites : `s--.` `x.x.` `s---` `-.x.` `x.s-` `---.`

### Lune (4+) — 12 diff(s), 4.6* median (4.3–7.1), BPM median 138
- Reglages : AR 9, OD 7, CS 4, HP 6, SM 2.2 ; 3.5 objets/s ; styles : tech 6, stream 4, standard 1, jump 1
- Jumps 1/2 : 166 px (p75 216, p90 260) ; angles : aller-retour 22 %, triangle 30 %, carre 24 %, large 21 %, lineaire 3 % ; rotation meme sens 57 % ; accent x1.50
- Streams : espacement 64 px ; longueur p90 6 notes ; formes courbe 83%, zigzag 15%, empile 2%
- Sliders : 45 % des objets, kick sliders 28 % des sliders, courbes P/L/B 51 %/33 %/16 %, vitesse x1.05 ; combo moyen 2.8 -> nc "half"
- Rythme : 1/4 49%, 1/2 20%, 1/3 19%, 1/8 5% ; cellules favorites : `s---` `s-s-` `x.x.` `s--x` `x.s-` `xxxx`

### toybot (4+) — 53 diff(s), 5.9* median (4.5–8.6), BPM median 200
- Reglages : AR 9.2, OD 8, CS 4, HP 5, SM 1.8 ; 4.2 objets/s ; styles : tech 18, jump 17, stream 10, hybride 7, standard 1
- Jumps 1/2 : 169 px (p75 213, p90 266) ; angles : aller-retour 40 %, triangle 33 %, carre 15 %, large 10 %, lineaire 2 % ; rotation meme sens 60 % ; accent x1.41
- Streams : espacement 47 px ; longueur p90 7 notes ; formes courbe 82%, lineaire 10%, zigzag 7%, empile 1%
- Sliders : 44 % des objets, kick sliders 19 % des sliders, courbes P/L/B 46 %/34 %/20 %, vitesse x1 ; combo moyen 3.7 -> nc "pattern"
- Rythme : 1/2 53%, 1/4 38%, 1/1 4%, 1/3 3% ; cellules favorites : `s--.` `s---` `x.x.` `-.x.` `x.s-` `---.`

