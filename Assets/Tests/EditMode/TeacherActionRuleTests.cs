using System;
using AbibacGame.Simulation;
using NUnit.Framework;

namespace AbibacGame.Tests.EditMode
{
    /// <summary>Tests de l'EXERCICE 6b.</summary>
    [Category("Exercice6")]
    public class TeacherActionRuleTests
    {
        private const float Tolerance = 0.0001f;

        private static StudentState CreateStudent() => new StudentState("Test")
        {
            Motivation = 50f,
            Competence = 50f,
            Autonomy = 50f,
            Belonging = 50f,
            Energy = 50f,
            Stress = 50f,
        };

        private static readonly TeacherActionEffect Debate = new TeacherActionEffect(
            competenceDelta: 2f, autonomyDelta: 6f, belongingDelta: 4f, energyDelta: -3f, stressDelta: 1f,
            germanHours: 2f);

        [Test]
        public void ApplyToStudent_EfficiencyOne_AddsRawDeltas()
        {
            var student = CreateStudent();

            new TeacherActionRule().ApplyToStudent(student, Debate, 1f);

            Assert.That(student.Competence, Is.EqualTo(52f).Within(Tolerance));
            Assert.That(student.Autonomy, Is.EqualTo(56f).Within(Tolerance));
            Assert.That(student.Belonging, Is.EqualTo(54f).Within(Tolerance));
            Assert.That(student.Energy, Is.EqualTo(47f).Within(Tolerance));
            Assert.That(student.Stress, Is.EqualTo(51f).Within(Tolerance));
        }

        [Test]
        public void ApplyToStudent_MultipliesEveryDeltaByEfficiency()
        {
            var student = CreateStudent();

            new TeacherActionRule().ApplyToStudent(student, Debate, 1.5f);

            Assert.That(student.Autonomy, Is.EqualTo(59f).Within(Tolerance));
            Assert.That(student.Energy, Is.EqualTo(45.5f).Within(Tolerance), "Les variations négatives sont multipliées aussi.");
        }

        [Test]
        public void ApplyToStudent_DoesNotTouchMotivation()
        {
            var student = CreateStudent();

            new TeacherActionRule().ApplyToStudent(student, Debate, 1f);

            Assert.That(student.Motivation, Is.EqualTo(50f).Within(Tolerance));
        }

        [Test]
        public void ApplyToStudent_StaysWithinGauges()
        {
            var student = CreateStudent();
            var huge = new TeacherActionEffect(autonomyDelta: 80f, energyDelta: -80f);

            new TeacherActionRule().ApplyToStudent(student, huge, 1f);

            Assert.That(student.Autonomy, Is.EqualTo(StudentState.GaugeMax));
            Assert.That(student.Energy, Is.EqualTo(StudentState.GaugeMin));
        }

        [Test]
        public void ExtendPlan_AddsHoursTimesEfficiency()
        {
            var plan = new StudyPlan(germanHours: 3f, historyHours: 4f);
            var effect = new TeacherActionEffect(germanHours: 2f, historyHours: 1f);

            StudyPlan extended = new TeacherActionRule().ExtendPlan(plan, effect, 1.5f);

            Assert.That(extended.GermanHours, Is.EqualTo(6f).Within(Tolerance));
            Assert.That(extended.HistoryHours, Is.EqualTo(5.5f).Within(Tolerance));
        }

        [Test]
        public void ExtendPlan_DoesNotChangeOriginalPlan()
        {
            var plan = new StudyPlan(germanHours: 3f, historyHours: 4f);

            new TeacherActionRule().ExtendPlan(plan, Debate, 1f);

            Assert.That(plan.GermanHours, Is.EqualTo(3f));
        }

        [Test]
        public void InvalidArguments_Throw()
        {
            var rule = new TeacherActionRule();

            Assert.Throws<ArgumentNullException>(() => rule.ApplyToStudent(null, Debate, 1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => rule.ApplyToStudent(CreateStudent(), Debate, -0.1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => rule.ExtendPlan(new StudyPlan(1f, 1f), Debate, -0.1f));
        }
    }
}
