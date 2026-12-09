using System;
using System.Collections;
using System.Collections.Generic;
using AbibacGame.Core;
using UnityEngine;

namespace AbibacGame.UI
{
    /// <summary>
    /// Met en scène la semaine : « cours PUIS bilan ».
    ///   - Pendant que le joueur planifie, les élèves attendent à leur place (et bavardent : BarkDirector).
    ///   - « Semaine suivante » lance PlayWeek : chaque créneau qui a une action payable est joué dans l'ordre.
    ///     La salle change de décor (fondu), les élèves entrent, le prof fait cours (TeacherBrain, exercice 8b ;
    ///     PatrolRoute, exercice 8a), puis tout le monde sort.
    ///   - Quand le dernier cours est fini, on simule la semaine (GameLoop.NextWeek) : le bilan et les nombres
    ///     flottants arrivent APRÈS les cours, comme dans la vraie vie.
    ///   - SkipWeek coupe la mise en scène et simule tout de suite (bouton « Passer »).
    ///
    /// Une coroutine (IEnumerator + yield) décrit la séquence dans l'ordre où on la lit, au lieu d'un Update
    /// plein de drapeaux.
    /// À placer sur le même GameObject que le GameLoop et la ClassroomView.
    /// </summary>
    [RequireComponent(typeof(GameLoop), typeof(ClassroomView))]
    public sealed class LessonDirector : MonoBehaviour
    {
        [SerializeField] private TeacherBrainSettings _brainSettings = new TeacherBrainSettings();
        [Tooltip("Durée d'un cours, prof dans la salle (secondes, à vitesse 1×). Six cours par semaine : garder court.")]
        [Min(1f)] [SerializeField] private float _weekLessonDuration = 8f;
        [Tooltip("Temps de trajet d'un élève entre la porte et sa place (secondes).")]
        [Min(0.1f)] [SerializeField] private float _studentWalkDuration = 1.2f;
        [Tooltip("Décalage entre deux élèves qui entrent ou sortent (secondes).")]
        [Min(0f)] [SerializeField] private float _studentStagger = 0.2f;
        [Tooltip("Durée de chaque moitié du fondu au noir quand on change de salle (secondes).")]
        [Min(0f)] [SerializeField] private float _fadeDuration = 0.35f;
        [Tooltip("Couleur du prof s'il n'a pas de sprite.")]
        [SerializeField] private Color _teacherFallbackColor = new Color(0.25f, 0.35f, 0.65f);

        private GameLoop _gameLoop;
        private ClassroomView _view;
        private SpriteRenderer _teacherBody;
        private Transform _teacherRoot;
        private Coroutine _week;

        /// <summary>Créneau de l'emploi du temps en train d'être joué à l'écran (-1 hors cours).</summary>
        public int CurrentSlot { get; private set; } = -1;

        /// <summary>Vrai pendant la mise en scène d'une semaine (la planification est alors bloquée).</summary>
        public bool IsPlayingWeek => _week != null;

        /// <summary>Levé quand une semaine commence ou finit d'être jouée à l'écran.</summary>
        public event Action PlaybackChanged;

        /// <summary>Le prof affiché, s'il est dans la salle en ce moment ; sinon null.</summary>
        public Transform TeacherInRoom =>
            _teacherRoot != null && _teacherRoot.gameObject.activeInHierarchy ? _teacherRoot : null;

        private void Awake()
        {
            _gameLoop = GetComponent<GameLoop>();
            _view = GetComponent<ClassroomView>();
        }

        private void Start()
        {
            if (_gameLoop.Teachers.Count == 0)
            {
                return; // pas de prof, pas de cours : la salle reste telle quelle
            }

            _teacherBody = _view.CreatePerson("Teacher", null, _teacherFallbackColor, out _teacherRoot);
            _teacherRoot.gameObject.SetActive(false);
            // Au lancement, les élèves sont assis dans la salle du premier cours de la semaine.
            _view.ShowRoom(_gameLoop.SlotTeacher(0).Room);
        }

        /// <summary>
        /// Joue les cours de la semaine à l'écran, puis simule la semaine. Sans prof (ou déjà en cours) :
        /// simule directement. Appelé par le bouton « Semaine suivante ».
        /// </summary>
        public void PlayWeek()
        {
            if (IsPlayingWeek)
            {
                return;
            }

            if (_teacherRoot == null)
            {
                _gameLoop.NextWeek();
                return;
            }

            _week = StartCoroutine(PlayWeekRoutine());
            PlaybackChanged?.Invoke();
        }

        /// <summary>Coupe la mise en scène en cours : tout le monde se rassoit et la semaine est simulée.</summary>
        public void SkipWeek()
        {
            if (!IsPlayingWeek)
            {
                return;
            }

            StopCoroutine(_week);
            _teacherRoot.gameObject.SetActive(false);
            _view.SetFade(0f);
            SeatEveryone();
            FinishWeek();
        }

        private IEnumerator PlayWeekRoutine()
        {
            // Les créneaux joués : ceux qui ont une action, et qu'on peut payer (même règle que la simulation).
            bool[] affordable = _gameLoop.PreviewAffordability();
            bool studentsInside = true; // au départ, ils attendent à leur place
            for (int slot = 0; slot < _gameLoop.Timetable.SlotCount; slot++)
            {
                if (_gameLoop.Timetable.ActionAt(slot) == null || !affordable[slot])
                {
                    continue;
                }

                CurrentSlot = slot;
                PlaybackChanged?.Invoke();
                TeacherDefinition teacher = _gameLoop.SlotTeacher(slot);
                if (studentsInside)
                {
                    yield return MoveStudents(toSeats: false);
                }

                yield return Fade(0f, 1f);   // la salle s'assombrit…
                _view.ShowRoom(teacher.Room); // …on change le décor dans le noir…
                yield return Fade(1f, 0f);   // …et on rallume.
                yield return MoveStudents(toSeats: true);
                studentsInside = true;
                yield return PlayLesson(teacher);
            }

            FinishWeek();
        }

        // Fin de la mise en scène : on simule la semaine (bilan, feedback), et on rend la main au joueur.
        private void FinishWeek()
        {
            _week = null;
            CurrentSlot = -1;
            _gameLoop.NextWeek();
            PlaybackChanged?.Invoke();
        }

        // Après un « Passer » : chaque élève encore dans la section est remis à sa place, visible.
        private void SeatEveryone()
        {
            for (int i = 0; i < _gameLoop.Students.Count; i++)
            {
                if (_view.StudentRoot(i) != null && _view.TryGetSeatPosition(i, out Vector2 seat))
                {
                    _view.StudentRoot(i).localPosition = seat;
                    _view.SetStudentPresent(i, true);
                }
            }
        }

        private IEnumerator Fade(float from, float to)
        {
            for (float time = 0f; time < _fadeDuration; time += Time.deltaTime)
            {
                _view.SetFade(Mathf.Lerp(from, to, time / _fadeDuration));
                yield return null;
            }

            _view.SetFade(to);
        }

        private IEnumerator PlayLesson(TeacherDefinition teacher)
        {
            _teacherBody.sprite = teacher.Sprite != null ? teacher.Sprite : _teacherBody.sprite;
            _teacherBody.color = teacher.Sprite != null ? Color.white : _teacherFallbackColor;
            _teacherRoot.name = teacher.DisplayName;

            var brain = new TeacherBrain(_brainSettings);
            var route = new PatrolRoute(_view.PatrolWaypoints);
            // Vitesse choisie pour qu'une ronde complète dure exactement PatrolDuration : le prof revient
            // au tableau (premier point de la ronde) pile quand son cerveau repasse en AtBoard.
            float patrolSpeed = route.Length / _brainSettings.PatrolDuration;
            float patrolDistance = 0f;
            Vector2 leaveFrom = _view.BoardSpot;

            brain.ActivityChanged += activity =>
            {
                if (activity == TeacherActivity.Patrolling)
                {
                    patrolDistance = 0f;
                }
                else if (activity == TeacherActivity.Leaving)
                {
                    leaveFrom = _teacherRoot.localPosition;
                }
            };

            _teacherRoot.localPosition = _view.DoorPosition;
            _teacherRoot.gameObject.SetActive(true);
            brain.StartLesson();

            float elapsed = 0f;
            while (brain.Activity != TeacherActivity.Outside)
            {
                float deltaTime = Time.deltaTime;
                elapsed += deltaTime;
                if (elapsed >= _weekLessonDuration)
                {
                    brain.EndLesson(); // sans effet s'il est déjà en train de sortir
                }

                brain.Tick(deltaTime);
                if (brain.Activity == TeacherActivity.Patrolling)
                {
                    patrolDistance += patrolSpeed * deltaTime;
                }

                _teacherRoot.localPosition = TeacherPosition(brain, route, patrolDistance, leaveFrom);
                yield return null; // attendre la frame suivante
            }

            _teacherRoot.gameObject.SetActive(false);
        }

        private Vector2 TeacherPosition(TeacherBrain brain, PatrolRoute route, float patrolDistance, Vector2 leaveFrom)
        {
            switch (brain.Activity)
            {
                case TeacherActivity.Entering:
                    return Vector2.Lerp(_view.DoorPosition, _view.BoardSpot, brain.TimeInActivity / _brainSettings.EnterDuration);
                case TeacherActivity.Patrolling:
                    return route.Evaluate(patrolDistance);
                case TeacherActivity.Leaving:
                    return Vector2.Lerp(leaveFrom, _view.DoorPosition, brain.TimeInActivity / _brainSettings.LeaveDuration);
                default: // AtBoard, et Outside (caché de toute façon)
                    return _view.BoardSpot;
            }
        }

        // Fait marcher tous les élèves présents entre la porte et leur place, l'un après l'autre (décalage).
        private IEnumerator MoveStudents(bool toSeats)
        {
            var walkers = new List<int>();
            for (int i = 0; i < _gameLoop.Students.Count; i++)
            {
                if (_view.StudentRoot(i) != null && !_gameLoop.HasLeft(i))
                {
                    walkers.Add(i);
                    if (toSeats)
                    {
                        _view.StudentRoot(i).localPosition = _view.DoorPosition;
                        _view.SetStudentPresent(i, true);
                    }
                }
            }

            float total = _studentWalkDuration + _studentStagger * Mathf.Max(0, walkers.Count - 1);
            for (float time = 0f; time < total; time += Time.deltaTime)
            {
                for (int w = 0; w < walkers.Count; w++)
                {
                    PlaceWalker(walkers[w], toSeats, (time - w * _studentStagger) / _studentWalkDuration);
                }

                yield return null;
            }

            foreach (int student in walkers)
            {
                PlaceWalker(student, toSeats, 1f);
                if (!toSeats)
                {
                    _view.SetStudentPresent(student, false);
                }
            }
        }

        private void PlaceWalker(int student, bool toSeats, float progress)
        {
            if (!_view.TryGetSeatPosition(student, out Vector2 seat))
            {
                return;
            }

            float t = Mathf.Clamp01(progress);
            Vector2 from = toSeats ? _view.DoorPosition : seat;
            Vector2 to = toSeats ? seat : _view.DoorPosition;
            _view.StudentRoot(student).localPosition = Vector2.Lerp(from, to, t);
        }
    }
}
