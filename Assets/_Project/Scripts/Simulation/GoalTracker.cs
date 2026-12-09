using System;

namespace AbibacGame.Simulation
{
    /// <summary>
    /// Suit un objectif semaine après semaine : « valeur ≥ seuil pendant N semaines D'AFFILÉE ».
    /// Une semaine sous le seuil remet la série à zéro. Une fois atteint, l'objectif le reste
    /// (ce qu'il a débloqué ne se reperd pas).
    /// </summary>
    public sealed class GoalTracker
    {
        public GoalTracker(float threshold, int weeksRequired)
        {
            if (weeksRequired < 1) throw new ArgumentOutOfRangeException(nameof(weeksRequired));
            Threshold = threshold;
            WeeksRequired = weeksRequired;
        }

        public float Threshold { get; }
        public int WeeksRequired { get; }

        /// <summary>Semaines d'affilée au-dessus du seuil (plafonné à WeeksRequired une fois atteint).</summary>
        public int Streak { get; private set; }

        public bool IsReached { get; private set; }

        /// <summary>Avancement entre 0 et 1 (pour une barre de progression).</summary>
        public float Progress => IsReached ? 1f : (float)Streak / WeeksRequired;

        /// <summary>Enregistre la valeur de la semaine. Vrai UNIQUEMENT la semaine où l'objectif devient atteint.</summary>
        public bool Record(float value)
        {
            if (IsReached)
            {
                return false;
            }

            Streak = value >= Threshold ? Streak + 1 : 0;
            if (Streak >= WeeksRequired)
            {
                IsReached = true;
                return true;
            }

            return false;
        }
    }
}
