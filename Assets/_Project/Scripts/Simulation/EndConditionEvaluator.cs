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
            // TODO (Mathis)
            throw new NotImplementedException("Exercice 7b : EvaluateDuringCycle");
        }

        public GameOutcome EvaluateFinal(IReadOnlyList<StudentState> remainingStudents, int initialClassSize, AbiturRule abitur)
        {
            // TODO (Mathis)
            throw new NotImplementedException("Exercice 7b : EvaluateFinal");
        }
    }
}
