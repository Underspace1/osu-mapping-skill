# Atelier V3 • mapper, map précise et set à plusieurs voix

## Décider ce que le joueur demande

Identifie séparément le son cible, les modèles de gameplay et le niveau. « Mappe mon morceau comme FREEDOM DiVE » garde le son du joueur. « Mappe FREEDOM DiVE » peut désigner la musique. Si le sens reste incertain, pose cette seule question avant de choisir l'audio. « Style tech » désigne la famille. « Steeltech » est ici un surnom expérimental pour une variante anguleuse. Si le joueur cite un pseudo ou une map Steeltech, recherche ce nom avant d'appliquer ce preset.

Quand plusieurs mappers sont cités, établir par défaut une diff par nom, dans l'ordre demandé. Un mélange exige une intention explicite. S'il y a trois noms et cinq niveaux, proposer une attribution des cinq avant de figer les répétitions. Si les étoiles sont libres, proposer une plage adaptée au morceau et annoncer les hypothèses. Le même timing, la même version du son et les mêmes repères structuraux doivent rester en commun. Chaque diff a ses propres choix de couche, gestes, niveaux de charge et sorties. Garder le vrai créateur dans les crédits. Ne pas faire passer une étude pour une guest diff officielle.

## Recherche en conversation

1. Vérifier la disponibilité du titre, artiste, hôte et nom de diff. Depuis la racine du skill, exécuter avec Python 3.10+ (bibliothèque standard).

```sh
python scripts/styles.py find "FREEDOM DiVE"
python scripts/styles.py find "FREEDOM DiVE" --creator FrenZ396 --diff "ENDLESS DiMENSiONS"
python scripts/styles.py profile id:2249059
python scripts/styles.py profile "mapper:DeviousPanda" --bpm 180 --ar 9.5
```

2. Une recherche de titre retourne ID, artiste, titre, créateur déclaré, version, AR et plus longue chaîne. Comparer les résultats quand le titre est partagé. Présenter deux ou trois candidats avec leur gameplay puis demander la diff si elle change la réponse. Ne pas prendre la plus dure d'office. Un identifiant négatif est une clé locale, jamais une URL. Si la map manque, utiliser le .osu fourni, les commandes natives find, online, profile, inspect et jumpstyle selon les accès. En cas d'échec, demander le lien ou le fichier. Ne pas inventer le profil. Pour un lien public, préférer l'ID exact. Pour une guest diff connue, préférer aussi l'ID.
3. Lire les métriques du profil et les exemples de gestes. Pour examiner une fenêtre, utiliser l'ID positif via https://osu.ppy.sh/osu/ID et regarder environ deux beats avant et après le motif en ms. Si le fichier est inaccessible, en rester aux descripteurs. Comparer un deuxième passage, notamment un pont. Titre du morceau, statut ranked et popularité ne déterminent aucun style.
4. Annoncer deux invariants à conserver et un compromis. Exemple fictif « Je garde le retour sur le deuxième accent et la sortie tangentielle du burst. À 210 BPM, je resserre la chaîne intérieure. Tu veux garder la dureté du snap ou privilégier le flow ? » En mode autonome, trancher et expliquer le choix.
5. Pour le transfert vers un autre morceau, partir du plan de la cible. Une cellule à 1/4 sur une source à 150 BPM demande 10 frappes/s. À 200 BPM elle en demande 13,33. Préserver la sensation peut demander un burst plus court, une autre subdivision réellement présente ou une baisse du spacing. Si la cible n'a pas le roulement, garder uniquement la direction et la résolution du geste. Ne jamais coller le timing, le kiai ou les coordonnées de la source.

## Générer

Exemple reproductible depuis la racine dans des dossiers neufs. La préparation audio requiert FFmpeg, NumPy et SciPy. La génération native utilise Windows PowerShell 5.1 du projet.

```powershell
python scripts/atelier.py examples/atelier.wav --bpm 120 --offset 1000 --edits examples/choix.json --out base
python scripts/styles.py spread base/plan.json examples/voix.json session
./scripts/osu.ps1 spread -Path session/spread.json
```

Le brief [voix.json](../examples/voix.json) est un modèle éditable. Le résultat sources.json explique les emprunts et spread.json alimente le moteur C#. Utiliser ensemble les scripts V3. Les versions antérieures du générateur ignorent les sections spécifiques à chaque cible.

| Champ | Effet |
|---|---|
| source | mapper:Pseudo, id:Nombre, map:Titre si résultat unique, ou mode:tech |
| name, stars, ar | Nom original de difficulté, étoiles visées et AR optionnelle. Les étoiles restent estimatives. |
| mode | Accent créatif qui prend priorité sur les formes du profil. L'omettre pour se rapprocher de la référence. |
| calm, peaks | Indices de sections dès zéro. Protéger les passages calmes, ouvrir les SV aux accents. Indiquer explicitement les sections calmes d'un rythme reference. |
| lock | Indices propres à une diff, conserve les paramètres de la section. La géométrie finale dépend aussi de l'entrée, du seed et de l'échelle globale. |
| edits | Dictionnaire index → paramètres natifs de section. Dernier mot sur les grilles, sliders et formes. |
| adapt | Sur grille binaire explicite de 16 cases x et points, allège les longues chaînes en préservant une fin rapide. Aucun ajout automatique de frappe. Contrôler les jointures. |
| runLimit | Valeur indicative pour adapt, locale à la mesure. Les modes alt, stamina et finger-control ont leurs seuils propres. |
| scale | Intervalle d'ajustement du spacing, par défaut 0,85 à 1,18. Si la cible reste hors d'atteinte, revoir la densité musicale avant d'écarter toutes les notes. |
| manualSpacing | Si vrai, désactive l'ajout automatique de distance snap sous 4,5 étoiles. Réservé à la démo ou aux choix explicites. |
| bpm | Tempo utilisé pour sélectionner les voisins. Par défaut premier point rouge. Obligatoire si le plan dépend seulement d'une référence. |

Le spread repart de la table de difficulté du moteur selon les étoiles, sans hériter des réglages de difficulté globaux du brouillon. Reporter les réglages CS, HP, OD, SM souhaités dans targets[].difficulty du spread final. Vérifier les chemins audioDir, reference et outputDir sur le poste de génération. Pour comparer à difficulté égale, donner les mêmes étoiles aux cibles et inspecter les valeurs obtenues. Si des réglages ds sont explicites, ils restent prioritaires sur les petites diffs. Les plans V3 activent continueRuns pour maintenir le mouvement à travers la barre. Pour une cassure voulue, fixer cutEntry à true sur la section suivante et contrôler l'écart réel.

## Neuf directions de gameplay

Ces presets donnent des paramètres de placement. Ils nécessitent une grille musicale adaptée. Un changement de sliderShape seul ne transforme aucun cercle en slider.

| Mode | Travail du mapper | Risque à contrôler |
|---|---|---|
| tech | Alternance de snaps, sliders mixtes, cuts ponctuels | Accumuler les changements de vitesse sans repère |
| steeltech | Lignes brèves, angles secs, cut sur la frappe métallique, SV de pic 1,40 | Retour trop long après une release |
| slider-tech | Courbes en S et vélocité accentuée sur les sons prolongés | Une boucle qui cache la tête suivante |
| aim-tech | Back-and-forth puis rupture de direction | Double peine de lecture et d'aim |
| flow-tech | Arcs et variations douces de vitesse | Confondre lisibilité de l'arc et facilité du relâchement |
| speed-tech | Trails linéaires, cut en résolution | Cumuler vitesse de frappe et gros saut de sortie |
| finger-control | Groupes irréguliers, stacks sur les réponses | Stack illisible ou pression continue sans repos |
| alt | Sauts ouverts et alternance à 1/2 | Imposer inutilement un doigt de départ |
| stamina | Chaînes soutenues, faible distance intérieure | Ajouter une cassure tous les quatre beats |

## Vocabulaire de travail

- **Anchor**. Appui récurrent qui sert de repère. Revenir au même axe peut suffire. Vérifier le stacking si la position revient exactement.
- **Re-aim et reset**. Un re-aim demande de réacquérir une cible après un changement de geste. Un reset offre le temps de replacer le curseur ou de retrouver le doigt de départ.
- **Wiggle et cut**. Un wiggle alterne de petites déviations autour d'un axe. Un cut introduit une rupture localisée. Sur une montée de batterie, essayer le wiggle sur les roulements et réserver le cut à la réponse.
- **Overaim et underaim**. Dépasser la cible ou s'arrêter trop tôt. Vérifier la vitesse attendue sur les deux transitions précédentes avant de déplacer le cercle raté.
- **Slider exit, flick, snapback**. La sortie part de la queue réelle. Le flick accélère vers l'accent. Le snapback ramène brutalement vers l'origine. Un reverse pair en nombre de spans finit à la tête.
- **Kick slider et buzz slider**. Le premier ponctue une attaque avec une courte tenue. Le second matérialise des répétitions très rapprochées. Contrôler les sons de repeat au casque.
- **Rhythm complexity et finger control**. Lire la succession des intervalles et exécuter les changements de doigts sont deux charges distinctes. Taper la phrase sur une position fixe aide à les séparer de l'aim.
- **Spacing contrast et velocity change**. Mesurer la distance par unité de temps. Doubler une distance quand le temps double ne crée pas une accélération.
- **Anti-flow et bait**. Une rupture ou une fausse anticipation doit pouvoir être relue avec un repère musical. Tester avec puis sans hitsounds.
- **Tension, release et callback**. Faire reconnaître un motif, augmenter une seule contrainte, résoudre sur une note forte et rappeler le geste plus tard en version allégée.

## Contrôle après génération

Comparer les notes effectivement générées avec les sources à BPM comparable, sur une section calme, une entrée de chaîne et un pic. Noter les distances à 1/2 et 1/4 séparément, les longueurs de run, les virages, les sorties et la part de sliders. Un seed différent seul ne démontre aucun changement de style. Si deux diffs se ressemblent encore, changer une décision de couche ou de geste. Vérifier overlaps, extrémités des sliders, lisibilité AR/CS, volume des hitsounds, continuité et présence de l'audio dans le .osz. Signaler les limitations de test et tout écart aux étoiles.
