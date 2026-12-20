# Format du plan JSON (entrée de `osu.ps1 generate`)

Le plan décrit la map section par section. Le générateur déroule le rythme, place les objets (géométrie des jumps / streams / sliders), pose new combos, hitsounds, points verts (SV, volume, kiai), pauses, puis écrit le `.osu` (et le `.osz`) et affiche un contrôle.

## Squelette complet

```json
{
  "reference": "C:\\...\\Songs\\<dossier>\\<diff de référence>.osu",
  "output": "<dossier de travail>\\osu-maps-generees\\Artiste - Titre (Claude) [Nom].osu",
  "osz": true,
  "seed": 1,
  "metadata": { "Creator": "Claude", "Version": "Nom de la diff", "Tags": "generated" },
  "difficulty": { "HP": 5, "CS": 4, "OD": 9, "AR": 9.5, "SM": 1.9, "tickRate": 1 },
  "sampleSet": "Soft",
  "stackLeniency": 0.7,
  "defaults": { "jumpSpacing": 200, "streamSpacing": 55, "nc": "half", "sliderShape": "mixed" },
  "sections": [
    { "name": "intro", "measure": 0, "measures": 8, "rhythm": "reference", "jumpShape": "wide", "jumpSpacing": 150 },
    { "name": "refrain", "measure": 24, "measures": 16, "kiai": true, "rhythm": ["x.x.|x.x.|x.x.|xxx."], "jumpShape": "backforth,triangle", "jumpSpacing": 230 }
  ]
}
```

- `reference` (recommandé) : une diff existante du même son. Fournit les points rouges (BPM/offset), l'audio, le fond, le PreviewTime, les métadonnées et, si demandé, le rythme (`"rhythm": "reference"`). Sans référence, fournir `"timing": [{"time": 1234, "bpm": 180, "meter": 4}]` et `"audio": "audio.mp3"` (+ `"audioDir"` pour le .osz).
- `output` : toujours dans `<dossier de travail>\osu-maps-generees\` (aucun fichier ailleurs). Ne jamais écrire dans le dossier Songs sans demande explicite.
- `osz: true` : crée en plus un `.osz` (zip .osu + audio + fond) — double-clic dessus = import dans osu!.
- `background` : chemin d'une image (ex. `osu-mapping-workspace\backgrounds\<nom>\bg.jpg` préparée par `osu.ps1 bg -Id`) ; remplace le fond de la référence dans le `.osu` et dans le `.osz` (plan et spread).
- `seed` : change la géométrie aléatoire. Changer le seed pour obtenir une variante.
- `defaults` : paramètres appliqués à toutes les sections (chaque section peut les surcharger).
- `style` : chemin d'un profil JSON (map envoyée par l'utilisateur via `osu.ps1 profile`, ou mappeur dans `references/profils/`). Ses `defaults` et sa `difficulty` servent de base ; tout ce que le plan précise passe devant. Ordre de priorité : style < `defaults` du plan < section.
- `spacingScale` : multiplie toutes les distances (jumps ×s, plafonnés à 400 px ; streams ×√s ; `ds` ×s). C'est ce que `spread` règle automatiquement pour viser une étoile ; à la main, utile pour durcir/adoucir toute une map d'un coup.

## Positionnement d'une section

| clé | rôle |
|---|---|
| `measure` | index global de mesure (celui de la colonne `mXXX` de `osu.ps1 inspect`) |
| `startMs` | alternative à `measure`, en ms |
| `measures` | durée en mesures (sinon `endMs`, sinon jusqu'à la section suivante) |
| `endMs` | fin en ms |

Les sections peuvent laisser des trous (silences) ; le kiai est automatiquement coupé à la fin d'une section non suivie.

## Rythme

### `"rhythm": "reference"`
Reprend exactement les objets de la référence dans la plage de la section (temps, sliders avec leur durée et leurs retours, spinners). Les positions sont recalculées avec les patterns de la section. Options :
- `"referenceFilter"` : `"all"` (défaut), `"halfs"`/`"no-streams"` (garde seulement ce qui tombe sur la grille 1/2 → diff plus facile), `"beats"` (seulement sur les temps → Normal), `"halfmeasures"` (temps 1 et 3 seulement → Easy).
- `"kiai": "reference"` recopie exactement les kiai de la référence dans la section (au lieu d'une section entièrement en kiai ou non).
- `"refSliders"` : `"keep"` (défaut), `"circles"` (tous les sliders deviennent des cercles → jump map), `"short-to-circles"` (sliders ≤ 1/2 temps → cercles).
- `"nc": "reference"` et `"hitsounds": "reference"` reprennent les NC / hitsounds de la référence.

### Grille écrite à la main
`"rhythm"` = une chaîne ou une liste de chaînes, concaténées puis **répétées** jusqu'à la fin de la section. Une case = 1/`divisor` de temps (`"divisor": 4` par défaut → 16 cases par mesure 4/4). `|` et espaces sont ignorés (lisibilité).

| symbole | objet |
|---|---|
| `x` | cercle |
| `o` + `-` | slider ; chaque `-` prolonge d'une case ; la fin tombe sur le dernier `-`. `o-` = 1/4 (kick slider), `o-.` / `o--.` = 1/4 / 1/2, `o---\|-...` = 1 temps |
| `r` + `-` | slider avec 1 retour (2 passages) — nombre de `-` pair |
| `z` + `-` | buzz slider (un passage par case) |
| `s` + `-` | spinner |
| `.` | rien |
| MAJUSCULE (`X`, `O`…) | force un new combo |

Attention en copiant une grille d'`inspect` : ses MAJUSCULES sont les new combos de la référence et deviennent des NC forcés. Mets la grille en minuscules si tu veux que la clé `nc` décide, ou garde-les volontairement.

C'est exactement la notation affichée par `osu.ps1 inspect` : on peut copier les grilles d'une référence et les modifier (ajouter un burst `xxx.` sur un fill, transformer `x.x.` en `xxxx` pour un stream, enlever des notes pour une diff plus facile). Les cases `3` (objets hors grille 1/4) de inspect ne sont pas reproductibles en grille 1/4 : pour ces passages, utiliser `"rhythm": "reference"` ou `"divisor": 3`/`6`.

`"sliderSlides": 2` transforme les `o` d'une section en sliders à retour quand leur longueur le permet.

Cellules rythmiques les plus fréquentes dans la bibliothèque (par temps) : `x.x.` (deux croches), `xxxx` (stream), `s--.` (slider 1/2), `s---` (slider 1 temps), `s-s-` (deux kick sliders), `x.s-` (cercle + kick), `xxx.` (triple), `x.xx` (croche + double), `s--x` (slider 3/4 + note).

## Géométrie : jumps

S'applique aux écarts de 1/2 temps et plus (et aux 1/3 isolés).

| clé | défaut | rôle |
|---|---|---|
| `jumpSpacing` | 4 r | distance en px d'un jump 1/2 (voir tableaux du tier) |
| `jumpSpacingEnd` | = jumpSpacing | rampe linéaire sur la section (montée en intensité) |
| `jumpShape` | `triangle` | `triangle`, `square`, `star`, `backforth`, `sharp`, `zigzag`, `wide`, `flow`, `linear`, `random` — ou une liste `"backforth,triangle,wide"` qui tourne tous les `shapeEvery` jumps |
| `shapeEvery` | 8 | nb de jumps avant de passer à la forme suivante de la liste |
| `accent` | 1.15 | multiplicateur de distance sur les temps listés dans `accentOn` |
| `accentOn` | `"1"` | temps accentués : `"1"`, `"1,3"`, `"2,4"` (caisse claire) |
| `slowGapFactor` | 1.1 | multiplicateur pour les écarts ≥ 1 temps |
| `jitter` | 0.06 | variation aléatoire ± de la distance |
| `drift` | 12 | rotation (degrés) appliquée à chaque tour de forme pour qu'elle se déplace |
| `backforthLen` | 4 | nb de jumps d'un aller-retour avant transition |
| `transitionFactor` | 1.1 | distance du saut qui quitte une forme bouclée |
| `allowOverlap` | false | autorise un jump à retomber sur une note récente |

**Placement par l'exemple** (par défaut, `"patterning": "library"`, dès que `osu-mapping-workspace\library-mesures.tsv` existe — `osu.ps1 libindex` le construit en ~30 s à partir de toute la bibliothèque) : pour chaque mesure du rythme à mapper, le générateur cherche dans les 2,8 millions de mesures de la bibliothèque celles qui ont **exactement la même grille rythmique** (mêmes cases, mêmes sliders, même durée), au niveau d'étoiles visé et à un BPM proche, et reprend la géométrie choisie par leur mappeur (distances, virages relatifs, forme et taille des sliders, new combos), tournée ou en miroir pour rester à l'écran sans chevauchement. Repli par demi-mesure, puis sur les motifs ci-dessous. Clés : `libraryStars` (niveau des mesures d'exemple ; le spread le règle tout seul sur la cible ; sinon déduit de l'AR), `libPrefer` (par section : `linear`, `triangle`, `backforth`, `square`, `flow`, `tech` — favorise, parmi les vraies mesures de même rythme, celles dont les virages correspondent ; `tech` = sliders à vitesse propre ou complexes, changements de direction brusques), `libSv` (true : reprend la vitesse propre de chaque slider d'exemple et pose les points verts — style tech), continuité automatique : les sauts de chaque mesure sont ramenés au niveau d'espacement courant de la section (±30 %), `"nc": "library"` (new combos des mappeurs d'exemple), `libraryPath` (autre index). La map de référence elle-même est exclue des exemples. `jumpShape`, `jumpSpacing`, `ds` sont ignorés pour les mesures placées par l'exemple ; `spacingScale` (réglé par le spread) multiplie leurs distances, et `sv` règle la longueur des sliders.

**Placement par motifs** (`"patterning": "motifs"` ; `"patterning": "free"` revient à l'ancien placement libre) : les formes `backforth`, `leftright`, `updown`, `triangle`, `square`, `squarex`, `star`, `pentagon`, `zigzag`, `linear` sont dessinées comme de vraies formes fermées (sommets fixes, parcourues 1 à 2 fois), une forme par groupe musical ; `flow`, `wide`, `random` restent en placement libre. Clés : `motifLength` (notes par forme ; défaut 4, carré 5, étoile 6, linéaire 3), `motifMove` (0.45 : part des formes qui se déplacent/tournent à chaque tour), `motifMirror` (0.3 : reprise en miroir de la forme précédente), `motifIrregular` (0.15 : irrégularité des sommets), `motifFree` (0.3 : part des groupes laissés en placement libre), `motifSpreadX`/`motifSpreadY` (125/95 px : dispersion des centres de formes autour de `motifCenterX/Y`), `flipEvery` (2 : inverser le sens de rotation toutes les N formes), `motifsPerShape` (1 : formes consécutives avant de passer à la suivante de la liste). Voir `patterns-jumps.md`.

Correspondance forme → angle au sommet : `sharp` 5–40°, `backforth` ≈ 12° (glisse progressivement), `zigzag` 30–70° alterné, `star` 36°, `triangle` 60°, `square` 90°, `random` 10–140°, `wide` 110–155°, `flow` 130–165°, `linear` ≈ 170–180°.

## Géométrie : streams et bursts

S'applique aux suites de notes à 1/4 (ou moins).

| clé | défaut | rôle |
|---|---|---|
| `streamSpacing` | 1.1 r | distance entre notes d'un stream (≥ 6 notes) |
| `streamSpacingEnd` | = streamSpacing | rampe à l'intérieur de chaque stream (stream qui accélère / ralentit) |
| `burstSpacing` | = streamSpacing | distance dans les runs ≤ 5 notes |
| `streamShape` | `curved` | `curved`, `wave`, `linear`, `zigzag`, `square`, `triangle`, `circle`, `cut`, `stacked` — ou une liste `"curved,zigzag"` : une forme par stream, à tour de rôle |
| `burstShape` | `curved` | idem pour les bursts (liste acceptée) |
| `edgePull` | 70 | près des bords (en px), les streams tournent doucement vers le centre au lieu de longer la bordure ; 0 = désactivé |
| `streamTurn` | 14 | virage par note (degrés) pour `curved`/`wave` |
| `waveLen` | 10 (`curved`) / 6 (`wave`) | nb de notes avant d'inverser la courbure |
| `zigzagAngle` | 100 | angle des zigzags |
| `streamSide` | 4 (6 pour `cut`) | nb de notes par côté pour `square`/`triangle`/`cut` |
| `streamCircleNotes` | 16 | notes par tour complet pour `circle` |
| `streamEntryTurn` | 0 | virage à l'entrée du stream |

## Géométrie : sliders

| clé | défaut | rôle |
|---|---|---|
| `sliderShape` | `mixed` | `curve` (arc P), `line` (L), `s` (Bézier en S), `mixed` (aléatoire entre les trois) |
| `maxSliderPx` | 300 | un slider plus long (ex. note tenue de plusieurs mesures dans la référence) est transformé en slider à retours de même durée, pour rester dans l'écran |
| `splitLongSliders` | true | désactive la règle ci-dessus |
| `sliderBend` | 0.22 | courbure relative |
| `sliderTurn` | 45 | écart max (degrés) entre la direction du slider et le mouvement en cours |
| `sv` | 1.0 | multiplicateur de vitesse de la section (point vert) |

La longueur est calculée pour respecter la durée du rythme : `durée(temps) × SM × 100 × sv`.

## Basse DS (Easy / Normal / Hard)

`"ds": 1.0` remplace jumps et streams par un espacement proportionnel au temps (distance = ds × temps × SM × 100 × sv), avec des virages doux (`flowMin`/`flowMax`, défaut 20–70° de virage). Utiliser `ds` 0.8–1.2 pour Easy/Normal, 1.1–1.5 pour Hard. `"dsEnd"` fait une rampe linéaire de `ds` à `dsEnd` sur la section. En mode `ds`, toutes les clés de jumps (`jumpShape`, `jumpSpacing`, `accent`…) sont ignorées ; `streamTurn` s'applique encore aux suites 1/4.

## Seed par section

`"seed"` posé dans une section (et pas seulement à la racine) réinitialise l'aléatoire au début de cette section : on peut régénérer un seul passage sans toucher au reste.

## Combos, sons, section

| clé | défaut | rôle |
|---|---|---|
| `nc` | `measure` | `measure`, `half` (toutes les 2 temps), `pattern` (mesure + début de chaque stream ≥ 6), `motif` (début de chaque forme de saut), `library` (new combos des mesures d'exemple — recommandé avec le placement par l'exemple), `reference` |
| `ncOnSection` | true | NC au début de chaque section |
| `maxCombo` | 16 | NC forcé au-delà |
| `kiai` | false | kiai sur la section |
| `volume` | 70 | volume des hitsounds |
| `sampleSet` | 0 | 0 = celui de [General], 1 Normal, 2 Soft, 3 Drum |
| `hitsounds` | `auto` | `auto` (clap 2/4, finish début de section + toutes les 2 mesures en kiai), `none`, `reference` |

## Format d'un spread (plusieurs difficultés : `osu.ps1 spread`)

Un spread = un plan normal (mêmes clés : `reference`, `style`, `metadata`, `defaults`, `sections`…) + les cibles. Le résultat est un seul `.osz` avec toutes les diffs.

```json
{
  "reference": "C:\\...\\Songs\\<dossier>\\<la diff la plus dense>.osu",
  "outputDir": "<dossier de travail>\\osu-maps-generees\\<Artiste - Titre>",
  "osz": true,
  "seed": 1,
  "style": "<chemin du skill>\\references\\profils\\Lasse (4+).json",
  "metadata": { "Creator": "Claude" },
  "range": [2, 10], "count": 5,
  "sections": [ { "name": "tout", "measure": 0, "endMs": 243500, "rhythm": "reference", "kiai": "reference" } ]
}
```

- Cibles : `"range": [min, max]` + `"count"` (réparties régulièrement), ou `"targets": [{"stars": 3.2, "name": "Hard"}, {"stars": 6, "name": "Extra", "defaults": {...}, "difficulty": {...}, "reference": "...", "style": "...", "referenceFilter": "halfs"}]` pour régler chaque diff.
- Pour chaque cible, le spread :
  1. choisit la **référence** : la plus facile des diffs du même son (même fichier audio) dont les étoiles ≥ cible − 0.3, sinon la plus dure (`"autoReference": false` pour toujours utiliser `reference`) ;
  2. prend AR/OD/HP/CS/SM dans une table par étoiles tirée de la bibliothèque (le plan et la cible peuvent les surcharger ; `"useStyleDifficulty": true` garde ceux du style) ;
  3. passe en espacement DS sous 4.5★ (`"dsBelow"`), en jumps au-dessus ; NC `measure` sous 4★, `half` au-dessus (sauf si précisé) ;
  4. choisit le filtre rythmique (`all` → `halfs` → `beats` → `halfmeasures`) et ajuste `spacingScale` entre `minScale` (0.6) et `maxScale` (2.2) par dichotomie, jusqu'à ±`tolerance`/2 (0.12 par défaut) des étoiles visées.
- Le log indique pour chaque diff : étoiles obtenues, référence et rythme utilisés, espacement, densité, et s'il y a un **plancher** (impossible d'être plus facile avec ce rythme) ou un **plafond** (impossible d'être plus dur : la référence n'est pas assez dense ; il faut des grilles plus denses, plus de streams, ou accepter le plafond).
- Noms par défaut : Easy < 2★, Normal < 2.7, Hard < 4, Insane < 5.3, Expert < 6.5, Expert+ au-delà (un suffixe d'étoiles est ajouté si deux diffs ont le même nom).

## Contrôle affiché après génération

Le générateur relit le `.osu` écrit et affiche : nombre d'objets, densité, style détecté, streams (longueurs, espacement, formes), jumps (distance médiane en r et px, angles), sliders (kick/buzz/reverse), répartition rythmique, objets hors terrain. Comparer ces valeurs à la cible du tier (`theorie-mapping.md` §8) et corriger le plan si besoin. Puis regarder l'image de `osu.ps1 preview`.
