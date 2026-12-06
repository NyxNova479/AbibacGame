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
            if(student == null)
            {
                throw new ArgumentNullException(nameof(student), "L'élève ne peut pas être null.");
            }


            float motivationBefore = student.Motivation;
            float effectiveGermanHours = _workRule.Compute(student, plan.GermanHours);
            float effectiveHistoryHours = _workRule.Compute(student, plan.HistoryHours);

            float totalLevelGain = _progressRule.ApplyWeek(student, effectiveGermanHours, effectiveHistoryHours);
            
            _motivationRule.Apply(student);

            return new StudentWeekReport(student.Name, totalLevelGain, motivationBefore, student.Motivation);
        }

        /// <summary>
        /// Simule une semaine pour toute la classe : students[i] suit plans[i].
        /// Renvoie un rapport par élève, dans le même ordre.
        /// Lance ArgumentException si les deux listes n'ont pas la même taille.
        /// </summary>
        public IReadOnlyList<StudentWeekReport> SimulateWeek(IReadOnlyList<StudentState> students, IReadOnlyList<StudyPlan> plans)
        {

            foreach (var student in students)
            {
                if (student == null)
                {
                    throw new ArgumentNullException(nameof(students), "La liste des élèves ne peut pas contenir d'élément null.");
                }
            }

            if (students.Count != plans.Count)
            {
                throw new ArgumentException("Les listes des élèves et des plans d'étude doivent avoir la même taille.");
            }

            var reports = new List<StudentWeekReport>(students.Count);
            for (int i = 0; i < students.Count; i++)
            {
                var report = SimulateStudent(students[i], plans[i]);
                reports.Add(report);
            }
            return reports;
        }
    }
}
