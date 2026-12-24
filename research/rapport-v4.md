# Étude V4 · corpus et limites

Deux analyses distinctes sont fournies. Le fichier endurance.csv.gz complète les 132 029 profils V3 à partir des mêmes Parquets. Le fichier chronologie.json contient 196 lectures directes de .osu depuis osu.ppy.sh. Les comptages ne s'additionnent pas. Les dates correspondent au classement du set, pas à l'écriture de chaque diff. Les maps ont été examinées comme données, sans playtest ni écoute des morceaux commerciaux.

## Exemples datés

Échantillon récupéré le 20 décembre 2026 via la [liste publique](https://osu.ppy.sh/beatmapsets/search?m=0&s=ranked&sort=ranked_desc), les pages des sets 1 à 64 disponibles et les IDs de compilations de Sotarks issus de la V3. Les modes autres que standard et les conversions déclarées ont été exclus. Les 115 diffs récentes et les 68 anciennes ajoutent 183 identifiants positifs à la recherche. Les 13 compilations étaient déjà dans la V3. L'index de recherche V4 contient donc 132 212 lignes et 4 872 graphies de creator. Des maps anciennes peuvent également exister sous une clé locale négative. Ces chiffres ne sont pas un décompte d'auteurs vérifiés ni de créations uniques.

| Mesure | 6 oct. au 10 nov. 2007 | 17 au 20 déc. 2026 | Compilations Sotarks |
|---|---:|---:|---:|
| Diffs | 68 | 115 | 13 |
| Diffs avec spinner | 51 | 67 | 13 |
| Spinners | 140 | 158 | 53 |
| Bursts de 3 à 5 | 73 | 1 818 | 428 |
| Bursts entre deux jumps | 0 | 214 | 74 |
| Chaînes ≥17 | 1 | 78 | 45 |
| AR / OD / HP / CS médians | 5 / 5 / 5 / 5 | 9 / 8 / 5 / 4 | 9,2 / 8,7 / 5 / 3,8 |
| Vitesse médiane des jumps, unités/s | 618 | 1 023,5 | 1 218 |
| Vitesse médiane des sliders, unités/s | 327 | 510 | 594 |
| Pic médian de têtes et spinners en 10 s | 26 | 52 | 66 |

Les vitesses sont des médianes des médianes par diff disposant d'observations. Pour les jumps, seuls 24, 78 et 12 fichiers respectivement en ont. L'AR absent reprend l'OD. Le temps ancien est lu dans le fichier brut, sans correction de lecture legacy. Le groupe de 2007 comprend 44 sets, le récent 28. Les écarts d'AR, la longueur, les genres et le nombre de diffs par morceau empêchent d'isoler un effet de l'époque. Zéro burst encadré dans la colonne ancienne n'implique aucune impossibilité historique.

## Enrichissement des profils

Sur le corpus V3, on relève 224 671 spinners, 1 442 433 bursts dont 217 075 encadrés par deux jumps, 37 695 chaînes de 17 cercles ou plus et 1 361 498 sliders de deux beats ou plus sur 26 534 887 sliders. Intervalle rapide = 0,25 ±0,025 beat entre cercles. Jump opérationnel = 0,5 ±0,035 beat et au moins 120 unités entre cercles. Un burst encadré exige ces deux transitions immédiatement adjacentes. Les chiffres évoluent avec ces définitions. On ne compte pas les entrées depuis une queue de slider dans cet indicateur. Les chaînes de 33 sont incluses dans celles de 17. sustained mesure la fraction des appuis dans les chaînes de 17 et plus. Les vitesses par profil sont des médianes de moyennes par map. La SV héritée du corpus Parquet est approximative sur certains resets. Les durées de spinner ne sont analysées que dans les lectures directes.

Pour refaire les calculs, exécuter endurance_build.py dans le dossier produit par styles_build.py avec les partitions objects3. Pour chaque ID de chronologie.json, utiliser https://osu.ppy.sh/osu/ID et scripts/lecture.py. actualiser.py prend le dossier contenant ID.osu pour régénérer nouveautes.csv. Les fichiers peuvent changer après le relevé. Les profils issus des ajouts datés utilisent des statistiques globales quand la signature à cinq objets manque. Les sources de profils et les limitations d'attribution de la V3 restent applicables.
