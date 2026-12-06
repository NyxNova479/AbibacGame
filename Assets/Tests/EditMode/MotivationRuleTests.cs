using AbibacGame.Simulation;
using NUnit.Framework;

namespace AbibacGame.Tests.EditMode
{
    public class MotivationRuleTests
    {
        private const float Tolerance = 0.001f;

        private static MotivationRule CreateRule() =>
            new MotivationRule(new MotivationSettings(lowEnergyThreshold: 30f, lowEnergyPenaltyPerPoint: 1f, adjustmentRate: 0.25f));

        private static StudentState CreateStudent(float competence, float autonomy, float belonging, float energy) =>
            new StudentState("Test") { Competence = competence, Autonomy = autonomy, Belonging = belonging, Energy = energy };

        [Test]
        public void ComputeTarget_WithEnoughEnergy_IsAverageOfNeeds()
        {
            var student = CreateStudent(competence: 90f, autonomy: 60f, belonging: 30f, energy: 80f);

            Assert.That(CreateRule().ComputeTarget(student), Is.EqualTo(60f).Within(Tolerance));
        }

        [Test]
        public void ComputeTarget_WithLowEnergy_IsPenalized()
        {
            // Énergie 10, seuil 30 : 20 points sous le seuil × 1 = −20.
            var student = CreateStudent(competence: 90f, autonomy: 60f, belonging: 30f, energy: 10f);

            Assert.That(CreateRule().ComputeTarget(student), Is.EqualTo(40f).Within(Tolerance));
        }

        [Test]
        public void ComputeTarget_NeverGoesBelowZero()
        {
            var student = CreateStudent(competence: 5f, autonomy: 5f, belonging: 5f, energy: 0f);

            Assert.That(CreateRule().ComputeTarget(student), Is.EqualTo(0f));
        }

        [Test]
        public void Apply_MovesMotivationPartiallyTowardTarget()
        {
            // Cible 90, motivation 50 : l'écart de 40 est comblé à 25 %, soit +10.
            var student = CreateStudent(competence: 90f, autonomy: 90f, belonging: 90f, energy: 100f);
            student.Motivation = 50f;

            CreateRule().Apply(student);

            Assert.That(student.Motivation, Is.EqualTo(60f).Within(Tolerance));
        }
    }
}
