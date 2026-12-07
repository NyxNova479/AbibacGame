using System;

namespace AbibacGame.Simulation
{
    /// <summary>
    /// EXERCICE 6a — à implémenter par Mathis.
    /// Le budget de la section Abibac, en euros entiers (pas de float pour l'argent : 0,1 + 0,2 ≠ 0,3 en float).
    /// C'est « l'argent donné au dev » du Game Dev Simulator : les actions et renforts des profs le dépensent,
    /// les subventions le remplissent. À 0 en fin de trimestre, le programme ferme (défaite, étape 6b).
    ///
    /// Règles :
    ///   - un montant ou un coût négatif est une erreur de programmation : ArgumentOutOfRangeException ;
    ///   - TrySpend ne dépense RIEN si le budget ne suffit pas (pas de solde négatif) ;
    ///   - dépenser exactement tout le budget est autorisé.
    /// </summary>
    public sealed class SectionBudget
    {
        public SectionBudget(int initialEuros)
        {
            if (initialEuros < 0) throw new ArgumentOutOfRangeException(nameof(initialEuros));
            Euros = initialEuros;
        }

        public int Euros { get; private set; }

        public bool IsEmpty => Euros == 0;

        /// <summary>Vrai si on peut payer ce coût.</summary>
        public bool CanAfford(int cost)
        {

            if (cost < 0) throw new ArgumentOutOfRangeException(nameof(cost));
            if (cost > Euros)
            {
                return false;
            }
            return true;
        }

        /// <summary>Dépense le coût si possible et renvoie vrai ; sinon ne change rien et renvoie faux.</summary>
        public bool TrySpend(int cost)
        {
            if (cost < 0) throw new ArgumentOutOfRangeException(nameof(cost));
            if (cost > Euros)
            {
                return false;
            }
            if (CanAfford(cost))
            {
                Euros -= cost;
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>Ajoute de l'argent (subvention, dotation de début de trimestre).</summary>
        public void Add(int amount)
        {

            float newAmount = Euros + amount;
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            Euros = (int)newAmount;
        }
    }
}
