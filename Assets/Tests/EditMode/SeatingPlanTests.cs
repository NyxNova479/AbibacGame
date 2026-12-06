using System;
using AbibacGame.Simulation;
using NUnit.Framework;

namespace AbibacGame.Tests.EditMode
{
    /// <summary>Tests de l'EXERCICE 5a. Salle de 3 rangées × 4 colonnes.</summary>
    [Category("Exercice5")]
    public class SeatingPlanTests
    {
        private static SeatingPlan CreatePlan() => new SeatingPlan(rows: 3, columns: 4);

        [Test]
        public void Assign_ThenFindStudentBothWays()
        {
            var plan = CreatePlan();

            plan.Assign(7, new Seat(1, 2));

            Assert.That(plan.TryGetSeat(7, out Seat seat), Is.True);
            Assert.That(seat, Is.EqualTo(new Seat(1, 2)));
            Assert.That(plan.TryGetStudentAt(new Seat(1, 2), out int student), Is.True);
            Assert.That(student, Is.EqualTo(7));
        }

        [Test]
        public void UnseatedStudentAndEmptySeat_ReturnFalse()
        {
            var plan = CreatePlan();

            Assert.That(plan.TryGetSeat(0, out _), Is.False);
            Assert.That(plan.TryGetStudentAt(new Seat(0, 0), out _), Is.False);
            Assert.That(plan.TryGetStudentAt(new Seat(10, 10), out _), Is.False);
        }

        [Test]
        public void Assign_OutsideGrid_Throws()
        {
            var plan = CreatePlan();

            Assert.Throws<ArgumentOutOfRangeException>(() => plan.Assign(0, new Seat(3, 0)));
            Assert.Throws<ArgumentOutOfRangeException>(() => plan.Assign(0, new Seat(0, -1)));
        }

        [Test]
        public void Assign_SeatTakenByAnotherStudent_Throws()
        {
            var plan = CreatePlan();
            plan.Assign(0, new Seat(0, 0));

            Assert.Throws<InvalidOperationException>(() => plan.Assign(1, new Seat(0, 0)));
        }

        [Test]
        public void Assign_SameStudentElsewhere_MovesAndFreesOldSeat()
        {
            var plan = CreatePlan();
            plan.Assign(0, new Seat(0, 0));

            plan.Assign(0, new Seat(2, 3));

            Assert.That(plan.TryGetSeat(0, out Seat seat), Is.True);
            Assert.That(seat, Is.EqualTo(new Seat(2, 3)));
            Assert.That(plan.TryGetStudentAt(new Seat(0, 0), out _), Is.False);
        }

        [Test]
        public void GetNeighbors_ReturnsFrontBackLeftRight_NotDiagonals()
        {
            var plan = CreatePlan();
            plan.Assign(0, new Seat(1, 1)); // au centre
            plan.Assign(1, new Seat(0, 1)); // devant
            plan.Assign(2, new Seat(2, 1)); // derrière
            plan.Assign(3, new Seat(1, 0)); // à gauche
            plan.Assign(4, new Seat(1, 2)); // à droite
            plan.Assign(5, new Seat(0, 0)); // diagonale : pas voisin

            Assert.That(plan.GetNeighbors(0), Is.EquivalentTo(new[] { 1, 2, 3, 4 }));
        }

        [Test]
        public void GetNeighbors_InCorner_IgnoresOutsideOfGrid()
        {
            var plan = CreatePlan();
            plan.Assign(0, new Seat(0, 0));
            plan.Assign(1, new Seat(0, 1));

            Assert.That(plan.GetNeighbors(0), Is.EquivalentTo(new[] { 1 }));
        }

        [Test]
        public void GetNeighbors_UnseatedStudent_IsEmpty()
        {
            Assert.That(CreatePlan().GetNeighbors(0), Is.Empty);
        }
    }
}
