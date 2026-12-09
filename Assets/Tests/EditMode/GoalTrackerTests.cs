using System;
using AbibacGame.Simulation;
using NUnit.Framework;

namespace AbibacGame.Tests.EditMode
{
    /// <summary>Tests du suivi d'objectifs (étape 7, écrit par Claude).</summary>
    [Category("Etape7")]
    public class GoalTrackerTests
    {
        [Test]
        public void ReachedAfterEnoughWeeksInARow()
        {
            var goal = new GoalTracker(70f, 3);

            Assert.That(goal.Record(71f), Is.False);
            Assert.That(goal.Record(70f), Is.False, "Le seuil exact compte.");
            Assert.That(goal.Record(80f), Is.True, "Troisième semaine : atteint.");
            Assert.That(goal.IsReached, Is.True);
            Assert.That(goal.Progress, Is.EqualTo(1f));
        }

        [Test]
        public void WeekBelowThreshold_ResetsStreak()
        {
            var goal = new GoalTracker(70f, 3);
            goal.Record(75f);
            goal.Record(75f);
            goal.Record(60f);

            Assert.That(goal.Streak, Is.EqualTo(0));
            Assert.That(goal.Progress, Is.EqualTo(0f));
        }

        [Test]
        public void OnceReached_StaysReached_AndReportsOnlyOnce()
        {
            var goal = new GoalTracker(10f, 1);

            Assert.That(goal.Record(10f), Is.True);
            Assert.That(goal.Record(0f), Is.False);
            Assert.That(goal.IsReached, Is.True);
        }

        [Test]
        public void InvalidWeeks_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new GoalTracker(1f, 0));
        }
    }
}
