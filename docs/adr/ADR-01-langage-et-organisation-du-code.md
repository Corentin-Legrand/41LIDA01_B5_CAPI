# ADR-01 : Choix du langage et de l'organisation du code

- **Date** : 2026-10-12
- **Statut** : acceptée
- **Auteurs** : Corentin Legrand, Valentin Perroux
- **Liens** : PR #1 (`setup_MVVM`), [conventions de code](../../CAPI/Conventions%20de%20code%20et%20bonnes%20pratiques.md), [AI_LOG](../../AI_LOG.md) (entrées du 2026-10-12)

## Contexte

En peu de séances, nous devons livrer une application de planning poker locale. Il nous faut une interface graphique (saisie des joueurs, vote, révélation des cartes) et un moteur de règles testé automatiquement en CI. Nous avions tous les deux des bases en C#.

## Options envisagées

1. **C# / .NET avec WPF et MVVM** : c'est le langage que nous connaissons tous les deux, et MVVM est le patron prévu par WPF (liaison entre le XAML et le ViewModel). En revanche, nous devons gérer plusieurs projets, des packages NuGet et des namespaces.
2. **Python avec Tkinter** : rapide à écrire, mais nous partons sans le socle commun du C#. Le typage dynamique va aussi contre nos conventions, qui imposent de toujours typer.
3. **C# en application console** : pas de bibliothèque d'IHM à apprendre, mais l'affichage des cartes et des votes de plusieurs joueurs serait peu lisible.

## Décision

Nous retenons C# (.NET 10), avec une IHM WPF organisée en MVVM. Nous répartissons le code en trois projets : `CAPI_CORE` (modèles et moteur de règles, sans dépendance à WPF), `CAPI_APP` (vues XAML et ViewModels, avec CommunityToolkit.Mvvm) et `CAPI_TESTS` (tests xUnit de `CAPI_CORE`).

## Conséquences

- Positives : nous avons codé dès le premier sprint, sans apprendre de nouveau langage. Les vues ne contiennent pas de logique : ce sont les ViewModels qui pilotent `GameSession`. Comme `CAPI_CORE` ne dépend pas de WPF, ses tests tournent en CI sous Linux.
- **Négatives** (ce que l'on accepte de perdre) :
  - Packages : nous devons déclarer et tenir à jour les packages NuGet (CommunityToolkit.Mvvm, xUnit…) dans chaque `.csproj`.
  - Namespaces : chaque dossier crée un namespace que nous devons importer (`CAPI_CORE.Rules`, `CAPI_CORE.Storage`…). Quand nous avons renommé `CAPI_VIEW` en `CAPI_APP` et `CAPI_MODEL` en `CAPI_CORE`, nous avons dû reprendre tous les `using`. Les imports implicites changent aussi selon le type de projet : `System.IO` n'est pas importé dans le projet WPF, d'où l'erreur CS0103 sur `IOException` que nous avons rencontrée.
- Ce qui nous ferait revenir sur cette décision : si nous devions faire tourner l'application hors de Windows, puisque WPF n'existe que sur cette plateforme.
