using System;
using UnityEngine;

namespace AbibacGame.Simulation
{
    /// <summary>Réglages de la règle de travail effectif (voir <see cref="EffectiveWorkRule"/>).</summary>
    [Serializable]
    public sealed class EffectiveWorkSettings
    {
        [Tooltip("Niveau de stress où l'élève travaille le mieux.")]
        [SerializeField] private float _optimalStress = 40f;

        [Tooltip("Bonus au stress optimal : 0.2 = +20 % de travail.")]
        [SerializeField] private float _peakBonus = 0.2f;

        [Tooltip("Facteur restant quand le stress est à 100.")]
        [SerializeField] private float _maxStressFactor = 0.3f;

        public EffectiveWorkSettings() { }

        public EffectiveWorkSettings(float optimalStress, float peakBonus, float maxStressFactor)
        {
            _optimalStress = optimalStress;
            _peakBonus = peakBonus;
            _maxStressFactor = maxStressFactor;
        }

        public float OptimalStress => _optimalStress;
        public float PeakBonus => _peakBonus;
        public float MaxStressFactor => _maxStressFactor;
    }
}
