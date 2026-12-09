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
        private readonly float _penaltyPerUse;
        private readonly float _minEfficiency;
        private readonly float _recoveryPerWeek;
        private readonly Dictionary<TAction, float> _fatigue;
        private readonly HashSet<TAction> _usedThisWeek;

        public ActionFatigue(float penaltyPerUse, float minEfficiency, float recoveryPerWeek)
        {
            // TODO (Mathis) : valider et ranger les réglages, créer le dictionnaire et l'ensemble.
            if (penaltyPerUse < 0f) throw new ArgumentOutOfRangeException(nameof(penaltyPerUse));
            if (minEfficiency < 0f || minEfficiency > 1f) throw new ArgumentOutOfRangeException(nameof(minEfficiency));
            if (recoveryPerWeek < 0f) throw new ArgumentOutOfRangeException(nameof(recoveryPerWeek));
            _penaltyPerUse = penaltyPerUse;
            _minEfficiency = minEfficiency;
            _recoveryPerWeek = recoveryPerWeek;
            _fatigue = new Dictionary<TAction, float>();
            _usedThisWeek = new HashSet<TAction>();
        }

        /// <summary>Efficacité actuelle (entre minEfficiency et 1), sans rien modifier.</summary>
        public float EfficiencyOf(TAction action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));
            return EfficiencyFor(FatigueOf(action));
        }

        /// <summary>Efficacité de cette utilisation, puis la lassitude de l'action augmente de 1.</summary>
        public float Use(TAction action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));
            float fatigue = FatigueOf(action);
            _fatigue[action] = fatigue + 1f;
            _usedThisWeek.Add(action);
            return EfficiencyFor(fatigue); // l'efficacité d'AVANT l'augmentation
        }

        // Lassitude actuelle ; une action jamais utilisée n'est pas dans le dictionnaire : 0.
        private float FatigueOf(TAction action) => _fatigue.TryGetValue(action, out float fatigue) ? fatigue : 0f;

        // Un seul endroit pour la formule : EfficiencyOf et Use ne peuvent plus diverger.
        private float EfficiencyFor(float fatigue) => Math.Max(1f - _penaltyPerUse * fatigue, _minEfficiency);

        /// <summary>Fin de semaine : les actions non utilisées récupèrent, puis on oublie la semaine.</summary>
        public void EndWeek()
        {
            // TODO (Mathis)
            
            foreach (var action in new List<TAction>(_fatigue.Keys))
            {
                if (!_usedThisWeek.Contains(action))
                {
                    _fatigue[action] = Math.Max(0f, _fatigue[action] - _recoveryPerWeek);
                }
            }

            _usedThisWeek.Clear(); // nouvelle semaine : rien n'a encore servi
        }
    }
}
