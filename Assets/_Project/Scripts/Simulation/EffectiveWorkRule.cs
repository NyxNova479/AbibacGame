using System;

namespace AbibacGame.Simulation
{
    /// <summary>
    /// EXERCICE 1 — à implémenter par Mathis.
    /// Les tests de EffectiveWorkRuleTests (Assets/Tests/EditMode) sont rouges tant que
    /// les deux méthodes ci-dessous lancent NotImplementedException. Objectif : tout passer au vert.
    ///
    /// Règle du GDD : travail effectif = heures × motivation × énergie × facteur de stress.
    /// Motivation et énergie sont des jauges 0–100 : pense à les ramener entre 0 et 1.
    ///
    /// Le facteur de stress est une « courbe en cloche » simplifiée, en deux segments droits :
    ///   - de stress 0 à OptimalStress : monte linéairement de 1 à (1 + PeakBonus) ;
    ///   - de OptimalStress à 100 : descend linéairement de (1 + PeakBonus) à MaxStressFactor.
    ///
    /// Indices : une interpolation linéaire, c'est a + (b - a) * t avec t entre 0 et 1.
    /// Unity a Mathf.Lerp, mais ici on reste en C# pur : écris-la toi-même ou utilise Math.
    /// Plus tard, on remplacera ces deux segments par une AnimationCurve réglable dans l'éditeur.
    /// </summary>
    public sealed class EffectiveWorkRule
    {
        private readonly EffectiveWorkSettings _settings;

        public EffectiveWorkRule(EffectiveWorkSettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        /// <summary>Multiplicateur de travail selon le stress (0–100).</summary>
        public float StressFactor(float stress)
        {
            // TODO (Mathis) : implémenter la courbe décrite plus haut.
            /// Le facteur de stress est une « courbe en cloche » simplifiée, en deux segments droits :
            ///   - de stress 0 à OptimalStress : monte linéairement de 1 à (1 + PeakBonus) ;
            ///   - de OptimalStress à 100 : descend linéairement de (1 + PeakBonus) à MaxStressFactor.
            /// Indices : une interpolation linéaire, c'est a + (b - a) * t avec t entre 0 et 1.s
            if (stress < 0 || stress > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(stress), "Stress must be between 0 and 100.");
            }

            float effectiveStress = stress;
            float t = 0f;
            if (stress <= _settings.OptimalStress)
            {
                t = stress / _settings.OptimalStress;
                effectiveStress = 1f + (1f + _settings.PeakBonus - 1f) * t;
            }
            else
            {
                t = (stress - _settings.OptimalStress) / (100f - _settings.OptimalStress);
                effectiveStress = (1f + _settings.PeakBonus - 1f) + (_settings.MaxStressFactor - (1f + _settings.PeakBonus - 1f)) * t;
            }

            return effectiveStress;
        }

        /// <summary>
        /// Heures de travail réellement utiles cette semaine.
        /// Lance ArgumentOutOfRangeException si studyHours est négatif.
        /// </summary>
        public float Compute(StudentState student, float studyHours)
        {
            // TODO (Mathis) : valider studyHours, puis combiner heures, motivation, énergie et StressFactor.
            if (studyHours < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(studyHours), "studyHours cannot be negative.");
            }

            float effectiveHours = studyHours * Math.Clamp(student.Motivation,0,1) * Math.Clamp(student.Energy,0,1) * StressFactor(student.Stress);
            return effectiveHours;
        }
    }
}
