using System;

namespace AbibacGame.UI
{
    /// <summary>
    /// EXERCICE 8b — à implémenter par Mathis.
    /// Une petite MACHINE À ÉTATS : le « cerveau » d'un prof dans la vue. Il ne sait pas dessiner ni marcher :
    /// il dit seulement CE QUE fait le prof. La vue (plomberie) lira Activity pour le placer et l'animer.
    ///
    ///   Outside ──StartLesson()──▶ Entering ──(EnterDuration)──▶ AtBoard ◀──(PatrolDuration)── Patrolling
    ///                                                              └──────(BoardDuration)──────▶┘
    ///   Entering / AtBoard / Patrolling ──EndLesson()──▶ Leaving ──(LeaveDuration)──▶ Outside
    ///
    /// Règles :
    ///   - Tick(deltaTime) ajoute deltaTime à TimeInActivity ; quand la durée de l'activité est ATTEINTE (>=),
    ///     on passe à la suivante et TimeInActivity repart de 0 (le temps en trop est perdu : simplification) ;
    ///   - Outside n'a pas de durée : on y reste jusqu'à StartLesson ;
    ///   - StartLesson ne fait rien si le prof n'est pas Outside ; EndLesson ne fait rien s'il est Outside ou Leaving ;
    ///   - chaque changement d'activité déclenche ActivityChanged (avec la nouvelle activité) ;
    ///   - deltaTime négatif : ArgumentOutOfRangeException.
    ///
    /// Conseil : une méthode privée ChangeActivity(TeacherActivity next) qui fait le changement, remet le temps
    /// à 0 et lève l'événement. Et un switch sur Activity dans Tick.
    /// </summary>
    public sealed class TeacherBrain
    {
        private readonly TeacherBrainSettings _settings;

        public TeacherBrain(TeacherBrainSettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        public TeacherActivity Activity { get; private set; } = TeacherActivity.Outside;

        /// <summary>Secondes passées dans l'activité en cours (utile à la vue pour interpoler un déplacement).</summary>
        public float TimeInActivity { get; private set; }

        public event Action<TeacherActivity> ActivityChanged;

        private void ChangeActivity(TeacherActivity next)
        {
            Activity = next;
            TimeInActivity = 0f;
            ActivityChanged?.Invoke(next);
        }

        public void StartLesson()
        {
            if (Activity == TeacherActivity.Outside)
            {
                ChangeActivity(TeacherActivity.Entering);
            }
        }


        public void EndLesson()
        {
            // TODO (Mathis)
            
            if(Activity == TeacherActivity.Entering || Activity == TeacherActivity.AtBoard || Activity == TeacherActivity.Patrolling)
            {
                ChangeActivity(TeacherActivity.Leaving);
            }

        }

        public void Tick(float deltaTime)
        {
            if (deltaTime < 0f) throw new ArgumentOutOfRangeException(nameof(deltaTime));

            TimeInActivity += deltaTime;            // 1. le temps avance

            switch (Activity)                       // 2. selon l'activité, la durée est-elle écoulée ?
            {
                case TeacherActivity.Entering:
                    if (TimeInActivity >= _settings.EnterDuration)
                    {
                        ChangeActivity(TeacherActivity.AtBoard);
                    }
                    break;

                    // TODO : AtBoard, Patrolling, Leaving, sur le même modèle (regarde la dernière colonne du tableau).
                case TeacherActivity.AtBoard:
                    if (TimeInActivity >= _settings.BoardDuration)
                    {
                        ChangeActivity(TeacherActivity.Patrolling);
                    }
                    break;


                case TeacherActivity.Patrolling:
                    if(TimeInActivity >= _settings.PatrolDuration)
                    {
                        ChangeActivity(TeacherActivity.AtBoard);
                    }
                    break;

                case TeacherActivity.Leaving:
                    if (TimeInActivity >= _settings.LeaveDuration)
                    {
                        ChangeActivity(TeacherActivity.Outside);
                    }
                    break;

                    // Outside : rien à faire, il n'a pas de durée. Pas besoin de case.
            }
        }
    }
}
