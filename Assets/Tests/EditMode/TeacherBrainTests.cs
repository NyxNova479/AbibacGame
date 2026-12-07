using System;
using System.Collections.Generic;
using AbibacGame.UI;
using NUnit.Framework;

namespace AbibacGame.Tests.EditMode
{
    /// <summary>Tests de l'EXERCICE 8b. Durées : entrer 1 s, tableau 4 s, ronde 6 s, sortir 2 s.</summary>
    [Category("Exercice8")]
    public class TeacherBrainTests
    {
        private static TeacherBrain CreateBrain() =>
            new TeacherBrain(new TeacherBrainSettings(enterDuration: 1f, boardDuration: 4f, patrolDuration: 6f, leaveDuration: 2f));

        [Test]
        public void StartsOutside_AndStaysThereWithoutLesson()
        {
            var brain = CreateBrain();

            brain.Tick(100f);

            Assert.That(brain.Activity, Is.EqualTo(TeacherActivity.Outside));
        }

        [Test]
        public void StartLesson_Enters_ThenGoesToBoard()
        {
            var brain = CreateBrain();

            brain.StartLesson();
            Assert.That(brain.Activity, Is.EqualTo(TeacherActivity.Entering));

            brain.Tick(0.5f);
            Assert.That(brain.Activity, Is.EqualTo(TeacherActivity.Entering));
            Assert.That(brain.TimeInActivity, Is.EqualTo(0.5f).Within(0.0001f));

            brain.Tick(0.5f);
            Assert.That(brain.Activity, Is.EqualTo(TeacherActivity.AtBoard), "Durée atteinte pile : on change.");
            Assert.That(brain.TimeInActivity, Is.EqualTo(0f));
        }

        [Test]
        public void AlternatesBetweenBoardAndPatrol()
        {
            var brain = CreateBrain();
            brain.StartLesson();
            brain.Tick(1f); // → AtBoard

            brain.Tick(4f);
            Assert.That(brain.Activity, Is.EqualTo(TeacherActivity.Patrolling));

            brain.Tick(6f);
            Assert.That(brain.Activity, Is.EqualTo(TeacherActivity.AtBoard));
        }

        [Test]
        public void EndLesson_Leaves_ThenIsOutside()
        {
            var brain = CreateBrain();
            brain.StartLesson();
            brain.Tick(1f); // → AtBoard

            brain.EndLesson();
            Assert.That(brain.Activity, Is.EqualTo(TeacherActivity.Leaving));

            brain.Tick(2f);
            Assert.That(brain.Activity, Is.EqualTo(TeacherActivity.Outside));
        }

        [Test]
        public void IgnoredCalls_DoNothing()
        {
            var brain = CreateBrain();

            brain.EndLesson();
            Assert.That(brain.Activity, Is.EqualTo(TeacherActivity.Outside), "Pas de cours à finir.");

            brain.StartLesson();
            brain.Tick(1f); // → AtBoard
            brain.StartLesson();
            Assert.That(brain.Activity, Is.EqualTo(TeacherActivity.AtBoard), "Déjà en cours.");

            brain.EndLesson();
            brain.EndLesson();
            Assert.That(brain.Activity, Is.EqualTo(TeacherActivity.Leaving), "Déjà en train de sortir.");
        }

        [Test]
        public void ActivityChanged_IsRaisedForEachChange()
        {
            var brain = CreateBrain();
            var received = new List<TeacherActivity>();
            brain.ActivityChanged += received.Add;

            brain.StartLesson();
            brain.Tick(1f);
            brain.Tick(4f);
            brain.EndLesson();
            brain.Tick(2f);

            Assert.That(received, Is.EqualTo(new[]
            {
                TeacherActivity.Entering, TeacherActivity.AtBoard, TeacherActivity.Patrolling,
                TeacherActivity.Leaving, TeacherActivity.Outside,
            }));
        }

        [Test]
        public void NegativeDeltaTime_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => CreateBrain().Tick(-0.1f));
        }
    }
}
