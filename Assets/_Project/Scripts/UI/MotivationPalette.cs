using UnityEngine;

namespace AbibacGame.UI
{
    /// <summary>
    /// EXERCICE 5b — à implémenter par Mathis.
    /// Couleur d'un élève dans la vue de classe selon sa motivation : on « lit la classe » d'un coup d'œil.
    /// Dégradé en deux segments, comme ton StressFactor de l'exercice 1 :
    ///   - de 0 à 50 : de low à mid ;
    ///   - de 50 à 100 : de mid à high.
    /// Une motivation hors de 0–100 est ramenée dans l'intervalle.
    ///
    /// Indice : Color.Lerp(a, b, t) fait l'interpolation canal par canal (r, g, b, a). Tout le travail,
    /// comme à l'exercice 1, c'est de calculer t pour chaque segment.
    /// </summary>
    public static class MotivationPalette
    {
        public static Color Evaluate(float motivation, Color low, Color mid, Color high)
        {

            if (motivation == 0)
            {
                return low;
            }
            else if (motivation == 50)
            {
                return mid;
            }
            else if (motivation == 100)
            {
                return high;
            }
            else if (motivation < 0)
            {
                return low;
            }
            else if (motivation > 100)
            {
                return high;
            }
            else if (motivation < 50)
            {
                float t = motivation / 50f;
                return Color.Lerp(low, mid, t);
            }
            else // motivation > 50
            {
                float t = (motivation - 50f) / 50f;
                return Color.Lerp(mid, high, t);
            }
        }
    }
}
