# CAPI : documentation du code

Cette documentation est générée automatiquement par la CI, avec DocFX, à partir des commentaires `///` du projet `CAPI_CORE` : la logique du jeu de planning poker, séparée de l'interface et testable sans elle.

- **Moteur de règles** (`CAPI_CORE.Rules`) : `RuleEngine`, `StrictRule` et `MedianRule`. Leurs commentaires citent les lignes de la table de décision qu'ils appliquent (rendu R2, `docs/rendus/R2_B05.pdf`).
- **Partie** (`CAPI_CORE`) : `GameSession`, `Player`, `Feature`, `Card`.
- **Fichiers JSON** (`CAPI_CORE.Storage`) : chargement du backlog, export final, sauvegarde sur carte café et reprise.

Pour lancer l'application et les tests, voir le README du dépôt.
