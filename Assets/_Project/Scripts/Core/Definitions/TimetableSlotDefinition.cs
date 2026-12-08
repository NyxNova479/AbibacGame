using System;
using UnityEngine;

namespace AbibacGame.Core
{
    /// <summary>Un créneau de l'emploi du temps type : un libellé (« Lundi ») et le prof qui fait cours.</summary>
    [Serializable]
    public sealed class TimetableSlotDefinition
    {
        [SerializeField] private string _label = "Lundi";
        [SerializeField] private TeacherDefinition _teacher;

        public string Label => _label;
        public TeacherDefinition Teacher => _teacher;
    }
}
