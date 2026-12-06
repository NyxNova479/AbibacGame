using System;
using System.Collections.Generic;
using AbibacGame.Simulation;
using UnityEngine;

namespace AbibacGame.Core
{
    /// <summary>
    /// Point d'entrée de la partie dans la scène : crée le calendrier, les règles et les élèves,
    /// puis fait avancer le tout une semaine à la fois. C'est le seul endroit qui « branche »
    /// Core et Simulation ensemble (question 2 du brief de l'étape 3).
    ///
    /// Ordre d'une semaine : on SIMULE la semaine en cours, puis on AVANCE le calendrier.
    /// Ainsi la dernière semaine de Terminale est bien simulée avant CycleEnded.
    ///
    /// Astuce : les règles sont recréées à chaque semaine à partir des réglages de l'Inspector.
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

        [Header("Élèves (valeurs de départ)")]
        [SerializeField] private List<StudentSetup> _students = new List<StudentSetup>();

        private readonly List<StudentState> _studentStates = new List<StudentState>();
        private readonly List<StudyPlan> _plans = new List<StudyPlan>();

        public GameClock Clock { get; private set; }
        public int WeeksPerTerm => _weeksPerTerm;
        public IReadOnlyList<StudentState> Students => _studentStates;
        public IReadOnlyList<StudentWeekReport> LastReports { get; private set; } = Array.Empty<StudentWeekReport>();

        /// <summary>Une semaine vient d'être simulée (avant l'avance du calendrier).</summary>
        public event Action<IReadOnlyList<StudentWeekReport>> WeekSimulated;

        private void Awake()
        {
            Clock = new GameClock(_weeksPerTerm, _termsPerYear);

            foreach (StudentSetup setup in _students)
            {
                _studentStates.Add(setup.CreateState());
                _plans.Add(setup.CreatePlan());
            }
        }

        /// <summary>Simule la semaine en cours puis passe à la suivante. Sans effet si le cycle est fini.</summary>
        public void NextWeek()
        {
            if (Clock.IsCycleOver)
            {
                return;
            }

            LastReports = CreateSimulator().SimulateWeek(_studentStates, _plans);
            WeekSimulated?.Invoke(LastReports);
            Clock.AdvanceWeek();
        }

        /// <summary>Enchaîne plusieurs semaines (pratique pour tester un trimestre d'un coup).</summary>
        public void NextWeeks(int count)
        {
            for (int i = 0; i < count && !Clock.IsCycleOver; i++)
            {
                NextWeek();
            }
        }

        // Objets légers : les recréer chaque semaine garantit qu'ils lisent les réglages actuels de l'Inspector.
        private WeekSimulator CreateSimulator() => new WeekSimulator(
            new EffectiveWorkRule(_effectiveWorkSettings),
            new ProgressRule(_progressSettings),
            new MotivationRule(_motivationSettings));

        // Appelée par Unity quand on ajoute le composant (ou via le menu « Reset ») :
        // remplit une classe d'exemple de 6 élèves aux profils variés.
        private void Reset()
        {
            _students = new List<StudentSetup>
            {
                //                name      motiv comp  auto  appart énergie stress all.  hist. h.all h.hist
                new StudentSetup("Lena",   70f,  65f,  60f,  70f,   80f,    35f,   13f,  12f,  6f,   5f),
                new StudentSetup("Tom",    40f,  35f,  45f,  60f,   70f,    20f,   8f,   9f,   3f,   3f),
                new StudentSetup("Inès",   60f,  70f,  50f,  40f,   60f,    65f,   14f,  15f,  8f,   8f),
                new StudentSetup("Jonas",  55f,  50f,  70f,  55f,   90f,    25f,   11f,  10f,  5f,   4f),
                new StudentSetup("Chloé",  30f,  30f,  35f,  30f,   40f,    50f,   7f,   8f,   4f,   4f),
                new StudentSetup("Malik",  50f,  55f,  55f,  75f,   75f,    40f,   10f,  12f,  5f,   6f),
            };
        }
    }
}
