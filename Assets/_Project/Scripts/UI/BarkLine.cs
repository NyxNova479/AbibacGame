using System;
using UnityEngine;

namespace AbibacGame.UI
{
    /// <summary>Une réplique de bulle : en allemand, avec sa traduction (affichée au survol).</summary>
    [Serializable]
    public sealed class BarkLine
    {
        [SerializeField] private BarkSpeaker _speaker = BarkSpeaker.Student;
        [SerializeField] private string _german = "";
        [SerializeField] private string _french = "";

        public BarkSpeaker Speaker => _speaker;
        public string German => _german;
        public string French => _french;
    }
}
