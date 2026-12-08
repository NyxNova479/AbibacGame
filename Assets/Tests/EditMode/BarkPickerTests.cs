using System;
using System.Collections.Generic;
using AbibacGame.UI;
using NUnit.Framework;

namespace AbibacGame.Tests.EditMode
{
    /// <summary>
    /// Tests de l'EXERCICE 9. Le hasard a une graine fixe : chaque lancement tire la même suite.
    /// On ne vérifie pas QUELS indices sortent, mais des PROPRIÉTÉS vraies pour n'importe quel tirage.
    /// </summary>
    [Category("Exercice9")]
    public class BarkPickerTests
    {
        private const int Draws = 1000;

        [Test]
        public void AlwaysInRange()
        {
            var picker = new BarkPicker(lineCount: 5, noRepeatWindow: 2, new Random(42));

            for (int i = 0; i < Draws; i++)
            {
                Assert.That(picker.PickIndex(), Is.InRange(0, 4));
            }
        }

        [Test]
        public void NeverRepeatsInsideWindow()
        {
            var picker = new BarkPicker(lineCount: 5, noRepeatWindow: 2, new Random(42));
            var history = new List<int>();

            for (int i = 0; i < Draws; i++)
            {
                int index = picker.PickIndex();
                int start = Math.Max(0, history.Count - 2);
                Assert.That(history.GetRange(start, history.Count - start), Does.Not.Contain(index.ToString()),
                    $"Tirage {i} : {index} vient déjà d'être dit.");
                history.Add(index);
            }
        }

        [Test]
        public void EveryLineEventuallyComesOut()
        {
            var picker = new BarkPicker(lineCount: 5, noRepeatWindow: 2, new Random(42));
            var seen = new HashSet<int>();

            for (int i = 0; i < Draws; i++)
            {
                seen.Add(picker.PickIndex());
            }

            Assert.That(seen.Count, Is.EqualTo(5));
        }

        [Test]
        public void SingleLine_AlwaysZero()
        {
            var picker = new BarkPicker(lineCount: 1, noRepeatWindow: 3, new Random(42));

            for (int i = 0; i < 10; i++)
            {
                Assert.That(picker.PickIndex(), Is.EqualTo(0), "Une seule réplique : la fenêtre est réduite à 0.");
            }
        }

        [Test]
        public void WindowTooBig_IsReduced_SoThreeLinesCycle()
        {
            // Fenêtre 10 avec 3 répliques → réduite à 2 : chaque tirage est forcé, les 3 répliques tournent.
            var picker = new BarkPicker(lineCount: 3, noRepeatWindow: 10, new Random(42));
            int first = picker.PickIndex();
            int second = picker.PickIndex();
            int third = picker.PickIndex();

            Assert.That(new[] { first, second, third }, Is.EquivalentTo(new[] { 0, 1, 2 }));
            Assert.That(picker.PickIndex(), Is.EqualTo(first));
        }

        [Test]
        public void SameSeed_SameSequence()
        {
            var a = new BarkPicker(5, 2, new Random(7));
            var b = new BarkPicker(5, 2, new Random(7));

            for (int i = 0; i < 20; i++)
            {
                Assert.That(a.PickIndex(), Is.EqualTo(b.PickIndex()));
            }
        }

        [Test]
        public void InvalidArguments_Throw()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new BarkPicker(0, 1, new Random(1)));
            Assert.Throws<ArgumentOutOfRangeException>(() => new BarkPicker(3, -1, new Random(1)));
            Assert.Throws<ArgumentNullException>(() => new BarkPicker(3, 1, null));
        }
    }
}
