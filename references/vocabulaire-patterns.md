# Vocabulaire du patterning osu!standard (jumps, streams, sliders)

Ce fichier sert à **parler comme un mappeur** : poser les bonnes questions, écrire un brief, analyser une map envoyée et décrire ce qu'on construit.

Sources :
- les termes de la communauté osu! (wiki osu!, guides de mapping, forums) ;
- la mesure de **3 960 diffs ≥ 4.5★** de la bibliothèque de l'utilisateur, faite avec `osu.ps1 jumpstyle` sans `-Path`. Le rapport complet est dans `osu-mapping-workspace\vocabulaire-report.md`, avec des exemples réels (fichier | ms) pour chaque terme, à ouvrir avec `preview -Measures 0.5`.

Le wiki osu! ne décrit presque pas les patterns : ses pages Jump et Stream sont des ébauches. Les définitions ci-dessous sont donc celles de l'usage, précisées par des chiffres mesurés.

## 1. Mots de base
- **Spacing** : distance entre deux objets. **DS** (distance snap) : spacing proportionnel au temps entre les objets. Un **jump** casse le DS en plaçant un objet nettement plus loin que ses voisins.
- **Snap** : rythme (1/1, 1/2, 1/4, 1/3, 1/6, 1/8).
- **Aim** : déplacements de curseur.
  - **snap aim** : sauts brusques, virages serrés ;
  - **flow aim** : mouvements continus en courbe.
- **Speed** : tapping rapide. **Stamina** : tenir un tapping rapide longtemps.
- **Alt** (alternate) : alterner deux doigts. Tout pattern en 1/4 se joue en alt.
- **Flow** : continuité du mouvement. **Antiflow** : un changement de direction voulu contre l'élan.
- **Emphase** : un saut plus grand, ou un NC, sur un son fort (temps 1, snare, crash).
- **Momentum** : l'élan créé par les sauts précédents. Un petit saut après plusieurs grands dans la même direction paraît plus dur.
- **NC** (new combo) : marque le début d'une phrase ou d'un pattern. Dans une speed-jump map, un NC toutes les 2 notes = chaque paire est un trait.
- **Overmapping** : mettre des notes que la musique ne justifie pas.

## 2. Jumps : les formes
On les classe par le **virage** entre deux sauts consécutifs : 0° = tout droit, 180° = demi-tour. On regarde aussi si le sens du virage alterne (va-et-vient) ou reste le même (rotation).

| terme | construction | mesure (bibliothèque, 8.5★+) |
|---|---|---|
| **back and forth / aller-retour** | A → B → A' : demi-tour, virage ≥ 150°. Linear back and forth : les allers-retours suivent une même ligne. | 33 % des sauts classés, la forme n°1 à tous les niveaux |
| **zigzag** | virage de 95–150° dont le sens alterne : la trajectoire avance en dents de scie | 12 % |
| **linear jumps / sauts linéaires** | virage < 30° : trois notes ou plus **alignées**, qui continuent dans la même direction. Une « chaîne linéaire » = au moins 3 sauts d'affilée tout droit. | rares (4 %, 2.5 chaînes par diff à 8.5★+) ; signature de Xaver, Ciyus Miapah, DeviousPanda, Mir |
| **triangle** | rotation de même sens, virage 100–140° : la note revient près de celle d'il y a 3 notes | 17–18 % |
| **square / carré** | rotation de même sens, virage 70–100° | 5–7 % ; signature de Dafiely, -Tynamo, Amai Chocolate |
| **star jumps / étoile** | rotation de même sens, virage 140–170° (pentagramme ≈ 144°) : grands sauts qui traversent le centre | 8 % ; signature de quantumvortex, Carbone, xAsuna |
| **courbe / vague** | virages < 95° : flow aim, cercles en arc | 5 % chacun ; plus fréquents en dessous de 7★ |
| **échelle (ladder)** | aller-retours parallèles : le même vecteur revient 2 sauts plus tard, et la paire suivante glisse à côté | 6.7 pour 100 sauts à 8.5★+ ; PENGUINS en a 30, quantumvortex 58 |
| **cross-screen** | saut qui couvre la majeure partie de l'écran (mesuré : ≥ 340 px) | 15 % des sauts à 8.5★+ ; Carbone 73 %, GranDSenpai 46 %, xAsuna 44 % |
| **wide angle / sharp angle** | sauts à virage faible ou fort : wide = plus fluide, sharp = snap aim | — |
| **oibon jump** | saut d'un bord à l'autre de l'écran (gauche ↔ droite) | variante du cross-screen |
| **anti-jump** | un stream dont l'espacement tombe à la moitié du précédent, pour un contraste | — |
| **speed jumps / 1/4 jumps** | chaque note en 1/4 est un saut (> 2.2 rayons) | 50 % des sauts à 8.5★+ |
| **jump chain / jump train** | longue suite de sauts sans pause | — |
| **spacing emphasis** | saut plus long sur le temps fort | — |

### Ce qui rend des jumps lisibles (règles de construction)
1. **Une forme, ça se répète.** Même vecteur, même virage, même espacement sur au moins 2 cycles. PENGUINS : aller-retours parallèles qui glissent. Une forme qui change à chaque note = « dans tous les sens ».
2. **Le NC marque le début d'une forme**, pas un changement au hasard. On met un NC par paire (speed jumps) ou par cycle de forme (triangle, carré, étoile).
3. **L'espacement monte dans la phrase** (crescendo) et redescend aux cassures. Exemple PENGUINS : 209 → 325 px en m024–m027.
4. **Les grands sauts vont avec les sons forts.** Cross-screen sur le drop et les crashs, sauts courts sur les passages faibles.
5. **Contraste long / rapide** : un trait de notes proches (rapide), puis un long saut de retour. Les deux doivent suivre une ligne lisible, par exemple un retour parallèle au trait précédent, jamais un angle quelconque.
6. **Transformer par blocs.** Pour changer la difficulté, on agrandit, réduit ou met en miroir toute une phrase, jamais un saut seul ni un combo seul.
7. **L'écran entier sert**, mais les grands sauts restent dans la continuité : un trait part d'un bord et va vers l'autre, le suivant repart parallèlement.

## 3. Streams
| terme | définition | mesure (8.5★+) |
|---|---|---|
| **triple** | 3 notes en 1/4 | 14 par diff |
| **burst** | 4–8 notes en 1/4 (la bibliothèque compte 3–5 et 6–8) | 22 par diff |
| **stream** | 9–31 notes à rythme constant (1/4 en général), alterné à deux doigts | 11 par diff |
| **deathstream** | stream de 32 notes ou plus : stamina | 2.4 par diff |
| **spaced stream / stream espacé** | stream dont les cercles ne se chevauchent pas (pas ≥ 1 diamètre) | 8–10 % des runs à 7.5★+ |
| **stacked stream / stream empilé** | notes (presque) les unes sur les autres | 18–35 % (surtout les petites diffs) |
| **cut stream / stream coupé** | stream « discontinu » : un saut au milieu alors que le rythme reste le même | 2 % |
| **variable spacing stream** | espacement qui change le long du stream, souvent en montant | — |
| **forme du stream** | linéaire (tout droit), courbe (arc, en S), zigzag, carré, triangle, spirale | courbe 65 %, linéaire 33 %, zigzag 2 % |
| **stream jumps** | streams si espacés qu'ils deviennent des speed jumps | voir speed jumps |
| **slider stream** | stream fait de petits sliders (kick sliders) au lieu de cercles | — |

Règles :
- **Entrée de burst à 60–80°.** Le pas fait environ ¼ du saut d'entrée, 3–4 notes (`bursts-tech-sliders.md`).
- **Une seule forme par stream** (pas d'arc qui casse en zigzag).
- **Le stream suit un vrai roulement** de batterie ou de synthé, sinon c'est de l'overmapping.

## 4. Sliders
- **kick slider** : slider court (≤ 1/2 temps) qui « kick » vers la note suivante. Les speed-jump maps en sont pleines (PENGUINS 218).
- **buzz slider** : slider à nombreux retours très courts.
- **reverse slider** : slider avec retour.
- **slider jump** : saut depuis la fin d'un slider.
- **slider art** : forme dessinée.
- **SV** (slider velocity) : vitesse des sliders. Les points verts la font varier : **SV changes**, base du style **tech**.
- **slider lent / long** : respiration dans une partie calme.

## 5. Voix de mappeurs (mesurées, diffs ≥ 6★)
Ce qui distingue chacun de la moyenne : à utiliser pour donner une identité à chaque diff d'un set.

| mappeur | signature |
|---|---|
| quantumvortex | étoiles 15 %, triangles 25 %, cross-screen 30 %, échelles fréquentes. Sur le mashup : 58 échelles parallèles. |
| Carbone | cross-screen 73 %, étoiles et triangles, combos de 2 |
| None1637 | triangles et étoiles, 48 % de 1/4 ; sur le mashup : linéaires 10 %, courbes, 1/2 à 330 px |
| xAsuna | étoiles 20 %, triangles 26 %, cross-screen 44 % |
| Sytho | 89 % de speed jumps, échelles 11.6 pour 100 |
| Hayakou / gwb / _aphantasia | aller-retours et étoiles, échelles fréquentes (10–12 pour 100) |
| Sotarks | zigzags 19 %, étoiles, peu de cross-screen |
| Dafiely | carrés 22 % + aller-retours 55 %, 1/2 uniquement |
| Xaver / Ciyus Miapah | linéaires (33 % / 18 %), streams longs, combos longs |
| DeviousPanda / Mir | linéaires, beaucoup de 1/4 |
| Lasse / Deca / gazimal | carrés, vagues et courbes : flow |
| nebuwua / -Tynamo / A L E P H | stream maps (700–1100 notes de stream par diff) |
| CursorDance (mashup) | aller-retours 58 %, virage médian 158° |
| pedri (mashup) | triangles 30 %, étoiles 21 %, combos de 6 |
| 1-2 Squares (mashup) | aller-retours **fixes** (112) + carrés 17 % |
| Extreme (mashup) | flow : courbes, virage médian 85°, petits 1/4 (98 px) |

## 6. Questions à poser (avec ce vocabulaire) quand la demande est floue
- **Type de jumps dominant** : aller-retours / échelles, linéaires cross-screen, étoiles et triangles, carrés, flow en courbes ?
- **Rythme des sauts** : speed jumps en 1/4, sauts en 1/2, ou mélange ?
- **Contraste** : alterner traits rapides et longs sauts ? cross-screen seulement sur les drops ?
- **Streams** : bursts/triples seulement, streams espacés, deathstreams, cut streams ?
- **Sliders** : kick sliders, sliders lents dans les calmes, SV variable (tech) ?
- **Identité d'un set** : une voix de mappeur par diff ? Lesquelles ?
- **Ressemblance** : fidèle à la map d'inspiration, ou réinterprétation libre ?
