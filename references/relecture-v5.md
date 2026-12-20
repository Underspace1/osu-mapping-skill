# V5 · Composer et relire une phrase

## Avant de générer

Décider de la couche que les doigts vont jouer, de celle que la main d'aim dessine, et de ce qu'on laisse volontairement libre. Donner une réponse concrète sur une phrase courte. Pour une map entière, alterner rappel, variation, résolution et respiration selon les retours du morceau. Ne pas faire tourner des formes à intervalles fixes uniquement pour varier.

1. Identifier les appuis qui ne doivent pas disparaître. Choisir la résolution et vérifier comment le joueur arrive sur la première note de la phrase suivante.
2. Comparer deux lectures. Sur une attaque suivie d'une tenue et de hats discrets, A peut jouer les hats en tapping. B peut dessiner la tenue puis reprendre le dernier contretemps. Comparer la sortie et la disponibilité des doigts. Pour une vraie coupure, laisser du vide.
3. Décrire le geste. Une série de cercles peut être exactement le bon choix sur un ostinato, un roulement continu ou un exercice de précision. La question est de savoir si le rythme, les changements de direction et la charge suivent la phrase. Un spinner ou un slider ajouté pour respecter un quota peut aggraver la lecture.
4. Si l'audio le confirme, tracer une tenue en déclarant par exemple `"holds":{"3":[[0,6]]}` dans une diff de styles.py. Sur la quatrième section, cette instruction remplace les cases 0 à 6 par une tête et six intervalles. Elle écarte les frappes secondaires sur la durée. Il faut une attaque x au début et une grille de 16 cases à 1/4. Les overlaps de tenues sont refusés. Les sections lock restent intactes, edits a le dernier mot. Vérifier la SV et la position de fin. Ne pas poser une tenue sans appui identifié.

## Douze approches supplémentaires

Les noms ci-dessous s'utilisent dans `source` avec le préfixe `mode:` ou dans `mode` en complément d'un mapper. Les réglages de difficulté explicites ar, od, hp et cs d'une diff priment. Les modes changent le plan. HD, HR ou DT se jouent dans le client si souhaité. Ce ne sont pas des mods intégrés au fichier.

| Mode | Ce que travaille le joueur | Contrôle en jeu |
|---|---|---|
| precision | CS5 et OD8 par défaut, placements plus réguliers | Refaire les mêmes anchors à CS4 puis CS5. Vérifier si les misses viennent du snap ou de la précision. |
| low-ar | AR7, combos courts et trajectoires continues | Lire deux figures simultanément. Chercher les inversions d'ordre aux croisements. |
| hidden-reading | Repères de combo, courbes sobres, AR8,3 | Essayer réellement avec HD. Une ancre doit rester identifiable après disparition. |
| snap-aim | Accents plus ouverts sur les pics et retours nets | Suivre le freinage du dernier saut avant le burst. |
| spaced-stream | Rampe de 48 à 62 unités sur les pics | S'assurer que la courbe ne revient pas sur les objets visibles. |
| burst-control | Pas intérieurs de 30 unités, entrées orientées | Comparer index et majeur de départ. Conserver les sorties prévisibles. |
| cut-stream | Ruptures tous les six ou huit pas | Déplacer le cut si l'accent musical tombe ailleurs. |
| speed-endurance | Espacement compact, rotation douce, HP4 | Repérer les vraies fenêtres de récupération, même à travers une barre. |
| slider-flow | SV modulée par le BPM pour stabiliser la vitesse, courbes en S | Vérifier les points de répétition et la vitesse après release. Ne crée pas seul les tenues. |
| anti-flow | Alternance de virages et de ruptures | Garder les surprises intentionnelles et signaler les retours illisibles. |
| rhythm-control | Espacement modéré et repères de pattern | Choisir les syncopes d'après le son. Vérifier le rythme en tapping seul. |
| marathon | HP4 et contraste entre effort et relâchement | Comparer les retours de refrain après fatigue. Sur un extrait court, seule la géométrie est comparable. |

Pour le singletap, séparer la pulsation jouable d'un doigt des bursts à alterner. Pour le full alt, suivre la parité des groupes et tester les deux doigts de départ. Pour un joueur souris, contrôler les dérives après de longues rotations de même sens. Pour la tablette, vérifier les amplitudes et les changements de direction au bord de la zone. N'attribuer aucune préférence au joueur sans indication.

## Contrôle en trois passes

### 1 · Structure et lecture

Le moteur C# de generate, spread et remap produit un diagnostic sans installation Python. Pour une map existante, depuis une nouvelle session Windows PowerShell 5.1, utiliser

```powershell
./scripts/osu.ps1 review -Path "C:\Maps\exemple.osu"
```

- **CORRIGER** signale un problème structurel selon le contrôleur. Vérifier les têtes hors terrain, temps identiques, durées invalides et recouvrements temporels de plus de 3 ms. Sur un fichier importé, vérifier le format et la version avant de modifier. Aucun statut ranked n'est déduit.
- **À REVOIR** signale un cas à interpréter. Revenir au moins deux beats avant le timestamp et lire jusqu'à deux beats après. Pour un retour trop proche, regarder la première tête encore visible, la courbe précédente, puis la cible suivante. Comparer l'AR, le CS et le stacking réel. Un décalage d'axe peut suffire.
- **À TESTER** signifie que les contrôles calculés n'ont rien relevé. L'écoute et le playtest restent nécessaires.

Le contrôle utilise les coordonnées brutes et les trajectoires calculées. Il estime les fenêtres d'apparition par l'AR sans simuler la disparition HD, la skin, le stacking client ni le déplacement réel du curseur. Il regarde jusqu'à 40 objets précédents. Une distance non consécutive entre 0,20 et 0,62 rayon après plus de 0,55 beat dans cette fenêtre attire l'attention. Un stack proche de zéro est traité séparément. Un pic exige plus de 4,2 rayons et une vitesse supérieure à 1 850 unités/s, à 3,2 fois la médiane locale et, sur une map assez longue, à 1,35 fois le 95e percentile. Les durées de slider et la parité de ses spans déterminent la sortie. Une pile, une série régulière ou une boucle fixe est une question artistique. Elles ne déclenchent pas de déplacement automatique à elles seules.

### 2 · Variantes

Dans un plan natif, essayer `"qualityTrials": 6, "qualityStarTolerance": 0.12, "strictReview": true`. Une génération classique essaie un placement par défaut. Les spreads créés avec styles.py en essaient jusqu'à quatre par défaut. Maximum douze. Les évaluations internes d'étoiles sautent la recherche. Celle-ci ne se déclenche qu'en présence de pénalités. À chaque essai, le seed global augmente. Les seeds explicites de section restent prioritaires. Le moteur compare quantité d'objets, temps, catégories, fins à 2 ms près et spans. Il garde une variante uniquement si elle réduit le coût géométrique, sans augmenter le nombre d'erreurs ni franchir la tolérance d'étoiles vis-à-vis du placement initial. Il peut changer toute la géométrie non verrouillée. Pour un travail local, fixer les seeds des sections à préserver et contrôler les raccords.

Le mode strict interrompt l'écriture de la diff fautive pour generate et spread si des erreurs structurelles persistent. Une alerte de style ne bloque pas. Remap et review donnent un diagnostic seul. Les fichiers d'une génération antérieure ne sont pas supprimés par ce contrôle. Le résumé montre jusqu'à 24 extraits regroupés, review permet la lecture complète. Un mauvais rythme se corrige dans le plan, jamais en multipliant les seeds.

### 3 · Musique et jeu

```sh
python scripts/ecoute.py "exemple.osu" "audio.ogg"
python scripts/lecture.py "exemple.osu"
```

Le contrôle audio utilise FFmpeg, NumPy et SciPy. Il compare les têtes à des pics de flux spectral à ±36 ms, cherche les silences chargés, les retraits de plus de 10 dB sans baisse de densité et les séries régulières faiblement soutenues. Un flux dense peut fortuitement produire un bon taux. Un chant doux peut produire peu de pics. Le pourcentage ne note pas la musicalité. Contrôler à l'oreille chaque signalement avant de modifier la couche.

Terminer par une preview des pics et des transitions, une comparaison avec les passages sources et un playtest si disponible. Livrer les changements, les timestamps encore litigieux et la raison de conserver chaque exception volontaire. Ne jamais présenter le résultat automatique comme une validation humaine.
