# osu-mapping V6 · Du ressenti au geste

[Guide du dialogue et commandes](references/dialogue-v6.md) · [Fiche audio de démonstration](examples/Retour.html) · [Comparer trois difficultés](examples/Retouches-A-B.osz) · [Galerie locale](examples/fonds/index.html) · [Toutes les nouveautés](CHANGELOG.md)

Décompresser le dossier complet et charger SKILL.md dans un agent compatible. Les utilitaires V6 utilisent Python 3.10+ et Pillow pour les fonds. Pour démarrer sans installation, ouvrir la fiche HTML dans un navigateur. Les anciennes commandes restent disponibles.

# osu-mapping V5 · Composer et vérifier

[Guide de relecture](references/relecture-v5.md) · [Étude des maps](research/rapport-v5.md) · [Démo à quatre difficultés](examples/Quatre-lectures.osz) · [Brief de démonstration](examples/voix-v5.json)

Extraire le dossier entier, y compris les index. Relancer PowerShell dans une session neuve après remplacement des sources C#. Les modes se sélectionnent par styles.py. Le contrôle géométrique fonctionne directement dans le moteur. Le contrôle musical séparé utilise FFmpeg, NumPy et SciPy. Pour reproduire la démo, créer le plan avec medley.py à partir de examples/medley/mix.json, puis utiliser styles.py spread sur ce plan et examples/voix-v5.json. Générer avec osu.ps1 spread et ajouter les deux ressources du storyboard comme dans le guide V4.

# osu-mapping V4 · Jeu et compilations

[Mesures](research/rapport-v4.md) · [Guide de jeu](references/jeu-v4.md) · [Montage et storyboards](references/compilations.md) · [Démo originale](examples/Lignes-de-nuit.osz)

Extraire le dossier entier. Les index V3 et V4 se complètent. La démo contient trois extraits synthétiques, une difficulté, un storyboard et son audio. Le guide de montage comprend les dépendances, les commandes et les limites. Les chapitres suivants conservent l'historique du projet.

# osu-mapping V3 • Styles

[Guide du skill](references/styles-v3.md) · [Méthode](research/styles.md) · [Index des mappers](research/mappers.csv) · [Démo à quatre difficultés](examples/Atelier-styles.osz)

Version expérimentale. Utiliser le dossier entier, y compris les deux nouveaux scripts C# modifiés, les index compressés et scripts/styles.py. Le brief examples/voix.json et les mesures examples/sources.json accompagnent la démo. Les sections suivantes décrivent les versions précédentes.

# Édition expérimentale Atelier


**Atlas de patterns** · [Résultats](research/rapport.md) · [Études de cas](research/cas.md) · [Sources et moteur de recherche](research/README.md)
Adaptation du commit 8242f7d de [Underspace1](https://github.com/Underspace1/osu-mapping-skill). Licence MIT conservée. Le moteur PowerShell/C# d'origine est inchangé.

- Pour utiliser le skill, extraire le dossier osu-mapping dans le répertoire de skills de l'assistant, en conservant SKILL.md à sa racine. Garder une copie de toute installation précédente.
- Pour discuter d'une phrase, consulter [le guide Atelier](references/atelier.md). Il contient aussi les commandes Python et les limites de l'analyse.
- Pour jouer la comparaison, importer [Atelier.osz](examples/Atelier.osz) dans osu! et comparer Flow et Alt dès 5 secondes. Le signal est synthétique, commencer à volume modéré.
- Pour refaire le test, voir scripts/test_atelier.py, examples/choix.json et examples/lecture.json.

La suite est le README du projet d'origine.

# osu-mapping — un skill Claude Code qui mappe pour osu!

Un **skill pour [Claude Code](https://claude.com/claude-code)** qui crée des beatmaps **osu!standard** jouables (`.osu` / `.osz`) à partir d'une simple demande :

> « Fais-moi un set de 5 diffs de 8 à 10★ sur ce mp3, en linéaires cross-screen, inspiré de cette map. »

Claude pose d'abord les questions qui manquent (style de jumps, ressemblance, voix de mappeur par diff…). Il récupère ensuite un timing fiable, analyse les maps de référence et construit les diffs. Il contrôle le résultat (étoiles, notes hors écran, chevauchements, lisibilité) puis te donne un `.osz` à double-cliquer.

*English summary at the bottom.*

| Traits linéaires en éventail | « Machine à écrire » : traits rapides + long saut de retour | Cross-screen rotatif façon Carbone |
|---|---|---|
| ![](docs/rivets-lignes-eventail.png) | ![](docs/nailgun-machine-a-ecrire.png) | ![](docs/absolute-cross-rotatif.png) |

---

## Ce que ça fait

- **Maps sur tes sons**, qu'ils soient dans ton dossier `Songs` ou en mp3 quelconque. Le timing vient de maps publiées du même son, trouvées en ligne et **calées sur ton fichier** (BPM, offset, temps forts, dérive). Il peut aussi être détecté dans l'audio en dernier recours.
- **Une diff ou un set complet** qui vise des étoiles précises (« de 2 à 10★ »). Le calcul d'étoiles est calibré sur `osu!.db`.
- **S'inspirer d'une map** :
  - Claude analyse sa « grammaire » de sauts (`jumpstyle`) : aller-retours, échelles de traits parallèles, linéaires, étoiles, cross-screen, NC, espacement par phrase ;
  - il s'écrit ses propres consignes avant de mapper ;
  - si la map existe déjà sur le même son, il **la modifie** (`remap`) au lieu de tout refaire, ce qui garde exactement les lignes du mappeur.
- **Une vraie identité par diff** : chaque diff part de la voix d'un mappeur différent (quantumvortex, CursorDance, None1637…), plus des sections recomposées de façon lisible (`lines`, `cross`), plus des parties communes greffées.
- **Le style d'un mappeur connu** : 30 profils fournis (Sotarks, Lasse, Monstrata, browiec, quantumvortex, Carbone…).
- **Un vocabulaire de mapping mesuré**, dans [`references/vocabulaire-patterns.md`](references/vocabulaire-patterns.md) :
  - jumps : aller-retour, zigzag, linéaire, triangle, carré, étoile, échelle, cross-screen, speed jumps ;
  - streams : triples, bursts, deathstreams, streams espacés, empilés, coupés ;
  - sliders : kick, buzz, SV.
  
  Chaque terme a des chiffres par niveau et par mappeur.
- **Un profil du joueur** avec la commande `joueur` :
  - Claude lit toute ta bibliothèque en lecture seule : maps jouées et récentes, notes obtenues, collections perso, tes propres maps si tu mappes ;
  - il en déduit ton niveau réel, tes réglages, les patterns que tu recherches et tes mappeurs préférés ;
  - il s'en sert ensuite pour mapper **pour toi** et pour mettre en premier, dans ses questions, les options qui te ressemblent.
- **Fonds d'écran** cherchés sur wallhaven.cc (tout public), redimensionnés aux normes osu!.
- **Aperçus PNG** des patterns, pour vérifier visuellement.

## Prérequis

- **Windows** avec **Windows PowerShell 5.1**, déjà installé. Le C# est compilé à la volée : les commandes `osu.ps1` ne demandent rien à installer.
- **Python 3.10+** pour les outils ajoutés depuis l'édition Atelier (`scripts/*.py`). `styles.py`, `chercher.py`, `brief.py`, `charge.py` et `tournoi.py` n'ont besoin de rien d'autre. Les outils audio et les compilations demandent aussi FFmpeg, NumPy et SciPy, les fonds et les storyboards Pillow.
- **osu! (stable)** installé, avec son dossier `Songs` et `osu!.db` (par défaut `%LOCALAPPDATA%\osu!`).
- **Claude Code**, en ligne de commande, dans l'application de bureau ou dans un IDE.

## Installation

Avec git :

```powershell
git clone https://github.com/Underspace1/osu-mapping-skill "$env:USERPROFILE\.claude\skills\osu-mapping"
```

Sans git : sur https://github.com/Underspace1/osu-mapping-skill, **Code → Download ZIP**, puis décompresse le contenu dans `%USERPROFILE%\.claude\skills\osu-mapping\`. Le fichier `SKILL.md` doit être directement dans ce dossier.

Redémarre Claude Code : le skill `osu-mapping` apparaît dans la liste des skills.

### Dossier de travail

Tout ce que le skill crée va dans **`Documents\osu-mapping`** :
- `osu-maps-generees\` reçoit les maps et les `.osz` ;
- `osu-mapping-workspace\` reçoit les plans, les analyses et les références téléchargées.

Pour un autre emplacement :

```powershell
[Environment]::SetEnvironmentVariable('OSU_MAPPING_HOME', 'D:\osu-mapping', 'User')
```

Le dossier `Songs` d'osu! est **lu, jamais modifié**.

### Premier lancement (une fois)

Le générateur apprend le placement sur **ta** bibliothèque. Indexe-la une fois, ce qui prend environ 30 s pour 25 000 diffs :

```powershell
& "$env:USERPROFILE\.claude\skills\osu-mapping\scripts\osu.ps1" libindex
```

Puis, pour que Claude mappe **pour toi**, dis-lui « analyse toutes mes maps ». Il lance alors la commande suivante, qui prend 1 à 3 minutes :

```powershell
& "$env:USERPROFILE\.claude\skills\osu-mapping\scripts\osu.ps1" joueur
```

Il écrit `profil-joueur.md`, que Claude relit avant chaque map.

Optionnel, après avoir ajouté beaucoup de maps : `calibrate` (recalibre les étoiles) et `jumpstyle` sans argument (remesure le vocabulaire sur ta bibliothèque).

## Utilisation

Parle simplement à Claude, en français ou en anglais :

- « Fais-moi une jump map agressive sur INTERNET YAMERO, niveau Extra. »
- « Mappe ce mp3 : `C:\...\son.mp3`, 5 diffs de 8 à 10★, inspiré de https://osu.ppy.sh/beatmapsets/1232750#osu/2562794. »
- « Analyse les jumps de cette map et dis-moi ce qui la rend lisible. »
- « Refais Blue Zenith à la Sotarks, de 3 à 9★. »
- « Analyse toutes mes maps et dis-moi quel type de joueur je suis. »
- « Mappe-moi une diff faite pour moi sur ce son. »
- « Quelle est la différence entre un stream espacé et un cut stream ? »

Claude pose ses questions, annonce son plan, mappe, contrôle, puis te donne le chemin du `.osz`. **Double-clique** sur le `.osz` : osu! l'importe, et les diffs apparaissent avec « Claude » comme créateur.

## Les commandes (pour les curieux)

Toutes les commandes passent par `scripts\osu.ps1 <commande>`. Claude les lance pour toi.

| commande | rôle |
|---|---|
| `find -Query "…"` / `list` / `inspect` | trouver un son dans Songs, lire ses diffs, voir la grille rythmique mesure par mesure |
| `analyze` / `stars` | résumé des patterns, étoiles estimées |
| `joueur` | **ton profil de joueur** (niveau, réglages, patterns préférés, mappeurs, tes propres maps) → `profil-joueur.md` |
| `jumpstyle -Path map.osu` | grammaire des sauts d'une map (1/4 compris) + consignes pour s'en inspirer |
| `jumpstyle` (sans `-Path`) | vocabulaire mesuré sur toute la bibliothèque → `vocabulaire-report.md` |
| `online` / `fetch` / `align` | trouver des maps du son en ligne, télécharger les `.osu`, les caler sur ton mp3 |
| `audio` | BPM, offset et structure détectés dans l'audio |
| `remap -Path spec.json` | **modifier des diffs existantes** : échelle uniforme, miroir, CS/AR/OD, étoiles visées, `splice` (greffe) et `sections` (recomposition `lines` / `cross`) |
| `generate` / `spread` | générer une diff ou un set à partir d'un plan JSON |
| `profile` / `mapper` / `mappers` | style d'une map ou d'un mappeur |
| `preview -Path … -From ms -Measures 0.5` | image PNG des patterns |
| `bg -Query` / `bg -Id` | fond d'écran depuis wallhaven.cc |
| `libindex` / `library` / `calibrate` / `patterns` / `bursts` | études de la bibliothèque |

Un exemple complet de spec `remap` (le set ci-dessus) est dans [`examples/`](examples/).

## Comment ça marche (les principes)

1. **Claude n'entend pas la musique.** Le rythme vient donc toujours d'une vraie map du même son, au timing vérifié par des humains, calée sur ton fichier. Il ne vient jamais de grilles inventées.
2. **Modifier plutôt que régénérer.** Quand une map existe, on part de son placement et on le transforme par blocs entiers (échelle, miroir). Les lignes et les formes du mappeur restent intactes.
3. **Analyser avant d'imiter.** `jumpstyle` décrit ce que fait une map, puis Claude écrit le brief (« ce que je garde / ce que j'innove ») avant de mapper.
4. **Une diff = une voix.** Dans un set, chaque diff part d'un mappeur différent et reçoit une ou deux sections recomposées. On mesure ensuite que les diffs ne se ressemblent pas.
5. **Contrôler avant de livrer** :
   - étoiles ;
   - 0 note hors écran ;
   - aucune paire de notes visibles en même temps qui se chevauchent ;
   - aperçus regardés.

## Limites

- **Windows uniquement**, et **osu! stable** : le skill lit `osu!.db` et le dossier `Songs`.
- Les **étoiles sont estimées** : environ ±0.1★ vers 2★, ±0.2★ vers 5★, ±0.4★ vers 9★. osu! affiche la vraie valeur après l'import.
- Le timing calé est précis à environ ±20 ms : vérifie l'offset dans l'éditeur si besoin.
- La recomposition (`lines`, `cross`) marche bien sur des sections de cercles en 1/4. Sur des sections pleines de longs kick sliders, on garde le mapping de base.
- C'est un **très bon premier jet**. Un mappeur retouche toujours quelques placements et hitsounds dans l'éditeur.

## Respect des mappeurs

Le skill s'appuie sur des maps publiées : tes propres Songs, ou des `.osu` téléchargés depuis `osu.ppy.sh/osu/<id>`. Quand une diff est dérivée de la map de quelqu'un, la source est écrite dans les tags (`source:<diff>`).

Si tu publies une map faite avec ce skill :
- **crédite les mappeurs d'origine** ;
- respecte les [Ranking Criteria](https://osu.ppy.sh/wiki/en/Ranking_criteria) et les règles de la communauté sur les maps dérivées ou générées.

## Crédits

- Données de référence : les maps publiées sur [osu!](https://osu.ppy.sh) et leurs mappeurs.
- Recherche de maps en ligne : API publique de [catboy.best](https://catboy.best). Fichiers `.osu` : `osu.ppy.sh/osu/<id>`.
- Fonds d'écran : [wallhaven.cc](https://wallhaven.cc), contenus tout public uniquement.

## Licence

[MIT](LICENSE).

---

## English summary

**osu-mapping** is a [Claude Code](https://claude.com/claude-code) skill that makes playable **osu!standard** beatmaps (`.osu` / `.osz`) from a plain-language request.

What it does:
- It asks clarifying questions using osu! mapping vocabulary.
- It takes the timing from published maps of the same song, aligned to your audio file.
- It analyses a reference map's jump grammar: back-and-forths, parallel ladders, linear jumps, stars, cross-screen.
- It builds each difficulty in a distinct mapper "voice". It modifies existing maps rather than regenerating them, and recomposes a few sections into readable linear or rotating cross-screen patterns.
- It checks the result (stars, off-screen notes, overlaps, previews), then hands you an `.osz` to double-click.

Requirements: Windows with PowerShell 5.1, osu! stable, and Claude Code. The Python tools in `scripts/` need Python 3.10+; the audio and image ones also need FFmpeg, NumPy, SciPy or Pillow.

Install:
1. Clone the repo into `%USERPROFILE%\.claude\skills\osu-mapping`.
2. Run `scripts\osu.ps1 libindex` once.
3. Ask Claude for a map.

The skill's instructions and references are written in French, but you can talk to Claude in any language.
