using System.Collections.Generic;
using AbibacGame.Core;
using UnityEditor;
using UnityEngine;

namespace AbibacGame.Editor
{
    /// <summary>
    /// Menu « Abibac > Créer la classe d'exemple » : crée 6 assets StudentDefinition aux profils variés
    /// dans Assets/_Project/Data/Students, et les branche sur le GameLoop sélectionné s'il y en a un.
    /// Un asset qui existe déjà n'est PAS écrasé : tes réglages faits à la main sont conservés.
    ///
    /// À lire pour apprendre : SerializedObject permet d'écrire dans des champs [SerializeField] private
    /// depuis l'éditeur, exactement comme le fait l'Inspector (avec Undo et sauvegarde).
    /// </summary>
    public static class SampleClassCreator
    {
        private const string DataFolder = "Assets/_Project/Data";
        private const string StudentsFolder = DataFolder + "/Students";
        private const string TeachersFolder = DataFolder + "/Teachers";
        private const string SpritesFolder = "Assets/_Project/Art/Sprites";
        private const string UiFolder = "Assets/_Project/UI";

        private static readonly Profile[] Profiles =
        {
            //          nom       motiv comp  auto  appart énergie stress all.  hist. h.all h.hist
            new Profile("Lena",   70f,  65f,  60f,  70f,   80f,    35f,   13f,  12f,  6f,   5f),
            new Profile("Tom",    40f,  35f,  45f,  60f,   70f,    20f,   8f,   9f,   3f,   3f),
            new Profile("Ines",   60f,  70f,  50f,  40f,   60f,    65f,   14f,  15f,  8f,   8f),
            new Profile("Jonas",  55f,  50f,  70f,  55f,   90f,    25f,   11f,  10f,  5f,   4f),
            new Profile("Chloe",  30f,  30f,  35f,  30f,   40f,    50f,   7f,   8f,   4f,   4f),
            new Profile("Malik",  50f,  55f,  55f,  75f,   75f,    40f,   10f,  12f,  5f,   6f),
        };

        [MenuItem("Abibac/Créer la classe d'exemple")]
        private static void CreateSampleClass()
        {
            EnsureFolder("Assets/_Project", "Data");
            EnsureFolder(DataFolder, "Students");

            var definitions = new List<StudentDefinition>();
            int createdCount = 0;
            foreach (Profile profile in Profiles)
            {
                string path = $"{StudentsFolder}/{profile.Name}.asset";
                var definition = AssetDatabase.LoadAssetAtPath<StudentDefinition>(path);
                if (definition == null)
                {
                    definition = ScriptableObject.CreateInstance<StudentDefinition>();
                    AssetDatabase.CreateAsset(definition, path);
                    Apply(profile, definition);
                    createdCount++;
                }

                definitions.Add(definition);
            }

            AssignTeacherSprites();
            AssetDatabase.SaveAssets();

            GameLoop gameLoop = Selection.activeGameObject != null ? Selection.activeGameObject.GetComponent<GameLoop>() : null;
            if (gameLoop != null)
            {
                AssignToGameLoop(gameLoop, definitions);
                AssignClassroomSprites(gameLoop.gameObject);
                AssignBarkLibrary(gameLoop.gameObject);
                AssignGameHud(gameLoop.gameObject);
                AssignLifeEvents(gameLoop.gameObject);
            }

            string assignMessage = gameLoop != null
                ? $"branchés sur « {gameLoop.name} »"
                : "aucun GameLoop sélectionné : sélectionne l'objet GameLoop et relance le menu pour les brancher";
            Debug.Log($"Classe d'exemple : {createdCount} asset(s) créé(s) dans {StudentsFolder}, {assignMessage}.");
        }

        private static void Apply(Profile profile, StudentDefinition definition)
        {
            var serialized = new SerializedObject(definition);
            SetString(serialized, "_displayName", profile.Name);
            SetFloat(serialized, "_motivation", profile.Motivation);
            SetFloat(serialized, "_competence", profile.Competence);
            SetFloat(serialized, "_autonomy", profile.Autonomy);
            SetFloat(serialized, "_belonging", profile.Belonging);
            SetFloat(serialized, "_energy", profile.Energy);
            SetFloat(serialized, "_stress", profile.Stress);
            SetFloat(serialized, "_germanLevel", profile.GermanLevel);
            SetFloat(serialized, "_historyLevel", profile.HistoryLevel);
            SetFloat(serialized, "_germanHours", profile.GermanHours);
            SetFloat(serialized, "_historyHours", profile.HistoryHours);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AssignToGameLoop(GameLoop gameLoop, IReadOnlyList<StudentDefinition> definitions)
        {
            var serialized = new SerializedObject(gameLoop);
            SetList(FindOrThrow(serialized, "_students"), definitions);
            // Les profs ne sont pas créés par ce menu (assets versionnés dans Data/Teachers) : on branche ceux qui existent.
            SetList(FindOrThrow(serialized, "_teachers"), LoadTeachers());
            FindOrThrow(serialized, "_timetable").objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<TimetableDefinition>(DataFolder + "/Timetables/EmploiDuTemps.asset");
            SetList(FindOrThrow(serialized, "_goals"), LoadAll<GoalDefinition>(DataFolder + "/Goals"));

            serialized.ApplyModifiedProperties(); // avec Undo : Ctrl+Z annule le branchement
        }

        // Convention de nommage : l'asset de prof « Piou » utilise le sprite « TeacherPiou ».
        // Un sprite déjà choisi à la main n'est pas remplacé.
        private static void AssignTeacherSprites()
        {
            foreach (TeacherDefinition teacher in LoadTeachers())
            {
                var serialized = new SerializedObject(teacher);
                SerializedProperty sprite = FindOrThrow(serialized, "_sprite");
                if (sprite.objectReferenceValue == null)
                {
                    sprite.objectReferenceValue = LoadSprite("Teacher" + teacher.name);
                    serialized.ApplyModifiedPropertiesWithoutUndo();
                }
            }
        }

        // Branche les sprites d'Art/Sprites sur la ClassroomView de l'objet sélectionné, si elle existe.
        private static void AssignClassroomSprites(GameObject target)
        {
            var view = target.GetComponent<AbibacGame.UI.ClassroomView>();
            if (view == null)
            {
                return;
            }

            var serialized = new SerializedObject(view);
            FindOrThrow(serialized, "_studentSprite").objectReferenceValue = LoadSprite("Student");
            SetList(FindOrThrow(serialized, "_studentSprites"),
                new[] { LoadSprite("Student1"), LoadSprite("Student2"), LoadSprite("Student3"), LoadSprite("Student4") });
            FindOrThrow(serialized, "_deskSprite").objectReferenceValue = LoadSprite("Desk");
            FindOrThrow(serialized, "_teacherDeskSprite").objectReferenceValue = LoadSprite("TeacherDesk");
            FindOrThrow(serialized, "_boardSprite").objectReferenceValue = LoadSprite("Board");
            FindOrThrow(serialized, "_doorSprite").objectReferenceValue = LoadSprite("Door");
            FindOrThrow(serialized, "_wallSprite").objectReferenceValue = LoadSprite("WallTile");
            FindOrThrow(serialized, "_corridorSprite").objectReferenceValue = LoadSprite("CorridorFloor");
            FindOrThrow(serialized, "_windowSprite").objectReferenceValue = LoadSprite("Window");
            FindOrThrow(serialized, "_clockSprite").objectReferenceValue = LoadSprite("Clock");
            FindOrThrow(serialized, "_plantSprite").objectReferenceValue = LoadSprite("Plant");
            FindOrThrow(serialized, "_lockerSprite").objectReferenceValue = LoadSprite("Locker");
            FindOrThrow(serialized, "_historyRoom._floor").objectReferenceValue = LoadSprite("FloorHistory");
            FindOrThrow(serialized, "_historyRoom._poster").objectReferenceValue = LoadSprite("PosterHistory");
            FindOrThrow(serialized, "_literatureRoom._floor").objectReferenceValue = LoadSprite("FloorLiterature");
            FindOrThrow(serialized, "_literatureRoom._poster").objectReferenceValue = LoadSprite("PosterLiterature");
            serialized.ApplyModifiedProperties();
        }

        // Branche la bibliothèque de répliques sur le BarkDirector de l'objet sélectionné, s'il existe.
        private static void AssignBarkLibrary(GameObject target)
        {
            var barks = target.GetComponent<AbibacGame.UI.BarkDirector>();
            if (barks == null)
            {
                return;
            }

            var serialized = new SerializedObject(barks);
            FindOrThrow(serialized, "_library").objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<AbibacGame.UI.BarkLibrary>(DataFolder + "/Barks/Repliques.asset");
            serialized.ApplyModifiedProperties();
        }

        // Branche la mise en page UXML et la feuille de style USS sur le GameHud de l'objet sélectionné, s'il existe.
        private static void AssignGameHud(GameObject target)
        {
            var hud = target.GetComponent<AbibacGame.UI.GameHud>();
            if (hud == null)
            {
                return;
            }

            var serialized = new SerializedObject(hud);
            FindOrThrow(serialized, "_layout").objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<UnityEngine.UIElements.VisualTreeAsset>(UiFolder + "/GameHud.uxml");
            FindOrThrow(serialized, "_style").objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<UnityEngine.UIElements.StyleSheet>(UiFolder + "/GameHud.uss");
            serialized.ApplyModifiedProperties();
        }

        // Étape 7 : ajoute LifeEventPanel et GermanQuizPanel à côté du GameHud s'ils manquent, et leur donne leurs données.
        private static void AssignLifeEvents(GameObject target)
        {
            if (target.GetComponent<AbibacGame.UI.GameHud>() == null)
            {
                return;
            }

            var panel = target.GetComponent<AbibacGame.UI.LifeEventPanel>();
            if (panel == null)
            {
                panel = Undo.AddComponent<AbibacGame.UI.LifeEventPanel>(target);
            }

            var serialized = new SerializedObject(panel);
            SetList(FindOrThrow(serialized, "_events"), LoadAll<LifeEventDefinition>(DataFolder + "/Events"));
            serialized.ApplyModifiedProperties();

            // Mini-exercice d'allemand : même principe, avec la banque de questions de Data/Quiz.
            var quiz = target.GetComponent<AbibacGame.UI.GermanQuizPanel>();
            if (quiz == null)
            {
                quiz = Undo.AddComponent<AbibacGame.UI.GermanQuizPanel>(target);
            }

            var quizSerialized = new SerializedObject(quiz);
            FindOrThrow(quizSerialized, "_quiz").objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<GermanQuizDefinition>(DataFolder + "/Quiz/QuestionsAllemand.asset");
            quizSerialized.ApplyModifiedProperties();

            // Bruitages (fabriqués par le code, rien à brancher).
            if (target.GetComponent<AbibacGame.UI.SoundDirector>() == null)
            {
                Undo.AddComponent<AbibacGame.UI.SoundDirector>(target);
            }
        }

        // Tous les assets d'un type dans un dossier (vide si le dossier n'existe pas).
        private static List<T> LoadAll<T>(string folder) where T : Object
        {
            var assets = new List<T>();
            if (!AssetDatabase.IsValidFolder(folder))
            {
                return assets;
            }

            foreach (string guid in AssetDatabase.FindAssets("t:" + typeof(T).Name, new[] { folder }))
            {
                assets.Add(AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)));
            }

            return assets;
        }

        private static Sprite LoadSprite(string name) =>
            AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesFolder}/{name}.png");

        private static List<TeacherDefinition> LoadTeachers()
        {
            var teachers = new List<TeacherDefinition>();
            if (!AssetDatabase.IsValidFolder(TeachersFolder))
            {
                return teachers;
            }

            foreach (string guid in AssetDatabase.FindAssets("t:TeacherDefinition", new[] { TeachersFolder }))
            {
                teachers.Add(AssetDatabase.LoadAssetAtPath<TeacherDefinition>(AssetDatabase.GUIDToAssetPath(guid)));
            }

            return teachers;
        }

        private static void SetList<T>(SerializedProperty list, IReadOnlyList<T> items) where T : Object
        {
            list.arraySize = items.Count;
            for (int i = 0; i < items.Count; i++)
            {
                list.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
            }
        }

        private static void SetFloat(SerializedObject serialized, string field, float value) =>
            FindOrThrow(serialized, field).floatValue = value;

        private static void SetString(SerializedObject serialized, string field, string value) =>
            FindOrThrow(serialized, field).stringValue = value;

        // Si un champ est renommé dans StudentDefinition, on veut une erreur claire plutôt qu'un asset à moitié rempli.
        private static SerializedProperty FindOrThrow(SerializedObject serialized, string field)
        {
            SerializedProperty property = serialized.FindProperty(field);
            if (property == null)
            {
                throw new System.InvalidOperationException(
                    $"Champ « {field} » introuvable sur {serialized.targetObject.GetType().Name}. A-t-il été renommé ?");
            }

            return property;
        }

        private static void EnsureFolder(string parent, string name)
        {
            if (!AssetDatabase.IsValidFolder($"{parent}/{name}"))
            {
                AssetDatabase.CreateFolder(parent, name);
            }
        }

        private readonly struct Profile
        {
            public Profile(string name, float motivation, float competence, float autonomy, float belonging,
                float energy, float stress, float germanLevel, float historyLevel, float germanHours, float historyHours)
            {
                Name = name;
                Motivation = motivation;
                Competence = competence;
                Autonomy = autonomy;
                Belonging = belonging;
                Energy = energy;
                Stress = stress;
                GermanLevel = germanLevel;
                HistoryLevel = historyLevel;
                GermanHours = germanHours;
                HistoryHours = historyHours;
            }

            public string Name { get; }
            public float Motivation { get; }
            public float Competence { get; }
            public float Autonomy { get; }
            public float Belonging { get; }
            public float Energy { get; }
            public float Stress { get; }
            public float GermanLevel { get; }
            public float HistoryLevel { get; }
            public float GermanHours { get; }
            public float HistoryHours { get; }
        }
    }
}
