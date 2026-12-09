using System;
using AbibacGame.Simulation;
using NUnit.Framework;

namespace AbibacGame.Tests.EditMode
{
    /// <summary>Tests de l'EXERCICE 13 : la lassitude. Les actions sont de simples chaînes ici.</summary>
    [Category("Exercice13")]
    public class ActionFatigueTests
    {
        private const string Debate = "Débat";
        private const string Museum = "Musée";

        private static ActionFatigue<string> Create() => new ActionFatigue<string>(0.2f, 0.4f, 1f);

        [Test]
        public void NewAction_FullEfficiency()
        {
            var fatigue = Create();

            Assert.That(fatigue.EfficiencyOf(Debate), Is.EqualTo(1f));
            Assert.That(fatigue.Use(Debate), Is.EqualTo(1f), "La première utilisation est pleine.");
        }

        [Test]
        public void RepeatedUse_LosesEfficiency()
        {
            var fatigue = Create();

            fatigue.Use(Debate);
            fatigue.EndWeek();
            Assert.That(fatigue.Use(Debate), Is.EqualTo(0.8f).Within(1e-5f));
            fatigue.EndWeek();
            Assert.That(fatigue.Use(Debate), Is.EqualTo(0.6f).Within(1e-5f));
        }

        [Test]
        public void TwiceInSameWeek_SecondIsAlreadyTired()
        {
            var fatigue = Create();

            Assert.That(fatigue.Use(Debate), Is.EqualTo(1f));
            Assert.That(fatigue.Use(Debate), Is.EqualTo(0.8f).Within(1e-5f));
        }

        [Test]
        public void Efficiency_NeverBelowMinimum()
        {
            var fatigue = Create();
            for (int i = 0; i < 10; i++)
            {
                fatigue.Use(Debate);
            }

            Assert.That(fatigue.EfficiencyOf(Debate), Is.EqualTo(0.4f).Within(1e-5f));
        }

        [Test]
        public void EfficiencyOf_DoesNotChangeAnything()
        {
            var fatigue = Create();
            fatigue.EfficiencyOf(Debate);
            fatigue.EfficiencyOf(Debate);

            Assert.That(fatigue.Use(Debate), Is.EqualTo(1f));
        }

        [Test]
        public void UnusedAction_RecoversAtEndOfWeek_UsedOneDoesNot()
        {
            var fatigue = Create();
            fatigue.Use(Debate);
            fatigue.Use(Debate);
            fatigue.Use(Museum);
            fatigue.EndWeek(); // les deux ont servi : pas de récupération
            Assert.That(fatigue.EfficiencyOf(Debate), Is.EqualTo(0.6f).Within(1e-5f));
            Assert.That(fatigue.EfficiencyOf(Museum), Is.EqualTo(0.8f).Within(1e-5f));

            fatigue.Use(Museum);
            fatigue.EndWeek(); // le débat n'a pas servi : 2 → 1
            Assert.That(fatigue.EfficiencyOf(Debate), Is.EqualTo(0.8f).Within(1e-5f));
        }

        [Test]
        public void Recovery_StopsAtZero()
        {
            var fatigue = new ActionFatigue<string>(0.2f, 0.4f, 5f);
            fatigue.Use(Debate);
            fatigue.EndWeek(); // utilisé : pas de récupération
            fatigue.EndWeek(); // 1 − 5 → 0, pas −4

            Assert.That(fatigue.EfficiencyOf(Debate), Is.EqualTo(1f));
            Assert.That(fatigue.Use(Debate), Is.EqualTo(1f));
            Assert.That(fatigue.Use(Debate), Is.EqualTo(0.8f).Within(1e-5f), "Pas de « crédit » de lassitude négative.");
        }

        [Test]
        public void InvalidArguments_Throw()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new ActionFatigue<string>(-0.1f, 0.4f, 1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ActionFatigue<string>(0.2f, -0.1f, 1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ActionFatigue<string>(0.2f, 1.1f, 1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ActionFatigue<string>(0.2f, 0.4f, -1f));

            var fatigue = Create();
            Assert.Throws<ArgumentNullException>(() => fatigue.Use(null));
            Assert.Throws<ArgumentNullException>(() => fatigue.EfficiencyOf(null));
        }
    }
}
