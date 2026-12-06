using System;
using UnityEngine;

namespace AbibacGame.Simulation
{
    /// <summary>Réglages de la règle de progression (voir <see cref="ProgressRule"/>).</summary>
    [Serializable]
    public sealed class ProgressSettings
    {
        [Tooltip("Points de niveau (sur 20) gagnés par heure de travail effectif, pour un élève à 0.")]
        [SerializeField] private float _levelGainPerHour = 0.1f;

        [Tooltip("Points de compétence perçue gagnés par point de niveau gagné.")]
        [SerializeField] private float _competencePerLevelPoint = 10f;

        [Tooltip("Sous ce gain total de niveau dans la semaine, l'élève a l'impression de stagner.")]
        [SerializeField] private float _stagnationThreshold = 0.1f;

        [Tooltip("Points de compétence perçue perdus lors d'une semaine de stagnation.")]
        [SerializeField] private float _stagnationPenalty = 5f;

        public ProgressSettings() { }

        public ProgressSettings(float levelGainPerHour, float competencePerLevelPoint, float stagnationThreshold, float stagnationPenalty)
        {
            _levelGainPerHour = levelGainPerHour;
            _competencePerLevelPoint = competencePerLevelPoint;
            _stagnationThreshold = stagnationThreshold;
            _stagnationPenalty = stagnationPenalty;
        }

        public float LevelGainPerHour => _levelGainPerHour;
        public float CompetencePerLevelPoint => _competencePerLevelPoint;
        public float StagnationThreshold => _stagnationThreshold;
        public float StagnationPenalty => _stagnationPenalty;
    }
}
