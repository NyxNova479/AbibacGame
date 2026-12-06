using System;
using AbibacGame.Simulation;
using NUnit.Framework;

namespace AbibacGame.Tests.EditMode
{
    /// <summary>
    /// Tests de l'EXERCICE 2. Rouges tant que ProgressRule n'est pas implémentée.
    /// Ne modifie pas les valeurs attendues : c'est la spécification.
    /// </summary>
    [Category("Exercice2")]
    public class ProgressRuleTests
    {
        private const float Tolerance = 0.001f;

        private static ProgressRule CreateRule() =>
            new ProgressRule(new ProgressSettings(levelGainPerHour: 0.1f, competencePerLevelPoint: 10f, stagnationThreshold: 0.1f, stagnationPenalty: 5f));

        [TestCase(0f, 10f, 1f)]
        [TestCase(10f, 10f, 0.5f)]
        [TestCase(20f, 10f, 0f)]
        [TestCase(5f, 0f, 0f)]
        public void ComputeLevelGain_HasDiminishingReturns(float level, float hours, float expected)
        {
            Assert.That(CreateRule().ComputeLevelGain(level, hours), Is.EqualTo(expected).Within(Tolerance));
        }

        [Test]
        public void ComputeLevelGain_NegativeHours_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => CreateRule().ComputeLevelGain(10f, -1f));
        }

        [Test]
        public void ApplyWeek_RaisesBothLevels()
        {
            var student = new StudentState("Test") { GermanLevel = 0f, HistoryLevel = 10f };

            CreateRule().ApplyWeek(student, effectiveGermanHours: 10f, effectiveHistoryHours: 10f);

            Assert.That(student.GermanLevel, Is.EqualTo(1f).Within(Tolerance));
            Assert.That(student.HistoryLevel, Is.EqualTo(10.5f).Within(Tolerance));
        }

        [Test]
        public void ApplyWeek_ReturnsTotalGain()
        {
            var student = new StudentState("Test") { GermanLevel = 0f, HistoryLevel = 10f };

            float gain = CreateRule().ApplyWeek(student, 10f, 10f);

            Assert.That(gain, Is.EqualTo(1.5f).Within(Tolerance));
        }

        [Test]
        public void ApplyWeek_WithProgress_RaisesCompetence()
        {
            // Gain total 1.5 × 10 = +15.
            var student = new StudentState("Test") { GermanLevel = 0f, HistoryLevel = 10f, Competence = 50f };

            CreateRule().ApplyWeek(student, 10f, 10f);

            Assert.That(student.Competence, Is.EqualTo(65f).Within(Tolerance));
        }

        [Test]
        public void ApplyWeek_WithoutProgress_LowersCompetence()
        {
            var student = new StudentState("Test") { GermanLevel = 10f, HistoryLevel = 10f, Competence = 50f };

            CreateRule().ApplyWeek(student, 0f, 0f);

            Assert.That(student.Competence, Is.EqualTo(45f).Within(Tolerance));
        }

        [Test]
        public void VirtuousLoop_ProgressRaisesMotivationTarget()
        {
            // Test d'intégration : vérifie que la boucle du GDD est bien fermée.
            var motivationRule = new MotivationRule(new MotivationSettings());
            var student = new StudentState("Test") { Competence = 50f, Autonomy = 50f, Belonging = 50f, Energy = 100f };
            float targetBefore = motivationRule.ComputeTarget(student);

            CreateRule().ApplyWeek(student, 10f, 10f);

            Assert.That(motivationRule.ComputeTarget(student), Is.GreaterThan(targetBefore));
        }
    }
}
