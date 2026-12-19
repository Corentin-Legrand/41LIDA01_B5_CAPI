# Rétrospectives : binôme B05

## Partie A : rétrospective de sprint (sprint 1, séances 1 et 2)

### Faits

Estimations reprises du PV de planning poker de R1 (US-05 = 2 points sert de référence).

| US prévues | US terminées | Points prévus | Points réalisés (vélocité) |
|---|---|---|---|
| US-01 (5), US-03 (8), US-05 (2) | US-01, US-05 | 15 | 7 |

- US-03 (chargement du backlog JSON) n'est pas terminée : l'application utilise une liste de fonctionnalités écrite en dur (`CAPI_APP/Mocks/BacklogMock.cs`).
- US-02 (choix de la règle, 1 point) n'était pas prévue au sprint 1 mais a été livrée avec l'écran de configuration (PR #1).
- Écart assumé dans la DoD : les US du sprint 1 n'ont pas de tests xUnit (conditions 1 et 3), voir `docs/definition-of-done.md`.
- En séance 2, US-06 (1) et US-07 (3) ont été livrées avec 8 tests écrits avant le code (commit rouge 7e9aa0d, PR #2, PR #15).
- La PR #2 a été fusionnée alors que la CI était rouge (run CI #1), ce que notre DoD interdit.

### Start / Stop / Continue

Chacun écrit **seul 1 idée par colonne**, puis mise en commun.

| | Start (commencer à faire) | Stop (arrêter de faire) | Continue (continuer à faire) |
|---|---|---|---|
| A | Fusionner une PR seulement quand la CI est verte (la PR #2 a été fusionnée au rouge, run CI #1) | Laisser une US en données factices dans `main` (US-03 : `BacklogMock`) | Écrire les tests avant le code, comme pour US-06 et US-07 (commit rouge 7e9aa0d) |
| B | Noter chaque rotation pilote-copilote dans `docs/journal-binome.md` (le fichier est vide) | Pousser directement sur `main` sans PR ni relecture (la DoD, commit 28062d7) | Une branche et une PR par US, relue par le copilote avant fusion (PR #15) |

Mise en commun : les deux colonnes Start parlent du même problème : le travail est fait, mais ni vérifié ni tracé (CI ignorée, journal vide). Nous retenons une action pour que la CI ne puisse plus être ignorée, et une pour solder la dette du sprint 1 relevée dans la colonne Stop de A (US-03).

### Actions pour le sprint suivant (2 maximum)

| # | Action concrète et vérifiable | Comment saura-t-on qu'elle a été faite ? |
|---|---|---|
| 1 | Activer sur GitHub la protection de la branche `main` : fusion impossible tant que le job `test` de la CI n'est pas vert | Dans Settings > Branches, la règle existe ; une PR rouge affiche « Merging is blocked » |
| 2 | Remplacer `BacklogMock` par le chargement du backlog JSON (US-03) avant la fin du sprint 2 | L'issue US-03 est fermée par une PR fusionnée et `CAPI_APP/Mocks/BacklogMock.cs` n'existe plus |

Suivi des actions (décembre) :

- action 1 : faite ; sur GitHub, le job `CI / test` est obligatoire (« Required ») pour fusionner dans `main` ;
- action 2 : faite, mais en retard (après le sprint 2) : la PR #22 livre US-03 et US-04 et supprime `BacklogMock.cs`.

---

## Partie B : rétrospective de fin de projet (3 questions)

### 1. Estimation et réalité (3 US)

Nous n'avions pas chronométré notre travail : les temps ci-dessous sont estimés après coup, en s'aidant de l'historique Git. La prochaine fois, nous noterions le temps passé dans chaque issue.

| US | Estimation (points) | Temps réel passé | Commentaire |
|---|---|---|---|
| US-07 Règle de la médiane (A) | 3 | environ 1 h | Tests écrits avant le code par B (commit rouge 7e9aa0d, 13/10), puis moteur codé par A le 14/10, relu dans la PR #15. |
| US-03 Charger le backlog JSON (B) | 8 | environ 2 h | Prévue au sprint 1 : une première version du squelette, qui chargeait déjà le backlog, a été abandonnée, puis `BacklogMock` a suffi pour avancer. Faite le 18/12 avec US-04 (2 points) : reprise du code existant, relecture et tests jusqu'au commit 94068c5. |
| US-10 Carte café : sauvegarde et fin propre (B) | 13 | environ 4 h | Faite avec US-09 et US-11 dans un seul commit (15/10), avec une erreur de compilation à corriger (CS0103) et un essai complet à la main (café, sauvegarde, reprise), puis les corrections de la revue de la PR #19 (18/12). |

Conclusion sur l'estimation en difficulté : une fois commencées, les US ont pris un temps à peu près proportionnel à leurs points (15 à 20 minutes par point) : l'estimation a bien classé les US entre elles. Mais elle ne dit ni quand une US sera faite (US-03, estimée 8, a glissé de deux mois à cause du mock, pas de sa difficulté), ni combien coûte le travail autour des US (CI, documentation, rendus, relecture des PR) : il n'était estimé nulle part, et il a pris à B la plus grande partie de son temps en fin de projet.

### 2. Une pratique

Parmi la programmation par paires, les tests écrits avant le code et l'intégration continue (nous n'avons pas fait de revue croisée) : **laquelle vous a été la plus utile, laquelle vous a le plus gênés ?**

- **B** : la plus utile, ce sont les tests écrits avant le code. Les 8 tests tirés de la table de décision (commit rouge 7e9aa0d) ont servi de cahier des charges pour le moteur : il a suffi de les lancer pour vérifier le code (PR #15), et le cas d'une liste de votes vide, qu'aucun test ne couvrait, a été trouvé à la relecture. La plus gênante, c'est la programmation par paires à distance : en visio, la rotation toutes les 20 à 25 minutes n'a pas tenu, et notre journal de binôme ne note qu'un pilote par séance. Nous l'avons remplacée par la relecture des PR, où le relecteur joue le copilote : c'est ainsi que nos écarts aux conventions de code ont été relevés dans la PR #19 (types nullables, auto-properties, plusieurs classes par fichier).
- **A** : la plus utile, ce sont aussi les tests écrits avant le code, qu'il garde dans sa colonne Continue (partie A). La plus gênante, c'est ce qui entoure la CI : paramétrer sur GitHub la protection de la branche `main` (action 1) lui a pris du temps, car il ne connaissait pas ces réglages.

### 3. L'IA

- Tâches où elle a fait gagner du temps, et tâches où elle en a fait perdre (d'après `AI_LOG.md`) : elle nous a fait gagner du temps chaque fois que nous lui donnions un cadre précis : le moteur de règles, vérifié par nos 8 tests (14/10), le code du sprint 2 (15/10), le chargement du backlog (US-03, US-04) et le fichier initial de CI GitHub Actions (13/10) ; pour A, surtout le refactoring de la PR #19 selon nos conventions de nommage et de code (18/12). Elle nous en a fait perdre quand ce cadre manquait : le premier squelette, proposé en Python puis en application console, a été rejeté (11/10) ; le code du sprint 2 ne respectait pas toutes nos conventions et a dû être corrigé après la revue de la PR #19 ; et nous avons dû corriger nous-mêmes une erreur de compilation (CS0103 au sprint 2).
- Nombre de propositions rejetées ou corrigées : 8 sur les 11 entrées d'`AI_LOG.md` : 1 rejetée (le premier squelette) et 7 corrigées ; les 3 autres ont été acceptées telles quelles.
- Ce que nous ferions différemment : donner nos conventions de code à l'agent dès la première demande, plutôt que de les faire respecter après la revue (PR #19) ; et remplir `AI_LOG.md` au moment de chaque demande, directement au format du guide, plutôt que de noter des prompts bruts à reprendre ensuite.