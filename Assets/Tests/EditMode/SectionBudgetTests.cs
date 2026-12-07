using System;
using AbibacGame.Simulation;
using NUnit.Framework;

namespace AbibacGame.Tests.EditMode
{
    /// <summary>Tests de l'EXERCICE 6a.</summary>
    [Category("Exercice6")]
    public class SectionBudgetTests
    {
        [Test]
        public void Constructor_NegativeAmount_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new SectionBudget(-1));
        }

        [Test]
        public void CanAfford_ComparesWithBalance()
        {
            var budget = new SectionBudget(100);

            Assert.That(budget.CanAfford(99), Is.True);
            Assert.That(budget.CanAfford(100), Is.True, "Dépenser tout le budget est autorisé.");
            Assert.That(budget.CanAfford(101), Is.False);
        }

        [Test]
        public void TrySpend_EnoughMoney_SpendsAndReturnsTrue()
        {
            var budget = new SectionBudget(100);

            Assert.That(budget.TrySpend(30), Is.True);
            Assert.That(budget.Euros, Is.EqualTo(70));
        }

        [Test]
        public void TrySpend_NotEnoughMoney_ChangesNothing()
        {
            var budget = new SectionBudget(20);

            Assert.That(budget.TrySpend(30), Is.False);
            Assert.That(budget.Euros, Is.EqualTo(20));
        }

        [Test]
        public void TrySpend_Everything_LeavesBudgetEmpty()
        {
            var budget = new SectionBudget(50);

            budget.TrySpend(50);

            Assert.That(budget.Euros, Is.EqualTo(0));
            Assert.That(budget.IsEmpty, Is.True);
        }

        [Test]
        public void Add_IncreasesBalance()
        {
            var budget = new SectionBudget(10);

            budget.Add(40);

            Assert.That(budget.Euros, Is.EqualTo(50));
        }

        [Test]
        public void NegativeAmounts_Throw()
        {
            var budget = new SectionBudget(10);

            Assert.Throws<ArgumentOutOfRangeException>(() => budget.CanAfford(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => budget.TrySpend(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => budget.Add(-1));
        }
    }
}
