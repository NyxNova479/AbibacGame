# Étape 3 : la boucle de semaine

> **Mise à jour : l'étape est passée en mode « squelette ».** Les quatre questions ci-dessous sont tranchées dans les commentaires de `GameClock` et `WeekSimulator` (lis le « pourquoi », c'est la partie à retenir). À toi : `GameClock.AdvanceWeek` (exercice 3a), puis `WeekSimulator.SimulateStudent` et `SimulateWeek` (exercice 3b). Les tests sont écrits, catégorie `Exercice3`.

Objectif : faire tourner la simulation semaine après semaine. À la fin de l'étape, un test peut simuler un trimestre complet de 12 semaines pour 6 élèves, sans scène ni UI.

Cette fois, **c'est toi qui conçois** : ce brief donne le besoin, les contraintes et les questions à trancher, pas le code. Tu écris aussi les tests (je te propose une liste plus bas).

## Le besoin

1. **Un calendrier** qui sait où on en est : semaine (1 à 12), trimestre (1 à 3), année (Seconde, Première, Terminale). Il avance d'une semaine à la fois et **prévient** les autres systèmes quand une semaine passe, quand un trimestre se termine et quand le cycle est fini.
2. **Un simulateur de semaine** qui, pour chaque élève, enchaîne les règles déjà écrites : `EffectiveWorkRule` → `ProgressRule` → `MotivationRule`.
3. Une entrée provisoire pour les heures de travail : pour le prototype, chaque élève a un nombre d'heures d'allemand et d'histoire par semaine (plus tard, ce seront les actions des profs qui les fourniront).

## Contraintes

- Classes C# pures, testables en EditMode, comme les règles.
- Communication par **événements C#** (`event Action<...>`), pas par références croisées (voir `CLAUDE.md`).
- Le nombre de semaines par trimestre doit pouvoir changer sans toucher au code (pense « réglage »).
- Le calendrier va dans `Core/` (nouvelle asmdef `AbibacGame.Core`), le simulateur dans `Simulation/`.

## Questions à trancher (réponds-y dans ta PR)

1. **Ordre des règles.** On propose travail → progression → motivation. Que change le fait de calculer la motivation *avant* la progression ? Lequel donne un retour plus lisible au joueur ?
2. **Sens des dépendances.** Le simulateur doit-il connaître le calendrier, ou l'inverse, ou aucun des deux ? Indice : `Core` et `Simulation` ne doivent pas se référencer mutuellement (Unity refuse les références circulaires d'asmdef). Qui « branche » les deux ensemble ?
3. **Répartir le travail entre deux matières.** `EffectiveWorkRule.Compute` prend un nombre d'heures. L'appelles-tu deux fois (allemand, histoire) ou une fois sur le total, puis tu répartis ? Les deux se défendent : choisis et justifie.
4. **Ce que renvoie une semaine.** Le bilan de semaine du GDD a besoin de savoir ce qui a bougé. Faut-il que le simulateur renvoie un rapport (gains, variation de motivation par élève) ? Sous quelle forme ?

## Rappels techniques

Déclarer et déclencher un événement :

```csharp
public event Action<int> WeekAdvanced;

private void RaiseWeekAdvanced() => WeekAdvanced?.Invoke(_week);
```

Le `?.` évite une `NullReferenceException` quand personne n'est abonné.

Tester un événement : on s'abonne avec une lambda qui compte les appels.

```csharp
int calls = 0;
clock.TermEnded += term => calls++;
// ... avancer 12 semaines ...
Assert.That(calls, Is.EqualTo(1));
```

## Tests que je te propose d'écrire

Calendrier :
- démarre en Seconde, trimestre 1, semaine 1 ;
- après 12 avances, on est au trimestre 2, semaine 1, et `TermEnded` a été déclenché une seule fois ;
- après 3 trimestres, on passe en Première ;
- à la fin de la Terminale, `CycleEnded` est déclenché et le calendrier n'avance plus (ou lève une exception : à toi de décider).

Simulateur :
- un élève motivé et en forme progresse dans les deux matières en une semaine ;
- un élève sans heures de travail stagne et perd en compétence ;
- sur 12 semaines, un élève de départ « moyen » avec assez d'heures voit sa motivation monter (la boucle vertueuse joue).

## Ce que je ferai ensuite (plomberie, mode « fais-le »)

Un `MonoBehaviour` `GameLoop` qui crée le calendrier et le simulateur, les branche ensemble, et un bouton de debug « Semaine suivante » qui affiche les valeurs des élèves. Tu pourras voir ta boucle tourner dans Unity.

Bloqué ? Demande un indice sur une question précise, pas la solution entière.
