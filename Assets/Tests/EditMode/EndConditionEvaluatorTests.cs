using System;
using System.Collections.Generic;
using AbibacGame.Simulation;
using NUnit.Framework;

namespace AbibacGame.Tests.EditMode
{
    /// <summary>
    /// Tests de l'EXERCICE 7b. Classe de départ : 6 élèves.
    /// Victoire : plus de 50 % de réussite ET motivation moyenne ≥ 60. Défaite : budget 0 ou plus d'1/3 de décrochés.
    /// </summary>
    [Category("Exercice7")]
    public class EndConditionEvaluatorTests
    {
        private const int ClassSize = 6;

        private static EndConditionEvaluator CreateEvaluator() =>
            new EndConditionEvaluator(new EndConditionSettings(
                victoryPassRatio: 0.5f, victoryMinAverageMotivation: 60f, maxDropoutRatio: 1f / 3f));

        private static AbiturRule CreateAbitur() =>
            new AbiturRule(new AbiturSettings(passingScore: 10f, stressThreshold: 60f, stressPenaltyPerPoint: 0.05f));

        // Un élève qui réussit (niveaux 12) ou échoue (niveaux 6), avec la motivation voulue.
        private static StudentState Passing(float motivation) =>
            new StudentState("Réussit") { GermanLevel = 12f, HistoryLevel = 12f, Motivation = motivation };

        private static StudentState Failing(float motivation) =>
            new StudentState("Échoue") { GermanLevel = 6f, HistoryLevel = 6f, Motivation = motivation };

        // --- Pendant le cycle -------------------------------------------------------------

        [TestCase(100, 0, GameOutcome.InProgress, TestName = "Tout va bien")]
        [TestCase(0, 0, GameOutcome.DefeatBudget, TestName = "Budget à 0")]
        [TestCase(100, 2, GameOutcome.InProgress, TestName = "2 décrochés sur 6 : pile un tiers, pas plus")]
        [TestCase(100, 3, GameOutcome.DefeatDropouts, TestName = "3 décrochés sur 6 : plus d'un tiers")]
        [TestCase(0, 3, GameOutcome.DefeatBudget, TestName = "Les deux : le budget passe en premier")]
        public void EvaluateDuringCycle(int budget, int dropouts, GameOutcome expected)
        {
            Assert.That(CreateEvaluator().EvaluateDuringCycle(budget, ClassSize, dropouts), Is.EqualTo(expected));
        }

        [Test]
        public void EvaluateDuringCycle_InvalidArguments_Throw()
        {
            var evaluator = CreateEvaluator();

            Assert.Throws<ArgumentOutOfRangeException>(() => evaluator.EvaluateDuringCycle(-1, ClassSize, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => evaluator.EvaluateDuringCycle(100, 0, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => evaluator.EvaluateDuringCycle(100, ClassSize, -1));
        }

        // --- Après l'Abitur -----------------------------------------------------------------

        [Test]
        public void EvaluateFinal_MostPassAndHappy_IsVictory()
        {
            var remaining = new List<StudentState> { Passing(70f), Passing(70f), Passing(70f), Passing(70f) };

            Assert.That(CreateEvaluator().EvaluateFinal(remaining, ClassSize, CreateAbitur()), Is.EqualTo(GameOutcome.Victory),
                "4 réussites sur 6 au départ (2 décrochés) : plus de la moitié.");
        }

        [Test]
        public void EvaluateFinal_ExactlyHalfPass_IsNotVictory()
        {
            var remaining = new List<StudentState> { Passing(80f), Passing(80f), Passing(80f), Failing(80f) };

            Assert.That(CreateEvaluator().EvaluateFinal(remaining, ClassSize, CreateAbitur()), Is.EqualTo(GameOutcome.EndedWithoutVictory),
                "3 réussites sur 6 : la moitié pile, pas la majorité. Les décrochés comptent comme des échecs.");
        }

        [Test]
        public void EvaluateFinal_SuccessfulButExhausted_IsNotVictory()
        {
            var remaining = new List<StudentState> { Passing(59f), Passing(59f), Passing(59f), Passing(59f) };

            Assert.That(CreateEvaluator().EvaluateFinal(remaining, ClassSize, CreateAbitur()), Is.EqualTo(GameOutcome.EndedWithoutVictory),
                "Réussir en épuisant la classe n'est pas une victoire.");
        }

        [Test]
        public void EvaluateFinal_AverageMotivationExactlyAtThreshold_IsVictory()
        {
            var remaining = new List<StudentState> { Passing(50f), Passing(70f), Passing(55f), Passing(65f) };

            Assert.That(CreateEvaluator().EvaluateFinal(remaining, ClassSize, CreateAbitur()), Is.EqualTo(GameOutcome.Victory),
                "Moyenne = (50 + 70 + 55 + 65) / 4 = 60 : « au moins 60 ».");
        }

        [Test]
        public void EvaluateFinal_NobodyLeft_IsNotVictory()
        {
            Assert.That(CreateEvaluator().EvaluateFinal(new List<StudentState>(), ClassSize, CreateAbitur()),
                Is.EqualTo(GameOutcome.EndedWithoutVictory));
        }

        [Test]
        public void EvaluateFinal_InvalidArguments_Throw()
        {
            var evaluator = CreateEvaluator();
            var remaining = new List<StudentState> { Passing(70f) };

            Assert.Throws<ArgumentNullException>(() => evaluator.EvaluateFinal(null, ClassSize, CreateAbitur()));
            Assert.Throws<ArgumentNullException>(() => evaluator.EvaluateFinal(remaining, ClassSize, null));
            Assert.Throws<ArgumentOutOfRangeException>(() => evaluator.EvaluateFinal(remaining, 0, CreateAbitur()));
        }
    }
}
