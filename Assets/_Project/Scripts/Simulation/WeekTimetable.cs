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
        public WeekTimetable(IReadOnlyList<int> slotTeachers)
        {
            // TODO (Mathis)
            throw new NotImplementedException("Exercice 10a : constructeur");
        }

        public int SlotCount => throw new NotImplementedException("Exercice 10a : SlotCount");

        /// <summary>Indice du prof qui tient ce créneau.</summary>
        public int TeacherOf(int slot)
        {
            // TODO (Mathis)
            throw new NotImplementedException("Exercice 10a : TeacherOf");
        }

        /// <summary>Action placée dans ce créneau, ou null s'il est vide.</summary>
        public TAction ActionAt(int slot)
        {
            // TODO (Mathis)
            throw new NotImplementedException("Exercice 10a : ActionAt");
        }

        public void Assign(int slot, TAction action)
        {
            // TODO (Mathis)
            throw new NotImplementedException("Exercice 10a : Assign");
        }

        public void Clear(int slot)
        {
            // TODO (Mathis)
            throw new NotImplementedException("Exercice 10a : Clear");
        }

        /// <summary>Vide tous les créneaux (nouvelle semaine).</summary>
        public void ClearAll()
        {
            // TODO (Mathis)
            throw new NotImplementedException("Exercice 10a : ClearAll");
        }
    }
}
