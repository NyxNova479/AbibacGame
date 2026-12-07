using System;
using UnityEngine;

namespace AbibacGame.UI
{
    /// <summary>Durées (en secondes) de chaque activité du prof dans la vue.</summary>
    [Serializable]
    public sealed class TeacherBrainSettings
    {
        [Min(0.01f)] [SerializeField] private float _enterDuration = 1.5f;
        [Min(0.01f)] [SerializeField] private float _boardDuration = 4f;
        [Min(0.01f)] [SerializeField] private float _patrolDuration = 6f;
        [Min(0.01f)] [SerializeField] private float _leaveDuration = 1.5f;

        public TeacherBrainSettings() { }

        public TeacherBrainSettings(float enterDuration, float boardDuration, float patrolDuration, float leaveDuration)
        {
            _enterDuration = enterDuration;
            _boardDuration = boardDuration;
            _patrolDuration = patrolDuration;
            _leaveDuration = leaveDuration;
        }

        public float EnterDuration => _enterDuration;
        public float BoardDuration => _boardDuration;
        public float PatrolDuration => _patrolDuration;
        public float LeaveDuration => _leaveDuration;
    }
}
