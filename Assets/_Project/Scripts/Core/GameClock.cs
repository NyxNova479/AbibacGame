using System;

namespace AbibacGame.Core
{
    /// <summary>
    /// Calendrier du jeu : semaine, trimestre et année du cycle Seconde → Terminale.
    /// Classe C# pure : elle ne simule rien, elle compte le temps et PRÉVIENT les autres systèmes
    /// par des événements. Le GameLoop (plomberie, fait par Claude) s'abonne et lance la simulation.
    ///
    /// Choix d'architecture (question 2 du brief) : Core référence Simulation, jamais l'inverse.
    /// La simulation ne sait pas quel jour on est : on lui dit « simule une semaine », c'est tout.
    /// Elle reste ainsi testable seule, et le calendrier peut changer sans la toucher.
    ///
    /// EXERCICE 3a — à implémenter par Mathis : AdvanceWeek (le reste est fait).
    /// </summary>
    public sealed class GameClock
    {
        private readonly int _weeksPerTerm;
        private readonly int _termsPerYear;

        public GameClock(int weeksPerTerm = 12, int termsPerYear = 3)
        {
            if (weeksPerTerm < 1) throw new ArgumentOutOfRangeException(nameof(weeksPerTerm), "Il faut au moins une semaine par trimestre.");
            if (termsPerYear < 1) throw new ArgumentOutOfRangeException(nameof(termsPerYear), "Il faut au moins un trimestre par année.");

            _weeksPerTerm = weeksPerTerm;
            _termsPerYear = termsPerYear;
            Week = 1;
            Term = 1;
            Year = SchoolYear.Seconde;
        }

        /// <summary>Semaine dans le trimestre, de 1 à weeksPerTerm.</summary>
        public int Week { get; private set; }

        /// <summary>Trimestre dans l'année, de 1 à termsPerYear.</summary>
        public int Term { get; private set; }

        public SchoolYear Year { get; private set; }

        /// <summary>Vrai une fois la dernière semaine de Terminale passée.</summary>
        public bool IsCycleOver { get; private set; }

        /// <summary>Une nouvelle semaine commence. Paramètre : le numéro de cette nouvelle semaine.</summary>
        public event Action<int> WeekAdvanced;

        /// <summary>Un trimestre vient de se terminer. Paramètre : le numéro du trimestre terminé.</summary>
        public event Action<int> TermEnded;

        /// <summary>Une année vient de se terminer. Paramètre : l'année terminée.</summary>
        public event Action<SchoolYear> YearEnded;

        /// <summary>La Terminale est finie : place à l'Abitur.</summary>
        public event Action CycleEnded;

        /// <summary>
        /// Passe à la semaine suivante. Spécification (voir GameClockTests) :
        ///   1. Si le cycle est déjà fini : InvalidOperationException.
        ///   2. Pas en fin de trimestre : Week + 1, puis WeekAdvanced(nouvelle semaine).
        ///   3. Fin de trimestre : TermEnded(trimestre fini), puis Week = 1 et Term + 1.
        ///   4. Fin de la dernière semaine de l'année : TermEnded, puis YearEnded(année finie),
        ///      puis Term = 1 et année suivante.
        ///   5. Fin de la Terminale : TermEnded, YearEnded(Terminale), IsCycleOver = true, puis CycleEnded.
        ///      Dans ce cas, PAS de WeekAdvanced : il n'y a plus de semaine.
        ///   Dans les cas 3 et 4, WeekAdvanced(1) est déclenché en dernier, une fois l'état à jour.
        ///
        /// Indices :
        ///   - Mets l'état à jour AVANT de déclencher un événement « nouvelle période » : un abonné qui lit
        ///     clock.Term dans son callback doit voir la nouvelle valeur.
        ///   - L'année suivante d'un enum : (SchoolYear)((int)Year + 1). Et SchoolYear.Terminale te dit quand s'arrêter.
        ///   - Des méthodes privées (RaiseWeekAdvanced…) rendent la méthode principale lisible.
        /// </summary>
        public void AdvanceWeek()
        {
            // TODO (Mathis) : exercice 3a.
            if (IsCycleOver)
            {
                throw new InvalidOperationException("Le cycle est déjà terminé.");
            }
            if (Week <= _weeksPerTerm)
            {
                Week++;
                WeekAdvanced?.Invoke(Week);
            }
            if (Week > _weeksPerTerm)
            {
                TermEnded?.Invoke(Term);
                Week = 1;
                Term++;
                if (Term > _termsPerYear)
                {
                    YearEnded?.Invoke(Year);
                    if (Year == SchoolYear.Terminale)
                    {
                        IsCycleOver = true;
                        CycleEnded?.Invoke();
                    }
                    else
                    {
                        Year = (SchoolYear)((int)Year + 1);
                        Term = 1;
                        WeekAdvanced?.Invoke(Week);
                    }
                }
                else
                {
                    WeekAdvanced?.Invoke(Week);
                }

            }
            if (Week == _weeksPerTerm && Term == _termsPerYear && Year == SchoolYear.Terminale)
            {
                IsCycleOver = true;
                CycleEnded?.Invoke();

            }
        }
    }
}
