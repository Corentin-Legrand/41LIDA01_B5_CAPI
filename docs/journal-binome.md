# Journal de binôme (pair programming)

> Binôme **B05**. Nous nous désignons par **A** et **B** : A est le premier nom de famille dans l'ordre alphabétique.
> Projet réalisé entièrement à distance (université fermée), séances en visio.

## Notre organisation : une mesure exceptionnelle

Le pair programming prévu par le cours (un pilote au clavier, un copilote à côté, rotation toutes les 20 à 25 minutes) n'était pas praticable à distance. Nous l'avons remplacé, à titre exceptionnel, par cette organisation :

- chacun écrit sa partie de son côté : il en est le **pilote** ;
- l'autre la relit avant qu'elle n'arrive sur `main` : il en est le **copilote**. Pour le code, cette relecture se fait dans la PR (commentaires, approbation) ;
- nous nous répartissons le travail en visio, au début de chaque séance.

## Qui a écrit, qui a relu

| Séance | Date | Travail | Écrit par (pilote) | Relu par (copilote) | Traces dans le dépôt |
|---|---|---|---|---|---|
| S0 (TD3) | à compléter | CU-01, CU-02, user stories, priorisation MoSCoW | B | A | `docs/rendus/R0_B05.pdf` |
| S1 | 2026-10-09 | Critères d'acceptation, planning poker, DoD, objectif du sprint 1 | A | B | `docs/rendus/R1_B05.pdf`, `docs/sprint-1.md` |
| S1 | 2026-10-12 | Walking skeleton (US-01, US-02, US-05) | A | B | PR #1 |
| S2 | 2026-10-13 | Table de décision, tests du moteur écrits avant le code, CI | B | A | commit rouge 7e9aa0d, PR #2 (fusionnée alors que la CI était rouge) |
| S2 | 2026-10-14 | Implémentation du moteur de règles (US-06, US-07) | A | B | PR #15, avec les réponses du copilote |
| S3 et S4 (visio) | à compléter | Sprint 2 : export JSON, carte café, sauvegarde et reprise (US-09, US-10, US-11) | B | A | PR #19, 6 remarques de revue corrigées |
| Fin de projet | 2026-12-18 | Chronomètre (US-12), votes extrêmes (US-13), tests du chronomètre écrits avant le code | A | B | PR #23 |
| Fin de projet | 2026-12-18 | Chargement du backlog (US-03, US-04), documentation et couverture des tests dans la CI, documents du dépôt | B | A | PR #22 |
| Fin de projet | 2026-12-18 | ADR-01 et ADR-02 | A | B | `docs/adr/` |
