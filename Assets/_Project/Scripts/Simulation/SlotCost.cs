namespace AbibacGame.Simulation
{
    /// <summary>Ce que coûte un créneau de l'emploi du temps : quel prof, combien d'énergie et d'euros.</summary>
    public readonly struct SlotCost
    {
        public SlotCost(int teacherIndex, int energyCost, int euroCost)
        {
            TeacherIndex = teacherIndex;
            EnergyCost = energyCost;
            EuroCost = euroCost;
            IsEmpty = false;
        }

        public int TeacherIndex { get; }
        public int EnergyCost { get; }
        public int EuroCost { get; }

        /// <summary>Créneau sans action : ne coûte rien, et passe toujours.</summary>
        public bool IsEmpty { get; }

        /// <summary>default(SlotCost) a IsEmpty = false… donc on passe par cette fabrique pour un créneau vide.</summary>
        public static SlotCost Empty(int teacherIndex) => new SlotCost(teacherIndex);

        private SlotCost(int teacherIndex)
        {
            TeacherIndex = teacherIndex;
            EnergyCost = 0;
            EuroCost = 0;
            IsEmpty = true;
        }
    }
}
