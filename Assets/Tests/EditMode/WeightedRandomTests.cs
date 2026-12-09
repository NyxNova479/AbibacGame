using System;
using System.Collections.Generic;
using AbibacGame.Simulation;
using NUnit.Framework;

namespace AbibacGame.Tests.EditMode
{
    /// <summary>Tests du tirage pondéré (étape 7, écrit par Claude).</summary>
    [Category("Etape7")]
    public class WeightedRandomTests
    {
        [Test]
        public void AllZero_ReturnsMinusOne()
        {
            Assert.That(WeightedRandom.PickIndex(new List<float> { 0f, 0f }, new Random(1)), Is.EqualTo(-1));
            Assert.That(WeightedRandom.PickIndex(new List<float>(), new Random(1)), Is.EqualTo(-1));
        }

        [Test]
        public void ZeroWeight_NeverPicked()
        {
            var random = new Random(3);
            for (int i = 0; i < 500; i++)
            {
                Assert.That(WeightedRandom.PickIndex(new List<float> { 1f, 0f, 1f }, random), Is.Not.EqualTo(1));
            }
        }

        [Test]
        public void Frequencies_FollowWeights()
        {
            var random = new Random(42);
            var counts = new int[2];
            for (int i = 0; i < 10000; i++)
            {
                counts[WeightedRandom.PickIndex(new List<float> { 1f, 3f }, random)]++;
            }

            Assert.That(counts[1] / 10000f, Is.EqualTo(0.75f).Within(0.03f));
        }

        [Test]
        public void InvalidArguments_Throw()
        {
            Assert.Throws<ArgumentNullException>(() => WeightedRandom.PickIndex(null, new Random(1)));
            Assert.Throws<ArgumentNullException>(() => WeightedRandom.PickIndex(new List<float>(), null));
        }
    }
}
