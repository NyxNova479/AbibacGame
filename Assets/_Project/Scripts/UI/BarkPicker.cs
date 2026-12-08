using System;
using System.Collections.Generic;

namespace AbibacGame.UI
{
    /// <summary>
    /// EXERCICE 9 — à implémenter par Mathis.
    /// Choisit au hasard la prochaine réplique d'une bulle de dialogue (« bark » dans le jargon du jeu vidéo),
    /// SANS répéter une des dernières répliques dites : entendre « Mist, mein Stift! » deux fois de suite casse
    /// l'illusion.
    ///
    /// Le hasard est INJECTÉ (System.Random passé au constructeur) : en test, on donne une graine fixe
    /// (new Random(42)) et le tirage devient reproductible. En jeu, on donne new Random() .
    ///
    /// Règles :
    ///   - PickIndex renvoie un indice dans [0, lineCount[ ;
    ///   - il n'est pas parmi les `noRepeatWindow` derniers indices tirés ;
    ///   - si la fenêtre est trop grande pour qu'il reste un choix (fenêtre ≥ lineCount), on la réduit
    ///     à lineCount − 1 : avec 3 répliques, on évite au plus les 2 dernières ;
    ///   - lineCount ≤ 0, fenêtre négative : ArgumentOutOfRangeException ; random null : ArgumentNullException.
    ///
    /// Méthode conseillée :
    ///   1. garder les derniers tirages dans une Queue&lt;int&gt; (file : premier entré, premier sorti) ;
    ///   2. pour tirer : construire la liste des candidats (tous les indices qui ne sont PAS dans la file),
    ///      puis en prendre un au hasard avec _random.Next(candidats.Count) ;
    ///   3. ajouter l'indice tiré à la file (Enqueue) et, si elle dépasse la fenêtre, retirer le plus ancien (Dequeue).
    /// </summary>
    public sealed class BarkPicker
    {
        private readonly Random _random;

        private readonly int _lineCount;
        private readonly int _noRepeatWindow;
        private readonly Queue<int> _recentlyPicked;

        public BarkPicker(int lineCount, int noRepeatWindow, Random random)
        {
            // TODO (Mathis) : valider, ranger les paramètres, réduire la fenêtre si besoin, créer la file.
            _random = random;

            if(lineCount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(lineCount), "lineCount must be greater than 0.");
            }

            if (noRepeatWindow < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(noRepeatWindow), "noRepeatWindow must be non-negative.");
            }

            if (random == null)
            {
                throw new ArgumentNullException(nameof(random), "random must not be null.");
            }

            //Always in range
            if(_random.Next(0, lineCount) < 0 || _random.Next(0, lineCount) >= lineCount)
            {
                throw new ArgumentOutOfRangeException(nameof(lineCount), "Random index is out of range.");
            }

            // Every lines eventually comes out

            // SingleLine always zero



            _noRepeatWindow = Math.Min(noRepeatWindow, lineCount - 1);
            _lineCount = lineCount;
            _recentlyPicked = new Queue<int>();
        }

        public int PickIndex()
        {
            // TODO (Mathis)

            // Create a list of candidates that are not in the recently picked queue
            List<int> candidates = new List<int>();
            for (int i = 0; i < _lineCount; i++)
            {
                if (!_recentlyPicked.Contains(i))
                {
                    candidates.Add(i);
                }
            }
            return candidates.Count;


        }
    }
}
