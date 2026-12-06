using AbibacGame.Simulation;
using NUnit.Framework;

namespace AbibacGame.Tests.EditMode
{
    public class StudentStateTests
    {
        [Test]
        public void Gauges_AreClampedBetween0And100()
        {
            var student = new StudentState("Lena") { Motivation = 150f, Stress = -20f };

            Assert.That(student.Motivation, Is.EqualTo(100f));
            Assert.That(student.Stress, Is.EqualTo(0f));
        }

        [Test]
        public void Levels_AreClampedBetween0And20()
        {
            var student = new StudentState("Lena") { GermanLevel = 25f, HistoryLevel = -1f };

            Assert.That(student.GermanLevel, Is.EqualTo(20f));
            Assert.That(student.HistoryLevel, Is.EqualTo(0f));
        }
    }
}
