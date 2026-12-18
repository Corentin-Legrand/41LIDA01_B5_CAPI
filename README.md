![CI](https://github.com/Corentin-Legrand/41LIDA01_B5_CAPI/actions/workflows/ci.yml/badge.svg)

# CAPI : planning poker

CAPI est une application de bureau qui permet à une équipe de jouer une partie de planning poker sur un même ordinateur : chaque joueur vote en secret sur chaque fonctionnalité du backlog, puis tous les votes sont révélés en même temps.
Une fonctionnalité est validée selon la règle choisie, stricte ou médiane, le premier tour se jouant toujours à l'unanimité ; sinon, l'équipe discute puis revote.
À la fin, les estimations sont exportées en JSON ; si tous les joueurs jouent la carte café, la partie est sauvegardée et peut être reprise depuis le menu.

Projet du binôme B05 (M1, Conception agile de projets informatiques), en C# .NET 10 avec une interface WPF.

## Installation et lancement

Prérequis :

- Windows 10 ou 11 : l'interface utilise WPF, qui ne fonctionne que sous Windows (les tests, eux, tournent aussi sous Linux et macOS) ;
- le SDK .NET 10 : `dotnet --list-sdks` doit afficher une version 10.0.x ;
- Git.

Dans un terminal :

```sh
git clone https://github.com/Corentin-Legrand/41LIDA01_B5_CAPI.git
cd 41LIDA01_B5_CAPI
dotnet run --project CAPI/CAPI_APP/CAPI_APP.csproj
```

Pour jouer : cliquez sur « Charger un backlog (JSON) » et choisissez par exemple [`exemples/backlog.json`](exemples/backlog.json), ajoutez au moins deux joueurs, choisissez la règle (et, si vous le voulez, le chronomètre), puis lancez la partie. Chaque joueur choisit sa carte à son tour, sans voir celles des autres, puis les votes sont révélés.

Pour lancer les tests (44 tests xUnit) :

```sh
dotnet test CAPI/CAPI_TESTS/CAPI_TESTS.csproj
```

## Fonctionnalités

Fonctionnalités obligatoires du sujet :

- configuration de la partie : pseudos des joueurs (au moins deux, sans doublon) et choix de la règle (US-01, US-02) ;
- chargement d'un backlog JSON, avec un message clair si le fichier est invalide (US-03, US-04) ;
- vote secret de chaque joueur puis révélation simultanée (US-05) ;
- validation selon la règle stricte ou la règle médiane, le premier tour à l'unanimité, revote sinon (US-06, US-07, US-08) ;
- export JSON des estimations à la fin du backlog (US-09) ;
- carte café : sauvegarde de la partie, puis reprise depuis le menu (US-10, US-11).

En plus : un chronomètre de discussion facultatif qui relance le vote à la fin du temps choisi (US-12), et la mise en couleur des votes extrêmes après la révélation, le plus faible en bleu et le plus fort en rouge, pour savoir qui doit s'exprimer (US-13).

## Règles de validation et comment les choisir

La règle se choisit dans l'écran de configuration, rubrique « Règle de validation » : **Stricte (unanimité)** ou **Médiane**. Elle est enregistrée dans l'export et dans la sauvegarde (clé `regle` : `strict` ou `mediane`).

- **Stricte** : la fonctionnalité est validée seulement si tous les joueurs ont joué la même carte.
- **Médiane** : à partir du deuxième tour, la fonctionnalité est validée avec la carte du milieu des votes triés. Avec un nombre pair de votes, on retient la plus grande des deux cartes du milieu, pour ne pas sous-estimer.
- **Pour les deux règles** : le premier tour de chaque fonctionnalité se joue à l'unanimité ; une carte « ? » ou une carte café jouée par une partie seulement des joueurs entraîne un revote ; si tous les joueurs jouent café, la partie est mise en pause et peut être sauvegardée.

Les cartes disponibles sont 0, 1, 2, 3, 5, 8, 13, 20, 40, 100, « ? » et café. Ces décisions viennent de notre table de décision (rendu R2, `docs/rendus/R2_B05.pdf`) et sont justifiées dans `docs/adr/ADR-02.md`.

## Documentation générée et couverture des tests

La CI génère la documentation du code de `CAPI_CORE` (la logique du jeu) à partir de ses commentaires `///`, avec DocFX :

- en ligne, sur GitHub Pages : <https://corentin-legrand.github.io/41LIDA01_B5_CAPI/>, mise à jour à chaque fusion sur `main` ;
- dans chaque run de CI : onglet **Actions**, choisir un run, puis l'artefact **documentation** en bas de la page. Décompresser le zip et ouvrir `index.html`.

Les commentaires des trois classes du moteur de règles (`RuleEngine`, `StrictRule`, `MedianRule`) citent les lignes de la table de décision qu'elles appliquent.

La couverture des tests est mesurée à chaque run : le résumé (pourcentage de lignes couvertes par classe) s'affiche sur la page du run, dans **Summary**, et le rapport complet est dans l'artefact **couverture-tests**.

Pour générer la documentation sur sa machine, depuis la racine du dépôt :

```sh
dotnet tool install --global docfx --version 2.81.0
docfx docs/docfx/docfx.json --serve
```

puis ouvrir <http://localhost:8080>.

## Fichiers JSON (US-03, US-04, US-09, US-10, US-11)

Des exemples de chaque fichier se trouvent dans [`exemples/`](exemples/) ; des tests vérifient qu'ils restent lisibles par l'application. La règle de jeu est stockée dans l'export et dans la sauvegarde, sous la clé `regle` : `strict` (unanimité) ou `mediane` (choisie dans le menu, appliquée à partir du deuxième tour).

**Backlog** ([`exemples/backlog.json`](exemples/backlog.json)) : le fichier chargé depuis le menu contient le nom du projet (`projet`, facultatif) et la liste `fonctionnalites`, dans l'ordre du vote. Chaque fonctionnalité a un `id` unique, un `titre` et une `description` facultative :

```json
{
  "projet": "Boutique en ligne",
  "fonctionnalites": [
    { "id": "F-01", "titre": "Créer un compte", "description": "Un visiteur crée un compte." },
    { "id": "F-02", "titre": "Se connecter" }
  ]
}
```

Un backlog invalide est refusé avec un message qui donne la raison, sans planter l'application et sans perdre les joueurs déjà saisis : fichier introuvable (avec le chemin), JSON invalide (avec le numéro de ligne), backlog vide, fonctionnalité sans identifiant ou sans titre, identifiant en double.

**Export final** ([`exemples/export-estimations.json`](exemples/export-estimations.json)) : quand toutes les fonctionnalités sont estimées, le bouton « Exporter les estimations (JSON) » enregistre la règle et, pour chaque fonctionnalité, son `id`, son `titre`, sa `description` (facultative) et sa `difficulte`.

**Sauvegarde café** ([`exemples/sauvegarde-cafe.json`](exemples/sauvegarde-cafe.json)) : quand tous les joueurs jouent la carte café, le bouton « Sauvegarder la partie (JSON) » enregistre :

| Clé | Contenu |
|---|---|
| `regle` | la règle de la partie |
| `joueurs` | les pseudos, dans l'ordre de vote |
| `fonctionnalites` | tout le backlog (`id`, `titre`, `description`) |
| `estimations` | les fonctionnalités déjà validées (`id`, `difficulte`), dans l'ordre du backlog |
| `fonctionnaliteCourante` | l'`id` de la fonctionnalité en cours, la première non estimée |

**Reprise** : dans le menu, « Reprendre une partie sauvegardée » recharge ce fichier. La partie reprend au premier tour de la fonctionnalité courante, avec les mêmes joueurs et la même règle. Un fichier invalide (JSON mal formé, règle inconnue, moins de deux joueurs, fonctionnalité courante incohérente) est refusé avec un message, sans planter l'application.

## Tests

Les 44 tests xUnit de `CAPI/CAPI_TESTS/` portent uniquement sur `CAPI_CORE`, la logique du jeu, testée sans lancer l'interface :

| Classe de tests | Ce qu'elle vérifie | US |
|---|---|---|
| `RuleEngineTests` | le moteur de règles, une ligne de la table de décision par test (voir ci-dessous) | US-06, US-07 |
| `BacklogStorageTests` | le chargement d'un backlog et les messages d'erreur | US-03, US-04 |
| `GameStorageTests` | l'export, la sauvegarde puis la reprise (aller-retour), le refus d'une sauvegarde invalide | US-09, US-10, US-11 |
| `ExampleFilesTests` | les fichiers de `exemples/` restent lisibles par l'application | US-03, US-11 |
| `DiscussionTimerTests`, `GameSessionTests` | le chronomètre de discussion | US-12 |
| `ExtremeVotesTests` | la désignation des votes extrêmes | US-13 |

### Tests du moteur de règles (US-06, US-07)

Les tests de `CAPI/CAPI_TESTS/RuleEngineTests.cs` correspondent chacun à une ligne de la table de décision du moteur de règles (voir le rendu R2 dans `docs/rendus/`). Les tests nommés d'après un critère d'acceptation (CA) reprennent son identifiant ; les autres reprennent le numéro de la ligne.

| Ligne | Test | Règle | Tour | Cas | Résultat attendu |
|---|---|---|---|---|---|
| 1 | `CA_06_2_Strict_Round1_UnanimousVotes_ValidatedWithFive` | Strict | 1 | Votes unanimes (5, 5, 5) | Validé avec la carte 5 |
| 2 | `CA_06_1_Strict_Round1_DifferentVotes_Revote` | Strict | 1 | Votes différents (5, 5, 8) | Nouveau vote |
| 3 | `Row3_Median_Round1_DifferentVotes_Revote` | Médiane | 1 | Votes différents (8, 8, 5) | Nouveau vote |
| 4 | `CA_10_1_Strict_Round4_AllCoffee_CoffeeBreak` | Strict | 4 | Tous les votes « Café » | Pause café |
| 5 | `CA_07_1_Median_Round2_OddCount_ValidatedWithMiddleCard` | Médiane | 2 | Nombre impair de votes (3, 5, 8) | Validé avec la carte centrale (5) |
| 6 | `Row6_Median_Round2_QuestionMark_Revote` | Médiane | 2 | Un vote « ? » (?, 5, 8) | Nouveau vote |
| 7 | `Row7_Median_Round2_EvenCount_ValidatedWithHigherMiddleCard` | Médiane | 2 | Nombre pair de votes (5, 5, 8, 8) | Validé avec la plus grande carte centrale (8) |
| 8 | `CA_10_2_Median_Round2_SomeCoffee_Revote` | Médiane | 2 | Au moins un vote « Café » (5, 5, Café) | Nouveau vote |

#### Justification des cas

- **Ligne 3** : au tour 1, la médiane doit exiger l'unanimité comme la règle stricte (consigne du sujet).
- **Ligne 6** : « ? » n'a pas de valeur, on ne peut donc pas calculer de médiane avec (décision de la table).
- **Ligne 7** : en nombre pair, on retient la plus grande valeur centrale pour ne pas sous-estimer (décision de la table).

## Organisation du dépôt

```
CAPI/CAPI.sln              solution .NET qui regroupe les trois projets
CAPI/CAPI_CORE/            sources de la logique du jeu : partie, cartes, chronomètre,
                           moteur de règles (Rules/), fichiers JSON (Storage/)
CAPI/CAPI_APP/             sources de l'interface WPF : vues et view models (MVVM)
CAPI/CAPI_TESTS/           tests unitaires xUnit de CAPI_CORE
exemples/                  un backlog, un export final et une sauvegarde café
docs/rendus/               rendus R0, R1 et R2
docs/adr/                  décisions d'architecture (ADR)
docs/                      DoD, journal de binôme, rétrospectives, revue croisée (non traitée),
                           rapport, configuration de DocFX
.github/workflows/ci.yml   intégration continue
AI_LOG.md                  journal d'usage de l'IA
```

En C#, une solution regroupe plusieurs projets : `CAPI_CORE` et `CAPI_APP` tiennent lieu du dossier `src/`, et `CAPI_TESTS` du dossier `tests/`.

## Choix et limites

- C# .NET 10 avec WPF (ADR-01) : l'application ne se lance que sous Windows. La CI tourne sous Linux et ne compile que `CAPI_CORE` et ses tests ; l'interface est vérifiée à la main.
- La logique du jeu est séparée de l'interface, avec une classe par règle de validation (`IValidationRule`) : ajouter une règle ne modifie pas les autres. Seules la règle stricte et la règle médiane sont implémentées.
- Les décisions de la table de décision (ADR-02) : une carte « ? » ou une carte café partielle entraîne un revote, et un nombre pair de votes retient la plus grande carte du milieu.
- Les valeurs des cartes sont des entiers : la carte ½ de l'échelle du cours n'existe pas dans l'application, alors que nous l'avons utilisée pour estimer US-08 et US-13.
- Une partie reprise recommence au premier tour de la fonctionnalité courante (D-05), et sans chronomètre : sa durée n'est pas enregistrée dans la sauvegarde.
- L'export n'est possible qu'une fois tout le backlog estimé. L'historique des tours et le mode distant (bonus du sujet) n'ont pas été réalisés.
