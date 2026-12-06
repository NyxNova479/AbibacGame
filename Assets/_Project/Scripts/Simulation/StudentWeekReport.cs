namespace AbibacGame.Simulation
{
    /// <summary>
    /// Ce qui a bougé pour un élève pendant une semaine : la matière première du bilan de semaine du GDD
    /// (question 4 du brief). Objet en lecture seule, créé par WeekSimulator.
    /// </summary>
    public sealed class StudentWeekReport
    {
        public StudentWeekReport(string studentName, float levelGain, float motivationBefore, float motivationAfter)
        {
            StudentName = studentName;
            LevelGain = levelGain;
            MotivationBefore = motivationBefore;
            MotivationAfter = motivationAfter;
        }

        public string StudentName { get; }

        /// <summary>Gain de niveau total de la semaine (allemand + histoire).</summary>
        public float LevelGain { get; }

        public float MotivationBefore { get; }
        public float MotivationAfter { get; }
        public float MotivationDelta => MotivationAfter - MotivationBefore;
    }
}
