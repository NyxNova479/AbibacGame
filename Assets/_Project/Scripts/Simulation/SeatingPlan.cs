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

        private readonly Dictionary<int, Seat> _studentToSeat = new Dictionary<int, Seat>();
        private readonly Dictionary<Seat, int> _seatToStudent = new Dictionary<Seat, int>();

        public SeatingPlan(int rows, int columns)
        {
            if (rows < 1) throw new ArgumentOutOfRangeException(nameof(rows));
            if (columns < 1) throw new ArgumentOutOfRangeException(nameof(columns));

            Rows = rows;
            Columns = columns;

            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Columns; c++)
                {
                    var seat = new Seat(r, c);
                    _seatToStudent[seat] = -1; // -1 signifie "aucun élève"
                }
            }
            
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

            if (seat.Row < 0 || seat.Row >= Rows || seat.Column < 0 || seat.Column >= Columns)
                throw new ArgumentOutOfRangeException(nameof(seat), "Seat is out of bounds.");
            if (_seatToStudent.TryGetValue(seat, out int existingStudent) && existingStudent != -1 && existingStudent != studentIndex)
                throw new InvalidOperationException($"Seat {seat} is already occupied by student {existingStudent}.");
            if (_studentToSeat.TryGetValue(studentIndex, out Seat currentSeat))
            {
                _studentToSeat.Remove(studentIndex);
                _seatToStudent[currentSeat] = -1;
            }
            _studentToSeat[studentIndex] = seat;
            _seatToStudent[seat] = studentIndex;
        }

        /// <summary>Place de l'élève, s'il est assis. Renvoie faux sinon.</summary>
        public bool TryGetSeat(int studentIndex, out Seat seat)
        {

            if (_studentToSeat.TryGetValue(studentIndex, out seat))
            {
                return true;
            }
            seat = default(Seat);
            return false;
        }

        /// <summary>Élève assis à cette place, s'il y en a un. Renvoie faux sinon (y compris hors grille).</summary>
        public bool TryGetStudentAt(Seat seat, out int studentIndex)
        {
            if (_seatToStudent.TryGetValue(seat, out studentIndex))
            {
                return studentIndex != -1;
            }
            studentIndex = -1;
            return false;
        }



        /// <summary>
        /// Élèves assis sur les places adjacentes : devant, derrière, à gauche, à droite (pas en diagonale).
        /// Élève non assis : liste vide. L'ordre n'a pas d'importance.
        /// </summary>
        public IReadOnlyList<int> GetNeighbors(int studentIndex)
        {

            if (!TryGetSeat(studentIndex, out Seat seat))
            {
                return new List<int>();
            }

            var neighbors = new List<int>();
            var directions = new (int row, int col)[]
            {
                (-1, 0), // devant
                (1, 0),  // derrière
                (0, -1), // à gauche
                (0, 1)   // à droite
            };

            foreach (var (rowOffset, colOffset) in directions)
            {
                var neighborSeat = new Seat(seat.Row + rowOffset, seat.Column + colOffset);
                if (TryGetStudentAt(neighborSeat, out int neighborStudent))
                {
                    neighbors.Add(neighborStudent);
                }
            }

            return neighbors;
        }
    }
}
