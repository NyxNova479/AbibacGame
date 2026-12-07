using System;
using System.Collections.Generic;
using AbibacGame.Simulation;
using UnityEngine;

namespace AbibacGame.Core
{
    /// <summary>
    /// Point d'entrée de la partie dans la scène : crée le calendrier et les élèves à partir des
    /// StudentDefinition, puis fait avancer le tout une semaine à la fois. C'est le seul endroit qui
    /// « branche » Core et Simulation ensemble (question 2 du brief de l'étape 3).
    ///
    /// Ordre d'une semaine : on SIMULE la semaine en cours, on PREND UNE PHOTO de chaque élève,
    /// puis on AVANCE le calendrier. Ainsi la dernière semaine de Terminale est simulée avant CycleEnded.
    ///
    /// Astuce : les règles sont recréées chaque semaine à partir des réglages de l'Inspector.
    /// En Play mode, modifie un réglage et l'effet se voit dès la semaine suivante
    /// (les valeurs reviennent à leur état d'origine en quittant Play).
    /// </summary>
    public sealed class GameLoop : MonoBehaviour
    {
        [Header("Calendrier")]
        [Min(1)] [SerializeField] private int _weeksPerTerm = 12;
        [Min(1)] [SerializeField] private int _termsPerYear = 3;

        [Header("Réglages des règles")]
        [SerializeField] private EffectiveWorkSettings _effectiveWorkSettings = new EffectiveWorkSettings();
        [SerializeField] private ProgressSettings _progressSettings = new ProgressSettings();
        [SerializeField] private MotivationSettings _motivationSettings = new MotivationSettings();

        [Header("Décrochage")]
        [Tooltip("Motivation sous laquelle un élève commence à décrocher.")]
        [Range(0f, 100f)] [SerializeField] private float _atRiskThreshold = 30f;
        [Tooltip("Nombre de semaines d'affilée sous le seuil avant l'alerte.")]
        [Min(1)] [SerializeField] private int _atRiskWeeks = 3;

        [Header("Salle de classe")]
        [Tooltip("Rangées de tables, de l'avant (0, près du tableau) vers le fond.")]
        [Min(1)] [SerializeField] private int _seatRows = 3;
        [Tooltip("Tables par rangée, de gauche à droite.")]
        [Min(1)] [SerializeField] private int _seatColumns = 4;

        [Header("Section (budget en euros)")]
        [Min(0)] [SerializeField] private int _initialBudget = 1000;
        [Tooltip("Dotation reçue à chaque fin de trimestre. Provisoire : plus tard, elle dépendra des résultats.")]
        [Min(0)] [SerializeField] private int _termGrant = 600;

        [Header("Profs (menu Abibac > Créer la classe d'exemple)")]
        [SerializeField] private List<TeacherDefinition> _teachers = new List<TeacherDefinition>();

        [Header("Élèves (menu Abibac > Créer la classe d'exemple)")]
        [SerializeField] private List<StudentDefinition> _students = new List<StudentDefinition>();

        private readonly List<StudentState> _studentStates = new List<StudentState>();
        private readonly List<StudyPlan> _plans = new List<StudyPlan>();
        private readonly List<StudentHistory> _histories = new List<StudentHistory>();
        private readonly List<TeacherDefinition> _validTeachers = new List<TeacherDefinition>();
        private readonly List<TeacherWeek> _teacherWeeks = new List<TeacherWeek>();
        private readonly List<List<TeacherActionDefinition>> _plannedActions = new List<List<TeacherActionDefinition>>();
        private readonly TeacherActionRule _teacherActionRule = new TeacherActionRule();

        public GameClock Clock { get; private set; }

        /// <summary>Plan de classe : qui est assis où. Les indices sont ceux de <see cref="Students"/>.</summary>
        public SeatingPlan Seating { get; private set; }
        public int WeeksPerTerm => _weeksPerTerm;
        public IReadOnlyList<StudentState> Students => _studentStates;

        /// <summary>Historique de chaque élève, dans le même ordre que <see cref="Students"/>.</summary>
        public IReadOnlyList<StudentHistory> Histories => _histories;

        public SectionBudget Budget { get; private set; }

        /// <summary>Profs valides (cases vides ignorées), dans le même ordre que <see cref="TeacherWeeks"/>.</summary>
        public IReadOnlyList<TeacherDefinition> Teachers => _validTeachers;

        /// <summary>Énergie restante de chaque prof cette semaine.</summary>
        public IReadOnlyList<TeacherWeek> TeacherWeeks => _teacherWeeks;

        public IReadOnlyList<StudentWeekReport> LastReports { get; private set; } = Array.Empty<StudentWeekReport>();

        /// <summary>Une semaine vient d'être simulée (avant l'avance du calendrier).</summary>
        public event Action<IReadOnlyList<StudentWeekReport>> WeekSimulated;

        /// <summary>Une action vient d'être planifiée (budget et énergie ont changé).</summary>
        public event Action PlanningChanged;

        private void Awake()
        {
            Clock = new GameClock(_weeksPerTerm, _termsPerYear);
            Budget = new SectionBudget(_initialBudget);
            Clock.TermEnded += HandleTermEnded;

            foreach (TeacherDefinition teacher in _teachers)
            {
                if (teacher == null)
                {
                    Debug.LogWarning("GameLoop : une case vide dans la liste des profs a été ignorée.", this);
                    continue;
                }

                _validTeachers.Add(teacher);
                _teacherWeeks.Add(teacher.CreateWeek());
                _plannedActions.Add(new List<TeacherActionDefinition>());
            }

            foreach (StudentDefinition definition in _students)
            {
                if (definition == null)
                {
                    Debug.LogWarning("GameLoop : une case vide dans la liste des élèves a été ignorée.", this);
                    continue;
                }

                StudentState state = definition.CreateState();
                var history = new StudentHistory();
                history.Record(state); // photo de départ, pour que la première tendance ait un point de comparaison

                _studentStates.Add(state);
                _plans.Add(definition.CreatePlan());
                _histories.Add(history);
            }

            if (_studentStates.Count == 0)
            {
                Debug.LogWarning("GameLoop : aucun élève. Utilise le menu Abibac > Créer la classe d'exemple.", this);
            }

            Seating = CreateDefaultSeating();
        }

        /// <summary>Simule la semaine en cours puis passe à la suivante. Sans effet si le cycle est fini.</summary>
        public void NextWeek()
        {
            if (Clock.IsCycleOver)
            {
                return;
            }

            LastReports = CreateSimulator().SimulateWeek(_studentStates, ApplyPlannedActions());
            for (int i = 0; i < _studentStates.Count; i++)
            {
                _histories[i].Record(_studentStates[i]);
            }

            StartNewTeacherWeek();
            WeekSimulated?.Invoke(LastReports);
            Clock.AdvanceWeek();
        }

        /// <summary>Actions déjà planifiées cette semaine par le prof d'indice donné.</summary>
        public IReadOnlyList<TeacherActionDefinition> PlannedActions(int teacherIndex) => _plannedActions[teacherIndex];

        /// <summary>
        /// Planifie une action pour la semaine en cours : le prof paie l'énergie, la section paie les euros
        /// (TeacherWeek.TryPlan, atomique). Renvoie faux si c'est impossible, sans rien changer.
        /// Une même action peut être planifiée plusieurs fois : ses effets s'additionnent.
        /// </summary>
        public bool TryPlanAction(int teacherIndex, TeacherActionDefinition action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));
            if (Clock.IsCycleOver)
            {
                return false;
            }

            if (!_teacherWeeks[teacherIndex].TryPlan(action.EnergyCost, action.EuroCost, Budget))
            {
                return false;
            }

            _plannedActions[teacherIndex].Add(action);
            PlanningChanged?.Invoke();
            return true;
        }

        /// <summary>Enchaîne plusieurs semaines (pratique pour tester un trimestre d'un coup).</summary>
        public void NextWeeks(int count)
        {
            for (int i = 0; i < count && !Clock.IsCycleOver; i++)
            {
                NextWeek();
            }
        }

        /// <summary>Vrai si l'élève d'indice donné est en train de décrocher, selon les réglages de l'Inspector.</summary>
        public bool IsAtRisk(int studentIndex) => _histories[studentIndex].IsAtRisk(_atRiskThreshold, _atRiskWeeks);

        // Applique les actions planifiées de tous les profs à chaque élève (classe entière, efficacité 1 pour l'instant :
        // le mini-exercice d'allemand et la relation prof-élève la feront varier plus tard).
        // Les besoins changent AVANT la simulation, donc la motivation réagit dès cette semaine.
        // Renvoie les plans de la semaine : plan de base de l'élève + heures apportées par les actions.
        private List<StudyPlan> ApplyPlannedActions()
        {
            const float efficiency = 1f;
            var weekPlans = new List<StudyPlan>(_plans.Count);

            for (int i = 0; i < _studentStates.Count; i++)
            {
                StudyPlan plan = _plans[i];
                foreach (List<TeacherActionDefinition> actions in _plannedActions)
                {
                    foreach (TeacherActionDefinition action in actions)
                    {
                        TeacherActionEffect effect = action.CreateEffect();
                        _teacherActionRule.ApplyToStudent(_studentStates[i], effect, efficiency);
                        plan = _teacherActionRule.ExtendPlan(plan, effect, efficiency);
                    }
                }

                weekPlans.Add(plan);
            }

            return weekPlans;
        }

        private void StartNewTeacherWeek()
        {
            for (int t = 0; t < _teacherWeeks.Count; t++)
            {
                _teacherWeeks[t].StartNewWeek();
                _plannedActions[t].Clear();
            }
        }

        private void HandleTermEnded(int term) => Budget.Add(_termGrant);

        // Placement par défaut : on remplit les rangées une à une, de l'avant vers le fond, de gauche à droite.
        // Plus tard, le joueur pourra déplacer les élèves (SeatingPlan.Assign) pour jouer sur les voisinages.
        private SeatingPlan CreateDefaultSeating()
        {
            var seating = new SeatingPlan(_seatRows, _seatColumns);
            int seatCount = _seatRows * _seatColumns;

            for (int i = 0; i < _studentStates.Count; i++)
            {
                if (i >= seatCount)
                {
                    Debug.LogWarning($"GameLoop : {_studentStates.Count} élèves pour {seatCount} places. " +
                                     "Les élèves en trop ne sont pas assis : agrandis la salle.", this);
                    break;
                }

                seating.Assign(i, new Seat(i / _seatColumns, i % _seatColumns));
            }

            return seating;
        }

        // Objets légers : les recréer chaque semaine garantit qu'ils lisent les réglages actuels de l'Inspector.
        private WeekSimulator CreateSimulator() => new WeekSimulator(
            new EffectiveWorkRule(_effectiveWorkSettings),
            new ProgressRule(_progressSettings),
            new MotivationRule(_motivationSettings));
    }
}
