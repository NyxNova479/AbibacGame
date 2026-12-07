namespace AbibacGame.Simulation
{
    /// <summary>État de la partie, du point de vue des conditions de fin (GDD, « Réussite et échec »).</summary>
    public enum GameOutcome
    {
        /// <summary>La partie continue.</summary>
        InProgress,
        /// <summary>Plus de 50 % de la classe réussit l'Abitur ET la motivation moyenne finale est élevée.</summary>
        Victory,
        /// <summary>Cycle terminé sans remplir les deux conditions de victoire : épilogue, mais pas de victoire.</summary>
        EndedWithoutVictory,
        /// <summary>Plus d'argent : le programme ferme.</summary>
        DefeatBudget,
        /// <summary>Trop d'élèves ont quitté la section.</summary>
        DefeatDropouts,
    }
}
