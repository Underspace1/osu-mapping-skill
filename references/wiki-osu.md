# Ce que dit le wiki officiel d'osu! (synthèse, déc. 2026)

Sources lues : Ranking_criteria, Ranking_criteria/osu!, Ranking_criteria/Difficulty_naming, Beatmapping, Beatmapping/Mapping_techniques (Basics, Rhythm, Jumps, Sliders, Making_good_sliders, Formations), Beatmapping/Hitsound, Beatmapping/Overmapping, Guides/How_to_time_songs, Guides/Setting_the_offset_on_the_correct_beat, Offset, Client/Beatmap_editor/Timing, Guides/Audio_editing (tous sur osu.ppy.sh/wiki/en/…). Les chiffres mesurés sur la bibliothèque de l'utilisateur sont dans `theorie-mapping.md` ; ce fichier-ci donne les **règles et principes officiels** qui les encadrent. À lire avant de concevoir une map, en particulier §1 (timing) et §3 (suivre la musique).

## 1. Le timing passe avant tout

- « Les maps doivent être parfaitement timées » : BPM et offset de chaque point rouge exactement synchronisés avec le son. Une map mal timée n'est même pas examinée pour le ranking. **On ne place aucune note tant que le timing n'est pas sûr.**
- Le **premier point rouge doit tomber sur un temps fort** (downbeat) : là où la batterie frappe le plus fort, où la voix monte, où l'intensité change, où tombent souvent les finishes/crashs. La grande barre blanche de l'éditeur doit coïncider avec ce temps fort. Si le métronome ne colle pas aux temps forts, c'est l'offset (décalé d'un ou plusieurs temps) ou la signature (4/4 en général, 3/4 pour une valse) qui est faux.
- Méthode des mappeurs : taper le tempo (~30 s), régler l'**offset** d'abord (lecture à 50 %, premier tic = premier temps), puis le **BPM** en écoutant toute la chanson : la dérive s'accumule, donc on vérifie au milieu et à la fin. Essayer d'abord un BPM entier, puis des décimales.
- Tolérances : objets à moins de **2 ms** d'un tic de la grille ; en test, erreur moyenne d'avance/retard de **3–5 ms** maximum, moins de 5 % de notes « mal timées ». Une erreur sous 3 ms ne compte pas.
- Tempo variable (musique live, accélérations) : un nouveau point rouge à chaque changement, le moins possible. Les points rouges doivent être **identiques dans toutes les diffs** du set.
- Un point rouge remet le compteur de mesure à zéro ; pas deux points (rouges ou verts) au même instant, pas de point vert avant le premier rouge, et le premier rouge ne doit pas activer le kiai (on met un vert au même endroit).
- Couper ou réencoder l'audio change le timing : toujours timer **après** toute modification du fichier.

Conséquences pour le skill : le BPM est fiable à ±0,05 avec `audio`/`align`, mais **le temps fort peut être décalé d'un temps entier** sur une musique très régulière. Vérifie toujours que le premier point rouge et les débuts de kiai tombent sur des temps forts audibles (crash, entrée de la voix, retour de la grosse caisse), et fais tester la map en jeu (F5 dans l'éditeur affiche l'erreur moyenne).

## 2. Règles par difficulté (Ranking Criteria osu!)

| | Easy | Normal | Hard | Insane | Expert |
|---|---|---|---|---|---|
| Rythme (guideline) | surtout 1/1, 2/1 | surtout 1/1, 1/2 occasionnel | surtout 1/2, 1/4 occasionnel | libre | libre |
| Chevauchement interdit (règle) | objets ≤ 1 temps d'écart | idem | objets ≤ 1/2 temps | guideline : ≤ 1/4 | — |
| Streams | aucun | aucun | **pas plus de 5 notes** (un court slider à retour peut remplacer) | pas de cross-screen ni de streams espacés (techniques d'Expert) | libre |
| Distance snap | 0,8×–1,2× | 0,8×–1,3× | libre, mais **pas le même espacement pour deux rythmes différents** ; sauts sur les emphases | libre | libre |
| SV | ≤ 1,3, peu de changements | ≤ 1,3 | libre | libre | libre |
| Sliders | pas de 1/1 à plusieurs retours, pas de slider < 1/2 temps, formes simples | pas de 1/2 à plusieurs retours, ≤ 4 sliders 1/2 d'affilée (diff la plus basse) | ticks de slider sans hitsound | chemin toujours lisible | idem |
| Spinner min / repos après | 4 / 4 temps | 3 / 2 | 2 / 1 | — | — |
| AR | ≤ 5 | 4–6 | 6–8 | 7–9,3 | ≥ 8 |
| OD | 1–3 | 3–5 | 5–7 | 7–9 | ≥ 8 |
| HP | 1–3 | 3–5 | 4–6 | 5–8 | ≥ 5 |
| CS | ≤ 4 | ≤ 5 | ≤ 6 | ≤ 7 | ≤ 7 |

Normal quand c'est la diff la plus basse : pas plus de **3 clics 1/2 d'affilée**, un trou d'au moins 1/1 toutes les 2 mesures, les 1/2 cliqués doivent se chevaucher à l'écran.

**Spread** : la durée de jeu (drain) fixe la diff la plus basse autorisée — moins de 2:30 → elle ne doit pas dépasser Normal ; 2:30–3:15 → Hard ; 3:15–4:00 → Insane. Pas de niveau sauté au-dessus, pas d'écart « drastique » entre deux diffs, noms progressifs (Easy, Normal, Hard, Insane, Expert ; alternatives : Advanced, Hyper, Extra, Extreme). La diff la plus haute doit correspondre au ressenti de la chanson. Chaque diff dure au moins 30 s.

Général : aucun objet hors écran (4:3) ; chaque partie cliquée a un hitsound audible ; les débuts de slider et cercles tombent sur des sons distincts ; une fin de slider sans son se cale sur 1/4 (ou 1/6 en ternaire) ; **un kiai commence sur un son** ; preview point identique dans toutes les diffs ; pas deux objets sur le même tic, au moins 10 ms entre un cercle et l'objet suivant, 20 ms après une fin de slider. Audio MP3 ≤ 192 kbps (ou Ogg ≤ 208), ≤ 48 kHz.

## 3. Suivre la musique : les principes

- **Chaque note = un son entendu.** Placer des notes sur des tics où il n'y a rien (ex. des 1/4 bleus quand le son n'a que des 1/2 rouges) s'appelle l'**overmapping** : déconseillé, sauf si le rythme ajouté colle à la chanson et crée une emphase utile. C'est le défaut des grilles uniformes `x.x.` posées partout.
- **Jumps** : « Est-ce que quelque chose dans la musique ou le rythme suggère un saut ici ? » Si non, pas de saut. Les sauts servent à l'emphase (sons forts), au ressenti, à séparer des combos. Copier des sauts d'Insane sans raison musicale « crée un fouillis ». Easy/Normal : petits sauts, beaucoup de temps entre les objets.
- **Streams** : seulement là où un instrument joue vraiment en 1/4 (roulement, fill, notes rapides). Exemple du wiki : un instrument frappe souvent trois notes à 1/4 d'écart → un triple à chaque fois. Les deathstreams et les aller-retours sont des outils de diffs dures.
- **Sliders** : pour les sons **tenus** (voix ou note longue). Grands sliders en arc pour les notes longues et culminantes ; ralentir le slider (SV) pour une note tenue de la voix ; sliders courts à retour sur le temps ou le demi-temps pour rester lisibles. Bien finir les sliders (extrémités propres, pas de boucles ratées).
- **Hitsounds** : actifs sur ce qu'on clique (claps sur la caisse claire, finishes sur les crashs), calés sur le temps quand on clique juste ; passifs (retours de slider, fin de spinner) plus discrets.
- **Cohérence** : une même phrase musicale reçoit le même motif (ou une variation lisible). La symétrie aide si elle se remarque.
- **Sections calmes** (« drain sections ») : moins de notes ou des sliders plus lents, seulement si la chanson le suggère.
- **Formations connues** (à doser) : triangles, carrés, étoiles (5 cercles à 1/2), « divebomb » (finit par un slider), aller-retours (diffs dures), trains de sliders de même longueur, « hub and spoke » (≥ 8–9 objets à 1/2).

## 4. Ce que le wiki ne dit pas (et qu'on tire de la bibliothèque)

Le wiki ne détaille ni le choix de la couche à suivre (batterie, voix, mélodie), ni la courbe d'intensité par section, ni la progression d'un spread en étoiles. Pour ça, voir `theorie-mapping.md` (chiffres mesurés sur 27 739 diffs) : batterie dans les parties énergiques, voix/mélodie dans les parties calmes ; intensité maximale au kiai ; progression des distances et des angles par tier.
