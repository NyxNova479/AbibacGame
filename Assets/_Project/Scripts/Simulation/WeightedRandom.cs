using System;
using System.Collections.Generic;

namespace AbibacGame.Simulation
{
    /// <summary>
    /// Tirage pondéré : chaque élément a un poids, et sa chance d'être tiré est proportionnelle à ce poids.
    /// Poids 2 = deux fois plus de chances que poids 1 ; poids 0 = jamais tiré.
    /// Méthode : on tire un nombre entre 0 et la somme des poids, puis on avance dans la liste en retirant
    /// les poids un à un ; l'élément où l'on « tombe sous zéro » est le gagnant.
    /// </summary>
    public static class WeightedRandom
    {
        /// <summary>Indice tiré, ou -1 si aucun poids n'est strictement positif.</summary>
        public static int PickIndex(IReadOnlyList<float> weights, Random random)
        {
            if (weights == null) throw new ArgumentNullException(nameof(weights));
            if (random == null) throw new ArgumentNullException(nameof(random));

            double total = 0d;
            int lastPositive = -1;
            for (int i = 0; i < weights.Count; i++)
            {
                if (weights[i] > 0f)
                {
                    total += weights[i];
                    lastPositive = i;
                }
            }

            if (lastPositive < 0)
            {
                return -1;
            }

            double roll = random.NextDouble() * total;
            for (int i = 0; i < weights.Count; i++)
            {
                if (weights[i] <= 0f)
                {
                    continue;
                }

                roll -= weights[i];
                if (roll < 0d)
                {
                    return i;
                }
            }

            return lastPositive; // arrondis des flottants : on retombe sur le dernier élément possible
        }
    }
}
