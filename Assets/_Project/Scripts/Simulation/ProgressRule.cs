using System;

namespace AbibacGame.Simulation
{
    /// <summary>
    /// EXERCICE 2 — à implémenter par Mathis.
    /// Ferme la boucle centrale du GDD : travail → niveaux → compétence perçue → motivation → travail.
    ///
    /// 1. Gain de niveau, avec rendements décroissants (plus on est fort, plus progresser est dur) :
    ///      gain = heures × LevelGainPerHour × (LevelMax − niveau) / LevelMax
    ///    Exemple : 10 h, 0.1 par heure, niveau 10 sur 20 → 10 × 0.1 × 0.5 = 0.5 point.
    ///    On calcule ce gain séparément pour l'allemand et pour l'histoire.
    ///
    /// 2. Compétence perçue, selon le gain total de la semaine (allemand + histoire) :
    ///      - gain total >= StagnationThreshold : compétence += gain total × CompetencePerLevelPoint
    ///      - sinon (stagnation) : compétence −= StagnationPenalty
    ///
    /// 3. ApplyWeek renvoie le gain total, utile plus tard pour le bilan de la semaine.
    ///
    /// Questions de design à te poser une fois les tests verts :
    ///   - Pourquoi des rendements décroissants ? Que se passerait-il sans eux en fin de Terminale ?
    ///   - Qu'arrive-t-il à un élève qui stagne plusieurs semaines, avec MotivationRule ? Est-ce le décrochage du GDD ?
    /// </summary>
    public sealed class ProgressRule
    {
        private readonly ProgressSettings _settings;

        public ProgressRule(ProgressSettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        /// <summary>
        /// Points de niveau gagnés pour un nombre d'heures de travail effectif, depuis un niveau donné.
        /// Lance ArgumentOutOfRangeException si effectiveHours est négatif.
        /// </summary>
        public float ComputeLevelGain(float currentLevel, float effectiveHours)
        {
            // TODO (Mathis) : étape 1.
            if (effectiveHours < 0)
            { 
                throw new ArgumentOutOfRangeException(nameof(effectiveHours), "Effective hours must be non-negative.");
            }
            float LevelMax = 20f;
            float gain = effectiveHours * _settings.LevelGainPerHour * (LevelMax - currentLevel) / LevelMax;
            return gain;
        }

        /// <summary>
        /// Applique une semaine de travail : met à jour les deux niveaux et la compétence perçue.
        /// Renvoie le gain total de niveau (allemand + histoire).
        /// </summary>
        public float ApplyWeek(StudentState student, float effectiveGermanHours, float effectiveHistoryHours)
        {
            // TODO (Mathis) : étapes 1 à 3, en réutilisant ComputeLevelGain.
            if (effectiveGermanHours < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(effectiveGermanHours), "Effective German hours must be non-negative.");
            }
            else
            {
                if (effectiveHistoryHours < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(effectiveHistoryHours), "Effective History hours must be non-negative.");
                }
                else
                {
                    float germanLevelGain = ComputeLevelGain(student.GermanLevel, effectiveGermanHours);
                    float historyLevelGain = ComputeLevelGain(student.HistoryLevel, effectiveHistoryHours);
                    float totalLevelGain = germanLevelGain + historyLevelGain;
                    student.GermanLevel += germanLevelGain;
                    student.HistoryLevel += historyLevelGain;
                    if (totalLevelGain >= _settings.StagnationThreshold)
                    {
                        student.Competence += totalLevelGain * _settings.CompetencePerLevelPoint;
                    }
                    else
                    {
                        student.Competence -= _settings.StagnationPenalty;
                    }
                    return totalLevelGain;
                }
            }
        }
    }
}
