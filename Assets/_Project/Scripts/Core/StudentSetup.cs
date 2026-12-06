using System;
using AbibacGame.Simulation;
using UnityEngine;

namespace AbibacGame.Core
{
    /// <summary>
    /// Valeurs de départ d'un élève, éditables dans l'Inspector du GameLoop.
    /// Provisoire : à l'étape 4, elles passeront dans un ScriptableObject StudentDefinition.
    /// </summary>
    [Serializable]
    public sealed class StudentSetup
    {
        [SerializeField] private string _name = "Élève";

        [Header("Jauges (0–100)")]
        [Range(0f, 100f)] [SerializeField] private float _motivation = 50f;
        [Range(0f, 100f)] [SerializeField] private float _competence = 50f;
        [Range(0f, 100f)] [SerializeField] private float _autonomy = 50f;
        [Range(0f, 100f)] [SerializeField] private float _belonging = 50f;
        [Range(0f, 100f)] [SerializeField] private float _energy = 80f;
        [Range(0f, 100f)] [SerializeField] private float _stress = 30f;

        [Header("Niveaux (0–20)")]
        [Range(0f, 20f)] [SerializeField] private float _germanLevel = 10f;
        [Range(0f, 20f)] [SerializeField] private float _historyLevel = 10f;

        [Header("Heures de travail par semaine (provisoire, étape 6 : actions des profs)")]
        [Min(0f)] [SerializeField] private float _germanHours = 5f;
        [Min(0f)] [SerializeField] private float _historyHours = 5f;

        public StudentSetup() { }

        public StudentSetup(string name, float motivation, float competence, float autonomy, float belonging,
            float energy, float stress, float germanLevel, float historyLevel, float germanHours, float historyHours)
        {
            _name = name;
            _motivation = motivation;
            _competence = competence;
            _autonomy = autonomy;
            _belonging = belonging;
            _energy = energy;
            _stress = stress;
            _germanLevel = germanLevel;
            _historyLevel = historyLevel;
            _germanHours = germanHours;
            _historyHours = historyHours;
        }

        public StudentState CreateState() => new StudentState(_name)
        {
            Motivation = _motivation,
            Competence = _competence,
            Autonomy = _autonomy,
            Belonging = _belonging,
            Energy = _energy,
            Stress = _stress,
            GermanLevel = _germanLevel,
            HistoryLevel = _historyLevel,
        };

        public StudyPlan CreatePlan() => new StudyPlan(_germanHours, _historyHours);
    }
}
