# Journal de binôme (pair programming)

> Binôme **B05**. Nous nous désignons par **A** et **B** : A est le premier nom de famille dans l'ordre alphabétique.
> Projet réalisé entièrement à distance (université fermée), séances en visio.

## Notre organisation : une mesure exceptionnelle

Le pair programming prévu par le cours (un pilote au clavier, un copilote à côté, rotation toutes les 20 à 25 minutes) n'était pas praticable à distance. Nous l'avons remplacé, à titre exceptionnel, par cette organisation :

- chacun écrit sa partie de son côté : il en est le **pilote** ;
- l'autre la relit avant qu'elle n'arrive sur `main` : il en est le **copilote**. Pour le code, cette relecture se fait dans la PR (commentaires, approbation) ;
- nous nous répartissons le travail en visio, au début de chaque séance.

## Qui a écrit, qui a relu

Le cours a compté quatre séances en huit jours : S0 le 7 octobre, S1 le 9, S2 le 12, puis S3 et S4 regroupées le 14 (dates de notre emploi du temps). Une partie du travail de chaque séance a été terminée hors séance, et le sprint 2 a été réalisé après la dernière séance (dates de l'historique Git).

| Quand | Travail | Écrit par (pilote) | Relu par (copilote) | Traces dans le dépôt |
|---|---|---|---|---|
| S0, 2026-10-07 | CU-01, CU-02, user stories, priorisation MoSCoW, création du dépôt | B | A | `docs/rendus/R0_B05.pdf` |
| S1, 2026-10-09 | Critères d'acceptation, planning poker | A | B | commit « doc(Bloc A) », `docs/rendus/R1_B05.pdf` |
| Hors séance, 2026-10-11 | DoD, objectif du sprint 1 | B | A | `docs/definition-of-done.md`, `docs/sprint-1.md` |
| S2, 2026-10-12 | Walking skeleton (US-01, US-02, US-05) | A | B | PR #1 |
| Hors séance, 2026-10-12 | Table de décision du rendu R2 | A | B, qui a ajusté les valeurs (commit 9e4f3fc) | `docs/rendus/R2_B05.pdf` |
| Hors séance, 2026-10-13 | Tests du moteur écrits avant le code, CI | B | A | commit rouge 7e9aa0d, PR #2 (fusionnée alors que la CI était rouge) |
| S3 et S4 (visio), 2026-10-14 | Implémentation du moteur de règles (US-06, US-07), fin du rendu R2 | A | B | PR #15, avec les réponses du copilote |
| Hors séance, 2026-10-15 | Sprint 2 : export JSON, carte café, sauvegarde et reprise (US-09, US-10, US-11) | B | A | PR #19, 6 remarques de revue corrigées le 2026-12-18 |
| Hors séance, 2026-12-18 | Chronomètre (US-12), votes extrêmes (US-13), tests du chronomètre écrits avant le code | A | B | PR #23 |
| Hors séance, 2026-12-18 | Chargement du backlog (US-03, US-04), documentation et couverture des tests dans la CI, documents du dépôt | B | A | PR #22 |
| Hors séance, 2026-12-18 | ADR-01 et ADR-02 | A | B | `docs/adr/` |
