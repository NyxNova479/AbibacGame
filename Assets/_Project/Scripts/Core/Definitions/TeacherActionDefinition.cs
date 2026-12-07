using AbibacGame.Simulation;
using UnityEngine;

namespace AbibacGame.Core
{
    /// <summary>
    /// Une action qu'un prof peut placer dans sa semaine (cours, atelier, sortie…), sous forme d'asset.
    /// Coûte de l'énergie au prof et des euros à la section ; produit un TeacherActionEffect sur chaque élève.
    /// Clic droit > Create > Abibac > Action de prof.
    /// </summary>
    [CreateAssetMenu(fileName = "NouvelleAction", menuName = "Abibac/Action de prof")]
    public sealed class TeacherActionDefinition : ScriptableObject
    {
        [SerializeField] private string _displayName = "Action";
        [TextArea] [SerializeField] private string _description = "";

        [Header("Coûts")]
        [Min(0)] [SerializeField] private int _energyCost = 3;
        [Min(0)] [SerializeField] private int _euroCost = 0;

        [Header("Effet sur chaque élève, par semaine (avant efficacité)")]
        [SerializeField] private float _competenceDelta;
        [SerializeField] private float _autonomyDelta;
        [SerializeField] private float _belongingDelta;
        [SerializeField] private float _energyDelta;
        [SerializeField] private float _stressDelta;
        [Min(0f)] [SerializeField] private float _germanHours;
        [Min(0f)] [SerializeField] private float _historyHours;

        public string DisplayName => _displayName;
        public string Description => _description;
        public int EnergyCost => _energyCost;
        public int EuroCost => _euroCost;

        public TeacherActionEffect CreateEffect() => new TeacherActionEffect(
            competenceDelta: _competenceDelta,
            autonomyDelta: _autonomyDelta,
            belongingDelta: _belongingDelta,
            energyDelta: _energyDelta,
            stressDelta: _stressDelta,
            germanHours: _germanHours,
            historyHours: _historyHours);
    }
}
