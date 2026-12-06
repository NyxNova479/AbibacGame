using System;

namespace AbibacGame.Simulation
{
    /// <summary>
    /// Une place dans la salle : rangée (0 = devant, près du tableau) et colonne (0 = à gauche).
    /// Struct immuable avec égalité par valeur : deux Seat(1, 2) sont égales, donc utilisables
    /// comme clé de Dictionary ou dans un HashSet.
    /// </summary>
    public readonly struct Seat : IEquatable<Seat>
    {
        public Seat(int row, int column)
        {
            Row = row;
            Column = column;
        }

        public int Row { get; }
        public int Column { get; }

        public bool Equals(Seat other) => Row == other.Row && Column == other.Column;
        public override bool Equals(object obj) => obj is Seat other && Equals(other);
        public override int GetHashCode() => (Row * 397) ^ Column;
        public override string ToString() => $"({Row}, {Column})";

        public static bool operator ==(Seat left, Seat right) => left.Equals(right);
        public static bool operator !=(Seat left, Seat right) => !left.Equals(right);
    }
}
