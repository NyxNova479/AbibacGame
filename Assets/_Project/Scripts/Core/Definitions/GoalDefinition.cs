using System.Collections.Generic;
using UnityEngine;

namespace AbibacGame.Core
{
    /// <summary>
    /// Un objectif (étape 7, idée de Mathis) : atteindre un seuil plusieurs semaines d'affilée débloque
    /// de nouvelles actions de profs (et les événements qui demandent cet objectif).
    /// Exemple : « Classe motivée » = motivation moyenne ≥ 65 pendant 3 semaines → « Échange avec le lycée partenaire ».
    /// Clic droit > Create > Abibac > Objectif. Les assets sont dans Data/Goals.
    /// </summary>
    [CreateAssetMenu(fileName = "NouvelObjectif", menuName = "Abibac/Objectif")]
    public sealed class GoalDefinition : ScriptableObject
    {
        [SerializeField] private string _title = "Objectif";
        [TextArea] [SerializeField] private string _description = "";
        [SerializeField] private GoalMetric _metric = GoalMetric.AverageMotivation;
        [Tooltip("Valeur à atteindre ou dépasser (jauges 0–100, niveaux 0–20, budget en euros).")]
        [SerializeField] private float _threshold = 65f;
        [Tooltip("Nombre de semaines d'affilée au-dessus du seuil.")]
        [Min(1)] [SerializeField] private int _weeksRequired = 3;
        [SerializeField] private List<UnlockedAction> _unlockedActions = new List<UnlockedAction>();

        public string Title => _title;
        public string Description => _description;
        public GoalMetric Metric => _metric;
        public float Threshold => _threshold;
        public int WeeksRequired => _weeksRequired;
        public IReadOnlyList<UnlockedAction> UnlockedActions => _unlockedActions;
    }
}
