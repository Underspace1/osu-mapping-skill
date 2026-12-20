# Compilations, conditions et storyboards

## Monter sur le geste

Pour une demande « compilation façon Sotarks », prendre plusieurs morceaux fournis ou autorisés. Établir pour chacun la version exacte, les crédits, le premier temps fort, les changements de tempo et les phrases candidates. Si le montage est libre, proposer un extrait de 4, 8 ou 16 mesures par source. Chercher une accroche, une réponse et un pic final. Une suite de drops sans respirations annule souvent leur contraste.

Dans [Songs Compilation](https://osu.ppy.sh/beatmaps/1428543), le spinner à 113 470 ms dure 2 802 ms et précède une attente de 5 418 ms. [Songs Compilation III](https://osu.ppy.sh/beatmaps/2365752) contient à 133 864 ms une chaîne de 76 cercles sur 5 770 ms. On peut emprunter l'idée d'une résolution et celle d'un plateau d'endurance. Ces mesures n'identifient pas les coupes audio. Dans les 13 diffs de compilation étudiées, la médiane de 27 points rouges ne donne pas le nombre de chansons.

Écrire deux options de transition. A peut conserver un triangle sur le dernier accent et rappeler son orientation sur le premier kick de la chanson suivante. B peut poser une tenue ou un spinner sur une vraie résolution, laisser un beat de récupération puis changer d'axe. Si le tempo monte de 150 à 200 BPM, multiplier le spacing à subdivision fixe par 150/200 pour conserver la vitesse du geste. Conserver un motif récurrent toutes les deux sources, changer une seule propriété à la fois. Ne pas étirer tout le mix pour le ramener à un BPM commun.

## Produire une compilation

Exemple depuis la racine du skill. Python 3.10+, FFmpeg avec libvorbis, NumPy, SciPy et Pillow. Installer les paquets Python dans un environnement dédié. Le générateur natif utilise Windows PowerShell 5.1. Utiliser des dossiers neufs.

```powershell
python scripts/medley.py examples/medley/mix.json session
./scripts/osu.ps1 generate -Path session/plan.json
python scripts/lecture.py session/mix.osu
python scripts/storyboard.py session/mix.osu animation
```

Le dernier dossier contient la diff, son audio et les éléments du décor réunis dans Storyboard.osz. Les trois sources synthétiques sont fournies, régénérables par examples/medley/synth.py. Pour un morceau unique déjà mappé, utiliser directement la dernière commande avec son .osu local et le son à côté. Pour un set avec plusieurs diffs, ajouter une seule copie du .osb et de orbit.png à la racine de l'archive du set. Préserver les autres ressources séparément. Le paquet automatique est prévu pour une diff sans autres ressources. Ne pas écraser un storyboard existant.

| Clé du brief | Choix |
|---|---|
| clips | Ordre des extraits. Les chemins file sont relatifs au JSON. credit est reporté dans cuts.json. |
| startMs, bpm, bars | Coupe exacte sur un début de mesure vérifié. Chaque source est traitée en 4/4 constant. Pour un tempo variable, séparer les segments à leurs points rouges et contrôler la jonction. |
| offsetMs, phraseBars | Si startMs est absent, tester les débuts de phrase alignés après offsetMs, par pas de phraseBars mesures, 4 par défaut. Le score privilégie l'énergie, la variation et la seconde moitié. Il ne comprend ni paroles ni tonalité. Écouter les coupes avant validation. |
| gapMs | Silence après la coupe en millisecondes. Une seconde de marge existe au début et à la fin du montage. |
| style | Paramètres généraux jumpShape, jumpSpacing, streamShape, streamTurn, streamSpacing et sv. Surcharge possible pour chaque extrait. |
| source | Option par extrait, par exemple mapper:Sotarks ou id:1428543. Le profil transmet les gestes au plan de la musique cible. Le mode aim privilégie la grille allégée des roulements. |
| rules | Conditions combinables sur roles, minBpm, maxBpm, minRun. Les clés set des règles satisfaites sont appliquées dans l'ordre. Exemple dans mix.json. Les runs sont mesurés dans la mesure courante sur les attaques estimées. |
| edits | Numéro de mesure dans l'extrait, en commençant à 0. Une grille explicite et des paramètres de section priment sur les règles. |
| autoSpinner | Faux par défaut. Si activé, suggère et place un spinner sur une dernière mesure de tenue continue avec au plus une attaque, quatre temps d'au moins deux secondes au total et plus de 45 s depuis le précédent. Vérifier chaque décision. spinner true dans edits impose une résolution de trois beats, avec contrôle minimal de 1,1 s. |

Les coupes utilisent la position en échantillons à 44,1 kHz, deux canaux, ajustement de gain et 12 ms de fondu aux extrémités. Pas de superposition ni de time stretch. Les fichiers sont décodés en mémoire. Pour des sources longues, traiter par segments. Examiner cuts.json, la grille retenue, les éventuels blancs de recalage et les passages non couverts. Le JSON plan contient des chemins absolus pour le poste qui l'a créé. Le régénérer après déplacement. Comparer les temps forts au début et à la fin de chaque segment. Contrôler particulièrement la première note après un spinner et toute queue proche d'une coupe. Conserver les crédits réels et vérifier les droits avant diffusion.

## Animation et interactivité

Le storyboard est un fichier texte .osb exécuté par osu! avec une texture PNG originale. Les anneaux tournent en bordure, changent d'échelle à chaque groupe de quatre beats et repartent au point rouge suivant. Pendant un spinner, un anneau central se dissipe. Le déclencheur HitSoundFinish ajoute deux impulsions latérales lors d'un son Finish. Ce type d'interactivité dépend des événements du jeu. Il n'y a pas de boutons cliquables ni de suivi libre du curseur.

Pour personnaliser, modifier les couleurs C, l'échelle S, la rotation R ou les enveloppes d'opacité F dans storyboard.py. Garder la zone de lecture sobre. Tester avec storyboards activés, luminosité habituelle et hitsounds. Le mode de prévisualisation Cadence ne lit pas les .osb. Voir [commandes](https://osu.ppy.sh/wiki/en/Storyboard/Scripting/Commands) et [déclencheurs](https://osu.ppy.sh/wiki/en/Storyboard/Scripting/Compound_Commands).
