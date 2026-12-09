using System.Collections.Generic;
using AbibacGame.Core;
using AbibacGame.Simulation;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbibacGame.UI
{
    /// <summary>
    /// Fiche au survol : quand la souris passe sur un élève ou sur le prof, une carte suit le curseur avec
    /// ses valeurs (motivation et tendance, compétence, énergie, stress, niveaux ; énergie et cours du prof).
    /// Le personnage visé est trouvé par HoverPicker (exercice 12) ; le style (.inspector) est dans UI/GameHud.uss.
    ///
    /// Rien ne s'affiche quand la souris est sur l'interface (agenda, boutons) ou quand un menu est ouvert.
    /// À placer sur le même GameObject que le GameLoop, la ClassroomView, le LessonDirector et le GameHud.
    /// </summary>
    [RequireComponent(typeof(ClassroomView), typeof(LessonDirector), typeof(GameHud))]
    public sealed class CharacterInspector : MonoBehaviour
    {
        // Marqueur dans la liste des cibles pour « le prof » (les élèves sont 0, 1, 2…).
        private const int TeacherTarget = -2;

        [Tooltip("Distance maximale entre la souris et un personnage pour afficher sa fiche (unités monde).")]
        [Min(0f)] [SerializeField] private float _pickRadius = 0.6f;
        [Tooltip("Nombre de semaines pour la tendance de motivation.")]
        [Min(1)] [SerializeField] private int _trendWeeks = 4;
        [Tooltip("Décalage de la fiche par rapport au curseur (pixels du panneau).")]
        [SerializeField] private Vector2 _cursorOffset = new Vector2(20f, 20f);

        private readonly List<Vector2> _positions = new List<Vector2>();
        private readonly List<int> _targets = new List<int>();

        private GameLoop _gameLoop;
        private ClassroomView _view;
        private LessonDirector _lessons;
        private GameHud _hud;
        private GameMenus _menus;
        private VisualElement _card;
        private Label _title;
        private Label _subtitle;
        private VisualElement _rows;

        private void Awake()
        {
            _gameLoop = GetComponent<GameLoop>();
            _view = GetComponent<ClassroomView>();
            _lessons = GetComponent<LessonDirector>();
            _hud = GetComponent<GameHud>();
            _menus = GetComponent<GameMenus>();
        }

        private void Update()
        {
            Camera camera = Camera.main;
            if (camera == null || _hud.WorldLayer == null || (_menus != null && _menus.IsInMenu))
            {
                Hide();
                return;
            }

            // Écran (origine en bas) → panneau UI Toolkit (origine en haut).
            Vector2 mouse = Input.mousePosition;
            IPanel panel = _hud.WorldLayer.panel;
            Vector2 panelPosition = RuntimePanelUtils.ScreenToPanel(panel, new Vector2(mouse.x, Screen.height - mouse.y));
            VisualElement underMouse = panel.Pick(panelPosition);
            if (underMouse != null) // la fiche et le calque « world » ignorent la souris : seule l'interface est trouvée
            {
                Hide();
                return;
            }

            Vector2 world = camera.ScreenToWorldPoint(mouse);
            CollectTargets();
            int closest = HoverPicker.FindClosest(_positions, world, _pickRadius);
            if (closest < 0)
            {
                Hide();
                return;
            }

            int target = _targets[closest];
            if (target == TeacherTarget)
            {
                FillTeacher();
            }
            else
            {
                FillStudent(target);
            }

            _card.style.display = DisplayStyle.Flex;
            _card.style.left = panelPosition.x + _cursorOffset.x;
            _card.style.top = panelPosition.y + _cursorOffset.y;
        }

        // Les personnages visibles : chaque élève présent dans la salle, puis le prof s'il y est.
        private void CollectTargets()
        {
            _positions.Clear();
            _targets.Clear();
            for (int i = 0; i < _view.StudentCount; i++)
            {
                Transform root = _view.StudentRoot(i);
                if (root != null && root.gameObject.activeInHierarchy)
                {
                    _positions.Add(root.position);
                    _targets.Add(i);
                }
            }

            Transform teacher = _lessons.TeacherInRoom;
            if (teacher != null)
            {
                _positions.Add(teacher.position);
                _targets.Add(TeacherTarget);
            }
        }

        private void FillStudent(int index)
        {
            EnsureCard();
            StudentState student = _gameLoop.Students[index];
            float trend = _gameLoop.Histories[index].MotivationTrend(_trendWeeks);

            _title.text = student.Name;
            _subtitle.text = _gameLoop.IsAtRisk(index)
                ? "Attention : en train de décrocher"
                : $"Motivation {WeekSummary.FormatSigned(trend)} sur {_trendWeeks} semaines";
            _subtitle.EnableInClassList("alert", _gameLoop.IsAtRisk(index));

            _rows.Clear();
            AddGauge("Motivation", student.Motivation, StudentState.GaugeMax);
            AddGauge("Compétence", student.Competence, StudentState.GaugeMax);
            AddGauge("Énergie", student.Energy, StudentState.GaugeMax);
            AddGauge("Stress", student.Stress, StudentState.GaugeMax, invert: true);
            AddGauge("Allemand", student.GermanLevel, StudentState.LevelMax);
            AddGauge("Histoire", student.HistoryLevel, StudentState.LevelMax);
        }

        private void FillTeacher()
        {
            EnsureCard();
            int slot = _lessons.CurrentSlot;
            if (slot < 0 || slot >= _gameLoop.Timetable.SlotCount)
            {
                Hide();
                return;
            }

            TeacherDefinition teacher = _gameLoop.SlotTeacher(slot);
            TeacherActionDefinition action = _gameLoop.Timetable.ActionAt(slot);
            int teacherIndex = IndexOf(_gameLoop.Teachers, teacher);

            _title.text = teacher.DisplayName;
            _subtitle.text = action != null ? $"Cours : {action.DisplayName}" : "Cours sans action choisie";
            _subtitle.RemoveFromClassList("alert");

            _rows.Clear();
            var subject = new Label(teacher.Subject);
            subject.AddToClassList("inspector-note");
            _rows.Add(subject);
            if (teacherIndex >= 0)
            {
                AddGauge("Énergie prévue", _gameLoop.RemainingEnergy(teacherIndex), teacher.EnergyPerWeek);
            }
        }

        // Une ligne « Nom   [barre]   valeur ». Pour le stress, une barre pleine est MAUVAISE (invert).
        private void AddGauge(string label, float value, float max, bool invert = false)
        {
            float ratio = max > 0f ? Mathf.Clamp01(value / max) : 0f;

            var row = new VisualElement();
            row.AddToClassList("inspector-row");

            var nameLabel = new Label(label);
            nameLabel.AddToClassList("inspector-label");
            row.Add(nameLabel);

            var bar = new VisualElement();
            bar.AddToClassList("inspector-bar");
            var fill = new VisualElement();
            fill.AddToClassList("inspector-fill");
            fill.style.width = Length.Percent(ratio * 100f);
            float goodness = invert ? 1f - ratio : ratio;
            fill.style.backgroundColor = MotivationPalette.Evaluate(goodness * 100f,
                new Color(0.88f, 0.35f, 0.35f), new Color(0.92f, 0.76f, 0.3f), new Color(0.35f, 0.7f, 0.42f));
            bar.Add(fill);
            row.Add(bar);

            var number = new Label(max > 20f ? $"{value:0}" : $"{value:0.0} / {max:0}");
            number.AddToClassList("inspector-value");
            row.Add(number);

            _rows.Add(row);
        }

        private void EnsureCard()
        {
            if (_card != null)
            {
                return;
            }

            _card = new VisualElement { pickingMode = PickingMode.Ignore };
            _card.AddToClassList("inspector");
            _title = new Label();
            _title.AddToClassList("inspector-title");
            _subtitle = new Label();
            _subtitle.AddToClassList("inspector-subtitle");
            _rows = new VisualElement();
            _card.Add(_title);
            _card.Add(_subtitle);
            _card.Add(_rows);
            _hud.WorldLayer.Add(_card);
        }

        private void Hide()
        {
            if (_card != null)
            {
                _card.style.display = DisplayStyle.None;
            }
        }

        private static int IndexOf(IReadOnlyList<TeacherDefinition> teachers, TeacherDefinition teacher)
        {
            for (int i = 0; i < teachers.Count; i++)
            {
                if (teachers[i] == teacher)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
