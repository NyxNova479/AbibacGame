using System;
using UnityEngine;

namespace AbibacGame.Core
{
    /// <summary>Une action qu'un objectif ajoute à la liste d'un prof quand il est atteint.</summary>
    [Serializable]
    public sealed class UnlockedAction
    {
        [SerializeField] private TeacherDefinition _teacher;
        [SerializeField] private TeacherActionDefinition _action;

        public TeacherDefinition Teacher => _teacher;
        public TeacherActionDefinition Action => _action;
    }
}
