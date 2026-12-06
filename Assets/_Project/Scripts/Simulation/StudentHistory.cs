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

        /// <summary>Nombre de semaines enregistrées.</summary>
        public int Count => throw new NotImplementedException("Exercice 4a : Count");

        /// <summary>Photo de la semaine d'indice donné (0 = la plus ancienne).</summary>
        public StudentSnapshot this[int index] => throw new NotImplementedException("Exercice 4a : indexeur");

        /// <summary>Ajoute une photo de l'état actuel de l'élève. ArgumentNullException si student est null.</summary>
        public void Record(StudentState student)
        {
            // TODO (Mathis) : utiliser StudentSnapshot.From.
            throw new NotImplementedException("Exercice 4a : Record");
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
            throw new NotImplementedException("Exercice 4a : MotivationTrend");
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
            throw new NotImplementedException("Exercice 4a : IsAtRisk");
        }
    }
}
