using System;
using System.Collections.Generic;

namespace AbibacGame.Simulation
{
    /// <summary>
    /// EXERCICE 5a — à implémenter par Mathis.
    /// Plan de classe : qui est assis où. La vue top-down l'utilisera pour placer les élèves,
    /// et plus tard la simulation pour la contagion du GDD (la motivation et le stress se propagent
    /// entre voisins de table).
    ///
    /// Les élèves sont désignés par leur indice (le même que dans GameLoop.Students).
    ///
    /// Indice de conception : tu dois répondre vite à deux questions inverses,
    /// « où est assis l'élève 3 ? » et « qui est assis en (1, 2) ? ».
    /// Deux Dictionary (élève → place, place → élève) le font bien ; un tableau int[,] marche aussi.
    /// Choisis, et garde les deux sens cohérents à chaque modification.
    /// </summary>
    public sealed class SeatingPlan
    {
        // TODO (Mathis) : déclarer le stockage.

        public SeatingPlan(int rows, int columns)
        {
            if (rows < 1) throw new ArgumentOutOfRangeException(nameof(rows));
            if (columns < 1) throw new ArgumentOutOfRangeException(nameof(columns));

            Rows = rows;
            Columns = columns;
            // TODO (Mathis) : initialiser le stockage si besoin.
        }

        public int Rows { get; }
        public int Columns { get; }

        /// <summary>
        /// Assoit un élève à une place.
        ///   - Place hors de la grille : ArgumentOutOfRangeException.
        ///   - Place déjà occupée par un AUTRE élève : InvalidOperationException.
        ///   - L'élève était déjà assis ailleurs : il change de place (l'ancienne se libère).
        /// </summary>
        public void Assign(int studentIndex, Seat seat)
        {
            // TODO (Mathis)
            throw new NotImplementedException("Exercice 5a : Assign");
        }

        /// <summary>Place de l'élève, s'il est assis. Renvoie faux sinon.</summary>
        public bool TryGetSeat(int studentIndex, out Seat seat)
        {
            // TODO (Mathis) : un paramètre out DOIT être assigné avant chaque return (default(Seat) si besoin).
            throw new NotImplementedException("Exercice 5a : TryGetSeat");
        }

        /// <summary>Élève assis à cette place, s'il y en a un. Renvoie faux sinon (y compris hors grille).</summary>
        public bool TryGetStudentAt(Seat seat, out int studentIndex)
        {
            // TODO (Mathis)
            throw new NotImplementedException("Exercice 5a : TryGetStudentAt");
        }

        /// <summary>
        /// Élèves assis sur les places adjacentes : devant, derrière, à gauche, à droite (pas en diagonale).
        /// Élève non assis : liste vide. L'ordre n'a pas d'importance.
        /// </summary>
        public IReadOnlyList<int> GetNeighbors(int studentIndex)
        {
            // TODO (Mathis) : réutilise TryGetSeat et TryGetStudentAt.
            throw new NotImplementedException("Exercice 5a : GetNeighbors");
        }
    }
}
