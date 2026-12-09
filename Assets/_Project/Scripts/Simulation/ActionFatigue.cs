using System;
using System.Collections.Generic;

namespace AbibacGame.Simulation
{
    /// <summary>
    /// EXERCICE 13 — à implémenter par Mathis.
    /// La lassitude : une action répétée semaine après semaine rapporte de moins en moins (« encore un débat ? »).
    /// Sans elle, le meilleur plan est toujours le même et le joueur n'a plus de choix à faire.
    ///
    /// Chaque action a un niveau de lassitude (0 au départ) :
    ///   - Use(action) renvoie l'EFFICACITÉ de cette utilisation, PUIS augmente la lassitude de 1 ;
    ///     efficacité = 1 − penaltyPerUse × lassitude, jamais sous minEfficiency ;
    ///   - EndWeek() : chaque action qui n'a PAS été utilisée pendant la semaine récupère `recoveryPerWeek`
    ///     points de lassitude (sans descendre sous 0). Les actions utilisées cette semaine ne récupèrent pas ;
    ///   - EfficiencyOf(action) donne l'efficacité actuelle SANS rien changer (pour l'affichage) ;
    ///   - action null → ArgumentNullException ; réglages hors bornes → ArgumentOutOfRangeException
    ///     (penaltyPerUse et recoveryPerWeek ≥ 0, minEfficiency entre 0 et 1).
    ///
    /// Exemple, pénalité 0.2, minimum 0.4, récupération 1 :
    ///   semaine 1 : Use(débat) → 1.0   (lassitude 0 → 1)
    ///   semaine 2 : Use(débat) → 0.8   (1 → 2)
    ///   semaine 3 : on fait autre chose ; EndWeek → débat récupère : 2 → 1
    ///   semaine 4 : Use(débat) → 0.8
    ///
    /// Méthode conseillée : un Dictionary&lt;TAction, float&gt; pour la lassitude (TryGetValue : absente = 0),
    /// et un HashSet&lt;TAction&gt; des actions utilisées cette semaine (vidé à la fin d'EndWeek).
    /// Attention : on ne peut pas modifier un Dictionary pendant un foreach dessus ; parcours une copie
    /// des clés (new List&lt;TAction&gt;(_fatigue.Keys)).
    /// </summary>
    public sealed class ActionFatigue<TAction> where TAction : class
    {
        public ActionFatigue(float penaltyPerUse, float minEfficiency, float recoveryPerWeek)
        {
            // TODO (Mathis) : valider et ranger les réglages, créer le dictionnaire et l'ensemble.
            throw new NotImplementedException("Exercice 13 : constructeur");
        }

        /// <summary>Efficacité actuelle (entre minEfficiency et 1), sans rien modifier.</summary>
        public float EfficiencyOf(TAction action)
        {
            // TODO (Mathis)
            throw new NotImplementedException("Exercice 13 : EfficiencyOf");
        }

        /// <summary>Efficacité de cette utilisation, puis la lassitude de l'action augmente de 1.</summary>
        public float Use(TAction action)
        {
            // TODO (Mathis)
            throw new NotImplementedException("Exercice 13 : Use");
        }

        /// <summary>Fin de semaine : les actions non utilisées récupèrent, puis on oublie la semaine.</summary>
        public void EndWeek()
        {
            // TODO (Mathis)
            throw new NotImplementedException("Exercice 13 : EndWeek");
        }
    }
}
