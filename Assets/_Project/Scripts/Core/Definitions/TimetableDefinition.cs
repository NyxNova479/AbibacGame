using System.Collections.Generic;
using UnityEngine;

namespace AbibacGame.Core
{
    /// <summary>
    /// L'emploi du temps type d'une semaine : la suite des créneaux de cours, dans l'ordre où ils se jouent.
    /// Clic droit > Create > Abibac > Emploi du temps.
    /// </summary>
    [CreateAssetMenu(fileName = "EmploiDuTemps", menuName = "Abibac/Emploi du temps")]
    public sealed class TimetableDefinition : ScriptableObject
    {
        [SerializeField] private List<TimetableSlotDefinition> _slots = new List<TimetableSlotDefinition>();

        public IReadOnlyList<TimetableSlotDefinition> Slots => _slots;
    }
}
