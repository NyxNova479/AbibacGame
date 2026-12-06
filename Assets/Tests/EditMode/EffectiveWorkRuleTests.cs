using System;
using AbibacGame.Simulation;
using NUnit.Framework;

namespace AbibacGame.Tests.EditMode
{
    /// <summary>
    /// Tests de l'EXERCICE 1. Ils sont rouges tant que EffectiveWorkRule n'est pas implémentée.
    /// Ne modifie pas les valeurs attendues : c'est la spécification.
    /// </summary>
    [Category("Exercice1")]
    public class EffectiveWorkRuleTests
    {
        private const float Tolerance = 0.001f;

        private static EffectiveWorkRule CreateRule() =>
            new EffectiveWorkRule(new EffectiveWorkSettings(optimalStress: 40f, peakBonus: 0.2f, maxStressFactor: 0.3f));

        [TestCase(0f, 1f)]
        [TestCase(20f, 1.1f)]
        [TestCase(40f, 1.2f)]
        [TestCase(70f, 0.75f)]
        [TestCase(100f, 0.3f)]
        public void StressFactor_FollowsTheBellCurve(float stress, float expected)
        {
            Assert.That(CreateRule().StressFactor(stress), Is.EqualTo(expected).Within(Tolerance));
        }

        [Test]
        public void Compute_FullMotivationAndEnergyWithoutStress_ReturnsStudyHours()
        {
            var student = new StudentState("Test") { Motivation = 100f, Energy = 100f, Stress = 0f };

            Assert.That(CreateRule().Compute(student, 10f), Is.EqualTo(10f).Within(Tolerance));
        }

        [Test]
        public void Compute_HalfMotivationAndHalfEnergy_ReturnsAQuarter()
        {
            var student = new StudentState("Test") { Motivation = 50f, Energy = 50f, Stress = 0f };

            Assert.That(CreateRule().Compute(student, 10f), Is.EqualTo(2.5f).Within(Tolerance));
        }

        [Test]
        public void Compute_AppliesStressFactor()
        {
            var student = new StudentState("Test") { Motivation = 100f, Energy = 100f, Stress = 40f };

            Assert.That(CreateRule().Compute(student, 10f), Is.EqualTo(12f).Within(Tolerance));
        }

        [Test]
        public void Compute_NegativeHours_Throws()
        {
            var student = new StudentState("Test") { Motivation = 100f, Energy = 100f };

            Assert.Throws<ArgumentOutOfRangeException>(() => CreateRule().Compute(student, -1f));
        }
    }
}
