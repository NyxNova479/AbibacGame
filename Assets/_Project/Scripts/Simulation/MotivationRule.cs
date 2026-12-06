using System;

namespace AbibacGame.Simulation
{
    /// <summary>
    /// Règle « exemple » entièrement implémentée : la motivation découle des trois besoins
    /// (compétence, autonomie, appartenance), pénalisée quand l'énergie est basse.
    ///
    /// Idée de design : la motivation ne saute pas directement à sa cible, elle s'en rapproche
    /// d'une fraction chaque semaine (inertie). Le joueur voit donc une tendance, pas un yo-yo.
    /// </summary>
    public sealed class MotivationRule
    {
        private readonly MotivationSettings _settings;

        public MotivationRule(MotivationSettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        /// <summary>Motivation vers laquelle l'élève tend, d'après son état actuel.</summary>
        public float ComputeTarget(StudentState student)
        {
            float needs = (student.Competence + student.Autonomy + student.Belonging) / 3f;

            float energyPenalty = 0f;
            if (student.Energy < _settings.LowEnergyThreshold)
            {
                energyPenalty = (_settings.LowEnergyThreshold - student.Energy) * _settings.LowEnergyPenaltyPerPoint;
            }

            return Math.Clamp(needs - energyPenalty, StudentState.GaugeMin, StudentState.GaugeMax);
        }

        /// <summary>Applique une semaine : la motivation comble une partie de l'écart à sa cible.</summary>
        public void Apply(StudentState student)
        {
            float target = ComputeTarget(student);
            student.Motivation += (target - student.Motivation) * _settings.AdjustmentRate;
        }
    }
}
