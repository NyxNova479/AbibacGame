using AbibacGame.UI;
using NUnit.Framework;
using UnityEngine;

namespace AbibacGame.Tests.EditMode
{
    /// <summary>Tests de l'EXERCICE 5b. Dégradé rouge → jaune → vert.</summary>
    [Category("Exercice5")]
    public class MotivationPaletteTests
    {
        private const float Tolerance = 0.001f;

        private static Color Evaluate(float motivation) =>
            MotivationPalette.Evaluate(motivation, Color.red, Color.yellow, Color.green);

        private static void AssertColor(Color actual, float r, float g, float b)
        {
            Assert.That(actual.r, Is.EqualTo(r).Within(Tolerance), "rouge");
            Assert.That(actual.g, Is.EqualTo(g).Within(Tolerance), "vert");
            Assert.That(actual.b, Is.EqualTo(b).Within(Tolerance), "bleu");
        }

        [Test]
        public void Extremes_AndMiddle_AreTheThreeColors()
        {
            AssertColor(Evaluate(0f), 1f, 0f, 0f);
            AssertColor(Evaluate(50f), 1f, 0.9216f, 0.0157f); // Color.yellow de Unity n'est pas (1, 1, 0) pile
            AssertColor(Evaluate(100f), 0f, 1f, 0f);
        }

        [Test]
        public void Quarter_IsHalfwayBetweenLowAndMid()
        {
            AssertColor(Evaluate(25f), 1f, 0.4608f, 0.0078f);
        }

        [Test]
        public void ThreeQuarters_IsHalfwayBetweenMidAndHigh()
        {
            AssertColor(Evaluate(75f), 0.5f, 0.9608f, 0.0078f);
        }

        [Test]
        public void OutOfRange_IsClamped()
        {
            AssertColor(Evaluate(-20f), 1f, 0f, 0f);
            AssertColor(Evaluate(150f), 0f, 1f, 0f);
        }
    }
}
