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
    // Awake du GameLoop avant celui des vues : elles peuvent lire élèves et plan de classe dès leur Awake.
    [DefaultExecutionOrder(-100)]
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
        [Tooltip("Nombre de semaines d'affilée sous le seuil avant que l'élève quitte la section. " +
                 "Plus grand que l'alerte : le joueur a le temps de réagir.")]
        [Min(1)] [SerializeField] private int _dropoutWeeks = 6;

        [Header("Salle de classe")]
        [Tooltip("Rangées de tables, de l'avant (0, près du tableau) vers le fond.")]
        [Min(1)] [SerializeField] private int _seatRows = 3;
        [Tooltip("Tables par rangée, de gauche à droite.")]
        [Min(1)] [SerializeField] private int _seatColumns = 4;

        [Header("Section (budget en euros)")]
        [Min(0)] [SerializeField] private int _initialBudget = 1000;
        [Tooltip("Dotation reçue à chaque fin de trimestre. Provisoire : plus tard, elle dépendra des résultats.")]
        [Min(0)] [SerializeField] private int _termGrant = 600;
        [Tooltip("Frais de fonctionnement payés chaque semaine. C'est eux qui peuvent vider le budget.")]
        [Min(0)] [SerializeField] private int _weeklyRunningCost = 40;

        [Header("Fin de partie")]
        [SerializeField] private AbiturSettings _abiturSettings = new AbiturSettings();
        [SerializeField] private EndConditionSettings _endConditionSettings = new EndConditionSettings();

        [Header("Profs et emploi du temps (menu Abibac > Créer la classe d'exemple)")]
        [SerializeField] private List<TeacherDefinition> _teachers = new List<TeacherDefinition>();
        [Tooltip("Créneaux de cours de la semaine. Leurs profs doivent être dans la liste ci-dessus.")]
        [SerializeField] private TimetableDefinition _timetable;

        [Header("Objectifs (étape 7) : atteints, ils débloquent des actions et des événements")]
        [SerializeField] private List<GoalDefinition> _goals = new List<GoalDefinition>();

        [Header("Lassitude (exercice 13) : une action répétée rapporte moins")]
        [Tooltip("Efficacité perdue à chaque utilisation d'une même action (0.2 = −20 %).")]
        [Min(0f)] [SerializeField] private float _fatiguePenaltyPerUse = 0.2f;
        [Tooltip("Efficacité minimale, même très lassée.")]
        [Range(0f, 1f)] [SerializeField] private float _fatigueMinEfficiency = 0.4f;
        [Tooltip("Points de lassitude récupérés par une action laissée de côté pendant une semaine.")]
        [Min(0f)] [SerializeField] private float _fatigueRecoveryPerWeek = 1f;

        [Header("Mini-exercice d'allemand (étape 7)")]
        [Tooltip("Bonus d'efficacité des cours de la semaine après une bonne réponse (0.15 = +15 %).")]
        [Range(0f, 1f)] [SerializeField] private float _quizBonus = 0.15f;

        [Header("Élèves (menu Abibac > Créer la classe d'exemple)")]
        [SerializeField] private List<StudentDefinition> _students = new List<StudentDefinition>();

        private readonly List<StudentState> _studentStates = new List<StudentState>();
        private readonly List<StudyPlan> _plans = new List<StudyPlan>();
        private readonly List<StudentHistory> _histories = new List<StudentHistory>();
        private readonly List<TeacherDefinition> _validTeachers = new List<TeacherDefinition>();
        private readonly List<GoalDefinition> _validGoals = new List<GoalDefinition>();
        private readonly Dictionary<GoalDefinition, GoalTracker> _goalTrackers = new Dictionary<GoalDefinition, GoalTracker>();
        private readonly Dictionary<TeacherDefinition, List<TeacherActionDefinition>> _unlockedActions =
            new Dictionary<TeacherDefinition, List<TeacherActionDefinition>>();
        private readonly List<string> _slotLabels = new List<string>();
        private readonly TeacherActionRule _teacherActionRule = new TeacherActionRule();
        private readonly List<bool> _hasLeft = new List<bool>();

        public GameClock Clock { get; private set; }

        /// <summary>Plan de classe : qui est assis où. Les indices sont ceux de <see cref="Students"/>.</summary>
        public SeatingPlan Seating { get; private set; }
        public int WeeksPerTerm => _weeksPerTerm;
        public IReadOnlyList<StudentState> Students => _studentStates;

        /// <summary>Historique de chaque élève, dans le même ordre que <see cref="Students"/>.</summary>
        public IReadOnlyList<StudentHistory> Histories => _histories;

        public SectionBudget Budget { get; private set; }

        /// <summary>Profs valides (cases vides ignorées). Les créneaux de l'emploi du temps renvoient à ces indices.</summary>
        public IReadOnlyList<TeacherDefinition> Teachers => _validTeachers;

        /// <summary>
        /// L'emploi du temps de la semaine (exercice 10a) : un créneau = un prof + l'action choisie par le joueur.
        /// Le plan est GARDÉ d'une semaine à l'autre : le joueur n'a qu'à ajuster.
        /// </summary>
        public WeekTimetable<TeacherActionDefinition> Timetable { get; private set; }

        /// <summary>Lassitude de chaque action (exercice 13) : lue par l'agenda pour afficher l'efficacité.</summary>
        public ActionFatigue<TeacherActionDefinition> Fatigue { get; private set; }

        public IReadOnlyList<StudentWeekReport> LastReports { get; private set; } = Array.Empty<StudentWeekReport>();

        /// <summary>
        /// Bilan de la dernière semaine jouée (exercice 11), lu par l'affichage du feedback pendant WeekSimulated.
        /// Null avant la première semaine. Les euros comptent les actions et les frais, pas la subvention
        /// de trimestre (versée juste après, au changement de trimestre).
        /// </summary>
        public WeekSummary LastSummary { get; private set; }

        /// <summary>Vrai si le mini-exercice d'allemand a été réussi cette semaine : les cours seront plus efficaces.</summary>
        public bool QuizBonusActive { get; private set; }

        /// <summary>Bonus d'efficacité donné par une bonne réponse (0.15 = +15 %).</summary>
        public float QuizBonus => _quizBonus;

        /// <summary>Le mini-exercice est réussi : les cours de la semaine en cours auront le bonus. Une fois par semaine.</summary>
        public void GrantQuizBonus()
        {
            if (QuizBonusActive || IsGameOver)
            {
                return;
            }

            QuizBonusActive = true;
            PlanningChanged?.Invoke();
        }

        /// <summary>Objectifs de la partie (étape 7), dans l'ordre de l'Inspector.</summary>
        public IReadOnlyList<GoalDefinition> Goals => _validGoals;

        /// <summary>Un objectif vient d'être atteint : ses actions sont débloquées.</summary>
        public event Action<GoalDefinition> GoalReached;

        /// <summary>Une semaine vient d'être simulée (avant l'avance du calendrier).</summary>
        public event Action<IReadOnlyList<StudentWeekReport>> WeekSimulated;

        /// <summary>L'emploi du temps vient de changer (une action placée ou retirée).</summary>
        public event Action PlanningChanged;

        /// <summary>Un élève vient de quitter la section (indice dans <see cref="Students"/>).</summary>
        public event Action<int> StudentLeft;

        /// <summary>La partie vient de se terminer (victoire, fin sans victoire ou défaite).</summary>
        public event Action<GameOutcome> GameEnded;

        public GameOutcome Outcome { get; private set; } = GameOutcome.InProgress;
        public bool IsGameOver => Outcome != GameOutcome.InProgress;

        /// <summary>Nombre d'élèves qui ont quitté la section.</summary>
        public int DropoutCount { get; private set; }

        /// <summary>Vrai si l'élève a quitté la section : il ne compte plus, et la vue le cache.</summary>
        public bool HasLeft(int studentIndex) => _hasLeft[studentIndex];

        /// <summary>Note de l'élève à l'Abitur (sur 20), avec les réglages actuels. Utile pour l'écran de fin.</summary>
        public float AbiturScore(int studentIndex) => new AbiturRule(_abiturSettings).ComputeScore(_studentStates[studentIndex]);

        /// <summary>Vrai si l'élève réussit l'Abitur avec ses niveaux actuels.</summary>
        public bool PassesAbitur(int studentIndex) => new AbiturRule(_abiturSettings).Passes(_studentStates[studentIndex]);

        private void Awake()
        {
            Clock = new GameClock(_weeksPerTerm, _termsPerYear);
            Budget = new SectionBudget(_initialBudget);
            Clock.TermEnded += HandleTermEnded;
            Clock.CycleEnded += HandleCycleEnded;

            foreach (TeacherDefinition teacher in _teachers)
            {
                if (teacher == null)
                {
                    Debug.LogWarning("GameLoop : une case vide dans la liste des profs a été ignorée.", this);
                    continue;
                }

                _validTeachers.Add(teacher);
            }

            foreach (GoalDefinition goal in _goals)
            {
                if (goal != null && !_goalTrackers.ContainsKey(goal))
                {
                    _validGoals.Add(goal);
                    _goalTrackers.Add(goal, new GoalTracker(goal.Threshold, goal.WeeksRequired));
                }
            }

            Timetable = CreateTimetable();
            Fatigue = new ActionFatigue<TeacherActionDefinition>(_fatiguePenaltyPerUse, _fatigueMinEfficiency, _fatigueRecoveryPerWeek);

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
                _hasLeft.Add(false);
            }

            if (_studentStates.Count == 0)
            {
                Debug.LogWarning("GameLoop : aucun élève. Utilise le menu Abibac > Créer la classe d'exemple.", this);
            }

            Seating = CreateDefaultSeating();
        }

        /// <summary>Simule la semaine en cours puis passe à la suivante. Sans effet si la partie est finie.</summary>
        public void NextWeek()
        {
            if (Clock.IsCycleOver || IsGameOver)
            {
                return;
            }

            int eurosBefore = Budget.Euros;
            LastReports = CreateSimulator().SimulateWeek(_studentStates, PlayTimetable(out int lessonsPlayed, out int lessonsSkipped));
            for (int i = 0; i < _studentStates.Count; i++)
            {
                _histories[i].Record(_studentStates[i]);
            }

            PayRunningCosts();
            CheckDropouts();
            RecordGoals();
            LastSummary = new WeekSummary(ReportsOfRemainingStudents(), eurosBefore, Budget.Euros, lessonsPlayed, lessonsSkipped);
            WeekSimulated?.Invoke(LastReports);
            Clock.AdvanceWeek(); // peut déclencher TermEnded / CycleEnded, donc l'évaluation de fin
        }

        /// <summary>Actions disponibles pour ce prof : les siennes, plus celles débloquées par les objectifs.</summary>
        public IReadOnlyList<TeacherActionDefinition> ActionsOf(TeacherDefinition teacher)
        {
            if (!_unlockedActions.TryGetValue(teacher, out List<TeacherActionDefinition> unlocked))
            {
                return teacher.Actions;
            }

            var all = new List<TeacherActionDefinition>(teacher.Actions);
            all.AddRange(unlocked);
            return all;
        }

        public bool IsGoalReached(GoalDefinition goal) => goal == null || (_goalTrackers.TryGetValue(goal, out GoalTracker tracker) && tracker.IsReached);

        /// <summary>Suivi de l'objectif (série de semaines, avancement), ou null s'il n'est pas dans la liste.</summary>
        public GoalTracker GoalProgress(GoalDefinition goal) => goal != null && _goalTrackers.TryGetValue(goal, out GoalTracker tracker) ? tracker : null;

        /// <summary>Valeur actuelle de la mesure d'un objectif, sur les élèves encore dans la section.</summary>
        public float MetricValue(GoalMetric metric)
        {
            if (metric == GoalMetric.Budget)
            {
                return Budget.Euros;
            }

            float sum = 0f;
            int count = 0;
            for (int i = 0; i < _studentStates.Count; i++)
            {
                if (_hasLeft[i])
                {
                    continue;
                }

                StudentState student = _studentStates[i];
                sum += metric switch
                {
                    GoalMetric.AverageMotivation => student.Motivation,
                    GoalMetric.AverageCompetence => student.Competence,
                    GoalMetric.AverageBelonging => student.Belonging,
                    GoalMetric.AverageGermanLevel => student.GermanLevel,
                    GoalMetric.AverageHistoryLevel => student.HistoryLevel,
                    _ => 0f,
                };
                count++;
            }

            return count > 0 ? sum / count : 0f;
        }

        /// <summary>
        /// Applique le choix d'un événement de vie : paie (ou encaisse) ses euros, puis applique son effet
        /// à un élève (studentIndex ≥ 0) ou à toute la classe (-1). Faux, sans rien changer, si on ne peut pas payer.
        /// </summary>
        public bool ApplyEventChoice(LifeEventChoice choice, int studentIndex)
        {
            if (choice == null) throw new ArgumentNullException(nameof(choice));
            if (choice.EuroCost > 0 && !Budget.TrySpend(choice.EuroCost))
            {
                return false;
            }

            if (choice.EuroCost < 0)
            {
                Budget.Add(-choice.EuroCost);
            }

            TeacherActionEffect effect = choice.CreateEffect();
            for (int i = 0; i < _studentStates.Count; i++)
            {
                if (_hasLeft[i] || (studentIndex >= 0 && i != studentIndex))
                {
                    continue;
                }

                _teacherActionRule.ApplyToStudent(_studentStates[i], effect, 1f);
            }

            PlanningChanged?.Invoke(); // le budget a pu changer : l'agenda recalcule ce qui est payable
            return true;
        }

        // Chaque semaine, chaque objectif note la valeur de sa mesure ; s'il vient d'être atteint,
        // ses actions rejoignent la liste de leur prof.
        private void RecordGoals()
        {
            foreach (GoalDefinition goal in _validGoals)
            {
                if (!_goalTrackers[goal].Record(MetricValue(goal.Metric)))
                {
                    continue;
                }

                foreach (UnlockedAction unlock in goal.UnlockedActions)
                {
                    if (unlock.Teacher == null || unlock.Action == null)
                    {
                        continue;
                    }

                    if (!_unlockedActions.TryGetValue(unlock.Teacher, out List<TeacherActionDefinition> list))
                    {
                        list = new List<TeacherActionDefinition>();
                        _unlockedActions.Add(unlock.Teacher, list);
                    }

                    if (!list.Contains(unlock.Action))
                    {
                        list.Add(unlock.Action);
                    }
                }

                GoalReached?.Invoke(goal);
            }
        }

        /// <summary>Libellé du créneau (« Lundi »…).</summary>
        public string SlotLabel(int slot) => _slotLabels[slot];

        /// <summary>Le prof qui tient ce créneau.</summary>
        public TeacherDefinition SlotTeacher(int slot) => _validTeachers[Timetable.TeacherOf(slot)];

        /// <summary>
        /// Place une action dans un créneau. Refusé (faux) si l'action n'est pas une de celles du prof du créneau,
        /// ou si la partie est finie. Le coût n'est PAS vérifié ici : voir <see cref="PreviewAffordability"/>.
        /// </summary>
        public bool TryAssign(int slot, TeacherActionDefinition action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));
            if (IsGameOver || Clock.IsCycleOver)
            {
                return false;
            }

            bool belongsToTeacher = false;
            foreach (TeacherActionDefinition known in ActionsOf(SlotTeacher(slot)))
            {
                belongsToTeacher |= known == action;
            }

            if (!belongsToTeacher)
            {
                return false;
            }

            Timetable.Assign(slot, action);
            PlanningChanged?.Invoke();
            return true;
        }

        public void ClearSlot(int slot)
        {
            Timetable.Clear(slot);
            PlanningChanged?.Invoke();
        }

        /// <summary>
        /// Pour chaque créneau, dans l'ordre : vrai si son action passera (énergie du prof, budget actuel).
        /// Calcul à blanc (exercice 10b) : rien n'est dépensé. Sert à l'UI pour griser ce qui ne passera pas.
        /// </summary>
        public bool[] PreviewAffordability() =>
            TimetableAffordability.Evaluate(SlotCosts(), TeacherEnergies(), Budget.Euros);

        /// <summary>Énergie qu'il restera au prof après ses créneaux qui passent.</summary>
        public int RemainingEnergy(int teacherIndex)
        {
            int remaining = _validTeachers[teacherIndex].EnergyPerWeek;
            bool[] affordable = PreviewAffordability();
            for (int slot = 0; slot < Timetable.SlotCount; slot++)
            {
                TeacherActionDefinition action = Timetable.ActionAt(slot);
                if (action != null && affordable[slot] && Timetable.TeacherOf(slot) == teacherIndex)
                {
                    remaining -= action.EnergyCost;
                }
            }

            return remaining;
        }

        /// <summary>Euros que coûteront les créneaux qui passent cette semaine.</summary>
        public int PlannedEuros()
        {
            int total = 0;
            bool[] affordable = PreviewAffordability();
            for (int slot = 0; slot < Timetable.SlotCount; slot++)
            {
                TeacherActionDefinition action = Timetable.ActionAt(slot);
                if (action != null && affordable[slot])
                {
                    total += action.EuroCost;
                }
            }

            return total;
        }

        /// <summary>Enchaîne plusieurs semaines (pratique pour tester un trimestre d'un coup).</summary>
        public void NextWeeks(int count)
        {
            for (int i = 0; i < count && !Clock.IsCycleOver && !IsGameOver; i++)
            {
                NextWeek();
            }
        }

        /// <summary>Vrai si l'élève d'indice donné est en train de décrocher, selon les réglages de l'Inspector.</summary>
        public bool IsAtRisk(int studentIndex) => _histories[studentIndex].IsAtRisk(_atRiskThreshold, _atRiskWeeks);

        // Joue les créneaux de la semaine dans l'ordre : ceux qui passent (énergie, budget) sont payés, et leur
        // effet s'applique à chaque élève présent (classe entière), multiplié par l'efficacité de lassitude (exercice 13). Les besoins changent AVANT la simulation, donc
        // la motivation réagit dès cette semaine. Renvoie les plans de travail de la semaine, et compte les cours
        // joués et sautés (faute d'énergie ou d'argent) pour le bilan.
        private List<StudyPlan> PlayTimetable(out int lessonsPlayed, out int lessonsSkipped)
        {
            lessonsPlayed = 0;
            lessonsSkipped = 0;
            bool[] affordable = PreviewAffordability();
            var weekPlans = new List<StudyPlan>(_plans);

            for (int slot = 0; slot < Timetable.SlotCount; slot++)
            {
                TeacherActionDefinition action = Timetable.ActionAt(slot);
                if (action == null)
                {
                    continue;
                }

                if (!affordable[slot])
                {
                    lessonsSkipped++;
                    continue;
                }

                lessonsPlayed++;
                Budget.TrySpend(action.EuroCost); // passe forcément : l'aperçu l'a vérifié dans le même ordre
                TeacherActionEffect effect = action.CreateEffect();
                // Lassitude : la 2e utilisation d'une même action (cette semaine ou la précédente) rapporte moins.
                float efficiency = Fatigue.Use(action);
                if (QuizBonusActive)
                {
                    efficiency *= 1f + _quizBonus; // mini-exercice d'allemand réussi cette semaine
                }

                for (int i = 0; i < _studentStates.Count; i++)
                {
                    if (_hasLeft[i])
                    {
                        continue; // parti : les profs ne s'occupent plus de lui
                    }

                    _teacherActionRule.ApplyToStudent(_studentStates[i], effect, efficiency);
                    weekPlans[i] = _teacherActionRule.ExtendPlan(weekPlans[i], effect, efficiency);
                }
            }

            Fatigue.EndWeek(); // les actions laissées de côté cette semaine récupèrent
            QuizBonusActive = false; // le bonus ne vaut que pour une semaine
            return weekPlans;
        }

        private WeekTimetable<TeacherActionDefinition> CreateTimetable()
        {
            var slotTeachers = new List<int>();
            if (_timetable != null)
            {
                foreach (TimetableSlotDefinition slot in _timetable.Slots)
                {
                    int teacherIndex = slot.Teacher != null ? _validTeachers.IndexOf(slot.Teacher) : -1;
                    if (teacherIndex < 0)
                    {
                        Debug.LogWarning($"GameLoop : créneau « {slot.Label} » ignoré, son prof n'est pas dans la liste des profs.", this);
                        continue;
                    }

                    slotTeachers.Add(teacherIndex);
                    _slotLabels.Add(slot.Label);
                }
            }

            if (slotTeachers.Count == 0)
            {
                // Pas d'emploi du temps : un créneau par prof, pour que le jeu reste jouable.
                for (int t = 0; t < _validTeachers.Count; t++)
                {
                    slotTeachers.Add(t);
                    _slotLabels.Add($"Cours {t + 1}");
                }
            }

            if (slotTeachers.Count == 0)
            {
                slotTeachers.Add(0); // aucun prof du tout : un créneau factice, jamais rempli
                _slotLabels.Add("—");
            }

            return new WeekTimetable<TeacherActionDefinition>(slotTeachers);
        }

        private List<SlotCost> SlotCosts()
        {
            var costs = new List<SlotCost>(Timetable.SlotCount);
            for (int slot = 0; slot < Timetable.SlotCount; slot++)
            {
                TeacherActionDefinition action = Timetable.ActionAt(slot);
                int teacher = Timetable.TeacherOf(slot);
                costs.Add(action == null ? SlotCost.Empty(teacher) : new SlotCost(teacher, action.EnergyCost, action.EuroCost));
            }

            return costs;
        }

        private List<int> TeacherEnergies()
        {
            var energies = new List<int>(_validTeachers.Count);
            foreach (TeacherDefinition teacher in _validTeachers)
            {
                energies.Add(teacher.EnergyPerWeek);
            }

            // Aucun prof : une énergie factice pour le créneau factice (il reste vide de toute façon).
            if (energies.Count == 0)
            {
                energies.Add(1);
            }

            return energies;
        }

        // Les frais passent avant tout : s'ils ne peuvent pas être payés en entier, on vide la caisse.
        private void PayRunningCosts()
        {
            if (!Budget.TrySpend(_weeklyRunningCost))
            {
                Budget.TrySpend(Budget.Euros);
            }
        }

        // Le bilan ne parle que des élèves encore dans la section (les partis sont simulés, mais hors jeu).
        private List<StudentWeekReport> ReportsOfRemainingStudents()
        {
            var reports = new List<StudentWeekReport>();
            for (int i = 0; i < LastReports.Count; i++)
            {
                if (!_hasLeft[i])
                {
                    reports.Add(LastReports[i]);
                }
            }

            return reports;
        }

        // Simplification du proto : un élève parti continue d'être simulé (les index restent stables pour
        // la vue et le panneau de debug), mais il ne reçoit plus d'actions et ne compte plus pour la fin de partie.
        private void CheckDropouts()
        {
            for (int i = 0; i < _studentStates.Count; i++)
            {
                if (_hasLeft[i] || !_histories[i].IsAtRisk(_atRiskThreshold, _dropoutWeeks))
                {
                    continue;
                }

                _hasLeft[i] = true;
                DropoutCount++;
                StudentLeft?.Invoke(i);
            }
        }

        // Fin de trimestre : on juge AVANT la dotation, sinon un budget à 0 serait aussitôt renfloué.
        private void HandleTermEnded(int term)
        {
            if (IsGameOver || _studentStates.Count == 0) // sans élèves, pas de partie à juger
            {
                Budget.Add(_termGrant);
                return;
            }

            GameOutcome outcome = new EndConditionEvaluator(_endConditionSettings)
                .EvaluateDuringCycle(Budget.Euros, _studentStates.Count, DropoutCount);
            if (outcome != GameOutcome.InProgress)
            {
                EndGame(outcome);
                return;
            }

            Budget.Add(_termGrant);
        }

        // Fin de la Terminale : l'Abitur, pour les élèves restants seulement.
        private void HandleCycleEnded()
        {
            if (IsGameOver)
            {
                return;
            }

            if (_studentStates.Count == 0)
            {
                EndGame(GameOutcome.EndedWithoutVictory);
                return;
            }

            var remaining = new List<StudentState>();
            for (int i = 0; i < _studentStates.Count; i++)
            {
                if (!_hasLeft[i])
                {
                    remaining.Add(_studentStates[i]);
                }
            }

            EndGame(new EndConditionEvaluator(_endConditionSettings)
                .EvaluateFinal(remaining, _studentStates.Count, new AbiturRule(_abiturSettings)));
        }

        private void EndGame(GameOutcome outcome)
        {
            Outcome = outcome;
            GameEnded?.Invoke(outcome);
        }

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
