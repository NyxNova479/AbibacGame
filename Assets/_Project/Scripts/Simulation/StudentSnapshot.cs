namespace AbibacGame.Simulation
{
    /// <summary>
    /// Photo de l'état d'un élève à la fin d'une semaine. Valeur immuable : une fois prise,
    /// elle ne change plus, même si l'élève continue d'évoluer.
    /// </summary>
    public readonly struct StudentSnapshot
    {
        public StudentSnapshot(float motivation, float competence, float energy, float stress, float germanLevel, float historyLevel)
        {
            Motivation = motivation;
            Competence = competence;
            Energy = energy;
            Stress = stress;
            GermanLevel = germanLevel;
            HistoryLevel = historyLevel;
        }

        public float Motivation { get; }
        public float Competence { get; }
        public float Energy { get; }
        public float Stress { get; }
        public float GermanLevel { get; }
        public float HistoryLevel { get; }

        public static StudentSnapshot From(StudentState student) => new StudentSnapshot(
            student.Motivation, student.Competence, student.Energy, student.Stress, student.GermanLevel, student.HistoryLevel);
    }
}
