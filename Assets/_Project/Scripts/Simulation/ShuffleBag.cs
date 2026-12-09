using System;

namespace AbibacGame.Simulation
{
    /// <summary>
    /// « Sac mélangé » (étape 7, écrit par Claude) : renvoie chaque indice de 0 à count-1 une fois, dans un ordre
    /// au hasard, puis remélange. Contrairement à un tirage au hasard simple, aucune question du mini-exercice
    /// d'allemand ne revient avant que toutes soient passées, et jamais deux fois de suite.
    /// </summary>
    public sealed class ShuffleBag
    {
        private readonly int[] _order;
        private readonly Random _random;
        private int _next;
        private int _last = -1;

        public ShuffleBag(int count, Random random)
        {
            if (count < 1) throw new ArgumentOutOfRangeException(nameof(count));
            _random = random ?? throw new ArgumentNullException(nameof(random));
            _order = new int[count];
            for (int i = 0; i < count; i++)
            {
                _order[i] = i;
            }

            _next = count; // vide : le premier Next() mélange
        }

        public int Count => _order.Length;

        public int Next()
        {
            if (_next >= _order.Length)
            {
                Shuffle();
                _next = 0;
            }

            _last = _order[_next++];
            return _last;
        }

        // Fisher-Yates ; si le nouveau tour commencerait par le dernier indice sorti, on l'échange avec un autre.
        private void Shuffle()
        {
            for (int i = _order.Length - 1; i > 0; i--)
            {
                int j = _random.Next(i + 1);
                (_order[i], _order[j]) = (_order[j], _order[i]);
            }

            if (_order.Length > 1 && _order[0] == _last)
            {
                int swapWith = 1 + _random.Next(_order.Length - 1);
                (_order[0], _order[swapWith]) = (_order[swapWith], _order[0]);
            }
        }
    }
}
