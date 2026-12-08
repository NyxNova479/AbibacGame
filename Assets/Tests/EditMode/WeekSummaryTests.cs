using System;
using System.Collections.Generic;
using AbibacGame.Simulation;
using NUnit.Framework;

namespace AbibacGame.Tests.EditMode
{
    /// <summary>Tests de l'EXERCICE 11 : le bilan de la semaine.</summary>
    [Category("Exercice11")]
    public class WeekSummaryTests
    {
        private static StudentWeekReport Report(string name, float motivationDelta, float levelGain = 0f) =>
            new StudentWeekReport(name, levelGain, 50f, 50f + motivationDelta);

        [Test]
        public void LessonsAndEuros_AreCopiedAndComputed()
        {
            var summary = new WeekSummary(new List<StudentWeekReport>(), eurosBefore: 1000, eurosAfter: 880,
                lessonsPlayed: 4, lessonsSkipped: 2);

            Assert.That(summary.LessonsPlayed, Is.EqualTo(4));
            Assert.That(summary.LessonsSkipped, Is.EqualTo(2));
            Assert.That(summary.EurosSpent, Is.EqualTo(120));
        }

        [Test]
        public void MoneyGained_GivesNegativeSpending()
        {
            var summary = new WeekSummary(new List<StudentWeekReport>(), 300, 900, 0, 0);

            Assert.That(summary.EurosSpent, Is.EqualTo(-600), "Une subvention : la section a gagné 600 €.");
        }

        [Test]
        public void Averages_OverAllStudents()
        {
            var reports = new List<StudentWeekReport> { Report("Lena", 4f, 1f), Report("Tom", -2f, 3f), Report("Chloe", 1f, 2f) };

            var summary = new WeekSummary(reports, 100, 100, 0, 0);

            Assert.That(summary.AverageMotivationDelta, Is.EqualTo(1f).Within(1e-4f));
            Assert.That(summary.AverageLevelGain, Is.EqualTo(2f).Within(1e-4f));
        }

        [Test]
        public void NoReports_AveragesAreZero_NotNaN()
        {
            var summary = new WeekSummary(new List<StudentWeekReport>(), 100, 100, 0, 0);

            Assert.That(summary.AverageMotivationDelta, Is.EqualTo(0f));
            Assert.That(summary.AverageLevelGain, Is.EqualTo(0f));
            Assert.That(summary.MostImprovedStudent, Is.Null);
        }

        [Test]
        public void ImprovedAndDeclined_UseThreshold_BothWays()
        {
            // Seuil 1 : +1 compte (≥), +0.9 non ; −1 compte (≤), −0.5 non.
            var reports = new List<StudentWeekReport>
            {
                Report("A", 1f), Report("B", 0.9f), Report("C", -1f), Report("D", -0.5f), Report("E", 3f),
            };

            var summary = new WeekSummary(reports, 0, 0, 0, 0, changeThreshold: 1f);

            Assert.That(summary.ImprovedCount, Is.EqualTo(2), "A et E.");
            Assert.That(summary.DeclinedCount, Is.EqualTo(1), "C seulement.");
        }

        [Test]
        public void MostImproved_IsLargestDelta_FirstOnTie()
        {
            var reports = new List<StudentWeekReport> { Report("Lena", 2f), Report("Malik", 5f), Report("Tom", 5f) };

            var summary = new WeekSummary(reports, 0, 0, 0, 0);

            Assert.That(summary.MostImprovedStudent, Is.EqualTo("Malik"));
        }

        [Test]
        public void MostImproved_IsNull_WhenNobodyImproved()
        {
            // Le « meilleur » delta est 0.2 : sous le seuil, ce n'est pas une progression.
            var reports = new List<StudentWeekReport> { Report("Lena", -3f), Report("Tom", 0.2f) };

            var summary = new WeekSummary(reports, 0, 0, 0, 0);

            Assert.That(summary.MostImprovedStudent, Is.Null);
        }

        [Test]
        public void InvalidArguments_Throw()
        {
            var empty = new List<StudentWeekReport>();

            Assert.Throws<ArgumentNullException>(() => new WeekSummary(null, 0, 0, 0, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new WeekSummary(empty, -1, 0, 0, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new WeekSummary(empty, 0, -1, 0, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new WeekSummary(empty, 0, 0, -1, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new WeekSummary(empty, 0, 0, 0, -1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new WeekSummary(empty, 0, 0, 0, 0, changeThreshold: -0.1f));
        }

        [TestCase(2.6f, "+3")]
        [TestCase(3f, "+3")]
        [TestCase(1.5f, "+2")]
        [TestCase(-1.5f, "-2")]
        [TestCase(-4.2f, "-4")]
        [TestCase(0.4f, "0")]
        [TestCase(-0.4f, "0")]
        [TestCase(0f, "0")]
        public void FormatSigned_RoundsAndSigns(float value, string expected)
        {
            Assert.That(WeekSummary.FormatSigned(value), Is.EqualTo(expected));
        }
    }
}
