# ADR-02 : Décisions sur les règles de validation

- **Date** : 2026-10-14
- **Statut** : acceptée
- **Auteurs** : Corentin Legrand, Valentin Perroux
- **Liens** : US-06, US-07, US-10 ; CA-06.1, CA-06.2, CA-07.1, CA-10.1, CA-10.2 ; lignes 4, 6, 7 et 8 de la table de décision (rendu R2) ; PR #2, #15, #18 ; [`RuleEngine.cs`](../../CAPI/CAPI_CORE/Rules/RuleEngine.cs), [`RuleEngineTests.cs`](../../CAPI/CAPI_TESTS/RuleEngineTests.cs)

## Contexte

Après chaque tour, le moteur de règles décide de la suite : validation, revote ou pause café. Le sujet impose l'unanimité au tour 1, puis la règle choisie (stricte ou médiane). Il ne dit rien de la carte « ? », d'un café joué par une partie seulement des joueurs, d'un nombre pair de votes avec la médiane, ni d'un tour sans vote. Nous avons tranché ces quatre cas (D-01 à D-04) dans la table de décision du rendu R2, et nous avons écrit un test pour chacune de ses lignes.

## Options envisagées

- **D-01, carte « ? » (ligne 6)** : (A) ignorer les « ? » et conclure avec les autres votes ; (B) revoter dès qu'un joueur joue « ? ».
- **D-02, carte café (lignes 4 et 8)** : (A) faire une pause dès qu'un joueur joue café ; (B) ignorer les cafés ; (C) faire une pause seulement si tous les joueurs jouent café, et revoter sinon.
- **D-03, médiane sur un nombre pair de votes (ligne 7)** : (A) faire la moyenne des deux valeurs centrales, arrondie à la carte la plus proche ; (B) retenir la plus petite des deux ; (C) retenir la plus grande des deux.
- **D-04, aucun vote reçu** : (A) lever une exception ; (B) renvoyer « revote ».

## Décision

- **D-01** : option (B), quels que soient la règle et le tour.
- **D-02** : option (C), quels que soient la règle et le tour, tour 1 compris.
- **D-03** : option (C), par précaution, pour ne pas sous-estimer une tâche.
- **D-04** : option (B), par sécurité.

Nous traitons ces cas dans `RuleEngine`, avant d'appeler la règle choisie (`StrictRule` ou `MedianRule`). Ils s'appliqueront donc aussi à toute règle que nous ajouterons plus tard.

## Conséquences

- Positives :
  - D-01 : le joueur qui ne comprend pas la fonctionnalité obtient des explications avant que les joueurs ne retiennent une estimation.
  - D-02 : la partie n'est mise en pause et sauvegardée qu'avec l'accord de tous ; un café isolé relance seulement le tour.
  - D-03 : la valeur retenue est toujours une carte du jeu, nous n'avons donc pas d'arrondi à gérer.
  - D-04 : le moteur ne plante pas sur un tour vide (`votes[0]` dans la règle stricte, `sorted[0]` dans la médiane).
- **Négatives** (ce que l'on accepte de perdre) :
  - D-01 et D-02 : un seul joueur peut empêcher la validation tour après tour, car rien ne limite le nombre de revotes.
  - D-03 : en cas d'égalité, l'estimation penche toujours vers le haut, ce qui peut surestimer la tâche.
  - D-04 : une anomalie en amont (un tour sans aucun vote) passe inaperçue au lieu d'être signalée.
- Ce qui nous ferait revenir sur cette décision : si nous jugions les estimations trop hautes en revue de sprint (D-03), ou si nos parties tournaient en boucle à cause de « ? » ou de cafés isolés (D-01, D-02).
