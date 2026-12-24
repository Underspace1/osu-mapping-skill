# Nouveautés

## V6 · Dialogue et retouches

- Une phrase simple suffit : `scripts/brief.py` traduit une sensation (« fluide », « sans me tuer les doigts ») en pistes de mapping. Le skill ne pose une question que si la réponse change vraiment la map.
- Retouche d'un seul passage : `scripts/retouche.py` resserre, ouvre ou lisse les streams ou les jumps entre deux minutages, avec une version A et une version B plus douce.
- Fiche de retour HTML (`scripts/fiche.py`) : écouter un passage en boucle, choisir son ressenti, puis coller la phrase dans le chat.
- Fonds d'écran (`scripts/fonds.py`) : Wikimedia Commons, Cleveland Museum of Art, NASA, wallhaven ou images locales, avec le crédit conservé.

## V5 · Relecture automatique

- Nouvelle commande `osu.ps1 review` et diagnostic après `generate`, `spread` et `remap` : CORRIGER, À REVOIR ou À TESTER, avec les minutages.
- `qualityTrials` essaie plusieurs placements et garde le meilleur sans changer le rythme. `strictReview` bloque une diff qui contient une erreur de structure.
- 12 modes de jeu de plus : precision, low-ar, hidden-reading, snap-aim, spaced-stream, burst-control, cut-stream, speed-endurance, slider-flow, anti-flow, rhythm-control, marathon.
- 912 diffs de l'osu! World Cup, de 2019 à 2026, consultables avec `scripts/tournoi.py`.
- `scripts/ecoute.py` compare les notes aux attaques du son.
- Correction : un changement de SV placé 1 ms après un slider ne s'applique plus à ce slider.

## V4 · Jeu et compilations

- `scripts/medley.py` monte plusieurs sons en une compilation, `scripts/storyboard.py` crée un storyboard animé.
- `scripts/charge.py` calcule la vitesse de frappe et la lecture selon le BPM, l'AR, l'OD et le CS. `scripts/lecture.py` relève les bursts, les longues chaînes et les spinners d'une map.

## V3 · Styles

- `scripts/styles.py` cherche une map ou un mapper parmi 140 453 entrées et en tire un profil. Citer plusieurs mappers donne une diff par nom.
- 9 modes tech et endurance : tech, steeltech, slider-tech, aim-tech, flow-tech, speed-tech, finger-control, alt, stamina.
- Dans un spread, chaque diff peut avoir ses propres sections, son placement et son seed. Les streams peuvent continuer d'une section à l'autre.

## Atelier

- `scripts/atelier.py` analyse un son mesure par mesure et propose plusieurs lectures.
- `scripts/chercher.py` trouve de vrais exemples et des contre-exemples dans l'atlas de patterns.

## Correctif de publication

- Ajout du dossier `research/`, des démos de `examples/` et de `tests/`, absents du premier envoi de la V6. Sans eux, `styles.py`, `chercher.py`, `brief.py` et `tournoi.py` ne fonctionnaient pas.
- README et SKILL : Python 3.10+ est maintenant indiqué comme nécessaire pour les outils ajoutés depuis l'édition Atelier.
