using System.Collections;
using System.Collections.Generic;
using AbibacGame.Core;
using UnityEngine;

namespace AbibacGame.UI
{
    /// <summary>
    /// Met en scène la vie de la classe, en boucle et en temps réel (pendant que le joueur planifie) :
    ///   1. on choisit le prochain cours (un prof qui a des actions prévues cette semaine, sinon chacun son tour) ;
    ///   2. la salle change de décor (histoire ou littérature) et les élèves entrent par la porte ;
    ///   3. le prof entre, fait cours au tableau, fait sa ronde… piloté par son TeacherBrain (exercice 8b)
    ///      et sa PatrolRoute (exercice 8a) ;
    ///   4. le prof sort, puis les élèves, et on recommence avec le cours suivant.
    ///
    /// Purement visuel : rien ici ne touche à la simulation. Une coroutine (IEnumerator + yield) décrit
    /// la séquence dans l'ordre où on la lit, au lieu d'un Update plein de drapeaux.
    /// À placer sur le même GameObject que le GameLoop et la ClassroomView.
    /// </summary>
    [RequireComponent(typeof(GameLoop), typeof(ClassroomView))]
    public sealed class LessonDirector : MonoBehaviour
    {
        [SerializeField] private TeacherBrainSettings _brainSettings = new TeacherBrainSettings();
        [Tooltip("Durée d'un cours, prof dans la salle (secondes).")]
        [Min(1f)] [SerializeField] private float _lessonDuration = 20f;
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
        private int _nextTeacher;

        /// <summary>Le prof affiché, s'il est dans la salle en ce moment ; sinon null.</summary>
        public Transform TeacherInRoom =>
            _teacherRoot != null && _teacherRoot.gameObject.activeInHierarchy ? _teacherRoot : null;

        private void Awake()
        {
            _gameLoop = GetComponent<GameLoop>();
            _view = GetComponent<ClassroomView>();
        }

        // Start peut être une coroutine : Unity la lance toute seule.
        private IEnumerator Start()
        {
            if (_gameLoop.Teachers.Count == 0)
            {
                yield break; // pas de prof, pas de cours : la salle reste telle quelle
            }

            _teacherBody = _view.CreatePerson("Teacher", null, _teacherFallbackColor, out _teacherRoot);
            _teacherRoot.gameObject.SetActive(false);

            // Au lancement, les élèves sont déjà assis : on commence directement par le premier cours.
            TeacherDefinition firstTeacher = PickNextTeacher();
            _view.ShowRoom(firstTeacher.Room);
            yield return PlayLesson(firstTeacher);

            while (true)
            {
                yield return MoveStudents(toSeats: false);
                TeacherDefinition teacher = PickNextTeacher();
                yield return Fade(0f, 1f);   // la salle s'assombrit…
                _view.ShowRoom(teacher.Room); // …on change le décor dans le noir…
                yield return Fade(1f, 0f);   // …et on rallume.
                yield return MoveStudents(toSeats: true);
                yield return PlayLesson(teacher);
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

        // Un prof qui a des actions prévues cette semaine passe en priorité ; sinon, chacun son tour.
        private TeacherDefinition PickNextTeacher()
        {
            int count = _gameLoop.Teachers.Count;
            for (int offset = 0; offset < count; offset++)
            {
                int index = (_nextTeacher + offset) % count;
                if (_gameLoop.PlannedActions(index).Count > 0)
                {
                    _nextTeacher = index + 1;
                    return _gameLoop.Teachers[index];
                }
            }

            TeacherDefinition teacher = _gameLoop.Teachers[_nextTeacher % count];
            _nextTeacher++;
            return teacher;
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
                if (elapsed >= _lessonDuration)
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
