using System;
using System.Collections.Generic;
using AbibacGame.Simulation;
using NUnit.Framework;

namespace AbibacGame.Tests.EditMode
{
    /// <summary>Tests du sac mélangé des questions d'allemand (étape 7, écrit par Claude).</summary>
    [Category("Etape7")]
    public class ShuffleBagTests
    {
        [Test]
        public void EachIndexOncePerRound()
        {
            var bag = new ShuffleBag(5, new Random(3));
            for (int round = 0; round < 4; round++)
            {
                var seen = new HashSet<int>();
                for (int i = 0; i < 5; i++)
                {
                    int index = bag.Next();
                    Assert.That(index, Is.InRange(0, 4));
                    Assert.That(seen.Add(index), Is.True, $"Indice {index} sorti deux fois dans le tour {round}.");
                }
            }
        }

        [Test]
        public void NeverSameIndexTwiceInARow()
        {
            var bag = new ShuffleBag(3, new Random(7));
            int previous = bag.Next();
            for (int i = 0; i < 300; i++)
            {
                int index = bag.Next();
                Assert.That(index, Is.Not.EqualTo(previous));
                previous = index;
            }
        }

        [Test]
        public void SingleItem_AlwaysZero()
        {
            var bag = new ShuffleBag(1, new Random(1));
            Assert.That(bag.Next(), Is.EqualTo(0));
            Assert.That(bag.Next(), Is.EqualTo(0));
        }

        [Test]
        public void EmptyBag_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new ShuffleBag(0, new Random(1)));
        }
    }
}
