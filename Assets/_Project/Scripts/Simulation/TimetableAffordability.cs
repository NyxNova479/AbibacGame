using System;
using System.Collections.Generic;

namespace AbibacGame.Simulation
{
    /// <summary>
    /// EXERCICE 10b — à implémenter par Mathis.
    /// Avant de jouer la semaine, on vérifie quels créneaux on peut PAYER, dans l'ordre de la semaine :
    /// premier arrivé, premier servi. Si M. Griek n'a plus d'énergie pour son 3e créneau, celui-là saute,
    /// mais les créneaux suivants des AUTRES profs peuvent encore passer.
    ///
    /// Tu as déjà tout ce qu'il faut : TeacherWeek (énergie, exercice 6c) et SectionBudget (euros, 6a).
    ///   1. un TeacherWeek par prof (teacherEnergies[i] points), et un SectionBudget de travail
    ///      (une COPIE : on ne fait que simuler, le vrai budget ne doit pas bouger) ;
    ///   2. pour chaque créneau dans l'ordre : vide → true ; sinon → TryPlan du prof concerné ;
    ///   3. renvoyer le tableau des résultats.
    ///
    /// Validation : listes null → ArgumentNullException ; budget négatif → ArgumentOutOfRangeException ;
    /// créneau dont le prof n'existe pas → ArgumentOutOfRangeException.
    /// </summary>
    public static class TimetableAffordability
    {
        /// <summary>Pour chaque créneau : vrai si son action peut être jouée (ou s'il est vide).</summary>
        public static bool[] Evaluate(IReadOnlyList<SlotCost> slots, IReadOnlyList<int> teacherEnergies, int budgetEuros)
        {
            // TODO (Mathis)
            ///   1. un TeacherWeek par prof (teacherEnergies[i] points), et un SectionBudget de travail
            ///      (une COPIE : on ne fait que simuler, le vrai budget ne doit pas bouger) ;
            ///   2. pour chaque créneau dans l'ordre : vide → true ; sinon → TryPlan du prof concerné ;
            ///   3. renvoyer le tableau des résultats.

            if (slots == null) throw new ArgumentNullException(nameof(slots));
            if (teacherEnergies == null) throw new ArgumentNullException(nameof(teacherEnergies));
            if (budgetEuros < 0) throw new ArgumentOutOfRangeException(nameof(budgetEuros), "Budget cannot be negative.");
            for(int i = 0; i < slots.Count; i++)
            {
                var slot = slots[i];
                if (!slot.IsEmpty && (slot.TeacherIndex < 0 || slot.TeacherIndex >= teacherEnergies.Count))
                {
                    throw new ArgumentOutOfRangeException(nameof(slots), $"Slot at index {i} has an invalid TeacherIndex.");
                }
            }
            for (int i = 0; i < teacherEnergies.Count; i++)
            {
                if (teacherEnergies[i] < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(teacherEnergies), $"Teacher energy at index {i} cannot be negative.");
                }
            }
 
            bool[] results = new bool[slots.Count];
            for (int i = 0; i < slots.Count; i++)
            {
                TeacherWeek teacherWeek = new TeacherWeek(teacherEnergies[i]);
                SectionBudget budget = new SectionBudget(budgetEuros);

                SlotCost slot = slots[i];
                if (slot.IsEmpty)
                {
                    results[i] = true;
                    continue;
                }
                if (slot.TeacherIndex < 0 || slot.TeacherIndex >= teacherEnergies.Count)
                {
                    throw new ArgumentOutOfRangeException(nameof(slots), "Invalid teacher index.");
                }
                results[i] = teacherEnergies[slot.TeacherIndex] >= slot.EnergyCost && budget.CanAfford(slot.EuroCost);
            }
            return results;
        }
    }
}
