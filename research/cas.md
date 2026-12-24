# De la mesure à la décision

Huit fichiers .osu récupérés sur osu.ppy.sh et relus directement pour ces exemples. Les comparaisons portent sur le texte des maps. L'audio de ces deux morceaux et le ressenti en jeu restent à vérifier.

## xi — FREEDOM DiVE, set de FrenZ396

**De 4 min 12,155 s à 4 min 17,015 s incluses**, quatre résolutions sur les mêmes 4,86 secondes à 222,22 BPM.

| Diff | Cercles | Sliders | Appuis |
|---|---:|---:|---:|
| [Insane](https://osu.ppy.sh/beatmaps/2352543) | 21 | 13 | 34 |
| [Extra](https://osu.ppy.sh/beatmaps/2333933) | 35 | 10 | 45 |
| [Extreme](https://osu.ppy.sh/beatmaps/2271070) | 45 | 14 | 59 |
| [ENDLESS DiMENSiONS](https://osu.ppy.sh/beatmaps/2249059) | 73 | 0 | 73 |

La dernière chaîne de l'Insane compte 9 cercles, celle de l'Extra 17 et celle de la top diff 73. Toutes trois finissent à 257 015 ms. Sur la top diff, le dernier cercle est un new combo et un spinner commence 68 ms après. La sortie ne demande donc aucun snap sur une nouvelle tête de cercle. L'Extreme contient davantage de sliders que l'Extra malgré ses 14 appuis supplémentaires.

**Décision à proposer.** Garde le point d'arrivée. Si le joueur veut sentir la montée sans tenir 14,8 taps/s pendant presque cinq secondes, mets la densité sur les 17 derniers appuis. Si la demande vise la stamina, teste la continuité avec un spacing compact avant de l'ouvrir. Les 73 cercles mesurés ont un espacement moyen de 54,7 unités contre 39,6 sur l'ensemble des intervalles 1/4 de la map. Cet écart explique pourquoi une moyenne globale reproduit mal le pic.

**Autre passage, vers 1 min 43,654 s.** En huit beats, la top diff a 32 cercles et l'Insane 8 sliders et 2 cercles. Un cercle de l'Insane à 103 856 ms et la tête suivante à 103 924 ms partagent (508,98). Examiner le stack dans l'éditeur avec la skin et l'AR. Compter les appuis ne suffit pas pour estimer la lecture.

## S2TB Recording — Super Luminal, set de Luscent

**De 1 min 30,319 s à 1 min 41,235 s incluses**, à 180 BPM.

| Diff | Appuis | Geste observé |
|---|---:|---|
| [Normal](https://osu.ppy.sh/beatmaps/3310501) | 2 | Cercle, attente, tête de slider |
| [Hard](https://osu.ppy.sh/beatmaps/3312640) | 2 | Même ponctuation à d'autres coordonnées |
| [Muya's Another](https://osu.ppy.sh/beatmaps/3343177) | 64 | 63 cercles et un slider |
| [SHD](https://osu.ppy.sh/beatmaps/3307758) | 132 | Chaîne continue, puis tête de slider à 101 319 ms |

Le premier écart de la chaîne SHD est de 4 unités. La moyenne locale vaut 18,8 et la moyenne globale en 1/4 vaut 43,5. Le slider de sortie prolonge immédiatement les appuis. Sur les deux diffs légères, 10 666 ms séparent le cercle et le slider. Le bon choix de difficulté peut inclure une fenêtre entière sans clic. Les comparaisons statistiques du rapport excluent ces fenêtres, d'où l'intérêt de vérifier les cas extrêmes.

**Dialogue possible.** « Tu veux que le joueur travaille les doigts ou le déplacement sur ces onze secondes ? Pour les doigts, je garde le 1/4 serré et je sécurise la sortie. Pour le déplacement, je garde les accents en 1/2 et j'ouvre les arcs. Si c'est un break dans ta lecture, je garde juste l'entrée et la reprise. »

## Comment réutiliser ces résultats

Sur 33 481 diffs assez contrastées, 94,8 % ont une part de sliders plus grande dans leurs fenêtres les moins denses. Cela ne dit rien du volume sonore. Vérifie d'abord s'il y a réellement une tenue à suivre. Sur les fenêtres avec au moins douze intervalles rapides, la médiane des ratios d'appuis entre diffs légère et dense est de 25 %. Ne retire pas mécaniquement trois notes sur quatre. Compare les points de résolution et décide quels accents méritent de survivre.

Pour refaire les contrôles avec les fichiers locaux, les bornes de fin ci-dessous sont exclusives.

```sh
python research/check.py 222.22 252155 257016 2352543.osu 2333933.osu 2271070.osu 2249059.osu
python research/check.py 180 90319 101236 3310501.osu 3312640.osu 3343177.osu 3307758.osu
```
