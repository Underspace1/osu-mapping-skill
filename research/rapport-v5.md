# V5 · Extension de la recherche et contrôle des patterns

## Comptage

L'index de styles.py passe de 132 212 à **140 453 entrées** avec 4 916 graphies de creator. Les 8 241 ajouts se répartissent entre 7 723 difficultés courtes et 518 nouveaux ID de tournoi. Les entrées totalisent 63 611 021 cercles et têtes de sliders. Un nom ne garantit pas l'identité du mapper. Les clés négatives de V3 restent locales. Les doublons d'ID ont été vérifiés. Deux fichiers du même morceau peuvent représenter des variantes proches.

Les difficultés courtes comportent 30 à 99 appuis. Elles proviennent du même corpus [lekdan/osu](https://huggingface.co/datasets/lekdan/osu) que la V3 et étaient auparavant filtrées. Le script courtes.py travaille après endurance_build.py sur les mêmes partitions. Leur AR médian est 3 et seulement 65 ont AR ≥9. Les rechercher par titre ou identifiant pour étudier une lecture accessible. Pour le profil d'un mapper, les fichiers de 100 appuis et plus restent prioritaires dès qu'ils existent.

## Huit éditions de la World Cup

Les pages officielles [2019](https://osu.ppy.sh/wiki/en/Tournaments/OWC/2019), [2020](https://osu.ppy.sh/wiki/en/Tournaments/OWC/2020), [2021](https://osu.ppy.sh/wiki/en/Tournaments/OWC/2021), [2022](https://osu.ppy.sh/wiki/en/Tournaments/OWC/2022), [2023](https://osu.ppy.sh/wiki/en/Tournaments/OWC/2023), [2024](https://osu.ppy.sh/wiki/en/Tournaments/OWC/2024), [2025](https://osu.ppy.sh/wiki/en/Tournaments/OWC/2025) et [2026](https://osu.ppy.sh/wiki/en/Tournaments/OWC/2026) fournissent les références. Sur 972 ID repérés, 934 textes ont été récupérés depuis osu.ppy.sh/osu et 912 ont passé le contrôle d'identifiant. 394 étaient déjà référencés. Les années sont celles des sélections, pas les dates de création. Les données incluses sont des mesures, sans audio commercial.

| Sélection | Diffs | Pic médian sur 10 s | CS médian | AR médian | Bursts encadrés | Chaînes ≥17 |
|---|---:|---:|---:|---:|---:|---:|
| No Mod | 270 | 84 | 4 | 9,6 | 1 730 | 1 085 |
| Hidden | 139 | 81 | 4 | 9,3 | 1 092 | 161 |
| Hard Rock | 137 | 78 | 4,2 | 9,4 | 1 031 | 177 |
| Double Time | 175 | 64 | 4 | 8,7 | 1 409 | 330 |
| Free Mod | 146 | 83,5 | 4 | 9,2 | 1 192 | 375 |
| Tiebreaker | 45 | 95 | 4 | 9,7 | 529 | 134 |

Valeurs du fichier avant mods. Le pic compte les débuts d'objets y compris les spinners. Les deux dernières colonnes sont des totaux. La définition des chaînes et bursts suit le rapport V4. Les catégories sont hétérogènes. Une sélection HD ne désigne pas nécessairement une map low AR.

```sh
python scripts/tournoi.py --mod DoubleTime --year 2026 --bridges 1 -n 3
python scripts/tournoi.py --mod Tiebreaker --run 33 -n 4
python scripts/styles.py profile id:664095
```

La commande tournoi ajuste BPM et préapparition pour DT, AR et CS pour HR. FreeMod ne présume aucun mod. Les fenêtres peak et jumpBurst restent aux timestamps et vitesses du fichier original. Le filtre BPM utilise l'intervalle des tempos déclarés. Vérifier les points rouges atypiques.

- [Industrial Nation](https://osu.ppy.sh/beatmaps/664095), pool DT 2026. À 23 265 ms, cinq cercles en 337 ms entre deux sauts. À 1,5×, le groupe prend environ 225 ms. Le spacing de 21,2 reste identique mais le débit monte à environ 17,8 frappes/s. Commencer par vérifier la parité des doigts et la sortie.
- [Sacred Bones Riot](https://osu.ppy.sh/beatmaps/2248906), tiebreaker 2019. À 294 339 ms, 49 cercles en 3 603 ms, spacing médian de 55,54 unités. L'entrée mesurée à 1 894 unités/s change la demande d'aim. Comparer une entrée resserrée et une chaîne inchangée avant de réduire le run.

Reproduction avec owc_fetch.py puis owc_build.py dans le même dossier de calcul vide. Le premier lit les pages du dépôt officiel ppy/osu-wiki et récupère les textes. Le second retient les ID concordants, produit tournois.json.gz et owc.csv. La lecture par défaut reste entièrement locale. Les fichiers sur le serveur peuvent évoluer.

## Vérification du contrôleur

Le contrôleur C# a été exécuté sur les 912 diffs de tournoi. 39 présentent au moins une tête hors du rectangle nominal selon le contrôle. Seules 16 n'ont aucune alerte de relecture et la médiane est de 18 signalements bruts. Ces chiffres montrent à quel point il serait trompeur de considérer toute alerte comme une faute. L'outil sert à cibler l'inspection, en particulier les trajectoires volontairement exigeantes. Il ne valide pas les critères de classement.

Sur un test de stress à 225 BPM de 169 objets, les seeds 1 à 8 ont permis de réduire de 9 à 2 les alertes de proximité en conservant la suite des temps et types. Les deux restantes exigent un regard humain. Le calcul de timing a aussi été corrigé pour ne pas appliquer à un slider un changement de SV situé une milliseconde après sa tête.

Le set Quatre-lectures met le même extrait de 94 objets sous quatre angles. Les espacements médians du run de 33 cercles atteignent 50,45 unités en spaced-stream contre 37,11 en precision. Les quatre sorties ne remontent aucune alerte avec les seuils V5. Elles ne constituent pas un test de durée marathon. Le contrôle audio de cet extrait synthétique trouve 93 têtes proches d'un pic sur 93. Ce résultat ne prédit rien pour une chanson mixée.
