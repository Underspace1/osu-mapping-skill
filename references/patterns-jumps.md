# Patterning des sauts — comment les vrais mappeurs posent leurs jumps

**À lire avant toute map Insane et plus.** Ce fichier réunit (1) les mesures faites sur la bibliothèque de l'utilisateur (`osu.ps1 patterns`, 1 497 diffs tirées au hasard, déc. 2026 ; rapport complet dans `osu-mapping-workspace\patterns-report.md`) et (2) les guides de la communauté (wiki osu! Jumps / Formations / Basics, fils « Mentorship: Flow & Aesthetics », « Cross Triangle Jumps », « mirrored triangle jump sets », beatmapping.netlify.app *emphasis / consistency / contrast*).

## 1. Ce qui fait qu'un saut « est un saut »

Un saut n'est pas une note posée un peu plus loin que la précédente. C'est une **forme lisible** — le joueur reconnaît un aller-retour, un triangle, un carré, une étoile — dont les sommets tombent sur des sons forts. Le défaut d'un placement « procédural » (avancer d'un pas, tourner, recommencer) : aucune forme ne se referme, les notes dérivent vers les bords, rien n'est accentué. Mesuré sur une ancienne map générée ainsi : 57 % des notes de saut près d'un bord, contre 31 % dans la bibliothèque.

## 2. Ce que montre la bibliothèque (1 497 diffs)

**Formes.** Environ 60 % des notes de saut appartiennent à une forme qui se referme (la note revient près de celle 2, 3, 4 ou 5 notes avant) :

| forme | notes par forme (médiane / p90) | côté px (médiane, p25–p75) | évolution d'une répétition à l'autre |
|---|---|---|---|
| aller-retour | 3 / 4 | 205 (160–265) | fixe (même point) ou « échelle » qui avance de ~80 px |
| triangle | 4 / 5 | 170–195 (135–233) | fixe, ou décalé ~85 px / tourné 35–50° |
| carré | 5 / 6 | 210–230 (156–284) | fixe, ou décalé ~80 px / tourné 20–30° |
| étoile (5 sommets) | 6 / 7 | 225–256 (193–317) | fixe, ou décalée ~80 px / tournée ~30° |

- Les formes sont **courtes** : 3 à 7 notes, puis une autre forme. Les longues chaînes de la même forme sont rares (et citées comme défaut par les guides).
- **Aller-retours** : ⅓ gauche-droite, ⅓ haut-bas, ⅓ diagonale.
- **Triangles** : pointe en haut 35 %, en bas 37 %, penchés 28 % ; **jamais parfaits** (plus petit côté / plus grand ≈ 0,69).
- **Carrés** : moitié alignés sur les axes, moitié en losange.
- **Place à l'écran** : la zone centrale (128–384 × 96–288) porte 26–43 % des notes de saut selon le niveau, les bords (< 48 px) 23–40 % — les maps plus dures s'écartent davantage. Les coins sont les moins utilisés (~5,6 % chacun).
- **Combos** : très courts dans les chaînes de sauts (médiane 2 notes) ; 78 % des formes contiennent un new combo, 32 % commencent par un.
- **Emphase** : le saut qui arrive sur le temps 1 est 5–8 % plus long que les autres (ex. 6,5–7,5★ : 225 px contre 210 px au contretemps).
- **Sauts linéaires** (≥ 3 sauts qui continuent tout droit) : rares (environ 1 chaîne pour 4 maps), 4–5 notes. Une « map en sauts linéaires » utilise surtout des lignes **courtes** (3 notes) et des aller-retours longs, pas des lignes qui traversent tout l'écran.

## 3. Catalogue des formes (noms utilisés dans `jumpShape`)

| nom | géométrie | usage musical |
|---|---|---|
| `leftright` | aller-retour horizontal (oibon jump si très large) | phrase répétée, 2 sons qui alternent ; le plus « jump » visuellement |
| `updown` | aller-retour vertical | idem, variante |
| `backforth` | aller-retour, orientation tirée (⅓ horizontal, ⅓ vertical, ⅓ diagonale) | par défaut pour les aller-retours |
| `triangle` | 3 sommets, ~60°, irrégulier | musique groupée par 3, motif le plus courant |
| `square` | 4 sommets parcourus par les côtés (axe ou losange) | groupe de 4 temps |
| `squarex` | même carré parcouru en croix (0-2-1-3) : angles plus fermés | plus agressif que `square` |
| `star` | pentagramme 0-2-4-1-3 : chaque saut traverse la forme (~36°) | refrains, montée en tension |
| `pentagon` | 5 sommets par les côtés : angles ouverts | plus fluide, à doser (les grands angles répétés sont inconfortables) |
| `zigzag` | aller-retour qui avance (lignes brisées 45–65°) | transitions, montées |
| `linear` | 3 notes (par défaut) en ligne droite, même écart | sauts linéaires ; à alterner avec des formes |
| `flow`, `wide` | placement libre, virages ouverts (pas de forme) | passages fluides ; la bibliothèque en a ~30–40 % |

Règles tirées des guides :
- **Une forme = un groupe musical** (2 à 4 temps) avec son new combo (`nc: "motif"`).
- **Changer d'axe ou de sens de rotation environ tous les 4 temps** (`flipEvery`), et varier la forme entre phrases ; répéter la même forme sur la même phrase musicale.
- **Formes miroir** : reprendre un triangle en symétrique (gauche-droite ou haut-bas) est un classique des jump maps (`motifMirror`).
- **Pas de polygones parfaits** ni d'espacement identique partout : un côté un peu plus long sur le temps fort donne l'emphase (`motifIrregular`, `accent`).
- **Angles** : aigus (< 60°) = snap, agressif ; larges (> 105°) = flow. Pour accentuer, passer d'un angle large à un angle aigu au moment du son fort.
- **Le cross-screen** (> ~300 px) est pour les Expert, sur les sons les plus forts uniquement.
- **Pas de saut sans raison musicale** : les sauts vont sur les parties intenses ; les couplets calmes gardent des formes plus petites ou du flow.

## 4. Comment le générateur les applique

**Par défaut, le générateur ne dessine plus ces formes lui-même** : il place chaque mesure par l'exemple (`"patterning": "library"`, index construit par `osu.ps1 libindex`), en reprenant la géométrie de vraies mesures de même rythme et de même niveau. Les formes ci-dessus y apparaissent naturellement, là où les mappeurs les mettent ; `libPrefer` oriente le choix (ex. `"linear,triangle"`). Le placement par motifs décrit ci-dessous ne sert plus que de repli (mesure introuvable dans l'index, mesures en 3/4) ou si l'on force `"patterning": "motifs"`.

### Placement par motifs (repli)

Pour chaque groupe de sauts (notes à intervalle égal 1/2 ou 1/1), le générateur choisit la forme suivante de `jumpShape`, la pose autour du centre de l'écran (`motifSpreadX/Y`), l'oriente au hasard, rend ses sommets légèrement irréguliers, puis la parcourt (fixe, ou déplacée / tournée à chaque tour selon `motifMove`). Un nouveau motif commence au temps 1, après un slider, une pause ou un changement d'intervalle ; le saut de transition vers lui est accentué sur les temps de `accentOn`. Environ 30 % des groupes restent en placement libre (`motifFree`) pour garder des passages fluides comme dans la bibliothèque.

Réglages utiles (tous facultatifs, voir `format-plan.md`) : `motifLength` (notes par forme), `motifMove` (0–1), `motifMirror` (0–1), `motifIrregular` (0–0,3), `motifFree` (0–1), `motifSpreadX/Y` (px), `motifCenterX/Y`, `flipEvery`, `motifsPerShape`.

Recettes :
- **Jump map « jumps francs »** : `"jumpShape": "leftright,triangle,updown,squarex,star,triangle"`, `"nc": "motif"`, `"motifFree": 0.2`, `accent` 1.2–1.3.
- **Sauts longs et linéaires** : `"jumpShape": "linear,leftright,linear,zigzag,updown"`, `jumpSpacing` élevé, `"motifSpreadX": 150`.
- **Flow aim** : `"jumpShape": "pentagon,flow,square,wide"`, `"motifMove": 0.7`.
- **Snap / agressif** : `"jumpShape": "squarex,star,backforth,triangle"`, `"motifIrregular": 0.1`.

Vérification : `osu.ps1 patterns -Path <map générée>` sort les mêmes tableaux que la bibliothèque (part des notes près des bords, formes, emphase) : les comparer à la ligne du même niveau d'étoiles dans `patterns-report.md`.
