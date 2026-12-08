using System;
using UnityEngine;

namespace AbibacGame.UI
{
    /// <summary>Décor d'une salle (histoire ou littérature) : tuile de sol et affiche murale.</summary>
    [Serializable]
    public sealed class RoomTheme
    {
        [Tooltip("Tuile de sol, répétée sur toute la salle. Vide : couleur de secours.")]
        [SerializeField] private Sprite _floor;
        [SerializeField] private Sprite _poster;
        [SerializeField] private Color _fallbackFloorColor = new Color(0.86f, 0.80f, 0.68f);

        public RoomTheme() { }

        public RoomTheme(Color fallbackFloorColor)
        {
            _fallbackFloorColor = fallbackFloorColor;
        }

        public Sprite Floor => _floor;
        public Sprite Poster => _poster;
        public Color FallbackFloorColor => _fallbackFloorColor;
    }
}
