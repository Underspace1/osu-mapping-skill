# Théorie du mapping osu!standard

Ce document explique *comment on mappe* et *pourquoi*, avec des chiffres mesurés sur la bibliothèque de l'utilisateur (27 739 difficultés osu!standard analysées, voir `stats-bibliotheque.md` pour les tableaux complets). Les règles officielles citées viennent des Ranking Criteria du wiki osu!.

## Sommaire
1. Le temps : BPM, mesures, snaps
2. L'espace : terrain, rayon, distance spacing (DS)
3. Le principe central : rythme ⇄ espacement ⇄ emphase
4. Jumps (et types d'aim)
5. Streams, bursts et stamina
6. Sliders
7. New combos, hitsounds, kiai, pauses
8. Niveaux de difficulté (tiers) – valeurs de référence
9. Les leviers d'agressivité / de brutalité
10. Styles de maps et recettes

---

## 1. Le temps : BPM, mesures, snaps

- **BPM** : battements par minute. Un temps (beat) dure `60000 / BPM` ms. Un point rouge (*uninherited timing point*) fixe le BPM, l'offset (ms du premier temps fort) et la signature (souvent 4/4). Un point rouge **remet le compteur de mesure à zéro**.
- **Mesure** : 4 temps en 4/4. Le 1er temps (*downbeat*) est le plus fort ; en musique pop/rock, la caisse claire tombe sur les temps 2 et 4 (*backbeat*).
- **Snap / diviseur** : position d'une note sur la grille. 1/1 = chaque temps, 1/2 = chaque demi-temps (croches), 1/4 = doubles croches, 1/3 et 1/6 = ternaire (triolets, swing), 1/8 = très rapide (souvent des « bursts » de batterie ou des fills).
- **Ce qu'on mappe** : chaque cercle / tête de slider doit tomber sur un son distinct (percussion, note de mélodie, syllabe de chant). Les mappeurs choisissent une *couche* à suivre selon la section : batterie dans les parties énergiques, chant ou mélodie dans les parties calmes. Une diff difficile suit plus de sons (plus de 1/4) qu'une diff facile.

Répartition des écarts rythmiques mesurée (entre fin d'un objet et début du suivant) :

| Tier | 1/1 | 1/2 | 1/4 | 1/3+1/6 |
|---|---|---|---|---|
| A (AR<8, Normal/Hard) | 35 % | 46 % | 9 % | 1 % |
| B (AR 8–8.9, Hard/Insane) | 6 % | 57 % | 31 % | 2 % |
| C (AR 9–9.4, Insane) | 3 % | 51 % | 40 % | 3 % |
| D (AR 9.5–9.9, Extra) | 2 % | 34 % | 55 % | 5 % |
| E (AR 10+, Extreme) | 2 % | 33 % | 57 % | 5 % |

→ Plus c'est dur, plus le 1/4 domine. Au-dessus d'AR 9.5, plus de la moitié des enchaînements sont des 1/4.

## 2. L'espace : terrain, rayon, DS

- **Terrain** : x ∈ [0, 512], y ∈ [0, 384] (pixels osu!). Centre (256, 192). Aucun objet ne doit sortir de l'écran.
- **Rayon d'un cercle** : `r = 54.4 − 4.48 × CS`. CS4 → r ≈ 36.5 px (diamètre 73). CS 3.5 → r ≈ 38.7. CS 5 → r ≈ 32.
- Deux cercles se **touchent** à distance `2r`. En dessous ils se **chevauchent**, au-dessus il y a un **espace**.
- **Distance spacing (DS)** : le multiplicateur de l'éditeur. Distance « normale » pour un écart de *b* temps = `DS × b × SliderMultiplier × 100 × SV`. Le DS lie l'espace au temps : à DS constant, la vitesse du curseur est constante (*time-distance equality*). Les diffs faciles restent en DS constant (Easy 0.8–1.2×, Normal 0.8–1.3× selon les Ranking Criteria) ; à partir des Insane, on **casse volontairement** le DS pour créer des jumps.
- **Vitesse de curseur** (px/ms) = distance / temps. C'est ce qui fait la difficulté d'aim. Mesuré sur la bibliothèque, la **distance** médiane des jumps 1/2 en AR ≥ 9 reste ~185–195 px quel que soit le BPM (de 120 à 260 BPM) : c'est donc la **vitesse** qui augmente avec le BPM. Pour une map plus rapide, on n'a pas besoin d'écarter davantage.

## 3. Le principe central : rythme ⇄ espacement ⇄ emphase

1. **L'espacement doit traduire le rythme** : un écart temporel plus court se lit comme plus proche. Un stream (1/4) est serré, un jump (1/2) est large, un 1/1 encore plus. Ne jamais donner le même espacement à deux rythmes différents dans une même phrase (règle Hard explicite dans les Ranking Criteria), sinon le joueur ne peut pas lire le rythme.
2. **L'espacement traduit l'intensité de la musique** : la section calme a des jumps courts, le refrain/le drop a les jumps les plus larges. Dans la bibliothèque, le ratio d'espacement entre deux jumps consécutifs a une médiane de 1.00 mais un p10–p90 de 0.72–1.50 dans les Insane/Extra : les mappeurs varient de ±30–50 % pour **accentuer** les sons forts (kick, caisse claire, crash, syllabe accentuée).
3. **Emphase** : grands sauts, angles brusques, new combo, finish/crash, changement de direction : tout ce qui rend une note « plus forte » doit tomber sur les sons les plus forts. Les sons faibles reçoivent des mouvements doux (petits sauts, angles ouverts, sliders).
4. **Cohérence** : un même motif musical répété → un même motif visuel (ou une variation lisible). Les patterns qui reviennent rendent la map apprenable.

## 4. Jumps (et types d'aim)

Un **jump** = deux objets cliqués nettement plus éloignés que ce que le rythme ferait attendre ; en pratique un écart **1/2** avec une distance > ~2.4 r (non chevauchants). Distances 1/2 mesurées (médiane, p75, p90) :

| Tier | médiane | p75 | p90 | vitesse médiane |
|---|---|---|---|---|
| A | 102 px | 122 | 161 | 0.55 px/ms |
| B | 128 px | 175 | 225 | 0.73 |
| C (Insane) | 177 px | 221 | 269 | 1.11 |
| D (Extra) | 212 px | 270 | 333 | 1.49 |
| E (Extreme) | 238 px | 306 | 373 | 1.92 |

**Cross-screen** = jump > ~300 px (traverse l'écran). Réservé aux Expert/Extra selon les Ranking Criteria.

### Formes de jumps (angle au sommet = angle formé par note précédente → note → note suivante)
| Forme | angle au sommet | « virage » du curseur | sensation |
|---|---|---|---|
| **Aller-retour / back-and-forth / sharp** | < 40° | 140–180° | *snap aim* pur, le plus agressif, très courant en Extra |
| **Triangle** | 40–75° (≈60°) | ~120° | snap, très lisible, boucle en 3 notes |
| **Carré** | 75–105° (≈90°) | 90° | intermédiaire, boucle en 4 notes |
| **Étoile (pentagramme)** | ≈36° | 144° | 5 notes, aim technique |
| **Angle large / flow** | 105–150° | 30–75° | *flow aim*, le curseur continue sa course |
| **Linéaire** | > 150° | < 30° | flow très rapide, souvent en accélération |

Distribution mesurée des angles :

| Tier | <40° | 40–75° | 75–105° | 105–150° | >150° |
|---|---|---|---|---|---|
| A | 13 % | 22 % | 28 % | 30 % | 7 % |
| B | 30 % | 30 % | 19 % | 16 % | 4 % |
| C | 44 % | 35 % | 12 % | 7 % | 2 % |
| D | 50 % | 35 % | 9 % | 5 % | 1 % |
| E | 56 % | 32 % | 7 % | 4 % | 1 % |

→ Plus la map est dure, plus les angles sont **fermés** (snap aim). Les maps faciles coulent (angles ouverts).
→ Les jumps ne reviennent presque jamais exactement sur une note récente (2–4 %) : un « aller-retour » se déplace progressivement, il ne fait pas du ping-pong sur deux points fixes.
→ Le sens de rotation est le même pour ~60–68 % des enchaînements (triangles/carrés qui tournent dans un sens), et alterne (zigzag) pour le reste.

### Types d'aim (ce que travaille la map)
- **Snap aim** : angles fermés, arrêts nets → triangles serrés, aller-retours, carrés.
- **Flow aim** : angles ouverts, le curseur garde son élan → courbes, angles larges, sliders orientés dans le sens du mouvement.
- **Anti-flow** (wiki : changement brusque de direction ou de vitesse à contre-sens du mouvement naturel) : outil d'emphase, à doser.
- **Précision** : CS élevé (CS 5+ = petits cercles), petits jumps précis, empilements.
- **Alt / finger control** : 1/4 espacés ou rythmes irréguliers qui forcent à alterner les touches de façon contrôlée.
- **Tech / reading** : changements de SV, rythmes 1/3–1/6, sliders complexes, overlaps et motifs surprenants.

## 5. Streams, bursts et stamina

Vocabulaire (longueur en notes 1/4 consécutives) :
- **Double** (2), **triple** (3), **quintuple/burst** (5) – bursts = 3 à ~8 notes.
- **Stream court** 9–16, **stream long** 17–32, **deathstream** > 32.

Longueurs mesurées (p75 / p90) : Insane 5 / 7, Extra 6 / 11, Extreme 9 / 17. La médiane reste 3–4 : **la majorité des 1/4 sont des triples et bursts**, les longs streams sont des moments forts.

### Espacement des streams (streams ≥ 6 notes, en rayons r ; CS4 → ×36.5 px)
| Tier | p25 | médiane | p75 | p90 |
|---|---|---|---|---|
| C | 1.01 r (37 px) | 1.35 r (49 px) | 1.84 r (67 px) | 2.66 r (97 px) |
| D | 1.21 r (44 px) | 1.62 r (59 px) | 2.16 r (79 px) | 2.87 r (105 px) |
| E | 0.94 r | 1.50 r | 2.68 r | 8.0 r (« 1/4 jumps ») |

Classification :
- **Empilé / stacked** (≈ 0 px) : rare (1–2 % en Insane+), surtout pour doubles et triples.
- **Serré / overlapping** (< 1 r) : stream « classique » d'Insane, facile à lire, très bon pour la stamina pure.
- **Normal** (1–2 r) : les cercles se recouvrent partiellement, c'est la norme Extra.
- **Spaced stream** (> 2 r, cercles qui ne se touchent plus) : stream + aim. Au-delà de ~4 r on parle de **1/4 jumps / jump-streams** (cf. les « pedri packs » de la bibliothèque, jusqu'à 30 r).

### Formes de streams (≥ 6 notes)
| Forme | Insane | Extra | Extreme | description |
|---|---|---|---|---|
| **Courbe** | 82 % | 87 % | 86 % | arc ou S, virage constant ~10–20°/note, change de sens toutes les 6–12 notes |
| **Linéaire** | 10 % | 6 % | 7 % | ligne droite, très rapide à lire ; souvent « coupée » au bord |
| **Zigzag** | 6 % | 6 % | 5 % | alternance gauche/droite, demande du contrôle |
| **Empilé** | 2 % | 1 % | 2 % | |

Autres variantes classiques : **cut stream** (lignes coupées par des virages brusques), **square/triangle stream** (virages de 90°/120° toutes les 3–4 notes), **circle stream** (boucle complète), **stream qui accélère** (espacement croissant vers le temps fort), **stream → jump** (sortie de stream sur un grand saut sur le temps fort).

### Stamina
La stamina = capacité à tenir la densité de 1/4 longtemps. Leviers : longueur des streams, nombre de streams dans une section, pauses entre eux, BPM. Mesures utiles : objets/seconde moyen (Insane 4.2, Extra 5.5, Extreme 6.3) et pic sur 5 s. Une map « stamina » enchaîne des streams de 16–32 avec très peu de repos ; une map « burst » utilise des 3–8 au milieu de jumps.

## 6. Sliders

- **Vitesse** : `SliderMultiplier` (SM) × SV local (point vert). SM médian : A 1.1, B 1.5, C 1.8, D 1.9, E 2.0. Longueur en px = durée en temps × SM × 100 × SV.
- **Durée d'un passage** : A médiane 1 temps, B 1/2, C–E 1/2 (p25 = 1/4).
- **Courbes** (types dans le .osu) : `P` arc de cercle (~45–50 %), `L` ligne (~33–37 %), `B` Bézier pour S, vagues, formes libres (~16–22 %). 2 points de contrôle en médiane.
- **Kick slider** : slider très court (1/4) suivi d'un saut : « kick » sur un son sec, très courant dans les maps modernes (style Sotarks, très présent dans la bibliothèque : 845 diffs de Sotarks).
- **Reverse (repeat) slider** : aller-retour, souvent pour un son répété (1/4 ou 1/2). Les **buzz sliders** (beaucoup de retours très courts) traduisent un roulement/vibrato.
- **Slider jumps** : la fin de slider est loin de la note suivante (médiane 4–5 r en Insane+) : le slider sert d'élan et le joueur doit sauter à la sortie.
- **SV** : changer la vitesse des sliders (points verts) suit l'intensité : sliders rapides dans les parties intenses, lents dans les parties calmes. Médiane du nombre de changements de SV par map : 2 (A) à 40 (D) ; les maps tech en ont des centaines.
- Rôle musical : un slider représente un son **tenu** (note longue, voix tenue). On évite de mettre un slider sur un son sec qui demanderait un clic, sauf kick slider.

## 7. New combos, hitsounds, kiai, pauses

- **New combo (NC)** : découpe visuelle en phrases. Diffs faciles : NC à chaque mesure (≈ 86 % des NC sur le 1er temps en tier A). Plus dur : combos plus courts (médiane ~4 objets en Insane/Extra) et NC à chaque motif (triangle, burst, début de stream), seulement 40 % sur le 1er temps en Extra. Un NC = une emphase visuelle.
- **Hitsounds** : clap sur 2 et 4 (caisse claire), finish sur les crashs/temps forts du refrain, whistle pour la mélodie. Le générateur pose des claps 2/4 et des finishs aux débuts de section/kiai (`"hitsounds": "auto"`).
- **Kiai** : partie « refrain/drop », visuellement mise en avant ; c'est aussi la section la plus intense de la map.
- **Pauses (breaks)** : ajoutées automatiquement pour les silences ≥ 5 s.

## 8. Niveaux de difficulté – valeurs de référence

Médianes mesurées dans la bibliothèque (tiers par AR) + plages des Ranking Criteria :

| Tier | AR | CS | OD | HP | SM | obj/s | jump 1/2 | stream ≥6 | combo moyen |
|---|---|---|---|---|---|---|---|---|---|
| Easy (RC) | ≤ 5 | ≤ 4 | 1–3 | 1–3 | ~1.0 | ~1 | — (DS 0.8–1.2) | aucun | mesure |
| Normal (RC) | 4–6 | ≤ 5 | 3–5 | 3–5 | 1.0–1.3 | ~1.5 | — (DS 0.8–1.3) | aucun | mesure |
| A Hard | 6–8 | 3.2 | 4 | 3.5 | 1.1 | 1.9 | 102 px | aucun (≤ 5 notes) | 4.4 |
| B Hard/Insane | 8–8.9 | 4 | 7 | 5 | 1.5 | 3.2 | 128 px | 1.25 r | 4.3 |
| C Insane | 9–9.4 | 4 | 8.5 | 5 | 1.8 | 4.2 | 177 px | 1.35 r | 4.1 |
| D Extra | 9.5–9.9 | 4 | 9.2 | 5 | 1.9 | 5.5 | 212 px | 1.62 r | 3.9 |
| E Extreme | 10+ | 4 | 9.9 | 4 | 2.0 | 6.3 | 238 px | 1.5 r | 3.8 |

Rappels des Ranking Criteria : Hard = surtout 1/2, 1/4 occasionnel, pas de stream > 5 notes ; Insane = 1/4 courant, les cross-screen restent rares ; Expert = tout est permis tant que c'est lisible. Les écarts ≤ 1/2 (Hard) ou ≤ 1/4 (Insane) ne doivent pas se recouvrir entièrement (pas d'empilement ambigu).

## 9. Les leviers d'agressivité / de brutalité

Pour rendre une map **plus agressive**, monter un ou plusieurs leviers (et les baisser pour une map plus douce) :

| Levier | doux | standard | agressif | brutal |
|---|---|---|---|---|
| Distance des jumps 1/2 | p25 du tier | médiane | p75 | p90 / cross-screen |
| Angles | larges (flow) | mix triangle + large | triangles + aller-retours | aller-retours très fermés + anti-flow |
| Accent sur temps forts | ×1.0 | ×1.15 | ×1.25 | ×1.4 + NC |
| Densité 1/4 | bursts 3 | bursts 3–5 | streams 9–16 | streams 17–32+, deathstreams |
| Espacement des streams | < 1 r | 1–1.5 r | 1.5–2.5 r | > 2.5 r (spaced) |
| Forme des streams | courbe douce | courbe/S | zigzag, cut | zigzag espacé, square |
| Sliders | longs, lents | 1/2 | kick sliders | kicks + slider jumps, SV élevé |
| Longueur des chaînes de jumps | 4–8 | 10–20 | 20–40 | 40+ sans répit |
| Repos | pauses fréquentes | 1 repos / 4 mesures | rare | aucun |
| AR / OD | bas du tier | médiane | haut | AR 10, OD 9.5+ |

La **progression** compte autant que le maximum : couplets plus calmes, montée en pré-refrain (espacement croissant via `jumpSpacingEnd`, streams qui accélèrent), pic au kiai, retombée après.

## 10. Styles de maps et recettes

- **Jump map (style « farm » / Sotarks)** : rythme 1/2 dominant (`x.x.` en boucle), triples sur les fills, kick sliders, jumps 200–300 px, angles fermés (aller-retours + triangles), NC toutes les 2 temps, sliders courts et rapides.
- **Stream map** : 1/4 dominant (`xxxx`), streams courbes de 16–32, jumps courts entre les streams, BPM 170–230, espacement 1.3–2 r. Variante **stamina** : deathstreams serrés. Variante **spaced streams** : 2–4 r.
- **Hybride** : alternance sections jumps / sections streams calquées sur la musique (couplet jumps, refrain streams ou l'inverse), bursts dans les jumps.
- **Tech** : 1/3–1/6, SV changeants, sliders complexes, rythmes irréguliers suivant la mélodie.
- **Flow / slider map** : beaucoup de sliders (> 50 %), angles larges, mouvement circulaire continu, peu de jumps durs. Typique des Hard et des maps « confort ».
- **Alt map** : 1/4 espacés irréguliers, doubles et triples isolés.

Exemples présents dans la bibliothèque de l'utilisateur (utiles pour `osu.ps1 analyze`/`inspect` comme modèles) :
- Jumps rapides : « va - jump pack 2 [Architecture] », « Various Artists - 500bpm Jump Pack », « Camellia - Kizuitara Shunkashuutou [Mekadon's Melodramatic Musical] ».
- Aller-retours (verticals) : « Various Artists - Jump Patterns Training [Verticals Highest Spacing] » (Dafiely).
- Flow / angles larges : « Yousei Teikoku - The Creator [Nyaten] », « DragonForce - Fallen World [Legend] ».
- Spaced streams / 1/4 jumps : les « pedri pack » (Learner_/xAsuna).
- Deathstreams / stamina : « DJ Sharpnel - WE LUV LAMA », « Oriental's Long Stream Practice ».
- Tech : « Slice The Cake - Odyssey to the West [The Pilgrim's Impetuous Illustration] ».
- Kick sliders : « ATA Compilation [CRAZY PSY TRANCE] ».
