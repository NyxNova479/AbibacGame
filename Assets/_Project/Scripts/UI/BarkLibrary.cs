using System.Collections.Generic;
using UnityEngine;

namespace AbibacGame.UI
{
    /// <summary>
    /// Toutes les répliques des bulles de dialogue, éditables dans l'Inspector sans recompiler.
    /// Clic droit > Create > Abibac > Répliques. Ajoute tes propres phrases, ton vécu d'élève Abibac y a sa place !
    /// </summary>
    [CreateAssetMenu(fileName = "Repliques", menuName = "Abibac/Répliques")]
    public sealed class BarkLibrary : ScriptableObject
    {
        [SerializeField] private List<BarkLine> _lines = new List<BarkLine>();

        /// <summary>Les répliques que ce type de personnage peut dire.</summary>
        public List<BarkLine> LinesFor(BarkSpeaker speaker)
        {
            var result = new List<BarkLine>();
            foreach (BarkLine line in _lines)
            {
                if (line != null && line.Speaker == speaker)
                {
                    result.Add(line);
                }
            }

            return result;
        }
    }
}
