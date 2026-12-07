using System;

namespace AbibacGame.Simulation
{
    /// <summary>
    /// EXERCICE 6b — à implémenter par Mathis.
    /// Applique l'effet d'une action de prof à un élève, multiplié par une EFFICACITÉ :
    /// plus tard, le score du mini-exercice d'allemand (×0,8 à ×1,3) et la relation prof-élève.
    ///
    /// Choix de design (simple pour commencer) : l'efficacité multiplie TOUT, y compris les variations
    /// négatives. Une action bien menée fatigue donc un peu plus. Question à te poser après l'exercice :
    /// est-ce le comportement qu'on veut ? (Les tests actuels figent ce choix ; on pourra le changer.)
    ///
    /// Règles :
    ///   - efficiency négative : ArgumentOutOfRangeException ; student null : ArgumentNullException ;
    ///   - les jauges restent bornées 0–100 : StudentState s'en charge déjà dans ses setters ;
    ///   - la motivation n'est PAS touchée directement : elle suivra les besoins via MotivationRule.
    /// </summary>
    public sealed class TeacherActionRule
    {
        /// <summary>Modifie compétence, autonomie, appartenance, énergie et stress de l'élève.</summary>
        public void ApplyToStudent(StudentState student, TeacherActionEffect effect, float efficiency)
        {
            // TODO (Mathis)
            throw new NotImplementedException("Exercice 6b : ApplyToStudent");
        }

        /// <summary>
        /// Renvoie un NOUVEAU plan avec les heures de l'action ajoutées (× efficacité).
        /// StudyPlan est un readonly struct : on ne le modifie pas, on en crée un autre.
        /// </summary>
        public StudyPlan ExtendPlan(StudyPlan plan, TeacherActionEffect effect, float efficiency)
        {
            // TODO (Mathis)
            throw new NotImplementedException("Exercice 6b : ExtendPlan");
        }
    }
}
