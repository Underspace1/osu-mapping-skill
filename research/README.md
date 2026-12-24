# Atlas de recherche et protocole

Source des tables, [lekdan/osu sur Hugging Face](https://huggingface.co/datasets/lekdan/osu/tree/d737175d4ac4b48d4c5a03d74695dd3fabc2faa7), licence MIT déclarée. Les fichiers beatmaps.parquet, timing_points.parquet et hit_objects.parquet sont les seuls nécessaires. Pour reproduire, les placer dans un dossier de calcul vide et lancer depuis celui-ci `python /chemin/vers/research/build.py` avec numpy, pandas et duckdb. Conserver la sortie depuis le titre Markdown comme rapport.md. Ne jamais mélanger des partitions temporaires de deux jeux de données. Le ZIP embarque les agrégats, sans audio commercial ni suite de coordonnées des maps étudiées.

## Échantillon et mesures

Au départ, 139 957 fichiers de mode 0 dans 36 563 dossiers. On exige un ID public positif unique dans la sélection, au moins 100 cercles et têtes de sliders cumulés, un beat de 180 à 1 200 ms et une variation de moins de 0,1 ms entre points rouges. Les maps anciennes sans ID, les timings variables et les formats courts sont donc sous-représentés. Le statut ranked, l'auteur individuel d'une guest diff et l'identité audio ne sont pas vérifiés. Un dossier peut inclure plusieurs diffs. Les noms creator sont des champs des fichiers, sans résolution de comptes.

- hits inclut cercles et têtes de sliders. Un reverse ou tick ne compte pas comme un nouvel appui. Les spinners interrompent la chaîne. Les positions sont celles du fichier, sans stacking, mods ou replay.
- q et h comptent les intervalles entre cercles adjacents à 0,25 ± 0,025 et 0,50 ± 0,035 beat respectivement, bornes exclues. peak compte les cercles de la plus longue chaîne 1/4, minimum 1 par convention. Un slider interrompt la suite. Un double BPM modifie la classification.
- gap4 et gap2 sont les distances moyennes en unités osu! sur ces deux classes, y compris les stacks. turn est le changement de direction moyen sur les triples consécutifs à 1/4, hors segments ≤5 unités. 0° prolonge la ligne, 180° revient sur soi. Cette convention est complémentaire à l'angle intérieur souvent employé en mapping. Les moyennes par fenêtre sont arrondies avant pondération.
- Une fenêtre dure huit beats depuis le premier point rouge, avec tolérance de 3 ms au bord. Ces fenêtres ne supposent aucune métrique. Les intervalles sont attribués à la fenêtre d'arrivée. Une chaîne peut avoir commencé plus tôt. active est le nombre moyen d'appuis par fenêtre contenant des objets, même partielle. busiest donne le maximum. example est le premier objet de la fenêtre privilégiant la chaîne la plus longue puis la densité. Reculer la lecture pour saisir l'entrée.
- Pour chaque diff ayant au moins douze fenêtres de deux appuis ou plus et quatre appuis d'écart interquartile, prendre les fenêtres au plus au premier quartile et au moins au troisième. Comparer les moyennes des proportions de sliders par fenêtre, puis agréger par diff. Le dénominateur dépend du nombre d'appuis et un slider occupe du temps. L'association est en partie mécanique.
- Pour les paires, même dossier, nom audio, premier point rouge et durée de beat minimale identiques. Prendre le minimum et le maximum d'appuis globaux, avec plus de 25 % d'écart. On retient les fenêtres communes avec au moins 8 appuis en dense et 1 en légère. Les silences complets d'une diff sont donc exclus. Une longue chanson pèse davantage. Les termes dense et légère sont globaux. Le ratio local peut dépasser 100 %. Pas d'inférence causale, de note de qualité ni d'estimation de difficulté par AR.
- contrastes.csv.gz garde une fenêtre par paire en priorisant le nombre d'intervalles rapides puis l'écart de densité. Ce choix volontairement extrême sert à trouver des cas à examiner. lo et hi sont les ID, ms le début de fenêtre, light et dense les appuis, ls et ds les nombres de sliders. Le rapport exploite toutes les fenêtres admissibles.

## Utilisation par le skill

Depuis la racine du skill, lancer par exemple

```sh
python scripts/chercher.py --bpm 180 --ar 9.5 --run 17 --min-intervalles 60 --gap4 45 --turn 25 --comparer -n 4
python scripts/chercher.py --bpm 160 --part .65 --active 9 --gap2 130 -n 3
python scripts/chercher.py --texte Camellia --run 9 --comparer -n 4
```

La recherche est hors ligne. ID, texte, minimum d'intervalles et run sont des filtres. Les autres paramètres sont des cibles souples. Le moteur additionne les écarts absolus divisés respectivement par 10 BPM, 0,5 AR ou CS, 12 unités à 1/4, 40 à 1/2, 15 degrés, 10 points de pourcentage de sliders ou 3 appuis actifs. Un seul résultat par dossier, départage par ID. Ce score transparent ne mesure aucune ressemblance sonore. Vérifier les valeurs retournées. Une recherche textuelle seule suit l'ordre d'ID. Les données manquantes excluent le candidat sur un axe demandé.

Au moment de proposer une map, prendre trois voisins contrastés. Un voisin de rythme, un voisin de mouvement, un contre-exemple plus léger. Nommer la dimension retenue. Ne pas attribuer une moyenne de map au timestamp cité. Si la comparaison existe, ouvrir https://osu.ppy.sh/beatmaps/ID pour chaque diff et vérifier la fenêtre avant d'en décrire la forme. Ne jamais déduire une intention, un instrument ou un jugement de confort à partir d'une statistique.

## Sources de vocabulaire et de contrôle

- [Flow](https://osu.ppy.sh/wiki/en/Beatmapping/Mapping_techniques/Flow) et [antiflow](https://osu.ppy.sh/wiki/en/Beatmapping/Mapping_techniques/Antiflow). Distinguer continuité du geste, répétition et repères visuels. Une rupture peut être volontaire.
- [Time-distance equality](https://osu.ppy.sh/wiki/en/Beatmapping/Mapping_techniques/Time-distance_equality) et [overlap](https://osu.ppy.sh/wiki/en/Beatmapping/Mapping_techniques/Overlap). Comparer la distance au temps disponible puis vérifier les recouvrements à l'écran.
- [Critères osu!standard](https://osu.ppy.sh/wiki/en/Ranking_criteria/osu!) à relire par tier. Distinguer règles et recommandations. Par exemple en Hard, surveiller les recouvrements complets à 1/2 beat ou moins et les exceptions sur les queues de sliders. La page historique [Rhythm](https://osu.ppy.sh/wiki/en/Beatmapping/Mapping_techniques/Rhythm) porte un avertissement d'obsolescence.
- [Format .osu](https://osu.ppy.sh/wiki/en/Client/File_formats/osu_(file_format)). Pour un span, durée en ms = longueur × durée du beat / (SM × 100 × SV). Un repeat ajoute un span. Vérifier le point vert actif et la parité avant de juger la sortie.
