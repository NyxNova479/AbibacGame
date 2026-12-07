using System;
using AbibacGame.Simulation;
using NUnit.Framework;

namespace AbibacGame.Tests.EditMode
{
    /// <summary>Tests de l'EXERCICE 6c. Un prof à 10 points d'énergie par semaine.</summary>
    [Category("Exercice6")]
    public class TeacherWeekTests
    {
        [Test]
        public void TryPlan_EnoughOfBoth_PaysBothCosts()
        {
            var week = new TeacherWeek(10);
            var budget = new SectionBudget(100);

            Assert.That(week.TryPlan(energyCost: 3, euroCost: 40, budget), Is.True);
            Assert.That(week.RemainingEnergy, Is.EqualTo(7));
            Assert.That(budget.Euros, Is.EqualTo(60));
        }

        [Test]
        public void TryPlan_NotEnoughEnergy_PaysNothing()
        {
            var week = new TeacherWeek(10);
            var budget = new SectionBudget(100);

            Assert.That(week.TryPlan(energyCost: 11, euroCost: 40, budget), Is.False);
            Assert.That(week.RemainingEnergy, Is.EqualTo(10));
            Assert.That(budget.Euros, Is.EqualTo(100), "Le piège : l'argent ne doit pas partir si l'énergie manque.");
        }

        [Test]
        public void TryPlan_NotEnoughMoney_PaysNothing()
        {
            var week = new TeacherWeek(10);
            var budget = new SectionBudget(30);

            Assert.That(week.TryPlan(energyCost: 3, euroCost: 40, budget), Is.False);
            Assert.That(week.RemainingEnergy, Is.EqualTo(10));
            Assert.That(budget.Euros, Is.EqualTo(30));
        }

        [Test]
        public void TryPlan_UntilExhausted()
        {
            var week = new TeacherWeek(10);
            var budget = new SectionBudget(1000);

            Assert.That(week.TryPlan(4, 0, budget), Is.True);
            Assert.That(week.TryPlan(4, 0, budget), Is.True);
            Assert.That(week.TryPlan(4, 0, budget), Is.False, "Il ne reste que 2 points.");
            Assert.That(week.TryPlan(2, 0, budget), Is.True, "Utiliser exactement l'énergie restante est autorisé.");
            Assert.That(week.RemainingEnergy, Is.EqualTo(0));
        }

        [Test]
        public void StartNewWeek_RestoresEnergy()
        {
            var week = new TeacherWeek(10);
            week.TryPlan(6, 0, new SectionBudget(0));

            week.StartNewWeek();

            Assert.That(week.RemainingEnergy, Is.EqualTo(10));
        }

        [Test]
        public void InvalidArguments_Throw()
        {
            var week = new TeacherWeek(10);
            var budget = new SectionBudget(100);

            Assert.Throws<ArgumentOutOfRangeException>(() => new TeacherWeek(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => week.TryPlan(-1, 0, budget));
            Assert.Throws<ArgumentOutOfRangeException>(() => week.TryPlan(1, -1, budget));
            Assert.Throws<ArgumentNullException>(() => week.TryPlan(1, 1, null));
        }
    }
}
