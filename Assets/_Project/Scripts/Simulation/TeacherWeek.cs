using System;

namespace AbibacGame.Simulation
{
    /// <summary>
    /// EXERCICE 6c — à implémenter par Mathis.
    /// L'agenda d'un prof pour la semaine : il a un nombre de points d'énergie (ex. 10) et chaque action
    /// coûte de l'énergie ET des euros pris dans le budget de la section.
    ///
    /// Le cœur de l'exercice : TryPlan doit être ATOMIQUE. Soit l'action passe et on paie les deux coûts,
    /// soit elle ne passe pas et on ne paie RIEN. Piège classique : dépenser l'argent, puis découvrir
    /// qu'il manque de l'énergie… et le budget a déjà baissé. Vérifie tout avant de toucher à quoi que ce soit.
    ///
    /// Règles :
    ///   - energyPerWeek ≤ 0 : ArgumentOutOfRangeException (constructeur déjà écrit) ;
    ///   - coût négatif : ArgumentOutOfRangeException ; budget null : ArgumentNullException ;
    ///   - StartNewWeek redonne toute l'énergie (les profs se reposent le week-end).
    /// </summary>
    public sealed class TeacherWeek
    {
        public TeacherWeek(int energyPerWeek)
        {
            if (energyPerWeek <= 0) throw new ArgumentOutOfRangeException(nameof(energyPerWeek));
            EnergyPerWeek = energyPerWeek;
            RemainingEnergy = energyPerWeek;
        }

        public int EnergyPerWeek { get; }
        public int RemainingEnergy { get; private set; }

        /// <summary>Planifie une action si le prof a assez d'énergie ET la section assez d'argent.</summary>
        public bool TryPlan(int energyCost, int euroCost, SectionBudget budget)
        {
            
            if (energyCost < 0) throw new ArgumentOutOfRangeException(nameof(energyCost));
            if (euroCost < 0) throw new ArgumentOutOfRangeException(nameof(euroCost));
            if (budget == null) throw new ArgumentNullException(nameof(budget));
            // Vérifie si le prof a assez d'énergie et si le budget peut couvrir le coût en euros
            if (RemainingEnergy >= energyCost && budget.CanAfford(euroCost))
            {
                // Dépense l'énergie et l'argent
                RemainingEnergy -= energyCost;
                budget.TrySpend(euroCost);
                return true;
            }
            // Si l'une des conditions n'est pas remplie, ne dépense rien et retourne false
            return false;
        }

        public void StartNewWeek()
        {
            
            RemainingEnergy = EnergyPerWeek;

        }
    }
}
