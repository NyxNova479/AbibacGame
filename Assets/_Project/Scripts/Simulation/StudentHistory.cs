using System;
using System.Collections.Generic;

namespace AbibacGame.Simulation
{
    /// <summary>
    /// EXERCICE 4a — à implémenter par Mathis.
    /// Historique semaine par semaine d'un élève. Il sert à deux choses du GDD :
    ///   - « Lire la classe » : montrer au joueur des tendances (la motivation monte-t-elle ?) plutôt que des chiffres bruts ;
    ///   - le décrochage : un élève dont la motivation reste sous un seuil plusieurs semaines d'affilée est « à risque ».
    ///
    /// Indice : une List&lt;StudentSnapshot&gt; privée suffit pour tout stocker.
    /// </summary>
    public sealed class StudentHistory
    {
        // TODO (Mathis) : déclarer le stockage des photos.
        private List<StudentSnapshot> snapshots = new List<StudentSnapshot>();

        /// <summary>Nombre de semaines enregistrées.</summary>
        public int Count => snapshots.Count;

        /// <summary>Photo de la semaine d'indice donné (0 = la plus ancienne).</summary>
        public StudentSnapshot this[int index] => snapshots[index];

        /// <summary>Ajoute une photo de l'état actuel de l'élève. ArgumentNullException si student est null.</summary>
        public void Record(StudentState student)
        {
            // TODO (Mathis) : utiliser StudentSnapshot.From.
            if(student == null)
                throw new ArgumentNullException(nameof(student));



            snapshots.Add(StudentSnapshot.From(student));
        }

        /// <summary>
        /// Variation de motivation sur les <paramref name="weeks"/> dernières semaines :
        /// motivation de la dernière photo − motivation de la photo prise <paramref name="weeks"/> semaines avant.
        ///   - Moins de 2 photos : 0 (pas de tendance possible).
        ///   - Pas assez d'historique pour remonter aussi loin : on compare avec la plus ancienne photo.
        ///   - weeks &lt; 1 : ArgumentOutOfRangeException.
        /// Exemple : photos 40, 50, 45, 60 ; MotivationTrend(2) = 60 − 50 = +10.
        /// </summary>
        public float MotivationTrend(int weeks)
        {
            // TODO (Mathis)
            if (weeks < 1)
                throw new ArgumentOutOfRangeException(nameof(weeks), "weeks must be at least 1.");
            if (snapshots.Count < 2)
                return 0;

            float lastSnapshotMotivation = snapshots[snapshots.Count - 1].Motivation;
            float previousSnapshotMotivation = snapshots[Math.Max(0, snapshots.Count - 1 - weeks)].Motivation;
            return lastSnapshotMotivation - previousSnapshotMotivation;
        }

        /// <summary>
        /// Vrai si la motivation est STRICTEMENT sous <paramref name="threshold"/> sur chacune des
        /// <paramref name="consecutiveWeeks"/> dernières photos.
        ///   - Moins de photos que consecutiveWeeks : faux (on ne juge pas trop tôt).
        ///   - consecutiveWeeks &lt; 1 : ArgumentOutOfRangeException.
        /// </summary>
        public bool IsAtRisk(float threshold, int consecutiveWeeks)
        {
            // TODO (Mathis)
            if (consecutiveWeeks < 1)
                throw new ArgumentOutOfRangeException(nameof(consecutiveWeeks), "consecutiveWeeks must be at least 1.");
            if (snapshots.Count < consecutiveWeeks)
                return false;
            for (int i = 1; i <= consecutiveWeeks; i++)
            {
                if (snapshots[snapshots.Count - i].Motivation >= threshold)
                    return false;
            }
            return true;
        }
    }
}
