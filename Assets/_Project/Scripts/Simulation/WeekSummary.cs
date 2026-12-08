using System;
using System.Collections.Generic;

namespace AbibacGame.Simulation
{
    /// <summary>
    /// EXERCICE 11 — à implémenter par Mathis.
    /// Le bilan d'une semaine, en une phrase pour le joueur : « 2 cours joués, motivation moyenne +3, −120 € ».
    /// C'est la matière première du FEEDBACK : le joueur doit voir que ses choix ont eu un effet.
    /// L'affichage (nombres flottants, budget qui défile, bandeau de fin de semaine) est fait par Claude
    /// et lit uniquement cette classe.
    ///
    /// Tout se calcule dans le constructeur ; ensuite l'objet est en lecture seule (comme StudentWeekReport).
    ///
    /// Règles :
    ///   - EurosSpent = eurosBefore − eurosAfter (négatif si la section a GAGNÉ de l'argent, ex. subvention) ;
    ///   - AverageMotivationDelta et AverageLevelGain : moyennes sur les rapports ; 0 s'il n'y a aucun rapport
    ///     (attention à la division par zéro) ;
    ///   - un élève a « progressé » si son MotivationDelta ≥ changeThreshold, « baissé » si ≤ −changeThreshold ;
    ///     entre les deux, il ne compte ni dans l'un ni dans l'autre (bruit) ;
    ///   - MostImprovedStudent : le nom de l'élève au plus grand MotivationDelta, s'il a progressé (sinon null) ;
    ///     en cas d'égalité, le premier de la liste ;
    ///   - validation : reports null → ArgumentNullException ; euros, cours ou seuil négatifs → ArgumentOutOfRangeException.
    ///
    /// Méthode conseillée : une seule boucle foreach sur les rapports, avec des variables locales
    /// (somme des deltas, somme des gains, compteurs, meilleur delta vu jusqu'ici et son nom).
    /// </summary>
    public sealed class WeekSummary
    {
        public WeekSummary(IReadOnlyList<StudentWeekReport> reports, int eurosBefore, int eurosAfter,
            int lessonsPlayed, int lessonsSkipped, float changeThreshold = 0.5f)
        {
            if (reports == null) throw new ArgumentNullException(nameof(reports));
            if (eurosBefore < 0) throw new ArgumentOutOfRangeException(nameof(eurosBefore));
            if (eurosAfter < 0) throw new ArgumentOutOfRangeException(nameof(eurosAfter));
            if (lessonsPlayed < 0) throw new ArgumentOutOfRangeException(nameof(lessonsPlayed));
            if (lessonsSkipped < 0) throw new ArgumentOutOfRangeException(nameof(lessonsSkipped));
            if (changeThreshold < 0f) throw new ArgumentOutOfRangeException(nameof(changeThreshold));

            LessonsPlayed = lessonsPlayed;
            LessonsSkipped = lessonsSkipped;
            EurosSpent = eurosBefore - eurosAfter;

            // Une seule boucle, avec des variables locales ; les propriétés ne sont remplies qu'à la fin.
            float motivationSum = 0f;
            float levelSum = 0f;
            int improved = 0;
            int declined = 0;
            float bestDelta = 0f;     // meilleur delta vu PARMI LES ÉLÈVES QUI ONT PROGRESSÉ
            string bestStudent = null;
            foreach (StudentWeekReport report in reports)
            {
                float delta = report.MotivationDelta;
                motivationSum += delta;
                levelSum += report.LevelGain;

                if (delta >= changeThreshold)
                {
                    improved++;
                    // « > » strict : en cas d'égalité, le premier trouvé reste.
                    if (bestStudent == null || delta > bestDelta)
                    {
                        bestDelta = delta;
                        bestStudent = report.StudentName;
                    }
                }
                else if (delta <= -changeThreshold)
                {
                    declined++;
                }
            }

            // Pas de rapport : on évite 0 / 0 (qui donnerait NaN, « pas un nombre »).
            AverageMotivationDelta = reports.Count > 0 ? motivationSum / reports.Count : 0f;
            AverageLevelGain = reports.Count > 0 ? levelSum / reports.Count : 0f;
            ImprovedCount = improved;
            DeclinedCount = declined;
            MostImprovedStudent = bestStudent;
        }

        public int LessonsPlayed { get; }
        public int LessonsSkipped { get; }
        public int EurosSpent { get; }
        public float AverageMotivationDelta { get; }
        public float AverageLevelGain { get; }
        public int ImprovedCount { get; }
        public int DeclinedCount { get; }

        /// <summary>Nom de l'élève qui a le plus progressé, ou null si personne n'a progressé.</summary>
        public string MostImprovedStudent { get; }

        /// <summary>
        /// Texte d'un écart, arrondi à l'entier, avec son signe : 2.6 → "+3", −1.5 → "-2", 0.4 → "0".
        /// Jamais "+0" ni "-0" : un écart qui s'arrondit à zéro s'écrit "0".
        /// Indice : Math.Round(value, MidpointRounding.AwayFromZero) arrondit 1.5 à 2 et −1.5 à −2
        /// (par défaut, C# arrondit 2.5 à 2 : « arrondi du banquier »).
        /// </summary>
        public static string FormatSigned(float value)
        {
            int rounded = (int)Math.Round(value, MidpointRounding.AwayFromZero);
            // Culture invariante : certaines langues écrivent le moins avec un autre caractère que « - ».
            string text = rounded.ToString(System.Globalization.CultureInfo.InvariantCulture);
            return rounded > 0 ? "+" + text : text; // 0 → "0", négatif → "-2"
        }
    }
}
