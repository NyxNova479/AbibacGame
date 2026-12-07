using System;
using AbibacGame.Simulation;
using NUnit.Framework;

namespace AbibacGame.Tests.EditMode
{
    /// <summary>Tests de l'EXERCICE 7a. Note de passage 10, seuil de stress 60, 0,05 point perdu par point au-dessus.</summary>
    [Category("Exercice7")]
    public class AbiturRuleTests
    {
        private const float Tolerance = 0.0001f;

        private static AbiturRule CreateRule() =>
            new AbiturRule(new AbiturSettings(passingScore: 10f, stressThreshold: 60f, stressPenaltyPerPoint: 0.05f));

        private static StudentState Student(float german, float history, float stress) =>
            new StudentState("Test") { GermanLevel = german, HistoryLevel = history, Stress = stress };

        [TestCase(12f, 14f, 30f, 13f, TestName = "Stress bas : moyenne des niveaux")]
        [TestCase(12f, 14f, 60f, 13f, TestName = "Stress pile au seuil : pas de pénalité")]
        [TestCase(12f, 14f, 80f, 12f, TestName = "Stress 80 : 20 points au-dessus × 0,05 = −1")]
        [TestCase(1f, 1f, 100f, 0f, TestName = "La note ne descend pas sous 0")]
        public void ComputeScore(float german, float history, float stress, float expected)
        {
            Assert.That(CreateRule().ComputeScore(Student(german, history, stress)), Is.EqualTo(expected).Within(Tolerance));
        }

        [Test]
        public void Passes_ExactlyPassingScore_IsTrue()
        {
            Assert.That(CreateRule().Passes(Student(10f, 10f, 0f)), Is.True);
        }

        [Test]
        public void Passes_JustBelow_IsFalse()
        {
            Assert.That(CreateRule().Passes(Student(10f, 9.8f, 0f)), Is.False);
        }

        [Test]
        public void NullStudent_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => CreateRule().ComputeScore(null));
            Assert.Throws<ArgumentNullException>(() => CreateRule().Passes(null));
        }
    }
}
