using System;
using System.Collections.Generic;
using UnityEngine;

namespace AbibacGame.UI
{
    /// <summary>
    /// EXERCICE 12 — à implémenter par Mathis.
    /// Quel personnage est sous la souris ? On cherche, parmi des positions (élèves et profs, en unités monde),
    /// la plus PROCHE du curseur, à condition qu'elle soit à moins de `radius`. Pas besoin de collider ni de
    /// physique : un peu de géométrie suffit, et c'est testable sans lancer Unity.
    ///
    /// La vue (Claude) appelle FindClosest chaque frame avec les positions des personnages visibles, puis
    /// affiche la fiche (motivation, niveaux…) de celui qui est trouvé.
    ///
    /// Règles :
    ///   - renvoie l'INDICE du point le plus proche du curseur, ou -1 si aucun point n'est à distance ≤ radius ;
    ///   - un point exactement à `radius` compte (≤) ;
    ///   - en cas d'égalité de distance, le premier de la liste gagne ;
    ///   - points null → ArgumentNullException ; radius négatif → ArgumentOutOfRangeException.
    ///
    /// Méthode conseillée : une boucle for (on a besoin de l'indice), et deux variables locales :
    /// le meilleur indice trouvé (-1 au départ) et sa distance.
    /// Astuce de pro : compare les distances AU CARRÉ ((a − b).sqrMagnitude et radius * radius) :
    /// même résultat, sans racine carrée (Vector2.Distance en calcule une à chaque appel).
    /// </summary>
    public static class HoverPicker
    {
        public static int FindClosest(IReadOnlyList<Vector2> points, Vector2 cursor, float radius)
        {
            if (points == null) throw new ArgumentNullException(nameof(points));
            if (radius < 0f) throw new ArgumentOutOfRangeException(nameof(radius));

            int closestIndex = -1;
            // Tout en distances AU CARRÉ : on part du rayon au carré, puis on garde le d² du meilleur point.
            float bestDistanceSquared = radius * radius;
            for (int i = 0; i < points.Count; i++)
            {
                float distanceSquared = (points[i] - cursor).sqrMagnitude;
                // Premier point dans le rayon : « <= » (le bord compte). Ensuite : « < » strict, pour que
                // le premier de la liste gagne en cas d'égalité.
                bool better = closestIndex < 0 ? distanceSquared <= bestDistanceSquared : distanceSquared < bestDistanceSquared;
                if (better)
                {
                    closestIndex = i;
                    bestDistanceSquared = distanceSquared;
                }
            }

            return closestIndex;
        }
    }
}
