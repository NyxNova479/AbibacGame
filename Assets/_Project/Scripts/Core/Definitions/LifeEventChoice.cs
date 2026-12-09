using System;
using AbibacGame.Simulation;
using UnityEngine;

namespace AbibacGame.Core
{
    /// <summary>
    /// Un choix proposé par un événement de vie : son texte, ce qu'il coûte (ou rapporte) et son effet
    /// sur les jauges des élèves visés. Les effets passent par les besoins (compétence, autonomie,
    /// appartenance…) : la motivation suivra à la semaine suivante, via MotivationRule.
    /// </summary>
    [Serializable]
    public sealed class LifeEventChoice
    {
        [SerializeField] private string _label = "Choix";
        [Tooltip("Texte affiché après le choix. {eleve} = l'élève concerné.")]
        [TextArea] [SerializeField] private string _outcome = "";
        [Tooltip("Coût en euros pour la section. Négatif = la section GAGNE de l'argent (subvention…).")]
        [SerializeField] private int _euroCost;

        [Header("Effet sur chaque élève visé")]
        [SerializeField] private float _competenceDelta;
        [SerializeField] private float _autonomyDelta;
        [SerializeField] private float _belongingDelta;
        [SerializeField] private float _energyDelta;
        [SerializeField] private float _stressDelta;

        public string Label => _label;
        public string Outcome => _outcome;
        public int EuroCost => _euroCost;
        public float CompetenceDelta => _competenceDelta;
        public float AutonomyDelta => _autonomyDelta;
        public float BelongingDelta => _belongingDelta;
        public float EnergyDelta => _energyDelta;
        public float StressDelta => _stressDelta;

        public TeacherActionEffect CreateEffect() => new TeacherActionEffect(
            competenceDelta: _competenceDelta,
            autonomyDelta: _autonomyDelta,
            belongingDelta: _belongingDelta,
            energyDelta: _energyDelta,
            stressDelta: _stressDelta);
    }
}
