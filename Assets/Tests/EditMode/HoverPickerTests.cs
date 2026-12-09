using System;
using System.Collections.Generic;
using AbibacGame.UI;
using NUnit.Framework;
using UnityEngine;

namespace AbibacGame.Tests.EditMode
{
    /// <summary>Tests de l'EXERCICE 12 : le personnage sous la souris.</summary>
    [Category("Exercice12")]
    public class HoverPickerTests
    {
        [Test]
        public void NoPoints_ReturnsMinusOne()
        {
            Assert.That(HoverPicker.FindClosest(new List<Vector2>(), Vector2.zero, 1f), Is.EqualTo(-1));
        }

        [Test]
        public void PointInsideRadius_IsFound()
        {
            var points = new List<Vector2> { new Vector2(0.3f, 0.4f) }; // distance 0.5

            Assert.That(HoverPicker.FindClosest(points, Vector2.zero, 1f), Is.EqualTo(0));
        }

        [Test]
        public void PointOutsideRadius_IsIgnored()
        {
            var points = new List<Vector2> { new Vector2(3f, 4f) }; // distance 5

            Assert.That(HoverPicker.FindClosest(points, Vector2.zero, 4.9f), Is.EqualTo(-1));
        }

        [Test]
        public void PointExactlyOnRadius_Counts()
        {
            var points = new List<Vector2> { new Vector2(0f, 2f) };

            Assert.That(HoverPicker.FindClosest(points, Vector2.zero, 2f), Is.EqualTo(0));
        }

        [Test]
        public void ClosestOfSeveral_Wins_EvenIfNotFirst()
        {
            var points = new List<Vector2> { new Vector2(0.9f, 0f), new Vector2(0f, 0.2f), new Vector2(-0.5f, 0f) };

            Assert.That(HoverPicker.FindClosest(points, Vector2.zero, 1f), Is.EqualTo(1));
        }

        [Test]
        public void Tie_FirstInListWins()
        {
            var points = new List<Vector2> { new Vector2(5f, 5f), new Vector2(0.5f, 0f), new Vector2(-0.5f, 0f) };

            Assert.That(HoverPicker.FindClosest(points, Vector2.zero, 1f), Is.EqualTo(1));
        }

        [Test]
        public void CursorAwayFromOrigin_UsesDistanceToCursor()
        {
            var points = new List<Vector2> { new Vector2(0f, 0f), new Vector2(10f, 10f) };

            Assert.That(HoverPicker.FindClosest(points, new Vector2(9.6f, 10.2f), 1f), Is.EqualTo(1));
        }

        [Test]
        public void ZeroRadius_OnlyExactPosition()
        {
            var points = new List<Vector2> { new Vector2(1f, 1f), new Vector2(2f, 2f) };

            Assert.That(HoverPicker.FindClosest(points, new Vector2(2f, 2f), 0f), Is.EqualTo(1));
            Assert.That(HoverPicker.FindClosest(points, new Vector2(2.01f, 2f), 0f), Is.EqualTo(-1));
        }

        [Test]
        public void FartherPointAfterCloserOne_IsNotPicked()
        {
            // Régression : en grandes distances, comparer des d² à un « rayon » devenu d² choisissait le plus loin.
            var points = new List<Vector2> { new Vector2(2f, 0f), new Vector2(3f, 0f) };

            Assert.That(HoverPicker.FindClosest(points, Vector2.zero, 5f), Is.EqualTo(0));
        }

        [Test]
        public void InvalidArguments_Throw()
        {
            Assert.Throws<ArgumentNullException>(() => HoverPicker.FindClosest(null, Vector2.zero, 1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => HoverPicker.FindClosest(new List<Vector2>(), Vector2.zero, -0.1f));
        }
    }
}
