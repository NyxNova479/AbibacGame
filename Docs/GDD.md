# Abibac — Mini GDD v0.1

5 décembre 2026 · Mathis

> Version de travail : https://claude.ai/artifact/BDYS49TZGh8uiMMSCAmHmS (Claude Doc). Ce fichier en est l'instantané versionné.

## Pitch et piliers

Un jeu de gestion systémique au tour par semaine : le joueur répartit le temps et l'énergie de trois profs pour qu'une classe Abibac garde l'envie de travailler jusqu'à l'Abitur. Chaque élève est un petit système de besoins qui réagit aux cours, aux autres élèves et à sa vie hors du lycée. On ne peut pas aider tout le monde chaque semaine : tout le jeu est dans ces arbitrages. Le tout se joue dans une vue top-down de la salle de classe, en pixel art très basique, sur un ton tendre et léger.

**Décidé :** le joueur incarne un coordinateur de la section Abibac, une sorte de « directeur pédagogique » invisible qui décide où vont les efforts des profs.

Piliers de design :

1. **Des élèves vivants, pas des jauges.** Les variables s'influencent entre elles et entre élèves ; les histoires émergent du système.
2. **Choisir, c'est renoncer.** Le temps des profs est limité ; chaque semaine, quelqu'un passe après.
3. **L'allemand sert à jouer.** Comprendre l'allemand rend les actions plus efficaces, sans jamais bloquer la progression.
4. **Équilibrable sans recompiler.** Toutes les valeurs, courbes et événements vivent dans des ScriptableObjects.

## Boucle de jeu

Un tour = une semaine de cours. Trois boucles s'emboîtent : la semaine (décider), le trimestre (mesurer), le cycle Seconde–Terminale (viser l'Abitur).

**Boucle courte : la semaine**

1. **Lire la classe.** Cartes élèves avec signaux visibles (fatigue, absences, notes, humeur) ; les vraies valeurs restent partiellement cachées.
2. **Planifier.** Placer les actions de chaque prof dans ses créneaux, dans la limite de son énergie hebdomadaire.
3. **Faire cours.** Mini-exercice d'allemand facultatif : bien réussi, il amplifie l'effet de l'action.
4. **Simuler.** Les règles mettent à jour chaque élève, puis la contagion entre élèves s'applique.
5. **Événements.** Un ou deux événements de vie (dispute, match, job d'été, deuil, coup de cœur) avec un choix.
6. **Bilan.** Résumé de ce qui a bougé et pourquoi.

**Boucle moyenne : le trimestre (~12 semaines).** Examen blanc, conseil de classe, bulletins. Le joueur débloque une nouvelle action ou un projet (échange avec des correspondants, sortie, théâtre).

**Boucle longue : le cycle.** **Décidé :** une partie couvre la Seconde, la Première et la Terminale (9 trimestres), avec l'Abitur comme finale.

**Moteur économique : l'investissement en cascade.** Transposition du Game Dev Simulator vu en cours : le joueur ne touche jamais les élèves directement, il investit dans les profs, qui réinvestissent à leur tour.

```mermaid
flowchart LR
    J["Joueur<br/>budget de la section<br/>heures à répartir"] --> P["Profs<br/>énergie + budget reçu<br/>cours et projets"]
    P --> R["Renforts<br/>assistant de langue<br/>élève tuteur, voyage"]
    R --> E["Élèves<br/>besoins, motivation<br/>niveaux et stress"]
    P -- cours directs --> E
    E --> Res["Résultats<br/>examens blancs<br/>Abitur"]
    Res -- "subventions et réputation : nouveau budget" --> J
```

- **Le joueur** reçoit chaque trimestre un budget de section (euros) et des heures de coordination. Il les répartit entre les trois profs, comme l'argent donné au dev.
- **Chaque prof** dépense ce qu'il reçoit selon son style : du temps de cours, ou des renforts qui améliorent une partie précise de la préparation, comme l'artiste embauché par le dev.
- **Les renforts** : assistant de langue (oral), élève tuteur (appartenance, niveau), manuels et œuvres (écrit), voyage ou échange avec des correspondants (motivation forte, coût élevé).
- **Le retour** : de bons examens blancs amènent subventions et réputation, donc plus de budget le trimestre suivant. C'est la boucle de croissance du jeu.

**Hypothèse :** on garde l'idée de « confier » plutôt que « commander » : un prof mal soutenu ou épuisé investit mal, comme un dev sous-payé.

## Élèves : besoins et motivation

La motivation de chaque élève découle de trois besoins (compétence, autonomie, appartenance), freinée par la fatigue et le stress. **Hypothèse :** on s'appuie sur la théorie de l'autodétermination (Deci et Ryan), simple à expliquer et riche en interactions.

```mermaid
flowchart TD
    C[Compétence perçue] --> M
    A[Autonomie] --> M
    B[Appartenance] --> M
    En[Énergie] -- "si basse : −" --> M
    S[Stress] -- en cloche --> M
    M((Motivation)) --> T[Travail effectif]
    En -- "× énergie" --> T
    T --> N[Niveaux allemand et histoire]
    AP[Actions des profs] -- "× relation" --> N
    AE[Autres élèves] -- contagion --> M
    AE -- contagion --> S
    N -- "progrès → compétence" --> C
```

La boucle progrès → compétence est le cœur du jeu : les progrès nourrissent la compétence perçue, donc la motivation, donc le travail. Elle tourne aussi à l'envers quand un élève décroche.

| Variable | Échelle | Ce qui la fait monter | Ce qui la fait baisser |
| --- | --- | --- | --- |
| Motivation | 0–100 | Les trois besoins satisfaits | Fatigue, stress trop haut, échecs répétés |
| Compétence perçue | 0–100 | Progrès visibles, bonnes notes | Mauvaises notes, cours trop difficile |
| Autonomie | 0–100 | Projets, choix laissés à l'élève | Cours très dirigés, surveillance |
| Appartenance | 0–100 | Amis dans la classe, lien avec un prof | Conflits, isolement |
| Énergie | 0–100 | Week-ends, vacances | Charge de travail, vie extérieure |
| Stress | 0–100 | Examens, retards accumulés | Réussites, soutien, repos |
| Niveau d'allemand | 0–20 | Travail en cours et à la maison | Peu de pratique |
| Niveau d'histoire | 0–20 | Travail en cours et à la maison | Peu de pratique |
| Relation avec chaque prof | -100 à 100 | Entretiens, réussites partagées | Remarques mal reçues |

Règles systémiques clés :

- **Travail effectif** = temps de travail × motivation × énergie. C'est lui qui fait monter les niveaux.
- **Boucle vertueuse :** progrès → compétence perçue → motivation → plus de travail. Elle marche aussi à l'envers, c'est le décrochage.
- **Stress en cloche :** un stress modéré booste le travail, un stress élevé l'effondre. La courbe est une `AnimationCurve` dans un ScriptableObject.
- **Relation = multiplicateur :** une action d'un prof agit plus fort sur un élève qui l'apprécie.
- **Contagion :** la motivation et le stress se propagent entre amis, pondérés par la force du lien.
- **Traits :** chaque élève a 2 ou 3 traits (perfectionniste, timide, sportif, bilingue de naissance…) qui modifient ces règles.

## Profs : rôles et leviers

Chaque prof a une énergie hebdomadaire (ex. 10 points) et un style qui rend certaines actions plus efficaces. Le joueur ne joue pas les profs à leur place : il oriente leur temps. **À affiner :** les styles reprennent ce que Mathis a dit d'eux ; leviers et contenus seront affinés avec la liste des œuvres étudiées avec chacun.

| Prof | Matière | Style | Leviers (coût en énergie) |
| --- | --- | --- | --- |
| Mme Piou | Histoire-géo en allemand | Structurée, exigeante sur la méthode | Cours magistral (2) : +histoire · Atelier méthode Abitur (3) : +compétence, −stress · Exposé en groupe (3) : +autonomie, +appartenance · Sortie lieu de mémoire (6, 1 par trimestre) : forte motivation |
| Mme Riehm | Littérature allemande | Littérature à dimension historique | Lecture d'œuvre (2) : +allemand · Débat ou théâtre (4) : +confiance, +autonomie · Entretien individuel (2) : +relation, −stress |
| M. Griek | Littérature allemande | Analyse d'articles récents, aussi prof d'EMC | Analyse d'article de presse (2) : +allemand, +autonomie · Devoir surveillé (3) : +niveau, +stress · Simulation d'oral (3) : prépare l'Abitur · Échange avec des correspondants (6, 1 par an) : forte appartenance |

Leviers transverses : réunion entre profs (partager l'info sur un élève en difficulté), contact avec les parents, ajustement de la charge de devoirs de la classe.

## Apprentissage de l'allemand

L'allemand est un amplificateur : le joueur qui comprend mieux joue mieux, mais un joueur débutant peut toujours finir le jeu. Public visé : les élèves Abibac eux-mêmes (niveau B2–C1), pour réviser en se détendant ; les exercices suivent donc le vrai programme. Trois couches, de la plus légère à la plus engageante :

1. **Immersion.** Les élèves et les profs glissent de l'allemand dans leurs répliques et leurs SMS ; un survol donne la traduction.
2. **Mini-exercice de cours.** Avant une action de cours, un exercice de 20 à 40 secondes lié à son thème (vocabulaire, compléter une citation, remettre une frise dans l'ordre). Le score multiplie l'effet de l'action, par exemple de ×0,8 à ×1,3.
3. **Wortschatz.** Un carnet qui collectionne les mots et notions rencontrés, et que les exercices réutilisent (répétition espacée).

Les contenus (listes de mots, œuvres, thèmes d'histoire) sont des ScriptableObjects dans `Learning/`, pour pouvoir les enrichir sans toucher au code.

**À vérifier :** le contenu exact des épreuves Abibac (format de l'écrit de littérature, oral, histoire-géo en allemand) pour coller aux vrais attendus.

## Réussite et échec

Conditions fixées par Mathis le 6 décembre 2026. La victoire se juge à l'Abitur ; les deux défaites peuvent arriver en cours de partie.

| | Condition | Seuil proposé (hypothèse, réglable) |
| --- | --- | --- |
| Victoire | La majorité des élèves réussissent l'Abitur | Plus de 50 % de la classe de départ |
| Victoire | Les élèves gardent de bons souvenirs de l'Abibac : motivation globale élevée | Motivation moyenne de la classe à la fin ≥ 60 |
| Défaite | Plus d'argent pour le programme | Budget de section à 0 en fin de trimestre |
| Défaite | Trop d'élèves quittent le programme | Plus d'un tiers de la classe a décroché |

Les deux conditions de victoire doivent être remplies ensemble : faire réussir la classe en l'épuisant n'est pas une victoire. Ça empêche la stratégie « bachotage à tout prix » et colle au ton tendre et léger.

- **Score à l'Abitur** par élève = niveaux d'allemand et d'histoire, modulés par le stress et la confiance le jour J, plus un peu d'aléa.
- **Victoire d'excellence**, l'équivalent du GOTY : toute la classe obtient l'Abibac avec mention, avec une motivation moyenne très haute.
- **Décrochage :** un élève dont la motivation reste sous un seuil plusieurs semaines quitte la section. On le voit venir (alerte « DÉCROCHE » déjà en place dans le panneau de debug).
- **Budget :** le budget de section baisse avec les actions et renforts des profs, et remonte avec les subventions liées aux résultats (investissement en cascade). S'il tombe à 0, le programme ferme.
- **Épuisement d'un prof :** si on tire trop sur un prof, il est absent quelques semaines.
- **Épilogue :** une fiche par élève raconte ce qu'il est devenu, pour que même une partie ratée produise une histoire.

## Premier prototype

Le prototype doit répondre à une seule question : choisir chaque semaine qui aider est-il intéressant pendant 12 semaines ? Tout le reste attend.

| Dans le prototype | Plus tard |
| --- | --- |
| 1 trimestre (12 semaines) et un examen blanc final | Cycle complet et Abitur |
| 6 élèves avec 2 traits chacun | Classe complète (~25) |
| Budget de section, 3 profs avec 3 actions et 1 renfort chacun | Projets déblocables, épuisement des profs |
| Motivation, 3 besoins, énergie, stress, 2 niveaux | Relations fines, contagion pondérée |
| 8 événements de vie | Banque d'événements chaînés |
| Vue de classe simple (élèves à leur place), planning, bilan | Direction artistique, scène de classe |
| Mini-exercice : vocabulaire seulement | Frises, citations, Wortschatz |

Côté technique, en suivant le `CLAUDE.md` du dépôt :

- `Simulation/` en C# pur : `Student`, `StudentNeeds`, `WeekSimulator`, `ContagionRule`, testés en EditMode.
- `Data/` en ScriptableObjects : `StudentDefinition`, `TeacherDefinition`, `TeacherActionDefinition`, `LifeEventDefinition`, `SimulationSettings` (courbes et seuils).
- `Core/` : `GameClock` (semaines, trimestres) qui émet des événements C# ; l'UI s'y abonne.
- Un écran de debug avec les valeurs cachées et leurs courbes dans le temps, indispensable pour équilibrer.

## Jeux de référence

Le Game Dev Simulator vu en cours reste la référence principale ; ces jeux publiés résolvent déjà des problèmes qu'on va rencontrer.

| Jeu | Proche de la référence parce que | Ce qu'on lui emprunte |
| --- | --- | --- |
| Game Dev Story (Kairosoft, 2010) | Studio, employés à former et recruter, prix du jeu de l'année | Lisibilité extrême : stats en chiffres qui montent, petites bulles de feedback |
| Game Dev Tycoon (Greenheart Games, 2012) | Même boucle studio, projet et argent, en plus profond | Le projet découpé en composantes (écrit, oral, histoire) que chaque renfort améliore |
| Two Point Campus (2022) | Gestion d'un campus : profs, élèves, cours, budget | Besoins des élèves visibles, profs avec traits et formations, ton léger |
| RimWorld (2018) | Pas de studio, mais des personnages pilotés par besoins, humeur et traits | Le « conteur » qui dose les événements de vie selon l'état de la partie |
| Football Manager | On gère des humains via un staff, avec un résultat final | Moral, entretiens individuels, attributs cachés révélés par des signaux |
| Les Sims | Simulation de vie basée sur des besoins | Les jauges de besoins comme langage visuel compris de tous |

## Décisions et points ouverts

Décisions prises avec Mathis le 5 décembre 2026 :

| Sujet | Décision |
| --- | --- |
| Rôle du joueur | Coordinateur invisible de la section |
| Vue | La salle de classe, en top-down, pixel art très basique |
| Public | Élèves Abibac (B2–C1), pour réviser en se détendant |
| Durée d'une partie | De la Seconde à la Terminale (9 trimestres) |
| Ton | Tendre et léger |
| Mme Riehm et M. Griek | Riehm : littérature à dimension historique · Griek : articles récents, aussi prof d'EMC |
| Contenu détaillé (œuvres, vécu de Mathis) | Ajouté plus tard comme « flavor text », sans bloquer le prototype |
| Victoire et défaite | Victoire : majorité de réussite à l'Abitur ET motivation globale élevée · Défaite : plus d'argent OU trop de décrochages |

Points ouverts :

- [ ] **Profs réels.** En France, le nom et la vie privée sont protégés (article 9 du Code civil). Tant que le jeu reste perso, le risque est faible ; avant toute diffusion, il faut l'accord écrit des trois profs, ou des noms et personnages inspirés mais fictifs. À vérifier auprès de Rubika ou d'un juriste, ceci n'est pas un avis juridique.
- [ ] **Œuvres étudiées.** Liste par prof, pour nourrir les leviers et les mini-exercices.
- [ ] **Expérience d'élève Abibac de Mathis.** À intégrer : moments marquants, événements de vie, ce qui motivait ou démotivait la classe.
