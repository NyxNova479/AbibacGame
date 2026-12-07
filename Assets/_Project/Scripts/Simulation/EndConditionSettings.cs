using System;
using UnityEngine;

namespace AbibacGame.Simulation
{
    /// <summary>Seuils de victoire et de défaite (hypothèses du GDD, réglables).</summary>
    [Serializable]
    public sealed class EndConditionSettings
    {
        [Tooltip("Victoire si STRICTEMENT plus que cette part de la classe de départ réussit l'Abitur.")]
        [Range(0f, 1f)] [SerializeField] private float _victoryPassRatio = 0.5f;

        [Tooltip("Victoire si la motivation moyenne finale des élèves restants est au moins égale à ce seuil.")]
        [Range(0f, 100f)] [SerializeField] private float _victoryMinAverageMotivation = 60f;

        [Tooltip("Défaite si STRICTEMENT plus que cette part de la classe de départ a décroché.")]
        [Range(0f, 1f)] [SerializeField] private float _maxDropoutRatio = 1f / 3f;

        public EndConditionSettings() { }

        public EndConditionSettings(float victoryPassRatio, float victoryMinAverageMotivation, float maxDropoutRatio)
        {
            _victoryPassRatio = victoryPassRatio;
            _victoryMinAverageMotivation = victoryMinAverageMotivation;
            _maxDropoutRatio = maxDropoutRatio;
        }

        public float VictoryPassRatio => _victoryPassRatio;
        public float VictoryMinAverageMotivation => _victoryMinAverageMotivation;
        public float MaxDropoutRatio => _maxDropoutRatio;
    }
}
