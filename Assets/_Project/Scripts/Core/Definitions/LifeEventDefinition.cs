using System.Collections.Generic;
using UnityEngine;

namespace AbibacGame.Core
{
    /// <summary>
    /// Un événement de vie (étape 7) : une petite histoire qui arrive à la classe ou à un élève, et entre
    /// lesquels le joueur choisit une réaction. Exemple : « Lena a raté son bus ».
    /// Clic droit > Create > Abibac > Événement de vie. Les assets sont dans Data/Events ; le menu
    /// Abibac > Créer la classe d'exemple les branche sur le LifeEventPanel.
    /// </summary>
    [CreateAssetMenu(fileName = "NouvelEvenement", menuName = "Abibac/Événement de vie")]
    public sealed class LifeEventDefinition : ScriptableObject
    {
        [SerializeField] private string _title = "Événement";
        [Tooltip("{eleve} est remplacé par le prénom de l'élève concerné.")]
        [TextArea(2, 5)] [SerializeField] private string _text = "";
        [SerializeField] private EventTarget _target = EventTarget.WholeClass;
        [Tooltip("Poids dans le tirage : 2 = deux fois plus fréquent que 1 ; 0 = jamais.")]
        [Min(0f)] [SerializeField] private float _weight = 1f;
        [Tooltip("Objectif à atteindre pour que l'événement puisse arriver (vide = toujours possible).")]
        [SerializeField] private GoalDefinition _requiredGoal;
        [SerializeField] private List<LifeEventChoice> _choices = new List<LifeEventChoice>();

        public string Title => _title;
        public string Text => _text;
        public EventTarget Target => _target;
        public float Weight => _weight;
        public GoalDefinition RequiredGoal => _requiredGoal;
        public IReadOnlyList<LifeEventChoice> Choices => _choices;
    }
}
