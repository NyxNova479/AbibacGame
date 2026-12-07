using UnityEngine;

namespace AbibacGame.UI
{
    /// <summary>
    /// Couleur d'un élève dans la vue de classe selon sa motivation : on « lit la classe » d'un coup d'œil.
    /// Dégradé en deux segments, comme le StressFactor de l'exercice 1 :
    ///   - de 0 à 50 : de low à mid ;
    ///   - de 50 à 100 : de mid à high.
    /// Une motivation hors de 0–100 est ramenée dans l'intervalle.
    /// </summary>
    public static class MotivationPalette
    {
        private const float Midpoint = 50f;

        public static Color Evaluate(float motivation, Color low, Color mid, Color high)
        {
            // Color.Lerp borne déjà t entre 0 et 1 : -10 donne t < 0, donc low ; 150 donne t > 1, donc high.
            // Pas besoin de cas particuliers pour 0, 50, 100 ni pour les valeurs hors intervalle.
            if (motivation < Midpoint)
            {
                return Color.Lerp(low, mid, motivation / Midpoint);
            }

            return Color.Lerp(mid, high, (motivation - Midpoint) / Midpoint);
        }
    }
}
