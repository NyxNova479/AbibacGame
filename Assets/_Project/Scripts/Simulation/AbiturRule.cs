using System;

namespace AbibacGame.Simulation
{
    /// <summary>
    /// EXERCICE 7a — à implémenter par Mathis.
    /// La note de l'Abitur d'un élève, sur 20 :
    ///   note = moyenne(niveau d'allemand, niveau d'histoire) − pénalité de stress
    ///   pénalité de stress = (stress − seuil) × pénalité par point, seulement si stress > seuil (sinon 0)
    /// La note ne descend jamais sous 0. L'élève réussit si note ≥ note de passage.
    ///
    /// Pas d'aléa pour l'instant (le GDD en prévoit « un peu ») : une règle déterministe se teste facilement.
    /// On ajoutera l'aléa plus tard en le passant en paramètre, sans casser ces tests.
    /// </summary>
    public sealed class AbiturRule
    {
        private readonly AbiturSettings _settings;

        public AbiturRule(AbiturSettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        public float ComputeScore(StudentState student)
        {

            // Si stress bas, la pénalité est nulle. Si stress haut, la pénalité est positive et soustraite de la moyenne des niveaux.
            if(student == null) throw new ArgumentNullException(nameof(student));
            float averageLevel = (student.GermanLevel + student.HistoryLevel) / 2.0f;
            if(student.Stress <= _settings.StressThreshold)
            {
                return averageLevel;
            }
            else
            {
                float stressPenalty = (student.Stress - _settings.StressThreshold) * _settings.StressPenaltyPerPoint;
                float score = averageLevel - stressPenalty;
                return Math.Max(score, 0); // La note ne descend jamais sous 0
            }
        }

        public bool Passes(StudentState student)
        {

            if(student == null) throw new ArgumentNullException(nameof(student));
            float score = ComputeScore(student);
            
            if (score >= _settings.PassingScore)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
