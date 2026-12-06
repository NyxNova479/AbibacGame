using AbibacGame.Core;
using NUnit.Framework;
using UnityEngine;

namespace AbibacGame.Tests.EditMode
{
    /// <summary>Tests de l'EXERCICE 4b. Ils utilisent les valeurs par défaut des champs (comme StudentSetup).</summary>
    [Category("Exercice4")]
    public class StudentDefinitionTests
    {
        private StudentDefinition _definition;

        [SetUp]
        public void SetUp()
        {
            // En test, on crée un ScriptableObject en mémoire, sans fichier .asset.
            _definition = ScriptableObject.CreateInstance<StudentDefinition>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_definition);
        }

        [Test]
        public void CreateState_UsesDefaultValues()
        {
            var state = _definition.CreateState();

            Assert.That(state.Name, Is.EqualTo(_definition.DisplayName));
            Assert.That(state.Motivation, Is.EqualTo(50f));
            Assert.That(state.Energy, Is.EqualTo(80f));
            Assert.That(state.Stress, Is.EqualTo(30f));
            Assert.That(state.GermanLevel, Is.EqualTo(10f));
        }

        [Test]
        public void CreateState_ReturnsIndependentStates()
        {
            // La règle d'or : modifier un état de simulation ne touche ni l'asset, ni les autres états.
            var first = _definition.CreateState();
            first.Motivation = 0f;

            var second = _definition.CreateState();

            Assert.That(second, Is.Not.SameAs(first));
            Assert.That(second.Motivation, Is.EqualTo(50f));
        }

        [Test]
        public void CreatePlan_UsesDefaultHours()
        {
            var plan = _definition.CreatePlan();

            Assert.That(plan.GermanHours, Is.EqualTo(5f));
            Assert.That(plan.HistoryHours, Is.EqualTo(5f));
        }
    }
}
