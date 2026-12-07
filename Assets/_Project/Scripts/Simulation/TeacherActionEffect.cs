namespace AbibacGame.Simulation
{
    /// <summary>
    /// Ce que fait UNE action de prof sur UN élève, pour une semaine : des variations de jauges
    /// et des heures de travail en plus. Valeurs « brutes », avant l'efficacité (voir TeacherActionRule).
    /// Exemple : « Débat sur un article récent » = +6 autonomie, +4 appartenance, +2 h d'allemand.
    /// </summary>
    public readonly struct TeacherActionEffect
    {
        public TeacherActionEffect(
            float competenceDelta = 0f,
            float autonomyDelta = 0f,
            float belongingDelta = 0f,
            float energyDelta = 0f,
            float stressDelta = 0f,
            float germanHours = 0f,
            float historyHours = 0f)
        {
            CompetenceDelta = competenceDelta;
            AutonomyDelta = autonomyDelta;
            BelongingDelta = belongingDelta;
            EnergyDelta = energyDelta;
            StressDelta = stressDelta;
            GermanHours = germanHours;
            HistoryHours = historyHours;
        }

        public float CompetenceDelta { get; }
        public float AutonomyDelta { get; }
        public float BelongingDelta { get; }
        public float EnergyDelta { get; }
        public float StressDelta { get; }
        public float GermanHours { get; }
        public float HistoryHours { get; }
    }
}
