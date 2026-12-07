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

        [Header("Affichage")]
        [Tooltip("Salle où ce prof fait cours (décor de la vue).")]
        [SerializeField] private ClassroomKind _room = ClassroomKind.History;
        [Tooltip("Sprite du prof dans la vue (menu Abibac > Créer la classe d'exemple le remplit).")]
        [SerializeField] private Sprite _sprite;

        public string DisplayName => _displayName;
        public string Subject => _subject;
        public int EnergyPerWeek => _energyPerWeek;
        public IReadOnlyList<TeacherActionDefinition> Actions => _actions;
        public ClassroomKind Room => _room;
        public Sprite Sprite => _sprite;

        /// <summary>Crée l'agenda de la semaine (état de jeu modifiable), sans toucher à l'asset.</summary>
        public TeacherWeek CreateWeek() => new TeacherWeek(_energyPerWeek);
    }
}
