using System;
using UnityEngine;

namespace AbibacGame.Core
{
    /// <summary>
    /// Une question du mini-exercice d'allemand : une phrase à trous (« ___ »), sa traduction en indice,
    /// trois propositions et l'explication affichée après la réponse.
    /// </summary>
    [Serializable]
    public sealed class GermanQuestion
    {
        [Tooltip("Phrase en allemand ; « ___ » marque le trou.")]
        [TextArea] [SerializeField] private string _prompt = "";
        [Tooltip("Traduction ou indice en français, montré au survol.")]
        [TextArea] [SerializeField] private string _hint = "";
        [SerializeField] private string[] _choices = new string[3];
        [SerializeField] private int _correctIndex;
        [Tooltip("Courte règle de grammaire ou de vocabulaire, affichée après la réponse.")]
        [TextArea] [SerializeField] private string _explanation = "";

        public string Prompt => _prompt;
        public string Hint => _hint;
        public string[] Choices => _choices;
        public int CorrectIndex => _correctIndex;
        public string Explanation => _explanation;

        public bool IsValid => _choices != null && _choices.Length >= 2 && _correctIndex >= 0 && _correctIndex < _choices.Length;
    }
}
