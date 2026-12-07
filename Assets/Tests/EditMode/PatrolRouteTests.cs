using System;
using System.Collections.Generic;
using AbibacGame.UI;
using NUnit.Framework;
using UnityEngine;

namespace AbibacGame.Tests.EditMode
{
    /// <summary>
    /// Tests de l'EXERCICE 8a. Ronde rectangulaire de 4 × 3 :
    /// (0,0) → (4,0) → (4,3) → (0,3) → retour à (0,0). Longueur 4 + 3 + 4 + 3 = 14.
    /// </summary>
    [Category("Exercice8")]
    public class PatrolRouteTests
    {
        private const float Tolerance = 0.0001f;

        private static PatrolRoute Rectangle() => new PatrolRoute(new List<Vector2>
        {
            new Vector2(0f, 0f), new Vector2(4f, 0f), new Vector2(4f, 3f), new Vector2(0f, 3f),
        });

        [Test]
        public void Length_IncludesClosingSegment()
        {
            Assert.That(Rectangle().Length, Is.EqualTo(14f).Within(Tolerance));
        }

        [Test]
        public void Length_TwoPoints_IsThereAndBack()
        {
            var route = new PatrolRoute(new List<Vector2> { new Vector2(0f, 0f), new Vector2(2f, 0f) });

            Assert.That(route.Length, Is.EqualTo(4f).Within(Tolerance));
        }

        [TestCase(0f, 0f, 0f, TestName = "Départ : premier point")]
        [TestCase(2f, 2f, 0f, TestName = "Milieu du premier segment")]
        [TestCase(4f, 4f, 0f, TestName = "Pile sur le deuxième point")]
        [TestCase(5.5f, 4f, 1.5f, TestName = "Milieu du côté droit")]
        [TestCase(10f, 1f, 3f, TestName = "Sur le côté du haut, en revenant vers la gauche")]
        [TestCase(12.5f, 0f, 1.5f, TestName = "Segment de retour vers le départ")]
        [TestCase(14f, 0f, 0f, TestName = "Un tour complet : retour au départ")]
        [TestCase(16f, 2f, 0f, TestName = "Deuxième tour")]
        public void Evaluate(float distance, float expectedX, float expectedY)
        {
            Vector2 position = Rectangle().Evaluate(distance);

            Assert.That(position.x, Is.EqualTo(expectedX).Within(Tolerance));
            Assert.That(position.y, Is.EqualTo(expectedY).Within(Tolerance));
        }

        [Test]
        public void Evaluate_TwoPoints_ComesBack()
        {
            var route = new PatrolRoute(new List<Vector2> { new Vector2(0f, 0f), new Vector2(2f, 0f) });

            Assert.That(route.Evaluate(3f).x, Is.EqualTo(1f).Within(Tolerance), "Aller 2, puis 1 sur le retour.");
        }

        [Test]
        public void ChangingSourceList_DoesNotChangeRoute()
        {
            var points = new List<Vector2> { new Vector2(0f, 0f), new Vector2(2f, 0f) };
            var route = new PatrolRoute(points);

            points[1] = new Vector2(100f, 0f);

            Assert.That(route.Length, Is.EqualTo(4f).Within(Tolerance));
        }

        [Test]
        public void InvalidArguments_Throw()
        {
            Assert.Throws<ArgumentNullException>(() => new PatrolRoute(null));
            Assert.Throws<ArgumentException>(() => new PatrolRoute(new List<Vector2> { Vector2.zero }));
            Assert.Throws<ArgumentOutOfRangeException>(() => Rectangle().Evaluate(-1f));
        }
    }
}
