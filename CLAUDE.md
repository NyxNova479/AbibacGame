# CLAUDE.md — AbibacGame

Instructions pour Claude (et tout contributeur) travaillant sur ce dépôt.

## Langue

- Échanges, commits, PR et documentation : **français**.
- Code (noms de classes, méthodes, variables) : **anglais**. Commentaires : français ou anglais, au choix, mais cohérent dans un fichier.

## Projet

Jeu systémique « jeu de la vie » sur une classe Abibac, Unity **6** (6000.x LTS), C#. Le joueur aide les profs (Mme Piou — histoire ; Mme Riehm et M. Griek — littérature allemande) à faire réussir l'Abitur aux élèves. Cœur du jeu : une simulation d'élèves aux variables interdépendantes, pilotée par les données.

## Contraintes de l'environnement

- Claude ne peut **pas** lancer l'éditeur Unity : il n'écrit que du C#, des fichiers texte (YAML Unity, JSON, asmdef) et de la doc.
- Ne pas créer ni modifier à la main des `.unity`, `.prefab` ou `.meta` complexes : laisser Unity les générer. Si un script est ajouté sans `.meta`, Unity le créera à l'ouverture ; ce `.meta` doit alors être commité par Mathis.
- Ne jamais commiter `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `*.csproj`, `*.sln` (voir `.gitignore`).
- Binaires (images, sons, modèles, polices) : suivis par **Git LFS** (voir `.gitattributes`).

## Arborescence

Le projet Unity est à la **racine** du dépôt.

```
Assets/
  _Project/
    Scripts/
      Core/          # boucle de jeu, temps (jours/semaines/trimestres), événements
      Simulation/    # modèle des élèves, stats, règles systémiques (sans dépendance UI)
      Characters/    # profs, élèves, relations
      Learning/      # contenus pédagogiques (vocabulaire, histoire, quiz)
      UI/            # UI Toolkit / uGUI, présentation uniquement
      Editor/        # outils éditeur
    Data/            # ScriptableObjects (définitions d'élèves, profs, événements, réglages)
    Scenes/
    Prefabs/
    Art/
    Audio/
    UI/              # UXML / USS
  Tests/
    EditMode/
    PlayMode/
Packages/
ProjectSettings/
```

Chaque dossier de `Scripts/` a son **Assembly Definition** (`AbibacGame.Core`, `AbibacGame.Simulation`, …). `Simulation` ne dépend ni de `UI` ni de `UnityEngine.UI`, pour rester testable en EditMode.

## Conventions C#

- Namespace racine : `AbibacGame` (+ sous-namespace par dossier : `AbibacGame.Simulation`).
- `PascalCase` pour types, méthodes, propriétés ; `_camelCase` pour champs privés ; `camelCase` pour locaux et paramètres.
- Champs sérialisés : `[SerializeField] private` plutôt que `public`.
- Données de design (valeurs, courbes, événements) dans des **ScriptableObjects**, pas en dur dans le code : le jeu doit pouvoir être équilibré sans recompiler.
- Logique de simulation en **classes C# pures** quand c'est possible ; les `MonoBehaviour` font le lien avec la scène.
- Communication entre systèmes par événements (C# `event`/`Action` ou canaux ScriptableObject), pas par `FindObjectOfType`.
- Une classe publique par fichier, nom du fichier = nom de la classe.

## Tests

- Unity Test Framework (NUnit). Toute règle de simulation non triviale a un test EditMode dans `Assets/Tests/EditMode/`.
- Claude ne peut pas exécuter les tests : il les écrit, Mathis les lance via *Window > General > Test Runner*.

## Git

- Une branche par fonctionnalité, fusion via Pull Request sur `main`.
- Messages de commit courts, à l'impératif, en français (« Ajoute le modèle de motivation des élèves »).
