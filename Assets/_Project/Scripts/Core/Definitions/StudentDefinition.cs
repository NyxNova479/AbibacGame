using AbibacGame.Simulation;
using UnityEngine;

namespace AbibacGame.Core
{
    /// <summary>
    /// EXERCICE 4b — à compléter par Mathis.
    /// Définition d'un élève sous forme d'asset (ScriptableObject) : on la crée dans le Project
    /// (clic droit > Create > Abibac > Élève), on la règle dans l'Inspector, et le jeu la lit.
    ///
    /// Règle d'or des ScriptableObjects : un asset est une DONNÉE DE DESIGN, on ne le modifie jamais en jeu.
    /// En Play mode dans l'éditeur, une modification faite par le code sur un asset est sauvegardée pour de bon !
    /// D'où CreateState() : elle fabrique un StudentState neuf, que la simulation peut modifier librement.
    ///
    /// Modèle : StudentSetup (même dossier Core) a déjà tous les champs et attributs. Ici :
    ///   1. ajoute les champs sérialisés (nom affiché, 6 jauges, 2 niveaux, 2 volumes d'heures),
    ///      avec les mêmes valeurs par défaut et les mêmes [Range] que StudentSetup ;
    ///   2. implémente CreateState() et CreatePlan().
    /// Quand ce sera fait, le GameLoop pourra lire une liste de StudentDefinition (plomberie, fait par Claude).
    /// </summary>
    [CreateAssetMenu(fileName = "NouvelEleve", menuName = "Abibac/Élève")]
    public sealed class StudentDefinition : ScriptableObject
    {
        // TODO (Mathis) : champs sérialisés. Le premier est donné en exemple.
        [SerializeField] private string _displayName = "Élève";

        [Range(0f, 100f)][SerializeField] private float _motivation = 50f;
        [Range(0f, 100f)][SerializeField] private float _competence = 50f;
        [Range(0f, 100f)][SerializeField] private float _autonomy = 50f;
        [Range(0f, 100f)][SerializeField] private float _belonging = 50f;
        [Range(0f, 100f)][SerializeField] private float _energy = 80f;
        [Range(0f, 100f)][SerializeField] private float _stress = 30f;


        [Range(0f, 20f)][SerializeField] private float _germanLevel = 10f;
        [Range(0f, 20f)][SerializeField] private float _historyLevel = 10f;


        [Min(0f)][SerializeField] private float _germanHours = 5f;
        [Min(0f)][SerializeField] private float _historyHours = 5f;

        public string DisplayName => _displayName;

        /// <summary>Crée un état de simulation NEUF à partir des valeurs de l'asset.</summary>
        public StudentState CreateState()
        {
            // TODO (Mathis)
            return new StudentState(_displayName)
            {
                Motivation = _motivation,
                Competence = _competence,
                Autonomy = _autonomy,
                Belonging = _belonging,
                Energy = _energy,
                Stress = _stress,
                GermanLevel = _germanLevel,
                HistoryLevel = _historyLevel
            };
        }

        /// <summary>Crée le plan de travail hebdomadaire à partir des valeurs de l'asset.</summary>
        public StudyPlan CreatePlan()
        {
            // TODO (Mathis)
            return new StudyPlan(_germanHours, _historyHours);
        }
    }
}
