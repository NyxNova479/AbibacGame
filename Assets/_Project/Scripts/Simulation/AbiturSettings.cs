using System;
using UnityEngine;

namespace AbibacGame.Simulation
{
    /// <summary>Réglages de l'Abitur (note sur 20, comme les niveaux).</summary>
    [Serializable]
    public sealed class AbiturSettings
    {
        [Tooltip("Note minimale (sur 20) pour réussir l'Abitur.")]
        [SerializeField] private float _passingScore = 10f;

        [Tooltip("Au-dessus de ce stress, l'élève perd des points le jour J.")]
        [SerializeField] private float _stressThreshold = 60f;

        [Tooltip("Points de note perdus par point de stress au-dessus du seuil.")]
        [SerializeField] private float _stressPenaltyPerPoint = 0.05f;

        public AbiturSettings() { }

        public AbiturSettings(float passingScore, float stressThreshold, float stressPenaltyPerPoint)
        {
            _passingScore = passingScore;
            _stressThreshold = stressThreshold;
            _stressPenaltyPerPoint = stressPenaltyPerPoint;
        }

        public float PassingScore => _passingScore;
        public float StressThreshold => _stressThreshold;
        public float StressPenaltyPerPoint => _stressPenaltyPerPoint;
    }
}
