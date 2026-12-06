using System;
using System.Collections.Generic;

namespace AbibacGame.Simulation
{
    /// <summary>
    /// Enchaîne les règles de simulation pour une semaine.
    ///
    /// Choix retenus (questions du brief) :
    ///   - Q1, ordre : travail → progression → motivation. La motivation réagit aux progrès DE CETTE semaine,
    ///     donc le joueur voit la cause et l'effet dans le même bilan. L'inverse décalerait tout d'une semaine.
    ///   - Q3, deux matières : on appelle EffectiveWorkRule.Compute une fois par matière. C'est plus simple,
    ///     et plus tard chaque matière pourra avoir ses propres modificateurs (relation avec le prof…).
    ///   - Q4, retour : un StudentWeekReport par élève.
    ///
    /// EXERCICE 3b — à implémenter par Mathis : SimulateStudent puis SimulateWeek.
    /// </summary>
    public sealed class WeekSimulator
    {
        private readonly EffectiveWorkRule _workRule;
        private readonly ProgressRule _progressRule;
        private readonly MotivationRule _motivationRule;

        public WeekSimulator(EffectiveWorkRule workRule, ProgressRule progressRule, MotivationRule motivationRule)
        {
            _workRule = workRule ?? throw new ArgumentNullException(nameof(workRule));
            _progressRule = progressRule ?? throw new ArgumentNullException(nameof(progressRule));
            _motivationRule = motivationRule ?? throw new ArgumentNullException(nameof(motivationRule));
        }

        /// <summary>
        /// Simule une semaine pour un élève :
        ///   1. mémoriser la motivation de départ ;
        ///   2. heures effectives d'allemand et d'histoire (EffectiveWorkRule, une fois par matière) ;
        ///   3. progression (ProgressRule.ApplyWeek), qui renvoie le gain total ;
        ///   4. motivation (MotivationRule.Apply) ;
        ///   5. renvoyer un StudentWeekReport.
        /// Lance ArgumentNullException si student est null.
        /// </summary>
        public StudentWeekReport SimulateStudent(StudentState student, StudyPlan plan)
        {
            // TODO (Mathis) : exercice 3b.
            throw new NotImplementedException("Exercice 3b : SimulateStudent");
        }

        /// <summary>
        /// Simule une semaine pour toute la classe : students[i] suit plans[i].
        /// Renvoie un rapport par élève, dans le même ordre.
        /// Lance ArgumentException si les deux listes n'ont pas la même taille.
        /// </summary>
        public IReadOnlyList<StudentWeekReport> SimulateWeek(IReadOnlyList<StudentState> students, IReadOnlyList<StudyPlan> plans)
        {
            // TODO (Mathis) : exercice 3b, en réutilisant SimulateStudent.
            throw new NotImplementedException("Exercice 3b : SimulateWeek");
        }
    }
}
