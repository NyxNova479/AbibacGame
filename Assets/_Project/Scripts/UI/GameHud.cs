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
    ///
    /// Feedback : le budget défile vers sa nouvelle valeur (vert s'il monte, rouge s'il baisse), un « -120 € »
    /// s'en échappe, et un bandeau résume la semaine (WeekSummary, exercice 11).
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
        private readonly List<(Label Cost, TeacherActionDefinition Action)> _costLabels = new List<(Label, TeacherActionDefinition)>();
        private readonly List<Label> _teacherLines = new List<Label>();

        private GameLoop _gameLoop;
        private LessonDirector _lessons;
        private Label _date;
        private Label _budget;
        private Label _weekCost;
        private Button _nextWeek;
        private Button _nextTerm;
        private Button _speedButton;
        private int _speedIndex;
        private int _highlightedSlot = -1;
        private VisualElement _root;
        private VisualElement _roomArea;
        private VisualElement _days;
        private VisualElement _goalList;
        private Label _toast;
        private float _toastTimeLeft;
        private readonly List<(GoalDefinition Goal, Label Text, VisualElement Fill, VisualElement Row)> _goalRows =
            new List<(GoalDefinition, Label, VisualElement, VisualElement)>();
        private Label _banner;
        private float _bannerTimeLeft;
        private float _shownEuros;
        private int _lastEuros;
        private readonly List<(Label Label, float Age, float StartY)> _budgetFloats = new List<(Label, float, float)>();

        [Header("Feedback")]
        [Tooltip("Durée d'affichage du bandeau de bilan de semaine (secondes).")]
        [Min(0.5f)] [SerializeField] private float _bannerDuration = 4f;
        [Tooltip("Durée de vie du « -120 € » qui s'échappe du budget (secondes).")]
        [Min(0.2f)] [SerializeField] private float _budgetFloatDuration = 1.4f;
        [Tooltip("Vitesse minimale du compteur de budget (euros par seconde).")]
        [Min(1f)] [SerializeField] private float _minCountSpeed = 60f;

        [Header("Vitesse")]
        [Tooltip("Vitesses proposées par le bouton (cycle). N'accélère que l'affichage : la simulation est instantanée.")]
        [SerializeField] private float[] _speeds = { 1f, 2f, 3f };

        /// <summary>Vitesse choisie par le joueur (multiplicateur de Time.timeScale hors pause).</summary>
        public float GameSpeed => _speeds != null && _speeds.Length > 0 ? _speeds[_speedIndex] : 1f;

        /// <summary>Levé quand le joueur change de vitesse.</summary>
        public event Action<float> GameSpeedChanged;

        /// <summary>
        /// Zone libre pour la salle, en coordonnées de viewport (0 à 1, origine en BAS à gauche comme Camera.rect).
        /// Tout l'écran tant que la mise en page n'est pas calculée.
        /// </summary>
        public Rect RoomViewport { get; private set; } = new Rect(0f, 0f, 1f, 1f);

        /// <summary>Levé quand la zone libre change (premier calcul de la mise en page, redimensionnement).</summary>
        public event Action<Rect> RoomViewportChanged;

        /// <summary>Racine du panneau (menus, etc.). Null avant Start.</summary>
        public VisualElement Root => _root;

        /// <summary>Levé à la fin de Start, quand la mise en page est chargée (Root et WorldLayer prêts).</summary>
        public event Action Ready;

        /// <summary>Le joueur vient de choisir (vrai) ou de retirer (faux) l'action d'un créneau.</summary>
        public event Action<int, bool> ActionToggled;

        /// <summary>Choix refusé, ou créneau qui ne pourra pas être payé (énergie, argent).</summary>
        public event Action<int> ActionRefused;

        /// <summary>Le vrai budget vient de changer (écart en euros, négatif = dépense).</summary>
        public event Action<int> BudgetChanged;

        /// <summary>Calque plein écran AU-DESSUS des cartes, pour les effets (pièces, coûts flottants). Null avant Start.</summary>
        public VisualElement FxLayer { get; private set; }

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
            // Le conteneur créé à partir de l'UXML prend par défaut la hauteur de son CONTENU, pas celle de l'écran :
            // le voile des menus et la zone de la salle s'arrêtaient sous la carte « Profs ». On l'étire sur tout l'écran.
            root.StretchToParentSize();

            _root = root;
            WorldLayer = root.Q<VisualElement>("world");
            FxLayer = root.Q<VisualElement>("fx") ?? WorldLayer;
            _roomArea = root.Q<VisualElement>("room-area");
            _roomArea.RegisterCallback<GeometryChangedEvent>(_ => UpdateRoomViewport());

            _banner = root.Q<Label>("week-banner");
            _date = root.Q<Label>("date");
            _budget = root.Q<Label>("budget");
            _weekCost = root.Q<Label>("week-cost");
            _nextWeek = root.Q<Button>("next-week");
            _nextTerm = root.Q<Button>("next-term");
            _nextWeek.clicked += HandleNextWeekClicked;
            _nextTerm.clicked += () => _gameLoop.NextWeeks(_gameLoop.WeeksPerTerm);
            _speedButton = root.Q<Button>("speed");
            _speedButton.clicked += CycleSpeed;
            ApplySpeed();

            _shownEuros = _lastEuros = _gameLoop.Budget.Euros;
            _days = root.Q<VisualElement>("days");
            BuildAgenda(_days);
            BuildTeachers(root.Q<VisualElement>("teacher-list"));
            _goalList = root.Q<VisualElement>("goal-list");
            _toast = root.Q<Label>("toast");
            BuildGoals();
            _gameLoop.GoalReached += HandleGoalReached;

            _gameLoop.PlanningChanged += Refresh;
            _gameLoop.WeekSimulated += HandleWeekSimulated;
            _gameLoop.GameEnded += HandleGameEnded;
            if (_lessons != null)
            {
                _lessons.PlaybackChanged += Refresh;
            }

            Refresh();
            Ready?.Invoke();
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f; // ne pas laisser l'éditeur accéléré après Play
            if (_gameLoop == null)
            {
                return;
            }

            _gameLoop.PlanningChanged -= Refresh;
            _gameLoop.WeekSimulated -= HandleWeekSimulated;
            _gameLoop.GameEnded -= HandleGameEnded;
            _gameLoop.GoalReached -= HandleGoalReached;
            if (_lessons != null)
            {
                _lessons.PlaybackChanged -= Refresh;
            }
        }

        // « Semaine suivante » joue d'abord les cours à l'écran (LessonDirector), puis simule.
        // Pendant les cours, le même bouton devient « Passer » : on coupe la mise en scène.
        private void HandleNextWeekClicked()
        {
            if (_lessons == null)
            {
                _gameLoop.NextWeek();
            }
            else if (_lessons.IsPlayingWeek)
            {
                _lessons.SkipWeek();
            }
            else
            {
                _lessons.PlayWeek();
            }
        }

        // Le créneau joué à l'écran change en continu : on le suit chaque frame (simple changement de classe USS).
        private void Update()
        {
            UpdateHighlightedSlot();
            UpdateBudget();
            UpdateBanner();
            UpdateToast();
        }

        /// <summary>Message court en haut de la salle (objectif atteint, événement…), quelques secondes.</summary>
        public void ShowToast(string text, float seconds = 5f)
        {
            if (_toast == null)
            {
                return;
            }

            _toast.text = text;
            _toast.style.display = DisplayStyle.Flex;
            UiJuice.PopIn(_toast);
            _toast.style.opacity = 1f;
            _toastTimeLeft = seconds;
        }

        private void UpdateToast()
        {
            if (_toastTimeLeft <= 0f)
            {
                return;
            }

            _toastTimeLeft -= Time.deltaTime;
            _toast.style.opacity = Mathf.Clamp01(_toastTimeLeft / 0.5f);
            if (_toastTimeLeft <= 0f)
            {
                _toast.style.display = DisplayStyle.None;
            }
        }

        // Objectif atteint : l'agenda est reconstruit avec la nouvelle action, et on le fête.
        private void HandleGoalReached(GoalDefinition goal)
        {
            BuildAgenda(_days);
            var unlocked = new List<string>();
            foreach (UnlockedAction unlock in goal.UnlockedActions)
            {
                if (unlock.Action != null)
                {
                    unlocked.Add(unlock.Action.DisplayName);
                }
            }

            ShowToast(unlocked.Count > 0
                ? $"Objectif atteint : {goal.Title} ! Débloqué : {string.Join(", ", unlocked)}"
                : $"Objectif atteint : {goal.Title} !", 6f);
            Refresh();
        }

        // Une ligne par objectif : titre, puis « Motivation moyenne 58 / 65 · 1 / 3 sem. » et une barre.
        private void BuildGoals()
        {
            if (_goalList == null)
            {
                return;
            }

            _goalList.Clear();
            _goalRows.Clear();
            foreach (GoalDefinition goal in _gameLoop.Goals)
            {
                var row = new VisualElement { tooltip = goal.Description };
                row.AddToClassList("goal");
                var title = new Label(goal.Title);
                title.AddToClassList("goal-title");
                var text = new Label();
                text.AddToClassList("goal-text");
                var bar = new VisualElement();
                bar.AddToClassList("goal-bar");
                var fill = new VisualElement();
                fill.AddToClassList("goal-fill");
                bar.Add(fill);
                row.Add(title);
                row.Add(text);
                row.Add(bar);
                _goalList.Add(row);
                _goalRows.Add((goal, text, fill, row));
            }
        }

        private void RefreshGoals()
        {
            foreach ((GoalDefinition goal, Label text, VisualElement fill, VisualElement row) in _goalRows)
            {
                GoalTracker tracker = _gameLoop.GoalProgress(goal);
                if (tracker == null)
                {
                    continue;
                }

                float value = _gameLoop.MetricValue(goal.Metric);
                string unit = goal.Metric == GoalMetric.Budget ? " €" : "";
                text.text = tracker.IsReached
                    ? "Atteint !"
                    : $"{MetricName(goal.Metric)} {value:0.#}{unit} / {goal.Threshold:0.#}{unit} · {tracker.Streak} / {goal.WeeksRequired} sem.";
                fill.style.width = Length.Percent(tracker.Progress * 100f);
                row.EnableInClassList("reached", tracker.IsReached);
            }
        }

        private static string MetricName(GoalMetric metric) => metric switch
        {
            GoalMetric.AverageMotivation => "Motivation moy.",
            GoalMetric.AverageCompetence => "Compétence moy.",
            GoalMetric.AverageBelonging => "Appartenance moy.",
            GoalMetric.AverageGermanLevel => "Allemand moy.",
            GoalMetric.AverageHistoryLevel => "Histoire moy.",
            GoalMetric.Budget => "Budget",
            _ => metric.ToString(),
        };

        private void UpdateHighlightedSlot()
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
                VisualElement row = _slotRows[playing];
                row.AddToClassList("playing");
                UiJuice.Punch(row, 0.06f);
                // L'argent du cours part du budget vers le créneau qui commence.
                TeacherActionDefinition action = _gameLoop.Timetable.ActionAt(playing);
                if (action != null && action.EuroCost > 0)
                {
                    UiJuice.FlyCoins(FxLayer, _budget.worldBound.center, row.worldBound.center,
                        Mathf.Clamp(action.EuroCost / 20, 1, 6));
                }
            }

            _highlightedSlot = playing;
        }

        // Rectangle de la zone libre (coordonnées du panneau, origine en HAUT à gauche) → viewport caméra
        // (fractions de l'écran, origine en BAS à gauche) : on divise par la taille du panneau et on retourne y.
        private void UpdateRoomViewport()
        {
            Rect area = _roomArea.worldBound;
            Rect panel = _root.panel.visualTree.worldBound; // tout le panneau (= tout l'écran)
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

        private void HandleWeekSimulated(IReadOnlyList<StudentWeekReport> reports)
        {
            Refresh();
            ShowBanner(_gameLoop.LastSummary);
        }

        // Le budget affiché rattrape le vrai budget petit à petit (plus vite si l'écart est grand).
        // Chaque changement du vrai budget fait aussi s'échapper un « +600 € » / « -120 € ».
        private void UpdateBudget()
        {
            int euros = _gameLoop.Budget.Euros;
            if (euros != _lastEuros)
            {
                int difference = euros - _lastEuros;
                SpawnBudgetFloat(difference);
                PlayBudgetJuice(difference);
                BudgetChanged?.Invoke(difference);
                _budget.EnableInClassList("budget-up", euros > _lastEuros);
                _budget.EnableInClassList("budget-down", euros < _lastEuros);
                _lastEuros = euros;
            }

            if (!Mathf.Approximately(_shownEuros, euros))
            {
                float speed = Mathf.Max(Mathf.Abs(euros - _shownEuros) * 3f, _minCountSpeed);
                _shownEuros = Mathf.MoveTowards(_shownEuros, euros, speed * Time.deltaTime);
                if (Mathf.Approximately(_shownEuros, euros))
                {
                    _budget.RemoveFromClassList("budget-up");
                    _budget.RemoveFromClassList("budget-down");
                }
            }

            _budget.text = $"Budget : {Mathf.RoundToInt(_shownEuros)} €";

            // Les « -120 € » descendent doucement sous le budget en s'effaçant.
            for (int i = _budgetFloats.Count - 1; i >= 0; i--)
            {
                (Label label, float age, float startY) = _budgetFloats[i];
                age += Time.deltaTime;
                if (age >= _budgetFloatDuration)
                {
                    label.RemoveFromHierarchy();
                    _budgetFloats.RemoveAt(i);
                    continue;
                }

                label.style.top = startY + age * 30f;
                label.style.opacity = 1f - age / _budgetFloatDuration;
                _budgetFloats[i] = (label, age, startY);
            }
        }

        // Dépense : le budget tremble et des pièces s'en échappent. Gain : des pièces arrivent de la salle.
        private void PlayBudgetJuice(int difference)
        {
            Vector2 budgetCenter = _budget.worldBound.center;
            int coins = Mathf.Clamp(Mathf.Abs(difference) / 40, 2, 10);
            if (difference < 0)
            {
                UiJuice.Punch(_budget, 0.12f);
                UiJuice.Shake(_budget, 7f);
                UiJuice.BurstCoins(FxLayer, budgetCenter, coins);
            }
            else
            {
                UiJuice.FlyCoins(FxLayer, _roomArea.worldBound.center, budgetCenter, coins, () => UiJuice.Punch(_budget, 0.2f));
            }
        }

        private void SpawnBudgetFloat(int difference)
        {
            if (WorldLayer == null)
            {
                return;
            }

            var label = new Label($"{WeekSummary.FormatSigned(difference)} €");
            label.AddToClassList("float-text");
            label.AddToClassList(difference > 0 ? "positive" : "negative");
            label.pickingMode = PickingMode.Ignore;

            // Le calque « world » couvre tout le panneau depuis (0, 0) : les coordonnées du panneau s'y appliquent.
            Rect anchor = _budget.worldBound;
            float startY = anchor.yMax + 30f; // translate -100% : le bas du texte est 30 px sous le budget
            label.style.left = anchor.center.x;
            label.style.top = startY;
            WorldLayer.Add(label);
            _budgetFloats.Add((label, 0f, startY));
        }

        // « Semaine 3 · 2 cours joués, 1 sauté · motivation moyenne +3 · bravo Malik ! »
        private void ShowBanner(WeekSummary summary)
        {
            if (summary == null || _banner == null)
            {
                return;
            }

            var parts = new List<string> { $"Semaine {_gameLoop.Clock.Week}" };

            string lessons = summary.LessonsPlayed <= 1 ? $"{summary.LessonsPlayed} cours joué" : $"{summary.LessonsPlayed} cours joués";
            if (summary.LessonsSkipped > 0)
            {
                lessons += summary.LessonsSkipped == 1 ? ", 1 sauté" : $", {summary.LessonsSkipped} sautés";
            }

            parts.Add(lessons);
            parts.Add($"motivation moyenne {WeekSummary.FormatSigned(summary.AverageMotivationDelta)}");
            if (summary.DeclinedCount > 0)
            {
                parts.Add(summary.DeclinedCount == 1 ? "1 élève en baisse" : $"{summary.DeclinedCount} élèves en baisse");
            }

            if (summary.MostImprovedStudent != null)
            {
                parts.Add($"bravo {summary.MostImprovedStudent} !");
            }

            _banner.text = string.Join(" · ", parts);
            _banner.style.display = DisplayStyle.Flex;
            UiJuice.PopIn(_banner);
            _banner.style.opacity = 1f;
            _bannerTimeLeft = _bannerDuration;
        }

        // Le bandeau reste affiché, puis s'efface pendant sa dernière demi-seconde.
        private void UpdateBanner()
        {
            if (_bannerTimeLeft <= 0f)
            {
                return;
            }

            _bannerTimeLeft -= Time.deltaTime;
            _banner.style.opacity = Mathf.Clamp01(_bannerTimeLeft / 0.5f);
            if (_bannerTimeLeft <= 0f)
            {
                _banner.style.display = DisplayStyle.None;
            }
        }

        private void HandleGameEnded(GameOutcome outcome) => Refresh();

        // Agenda : une colonne par jour (créneaux qui ont le même libellé, dans l'ordre de la semaine),
        // une carte par cours, un bouton par action du prof (nom, puis coût en dessous).
        private void BuildAgenda(VisualElement container)
        {
            // Reconstruit de zéro (appelé aussi quand un objectif débloque une action).
            container.Clear();
            _slotRows.Clear();
            _slotButtons.Clear();
            _slotWarnings.Clear();
            _costLabels.Clear();
            _highlightedSlot = -1;

            WeekTimetable<TeacherActionDefinition> timetable = _gameLoop.Timetable;
            VisualElement day = null;
            string dayLabel = null;
            for (int slot = 0; slot < timetable.SlotCount; slot++)
            {
                string label = _gameLoop.SlotLabel(slot);
                if (day == null || label != dayLabel)
                {
                    day = new VisualElement();
                    day.AddToClassList("day");
                    var dayTitle = new Label(label);
                    dayTitle.AddToClassList("day-title");
                    day.Add(dayTitle);
                    container.Add(day);
                    dayLabel = label;
                }

                TeacherDefinition teacher = _gameLoop.SlotTeacher(slot);
                var row = new VisualElement();
                row.AddToClassList("slot");

                var title = new Label(teacher.DisplayName);
                title.AddToClassList("slot-title");
                row.Add(title);
                // La matière complète est longue : elle est dans l'infobulle du titre et dans la fiche au survol du prof.
                title.tooltip = teacher.Subject;

                var buttons = new List<Button>();
                int slotIndex = slot; // copie locale : chaque lambda doit garder SON créneau
                foreach (TeacherActionDefinition action in _gameLoop.ActionsOf(teacher)) // + actions débloquées
                {
                    if (action == null)
                    {
                        continue;
                    }

                    Button button = null;
                    button = new Button(() => ToggleAction(slotIndex, action, button))
                    {
                        tooltip = action.Description,
                        userData = action,
                    };
                    button.AddToClassList("action-button");
                    var actionName = new Label(action.DisplayName);
                    actionName.AddToClassList("action-name");
                    var cost = new Label($"{action.EnergyCost} énergie · {action.EuroCost} €");
                    cost.AddToClassList("action-cost");
                    _costLabels.Add((cost, action));
                    button.Add(actionName);
                    button.Add(cost);
                    buttons.Add(button);
                    row.Add(button);
                }

                var warning = new Label("Pas assez d'énergie ou d'argent : cours sauté.");
                warning.AddToClassList("warning");
                row.Add(warning);

                day.Add(row);
                _slotRows.Add(row);
                _slotButtons.Add(buttons);
                _slotWarnings.Add(warning);
            }
        }

        private void CycleSpeed()
        {
            if (_speeds == null || _speeds.Length == 0)
            {
                return;
            }

            _speedIndex = (_speedIndex + 1) % _speeds.Length;
            ApplySpeed();
        }

        private void ApplySpeed()
        {
            _speedIndex = _speeds != null && _speeds.Length > 0 ? Mathf.Clamp(_speedIndex, 0, _speeds.Length - 1) : 0;
            _speedButton.text = $"Vitesse {GameSpeed:0.#}×";
            Time.timeScale = GameSpeed;
            GameSpeedChanged?.Invoke(GameSpeed);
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
        // Feedback : le créneau rebondit et s'illumine, le coût s'envole du bouton ; refus = tremblement.
        private void ToggleAction(int slot, TeacherActionDefinition action, Button button)
        {
            VisualElement row = _slotRows[slot];
            if (_gameLoop.Timetable.ActionAt(slot) == action)
            {
                _gameLoop.ClearSlot(slot);
                UiJuice.Punch(row, 0.04f);
                ActionToggled?.Invoke(slot, false);
                return;
            }

            if (!_gameLoop.TryAssign(slot, action))
            {
                UiJuice.Shake(row);
                ActionRefused?.Invoke(slot);
                return;
            }

            UiJuice.Punch(row, 0.08f);
            row.AddToClassList("flash");
            row.schedule.Execute(() => row.RemoveFromClassList("flash")).StartingIn(160);
            Rect bounds = button.worldBound;
            string cost = action.EuroCost > 0 ? $"−{action.EuroCost} € · −{action.EnergyCost} énergie" : $"−{action.EnergyCost} énergie";
            UiJuice.FloatText(FxLayer, cost, new Vector2(bounds.center.x, bounds.yMin), "cost");
            ActionToggled?.Invoke(slot, true);

            if (!_gameLoop.PreviewAffordability()[slot])
            {
                // Choisi, mais ne passera pas : on le signale tout de suite.
                UiJuice.Shake(row);
                ActionRefused?.Invoke(slot);
            }
        }

        private void Refresh()
        {
            GameClock clock = _gameLoop.Clock;
            _date.text = clock.IsCycleOver ? "Cycle terminé" : $"{clock.Year} · trimestre {clock.Term} · semaine {clock.Week}";

            bool playingWeek = _lessons != null && _lessons.IsPlayingWeek;
            bool canPlay = !_gameLoop.IsGameOver && !clock.IsCycleOver;
            _nextWeek.SetEnabled(canPlay);
            _nextWeek.text = playingWeek ? "Passer les cours ▶▶" : "Semaine suivante ▶";
            _nextTerm.SetEnabled(canPlay && !playingWeek);
            canPlay &= !playingWeek; // pendant les cours, l'emploi du temps est figé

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

            // Coût et lassitude de chaque action : « 3 énergie · 20 € · efficacité 60 % » quand elle s'use.
            foreach ((Label cost, TeacherActionDefinition action) in _costLabels)
            {
                float efficiency = _gameLoop.Fatigue.EfficiencyOf(action);
                bool tired = efficiency < 0.999f;
                cost.text = tired
                    ? $"{action.EnergyCost} énergie · {action.EuroCost} € · efficacité {Mathf.RoundToInt(efficiency * 100f)} %"
                    : $"{action.EnergyCost} énergie · {action.EuroCost} €";
                cost.EnableInClassList("tired", tired);
            }

            for (int t = 0; t < _teacherLines.Count; t++)
            {
                TeacherDefinition teacher = _gameLoop.Teachers[t];
                string line = $"{teacher.DisplayName}\nénergie {_gameLoop.RemainingEnergy(t)} / {teacher.EnergyPerWeek}";
                if (_teacherLines[t].text != line && !string.IsNullOrEmpty(_teacherLines[t].text))
                {
                    UiJuice.Punch(_teacherLines[t], 0.1f); // l'énergie du prof a bougé
                }

                _teacherLines[t].text = line;
            }

            RefreshGoals();
            string weekCost = $"Actions : {_gameLoop.PlannedEuros()} € (+ frais)"
                              + (_gameLoop.QuizBonusActive ? $" · bonus allemand +{_gameLoop.QuizBonus * 100f:0} %" : "");
            if (_weekCost.text != weekCost && !string.IsNullOrEmpty(_weekCost.text))
            {
                UiJuice.Punch(_weekCost, 0.12f);
            }

            _weekCost.text = weekCost;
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
