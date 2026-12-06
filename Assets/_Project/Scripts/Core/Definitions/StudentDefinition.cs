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
    /// Le GameLoop lit une liste de StudentDefinition ; le menu « Abibac > Créer la classe d'exemple »
    /// en crée six. Attention : renommer un champ ici casse ce menu (il écrit les champs par leur nom).
    /// </summary>
    [CreateAssetMenu(fileName = "NouvelEleve", menuName = "Abibac/Élève")]
    public sealed class StudentDefinition : ScriptableObject
    {

        [SerializeField] private string _displayName = "Élève";

        [Header("Jauges (0–100)")]
        [Range(0f, 100f)][SerializeField] private float _motivation = 50f;
        [Range(0f, 100f)][SerializeField] private float _competence = 50f;
        [Range(0f, 100f)][SerializeField] private float _autonomy = 50f;
        [Range(0f, 100f)][SerializeField] private float _belonging = 50f;
        [Range(0f, 100f)][SerializeField] private float _energy = 80f;
        [Range(0f, 100f)][SerializeField] private float _stress = 30f;

        [Header("Niveaux (0–20)")]
        [Range(0f, 20f)][SerializeField] private float _germanLevel = 10f;
        [Range(0f, 20f)][SerializeField] private float _historyLevel = 10f;

        [Header("Heures de travail par semaine (provisoire, étape 6 : actions des profs)")]
        [Min(0f)][SerializeField] private float _germanHours = 5f;
        [Min(0f)][SerializeField] private float _historyHours = 5f;

        public string DisplayName => _displayName;

        /// <summary>Crée un état de simulation NEUF à partir des valeurs de l'asset.</summary>
        public StudentState CreateState()
        {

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
   
            return new StudyPlan(_germanHours, _historyHours);
        }
    }
}
