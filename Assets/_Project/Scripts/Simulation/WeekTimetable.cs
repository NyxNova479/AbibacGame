using System;
using System.Collections.Generic;

namespace AbibacGame.Simulation
{
    /// <summary>
    /// EXERCICE 10a — à implémenter par Mathis.
    /// L'emploi du temps d'une semaine : une suite de CRÉNEAUX de cours, chacun tenu par un prof (son indice),
    /// dans lequel le joueur place une action (ou rien). Les créneaux se jouent dans l'ordre.
    ///
    /// Classe GÉNÉRIQUE : TAction est le type de l'action. Simulation ne connaît pas TeacherActionDefinition
    /// (qui est dans Core) ; le GameLoop utilisera WeekTimetable&lt;TeacherActionDefinition&gt;, et les tests
    /// utilisent de simples string. Même code, n'importe quel type : c'est tout l'intérêt des génériques.
    /// « where TAction : class » autorise null, qui veut dire « créneau vide ».
    ///
    /// Règles :
    ///   - constructeur : liste null → ArgumentNullException ; vide ou indice de prof négatif → ArgumentException ;
    ///     copie défensive de la liste (comme PatrolRoute) ; au départ, tous les créneaux sont vides ;
    ///   - un numéro de créneau hors de [0, SlotCount[ → ArgumentOutOfRangeException (partout) ;
    ///   - Assign remplace l'action du créneau ; action null → ArgumentNullException (pour vider : Clear).
    /// </summary>
    public sealed class WeekTimetable<TAction> where TAction : class
    {
        private readonly List<int> _slotTeachers;
        private readonly List<TAction> _slotActions;

        public WeekTimetable(IReadOnlyList<int> slotTeachers)
        {
            // TODO (Mathis)

            if (slotTeachers == null)
            {
                throw new ArgumentNullException(nameof(slotTeachers), "slotTeachers cannot be null.");
            }
            if (slotTeachers.Count == 0)
            {
                throw new ArgumentException("slotTeachers cannot be empty.", nameof(slotTeachers));
            }
            for (int i = 0; i < slotTeachers.Count; i++)
            {
                if (slotTeachers[i] < 0)
                {
                    throw new ArgumentException($"Slot {i} has a negative teacher index.", nameof(slotTeachers));
                }
            }

            _slotTeachers = new List<int>(slotTeachers);
            _slotActions = new List<TAction>(_slotTeachers.Count);
            for (int i = 0; i < _slotTeachers.Count; i++)
            {
                _slotActions.Add(null);
            }
        }

        public int SlotCount => _slotTeachers.Count;

        /// <summary>Indice du prof qui tient ce créneau.</summary>
        public int TeacherOf(int slot)
        {
            // TODO (Mathis)
            if (slot < 0 || slot >= _slotTeachers.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(slot), "slot is out of range.");
            }
            
            return _slotTeachers[slot];
        }

        /// <summary>Action placée dans ce créneau, ou null s'il est vide.</summary>
        public TAction ActionAt(int slot)
        {
            // TODO (Mathis)
            if (slot < 0 || slot >= _slotActions.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(slot), "slot is out of range.");
            }
            return _slotActions[slot];
        }

        public void Assign(int slot, TAction action)
        {
            // TODO (Mathis)
            if (slot < 0 || slot >= _slotActions.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(slot), "slot is out of range.");
            }
            if (action == null)
            {
                throw new ArgumentNullException(nameof(action), "action cannot be null.");
            }
            _slotActions[slot] = action;
        }

        public void Clear(int slot)
        {
            // TODO (Mathis)
            if (slot < 0 || slot >= _slotActions.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(slot), "slot is out of range.");
            }
            _slotActions[slot] = null;
        }

        /// <summary>Vide tous les créneaux (nouvelle semaine).</summary>
        public void ClearAll()
        {
            // TODO (Mathis)
            for (int i = 0; i < _slotActions.Count; i++)
            {
                _slotActions[i] = null;
            }
        }
    }
}
