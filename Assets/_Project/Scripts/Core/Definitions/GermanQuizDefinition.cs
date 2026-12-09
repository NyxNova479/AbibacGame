using System.Collections.Generic;
using UnityEngine;

namespace AbibacGame.Core
{
    /// <summary>
    /// Banque de questions du mini-exercice d'allemand (étape 7). Une question par semaine, facultative :
    /// une bonne réponse donne un bonus d'efficacité aux cours de la semaine (GameLoop, section « Mini-exercice »).
    /// Clic droit > Create > Abibac > Questions d'allemand. Asset : Data/Quiz/QuestionsAllemand.
    /// Mathis : c'est l'endroit idéal pour ajouter tes propres questions (œuvres étudiées, vécu d'Abibac).
    /// </summary>
    [CreateAssetMenu(fileName = "QuestionsAllemand", menuName = "Abibac/Questions d'allemand")]
    public sealed class GermanQuizDefinition : ScriptableObject
    {
        [SerializeField] private List<GermanQuestion> _questions = new List<GermanQuestion>();

        public IReadOnlyList<GermanQuestion> Questions => _questions;
    }
}
