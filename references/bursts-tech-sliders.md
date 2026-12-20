# Bursts, style tech, sliders et continuité

Mesures faites sur la bibliothèque de l'utilisateur (`osu.ps1 bursts`, index de 2,9 millions de mesures, déc. 2026 ; rapport dans `osu-mapping-workspace\bursts-report.txt`) + guides de la communauté (wiki osu! Rhythm / Stream / Sliders / Flow / Technical maps, Ranking Criteria, « Technical Mapping », « Pattern Guide », fils sur les triples et les sliders propres, gist d'Okorin).

## 1. Bursts (3 à 8 notes à 1/4)

**Quand** : seulement sur une vraie suite rapide de sons — fill de batterie, double grosse caisse, syllabes rapides, run de guitare/piano. Pas de burst là où la musique n'a pas ces sons (overmapping). Un même son se mappe toujours de la même façon (triple pour ce fill-là, kick slider pour ce roulement-là). Sur un son tenu/roulé, ou pour moins de clics : kick slider ou slider à retour (en Hard, pas de stream de plus de 5 notes).

**Mesuré dans la bibliothèque** (stable de 3 à 8★) :

| | valeur |
|---|---|
| longueur | surtout 3 et 4 notes, puis 5 ; les « 8 » sont des streams qui remplissent la mesure |
| départ | sur le temps (30 % en Hard → 56 % en Extreme) ou au contretemps (55 % → 35 %) ; presque jamais au 1/4 (3–4 %) |
| espacement interne | **≈ ¼ du saut qui y mène** (médiane 0,24–0,26 ; p25 0,16, p75 0,40–0,49) |
| entrée | la 2ᵉ note tourne de **57–83°** par rapport au saut d'entrée (ni tout droit, ni demi-tour) |
| forme | droit en Hard (0°), légère courbe au-dessus (14–21° par note, p75 ~40°) |
| sortie | le saut qui suit repart à **~100°** (p25 ~50°, p75 ~140°) |

Règles de guide : espacement constant à l'intérieur du burst ; un triple « presque empilé » se lit mal — soit franchement espacé, soit franchement empilé (empilements réguliers, même décalage) ; ne pas donner au burst un espacement qui ressemble à du 1/2 ; le burst garde l'élan de la section (même sens de rotation), la dernière note tombe sur le temps fort ou juste avant un saut ; anti-jump = stream à la moitié de l'espacement des sauts qui précèdent.

Avec le placement par l'exemple, les bursts viennent de vraies mesures de même rythme : ces règles sont respectées d'office. La remise au niveau de la section (§4) ne touche que les sauts, jamais l'intérieur d'un burst.

## 2. Style tech

Pas de définition unique (wiki « Technical maps ») ; au sens large, une ou deux de ces marques : patterns peu génériques / lecture difficile, sliders à **vitesse variable (SV)**, sliders de formes irrégulières (ancres rouges, angles), changements de vitesse brusques, densité hors streams. Rythmes 1/3, 1/6, 1/8 (ticks de slider à 1 quand une section n'a que du 1/3), buzz sliders 1/8+ suivis d'un trou de 1/4. Mappeurs cités : Nhelv, Net0, ProfessionalBox, Yugu, Kroytz (« full tech »). Principe du guide « Technical Mapping » : chaque placement est justifié par une règle qu'on s'est fixée et qu'on ne contredit jamais (même son = même courbure de slider, même espacement) ; SV justifié par la tension ou un effet musical ; anti-flow (demi-tours, angles aigus) comme emphase sur les sons forts ; lisibilité obligatoire (chemin de slider visible, flèches de retour non cachées, rien hors écran).

**Dans le générateur** : `"libPrefer": "tech"` favorise, parmi les vraies mesures de même rythme, celles qui ont des sliders à vitesse propre, à forme complexe (≥ 3 points) ou multi-retours, et des changements de direction brusques ; `"libSv": true` reprend la **vitesse propre de chaque slider** de l'exemple (rapport à la vitesse médiane de sa map, borné 0,5–2) et pose les points verts correspondants (début du slider, retour à la vitesse de la section à la fin). La grille de l'index est au 1/12 de temps : les mesures en 1/3 et 1/6 sont indexées et reprises.

## 3. Sliders bien faits

- Courbes en **arc de cercle parfait** ou Bézier à peu de points (2–4) ; sliders droits légèrement inclinés (~10–15°) sur un axe cohérent ; ancre rouge (angle) seulement là où un son tombe au milieu du slider.
- Un slider = un son **tenu** ; sa longueur suit la durée (la bille est au milieu du chemin au milieu du son) ; même son → même forme et même vitesse.
- La fin du slider ne tombe pas sur la note suivante ; le corps ne passe pas sur d'autres notes ; flèches de retour jamais cachées ; rien hors écran.
- Formes classiques : vague (S), arc (« rainbow »), paires miroir, segments enchaînés, sliders parallèles et « blankets » qui relient les objets.

**Dans le générateur** : les sliders viennent des mesures d'exemple (forme et taille du mappeur, ramenées à notre durée et à notre vitesse), et le choix pénalise tout corps de slider qui passe à moins de 0,9 rayon d'une autre note (de la mesure ou des notes encore visibles), tout chemin hors écran.

## 4. Continuité (pas de sauts qui s'arrêtent puis reprennent)

Un mappeur garde un **niveau d'espacement de base par phrase** (4–8 mesures), module de ±25 % pour les accents, et ne change de niveau qu'aux frontières de section (kiai, drop, cassure). Ne jamais retomber à un espacement de stream au milieu d'une phrase si la musique ne retombe pas ; changer le sens de rotation à intervalles réguliers, aux fins de phrase.

**Dans le générateur** : chaque section garde un niveau courant (moyenne glissante des sauts placés) ; la mesure d'exemple choisie garde sa forme mais ses **sauts sont remis à l'échelle de ce niveau** (±30 % au plus) ; un écart de niveau est en plus pénalisé dans le choix ; quand la mesure suivante de la même map source a exactement notre rythme, elle passe en premier (phrase réelle enchaînée — rare entre morceaux différents). Contrôle : le saut médian 1/2 par mesure d'un drop doit rester dans une bande de ±25 % (mesuré : 219–348 px sur le drop de test, contre 97–350 avant).
