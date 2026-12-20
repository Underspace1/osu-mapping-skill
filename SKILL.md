---
name: osu-mapping
description: Crée des maps (beatmaps) osu!standard jouables (.osu / .osz) à la demande — jump maps, stream maps, hybrides, tech, flow, de Easy à Extreme, plus ou moins agressives, une seule diff ou un mapset complet visant des étoiles précises (ex. « de 2 à 10 étoiles ») — en imitant au besoin le style d'une map envoyée par l'utilisateur ou d'un mappeur connu (Sotarks, Lasse, Monstrata, browiec, DeviousPanda…) — à partir des sons présents dans le dossier Songs d'osu! ou de n'importe quel mp3 envoyé (le timing est alors repris de maps publiées trouvées en ligne et calées sur le fichier, ou détecté dans l'audio), en s'appuyant sur une analyse de la bibliothèque osu! de l'utilisateur (statistiques par niveau, par mappeur et par pattern). Contient la théorie du mapping (BPM, snaps, distance spacing, types de jumps, d'aim et de streams, spaced/linear/cut streams, bursts, stamina, kick/buzz sliders, SV, new combos) des profils de style de 30 mappeurs, un calcul d'étoiles calibré sur osu!.db, et des outils PowerShell pour trouver un son, lire sa structure, profiler un style, générer, contrôler et prévisualiser une map. Utilise ce skill dès que l'utilisateur parle de mapper, créer/générer une map ou une diff osu, d'un pattern osu (jumps, streams, triangles, aller-retours, deathstream…), d'analyser une map osu, un mappeur ou ses propres maps (« analyse toutes mes maps », « mon profil de joueur », « mappe pour moi »), de s'inspirer d'une map ou du style d'un mappeur, de faire plusieurs difficultés / un spread / des étoiles, ou d'expliquer le mapping, même s'il ne dit pas « skill » ou écrit « maps sous »/« map au-dessous » (dictée vocale de « maps osu »).
---

# osu-mapping

Ce skill fabrique des beatmaps osu!standard à partir d'une demande en langage naturel (« fais-moi une jump map brutale sur INTERNET YAMERO, niveau Extra »). Réponds à l'utilisateur en français.

Le point clé à garder en tête : **tu n'entends pas la musique**. Une bonne map suit la musique, donc tout le travail rythmique passe par une *map existante du même son* (la « référence », dans le dossier Songs ou trouvée en ligne) : elle donne le timing exact, la structure (intro, couplets, refrains en kiai, pauses) et un rythme déjà calé sur les sons. Le skill réutilise ou réécrit ce rythme, et recalcule toute la géométrie selon le style demandé.

## Méthode simple (à suivre pour chaque demande, même en une phrase)

0. **Profil du joueur** : lis `<dossier de travail>\osu-mapping-workspace\profil-joueur.md` s'il existe. Il contient son niveau réel (étoiles qu'il joue et réussit), ses réglages (AR/CS/OD), les patterns qu'il recherche par rapport à sa bibliothèque, ses mappeurs préférés et, s'il mappe, son propre style. Sers-t'en pour les choix par défaut et pour ordonner les options de tes questions : ses mappeurs préférés en premier, l'option « recommandé » selon ses goûts. Il ne remplace jamais ce qu'il demande. Si le fichier n'existe pas, a plus de 30 jours, ou si l'utilisateur demande « analyse toutes mes maps / mon profil », lance `joueur` (1–3 min) et résume-lui le profil en 5–6 lignes.

1. **Poser les questions qui manquent** (voir ci-dessous) — une seule fois, avec des choix.
2. **Timing d'abord** : trouver la référence (Songs → `find` ; sinon en ligne → `online`/`fetch`/`align`). Rien n'est placé tant que BPM, offset et temps fort ne sont pas vérifiés (`references/wiki-osu.md` §1).
3. **Écouter avec les yeux** : `inspect` sur la référence → découper en sections (intro, couplet, montée, refrain/kiai, cassure, outro) et noter quels sons chaque section suit.
4. **Une référence par niveau** : diff légère existante pour Normal/Hard, diff dense pour Insane+, `densify` au-delà du plafond. Jamais de grilles uniformes inventées.
5. **Placement appris, style par section** : le générateur place chaque mesure **par l'exemple** (`"patterning": "library"`, par défaut) — il reprend la géométrie de vraies mesures de la bibliothèque qui ont exactement le même rythme, au même niveau : c'est ce qui donne des sliders de la bonne taille au bon endroit, des sauts qui partent du bout des sliders, des lignes/triangles/étoiles là où les mappeurs les mettent pour ce rythme. Ne pas inventer la géométrie à la main. Le style demandé se règle **par section** avec `libPrefer` (ex. drops `"linear,triangle"`), `sv` (sliders lents dans les passages calmes, plus rapides dans les drops) et `"nc": "library"` ; règles du tier respectées (`references/wiki-osu.md` §2). Si `library-mesures.tsv` n'existe pas, lancer `libindex` d'abord.
6. **Fond d'écran** : `bg -Query` avec 2–3 mots-clés tirés du son (genre, ambiance, couleurs, univers de l'artiste), proposer 3 images à l'utilisateur (question à choix, avec le lien de chaque page), puis `bg -Id <choix>` et `"background"` dans le plan. Citer la page source dans la description de la map.
7. **Contrôler puis livrer** : `patterns -Path <map>` doit ressembler à la ligne du même niveau dans `osu-mapping-workspace\patterns-report.md` (notamment la part de notes près des bords) ; étoiles, 0 hors écran, chevauchements ≈ 0, `preview` regardé ; dire honnêtement ce qui est incertain (temps fort, offset à ±20 ms) et ce qu'il faut tester en jeu.

### Questions à poser quand la demande est courte

Si l'outil de questions à choix (`AskUserQuestion`) est disponible, l'utiliser **avant de commencer**, en un seul appel (4 questions maximum, 2–4 choix chacune, l'option recommandée en premier avec « (recommandé) »). Ne demander que ce que le message ne dit pas ; ce que l'utilisateur a déjà précisé ne se redemande pas. Sans cet outil, poser les mêmes questions en liste numérotée avec des choix.

**L'utilisateur préfère qu'on lui pose des questions plutôt qu'on devine.** Dès qu'un choix artistique n'est pas tranché par sa demande, demande-lui avant de mapper : type de jumps, ressemblance avec la map d'inspiration, voix de mappeur par diff, traitement des passages calmes, streams. Une deuxième série de questions est acceptable si la première ouvre de nouveaux choix. Formule les questions et les choix avec le **vocabulaire osu!** de `references/vocabulaire-patterns.md` §6 (aller-retours, échelles, linéaires, cross-screen, étoiles, carrés, speed jumps, spaced streams, cut streams, kick sliders…). Chaque choix dit en une ligne à quoi il ressemble et cite un mappeur qui le fait, chiffres mesurés à l'appui (par ex. « Carbone : 73 % de cross-screen »). Si une map existante du même son a plusieurs diffs, mesure-les d'abord avec `jumpstyle` pour proposer des voix réelles.

Questions types (en choisir au plus 4, les plus utiles) :
- **Difficulté** — « Une seule diff ou un set ? » : *Un set complet Normal → Expert (recommandé)* / *Une diff Insane (~5★)* / *Une diff Extra (~6★)* / *Une diff Extreme (7★+)*. Si l'utilisateur donne déjà des étoiles, ne pas demander.
- **Style** — « Quel genre de map ? » : *Jumps (sauts sur les temps forts)* / *Streams (suites de notes rapides)* / *Hybride jumps + streams (recommandé pour une chanson énergique)* / *Flow / sliders (confortable)*.
- **Intensité** — « Quelle agressivité ? » : *Standard (recommandé)* / *Douce* / *Agressive* / *Brutale (cross-screen, longues chaînes)*.
- **Timing / BPM** (seulement si le son n'est pas dans Songs) — d'abord lancer `audio` pour proposer le BPM détecté : « J'ai détecté 174 BPM. Comment caler la map ? » : *Reprendre le timing d'une map publiée du même son (recommandé)* / *Utiliser le BPM détecté* / *Je donne BPM et offset (éditeur osu!, F6)*.
- **Portion** (chanson longue) — *Chanson entière (recommandé)* / *Refrain / drop seulement* / *Version courte (~1:30)*.
- **Style tech** (si l'utilisateur parle de tech ou de sliders travaillés) — *Tech léger : formes et angles tech, vitesses de sliders constantes (recommandé)* / *Tech complet : vitesses de sliders variables (points verts)* / *Pas de tech*. → `libPrefer: "tech"`, plus `libSv: true` pour le tech complet.
- **Type de sauts** (si l'utilisateur veut une jump map sans préciser) — *Formes variées : triangles, aller-retours, carrés (recommandé)* / *Aller-retours gauche-droite / haut-bas* / *Sauts longs et linéaires* / *Étoiles et carrés croisés (agressif)*.
- **Fond d'écran** (posée après la recherche `bg -Query`, sur les 3 meilleures images) — *Image 1 (recommandé)* / *Image 2* / *Image 3* / *Garder le fond de la référence*. Télécharger une image demande l'accord de l'utilisateur : son choix dans cette question vaut accord pour cette image.

Après les réponses, annoncer en 2–3 lignes le plan retenu (son, référence, diffs visées, style par section), puis enchaîner sans redemander.

## Contraintes de l'utilisateur

- Tous les fichiers vont dans le **dossier de travail** : `%OSU_MAPPING_HOME%` s'il est défini, sinon `Documents\osu-mapping`. Les maps générées vont dans `<dossier de travail>\osu-maps-generees\`, les plans et essais dans `<dossier de travail>\osu-mapping-workspace\`. Rien n'est créé ailleurs. Le dossier Songs (`%LOCALAPPDATA%\osu!\Songs`) se lit mais ne s'écrit pas, sauf demande explicite.
- Pas de Python/Node sur la machine : tout passe par `scripts/osu.ps1` (Windows PowerShell 5.1 + C# compilé à la volée).

## Outils

Toutes les commandes : `& "<chemin du skill>\scripts\osu.ps1" <commande> ...` (chemin du skill : en général `%USERPROFILE%\.claude\skills\osu-mapping`). Chaque appel compile le C# (~3 s).

| commande | usage |
|---|---|
| `find -Query "mots"` | cherche un son dans Songs, liste ses diffs (BPM, objets, AR/OD/CS, durée, densité) |
| `list -Path <dossier>` | liste les diffs d'un dossier |
| `inspect -Path <.osu> [-Divisor 4]` | timing, kiai, pauses, puis **une ligne par mesure** : index `mXXX`, ms, kiai, grille rythmique, nb d'objets, distance moyenne |
| `analyze -Path <.osu>` | résumé des patterns (streams, jumps, angles, sliders, rythme) + étoiles estimées |
| `stars -Path <.osu>` | étoiles estimées (et les étoiles osu! si la map est dans osu!.db) |
| `profile -Path <.osu, dossier ou .osz> [-Name nom]` | extrait le **style** d'une map envoyée → `osu-mapping-workspace\profils\<nom>.json` (un .osz est décompressé dans `osu-mapping-workspace\imports`) |
| `mapper -Name "<nom exact>" [-MinStars 4 -MaxStars 99]` | style d'un mappeur à partir de toutes ses diffs de la bibliothèque |
| `mappers [-Limit 40]` | mappeurs les plus présents dans la bibliothèque (nombre de diffs, étoiles) |
| `spread -Path <spread.json>` | **plusieurs difficultés** visant des étoiles (ex. 2 à 10), réglées automatiquement, dans un seul `.osz` |
| `generate -Path <plan.json>` | génère le .osu (+ .osz) et affiche le contrôle |
| `preview -Path <.osu> -From <ms> [-To <ms>] [-Measures 1]` | image PNG des patterns (à ouvrir avec Read pour vérifier visuellement) |
| `library [-Limit N]` / `calibrate` | ré-analyse la bibliothèque / recalibre le calcul d'étoiles (après l'ajout de beaucoup de maps) |
| `online -Query "artiste titre" [-Limit 15]` | **son absent de Songs** : cherche des maps de ce son sur internet (API de recherche de catboy.best, lecture seule) → sets, BPM, statut, et pour chaque diff : **id**, étoiles, durée, nb d'objets |
| `fetch -Id <id de diff> [-Name dossier]` | télécharge le `.osu` d'une diff depuis `https://osu.ppy.sh/osu/<id>` (fichier texte officiel, sans connexion) dans `osu-mapping-workspace\online\<dossier>` |
| `audio -Path <son.mp3>` | analyse l'audio lui-même : BPM, offset du 1er temps fort, puis une ligne par mesure (énergie, grosse caisse, caisse claire, charleston, grille des attaques) |
| `align -Path <son.mp3> -Ref <.osu>[;<.osu>…] [-Name dossier] [-Window 3000] [-Shift ms]` | cale une map trouvée en ligne sur **le fichier de l'utilisateur** : tempo (étire la map si la version est plus lente/rapide), décalage, tableau des candidats à ±1–3 temps (attaques, marche d'énergie au kiai, hitsounds), dérive, position des temps forts et des kiai après calage ; écrit une copie calée + l'audio dans `online\<dossier>\aligne\` → à utiliser comme `reference`. Plusieurs diffs **du même set** séparées par `;` = calage conjoint (plus fiable). `-Shift` impose un décalage vérifié à la main |
| `joueur [-Limit 1500] [-Name pseudo]` | **profil du joueur**, en lecture seule, à partir de toute sa bibliothèque : maps jouées et récentes, notes obtenues (zone de confort), collections perso (les packs osu!collector « o!c » sont ignorés), mappeurs les plus joués avec leur signature, patterns recherchés par rapport à la bibliothèque, ses propres maps (pseudo lu dans `osu!.<pseudo>.cfg`). Écrit `profil-joueur.md` et `profil-joueur.json`, avec des consignes pour mapper pour lui |
| `jumpstyle -Path <.osu>` | **grammaire des sauts d'une map envoyée, 1/4 compris** : formes (aller-retour, zigzag, triangle, étoile, linéaire), échelles de traits parallèles, espacement par phrase, écran, NC, kick sliders, puis consignes à recopier dans le brief. Obligatoire avant de s'inspirer d'une map, et à relancer sur sa propre map pour comparer |
| `remap -Path <spec.json>` | modifie des diffs existantes au lieu de régénérer. `"mode": "uniform"` (échelle unique autour du centre, lignes gardées, conseillé pour les jump maps) + `"mirror"` ; sinon mode par combos. Par cible : `starOffset`, CS/AR/OD, `kicks`, `quarterJumps`, **`splice`** (greffe d'une portion d'une autre diff calée) et **`sections`** (recomposition lisible avec `"pattern": "lines"` ou `"cross"`, voir Variante C) |
| `jumpstyle` (sans `-Path`) `[-Limit 4000]` | mesure le **vocabulaire** sur la bibliothèque : formes par niveau, streams (triples, bursts, deathstreams, espacés, empilés, coupés), voix des mappeurs, exemples par terme → `osu-mapping-workspace\vocabulaire-report.md` |
| `patterns [-Limit 1500]` / `patterns -Path <.osu>[;<.osu>]` | mesure la **géométrie des sauts** (formes qui se referment, taille, orientation, place à l'écran, emphase, combos) de la bibliothèque, ou d'une map générée pour la comparer à la bibliothèque |
| `bg -Query "mots"` / `bg -Id <id> -Name <dossier>` | **fond d'écran** : cherche sur wallhaven.cc (tout public, 16:9, ≥ 1920×1080, lecture seule) ; puis télécharge l'image choisie et la met aux normes osu! (1920×1080 max, < 2,5 Mo) dans `osu-mapping-workspace\backgrounds\<dossier>\bg.jpg` → clé `"background"` du plan |
| `bursts` | statistiques des bursts de la bibliothèque par niveau (longueur, départ dans le temps, espacement / saut d'entrée, virages d'entrée et de sortie, courbure) |
| `libindex` | **apprentissage** : indexe toutes les mesures de la bibliothèque (grille rythmique exacte + placement choisi par le mappeur : distances, virages, sliders, combos) → `osu-mapping-workspace\library-mesures.tsv` (~30 s, 25 900 diffs, 2,8 M de mesures). À relancer après l'ajout de beaucoup de maps. C'est ce que le générateur utilise par défaut pour placer les notes |
| `densify -Path <.osu> -Ranges "16-31,36-51"` | grilles densifiées d'une référence (sliders → cercles tous les 1/2 temps, buzz → triples, syncopes gardées) pour dépasser un **plafond d'étoiles** sans sauts démesurés ; à coller dans les sections d'un plan « rythme dense » |

## Références à lire

- `references/vocabulaire-patterns.md` — **lis-le avant toute question à l'utilisateur et avant toute map Insane+** : vocabulaire du patterning (aller-retour, zigzag, linéaire, triangle, carré, étoile, échelle, cross-screen, speed jumps ; triples, bursts, streams, deathstreams, spaced/stacked/cut streams ; kick/buzz sliders, SV), mesuré sur 3 960 diffs. Contient les règles de lisibilité, les voix de mappeurs (qui fait quoi) et les questions types. Le rapport chiffré complet, avec des exemples réels (fichier | ms) par terme, est `osu-mapping-workspace\vocabulaire-report.md`, régénéré par `jumpstyle` sans `-Path`.
- `references/bursts-tech-sliders.md` — **lis-le pour toute map avec bursts/streams, pour le style tech, et avant de juger des sliders** : règles mesurées des bursts (≈ ¼ du saut d'entrée, entrée à 60–80°, 3–4 notes), style tech (`libPrefer: "tech"`, `libSv`), sliders propres, continuité d'espacement par phrase.
- `references/patterns-jumps.md` — **lis-le avant toute map Insane et plus** : comment les vrais mappeurs posent leurs sauts (formes, taille, orientation, place à l'écran, emphase, mesuré sur 1 497 diffs + guides), et les formes disponibles dans `jumpShape`.
- `references/wiki-osu.md` — **lis-le avant de concevoir une map** : règles officielles du wiki osu! (timing, temps fort, règles par difficulté, spread, overmapping, quand faire un saut/stream/slider).
- `references/theorie-mapping.md` — **lis-le avant de concevoir une map** : principes, types de jumps/streams/sliders, valeurs par tier mesurées sur la bibliothèque, leviers d'agressivité, recettes par style.
- `references/format-plan.md` — **lis-le avant d'écrire un plan** : toutes les clés du JSON et la notation rythmique.
- `references/mappeurs.md` — **lis-le quand on parle d'un mappeur ou d'un style** : familles de styles et fiche chiffrée de 30 mappeurs ; leurs profils JSON sont dans `references/profils/`.
- `references/stats-bibliotheque.md` — tableaux bruts par tier (quantiles, cellules rythmiques, mesures les plus fréquentes) si tu as besoin d'un chiffre précis.

## Déroulé

### 1. Comprendre la demande
Repère : le son, le niveau visé (Hard / Insane / Extra / Extreme ou étoiles approximatives), le style (jump, stream, hybride, tech, flow, alt, stamina), l'agressivité (douce → brutale), la portion (map entière, refrain seulement…), et d'éventuels désirs précis (cross-screen, deathstream, kick sliders, CS…). Ce qui manque parmi difficulté, style, intensité et timing se demande **une fois**, avec les questions à choix de la « Méthode simple » ; les petits détails restants (CS, SV…), choisis-les toi-même et annonce-les.

### 2. Trouver le son et la référence
`find -Query`. Choisis la référence selon la cible :
- map **Insane et plus** → la diff **la plus dense** du son (le plus d'objets) : elle suit le plus de sons, et on peut toujours en retirer ;
- map **Hard ou plus facile** → la diff existante **la plus proche du niveau visé** (AR/obj/s proches). Les filtres `halfs`/`beats` n'allègent pas une chanson déjà presque toute en 1/2 : partir d'une Extra pour faire une Hard donne une densité d'Insane.

Si le son **n'est pas dans Songs** (ex. un mp3 de Téléchargements), ne mappe pas « à l'aveugle » : suis la section **« Son absent de Songs »** plus bas.

### 3. Lire la structure
`inspect` sur la référence. Repère :
- les **kiai** (refrains/drops) et les mesures à forte densité → sections intenses ;
- les mesures vides ou très légères → intro, ponts, pauses ;
- les grilles répétées → motifs musicaux (même grille = même phrase musicale → même famille de pattern) ;
- les `xxxx` longs dans la référence = vrais roulements/streams dans la musique ; les `x.x.` = pulsation en croches ; les `o---` = sons tenus.
Découpe le son en sections (en mesures `mXXX`). Évite de couper au milieu d'une phrase : les sections commencent en général sur des multiples de 4 ou 8 mesures, ou au début d'un kiai.

### 4. Choisir les réglages
Prends les valeurs du tier dans `theorie-mapping.md` §8 (AR/OD/CS/HP/SM, distance des jumps, espacement des streams, densité), puis applique les leviers d'agressivité (§9).

Mode d'espacement : pour **Easy/Normal/Hard** (et les Insane « confort »), utilise `"ds"` (distance proportionnelle au temps, virages doux ; `dsEnd` pour une montée progressive). En mode `ds`, les clés de jumps (`jumpShape`, `jumpSpacing`…) sont **ignorées**. À partir d'une vraie Insane, n'utilise pas `ds` : utilise `jumpSpacing` + `jumpShape` et les clés de streams. Un réglage plus brutal = monter la distance (vers p75/p90), fermer les angles, allonger streams et chaînes de jumps, kick sliders, accents plus forts — pas seulement l'AR.

### 5. Concevoir le plan
Pour chaque section, décide :
- **le rythme** : `"reference"` (le plus fidèle à la musique), un filtre (`halfs`/`beats`) pour une diff plus facile, `refSliders: "circles"` pour une jump map, ou des grilles écrites à partir de celles d'`inspect` (densifier un `x.x.` en `xxxx` sur un vrai roulement, ajouter des triples `xxx.` sur les fills, transformer des 1/2 en kick sliders `o-x.`…). N'invente pas de notes là où la référence est vide : c'est probablement un silence.
- **les patterns** : forme des jumps (souvent une liste, ex. `"backforth,triangle"`), espacement (+ rampe `jumpSpacingEnd` sur les montées), forme et espacement des streams, sliders, SV, NC.
- **la courbe d'intensité** : intro/couplets plus calmes, montée, pic au kiai, retombée. Varier les formes entre sections évite la monotonie ; répéter la même forme sur les phrases qui se répètent rend la map lisible.

**Règles de qualité (à respecter même sur un prompt très court)** — une demande comme « map axée long jumps et linear jumps, de 2,5 à 7,77★ » décrit l'*accent* de la map, pas une recette à appliquer à chaque note :
- **Le rythme vient toujours d'une vraie map du son** (Songs, sinon en ligne : section « Son absent de Songs »). Ne jamais remplir une chanson de grilles uniformes (`x.x.` partout) écrites à la main : c'est ce qui donne une map « full jump » mal rythmée. Les grilles écrites ne servent qu'à retoucher une référence (densifier un kiai, ajouter un triple sur un fill) ou en tout dernier recours.
- **Les sliders restent sur les sons tenus** de la référence (`refSliders: "keep"`), avec `nc: "reference"` et `hitsounds: "reference"` : les NC et les claps/finishes du mappeur suivent la musique. `refSliders: "circles"` seulement si l'utilisateur veut explicitement une map sans sliders.
- **Le style demandé se règle par section** : les sauts longs/linéaires vont sur les drops, les refrains et les sections en noires (« hands up », temps forts), avec `accent` sur les temps forts ; intro, cassures et ponts restent plus calmes (`flow`, `wide`, sliders en courbe). C'est le contraste qui fait ressentir les sauts.
- **Une référence par niveau** dans un spread : diff légère d'un mappeur pour Hard/Insane, diff dense pour Extra+, version densifiée (`densify`) au-delà du plafond. Filtrer une jump map en `halfs` pour faire une Hard garde une densité d'Insane.
- **Contrôler la cohérence avant de livrer** : étoiles, sauts médians plausibles pour le tier (§8 de la théorie : une 7–8★ n'a pas besoin de 400 px de médiane), 0 hors terrain, chevauchements ≈ 0, et `preview` regardé sur un kiai.

Écris le plan dans `<dossier de travail>\osu-mapping-workspace\<nom>.json` avec `"output"` dans `osu-maps-generees` et `"osz": true` pour la version finale.

### 6. Générer et contrôler
`generate`, puis compare le contrôle à la cible : distance médiane des jumps, longueur/espacement des streams, angles, objets/s, objets hors terrain (doit être 0 pour les cercles), **chevauchements involontaires** (viser 0 ; la ligne donne les ms concernées) et nombre de pauses. Ensuite `preview` sur 2–3 passages clés (une section jumps, une section streams, un kiai) et **regarde l'image**. Sans `-To`, preview dessine 6 panneaux à partir de `-From`. Pour les jumps, utilise `-Measures 1` : avec 2 mesures, des notes qui ne sont jamais visibles en même temps semblent se chevaucher. Vérifie : pas de notes qui se superposent par accident, formes lisibles, streams qui ne se replient pas sur eux-mêmes, sliders dans l'écran. Corrige le plan (espacements, formes, seed) et régénère jusqu'à ce que ce soit propre. Un `"seed"` posé dans une section ne change que la géométrie de cette section : pratique pour refaire seulement un refrain raté. Deux ou trois itérations sont normales.

### 7. Livrer
Donne à l'utilisateur :
- le chemin du `.osz` (double-clic = import dans osu!, la diff apparaît dans la sélection) et du `.osu` ;
- un résumé : réglages (AR/OD/CS/HP/SM), style, ce que contient chaque section (« refrain m24–m40 : aller-retours 230→270 px, triples sur les fills, kiai »), les chiffres clés du contrôle ;
- ce qui mérite une retouche à la main dans l'éditeur (la génération est un très bon premier jet, un mappeur ajuste toujours quelques placements et hitsounds).
Propose une variante (plus dure / plus douce / autre style / autre seed) plutôt que d'en générer plusieurs sans qu'il le demande.

## Son absent de Songs — trouver une référence en ligne

Sans référence, le rythme ne peut venir que de l'analyse audio (pulsation et énergie, pas le chant ni les mélodies) : c'est le dernier recours. Les maps publiées sur osu! contiennent, elles, un timing vérifié par des humains et un rythme calé sur les sons. Ordre à suivre :

1. **Copier l'audio** dans `osu-mapping-workspace\<nom-du-son>\` (jamais travailler dans Téléchargements). Lire ses tags (artiste/titre) ; à défaut, le nom de fichier.
2. **Analyser l'audio** : `audio -Path <mp3>` → BPM détecté, offset, structure. On en a besoin dans tous les cas, pour vérifier ce qu'on trouvera en ligne.
3. **Chercher en ligne** : `online -Query "<artiste> <titre>"` (essayer aussi le titre seul, sans « feat. », sans « (Edit) »). Sinon `WebSearch` sur `osu.ppy.sh` / « <titre> osu beatmap » pour trouver un id de set, puis l'agent web pour lire la page du set et ses ids de diffs.
4. **Choisir les candidates** : même artiste et même titre, BPM proche du BPM détecté (±1), **durée proche de celle du mp3** (une diff de 55 s sur un son de 170 s est un cut), statut ranked/loved/qualified de préférence (timing vérifié), sinon graveyard. Pour un spread, prendre si possible plusieurs diffs du même set (une dense pour les diffs dures, une plus légère pour Hard/Insane).
5. **Accord pour télécharger** : télécharger un fichier demande l'accord explicite de l'utilisateur. Si sa demande dans la conversation en cours dit déjà de chercher/récupérer des maps en ligne, c'est cet accord : annonce simplement la liste retenue. Sinon montre-lui la liste (set, mappeur, diffs, ids, source `osu.ppy.sh/osu/<id>`, ~20–60 Ko de texte chacune) et demande une seule fois pour l'ensemble. Ne télécharge que des `.osu` depuis osu.ppy.sh ; ne télécharge pas de `.osz` depuis des miroirs (c'est l'audio de quelqu'un d'autre, et l'audio de l'utilisateur suffit).
6. `fetch -Id <id> -Name <nom-du-son>` pour chaque diff retenue.
7. **Caler sur le fichier de l'utilisateur** : `align -Path <mp3> -Ref "<diff1.osu>;<diff2.osu>" -Name <nom-du-son> -Window 3000`, **un appel par set** (les diffs d'un même set partagent l'audio : calage conjoint). Lire le rapport :
   - « Tempo : x0.9943… » → la version de l'utilisateur est un peu plus lente/rapide (rip ralenti, autre master) : la map est **étirée** automatiquement, c'est normal et utilisable si le score est net ;
   - « dans la marge de mesure » → même calage, timing gardé tel quel ; sinon décalage de N ms (autre rip / silence de début), précision ~±20 ms ;
   - score < 1.6× la médiane → probablement un autre montage ; **dérive** début/fin > 25 ms malgré l'étirement → coupes ou tempo variable : ne pas utiliser ;
   - la map s'arrête bien avant la fin de l'audio → cut / TV size : utilisable pour sa partie, compléter le reste d'après `audio`.
   - **Piège des musiques très régulières** (grosse caisse sur chaque temps : hardcore, EDM) : des décalages d'1 temps entier ont presque le même score. Règle calibrée sur 16 maps classées calées sur leur propre audio (bonne réponse connue) : **le meilleur score d'attaques est juste dans 15 cas sur 16** ; seulement si deux candidats sont à moins de 1 %, la marche d'énergie au kiai départage (16/16). Les **hitsounds ne départagent pas** (2/16) et la marche d'énergie seule se trompe souvent (les montées avant un drop sont déjà fortes) : ne pas les suivre contre un écart d'attaques ≥ 2 %.
   - **Croiser au moins deux sets de mappeurs différents** : après calage, la ligne « Après calage » donne la position des temps forts (modulo une mesure) ; des sets bien calés tombent sur la **même phase** (à ±20 ms). Un set décalé d'un nombre entier de temps : regarder son 2ᵉ candidat d'attaques (souvent à ~1 %), et le recaler avec `-Shift` s'il rejoint les autres. Les débuts de kiai peuvent différer d'un mappeur à l'autre (certains lancent le kiai sur la voix, d'autres sur le drop) : c'est un indice faible.
8. Utiliser les copies de `online\<nom-du-son>\aligne\` comme `reference` (plan ou spread). L'audio y est copié, donc le `.osz` le contient. Les métadonnées (artiste, titre, tags) viennent de la référence : les vérifier, et mettre `"Creator": "Claude"`.
9. **Rien de valable en ligne** (aucune map, toutes en dérive, ou réseau indisponible) → plan sans référence : `"timing": [{"time": <offset>, "bpm": <bpm>, "meter": 4}]`, `"audio": "audio.mp3"`, `"audioDir": <dossier>`, sections découpées d'après le tableau d'`audio` (énergie par mesure ; les crashs `X` isolés marquent souvent les débuts de phrase), grilles écrites à la main. Pour un spread, générer d'abord une diff « rythme » dense et une « rythme léger » (plus de sliders et de 1/1) dans le dossier de l'audio, puis les passer en `reference` du spread (par cible : `"reference"`), sinon la Hard hérite de la densité d'une Insane. Dire à l'utilisateur que le timing est détecté (BPM fiable, offset à ±20 ms, temps fort parfois décalé d'un temps) et qu'il faut le vérifier dans l'éditeur.

## Variante A — « inspire-toi de cette map »

L'utilisateur envoie une map (chemin d'un `.osu`, d'un `.osz`, d'un dossier, ou le nom d'une map de ses Songs → `find`). Il veut son *mapping* (manière de placer), pas forcément son son.

**Étape obligatoire : analyser la map toi-même et t'écrire tes propres consignes.** Les mots de l'utilisateur (« jumps », « long jumps », « rapide ») ne suffisent pas : c'est la map envoyée qui dit ce que ces mots veulent dire.
- `jumpstyle -Path <map>` lit la grammaire des sauts, **1/4 compris** (`patterns` ignore les sauts en 1/4 : sur une speed-jump map comme PENGUINS, il répond « aucune forme »). Il donne les formes (aller-retour, zigzag, triangle, étoile, linéaire), les traits parallèles qui glissent (échelles), l'espacement et sa montée dans chaque phrase, la place à l'écran, les NC et les kick sliders, puis des consignes.
- Regarde `preview -Measures 0.5` sur 2 passages de la map envoyée : une demi-mesure montre les traits et les paires lisiblement, alors qu'une mesure entière de 1/4 ressemble toujours à un fouillis.
- Écris dans le brief une section « Ce que fait cette map » (3–6 consignes concrètes, par ex. « sauts 1/4 par paires, va-et-vient parallèles qui glissent, NC à chaque paire, espacement qui monte de 230 à 330 px dans la phrase ») et « Ce que je garde / ce que j'innove ». Innover = réutiliser ces formes ailleurs ou dans une autre orientation (miroir), avec la même régularité, jamais casser une forme.
- Contrôle final : `jumpstyle` sur ta map doit retrouver à peu près les mêmes proportions de formes et autant d'échelles parallèles que la map envoyée. Si les échelles ou les aller-retours s'effondrent, la map est devenue illisible : corrige avant de livrer.
- **Si la map envoyée tombe sur le même son ou la même structure** (même musique, même mashup, même découpage) : `align` dessus, et `remap` avec `"mode": "uniform"`. Ce mode garde exactement les lignes du mappeur : il agrandit ou réduit toute la map autour du centre, et le miroir `"mirror": "x" | "y" | "xy"` permet de varier les diffs. Le mode par combos (par défaut) retourne chaque combo séparément : il casse les lignes des maps à combos courts (2 notes), donc pas sur une jump map. Ne pas forcer des sauts longs entre combos (`comboJump`) sur une map à combos courts : ça casse les paires et les parallèles.

1. `profile -Path ... -Name "<nom court>"` → lis le résumé (jumps, angles, streams, sliders, rythme) et montre-le en 3–4 lignes à l'utilisateur : c'est ce que tu vas imiter.
2. Si la map envoyée est sur un autre son, c'est son **style** qu'on transfère : plan normal sur le nouveau son (étapes 2–7), avec `"style": "<profil json>"`. Le style règle espacements, formes, sliders, NC ; le rythme vient toujours de la référence du nouveau son.
3. Pour aller plus loin que les chiffres, `inspect` sur la map envoyée et regarde ses grilles : ses cellules favorites (`x.s-`, `s-s-`, triples…) se réutilisent quand tu écris des grilles.
4. Si l'utilisateur veut « la même chose en plus dur/facile », garde le style et joue sur `spacingScale` ou un spread.

## Variante B — style d'un mappeur connu

« Fais-la à la Sotarks », « style Lasse » (« Las » en dictée = Lasse) : lis `references/mappeurs.md`, prends `references/profils/<Nom> (4+).json` (ou `<Nom>.json` pour une diff basse) comme `"style"`. Mappeur absent : `mappers` pour trouver son nom exact, puis `mapper -Name`. N'attribue à un mappeur que ce que ses chiffres montrent. Dis aussi honnêtement que c'est une imitation statistique (distances, angles, sliders, rythme), pas sa manière de lire la musique.

## Variante C — plusieurs difficultés / étoiles précises

« Fais-moi un set de 2 à 10 étoiles », « une Hard, une Insane et une Extra » : écris un spread (format dans `references/format-plan.md`), avec comme `reference` la diff la plus dense du son, `sections` couvrant toute la chanson (souvent une seule section `"rhythm": "reference", "kiai": "reference"`), et `range`/`count` ou `targets`. Lance `spread`, puis :
- donne **une référence adaptée à chaque cible** (`"targets": [{"stars": 3.5, "reference": "<diff Hard d'un mappeur>"}, …]`, `"autoReference": false` si les références viennent de dossiers différents) et des sections en `startMs`/`endMs` quand les références n'ont pas le même point rouge (sinon les numéros de mesure ne correspondent pas) ;
- lis le log : étoiles obtenues, plancher/plafond. Au-delà du plafond, ne pas écarter les sauts jusqu'à 400 px (au-dessus de ~300 px ils touchent les bords et les étoiles **baissent**) : génère une référence « rythme dense » — `inspect` sur la référence, `densify -Ranges` sur les drops/refrains, plan avec ces grilles sur les kiai et `"reference"` ailleurs (cassures, triolets, sections en noires) — puis donne-la en `reference` aux cibles hautes. Si même ainsi c'est inatteignable (ex. 10★ sur un son à 185 BPM), dis-le ;
- `preview` sur la diff la plus basse et la plus haute ;
- explique que les étoiles sont **estimées** (calibrées sur la bibliothèque de référence, ~26 000 maps : erreur typique ±0.1★ vers 2★, ±0.2★ vers 5★, ±0.4★ vers 9★) ; osu! affichera la valeur exacte après import.
Règle des Ranking Criteria à rappeler si pertinent : la diff la plus facile d'un set ne doit pas dépasser Normal si la chanson dure moins de 2:30.

### Un set = de vraies différences artistiques (retour utilisateur)
Deux défauts à éviter. Le premier : des diffs qui se ressemblent toutes, par exemple la même map d'inspiration agrandie ou réduite. Le second : des diffs qui partent « dans tous les sens ».
- **Une voix par diff.** Quand le même son a plusieurs diffs existantes (Songs ou en ligne, calées avec `align`), mesure-les avec `jumpstyle`. Donne à chaque diff de ton set une base de mappeur différente : échelles (quantumvortex), aller-retours fixes (CursorDance, 1-2 Squares), linéaires et courbes (None1637, LazerDynamiX), étoiles et triangles (pedri, Future), flow (Extreme). Choisis la base dont les étoiles sont **proches de la cible**, pour ne pas devoir la réduire beaucoup : une base réduite sous ×0,7 devient tassée. Mets `starOffset` par cible (étoiles osu! en ligne − estimation de `stars`).
- **Plus une création à toi.** Avec `remap` et `"sections"`, recompose 1 ou 2 sections par diff dans le style demandé :
  - `"pattern": "lines"` : traits linéaires, NC par trait. `link` vaut `snake` (serpentin), `return` (machine à écrire : traits rapides + long saut de retour), `alternate` ou `cross`. Réglages : `turn`/`turnMax` (éventail qui va et vient), `slide`, `rowStep`.
  - `"pattern": "cross"` : traits le long du bord + traversée de l'écran, l'axe tourne de `rotate`°, comme Carbone. `ring` règle la taille des traversées, donc les étoiles.
  - La section doit être faite de **cercles en 1/4**. Les sections pleines de kick sliders longs se recomposent mal (traits trop longs) : garde-y la base.
- **Parties communes greffées.** `"splice": [{"from": "<diff calée>", "startMs", "endMs"}]` met dans chaque diff la même partie d'une autre map, par exemple les passages calmes de la map d'inspiration. Le SV est converti automatiquement.
- **Contrôles obligatoires.**
  - 0 hors écran.
  - Chevauchements proches de ceux de la base.
  - **Aucune paire de notes visibles en même temps** (fenêtre AR, par ex. 450 ms à AR10) à moins de 0,9 diamètre dans les sections recomposées. L'aperçu d'une demi-mesure montre aussi des notes qui ne sont jamais à l'écran ensemble.
  - `jumpstyle` de chaque diff : les proportions de formes doivent **différer d'une diff à l'autre** et garder des formes régulières (échelles, aller-retours, linéaires), pas de « autre » en hausse.
- Exemple réalisé : `examples\remap-nail-gun-crazy-banger.json` (dans le dossier du skill).

## Exemple de plan (jump map agressive, niveau Extra)

```json
{
  "reference": "<Songs>\\2045169 Aiobahn feat KOTOKO - INTERNET YAMERO [no video]\\Aiobahn feat. KOTOKO - INTERNET YAMERO (NeonMarijuana) [INTERNET ANGEL].osu",
  "output": "<dossier de travail>\\osu-maps-generees\\Aiobahn feat. KOTOKO - INTERNET YAMERO (Claude) [Angel Jumps].osu",
  "osz": true, "seed": 3,
  "metadata": { "Creator": "Claude", "Version": "Angel Jumps" },
  "difficulty": { "HP": 5, "CS": 4, "OD": 9, "AR": 9.6, "SM": 2.0 },
  "defaults": { "nc": "half", "accent": 1.25, "sliderShape": "mixed", "streamSpacing": 55, "burstSpacing": 45 },
  "sections": [
    { "name": "intro", "measure": 0, "measures": 2, "rhythm": "reference", "jumpShape": "wide", "jumpSpacing": 160 },
    { "name": "drop stream", "measure": 10, "measures": 8, "rhythm": "reference", "kiai": true, "streamShape": "curved", "streamSpacing": 58, "jumpSpacing": 200 },
    { "name": "couplet", "measure": 25, "measures": 30, "rhythm": "reference", "refSliders": "short-to-circles", "jumpShape": "backforth,triangle", "jumpSpacing": 210, "jumpSpacingEnd": 250 },
    { "name": "refrain", "measure": 86, "measures": 14, "rhythm": "reference", "kiai": true, "jumpShape": "sharp,triangle,square", "shapeEvery": 6, "jumpSpacing": 260, "sv": 1.2 }
  ]
}
```

## Pièges connus
- Les mesures `mXXX` d'`inspect` sont l'index global attendu par `"measure"` ; en cas de changements de BPM, préfère `startMs`.
- Une référence peut commencer tard (intro non mappée) : `find` affiche l'heure du premier objet de chaque diff. Pour la partie manquante, écris la grille à la main d'après une autre diff du même son (`inspect` sur celle-ci) — on ne peut pas fusionner deux références dans un plan.
- Les buzz sliders collés (`z`) de la référence peuvent donner des paquets illisibles : remplace-les par des reverse sliders (`r---`) dans une grille écrite.
- Un rythme écrit à la main se **répète** jusqu'à la fin de la section : donne autant de mesures que nécessaire ou découpe en sections.
- Si le contrôle signale des sliders hors terrain, baisse `sliderBend`/`sv` ou change le seed ; si les jumps sont trop serrés au bord, réduis un peu `jumpSpacing` (le générateur réoriente les sauts pour rester dans l'écran mais ne peut pas faire 350 px dans un coin).
- Les noms de fichiers osu contiennent des crochets (`[Hard]`) : en PowerShell, utilise `-LiteralPath` (`Get-Content -LiteralPath`, `Test-Path -LiteralPath`) ou `[IO.File]`, sinon les crochets sont lus comme des jokers.
- `jumpSpacing` est en pixels osu! pour un écart 1/2 ; si le CS change, raisonne en rayons (`r = 54.4 − 4.48 × CS`).
