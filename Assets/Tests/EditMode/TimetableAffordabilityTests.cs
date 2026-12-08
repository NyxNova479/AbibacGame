using System;
using System.Collections.Generic;
using AbibacGame.Simulation;
using NUnit.Framework;

namespace AbibacGame.Tests.EditMode
{
    /// <summary>Tests de l'EXERCICE 10b. Deux profs à 10 points d'énergie.</summary>
    [Category("Exercice10")]
    public class TimetableAffordabilityTests
    {
        private static readonly List<int> Energies = new List<int> { 10, 10 };

        [Test]
        public void EverythingAffordable_AllTrue()
        {
            var slots = new List<SlotCost> { new SlotCost(0, 3, 20), new SlotCost(1, 3, 0), SlotCost.Empty(0) };

            Assert.That(TimetableAffordability.Evaluate(slots, Energies, 100), Is.EqualTo(new[] { true, true, true }));
        }

        [Test]
        public void TeacherOutOfEnergy_OnlyHisLaterSlotsFail()
        {
            // Prof 0 : 4 + 4 = 8, puis 4 de plus → 12 > 10 : son 3e créneau saute. Le prof 1 n'est pas gêné.
            var slots = new List<SlotCost>
            {
                new SlotCost(0, 4, 0), new SlotCost(0, 4, 0), new SlotCost(0, 4, 0), new SlotCost(1, 4, 0),
            };

            Assert.That(TimetableAffordability.Evaluate(slots, Energies, 100), Is.EqualTo(new[] { true, true, false, true }));
        }

        [Test]
        public void BudgetIsShared_FirstComeFirstServed()
        {
            // 60 € pour tout le monde : 40 passe, 30 ne passe plus (reste 20), 20 passe encore.
            var slots = new List<SlotCost> { new SlotCost(0, 1, 40), new SlotCost(1, 1, 30), new SlotCost(1, 1, 20) };

            Assert.That(TimetableAffordability.Evaluate(slots, Energies, 60), Is.EqualTo(new[] { true, false, true }));
        }

        [Test]
        public void FailedSlot_PaysNothing()
        {
            // Le 1er créneau du prof 0 échoue faute d'ARGENT : son énergie ne doit pas être dépensée (TryPlan atomique).
            var slots = new List<SlotCost> { new SlotCost(0, 6, 500), new SlotCost(0, 6, 0) };

            Assert.That(TimetableAffordability.Evaluate(slots, Energies, 100), Is.EqualTo(new[] { false, true }));
        }

        [Test]
        public void InvalidArguments_Throw()
        {
            var slots = new List<SlotCost> { new SlotCost(2, 1, 0) };

            Assert.Throws<ArgumentNullException>(() => TimetableAffordability.Evaluate(null, Energies, 0));
            Assert.Throws<ArgumentNullException>(() => TimetableAffordability.Evaluate(new List<SlotCost>(), null, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => TimetableAffordability.Evaluate(new List<SlotCost>(), Energies, -1));
            Assert.Throws<ArgumentOutOfRangeException>(() => TimetableAffordability.Evaluate(slots, Energies, 100),
                "Le prof 2 n'existe pas.");
        }
    }
}
