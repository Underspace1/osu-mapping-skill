# Atelier V4 · de la musique au geste

## Avant de placer

Lire la demande et choisir le problème à résoudre. Sur une diff de stamina, la tâche peut être de maintenir une cadence, de suivre une trajectoire ouverte ou de résister à une reprise après un repos très court. Dire lequel. Sur une compilation, identifier le geste qui fera reconnaître le set malgré le changement de son. Pour chaque phrase, consigner le premier et dernier appui, le registre dominant, la couche suivie et la couche laissée libre. Une grille de référence renseigne sur les clics d'un mapper. Elle ne prouve ni le genre musical ni l'instrument.

Pour une map fournie, lancer `python scripts/lecture.py "source.osu"`. Pour un modèle, lancer `python scripts/styles.py profile "mapper:Sotarks" --ar 9.2 --bpm 180` ou `python scripts/styles.py profile id:4111828`. La section charge indique le support, les médianes de profils et les passages quand ils existent. Les paramètres de jeu du joueur priment sur les médianes.

## Mesurer le tapping, puis l'aim

À la subdivision 1/d et à B BPM, le joueur reçoit B×d/60 appuis par seconde. Une chaîne de N cercles couvre N−1 intervalles. Une tête de slider qui suit immédiatement ajoute une frappe, même si le compteur de cercles s'arrête. Les fenêtres sont locales, un changement de point rouge exige de recalculer la durée. Pour des triolets à 1/3, ne pas forcer une analyse en 1/4.

| BPM | 1/4 en ms | taps/s | 17 cercles | 33 cercles | jump de 180 unités en 1/2 |
|---:|---:|---:|---:|---:|---:|
| 120 | 125 | 8 | 2 s | 4 s | 720 unités/s |
| 150 | 100 | 10 | 1,60 s | 3,20 s | 900 unités/s |
| 180 | 83,3 | 12 | 1,33 s | 2,67 s | 1 080 unités/s |
| 200 | 75 | 13,33 | 1,20 s | 2,40 s | 1 200 unités/s |
| 240 | 62,5 | 16 | 1 s | 2 s | 1 440 unités/s |

La vitesse géométrique est distance/temps. Pour comparer deux CS, exprimer aussi la distance en rayons. Pour une sortie de slider, mesurer depuis la dernière position suivie avec la durée restante, jamais systématiquement depuis la tête. Une distance faible avec une fenêtre minuscule peut être un spike. Relever les déviations et le point de freinage avant de proposer un buff.

### Choisir une chaîne

- **Triple ou burst de 3 à 5.** Vérifier les accents qui précèdent et suivent. Un triple sur un fill peut finir sur le prochain appui principal. Éviter de doubler cet appui. En alternance stricte, un nombre impair d'appuis fait repartir l'autre doigt.
- **6 à 16.** Tester la prise de trajectoire, le milieu et la sortie. Si le départ part à contre-sens du dernier jump, rapprocher la première transition ou déplacer l'ancre précédente. Pour un cut délibéré, le faire correspondre à un changement audible.
- **17 et plus.** Comparer durée, spacing intérieur, proportion d'appuis dans les longues chaînes et fenêtre la plus dense sur dix secondes. Deux séries de 17 séparées par une seule case ne procurent guère de récupération. À 180 BPM, un trou de 1/2 dure 167 ms. Distinguer repos des doigts, repos d'aim et silence complet.
- **33 et plus.** Lire une mesure avant et après. Marquer les changements de direction sur des frontières musicales. Si la difficulté doit venir des doigts, resserrer l'arc avant d'augmenter la longueur. Si elle doit venir du flow aim, garder la longueur et ouvrir un seul segment. Un deathstream dépend de la durée et du contexte. 33 est ici un seuil statistique.
- **Streams empilés.** Un run long à spacing presque nul est un cas de tapping ou de lecture. Éviter de le prendre automatiquement comme modèle de spaced stream. Sur un CS4, un rayon vaut 36,48 unités. Un spacing de 7 unités ne représente que 0,19 rayon.

### Jump → burst → jump

En 4/4 à 180 BPM, essayer `x.x.|xxx.|x.x.|x...`. Le jump de la case 2 vers 4 peut faire 160 unités en 166,7 ms. Les deux pas de 36 unités en 83,3 ms demandent 432 unités/s chacun. Une sortie à 125 unités en 166,7 ms demande 750 unités/s. Le joueur freine puis relance. Avancer le point de sortie d'une case doublerait la vitesse. Tester l'orientation de sortie avant d'agrandir la distance.

Dans [Signal feat. Such](https://osu.ppy.sh/beatmaps/4111828), à 18 952 ms, le triple prend 171 ms à environ 44 unités par pas. L'entrée vaut 961 unités/s et la sortie 742. Dans [Songs Compilation](https://osu.ppy.sh/beatmaps/1428543) à 48 607 ms, le triple est bien plus serré, environ 11 unités, entre deux sauts à 966 et 1 071 unités/s. Proposer le premier comme option de flow et le second pour une rupture de vitesse marquée. L'intention exacte reste à vérifier à l'écoute.

## Relâchement, tenue et spinner

Dans une coupure, tester d'abord le vide. Sur une note liée au contour mélodique, préférer une tenue. Sur un son continu dont les détails ne demandent plus de clic, envisager un spinner. Sur un silence réel, éviter le spinner par défaut. Ne pas imposer de quota. Un spinner mobilise la main d'aim. Il peut reposer les doigts tout en fatiguant le poignet.

1. Confirmer l'entrée sur un accent et la fin sur la résolution. Un spinner occupe le centre (256,192). Vérifier que le skin et le storyboard laissent le centre lisible. Marquer une reprise claire et considérer un new combo.
2. Examiner séparément durée réelle, nombre de beats et temps jusqu'au prochain objet. Les recommandations [osu!standard](https://osu.ppy.sh/wiki/en/Ranking_criteria/osu!) indiquent respectivement durée et reprise de 4 et 4 beats en Easy, 3 et 2 en Normal, 2 et 1 en Hard. À haute vitesse, allonger si nécessaire. Pour un objectif ranked, la règle de bonus 1 000 en Auto exige un contrôle en jeu. Les seuils de l'outil ne certifient pas cette règle.
3. Dans une grille 1/4, `s---|----|----|-...` dure trois beats. Chaque tiret ajoute un intervalle. À 120 BPM, cela fait 1 500 ms et laisse 500 ms avant la barre. Pour une reprise confortable, tenir compte du temps de recentrage. Le spinner de la démo laisse 1 000 ms en incluant la pause de montage.
4. Cas à discuter. [DISCO★PRINCE](https://osu.ppy.sh/beatmaps/75) à 32 118 ms dure 2 s et laisse 13,75 s. [Signal](https://osu.ppy.sh/beatmaps/4111828) à 164 580 ms dure 1,2 s et ne laisse que 86 ms. Cette seconde reprise demande une inspection, surtout pour une diff accessible.

### Long slider et SV

Durée totale en beats = longueur d'un span × nombre de spans / (100 × SM × SV). Vitesse suivie = 100 × SM × SV × BPM/60. Un point vert à −125 vaut 0,8×. À 180 BPM et SM 1,6, la SV 1 donne 480 unités/s. À 240 BPM, régler SV à 0,75 conserve ce débit. Pour un débit demandé, SV = 60 × vitesse / (100 × SM × BPM). Respecter les bornes du moteur et le style de la section.

Sur trois beats avec SM 1,6, SV 0,65 donne 312 unités. Le moteur peut scinder les longueurs dépassant 300 en repeats. Si la note ne répète pas, essayer SV 0,6 pour obtenir 288 unités, ou fixer splitLongSliders à false et contrôler le chemin entier. Un nombre pair de spans revient à la tête. Pour accélérer uniquement le geste de sortie, éviter de déplacer le snap de fin. En tech, réserver une brusque variation de SV à la couche choisie et rétablir la valeur après. Une courbe trop longue masque parfois l'objet suivant. Vérifier les ticks, la queue et les sons de repeat.

## AR, OD, HP et CS

Utiliser `python scripts/charge.py --bpm 180 --ar 9 --od 8 --hp 5 --cs 4 --rate 1`. Les valeurs sont nominales, sans arrondis propres à chaque client ni mod de difficulté. Un changement de vitesse modifie le temps disponible, pas les distances. Exécuter de nouveau le calcul avec la vitesse demandée.

| Levier | Mesure | Décision |
|---|---|---|
| AR | Avant 5, préapparition 1800−120×AR ms. À partir de 5, 1200−150×(AR−5) ms. | AR9 donne 600 ms, soit 7,2 intervalles à 180 BPM en 1/4. Réduire AR augmente la simultanéité. Si la lecture se brouille, inspecter les overlaps et l'ordre des notes. |
| OD | Demi-fenêtre nominale du 300 environ 80−6×OD ms | OD8 donne ±32 ms. À 1,5×, ±21,3 ms. Sur du finger control irrégulier, tester l'accuracy séparément du tapping maximal. |
| CS | Rayon 54,4−4,48×CS | CS4 vaut 36,48 et CS5 vaut 32 unités. À distance égale, le second demande plus de précision. Revoir les stacks après tout changement. |
| HP | Drain et récupération dépendent aussi du client, de la longueur et des objets | Comparer les échecs en milieu de chaîne et après un miss. Ne pas déduire une survie exacte de HP seul. Vérifier sur une partie avec erreurs et avec breaks. |

Ne pas faire monter les quatre valeurs simultanément par automatisme. Pour un entraînement de stamina, garder AR et CS connus du joueur. Pour un défi de précision, modifier CS ou OD à rythme constant. À 1,5×, AR9 montre les objets pendant 400 ms, avec un tempo effectif de 270 BPM sur une source à 180. La densité visuelle théorique reste la même si seul le débit change.
