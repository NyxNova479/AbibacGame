using System;

namespace AbibacGame.Simulation
{
    /// <summary>
    /// État simulé d'un élève à un instant donné.
    /// Classe C# pure : aucune dépendance à la scène, donc testable en EditMode.
    /// Chaque setter borne la valeur : une règle ne peut jamais produire un état invalide.
    /// </summary>
    public sealed class StudentState
    {
        public const float GaugeMin = 0f;
        public const float GaugeMax = 100f;
        public const float LevelMin = 0f;
        public const float LevelMax = 20f;

        private float _motivation;
        private float _competence;
        private float _autonomy;
        private float _belonging;
        private float _energy;
        private float _stress;
        private float _germanLevel;
        private float _historyLevel;

        public StudentState(string name)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
        }

        public string Name { get; }

        // Jauges 0–100
        public float Motivation { get => _motivation; set => _motivation = ClampGauge(value); }
        public float Competence { get => _competence; set => _competence = ClampGauge(value); }
        public float Autonomy { get => _autonomy; set => _autonomy = ClampGauge(value); }
        public float Belonging { get => _belonging; set => _belonging = ClampGauge(value); }
        public float Energy { get => _energy; set => _energy = ClampGauge(value); }
        public float Stress { get => _stress; set => _stress = ClampGauge(value); }

        // Niveaux scolaires 0–20, comme une note
        public float GermanLevel { get => _germanLevel; set => _germanLevel = ClampLevel(value); }
        public float HistoryLevel { get => _historyLevel; set => _historyLevel = ClampLevel(value); }

        private static float ClampGauge(float value) => Math.Clamp(value, GaugeMin, GaugeMax);
        private static float ClampLevel(float value) => Math.Clamp(value, LevelMin, LevelMax);
    }
}
