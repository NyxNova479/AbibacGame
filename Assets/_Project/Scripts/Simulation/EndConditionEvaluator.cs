using System;
using System.Collections.Generic;

namespace AbibacGame.Simulation
{
    /// <summary>
    /// EXERCICE 7b — à implémenter par Mathis.
    /// Décide si la partie continue, est gagnée ou perdue. Deux moments :
    ///
    /// 1. EvaluateDuringCycle, à chaque fin de trimestre :
    ///    - budget à 0 → DefeatBudget (vérifié EN PREMIER : si les deux défaites arrivent ensemble, c'est le budget) ;
    ///    - décrochés > MaxDropoutRatio × taille de la classe de départ → DefeatDropouts ;
    ///    - sinon InProgress.
    ///
    /// 2. EvaluateFinal, après l'Abitur, sur les élèves RESTANTS (les décrochés ne passent pas l'examen) :
    ///    - réussites > VictoryPassRatio × taille de la classe de DÉPART (un décroché compte comme un échec) ;
    ///    - ET motivation moyenne des restants ≥ VictoryMinAverageMotivation ;
    ///    - les deux → Victory, sinon EndedWithoutVictory. Aucun élève restant → EndedWithoutVictory.
    ///
    /// Attention aux comparaisons : « plus de » = strictement (&gt;), « au moins » = (&gt;=). Les tests vérifient
    /// pile les cas limites, comme l'off-by-one de l'exercice 3a.
    /// Validation : classe de départ ≤ 0, budget ou décrochés négatifs → ArgumentOutOfRangeException ;
    /// liste ou règle null → ArgumentNullException.
    /// </summary>
    public sealed class EndConditionEvaluator
    {
        private readonly EndConditionSettings _settings;

        public EndConditionEvaluator(EndConditionSettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        public GameOutcome EvaluateDuringCycle(int budgetEuros, int initialClassSize, int dropoutCount)
        {
            
            if (initialClassSize <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(initialClassSize), "Initial class size must be greater than 0.");
            }
            if (budgetEuros < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(budgetEuros), "Budget cannot be negative.");
            }
            if (dropoutCount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(dropoutCount), "Dropout count cannot be negative.");
            }
            if (budgetEuros == 0)
            {
                return GameOutcome.DefeatBudget;
            }
            float dropoutRatio = (float)dropoutCount / initialClassSize;
            if (dropoutRatio > _settings.MaxDropoutRatio)
            {
                return GameOutcome.DefeatDropouts;
            }
            return GameOutcome.InProgress;
        }

        public GameOutcome EvaluateFinal(IReadOnlyList<StudentState> remainingStudents, int initialClassSize, AbiturRule abitur)
        {
            
            if (remainingStudents == null)
            {
                throw new ArgumentNullException(nameof(remainingStudents));
            }
            if (abitur == null)
            {
                throw new ArgumentNullException(nameof(abitur));
            }
            if (initialClassSize <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(initialClassSize), "Initial class size must be greater than 0.");
            }
            int successCount = 0;
            float totalMotivation = 0;
            foreach (var student in remainingStudents)
            {
                if (abitur.Passes(student))
                {
                    successCount++;
                }
                totalMotivation += student.Motivation;
            }
            float averageMotivation = remainingStudents.Count > 0 ? totalMotivation / remainingStudents.Count : 0;
            bool hasEnoughSuccesses = successCount > _settings.VictoryPassRatio * initialClassSize;
            bool hasEnoughMotivation = averageMotivation >= _settings.VictoryMinAverageMotivation;
            if (hasEnoughSuccesses && hasEnoughMotivation)
            {
                return GameOutcome.Victory;
            }
            else
            {
                return GameOutcome.EndedWithoutVictory;
            }
        }
    }
}
