using System;
using UnityEngine;

namespace AbibacGame.Simulation
{
    /// <summary>
    /// Réglages de la règle de motivation.
    /// [Serializable] pour pouvoir les éditer plus tard dans un ScriptableObject (dossier Data/),
    /// sans que la règle elle-même dépende d'un asset.
    /// </summary>
    [Serializable]
    public sealed class MotivationSettings
    {
        [Tooltip("Sous ce niveau d'énergie, la motivation cible est pénalisée.")]
        [SerializeField] private float _lowEnergyThreshold = 30f;

        [Tooltip("Points de motivation cible perdus par point d'énergie sous le seuil.")]
        [SerializeField] private float _lowEnergyPenaltyPerPoint = 1f;

        [Tooltip("Fraction de l'écart à la cible comblée chaque semaine (0 = figée, 1 = instantané).")]
        [Range(0f, 1f)]
        [SerializeField] private float _adjustmentRate = 0.25f;

        public MotivationSettings() { }

        public MotivationSettings(float lowEnergyThreshold, float lowEnergyPenaltyPerPoint, float adjustmentRate)
        {
            _lowEnergyThreshold = lowEnergyThreshold;
            _lowEnergyPenaltyPerPoint = lowEnergyPenaltyPerPoint;
            _adjustmentRate = adjustmentRate;
        }

        public float LowEnergyThreshold => _lowEnergyThreshold;
        public float LowEnergyPenaltyPerPoint => _lowEnergyPenaltyPerPoint;
        public float AdjustmentRate => _adjustmentRate;
    }
}
