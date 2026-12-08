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
            if (slots == null) throw new ArgumentNullException(nameof(slots));
            if (teacherEnergies == null) throw new ArgumentNullException(nameof(teacherEnergies));
            if (budgetEuros < 0) throw new ArgumentOutOfRangeException(nameof(budgetEuros), "Budget cannot be negative.");

            // 1. Un TeacherWeek par prof, créé UNE fois avant la boucle : l'énergie dépensée au lundi
            //    doit manquer au vendredi. (TeacherWeek refuse 0 point : un prof à 0 n'a pas de semaine.)
            var weeks = new TeacherWeek[teacherEnergies.Count];
            for (int t = 0; t < teacherEnergies.Count; t++)
            {
                if (teacherEnergies[t] < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(teacherEnergies), $"Teacher energy at index {t} cannot be negative.");
                }
                weeks[t] = teacherEnergies[t] > 0 ? new TeacherWeek(teacherEnergies[t]) : null;
            }

            // Une COPIE du budget, partagée par tous les créneaux : ce qu'on paie au 1er créneau manque au suivant.
            var budget = new SectionBudget(budgetEuros);

            // 2. Les créneaux dans l'ordre : premier arrivé, premier servi.
            var results = new bool[slots.Count];
            for (int i = 0; i < slots.Count; i++)
            {
                SlotCost slot = slots[i];
                if (slot.IsEmpty)
                {
                    results[i] = true;
                    continue;
                }
                if (slot.TeacherIndex < 0 || slot.TeacherIndex >= teacherEnergies.Count)
                {
                    throw new ArgumentOutOfRangeException(nameof(slots), $"Slot at index {i} has an invalid TeacherIndex.");
                }

                TeacherWeek week = weeks[slot.TeacherIndex];
                results[i] = week != null
                    ? week.TryPlan(slot.EnergyCost, slot.EuroCost, budget) // atomique : tout ou rien
                    : slot.EnergyCost == 0 && budget.TrySpend(slot.EuroCost);
            }

            // 3.
            return results;
        }
    }
}
