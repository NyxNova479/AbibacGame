namespace AbibacGame.Core
{
    /// <summary>Sur qui portent les effets d'un événement de vie.</summary>
    public enum EventTarget
    {
        /// <summary>Toute la classe (élèves encore dans la section).</summary>
        WholeClass,

        /// <summary>Un élève tiré au hasard, nommé dans le texte par {eleve}.</summary>
        OneStudent,
    }
}
