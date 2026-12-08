using System;
using System.Collections.Generic;
using UnityEngine;

namespace AbibacGame.UI
{
    /// <summary>
    /// EXERCICE 8a — à implémenter par Mathis.
    /// La ronde d'un prof dans la salle : une boucle de points de passage (waypoints) qu'il parcourt
    /// à vitesse constante. Le dernier point est relié au premier, la boucle est donc FERMÉE.
    ///
    /// Evaluate(distance) répond à « où est le prof après avoir marché `distance` unités depuis le premier point ? ».
    /// La vue n'a plus qu'à faire distance += vitesse × Time.deltaTime chaque frame : aucune physique,
    /// aucun état caché, et c'est testable sans lancer Unity.
    ///
    /// Méthode conseillée pour Evaluate :
    ///   1. ramener la distance dans [0, Length[ (le prof fait des tours) : regarde Mathf.Repeat ;
    ///   2. avancer segment par segment en retirant la longueur de chaque segment, jusqu'à celui qui contient la distance ;
    ///   3. dans ce segment, Vector2.Lerp(début, fin, distanceRestante / longueurDuSegment).
    /// Astuce : calcule les longueurs des segments UNE fois dans le constructeur (Vector2.Distance).
    /// </summary>
    public sealed class PatrolRoute
    {
        private readonly Vector2[] _waypoints;

        private readonly float _length;
        private readonly float[] _segmentLengths;

        public PatrolRoute(IReadOnlyList<Vector2> waypoints)
        {
            if (waypoints == null) throw new ArgumentNullException(nameof(waypoints));
            if (waypoints.Count < 2) throw new ArgumentException("Une ronde a besoin d'au moins deux points.", nameof(waypoints));


            // Copie défensive : si l'appelant modifie sa liste ensuite, notre ronde ne bouge pas.
            _waypoints = new Vector2[waypoints.Count];
            for (int i = 0; i < waypoints.Count; i++)
            {
                _waypoints[i] = waypoints[i];
            }

            // TODO (Mathis) : précalculer les longueurs des segments et la longueur totale.

            for (int i = 0; i < _waypoints.Length; i++)
            {
                int nextIndex = (i + 1) % _waypoints.Length;
                float segmentLength = Vector2.Distance(_waypoints[i], _waypoints[nextIndex]);
                _segmentLengths[i] = segmentLength;
                _length += segmentLength;
            }

        }

        /// <summary>Longueur totale de la boucle, segment de retour (dernier → premier) compris.</summary>
        public float Length
        {
            get { return _length; }
        }

        /// <summary>Position après avoir parcouru <paramref name="distance"/> depuis le premier point. Distance négative : erreur.</summary>
        public Vector2 Evaluate(float distance)
        {
            
            if (distance < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(distance), "Distance cannot be negative.");
            }
            // TODO (Mathis) : implémenter la logique décrite dans le commentaire de classe.

            // Ramener la distance dans [0, Length[
            float wrappedDistance = Mathf.Repeat(distance, _length);

            // Parcourir les segments pour trouver celui qui contient la distance
            for (int i = 0; i < _segmentLengths.Length; i++)
            {
                if (wrappedDistance <= _segmentLengths[i])
                {
                    // Le segment trouvé, calculer la position
                    Vector2 startPoint = _waypoints[i];
                    Vector2 endPoint = _waypoints[(i + 1) % _waypoints.Length];
                    float t = wrappedDistance / _segmentLengths[i];
                    return Vector2.Lerp(startPoint, endPoint, t);
                }
                else
                {
                    // Réduire la distance restante pour le prochain segment
                    wrappedDistance -= _segmentLengths[i];
                }
                return Vector2.zero; // Valeur par défaut, ne devrait jamais être atteinte si tout est correct
            }

            // On ne devrait jamais arriver ici si tout est correct.
            throw new InvalidOperationException("Distance calculation failed.");
        }
    }
}
