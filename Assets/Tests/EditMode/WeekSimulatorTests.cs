using System;
using AbibacGame.Simulation;
using NUnit.Framework;

namespace AbibacGame.Tests.EditMode
{
    /// <summary>Tests de l'EXERCICE 3b. Les règles utilisent leurs réglages par défaut.</summary>
    [Category("Exercice3")]
    public class WeekSimulatorTests
    {
        private const float Tolerance = 0.001f;

        private static WeekSimulator CreateSimulator() => new WeekSimulator(
            new EffectiveWorkRule(new EffectiveWorkSettings()),
            new ProgressRule(new ProgressSettings()),
            new MotivationRule(new MotivationSettings()));

        private static StudentState CreateAverageStudent(string name = "Moyen") => new StudentState(name)
        {
            Motivation = 50f,
            Competence = 50f,
            Autonomy = 50f,
            Belonging = 50f,
            Energy = 80f,
            Stress = 30f,
            GermanLevel = 10f,
            HistoryLevel = 10f,
        };

        [Test]
        public void SimulateStudent_WithStudyHours_RaisesBothLevels()
        {
            var student = CreateAverageStudent();

            CreateSimulator().SimulateStudent(student, new StudyPlan(5f, 5f));

            Assert.That(student.GermanLevel, Is.GreaterThan(10f));
            Assert.That(student.HistoryLevel, Is.GreaterThan(10f));
        }

        [Test]
        public void SimulateStudent_WithoutStudyHours_StagnatesAndLosesCompetence()
        {
            var student = CreateAverageStudent();

            var report = CreateSimulator().SimulateStudent(student, new StudyPlan(0f, 0f));

            Assert.That(report.LevelGain, Is.EqualTo(0f));
            Assert.That(student.Competence, Is.EqualTo(45f).Within(Tolerance));
        }

        [Test]
        public void SimulateStudent_ReportMatchesStudentState()
        {
            var student = CreateAverageStudent("Lena");

            var report = CreateSimulator().SimulateStudent(student, new StudyPlan(5f, 5f));

            Assert.That(report.StudentName, Is.EqualTo("Lena"));
            Assert.That(report.MotivationBefore, Is.EqualTo(50f));
            Assert.That(report.MotivationAfter, Is.EqualTo(student.Motivation));
            Assert.That(report.LevelGain, Is.EqualTo(student.GermanLevel + student.HistoryLevel - 20f).Within(Tolerance));
        }

        [Test]
        public void SimulateStudent_NullStudent_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => CreateSimulator().SimulateStudent(null, new StudyPlan(1f, 1f)));
        }

        [Test]
        public void SimulateWeek_ReturnsOneReportPerStudentInOrder()
        {
            var students = new[] { CreateAverageStudent("Lena"), CreateAverageStudent("Tom") };
            var plans = new[] { new StudyPlan(5f, 5f), new StudyPlan(0f, 0f) };

            var reports = CreateSimulator().SimulateWeek(students, plans);

            Assert.That(reports.Count, Is.EqualTo(2));
            Assert.That(reports[0].StudentName, Is.EqualTo("Lena"));
            Assert.That(reports[1].StudentName, Is.EqualTo("Tom"));
            Assert.That(reports[1].LevelGain, Is.EqualTo(0f));
        }

        [Test]
        public void SimulateWeek_MismatchedLists_Throws()
        {
            var students = new[] { CreateAverageStudent() };
            var plans = new[] { new StudyPlan(1f, 1f), new StudyPlan(1f, 1f) };

            Assert.Throws<ArgumentException>(() => CreateSimulator().SimulateWeek(students, plans));
        }

        [Test]
        public void TwelveWeeks_OfRegularWork_RaiseMotivation()
        {
            // Test d'intégration : la boucle vertueuse du GDD joue sur un trimestre entier.
            var simulator = CreateSimulator();
            var student = CreateAverageStudent();

            for (int week = 0; week < 12; week++)
            {
                simulator.SimulateStudent(student, new StudyPlan(5f, 5f));
            }

            Assert.That(student.Motivation, Is.GreaterThan(50f));
        }
    }
}
