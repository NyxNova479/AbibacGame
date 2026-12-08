using System;
using System.Collections.Generic;
using AbibacGame.Core;
using AbibacGame.Simulation;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbibacGame.UI
{
    /// <summary>
    /// L'interface de jeu, en UI Toolkit : barre du haut (date, budget, semaine suivante), emploi du temps
    /// à gauche (un créneau par ligne, un bouton par action du prof), énergie des profs à droite.
    /// La mise en page est dans UI/GameHud.uxml, le style dans UI/GameHud.uss (proches du HTML et du CSS) ;
    /// ce script ne fait que remplir et relier.
    ///
    /// Le UIDocument est créé par code. Sans PanelSettings fourni, on en crée un à la volée, sans thème :
    /// c'est pour ça que le USS stylise lui-même les boutons et qu'on donne une police au panneau.
    /// À placer sur le même GameObject que le GameLoop (le menu Abibac > Créer la classe d'exemple branche
    /// la mise en page et le style).
    ///
    /// Le HUD publie aussi la zone d'écran laissée libre pour la salle (<see cref="RoomViewport"/>), que
    /// ClassroomView utilise pour cadrer la caméra, et un calque (<see cref="WorldLayer"/>) où BarkDirector
    /// pose les bulles de dialogue.
    /// </summary>
    [RequireComponent(typeof(GameLoop))]
    public sealed class GameHud : MonoBehaviour
    {
        [SerializeField] private VisualTreeAsset _layout;
        [SerializeField] private StyleSheet _style;
        [Tooltip("Facultatif : un Panel Settings créé dans le Project (Create > UI Toolkit > Panel Settings Asset).")]
        [SerializeField] private PanelSettings _panelSettings;

        private readonly List<VisualElement> _slotRows = new List<VisualElement>();
        private readonly List<List<Button>> _slotButtons = new List<List<Button>>();
        private readonly List<Label> _slotWarnings = new List<Label>();
        private readonly List<Label> _teacherLines = new List<Label>();

        private GameLoop _gameLoop;
        private LessonDirector _lessons;
        private Label _date;
        private Label _budget;
        private Label _weekCost;
        private Button _nextWeek;
        private Button _nextTerm;
        private int _highlightedSlot = -1;
        private VisualElement _root;
        private VisualElement _roomArea;

        /// <summary>
        /// Zone libre pour la salle, en coordonnées de viewport (0 à 1, origine en BAS à gauche comme Camera.rect).
        /// Tout l'écran tant que la mise en page n'est pas calculée.
        /// </summary>
        public Rect RoomViewport { get; private set; } = new Rect(0f, 0f, 1f, 1f);

        /// <summary>Levé quand la zone libre change (premier calcul de la mise en page, redimensionnement).</summary>
        public event Action<Rect> RoomViewportChanged;

        /// <summary>Calque plein écran sous les cartes, pour les éléments posés sur la salle (bulles). Null avant Start.</summary>
        public VisualElement WorldLayer { get; private set; }

        private void Awake()
        {
            _gameLoop = GetComponent<GameLoop>();
            _lessons = GetComponent<LessonDirector>();
        }

        private void Start()
        {
            if (_layout == null)
            {
                Debug.LogWarning("GameHud : pas de mise en page (UI/GameHud.uxml). Relance Abibac > Créer la classe d'exemple.", this);
                enabled = false;
                return;
            }

            var document = gameObject.AddComponent<UIDocument>();
            document.panelSettings = _panelSettings != null ? _panelSettings : CreatePanelSettings();
            document.visualTreeAsset = _layout;

            VisualElement root = document.rootVisualElement;
            if (_style != null)
            {
                root.styleSheets.Add(_style);
            }

            // Police explicite : sans thème, le panneau n'en a pas.
            root.style.unityFontDefinition = FontDefinition.FromFont(Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));
            root.pickingMode = PickingMode.Ignore; // les clics hors des cartes passent à la scène

            _root = root;
            WorldLayer = root.Q<VisualElement>("world");
            _roomArea = root.Q<VisualElement>("room-area");
            _roomArea.RegisterCallback<GeometryChangedEvent>(_ => UpdateRoomViewport());

            _date = root.Q<Label>("date");
            _budget = root.Q<Label>("budget");
            _weekCost = root.Q<Label>("week-cost");
            _nextWeek = root.Q<Button>("next-week");
            _nextTerm = root.Q<Button>("next-term");
            _nextWeek.clicked += _gameLoop.NextWeek;
            _nextTerm.clicked += () => _gameLoop.NextWeeks(_gameLoop.WeeksPerTerm);

            BuildSlots(root.Q<VisualElement>("slots"));
            BuildTeachers(root.Q<VisualElement>("teacher-list"));

            _gameLoop.PlanningChanged += Refresh;
            _gameLoop.WeekSimulated += HandleWeekSimulated;
            _gameLoop.GameEnded += HandleGameEnded;
            Refresh();
        }

        private void OnDestroy()
        {
            if (_gameLoop == null)
            {
                return;
            }

            _gameLoop.PlanningChanged -= Refresh;
            _gameLoop.WeekSimulated -= HandleWeekSimulated;
            _gameLoop.GameEnded -= HandleGameEnded;
        }

        // Le créneau joué à l'écran change en continu : on le suit chaque frame (simple changement de classe USS).
        private void Update()
        {
            int playing = _lessons != null ? _lessons.CurrentSlot : -1;
            if (playing == _highlightedSlot)
            {
                return;
            }

            if (_highlightedSlot >= 0 && _highlightedSlot < _slotRows.Count)
            {
                _slotRows[_highlightedSlot].RemoveFromClassList("playing");
            }

            if (playing >= 0 && playing < _slotRows.Count)
            {
                _slotRows[playing].AddToClassList("playing");
            }

            _highlightedSlot = playing;
        }

        // Rectangle de la zone libre (coordonnées du panneau, origine en HAUT à gauche) → viewport caméra
        // (fractions de l'écran, origine en BAS à gauche) : on divise par la taille du panneau et on retourne y.
        private void UpdateRoomViewport()
        {
            Rect area = _roomArea.worldBound;
            Rect panel = _root.worldBound;
            if (panel.width <= 0f || panel.height <= 0f || area.width <= 0f || area.height <= 0f)
            {
                return;
            }

            float width = area.width / panel.width;
            float height = area.height / panel.height;
            float x = (area.xMin - panel.xMin) / panel.width;
            float yFromTop = (area.yMin - panel.yMin) / panel.height;
            RoomViewport = new Rect(x, 1f - yFromTop - height, width, height);
            RoomViewportChanged?.Invoke(RoomViewport);
        }

        private void HandleWeekSimulated(IReadOnlyList<StudentWeekReport> reports) => Refresh();

        private void HandleGameEnded(GameOutcome outcome) => Refresh();

        private void BuildSlots(VisualElement container)
        {
            WeekTimetable<TeacherActionDefinition> timetable = _gameLoop.Timetable;
            for (int slot = 0; slot < timetable.SlotCount; slot++)
            {
                TeacherDefinition teacher = _gameLoop.SlotTeacher(slot);
                var row = new VisualElement();
                row.AddToClassList("slot");

                var title = new Label($"{_gameLoop.SlotLabel(slot)} · {teacher.DisplayName}");
                title.AddToClassList("slot-title");
                row.Add(title);

                var actionsRow = new VisualElement();
                actionsRow.AddToClassList("slot-actions");
                var buttons = new List<Button>();
                int slotIndex = slot; // copie locale : chaque lambda doit garder SON créneau
                foreach (TeacherActionDefinition action in teacher.Actions)
                {
                    if (action == null)
                    {
                        continue;
                    }

                    var button = new Button(() => ToggleAction(slotIndex, action))
                    {
                        text = $"{action.DisplayName} ({action.EnergyCost}⚡ {action.EuroCost}€)",
                        tooltip = action.Description,
                        userData = action,
                    };
                    buttons.Add(button);
                    actionsRow.Add(button);
                }

                row.Add(actionsRow);

                var warning = new Label("Pas assez d'énergie ou d'argent : ce cours sera sauté.");
                warning.AddToClassList("warning");
                row.Add(warning);

                container.Add(row);
                _slotRows.Add(row);
                _slotButtons.Add(buttons);
                _slotWarnings.Add(warning);
            }
        }

        private void BuildTeachers(VisualElement container)
        {
            foreach (TeacherDefinition teacher in _gameLoop.Teachers)
            {
                var line = new Label();
                line.AddToClassList("teacher-line");
                container.Add(line);
                _teacherLines.Add(line);
            }
        }

        // Un clic choisit l'action du créneau ; un second clic sur la même la retire.
        private void ToggleAction(int slot, TeacherActionDefinition action)
        {
            if (_gameLoop.Timetable.ActionAt(slot) == action)
            {
                _gameLoop.ClearSlot(slot);
            }
            else
            {
                _gameLoop.TryAssign(slot, action);
            }
        }

        private void Refresh()
        {
            GameClock clock = _gameLoop.Clock;
            _date.text = clock.IsCycleOver ? "Cycle terminé" : $"{clock.Year} · trimestre {clock.Term} · semaine {clock.Week}";
            _budget.text = $"Budget : {_gameLoop.Budget.Euros} €";

            bool canPlay = !_gameLoop.IsGameOver && !clock.IsCycleOver;
            _nextWeek.SetEnabled(canPlay);
            _nextTerm.SetEnabled(canPlay);

            bool[] affordable = _gameLoop.PreviewAffordability();
            for (int slot = 0; slot < _slotRows.Count; slot++)
            {
                TeacherActionDefinition chosen = _gameLoop.Timetable.ActionAt(slot);
                foreach (Button button in _slotButtons[slot])
                {
                    button.EnableInClassList("selected", ReferenceEquals(button.userData, chosen));
                    button.SetEnabled(canPlay);
                }

                _slotWarnings[slot].style.display = chosen != null && !affordable[slot] ? DisplayStyle.Flex : DisplayStyle.None;
            }

            for (int t = 0; t < _teacherLines.Count; t++)
            {
                TeacherDefinition teacher = _gameLoop.Teachers[t];
                _teacherLines[t].text =
                    $"{teacher.DisplayName} : énergie {_gameLoop.RemainingEnergy(t)} / {teacher.EnergyPerWeek}";
            }

            _weekCost.text = $"Cette semaine : {_gameLoop.PlannedEuros()} € d'actions (+ frais de fonctionnement)";
        }

        private static PanelSettings CreatePanelSettings()
        {
            var settings = ScriptableObject.CreateInstance<PanelSettings>();
            settings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            settings.referenceResolution = new Vector2Int(1920, 1080);
            settings.match = 0.5f;
            return settings;
        }
    }
}
