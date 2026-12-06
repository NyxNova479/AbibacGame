using System;
using AbibacGame.Simulation;
using NUnit.Framework;

namespace AbibacGame.Tests.EditMode
{
    /// <summary>Tests de l'EXERCICE 4a.</summary>
    [Category("Exercice4")]
    public class StudentHistoryTests
    {
        private const float Tolerance = 0.001f;

        private static StudentHistory CreateHistory(params float[] motivations)
        {
            var history = new StudentHistory();
            var student = new StudentState("Test");
            foreach (float motivation in motivations)
            {
                student.Motivation = motivation;
                history.Record(student);
            }
            return history;
        }

        [Test]
        public void NewHistory_IsEmpty()
        {
            Assert.That(new StudentHistory().Count, Is.EqualTo(0));
        }

        [Test]
        public void Record_StoresSnapshotsInOrder()
        {
            var history = CreateHistory(40f, 50f, 45f);

            Assert.That(history.Count, Is.EqualTo(3));
            Assert.That(history[0].Motivation, Is.EqualTo(40f));
            Assert.That(history[2].Motivation, Is.EqualTo(45f));
        }

        [Test]
        public void Record_KeepsAPhoto_NotALiveReference()
        {
            var history = new StudentHistory();
            var student = new StudentState("Test") { Motivation = 40f };
            history.Record(student);

            student.Motivation = 90f;

            Assert.That(history[0].Motivation, Is.EqualTo(40f));
        }

        [Test]
        public void Record_NullStudent_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new StudentHistory().Record(null));
        }

        [Test]
        public void MotivationTrend_ComparesWithSnapshotNWeeksBefore()
        {
            var history = CreateHistory(40f, 50f, 45f, 60f);

            Assert.That(history.MotivationTrend(2), Is.EqualTo(10f).Within(Tolerance));
            Assert.That(history.MotivationTrend(1), Is.EqualTo(15f).Within(Tolerance));
        }

        [Test]
        public void MotivationTrend_NotEnoughHistory_UsesOldestSnapshot()
        {
            var history = CreateHistory(40f, 50f, 45f, 60f);

            Assert.That(history.MotivationTrend(10), Is.EqualTo(20f).Within(Tolerance));
        }

        [Test]
        public void MotivationTrend_LessThanTwoSnapshots_IsZero()
        {
            Assert.That(CreateHistory().MotivationTrend(1), Is.EqualTo(0f));
            Assert.That(CreateHistory(40f).MotivationTrend(1), Is.EqualTo(0f));
        }

        [Test]
        public void MotivationTrend_InvalidWeeks_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => CreateHistory(40f, 50f).MotivationTrend(0));
        }

        [Test]
        public void IsAtRisk_WhenLastWeeksAreAllBelowThreshold()
        {
            var history = CreateHistory(60f, 25f, 20f, 15f);

            Assert.That(history.IsAtRisk(30f, 3), Is.True);
        }

        [Test]
        public void IsAtRisk_IsFalse_IfOneRecentWeekIsAboveOrAtThreshold()
        {
            Assert.That(CreateHistory(25f, 30f, 20f).IsAtRisk(30f, 3), Is.False);
            Assert.That(CreateHistory(10f, 10f, 10f, 50f).IsAtRisk(30f, 3), Is.False);
        }

        [Test]
        public void IsAtRisk_NotEnoughWeeks_IsFalse()
        {
            Assert.That(CreateHistory(10f, 10f).IsAtRisk(30f, 3), Is.False);
        }

        [Test]
        public void IsAtRisk_InvalidWeeks_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => CreateHistory(10f).IsAtRisk(30f, 0));
        }
    }
}
