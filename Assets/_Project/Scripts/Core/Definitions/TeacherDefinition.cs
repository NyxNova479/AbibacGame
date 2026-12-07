using System.Collections.Generic;
using AbibacGame.Simulation;
using UnityEngine;

namespace AbibacGame.Core
{
    /// <summary>
    /// Un prof de la section, sous forme d'asset : son nom, sa matière, son énergie par semaine
    /// et les actions qu'il sait faire. Clic droit > Create > Abibac > Prof.
    /// </summary>
    [CreateAssetMenu(fileName = "NouveauProf", menuName = "Abibac/Prof")]
    public sealed class TeacherDefinition : ScriptableObject
    {
        [SerializeField] private string _displayName = "Prof";
        [SerializeField] private string _subject = "";
        [Min(1)] [SerializeField] private int _energyPerWeek = 10;
        [SerializeField] private List<TeacherActionDefinition> _actions = new List<TeacherActionDefinition>();

        public string DisplayName => _displayName;
        public string Subject => _subject;
        public int EnergyPerWeek => _energyPerWeek;
        public IReadOnlyList<TeacherActionDefinition> Actions => _actions;

        /// <summary>Crée l'agenda de la semaine (état de jeu modifiable), sans toucher à l'asset.</summary>
        public TeacherWeek CreateWeek() => new TeacherWeek(_energyPerWeek);
    }
}
