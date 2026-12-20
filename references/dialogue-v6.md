# Une phrase suffit

Le joueur parle de sensations. L’assistant traduit, interroge si nécessaire, puis contrôle son interprétation. Utiliser le dernier fichier accepté, le son et les préférences explicites de la conversation. Une préférence ponctuelle ne devient permanente que sur demande.

## Décider avec le joueur

1. Identifier création, retouche ou retour arrière. Relever difficulté, passage, éléments à préserver, interdictions et marge de liberté. Une référence de style ne change pas la musique. Si le son manque pour créer, demander le fichier ou son emplacement.
2. Reformuler en une phrase de joueur. En interne, écrire pour chaque section la couche suivie, la subdivision, le geste, le point culminant, la récupération et le raccord. Relever les temps sur le son. Vérifier les négations, les nombres, les changements de section et la portée de « seulement » à partir du texte original.
3. Quand plusieurs décisions plausibles changent le jeu, poser directement une à trois questions avec request_user_input_async ou AskUserQuestion si disponible, sinon donner des choix numérotés en conversation. Recommander en premier la réponse la mieux soutenue par la musique. Ne jamais présenter le JSON au joueur comme questionnaire. Attendre la réponse avant les changements concernés. Avancer sur l’analyse indépendante. Si le joueur délègue ou si le choix est mineur, choisir et indiquer l’hypothèse.
4. « Trop dur au deuxième refrain » → « Qu’est-ce qui te fait rater ? » Proposer « Les sauts sont trop loin », « Mes doigts fatiguent », « Je perds la suite à l’écran ». Si le fichier permet de situer ce refrain, ne demander aucun minutage. Si deux diffs restent possibles, proposer leurs noms réels. Si le joueur demande seulement de déplacer le fond, laisser le gameplay intact.

| Phrase | Lecture de mapping à tester | Vérification |
|---|---|---|
| Une 5★ fluide qui respire avant le refrain | Suivre les tenues avec des sliders en S, relâcher la densité sur la fin du couplet, conserver une entrée tangentielle, élargir sur le premier accent du refrain | Contrôler la distance depuis la queue réelle du slider et mesurer les étoiles après export |
| Ça doit taper sans me tuer les doigts | Sur le kick, augmenter le contraste de spacing en 1/2, réserver les triples en 1/4 aux fills audibles | Examiner les enchaînements de bursts et le repos entre eux |
| Du stream mais je veux pouvoir souffler | Phrases en arc sur la double pédale, couper sur les vrais silences, préparer la sortie avant la tenue | Comparer longueur des runs et temps de récupération au BPM local |
| Je me perds en sortie de slider | Limiter les croisements visibles, ouvrir l’angle de sortie, tenir compte des repeats | Revoir la fenêtre de préapparition à l’AR choisi et les stacks au CS réel |
| Garde le rythme, moins loin | Réduire les distances sur le motif indiqué, verrouiller temps et types | Comparer aussi les transitions vers les deux voisins extérieurs |

### Assistant de préparation

Depuis la racine du skill, avec Python 3.10+.

```sh
python scripts/brief.py "Une 5★ fluide sans jumps" --out demande.json
python scripts/styles.py spread plan.json demande.json variations
python scripts/brief.py "Du tech ou du flow à 5 étoiles"
```

Le script propose des pistes par règles lexicales. Corriger les interprétations avec le contexte. Pour reprendre après réponse, fournir --answers reponses.json avec par exemple `{"mode":"slider-flow","stars":5,"count":1}`. Les clés optionnelles incluent mappers, intent, rangeMs, action et cible. Traduire les intervalles en millisecondes et les choix en valeurs concrètes. Pour une demande mixte, distribuer les styles dans le plan par section. Les champs prompt et contraintes documentent la demande. Le moteur de spread ne les applique pas automatiquement. Adapter le plan selon le format documenté, contrôler le fichier généré contre chaque restriction, corriger puis relancer V5. Si un point reste incertain, le signaler.

## Retoucher en une phrase

Accepter « B mais plus doux », « comme avant », un passage nommé ou un repère unique. Pour ce dernier, localiser le motif complet autour du repère et clarifier si plusieurs motifs sont possibles. Garder la version validée comme base de comparaison. À « annule », reprendre sa sauvegarde exacte. Créer un dossier différent à chaque essai et garder le lien entre le choix A/B et le fichier.

```sh
python scripts/fiche.py mix.ogg Retour.html --diff spaced-stream --de 0:16.833 --a 0:19.500
python scripts/retouche.py examples/Quatre-lectures.osz essai --diff spaced-stream --de 0:16.833 --a 0:19.500 --action resserrer --cible streams
python scripts/retouche.py examples/Quatre-lectures.osz deco --diff precision --action fond --fond examples/fonds/fond-3.jpg
```

Joindre la fiche HTML avec le son lorsque sa distribution est permise, sinon fournir scripts/retour.html pour charger un son local. Le joueur boucle le passage, choisit son ressenti et colle la phrase dans le chat. La fiche ne transmet rien automatiquement.

Le script modifie les coordonnées des cercles intérieurs de motifs détectés entre les bornes incluses. Actions resserrer, ouvrir, lisser. Cibles streams, jumps, tout. A utilise la force demandée, B la moitié. Les déplacements réels varient selon le motif. Pour le fond seul, une variante. Un .osu isolé doit retrouver ses ressources dans son dossier de jeu. Préférer le .osz complet. Ne jamais élargir la zone si aucun cercle ne convient. Pour modifier rythme, sliders, spinners ou SV, éditer localement le plan ou les objets, restaurer les points de contrôle à la sortie et comparer les objets hors zone. Vérifier les deux raccords, les autres diffs, le diagnostic géométrique et l’écoute V5 avant livraison. Résumer le changement mesuré et offrir le retour à l’original.

## Choisir une image

```sh
python -m pip install Pillow
python scripts/fonds.py search galerie --query "night mountains" --sources commons cleveland nasa wallhaven -n 3
python scripts/fonds.py search perso --local "Images" -n 5
python scripts/fonds.py pick galerie 2
```

Utiliser un dossier neuf. Rechercher avec des mots visuels génériques, sans envoyer le fichier du joueur. Pour un choix hors ligne immédiat, ouvrir examples/fonds/index.html et prendre le fond-N.jpg déjà fourni. Proposer trois images numérotées adaptées à la lumière du morceau et lisibles avec le dim du jeu. Contrôler le cadrage 16:9, le contenu, la résolution et les droits sur la page source avant diffusion. Conserver le crédit du .txt et indiquer les modifications. Wallhaven ne garantit pas les droits de redistribution. Vérifier les exceptions NASA et la licence propre à chaque fichier Commons. Si une source échoue, utiliser les autres ou la collection locale. Renseigner background dans le plan avec le chemin du JPEG choisi.
