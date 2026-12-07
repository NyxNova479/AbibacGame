namespace AbibacGame.UI
{
    /// <summary>Ce que fait un prof dans la vue de classe (états de <see cref="TeacherBrain"/>).</summary>
    public enum TeacherActivity
    {
        /// <summary>Hors de la salle (pas de cours).</summary>
        Outside,
        /// <summary>Entre dans la salle et rejoint le tableau.</summary>
        Entering,
        /// <summary>Fait cours au tableau.</summary>
        AtBoard,
        /// <summary>Circule entre les tables.</summary>
        Patrolling,
        /// <summary>Quitte la salle à la fin du cours.</summary>
        Leaving,
    }
}
