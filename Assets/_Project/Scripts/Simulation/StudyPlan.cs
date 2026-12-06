using System;

namespace AbibacGame.Simulation
{
    /// <summary>
    /// Heures de travail prévues pour un élève sur une semaine.
    /// Provisoire : à l'étape 6, ce sont les actions des profs qui fourniront ces heures.
    /// readonly struct = petite valeur immuable, copiée plutôt que partagée.
    /// </summary>
    public readonly struct StudyPlan
    {
        public StudyPlan(float germanHours, float historyHours)
        {
            if (germanHours < 0f) throw new ArgumentOutOfRangeException(nameof(germanHours));
            if (historyHours < 0f) throw new ArgumentOutOfRangeException(nameof(historyHours));

            GermanHours = germanHours;
            HistoryHours = historyHours;
        }

        public float GermanHours { get; }
        public float HistoryHours { get; }
    }
}
