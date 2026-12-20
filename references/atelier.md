# Atelier de mapping à deux

## Partir de la musique

Travaille sur une phrase avec une mesure avant et après. Sépare trois sources dans tes notes. « Mesuré » décrit le fichier, « référence » décrit ce qu'un autre mapper a choisi, « interprétation » décrit ce que tu proposes. Si l'audio manque, reste au conditionnel. Ne nomme une voix, une double pédale ou un synthé que si l'écoute, des pistes séparées ou le mapper les confirment.

1. Confirme le downbeat, l'anacrouse et le tempo au début, au milieu et à la fin. Un rythme en half-time peut garder le même point rouge. En cas de shuffle, compare la grille ternaire et la binaire. Les attaques hors grille peuvent être intentionnelles.
2. Fais une carte de phrases. Regroupe les mesures par retour de motif, changement de timbre, cadence ou interruption. Observe les 2, 4 ou 8 mesures autour d'une rupture. Une hausse isolée de volume peut être un crash. Cherche ce qui continue après lui. Note A, A′, B, reprise et coda sans imposer une longueur fixe.
3. Choisis une couche qui pilote les clics et une qui pilote le geste. Exemple confirmé par écoute, chant en tête de slider, contour mélodique dans la courbe, batterie secondaire en hitsounds sur les objets existants. Un clap ne crée pas une nouvelle attaque. Laisse une troisième couche hors map. Si la basse disparaît sous des hats constants, teste une vraie détente.
4. Écris pour chaque phrase les ms, indices, couche suivie et ignorée, grille, sensation visée, motif d'entrée, sortie et raison de changer. Fixe un pic principal. Distingue intensité sonore, charge des doigts, déplacement et lecture. Une nappe saturée peut tenir trois temps sur une seule pression.
5. Présente deux variantes du passage qui change le plus le ressenti. Garde le reste fixe. Donne ta préférence et ce qu'elle coûte. En discussion, termine par une question de jeu. En mode autonome, garde la variante écartée dans les notes. Inscris les décisions dans choix.json, relance et compare. Pour une nouvelle demande locale, conserve les autres grilles, compare aussi les positions générées car une nouvelle sortie peut déplacer la suite.

## Dictionnaire de gestes

Une case vaut 1/4 de beat, soit une double croche. Les barres délimitent les beats. x est un cercle, o la tête, chaque tiret ajoute une case de durée, le dernier marque la fin. Un point laisse la case libre. Les exemples sont des hypothèses à confronter au son.

| Si on entend… | Essai sur une mesure | Ce que le joueur doit sentir et ce qui peut rater |
|---|---|---|
| Une note qui se résout puis une respiration | o---\|----\|----\|.... | Legato de 2,75 beats. Pour trois beats exacts écrire o---\|----\|----\|-... . Rapprocher la sortie du prochain appui, éviter le flick après la tenue. |
| Deux réponses détachées | o--.\|x...\|o--.\|x... | Deux virgules en miroir. Le joueur relâche avant chaque réponse. Garder la seconde tête identifiable. |
| Un écho qui revient sur lui-même | r---\|-...\|x...\|.... | Reverse à mi-durée, retour au départ. Vérifier que la répétition tombe sur un son. r est réservé au plan natif. |
| Une relance en fin de phrase | x...\|x...\|x.x.\|xxx. | Triple puis une case vide. En alternance stricte le doigt suivant change après trois taps. Tester la reprise sans imposer le doigt de départ. |
| Deux groupes de cinq | xxxx\|x...\|xxxx\|x... | Finger control. Ne pas couper un roulement continu pour obtenir une symétrie visuelle. |
| Une batterie tenue sous un lead large | xxxx\|xxxx\|xxxx\|xxxx | Stream courbe compact, ou alt x.x. quatre fois sur le lead. En alt on divise les frappes par deux, garder les mêmes ancres. |
| Une syncope qui répond au kick | x..x\|..x.\|x..x\|..x. | Groupement 3+3+2 cases. Respecter les écarts de temps dans les distances pour rendre le contretemps prévisible. |
| Un accent sec après du vide | ....\|....\|x...\|o--. | Un seul snap sur l'impact puis kick slider si la queue est audible. Un buzz exige des répétitions sonores. |

### Construire une identité

- **Flow aim**. Amorce la tangente un objet avant la chaîne. Enchaîne des arcs de courbure proche. Sur la réponse, ouvre le rayon ou inverse progressivement la courbure. Un cut stream casse cette trajectoire sur une ponctuation précise. Évite de cumuler cut, accélération du spacing et changement de snap.
- **Stamina**. Compte le run à travers les barres et les reprises. À 180 BPM, 1/4 donne 12 taps/s. Un 17 notes couvre 16 intervalles, soit 1,33 s. Pour entraîner l'endurance, conserve la durée tant que le son roule et baisse le spacing. Pour travailler le spaced stream, augmente le spacing sur une seule réponse et garde la cadence. Un deathstream se justifie par la continuité et la fatigue cumulée, sans seuil universel.
- **Alt et aim**. À 240 BPM, le 1/2 donne 8 taps/s, comme le 1/4 à 120. Wide sur la première proposition, triangle sur la réponse si le troisième son ferme la phrase. Un back-and-forth crée un retour sec, une échelle déplace les deux points d'appui. Réserve le cross-screen à l'accent qui le mérite.
- **Tech**. Un changement de texture peut justifier une accélération de slider. À durée fixe, augmenter la SV allonge la trajectoire. Contrôle la sortie réelle après les repeats. Un slider lent peut rester exigeant s'il masque l'entrée suivante. Teste le même rythme sans variation de SV pour isoler son apport.
- **Reprise A′**. Conserve les temps d'appui de A. Si seule une harmonie apparaît, garde les clics et élargis la trajectoire. Si une réponse rythmique s'ajoute, transforme seulement sa fin. Si le refrain revient dépouillé, rappelle la forme en petit avec moins d'objets.

### Contrôle joueur

Relis sans hitsounds puis avec. Tape le rythme seul, suis la trajectoire seule puis combine. Si tu ne peux pas jouer, indique « contrôle calculé » et laisse le ressenti à confirmer. Vérifie le couple dernier objet → premier objet, même entre sections. Mesure la distance depuis la fin effective du slider, divisée par le temps restant avant la prochaine tête. Une fenêtre nulle appelle une inspection. Compare ce débit aux transitions voisines. Un saut de 150 unités en 100 ms demande trois fois la vitesse de 150 en 300 ms. Inspecte les overlaps en tenant compte de CS, AR, stacking et trajectoires. Une pause des doigts peut encore charger l'aim.

Pour un spread, préserve le son qui identifie chaque phrase. Hard peut tenir le début du roulement avec un slider et reprendre sur la résolution. Insane peut prendre la pulsation et le dernier triple. Extra peut conserver la chaîne. Vérifie les guidelines et mesure les étoiles après génération. Aucun nom de diff ne garantit un niveau.

## Outil de recherche reproductible

Depuis la racine du skill, avec Python 3.10+, FFmpeg dans PATH et `python -m pip install numpy scipy` dans un environnement dédié, lancer dans des dossiers de sortie neufs.

```sh
python scripts/atelier.py examples/atelier.wav --bpm 120 --offset 1000 --style stream --out essaiA
python scripts/atelier.py examples/atelier.wav --bpm 120 --offset 1000 --style stream --edits examples/choix.json --out essaiB
python -m unittest discover -s scripts -p test_atelier.py
```

lecture.json donne les ms, énergie moyenne en dB relatifs au plein niveau numérique, écart à la mesure précédente, continuité (20e percentile de puissance / moyenne), part des aigus dans le flux spectral positif au-dessus de 3 kHz, pics hors grille, plus longue suite détectée et écho rythmique approximatif. La chaîne retenue compte les cercles consécutifs, y compris ceux commencés dans la mesure précédente. Une tête de slider est aussi un appui à examiner séparément. Les seuils de détection sont expérimentaux. Une distorsion peut ressembler à des hats. Un instrument discret peut disparaître sous le mix. Vérifie les faux négatifs avant de laisser un blanc.

Le programme ne traite que les mesures complètes après un offset positif ou nul en ms, en 4/4 constant. Inspecte séparément pickup et fin. « recaler » laisse un blanc provisoire. Ne livre jamais ces blancs sans revue. Pour les changements de tempo, métriques impaires, triolets et sliders traversant une barre, utilise le plan natif et ses points rouges. Stream garde les chaînes détectées. Hybrid passe sur la grille de croches pour les runs de 5 à 8. Les seuils restent modifiables. Les rappels sur deux mesures tolèrent trois cases différentes et une variation moyenne de part aiguë inférieure à 0,22. Les alertes et appuis cumulés sur quatre mesures aident à examiner les transitions. Aim privilégie les croches sur ces chaînes, soft réduit la pulsation. Le style reste subordonné aux indices. Une option peut produire la même grille qu'une autre. Ne propose alors qu'une différence réelle de geste.

Dans le JSON de choix, les clés sont les numéros de mesure à partir de zéro. Utilise choix parmi les options de la mesure ou grille pour réécrire ses 16 cases (. x o -). Ajuste sv, sliderShape, jumpShape, jumpSpacing, streamShape, streamSpacing selon format-plan.md. Ces réglages ne garantissent pas la géométrie finale. Le plan force motifs pour garder le contrôle. Adapte les valeurs de difficulté, les crédits et les chemins au poste de génération. Sous PowerShell, lancer `./scripts/osu.ps1 generate -Path ./essaiB/plan.json` puis inspect, analyze et preview. Le plan désactive osz par défaut. Pour emballer l'audio après revue, mettre osz à true et régénérer vers un chemin libre.

La démo Atelier.osz est une étude manuelle distincte du plan. examples/demo.py la reconstruit. Les deux diffs suivent les mêmes ancres. À 5 s, Flow prend les 16 attaques et Alt une sur deux. À 7 s, elles ne gardent que les temps sur les aigus. À 9 s, aucune note. À 11 s, retour du motif de 3 s. Ce signal synthétique isole une variable, il ne valide pas la reconnaissance d'un genre.
