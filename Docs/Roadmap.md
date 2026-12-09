# Feuille de route du prototype

Le projet est aussi un projet d'apprentissage : Mathis code, Claude prépare, explique et relit.
Chaque étape dit ce qu'elle fait apprendre et qui tient le clavier.

## Comment on collabore

Pour chaque tâche, Mathis choisit un des trois modes (par défaut : **squelette**).

| Mode | Claude fait | Mathis fait |
| --- | --- | --- |
| Explique | Explique le concept, propose une approche, répond aux questions | Conçoit et code tout |
| Squelette | Écrit les signatures, la doc et les tests (rouges) | Implémente jusqu'à ce que les tests passent |
| Fais-le | Code la tâche, puis explique les choix clés en quelques lignes | Relit, pose des questions, adapte |

Règles :

- La « plomberie » (UI de planning, branchement de la scène) est en mode « fais-le » ; règles de simulation et architecture restent à Mathis.

- Les tests sont la spécification : on ne change pas une valeur attendue pour faire passer un test, on en discute.
- Mathis pousse son travail sur une branche et ouvre une PR ; Claude la relit comme un lead dev (bugs, lisibilité, conventions du `CLAUDE.md`).
- Un « fais-le » est toujours possible, sans justification.

## Étapes

| # | Étape | Ce qu'on apprend | Mode proposé | État |
| --- | --- | --- | --- | --- |
| 0 | Ossature : asmdef, `StudentState`, `MotivationRule` (exemple complet), tests EditMode | Assembly Definitions, classes C# pures, NUnit | Fais-le (Claude) | Fait |
| 1 | `EffectiveWorkRule` : travail effectif et stress en cloche | Interpolation linéaire, validation d'arguments, TDD | Squelette | Fait |
| 2 | Progression des niveaux et boucle progrès → compétence | Boucles de rétroaction, équilibrage | Squelette | Fait |
| 3 | `GameClock` et `WeekSimulator` : enchaîner les règles chaque semaine | Ordre d'exécution, événements C# (`event Action`) | Squelette ([brief](Briefs/Etape3-BoucleDeSemaine.md)) | Fait |
| 3+ | Plomberie : `GameLoop` et panneau de debug `SimulationDebugPanel` | Lire du code MonoBehaviour qui branche les systèmes | Fais-le (Claude) | Fait |
| 4 | ScriptableObjects de données et écran de debug | ScriptableObject, `[SerializeField]`, outils de tuning | Squelette | Fait |
| 5 | Vue de classe top-down en pixel art basique (Tilemap, élèves placeholders) | Tilemap 2D, Pixel Perfect Camera, séparation vue / simulation | Squelette + plomberie | Fait |
| 6 | Actions des profs et budget en cascade (défaite si le budget tombe à 0) | Modèle de données, coûts, UI de planning | Squelette + plomberie | Fait |
| 6b | Conditions de fin : victoire (Abitur + motivation globale) et défaites (budget, décrochages) | Évaluer un état de partie, machine à états simple | Squelette + plomberie | Fait : **proto jouable** |
| 6c | Vie de classe : sprites provisoires, profs affichés qui font cours et circulent, élèves qui entrent, changement de salle histoire ↔ littérature | Machine à états, interpolation le long d'un trajet, séparation logique / affichage | Squelette + plomberie | Fait (exercices 8, 9, 10) |
| 6d | Lisibilité et feedback : salle cadrée dans l'écran, bulles en UI Toolkit, bilan de semaine, nombres flottants, budget animé | Agréger des données, formater pour le joueur, « game feel » | Squelette + plomberie | Fait (exercice 11) |
| 6e | UI lisible (agenda à gauche, classe à droite), fiches au survol, vitesse, menu principal et pause, décor d'école | Géométrie simple (point le plus proche), états d'écran, `Time.timeScale` | Squelette + plomberie | Fait (exercice 12) |
| 6f | Cours puis bilan, lassitude des actions (varier son plan) | Dictionnaire, état qui évolue de semaine en semaine | Squelette + plomberie | Fait (exercice 13) |
| 7 | Événements de vie avec choix, objectifs qui débloquent actions et événements (idée de Mathis), mini-exercice d'allemand | Données d'événements, tirage pondéré, séries de semaines | Fais-le (Claude) | En cours (événements et objectifs faits) |

## Exercice 1 : `EffectiveWorkRule`

1. Ouvre `Assets/_Project/Scripts/Simulation/EffectiveWorkRule.cs` et lis le commentaire en tête.
2. Dans Unity : *Window > General > Test Runner*, onglet **EditMode**, lance tout. Les tests `StudentState` et `MotivationRule` doivent être verts, ceux de `EffectiveWorkRuleTests` rouges.
3. Implémente `StressFactor`, puis `Compute`, en relançant les tests à chaque fois.
4. Pousse sur une branche et ouvre une PR : je la relis.

Bloqué plus de 20 minutes ? Demande un indice plutôt que la solution.

## Exercice 2 : `ProgressRule`

1. Ouvre `Assets/_Project/Scripts/Simulation/ProgressRule.cs` et lis le commentaire en tête.
2. Crée ta branche : `git switch -c exercice-2` (depuis `main` à jour).
3. Implémente `ComputeLevelGain`, puis `ApplyWeek`. Les tests `ProgressRuleTests` passent au vert un par un.
4. Réponds aux deux questions de design du commentaire, dans la description de ta PR.
5. Ouvre une PR vers `main` : je la relis ligne par ligne.

## Voir la simulation tourner (après l'étape 3)

1. Ouvre `Assets/Scenes/SampleScene`.
2. *GameObject > Create Empty*, renomme-le `GameLoop`.
3. *Add Component* : `GameLoop`, puis `SimulationDebugPanel` (caché par défaut, touche F1 en jeu).
4. Ajoute d'abord les composants de l'étape 5, puis, objet `GameLoop` sélectionné, menu *Abibac > Créer la classe d'exemple* : les 6 élèves (`Data/Students`), les 3 profs (`Data/Teachers`) et l'emploi du temps (`Data/Timetables`) sont branchés sur le `GameLoop`, l'UXML/USS sur le `GameHud`, et les sprites d'`Art/Sprites` sur la `ClassroomView` et les profs. Les sprites provisoires se créent avec le menu *Abibac > Générer les sprites provisoires*, à lancer avant.
5. *Add Component* : `ClassroomView` (vue top-down de la salle), `GameHud` (interface UI Toolkit : barre du haut, emploi du temps, profs), `GameOverPanel` (écran de fin), `LessonDirector` (cours animés), `BarkDirector` (bulles), `FeedbackDirector` (nombres flottants) `GameMenus` (écran titre, pause sur Échap) et `CharacterInspector` (fiches au survol, après l'exercice 12).
6. Play. Dans l'emploi du temps à droite, choisis une action pour chaque créneau (re-clic pour l'enlever), puis « Semaine suivante » (ou « Trimestre »). Un créneau qu'on ne peut pas payer est signalé en orange et sera sauté.
7. La partie se termine par une défaite (budget à 0 ou plus d'un tiers de décrochés, jugés en fin de trimestre) ou, après la Terminale, par l'Abitur. Un élève sous le seuil de motivation 3 semaines déclenche l'alerte, 6 semaines et il quitte la section.
8. En Play mode, change un réglage du `GameLoop` dans l'Inspector : l'effet se voit dès la semaine suivante.

Dans la vue de classe, chaque élève est un carré coloré par sa motivation (rouge → jaune → vert, grâce à `MotivationPalette`) ; un petit carré rouge au-dessus de sa tête signale qu'il décroche. La taille de la salle se règle dans le `GameLoop` (*Salle de classe*), la disposition et les couleurs dans `ClassroomView`.

## Exercice 4 : historique, décrochage et premier ScriptableObject

- **4a, `StudentHistory`** (`Simulation/`) : enregistrer une photo de l'élève chaque semaine, calculer une tendance de motivation, détecter un élève « à risque » de décrochage. C# pur, tests `StudentHistoryTests`.
- **4b, `StudentDefinition`** (`Core/Definitions/`) : ton premier ScriptableObject. Ajoute les champs, puis `CreateState()` et `CreatePlan()`. Tests `StudentDefinitionTests`.
- Ensuite (plomberie, Claude) : le `GameLoop` lit des `StudentDefinition`, un menu crée les 6 assets d'exemple, et le panneau de debug affiche tendances et alertes de décrochage.

Branche `exercice-4`, puis PR.

## Exercice 5 : plan de classe et couleur de motivation

- **5a, `SeatingPlan`** (`Simulation/`) : qui est assis où, dans les deux sens, et qui sont les voisins de table. Servira à placer les élèves dans la vue, puis à la contagion du GDD. Tests `SeatingPlanTests`.
- **5b, `MotivationPalette`** (`UI/`) : la couleur d'un élève selon sa motivation, rouge → jaune → vert. Même logique que `StressFactor`. Tests `MotivationPaletteTests`.
- Ensuite (plomberie, Claude) : la vue top-down, avec des carrés pixel art aux places du plan, colorés selon la motivation, et une Pixel Perfect Camera.

Branche `exercice-5`, puis PR.

## Exercice 6 : budget, actions des profs et énergie

Le cœur du « Game Dev Simulator » : l'argent de la section passe par les profs pour arriver aux élèves.

- **6a, `SectionBudget`** : le budget en euros entiers. Échauffement : `CanAfford`, `TrySpend` (ne dépense rien si ça ne suffit pas), `Add`. Tests `SectionBudgetTests`.
- **6b, `TeacherActionRule`** : appliquer l'effet d'une action (`TeacherActionEffect`, déjà écrit) à un élève, multiplié par une efficacité, et ajouter ses heures de travail au `StudyPlan`. Tests `TeacherActionRuleTests`.
- **6c, `TeacherWeek`** : l'énergie hebdomadaire d'un prof. `TryPlan` doit être **atomique** : on paie l'énergie et les euros, ou rien du tout. Tests `TeacherWeekTests`.
- Ensuite (plomberie, Claude) : les ScriptableObjects `TeacherDefinition` et `TeacherActionDefinition` pour Mme Piou, Mme Riehm et M. Griek, le branchement dans le `GameLoop` et un panneau de planning.

Filtre le Test Runner sur la catégorie `Exercice6`. Branche `exercice-6`, puis PR.

## Exercice 7 : conditions de fin (étape 6b)

Dernier exercice avant le proto jouable. Conditions fixées dans le GDD, section « Réussite et échec ».

- **7a, `AbiturRule`** : la note d'un élève à l'Abitur (moyenne de ses niveaux, moins une pénalité si le stress est trop haut, jamais sous 0) et s'il réussit. Tests `AbiturRuleTests`.
- **7b, `EndConditionEvaluator`** : pendant le cycle, défaite par le budget ou les décrochages ; à la fin, victoire si la majorité réussit ET si la motivation moyenne reste élevée. Attention aux cas limites « plus de » (`>`) et « au moins » (`>=`). Tests `EndConditionEvaluatorTests`.
- Ensuite (plomberie, Claude) : les élèves qui décrochent quittent vraiment la classe, l'évaluation à chaque fin de trimestre et à la fin du cycle, et un écran de fin.

Filtre le Test Runner sur la catégorie `Exercice7`. Branche `exercice-7`, puis PR.

## Exercice 8 : la ronde et le cerveau du prof (vie de classe)

Choisi par Mathis après le proto : rendre la classe vivante. Ces deux classes sont de la logique d'affichage, mais en C# pur, donc testables.

- **8a, `PatrolRoute`** (`UI/`) : une boucle de points de passage ; `Evaluate(distance)` donne la position du prof après avoir marché cette distance. Interpolation segment par segment, comme `StressFactor` mais en 2D. Tests `PatrolRouteTests`.
- **8b, `TeacherBrain`** (`UI/`) : ta première **machine à états** : dehors → entre → au tableau ⇄ fait sa ronde → sort. Tests `TeacherBrainTests`.
- Ensuite (plomberie, Claude) : sprites provisoires, prof affiché qui suit son cerveau et sa ronde, cours qui s'enchaînent selon le planning avec changement de salle, élèves qui entrent.

Filtre le Test Runner sur la catégorie `Exercice8`. Branche `exercice-8`, puis PR.

## Exercice 9 : choisir une réplique sans se répéter (bulles de dialogue)

Les élèves et les profs disent de temps en temps une petite phrase en allemand (« Mist, mein Stift! »), avec la traduction au survol. Les répliques sont dans `Data/Barks/Repliques.asset` : ajoutes-en !

- **9, `BarkPicker`** (`UI/`) : tirer au hasard la prochaine réplique sans répéter les dernières. Le hasard est **injecté** (`System.Random` avec une graine dans les tests) pour rester testable. Tests `BarkPickerTests`.
- Plomberie (Claude, déjà faite) : `BarkDirector` choisit qui parle et dessine les bulles. Ajoute-le sur l'objet GameLoop **après** l'exercice 9, puis relance *Abibac > Créer la classe d'exemple* pour brancher les répliques.

Filtre le Test Runner sur la catégorie `Exercice9`. Branche `exercice-9`, puis PR.

## Exercice 10 : l'emploi du temps de la semaine

Décidé par Mathis : la semaine devient une suite de **créneaux de cours**. Dans chaque créneau, on choisit une action parmi celles du prof qui le tient ; « Semaine suivante » joue les cours dans l'ordre.

- **10a, `WeekTimetable<TAction>`** (`Simulation/`) : les créneaux, leur prof et l'action placée. Ta première classe **générique**. Tests `WeekTimetableTests`.
- **10b, `TimetableAffordability`** (`Simulation/`) : quels créneaux on peut payer, dans l'ordre, avec l'énergie des profs et le budget partagé. Réutilise ton `TeacherWeek` et ton `SectionBudget`. Tests `TimetableAffordabilityTests`.
- Ensuite (plomberie, Claude, PR à fusionner après ton exercice 10) : l'emploi du temps dans le `GameLoop` et dans les données (`TimetableDefinition`, `Data/Timetables/EmploiDuTemps.asset`), le `LessonDirector` qui joue les créneaux dans l'ordre, et la nouvelle UI en UI Toolkit (`GameHud`, `UI/GameHud.uxml` et `.uss`). `TeacherPlanningPanel` disparaît : retire son composant de l'objet GameLoop (il apparaîtra en « Missing Script »).

Filtre le Test Runner sur la catégorie `Exercice10`. Branche `exercice-10`, puis PR.

## Exercice 11 : le bilan de la semaine

Retour de Mathis : le jeu manque de feedback (argent dépensé, élèves qui gagnent en motivation…). Le joueur doit **voir** que ses choix agissent.

- **11, `WeekSummary`** (`Simulation/`) : à partir des `StudentWeekReport` de la semaine, du budget avant / après et des cours joués / sautés, calculer les moyennes, compter les élèves qui progressent ou baissent, trouver celui qui a le plus progressé, et formater un écart (« +3 », « -2 »). Tests `WeekSummaryTests`.
- Ensuite (plomberie, Claude, PR à fusionner après ton exercice 11) : `GameLoop.LastSummary`, nombres flottants au-dessus des élèves (`FeedbackDirector`, à ajouter sur l'objet GameLoop), « -120 € » qui s'échappe du budget, compteur qui défile, bandeau de fin de semaine (`GameHud`).

Rappel : un test rouge, on corrige le **code**, jamais le test. Si un test te semble faux, dis-le-moi plutôt.

Filtre le Test Runner sur la catégorie `Exercice11`. Branche `exercice-11`, puis PR.

## Exercice 12 : le personnage sous la souris

Retour de Mathis : voir la fiche d'un élève ou d'un prof (motivation, niveaux…) en passant la souris dessus.

- **12, `HoverPicker`** (`UI/`) : parmi des positions, trouver la plus proche du curseur dans un rayon donné. Une boucle `for`, deux variables locales, et l'astuce des distances au carré. Tests `HoverPickerTests`.
- Ensuite (plomberie, Claude, PR à fusionner après ton exercice 12) : la fiche qui suit la souris (`CharacterInspector`, à ajouter sur l'objet GameLoop).

Filtre le Test Runner sur la catégorie `Exercice12`. Branche `exercice-12`, puis PR.

## Exercice 13 : la lassitude

Constat : la même action chaque semaine est toujours le meilleur plan, donc le joueur n'a pas de vrai choix. Avec la lassitude, une action répétée rapporte moins, et une action qu'on laisse reposer récupère.

- **13, `ActionFatigue<TAction>`** (`Simulation/`) : un `Dictionary` de lassitude par action, `Use` (efficacité puis +1), `EfficiencyOf` (lecture seule), `EndWeek` (récupération des actions non utilisées). Tests `ActionFatigueTests`.
- Ensuite (plomberie, Claude, PR à fusionner après ton exercice 13) : l'efficacité appliquée aux effets des actions dans le `GameLoop`, et affichée sur les boutons de l'agenda.

Filtre le Test Runner sur la catégorie `Exercice13`. Branche `exercice-13`, puis PR.
